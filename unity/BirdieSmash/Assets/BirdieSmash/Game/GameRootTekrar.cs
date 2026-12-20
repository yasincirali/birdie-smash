// GameRoot'un 20 Aralık 2026 eklemeleri (öneri belgesi #4, #9, #11; yasin "Hepsine başla"). Ayrı dosya: GameRoot.cs aynı gün
// başka işlerde de değişiyor; orada yalnız bağlantı satırları var (MacKur, Update, OnEvent, kamera zinciri, GirisKur, EndMatch).
//  1. Anlık tekrar (Game/AnlikTekrar): smaçla aldığın ya da 12+ vuruşluk kazandığın sayıdan sonra, sevinç bitince 2-3 sn yandan
//     ağır çekim; dokununca geçer. Online'da yok (oyun duraklamaz; maç sonu tekrarı da yok: yasin "Önerilerin gibi ilerle").
//  2. Patron giriş sahnesi: tur finalinde rakip sahaya yürüyerek gelir, VS kartı ve imza vuruşunun adı (Hud.PatronVsKart);
//     ikinci kez aynı finalde kısa sürüm (yürüyüş yok), dokununca geçer. Gerçek badminton duruşu: yürüyüş "run" klibiyle hafif
//     koşu, varışta oyunun kendi hazır duruşu (Show), raket hep sağ elde (aynalama yok).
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
        //  - Tetik: son top senin smacın (smaç/sıçrayarak/file önü kill uçuşu) ya da ralli ≥ TEKRAR_RALLI vuruş.
        //  - Maçta en çok TEKRAR_MAC kez; smaç tekrarları arasında en az TEKRAR_ARA sayı (her smaçta durmasın, ritim bozulmasın).
        //    Uzun ralli seyrek olduğu için ara kuralı ona uygulanmaz (tavan yine geçerli).
        //  - Maçı bitiren sayıda yok (zafer anı ve kamerası var), antrenman, görev, öğretici maç ve online'da yok, Hareketi azaltta yok
        //    (ağır çekim + kamera kesmesi hareket kuralına girer).
        //  - Zamanlama: sayı arasının sonunda (sevinç bitince, servis kurulmadan .12 sn önce) başlar; maç saati tekrar boyunca durur,
        //    bitince kalan .12 sn akar ve servis kurulur. Süre uzar ama yalnız tekrarın kendisi kadar (≤ ~3,2 sn).
        //  - Pencere: senin son vuruşundan TEKRAR_ONCE önce başlar, sayıdan TEKRAR_SONRA sonra (ya da vuruştan 1 sn sonra) biter;
        //    0,55x oynar. Kamera: oyuncunun kort ortası tarafından, yan-ön 78°, 12° yukarıdan, ayaktan raket ucuna (yan çizgi
        //    panolarının arkasından bakmaz, ayaklar kesilmez), oyuncuyu yumuşak izler.
        //  - Parlama ve ışık patlaması yok (yasin 19 Ara kuralı): yalnız iki ince mürekkep şerit, köşede "TEKRAR" ve "Geçmek için dokun".
        public const int TEKRAR_RALLI = 12, TEKRAR_MAC = 3, TEKRAR_ARA = 3;
        public const float TEKRAR_HIZ = .55f;
        const float TEKRAR_ONCE = .75f, TEKRAR_SONRA = .3f, TEKRAR_VURUS_SONRA = 1f;
        readonly AnlikTekrar tekrar = new AnlikTekrar();
        bool tekrarBekle, tekrarKamVar; float tekrarVurusT = -1, tekrarSayiT = -1, tekrarT = -1, tekrarBas, tekrarSon, tekrarYon; int tekrarSay, tekrarSonSayi = -99;
        Vector3 tekrarOdak; readonly List<LineRenderer> tekrarCizgi = new List<LineRenderer>();
        public bool TekrarAktif { get { return tekrarT >= 0; } }
        public int TekrarNeden { get; private set; }   // 1 smaç, 2 uzun ralli
        public int TekrarRalli { get; private set; }
        public float TekrarIlerleme { get { return TekrarAktif && tekrarSon > tekrarBas ? Mathf.Clamp01(tekrarT / (tekrarSon - tekrarBas)) : 0; } }
        public static bool TekrarZorla;   // yalnız ekran turu: ilk kazandığın sayıda tetikle (EkranTuruTekrar)
        int paylasRalli0, paylasSmac0;     // maç başındaki rekorlar (görsel kart "Yeni rekor" anı)

        void TekrarMacBasi()
        {
            tekrarBekle = false; tekrarT = -1; tekrarSay = 0; tekrarSonSayi = -99; tekrarVurusT = -1; tekrarSayiT = -1;
            if (me != null && op != null && shuttle != null) tekrar.Kur(me.transform, op.transform, shuttle.transform);
            paylasRalli0 = Ayar.bestRally; paylasSmac0 = PlayerPrefs.GetInt("tuytop_smac_rekor", 0); PaylasAn = null;
        }
        bool TekrarKayitta { get { var M = match; return ekran == Ekran.Oyun && !paused && geriT <= 0 && girisT <= 0 && M != null && M.ogr == null && mod != Mod.Online && mod != Mod.Dril && !M.ilk && !Ayar.reduce && !TekrarAktif; } }
        void TekrarKaydet(float dt)
        {
            if (!TekrarKayitta || me == null || op == null || shuttle == null) return;
            if (!tekrar.Gecerli(me.transform, op.transform, shuttle.transform)) { tekrar.Kur(me.transform, op.transform, shuttle.transform); tekrarVurusT = -1; }
            tekrar.Kaydet(dt);
        }
        void TekrarVurus(GameEvent e) { if (e.who == "me" && !e.serve && TekrarKayitta) tekrarVurusT = tekrar.Saat; }
        void TekrarSayi(GameEvent e)
        {
            var M = match; if (M == null || e.who != "me" || M.matchDone || !TekrarKayitta) return;
            if (EkranTuru.Acik && !TekrarZorla) return;   // ekran turlarının kareleri (HUD, saha, video) kendiliğinden tekrara düşmesin
            var s = M.s; bool smac = s != null && s.from == "me" && (s.type == "smash" || s.type == "jump");
            bool uzun = e.k >= TEKRAR_RALLI; int sayiNo = M.sc[0] + M.sc[1];
            if (!TekrarZorla)
            {
                if (!smac && !uzun) return;
                if (tekrarSay >= TEKRAR_MAC) return;
                if (!uzun && sayiNo - tekrarSonSayi < TEKRAR_ARA) return;
            }
            if (tekrarVurusT < 0 || tekrar.Saat - tekrarVurusT > 2.2f) return;   // son vuruşun tamponda değil
            tekrarBekle = true; TekrarNeden = smac ? 1 : 2; TekrarRalli = (int)e.k; tekrarSayiT = tekrar.Saat; tekrarSonSayi = sayiNo;
        }
        // Update'te, maç ilerlemeden önce: sayı arası bitmek üzereyse tekrar başlar (maç saati o kare durur).
        void TekrarBaslatKontrol()
        {
            if (!tekrarBekle || TekrarAktif) return; var M = match;
            if (M == null || ekran != Ekran.Oyun || !M.between || M.matchDone) { tekrarBekle = false; return; }
            if (M.betweenT > .12f) return;
            tekrarBekle = false;
            float son = Mathf.Min(tekrarSayiT + TEKRAR_SONRA, tekrarVurusT + TEKRAR_VURUS_SONRA, tekrar.Son), bas = Mathf.Max(tekrar.Ilk, tekrarVurusT - TEKRAR_ONCE);
            if (son - bas < .5f) return;
            tekrarBas = bas; tekrarSon = son; tekrarT = 0; tekrarSay++; tekrarKamVar = false;
            IzleriSil(true); tekrarCizgi.Clear();
            foreach (var lr in shuttle.GetComponentsInChildren<LineRenderer>()) if (lr.enabled) { lr.enabled = false; tekrarCizgi.Add(lr); }
            fx.Temizle(); sfx.Tik(520); Yerel.Hap("tick");
            tekrar.Uygula(tekrarBas);
        }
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
        public void TekrarAtla() { if (TekrarAktif) TekrarBitir(); }
        void TekrarBitir()
        {
            if (!TekrarAktif) return; tekrarT = -1;
            tekrar.SonCanli(); IzleriSil(false);
            foreach (var lr in tekrarCizgi) if (lr != null) lr.enabled = true; tekrarCizgi.Clear();
            input.Reset();
        }
        // Görünümlerin yerine (Update): kayıttaki pozu yazar. false: tekrar bitti, canlı görünüm bu kare çizsin.
        bool TekrarOynat(float dt)
        {
            if (!TekrarAktif) return false;
            if (ekran != Ekran.Oyun || match == null) { TekrarBitir(); return false; }
            if (!paused) tekrarT += dt * TEKRAR_HIZ;
            float t = tekrarBas + tekrarT; if (t >= tekrarSon) { TekrarBitir(); return false; }
            tekrar.Uygula(t); return true;
        }
        void TekrarKamera(float dt, ref Vector3 p, ref Quaternion q, ref float tv)
        {
            if (!TekrarAktif || me == null) return;
            var w = me.transform.position; var odak = new Vector3(w.x, .95f + Mathf.Max(0, w.y) * .5f, w.z);
            if (!tekrarKamVar) { tekrarKamVar = true; tekrarOdak = odak; tekrarYon = w.x >= 0 ? -1 : 1; }   // kort ortası tarafından (dünya x 0 = orta çizgi)
            tekrarOdak = Vector3.Lerp(tekrarOdak, odak, 1 - Mathf.Exp(-dt * 5));
            // r460: 5,6 m ve 21° yarım açıda figür ekranı dolduruyordu (dikey ekranda yatay görüş ~1,9 m), fileye yakın oyuncuda
            // kamera file düzlemini geçip ağın arkasından bakıyordu. Şimdi 6,8 m, 22° yarım açı, 18° yukarıdan (tavan yerine kort
            // zemini ve ayak gölgesi); neredeyse tam yandan (yön 80°) ve kamera hep kendi yarı sahamızda (dünya z ≤ −0,7).
            const float ACI = 80 * Mathf.Deg2Rad, YUKSEK = 18 * Mathf.Deg2Rad, UZAK = 6.8f;
            var yon = new Vector3(tekrarYon * Mathf.Sin(ACI), 0, Mathf.Cos(ACI));   // + z: fileye doğru (oyuncunun önü)
            p = tekrarOdak + yon * UZAK + Vector3.up * (UZAK * Mathf.Tan(YUKSEK)); p.z = Mathf.Min(p.z, -.7f);
            q = Quaternion.LookRotation(tekrarOdak - p, Vector3.up); tv = Mathf.Tan(22 * Mathf.Deg2Rad);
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
            Portre.Benim(); Portre.Rakip(st);   // VS kartının portreleri: perde kapalıyken çizilir (Hud karede yalnız hazırını okur)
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
