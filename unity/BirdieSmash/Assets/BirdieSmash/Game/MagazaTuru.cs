// Mağaza görselleri adım 1 (2026-10-29, Ar-Ge 27 Eki madde 1, yasin "1-3 ü yap"): ekran turunun "mağaza" kipi.
// `-bsekran <klasör> -bskip magaza` ile yalnız bu tur koşar (unity-ekran.yml ikinci oyuncu çalıştırması).
// Neden ekran turundan, elle değil: arayüz hâlâ haftada birkaç kez değişiyor; elle çekilen kare bir haftada eskir, kip
// her sürümde aynı sahneleri yeniden üretir.
// Boy: pencere 1320×2868 (iPhone 6,9", 440×956 pt @3×), güvenli alan taklidi 62/34 pt (×3). Menü ve HUD ekran boyuna göre
// ölçeklenir (UiKok ScaleWithScreenSize, Hud u), yani kare telefondaki yerleşimin 3× hâlidir. 6,5" (1284×2778) aynı kareden
// tool/magaza_gorsel.py ile türer (en-boy farkı %0,4: genişliğe ölçekle, alttan/üstten 6 px kırp); iki ayrı render
// sahneleri (bot ralli, smaç anı) farklı kılardı, iki dilde aynı an olmazdı.
// Başlık yazısı Unity'de değil: kareye tool/magaza_gorsel.py ekler (TR/EN), metin değişince oyun yeniden derlenmez.
// Sahneler (yasin'in onayladığı beş): smaç anı, uzun ralli + seyirci (Turnuva salonu), kariyer haritası, karakter odası,
// imza vuruşu (patron hazırlığı). Her biri iki dilde: <dil>_<NN>_<ad>.png. Oyuncu 3 galibiyeti geçmiş sayılır (öğretici
// yazılar sönük, Hud.Ogretici): mağaza karesi talimat değil oyun göstersin. Ayarlar sonunda geri konur.
// Yazılım GL (llvmpipe) uyarısı: gölge/kenar yumuşatma telefondakinden zayıf olabilir; ilk taslaklar telefondan alınan
// bir kareyle yan yana gösterilir (Ar-Ge şüphe a).
using System.Collections;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        const int MG_W = 1320, MG_H = 2868, MG_UST = 62 * 3, MG_ALT = 34 * 3;

        IEnumerator MagazaTuru()
        {
            int w0 = Screen.width, h0 = Screen.height, wins0 = Ayar.wins; bool kos0 = Ayar.kosIpucu, fps0 = Ayar.fps; string d0 = Ayar.dil;
            Ayar.wins = Mathf.Max(Ayar.wins, 5); Ayar.kosIpucu = true; Ayar.fps = false; Ayar.easy = true; Ayar.reduce = false; Ayar.target = 11;
            // 2026-12-05 (yasin: "en ilgi çekici hâller"): maç kareleri alçak kamerada (oyuncular büyük); yayın açısı smaçta yedek aday.
            Ayar.model = "oyuncak"; Ayar.kamera = "alcak"; root.ModelDegisti(); root.KameraDegisti();
            yield return MgBoy("", MG_W, MG_H, MG_UST, MG_ALT);
            // 2026-12-05 (yasin: iPhone ve iPad birlikte çıkacak): ASC 13" iPad görseli ister (2064×2752 = 1032×1376 pt @2×);
            // aynı sahneler iPad boyunda bir kez daha, dosya adı "ipad_" önekli. Güvenli alan 24/20 pt (durum çubuğu, ana çizgi).
            yield return MgBoy("ipad_", 2064, 2752, 24 * 2, 20 * 2);
            Guvenli.test = false; Ayar.wins = wins0; Ayar.kosIpucu = kos0; Ayar.fps = fps0; Ayar.dil = d0; Ayar.saha = "salon"; root.SahaDegisti(); Ayar.kamera = "yayin"; root.KameraDegisti();
            yield return Boyut(w0, h0);
        }

        IEnumerator MgBoy(string on, int w, int h, int ust, int alt)
        {
            string cihaz = on.Length > 0 ? on : "iphone_";
            if (!Sec(cihaz + "tr") && !Sec(cihaz + "en")) yield break;
            Guvenli.test = true; Guvenli.ust = ust; Guvenli.alt = alt; Guvenli.sol = 0; Guvenli.sag = 0;
            yield return Boyut(w, h);
            if (Screen.width != w || Screen.height != h) rap.AppendLine("magaza: pencere " + Screen.width + "x" + Screen.height + " (istenen " + w + "x" + h + "); kareler yine çekilir, betik boyu denetler");
            foreach (var dil0 in new[] { "tr", "en" })
            {
                string dil = on + dil0;
                if (!Sec(cihaz + dil0)) continue;
                Ayar.dil = dil0; if (root.ui != null) root.ui.Kirlet();
                yield return MgSmac(dil + "_01_smac");
                yield return MgRalli(dil + "_02_ralli");
                // Yayın kamerasında yedek smaç adayı (4 Ara'da alçak kamera adaydı; 5 Ara'dan beri asıl kareler alçak kamerada).
                Ayar.kamera = "yayin"; root.KameraDegisti(); yield return MgSmac(dil + "_06_smac_yayin"); Ayar.kamera = "alcak"; root.KameraDegisti();
                yield return MgZafer(dil + "_07_zafer");
                yield return MgMekan(dil + "_08_mekan", 4);
                yield return MgKariyer(dil + "_03_kariyer");
                yield return MgKarakter(dil + "_04_karakter");
                yield return MgGarip(dil + "_09_garip");
                Ayar.saha = "turnuva"; root.SahaDegisti();
                yield return MgImza(dil + "_05_imza", KariyerVeri.Global(1, 5));
                root.AnaMenu(); yield return Bekle(10);
            }
        }

        // r47 dersi (2026-10-29): CI'da kare hızı düşük (xvfb + yazılım GL, birkaç fps), maç gerçek zamanla ilerlediği için 90 sn'de
        // ralli 4'te kaldı; elle kurulan smaç topu maç başı rakip kartı sürerken uçmadı; imza hazırlığı 60 sn'de gelmedi.
        // Çözüm: sahneler maçı kare başına 30 adım (1/60 sn) ileri sarar, bot oynar; aranan an gelince sarma durur ve kare
        // normal akışta çekilir. Ralli sayısı, skor ve imza hazırlığı gerçek oyundan gelir (uydurma yok), yalnız beklenmez.
        IEnumerator IleriSar(System.Func<Match, bool> dur, float enCok, bool smacla = false)
        {
            var M = root.match; root.rakipKartT = 0; float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < enCok)
            {
                for (int i = 0; i < 30; i++)
                {
                    if (M.over || dur(M)) yield break;
                    if (BotAdim(M, smacla)) yield break;   // smaç atıldı: o anı normal akışta göstermek için dur
                    M.Update(1f / 60f); M.events.Clear();
                }
                yield return null;
            }
        }
        // Mağaza botu: servis kısa/uzun karışık; topa yetişince hep vurur (rastgele bot rallileri 4–5'te bitiriyordu), çoğunlukla
        // güvenli clear/drop (sim: maks ralli 228–409, 12'ye ~680 adım; smaç ~1000 adım, imza ~400–950). smacla: rakipten gelen baş üstü topta enerji doluyken sıçrayarak smaç (true döner).
        bool BotAdim(Match M, bool smacla)
        {
            if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null) { M.SwipeServe((float)(rng.NextDouble() * 40 - 20), -70, 1.6f); return false; }
            Reach R; if (M.s == null || M.s.from != "op" || !M.ReachInfo(out R)) return false;
            if (smacla && R.over && Mathf.Abs(M.me.y - Court.NET) > 3) { M.energy = 1; return M.SwipeShot(new SwipeInput { dx = 20, dy = -230, speed = 2.4f, R = 40, dist = 4, side = 1 }); }
            if (smacla) M.energy = Mathf.Min(M.energy, .9f);   // smaç anına kadar enerji harcanmasın diye sıçrama yok
            M.SwipeShot(new SwipeInput { dx = (float)(rng.NextDouble() * 120 - 60), dy = -(float)(140 + rng.NextDouble() * 80), speed = 1.2f, R = 40, dist = 4, side = rng.NextDouble() < .5 ? -1 : 1 });
            return false;
        }

        // Smaç anı: Turnuva salonu, skor 9–7 (maçın ortası); bot ralli oynar, rakipten ilk baş üstü topta enerji dolu sıçrayarak
        // smaç. Temastan 1 ve 3 kare sonra iki aday (_a/_b); hangisinin daha iyi okunduğu betikte değil gözle seçilir.
        IEnumerator MgSmac(string ad)
        {
            Ayar.saha = "turnuva"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
            // 2026-12-04: r328'de iki aday da açılış perdesine (dönen tüy top) denk geldi; ilk sahne olduğu için perde kalkmadan
            // smaç atılıyordu. Perde kalkana dek beklenir.
            yield return PerdeBekle();
            var M = root.match; M.sc[0] = 9; M.sc[1] = 7; M.sonTip = null;
            yield return IleriSar(m => false, 60, true);
            bool vurdu = M.sonTip != null; string tip = M.sonTip ?? "-";
            // 2026-12-05: üçüncü aday (_c) temastan ~6 kare sonra: hız yazısı ("SIÇRAYARAK SMAÇ · 303 km/s") ve iz görünür (r347 videosu).
            yield return Bekle(1); yield return Cek(ad + "_a"); yield return Bekle(2); yield return Cek(ad + "_b"); yield return Bekle(3); yield return Cek(ad + "_c");
            rap.AppendLine("magaza " + ad + " · " + (vurdu ? "vuruş " + tip + " (" + M.sonQ + ")" : "VURUŞ OLMADI") + " · skor " + M.sc[0] + "–" + M.sc[1] + " · " + Screen.width + "x" + Screen.height);
        }

        // Uzun ralli + seyirci: Turnuva salonunda bot oynar; ralli 12'ye varınca, top filenin üstünde uçarken çekilir. En çok
        // 90 sn gerçek zaman (ileri sarılarak dakikalarca oyun); varmazsa o anki kare çekilir ve rapor bunu söyler.
        IEnumerator MgRalli(string ad)
        {
            Ayar.saha = "turnuva"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
            var M = root.match;
            yield return IleriSar(m => m.rally >= 12 && m.s != null && !m.s.dead && m.s.z > 1.6f && Mathf.Abs(m.s.y - Court.NET) < 2.5f, 90);
            int r = M.rally; yield return Cek(ad);
            rap.AppendLine("magaza " + ad + " · ralli " + r + " (en uzun " + M.maxRally + ")" + (r >= 12 ? "" : " · HEDEF 12'YE VARMADI"));
        }

        // İmza vuruşu: patron basamağında rakibin imza hazırlığı (ışık + poz) başlayınca çekilir (EkranTuru.ImzaKare'nin ileri
        // saran hâli; o tur gerçek zamanda bekler, burada 60 sn yetmedi).
        IEnumerator MgImza(string ad, int g)
        {
            var eski = Ayar.ilerleme; var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = 1; for (int b = 0; b < 5; b++) q.tur[1][b] = 1; Ayar.ilerleme = q;
            bool km = Ayar.kariyerModu; Ayar.kariyerModu = true; Ayar.kariyerSecim = g;
            root.StartMatch(false, false, false); botAcik = false;
            root.match.sc[0] = 4; root.match.sc[1] = 3;   // imza puan aralığı (stil.imzaAra 4) dolsun: uzun rallilerde sayı az düşer
            yield return IleriSar(m => m.op.imzaT > 0 && m.op.imzaId != null, 60);
            bool var_ = root.match.op.imzaT > 0; yield return Bekle(4); yield return Cek(ad + (var_ ? "" : "_yok"));
            rap.AppendLine("magaza " + ad + " · rakip imza hazırlığı " + (var_ ? "VAR (" + root.match.op.imzaId + ")" : "yok (ad _yok ekli)"));
            Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1;
        }

        // Zafer (2026-12-05): maç sayısını oyuncu alır (10–4'ten), zafer kamerası oyuncuya yaklaşır ve sevinç oynar. İki aday:
        // kamera vardıktan sonra (_a) ve sevincin ortası (_b); gözle seçilir. Ardından sonuç kartı (_kart).
        IEnumerator MgZafer(string ad)
        {
            Ayar.kariyerModu = false; Ayar.saha = "turnuva"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
            yield return PerdeBekle(); var M = root.match; M.sc[0] = M.target - 1; M.sc[1] = 4; M.stil = M.stil.Clone(); M.stil.hiz *= .45f;   // VdZafer notu: yorgun rakip
            // Bot kaçırmaz; sayı smaçla gelir. IleriSar her smaçta durur: maç bitene dek yeniden sarılır (en çok 40 smaç).
            for (int dn = 0; dn < 40 && !M.matchDone; dn++) { yield return IleriSar(m => m.matchDone, 20, true); if (!M.matchDone && M.sc[1] > 4) M.sc[1] = 4; /* r353 tr: rakip 10–12 aldı, zafer kartı yenilgi çıktı */ for (int i = 0; i < 4 && !M.matchDone; i++) { M.Update(1f / 60f); M.events.Clear(); } }
            // Kare sayısıyla beklenir (CI'da kare başı oyun süresi 0,05 sn sınırında): 20 kare ≈ 1 sn, zafer kamerası 0,9 sn'de varır.
            yield return Bekle(20); yield return Cek(ad + "_a"); yield return Bekle(8); yield return Cek(ad + "_b");
            for (int i = 0; i < 900 && root.ekran != Ekran.Bitti; i++) yield return null;
            yield return Bekle(40); yield return Cek(ad + "_kart");
            rap.AppendLine("magaza " + ad + " · maç bitti " + M.matchDone + " · skor " + M.sc[0] + "–" + M.sc[1] + " · ekran " + root.ekran);
            root.AnaMenu(); yield return Bekle(10);
        }

        // Tur mekânı (2026-12-05): t. turun ilk maçında ralli; şehir manzaralı arka duvar görünür.
        IEnumerator MgMekan(string ad, int t)
        {
            KariyerMaci(t, 0); yield return PerdeBekle(); var M = root.match; M.sc[0] = 7; M.sc[1] = 6;
            yield return IleriSar(m => m.rally >= 6 && m.s != null && !m.s.dead && m.s.z > 1.6f && Mathf.Abs(m.s.y - Court.NET) < 2.5f, 90);
            int r = M.rally; yield return Cek(ad); rap.AppendLine("magaza " + ad + " · ralli " + r);
            KariyerBitir(); root.AnaMenu(); yield return Bekle(10);
        }

        // Garip görünüm (2026-12-05, yasin: "en garip skinleri de göster"): VideoTuru.GARIP'teki denemelerin hepsi üst üste; iki aday:
        // Şapka sayfasında (_a, kart ızgarası şapkaları gösterir) ve son sayfada (_b).
        IEnumerator MgGarip(string ad)
        {
            var ui = root.ui; if (ui == null) yield break;
            ui.SekmeAc(Sekme.Soyunma); ui.SoyunmaSegment(UiKok.SEG_KARAKTER); yield return Bekle(20);
            int g = 0; while (g < GARIP.Length) { GaripAdim(ui, ref g); yield return Bekle(6); }
            yield return Bekle(30); yield return Cek(ad + "_b");
            ui.KategoriGec(UiKok.KAR_SAPKA); yield return Bekle(40); yield return Cek(ad + "_a");
            // r353: kategori kadrajı figürü kesiyor (şapkada ense, ayakkabıda baş dışarıda); tüm boy kadrajda üçüncü aday.
            if (root.vitrin != null) { root.vitrin.Odak(Vitrin.TAM); yield return Bekle(50); yield return Cek(ad + "_tam"); }
            ui.SoyunmaSegment(0); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }

        // Kariyer haritası: örnek ilerleme (Tur 1 bitmiş, Tur 2 yarısı; EkranTuru.Harita ile aynı); Tur 2 görünür.
        IEnumerator MgKariyer(string ad)
        {
            root.AnaMenu(); yield return Bekle(10); var ui = root.ui; if (ui == null) yield break;
            var eski = Ayar.ilerleme;
            var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = b % 2 == 0 ? 7 : 3; q.tur[1][0] = 7; q.tur[1][1] = 3; q.tur[1][2] = 1; Ayar.ilerleme = q;
            ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.KariyerTurSec(1); yield return Bekle(30); yield return Cek(ad);
            int n; rap.AppendLine("magaza " + ad + " · " + ui.TasmaDenetimi(ad, out n));
            Ayar.ilerleme = eski; ui.Kirlet(); ui.KariyerTurSec(-1); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }

        // Karakter odası: Soyunma › Karakter (vitrin figürü + seçenekler), oyuncunun kendi kaydıyla; Kedi tipi (yoksa afro saç) denemesi vitrinde
        // (alınmamış öğe kayda yazılmaz).
        IEnumerator MgKarakter(string ad)
        {
            var ui = root.ui; if (ui == null) yield break;
            ui.SekmeAc(Sekme.Soyunma); ui.SoyunmaSegment(UiKok.SEG_KARAKTER); yield return Bekle(30);
            // 2026-11-15 inceleme #6: en ayırt edici yeni içerik (hayvan/robot tipleri) mağazada görünmüyordu. Tip seçilebilen modelde
            // Beden sayfası açılır ve Kedi denenir (kart ızgarası insan/hayvan/robot çeşitliliğini de gösterir); başlık metni aynı kalır.
            if (Ayar.VaryantGorunur) { ui.KategoriGec(UiKok.KAR_TIP); yield return Bekle(10); ui.KarakterDene(Kozmetik.TIP, "guclu"); }
            else ui.KarakterDene(Kozmetik.SAC, "afro");
            yield return Bekle(40); yield return Cek(ad);
            int n; rap.AppendLine("magaza " + ad + " · " + ui.TasmaDenetimi(ad, out n));
            ui.SoyunmaSegment(0); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }
    }
}
