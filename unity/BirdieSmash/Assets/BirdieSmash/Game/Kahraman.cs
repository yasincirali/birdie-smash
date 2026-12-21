// Menü kahramanı (2026-12-22, Konsept 03 menü revizyonu, paralel parça; yasin 22 Ara 00:54: "menülerde oyuncunun kendi seçtiği
// karakter görünsün, maskot da olsa, ve havalı dursun"). Oyna/Profil/sonuç/Şampiyon Yolu bantları için ortak 3B kahraman çizimi:
// oyuncunun KENDİ karakteri (Oyuncak 3B ve dört beden tipi, Tüycük, hamamböcekleri, kedi, tavşan, panda, robot; Sprint gelince o da,
// çünkü yalnız PlayerView.Build'i çağırır) saydam zeminli bir RT'ye BİR KEZ çizilir. Pozlar yalnız oyunun kendi kliplerinden ve
// katmanlarından gelir (yeni kemik açısı yok; yasin 21 Ara: eklemler ve bilek insan anatomisinin dışına çıkmaz, sağ elle gerçek
// badminton):
//   Smac   : sıçrayarak smaçın temastan hemen önceki tepe karesi (jump klibi + Dolap'ta seçili smaç hareketi, PlayerView.ShowSmac)
//   Sevinc : Dolap'ta seçili maç sonu sevincinin zirvesi (PlayerView.ShowSevinc, kazanma ekranı)
//   Kayip  : "nefes": eller dizde soluklanma (oyunun kendi kayıp/dinlenme tepkisi, Afiş ve maçta zaten oynuyor)
//   Rakip  : rakibin kendi görünüşü, afiş duruşu (raket omuzda), oyuncuya dönük
// Görünüş: alçak üç çeyrek kamera (aşağıdan ~12° yukarı bakar), karakter kareyi doldurur; arkadan ince limon (#C9EE4B) ve mavi
// (#7DBEFF) kenar ışığı, önden-solda yumuşak anahtar ışık. Işıma/bloom/parlama patlaması YOK (yasin 19 Ara: efekt ayak işini ve
// vuruşu örtmez): kenar ışığı yalnız noktasal ışıkla, malzemeye dokunmadan. Kadraj modelin kendi pişirilmiş köşelerinden ölçülür
// (kulak, anten, raket kesilmez; Portre'nin baş kadrajındaki kulak ayıklaması burada yok, bütün beden sığar).
// Bütçe (Portre ile aynı kural): anahtar (poz + model + görünüş + seçili hareket) değişmedikçe aynı RT döner, her karede çizim yok.
// 540×720 ≈ 1,5 MB her biri, en çok 6 (≈ 9 MB); güncel "ben" anahtarları (üç poz) atılmaz. Hazir* çizmez (dokunuş karesine FBX
// kurulumu düşmesin), Isit() menü durgunken çağrılır ve çağrı başına en çok bir poz çizer. Düşük bellekte Bosalt().
// Hareketi azalt: kare durağan bir resimdir, hareket yok; sıçrama/sevinç pozu tam çizilsin diye çizim süresince Ayar.reduce kapalı
// tutulur ve hemen geri konur (maç ve Dolap önizlemesi kuralı değişmez).
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class Kahraman
    {
        public enum Poz { Smac, Sevinc, Kayip }
        public const int EN = 540, BOY = 720;
        public static readonly Color KENAR_LIMON = new Color(0xC9 / 255f, 0xEE / 255f, 0x4B / 255f), KENAR_MAVI = new Color(0x7D / 255f, 0xBE / 255f, 1f);
        static readonly Vector3 YER = new Vector3(700, 0, 0);   // Portre +600, Vitrin +500, Afiş −500
        const int SINIR = 6;
        const float FOV = 30, BAKIS = 12, PAY = .045f;   // dikey görüş, aşağıdan yukarı bakış (°), kenar payı (kare oranı)
        const float SMAC_U = .40f;      // sıçramanın ilerlemesi: temas (.47) öncesi, raket başın üstünde yüklü
        const float SMAC_BAS = .35f;    // PlayerView.ShowSmac döngü başı (hazırlık)
        const string KAYIP = "nefes";
        static Transform kok; static Camera kam; static Light anahtar, limon, mavi;
        static readonly Dictionary<string, RenderTexture> rt = new Dictionary<string, RenderTexture>();
        static readonly List<string> sira = new List<string>();
        static readonly string[] benSon = new string[3];

        // ---- oyuncunun kendi karakteri ----
        public static Texture Benim(Poz p) { string a = BenAnahtar(p); RenderTexture t; if (Var(a, out t)) return t; return Ekle(a, Ciz(PlayerView.Benim(), true, p, PozId(p), null)); }
        public static Texture BenimHazir(Poz p) { RenderTexture t; return Var(BenAnahtar(p), out t) ? t : null; }
        // Menü durgunken çağrılır (ör. schedule.Every(300)): eksik ilk pozu çizer, çizdiyse true. Sıra: Smac (Oyna/Profil), Sevinc, Kayip.
        public static bool Isit()
        {
            foreach (Poz p in new[] { Poz.Smac, Poz.Sevinc, Poz.Kayip }) { RenderTexture t; if (!Var(BenAnahtar(p), out t)) { Benim(p); return true; } }
            return false;
        }

        // ---- rakip (Şampiyon Yolu, Rakip Defteri) ----
        public static Texture Rakip(Style st)
        {
            if (st == null) return null; var g = RakipGor(st); string a = RakipAnahtar(st, g); RenderTexture t;
            if (Var(a, out t)) return t; return Ekle(a, Ciz(g, false, Poz.Smac, RakipAks(st), st));
        }
        public static Texture RakipHazir(Style st) { if (st == null) return null; RenderTexture t; return Var(RakipAnahtar(st, RakipGor(st)), out t) ? t : null; }

        // Düşük bellek (Cokme.DusukBellek): güncel "ben" pozları dışında hepsi bırakılır.
        public static void Bosalt()
        {
            for (int i = sira.Count - 1; i >= 0; i--) { var e = sira[i]; if (System.Array.IndexOf(benSon, e) >= 0) continue; Birak(e); sira.RemoveAt(i); }
        }

        // Ekran turu (EkranTuruKahraman): önbelleğe girmeyen tek çizim; çağıran yok eder. Görünüş verilir (her model × poz).
        public static RenderTexture Deneme(PlayerView.Gorunum g, Poz p, string id = null) { return Ciz(g, true, p, id ?? PozId(p), null); }
        public static RenderTexture DenemeRakip(Style st) { return st == null ? null : Ciz(RakipGor(st), false, Poz.Smac, RakipAks(st), st); }
        // Ekran turu raporu: son çizimin kadrajı (karakterin karedeki yüksekliği ve genişliği, oran) ve köşe sayısı.
        public static string SonKadraj = "-";
        // Ekran turu: smaç anı ve figür yönü denemesi (−1 / NaN = varsayılan).
        public static float TestSmacU = -1, TestYon = float.NaN;

        // ---- seçimler ----
        static string Secim(string kat) { string v; return Ayar.KOZ.TryGetValue(kat, out v) && v != null ? v : Kozmetik.Varsayilan(kat); }
        static string PozId(Poz p) { return p == Poz.Smac ? Secim(Kozmetik.SMAC) : p == Poz.Sevinc ? Secim(Kozmetik.MAC_SONU) : KAYIP; }
        static string BenAnahtar(Poz p) { string a = "kh|" + (int)p + "|" + PozId(p) + "|" + Ayar.model + PlayerView.Benim().Anahtar(); benSon[(int)p] = a; return a; }
        static PlayerView.Gorunum RakipGor(Style st) { return PlayerView.Rakip(st, Kit.Hex(Match.OpRenk(st, Ayar.FORMA))); }
        static string RakipAnahtar(Style st, PlayerView.Gorunum g) { return "khr|" + PlayerView.ModelAd(g) + st.id + st.isim + st.ad + g.Anahtar(); }
        // Rakip raket omuzda (Afiş'in Smaşçı hareketi). r478: "kavus" (Duvar) kollar kavuşukken raketin kafası yüzün önüne geliyordu; kahraman
        // karesinde yüz görünmeli, bütün rakipler omuz duruşunda.
        static string RakipAks(Style st) { return "omuz"; }
        // Sevincin çizilecek anı: zafer sıçrayışın tepesinde, zıpla dönüşün sonunda (sırt kameraya dönmesin), danslar zirvede,
        // ötekiler kollar kalkınca biraz sonra (en çok döngünün sonundan .3 sn önce).
        static float SevincAn(string id)
        {
            if (id == "zafer") return .42f;
            if (id == "zipla") return .56f;
            if (PlayerView.Dans(id)) return PlayerView.SevincZirve(id);
            return Mathf.Min(PlayerView.SevincZirve(id) + .15f, PlayerView.SevincSure(id) - .3f);
        }

        static bool Var(string a, out RenderTexture t) { return rt.TryGetValue(a, out t) && t != null && t.IsCreated(); }
        static void Birak(string a) { RenderTexture o; if (rt.TryGetValue(a, out o) && o != null) { o.Release(); Object.Destroy(o); } rt.Remove(a); }
        static Texture Ekle(string a, RenderTexture t)
        {
            Birak(a); if (t == null) return null;   // içeriği kaybolmuş eski RT önce bırakılır (Portre D6)
            rt[a] = t; sira.Remove(a); sira.Add(a);
            while (sira.Count > SINIR)
            {
                int ei = -1; for (int i = 0; i < sira.Count; i++) if (System.Array.IndexOf(benSon, sira[i]) < 0) { ei = i; break; }
                if (ei < 0) break; Birak(sira[ei]); sira.RemoveAt(ei);
            }
            return t;
        }

        static void Kur()
        {
            if (kok != null) return;
            var g = new GameObject("kahraman"); Object.DontDestroyOnLoad(g); kok = g.transform;
            var cg = new GameObject("kahraman_kamera"); cg.transform.SetParent(kok, false); kam = cg.AddComponent<Camera>();
            kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = new Color(0, 0, 0, 0); kam.fieldOfView = FOV;
            kam.nearClipPlane = .05f; kam.farClipPlane = 20; kam.enabled = false; kam.allowHDR = false; kam.allowMSAA = true;
            anahtar = Isik("kahraman_anahtar", new Color(1f, .93f, .84f), 1.9f, 4);
            limon = Isik("kahraman_limon", KENAR_LIMON, 4.2f, 3.2f);
            mavi = Isik("kahraman_mavi", KENAR_MAVI, 4.6f, 3.2f);
        }
        static Light Isik(string ad, Color c, float guc, float menzil)
        {
            var lg = new GameObject(ad); lg.transform.SetParent(kok, false); var l = lg.AddComponent<Light>();
            l.type = LightType.Point; l.color = c; l.intensity = guc; l.range = menzil; l.shadows = LightShadows.None; l.renderMode = LightRenderMode.ForcePixel; l.enabled = false;
            return l;
        }

        static RenderTexture Ciz(PlayerView.Gorunum g, bool ben, Poz p, string id, Style st)
        {
            if (g == null) return null;
            Kur(); bool r0 = Ayar.reduce; PlayerView fig = null;
            try
            {
                Ayar.reduce = false;
                fig = PlayerView.Build(kok, PlayerView.ModelAd(g), ben, g.forma, false, g);
                float yon = !float.IsNaN(TestYon) ? TestYon : ben ? 26 : -26;   // üç çeyrek, kameraya dönük (yön 0 = kameraya); rakip ters yana
                if (!ben) { fig.ShowPoz(YER, yon, "idle", .25f); fig.AfisPoz(id, .8f, 1); }
                else if (p == Poz.Smac) fig.ShowSmac(YER, yon, id, SMAC_BAS + (TestSmacU >= 0 ? TestSmacU : SMAC_U) / Match.JUMP_HIZ);
                else fig.ShowSevinc(YER, yon, id, p == Poz.Kayip ? .6f : SevincAn(id));
                foreach (var r in fig.GetComponentsInChildren<Renderer>(true))
                    if (r.gameObject.name == "golge" || r.gameObject.name == "takim_disk" || r is TrailRenderer || r is ParticleSystemRenderer) r.enabled = false;
                return Cek(fig.transform);
            }
            catch (System.Exception e) { Debug.LogWarning("Birdie Smash kahraman çizilemedi: " + e.Message); return null; }
            finally { Ayar.reduce = r0; if (fig != null) { fig.gameObject.SetActive(false); fig.Sil(); } }
        }

        // r478: BakeMesh(useScale) yalnız ağın kendi ölçeğini alır, üst kemiklerin ölçeğini almaz; TRS(konum, dönüş, 1) ile figür
        // ölçülenden büyük çizildi, kayıp/dans karelerinde baş üstten kesildi. Ölçeksiz pişirme + localToWorldMatrix bütün zinciri alır.
        // Kadraj: figürün görünen ağlarının pişirilmiş köşeleri kamera uzayına alınır; uzaklık bütün köşeler payla sığacak kadar,
        // sonra açısal merkez kareye oturtulur (üç tur yeter). Figürün dışındaki (YER'den 2,5 m ötedeki) ağ sayılmaz (Portre r460).
        static readonly List<Vector3> kose = new List<Vector3>(16384), tmp = new List<Vector3>(8192);
        static RenderTexture Cek(Transform fig)
        {
            kose.Clear(); var m = new Mesh();
            try
            {
                foreach (var r in fig.GetComponentsInChildren<Renderer>())
                {
                    if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                    var c = r.bounds.center; if (Mathf.Abs(c.x - YER.x) > 2.5f || Mathf.Abs(c.z - YER.z) > 2.5f || r.bounds.size.y > 4) continue;
                    var sk = r as SkinnedMeshRenderer;
                    if (sk != null) { if (sk.sharedMesh == null) continue; sk.BakeMesh(m); m.GetVertices(tmp); var M = sk.transform.localToWorldMatrix; for (int i = 0; i < tmp.Count; i += 2) kose.Add(M.MultiplyPoint3x4(tmp[i])); continue; }
                    var mr = r as MeshRenderer; if (mr == null) continue; var mf = r.GetComponent<MeshFilter>(); if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) { Kutu(r.bounds); continue; }
                    mf.sharedMesh.GetVertices(tmp); var W = r.transform.localToWorldMatrix; for (int i = 0; i < tmp.Count; i += 2) kose.Add(W.MultiplyPoint3x4(tmp[i]));
                }
            }
            finally { Object.Destroy(m); }
            if (kose.Count == 0) Kutu(new Bounds(YER + Vector3.up * .9f, new Vector3(.8f, 1.8f, .5f)));
            Vector3 mn = kose[0], mx = kose[0]; foreach (var v in kose) { mn = Vector3.Min(mn, v); mx = Vector3.Max(mx, v); }
            var R = Quaternion.LookRotation(new Vector3(0, Mathf.Sin(BAKIS * Mathf.Deg2Rad), -Mathf.Cos(BAKIS * Mathf.Deg2Rad)));   // kamera +z'de, figüre ve hafif yukarı bakar
            var Ri = Quaternion.Inverse(R); Vector3 T = (mn + mx) * .5f; float oran = EN / (float)BOY;
            float tv = Mathf.Tan(FOV * .5f * Mathf.Deg2Rad) * (1 - 2 * PAY), th = tv * oran, d = 3;
            for (int tur = 0; tur < 3; tur++)
            {
                d = 0; foreach (var w in kose) { var l = Ri * (w - T); d = Mathf.Max(d, Mathf.Abs(l.y) / tv - l.z, Mathf.Abs(l.x) / th - l.z); }
                float ya = float.MaxValue, yu = float.MinValue, xa = float.MaxValue, xu = float.MinValue;
                foreach (var w in kose) { var l = Ri * (w - T); float z = l.z + d; if (z < .05f) continue; float y = l.y / z, x = l.x / z; ya = Mathf.Min(ya, y); yu = Mathf.Max(yu, y); xa = Mathf.Min(xa, x); xu = Mathf.Max(xu, x); }
                if (ya > yu) break;
                T += R * new Vector3((xa + xu) * .5f * d, (ya + yu) * .5f * d, 0);
            }
            kam.fieldOfView = FOV; kam.aspect = oran;
            int duzelt = Incelt(R, ref T, ref d, tv, th);
            kam.transform.SetPositionAndRotation(T - R * Vector3.forward * d, R);
            Vector3 ileri = R * Vector3.forward, sag = R * Vector3.right, ust = Vector3.up; float boyM = mx.y - mn.y;
            // anahtar önden-solda yukarıda; kenarlar figürün arkasında, iki yanda omuz hizasının biraz üstünde
            Vector3 orta = T; float h = Mathf.Max(boyM, .6f);
            anahtar.transform.position = orta - ileri * (1.2f * h) - sag * (.7f * h) + ust * (.55f * h);
            limon.transform.position = orta + ileri * (.45f * h) - sag * (.8f * h) + ust * (.35f * h);
            mavi.transform.position = orta + ileri * (.45f * h) + sag * (.8f * h) + ust * (.2f * h);
            anahtar.range = 2.6f * h + 1; limon.range = mavi.range = 1.9f * h + .6f;
            SonKadraj = "boy " + boyM.ToString("F2") + " m · en " + (mx.x - mn.x).ToString("F2") + " m · uzaklık " + d.ToString("F2") + " · köşe " + kose.Count + " · ince ayar " + duzelt + " " + IncelTani;
            var gec = RenderTexture.GetTemporary(EN, BOY, 16, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 4);
            anahtar.enabled = limon.enabled = mavi.enabled = true;
            try
            {
                kam.aspect = oran; kam.targetTexture = gec; kam.Render();
                var t = new RenderTexture(EN, BOY, 0, RenderTextureFormat.ARGB32) { name = "kahraman" }; t.Create();
                Graphics.Blit(gec, t); return t;
            }
            finally { kam.targetTexture = null; kam.ResetAspect(); anahtar.enabled = limon.enabled = mavi.enabled = false; RenderTexture.ReleaseTemporary(gec); }
        }
        // İnce ayar: köşe kadrajı bir kez küçük (135×180, MSAA'sız) çizilir, saydam olmayan piksellerin kutusu okunur; kutu kareyi
        // payıyla doldurana ve ortalanana dek kamera kaydırılır ve uzaklık ölçeklenir (en çok üç tur). Ölçülen, çizilenin kendisidir:
        // köşe ölçümü bir parçayı kaçırsa da (ölçekli üst kemik, sonradan eklenen eşya) baş ya da raket kesilmez. Çizim başına
        // en çok üç küçük geri okuma; kahraman anahtar değişmedikçe yeniden çizilmez.
        const int OW = 135, OH = 180; static Texture2D olcT; static string IncelTani = "";
        static int Incelt(Quaternion R, ref Vector3 T, ref float d, float tv, float th)
        {
            if (olcT == null) olcT = new Texture2D(OW, OH, TextureFormat.RGBA32, false);
            float tv0 = Mathf.Tan(FOV * .5f * Mathf.Deg2Rad), th0 = tv0 * (EN / (float)BOY); int n = 0; IncelTani = "";
            var gec = RenderTexture.GetTemporary(OW, OH, 16, RenderTextureFormat.ARGB32); var prev = RenderTexture.active;
            try
            {
                for (int tur = 0; tur < 3; tur++)
                {
                    kam.transform.SetPositionAndRotation(T - R * Vector3.forward * d, R);
                    kam.targetTexture = gec; kam.Render(); kam.targetTexture = null;
                    RenderTexture.active = gec; olcT.ReadPixels(new Rect(0, 0, OW, OH), 0, 0, false); RenderTexture.active = prev;
                    var px = olcT.GetPixels32(); int x0 = OW, x1 = -1, y0 = OH, y1 = -1;
                    for (int i = 0; i < px.Length; i++) if (px[i].a > 24) { int x = i % OW, y = i / OW; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
                    if (x1 < 0) { IncelTani += "boş"; break; }
                    float xa = ((x0) / (float)OW * 2 - 1) * th0, xu = ((x1 + 1) / (float)OW * 2 - 1) * th0, ya = ((y0) / (float)OH * 2 - 1) * tv0, yu = ((y1 + 1) / (float)OH * 2 - 1) * tv0;
                    float yari = Mathf.Max((yu - ya) * .5f / tv, (xu - xa) * .5f / th), cx = (xa + xu) * .5f, cy = (ya + yu) * .5f;
                    bool kenar = x0 == 0 || y0 == 0 || x1 == OW - 1 || y1 == OH - 1;
                    IncelTani += (tur > 0 ? "/" : "") + yari.ToString("F2") + (kenar ? "k" : "");
                    if (!kenar && Mathf.Abs(yari - 1) < .03f && Mathf.Abs(cx) < .012f && Mathf.Abs(cy) < .012f) break;
                    T += R * new Vector3(cx * d, cy * d, 0); d *= kenar ? Mathf.Max(yari, 1) * 1.25f : yari; n++;
                }
            }
            finally { kam.targetTexture = null; RenderTexture.active = prev; RenderTexture.ReleaseTemporary(gec); }
            return n;
        }
        static void Kutu(Bounds b) { for (int i = 0; i < 8; i++) kose.Add(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))); }
    }
}
