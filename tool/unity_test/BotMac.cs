// Unity'siz doğrulama: Core'u mono ile derleyip bot maçları koşar.
//   mcs -out:/tmp/botmac.exe tool/unity_test/BotMac.cs unity/BirdieSmash/Assets/BirdieSmash/Core/*.cs && mono /tmp/botmac.exe
// Kontroller (2026-10-24, HTML fb1b245 kuralları): maçlar biter, skor kurala uyar (5/11/21; 7/15/30 tavan), üç servis
// türü de atılır, iki oyuncunun nefesi düşer ve dolar, sayı arası 0,7 sn (rekorda 1,3), hazırlıkta temas karesi temastan
// önce gösterilmez, sıçrayarak smaç temasta tepede, hamlede gövde yatmaz, ilk açılış antrenmanı 3 adım + 5 sayılık maç,
// kariyer düğme etiketi, NaN yok.
// 2026-10-27 oyun incelemesi (OyunIncelemesi()): Hızlı maç rakibi oyuncunun sıradaki kariyer basamağının g'sinde
// (KariyerVeri.Serbest; ilk açılışın ilk maçı da), Usta yolu dışındaki Usta maçında rakip g × usta.carpan (Match.UstaGucu),
// Kolay ve Usta yolu dokunulmaz; denge kapısı: botla (pHit .07) Tur 1 ilk basamağı ≥ %70, Tur 1 Usta (Usta botu) ≥ %20.
// 2026-10-25: HTML → Unity ilerleme devri (Core/Devir: bir kez, bayrak, normalize), maç sonu özeti (Core/Ozet: öncelik
// sırası, ipucu), mağaza puanı koşulu, boşta duruşun nefese bağlı hızı.
// 2026-10-24 tam geçiş: ekipman çarpanları HTML gsHesap ile aynı (node ile ölçülen değerler), ağır raket smacı gerçekten
// hızlandırır, görev olayı gelir, tam antrenman 15 adım (iki bilgi + antrenör çağrısı) ve ödül yuvarlaması HTML gibi.
// 2026-10-26 kariyer haritası ve imza vuruşları (adım 2–3): veri tek kaynak (tool/veri = Resources/veri), Tur 1 eski altı
// basamakla birebir, yıldız kuralları ve kayıt taşıması (Core/Ilerleme), basamağın sabit görevi, imza vuruşu: yalnız
// patronda, maçta ≤ 4, aralarında ≥ 4 sayı, hazırlık ≥ 0,4 sn (Kolay 0,6), her imza görülür ve cevaplanabilir.
// 2026-10-26 ekipman v2 ve karakter (adım 4 ve 6): forma kumaş/renk ayrımı ve eski kayıt taşıması, açılış seviyeleri ve
// Tüy ile model alma, Sv 10'da her raket/kordaj/grip modelinin artısı ve eksisi kalır, 5 çubuk (nötr 50), tarz kuralları
// (Dengeli etkisiz, her tarzın artısı ve eksisi, etki ≤ %20, seviye kapısı), unvanlar, ad/tarz/unvan kaydı.
// 2026-10-26 karakter tasarımı: tip ve saç biçimi yalnız görünüş (güç alanı yok, GearStats değişmez), fiyat/seviye kapısı
// (Tüy seviyeyi aşmaz), başta 1–2 tip ücretsiz, garip saçlar pahalı, alınan geri alınmaz, seçili öğe korunur (taşıma);
// ayakkabı 7. model yuvası: çubuk toplamı nötr (±1), her modelin artısı ve eksisi, Klasik kort nötr = eski fizik birebir,
// eski tuytop_gear (ayakkabısız) Klasik kort; rakiplerin görünüş verisi geçerli kimliklerden.
// 2026-10-26 aldatıcı vuruşlar (Core/Aldatma, Aldatmalar()): her vuruş seviyesinin altında, ekipmansız, kötü konumda ve
// uzanırken reddedilir, üç kapı tutunca kabul; etki uygulanır ve üst tur rakibinde küçülür; marjinal konumda kötü vuruş ve
// dışarı/file artar; jest okuma (tutma, V, yay yönü); görev havuzu; rakip aldatması Tur 3+/Usta, sıklık ve hazırlık sınırı.
// 2026-10-26 vuruş anı ağır çekimi (Pencereler()): hız tek karede değil ~0,12 sn'de iner, ~0,15 sn'de çıkar; taban
// Kolay .45 / Usta .6, Odak bandı aynı oranla; Hareketi azalt zaman çarpanını değiştirmez.
// 2026-10-27 fizik turu (FizikOlcumleri(), Pencereler() ek): uçuş gerçek tüy topla tutarlı (son hız 6,5–6,9 m/s, hız
// mesafeyle e^(−x/4,6) düşer, clear Tartaglia biçimi: iniş çıkışın ≥ 1,6 katı, düşüş ≥ 75°, arka çizgiye 1 m'den yakın;
// smaç inişte çıkışın %25'inden yavaş; drop ve file vuruşu kısa servis çizgisinin önüne), rakibin slice'ı (çevirme)
// kendi sürüklenmesiyle nişanlanır ve fileye gitmez; ağır çekim rampası pencereden önce biter, vuruşla kapanan pencere
// PENCERE_VURUS_OUT'ta çıkar (smaç ilk 0,1 sn'de gerçek hızının ≥ %90'ında görünür).
// 2026-10-27 yüksek top kadrajı (Kadrajlar(), Core/Kadraj): bot uçuşları 7 ekran × 3 açıda izdüşülür; takip topu skor
// kutusunun üstünde/ekran dışında bırakan kareleri azaltmalı, eğim ≤ tavan, açısal hız ≤ 30°/s, hareketi azaltta eğim 0,
// eğim geçmişe bağlı değil (aynı uçuş iki takipte aynı), tepesi görünmeyen yüksek uçuşta ekran dışı işareti çıkar.
// 2026-12-27 geç okuma (GecOkumalar(), Core/Okuma): kapalıyken birebir eski okuma, açıkken rehberin her gösterimi tutar, bekleme kuralları.
// Çalıştırma: depo kökünden (KariyerVeri tool/veri'yi çalışma klasöründen yukarı arar).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BirdieSmash.Core;

static class BotMac
{
    static int fails = 0;
    static float smacHizMax;
    static void Fail(string m) { Console.WriteLine("HATA: " + m); fails++; }
    // BSA1 hazır ağının tur baytı (0 baş, 1 sırt, 2 kol, 3 bel, 4 ayak); dosya yoksa -1.
    static int AksTur(string id) { var p = "unity/BirdieSmash/Assets/Resources/karakter/aks/" + id + ".bytes"; if (!System.IO.File.Exists(p)) return -1; var b = System.IO.File.ReadAllBytes(p); return b.Length > 4 && b[0] == (byte)'B' ? b[4] : -1; }
    static readonly Random rng = new Random(7);

    // insan benzeri bot: servis türünü rastgele seçer, pencere açıkken çoğu orta, bazen sert/yavaş kaydırır
    static void Bot(Match M, float dt, double pHit = .12, Random z = null)
    {
        z = z ?? rng;
        if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && z.NextDouble() < .05)
        {
            double u = z.NextDouble();
            if (u < .45) M.SwipeServe((float)(z.NextDouble() * 80 - 40), -60, .6f);          // yavaş = kısa
            else if (u < .7) M.SwipeServe((float)(z.NextDouble() * 40 - 20), -70, 1.6f);     // kısa ve sert = flick
            else M.SwipeServe((float)(z.NextDouble() * 160 - 80), -200, 1.8f);               // uzun ve hızlı = yüksek
        }
        Reach R;
        if (M.ReachInfo(out R) && z.NextDouble() < pHit)
        {
            double k = z.NextDouble(); float sp = k < .2 ? .5f : k < .65 ? 1.2f : 2.2f;
            M.SwipeShot(new SwipeInput { dx = (float)(z.NextDouble() * 200 - 100), dy = z.NextDouble() < .08 ? 120 : -(float)(80 + z.NextDouble() * 220), speed = sp, R = 40, dist = (float)(z.NextDouble() * 60), side = z.NextDouble() < .5 ? -1 : 1, curved = z.NextDouble() < .1 });
        }
        if (z.NextDouble() < .02) M.OnTouchDown();
    }

    // Kişiye göre kaydırma hızı (2026-12-13): çarpan yok (hizK 1) iken ShotPlan eskisiyle birebir; çarpan ham hızı böler,
    // eşikleri değil (yavaş parmağın 1,4'ü k .75 ile smaç, hızlı parmağın 1,0'ı k 1,4 ile drop). Hesap: az örnek ve ayrışmayan
    // ölçü sonuç vermez, uygun aralıkta yavaş medyan drop'a hızlı medyan smaça düşer, aralık boşken smaç tutar, sınırlar.
    // Temel derste ölçüm: kısa ders (3 adım) yavaş servis + hızlı smaçla bitince hizSonuc yazılır; görevde (Dril) ölçüm yok.
    // 2026-12-17 (yasin: "turlar 7 sayı üzerinden finaller 15 sayı üzerinden olsun, tüm önerilerini uygula"; Core/Mola):
    // mola maçın ortasında bir kez (21 → 11, 15 → 8, 11 → 6, 7 → 4; 5 sayıda yok), ~4 sn, dokununca geçilir; rakibin taktiği
    // bir kez değişir (mola ya da 3 sayı geride), ağırlıklar toplamı 1, kaynak tarz değişmez; uzun ralli (> 10 vuruş) Tüy'ü
    // kazanılan ralli başına +2, maçta en çok 5; yarım maç kaydı mola, taktik ve ralli sayısını taşır; kritik sayı yazısı.
    // 2026-12-20 üç file vuruşu (Core/FileVurus; yasin: "spinsiz net drop da yapılabilmeli ... üç ayrı file vuruşu olsun, rakibin
    // de vuruş çeşitliliği artar"). Kurallar: tür kararı (kavis spin, yana hedef çapraz, gerisi düz), klip eşlemesi ve klipsiz
    // modelde geri düşüş, online paketi (yeni alanlar paketin sonunda; eski paket okunur), maçta: düz file spinsizdir (takla yok),
    // rakibin spin file'ı taklada alınınca oyuncu tam orta vuramaz, oyuncunun spin file'ı taklada alınan rakibi daha çok hataya ve
    // kaldırmaya iter, spin dönüşü bandın üstüne kaldırır (risk), rakip üç vuruşu da kullanır.
    // 2026-12-20 vuruş ustalığı (Core/Ustalik; yasin "Hepsine başla", öneri belgesi #1). Kurallar: çizgi kararı (file önü drop Drop
    // sayılmaz, spin file Slice sayılmaz, backhand ayrıca), kademe eşikleri artan ve altın eşiği karakter.json unvanıyla aynı,
    // sayaç yalnız artar ve kayda yazılır (eski kayıt 0 okur), altın unvanı Sayac'tan kazanılır, maçta yalnız oyuncunun
    // temasları ve tam ortası sayılır (tam ≤ temas), güç yok (ustalık GearStats'a girmez: aynı tohumla maç birebir), en çok
    // kullanılan vuruş ayrık çizgilerden (Slice/Backhand kıyas dışı) ve en az ENCOK_EN_AZ temastan sonra.
    static void Ustaliklar()
    {
        var a = new int[Ustalik.KUL_N];
        Ustalik.Isaretle(a, "drop", false, false, null); if (a[0] != 1) Fail("ustalık: arka saha drop Drop sayılmadı");
        a = new int[Ustalik.KUL_N]; Ustalik.Isaretle(a, "drop", true, true, "spin"); if (a[8] != 1 || a[0] != 0 || a[2] != 0 || a[5] != 1) Fail("ustalık: backhand spin file yalnız Spin file + Backhand");
        a = new int[Ustalik.KUL_N]; Ustalik.Isaretle(a, "drop", false, false, "capraz"); if (a[7] != 1 || a[0] != 0) Fail("ustalık: çapraz file");
        a = new int[Ustalik.KUL_N]; Ustalik.Isaretle(a, "drop", false, false, "duz"); if (a[6] != 1) Fail("ustalık: file dibi");
        a = new int[Ustalik.KUL_N]; Ustalik.Isaretle(a, "clear", false, true, null); if (a[2] != 1 || a[9] != 1) Fail("ustalık: slice clear");
        a = new int[Ustalik.KUL_N]; Ustalik.Isaretle(a, "jump", false, false, null); Ustalik.Isaretle(a, "smash", false, false, null); if (a[4] != 2) Fail("ustalık: sıçrayarak smaç Smaç");
        a = new int[Ustalik.KUL_N]; Ustalik.Isaretle(a, "kill", false, false, null); Ustalik.Isaretle(a, "drive", false, false, null); Ustalik.Isaretle(a, "push", false, false, null); Ustalik.Isaretle(a, "block", false, false, null); Ustalik.Isaretle(a, "lift", false, false, null);
        if (a[3] != 1 || a[1] != 1 || a[10] != 1 || a[11] != 1 || a[9] != 1) Fail("ustalık: kill/drive/push/blok/lift");
        var kisa = new int[Ustalik.N]; Ustalik.Isaretle(kisa, "block", false, false, null); foreach (var x in kisa) if (x != 0) Fail("ustalık: kısa dizide kullanım çizgisi taşmamalı");
        for (int i = 0; i < Ustalik.N; i++)
        {
            var e = Ustalik.ESIK[i]; if (e.Length != Ustalik.KADEME || e[0] <= 0 || e[1] <= e[0] || e[2] <= e[1]) Fail("ustalık eşiği artan değil: " + Ustalik.ID[i]);
            if (Ustalik.Kademe(i, e[0] - 1) != 0 || Ustalik.Kademe(i, e[0]) != 1 || Ustalik.Kademe(i, e[1]) != 2 || Ustalik.Kademe(i, e[2] + 5) != 3) Fail("ustalık kademe: " + Ustalik.ID[i]);
            if (Ustalik.SonrakiEsik(i, 0) != e[0] || Ustalik.SonrakiEsik(i, e[2]) != 0 || Math.Abs(Ustalik.Oran(i, e[0]) ) > 1e-4f || Ustalik.Oran(i, e[2]) != 1) Fail("ustalık sonraki eşik/oran: " + Ustalik.ID[i]);
            var u = Ustalik.Unvan(i); if (u == null) { Fail("ustalık altın unvanı yok: " + Ustalik.ID[i]); continue; }
            if (u.esik != e[2] || u.kademe != null || !Ustalik.UnvanMi(u)) Fail("ustalık unvan eşiği altınla aynı olmalı: " + u.id);
        }
        // sayaç ve kayıt
        var p = new Ilerleme(); if (p.UstalikSay(0) != 0 || p.VurusKul(9) != 0 || p.Sayac("ust_drop") != 0) Fail("ustalık: boş kayıt 0 okumalı");
        var t = new int[Ustalik.N]; var k = new int[Ustalik.KUL_N]; t[0] = 390; k[0] = 500; k[9] = 900;
        p.UstalikIsle(t, k); t[0] = 15; p.UstalikIsle(t, null);
        var q = Ilerleme.Oku(p.Yaz(), 0, false);
        if (q.UstalikSay(0) != 405 || q.VurusKul(0) != 500 || q.VurusKul(9) != 900 || q.Sayac("ust_drop") != 405 || q.Sayac("ust_clear") != 0) Fail("ustalık sayaçları kayda yazılmıyor");
        var du = Ustalik.Unvan(0); if (!Karakter.Kazanildi(du, q, 1, 0) || Karakter.Kazanildi(Ustalik.Unvan(1), q, 1, 0)) Fail("ustalık: altın unvanı sayaçtan kazanılmalı");
        { int ui = Array.IndexOf(Karakter.Unvanlar, du), ti = Array.FindIndex(Karakter.Unvanlar, x => x.tur >= 0); if (ui < 0 || ti < 0 || ui > ti) Fail("ustalık unvanları kariyer unvanlarından önce durmalı (seçilmeyince gösterilen kariyer unvanı)"); }
        var y = Ustalik.Yeni(new int[Ustalik.N], i => q.UstalikSay(i)); if (y.Count != 1 || y[0][0] != 0 || y[0][1] != 3) Fail("ustalık: yeni kademe listesi");
        int pay, top; int en = Ustalik.EnCok(i => q.VurusKul(i), out pay, out top); if (en != 9 || pay != 900 || top != 1400) Fail("ustalık: en çok vuruş clear olmalı " + en + " " + pay + "/" + top);
        var az = new Ilerleme(); var k2 = new int[Ustalik.KUL_N]; k2[0] = Ustalik.ENCOK_EN_AZ - 1; az.UstalikIsle(null, k2); if (Ustalik.EnCok(i => az.VurusKul(i), out pay, out top) != -1) Fail("ustalık: az temasta en çok yok");
        // maçta: yalnız oyuncu, tam ≤ temas, güç yok (aynı tohum iki kez aynı skor; ustalık sayacı maç içi hesaba girmez)
        int[] skor = null; int temas = 0;
        for (int tekrar = 0; tekrar < 2; tekrar++)
        {
            var R = new Random(3); var M = new Match(777, new MatchOptions { easy = true, target = 11 }); int g = 0;
            while (!M.over && g++ < 60 * 60 * 40)
            {
                if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && R.NextDouble() < .05) M.SwipeServe(0, -60, .6f);
                Reach I; if (M.s != null && M.s.from == "op" && M.ReachInfo(out I) && R.NextDouble() < .15) { double kk = R.NextDouble(); M.SwipeShot(new SwipeInput { dx = (float)(R.NextDouble() * 200 - 100), dy = -150, speed = kk < .4 ? .5f : kk < .7 ? 1.2f : 2.2f, R = 40, dist = 10, side = 1, curved = R.NextDouble() < .2 }); }
                M.Update(1f / 60f);
            }
            int st = 0, sk = 0; for (int i = 0; i < Ustalik.N; i++) { if (M.ustTam[i] > M.ustKul[i]) Fail("ustalık: tam orta temastan çok " + Ustalik.ID[i]); }
            for (int i = 0; i < Ustalik.KUL_N; i++) if (i != 2 && i != 5) sk += M.ustKul[i];
            for (int i = 0; i < Ustalik.N; i++) st += M.ustTam[i];
            if (sk == 0 || st == 0) Fail("ustalık: maçta temas/tam orta sayılmadı");
            if (tekrar == 0) { skor = new[] { M.sc[0], M.sc[1] }; temas = sk; } else if (skor[0] != M.sc[0] || skor[1] != M.sc[1] || temas != sk) Fail("ustalık: aynı tohumla maç değişti");
        }
    }

    static void FileVuruslari()
    {
        if (Match.FileTur(true, 3, 3) != "spin" || Match.FileTur(false, 3, 3.4f) != "duz" || Match.FileTur(false, 3, 4.8f) != "capraz") Fail("file türü kararı");
        if (Math.Abs(Match.SpinMiktar(0) - Match.SPIN_MIN) > 1e-4f || Match.SpinMiktar(.75f) < .999f || Match.SpinMiktar(2) > 1) Fail("spin miktarı sınırı");
        if (Match.SpinYon(-1) != 1 || Match.SpinYon(1) != -1) Fail("fırça yönü");
        if (Match.FileKlip("net", "duz", 1) != "net" || Match.FileKlip("bh_net", "duz", 1) != "bh_net") Fail("düz file klibi");
        if (Match.FileKlip("net", "spin", 1) != "net_spin" || Match.FileKlip("net", "spin", -1) != "net_spin_sag") Fail("forehand spin klibi");
        if (Match.FileKlip("bh_net", "spin", -1) != "bh_net_spin" || Match.FileKlip("bh_net", "spin", 1) != "bh_net_spin_sol") Fail("backhand spin klibi");
        if (Match.FileKlip("net", "capraz", 1) != "net_capraz" || Match.FileKlip("bh_net", "capraz", 1) != "bh_net_capraz") Fail("çapraz file klibi");
        if (Match.FileKlip("drive", "spin", 1) != "drive") Fail("file klibi olmayan vuruş değişmemeli");
        if (Math.Abs(Match.SpinKaldir(1, "good") - Match.SPIN_KALDIR) > 1e-4f || Match.SpinKaldir(1, "perfect") >= Match.SpinKaldir(1, "good") || Match.SpinKaldir(0, "good") != 0) Fail("spin kaldırma riski");
        // online paket
        var pk = new UzakPaket { tur = PaketTur.Vurus, sira = 5, tip = "drop", vurus = "drop", q = "good", fileTur = "spin", spin = .6f, spinYon = -1, titre = 77 };
        var ok = UzakPaket.Oku(pk.Yaz()); if (ok == null || ok.fileTur != "spin" || Math.Abs(ok.spin - .6f) > .01f || ok.spinYon != -1 || ok.titre != 77) Fail("online paket file alanları");
        var esk = pk.Yaz(); var kisa = new byte[esk.Length - (1 + 4 + 1 + 1 + 1)]; Array.Copy(esk, kisa, kisa.Length);   // eski sürümün paketi (alan yok)
        var eo = UzakPaket.Oku(kisa); if (eo == null || eo.fileTur != null || eo.q != "good") Fail("eski online paketi okunmadı");
        // maç: file önündeki baş altı toplara bot yarı yarıya kavisli yavaş kaydırır
        var R = new Random(11); int duzTakla = 0, ben = 0, benTam = 0, benTakla = 0, benTaklaTam = 0, n = 0;
        var kayma = new Dictionary<string, List<float>> { { "duz", new List<float>() }, { "spin", new List<float>() }, { "ters", new List<float>() }, { "x", new List<float>() } }; var izle = new Dictionary<Shuttle, float[]>(); int bantIci = 0;
        var pay = new Dictionary<string, List<float>> { { "duz", new List<float>() }, { "spin", new List<float>() }, { "capraz", new List<float>() } };
        int opT = 0, opTK = 0, opTL = 0, opDuz = 0, opSpin = 0, opCap = 0, opFile = 0, fileFault = 0, spinFault = 0, spinN = 0, duzN = 0;
        for (int m = 0; m < 30; m++)
        {
            var M = new Match(900 + m, new MatchOptions { easy = m % 3 != 0, target = 11, stil = m % 2 == 0 ? Match.STIL["file"] : null }); int g = 0;
            while (!M.over && g++ < 60 * 60 * 40)
            {
                Reach I;
                if (M.s != null && M.s.from == "op" && M.ReachInfo(out I) && R.NextDouble() < .15)
                {
                    bool onu = Math.Abs(M.s.y - Court.NET) < Match.FILE_BOLGE && M.s.z < 2;
                    bool takla = Match.Taklada(M.s); var once = M.s; bool spinli = onu && R.NextDouble() < .5;
                    float dx = (float)(R.NextDouble() * 160 - 80);
                    var sw = onu ? new SwipeInput { dx = dx, dy = -90, speed = (float)(.2 + R.NextDouble() * .5), R = 40, dist = (float)(R.NextDouble() * 30), curved = spinli, kavis = spinli ? (R.NextDouble() < .5 ? -1 : 1) : 0 }
                                 : new SwipeInput { dx = dx, dy = -(float)(80 + R.NextDouble() * 220), speed = R.NextDouble() < .5 ? 1.2f : 2.1f, R = 40, dist = (float)(R.NextDouble() * 60) };
                    if (M.SwipeShot(sw))
                    {
                        if (once.from == "op" && once.fileTur != null) { if (takla) { benTakla++; if (M.sonQ == "perfect") benTaklaTam++; } else { ben++; if (M.sonQ == "perfect") benTam++; } }
                        var t = M.s;
                        if (t.fileTur != null)
                        {
                            n++; if (t.fileTur == "duz" && (t.spin > 0 || t.taklaSure > 0 || t.slice)) duzTakla++;
                            var r = Shuttle.Simulate(t.x, t.y, t.z, t.vx, t.vy, t.vz, false, t.kd); if (r.net != null && r.net.ok) izle[t] = new[] { r.x, r.y };
                            if (r.net != null && r.net.ok) pay[t.fileTur].Add(r.net.z - r.net.lim);
                            if (t.fileTur == "spin") { spinN++; if (r.net != null && !r.net.ok) spinFault++; } else if (t.fileTur == "duz") { duzN++; if (r.net != null && !r.net.ok) fileFault++; }
                        }
                    }
                }
                else if (R.NextDouble() < .02) M.OnTouchDown();
                if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && R.NextDouble() < .05) M.SwipeServe(0, -60, .6f);
                var oncekiS = M.s; float oz = oncekiS != null ? oncekiS.z : 0, oy = oncekiS != null ? oncekiS.y : 0; M.Update(1f / 60);
                if (oncekiS != null && oncekiS.fileTur == "spin" && !oncekiS.netHit && !oncekiS.netCord && (oy > Court.NET) != (oncekiS.y > Court.NET) && oncekiS.gecPay < 0) bantIci++;   // gecPay: file düzlemindeki alt adımda bant payı
                if (oncekiS != null && oncekiS.dead && izle.ContainsKey(oncekiS)) { var p0 = izle[oncekiS]; izle.Remove(oncekiS); float dd = (float)Math.Sqrt((oncekiS.x - p0[0]) * (oncekiS.x - p0[0]) + (oncekiS.y - p0[1]) * (oncekiS.y - p0[1])); kayma[oncekiS.fileTur == "spin" ? (oncekiS.spinYon < 0 ? "ters" : "spin") : oncekiS.fileTur == "duz" ? "duz" : "x"].Add(dd); }
                if (M.s != null && M.s != oncekiS && M.s.from == "op" && M.s.fileTur != null) { opFile++; if (M.s.fileTur == "duz") opDuz++; else if (M.s.fileTur == "spin") opSpin++; else opCap++; }
                M.events.Clear();
            }
            opT += M.opTakla; opTK += M.opTaklaKotu; opTL += M.opTaklaLob;
        }
        Func<List<float>, float> med = l => { if (l.Count == 0) return float.NaN; var a = l.OrderBy(x => x).ToList(); return a[a.Count / 2]; };
        Func<List<float>, float> p90 = l => { if (l.Count == 0) return float.NaN; var a = l.OrderBy(x => x).ToList(); return a[(int)(a.Count * .9f)]; };
        Console.WriteLine("file vuruşları: oyuncu " + n + " (düz " + pay["duz"].Count + ", spin " + pay["spin"].Count + ", çapraz " + pay["capraz"].Count + "), bant payı medyan düz " + med(pay["duz"]).ToString("F2") + " spin " + med(pay["spin"]).ToString("F2") + " çapraz " + med(pay["capraz"]).ToString("F2") + " m, p90 düz " + p90(pay["duz"]).ToString("F2") + " spin " + p90(pay["spin"]).ToString("F2"));
        Console.WriteLine("  file hatası düz " + fileFault + "/" + duzN + ", spin " + spinFault + "/" + spinN + "; rakip file " + opFile + " (düz " + opDuz + ", spin " + opSpin + ", çapraz " + opCap + "); rakip taklada aldı " + opT + ": kötü " + opTK + ", kaldırdı " + opTL + "; ben taklada " + benTakla + " (tam orta " + benTaklaTam + "), taklasız " + ben + " (tam orta " + benTam + ")");
        Console.WriteLine("  mikro hareket: iniş kayması medyan düz " + (med(kayma["duz"]) * 100).ToString("F0") + " cm, spin " + (med(kayma["spin"]) * 100).ToString("F0") + " cm (p90 " + (p90(kayma["spin"]) * 100).ToString("F0") + "), ters spin " + (med(kayma["ters"]) * 100).ToString("F0") + " cm (p90 " + (p90(kayma["ters"]) * 100).ToString("F0") + "); n " + kayma["duz"].Count + "/" + kayma["spin"].Count + "/" + kayma["ters"].Count + "; bant içinden geçiş " + bantIci);
        if (duzTakla > 0) Fail("düz file taklalı uçtu: " + duzTakla);
        if (kayma["duz"].Count > 20 && med(kayma["duz"]) > .01f) Fail("düz file tahminden kaydı (mikro hareket yalnız spinde)");
        if (kayma["spin"].Count < 20 || med(kayma["spin"]) < .03f) Fail("spin file'da mikro hareket yok");
        if (kayma["spin"].Count > 0 && p90(kayma["spin"]) > .35f) Fail("mikro hareket çok büyük (rakip/oyuncu topa yetişemez)");
        if (bantIci > 0) Fail("titreşen top bandın içinden geçti: " + bantIci);
        if (pay["duz"].Count < 30 || pay["spin"].Count < 30 || pay["capraz"].Count < 10) Fail("file vuruşu örneklemi az");
        if (!(med(pay["spin"]) > med(pay["duz"]) + .04f)) Fail("spin dönüşü bandın üstüne kaldırmıyor (risk yok)");
        if (spinN > 0 && spinFault / (float)spinN > .12f) Fail("spin file fileye çok takılıyor " + spinFault + "/" + spinN);
        if (opDuz == 0 || opSpin == 0 || opCap == 0) Fail("rakip üç file vuruşunu da kullanmalı");
        if (opT < 20) Fail("rakibin taklada aldığı top az: " + opT);
        else { float kotu = opTK / (float)opT; if (kotu < .14f) Fail("taklada rakip hatası artmadı: " + kotu.ToString("F2")); if (opTL == 0) Fail("taklada rakip hiç kaldırmadı"); }
        if (benTaklaTam > 0) Fail("rakibin spin file'ı taklada tam orta alındı");
    }

    static void Cesitlilik()
    {
        if (Match.MolaSayisi(21) != 11 || Match.MolaSayisi(15) != 8 || Match.MolaSayisi(11) != 6 || Match.MolaSayisi(7) != 4 || Match.MolaSayisi(5) != 0) Fail("mola sayısı 21/15/11/7/5 → 11/8/6/4/yok");
        var bek = new Dictionary<string, int> { { "smasci", Match.TAKTIK_FILE }, { "duvar", Match.TAKTIK_HUCUM }, { "file", Match.TAKTIK_DERIN }, { "nova", Match.TAKTIK_DERIN }, { "vex", Match.TAKTIK_HUCUM }, { "aria", Match.TAKTIK_FILE } };
        foreach (var kv in bek) { var st = Match.STIL[kv.Key]; if (Match.TaktikSec(st) != kv.Value) Fail("taktik planı " + kv.Key + " " + Match.TaktikSec(st)); }
        int molaN = 0, taktikN = 0, uzunN = 0, uzunGoz = 0, macN = 0; float molaBekleMin = 99;
        int[] hedef = { 7, 15, 7, 15, 5, 11 };
        for (int m = 0; m < 12; m++)
        {
            int target = hedef[m % hedef.Length]; Style st0 = Match.KariyerRakip(m % 6); float[] kaynak = (float[])st0.ustP.Clone();
            var M = new Match(700 + m, new MatchOptions { easy = true, target = target, stil = st0 }); macN++;
            Style ilkStil = M.stil; int degisim = 0, molaBu = 0, uzunBu = 0; Style son = M.stil; float pointAt = -1, t = 0; bool molaBekle = false; int guard = 0;
            while (!M.over && guard++ < 60 * 60 * 40)
            {
                Bot(M, 1f / 60, .07); M.Update(1f / 60); t += 1f / 60;
                if (M.stil != son) { degisim++; son = M.stil; }
                foreach (var e in M.events)
                {
                    if (e.kind == Ev.Point)
                    {
                        if (M.mola) { molaBu++; molaBekle = true; pointAt = t; if (Math.Max(M.sc[0], M.sc[1]) != Match.MolaSayisi(target)) Fail("mola ortada değil " + M.sc[0] + "-" + M.sc[1] + " hedef " + target); if (M.taktik == Match.TAKTIK_YOK) Fail("molada rakibin planı yok"); if (string.IsNullOrEmpty(M.molaIpucu)) Fail("molada ipucu yok"); }
                        if (e.who == "me" && (int)e.k > Match.UZUN_RALLI && target >= 7) uzunGoz++;
                    }
                    if (e.kind == Ev.Text && e.type == "uzun") uzunBu++;
                    if (e.kind == Ev.Serve && molaBekle) { molaBekle = false; molaBekleMin = Math.Min(molaBekleMin, t - pointAt); }
                }
                M.events.Clear();
            }
            if (!M.over) { Fail("çeşitlilik maçı bitmedi"); continue; }
            if (target >= 7 && molaBu != 1) Fail("mola maçta bir kez olmalı: " + molaBu + " hedef " + target);
            if (target < 7 && (molaBu != 0 || M.molaOldu || M.taktik != Match.TAKTIK_YOK)) Fail("5 sayıda mola ya da taktik olmamalı");
            if (degisim > 1) Fail("rakip taktiği bir kezden çok değişti");
            if (M.taktik != Match.TAKTIK_YOK)
            {
                taktikN++;
                float u = 0, a = 0; foreach (var p in M.stil.ustP) u += p; foreach (var p in M.stil.altP) a += p;
                if (Math.Abs(u - 1) > 1e-4 || Math.Abs(a - 1) > 1e-4) Fail("taktik ağırlıkları toplamı 1 değil");
                if (M.stil.ev < 2 - 1e-4 || M.stil.ev > 3.8f + 1e-4) Fail("taktik ana yeri bant dışı " + M.stil.ev);
            }
            for (int i = 0; i < kaynak.Length; i++) if (st0.ustP[i] != kaynak[i]) Fail("taktik kaynak tarzı değiştirdi");
            if (M.uzunRalli > Match.UZUN_AZAMI || M.uzunRalli != uzunBu || M.uzunRalli != Math.Min(Match.UZUN_AZAMI, uzunGoz - uzunN)) Fail("uzun ralli sayımı " + M.uzunRalli + " yazı " + uzunBu);
            uzunN = uzunGoz; molaN += molaBu;
        }
        if (molaBekleMin < Match.MOLA_SURE - .05f) Fail("mola beklemesi kısa " + molaBekleMin);
        // Dokunuş molayı geçer.
        {
            var M = new Match(31, new MatchOptions { easy = true, target = 7 }); int g = 0;
            while (!M.mola && !M.over && g++ < 60 * 60 * 20) { Bot(M, 1f / 60, .07); M.Update(1f / 60); M.events.Clear(); }
            if (!M.mola) Fail("molaya varılamadı");
            else { M.MolaGec(); if (M.betweenT > .26f) Fail("dokunuş molayı geçmedi"); for (int i = 0; i < 30; i++) { M.Update(1f / 60); M.events.Clear(); } if (M.mola) Fail("mola servisle kapanmadı"); }
        }
        // Yarım maç: mola, taktik ve uzun ralli sayısı sürdürülen maçta kalır (mola tekrar çıkmaz, plan aynı).
        {
            var st = Match.KariyerRakip(1); var M = new Match(41, new MatchOptions { easy = true, target = 15, stil = st }); int g = 0;
            while (!M.molaOldu && !M.over && g++ < 60 * 60 * 30) { Bot(M, 1f / 60, .07); M.Update(1f / 60); M.events.Clear(); }
            while (M.between && !M.over) { M.Update(1f / 60); M.events.Clear(); }
            if (M.over || !M.molaOldu) Fail("yarım maç denemesi molaya varamadı");
            else
            {
                M.uzunRalli = 2; string kayit = M.DurumYaz();
                var R = new Match(41, new MatchOptions { easy = true, target = 15, stil = st });
                if (!R.DurumUygula(kayit)) Fail("yarım maç uygulanmadı");
                else if (!R.molaOldu || R.taktik != M.taktik || R.uzunRalli != 2 || R.stil.ev != M.stil.ev || R.stil.ustP[0] != M.stil.ustP[0]) Fail("yarım maç mola/taktik/ralli taşımadı");
            }
        }
        // Ödül: uzun ralli Tüy'ü ödüle eklenir, adı ek listesinde.
        { var o = new Gear(new BellekKayit(), 0); o.eko.gun = "x"; var a = o.Odul(false, false, 7, true, 0, 0, DateTime.Now); var o2 = new Gear(new BellekKayit(), 0); o2.eko.gun = "x"; var b = o2.Odul(false, false, 7, true, 0, 0, DateTime.Now, ralliTuy: 6); if (b.tuy - a.tuy != 6 || !b.ek.Contains("uzun ralli +6")) Fail("uzun ralli Tüy'ü ödüle eklenmedi"); }
        Console.WriteLine("çeşitlilik: " + macN + " maç, mola " + molaN + ", taktik " + taktikN + ", kazanılan uzun ralli " + uzunN + " (Tüy azami 5/maç), mola beklemesi en az " + molaBekleMin.ToString("0.00") + " sn");
    }
    static void HizOlcekleri()
    {
        Func<float, float, string> tip = (k, sp) =>
        {
            var M = new Match(3, new MatchOptions { easy = false, hizK = k }); M.energy = 0;
            M.s = new Shuttle { x = Court.MID, y = Court.L - 2.5f, z = 2.6f, vy = 3, vz = -2, from = "op" }; M.me.x = Court.MID - .4f; M.me.y = Court.L - 2.5f;
            return M.ShotPlan(new SwipeInput { dy = -150, speed = sp, R = 40 }, new Reach { over = true }, true).type;
        };
        if (tip(1, .5f) != "drop" || tip(1, 1.2f) != "clear" || tip(1, 2.2f) != "smash") Fail("hizK 1 iken ShotPlan eski eşiklerden çıktı");
        if (tip(.75f, 1.4f) != "smash") Fail("yavaş parmak (k .75): 1,4 smaç olmalı, " + tip(.75f, 1.4f));
        if (tip(1.4f, 1.0f) != "drop") Fail("hızlı parmak (k 1,4): 1,0 drop olmalı, " + tip(1.4f, 1.0f));
        if (new Match(1, new MatchOptions { hizK = 0 }).hizK != 1) Fail("hizK 0 = ölçülmemiş, 1 olmalı");
        var L = new Func<float[], List<float>>(a => new List<float>(a));
        if (HizOlcek.Hesapla(L(new[] { .5f }), L(new[] { 2f, 2.1f })) != 0) Fail("tek yavaş örnekle sonuç çıktı");
        if (HizOlcek.Hesapla(L(new[] { 1f, 1.1f }), L(new[] { 1.2f, 1.25f })) != 0) Fail("ayrışmayan ölçü sonuç verdi");
        float k1 = HizOlcek.Hesapla(L(new[] { .6f, .7f, .65f }), L(new[] { 2.8f, 3.0f, 3.2f }));
        if (!(.65f / k1 < HizOlcek.DROP && 3.0f / k1 > HizOlcek.SMAC)) Fail("uygun aralıkta k yavaşı drop'a, hızlıyı smaça düşürmedi: " + k1);
        float k2 = HizOlcek.Hesapla(L(new[] { .4f, .45f }), L(new[] { 1.2f, 1.3f }));
        if (!(k2 < 1 && 1.25f / k2 > HizOlcek.SMAC && .425f / k2 < HizOlcek.DROP)) Fail("yavaş parmak ölçüsü: " + k2);
        float k3 = HizOlcek.Hesapla(L(new[] { 1.0f, 1.1f }), L(new[] { 1.6f, 1.7f }));   // aralık boş: smaç tutar
        if (!(1.65f / k3 > HizOlcek.SMAC)) Fail("aralık boşken smaç tutmadı: " + k3);
        float k4 = HizOlcek.Hesapla(L(new[] { 3f, 3.2f }), L(new[] { 9f, 9.5f }));
        if (k4 != HizOlcek.EN_COK_K) Fail("üst sınır: " + k4);
        // kısa Temel ders: servis yavaş, smaç adımında hızlı; ders bitince sonuç (Ogr.OgrTick)
        var T = new Match(11, new MatchOptions { ogr = true, ogrKisa = true, target = 5 });
        T.ogr.hizYavas.AddRange(new[] { .5f, .55f }); T.ogr.hizHizli.AddRange(new[] { 2.4f, 2.6f });
        float kT = HizOlcek.Hesapla(T.ogr.hizYavas, T.ogr.hizHizli);
        if (kT <= 0) Fail("Temel ders örnekleriyle sonuç çıkmadı");
        if (HizOlcek.Sinif("kisa") != -1 || HizOlcek.Sinif("drop") != -1 || HizOlcek.Sinif("smash") != 1 || HizOlcek.Sinif("clear") != 0) Fail("hız sınıfı");
        Console.WriteLine("kişiye göre hız: örnek k " + k1.ToString("0.00") + " (hızlı), " + k2.ToString("0.00") + " (yavaş), " + k3.ToString("0.00") + " (dar), ders " + kT.ToString("0.00"));
    }
    static int Main()
    {
        if (Environment.GetEnvironmentVariable("BOT_EMEKLI") != null) { Emekliler(); Koleksiyonlar(); GorevSandiklari(); Console.WriteLine(fails == 0 ? "TAMAM" : "HATA " + fails); return fails; }
        if (Environment.GetEnvironmentVariable("BOT_OKUMA") != null) { GecOkumalar(); Nisanlar(); Console.WriteLine(fails == 0 ? "TAMAM" : "HATA " + fails); return fails == 0 ? 0 : 1; }   // yalnız parmak okuması
        if (Environment.GetEnvironmentVariable("BOT_REHBER") != null) { Rehberim(); Antrenman(); Console.WriteLine(fails == 0 ? "TAMAM" : "HATA " + fails); return fails == 0 ? 0 : 1; }   // yalnız vuruş rehberi
        if (Environment.GetEnvironmentVariable("BOT_USTALIK") != null) { Ustaliklar(); Console.WriteLine(fails == 0 ? "TAMAM" : "HATA " + fails); return fails == 0 ? 0 : 1; }   // yalnız vuruş ustalığı
        if (Environment.GetEnvironmentVariable("BOT_FILE") != null) { FileVuruslari(); Console.WriteLine(fails == 0 ? "TAMAM" : "HATA " + fails); return fails == 0 ? 0 : 1; }   // yalnız file vuruşu ölçümü (hızlı deneme)
        if (Environment.GetEnvironmentVariable("BOT_SOLAK") != null) { Solaklar(); Console.WriteLine(fails == 0 ? "TAMAM" : "HATA " + fails); return fails == 0 ? 0 : 1; }   // yalnız raket eli
        var clipSeen = new Dictionary<string, int>(); var serveSeen = new Dictionary<string, int>();
        int sovN = 0, nets = 0, cords = 0, points = 0, meWins = 0, maxRally = 0, hits = 0, prepEarly = 0, prepFrames = 0, jumpN = 0, opJumpN = 0, tiltBad = 0;
        float minMe = 1, minOp = 1, jumpMin = 9, opJumpMin = 9; var gaps = new List<float>(); var gapsRekor = new List<float>();
        var styles = new Dictionary<string, int>(); int tired = 0, gorevN = 0;
        int[] targets = { 5, 11, 21 };
        for (int m = 0; m < 18; m++)
        {
            int target = targets[m % 3]; Style st = m % 4 == 3 ? Match.KariyerRakip(m % 6) : null;
            var M = new Match(100 + m, new MatchOptions { easy = m % 5 != 4, target = target, stil = st, bestRally = 6 });
            styles[M.stil.isim] = styles.ContainsKey(M.stil.isim) ? styles[M.stil.isim] + 1 : 1;
            float t = 0, pointAt = -1; bool lastRekor = false; int guard = 0; const float dt = 1f / 60f;
            while (!M.over && guard++ < 60 * 60 * 40)
            {
                Bot(M, dt);
                var sBefore = M.s; bool svBefore = M.me.svAnim != null || M.op.svAnim != null;
                M.Update(dt); t += dt;
                foreach (var a in new[] { M.me, M.op })
                {
                    string c; float ph; M.PickClip(a, a == M.me, out c, out ph);
                    int n; clipSeen.TryGetValue(c, out n); clipSeen[c] = n + 1;
                    if (float.IsNaN(a.x) || float.IsNaN(a.y) || float.IsNaN(ph)) { Fail("NaN oyuncu"); goto next; }
                    // hazırlık: temas karesi ancak temasta (sw>0 dalı); hazırlık dalında faz temas kesrinin altında kalmalı
                    float hit; if (a.sw <= 0 && a.svAnim == null && a.prepA > .08f && a.prepClip == c && Match.CLIP_HIT.TryGetValue(c, out hit)) { prepFrames++; int nn; if (Match.CLIP_N.TryGetValue(c, out nn) && ph * nn >= Math.Floor(hit * nn)) prepEarly++; }
                    if (a.dive > 0 && a.yat && a == M.me) tiltBad++;   // hamlede (uzanma) gövde dik: yat yalnız rakibin kıl payı kurtarışında
                }
                minMe = Math.Min(minMe, M.me.nefes); minOp = Math.Min(minOp, M.op.nefes);
                if (M.s != null && (float.IsNaN(M.s.x) || float.IsNaN(M.s.z))) { Fail("NaN top"); goto next; }
                foreach (var e in M.events)
                {
                    if (e.kind == Ev.Net) nets++;
                    if (e.kind == Ev.Cord) cords++;
                    if (e.kind == Ev.Gorev) gorevN++;
                    if (e.kind == Ev.Text && e.text == "Rakip yoruldu!") tired++;
                    if (e.kind == Ev.Hit)
                    {
                        hits++;
                        if (M.s != null && M.s.serve) { string k = e.type == "drop" ? "kisa" : (M.s.vz > 0 && Math.Atan2(M.s.vz, Math.Sqrt(M.s.vx * M.s.vx + M.s.vy * M.s.vy)) < .7 ? "flick" : "yuksek"); serveSeen[k] = serveSeen.ContainsKey(k) ? serveSeen[k] + 1 : 1; }
                        if (e.who == "me" && e.big) { jumpN++; jumpMin = Math.Min(jumpMin, Match.JumpH(M.me)); }
                        if (e.who == "op" && M.op.clip == "jump") { opJumpN++; opJumpMin = Math.Min(opJumpMin, Match.JumpH(M.op)); }
                    }
                    if (e.kind == Ev.Point) { points++; maxRally = Math.Max(maxRally, (int)e.k); pointAt = t; lastRekor = !M.kisaBekle; }
                    // 2026-11-12 gösteri sayısı: sıçrayarak smaçla alınan sayı uzun beklemeyi alır (dans tam oynar); maç sonunda ve başka sayıda kapalı.
                    if (e.kind == Ev.Point) { bool sj = !M.matchDone && M.s != null && M.s.from == e.who && M.s.type == "jump"; if (M.sovSayi != sj) Fail("sovSayi sıçrayarak smaç sayısıyla eşleşmeli"); if (M.sovSayi) { sovN++; if (M.kisaBekle || M.betweenT < 1.2f) Fail("gösteri sayısında sayı arası uzun olmalı"); } }
                    if (e.kind == Ev.Serve && pointAt >= 0) { (lastRekor ? gapsRekor : gaps).Add(t - pointAt); pointAt = -1; }
                }
                M.events.Clear();
            }
        next:
            if (!M.over) { Fail("maç bitmedi " + m + " skor " + M.sc[0] + "-" + M.sc[1]); continue; }
            int a0 = M.sc[0], b0 = M.sc[1], cap = Match.TavanOf(target);
            bool ok = (Math.Max(a0, b0) >= target && Math.Abs(a0 - b0) >= 2) || Math.Max(a0, b0) == cap;
            if (!ok) Fail("skor kurala aykırı " + a0 + "-" + b0 + " hedef " + target);
            if (a0 > b0) meWins++;
            // 2026-11-07 smaç hızı (fikir 02:06 #3): en hızlı sayı smacı km/s olarak gerçekçi bantta (0 = smaçla sayı yok).
            if (M.enHizliSmac != 0 && (M.enHizliSmac < 100 || M.enHizliSmac > 420)) Fail("en hızlı smaç bant dışı " + M.enHizliSmac);
            smacHizMax = Math.Max(smacHizMax, M.enHizliSmac);
            Console.WriteLine("maç " + m.ToString().PadLeft(2) + (M.easy ? " kolay " : " usta  ") + target.ToString().PadLeft(2) + " sayı " + a0 + "-" + b0 + "  rakip " + M.RakipAd(true) + (M.stil.kariyer >= 0 ? " · " + Match.KARIYER[M.stil.kariyer].yer : "") + "  " + t.ToString("0") + " s, en uzun ralli " + M.maxRally);
        }
        Console.WriteLine("sayı " + points + ", en uzun ralli " + maxRally + ", file " + nets + ", bant yuvarlanması " + cords + ", vuruş " + hits + ", kazanılan maç " + meWins + "/18");
        Console.WriteLine("servis türleri: " + string.Join(", ", serveSeen.Select(k => k.Key + "=" + k.Value)));
        Console.WriteLine("rakipler: " + string.Join(", ", styles.Select(k => k.Key + "=" + k.Value)));
        Console.WriteLine("nefes en düşük: ben " + minMe.ToString("0.00") + ", rakip " + minOp.ToString("0.00") + ", 'Rakip yoruldu!' " + tired + " kez");
        if (gaps.Count > 0) Console.WriteLine("sayı → servis dizilişi: medyan " + gaps.OrderBy(x => x).ElementAt(gaps.Count / 2).ToString("0.00") + " s (" + gaps.Count + " sayı)" + (gapsRekor.Count > 0 ? ", rekor/maç sonu " + gapsRekor.OrderBy(x => x).ElementAt(gapsRekor.Count / 2).ToString("0.00") + " s" : ""));
        Console.WriteLine("hazırlık karesi: " + prepFrames + " kare, temastan önce temas karesi " + prepEarly);
        Console.WriteLine("sıçrayarak smaç: ben " + jumpN + " (temasta yükseklik en az " + (jumpN > 0 ? jumpMin.ToString("0.00") : "-") + "), rakip " + opJumpN + " (" + (opJumpN > 0 ? opJumpMin.ToString("0.00") : "-") + ")");
        var keys = clipSeen.Keys.ToList(); keys.Sort();
        Console.WriteLine("klipler: " + string.Join(", ", keys.Select(k => k + "=" + clipSeen[k])));
        foreach (var need in new[] { "idle", "karsila", "serve_bh", "serve_flick", "split", "smash", "clear", "low", "drive", "bh_arka_clear", "bh_low", "chasse_r", "chasse_l", "fwd", "jump" })
            if (!clipSeen.ContainsKey(need)) Fail("hiç görülmeyen klip: " + need);
        foreach (var need in new[] { "kisa", "flick", "yuksek" }) if (!serveSeen.ContainsKey(need)) Fail("servis türü yok: " + need);
        if (maxRally < 4) Fail("ralli çok kısa");
        if (nets == 0) Fail("file hiç çalışmadı");
        if (prepEarly > 0) Fail("hazırlıkta temas karesi temastan önce göründü: " + prepEarly);
        if (jumpN > 0 && jumpMin < .95f) Fail("sıçrayarak smaç temasta tepede değil: " + jumpMin);
        if (opJumpN > 0 && opJumpMin < .95f) Fail("rakip sıçrayarak smaç temasta tepede değil: " + opJumpMin);
        if (tiltBad > 0) Fail("hamlede gövde yattı");
        if (minMe > .9f || minOp > .95f) Fail("nefes düşmüyor");
        if (gaps.Count == 0 || Math.Abs(gaps.OrderBy(x => x).ElementAt(gaps.Count / 2) - .7f) > .05f) Fail("sayı arası 0,7 sn değil");

        if (gorevN == 0) Fail("görev olayı hiç gelmedi");
        OyunIncelemesi();   // 2026-10-27 (ayrı satır: ek kontrol listesi başka dallarda da büyüyor)
        Zorluklar();   // 2026-11-05 dört kademe
        Baskilar();   // 2026-10-29 baskı, drive düellosu, file önü kill (ayrı satır)
        Yardimlar();   // 2026-10-29 kayıpta rakip yumuşar (ayrı satır)
        Console.WriteLine("görev tamamlandı: " + gorevN + " kez");
        Antrenman(); Rehberim(); Kariyer(); Ekipman(); Devirler(); Ozetler(); RakipKarneleri(); YenilgiIpuclari(); Gezintiler(); Veri(); Ilerlemeler(); Imzalar(); EkipmanV2(); Tarzlar();
        Turlar34(); Drillar(); MacSayisilari(); MacHikayeleri(); Gunlukler(); UstaYollari(); Karakterler(); HedefEsya(); DolapSayim(); Gelisimler(); Efsaneler(); SmacHareketleri(); KozmetikGosterim(); Aldatmalar(); Pencereler(); FizikOlcumleri(); AyakIsleri();
        KosuYonleri();   // 2026-10-27 ekran/kosu (ayrı satır)
        VurusTutarliligi();   // 2026-10-27 ekran/kosu
        KortYonu();   // 2026-11-22 vuruş parmağın kort yönünde gider
        ServisDurusu();   // 2026-11-14 gece: karşılayan servis kurulunca yorgun pozunda kalmaz
        Kadrajlar();   // 2026-10-27 yüksek top kadrajı (ayrı satır: birleştirme kolay olsun)
        KortCizgileri();   // 2026-12-18 BWF çizgi ölçüleri (Court.Cizgiler)
        FileStandart();   // 2026-10-27 ekran/file (ayrı satır: liste başka dallarda da büyüyor)
        IkizMaclar();   // 2026-11-07 online: iki çekirdek gecikmeli kuyrukla (Core/Uzak)
        GucMerdiveni();   // 2026-11-14 rakibin görünen gücü tur tur artar
        Rakiplers();   // 2026-11-20 her rakip ayrı biri
        Hikayeler();   // 2026-11-14 kariyer hikâyesi: bölüm, güç sayısı, dünya sırası
        GeriKosu();   // 2026-11-14 geri koşu yavaş, rakip topa gerçekten yetişir, gövdenin gerisinden smaç yok
        FlickSerileri();   // 2026-11-10 inceleme 17:08 #1: ardışık flick servisi rakibi gittikçe az aldatır
        ServisSaatleri();   // 2026-11-07 inceleme: online servis saati + çekilme (Core/Uzak)
        Oturumlar();   // 2026-11-20 online oturum: selamlaşma, servis kurası, gecikme ölçümü, kopma (Core/Oturum)
        DereceliDuzeltmeler();   // 2026-12-14 kopuş kimden, toparlanma, konum bırakma, dereceli ödülü, online seviye kapısı
        Solaklar();   // 2026-12-24 raket eli (Athlete.el, OyuncuKarti.solak)
        Ligler(); Kartlar();   // 2026-11-07 online: lig puanı (Core/Lig), oyuncu kartı (Core/OyuncuKarti)
        Sezonlar();   // 2026-12-14 lig sezonu (Core/Sezon) ve ligin iCloud seçimi (BulutKayit.LigSec)
        Koleksiyonlar(); LigAnlari();
        Emekliler();   // 2026-12-23 Dolap'tan kaldırılan eşyalar
        GorevSandiklari();   // 2026-12-20 görev sandığı (Core/GorevSandik): sayım, belirlenimli içerik, bir kez açılış, kayıt   // 2026-12-19 koleksiyon albümü, set ödülü, sezon rozeti (Core/Koleksiyon) ve dereceli maç sonu anı (Core/LigAni)
        SicrayisBantlari();   // 2026-11-07 inceleme 16:05 #3: sıçrayış file uzaklığına göre (yalnız ölçüm, kural değişmedi)
        HizOlcekleri();   // 2026-12-13 kişiye göre kaydırma hızı (Core/HizOlcek, Match.hizK)
        IlkOturum();      // 2026-12-14 ilk oturum: ilk maç kolay (Core/IlkMac), dersi geçenin hızı maçlardan (HizOlcek.Pasif)
        Olcumler();       // 2026-12-14 analitik katmanı (Core/Olcum): rıza kuyruğu, ekran süresi, huni bir kez, ad temizliği, teklif yok nedeni
        FileVuruslari();  // 2026-12-20 üç file vuruşu: düz / spin / çapraz (Core/FileVurus)
        KayipKartlari();  // 2026-12-28 kayıp kartının sözleri (Core/KayipKart), genel ders yok (Dril.Oner), online neden sayacı
        Ustaliklar();     // 2026-12-20 vuruş ustalığı (Core/Ustalik)
        Cesitlilik();     // 2026-12-17 mola, rakip taktiği, uzun ralli Tüy'ü, kritik sayı (Core/Mola)
        AdimTipleri();   // 2026-10-27 birleşik dal incelemesi: figürün kendi adım boyu (ekran/model) × işaretli faz (ekran/kosu)
        GecOkumalar(); Nisanlar();   // 2026-12-27 parmak okuması (en sonda: ortak rastgele sırayı kaydırmasın)
        Console.WriteLine("en hızlı sayı smacı " + smacHizMax + " km/s");
        Console.WriteLine(fails == 0 ? "TAMAM" : "HATA " + fails);
        return fails == 0 ? 0 : 1;
    }

    // 2026-10-27 oyun incelemesi: seviyeye göre rakip, Usta gücü, denge kapısı (kariyer.json notu).
    static void OyunIncelemesi()
    {
        var p = new Ilerleme(); var t = Match.STIL["smasci"]; var sb = KariyerVeri.Serbest("smasci", p); float g0 = KariyerVeri.Al(0).g;
        if (Math.Abs(sb.hiz - t.hiz * g0) > 1e-5 || Math.Abs(sb.hata - t.hata / g0) > 1e-5 || sb.kariyer != -1 || sb.patron || t.hiz != Match.STIL["smasci"].hiz) Fail("Hızlı maç rakibi sıradaki basamağın g'sinde olmalı (taban değişmeden)");
        if (KariyerVeri.Serbest("duvar", null).hiz != Match.STIL["duvar"].hiz) Fail("ilerleme yoksa taban tarz");
        // 2026-11-08: Hızlı maç havuzu = ilk üç + kariyerde yenilen tarzlar; art arda aynı rakip yok.
        { var hp = new Ilerleme(); var h0 = KariyerVeri.HizliHavuz(hp); if (h0.Count != 3) Fail("hızlı havuz başta 3 değil " + h0.Count);
          int gx = -1; for (int g = 0; g < KariyerVeri.TUR * KariyerVeri.BASAMAK && gx < 0; g++) if (KariyerVeri.Var(g) && Array.IndexOf(Match.STIL_SIRA, KariyerVeri.Al(g).stil) < 0) gx = g;
          if (gx < 0) Fail("kariyerde ilk üç dışında tarz yok");
          else { hp.tur[KariyerVeri.TurOf(gx)][KariyerVeri.BasOf(gx)] |= Ilerleme.KAZAN; if (!KariyerVeri.HizliHavuz(hp).Contains(KariyerVeri.Al(gx).stil)) Fail("yenilen tarz havuzda yok"); }
          var hr = new Random(3); string on = null; for (int i = 0; i < 200; i++) { var s2 = KariyerVeri.HizliSec(hp, on, hr); if (s2 == on) Fail("hızlı maç art arda aynı rakip"); on = s2; } }
        float k = KariyerVeri.Usta.carpan; var st = Match.KariyerRakip(2);
        var mu = new Match(3, new MatchOptions { easy = false, stil = st, target = 5 }); var mk = new Match(3, new MatchOptions { easy = true, stil = st, target = 5 });
        var my = new Match(3, new MatchOptions { easy = false, stil = UstaYolu.Rakip(0), target = 5 });
        if (Math.Abs(mu.stil.hiz - st.hiz * k) > 1e-5 || Math.Abs(mu.stil.hata - st.hata / k) > 1e-5 || mk.stil.hiz != st.hiz || my.stil.hiz != UstaYolu.Rakip(0).hiz || st.hiz != Match.KariyerRakip(2).hiz) Fail("Usta gücü: yalnız Usta yolu dışındaki Usta maçı, kaynak tarz değişmez");
        // 2026-11-14 (yasin: zorluk yalnız rakip, hareket ayrı): otomatik koşuda sert rakip Usta gücünü alır, elle koşuda sert olmayan rakip almaz.
        { var oS = new Match(3, new MatchOptions { easy = true, sert = true, stil = st, target = 5 }); var eY = new Match(3, new MatchOptions { easy = false, sert = false, stil = st, target = 5 });
          if (Math.Abs(oS.stil.hiz - st.hiz * k) > 1e-5 || eY.stil.hiz != st.hiz || !oS.easy || eY.easy) Fail("sert rakip koşudan bağımsız olmalı"); }
        var gm = new Match(3, new MatchOptions { easy = true, stil = st, target = 5, degistirici = "usta" }); if (Math.Abs(gm.stil.hiz - st.hiz * k) > 1e-5) Fail("Günün maçı Usta: rakip gücü Usta çarpanıyla");
        int kz = 0, ku = 0, n = 24;
        for (int m = 0; m < n; m++)
        {
            foreach (bool easy in new[] { true, false })
            {
                var M = new Match(900 + m, new MatchOptions { easy = easy, stil = Match.KariyerRakip(easy ? 0 : 1), target = 5 }); int guard = 0;
                while (!M.over && guard++ < 60 * 60 * 20) { Bot(M, 1f / 60f, easy ? .07 : .12); if (!easy) UstaKos(M); M.Update(1f / 60f); M.events.Clear(); }
                if (M.sc[0] > M.sc[1]) { if (easy) kz++; else ku++; }
            }
        }
        if (kz < n * .7) Fail("Tur 1 ilk basamak Kolay botla %" + (100 * kz / n) + " (≥ %70)");
        if (ku < n * .2) Fail("Tur 1 2. basamak Usta botla %" + (100 * ku / n) + " (≥ %20)");
        Console.WriteLine("oyun incelemesi: Hızlı maç rakibi g " + g0 + " (sıradaki basamak), Usta çarpanı " + k + "; Tur 1/1 Kolay %" + (100 * kz / n) + ", Tur 1/2 Usta %" + (100 * ku / n));
    }
    // 2026-11-05 dört kademe (Ayar.zorluk): rakip çarpanı yalnız Usta yolu ve antrenman dışında, kaynak tarz değişmez; aynı rakip
    // ve aynı botla galibiyet Kolay ≥ Orta, Zor ≥ Usta (Zor/Usta botu geç koşar: 0,45–0,57 sn, koşu yardımı farkı görünsün).
    // 2026-11-07 (inceleme turu, fikir 16:05 #3): dolu enerji her hızlı forehand tepeden kaydırmada "jump" olur, vuruş noktasının
    // fileye uzaklığına bakılmaz. Kural değiştirmeden önce ölçüm: tek maçlarda enerji hep dolu (her uygun vuruş sıçrayış), çift
    // maçlarda hep boş (aynı vuruş düz smaç); bant başına "rakip dokunamadan sayı" oranı. Yalnız bilgi satırı, Fail yok:
    // karar (arka bantta sıçrayış düz smaça dönsün mü) bu sayılarla geliştirme thread'inde verilir.
    static void SicrayisBantlari()
    {
        int[,] n = new int[2, 3], bit = new int[2, 3];   // [0 jump,1 smash][≤4 m, 4–5,5 m, >5,5 m]
        for (int m = 0; m < 60; m++)
        {
            bool dolu = m % 2 == 0;
            var M = new Match(4100 + m, new MatchOptions { easy = true, stil = Match.KariyerRakip(1), target = 11 }); int guard = 0;
            int acik = -1, acikTur = 0;
            while (!M.over && guard++ < 60 * 60 * 30)
            {
                M.energy = dolu ? 1 : 0;
                Bot(M, 1f / 60f, .2); M.Update(1f / 60f);
                foreach (var e in M.events)
                {
                    if (e.kind == Ev.Hit)
                    {
                        if (acik >= 0) acik = -1;   // biri yeniden vurdu: bitirmedi
                        if (e.who == "me" && (e.text == "jump" || e.text == "smash"))
                        {
                            float u = Math.Abs(e.y - Court.NET); int b = u <= 4 ? 0 : u <= 5.5f ? 1 : 2;
                            acikTur = e.text == "jump" ? 0 : 1; acik = b; n[acikTur, b]++;
                        }
                    }
                    if (e.kind == Ev.Point) { if (acik >= 0 && e.who == "me") bit[acikTur, acik]++; acik = -1; }
                }
                M.events.Clear();
            }
        }
        string[] ad = { "≤4 m", "4–5,5 m", ">5,5 m" }; var sb = new System.Text.StringBuilder("sıçrayış bantları (bitirme %, sıçrayış / düz smaç):");
        for (int b = 0; b < 3; b++)
            sb.Append(" " + ad[b] + " " + (n[0, b] > 0 ? (100 * bit[0, b] / n[0, b]).ToString() : "-") + "/" + (n[1, b] > 0 ? (100 * bit[1, b] / n[1, b]).ToString() : "-") + " (n " + n[0, b] + "/" + n[1, b] + ")");
        Console.WriteLine(sb.ToString());
    }

    static void Zorluklar()
    {
        var st = Match.KariyerRakip(1);
        var a = new Match(3, new MatchOptions { easy = true, stil = st, target = 5, rakipK = .85f });
        var y = new Match(3, new MatchOptions { easy = false, stil = UstaYolu.Rakip(0), target = 5, rakipK = 1.15f });
        if (Math.Abs(a.stil.hiz - st.hiz * .85f) > 1e-5 || y.stil.hiz != UstaYolu.Rakip(0).hiz || st.hiz != Match.KariyerRakip(1).hiz) Fail("zorluk rakip çarpanı: Usta yolu dışı, kaynak tarz değişmez");
        // 2026-12-28 geç okumanın dengesi (Match.KontrolRakip): tek oyunculu maçta rakip hızlı, erken ve hücumcu; kendi koşan oyuncuda daha az.
        // Online, ilk maç, ders ve kaynak tarz değişmez; rakip hiçbir zaman oyuncunun koşusundan (KOSU_TAVAN) hızlı değil.
        {
            Func<MatchOptions, Match> kur = o => { o.stil = st; o.target = 11; return new Match(3, o); }; var d = kur(new MatchOptions { easy = true }); var k = kur(new MatchOptions { easy = true, kontrol = true }); var p = kur(new MatchOptions { easy = false, kontrol = true }); var p0 = kur(new MatchOptions { easy = false });
            if (Math.Abs(k.stil.hiz / d.stil.hiz - Match.RAKIP_HIZ) > 1e-4 || k.stil.tepki >= d.stil.tepki || k.stil.tepki < Match.TEPKI_TABAN - 1e-5 || k.stil.hucum <= d.stil.hucum || k.stil.hata != d.stil.hata) Fail("geç okumanın rakip payı uygulanmadı");
            if (p.stil.hiz <= p0.stil.hiz || p.stil.hiz / p0.stil.hiz >= Match.RAKIP_HIZ - .05f) Fail("kendi koşan oyuncuda rakip payı daha küçük olmalı");
            var u = kur(new MatchOptions { easy = true, kontrol = true, uzak = true, uzakServis = "me" }); var g = kur(new MatchOptions { easy = true, kontrol = true, ogr = true }); if (u.stil.hiz != d.stil.hiz || g.stil.hiz != kur(new MatchOptions { easy = true, ogr = true }).stil.hiz) Fail("online ve ders rakibi değişmemeli");
            var il = new MatchOptions { ilk = true, kontrol = true }; IlkMac.Uygula(il); if (il.kontrol) Fail("ilk maçta rakip güçlenmemeli");
            // 2026-12-28 payı (Ilerleme.KontrolPay): kayıptan sonraki maçta ek güç yok ve rakip bir öncekinden yavaş (karttaki söz doğru); Zor, Usta ve Usta yolu değişmez.
            if (Ilerleme.KontrolPay(0, 0) != 1 || Ilerleme.KontrolPay(1, 0) != 1 || Ilerleme.KontrolPay(0, 1) != 0 || Ilerleme.KontrolPay(1, 4) != 0 || Ilerleme.KontrolPay(2, 3) != 1 || Ilerleme.KontrolPay(3, 0) != 1) Fail("rakip payı: kademe");
            for (int yd = 0; yd < Ilerleme.YARDIM_AZAMI; yd++)
            {
                var on_ = kur(new MatchOptions { easy = true, kontrol = true, yardim = yd, kontrolPay = Ilerleme.KontrolPay(1, yd) }); var so_ = kur(new MatchOptions { easy = true, kontrol = true, yardim = yd + 1, kontrolPay = Ilerleme.KontrolPay(1, yd + 1) });
                if (so_.stil.hiz >= on_.stil.hiz - 1e-4f || so_.stil.tepki < on_.stil.tepki - 1e-4f || so_.stil.hucum > on_.stil.hucum + 1e-4f) Fail("kayıptan sonra rakip yavaşlamalı: yardım " + yd);
            }
            { var ur = UstaYolu.Rakip(0); var u1 = new Match(3, new MatchOptions { easy = true, stil = ur, target = 5, kontrol = true, kontrolPay = 0 }); var u2 = new Match(3, new MatchOptions { easy = true, stil = ur, target = 5, kontrol = true }); if (u1.stil.hiz != u2.stil.hiz) Fail("Usta yolunda rakip payı azalmaz"); }
            for (int i = 0; i < KariyerVeri.TUR * KariyerVeri.BASAMAK; i++) { var c = Match.KariyerRakip(i); if (c == null) continue; var M = new Match(5, new MatchOptions { easy = true, stil = c, target = 21, rakipK = 1.15f, sert = true, kontrol = true }); M.sc[0] = M.sc[1] = 20; if (M.OpSpd() > Match.KOSU_TAVAN + 1e-4) Fail("rakip koşu tavanını aştı: basamak " + i + " " + M.OpSpd()); }
        }
        // 2026-11-11 lastik bant kademeye bağlı: 6 geride rakip Kolay'da yavaşlar, Usta'da (lastik 0) hızı skordan bağımsız.
        var l1 = new Match(3, new MatchOptions { easy = true, stil = st, target = 21 }); var l0 = new Match(3, new MatchOptions { easy = true, stil = st, target = 21, lastik = 0 });
        float h1 = l1.OpSpd(), h0 = l0.OpSpd(); l1.sc[1] = 6; l0.sc[1] = 6;
        if (l1.OpSpd() >= h1 - .5f) Fail("lastik 1: 6 öndeki rakip yavaşlamalı");
        if (Math.Abs(l0.OpSpd() - h0) > .2f) Fail("lastik 0: rakip hızı yalnız skor toplamıyla artar, geride kalma etkisi yok");
        float[] K = { .85f, 1f, 1f, 1.15f }, L = { 1f, .7f, .3f, 0f }; int[] w = new int[4]; int n = 20;
        for (int m = 0; m < n; m++)
            for (int z = 0; z < 4; z++)
            {
                bool easy = z <= 1;
                var M = new Match(1300 + m, new MatchOptions { easy = easy, kosuYardim = z == 2, rakipK = K[z], lastik = L[z], stil = st, target = 5 }); int guard = 0;
                while (!M.over && guard++ < 60 * 60 * 20) { Bot(M, 1f / 60f, .1); if (!easy) UstaKos(M, .45f); M.Update(1f / 60f); M.events.Clear(); }
                if (M.sc[0] > M.sc[1]) w[z]++;
            }
        if (w[0] + 2 < w[1]) Fail("Kolay Orta'dan zor çıktı: " + w[0] + " < " + w[1]);
        if (w[3] > w[2] + 2) Fail("Usta Zor'dan kolay çıktı: " + w[3] + " > " + w[2]);
        Console.WriteLine("zorluklar (Tur 1/2, " + n + " maç): Kolay %" + (100 * w[0] / n) + ", Orta %" + (100 * w[1] / n) + ", Zor %" + (100 * w[2] / n) + ", Usta %" + (100 * w[3] / n));
    }
    // 2026-10-29 (yasin: çocuklar onun hesabında zorlandı): Ilerleme.Yardim kayıpta artar, galibiyette azalır, kayda yazılır;
    // Match rakibi ×YardimK yumuşatır, Usta yolu ve antrenman değişmez; zayıf botla en üst kademe galibiyet oranını belirgin artırır.
    static void Yardimlar()
    {
        var p = new Ilerleme();
        for (int i = 0; i < 6; i++) p.YardimIsle(false);
        if (p.Yardim != Ilerleme.YARDIM_AZAMI) Fail("yardım tavanı " + p.Yardim);
        p.YardimIsle(true); if (p.Yardim != Ilerleme.YARDIM_AZAMI - 1) Fail("galibiyet bir kademe geri almalı");
        var q = Ilerleme.Oku(p.Yaz(), 0, false); if (q.Yardim != p.Yardim) Fail("yardım kayda yazılmıyor");
        for (int i = 0; i < 9; i++) q.YardimIsle(true); if (q.Yardim != 0) Fail("yardım tabanı 0");
        // 2026-12-28 yumuşak iniş: ilk maçtan sonra üç kademe, üç galibiyette biter, kayda yazılır; eski oyuncuda hiç başlamaz
        if (new Ilerleme().Iniste || new Ilerleme().InisBitti()) Fail("eski oyuncuda iniş olmamalı");
        foreach (bool ilkSonuc in new[] { true, false })
        {
            var yi = new Ilerleme(); yi.YardimIsle(ilkSonuc); yi.InisBasla(); if (yi.Yardim != IlkMac.YARDIM || !yi.Iniste) Fail("ilk maçtan sonra yardım ikinci maça geçmeli: " + yi.Yardim);
            yi = Ilerleme.Oku(yi.Yaz(), 0, false); if (!yi.Iniste) Fail("iniş kayda yazılmıyor");
            for (int i = 1; i <= 3; i++) { yi.YardimIsle(true); bool bt = yi.InisBitti(); if (bt != (i == 3) || yi.Yardim != 3 - i) Fail("iniş üç galibiyette bitmeli: " + i + " / " + yi.Yardim); }
            if (yi.Iniste || yi.InisBitti()) Fail("iniş bir kez bitmeli");
            yi.YardimIsle(false); yi.YardimIsle(true); if (yi.InisBitti()) Fail("biten iniş kayıptan sonra dönmemeli");
        }
        var st = Match.KariyerRakip(0); float k = Ilerleme.YardimK(3);
        var m3 = new Match(5, new MatchOptions { easy = true, stil = st, target = 5, yardim = 3 });
        var mu = new Match(5, new MatchOptions { easy = false, stil = UstaYolu.Rakip(0), target = 5, yardim = 3 });
        if (Math.Abs(m3.stil.hiz - st.hiz * k) > 1e-5 || Math.Abs(m3.stil.hata - st.hata / k) > 1e-5 || st.hiz != Match.KariyerRakip(0).hiz) Fail("yardım rakibi ×k yumuşatmalı, kaynak tarz değişmez");
        if (mu.stil.hiz != UstaYolu.Rakip(0).hiz) Fail("Usta yolunda yardım yok");
        int w0 = 0, w4 = 0, n = 20;
        for (int m = 0; m < n; m++)
            foreach (int y in new[] { 0, Ilerleme.YARDIM_AZAMI })
            {
                var M = new Match(700 + m, new MatchOptions { easy = true, stil = Match.KariyerRakip(3), target = 11, yardim = y }); int guard = 0;
                while (!M.over && guard++ < 60 * 60 * 30) { Bot(M, 1f / 60f, .035); M.Update(1f / 60f); M.events.Clear(); }
                if (M.sc[0] > M.sc[1]) { if (y == 0) w0++; else w4++; }
            }
        if (w4 < w0 + n / 5) Fail("en üst yardım zayıf botun galibiyetini artırmıyor: %" + 100 * w0 / n + " → %" + 100 * w4 / n);
        Console.WriteLine("yardım: zayıf bot (pHit .035) Tur 1/4 Kolay 11 sayı %" + 100 * w0 / n + " → %" + 100 * w4 / n + " (kademe " + Ilerleme.YARDIM_AZAMI + ", k " + Ilerleme.YardimK(Ilerleme.YARDIM_AZAMI) + ")");
    }
    // 2026-10-29 (yasin: "file önü smaç, drive ve fake trickshot'larda oyun dinamiği değişmeli"): Match.Baski iki yönlü,
    // baskıyla dönen rakip topu oyuncuya daha kısa (fileye yakın) gelir: rastgele bot gevşek topu sayıya çeviremediği için
    // sayı oranı değil, mekanik etki ölçülür (yakalama noktasının fileye uzaklığı, baskısız dönüşe göre); drive düellosu
    // hızlanır (+%5/drive, ≤ %20); file önü kill "FİLE ÖNÜ SAYISI" yazar ve "Kıl payı" (Kurtaris) çıkarmaz.
    static void Baskilar()
    {
        int opZor = 0, benZor = 0, zorN = 0, normN = 0; float zorUz = 0, normUz = 0; int killSayi = 0, killKurtaris = 0, driveTepe = 0; float driveHizTepe = 0;
        for (int m = 0; m < 30; m++)
        {
            var M = new Match(4100 + m, new MatchOptions { easy = true, stil = Match.KariyerRakip(1), target = 11 }); int guard = 0; Intercept son = null, onceki = null;
            while (!M.over && guard++ < 60 * 60 * 30)
            {
                Bot(M, 1f / 60f, .12); M.Update(1f / 60f);
                if (M.icpt != null && M.icpt != son)
                {
                    onceki = son; son = M.icpt; if (son.zor) { if (son.who == "op") opZor++; else benZor++; }
                    if (son.who == "me" && onceki != null && onceki.who == "op" && M.s != null) { float uz = Math.Abs(son.y - Court.NET); if (onceki.zor) { zorN++; zorUz += uz; } else { normN++; normUz += uz; } }
                }
                if (M.s != null && M.s.vurus == "drive") { driveTepe = Math.Max(driveTepe, M.driveSeri); if (M.driveSeri >= 2) driveHizTepe = Math.Max(driveHizTepe, M.s.Speed); }
                foreach (var e in M.events)
                {
                    if (e.kind == Ev.Kurtaris && M.s != null && M.s.vurus == "kill") killKurtaris++;
                    if (e.kind != Ev.Point) continue;
                    if (e.text == "FİLE ÖNÜ SAYISI") killSayi++;
                }
                M.events.Clear();
            }
        }
        float zu = zorN > 0 ? zorUz / zorN : 0, nu = normN > 0 ? normUz / normN : 0;
        if (opZor == 0 || benZor == 0) Fail("Baskı iki yönlü olmalı (rakip " + opZor + ", ben " + benZor + ")");
        if (zorN < 20 || zu >= nu - .3f) Fail("Baskıyla dönen rakip topu fileye daha yakın gelmeli (" + zu.ToString("F2") + " m, baskısız " + nu.ToString("F2") + " m, n " + zorN + ")");
        if (killSayi == 0) Fail("File önü kill sayısı \"FİLE ÖNÜ SAYISI\" yazmalı");
        if (killKurtaris > 0) Fail("File önü kill'de \"Kıl payı\" olmamalı (" + killKurtaris + ")");
        if (driveTepe < 2) Fail("Drive düellosu oluşmalı (en uzun seri " + driveTepe + ")");
        Console.WriteLine("baskı: 30 maç, rakip baskıda " + opZor + " · ben " + benZor + " · baskılı dönüş fileden " + zu.ToString("F2") + " m (baskısız " + nu.ToString("F2") + " m) · file önü sayısı " + killSayi + " · drive serisi en çok " + driveTepe + " (hız tepe " + driveHizTepe.ToString("F1") + " m/s)");
    }
    // Usta botu (Denge.UstaKos ile aynı): rakip vurduktan ~0,25 sn sonra topun alınacağı yere (±30 cm), vuruştan sonra ortaya.
    static Shuttle kosTop; static float kosGecik;
    static void UstaKos(Match M) { UstaKos(M, .25f); }
    static void UstaKos(Match M, float gec0)
    {
        if (M.s == null || M.s.dead) return;
        if (M.s != kosTop) { kosTop = M.s; kosGecik = (float)(gec0 + rng.NextDouble() * .12); if (M.s.from == "me") M.RunTo(Court.MID, Court.NET + 3.3f, .8f); }
        if (M.s.from == "op" && kosGecik > 0 && M.clock - M.opHitAt >= kosGecik && M.icpt != null && M.icpt.who == "me")
        { kosGecik = -1; M.RunTo(M.icpt.x + (float)(rng.NextDouble() - .5) * .6f, M.icpt.y + (float)(rng.NextDouble() - .5) * .6f, 1.2f); }
    }

    // İlk açılış: 3 adım (kısa servis, clear, smaç), her biri izle → dene → maçtaki gibi; sonra 5 sayılık Kolay ilk maç.
    static void Antrenman()
    {
        var M = new Match(9, new MatchOptions { easy = false, ogr = true, ogrKisa = true });
        if (M.ogr.liste.Count != 3 || !M.easy) Fail("ilk antrenman 3 adım ve Kolay olmalı");
        var adlar = M.ogr.liste.Select(a => a.bas).ToArray(); string iz = DersOyna(M);
        if (!M.ogr.macaGec) { Fail("antrenman bitmedi, adım " + M.ogr.i + " " + iz); return; }
        if (M.realClock > 75) Fail("ilk antrenman kısa kalmalı: " + M.realClock.ToString("0") + " s");
        var I = new Match(10, new MatchOptions { easy = true, ilk = true, target = 21 });
        if (I.target != 5) Fail("ilk maç 5 sayı değil");
        Console.WriteLine("antrenman: " + string.Join(" → ", adlar) + ", " + M.realClock.ToString("0") + " s; ilk maç " + I.target + " sayı " + (I.easy ? "Kolay" : "Usta"));
    }
    // Oyun gösterim için donukken düğmeler: görevde "Bitir" (donuk topta ve gösterimden önce), derste "Geç" ve "Göster".
    static void DonukDugme()
    {
        int gorev = 0, ders = 0; Action<Match, int> ilerle = (M, n) => { for (int i = 0; i < n; i++) { M.Update(1f / 60f); M.events.Clear(); } };
        foreach (var d in Dril.Liste)
        {
            Func<Match> kur = () => new Match(35, new MatchOptions { easy = true, ogr = true, dril = d, target = 5 });
            var M = kur(); for (int i = 0; i < 60 * 20 && !M.ogr.dur; i++) ilerle(M, 1); if (!M.ogr.dur) continue;   // gösterimi olmayan görev (servis, split, çeşit)
            gorev++; ilerle(M, 30); if (!M.ogr.dur) Fail(d.id + ": gösterim kendiliğinden çözüldü");
            M.DrilBitir(); ilerle(M, 150); if (!M.ogr.macaGec) Fail(d.id + ": gösterim donukken Bitir görevi bitirmedi");
            M = kur(); ilerle(M, 30); if (M.ogr.dur) continue; M.DrilBitir(); ilerle(M, 150); if (!M.ogr.macaGec) Fail(d.id + ": ilk toptan önce Bitir görevi bitirmedi");
        }
        foreach (var v in Rehber.LISTE)
        {
            Func<int, Match> kur = asama => { var M = new Match(36, new MatchOptions { ogr = true, ders = new[] { v.id, "clear" } }); if (asama == 1) M.DersDokun(); for (int i = 0; i < 60 * 20 && !M.ogr.dur; i++) ilerle(M, 1); return M; };
            for (int asama = 0; asama < 2; asama++)
            {
                var M = kur(asama); if (!M.ogr.dur) continue; ders++;
                M.DersGec(); ilerle(M, 1); if (M.ogr.i != 1 || M.ogr.dur) Fail(v.id + ": donukken Geç sonraki vuruşa geçmedi (basamak " + asama + ")");
                M = kur(asama); M.DersIzle(); ilerle(M, 1); if (M.ogr.i != 0 || M.ogr.asama != 0 || M.ogr.dur) Fail(v.id + ": donukken Göster baştan göstermedi (basamak " + asama + ")");
            }
        }
        foreach (var v in Rehber.LISTE) if (v.gorev != null && Dril.Bul(v.gorev) == null) Fail("rehber " + v.id + ": görev yok " + v.gorev);
        foreach (var d in Dril.Liste) if (Rehber.GorevNasil(d.id) == null && d.id != "kose" && d.id != "savunma" && d.id != "cesit") Fail(d.id + ": görev kartının tek satırı rehberde yok");
        if (gorev < 5 || ders < 40) Fail("donuk düğme denetimi az örnek gördü: " + gorev + " görev, " + ders + " ders");
        Console.WriteLine("Donukken düğmeler: " + gorev + " görevde Bitir, " + ders + " ders anında Geç ve Göster çalışıyor");
    }
    // Dersi gösterileni aynen taklit eden bir oyuncuyla oynar. Dönen: vuruş vuruş ne çıktığı.
    static string DersOyna(Match M, bool sesli = false)
    {
        int guard = 0; const float dt = 1f / 60f; var log = new System.Text.StringBuilder(); int no = 0; float bek = 0;
        while (!M.ogr.macaGec && guard++ < 60 * 400)
        {
            var a = M.OgrA(); if (a != null && a.bilgi != null && guard % 30 == 0) M.OgrBilgiGec();
            var v = M.DersV;
            if (v != null && M.ogr.asama > 0)
            {
                var z = Rehber.Yol(v.split ? "orta" : v.jest, M.hizK, M.me.el < 0); var g = Rehber.Girdi(z, 40, M.DersYon());
                if (v.servis != null) { if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null) { bek += dt; if (bek > .5f) { bek = 0; M.SwipeServe(z.x[z.n - 1] - z.x[0], z.y[z.n - 1] - z.y[0], g.speed); } } }
                else if (v.split && !M.split && M.s != null && M.s.from == "op" && (M.ogr.dur || M.clock - M.opHitAt > .1f && M.clock - M.opHitAt < .25f)) { M.OnTouchDown(); M.DersSplitDokun(); }
                else if (M.ogr.dur || M.s != null && M.s.from == "op" && M.HitWindow() && M.icpt != null && M.s.t >= M.icpt.t - .02f && (v.hile == null || M.HileDenetle(v.hile).ok)) M.SwipeShot(g);
            }
            if (a != null && a.drill && M.s != null && M.s.from == "op" && M.HitWindow() && M.icpt != null && M.s.t >= M.icpt.t - .02f && M.ogr.cagri != null) M.SwipeShot(new SwipeInput { dx = 0, dy = -200, speed = M.ogr.cagri == "drop" ? .4f : M.ogr.cagri == "clear" ? 1.1f : 2.4f, R = 40, dist = 5, side = 1 });
            M.Update(dt); M.events.Clear();
            if (M.dersNo != no && M.dersSonuc != null) { no = M.dersNo; var r = M.dersSonuc; log.Append(" [" + (v != null ? v.id : "?") + " " + M.ogr.asama + " " + (M.dersTuttu ? "✓" : "✗ " + M.dersIpucu) + " " + Rehber.Cikan(r) + " sp" + r.sp.ToString("0.00") + (r.bh ? " bh" : "") + (r.rth ? " rth" : "") + (r.capraz ? " çpr" : "") + " dn" + r.dn.ToString("0.0") + " z" + (M.s != null ? M.s.hz.ToString("0.0") : "-") + "]"); }
        }
        return log.ToString();
    }

    // Vuruş rehberi (2026-12-26, yasin: "Her vuruşun nasıl yapılacağı eksiksiz şekilde öğrenilebilmeli"). (1) Tamlık: oyunun
    // çıkarabildiği her tür rehberde; (2) dürüstlük: her vuruşun gösterimi gerçekten o vuruşu çıkarır, aynen taklit eden oyuncu dersi
    // sağ ve sol elle, üç tohumda da ıskasız bitirir; (3) hız ölçülmüş oyuncuda (hizK) da.
    static void Rehberim()
    {
        var L = Rehber.LISTE; Rehber.Bul(null); int basarisiz = 0;
        foreach (var t in new[] { "clear", "drop", "smash", "jump", "drive", "kill", "block", "lift", "push" }) if (!L.Any(v => v.tip != null && v.tip.Contains(t))) Fail("rehberde yok: " + t);
        foreach (var t in Match.SERVIS.Keys) if (!L.Any(v => v.servis == t)) Fail("rehberde servis yok: " + t);
        foreach (var t in Aldatma.Liste) if (!L.Any(v => v.hile == t.id)) Fail("rehberde aldatma yok: " + t.id);
        foreach (var d in Dril.Liste) if (d.id != "cesit" && d.id != "kose" && !L.Any(v => v.gorev == d.id)) Fail("göreve bağlı vuruş yok: " + d.id);
        foreach (var v in L)
        {
            if (v.gorev != null && Dril.Bul(v.gorev) == null) Fail("rehber görevi yok: " + v.id + " → " + v.gorev);
            if (v.hile == null && v.nasil.Length > 60) Fail("rehber 'nasıl' uzun (" + v.nasil.Length + "): " + v.id);
            if (!Rehber.Grup(v.grup).sira.Contains(v.id)) Fail("rehber: bölüm sırasında yok " + v.id);
        }
        foreach (var g in Rehber.GRUP) foreach (var x in g.sira) if (Rehber.Bul(x) == null && x != "cagri" && !Match.OGR_BILGI.Any(b => b.bilgi == x)) Fail("rehber: bilinmeyen adım " + x);
        float enUzun = 0; int oyn = 0;
        foreach (bool sol in new[] { false, true })
            foreach (float k in new[] { 1f, .8f, 1.3f })
                foreach (int tohum in new[] { 5, 77, 901 })
                    foreach (var v in L)
                    {
                        if (k != 1 && tohum != 5) continue;
                        var M = new Match(tohum, new MatchOptions { ogr = true, ders = new[] { v.id }, solak = sol, hizK = k }); string iz = DersOyna(M); oyn++;
                        if (!M.ogr.macaGec || iz.Contains("✗") || iz.Split('✓').Length != 4) { basarisiz++; if (basarisiz <= 40) Fail("rehber " + v.id + (sol ? " solak" : "") + " k" + k + " tohum " + tohum + (M.ogr.macaGec ? "" : " BİTMEDİ") + ":" + (iz.Length > 420 ? iz.Substring(0, 420) : iz)); }
                        enUzun = Math.Max(enUzun, M.realClock);
                    }
        var A = Rehber.Adimlar("arka", null); if (!A.Contains("nefes") || A[A.Count - 1] != "cagri") Fail("arka saha bölümü bilgi adımlarıyla gelmeli");
        A = Rehber.Adimlar("arka", new HashSet<string> { "clear", "atak_clear", "drop", "capraz_drop", "slice", "smac", "capraz_smac", "dik_smac" }); if (A.Contains("nefes") || A[0] != "guc" || A[1] != "sicra") Fail("öğrenilen adımlar atlanmalı: " + string.Join(",", A));
        // yanlış hareket → doğru düzeltme
        { var M = new Match(5, new MatchOptions { ogr = true, ders = new[] { "smac" } }); int guard = 0; while (!(M.ogr.asama == 1 && M.ogr.dur) && guard++ < 3000) { M.Update(1f / 60f); M.events.Clear(); } M.SwipeShot(new SwipeInput { dy = -100, speed = .4f, R = 40 }); if (M.dersTuttu || M.dersIpucu != "Yavaş kaldın: daha hızlı kaydır" || Rehber.Cikan(M.dersSonuc) != "Drop") Fail("ders ipucu: " + M.dersIpucu + " / " + Rehber.Cikan(M.dersSonuc)); }
        // bütün bölümler baştan sona
        foreach (var g in Rehber.GRUP) { var M = new Match(31, new MatchOptions { ogr = true, ders = Rehber.Adimlar(g.id, null).ToArray(), dersBolum = g.id }); string iz = DersOyna(M); if (!M.ogr.macaGec || M.ogr.ogrenilen.Count != Rehber.Gruptan(g.id).Count) Fail("bölüm bitmedi: " + g.id + " adım " + M.ogr.i + " öğrenilen " + M.ogr.ogrenilen.Count + iz.Substring(Math.Max(0, iz.Length - 300))); else Console.WriteLine("  bölüm " + g.ad + ": " + M.ogr.ogrenilen.Count + " vuruş, taklit eden oyuncuda " + M.realClock.ToString("0") + " s"); }
        // hız göstergesinin hedefi gösterimin kendi hızını içerir
        // İzi olan vuruş dokunuş sayılmasın (2026-12-27: smaç kaydırması 80 ms, süreyle ayrılınca iz yerine dokunuş halkası çiziliyordu)
        foreach (var v in L) foreach (var hk in new[] { .7f, 1f, 1.6f }) if (Rehber.Yol(v.jest, hk).Dokunus != (v.jest == "dokun")) Fail("gösterim yanlış türde: " + v.id + " (" + v.jest + ")");
        foreach (var v in L) { var ar = Rehber.HizAralik(v); if (ar == null) continue; float sp = Rehber.Girdi(Rehber.Yol(v.jest), 40).speed; if (sp < ar[0] || sp > ar[1]) Fail("hız hedefi gösterimle uyuşmuyor: " + v.id + " " + sp); }
        // koç: ilk maçta yeni vuruşları kendi topunda önerir, bilinenleri önermez
        { var M = new Match(12, new MatchOptions { easy = true, stil = Match.KariyerRakip(1), target = 5 }); var gor = new HashSet<string>(); int guard = 0; while (!M.over && guard++ < 60 * 60 * 10) { var kv = M.KocOner(id => id == "smac"); if (kv != null) { gor.Add(kv.id); if (kv.id == "smac") Fail("koç bilinen vuruşu önerdi"); } Bot(M, 1f / 60f, .1); M.Update(1f / 60f); M.events.Clear(); } if (gor.Count < 3) Fail("koç az öneri: " + string.Join(",", gor)); }
        // Nasıl oynanır sahnesi: aynı vuruşu durmadan gösterir
        { var M = new Match(3, new MatchOptions { ogr = true, dersDongu = true, ders = new[] { "clear" } }); int n = 0, no = 0; for (int i = 0; i < 60 * 60; i++) { M.Update(1f / 60f); M.events.Clear(); if (M.dersNo != no) { no = M.dersNo; if (M.dersTuttu) n++; } } if (n < 8 || M.ogr.i != 0) Fail("sahne döngüsü: 60 sn'de " + n + " gösterim"); }
        Console.WriteLine("rehber: " + L.Length + " vuruş, " + oyn + " ders, tutmayan " + basarisiz + "; en uzun vuruş dersi " + enUzun.ToString("0") + " s");
    }

    // Geç okuma (2026-12-27, Core/Okuma): (1) kapalıyken okuma birebir eski; (2) açıkken rehberdeki her gösterim yine istenen vuruşu
    // çıkarır; (3) bekleme kuralları: düz kaydırma MS'de, kalkışta ve pencere kapanırken hemen, topun üstünde duran parmak beklenir, yay
    // ve V hareket bitene dek; (4) hız: parmağın durduğu kareler ve topa koşturan sürükleme hızı düşürmez; (5) 30, 60 ve 120 kare aynı tür.
    static void GecOkumalar()
    {
        bool once = GecOku.Acik; GecOku.Acik = false; var eski = Rehber.LISTE.Select(v => Rehber.Girdi(Rehber.Yol(v.jest), 40)).ToArray();
        GecOku.Acik = true; int f0 = fails; Rehberim(); if (fails > f0) Fail("geç okuma açıkken rehber gösterimleri tutmuyor");
        for (int i = 0; i < eski.Length; i++) { var y = Rehber.Girdi(Rehber.Yol(Rehber.LISTE[i].jest), 40); if (Rehber.LISTE[i].jest != "v" && !eski[i].tap && Math.Abs(y.speed - eski[i].speed) > .12f * Math.Max(.4f, eski[i].speed)) Fail("geç okuma sabit hızlı kaydırmanın hızını değiştirdi: " + Rehber.LISTE[i].id + " " + eski[i].speed + " → " + y.speed); }
        GecOku.Acik = false; for (int i = 0; i < eski.Length; i++) { var y = Rehber.Girdi(Rehber.Yol(Rehber.LISTE[i].jest), 40); if (y.speed != eski[i].speed || y.dx != eski[i].dx || y.dy != eski[i].dy || y.curved != eski[i].curved || y.kirik != eski[i].kirik) Fail("kapalıyken okuma değişti: " + Rehber.LISTE[i].id); }
        var g = new GecOku(); Func<float, float, bool> bas = (d, R) => { g.Basla(1000, d, R, 1); return true; };
        if (g.Vur(1000, 200, 0, false, true, true)) Fail("beklemeyen okuma vurdu");
        bas(10, 40); if (g.Vur(1030, 100, 0, false, false, false) || !g.Vur(1060, 100, 0, false, false, false)) Fail("düz kaydırma 60 ms'de vurmalı");
        bas(10, 40); if (!g.Vur(1033, 160, 0, false, false, false)) Fail("uzun ve hızlı kaydırma beklememeli");
        bas(10, 40); if (!g.Vur(1005, 30, 0, false, true, false) || !g.Vur(1005, 5, 0, true, false, true)) Fail("parmak kalkınca ya da pencere kapanırken hemen vurmalı");
        bas(10, 40); if (g.Vur(1400, 6, 400, false, false, false) || g.kaydi) Fail("topun üstünde duran parmak vuruş değil"); if (g.Vur(1430, 60, 0, false, false, false) || !g.Vur(1470, 90, 0, false, false, false) || !g.kaydi) Fail("tut-kaydırda süre kaymayla başlamalı");
        bas(10, 40); if (g.Vur(1100, 140, 0, true, false, false) || !g.Vur(1171, 200, 0, true, false, false)) Fail("yay beklenmeli, en çok " + GecOku.MS_DONUS + " ms");
        bas(10, 40); if (!g.Vur(1024, 90, 30, false, false, false)) Fail("hareket bittiyse beklenmemeli"); if (g.d != 10 || g.R != 40) Fail("isabet ilk temastan okunmalı");
        Func<float, float[], float> hiz = (kare, sinir) => { var X = new List<float>(); var Y = new List<float>(); var T = new List<float>(); for (float t = 0; t <= sinir[0] + sinir[1] + sinir[2]; t += 1000 / kare) { float s = Math.Min(t, sinir[0]), v = Math.Max(0, Math.Min(t - sinir[0], sinir[1])); X.Add(100 + s * .35f); Y.Add(400 - v * 2.4f); T.Add(t); } float dx, dy, sp; GecOku.Kiris(X.ToArray(), Y.ToArray(), T.ToArray(), X.Count, out dx, out dy, out sp); return sp; };
        foreach (var kare in new[] { 30f, 60f, 120f }) { float a = hiz(kare, new[] { 0f, 85f, 0f }), b = hiz(kare, new[] { 0f, 85f, 50f }), c = hiz(kare, new[] { 280f, 85f, 0f }); if (a < 1.9f || b < 1.7f || c < 1.7f) Fail("geç okuma hızı " + kare + " karede düşük: düz " + a + " durunca " + b + " sürükleyince " + c); }
        foreach (var v in Rehber.LISTE) { var z = Rehber.Yol(v.jest); bool d = GecOku.Donuyor(z.x, z.y, z.n), bek = v.jest == "yay" || v.jest == "yavasyay" || v.jest == "tersyay" || v.jest == "v"; if (d != bek) Fail("dönüş sezgisi " + v.jest + " " + d); }
        // pencere kapanmadan vurulur: her karede sorulunca bekleme hiçbir topta erişimi aşmaz
        { int kac = 0, top = 0; for (int th = 1; th <= 6; th++) foreach (bool kolay in new[] { true, false }) { var M = new Match(th * 31, new MatchOptions { easy = kolay, target = 5 }); Shuttle son = null, vur = null; int guard = 0; while (!M.over && guard++ < 60 * 400) { M.Update(1f / 60f); M.events.Clear(); if (M.s == null || M.s.from != "op") { if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null) M.SwipeServe(0, -200, 1.8f); continue; }
            if (M.HitWindow()) { if (son != M.s) { son = M.s; top++; } if (vur != M.s && M.BeklemeBiter(1f / 60f * 1.5f * M.pencereK, false)) { vur = M.s; if (guard % 3 == 0) M.SwipeShot(new SwipeInput { dy = -150, speed = 1.2f, R = 40, dist = 10 }); } } else if (son == M.s && vur != M.s) { kac++; vur = M.s; } } }
          if (kac * 50 > top) Fail("bekleyen vuruş pencereyi kaçırdı: " + kac + "/" + top); Console.WriteLine("geç okuma: " + Rehber.LISTE.Length + " gösterim, son ana kadar beklenen " + top + " topun kaçanı " + kac); }
        GecOku.Acik = once;
    }

    // Kişiye göre nişan (2026-12-27, Core/Nisan): (1) hesap iki tarzı ayırır, küçük sapmada ve az ya da dağınık örnekte nişanı değiştirmez;
    // (2) kayıt el değişince geçersiz; (3) derste adım: altı top (üçü durarak), hedef sol/orta/sağ, tutmayan kaydırma sayılmaz, öğrenilen
    // vuruşa yazılmaz; (4) ilk açılış dersi yalnız istenince uzar.
    static void Nisanlar()
    {
        Func<float, float, float, int, int, NisanOlcu> olc = (w, b, sd, n, th) => { var z = new Random(th); var l = new List<NisanOrnek>(); for (int i = 0; i < n; i++) { float yer = new[] { -17f, -5f, 8f }[i % 3], top = new[] { -24f, -7.6f, 10.4f }[i % 3]; l.Add(new NisanOrnek { yer = yer, top = top, parmak = yer + w * (top - yer) + b + (float)((z.NextDouble() + z.NextDouble() + z.NextDouble() - 1.5) * 2 * sd) }); } return NisanOlcu.Hesapla(l); };
        double wy = 0, wt = 0, by = 0; for (int i = 0; i < 200; i++) { wy += olc(0, 0, 4, 6, i).w; wt += olc(1, 0, 4, 6, i).w; by += olc(0, 5, 4, 6, i).b; } wy /= 200; wt /= 200; by /= 200;
        if (wy > .2 || wt < .55 || by < 3 || by > 5.5) Fail("nişan hesabı: yerden " + wy + " toptan " + wt + " kayma " + by);
        if (olc(1, 0, 0, 4, 1).var || olc(0, 0, 40, 6, 3).var && olc(0, 0, 40, 6, 4).var && olc(0, 0, 40, 6, 5).var) Fail("az ya da dağınık örnek ölçü vermemeli");
        var o = olc(1, 4, 1, 6, 9); var k = NisanOlcu.Oku(o.Yaz(false), false); if (!k.var || Math.Abs(k.w - o.w) > .01f || Math.Abs(k.b - o.b) > .01f || NisanOlcu.Oku(o.Yaz(false), true).var || NisanOlcu.Oku("", false).var || NisanOlcu.Oku("5;x;sag", false).var) Fail("nişan kaydı");
        foreach (bool sol in new[] { false, true })
        {
            var M = new Match(11, new MatchOptions { ogr = true, ders = new[] { "nisan" }, solak = sol }); var hedef = new List<float>(); int no = 0, guard = 0; bool yanlis = false; Shuttle son = null;
            while (!M.ogr.macaGec && guard++ < 60 * 120)
            {
                M.Update(1f / 60f); M.events.Clear(); if (M.DersGosterim) Fail("nişan ölçümünde gösterim olmamalı");
                bool vur = M.ogr.dur || M.ogr.asama == 2 && M.HitWindow() && M.icpt != null && M.s.t >= M.icpt.t - .02f; if (!vur || M.s == son || M.DersV == null) continue; son = M.s; var h = M.NisanAlan(); if (h == null) { Fail("nişan hedefi yok"); break; }
                bool y = !yanlis; yanlis = true; if (!y) hedef.Add((h[0] + h[1]) / 2 - Court.MID); if (h[0] < Court.SL || h[1] > Court.SR) Fail("nişan hedefi çizginin dışında");
                M.SwipeShot(new SwipeInput { dx = 10, dy = y ? 120 : -150, speed = 1.1f, R = 40 }); if (M.dersNo != no) { no = M.dersNo; if (M.dersTuttu) M.ogr.nisan.Add(new NisanOrnek { yer = 5 * no, top = 8 * no, parmak = 8 * no }); }
            }
            if (!M.ogr.macaGec || hedef.Count != Match.NISAN_TOP || hedef.Count(x => x < -1) != 2 || hedef.Count(x => x > 1) != 2 || !M.ogr.nisanBitti || M.ogr.nisan.Count != 6 || M.ogr.ogrenilen.Count != 0) Fail("nişan adımı: bitti " + M.ogr.macaGec + " hedef " + string.Join(" ", hedef.Select(x => x.ToString("0.0"))) + " örnek " + M.ogr.nisan.Count);
        }
        { var a = new Match(3, new MatchOptions { ogr = true, ogrKisa = true }); var b = new Match(3, new MatchOptions { ogr = true, ogrKisa = true, nisanDers = true }); if (a.ogr.liste.Count != Rehber.ILK.Length || b.ogr.liste.Count != Rehber.ILK.Length + 1 || !b.ogr.liste[b.ogr.liste.Count - 1].v.nisan) Fail("ilk açılış dersinde nişan adımı"); }
        Console.WriteLine("nişan: yerden nişanlayanda pay " + wy.ToString("0.00") + ", topu görüntüsünden nişanlayanda " + wt.ToString("0.00") + ", 5° kaymada " + by.ToString("0.0") + "°");
    }

    // Kariyer: kazanınca "Sıradaki: {yer}", kaybedince "Tekrar dene", serbest maçta "Bir maç daha".
    static void Kariyer()
    {
        // 2026-10-26: Tur 1 bitince sıradaki Asya Turu'nun ilk basamağı (genel indeks 6); oynanacak yeni basamak yoksa -1.
        string a = Career.AgainLabel(true, true, 1), b = Career.AgainLabel(true, false, 1), c = Career.AgainLabel(false, true, 0), d = Career.AgainLabel(true, true, 6), e = Career.AgainLabel(true, true, -1);
        Console.WriteLine("düğmeler: '" + a + "' / '" + b + "' / '" + c + "' / Tur 1 sonrası '" + d + "' / hepsi bitti '" + e + "'");
        if (a != "Sıradaki: Okul turnuvası" || b != "Tekrar dene" || c != "Bir maç daha" || d != "Sıradaki: Jakarta" || e != "Bir maç daha") Fail("kariyer düğme etiketi");
        var p = new Ilerleme(); var r = p.Isle(0, true, false, 5, 3, 5); if (!r.ilkGalibiyet || !r.not.Contains("Okul turnuvası") || p.Siradaki() != 1) Fail("kariyer basamağı açılmadı: " + r.not);
        { string ra = KariyerVeri.Rakip(1).isim; if (ra != null && !r.not.Contains(ra)) Fail("açılan basamak notu Sıradaki düğmesiyle aynı rakip adını yazmalı (" + ra + "): " + r.not); }   // 2026-12-04
        r = p.Isle(1, false, false, 2, 5, 5); if (p.Siradaki() != 1 || !r.not.Contains("bekliyor")) Fail("kayıpta basamak notu: " + r.not);
    }

    // Ekipman: (1) gsHesap çarpanları HTML'den node ile ölçülen değerlerle aynı; (2) aynı tohum ve bot girdisiyle ağır raket +
    // tam seviye smaç çıkış hızını artırır; (3) 21 sayılık yenilgi ödülü 15·3,5 = 52,5 → 53 Tüy (JS yuvarlaması).
    static void Ekipman()
    {
        var g = new Gear(new BellekKayit(), 0); g.raket = "agir"; g.tel = 22; g.bileklik = "agir"; g.bant = "odak"; g.kumas = "nefes";   // 2026-10-26: v1 "beyaz" forması = Nefes alan kumaşı
        foreach (var k in g.eko.sv.Keys.ToList()) g.eko.sv[k] = 10;
        // 2026-10-26: raket taban katkısı yalnız nötr değere, raket eksisi Sv 10'da %40 küçülür (Core/Gear.Hesap; tasarım §4.5).
        // HTML dondurulduğu için (yeni özellik yalnız Unity'de) beklenen değerler artık HTML'den değil bu kuraldan; ilk dört
        // (güç, kontrol, drive, tatlı) değişti, gerisi eski HTML ölçümüyle aynı. Eski HTML: 1.31551, 1.11042, .95645, 1.35557.
        var r = g.Hesap(); float[] html = { 1.25287f, 1.04006f, .94267f, 1.31231f, .82788f, .78f, 1, 4, .85f, 1.06f, 1.04f, 1.448f, 1, .86957f };
        float[] cs = { r.guc, r.kontrol, r.hiz, r.tatli, r.ton, r.kafa, r.kenar, r.akis, r.yavas, r.rakip, r.kosu, r.enerji, r.toparla, r.yorK };
        for (int i = 0; i < cs.Length; i++) if (Math.Abs(cs[i] - html[i]) > 1e-4) Fail("ekipman çarpanı " + i + ": " + cs[i] + " ≠ HTML " + html[i]);
        float notr = SmacHizi(null), agir = SmacHizi(r);
        Console.WriteLine("ekipman: smaç çıkış hızı nötr " + notr.ToString("0.0") + " m/s, ağır raket + 10. seviye " + agir.ToString("0.0") + " m/s (guc ×" + r.guc.ToString("0.00") + ")");
        if (!(agir > notr * 1.1f)) Fail("ağır raket smacı hızlandırmadı");
        var o = new Gear(new BellekKayit(), 0); o.eko.gun = "x"; var od = o.Odul(false, false, 21, true, 0, 0, DateTime.Now);
        if (od.tuy != 53) Fail("21 sayılık yenilgi ödülü 53 Tüy olmalı (JS Math.round): " + od.tuy);
    }
    // Menü gezintisi (Core/Gezinti, 2026-10-26): sayfa yığını, geri sırası, sekme değişince yığın boşalır.
    static void Gezintiler()
    {
        var g = new Gezinti();
        if (g.sekme != Sekme.Oyna || g.Geri()) Fail("gezinti Oyna'da başlamalı, geri bir şey yapmamalı");
        g.Ac(Gezinti.AYAR); g.Ac(Gezinti.NASIL); g.Ac(Gezinti.NASIL);
        if (g.Derinlik != 2 || g.Ust != Gezinti.NASIL) Fail("aynı sayfa iki kez yığına girdi: " + g.Derinlik);
        g.Geri(); if (g.Ust != Gezinti.AYAR) Fail("geri Ayarlar'a dönmeli");
        g.Geri(); if (g.Derinlik != 0 || g.sekme != Sekme.Oyna) Fail("geri yığını boşaltmalı");
        g.SekmeSec(Sekme.Kariyer); g.Ac(Gezinti.HIZLI); if (!Gezinti.AltSayfa(g.Ust)) Fail("Hızlı maç alt sayfa olmalı");
        if (!g.SekmeSec(Sekme.Soyunma) || g.Derinlik != 0) Fail("sekme değişince yığın boşalmalı");
        if (!g.Geri() || g.sekme != Sekme.Oyna) Fail("Oyna dışındaki sekmeden geri Oyna'ya dönmeli");
        Console.WriteLine("gezinti: yığın, geri sırası ve sekme değişimi tamam");
    }
    // HTML → Unity devri: kabuğun yazdığı HTML değerleri bir kez kabul edilir, bayrak konur, ikinci açılış dokunmaz.
    static void Devirler()
    {
        var k = new BellekKayit();
        k.Set("tuytop_v2", "{\"rally\":23.0,\"wins\":7,\"kariyer\":9,\"gorev\":-2,\"fazla\":1}"); k.Set("tuytop_len", "len11"); k.Set("tuytop_gear", "bozuk{"); k.Set("tuytop_puan", "5");
        k.Set("tuytop_ekonomi", "{\"tuy\":340}");
        int n = Devir.Kabul(k);
        if (n != 5) Fail("devralınan anahtar sayısı 5 olmalı: " + n);
        var b = Json.Obj(Json.Parse(k.Get("tuytop_v2")));
        if (b == null || Json.Num(b, "rally", -1) != 23 || Json.Num(b, "wins", -1) != 7 || Json.Num(b, "kariyer", -1) != Match.KARIYER.Length || Json.Num(b, "gorev", -1) != 0 || !Json.Bool(b, "sampiyon", false) || b.ContainsKey("fazla"))
            Fail("tuytop_v2 normalize edilmedi: " + k.Get("tuytop_v2"));
        if (k.Get("tuytop_gear") != "{}") Fail("bozuk tuytop_gear {} olmalı: " + k.Get("tuytop_gear"));
        if (k.Get("tuytop_ekonomi") != "{\"tuy\":340}") Fail("geçerli ekonomi değişti");
        if (k.Get("tuytop_puan") != "3") Fail("puan sayacı 0..3: " + k.Get("tuytop_puan"));
        if (k.Get(Devir.BAYRAK) == null) Fail("devir bayrağı konmadı");
        k.Set("tuytop_v2", "{\"rally\":99}"); if (Devir.Kabul(k) != -1 || k.Get("tuytop_v2") != "{\"rally\":99}") Fail("devir ikinci kez çalıştı");
        var bos = new BellekKayit(); if (Devir.Kabul(bos) != 0 || bos.Get(Devir.BAYRAK) == null) Fail("HTML verisi yokken de bayrak konmalı");
        var g = new Gear(k, 7); if (g.eko == null) Fail("devirden sonra Gear açılmadı");
        Console.WriteLine("devir: 5 HTML anahtarı kabul, bayrak, ikinci açılış dokunmadı");
    }
    // Maç sonu özeti ve puan koşulu (HTML ozetKart/ozetIpucu/puanBak ile aynı kural).
    // 2026-12-28 (yasin: "Kaybetme kısmı da tekrar oynatmaya isteklenfşrmeli."): neden/çare ayrımı, geçen sefere göre ilerleme, en
    // yakın gerçek hedef. Kural: kötüleşme söylenmez, yarısı bitmemiş hedef "yakın" sayılmaz, yazı ile ders aynı şeyi söyler.
    static void KayipKartlari()
    {
        string n, c; KayipKart.Ayir("3 vuruşun dışarı gitti: çizgiden biraz içeriye nişan al.", true, out n, out c);
        if (n != "3 vuruşun dışarı gitti" || c != "Çizgiden biraz içeriye nişan al.") Fail("neden/çare ayrımı: " + n + " | " + c);
        KayipKart.Ayir("Drop: iki adım", true, out n, out c); if (n != "Drop" || c != "İki adım") Fail("Türkçe i büyütme: " + c);
        KayipKart.Ayir("擊球後：早點迎球。", false, out n, out c); if (n != "擊球後" || c != "早點迎球。") Fail("geniş iki nokta: " + n + " | " + c);
        KayipKart.Ayir("Uzun rallide nefesini clear ile topla.", true, out n, out c); if (n == null || c != null) Fail("iki noktasız cümle tek satır kalmalı");
        KayipKart.Ayir(null, true, out n, out c); if (n != null || c != null) Fail("ipucu yoksa satır yok");
        if (KayipKart.Kisa("Vurduktan sonra ortaya dön, topu erken karşıla.") != "Vurduktan sonra ortaya dön.") Fail("kısa çare");
        // ilerleme: yalnız daha çok sayı ve daha az fark, aynı uzunluk, iki maç da kayıp
        if (!KayipKart.Ilerledi(4, 11, 8, 11) || !KayipKart.Ilerledi(1, 5, 3, 5) || !KayipKart.Ilerledi(6, 11, 11, 13)) Fail("ilerleme görülmeli");
        if (KayipKart.Ilerledi(8, 11, 4, 11) || KayipKart.Ilerledi(8, 11, 8, 11) || KayipKart.Ilerledi(11, 8, 9, 11) || KayipKart.Ilerledi(2, 5, 6, 11)) Fail("ilerleme sayılmamalı");
        // hedef
        Func<int, int> bos = i => 0; var h = KayipKart.Sec(5, 12, false, bos, -1); if (h.tur != KayipKart.Tur.Yok) Fail("yarısı bitmemiş sandık yakın hedef sayıldı");
        h = KayipKart.Sec(9, 12, false, bos, -1); if (h.tur != KayipKart.Tur.Sandik || h.Kalan != 3) Fail("sandık hedefi");
        h = KayipKart.Sec(9, 12, false, bos, 5); if (h.tur != KayipKart.Tur.Kupa || h.Kalan != 1) Fail("finalde kaybeden: kupaya 1 galibiyet");
        h = KayipKart.Sec(9, 12, false, bos, 1); if (h.tur != KayipKart.Tur.Sandik) Fail("turun başındaki kupa yakın değil");
        int e0 = Ustalik.SonrakiEsik(0, 0); h = KayipKart.Sec(9, 12, false, i => i == 0 ? e0 - 1 : 0, 3); if (h.tur != KayipKart.Tur.Ustalik || h.cizgi != 0 || h.kademe != 0 || h.Kalan != 1) Fail("ustalık hedefi");
        if (KayipKart.Sec(0, 12, true, bos, 5).tur != KayipKart.Tur.SandikHazir) Fail("hazır sandık önce");
        if (KayipKart.Sec(0, 12, false, i => 100000, -1).tur != KayipKart.Tur.Yok) Fail("biten ustalık hedef olmamalı");
        // genel neden: yazı "topu bırak" derken ders "Savunma" önerilmez; kortuma düşen toplar ayrı neden
        object a; var G = new Match(61, new MatchOptions { easy = true, target = 5 }); if (Dril.Oner(G, false, new Ilerleme()) != null) Fail("genel ipucuna ilgisiz ders: " + Dril.Oner(G, false, new Ilerleme()));
        G.rakipYerSayi = 4; if (Ozet.Ipucu(G, false, out a) != Ozet.YER_IPUCU || (int)a != 4 || Dril.Oner(G, false, new Ilerleme()) != "split") Fail("kortuma düşen toplar: neden ve ders");
        G.rakipFileSayi = 3; if (Ozet.Neden(G) != Ozet.NEDEN_RAKIP_FILE) Fail("belirli neden kortuma düşenden önce");
        // gerçek maçlar: kayıpların kaçında somut neden var (genel cümle seyrek kalmalı) ve her ders var olan bir görev
        int kayip = 0, somut = 0; for (int t = 0; t < 60; t++)
        {
            var M = new Match(1300 + t, new MatchOptions { easy = t % 2 == 0, stil = Match.KariyerRakip(1 + t % 3), target = 11 }); int gd = 0; while (!M.over && gd++ < 60 * 60 * 40) { Bot(M, 1f / 60f, .2); M.Update(1f / 60f); M.events.Clear(); } if (!M.over || M.sc[0] >= M.sc[1]) continue; kayip++;
            if (Ozet.Neden(M) != Ozet.NEDEN_GENEL) somut++; var d = Dril.Oner(M, false, new Ilerleme()); if (d != null && Dril.Bul(d) == null) Fail("ders yok: " + d);
        }
        if (kayip < 5 || somut * 10 < kayip * 8) Fail("kayıpların en az %80'inde somut neden: " + somut + "/" + kayip);
        Console.WriteLine("kayıp kartı: " + kayip + " kayıp, " + somut + " somut neden");
    }

    // 2026-11-07 rakibe özel yenilgi ipucu (Ozet.Ipucu): kova ≥3 ise rakip adıyla tek çare, kendi dışarılarım önce gelir;
    // gerçek yenilgilerde ipucu dağılımı ölçülür: tek cümle %85'i geçmesin (yoksa her kayıpta aynı cümle okunur).
    static void YenilgiIpuclari()
    {
        object a; var R = new Match(4, new MatchOptions { easy = true, stil = Match.KariyerRakip(1), target = 5 });
        R.rakipSmacSayi = 4; R.rakipFileSayi = 1;
        if (!Ozet.Ipucu(R, false, out a).StartsWith("{0} smaçla") || (string)a != R.RakipAd(false)) Fail("rakip smaç kovası ipucu + rakip adı");
        R.rakipFileSayi = 5; if (!Ozet.Ipucu(R, false, out a).StartsWith("{0} file önüne")) Fail("rakip file kovası ipucu");
        R.outsBen = 2; if (!Ozet.Ipucu(R, false, out a).StartsWith("{0} vuruşun dışarı")) Fail("kendi dışarılarım rakip ipucundan önce");
        R.outsBen = 0; R.rakipSmacSayi = 2; R.rakipFileSayi = 2; if (Ozet.Ipucu(R, false, out a).StartsWith("{0} ")) Fail("kova < 3 iken rakip ipucu olmamalı");
        // 2026-11-16 imza ipucu (fikir 07:05 #1): patron imzası geldi ve okunmadıysa kayıpta imza cümlesi her şeyden önce;
        // okunduysa, kazanınca ya da imza gelmediyse eski sıra.
        var P = new Match(5, new MatchOptions { easy = true, stil = Match.KariyerRakip(5), target = 5 }); P.outsBen = 3;
        if (P.stil.patron && P.stil.imza != null)
        {
            if (Ozet.Ipucu(P, false, out a) == Ozet.IMZA_IPUCU) Fail("imza gelmeden imza ipucu");
            P.imzaSay = 2; P.okudun = 1; if (Ozet.Ipucu(P, false, out a) != Ozet.IMZA_IPUCU || !(a is ImzaBilgi)) Fail("okunmayan imza kayıpta ipucu olmalı");
            if (Ozet.Ipucu(P, true, out a) != null) Fail("kazanınca imza ipucu olmamalı");
            // 2026-11-16 (fikir 22:05 #3): imza ipucu çıkan kayıpta ders düğmesi imzanın dersini önerir (3 dışarıya rağmen).
            var imP = KariyerVeri.Imza(P.stil.imza); string beklenen = imP.sira != null ? KariyerVeri.Imza(P.SonImza()).ders : imP.ders;
            P.okudun = 1; if (beklenen == null || Dril.Oner(P, false, null) != beklenen) Fail("imza kaybında ders imzanınki olmalı: " + Dril.Oner(P, false, null) + " / " + beklenen);
            P.okudun = 2; if (Ozet.Ipucu(P, false, out a) == Ozet.IMZA_IPUCU) Fail("hepsi okunduysa imza ipucu olmamalı");
        }
        else Fail("KariyerRakip(5) patron + imza bekleniyordu");
        var say = new Dictionary<string, int>(); int kayip = 0;
        for (int m = 0; m < 80 && kayip < 50; m++)
        {
            var M = new Match(1300 + m, new MatchOptions { easy = m % 2 == 0, stil = Match.KariyerRakip(1 + m % 3), target = 11 }); int guard = 0;
            while (!M.over && guard++ < 60 * 60 * 40) { Bot(M, 1f / 60f, .2); M.Update(1f / 60f); M.events.Clear(); }
            if (M.sc[0] >= M.sc[1]) continue; kayip++;
            string k = Ozet.Ipucu(M, false, out a); k = k.Substring(0, Math.Min(14, k.Length)); int v; say.TryGetValue(k, out v); say[k] = v + 1;
        }
        int en = say.Count == 0 ? 0 : say.Values.Max();
        if (kayip >= 10 && en > kayip * .85) Fail("yenilgi ipucu tek cümleye yığıldı: " + string.Join(", ", say.Select(x => x.Key + " " + x.Value)));
        Console.WriteLine("yenilgi ipucu (" + kayip + " kayıp): " + string.Join(" | ", say.Select(x => x.Key + "… " + x.Value)));
    }
    // 2026-12-20 rakip karnesi, baş rakip, son skor, arkadaş karnesi (Core/RakipKarne), yakın kayıp ve en çok kaçan vuruş (Core/Ozet,
    // Dril.Oner). Öneri belgesi #2, #5, #12 (yasin "Hepsine başla").
    static void RakipKarneleri()
    {
        string k = "nova:1:4;u_Ece:0:3;vex:2:2";
        if (RakipKarne.BasRakip(k) != "nova") Fail("baş rakip en çok yenen olmalı: " + RakipKarne.BasRakip(k));
        if (RakipKarne.BasRakip("nova:4:4;vex:0:2") != null) Fail("eşik altı ya da yenilgi ≤ galibiyet baş rakip olmamalı");
        if (RakipKarne.BasRakip("u_Ece:0:3;nova:1:3") != "u_Ece") Fail("eşitlikte önce gelen (en yeni) baş rakip");
        if (RakipKarne.BasRakip("bozuk;nova:x:5;;") != null) Fail("bozuk kayıt baş rakip vermemeli");
        string son = RakipKarne.SonSkorYaz("", "nova", 19, 21); son = RakipKarne.SonSkorYaz(son, "u_Ece", 21, 15); son = RakipKarne.SonSkorYaz(son, "nova", 21, 19);
        int a, b; if (!RakipKarne.SonSkor(son, "nova", out a, out b) || a != 21 || b != 19 || son.Split(';').Length != 2 || !son.StartsWith("nova:")) Fail("son skor güncellenmeli ve başa geçmeli: " + son);
        if (RakipKarne.SonSkor(son, "vex", out a, out b)) Fail("olmayan rakibin son skoru");
        for (int i = 0; i < 60; i++) son = RakipKarne.SonSkorYaz(son, "r" + i, i, 0);
        if (son.Split(';').Length != RakipKarne.SON_SINIR) Fail("son skor sınırı");
        // arkadaş karnesi: sezon sayaçları yeni sezonda sıfır, toplam sürer; kimlik ':' taşır (gamePlayerID), ad temizlenir
        string ak = RakipKarne.ArkYaz("", "A:_123", "Ali\tVeli", true, 3); ak = RakipKarne.ArkYaz(ak, "A:_123", "Ali", false, 3); ak = RakipKarne.ArkYaz(ak, "A:_999", "Can", true, 3);
        var x = RakipKarne.ArkBul(ak, "A:_123", 3); if (x == null || x.sg != 1 || x.sy != 1 || x.tg != 1 || x.ty != 1 || x.ad != "Ali") Fail("arkadaş karnesi sezon/toplam");
        var y4 = RakipKarne.ArkBul(ak, "A:_123", 4); if (y4 == null || y4.sg != 0 || y4.sy != 0 || y4.tg != 1 || y4.ty != 1) Fail("yeni sezonda sezon karnesi sıfır, toplam kalmalı");
        ak = RakipKarne.ArkYaz(ak, "A:_123", null, true, 4); var z = RakipKarne.ArkBul(ak, "A:_123", 4); if (z.sg != 1 || z.sy != 0 || z.tg != 2 || z.ad != "Ali") Fail("yeni sezonun ilk maçı");
        { string q = RakipKarne.ArkYaz(RakipKarne.ArkYaz("", "q1", "A", true, 5), "q2", "B", true, 4); var q1 = RakipKarne.ArkBul(q, "q1", 5); if (q1 == null || q1.sg != 1) Fail("başka arkadaşı yazmak bu sezonun karnesini silmemeli"); }
        var sl = RakipKarne.SezonListesi(ak, 4); if (sl.Count != 1 || sl[0].id != "A:_123") Fail("sezon listesi yalnız bu sezon oynananlar");
        var sl3 = RakipKarne.SezonListesi(RakipKarne.ArkYaz(RakipKarne.ArkYaz("", "p1", "B", false, 3), "p2", "C", true, 3), 3); if (sl3.Count != 2 || sl3[0].id != "p2") Fail("sezon listesi galibiyet farkına göre");
        if (RakipKarne.ArkYaz("x", "", "Ad", true, 1) != "x" || RakipKarne.ArkYaz(null, "\t\n", "Ad", true, 1) != "") Fail("boş kimlik yazılmamalı");
        string cok = ""; for (int i = 0; i < 60; i++) cok = RakipKarne.ArkYaz(cok, "p" + i, "A", true, 1);
        if (RakipKarne.ArkOku(cok, 1).Count != RakipKarne.ARK_SINIR || RakipKarne.ArkBul(cok, "p0", 1) != null || RakipKarne.ArkBul(cok, "p59", 1) == null) Fail("arkadaş sınırı en eskiyi düşürmeli");
        // yakın kayıp: en çok 2 sayı fark, yalnız yenilgi, antrenman değil
        var M = new Match(41, new MatchOptions { easy = true, target = 11 }); M.sc[0] = 9; M.sc[1] = 11;
        if (Ozet.YakinKayip(M, false) != 2 || Ozet.YakinKayip(M, true) != 0) Fail("yakın kayıp 2 sayı");
        M.sc[0] = 8; if (Ozet.YakinKayip(M, false) != 0) Fail("3 sayı fark yakın değil");
        M.sc[0] = 29; M.sc[1] = 30; if (Ozet.YakinKayip(M, false) != 1) Fail("tavanda 1 sayı yakın kayıp");
        // en çok kaçan vuruş: ipucu ve ders aynı vuruştan; eşik 2; dışarılarımdan önce; imza ipucu hâlâ önce
        object o; var V = new Match(42, new MatchOptions { easy = true, target = 5 }); V.kacan["drop"] = 1; V.outsBen = 2;
        if (Ozet.Neden(V) != Ozet.NEDEN_DISARI) Fail("eşik altı kaçan vuruş neden olmamalı");
        V.kacan["drop"] = 3; V.kacan["clear"] = 2;
        if (Ozet.Neden(V) != Ozet.NEDEN_VURUS || Ozet.Ipucu(V, false, out o) != Ozet.KACAN_IPUCU[2] || (int)o != 3) Fail("en çok kaçan drop ipucu: " + Ozet.Ipucu(V, false, out o));
        if (Dril.Oner(V, false, new Ilerleme()) != "drop") Fail("en çok kaçan drop: ders drop olmalı, " + Dril.Oner(V, false, new Ilerleme()));
        var pD = new Ilerleme(); pD.DrilKaydet("drop", 3); if (Dril.Oner(V, false, pD) == "drop") Fail("üç yıldızlı drop önerildi");
        V.kacan["smash"] = 3; if (Ozet.Ipucu(V, false, out o) != Ozet.KACAN_IPUCU[0] || Dril.Oner(V, false, new Ilerleme()) != "duz_smac") Fail("eşitlikte sıradaki ilk (smaç)");
        if (Ozet.Ipucu(V, true, out o) != null) Fail("galibiyette kaçan vuruş ipucu olmamalı");
        if (Ozet.KACAN_SIRA.Length != Ozet.KACAN_DERS.Length || Ozet.KACAN_SIRA.Length != Ozet.KACAN_IPUCU.Length) Fail("kaçan vuruş tabloları aynı boyda olmalı");
        foreach (var d in Ozet.KACAN_DERS) if (Dril.Bul(d) == null) Fail("kaçan vuruş dersi yok: " + d);
        var heads = new HashSet<string>(); foreach (var t in Ozet.KACAN_IPUCU) heads.Add(t.Substring(0, 14)); if (heads.Count != Ozet.KACAN_IPUCU.Length) Fail("kaçan ipuçları ilk 14 harfte ayrışmalı (dağılım ölçümü)");
        // gerçek maçta sayaç: bot maçlarında en az bir tür sayılır, servis sayılmaz
        int top = 0; for (int m = 0; m < 6; m++) { var R = new Match(1500 + m, new MatchOptions { easy = true, stil = Match.KariyerRakip(1), target = 11 }); int g = 0; while (!R.over && g++ < 60 * 60 * 40) { Bot(R, 1f / 60f, .2); R.Update(1f / 60f); R.events.Clear(); } foreach (var v in R.kacan.Values) top += v; }
        if (top == 0) Fail("bot maçlarında hiç kaçan vuruş sayılmadı");
        Console.WriteLine("rakip karnesi: baş rakip, son skor (sınır " + RakipKarne.SON_SINIR + "), arkadaş karnesi sezonluk; yakın kayıp ≤" + Ozet.YAKIN_FARK + "; 6 bot maçında kaçan vuruş " + top);
    }
    static void Ozetler()
    {
        var M = new Match(1, new MatchOptions { easy = true, target = 5 });
        M.maxRally = 5; M.smashes = 3; M.kills = 2; M.saves = 1; M.outsBen = 3;
        var k = Ozet.Kartlar(M); object a;
        if (k.Count != 2 || k[0].ad != "Smaç" || k[1].ad != "File vuruşu") Fail("özet kartları öncelik sırasında değil: " + string.Join(",", k.Select(x => x.ad)));
        if (Ozet.Ipucu(M, false, out a) != "{0} vuruşun dışarı gitti: çizgiden biraz içeriye nişan al." || (int)a != 3) Fail("yenilgi ipucu dışarı vuruş olmalı");
        M.maxRally = 12; k = Ozet.Kartlar(M); if (k[0].ad != "En uzun ralli" || k[0].deger != 12) Fail("8+ ralli ilk kart olmalı");
        var B = new Match(2, new MatchOptions { easy = true, target = 5 }); B.maxRally = 3; k = Ozet.Kartlar(B);
        if (k.Count != 1 || k[0].ad != "En uzun ralli") Fail("boş maçta tek kart en uzun ralli olmalı");
        // 2026-11-13: eşik altı sayılar övülmez ("1 Mükemmel · 1 Smaç" yerine tek ralli kartı)
        B.perfects = 1; B.smashes = 2; B.deceives = 1; B.splits = 5; k = Ozet.Kartlar(B); if (k.Count != 1 || k[0].ad != "En uzun ralli") Fail("eşik altı istatistik öne çıkmamalı: " + string.Join(",", k.Select(x => x.ad)));
        B.perfects = 0; B.smashes = 0; B.deceives = 0; B.splits = 0;
        if (Ozet.Ipucu(B, false, out a) != "Dışarı gidecek topu bırak: sayı senin olur.") Fail("yenilgi ipucu bırakma olmalı");
        string w = Ozet.Ipucu(B, true, out a); if (w != null) Fail("galibiyette ipucu olmamalı (yıldız satırının tekrarı): " + w);
        if (!Ozet.PuanIste(true, true, 1, 0) || !Ozet.PuanIste(true, false, 3, 2) || Ozet.PuanIste(true, false, 4, 0) || Ozet.PuanIste(false, true, 3, 0) || Ozet.PuanIste(true, true, 3, 3))
            Fail("puan koşulu: basamak ya da 3. galibiyet, en çok 3");
        // boşta duruş: yorgun oyuncunun fazı daha hızlı ilerler
        var I = new Match(3, new MatchOptions { easy = true, target = 5 }); I.op.nefes = .1f; float p0 = I.me.idlePh, q0 = I.op.idlePh;
        for (int i = 0; i < 30; i++) { I.me.nefes = 1; I.op.nefes = .1f; I.Update(1 / 60f); I.events.Clear(); }
        float dm = (I.me.idlePh - p0 + 1) % 1, dn = (I.op.idlePh - q0 + 1) % 1;
        if (!(dn > dm * 1.5f)) Fail("yorgunken boşta duruş hızlanmadı: " + dm + " / " + dn);
        Console.WriteLine("özet: " + string.Join(" + ", Ozet.Kartlar(M).Select(x => x.ad + " " + x.deger)) + "; puan koşulu tamam; boşta hız dolu/yorgun " + dm.ToString("0.000") + "/" + dn.ToString("0.000"));
    }
    // Veri tek kaynak (Ek A.4): tool/veri ile Unity kopyası aynı; Tur 1 eski koddaki altı basamakla birebir (kayıt bu sırayı sayar).
    static void Veri()
    {
        foreach (var ad in System.IO.Directory.GetFiles("tool/veri", "*.json").Select(f => System.IO.Path.GetFileNameWithoutExtension(f)))
        {
            string a = System.IO.File.ReadAllText("tool/veri/" + ad + ".json"), b = System.IO.File.ReadAllText("unity/BirdieSmash/Assets/Resources/veri/" + ad + ".json");
            if (a != b) Fail("veri kopyası farklı: " + ad + ".json (node tool/veri_kopyala.js)");
        }
        string[] stil = { "file", "smasci", "duvar", "file", "smasci", "duvar" }, yer = { "Mahalle salonu", "Okul turnuvası", "İl şampiyonası", "Bölge finali", "Ulusal lig", "Şampiyonlar kupası" }, saha = { "okul", "okul", "salon", "salon", "turnuva", "turnuva" };
        float[] g = { .62f, .66f, .77f, .75f, .79f, .84f };   // 2026-10-27: g yeniden ölçüldü (kariyer.json notu); yer, sıra, tarz, saha birebir
        for (int i = 0; i < 6; i++) { var k = Match.KARIYER[i]; if (k.stil != stil[i] || k.yer != yer[i] || k.saha != saha[i] || Math.Abs(k.g - g[i]) > 1e-6 || k.uzunluk != (i == 5 ? 15 : 7)) Fail("Tur 1 basamağı " + i + " değişti"); }   // 2026-12-17: uzunluk 0 (oyuncu seçer) → 7, final 15 (yasin)
        var b0 = Match.STIL["smasci"]; if (b0.isim != "Blaze" || b0.ustP[0] != .62f || b0.hata != 1.2f || b0.ev != 3.2f || b0.yorK != 1.3f) Fail("Blaze değerleri veriden farklı okundu");
        var d0 = Match.STIL["duvar"]; if (d0.hiz != 1.08f || d0.hata != .75f || d0.yorK != .7f) Fail("Rocco değerleri veriden farklı okundu");
        var f0 = Match.STIL["file"]; if (f0.geriK != 1.8f || f0.ev != 2.2f) Fail("Mika değerleri veriden farklı okundu");
        if (KariyerVeri.Turlar.Length != 8 || KariyerVeri.TUR != 8 || !KariyerVeri.Turlar[1].Var || KariyerVeri.Turlar[1].b[5].uzunluk != 15 || !KariyerVeri.Turlar[1].b[5].patron) Fail("Asya Turu verisi");
        for (int ti = 2; ti < 8; ti++) if (!KariyerVeri.Turlar[ti].Var) Fail("Tur " + (ti + 1) + " verisi yok");
        // 8 tur (2026-11-10): araya tur girmez (kayıt tur sırasıyla): 4. tur hep Dünya Finalleri. 2026-12-17 (yasin: "turlar 7 sayı üzerinden
        // finaller 15 sayı üzerinden olsun"): her turda final dışı basamak 7, patron finali 15 sayı (eskiden son iki final 21).
        if (KariyerVeri.Turlar[3].id != "dunya" || KariyerVeri.Turlar[7].id != "efsaneler" || KariyerVeri.Turlar[6].b[5].uzunluk != 15 || KariyerVeri.Turlar[7].b[5].uzunluk != 15) Fail("8 tur sırası / final uzunluğu");
        foreach (var t in KariyerVeri.Turlar) foreach (var k in t.b) if (k.uzunluk != (k.patron ? 15 : 7)) Fail("kariyer uzunluğu 7 / final 15 olmalı: " + k.yer + " " + k.uzunluk);
        if (Match.TavanOf(5) != 7 || Match.TavanOf(7) != 10 || Match.TavanOf(11) != 15 || Match.TavanOf(15) != 21 || Match.TavanOf(21) != 30) Fail("tavan: 5→7, 7→10, 11→15, 15→21, 21→30");
        if (Match.GeriFark(7) != 2 || Match.GeriFark(11) != Match.GERI_FARK || Gear.OdulCarpan(7) != 1.35f || Gear.OdulCarpan(15) != 2.6f || Gear.OdulCarpan(11) != 2) Fail("7/15 sayı: geri 2–0, ödül ×1,35 / ×2,6");
        for (int ti = 1; ti < 8; ti++) if (KariyerVeri.Turlar[ti].epMin < KariyerVeri.Turlar[ti - 1].epMin || KariyerVeri.Turlar[ti].epMax > 60) Fail("tur EP aralığı artmalı, en çok 60: " + KariyerVeri.Turlar[ti].ad);
        foreach (var t in KariyerVeri.Turlar) foreach (var k in t.b) if (Match.GorevBul(k.gorev) == null || !Match.STIL.ContainsKey(k.stil)) Fail("bilinmeyen görev/tarz: " + k.yer);
        // Kural maçı (2026-11-07): Tur 1 ve patron finali kuralsız, turda en çok bir; Günün maçı tanımı olmalı ve maça geçmeli.
        int kural = 0, senaryoN = 0;
        for (int ti = 0; ti < KariyerVeri.Turlar.Length; ti++) { int n = 0, sn = 0; foreach (var k in KariyerVeri.Turlar[ti].b) if (k.degistirici != null) { bool senaryo = k.degistirici == "geri"; if (senaryo) { sn++; senaryoN++; if (k.uzunluk < 7) Fail("geri dönüş yalnız 7+ sayılık basamakta: " + k.yer); } else { n++; kural++; } if (ti == 0 || k.patron || Gunluk.Deg(k.degistirici) == null) Fail("kural maçı yeri/tanımı: " + k.yer); } if (n > 1 || sn > 1) Fail("turda birden çok kural maçı ya da senaryo"); }
        if (kural != 6 || senaryoN != 3) Fail("kariyerde 6 kural maçı + 3 senaryo olmalı: " + kural + "/" + senaryoN);
        // Senaryo (2026-11-10): "geri" maçı 0–3 başlatır, Günün maçı döngüsüne girmez, ilk sayı yazısı (rakip adı) yine çıkar.
        foreach (var gd in Gunluk.Degistiriciler) if (gd.id == "geri") Fail("senaryo Günün maçı döngüsünde olmamalı");
        var Mg = new Match(5, new MatchOptions { easy = true, stil = Match.KariyerRakip(18), target = 11, degistirici = KariyerVeri.Al(18).degistirici });
        if (Mg.degistirici != "geri" || Mg.sc[0] != 0 || Mg.sc[1] != Match.GERI_FARK || !Mg.IlkSayi || Mg.MacSayisiDurum() != -1) Fail("geri dönüş maçı 0–3 başlamalı");
        { int gd = 0; while (!Mg.over && gd++ < 60 * 60 * 30) { Bot(Mg, 1f / 60f); Mg.Update(1f / 60f); Mg.events.Clear(); } if (!Mg.over || Math.Max(Mg.sc[0], Mg.sc[1]) > 15 || Mg.IlkSayi) Fail("geri dönüş maçı bitmedi ya da tavanı aştı"); }
        { var M7 = new Match(5, new MatchOptions { easy = true, target = 7, degistirici = "geri" }); if (M7.sc[1] != 2 || M7.Tavan() != 10) Fail("7 sayılık geri dönüş 0–2 başlamalı, tavan 10"); }   // 2026-12-17
        if (new Match(5, new MatchOptions { easy = true, target = 11 }).sc[1] != 0) Fail("serbest maç 0–0 başlamalı");
        var Mk = new Match(5, new MatchOptions { stil = Match.KariyerRakip(8), target = 5, degistirici = KariyerVeri.Al(8).degistirici });
        if (Mk.degistirici != "uzun" || new Match(5, new MatchOptions { stil = Match.KariyerRakip(9), target = 5, degistirici = KariyerVeri.Al(9).degistirici }).degistirici != null) Fail("kural maçı değiştiricisi maça geçmedi (Seul uzun, Tokyo yok)");
        var M = new Match(5, new MatchOptions { stil = Match.KariyerRakip(1), target = 5 });
        if (M.BasamakGorevi == null || M.BasamakGorevi.id != "karsila" || M.gorevler.Count != 3 || M.gorevler.Select(x => x.id).Distinct().Count() != 3) Fail("basamağın sabit görevi ilk görev olmalı");
        if (new Match(5, new MatchOptions { target = 5 }).BasamakGorevi != null) Fail("serbest maçta sabit görev olmamalı");
        if (Match.KariyerRakip(4).imza != null || Match.KariyerRakip(5).imza != "duvarblok" || Match.KariyerRakip(11).imza != "mermi") Fail("imza yalnız patronda");
        Console.WriteLine("veri: tool/veri = Resources/veri, Tur 1 birebir, " + KariyerVeri.Turlar.Count(t => t.Var) + " tur, " + Match.STIL.Count + " tarz, sabit görev, " + kural + " kural maçı tamam");
    }

    // Yıldızlar, açılış ve kayıt taşıması (Core/Ilerleme).
    static void Ilerlemeler()
    {
        var p = Ilerleme.Oku(null, 0, false);
        if (p.Siradaki() != 0 || !p.Acik(0) || p.Acik(1) || p.TurAcik(1) || p.ToplamYildiz != 0) Fail("boş kayıt: yalnız ilk basamak açık");
        var r = p.Isle(0, true, false, 5, 3, 5); if (r.yeniYildiz != 1 || r.maske != Ilerleme.KAZAN) Fail("galibiyet tek yıldız (fark yok: rakip 3 > 2)");
        r = p.Isle(0, true, true, 5, 2, 5); if (r.yeniYildiz != 2 || r.ilkGalibiyet || p.Yildiz(0) != 3) Fail("görev + fark yeni iki yıldız, ilk galibiyet değil");
        r = p.Isle(1, false, true, 3, 5, 5); if (r.yeniYildiz != 1 || p.Kazanildi(1) || p.Maske(1) != Ilerleme.GOREV) Fail("kayıpta görev yıldızı sayılır, basamak geçilmez");
        if (Ilerleme.FarkSiniri(5) != 2 || Ilerleme.FarkSiniri(11) != 5 || Ilerleme.FarkSiniri(21) != 10) Fail("fark sınırı 5→2, 11→5, 21→10");
        r = p.Isle(1, true, false, 11, 5, 11); if (r.maske != (Ilerleme.KAZAN | Ilerleme.FARK | Ilerleme.GOREV)) Fail("11 sayıda rakip 5: farkla kazanılmış");
        // taşıma: eski kariyer sayısı Tur 1'in ilk n basamağı
        var e3 = Ilerleme.Oku(null, 3, false); if (e3.Tur1Gecilen() != 3 || e3.Siradaki() != 3 || !e3.Acik(3) || e3.Acik(4) || e3.ToplamYildiz != 3) Fail("kariyer=3 taşıması");
        var e6 = Ilerleme.Oku(null, 6, true); if (e6.Tur1Gecilen() != 6 || !e6.TurAcik(1) || e6.Siradaki() != 6 || e6.HepsiBitti) Fail("kariyer=6: Tur 1 tamam, Asya Turu açık");
        var es = Ilerleme.Oku(null, 2, true); if (es.Tur1Gecilen() != 6) Fail("şampiyon bayrağı Tur 1'i tamamlar");
        // birleştirme: yeni kayıt + eski build'in ilerlettiği sayı; bilinmeyen alan korunur
        var j = Ilerleme.Oku("{\"v\":1,\"tur\":[[7,3,0,0,0,0],[0,0,0,0,0,0]],\"unvan\":\"x\"}", 4, false);
        if (j.Tur1Gecilen() != 4 || j.Maske(0) != 7 || j.Maske(1) != 3) Fail("eski sayı yeni kayıtla birleşmedi");
        var j2 = Ilerleme.Oku(j.Yaz(), 0, false); if (j2.Yaz() != j.Yaz() || !j.Yaz().Contains("\"unvan\":\"x\"")) Fail("kayıt gidiş-dönüş / bilinmeyen alan: " + j.Yaz());
        var bz = Ilerleme.Oku("{\"tur\":[[0,0,1,0,0,0]]}", 0, false); if (bz.Tur1Gecilen() != 3) Fail("sıra tutarlılığı: geçilen basamağın öncekiler de geçilmiş");
        if (Ilerleme.Oku("bozuk{", 1, false).Tur1Gecilen() != 1) Fail("bozuk kayıt eski sayıya düşmeli");
        // 2026-10-26: Tur 3–4 verisi geldi. Asya Turu bitince Avrupa Turu açık (yakında değil); Dünya Finalleri bitince hepsi
        // bitti ve Usta yolu açık (notu "Usta yolu açıldı").
        var f = Ilerleme.Oku(null, 6, true); for (int b = 0; b < 6; b++) f.Isle(6 + b, true, false, 5, 4, 5);
        if (f.HepsiBitti || !f.TurAcik(2) || f.TurYakinda(2) || f.Siradaki() != 12 || f.UstaAcik) Fail("Asya Turu bitince Avrupa Turu açılmalı");
        IlerlemeSonuc son = null; for (int g = 12; g < 24; g++) son = f.Isle(g, true, false, 5, 4, 5);
        // 8 tur (2026-11-10): Dünya Finalleri artık son tur değil; bitince Pasifik Turu açılır, Usta yolu son turun finalinde.
        if (f.HepsiBitti || f.UstaAcik || !son.turBitti || !son.not.Contains("Pasifik Turu açıldı") || f.Siradaki() != 24 || !f.TurAcik(4)) Fail("Dünya Finalleri bitince Pasifik Turu açılmalı: " + son.not);
        for (int g = 24; g < 48; g++) son = f.Isle(g, true, false, 11, 4, 11);
        if (!f.HepsiBitti || !f.UstaAcik || !son.turBitti || !son.not.Contains("Usta yolu açıldı") || f.Siradaki() != 47) Fail("Efsaneler Kupası bitince Usta yolu açılmalı: " + son.not);
        // Eski kayıt (4 dizi, Dünya Finalleri bitmiş, merdivende 3 basamak): okunur, merdiven kapısı kapanmaz, sıradaki Pasifik 1.
        var eskiK = Ilerleme.Oku("{\"tur\":[[1,1,1,1,1,1],[1,1,1,1,1,1],[1,1,1,1,1,1],[1,1,1,1,1,7]],\"usta\":3}", 0, false);
        if (!eskiK.UstaAcik || eskiK.Siradaki() != 24 || eskiK.Maske(23) != 7 || eskiK.Maske(24) != 0 || eskiK.ToplamYildiz != 26) Fail("4 turluk eski kayıt 8 turda okunmalı");
        if (Ilerleme.Oku("{\"tur\":[[1,1,1,1,1,1],[1,1,1,1,1,1],[1,1,1,1,1,1],[1,1,1,1,1,1]]}", 0, false).UstaAcik) Fail("merdivene hiç çıkmamış eski kayıt: Usta yolu son turdan sonra");
        var tb = Ilerleme.Oku(null, 5, false).Isle(5, true, false, 5, 4, 5); if (!tb.turBitti || !tb.not.Contains("Asya Turu açıldı")) Fail("Tur 1 finali notu: " + tb.not);
        // ödül: yeni yıldız +20 Tüy, okunan imza +5 XP
        var g0 = new Gear(new BellekKayit(), 0); g0.eko.gun = "x"; var o0 = g0.Odul(true, false, 5, true, 0, 0, DateTime.Now);
        var g1 = new Gear(new BellekKayit(), 0); g1.eko.gun = "x"; var o1 = g1.Odul(true, false, 5, true, 0, 0, DateTime.Now, 2, 3);
        if (o1.tuy - o0.tuy != 40 || o1.xp - o0.xp != 15) Fail("yıldız/imza ödülü: " + (o1.tuy - o0.tuy) + " Tüy, " + (o1.xp - o0.xp) + " XP");
        Console.WriteLine("ilerleme: yıldız kuralları, taşıma (3 / 6 / şampiyon / birleştirme / bozuk), tur açılışı ve ödül tamam");
    }

    // İmza vuruşları: patron maçları bot ile; sıklık, aralık, hazırlık süresi (maç saatiyle, M.clock), cevap.
    static void Imzalar()
    {
        var tur = new Dictionary<string, int>(); var okunan = new Dictionary<string, int>(); int maclar = 0, enCok = 0, hata = 0, normalImza = 0; float enKisa = 9, enKisaKolay = 9;
        var bossler = new List<Style> { Match.KariyerRakip(5), Match.KariyerRakip(11) };
        foreach (var id in new[] { "smasci", "file", "vex", "aria" }) { var st = Match.STIL[id].Clone(); st.kariyer = -1; st.patron = true; bossler.Add(st); }   // imzası olan diğer tarzlar
        for (int m = 0; m < 60; m++)
        {
            var st = bossler[m % bossler.Count]; bool kolay = m % 3 != 2;
            var M = new Match(700 + m, new MatchOptions { easy = kolay, target = 11, stil = st }); maclar++;
            int say = 0, sonPuan = -99; float imzaClock = -1; string bekle = null; int guard = 0;
            while (!M.over && guard++ < 60 * 60 * 30)
            {
                Bot(M, 1f / 60f, .14); M.Update(1f / 60f);
                foreach (var e in M.events)
                {
                    if (e.kind == Ev.Imza)
                    {
                        say++; int pu = M.sc[0] + M.sc[1]; if (pu - sonPuan < Match.IMZA_ARA) { Fail("imzalar arası " + (pu - sonPuan) + " sayı"); hata++; } sonPuan = pu;
                        tur[e.type] = tur.ContainsKey(e.type) ? tur[e.type] + 1 : 1; imzaClock = M.clock; bekle = e.type;
                    }
                    if (e.kind == Ev.Hit && bekle != null && (bekle == "duvarblok" ? e.who == "me" : e.who == "op"))
                    {
                        float h = M.clock - imzaClock; if (kolay) enKisaKolay = Math.Min(enKisaKolay, h); else enKisa = Math.Min(enKisa, h); bekle = null;
                    }
                    if (e.kind == Ev.Point) bekle = null;
                    if (e.kind == Ev.Okudun) okunan[e.type] = okunan.ContainsKey(e.type) ? okunan[e.type] + 1 : 1;
                }
                M.events.Clear();
            }
            if (say > Match.IMZA_AZAMI) Fail("maçta " + say + " imza (en çok 4)"); enCok = Math.Max(enCok, say);
        }
        for (int m = 0; m < 6; m++)
        {   // patron olmayan kariyer basamağı ve serbest maç: hiç imza yok
            var M = new Match(900 + m, new MatchOptions { easy = true, target = 5, stil = m < 3 ? Match.KariyerRakip(m * 2) : null }); int guard = 0;
            while (!M.over && guard++ < 60 * 60 * 20) { Bot(M, 1f / 60f); M.Update(1f / 60f); foreach (var e in M.events) if (e.kind == Ev.Imza) normalImza++; M.events.Clear(); }
        }
        Console.WriteLine("imza: " + maclar + " patron maçı, türler " + string.Join(", ", tur.Select(k => k.Key + "=" + k.Value)) + "; okunan " + string.Join(", ", okunan.Select(k => k.Key + "=" + k.Value))
            + "; maçta en çok " + enCok + "; en kısa hazırlık Usta " + enKisa.ToString("0.00") + " s, Kolay " + enKisaKolay.ToString("0.00") + " s");
        foreach (var id in new[] { "yildirim", "duvarblok", "tuldrop", "mermi", "golgeflick" }) if (!tur.ContainsKey(id)) Fail("imza hiç görülmedi: " + id);
        if (enKisa < Match.IMZA_HAZIRLIK - 1e-3f) Fail("hazırlık 0,4 sn'den kısa: " + enKisa);
        if (enKisaKolay < Match.IMZA_HAZIRLIK + .2f - 1e-3f) Fail("Kolay'da hazırlık 0,6 sn'den kısa: " + enKisaKolay);
        if (okunan.Count == 0) Fail("hiç imza okunmadı (cevap çalışmıyor)");
        if (normalImza > 0) Fail("patron olmayan maçta imza: " + normalImza);
    }

    // Ekipman v2 (tasarım §4, Ek A.6): kayıt taşıması, açılış ve alma, Sv 10'da artı/eksi, 5 çubuk.
    static void EkipmanV2()
    {
        // (1) v1 kaydı: forma ikiye bölünür, v1 modellerinin hepsi açık kalır, seçim korunur
        var k = new BellekKayit();
        k.Set("tuytop_gear", "{\"raket\":\"esnek\",\"tel\":24,\"bileklik\":\"pamuk\",\"bant\":\"ter\",\"forma\":\"fistik\"}");
        k.Set("tuytop_ekonomi", "{\"tuy\":500,\"xp\":0,\"sv\":{\"raket\":3,\"tel\":1,\"grip\":2,\"bileklik\":1,\"bant\":1,\"forma\":4},\"gun\":\"\",\"esit\":false}");
        var g = new Gear(k, 3);
        if (g.kumas != "hafif" || g.renk != "fistik" || g.raket != "esnek" || g.tel != 24 || g.eko.sv["forma"] != 4) Fail("v1 kaydı taşınmadı: " + g.kumas + "/" + g.renk + "/" + g.raket);
        foreach (var x in new[] { "raket:agir", "raket:hafif", "bant:odak", "bileklik:agir", "kumas:esnek", "kumas:nefes" }) { var p = x.Split(':'); if (!g.Sahip(p[0], p[1])) Fail("eski oyuncu v1 modelini kaybetti: " + x); }
        if (g.Sahip("raket", "kesici") || g.Sahip("kordaj", "multi")) Fail("yeni model eski oyuncuya bedava açıldı");
        g.GearYaz(); g.EkoYaz(); var j = Json.Obj(Json.Parse(k.Get("tuytop_gear")));
        if (Json.Str(j, "forma", "") != "fistik" || Json.Str(j, "kumas", "") != "hafif" || Json.Str(j, "renk", "") != "fistik") Fail("tuytop_gear forma/kumas/renk yazılmadı: " + k.Get("tuytop_gear"));
        var g2 = new Gear(k, 3); if (g2.kumas != "hafif" || !g2.Sahip("raket", "agir") || g2.eko.acik.Count != g.eko.acik.Count) Fail("v2 kaydı gidiş-dönüş");
        string[,] es = { { "mavi", "klasik", "mavi" }, { "beyaz", "nefes", "beyaz" }, { "mor", "esnek", "mor" }, { "sampiyon", "klasik", "sampiyon" }, { "yok_boyle", "klasik", "mavi" } };
        for (int i = 0; i < es.GetLength(0); i++)
        {
            var kk = new BellekKayit(); kk.Set("tuytop_gear", "{\"forma\":\"" + es[i, 0] + "\"}"); var gg = new Gear(kk, 0);
            if (gg.kumas != es[i, 1] || gg.renk != es[i, 2]) Fail("forma " + es[i, 0] + " → " + gg.kumas + "+" + gg.renk);
        }
        // eski build tuytop_gear'ı kumas/renk olmadan geri yazdı: forma'dan yeniden türer; işlev öncelikli eski forma
        g.kumas = "nefes"; g.renk = "mavi"; if (g.EskiForma() != "beyaz") Fail("eski forma işlevi korumalı: " + g.EskiForma());
        g.kumas = "klasik"; g.renk = "kirmizi"; if (g.EskiForma() != "mavi") Fail("v1'de olmayan renk: kumaşın forması");
        g.kumas = "esnek"; g.renk = "mor"; if (g.EskiForma() != "mor") Fail("aynı çift kendi forması");
        // (2) yeni oyuncu: açılış seviyesi + Tüy ile alma; seviye kapısı Tüy ile aşılmaz
        var y = new Gear(new BellekKayit(), 0); y.eko.tuy = 5000;
        if (y.Sahip("raket", "hafif") || y.Durum("raket", "hafif") != ModelDurum.Kilitli || y.Al("raket", "hafif") || y.Sec("raket", "hafif")) Fail("Sv 1'de Kafa hafif kilitli olmalı");
        if (!y.Sahip("raket", "denge") || y.Durum("raket", "denge") != ModelDurum.Secili || !y.RenkAcik("beyaz", false) || y.RenkAcik("kirmizi", false) || y.RenkAcik("sampiyon", false) || !y.RenkAcik("sampiyon", true)) Fail("başlangıç modelleri ve renkler");
        y.eko.xp = 0; for (int L = 1; L < 3; L++) y.eko.xp += Gear.SvEsik(L);
        if (y.Seviye() != 3 || y.Durum("raket", "hafif") != ModelDurum.Alinir || !y.Al("raket", "hafif") || y.eko.tuy != 5000 - Gear.GEAR["raket"]["hafif"].fiyat || !y.Sec("raket", "hafif") || y.raket != "hafif") Fail("Sv 3'te Kafa hafif alınıp seçilmeli");
        if (y.Al("raket", "hafif")) Fail("aynı model iki kez alındı");
        y.EkoYaz(); var y2 = new Gear(new BellekKayit(), 0); if (y2.Sahip("raket", "hafif")) Fail("bellek kaydı paylaşıldı");
        // fiyat 300–1.200, açılış seviyeleri tasarım §5.2 ile aynı
        var sv = new Dictionary<string, int> { { "raket:hafif", 3 }, { "raket:agir", 5 }, { "raket:esnek", 8 }, { "raket:kesici", 12 }, { "raket:hucum", 18 }, { "kordaj:multi", 6 }, { "kordaj:ince", 11 }, { "grip:havlu", 4 }, { "grip:kalin", 9 },
            { "bileklik:pamuk", 2 }, { "bileklik:agir", 7 }, { "bant:ter", 3 }, { "bant:odak", 10 }, { "kumas:hafif", 5 }, { "kumas:nefes", 8 }, { "kumas:esnek", 12 } };
        foreach (var kv in sv) { var p = kv.Key.Split(':'); var m = Gear.GEAR[p[0]][p[1]]; if (m.sv != kv.Value || m.fiyat < 300 || m.fiyat > 1200) Fail("açılış/fiyat " + kv.Key + ": Sv " + m.sv + ", " + m.fiyat); }
        // (3) Sv 10'da her raket/kordaj/grip modelinin artısı ve eksisi kalır (aynı seviyedeki nötr modele göre)
        var t10 = new Gear(new BellekKayit(), 0); foreach (var kk in t10.eko.sv.Keys.ToList()) t10.eko.sv[kk] = 10;
        Console.WriteLine("ekipman v2: 5 çubuk (Güç/Kontrol/Tatlı/Çabukluk/Dayanıklılık), Sv 1 → Sv 10, diğer yuvalar nötr:");
        foreach (var yu in new[] { "raket", "kordaj", "grip", "bileklik", "bant", "kumas" })
            foreach (var m in Gear.GEAR[yu].Values)
            {
                var a1 = new Gear(new BellekKayit(), 0); var a10 = new Gear(new BellekKayit(), 0); foreach (var kk in a10.eko.sv.Keys.ToList()) a10.eko.sv[kk] = 10;
                Set(a1, yu, m.id); Set(a10, yu, m.id); var n10 = new Gear(new BellekKayit(), 0); foreach (var kk in n10.eko.sv.Keys.ToList()) n10.eko.sv[kk] = 10;
                var h = a10.Hesap(); var n = n10.Hesap();
                Console.WriteLine("  " + (yu + "/" + m.id).PadRight(18) + string.Join(" ", Gear.Cubuklar(a1.Hesap()).Select(v => v.ToString().PadLeft(3))) + "  →" + string.Join(" ", Gear.Cubuklar(h).Select(v => v.ToString().PadLeft(3))) + "   " + m.n);
                if (yu != "raket" && yu != "kordaj" && yu != "grip" || m.id == Gear.Varsayilan(yu)) continue;
                float[] r = { h.guc / n.guc, h.kontrol / n.kontrol, h.hiz / n.hiz, h.tatli / n.tatli, n.yorK / h.yorK };
                bool eksi = r.Any(v => v < 1 - 1e-4), arti = r.Any(v => v > 1 + 1e-4) || h.slice > 1 || h.yorgunSapma < 1;
                if (!eksi || !arti) Fail("Sv 10'da " + yu + "/" + m.id + " artı/eksi kaybı: " + string.Join(",", r.Select(v => v.ToString("0.000"))));
            }
        var b0 = Gear.Cubuklar(new Gear(new BellekKayit(), 0).Hesap()); if (b0.Any(v => v != 50)) Fail("nötr çubuklar 50 değil: " + string.Join(",", b0));
        var gk = Gear.Cubuklar(GearStats.Notr); if (gk.Any(v => v != 50)) Fail("GearStats.Notr çubukları 50 değil");
        // (4) özel etkiler fiziğe gider: Kesici slice çarpanı, Havlu yorgun sapma, Hücum nefes
        var kz = new Gear(new BellekKayit(), 0); kz.raket = "kesici"; if (kz.Hesap().slice != 1.15f) Fail("Kesici slice ×1,15");
        kz.raket = "hucum"; if (!(kz.Hesap().yorK > 1.07f)) Fail("Hücum nefes ×1,08"); kz.grip = "havlu"; if (kz.Hesap().yorgunSapma != .5f || kz.Hesap().gripDoku != "cizgi") Fail("Havlu yorgun sapma");
        Console.WriteLine("ekipman v2: v1 kaydı taşındı (forma → kumaş + renk, v1 modelleri açık), açılış/alma, Sv 10 artı-eksi, nötr çubuk 50 tamam");
    }
    static void Set(Gear g, string yuva, string id)
    {
        switch (yuva) { case "raket": g.raket = id; break; case "kordaj": g.kordaj = id; break; case "grip": g.grip = id; break; case "bileklik": g.bileklik = id; break; case "bant": g.bant = id; break; default: g.kumas = id; break; }
    }

    // Oyun tarzı, unvan, karakter kaydı (tasarım §5, Ek A.6).
    static void Tarzlar()
    {
        var T = Karakter.Tarzlar; if (T.Length != 5 || T[0].id != "dengeli" || T[0].etki.Count != 0) Fail("5 tarz, ilki etkisiz Dengeli");
        var sv = new Dictionary<string, int> { { "dengeli", 1 }, { "smasci", 4 }, { "duvar", 8 }, { "file", 12 }, { "aldatici", 18 } };
        foreach (var t in T)
        {
            if (!sv.ContainsKey(t.id) || sv[t.id] != t.sv) Fail("tarz açılışı " + t.id + " Sv " + t.sv);
            if (t.id == "dengeli") continue;
            // iyi yön: smacYor ve toparla küçüldükçe, diğerleri büyüdükçe
            Func<KeyValuePair<string, float>, bool> iyi = kv => kv.Key == "smacYor" || kv.Key == "toparla" ? kv.Value < 1 : kv.Value > 1;
            if (!t.etki.Any(kv => iyi(kv))) Fail("tarzın artısı yok: " + t.id);
            if (!t.etki.Any(kv => !iyi(kv))) Fail("tarzın eksisi yok: " + t.id);
            // 2026-11-07 tavan %20 → %35 (yasin "tarz farkı hissedilsin"; ±%5–10 kortta fark edilmiyordu). Genel denge Denge tarz kipinde.
            if (t.etki.Values.Any(v => Math.Abs(v - 1) > .3501f)) Fail("tarz etkisi %35'ten büyük: " + t.id);
            // 2026-11-08 Atölye hapları: etiketteki yüzdeler etki çarpanlarıyla birebir (sayı uydurma yok), tek cümle kimlik var.
            if (string.IsNullOrEmpty(t.oz)) Fail("tarz kimlik cümlesi yok: " + t.id);
            var yuzde = System.Text.RegularExpressions.Regex.Matches(t.arti + " · " + t.eksi, @"%(\d+)").Cast<System.Text.RegularExpressions.Match>().Select(m => int.Parse(m.Groups[1].Value)).OrderBy(x => x).ToList();
            var etkiY = t.etki.Values.Select(v => (int)Math.Round(Math.Abs(v - 1) * 100)).OrderBy(x => x).ToList();
            if (!yuzde.SequenceEqual(etkiY)) Fail("tarz etiketi etkiyle uyuşmuyor: " + t.id + " " + string.Join(",", yuzde) + " / " + string.Join(",", etkiY));
            var u = Karakter.Uygula(GearStats.Notr, t.id); if (u.tarz != t.id || GearStats.Notr.tarz != "dengeli") Fail("Uygula kopya değil");
        }
        var d = Karakter.Uygula(GearStats.Notr, "dengeli"); if (d.enerji != 1 || d.tatli != 1 || d.slice != 1 || d.uzanma != 1) Fail("Dengeli nötr değil");
        if (Karakter.Gecerli("aldatici", 17) != "dengeli" || Karakter.Gecerli("aldatici", 18) != "aldatici" || Karakter.Gecerli("yok", 30) != "dengeli") Fail("tarz seviye kapısı");
        // tarz maça gider: Smaşçı enerjisi, Duvar uzanma erişimi (aynı tohum, aynı girdi)
        // Değerler veriden (karakter.json): denge ayarı testi kırmasın, test aktarımı kilitlesin.
        var smT = Karakter.Tarz("smasci"); var dvT = Karakter.Tarz("duvar");
        var sm = Karakter.Uygula(GearStats.Notr, "smasci"); if (Math.Abs(sm.enerji - smT.etki["enerji"]) > 1e-5 || sm.smacYor != smT.etki["smacYor"]) Fail("Smaşçı etkisi");
        var dv = new Match(3, new MatchOptions { easy = true, target = 5, gs = Karakter.Uygula(GearStats.Notr, "duvar") }); if (dv.GS.uzanma != dvT.etki["uzanma"]) Fail("tarz maça gitmedi");
        // unvanlar
        var p = new Ilerleme(); var u0 = Karakter.Kazanilan(p, 1, 0);
        if (u0.Count != 1 || u0[0].id != "mahalle" || Karakter.Gosterilen(p, 1, 0).id != "mahalle") Fail("başlangıç unvanı Mahalle oyuncusu");
        for (int b = 0; b < 6; b++) p.tur[0][b] = Ilerleme.KAZAN;
        if (Karakter.Gosterilen(p, 1, 0).id != "yerel" || Karakter.Kazanilan(p, 30, 0).Count != 3 || Karakter.Gosterilen(p, 30, 0).id != "efsane") Fail("Tur 1 → Yerel şampiyon, Sv 30 → Efsane");
        p.Unvan = "mahalle"; if (Karakter.Gosterilen(p, 30, 0).id != "mahalle") Fail("seçilen unvan gösterilmeli"); p.Unvan = "dunya"; if (Karakter.Gosterilen(p, 30, 0).id != "efsane") Fail("kazanılmamış seçili unvan düşmeli");
        // kayıt: tarz, unvan, ad, sayaçlar; bilinmeyen alan korunur
        p.Tarz = "duvar"; p.Unvan = "yerel"; p.Ad = "  Yasin\u0007 Birdie Smash Oyuncusu  "; p.MacSay(4); p.MacSay(2, 0, 0, true);
        var q = Ilerleme.Oku(p.Yaz(), 0, false);
        if (q.OranMac != 2 || q.OranGal != 1) Fail("galibiyet oranı sayacı (2026-12-01): " + q.OranMac + "/" + q.OranGal);
        if (q.Tarz != "duvar" || q.Unvan != "yerel" || q.Ad != "Yasin Birdie Sma" || q.Mac != 2 || q.Smac != 6 || q.Tur1Gecilen() != 6) Fail("karakter kaydı: " + q.Yaz());
        if (Ilerleme.AdTemizle("   ") != null || new Ilerleme().Tarz != "dengeli" || new Ilerleme().Ad != null) Fail("boş ad / varsayılan tarz");
        // 2026-11-07 beceri unvanları: eşikte açılır, öncesinde açılmaz; sayaçlar kayda yazılır; seçim yoksa gösterilen kariyer unvanı kalır
        var bk = new Ilerleme(); var b0 = Karakter.BeceriKazanilan(bk); bk.MacSay(299, 119, 79); bk.ImzaOkuSay(19);
        if (Karakter.YeniBeceri(bk, b0) != null) Fail("beceri unvanı eşikten önce açıldı");
        bk.MacSay(1, 1, 0); var yu = Karakter.YeniBeceri(bk, b0);
        if (yu == null || yu.id != "smacci" || !Karakter.BeceriKazanilan(bk).Contains("kale") || Karakter.BeceriKazanilan(bk).Contains("aldatici")) Fail("beceri unvanı eşikte açılmalı (smaç 300, karşılama 120)");
        bk.MacSay(0, 0, 1); bk.ImzaOkuSay(1); var bq = Ilerleme.Oku(bk.Yaz(), 0, false);
        if (Karakter.BeceriKazanilan(bq).Count != 4 || bq.Sayac("karsila") != 120 || bq.Sayac("aldat") != 80) Fail("beceri sayaçları kayda yazılmalı");
        // 2026-11-07 kademe: 400 aldatmada Aldatıcı II yeni unvan sayılır, ek " II", sonraki eşik 1500; kademe 1 kimliği değişmez
        var ka = System.Array.Find(Karakter.Unvanlar, x => x.id == "aldatici"); var kb0 = Karakter.BeceriKazanilan(bq); var kq = Ilerleme.Oku(bq.Yaz(), 0, false); kq.MacSay(0, 0, 320);
        var ky = Karakter.YeniBeceri(kq, kb0);
        if (ky == null || ky.id != "aldatici" || Karakter.KademeEki(ky, kq) != " II" || Karakter.SonrakiEsik(ky, kq) != 1500 || !Karakter.BeceriKazanilan(kq).Contains("aldatici:2") || Karakter.KademeEki(ka, bq) != "" || Karakter.SonrakiEsik(ka, bq) != 400) Fail("beceri unvanı kademesi");
        for (int b = 0; b < 6; b++) bq.tur[0][b] = Ilerleme.KAZAN; if (Karakter.Gosterilen(bq, 1, 0).id != "yerel") Fail("seçim yoksa kariyer unvanı gösterilmeli");
        // 2026-11-07 rakip sevinci: tarzın seçimi veride geçerli, bilinmeyen ya da boş kimlik varsayılana düşer
        foreach (var kv in Match.STIL) { if (Kozmetik.Bul(Kozmetik.SEVINC, kv.Value.sevinc ?? "") == null || Kozmetik.Bul(Kozmetik.MAC_SONU, kv.Value.macSonu ?? "") == null) Fail("rakip sevinci veride yok: " + kv.Key); }
        // 2026-12-14 kaybedince tepki (stil.json kayip): her adlı tarzın iki tepkisi tanımlı ve listede; Blaze ile Rocco ayrışır; bilinmeyen kimlik null
        foreach (var kv in Match.STIL) { if (Style.KayipGecerli(kv.Value.kayipUzun) == null || Style.KayipGecerli(kv.Value.kayipOrta) == null) Fail("rakip kaybedince tepkisi veride yok: " + kv.Key); }
        if (Match.STIL["smasci"].kayipUzun == Match.STIL["duvar"].kayipUzun || Style.KayipGecerli("uydurma") != null || Style.KayipGecerli(null) != null) Fail("kaybedince tepki: kişilik ya da doğrulama");
        if (Kozmetik.RakipSecim(Kozmetik.SEVINC, "uydurma") != "yumruk" || Kozmetik.RakipSecim(Kozmetik.MAC_SONU, null) != "zafer" || Kozmetik.RakipSecim(Kozmetik.SEVINC, "alkis") != "alkis") Fail("rakip sevinci varsayılanı");
        Console.WriteLine("tarz: " + string.Join(", ", T.Select(t => t.ad + " Sv" + t.sv)) + "; unvan " + Karakter.Unvanlar.Length + "; açılanlar Sv 4: " + string.Join(", ", Karakter.Acilanlar(4)) + "; Sv 18: " + string.Join(", ", Karakter.Acilanlar(18)));
    }

    static float SmacHizi(GearStats gs)
    {
        var rr = new Random(5); float sum = 0; int n = 0; const float dt = 1f / 60f;
        for (int m = 0; m < 4; m++)
        {
            var M = new Match(300 + m, new MatchOptions { easy = true, target = 11, gs = gs }); int guard = 0;
            while (!M.over && guard++ < 60 * 60 * 20)
            {
                if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && rr.NextDouble() < .05) M.SwipeServe(0, -200, 1.8f);
                Reach R; if (M.ReachInfo(out R) && rr.NextDouble() < .15) M.SwipeShot(new SwipeInput { dx = (float)(rr.NextDouble() * 100 - 50), dy = -250, speed = 2.3f, R = 40, dist = 5, side = 1 });
                M.Update(dt);
                foreach (var e in M.events) if (e.kind == Ev.Hit && e.who == "me" && e.type == "smash" && M.s != null) { sum += (float)Math.Sqrt(M.s.vx * M.s.vx + M.s.vy * M.s.vy + M.s.vz * M.s.vz); n++; }
                M.events.Clear();
            }
        }
        return n > 0 ? sum / n : 0;
    }

    // ---- 2026-10-26 adım 7–9 ----
    // Tur 3–4: imza bayrağı, tur ek zorluğu, Tur 1–2 dokunulmadı (tepki/hucum 1), uzunluklar.
    static void Turlar34()
    {
        for (int t = 0; t < 2; t++) if (KariyerVeri.Turlar[t].tepki != 1 || KariyerVeri.Turlar[t].hucum != 1) Fail("Tur " + (t + 1) + " ek zorluk almamalı");
        var t3 = KariyerVeri.Turlar[2]; var t4 = KariyerVeri.Turlar[3];
        if (!(t3.tepki < 1 && t3.hucum > 1 && t4.tepki < t3.tepki && t4.hucum > t3.hucum)) Fail("Tur 3–4 ek zorluğu artmalı");
        if (t3.b[0].stil != "vex" || !t3.b[5].patron || t3.b[5].stil != "vex" || t3.b[5].uzunluk != 15) Fail("Avrupa Turu: Vex yeni rakip ve patron");   // 2026-12-17 final 15
        if (t4.b[0].stil != "aria" || !t4.b[5].patron || t4.b[5].stil != "aria") Fail("Dünya Finalleri: Aria yeni rakip ve patron");
        foreach (var k in t4.b) if (k.uzunluk != (k.patron ? 15 : 7)) Fail("Dünya Finalleri 7 sayı, final 15: " + k.yer);   // 2026-12-17 (eskiden hepsi 11)
        int imzali = 0; foreach (var k in t4.b) if (k.imza) { imzali++; var r = KariyerVeri.Rakip(KariyerVeri.Global(3, k.basamak)); if (!r.patron || r.imza == null) Fail("imza bayraklı basamakta imza yok: " + k.yer); }
        if (imzali != 3) Fail("Dünya Finalleri'nde 3 imzalı basamak (Rocco, Nova, Vex) olmalı: " + imzali);
        var r0 = KariyerVeri.Rakip(KariyerVeri.Global(3, 3)); if (r0.patron || r0.imza != null) Fail("imzasız basamakta imza var");
        var r1 = KariyerVeri.RakipTaban(KariyerVeri.Global(2, 0));   // merdiven; üretilmiş kimliğin özelliği Rakiplers()'te if (Math.Abs(r1.tepki - Match.STIL["vex"].tepki * t3.tepki * t3.b[0].tepki) > 1e-5 || Math.Abs(r1.hucum - t3.hucum) > 1e-5) Fail("tur ek zorluğu rakibe binmedi");
        var y1 = KariyerVeri.RakipTaban(0); if (y1.tepki != Match.STIL[y1.id].tepki || y1.hucum != 1) Fail("Tur 1 rakibi değişti");
        foreach (var t in new[] { t3, t4 }) foreach (var k in t.b) if (k.yer.Length == 0 || k.yer.Contains("All England")) Fail("mekân adı");
        Console.WriteLine("Tur 3–4: Vex/Aria, " + imzali + " imzalı basamak, tepki " + t3.tepki + "/" + t4.tepki + ", hücum " + t3.hucum + "/" + t4.hucum + ", Tur 1–2 aynı");
    }

    // Antrenman görevleri: her görev 12 topta biter (takılmaz), yıldız eşikleri, kayıt (en iyi, geri alınmaz), ödül yalnız yeni yıldız.
    static void Drillar()
    {
        var R = new Random(5);
        if (Dril.Liste.Length != 22 || Dril.ToplamYildiz != 66) Fail("22 görev, 66 yıldız olmalı (vuruş laboratuvarı 2026-10-30, Spin file 2026-12-20)");
        foreach (var d in Dril.Liste) if (Array.IndexOf(Dril.GRUP, d.grup) < 0) Fail("görevin grubu yok: " + d.id);
        foreach (var d in Dril.Liste)
        {
            var M = new Match(31, new MatchOptions { easy = true, ogr = true, dril = d, target = 5 }); int guard = 0; float t = 0;
            if (M.Dril != d || M.ogr == null || M.gorevler.Count != 0) Fail("görev antrenman altyapısında açılmadı: " + d.id);
            while (!M.ogr.bitti && guard++ < 60 * 240)
            {
                if (d.olcu == "servis") { if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null) M.SwipeServe(0, -60, d.servis == "flick" ? 1.4f : .5f); }
                else { Reach re; if (M.ReachInfo(out re) && R.NextDouble() < .2) M.SwipeShot(new SwipeInput { dx = 0, dy = d.id == "blok" ? 120 : -200, speed = d.tip != null && Array.IndexOf(d.tip, "drop") >= 0 ? .5f : d.id == "kill" || d.id == "kose" || d.tip != null && (Array.IndexOf(d.tip, "smash") >= 0 || Array.IndexOf(d.tip, "drive") >= 0) ? 2.1f : 1.3f, R = 40, dist = 5, curved = d.id == "aldat" }); }
                if (d.olcu == "split" && M.s != null && M.s.from == "op" && M.clock - M.opHitAt > .15f) M.OnTouchDown();
                M.Update(1f / 60f); t += 1f / 60f; M.events.Clear();
                if (M.over) { Fail("görev maç sonuna gitti: " + d.id); break; }
            }
            if (!M.ogr.bitti || M.ogr.dene < d.top) Fail("görev 12 topta bitmedi: " + d.id + " top " + M.ogr.dene + " süre " + t.ToString("0"));
            if (t > 150) Fail("görev çok uzun: " + d.id + " " + t.ToString("0") + " sn");
            if (M.sc[0] + M.sc[1] != 0) Fail("görevde skor yazıldı: " + d.id);
            if (d.olcu == "servis" && M.DrilAlan() == null) Fail("kısa servis alanı yok");
        }
        // 2026-12-20 Spin file görevi: yalnız takla atan file sayılır (kavisli yavaş kaydırma), düz yavaş kaydırma sayılmaz
        {
            var SF = Dril.Bul("spin_file"); if (SF == null || !SF.spin || SF.grup != "file") Fail("Spin file görevi yok ya da spin değil");
            else
            {
                Func<bool, int> oyna = kv => { var M = new Match(33, new MatchOptions { easy = true, ogr = true, dril = SF, target = 5 }); int gd = 0;
                    while (!M.ogr.bitti && gd++ < 60 * 240) { Reach re; if (M.ReachInfo(out re) && R.NextDouble() < .2) M.SwipeShot(new SwipeInput { dx = 0, dy = -90, speed = .45f, R = 40, dist = 5, curved = kv, kavis = kv ? 1 : 0 }); M.Update(1f / 60f); M.events.Clear(); }
                    return M.ogr.isabet; };
                int ks = oyna(true), dz = oyna(false);
                if (ks < SF.esik[0]) Fail("Spin file görevinde kavisli kaydırma yıldız almadı: " + ks + "/12");
                if (dz != 0) Fail("Spin file görevinde düz kaydırma sayıldı: " + dz);
                Console.WriteLine("Spin file görevi: kavisli " + ks + "/12, düz " + dz + "/12");
            }
        }
        var D = Dril.Bul("derin"); if (D.Yildiz(D.esik[0] - 1) != 0 || D.Yildiz(D.esik[0]) != 1 || D.Yildiz(D.esik[2]) != 3 || D.Yildiz(12) != 3) Fail("yıldız eşikleri");
        // "Görevi bitir": o ana kadarki isabetle biter
        var B = new Match(32, new MatchOptions { easy = true, ogr = true, dril = D, target = 5 }); for (int i = 0; i < 120; i++) { B.Update(1f / 60f); B.events.Clear(); }
        B.DrilBitir(); for (int i = 0; i < 300 && !B.ogr.bitti; i++) { B.Update(1f / 60f); B.events.Clear(); } if (!B.ogr.bitti) Fail("görevi bitir çalışmadı");
        DonukDugme();
        // kayıt ve ödül
        var p = new Ilerleme();
        if (p.DrilKaydet("derin", 2) != 2 || p.DrilKaydet("derin", 1) != 0 || p.DrilYildiz("derin") != 2 || p.DrilKaydet("derin", 3) != 1 || p.AntrenmanYildiz != 3) Fail("görev yıldızı en iyi sonuç olmalı, geri alınmamalı");
        var p2 = Ilerleme.Oku(p.Yaz(), 0, false); if (p2.DrilYildiz("derin") != 3 || p2.AntrenmanYildiz != 3) Fail("görev yıldızı kayıtta kayboldu: " + p.Yaz());
        var g = new Gear(new BellekKayit(), 0); int tuy0 = g.eko.tuy; var o = g.DrilOdul(2); if (o.tuy != 2 * Gear.DRIL_TUY || o.xp != 2 * Gear.DRIL_XP || g.eko.tuy != tuy0 + 50) Fail("görev ödülü");
        if (g.DrilOdul(0).tuy != 0) Fail("tekrar oynanan görev ödül vermemeli");
        // 2026-11-10 seviye ödülü: tablo sabit (her seviye 40, 5'in katları büyük), toplam 2.720; yalnız seviye atlanınca,
        // maç Tüy'üne (reklam +%50 tabanı) karışmadan verilir; seviye atlamayan maç vermez.
        {
            int top = 0; for (int L = 1; L <= 31; L++) top += Gear.SvOdul(L);
            if (top != 2720 || Gear.SvOdul(1) != 0 || Gear.SvOdul(2) != 40 || Gear.SvOdul(5) != 150 || Gear.SvOdul(30) != 500 || Gear.SvOdul(31) != 0) Fail("seviye ödülü tablosu " + top);
            var gs = new Gear(new BellekKayit(), 0); gs.eko.gun = "x"; int t0 = gs.eko.tuy;
            var a = gs.Odul(true, false, 5, true, 0, 0, DateTime.Now);   // 50 XP: Sv 1'de kalır
            if (a.svTuy != 0 || gs.eko.tuy != t0 + a.tuy) Fail("seviye atlamayan maç seviye ödülü vermemeli");
            var b2 = gs.Odul(true, false, 21, true, 3, 10, DateTime.Now);   // 240 XP: Sv 1 → 3
            if (b2.once != 1 || b2.sonra != 3 || b2.svTuy != 80 || gs.eko.tuy != t0 + a.tuy + b2.tuy + 80) Fail("seviye ödülü Sv 1→3: " + b2.sonra + " / " + b2.svTuy);
            int once = b2.tuy, ek = gs.ReklamOdulu(b2); if (ek != OdulluReklam.NormalEk(once)) Fail("reklam ödülü seviye ödülünü büyütmemeli");
        }
        // kayıpta öneri: dışarı giden vuruşlar → derin clear; üç yıldızlıysa önerilmez
        var K = new Match(33, new MatchOptions { easy = true, target = 5 }); K.outsBen = 3; if (Dril.Oner(K, false, new Ilerleme()) != "derin") Fail("kayıpta derin clear önerilmeli");
        if (Dril.Oner(K, true, null) != null) Fail("galibiyette öneri olmamalı");
        var p3 = new Ilerleme(); p3.DrilKaydet("derin", 3); if (Dril.Oner(K, false, p3) == "derin") Fail("üç yıldızlı görev önerildi");
        // 2026-11-08 tek neden: ipucu ve ders aynı sırayı okur (Ozet.Neden); yeni oyuncuya ileri ders yok.
        var N = new Match(34, new MatchOptions { easy = true, target = 5 }); N.rakipFileSayi = 4; object na;
        if (Dril.Oner(N, false, new Ilerleme()) != "file_dibi" || !Ozet.Ipucu(N, false, out na).StartsWith("{0} file önüne")) Fail("rakip file önü: ipucu ve ders file dibi olmalı");
        var p4 = new Ilerleme(); p4.DrilKaydet("file_dibi", 3); if (Dril.Oner(N, false, p4) != "lift") Fail("file dibi üç yıldızlıysa lift");
        N.rakipFileSayi = 0; N.rakipSmacSayi = 3; if (Dril.Oner(N, false, new Ilerleme()) != "savunma") Fail("rakip smaçı: savunma");
        N.outsBen = 2; if (Dril.Oner(N, false, new Ilerleme()) != "derin") Fail("kendi dışarılarım önce: derin");
        var Y = new Match(35, new MatchOptions { easy = true, target = 5 }); Y.smashes = 1; Y.smacKarsila = 1; var pY = new Ilerleme(); pY.DrilKaydet("split", 3);
        for (int w0 = 0; w0 < 3; w0++) { string o0 = Dril.Oner(Y, false, pY, w0); if (o0 == "kill" || o0 == "aldat") Fail("yeni oyuncuya ileri ders: " + o0); }
        // Sonsuz ralli (2026-11-06): listeye/yıldıza girmez, ilk kaçan topta biter, skorsuz, kademe her 5 isabette artar,
        // bot birkaç vuruş tutturabilmeli (kademe 0 oynanabilir), eşik ilk geçişte bir kez.
        if (Array.IndexOf(Dril.Liste, Sonsuz.Tanim) >= 0 || Dril.Bul(Sonsuz.ID) != Sonsuz.Tanim) Fail("sonsuz ralli listede olmamalı, Bul bulmalı");
        if (Sonsuz.Kademe(4) != 0 || Sonsuz.Kademe(5) != 1 || Sonsuz.Kademe(500) != Sonsuz.TAVAN || Sonsuz.Havuz(0) != 1 || Sonsuz.Havuz(9) != 5) Fail("sonsuz kademe/havuz");
        if (Sonsuz.YeniEsik(21, 12) != 20 || Sonsuz.YeniEsik(21, 25) != 0 || Sonsuz.YeniEsik(9, 0) != 0 || Sonsuz.YeniEsik(31, 0) != 30) Fail("sonsuz eşik");
        // Bot kusursuz vurur (Kolay koşu yardımı her topa yetiştirir; ölçüm: 600 sn'de ~187 vuruş, 6. kademe dahil hepsi içeri):
        // demek ki hızlanan besleme ulaşılmaz değil. Bitişi sınamak için bot hedef sayıya gelince bırakır.
        int snTop = 0, snKarsi = 0; float snSure = 0; var Rs = new Random(9);
        for (int k = 0; k < 4; k++)
        {
            int hedef = 8 + 9 * k;   // 8, 17, 26, 35: her kademeden geçer
            var S = new Match(60 + k, new MatchOptions { easy = true, ogr = true, dril = Sonsuz.Tanim, target = 5 }); int guard = 0; float t = 0;
            while (!S.ogr.bitti && guard++ < 60 * 600)
            {
                Reach re; if (S.ogr.isabet < hedef && S.ReachInfo(out re) && Rs.NextDouble() < .25) S.SwipeShot(new SwipeInput { dx = (float)(Rs.NextDouble() - .5) * 40, dy = -200, speed = 1.3f, R = 40, dist = 5 });
                S.Update(1f / 60f); t += 1f / 60f; S.events.Clear(); if (S.over) { Fail("sonsuz ralli maç sonuna gitti"); break; }
            }
            if (!S.ogr.bitti) Fail("sonsuz ralli bitmedi: " + S.ogr.dene + " top");
            // 2026-11-28 karşılıklı ralli: antrenör topu geri oynar; karşıladığı top da isabettir, top (dene) yalnız sayı başına artar.
            if (S.ogr.isabet != hedef || S.ogr.dene > hedef + 1) Fail("sonsuz ralli ilk kaçışta bitmeli: hedef " + hedef + " top " + S.ogr.dene + " isabet " + S.ogr.isabet);
            snKarsi += S.ogr.isabet - (S.ogr.dene - 1);
            if (S.sc[0] + S.sc[1] != 0) Fail("sonsuz rallide skor yazıldı");
            snTop += S.ogr.isabet; snSure += t;
        }
        Console.WriteLine("sonsuz ralli: 4 oyun ilk kaçışta bitti (8/17/26/35 vuruş), tempo " + (snSure / snTop).ToString("0.00") + " sn/vuruş, antrenör karşıladı " + snKarsi);
        if (snKarsi <= 0) Fail("sonsuz ralli: antrenör hiç karşılık vermedi");
        // Yarım saha (2026-11-28): sol koridor dışı dışarı; antrenörün topu da koridora düşer.
        Sonsuz.yarim = true;
        { var Y2 = new Match(70, new MatchOptions { easy = true, ogr = true, dril = Sonsuz.Tanim, target = 5 }); int yd = 0, yt = 0, g2 = 0;
          if (!Y2.YarimSaha || !Y2.IsOut(Court.MID + .8f, 3f, false) || Y2.IsOut(Court.SL + .5f, 3f, false)) Fail("yarım saha sınırı");
          // 2026-11-29 (yasin: "halfcourt trainingde çiftler çizgileri de oyun alanına dahil olur"): sol çiftler yan koridoru
          // (x 0 … SL) iki tarafta içeri, çiftler çizgisi dahil; orta çizginin sağı dışarı; hedef bandı (DrilAlan) aynı alanı çizer.
          if (Y2.IsOut(.2f, 3f, false) || Y2.IsOut(.2f, Court.L - 3f, false) || Y2.IsOut(0f, 3f, false) || !Y2.IsOut(-.06f, 3f, false)
              || !Y2.IsOut(Court.MID + .1f, Court.L - 3f, false) || Y2.IsOut(Court.MID, 3f, false)) Fail("yarım saha: çiftler koridoru içeri, orta çizgi sağı dışarı");
          { var al = Y2.DrilAlan(); if (al == null || al[0] != 0f || al[1] != Court.MID) Fail("yarım saha hedef bandı çiftler çizgisinden orta çizgiye olmalı"); }
          if (Sonsuz.AnahtarZY(0, true) != "tuytop_sonsuz_y") Fail("yarım saha rekor anahtarı değişmemeli");
          while (!Y2.ogr.bitti && g2++ < 60 * 300)
          {
              Reach re; if (Y2.ogr.isabet < 12 && Y2.ReachInfo(out re) && Rs.NextDouble() < .25) Y2.SwipeShot(new SwipeInput { dx = -30, dy = -200, speed = 1.3f, R = 40, dist = 5 });
              Y2.Update(1f / 60f);
              foreach (var e in Y2.events) if (e.kind == Ev.Floor && e.who == "op") { yt++; if (e.x > Court.MID + .2f) yd++; }
              Y2.events.Clear();
          }
          Console.WriteLine("sonsuz yarım saha: isabet " + Y2.ogr.isabet + ", antrenör düşüşü " + yt + " (koridor dışı " + yd + ")");
          if (yd > 0) Fail("yarım saha: antrenör koridor dışına oynadı"); }
        Sonsuz.yarim = false;
        SerbestAntrenman(Rs);
        AntrenmanIzi();
        Console.WriteLine("antrenman görevleri: 8 görev 12 topta biter, yıldız en iyi sonuç, ödül yalnız yeni yıldız (+" + Gear.DRIL_TUY + " Tüy)");
    }

    // 2026-12-24 Topun izi (yasin: "Antrenman modunda, topun yeşil izi silinebilir olmalı. Açığ kapatılabilmeli"; Core/AntIz):
    // varsayılan açık; kapalıyken antrenmanın her türünde (Temel ders, bütün görevler, Sonsuz ralli, Serbest) çizilmez, maçta hep
    // çizilir; seçim kayıttan aynı döner, 30 Kasım'ın anahtarı ve biçimi değişmez.
    static void AntrenmanIzi()
    {
        if (!AntIz.acik || AntIz.VARSAYILAN != 1 || AntIz.ANAHTAR != "tuytop_ant_iz") Fail("antrenman izi: varsayılan açık, anahtar aynı olmalı");
        var tur = new List<Match> { new Match(90, new MatchOptions { easy = true, ogr = true, target = 5 }) };
        foreach (var d in Dril.Liste) tur.Add(new Match(90, new MatchOptions { easy = true, ogr = true, dril = d, target = 5 }));
        foreach (var d in new[] { Sonsuz.Tanim, Sonsuz.SerbestTanim }) tur.Add(new Match(90, new MatchOptions { easy = true, ogr = true, dril = d, target = 5 }));
        var mac = new Match(90, new MatchOptions { easy = true, target = 5 });
        foreach (bool a in new[] { false, true })
        {
            AntIz.acik = a; int k = AntIz.Kayit; AntIz.acik = !a; AntIz.Oku(k); if (AntIz.acik != a) Fail("antrenman izi: seçim kayıttan dönmedi (" + a + ")");
            foreach (var M in tur) if (AntIz.Cizilir(M) != a) Fail("antrenman izi " + (a ? "açıkken çizilmiyor" : "kapalıyken çiziliyor") + ": " + (M.Dril != null ? M.Dril.id : "temel ders"));
            if (!AntIz.Cizilir(mac)) Fail("maçta top izi antrenman seçimine bağlı olmamalı");
        }
        AntIz.Oku(AntIz.VARSAYILAN); if (!AntIz.acik) Fail("antrenman izi: kayıt yokken açık olmalı");
        Console.WriteLine("antrenman izi: " + tur.Count + " antrenman türünde kapanıyor, maçta etkisiz, seçim kayıttan dönüyor");
    }

    // 2026-11-29 Serbest antrenman (yasin: "Sayı sayılmaz sadece vuruşlara odaklanılır. Bu sonsuz serbest antrenman halfcourt
    // da full courtta olabilmeli"): listede/yıldızda yok, Bul bulur; kaçan top bitirmez ve yeni top gelir; isabet, skor, ralli
    // rekoru yazılmaz; kademe zorluğun BAS'ında sabit. Tam ve yarım sahada (yarımda antrenör koridora oynar).
    static void SerbestAntrenman(Random Rs)
    {
        if (Array.IndexOf(Dril.Liste, Sonsuz.SerbestTanim) >= 0 || Dril.Bul(Sonsuz.SERBEST_ID) != Sonsuz.SerbestTanim) Fail("serbest antrenman listede olmamalı, Bul bulmalı");
        for (int yi = 0; yi < 2; yi++)
        {
            Sonsuz.yarim = yi == 1; string ad = yi == 1 ? "yarım" : "tam";
            var S = new Match(80 + yi, new MatchOptions { easy = true, ogr = true, dril = Sonsuz.SerbestTanim, target = 5, bestRally = 0 });
            if (!S.SerbestAntrenman || S.YarimSaha != (yi == 1)) Fail("serbest antrenman kurulumu (" + ad + ")");
            int kayip = 0, servis = 0, vurus = 0, disari = 0, kayiptanSonraServis = 0; bool kayipOldu = false;
            for (int g = 0; g < 60 * 240; g++)
            {
                // ilk yarıda bot ara sıra vurur (karşılıklı ralli), sonra hiç vurmaz (her top kaçar)
                Reach re; if (g < 60 * 120 && S.ReachInfo(out re) && Rs.NextDouble() < .25) { S.SwipeShot(new SwipeInput { dx = yi == 1 ? -30 : (float)(Rs.NextDouble() - .5) * 40, dy = -200, speed = 1.3f, R = 40, dist = 5 }); vurus++; }
                S.Update(1f / 60f);
                foreach (var e in S.events)
                {
                    if (e.kind == Ev.Point && e.who == "op") { kayip++; kayipOldu = true; }
                    if (e.kind == Ev.Serve) { servis++; if (kayipOldu) { kayiptanSonraServis++; kayipOldu = false; } }
                    if (yi == 1 && e.kind == Ev.Floor && e.who == "op" && e.x > Court.MID + .2f) disari++;
                }
                S.events.Clear();
                if (S.over || S.ogr.bitti || S.DrilBitti) { Fail("serbest antrenman bitti (" + ad + "): top " + S.ogr.dene); break; }
            }
            Console.WriteLine("serbest antrenman " + ad + ": top " + S.ogr.dene + ", kaçan " + kayip + ", kaçandan sonra yeni top " + kayiptanSonraServis + ", isabet " + S.ogr.isabet + ", ralli rekoru " + S.bestRally);
            if (kayip < 5 || kayiptanSonraServis < kayip - 1) Fail("serbest antrenman: kaçandan sonra yeni top gelmeli (" + ad + ")");
            if (S.ogr.isabet != 0 || S.sc[0] + S.sc[1] != 0 || S.bestRally != 0 || S.YeniRekor) Fail("serbest antrenman: sayı/rekor yazıldı (" + ad + ")");
            if (disari > 0) Fail("serbest yarım saha: antrenör koridor dışına oynadı");
        }
        Sonsuz.yarim = false;
    }

    // Günün maçı: altın tarih, aynı gün aynı maç, 60 günde arka arkaya aynı değiştirici/rakip yok, hepsi görünür, kancalar.
    // 2026-11-10 inceleme (fikir 22:09 #3): maç sayısı tek kural (Match.MacSayisiDurum); şerit ve LED aynı. Fark > 1'de de
    // maç sayısı, tavan beraberliğinde "son sayı kazanır" (2), altın rallide (sayı 2) bir sayı eksikken de maç sayısı.
    static void MacSayisilari()
    {
        Func<int, int, int, string, int, int> d = (t, a, b, deg, no) =>
        {
            var M = new Match(3, new MatchOptions { easy = true, target = t, degistirici = deg });
            M.sc[0] = a; M.sc[1] = b;
            typeof(Match).GetField("sayiNo", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(M, no);
            return M.MacSayisiDurum();
        };
        if (d(11, 10, 5, null, 15) != 0) Fail("10–5 maç sayısı olmalı");
        if (d(11, 3, 10, null, 13) != 1) Fail("3–10 rakibin maç sayısı olmalı");
        if (d(11, 10, 10, null, 20) != -1) Fail("10–10 uzatma, maç sayısı yok");
        if (d(11, 11, 10, null, 21) != 0) Fail("11–10 maç sayısı");
        if (d(11, 14, 14, null, 28) != 2) Fail("14–14 tavan: son sayı kazanır");
        if (d(5, 6, 6, null, 12) != 2) Fail("6–6 (5 sayı) tavan: son sayı kazanır");
        if (d(21, 29, 29, null, 58) != 2) Fail("29–29 tavan: son sayı kazanır");
        if (d(11, 9, 5, "altin", 14) != 0) Fail("altın rallide 9–5 maç sayısı (sayı 2)");
        if (d(11, 9, 5, "altin", 13) != -1) Fail("altın olmayan rallide 9–5 maç sayısı değil");
        if (d(11, 9, 5, "uzun", 14) != -1) Fail("koşullu değiştirici 1 sayılır");
        Console.WriteLine("maç sayısı: tek kural, fark > 1, tavan, altın ralli");
    }

    // 2026-11-11 inceleme (fikir 02:05 #3): maç sonu başlığı. Geride kalma Point içinde izlenir; eşik hedefe göre.
    static void MacHikayeleri()
    {
        var pt = typeof(Match).GetMethod("Point", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var M = new Match(3, new MatchOptions { easy = true, target = 11 });
        var bw = typeof(Match).GetField("between", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
        foreach (var w in new[] { "op", "op", "op", "op", "op", "me", "me" }) { bw.SetValue(M, false); pt.Invoke(M, new object[] { w, "test", 0f, 0f }); }
        if (M.enBuyukGeri != 5 || M.geriBen != 0 || M.geriRakip != 5) Fail("hikâye: 0–5 en büyük gerilik izlenmeli " + M.enBuyukGeri + " " + M.geriBen + "–" + M.geriRakip);
        M.sc[0] = 11; M.sc[1] = 8; if (M.MacHikaye() != 1) Fail("hikâye: 0–5'ten 11–8 geri dönüş");
        M.sc[0] = 8; M.sc[1] = 11; if (M.MacHikaye() != 0) Fail("hikâye: kayıpta başlık değişmez");
        var K = new Match(3, new MatchOptions { easy = true, target = 11 }); K.enBuyukGeri = 3; K.sc[0] = 11; K.sc[1] = 6;
        if (K.MacHikaye() != 0) Fail("hikâye: 11'likte 3 gerilik sıradan");
        K.sc[0] = 12; K.sc[1] = 10; if (K.MacHikaye() != 2) Fail("hikâye: uzatma kıl payı");
        K.sc[0] = 15; K.sc[1] = 14; if (K.MacHikaye() != 2) Fail("hikâye: tavan kıl payı");
        var B = new Match(3, new MatchOptions { easy = true, target = 5 }); B.enBuyukGeri = 2; B.sc[0] = 5; B.sc[1] = 3;
        if (B.MacHikaye() != 1) Fail("hikâye: 5'likte 2 gerilik geri dönüş");
        var G = new Match(3, new MatchOptions { easy = true, target = 11, degistirici = "geri" });
        if (G.enBuyukGeri != Match.GERI_FARK || G.geriRakip != Match.GERI_FARK) Fail("hikâye: geri senaryosu başlangıç geriliği sayılır");
        var gp = Gelisim.CubukPayi(GearStats.Notr, new[] { 10, 0, 0, 0, 0 }, false); var ge = Gelisim.CubukPayi(GearStats.Notr, new[] { 10, 0, 0, 0, 0 }, true);
        if (gp[Gear.GUC] <= 0 || gp[Gear.KONTROL] != 0 || ge[Gear.GUC] != 0) Fail("çubuk payı: güç puanı Güç çubuğuna, eşit şartlarda sıfır");
        Console.WriteLine("maç sonu başlığı: geri dönüş/kıl payı; çubuk payı güç 10 puan = +" + gp[Gear.GUC]);
    }

    static void Gunlukler()
    {
        var a = Gunluk.Bugun(new DateTime(2026, 10, 26, 8, 0, 0)); var b = Gunluk.Bugun(new DateTime(2026, 10, 26, 23, 59, 0));
        if (a.tarih != "2026-10-26" || a.deg.id != b.deg.id || a.stil != b.stil || a.tohum != b.tohum || a.g != b.g || a.saha != b.saha) Fail("aynı gün aynı maç olmalı");
        // altın değer: aritmetik değişirse "herkes aynı maç" eski sürümle bozulur (bilinçli değişiklikte burası güncellenir)
        Console.WriteLine("günün maçı 2026-10-26: " + a.deg.id + " · " + a.stil + " · " + a.saha + " · g " + a.g + " · tohum " + a.tohum);
        if (a.deg.id != ALTIN_GUN[0] || a.stil != ALTIN_GUN[1] || a.saha != ALTIN_GUN[2]) Fail("Günün maçı altın değeri değişti: " + a.deg.id + "/" + a.stil + "/" + a.saha);
        var degSay = new Dictionary<string, int>(); var stilSay = new Dictionary<string, int>(); GunlukMac once = null;
        for (int i = 0; i < 70; i++)
        {
            var m = Gunluk.Bugun(new DateTime(2026, 10, 1).AddDays(i));
            if (once != null && (once.deg.id == m.deg.id || once.stil == m.stil)) Fail("arka arkaya aynı değiştirici/rakip: " + m.tarih);
            if (m.g < .72f - 1e-4 || m.g > .88f + 1e-4 || m.uzunluk != m.deg.uzunluk) Fail("günün maçı g/uzunluk: " + m.tarih);
            int c; degSay.TryGetValue(m.deg.id, out c); degSay[m.deg.id] = c + 1; stilSay.TryGetValue(m.stil, out c); stilSay[m.stil] = c + 1; once = m;
        }
        if (degSay.Count != 7 || stilSay.Count != 6) Fail("70 günde her değiştirici ve rakip görünmeli: " + degSay.Count + "/" + stilSay.Count);
        foreach (var kv in degSay) if (kv.Value != 10) Fail("değiştirici 7 günlük bloklarla dönmeli: " + kv.Key + " " + kv.Value);
        // kancalar: altın ralli (her 3. sayı 2), usta (rakip sert, koşu aynı), nefes (yorulma hızlı), patron (imza sık), serbest maç değişmez
        var g = Gunluk.Bugun(new DateTime(2026, 10, 1)); var st = Gunluk.Rakip(g);
        if (st.kariyer != -1 || (g.deg.id != "patron" && st.imza != null)) Fail("günün rakibi kariyer dışı, imzasız olmalı");
        foreach (var id in new[] { "altin", "uzun", "file", "usta", "nefes", "patron", "aldat" })
        {
            var M = new Match(41, new MatchOptions { easy = true, target = 11, stil = Match.STIL["duvar"].Clone(), degistirici = id });
            if (M.degistirici != id) Fail("değiştirici kurulmadı: " + id);
            if (id == "usta" && (!M.sert || !M.easy)) Fail("Usta günü: rakip sert olmalı, oyuncunun koşusu değişmemeli (2026-11-14)");
            if (id == "nefes" && !(M.GS.yorK > 1.3f)) Fail("nefes değiştiricisi yorulmayı hızlandırmadı");
            if (id == "patron" && (!M.stil.patron || M.stil.imzaAra != 2 || Match.STIL["duvar"].imzaAra == 2)) Fail("patron provası kaynağı değiştirdi ya da kurulmadı");
            int guard = 0, iki = 0, sayi = 0; var R = new Random(9);
            while (!M.over && guard++ < 60 * 60 * 30)
            {
                Bot(M, 1f / 60f); int s0 = M.sc[0] + M.sc[1], o0 = M.sc[1]; M.Update(1f / 60f); int d = M.sc[0] + M.sc[1] - s0; if (d > 0) { sayi++; if (d == 2) iki++; if (d > 2) Fail("sayı 2'den büyük"); if (id == "aldat" && M.sc[1] - o0 == 2) Fail("aldatma günü: rakibin sayısı 2 olmamalı"); }
                M.events.Clear();
            }
            if (!M.over) Fail("değiştiricili maç bitmedi: " + id);
            if (id == "altin" && Math.Abs(iki - sayi / 3) > 1) Fail("altın ralli her 3. sayı 2 değil: " + iki + "/" + sayi);
            if ((id == "nefes" || id == "usta" || id == "patron") && iki != 0) Fail("çift sayı olmamalı: " + id);
            if (Math.Max(M.sc[0], M.sc[1]) > 15) Fail("tavan aşıldı: " + id);
        }
        var serbest = new Match(41, new MatchOptions { easy = true, target = 11 }); if (serbest.degistirici != null) Fail("serbest maçta değiştirici");
        var p = new Ilerleme(); if (!p.GunlukKazan("2026-10-26") || p.GunlukKazan("2026-10-26") || !p.GunlukAlindi("2026-10-26") || p.GunlukAlindi("2026-10-27") || !p.GunlukKazan("2026-10-28") || p.GunlukSay != 2) Fail("günün ödülü günde bir kez");
        if (Ilerleme.Oku(p.Yaz(), 0, false).GunlukSon != "2026-10-28") Fail("günlük kayıt");
        Console.WriteLine("günün maçı: aynı gün aynı maç, 70 günde 7×10 değiştirici, arka arkaya tekrar yok, ödül günde bir");
    }
    static readonly string[] ALTIN_GUN = { "nefes", "vex", "salon" };   // 2026-10-26 ilk ölçüm "uzun"; 2026-11-08 "aldat" eklenince 7 değiştirici (bilinçli: 1.0 yayından önce, sürümler arası tek maç bozulmasın diye)

    // Usta yolu: belirlenimci sıra (24'lük çevrimde her basamak bir kez), g tavanı, final 11 sayı + imza, Usta zorluk, kayıt.
    static void UstaYollari()
    {
        var gor = new HashSet<int>(); for (int n = 0; n < UstaYolu.CEVRIM; n++) gor.Add(UstaYolu.Kaynak(n)); if (gor.Count != 24) Fail("Usta çevrimi 24 basamağı dolaşmalı");
        if (UstaYolu.Kaynak(30) != UstaYolu.Kaynak(30) || UstaYolu.Basamak(7).yer != UstaYolu.Basamak(7).yer) Fail("Usta yolu belirlenimci değil");
        var u = KariyerVeri.Usta; if (Math.Abs(UstaYolu.Basamak(0).g - u.g) > 1e-4 || UstaYolu.Basamak(100000).g > u.tavan + 1e-4) Fail("Usta g kuralı");
        var f = UstaYolu.Basamak(5); if (!f.final || f.uzunluk != u.finalUzunluk || UstaYolu.Basamak(4).final) Fail("her 6. basamak final");
        var r = UstaYolu.Rakip(5); if (r.usta != 5 || r.kariyer != -1 || (r.imza != null) != r.patron) Fail("Usta rakibi");
        var rn = UstaYolu.Rakip(4); if (rn.imza != null || rn.patron) Fail("final dışı Usta basamağında imza");
        for (int n = 0; n < 48; n++) { var gid = UstaYolu.GorevId(n); if (Match.GorevBul(gid) == null) Fail("Usta görevi yok: " + n); if (gid == "okudun" && UstaYolu.Rakip(n).imza == null) Fail("imzasız Usta basamağında imza görevi"); }
        var M = new Match(51, new MatchOptions { easy = false, target = 5, stil = UstaYolu.Rakip(2) }); if (M.BasamakGorevi == null || M.BasamakGorevi.id != UstaYolu.GorevId(2)) Fail("Usta basamak görevi ilk görev olmalı");
        var p = new Ilerleme(); if (p.UstaAcik) Fail("Usta yolu baştan açık olmamalı");
        if (p.UstaIsle(0, false, true) != 1 || p.UstaIsle(0, false, true) != 0 || p.Usta != 0 || p.UstaIsle(0, true, true) != 1 || p.Usta != 1 || p.UstaIsle(0, true, true) != 0 || p.UstaYildiz != 2) Fail("Usta yıldızları: görev kayıpta da, bir kez; geçilen basamak sayılmaz");
        var p2 = Ilerleme.Oku(p.Yaz(), 0, false); if (p2.Usta != 1 || p2.UstaYildiz != 2) Fail("Usta kaydı");
        p.ImzaOkuSay(3); if (Ilerleme.Oku(p.Yaz(), 0, false).ImzaOkunan != 3) Fail("imza okuma sayacı");
        if (!Career.Line(Tamam()).StartsWith("Usta yolu: 1. basamak")) Fail("kariyer bitince satır Usta yolunu göstermeli: " + Career.Line(Tamam()));
        Console.WriteLine("Usta yolu: 24'lük çevrim, g " + u.g + "→" + u.tavan + ", 6'da bir final, kazan + görev yıldızı, kayıt");
    }
    // 2026-11-02 hedef eşya (Core/Hedef): seviye kilitli eşya hedef olmaz, alınan hedef düşer, oran/kalan, "hazır" yalnız
    // eşiği geçen maçta, ödül alt yazısında en büyük ek + kalan sayısı.
    // 2026-11-10 oyuncu gelişimi (Core/Gelisim): puan yalnız seviyeden, dal tavanı 10, bozuk kayıt kırpılır, geri alma
    // ücretsiz, eşit şartlarda etkisiz, etki ekipman yuva seviyesinin (%18) altında.
    // 2026-11-10 Efsane kademeleri: Sv 30 üstü her 6.000 XP +300 Tüy; seviye 30'da kalır, geriye dönük ödeme yok.
    static void Efsaneler()
    {
        int t = Gear.Sv30Xp();
        if (Gear.EfsaneOf(0) != 0 || Gear.EfsaneOf(t - 1) != 0 || Gear.EfsaneOf(t) != 0 || Gear.EfsaneOf(t + Gear.EFSANE_XP - 1) != 0 || Gear.EfsaneOf(t + Gear.EFSANE_XP) != 1) Fail("efsane: eşikler");
        var g = new Gear(new BellekKayit(), 0); g.eko.xp = t + Gear.EFSANE_XP - 10; int n, k;
        if (g.Seviye() != 30 || g.Efsane() != 0 || !g.EfsaneIlerleme(out n, out k) || n != 0 || k != Gear.EFSANE_XP - 10) Fail("efsane: ilerleme");
        int tuy0 = g.eko.tuy; var o = g.DrilOdul(1);
        if (o.efsane != 1 || o.efsaneTuy != Gear.EFSANE_TUY || g.eko.tuy != tuy0 + o.tuy + Gear.EFSANE_TUY || g.Seviye() != 30 || o.svTuy != 0) Fail("efsane: kademe atlanınca +300, seviye 30'da kalır");
        tuy0 = g.eko.tuy; o = g.DrilOdul(1); if (o.efsane != 0 || g.eko.tuy != tuy0 + o.tuy) Fail("efsane: kademe atlanmadan ödül yok");
        var e = new Gear(new BellekKayit(), 0); e.eko.xp = t + 5 * Gear.EFSANE_XP; tuy0 = e.eko.tuy; o = e.DrilOdul(1);
        if (o.efsane != 0 || e.eko.tuy != tuy0 + o.tuy || e.Efsane() != 5) Fail("efsane: geriye dönük ödeme olmamalı");
        var d = new Gear(new BellekKayit(), 0); d.eko.xp = 50; if (d.EfsaneIlerleme(out n, out k) || d.Efsane() != 0) Fail("efsane: Sv 30 altında yok");
        if (Gelisim.Toplam(30) != 29) Fail("efsane: gelişim puanı vermez");
    }
    // 2026-11-10 smaç hareketi (Kozmetik.SMAC): Tüy ile satılmaz, yalnız seviyeyle açılır; seçim kaydı korunur.
    static void SmacHareketleri()
    {
        var l = Kozmetik.Liste(Kozmetik.SMAC); if (l.Length < 4 || l[0].id != "duz") Fail("smaç hareketi: liste");
        int once = 0; foreach (var o in l) { if (o.fiyat != 0) Fail("smaç hareketi Tüy ile satılmaz: " + o.id); if (o.sv < once || o.sv > 30) Fail("smaç hareketi seviyesi sıralı ve ≤ 30: " + o.id); once = o.sv; }
        var g = new Gear(new BellekKayit(), 0);
        if (!Kozmetik.Sahip(g, Kozmetik.SMAC, "duz") || Kozmetik.Sahip(g, Kozmetik.SMAC, "yay") || Kozmetik.Durum(g, Kozmetik.SMAC, "yay", "duz") != ModelDurum.Kilitli) Fail("smaç hareketi: Sv 1'de yalnız düz");
        g.eko.xp = Gear.Sv30Xp(); foreach (var o in l) if (!Kozmetik.Sahip(g, Kozmetik.SMAC, o.id)) Fail("smaç hareketi Sv 30'da açık olmalı: " + o.id);
        if (Array.IndexOf(Kozmetik.KAT, Kozmetik.SMAC) < 0) Fail("smaç hareketi KAT'ta yok (kayıt ve kart dolaşmaz)");
    }
    // 2026-11-15 Dolap gösterim sırası (Kozmetik.Gosterim): her kategoride ilk öğe varsayılan, sonrası seviye azalmaz,
    // aynı öğeler (kayıp/çift yok); Liste() veri sırası değişmez (varsayılan ve kayıt aynı).
    static void KozmetikGosterim()
    {
        foreach (var k in Kozmetik.KAT)
        {
            var l = Kozmetik.Liste(k); var g = Kozmetik.Gosterim(k); if (l.Length != g.Length) Fail("gösterim: uzunluk " + k);
            if (g.Length == 0) continue; if (g[0].id != Kozmetik.Varsayilan(k)) Fail("gösterim: ilk öğe varsayılan değil " + k);
            for (int i = 2; i < g.Length; i++) if (g[i].sv < g[i - 1].sv || (g[i].sv == g[i - 1].sv && g[i].fiyat < g[i - 1].fiyat)) Fail("gösterim: sıra " + k + " " + g[i].id);
            var h = new HashSet<string>(); foreach (var o in g) h.Add(o.id); foreach (var o in l) if (!h.Contains(o.id)) Fail("gösterim: kayıp " + k + " " + o.id);
            if (!object.ReferenceEquals(Kozmetik.Gosterim(k), g)) Fail("gösterim: önbellek " + k);
        }
    }
    static void Gelisimler()
    {
        if (Gelisim.Toplam(1) != 0 || Gelisim.Toplam(2) != 1 || Gelisim.Toplam(30) != 29 || Gelisim.Toplam(99) != 29 || Gelisim.Toplam(0) != 0) Fail("gelişim: puan = seviye - 1, 29'da durur");
        if (Gelisim.GORUNEN.Length * Gelisim.TAVAN <= Gelisim.Toplam(30)) Fail("gelişim: Sv 30'da her dal dolmamalı (seçim kalmaz)");
        var p = Gelisim.Oku(null, 10); if (Gelisim.Harcanan(p) != 0 || Gelisim.Bos(p, 10) != 9) Fail("gelişim: boş kayıt");
        p = Gelisim.Oku("3,2,0,0,0", 4); if (Gelisim.Yaz(p) != "3,0,0,0,0,0,0,0") Fail("gelişim: seviyeden fazlası sondan kırpılmalı: " + Gelisim.Yaz(p));
        p = Gelisim.Oku("99,-5,x", 30); if (Gelisim.Yaz(p) != "10,0,0,0,0,0,0,0") Fail("gelişim: bozuk değer 0..10'a çekilmeli: " + Gelisim.Yaz(p));
        p = Gelisim.Oku("2,1", 3); if (Gelisim.Yaz(p) != "2,0,0,0,0,0,0,0" || Gelisim.Bos(p, 3) != 0) Fail("gelişim: kısa kayıt");
        p = new int[Gelisim.DAL]; int sv = 30, n = 0; while (Gelisim.Ver(p, Gelisim.GUC, sv)) n++; if (n != 10 || p[0] != 10 || Gelisim.VerOlur(p, Gelisim.GUC, sv)) Fail("gelişim: dal tavanı 10");
        // 2026-11-26: Tatlı nokta ve Dayanıklılık kalktı; verilmez, eski kayıttaki puanı okurken boşa döner.
        if (Gelisim.Ver(p, Gelisim.TATLI, sv) || Gelisim.Ver(p, Gelisim.DAYAN, sv)) Fail("gelişim: kalkan dala puan verilmez");
        if (Gelisim.Yaz(Gelisim.Oku("0,0,5,0,4", 30)) != "0,0,0,0,0,0,0,0" || Gelisim.Bos(Gelisim.Oku("2,0,5,0,4", 10), 10) != 7) Fail("gelişim: kalkan dalların puanı geri dönmeli");
        while (Gelisim.Ver(p, Gelisim.KONTROL, sv)) { } while (Gelisim.Ver(p, Gelisim.CABUK, sv)) { }
        if (Gelisim.Bos(p, sv) != 0 || p[3] != 9 || Gelisim.Ver(p, Gelisim.CABUK, sv)) Fail("gelişim: puan bitince verilmez");
        if (!Gelisim.GeriAl(p, Gelisim.GUC) || Gelisim.Bos(p, sv) != 1 || !Gelisim.Ver(p, Gelisim.CABUK, sv) || Gelisim.GeriAl(p, Gelisim.DAYAN)) Fail("gelişim: geri alma ücretsiz, boş daldan alınmaz");
        if (Gelisim.Oku(Gelisim.Yaz(p), sv)[3] != 10 || Gelisim.Yaz(Gelisim.Oku(Gelisim.Yaz(p), sv)) != Gelisim.Yaz(p)) Fail("gelişim: kayıt gidiş dönüş");
        // 2026-12-12 altı dal (yasin "3 kategori az"): Sıçrama/Uzanma/Aldatma kendi çarpanında; eski beş alanlı kayıt okunur.
        if (Gelisim.GORUNEN.Length != 6 || Array.IndexOf(Gelisim.GORUNEN, Gelisim.TATLI) >= 0 || Array.IndexOf(Gelisim.GORUNEN, Gelisim.DAYAN) >= 0) Fail("gelişim: altı görünen dal, kalkanlar dışarıda");
        if (Gelisim.Yaz(Gelisim.Oku("4,3,0,2,0", 30)) != "4,3,0,2,0,0,0,0") Fail("gelişim: eski beş alanlı kayıt okunmalı");
        var p8 = new[] { 0, 0, 0, 0, 0, 10, 10, 10 }; var g8 = Gelisim.Uygula(GearStats.Notr, p8, false);
        if (Math.Abs(g8.sicrama - 1.5f) > 1e-4 || Math.Abs(g8.erisim - 1.15f) > 1e-4 || Math.Abs(g8.aldat - 1.25f) > 1e-4) Fail("gelişim: yeni dalların tavanı (×1,5 / ×1,15 / ×1,25)");
        if (g8.enerji != 1 || g8.uzanma != 1 || g8.slice != 1 || g8.guc != 1) Fail("gelişim: yeni dallar tarz/ekipman alanını büyütmez (Smaşçı/Duvar anı, Kesici kapısı)");
        if (.34f * g8.sicrama * 2 < 1 || .34f * 2 >= 1) Fail("gelişim: Sıçrama tavanında iki temiz vuruş enerjiyi doldurmalı, nötrde dolmamalı");
        if (Gelisim.Uygula(GearStats.Notr, p8, true) != GearStats.Notr) Fail("gelişim: yeni dallar eşit şartlarda etkisiz");
        var tam = new[] { 10, 10, 10, 10, 10, 0, 0, 0 }; var g = Gelisim.Uygula(GearStats.Notr, tam, false);
        if (Math.Abs(g.guc - 1.20f) > 1e-4 || Math.Abs(g.kontrol - 1.20f) > 1e-4 || g.tatli != 1 || Math.Abs(g.kosu - 1.16f) > 1e-4 || g.yorK != 1) Fail("gelişim: tavan etkisi (2026-11-26: +%20/+%16, kalkan dallar etkisiz)");
        if (g.guc > 1.20f + 1e-4 || g.kontrol > 1.20f + 1e-4) Fail("gelişim: etki +%20'yi aşmamalı (yasin kartı)");
        if (GearStats.Notr.guc != 1 || Gelisim.Uygula(GearStats.Notr, tam, true) != GearStats.Notr || Gelisim.Uygula(GearStats.Notr, new int[Gelisim.DAL], false) != GearStats.Notr) Fail("gelişim: eşit şartlarda ve puansız etkisiz, Notr değişmez");
        if (g.hiz != 1 || g.enerji != 1 || g.slice != 1 || g.uzanma != 1 || g.sicrama != 1 || g.erisim != 1 || g.aldat != 1) Fail("gelişim: eski dallar yeni çarpanlara dokunmaz");
        if (Array.IndexOf(BulutKayit.METIN, Gelisim.ANAHTAR) < 0) Fail("gelişim: dağılım buluta gitmeli");
        Console.WriteLine("Gelişim: Sv 30'da 29 puan / " + Gelisim.GORUNEN.Length * Gelisim.TAVAN + " yuva, tavan güç ×" + g.guc.ToString("0.00") + " koşu ×" + g.kosu.ToString("0.00") + " yorulma ×" + g.yorK.ToString("0.00") + ", smaç hızı ×" + (SmacHizi(Gelisim.Uygula(GearStats.Notr, new[] { 10, 0, 0, 0, 0 }, false)) / SmacHizi(GearStats.Notr)).ToString("0.000"));
    }
    // 2026-11-10 Dolap koleksiyon sayımı ve "Sıradaki": sayım kayıttan, aynı hareket iki kez sayılmaz, sıradaki eşya
    // önce seviyesi yeten en ucuz, yoksa en yakın seviye; alınınca değişir, hepsi alınınca null.
    static void DolapSayim()
    {
        var g = SvGear(1, 0); int top = 0, shp = 0;
        foreach (var k in Kozmetik.KAT) { int s, t; Kozmetik.Sayim(g, k, out s, out t); if (s > t || t < 0) Fail("dolap sayım: sahip toplamı aşamaz " + k); if (k != Kozmetik.MAC_SONU && s < 1) Fail("dolap sayım: Sv 1'de her kategoride en az bir ücretsiz öğe olmalı " + k); top += t; shp += s; }
        int ms, mt; Kozmetik.Sayim(g, Kozmetik.MAC_SONU, out ms, out mt); int ortak = 0; foreach (var o in Kozmetik.Liste(Kozmetik.MAC_SONU)) if (Kozmetik.Bul(Kozmetik.SEVINC, o.id) != null) ortak++;
        if (mt != Kozmetik.Liste(Kozmetik.MAC_SONU).Length - ortak) Fail("dolap sayım: ortak hareket iki kez sayılmamalı");
        string kat; var sr = Kozmetik.Siradaki(g, Kozmetik.KAT, out kat);
        if (sr == null || kat == null || Kozmetik.Sahip(g, kat, sr.id)) Fail("dolap sıradaki: sahip olunmayan bir eşya dönmeli");
        foreach (var k in Kozmetik.KAT) foreach (var o in Kozmetik.Liste(k)) if (!Kozmetik.Sahip(g, k, o.id) && o.sv <= 1 && sr.sv <= 1 && o.fiyat < sr.fiyat && !(k == Kozmetik.MAC_SONU && Kozmetik.Bul(Kozmetik.SEVINC, o.id) != null)) Fail("dolap sıradaki: seviyesi yeten en ucuz olmalı");
        string kat2; if (Kozmetik.Siradaki(g, Kozmetik.KAT, out kat2) != sr || kat2 != kat) Fail("dolap sıradaki: aynı kayıtta aynı eşya");
        var z = SvGear(30, 0); int n = 0;
        while (true) { string k; var o = Kozmetik.Siradaki(z, Kozmetik.KAT, out k); if (o == null) break; if (o.sv > 30) Fail("dolap sıradaki: Sv 30'da kilitli kalmamalı"); z.eko.tuy = o.fiyat; if (!Kozmetik.Al(z, k, o.id, null)) Fail("dolap sıradaki: Sv 30'da alınabilmeli " + k + ":" + o.id); if (++n > 500) { Fail("dolap sıradaki: bitmiyor"); break; } }
        int zs = 0, zt = 0; foreach (var k in Kozmetik.KAT) { int s, t; Kozmetik.Sayim(z, k, out s, out t); zs += s; zt += t; }
        if (zs != zt || zt != top) Fail("dolap sayım: hepsi alınınca sahip = toplam (" + zs + "/" + zt + ")");
        Console.WriteLine("Dolap: Sv 1'de " + shp + "/" + top + ", sıradaki " + kat + ":" + sr.id + " (" + sr.fiyat + " Tüy), " + n + " alımla tamam");
    }
    static void HedefEsya()
    {
        string kat, id; if (!Hedef.Oku("sirt:yildiz_pelerin", out kat, out id) || kat != "sirt" || id != "yildiz_pelerin") Fail("hedef: kayıt okunmalı");
        if (Hedef.Oku("bozuk", out kat, out id) || Hedef.Oku(":x", out kat, out id) || Hedef.Oku("x:", out kat, out id) || Hedef.Oku(null, out kat, out id)) Fail("hedef: bozuk kayıt reddedilmeli");
        var yp = Kozmetik.Bul(Kozmetik.SIRT, "yildiz_pelerin"); string kayit = Hedef.Yaz(Kozmetik.SIRT, "yildiz_pelerin");
        Func<string, string> sec = k => "yok";
        var dusuk = SvGear(1, 0); if (Hedef.Coz(dusuk, kayit, sec).gecerli) Fail("hedef: seviye kilitli eşya hedef olmamalı (seviye ve Tüy ayrı)");
        var g = SvGear(yp.sv, 100); var b = Hedef.Coz(g, kayit, sec);
        if (!b.gecerli || b.fiyat != yp.fiyat || b.ad != yp.ad || b.model) Fail("hedef: seviyesi gelmiş eşya hedef olmalı");
        if (Hedef.Kalan(b.fiyat, 100) != yp.fiyat - 100 || Hedef.Kalan(b.fiyat, yp.fiyat + 5) != 0) Fail("hedef: kalan");
        if (Math.Abs(Hedef.Oran(1000, 250) - .25f) > 1e-5 || Hedef.Oran(1000, 5000) != 1 || Hedef.Oran(0, 0) != 1) Fail("hedef: oran");
        if (!Hedef.YeniHazir(1000, 900, 1000) || Hedef.YeniHazir(1000, 1000, 1200) || Hedef.YeniHazir(1000, 100, 900)) Fail("hedef: hazır yalnız eşiği geçen maçta");
        g.eko.tuy = yp.fiyat; if (!Kozmetik.Al(g, Kozmetik.SIRT, "yildiz_pelerin", "yok") || Hedef.Coz(g, kayit, sec).gecerli) Fail("hedef: alınan eşya hedef olarak düşmeli");
        if (Hedef.Coz(g, Hedef.Yaz(Kozmetik.SIRT, "yok_boyle"), sec).gecerli || Hedef.Coz(g, "boyle:kat", sec).gecerli) Fail("hedef: bilinmeyen eşya geçersiz");
        if (Hedef.Coz(g, Hedef.Yaz(Kozmetik.SIRT, "yok"), sec).gecerli) Fail("hedef: ücretsiz/seçili öğe hedef olmamalı");
        // ekipman modeli (ayakkabı dahil): ücretli, sahip olunmayan, seviyesi gelmiş bir model hedef olur
        var gm = SvGear(30, 0); string mk = null;
        foreach (var yv in Gear.MODEL_YUVA) { foreach (var kv in Gear.GEAR[yv]) if (kv.Value.fiyat > 0 && gm.Durum(yv, kv.Key) == ModelDurum.Alinir) { mk = Hedef.Yaz(yv, kv.Key); break; } if (mk != null) break; }
        if (mk == null) Fail("hedef: Sv 30'da ücretli alınabilir model yok"); else { var bm = Hedef.Coz(gm, mk, sec); if (!bm.gecerli || !bm.model) Fail("hedef: ekipman modeli hedef olmalı " + mk); }
        int d; var ek = new List<string> { "günün ilk galibiyeti +50", "yeni basamak +60", "yeni yıldız +20" };
        if (Hedef.EnBuyukEk(ek, out d) != "yeni basamak +60" || d != 2) Fail("ödül alt yazısı: en büyük ek ve kalan sayısı");
        if (Hedef.EnBuyukEk(new List<string>(), out d) != null || d != 0 || Hedef.EnBuyukEk(new List<string> { "Günün maçı +40" }, out d) != "Günün maçı +40" || d != 0) Fail("ödül alt yazısı: boş/tek");
        Console.WriteLine("Hedef eşya: kilitli olmaz, alınınca düşer, hazır eşikte; ödül satırı en büyük ek + " + d);
    }
    static Ilerleme Tamam() { var p = Ilerleme.Oku(null, 6, true); for (int g = 6; g < KariyerVeri.TUR * KariyerVeri.BASAMAK; g++) p.Isle(g, true, false, 5, 4, 5); return p; }

    // 2026-12-31 paketten gelen Tüy güç almaz (Ekonomi.satin): ekipman modeli ve yuva kademesi yalnız kazanılmış Tüy'e bakar,
    // görünüm önce paketten geleni harcar, kayıt taşır; eski kayıt ve eski defter olduğu gibi her yerde geçer.
    static void SatinGucAlmaz()
    {
        var bk = new BellekKayit(); var bg = SvGear(30, 0); TuyDukkan.Teslim(bg, bk, TuyDukkan.PAKETLER[3].id, "G1"); int f, kp;
        foreach (var y in Gear.YUVA) if (bg.YukseltOlur(y.k, out f, out kp) || bg.Yukselt(y.k)) Fail("satın alınan Tüy yuva kademesi almamalı: " + y.k);
        foreach (var y in Gear.MODEL_YUVA) foreach (var m in Gear.GEAR[y].Values) if (m.fiyat > 0 && (bg.AlOlur(y, m.id) || bg.Al(y, m.id))) Fail("satın alınan Tüy ekipman almamalı: " + y + ":" + m.id);
        if (bg.eko.tuy != 20000) Fail("satın alınan Tüy: reddedilen alım bakiyeye dokunmamalı");
        KozmetikOge ko = null; foreach (var x in Kozmetik.Liste(Kozmetik.SAPKA)) if (x.fiyat > 0 && x.fiyat < 20000 && x.sv <= 30) { ko = x; break; }
        if (ko == null || !Kozmetik.Al(bg, Kozmetik.SAPKA, ko.id, null) || bg.eko.satin != 20000 - ko.fiyat || bg.eko.GucTuy != 0) Fail("görünüm önce paketten gelen Tüy'ü harcamalı");
        bg.eko.tuy += 5000; if (!bg.Yukselt(Gear.YUVA[0].k) || bg.eko.satin != 20000 - ko.fiyat || bg.eko.GucTuy != 5000 - Gear.YUK_FIYAT[0]) Fail("kazanılmış Tüy yuva kademesi almalı, paketten gelene dokunmamalı");
        if (Hedef.Cuzdan(bg, true) != bg.eko.GucTuy || Hedef.Cuzdan(bg, false) != bg.eko.tuy) Fail("hedef: ekipmanda kazanılmış Tüy, kozmetikte bakiye");
        var ek = new BellekKayit(); ek.Set("tuytop_ekonomi", "{\"tuy\":9000,\"xp\":90000,\"sv\":{\"raket\":4}}"); var eg = new Gear(ek, 0);
        if (eg.eko.satin != 0 || eg.eko.GucTuy != 9000 || eg.eko.sv["raket"] != 4) Fail("eski kayıt: alınmış Tüy ve yükseltme olduğu gibi kalmalı");
        eg.EkoYaz(); if (ek.Get("tuytop_ekonomi").Contains("satin")) Fail("paket almamış oyuncunun kaydına alan eklenmemeli");
        eg.eko.satin = 700; eg.EkoYaz(); if (new Gear(ek, 0).eko.satin != 700) Fail("görünüm Tüy'ü kayıttan geri gelmeli");
        // bulut: eski defterden (gorunum alanı yok) gelen Tüy her yerde geçer, yeni defterden gelen yalnız görünümde
        Func<string, string> bl = df => BulutKayit.Goruntu(k => k == TuyDukkan.ANAHTAR ? df : k == "tuytop_ekonomi" ? "{\"tuy\":1,\"xp\":50}" : null, k => null);
        var b1 = Json.Obj(Json.Parse(BulutKayit.SatinBirlestir("{\"tuy\":10,\"xp\":80}", null, bl("{\"toplam\":3500,\"islem\":[\"E1\"]}"))[0]));
        var r2 = BulutKayit.SatinBirlestir("{\"tuy\":10,\"xp\":80}", null, bl("{\"toplam\":4500,\"gorunum\":1000,\"islem\":[\"E1\",\"Y1\"]}")); var b2 = Json.Obj(Json.Parse(r2[0]));
        if (Json.Num(b1, "tuy", 0) != 3510 || Json.Num(b1, "satin", 0) != 0) Fail("bulut: eski alım güç kısıtı almamalı");
        if (Json.Num(b2, "tuy", 0) != 4510 || Json.Num(b2, "satin", 0) != 1000 || TuyDukkan.Defter.Oku(r2[1]).gorunum != 1000) Fail("bulut: yeni alım görünüm Tüy'ü olarak gelmeli");
        // 2027-01-01 iki cihaz birbirinden habersiz aynı büyüklükte paket aldı: ikisi de sayılır, yeniden birleşince çoğalmaz
        var ca = new BellekKayit(); var cb = new BellekKayit(); var ga = new Gear(ca, 0); var gb = new Gear(cb, 0); TuyDukkan.Teslim(ga, ca, TuyDukkan.PAKETLER[0].id, "A1"); TuyDukkan.Teslim(gb, cb, TuyDukkan.PAKETLER[0].id, "B1");
        Func<IKayit, string> bg2 = kk => BulutKayit.Goruntu(k => k == TuyDukkan.ANAHTAR || k == "tuytop_ekonomi" ? kk.Get(k) : null, k => null);
        if (BulutKayit.Karsilastir(ca.Get("tuytop_ekonomi"), bg2(cb), ca.Get(TuyDukkan.ANAHTAR)) != BulutKayit.Karar.Birlestir) Fail("bulut: iki cihazda alım birleşmeli");
        var r3 = BulutKayit.SatinBirlestir(ca.Get("tuytop_ekonomi"), ca.Get(TuyDukkan.ANAHTAR), bg2(cb)); ca.Set("tuytop_ekonomi", r3[0]); ca.Set(TuyDukkan.ANAHTAR, r3[1]); ga = new Gear(ca, 0);
        if (ga.eko.tuy != 2000 || ga.eko.satin != 2000 || TuyDukkan.Toplam(r3[1]) != 2000) Fail("bulut: iki cihazda ayrı alınan paketlerin ikisi de kalmalı: " + ga.eko.tuy);
        // hiç alım yapmamış ama daha çok oynanmış cihazın görüntüsü yüklenince bu cihazın paketi yeni cüzdana eklenir
        string bos = BulutKayit.Goruntu(k => k == "tuytop_ekonomi" ? "{\"tuy\":70,\"xp\":900}" : null, k => null); var r5 = BulutKayit.YukleSonrasiBirlestir("{\"tuy\":70,\"xp\":900}", BulutKayit.BulutDefterMetni(bos), ca.Get(TuyDukkan.ANAHTAR));
        if (r5 == null || Json.Num(Json.Obj(Json.Parse(r5[0])), "tuy", 0) != 2070) Fail("bulut: alımsız görüntü yüklenince yerel paket kaybolmamalı");
        var r4 = BulutKayit.SatinBirlestir(cb.Get("tuytop_ekonomi"), cb.Get(TuyDukkan.ANAHTAR), bg2(ca)); if (Json.Num(Json.Obj(Json.Parse(r4[0])), "tuy", 0) != 2000 || BulutKayit.Eksik(r4[1], bg2(ca)).Count != 0) Fail("bulut: öbür cihaz da iki paketi görmeli, ikinci kez saymamalı");
    }

    // 2026-12-31 günlük ödüller en çok üç gün bekler (Gunluk.BIRIK); her gün giren oyuncuda hiçbir şey değişmez.
    static void Birikir()
    {
        Func<int, DateTime> G = i => new DateTime(2026, 12, 28, 9, 0, 0).AddDays(i); Func<int, string> gs = i => OdulluReklam.Gun(G(i)), gt = i => Gunluk.Tarih(G(i));   // ay ve yıl sınırı içinde
        // hediye: yeni oyuncu 1; her gün alan hep 1; 1 gün ara 2; 2 ve 10 gün ara 3; hepsi tek seferde; kayıt taşır; eski kayıt okunur
        var d = new OdulluReklam.Durum(); if (d.HediyeSayi(gs(0)) != 1) Fail("birikim: yeni oyuncunun hediyesi 1");
        for (int i = 0; i < 6; i++) { if (d.HediyeSayi(gs(i)) != 1 || !OdulluReklam.HediyeAl(d, gs(i)) || d.HediyeSayi(gs(i)) != 0) Fail("birikim: her gün alan 1 alır " + i); if (d.Yaz().Split('|').Length != 10) Fail("birikim: kayıt eski biçimde kalmalı"); }
        if (d.HediyeSayi(gs(7)) != 2 || d.HediyeSayi(gs(8)) != 3 || d.HediyeSayi(gs(15)) != 3) Fail("birikim: hediye üç güne kadar bekler");
        d.Gunle(gs(8)); d = OdulluReklam.Durum.Oku(d.Yaz()); if (d.HediyeSayi(gs(8)) != 3) Fail("birikim: bekleyen hediye kayıttan gelmeli"); if (d.HediyeSayi(gs(9)) != 3) Fail("birikim: hediye tavanı 3");
        if (!OdulluReklam.HediyeAl(d, gs(8)) || d.HediyeSayi(gs(8)) != 0 || OdulluReklam.HediyeAl(d, gs(8)) || d.HediyeSayi(gs(9)) != 1) Fail("birikim: hediyeler tek dokunuşta ve bir kez");
        if (OdulluReklam.Durum.Oku(gs(0) + "|1|0|0|0|1|0|1|0|0").HediyeSayi(gs(3)) != 3 || OdulluReklam.Durum.Oku("bozuk|1|0|0").HediyeSayi(gs(3)) != 2) Fail("birikim: eski kayıt");
        // günün ilk galibiyeti: galibiyet başına biri; kayıpta yok
        var k = new BellekKayit(); var g = new Gear(k, 0); Func<int, bool, int> mac = (i, w) => { int t0 = g.eko.tuy; var o = g.Odul(w, false, 5, true, 0, 0, G(i)); return o.tuy - (w ? 40 : 15); };
        for (int i = 0; i < 4; i++) if (mac(i, true) != 50 || mac(i, true) != 0) Fail("birikim: her gün oynayan günde bir ilk galibiyet ödülü alır");
        if (k.Get("tuytop_ekonomi").Contains("galStok")) Fail("birikim: her gün oynayanın kaydı eski biçimde kalmalı");
        if (mac(14, false) != 0 || mac(14, true) != 50) Fail("birikim: ilk galibiyet"); g = new Gear(k, 0); if (g.eko.galStok != 2 || mac(14, true) != 50 || mac(15, true) != 50 || mac(15, true) != 50 || mac(15, true) != 0) Fail("birikim: bekleyen ödülü her galibiyet birer öder, kayıttan sürer");
        // Günün maçı: dönen oyuncu bugünkünü, sonra son iki günü oynar; eski kayıtta ve yeni oyuncuda geçmiş gün yok
        var p = new Ilerleme(); if (Gunluk.Siradaki(G(5), p).tarih != gt(5) || !p.GunlukKazan(gt(5)) || Gunluk.Siradaki(G(5), p).tarih != gt(5)) Fail("birikim: yeni oyuncuya geçmiş gün gösterilmez");
        foreach (int i in new[] { 15, 14, 13 }) { var m = Gunluk.Siradaki(G(15), p); if (m.tarih != gt(i) || m.tohum != Gunluk.Bugun(G(i)).tohum || p.GunlukAlindi(m.tarih) || !p.GunlukKazan(m.tarih) || p.GunlukKazan(m.tarih)) Fail("birikim: bekleyen maç sırası " + i + " " + m.tarih); p = Ilerleme.Oku(p.Yaz(), 0, false); }
        if (Gunluk.Siradaki(G(15), p).tarih != gt(15) || p.GunlukSay != 4 || !p.GunlukAlindi(gt(12))) Fail("birikim: üç maçtan sonra bugünkü maç, daha eskisi yok");
        if (p.Yaz().Contains("atla")) Fail("birikim: bekleyen kalmayınca kayıt sade");
        p.GunlukKazan(gt(30)); if (Gunluk.Siradaki(G(20), p).tarih != gt(20) || p.GunlukAlindi(gt(20)) || !p.GunlukAlindi(gt(19))) Fail("birikim: saat geri gelince bugünkü maç açık");
        // yarım kalan bekleyen maç üç gün içinde sürer
        var y = new YarimMac { mod = "gunluk", tarih = gt(1), g = -1, tohum = 1, target = 5, durum = "x", zaman = G(2).Ticks };
        if (YarimMac.Oku(y.Yaz(), G(2), gt(2)) == null || YarimMac.Oku(y.Yaz(), G(2), gt(4)) != null || YarimMac.Oku(y.Yaz(), G(2), gt(0)) != null) Fail("birikim: yarım kalan bekleyen maç");
    }
    // ---- 2026-10-26 karakter tasarımı (tip, saç biçimi, ayakkabı modeli) ----
    static Gear SvGear(int sv, int tuy) { var g = new Gear(new BellekKayit(), 0); g.eko.xp = 0; for (int L = 1; L < sv; L++) g.eko.xp += Gear.SvEsik(L); g.eko.tuy = tuy; return g; }
    static void Karakterler()
    {
        // (1) veri: yalnız görünüş, ilk öğe ücretsiz varsayılan, başta 1–2 tip ücretsiz, fiyatlar makul, garip saç pahalı
        var veri = Json.Obj(Json.Parse(System.IO.File.ReadAllText("tool/veri/karakter.json")));
        string[] guc = { "etki", "guc", "kontrol", "hiz", "tatli", "kosu", "enerji", "toparla", "yor", "uzanma", "jumpTatli", "slice", "akis" };
        foreach (var k in new[] { "tipler", "sac_model", "sapka", "yuz", "biyik" }) foreach (var x in (List<object>)veri[k]) { var d = Json.Obj(x); foreach (var alan in guc) if (d.ContainsKey(alan)) Fail("kozmetikte güç alanı: " + k + "/" + Json.Str(d, "id", "?") + "." + alan); }
        var T = Kozmetik.Liste(Kozmetik.TIP); var S = Kozmetik.Liste(Kozmetik.SAC);
        // 2026-11-15 hayvan tipleri: beden tipi sayısı (aks'sız) yine 4; hayvan = var olan bir bedenin FBX'i + aks ön eki + kürk rengi, yeni FBX yok.
        if (T.Count(o => o.aks == null) != 4 || T[0].id != "atlet" || T[0].varlik != null) Fail("4 beden tipi, ilki Atlet (oyuncak.fbx)");
        foreach (var o in T) if (o.aks != null && (o.renk == null || !o.aks.StartsWith("hv_") || o.sv < 2 || o.fiyat <= 0 || (o.varlik != null && !T.Any(b => b.aks == null && b.varlik == o.varlik)))) Fail("hayvan tipi: kürk rengi, hv_ ön eki, var olan beden, Tüy ve seviye: " + o.id);
        foreach (var o in T) if (o.aks != null) foreach (var hvEk in new[] { "_kafa", "_kulak", "_kuyruk" }) if (!System.IO.File.Exists("unity/BirdieSmash/Assets/Resources/karakter/aks/" + o.aks + hvEk + ".bytes")) Fail("hayvan parçası yok: " + o.aks + hvEk);
        int bedava = T.Count(t => t.fiyat == 0 && t.sv == 1); if (bedava < 1 || bedava > 2) Fail("başta 1–2 tip ücretsiz olmalı: " + bedava);
        if (Kozmetik.Bul(Kozmetik.TIP, "kadin") == null || Kozmetik.Bul(Kozmetik.TIP, "kadin").fiyat != 0 || Kozmetik.Bul(Kozmetik.TIP, "kadin").sv != 1) Fail("kimlik satılmaz: Atletik kadın baştan ücretsiz olmalı");
        if (S.Length < 10 || S[0].fiyat != 0 || S.Count(o => o.varlik == null && o.aks == null) != 1) Fail("en az 10 saç biçimi, ilki ücretsiz, bir tane kazıtılmış (parçasız)");
        foreach (var o in T.Concat(S)) { if (o.fiyat < 0 || o.fiyat > 2500 || (o.sv == 1 && o.fiyat > 0)) Fail("kozmetik fiyat/kapı: " + o.id + " " + o.fiyat + " Sv " + o.sv); if (o.paket != null) Fail("paket alanı şimdilik boş olmalı (IAP yok): " + o.id); }
        int garipMin = S.Where(o => o.garip).Select(o => o.fiyat).DefaultIfEmpty(0).Min(), sadeMax = S.Where(o => !o.garip).Select(o => o.fiyat).Max();
        if (S.Count(o => o.garip) < 2 || garipMin <= sadeMax) Fail("garip saçlar en pahalılar olmalı: " + garipMin + " ≤ " + sadeMax);
        if (S.Distinct().Count() != S.Select(o => o.id).Distinct().Count() || S.Where(o => o.varlik != null && o.aks == null).Select(o => o.varlik).Distinct().Count() != S.Count(o => o.varlik != null && o.aks == null)) Fail("saç kimlik/varlık tekrarı");
        // (1a') hazır ağlı saç (2026-11-14, yasin: "tüy harcatmaya değecek saç modelleri"): aks = Resources/karakter/aks/<aks>.bytes, baş (tur 0);
        // varlik altındaki FBX saçıdır (null kazıtılmış, tekrar serbest). Ayakkabı görünümü (ayak): ilki "yok" ücretsiz, ağlar tur 4.
        foreach (var o in S.Where(o => o.aks != null)) if (AksTur(o.aks) != 0) Fail("saç hazır ağı yok ya da baş ağı değil: " + o.id);
        // Game/SacAg: şapka altı kesimi ve beden farkı katalogda değil; düşerlerse şapkalı figür kel kalır (2026-12-22).
        if (AksTur("s_alt") != 0) Fail("şapka altı saçı yok: s_alt"); if (AksTur("s_beden") < 0) Fail("beden farkı yok: s_beden");
        {
            var AY = Kozmetik.Liste(Kozmetik.AYAK);
            if (AY.Length < 10 || AY[0].id != "yok" || AY[0].fiyat != 0 || AY[0].sv != 1) Fail("ayak: ilki 'yok' ücretsiz, en az 9 görünüm");
            foreach (var o in AY.Skip(1)) { if (AksTur(o.id) != 4) Fail("ayak ağı yok ya da tur 4 değil: " + o.id); if (o.fiyat <= 0 || o.fiyat > 2500 || o.sv < 2 || o.nadir == null || o.paket != null) Fail("ayak fiyat/kapı/nadirlik: " + o.id); }
            foreach (var o in Kozmetik.Liste(Kozmetik.YUZ)) if (o.varlik == "ozel" && AksTur(o.id) != 0) Fail("yüz ağı yok ya da baş ağı değil: " + o.id);
        }
        // (1a'') 2026-12-22 Court Pop: bıyık ayrı kategori. İlki "yok"; ağlar baş ağı; hiçbir kimlik hem yuz hem biyik listesinde değil; eski
        // "yuz:<bıyık>" sahipliği, kayıtlı seçimi, hedefi ve online kartı yeni yuvada geçerli. Saçın üstüne oturan şapka (sacli) için her saçta tepe var.
        {
            var BI = Kozmetik.Liste(Kozmetik.BIYIK); var YZ = Kozmetik.Liste(Kozmetik.YUZ);
            if (BI.Length != 10 || BI[0].id != "yok" || BI[0].fiyat != 0) Fail("bıyık: ilki 'yok' ücretsiz, 9 bıyık (3 eski + 6 Court Pop): " + BI.Length);
            foreach (var o in BI.Skip(1)) { if (YZ.Any(yz1 => yz1.id == o.id)) Fail("bıyık iki kategoride: " + o.id); if (o.varlik == "ozel" && AksTur(o.id) != 0) Fail("bıyık ağı: " + o.id); if (o.fiyat <= 0 || o.fiyat > 2500 || o.sv < 2 || o.paket != null) Fail("bıyık fiyat/kapı: " + o.id); }
            foreach (var id in new[] { "biyik", "krema_biyik", "tuy_biyik" })
            {
                var g = SvGear(20, 1000); g.eko.acik.Add("yuz:" + id); if (!Kozmetik.Sahip(g, Kozmetik.BIYIK, id) || Kozmetik.Al(g, Kozmetik.BIYIK, id, "yok") || g.eko.tuy != 1000) Fail("eski bıyık sahipliği geçerli kalmalı, ikinci kez satılmamalı: " + id);
                string yz1 = id, by1 = null; if (!Kozmetik.Tasi(ref yz1, ref by1) || yz1 != "yok" || by1 != id) Fail("kayıtlı bıyık yeni yuvaya geçmeli: " + id);
                yz1 = id; by1 = "cp_kont"; Kozmetik.Tasi(ref yz1, ref by1); if (yz1 != "yok" || by1 != "cp_kont") Fail("yeni bıyık seçimi eskiyle ezilmemeli");
                var hb = Hedef.Coz(SvGear(20, 0), "yuz:" + id, kt => "yok"); if (!hb.gecerli || hb.kat != Kozmetik.BIYIK) Fail("eski bıyık hedefi: " + id);
                var kart = OyuncuKarti.Oku("1|Ada|5|0|oyuncak||yuz=" + id); string kb; if (kart == null || !kart.gorunus.TryGetValue(Kozmetik.BIYIK, out kb) || kb != id || kart.gorunus.ContainsKey(Kozmetik.YUZ)) Fail("eski sürümlü rakibin bıyığı kartta: " + id);
            }
            { string yz1 = "gunes", by1 = "yok"; if (Kozmetik.Tasi(ref yz1, ref by1) || yz1 != "gunes") Fail("gözlük taşınmamalı"); }
            var cp = S.Where(o => o.id.StartsWith("cp_")).ToArray(); if (cp.Length != 6 || cp.Any(o => o.aks != o.id || o.bant || !o.garip)) Fail("Court Pop: 6 saç, bant gizli");
            if (S.Any(o => o.tepe == null || o.tepe[1] < -.2f || o.tepe[1] > 1.2f)) Fail("her saçta şapka tepesi olmalı: " + string.Join(",", S.Where(o => o.tepe == null).Select(o => o.id).ToArray()));
            { var sp = S.First(o => o.id == "sprint"); if (sp.tepeTip == null || !sp.tepeTip.ContainsKey("kadin") || !sp.tepeTip.ContainsKey("uzun")) Fail("Sprint saçının tepesi kadın ve uzun tipte ayrı"); }
            if (Kozmetik.Liste(Kozmetik.SAPKA).Count(o => o.sacli) != 3) Fail("saçın üstüne oturan 3 şapka");
        }
        // (1b) şapka ve yüz aksesuarı (2026-10-30): ilki "yok" ücretsiz varsayılan, en az 7 şapka ve 5 yüz, fiyat kuralı aynı
        var SA = Kozmetik.Liste(Kozmetik.SAPKA); var YU = Kozmetik.Liste(Kozmetik.YUZ);
        if (SA.Length < 8 || YU.Length < 6 || SA[0].id != "yok" || YU[0].id != "yok" || SA[0].fiyat != 0 || YU[0].fiyat != 0) Fail("şapka/yüz: ilki 'yok' ücretsiz, en az 7 şapka ve 5 yüz");
        // (1c) sırt (2026-11-01): ilki "yok" ücretsiz; hazır ağlar (varlik kaykit) Resources/karakter/aks/<id>.bytes olarak var; nadirlik dört sınıftan biri
        var SI = Kozmetik.Liste(Kozmetik.SIRT);
        if (SI.Length < 4 || SI[0].id != "yok" || SI[0].fiyat != 0) Fail("sırt: ilki 'yok' ücretsiz, en az 3 pelerin");
        foreach (var o in SA.Concat(YU).Concat(SI)) if (o.fiyat < 0 || o.fiyat > 2500 || (o.sv == 1 && o.fiyat > 0) || o.paket != null) Fail("aksesuar fiyat/kapı: " + o.id);
        foreach (var o in SA.Concat(SI).Concat(Kozmetik.Liste(Kozmetik.AYAK)))
        {
            if (o.nadir != null && !new[] { "siradan", "nadir", "destansi", "mistik" }.Contains(o.nadir)) Fail("nadirlik bilinmiyor: " + o.id);
            if ((o.varlik == "kaykit" || o.varlik == "ozel") && !System.IO.File.Exists("unity/BirdieSmash/Assets/Resources/karakter/aks/" + o.id + ".bytes")) Fail("hazır ağ yok: " + o.id);
            if (o.id != "yok" && o.nadir == null) Fail("nadirlik eksik: " + o.id);
        }
        // (1d) Tüy dengesi (2026-11-01, yasin: "hemen her şeyi alabilememesi lazım"; tool/ekonomi_denge.py): nadirlik bantları
        // birbirine karışmaz (her sınıfın en ucuzu bir alt sınıfın en pahalısından pahalı) ve kozmetik kataloğu, Sv 30'a gelen
        // ücretsiz oyuncunun güçten artan Tüy'ünün (2026-12-14: ~29.000, katalog ~124.000) en az iki katıdır: oyuncu seçer, her şeyi toplayamaz.
        {
            string[] sinif = { "siradan", "nadir", "destansi", "mistik" };
            for (int i = 1; i < sinif.Length; i++)
            {
                var alt = SA.Concat(SI).Concat(Kozmetik.Liste(Kozmetik.AYAK)).Where(o => o.nadir == sinif[i - 1]).Select(o => o.fiyat); var ust = SA.Concat(SI).Concat(Kozmetik.Liste(Kozmetik.AYAK)).Where(o => o.nadir == sinif[i]).Select(o => o.fiyat);
                if (alt.Any() && ust.Any() && ust.Min() < alt.Max()) Fail("nadirlik bandı karışık: " + sinif[i] + " en ucuz " + ust.Min() + " < " + sinif[i - 1] + " en pahalı " + alt.Max());
            }
            int katalog = Kozmetik.KAT.Sum(kat => Kozmetik.Liste(kat).Sum(o => o.fiyat));
            if (katalog < 40000) Fail("kozmetik kataloğu çok ucuz, ücretsiz oyuncu her şeyi toplar: " + katalog);
        }
        { var gs = SvGear(20, 5000); if (!Kozmetik.Al(gs, Kozmetik.SIRT, "ruh_pelerin", "yok") || gs.eko.tuy != 5000 - Kozmetik.Bul(Kozmetik.SIRT, "ruh_pelerin").fiyat) Fail("Sv 20'de ruh omuzluğu alınmalı"); }
        { var gs = SvGear(5, 5000); if (Kozmetik.Al(gs, Kozmetik.SIRT, "yildiz_pelerin", "yok")) Fail("seviye kapısı Tüy ile aşılmamalı (sırt)"); }
        // aynı hareket iki listede (Sevinç + Maç sonu "zipla"): birini almak ikisini açar, ikinci kez Tüy düşmez
        { var gz = SvGear(12, 5000); if (!Kozmetik.Al(gz, Kozmetik.SEVINC, "zipla", "yumruk") || !Kozmetik.Sahip(gz, Kozmetik.MAC_SONU, "zipla") || Kozmetik.Al(gz, Kozmetik.MAC_SONU, "zipla", "zafer") || gz.eko.tuy != 5000 - Kozmetik.Bul(Kozmetik.SEVINC, "zipla").fiyat) Fail("Zıpla ve dön iki kez satılmamalı"); }
        // (1d) bulut kaydı (2026-11-01): yeni kurulum buluttan yüklenir; büyük XP kazanır; aynı XP'de bulutta fazla Tüy harcamayı geri vermez
        {
            var yerel = new Dictionary<string, string> { { "tuytop_ekonomi", "{\"tuy\":120,\"xp\":900}" }, { "tuytop_ilerleme", "{\"a\":1}" } };
            var yInt = new Dictionary<string, int> { { "tuytop_usta_kart", 1 }, { "tuytop_wins", 7 } };
            string g = BulutKayit.Goruntu(k => yerel.ContainsKey(k) ? yerel[k] : null, k => yInt.ContainsKey(k) ? yInt[k] : (int?)null);
            if (g == null || BulutKayit.Karsilastir(null, g) != BulutKayit.Karar.Yukle) Fail("bulut: yeni kurulum buluttan yüklenmeli");
            if (BulutKayit.Karsilastir("{\"tuy\":5,\"xp\":100}", g) != BulutKayit.Karar.Yukle) Fail("bulut: büyük XP kazanmalı");
            if (BulutKayit.Karsilastir("{\"tuy\":10,\"xp\":900}", g) != BulutKayit.Karar.Yaz) Fail("bulut: aynı XP'de yerel kazanmalı (harcanan Tüy geri gelmez)");
            if (BulutKayit.Karsilastir(null, null) != BulutKayit.Karar.Bos) Fail("bulut: ikisi de boşsa dokunma");
            var acilan = new Dictionary<string, string>(); var acInt = new Dictionary<string, int>();
            BulutKayit.Ac(g, (k, v) => acilan[k] = v, (k, v) => acInt[k] = v);
            if (acilan.Count != 2 || acilan["tuytop_ekonomi"] != yerel["tuytop_ekonomi"] || acInt["tuytop_wins"] != 7 || acInt["tuytop_usta_kart"] != 1) Fail("bulut: görüntü birebir açılmalı");
            if (BulutKayit.Goruntu(k => k == "tuytop_ses" ? "1" : null, k => null) != null) Fail("bulut: cihaz tercihi buluta gitmemeli");
            // Tüy dükkânı: teslim bir kez; başka cihazda alınan Tüy birleşmede eklenir, yerel ilerleme korunur
            var dk = new BellekKayit(); var gd = SvGear(3, 100);
            string p0 = TuyDukkan.PAKETLER[1].id;
            if (TuyDukkan.Teslim(gd, dk, p0, "T1") != 3500 || gd.eko.tuy != 3600) Fail("dükkân: teslim Tüy vermeli");
            if (TuyDukkan.Teslim(gd, dk, p0, "T1") != 0 || gd.eko.tuy != 3600) Fail("dükkân: aynı işlem ikinci kez Tüy vermemeli");
            if (TuyDukkan.Teslim(gd, dk, "yok.boyle", "T2") != 0) Fail("dükkân: bilinmeyen ürün");
            if (gd.eko.satin != 3500 || gd.eko.GucTuy != 100) Fail("satın alınan Tüy: teslim görünüm Tüy'ü sayılmalı");
            SatinGucAlmaz();
            string bul = BulutKayit.Goruntu(k => k == TuyDukkan.ANAHTAR ? dk.Get(k) : k == "tuytop_ekonomi" ? "{\"tuy\":3600,\"xp\":50}" : null, k => null);
            if (BulutKayit.Karsilastir("{\"tuy\":10,\"xp\":80}", bul, null) != BulutKayit.Karar.Birlestir) Fail("bulut: başka cihazdaki satın alma birleşmeli");
            var r = BulutKayit.SatinBirlestir("{\"tuy\":10,\"xp\":80}", null, bul);
            var re = Json.Obj(Json.Parse(r[0])); if ((int)Json.Num(re, "tuy", 0) != 3510 || (int)Json.Num(re, "xp", 0) != 80 || TuyDukkan.Toplam(r[1]) != 3500) Fail("bulut: birleşme Tüy'ü eklemeli, XP'yi korumalı");
            // 2026-11-08 Reklamsız: Tüy vermez, defterde işaret; bulut birleşmesi işareti taşır, eski biçim (alansız) bozulmaz.
            int tuyOnce = gd.eko.tuy;
            if (TuyDukkan.Teslim(gd, dk, TuyDukkan.REKLAMSIZ, "R1") != 0 || gd.eko.tuy != tuyOnce || !TuyDukkan.Reklamsiz(dk.Get(TuyDukkan.ANAHTAR))) Fail("dükkân: Reklamsız Tüy vermemeli, işaretlemeli");
            if (TuyDukkan.Toplam(dk.Get(TuyDukkan.ANAHTAR)) != 3500) Fail("dükkân: Reklamsız Tüy toplamını değiştirmemeli");
            if (TuyDukkan.Reklamsiz(null) || TuyDukkan.Reklamsiz("{\"toplam\":5,\"islem\":[]}")) Fail("dükkân: eski defter Reklamsız sayılmamalı");
            string bulR = BulutKayit.Goruntu(k => k == TuyDukkan.ANAHTAR ? dk.Get(k) : k == "tuytop_ekonomi" ? "{\"tuy\":3600,\"xp\":50}" : null, k => null);
            if (BulutKayit.Karsilastir("{\"tuy\":10,\"xp\":80}", bulR, "{\"toplam\":3500,\"islem\":[\"T1\"]}") != BulutKayit.Karar.Birlestir) Fail("bulut: başka cihazdaki Reklamsız birleştirme istemeli");
            if (!TuyDukkan.Reklamsiz(BulutKayit.SatinBirlestir("{\"tuy\":10,\"xp\":80}", "{\"toplam\":3500,\"islem\":[\"T1\"]}", bulR)[1])) Fail("bulut: birleşme Reklamsız'ı taşımalı");
            if (BulutKayit.Karsilastir(r[0], bul, r[1]) != BulutKayit.Karar.Yaz) Fail("bulut: birleşmeden sonra tekrar eklememeli");
            // 2026-11-10 oturum içi yazma kapısı: önde olan bulutu (büyük XP ya da başka cihazın satın alması) Yaz ezmez;
            // yeni kurulum Sv 1 görüntüsü büyük ilerlemenin üstüne yazılmaz. Yukle sonrası bu cihazın satın alması kaybolmaz.
            string buyuk = BulutKayit.Goruntu(k => k == "tuytop_ekonomi" ? "{\"tuy\":900,\"xp\":5000}" : null, k => null);
            if (BulutKayit.Yazilabilir("{\"tuy\":0,\"xp\":40}", buyuk, null)) Fail("bulut: yeni kurulumun küçük ilerlemesi büyük bulutu ezmemeli");
            if (BulutKayit.Yazilabilir("{\"tuy\":10,\"xp\":80}", bul, null)) Fail("bulut: başka cihazın satın alması varken yazılmamalı");
            if (!BulutKayit.Yazilabilir("{\"tuy\":0,\"xp\":6000}", buyuk, null) || !BulutKayit.Yazilabilir("{\"tuy\":0,\"xp\":40}", null, null)) Fail("bulut: yerel öndeyse ya da bulut boşsa yazılmalı");
            var ysb = BulutKayit.YukleSonrasiBirlestir("{\"tuy\":900,\"xp\":5000}", null, dk.Get(TuyDukkan.ANAHTAR));
            if (ysb == null || (int)Json.Num(Json.Obj(Json.Parse(ysb[0])), "tuy", 0) != 4400 || (int)Json.Num(Json.Obj(Json.Parse(ysb[0])), "xp", 0) != 5000 || !TuyDukkan.Reklamsiz(ysb[1])) Fail("bulut: yükleme bu cihazın Tüy ve Reklamsız alımını korumalı");
            if (BulutKayit.YukleSonrasiBirlestir("{\"tuy\":900,\"xp\":5000}", dk.Get(TuyDukkan.ANAHTAR), dk.Get(TuyDukkan.ANAHTAR)) != null || BulutKayit.YukleSonrasiBirlestir("{\"tuy\":900}", null, null) != null) Fail("bulut: eksik alım yoksa yükleme sonrası dokunulmamalı");
        }
        // (1f) seviye anı grupları (2026-11-07, Karakter.AcilanAralikGruplu): AcilanAralik ile aynı öğeler aynı sırada; raket parçası
        // Atölye'de yuvasıyla, ayakkabı Dolap'ta; bilinmeyen grup yok.
        {
            int gf = 0;
            for (int a = 1; a < 30; a++) for (int b = a + 1; b <= 30; b++)
            {
                var d = Karakter.AcilanAralik(a, b); var g = Karakter.AcilanAralikGruplu(a, b);
                if (d.Count != g.Count) { gf++; continue; }
                for (int i = 0; i < d.Count; i++) if (d[i] != g[i][1] || (g[i][0] != "Dolap" && g[i][0] != "Atolye" && g[i][0] != "Diger") || (g[i][2] != null && g[i][0] != "Atolye")) gf++;
            }
            if (gf > 0) Fail("seviye anı grupları AcilanAralik ile tutmuyor: " + gf);
        }
        // (1g) tur mührü (2026-11-07, yasin "Ekle"): 8 yıldız yok, 9 bronz, 17 bronz, 18 altın; kayıt alanı yok (TurYildiz'dan)
        {
            var mp = new Ilerleme(); var y8 = new[] { 7, 1, 0, 0, 0, 0 }; var y9 = new[] { 7, 7, 3, 1, 0, 0 }; var y17 = new[] { 7, 7, 7, 7, 7, 3 };
            for (int b = 0; b < 6; b++) mp.tur[0][b] = y8[b]; if (mp.TurYildiz(0) != 4 || mp.Muhur(0) != 0) Fail("mühür: 4 yıldızda mühür olmamalı");
            for (int b = 0; b < 6; b++) mp.tur[0][b] = y9[b]; if (mp.TurYildiz(0) != 9 || mp.Muhur(0) != 1) Fail("mühür: 9 yıldız bronz olmalı " + mp.TurYildiz(0));
            for (int b = 0; b < 6; b++) mp.tur[0][b] = y17[b]; if (mp.Muhur(0) != 1) Fail("mühür: 17 yıldız bronz kalmalı");
            mp.tur[0][5] = 7; if (mp.Muhur(0) != 2) Fail("mühür: 18 yıldız altın olmalı");
            foreach (var kt in KariyerVeri.Turlar) if (kt.Var && string.IsNullOrEmpty(kt.tema)) Fail("tur teması boş: " + kt.id);
        }
        // (1h) hedef "≈ N maç" (GD6): 3 maçtan az veri ya da 0 ortalama gizli (-1); son 5 tutulur; yukarı yuvarlanır
        {
            string k = ""; k = Hedef.SonEkle(k, 50); k = Hedef.SonEkle(k, 70);
            if (Hedef.MacTahmini(200, k) != -1) Fail("≈maç: 2 maçla tahmin olmamalı");
            k = Hedef.SonEkle(k, 60); if (Hedef.MacTahmini(200, k) != 4) Fail("≈maç: ort 60, 200 kalan → 4 olmalı " + Hedef.MacTahmini(200, k));
            if (Hedef.MacTahmini(0, k) != -1) Fail("≈maç: kalan 0 gizli olmalı");
            for (int i = 0; i < 6; i++) k = Hedef.SonEkle(k, 100); if (k.Split(',').Length != 5 || Hedef.MacTahmini(250, k) != 3) Fail("≈maç: son 5 / ort 100 → 3 " + k);
            if (Hedef.MacTahmini(100, "0,0,0") != -1) Fail("≈maç: ortalama 0 gizli olmalı");
        }
        // (1i) raket teknik sayfası (2026-11-07): her raketin U sınıfı, gramı U bandında, denge noktası adıyla uyumlu, gerginlik aralığı
        // piyasa sınırında (18–32), kordajın tel kalınlığı 0,60–0,72 mm; kimlik satırı biçimi.
        {
            var bant = new Dictionary<string, int[]> { { "5U", new[] { 75, 79 } }, { "4U", new[] { 80, 84 } }, { "3U", new[] { 85, 89 } } };
            foreach (var r in Gear.GEAR["raket"].Values)
            {
                if (r.u == null || !r.gram.HasValue || !r.dengeMm.HasValue || r.saft == null || !r.telMin.HasValue || !r.telMax.HasValue) { Fail("raket teknik sayfası eksik: " + r.id); continue; }
                if (!bant.ContainsKey(r.u) || r.gram < bant[r.u][0] || r.gram > bant[r.u][1]) Fail("raket gramı U bandı dışında: " + r.id + " " + r.u + " " + r.gram);
                if (r.dengeMm < 255 || r.dengeMm > 310 || r.telMin < 18 || r.telMax > 32 || r.telMin >= r.telMax) Fail("raket ölçüsü gerçek aralık dışında: " + r.id);
                if (Gear.Kimlik(r) != r.u + " · G5 · " + r.dengeMm + " mm · " + r.saft + " · " + r.telMin + "–" + r.telMax + " lbs") Fail("kimlik satırı biçimi: " + Gear.Kimlik(r));
            }
            if (Gear.DengeAd(Gear.GEAR["raket"]["hafif"].dengeMm.Value) != "kafa hafif" || Gear.DengeAd(Gear.GEAR["raket"]["agir"].dengeMm.Value) != "kafa ağır" || Gear.DengeAd(Gear.GEAR["raket"]["denge"].dengeMm.Value) != "dengeli")
                Fail("denge noktası model adıyla çelişiyor");
            foreach (var kd in Gear.GEAR["kordaj"].Values) if (!kd.kalinlik.HasValue || kd.kalinlik < .60f || kd.kalinlik > .72f) Fail("kordaj kalınlığı: " + kd.id);
            // sap ölçüsü (dev thread kararı): G5 nötr, G4/G6 ±%3 kontrol/drive simetrik; kayıtta yoksa G5, bozuk değer G5
            if (Gear.SapKontrol("G5") != 1f || Gear.SapHiz("G5") != 1f || Math.Abs(Gear.SapKontrol("G4") * Gear.SapKontrol("G6") - .9991f) > 1e-4f || Math.Abs(Gear.SapHiz("G4") - Gear.SapKontrol("G6")) > 1e-6f) Fail("sap ölçüsü nötr/simetrik değil");
            if (new Gear(new BellekKayit(), 0).sap != "G5") Fail("sap varsayılanı G5 olmalı");
            { var bk = new BellekKayit(); bk.Set("tuytop_gear", "{\"raket\":\"denge\",\"tel\":26}"); if (new Gear(bk, 0).sap != "G5") Fail("eski kayıtta sap G5 olmalı");
              var g6 = new Gear(bk, 0); g6.sap = "G6"; g6.GearYaz(); if (new Gear(bk, 0).sap != "G6") Fail("sap kaydı okunmalı");
              bk.Set("tuytop_gear", "{\"sap\":\"G9\"}"); if (new Gear(bk, 0).sap != "G5") Fail("bozuk sap G5'e düşmeli"); }
            if (Gear.Kimlik(Gear.GEAR["raket"]["denge"], "G6").IndexOf(" · G6 · ", StringComparison.Ordinal) < 0) Fail("kimlik satırı sap ölçüsünü yazmalı");
            int tmin, tmax; Gear.TelAralik("yok-boyle-raket", out tmin, out tmax); if (tmin != 20 || tmax != 28) Fail("gerginlik aralığı varsayılanı 20–28 olmalı");
        }
        // (1e) maç sonu ödüllü reklam (2026-11-07, Core/OdulluReklam): +%50 yalnız Tüy, günde 5 (3 Ara; önce 1), ilk 3 galibiyette yok, başka ikincil
        // varken yok, 3 ardışık ret → 3 maç sus; XP ve seviye değişmez.
        {
            var od = new OdulluReklam.Durum(); string gn = OdulluReklam.Gun(new DateTime(2026, 11, 7, 20, 0, 0));
            if (OdulluReklam.Uygun(od, gn, 2, 80, false, false, true)) Fail("ödüllü reklam: ilk 3 galibiyette çıkmamalı");
            if (!OdulluReklam.Uygun(od, gn, 3, 80, false, false, true)) Fail("ödüllü reklam: 3. galibiyetten sonra çıkmalı");
            if (OdulluReklam.Uygun(od, gn, 9, 80, true, false, true) || OdulluReklam.Uygun(od, gn, 9, 0, false, false, true) || OdulluReklam.Uygun(od, gn, 9, 80, false, true, true) || OdulluReklam.Uygun(od, gn, 9, 80, false, false, false))
                Fail("ödüllü reklam: başka ikincil, sıfır Tüy, bu maç kullanılmış ya da reklam yokken çıkmamalı");
            var ga = SvGear(5, 100); var o1 = ga.Odul(true, false, 11, true, 1, 3, new DateTime(2026, 11, 7)); int t0 = o1.tuy, xp0 = ga.eko.xp, sv0 = ga.Seviye(), tc0 = ga.eko.tuy;
            int rek = ga.ReklamOdulu(o1);
            if (rek != OdulluReklam.NormalEk(t0) || o1.tuy != t0 + rek || ga.eko.tuy != tc0 + rek || ga.eko.xp != xp0 || ga.Seviye() != sv0) Fail("ödüllü reklam: +%50 yalnız Tüy olmalı, XP ve seviye sabit (" + t0 + " → +" + rek + ")");
            if (OdulluReklam.Ek(81) != 41 || OdulluReklam.Ek(0) != 0) Fail("ödüllü reklam: +%50 yuvarlama");
            // 2026-12-24: 40 altı maçta teklif artık sabit teselli (+20); ödülsüz maçta yok
            if (!OdulluReklam.Uygun(new OdulluReklam.Durum(), gn, 9, 15, false, false, true) || OdulluReklam.Uygun(new OdulluReklam.Durum(), gn, 9, 0, false, false, true)) Fail("ödüllü reklam: küçük ödülde teselli çıkmalı, ödülsüz maçta çıkmamalı");
            if (OdulluReklam.NormalEk(15) != OdulluReklam.TESELLI_TUY || OdulluReklam.NormalEk(OdulluReklam.ODUL_ESIK) != OdulluReklam.Ek(OdulluReklam.ODUL_ESIK) || OdulluReklam.NormalEk(0) != 0) Fail("ödüllü reklam: 40 altı sabit teselli, 40 ve üstü +%50");
            {
                var g4 = OdulluReklam.Gun(new DateTime(2026, 12, 24, 10, 0, 0)); var dd = new OdulluReklam.Durum();
                for (int i = 0; i < OdulluReklam.DUKKAN_GUNLUK; i++) { if (!OdulluReklam.Uygun(OdulluReklam.Yer.Dukkan, dd, g4, 9, 0, false, false, true)) Fail("dükkân reklamı: günlük hak " + i); OdulluReklam.Izlendi(dd, g4, OdulluReklam.Yer.Dukkan); }
                if (OdulluReklam.Uygun(OdulluReklam.Yer.Dukkan, dd, g4, 9, 0, false, false, true)) Fail("dükkân reklamı: günde en çok " + OdulluReklam.DUKKAN_GUNLUK);
                if (!OdulluReklam.Uygun(OdulluReklam.Yer.Eksik, dd, g4, 9, 0, false, false, true) || OdulluReklam.Uygun(OdulluReklam.Yer.Eksik, dd, g4, 2, 0, false, false, true)) Fail("eksiği tamamla: dükkân sayacından ayrı, ilk 3 galibiyette yok");
                for (int i = 0; i < OdulluReklam.EKSIK_GUNLUK; i++) OdulluReklam.Izlendi(dd, g4, OdulluReklam.Yer.Eksik);
                if (OdulluReklam.Uygun(OdulluReklam.Yer.Eksik, dd, g4, 9, 0, false, false, true)) Fail("eksiği tamamla: günde en çok " + OdulluReklam.EKSIK_GUNLUK);
                if (!OdulluReklam.EksikYakin(1) || !OdulluReklam.EksikYakin(OdulluReklam.EKSIK_ESIK) || OdulluReklam.EksikYakin(OdulluReklam.EKSIK_ESIK + 1) || OdulluReklam.EksikYakin(0)) Fail("eksiği tamamla: eşik");
                var ds = new OdulluReklam.Durum { sus = 3 };
                if (!OdulluReklam.Uygun(OdulluReklam.Yer.Dukkan, ds, g4, 9, 0, false, false, true) || !OdulluReklam.Uygun(OdulluReklam.Yer.Seviye, ds, g4, 9, 0, false, false, true) || !OdulluReklam.Uygun(OdulluReklam.Yer.Set, ds, g4, 9, 0, false, false, true)) Fail("oyuncunun açtığı yerler ret susmasına takılmamalı");
                var dk = OdulluReklam.Durum.Oku(dd.Yaz()); if (dk.Yaz() != dd.Yaz() || dk.Dukkan(g4) != OdulluReklam.DUKKAN_GUNLUK || dk.Eksik(g4) != OdulluReklam.EKSIK_GUNLUK) Fail("reklam kaydı dükkân/eksik gidiş-dönüş");
                var dt = new OdulluReklam.Durum(); for (int i = 0; i < OdulluReklam.TOPLAM_GUNLUK; i++) OdulluReklam.Izlendi(dt, g4, OdulluReklam.Yer.Seviye);
                if (OdulluReklam.Uygun(OdulluReklam.Yer.Dukkan, dt, g4, 9, 0, false, false, true) || OdulluReklam.Uygun(OdulluReklam.Yer.Set, dt, g4, 9, 0, false, false, true)) Fail("yeni yerler ortak tavana girmeli");
            }
            {
                // 2026-12-24 seviye ve set katlama kaydı (Core/ReklamKatla): taban öncesi bekleyen yok, en eskisi önce, katlanan bir daha yok
                string k = ReklamKatla.SeviyeBaslat("", 4);
                if (ReklamKatla.SeviyeBekleyen(k, 4) != 0 || ReklamKatla.SeviyeBekleyen(k, 6) != 5 || ReklamKatla.SeviyeSayi(k, 6) != 2) Fail("seviye katlama: bekleyen " + ReklamKatla.SeviyeBekleyen(k, 6));
                k = ReklamKatla.SeviyeKatlandi(k, 5); if (ReklamKatla.SeviyeBekleyen(k, 6) != 6 || ReklamKatla.SeviyeKatlandi(k, 5) != k) Fail("seviye katlama: katlanan tekrar bekleyen olmamalı");
                k = ReklamKatla.SeviyeKatlandi(k, 6); if (ReklamKatla.SeviyeBekleyen(k, 6) != 0 || ReklamKatla.SeviyeBaslat(k, 9) != k) Fail("seviye katlama: hepsi katlandı / taban değişmemeli");
                if (ReklamKatla.SeviyeBekleyen(ReklamKatla.SeviyeBaslat("", 29), 40) != 30 || ReklamKatla.SeviyeBekleyen("", 10) != 0) Fail("seviye katlama: Sv 30 üstü yok, kayıtsız bekleyen yok");
                string sk = ReklamKatla.SetKatlandi("", "kort"); sk = ReklamKatla.SetKatlandi(sk, "yilbasi");
                if (!ReklamKatla.SetKatlandiMi(sk, "kort") || !ReklamKatla.SetKatlandiMi(sk, "yilbasi") || ReklamKatla.SetKatlandiMi(sk, "kor") || ReklamKatla.SetKatlandi(sk, "kort") != sk) Fail("set katlama kaydı");
            }
            OdulluReklam.Izlendi(od, gn); OdulluReklam.KartKapandi(od, true, true);
            if (OdulluReklam.GUNLUK > 1 && !OdulluReklam.Uygun(od, gn, 9, 80, false, false, true)) Fail("ödüllü reklam: ilk izlemeden sonra aynı gün yine çıkmalı (günde " + OdulluReklam.GUNLUK + ")");
            for (int i = 1; i < OdulluReklam.GUNLUK; i++) { OdulluReklam.Izlendi(od, gn); OdulluReklam.KartKapandi(od, true, true); }
            if (OdulluReklam.Uygun(od, gn, 9, 80, false, false, true)) Fail("ödüllü reklam: günde en çok " + OdulluReklam.GUNLUK);
            string yarin = OdulluReklam.Gun(new DateTime(2026, 11, 8, 9, 0, 0));
            if (!OdulluReklam.Uygun(od, yarin, 9, 80, false, false, true)) Fail("ödüllü reklam: yeni günde yeniden çıkmalı");
            for (int i = 0; i < 3; i++) OdulluReklam.KartKapandi(od, true, false);
            for (int i = 0; i < 3; i++) { if (OdulluReklam.Uygun(od, yarin, 9, 80, false, false, true)) Fail("ödüllü reklam: 3 retten sonra 3 maç susmalı (" + i + ")"); OdulluReklam.KartKapandi(od, false, false); }
            if (!OdulluReklam.Uygun(od, yarin, 9, 80, false, false, true)) Fail("ödüllü reklam: 3 maç sustuktan sonra dönmeli");
            if (OdulluReklam.Durum.Oku(od.Yaz()).Yaz() != od.Yaz() || OdulluReklam.Durum.Oku("bozuk").bugun != 0) Fail("ödüllü reklam: kayıt gidiş-dönüş");
            // 2026-12-14 isteğe bağlı reklam paketi (1+2+3+5): online günde 3, final +%100 ve sus'a takılmaz, hediye, deneme, ortak tavan 10
            {
                var Y = OdulluReklam.Yer.Online; var dn = new OdulluReklam.Durum(); string g1 = OdulluReklam.Gun(new DateTime(2026, 12, 14, 10, 0, 0));
                if (OdulluReklam.Uygun(Y, dn, g1, 2, 0, false, false, true)) Fail("online reklam: ilk 3 galibiyette çıkmamalı");
                if (!OdulluReklam.Uygun(Y, dn, g1, 9, 0, false, false, true) || OdulluReklam.Uygun(Y, dn, g1, 9, 0, false, false, false) || OdulluReklam.Uygun(Y, dn, g1, 9, 0, false, true, true)) Fail("online reklam: yalnız hazır ve bu maç denenmemişken");
                for (int i = 0; i < OdulluReklam.ONLINE_GUNLUK; i++) OdulluReklam.Izlendi(dn, g1, Y);
                if (OdulluReklam.Uygun(Y, dn, g1, 9, 0, false, false, true)) Fail("online reklam: günde en çok " + OdulluReklam.ONLINE_GUNLUK);
                if (!OdulluReklam.Uygun(dn, g1, 9, 80, false, false, true) || dn.Bugun(g1) != 0) Fail("online izleme normal maçın günlük sayacını yememeli");
                var ds = new OdulluReklam.Durum { sus = 2 };
                if (OdulluReklam.Uygun(Y, ds, g1, 9, 0, false, false, true)) Fail("online reklam: 3 ret susması ortak olmalı");
                if (!OdulluReklam.Uygun(OdulluReklam.Yer.Final, ds, g1, 9, 50, true, false, true)) Fail("final reklamı sus'a ve başka ikincile takılmamalı");
                if (OdulluReklam.Uygun(OdulluReklam.Yer.Final, ds, g1, 9, 50, false, true, true) || OdulluReklam.Uygun(OdulluReklam.Yer.Final, ds, g1, 9, 0, false, false, true)) Fail("final reklamı maçta bir kez, ödül varken");
                if (OdulluReklam.FinalEk(120) != 120 || OdulluReklam.FinalEk(0) != 0) Fail("final reklamı +%100 olmalı");
                var gf = SvGear(5, 100); var of = new OdulSonuc { tuy = 60 }; int ef = gf.ReklamOduluFinal(of);
                if (ef != 60 || of.tuy != 120 || gf.eko.tuy != 160) Fail("final reklam ödülü yalnız Tüy +%100 olmalı");
                // günlük hediye: bedava bir kez (yeni oyuncuya da), reklamlısı ilk 3 galibiyetten sonra bir kez; yeni gün baştan
                var dh = new OdulluReklam.Durum();
                if (OdulluReklam.HediyeAsama(dh, g1) != 0 || OdulluReklam.Uygun(OdulluReklam.Yer.Hediye, dh, g1, 9, 0, false, false, true)) Fail("hediye: önce bedava");
                if (!OdulluReklam.HediyeAl(dh, g1) || OdulluReklam.HediyeAl(dh, g1)) Fail("hediye: bedava günde bir kez");
                if (!OdulluReklam.Uygun(OdulluReklam.Yer.Hediye, dh, g1, 9, 0, false, false, true) || OdulluReklam.Uygun(OdulluReklam.Yer.Hediye, dh, g1, 1, 0, false, false, true)) Fail("hediye: reklamlı ikinci hediye ilk 3 galibiyetten sonra");
                OdulluReklam.Izlendi(dh, g1, OdulluReklam.Yer.Hediye);
                if (OdulluReklam.HediyeAsama(dh, g1) != 2 || OdulluReklam.Uygun(OdulluReklam.Yer.Hediye, dh, g1, 9, 0, false, false, true)) Fail("hediye: reklamlı da günde bir kez");
                string g2 = OdulluReklam.Gun(new DateTime(2026, 12, 15, 8, 0, 0));
                if (OdulluReklam.HediyeAsama(dh, g2) != 0) Fail("hediye: yeni gün baştan");
                Birikir();
                // kostüm denemesi günde 2
                var dd = new OdulluReklam.Durum(); var D = OdulluReklam.Yer.Deneme;
                for (int i = 0; i < OdulluReklam.DENEME_GUNLUK; i++) { if (!OdulluReklam.Uygun(D, dd, g1, 9, 0, false, false, true)) Fail("deneme: hakkı olmalı " + i); OdulluReklam.Izlendi(dd, g1, D); }
                if (OdulluReklam.Uygun(D, dd, g1, 9, 0, false, false, true)) Fail("deneme: günde en çok " + OdulluReklam.DENEME_GUNLUK);
                // ortak tavan: hangi yerden olursa olsun günde TOPLAM_GUNLUK izleme
                var dt = new OdulluReklam.Durum();
                for (int i = 0; i < OdulluReklam.TOPLAM_GUNLUK; i++) OdulluReklam.Izlendi(dt, g1, OdulluReklam.Yer.Sezon);
                if (OdulluReklam.Uygun(dt, g1, 9, 80, false, false, true) || OdulluReklam.Uygun(OdulluReklam.Yer.Final, dt, g1, 9, 80, false, false, true) || OdulluReklam.Uygun(OdulluReklam.Yer.Sezon, dt, g1, 9, 0, false, false, true)) Fail("ortak günlük tavan " + OdulluReklam.TOPLAM_GUNLUK);
                if (!OdulluReklam.Uygun(dt, g2, 9, 80, false, false, true)) Fail("ortak tavan yeni günde sıfırlanmalı");
                // kayıt: yeni alanlar gidiş-dönüş, eski 4 alanlı kayıt okunur (toplam = o günün normal izlemeleri)
                var dk = OdulluReklam.Durum.Oku(dh.Yaz()); if (dk.Yaz() != dh.Yaz() || dk.hediye != 2) Fail("reklam kaydı yeni alanlarla gidiş-dönüş");
                var de = OdulluReklam.Durum.Oku(g1 + "|4|1|0"); if (de.bugun != 4 || de.ret != 1 || de.Toplam(g1) != 4 || de.Online(g1) != 0) Fail("eski reklam kaydı okunmalı");
            }
        }
        { var ga = SvGear(14, Kozmetik.Bul(Kozmetik.SAPKA, "sovalye").fiyat + Kozmetik.Bul(Kozmetik.YUZ, "gunes").fiyat + 200); var ha = ga.Hesap(); if (!Kozmetik.Al(ga, Kozmetik.SAPKA, "sovalye", "yok") || !Kozmetik.Al(ga, Kozmetik.YUZ, "gunes", "yok")) Fail("Sv 14'te şövalye kaskı ve güneş gözlüğü alınmalı");
          var hb = ga.Hesap(); if (Gear.Cubuklar(ha).Zip(Gear.Cubuklar(hb), (p, q) => p - q).Any(v => v != 0)) Fail("aksesuar alımı gücü değiştirdi"); }
        // (2) kozmetik GearStats'a dokunmaz: aynı ekipmanla hesap birebir (seçim Ayar'da, Gear'de değil; Kozmetik.Al yalnız Tüy)
        var g0 = SvGear(30, 9000); var h0 = g0.Hesap();
        if (!Kozmetik.Al(g0, Kozmetik.SAC, "mohikan", "kisa") || g0.eko.tuy != 9000 - Kozmetik.Bul(Kozmetik.SAC, "mohikan").fiyat) Fail("Sv 30'da Mohikan alınmalı");
        var h1 = g0.Hesap(); if (Gear.Cubuklar(h0).Zip(Gear.Cubuklar(h1), (p, q) => p - q).Any(v => v != 0) || h0.kosu != h1.kosu || h0.guc != h1.guc) Fail("kozmetik alımı gücü değiştirdi");
        // (3) seviye kapısı + Tüy: Sv 1'de Uzun ve ince kilitli (Tüy yetse de), Sv 4'te alınır, iki kez alınmaz, ücretsizler kendiliğinden
        var y = SvGear(1, 5000);
        if (Kozmetik.Durum(y, Kozmetik.TIP, "uzun", "atlet") != ModelDurum.Kilitli || Kozmetik.Al(y, Kozmetik.TIP, "uzun", "atlet") || y.eko.tuy != 5000) Fail("Sv 1'de Uzun ve ince kilitli olmalı");
        if (!Kozmetik.Sahip(y, Kozmetik.TIP, "kadin") || !Kozmetik.Sahip(y, Kozmetik.SAC, "atkuyrugu") || !Kozmetik.Sahip(y, Kozmetik.SAC, "yan") || Kozmetik.Sahip(y, Kozmetik.SAC, "afro")) Fail("başlangıç kozmetikleri");
        var y4 = SvGear(4, Kozmetik.Bul(Kozmetik.TIP, "uzun").fiyat + 20);
        if (Kozmetik.Durum(y4, Kozmetik.TIP, "uzun", "atlet") != ModelDurum.Alinir || !Kozmetik.Al(y4, Kozmetik.TIP, "uzun", "atlet") || y4.eko.tuy != 20 || !Kozmetik.Sahip(y4, Kozmetik.TIP, "uzun")) Fail("Sv 4'te Uzun ve ince kendi fiyatıyla alınmalı");
        if (Kozmetik.Al(y4, Kozmetik.TIP, "uzun", "atlet") || Kozmetik.Durum(y4, Kozmetik.TIP, "uzun", "uzun") != ModelDurum.Secili) Fail("aynı tip iki kez alındı / seçili durumu");
        var y4b = SvGear(5, 100); if (Kozmetik.AlOlur(y4b, Kozmetik.SAC, "topuz", "kisa") || Kozmetik.Al(y4b, Kozmetik.SAC, "topuz", "kisa") || y4b.eko.tuy != 100) Fail("Tüy yetmeden alındı");
        // (4) kayıt ve taşıma: alınan kalıcı (tuytop_ekonomi.acik), seçili öğe korunur, bilinmeyen varsayılana düşer
        var kk = new BellekKayit(); var gk = new Gear(kk, 0); gk.eko.xp = 0; for (int L = 1; L < 9; L++) gk.eko.xp += Gear.SvEsik(L); gk.eko.tuy = 1000;
        Kozmetik.Al(gk, Kozmetik.SAC, "afro", "kisa"); var gk2 = new Gear(kk, 0); if (!Kozmetik.Sahip(gk2, Kozmetik.SAC, "afro") || gk2.eko.tuy != 1000 - Kozmetik.Bul(Kozmetik.SAC, "afro").fiyat) Fail("alınan saç kayıttan dönmedi");
        var gy = SvGear(1, 0); if (Kozmetik.Koru(gy, Kozmetik.SAC, "mohikan") != "mohikan" || !Kozmetik.Sahip(gy, Kozmetik.SAC, "mohikan")) Fail("kayıttaki seçili saç elden alındı");
        if (Kozmetik.Koru(gy, Kozmetik.TIP, "yok_boyle") != "atlet" || Kozmetik.Koru(gy, Kozmetik.TIP, null) != "atlet") Fail("bilinmeyen tip varsayılana düşmeli");
        // (5) ayakkabı: 7. model yuvası, yükseltme yuvası değil; eski kayıt Klasik kort; çubuklar nötr toplamlı yan seçim
        if (Gear.YuvaOf("ayakkabi") != null || Gear.YUVA.Length != 6) Fail("ayakkabı yükseltme yuvası olmamalı (ekonomi tavanı)");
        var ek = new BellekKayit(); ek.Set("tuytop_gear", "{\"raket\":\"agir\",\"forma\":\"mavi\"}"); var eg = new Gear(ek, 2);
        if (eg.ayakkabi != "klasik" || eg.Durum("ayakkabi", "klasik") != ModelDurum.Secili) Fail("eski kayıtta ayakkabı Klasik kort olmalı");
        eg.ayakkabi = "karbon"; eg.GearYaz(); if (new Gear(ek, 2).ayakkabi != "karbon") Fail("ayakkabı kaydı gidiş-dönüş"); 
        if (!new Gear(ek, 2).Sahip("ayakkabi", "karbon")) Fail("kayıttaki seçili ayakkabı elden alındı");
        var n0 = new Gear(new BellekKayit(), 0); var hn = n0.Hesap(); var nt = new Gear(new BellekKayit(), 0); nt.ayakkabi = "klasik";
        if (Gear.Cubuklar(hn).Any(v => v != 50) || hn.uzanma != 1 || hn.jumpTatli != 1 || hn.kosu != 1 || hn.toparla != 1 || hn.yorK != 1) Fail("Klasik kort nötr değil (eski fizik bozulur)");
        var sv = new Dictionary<string, int> { { "klasik", 1 }, { "hafif", 4 }, { "yastikli", 7 }, { "bilekli", 10 }, { "karbon", 18 } };
        Console.WriteLine("ayakkabı: İlk adım/Çabukluk/Uzanma/Sıçrama/Nefes (50 nötr):");
        foreach (var m in Gear.GEAR["ayakkabi"].Values)
        {
            var c = Gear.AyakkabiCubuklar(m); int top = c.Sum(v => v - 50);
            Console.WriteLine("  " + m.id.PadRight(9) + string.Join(" ", c.Select(v => v.ToString().PadLeft(3))) + "  toplam " + (top >= 0 ? "+" : "") + top + "  Sv " + m.sv + " · " + m.fiyat + " Tüy   " + m.n);
            if (!sv.ContainsKey(m.id) || sv[m.id] != m.sv) Fail("ayakkabı açılışı " + m.id + " Sv " + m.sv);
            if (m.id == "klasik") { if (c.Any(v => v != 50) || m.fiyat != 0) Fail("Klasik kort nötr ve ücretsiz"); continue; }
            if (Math.Abs(top) > 1) Fail("ayakkabı çubuk toplamı nötr değil: " + m.id + " " + top);
            if (!c.Any(v => v > 50) || !c.Any(v => v < 50)) Fail("ayakkabının artısı ve eksisi olmalı: " + m.id);
            if (m.fiyat < 300 || m.fiyat > 1200) Fail("ayakkabı fiyatı 300–1.200: " + m.id);
            var ga = new Gear(new BellekKayit(), 0); ga.ayakkabi = m.id; var ha = ga.Hesap();
            if (Math.Abs(ha.kosu - (m.kosu ?? 1)) > 1e-5 || Math.Abs(ha.uzanma - (m.uzanma ?? 1)) > 1e-5 || Math.Abs(ha.jumpTatli - (m.jumpTatli ?? 1)) > 1e-5 || Math.Abs(ha.yorK - (m.yor ?? 1)) > 1e-5) Fail("ayakkabı çarpanı fiziğe gitmedi: " + m.id);
        }
        var ya = SvGear(3, 5000); if (ya.Al("ayakkabi", "hafif") || ya.Sec("ayakkabi", "hafif")) Fail("Sv 3'te Hafif hız kilitli olmalı");
        var yb = SvGear(4, 5000); if (!yb.Al("ayakkabi", "hafif") || yb.eko.tuy != 4650 || !yb.Sec("ayakkabi", "hafif") || yb.ayakkabi != "hafif") Fail("Sv 4'te Hafif hız 350 Tüy");
        // ayakkabı maça gider: Hafif hız oyuncunun koşusunu hızlandırır (aynı tohum)
        var mh = new Match(3, new MatchOptions { easy = true, target = 5, gs = yb.Hesap() }); if (Math.Abs(mh.GS.kosu - 1.048f) > 1e-4) Fail("ayakkabı koşusu maça gitmedi");
        // tarz ayakkabının üstüne biner (Duvar uzanma × Pro karbon uzanma)
        var gc = new Gear(new BellekKayit(), 0); gc.ayakkabi = "karbon"; var tc = Karakter.Uygula(gc.Hesap(), "duvar"); if (Math.Abs(tc.uzanma - Karakter.Tarz("duvar").etki["uzanma"] * 1.024f) > 1e-4) Fail("tarz ve ayakkabı uzanması çarpılmalı");
        // (6) rakip görünüşü: her rakibin verisi var ve kimlikler geçerli
        foreach (var id in KariyerVeri.Stil.Keys)
        {
            var r = Kozmetik.Rakip(id); if (r == null) { Fail("rakip görünüşü yok: " + id); continue; }
            if (Kozmetik.Bul(Kozmetik.TIP, r.tip) == null || Kozmetik.Bul(Kozmetik.SAC, r.sac) == null || !Gear.GEAR["ayakkabi"].ContainsKey(r.ayakkabi) || (r.sacRenk != null && !Karakter.Gorunum("sac").Any(o => o.id == r.sacRenk)) || (r.ten != null && !Karakter.Gorunum("ten").Any(o => o.id == r.ten))) Fail("rakip görünüşünde bilinmeyen kimlik: " + id);
        }
        // (6b) 2026-11-15 rakip çeşitliliği: tip maçtan maça değişir, katalogdaki her tip (hayvan ve robot dahil) sırayla gelir, şapka ara sıra
        foreach (var id in KariyerVeri.Stil.Keys)
        {
            int tn = Kozmetik.Liste(Kozmetik.TIP).Length; var gorulen = new HashSet<string>(); string onceki = null; int sapkali = 0;
            for (int tur = 0; tur < tn * 3; tur++)
            {
                var r = Kozmetik.RakipTur(id, tur); if (r == null || Kozmetik.Bul(Kozmetik.TIP, r.tip) == null) { Fail("rakip turu geçersiz tip: " + id + " tur " + tur); break; }
                if (r.tip == onceki) Fail("rakip tipi ardışık iki maçta aynı: " + id + " tur " + tur); onceki = r.tip; if (tur < tn) gorulen.Add(r.tip);
                if (r.sapka != null) { sapkali++; if (Kozmetik.Bul(Kozmetik.SAPKA, r.sapka) == null) Fail("rakip şapkası katalogda yok: " + r.sapka); }
                var r2 = Kozmetik.RakipTur(id, tur); if (r2.tip != r.tip || r2.sapka != r.sapka) Fail("rakip turu belirlenimli değil");
            }
            if (gorulen.Count != tn) Fail("rakip " + id + " " + tn + " maçta her tipi görmeli, gördüğü " + gorulen.Count);
            if (sapkali == 0 || sapkali > tn * 2) Fail("rakip şapkası ara sıra olmalı: " + id + " " + sapkali);
        }
        // (7) açılış listesi: tip, saç modeli ve ayakkabı türüyle
        var ac4 = Karakter.AcilanlarTurlu(4); if (!ac4.Any(a => a[0] == "Tip" && a[1] == "Uzun ve ince") || !ac4.Any(a => a[0] == "Ayakkabı" && a[1] == "Hafif hız")) Fail("Sv 4 açılışı tip ve ayakkabı içermeli");
        if (Karakter.AcilanlarTurlu(16).Any(a => a[0] == "Ayakkabı")) Fail("ayakkabı RENGİ 'Ayakkabı rengi' etiketiyle olmalı");
        Console.WriteLine("karakter: " + T.Length + " tip (" + bedava + " ücretsiz), " + S.Length + " saç biçimi (garip ≥ " + garipMin + " Tüy), 5 ayakkabı nötr toplamlı, kozmetik güç vermez, kapı/taşıma/rakip tamam");
        KarakterVarliklari(T, S);
        FormaDeseni(); GercekciAksesuar();
        PaylasilanKlip(); CarpismaKuresi();
    }
    // 2026-10-27 (yasin: "Gerçekçi de vücut özellikleri değil de sadece aksesuarlar değişmeli kafa bandı forma bileklik ayakkabı
    // şort tişört raket"): Gerçekçi'de sunulan her aksesuar seçeneğinin bir parçası olmalı. rocketbox.fbx'te ve _clips.json
    // parts'ta: şort ağı (rb_sort__sort), her ayakkabı modelinin ayk_<varlik>__ayakkabi parçası, kafa bandı ve bileklik;
    // her kumaşın (klasik hariç) forma dokusu Resources'ta; şort renk listesi geçerli (ilki modelin rengi, Sv 1, kimlikler
    // tekil, renk biçimi #rrggbb), Karakter.GORUNUM_KAT'ta ve yalnız görünüş (karakter.json'da güç alanı yok). Ekran turu
    // (EkranTuru.Gercekci) aynı seçimleri Unity'de açık parça, aktif renderer ve bölge rengiyle ölçer.
    // 2026-11-21 (boyut, yasin: "oyun boyutunun küçültülmesi"): klipKaynak taşıyan model (maskotlar → tuycuk) kendi animasyonunu
    // build'e koymaz, kaynağın kliplerini kullanır (KarakterImport, PlayerView.KlipleriBagla). Kaynak var olmalı, kendisi
    // paylaşmamalı (zincir yok) ve klip listesi (ad, kare aralığı, döngü, poz sayısı) birebir aynı olmalı: Match.CLIP_N ve LOOPS
    // modelin kendi json'ından okunur, kaynakla ayrışırsa vuruş anı kayar.
    // 2026-11-21 baş içine girme koruması (PlayerView.GirmeKoru): Tüycük dışındaki her modelin baş küresi carpisma.json'da
    // olmalı (yeni FBX eklenince tool/karakter/carpisma_olc.py yeniden koşulmazsa kol o modelde başa girer, sessizce).
    static void CarpismaKuresi()
    {
        string R = "unity/BirdieSmash/Assets/Resources/karakter/"; var js = Json.Obj(Json.Parse(System.IO.File.ReadAllText(R + "carpisma.json"))); int n = 0;
        foreach (var f in System.IO.Directory.GetFiles(R, "*.fbx"))
        {
            string ad = System.IO.Path.GetFileNameWithoutExtension(f); if (ad == "tuycuk") continue;   // baş gövdeyle tek parça, ölçülemez
            if (!js.ContainsKey(ad)) { Fail("baş küresi yok: " + ad + " (tool/karakter/carpisma_olc.py)"); continue; }
            var b = (List<object>)Json.Obj(js[ad])["bas"]; double r = Convert.ToDouble(b[3]);
            if (b.Count != 4 || r < .5 || r > 3) Fail("baş küresi yarıçapı tuhaf: " + ad + " " + r); else n++;
        }
        Console.WriteLine("baş küresi: " + n + " model");
    }
    static void PaylasilanKlip()
    {
        string R = "unity/BirdieSmash/Assets/Resources/karakter/"; int n = 0;
        foreach (var f in System.IO.Directory.GetFiles(R, "*_clips.json"))
        {
            var js = Json.Obj(Json.Parse(System.IO.File.ReadAllText(f))); string kay = Json.Str(js, "klipKaynak", null); if (kay == null) continue;
            string ad = System.IO.Path.GetFileName(f).Replace("_clips.json", ""); n++;
            if (!System.IO.File.Exists(R + kay + ".fbx") || !System.IO.File.Exists(R + kay + "_clips.json")) { Fail("klip kaynağı yok: " + ad + " → " + kay); continue; }
            var kj = Json.Obj(Json.Parse(System.IO.File.ReadAllText(R + kay + "_clips.json")));
            if (Json.Str(kj, "klipKaynak", null) != null) Fail("klip kaynağı zincirli: " + kay);
            Func<Dictionary<string, object>, string> imza = j => string.Join(";", ((List<object>)j["clips"]).Select(x => { var c = Json.Obj(x); return Json.Str(c, "name", "") + ":" + Json.Num(c, "first", 0) + "-" + Json.Num(c, "last", 0) + ":" + Json.Num(c, "poses", 0) + ":" + (c.ContainsKey("loop") && c["loop"] is bool b && b); }));
            if (imza(js) != imza(kj)) Fail("paylaşılan klip listesi kaynaktan farklı: " + ad + " → " + kay);
        }
        Console.WriteLine("paylaşılan klip: " + n + " model kaynaktan");
        // 2026-11-21 akşam: paylaşım oyunda kliplerin örneklenmediği görülünce geri alındı (KarakterImport sürüm 4).
        // 2026-11-29: kök neden (kök nesne adı, PlayerView.KlipleriBagla) düzeldi, altı maskot yeniden Tüycük'ten paylaşır (sürüm 9).
    }

    static void FormaDeseni()
    {
        // 2026-11-21 forma deseni (yasin "önce C, sonra A"): ilk iki öğe kumaşa göre + düz (Sv 1), her kumaşın görünüşü var, kumas alanı gerçek bir kumaş, güç alanı yok.
        var de = Karakter.Gorunum("desen");
        if (!Karakter.GORUNUM_KAT.Contains("desen") || de.Length < 9 || de[0].id != "kumas" || de[1].id != "duz") Fail("forma deseni: GORUNUM_KAT'ta, en az 9 öğe, ilk ikisi kumas ve duz");
        foreach (var k in Gear.GEAR["kumas"].Values) if (k.id != "klasik" && !de.Any(o => o.kumas == k.id && o.id == "k_" + k.id)) Fail("forma deseni: kumaşın görünüşü yok: " + k.id);
        foreach (var o in de) if (o.kumas != null && !Gear.GEAR["kumas"].ContainsKey(o.kumas)) Fail("forma deseni: bilinmeyen kumaş " + o.kumas);
        foreach (var x in (List<object>)Json.Obj(Json.Parse(System.IO.File.ReadAllText("tool/veri/karakter.json")))["desen"]) { var d = Json.Obj(x); foreach (var alan in new[] { "etki", "guc", "kontrol", "hiz", "kosu", "enerji" }) if (d.ContainsKey(alan)) Fail("forma deseninde güç alanı: " + alan); }
        Console.WriteLine("forma deseni: " + de.Length + " öğe (kumaş görünüşü + desen), güç alanı yok");
    }
    static void GercekciAksesuar()
    {
        string R = "unity/BirdieSmash/Assets/Resources/karakter/";
        // 2026-11-15 (yasin: "kaldır"): Gerçekçi ve Sade build'den çıktı. Geri gelmesinler: iki dosya ~12 MB FBX.
        foreach (var m in new[] { "rocketbox", "sade" }) if (System.IO.Directory.GetFiles(R, m + "*").Length > 0) Fail("kaldırılan model yeniden eklenmiş: " + m);
        if (!System.IO.File.Exists(R + "rocketbox_clips.json")) { Console.WriteLine("gerçekçi aksesuar: model build'de yok, atlandı"); return; }
        var js = Json.Obj(Json.Parse(System.IO.File.ReadAllText(R + "rocketbox_clips.json")));
        var parts = new HashSet<string>(((List<object>)js["parts"]).Select(x => (string)x));
        string fbx = System.Text.Encoding.ASCII.GetString(System.IO.File.ReadAllBytes(R + "rocketbox.fbx"));
        var gerek = new List<string> { "rb_sort__sort", "rb_bant__bant", "rb_bileklik__bilek" };
        gerek.AddRange(Gear.GEAR["ayakkabi"].Values.Select(a => "ayk_" + (a.varlik ?? a.id) + "__ayakkabi"));
        foreach (var g in gerek) { if (!parts.Contains(g)) Fail("rocketbox_clips.json'da parça yok: " + g); if (fbx.IndexOf(g, StringComparison.Ordinal) < 0) Fail("rocketbox.fbx'te düğüm yok: " + g); }
        foreach (var y in new[] { "ayk_ust", "rb_sort" }) if (fbx.IndexOf(y, StringComparison.Ordinal) < 0) Fail("rocketbox.fbx'te malzeme yok: " + y);
        int doku = 0;
        foreach (var k in Gear.GEAR["kumas"].Values) { if (k.id == "klasik") continue; if (!System.IO.File.Exists(R + "rocketbox_forma_" + k.id + ".jpg")) Fail("kumaşın forma dokusu yok: " + k.id); else doku++; }
        var so = Karakter.Gorunum("sort");
        if (so.Length < 5 || so[0].renk != null || so[0].sv != 1) Fail("şort rengi: en az 5 öğe, ilki modelin rengi (Sv 1)");
        if (so.Select(o => o.id).Distinct().Count() != so.Length) Fail("şort rengi kimlikleri tekil değil");
        foreach (var o in so) if (o.renk != null && !System.Text.RegularExpressions.Regex.IsMatch(o.renk, "^#[0-9a-f]{6}$")) Fail("şort rengi biçimi: " + o.id + " " + o.renk);
        if (!Karakter.GORUNUM_KAT.Contains("sort")) Fail("şort rengi GORUNUM_KAT'ta yok (kayıt/açılış listesi)");
        var veri = Json.Obj(Json.Parse(System.IO.File.ReadAllText("tool/veri/karakter.json")));
        foreach (var x in (List<object>)veri["sort"]) { var d = Json.Obj(x); foreach (var alan in new[] { "etki", "guc", "kontrol", "hiz", "kosu", "enerji" }) if (d.ContainsKey(alan)) Fail("şort renginde güç alanı: " + alan); }
        Console.WriteLine("gerçekçi aksesuar: " + gerek.Count + " parça (json + FBX), " + doku + " kumaş dokusu, " + so.Length + " şort rengi");
    }
    // 2026-10-27 (yasin build 41: "3B model kaybolmuş, seçmeme rağmen görmedim"): Soyunma odasının sattığı her görünüm öğesinin
    // gerçekten bir parçası olmalı (sahte öğe yok). Her beden tipinin FBX'i ve _clips.json'u Resources/karakter'de; dört oyuncak
    // FBX'inin her birinde her saç biçimi (sac_<varlik>__sac) ve ayakkabı modeli (ayk_<varlik>__ayakkabi) hem _clips.json
    // parts listesinde hem FBX'in düğüm adlarında (ikili dosyada ad dizgisi) var; tipin varsayılan saç/ayakkabısı geçerli;
    // Ayarlar'ın üç modeli (oyuncak, rocketbox, sade) FBX'iyle var. Ekran turu (EkranTuru.Varyantlar) aynı şeyi Unity'de
    // açılan parça ve aktif renderer sayısıyla ölçer; bu kapı Unity'siz, her derlemede.
    // 2026-11-20: Core'un bildiği her klip (Match.CLIP_N) modelin FBX'inde olmalı; yeni klip eklenip bir model yeniden
    // üretilmezse o modelde vuruş anında klip bulunamaz.
    static void KlipTam(string ad, Dictionary<string, object> js)
    {
        var varOlan = new HashSet<string>(((List<object>)js["clips"]).Select(x => Json.Str(Json.Obj(x), "name", null)));
        foreach (var k in Match.CLIP_N.Keys) if (!varOlan.Contains(k)) Fail(ad + "_clips.json'da klip yok: " + k);
    }
    // 2026-11-20 ücretli modeller: Oyuncak 3B ücretsiz ve ilk, ötekiler ücretli; modele taşınan tiplerin sahipliği ve seçimi
    // korunur (ödenen Tüy boşa gitmez), ikinci çağrı bir şey değiştirmez.
    static void ModelTasima()
    {
        var M = Kozmetik.Liste(Kozmetik.MODEL);
        if (M.Length < 2 || M[0].id != "oyuncak") Fail("model: ilk öğe Oyuncak 3B olmalı");
        foreach (var o in M) if (o.id != "oyuncak" && o.fiyat <= 0) Fail("model: ücretsiz maskot " + o.id);
        foreach (var t in new[] { "kedi", "tavsan", "panda", "robot", "bocek" }) if (Kozmetik.Bul(Kozmetik.TIP, t) != null) Fail("model: tip hâlâ listede " + t);
        var g = SvGear(1, 0); g.eko.acik.Add("tip:kedi"); g.eko.acik.Add("tip:bocek");
        if (Kozmetik.TipModel(g, "panda") != "panda") Fail("model: seçili tip modele geçmeli");
        if (!Kozmetik.Sahip(g, Kozmetik.MODEL, "kedi") || !Kozmetik.Sahip(g, Kozmetik.MODEL, "hamambocegi") || !Kozmetik.Sahip(g, Kozmetik.MODEL, "panda")) Fail("model: tip sahipliği modele taşınmalı");
        if (Kozmetik.Sahip(g, Kozmetik.MODEL, "robot") || Kozmetik.Sahip(g, Kozmetik.MODEL, "tuycuk")) Fail("model: alınmamış model açılmamalı");
        int n = g.eko.acik.Count; if (Kozmetik.TipModel(g, "atlet") != null || g.eko.acik.Count != n) Fail("model: taşıma ikinci kez bir şey yapmamalı");
    }
    static void KarakterVarliklari(KozmetikOge[] T, KozmetikOge[] S)
    {
        ModelTasima();
        string R = "unity/BirdieSmash/Assets/Resources/karakter/"; if (!System.IO.Directory.Exists(R)) { Fail("Resources/karakter bulunamadı (depo kökünden koş)"); return; }
        int parca = 0;
        foreach (var m in Kozmetik.Liste(Kozmetik.MODEL).Select(o => o.id))
        {
            if (!System.IO.File.Exists(R + m + ".fbx") || !System.IO.File.Exists(R + m + "_clips.json")) { Fail("Ayarlar modeli eksik: " + m); continue; }
            KlipTam(m, Json.Obj(Json.Parse(System.IO.File.ReadAllText(R + m + "_clips.json"))));
        }
        foreach (var t in T)
        {
            string ad = "oyuncak" + (t.varlik != null ? "_" + t.varlik : "");
            if (!System.IO.File.Exists(R + ad + ".fbx") || !System.IO.File.Exists(R + ad + "_clips.json")) { Fail("beden tipinin FBX'i yok: " + t.id + " → " + ad); continue; }
            var js = Json.Obj(Json.Parse(System.IO.File.ReadAllText(R + ad + "_clips.json")));
            KlipTam(ad, js);
            var parts = new HashSet<string>(((List<object>)js["parts"]).Select(x => (string)x));
            string fbx = System.Text.Encoding.ASCII.GetString(System.IO.File.ReadAllBytes(R + ad + ".fbx"));
            var tip = js.ContainsKey("tip") ? Json.Obj(js["tip"]) : null;
            if (t.aks == null && (tip == null || Json.Str(tip, "id", null) != t.id)) Fail(ad + "_clips.json tip kimliği " + (tip != null ? Json.Str(tip, "id", "?") : "yok") + " ≠ " + t.id);
            else
            {
                if (Kozmetik.Bul(Kozmetik.SAC, Json.Str(tip, "sac", null)) == null) Fail(ad + ": tipin varsayılan saçı bilinmiyor " + Json.Str(tip, "sac", null));
                if (!Gear.GEAR["ayakkabi"].Values.Any(a => (a.varlik ?? a.id) == Json.Str(tip, "ayakkabi", null))) Fail(ad + ": tipin varsayılan ayakkabısı bilinmiyor " + Json.Str(tip, "ayakkabi", null));
            }
            var gerek = S.Where(o => o.varlik != null).Select(o => "sac_" + o.varlik + "__sac").Concat(Gear.GEAR["ayakkabi"].Values.Select(a => "ayk_" + (a.varlik ?? a.id) + "__ayakkabi"));
            foreach (var g in gerek) { parca++; if (!parts.Contains(g)) Fail(ad + "_clips.json'da parça yok: " + g); if (fbx.IndexOf(g, StringComparison.Ordinal) < 0) Fail(ad + ".fbx'te düğüm yok: " + g); }
        }
        Console.WriteLine("karakter varlıkları: " + T.Length + " tip FBX'i, " + parca + " saç/ayakkabı parçası (json + FBX), Ayarlar'da 3 model dosyasıyla");
    }

    // 2026-10-26 aldatıcı vuruşlar (Core/Aldatma): her vuruş seviyesinin altında, ekipmansız ve kötü konumda reddedilir, üçü
    // tutunca kabul edilir; etki (rakip geç ve yanlış/donuk çıkar) uygulanır ve üst tur rakibinde küçülür; marjinal konumda
    // hata olasılığı artar; rakibin aldatması Tur 3+ ve Usta yolunda, maçta ≤ azami, aralarında ≥ ara sayı, hazırlık ≥ 0,4 sn.
    static readonly GearStats HILE_IYI = new GearStats { kafa = 1.18f, slice = 1.15f, kontrol = 1.05f, hiz = 1.08f };
    static readonly GearStats HILE_KOTU = new GearStats { kafa = .78f, slice = 1, kontrol = .92f, hiz = .93f };
    static Match HileSahne(HileTanim t, int sv, GearStats gs, int seed, Style st = null, float durgun = 1, float nefes = 1)
    {
        Match.OyuncuSv = sv; var M = new Match(seed, new MatchOptions { easy = false, target = 21, gs = gs, stil = st ?? Match.STIL["duvar"] }); Match.OyuncuSv = 1;
        float x = Court.MID, y, z, mx, my;
        if (t.baglam == "file") { y = Court.NET + .75f; z = t.id == "ciftaksiyon" ? 1.5f : 1.4f; mx = x - .3f; my = y + .4f; }
        else if (t.baglam == "ust") { y = Court.NET + 4; z = 2.45f; mx = x - .3f; my = y + .4f; }
        else { y = Court.NET + 3; z = 1.9f; mx = x + .6f; my = y - .2f; }
        M.me.x = mx; M.me.y = my; M.me.vx = M.me.vy = 0; M.me.nefes = nefes; M.durgunT = durgun;
        M.s = new Shuttle { x = x, y = y, z = z, from = "op", type = "clear" }; return M;
    }
    static SwipeInput HileJest(HileTanim t)
    {
        switch (t.jestKod)
        {
            case "kavis": return new SwipeInput { dx = 10, dy = -100, speed = .5f, curved = true, kavis = 1, R = 40, dist = 4 };
            case "terskavis": return new SwipeInput { dx = 10, dy = -100, speed = .5f, curved = true, kavis = -1, R = 40, dist = 4 };
            case "bekle_hizli": return new SwipeInput { dx = 0, dy = -150, speed = 1.3f, bekle = .4f, R = 40, dist = 4 };
            case "bekle_yavas": return new SwipeInput { dx = 0, dy = -120, speed = .5f, bekle = .4f, R = 40, dist = 4 };
            case "kirik": return new SwipeInput { dx = 80, dy = -60, speed = .6f, curved = true, kirik = true, R = 40, dist = 4 };
            default: return new SwipeInput { dx = 200, dy = -40, speed = 1.6f, R = 40, dist = 4 };
        }
    }
    static void Aldatmalar()
    {
        var L = Aldatma.Liste; if (L.Length < 5) Fail("aldatıcı vuruş en az 5 olmalı: " + L.Length);
        for (int i = 1; i < L.Length; i++) if (L[i].sv <= L[i - 1].sv) Fail("aldatma seviyeleri artan sırada değil: " + L[i].id);
        if (L[0].sv < 5) Fail("aldatma üst seviyede açılmalı (ilk Sv " + L[0].sv + ")");
        foreach (var t in L)
        {
            var J = HileJest(t);
            // kapılar: seviye, ekipman, konum (nefes yok), uzanma; üçü tutunca kabul
            var D = HileSahne(t, t.sv - 1, HILE_IYI, 1).HileDenetle(t); if (D.ok || D.neden != "seviye") Fail(t.id + ": seviyesinin altında kabul edildi (" + D.neden + ")");
            D = HileSahne(t, 30, HILE_KOTU, 1).HileDenetle(t); if (D.ok || D.neden != "ekipman") Fail(t.id + ": ekipmansız kabul edildi (" + D.neden + ")");
            D = HileSahne(t, 30, HILE_IYI, 1, null, 1, .1f).HileDenetle(t); if (D.ok || D.neden != "konum") Fail(t.id + ": nefessiz konumda kabul edildi (" + D.neden + ")");
            if (t.baglam != "bh") { D = HileSahne(t, 30, HILE_IYI, 1, null, 0).HileDenetle(t); if (D.ok || D.kosul != "sure") Fail(t.id + ": topa yerleşmeden kabul edildi (" + D.kosul + ")"); }
            var Mu = HileSahne(t, 30, HILE_IYI, 1); Mu.me.x = Mu.s.x + (t.baglam == "bh" ? 2.0f : -1.9f); Mu.s.z = Math.Min(Mu.s.z, 1.3f); D = Mu.HileDenetle(t); if (D.ok) Fail(t.id + ": uzanırken kabul edildi");
            D = HileSahne(t, 30, HILE_IYI, 1).HileDenetle(t); if (!D.ok || D.pay < .99f) Fail(t.id + ": ideal konumda reddedildi (" + D.neden + "/" + D.kosul + ")");
            if (!Aldatma.Jest(t, J)) Fail(t.id + ": kendi jesti tanınmadı");
            foreach (var u in L) if (u != t && Aldatma.Jest(u, J) && u.baglam == t.baglam && u.sv > t.sv) Fail(t.id + ": jesti " + u.id + " ile çakışıyor");
            // vuruş: seviye/ekipman yoksa normal vuruş, varsa aldatma + etki
            var M0 = HileSahne(t, t.sv - 1, HILE_IYI, 2); M0.SwipeShot(J); if (M0.sonHile != null || M0.events.Any(e => e.kind == Ev.Aldat && e.type == t.id)) Fail(t.id + ": seviyesiz vuruş aldattı");
            int yapildi = 0, etki = 0; float enK = 9, enB = 0;
            for (int k = 0; k < 40; k++)
            {
                var M = HileSahne(t, 30, HILE_IYI, 10 + k); float c0 = M.clock; if (!M.SwipeShot(J)) { Fail(t.id + ": vuruş olmadı"); break; }
                if (M.sonHile == t.id) yapildi++;
                if (M.events.Any(e => e.kind == Ev.Aldat && e.type == t.id)) { etki++; float f = M.op.fakeUntil - c0; enK = Math.Min(enK, f); enB = Math.Max(enB, f); if (f <= 0) Fail(t.id + ": rakip yanlış adım atmadı"); }
            }
            if (yapildi != 40) Fail(t.id + ": ideal konumda " + yapildi + "/40 aldatma");
            if (etki < 40 * (1 - t.riskTaban) - 8) Fail(t.id + ": etki az uygulandı " + etki + "/40");
            // üst tur rakibi daha az aldanır (aynı tohum, ideal konum; kötüye dönmeyen vuruşlar)
            float alt = 0, ust = 0; int na = 0, nu = 0;
            for (int k = 0; k < 30; k++)
            {
                var Ma = HileSahne(t, 30, HILE_IYI, 60 + k, Match.KariyerRakip(0)); Ma.SwipeShot(J); if (Ma.events.Any(e => e.kind == Ev.Aldat)) { alt += Ma.op.fakeUntil - Ma.clock; na++; }
                var Mb = HileSahne(t, 30, HILE_IYI, 60 + k, Match.KariyerRakip(20)); Mb.SwipeShot(J); if (Mb.events.Any(e => e.kind == Ev.Aldat)) { ust += Mb.op.fakeUntil - Mb.clock; nu++; }
            }
            if (na == 0 || nu == 0 || ust / nu >= alt / na * .8f) Fail(t.id + ": üst tur rakibinde etki küçülmedi " + (na > 0 ? alt / na : 0).ToString("0.00") + " → " + (nu > 0 ? ust / nu : 0).ToString("0.00"));
            // risk: marjinal konum (yerleşme süresi sınıra yakın) daha çok kötü vuruş ve dışarı/file
            float[] su; t.kosul.TryGetValue("sure", out su); float marj = su != null ? su[0] + (su[1] - su[0]) * .1f : 1; float marjNefes = t.kosul["nefes"][0] + (t.kosul["nefes"][1] - t.kosul["nefes"][0]) * .1f;
            int kotuI = 0, kotuM = 0, hataI = 0, hataM = 0, N = 150;
            for (int k = 0; k < N; k++)
            {
                var Mi = HileSahne(t, 30, HILE_IYI, 300 + k); Mi.SwipeShot(J); if (Mi.sonQ == "poor") kotuI++; if (Hata(Mi)) hataI++;
                var Mm = HileSahne(t, 30, HILE_IYI, 300 + k, null, su != null && su[0] > 0 ? marj : 1, marjNefes); var Dm = Mm.HileDenetle(t); if (!Dm.ok || Dm.pay > .2f) { Fail(t.id + ": marjinal sahne kurulamadı " + Dm.pay); break; }
                Mm.SwipeShot(J); if (Mm.sonQ == "poor") kotuM++; if (Hata(Mm)) hataM++;
            }
            if (kotuM <= kotuI + N / 10) Fail(t.id + ": marjinal konumda kötü vuruş artmadı " + kotuI + " → " + kotuM);
            if (hataM < hataI) Fail(t.id + ": marjinal konumda hata azaldı " + hataI + " → " + hataM);
            Console.WriteLine("aldatma " + t.id.PadRight(11) + " Sv " + t.sv.ToString().PadLeft(2) + "  " + t.ekStat + "≥" + t.ekMin + "  etki " + etki + "/40 yanlış adım " + enK.ToString("0.00") + "–" + enB.ToString("0.00") + " s, Tur1→Tur4 " + (alt / na).ToString("0.00") + "→" + (ust / nu).ToString("0.00") + "  kötü vuruş ideal " + kotuI + " marjinal " + kotuM + "/" + N + ", dışarı/file " + hataI + " → " + hataM);
        }
        // jest okuma: tutma, V, yay yönü
        {
            var sw = new SwipeInput(); float[] x = { 100, 100, 101, 100, 104, 115, 130 }, y = { 300, 300, 301, 300, 280, 240, 200 }, tt = { 0, 100, 200, 350, 370, 390, 410 };
            Aldatma.JestOku(x, y, tt, x.Length, 100, 300, 0, ref sw); if (sw.bekle < .3f || sw.kirik) Fail("tutma jesti okunmadı " + sw.bekle);
            float[] vx = { 100, 120, 140, 160, 140, 120, 100 }, vy = { 300, 270, 240, 210, 180, 150, 120 }, vt = { 0, 16, 32, 48, 64, 80, 96 };
            sw = new SwipeInput(); Aldatma.JestOku(vx, vy, vt, vx.Length, 100, 300, 0, ref sw); if (sw.kirik || sw.kavis == 0) Fail("yay okunmadı");
            float[] kx = { 100, 140, 180, 220, 180, 140, 100 }, ky = { 300, 295, 290, 285, 280, 275, 270 };
            sw = new SwipeInput(); Aldatma.JestOku(kx, ky, vt, kx.Length, 100, 300, 0, ref sw); if (!sw.kirik) Fail("V jesti okunmadı");
            float[] sx = { 100, 100, 100, 100, 70, 40, 10 }, sy = { 300, 270, 240, 210, 200, 190, 180 };   // yukarı, sonra sola bükülen yay
            sw = new SwipeInput(); Aldatma.JestOku(sx, sy, vt, sx.Length, 100, 300, 0, ref sw); if (sw.kavis != -1) Fail("sola bükülen yay -1 değil: " + sw.kavis);
            if (Aldatma.Jest(Aldatma.Bul("cevirme"), new SwipeInput { tap = true, curved = true, speed = .5f })) Fail("dokunma aldatma sayıldı");
            // 2026-12-20 yay testi: 60° ve 90° dönen yaylar yay, düz ve titrek kaydırma değil; yön işareti iki yanda doğru
            System.Func<float, int, int> yay = (aci, yon) => { int n = 9; var ax = new float[n]; var ay = new float[n]; float Ry = 120, th = aci * (float)Math.PI / 180;
                for (int i = 0; i < n; i++) { float u = th * i / (n - 1); ax[i] = 200 + yon * (Ry - Ry * (float)Math.Cos(u)); ay[i] = 400 - Ry * (float)Math.Sin(u); } return Aldatma.Kavis(ax, ay, 0, n); };
            if (yay(60, 1) == 0 || yay(60, -1) == 0 || yay(90, 1) == 0) Fail("60°/90° yay okunmadı");
            if (yay(60, 1) == yay(60, -1)) Fail("yay yönü iki yanda aynı");
            if (yay(25, 1) != 0) Fail("25° neredeyse düz kaydırma yay sayıldı");
            float[] tx = { 200, 203, 199, 202, 198, 201, 200 }, ty = { 400, 370, 340, 310, 280, 250, 220 };
            if (Aldatma.Kavis(tx, ty, 0, tx.Length) != 0) Fail("titrek düz kaydırma yay sayıldı");
            { var s2 = new SwipeInput(); float[] gx = new float[9], gy = new float[9], gt = new float[9]; for (int i = 0; i < 9; i++) { float u = (float)Math.PI * 7 / 18 * i / 8; gx[i] = 100 + 120 - 120 * (float)Math.Cos(u); gy[i] = 300 - 120 * (float)Math.Sin(u); gt[i] = i * 30; }
              Aldatma.JestOku(gx, gy, gt, 9, 100, 300, 0, ref s2); if (s2.kavis == 0) Fail("70° yay JestOku'da okunmadı"); }
            Console.WriteLine("yay testi: 60° " + yay(60, 1) + "/" + yay(60, -1) + ", 90° " + yay(90, 1) + ", 25° " + yay(25, 1));
        }
        // görev: havuza yalnız açılmış oyuncuda
        int gorAcik = 0, gorKapali = 0;
        for (int m = 0; m < 40; m++)
        {
            Match.OyuncuSv = 30; var A = new Match(40 + m, new MatchOptions { easy = true, target = 5 }); Match.OyuncuSv = 1; if (A.gorevler.Any(g => g.id == "hile")) gorAcik++;
            var B = new Match(40 + m, new MatchOptions { easy = true, target = 5 }); if (B.gorevler.Any(g => g.id == "hile")) gorKapali++;
        }
        if (gorAcik == 0 || gorKapali > 0) Fail("aldatma görevi havuzu: açık " + gorAcik + ", kapalı " + gorKapali);
        // rakip: Tur 3+ ve Usta'da sıklık sınırı; alt tur ve serbest maçta hiç; hazırlık görünür; okunabilir
        var R = Aldatma.Rakip; int toplam = 0, enCok = 0, okunan = 0, altTur = 0, aralikHata = 0; float enKisa = 9;
        var turler = new Dictionary<string, int>();
        for (int m = 0; m < 36; m++)
        {
            Style st; if (m % 6 == 5) { st = Match.STIL["vex"].Clone(); st.usta = 2; st.kariyer = -1; } else st = Match.KariyerRakip(12 + m % 12);
            var M = new Match(1200 + m, new MatchOptions { easy = m % 2 == 0, target = 11, stil = st }); int g = 0, son = -99, say = 0;
            while (!M.over && g++ < 60 * 60 * 30)
            {
                int once = M.hileRSay; Bot(M, 1f / 60f, .14); M.Update(1f / 60f); M.events.Clear();
                if (M.hileRSay > once) { int pu = M.sc[0] + M.sc[1]; if (pu - son < R.ara) aralikHata++; son = pu; say++; enKisa = Math.Min(enKisa, M.op.imzaT - (M.easy ? .2f : 0)); }
            }
            toplam += say; enCok = Math.Max(enCok, say); okunan += M.hileOkunan;
        }
        for (int m = 0; m < 8; m++)
        {
            var M = new Match(1300 + m, new MatchOptions { easy = true, target = 5, stil = m < 6 ? Match.KariyerRakip(m * 2) : null }); int g = 0;
            while (!M.over && g++ < 60 * 60 * 20) { Bot(M, 1f / 60f); M.Update(1f / 60f); M.events.Clear(); }
            altTur += M.hileRSay;
        }
        Console.WriteLine("rakip aldatma: 36 Tur 3+/Usta maçında " + toplam + " (maçta en çok " + enCok + "), okunan " + okunan + ", en kısa hazırlık " + enKisa.ToString("0.00") + " s; alt tur/serbest " + altTur);
        if (toplam == 0) Fail("rakip hiç aldatmadı");
        if (enCok > R.azami) Fail("rakip maçta " + enCok + " aldatma (en çok " + R.azami + ")");
        if (aralikHata > 0) Fail("rakip aldatmaları arası " + R.ara + " sayıdan az: " + aralikHata);
        if (enKisa < R.hazirlik - 1e-3f) Fail("rakip aldatma hazırlığı " + R.hazirlik + " sn'den kısa: " + enKisa);
        if (altTur > 0) Fail("Tur 1–2 ya da serbest maçta rakip aldattı: " + altTur);
        if (okunan == 0) Fail("rakibin aldatması hiç okunmadı");
        Match.OyuncuSv = 1;
    }
    static bool Hata(Match M) { var p = M.s != null ? M.s.landPred : null; return p == null || (p.net != null && !p.net.ok) || M.IsOut(p.x, p.y, false); }

    // Vuruş anı ağır çekimi: yumuşak iniş/çıkış, yeni taban, Hareketi azalt zorluğu değiştirmez (2026-10-26).
    // 2026-11-14 gece (yasin: "Servis anında rakibin duruşunda anormallik var, anatomiye uygun olmalı"): yorgun pozu (eller
    // dizde) yalnız sayı arasında; servis kurulduktan sonra karşılayan rakip boşta/karşılama duruşunda bekler.
    static void ServisDurusu()
    {
        var M = new Match(5, new MatchOptions { easy = true });
        M.server = "me"; M.op.nefes = .2f; M.op.vx = M.op.vy = 0; string c; float ph;
        M.between = false; M.PickClip(M.op, false, out c, out ph);
        if (M.s == null && c == "yorgun") Fail("servis kuruluyken yorgun rakip eller dizde bekliyor");
        string c1 = c; M.between = true; M.PickClip(M.op, false, out c, out ph);
        if (c != "yorgun") Fail("sayı arasında yorgun pozu kayboldu: " + c);
        M.between = false; Console.WriteLine("servis duruşu: kurulu " + c1 + ", sayı arası " + c);
    }
    static void Pencereler()
    {
        const float dt = 1f / 60f;
        foreach (var kolay in new[] { true, false })
            foreach (var reduce in new[] { false, true })
            {
                var M = new Match(5, new MatchOptions { easy = kolay, reduce = reduce });
                float taban = kolay ? .45f : .6f, k1 = M.PencereAdim(dt, true), tIn = dt;
                if (Math.Abs(M.PencereTaban() - taban) > 1e-4f) Fail("pencere tabanı " + M.PencereTaban() + " (beklenen " + taban + ")");
                if (k1 <= taban + .05f) Fail("ağır çekim tek karede indi: " + k1);
                while (M.pencereK > taban + 1e-4f && tIn < 1) { M.PencereAdim(dt, true); tIn += dt; }
                if (Math.Abs(tIn - Match.PENCERE_IN) > dt * 1.5f) Fail("iniş süresi " + tIn.ToString("0.000") + " sn");
                float u1 = M.PencereAdim(dt, false), tOut = dt;
                if (u1 >= 1 - .05f) Fail("ağır çekim tek karede kalktı: " + u1);
                while (M.pencereK < 1 - 1e-4f && tOut < 1) { M.PencereAdim(dt, false); tOut += dt; }
                if (Math.Abs(tOut - Match.PENCERE_OUT) > dt * 1.5f) Fail("çıkış süresi " + tOut.ToString("0.000") + " sn");
                Console.WriteLine("pencere " + (kolay ? "kolay" : "usta ") + (reduce ? " azalt" : "      ") + ": taban " + taban + ", ilk kare " + k1.ToString("0.000") + ", iniş " + tIn.ToString("0.000") + " sn, çıkış " + tOut.ToString("0.000") + " sn");
            }
        var O = new Match(5, new MatchOptions { easy = true, gs = new GearStats { yavas = .85f } });
        if (Math.Abs(O.PencereTaban() - .45f * .85f) > 1e-4f) Fail("Odak bandı oranı bozuldu: " + O.PencereTaban());
        // Gerçek Update yolu: Hareketi azalt açıkken de pencerede hız tabana iner (eski .7 dalı yok).
        var R = new Match(9, new MatchOptions { easy = true, reduce = true }); float enAz = 1; int g = 0;
        while (!R.over && g++ < 60 * 120) { Bot(R, dt, .05); R.Update(dt); enAz = Math.Min(enAz, R.pencereK); R.events.Clear(); }
        if (Math.Abs(enAz - .45f) > 1e-3f) Fail("Hareketi azalt açıkken pencere hızı " + enAz + " (beklenen .45)");
        // 2026-10-27: rampa pencereden önce biter (pencere açıldığı karede hız tabanda), vuruşla kapanan pencere hızlı çıkar.
        foreach (var kolay in new[] { true, false })
        {
            int acilis = 0, tamTaban = 0, vurus = 0, gecCikis = 0; float oranEnAz = 9, oranTop = 0; int oranN = 0;
            for (int m = 0; m < 4; m++)
            {
                var M = new Match(70 + m, new MatchOptions { easy = kolay, target = 11 }); int gg = 0; bool w0 = false;
                float izT = 0, izOyun = 0; Shuttle izS = null;
                while (!M.over && gg++ < 60 * 60 * 15)
                {
                    if (!kolay && M.s != null && M.s.from == "op" && M.icpt != null && M.icpt.who == "me") M.RunTo(M.icpt.x + .4f, M.icpt.y, .5f);
                    var sOnce = M.s; Bot(M, dt, .2);
                    M.Update(dt); bool w = M.HitWindow();
                    if (w && !w0) { acilis++; if (M.pencereK <= M.PencereTaban() + .02f) tamTaban++; else if (Environment.GetEnvironmentVariable("PENCERE_IZ") != null) Console.WriteLine("  geç açılış k=" + M.pencereK.ToString("0.00") + " z=" + M.s.z.ToString("0.00") + " y-file=" + (M.s.y - Court.NET).ToString("0.00") + " v=" + M.s.Speed.ToString("0.0") + " tür=" + M.s.type + " t=" + M.s.t.ToString("0.00")); }
                    w0 = w;
                    // benim vuruşum: pencere PENCERE_VURUS_OUT (+1 kare) içinde 1'e döner; smaçta ilk 0,1 sn gerçek zamanda geçen
                    // oyun zamanı (top uçuşunun s.t'si). Vuruş donması (hit-stop, smaçta .08 sn) kasıtlıdır: süre top akınca başlar.
                    if (M.s != null && M.s != sOnce && M.s.from == "me" && !M.s.serve) { vurus++; izT = -2; izS = M.s; }
                    else if (izS != null && M.s == izS && (M.s.dead || M.s.netHit || M.slow < 1)) izS = null;   // kısa uçuş (öldürme, file) ve "Kıl payı" ağır çekimi (slow, ayrı kural): ölçülmez
                    else if (izS != null && M.s == izS && M.freeze <= 0)
                    {
                        if (izT == -2) { izT = 0; izOyun = M.s.t; }
                        else
                        {
                            izT += dt;
                            if (izT > Match.PENCERE_VURUS_OUT + dt * 1.5f && izT < Match.PENCERE_VURUS_OUT + 2.5f * dt && M.pencereK < 1) gecCikis++;
                            if (izT >= .1f - 1e-4f) { if (izS.type == "smash") { float o = (M.s.t - izOyun) / izT; oranEnAz = Math.Min(oranEnAz, o); oranTop += o; oranN++; } izS = null; }
                        }
                    }
                    M.events.Clear();
                }
            }
            float pay = acilis > 0 ? tamTaban / (float)acilis : 0;
            Console.WriteLine("pencere " + (kolay ? "kolay" : "usta ") + " maçta: " + acilis + " açılış, tabanda açılan %" + (pay * 100).ToString("0") + "; " + vurus + " vuruş, geç çıkış " + gecCikis + "; smaç ilk 0,1 sn oyun/gerçek zaman ort. " + (oranN > 0 ? (oranTop / oranN).ToString("0.00") : "-") + " en az " + (oranN > 0 ? oranEnAz.ToString("0.00") : "-") + " (" + oranN + " smaç)");
            if (acilis < 50 || pay < .75f) Fail("ağır çekim rampası pencere açılmadan bitmiyor: %" + (pay * 100).ToString("0"));
            if (gecCikis > 0) Fail("vuruştan sonra pencere geç kalktı: " + gecCikis);
            if (oranN == 0 || oranEnAz < .9f) Fail("smaç çıkışta ağır çekimde kalıyor: " + oranEnAz);
        }
    }

    // Top fiziği gerçek tüy topla (2026-10-27): Cohen vd. 2015 New J. Phys. 17 063001; arastirma/vurus_biyomekanigi.md §12.
    // Ayrıntılı tablo: tool/unity_test/FizikOlc.cs.
    static void FizikOlcumleri()
    {
        Func<float, float, float, float, float, float, float, float[]> uc = (hx, hy, hz, vx, vy, vz, kd) =>
        {   // tepe, tepeye süre, uçuş süresi, iniş-file, düşüş açısı (°), iniş hızı, 3,17 m yol sonrası hız / çıkış hızı
            float x = hx, y = hy, z = hz, wx = vx, wy = vy, wz = vz, t = 0, ap = hz, tA = 0, yol = 0, v0 = (float)Math.Sqrt(vx * vx + vy * vy + vz * vz), vYari = float.NaN;
            while (z > 0 && t < 8)
            {
                float px = x, py = y, pz = z; Shuttle.Step(ref x, ref y, ref z, ref wx, ref wy, ref wz, kd, Shuttle.DT); t += Shuttle.DT;
                yol += (float)Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py) + (z - pz) * (z - pz)); if (z > ap) { ap = z; tA = t; }
                if (float.IsNaN(vYari) && yol >= Shuttle.VT * Shuttle.VT / Shuttle.GR * (float)Math.Log(2)) vYari = (float)Math.Sqrt(wx * wx + wy * wy + wz * wz) / v0;
            }
            float vh = (float)Math.Sqrt(wx * wx + wy * wy);
            return new[] { ap, tA, t, Math.Abs(y - Court.NET), (float)(Math.Atan2(-wz, vh) * 180 / Math.PI), (float)Math.Sqrt(vh * vh + wz * wz), vYari };
        };
        Func<float, float, float, float, float, bool, float[]> ben = (hy, hz, sp, dy, energy, kill) =>
        {
            var M = new Match(1, new MatchOptions { easy = false }); M.energy = energy;
            M.s = new Shuttle { x = Court.MID, y = hy, z = hz, vy = 3, vz = -2, from = "op" }; M.me.x = Court.MID - .4f; M.me.y = hy;
            var P = M.ShotPlan(new SwipeInput { dy = dy, speed = sp, R = 40 }, new Reach { kill = kill }, true);
            float vx, vy, vz; Shuttle.Aim(P.hx, P.hy, P.hz, P.tx, Court.NET - P.d, P.byAngle, P.val, out vx, out vy, out vz);
            var r = uc(P.hx, P.hy, P.hz, vx, vy, vz, Shuttle.KD); Array.Resize(ref r, 8); r[7] = (float)Math.Sqrt(vx * vx + vy * vy + vz * vz); return r;
        };
        // son hız
        { float x = 0, y = 0, z = 30, vx = 0, vy = 0, vz = 0; for (int i = 0; i < 240 * 6; i++) Shuttle.Step(ref x, ref y, ref z, ref vx, ref vy, ref vz, Shuttle.KD, Shuttle.DT); if (-vz < 6.5f || -vz > 6.9f) Fail("son hız " + (-vz) + " m/s (tüy top 6,5–6,9)"); }
        float L = Court.L, N = Court.NET;
        var cl = ben(L - 1.0f, 2.55f, 1.2f, -150, 0, false);
        var sm = ben(L - 2.5f, 2.6f, 2.2f, -150, 0, false);
        var dr = ben(L - 1.5f, 2.5f, .5f, -150, 0, false);
        var nt = ben(N + .6f, 1.2f, .5f, -150, 0, false);
        Console.WriteLine("fizik: clear tepe " + cl[0].ToString("0.0") + " m @" + cl[1].ToString("0.00") + " s, uçuş " + cl[2].ToString("0.00") + " s, düşüş " + cl[4].ToString("0") + "°, iniş " + cl[5].ToString("0.0") + " m/s, dip çizgiye " + (L / 2 - cl[3]).ToString("0.00") + " m; smaç " + sm[7].ToString("0") + "→" + sm[5].ToString("0.0") + " m/s, 3,2 m'de ×" + sm[6].ToString("0.00") + "; drop " + dr[3].ToString("0.00") + " m, file vuruşu " + nt[3].ToString("0.00") + " m (tepe " + nt[0].ToString("0.00") + ")");
        if (cl[0] < 5 || cl[0] > 9.5f) Fail("clear tepesi " + cl[0] + " m");
        if (cl[2] - cl[1] < 1.6f * cl[1]) Fail("clear Tartaglia değil: çıkış " + cl[1] + " s, iniş " + (cl[2] - cl[1]) + " s");
        if (cl[4] < 75) Fail("clear düşüşü yatık: " + cl[4] + "°");
        if (L / 2 - cl[3] > 1.0f || cl[3] > L / 2) Fail("clear dip çizgiye düşmüyor: " + cl[3]);
        if (sm[5] > .25f * sm[7]) Fail("smaç inişte yavaşlamıyor: " + sm[7] + " → " + sm[5]);
        if (Math.Abs(sm[6] - .5f) > .08f) Fail("hız 3,2 m'de yarılanmıyor: ×" + sm[6]);
        if (dr[3] > Court.SSL || nt[3] > Court.SSL) Fail("drop/file vuruşu kısa düşmüyor: " + dr[3] + " / " + nt[3]);
        if (nt[0] > Court.NETH + .35f) Fail("file vuruşu fazla yüksek: " + nt[0]);
        // Rakibin slice'ı (çevirme file, Tur 3+): kendi sürüklenmesiyle nişanlanır, fileye gitmez. Maçta seyrek çıkar (rakip
        // file önünde topu alçakta, z < 0,75 alır; çevirme 0,95–1,75 ister), o yüzden vuruş doğrudan kurulur (yansımayla:
        // RakipHileVurus özel). Konum ve yükseklik aldatma.json "cevirme" koşulunun bandını tarar.
        int cev = 0, cevFile = 0; var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var tC = Aldatma.Bul("cevirme"); var mVur = typeof(Match).GetMethod("RakipHileVurus", bf);
        for (int k = 0; k < 60; k++)
        {
            var M = new Match(1500 + k, new MatchOptions { easy = k % 2 == 0, target = 11, stil = Match.KariyerRakip(12 + k % 12) });
            float hy = Court.NET - (.2f + 1.4f * (k % 6) / 5f), hz = .95f + .8f * (k / 6 % 5) / 4f;
            M.s = new Shuttle { x = Court.MID + (k % 3 - 1) * .8f, y = hy, z = hz, vx = 0, vy = -2, vz = -1, from = "me" }; M.op.x = M.s.x + .3f; M.op.y = hy - .4f;
            var I = new Intercept { t = 0, x = M.s.x, y = hy, z = hz, who = "op", opType = "drop" }; M.icpt = I;
            typeof(Match).GetField("hileR", bf).SetValue(M, tC); typeof(Match).GetField("hileI", bf).SetValue(M, I); typeof(Match).GetField("hileBasladi", bf).SetValue(M, true);
            if (!(bool)mVur.Invoke(M, new object[] { I }) || M.s.from != "op" || !M.s.slice) { Fail("çevirme vuruşu kurulamadı"); break; }
            cev++; if (M.s.landPred.net != null && !M.s.landPred.net.ok) cevFile++;
        }
        Console.WriteLine("rakip slice (çevirme): " + cev + " vuruş, fileye " + cevFile);
        if (cev == 0) Fail("rakip slice'ı hiç görülmedi");
        else if (cevFile > cev / 10) Fail("rakip slice'ı fileye gidiyor: " + cevFile + "/" + cev);
    }

    // 2026-11-10 inceleme 17:08 #1: hep flick servis atan oyuncu. Eskiden her flick %75 aldatıyordu; şimdi ardışık flick
    // %75 → %50 → %25'e iner (easy'de %75 → %62,5 → %50). Kontrol: maçtaki 3. ve sonraki flick'lerde aldatma oranı
    // normalde 0,10–0,42, easy'de normalden yüksek; "Bekliyordum!" maç başına en çok 2 kez.
    static void FlickSerileri()
    {
        const float dt = 1f / 60; double[] oran = new double[2];
        for (int e = 0; e < 2; e++)
        {
            int flick = 0, gec = 0, gecKand = 0;   // gec: maçtaki 3. ve sonraki ardışık flick
            for (int m = 0; m < 30; m++)
            {
                var M = new Match(900 + m, new MatchOptions { easy = e == 1, target = 21 }); int g = 0, bekle = 0, d0 = -1, sira = 0;
                while (!M.over && g++ < 60 * 60 * 40)
                {
                    if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && M.SwipeServe(0, -70, 1.6f)) { flick++; sira++; d0 = M.deceives; if (sira >= 3) gec++; }
                    Bot(M, dt, .14);
                    M.Update(dt);
                    foreach (var ev in M.events)
                    {
                        if (ev.kind == Ev.Text && ev.text == "Bekliyordum!") bekle++;
                        if (d0 >= 0 && (ev.kind == Ev.Aldat || (ev.kind == Ev.Hit && ev.who == "op"))) { if (M.deceives > d0 && sira >= 3) gecKand++; d0 = -1; }
                    }
                    M.events.Clear();
                }
                if (bekle > 2) Fail("Bekliyordum! maçta " + bekle + " kez (en çok 2)");
            }
            oran[e] = gec == 0 ? 0 : (double)gecKand / gec;
            Console.WriteLine("flick serisi " + (e == 1 ? "easy" : "normal") + ": " + flick + " flick, 3.+ flick " + gec + ", aldatma oranı " + oran[e].ToString("0.00"));
            if (gec < 25) Fail("flick serisi: az ardışık flick (" + gec + ")");
        }
        if (oran[0] < .1 || oran[0] > .42) Fail("flick serisi: normal 3.+ flick aldatma oranı " + oran[0].ToString("0.00") + " (%25 hedef, eski %75)");
        if (oran[1] <= oran[0]) Fail("flick serisi: easy oranı normalden yüksek olmalı (%50 hedef)");
    }

    // Ayak işi (2026-10-26 gece, build 40 incelemesi; ayrıntılı ölçüm tool/unity_test/AnimOlc): ayak işi klibinin fazı
    // gövdenin bu karede kat ettiği yolla ilerler (faz hızı × adım boyu = gövde hızı; eskiden yumuşatılmış hızla, kalkış
    // ve duruşta 1,5–2 m/s kayma), vuruş donmasında poz donar, tabana varışta gövde sallanmaz (boşta ↔ öne adım titremesi),
    // görünen gövde dikeyde ışınlanmaz (sıçrayarak smaçta yay ortasından başlıyordu; Match.GORSEL_YUKSELIS).
    static void AyakIsleri()
    {
        const float dt = 1f / 60f; int kare = 0, kayan = 0, titreme = 0, donmaKayma = 0, dikey = 0;
        for (int m = 0; m < 4; m++)
        {
            var M = new Match(400 + m, new MatchOptions { easy = m != 3, target = 5 }); int g = 0;
            var px = new float[2]; var py = new float[2]; var ph0 = new float[2]; var son = new string[2]; var once = new string[2]; var degT = new float[2]; var jg = new float[2]; float t = 0;
            for (int i = 0; i < 2; i++) { px[i] = float.NaN; degT[i] = -9; }
            while (!M.over && g++ < 60 * 60 * 20)
            {
                Bot(M, dt); bool donuk = M.freeze > 0; M.Update(dt); t += dt;
                for (int i = 0; i < 2; i++)
                {
                    var a = i == 0 ? M.me : M.op; string c; float ph; M.PickClip(a, i == 0, out c, out ph);
                    float v = float.IsNaN(px[i]) ? 0 : Hyp(a.x - px[i], a.y - py[i]) / dt;
                    float boy; bool ayak = Match.ADIM_BOY.TryGetValue(c, out boy);
                    if (ayak && son[i] == c && v < 12 && !M.between && M.s != null)
                    {
                        // 2026-10-27 (ekran/kosu): faz işaretli ve klibin eksenine düşen hızla ilerler (ters gidişte geri sarar);
                        // karşılaştırma gövde hızının o eksendeki bileşeniyle. Eksene dik bileşen (yön farkı) KosuYonleri'nde.
                        float dph = ph - ph0[i]; dph -= (float)Math.Floor(dph + .5f);
                        float ey, ei; Match.KlipEkseni(c, out ey, out ei); double r = a.donusAyak * Math.PI / 180;
                        float vx = (a.x - px[i]) / dt, vy = (a.y - py[i]) / dt, yan = i == 0 ? vx : -vx, ileri = i == 0 ? -vy : vy;
                        float vEk = yan * (ey * (float)Math.Cos(r) + ei * (float)Math.Sin(r)) + ileri * (-ey * (float)Math.Sin(r) + ei * (float)Math.Cos(r));
                        kare++; if (Math.Abs(dph * boy / dt - vEk) > .3f) kayan++;
                    }
                    // donmada vuruş (temas karesi) ve karşı oyuncunun split'i başlayabilir; boşta pozuna düşmek ya da ayak işi klibine geçmek olmaz
                    if (donuk && son[i] != null && c != son[i] && !M.between && (c == "idle" || Match.ADIM_BOY.ContainsKey(c))) donmaKayma++;
                    if (c != son[i]) { if (son[i] != null && (c == "idle" && once[i] == "fwd" || c == "fwd" && once[i] == "idle") && c == once[i] && t - degT[i] < .15f) titreme++; once[i] = son[i]; son[i] = c; degT[i] = t; }
                    { float j = Match.JumpH(a, c == "split") * .5f, j1 = j > jg[i] ? Math.Min(j, jg[i] + Match.GORSEL_YUKSELIS * dt) : j; if (Math.Abs(j1 - jg[i]) > .12f) dikey++; jg[i] = j1; }   // PlayerView gövde yüksekliği
                    px[i] = a.x; py[i] = a.y; ph0[i] = ph;
                }
                M.events.Clear();
            }
        }
        float oran = 100f * kayan / Math.Max(1, kare);
        Console.WriteLine("ayak işi: " + kare + " kare, faz/gövde hızı farkı > 0,3 m/s %" + oran.ToString("0.0") + ", boşta↔öne adım titremesi " + titreme + ", donmada boşta/ayak işine geçiş " + donmaKayma + ", görünen gövdede kare başına > 12 cm dikey sıçrama " + dikey);
        if (oran > 3) Fail("ayak işi fazı gövde hızını izlemiyor: %" + oran.ToString("0.0"));
        if (titreme > 40) Fail("tabanda boşta↔öne adım titremesi: " + titreme);
        if (donmaKayma > 0) Fail("vuruş donmasında boşta/ayak işi klibine geçti: " + donmaKayma);
        if (dikey > 0) Fail("gövde dikeyde ışınlandı (sıçrama yayı ortasından başladı): " + dikey);
    }
    // Koşu yönü (2026-10-27, ekran/kosu; yasin build 41: "oyuncu arka arkaya koşarken garip koşuyor"). AyakIsleri faz
    // hızının BÜYÜKLÜĞÜNE bakıyordu; burada bacakları süren klibin gidiş VEKTÖRÜ (klip ekseni, Athlete.donusAyak kadar
    // dönük; faz hızı × adım boyu) gövdenin gerçek hız vektörüyle karşılaştırılır: fark yerdeki ayağın kayması. Vuruş
    // klibinde koşarken bacaklar alt katmandan (Match.AltHedef > .5 ise ayakKlip/runPh) sayılır. Ölçülenler (60 ve 120 Hz):
    //  - vektör kayma ortalaması ve > 0,3 m/s kare oranı (önce ben 2,0 m/s / %87, rakip 1,0 m/s / %75);
    //  - ters adım: bacaklar gövdenin gittiği yönün tersine adımlıyor (önce maç başına ~300 kare: hamleden geri çekilmede ileri koşu);
    //  - geri çekilme (gidiş fileden > 120°, > 2 m/s): yan dönük (|donusAyak| > 45°) pay, fileye bakıp geri geri (back_*) pay
    //    (önce %0 / %82–86);
    //  - temasta gövde dönüşü (vuruş klipleri fileye bakarak çizildi) ve dönüş hızı tavanı (Match.DON_AZAMI: tek karede dönme yok).
    // Birleşik dal incelemesi (2026-10-27 tur 2): KosuYonleri varsayılan adım boyuyla (0,99 m chassé) ölçer; oyuncak tipleri
    // kendi adımını (PlayerView.adimBoy = _clips.json adim × 1,75) ve tavanını (ayakTurMax = 3,6 × 0,99 / chassé, en çok 6)
    // taşır. En kısa adımlı tipte (kadın: chassé 0,51 m) tavan neredeyse hiç dolmamalı (dolarsa ayak kayar) ve kayma
    // varsayılanınkiyle aynı kalmalı. Adım sıklığı (adım/sn = 2 × tur/sn) rapora yazılır: tasarım sorusu (oyuncak "seğirtir").
    static void AdimTipleri()
    {
        const float dt = 1f / 60f, S = 1.75f;
        var tipler = new[] { new object[] { "varsayılan", null }, new object[] { "oyuncak kadın", new[] { .289f, .442f, .47f, .75f, .504f, .622f } } };
        double kayRef = -1, tvRef = -1;   // varsayılanda da tavan %2 kadar dolar (hızlı kros): kıyas ona göre
        foreach (var tp in tipler)
        {
            var v = (float[])tp[1]; Dictionary<string, float> d = null; float turMax = float.NaN;
            if (v != null) { d = new Dictionary<string, float> { {"chasse_r",v[0]*S},{"chasse_l",v[0]*S},{"fwd",v[1]*S},{"back_r",v[2]*S},{"back_l",v[2]*S},{"run",v[3]*S},{"kros_r",v[4]*S},{"kros_l",v[5]*S} }; turMax = Math.Max(Match.AYAK_TUR_MAX, Math.Min(6f, Match.AYAK_TUR_MAX * .99f / d["chasse_r"])); }
            float tmax = float.IsNaN(turMax) ? Match.AYAK_TUR_MAX : turMax; var tur = new List<float>(); int kare = 0, tavanda = 0; double kay = 0;
            for (int m = 0; m < 3; m++)
            {
                var M = new Match(300 + m, new MatchOptions { easy = m % 3 != 2, target = 11 }); foreach (var at in new[] { M.me, M.op }) { at.adimBoy = d; at.ayakTurMax = turMax; }
                var px = new[] { float.NaN, float.NaN }; var py = new float[2]; var ph0 = new float[2]; var c0 = new string[2]; int g = 0;
                while (!M.over && g++ < 60 * 60 * 20)
                {
                    Bot(M, dt); M.Update(dt); M.events.Clear();
                    for (int i = 0; i < 2; i++)
                    {
                        var at = i == 0 ? M.me : M.op; bool isMe = i == 0; string c; float ph; M.PickClip(at, isMe, out c, out ph);
                        float ey, ei; Match.KlipEkseni(c, out ey, out ei);
                        if (ey == 0 && ei == 0 && at.ayakKlip != null && Match.AltHedef(at, c) > .5f) { c = at.ayakKlip; ph = at.runPh; Match.KlipEkseni(c, out ey, out ei); }
                        if (!float.IsNaN(px[i]) && !M.between && M.s != null && c == c0[i] && (ey != 0 || ei != 0))
                        {
                            float vx = (at.x - px[i]) / dt, vy = (at.y - py[i]) / dt, side = isMe ? vx : -vx, fwd = isMe ? -vy : vy;
                            if (side * side + fwd * fwd < 144)
                            {
                                float dph = ph - ph0[i]; dph -= (float)Math.Floor(dph + .5f); float t = Math.Abs(dph) / dt, boy;
                                if (d == null || !d.TryGetValue(c, out boy)) boy = Match.ADIM_BOY[c];
                                double r = at.donusAyak * Math.PI / 180; float fs = (float)Math.Sin(r), fc = (float)Math.Cos(r), ax = ey * fc + ei * fs, ay = -ey * fs + ei * fc, cv = dph * boy / dt;
                                kare++; tur.Add(t); if (t >= tmax - .01f) tavanda++; kay += Math.Sqrt((side - ax * cv) * (side - ax * cv) + (fwd - ay * cv) * (fwd - ay * cv));
                            }
                        }
                        ph0[i] = ph; c0[i] = c; px[i] = at.x; py[i] = at.y;
                    }
                }
            }
            tur.Sort(); double ko = kay / Math.Max(1, kare), tv = 100.0 * tavanda / Math.Max(1, kare);
            Console.WriteLine("adım tipi " + tp[0] + ": tavan " + tmax.ToString("0.00") + " tur/sn, " + kare + " kare, tavanda %" + tv.ToString("0.0") + ", kayma ort " + ko.ToString("0.00") + " m/s, adım/sn p50 " + (2 * tur[tur.Count / 2]).ToString("0.0") + " p90 " + (2 * tur[tur.Count * 9 / 10]).ToString("0.0") + " p99 " + (2 * tur[tur.Count * 99 / 100]).ToString("0.0"));
            if (kayRef < 0) kayRef = ko; else if (ko > kayRef + .05) Fail("kısa adımlı tipte ayak kayması arttı: " + ko.ToString("0.00") + " > " + kayRef.ToString("0.00"));
            if (tvRef < 0) tvRef = tv; else if (tv > tvRef + 1) Fail("adım tavanı dolu kare %" + tv.ToString("0.0") + " > varsayılan %" + tvRef.ToString("0.0") + " + 1 (" + tp[0] + "): ayak kayar");
        }
    }
    static void KosuYonleri()
    {
        foreach (float hz in new[] { 60f, 120f })
        {
            float dt = 1f / hz; var R = new Random(7);
            int kare = 0, kay3 = 0, ters = 0, geri = 0, geriYan = 0, geriSirt = 0, donAsim = 0; double kayTop = 0; var temas = new List<float>();
            for (int m = 0; m < 6; m++)
            {
                var M = new Match(300 + m, new MatchOptions { easy = m % 3 != 2, target = 11 }); int g = 0;
                var px = new[] { float.NaN, float.NaN }; var py = new float[2]; var ph0 = new float[2]; var c0 = new string[2]; var d0 = new float[2];
                while (!M.over && g++ < (int)(hz * 60 * 30))
                {
                    if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && R.NextDouble() < .05) M.SwipeServe((float)(R.NextDouble() * 160 - 80), -200, 1.8f);
                    Reach rc; if (M.ReachInfo(out rc) && R.NextDouble() < .12) M.SwipeShot(new SwipeInput { dx = (float)(R.NextDouble() * 200 - 100), dy = -(float)(80 + R.NextDouble() * 220), speed = R.NextDouble() < .5 ? 1.2f : 2.2f, R = 40, dist = (float)(R.NextDouble() * 60), side = R.NextDouble() < .5 ? -1 : 1 });
                    M.Update(dt);
                    for (int i = 0; i < 2; i++)
                    {
                        var a = i == 0 ? M.me : M.op; bool isMe = i == 0; string c; float ph; M.PickClip(a, isMe, out c, out ph);
                        if (!Match.ADIM_BOY.ContainsKey(c) && a.ayakKlip != null && Match.AltHedef(a, c) > .5f) { c = a.ayakKlip; ph = a.runPh; }
                        bool isin = !float.IsNaN(px[i]) && Hyp(a.x - px[i], a.y - py[i]) > 12 * dt;   // servis dizilişi ışınlar: dönüş sıfırlanır
                        if (!isin && !float.IsNaN(px[i]) && (Math.Abs(a.donusAyak - d0[i]) > Match.DON_AZAMI * dt + .01f || Math.Abs(a.donusAyak - a.donus) > Match.DON_KALCA + .01f)) donAsim++;
                        float ey, ei, boy; Match.KlipEkseni(c, out ey, out ei);
                        if (!float.IsNaN(px[i]) && c == c0[i] && (ey != 0 || ei != 0) && Match.ADIM_BOY.TryGetValue(c, out boy) && !M.between && M.s != null)
                        {
                            float vx = (a.x - px[i]) / dt, vy = (a.y - py[i]) / dt, yan = isMe ? vx : -vx, ileri = isMe ? -vy : vy, v = Hyp(yan, ileri);
                            if (v < 12)
                            {
                                float dph = ph - ph0[i]; dph -= (float)Math.Floor(dph + .5f);
                                double r = a.donusAyak * Math.PI / 180; float fc = (float)Math.Cos(r), fs = (float)Math.Sin(r);
                                float ax = ey * fc + ei * fs, ay = -ey * fs + ei * fc, cv = dph * boy / dt, k = Hyp(yan - ax * cv, ileri - ay * cv);
                                kare++; kayTop += k; if (k > .3f) kay3++;
                                if (v > .6f && (ax * yan + ay * ileri) * cv < 0) ters++;
                                if (v > 2 && Math.Abs(Math.Atan2(yan, ileri)) > 120 * Math.PI / 180) { geri++; if (Math.Abs(a.donusAyak) > 45) geriYan++; if (c.StartsWith("back")) geriSirt++; }
                            }
                        }
                        px[i] = a.x; py[i] = a.y; ph0[i] = ph; c0[i] = c; d0[i] = a.donusAyak;
                    }
                    foreach (var e in M.events) if (e.kind == Ev.Hit && !(M.s != null && M.s.serve)) temas.Add(Math.Abs((e.who == "me" ? M.me : M.op).donus));
                    M.events.Clear();
                }
            }
            temas.Sort(); float t90 = temas.Count > 0 ? temas[(int)(temas.Count * .9)] : 0, ort = (float)(kayTop / Math.Max(1, kare)), o3 = 100f * kay3 / Math.Max(1, kare);
            float yanP = 100f * geriYan / Math.Max(1, geri), sirtP = 100f * geriSirt / Math.Max(1, geri);
            Console.WriteLine("koşu yönü " + hz + " Hz: " + kare + " kare, vektör kayma ort " + ort.ToString("0.00") + " m/s, > 0,3 m/s %" + o3.ToString("0.0") + ", ters adım " + ters
                + "; geri çekilme " + geri + " kare: yan dönük %" + yanP.ToString("0") + ", fileye bakıp geri geri %" + sirtP.ToString("0") + "; temasta gövde dönüşü p90 " + t90.ToString("0.0") + "°, dönüş tavanı aşımı " + donAsim);
            if (ort > .45f) Fail("koşu: bacak klibinin yönü gövdenin gidişini izlemiyor, ort. kayma " + ort.ToString("0.00") + " m/s");
            if (o3 > 30) Fail("koşu: ayak işi karelerinin %" + o3.ToString("0") + "'inde > 0,3 m/s kayma");
            if (ters > 0) Fail("koşu: ters adım (bacaklar gidişin tersine) " + ters + " kare");
            if (geri < 200) Fail("koşu: geri çekilme ölçülemedi (" + geri + " kare)");
            else { if (yanP < 70) Fail("koşu: arka sahaya yan dönmeden gidiyor (yan dönük %" + yanP.ToString("0") + ")"); if (sirtP > 10) Fail("koşu: arka sahaya fileye bakıp geri geri (%" + sirtP.ToString("0") + ")"); }
            if (t90 > 5) Fail("koşu: temasta gövde dönük (p90 " + t90.ToString("0.0") + "°)");
            if (donAsim > 0) Fail("koşu: dönüş hızı/kalça ayrışması tavanı aşıldı " + donAsim);
        }
    }
    // 2026-11-22 (yasin: "nereye yapıldıysa vuruş o directiona aksiyon almalı"): kort yönü (SwipeInput.kortVar) verilince
    // hedef vuruş noktasından parmak yönündedir. Kenardan dümdüz ileri = çizgi boyu (tx ≈ hx), sağa eğik = hx'in sağı;
    // uç sapma eski aralıkta (MID ± 3,12); kort yönü yoksa eski ekran oranı (bot ve testler değişmez); blok eski yönünde.
    static void KortYonu()
    {
        Func<float, SwipeInput, ShotPlanR> plan = (hx, sw) =>
        {
            var M = new Match(1, new MatchOptions { easy = false });
            M.s = new Shuttle { x = hx, y = Court.L - 2f, z = 2.5f, vy = 3, vz = -2, from = "op" }; M.me.x = hx; M.me.y = Court.L - 2f;
            return M.ShotPlan(sw, new Reach(), true);
        };
        float sol = Court.SL + .4f;
        var duz = plan(sol, new SwipeInput { dx = 0, dy = -200, speed = 1.2f, R = 40, kortVar = true, kortR = 0 });
        if (Math.Abs(duz.tx - sol) > .01f) Fail("kort yönü: kenardan dümdüz clear çizgi boyu gitmedi (tx " + duz.tx + ")");
        var eski = plan(sol, new SwipeInput { dx = 0, dy = -200, speed = 1.2f, R = 40 });
        if (Math.Abs(eski.tx - Court.MID) > .01f) Fail("kort yönü yokken eski ekran oranı bozuldu (tx " + eski.tx + ")");
        var sag = plan(sol, new SwipeInput { dx = 60, dy = -200, speed = 2.2f, R = 40, kortVar = true, kortR = .15f });
        if (sag.tx <= sol + .3f) Fail("kort yönü: sağa eğik smaç sağa gitmedi (tx " + sag.tx + ")");
        var uc = plan(Court.MID, new SwipeInput { dx = 300, dy = -100, speed = 1.2f, R = 40, kortVar = true, kortR = 5 });
        if (uc.tx > Court.MID + 3.12f + .001f) Fail("kort yönü: uç sapma eski aralığı aştı (tx " + uc.tx + ")");
        Console.WriteLine("kort yönü: düz " + duz.tx.ToString("0.00") + " (hx " + sol.ToString("0.00") + "), eğik smaç " + sag.tx.ToString("0.00") + ", uç " + uc.tx.ToString("0.00"));
    }

    // Vuruş tutarlılığı (2026-10-27, ekran/kosu; yasin "animasyon tutarsızlıklarını gözden geçir ... backhand ve forehand
    // smaç, drive, net drop clear"). Bot maçlarında gösterilen hazırlık klibi kare kare izlenir:
    //  - hazırlıkta el değişimi (forehand ↔ backhand pozu, raket bir yandan öbürüne): önce bende 265, rakipte 286 / ~1100 temas;
    //  - hazırlıktan temasa el değişimi; hamle hazırlığından ayakta alçak vuruşa dönüş (rakipte önce lunge→low 163);
    //  - temasta taraf: forehand klibi top belirgin solda (alçakta > 0,25 m, üstte > 0,6 m) / backhand top sağda;
    //  - rakibin alçak vuruşlarında forehand payı (önce %11: HitSide işaret hatası, Match rakip koşusu);
    //  - her vuruş × taraf klibi en az bir kez görülür (ekran turu şeritleri bunları gösterir).
    // Servis duruşu (2026-12-26): servisçi çapraz kutuya, karşılayan servisçiye dönük; iki kutu ayna, solakta raket yanına göre ters; top çıkınca fileye.
    // 2026-12-27: ölçülen açı figürün gördüğü TOPLAM (klibin kendi dönüklüğü + servisDon): sağ kutuda klip aynı yana baktığından toplam 43°'yi buluyordu.
    static void ServisDonusuDene()
    {
        foreach (var solak in new[] { false, true }) foreach (var kim in new[] { "me", "op" }) foreach (var klip in new[] { "serve_bh", "serve_flick", "serve", "serve_gec" })
        {
            var a = new float[2]; float kd = klip == "serve_bh" || klip == "serve_flick" ? VurusSecim.SERVIS_BH : VurusSecim.SERVIS_FH;
            for (int cift = 0; cift < 2; cift++)
            {
                var M = new Match(5 + cift, new MatchOptions { easy = true, target = 11, solak = solak }); M.server = kim; M.sc[kim == "me" ? 0 : 1] = cift;
                typeof(Match).GetMethod("SetupServe", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(M, null);
                var o = kim == "me" ? M.me : M.op; var r = kim == "me" ? M.op : M.me; o.svClip = klip; a[cift] = o.servisHedef; float top = o.servisDon + kd, yan = kim == "me" ? o.el : -o.el;
                float hedef = (M.serveBox.x0 + M.serveBox.x1) / 2 - o.x, yer = (float)(Math.Atan2(hedef * yan, Math.Abs((M.serveBox.y0 + M.serveBox.y1) / 2 - o.y)) * 180 / Math.PI);
                if (top * yer <= 0 || Math.Abs(top) < 9 || Math.Abs(top) > Math.Abs(yer) + 3) Fail("servis: " + kim + " " + klip + " çapraz kutuya dönük değil " + top + " / " + yer);
                if (Math.Abs(r.servisDon) < 12 || Math.Abs(r.servisDon) > VurusSecim.SERVIS_DON_MAX) Fail("servis: karşılayan servisçiye dönük değil " + r.servisDon);
                for (int i = 0; i < 40; i++) M.Update(1 / 60f);
                if (M.s == null && Math.Abs(o.donus - o.servisDon) > 3) Fail("servis: gövde dönmedi " + o.donus + "/" + o.servisDon);
            }
            if (Math.Abs(a[0] + a[1]) > .5f) Fail("servis: iki kutu ayna değil " + a[0] + "/" + a[1]);
        }
    }

    static void VurusTutarliligi()
    {
        const float dt = 1f / 60; var R = new Random(7); var gor = new HashSet<string>();
        int[] temas = new int[2], elDeg = new int[2], temasEl = new int[2], hamleDus = new int[2], tarafYanlis = new int[2]; int opAlt = 0, opAltFh = 0;
        // Kapsama (2026-12-13): ölçümler ilk 8 maçtan; klip kapsaması gerekirse 24 maça kadar sürer. rth dar bir geometrik
        // pencere (baş üstü, sol omuz -0,6..-RTH_ERIS): eski çekirdekte de 8 maçta yalnız 1 kez görülüyordu, file önü lobu
        // (ML raporu düzeltmesi) dağılımı kaydırınca 8 maçta 0'a düştü, 24 maçta 2. Ölçüt gevşemedi, örneklem büyüdü.
        var gerek = new[] { "smash", "clear", "drop", "jump", "bh_arka_clear", "bh_arka_smash", "rth", "drive", "bh_drive", "bh_arka_drive", "kill", "bh_kill", "low", "bh_low", "net", "lunge", "bh_lunge", "bh_arka_drop", "bh_net", "net_spin", "block_govde" };   // 2026-12-18: arka saha backhand klipleri (bh_over/bh_drop yalnız klipsiz modelde)
        int[] olcum = null; int govdeDrive = 0;
        for (int m = 0; m < 24; m++)
        {
            if (m == 8) { olcum = new[] { temas[0], temas[1], elDeg[0], elDeg[1], temasEl[0], temasEl[1], hamleDus[0], hamleDus[1], tarafYanlis[0], tarafYanlis[1], opAlt, opAltFh }; }
            if (m >= 8 && gerek.All(k => gor.Contains(k))) break;   // 2026-12-14: bh_drop da beklenir (eskiden döngü onsuz bitip sonra Fail veriyordu)
            var M = new Match(300 + m, new MatchOptions { easy = m % 3 != 2, target = 11 }); int g = 0; var son = new string[2]; var sonPrep = new string[2];
            while (!M.over && g++ < 60 * 60 * 30)
            {
                if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && R.NextDouble() < .05) { double u = R.NextDouble(); if (u < .45) M.SwipeServe((float)(R.NextDouble() * 80 - 40), -60, .6f); else M.SwipeServe((float)(R.NextDouble() * 160 - 80), -200, 1.8f); }
                Reach rc; if (M.ReachInfo(out rc) && R.NextDouble() < .12) { double k = R.NextDouble(); M.SwipeShot(new SwipeInput { dx = (float)(R.NextDouble() * 200 - 100), dy = R.NextDouble() < .08 ? 120 : -(float)(80 + R.NextDouble() * 220), speed = k < .2 ? .5f : k < .65 ? 1.2f : 2.2f, R = 40, dist = (float)(R.NextDouble() * 60), side = R.NextDouble() < .5 ? -1 : 1 }); }
                M.Update(dt);
                for (int i = 0; i < 2; i++)
                {
                    var a = i == 0 ? M.me : M.op; string c; float ph; M.PickClip(a, i == 0, out c, out ph);
                    bool prep = a.sw <= 0 && a.svAnim == null && a.prepA > .08f && a.prepClip != null && Match.CLIP_HIT.ContainsKey(c) && !c.StartsWith("serve");
                    if (prep && son[i] != null && son[i] != c) { if (son[i].StartsWith("bh_") != c.StartsWith("bh_")) elDeg[i]++; if ((son[i] == "lunge" && c == "low") || (son[i] == "bh_lunge" && c == "bh_low")) hamleDus[i]++; }
                    if (prep) sonPrep[i] = c; son[i] = prep ? c : a.sw > 0 ? son[i] : null;
                }
                foreach (var e in M.events)
                {
                    if (e.kind != Ev.Hit || e.serve) continue; int i = e.who == "me" ? 0 : 1; var a = i == 0 ? M.me : M.op; string c = a.clip; temas[i]++; gor.Add(c);
                    if (a.hamleGor && Match.HAMLE.ContainsKey(c)) gor.Add(Match.HAMLE[c]);
                    bool bh = c.StartsWith("bh_"); float yan = (a.tmX - a.x) * (i == 0 ? 1 : -1);
                    // rth (round-the-head, 2026-11-05): baş üstünde sol omuz tarafı bilerek forehand dışı; RTH_ERIS (+.25 tolerans) içinde doğru taraf.
                    // block/block_govde (2026-12-26, Core/VurusSecim): gövdeye gelen top göğüs önünde, iki yana GOVDE_SERT + HIS kadar; drive gövdeye gelen topta oynamaz.
                    if (c == "drive" && yan < VurusSecim.GOVDE - VurusSecim.HIS - .01f) govdeDrive++;
                    if (c == "block" || c == "block_govde" ? yan < -(VurusSecim.GOVDE_SERT + VurusSecim.HIS + .01f) : c == "rth" ? (yan > .1f || yan < -Match.RTH_ERIS - .25f) : (!bh && yan < -(a.tmZ > 1.95f ? .6f : .25f) || bh && yan > .1f)) tarafYanlis[i]++;
                    if (sonPrep[i] != null && sonPrep[i].StartsWith("bh_") != bh) temasEl[i]++; sonPrep[i] = null;
                    if (i == 1 && (c == "low" || c == "bh_low" || c == "net" || c == "bh_net" || c == "net_spin" || c == "net_spin_sag" || c == "bh_net_spin" || c == "bh_net_spin_sol" || c == "net_capraz" || c == "bh_net_capraz" || c == "bh_drive" || c == "drive")) { opAlt++; if (!bh) opAltFh++; }
                }
                M.events.Clear();
            }
        }
        Console.WriteLine("vuruş tutarlılığı: temas ben/rakip " + temas[0] + "/" + temas[1] + ", hazırlıkta el değişimi " + elDeg[0] + "/" + elDeg[1] + ", hazırlık→temas el değişimi " + temasEl[0] + "/" + temasEl[1]
            + ", hamleden ayakta vuruşa dönüş " + hamleDus[0] + "/" + hamleDus[1] + ", temasta yanlış taraf " + tarafYanlis[0] + "/" + tarafYanlis[1] + ", rakip alçak vuruşta forehand %" + (100f * opAltFh / Math.Max(1, opAlt)).ToString("0"));
        if (govdeDrive > 0) Fail("vuruş: gövdeye gelen topta forehand drive " + govdeDrive);
        ServisDonusuDene();
        for (int i = 0; i < 2; i++)
        {
            if (elDeg[i] > temas[i] / 12) Fail("vuruş: hazırlıkta forehand↔backhand atlıyor " + elDeg[i] + "/" + temas[i]);
            if (temasEl[i] > temas[i] / 20) Fail("vuruş: hazırlıktan temasa el değişiyor " + temasEl[i] + "/" + temas[i]);
            if (tarafYanlis[i] > 0) Fail("vuruş: temasta top öbür yanda " + tarafYanlis[i]);
        }
        if (hamleDus[1] > temas[1] / 10) Fail("vuruş: rakip hamle hazırlığından ayakta vuruşa dönüyor " + hamleDus[1]);
        if (opAltFh * 2 < opAlt) Fail("vuruş: rakip alçak vuruşların çoğunu backhand vuruyor (%" + (100f * opAltFh / Math.Max(1, opAlt)).ToString("0") + ")");
        foreach (var need in gerek)
            if (!gor.Contains(need)) Fail("vuruş: hiç görülmeyen vuruş klibi " + need);
    }

    // Yüksek top kadrajı (2026-10-27, yasin build 41: "Top yükseldiğinde kadrajdan çıkıyor"; Core/Kadraj). Bot maçlarının
    // uçuşlarını (60 Hz) her kamera açısında ve ekranda izdüşürür: top skor kutusunun altındaki sınırın üstünde mi (skor
    // bandı) ya da ekranın dışında mı; yüksek uçuşların (tepe > 5 m) tepesi görünüyor mu. Önce = takip yok (build 41),
    // sonra = Kadraj.Takip; hareketi azaltta takip yok, kalan kareler ekran dışı işaretiyle gösterilir (sayılır).
    // Takibin bedeli de ölçülür: yakın dip çizginin 0,8 m gerisi smaç çubuğunun altına kaç kare iner, en çok kaç px;
    // eğimin en büyük açısal hızı (°/s).
    static void Kadrajlar()
    {
        const float dt = 1f / 60f; var kareler = new List<Shuttle>(); var saatler = new List<float>(); benler = new List<float[]>();
        for (int m = 0; m < 8; m++)
        {
            var M = new Match(700 + m, new MatchOptions { easy = m % 3 != 2, target = 11, stil = m % 4 == 3 ? Match.KariyerRakip(6 + m) : null }); int g = 0;
            while (!M.over && g++ < 60 * 60 * 20)
            {
                Bot(M, dt); M.Update(dt); M.events.Clear();
                kareler.Add(M.s == null ? null : M.s.Clone()); saatler.Add(M.clock); benler.Add(new[] { M.me.x, M.me.y });
            }
        }
        // ekranlar: ad, pt genişlik/yükseklik, güvenli alan üst/alt (pt). CI = EkranTuru penceresi (güvenli alan tam ekran).
        var ekr = new[] {
            new object[] { "CI 390x845", 390f, 845f, 0f, 0f }, new object[] { "CI SE 375x667", 375f, 667f, 0f, 0f },
            new object[] { "iPhone 390x844", 390f, 844f, 47f, 34f }, new object[] { "SE 375x667", 375f, 667f, 20f, 0f },
            new object[] { "Pro Max 430x932", 430f, 932f, 59f, 34f }, new object[] { "iPad 820x1180", 820f, 1180f, 24f, 20f },
            new object[] { "iPad 4:3 768x1024", 768f, 1024f, 20f, 0f } };
        string[] ac = { "Yayın", "Alçak", "Üstten" };
        int ucusKare = 0; foreach (var s in kareler) if (s != null && !s.dead) ucusKare++;
        // uçuşun gerçekten ulaştığı tepe (tahmin edilen değil: yükselirken karşılanan top tepesine varmaz)
        var tepe = new Dictionary<object, float>(); foreach (var s in kareler) if (s != null && !s.dead && s.landPred != null) { float z; tepe.TryGetValue(s.landPred, out z); tepe[s.landPred] = Math.Max(z, s.z); }
        int yuksekN = tepe.Values.Count(z => z > 5); tepeler = tepe;
        Console.WriteLine("kadraj: " + kareler.Count + " kare, uçuşta " + ucusKare + ", yüksek uçuş (tepe > 5 m) " + yuksekN);
        foreach (var e in ekr)
            for (int ki = 0; ki < 3; ki++)
            {
                float W = (float)e[1], H = (float)e[2], su = (float)e[3], sa = (float)e[4];
                var c = Kadraj.Coz(W, H, 0, sa, W, H - su - sa, ki);
                var r0 = KadrajSay(c, kareler, saatler, false); var r1 = KadrajSay(c, kareler, saatler, true);
                Console.WriteLine("kadraj " + ((string)e[0]).PadRight(18) + ac[ki].PadRight(7) + " önce: bant " + Yuzde(r0[0], ucusKare) + " dışarı " + Yuzde(r0[1], ucusKare) + " tepe görünmez " + r0[2] + "/" + yuksekN
                    + " · sonra: bant " + Yuzde(r1[0], ucusKare) + " dışarı " + Yuzde(r1[1], ucusKare) + " tepe görünmez " + r1[2] + "/" + yuksekN + " (işaretle ya da yandan " + r1[6] + ")"
                    + " · eğim en çok " + r1[3].ToString("0.0") + "° (tavan " + c.egimAzami.ToString("0.0") + "), görüş ×" + r1[9].ToString("0.00") + ", hız en çok " + r1[4].ToString("0") + "°/s (p99 " + r1[8].ToString("0") + "), ayaklar çubuk altında " + Yuzde(r0[5], kareler.Count) + " → " + Yuzde(r1[5], kareler.Count) + " en çok " + r0[7].ToString("0") + " → " + r1[7].ToString("0") + " px");
                if (r1[0] + r1[1] > r0[0] + r0[1]) Fail("kadraj takibi topu daha çok dışarıda bırakıyor: " + e[0] + " " + ac[ki]);
                if (r1[4] > Kadraj.HIZ_AZAMI + .5f) Fail("kadraj eğimi çok hızlı: " + r1[4] + "°/s " + e[0] + " " + ac[ki]);
                if (r1[3] > c.egimAzami + 1e-3f || r1[9] > Kadraj.GENIS_AZAMI + 1e-3f) Fail("kadraj eğimi tavanı aştı: " + r1[3]);
                if (r1[6] < r1[2]) Fail("tepesi görünmeyen uçuşta işaret yok: " + e[0] + " " + ac[ki]);
            }
        // EkranTuru kadraj_tepe_* kareleriyle aynı uçuş (clear ve aynası), tepe anında: CI turunun beklenen sayıları
        foreach (var e in new[] { new[] { 390f, 845 }, new[] { 375f, 667 }, new[] { 430f, 932 } })
            for (int ki = 0; ki < 3; ki++)
                foreach (bool ben in new[] { true, false })
                {
                    var c = Kadraj.Coz(e[0], e[1], 0, 0, e[0], e[1], ki); var M = new Match(1, new MatchOptions { easy = true, target = 11 }); float L = Court.L;
                    M.s = new Shuttle { x = Court.MID, y = L - 1f, z = 2.55f, vy = 3, vz = -2, from = "op" }; M.me.x = Court.MID - .4f; M.me.y = L - 1f;
                    var P = M.ShotPlan(new SwipeInput { dy = -150, speed = 1.2f, R = 40 }, new Reach(), true); M.s = null;
                    float hx = P.hx, hy = ben ? P.hy : L - P.hy, ty = ben ? Court.NET - P.d : Court.NET + P.d, tx = ben ? P.tx : 2 * Court.MID - P.tx, vx, vy, vz;
                    if (!ben) hx = 2 * Court.MID - hx;
                    Shuttle.Aim(hx, hy, P.hz, tx, ty, P.byAngle, P.val, out vx, out vy, out vz);
                    typeof(Match).GetMethod("StartFlight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(M, new object[] { ben ? "me" : "op", vx, vy, vz, hx, hy, P.hz, false, "clear", false, "good", false });
                    var T = new Kadraj.Takip(); float eg = 0; int g = 0;
                    while (M.s != null && M.s.vz > 0 && g++ < 600) { M.Update(1f / 60); M.events.Clear(); eg = T.Egim(c, M.s, M.clock, false); }
                    if (M.s == null) { Fail("kadraj tepe uçuşu kurulamadı"); continue; }
                    float sx0, sy0, sx1, sy1; Kadraj.Izdus(c, 0, M.s.x, M.s.y, M.s.z, out sx0, out sy0); Kadraj.Izdus(c, eg, M.s.x, M.s.y, M.s.z, out sx1, out sy1);
                    Console.WriteLine("kadraj_tepe " + (ben ? "ben " : "rakip ") + e[0] + "x" + e[1] + " " + ac[ki] + ": z " + M.s.z.ToString("0.00") + " y " + M.s.y.ToString("0.0") + " · ekran y önce " + sy0.ToString("0") + " sonra " + sy1.ToString("0") + " (üst sınır " + c.ustPx.ToString("0") + ") eğim " + eg.ToString("0.0") + "° görüş ×" + Kadraj.Genis(c, eg).ToString("0.00"));
                }
        // hareketi azalt: eğim her zaman 0
        { var c = Kadraj.Coz(390, 844, 0, 34, 390, 844 - 81, 0); var T = new Kadraj.Takip(); float en = 0; for (int i = 0; i < kareler.Count; i++) en = Math.Max(en, T.Egim(c, kareler[i], saatler[i], true)); if (en != 0) Fail("hareketi azaltta kamera eğildi: " + en); }
        // durumsuzluk: aynı uçuş iki ayrı takipte (biri ortadan başlar) aynı eğimi verir
        {
            var c = Kadraj.Coz(390, 845, 0, 0, 390, 845, 0); var A = new Kadraj.Takip(); var B = new Kadraj.Takip(); int fark = 0;
            int bas = kareler.Count / 3; for (int i = 0; i < kareler.Count; i++) { float a = A.Egim(c, kareler[i], saatler[i], false); if (i < bas) continue; float b = B.Egim(c, kareler[i], saatler[i], false); if (i > bas + 300 && Math.Abs(a - b) > 1e-4f) fark++; }
            if (fark > 0) Fail("kadraj eğimi geçmişe bağlı: " + fark + " kare");
        }
    }
    static Dictionary<object, float> tepeler; static List<float[]> benler;
    static string Yuzde(float n, int t) { return (100f * n / Math.Max(1, t)).ToString("0.0") + "%"; }
    // [0] skor bandında (sınırın üstü, ekran içi) kare, [1] ekran dışı kare, [2] tepesi skor kutusunun altında görünmeyen yüksek uçuş,
    // [3] en büyük eğim, [4] en büyük açısal hız (°/s; [8] p99), [5] oyuncunun ayakları smaç çubuğunun altında kare, [9] görüş çarpanı, [6] tepesi görünmezken işaret çıkan uçuş, [7] en çok px
    static float[] KadrajSay(Kadraj.Kamera c, List<Shuttle> kareler, List<float> saatler, bool takip)
    {
        var T = new Kadraj.Takip(); var r = new float[10]; var hizlar = new List<float>(); float onceE = 0; object son = null; bool yuksek = false, gorundu = false, isaret = false; float ap = 0;
        bool yanDisari = false;   // tepesi yalnız yandan dışarıda (kort dışına giden geniş vuruş): üst kenar işareti onu göstermez
        Action kapat = () => { if (yuksek && !gorundu) { r[2]++; if (isaret || yanDisari) r[6]++; } };
        for (int i = 0; i < kareler.Count; i++)
        {
            var s = kareler[i]; float e = takip ? T.Egim(c, s, saatler[i], false) : 0;
            if (i > 0) { float v = Math.Abs(e - onceE) * 60; r[4] = Math.Max(r[4], v); if (v > .01f) hizlar.Add(v); } onceE = e; r[3] = Math.Max(r[3], e);
            float yx, yy; if (Kadraj.Izdus(c, e, benler[i][0], benler[i][1], 0, out yx, out yy) && yy > c.altPx + .5f) { r[5]++; r[7] = Math.Max(r[7], yy - c.altPx); }   // oyuncunun ayakları smaç çubuğunun altında
            r[9] = Math.Max(r[9], Kadraj.Genis(c, e));
            object u = s != null ? (object)s.landPred : null;
            if (!ReferenceEquals(u, son)) { kapat(); son = u; yanDisari = false; gorundu = false; isaret = false; ap = 0; if (u != null) tepeler.TryGetValue(u, out ap); yuksek = ap > 5; }
            if (s == null || s.dead) continue;
            float sx, sy; bool on = Kadraj.Izdus(c, e, s.x, s.y, s.z, out sx, out sy);
            bool disari = !on || sy < 0 || sy > c.H || sx < 0 || sx > c.W, bant = !disari && sy < c.ustPx;
            if (disari) r[1]++; else if (bant) r[0]++;
            float ix, ia;
            if (yuksek && s.z > ap - .3f && !disari && !bant) gorundu = true;   // tepe çevresinde (son 30 cm) görünür bir kare
            if (yuksek && s.z > ap - .3f && on && sy >= c.ustPx && (sx < 0 || sx > c.W)) yanDisari = true;
            if (yuksek && s.z > ap - .3f && (disari || bant) && Kadraj.Isaret(c, e, s, out ix, out ia) && ia > .5f) isaret = true;
        }
        kapat(); hizlar.Sort(); r[8] = hizlar.Count > 0 ? hizlar[(int)(hizlar.Count * .99f)] : 0; return r;
    }
    // ---- ekran/file (2026-10-27, yasin "file de standartlarda olmalı bant kısmı daha sert ama file hareketli olacak") ----
    // BWF Law 1 ölçüleri (en 6,1, derinlik 0,76, bant 75 mm, göz 15–20 mm, orta 1,524, direk 1,55, sarkma pürüzsüz, uçlar
    // direkte); standart ağ teması (50 m/s smaç, 1,0 m): ağ görünür şişer, dalga 1,1 m öteye varır, bant ağın ≤ %3'ü kadar
    // oynar ve ağ bandın altında bandla birlikte (yırtılma yok), durulma ve uyku süresi, uyuyan dizi sıfır; bant teması:
    // bant küçük, hızlı (en az iki işaret değişimi) ve çabuk söner; hıza göre büyüklük; kural bölgeleri bant yüksekliğiyle
    // tutarlı (ortada ve direğe yakın); Hareketi azalt yalnız genliği ×0,35 yapar; belirlenimci; Advance ayırma yapmaz.
    class FileIz { public float agTepe, bantTepe, yirtik, uzakTepe, uzakT = -1, merkezT = -1, merkezTepe, durul = -1, bantDurul = -1, uyku = -1, iz; public int isaret; public Shuttle s; public Match M; public float[] a1; }
    static FileIz FileVur(float x, float z, float hiz, bool sakin, float uzakDx = 1.1f)
    {
        var M = new Match(1, new MatchOptions { easy = false, target = 21, reduce = sakin });
        var s = new Shuttle { x = x, y = Court.NET + .3f, z = z, vy = -hiz, from = "me", type = "smash", kd = Shuttle.KD };
        s.landPred = Shuttle.Simulate(s.x, s.y, s.z, s.vx, s.vy, s.vz, true, s.kd); s.netPred = null; M.s = s;
        var r = new FileIz { s = s, M = M }; float t = 0, tHit = -1, onceki = 0; const float h = 1 / 240f;
        for (int f = 0; f < 240 * 6; f++)
        {
            if (M.s != null && !M.s.dead) M.Update(h); else M.net.Advance(h);
            t += h; if (tHit < 0 && M.net.active) tHit = t; if (tHit < 0) continue;
            float ag = 0, bant = 0;
            for (int i = 0; i <= 64; i++)
            {
                float xx = i / 64f * Court.CW, top = Court.NetLimit(xx), alt = top - Court.BANT, b = M.net.BantAt(xx); bant = Math.Max(bant, Math.Abs(b));
                r.yirtik = Math.Max(r.yirtik, Math.Abs(M.net.Gorunen(xx, alt) - b));
                float sut = 0; for (int j = 0; j < 12; j++) sut = Math.Max(sut, Math.Abs(M.net.Gorunen(xx, alt - (Court.AG_DERIN - Court.BANT) * (j + .5f) / 12))); ag = Math.Max(ag, sut);
            }
            Func<float, float> sutun = xx => { float m = 0, alt = Court.NetLimit(xx) - Court.BANT; for (int j = 0; j < 12; j++) m = Math.Max(m, Math.Abs(M.net.Gorunen(xx, alt - (Court.AG_DERIN - Court.BANT) * (j + .5f) / 12))); return m; };
            float mz = sutun(x), uz = sutun(x + uzakDx);
            if (mz > r.merkezTepe) { r.merkezTepe = mz; r.merkezT = t - tHit; }
            if (uz > r.uzakTepe) { r.uzakTepe = uz; r.uzakT = t - tHit; }
            float bc = M.net.BantAt(x); if (Math.Abs(bc) > 2e-4f) { if (onceki != 0 && Math.Sign(bc) != Math.Sign(onceki) && t - tHit < .35f) r.isaret++; onceki = bc; }
            r.agTepe = Math.Max(r.agTepe, ag); r.bantTepe = Math.Max(r.bantTepe, bant);
            if (ag > .001f) r.durul = -1; else if (r.durul < 0) r.durul = t - tHit;
            if (bant > .0005f) r.bantDurul = -1; else if (r.bantDurul < 0) r.bantDurul = t - tHit;
            if (M.net.active || M.net.glow > 0) r.uyku = -1; else if (r.uyku < 0) r.uyku = t - tHit;
            if (Math.Abs(t - tHit - .3f) < h / 2) r.a1 = (float[])M.net.a.Clone();
        }
        foreach (var v in M.net.a) r.iz += Math.Abs(v); foreach (var v in M.net.ta) r.iz += Math.Abs(v);
        return r;
    }
    // 2026-12-18 (yasin: "kural standartı ne şekilde ise öyle olmalı"): çizgiler BWF Law 1.1'deki ölçülerde. Ölçüler dış kenara.
    static void KortCizgileri()
    {
        var c = Court.Cizgiler(); if (c.Length != 12) { Fail("kort çizgi sayısı 12 değil: " + c.Length); return; }
        Func<float, float, bool> E = (a, b) => Math.Abs(a - b) < 1e-4f;
        foreach (var r in c) { float en = Math.Min(r[2] - r[0], r[3] - r[1]); if (!E(en, .04f)) Fail("çizgi 40 mm değil: " + en); if (r[0] < -1e-5f || r[1] < -1e-5f || r[2] > Court.CW + 1e-5f || r[3] > Court.L + 1e-5f) Fail("çizgi kortun dışına taşıyor"); }
        if (!E(c[1][3] - c[0][1], 13.4f) || !E(c[3][2] - c[2][0], 6.1f)) Fail("kort dış ölçüsü 13,40 × 6,10 değil");
        if (!E(c[5][2] - c[4][0], 5.18f)) Fail("tekler eni 5,18 değil: " + (c[5][2] - c[4][0]));
        if (!E(Court.NET - c[6][3], 1.98f) || !E(c[7][1] - Court.NET, 1.98f)) Fail("kısa servis fileden 1,98 değil");
        if (!E(c[8][1], .76f) || !E(Court.L - c[9][3], .76f) || !E(c[8][1] - c[0][3], .72f)) Fail("çiftler uzun servis 0,76 (arada 0,72) değil");
        if (!E(c[9][3] - c[7][1], 3.96f)) Fail("çiftler servis karesi boyu 3,96 değil: " + (c[9][3] - c[7][1]));
        if (!E(c[11][1], c[7][1]) || !E(c[11][3], Court.L) || !E((c[11][0] + c[11][2]) / 2, Court.MID)) Fail("orta çizgi kısa servisten arka sınıra, ortadan değil");
        if (!E(c[11][2] - c[4][0], 2.59f + .02f)) Fail("tekler servis karesi eni 2,59 (+2 cm orta payı) değil");
        Console.WriteLine("kort çizgileri: 13,40 × 6,10, tekler 5,18, kısa servis 1,98, çift uzun servis 0,76, servis karesi 3,96, çizgi 40 mm");
    }

    static void FileStandart()
    {
        // ölçüler (BWF Law 1.2–1.5)
        if (Court.CW != 6.1f || Court.NETH != 1.524f || Court.NETP != 1.55f || Court.BANT != .075f || Court.AG_DERIN != .76f) Fail("file ölçüleri BWF değil");
        if (Court.AG_GOZ < .015f || Court.AG_GOZ > .020f) Fail("ağ gözü 15–20 mm değil: " + Court.AG_GOZ);
        float orta = Court.NetLimit(Court.MID), d0 = Court.NetLimit(0), d1 = Court.NetLimit(Court.CW), kirik = Math.Abs(Court.NetLimit(Court.MID + .1f) - orta);
        if (Math.Abs(orta - 1.524f) > 1e-4f || Math.Abs(d0 - 1.55f) > 1e-4f || Math.Abs(d1 - 1.55f) > 1e-4f) Fail("file yüksekliği: orta " + orta + " direk " + d0 + "/" + d1);
        if (kirik > 1e-4f) Fail("file ortada kırık (sarkma V): 10 cm'de " + kirik * 1000 + " mm");
        for (float x = Court.MID; x < Court.CW; x += .05f) if (Court.NetLimit(x + .05f) < Court.NetLimit(x) - 1e-6f) Fail("file sarkması tek yönlü değil @" + x);
        if (NetWave.Kolon(0) != 0 || NetWave.Kolon(Court.CW) != NetWave.N - 1) Fail("file uçları direkte değil");
        Console.WriteLine("file ölçü: en " + Court.CW + " m, orta " + orta.ToString("0.000") + " direk " + d0.ToString("0.000") + " sarkma " + ((d0 - orta) * 1000).ToString("0") + " mm (çeyrekte " + Court.NetLimit(Court.MID / 2).ToString("0.0000") + "), derinlik " + Court.AG_DERIN + ", bant " + Court.BANT * 1000 + " mm, göz " + Court.AG_GOZ * 1000 + " mm");
        // standart ağ teması
        var S = FileVur(Court.MID, 1.0f, 50, false);
        Console.WriteLine("file standart (smaç 50 m/s ağa): ağ " + (S.agTepe * 100).ToString("0.0") + " cm, bant " + (S.bantTepe * 1000).ToString("0.0") + " mm, oran " + (S.bantTepe / S.agTepe).ToString("0.000") + ", ağ-bant yırtık " + (S.yirtik * 1000).ToString("0.0") + " mm, 1,1 m öte " + (S.uzakTepe * 100).ToString("0.0") + " cm @" + S.uzakT.ToString("0.00") + " s (merkez @" + S.merkezT.ToString("0.00") + "), durulma " + S.durul.ToString("0.00") + " s, uyku " + S.uyku.ToString("0.00") + " s");
        if (!S.s.netHit || S.s.netCord || S.s.altindan) Fail("standart smaç ağa değmedi");
        if (S.agTepe < .15f || S.agTepe > .35f) Fail("ağ şişkinliği " + S.agTepe);
        if (S.bantTepe < .001f || S.bantTepe > .03f * S.agTepe) Fail("bant/ağ oranı: bant " + S.bantTepe + " ağ " + S.agTepe);
        if (S.yirtik > .001f) Fail("ağ bandın altından ayrılıyor: " + S.yirtik);
        if (S.uzakTepe < .15f * S.merkezTepe || S.uzakT < S.merkezT + .2f) Fail("dalga yayılmıyor: " + S.uzakTepe + " @" + S.uzakT);
        if (S.durul < 0 || S.durul > 3f) Fail("ağ durulmuyor: " + S.durul);
        if (S.uyku < 0 || S.uyku > 4f) Fail("file uyumuyor: " + S.uyku);
        if (S.M.net.active || S.iz != 0 || S.M.net.lo <= S.M.net.hi) Fail("uyuyan file düz değil: " + S.iz);
        // bant teması (lim − 4 cm, 20 m/s)
        var B = FileVur(Court.MID, Court.NetLimit(Court.MID) - .04f, 20, false);
        Console.WriteLine("file bant (20 m/s, bandın 4 cm altı): bant " + (B.bantTepe * 1000).ToString("0.0") + " mm, ağ " + (B.agTepe * 100).ToString("0.0") + " cm, ilk 0,35 sn işaret değişimi " + B.isaret + ", bant durulma " + B.bantDurul.ToString("0.00") + " s, uyku " + B.uyku.ToString("0.00") + " s");
        if (!B.s.netHit || B.s.agda || B.s.netCord || B.s.y < Court.NET) Fail("bant teması bant sekmesi değil");
        if (B.bantTepe < .003f || B.bantTepe > .012f) Fail("bant genliği " + B.bantTepe);
        if (B.isaret < 2) Fail("bant hızlı titremiyor: " + B.isaret);
        if (B.bantDurul < 0 || B.bantDurul > .4f) Fail("bant çabuk sönmüyor: " + B.bantDurul);
        if (B.agTepe > .03f) Fail("bant teması ağı çok oynatıyor: " + B.agTepe);
        // hıza göre
        var D = FileVur(Court.MID, 1.0f, 6, false);
        if (!(D.agTepe > .02f && D.agTepe < .6f * S.agTepe)) Fail("ağ şişkinliği hıza göre değil: drop " + D.agTepe + " smaç " + S.agTepe);
        // kural bölgeleri bant yüksekliğiyle tutarlı (ortada ve direğe yakın)
        foreach (float x in new[] { .5f, Court.MID, Court.CW - .5f })
        {
            float lim = Court.NetLimit(x);
            var k1 = FileVur(x, lim + .02f, 20, false).s; if (k1.netHit || k1.netCord) Fail("bandın 2 cm üstü değdi @" + x);
            var k2 = FileVur(x, lim - .014f, 30, false).s; if (!k2.netCord) Fail("kordon bölgesi (bandın üst 3 cm'i) yuvarlanmadı @" + x);
            var k3 = FileVur(x, lim - .05f, 20, false).s; if (!k3.netHit || k3.netCord || k3.agda) Fail("bant bölgesi (75 mm) sekmedi @" + x);
            var k4 = FileVur(x, lim - .2f, 20, false).s; if (!k4.netHit || k4.altindan) Fail("ağ bölgesi ağa değmedi @" + x);
            var k5 = FileVur(x, lim - Court.AG_DERIN - .1f, 20, false).s; if (!k5.altindan) Fail("ağ altı altından geçmedi @" + x);
        }
        // Hareketi azalt: genlik ×AZALT, dinamik aynı
        var R = FileVur(Court.MID, 1.0f, 50, true);
        float oran = R.agTepe / S.agTepe; bool ayni = R.a1 != null && S.a1 != null && R.uyku == S.uyku; if (ayni) for (int i = 0; i < NetWave.N; i++) if (R.a1[i] != S.a1[i]) ayni = false;
        Console.WriteLine("file Hareketi azalt: ağ " + (R.agTepe * 100).ToString("0.0") + " cm (oran " + oran.ToString("0.000") + "), bant " + (R.bantTepe * 1000).ToString("0.0") + " mm, dinamik aynı " + ayni);
        if (Math.Abs(oran - NetWave.AZALT) > .02f) Fail("Hareketi azalt genlik oranı " + oran);
        if (!ayni) Fail("Hareketi azalt file dinamiğini değiştiriyor");
        // belirlenimci, ayırma yok
        var S2 = FileVur(Court.MID, 1.0f, 50, false); if (S2.iz != S.iz || S2.agTepe != S.agTepe || S2.uyku != S.uyku) Fail("file belirlenimci değil");
        var w = new NetWave(); w.Impulse(Court.MID, 1.0f, 50, false, -1); w.Advance(1 / 60f);
        long a0 = GC.GetAllocatedBytesForCurrentThread(); for (int f = 0; f < 120; f++) w.Advance(1 / 60f); long al = GC.GetAllocatedBytesForCurrentThread() - a0;
        if (al != 0) Fail("NetWave.Advance ayırma yapıyor: " + al + " B");
    }
    // ---- ekran/file sonu ----
    // Kariyer hikâyesi (2026-11-14, Core/Hikaye). Kapı: her turun bölüm başlığı ve hikâye cümlesi var; güç sayısı 1–99, tur
    // ortalaması tur tur artar, Tur 1 ilk maç ≤ 30, son final ≥ 95; oyuncunun dünya sırası 0 galibiyette ILK_SIRA, galibiyetle hiç
    // artmaz, 24'te 1; rakip sırası ≥ 2; "son karşılaşma" aynı tarzın önceki basamağı.
    // 2026-11-20 (yasin: "karşılaşılan her rakip ayrı isme ve özelliklere sahip olmalı ve tabiki finale yaklaştıkça daha zor
    // rakipler olmalı"): final dışı basamaklar üretilmiş; kariyer boyunca ad tekil (altı adlı rakiple de çakışmaz), her biri bir
    // özellik taşır, finaller ve Efsaneler adlı; aynı tohum aynı dünyayı, başka tohum başka adları verir; tarz ve merdiven
    // (taban hız) basamaktan, özellik yalnız kendi alanını çarpar; ardışık iki üretilmiş rakip aynı adı taşımaz.
    static void Rakiplers()
    {
        int t0 = Rakipler.Tohum;
        foreach (int tohum in new[] { 0, 12345, -77 })
        {
            Rakipler.Tohum = tohum;
            var adlar = new HashSet<string>(); foreach (var st in Match.STIL.Values) if (st.isim != null) adlar.Add(st.isim);
            int uretilen = 0, maskot = 0; var oz = new HashSet<string>();
            for (int g = 0; g < KariyerVeri.TUR * KariyerVeri.BASAMAK; g++)
            {
                if (!KariyerVeri.Var(g)) continue; var r = KariyerVeri.Rakip(g); var b = KariyerVeri.RakipTaban(g);
                bool ur = Rakipler.Uretilir(g);
                if (KariyerVeri.Final(g) || KariyerVeri.Turlar[KariyerVeri.TurOf(g)].adli) { if (ur || r.uretilen || r.isim != Match.STIL[r.id].isim) Fail("final/adli tur adlı rakip olmalı: " + g); continue; }
                if (!ur || !r.uretilen) { Fail("final dışı basamak üretilmeli: " + g); continue; }
                uretilen++; if (r.model != null) maskot++; oz.Add(r.ozellik);
                if (string.IsNullOrEmpty(r.isim) || !adlar.Add(r.isim)) Fail("rakip adı tekil değil: " + r.isim + " (" + g + ", tohum " + tohum + ")");
                if (r.id != b.id || r.imza != b.imza || r.patron != b.patron) Fail("üretilmiş rakip tarzı/imzası değişti: " + g);
                if (string.IsNullOrEmpty(r.ozellikAd) || string.IsNullOrEmpty(r.ozellikN)) Fail("özelliğin adı/cümlesi yok: " + g);
                if (r.gor == null || (r.model == null && (r.gor.tip == null || r.gor.sac == null))) Fail("üretilmiş görünüş eksik: " + g);
                if (r.model != null && Array.IndexOf(Kozmetik.Liste(Kozmetik.MODEL).Select(m => m.id).ToArray(), r.model) < 0) Fail("katalogda olmayan model: " + r.model);
                var r2 = KariyerVeri.Rakip(g); if (r2.isim != r.isim || r2.model != r.model || r2.ozellik != r.ozellik || r2.gor.Equals(null)) Fail("aynı basamak aynı rakibi vermeli: " + g);
            }
            if (uretilen != Rakipler.UretilenSayi || uretilen != 35) Fail("üretilen basamak sayısı " + uretilen + " (beklenen 35)");
            if (maskot < 3 || maskot > 18) Fail("maskot payı tuhaf: " + maskot + "/35");
            if (oz.Count < 5) Fail("özellik çeşidi az: " + oz.Count);
            var u = UstaYolu.Rakip(0); if (!u.uretilen) Fail("Usta final dışı basamak üretilmeli");
            Console.WriteLine("rakipler (tohum " + tohum + "): " + uretilen + " üretilmiş, " + maskot + " maskot, " + oz.Count + " özellik; ilk üç " + KariyerVeri.Rakip(0).isim + "/" + KariyerVeri.Rakip(1).isim + "/" + KariyerVeri.Rakip(2).isim + " · " + KariyerVeri.Rakip(0).ozellikAd);
        }
        Rakipler.Tohum = 1; string a1 = KariyerVeri.Rakip(0).isim + KariyerVeri.Rakip(7).isim + KariyerVeri.Rakip(14).isim;
        Rakipler.Tohum = 2; string a2 = KariyerVeri.Rakip(0).isim + KariyerVeri.Rakip(7).isim + KariyerVeri.Rakip(14).isim;
        if (a1 == a2) Fail("başka tohum başka rakipler vermeli");
        foreach (var o in Rakipler.Ozellikler)
        {
            bool arti = o.hiz > 1 || o.hata < 1 || o.hucum > 1 || o.tepki < 1 || o.yorK < 1 || o.aldatP > 0 || o.uyum > 0;
            bool eksi = o.hiz < 1 || o.hata > 1 || o.hucum < 1 || o.tepki > 1 || o.yorK > 1;
            if (!arti || !eksi) Fail("özellik bir artı bir eksi taşımalı: " + o.id);
        }
        Rakipler.Tohum = t0;
    }
    static void Hikayeler()
    {
        float once = -1; string oz = "";
        for (int t = 0; t < KariyerVeri.Turlar.Length; t++)
        {
            var tr = KariyerVeri.Turlar[t]; if (!tr.Var) continue;
            if (tr.bolum.Length == 0 || tr.hikaye.Length == 0) Fail("bölüm başlığı/hikâye yok: " + tr.ad);
            float top = 0; for (int b = 0; b < KariyerVeri.BASAMAK; b++) { int g = KariyerVeri.Global(t, b), gc = Hikaye.Guc(g); top += gc; if (gc < 1 || gc > 99) Fail("güç bant dışı " + gc); if (Hikaye.RakipSira(g) < 2) Fail("rakip sırası 1 olamaz (1 oyuncunun)"); }
            float ort = top / KariyerVeri.BASAMAK; oz += " " + ort.ToString("F0"); if (ort <= once) Fail("güç ortalaması artmadı: " + tr.ad); once = ort;
        }
        int son = KariyerVeri.Turlar.Length * KariyerVeri.BASAMAK - 1;
        if (Hikaye.Guc(0) > 30 || Hikaye.Guc(son) < 95) Fail("güç uçları: ilk " + Hikaye.Guc(0) + ", son " + Hikaye.Guc(son));
        if (Hikaye.OyuncuSira(0) != Hikaye.ILK_SIRA || Hikaye.OyuncuSira(Hikaye.ZIRVE_GALIBIYET) != 1) Fail("dünya sırası uçları");
        for (int w = 1; w <= 48; w++) if (Hikaye.OyuncuSira(w) > Hikaye.OyuncuSira(w - 1)) Fail("dünya sırası galibiyetle düştü: " + w);
        // 2026-11-20: rövanş yalnız adlı rakipler arasında (Avrupa finali Vex → Büyük Kupa finali Vex); üretilmiş rakip ilk kez görülür.
        int og = Hikaye.OncekiKarsilasma(KariyerVeri.Global(6, 5)); if (og != KariyerVeri.Global(2, 5) || Hikaye.OncekiKarsilasma(KariyerVeri.Global(1, 1)) != -1 || Hikaye.OncekiKarsilasma(0) != -1) Fail("son karşılaşma: " + og);
        Console.WriteLine("hikâye: tur başına güç ortalaması" + oz + "; dünya sırası 0/6/12/18/24 galibiyet " + Hikaye.OyuncuSira(0) + "/" + Hikaye.OyuncuSira(6) + "/" + Hikaye.OyuncuSira(12) + "/" + Hikaye.OyuncuSira(18) + "/" + Hikaye.OyuncuSira(24));
    }

    // Güç merdiveni (2026-11-14, yasin: "daha güçlü rakiplerle karşılaştığımı hissetmeliyim zaman geçtikçe"). Kapı: görünen güç
    // (koşu hızı = g × tarz hızı × 3,2) Tur 2'den itibaren her turun en zayıf rakibi önceki turun en zayıfından güçlü ve
    // her turun ortalaması öncekinden yüksektir; gizli tepki çarpanı 0,7–1,7 bandında kalır (dengeyi taşır, oyunu bozmaz).
    static void GucMerdiveni()
    {
        float onceOrt = 0, onceAz = 0; string ozet = "";
        for (int t = 0; t < KariyerVeri.Turlar.Length; t++)
        {
            var tr = KariyerVeri.Turlar[t]; if (!tr.Var) continue; float top = 0, enAz = 99;
            foreach (var k in tr.b) { float v = k.g * KariyerVeri.Stil[k.stil].hiz * 3.2f; top += v; enAz = Math.Min(enAz, v); if (k.tepki < .7f || k.tepki > 1.7f) Fail("gizli tepki çarpanı bant dışı: " + k.yer + " " + k.tepki); }
            float ort = top / tr.b.Length; ozet += " " + ort.ToString("F2");
            if (t >= 1 && (ort <= onceOrt || enAz <= onceAz)) Fail("güç merdiveni: " + tr.ad + " ort " + ort.ToString("F2") + ", en az " + enAz.ToString("F2") + " (önceki tur ort " + onceOrt.ToString("F2") + ", en az " + onceAz.ToString("F2") + ")");
            onceOrt = ort; onceAz = enAz;
        }
        Console.WriteLine("güç merdiveni: tur başına rakip koşu hızı ortalaması (m/s)" + ozet);
    }

    // Geri koşu ve vuruş anatomisi (2026-11-14, yasin: "geri geri koşmak öne gitmekle aynı hızda olmamalı hem bizim user hem
    // rakip için"; "hangi açılarda hangi vuruşlar yapılabilir"). Kapı: Match.YonK öne 1, yana YON_YAN, geriye YON_GERI, açıyla
    // tekdüze azalır (iki taraf aynalı); maçta iki oyuncunun da en yüksek geri hızı en yüksek öne hızının YON_GERI'si (+%3)
    // üstüne çıkmaz; rakip hiçbir vuruşta topa RAKIP_ERIS'ten uzak değildir (eskiden plan yanılırsa uzaktan vururdu); rakip top
    // gövdesinin ARKA_SMAC'tan çok gerisindeyken smaçlamaz (eski kuralda Kolay rakibin smaçlarının %17'si böyleydi).
    // 2026-11-14 inceleme (fikir 22:05 #1, #2, #6): oyuncunun gövde gerisi smacı Ev.Hit.arka ile işaretlenir ve "Geç kaldın" yazısı
    // maçta en çok 2 kez; rakibin başarısız uzanışı "Kurtardı!" yazmaz; rakibin yetişemediği içeri top "YETİŞEMEDİ" sayısıdır
    // (sayısı Match.yetisSayi ile eşit).
    static void GeriKosu()
    {
        if (Match.YonK(0, -1, true) != 1 || Match.YonK(0, 1, false) != 1 || Math.Abs(Match.YonK(1, 0, true) - Match.YON_YAN) > 1e-5 || Math.Abs(Match.YonK(0, 1, true) - Match.YON_GERI) > 1e-5 || Math.Abs(Match.YonK(0, -1, false) - Match.YON_GERI) > 1e-5) Fail("YonK yön çarpanları");
        float onceki = 2; for (int a = 0; a <= 180; a += 5) { double r = a * Math.PI / 180; float k = Match.YonK((float)Math.Sin(r), -(float)Math.Cos(r), true); if (k > onceki + 1e-5f) Fail("YonK açıyla artmamalı (" + a + "°)"); onceki = k; }
        var vmax = new float[2, 2]; int opVurus = 0, uzakVurus = 0, arkaSmac = 0, birak = 0, arkaBen = 0, yetisYazi = 0, yetisToplam = 0; float enUzak = 0;
        for (int m = 0; m < 6; m++)
        {
            var M = new Match(700 + m, new MatchOptions { easy = m % 2 == 0, sert = m % 2 == 1, target = 11 });
            int gecYazi = 0, yetisM = 0;
            Shuttle son = null; float ox = M.op.x, oy = M.op.y; int guard = 0;
            while (!M.over && guard++ < 60 * 60 * 30)
            {
                Bot(M, 1f / 60f); M.Update(1f / 60f);
                float ovx = (M.op.x - ox) * 60, ovy = (M.op.y - oy) * 60; ox = M.op.x; oy = M.op.y;
                if (M.s != null && !M.s.dead && !M.between)
                    for (int k = 0; k < 2; k++)
                    {
                        float vx = k == 0 ? M.me.vx : ovx, vy = k == 0 ? M.me.vy : ovy, v = (float)Math.Sqrt(vx * vx + vy * vy);
                        if (v < .5f || v > 12) continue; float c = (k == 0 ? -vy : vy) / v;
                        if (c > .95f) vmax[k, 0] = Math.Max(vmax[k, 0], v); else if (c < -.95f) vmax[k, 1] = Math.Max(vmax[k, 1], v);
                    }
                if (M.s != null && M.s != son)
                {
                    son = M.s;
                    if (!M.s.serve && M.s.from == "op")
                    {
                        opVurus++; float d = (float)Math.Sqrt((M.op.x - M.s.hx) * (M.op.x - M.s.hx) + (M.op.y - M.s.hy) * (M.op.y - M.s.hy)); enUzak = Math.Max(enUzak, d);
                        if (d > Match.RAKIP_ERIS + .05f) uzakVurus++;
                        if ((M.s.vurus ?? M.s.type) == "smash" && M.s.hz > 1.95f && M.op.y - M.s.hy > Match.ARKA_SMAC + .02f) arkaSmac++;
                    }
                }
                foreach (var e in M.events)
                {
                    if (e.kind == Ev.Hit && e.arka) { arkaBen++; if (e.who != "me" || (e.type != "smash")) Fail("arka bayrağı yalnız oyuncunun smacında"); }
                    if (e.kind == Ev.Text && e.text == "Geç kaldın: topun altına gir") gecYazi++;
                    if (e.kind == Ev.Text && e.text == "Kurtardı!") Fail("rakibin başarısız uzanışı 'Kurtardı!' yazmamalı");
                    if (e.kind == Ev.Point && e.text == "YETİŞEMEDİ") yetisM++;
                }
                M.events.Clear();
            }
            if (gecYazi > 2) Fail("'Geç kaldın' yazısı maçta " + gecYazi + " kez (en çok 2)");
            if (yetisM > M.yetisSayi) Fail("YETİŞEMEDİ yazısı (" + yetisM + ") yetisSayi'dan (" + M.yetisSayi + ") çok");
            yetisYazi += yetisM; yetisToplam += M.yetisSayi;
            birak += M.gecKalma;
        }
        Console.WriteLine("geri koşu: en yüksek hız öne/geri ben " + vmax[0, 0].ToString("F1") + "/" + vmax[0, 1].ToString("F1") + ", rakip " + vmax[1, 0].ToString("F1") + "/" + vmax[1, 1].ToString("F1") + " m/s; rakip " + opVurus + " vuruş, en uzak temas " + enUzak.ToString("F2") + " m, yetişemeyip bıraktığı " + birak + ", gövdenin gerisinden smaç " + arkaSmac + "; oyuncunun arka smacı " + arkaBen + ", YETİŞEMEDİ yazısı " + yetisYazi + "/" + yetisToplam);
        for (int k = 0; k < 2; k++) if (vmax[k, 0] > 0 && vmax[k, 1] > vmax[k, 0] * (Match.YON_GERI + .03f)) Fail((k == 0 ? "ben" : "rakip") + ": geri koşu öne koşudan YON_GERI oranında yavaş değil (" + vmax[k, 1].ToString("F2") + " / " + vmax[k, 0].ToString("F2") + ")");
        if (uzakVurus > 0) Fail("rakip " + uzakVurus + " kez topa RAKIP_ERIS'ten uzaktan vurdu (en uzak " + enUzak.ToString("F2") + " m)");
        if (arkaSmac > 0) Fail("rakip top gövdesinin gerisindeyken " + arkaSmac + " kez smaçladı");
    }

    // Online ikiz maç (2026-11-07, Core/Uzak): iki çekirdek birbirine sıralı, gecikmeli (±%25 titreşim) bir kuyrukla bağlanır,
    // iki tarafta da insan benzeri bot oynar. Kapı: her maç biter, iki tarafın sayı dizisi ve son skoru aynalı olarak aynı
    // (uyuşmazlık 0), ralliler gerçek (ortalama ≥ 3 vuruş), paket yükü maç başına 100 KB altında.
    static void IkizMaclar()
    {
        float[] gec = { 0f, .08f, .15f, .25f };
        var trng = new Random(41);
        int uyusmaz = 0, takilan = 0, mac = 0; long bayt = 0; int vurus = 0, sayi = 0, sapN = 0, diril = 0, yerden = 0; float sapMax = 0, sapTop = 0;
        // 2026-12-10 (yasin: "online oynarken animasyonlar offline oynandığından farklı akışkanlıkta"): A'nın ekranındaki uzak
        // rakibin ralli içi akışı. Kare başına konum sıçraması (ışınlanma), hız değişimi (ivme, m/s²) ve vuruş paketinden önce
        // hazırlık pozunda olma oranı. Eskiden vuruşta temas noktasına ışınlanma ve 10 Hz basamak hızı vardı.
        float opSicraMax = 0, opHizOnce = float.NaN, opPx = float.NaN, opPy = float.NaN; var opIvme = new List<float>(); int opVurus = 0, opHazir = 0;
        foreach (float L in gec)
        {
            int ralliT = 0, sayiL = 0;
            for (int m = 0; m < 6; m++)
            {
                bool kolay = m % 2 == 0;
                var A = new Match(900 + m, new MatchOptions { easy = kolay, target = 11, uzak = true, uzakServis = m % 3 == 0 ? "op" : "me" });
                var B = new Match(950 + m, new MatchOptions { easy = kolay, target = 11, uzak = true, uzakServis = m % 3 == 0 ? "me" : "op" });
                A.uzak.gecikme = L; B.uzak.gecikme = L;
                var yolAB = new List<KeyValuePair<float, byte[]>>(); var yolBA = new List<KeyValuePair<float, byte[]>>();
                float t = 0, sonAB = 0, sonBA = 0; const float dt = 1f / 60f; int guard = 0;
                var sA = new List<string>(); var sB = new List<string>();
                while (!(A.over && B.over) && guard++ < 60 * 60 * 30)
                {
                    Bot(A, dt); Bot(B, dt);
                    A.Update(dt); B.Update(dt); t += dt;
                    foreach (var b in A.uzak.giden) { sonAB = Math.Max(sonAB, t + L * (float)(.75 + trng.NextDouble() * .5)); yolAB.Add(new KeyValuePair<float, byte[]>(sonAB, b)); }
                    foreach (var b in B.uzak.giden) { sonBA = Math.Max(sonBA, t + L * (float)(.75 + trng.NextDouble() * .5)); yolBA.Add(new KeyValuePair<float, byte[]>(sonBA, b)); }
                    A.uzak.giden.Clear(); B.uzak.giden.Clear();
                    while (yolAB.Count > 0 && yolAB[0].Key <= t) { B.uzak.Al(yolAB[0].Value); yolAB.RemoveAt(0); }
                    while (yolBA.Count > 0 && yolBA[0].Key <= t) { A.uzak.Al(yolBA[0].Value); yolBA.RemoveAt(0); }
                    bool ralli = A.s != null && !A.between && !A.over && !A.s.serve;
                    if (ralli && !float.IsNaN(opPx))
                    {
                        float dd = (float)Math.Sqrt((A.op.x - opPx) * (A.op.x - opPx) + (A.op.y - opPy) * (A.op.y - opPy)), v = dd / dt;
                        opSicraMax = Math.Max(opSicraMax, dd); if (!float.IsNaN(opHizOnce)) opIvme.Add(Math.Abs(v - opHizOnce) / dt); opHizOnce = v;
                    }
                    else opHizOnce = float.NaN;
                    opPx = A.op.x; opPy = A.op.y;
                    foreach (var e in A.events) { if (e.kind == Ev.Point) { sA.Add(e.who); ralliT += (int)e.k; sayiL++; } if (e.kind == Ev.Hit) { vurus++; if (e.who == "op" && A.s != null && !A.s.serve) { opVurus++; if (A.op.prepA > .3f) opHazir++; } } }
                    foreach (var e in B.events) if (e.kind == Ev.Point) sB.Add(e.who == "me" ? "op" : "me");
                    A.events.Clear(); B.events.Clear();
                }
                mac++; bayt += A.uzak.gidenBayt + B.uzak.gidenBayt; sayi += sA.Count;
                sapMax = Math.Max(sapMax, Math.Max(A.uzakSapmaMax, B.uzakSapmaMax)); sapTop += A.uzakSapmaToplam + B.uzakSapmaToplam; sapN += A.uzakSapmaN + B.uzakSapmaN; diril += A.uzakDirilis + B.uzakDirilis; yerden += A.uzakYerdenAlinan + B.uzakYerdenAlinan;
                if (!(A.over && B.over)) { takilan++; Fail("ikiz maç bitmedi: gecikme " + L + " maç " + m + " skor " + A.sc[0] + "-" + A.sc[1] + " / " + B.sc[1] + "-" + B.sc[0] + (A.UzakBekliyor ? " A bekliyor" : "") + (B.UzakBekliyor ? " B bekliyor" : "")); continue; }
                bool ayni = A.sc[0] == B.sc[1] && A.sc[1] == B.sc[0] && sA.Count == sB.Count;
                for (int i = 0; ayni && i < sA.Count; i++) if (sA[i] != sB[i]) ayni = false;
                if (!ayni) { uyusmaz++; Fail("ikiz maç uyuşmadı: gecikme " + L + " maç " + m + " " + A.sc[0] + "-" + A.sc[1] + " / " + B.sc[1] + "-" + B.sc[0]); }
            }
            float ort = (float)ralliT / Math.Max(1, sayiL);
            Console.WriteLine("ikiz maç gecikme " + (L * 1000).ToString("0") + " ms: 6 maç, ortalama ralli " + ort.ToString("0.0") + " vuruş");
            if (ort < 3) Fail("ikiz maç ralli çok kısa (" + ort.ToString("0.0") + ")");
        }
        float kb = bayt / 1024f / Math.Max(1, mac);
        Console.WriteLine("ikiz maç: " + mac + " maç, uyuşmazlık " + uyusmaz + ", takılan " + takilan + ", maç başına " + kb.ToString("0.0") + " KB (iki yön), " + sayi + " sayı, " + vurus + " vuruş");
        if (kb > 100) Fail("ikiz maç paket yükü " + kb.ToString("0") + " KB");
        Console.WriteLine("ikiz maç temas sapması ort " + (sapTop / Math.Max(1, sapN)).ToString("0.000") + " m, en çok " + sapMax.ToString("0.000") + " m (" + sapN + " vuruş), payda yetişilen " + yerden + ", görünen düşüşten diriliş " + diril);
        if (diril > sapN / 50) Fail("ikiz maç: düşüşü görünen topların %2'sinden fazlası diriliyor (" + diril + ")");
        if (sapMax > .10f) Fail("ikiz maç: rakibin temas noktası topun yolundan " + sapMax.ToString("0.00") + " m uzak (çekirdekler ayrışıyor)");
        opIvme.Sort(); float iv99 = opIvme.Count > 0 ? opIvme[(int)(opIvme.Count * .99f)] : 0, hazirOran = (float)opHazir / Math.Max(1, opVurus);
        Console.WriteLine("ikiz maç uzak rakip akışı: kare sıçraması en çok " + opSicraMax.ToString("0.000") + " m, ivme p99 " + iv99.ToString("0") + " m/s², vuruştan önce hazırlıkta %" + (hazirOran * 100).ToString("0") + " (" + opVurus + " vuruş)");
        // 2026-12-14 (yasin: "vuruşlarda akıcılık ... online da da sağlamamız lazım"): uzak rakip yayla izlenir (Uzak.YayIzle). Eskiden
        // ivme p99 ~365 m/s² (çevrimdışı rakip ~49), şimdi ~160. Kapı 250: birinci derece kovalamaya dönüş yakalanır.
        if (iv99 > 250) Fail("ikiz maç: uzak rakibin hareketi sarsıntılı (ivme p99 " + iv99.ToString("0") + " m/s², sınır 250)");
        if (opSicraMax > .25f) Fail("ikiz maç: uzak rakip ralli içinde ışınlanıyor (" + opSicraMax.ToString("0.00") + " m tek karede)");
        if (hazirOran < .5f) Fail("ikiz maç: uzak rakip vuruşların yarısından fazlasına hazırlıksız giriyor (%" + (hazirOran * 100).ToString("0") + ")");
        // Paket gidiş-dönüş: her alan aynen döner, bozuk/eski sürüm paket null
        var p = new UzakPaket { tur = PaketTur.Vurus, sira = 7, hx = 1.5f, hy = 9.2f, hz = 2.1f, vx = -3, vy = -20, vz = 4, servis = false, super = true, slice = true, tip = "smash", vurus = "jump", q = "perfect" };
        var r2 = UzakPaket.Oku(p.Yaz());
        if (r2 == null || r2.sira != 7 || r2.hy != 9.2f || r2.vy != -20 || !r2.super || !r2.slice || r2.servis || r2.tip != "smash" || r2.vurus != "jump" || r2.q != "perfect" || r2.servisTur != null) Fail("UzakPaket gidiş-dönüş");
        // Eşit güç (yasin 2026-11-07): online maçta verilen ekipman çarpanları yok sayılır, çevrimdışı maçta sürer.
        { var gs = new GearStats { kosu = 1.3f, kontrol = 1.4f }; var On = new Match(5, new MatchOptions { uzak = true, gs = gs }); var Off = new Match(5, new MatchOptions { gs = gs });
          if (On.GS != GearStats.Notr || Off.GS != gs) Fail("online eşit güç: ekipman çarpanı online'a geçti ya da çevrimdışında kayboldu"); }
        if (UzakPaket.Oku(new byte[] { 9, 1, 0 }) != null || UzakPaket.Oku(new byte[] { 1 }) != null) Fail("UzakPaket bozuk paketi kabul etti");
        Console.WriteLine("UzakPaket vuruş " + p.Yaz().Length + " bayt");
    }

    // 2026-11-07 inceleme (fikir 06:03 #1): online'da servisi atmayan taraf 6 sn sonra kısa servis atar (sayı akar, iki çekirdek
    // aynı skoru görür); üst üste 3. süre dolumunda maç hükmen biter: B kaybeder, A "hükmen kazandı" der. Tek oyunculuda saat yok.
    static void ServisSaatleri()
    {
        var pa = UzakPaket.Oku(new UzakPaket { tur = PaketTur.Ayrildi, sira = 4 }.Yaz());
        if (pa == null || pa.tur != PaketTur.Ayrildi || pa.sira != 4) Fail("UzakPaket Ayrildi gidiş-dönüş");
        var A = new Match(70, new MatchOptions { easy = true, target = 11, uzak = true, uzakServis = "op" });
        var B = new Match(71, new MatchOptions { easy = true, target = 11, uzak = true, uzakServis = "me" });
        A.uzak.gecikme = B.uzak.gecikme = .08f;
        const float dt = 1f / 60f; float t = 0, ilkOto = -1; int guard = 0, otoMax = 0;
        var yolAB = new List<KeyValuePair<float, byte[]>>(); var yolBA = new List<KeyValuePair<float, byte[]>>();
        while (!(A.over && B.over) && guard++ < 60 * 60 * 10)
        {
            Bot(A, dt);
            if (!(B.server == "me" && B.s == null)) Bot(B, dt);   // B rallide oynar ama servisini hiç elle atmaz
            int once = B.otoServis; A.Update(dt); B.Update(dt); t += dt;
            if (B.otoServis > once && ilkOto < 0) ilkOto = t; otoMax = Math.Max(otoMax, B.otoServis);
            foreach (var b in A.uzak.giden) yolAB.Add(new KeyValuePair<float, byte[]>(t + .08f, b));
            foreach (var b in B.uzak.giden) yolBA.Add(new KeyValuePair<float, byte[]>(t + .08f, b));
            A.uzak.giden.Clear(); B.uzak.giden.Clear();
            while (yolAB.Count > 0 && yolAB[0].Key <= t) { B.uzak.Al(yolAB[0].Value); yolAB.RemoveAt(0); }
            while (yolBA.Count > 0 && yolBA[0].Key <= t) { A.uzak.Al(yolBA[0].Value); yolBA.RemoveAt(0); }
            A.events.Clear(); B.events.Clear();
        }
        if (!(A.over && B.over)) Fail("servis saati: maç bitmedi (B servis atmıyor)");
        else if (!A.hukmen || A.hukmenKazanan != "me" || !B.hukmen || B.hukmenKazanan != "op") Fail("servis saati: çekilen taraf hükmen kaybetmeli");
        if (ilkOto < Match.SERVIS_SAATI || ilkOto > Match.SERVIS_SAATI + 1.5f) Fail("servis saati: ilk otomatik servis " + ilkOto.ToString("0.0") + " sn (beklenen ~6)");
        if (A.sc[0] != B.sc[1] || A.sc[1] != B.sc[0]) Fail("servis saati: iki çekirdeğin skoru ayrıştı " + A.sc[0] + "-" + A.sc[1] + " / " + B.sc[1] + "-" + B.sc[0]);
        var T = new Match(72, new MatchOptions { easy = true, target = 5 }); for (int i = 0; i < 60 * 20; i++) T.Update(dt);
        if (T.over || T.otoServis != 0 || T.s != null || T.ServisKalan != -1) Fail("servis saati tek oyunculuda işlememeli");
        Console.WriteLine("servis saati: ilk otomatik servis " + ilkOto.ToString("0.0") + " sn, hükmen bitiş " + t.ToString("0") + " sn, skor " + A.sc[0] + "-" + A.sc[1]);
    }

    // Online oturum (2026-11-20, Core/Oturum): iki oturum + iki maç gecikmeli kuyrukla bağlanır, taşıma yok. Kapı: iki taraf
    // Hazir olur, servis tam bir tarafta, kartlar karşıya geçer, ölçülen gecikme gerçeğe yakın, maç aynalı skorla biter;
    // bir taraf susunca kalan SESSIZ_KOPMA sonra hükmen kazanır; başka sürümle maç kurulmaz; bozuk bayt oturumu düşürmez.
    static void Oturumlar()
    {
        const float dt = 1f / 60f;
        foreach (float L in new[] { .04f, .15f })
        {
            var oa = new Oturum(11, new OyuncuKarti { ad = "Ayse", seviye = 7 }); var ob = new Oturum(12, new OyuncuKarti { ad = "Bora", seviye = 3 });
            Match A = null, B = null; float t = 0; int guard = 0;
            var yolAB = new List<KeyValuePair<float, byte[]>>(); var yolBA = new List<KeyValuePair<float, byte[]>>();
            while (!(A != null && B != null && A.over && B.over) && guard++ < 60 * 60 * 30)
            {
                if (A == null && oa.durum == Oturum.Durum.Hazir) A = new Match(300, new MatchOptions { target = 11, uzak = true, uzakServis = oa.servisBende ? "me" : "op" });
                if (B == null && ob.durum == Oturum.Durum.Hazir) B = new Match(301, new MatchOptions { target = 11, uzak = true, uzakServis = ob.servisBende ? "me" : "op" });
                if (A != null) { Bot(A, dt); A.Update(dt); A.events.Clear(); }
                if (B != null) { Bot(B, dt); B.Update(dt); B.events.Clear(); }
                oa.Tik(dt, A != null ? A.uzak : null); ob.Tik(dt, B != null ? B.uzak : null); t += dt;
                foreach (var b in oa.giden) yolAB.Add(new KeyValuePair<float, byte[]>(t + L, b));
                foreach (var b in ob.giden) yolBA.Add(new KeyValuePair<float, byte[]>(t + L, b));
                oa.giden.Clear(); ob.giden.Clear();
                while (yolAB.Count > 0 && yolAB[0].Key <= t) { ob.Al(yolAB[0].Value); yolAB.RemoveAt(0); }
                while (yolBA.Count > 0 && yolBA[0].Key <= t) { oa.Al(yolBA[0].Value); yolBA.RemoveAt(0); }
            }
            string ek = " (gecikme " + (L * 1000).ToString("0") + " ms)";
            if (A == null || B == null) { Fail("oturum: selamlaşma bitmedi" + ek); continue; }
            if (oa.servisBende == ob.servisBende) Fail("oturum: servis kurası iki tarafta aynı çıktı" + ek);
            if (oa.ortak != ob.ortak || oa.ortak < 0) Fail("oturum: ortak sayı (online ortam seçimi) iki tarafta farklı " + oa.ortak + "/" + ob.ortak + ek);
            if (oa.rakip == null || oa.rakip.ad != "Bora" || ob.rakip == null || ob.rakip.ad != "Ayse" || ob.rakip.seviye != 7) Fail("oturum: oyuncu kartı karşıya geçmedi" + ek);
            if (!(A.over && B.over)) Fail("oturum: maç bitmedi" + ek);
            else if (A.hukmen || B.hukmen || A.sc[0] != B.sc[1] || A.sc[1] != B.sc[0]) Fail("oturum: skor uyuşmadı " + A.sc[0] + "-" + A.sc[1] + " / " + B.sc[1] + "-" + B.sc[0] + ek);
            // Paket kare başında işlenir, cevap sonraki karede yola çıkar: ölçüm gerçeğin 1–1,5 kare (≤ 30 ms) üstündedir.
            // Bu pay gerçek telefonda da var ve ileri sarmaya girmesi doğru (paket uygulanana dek geçen süre).
            if (oa.gecikme < L || oa.gecikme - L > .03f || ob.gecikme < L || ob.gecikme - L > .03f) Fail("oturum: ölçülen gecikme " + oa.gecikme.ToString("0.000") + "/" + ob.gecikme.ToString("0.000") + " sn, gerçek " + L);
            Console.WriteLine("oturum" + ek + ": servis " + (oa.servisBende ? "A" : "B") + ", ölçülen " + (oa.gecikme * 1000).ToString("0") + "/" + (ob.gecikme * 1000).ToString("0") + " ms, skor " + A.sc[0] + "-" + A.sc[1]);
        }
        // Kopma: B maçın 5. saniyesinde susar (uygulama kapandı). A en geç SESSIZ_KOPMA + 1 sn sonra hükmen kazanır.
        {
            var oa = new Oturum(21, null); var ob = new Oturum(22, null); Match A = null; float t = 0, sus = -1, bitis = -1;
            for (int i = 0; i < 60 * 40 && bitis < 0; i++)
            {
                bool bCanli = sus < 0;
                if (A == null && oa.durum == Oturum.Durum.Hazir) { A = new Match(310, new MatchOptions { target = 11, uzak = true, uzakServis = "op" }); }
                if (A != null) { A.Update(dt); A.events.Clear(); if (bCanli && t > 5) sus = t; if (A.over) bitis = t; }
                oa.Tik(dt, A != null ? A.uzak : null); if (bCanli) ob.Tik(dt, null); t += dt;
                if (bCanli) foreach (var b in oa.giden) ob.Al(b);
                if (bCanli) foreach (var b in ob.giden) oa.Al(b);
                oa.giden.Clear(); ob.giden.Clear();
            }
            if (A == null || !A.over || !A.hukmen || A.hukmenKazanan != "me" || oa.kopmaNeden != "sessiz") Fail("oturum kopma: susan rakibe karşı hükmen galibiyet gelmedi");
            // Sessizlik son gelen bayttan sayılır; o da en çok bir ping aralığı önce gelmiştir.
            else if (bitis - sus < Oturum.SESSIZ_KOPMA - Oturum.PING_ARALIK - .1f || bitis - sus > Oturum.SESSIZ_KOPMA + .1f) Fail("oturum kopma: " + (bitis - sus).ToString("0.0") + " sn sonra (beklenen ~" + Oturum.SESSIZ_KOPMA + ")");
            else Console.WriteLine("oturum kopma: rakip sustuktan " + (bitis - sus).ToString("0.0") + " sn sonra hükmen");
        }
        // Sürüm ve bozuk veri
        {
            var o = new Oturum(31, null); var m = new Oturum(32, null).giden[0]; m[1] = 99; o.Al(m);
            if (o.durum != Oturum.Durum.Koptu || o.kopmaNeden != "surum") Fail("oturum: başka sürümün Merhaba'sı kabul edildi");
            var o2 = new Oturum(33, null); o2.Al(null); o2.Al(new byte[0]); o2.Al(new byte[] { 200 }); o2.Al(new byte[] { 201, 1 }); o2.Al(new byte[] { 202 }); o2.Al(new byte[] { 77, 1, 2, 3 });
            if (o2.durum != Oturum.Durum.Selam) Fail("oturum: bozuk bayt durumu değiştirdi");
            // Kura berabere: aynı tohum aynı zarı atar; iki taraf yeniden atıp anlaşmalı. Aynı tohum ikinci zarı da eşitler,
            // bu yüzden B'nin ikinci Merhaba'sı başka tohumdan gelir (gerçekte tohumlar zaten ayrı).
            var x = new Oturum(40, null); var y = new Oturum(40, null); x.Al(y.giden[0]);
            if (x.durum != Oturum.Durum.Selam || x.giden.Count != 2) Fail("oturum: berabere kurada yeniden atılmadı");
            x.Al(new Oturum(41, null).giden[0]);
            if (x.durum != Oturum.Durum.Hazir) Fail("oturum: yeniden atılan kura anlaşmadı");
        }
    }

    // 2026-12-14 dereceli düzeltmeleri (profil değerlendirmesi C4/C5, yasin: "Bu eksiklerimi hepsini düzeltelim").
    // Kopuş: iki taraf da "rakip ayrıldı" alıyordu; artık kendi ağı yok görünen taraf yenilir, ağı yerinde olan kazanır.
    // Kısa kesinti (SESSIZ_KOPMA içinde) maçı bozmaz ve birikmiş yokluk bayt gelince sıfırlanır. Sessizlikte konum paketi
    // bırakılır, vuruş/sayı/çekilme paketi kalır. Dereceli ödülü tabloya uyar. Online'da aldatma seviye kapısı yok.
    static void DereceliDuzeltmeler()
    {
        const float dt = 1f / 60f;
        // a) Uçak kipi: A'nın ağı t=5'te gider, yol iki yönde kesilir. A kendi yenilgisini, B galibiyetini almalı.
        {
            var oa = new Oturum(51, null); var ob = new Oturum(52, null); Match A = null, B = null; float t = 0;
            for (int i = 0; i < 60 * 40 && !(A != null && A.over && B != null && B.over); i++)
            {
                bool yol = t < 5;
                if (A == null && oa.durum == Oturum.Durum.Hazir) A = new Match(320, new MatchOptions { target = 11, uzak = true, uzakServis = "op" });
                if (B == null && ob.durum == Oturum.Durum.Hazir) B = new Match(321, new MatchOptions { target = 11, uzak = true, uzakServis = "op" });   // iki taraf da servisi bekler: servis saati işlemez, yalnız kopuş ölçülür
                if (A != null) { A.Update(dt); A.events.Clear(); }
                if (B != null) { B.Update(dt); B.events.Clear(); }
                oa.AgDurumu(!yol, dt); ob.AgDurumu(false, dt);
                oa.Tik(dt, A != null ? A.uzak : null); ob.Tik(dt, B != null ? B.uzak : null); t += dt;
                if (yol) { foreach (var b in oa.giden) ob.Al(b); foreach (var b in ob.giden) oa.Al(b); }
                oa.giden.Clear(); ob.giden.Clear();
            }
            if (A == null || B == null || !A.over || !B.over) Fail("kopuş: maçlar bitmedi");
            else
            {
                if (!A.hukmen || A.hukmenKazanan != "op" || !oa.kopusBende) Fail("kopuş: ağı giden taraf galibiyet aldı (" + A.hukmenKazanan + ")");
                if (!B.hukmen || B.hukmenKazanan != "me" || ob.kopusBende) Fail("kopuş: ağı yerinde olan taraf galibiyet almadı (" + B.hukmenKazanan + ")");
                if (A.hukmenKazanan == "op" && B.hukmenKazanan == "me") Console.WriteLine("kopuş: uçak kipi = kendi yenilgin, rakibe galibiyet (tek kazanan)");
            }
        }
        // b) Kısa kesinti: A'nın ağı 5–8 sn yok, sonra döner. Kopma olmamalı; sonra B susarsa A (ağı yerinde) kazanmalı.
        {
            var oa = new Oturum(53, null); var ob = new Oturum(54, null); Match A = null; float t = 0, bSus = 20; bool kopuKesinti = false;
            for (int i = 0; i < 60 * 50 && !(A != null && A.over); i++)
            {
                bool kesinti = t >= 5 && t < 8, bCanli = t < bSus;
                if (A == null && oa.durum == Oturum.Durum.Hazir) A = new Match(322, new MatchOptions { target = 11, uzak = true, uzakServis = "op" });
                if (A != null) { A.Update(dt); A.events.Clear(); }
                oa.AgDurumu(kesinti, dt);
                oa.Tik(dt, A != null ? A.uzak : null); if (bCanli) ob.Tik(dt, null); t += dt;
                if (!kesinti && bCanli) { foreach (var b in oa.giden) ob.Al(b); foreach (var b in ob.giden) oa.Al(b); }
                oa.giden.Clear(); ob.giden.Clear();
                if (t > 9 && t < 10 && oa.durum == Oturum.Durum.Koptu) kopuKesinti = true;
            }
            if (kopuKesinti) Fail("kopuş: SESSIZ_KOPMA içindeki kısa kesinti maçı bitirdi");
            else if (A == null || !A.over || !A.hukmen || A.hukmenKazanan != "me" || oa.kopusBende) Fail("kopuş: toparlanan ağın eski kesintisi sonraki kopuşu oyuncuya yazdı");
            else Console.WriteLine("kopuş: 3 sn kesinti toparlandı, sonra susan rakibe karşı galibiyet");
        }
        // c) Sessizlikte giden konum paketi bırakılır, çekilme paketi gider.
        {
            var oa = new Oturum(55, null); var ob = new Oturum(56, null); ob.Tik(dt, null); oa.Al(ob.giden[0]); ob.giden.Clear();
            var A = new Match(323, new MatchOptions { target = 11, uzak = true, uzakServis = "op" });
            int konumCanli = 0, konumSessiz = 0; bool ayrildiGitti = false;
            for (int i = 0; i < 60 * 3; i++)
            {
                A.Update(dt); A.events.Clear(); if (i == 60 * 3 - 1) A.Ayril();
                oa.Tik(dt, A.uzak);
                foreach (var b in oa.giden) if (b.Length > 1 && b[0] == UzakPaket.SURUM) { if (b[1] == (byte)PaketTur.Konum) { if (oa.Sessiz > Oturum.SESSIZ_KONUM_BIRAK) konumSessiz++; else konumCanli++; } if (b[1] == (byte)PaketTur.Ayrildi) ayrildiGitti = true; }
                oa.giden.Clear();
                if (i < 20) oa.Al(new byte[] { 201, 0, 0, 0, 0 });   // ilk 1/3 sn rakipten ping: canlı
            }
            if (konumCanli == 0) Fail("konum bırakma: canlı bağlantıda konum gitmedi");
            if (konumSessiz > 0) Fail("konum bırakma: sessizlikte " + konumSessiz + " konum paketi kuyruğa girdi");
            if (!ayrildiGitti) Fail("konum bırakma: sessizlikte çekilme paketi de düştü");
        }
        // d) Dereceli ödülü: galibiyet 60/80 (+50 günün ilki bir kez), yenilgi 25/30, erken hükmen galibiyet = yenilgi ödülü, kendi çekilmem 0.
        {
            var g = new Gear(new BellekKayit(), 0); g.eko.gun = "x"; var gun = new DateTime(2026, 12, 14);
            var o1 = g.DereceliOdul(true, false, 15, gun); var o2 = g.DereceliOdul(true, false, 15, gun);
            var o3 = g.DereceliOdul(false, false, 15, gun); var o4 = g.DereceliOdul(true, true, 3, gun); var o5 = g.DereceliOdul(true, true, 12, gun);
            int t0 = g.eko.tuy; var o6 = g.DereceliOdul(false, true, 12, gun);
            if (o1.tuy != Gear.DER_TUY_G + 50 || o1.xp != Gear.DER_XP_G) Fail("dereceli ödül: günün ilk galibiyeti " + o1.tuy + "/" + o1.xp);
            if (o2.tuy != Gear.DER_TUY_G) Fail("dereceli ödül: günün ilki iki kez verildi");
            if (o3.tuy != Gear.DER_TUY_M || o3.xp != Gear.DER_XP_M) Fail("dereceli ödül: yenilgi " + o3.tuy + "/" + o3.xp);
            if (o4.tuy != Gear.DER_TUY_M) Fail("dereceli ödül: erken hükmen galibiyet tam ödül aldı");
            if (o5.tuy != Gear.DER_TUY_G) Fail("dereceli ödül: geç hükmen galibiyet tam ödül almadı");
            if (o6.tuy != 0 || o6.xp != 0 || g.eko.tuy != t0) Fail("dereceli ödül: kendi çekilmem ödül verdi");
            // Çevrimdışı 11 sayılık maçtan az kalmalı (anlaşmalı dereceli en kârlı yol olmasın).
            var h = new Gear(new BellekKayit(), 0); h.eko.gun = gun.Year + "-" + gun.Month + "-" + gun.Day; var hz = h.Odul(true, false, 11, true, 0, 0, gun);
            if (Gear.DER_TUY_G >= hz.tuy || Gear.DER_TUY_M >= h.Odul(false, false, 11, true, 0, 0, gun).tuy) Fail("dereceli ödül hızlı maçtan yüksek: " + Gear.DER_TUY_G + " / " + hz.tuy);
            Console.WriteLine("dereceli ödül: galibiyet " + Gear.DER_TUY_G + " Tüy, yenilgi " + Gear.DER_TUY_M + " (hızlı maç 11 sayı " + hz.tuy + ")");
        }
        // e) Online'da aldatma seviye kapısı yok (ekipman herkes için nötr); çevrimdışında kapı durur.
        foreach (var t in Aldatma.Liste)
        {
            var M = HileSahne(t, t.sv - 1, HILE_IYI, 1); M.uzak = new UzakBag();
            var D = M.HileDenetle(t); if (D.neden == "seviye") Fail(t.id + ": online maçta seviye kapısı duruyor");
        }
    }

    // Lig (Core/Lig): Glicko-2 Glickman'ın örneğine uyar; gerçek beceri farkında puan doğru sıralanır; kupa kazanınca artar,
    // lig tabanının altına inmez; yerleştirme 5 maç; sezon sonu yumuşak sıfırlama; kayıt gidiş-dönüş.
    static void Ligler()
    {
        // Glickman 2012 örneği: 1500/200 oyuncu, 1400/30 (kazandı), 1550/100 (kaybetti), 1700/300 (kaybetti) → ~1464/151.5.
        // Bizim dönem tek maç; aynı üç maçı sırayla uygulayınca yön ve büyüklük yakın olmalı (tam eşitlik dönemli hesapta).
        var a = new LigDurum { r = 1500, rd = 200 }; var tek = new LigDurum { r = 1500, rd = 200 };
        Lig.Sonuc(tek, new LigDurum { r = 1400, rd = 30 }, true);
        if (!(tek.r > 1500 && tek.rd < 200)) Fail("Glicko: zayıfı yenmek puanı artırmalı, belirsizliği azaltmalı");
        Lig.Sonuc(a, new LigDurum { r = 1400, rd = 30 }, true); Lig.Sonuc(a, new LigDurum { r = 1550, rd = 100 }, false); Lig.Sonuc(a, new LigDurum { r = 1700, rd = 300 }, false);
        if (Math.Abs(a.r - 1464) > 25 || Math.Abs(a.rd - 151.5) > 25) Fail("Glicko örneği: " + a.r.ToString("0") + "/" + a.rd.ToString("0") + " (beklenen ~1464/151)");
        // Sıralama: 40 oyuncu, gerçek beceri 1000…2000; her maçta yakın puanlı iki oyuncu eşleşir, kazanma gerçek beceriden.
        var rr = new Random(5); int N = 40; var gercek = new double[N]; var D = new LigDurum[N];
        for (int i = 0; i < N; i++) { gercek[i] = 1000 + 1000.0 * i / (N - 1); D[i] = new LigDurum(); }
        for (int k = 0; k < 6000; k++)
        {
            int i = rr.Next(N), j = i; int en = int.MaxValue;
            for (int t = 0; t < 6; t++) { int c = rr.Next(N); int f = (int)Math.Abs(D[c].r - D[i].r); if (c != i && f < en) { en = f; j = c; } }
            if (j == i) continue;
            bool kaz = rr.NextDouble() < 1 / (1 + Math.Pow(10, (gercek[j] - gercek[i]) / 400));
            int kupaOnce = D[i].kupa, tabanOnce = D[i].taban; var Di = new LigDurum { r = D[i].r, rd = D[i].rd };
            Lig.Sonuc(D[i], D[j], kaz); Lig.Sonuc(D[j], Di, !kaz);
            if (D[i].Yerlesti && D[i].mac > Lig.YERLESTIRME) { if (kaz && D[i].kupa <= kupaOnce) Fail("kazanınca kupa artmadı"); if (D[i].kupa < tabanOnce) Fail("kupa lig tabanının altına indi"); }
        }
        int ters = 0, cift = 0; for (int i = 0; i < N; i++) for (int j = i + 1; j < N; j++) { cift++; if (D[i].r > D[j].r) ters++; }
        double tersOran = (double)ters / cift;
        Console.WriteLine("lig: 40 oyuncu 6000 maç, sıralama ters çift %" + (100 * tersOran).ToString("0.0") + ", en düşük " + Lig.Ad(D[0].kupa) + " (" + D[0].kupa + "), en yüksek " + Lig.Ad(D[N - 1].kupa) + " (" + D[N - 1].kupa + ")");
        if (tersOran > .08) Fail("lig sıralaması gerçek beceriyi izlemiyor");
        if (Lig.LigNo(D[N - 1].kupa) <= Lig.LigNo(D[0].kupa)) Fail("en iyi oyuncu en zayıfla aynı ligde");
        // Yerleştirme: ilk 5 maç kupa göstermez
        var y = new LigDurum(); for (int i = 0; i < 4; i++) if (Lig.Sonuc(y, new LigDurum(), true) != 0 || y.Yerlesti) Fail("yerleştirmede kupa farkı gösterildi");
        Lig.Sonuc(y, new LigDurum(), true); if (!y.Yerlesti || y.kupa <= 0) Fail("yerleştirme sonrası başlangıç kupası yok");
        // Kademe ve ad
        // 2026-12-27 lig ilerleme çubuğu (Çevrimiçi "Salon"): her kupada bas <= kupa < son, son bir sonraki basamağın adı; Şampiyon'da üstü yok
        for (int kk = 0; kk <= 3000; kk++) { int lb, ls; bool lv = Lig.Basamak(kk, out lb, out ls); if (lv ? kk < lb || kk >= ls || Lig.Ad(ls) == Lig.Ad(kk) || Lig.Ad(ls - 1) != Lig.Ad(kk) || Lig.Ad(lb) != Lig.Ad(kk) : Lig.LigNo(kk) != Lig.LIGLER.Length - 1) { Fail("lig basamağı " + kk + ": " + lb + "–" + ls + " " + Lig.Ad(kk)); break; } }
        if (Lig.Ad(0) != "Bronz III" || Lig.Ad(299) != "Bronz I" || Lig.Ad(300) != "Gümüş III" || Lig.Ad(2600) != "Şampiyon") Fail("lig adları: " + Lig.Ad(0) + ", " + Lig.Ad(299) + ", " + Lig.Ad(300) + ", " + Lig.Ad(2600));
        // Sezon sonu: %60, rozet döner
        var z = new LigDurum { mac = 20, kupa = 1900, taban = 1800, enYuksekLig = 4 }; int rozet = Lig.SezonBitir(z);
        if (rozet != 4 || z.kupa != 1140 || z.taban != 700) Fail("sezon sonu: rozet " + rozet + " kupa " + z.kupa + " taban " + z.taban);
        var g = Lig.Oku(Lig.Yaz(D[7])); if (Math.Abs(g.r - D[7].r) > .01 || g.kupa != D[7].kupa || g.taban != D[7].taban || g.mac != D[7].mac) Fail("lig kaydı gidiş-dönüş");
        if (Lig.Oku("bozuk").r != 1500) Fail("bozuk lig kaydı varsayılana dönmeli");
    }

    // Lig sezonu (2026-12-14, Core/Sezon): takvim herkese aynı (28 gün, 2026-12-14 UTC); eski kayıt (sezon -1) ilk denetimde
    // kesilmez; biten sezonda kupa %60, ödül en yüksek lige göre ve yalnız ilk biten sezona; saat geri alınınca dokunulmaz;
    // hiç oynamayan oyuncu yeni sezonda ödül almaz (rozet -1). Kayıt 8 alan, eski 7 alanlı okunur. Lig iCloud görüntüsünde,
    // kopya seçimi XP değil dereceli maç sayısıyla (LigSec).
    static void Sezonlar()
    {
        var t0 = new DateTime(2026, 12, 14, 0, 0, 0, DateTimeKind.Utc);
        if (Sezon.No(t0) != 0 || Sezon.No(t0.AddDays(27.99)) != 0 || Sezon.No(t0.AddDays(28)) != 1 || Sezon.No(t0.AddSeconds(-1)) != -1) Fail("sezon: numara");
        if (Sezon.Bitis(0) != t0.AddDays(28) || Sezon.Kalan(t0.AddDays(27)) != TimeSpan.FromDays(1)) Fail("sezon: bitiş/kalan");
        if (Sezon.Odul(-1) != 0 || Sezon.Odul(0) != 50 || Sezon.Odul(5) != 500 || Sezon.Odul(99) != 500) Fail("sezon: ödül tablosu");
        // eski kayıt: sezon yazılır, kupa aynı, ödül yok
        var e = Lig.Oku("1600;80;0.06;1900;1800;20;4"); if (e.sezon != -1) Fail("sezon: 7 alanlı kayıt -1 okunmalı");
        var d = Sezon.Denetle(e, t0.AddDays(3)); if (!d.degisti || d.tuy != 0 || e.kupa != 1900 || e.sezon != 0) Fail("sezon: eski kayıt ilk denetimde kesilmemeli");
        if (Sezon.Denetle(e, t0.AddDays(10)).degisti) Fail("sezon: aynı sezonda değişmemeli");
        // sezon biter
        d = Sezon.Denetle(e, t0.AddDays(30));
        if (d.biten != 0 || d.rozet != 4 || d.tuy != 350 || e.kupa != 1140 || e.taban != 700 || e.sezon != 1 || e.enYuksekLig != -1) Fail("sezon: bitiş " + d.rozet + " " + d.tuy + " " + e.kupa);
        // oynamadan bir sezon daha: ödül yok, kupa yine %60
        d = Sezon.Denetle(e, t0.AddDays(58)); if (d.tuy != 0 || e.kupa != 684 || e.sezon != 2) Fail("sezon: oynamayan ödül almamalı");
        // saat geri: dokunma
        if (Sezon.Denetle(e, t0.AddDays(1)).degisti || e.sezon != 2) Fail("sezon: saat geri alınınca geri sarılmamalı");
        // çok sezon atlama: tek ödül
        var u = new LigDurum { mac = 30, kupa = 2600, taban = 2500, enYuksekLig = 5, sezon = 0 };
        d = Sezon.Denetle(u, t0.AddDays(28 * 5 + 1)); if (d.tuy != 500 || u.sezon != 5 || u.kupa >= 2600 * .6) Fail("sezon: çok sezon atlama " + d.tuy + " " + u.kupa);
        // yeni sezonda oynayan rozet alır
        var o = new LigDurum { mac = 10, kupa = 800, taban = 700, enYuksekLig = -1, sezon = 3 }; Lig.Sonuc(o, new LigDurum(), true);
        if (o.enYuksekLig != Lig.LigNo(o.kupa)) Fail("sezon: yeni sezonda ilk maç rozet yazmalı");
        // kayıt gidiş-dönüş
        var g = Lig.Oku(Lig.Yaz(o)); if (g.sezon != 3 || g.enYuksekLig != o.enYuksekLig) Fail("sezon: kayıt gidiş-dönüş");
        // bulut: lig görüntüde, LigSec mac > sezon > yerel
        if (Array.IndexOf(BulutKayit.METIN, Lig.ANAHTAR) < 0) Fail("bulut: lig buluta gitmeli");
        Func<string, string> gor = lig => BulutKayit.Goruntu(k => k == Lig.ANAHTAR ? lig : k == "tuytop_ekonomi" ? "{\"tuy\":5,\"xp\":100}" : null, k => null);
        string az = Lig.Yaz(new LigDurum { mac = 3, sezon = 1 }), cok = Lig.Yaz(new LigDurum { mac = 9, sezon = 1 }), yeni = Lig.Yaz(new LigDurum { mac = 3, sezon = 2 });
        if (BulutKayit.LigSec(az, gor(cok)) != cok || BulutKayit.LigSec(cok, gor(az)) != cok) Fail("bulut: çok maçlı lig kazanmalı");
        if (BulutKayit.LigSec(az, gor(yeni)) != yeni || BulutKayit.LigSec(az, gor(az)) != az) Fail("bulut: eşit maçta yeni sezon, yine eşitse yerel");
        if (BulutKayit.LigSec(null, gor(az)) != az || BulutKayit.LigSec(az, gor(null)) != az || BulutKayit.LigSec(az, null) != az) Fail("bulut: lig yoksa olan kalmalı");
        var ac = new Dictionary<string, string>(); BulutKayit.Ac(gor(cok), (k, v) => ac[k] = v, (k, v) => { });
        if (!ac.ContainsKey(Lig.ANAHTAR) || ac[Lig.ANAHTAR] != cok) Fail("bulut: lig yeni cihaza açılmalı");
        Console.WriteLine("sezon: 28 gün, ödül " + string.Join("/", Sezon.ODUL) + " Tüy, eski kayıt kesilmez, lig iCloud'da");
    }

    // 2026-12-19 koleksiyon albümü (Core/Koleksiyon): sayım Dolap'la aynı, set ödülü yalnız tamamken ve bir kez, alınan ödül/rozet
    // ekonomi kaydının acik listesinde gidiş-dönüş ve iCloud görüntüsünde kalır, eski kayıt (satırsız) bozulmaz, set unvanı yalnız
    // ödülle gelir, sezon rozeti sezon başına bir, ödül tablosu (varsayılan, onaylanmadı) değişince burası da değişir.
    // 2026-12-23 Dolap'tan kaldırılan dokuz eşya (karakter.json "emekli"): Tüy bir kez iade, eski kayıt ve kombin açılır, rakiplerin görünüşü kaymaz.
    static void Emekliler()
    {
        var E = Kozmetik.Emekliler; if (E.Length != 9) Fail("emekli: 9 eşya beklenir, " + E.Length); int hepsi = 0;
        foreach (var e in E)
        {
            hepsi += e.fiyat; if (e.fiyat <= 0) Fail("emekli: fiyat yok " + e.id); if (Kozmetik.Bul(e.kat, e.id) != null) Fail("emekli: hâlâ listede " + e.id); if (Kozmetik.Bul(e.kat, e.yerine) == null) Fail("emekli: benzeri yok " + e.id);
        }
        // eski sürümün kaydı: dördü satın alınmış (biri bıyığın eski "yuz" satırıyla), biri sandıktan; başka eşyalar ve sayaçlar da var
        var k = new BellekKayit(); k.Set("tuytop_ekonomi", "{\"tuy\":120,\"xp\":9000,\"gun\":\"\",\"esit\":false,\"sv\":{},\"acik\":[\"sapka:boynuz\",\"sapka:viking\",\"sac_model:alev\",\"yuz:pos_biyik\",\"ayak:tombul_taban\",\"sandik:1\",\"rozet:0:2\"]}");
        var g = new Gear(k, 0); int adet, ver = Kozmetik.EmekliIade(g, out adet); int bek = 950 + 1200 + 200 + 250;
        if (ver != bek || adet != 4 || g.eko.tuy != 120 + bek) Fail("emekli: iade " + ver + " (" + adet + " eşya), beklenen " + bek);
        if (Kozmetik.EmekliIade(g, out adet) != 0 || adet != 0 || g.eko.tuy != 120 + bek) Fail("emekli: aynı oturumda iki kez iade");
        var g2 = new Gear(k, 0); if (g2.eko.tuy != 120 + bek || Kozmetik.EmekliIade(g2, out adet) != 0) Fail("emekli: ikinci açılışta iki kez iade ya da iade kaydedilmedi");
        if (!g2.eko.acik.Contains("sapka:boynuz") || !g2.eko.acik.Contains("sapka:viking") || !g2.eko.acik.Contains("sandik:1") || !g2.eko.acik.Contains("rozet:0:2")) Fail("emekli: eski satır kayboldu");
        // takılı olan varsayılana döner, sahip sayılmaz, Tüy düşmez
        foreach (var e in E) if (Kozmetik.Koru(g2, e.kat, e.id) != Kozmetik.Varsayilan(e.kat) || Kozmetik.Sahip(g2, e.kat, e.id) || !Kozmetik.EmekliMi(e.kat, e.id) || Kozmetik.Al(g2, e.kat, e.id, null)) Fail("emekli: takılı eşya " + e.id);
        if (Kozmetik.Koru(g2, Kozmetik.SAPKA, "viking") != "viking") Fail("emekli: kalan eşya da düştü"); if (!Kozmetik.EmekliMi(Kozmetik.YUZ, "pos_biyik") || Kozmetik.EmekliMi(Kozmetik.SEVINC, "yildiz")) Fail("emekli: kombin ayıklaması");
        string y = "pos_biyik", b = Kozmetik.Varsayilan(Kozmetik.BIYIK); Kozmetik.Tasi(ref y, ref b); if (Kozmetik.Koru(g2, Kozmetik.YUZ, y) != Kozmetik.Varsayilan(Kozmetik.YUZ)) Fail("emekli: eski yüz alanındaki bıyık");
        // iCloud: iade edilmiş görüntü yeni cihazda yeniden iade etmez; iade öncesi görüntü bir kez eder
        string gor = BulutKayit.Goruntu(x => k.Get(x), x => null); var bk = new BellekKayit(); BulutKayit.Ac(gor, (x, v) => bk.Set(x, v), (x, v) => { }); if (Kozmetik.EmekliIade(new Gear(bk, 0), out adet) != 0) Fail("emekli: buluttan gelen kopyada ikinci iade");
        // hiçbirine sahip olmayan ve yeni oyuncu: iade ve kayıt değişikliği yok
        var yk = new BellekKayit(); var yg = new Gear(yk, 0); string once = yk.Get("tuytop_ekonomi"); if (Kozmetik.EmekliIade(yg, out adet) != 0 || yk.Get("tuytop_ekonomi") != once) Fail("emekli: yeni oyuncuya iade");
        foreach (var kat in Kozmetik.KAT) if (kat == "iade") Fail("emekli: önek kategori adı"); foreach (var yu in Gear.MODEL_YUVA) if (yu == "iade") Fail("emekli: önek yuva adı");
        // set: Geleneksel 14 eşya; hepsi alınınca tamamlanır. Sandıktan kaldırılan çıkmaz.
        var gel = Koleksiyon.Set(g2, "gelenek"); if (gel.toplam != 14) Fail("emekli: Geleneksel set " + gel.toplam); foreach (var kat in Koleksiyon.SAYILAN) foreach (var o in Kozmetik.Liste(kat)) if (o.koleksiyon == "gelenek") g2.eko.acik.Add(kat + ":" + o.id); if (!Koleksiyon.Set(g2, "gelenek").Tamam) Fail("emekli: set tamamlanmıyor");
        for (int no = 1; no < 60; no++) { var ic = GorevSandik.Icerik(g2, no); if (ic.Esya && Kozmetik.EmekliMi(ic.kat, ic.oge.id)) Fail("emekli: sandıkta " + ic.oge.id); }
        // eski sürümlü rakibin kartı: kaldırılan eşya elenir, kalan alanlar durur
        var kart = OyuncuKarti.Oku("1|Ali|5|1|oyuncak|yok|sapka=boynuz,sac_model=ananas,sirt=" + Kozmetik.Liste(Kozmetik.SIRT)[1].id); if (kart == null || kart.gorunus.ContainsKey(Kozmetik.SAPKA) || kart.gorunus.ContainsKey(Kozmetik.SAC)) Fail("emekli: eski sürüm kartı");
        // rakip kurası: kaldırma öncesi liste, yalnız kaldırılanların yerinde benzeri
        const string SAC0 = "kisa,yan,atkuyrugu,kazima,kel,topuz,anime,orgu,afro,rasta,mullet,mohikan,kirpi,iki_orgu,uzay,pompadur,ananas,kase,dalgali,perde,kut_bob,duz_tepe,daginik,kivircik,bukle,kalp_topuz,anten,brokoli,ibik,spagetti,ruzgar,gokkusagi,bulut,alev,tuy_topuz,yildirim", SAPKA0 = "yok,kep,kep_ters,bere,kedi,kulaklik,tavsan,ayi,seytan,buyucu,yildiz,demir,boynuz,sovalye,tac,kapson,kemik_buyucu,hale,pervane,tencere,mantar,kaktus,ordek,top_sapka,simit,ufo,noel_sapka,geyik,hediye_sapka,isik_tac,kardan_sapka,cam_agaci,orumcek,hayalet,balkabagi,cicek_tac,kurbaga,tek_boynuz,kirmizi_baslik,fes,hasir,viking,sombrero,kavuk,dondurma,cupcake,dev_tuy";
        foreach (var q in new[] { new[] { Kozmetik.SAC, SAC0 }, new[] { Kozmetik.SAPKA, SAPKA0 } })
        {
            var bek2 = q[1].Split(',').Select(i => { var e = Array.Find(E, z => z.kat == q[0] && z.id == i); return e != null ? e.yerine : i; }); if (string.Join(",", bek2) != string.Join(",", Rakipler.KuraListe(q[0]))) Fail("emekli: rakip kurası kaydı (" + q[0] + ")");
        }
        // 500 oyuncunun 40'ar üretilmiş rakibi: hiçbiri kaldırılan ya da listede olmayan saç ve şapka takmaz
        int th = Rakipler.Tohum; for (int o = 0; o < 500; o++) { Rakipler.Tohum = o * 7919 + 13; for (int i = 0; i < 40; i++) { var r = Rakipler.Kimlik(i).gor; if (r.sac != null && Kozmetik.Bul(Kozmetik.SAC, r.sac) == null) Fail("emekli: rakipte olmayan saç " + r.sac); if (r.sapka != null && Kozmetik.Bul(Kozmetik.SAPKA, r.sapka) == null) Fail("emekli: rakipte olmayan şapka " + r.sapka); } } Rakipler.Tohum = th;
        Console.WriteLine("emekli: 9 eşya, hepsine sahip olana iade " + hepsi + " Tüy; eski kayıt, bulut kopyası, set, sandık, kart, rakip kurası ve 20 bin rakip tamam");
    }

    static void Koleksiyonlar()
    {
        if (Koleksiyon.SET_TUY.Length != Koleksiyon.SET_ID.Length || Koleksiyon.SET_AD.Length != Koleksiyon.SET_ID.Length) Fail("koleksiyon: set tabloları eşit uzunlukta değil");
        if (string.Join(",", Koleksiyon.SET_TUY) != "800,500,500,600,300,100") Fail("koleksiyon: set Tüy tablosu değişti (varsayılan; değiştiren bu satırı da günceller)");
        // her set karakter.json'da en az bir eşya taşır, her setin bir unvanı var, unvanlar kariyer unvanlarından önce
        var k = new BellekKayit(); var g = new Gear(k, 0); Koleksiyon.GearKaynak = () => g;
        int yerel = Array.FindIndex(Karakter.Unvanlar, u => u.id == "yerel");
        foreach (var id in Koleksiyon.SET_ID)
        {
            var d = Koleksiyon.Set(g, id); if (d.toplam <= 0) Fail("koleksiyon: boş set " + id);
            int ui = Array.FindIndex(Karakter.Unvanlar, u => u.set == id); if (ui < 0) Fail("koleksiyon: unvanı yok " + id); else if (ui > yerel) Fail("koleksiyon: set unvanı kariyer unvanından sonra (gösterilen unvan değişirdi) " + id);
        }
        // sayım: genel toplam = kategori sayımlarının toplamı (Kozmetik.Sayim, Sevinç/Maç sonu ortak hareket bir kez)
        int gs, gt; Koleksiyon.Genel(g, out gs, out gt); int ts = 0, tt = 0; foreach (var kat in Koleksiyon.SAYILAN) { int a, b; Kozmetik.Sayim(g, kat, out a, out b); ts += a; tt += b; }
        if (gs != ts || gt != tt || gt < 100) Fail("koleksiyon: genel sayım " + gs + "/" + gt);
        int y0 = Koleksiyon.Yuzde(g); if (y0 < 0 || y0 >= 100) Fail("koleksiyon: yeni oyuncu yüzdesi " + y0);
        // eksik set: ödül yok
        int tuy0 = g.eko.tuy; if (Koleksiyon.OdulAl(g, "kort") != 0 || g.eko.tuy != tuy0) Fail("koleksiyon: eksik sete ödül verildi");
        if (Karakter.Kazanildi(Array.Find(Karakter.Unvanlar, u => u.set == "kort"), new Ilerleme(), 30, 0)) Fail("koleksiyon: alınmamış set unvanı kazanılmış göründü");
        // kort setini tamamla (ücretli eşyalar acik'e; seviye kapısı sahipliği etkilemez)
        foreach (var kat in Koleksiyon.SAYILAN) foreach (var o in Kozmetik.Liste(kat)) if (o.koleksiyon == "kort") g.eko.acik.Add(kat + ":" + o.id);
        var kd = Koleksiyon.Set(g, "kort"); if (!kd.Tamam || kd.alindi) Fail("koleksiyon: kort tamam görünmedi " + kd.sahip + "/" + kd.toplam);
        if (Koleksiyon.Bekleyen(g) != 1) Fail("koleksiyon: bekleyen ödül 1 olmalı");
        int ver = Koleksiyon.OdulAl(g, "kort");
        if (ver != 100 || g.eko.tuy != tuy0 + 100 || !Koleksiyon.Set(g, "kort").alindi || Koleksiyon.Bekleyen(g) != 0) Fail("koleksiyon: ödül verilmedi/işaretlenmedi " + ver);
        if (Koleksiyon.OdulAl(g, "kort") != 0 || g.eko.tuy != tuy0 + 100) Fail("koleksiyon: aynı set ödülü iki kez verildi");
        if (!Karakter.Kazanildi(Array.Find(Karakter.Unvanlar, u => u.set == "kort"), new Ilerleme(), 1, 0)) Fail("koleksiyon: set unvanı ödülle gelmedi");
        // kayıt: aynı EkoYaz'da Tüy + işaret; yeniden açılan Gear (yeni oturum) aynısını görür
        var g2 = new Gear(k, 0); if (!Koleksiyon.OdulAlindi(g2, "kort") || g2.eko.tuy != g.eko.tuy) Fail("koleksiyon: ödül kaydı gidiş-dönüşte kayboldu");
        // çerçeve: alınmış set geçerli, alınmamış set çizilmez
        var p = new Ilerleme(); p.Cerceve = "kort"; if (Koleksiyon.Cerceve(g2, p) != "kort") Fail("koleksiyon: çerçeve geçerli değil");
        p.Cerceve = "yilbasi"; if (Koleksiyon.Cerceve(g2, p) != null) Fail("koleksiyon: alınmamış setin çerçevesi çizildi");
        var p2 = Ilerleme.Oku(p.Yaz(), 0, false); if (p2.Cerceve != "yilbasi") Fail("koleksiyon: çerçeve seçimi ilerleme kaydında kalmadı");
        // sezon rozeti: sezon başına bir, bozuk satır yok sayılır, en yeni önce
        if (!Koleksiyon.RozetEkle(g2, 0, 2) || Koleksiyon.RozetEkle(g2, 0, 4) || !Koleksiyon.RozetEkle(g2, 1, 4) || Koleksiyon.RozetEkle(g2, 2, 9) || Koleksiyon.RozetEkle(g2, -1, 1)) Fail("koleksiyon: rozet ekleme kuralı");
        g2.eko.acik.Add("rozet:x:1"); g2.eko.acik.Add("rozet:3"); g2.EkoYaz();
        var rl = Koleksiyon.Rozetler(new Gear(k, 0)); if (rl.Count != 2 || rl[0].sezon != 1 || rl[0].lig != 4 || rl[1].lig != 2 || Koleksiyon.EnIyiRozet(new Gear(k, 0)) != 4) Fail("koleksiyon: rozet listesi " + rl.Count);
        // satırlar hiçbir sahiplik/ekipman kuralına karışmaz (kat:id çakışması yok)
        foreach (var kat in Kozmetik.KAT) if (kat == "rozet" || kat == "set_odul") Fail("koleksiyon: önek bir kozmetik kategorisiyle çakışıyor");
        foreach (var y in Gear.MODEL_YUVA) if (y == "rozet" || y == "set_odul") Fail("koleksiyon: önek bir ekipman yuvasıyla çakışıyor");
        // eski kayıt (satırsız acik): okunur, ödül/rozet yok, yazınca satır eklenmez
        var ek = new BellekKayit(); ek.Set("tuytop_ekonomi", "{\"tuy\":250,\"xp\":900,\"acik\":[\"sapka:yok\"]}");
        var ge = new Gear(ek, 0); if (Koleksiyon.Rozetler(ge).Count != 0 || Koleksiyon.Cerceveler(ge).Count != 0 || ge.eko.tuy != 250) Fail("koleksiyon: eski kayıt okunamadı");
        ge.EkoYaz(); if (ek.Get("tuytop_ekonomi").Contains("rozet:") || ek.Get("tuytop_ekonomi").Contains("set_odul:")) Fail("koleksiyon: eski kayda satır eklendi");
        // iCloud: ekonomi görüntüde; rozet ve ödül satırı yeni cihaza açılır
        string gor = BulutKayit.Goruntu(x => k.Get(x), x => null); var ac = new Dictionary<string, string>(); BulutKayit.Ac(gor, (x, v) => ac[x] = v, (x, v) => { });
        var bk = new BellekKayit(); foreach (var kv in ac) bk.Set(kv.Key, kv.Value); var gb = new Gear(bk, 0);
        if (!Koleksiyon.OdulAlindi(gb, "kort") || Koleksiyon.Rozetler(gb).Count != 2) Fail("koleksiyon: iCloud görüntüsünde ödül/rozet yok");
        Koleksiyon.GearKaynak = null;
        Console.WriteLine("koleksiyon: genel " + gs + "/" + gt + " (%" + y0 + "), " + Koleksiyon.SET_ID.Length + " set, ödül Tüy " + string.Join("/", Koleksiyon.SET_TUY) + " (varsayılan, onaylanmadı), rozet sezon başına bir, kayıt acik listesinde");
    }

    // 2026-12-20 görev sandığı (Core/GorevSandik, öneri #7): ilerleme görev sayısından, sıfırlanmaz, taşan çentik kalır; içerik
    // belirlenimli ve önizlemeyle aynı; aynı sandık iki kez açılmaz; ödül ve işaret aynı yazımda; eski sürüm kaydı ve iCloud.
    static void GorevSandiklari()
    {
        int K = GorevSandik.KAPASITE;
        if (K != 12 || GorevSandik.FIYAT_TAVAN != 300 || GorevSandik.TUY != 200) Fail("sandık: sayılar değişti (yasin 20 Ara: 12 görev, 300 Tüy; değiştiren bu satırı da günceller)");
        foreach (var kat in Kozmetik.KAT) if (kat == "sandik" || kat == "sandik_bas") Fail("sandık: önek bir kozmetik kategorisiyle çakışıyor");
        foreach (var y in Gear.MODEL_YUVA) if (y == "sandik" || y == "sandik_bas") Fail("sandık: önek bir ekipman yuvasıyla çakışıyor");
        if (Array.IndexOf(GorevSandik.KATLAR, Kozmetik.SMAC) >= 0 || Array.IndexOf(GorevSandik.KATLAR, Kozmetik.MODEL) >= 0) Fail("sandık: satılmayan/tavan üstü kategori");
        // yeni oyuncu: 0 görev, başlangıç 0
        var k = new BellekKayit(); var g = new Gear(k, 0);
        if (GorevSandik.Icerik(g, 1).Esya || GorevSandik.Icerik(g, 1).tuy != GorevSandik.TUY) Fail("sandık: Sv 1'de uygun eşya yok, Tüy olmalı");
        for (int L = 1; L < 5; L++) g.eko.xp += Gear.SvEsik(L); g.EkoYaz();   // Sv 5: ucuz eşyalar açık
        if (!GorevSandik.Baslat(g, 0) || GorevSandik.Baslat(g, 5) || GorevSandik.Bas(g) != 0) Fail("sandık: başlangıç bir kez yazılmalı");
        if (GorevSandik.Ilerleme(g, 0) != 0 || GorevSandik.Hazir(g, 0) || GorevSandik.Ac(g, 0) != null) Fail("sandık: boş sandık açıldı");
        if (GorevSandik.Ilerleme(g, K - 1) != K - 1 || GorevSandik.Hazir(g, K - 1)) Fail("sandık: eksik sandık hazır göründü");
        if (GorevSandik.Ilerleme(g, K) != K || GorevSandik.Bekleyen(g, K) != 1) Fail("sandık: dolu sandık");
        // iki dolu sandık birikir, taşan çentik kaybolmaz
        int n = 2 * K + 5; if (GorevSandik.Bekleyen(g, n) != 2 || GorevSandik.Ilerleme(g, n) != K) Fail("sandık: birikme");
        // önizleme = açılış (belirlenimli; aynı kayıtta aynı sonuç), uygun eşya kuralı
        var on = GorevSandik.Icerik(g, GorevSandik.Siradaki(g)); var on2 = GorevSandik.Icerik(new Gear(k, 0), 1);
        if (!on.Esya || on2.oge == null || on.oge.id != on2.oge.id || on.kat != on2.kat) Fail("sandık: önizleme belirlenimli değil");
        if (on.Esya && (on.oge.fiyat <= 0 || on.oge.fiyat > GorevSandik.FIYAT_TAVAN || on.oge.sv > g.Seviye() || Kozmetik.Sahip(g, on.kat, on.oge.id))) Fail("sandık: uygunsuz eşya " + on.oge.id);
        int tuy0 = g.eko.tuy; var ac = GorevSandik.Ac(g, n);
        if (ac == null || !ac.Esya || ac.oge.id != on.oge.id || !Kozmetik.Sahip(g, ac.kat, ac.oge.id) || g.eko.tuy != tuy0) Fail("sandık: açılış önizlemeyi vermedi");
        if (GorevSandik.Acilan(g) != 1 || GorevSandik.Bekleyen(g, n) != 1 || GorevSandik.Ilerleme(g, n) != K) Fail("sandık: açılış sonrası sayım");
        var ac2 = GorevSandik.Ac(g, n); if (ac2 == null || GorevSandik.Bekleyen(g, n) != 0 || GorevSandik.Ilerleme(g, n) != 5) Fail("sandık: taşan çentik kayboldu");
        if (GorevSandik.Ac(g, n) != null) Fail("sandık: aynı sandık iki kez açıldı");
        if (ac2 != null && ac2.Esya && ac.Esya && ac2.kat + ac2.oge.id == ac.kat + ac.oge.id) Fail("sandık: aynı eşya iki kez");
        // kayıt: yeni oturum aynısını görür; görev sayısı açılanların gerisinde kalırsa (eski bulut kopyası) 0'da durur
        var g2 = new Gear(k, 0); if (GorevSandik.Acilan(g2) != 2 || GorevSandik.Ilerleme(g2, n) != 5 || !Kozmetik.Sahip(g2, ac.kat, ac.oge.id)) Fail("sandık: kayıt gidiş-dönüşte kayboldu");
        if (GorevSandik.Ilerleme(g2, 3) != 0 || GorevSandik.Hazir(g2, 3)) Fail("sandık: geri kalan görev sayısı eksi ilerleme verdi");
        // eski oyuncu: önceden 40 görev → bir sandık dolu başlar, fazlası verilmez
        var ke = new BellekKayit(); ke.Set("tuytop_ekonomi", "{\"tuy\":250,\"xp\":900,\"acik\":[\"sapka:yok\"]}"); var ge = new Gear(ke, 0);
        if (GorevSandik.Ilerleme(ge, 40) != K || GorevSandik.Bekleyen(ge, 40) != 1) Fail("sandık: başlatılmamış önizleme");
        GorevSandik.Baslat(ge, 40); if (GorevSandik.Bas(ge) != 40 - K || GorevSandik.Bekleyen(ge, 40) != 1) Fail("sandık: eski oyuncu başlangıcı " + GorevSandik.Bas(ge));
        // uygun eşya kalmayınca Tüy
        foreach (var kat in GorevSandik.KATLAR) foreach (var o in Kozmetik.Liste(kat)) if (o.fiyat > 0) ge.eko.acik.Add(kat + ":" + o.id);
        int t0 = ge.eko.tuy; var at = GorevSandik.Ac(ge, 40); if (at == null || at.Esya || at.tuy != GorevSandik.TUY || ge.eko.tuy != t0 + GorevSandik.TUY) Fail("sandık: eşya kalmayınca Tüy verilmedi");
        // iCloud görüntüsü: satırlar yeni cihaza gider
        string gor = BulutKayit.Goruntu(x => k.Get(x), x => null); var acm = new Dictionary<string, string>(); BulutKayit.Ac(gor, (x, v) => acm[x] = v, (x, v) => { });
        var bk = new BellekKayit(); foreach (var kv in acm) bk.Set(kv.Key, kv.Value); if (GorevSandik.Acilan(new Gear(bk, 0)) != 2) Fail("sandık: iCloud görüntüsünde açılan sandık yok");
        // çeşitlilik: Sv 30 oyuncuda ilk 12 sandığın eşyası kaç kategoriye dağılıyor
        var kc = new BellekKayit(); var gc = new Gear(kc, 0); gc.eko.xp = Gear.Sv30Xp(); GorevSandik.Baslat(gc, 0); var cesit = new HashSet<string>(); int deger = 0;
        for (int i = 0; i < 12; i++) { var x = GorevSandik.Ac(gc, (i + 1) * K); if (x == null) { Fail("sandık: Sv 30 açılış"); break; } if (x.Esya) { cesit.Add(x.kat); deger += x.oge.fiyat; } else deger += x.tuy; }
        if (cesit.Count < 4) Fail("sandık: ilk 12 sandık " + cesit.Count + " kategoriye düştü (çeşitlilik)");
        Console.WriteLine("görev sandığı: " + K + " görev, eşya ≤ " + GorevSandik.FIYAT_TAVAN + " Tüy ya da " + GorevSandik.TUY + " Tüy (yasin onayı 20 Ara); Sv 30'da ilk 12 sandık " + cesit.Count + " kategori, ortalama değer " + deger / 12 + " Tüy");
    }

    // 2026-12-19 dereceli maç sonu anı (Core/LigAni): yerleşme, yerleşme bitti, kupa, kademe ±, terfi; lig çubuğu oranı.
    static void LigAnlari()
    {
        Func<int, int, int, LigDurum> D = (kupa, taban, mac) => new LigDurum { kupa = kupa, taban = taban, mac = mac };
        if (LigAni.Kur(false, 0, D(0, 0, 3), 0).tur != LigAniTur.Yerlesme) Fail("lig anı: yerleşme");
        if (LigAni.Kur(false, 0, D(820, 700, 5), 0).tur != LigAniTur.YerlesmeBitti) Fail("lig anı: yerleşme bitti");
        var t = LigAni.Kur(true, 690, D(712, 700, 9), 22); if (t.tur != LigAniTur.Terfi || t.ligOnce != 1 || t.ligSonra != 2 || t.fark != 22) Fail("lig anı: terfi " + t.tur);
        if (LigAni.Kur(true, 860, D(880, 700, 9), 20).tur != LigAniTur.KademeUst) Fail("lig anı: kademe üst (Altın III → II)");
        if (LigAni.Kur(true, 870, D(855, 700, 9), -15).tur != LigAniTur.KademeAlt) Fail("lig anı: kademe alt");
        if (LigAni.Kur(true, 720, D(744, 700, 9), 24).tur != LigAniTur.Kupa) Fail("lig anı: düz kupa");
        if (Math.Abs(LigAni.Oran(700)) > 1e-4 || Math.Abs(LigAni.Oran(950) - .5f) > 1e-4 || LigAni.Oran(3000) != 1 || LigAni.SonrakiTaban(2600) != -1 || LigAni.SonrakiTaban(800) != 1200) Fail("lig anı: çubuk oranı");
        // gerçek Lig.Sonuc ile: terfi eden maçın anı terfi der
        var a = new LigDurum { mac = 20, kupa = 1190, taban = 700, r = 1700, rd = 60 }; bool yer = a.Yerlesti; int once = a.kupa; int f = Lig.Sonuc(a, new LigDurum { r = 1800, rd = 60 }, true);
        var an = LigAni.Kur(yer, once, a, f); if (a.kupa < 1200 || an.tur != LigAniTur.Terfi || an.kupaSonra - an.kupaOnce != f) Fail("lig anı: Lig.Sonuc terfisi " + a.kupa + " " + an.tur);
        Console.WriteLine("lig anı: yerleşme, yerleşme bitti, kupa, kademe ±, terfi; çubuk lig tabanından sonraki lige");
    }

    // 2026-12-24 raket eli (yasin: "kullandığı raket elini seçebilmeli sağlak mı solak mı"; "bu sporun doğasında ... olacak şekilde").
    // Kapılar: (1) solağın her yan kararı (el, gövdeyi yan yana koyma, round-the-head, file klibi) sağlağın sahada aynalanmış
    // hâline eşit; (2) maçta forehand/backhand, klip çeşidi, ralli boyu ve sayı oranı iki elde aynı (güç farkı yok); (3) kart:
    // sağlakta tek bayt değişmez, solak döner, bilinmeyen el ve eski kart sağlak okunur; (4) bulut taşır, kayıt yokken yazmaz;
    // (5) online: karşı telefon eli bilmese de (eski sürüm) her vuruşun yeri, hızı ve her sayı bire bir aynı.
    static void Solaklar()
    {
        var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance; var mt = typeof(Match);
        var hs = mt.GetMethod("HitSide", F); var rth = mt.GetMethod("RthMu", F); var fk = mt.GetMethod("FileKlip", F); var M = new Match(3, new MatchOptions()); var r = new Random(5);
        M.s = new Shuttle(); int rthN = 0, bhN = 0; float enK = 0;
        for (int i = 0; i < 4000; i++)
            foreach (var who in new[] { "me", "op" })
            {
                float ox = (float)(r.NextDouble() * Court.CW), oy = (float)(r.NextDouble() * Court.L), sx = ox + (float)(r.NextDouble() * 3 - 1.5), sy = oy + (float)(r.NextDouble() * 2 - 1), sz = (float)(.2 + r.NextDouble() * 3);
                var sag = new Athlete { x = ox, y = oy }; var sol = new Athlete { x = Court.CW - ox, y = oy, el = -1 };
                string h = Match.HandOfPublic(sag, who, sx, sz); if (h != Match.HandOfPublic(sol, who, Court.CW - sx, sz)) { Fail("solak: el ayna değil"); return; }
                if (h == "back") bhN++;
                bool a = (bool)rth.Invoke(null, new object[] { sag, who, sx, sy, sz }), b = (bool)rth.Invoke(null, new object[] { sol, who, Court.CW - sx, sy, sz }); if (a != b) { Fail("solak: round-the-head ayna değil"); return; } if (a) rthN++;
                bool kl = r.NextDouble() < .2, lg = r.NextDouble() < .2; float it = (float)(r.NextDouble() * 1.2); var I = new Intercept { who = who, x = sx, y = sy, z = sz, t = it, side = float.NaN, overhead = sz > 1.95f, kill = kl, lunge = lg }; float ka = (float)hs.Invoke(M, new object[] { sag, who, I }); I.x = Court.CW - sx; I.side = float.NaN; float kb = (float)hs.Invoke(M, new object[] { sol, who, I });
                enK = Math.Max(enK, Math.Abs(ka + kb));
            }
        if (enK > 1e-4f || rthN == 0 || bhN == 0) Fail("solak: gövdenin topa göre yanı ayna değil (" + enK + ", rth " + rthN + ", bh " + bhN + ")");
        // Maç: 2 × 30 maç, aynı botla (vuruş kalitesi elden bağımsız): sayı oranı, ralli, backhand payı, klip çeşidi
        var oran = new float[2]; var ral = new float[2]; var bh = new float[2]; var klip = new[] { new HashSet<string>(), new HashSet<string>() };
        for (int e = 0; e < 2; e++)
        {
            int ben = 0, top = 0, hit = 0, back = 0, rl = 0; var zar = new Random(77);
            for (int m = 0; m < 30; m++)
            {
                var K = new Match(500 + m, new MatchOptions { target = 11, solak = e == 1 }); if (K.me.el != (e == 1 ? -1 : 1) || K.op.el != 1) { Fail("solak: seçilen el maça geçmedi"); return; }
                for (int g = 0; g < 60 * 60 * 12 && !K.over; g++)
                {
                    Bot(K, 1f / 60, .3, zar); K.Update(1f / 60); { string c; float ph; K.PickClip(K.me, true, out c, out ph); klip[e].Add(c); }
                    foreach (var v in K.events) { if (v.kind == Ev.Point) { top++; rl += (int)v.k; if (v.who == "me") ben++; } if (v.kind == Ev.Hit && v.who == "me") { hit++; if (K.me.hand == "back") back++; } }
                    K.events.Clear();
                }
            }
            oran[e] = (float)ben / top; ral[e] = (float)rl / top; bh[e] = (float)back / hit;
        }
        Console.WriteLine("raket eli (sağlak / solak): kazanılan sayı %" + (oran[0] * 100).ToString("0.0") + " / %" + (oran[1] * 100).ToString("0.0") + ", ralli " + ral[0].ToString("0.0") + " / " + ral[1].ToString("0.0") + ", backhand %" + (bh[0] * 100).ToString("0") + " / %" + (bh[1] * 100).ToString("0") + ", klip " + klip[0].Count + " / " + klip[1].Count);
        if (Math.Abs(oran[0] - oran[1]) > .07f || Math.Abs(ral[0] - ral[1]) > 3f || Math.Abs(bh[0] - bh[1]) > .08f) Fail("solak: maç sonucu iki elde farklı");
        foreach (var x in new[] { "chasse_r", "chasse_l", "clear", "bh_low", "low", "drive", "fwd", "smash" }) if (!klip[1].Contains(x)) Fail("solak: hiç görülmeyen klip " + x);
        // Kart
        var kr = new OyuncuKarti { ad = "Ada", seviye = 4, model = "oyuncak" }; string sagY = kr.Yaz(); kr.solak = true; string solY = kr.Yaz(); var oku = OyuncuKarti.Oku(solY);
        if (sagY.Contains("el=") || oku == null || !oku.solak || oku.ad != "Ada" || oku.gorunus.ContainsKey("el") || OyuncuKarti.Oku(sagY).solak) Fail("solak: kart gidiş-dönüş");
        foreach (var x in new[] { "el=sag", "el=", "el=iki", "el=SOL", "el" }) { var k = OyuncuKarti.Oku("1|Ali|5|1|oyuncak|yok|" + x + ",ten=dogal"); if (k == null || k.solak || !k.gorunus.ContainsKey("ten")) Fail("solak: bilinmeyen el sağlak okunmalı: " + x); }
        var eskiK = OyuncuKarti.Oku("1|Ali|5|1|oyuncak|yok|ten=dogal"); if (eskiK == null || eskiK.solak) Fail("solak: eski kart sağlak okunmalı");
        // Bulut: solak seçim yeni cihaza gelir; kaydı olmayan bulut yerel seçimi değiştirmez
        Func<string, string> bg = el => BulutKayit.Goruntu(k => k == "tuytop_el" ? el : k == "tuytop_ekonomi" ? "{\"tuy\":5,\"xp\":100}" : null, k => null); var ac = new Dictionary<string, string>();
        BulutKayit.Ac(bg("sol"), (k, v) => ac[k] = v, (k, v) => { }); if (!ac.ContainsKey("tuytop_el") || ac["tuytop_el"] != "sol") Fail("solak: seçim başka cihaza taşınmadı");
        ac.Clear(); BulutKayit.Ac(bg(null), (k, v) => ac[k] = v, (k, v) => { }); if (ac.ContainsKey("tuytop_el")) Fail("solak: kayıt yokken el yazıldı");
        // Online: A solak; B bir kez eli bilerek (yeni sürüm), bir kez bilmeyerek (eski sürüm)
        var iz = new[] { new List<float>(), new List<float>() }; var skor = new string[2]; float sapma = 0; int vur = 0, elFark = 0;
        for (int e = 0; e < 2; e++)
        {
            var zar = new Random(91);
            for (int m = 0; m < 4; m++)
            {
                var A = new Match(1900 + m, new MatchOptions { easy = m % 2 == 0, target = 7, uzak = true, uzakServis = "me", solak = true }); var B = new Match(1950 + m, new MatchOptions { easy = m % 2 == 0, target = 7, uzak = true, uzakServis = "op" });
                B.op.el = e == 0 ? -1 : 1; A.uzak.gecikme = B.uzak.gecikme = .08f; float t = 0; var ab = new List<KeyValuePair<float, byte[]>>(); var ba = new List<KeyValuePair<float, byte[]>>(); float[] sonA = null;
                for (int g = 0; g < 60 * 60 * 20 && !(A.over && B.over); g++)
                {
                    Bot(A, 1f / 60, .12, zar); Bot(B, 1f / 60, .12, zar); A.Update(1f / 60); B.Update(1f / 60); t += 1f / 60;
                    foreach (var b in A.uzak.giden) ab.Add(new KeyValuePair<float, byte[]>(t + .08f, b)); foreach (var b in B.uzak.giden) ba.Add(new KeyValuePair<float, byte[]>(t + .08f, b)); A.uzak.giden.Clear(); B.uzak.giden.Clear();
                    while (ab.Count > 0 && ab[0].Key <= t) { B.uzak.Al(ab[0].Value); var pk = UzakPaket.Oku(ab[0].Value); if (pk.tur == PaketTur.Vurus) sonA = new[] { pk.hx, pk.hy, pk.hz }; ab.RemoveAt(0); }   // A'nın gönderdiği vuruş
                    while (ba.Count > 0 && ba[0].Key <= t) { A.uzak.Al(ba[0].Value); ba.RemoveAt(0); }
                    foreach (var v in B.events)
                    {
                        if (v.kind == Ev.Hit && B.s != null) { iz[e].AddRange(new[] { B.s.hx, B.s.hy, B.s.hz, B.s.vx, B.s.vy, B.s.vz }); if (v.who == "op" && sonA != null) { vur++; sapma = Math.Max(sapma, Math.Abs(B.s.hx - (Court.CW - sonA[0])) + Math.Abs(B.s.hy - (Court.L - sonA[1])) + Math.Abs(B.s.hz - sonA[2])); if (e == 1 && B.op.hand != A.me.hand) elFark++; } }
                        if (v.kind == Ev.Point) iz[e].Add(v.who == "me" ? 1 : 2);
                    }
                    A.events.Clear(); B.events.Clear();
                }
                skor[e] += A.sc[0] + "-" + A.sc[1] + "/" + B.sc[1] + "-" + B.sc[0] + " "; if (A.sc[0] != B.sc[1] || A.sc[1] != B.sc[0]) Fail("solak online: skor ayrıştı " + skor[e]);
            }
        }
        bool ayni = iz[0].Count == iz[1].Count && skor[0] == skor[1]; for (int i = 0; ayni && i < iz[0].Count; i++) if (iz[0][i] != iz[1][i]) ayni = false;
        Console.WriteLine("raket eli online: " + vur + " solak vuruşu, iki telefonda vuruş noktası farkı en çok " + sapma.ToString("0.0000") + ", eli bilen ve bilmeyen telefon " + (ayni ? "bire bir aynı" : "FARKLI") + ", skor " + skor[0].Trim() + ", eski sürümde ters el görünen vuruş %" + (200f * elFark / Math.Max(1, vur)).ToString("0"));
        if (!ayni) Fail("solak online: eski sürüm topu ya da sayıyı farklı gördü"); if (sapma > .001f) Fail("solak online: vuruş iki telefonda farklı (" + sapma + ")");
    }

    // Oyuncu kartı (Core/OyuncuKarti): gidiş-dönüş; bilinmeyen kategori/öğe, uzun ve ayırıcı içeren değerler, eski sürüm düşer.
    static void Kartlar()
    {
        var T = Kozmetik.Liste(Kozmetik.TIP); var S = Kozmetik.Liste(Kozmetik.SAC); string raket = null; foreach (var k in Gear.GEAR["raket"].Keys) { raket = k; break; }
        var kart = new OyuncuKarti { ad = "Yasin | <b>çok uzun bir ad burada", model = "oyuncak", seviye = 12, kupa = 740, unvan = Karakter.Unvanlar[0].id };
        kart.gorunus[Kozmetik.TIP] = T[T.Length - 1].id; kart.gorunus[Kozmetik.SAC] = S[1].id; kart.gorunus["raket"] = raket; kart.gorunus["ten"] = "dogal";
        kart.gorunus["sihir"] = "x"; kart.gorunus[Kozmetik.SAPKA] = "yok_boyle_bir_sapka";
        string y = kart.Yaz(); var o = OyuncuKarti.Oku(y);
        Console.WriteLine("oyuncu kartı " + Encoding.UTF8.GetByteCount(y) + " bayt: " + y);
        if (o == null) { Fail("kart okunamadı"); return; }
        if (o.ad.Length > 16) Fail("kart adı 16 karakteri aştı: " + o.ad);
        if (o.ad.Contains("|") || o.ad.Contains("<")) Fail("kart adında ayırıcı/işaret kaldı: " + o.ad);
        if (o.seviye != 12 || o.kupa != 740 || o.model != "oyuncak" || o.unvan != Karakter.Unvanlar[0].id) Fail("kart alanları döndü değil");
        if (!o.gorunus.ContainsKey(Kozmetik.TIP) || o.gorunus[Kozmetik.TIP] != T[T.Length - 1].id || o.gorunus["raket"] != raket || o.gorunus["ten"] != "dogal") Fail("kart görünüşü döndü değil");
        if (o.gorunus.ContainsKey("sihir") || o.gorunus.ContainsKey(Kozmetik.SAPKA)) Fail("kart bilinmeyen kategori/öğe taşıdı");
        // 2026-11-30 (yasin: online rakip kostümleri, sevinci ve smaç hareketini görmüyordu): Online.Kartim artık her Dolap kategorisini
        // yazıyor. Her kategorinin en uzun kimliği + görünüm renkleri + ayakkabı görünüşü 1024 bayt sınırına sığmalı ve aynen dönmeli.
        var tam = new OyuncuKarti { ad = "Ayse Nur Yilmaz12", model = "panda", seviye = 30, kupa = 1200 };
        foreach (var kat in Kozmetik.KAT) { string en = null; foreach (var oge in Kozmetik.Liste(kat)) if (en == null || oge.id.Length > en.Length) en = oge.id; if (en != null) tam.gorunus[kat] = en; }
        foreach (var kat in Karakter.GORUNUM_KAT) { var l = Karakter.Gorunum(kat); if (l.Length > 0) tam.gorunus[kat] = l[l.Length - 1].id; }
        string tamY = tam.Yaz(); var tamO = OyuncuKarti.Oku(tamY);
        if (tamO == null) Fail("tam görünüşlü kart okunamadı (" + tamY.Length + " bayt)");
        else foreach (var kat in Kozmetik.KAT) if (tam.gorunus.ContainsKey(kat) && (!tamO.gorunus.ContainsKey(kat) || tamO.gorunus[kat] != tam.gorunus[kat])) Fail("kart kategorisi dönmedi: " + kat);
        if (tamY.Length > 700) Fail("tam kart " + tamY.Length + " bayt; Oku sınırı 1024, yeni kategoriye pay kalmalı");
        if (OyuncuKarti.Oku("2|a|1|-1|||") != null || OyuncuKarti.Oku("1|a|1") != null || OyuncuKarti.Oku(new string('x', 2000)) != null) Fail("kart bozuk/eski sürümü kabul etti");
        var h = OyuncuKarti.Oku("1|Ali|500|99999999|uzayli|yok|tip=../../etc,sac_model=" + S[0].id);
        if (h == null || h.seviye != 99 || h.kupa != 99999 || h.model != null || h.unvan != null || h.gorunus.ContainsKey("tip") || !h.gorunus.ContainsKey(Kozmetik.SAC)) Fail("kart sınırları uygulanmadı");
        if (Encoding.UTF8.GetByteCount(y) > 300) Fail("kart 300 baytı aştı");
    }

    // 2026-12-14 ilk oturum (profil değerlendirmesi B1, B4): ilk maç yalnız ilk maçta kolaylaşır; maç vuruşlarından hız ölçüsü
    // az veriyle sonuç vermez, ayrışan veride yumuşak (±%25) bir çarpan verir, ayrışmayanda 0 (varsayılan eşik kalır).
    static void IlkOturum()
    {
        var o = new MatchOptions { ilk = true, rakipK = 1, lastik = .7f, sert = true, yardim = 0 }; IlkMac.Uygula(o);
        if (o.rakipK != IlkMac.RAKIP_K || o.lastik != 1 || o.sert != false || o.yardim != IlkMac.YARDIM) Fail("ilk maç ayarları uygulanmadı");
        var n = new MatchOptions { ilk = false, rakipK = 1, lastik = .7f, yardim = 0 }; IlkMac.Uygula(n);
        if (n.rakipK != 1 || n.lastik != .7f || n.yardim != 0) Fail("ilk olmayan maç kolaylaştı");
        var az = new List<float>(); for (int i = 0; i < HizOlcek.PASIF_N - 1; i++) az.Add(i % 2 == 0 ? .5f : 2.5f);
        if (HizOlcek.Pasif(az) != 0) Fail("az vuruşla pasif ölçü sonuç verdi");
        var ayn = new List<float>(); for (int i = 0; i < 40; i++) ayn.Add(1.2f);
        if (HizOlcek.Pasif(ayn) != 0) Fail("ayrışmayan vuruşlarla pasif ölçü sonuç verdi");
        var yv = new List<float>(); for (int i = 0; i < 40; i++) yv.Add(i < 12 ? .35f + .01f * i : .9f + .02f * i);
        float k = HizOlcek.Pasif(yv);
        if (!(k >= HizOlcek.PASIF_ALT && k <= HizOlcek.PASIF_UST)) Fail("pasif ölçü sınır dışı: " + k);
        if (!(k > 0 && k < 1)) Fail("yavaş parmakta pasif ölçü 1'in altında olmalı: " + k);
        var hz = new List<float>(); for (int i = 0; i < 40; i++) hz.Add(i < 12 ? 1.1f + .02f * i : 2.6f + .05f * i);
        float k2 = HizOlcek.Pasif(hz);
        if (!(k2 > 1 && k2 <= HizOlcek.PASIF_UST)) Fail("hızlı parmakta pasif ölçü 1'in üstünde ve sınır içinde olmalı: " + k2);
    }

    static float Hyp(float x, float y) { return (float)Math.Sqrt(x * x + y * y); }
    // 2026-12-14 analitik (Core/Olcum, yasin: "Analitik ekle"): rıza gelmeden hiçbir şey gönderilmez (yalnız bellekte, tavanlı),
    // rıza açılınca sırayla gider, kapanınca kuyruk silinir; ekran süresi yalnız ad değişince yazılır, arka plan süreyi durdurur;
    // huni adımı kurulum başına bir kez; adlar servis kuralına uyar; teklif yok nedeni OdulluReklam.Uygun ile çelişmez.
    class OlcumToplayici : IOlcumHedef { public readonly List<OlcumOlay> l = new List<OlcumOlay>(); public void Gonder(OlcumOlay o) { l.Add(o); } }
    static void Olcumler()
    {
        double saat = 0; var bayrak = new Dictionary<string, int>(); var top = new OlcumToplayici();
        Olcum.Sifirla(); Olcum.Saat = () => saat; Olcum.AnahtarOku = k => bayrak.ContainsKey(k) ? bayrak[k] : 0; Olcum.AnahtarYaz = (k, v) => bayrak[k] = v; Olcum.hedef = top; Olcum.Ortak = null;
        Olcum.Acilis(); Olcum.Ekran("oyna");
        for (int i = 0; i < 60; i++) Olcum.Ekran("oyna");   // her kare çağrı: tek olay
        if (top.l.Count != 0) Fail("ölçüm: rıza yokken gönderildi (" + top.l.Count + ")");
        if (Olcum.KuyrukN != 3) Fail("ölçüm: kuyruk 3 olmalı (oturum, huni, ekran), " + Olcum.KuyrukN);
        saat = 12.34; Olcum.Ekran("dukkan");
        Olcum.IzinVer(1);
        if (Olcum.KuyrukN != 0 || top.l.Count != 5) Fail("ölçüm: rıza açılınca kuyruk gitmedi (" + top.l.Count + ")");
        var kap = top.l.FirstOrDefault(o => o.ad == "ekran_kapandi");
        if (kap == null || kap.Yazi("ekran") != "oyna" || Math.Abs(kap.Sayi("sure_sn") - 12.3) > .001) Fail("ölçüm: ekran süresi yanlış " + (kap != null ? kap.Yazi("sure_sn") : "yok"));
        if (top.l[0].ad != "oturum_basladi") Fail("ölçüm: kuyruk sırası bozuk");
        saat = 20; Olcum.ArkaPlan(true); saat = 500; Olcum.ArkaPlan(false); saat = 503; Olcum.Ekran("oyna");
        var dk = top.l.Where(o => o.ad == "ekran_kapandi" && o.Yazi("ekran") == "dukkan").ToList();
        if (dk.Count != 2 || Math.Abs(dk[0].Sayi("sure_sn") - 7.7) > .001 || Math.Abs(dk[1].Sayi("sure_sn") - 3) > .001) Fail("ölçüm: arka plan süreyi durdurmadı");
        if (!top.l.Any(o => o.ad == "oturum_basladi" && o.Yazi("neden") == "donus")) Fail("ölçüm: 480 sn arkadan dönüş yeni oturum değil");
        if (Olcum.Huni("ilk_acilis")) Fail("ölçüm: huni adımı iki kez sayıldı");
        if (!Olcum.Huni("ilk_satin_alma") || Olcum.HuniNo("ilk_satin_alma") <= Olcum.HuniNo("ilk_dukkan")) Fail("ölçüm: huni sırası");
        if (Olcum.Temiz("Tüy dükkânı › Paket 1.000") != "tuy_dukkani_paket_1_000" || Olcum.Temiz("10 sayı") != "n10_sayi" || Olcum.Temiz("") != "yok") Fail("ölçüm: ad temizliği " + Olcum.Temiz("Tüy dükkânı › Paket 1.000"));
        foreach (var o in top.l) if (Olcum.Temiz(o.ad) != o.ad) Fail("ölçüm: geçersiz olay adı " + o.ad);
        Olcum.Reklam(Olcum.Y_HEDIYE, Olcum.R_TAMAMLANDI, "tuy", 40);
        var rk = top.l.Last(); if (rk.tur != Olcum.REKLAM || rk.Yazi("yer") != "hediye" || rk.Sayi("tuy") != 40) Fail("ölçüm: reklam olayı alanları");
        Olcum.IzinVer(-1); int n = top.l.Count; Olcum.Dugme("Oyna", "oyna"); Olcum.Ekran("kariyer");
        if (top.l.Count != n || Olcum.KuyrukN != 0) Fail("ölçüm: rıza kapalıyken olay tutuldu");
        Olcum.IzinVer(0); for (int i = 0; i < Olcum.KUYRUK_AZAMI + 50; i++) Olcum.Dugme("x", "y");
        if (Olcum.KuyrukN != Olcum.KUYRUK_AZAMI) Fail("ölçüm: kuyruk tavanı aşıldı");
        // teklif yok nedeni: Uygun true iken null, false iken bir neden
        var d = new OdulluReklam.Durum(); string g = "2026-12-14"; int celiski = 0;
        foreach (var yer in new[] { OdulluReklam.Yer.Normal, OdulluReklam.Yer.Online, OdulluReklam.Yer.Final })
            for (int gal = 0; gal < 6; gal += 2) for (int tuy = 0; tuy <= 120; tuy += 30) foreach (bool bi in new[] { false, true }) foreach (bool hz in new[] { false, true }) for (int sus = 0; sus < 2; sus++)
            {
                d.sus = sus; bool u = OdulluReklam.Uygun(yer, d, g, gal, tuy, bi, false, hz); string ne = Olcum.TeklifYokNeden(yer, d, g, gal, tuy, bi, hz);
                if (u != (ne == null)) celiski++;
            }
        if (celiski > 0) Fail("ölçüm: teklif yok nedeni Uygun ile " + celiski + " durumda çelişiyor");
        Olcum.Sifirla(); Olcum.hedef = null;
        Console.WriteLine("ölçüm: kuyruk " + Olcum.KUYRUK_AZAMI + ", huni " + Olcum.HUNI_SIRA.Length + " adım, yeni oturum " + Olcum.YENI_OTURUM_SN + " sn");
    }

}
