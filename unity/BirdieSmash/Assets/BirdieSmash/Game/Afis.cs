// Oyna sekmesinin "VS" afişi (2026-10-26, arayüz yönü A "Yayın Gecesi", faz 1; yasin yönü henüz onaylamadı, kadraj bu
// dosyanın başındaki sabitlerle ayarlanır). Kahraman alanı: senin oyuncun solda büyük ve 3/4 önden, sıradaki rakip sağda
// daha geride, mercan kontur ışığıyla; aralarında "VS" yazısı UI'de (UiKok.ZeminKur). Neden ayrı kamera ve RenderTexture,
// ana kameranın menü kadrajı değil: maçtaki oyuncular fileye (birbirine) bakar, kameraya bakan iki figür için ikisini
// ayrı, kameraya dönük kurmak gerekir; ana sahneyi (kort, girdi ışınları, hakemler) değiştirmeden. Vitrin ile aynı yol:
// aynı FBX, sahneden uzakta (−500 m; Vitrin +500 m), saydam zeminli RT, UI Toolkit Image gösterir. Arkada ana kameranın
// salon görüntüsü kalır (zemin gradyanı karartır), bu yüzden afişte zemin yok.
// Yalnız Oyna sekmesi görünürken çizer (UiKok.Uygula; Vitrin gibi bütçe §7.3). Oyuncular boşta duruş klibinde nefes alır
// (idle, yavaş); hareketi azaltta durağan. Raket sağ elde, aynalama yok (CLAUDE.md): rakip ayna değil, kendi tarafına
// dönük kurulur. Gölge diski kapalı (zemin yok, havada koyu leke olurdu).
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public class Afis : MonoBehaviour
    {
        static readonly Vector3 YER = new Vector3(-500, 0, 0);
        // Kadraj (metre, YER'e göre). Kamera +z'de, −z'ye bakar; yön 0 = kameraya dönük. Ben: sol önde, sağa (rakibe) 28°
        // dönük; rakip: sağda 1,7 m geride, sola 32° dönük. Kahraman alanı ~375 × 440 pt, dikey açı 30°.
        // r16: kamera 3,35 m'de iken baş ve raket kadraj dışındaydı (maket ph0'da baş üstte boşlukla görünür); 4,4 m ve
        // daha alçak bakış: senin oyuncun başından dizine, ayaklar plakanın arkasında.
        public static Vector3 BEN = new Vector3(-.85f, 0, 0), RAKIP = new Vector3(1.35f, 0, -1.7f);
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
        public static Vector3 KAMERA = new Vector3(.1f, .79f, 7.4f), BAKIS = new Vector3(.12f, .87f, -.5f);
        public static float BEN_YON = 28, RAKIP_YON = -32, ACI = 30;
        // r17: −z'ye bakan kameranın ekran sağı dünya −x'tir; sabitler ekran gözüyle yazıldığı için (sol = ben) dünya
        // konumuna Ek() ile çevrilir (x ve yön işareti döner). r16–r17'de sen sağda, rakip solda çıkıyordu.
        static Vector3 Ek(Vector3 v) { return new Vector3(-v.x, v.y, v.z); }
        public RenderTexture rt; Camera kam; PlayerView ben, rakip; string benAnah, rakipAnah; float ph;
        Light konturRakip, konturBen;

        public static Afis Build(Transform root)
        {
            var g = new GameObject("afis"); g.transform.SetParent(root, false); var a = g.AddComponent<Afis>();
            a.rt = YeniRt(640, 748);   // ilk boy; Oyna sekmesi yerleşince Cozunurluk kutunun piksel boyuna getirir (Vitrin notu)
            var cg = new GameObject("afis_kamera"); cg.transform.SetParent(g.transform, false); a.kam = cg.AddComponent<Camera>();
            a.kam.targetTexture = a.rt; a.kam.clearFlags = CameraClearFlags.SolidColor; a.kam.backgroundColor = new Color(0, 0, 0, 0);
            a.kam.fieldOfView = ACI; a.kam.nearClipPlane = .1f; a.kam.farClipPlane = 15; a.kam.enabled = false; a.kam.allowHDR = false;
            cg.transform.position = YER + Ek(KAMERA); cg.transform.rotation = Quaternion.LookRotation(Ek(BAKIS) - Ek(KAMERA));
            // Işıklar: önden sol yumuşak anahtar (salon tavan lambaları buraya ulaşmaz), arkadan kontur: rakibe mercan (rakip
            // rengi, a-rival drop-shadow), sana hafif limon (senin taraf). Menzil kısa: yalnız kendi figürünü boyar.
            // r16: tam arkadan kontur Standard gölgelendiricide görünmüyordu (Fresnel kenar ışığı yok, yalnız sırtı boyar);
            // dış yana ve hafif geriye alındı, güç arttı: kameraya bakan kenar mercan/limon parlar.
            Isik(g.transform, "afis_anahtar", YER + Ek(new Vector3(-2.2f, 2.6f, 3.2f)), Color.white, 1.25f, 10);
            // 2026-10-27 yön C: rakip konturu orkide (UiKok.RAKIP; mercan birincil eylemin turuncu ailesine düşüyordu), sana limon
            // (UiKok.LIMON, C'nin kırılmış limonu). Güçler aynı: orkide mercandan biraz açık, kontur yine okunur.
            a.konturRakip = Isik(g.transform, "afis_kontur_rakip", YER + Ek(RAKIP + new Vector3(1.25f, 1.45f, -.35f)), UiKok.RAKIP, 7f, 2.6f);
            // 2026-10-31 (inceleme 31 Eki 12:10, r86 menu_13_oyna): yüzler zeminden koyu kalıyordu (anahtar sol üstte, yüzler
            // 3/4 sağa dönük). Önden, kameranın hafif altından zayıf beyaz dolgu; menzil afiş figürleriyle sınırlı, konturlar aynı.
            Isik(g.transform, "afis_dolgu", YER + Ek(new Vector3(KAMERA.x, .75f, 3.2f)), Color.white, .55f, 7);
            a.konturBen = Isik(g.transform, "afis_kontur_ben", YER + Ek(BEN + new Vector3(-1.2f, 1.5f, -.35f)), UiKok.LIMON, 2.6f, 2.4f);
            g.SetActive(false); return a;
        }
        // VS'nin yeri (2026-11-26, yasin: "oyna sayfasında kendi karakterim ve rakip arasında vs yazmalı, şu anda rakibin üstünde
        // yazıyor"): VS kutunun sabit yüzdesindeydi (%55, %42,6; 4,4 m kadrajına göre). Kamera 6,6 m'ye çekilince figürler küçüldü ve
        // ortaya toplandı, sabit nokta rakibin gövdesine düştü. Artık iki figürün göğüs hizasının (1,05 m) ekrandaki orta noktası bu
        // kameradan hesaplanır: kadraj sabiti değişse de VS ikisinin arasında kalır. Dönen değer RT'nin görüş alanı (0..1, y aşağı).
        public Vector2 VsNokta()
        {
            if (kam == null) return new Vector2(.55f, .426f);
            Vector3 b = kam.WorldToViewportPoint(YER + Ek(BEN) + Vector3.up * 1.05f), r = kam.WorldToViewportPoint(YER + Ek(RAKIP) + Vector3.up * 1.05f);
            return new Vector2((b.x + r.x) / 2, 1 - (b.y + r.y) / 2);
        }
        static RenderTexture YeniRt(int w, int h)
        {
            return new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32) { name = "afis", antiAliasing = Kalite.Basamak > 0 ? 2 : 1, memorylessMode = RenderTextureMemoryless.MSAA | RenderTextureMemoryless.Depth };   // çok örnekli tampon karo belleğinde
        }
        // 2026-10-31 (inceleme 31 Eki 12:10 madde 1): RT sabit 640×748 idi; kahraman alanı 3× ekranda ~1,75 kat büyütülüp
        // bulanıklaşıyordu (Dolap vitrinindeki sorunun aynısı). RT artık kutunun ekran pikseli boyunda, en-boy 640:748 sabit
        // (Duyarli.AfisYerlestir kutuyu bu orana göre kurar). Uzun kenar kalite basamağına göre 1600/1280/768 (düşük basamakta
        // ~1×). Boy %6'dan az değişirse RT yeniden kurulmaz.
        public void Cozunurluk(float ph, float asp = 640f / 748f)
        {
            if (float.IsNaN(ph) || ph < 64 || float.IsNaN(asp) || asp <= 0) return;
            float ust = Kalite.Basamak == 2 ? 1600 : Kalite.Basamak == 1 ? 1280 : 768;
            int h = Mathf.RoundToInt(Mathf.Min(ph, ust)), w = Mathf.RoundToInt(h * asp);
            if (rt != null && Mathf.Abs(h - rt.height) < rt.height * .06f && Mathf.Abs(w - rt.width) < rt.width * .06f) { Projeksiyon(); return; }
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
            float n = kam.nearClipPlane, t = Mathf.Tan(ACI * .5f * Mathf.Deg2Rad) * n, alt = -t, ust = t + 2 * t * ekUst, yari = (ust - alt) * .5f * rt.width / rt.height;
            kam.projectionMatrix = Matrix4x4.Frustum(-yari, yari, alt, ust, n, kam.farClipPlane);
        }
        static Light Isik(Transform p, string ad, Vector3 yer, Color c, float guc, float menzil)
        {
            var lg = new GameObject(ad); lg.transform.SetParent(p, false); lg.transform.position = yer; var l = lg.AddComponent<Light>();
            l.type = LightType.Point; l.color = c; l.intensity = guc; l.range = menzil; l.shadows = LightShadows.None; l.renderMode = LightRenderMode.ForcePixel;
            return l;
        }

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
            var gor = PlayerView.Benim(); string k = Ayar.model + gor.Anahtar();
            if (ben == null || k != benAnah)
            {
                if (ben != null) ben.Sil();
                ben = PlayerView.Build(transform, Ayar.model, true, gor.forma, false, gor); benAnah = k; GolgeKapat(ben);
            }
            var rg = rakipSt != null ? PlayerView.Rakip(rakipSt, rakipForma) : null;
            string rk = rakipSt == null ? "" : PlayerView.ModelAd(rg) + rakipSt.isim + rakipSt.ad + rakipForma + rg.Anahtar(); rakipId = rakipSt != null ? rakipSt.id : null;
            if (rk != rakipAnah)
            {
                if (rakip != null) { rakip.Sil(); rakip = null; }
                if (rakipSt != null) { rakip = PlayerView.Build(transform, PlayerView.ModelAd(rg), false, rakipForma, false, rg); GolgeKapat(rakip); }
                rakipAnah = rk;
            }
            konturRakip.enabled = rakip != null; durgun = 0;   // figür değişmiş olabilir: yeniden çiz
            Goster(0);
        }
        // 2026-10-31 (Unity incelemesi Y2): afiş figürleri gölge düşürüyordu; afiş kamerası her çizimde bir gölge haritası
        // geçişi daha yapıyordu. Afişte zemin yok, gölge görünmüyor: disk gölgesi ve gerçek zamanlı gölge kapalı.
        static void GolgeKapat(PlayerView p)
        {
            var g = p.transform.Find("golge"); if (g != null) g.gameObject.SetActive(false);
            foreach (var r in p.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
        }

        // 2026-10-31 (Unity incelemesi Y2): nefes ph'yi her kare ilerlettiği için "durağan afiş çizilmez" kuralı hiç
        // devreye girmiyordu; Oyna sekmesinde afiş kamerası 60/120 fps çiziyordu. Nefes çok yavaş (.45 döngü/sn), 20 Hz'de
        // adımlamak gözle ayırt edilmiyor; aradaki karelerde ph sabit kalır ve kamera kapanır (çizim ~⅓–⅙).
        const float NEFES_ADIM = 1 / 20f; float nefesBirik;
        // Canlı afiş (2026-11-06 ek tur fikir 1, inceleme YAP): ikisi de maç duruşunda (dizler bükük) donuk duruyordu. Şimdi
        // ayaktalar (PlayerView.AfisPoz bacak katmanı); 4,5 sn'de bir sen raketi çevirirsin, .8 sn sonra rakip tarzına göre kısa
        // hareket yapar (Smaşçı raket omuzda, Duvar kollar kavuşuk, diğerleri raket çevirir). Kendi oyuncuna dokununca Dolap'taki
        // sevinç oynar (Sevinc()). Hareket sürerken poz her kare (akıcı), aralarda eski 20 Hz nefes adımı (bütçe notu aşağıda).
        // Hareketi azaltta döngü yok, yalnız ayakta duruş; dokununca sevinç yine kollarla (PlayerView kuralı).
        const float AKS_ARA = 4.5f, AKS_SURE = 1.6f, RAKIP_GEC = .8f;
        float aksSaat = 2.5f, benT = -1, rakipT = -1; string benAks, rakipAks, rakipId;
        // Süre ve dans sesi (2026-11-12 22:05 fikir 3, inceleme YAP): süre sabit 2,4 sn idi, 1,6 sn'lik sevinçler bir buçuk kez
        // dönüyordu ve satın alınan dans ana ekranda sessizdi. Süre PlayerView.SevincSure'den (Dolap/maç sonu ile tek kaynak),
        // dans imzası Vitrin.DansSes kancasıyla aynı kalıpta bir kez; hareketi azaltta da ses çalar (ses kanalı hareket değildir).
        float benSure = AKS_SURE, rakipSure = AKS_SURE;
        // Hareket çeşitliliği ve yorgunluk (yasin 13 Kas: "Play sayfasında hep aynı hareketleri yapıyorlar. Random dans hareketleri
        // yapabilirler, yorulunca durabilirler"). Her döngü rastgele bir hareket (aynısı arka arkaya gelmez): sende raket çevirme,
        // el sallama, alkış ve SAHİP OLDUĞUN danslar (alınmamış dans senin oyuncunda oynamaz, "bende var mı?" karışıklığı olmasın);
        // rakipte tarz hareketi, raket çevirme ve tüm danslar (rakip senin değil, Dolap'taki dansların vitrini gibi çalışır).
        // Dans 1, kısa hareket 0,35 yorar; 2,4'ü geçince sıradaki hareket dinlenmedir (eller dizde soluklanma ya da eller belde
        // derin nefes, 2,8 sn) ve yorgunluk sıfırlanır. Ara 3,5–6 sn rastgele, rakip 0,4–1,3 sn gecikmeyle: ikisi aynı ritimde
        // kımıldamaz. Hareketi azaltta döngü yok (değişmedi).
        static readonly string[] DANSLAR = PlayerView.DANSLAR;   // 2026-11-20: tek kaynak (yeni danslar afişte de çıkar)
        static readonly string[] DINLEN = { "dinlen", "bel" };
        const float YORGUN_ESIK = 2.4f;
        float benYorgun, rakipYorgun; readonly System.Collections.Generic.List<string> havuz = new System.Collections.Generic.List<string>(12);
        // Kışkırtma düellosu (yasin 26 Kas: "birbirlerine kışkırtacak gibi hareketler yapmalılar"). Döngü artık iki kişilik bir
        // sahne: biri kışkırtır (nanik, gel gel, kulak, toz, esneme, ağlak, çıkçık, öpücük; 20 Kas klipleri, yeni klip yok), öteki
        // onun klibi bitmeden .25 sn önce cevap verir. Çoğu kez rakip açar; senin oyuncun yalnız SAHİP OLDUĞUN kışkırtmayla açar
        // ya da cevap verir (alınmamış dans senin oyuncunda oynamaz kuralı sürer), yoksa umursamaz cevap verir: kollar kavuşuk,
        // raket omuzda, raket çevirme. Rakip açılışlarının beşte biri eski çeşitlilik (tarz hareketi, diğer danslar) kalır ki
        // sahne tek desene dönmesin. Hareketler yerinde oynar, VS'yi ve düğmeleri örtmez; kare bütçesi aynı (aynı anda en çok
        // iki klip, eskisi gibi). Yorgunluk kuralı aynen: eşiği geçen sıradaki hareketinde dinlenir. Hareketi azaltta döngü yok.
        static readonly string[] KISKIRT = { "nanik", "gelgel", "kulak", "toz", "esne", "aglak", "cikcik", "opucuk" };
        static readonly string[] UMURSAMAZ = { "kavus", "omuz", "raket_cevir" };
        string Sec(bool benim, bool cevap, ref float yorgun)
        {
            string onceki = benim ? benAks : rakipAks;
            if (yorgun >= YORGUN_ESIK) { yorgun = 0; return DINLEN[Random.Range(0, DINLEN.Length)]; }
            havuz.Clear();
            if (benim)
            {
                foreach (var d in KISKIRT) if (Ayar.gear != null && Kozmetik.Sahip(Ayar.gear, Kozmetik.SEVINC, d)) havuz.Add(d);
                if (cevap || havuz.Count == 0) foreach (var d in UMURSAMAZ) havuz.Add(d);
            }
            else if (cevap || Random.value < .8f) foreach (var d in KISKIRT) havuz.Add(d);
            else { havuz.Add(rakipId == "smasci" ? "omuz" : rakipId == "duvar" ? "kavus" : "raket_cevir"); foreach (var d in DANSLAR) if (System.Array.IndexOf(KISKIRT, d) < 0) havuz.Add(d); }
            if (havuz.Count > 1) havuz.Remove(onceki);
            string id = havuz[Random.Range(0, havuz.Count)];
            yorgun += PlayerView.Dans(id) ? 1 : .35f; return id;
        }
        bool BenKiskirtabilir() { if (Ayar.gear == null) return false; foreach (var d in KISKIRT) if (Kozmetik.Sahip(Ayar.gear, Kozmetik.SEVINC, d)) return true; return false; }
        static float Sure(string id) { return id == "dinlen" || id == "bel" ? 2.8f : PlayerView.Dans(id) ? PlayerView.SevincSure(id) : AKS_SURE; }
        public static System.Action<string> DansSes;
        // 2026-11-29 (yasin ekran kaydı: "Oyna'ya bastıkça animasyonda anormal hareketler oluyor"): hareket sürerken her dokunuş
        // benT'yi 0'a çekiyordu; Agirlik(0) = 0 olduğu için figür o karede yarım kalan pozdan boşta duruşa sıçrıyor, sonra yeni
        // hareket baştan açılıyordu (art arda dokununca kesik kesik sarsılma). Hareket sürerken dokunuş sıraya girer: süren hareket
        // kendi .3 sn çıkışıyla biter, sevinç ardından başlar. Bekleyen sevinç varken yeni dokunuş bir şey eklemez.
        bool sevincBekle;
        public void Sevinc()
        {
            if (benAktif && benT >= 0) { sevincBekle = true; return; }
            sevincBekle = false; benAks = PlayerView.SevincSecimi(); benSure = PlayerView.SevincSure(benAks); benT = 0; benAktif = true; durgun = 0;
            if (DansSes != null && PlayerView.Dans(benAks)) DansSes(benAks);
        }
        // benAktif/rakipAktif: eski "rakipT > -1" denetimi 1 sn'den uzun gecikmede rakibi hiç oynatmıyordu (gecikme −1,28'e
        // kadar çıkabiliyordu); cevap gecikmesi klip boyu kadar olabildiği için bekleme artık bayrakla, saat negatiften sayar.
        bool benAktif, rakipAktif;
        void Goster(float dt)
        {
            bool hareket = benAktif || rakipAktif;
            if (!Ayar.reduce)
            {
                aksSaat -= dt;
                if (aksSaat <= 0 && !hareket)
                {
                    aksSaat = Random.Range(AKS_ARA - 1, AKS_ARA + 1.5f);
                    bool benAcar = BenKiskirtabilir() && Random.value < .35f;
                    benAks = Sec(true, !benAcar, ref benYorgun); benSure = Sure(benAks);
                    rakipAks = Sec(false, benAcar, ref rakipYorgun); rakipSure = Sure(rakipAks);
                    float gec = -Mathf.Max(RAKIP_GEC * .5f, (benAcar ? benSure : rakipSure) - .25f);
                    benT = benAcar ? 0 : gec; rakipT = benAcar ? gec : 0; benAktif = rakipAktif = hareket = true;
                }
            }
            if (hareket)
            {   // her kare: süre ve faz ilerler (ph değişir, ShowPoz yeniden örnekler)
                ph += dt * .45f; nefesBirik = 0;
                if (benAktif) { benT += dt; if (benT > benSure) { benT = -1; benAktif = false; if (sevincBekle) Sevinc(); } }
                if (rakipAktif) { rakipT += dt; if (rakipT > rakipSure) { rakipT = -1; rakipAktif = false; } }
            }
            else if (!Ayar.reduce) { nefesBirik += dt; if (nefesBirik + dt * .5f >= NEFES_ADIM) { ph += nefesBirik * .45f; nefesBirik = 0; } }   // boşta duruş yavaş: nefes (yön A "oyuncu nefes alır"). 2026-12-22 akıcılık: yarım kare pay, yoksa ekran süresindeki küçük oynama adımı bazen 3 bazen 4 kareye bölüyordu (düzensiz tempo)
            bool yeni = ph != uygPh || durgun == 0; uygPh = ph;
            if (ben != null) { ben.ShowPoz(YER + Ek(BEN), -BEN_YON, "idle", ph); if (yeni) ben.AfisPoz(benT >= 0 ? benAks : null, benT, Agirlik(benT, benSure)); }
            if (rakip != null) { rakip.ShowPoz(YER + Ek(RAKIP), -RAKIP_YON, "idle", ph + .37f); if (yeni) rakip.AfisPoz(rakipT >= 0 ? rakipAks : null, rakipT, Agirlik(rakipT, rakipSure)); }
        }
        float uygPh = float.NaN;
        static float Agirlik(float t, float d) { return t < 0 ? 0 : Mathf.Clamp01(Mathf.Min(t / .2f, (d - t) / .3f)); }
        // Durağan afiş çizilmez (2026-10-27 performans turu 2): hareketi azaltta figürler durur (ph ilerlemez, ShowPoz örneklemez)
        // ama kamera her karede iki derili figürü üç piksel ışıkla 640×748 MSAA RT'ye yeniden çiziyordu. Poz ya da figür
        // değişince (ph ilerler ya da Yenile figürü kurar) iki kare çizilir, sonra kamera kapanır; RT son görüntüyü tutar.
        float sonPh = float.NaN; int durgun;
        // Dondur (2026-11-14 inceleme, fikir 02:05 #2): Hızlı maç, maç kartı, Gelişim gibi alt sayfalar afişi %88'e kadar örterken
        // dans zamanlanıp nefes sürüyor, kamera görünmeyen RT'ye iki derili figür çiziyordu. Donukken Goster çağrılmaz (ph sabit,
        // yeni dans yok), durgun yolu iki kare sonra kamerayı kapatır, RT son kareyi tutar; sayfa kapanınca kaldığı yerden sürer.
        public bool Dondur;
        void Update()
        {
            if (!Dondur) Goster(Mathf.Min(.05f, Time.unscaledDeltaTime));
            if (ph != sonPh) { sonPh = ph; durgun = durgun > 0 ? 1 : 0; } else durgun++;   // nefes adımı tek kare; figür kurulumu (Yenile/Ac durgun=0) iki kare
            bool ciz = durgun < 2; if (kam.enabled != ciz) kam.enabled = ciz;
        }
    }
}
