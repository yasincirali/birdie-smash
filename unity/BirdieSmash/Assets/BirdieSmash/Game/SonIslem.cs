// Maç görüntüsü son işlemi (2026-12-19, yasin gelişim listesi madde 4: "Kalite 2'de son işlem: bloom, renk ayarı (LUT), hafif
// vinyet"). Proje yerleşik boru hattında (URP ve Post Processing paketi yok; paket eklemek uygulama boyutunu ve açılışı büyütür),
// bu yüzden en az riskli yol kameranın OnRenderImage'ı + tek gizli gölgelendirici (Resources/shader/BirdieSonIslem.shader).
//  - Yalnız kalite basamağı 2'de ve yalnız maçta/maç sonunda (Ekran.Oyun, Ekran.Bitti) açık. Menüde, basamak 1/0'da bileşen
//    kapalıdır: kamera arka tampona doğrudan çizer, ek kopya ve ek geçiş yok. Kalite basamak indirince kendiliğinden kapanır.
//  - Parlama (bloom) kaynağı yalnız ışık ve panolar (Parlak listesi: LED panolar, neon tüp/pano, armatür, floresan, sokak
//    lambası, ampul). yasin aynı gün: "Vuruşlar adımlamaları ... çok net görmek istiyorum ... ışık patlama vs gibi şeylerle
//    görünmez kılmayalım". İki oyuncunun (raket dahil) ve tüyün ekran elipsleri hem kaynaktan hem birleştirmeden
//    çıkarılır: parlama bir figürün üstüne binemez. Çizgiler kaynak değildir (çizgi keskin kalır, 26 Kas kuralı).
//  - Renk ayarı 32³ LUT'tur (açılışta koddan üretilir, varlık dosyası yok): hafif doygunluk, yumuşak S eğrisi, gölgede çok hafif
//    soğuk, ışıkta çok hafif sıcak. Saha başına küçük ayar (Ayar tablosu). Vinyet köşelerde en çok %18, oyuncuların durduğu
//    orta şeritte sıfır.
//  - Maliyet (tahmin, cihazda ölçülmedi): yarım çözünürlükte ön süzgeç + 3 aşağı + 3 yukarı küçük geçiş, tam çözünürlükte tek
//    birleştirme. A12 sınıfı telefonda ~1 ms (tahmin). Kare süresi tutmazsa Kalite basamağı iner ve bu bileşen kapanır.
// Ekran turu: Zorla 0/1 ile önce/sonra kareleri aynı anda çekilir (EkranTuru kip "sonislem").
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    [RequireComponent(typeof(Camera))]
    public class SonIslem : MonoBehaviour
    {
        // -1 kendiliğinden (basamak 2 + maç), 0 zorla kapalı, 1 zorla açık (yalnız ekran turu)
        public static int Zorla = -1;
        public static SonIslem Ornek { get; private set; }
        public static bool Acik { get { return Ornek != null && Ornek.enabled; } }
        // Parlama kaynağı ağlar (kort kurulunca CourtView.Build sonunda ParlakTopla doldurur).
        public static readonly List<Renderer> Parlak = new List<Renderer>();
        static readonly HashSet<string> PARLAK_AD = new HashSet<string> { "led", "kenar_led", "led_serit", "neon_tup", "neon_pano", "neon_armatur", "armatur", "floresan", "lamba_isik", "ampul" };

        // Saha başına renk ayarı: doygunluk, S eğrisi, sıcaklık (+ sıcak / − soğuk), parlama gücü
        struct Ton { public float doy, s, sicak, bloom; public Ton(float d, float s_, float sc, float b) { doy = d; s = s_; sicak = sc; bloom = b; } }
        static readonly Dictionary<string, Ton> TON = new Dictionary<string, Ton> {
            {"salon", new Ton(1.08f, .14f, .2f, 1.5f)}, {"turnuva", new Ton(1.10f, .16f, .15f, 1.6f)}, {"okul", new Ton(1.04f, .12f, .45f, 1.2f)},
            {"park", new Ton(1.08f, .14f, -.15f, 1.6f)}, {"neon", new Ton(1.14f, .16f, -.1f, 1.8f)}, {"kulup", new Ton(1.04f, .10f, .1f, 1.2f)},
            {"sokak", new Ton(1.06f, .14f, .35f, 1.7f)} };
        // r421: eşik .55 / güç .8'de LED panoların halesi 390 px'lik karede görünmüyordu (kaynak alanı ~%0,1). Kaynak yalnız ışık/pano
        // ağları ve oyuncu/tüy elipsleri dışarıda olduğu için güç artışı oyuncuya ulaşamaz (tool/sonislem_olc.py denetler).
        const float ESIK = .45f, DIZ = .25f, YAYILMA = 1.2f, VINYET = .18f, VIN_IC = .32f, VIN_DIS = .64f;

        Camera cam; GameRoot root; Material mat; CommandBuffer cb; Texture2D lut; string lutSaha;
        readonly Vector4[] maske = new Vector4[5];
        static readonly int[] MASKE_ID = { Shader.PropertyToID("_Maske0"), Shader.PropertyToID("_Maske1"), Shader.PropertyToID("_Maske2"), Shader.PropertyToID("_Maske3"), Shader.PropertyToID("_Maske4") };
        static readonly int ID_KAYNAK = Shader.PropertyToID("_Kaynak"), ID_BLOOM = Shader.PropertyToID("_Bloom"), ID_LUT = Shader.PropertyToID("_Lut"), ID_ESIK = Shader.PropertyToID("_Esik"),
            ID_GUC = Shader.PropertyToID("_BloomGuc"), ID_YAY = Shader.PropertyToID("_Yayilma"), ID_VIN = Shader.PropertyToID("_Vinyet"), ID_VIC = Shader.PropertyToID("_VinIc"),
            ID_VDS = Shader.PropertyToID("_VinDis"), ID_ORAN = Shader.PropertyToID("_Oran"), ID_LK = Shader.PropertyToID("_LutKatki");
        RenderTextureFormat bicim, maskeBicim;
        readonly List<PlayerView> pvListe = new List<PlayerView>(); readonly RenderTexture[] rt = new RenderTexture[4];
        readonly List<Transform> figurler = new List<Transform>(); readonly Dictionary<Transform, Renderer[]> figurR = new Dictionary<Transform, Renderer[]>(); float figurBak;
        public static string Durum = "kurulmadı";

        public static void Kur(Camera cam, GameRoot root)
        {
            if (cam == null || Ornek != null) return;
            var sh = Resources.Load<Shader>("shader/BirdieSonIslem"); if (sh == null) sh = Shader.Find("Hidden/Birdie/SonIslem");
            if (sh == null || !sh.isSupported) { Durum = "gölgelendirici yok"; return; }
            var s = cam.gameObject.AddComponent<SonIslem>(); s.cam = cam; s.root = root; s.mat = new Material(sh) { hideFlags = HideFlags.DontSave };
            s.cb = new CommandBuffer { name = "son_islem_kaynak" };
            s.bicim = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float) ? RenderTextureFormat.RGB111110Float
                : SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
            s.maskeBicim = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8) ? RenderTextureFormat.R8 : RenderTextureFormat.ARGB32;
            s.enabled = false; Ornek = s; Durum = "hazır";
        }

        // Kort kurulunca: adı listede olan ağlar parlama kaynağıdır (tek yer; CourtView'de her nesneye ayrı kayıt yok).
        public static void ParlakTopla(Transform kort)
        {
            Parlak.Clear(); if (kort == null) return;
            foreach (var r in kort.GetComponentsInChildren<Renderer>(true)) if (PARLAK_AD.Contains(r.gameObject.name)) Parlak.Add(r);
        }

        // Kalite.Update her kare çağırır (bileşen kapalıyken kendi Update'i koşmaz).
        public static void Denetle()
        {
            var s = Ornek; if (s == null) return;
            bool mac = s.root != null && (s.root.ekran == Ekran.Oyun || s.root.ekran == Ekran.Bitti);
            bool ac = Zorla == 1 || Zorla < 0 && Kalite.Basamak == 2 && mac;
            if (s.enabled != ac) s.enabled = ac;
            Durum = ac ? "açık" : Kalite.Basamak < 2 ? "kapalı (basamak " + Kalite.Basamak + ")" : "kapalı (menü)";
        }

        void OnDestroy() { if (mat != null) Destroy(mat); if (lut != null) Destroy(lut); if (cb != null) cb.Release(); if (Ornek == this) Ornek = null; }

        // ---- oyuncu/tüy elipsleri ----
        void FigurleriTazele()
        {
            figurBak = Time.unscaledTime + .5f; figurler.Clear();
            if (root == null) return;
            pvListe.Clear(); root.SahneOyunculari(pvListe);   // 2026-12-22 akıcılık: yarım saniyede bir bütün sahne ağacı (kort, tribün, kemikler) taranıyordu
            foreach (var pv in pvListe)
            {
                if (pv.hakem || !pv.gameObject.activeInHierarchy) continue;   // hakemler oturur, kuralın konusu oyuncu (r414: hakem sınırları ekranın iki yanını kaplıyordu)
                var p = pv.transform.position; if (Mathf.Abs(p.x) > 9 || Mathf.Abs(p.z) > 12 || p.y > 4 || p.y < -2) continue;   // vitrin/afiş figürleri kortun dışında
                figurler.Add(pv.transform);
            }
            if (root.shuttle != null) figurler.Add(root.shuttle.transform);
            foreach (var t in figurler) if (!figurR.ContainsKey(t))
                {
                    var l = new List<Renderer>(); foreach (var r in t.GetComponentsInChildren<Renderer>(false)) if (r is MeshRenderer || r is SkinnedMeshRenderer) l.Add(r);
                    figurR[t] = l.ToArray();
                }
            if (figurR.Count > 24) { var sil = new List<Transform>(); foreach (var k in figurR.Keys) if (k == null || !figurler.Contains(k)) sil.Add(k); foreach (var k in sil) figurR.Remove(k); }
        }
        static readonly Vector3[] kose = new Vector3[8];
        Vector4 Elips(Transform t, Renderer[] rs, bool tuy)
        {
            bool var = false; Bounds b = default(Bounds);
            // Tüy: yalnız gövdesi (ShuttleView'in altında yer gölgesi, iniş halkası ve ayak izleri de var; r421'de elips kort ortasına
            // düşüyordu). Gövdenin çevresinde 70 cm'lik küp: hayalet kopyalar ve hızlı uçuşta bir karelik kayma da içinde.
            if (tuy && root != null && root.shuttle != null) { b = new Bounds(root.shuttle.BodyPos, Vector3.one * .7f); var = true; rs = null; }
            if (rs != null) foreach (var r in rs) if (r != null && r.enabled && r.gameObject.activeInHierarchy) { if (!var) { b = r.bounds; var = true; } else b.Encapsulate(r.bounds); }
            if (!var) b = new Bounds(t.position, Vector3.zero);
            Vector3 c = b.center, e = b.extents;
            for (int i = 0; i < 8; i++) kose[i] = c + new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z);
            float x0 = 9, y0 = 9, x1 = -9, y1 = -9; bool on = false;
            for (int i = 0; i < 8; i++)
            {
                var v = cam.WorldToViewportPoint(kose[i]); if (v.z <= 0) continue; on = true;
                x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y);
            }
            if (!on || x1 < -.1f || x0 > 1.1f || y1 < -.1f || y0 > 1.1f) return Vector4.zero;
            // Kutunun köşeleri elipsin içinde kalsın: yarıçap = yarı boy × √2 × 1,1 pay (+ en az 1,5 % ekran)
            float rx = (x1 - x0) * .5f * 1.55f + .015f, ry = (y1 - y0) * .5f * 1.55f + .015f;
            return new Vector4((x0 + x1) * .5f, (y0 + y1) * .5f, rx, ry);
        }
        void MaskeKur()
        {
            if (Time.unscaledTime > figurBak) FigurleriTazele();
            int n = 0;
            for (int i = 0; i < figurler.Count && n < maske.Length; i++)
            {
                var t = figurler[i]; if (t == null) continue; Renderer[] rs; figurR.TryGetValue(t, out rs);
                var m = Elips(t, rs, root != null && root.shuttle != null && t == root.shuttle.transform); if (m.z <= 0) continue; maske[n++] = m;
            }
            for (int i = n; i < maske.Length; i++) maske[i] = Vector4.zero;
            for (int i = 0; i < maske.Length; i++) mat.SetVector(MASKE_ID[i], maske[i]);
        }
        // Ekran turu ölçümü: oyuncu elipsleri (uv) — EkranTuru silüet ölçümü aynı bölgeyi okur.
        public Vector4[] Elipsler() { MaskeKur(); return (Vector4[])maske.Clone(); }

        // ---- LUT (kodlanmış uzayda, 32³ şerit) ----
        void LutKur(string saha)
        {
            if (lut != null && lutSaha == saha) return;
            Ton t; if (!TON.TryGetValue(saha ?? "salon", out t)) t = TON["salon"];
            const int N = 32; if (lut == null) { lut = new Texture2D(N * N, N, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave }; }
            var px = new Color32[N * N * N];
            for (int g = 0; g < N; g++) for (int b = 0; b < N; b++) for (int r = 0; r < N; r++)
                    {
                        var c = Derece(new Vector3(r / (N - 1f), g / (N - 1f), b / (N - 1f)), t);
                        px[g * N * N + b * N + r] = new Color32((byte)Mathf.RoundToInt(Mathf.Clamp01(c.x) * 255), (byte)Mathf.RoundToInt(Mathf.Clamp01(c.y) * 255), (byte)Mathf.RoundToInt(Mathf.Clamp01(c.z) * 255), 255);
                    }
            lut.SetPixels32(px); lut.Apply(false); lutSaha = saha;
        }
        // Tek renk için ayar (LUT'un kaynağı; tool/sonislem_lut.py aynı formülü önce/sonra tablosu için kullanır).
        public static Vector3 Derece(Vector3 c, string saha) { Ton t; if (!TON.TryGetValue(saha ?? "salon", out t)) t = TON["salon"]; return Derece(c, t); }
        static Vector3 Derece(Vector3 c, Ton t)
        {
            float l = .2126f * c.x + .7152f * c.y + .0722f * c.z;
            c = new Vector3(l, l, l) + (c - new Vector3(l, l, l)) * t.doy;                       // doygunluk
            c = new Vector3(S(c.x, t.s), S(c.y, t.s), S(c.z, t.s));                                 // yumuşak S eğrisi (uçlar sabit)
            float gl = (1 - l) * (1 - l), il = l * l;                                                // bölünmüş ton
            c += new Vector3(-.004f, 0, .010f) * gl * (1 - Mathf.Max(0, t.sicak)) + new Vector3(.012f, .004f, -.008f) * il * (1 + t.sicak);
            return c;
        }
        static float S(float x, float k) { x = Mathf.Clamp01(x); float s = x * x * (3 - 2 * x); return x + (s - x) * k; }

        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            if (mat == null) { Graphics.Blit(src, dst); return; }
            string saha = CourtView.SonSaha ?? Ayar.saha; LutKur(saha);   // kariyerde kort turun mekânından gelir, Ayar.saha değil
            Ton t; if (!TON.TryGetValue(saha ?? "salon", out t)) t = TON["salon"];
            mat.SetVector(ID_ESIK, new Vector4(ESIK, DIZ, DIZ * 2, .25f / DIZ));
            mat.SetFloat(ID_GUC, t.bloom); mat.SetFloat(ID_YAY, YAYILMA); mat.SetFloat(ID_VIN, VINYET); mat.SetFloat(ID_VIC, VIN_IC); mat.SetFloat(ID_VDS, VIN_DIS);
            mat.SetFloat(ID_ORAN, src.width / (float)Mathf.Max(1, src.height)); mat.SetFloat(ID_LK, 1); mat.SetTexture(ID_LUT, lut);
            MaskeKur();
            int w = Mathf.Max(1, src.width / 2), h = Mathf.Max(1, src.height / 2);
            // 1) parlama kaynağı maskesi: ışık/pano ağları yarım çözünürlükte düz beyaz
            var kaynak = RenderTexture.GetTemporary(w, h, 0, maskeBicim, RenderTextureReadWrite.Linear);
            cb.Clear(); cb.SetRenderTarget(kaynak); cb.ClearRenderTarget(false, true, Color.clear);
            cb.SetViewProjectionMatrices(cam.worldToCameraMatrix, cam.projectionMatrix);
            int say = 0;
            for (int i = 0; i < Parlak.Count; i++) { var r = Parlak[i]; if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue; cb.DrawRenderer(r, mat, 0, 4); say++; }
            if (say > 0) Graphics.ExecuteCommandBuffer(cb); else { var on = RenderTexture.active; RenderTexture.active = kaynak; GL.Clear(false, true, Color.clear); RenderTexture.active = on; }
            mat.SetTexture(ID_KAYNAK, kaynak);
            // 2) ön süzgeç + aşağı/yukarı zinciri (yarım → 1/16)
            const int SEVIYE = 4; int n = 0;
            rt[0] = RenderTexture.GetTemporary(w, h, 0, bicim, RenderTextureReadWrite.Linear); rt[0].filterMode = FilterMode.Bilinear;
            Graphics.Blit(src, rt[0], mat, 0); n = 1;
            for (int i = 1; i < SEVIYE; i++)
            {
                int ww = Mathf.Max(1, w >> i), hh = Mathf.Max(1, h >> i); if (ww < 8 || hh < 8) break;
                rt[i] = RenderTexture.GetTemporary(ww, hh, 0, bicim, RenderTextureReadWrite.Linear); rt[i].filterMode = FilterMode.Bilinear;
                Graphics.Blit(rt[i - 1], rt[i], mat, 1); n = i + 1;
            }
            for (int i = n - 1; i > 0; i--) Graphics.Blit(rt[i], rt[i - 1], mat, 2);
            // 3) birleştirme
            mat.SetTexture(ID_BLOOM, rt[0]);
            Graphics.Blit(src, dst, mat, 3);
            for (int i = 0; i < n; i++) RenderTexture.ReleaseTemporary(rt[i]);
            RenderTexture.ReleaseTemporary(kaynak);
        }
    }
}
