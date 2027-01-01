// Sahnenin tamamı koddan kurulur: kamera, ışık, kort (saha teması), tribün, hakemler, file, top, iki oyuncu, ses, HUD.
// Akış: menü → perde (smaç perdesi kapanır, maç kurulur, açılır) → (ilk açılışta 3 adımlık antrenman → 5 sayılık Kolay
// ilk maç) → maç → maç sonu (Tüy/XP ödülü). Girdi (kaydırma) → Match (saf C#) → olaylar (vuruş, file, sayı, görev) →
// görünüm ve "his" (vuruş duraklaması Match'te; kamera sarsıntısı/zoom, ekran parlaması, tüy/kıvılcım, dalga, yer izi, ses,
// titreşim burada). Hareketi azalt açıkken sarsıntı, zoom ve vuruş duraklaması yok, patlamalar üçte bir, dalga yok.
// 2026-10-25 eşitlik turu (yasin: "html de yapılan her feature unity dönüşümünde de içermeli"): titreşim desenleri
// (Yerel), Game Center başarımları (Basarim), açılış perdesi ve dönen tüy top (Yukleyici; ses ısınması bitene kadar),
// "Bir maç daha"/"Yeni maç" da perdeyle, ana menüye çıkınca maç bekler ("Maça devam et"), duraklatınca tüm ses susar,
// sayı kazanınca üç renkli kıvılcım ve düşüş yerinde toz + dalga (HTML point).
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public enum Ekran { Menu, Oyun, Bitti }
    // 2026-10-26 adım 7–9: maçın türü (maç sonu ve "Bir maç daha" buna göre). Normal = kariyer ya da Hızlı maç (Ayar.kariyerModu),
    // Dril = antrenman görevi (Core/Dril), Gunluk = Günün maçı (Core/Gunluk), Usta = Usta yolu (Core/UstaYolu).
    // 2026-11-20: Online = arkadaş maçı (Game/Online); ödül, karne ve kariyer işlenmez (EndMatchOnline).
    // 2026-12-14: Bot = dereceli aramada rakip bulunamayınca açıkça "Bot" yazan çevrimdışı rakip (BotBaslat); kupa yok, dereceli ödül tablosu.
    public enum Mod { Normal, Dril, Gunluk, Usta, Online, Bot }

    public partial class GameRoot : MonoBehaviour   // 2026-12-20 partial: anlık tekrar, patron girişi, görsel kart Game/GameRootTekrar.cs
    {
        public Match match; public Camera cam; public Ekran ekran = Ekran.Menu; public bool paused;
        public string bittiBaslik, bittiNot, bittiBilgi, bittiDugme, bittiIpucu, bittiYildiz; public List<Ozet.Kart> bittiKart = new List<Ozet.Kart>(); public bool bittiIlk, ustaDavet, hareketOneri; public float rakipKartT; bool ustaDeneSonraki, ustaDeneBu, ustaDeneMac;
        // Geri sayım (2026-10-30, yasin "1 ok" + "maç başlarken de bir geri sayım"): maç başında ve ralli sürerken duraklatmadan
        // dönüşte oyun 3-2-1 boyunca donuk durur, top yerinde görünür. Toplam 1,2 sn: maç başında rakip kartıyla (1,5 sn) üst
        // üste biner, maç başını uzatmaz. Antrenmanda ve öğretici maçta yok; sayı arasındaki duraklatmadan dönüşte yok (top yok).
        public const float GERI = 1.2f; public float geriT; public static bool geriKapali;   // geriKapali: yalnız ekran turu (kare sayımları geri sayımsız)
        PlayerView me, op, hk1, hk2; public ShuttleView shuttle; NetView net; public Sfx sfx; Hud hud; public Vitrin vitrin; public Afis afis; public Fx fx; public Yukleyici yukleyici;
        // Uzak model (2026-12-22, Game/UzakAg.cs): canlı oyunda rakip ve hakemler sade ağla çizilir. Yakın kamera olan her yerde (maç girişi,
        // tekrar, maç sonu sevinci) tam ağ; değişim çekimin kendi kesmesinde ya da figür uzaktayken olur.
        public static bool UzakKapali;   // yalnız ekran turu: aynı rallide sade ağsız yük ölçülür
        void UzakModel(bool cekimde)
        {
            bool oyun = !UzakKapali && ekran == Ekran.Oyun && girisT <= 0 && match != null && !match.matchDone, u = oyun && !cekimde && !TekrarAktif; int h = u ? 2 : oyun ? 1 : 0;
            if (oyun && TekrarAktif && cekimde) TekrarSade(); else { sadeCek = -1; if (sadeKayit.Count > 0) SadeHazirla(false); if (me != null) me.Sade(u ? 1 : 0); if (op != null) op.Uzak(u); if (hk1 != null) hk1.Sade(h); if (hk2 != null) hk2.Sade(h); }
        }
        // Sahnedeki iki oyuncu (SonIslem elipsleri; hakem yok).
        public void SahneOyunculari(System.Collections.Generic.List<PlayerView> l) { if (me != null) l.Add(me); if (op != null) l.Add(op); }
        public bool bekleyen;   // duraklatılmış maç ana menüde bekliyor (HTML ekran(): "Maça devam et")
        // 2026-12-14 yarım maç kaydı (Core/YarimMac notu): yarim = soğuk açılışta diskten okunan, henüz sürdürülmemiş maç. Menü
        // ikisini tek "bekleyen maç" diye gösterir (BekleyenVar); bellekteki maç her zaman önce gelir.
        public YarimMac yarim; YarimMac yarimUygula; int macTohum;
        public bool bildirimSor;   // 2026-12-14 Günün maçı bildirimi (Game/Bildirim): Oyna bir kez sorar, Günün maçı galibiyetinden sonra
        public bool BekleyenVar { get { return bekleyen || yarim != null; } }
        public string BekleyenSkor { get { return bekleyen && match != null ? match.sc[0] + "–" + match.sc[1] : yarim != null ? yarim.Sc0 + "–" + yarim.Sc1 : ""; } }
        // 2027-01-01 yarım maç kartı (UI/YarimMacKart): bekleyen maçın sayıları, rakibi ve kariyer dışıysa modunun adı.
        public int BekleyenSayi(int i) { return bekleyen && match != null ? match.sc[i] : yarim != null ? (i == 0 ? yarim.Sc0 : yarim.Sc1) : 0; }
        public Style BekleyenRakip
        {
            get
            {
                if (bekleyen && match != null) return match.stil; var y = yarim; if (y == null) return null;
                if (y.mod == "kariyer" && y.g >= 0) return Match.KariyerRakip(y.g);
                if (y.mod == "usta") return UstaYolu.Rakip(Ayar.ilerleme.Usta);
                if (y.mod == "gunluk") return Gunluk.Rakip(Gunluk.Bugun(System.DateTime.Now));
                return y.stil != null && KariyerVeri.Stil.ContainsKey(y.stil) ? KariyerVeri.Stil[y.stil] : null;
            }
        }
        public string BekleyenMod
        {
            get
            {
                string m = bekleyen ? (mod == Mod.Gunluk ? "gunluk" : mod == Mod.Usta ? "usta" : mod == Mod.Normal && !Ayar.kariyerModu ? "hizli" : null) : yarim != null ? yarim.mod : null;
                return m == "gunluk" ? "Günün maçı" : m == "usta" ? "Şampiyon yolu" : m == "hizli" ? "Hızlı maç" : null;
            }
        }
        // Menü kabuğu (2026-10-26, UI Toolkit; Game/UI/UiKok). Hud maç içi + perde için kalır; menü perdeyi buradan okur.
        public UiKok ui; public Hud HudKatman { get { return hud; } }
        GameObject court; Renderer akisR; string courtId, modelId, gorunumId;
        public OdulSonuc odul; public bool yukseltHazir; public Hedef.Bilgi hedef; public bool hedefHazir; bool pencere; Shuttle pencereTop; float sqT; float psvx, psvy, pDive;
        float shake, punch; Vector3 camBase; Quaternion camRot; int seed = 1; Light sun; readonly System.Random rnd = new System.Random();
        bool ogrKayit;
        public Mod mod = Mod.Normal; public string drilId; public GunlukMac gunluk; bool gunlukSonraOyna;
        // Maç sonu ekranının mod farkları: skor satırı (görevde "7/12 hedefte"), önerilen antrenman görevi (kayıpta, Dril.Oner).
        public string bittiSkor, bittiDril;
        // 2026-10-26 maç sonu yön A (Hud.Over): ekranın parçaları ayrı alanlarda (eskiden tek başlık + yıldız dizgesi). Başlık
        // (GALİBİYET), üst satır (tur · basamak · yer), yıldız maskesi (kalıcı, -1 = yıldızsız mod) ve bu maçta yeni gelenler,
        // her yıldızın koşulu, açılan şey (ilk galibiyetin notu), büyük düğmenin alt satırı (sıradaki basamak ve rakip).
        // Eski alanlar (bittiBaslik, bittiYildiz) yazılmaya devam eder: başka okuyan yoksa da ekran turu raporu ve geri dönüş için.
        public bool bittiKazandi; public int bittiMaske = -1, bittiYeniMaske, bittiYildizN = 3, bittiG = -1;
        public int bittiYeniG = -1;   // bu maçta ilk kez kazanılan kariyer basamağı (maç sonu şeridi onu doldurur, 2026-11-12)
        public bool bittiSampiyon; public string bittiBas, bittiUst, bittiAltNot, bittiAcilan, bittiDugmeAlt; public string[] bittiKosul;
        public LigAni dereceAni;   // 2026-12-19 dereceli maç sonu kutusu (Game/HudDerece.cs); yalnız dereceli maçta dolu
        // 2026-12-28 kayıp kartının sözleri (Core/KayipKart): neden, tek çare, en yakın gerçek hedef. Boşsa satır yok.
        public string bittiNeden, bittiCare, bittiHedef;
        void BittiSifirla() { bittiNeden = bittiCare = bittiHedef = null; bittiSampiyon = false; bittiYeniG = -1; bittiKazandi = false; bittiMaske = -1; bittiYeniMaske = 0; bittiYildizN = 3; bittiG = -1; bittiBas = bittiUst = bittiAltNot = bittiAcilan = bittiDugmeAlt = null; bittiKosul = null; dereceAni = null; }
        // Basamak görevinin yıldız yazısı (2026-11-05, Ar-Ge 11:40 #1): bitmediyse bu maçtaki sayısı da yazılır ("3 smaçı karşıla ·
        // 2/3"). Eskiden yenilgide yalnız "✕ 3 smaçı karşıla" görünüyordu; sayaç (Gorev.say) hazırdı, oyuncu "bir tane kalmıştı"yı
        // göremiyordu. Bittiyse ad yalın (tik zaten söyler).
        // Bu maça özgü sözler (Hud.HarfSirala): rakibin adı, görevler, basamağın turu ve yeri, sıradaki basamak. Asya dillerinde harfleri önceden ısıtılır.
        public string IsitSoz()
        {
            var M = match; if (M == null || M.stil == null) return ""; var sb = new System.Text.StringBuilder(M.RakipAd(false)); foreach (var g in M.gorevler) sb.Append(L.Cumle(g.ad));
            int k = M.stil.kariyer; if (KariyerVeri.Var(k)) { sb.Append(L.T(UiKok.TurAd(KariyerVeri.TurOf(k)))).Append(L.T(KariyerVeri.Al(k).yer)); if (KariyerVeri.Var(k + 1)) sb.Append(L.T(UiKok.TurAd(KariyerVeri.TurOf(k + 1)))).Append(L.T(KariyerVeri.Al(k + 1).yer)); }
            return sb.ToString();
        }
        static string GorevKosul(Gorev gv, Match M)
        {
            if (gv == null) return L.T("Basamak görevi");
            string ad = L.Cumle(gv.ad); if (gv.bitti || gv.say == null || gv.hedef <= 1) return ad;
            // Fikir turu 5 Kas 19:40 (inceleme YAP): sayaç varken addaki baştaki hedef sayısı tekrar etmesin; galibiyetin dar üç
            // sütununda "3 smaçı karşıla · 0/3" iki satıra kırılıp "· 0/3" yetim kalıyordu → "Smaçı karşıla 0/3". "10 vuruşluk ralli"
            // gibi sayı sıfatın parçasıysa (-lık/-luk/-lik/-lük) ad olduğu gibi kalır. Sayaç bölünmez boşlukla ada yapışık.
            string pre = gv.hedef + " ", n = Mathf.Clamp(gv.say(M), 0, gv.hedef) + "/" + gv.hedef;
            if (ad.StartsWith(pre))
            {
                string kalan = ad.Substring(pre.Length); int bo = kalan.IndexOf(' '); string ilk = bo > 0 ? kalan.Substring(0, bo) : kalan;
                if (kalan.Length > 0 && !(ilk.EndsWith("lık") || ilk.EndsWith("luk") || ilk.EndsWith("lik") || ilk.EndsWith("lük")))
                    return char.ToUpper(kalan[0]) + kalan.Substring(1) + "\u00a0" + n;
            }
            return ad + " ·\u00a0" + n;
        }
        // Karşılaşılan basamak (g) için üst satır ve sonraki basamağın düğme alt satırı.
        void BittiKariyer(int g, bool won, Match M)
        {
            bittiG = g; var kb = KariyerVeri.Al(g);
            bittiUst = L.T(UiKok.TurAd(KariyerVeri.TurOf(g))) + " · " + (KariyerVeri.BasOf(g) + 1) + "/" + KariyerVeri.BASAMAK + " · " + L.T(kb.yer);
            var gv = M.BasamakGorevi;
            bittiKosul = new[] { L.T("Kazan"), GorevKosul(gv, M), L.T("Rakip ≤ {0}", Ilerleme.FarkSiniri(M.target)) };
            var p = Ayar.ilerleme; int n = won && !p.HepsiBitti ? p.Siradaki() : g;
            if (KariyerVeri.Var(n)) { var nk = KariyerVeri.Al(n); bittiDugmeAlt = L.T(nk.yer) + " · " + KariyerVeri.Rakip(n).isim; }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (ServisLab.Istek) return;   // servis laboratuvarı açılacak: oyun kurulmaz
#endif
            if (FindFirstObjectByType<GameRoot>() == null) new GameObject("BirdieSmash").AddComponent<GameRoot>();
        }

        void Awake()
        {
            Koleksiyon.GearKaynak = () => Ayar.gear;   // 2026-12-19 set unvanı koşulu (Core/Koleksiyon.SetUnvanVar)
            Application.targetFrameRate = 60; Uyanik(false); Ayar.Yukle(); SonsuzZorlukYukle(); Cokme.Basla();   // çökme izi ilk iş (Cokme.cs)
            foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None)) if (c.gameObject.scene.IsValid() && c.transform.root != transform) c.gameObject.SetActive(false);
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.transform.root != transform) l.gameObject.SetActive(false);
            var cg = new GameObject("kamera"); cg.transform.SetParent(transform, false); cam = cg.AddComponent<Camera>(); cg.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.nearClipPlane = .1f; cam.farClipPlane = 80;
            // Yayın ışığı: anahtar ışık kısık (kortun dışı kararsın), dolgu ortamı koyu; kort üstünü CourtView'in tavan lambaları açar.
            var lg = new GameObject("isik"); lg.transform.SetParent(transform, false); sun = lg.AddComponent<Light>(); sun.type = LightType.Directional;
            sun.intensity = .75f; sun.shadows = LightShadows.Soft; sun.shadowStrength = .5f; lg.transform.rotation = Quaternion.Euler(62, -24, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Kit.Hex("#6f8590"); RenderSettings.ambientEquatorColor = Kit.Hex("#3b4c55"); RenderSettings.ambientGroundColor = Kit.Hex("#1a2420");
            QualitySettings.shadowDistance = 40;
            // Fizik adımı kapalı (2026-11-12 inceleme, fikir 07:05 #7): top ve oyuncular Core'da, Rigidbody/Raycast yok; varsayılan
            // her FixedUpdate'te boş PhysX adımı koşuyordu. Kit.Prim çarpıştırıcı önbelleği (yalnız kurulum maliyeti) şimdilik yok.
#if UNITY_2022_2_OR_NEWER
            Physics.simulationMode = SimulationMode.Script;
#else
            Physics.autoSimulation = false;
#endif
            // Kenar yumuşatma (2026-10-26, yasin "saha nizami çizilmeli"): 4 cm'lik saha çizgileri uzak yarıda 1 pikselin altına
            // iniyor, MSAA yokken kırık/kesik görünüyordu. MSAA, gölge ve çözünürlük cihaza göre Kalite'de.
            Kalite.Kur(gameObject, cam);
            shuttle = ShuttleView.Build(transform); shuttle.cam = cam; sfx = Sfx.Build(transform, cg.transform);
            vitrin = Vitrin.Build(transform); Vitrin.DansSes = sfx.Dans; afis = Afis.Build(transform); Afis.DansSes = sfx.Dans; fx = Fx.Build(transform, cam); yukleyici = Yukleyici.Build(transform);
            hud = gameObject.AddComponent<Hud>(); hud.root = this; hud.Acilis();
            gameObject.AddComponent<KadrajIsaret>().root = this;   // yüksek top: ekran dışı işareti (Core/Kadraj)
            sfx.menude = () => ekran == Ekran.Menu && !hud.PerdeKapali;   // menü müziği: perde kapanırken söner, maçta yok
            sfx.sakin = () => hud.PerdeKapali || ekran != Ekran.Oyun || paused || match == null || match.between || match.s == null;
            sfx.derinSakin = () => hud.PerdeKapali || ekran == Ekran.Menu && Kalite.MenuDurgun;   // ek ses sırası (Sfx.IsitIsle notu)
            Basarim.Esitle(Ayar.kariyer, Ayar.bestRally); Basarim.Giris(Ayar.kariyer);
            Online.Dinle();   // Game Center girişi + gelen arkadaş daveti (2026-11-21: herkese açık; giriş Basarim ile aynı oturum)
            match = new Match(1, new MatchOptions { easy = Ayar.easy, solak = Ayar.solak, target = Ayar.target, saha = Ayar.saha });   // menü arkasında duran sahne
            Kur(match);
            AudioListener.volume = Ayar.ses ? 1 : 0;
            Bildirim.DurumSor(); Bildirim.Iptal();   // açılış: bekleyen "Günün maçı hazır" bildirimi silinir (oyuncu zaten burada)
            yarim = EkranTuru.Acik ? null : YarimMac.Oku(PlayerPrefs.GetString(YarimMac.ANAHTAR, ""), System.DateTime.UtcNow, Gunluk.Tarih(System.DateTime.Now));   // menü ilk kurulumda "Maça devam et" desin
            ui = UiKok.Kur(this);   // sahne ve Ayar hazır olduktan sonra: ilk kurulum Ayar ve vitrini okur
            OlcumUnity.Kur(this);   // 2026-12-14 oyun içi ölçüm (GameAnalytics; rıza ve olaylar Game/OlcumUnity + Core/Olcum)
        }

        // Ekran yalnız maçta/antrenmanda açık kalır (Ar-Ge 25 Eki #3): menüde, duraklatmada ve maç sonunda sistem ayarı
        // geçerli; masada unutulan telefon kararır, pil bitmez. Oyun sırasında dokunuş seyrek olabildiği için orada kapalı.
        static void Uyanik(bool acik) { Screen.sleepTimeout = acik ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting; }

        // Sahneyi maça göre kur: saha değiştiyse kort, model değiştiyse oyuncular ve hakemler, rakip forması her maçta.
        void Kur(Match M)
        {
            string ck = M.saha + "|" + CourtView.Cevre + "|" + CourtView.CevreTur + (CourtView.CevreFinal ? "|f" : "");   // tur çevresi (2026-11-16) de kort anahtarında
            if (court == null || courtId != ck)
            {
                if (court != null) Destroy(court); Color bg; court = CourtView.Build(transform, M.saha, out bg); cam.backgroundColor = bg; courtId = ck;
                var ak = court.transform.Find(CourtView.AKIS); akisR = ak != null ? ak.GetComponent<Renderer>() : null;
            }
            var gor = PlayerView.Benim(); string gk = gor.Anahtar();
            if (me == null || modelId != Ayar.model || gorunumId != gk)
            {
                if (me != null) Destroy(me.gameObject);
                me = PlayerView.Build(transform, Ayar.model, true, gor.forma, false, gor); gorunumId = gk;
                if (hk1 == null || modelId != Ayar.model)
                {
                    if (hk1 != null) { Destroy(hk1.gameObject); Destroy(hk2.gameObject); }
                    hk1 = PlayerView.Build(transform, Ayar.model, false, Kit.Hex("#0a1530"), true); hk2 = PlayerView.Build(transform, Ayar.model, false, Kit.Hex("#0a1530"), true);
                    foreach (var h in new[] { hk1, hk2 }) foreach (var t in h.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = CourtView.HAKEM_KATMAN;   // tavan lambaları hakemi çizmez (CourtView.Isik)
                }
                modelId = Ayar.model;
            }
            if (op != null) Destroy(op.gameObject);
            var opR = Kit.Hex(Match.OpRenk(M.stil, Ayar.FORMA)); var opG = PlayerView.Rakip(M.stil, opR); op = PlayerView.Build(transform, PlayerView.ModelAd(opG), false, opR, false, opG); op.RakipKur(); if (M.stil != null && M.stil.patron && M.stil.imza != null) op.ImzaIsit();   // imza ışığı perde arkasında (22:05 #1)
            // 2026-10-26: rakibin tipi/saçı/ayakkabısı stil.json gorunum
            if (net != null) Destroy(net.gameObject); net = NetView.Build(transform, M.net);
            input.Reset(); lastW = 0;
        }

        public void ModelDegisti() { modelId = null; Kur(match); vitrin.Yenile(); }
        // 2026-10-31 akşam (yasin: "menüdeki tıklamalar geçişler akıcı olmalı"): Dolap'tan her çıkışta Kur(match) rakibi ve
        // fileyi sıfırdan kuruyordu (FBX örnekleme, malzemeler); hiçbir şey değişmese de sekme geçişi bir kare takılıyordu.
        // Görünüm anahtarı ve model aynıysa sahne kurulmaz; ekipman hesabı yine yapılır.
        public void GorunumDegisti()
        {
            Ayar.GearHesap(); if (ekran != Ekran.Oyun) match.me.el = Ayar.solak ? -1 : 1;   // menü arkasındaki sahne de seçilen elle oynar
            if (me == null || modelId != Ayar.model || gorunumId != PlayerView.Benim().Anahtar()) Kur(match);
            vitrin.Yenile();
        }
        public void SahaDegisti() { if (ekran != Ekran.Oyun) { match.saha = Ayar.saha; CourtView.Cevre = null; CourtView.CevreTur = -1; CourtView.CevreFinal = false; Kur(match); } }
        // 2026-11-13 inceleme #4: Hızlı maç saha çipi her dokunuşta bütün kortu (tribün, ışık, LED) dokunuşla aynı karede yıkıp
        // kuruyordu; menü açıkken ana kamera sahneyi çizmiyor (UiKok cullingMask 0), kurulan kort görünmüyordu. Çip artık yalnız
        // seçimi yazar; kort Oyna → StartMatch → MacKur → Kur(match) içinde, maç perdesinin arkasında kurulur. Ekran/mağaza
        // turları sahneyi hemen görmek istediği için SahaDegisti (anında kurulum) onlarda kalır.
        public void SahaSecildi() { if (ekran != Ekran.Oyun) match.saha = Ayar.saha; }

        // Perde (HTML start(): perde({hazir, ortunce: maciKur})): disk kapanınca maç kurulur, sonra açılır.
        // 2026-11-30 inceleme (fikir 17:06 #3): Hızlı maç ve Kariyer Oyna'sı tam kaydı (senkron PlayerPrefs.Save) perdenin ilk
        // karesinde yapıyordu; artık KaydetSonra ile kirli bırakır, perde ekranı örtünce (maç kurulumuyla aynı gizli karede) yazılır.
        public void Oyna() { hud.Perde(() => { if (Ayar.KayitKirli) Ayar.Kaydet(); if (!Ayar.antrenman) StartMatch(true, true, false); else StartMatch(false, false, false); }); }
        public bool Hazir() { return sfx.Hazir; }   // perde ancak vuruş sesleri hazırlanınca açılır (HTML perde o.hazir)
        // Menüdeki "Temel ders" (ve Ayarlar'daki "Hızımı ölç"): ilk açılışın vuruşları + drop, çünkü hız ölçümü yavaş ve hızlı kaydırmayı
        // birlikte ister (Core/HizOlcek). Bitince ilk maç yerine sayfaya dönülür (GameRootRehber).
        public void NisanOlc() { hud.Perde(() => DersBaslat(new[] { Rehber.NISAN.id }, null)); }
        public void Antrenman() { hud.Perde(() => DersBaslat(Rehber.TEMEL, null)); }
        bool dersBitti;

        public void StartMatch(bool ogr, bool kisa, bool ilk)
        {
            SirtAg.Bosalt();   // Dolap'ta bakılıp giyilmeyen ürünler; dokuyu perdedeki UnloadUnusedAssets siler (Hud bosalt)
            ustaDeneBu = ustaDeneSonraki && !ogr; ustaDeneSonraki = false;   // Zor daveti yalnız bu maç (Ayar.zorluk değişmez; rakip Zor kademesinde, oyuncunun hareket ayarı aynı)
            var o = Secenek(ogr); o.ilk = ilk; o.ogrKisa = kisa;
            IlkMac.Uygula(o);   // 2026-12-14 (B1): 5 sayılık ilk maç oyuncunun zorluk ayarından bağımsız yumuşak rakiple (Core/IlkMac)
            // Kariyer (2026-10-26, harita): haritadan seçilen açık basamak, yoksa sıradaki. Uzunluk basamaktan (Tur 1'de 0 =
            // oyuncunun seçimi, bugünkü davranış; Asya Turu 5, finali 11).
            if (Ayar.kariyerModu && !ogr)
            {
                int g = Ayar.kariyerSecim >= 0 && Ayar.ilerleme.Acik(Ayar.kariyerSecim) ? Ayar.kariyerSecim : Ayar.ilerleme.Siradaki(); var kb = KariyerVeri.Al(g);
                o.stil = Match.KariyerRakip(g); o.saha = kb.saha; if (kb.uzunluk > 0) o.target = kb.uzunluk; o.degistirici = kb.degistirici;   // kural maçı (veri; çoğu basamakta null)
                // Tur çevresi (2026-11-16 inceleme, fikir 17:05 #1): turnuva sahasının duvarı/LED/flamaları tura göre; final basamağı kısık ışık.
                var kt = KariyerVeri.Turlar; int ti = KariyerVeri.TurOf(g); CourtView.Cevre = kt != null && ti < kt.Length ? kt[ti].id : null; CourtView.CevreTur = CourtView.Cevre != null ? ti : -1; CourtView.CevreFinal = KariyerVeri.BasOf(g) == KariyerVeri.BASAMAK - 1;
            }
            else if (rovansSiradaki != null) o.stil = rovansSiradaki;   // Rövanş: az önce yenen rakip (saha Ayar.saha, zaten aynı)
            // 2026-11-26 (yasin: "Rakiplerin tipleri tekrar oyna deyince değişmemeli"): kazandıktan sonra ana düğme ("Bir maç daha")
            // rastgele havuzdan yeni tarz çekiyordu (HizliSec son tarzı bile dışlıyor). Artık aynı tarz gelir; güç yine oyuncunun
            // bugünkü seviyesinden (Serbest), çünkü galibiyetle seviye değişmiş olabilir. Yeni rakip Oyna › Hızlı maç'tan seçilir.
            else if (tekrarId != null && KariyerVeri.Stil.ContainsKey(tekrarId)) o.stil = KariyerVeri.Serbest(tekrarId, Ayar.ilerleme);
            else if (HizliSecili() != null) o.stil = KariyerVeri.Serbest(HizliSecili(), Ayar.ilerleme);   // 2026-11-11: oyuncunun seçtiği rakip, güç yine oyuncunun seviyesinden
            else o.stil = KariyerVeri.Serbest(KariyerVeri.HizliSec(Ayar.ilerleme, sonHizliStil != null ? sonHizliStil.id : null, rnd), Ayar.ilerleme);   // 2026-10-27: oyuncunun kariyer seviyesinde (KariyerVeri.Serbest); 2026-11-08: havuz = ilk üç + kariyerde yendiğin tarzlar, art arda aynı rakip yok
            sonHizliStil = Ayar.kariyerModu && !ogr ? null : o.stil;   // Match tarzı ölçekleyip klonlar (rakipK); rövanş ölçeksiz aslını taşır
            rovansSiradaki = null; rovansStil = null; tekrarId = null;
            mod = Mod.Normal; MacKur(seed++ * 7919 + (int)(Time.realtimeSinceStartup * 1000), o);
        }
        // 2026-12-14 (B4, Core/HizOlcek notu): maçın ham vuruş hızları birikir; PASIF_N'e ulaşınca bir kez değerlendirilir. Sonuç
        // varsa sonraki maçtan itibaren çarpan olur (hizDurum 2), yoksa varsayılan eşiklerle sürer ve toplama durur (hizDurum 3).
        void HizPasifIsle(Match M)
        {
            if (M == null || M.hamHiz == null || M.hamHiz.Count == 0 || !Ayar.HizTopla) return;
            foreach (var v in M.hamHiz) if (Ayar.hizPasif.Count < HizOlcek.PASIF_TAVAN) Ayar.hizPasif.Add(v);
            M.hamHiz = null;
            if (Ayar.hizPasif.Count >= HizOlcek.PASIF_N)
            {
                float k = HizOlcek.Pasif(Ayar.hizPasif); Ayar.hizPasif.Clear();
                if (k > 0) { Ayar.hizOlcek = k; Ayar.hizDurum = 2; } else Ayar.hizDurum = 3;
            }
            Ayar.KaydetSonra();
        }
        // Hızlı maçta seçili rakip (2026-11-11 inceleme, fikir 22:05 #1): yalnız havuzdaysa (ilk üç + kariyerde yendiğin tarzlar);
        // değilse null = rastgele. Kolay rakip seçip Tüy kasmak yok: güç Serbest'te oyuncunun kariyer seviyesinden.
        public static string HizliSecili()
        {
            var id = Ayar.hizliRakip; if (string.IsNullOrEmpty(id)) return null;
            return KariyerVeri.HizliHavuz(Ayar.ilerleme).Contains(id) ? id : null;
        }
        MatchOptions Secenek(bool ogr)
        {
            Ayar.GearHesap(); CourtView.Cevre = null; CourtView.CevreTur = -1; CourtView.CevreFinal = false;   // tur çevresi yalnız kariyer maçında (StartMatch Secenek'ten sonra yazar)
            // Usta daveti bayrağı burada TÜKETİLİR: Günün maçı/Usta yolu/görev StartMatch'e uğramadan Secenek çağırır, bayrak sızmasın.
            bool ud = ustaDeneBu && !ogr; ustaDeneBu = false; ustaDeneMac = ud;
            // 2026-11-14: Zor daveti de yalnız rakibi Zor'a alır; oyuncunun hareket ayarı (Ayar.hareket) olduğu gibi kalır.
            return new MatchOptions { easy = Ayar.easy, solak = Ayar.solak, kosuYardim = Ayar.kosuYardim, rakipK = ud ? Ayar.ZORLUK_RAKIP[2] : Ayar.RakipK, sert = ud || Ayar.zorluk >= 2, lastik = ud ? Ayar.ZORLUK_LASTIK[2] : Ayar.Lastik, target = Ayar.target, reduce = Ayar.reduce, ogr = ogr, bestRally = Ayar.bestRally, saha = Ayar.saha, gs = Ayar.GS, formaRenk = Ayar.FORMA, hizK = Ayar.HizK, nisanDers = true, kontrol = true, kontrolPay = Ilerleme.KontrolPay(ud ? 2 : Ayar.zorluk, Ayar.ilerleme != null ? Ayar.ilerleme.Yardim : 0), yardim = Ayar.ilerleme != null && Ayar.zorluk <= 1 ? Ayar.ilerleme.Yardim : 0 };   // yardım kademesi zorluğa bağlı (Kolay/Orta), koşuya değil
        }
        // Maç kurulumunun ortak kuyruğu (2026-10-26: dört mod aynı yoldan; davranış eski StartMatch'le birebir).
        [System.NonSerialized] public int ekranMekan = -1;
        public static int TurTohum;   // yalnız ekran turu (EkranTuruHiz): 0 değilse her maç aynı tohumla kurulur, iki koşu aynı ralliyi çizer
        void MacKur(int tohum, MatchOptions o)
        {
            if (mod != Mod.Dril) donus = null;   // başka maç başladı: antrenmandan dönülecek rövanş yok
            if (EkranTuru.Acik && TurTohum != 0) { tohum = TurTohum; o.kontrol = false; }   // hız turu: rakip payı da kapalı, yoksa iki sürüm ayrı ralliyi ve ayrı sayının tekrarını ölçer (docs/performans.md)
            // Kariyer ve online ortamını kendi yazar (CevreTur ≥ 0); kalan her maç (hızlı maç, Günün maçı, Usta yolu) sahasının
            // ortamında, antrenman ve driller antrenman ortamlarından birinde oynanır (2026-12-01, CourtView.MEKAN_HIZLI).
            if (EkranTuru.Acik && ekranMekan >= 0) { CourtView.Cevre = null; CourtView.CevreTur = ekranMekan; }   // yalnız ekran turu: ortam_<n> kareleri
            if (CourtView.CevreTur < 0)
            {
                int hi;
                if (o.ogr || o.dril != null) CourtView.CevreTur = CourtView.MEKAN_ANTRENMAN[(tohum & 0x7fffffff) % CourtView.MEKAN_ANTRENMAN.Length];
                else if (o.saha != null && CourtView.MEKAN_HIZLI.TryGetValue(o.saha, out hi)) CourtView.CevreTur = hi;
            }
            // Yarım maç (YarimDevam): aynı tohum ve uzunlukla kurulur ki rakip, görevler ve maç aynı olsun; puan durumu sonra uygulanır.
            var yu = yarimUygula; yarimUygula = null; if (yu != null) { tohum = yu.tohum; o.target = yu.target; }
            yarim = null; if (PlayerPrefs.HasKey(YarimMac.ANAHTAR)) PlayerPrefs.DeleteKey(YarimMac.ANAHTAR);   // yeni maç eski yarım maçı siler (menü bunu iki adımla sorar)
            macTohum = tohum; match = new Match(tohum, o); bool surdu = yu != null && match.DurumUygula(yu.durum); Basarim.MacBasla();
            kartKarne = KartKarneKur(o);   // 2026-12-20 maç başı rakip kartı: aranızdaki karne, son skor, baş rakip (Hud.RakipKart)
            if (!o.ogr && o.dril == null && Ayar.HizTopla) match.hamHiz = new List<float>();   // 2026-12-14 (B4): ölçülmemiş oyuncunun vuruş hızı maçta toplanır (Core/HizOlcek.Pasif)
            Ayar.DenemeMacBasi(!(o.ogr || o.dril != null));   // 2026-12-14 kostüm denemesi: önceki maçta giyildiyse eski seçim döner (Kur okumadan önce)
            Kur(match); ekran = Ekran.Oyun; paused = false; Uyanik(true); ogrKayit = false; rakipKartT = o.ogr ? 0 : 1.5f; geriT = o.ogr || geriKapali ? 0 : GERI; erkenN = 0; System.Array.Clear(iskaN, 0, iskaN.Length); yerN = 0; yerTop = null; yardimN = 0; yardimTop = null; hazirN = 0; enerjiDolu = match.energy >= 1;
            fx.Temizle(); sfx.CrowdStart(); salonHey = 0; salonSicra = -1; salonDalga = -99; dalgaOldu = false; mpYan = -1; ledKod = int.MinValue; ledSmacT = 0; seriBen = 0; seriBasFark = 0; seriGeriDondu = false; ledSeriT = 0; pencere = false; sfx.SuAlti(false); ReklamKartKapat(); ReklamSdk.OdulluHazirla(); odul = null; hud.MacBasi(); vitrin.Kapat(); afis.Kapat(); vitrin.Bosalt(); afis.Bosalt();
            bekleyen = false; AudioListener.pause = false; sfx.Isit();   // tel/raket değiştiyse yeni sesler perde kapalıyken
            bittiSkor = null; bittiDril = null;
            GirisKur(o); TekrarMacBasi();   // 2026-12-20: tekrar tamponu ve paylaşım anının maç başı değerleri (GameRootTekrar)
            if (surdu) { rakipKartT = 0; girisT = 0; }   // sürdürülen maçta rakip kartı ve giriş sözü yeniden çıkmaz
            OlcumUnity.MacBasladi(this);
        }

        // ---- Online arkadaş maçı (2026-11-20; taşıma Game/Online, kurallar Core/Oturum + Core/Uzak) ----
        // Akış: OnlineAra → Apple'ın eşleştirme sayfası → iki telefon bağlanır → selamlaşma (kart + servis kurası) → perde →
        // OnlineMacKur. Davet edilen tarafta OnlineAra yok: davet kabul edilince aynı yol Online.Tik'ten başlar.
        // Maçta duraklatma yok (iki telefonun saati birlikte akmalı, Core/Uzak başı); uygulamadan çıkan ya da bağlantısı
        // kopan oyuncu Oturum.SESSIZ_KOPMA sonra hükmen kaybeder.
        // 2026-12-14 (profil değerlendirmesi C4/C5, yasin: "Bu eksiklerimi hepsini düzeltelim"): duraklat yerine "Maçtan çık" (Hud
        // onay kartı → OnlineCik → Match.Ayril, yenilgi); arka planda SESSIZ_KOPMA - 1 sn ve üstü kalan dönünce çekilmiş sayılır
        // (OnApplicationPause); dereceli maç başında bekleyen yenilgi yazılır (Derece.MacBasladi). Maç sonu ana düğmesi maçın geldiği
        // yola göre: dereceli → "Bir dereceli daha", kodlu oda → oda sekmesi, Game Center → eşleştirme sayfası (onlineYol).
        Oturum onlineOturum;   // süren maçın oturumu: yeni oturumun paketleri eski maça verilmesin
        enum OnlineYol { GameCenter, Oda, Dereceli }
        OnlineYol onlineYol;
        float arkaPlanT = -1;   // online maçta arka plana geçiş anı (gerçek zaman); -1 = yok
        public void OnlineCik() { if (mod == Mod.Online && match != null && match.uzak != null && !match.over) { Cokme.Olay("online maçtan çıkıldı"); match.Ayril(); } }
        public void OnlineAra() { Online.Ara(); }
        void OnlineTik(float dt)
        {
            bool macta = mod == Mod.Online && ekran != Ekran.Menu && match != null && match.uzak != null && Online.oturum == onlineOturum;
            if (Online.Tik(dt, macta ? match.uzak : null))
            {
                // Maç yalnız menüden ya da online sonuç ekranından başlar: süren maçın ortasında kabul edilen davet o maçı
                // (kaydını, ödülünü) yarıda kesmesin. Öyle bir davette bağlantı kapanır, çağıran "rakip ayrıldı" görür.
                // 2026-12-27: menüdeyken önce "Rakip bulundu" anı (UI/SalonEkran.cs), sonunda aynı perde.
                if (ekran == Ekran.Menu && ui != null && ui.SalonBulundu(Online.oturum, () => hud.Perde(OnlineMacKur))) return;
                if (ekran == Ekran.Menu || mod == Mod.Online && ekran == Ekran.Bitti) hud.Perde(OnlineMacKur); else Online.Kapat();
                return;
            }
            // Maç kurulmadan kopan oturum (rakip vazgeçti, sürümler uyuşmadı): kapanır, oyuncu olduğu ekranda kalır.
            if (!macta && Online.oturum != null && Online.oturum.durum == Oturum.Durum.Koptu) Online.Kapat();
        }
        void OnlineMacKur()
        {
            if (ui != null) ui.SalonMacBasladi();
            var ot = Online.oturum; if (ot == null || ot.durum != Oturum.Durum.Hazir) return;
            var o = Secenek(false);
            // İki telefonda aynı kural (oyuncunun zorluk ayarı sayılmaz): 11 sayı. Ekipman gücünü Match nötrler (eşit güç, yasin
            // 2026-11-07). Rakip yapay zekâ ayarları boşta. 2026-11-21 (yasin: hareket "en baştan assisted, semi-assisted ve pro"):
            // koşuyu oyuncunun kendi seçimi yapar (Yardımlı oyuncu otomatik koşar); yardım güç vermez, Match uzak maçta kolay modun
            // erişim, ivme ve vuruş notu kolaylığını kapatır (Match.KE). Eskiden herkes Yarı yardımlı oynuyordu.
            o.easy = Ayar.hareket == 0; o.kosuYardim = Ayar.hareket == 1; o.sert = false; o.target = 11; o.yardim = 0; o.uzak = true; o.uzakServis = ot.servisBende ? "me" : "op";
            // Rakibin adı kartından (Game Center takma adı). 2026-11-30: görünüşü de kartından (Style.kart → PlayerView.Rakip):
            // rakip senin Dolap'ta giydiğini görür. Kart yoksa (eski sürüm) varsayılan tarz figürü.
            var st = Match.STIL[Match.STIL_SIRA[0]].Clone(); st.isim = ot.rakip != null && !string.IsNullOrEmpty(ot.rakip.ad) ? ot.rakip.ad : L.T("Rakip"); st.kart = ot.rakip;
            // Sevinç ve maç sonu hareketi de kartından (yasin aynı gün: "sevinçlerimi, hareketlerimi de görmeli"); RakipSecim doğrular.
            if (ot.rakip != null) { string sv; if (ot.rakip.gorunus.TryGetValue(Kozmetik.SEVINC, out sv)) st.sevinc = sv; if (ot.rakip.gorunus.TryGetValue(Kozmetik.MAC_SONU, out sv)) st.macSonu = sv; }
            // Kaybedince tepki (2026-12-14): online rakip insan, Blaze'in (tabandaki ilk tarz) sinirli kişiliğini taşımasın; varsayılan.
            st.kayipUzun = st.kayipOrta = null;
            o.stil = st;
            // Ortam (2026-12-01, yasin: "online maçlarda da random ortam olsun, elimizdeki ortamlardan"): kariyer turlarının mekânlarından
            // biri, iki telefonda aynı (Oturum.ortak). Yalnız görünüm (duvar, zemin, ışık); saha kuralı ve fizik aynı. Eskiden her
            // telefon kendi Ayar.saha'sını gösteriyordu. Secenek çevreyi sıfırladığı için ondan sonra yazılır.
            // Havuz: kariyerin sekiz mekânı + online için üretilen görseller (CourtView.MEKAN_ONLINE).
            var okt = KariyerVeri.Turlar; int on = okt != null ? Mathf.Min(okt.Length, CourtView.MEKAN_SAYI) : 0, oh = on + CourtView.MEKAN_ONLINE.Length;
            {
                int oi = (int)(((long)ot.ortak + ot.macNo++) % oh); o.saha = "turnuva"; CourtView.CevreFinal = false;
                if (oi < on) { CourtView.Cevre = okt[oi].id; CourtView.CevreTur = oi; } else { CourtView.Cevre = null; CourtView.CevreTur = CourtView.MEKAN_ONLINE[oi - on]; }
            }
            mod = Mod.Online; onlineOturum = ot; onlineYol = Online.dereceli ? OnlineYol.Dereceli : UgsAg.Aktif ? OnlineYol.Oda : OnlineYol.GameCenter;
            onlineRakipId = onlineYol == OnlineYol.GameCenter ? Online.RakipId() : null;   // 2026-12-20 arkadaş karnesi (maç sonunda bağlantı kopmuş olabilir)
            MacKur(seed++ * 7919 + (int)(Time.realtimeSinceStartup * 1000), o);
            if (onlineYol == OnlineYol.Dereceli) Derece.MacBasladi(ot.rakip);
        }

        // ---- Rakip karnesi kartı (2026-12-20, yasin "Hepsine başla"; öneri belgesi #2 ve #12) ----
        // Maç başı rakip kartında tek satır: "Aranızda 2–1 · Son maç 19–21 · Baş rakip". Çevrimdışı rakip karnesi (Ayar.Karne;
        // kariyer, Hızlı maç, Günün maçı, Usta yolu) ya da Game Center arkadaş maçında arkadaş karnesi ("Bu sezon 2–1 · toplam 5–3").
        // İlk karşılaşmada satır yok (karne boş). Dereceli, oda ve bot maçında yok. Yazı maç başında bir kez kurulur (OnGUI okur).
        public string kartKarne; string onlineRakipId;
        // Online rakip insan (2026-12-27): maç başı kartında tabandaki bot tarzı ("Smaşçı. Her baş üstü topu smaçlar…") yazılmaz. Derecelide ligi ve
        // kupası (yerleşmemişse "Yerleşme maçları"), oda ve arkadaş maçında seviyesi; kartı gelmediyse yalnız adı (null).
        public string OnlineKartAlt()
        {
            var k = match != null && match.stil != null ? match.stil.kart : null; if (k == null) return null;
            return onlineYol == OnlineYol.Dereceli ? (k.kupa >= 0 ? L.T(Lig.Ad(k.kupa)) + " · " + k.kupa.ToString(L.Kultur) : L.T("Yerleşme maçları")) : L.T("Seviye {0}", k.seviye);
        }
        string KartKarneKur(MatchOptions o)
        {
            if (o.ogr || o.dril != null || o.stil == null || mod == Mod.Bot || mod == Mod.Dril) return null;
            if (mod == Mod.Online)
            {
                if (onlineYol != OnlineYol.GameCenter || string.IsNullOrEmpty(onlineRakipId)) return null;
                var a = Ayar.ArkKarne(onlineRakipId); if (a == null || a.tg + a.ty == 0) return null;
                return L.T("Bu sezon {0}–{1}", a.sg, a.sy) + " · " + L.T("toplam {0}–{1}", a.tg, a.ty);
            }
            string k = Ayar.KarneAnahtar(o.stil); int g, y; if (!Ayar.Karne(k, out g, out y)) return null;
            string s = L.T("aranızda {0}–{1}", g, y); if (s.Length > 0) s = char.ToUpper(s[0]) + s.Substring(1);
            int sa, sb; if (Ayar.KarneSon(k, out sa, out sb)) s += " · " + L.T("Son maç {0}", sa + "–" + sb);
            if (k == Ayar.BasRakip()) s += " · " + L.T("Baş rakip");
            return s;
        }

        // Bot rakip (2026-12-14, profil değerlendirmesi C4: "rakip bulunamazsa maç yok"). Dereceli arama sonuçsuz kalınca ya da
        // beklemek istemeyen oyuncuya lig kartında "Botla oyna". Açıkça bot: adı "Bot", maç başı kartı ve sonuç başlığı "Bot maçı".
        // Rakip hızlı maçın havuzundan, oyuncunun kariyer seviyesinde (Serbest); kurallar dereceliyle aynı: 11 sayı, ekipman nötr,
        // gizli yardım ve lastik yok. Kupa ve gizli puan DEĞİŞMEZ, yerleşme sayılmaz: bota karşı kolay galibiyetle lig tablosu
        // şişmesin (çevrimdışı maç sunucuya sorulmadan tekrar tekrar oynanabilir). Ödül dereceli tablosu (Gear.DereceliOdul):
        // hızlı maçtan az, yani Tüy kasmak için bot yolu açılmaz. Duraklat çalışır (karşıda insan yok).
        public void BotBaslat()
        {
            Online.Kapat();
            hud.Perde(() =>
            {
                var o = Secenek(false);
                o.target = 11; o.gs = GearStats.Notr; o.yardim = 0; o.lastik = 0; o.sert = false; o.kontrolPay = 1;   // çevrimiçi bot olduğu gibi (2026-12-28)
                var st = KariyerVeri.Serbest(KariyerVeri.HizliSec(Ayar.ilerleme, sonHizliStil != null ? sonHizliStil.id : null, rnd), Ayar.ilerleme);
                st.isim = L.T("Bot"); o.stil = st;
                rovansSiradaki = null; rovansStil = null; tekrarId = null;
                mod = Mod.Bot; MacKur(seed++ * 7919 + (int)(Time.realtimeSinceStartup * 1000), o);
            });
        }
        void EndMatchBot(bool won)
        {
            ekran = Ekran.Bitti; Uyanik(false); var M = match; bittiIlk = false; sfx.MacSonu(won); sfx.Ugultu(false, 0);
            BittiSifirla(); bittiKazandi = won; ustaDavet = false; hareketOneri = false; rovansStil = null; gunlukSonraOyna = false;
            bittiBas = won ? (L.Tr ? "Galibiyet" : L.T("@Galibiyet")) : L.T("Bu sefer rakip aldı"); bittiBaslik = bittiBas;
            bittiUst = L.T("Bot maçı") + " · " + L.T("kupa değişmez");
            DereceliOdulVer(won, M);
            bittiKart = Ozet.Kartlar(M); bittiBilgi = ""; bittiIpucu = null; hud.ayrinti = false; KayipSozleri(M, won, false);
            if (odul != null && odul.ek.Count > 0) bittiBilgi = L.T("Ödüller: {0}", string.Join(" · ", odul.ek.ConvertAll(q => L.Cumle(q)).ToArray()));
            bittiDugme = L.T("Dereceli rakip ara");
            if (won) hud.Konfeti();
        }
        // Dereceli ve bot maçının Tüy/XP'si (Gear.DereceliOdul): sonuç kartı çevrimdışı maçla aynı ödül satırını çizer.
        void DereceliOdulVer(bool won, Match M)
        {
            yukseltHazir = false; hedefHazir = false; hedef = new Hedef.Bilgi();
            bool hazirOnce = YukseltAlinir(Ayar.gear.Seviye());
            odul = Ayar.gear.DereceliOdul(won, M.hukmen, M.sc[0] + M.sc[1], System.DateTime.Now);
            if (odul.tuy <= 0 && odul.xp <= 0) { odul = null; return; }   // kendi çekilmem: "+0 Tüy" satırı yazılmaz
            PlayerPrefs.SetString(Hedef.SON_ANAHTAR, Hedef.SonEkle(PlayerPrefs.GetString(Hedef.SON_ANAHTAR, ""), odul.tuy));
            if (odul.sonra > odul.once) Yerel.Hap("flow");
            if (odul.sonra >= 30) Basarim.Ver(Basarim.EFSANE);
            yukseltHazir = !hazirOnce && YukseltAlinir(odul.sonra);
            HedefHesapla(); kaydetBekle = true; kayitErteleT = Time.unscaledTime + KAYIT_ERTELE;
        }
        // Arkadaş maçının sonu: yalnız sonuç. Tüy/XP, karne, kariyer, başarım ve mağaza puanı isteği yok (iki telefonla ödül
        // kasılmasın). 2026-12-14: dereceli maç küçük Tüy/XP verir (Gear.DereceliOdul; rastgele eşleşmede iki telefonu
        // ayarlamak zor, oran yine de hızlı maçın altında); sunucu doğrulaması hâlâ 3. aşamada. Bağlantı açık kalır: son sayı paketi karşıya
        // ulaşsın; sonuç ekranından çıkınca kapanır (AnaMenu).
        void EndMatchOnline(bool won)
        {
            ekran = Ekran.Bitti; Uyanik(false); var M = match; bittiIlk = false; sfx.MacSonu(won); sfx.Ugultu(false, 0);
            BittiSifirla(); bittiKazandi = won; ustaDavet = false; hareketOneri = false; rovansStil = null; gunlukSonraOyna = false; odul = null;
            bittiBas = won ? (L.Tr ? "Galibiyet" : L.T("@Galibiyet")) : L.T("Bu sefer rakip aldı"); bittiBaslik = bittiBas;
            bittiUst = L.T("Arkadaş maçı") + " · " + M.RakipAd(false);
            bool kopusBende = M.uzak != null && M.uzak.kopusBende;   // 2026-12-14: kendi ağım koptu (Core/Oturum), yenilgi bende
            if (M.hukmen) bittiAltNot = L.T(won ? "Rakip maçtan ayrıldı." : kopusBende ? "Bağlantın koptu, maç yenilgi sayıldı." : "Maçtan ayrıldın.");
            if (Online.dereceli)
            {
                // Dereceli (UgsEsles): sonuç Derece'ye işlenir; başlık ve alt not kupa farkını söyler.
                int kf = Derece.Uygula(won, onlineOturum != null ? onlineOturum.rakip : null);
                bittiUst = L.T("Dereceli maç") + " · " + M.RakipAd(false);
                // 2026-12-19: kupa farkı artık kendi kutusunda (HudDerece: akan sayaç, lig çubuğu, terfi); dipnotta tekrar edilmez.
                dereceAni = Derece.SonAni; PaylasAniKur(won, M); if (dereceAni == null) bittiAltNot = (string.IsNullOrEmpty(bittiAltNot) ? "" : bittiAltNot + " ") + Derece.Ozet(kf);
                DereceliOdulVer(won, M);   // 2026-12-14: dereceli Tüy/XP (arkadaş ve oda maçı ödülsüz kalır: iki telefonla kasılmasın)
            }
            else UgsSira.Gonder(Derece.Ben.kupa);   // 2026-11-28: oda/Game Center maçı kupayı değiştirmez ama oyuncuyu "tüm oyuncular" sıralamasına yazar
            // 2026-12-20 arkadaş karnesi (Core/RakipKarne, öneri belgesi #12): Game Center maçı rakibin kimliğiyle sezonluk ve toplam
            // yazılır; başlık bu sezonun karnesini söyler. Ödül yok (kupa istemciye güveniyor). Kimlik yoksa (eski köprü) yazılmaz.
            if (onlineYol == OnlineYol.GameCenter && !string.IsNullOrEmpty(onlineRakipId))
            {
                Ayar.ArkKarneYaz(onlineRakipId, onlineOturum != null && onlineOturum.rakip != null ? onlineOturum.rakip.ad : M.RakipAd(false), won); Ayar.KaydetSonra();
                var ak = Ayar.ArkKarne(onlineRakipId); if (ak != null) bittiUst += " · " + L.T("Bu sezon {0}–{1}", ak.sg, ak.sy);
            }
            bittiKart = Ozet.Kartlar(M); bittiBilgi = ""; bittiIpucu = null; hud.ayrinti = false; KayipSozleri(M, won, false);
            if (odul != null && odul.ek.Count > 0) bittiBilgi = L.T("Ödüller: {0}", string.Join(" · ", odul.ek.ConvertAll(q => L.Cumle(q)).ToArray()));
            // 2026-12-14 (profil değerlendirmesi C4): ana düğme maçın geldiği yola (dereceli kuyruğu "Yeni arkadaş maçı"yla Game Center'a gidiyordu).
            bittiDugme = L.T(onlineYol == OnlineYol.Dereceli ? "Bir dereceli daha" : onlineYol == OnlineYol.Oda ? "Yeni oda maçı" : "Yeni arkadaş maçı");
            if (won) hud.Konfeti();
            rekKart = true; rekYer = OdulluReklam.Yer.Online;   // 2026-12-14: online maç sonu isteğe bağlı teklif (kendiliğinden açılan video kalktı)
        }

        // ---- Rakip girişi (2026-11-06 ek tur fikri 7, oyuncu gözü YAP küçültülmüş) ----
        // Kariyerde imzalı rakip ve finallerde (patron), basamak başına yalnız İLK kez: servisten önce 1,2 sn yayın kamerası
        // rakibe yaklaşır (görüş daralır, bakış göğsüne), rakip kartı tarzın tek cümlelik lafını söyler. Dokunmak geçer.
        // Her maçta olsaydı sinir ederdi (inceleme); ikinci kez aynı basamakta yalnız eski 1,5 sn'lik kart. Hareketi azaltta kamera
        // yok, kart ve laf var. Görülen basamaklar tuytop_rakip_giris (virgüllü global basamak listesi; cihaz başına, buluta gitmez:
        // kozmetik bir "ilk kez" bayrağı). Geri sayım girişten sonra başlar (oyun ve geri sayım bu sürede durur).
        public const float GIRIS = 1.2f; const string GIRIS_ANAHTAR = "tuytop_rakip_giris";
        public float girisT; public string girisLaf;
        static readonly Dictionary<string, string> GIRIS_LAF = new Dictionary<string, string> {
            { "smasci", "Smaçlarımı karşılayabilir misin?" }, { "duvar", "Benden top geçmez." }, { "file", "File benim." },
            { "nova", "Hızıma yetiş bakalım." }, { "vex", "Nereye gideceğimi bilemezsin." }, { "aria", "Her vuruşunu okurum." } };
        static readonly Dictionary<string, string> ROVANS_LAF = new Dictionary<string, string> {
            { "smasci", "Geçen sefer şanslıydın. Smaçlarım hızlandı." }, { "duvar", "O günden beri duvarı yükselttim." }, { "file", "O günden beri file önünü çalıştım." },
            { "nova", "Drive'ım hızlandı. Bu sefer yetişemezsin." }, { "vex", "Seni izledim. Bu sefer aldanmayacağım." }, { "aria", "Maçlarını izledim. Sana göre hazırlandım." } };
        void GirisKur(MatchOptions o)
        {
            girisT = 0; girisLaf = null; girisSure = GIRIS; patronYuru = false; PatronFinal = false; var st = match.stil;
            if (o.ogr || mod != Mod.Normal || st == null || st.kariyer < 0 || !st.patron || geriKapali) return;
            string gor = PlayerPrefs.GetString(GIRIS_ANAHTAR, ""), id = st.kariyer.ToString();
            // 2026-12-20 patron giriş sahnesi (GameRootTekrar.PatronKur): tur finalinde ilk kez yürüyüş + VS kartı, ikinci kez kısa sürüm.
            bool gordu = ("," + gor + ",").Contains("," + id + ","), final = KariyerVeri.Final(st.kariyer);
            if (gordu && !final) return;
            if (!gordu) { PlayerPrefs.SetString(GIRIS_ANAHTAR, gor.Length == 0 ? id : gor + "," + id); Ayar.KaydetSonra(); }
            if (final) PatronKur(gordu);
            girisT = girisSure; GIRIS_LAF.TryGetValue(st.id, out girisLaf);
            // Rövanş (2026-11-14 hikâye): bu tarzla kariyerde daha önce karşılaştıysan rakip o güne değinir; güç merdiveni onu
            // o günden beri gerçekten güçlendirdi (Core/Hikaye.OncekiKarsilasma).
            string rv; if (Hikaye.OncekiKarsilasma(st.kariyer) >= 0 && ROVANS_LAF.TryGetValue(st.id, out rv)) girisLaf = rv;
        }
        public void GirisAtla() { girisT = 0; }
        // Kamera: yerinden kımıldamaz (file düzleminden geçmesin), bakış rakibin göğsüne döner ve görüş %45 daralır; ilk .35 sn
        // girer, son .3 sn çıkar (kesme yok, oyuna yumuşak döner).
        void GirisKamera(ref Vector3 p, ref Quaternion q, ref float tv)
        {
            if (girisT <= 0 || Ayar.reduce || match == null) return;
            float t = girisSure - girisT, e = Mathf.SmoothStep(0, 1, Mathf.Min(t / .35f, girisT / .3f, 1));
            var bak = GirisBakis();   // 2026-12-20: tur finalinde yürüyen rakibi izler (GameRootTekrar)
            q = Quaternion.Slerp(q, Quaternion.LookRotation(bak - p, Vector3.up), e); tv = Mathf.Lerp(tv, tv * (PatronYuruyor ? .5f : .55f), e);
        }

        // ---- 2026-10-26 antrenman görevi (adım 7) ----
        // Görev Temel dersin altyapısıyla oynar (ogr + dril): skor yok, antrenör besler, maç sonu ödülü yok; sonuç ekranı ve
        // ödül (yalnız yeni yıldız) DrilSonu'nda. Ayar.antrenman'a dokunmaz: Temel ders görülmediyse görev onu "geçilmiş" saymaz.
        // 2026-12-28 (öneri belgesi 5): kayıp kartından açılan antrenman aynı rakibe geri getirir. Görev bitince ana düğme "Rövanşa dön";
        // başka bir maç başlarsa ya da menüye çıkılırsa unutulur (süre ya da hak yok, kaçırılan bir şey değil).
        class Donus { public Mod mod; public Style stil; public string ad; }
        Donus donus; public bool DonusVar { get { return donus != null && mod == Mod.Dril && ekran == Ekran.Bitti; } }
        public void KayipDril(string id)
        {
            var M = match; if (M == null || Dril.Bul(id) == null) return;
            donus = M.stil != null && (mod == Mod.Normal || mod == Mod.Gunluk || mod == Mod.Usta) ? new Donus { mod = mod, stil = Ayar.kariyerModu ? null : sonHizliStil, ad = M.RakipAd(false) } : null; DrilOyna(id);
        }
        // Kayıp kartının sözleri: neden ve çare her kayıpta (online ve bot dahil), hedef yalnız ödüllü çevrimdışı maçta.
        void KayipSozleri(Match M, bool won, bool hedefli)
        {
            if (won || M.ogr != null || M.hukmen) return;
            object a; string k = Ozet.Ipucu(M, false, out a); var im = a as ImzaBilgi;   // imza ipucu (Ozet.IMZA_IPUCU): ad ve cevap ayrı çevrilir
            string y = k == null ? null : im != null ? L.T(k, L.T(im.ad), L.T(im.cevap)) : a == null ? L.T(k) : L.T(k, a is string ? L.Cumle((string)a) : a);
            KayipKart.Ayir(y, L.Tr, out bittiNeden, out bittiCare);
            if (!hedefli || odul == null || hedef.gecerli || Ayar.ilerleme == null) return;   // oyuncunun seçtiği eşya zaten kartta, ikinci hedef yazılmaz
            int g = mod == Mod.Normal && M.stil != null ? M.stil.kariyer : -1, bas = KariyerVeri.Var(g) && Ayar.ilerleme.Siradaki() == g && !Ayar.ilerleme.HepsiBitti ? KariyerVeri.BasOf(g) : -1;
            var h = KayipKart.Sec(GorevSandik.Ilerleme(Ayar.gear, Ayar.gorev), GorevSandik.KAPASITE, GorevSandik.Hazir(Ayar.gear, Ayar.gorev), Ayar.ilerleme.UstalikSay, bas);
            string oran = h.var_ + "/" + h.hedef;
            switch (h.tur)
            {
                case KayipKart.Tur.SandikHazir: bittiHedef = L.T("Açılacak görev sandığı var"); break;
                case KayipKart.Tur.Sandik: bittiHedef = L.T("Hedef: {0}", L.T("Görev sandığı") + " " + oran); break;
                case KayipKart.Tur.Ustalik: bittiHedef = L.T("Hedef: {0}", L.T(Ustalik.AD[h.cizgi]) + " · " + L.T(Ustalik.KADEME_AD[h.kademe]) + " " + oran); break;
                case KayipKart.Tur.Kupa: bittiHedef = h.Kalan == 1 ? L.T("Kupaya 1 galibiyet kaldı") : L.T("Kupaya {0} galibiyet kaldı", h.Kalan); break;
            }
        }
        public void DrilOyna(string id) { if (Dril.Bul(id) == null) return; hud.Perde(() => DrilBaslat(id)); }
        public void DrilBaslat(string id)
        {
            var d = Dril.Bul(id); if (d == null) return; var o = Secenek(true); o.dril = d; o.easy = true;   // görev vuruşu sınar, koşuyu değil
            mod = Mod.Dril; drilId = id; MacKur(seed++ * 7919 + (int)(Time.realtimeSinceStartup * 1000), o);
        }
        void DrilSonu()
        {
            OlcumUnity.MacBitti(this, true);   // dril/Sonsuz: sonuç görev kartında; ölçümde süre ve mod sayılır
            var M = match; var o = M.ogr; var d = o.dril; var p = Ayar.ilerleme;
            if (d == Sonsuz.Tanim) { SonsuzSonu(o.isabet); return; }
            if (d == Sonsuz.SerbestTanim) { SerbestCik(); return; }   // serbest antrenman kendiliğinden bitmez; yine de sonuç ekranı yok
            ekran = Ekran.Bitti; Uyanik(false); sfx.Ugultu(false, 0); sfx.CrowdSus(); bittiIlk = false;
            int y = d.Yildiz(o.isabet), eski = p.DrilYildiz(d.id), yeni = p.DrilKaydet(d.id, y), enIyi = Mathf.Max(y, eski);
            p.DrilGecmisEkle(d.id, o.isabet, Mathf.Min(o.dene, d.top));
            odul = Ayar.gear.DrilOdul(yeni); if (odul.sonra > odul.once) Yerel.Hap("flow");
            if (odul.sonra >= 30) Basarim.Ver(Basarim.EFSANE);
            if (yeni == 0) odul = null;   // ödülsüz tekrar: "+0 Tüy" satırı yazılmaz
            // 2026-10-30: görev 8 → 21 (63 yıldız); başarım App Store Connect metnindeki gibi 24 yıldızda kalır.
            if (p.AntrenmanYildiz >= Basarim.ANTRENOR_YILDIZ) Basarim.Ver(Basarim.ANTRENOR);
            yukseltHazir = false; HedefHesapla(); Ayar.Kaydet();
            bittiBaslik = L.T("Görev bitti") + " · " + L.T(d.ad);
            BittiSifirla(); bittiKazandi = y > 0; bittiBas = L.T("Görev bitti"); bittiUst = L.T("Antrenman") + " · " + L.T(d.ad);
            bittiMaske = (1 << y) - 1; bittiYeniMaske = yeni > 0 ? ((1 << y) - 1) & ~((1 << eski) - 1) : 0;
            bittiKosul = new string[Dril.YILDIZ]; for (int i = 0; i < Dril.YILDIZ; i++) bittiKosul[i] = L.T("{0}/{1} hedefte", d.esik[i], d.top);
            bittiSkor = L.T("{0}/{1} hedefte", o.isabet, d.top);
            bittiYildiz = new string('★', y) + new string('☆', 3 - y) + " · " + L.T("{0}/3 yıldız", y) + (yeni > 0 ? " · " + L.T("{0} yeni", yeni) : enIyi > y ? " · " + L.T("en iyin {0}/3", enIyi) : "");
            // Sonraki yıldızın eşiği sayıyla (ne yapacağını bilsin); üç yıldızda görev tamam, tekrar ödül vermez (açıkça yazılır).
            bittiIpucu = enIyi >= 3 ? L.T("Üç yıldız. Tekrar oynamak ödül vermez, pratik olarak kalır.") : L.T("Sonraki yıldız: 12 topta {0} isabet", d.esik[enIyi]) + " · " + L.T(d.ogretir);
            bittiKart = new List<Ozet.Kart>(); bittiBilgi = ""; hud.ayrinti = false;
            bittiDugme = donus != null ? L.T("Rövanşa dön · {0}", donus.ad) : L.T(enIyi >= 3 ? "Yeniden oyna" : "Tekrar dene");
            sfx.MacSonu(yeni > 0); if (yeni > 0) hud.Konfeti();
        }
        public void DrilBitir() { if (match != null) match.DrilBitir(); }

        // 2026-11-06 Sonsuz ralli sonucu (Core/Sonsuz): Tüy/XP yok, yıldız yok. Büyük sayı skor, altında rekor; rekor kırıldıysa
        // ve 10/20/30 eşiği ilk kez geçildiyse tek satır. Kayıt tuytop_sonsuz (int, buluta gider). Düğme "Bir daha".
        public static int SonsuzRekor { get { return PlayerPrefs.GetInt(Sonsuz.Anahtar, 0); } }
        public static int SonsuzRekorZ(int z) { return PlayerPrefs.GetInt(Sonsuz.AnahtarZY(z, Sonsuz.yarim), 0); }
        public static void SonsuzZorlukYukle() { Sonsuz.zorluk = Mathf.Clamp(PlayerPrefs.GetInt(Sonsuz.ZORLUK_ANAHTAR, 0), 0, 3); Sonsuz.yarim = PlayerPrefs.GetInt(Sonsuz.YARIM_ANAHTAR, 0) == 1; AntIz.Oku(PlayerPrefs.GetInt(AntIz.ANAHTAR, AntIz.VARSAYILAN)); antSinir = PlayerPrefs.GetInt(ANT_SINIR_ANAHTAR, 1) == 1; }
        // 2026-11-28 (yasin: "endlesta sadece halfcourt antrenman modu da olmalı"): yarım saha seçimi kalıcı, rekoru ayrı (Sonsuz.AnahtarZY).
        // 2026-11-30 (yasin: "antrenman kısmında istenirse topu takip eden çizgi kaldırılabilsin; halfcourtta sınır belirten çizgiler
        // kaldırılabilir olmalı"): iki görünüm tercihi, yalnız Antrenman'da geçerli (maçta iz ve çizgiler hep açık). Varsayılan
        // açık; kural değişmez (yarım sahada dışarı yine dışarı), yalnız top izi ve hedef bandı çizilmez. Cihaz tercihi.
        public const string ANT_SINIR_ANAHTAR = "tuytop_ant_sinir";
        public static bool antSinir = true;   // top izi: Core/AntIz
        public static void AntIzSec(bool a) { AntIz.acik = a; PlayerPrefs.SetInt(AntIz.ANAHTAR, AntIz.Kayit); Ayar.KaydetSonra(); }
        public static void AntSinirSec(bool a) { antSinir = a; PlayerPrefs.SetInt(ANT_SINIR_ANAHTAR, a ? 1 : 0); }
        public static void SonsuzYarimSec(bool y) { Sonsuz.yarim = y; PlayerPrefs.SetInt(Sonsuz.YARIM_ANAHTAR, y ? 1 : 0); }
        public static void SonsuzZorlukSec(int z) { Sonsuz.zorluk = Mathf.Clamp(z, 0, 3); PlayerPrefs.SetInt(Sonsuz.ZORLUK_ANAHTAR, Sonsuz.zorluk); }
        public void SonsuzOyna() { DrilOyna(Sonsuz.ID); }
        // 2026-11-29 Serbest antrenman (yasin: "Sayı sayılmaz sadece vuruşlara odaklanılır"; Core/Sonsuz.SerbestTanim): zorluk ve
        // yarım saha Sonsuz'un seçimi. Çıkış sessiz: sonuç ekranı, kutlama, kayıt yok; doğrudan Antrenman sayfası ("Antrenman
        // görevleri" düğmesinin yolu: AnaMenu + AntrenmanAc). Duraklat › Ana menü de çıkar (ogr maçı beklemez).
        public void SerbestOyna() { DrilOyna(Sonsuz.SERBEST_ID); }
        void SerbestCik() { AnaMenu(); if (ui != null) ui.AntrenmanAc(); }
        void SonsuzSonu(int skor)
        {
            ekran = Ekran.Bitti; Uyanik(false); sfx.Ugultu(false, 0); sfx.CrowdSus(); bittiIlk = false; odul = null;
            int eski = SonsuzRekor; bool rekor = skor > eski, esik = false;
            if (rekor) { PlayerPrefs.SetInt(Sonsuz.Anahtar, skor); kaydetBekle = true; kayitErteleT = Time.unscaledTime + KAYIT_ERTELE; Yerel.Hap("flow"); }   // Save sayı/rekor karesinde değil, ertelenen kayıtta (İnceleme 2026-11-16 12:05 #5)
            int yeniEsik = Sonsuz.YeniEsik(skor, eski); esik = yeniEsik > 0;
            yukseltHazir = false; HedefHesapla();
            BittiSifirla(); bittiKazandi = rekor; bittiBas = L.T(rekor && eski > 0 ? "Yeni rekor" : "Sonsuz ralli"); bittiUst = L.T("Antrenman") + " · " + L.T("Sonsuz ralli") + " · " + L.T(Ayar.ZORLUK_AD[Sonsuz.zorluk]) + (Sonsuz.yarim ? " · " + L.T("Yarım saha") : "");
            bittiBaslik = L.T("Sonsuz ralli") + " · " + L.T("{0} vuruş", skor);
            bittiSkor = L.T("{0} vuruş", skor); bittiYildiz = null;
            bittiIpucu = (esik ? L.T("İlk kez {0} vuruş.", yeniEsik) + " " : "") + (rekor ? (eski > 0 ? L.T("Eski rekorun {0}.", eski) : L.T("İlk rekorun.")) : L.T("Rekorun {0}. Her 5 vuruşta top hızlanır.", eski));
            bittiKart = new List<Ozet.Kart>(); bittiBilgi = ""; hud.ayrinti = false;
            bittiDugme = L.T("Bir daha");
            sfx.MacSonu(rekor); if (rekor && eski > 0) hud.Konfeti();
        }

        // ---- 2026-10-26 Günün maçı (adım 8) ----
        // Tarih başlangıç anında alınır: gece yarısını geçen maç başladığı günün maçıdır (ödül o güne yazılır).
        public void GunlukOyna() { hud.Perde(GunlukBaslat); }
        public void GunlukBaslat() { GunlukKur(Gunluk.Siradaki(System.DateTime.Now, Ayar.ilerleme)); }   // bugünkü, o alındıysa bekleyen
        void GunlukKur(GunlukMac g)
        {
            var o = Secenek(false);
            o.stil = Gunluk.Rakip(g); o.saha = g.saha; o.target = g.uzunluk; o.degistirici = g.deg.id;
            // 2026-11-08 inceleme: "Usta günü" Kolay/Orta oyuncusunu yardımsız Usta'ya atıyordu (Match.DegistiriciKur yalnız easy=false;
            // kosuYardim kendi kademesinden false gelir). Usta yolunu açmamış oyuncu o gün Zor oynar: koşu sende, geç kalırsan yardım.
            // Rakip, tohum, saha ve ödül herkes için aynı kalır; değişen yalnız oyuncunun yardım düzeyi.
            // 2026-11-14: Usta günü yalnız rakibi Usta gücüne alır (Match.DegistiriciKur sert); koşu oyuncunun hareket ayarında.
            mod = Mod.Gunluk; gunluk = g; MacKur(g.tohum, o);   // tohum tarihten: herkes aynı maçı (aynı rastgele akış) oynar
        }


        // ---- 2026-10-26 Usta yolu (adım 9) ----
        public void UstaOyna() { if (!UstaYolu.Acik(Ayar.ilerleme)) return; hud.Perde(UstaBaslat); }
        bool ustaTam;   // bu Usta yolu maçı Usta zorlukta mı (başarım koşulu)
        public void UstaBaslat()
        {
            int n = Ayar.ilerleme.Usta; var b = UstaYolu.Basamak(n); var o = Secenek(false);
            o.stil = UstaYolu.Rakip(n); o.saha = b.saha; o.target = b.uzunluk; // 2026-11-10 Şampiyon yolu: önce zorluk seçimine bakmadan Usta'ya zorlanıyordu; Kolay/Orta'da 24 maçı bitiren oyuncunun ana düğmesi
            // elle koşulan, çok zor bir merdivene bağlanıyordu. Artık seçili zorlukta (Secenek); Usta seçiliyse eskisiyle birebir.
            // Ödül çarpanı (Zor/Usta ×1,25) zaten zorluktan gelir (Gear.Odul easy). bs_usta_6 yalnız Usta'da verilir.
            // 2026-11-14: Usta artık yalnız rakip gücü; koşu oyuncunun hareket ayarından (eskiden Usta'da koşu zorla elleydi).
            ustaTam = Ayar.UstaZor;
            mod = Mod.Usta; MacKur(seed++ * 7919 + (int)(Time.realtimeSinceStartup * 1000), o);
        }
        public void OgrGec()
        {
            if (match.ogr == null) return;
            if (mod != Mod.Dril) { Olcum.Huni("ders_atlandi"); OlcumUnity.MacBirakildi(this); }
            if (match.ogr.dril == Sonsuz.SerbestTanim) { SerbestCik(); return; }   // serbest antrenman: Bitir = sessiz çıkış (sonuç yok)
            if (DersMi) { DersBit(false); return; }   // 2026-12-26: menüden açılan ders bırakılınca maça değil, Nasıl oynanır'a döner
            if (match.ogr.dril != null) { match.DrilBitir(); return; }   // görevde "geç" = görevi bitir (o ana kadarki isabetle)
            Ayar.antrenman = true; Ayar.Kaydet(); bool kisa = match.ogr.kisa;
            if (kisa) StartMatch(false, false, true); else StartMatch(false, false, false);
        }
        // Duraklatılmış maçtan ana menüye çıkınca maç bekler (HTML anaMenu: M korunur, menüde "Maça devam et").
        // 2026-11-14 inceleme (fikir 12:05 #1): kariyer maçının sonundaki "Ana menü" Kariyer sekmesini açar; basamak ilerleme anı
        // (KariyerEkran.BasamakAniHazirla) oyuncunun gözü önünde oynar. Önce her dönüş Oyna'ya düşüyordu, an ancak oyuncu Kariyer'e
        // kendisi dokununca görünüyordu. Yalnız maç sonundaki iki "Ana menü" bağlantısı çağırır: Atölye/hedef/antrenman yolları
        // AnaMenu'den sonra başka sekme açtığından Kariyer kurulup anı boşa tüketmesin diye onlar eski AnaMenu'de kalır.
        // Hızlı maç, Günün maçı, Usta yolu, antrenman görevi ve öğretici maç Oyna'ya döner (bugünkü gibi).
        public void AnaMenuSonuc()
        {
            bool kariyer = ekran == Ekran.Bitti && mod == Mod.Normal && Ayar.kariyerModu && match != null && match.ogr == null;
            donSekme = kariyer ? Sekme.Kariyer : Sekme.Oyna; AnaMenu();
        }
        Sekme donSekme = Sekme.Oyna;   // AnaMenu bir kez okur, Oyna'ya geri koyar (sekme dokunuşu değil: tık/geçiş yok)
        public void AnaMenu() { if (ekran == Ekran.Oyun) OlcumUnity.MacBirakildi(this);   // maç ortasında menüye dönüş (ölçüm)
            if (ekran == Ekran.Bitti && Ayar.DenemeMacBitti()) GorunumDegisti();   // 2026-12-14 kostüm denemesi bitti: menüde eski seçim
            if (mod == Mod.Online && ekran != Ekran.Menu) { Online.Kapat(); onlineOturum = null; }   // maçtan/sonuçtan çıkış bağlantıyı kapatır; menüdeyken kurulan yeni oturuma dokunmaz
 donus = null; bekleyen = mod != Mod.Online && ekran == Ekran.Oyun && paused && match != null && match.ogr == null; ekran = Ekran.Menu; paused = false; KadrajSifirla(); Uyanik(false); var ds = donSekme; donSekme = Sekme.Oyna; if (ui != null) ui.MenuyeDon(ds); sfx.SuAlti(false); sfx.Ugultu(false, 0); sfx.CrowdSus(); AudioListener.pause = false; }
        public void MacaDon() { if (!bekleyen) { if (yarim != null) hud.Perde(YarimDevam); return; } bekleyen = false; ekran = Ekran.Oyun; paused = true; Devam(); }
        // 2027-01-01: oyuncu yarım maçı bırakır (Oyna'daki kart, onaydan sonra). Yeni maç başlamaz; menü bekleyen maç yokkenki hâline döner.
        // Maçta giyilen kostüm denemesi de maçla biter (AnaMenu'deki kural).
        public void YarimBirak()
        {
            if (ekran != Ekran.Menu || !BekleyenVar) return; bool bellekte = bekleyen; bekleyen = false; yarim = null;
            if (PlayerPrefs.HasKey(YarimMac.ANAHTAR)) PlayerPrefs.DeleteKey(YarimMac.ANAHTAR); Ayar.KaydetSonra();
            if (bellekte && Ayar.DenemeMacBitti()) GorunumDegisti();
        }
        // Yarım maçı diske yaz ya da sil (arka plana geçiş ve çıkış; Core/YarimMac notu). Oynanan ya da menüde bekleyen maç
        // saklanır; Günün maçı, Usta yolu, kariyer ve kayıtlı rakipli hızlı maç. Online, antrenman, dril, Zor daveti maçı ve
        // üretilen rakip saklanmaz. Henüz sürdürülmemiş disk kaydı (yarim) menüdeyken silinmez.
        void YarimYaz()
        {
            var M = match; YarimMac y = null;
            if (!EkranTuru.Acik && M != null && (ekran == Ekran.Oyun || bekleyen) && M.YarimSaklanir && M.stil != null && !ustaDeneMac && (mod == Mod.Normal || mod == Mod.Gunluk || mod == Mod.Usta))
            {
                y = new YarimMac { tohum = macTohum, target = M.target, zaman = System.DateTime.UtcNow.Ticks };
                if (mod == Mod.Gunluk && gunluk != null) { y.mod = "gunluk"; y.tarih = gunluk.tarih; }
                else if (mod == Mod.Usta) { y.mod = "usta"; y.g = Ayar.ilerleme.Usta; }
                else if (mod == Mod.Normal && Ayar.kariyerModu && M.stil.kariyer >= 0) { y.mod = "kariyer"; y.g = M.stil.kariyer; }
                else if (mod == Mod.Normal && !Ayar.kariyerModu && M.stil.id != null && KariyerVeri.Stil.ContainsKey(M.stil.id)) { y.mod = "hizli"; y.stil = M.stil.id; }
                if (y.mod != null) y.durum = M.DurumYaz(); else y = null;
            }
            if (y != null) PlayerPrefs.SetString(YarimMac.ANAHTAR, y.Yaz());
            else if (yarim == null && PlayerPrefs.HasKey(YarimMac.ANAHTAR)) PlayerPrefs.DeleteKey(YarimMac.ANAHTAR);
        }
        // Soğuk açılıştan sonra "Maça devam et" (perde kapalıyken): maç kendi yolundan kurulur (kariyer basamağı, hızlı maç rakibi,
        // Günün maçı, Usta basamağı), MacKur kayıtlı tohumu ve puan durumunu uygular. Basamak kapandıysa ya da veri değiştiyse menüye döner.
        void YarimDevam()
        {
            var y = yarim; yarim = null; if (y == null) return; yarimUygula = y; System.DateTime yg;
            if (y.mod == "kariyer" && y.g >= 0 && Ayar.ilerleme.Acik(y.g)) { Ayar.kariyerModu = true; Ayar.kariyerSecim = y.g; StartMatch(false, false, false); }
            else if (y.mod == "hizli" && KariyerVeri.Stil.ContainsKey(y.stil)) { Ayar.kariyerModu = false; rovansSiradaki = null; tekrarId = y.stil; StartMatch(false, false, false); }
            else if (y.mod == "gunluk" && Gunluk.Oku(y.tarih, out yg)) GunlukKur(Gunluk.Bugun(yg));   // kaydedildiği günün maçı (Oku süresini denetledi)
            else if (y.mod == "usta" && UstaYolu.Acik(Ayar.ilerleme) && Ayar.ilerleme.Usta == y.g) UstaBaslat();
            else { yarimUygula = null; if (PlayerPrefs.HasKey(YarimMac.ANAHTAR)) PlayerPrefs.DeleteKey(YarimMac.ANAHTAR); AnaMenu(); }
        }
        // Duraklatınca tüm ses susar (HTML AC.suspend), devamda kaldığı yerden sürer.
        public void Duraklat() { if (mod == Mod.Online && ekran == Ekran.Oyun) return;   // online maç durmaz (OnlineTik notu)
            if (ekran == Ekran.Oyun && !paused) { Cokme.Olay("maç duraklatıldı"); paused = true; erkenT = 0; Uyanik(false); input.Reset(); sfx.Ugultu(false, 0); AudioListener.pause = true; } }
        // 2026-11-14 inceleme (fikir 07:05 #2, #5): geri sayım yalnız top gerçekten havadayken; sayı arasında top yere düşmüş ama
        // match.s servis kurulana dek duruyor (s.dead), dönen oyuncu boşuna 1,2 sn bekliyordu (29 Eki kararı "yalnız top havadayken").
        // Ses tek karede tam açılmasın: dinleyici 0,25 sn'de 0 → hedef (Update), kulaklıkta ani giriş yok.
        public void Devam() { paused = false; AudioListener.pause = false; input.Reset(); if (ekran == Ekran.Oyun) { sesAcT = 0; if (Ayar.ses) AudioListener.volume = 0; Uyanik(true); if (match != null && match.s != null && !match.s.dead && match.ogr == null && !geriKapali) geriT = GERI; } }
        float sesAcT = -1;
        // D5 (2026-10-31): arka planda iOS uygulamayı uyarısız kapatabilir; bekleyen kayıt ve PlayerPrefs diske yazılır.
        void OnApplicationQuit() { YarimYaz(); Bildirim.Planla(System.DateTime.Now); if (Ayar.KayitKirli) Ayar.Kaydet(); PlayerPrefs.Save(); Cokme.Cikis(); }
        void OnApplicationPause(bool p) { Cokme.Durum(p); OnlineArkaPlan(p); if (!p) { Bildirim.Iptal(); Bildirim.DurumSor(); } if (p) { Duraklat(); BekleyenKayit(); YarimYaz(); Bildirim.Planla(System.DateTime.Now); if (Ayar.KayitKirli) Ayar.Kaydet(); PlayerPrefs.Save(); Bulut.Yaz(); Portre.Bosalt(); } }   // arka plana geçince kendiliğinden duraklar; top bir anda üstüne düşmez
        // Online maçta arka plan (2026-12-14, Core/Uzak servis saati notu): Unity arka planda kare çalıştırmaz, oturumun sessizlik
        // sayacı da ilerlemez; uzun süre dışarıda kalıp dönen oyuncu rakibin kopuşundan galibiyet alabiliyordu. Dönüşte gerçek süre
        // ölçülür: SESSIZ_KOPMA - 1 sn ve üstü (rakip bu arada bizi kopmuş saydı) = maçtan çekilme, yenilgi. Kısa çıkış (bildirim,
        // arama afişi) maçı bozmaz.
        void OnlineArkaPlan(bool p)
        {
            bool macta = mod == Mod.Online && ekran == Ekran.Oyun && match != null && match.uzak != null && !match.over;
            if (p) { arkaPlanT = macta ? Time.realtimeSinceStartup : -1; return; }
            if (arkaPlanT < 0) return; float d = Time.realtimeSinceStartup - arkaPlanT; arkaPlanT = -1;
            if (macta && d >= Oturum.SESSIZ_KOPMA - 1f) { Cokme.Olay("online maç: arka planda " + Mathf.RoundToInt(d) + " sn, çekildi"); match.Ayril(); }
        }
        // 2026-12-02 inceleme (fikir 22:11 #2): Dolap küçük resim önbelleği (~8 MB RT) yalnız düşük bellek uyarısında bırakılıyordu; iOS arka
        // plandaki uygulamayı ayak izine göre kapatır (jetsam). Arka plana geçişte en yeni KALAN kart dışı bırakılır; dönüşte Dolap mevcut
        // kuyrukla (kare başına bir kart) tembel çizer. UnloadUnusedAssets/GC.Collect bilerek yok: arka plana geçiş süresi uzamasın.
        // Odak kaybı da duraklatır (2026-10-27, oyun incelemesi): Denetim Merkezi/Bildirim Merkezi açılması, gelen arama afişi,
        // Siri ve sistem uyarısı uygulamayı arka plana atmadan yalnız etkinliği alır (iOS willResignActive); oyun sürerken top
        // oyuncunun göremediği anda yere düşüyordu. Duraklat menüde ve maç sonunda hiçbir şey yapmaz. Yalnız telefonda: masaüstü
        // ve CI ekran turunda (Xvfb, pencere odaksız açılabilir) maç durmasın.
        bool akisOnce; Match akisMac; float akisSonT; const float AKIS_SON = .3f;
        // Sonsuz ralli anları (2026-11-06 Ar-Ge 22:03 #2): kutlama yalnız oyun bitince geliyordu (kaybın içinde); rekoru geçtiğin
        // vuruşta bir kez yazı + ses + titreşim, kademe atlayınca ses + tık (yazısı Core'un "Hızlanıyor"u). Core'a dokunmadan
        // önceki isabeti tutup farkı yakalar (akış sönüşüyle aynı kalıp). Aynı vuruşta ikisi olursa rekor kazanır.
        Training snOgr; int snN, snRekor; bool snGecti;
        void SonsuzAnlari()
        {
            var o = match != null ? match.ogr : null;
            if (o == null || ekran != Ekran.Oyun || match.Dril != Sonsuz.Tanim) { snOgr = null; return; }
            int n = o.isabet;
            if (o != snOgr || n < snN) { snOgr = o; snN = n; snRekor = SonsuzRekor; snGecti = false; return; }
            if (n <= snN) return;
            if (!snGecti && snRekor > 0 && n > snRekor) { snGecti = true; sfx.Rekor(); Yerel.Hap("flow"); hud.Say(L.T("Yeni rekor!"), Kit.W(Court.MID, Court.NET, 2.4f), Kit.Hex("#d8ff5a"), 1.15f, true, 2); }
            else if (Sonsuz.Kademe(n) > Sonsuz.Kademe(snN)) { sfx.Hizlandi(); Yerel.Hap("tick"); }
            snN = n;
        }

        // Kenar hareketi erteleme (2026-11-06 Ar-Ge 20:07 #1): vuruş alttan yukarı kaydırma ve ev çubuğu tam orada; güçlü bir
        // smaç uygulamayı arka plana atıyor ya da Denetim Merkezi'ni açıp (OnApplicationFocus) ralliyi duraklatıyordu. Yalnız
        // ralli sürerken ertelenir (ilk kaydırma çubuğu gösterir, ikincisi çalışır: sistem hareketi kapanmaz); menüde, duraklatta
        // ve maç sonunda sistem davranışı birebir. Atama her karede değil, durum değişince bir kez.
        bool kenarErtele;
        void KenarHareketi()
        {
            bool on = ekran == Ekran.Oyun && !paused; if (on == kenarErtele) return; kenarErtele = on;
#if UNITY_IOS && !UNITY_EDITOR
            UnityEngine.iOS.Device.deferSystemGesturesMode = on ? UnityEngine.iOS.SystemGestureDeferMode.All : UnityEngine.iOS.SystemGestureDeferMode.None;
            UnityEngine.iOS.Device.hideHomeButton = on;
#endif
        }

        void OnApplicationFocus(bool f) { if (Application.isMobilePlatform) Cokme.Odak(f); if (f) { Ayar.SistemOku(); if (ui != null) ui.ArkadasDonus(); } else if (Application.isMobilePlatform) Duraklat(); }   // dönüşte sistem "Hareketi Azalt" ve yazı boyutu değişmiş olabilir

        void EndMatch(bool won)
        {
            OlcumUnity.MacBitti(this, won);
            if (mod == Mod.Online) { if (match != null && match.uzak != null) Cokme.Olay("online maç bitti · tek yön gecikme " + Mathf.RoundToInt(match.uzak.gecikme * 1000) + " ms"); EndMatchOnline(won); return; }
            if (mod == Mod.Bot) { EndMatchBot(won); return; }
            ekran = Ekran.Bitti; Uyanik(false); var M = match; bittiIlk = M.ilk; sfx.MacSonu(won); sfx.Ugultu(false, 0);
            if (won) Ayar.wins++;
            // 2026-11-20: üretilmiş rakip (Core/Rakipler) altı adlı rakibin karnesine yazılmaz.
            // 2026-12-20 (öneri belgesi #2): baş rakip maçtan ÖNCE okunur ("Baş rakibini yendin"); son skor maç başı kartı için.
            string karneA = mod != Mod.Dril && M.ogr == null && M.stil != null ? Ayar.KarneAnahtar(M.stil) : null, basOnce = karneA != null ? Ayar.BasRakip() : null;
            int kEsBen = 0, kEsRk = 0; bool ilerledi = karneA != null && !won && Ayar.KarneSon(karneA, out kEsBen, out kEsRk) && KayipKart.Ilerledi(kEsBen, kEsRk, M.sc[0], M.sc[1]);   // yazılmadan önce okunur
            if (karneA != null) { Ayar.KarneYaz(karneA, won); Ayar.KarneSonYaz(karneA, M.sc[0], M.sc[1]); Ayar.SonMacYaz(won, M.sc[0], M.sc[1], Ayar.zorluk); }   // rakip karnesi (Ayar.Karne): antrenman ve Sonsuz sayılmaz
            if (!M.easy && M.ogr == null) Ayar.kosIpucu = true;   // Hud.KosIpucu: koşu sende ilk maç ipucu bir kez
            // Beceri unvanı (2026-11-07 inceleme): maçtan önceki kazanılmış beceri unvanları; maç sonu kartı yeni açılanı tek satırla söyler.
            var beceri0 = Ayar.ilerleme != null ? Karakter.BeceriKazanilan(Ayar.ilerleme) : null;
            if (M.ogr == null && Ayar.ilerleme != null) Ayar.ilerleme.MacSay(M.smashes, M.smacKarsila, M.deceives, won);
            // Vuruş ustalığı (2026-12-20, Core/Ustalik): maçın temasları ve tam ortaları; yeni kademe maç sonu alt notuna tek cümle.
            int[] ust0 = null;
            if (M.ogr == null && Ayar.ilerleme != null) { ust0 = new int[Ustalik.N]; for (int i = 0; i < Ustalik.N; i++) ust0[i] = Ayar.ilerleme.UstalikSay(i); Ayar.ilerleme.UstalikIsle(M.ustTam, M.ustKul); }
            HizPasifIsle(M);
            if (M.ogr == null && M.stil != null) PlayerView.RakipTurIlerle(M.stil.id);   // 2026-11-15: bu rakip bir sonraki maçta başka tipte gelir   // Profil istatistiği (2026-10-26; cihazda)
            // Yardım kademesi (Core/Ilerleme.Yardim): Usta yolu dışındaki her maç. Kayıpta sonuç ekranı söyler (gizli kolaylık değil).
            // 2026-11-10 inceleme: yardım yalnız Kolay/Orta seçen oyuncuya uygulanır (Secenek: Ayar.zorluk ≤ 1; 2026-11-14 koşudan ayrıldı). Zor/Usta'yı bilerek seçen
            // oyuncunun rakibi gizlice yavaşlamasın; kademe sayılmaya devam eder (kayıp sayacı) ve 3+ kayıpta sonuç kartı kademe
            // indirmeyi açıkça önerir. Kolay/Orta'ya inen oyuncu biriken yardımla başlar: 29 Eki kararının (çocuklar) amacı bu.
            int yardim0 = Ayar.ilerleme != null ? Ayar.ilerleme.Yardim : 0;
            if (M.ogr == null && Ayar.ilerleme != null && M.stil.usta < 0) Ayar.ilerleme.YardimIsle(won);
            // Yumuşak iniş (2026-12-28, Ilerleme.InisBasla): ilk maçtan sonra başlar, üç galibiyette biter; kart söyler.
            bool inisBitti = false; if (M.ogr == null && Ayar.ilerleme != null && M.stil.usta < 0) { if (M.ilk) Ayar.ilerleme.InisBasla(); else inisBitti = Ayar.ilerleme.InisBitti(); }
            bool iniste = Ayar.ilerleme != null && Ayar.ilerleme.Iniste && Ayar.zorluk <= 1 && M.ogr == null && M.stil.usta < 0;
            bool yumusadi = Ayar.ilerleme != null && Ayar.ilerleme.Yardim > yardim0;
            string kNot = "", dunyaEk = ""; bool kariyerIlk = false; int yeniYildiz = 0; bittiYildiz = null; int ekTuy = 0, ekXp = 0; string ekAd = null; bittiSkor = null;
            BittiSifirla(); bittiKazandi = won;
            // Kolay'dan Usta'ya davet (stüdyo incelemesi 2026-11-05, oyun tasarımı 6): Kolay'da rahat kazanan oyuncuya (3+ galibiyet,
            // bu maçta 5+ tam orta) tek maçlık "Zor'u dene" (2026-11-05 dört kademe: önce Usta'ydı; Zor koşu yardımlı, adım daha küçük). Ayar değişmez, maç Usta ödülüyle (×1,25) oynanır; en çok 2 kez gösterilir.
            ustaDavet = won && Ayar.zorluk <= 1 && M.ogr == null && M.stil.usta < 0 && mod == Mod.Normal && !ustaDeneMac && Ayar.wins >= 3 && M.perfects >= 5 && PlayerPrefs.GetInt("tuytop_usta_davet", 0) < 2;
            // Yarı yardımlı önerisi (2026-12-05, yasin "tüm yap fikirlerini yap"; fikir 5 Ara 02:09 #6, akıllı direksiyon kalıbı): kontrol
            // bir kez, oyunu tanımadan seçiliyor; ustalaşan Yardımlı oyuncu üst kademeyi hiç duymayabiliyordu. Kariyerde en az 5
            // galibiyetten sonraki ilk kariyer galibiyetinde, bir kez, tek ikincil düğme: dokununca kontrol seçimi açılır, hiçbir şey
            // kendiliğinden değişmez. Yenilgide ve Zor daveti varken yok; Pro için ikinci öneri yok.
            hareketOneri = won && !ustaDavet && Ayar.hareket == 0 && M.ogr == null && mod == Mod.Normal && Ayar.kariyerModu && KariyerVeri.Var(M.stil.kariyer)
                && Ayar.ilerleme != null && Hikaye.Galibiyet(Ayar.ilerleme) >= HAREKET_ONERI_G && PlayerPrefs.GetInt(HAREKET_ONERI, 0) == 0;
            ustaDavetSayildi = false;   // hak düğme gerçekten çizilince düşer (UstaDavetGordu): tek ikincil yuvada başka düğme öndeyse yanmasın
            if (KariyerVeri.Var(M.stil.kariyer))
            {   // yıldızlar ve açılış Core/Ilerleme'de; Tur 1 sayısı (tuytop_v2.kariyer, başarımlar) ondan türer
                int g = M.stil.kariyer; var bg = M.BasamakGorevi;
                int torenTur = KariyerVeri.TurOf(g), muhur0 = Ayar.ilerleme.Muhur(torenTur);
                var r = Ayar.ilerleme.Isle(g, won, bg != null && bg.bitti, M.sc[0], M.sc[1], M.target);
                // Tur töreni (2026-11-07 stüdyo GD1/GD5): tur finali ya da yeni tur mührü menüye dönüşte bir kez sahnelenir (UiKok.TurToren)
                int muhur1 = Ayar.ilerleme.Muhur(torenTur); if (r.turBitti || muhur1 > muhur0) UiKok.TorenBekle(torenTur, r.turBitti, muhur0, muhur1);
                kariyerIlk = r.ilkGalibiyet; kNot = won ? r.not : "";
                // 2026-11-15 (inceleme turu): yeni basamağın kazanıldığı kartta dünya sırası da söylenir, var olan "açılan" satırının
                // sonunda (yeni satır yok); kayıpta hiçbir şey. Kariyer'e dönünce aynı sayı akarak iner (KariyerEkran.DunyaSiraAkit).
                if (r.ilkGalibiyet) { int gn = Hikaye.Galibiyet(Ayar.ilerleme), ds1 = Hikaye.OyuncuSira(gn), ds0 = Hikaye.OyuncuSira(gn - 1); if (ds1 < ds0) dunyaEk = " · " + (ds1 == 1 ? L.T("Dünya 1 numarası") : L.T("Dünya {0} (−{1})", UiKok.SiraYaz(ds1), UiKok.SiraYaz(ds0 - ds1))); }
                 yeniYildiz = r.yeniYildiz; if (r.ilkGalibiyet) bittiYeniG = g;   // kayıpta "X basamağı seni bekliyor" yazılmaz: basamak adı üst satırda ve düğme altında zaten var (2026-11-12 22:05 fikir 6)
                Ayar.kariyer = Ayar.ilerleme.Tur1Gecilen(); if (Ayar.kariyer >= Match.KARIYER.Length) Ayar.sampiyon = true;
                if (kariyerIlk && KariyerVeri.TurOf(g) == 0) { Basarim.Ver("bs_kariyer_" + Ayar.kariyer); Basarim.Giris(Ayar.kariyer); }   // giriş isteği ilk basamaktan sonra
                if (r.turBitti) Yerel.Hap("flow");   // tur finali: güçlü desen (HAP'ta "success" yok, en uzun desen "flow")
                // 2026-10-26 (tasarım §5.5): Tur 2+ finali yeni başarım (Tur 1 finali bs_kariyer_6 olarak zaten var). Kimlikler
                // App Store Connect'e yasin ekler (YAPMAN_GEREKENLER); eklenmeden de yerel liste tutulur, sonra gönderilir.
                if (r.turBitti && KariyerVeri.TurOf(g) > 0) Basarim.Ver("bs_tur_" + (KariyerVeri.TurOf(g) + 1));
                Ayar.kariyerSonG = won ? -1 : g; if (!won) Ayar.kariyerSonSkor = M.sc[0] + "–" + M.sc[1];   // Kariyer kartı "Tekrar dene" (fikir 07:09 #5)
                Ayar.kariyerSecim = won ? -1 : g;   // kazanınca "Sıradaki", kaybedince aynı basamak ("Tekrar dene")
                int n = Ilerleme.Say(r.maske);
                bittiYildiz = new string('★', n) + new string('☆', 3 - n) + " · " + L.T("{0}/3 yıldız", n) + (r.yeniYildiz > 0 ? " · " + L.T("{0} yeni", r.yeniYildiz) : "");
                bittiMaske = r.maske; bittiYeniMaske = r.yeniMaske; BittiKariyer(g, won, M);
            }
            // 2026-10-26 Usta yolu: sıradaki basamağı kazanmak ilerletir (yeniden oynanan eski basamak yok; sayaç tek yönlü).
            // İlk galibiyet ödülü kariyerle aynı (+60 Tüy, +40 XP): Usta'da her galibiyet yeni basamaktır (tempo: "yeni şey").
            if (mod == Mod.Usta && M.stil.usta >= 0)
            {
                var p = Ayar.ilerleme; int n = M.stil.usta; var bg = M.BasamakGorevi; bool gorevOnce = p.UstaGorevBitti(n), siradaki = n == p.Usta;
                yeniYildiz = p.UstaIsle(n, won, bg != null && bg.bitti);   // görev yıldızı kayıpta da (+20 Tüy, kariyerle aynı)
                if (won && siradaki) { kariyerIlk = true; kNot = Ayar.YolAd + ": " + (n + 1) + ". basamak geçildi."; if (p.Usta >= 6 && ustaTam) Basarim.Ver(Basarim.USTA6); if (UstaYolu.Basamak(n).final) Yerel.Hap("flow"); }
                if (siradaki)
                {   // iki yıldız: kazan + basamak görevi (biçim ve sayı yazıyla)
                    int ys = (won ? 1 : 0) + (p.UstaGorevBitti(n) ? 1 : 0);
                    bittiYildiz = new string('★', ys) + new string('☆', 2 - ys) + " · " + L.T("{0}/2 yıldız", ys) + (yeniYildiz > 0 ? " · " + L.T("{0} yeni", yeniYildiz) : "");
                    var bg2 = M.BasamakGorevi; bittiYildizN = 2; bittiMaske = (won ? 1 : 0) | (p.UstaGorevBitti(n) ? 2 : 0); bittiYeniMaske = (won && siradaki ? 1 : 0) | (!gorevOnce && p.UstaGorevBitti(n) ? 2 : 0);
                    bittiKosul = new[] { L.T("Kazan"), GorevKosul(bg2, M) };
                    bittiUst = L.T(Ayar.YolAd) + " · " + L.T("{0}. basamak", n + 1) + " · " + L.T(UstaYolu.Basamak(n).yer);
                }
            }
            // 2026-10-26 Günün maçı: günde bir kez, kazanınca +Gunluk.OdulTuy (100) Tüy, +30 XP. Kayıp normal maç ödülünü alır, bugünün ödülü açık kalır.
            if (mod == Mod.Gunluk && gunluk != null && won && Ayar.ilerleme.GunlukKazan(gunluk.tarih))
            { ekTuy = Gunluk.OdulTuy; ekXp = Gunluk.OdulXp; ekAd = "Günün maçı"; kNot = "Günün maçı kazanıldı."; Basarim.Ver(Basarim.GUNUN_MACI); bildirimSor = Bildirim.Sorulabilir; }
            if (M.okudun > 0) { Ayar.ilerleme.ImzaOkuSay(M.okudun); if (Ayar.ilerleme.ImzaOkunan >= Basarim.IMZA_OKUR_HEDEF) Basarim.Ver(Basarim.IMZA_OKUR); }
            // Maç sonu ödülü (HTML ekoOdul): antrenmanda yok (antrenman maç sonu ekranına gelmez). Yeni yıldız +20 Tüy, okunan imza +5 XP.
            bool hazirOnce = YukseltAlinir(Ayar.gear.Seviye());   // ödülden önce: bu maç yeni bir şey açtı mı
            odul = Ayar.gear.Odul(won, kariyerIlk, M.target, !M.sert, M.gorevBitti, M.perfects, System.DateTime.Now, yeniYildiz, M.okudun, ekTuy, ekXp, ekAd, M.UzunRalliTuy);
            PlayerPrefs.SetString(Hedef.SON_ANAHTAR, Hedef.SonEkle(PlayerPrefs.GetString(Hedef.SON_ANAHTAR, ""), odul.tuy));   // "≈ N maç" (Core/Hedef.MacTahmini)
            rekKart = true;   // ödüllü reklam teklifi yalnız gerçek maç kartında (antrenman ve görev kartında yok)
            // 2026-12-14: tur/Usta finali isteğe bağlı +%100 teklifi (önceden kendiliğinden açılan video).
            rekYer = M.ogr == null && (mod == Mod.Normal && KariyerVeri.Var(M.stil.kariyer) && KariyerVeri.Final(M.stil.kariyer) || mod == Mod.Usta && M.stil.usta >= 0 && UstaYolu.Basamak(M.stil.usta).final) ? OdulluReklam.Yer.Final : OdulluReklam.Yer.Normal;
            if (odul.sonra > odul.once) Yerel.Hap("flow");   // seviye atladın
            if (odul.sonra >= 30) Basarim.Ver(Basarim.EFSANE);
            // "Ekipmanı yükselt": alınabilecek yükseltme ya da (ekipman v2) seviyesi gelmiş, Tüy'ü yeten model varsa.
            // 2026-11-01 (Ar-Ge 19:40 #1, yasin "yap dediklerini ilerlet"): yalnız bu maçın Tüy'ü/seviyesi bir yükseltmeyi ya da modeli
            // ilk kez alınabilir yaptıysa. Önce her maçta (Tüy biriktiren oyuncuda hep) çıkıyordu; oyuncu düğmeyi görmez oluyordu.
            // Atölye sekmesindeki "yükseltme ya da yeni model hazır" satırı değişmedi.
            yukseltHazir = !hazirOnce && YukseltAlinir(odul.sonra);
            HedefHesapla(); kaydetBekle = true; kayitErteleT = Time.unscaledTime + KAYIT_ERTELE;   // yazım sevinçten sonra (Update notu, 2026-11-12)
            bittiBaslik = L.T(won ? "Kazandın" : "Bu sefer rakip aldı") + (kNot != "" ? " · " + L.Cumle(kNot) : "");
            // "Galibiyet" anahtarı tr_en.json'da istatistik etiketi ("Wins"); başlıkta "Victory" olmalı (r16), sözlük HTML'in
            // birebir kopyası olduğu için orada değiştirilmez.
            int hik = won ? M.MacHikaye() : 0; bittiSampiyon = won && ZaferSampiyon; bittiBas = SonBaslik(won);   // bandın etiketiyle aynı ad (2026-12-27)
            // Yakın kayıp (2026-12-20, öneri belgesi #5): en çok 2 sayı farkla yenilgide başlık "Çok yakındı", alt notun başında fark;
            // ana düğme aşağıda Rövanş olur. Suçlayıcı söz yok; ipucu satırı (Ozet.Ipucu) tek çareyi ayrıca söyler.
            int yakin = Ozet.YakinKayip(M, won);
            // 2026-12-28 (öneri belgesi 4): aynı rakibe geçen seferden iyi oynadıysan iki skor yan yana; kötüyse hiçbir şey yazılmaz.
            if (ilerledi) bittiAltNot = L.T("Geçen sefer {0}, bu sefer {1}.", kEsBen + "–" + kEsRk, M.sc[0] + "–" + M.sc[1]);
            else if (yakin > 0 && !(yumusadi && Ayar.zorluk <= 1)) { bittiAltNot = L.T(yakin == 1 ? "Fark yalnız 1 sayı." : "Fark yalnız 2 sayı."); }
            if (kNot != "") { if (kariyerIlk) bittiAcilan = L.Cumle(kNot) + dunyaEk; else bittiAltNot = L.Cumle(kNot); }
            if (hik == 1) bittiAltNot = (bittiAltNot != null ? bittiAltNot + " " : "") + L.T("{0}–{1} gerideyken döndün.", M.geriBen, M.geriRakip);
            if (iniste && (won || M.ilk)) bittiAltNot = (bittiAltNot != null ? bittiAltNot + " " : "") + L.T("Rakip şimdilik yavaş, sen kazandıkça hızlanacak.");
            else if (inisBitti && Ayar.zorluk <= 1) bittiAltNot = (bittiAltNot != null ? bittiAltNot + " " : "") + L.T("Rakip artık kendi hızında.");
            else if (yumusadi && Ayar.zorluk <= 1) bittiAltNot = (bittiAltNot != null ? bittiAltNot + " " : "") + L.T("Sıradaki maçta rakip biraz yavaşlayacak.");
            // Zorluk ipucu (2026-11-12 22:05 fikir 2, inceleme YAP kısmen): Ayarlar'daki zorluk 2026-11-07'de çıktı, cümle artık olmayan
            // yeri gösteriyordu. Çip kariyer kartında ve Hızlı maçta; yıldızlar zorluktan bağımsız (Ilerleme.Isle zorluk almaz), bunu söylemek
            // kademe indirmeyi "ilerlemeyi kaybetmek" olmaktan çıkarır. Maç sonu düğmesi (tek dokunuşla indir) eklenmedi: kart IMGUI'de kalabalık.
            else if (!won && Ayar.zorluk >= 2 && M.stil.usta < 0 && M.ogr == null && Ayar.ilerleme != null && Ayar.ilerleme.Yardim >= 3)
                bittiAltNot = (bittiAltNot != null ? bittiAltNot + " " : "") + L.T("Zorlanıyorsan maçtan önce zorluk çipini bir kademe indir; yıldızlar aynı kalır.");
            // İmza okuma sayacı aşağıda değil yukarıda (ödül bloğu) işlendi; yeni beceri unvanı alt nota tek cümle, yeni yazı yuvası yok.
            var yeniUnvan = beceri0 != null ? Karakter.YeniBeceri(Ayar.ilerleme, beceri0) : null;
            if (yeniUnvan != null) bittiAltNot = (bittiAltNot != null ? bittiAltNot + " " : "") + L.T("Yeni unvan: {0}.", L.T(yeniUnvan.ad) + Karakter.KademeEki(yeniUnvan, Ayar.ilerleme));
            // Ustalık kademesi: en yüksek yeni kademe tek cümle (aynı maçta ikisi açılırsa "+1"); altın unvanı yukarıdaki satır söyler.
            if (ust0 != null)
            {
                var yk = Ustalik.Yeni(ust0, Ayar.ilerleme.UstalikSay);
                if (yk.Count > 0)
                {
                    var en = yk[0]; foreach (var x in yk) if (x[1] > en[1]) en = x;
                    bittiAltNot = (bittiAltNot != null ? bittiAltNot + " " : "") + L.T("Vuruş ustalığı: {0} · {1}.", L.T(Ustalik.AD[en[0]]), L.T(Ustalik.KADEME_AD[en[1] - 1]))
                        + (yk.Count > 1 ? " " + L.T("+{0} kademe daha", yk.Count - 1) : "");
                }
            }
            if (mod == Mod.Gunluk && gunluk != null) bittiUst = L.T("Günün maçı") + " · " + L.T(gunluk.deg.ad);
            else if (bittiUst == null && M.ogr == null) bittiUst = L.T("Hızlı maç") + " · " + L.T("Rakip") + " " + M.RakipAd(false);
            // Karne başlığa (2026-11-11 inceleme, fikir 23:05 #2): ilk maçta yazılmaz (1–0 bilgi değil), sonra "· aranızda 3–1".
            int kG, kY; if (bittiUst != null && mod != Mod.Dril && M.ogr == null && M.stil != null && Ayar.Karne(Ayar.KarneAnahtar(M.stil), out kG, out kY) && kG + kY >= 2)
                bittiUst += " · " + L.T("aranızda {0}–{1}", kG, kY) + (karneA != null && karneA == Ayar.BasRakip() ? " · " + L.T("Baş rakip").Replace(' ', '\u00a0') : "");   // etiket satır sonunda bölünmesin
            // Baş rakibi yenmek (2026-12-20): alt notun başına tek cümle (ödül yok; etiket karne yetişince kendiliğinden düşer).
            if (won && basOnce != null && basOnce == karneA) bittiAltNot = L.T("Baş rakibini yendin.") + (bittiAltNot != null ? " " + bittiAltNot : "");
            var bitenler = new List<string>(); foreach (var g in M.gorevler) if (g.bitti) bitenler.Add(L.Cumle(g.ad));
            // Sıfır sayaçlar yazılmaz (2026-11-07 inceleme, fikir 14:06 #5): "0 aldatma · 0 tepeden" oyuncuya "bunları yapmadın" diyor ve
            // asıl satırı (ralli, smaç) kalabalıkta kaybettiriyordu. Rakip ve görev hep; kalanlar yalnız > 0, sabit sırayla (ralli, smaç,
            // mükemmel önce). Parçalar tek tek çevrilir; yazı yuvası ve kart düzeni aynı.
            var bb = new List<string>();
            // 2026-11-11 inceleme (fikir 23:05 #3): başlık rakibi taşıyorsa (Hızlı maç) burada tekrar yazılmaz; görev yalnız en az biri
            // bittiyse ("Görev 0/3 (yok)" yukarıdaki sıfır sayaç kuralının aynısı: "bunu yapmadın" demiyoruz).
            string rakipAd = M.RakipAd(false);
            if (bittiUst == null || bittiUst.IndexOf(rakipAd, System.StringComparison.Ordinal) < 0) bb.Add(L.T("Rakip {0}", rakipAd));
            if (bitenler.Count > 0) bb.Add(L.T("Görev {0}/3: {1}", M.gorevBitti, string.Join(", ", bitenler.ToArray())));
            if (M.maxRally > 0) bb.Add(L.T("En uzun ralli {0}", M.maxRally));
            if (M.smashes > 0) bb.Add(L.T("{0} smaç", M.smashes));
            if (M.perfects > 0) bb.Add(L.T("{0} mükemmel", M.perfects));
            if (M.kills > 0) bb.Add(L.T("{0} file vuruşu", M.kills));
            if (M.deceives > 0) bb.Add(L.T("{0} aldatma", M.deceives));
            if (M.splits > 0) bb.Add(L.T("{0} split step", M.splits));
            if (M.tepeden > 0) bb.Add(L.T("{0} tepeden", M.tepeden));
            if (M.saves > 0) bb.Add(L.T("{0} uzanma", M.saves));
            if (M.outsLeft > 0) bb.Add(L.T("{0} kez dışarıyı bıraktın", M.outsLeft));
            if (M.imzaSay > 0) bb.Add(L.T("İmza {0}/{1} okudun", M.okudun, M.imzaSay));   // 2026-11-16 (fikir 07:05 #1): yalnız imza geldiyse
            if (M.tarzFark > 0) bb.Add(L.T("Tarzın {0} kez fark yarattı", M.tarzFark));   // 2026-11-07 tarz farkı (Match.tarzFark); Dengeli'de hep 0, yazılmaz
            bittiBilgi = string.Join(" · ", bb.ToArray());
            // En hızlı sayı smacı ve kişisel rekor (2026-11-07 inceleme, fikir 02:06 #3): Ayrıntılar'a tek satır; maç kartına yeni yazı yok.
            if (M.enHizliSmac > 0 && M.ogr == null)
            {
                int hz = (int)M.enHizliSmac, eski = PlayerPrefs.GetInt("tuytop_smac_rekor", 0); bool rekor = hz > eski && eski > 0;
                if (hz > eski) PlayerPrefs.SetInt("tuytop_smac_rekor", hz);   // Save ertelenen Kaydet içinde (2026-11-12)
                bittiBilgi = L.T("En hızlı smaç {0} km/s", hz) + (rekor ? " · " + L.T("Yeni rekor") : "") + "\n" + bittiBilgi;
            }
            PaylasAniKur(won, M);   // 2026-12-20 görsel sonuç kartı: tur finali, rekor, Günün maçı (GameRootTekrar)
            // 2026-11-02: ek ödüllerin tam dökümü (kartta yalnız en büyüğü) Ayrıntılar'ın başında.
            if (odul != null && odul.ek.Count > 0) bittiBilgi = L.T("Ödüller: {0}", string.Join(" · ", odul.ek.ConvertAll(q => L.Cumle(q)).ToArray())) + "\n" + bittiBilgi;
            bittiDugme = L.Cumle(Career.AgainLabel(M.stil.kariyer >= 0, won, Ayar.ilerleme.HepsiBitti ? -1 : Ayar.ilerleme.Siradaki()));
            if (mod == Mod.Usta) bittiDugme = won ? L.T(Ayar.UstaZor ? "Sıradaki Usta basamağı" : "Sıradaki basamak") : L.T("Tekrar dene");
            // 2026-12-20 (öneri belgesi #2): kariyer ve Usta yolunda yakın kayıptan sonra ana düğme "Rövanş" (aynı basamak, aynı rakip;
            // davranış "Tekrar dene" ile aynı, yalnız ad). Kariyerde alt satır zaten yer · rakip adını söyler.
            // 2026-12-28: yalnız yakın kayıpta değil her kayıpta; düğme "yeniden dene" değil aynı rakibi söyler, antrenmandan dönüş de "Rövanşa dön".
            if (!won && M.ogr == null && (mod == Mod.Normal && KariyerVeri.Var(M.stil.kariyer) || mod == Mod.Usta && M.stil.usta >= 0))
                bittiDugme = string.IsNullOrEmpty(bittiDugmeAlt) ? L.T("Rövanş · {0}", M.RakipAd(false)) : L.T("Rövanş");
            // Rövanş (2026-11-07 inceleme, fikir 14:06 #2): Hızlı maç yenilgisinde ana düğme aynı rakibi (tarz + saha) yeniden getirir,
            // yeni tohumla. Yenilginin hemen ardındaki "bu sefer yenerim" en güçlü geri dönüş anı; rakip değişince öğrenilen boşa gidiyordu.
            // Yeni düğme yok (maç sonu tek ana düğme kuralı). Galibiyette bugünkü gibi yeni rastgele rakip. Kariyer/Usta/Günün maçı değişmez.
            rovansStil = null; gunlukSonraOyna = false;
            if (mod == Mod.Normal && M.ogr == null && M.stil.kariyer < 0 && sonHizliStil != null && !won) { rovansStil = sonHizliStil; bittiDugme = L.T("Rövanş · {0}", M.RakipAd(false)); }
            else if (mod == Mod.Gunluk && won)
            {
                // 2026-11-10 inceleme (fikir 22:09 #5): Günün maçının ödülü günde bir (Gunluk.cs); kazanınca ana düğme ödülsüz aynı
                // maçı öneriyordu. Kazanınca oyuncuyu sıradaki anlamlı maça bağlar: Oyna'nın başlatacağı maç (StartMatch ile aynı
                // seçim: haritada seçili açık basamak ya da sıradaki; kariyer kapalı/bitmişse "Bir maç daha"). Kayıpta ödül açık
                // kaldığı için "yeniden oyna" kalır. Yeni düğme yok (maç sonu tek ana düğme kuralı); Günün maçı Oyna'da duruyor.
                var gIlr = Ayar.ilerleme; int gSira = gIlr.HepsiBitti ? -1 : Ayar.kariyerSecim >= 0 && gIlr.Acik(Ayar.kariyerSecim) ? Ayar.kariyerSecim : gIlr.Siradaki();
                bittiDugme = L.Cumle(Career.AgainLabel(Ayar.kariyerModu, true, gSira)); gunlukSonraOyna = true;
                bittiDugmeAlt = Ayar.kariyerModu && KariyerVeri.Var(gSira) ? L.T(KariyerVeri.Al(gSira).yer) + " · " + KariyerVeri.Rakip(gSira).isim : null;   // BittiKariyer ile aynı biçim: başlık "Sıradaki", alt satır yer · tarz
            }
            else if (mod == Mod.Gunluk) bittiDugme = L.T("Günün maçını yeniden oyna");
            // Kayıpta bir antrenman görevi önerisi (tasarım §3.6); görev zaten üç yıldızsa önerilmez.
            bittiDril = Dril.Oner(M, won, Ayar.ilerleme, Ayar.wins);
            // Özet (Ar-Ge 23 Eki #2): iki kart + ipucu; bittiBilgi artık "Ayrıntılar" ardında (Hud.Over).
            bittiKart = Ozet.Kartlar(M); bittiIpucu = null; hud.ayrinti = false; KayipSozleri(M, won, true);
            if (Ozet.PuanIste(won, kariyerIlk, Ayar.wins, Ayar.puan)) { CancelInvoke("PuanIste"); Invoke("PuanIste", 1.5f); }
            if (won) hud.Konfeti();
        }
        // Hedef eşya (2026-11-02, Core/Hedef): maç sonunda bir kez çözülür (kart her karede PlayerPrefs okumasın). Ödül yoksa satır yok.
        void HedefHesapla()
        {
            hedef = odul != null ? Ayar.HedefBilgi() : new Hedef.Bilgi(); int t1 = Hedef.Cuzdan(Ayar.gear, hedef.model);
            hedefHazir = hedef.gecerli && Hedef.YeniHazir(hedef.fiyat, t1 - odul.tuy, t1);
        }
        public bool YukseltAlinir(int seviye)
        {
            foreach (var y in Gear.YUVA) { int sv = Ayar.gear.eko.sv[y.k]; if (sv < 10 && Ayar.gear.eko.GucTuy >= Gear.YUK_FIYAT[sv - 1] && seviye >= Gear.YUK_SV[sv - 1] || Ayar.gear.AlinabilirVar(y.m)) return true; }
            return false;
        }
        // Yalnız ekran turu (EkranTuru, -bsekran) için: sonuç ekranını maçı sonuna kadar oynatmadan görmek (2026-10-26, yön A
        // sonuç ekranı). Mağaza build'inde çağıran yok; EndMatch'in kendisi değişmez, tur gerçek akışın sonucunu çeker.
        public void EkranBitir(bool won) { EndMatch(won); }
        // 2026-12-19 ekran turu (EkranTuru kip "koleksiyon"): dereceli maç sonu kartı. Online oturum CI'da kurulamaz; EndMatchOnline'ın
        // dereceli dalı sahte bir LigAni ve sabit dereceli ödülüyle (Tüy/XP cüzdana yazılmaz) aynı kartı kurar. Turun dışında çalışmaz.
        public void EkranDereceli(bool won, LigAni a, string rakip)
        {
            if (!EkranTuru.Acik || match == null) return;
            ekran = Ekran.Bitti; Uyanik(false); bittiIlk = false; sfx.MacSonu(won); sfx.Ugultu(false, 0);
            BittiSifirla(); bittiKazandi = won; ustaDavet = false; hareketOneri = false; rovansStil = null; gunlukSonraOyna = false; yukseltHazir = false; hedefHazir = false; hedef = new Hedef.Bilgi();
            bittiBas = won ? (L.Tr ? "Galibiyet" : L.T("@Galibiyet")) : L.T("Bu sefer rakip aldı"); bittiBaslik = bittiBas;
            bittiUst = L.T("Dereceli maç") + " · " + rakip; dereceAni = a;
            int sv = Ayar.gear.Seviye(); odul = new OdulSonuc { tuy = won ? 60 : 20, xp = won ? 40 : 15, once = sv, sonra = sv };
            bittiKart = Ozet.Kartlar(match); bittiBilgi = ""; bittiIpucu = null; hud.ayrinti = false; KayipSozleri(match, won, false); bittiDugme = L.T("Bir dereceli daha");
            if (won) hud.Konfeti();
        }
        // "Bir maç daha" da smaç perdesiyle (HTML start()).
        // Meydan okuma (2026-11-05): Günün maçı herkese aynı rakip ve sahayla gelir; sonuç sistem paylaş sayfasına iki satır metin.
        // 2026-12-20: yazı yerine görsel sonuç kartı (GameRootTekrar.SonucPaylas; aynı iki satır resmin yanında gider).
        public void GunlukPaylas() { SonucPaylas(); }
        bool ustaDavetSayildi;
        // ---- maç sonu ödüllü reklam (2026-11-07; kural Core/OdulluReklam, SDK Game/ReklamSdk, düğme Hud) ----
        // Kart durumu maç başına: teklif görüldü mü, izlendi mi, bu maç denendi mi. Kart kapanınca (yeni maç başlarken) ret/sus
        // sayacı işlenir; sayaç PlayerPrefs'te (tuytop_ öneki, cihaza özgü, buluta gitmez: günlük tavan cihaz başına yeter).
        // 2026-12-14 (reklam paketi 1+2+3+5): yer Normal / Online / Final; online ve finalde de reklam yalnız düğmeyle açılır.
        // rekNo: kart kimliği; online kartın ödül nesnesi yok (odul null), geri dönüş "kart değişti mi" diye buna bakar.
        bool rekKart, rekGoruldu, rekIzlendi, rekDenendi; OdulluReklam.Yer rekYer; int rekNo;
        // 2026-12-17 (yasin: "Reklamdan kazandığı tutarı ayrıca görebilmeli, reklam bitince o da tüy paralarına uçuşmalı"): izlenen
        // reklamın Tüy'ü kartta kendi satırında ("Reklam ödülü +N") durur, reklam kapanınca o satırdan tüyler Tüy kutusuna uçar ve
        // Toplam sayar (Hud.OdulCiz / Hud.RekKartCiz). rekKazancT: ödülün verildiği an (unscaledTime, reklam kapanışı).
        // rekOdulIcinde: normal ve finalde Gear.ReklamOdulu ek'i odul.tuy'a da ekler; online sabit ödül cüzdana gider (odul dışında).
        public int rekKazanc { get; private set; }
        public float rekKazancT { get; private set; }
        public bool rekOdulIcinde { get; private set; }
        public static OdulluReklam.Durum RekDurum() { return OdulluReklam.Durum.Oku(PlayerPrefs.GetString(OdulluReklam.ANAHTAR, "")); }
        public static void RekYaz(OdulluReklam.Durum d) { PlayerPrefs.SetString(OdulluReklam.ANAHTAR, d.Yaz()); PlayerPrefs.Save(); }
        public static string RekGun() { return OdulluReklam.Gun(System.DateTime.Now); }
        // Bu kartın teklifi kaç Tüy: normal +%50, final +%100, online sabit.
        int RekTuy()
        {
            if (rekYer == OdulluReklam.Yer.Online) return OdulluReklam.ONLINE_TUY;
            int t = odul != null ? odul.tuy : 0;
            return rekYer == OdulluReklam.Yer.Final ? OdulluReklam.FinalEk(t) : OdulluReklam.NormalEk(t);   // 2026-12-24: 40 altı sabit teselli
        }
        // 2026-12-04 inceleme (fikir 07:06 #1): teklif yüzde değil Tüy miktarını söyler ("+12 Tüy"); oyuncu yüzde hesaplamaz.
        // Dizge yalnız ödül değişince kurulur (IMGUI her kare çizer, karede format/ayırma yok).
        string rekEtiket; int rekEtiketTuy = -1;
        public string ReklamEtiket()
        {
            int t = RekTuy();
            if (t != rekEtiketTuy || rekEtiket == null) { rekEtiketTuy = t; rekEtiket = L.T("+{0} Tüy · reklam izle", t); }
            return rekEtiket;
        }
        public bool ReklamUygun(bool baskaIkincil)
        {
            if (!rekKart || (odul == null && rekYer != OdulluReklam.Yer.Online)) return false;
            if (EkranTuru.Acik && EkranTuru.ReklamZorla) return !rekDenendi;   // yalnız CI reklam turu (SDK yok); diğer ikinciller olsa da teklifi çizdir
            rekSonBaska = baskaIkincil;
            return OdulluReklam.Uygun(rekYer, RekDurum(), RekGun(), Ayar.wins, odul != null ? odul.tuy : 0, baskaIkincil, rekDenendi, ReklamSdk.OdulluHazir);
        }
        // Finalde teklif kartın tek ikincil yuvasını alır (diğer ikinciller Ayrıntılar'da kalır).
        public bool ReklamOncelikli { get { return rekYer == OdulluReklam.Yer.Final; } }
        bool rekSonBaska;   // ölçüm: son ReklamUygun sorusundaki "başka ikincil düğme var mı" (teklif çıkmadıysa neden için)
        public void ReklamTeklifGordu() { if (!rekGoruldu) Olcum.Reklam(Olcum.YerAdi(rekYer), Olcum.R_TEKLIF, "odul_tuy", odul != null ? odul.tuy : 0); rekGoruldu = true; }
        public void ReklamGec() { if (!rekKart) return; if (!rekDenendi) Olcum.Reklam(Olcum.YerAdi(rekYer), Olcum.R_GECILDI); rekGoruldu = true; rekDenendi = true; }   // × ile geçildi: bu maç teklif yok, kart kapanınca ret sayılır
        public void OdulluIzle()
        {
            if (!rekKart || rekDenendi || (odul == null && rekYer != OdulluReklam.Yer.Online)) return;
            rekDenendi = true; var o = odul; int no = rekNo; var yer = rekYer;
            Olcum.Reklam(Olcum.YerAdi(yer), Olcum.R_DOKUNULDU, "odul_tuy", o != null ? o.tuy : 0);
            ReklamSdk.OdulluGoster(k =>
            {
                // 2026-12-04 inceleme (fikir 07:06 #6): açılmadı/yarıda kapandıysa oyuncu nedenini görür (SDK ikisini ayırmıyor);
                // eskiden düğme sessizce kayboluyordu. Ret sayacına dokunulmaz.
                if (!k) { if (no == rekNo && ekran == Ekran.Bitti) bittiIpucu = L.T("Reklam açılmadı, ödül eklenmedi"); return; }
                if (no != rekNo) return;   // kart değişti: ödül yok, düğme bu maç bir daha çıkmaz
                // 2026-12-04 inceleme (fikir 07:06 #2, #3): ödül satırı izlemenin karşılığını söyler; disk kaydı karta dönülen karede
                // değil ertelenen kayıtta (TAKILMA YOK: Save + Bulut.Yaz perde arkasına). Sayaç SetString'le bellekte; Ayar.Kaydet
                // PlayerPrefs.Save'i de yapar, arka plana geçişte OnApplicationPause kaydı kapsar.
                int ek = yer == OdulluReklam.Yer.Online ? Ayar.gear.ReklamOduluSabit(OdulluReklam.ONLINE_TUY)
                    : yer == OdulluReklam.Yer.Final ? Ayar.gear.ReklamOduluFinal(o) : Ayar.gear.ReklamOdulu(o);
                var d = RekDurum(); OdulluReklam.Izlendi(d, RekGun(), yer);
                PlayerPrefs.SetString(OdulluReklam.ANAHTAR, d.Yaz());
                // 2026-12-17: ödül ipucu satırı yerine kartta ayrı "Reklam ödülü" satırı ve tüylerin uçuşu (titreşim tüyler konunca, Hud).
                if (ek > 0) { rekKazanc = ek; rekKazancT = Time.unscaledTime; rekOdulIcinde = yer != OdulluReklam.Yer.Online; }
                rekIzlendi = true; ReklamKaydiErtele();
            }, Olcum.YerAdi(yer));
        }
        public void ReklamKaydiErtele() { kaydetBekle = true; bulutBekle = true; kayitErteleT = Time.unscaledTime + KAYIT_ERTELE; }

        void ReklamKartKapat()
        {
            // Finalde geçilen teklif ret sayılmaz (finalde bir kez çıkar, normal maç teklifini susturmasın).
            if (rekKart && !rekGoruldu && mod != Mod.Dril && (odul != null || rekYer == OdulluReklam.Yer.Online))   // ölçüm: teklifin çıkmadığı kart ve nedeni
            {
                string neden = Olcum.TeklifYokNeden(rekYer, RekDurum(), RekGun(), Ayar.wins, odul != null ? odul.tuy : 0, rekSonBaska, ReklamSdk.OdulluHazir);
                if (neden != null) Olcum.Reklam(Olcum.YerAdi(rekYer), neden == "gunluk_tavan" ? Olcum.R_TAVAN : Olcum.R_TEKLIF_YOK, "neden", neden);
            }
            if (rekKart) { var d = RekDurum(); OdulluReklam.KartKapandi(d, rekGoruldu && rekYer != OdulluReklam.Yer.Final, rekIzlendi); RekYaz(d); }
            rekKart = rekGoruldu = rekIzlendi = rekDenendi = false; rekYer = OdulluReklam.Yer.Normal; rekNo++;
            rekKazanc = 0; rekKazancT = -9; rekOdulIcinde = false;
        }

        public void UstaDavetGordu() { if (ustaDavetSayildi) return; ustaDavetSayildi = true; PlayerPrefs.SetInt("tuytop_usta_davet", PlayerPrefs.GetInt("tuytop_usta_davet", 0) + 1); kaydetBekle = true; }   // maç sonu kartı karesinde Save yok (2026-11-16 12:05 #5)
        public const string HAREKET_ONERI = "tuytop_hareket_oneri"; public const int HAREKET_ONERI_G = 5;
        // Öneri görünür görünmez hakkı biter (Zor davetinden farklı olarak tek sefer): dokunmasa da bir daha sorulmaz.
        public void HareketOneriGordu() { if (PlayerPrefs.GetInt(HAREKET_ONERI, 0) == 1) return; PlayerPrefs.SetInt(HAREKET_ONERI, 1); kaydetBekle = true; }
        public void UstaDene() { ustaDeneSonraki = true; ustaDavet = false; TekrarOyna(); }
        Style rovansStil, rovansSiradaki, sonHizliStil; string tekrarId;   // rovansStil: maç sonu ekranında sunulan; rovansSiradaki: yalnız ana düğmeyle başlayan maça geçer
        public void TekrarOyna()
        {
            // Online: eski bağlantı kapanır. Game Center → eşleştirme sayfası; dereceli → yeni arama ve lig kartı; oda → Oda sekmesi
            // (kodu arkadaşa yeniden göndermek oyuncunun işi). Bot maçından sonra da dereceli arama (rakip belki şimdi var).
            if (mod == Mod.Online && onlineYol == OnlineYol.GameCenter) { AnaMenuSonuc(); OnlineAra(); return; }
            if (mod == Mod.Online || mod == Mod.Bot)
            {
                bool der = mod == Mod.Bot || onlineYol == OnlineYol.Dereceli; AnaMenuSonuc();
                if (der) Online.DereceliAra();
                if (ui != null) { ui.OnlineSekmeAc(der ? 0 : 1); ui.ArkadasAc(); }
                return;
            }
            if (DonusVar)
            {   // antrenmandan rövanşa: kaybedilen maçın aynısı (kariyerde basamak kariyerSecim'de duruyor)
                var d = donus; donus = null;
                hud.Perde(() => { if (d.mod == Mod.Gunluk) GunlukBaslat(); else if (d.mod == Mod.Usta) UstaBaslat(); else { rovansSiradaki = d.stil; tekrarId = null; StartMatch(false, false, false); } });
                return;
            }
            var m = mod;   // perde kapanınca hangi mod: maç sonundaki mod (ekrandaki düğme onu söyledi)
            if (m == Mod.Gunluk && gunlukSonraOyna) m = Mod.Normal;   // kazanılmış Günün maçı: düğme Oyna'nın maçını söyledi
            var rv = m == Mod.Normal && !ustaDeneSonraki ? rovansStil : null;
            string tk = m == Mod.Normal && !ustaDeneSonraki && rv == null && !Ayar.kariyerModu && sonHizliStil != null ? sonHizliStil.id : null;   // Usta daveti (UstaDene) de buradan geçer; rövanşı taşımaz
            hud.Perde(() => { if (DersMi && dersIds != null) DersBaslat(dersIds, dersBolum); else if (m == Mod.Dril) DrilBaslat(drilId); else if (m == Mod.Gunluk) GunlukBaslat(); else if (m == Mod.Usta) UstaBaslat(); else { rovansSiradaki = rv; tekrarId = tk; StartMatch(false, false, false); } });
        }
        // Mağaza puanı (Ar-Ge 23 Eki #1): sonuç ekranından 1,5 sn sonra, oyuncu hâlâ oradaysa; yalnız sistem penceresi.
        // İstenmediyse sayılmaz. Apple ayrıca yılda 3 ile sınırlar; TestFlight'ta pencere hiç çıkmaz. Android hattı yok.
        void PuanIste()
        {
            if (ekran != Ekran.Bitti || Ayar.puan >= Ozet.PUAN_AZAMI) return;
#if UNITY_IOS && !UNITY_EDITOR
            UnityEngine.iOS.Device.RequestStoreReview(); Ayar.puan++; Ayar.Kaydet();
#endif
        }

        // Dikey ekranda kortun tamamı, iki oyuncu ve rakibin arkasındaki pano görünsün: konum, eğim ve görüş açısı ekrana göre (FitCamera).
        // Kamera açısı (Ayarlar › Kamera, 2026-10-26 yasin "belki kamera açısı seçtirilebilir"): Yayın = TV yayın kamerası
        // (yüksek, arkadan; varsayılan, eski tek açı), Alçak = oyuncunun omzunun gerisinden (rakip ve file büyük, derinlik
        // hissi güçlü), Üstten = kuşbakışına yakın (top yeri ve çizgiler en net). Görüş açısı her açıda aynı kuralla ekrana
        // sığdırılır; dokunma/kaydırma ışın atışıyla çözüldüğü için girdi açıdan bağımsız çalışır.
        public static readonly string[] KAMERA_SIRA = { "yayin", "alcak", "ust" };
        public static readonly string[] KAMERA_AD = { "Yayın", "Alçak", "Üstten" };
        public void KameraDegisti() { lastW = 0; }
        int lastW, lastH; Rect lastSafe;
        // Kadraj (2026-10-26, yasin onayı; inceleme 2026-10-26 §1): görüş açısı eskiden simetrikti; dikey telefonda kort ekranın
        // genişliğine takıldığı için kalan dikey pay üstte boş kalıyordu (Yayın'da ekranın ~%30'u, Alçak'ta yarıya yakını).
        // Onaylanan hedefler (değişmedi): üstte boş bant yok (seyirci başları ve rakibin sıçrama tepesi skor kutusunun hemen
        // altında), uzak yarı ve rakip r15'e göre ~1,3× büyük, yakın dip çizgi smaç çubuğunun üstünde, tekler alanı (+15 cm)
        // her derinlikte ekranda (çiftler koridoru yakın köşelerde taşabilir), iPhone SE ve 19,5:9.
        // İkinci yazım (2026-10-27, kadraj incelemesi, r22 → r27): ilk yazım bu hedeflere görüntü düzlemini KAD_EGIM kadar
        // fazladan aşağı eğip (12/20°) merceği eksen dışı kaydırarak (projeksiyon matrisinde m12) ulaşıyordu. Matris girdiyi
        // bozmuyordu (ScreenPointToRay, WorldToScreenPoint, kırpma aynı matrisi kullanır) ama eğim + kaydırma "mimari düzeltmenin"
        // tersiydi: dikeyler daha çok yatıyor, Alçak 7 m'den 50,6° aşağı 83° geniş açıyla bakıyordu (yakın yarı 305 px, rakip
        // 64 px, file direği 15° yatık). Şimdi düz perspektif kamera: kaydırma yok (camK = 0), konum ve eğim çözülür:
        //  - Her açının bir "dipten geri" uzaklığı (KAD_D) var; yükseklik ve eğim ekrana göre aranır: tekler genişliği ekranı
        //    doldurur, üst nokta skor kutusunun altına oturur, yakın dip çizginin 0,8 m gerisi (oyuncu geri kaçınca ayakları)
        //    smaç çubuğunun üstüne. Yayın uzaktan (dipten 7 m) dar açıyla bakar: TV yayın kamerası gibi, yakın yarı şişmez.
        //  - Eğimin tavanı var (KAD_EGIM_AZAMI): uzun ekranı yalnız eğimle doldurmak oyuncuları üstten basık gösterir
        //    (19,5:9'da Yayın 52°'de rakip boy/en 0,80). Tavana değince fazla pay altta kalır: dip çizginin gerisindeki zemin
        //    (Yayın 19,5:9'da ~30 px). SE'de tavana değilmez, kort ekranı tam doldurur. Uzaklık küçükken (dipten 3–4 m) tavan
        //    kamerayı 5 m'ye indirip açıyı 85°'ye açıyordu (model taraması); Alçak bu yüzden dipten 5 m, genişlikte %10 taşar.
        //  - Uzaklık gölge mesafesine bağlı: Kalite orta basamağı 25 m; Yayın'da rakibin dip gerisi 24,3 m (dipten 7 m sınır).
        //  - Çözüm yoksa (çok geniş ekran, ör. iPad) son çare eski kaydırma: üst nokta yine skor kutusunun altına alınır.
        // Ölçüm (model + CI r27, 390×845 / 375×667; EkranTuru "kadraj" satırları): Yayın 19,5:9 yükseklik 13,7 m, eğim 47°, açı 44°;
        // uzak çiftler eni r15 187 → 268 px (1,43×), 1,75 m rakip 53 → 71 px (1,34×), file bandı 52 → 63 px, direk eğikliği −9°.
        // Üçüncü yazım (2026-10-27 öğleden sonra, yasin build 41 "Top yükseldiğinde kadrajdan çıkıyor"): çözüm Core/Kadraj'a taşındı
        // (aynı sayılar, BotMac mono'da ölçebilsin; 390×845 ve SE'de r42 kadraj satırlarıyla birebir), üstüne yüksek top takibi:
        // kamera topun uçuş yolundan hesaplanan eğimle yukarı bakar, görüş açısı yakın dip çizgiyi smaç çubuğunda tutacak kadar
        // açılır (Kadraj.Takip/Genis; gerekçe ve ölçüm Kadraj.cs başında). Hareketi azaltta eğim yok, yalnız ekran dışı işareti
        // (KadrajIsaret). Konum hiç değişmez; eğim ve görüş açısı her karede yalnız buradan yazılır.
        public static readonly float[] KAD_D = Kadraj.D;                  // KAMERA_SIRA sırasıyla: dipten geri (m)
        public static readonly float[] KAD_GENIS = Kadraj.GENIS;          // tekler(+15 cm) genişliğinin ekrana oranı: Alçak yakın köşede
                                                                         // ~8 px taşar (oyuncu büyür), Üstten'de yanlarda pay
        public static readonly float[] KAD_EGIM_AZAMI = Kadraj.EGIM_AZAMI; // eğim tavanı (derece)
        float camTv = .6f, camK;   // dikey yarım açının tanjantı ve eksen dışı kayma (NDC; + = görüntü yukarı; düz kamerada 0)
        public Kadraj.Kamera kam; public float kadrajEgim, kadrajGenis = 1;   // çözüm ve bu karenin takip eğimi (°) / görüş çarpanı
        readonly Kadraj.Takip takip = new Kadraj.Takip(); readonly Kadraj.Yan yan = new Kadraj.Yan();   // yan: çizgide oyuncuyu kadrajda tutan yana kayma (2026-12-23)
        void FitCamera()
        {
            var sa = Guvenli.Alan;   // 2026-10-27: menü ve HUD ile aynı kaynak (ekran turunun çentik taklidi kadrajı da kapsasın)
            if (Screen.width == lastW && Screen.height == lastH && sa == lastSafe) return; lastW = Screen.width; lastH = Screen.height; lastSafe = sa;
            int ki = System.Array.IndexOf(KAMERA_SIRA, Ayar.kamera); if (ki < 0) ki = 0;
            kam = Kadraj.Coz(Screen.width, Screen.height, sa.x, sa.y, sa.width, sa.height, ki);
            camTv = kam.tv; camK = kam.k; takip.Egim(kam, null, 0, true); yan.Sifirla();   // açı/ekran değişince takip sıfırdan
            camBase = new Vector3(0, kam.h, kam.Z); camRot = Quaternion.Euler(kam.p, 0, 0); cam.transform.SetPositionAndRotation(camBase, camRot);
            kadrajEgim = 0; kadrajGenis = 1; Projeksiyon(1);
            // Gölge mesafesi kadrajdan (2026-11-12, Kalite.KadrajGolge): en uzak kort köşesi (çevre payı .5 m) + 2,5 m.
            float gd = 0, hx = Court.CW / 2 + .5f, hz = Court.L / 2 + .5f;
            for (int i = 0; i < 4; i++) gd = Mathf.Max(gd, Vector3.Distance(camBase, new Vector3((i & 1) == 0 ? -hx : hx, 0, (i & 2) == 0 ? -hz : hz)));
            Kalite.KadrajGolge(gd + 2.5f);
        }
        // Takip: maçta (sonuç ekranında da, top yere inerken) uçuşun eğimi; menüde ve hareketi azaltta 0. Saat Match.clock:
        // duraklatınca kamera da durur, ağır çekimde yavaşlar.
        void KadrajTakip()
        {
            var M = match; bool kapali = Ayar.reduce || ekran == Ekran.Menu || M == null;
            kadrajEgim = takip.Egim(kam, kapali ? null : M.s, M != null ? M.clock : 0, kapali);
            kadrajGenis = Kadraj.Genis(kam, kadrajEgim); camRot = Quaternion.Euler(kam.p - kadrajEgim, 0, 0);
            camBase.x = yan.Ilerle(kam, kadrajEgim, M, kapali || TekrarAktif, 1 - UZUN_YAKIN * uzunK);   // tekrar silmenin altında başlar ve biter: canlıya dönünce kamera yerinde
        }
        // Menüye dönüşte kadraj hemen düz (tur 2 inceleme): Oyna'nın bulanık salon fonu (UiKok.SalonCek) menünün ilk karesinde ana
        // kameradan çekiliyor; UiKok bu Update'ten önce koşarsa duraklatmada (top havadayken) ya da maç sonunda kalan eğim ve
        // görüş açısı fona giriyordu ve perde kalkmadan fon yeniden çekilmiyordu.
        void KadrajSifirla()
        {
            zaferT = 0; zaferCekim = 0; takip.Egim(kam, null, 0, true); yan.Sifirla(); camBase.x = 0; kadrajEgim = 0; kadrajGenis = 1; camRot = Quaternion.Euler(kam.p, 0, 0);
            if (cam != null) { cam.transform.SetPositionAndRotation(camBase, camRot); Projeksiyon(1); }
        }
        // Smaç "punch" yakınlaşması ekranın ortasına göre (eksen dışı kaymayla birlikte ölçeklenir). camK = 0'da bu matris Unity'nin
        // kendi fieldOfView izdüşümüyle aynıdır; özel matris yalnız son çare kaydırma ve punch için tutuluyor.
        void Projeksiyon(float z) { Projeksiyon(z, camTv * kadrajGenis); }
        void Projeksiyon(float z, float tv) { Projeksiyon(z, tv, camK); }
        void Projeksiyon(float z, float tv, float k)   // k: eksen dışı kayma (NDC, + yukarı); yayın çekimleri kendi kaymasını verir (2026-12-22)
        {
            var m = Matrix4x4.Perspective(2 * Mathf.Atan(tv) * Mathf.Rad2Deg, (float)Mathf.Max(1, Screen.width) / Mathf.Max(1, Screen.height), cam.nearClipPlane, cam.farClipPlane);
            m.m00 *= z; m.m11 *= z; m.m12 = -k * z; cam.projectionMatrix = m;
        }

        // ---- kaydırma girdisi: piksel → 640 px yükseklikli referans (HTML eşikleri aynen geçerli) ----
        // guclu: pencere açılmadan belirgin kaydırma (erken tampona girecek kadar) yapıldı; bırakışta "Yavaş" yerine "Erken" der.
        class Swipe { public bool on, hit, moved, guclu; public float minD = 1e9f; public List<Vector3> tr = new List<Vector3>(); public Vector2 p0; public float t0;
            // tam: kırpılmamış iz (yay testi için; tr 300 ms'de kırpılır). file*: file önü bekleme (FileBekle), fileT < 0 = beklemiyor.
            public List<Vector3> tam = new List<Vector3>(); public float fileT = -1, fileD, fileSide; public Vector2 fileP;
            public void Reset() { on = hit = moved = guclu = false; minD = 1e9f; tr.Clear(); tam.Clear(); fileT = -1; gec.Sifirla(); }
            public readonly GecOku gec = new GecOku(); }   // geç okuma (2026-12-27, Core/Okuma)
        // Iska nedeni (2026-11-11 inceleme #2): eski 3. ve 4. neden ("Kıl payı: topun üstünden geç", "Topun uzağından geçtin")
        // neredeyse hiç düşmüyordu (pencere açıkken 70 px + .45 hız zaten vuruş); geç bırakılan kaydırmaya "Erken", erken
        // kaydırıp bekleyene "Yavaş" yazılıyordu. Yeni oyuncunun tek öğretmeni bu kelime; zamanlama erken/geç diye ayrılır.
        static readonly string[] ISKA_NEDEN = { "Kısa kaydırdın", "Yavaş kaydırdın", "Erken: top parlayınca kaydır", "Geç: top parlarken kaydır" };
        readonly int[] iskaN = new int[4];
        readonly Swipe input = new Swipe(); int erkenN, yerN, yardimN, hazirN; bool enerjiDolu; Shuttle yerTop, yardimTop;
        float Ref { get { return 640f / Mathf.Max(1, Screen.height); } }
        Vector2 RefPos(Vector2 screen) { return new Vector2(screen.x * Ref, (Screen.height - screen.y) * Ref); }   // y aşağı

        // Kaydırma ölçümü (2026-11-07, yasin: "kaydırma hızını dokunuş örnekleriyle ölçmek öne alınsın"). Eski girdi sistemi parmağı
        // karede bir kez okur; hız son 90 ms'deki örneklerden çıkar. Uzun bir kare (takılma) o pencerede 1–2 örnek bırakırsa hız
        // düşük okunur ve "Yavaş kaydırdın" ıskası gelir. Davranışı DEĞİŞTİRMEZ, yalnız sayar: gizli kare hızı göstergesinin
        // (Ayarlar başlığına 3 sn'de 5 dokunuş) üçüncü satırı. EnhancedTouch örnek geçmişine geçiş bu sayılara göre karar verilir.
        public static class KaydirmaOlc
        {
            public static int kay, vur, kisa, yavas, erken, gec, ornekTop, ornekN, uzunKareli;
            public static int sonOrnek; public static bool uzunKare;
            public static string Ozet()
            {
                if (kay == 0) return "kaydırma: henüz yok";
                return "kaydırma " + kay + " · vuruş %" + Mathf.RoundToInt(100f * vur / kay) + " · ıska kısa " + kisa + " yavaş " + yavas + " erken " + erken + " geç " + gec
                    + "\n90 ms'de örnek ort " + (ornekN > 0 ? (ornekTop / (float)ornekN).ToString("F1") : "-") + " · takılmalı kaydırma " + uzunKareli
                    // Ekran boyu ve dpi (2026-11-11 inceleme #3): jest eşikleri ekran yüksekliğiyle ölçekleniyor; büyük telefonda
                    // kısa/yavaş oranı yüksekse noktaya (pt) çevirme kararı bu satırla verilir.
                    + "\nekran " + Screen.height + " px · dpi " + Mathf.RoundToInt(Screen.dpi);
            }
            public static void Bitti(bool vurdu) { kay++; if (vurdu) vur++; ornekTop += sonOrnek; ornekN++; if (uzunKare) uzunKareli++; uzunKare = false; }
        }
        void SwipeVec(out float dx, out float dy, out float speed)
        {
            var tr = input.tr; var last = tr[tr.Count - 1]; var a = tr[0];
            foreach (var p in tr) if (last.z - p.z <= 90) { a = p; break; }   // pencere son harekete göre (HTML swipeVec)
            int n = 0; foreach (var p in tr) if (last.z - p.z <= 90) n++; KaydirmaOlc.sonOrnek = n;
            float dt = Mathf.Max(16, last.z - a.z); dx = last.x - a.x; dy = last.y - a.y; speed = Mathf.Sqrt(dx * dx + dy * dy) / dt;
        }
        // Kavis (slice): izin ilk yarısı ile ikinci yarısının yönü 0,8 rad'dan fazla ayrışıyorsa ve ikinci yarı 25 px'ten uzunsa.
        // Aldatıcı vuruş jesti (2026-10-26, Core/Aldatma.JestOku): tutma süresi, yay yönü, V. Hesap Core'da (BotMac sınar); burada
        // yalnız iz diziye çevrilir. Kaydırmanın eski alanları (tür, hız, kavis) değişmez.
        // 2026-11-08 (inceleme #6): diziler her çağrıda yeniden ayrılıyordu; erken tamponda pencere açılmadan sürüklenen her
        // karede çağrıldığı için ralli içinde kare başına çöp üretiyordu. Tampon bir kez ayrılır, iz uzunsa büyür (JestOku n'i alır).
        float[] jx = new float[64], jy = new float[64], jt = new float[64];
        SwipeInput Jest(SwipeInput si)
        {
            var tr = input.tr; int n = tr.Count;
            if (jx.Length < n) { int m = Mathf.NextPowerOfTwo(n); jx = new float[m]; jy = new float[m]; jt = new float[m]; }
            float[] xs = jx, ys = jy, ts = jt;
            for (int i = 0; i < n; i++) { xs[i] = tr[i].x; ys[i] = tr[i].y; ts[i] = tr[i].z; }
            Aldatma.JestOku(xs, ys, ts, n, input.p0.x, input.p0.y, input.t0, ref si); if (GecOku.Acik) { int m = IzDizi(input.tam); if (input.tam[0].z <= input.t0 + 1) GecOku.Jest(ox, oy, ot, m, ref si); } NisanOrnekle(si); return Yonlu(si);
        }
        // Kort yönü (2026-11-22, yasin: "nereye yapıldıysa vuruş o directiona"): kaydırma ekranda, hedef kortta. Topun zemindeki
        // izdüşümünden parmak yönünde 8% ekran boyu ilerideki noktanın kort karşılığı alınır; perspektif bu yüzden hesaba girer
        // (kenardan "dümdüz yukarı" kortta da dümdüz olur). Aşağı/yana çekişte (ileri bileşen yok) Core eski ekran oranını kullanır.
        SwipeInput Yonlu(SwipeInput si)
        {
            var M = match; float l = Mathf.Sqrt(si.dx * si.dx + si.dy * si.dy); if (M.s == null || si.dy > -1 || l < 1) return si;
            var g = cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, 0)); if (g.z <= 0) return si;
            float k = Screen.height * .08f / l; Vector2 c;   // ref y aşağı artar, ekran y yukarı: dy işaret değiştirir
            float dx = si.dx, dy = si.dy; var no = NisanBu; if (no.var) NisanDondur(ref dx, ref dy, -no.b);
            if (!CourtPoint(new Vector2(g.x + dx * k, g.y - dy * k), out c)) return si;
            float ileri = M.s.y - c.y; if (ileri < .05f) return si;
            si.kortR = (c.x - M.s.x) / ileri; si.kortVar = true; if (no.var && no.w > 0) NisanToptan(ref si, dx, dy, no.w); return si;
        }
        bool Curved()
        {
            if (GecOku.Acik) { int yon; return GecOku.Kavisli(ox, oy, ot, IzDizi(input.tam), out yon); }
            var tr = input.tr; if (tr.Count < 4) return false; int n = tr.Count, m = n / 2; Vector3 a = tr[0], b = tr[m], c = tr[n - 1];
            float a1 = Mathf.Atan2(b.y - a.y, b.x - a.x), a2 = Mathf.Atan2(c.y - b.y, c.x - b.x), da = Mathf.Abs(a2 - a1); if (da > Mathf.PI) da = 2 * Mathf.PI - da;
            return da > .8f && Vector2.Distance(c, b) > 25 || KavisTam() != 0;
        }
        // Yay testi bütün kaydırmada (2026-12-20, Core/Aldatma.Kavis): 300 ms'lik iz yavaş kaydırmanın başını kesiyordu, kalan son
        // parça hep düz görünüyordu. Dokunuşun 18 px'lik kıpırtısı yay sayılmasın diye iz parmak gerçekten kaydığı yerden başlar.
        float[] kxs = new float[64], kys = new float[64];
        int KavisTam()
        {
            var t = input.tam; int n = t.Count; if (n < 4) return 0;
            if (kxs.Length < n) { int m = Mathf.NextPowerOfTwo(n); kxs = new float[m]; kys = new float[m]; }
            int bas = 0; for (int i = 0; i < n; i++) { kxs[i] = t[i].x; kys[i] = t[i].y; }
            for (int i = 0; i < n; i++) if (Vector2.Distance(new Vector2(t[i].x, t[i].y), input.p0) > 18) { bas = Mathf.Max(0, i - 1); break; }
            return Aldatma.Kavis(kxs, kys, bas, n);
        }
        // File önü bekleme (2026-12-20, yasin: "spinli net dropu nasıl yapıcam rakip yapabiliyor"): pencere açıkken parmak topa
        // değdiği anda vuruş oluyordu; file önünde yavaş kaydırmada parmak o an henüz kıvrılmamıştı, spin file hiç çıkmıyordu
        // (kavisli kaydırma düz file sayılıyordu). Fileye FILE_BOLGE'den yakın, bel altındaki topa yavaş kaydırmada vuruş temasından
        // sonra en çok FILE_BEKLE_MS ya da FILE_BEKLE_PX kadar bekler (parmak kalkarsa hemen); temasın uzaklığı ve yanı saklanır,
        // isabet değişmez. Kavisliyse yön ve hız bütün kaydırmanın kirişinden okunur: yayın son 90 ms'i yana döner, o kısım
        // vuruşun türünü (drop) ve hedefini bozmasın. Hızlanan kaydırma (öldürme) beklemez.
        const float FILE_BEKLE_MS = 160, FILE_BEKLE_PX = 60, FILE_BEKLE_Z = 1.7f;
        bool FileOnuYavas(float speed) { var s = match.s; return s != null && Mathf.Abs(s.y - Court.NET) < Match.FILE_BOLGE && s.z < FILE_BEKLE_Z && speed / match.hizK < .75f; }
        void FileVur()
        {
            var M = match; float dx, dy, sp; OkuVec(out dx, out dy, out sp); bool kv = Curved(); int yon = kv ? KavisTam() : 0;
            if (kv && input.tam.Count > 1)
            {
                var a = input.tam[0]; foreach (var p in input.tam) if (Vector2.Distance(new Vector2(p.x, p.y), input.p0) > 18) { a = p; break; }
                var c = input.tam[input.tam.Count - 1]; float kx = c.x - a.x, ky = c.y - a.y, L = Mathf.Sqrt(kx * kx + ky * ky);
                if (L > 20) { dx = kx; dy = ky; sp = Mathf.Min(sp, L / Mathf.Max(16, c.z - a.z)); }
            }
            var j = Jest(new SwipeInput { dx = dx, dy = dy, speed = sp, dist = input.fileD, R = HitR(), side = input.fileSide, curved = kv }); if (kv && j.kavis == 0 && yon != 0) j.kavis = yon;
            input.fileT = -1;
            if (M.SwipeShot(j)) { input.hit = true; KaydirmaOlc.Bitti(true); Yerel.Vurus(M.sonTip, M.sonQ, M.sonSlice); }
        }
        static float SegDist(Vector2 p, Vector2 a, Vector2 b, out float side)
        {
            Vector2 v = b - a; float L2 = v.sqrMagnitude, t = L2 > 0 ? Mathf.Clamp01(Vector2.Dot(p - a, v) / L2) : 0;
            side = Mathf.Sign(v.x * (p.y - a.y) - v.y * (p.x - a.x)); return Vector2.Distance(p, a + v * t);
        }
        bool CourtPoint(Vector2 screen, out Vector2 c)
        {
            var ray = cam.ScreenPointToRay(screen); c = Vector2.zero; if (Mathf.Abs(ray.direction.y) < 1e-4f) return false;
            float t = -ray.origin.y / ray.direction.y; if (t < 0) return false; c = Kit.FromWorld(ray.origin + ray.direction * t); return true;
        }
        // HTML hitR(p.s) = max(26, 40·s)·(akış 1,25)·(Kolay 1,3); s = ppm/28 (topun derinliğinde metre başına piksel / 28).
        public float HitR()
        {
            var M = match; float sc = 1; if (M.s != null) sc = shuttle.PxPerM(Kit.W(M.s.x, M.s.y, M.s.z)) / 28f;
            return Mathf.Max(26, 40 * sc) * (M.flow ? 1.25f : 1) * (M.easy ? 1.3f : 1);
        }
        public bool previewOn; public Vector2 previewAt; public string previewTip;
        public List<Vector3> ParmakIzi { get { return input.tr; } }
        public bool ParmakVurdu { get { return input.hit; } }
        public Vector2 BallRef() { var M = match; if (M.s == null) return Vector2.zero; return RefPos(cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, M.s.z))); }
        public bool Parmak { get { return input.on; } }
        public void CanliOkuma(out string tip, out float sp)
        {
            tip = null; sp = 0; var M = match; if (!input.on || input.tr.Count < 2) return; float dx, dy, ham; OkuVec(out dx, out dy, out ham);
            sp = ham / M.hizK;   // kişiye göre hız: iğne ve servis türü eşiklere göre (ShotPlan ham hızı kendi böler)
            var a = M.OgrA(); if (a == null) return;
            if (a.servis != null) { if (M.s != null || M.svPending != null) return; var q = input.tr[input.tr.Count - 1]; float ddx = q.x - input.p0.x, ddy = q.y - input.p0.y; if (-ddy > 30) tip = Match.ServisTuru(ddx, ddy, sp); return; }
            Reach I; if (M.s == null || !M.ReachInfo(out I)) return;
            var pl = M.ShotPlan(Yonlu(new SwipeInput { dx = dx, dy = dy, speed = ham, curved = Curved() }), I, true); tip = pl.type;
        }

        // Aktif parmak (2026-11-07 inceleme, fikir 14:06 #1): kaydırma fingerId ile izlenir. Eskiden GetTouch(0) okunuyordu; 0. dokunuş
        // "ilk basan parmak"tır, kaydıran değil. Ekran kenarına dayanmış sol başparmak 0. dokunuş olunca sağ başparmağın kaydırması
        // hiç Began görmüyor, vuruş yutuluyordu (iki elle dikey tutuş). Şimdi en yeni Began olan parmak aktif olur, kalkana dek yalnız
        // o okunur; aktif parmak yokken duran dokunuşlar yok sayılır. Tek parmak ve fare yolu birebir aynı.
        int aktifParmak = -1;
        bool AktifDokunus(out Touch t)
        {
            t = default(Touch); bool bulundu = false;
            for (int i = 0; i < Input.touchCount; i++) { var d = Input.GetTouch(i); if (d.phase == TouchPhase.Began) { t = d; bulundu = true; } }
            if (bulundu) { aktifParmak = t.fingerId; return true; }
            if (aktifParmak < 0) return false;
            for (int i = 0; i < Input.touchCount; i++)
            {
                var d = Input.GetTouch(i); if (d.fingerId != aktifParmak) continue;
                t = d; if (d.phase == TouchPhase.Ended || d.phase == TouchPhase.Canceled) aktifParmak = -1; return true;
            }
            aktifParmak = -1; return false;
        }
        // Yeni bir parmak bastı mı (hangi dizinde olursa olsun): atlama dokunuşları için, dayanmış parmak saymaz.
        static bool YeniDokunus()
        {
            if (Input.touchCount == 0) return Input.GetMouseButtonDown(0);
            for (int i = 0; i < Input.touchCount; i++) if (Input.GetTouch(i).phase == TouchPhase.Began) return true;
            return false;
        }

        void ReadInput()
        {
            bool down, held, up; Vector2 pos;
            if (taniParmak != null) { pos = taniParmak.yer; down = taniParmak.basti; up = taniParmak.kalkti; held = taniParmak.basili && !down && !up; }   // yalnız ekran turu (EkranTuruOkuma)
            else if (Input.touchCount > 0)
            {
                Touch t;
                if (AktifDokunus(out t)) { pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled; held = !down && !up; }
                else { pos = Input.GetTouch(0).position; down = false; up = false; held = false; }
            }
            else { pos = Input.mousePosition; down = Input.GetMouseButtonDown(0); up = Input.GetMouseButtonUp(0); held = Input.GetMouseButton(0) && !down; }
            float now = DokunMs; var q = RefPos(pos); var M = match;
            if (erkenT > 0)
            {
                if (now - erkenT > (M.easy ? ERKEN_MS_KOLAY : ERKEN_MS_USTA) || M.s != erkenTop || M.s == null || M.s.dead || input.hit) erkenT = 0;
                else if (M.HitWindow() && GecOku.Acik && held && input.on) { erkenT = 0; if (!input.gec.bekliyor) input.gec.Basla(now, HitR() * .9f, HitR(), 0); }   // geç okuma: parmak hâlâ kayıyor, hareketin gerisi de okunur
                else if (M.HitWindow()) { erkenT = 0; if (M.SwipeShot(erkenSw)) { input.hit = true; Yerel.Vurus(M.sonTip, M.sonQ, M.sonSlice); } }
            }
            if (down)
            {
                if (hud.Blocks(new Vector2(pos.x, Screen.height - pos.y))) return;   // HUD düğmesine dokunuş kaydırma değil
                if (M.ogr != null && BilgiDokun(pos)) return;   // antrenman bilgi adımı: işaretli alana dokun
                if (rakipKartT > 0) { rakipKartT = 0; }
                if (M.mola) { M.MolaGec(); return; }   // 2026-12-17 mola kartı: dokunuş molayı geçer, kaydırma sayılmaz
                input.Reset(); input.on = true; input.p0 = q; input.t0 = now; input.tr.Add(new Vector3(q.x, q.y, now)); input.tam.Add(new Vector3(q.x, q.y, now)); M.OnTouchDown(); if (M.ogr != null) { M.DersDokun(); M.DersSplitDokun(); } sfx.Ugultu(true, 0);
                // Usta koşusu (2026-10-31 U2): vuruş penceresinde de koşu emri alınır, yeter ki dokunuş topun yakınında olmasın
                // (topun yanındaki dokunuş vuruş kaydırmasının başıdır). Eskiden pencere açılınca hareket kilitleniyordu; araştırılan
                // raket oyunlarının hiçbiri vuruş anında hareketi kilitlemiyor. Hedef zaten varana dek sürer (Usta'da manualT
                // yalnız Kolay'ın kendiliğinden koşusunu bastırır).
                Vector2 c; if (!M.easy && M.s != null && (!M.HitWindow() || Vector2.Distance(q, BallRef()) > HitR() * 2.2f) && CourtPoint(pos, out c)) M.AkilliAdim(c.x, c.y, 1.4f);   // 2026-11-01 P1: duruş noktasına mıknatıs
            }
            else if (held && input.on)
            {
                if (Time.unscaledDeltaTime > .034f) KaydirmaOlc.uzunKare = true;
                var prev = input.tr[input.tr.Count - 1]; input.tr.Add(new Vector3(q.x, q.y, now));
                while (input.tr.Count > 2 && now - input.tr[0].z > 300) input.tr.RemoveAt(0);
                input.tam.Add(new Vector3(q.x, q.y, now)); while (input.tam.Count > 2 && now - input.tam[0].z > 1200) input.tam.RemoveAt(0);
                if ((input.fileT >= 0 || input.gec.bekliyor) && !input.hit && (M.s == null || M.s.dead || !M.HitWindow())) { input.fileT = -1; input.gec.Sifirla(); }   // pencere kapandı: bekleyen vuruş yok
                if (Vector2.Distance(q, input.p0) > 18) input.moved = true;
                float segSpeed = Vector2.Distance(q, prev) / Mathf.Max(8, now - prev.z);
                // Raket uğultusu yalnız vuruş hızında ya da pencere açıkken (2026-11-11 inceleme #4a): Usta'nın yavaş sürükleme
                // koşusu raket sallanmadan "vuuş" çalıyordu.
                sfx.Ugultu(true, M.HitWindow() ? segSpeed : 0);   // 2026-11-19: hışırtı yalnız vuruş penceresinde (Swoosh.Ayarla notu)
                // Sürükleme mıknatıssız ince ayardır; parmak kıpırdamadan basılı kalınca dokunuşun mıknatıslı hedefini ezmesin (input.moved).
                Vector2 c; if (!M.easy && M.s != null && !M.HitWindow() && !input.hit && input.moved && segSpeed < .6f && CourtPoint(pos, out c)) M.RunTo(c.x, c.y, 1.4f);
                // Erken kaydırma tamponu (2026-10-31 U3): pencere açılmadan yapılan belirgin kaydırma saklanır, pencere ERKEN_MS
                // içinde açılırsa vuruş olur (en iyi "good": topu kesmeden geçmiş sayılır). Platform oyunlarının görünmez toleransı;
                // Usta'da süre kısa.
                if (!input.hit && M.s != null && !M.s.dead && M.s.from == "op" && !(M.ogr != null && M.ogr.dur) && !M.HitWindow() && Vector2.Distance(q, input.p0) > 70 * Ayar.KaydirmaK)
                {
                    float edx, edy, esp; OkuVec(out edx, out edy, out esp);
                    if (esp > .45f * Ayar.KaydirmaK) { input.guclu = true; erkenSw = Jest(new SwipeInput { dx = edx, dy = edy, speed = esp, dist = HitR() * .9f, R = HitR(), curved = Curved() }); erkenT = now; erkenTop = M.s; }
                }
                if (!input.hit && M.s != null && !M.s.dead && M.s.from == "op" && M.HitWindow())
                {
                    var sr = BallRef(); float side;
                    float d = SegDist(sr, new Vector2(prev.x, prev.y), q, out side), far = Vector2.Distance(q, input.p0), R = HitR();
                    input.minD = Mathf.Min(input.minD, d / R);
                    float dx, dy, speed; SwipeVec(out dx, out dy, out speed); float okx = dx, oky = dy, okh = speed; if (GecOku.Acik) OkuVec(out okx, out oky, out okh);   // tetik eski ölçüyle, vuruş ve önizleme geç okumayla
                    // Hedef önizleme: parmak ekrandayken "şu an bıraksan top nereye düşer" (HTML M.preview)
                    if (far > 14 && speed > .1f) { Reach I; if (M.ReachInfo(out I)) { var pl = M.ShotPlan(Yonlu(new SwipeInput { dx = okx, dy = oky, speed = okh, curved = Curved() }), I, true); previewOn = true; previewAt = new Vector2(Mathf.Clamp(pl.tx, Court.SL, Court.SR), Court.NET - pl.d); previewTip = pl.type; } }
                    // Topun üstünden geçmek şart değil: pencere açıkken belirgin kaydırma (70 px, kavis için yer) vuruştur; topu kesmek mükemmeli verir.
                    bool durdu = M.ogr != null && M.ogr.dur;
                    if (!durdu && GecOku.Acik && input.fileT < 0 && far >= GecOku.KIPIRTI && (input.gec.bekliyor ? !input.gec.kaydi : d <= R) && FileOnuYavas(speed))
                    {   // geç okuma: topun üstüne basıp bekleyen parmak file önünde yavaş kaymaya başladı
                        bool g = input.gec.bekliyor; input.fileT = g ? Mathf.Max(input.gec.ilk, now - 40) : now; input.fileD = g ? input.gec.d : d; input.fileSide = g ? input.gec.yan : side; input.fileP = q; input.gec.Sifirla();
                    }
                    else if (!durdu && !GecOku.Acik && input.fileT < 0 && d <= R && FileOnuYavas(speed)) { input.fileT = now; input.fileD = d; input.fileSide = side; input.fileP = q; }
                    else if (input.fileT >= 0 && GecOku.Acik && speed / M.hizK >= .75f) { input.gec.Basla(input.fileT, input.fileD, R, input.fileSide); input.fileT = -1; GecTik(now, d, R, side, far, true); }   // file önünde hızlandı: normal beklemeye geçer
                    else if (input.fileT >= 0) { if (now - input.fileT >= FILE_BEKLE_MS || Vector2.Distance(q, input.fileP) >= FILE_BEKLE_PX || speed / M.hizK >= .75f || M.s.z < .35f) FileVur(); }
                    else if (!durdu && GecOku.Acik) GecTik(now, d, R, side, far, far > 70 * Ayar.KaydirmaK && speed > .45f * Ayar.KaydirmaK);
                    else if (!durdu && (d <= R || (far > 70 * Ayar.KaydirmaK && speed > .45f * Ayar.KaydirmaK)))
                        if (M.SwipeShot(Jest(new SwipeInput { dx = dx, dy = dy, speed = speed, dist = d <= R ? d : R * 1.5f, R = R, side = side, curved = Curved() }))) { input.hit = true; KaydirmaOlc.Bitti(true); Yerel.Vurus(M.sonTip, M.sonQ, M.sonSlice); }
                }
            }
            else if (up && input.on)
            {
                input.on = false; input.tr.Add(new Vector3(q.x, q.y, now)); input.tam.Add(new Vector3(q.x, q.y, now)); previewOn = false; sfx.Ugultu(false, 0); trSon = now;
                if (input.fileT >= 0 && !input.hit && M.HitWindow()) { FileVur(); return; }   // file önü bekleme: parmak kalktı, şimdi vur
                if (input.gec.bekliyor && !input.hit && M.HitWindow() && Vector2.Distance(q, input.p0) >= 24) { GecVur(1e3f); return; }   // geç okuma: parmak kalktı, şimdi vur
                if (M.s == null) { float dy0 = q.y - input.p0.y, dx0 = q.x - input.p0.x; if (-dy0 > 30) { float dx, dy, speed; SwipeVec(out dx, out dy, out speed); M.SwipeServe(dx0, dy0, speed); } return; }
                float far = Vector2.Distance(q, input.p0);
                if (!input.hit && M.HitWindow())
                {
                    // Zor/Usta'da uzaktaki dokunuş yalnız koşudur (inceleme 2026-11-11 17:05): iniş noktası topun HitR×2,2 dışındaysa
                    // aşağıdaki dokunuşta koşu emri verildi (yukarıdaki Usta koşusu kuralıyla aynı ölçü); kalkışta pencere açık diye
                    // kendiliğinden clear atmak "kontrol bende değil" hissi veriyordu. Kolay ve antrenman birebir eski.
                    bool kosuDokunus = !M.easy && M.ogr == null && Vector2.Distance(input.p0, BallRef()) > HitR() * 2.2f;
                    if (far < 24) { if (!kosuDokunus && M.SwipeShot(new SwipeInput { dx = 0, dy = -1, speed = 1, dist = HitR() * 1.5f, R = HitR(), tap = true })) Yerel.Vurus(M.sonTip, M.sonQ, M.sonSlice); }   // dokunma = güvenli clear
                    else if (M.ogr != null && M.ogr.dur)
                    {   // antrenmanda top durur: vuruş parmak kalkınca, bütün hareketin hızıyla okunur
                        float dx, dy, speed; OkuVec(out dx, out dy, out speed);
                        if (M.SwipeShot(Jest(new SwipeInput { dx = dx, dy = dy, speed = speed, dist = Mathf.Min(input.minD, 1.5f) * HitR(), R = HitR(), curved = Curved() }))) Yerel.Vurus(M.sonTip, M.sonQ, M.sonSlice);
                    }
                    else
                    {   // "doğru zamanda vurdum ama geçti": ıskanın nedeni bir kelimeyle
                        float dx, dy, speed; SwipeVec(out dx, out dy, out speed);
                        // Belirgin hareket pencereden önce bittiyse (kaydır-bekle) ya da hızlı kaydırma pencerenin açıldığı karede
                        // bırakıldıysa neden erkendir; yalnız gerçekten yavaş hareket "Yavaş".
                        int ni = far < 70 * Ayar.KaydirmaK ? 0 : speed <= .45f * Ayar.KaydirmaK && !input.guclu ? 1 : 2;
                        string neden = ISKA_NEDEN[ni];
                        if (ni == 0) KaydirmaOlc.kisa++; else if (ni == 1) KaydirmaOlc.yavas++; else KaydirmaOlc.erken++;
                        KaydirmaOlc.Bitti(false);
                        // 2026-11-08 (inceleme #5): aynı neden maçta en çok 2 kez yazılır (yeni oyuncu, wins < 3, her seferinde); sonra
                        // yalnız ıska sesi. Zor/Usta'da ralli en hızlı anda okunacak yazıyla bölünüyordu; muadiller ıskada yazı yazmaz.
                        if (Ayar.wins < 3 || iskaN[ni] < 2) { iskaN[ni]++; hud.Say(L.T("Iska · {0}", L.T(neden)), Kit.W(M.me.x, M.me.y, 1.6f), Kit.Hex("#ffd27a"), 1, false, 2); }
                        sfx.Iska();
                    }
                }
                else if (!input.hit && erkenT <= 0 && !M.s.dead && M.s.from == "op" && !M.HitWindow() && far > 60)
                {   // pencere kapalıyken bırakılan kaydırma: bu top için pencere açılıp kapandıysa geç kalındı, hiç açılmadıysa erken
                    bool gec = ReferenceEquals(pencereTop, M.s);
                    if (gec || input.guclu) { KaydirmaOlc.Bitti(false); if (gec) KaydirmaOlc.gec++; else KaydirmaOlc.erken++; }   // Usta'nın koşu sürüklemesi ölçüme girmez
                    if (erkenN < 3) { erkenN++; hud.Say(L.T(gec ? ISKA_NEDEN[3] : ISKA_NEDEN[2]), Kit.W(M.me.x, M.me.y, 1.6f), Kit.Hex("#ffd27a")); }   // maç başına en çok 3 kez
                }
                else if (M.easy && !input.hit && !M.HitWindow() && far < 18 && now - input.t0 < 250)
                { Vector2 c; if (CourtPoint(pos, out c)) M.RunTo(c.x, c.y, .7f); }   // Kolay'da kısa dokunuş yer değiştirir
            }
        }
        public float trSon;
        const float ERKEN_MS_KOLAY = 120, ERKEN_MS_USTA = 80; SwipeInput erkenSw; float erkenT; Shuttle erkenTop;
        // Bilgi adımı (HTML ogrBilgiDokun): alttaki nefes çubuğu ya da smaç gücü çubuğu. 2026-12-17: nefes ayak altındaki halkadan
        // smaç gücü çubuğunun üstündeki ince çubuğa taşındı; iki çubuk da alt bantta, dokunma alanı o bant (nefeste biraz daha yüksek).
        bool BilgiDokun(Vector2 pos)
        {
            var M = match; var a = M.OgrA(); if (a == null || a.bilgi == null) return false;
            var r = RefPos(pos); bool ic = r.y > 640 - (a.bilgi == "nefes" ? 70 : 60);
            if (ic) M.OgrBilgiGec(); return true;
        }

        // 2026-10-31 (Unity incelemesi O1): görev tamamlanınca tam kayıt (JSON + ~20 PlayerPrefs anahtarı) vuruş anında yapılıyordu;
        // tek kare takılma. Sayı arasına, duraklatmaya ya da menüye ertelenir; arka plana geçişte de yazılır (OnApplicationPause).
        bool kaydetBekle; float kayitErteleT; const float KAYIT_ERTELE = 2.6f;   // maç sonu sevinci döngüsü 2,4 sn (PlayerView.SevincSure) + pay
        bool bulutBekle;   // reklam ödülü buluta da ertelenerek gider (2026-12-04, fikir 07:06 #3)
        void BekleyenKayit() { Cokme.asama = 9; Basarim.Yaz(); if (!kaydetBekle) return; kaydetBekle = false; Ayar.Kaydet(); if (bulutBekle) { bulutBekle = false; Bulut.Yaz(); } }
        // Kare sonunda tek disk yazımı (2026-12-05, fikir 07:09 #1): o karede kaç ekonomi yazımı olursa olsun bir PlayerPrefs.Save.
        // 2026-12-05 (stabilite/performans turu): maç bitiş karesinde Gear.Odul → EkoYaz bayrağı koyuyor, Save zafer sevincinin ilk
        // karesine düşüyordu (12 Kas kuralı: maç sonunda yazım sevinç bitince). Maç sürerken ve sevinçte disk yazımı ertelenen kayda
        // (BekleyenKayit → Ayar.Kaydet, aynı Save) devredilir; menüde ve dükkân alımında bugünkü gibi aynı karenin sonunda.
        void LateUpdate()
        {
            Cokme.asama = 5;
            if (!Ayar.DiskKirli) return;
            if ((ekran == Ekran.Oyun && !paused) || (ekran == Ekran.Bitti && Time.unscaledTime < kayitErteleT && !hud.PerdeKapali)) { kaydetBekle = true; return; }
            Ayar.DiskKirli = false; PlayerPrefs.Save();
        }
        void Update()
        {
            FitCamera(); Cokme.Tik(this);
            float dt = EkranTuru.Acik && EkranTuru.SabitDt > 0 ? EkranTuru.SabitDt : Mathf.Min(.05f, Time.unscaledDeltaTime);
            // Uzun takılmadan sonra duraklat (2026-12-07, yasin'in kaydı: maçta bir kare 10 sn sürdü, sonra oyun kendiliğinden sürdü).
            // dt .05'e kırpıldığı için top sıçramaz ama oyuncunun parmağı ve dikkati o sırada gitmiş olur; 1 sn'yi aşan karede ralli
            // duraklat menüsüyle bekler, oyuncu Devam ile kendisi başlatır. Arka plandan dönüş zaten duraklatır; online maç durmaz (Duraklat).
            if (Time.unscaledDeltaTime > 1f && Time.frameCount > 120 && ekran == Ekran.Oyun && !paused && Application.isMobilePlatform) { Cokme.Olay("uzun takılma sonrası duraklatıldı"); Duraklat(); }
            Cokme.asama = 8; OnlineTik(dt); Cokme.asama = 1;
            if (sesAcT >= 0) { sesAcT += Time.unscaledDeltaTime; float sesK = Mathf.Min(1, sesAcT / .25f); AudioListener.volume = Ayar.ses ? sesK : 0; if (sesK >= 1 || paused) { if (paused) AudioListener.volume = Ayar.ses ? 1 : 0; sesAcT = -1; } }
            // 2026-11-12 (yasin: "sayı sonrası animasyonda kasma, maç sonu sevinçte donma"): kayıt (JSON + senkron PlayerPrefs.Save +
            // Game Center) sayı arasının İLK karesinde, yani sayı sevinci ve yazısı başlarken yapılıyordu; maç sonunda da EndMatch
            // aynı karede yazıyordu, zafer sevinci oynarken. Sayı arasında yalnız son .15 sn'de (sevinç bitmiş, servis kurulmadan;
            // maç sayısında hiç: EndMatch yazar), maç sonunda sevinç bitince (KAYIT_ERTELE) ya da perde kapanınca. Duraklatma, menü
            // ve arka plana geçiş (OnApplicationPause) eskisi gibi hemen yazar: kayıp penceresi en çok birkaç saniye.
            // Menüde ertelenen kayıt (Ayar.KaydetSonra, 2026-11-15): menüde son dokunuştan KAYIT_GECIK sonra; maçta sayı arası kuralına katılır.
            if (Ayar.KayitKirli) { if (ekran == Ekran.Oyun || ekran == Ekran.Bitti) kaydetBekle = true; else if (Time.unscaledTime >= Ayar.KayitT) Ayar.Kaydet(); }
            bool sevincte = ekran == Ekran.Bitti && Time.unscaledTime < kayitErteleT && !hud.PerdeKapali;
            if ((kaydetBekle || Basarim.Bekliyor) && !sevincte && (ekran != Ekran.Oyun || paused || match == null || match.between && !match.matchDone && match.betweenT < .15f)) BekleyenKayit();
            if (ekran == Ekran.Oyun && !paused)
            {
                TekrarBaslatKontrol();   // 2026-12-20 anlık tekrar: sayı arasının sonunda başlar, sürerken maç saati durur
                if (girisT > 0) girisT = Mathf.Max(0, girisT - dt);
                if (rakipKartT > 0) rakipKartT = girisT > 0 ? Mathf.Max(1.2f, rakipKartT - dt) : rakipKartT - dt;   // girişte kart açık kalır
                if (TekrarAktif) { if (YeniDokunus()) TekrarAtla(); }   // dokunuş tekrarı geçer (vuruş sayılmaz: TekrarBitir input.Reset)
                else if (girisT > 0)
                {   // rakip girişi: geri sayım bekler; dokunuş geçer (ReadInput bu sürede çalışmaz)
                    if (YeniDokunus()) GirisAtla();
                }
                else if (geriT > 0)
                {
                    int once = Mathf.CeilToInt(geriT / (GERI / 3)); geriT -= dt; int sonra = geriT > 0 ? Mathf.CeilToInt(geriT / (GERI / 3)) : 0;
                    if (sonra != once) { if (sonra > 0) { sfx.Tik(660); Yerel.Hap("tick"); } else sfx.Tik(990); }
                    // 2026-11-10 (yasin "üçünü de al"): dokunuş geri sayımı geçer; bekletmek isteyen bekler, hazır olan başlar. İlk .2 sn
                    // sayılmaz: Oyna / Devam düğmesine basan parmağın aynı dokunuşu sayımı yutmasın. Dokunuş vuruş sayılmaz (input.Reset).
                    // Online'da geçilmez: iki telefon aynı anda başlasın (erken servis karşıda geç başlayan uçuş olurdu).
                    if (mod != Mod.Online && geriT > 0 && geriT < GERI - .2f && YeniDokunus()) { geriT = 0; sfx.Tik(990); }
                    if (geriT <= 0) { geriT = 0; input.Reset(); }
                }
                else { DansTut(); ZaferTut(dt); ZaferAtla(); Cokme.asama = 7; ReadInput(); bool araIdi = match.between; Cokme.asama = 2; match.Update(dt); if (araIdi && !match.between) fx.IzSondur(); }   // servis kuruldu: düşüş izi servis yerinde asılı kalmasın (2026-11-13)
                bool w = match.HitWindow(); if (w) pencereTop = match.s; if (w != pencere) { pencere = w; if (!Ayar.reduce) sfx.SuAlti(w); if (w) { sfx.Tik(); Yerel.Hap("tick"); } }   // vuruş penceresi: su altı
                Gicirti(dt);
                Cokme.asama = 3; foreach (var e in match.events) OnEvent(e); match.events.Clear();
                if (match.bestRally > Ayar.bestRally) { Ayar.bestRally = match.bestRally; kaydetBekle = true; }   // rekor ralli: tam kayıt sayı anında değil, ertelenen kayıtta (2026-11-12)
                var o = match.ogr; DersTik(); KocTik(dt);
                if (o != null && o.dril != null) { if (o.macaGec && !ogrKayit) { ogrKayit = true; DrilSonu(); } }   // görev: "Görev bitti" yazısından sonra sonuç ekranı, maça geçmez
                else
                {
                    if (o != null && o.bitti && !ogrKayit) { ogrKayit = true; if (o.kisa || o.liste.Count >= Rehber.ILK.Length) Ayar.antrenman = true; if (o.hizSonuc > 0) { Ayar.hizOlcek = o.hizSonuc; Ayar.hizDurum = 1; Ayar.hizPasif.Clear(); } Ayar.Kaydet(); }   // geçilen antrenman sayılmaz
                    if (o != null && o.macaGec) { if (!o.kisa) { if (!dersBitti) { dersBitti = true; DersBit(true); } } else StartMatch(false, false, true); } else dersBitti = false;
                }
            }
            shuttle.reduce = Ayar.reduce;
            // 2026-11-19 (yasin: "Maçın anını kaldır"): maç sonu tekrar izleme kaldırıldı; her karedeki görünüş kaydı da gitti.
            // 2026-12-20: anlık tekrar oynarken figürler ve top kayıttan (GameRootTekrar); canlı görünüm her karede kayda geçer.
            // Patron girişinde rakip sahaya yürürken op.Show yerine yürüyüş pozu (PatronYuru).
            SonSay(dt); ZaferCekimSec(dt);   // çekim figürlerden ÖNCE seçilir: gövde kesmeyle aynı karede yeni kameraya döner (2026-12-25)
            if (!TekrarOynat(dt))
            {
                SahneTik(dt); var gm = GorunenMac;   // Nasıl oynanır sayfasının canlı gösterimi (GameRootRehber); sahne kapalıyken maçın kendisi
                me.Show(gm.me, gm, dt); if (PatronYuruyor) PatronYuru(dt); else op.Show(gm.op, gm, dt);
                shuttle.Show(gm, ekran == Ekran.Menu && Sahne == null ? null : gm.s, paused || geriT > 0 ? 0 : dt, previewOn && input.on && !input.hit, previewAt);
                TekrarKaydet(dt);
            }
            // Usta duruş işareti yazıyla da (P3): maçın ilk iki varışında "Yerindesin"; sonra yalnız ayak izinin dolması (sessiz HUD).
            if (ekran == Ekran.Oyun && !match.easy && match.ogr == null && yerN < 2 && match.s != null && match.s != yerTop && match.Yerinde()) { yerTop = match.s; yerN++; hud.Say(L.T("Yerindesin"), Kit.W(match.me.x, match.me.y, 1.6f), Kit.Hex("#d8ff5a")); }
            // Zor koşu yardımı görünür (inceleme 5 Kas 20:10 YAP): görünmez yardım "ben dokunmadan koştu" diye kontrol kaybı gibi
            // okunuyordu. Maçın ilk iki tetiklenişinde oyuncunun üstünde kısa "Koşu yardımı"; sonra sessiz (sayaç/Usta önerisi YAPMA).
            if (ekran == Ekran.Oyun && match.kosuYardim && yardimN < 2 && match.s != null && match.s != yardimTop && match.YardimKosuyor) { yardimTop = match.s; yardimN++; hud.Say(L.T("Koşu yardımı"), Kit.W(match.me.x, match.me.y, 1.6f), Kit.Hex("#9fd8ff")); }
            // "Smaç hazır" anı (inceleme 11 Kas 18:05 #4, Core'a dokunmadan): enerji 1'e vardığı kare üç kanalda, oyuncunun baktığı yerde.
            // Önce yalnız ekranın altındaki çubuğun rengi değişiyordu; göz topta iken kaçıyor, sıçrayarak smaç "rastgele" sanılıyordu.
            // Ses: kısa yükselen çan (kendi sentezimiz); titreşim tick; oyuncunun üstünde limon kıvılcım (hareketi azaltta yok) ve maçın
            // ilk iki dolusunda "Smaç hazır!" yazısı (sonra sessiz yazı, ses/titreşim/kıvılcım sürer). Antrenmanda yok (elle doldurulabiliyor).
            if (ekran == Ekran.Oyun && match.ogr == null)
            {
                bool dl = match.energy >= 1;
                if (dl && !enerjiDolu)
                {
                    sfx.SmacHazir(); Yerel.Hap("tick"); var ust = Kit.W(match.me.x, match.me.y, 1.4f);
                    fx.YerHalka(Kit.W(match.me.x, match.me.y, 0), .25f, .85f, .45f, EfektKume.LIMON);   // 2026-12-24: 16 yıldız gövdenin önünü kapatıyordu; ayağın altında halka
                    if (hazirN < 2) { hazirN++; hud.Say(L.T("Smaç hazır!"), Kit.W(match.me.x, match.me.y, 1.9f), Kit.Hex("#d8ff5a")); }
                }
                enerjiDolu = dl;
            }
            fx.Tick(match, paused || geriT > 0 ? 0 : TekrarAktif ? dt * SirtAg.Hiz : dt, ekran == Ekran.Oyun, me != null ? me.transform.position : Vector3.zero, op != null ? op.transform.position : Vector3.zero, match != null && match.s != null ? HitR() / Mathf.Max(1, shuttle.PxPerM(Kit.W(match.s.x, match.s.y, match.s.z))) : 0);   // tekrarda efekt de ağır çekimde akar; son değer vuruş halkasının yarıçapı (m)
            SalonCanli(paused || geriT > 0 ? 0 : dt);
            if (akisR != null)
            {   // Akış sönüşü (2026-11-06 inceleme #4): bitiş de üç kanalda; çizgiler .3 sn'de söner, inen iki nota, tek tık. Kural Core'da aynı.
                bool fl = match.flow; if (akisOnce && !fl && akisMac == match && ekran == Ekran.Oyun) { sfx.AkisSondu(); Yerel.Hap("tick"); akisSonT = Ayar.reduce ? 0 : AKIS_SON; }
                SonsuzAnlari();
                akisOnce = fl; akisMac = match; bool on = ekran == Ekran.Oyun && fl;
                if (on) { akisSonT = 0; akisR.enabled = true; akisR.material.color = new Color(1, .886f, .47f, Ayar.reduce ? .9f : .75f + .25f * Mathf.Sin(Time.unscaledTime * 1000 / 180f)); }
                else if (akisSonT > 0 && ekran == Ekran.Oyun) { if (!paused) akisSonT -= dt; akisR.enabled = true; akisR.material.color = new Color(1, .886f, .47f, .75f * Mathf.Clamp01(akisSonT / AKIS_SON)); }
                else { akisSonT = 0; akisR.enabled = false; }
            }
            KenarHareketi();
            Hakemler();
            // Stüdyo incelemesi (2026-11-05, teknik sanat 1 ve 4): vuruş donması sürerken itme ve sarsıntı sönmez; eskiden 80 ms
            // donmada punch yarıya iniyor, temas anı "tok" okunmuyordu. Sarsıntı kare başı beyaz gürültü yerine zamana bağlı
            // Perlin (22 Hz) + küçük roll: 60 ve 120 Hz'de aynı görünür, titreşim değil darbe gibi okunur. Hareketi azaltta shake hiç kurulmaz.
            // 2026-12-07 (yasin: "oynarken birden dondu, bir süre sonra ekranda görüntü titredi"): donma yalnız maç ilerlerken
            // tutulur. Vuruş donması sürerken oyun duraklarsa (odak kaybı, arka plan, uzun takılma) Match.Update çağrılmadığı için
            // freeze sıfırlanmıyor, sarsıntı hiç sönmüyor ve Perlin ölçeksiz saatle aktığı için kamera duraklatmada sürekli titriyordu.
            float sd = match != null && match.freeze > 0 && ekran == Ekran.Oyun && !paused ? 0 : dt;
            shake *= Mathf.Pow(.002f, sd); punch = 1 + (punch - 1) * Mathf.Pow(.0005f, sd); if (punch < 1) punch = 1;
            Vector3 j = Vector3.zero; float roll = 0;
            if (shake > .01f) { float tt = Time.unscaledTime * 22f; j = new Vector3(Mathf.PerlinNoise(tt, 1.7f) * 2 - 1, Mathf.PerlinNoise(4.3f, tt) * 2 - 1, 0) * shake * .012f; roll = (Mathf.PerlinNoise(tt, 9.1f) * 2 - 1) * Mathf.Min(.6f, shake * .05f); }
            KadrajTakip(); var kp = camBase + camRot * j; var kq = camRot * Quaternion.Euler(0, 0, roll); float ktv = camTv * kadrajGenis;
            GirisKamera(ref kp, ref kq, ref ktv); UzunRalliKamera(dt, ref ktv); float kkay = camK; bool cekimde = false;
            ZaferKamera(ref kp, ref kq, ref ktv, ref kkay, ref cekimde); TekrarKamera(ref kp, ref kq, ref ktv, ref kkay, ref cekimde); SahneIsit(ref kp, ref kq, ref ktv, ref kkay, ref cekimde); SilmeYurut(dt); CekimIsigi(cekimde, kq.eulerAngles.y);
            cam.transform.SetPositionAndRotation(kp, kq); Projeksiyon(cekimde ? 1 : punch, ktv, kkay); UzakModel(cekimde); if (hud != null && me != null) hud.BaslikYerlestir(cam, me.transform.position);   // karenin kendi kamerasıyla
            KilavuzCiz();   // parmağın yolu: kamera yerleştikten sonra (GameRootRehber)
        }

        // ---- Canlı salon (2026-11-06 ek tur, yasin "10 yaratıcı fikir"; fikir 2, 3, 4) ----
        // Skor bu olayla değişti (sc[0] ben). Seri başındaki fark sayıdan önceki skordan: ilk sayıda (seriBen 1) sc − 1.
        void SeriSay(bool mine)
        {
            if (!mine) { seriBen = 0; seriGeriDondu = false; return; }
            seriBen++; if (seriBen == 1) seriBasFark = match.sc[1] - (match.sc[0] - 1);
            if (match.matchDone) return;   // maçı bitiren sayıda sevinç zaten maç sonu anının
            if (seriBen >= 3) { ledSeriT = 2.4f; sfx.SeriAlkis(seriBen >= 5); }
            if (seriBen == 5 && !Ayar.reduce) salonDalga = -2.4f;
            if (seriBen >= 3 && !seriGeriDondu && seriBasFark >= 2 && match.sc[0] >= match.sc[1] && match.sc[0] - match.sc[1] <= 1)
            { seriGeriDondu = true; hud.Say(L.T("Geri döndün!"), Kit.W(Court.MID, Court.NET - 2.6f, 2f), Kit.Hex("#d8ff5a"), 1.3f, true, 2); }
        }
        // Tribün (CourtView.TribunTick), LED panolar (CourtView.LedYaz) ve maç sayısı anı tek yerden: durum burada, poz/doku orada.
        //  - Heyecan: ralli 6→12 arası 0→1, sayı arasında .8 sn'de söner.
        //  - Sıçrama: benim sayım ya da 8+ ralli; .6 sn. Dalga: 15. vuruşta bir kez, soldan sağa.
        //  - Maç sayısı (mpYan: 0 ben, 1 rakip, -1 yok): skor hapı nabız atar (Hud), seyirci uğultusu susar, LED "MATCH POINT",
        //    servis anında "kalp" titreşimi (OnEvent). Bitince uğultu döner.
        //  - LED önceliği: maç sayısı > smaç (1,6 sn) > ralli 5+ ("RALLY n"); yoksa marka. Doku yalnız kod değişince istenir.
        // Hareketi azaltta seyirci hareketsiz ve nabız yok; LED yazısı ve titreşim dışı her şey (yazı) yerinde.
        float salonHey, salonSicra = -1, salonDalga = -99, ledSmacT; bool dalgaOldu; int mpYan = -1, ledKod = int.MinValue;
        // Art arda sayı (2026-11-12 inceleme, fikir 07:05 #2): yalnız oyuncunun serisi sayılır (rakibin serisi oyuncuyu ezmesin,
        // lastik bant da yok, oynanış değişmez). 3'te LED "3 IN A ROW" + alkış, 5'te uzun alkış + yarım dalga; seri gerideyken
        // (en az 2 fark) başladıysa eşitleme/öne geçme sayısında bir kez "Geri döndün!". LED dili diğer kodlarla aynı (İngilizce).
        int seriBen, seriBasFark; bool seriGeriDondu; float ledSeriT;
        public int MacSayisiYan { get { return mpYan; } }
        void SalonCanli(float dt)
        {
            var M = match; if (M == null) return;
            bool oyunda = ekran == Ekran.Oyun && M.ogr == null;
            // maç sayısı
            // Kural Core'da (Match.MacSayisiDurum, şeritle aynı); her karede lambda ayırmıyor. Tavan beraberliği (2) oyuncu yanı.
            int yeni = oyunda ? M.MacSayisiDurum() : -1; if (yeni == 2) yeni = 0;
            if (yeni != mpYan) { if (yeni >= 0) sfx.CrowdSus(); else if (oyunda && !M.matchDone) sfx.CrowdStart(); mpYan = yeni; }
            hud.macSayisiYan = Ayar.reduce ? -1 : mpYan;
            // tribün
            if (!Ayar.reduce && (ekran == Ekran.Oyun || ekran == Ekran.Bitti))
            {
                float hedef = M.between || !oyunda ? 0 : Mathf.Clamp01((M.rally - 6) / 6f);
                salonHey += (hedef - salonHey) * (1 - Mathf.Exp(-dt / (hedef > salonHey ? .4f : .8f)));
                if (salonSicra >= 0) { salonSicra += dt / .6f; if (salonSicra > 1) salonSicra = -1; }
                if (M.rally == 0) dalgaOldu = false;
                if (oyunda && M.rally >= 15 && !dalgaOldu) { dalgaOldu = true; salonDalga = -2.4f; }
                if (salonDalga > -50) { salonDalga += dt * 7; if (salonDalga > Court.CW + 2.4f) salonDalga = -99; }
                CourtView.TribunTick(Time.time, salonHey, Mathf.Max(0, salonSicra), salonDalga);
            }
            // LED
            ledSmacT = Mathf.Max(0, ledSmacT - dt); ledSeriT = Mathf.Max(0, ledSeriT - dt);
            int kod = mpYan >= 0 ? -1 : ledSmacT > 0 ? -2 : ledSeriT > 0 ? -100 - Mathf.Min(seriBen, 21) : oyunda && !M.between && M.rally >= 5 ? M.rally / 5 * 5 : 0;   // 2026-11-11: 5'in katlarında (5, 10, 15…): her yeni sayı ralli ortasında doku + GPU yüklemesi yapıyordu; 6 doku maç boyu yeter
            if (kod != ledKod)
            {
                ledKod = kod;
                if (kod == -1) CourtView.LedYaz("MATCH POINT", mpYan == 0 ? "#c4ed3f" : "#e99bff");
                else if (kod == -2) CourtView.LedYaz("SMASH!", "#ff9a3c");
                else if (kod <= -100) CourtView.LedYaz((-100 - kod) + " IN A ROW", "#c4ed3f");
                else if (kod > 0) CourtView.LedYaz("RALLY " + kod, "#f9d272");
                else CourtView.LedYaz(null, null);
            }
        }

        // ---- Zafer anı (2026-11-01 Ar-Ge 11:40 #1 + #2, yasin "Yap dediklerini yap ama tüy kazanımı ve level atlanırsa o bilgi
        // net şekilde gözlenebilmeli"). Son sayıdan sonra kamera yayın açısından kazanan oyuncuya (sana) yan-önden yaklaşır; maç
        // sonu hareketi (Kozmetik.MAC_SONU) ve pelerin/şapka bu anda görünür. Kart ekranın altına oturur (Hud.Over kahraman
        // yerleşimi), karakter üstteki boşlukta kalır: kamera karakteri o boşluğa sığdırır (Hud.zaferUst/zaferAlt, ekranın
        // üstten oranı). Kurallar (12:10 incelemesi):
        //  - Süre (2026-12-26, yasin: "Sevinç yakın olanda çok kısa kalıyor"): yakın çekim bir tam dans turu sürer (ZaferKurgu.YAKIN); maç sonu
        //    beklemesi (Match.betweenT, 1,4 sn) yalnız burada, görünüm için açık tutulur (ZaferTut). Core kuralı ve online süre (DANS_IZLE) aynı.
        //  - Dokununca geç: bekleme sırasında dokunuş kartı hemen getirir, kamera kaldığı yerden bandına geçer.
        //  - Kayıpta yok: kamera yayın açısında kalır (kaybı yakından izletmek cezalandırır; Match.cs ağır çekim kuralıyla aynı).
        //  - Hareketi azalt: yalnız bant çekimi, kıpırtısız, süre eskisi gibi.
        // Çekimler (2026-12-22, yasin: "Maç sonu sevince de böyle bir sahne … çekim açısı vs profesyonel olmalı"): Core/ZaferKurgu: ana kamera →
        // KES → yakın çekim (el kamerası, alçak, önden, yürür ve döner) → kesmesiz → kartın üstündeki bant.
        public bool ZaferVar { get { var M = match; return M != null && M.ogr == null && M.matchDone && M.sc[0] > M.sc[1] && (ekran == Ekran.Oyun || ekran == Ekran.Bitti); } }
        float zaferT, zaferT2, zaferYakin = -1, bittiSure; int zaferCekim; bool zaferGecildi;   // zaferT: son sayıdan beri (sn); zaferCekim 0 ana kamera, 1 yakın, 2 kartın bandı; zaferT2: çekimin başından; zaferYakin: kart gelene dek yakın çekimin süresi (yoksa -1); bittiSure: maç sonu kartı açılalı (sn)
        public int ZaferCekimNo { get { return zaferCekim; } }
        // Yayın bandı (2026-12-27, HudBant.cs): son sayıdan beri geçen süre (sn; duraklatmada durur; maç bitmediyse, antrenmanda, hükmende -1) ve sonucun adı.
        float sonT = -1; public float SonT { get { return sonT; } } public bool SonSampiyon { get { return match != null && match.sc[0] > match.sc[1] && ZaferSampiyon; } }
        void SonSay(float dt)
        {
            var M = match; if (M == null || !M.matchDone || M.hukmen || M.ogr != null || M.Dril != null || M.sc[0] == M.sc[1] || ekran != Ekran.Oyun && ekran != Ekran.Bitti) { sonT = -1; return; }
            if (sonT < 0) sonT = 0; else if (!paused && !TekrarAktif) sonT += dt;
        }
        // Tur finali şampiyonluk; öbür maçlarda hikâyesi olan galibiyet kendi adıyla (Match.MacHikaye). Online'da sade.
        public string SonBaslik(bool won)
        {
            var M = match; if (!won) return L.T(mod != Mod.Online && Ozet.YakinKayip(M, false) > 0 ? "Çok yakındı" : "Bu sefer rakip aldı");
            if (ZaferSampiyon) return L.T("Şampiyon"); int hik = mod == Mod.Online ? 0 : M.MacHikaye();
            return hik == 1 ? L.T("Geri dönüş") : hik == 2 ? L.T("Kıl payı") : L.Tr ? "Galibiyet" : L.T("@Galibiyet");
        }
        bool ZaferSampiyon { get { var M = match; return mod == Mod.Normal && M != null && M.stil != null && KariyerVeri.Var(M.stil.kariyer) && KariyerVeri.Final(M.stil.kariyer); } }
        // ---- Online maç sonu: iki taraf da kazananın dansını izler (2026-12-01, yasin: "tüm online maç sonunda kazanan tarafın
        // dansını abartı olmayacak kadar izlemesi lazım", "kaybeden geçebilmeli 1 2 sn sonra") ----
        // Eskiden kaybeden yayın açısında 1,4 sn bekleyip tam sonuç kartını görüyordu; kazananın dansı karşı telefonda hiç izlenmiyordu.
        //  - Süre: sonuç kartı DANS_IZLE (2,8 sn, bir dans döngüsü 2,4 sn + yaklaşma) kadar bekler; ölçeksiz saat, iki telefonda aynı
        //    (kazananın ağır çekimi süreyi uzatmaz). Yalnız görünüm: Core kuralı, paket ve skor değişmez; bekleme Match'in var olan
        //    maç sonu arasını (betweenT) açık tutar. Hükmen biten maçta (between yok) ve çevrimdışı maçta yok.
        //  - Kamera: kaybedende de zafer kamerası çalışır ama rakibe gider (RakipZafer); "kayıpta yakın çekim yok" kuralı çevrimdışı
        //    için sürer (orada kaybı izletmek cezalandırır; online'da karşıdaki gerçek bir oyuncu ve dansı onun ödülü).
        //  - Geç: DANS_GEC (1,5 sn) sonra dokunuş kartı getirir; kaybedene "Geçmek için dokun" yazısı çıkar (Hud.DansGecCiz).
        //  - Abartı yok: rakibin inişinde tek halka + tek kıvılcım, titreşim yok; süre bir döngüyü geçmez.
        const float DANS_IZLE = 2.8f, DANS_GEC = 1.5f; float dansT0 = -1; bool dansGecildi;
        // Yalnız ekran turu: online oturum kurmadan aynı akışı çevrimdışı maçta çalıştırır (kare: online_dans_*). Mağaza build'inde çağıran yok.
        bool dansDeneme; public void EkranOnlineDans(bool acik) { dansDeneme = acik && EkranTuru.Acik; }
        bool DansModu { get { return mod == Mod.Online || dansDeneme; } }
        public bool RakipZafer { get { var M = match; return DansModu && M != null && M.ogr == null && M.matchDone && !M.hukmen && M.sc[1] > M.sc[0] && (ekran == Ekran.Oyun || ekran == Ekran.Bitti); } }
        // Kaybedenin "Geçmek için dokun" yazısı: bekleme sürerken ve geçme açıldıktan sonra.
        public bool DansGecAcik { get { return dansT0 >= 0 && !dansGecildi && ekran == Ekran.Oyun && !paused && RakipZafer && Time.unscaledTime - dansT0 >= DANS_GEC; } }
        void DansTut()
        {
            var M = match;
            if (!DansModu || M == null || !M.matchDone || M.hukmen || !M.between) { if (M == null || !M.matchDone) { dansT0 = -1; dansGecildi = false; } return; }
            if (dansT0 < 0) dansT0 = Time.unscaledTime;
            if (!dansGecildi && Time.unscaledTime - dansT0 < (dansDeneme ? 60 : DANS_IZLE) && M.betweenT < .1f) M.betweenT = .1f;   // ekran turunda kare yavaş: bekleme kareler çekilene dek sürer
        }
        // Çevrimdışı galibiyette kart, yakın çekim bir dans turunu bitirene dek bekler (dokunuş geçer: ZaferAtla).
        void ZaferTut(float dt)
        {
            var M = match; if (M == null || !M.matchDone) { zaferGecildi = false; return; }
            if (!zaferGecildi && !Ayar.reduce && M.between && ZaferVar && zaferT + dt < ZaferKurgu.KES + (ZaferSampiyon ? ZaferKurgu.YAKIN_SAMP : ZaferKurgu.YAKIN)) M.betweenT = Mathf.Max(M.betweenT, dt * 1.5f + .01f);
        }
        // 2026-12-17 (yasin: "tüm önerilerini uygula", uzun ralli): ralli 10 vuruşu geçince kamera ~%5 yaklaşır (0,8 sn'de
        // yumuşakça), sayı bitince geri açılır. Yalnız görüş açısı; kadraj takibi aynı. Hareketi azaltta yok; online'da da (görünüm).
        float uzunK;
        void UzunRalliKamera(float dt, ref float tv)
        {
            bool on = match != null && ekran == Ekran.Oyun && !Ayar.reduce && match.ogr == null && match.rally > Match.UZUN_RALLI && !match.between;
            if (!paused) uzunK = Mathf.MoveTowards(uzunK, on ? 1 : 0, dt / .8f);
            float k = uzunK * uzunK * (3 - 2 * uzunK); tv *= 1 - UZUN_YAKIN * k;
        }
        const float UZUN_YAKIN = .05f;
        // Çekim seçimi (2026-12-25, yasin: sevinçte "ana plana geçerken" takılma): eskiden kamerayla birlikte, figürler çizildikten sonra seçiliyordu.
        // Sonuç: her kesmeden sonraki ilk karede gövde hâlâ eski kameraya bakıyor, sonraki karede 40–75° sıçrıyordu; portre de karttan iki kare
        // geç geliyor, kartın koyu zemini o iki karede eski çekimin üstünde duruyordu. Artık kart, kesme ve dönüş aynı karede: maç sonu
        // hesabının uzun karesi de kesmenin altında kalır.
        void ZaferCekimSec(float dt)
        {
            if (!paused) bittiSure = ekran == Ekran.Bitti ? bittiSure + dt : 0;
            bool rakip = RakipZafer;
            if (!ZaferVar && !rakip)
            {
                if (!TekrarAktif && isitN == 0) CourtView.YakinUc(false);   // KadrajSifirla çekim numarasını önce sıfırlayabilir: numaraya bakılmaz (r510: menüde açık kalıyordu)
                zaferT = zaferT2 = 0; zaferCekim = 0; me.zaferBak = null; if (op != null) op.zaferBak = null; zaferAn0 = -1; return;
            }
            if (!paused) { zaferT += dt; zaferT2 += dt; } bool kart = ekran == Ekran.Bitti;
            // Sıra: ana kamera (son top yerde) → KES → yakın çekim → kartla aynı karede, kesmesiz bant (bandı Hud son ölçümden bilir). Hareketi
            // azaltta yakın çekim atlanır; o zaman ve kart yakın çekimden önce geldiyse banda kesilir.
            int c = !kart && zaferT < ZaferKurgu.KES ? zaferCekim : kart || Ayar.reduce ? 2 : 1;
            if (c > zaferCekim) { bool surer = c == 2 && zaferCekim == 1; zaferYakin = surer ? zaferT2 : -1; zaferCekim = c; zaferT2 = 0; CourtView.YakinUc(true); if (!surer) { SirtAg.Kesme++; var pv = rakip ? op : me; if (pv != null) pv.DansaKes(rakip ? match.op : match.me); } }   // 2026-12-28: dans fileden geçmesin, figür kesmenin altında geri alınır
            ZaferInis(rakip);
        }
        void ZaferKamera(ref Vector3 p, ref Quaternion q, ref float tv, ref float kay, ref bool cekimde)
        {
            bool rakip = RakipZafer; if (zaferCekim == 0 || !ZaferVar && !rakip) return;
            // Yakın çekim (ve rakibinki hep) tam kadraj; kart gelince kendi zaferimde kartın üstündeki bant (Hud ölçer).
            bool tam = rakip || hud == null; float ust = tam ? ZaferKurgu.UST1 : hud.zaferUst, alt1 = hud != null && hud.BantUst > 0 && !Ayar.reduce ? Mathf.Min(ZaferKurgu.ALT1, hud.BantUst + .03f) : ZaferKurgu.ALT1, alt = tam ? alt1 : hud.zaferAlt - .02f;   // kartın üstündeki zemin geçişi ayakkabının üstüne binmesin (r510)
            TekrarKurgu.V kp, kb; ZaferKurgu.Kamera(ZaferAyak(rakip), rakip ? -1 : 1, zaferCekim, zaferT2, zaferYakin, !rakip && ZaferSampiyon, Ayar.reduce, ust, alt, EkranOran, out kp, out kb, out tv, out kay, alt1);
            p = U(kp); q = Quaternion.LookRotation(U(kb) - p, Vector3.up); cekimde = true;
        }
        TekrarKurgu.V ZaferAyak(bool rakip) { return K(ZaferYer(rakip, 0)); }
        Vector3 ZaferYer(bool rakip, float y) { var o = rakip ? match.op : match.me; var pv = rakip ? op : me; return pv != null ? pv.DansYeri(o, y) : Kit.W(o.x, o.y, y); }   // figürün göründüğü yer
        // 2026-11-04 (yasin: "galibiyet sevinci kısmı çok dandik"): sevincin zirvesinde (zafer: sıçrayıştan iniş) ayak dibinde altın
        // halka ve limon/altın kıvılcım; oyuncu kameraya döner (PlayerView.Sevinc, zaferBak). Konfeti kart gelince (MatchEnd) ayrıca.
        float zaferAn0 = -1;
        void ZaferInis(bool rakip)
        {
            var pv = rakip ? op : me; if (pv == null) return;
            pv.zaferBak = U(ZaferKurgu.Merkez(ZaferAyak(rakip), rakip ? -1 : 1));   // gövde yakın çekimin ortasına döner; dönüş kesmenin altında, kart gelirken yerinde
            float an = pv.MacSonuAn, z = PlayerView.SevincZirve(pv.MacSonuId);
            if (an >= z && zaferAn0 >= 0 && zaferAn0 < z)
            {
                var ayak = ZaferYer(rakip, .02f);
                fx.YerHalka(ayak, .3f, 1.25f, .5f, rakip ? EfektKume.LILA : EfektKume.ALTIN);
                if (!rakip)
                {   // ikinci kıvılcım ve iniş tıkı yalnız kendi zaferimde (rakibin dansı izlenir, kutlanmaz; 2026-12-01)
                    fx.Konfeti(ayak + new Vector3(-.75f, .1f, .5f), 11, true, 1.15f); fx.Konfeti(ayak + new Vector3(.75f, .1f, .5f), 11, true, 1.15f);   // iki yandan, gövdenin gerisinden
                    Yerel.Hap("hit");   // iniş tıkı (maç sonu "win" deseni ayrıca çalar)
                }
                if (PlayerView.Dans(pv.MacSonuId)) sfx.Dans(pv.MacSonuId);   // dans imzası zirvede bir kez (2026-11-12, Sfx.Dans)
            }
            zaferAn0 = an;
        }
        // Maç sonu beklemesinde dokunuş: kart hemen gelir, kamera banda geçer (ilk .25 sn sayılmaz: son vuruşun parmağı).
        void ZaferAtla()
        {
            var M = match; if (ekran != Ekran.Oyun || paused || M == null || !M.matchDone || !M.between) return;
            if (dansT0 >= 0) { if (dansGecildi || Time.unscaledTime - dansT0 < DANS_GEC) return; }   // online: dans en az DANS_GEC izlenir
            else if (M.betweenT > 1.15f) return;
            bool down = YeniDokunus();
            if (!down) return; M.betweenT = 0; dansGecildi = zaferGecildi = true;   // kart gelince kamera banda geçer (ZaferKamera)
        }

        // Baş hakem sayı bitince skoru girer (başı eğilir); servis el değişince yeni servisçinin tarafına döner. Servis hakemi
        // servisi atacak oyuncuya bakar, el değişince ~0,3 sn sonra döner. Ralli sırasında kıpırdamazlar; hareketi azaltta hareketsiz.
        void Hakemler()
        {
            var M = match; float yaw = 90, tilt = 0;
            if (M.hakemT > 0 && !Ayar.reduce) { float e = (M.hakemT0 - M.hakemT) * 1.4f / M.hakemT0; if (M.hakemSO) yaw = 90 + (M.hakemYon == "me" ? 30 : -30) * Mathf.Clamp01(e * 3); else if (e < 1.05f) tilt = 14 * Mathf.Sin(Mathf.Clamp01(e) * Mathf.PI); }
            hk1.ShowSit(CourtView.HAKEM1, yaw, tilt, CourtView.AYAKLIK_Y, CourtView.AYAKLIK_ILERI);
            string yeni = M.server, eski = M.sjYon ?? yeni; float k = eski != yeni && M.sjT > 0 ? Mathf.Clamp01(M.sjT / .5f) : 0;
            float a0 = eski == "me" ? -125 : -55, a1 = yeni == "me" ? -125 : -55;
            hk2.ShowSit(CourtView.HAKEM2, Mathf.Lerp(a0, a1, k), 0, 0, .42f);
        }

        // Ayakkabı gıcırtısı ve toz (HTML runMe): hızlı koşarken yön sertçe değişince; koşu > 2,6 m/sn'de 70 ms'de bir toz.
        float toz;
        void Gicirti(float dt)
        {
            var o = match.me; float sp = Mathf.Sqrt(o.vx * o.vx + o.vy * o.vy), psp = Mathf.Sqrt(psvx * psvx + psvy * psvy);
            toz -= dt; if (sp > 2.6f && toz <= 0) { toz = .14f; fx.AyakToz(Kit.W(o.x, o.y, 0), new Vector3(o.vx, 0, -o.vy), 1, .2f); }
            if (psp > 2.4f && psvx * o.vx + psvy * o.vy < psp * sp * .2f && sqT <= 0) { sqT = .25f; sfx.Squeak(); }
            sqT = Mathf.Max(0, sqT - dt); psvx = o.vx; psvy = o.vy;
            // Kendi balıklaman (2026-11-13 inceleme, fikir #1): Core durumu değişmez (Match I.lunge → me.dive = 1), burada yükselen
            // kenar okunur; online IkizMaclar ve BotMac etkilenmez. Üç kanal: ayak altında toz + küçük dalga, gövde + sürtme sesi,
            // "tick". Hareketi azaltta toz/dalga Fx'te, titreşim Yerel.Hap'te susar; ses kalır.
            if (o.dive > pDive + .5f)
            {
                var ayak = Kit.W(o.x, o.y, .05f); fx.AyakToz(ayak, new Vector3(o.vx, 0, -o.vy), 3, .34f);
                sqT = .25f; sfx.Uzan(); Yerel.Hap("tick");
            }
            pDive = o.dive;
        }

        void OnEvent(GameEvent e)
        {
            var at = Kit.W(e.x, e.y, e.z); if (e.kind == Ev.Hit && e.serve && match.s != null) { float gx, gy, gz; match.s.Gor(out gx, out gy, out gz); at = Kit.W(gx, gy, gz); }   // servis efekti topun göründüğü yerde
            bool mine = e.who == "me"; bool rm = Ayar.reduce; var M = match;
            // Konum panı (Sfx.pan notu): ekrandaki yatay konum, kamera her ekranda farklı çözüldüğü için görüntü noktasından.
            if (sfx != null && cam != null) sfx.pan = Mathf.Clamp((cam.WorldToViewportPoint(at).x - .5f) * 2 * Sfx.PAN_AZAMI, -Sfx.PAN_AZAMI, Sfx.PAN_AZAMI);
            Color limon = Kit.Hex("#d8ff5a");
            switch (e.kind)
            {
                case Ev.Hit:
                    TekrarVurus(e);
                    sfx.Hit(e.type, e.quality, e.slice, e.big, e.serve, mine, (int)e.k, M.flow, M.s != null ? M.s.Speed : 0);   // hız: vuruşun gücü sese biner (Sfx 2026-10-27)
                    // 2026-12-24 (yasin: "kalitemize yakışır olmalılar"): yıldız, elips tüy, ışık çizgisi ve çember yerine yönü ve gücü söyleyen tek küme (Core/EfektKume).
                    fx.Vurus(at, M.s != null ? new Vector3(M.s.vx, M.s.vz, -M.s.vy) : Vector3.forward, e.type, e.big, e.arka, e.serve, mine, M.flow, M.freeze);
                    // Gövdenin gerisinden smaç (e.arka, 2026-11-14 inceleme fikir 22:05 #1): Core'da %15 yavaş ve düz; his de bunu söyler:
                    // dalga beyaz ve küçük, sarsıntı yarım, flaş yok. Tam smaç hissi yalnız topun altına girilen smaçta.
                    // File önü kill (2026-10-29, "file önü smaç oyunu değiştirsin"): Core onu smaç diye uçurur, gerçek adı e.text'te.
                    // Kısa ve sert: sarsıntı smaçtan büyük, yakınlaşma küçük (file dibinde kadraj kaymasın), halo rengi altın.
                    bool kill = e.text == "kill";
                    if (e.arka) { if (!rm) shake = Mathf.Max(shake, 3); }
                    // 2026-12-14 (yasin: "vuruş etrafındaki efektler ... karmaşıklık yaratıyorlar mı"): rakibin smacı da benim ekranımı
                    // sarsıyor, yakınlaştırıyor ve flaşlıyordu, tam gelen topu okumam gereken anda. Rakibin smacında yalnız küçük sarsıntı
                    // (lila dalga ve tık kalır); sarsıntı, yakınlaşma ve flaş benim smacımın ödülü.
                    else if (e.type == "smash" && !mine) { if (!rm) shake = Mathf.Max(shake, e.big ? 4 : 3); }
                    else if (e.type == "smash") { if (!rm) { shake = Mathf.Max(shake, e.big ? 12 : kill ? 9 : 6); punch = Mathf.Max(punch, e.big ? 1.09f : kill ? 1.03f : 1.05f); } }   // 2026-12-24: tam ekran renk flaşı kalktı (yasin 19 Ara: vuruş ışıkla örtülmesin); gücü sarsıntı, yakınlaşma ve Fx.Vurus söyler
                    if (!mine && e.type == "smash") Yerel.Hap("tick");   // rakibin smacı: kısa tık (onun vuruşu titremez)
                    if (e.k >= 20 && M.ogr == null) Basarim.Ver(Basarim.RALLI20);
                    break;
                // 2026-11-26: tam orta üç renk. 2026-12-14: 18 → 10 kıvılcım; vuruşun kendi 5 kıvılcımı, dalgası ve izi üstüne 18 tane
                // topun çevresini kapatıyordu (tam ortada toplam ~34 parçacık). Üç renk ve ses aynı, an hâlâ ayrı okunuyor.
                case Ev.Perfect: sfx.Perfect((int)e.k); if (e.type != "smash" && e.type != "jump" && e.type != "kill") fx.TamOrta(at); break;   // smaçta kendi halkası var: iç içe üç çember olmasın
                case Ev.Flow: sfx.Akis(); Yerel.Hap("ralli"); if (M.ogr == null) Basarim.Ver(Basarim.AKIS); break;
                case Ev.Aldat: sfx.Aldat(); Yerel.Hap("tick"); break;   // aldatma okunsun diye elde de hissedilir (hareketi azaltta yok)
                case Ev.Split: sfx.Split(); fx.YerHalka(Kit.W(e.x, e.y, 0), .18f, .5f, .28f, EfektKume.BEYAZ); break;   // görüntü kanalı (2026-11-13 inceleme #4): sesi kapalı oynayan split'in tuttuğunu görsün; titreşim yok (rakip smaç tıkıyla çakışır)
                case Ev.Serve: if (mpYan >= 0) Yerel.Hap("kalp"); break;   // maç sayısında servis anında tek kalp atışı (hareketi azaltta Hap susar)
                case Ev.Kurtaris: sfx.Kurtaris(); break;
                case Ev.Karsila: sfx.Gasp(.07f); Yerel.Hap("tick"); break;   // smaç döndürüldü: tribün nefesi + tık (yazı Match.Say'den; hareketi azaltta Hap susar, ses kalır)
                case Ev.Imza: sfx.Imza(e.type); Yerel.Hap("tick"); break;   // ışık ve poz PlayerView'de (Athlete.imzaT), yazı Match.Say'den
                case Ev.Okudun: sfx.Okudun(); Yerel.Hap("ralli"); fx.TamOrta(at, true); break;
                case Ev.Gorev:   // 2026-12-20: sandığı dolduran görevde yazı "· Sandık doldu" ile biter (tek yazı, üst üste binmez; Core/GorevSandik)
                    if (e.who == "ogr") { sfx.OgrTamam(); Yerel.Hap("ralli"); break; }
                    Ayar.gorev++; kaydetBekle = true; sfx.Gorev(); Yerel.Hap("ralli"); if (e.k >= 3 && M.ogr == null) Basarim.Ver(Basarim.GOREV3); hud.Say(GorevSandik.Doldu(Ayar.gear, Ayar.gorev - 1, Ayar.gorev) ? L.T("Görev tamam: {0} · Sandık doldu", L.Cumle(e.text)) : L.T("Görev tamam: {0}", L.Cumle(e.text)), Kit.W(Court.MID, Court.NET, 2.4f), Kit.Hex("#ffd23a"), 1.15f, true);
                    fx.Konfeti(Kit.W(Court.MID, Court.NET - 1, 1.7f), 12); break;
                case Ev.Net: net.sign = mine ? -1 : 1; sfx.Net(e.k, e.big); Yerel.Hap("net"); fx.Tuy(at, 1 + Mathf.RoundToInt(2 * Mathf.Min(1, e.k)), 1.2f + 1.6f * e.k); break;
                // Bant ve ip (2026-11-14 inceleme, fikir 17:05 #2): Net'te üç kanal vardı, kardeşlerinde yoktu; bandı sıyırıp geçen top
                // maçın "ooh" anı. Kamera/ağır çekim yok (ralli ritmi bozulmasın); ses yalnız mevcut sentez.
                case Ev.Cord: net.sign = mine ? -1 : 1; sfx.Net(.3f, true); sfx.Gasp(.06f); Yerel.Hap("net"); fx.Tuy(at, 2, 1.4f); break;
                case Ev.Tape: net.sign = mine ? -1 : 1; sfx.Bant(); Yerel.Hap("tick"); fx.Tuy(at, 1, 1f); break;
                case Ev.Floor: sfx.Floor(e.big); fx.YereDus(Kit.W(e.x, e.y, 0), M.s != null ? new Vector3(M.s.inVx, 0, -M.s.inVy) : Vector3.zero, e.big, mine); if (e.big && !rm) shake = Mathf.Max(shake, 5); break;
                case Ev.Hawk: sfx.Hawk(e.type == "in"); Yerel.Hap("hawk"); hud.Hawk(e.x, e.y, e.type == "in", (int)e.k, M.s != null && M.s.serve); break;
                case Ev.Point:
                    {
                        bool smac = mine && e.type == "smash";
                        TekrarSayi(e);   // 2026-12-20 anlık tekrar adayı (smaçla ya da 12+ rallide kazandığın sayı)
                        // Bağlam (2026-11-12): mpYan önceki karenin durumu; benim sayım ben maç sayısındayken maçı bitirir, rakibinkindeyken kurtarır.
                        // Canlı salon (2026-11-06 ek tur): seyirci benim sayımda ya da uzun rallide kalkar, smaçta panolar "SMASH!";
                        // rakibin maç sayısını kurtarınca tek kelime (Kurtardın!). mpYan önceki karenin durumu (skor bu olayla değişti).
                        if (mine || e.k >= 8) salonSicra = 0;
                        if (e.type == "smash") ledSmacT = 1.6f;
                        if (match.ogr == null) SeriSay(mine);
                        if (mine && mpYan == 1 && match.ogr == null) hud.Say(L.T("Kurtardın!"), Kit.W(Court.MID, Court.NET - 2.6f, 2f), Kit.Hex("#7ad7ff"), 1.3f, true, 2);
                        sfx.Point(mine, smac, (int)e.k); hud.Pop(mine ? 0 : 1); Yerel.Hap(mine ? "win" : "lose");
                        // düşüş yerinde toz ve kazananın renginde dalga; benim sayımda üst bantta üç renkli kıvılcım (HTML point)
                        if (e.x != 0 || e.y != 0) fx.Konfeti(Kit.W(e.x, e.y, .1f), mine ? 16 : 5, mine);   // 2026-11-26 renkli maç: düşüş yerinde konfeti; halka ve toz Ev.Floor'da
                        if (mine) hud.SayiKivilcim();
                        if (mine && e.big && M.ogr == null) Basarim.Ver(Basarim.SICRAMA);   // sıçrayarak smaçla alınan sayı
                        if (smac && !rm) shake = Mathf.Max(shake, 10);
                        if (mine && (e.k >= 8 || e.type == "smash")) hud.Kamera();
                        if (M.DersV != null) { hud.DersMesaj(e.text); break; }   // derste söz kartta: kortun üstünde büyük yazı yok (2026-12-27)
                        if (M.Dril != null && M.Dril != Sonsuz.Tanim && M.Dril != Sonsuz.SerbestTanim && M.drOlcum != null && !M.drOlcum.hedef && M.drOlcum.neden == e.text) break;   // görev: ıskanın nedeni alttaki sonuç kartında
                        hud.Say(L.Cumle(e.text), Kit.W(Court.MID, mine ? Court.NET - 2 : Court.NET + 2, 1.5f), mine ? limon : Kit.Hex(Hud.RAKIP_HUD), mine ? 1.6f : 1.4f, true);
                        if (M.ogr != null && M.s != null && M.s.ogrHedef != null) { }
                        break;
                    }
                case Ev.Text:
                    {
                        if (M.DersV != null || M.ogr != null && M.ogr.dril == null && e.text != null && e.text.StartsWith("Tamam:")) break;   // derste sonucu kart söyler: "Tam orta ×3" gibi yazılar oyuncunun üstünde vuruşu örtmesin (2026-12-27)
                        if (M.Dril != null && e.who == "me" && e.text != null && e.text.IndexOf("am orta", System.StringComparison.Ordinal) >= 0) break;   // görevde de: vuruşun sonucu kartta
                        Color c = e.type == "jump" ? Kit.Hex("#ff8a3c") : e.who == "me" && (e.type == "smash" || e.type == "kill" || e.onem >= 2) ? limon : e.type == "flow" ? Kit.Hex("#ffd23a") : e.type == "split" ? Kit.Hex("#7ad7ff") : e.who == "op" || e.who == null && e.onem >= 2 ? Kit.Hex("#ffd27a") : Color.white;
                        if (e.text == "Aldattın!") c = Kit.Hex("#7ad7ff");
                        if (e.text != null && e.text.StartsWith("Hedefte")) sfx.Hedefte();
                        if (e.type == "ogr") { hud.Ogr(L.Cumle(e.text)); if (e.text.StartsWith("Güzel") || e.text.StartsWith("Doğru")) sfx.Iyi(); if (e.text.StartsWith("Güzel")) Yerel.Hap("flow"); }
                        else hud.Say(L.Cumle(e.text), at, c, e.type == "jump" ? 1.3f : e.text == "AKIŞ" ? 1.8f : e.onem >= 3 ? 1.2f : 1, e.type == "flow", e.type == "flow" ? Mathf.Max(2, e.onem) : Mathf.Clamp(e.onem, 1, 3));
                        break;
                    }
                case Ev.MatchEnd: EndMatch(e.who == "me"); break;
            }
        }
    }
}
