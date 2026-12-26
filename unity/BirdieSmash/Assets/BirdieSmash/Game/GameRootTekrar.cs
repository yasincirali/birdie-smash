// GameRoot'un 20 Aralık 2026 eklemeleri (öneri belgesi #4, #9, #11; yasin "Hepsine başla"). Ayrı dosya: GameRoot.cs aynı gün
// başka işlerde de değişiyor; orada yalnız bağlantı satırları var (MacKur, Update, OnEvent, kamera zinciri, GirisKur, EndMatch).
//  1. Anlık tekrar (Game/AnlikTekrar): smaçla aldığın ya da 12+ vuruşluk kazandığın sayıdan sonra (maçta 1-2 kez), sevinç bitince 2-3 sn yandan
//     ağır çekim; dokununca geçer. Online'da yok (oyun duraklamaz; maç sonu tekrarı da yok: yasin "Önerilerin gibi ilerle").
//  2. Patron giriş sahnesi: tur finalinde rakip sahaya yürüyerek gelir, VS kartı ve imza vuruşunun adı (Hud.PatronVsKart);
//     ikinci kez aynı finalde kısa sürüm (yürüyüş yok), dokununca geçer. Gerçek badminton duruşu: yürüyüş "run" klibiyle hafif
//     koşu, varışta oyunun kendi hazır duruşu (Show), raket oyuncunun kendi elinde (sahne aynalanmaz).
//  3. Görsel sonuç kartı (Game/SonucKarti): paylaşılacak an maç sonunda seçilir (PaylasAn); kartın Paylaş simgesi resmi üretir.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class GameRoot
    {
        // ================= 1. Anlık tekrar =================
        // Kurallar (öneri #9 "Dikkat" sütunu + kod kuralları):
        //  - Yalnız kazandığın sayı (kaybı ağır çekimde izletmek cezalandırır: Match.cs maç sonu kuralıyla aynı ilke).
        //  - Tetik: son top senin smacın (smaç/sıçrayarak/file önü kill uçuşu) ya da ralli ≥ 12 vuruş (TekrarKurgu.RALLI).
        //  - Seyrek (2026-12-23, yasin: "Bu pozisyon tekrarlarını da biraz azaltabiliriz"): 11 sayıya kadar olan maçta en çok 1, 15 ve 21
        //    sayılıkta en çok 2; iki tekrar arasında en az 6 sayı, uzun ralli dahil. Kural Core/TekrarKurgu.Olur'da.
        //  - Maçı bitiren sayıda yok (zafer anı ve kamerası var), antrenman, görev, öğretici maç ve online'da yok, Hareketi azaltta yok
        //    (ağır çekim + kamera kesmesi hareket kuralına girer).
        //  - Zamanlama: sayı arasının sonunda (sevinç bitince, servis kurulmadan .12 sn önce) başlar; maç saati tekrar boyunca durur,
        //    bitince kalan .12 sn akar ve servis kurulur. Süre uzar ama yalnız tekrarın kendisi kadar (≤ ~2,6 sn).
        //  - Kurgu (2026-12-22, yasin: "Sayı tekrar kesitleri de cool açı ve görselde olmalı gerçekçi açılarda olmalı", "profesyonel bir spor
        //    yayınları kurgucusu gibi"): tek yan kamera ve tek hız yerine vuruşa göre iki çekim, kesme ve hız eğrisi. Kamera yerleri,
        //    süreler ve hızlar Core/TekrarKurgu'da (saf C#, ölçümü tool/unity_test/TekrarOlc.cs); burada kayıt okunur, sonuç kameraya
        //    yazılır. Toplam süre ≤ 2,6 sn (TekrarKurgu.SURE_AZAMI).
        //  - Geçiş: canlıdan tekrara ve tekrardan canlıya marka renkli çapraz silme (yayınların "wipe"ı; BWF kılavuzunda zorunlu).
        //    Örtme, sayı arasının son .14 sn'sinde canlı görüntünün üstünde akar: tekrarın süresine eklenmez. Çekimler arası düz kesme.
        //  - Ses: silmede kısa hışırtı, temasta vuruş sesi kalın ve yavaş, düşüşte yer sesi. Yalnız ses; titreşim eklenmez.
        //  - Parlama ve ışık patlaması yok (yasin 19 Ara kuralı): yalnız iki ince mürekkep şerit, köşede "TEKRAR" ve "Geçmek için dokun".
        const float TEKRAR_SONRA = .3f; public const float SILME = .14f;   // silmenin bir yarısı (örtme ya da açma), sn
        readonly AnlikTekrar tekrar = new AnlikTekrar();
        int tekrarFx; bool tekrarBekle, tekrarTemas, tekrarDus, vurusYeni, sayiYeni; float tekrarVurusT = -1, tekrarSayiT = -1, tekrarT = -1, kayitT; int tekrarSay, tekrarSonSayi = -99, cekimNo; string tekrarVurusAd, tekrarAd;
        TekrarKurgu.Kurgu kurgu; float silmeT = -1;   // silmeT: 0–1 örter, 1–2 açar, < 0 yok
        readonly List<LineRenderer> tekrarCizgi = new List<LineRenderer>();
        public bool TekrarAktif { get { return tekrarT >= 0; } }
        public int TekrarNeden { get; private set; }   // 1 smaç, 2 uzun ralli
        public int TekrarRalli { get; private set; }
        public float TekrarIlerleme { get { return TekrarAktif && kurgu != null && kurgu.sure > 0 ? Mathf.Clamp01(tekrarT / kurgu.sure) : 0; } }
        public float Silme { get { return silmeT; } }
        public string TekrarTani { get { return !TekrarAktif || kurgu == null ? "" : kurgu.tur + " · çekim " + (cekimNo + 1) + " " + kurgu.cekim[cekimNo].yer + " · kayıt " + (kayitT - kurgu.tVurus).ToString("F2") + " · süre " + kurgu.sure.ToString("F2"); } }
        public static bool TekrarZorla;   // yalnız ekran turu: ilk kazandığın sayıda tetikle (EkranTuruTekrar)
        int paylasRalli0, paylasSmac0;     // maç başındaki rekorlar (görsel kart "Yeni rekor" anı)

        void TekrarMacBasi()
        {
            tekrarBekle = vurusYeni = sayiYeni = tekrarGec = false; tekrarT = -1; silmeT = -1; silmeHiz = 1; kurgu = null; tekrarSay = 0; tekrarSonSayi = -99; tekrarVurusT = -1; tekrarSayiT = -1;
            if (me != null && op != null && shuttle != null) tekrar.Kur(me.transform, op.transform, shuttle.transform);
            paylasRalli0 = Ayar.bestRally; paylasSmac0 = PlayerPrefs.GetInt("tuytop_smac_rekor", 0); PaylasAn = null;
        }
        bool TekrarKayitta { get { var M = match; return ekran == Ekran.Oyun && !paused && geriT <= 0 && girisT <= 0 && M != null && M.ogr == null && mod != Mod.Online && mod != Mod.Dril && !M.ilk && !Ayar.reduce && !TekrarAktif; } }
        void TekrarKaydet(float dt)
        {
            if (!TekrarKayitta || me == null || op == null || shuttle == null) return;
            if (!tekrar.Gecerli(me.transform, op.transform, shuttle.transform)) { tekrar.Kur(me.transform, op.transform, shuttle.transform); tekrarVurusT = -1; }
            // Vuruş ve sayı olayı kareyi çizmeden ÖNCE gelir: anları, olayı gösteren kaydın zamanıdır, bir önceki karenin değil. Önceden bir
            // kare erkendi: ağır çekim raket topa değmeden başlıyor, vuruş donması da hiç bulunamıyordu (r521 kareleri).
            float onceki = tekrar.Say > 0 ? tekrar.Son : -1; tekrar.Kaydet(dt); if (tekrar.Son <= onceki) return;
            if (vurusYeni) { vurusYeni = false; tekrarVurusT = tekrar.Son; } if (sayiYeni) { sayiYeni = false; tekrarSayiT = tekrar.Son; }
        }
        void TekrarVurus(GameEvent e) { if (e.who == "me" && !e.serve && TekrarKayitta) { tekrarVurusT = tekrar.Saat; vurusYeni = true; tekrarVurusAd = e.text ?? e.type; } }   // e.text: vuruşun kendi adı (Shuttle.vurus), e.type uçuş türü
        void TekrarSayi(GameEvent e)
        {
            var M = match; if (M == null || e.who != "me" || M.matchDone || !TekrarKayitta) return;
            if (EkranTuru.Acik && !TekrarZorla) return;   // ekran turlarının kareleri (HUD, saha, video) kendiliğinden tekrara düşmesin
            var s = M.s; bool smac = s != null && s.from == "me" && (s.type == "smash" || s.type == "jump");
            int sayiNo = M.sc[0] + M.sc[1];
            if (!TekrarZorla && !TekrarKurgu.Olur(smac, (int)e.k, M.target, tekrarSay, sayiNo, tekrarSonSayi)) return;
            if (tekrarVurusT < 0 || tekrar.Saat - tekrarVurusT > 2.2f) return;   // son vuruşun tamponda değil
            tekrarBekle = true; TekrarNeden = smac ? 1 : 2; TekrarRalli = (int)e.k; tekrarSayiT = tekrar.Saat; sayiYeni = true; tekrarSonSayi = sayiNo;
        }
        // Update'te, maç ilerlemeden önce: sayı arası bitmek üzereyse tekrar başlar (maç saati o kare durur).
        void TekrarBaslatKontrol()
        {
            if (!tekrarBekle || TekrarAktif) return; var M = match;
            if (M == null || ekran != Ekran.Oyun || !M.between || M.matchDone) { tekrarBekle = false; return; }
            if (silmeT < 0 && M.betweenT <= .12f + SILME) { silmeT = 0; sfx.TekrarGecis(); }   // örtme canlının üstünde başlar
            if (M.betweenT > .12f) return;
            tekrarBekle = false; if (!KurguKur()) { silmeT = 1; return; }
            tekrarT = 0; SirtAg.Kesme++; cekimNo = 0; tekrarFx = 0; kayitT = kurgu.cekim[0].bas; tekrarTemas = tekrarDus = false; tekrarSay++; silmeT = 1; CourtView.YakinUc(true);
            IzleriSil(true); tekrarCizgi.Clear();
            foreach (var lr in shuttle.GetComponentsInChildren<LineRenderer>()) if (lr.enabled) { lr.enabled = false; tekrarCizgi.Add(lr); }
            fx.Temizle(); Yerel.Hap("tick");
            tekrar.Uygula(kayitT);
        }
        // Kayıttan kurgu: iki oyuncunun ve topun yolu tampondan okunur, kamera yerleri ve hız eğrisi Core'da çözülür. false: tampon yetmiyor.
        bool KurguKur()
        {
            kurgu = null; int a = tekrar.KokNo(me.transform), b = tekrar.KokNo(op.transform), c = tekrar.KokNo(shuttle.Govde); if (a < 0 || b < 0 || c < 0) return false;
            float son = Mathf.Min(tekrarSayiT + TEKRAR_SONRA, tekrar.Son); if (tekrarVurusT - .3f < tekrar.Ilk || son - tekrarVurusT < .2f) return false;
            kurgu = TekrarKurgu.Kur(new TekrarKurgu.Girdi { el = me != null && me.Solak ? -1 : 1, tVurus = tekrarVurusT, tSayi = tekrarSayiT, ilk = tekrar.Ilk, son = son, vurus = tekrarVurusAd, asp = EkranOran,
                ben = t => K(tekrar.Konum(a, t)), rakip = t => K(tekrar.Konum(b, t)), top = t => K(tekrar.Konum(c, t)), rakipAyak = AyakOku(op) });
            tekrarAd = tekrarVurusAd; return kurgu.cekim.Count > 0 && kurgu.sure > .5f;
        }
        // Rakibin ayakkabıları kayıttan (kamera topu ayakkabıdan ayıracak yeri seçer). Burun yönü: ayak kemiğinin o anki yönü, hazır pozdaki
        // gövde önüne göre (kemik eksenleri modelden modele değişir). Kemik bulunamazsa null: Core kökten hazır duruşu kullanır.
        System.Func<float, TekrarKurgu.V[]> AyakOku(PlayerView v)
        {
            var zi = new int[2][]; for (int i = 0; i < 2; i++) { var a = v.Ayak(i == 0); if (a == null) return null; zi[i] = tekrar.ZincirNo(a); if (zi[i].Length == 0 || tekrar.KokNo(v.transform) != zi[i][0]) return null; }
            return t =>
            {
                var r = new TekrarKurgu.V[4];
                for (int i = 0; i < 2; i++)
                {
                    Vector3 y; Quaternion d; if (!tekrar.Dunya(zi[i], t, out y, out d)) return null; Vector3 b = d * v.AyakBurun(i == 0); b.y = 0; b = b.sqrMagnitude > .01f ? b.normalized : Vector3.back;
                    y.y = Mathf.Max(.1f, y.y - .115f); r[i * 2] = K(y); r[i * 2 + 1] = K(y + b * .37f);
                }
                return r;
            };
        }
        static float EkranOran { get { return (float)Mathf.Max(1, Screen.width) / Mathf.Max(1, Screen.height); } }
        static TekrarKurgu.V K(Vector3 v) { return new TekrarKurgu.V(v.x, v.y, v.z); }
        static Vector3 U(TekrarKurgu.V v) { return new Vector3(v.x, v.y, v.z); }
        // İzler (raket yayı, aksesuar izleri): tekrar başlarken ve biterken silinir (figür kayıttaki ilk pozuna sıçrarken uzun
        // çizgi bırakmasın); tekrar boyunca yayım kapalı, bitince eski hâline döner (raket yayını Show her karede kendisi yazar).
        readonly List<KeyValuePair<TrailRenderer, bool>> tekrarIz = new List<KeyValuePair<TrailRenderer, bool>>();
        void IzleriSil(bool basla)
        {
            if (basla)
            {
                tekrarIz.Clear();
                foreach (var v in new Component[] { me, op, shuttle }) if (v != null) foreach (var tr in v.GetComponentsInChildren<TrailRenderer>()) { tekrarIz.Add(new KeyValuePair<TrailRenderer, bool>(tr, tr.emitting)); tr.emitting = false; tr.Clear(); }
            }
            else { foreach (var k in tekrarIz) if (k.Key != null) { k.Key.Clear(); k.Key.emitting = k.Value; } tekrarIz.Clear(); }
        }
        // Dokunuşla geçme (2026-12-25): örtü bir karede tam kapanıyordu (ekran yanıp söner gibi). Artık iki kat hızlı ama akarak kapanır.
        bool tekrarGec; float silmeHiz = 1;
        public void TekrarAtla()
        {
            if (!TekrarAktif || tekrarGec) return; tekrarGec = true; silmeHiz = 2;
            if (silmeT < 0) { silmeT = 0; sfx.TekrarGecis(); } else if (silmeT > 1) silmeT = Mathf.Clamp01(2 - silmeT);
        }
        void TekrarBitir()
        {
            SirtAg.Hiz = 1; SirtAg.Kesme++;
            if (!TekrarAktif) return; tekrarT = -1; tekrarGec = false; if (silmeT < 1) silmeT = 1; CourtView.YakinUc(false);   // geçilince de sahne örtünün altında değişir
            tekrar.SonCanli(); IzleriSil(false); fx.Temizle();
            foreach (var lr in tekrarCizgi) if (lr != null) lr.enabled = true; tekrarCizgi.Clear();
            input.Reset();
        }
        // Görünümlerin yerine (Update): kayıttaki pozu yazar. false: tekrar bitti, canlı görünüm bu kare çizsin.
        bool TekrarOynat(float dt)
        {
            if (!TekrarAktif) return false;
            if (ekran != Ekran.Oyun || match == null || tekrarGec && silmeT >= 1) { TekrarBitir(); return false; }
            if (!paused)
            {   // ekran süresi → kayıt süresi: çekimin o andaki hızı (küçük adımlarla: vuruş donması ve temas eğrisi kare hızından bağımsız)
                tekrarT += dt; int adim = Mathf.Clamp(Mathf.CeilToInt(dt / .004f), 1, 24); float k0 = kayitT; int cek0 = cekimNo;
                for (int i = 0; i < adim; i++)
                {
                    var c = kurgu.cekim[cekimNo]; kayitT = TekrarKurgu.Ilerle(kurgu, c, kayitT, dt / adim);
                    if (kayitT >= c.son) { if (cekimNo + 1 >= kurgu.cekim.Count) { TekrarBitir(); return false; } cekimNo++; if (!kurgu.cekim[cekimNo].devam) kayitT = kurgu.cekim[cekimNo].bas; }   // süren planda artan süre yanmaz: kamera ek yerinde sekmez
                }
                // Efektler tekrarda da doğru anda (2026-12-24): temas ve düşüş kaydın kendi zamanından, her çekimde yeniden; saat ağır çekimin (GameRoot → fx.Tick).
                bool kesme = cekimNo != cek0 && !kurgu.cekim[cekimNo].devam;   // tek planlı sahnede çekim değişir ama görüntü kesilmez: efektler sürer
                if (kesme) { fx.Temizle(); tekrarFx = kayitT > kurgu.tVurus + .02f ? 1 : 0; if (kayitT > kurgu.tDus + .02f) tekrarFx = 2; }
                if (tekrarFx == 0 && kayitT >= kurgu.tVurus) { tekrarFx = 1; int tn = tekrar.KokNo(shuttle.Govde); var ta = tekrar.Konum(tn, kurgu.tVurus); fx.Vurus(ta, tekrar.Konum(tn, kurgu.tVurus + kurgu.donma + .04f) - ta, tekrarAd, tekrarAd == "jump", false, false, true, false, kurgu.donma); }
                if (tekrarFx == 1 && kayitT >= kurgu.tDus && kurgu.dus.y < .3f) { tekrarFx = 2; int tn = tekrar.KokNo(shuttle.Govde); var ta = tekrar.Konum(tn, kurgu.tDus); fx.YereDus(ta, ta - tekrar.Konum(tn, kurgu.tDus - .04f), EfektKume.Sinif(tekrarAd, false, false) >= 3, true); }
                if (kesme) SirtAg.Kesme++; SirtAg.Hiz = dt > 1e-5f && !kesme ? Mathf.Clamp01((kayitT - k0) / dt) : 1;   // pelerin ağır çekimde gövdeyle aynı zamanda akar
                // sesler: temas yalnız ilk çekimde (ikinci çekim aynı anı yeniden gösterir), düşüş bir kez
                if (!tekrarTemas && kayitT >= kurgu.tVurus) { tekrarTemas = true; sfx.TekrarVurus(tekrarAd); }
                if (!tekrarDus && cekimNo > 0 && kayitT >= kurgu.tDus) { tekrarDus = true; if (kurgu.dus.y < .3f) sfx.Floor(false); }
                if (silmeT < 0 && kurgu.sure - tekrarT <= SILME) { silmeT = 0; sfx.TekrarGecis(); }   // çıkış örtmesi tekrarın son anında
            }
            else SirtAg.Hiz = 0;
            tekrar.Uygula(kayitT); return true;
        }
        // Silmenin saati (her kare, Update sonunda): örtme 0→1, sahne değişince 1→2, sonra kapanır.
        void SilmeYurut(float dt)
        {
            if (silmeT < 0) return; if (ekran != Ekran.Oyun) { silmeT = -1; return; } if (paused) return;
            if (silmeT == 1 && (tekrarBekle || TekrarAktif && cekimNo > 0 && kurgu.sure - tekrarT <= SILME)) return;   // tam örtülü bekler: sahne birazdan değişecek
            silmeT = silmeT < 1 ? Mathf.Min(1, silmeT + dt * silmeHiz / SILME) : silmeT + dt * silmeHiz / SILME; if (silmeT >= 2) { silmeT = -1; silmeHiz = 1; }
        }
        // Çekim ışığı (r510): güneş yakın dipten geldiği için kameraya (fileye) dönen yüzler karanlıkta kalıyordu. Yayındaki kamera üstü
        // yumuşak dolgu gibi: kameranın yönünden, 18° yukarıdan, gölgesiz, "önemsiz" ışık (küresel harmonikle, ek çizim geçişi yok).
        // Yalnız tekrar ve sevinç çekimlerinde açık; parlama yapmaz, topu ve zemini az etkiler.
        // Kort dolgusu (2026-12-23): oyunda lambalar tepeden vurduğu için yüz ve boyun, elin üstünden çok koyu kalıyordu (ölçüm: aynı ten,
        // el üstü 142, yanak 89, çene 50). Aynı ışık maç sırasında da yanar, ama daha kısık (DOLGU) ve daha yatık (10°): dik yüzeyler
        // (yüz, boyun, forma) açılır, zemin ve çizgiler neredeyse aynı kalır. Ek çizim geçişi, gölge ve parlama yok.
        public static float DOLGU = .45f; const float DOLGU_ACI = 10;
        Light cekimIsik;
        // yon: bu karenin kamera yönü (2026-12-25: ışık önceki karenin kamerasından geliyordu, her kesmenin ilk karesinde yüz kapkara çıkıyordu; r1061).
        void CekimIsigi(bool acik, float yon)
        {
            bool dolgu = !acik && ekran == Ekran.Oyun && match != null && DOLGU > 0;
            if (!acik && !dolgu) { if (cekimIsik != null && cekimIsik.enabled) cekimIsik.enabled = false; return; }
            if (cekimIsik == null)
            {
                var g = new GameObject("cekim_isik"); g.transform.SetParent(transform, false); cekimIsik = g.AddComponent<Light>(); cekimIsik.type = LightType.Directional;
                cekimIsik.shadows = LightShadows.None; cekimIsik.renderMode = LightRenderMode.ForceVertex; cekimIsik.color = new Color(1, .97f, .92f);
            }
            cekimIsik.enabled = true; cekimIsik.intensity = dolgu ? DOLGU : TekrarAktif ? .55f : .85f; cekimIsik.transform.rotation = Quaternion.Euler(dolgu ? DOLGU_ACI : 18, yon, 0);
        }
        void TekrarKamera(ref Vector3 p, ref Quaternion q, ref float tv, ref float kay, ref bool cekimde)
        {
            if (!TekrarAktif || kurgu == null) return;
            TekrarKurgu.V kp, kb; TekrarKurgu.Kamera(kurgu, kurgu.cekim[cekimNo], kayitT, out kp, out kb, out tv);
            p = U(kp); q = Quaternion.LookRotation(U(kb) - p, Vector3.up); kay = 0; cekimde = true;
        }

        // Tekrarda ayrıntı ekrandaki boya göre (2026-12-25, sinematik sahneler: "sonradan yaptığımız hiçbir geliştirme performansı etkilememeli"):
        // vuruşu yapan ilk çekimde tam ağ; sonra kim ekranda küçükse canlı ralliyle aynı sade ağ. Çekim içinde yalnız ayrıntı artar (yaklaşan
        // rakip), azalmaz: göz önünde gidip gelme yok.
        // Topun peşinden uçarken vuran ve hakemler kamera yanlarından geçer: orada hepsi sade; kadraja henüz girmemiş figür de sade (r1119: arkadaki
        // rakip tam ağla giriyordu, vuruş anındaki kareler canlı rallinin iki katıydı). Tekrar boyunca hakemlerin ve küçük parçaların (göz, ağız, düğme)
        // gölgesi kapalı, rakip ve hakemler köşe başına ışıkta (CourtView.TEKRAR_GOVDE). Hepsi silmenin altında başlar ve biter.
        int sadeCek = -1, sadeMe, sadeOp, sadeH1, sadeH2; bool kadMe, kadOp, kadH1, kadH2, benSakli; int katMe, katOp;
        struct SadeParca { public Renderer r; public UnityEngine.Rendering.ShadowCastingMode golge; public int katman; public PlayerView kim; }
        readonly List<SadeParca> sadeKayit = new List<SadeParca>(); readonly List<Renderer> servisTopu = new List<Renderer>();
        void TekrarSade()
        {
            bool yeni = sadeCek != cekimNo, ucus = cekimNo > 0 && kurgu.cekim[cekimNo].devam; if (sadeCek < 0) SadeHazirla(true); sadeCek = cekimNo;
            if (yeni) { sadeMe = sadeOp = sadeH1 = sadeH2 = 2; kadMe = kadOp = kadH1 = kadH2 = false; }
            sadeMe = cekimNo == 0 ? 0 : ucus ? 2 : SadeSec(me, sadeMe, ref kadMe, 1); sadeOp = SadeSec(op, sadeOp, ref kadOp, 0);
            sadeH1 = ucus ? 2 : SadeSec(hk1, sadeH1, ref kadH1, 1); sadeH2 = ucus ? 2 : SadeSec(hk2, sadeH2, ref kadH2, 1);
            if (me != null) me.Sade(sadeMe); if (op != null) op.Sade(sadeOp); if (hk1 != null) hk1.Sade(sadeH1); if (hk2 != null) hk2.Sade(sadeH2);
            Lamba(me, ref katMe, ucus); Lamba(op, ref katOp, true); BenSakla(ucus && KadrajDisi(me));
            foreach (var r in servisTopu) if (r != null) r.forceRenderingOff = r.transform.lossyScale.sqrMagnitude < 1e-4f;   // servis topu servis dışında sıfır boyda bekler ama yine de çiziliyordu
        }
        int SadeSec(PlayerView v, int simdi, ref bool kadrajda, int enAz) { if (v == null) return 2; kadrajda |= !KadrajDisi(v, -.6f); return kadrajda ? Mathf.Min(simdi, Mathf.Max(enAz, EkranSade(v))) : 2; }
        void SadeHazirla(bool ac)
        {
            if (!ac) { foreach (var k in sadeKayit) if (k.r != null) { k.r.shadowCastingMode = k.golge; k.r.forceRenderingOff = false; k.r.gameObject.layer = k.katman; } sadeKayit.Clear(); servisTopu.Clear(); benSakli = false; return; }
            katMe = katOp = -1;
            // kortun küçük eşyası (hakem sandalyesi, pano, koltuk): lamba konisi orada sönmüş oluyor (kenarı ~3,7 m), ek çizimi boşa gidiyordu
            if (court != null) foreach (var r in court.GetComponentsInChildren<MeshRenderer>(true))
            {
                var b = r.bounds; float boy = b.size.magnitude, dz = Mathf.Max(0, Mathf.Abs(b.center.z) - CourtView.LAMBA_ARA); if (boy > 2.5f || b.center.x * b.center.x + dz * dz < 3.35f * 3.35f) continue;
                sadeKayit.Add(new SadeParca { r = r, golge = r.shadowCastingMode, katman = r.gameObject.layer }); r.gameObject.layer = CourtView.TEKRAR_HAKEM; if (boy < .6f) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            foreach (var v in new[] { me, op, hk1, hk2 })
            {
                if (v == null) continue; bool hakem = v == hk1 || v == hk2;
                foreach (var r in v.GetComponentsInChildren<Renderer>(true))
                {
                    var sk = r as SkinnedMeshRenderer; var mf = sk == null ? r.GetComponent<MeshFilter>() : null; if (sk == null && (mf == null || mf.sharedMesh == null)) continue;
                    float boy = (sk != null ? sk.bounds.size : Vector3.Scale(mf.sharedMesh.bounds.size, r.transform.lossyScale)).magnitude;
                    sadeKayit.Add(new SadeParca { r = r, golge = r.shadowCastingMode, katman = r.gameObject.layer, kim = v }); if (hakem) r.gameObject.layer = CourtView.TEKRAR_HAKEM;
                    if (r.name.StartsWith("Cone__", System.StringComparison.Ordinal) || r.name.StartsWith("Sphere__mantar", System.StringComparison.Ordinal)) servisTopu.Add(r);
                    if (r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.On && (hakem || boy < .26f)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
        }
        // Vuran ilk çekimde tam ışıkta; kamera topun peşine takılınca o da rakip gibi hafif ışığa geçer. Orta lambanın konisinden çıkan o lambasız çizilir.
        void Lamba(PlayerView v, ref int simdi, bool hafif)
        {
            if (v == null) return; var p = v.transform.position; int k = !hafif ? 0 : p.x * p.x + p.z * p.z > 3.7f * 3.7f ? CourtView.TEKRAR_UZAK : CourtView.TEKRAR_GOVDE; if (k == simdi) return; simdi = k;
            foreach (var q in sadeKayit) if (q.kim == v && q.r != null) q.r.gameObject.layer = k == 0 ? q.katman : k;
        }
        // Uçuşta gövdesi kadrajdan çıkan vuran: kenarda yalnız bir kol parçası kalıyordu. Çizilmez, yerdeki gölgesi sürer.
        void BenSakla(bool sakla)
        {
            if (benSakli == sakla) return; benSakli = sakla;
            foreach (var k in sadeKayit)
            {
                if (k.kim != me || k.r == null) continue; bool golge = k.r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off;
                if (golge) k.r.shadowCastingMode = sakla ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : k.golge; else k.r.forceRenderingOff = sakla;
            }
        }
        // Figürün orta çizgisi (kalça ve baş) kadrajın yanından, üstünden ya da altından pay metre dışarıda mı; eksi pay kadraja yaklaşanı da içeride sayar.
        bool KadrajDisi(PlayerView v, float pay = .3f)
        {
            if (v == null) return true; var p = v.transform.position; int d = 0;
            for (int i = 0; i < 3; i++)
            {
                var y = cam.transform.InverseTransformPoint(p + Vector3.up * (.2f + i * .75f)); float ty = 1 / cam.projectionMatrix.m11, tx = 1 / cam.projectionMatrix.m00;
                if (pay < 0 ? y.z < pay || Mathf.Abs(y.x) > Mathf.Max(0, y.z) * tx - pay || Mathf.Abs(y.y) > Mathf.Max(0, y.z) * ty - pay : y.z < .1f || Mathf.Abs(y.x) > y.z * tx + pay) d++;
            }
            return d == 3;
        }
        // figürün boyu / ekran boyu: canlı rallide sen ~.35 (1), rakip ~.15 (2)
        int EkranSade(PlayerView v) { float b = EkranBoy(v); return b < .3f ? 2 : b < .62f ? 1 : 0; }
        float EkranBoy(PlayerView v)
        {
            if (v == null) return 0; Vector3 d = v.transform.position + Vector3.up - cam.transform.position; float z = Vector3.Dot(d, cam.transform.forward); return z < .5f ? d.magnitude < 3 ? 1 : 0 : 1.8f * .5f * cam.projectionMatrix.m11 / z;
        }

        // ---- Sahne (tekrar ve sevinç) akışı, 2026-12-25 (yasin: "kasmadan akıcı ve profesyonel gözükmeli arcade hız hissini de öldürmemeli") ----
        // Sinema: tekrar, silme ve maç sonu sevinci (kart açıldıktan 8 sn sonrasına kadar). Bu sürede Kalite çözünürlük, kenar yumuşatma, gölge ve
        // hedef kare hızını değiştirmez, kare süresi de saymaz: bunlar tam çekim değişirken görüntüyü durdurup sıçratıyordu.
        public bool Sinema { get { var M = match; return TekrarAktif || tekrarBekle || silmeT >= 0 || M != null && M.ogr == null && M.matchDone && (ekran == Ekran.Oyun || ekran == Ekran.Bitti && bittiSure < 8); } }
        // Perde altı ısıtma: yakın uç (tribün, 65 seyirci, duvarlar) ve yakın plan figür malzemeleri ilk kez tam maç sonu kesmesinde çiziliyordu;
        // telefon ilk çizimde doku yükler ve çizim durumlarını kurar. Perde kapalıyken dört kare aynı kameralardan, gerçek boru hattıyla çizilir.
        int isitN; public bool SahneIsiniyor { get { return isitN > 0; } }
        public void SahneIsitBasla() { isitN = ekran == Ekran.Oyun && match != null ? 4 : 0; }
        void SahneIsit(ref Vector3 p, ref Quaternion q, ref float tv, ref float kay, ref bool cekimde)
        {
            if (isitN <= 0) return; if (ekran != Ekran.Oyun || match == null || hud == null || !hud.PerdeKapali) { isitN = 0; CourtView.YakinUc(false); return; }
            TekrarKurgu.V kp, kb; var ben = ZaferAyak(false); kay = 0; CourtView.YakinUc(true); cekimde = true;
            if (isitN > 2) { ZaferKurgu.Kamera(ben, 1, isitN == 4 ? 1 : 2, 1, -1, false, true, .14f, .88f, EkranOran, out kp, out kb, out tv, out kay); p = U(kp); q = Quaternion.LookRotation(U(kb) - p, Vector3.up); }
            else { p = isitN == 2 ? new Vector3(TekrarKurgu.DIP_X, TekrarKurgu.DIP_Y, TekrarKurgu.DIP_Z) : new Vector3(-TekrarKurgu.FILE_X, .95f, TekrarKurgu.FILE_Z); q = Quaternion.LookRotation(new Vector3(0, 1, isitN == 2 ? 3 : -3) - p, Vector3.up); tv = .5f; }
            isitN--;   // sonraki kare ZaferCekimSec yakın ucu kapatır
        }

        // ================= 2. Patron giriş sahnesi =================
        // Tur finali (KariyerVeri.Final), ilk kez: rakip dip çizginin arkasındaki köşeden sahaya hafif koşuyla gelir (PATRON_HIZ),
        // varınca oyunun hazır duruşuna geçer; kamera yayın yerinden kımıldamadan ona bakar (GirisKamera), VS kartı açılır.
        // Aynı final ikinci kez: yürüyüş yok, PATRON_KISA sn kamera + VS kartı. Hareketi azaltta yürüyüş ve kamera yok, kart var.
        // Süre ve kart dokununca geçer (GirisAtla). Yürüyüş yalnız görünüm: Match.op konumu değişmez, maç saati giriş boyunca durur.
        public const float PATRON_KISA = 1.6f, PATRON_HIZ = 2.1f, PATRON_KART = 1.3f;
        float girisSure = GIRIS, yuruSure, yuruPh; bool patronYuru; Vector3 yuruBas, yuruHedef;
        public bool PatronFinal { get; private set; }
        public bool PatronYuruyor { get { return patronYuru && girisT > 0 && girisSure - girisT < yuruSure && op != null && match != null; } }
        public float GirisSure { get { return girisSure; } }
        void PatronKur(bool gordu)
        {
            var M = match; PatronFinal = true; var st = M.stil;
            Portre.Benim(); Portre.RakipMac(st);   // VS kartının portreleri: perde kapalıyken çizilir (Hud karede yalnız hazırını okur)
            patronYuru = !gordu && !Ayar.reduce;
            if (!patronYuru) { girisSure = PATRON_KISA; return; }
            float yan = M.op.x >= Court.MID ? 1 : -1;
            yuruHedef = Kit.W(M.op.x, M.op.y, 0); yuruBas = Kit.W(Mathf.Clamp(M.op.x + yan * 2f, Court.MID - Court.CW * .5f - .4f, Court.MID + Court.CW * .5f + .4f), Court.NET - 7.9f, 0);
            yuruSure = Mathf.Clamp(Vector3.Distance(yuruBas, yuruHedef) / PATRON_HIZ, 1.2f, 2.6f); yuruPh = 0;
            girisSure = yuruSure + PATRON_KART;
        }
        // Rakibin görünümü yürüyüş boyunca (op.Show yerine). Hız son %30'da 2,1 → ~1,3 m/s yavaşlar (iki adımda durur), adım fazı
        // figürün kendi adım boyundan (ayak kaymaz); gövde gidişe döner, son .35 sn'de fileye (180°) döner ki Show'a geçiş dönmesin.
        void PatronYuru(float dt)
        {
            float t = Mathf.Clamp(girisSure - girisT, 0, yuruSure), k = t / yuruSure;
            float u = k < .7f ? k / .7f * .78f : .78f + (1 - Mathf.Pow(1 - (k - .7f) / .3f, 2)) * .22f;   // yolun payı (sonda yavaşlar)
            var pos = Vector3.Lerp(yuruBas, yuruHedef, u); var d = yuruHedef - yuruBas; d.y = 0;
            float hiz = k < .7f ? PATRON_HIZ : PATRON_HIZ * (1 - .4f * (k - .7f) / .3f), boy;
            var ab = match.op.adimBoy; if (ab == null || !ab.TryGetValue("run", out boy) || boy < .05f) boy = .84f;
            if (dt > 0 && !paused) yuruPh = Mathf.Repeat(yuruPh + hiz / boy * dt, 1);
            float gidis = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, don = Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - (yuruSure - .35f)) / .35f));
            op.ShowPoz(pos, Mathf.LerpAngle(gidis, 180, don), "run", yuruPh);
        }
        Vector3 GirisBakis() { return op != null && PatronYuruyor ? op.transform.position + Vector3.up * 1.1f : Kit.W(match.op.x, match.op.y, 1.1f); }

        // ================= 3. Görsel sonuç kartı =================
        // PaylasAn: bu maç sonunda paylaşılacak anın adı (kart çipi); null: Paylaş simgesi yok.
        public string PaylasAn { get; private set; }
        void PaylasAniKur(bool won, Match M)
        {
            PaylasAn = null; if (M == null || M.ogr != null || mod == Mod.Dril || mod == Mod.Bot) return;
            if (mod == Mod.Gunluk) { PaylasAn = L.T("Günün maçı"); return; }
            if (mod == Mod.Online)
            {
                var a = dereceAni; if (a != null && a.tur == LigAniTur.Terfi) PaylasAn = L.T("Terfi") + " · " + LigAdi(a.kupaSonra);
                return;
            }
            if (won && mod == Mod.Normal && M.stil != null && KariyerVeri.Var(M.stil.kariyer) && KariyerVeri.Final(M.stil.kariyer)) { PaylasAn = L.T("Tur şampiyonu"); return; }
            bool ralli = M.maxRally > paylasRalli0 && paylasRalli0 >= 6, smac = (int)M.enHizliSmac > paylasSmac0 && paylasSmac0 > 0;
            if (ralli || smac) PaylasAn = L.T("Yeni rekor");
        }
        static string LigAdi(int kupa)
        {
            var b = Lig.LIGLER[Lig.LigNo(kupa)]; int k = Lig.Kademe(kupa);
            return b.kademe == 1 ? L.T(b.ad) : L.T(b.ad) + " " + (k == 3 ? "III" : k == 2 ? "II" : "I");
        }
        public SonucKarti.Veri PaylasVeri()
        {
            var M = match; if (M == null) return null; bool online = mod == Mod.Online;
            var v = new SonucKarti.Veri { an = PaylasAn, skorBen = M.sc[0], skorRakip = M.sc[1], kazandi = M.sc[0] > M.sc[1], rakip = M.stil };
            v.rakipAd = online ? L.T("Rakip") : M.RakipAd(false);   // online rakip gerçek bir kişi: adı karta yazılmaz
            v.ralliEt = L.T("En uzun ralli"); v.ralliDeger = M.maxRally.ToString();
            if (M.enHizliSmac > 0) { v.smacEt = L.T("En hızlı smaç"); v.smacDeger = L.T("{0} km/s", Mathf.RoundToInt(M.enHizliSmac)); }
            var kb = M.stil != null ? KariyerVeri.Al(M.stil.kariyer) : null;
            v.yer = online ? L.T("Dereceli maç") : mod == Mod.Gunluk && gunluk != null ? L.T("Günün maçı") + " · " + L.T(gunluk.deg.ad) : kb != null && mod == Mod.Normal ? L.T(kb.yer) : L.T("Hızlı maç");
            return v;
        }
        public bool PaylasHazirlaniyor { get { return SonucKarti.Calisiyor; } }
        public void SonucPaylas()
        {
            var M = match; var v = PaylasVeri(); if (v == null || SonucKarti.Calisiyor) return;
            string m = v.kazandi ? L.T("Birdie Smash · {0}–{1} kazandım, en uzun ralli {2}.", M.sc[0], M.sc[1], M.maxRally) : L.T("Birdie Smash · {0}–{1}, en uzun ralli {2}.", M.sc[0], M.sc[1], M.maxRally);
            if (mod == Mod.Gunluk) m = L.T(v.kazandi ? "Birdie Smash · Günün maçını {0}–{1} kazandım, en uzun ralli {2}." : "Birdie Smash · Günün maçı: {0}–{1}, en uzun ralli {2}.", M.sc[0], M.sc[1], M.maxRally);
            m += "\n" + L.T("Sen kaç alırsın?");
            string yol = System.IO.Path.Combine(Application.temporaryCachePath, "birdie_smash_sonuc.png");
            StartCoroutine(SonucKarti.Ciz(v, yol, y => { if (y != null) Yerel.PaylasGorsel(y, m); else Yerel.Paylas(m); }));
        }
    }
}
