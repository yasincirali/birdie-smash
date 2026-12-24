// Oyna sekmesinin "VS" afişi (2026-10-26, arayüz yönü A "Yayın Gecesi", faz 1; yasin yönü henüz onaylamadı, kadraj bu
// dosyanın başındaki sabitlerle ayarlanır). Kahraman alanı: senin oyuncun solda büyük ve 3/4 önden, sıradaki rakip sağda
// daha geride, mercan kontur ışığıyla; arkalarında "VS" yazısı ve sahne zemini UI'de (UiKok.ZeminKur). Neden ayrı kamera ve RenderTexture,
// ana kameranın menü kadrajı değil: maçtaki oyuncular fileye (birbirine) bakar, kameraya bakan iki figür için ikisini
// ayrı, kameraya dönük kurmak gerekir; ana sahneyi (kort, girdi ışınları, hakemler) değiştirmeden. Vitrin ile aynı yol:
// aynı FBX, sahneden uzakta (−500 m; Vitrin +500 m), saydam zeminli RT, UI Toolkit Image gösterir. Arkada ana kameranın
// salon görüntüsü kalır (zemin gradyanı karartır), bu yüzden afişte zemin yok.
// Yalnız Oyna sekmesi görünürken çizer (UiKok.Uygula; Vitrin gibi bütçe §7.3). Oyuncular birbirini kızdırır (Rekabet.cs
// yönetir, PlayerViewRekabet.cs çizer); hareketi azaltta durağan. Raket oyuncunun kendi elinde, sahne aynalanmaz (CLAUDE.md): rakip ayna değil, kendi tarafına
// dönük kurulur. 
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public class Afis : MonoBehaviour
    {
        static readonly Vector3 YER = new Vector3(-500, 0, 0);
        // Kadraj (metre, YER'e göre). Kamera +z'de, −z'ye bakar; yön 0 = kameraya dönük; x ekran gözüyle (sol = ben, eksi).
        // 2026-12-22 (yasin: "oyuncumuz ve rakip büyük rekabeti yansıtacak cool ve birbirlerini sinir eden bir sahne"): figürler
        // artık yan yana iki ayrı poz değil, dövüş afişi gibi karşı karşıya: aynı derinlikte, 1,5 m aralıkla, 44° birbirine dönük
        // (yüzler kameradan da okunur). Kamera alçak (55 cm) ve yakın: figür ekranda ~%50 büyüdü.
        // Korunan kurallar: iki figür baştan ayağa görünür (26 Kas); kalkan kol ve raket kutu kenarında kesilmez, kutu ekranın
        // tepesine kadar uzar (29 Kas, UstPay); ayaklar plakanın hemen üstünde: RT'nin alt %26'sı plakanın arkasında
        // (Duyarli.AFIS_ALT_PAY), kutu %11 yukarı kayar (AFIS_AYAK_KALDIR), ayak çizgisi kutunun %83,5'inde (BAKIS.y bunu tutar;
        // zemin elipsi aynı sayıyı kullanır: AYAK_CIZGI).
        public const float AYAK_CIZGI = .835f;
        // 2026-12-23 (yasin: "tüm boyutlardaki telefonlarda düzgün gözükmeli"): BEN ve RAKIP'in x'i en dar aralık. Ekran genişse figürler
        // ARALIK_EN'e kadar açılır (ortası tüy topa ve rakibin raketine kalır); dışa sarkan raket için yanda YAN_PAY metre durur. Yakın duruşlarda
        // (burun buruna, çapraz raket) figürler ortaya bir adım atar: mesafe hep dar aralıktaki gibi (Durus.yakin).
        const float ARALIK_EN = .9f, YAN_PAY = .72f; float ac, adimBen = 1, adimRak = 1;   // ac: bu ekranda her figürün dışa açılması (m)
        public static Vector3 BEN = new Vector3(-.74f, 0, 0), RAKIP = new Vector3(.74f, 0, -.1f);
        // 2026-11-26 (yasin: "Oyna sayfasında rakip de bizim karakterimiz de full gözükmeli, skinler gözükmüyor, bir çerçeve var
        // gibi"): 4,4 m'de iki figür belden yukarı görünüyor, bacaklar ve ayakkabılar plaka kartının arkasında kalıyor, raket üstten
        // kesiliyordu; Dolap'ta giydirilen ayakkabı/şort/sırt eşyası Oyna'da hiç görünmüyordu. Kamera 6,6 m'ye çekildi ve bakış
        // alçaldı: RT'nin alt %26'sı plakanın arkasında (Duyarli.AFIS_ALT_PAY), ayaklar onun hemen üstünde (~%28), raket ucu
        // üst kenarın altında. Hesap: dikey 30°'de 6,6 m = 3,53 m yükseklik; ayak→raket ucu ~2,4 m = %68.
        // 2026-11-28 (yasin: "karakterler animasyonlar sırasında sahneden kolları, raketleri çıkıyor gibi oluyor; tüm hareketlerde
        // tüm uzuvlar görünmeli"): 6,6 m'de kadraj 3,5 m yüksek, ~3,0 m genişti; raket kalkınca uç (yerden ~2,6 m) üst kenarı,
        // aralık açılınca (2,2 m) senin kolun sol kenarı aşıyordu. Kamera 8,6 m: 4,6 × 3,9 m; bakış 1,0 m'ye kalktı ki ayaklar
        // yine plakanın hemen üstünde (~%27) kalsın. Raket ucu ~%85, yanlarda en geniş hamlede ~20 cm pay. Figürler ~%23 küçülür.
        // 2026-11-29 (yasin, iPhone ekranı: "karakterler küçük kalmış ... kollarını kaldırdıkları anlarda çerçeve dışında kalan kısım
        // gözükmüyor"): görünmez çerçeve RT kutusunun üst kenarıydı (üst şeridin hemen altı); kalkan kol ve raket orada kesiliyordu.
        // Kutu artık ekranın tepesine ve tam genişliğe uzar, kamera aynı kalır, yalnız frustum yukarı açılır (UstPay: alt kenar ve
        // nokta başına ölçek aynı, ayaklar yine plakanın üstünde). Kesilme kalkınca 8,6 m'lik geri çekilmeye gerek kalmadı: 7,4 m,
        // figürler ~%16 büyük; yanlarda kadraj ekran kenarı. Yükseklik ayakları ~%28'de tutacak kadar indi (.9 → .79).
        public static Vector3 KAMERA = new Vector3(0, .55f, 5.45f), BAKIS = new Vector3(0, .9f, 0);
        public static float BEN_YON = 44, RAKIP_YON = -44, ACI = 30;
        // r17: −z'ye bakan kameranın ekran sağı dünya −x'tir; sabitler ekran gözüyle yazıldığı için (sol = ben) dünya
        // konumuna Ek() ile çevrilir (x ve yön işareti döner). r16–r17'de sen sağda, rakip solda çıkıyordu.
        static Vector3 Ek(Vector3 v) { return new Vector3(-v.x, v.y, v.z); }
        public RenderTexture rt; Camera kam; PlayerView ben, rakip; string benAnah, rakipAnah; float ph;
        Light konturRakip, konturBen; public Light anahtar, dolgu;
        // Tüy top (2026-12-23, VS'nin yerinde): iki figürün arasında, biraz arkalarında; boyu ve en yüksek yeri (metre, topun ortası).
        public static Vector3 TOP = new Vector3(0, 1.9f, -.42f); public static float TOP_BOY = .56f; AfisTop top;

        const int BEN_KATMAN = 28;   // solak oyuncu figürü; 29 hakem (CourtView.HAKEM_KATMAN)
        public static Afis Build(Transform root)
        {
            var g = new GameObject("afis"); g.transform.SetParent(root, false); var a = g.AddComponent<Afis>();
            a.rt = YeniRt(640, 748);   // ilk boy; Oyna sekmesi yerleşince Cozunurluk kutunun piksel boyuna getirir (Vitrin notu)
            var cg = new GameObject("afis_kamera"); cg.transform.SetParent(g.transform, false); a.kam = cg.AddComponent<Camera>();
            a.kam.targetTexture = a.rt; a.kam.clearFlags = CameraClearFlags.SolidColor; a.kam.backgroundColor = new Color(0, 0, 0, 0);
            a.kam.fieldOfView = ACI; a.kam.nearClipPlane = 2; a.kam.farClipPlane = 14; a.kam.enabled = false; a.kam.allowHDR = false;
            cg.transform.position = YER + Ek(KAMERA); cg.transform.rotation = Quaternion.LookRotation(Ek(BAKIS) - Ek(KAMERA));
            // Işıklar: önden sol yumuşak anahtar (salon tavan lambaları buraya ulaşmaz), arkadan kontur: rakibe mercan (rakip
            // rengi, a-rival drop-shadow), sana hafif limon (senin taraf). Menzil kısa: yalnız kendi figürünü boyar.
            // r16: tam arkadan kontur Standard gölgelendiricide görünmüyordu (Fresnel kenar ışığı yok, yalnız sırtı boyar);
            // dış yana ve hafif geriye alındı, güç arttı: kameraya bakan kenar mercan/limon parlar.
            a.anahtar = Isik(g.transform, "afis_anahtar", YER + Ek(new Vector3(-2.2f, 2.6f, 3.2f)), ANAHTAR, ANAHTAR_GUC, 10);
            // 2026-10-27 yön C: rakip konturu orkide (UiKok.RAKIP; mercan birincil eylemin turuncu ailesine düşüyordu), sana limon
            // (UiKok.LIMON, C'nin kırılmış limonu). Güçler aynı: orkide mercandan biraz açık, kontur yine okunur.
            a.konturRakip = Isik(g.transform, "afis_kontur_rakip", YER + Ek(RAKIP + new Vector3(1.25f, 1.45f, -.35f)), UiKok.RAKIP, KONTUR_RAKIP, 2.6f); a.konturRakip.cullingMask = ~(1 << BEN_KATMAN);
            // 2026-10-31 (inceleme 31 Eki 12:10, r86 menu_13_oyna): yüzler zeminden koyu kalıyordu (anahtar sol üstte, yüzler
            // 3/4 sağa dönük). Önden, kameranın hafif altından zayıf beyaz dolgu; menzil afiş figürleriyle sınırlı, konturlar aynı.
            a.dolgu = Isik(g.transform, "afis_dolgu", YER + Ek(new Vector3(KAMERA.x, .75f, 3.2f)), DOLGU, DOLGU_GUC, 7);
            a.konturBen = Isik(g.transform, "afis_kontur_ben", YER + Ek(BEN + new Vector3(-1.2f, 1.5f, -.35f)), UiKok.LIMON, KONTUR_BEN, 2.4f);
            g.SetActive(false); return a;
        }
        static RenderTexture YeniRt(int w, int h)
        {
            // 2026-12-23: 16 bit derinlik ve .1 m yakın düzlemde iris göz akıyla titreşiyordu (z çakışması: gözbebeği çizgili, beyazımsı);
            // 24 bit, yakın düzlem 2 m. Kenar yumuşatma Dolap vitriniyle aynı (4×): saç ve kol kenarı tırtıklıydı.
            return new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "afis", antiAliasing = TaniAA > 0 ? TaniAA : Kalite.Basamak == 2 ? 4 : Kalite.Basamak == 1 ? 2 : 1, memorylessMode = RenderTextureMemoryless.MSAA | RenderTextureMemoryless.Depth };   // çok örnekli tampon karo belleğinde
        }
        // 2026-10-31 (inceleme 31 Eki 12:10 madde 1): RT sabit 640×748 idi; kahraman alanı 3× ekranda ~1,75 kat büyütülüp
        // bulanıklaşıyordu (Dolap vitrinindeki sorunun aynısı). RT artık kutunun ekran pikseli boyunda, en-boy 640:748 sabit
        // (Duyarli.AfisYerlestir kutuyu bu orana göre kurar). Uzun kenar kalite basamağına göre 1600/1280/768 (düşük basamakta
        // ~1×). Boy %6'dan az değişirse RT yeniden kurulmaz.
        public void Cozunurluk(float ph, float asp = 640f / 748f)
        {
            if (float.IsNaN(ph) || ph < 64 || float.IsNaN(asp) || asp <= 0) return; ph *= TaniOlcek; kutuAsp = asp; durgun = 0; donukCizildi = false; yerYeni = true;   // yer değişti: duran sahne de yeniden çizilir, kamera hemen uyar
            float ust = Kalite.Basamak == 2 ? 1600 : Kalite.Basamak == 1 ? 1280 : 768;
            int h = Mathf.RoundToInt(Mathf.Min(ph, ust)), w = Mathf.RoundToInt(h * asp);
            if (rt != null && (TaniAA == 0 || rt.antiAliasing == TaniAA) && Mathf.Abs(h - rt.height) < rt.height * .06f && Mathf.Abs(w - rt.width) < rt.width * .06f) { istH = 0; Projeksiyon(); return; }
            // Kutu kayarak değişiyorsa (reklam şeridi açılıyor) doku her adımda yeniden ayrılmaz: durulunca bir kez (RtTazele). İzdüşüm kutunun
            // oranında, görüntü kutuya yayılır; arada yalnız netlik biraz oynar, yer ve oran hep doğru.
            if (kuruldu && Mathf.Abs(h - rt.height) < rt.height * .35f && Mathf.Abs(w - rt.width) < rt.width * .35f && TaniDt < 0) { istH = h; istW = w; istT = Time.realtimeSinceStartup; Projeksiyon(); return; }
            RtKur(w, h);
        }
        float kutuAsp = 640f / 748f, istT; int istW, istH; bool kuruldu, yerYeni;
        void RtTazele() { if (istH > 0 && Time.realtimeSinceStartup - istT > .25f) RtKur(istW, istH); }
        void RtKur(int w, int h)
        {
            istH = 0; kuruldu = true; durgun = 0; donukCizildi = false;
            var eski = rt; rt = YeniRt(w, h); kam.targetTexture = rt;
            if (eski != null) { eski.Release(); Destroy(eski); }
            Projeksiyon();
        }
        // Üst pay (2026-11-29): kutu ana yüksekliğin (ayak hizasını belirleyen kısım) üstüne ek * yükseklik kadar uzar. Frustum alt
        // kenarı ve dikey açı başına nokta aynı kalır, üst kenar yukarı açılır (asimetrik frustum). Ana kamerada eğik izdüşüm
        // kortu çarpıtmıştı (birdie-unity tuzakları); burada zeminsiz iki figür var, kayma yalnız boş gökyüzü ekler.
        float ekUst;
        public void UstPay(float ek) { ekUst = float.IsNaN(ek) ? 0 : Mathf.Clamp(ek, 0, 2); Projeksiyon(); }
        void Projeksiyon()
        {
            if (kam == null || rt == null || rt.height <= 0) return;
            float n = kam.nearClipPlane, t = Mathf.Tan(ACI * .5f * Mathf.Deg2Rad) * n, alt = -t, ust = t + 2 * t * ekUst, yari = (ust - alt) * .5f * kutuAsp;
            kam.projectionMatrix = Matrix4x4.Frustum(-yari, yari, alt, ust, n, kam.farClipPlane);
        }
        static Light Isik(Transform p, string ad, Vector3 yer, Color c, float guc, float menzil)
        {
            var lg = new GameObject(ad); lg.transform.SetParent(p, false); lg.transform.position = yer; var l = lg.AddComponent<Light>();
            l.type = LightType.Point; l.color = c; l.intensity = guc; l.range = menzil; l.shadows = LightShadows.None; l.renderMode = LightRenderMode.ForcePixel;
            return l;
        }

        // Üst şeridin alt kenarı, RT görüş alanında (0 alt – 1 üst; Duyarli.AfisYerlestir). Raket ucu bunun altında kalır
        // (PlayerView.RaketAlan): kalkan raketin başı şeridin arkasında kesiliyordu.
        public float UstSinir = 1;
        public bool Acik { get { return gameObject.activeSelf; } }
        public bool Ciziyor { get { return Acik && kam != null && kam.enabled; } }
        public PlayerView Ben { get { return ben; } }   // ekran turu: oyun ışığında yakın yüz karesi (mimik)
        public Camera Kam { get { return kam; } }   // ekran turu (perf_tani)
        // rakipSt null: rakip yok (ilk açılış: önce antrenman); afişte yalnız sen.
        public void Ac(Style rakipSt, Color rakipForma)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true); kam.enabled = true; durgun = 0; Yenile(rakipSt, rakipForma);
        }
        // 2026-11-13 inceleme (fikir 07:05 #3): derinlik de "memoryless" (her çizimde temizlenir, sonra okunmaz; karo GPU'da derinlik
        // belleği ve bant genişliği gider). Maç başında (GameRoot.MacBasla, perde arkası) RT bırakılır: maç boyunca ~10–15 MB
        // boş durmasın (eski cihazda arka plana atınca jetsam riski). Nesne ve UI bağı kalır; Ac() kamerayı açınca Unity RT'yi
        // kendiliğinden yeniden ayırır ve aynı karede, UI'dan önce çizer. Sekme değişiminde bırakılmaz (dönüşte yeniden ayırma takılması).
        public void Bosalt() { if (rt != null && rt.IsCreated()) rt.Release(); }
        public void Kapat() { if (kam != null) kam.enabled = false; gameObject.SetActive(false); }

        // Görünüm ya da rakip değişince figürü yeniden kur (anahtar: model + görünüm özeti; rakipte stil adı + forma).
        public void Yenile(Style rakipSt, Color rakipForma)
        {
            var gor = PlayerView.Benim(); string k = Ayar.model + gor.Anahtar(); bool yeniFig = false;
            if (ben == null || k != benAnah)
            {
                if (ben != null) ben.Sil();
                ben = PlayerView.Build(transform, Ayar.model, true, gor.forma, false, gor); benAnah = k; GolgeKapat(ben); yeniFig = true;
                // 2026-12-24: solakta raket kolu ortaya bakar, eli rakibin kontur ışığına girince gövde bir kez daha çiziliyordu (r1035: Oyna üçgeni +%3,6).
                // Kontur yalnız kendi figürünü boyar: solak figür rakibin ışığının dışında.
                if (ben.Solak) foreach (var t in ben.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = BEN_KATMAN;
            }
            // görünüş kart resmiyle (Portre) aynı yerden
            var rg = rakipSt != null ? PlayerView.RakipMenu(rakipSt, rakipForma) : null; bool ikiz = PlayerView.RakipIkiz(rg); string rk = rakipSt == null ? "" : (ikiz ? "ikiz " : "") + PlayerView.ModelAd(rg) + rakipSt.isim + rakipSt.ad + rakipForma + rg.Anahtar(); rakipId = rakipSt != null ? rakipSt.id : null; TaniRakip = rakipSt != null ? rakipSt.isim : null;
            rek.benTuycuk = Ayar.model == "tuycuk"; rek.rakipTuycuk = rg != null && PlayerView.ModelAd(rg) == "tuycuk";
            if (rk != rakipAnah)
            {
                if (rakip != null) { rakip.Sil(); rakip = null; }
                if (rakipSt != null) { rakip = PlayerView.Build(transform, PlayerView.ModelAd(rg), false, rakipForma, false, rg); GolgeKapat(rakip); if (ikiz) rakip.MaskotAyir(rakipForma); } TaniGor = rg != null ? PlayerView.GorOzet(rg, ikiz) : null;
                rakipAnah = rk; yeniFig = true;
            }
            if (top == null && rakip != null) top = AfisTop.Build(transform); if (top != null) top.gameObject.SetActive(rakip != null);
            konturRakip.enabled = rakip != null; durgun = 0;   // figür değişmiş olabilir: yeniden çiz
            if (yeniFig) { adimBen = ben != null ? ben.RekabetAdimPay() : 1; adimRak = rakip != null ? rakip.RekabetAdimPay() : 1; if (ben != null) ben.RekabetOteki = rakip; if (rakip != null) rakip.RekabetOteki = ben; rek.Basla(rakipId); if (rakip != null) rakip.RekabetBasti = Basti; if (ben != null) ben.RekabetBasti = Basti; }
            rek.Tepin = Tepin; rek.Zipla = Zipla; donukCizildi = false; if (yeniFig) { uzakTaban = Mathf.Clamp(Mathf.Max(ben != null ? ben.RekabetTepe : 0, rakip != null ? rakip.RekabetTepe : 0) / 1.66f, 1, 1.3f); uzak = uzakTaban; Ciz(0, true); if (ben != null) ben.RekabetTepeOlc(); if (rakip != null) rakip.RekabetTepeOlc(); Ciz(0, true); }   // ilk karede ikisi de ötekinin gerçek baş yerine baksın
            Goster(0);
        }
        void Basti() { sars = 1; }
        // Sıçrayan yetişemez: top o anda yukarı ve öteye kaçar.
        void Zipla(bool sen) { var p = sen ? ben : rakip; if (p != null) p.RekabetZipla(2.35f, Mathf.Max(.05f, uzak * 1.05f * tavA - tavUs * (p.RekabetTepeYer.z - YER.z) - (p.RekabetTepeYer.y - YER.y) - UST_PAY)); if (top != null) top.Durt(new Vector3(sen ? -.75f : .75f, .75f, -.2f)); }
        Vector3 benKafa, rakKafa;
        // Raketin başı topa değdi mi: yalnız topa uzanan duruşta (ötekiler zaten önünden çekilir).
        void TopaDeg(PlayerView p, Durus d, ref Vector3 once, float h)
        {
            Vector3 k = p.RaketBas, v = h > 0 ? (k - once) / h : Vector3.zero; once = k; if (d.topa <= 0 || h <= 0) return; float boy = TOP_BOY * uzak;
            if (top.Degdi(k, v, boy * .27f + .1f)) p.TopYer = top.transform.position;
        }
        void Tepin(bool sen, int ayak) { var p = sen ? ben : rakip; if (p != null) p.RekabetTepin(ayak); }
        // 2026-10-31 (Unity incelemesi Y2): afiş figürleri gölge düşürüyordu; afiş kamerası her çizimde bir gölge haritası
        // geçişi daha yapıyordu: gerçek zamanlı gölge kapalı. 2026-12-22: sahnenin zemini var (UiKok.RekabetZeminCiz), disk
        // gölgesi açık ve kalçayı izler (PlayerView.RekabetPoz); saydam RT'de alfa karesi yazıldığı için koyusu iki katı.
        static void GolgeKapat(PlayerView p)
        {
            var g = p.transform.Find("golge"); var gr = g != null ? g.GetComponent<Renderer>() : null; if (gr != null) gr.sharedMaterial.color = new Color(0, 0, 0, .8f);
            foreach (var r in p.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
        }

        const float AKS_SURE = 1.6f;
        float benT = -1; string benAks, rakipId;
        // Süre ve dans sesi (2026-11-12 22:05 fikir 3, inceleme YAP): süre sabit 2,4 sn idi, 1,6 sn'lik sevinçler bir buçuk kez
        // dönüyordu ve satın alınan dans ana ekranda sessizdi. Süre PlayerView.SevincSure'den (Dolap/maç sonu ile tek kaynak),
        // dans imzası Vitrin.DansSes kancasıyla aynı kalıpta bir kez; hareketi azaltta da ses çalar (ses kanalı hareket değildir).
        float benSure = AKS_SURE; readonly Rekabet rek = new Rekabet(); public Rekabet Rek { get { return rek; } }
        public static System.Action<string> DansSes;
        // 2026-11-29 (yasin ekran kaydı: "Oyna'ya bastıkça animasyonda anormal hareketler oluyor"): hareket sürerken her dokunuş
        // benT'yi 0'a çekiyordu; Agirlik(0) = 0 olduğu için figür o karede yarım kalan pozdan boşta duruşa sıçrıyor, sonra yeni
        // hareket baştan açılıyordu (art arda dokununca kesik kesik sarsılma). Hareket sürerken dokunuş sıraya girer: süren hareket
        // kendi .3 sn çıkışıyla biter, sevinç ardından başlar. Bekleyen sevinç varken yeni dokunuş bir şey eklemez.
        bool sevincBekle;
        // Karaktere dokunma (2026-12-22, yasin: "karakterlere dokunulduğunda ayrıca tepkiler verebilirler"): dürtülen figür hafif
        // sarsılır, sonra tepkisini verir (Rekabet.Dokun). Senin ilk dokunuşun eskisi gibi seçili sevinci oynatır.
        public void Dokun(bool sen)
        {
            if (!sen && rakip == null) return; var p = sen ? ben : rakip; if (p != null) p.RekabetDurt(); durgun = 0; donukCizildi = false;
            if (rek.Dokun(sen || rakip == null)) Sevinc();
        }
        public void Sevinc()
        {
            if (benAktif && benT >= 0) { sevincBekle = true; return; }
            sevincBekle = false; rek.Sevindi(); benAks = PlayerView.SevincSecimi(); benSure = PlayerView.SevincSure(benAks); benT = 0; benAktif = true; durgun = 0;
            if (DansSes != null && PlayerView.Dans(benAks)) DansSes(benAks);
        }
        bool benAktif;
        // 2026-12-22 rekabet sahnesi: figürler sırayla ayrı ayrı oynamaz; Rekabet yönetir (kim kışkırtıyor, öteki nasıl kızıyor),
        // beden PlayerView.RekabetPoz. Atışma sürerken en çok 60 Hz, bakışırken 30 Hz (düşük kalite basamağında 30/20).
        float adimBirik; bool donukCizildi;
        void Goster(float dt)
        {
            if (Ayar.reduce)
            {   // tek duruş, kımıltı yok; dokununca sevinç yine oynar, tepkide yalnız duruş değişir
                var b0 = rek.BenDurus; var r0 = rek.RakipDurus; if (rakip != null) rek.Durgun(dt); else rek.Adim(0, true); if (rek.BenDurus != b0 || rek.RakipDurus != r0) { donukCizildi = false; ph += .001f; } if (benAktif) { benT += dt; ph += dt; if (benT > benSure) { benT = -1; benAktif = false; donukCizildi = false; ph += .001f; if (sevincBekle) Sevinc(); } }
                if (donukCizildi && !benAktif && durgun > 0) return; donukCizildi = true; Ciz(0, true); KameraYaz(0); return;
            }
            donukCizildi = false; adimBirik += dt; float hz = Kalite.Basamak == 0 ? (rek.Surer || benAktif ? 30 : 20) : (rek.Surer || benAktif ? 60 : 30);
            if (adimBirik + dt * .5f < 1 / hz && dt > 0) return;   // yarım kare pay: adım 3 ile 4 kare arasında oynamasın
            float h = adimBirik; adimBirik = 0;
            rek.Adim(h, rakip == null); ph += h * .45f;
            if (benAktif) { benT += h; if (benT > benSure) { benT = -1; benAktif = false; if (sevincBekle) Sevinc(); } }
            Ciz(h, false); KameraYaz(h);
        }
        void Ciz(float h, bool donuk)
        {
            // Görünür alan (üst şeridin altı, yan kenarlar): raket ucu bunun içinde tutulur (PlayerView.RaketAlan).
            Vector3 bd = Ek(BAKIS) - Ek(KAMERA), kd = YER + (Ek(BAKIS) - bd * Mathf.Lerp(1, .92f, yakin)) * uzak; float t0 = Mathf.Tan(ACI * .5f * Mathf.Deg2Rad), us = Mathf.Tan(Mathf.Atan2(bd.y, -bd.z) + Mathf.Atan(t0 * ((1 + ekUst) * UstSinir * 2 - 1))), yn = rt != null && rt.height > 0 ? t0 * (1 + ekUst) * kutuAsp : 1;
            if (ben != null) ben.RekabetAlan(kd, us, yn); if (rakip != null) rakip.RekabetAlan(kd, us, yn);
            float ac0 = ac; ac = rakip == null ? 0 : Mathf.Clamp(yn * (KAMERA.z - BAKIS.z) - YAN_PAY, RAKIP.x, ARALIK_EN) - RAKIP.x; Vector3 acB = Ek(new Vector3(-ac, 0, 0)), acR = Ek(new Vector3(ac, 0, 0));
            if (ac != ac0) { konturBen.transform.position = YER + Ek(BEN + new Vector3(-1.2f, 1.5f, -.35f)) + acB; konturRakip.transform.position = YER + Ek(RAKIP + new Vector3(1.25f, 1.45f, -.35f)) + acR; }
            if (ben != null) ben.RekabetYakin = -acB * adimBen; if (rakip != null) rakip.RekabetYakin = -acR * adimRak;
            if (top != null && rakip != null)
            {   // üst şeride değmesin: topun tepesi görünür alanın üst kenarının altında (küçük ekranda biraz iner)
                float boy = TOP_BOY * uzak; var tp = Ek(TOP) * uzak; float tavan = kd.y - YER.y + us * (kd.z - YER.z - tp.z) - boy * .56f - .06f; tp.y = Mathf.Min(tp.y, tavan); Vector3 dur = YER + tp; if (!donuk) top.Adim(h); tp += donuk ? Vector3.zero : top.Kay; tp.y = Mathf.Min(tp.y, tavan); top.Yer(YER + tp, boy); Vector3 te = top.Eksen;
                rakip.TopYer = YER + tp; rakip.TopDurak = dur; rakip.TopEksen = te; rakip.TopBoy = boy; if (ben != null) { ben.TopYer = YER + tp; ben.TopDurak = dur; ben.TopEksen = te; ben.TopBoy = boy; }
            }
            Vector3 rb = rakip != null ? rakip.RekabetBas : YER + Ek(RAKIP) + Vector3.up * 1.4f, bb = ben != null ? ben.RekabetBas : YER + Ek(BEN) + Vector3.up * 1.4f, kp = YER + Ek(KAMERA);
            // Tiyatro hilesi: bakış rakibin yüzüne ama kameraya doğru biraz açık; tam profilde yüzün yarısı ve mimik kayboluyordu.
            if (ben != null) { ben.RekabetPoz(YER + Ek(rakip != null ? BEN : Vector3.zero) + acB, rakip != null ? -BEN_YON : -18, rek.BenDurus, rek.benEk, TopBak(rek.BenDurus, Vector3.Lerp(rb, kp, Mathf.Lerp(BAKIS_ACIK, .82f, rek.BenDurus.acik))), h, ph, donuk, donuk ? null : rek.YuzTepki(true)); ben.RekabetSevinc(benT >= 0 ? benAks : null, benT, Agirlik(benT, benSure)); }
            if (rakip != null) rakip.RekabetPoz(YER + Ek(RAKIP) + acR, -RAKIP_YON, rek.RakipDurus, rek.rakipEk, TopBak(rek.RakipDurus, Vector3.Lerp(bb, kp, Mathf.Lerp(RAKIP_ACIK, .82f, rek.RakipDurus.acik))), h, ph + .37f, donuk, donuk ? null : rek.YuzTepki(false));
            if (top != null && rakip != null && !donuk) { if (ben != null) TopaDeg(ben, rek.BenDurus, ref benKafa, h); TopaDeg(rakip, rek.RakipDurus, ref rakKafa, h); }
            // 2026-12-23 (yasin: başlığın altında kesilen raket ve top): kamera, başın (saç, şapka, kulak) ve raketin tepesi üst şeridin altında
            // kalacak kadar geri çekilir. Hızlı açılır, yavaş kapanır; ilk karede ve donuk duruşta hemen.
            tavUs = us; tavYn = yn; tavYz = yn * (kd.z - YER.z) / uzak; tavA = (kd.y - YER.y + us * (kd.z - YER.z)) / uzak; if (tavA > .3f)
            {
                float hedef = Mathf.Clamp(Mathf.Max(uzakTaban, Mathf.Max(UzakGerek(ben), UzakGerek(rakip))), 1, UZAK_EN);
                uzak = donuk || yerYeni ? hedef : Mathf.Lerp(uzak, hedef, 1 - Mathf.Exp(-h * (hedef > uzak ? 30 : 1.2f))); yerYeni = false;
            }
        }
        const float UST_PAY = .08f, UZAK_EN = 1.7f; float uzakTaban = 1, tavA = 2, tavUs, tavYn = 1, tavYz = 5;
        float UzakGerek(PlayerView p) { if (p == null) return 1; Vector3 t = p.RekabetTepeBul(tavUs); return Mathf.Max((t.y - YER.y + UST_PAY + tavUs * (t.z - YER.z)) / tavA, Mathf.Min(1.2f, (p.RekabetYanBul(YER.x, YER.z, tavYn) + .08f) / tavYz)); }
        Vector3 TopBak(Durus d, Vector3 b) { return top == null || d.topBak <= 0 ? b : Vector3.Lerp(b, top.transform.position + new Vector3(0, -.12f, 1.35f), d.topBak); }   // biraz kameraya doğru: yüz seyirciden kaçmaz
        public static float BAKIS_ACIK = .4f, RAKIP_ACIK = .2f;
        // Kamera: alçak ve sabit bakış; burun buruna gelince yavaşça yaklaşır, tepinmede yer sarsılır (3 cm, .3 sn), arada el
        // kamerası gibi çok hafif gezinir. Kadrajdan uzuv taşırmayacak kadar küçük.
        float yakin, yakinV, sars, kamT, uzak = 1;   // uzak: uzun beden ve maskotta (kedi kulağı) kamera geri çekilir
        void KameraYaz(float h)
        {
            Vector3 k = Ek(KAMERA), b = Ek(BAKIS); k *= uzak; b *= uzak;
            if (h > 0)
            {
                kamT += h; float hedef = rek.Gergin; yakinV += (9 * (hedef - yakin) - 5.4f * yakinV) * h; yakin += yakinV * h; sars = Mathf.Max(0, sars - h * 3.4f);
                k = Vector3.Lerp(k, b + (k - b) * .92f, yakin); k += new Vector3(.035f * Mathf.Sin(kamT * .7f), .012f * Mathf.Sin(kamT * 1.1f) + .03f * sars * sars * Mathf.Sin(kamT * 62), 0); b += new Vector3(0, .02f * sars * sars * Mathf.Sin(kamT * 55), 0);
                if (konturBen != null) { konturBen.intensity = KONTUR_BEN * (1 + .35f * yakin); konturRakip.intensity = KONTUR_RAKIP * (1 + .35f * yakin); }
            }
            kam.transform.position = YER + k; kam.transform.rotation = Quaternion.LookRotation(b - k);
        }
        const float KONTUR_BEN = 4.2f, KONTUR_RAKIP = 6.5f;
        // 2026-12-23: figürler menüdeki kahramana göre karanlıktı (yanak 106, kahraman anahtarı 2.1 ve sıcak beyaz). Aynı sıcak ton, aynı yön.
        public static Color ANAHTAR = new Color(1f, .93f, .84f), DOLGU = new Color(1f, .96f, .9f); public static float ANAHTAR_GUC = 2.1f, DOLGU_GUC = 1.3f;
        static float Agirlik(float t, float d) { return t < 0 ? 0 : Mathf.Clamp01(Mathf.Min(t / .2f, (d - t) / .3f)); }
        // Durağan afiş çizilmez (2026-10-27 performans turu 2): hareketi azaltta figürler durur (ph ilerlemez, ShowPoz örneklemez)
        // ama kamera her karede iki derili figürü üç piksel ışıkla 640×748 MSAA RT'ye yeniden çiziyordu. Poz ya da figür
        // değişince (ph ilerler ya da Yenile figürü kurar) iki kare çizilir, sonra kamera kapanır; RT son görüntüyü tutar.
        float sonPh = float.NaN; int durgun;
        // Dondur (2026-11-14 inceleme, fikir 02:05 #2): Hızlı maç, maç kartı, Gelişim gibi alt sayfalar afişi %88'e kadar örterken
        // dans zamanlanıp nefes sürüyor, kamera görünmeyen RT'ye iki derili figür çiziyordu. Donukken Goster çağrılmaz (ph sabit,
        // yeni dans yok), durgun yolu iki kare sonra kamerayı kapatır, RT son kareyi tutar; sayfa kapanınca kaldığı yerden sürer.
        public bool Dondur;
        // Ekran turu: TaniDt ≥ 0 iken gerçek zaman yerine o adım; TaniAdim sahneyi sabit adımla ilerletir ve bir kare çizdirir.
        public static bool TaniKapali;   // yalnız ekran turu: sahnenin kendi çizim payı ölçülür (UiKok Dondur'u her karede geri açıyor)
        public static int TaniAA; public static float TaniOlcek = 1;   // yalnız ekran turu: doku boyunun akıcılığa etkisi ölçülür
        public float TaniDt = -1; public string TaniRakip { get; private set; } public string TaniGor { get; private set; }
        public void TaniAdim(float dt) { adimBirik = 0; Goster(dt); durgun = 0; sonPh = ph; kam.enabled = true; }
        void Update()
        {
            if (TaniKapali) { kam.enabled = false; return; } if (istH > 0) RtTazele();
            if (!Dondur) Goster(TaniDt >= 0 ? TaniDt : Mathf.Min(.05f, Time.unscaledDeltaTime));
            if (ph != sonPh) { sonPh = ph; durgun = durgun > 0 ? 1 : 0; } else durgun++;   // nefes adımı tek kare; figür kurulumu (Yenile/Ac durgun=0) iki kare
            bool ciz = durgun < 2; if (kam.enabled != ciz) kam.enabled = ciz;
        }
    }
}
