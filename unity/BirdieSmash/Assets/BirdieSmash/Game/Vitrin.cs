// 360° görünüm (HTML turAc/turKare; yasin 2026-10-23: "avatarımı 360 görmek isterim, raketimi görmek isterim").
// HTML'de Blender'da 24 açıdan çizilmiş sprite sayfası boyanıyordu; Unity'de aynı FBX ayrı bir kamerayla RenderTexture'a
// çizilir (sahneden 500 m uzakta, kortu görmez). Davranış HTML ile aynı: parmakla sürükleyince döner, bırakınca
// yavaşlayarak durur (v ·0,08^dt), boştayken 18°/sn döner (hareketi azalt açıkken dönmez), ok düğmeleri 15° çevirir.
// "Raketi incele": 0,6 sn geçişle raket öne gelir, kahraman açısında durur, boşta ±35° salınır (2026-11-08; eskiden 24°/sn tam tur); grip, kordaj ve çapraz tel rengi
// (RAK_RENK, tuytop_raket_gor) yalnız görünümdür. Yükseltmede o yuvanın parçası bir kez limona parlar (turParlat).
// 2026-10-26 karakter tasarımı (yasin: "yakın açıda görüp upgrade lenecekleri için"): yakın plan (odak) Yüz (baş + saç),
// Ayak (ayakkabılar), Tutuş (el + raket sapı). Hedef nokta her karede kemikten okunur (figür döndükçe izlenir), kamera
// üstel yumuşatmayla (~0,4 sn) kayar; hareketi azaltta anında geçer. Tutuşta kendi kendine dönme durur ve figür eli kameraya
// dönük açıya gelir: el eksenden uzakta, dönerken kamera onu izlemeye kalkarsa görüntü baş döndürür. Yüz ve Ayak eksende,
// orada dönme sürer (saçı ve ayakkabıyı 360° görmek işin kendisi). poz: tutuş görünümünde vuruş klibinin temas pozu
// (Forehand drive, Backhand bh_drive, File net, Servis serve). Deneme (deneTip/deneSac/deneAyk): alınmamış bir öğeyi
// vitrinde giydirir, kayda yazılmaz; Soyunma odasından çıkınca (Kapat) silinir.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public class Vitrin : MonoBehaviour
    {
        public static readonly Dictionary<string, string> RAK_RENK = new Dictionary<string, string> {
            {"beyaz","#f2f2ee"},{"siyah","#26262b"},{"kirmizi","#e23b3b"},{"limon","#d8ff5a"},{"mavi","#3b7be2"},{"turuncu","#ff8a2a"},{"pembe","#e8508f"},{"mor","#8a5ae2"}};
        public static readonly string[] RAK_SIRA = { "beyaz", "siyah", "kirmizi", "limon", "mavi", "turuncu", "pembe", "mor" };
        public static readonly Dictionary<string, string> RAK_AD = new Dictionary<string, string> {
            {"beyaz","Beyaz"},{"siyah","Siyah"},{"kirmizi","Kırmızı"},{"limon","Limon"},{"mavi","Mavi"},{"turuncu","Turuncu"},{"pembe","Pembe"},{"mor","Mor"}};
        static readonly Vector3 YER = new Vector3(500, 0, 0);
        public RenderTexture rt; Camera kam; PlayerView fig; Transform raketPivot; string anah;
        public float a, v, ra, rv, gec, hedefGec; public bool suruk; float figSonA; float parlaT = -1; int parlaK; List<Material> parlaMat;
        public const int TAM = 0, YUZ = 1, AYAK = 2, TUTUS = 3;
        public int odak { get; private set; }
        public string poz { get; private set; }
        // 2026-11-20 inceleme (fikir 22:06 #2): alınmamış model de önce vitrinde denenir; Ayar.model ve maç figürü değişmez.
        public string deneModel;
        public string deneTip, deneSac, deneAyk, deneSapka, deneYuz, deneSevinc, deneMacSonu, deneSirt, deneSmac, deneKol, deneBel, deneAyak, deneBiyik;   // sevinç denemeleri figürü değiştirmez, önizlemede oynar
        // Kozmetik kategorisine göre deneme alanı (kategori → alan eşlemesi tek yerde; "ayakkabi" ayakkabı modeli).
        public string DeneAl(string kat) { return kat == Kozmetik.TIP ? deneTip : kat == Kozmetik.SAC ? deneSac : kat == Kozmetik.SAPKA ? deneSapka : kat == Kozmetik.YUZ ? deneYuz : kat == Kozmetik.SEVINC ? deneSevinc : kat == Kozmetik.MAC_SONU ? deneMacSonu : kat == Kozmetik.SIRT ? deneSirt : kat == Kozmetik.KOL ? deneKol : kat == Kozmetik.BEL ? deneBel : kat == Kozmetik.AYAK ? deneAyak : kat == Kozmetik.BIYIK ? deneBiyik : kat == Kozmetik.SMAC ? deneSmac : deneAyk; }
        public void DeneYaz(string kat, string id) { if (kat == Kozmetik.TIP) deneTip = id; else if (kat == Kozmetik.SAC) deneSac = id; else if (kat == Kozmetik.SAPKA) deneSapka = id; else if (kat == Kozmetik.YUZ) deneYuz = id; else if (kat == Kozmetik.SEVINC) deneSevinc = id; else if (kat == Kozmetik.MAC_SONU) deneMacSonu = id; else if (kat == Kozmetik.SIRT) deneSirt = id; else if (kat == Kozmetik.KOL) deneKol = id; else if (kat == Kozmetik.BEL) deneBel = id; else if (kat == Kozmetik.AYAK) deneAyak = id; else if (kat == Kozmetik.BIYIK) deneBiyik = id; else if (kat == Kozmetik.SMAC) deneSmac = id; else deneAyk = id; }
        Transform bBas, bEl, bParmak; readonly List<Transform> bAyak = new List<Transform>(); Renderer bGrip, bTel, bSac, bGovde, bYuz; Vector3 camS, hedefS; bool camVar;
        public PlayerView Fig { get { return fig; } }   // ekran turu tanısı (VaryantOzet)
        public Camera Kam { get { return kam; } }       // ekran turu: bölge rengi vitrin RT'sinden örneklenir (2026-10-27)

        public static Vitrin Build(Transform root)
        {
            var g = new GameObject("vitrin"); g.transform.SetParent(root, false); var vt = g.AddComponent<Vitrin>();
            // 2026-10-27 performans turu 2: dönen figürün silüeti MSAA'sız RT'de her karede merdivenleniyordu (18°/sn dönüş, kenar
            // pırpırı). Kalite basamağına göre 4×/2×/yok; çok örnekli tampon iOS'ta "memoryless" (yalnız çözülmüş görüntü bellekte:
            // 512×720×4 B×4 örnek ≈ 5,6 MB karo belleğinde kalır, RAM'e yazılmaz). Afiş de aynı.
            vt.rt = YeniRt(512, 720);   // ilk boy; Dolap kutusu ölçülünce Cozunurluk kutunun piksel boyuna getirir
            var cg = new GameObject("vitrin_kamera"); cg.transform.SetParent(g.transform, false); vt.kam = cg.AddComponent<Camera>();
            vt.kam.targetTexture = vt.rt; vt.kam.clearFlags = CameraClearFlags.SolidColor; vt.kam.backgroundColor = new Color(0x1E / 255f, 0x46 / 255f, 0x99 / 255f, 0);   // 2026-12-22 Konsept 03 bitiş: saydam; arkada soyunma odası görseli (SoyunmaOdasi, k3_soyunma)   // 2026-12-22 Konsept 03: kart laciverti (zemin #123576 üstünde panel)
              // 2026-11-22 Stadyum Pop: panel lacivert-mavisi (mor vitrin mavi menüde tek sıcak leke kalıyordu)   // 2026-10-27 yön C: kart rengi (eski koyu camgöbeği #0e1d20 menüde tek soğuk leke kalıyordu)
            vt.kam.fieldOfView = 30; vt.kam.nearClipPlane = .05f; vt.kam.farClipPlane = 20; vt.kam.enabled = false;
            // dolgu ışığı: noktasal, kamera yanında (sahnenin tavan lambaları buraya ulaşmaz)
            var lg = new GameObject("vitrin_isik"); lg.transform.SetParent(g.transform, false); lg.transform.position = YER + new Vector3(-1.5f, 3, 3); var l = lg.AddComponent<Light>(); l.type = LightType.Point; l.range = 12; l.intensity = 1.6f;
            // 2026-10-31 sanat paketi 1 (yasin "yap"): Dolap düz mor zeminde figür "boşlukta" duruyordu. Üç şey sahne kurar:
            // (1) arkada sıcak kenar ışığı: silüet zeminden ayrılır (saç/omuz kenarı); (2) yerde yumuşak güneş rengi spot:
            // figür bir sahnenin üstünde durur, gölge quad'ı bunun içinde okunur; (3) başın arkasında geniş, soluk mor hale:
            // düz renk yerine derinlik. Hepsi Sprites/Default ve tek noktasal ışık; ek gölge/post yok (bütçe §7.3).
            var kg = new GameObject("vitrin_kenar"); kg.transform.SetParent(g.transform, false); kg.transform.position = YER + new Vector3(1.3f, 2.3f, -1.8f);
            var kl = kg.AddComponent<Light>(); kl.type = LightType.Point; kl.range = 5.5f; kl.intensity = 1.25f; kl.color = Kit.Hex("#FFD7A3"); kl.shadows = LightShadows.None;
            var tex = Kit.RadialTex();
            var spot = Kit.Prim(PrimitiveType.Quad, "vitrin_spot", g.transform, YER + new Vector3(0, .002f, 0), new Vector3(2.6f, 2.6f, 1), Kit.Clear(new Color(1f, .82f, .45f, .16f), tex));
            spot.transform.rotation = Quaternion.Euler(90, 0, 0); spot.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var hale = Kit.Prim(PrimitiveType.Quad, "vitrin_hale", g.transform, YER + new Vector3(0, 1.25f, -2.2f), new Vector3(5.5f, 5.5f, 1), Kit.Clear(new Color(.62f, .78f, 1f, .40f), tex));   // 2026-11-22 Stadyum Pop: mor hale yerine salon ışığı mavisi
            hale.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            hale.SetActive(false);   // 2026-12-22: soyunma odası görseli tepeden kendi ışığını taşıyor; mavi hale görselin üstünde sis gibi duruyordu
            g.SetActive(false); return vt;
        }

        // 2026-10-31 (yasin: "görsel değişiklik menüsünde raket ve karakter net gözükmüyor"): RT sabit 512×720 dikeydi, Dolap'ta
        // ekran genişliğinde yatay kutuda ScaleAndCrop ile ~2,3× büyütülüp üstü altı kırpılıyordu (3× iPhone'da kutu ~1179×900 px).
        // RT artık kutunun gerçek piksel boyunda, uzun kenar kalite basamağına göre sınırlı (1600/1280/960; bellek: 1600×1200
        // renk ~7,3 MB, MSAA tamponu memoryless). Boy %6'dan az değişirse RT yeniden kurulmaz (düzen titremesi).
        public void Cozunurluk(float pw, float ph)
        {
            if (float.IsNaN(pw) || float.IsNaN(ph) || pw < 32 || ph < 32) return;
            float ust = Kalite.Basamak == 2 ? 1600 : Kalite.Basamak == 1 ? 1280 : 960, k = Mathf.Min(1, ust / Mathf.Max(pw, ph));
            int w = Mathf.Max(256, Mathf.RoundToInt(pw * k)), h = Mathf.Max(256, Mathf.RoundToInt(ph * k));
            if (rt != null && Mathf.Abs(w - rt.width) < rt.width * .06f && Mathf.Abs(h - rt.height) < rt.height * .06f) return;
            var eski = rt; rt = YeniRt(w, h); kam.targetTexture = rt;
            // 2026-11-19 (yasin: "büyütme ikonuna ilk bastığımda pembe ekran geldi, ekrana tıklayınca gitti"): kamera figür durunca
            // kapanıyor (durgun ≥ 2); yeni RT hiç çizilmeden ekranda kalıyor, ilk dokunuşa kadar boş bellek (pembe) görünüyordu.
            // Eski kare yeni RT'ye ölçeklenip kopyalanır (aynı karede boşluk yok) ve kamera bir sonraki karede yeniden çizer.
            if (eski != null) { Graphics.Blit(eski, rt); eski.Release(); Destroy(eski); }
            durgun = 0;
        }
        static RenderTexture YeniRt(int w, int h)
        {
            return new RenderTexture(w, h, 16) { name = "vitrin", antiAliasing = Kalite.Basamak == 2 ? 4 : Kalite.Basamak == 1 ? 2 : 1, memorylessMode = RenderTextureMemoryless.MSAA | RenderTextureMemoryless.Depth };
        }

        // 2026-11-27 inceleme (fikir 07:06 #5): her Dolap girişinde 3 sn tam tur vardı; kombin denemek için sık gelip giden oyuncu
        // her seferinde bekliyordu. Tam tur oturumun ilk açılışında (tanıtım), sonrakilerde 0,45 sn "yerine oturma" (−50° → −20°).
        static bool turGosterildi;
        public void Ac()
        {
            gameObject.SetActive(true); kam.enabled = true; durgun = 0; acT = Ayar.reduce ? 1 : 0; figBos = 0; salYapildi = false;
            acSure = turGosterildi ? OTURMA_SURE : ACILIS_SURE; acTur = turGosterildi ? OTURMA_ACI : 360;
            if (!Ayar.reduce) { a = Kahraman0 - acTur; turGosterildi = true; }
            Yenile();
        }
        // Sevinç önizlemesi (2026-11-01): id verilince figür o hareketi döngüde yapar; null = boşta. Sevinç sayfasından çıkınca silinir.
        public string sevinc; float sevincT; [System.NonSerialized] public float TestSevincT = -1;   // ekran turu: sevinç anını sabitler (CI kare hızı değişken)
        public static float TestSmacT = -1;   // ekran turu: smaç hareketi önizlemesinin saati sabit (kare hızı CI'da düşük)
        // smacId: "smac:" önekli önizlemenin kimliği bir kez ayrılır (2026-11-11 inceleme #5: önceden her karede Substring = GC).
        string smacId;
        // Dans seçilince imza motifi (2026-11-12, Sfx.Dans): Vitrin GameRoot'u tanımıyor, ses kancası GameRoot'tan bağlanır.
        public static System.Action<string> DansSes;
        public void Sevinc(string id) { if (sevinc != id && id != null && DansSes != null && PlayerView.Dans(id)) DansSes(id); if (sevinc != id) sevincT = 0; sevinc = id; smacId = id != null && id.StartsWith("smac:") ? id.Substring(5) : null; if (id == null) ShowStaticSifirla(); }
        void ShowStaticSifirla() { if (fig != null) fig.ShowStatic(YER, a, 0); }
        // 2026-11-13 inceleme (fikir 07:05 #3): derinlik de "memoryless" (her çizimde temizlenir, sonra okunmaz; karo GPU'da derinlik
        // belleği ve bant genişliği gider). Maç başında (GameRoot.MacBasla, perde arkası) RT bırakılır: maç boyunca ~10–15 MB
        // boş durmasın (eski cihazda arka plana atınca jetsam riski). Nesne ve UI bağı kalır; Ac() kamerayı açınca Unity RT'yi
        // kendiliğinden yeniden ayırır ve aynı karede, UI'dan önce çizer. Sekme değişiminde bırakılmaz (dönüşte yeniden ayırma takılması).
        public void Bosalt() { if (rt != null && rt.IsCreated()) { rt.Release(); Bosaltildi = true; } }
        // Menü durgunken UiKok yalnız maçta bırakılan RT'yi geri ayırır (hiç açılmamış Dolap için bellek baştan ayrılmasın).
        [System.NonSerialized] public bool Bosaltildi;
        public void RtIsit() { Bosaltildi = false; if (rt != null && !rt.IsCreated()) rt.Create(); }
        public void Kapat() { yakin = 1; kisiyor = false; kisOdakVar = false; sevinc = null; smacId = null; kam.enabled = false; suruk = false; gec = hedefGec = 0; parca = null; raKay = false; odak = TAM; RaketGoster(); poz = null; deneModel = null; deneTip = deneSac = deneAyk = deneSapka = deneYuz = deneSevinc = deneMacSonu = deneSirt = deneSmac = deneKol = deneBel = deneAyak = deneBiyik = null; camVar = false; gameObject.SetActive(false); }
        // Yakın plan seç (aynı odağa ikinci dokunuş Soyunma odasında Tüm boy'a döner). Tutuşa girerken el kameraya döner.
        public void Odak(int o, string klip = null)
        {
            o = Mathf.Clamp(o, TAM, TUTUS); if (o != TAM) hedefGec = 0;
            if (o == TUTUS && odak != TUTUS) { a = TUTUS_ACI * El; v = 0; }
            if (o != odak) yakin = 1; odak = o; poz = o == TUTUS ? klip : null; RaketGoster();
        }
        // 2026-11-30 inceleme (fikir 02:06 #2): Yüz yakın planında durağan pozun raketi başın üstünde, kafası ve sapı
        // denenen şapka/saç/yüzü örtüyordu. Raket figürde, sağ elde kalır (kural); yalnız o odakta çizilmez. Portre aynı
        // nedenle raketi gizler. enabled yalnız odak ya da figür değişince yazılır (karede değil).
        readonly List<Renderer> figRaket = new List<Renderer>();
        void RaketGoster() { bool ac = odak != YUZ; foreach (var r in figRaket) if (r != null) r.enabled = ac; }
        const float OTURMA_SURE = .45f, OTURMA_ACI = 30f;
        float acSure = ACILIS_SURE, acTur = 360;
        const float KAHRAMAN_ACI = -20, ACILIS_SURE = 3f, BAKIN_BEKLE = 6f, BAKIN_GENLIK = 20f, BAKIN_SURE = 4f;   // tepe hız ≈ 180°/sn açılış, ≈31°/sn salınım
        float acT = 1, figBos, salMerkezF; bool salYapildi;
        // Raketli kol hep kameraya yakın yanda: solakta duruş açıları yan aynası (2026-12-24).
        static float El { get { return Ayar.solak ? -1 : 1; } } static float Kahraman0 { get { return KAHRAMAN_ACI * El; } } bool figSolak;
        // 2026-12-01 inceleme (fikir 12:06 #2): Oyuncunu seç'te hazır oyuncu (ya da Rastgele) seçilince figür tek karede başka
        // biri oluyordu, hata gibi okunuyordu. Aynı 0,45 sn "yerine oturma" (−50° → −20°) bu anda da oynar: değişim "yeni oyuncum"
        // diye gelir ve figür kurulum karesini örter. Yeni eğri/ayırma yok. Hareketi azaltta yok (açı hemen kahraman açısında).
        public void Oturt()
        {
            if (Ayar.reduce) return;
            acSure = OTURMA_SURE; acTur = OTURMA_ACI; acT = 0; a = Kahraman0 - acTur; v = 0; figBos = 0; salYapildi = false;
        }
        // Ok düğmesi / Sırt sekmesi açıyı elle koyar: açılış turu biter, o açı kalır (salınım yine o açının çevresinde).
        public void AciKoy(float x) { a = x; v = 0; acT = 1; figBos = 0; salYapildi = false; }
        void FigurBos(float dt)
        {
            if (acT < 1) { acT = Mathf.Min(1, acT + dt / acSure); float e = acSure < ACILIS_SURE ? 1 - (1 - acT) * (1 - acT) : Mathf.SmoothStep(0, 1, acT); a = Kahraman0 - acTur * (1 - e); if (acT >= 1) a = Kahraman0; return; }
            if (salYapildi) return;
            if (figBos <= BAKIN_BEKLE) salMerkezF = a; figBos += dt; if (figBos <= BAKIN_BEKLE) return;
            float t = (figBos - BAKIN_BEKLE) / BAKIN_SURE;
            if (t >= 1) { a = salMerkezF; salYapildi = true; return; }
            a = salMerkezF + BAKIN_GENLIK * Mathf.Sin(t * 2 * Mathf.PI);
        }
        const float TUTUS_ACI = -35, SEVINC_ACI = -20;   // sağ el (raket) kameraya dönük, gövde 3/4 (solakta × El)
        // Ekipman ya da raket görünümü değişince figürü yeniden boya (anahtar: görünümün özeti).
        public void Yenile()
        {
            var g = PlayerView.Benim();
            if (deneTip != null) g.tip = deneTip; if (deneSac != null) g.sacModel = deneSac; if (deneAyk != null) g.aykModel = deneAyk; if (deneSapka != null) g.sapka = deneSapka; if (deneYuz != null) g.yuz = deneYuz; if (deneSirt != null) g.sirt = deneSirt; if (deneKol != null) g.kol = deneKol; if (deneBel != null) g.bel = deneBel; if (deneAyak != null) g.ayak = deneAyak; if (deneBiyik != null) g.biyik = deneBiyik;
            string mdl = deneModel ?? Ayar.model, k = mdl + g.Anahtar();
            if (k == anah && fig != null) return; anah = k;
            if (figSolak != g.solak) { figSolak = g.solak; if (fig != null) { a = -a; v = 0; acT = 1; SirtAg.Kesme++; } }   // el değişti: raketli kol yine öndedir
            if (fig != null) fig.Sil(); if (raketPivot != null) Destroy(raketPivot.gameObject);
            fig = PlayerView.Build(transform, mdl, true, g.forma, false, g); fig.transform.position = YER;
            fig.ShowStatic(YER, 0, 0);
            // raket kopyası: rijit raket parçaları (deri ağı olmayan, etiketi raket kanalında) pivotun altına
            raketPivot = new GameObject("raket360").transform; raketPivot.SetParent(transform, false);
            // 2026-10-30 (yasin: "raketi incele dediğimizde raketin iskeleti gözükmüyor, sadece başı ve grip kısmı"): kopya
            // eskiden boyama kanalından (kanal[1]: cerceve/grip/tel/tel2) kuruluyordu; şaft ve boğaz (raket_koyu__koyu) kendi
            // FBX rengini koruduğu için o kanalda değil, incelemede raket havada kopuk bir kafa ile sap gibi kalıyordu. Artık
            // raketin bütün rijit parçaları (adı raket_ ile başlayan, deri ağı olmayan) alınır.
            var parts = new List<Renderer>();
            if (fig.Model != null) foreach (var r in fig.Model.GetComponentsInChildren<Renderer>(true))
                if (!(r is SkinnedMeshRenderer) && r.enabled && r.gameObject.name.StartsWith("raket_")) parts.Add(r);
            if (parts.Count == 0) foreach (var r in fig.kanal[1]) if (!(r is SkinnedMeshRenderer)) parts.Add(r);
            figRaket.Clear(); figRaket.AddRange(parts);
            if (parts.Count > 0)
            {
                var b = parts[0].bounds; foreach (var r in parts) b.Encapsulate(r.bounds);
                Vector3 grip = b.center, head = b.center;
                foreach (var r in parts) { string t = PlayerView.Etiket(r.gameObject.name); if (t == "grip") grip = r.bounds.center; if (t == "tel") head = r.bounds.center; }
                raketPivot.position = YER + new Vector3(0, 1.1f, 0);
                var ic = new GameObject("ic").transform; ic.SetParent(raketPivot, false);
                foreach (var r in parts) { var c = Instantiate(r.gameObject, r.transform.position, r.transform.rotation, ic); c.name = r.gameObject.name; c.transform.localScale = r.transform.lossyScale; foreach (Transform ch in c.transform) Destroy(ch.gameObject); }
                // raketin ortası pivota, sap aşağı / kafa yukarı
                foreach (Transform ch in ic) ch.position += raketPivot.position - b.center;
                var ax = (head - grip).sqrMagnitude > 1e-6f ? (head - grip).normalized : Vector3.up; ic.localRotation = Quaternion.FromToRotation(ax, Vector3.up);
                float boy = Mathf.Max(b.size.x, b.size.y, b.size.z); raketBoy = boy;
                ParcaOlc(ic);
            }
            raketPivot.gameObject.SetActive(false);
            RaketGoster();   // kopyalardan sonra: kapalı renderer kopyaya da kapalı geçerdi
            OdakKemikleri();
        }
        // Yakın plan noktaları: baş, ayaklar, raketi tutan elin kemiği, raket sapı ve kafası (PlayerView.Calibrate ile aynı ad kuralları).
        void OdakKemikleri()
        {
            bBas = null; bEl = null; bParmak = null; bAyak.Clear(); bGrip = null; bTel = null; bSac = null; bGovde = null; bYuz = null; if (fig == null || fig.Model == null) return;
            bSac = fig.SacRenderer();
            foreach (var t in fig.Model.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant(); if (n.Contains("__")) continue;
                if (bBas == null && (n == "head" || n.EndsWith(" head"))) bBas = t;
                if (n.Contains("foot") && !n.Contains("step") && !n.Contains("ik") && !n.Contains("roll")) bAyak.Add(t);
                bool sag = n.EndsWith(".r") || n.EndsWith("_r") || n.Contains(" r ") || n.Contains("right");
                if (bEl == null && (fig.Solak ? n.EndsWith("_l") : sag) && n.Contains("hand") && !n.Contains("ik") && !n.Contains("slot")) bEl = t;
                if (bParmak == null && n == (fig.Solak ? "middle_01_l" : "middle_01_r")) bParmak = t;
            }
            foreach (var r in fig.Model.GetComponentsInChildren<Renderer>(true)) { if (bGovde == null && PlayerView.Etiket(r.gameObject.name) == "govde") bGovde = r; if (r.gameObject.name.StartsWith("sp_yuz")) bYuz = r; }
            foreach (var r in fig.kanal[1])
            {
                if (r == null) continue; string e = PlayerView.Etiket(r.gameObject.name);
                if (bGrip == null && e == "grip") bGrip = r; if (bTel == null && e == "tel") bTel = r;
            }
        }
        // 2026-10-26 (r13 incelemesi): yakın planların uzaklığı kutunun gerçek en-boyuna göre. RT dikey (512×720) ama
        // Soyunma odasında yatay kutuda ScaleAndCrop ile gösteriliyor; görünen dikey açı kutu genişledikçe daralır (büyük yazıda
        // kutu %30 boy, daha da geniş). Eski sabit uzaklıkla Ayak planında yalnız çorap görünüyor, ayakkabı kesiliyordu.
        // kutuOran = kutu genişlik/yükseklik, kutuAlt = alttaki düğmelerin (Yüz·Ayak·Tutuş + oklar) kapladığı oran; ikisini
        // SoyunmaOdasi düzen değişince yazar. Hedef düğmelerin üstündeki boş alana doğru kaydırılır (yarısından biraz fazlası:
        // düğmeler yarı saydam, tamamen kaçmak nesneyi küçültür).
        public float kutuOran = 1.2f, kutuAlt = .35f;
        const float TAN15 = .26795f;   // fieldOfView 30 → yarım açı 15°
        void Gorus(out float gx, out float gy)
        {
            float ro = rt.width / (float)rt.height, ba = Mathf.Max(.2f, kutuOran);
            gx = TAN15 * Mathf.Min(ro, ba); gy = TAN15 * Mathf.Min(1, ro / ba);
        }
        // yariY/yariX: kadrajda kalması gereken yarı yükseklik/genişlik (metre). Dönen: uzaklık ve bakışın aşağı kayması.
        float Uzaklik(float yariY, float yariX, out float kayma)
        {
            float gx, gy; Gorus(out gx, out gy); float pay = Mathf.Clamp(kutuAlt, 0, .6f) * .6f;
            float d = Mathf.Max(yariY / (gy * (1 - pay)), yariX / gx); kayma = d * gy * pay; return d;
        }
        // Odağın kamera konumu ve bakış noktası (dünya). Boy oranlı: her beden tipinde aynı kadraj.
        // 2026-11-16 inceleme (fikir 22:05 #6): OdakPoz her kare koşuyor (kamera kapalıyken de); baş/ayak odağında
        // GetComponentsInChildren her kare yeni dizi ayırıyordu (Dolap'ta şapka/ayakkabı denerken dakikalarca GC). Ayırmasız
        // List aşırı yüklemesi tek tamponu yeniden kullanır; giydirme değişince önbellek tutmaya gerek kalmaz (her kare taze).
        static readonly List<Renderer> rTampon = new List<Renderer>(32);
        void OdakPoz(out Vector3 cam, out Vector3 hedef)
        {
            float boy = bBas != null ? Mathf.Max(.8f, bBas.position.y - YER.y) : 1.8f; float kay;
            // 2026-11-19 (yasin: "default hâlinde de oyuncuyu tümden daha iyi görebilmeliyim"): tüm boy sabit 6,2 m uzaklıktı; kutuya
            // bakmadan ~3,3 m yükseklik gösterdiği için figür kutunun yarısı kadardı. Artık ayaktan kaldırılmış raketin ucuna kadar
            // (+ küçük pay) pencere kurulur ve Uzaklik kutunun oranına ve alttaki düğmelere göre çözer: figür kutuyu doldurur.
            // Bakış yönü eskisiyle aynı (hafif yukarıdan, karşıdan); en çok 6,2 m (çok geniş kutuda eskisinden küçük olmaz).
            {
                float alt0 = YER.y - .04f * boy, ust0 = YER.y + 1.4f * boy, kayT;
                var hT = new Vector3(YER.x, (alt0 + ust0) * .5f, YER.z);
                float dT = Mathf.Min(6.2f, Uzaklik((ust0 - alt0) * .5f, .48f * boy, out kayT));
                hedef = hT - Vector3.up * kayT;
                // 2026-12-23 (r882, r903): iri başlı hamamböceğinde büyücü külahının ucu kadrajın üstünden taşıyordu. Şapkanın tepesi görünen üst kenarı
                // (hedef + UZAK_TAM · uzaklık · düşey görüş) aşarsa alt kenar yerinde kalır, pencere tepeye kadar büyür; sığan şapkada kadraj aynen.
                var sk = odak == TAM && fig != null ? fig.AksesuarKok : null;
                if (sk != null && sk.gameObject.activeInHierarchy)
                {
                    float gx, gy, tp = float.MinValue; Gorus(out gx, out gy); sk.GetComponentsInChildren(false, rTampon); foreach (var r in rTampon) if (r.enabled) tp = Mathf.Max(tp, r.bounds.max.y);
                    float yari = UZAK_TAM * dT * gy, alt = hedef.y - yari; tp += .08f * boy;
                    if (tp > hedef.y + yari) { hedef.y = (tp + alt) * .5f; dT = (tp - alt) * .5f / (UZAK_TAM * gy); }
                }
                cam = hedef + new Vector3(0, .1f / 6.2f * dT, dT);
            }
            if (odak == YUZ && bBas != null)
            {   // baş + saç (afro, topuz kesilmesin): yarı yükseklik ~16 cm
                var h = bBas.position + Vector3.up * .06f * boy; float yy = .09f * boy, yx = .08f * boy;
                // 2026-10-27 oyuncak oranı (~3,4 baş boyu): pencere boy oranlıydı, iri başta yüz ve saç kadrajdan taşıyordu.
                // Baş büyükse (baş kemiğinden ten tepesine > %14 boy; gerçek oranlı modellerde ~%10, kadraj aynen) pencere
                // başın kendisinden kurulur: çene (kemiğin 0,62·üst altı) ile tepe (+%12 saç payı) arası.
                float bu; if (IriBas(boy, out bu))
                {
                    float alt0 = bBas.position.y - .62f * bu, ust0 = bBas.position.y + 1.12f * bu;
                    h = new Vector3(bBas.position.x, (alt0 + ust0) * .5f, bBas.position.z); yy = (ust0 - alt0) * .5f; yx = .8f * bu;
                }
                // 2026-10-29 Tüycük: baş ve gövde tek yumurta; yüz (gözler) baş kemiğinin altında, boyun hizasında. Baş kemiğinden
                // kurulan pencere gözleri kesip yumurtanın tepesini gösteriyordu. Pencere model biriminden (baş kemiği dinlenmede
                // .78; tuycuk.py): gülüşün altı .54 ile perçem tepesi 1,10 arası.
                if (Tuycuk)
                {
                    float u = (bBas.position.y - YER.y) / .78f, alt0 = YER.y + .54f * u, ust0 = YER.y + 1.10f * u;
                    h = new Vector3(bBas.position.x, (alt0 + ust0) * .5f, bBas.position.z); yy = (ust0 - alt0) * .5f; yx = .30f * u;
                }
                // 2026-10-27 (r42 menu_karakter_sac_deneme): Afro denenince saçın tepesi kadrajın üstünden taşıyordu; sabit pencere
                // kısa saça göre kuruluydu, hacimli saç kesilince kısa kesimden ayırt edilmiyordu. Pencere açık saç parçasının
                // tepesini kapsayacak kadar yukarı büyür, alt kenar (yüz) yerinde kalır; kısa saçta eski kadraj birebir (yalnız büyür).
                if (bSac != null && bSac.gameObject.activeInHierarchy)
                {
                    var sb = bSac.bounds; float ust = sb.max.y + .015f * boy, alt = h.y - yy;   // alt kenar (yüz) yerinde kalır
                    if (ust > h.y + yy) { float yeniY = (ust - alt) * .5f; h.y = (ust + alt) * .5f; yy = Mathf.Max(yy, yeniY); }
                    // genişlik bilerek sabit: figür döndükçe dünya sınırı (AABB) yatayda değişir, kadraj nabız gibi atardı
                }
                // 2026-11-01 (r112 model_vitrin_sapka_*): taç dişleri, hale ve kulaklar saçın üstünde; pencere yalnız saça göre
                // büyüyünce hale kadraj dışında kaldı, taç yalnız dişlerinin ucuyla göründü. Aynı kural aksesuar köküne: pencere
                // takılı şapkanın tepesini de kapsayacak kadar yukarı büyür, yüz yerinde kalır. Şapka yokken kök yok, kadraj aynen.
                var ak = fig != null ? fig.AksesuarKok : null;
                if (ak != null && ak.gameObject.activeInHierarchy)
                {
                    float ust = float.MinValue;
                    ak.GetComponentsInChildren(false, rTampon); foreach (var r in rTampon) if (r.enabled) ust = Mathf.Max(ust, r.bounds.max.y);
                    ust += .06f * boy; float alt = h.y - yy;   // r115: .015 payla hale kadrajın üst kenarına yapıştı
                    if (ust > h.y + yy) { float yeniY = (ust - alt) * .5f; h.y = (ust + alt) * .5f; yy = Mathf.Max(yy, yeniY); }
                }
                float d = Uzaklik(yy, yx, out kay);
                cam = h + new Vector3(0, .05f, 1).normalized * d; hedef = h - Vector3.up * kay;
            }
            else if (odak == AYAK && bAyak.Count > 0)
            {   // r13: iki ayakkabı + biraz bilek, hafif önden-yandan ve yukarıdan (~25°); ayakkabı ortada. Eski kadraj (0,22 · 0,62
                // boy) kutuya kırpılınca 40 cm'lik bir pencere bırakıyor, çorap kutuyu dolduruyordu.
                Vector3 m = Vector3.zero; foreach (var t in bAyak) m += t.position; m /= bAyak.Count; m.y = YER.y + .06f * boy;
                // r14: .10/.15 boy hâlâ dardı (Oyuncak modelin ayakkabısı iri, ayaklar açık duruşta; öndeki ayak düğmelerin
                // altında kaldı). Pencere ~60 × 90 cm: iki ayakkabı ve bileğe kadar baldır.
                float yy = .17f * boy, yx = .26f * boy;
                // 2026-11-15 inceleme (r180: Oyuncak modelde kareyi baldırlar dolduruyor, ayakkabının burnu ve yanları dışarıda):
                // görünüm takılıysa kadraj iki ayakkabının mesh sınırından (Portre kartıyla aynı yol); değilse ayak kemiklerinin
                // yatay açıklığı pencereyi genişletir, merkez yere biraz iner. Hiçbiri yoksa eski oran yolu.
                Bounds kb = new Bounds(); bool sinir = false;
                if (fig != null && fig.AyakKok != null)
                    foreach (var p in fig.AyakKok) if (p != null && p.gameObject.activeInHierarchy) { p.GetComponentsInChildren(false, rTampon); foreach (var r in rTampon) if (r.enabled) { if (!sinir) { kb = r.bounds; sinir = true; } else kb.Encapsulate(r.bounds); } }
                if (sinir)
                {
                    m = kb.center; float e = kb.extents.magnitude;
                    yy = Mathf.Max(kb.extents.y * 1.6f, e * .75f); yx = Mathf.Max(e * 1.2f, .12f * boy);
                }
                else if (bAyak.Count > 1)
                {
                    float acik = 0; foreach (var a in bAyak) foreach (var b in bAyak) { var f = a.position - b.position; f.y = 0; acik = Mathf.Max(acik, f.magnitude); }
                    yx = Mathf.Max(yx, acik * .5f + .16f * boy); yy = Mathf.Max(yy, yx * .7f); m.y = YER.y + .04f * boy;
                }
                float d = Uzaklik(yy, yx, out kay);
                cam = m + new Vector3(.35f, .38f, .86f).normalized * d; hedef = m - Vector3.up * kay;
            }
            else if (odak == TUTUS && (bGrip != null || bEl != null)) TutusPoz(boy, out cam, out hedef);
            // 2026-12-03 (yasin: "Dolapta biraz daha zoom out başlamalı karakter ama istenirse zoom in yapılmalı"): tüm boy kutuyu
            // ağzına kadar dolduruyordu, şapka/ayakkabı yakın planı da yüzü kadrajdan taşıracak kadar sıkıydı (r331
            // menu_dolap_hedef_yap). Kamera aynı bakış çizgisinde geri çekilir: tüm boyda baş üstü ve ayak altında hava kalır,
            // yakın planda parça çevresiyle (baş + omuz, ayakkabı + bilek) görünür. Pencere hesapları aynen durur.
            // 2026-12-04 (yasin, menü son taraması: "Dolapta daha uzaktan görelim karakteri ve zoom in zoom out yapabilelim demiştik"):
            // 1.18 hâlâ yakın bulundu, tüm boy 1.4'e çekildi; iki parmakla kıstırma (SoyunmaOdasi) `yakin` çarpanını değiştirir.
            // Tutuş yakın planı aday açı seçimiyle kurulu, çarpan oraya uygulanmaz.
            // 2026-12-04 inceleme (fikir 22:09 #2): tüm boyda kıstırma gövde ortasına yaklaşıyordu; başın üstünde kıstıran yüzü,
            // ayakta kıstıran ayakkabıyı kadrajdan kaçırıyordu. Kıstırmanın başladığı yükseklik (KisOdak) yakınlaştıkça kadrajın
            // ortasına kayar; çarpan 1'e dönünce kadraj eski yerinde. Pan yok (tek parmak döndürmeye kalır).
            if (odak == TAM && yakin < 1 && kisOdakVar)
            {
                float k = Mathf.Clamp01((1 - yakin) / (1 - YAKIN_MIN)), p = (Mathf.Clamp(kisOdakY, YER.y, YER.y + 1.1f * boy) - hedef.y) * k;
                hedef.y += p; cam.y += p;
            }
            float uz = odak == TAM ? UZAK_TAM : odak == YUZ || odak == AYAK ? UZAK_PARCA : 1; if (odak != TUTUS) uz *= yakin; cam = hedef + (cam - hedef) * uz;
        }
        // Kıstırma başında parmak ortasının vitrin içindeki yeri (viewport 0..1) figürün düşey düzlemine indirilir.
        float kisOdakY; bool kisOdakVar;
        public void KisOdak(Vector2 vp)
        {
            kisOdakVar = false; if (kam == null || odak != TAM || hedefGec >= 1) return;
            var r = kam.ViewportPointToRay(new Vector3(vp.x, vp.y, 0)); var n = kam.transform.forward; n.y = 0;
            if (n.sqrMagnitude < 1e-4f) return; float t; if (!new Plane(-n.normalized, YER).Raycast(r, out t)) return;
            kisOdakY = r.GetPoint(t).y; kisOdakVar = true;
        }
        // 2026-12-04 inceleme (fikir 22:09 #1, apple-design doğrudan manipülasyon): kıstırma sürerken kamera parmağa 1:1 bağlı;
        // odak yayı (ω 13, ζ .68) burada parmağın ~0,45 sn arkasından gelip aşıyordu. Bırakınca ya da çift dokunuşla tüm boya
        // dönerken kısa süre kritik sönümlü yay (ζ 1): aşım yalnız momentumlu harekette olur, sınıra dönüşte olmaz.
        [System.NonSerialized] public bool kisiyor; [System.NonSerialized] public float sonumT;
        const float UZAK_TAM = 1.4f, UZAK_PARCA = 1.35f;
        // Kıstırma çarpanı: 1 = varsayılan kadraj, küçüğü yakın. Odak değişince ve Dolap kapanınca 1'e döner (yeni kadraj tahmin edilir kalsın).
        [System.NonSerialized] public float yakin = 1;
        public const float YAKIN_MIN = .45f, YAKIN_MAX = 1.5f;
        // Kadraj geçişi yaylı (2026-12-03, yasin: "cool bir animasyonla"; önerilen A "yaylı odak"): üstel yaklaşma hedefe sürünerek
        // varıyordu. Hafif az sönümlü yay (ω 13, ζ .68: ~0,45 sn, tek küçük aşım) kamerayı tek hamlede götürüp oturtur. Hedefe
        // varınca tam değere kilitlenir (durağan vitrin kamerayı kapatabilsin). Hareketi azaltta kesme (çağıran).
        Vector3 camV, hedefV;
        static void Yay(ref Vector3 x, ref Vector3 v, Vector3 hedef, float dt, float Z)
        {
            const float W = 13; dt = Mathf.Min(dt, .05f); int n = dt > .02f ? 2 : 1; float h = dt / n;
            for (int i = 0; i < n; i++) { v += (W * W * (hedef - x) - 2 * Z * W * v) * h; x += v * h; }
            if ((hedef - x).sqrMagnitude < 1e-7f && v.sqrMagnitude < 1e-5f) { x = hedef; v = Vector3.zero; }
        }
        bool Tuycuk { get { return fig != null && fig.PrefabAdi == "tuycuk"; } }
        // Baş kemiğinden ten tepesine yükseklik (gövde ağı sınırı; saç ayrı parça, dahil değil) boyun %14'ünden büyükse iri baş.
        bool IriBas(float boy, out float ust)
        {
            // 2026-12-22: Sprint'in başı ayrı ağ (sp_yuz); yalnız gövdeye bakınca pencere küçük kaldı, Kel saçta kadraj göze giriyordu.
            ust = bGovde != null && bBas != null ? (bYuz != null ? Mathf.Max(bYuz.bounds.max.y, bGovde.bounds.max.y) : bGovde.bounds.max.y) - bBas.position.y : 0; return ust > .14f * boy;
        }
        // r13: forehand'de sap kameraya doğru uzanıyor, yüzün önünü kesiyor, beş parmak okunmuyordu. Kamera artık sapa dik
        // bir yönden bakar (sap kadrajı yatay keser, el ve parmaklar yandan görünür) ve o dik yönlerden, figürün önüne ve
        // dışına en çok bakan, başı ya da gövdeyi elin önüne (perde) ya da hemen arkasına (yüz arkada) almayan seçilir.
        // 72 aday, poz durağan olduğu için seçim karede değişmez; sürükleyince kamera yumuşatmayla kayar.
        void TutusPoz(float boy, out Vector3 cam, out Vector3 hedef)
        {
            var gc = bGrip != null && (bGrip.gameObject.activeInHierarchy || bEl == null) ? bGrip.bounds.center : bEl.position;
            hedef = bEl != null && bGrip != null ? Vector3.Lerp(gc, bEl.position, .35f) : gc;
            Vector3 u = bTel != null && bTel.gameObject.activeInHierarchy ? bTel.bounds.center - gc : bEl != null ? gc - bEl.position : Vector3.up;
            u = u.sqrMagnitude > 1e-6f ? u.normalized : Vector3.up;
            Vector3 e1 = Vector3.Cross(u, Vector3.up); if (e1.sqrMagnitude < 1e-4f) e1 = Vector3.Cross(u, Vector3.forward); e1.Normalize(); var e2 = Vector3.Cross(u, e1);
            Vector3 dis = hedef - YER; dis.y = 0; dis = dis.sqrMagnitude > 1e-4f ? dis.normalized : Vector3.right;
            var tercih = (Vector3.forward * .8f + dis * .6f + Vector3.up * .2f).normalized;
            // oyuncak oranında el 1,45× (avuç ~15 cm): boy oranlı pencere eli kesiyordu; avuç boyundan kurulur (gerçek oranlıda aynen)
            float yyT = .075f * boy, yxT = .1f * boy, ustT; if ((IriBas(boy, out ustT) || Tuycuk) && bParmak != null && bEl != null)   // Tüycük: eldiven Oyuncak eli kadar iri
            { float pl = (bParmak.position - bEl.position).magnitude; yyT = Mathf.Max(yyT, 1.25f * pl); yxT = Mathf.Max(yxT, 1.65f * pl); }
            float kay; float d = Uzaklik(yyT, yxT, out kay); float gx, gy; Gorus(out gx, out gy);
            Vector3 bas = bBas != null ? bBas.position + Vector3.up * .06f * boy : YER + Vector3.up * .93f * boy, govde = bas - Vector3.up * .3f * boy;
            Vector3 en = tercih; float enP = -99;
            // r14: tam dik halkaya ±20° eğik iki halka eklendi (sap yine kadrajı keser ama baştan kaçacak yer artar); eğik küçük ceza.
            for (int i = 0; i < 72; i++)
            {
                float th = (i % 24) * Mathf.PI * 2 / 24; int j = i / 24 - 1; var dir = e1 * Mathf.Cos(th) + e2 * Mathf.Sin(th);
                if (j != 0) dir = (dir * Mathf.Cos(.35f) + u * (Mathf.Sin(.35f) * j)).normalized;
                float p = Vector3.Dot(dir, tercih) - (j != 0 ? .12f : 0);
                p -= Engel(bas, hedef, dir, d, .14f * boy, gx, gy, 1) + Engel(govde, hedef, dir, d, .2f * boy, gx, gy, 0);
                if (dir.y < -.35f) p -= .5f; if ((hedef + dir * d).y < YER.y + .15f) p -= 1;
                if (p > enP) { enP = p; en = dir; }
            }
            cam = hedef + en * d; hedef -= Vector3.up * kay;
        }
        // Bir nokta kamera ile el arasında ve görüş çizgisine yakınsa perde (2); kadrajın içinde kalıyorsa (kadrajda: 1 ise)
        // 0,8 ceza. r14: forehand'de yüz elin yanında kadrajda kalıyordu; yalnız "tam arkada" bakmak yetmedi, baş kadrajın
        // herhangi bir yerinde olmasın. Gövde (forma) arka planda sorun değil, yalnız perde sayılır.
        static float Engel(Vector3 p, Vector3 hedef, Vector3 dir, float d, float yaricap, float gx, float gy, int kadrajda)
        {
            var v = p - hedef; float boyunca = Vector3.Dot(v, dir); float dik = (v - dir * boyunca).magnitude; float derin = d - boyunca;
            if (derin < .05f) return 0;
            if (boyunca > 0 && dik < yaricap * 1.3f) return 2;
            if (kadrajda == 1 && (dik - yaricap * .6f) / derin < Mathf.Max(gx, gy) * 1.1f) return .8f;
            return 0;
        }
        float raketBoy = .7f;

        // ---- Raket tezgâhı (2026-10-30, Dolap › Raket; öneri artifact "bölge kamerası + parlayan çerçeve") ----
        // Araştırma (Wilson Custom Racket Shop): raket bölgelere ayrılır, seçilen bölge büyük görünür. Parça seçilince kendi
        // dönüş durur, raket o parçayı en iyi gösteren açıya yumuşakça döner (kordaj tam karşıdan, grip ve şaft yandan, kafa şekli
        // hafif açıdan) ve kamera o bölgeye yaklaşır; parça bir kez limona parlar. Sürükleyerek döndürmek yine serbest.
        // Ölçüler kopya kurulurken pivot uzayında bir kez alınır (raket rijit). Hareketi azaltta geçiş anında, parlama yok.
        string parca; float raHedef; bool raKay, rakVar; Vector3 rakCamS, rakHedefS; string[] parlaEt;
        readonly Dictionary<string, Bounds> parcaB = new Dictionary<string, Bounds>(); Vector3 yuzN = Vector3.forward;
        public string Parca { get { return parca; } }
        static readonly Dictionary<string, string[]> PARCA_ET = new Dictionary<string, string[]> {
            { "kafa", new[] { "cerceve" } }, { "cerceve", new[] { "cerceve" } }, { "saft", new[] { "koyu" } }, { "grip", new[] { "grip" } }, { "kordaj", new[] { "tel", "tel2" } } };
        // parçanın en iyi göründüğü açı: yüz normaline göre (0 = kordaj tam karşıda)
        static readonly Dictionary<string, float> PARCA_ACI = new Dictionary<string, float> { { "kafa", 12 }, { "cerceve", 55 }, { "saft", 70 }, { "grip", 80 }, { "kordaj", 0 } };
        void ParcaOlc(Transform ic)
        {
            parcaB.Clear();
            foreach (var r in ic.GetComponentsInChildren<Renderer>())
            {
                string e = PlayerView.Etiket(r.gameObject.name); if (e == "") continue; var bw = r.bounds;
                var lb = new Bounds(raketPivot.InverseTransformPoint(bw.center), Vector3.zero);
                foreach (var k in new[] { -1, 1 }) foreach (var l in new[] { -1, 1 }) foreach (var m in new[] { -1, 1 }) lb.Encapsulate(raketPivot.InverseTransformPoint(bw.center + Vector3.Scale(bw.extents, new Vector3(k, l, m))));
                Bounds o; if (parcaB.TryGetValue(e, out o)) { o.Encapsulate(lb); parcaB[e] = o; } else parcaB[e] = lb;
            }
            // kordaj yüzü: tel ağının köşelerinin yatay (xz) dağılımında en dar yön (pivot uzayında; raket ekseni pivotun Y'si).
            // 2026-10-30: ilk sürüm mesh kutusunun en ince eksenini alıyordu; ekran turunda kordaj ve kafa yakın planı raketi
            // yandan (çizgi gibi), grip/şaft yakın planı yüzden gösterdi: o eksen yüzün içindeydi (90° kayma). Köşe dağılımı
            // FBX eksen ve ölçek kuralından bağımsız.
            double sxx = 0, szz = 0, sxz = 0, mx = 0, mz = 0; int n = 0; var pts = new List<Vector3>();
            foreach (var r in ic.GetComponentsInChildren<MeshFilter>())
            {
                string e = PlayerView.Etiket(r.gameObject.name); if ((e != "tel" && e != "tel2") || r.sharedMesh == null) continue;
                foreach (var v in r.sharedMesh.vertices) pts.Add(raketPivot.InverseTransformPoint(r.transform.TransformPoint(v)));
            }
            foreach (var q in pts) { mx += q.x; mz += q.z; n++; }
            if (n > 8)
            {
                mx /= n; mz /= n;
                foreach (var q in pts) { double dx = q.x - mx, dz = q.z - mz; sxx += dx * dx; szz += dz * dz; sxz += dx * dz; }
                // 2x2 kovaryansın küçük öz değerinin öz vektörü
                double tr = sxx + szz, det = sxx * szz - sxz * sxz, l = tr / 2 - System.Math.Sqrt(System.Math.Max(0, tr * tr / 4 - det));
                var nv = System.Math.Abs(sxz) > 1e-12 ? new Vector3((float)(l - szz), 0, (float)sxz) : (sxx < szz ? Vector3.right : Vector3.forward);
                if (nv.sqrMagnitude > 1e-12f) yuzN = nv.normalized;
            }
        }
        // 2026-10-30 r80: kopyalar "raket_tel__tel(Clone)" adını alıyordu, Etiket "tel(Clone)" döndü; hiçbir parça tanınmadı,
        // yüz normali varsayılan (ileri) kaldı, parça kadrajları da tüm rakete düştü (kafa/kordaj yandan, grip/şaft yüzden göründü).
        // Kopyanın adı aslınınki yapılır (yukarıda Instantiate).
        // Parça seç (null = tüm raket: eski 360° dönüş). parla: aynı parça yeniden seçilse de parlasın (şekil değişince).
        // Raket görünümüne girişte kahraman açısı: "kafa" kadrajı (kordaj yüzü kameraya hafif açılı, 3/4). Ürün vitrinlerinin
        // varsayılanı; dönen raket gözün oturacağı anı kaçırıyordu (inceleme 2026-11-08 #4).
        const float SALINIM_BEKLE = 3f, SALINIM_GENLIK = 35f, SALINIM_W = 10f / SALINIM_GENLIK;   // tepe hız = genlik × w = 10°/sn
        public float bosT; float salMerkez;   // bosT: dokunuşsuz süre; oklar (SoyunmaOdasi.VitrinCevir) sıfırlar
        public void RaketKahraman()
        {
            float phi = Mathf.Atan2(yuzN.x, yuzN.z) * Mathf.Rad2Deg; raHedef = -phi + PARCA_ACI["kafa"]; raKay = true; rv = 0; bosT = 0;
        }
        public void RaketParca(string p, bool parla = false)
        {
            if (p != null && !PARCA_ET.ContainsKey(p)) p = null; bool yeni = p != parca; parca = p;
            if (p != null && (yeni || parla))
            {
                float phi = Mathf.Atan2(yuzN.x, yuzN.z) * Mathf.Rad2Deg; raHedef = -phi + PARCA_ACI[p]; raKay = true; rv = 0;
                if (!Ayar.reduce) { parlaK = 1; parlaEt = PARCA_ET[p]; parlaT = 0; parlaMat = null; }
            }
            if (p == null && yeni) { raKay = false; }
            durgun = 0;
        }
        // Tezgâhta dokunulan parça (viewport 0..1, yarıçap viewport genişliği oranı): en yakın parça merkezi.
        public string ParcaYeri(Vector2 vp, float yaricap)
        {
            if (raketPivot == null || !raketPivot.gameObject.activeInHierarchy) return null; string en = null; float enD = yaricap * yaricap;
            foreach (var kv in new[] { new KeyValuePair<string, string>("grip", "grip"), new KeyValuePair<string, string>("koyu", "saft"), new KeyValuePair<string, string>("tel", "kordaj"), new KeyValuePair<string, string>("cerceve", "cerceve") })
            {
                Bounds b; if (!parcaB.TryGetValue(kv.Key, out b)) continue; var p = kam.WorldToViewportPoint(raketPivot.TransformPoint(b.center)); if (p.z < 0) continue;
                float dx = p.x - vp.x, dy = (p.y - vp.y) * kam.aspect, d = dx * dx + dy * dy; if (kv.Key == "cerceve") d *= 1.6f;   // çerçeve kordajla aynı merkezde: kordaj öne
                if (d < enD) { enD = d; en = kv.Value; }
            }
            return en;
        }
        // Tezgâh kamerası: parça yoksa eski kadraj (tüm raket), varsa parçanın kutusuna göre (alt düğme payı Uzaklik'ta).
        void ParcaPoz(out Vector3 cam, out Vector3 hedef)
        {
            hedef = raketPivot.position; cam = hedef + new Vector3(0, 0, raketBoy * 2.4f + .2f); Bounds b;
            // r81/r83: kafa, kordaj ve çerçeve tel kutusuyla (çerçeve kutusu şaftı da kapsadığı için kafa küçük kalıyordu); grip sap
            // kapağı ve şaftın başıyla (yalnız siyah bir çubuk görünüyordu)
            string et = parca == "kordaj" || parca == "kafa" || parca == "cerceve" ? "tel" : parca != null ? PARCA_ET[parca][0] : null;
            if (et == null || !parcaB.TryGetValue(et, out b)) return;
            var m = raketPivot.TransformPoint(b.center); var sz = b.size; float kay;
            // raket dikey: kutunun Y'si ekranda dikey; yatayda kalan en büyük eksen
            // r81 kadraj payı: kordaj ve kafa telden %40 geniş (çerçeve tüpü ve parıltı sığsın), şaft tamamı, grip boyunun %80'i
            // ve yanında yer (yalnız siyah bir çubuk görünüyordu)
            bool ince = parca == "grip" || parca == "saft";
            float yy = sz.y * .5f * (parca == "grip" ? 1.7f : parca == "saft" ? 1.05f : parca == "cerceve" ? 1.6f : 1.4f), yx = Mathf.Max(sz.x, sz.z) * .5f * 1.4f;
            if (ince) yx = Mathf.Max(yx, yy * .45f);
            float d = Uzaklik(Mathf.Max(.02f, yy), Mathf.Max(.02f, yx), out kay);
            cam = m + new Vector3(0, .06f, 1).normalized * d; hedef = m - Vector3.up * kay;
        }
        // Figürdeki raketin RT içindeki yeri (viewport 0..1; HTML TUR.rkE): Hud rakete dokunuşu (sürüklemeden) raket ekranına çevirir.
        public bool RaketYeri(out Vector2 vp)
        {
            vp = Vector2.zero; if (fig == null || gec > .01f) return false; bool var_ = false; Bounds b = new Bounds();
            foreach (var r in fig.kanal[1]) { if (r == null) continue; if (!var_) { b = r.bounds; var_ = true; } else b.Encapsulate(r.bounds); }
            if (!var_) return false; var p = kam.WorldToViewportPoint(b.center); if (p.z < 0) return false; vp = new Vector2(p.x, p.y); return true;
        }

        // 2026-11-13 inceleme #6: her dokunuşta yeni sözlük kurulmasın.
        static readonly Dictionary<string, int> PARLA_KANAL = new Dictionary<string, int> { { "raket", 1 }, { "tel", 1 }, { "grip", 1 }, { "bileklik", 3 }, { "bant", 2 }, { "forma", 0 } };
        public void Parlat(string yuva)
        {
            if (Ayar.reduce) return; int kn;
            if (!PARLA_KANAL.TryGetValue(yuva, out kn)) return; parlaK = kn; parlaT = 0; parlaMat = null;
        }

        // Raket görünümünde raket yüzü en açık açı; geçişte kamera figürden rakete kayar.
        void Update()
        {
            if (fig == null) return; float dt = EkranTuru.MenuDt >= 0 ? EkranTuru.MenuDt : Mathf.Min(.05f, Time.unscaledDeltaTime); bool rm = Ayar.reduce;
            // 2026-11-13 inceleme #3: figür artık durmadan 18°/sn dönmüyor. Dönen figürün yarı süresi sırtıydı (şapka, yüz,
            // Tüy harcanan eşya arkada) ve açı her kare değiştiği için "durağan vitrin çizilmez" kuralı hiç devreye girmiyordu:
            // Dolap açıkken 4× MSAA RT her kare çiziliyordu. Şimdi: açılışta bir tam tur (ilk izlenim, 3 sn yumuşak), sonra
            // 3/4 kahraman açısında durur; 6 sn dokunuşsuzlukta bir kez ±20° "bakın" salınımı, yine durur. Sürüklenirse
            // oyuncunun bıraktığı açı kalır. Durunca alttaki kural kamerayı kapatır. Raketteki 8 Kas kuralıyla aynı aile.
            if (!suruk)
            {
                if (Mathf.Abs(v) > 2) { v *= Mathf.Pow(.08f, dt); a += v * dt; acT = 1; figBos = 0; salYapildi = false; }
                else { v = 0; if (!rm && hedefGec == 0 && odak != TUTUS && sevinc == null) FigurBos(dt); }
            }
            else { acT = 1; figBos = 0; salYapildi = false; }
            // Sevinç önizlemesi (r104: dönen vitrin hareketi yandan gösteriyordu, kollar okunmuyordu): dönüş durur, figür 3/4 öne
            // döner; sürüklenirse oyuncunun açısı kalır.
            if (sevinc != null && !suruk && Mathf.Abs(v) <= 2) { v = 0; float sa = SEVINC_ACI * El, fk = Mathf.DeltaAngle(a, sa); a = rm ? sa : a + fk * (1 - Mathf.Exp(-dt * 6)); }
            float gd = hedefGec - gec; gec = rm || Mathf.Abs(gd) < .002f ? hedefGec : gec + Mathf.Sign(gd) * Mathf.Min(Mathf.Abs(gd), dt / .6f);
            if (hedefGec == 1 && !suruk)
            {
                if (raKay) { rv = 0; bosT = 0; float fark = Mathf.DeltaAngle(ra, raHedef); ra = rm ? raHedef : ra + fark * (1 - Mathf.Exp(-dt * 6)); if (Mathf.Abs(fark) < .3f) { ra = raHedef; raKay = false; } }
                else if (Mathf.Abs(rv) > 2) { rv *= Mathf.Pow(.08f, dt); bosT = 0; }
                else if (rm || parca != null) { rv = 0; bosT = 0; }
                else
                {
                    // 2026-11-08 (inceleme #4): bütün raket artık durmadan 24°/sn dönmüyor; tam turda kordaj yüzü kameraya dikken
                    // raket ince bir çizgiye iniyordu (r142 karesi). Bırakıldığı açıda durur, 3 sn dokunuşsuzlukta o açının
                    // çevresinde ±35° yavaş salınır (tepe hız ≈10°/sn, tam tur yok). sin(0) = 0: salınım bulunduğu açıdan başlar.
                    rv = 0; if (bosT <= SALINIM_BEKLE) salMerkez = ra; bosT += dt;
                    if (bosT > SALINIM_BEKLE) ra = salMerkez + SALINIM_GENLIK * Mathf.Sin((bosT - SALINIM_BEKLE) * SALINIM_W);
                }
                ra += rv * dt;
            }
            if (suruk) { raKay = false; bosT = 0; }
            // Sırt sekmesi (155°) ve raket tutuşu figürü tek karede çevirir: pelerin o hızla başın üstüne savruluyordu. Işınlanma sayılır, yeni duruşa oturur (2026-12-24).
            if (Mathf.Abs(Mathf.DeltaAngle(a, figSonA)) > 60) SirtAg.Kesme++; figSonA = a;
            float hit; if (poz != null && odak == TUTUS) fig.ShowPoz(YER, a, poz, Match.CLIP_HIT.TryGetValue(poz, out hit) ? hit : .5f);
            else if (sevinc != null) { sevincT += dt; if (smacId != null) fig.ShowSmac(YER, a, smacId, TestSmacT >= 0 ? TestSmacT : sevincT); else fig.ShowSevinc(YER, a, sevinc, TestSevincT >= 0 ? TestSevincT : sevincT); }   // Dolap › Sevinç önizlemesi (döngü)
            else fig.ShowVitrin(YER, a);   // 2026-12-23: Dolap duruşu, raket yanda (boşta pozunda sap yüzün önündeydi)
            // geçiş: figür 0–60%'ta solar/kayar, raket 45–100%'te öne gelir
            float fK = Mathf.Clamp01(gec / .6f), rK = Mathf.Clamp01((gec - .45f) / .55f);
            fig.gameObject.SetActive(fK < .999f); raketPivot.gameObject.SetActive(rK > 0);
            raketPivot.rotation = Quaternion.Euler(0, ra, 0) * Quaternion.Euler(-12, 0, 0); raketPivot.localScale = Vector3.one * Mathf.Lerp(.6f, 1, rK);
            Vector3 oc, oh; OdakPoz(out oc, out oh);
            if (rm || !camVar || kisiyor) { camS = oc; hedefS = oh; camV = hedefV = Vector3.zero; } else { float z = sonumT > 0 ? 1 : .68f; Yay(ref camS, ref camV, oc, dt, z); Yay(ref hedefS, ref hedefV, oh, dt, z); }
            if (sonumT > 0) sonumT -= dt;
            camVar = true;
            Vector3 rc, rh; ParcaPoz(out rc, out rh); float ryk = rm || !rakVar ? 1 : 1 - Mathf.Exp(-dt * 7); rakCamS = Vector3.Lerp(rakCamS, rc, ryk); rakHedefS = Vector3.Lerp(rakHedefS, rh, ryk); rakVar = true;
            Vector3 figCam = camS, rakCam = rakCamS;
            var cp = Vector3.Lerp(figCam, rakCam, Mathf.SmoothStep(0, 1, gec)); var hedef = Vector3.Lerp(hedefS, rakHedefS, Mathf.SmoothStep(0, 1, gec));
            kam.transform.SetPositionAndRotation(cp, Quaternion.LookRotation(hedef - cp));
            if (parlaT >= 0)
            {
                parlaT += dt; float k = parlaT < .9f ? Mathf.Sin(parlaT / .9f * Mathf.PI) : 0; fig.Parlat(parlaK, k);
                // 2026-11-11 inceleme #5: hedef malzemeler parlamanın ilk karesinde bir kez toplanır; eskiden ~0,9 sn boyunca her
                // karede bileşen araması + r.materials dizisi + etiket dizesi üretiliyordu (ödül anında çöp ve takılma riski).
                if (parlaK == 1)
                {
                    if (parlaMat == null) { parlaMat = new List<Material>(); foreach (var r in raketPivot.GetComponentsInChildren<Renderer>()) if (parlaEt == null || System.Array.IndexOf(parlaEt, PlayerView.Etiket(r.gameObject.name)) >= 0) parlaMat.AddRange(r.materials); }
                    foreach (var m in parlaMat) { if (m == null) continue; if (k > 0) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", new Color(.85f, 1, .35f) * k * 1.2f); } else m.SetColor("_EmissionColor", Color.black); }
                }
                if (parlaT >= .9f) { parlaT = -1; parlaMat = null; }
            }
            // Durağan vitrin çizilmez (2026-10-27 performans turu 2): hareketi azaltta, Tutuş yakın planında ve sürükleme
            // bırakılıp yavaşlama bitince görüntü kare kare aynı; kamera yine de figürü her karede 4× MSAA RT'ye çiziyordu.
            // Figür, açılar, geçiş, poz, kamera ve parlama aynıysa iki kare sonra kamera kapanır (RT son görüntüyü tutar);
            // biri değişince aynı karede açılır.
            if (belirT >= 0) BelirAdim(dt);
            var kr = kam.transform.rotation;
            bool ayni = belirT < 0 && sevinc == null && !raKay && fig == sonFig && a == sonA && ra == sonRa && gec == sonGec && ReferenceEquals(poz, sonPoz) && odak == sonOdak && cp == sonCp && kr == sonRot && parlaT < 0 && !fig.SirtCanli;   // pelerin dönüşten sonra oturana kadar çizilir
            if (ayni) durgun++; else { durgun = 0; sonFig = fig; sonA = a; sonRa = ra; sonGec = gec; sonPoz = poz; sonOdak = odak; sonCp = cp; sonRot = kr; }
            bool ciz = durgun < 2; if (kam.enabled != ciz) kam.enabled = ciz;
        }
        // 2026-11-15 inceleme #3 ("giydim" anı): denenen ya da seçilen ayakkabı/sırt/kol eşyası tek karede belirmesin; kendi kökü
        // 0,82 → 1,0 ölçekte 160 ms geri yaylı (back-out) oturur. Şapka/yüz aksesuar kökünü saçla paylaştığı için dışarıda (saç da
        // büyürdü). Hareketi azalt açıkken hiç oynamaz; haptik ve ses KarakterOdasi'nda aynı kalır. Süre boyunca vitrin çizilir.
        Transform[] belirK; Vector3[] belirS; float belirT = -1;   // belirS: köklerin kendi ölçeği (Aksesuar kemik boyuna göre kurar, 1 değil)
        public void Belir(string kat)
        {
            if (belirT >= 0) BelirOlcek(1);   // yarım kalan belirme önce yerine (yoksa ara ölçek yeni taban olurdu)
            belirT = -1; belirK = null; if (fig == null || Ayar.reduce) return;
            if (kat == Kozmetik.AYAK) belirK = fig.AyakKok;
            else if (kat == Kozmetik.SIRT && fig.SirtKok != null) belirK = new[] { fig.SirtKok };
            else if (kat == Kozmetik.KOL && fig.KolKok != null) belirK = new[] { fig.KolKok };
            if (belirK == null || belirK.Length == 0) { belirK = null; return; }
            belirS = new Vector3[belirK.Length]; for (int i = 0; i < belirK.Length; i++) belirS[i] = belirK[i] != null ? belirK[i].localScale : Vector3.one;
            belirT = 0; BelirOlcek(.82f);
        }
        void BelirAdim(float dt)
        {
            belirT += dt; float t = Mathf.Clamp01(belirT / .16f), u = t - 1;
            const float c1 = 1.70158f, c3 = c1 + 1;   // easeOutBack: hafif aşıp yerine oturur
            BelirOlcek(.82f + .18f * (1 + c3 * u * u * u + c1 * u * u));
            if (t >= 1) { BelirOlcek(1); belirT = -1; belirK = null; belirS = null; }
        }
        void BelirOlcek(float k) { if (belirK == null) return; for (int i = 0; i < belirK.Length; i++) if (belirK[i] != null) belirK[i].localScale = belirS[i] * k; }
        PlayerView sonFig; float sonA = float.NaN, sonRa, sonGec; string sonPoz; int sonOdak = -1, durgun; Vector3 sonCp; Quaternion sonRot;
    }
}
