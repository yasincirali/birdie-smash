// Ekran görüntüsü turu (2026-10-25, yasin build 38: "her turda düzelt ss al"): bulutta Unity Editor'ü yok, cihaz da yok;
// gerçek Unity render'ını görmenin tek yolu CI'da Linux oyuncusunu xvfb altında koşmak (.github/workflows/unity-ekran.yml).
// Yalnız `-bsekran <klasör>` argümanıyla açılır; mağaza build'inde hiç çalışmaz (argüman verilmez).
// Tur: iki model × saha temaları; menü, maç başı (servis), ralliden kareler (bot oynar: BotMac ile aynı karar), yakın
// planlar (ben, rakip, hakemler) ve tanı dosyası (rapor.txt: her figürün renderer'ları, shader'ları, sınırları, yönü).
// 2026-10-26 menü kabuğu (UI Toolkit): her sekme (Oyna, Kariyer, Soyunma odası, Profil), Hızlı maç alt sayfası ve Ayarlar,
// ×1 ve ×2 yazı ölçeğiyle (Ayar.yaziTest; kaydedilmez), ilk açılış Oyna'sı (logo + antrenman ipucu). Sekmeler UiKok'un
// açık yöntemleriyle değişir (SekmeAc, HizliMacAc, AyarlarAc, Geri); UI Toolkit arka tampona çizdiği için ReadPixels yakalar.
// 2026-10-26 kariyer haritası (adım 2–3): örnek ilerlemeyle (kaydedilmez, tur sonunda eskisi geri konur) harita Tur 1,
// Tur 2 kilitli ve açık, final maç kartı (imza vuruşu satırı), ×1 ve ×2 yazı; maçta patronun imza hazırlığı (ışık + poz),
// hareket tam ve hareketi azalt.
// 2026-10-26 ekipman v2 + karakter (adım 4, 6): Soyunma odası Tarz ve Görünüm segmentleri, raket ve kordaj yuva sayfaları,
// örnek ilerlemeyle Profil (ad, unvan, maç/smaç); ×1 ve ×2 yazı.
// 2026-10-26 karakter tasarımı: Karakter › Tip/Saç/Ayakkabı/Ten, yakın planlar (yüz, ayak, tutuş forehand/backhand) ve
// deneme kartları (normal ve x2_ büyük yazı; deneme kayda yazılmaz, segmentten çıkınca silinir).
// 2026-10-27 yön C: perde v2 (gecis_kapanis_*, gecis_kapali, gecis_bekle, gecis_acilis_*, gecis_azalt_*) ve açılış anı
// (acilis_*, acilis_bekle, acilis_patlama_*, acilis_azalt) dondurulmuş anlarla; rapor.txt'de sayılar ve gerçek açılış süresi.
// 2026-10-27 model/varyant turu (Varyantlar): her tip/saç/ayakkabı vitrinde ve her tip maçta, "varyant" rapor satırları.
// Süre: gerçek zaman (GameRoot dt'yi 0,05 ile sınırlar; yavaş yazılım render'ında maç da yavaşlar, kareler yine anlamlı).
// 2026-10-27 koşu ve vuruş tutarlılığı (ekran/kosu): geri çekilme şeridi (<model>_geri_NN: arka sahaya giderken yan dönüş),
// rapor.txt'de kare kare "kosu_geri" ve model başına "kosu_ozet" satırları (Unity pozundan yerdeki ayak kayması), her vuruş ×
// taraf ve ayak işi klibi için 6 karelik poz şeridi (<model>_klip_<klip>.png; "klip_poz" satırı: temas karesi, el yanı).
// 2026-10-27 performans turu 2: PerfTuru (Game/KareOlcum): "perf" satırları (kare süresi p50/p95/p99, kare başı GC; GÖRELİ),
// "perf_tani" (durağan afiş/vitrin kamerası) ve "perf_doku" (yüklü dokuların boyu, biçimi, mip'i).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    [DefaultExecutionOrder(-100)]
    public partial class EkranTuru : MonoBehaviour
    {
        string dir; GameRoot root; readonly StringBuilder rap = new StringBuilder(); System.Random rng = new System.Random(11);
        bool botAcik; string kip; static volatile int kare; static volatile string adim = "başlangıç";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var a = System.Environment.GetCommandLineArgs(); string d = null;
            string kip = null;
            for (int i = 0; i < a.Length - 1; i++) { if (a[i] == "-bsekran") d = a[i + 1]; if (a[i] == "-bskip") kip = a[i + 1]; }
            if (d == null) return;
            var g = new GameObject("ekran_turu"); var t = g.AddComponent<EkranTuru>(); t.dir = d; t.kip = kip; DontDestroyOnLoad(g);
        }

        // 2026-11-23 inceleme (fikir 22:06 #1): Hud.SonucTani yalnız tur açıkken kurulur; oyuncuda maç sonu kartı tanı dizesi ayırmaz.
        public static float SabitDt;   // yalnız ekran turu: > 0 ise maç adımı (EkranTuruTekrar vuruş çevresini 60 Hz kaydeder; yazılım GL karesi 50 ms'ye kırpılıyordu)
        public static bool Acik, ReklamZorla, ReklamHazirTest;   // ReklamHazirTest (2026-12-24, EkranTuruReklamYer): yalnız "yüklü" taklidi, kurallar gerçek
        static string[] YeniDiller()
        {
            var a = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-bsdiller") return a[i + 1].Split(',');
            return new[] { "id", "ms", "da", "ja", "ko", "zh", "th" };
        }
        // 2026-12-05 (stabilite/performans turu): perf bölümü sürerken Hud.SonucTani kurulmaz. Tanı dizesi her Repaint'te ~10 KB
        // birleştiriyordu ve "mac_sonu" GC satırına karışıyordu (oyuncuda hiç yok); ölçüm oyuncunun gördüğünü saysın.
        public static bool Olcum;
        IEnumerator Start()
        {
            Acik = true; Directory.CreateDirectory(dir); QualitySettings.vSyncCount = 0;   // xvfb ekranı 0 Hz: dikey eşitleme ilk karede bekletiyordu (tahmin)
            Debug.Log("EkranTuru başladı: " + dir);
            // Bekçi: ana döngü takılırsa nerede takıldığını günlükten görmek için 10 sn'de bir kare sayısı ve son adım.
            var bekci = new System.Threading.Thread(() => { for (int i = 0; i < 300; i++) { System.Threading.Thread.Sleep(10000); Debug.Log("EkranTuru bekçi: kare " + kare + " adım " + adim); } }); bekci.IsBackground = true; bekci.Start();
            GameRoot.geriKapali = true; UiKok.OdulAnlariKapali = true; L.EksikTopla = true; yield return null; root = FindFirstObjectByType<GameRoot>(); Debug.Log("EkranTuru GameRoot " + (root != null));
            if (kip == "kordaj") { yield return KordajTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-14: rakip raketi ölçümü (Game/EkranTuruKordaj.cs)
            if (kip == "muzik") { yield return Cek("00_ilk_kare"); yield return MuzikTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22: menü müziği (Game/EkranTuruMuzik.cs)
            if (kip == "tekrar") { yield return TekrarTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-20: görsel sonuç kartı, anlık tekrar, patron girişi (Game/EkranTuruTekrar.cs)
            if (kip == "spin") { yield return SpinTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-20: üç file vuruşu maç içinden (Game/EkranTuruSpin.cs)
            if (kip == "akis" || kip == "akisek" || kip == "kati" || kip == "kati26" || kip == "sahne" || kip == "sahneek") { yield return AkisTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-25: sevinç ve tekrar akışı (EkranTuruAkis.cs)
            if (kip == "vurussmac") { yield return SmacTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-29: smaç adımları (Game/EkranTuruVurus.cs)
            if (kip == "vurus" || kip == "vurussol" || kip == "vurusservis") { yield return VurusTuru(kip == "vurussol", kip == "vurusservis"); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-26: vuruş seçimi ve servis duruşu (Game/EkranTuruVurus.cs)
            if (kip == "efekt" || kip == "efektsol") { yield return EfektTuru(kip == "efektsol"); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-24: vuruş efektleri ağır çekim (Game/EkranTuruEfekt.cs)
            if (kip == "kolbel") { yield return KolBelTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23: kol ve bel eşyaları (Game/EkranTuruSirt.cs)
            if (kip == "sapka") { yield return SapkaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23: şapkalar (Game/EkranTuruSirt.cs)
            if (kip == "msapka") { yield return MaskotSapkaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23: bütün şapkalar yedi maskotta (Game/EkranTuruSirt.cs)
            if (kip == "kalan49") { yield return Kalan49Turu(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23: son 49 ürün, yedi ekran boyu
            if (kip == "utablo") { yield return UrunTabloTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23: sırt, kol ve bel ürünleri 11 bedende (EkranTuruSirt.cs)
            if (kip == "urunboy") { yield return UrunBoyTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23: ürünler altı ekran boyunda (Game/EkranTuruSirt.cs)
            if (kip == "ayk") { yield return AykTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23: ayakkabılar (Game/EkranTuruSirt.cs)
            if (kip == "sirt") { yield return SirtTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22: pelerin, kanat, sırt eşyaları (Game/EkranTuruSirt.cs)
            if (kip == "raketelib") { yield return RaketEliKisa(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-24: insan bedenleri + çöp A/B (Game/EkranTuruRaketEli.cs)
            if (kip == "raketeli") { yield return RaketEliTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-24: sağlak / solak (Game/EkranTuruRaketEli.cs)
            if (kip == "anatomi") { yield return AnatomiTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22: uçlar, boyunlar, ayakkabılar (Game/EkranTuruAnatomi.cs)
            if (kip == "desen") { yield return DesenTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22: forma desenleri (Game/EkranTuruDesen.cs)
            if (kip == "sonislem") { yield return SonIslemTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-19: son işlem önce/sonra + seyirci (Game/EkranTuruSonIslem.cs)
            if (kip == "magaza") { yield return MagazaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-10-29: mağaza kareleri (Game/MagazaTuru.cs)
            // 2026-11-12 kısa tur (`ekran/kisa-*` dalı → `-bskip dolap`): katalog büyüdükçe tam tur + derleme 90 dk iş sınırını aştı (r157 kare
            // yazamadan iptal oldu). Dolap işi yalnız açılış, menü ve varyant/eşya vitrinini çeker; tam tur öteki `ekran/**` dallarında sürer.
            // 2026-11-13 görsel kısa tur (`ekran/kisa-gorsel-*`): üstten vuruş kolu (klip şeritleri artık UstKol katmanıyla),
            // file halka dalgası (FileKare) ve Oyna afişinde rastgele hareket/dinlenme (üç kare, 4 sn arayla).
            // 2026-11-14 yazı/simetri kısa turu (`ekran/kisa-yazi-*`, docs/arayuz_tasarim_dili.md §5): menü turu EN ve TR, ×1 ve ×2;
            // her karede YaziTara + Cakisma (yazi_tasma.txt, yazi_cakisma.txt).
            if (kip == "yazi")
            {
                // 2026-11-16 inceleme (fikir 02:05 #1): bu dal tam turdaki `Ayar.antrenman = true` satırını atlıyordu; r193'te Oyna'nın
                // üç karesi de ilk açılış hâliydi (sekme çubuğu, zorluk çipleri, kutucuklar ve Sv satırı ×2'de hiç taranmadı, kapı
                // yanlış "0" diyordu). İlk açılış tek kare (menu_ilk_oyna), sonra kaydetmeden düzenli menü; durum rapora yazılır.
                yield return Cek("00_ilk_kare"); yield return MenuTuru("ilk_");
                Ayar.antrenman = true; if (root.ui != null) root.ui.Kirlet(); rap.AppendLine("yazı turu: düzenli menü (antrenman=" + Ayar.antrenman + ", galibiyet=" + Ayar.wins + ")");
                { int kh = 0; while (kh < 3 && Kahraman.Isit()) { kh++; yield return null; } rap.AppendLine("kahraman ısıtıldı: " + kh + " poz"); }   // 2026-12-22 Konsept 03: bantlardaki kendi karakter (menü durgun beklemeden)
                yield return MenuTuru("", true); Ayar.yaziTest = 2; yield return MenuTuru("x2_", true); Ayar.yaziTest = 0;
                { string d0 = Ayar.dil; Ayar.dil = "tr"; root.ui.Kirlet(); yield return MenuTuru("tr_", true); Ayar.yaziTest = 2; yield return MenuTuru("x2_tr_", true); Ayar.yaziTest = 0; Ayar.dil = d0; root.ui.Kirlet(); }
                // 2026-12-13 yeni diller (id ms da ja ko zh th): her biri ×1 menü turu; süre sınırı için `-bsdiller ja,th` ile daraltılır.
                // Tayca ve CJK'da satır kırma ve yedek yazı tipi burada görünür; çevrilmemiş (Türkçe harfli) metin de sayılır.
                { string d0 = Ayar.dil; foreach (var dl in YeniDiller()) { Ayar.dil = dl; root.ui.Kirlet(); yield return MenuTuru(dl + "_", true); } Ayar.dil = d0; root.ui.Kirlet(); }
                // 2026-12-22 Konsept 03 faz 3: maç sonu kartı (IMGUI) yeni renk ve yazıyla; yazı turunda da iki kare (TR galibiyet, EN yenilgi).
                yield return SonucKare("sonuc_tr_galibiyet", true, false, 0, "tr"); yield return SonucKare("sonuc_yenilgi", false, false, 0, "en");
                // 2026-11-30 (yasin: "her boyuttaki telefonda da çalışabilmeli, taşmamalı"): aynı menü turu en küçük (320×568, 4 inç) ve
                // en büyük (430×932) telefon boyunda da taranır; EN ×1 (en uzun metinler). Pencere sonunda eski boya döner.
                {
                    int yw = Screen.width, yh = Screen.height;
                    yield return Boyut(320, 568); root.ui.Kirlet(); yield return Bekle(10); yield return MenuTuru("kucuk_", true);
                    // 2026-12-22 (akıcılık turu: kısa ekranda Oyna VS figürleri yazının ve "Maça başla"nın arkasında): iPhone SE boyu Oyna.
                    yield return Boyut(375, 667); root.ui.Kirlet(); yield return Bekle(10); yield return MenuTuru("se_");
                    yield return Boyut(430, 932); root.ui.Kirlet(); yield return Bekle(10); yield return MenuTuru("buyuk_", true);
                    yield return Boyut(yw, yh); root.ui.Kirlet();
                }
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break;
            }
            // 2026-12-19 yüz ve canlılık kısa turu (`ekran/kisa-yuz-*`, gelişim belgesi #3 ve #6): 13 pozluk hızlı vuruş şeritleri (her
            // poz bir kare), göz kapağı/ağız hâlleri (açık, kırpma, efor, buruşma, mutlu) dört Oyuncak tipi ve dört maskotta yakın plan,
            // maçta rakibin başı tüyü izliyor mu (kare + açı), sayı arası üç yeni bekleme hareketi.
            if (kip == "yuz")
            {
                yield return Cek("00_ilk_kare");
                yield return MimikKareleri(); yield return OyunIsigiYuz();
                yield return KlipSeritleri("oyuncak", HIZLI_SERIT, 13);
                if (Ayar.ModelVar("kedi")) yield return KlipSeritleri("kedi", HIZLI_SERIT, 13);
                yield return YuzKareleri(); yield return BeklemeKareleri(); yield return BakisDuranKareleri(); yield return BakisKareleri();
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break;
            }
            if (kip == "gorsel")
            {
                // 2026-11-21 baş içine girme koruması (PlayerView.GirmeKoru): maskotun en çok giren üstten/backhand klipleri önce (süre sınırı).
                yield return Cek("00_ilk_kare"); yield return GucKareleri();   // 2026-11-22 güç yayı (kısa turun başında, süre sınırı)
                if (Ayar.ModelVar("kedi")) yield return KlipSeritleri("kedi", new[] { "bh_arka_clear", "bh_arka_smash", "bh_arka_drop", "bh_arka_drive", "rth", "serve", "clear" });
                yield return KlipSeritleri("oyuncak"); yield return FileKare();
                if (root.ui != null) { root.AnaMenu(); root.ui.SekmeAc(Sekme.Oyna); }
                for (int i = 0; i < 3; i++) { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 4) yield return null; yield return Cek("afis_" + i); }
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break;
            }
            // 2026-11-27 sonsuz kısa turu (`ekran/kisa-sonsuz-*`): yasin'in kaydında Sonsuz rallide 4 vuruştan sonra oyun dondu.
            // Ralli birkaç kez baştan oynanır; erişilen topa sırayla smaç/clear/drop kaydırılır, 2 sn'de bir durum yazılır (bekçi
            // iş parçacığı kare sayısını 10 sn'de bir loglar: donma varsa kare artmaz).
            if (kip == "sonsuz")
            {
                float[] hz = { 2.2f, 1.2f, .5f, 2.4f }; int vur = 0;
                for (int el = 0; el < 6; el++)
                {
                    root.DrilBaslat(Sonsuz.ID); float t0 = Time.realtimeSinceStartup, logT = 0; int kac = 0;
                    while (Time.realtimeSinceStartup - t0 < 40)
                    {
                        yield return null; var M = root.match; if (M == null) break;
                        if (root.ekran != Ekran.Oyun) { rap.AppendLine("el " + el + " bitti · ekran " + root.ekran + " · isabet " + (M.ogr != null ? M.ogr.isabet : -1)); break; }
                        Reach R; if (M.s != null && M.s.from == "op" && M.ReachInfo(out R)) { if (M.SwipeShot(new SwipeInput { dx = (vur % 3 - 1) * 40, dy = -200, speed = hz[vur % hz.Length], R = 40, dist = 4, side = 1 })) vur++; }
                        if (Time.realtimeSinceStartup - logT > 2) { logT = Time.realtimeSinceStartup; rap.AppendLine("el " + el + " t " + (logT - t0).ToString("F0") + " · saat " + M.realClock.ToString("F1") + " · isabet " + (M.ogr != null ? M.ogr.isabet + "/" + M.ogr.dene : "-") + " · top " + (M.s == null ? "yok" : M.s.dead ? "yerde" : M.s.from) + " · ts " + Time.timeScale + " · paused " + root.paused + " · aralık " + UnityEngine.Rendering.OnDemandRendering.renderFrameInterval); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); }
                        if (Time.realtimeSinceStartup - t0 > 8 && kac++ % 600 == 0) yield return Cek("sonsuz_" + el + "_" + (int)(Time.realtimeSinceStartup - t0));
                    }
                    yield return Bekle(30); yield return Cek("sonsuz_sonu_" + el); if (root.ekran != Ekran.Menu) root.AnaMenu(); yield return Bekle(10);
                }
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break;
            }
            // 2026-11-27 reklam kısa turu (`ekran/kisa-reklam-*`): maç sonu ödüllü reklam teklifi ve × düğmesi. CI'da AdMob yok
            // (OdulluHazir hep false), ReklamZorla teklifi yalnız turda çizdirir; kural (OdulluReklam.Uygun) gerçek oyunda aynen.
            if (kip == "reklam")
            {
                ReklamZorla = true; Ayar.kariyerModu = false;
                foreach (var dl in new[] { "tr", "en" })
                {
                    Ayar.dil = dl; root.StartMatch(false, false, false); botAcik = false;
                    { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 4) yield return null; }
                    var mt = root.match; mt.sc[0] = 5; mt.sc[1] = 2; mt.matchDone = true; mt.between = true; mt.betweenT = 1.4f; float tz = Time.realtimeSinceStartup;
                    while (root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - tz < 8) yield return null;
                    yield return Bekle(40); yield return Cek("macsonu_reklam_" + dl); rap.AppendLine("reklam " + dl + " · ekran " + root.ekran);
                    root.ReklamGec(); yield return Bekle(10); yield return Cek("macsonu_reklam_gecildi_" + dl);
                    // 2026-12-14: final/online kendiliğinden açılan reklamın giriş ekranı kaldırıldı (macsonu_oto_ karesi yok). Sonsuz ralli zorluk çipleri ve kenar sayacı
                    root.AnaMenu(); yield return Bekle(10);
                    if (root.ui != null) { root.ui.AntrenmanAc(); yield return Bekle(20); yield return Cek("antrenman_sonsuz_" + dl); }
                    root.DrilBaslat(Sonsuz.ID); botAcik = true; { float t2 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t2 < 6) yield return null; }
                    yield return Cek("sonsuz_kenar_" + dl); botAcik = false; root.AnaMenu(); yield return Bekle(10);
                    // 2026-11-28 yarım saha (sol koridor) + antrenörün top yığını: çipler, 8 sn bot rallisi, sayaç raporu
                    Sonsuz.yarim = true;
                    if (root.ui != null) { root.ui.AntrenmanAc(); yield return Bekle(20); yield return Cek("antrenman_yarim_" + dl); }
                    root.DrilBaslat(Sonsuz.ID); botAcik = true; { float t2 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t2 < 8) yield return null; }
                    yield return Cek("sonsuz_yarim_" + dl);
                    if (root.match != null && root.match.ogr != null) rap.AppendLine("sonsuz yarım " + dl + " · isabet " + root.match.ogr.isabet + " · top " + root.match.ogr.dene + " · yarım " + root.match.YarimSaha);
                    botAcik = false; root.AnaMenu(); yield return Bekle(10); Sonsuz.yarim = false;
                }
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break;
            }
            // 2026-11-26 saha kısa turu (`ekran/kisa-saha-*`): yalnız saha kareleri (her saha bir maç anı + Oyna menüsü). Tam tur
            // 90 dk sınırında sonuç dalına yazamadan iptal oluyordu (Neon salon ilk turu, 26 Kas); saha görünümü için menü/dolap gerekmez.
            if (kip == "saha")
            {
                // 2026-12-18 (yasin: "ekleyeceğin sahaları da bana göster"): her saha oyun kamerasında ve üstten (çizgiler tam görünsün).
                string kam0 = Ayar.kamera;
                foreach (var sh in CourtView.SIRA) foreach (var km in new[] { kam0, "ust" })
                {
                    Ayar.model = "oyuncak"; Ayar.saha = sh; Ayar.kamera = km; root.KameraDegisti(); root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = true;
                    yield return Bekle(60); yield return Cek("saha_" + sh + (km == kam0 ? "" : "_ust")); root.AnaMenu(); yield return Bekle(5);
                }
                Ayar.kamera = kam0; root.KameraDegisti();
                if (root.ui != null) { string d0 = Ayar.dil; Ayar.dil = "tr"; root.ui.Kirlet(); root.ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); yield return HizliSahaKare(); Ayar.dil = d0; root.ui.Kirlet(); }
                yield return MekanKareleri();
                // 2026-12-01: antrenman ve online ortamları (mekan_14..18) hızlı maç akışında zorlanarak çekilir; hızlı maçınkiler saha_<ad> karelerinde.
                Ayar.kariyerModu = false; Ayar.saha = "turnuva";
                foreach (int mk in new[] { 13, 14, 15, 16, 17, 18, 19 }) { root.AnaMenu(); yield return Bekle(10); root.ekranMekan = mk; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60); yield return Cek("ortam_" + (mk + 1)); }
                root.ekranMekan = -1; root.AnaMenu(); yield return Bekle(10);
                yield return OnlineDansKareleri();
                Ayar.saha = "neon"; root.SahaDegisti(); Ayar.antrenman = true; if (root.ui != null) { root.ui.Kirlet(); root.ui.SekmeAc(Sekme.Kariyer); root.ui.SekmeAc(Sekme.Oyna); yield return Bekle(40); yield return Cek("menu_neon_oyna"); for (int k = 1; k <= 5; k++) { yield return new WaitForSecondsRealtime(.9f); yield return Cek("menu_kiskirt_" + k); } }   // antrenman görüldü: Oyna afişi (sen, VS, rakip) çizilir; 26 Kas: kışkırtma düellosu ~1 sn arayla 5 kare
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break;
            }
            if (kip == "kahu") { yield return KahUTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 smaç pozu u taraması
            if (kip == "titreme") { yield return TitremeTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 menü yazı titremesi (EkranTuruTitreme.cs)
            if (kip == "perf") { yield return AkiciTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 akıcılık denetimi (EkranTuruPerf.cs)
            if (kip != null && kip.StartsWith("tektik")) { yield return TekTikTuru(kip); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23 bir dokunuş bir ses (EkranTuruTekTik.cs)
            if (kip == "erisim") { yield return ErisimTuru(); Application.Quit(0); yield break; }   // 2026-12-26 ekran okuyucu ağacı (EkranTuruErisim.cs)
            if (kip == "profilkart") { yield return ProfilKartTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-28 Profil kartı on üç boy × dokuz dil (EkranTuruProfilKart.cs)
            if (kip == "yazibas") { yield return YaziBasTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-28 dokunulur yazılar gerçekten basılıyor mu (EkranTuruYaziBas.cs)
            if (kip == "gelisim") { yield return GelisimTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-28 gelişim puanı her girişten verilir ve geri alınır (EkranTuruGelisim.cs)
            if (kip == "uzakurun") { for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null; yield return PfUzakUrun(); HzYaz(); Application.Quit(0); yield break; }   // 2026-12-23 ürünlerin sade eşleri (EkranTuruPerf.cs)
            if (kip == "hizyer") { Application.logMessageReceived += HzGunluk; root.AnaMenu(); yield return Bekle(60); yield return HzYerlesim(); HzYaz(); Application.Quit(0); yield break; }   // 2026-12-26 yalnız yerleşim döngüsü (kısa)
            if (kip == "hiz") { yield return HizTuru(); HzYaz(); Application.Quit(0); yield break; }   // 2026-12-23 hız denetimi (EkranTuruHiz.cs, docs/performans.md)
            if (kip == "uzak") { yield return UzakTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 uzak model (EkranTuruPerf.cs)
            if (kip == "kahraman") { yield return Cek("00_ilk_kare"); yield return KahramanTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 menü kahramanı: her model × poz (EkranTuruKahraman.cs)
            if (kip == "sac") { yield return Cek("00_ilk_kare"); yield return SacTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 dolap saçları: ön, arka, şapka, bant, maç (EkranTuruSac.cs)
            if (kip == "isik") { yield return Cek("00_ilk_kare"); yield return IsikTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23 kort dolgu ışığı (EkranTuruIsik.cs)
            if (kip == "yuzurun") { yield return Cek("00_ilk_kare"); yield return YuzUrunTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 yenilenen yüz ürünleri (EkranTuruYuzUrun.cs)
            if (kip == "ten") { yield return Cek("00_ilk_kare"); yield return TenTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 ten tonları, dört beden: Dolap ve kort (EkranTuruTen.cs)
            if (kip == "courtpop") { yield return Cek("00_ilk_kare"); yield return CourtPopTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 Court Pop parçaları (EkranTuruCourtPop.cs)
            if (kip == "kart") { yield return Cek("00_ilk_kare"); yield return KartTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-27 online rakip kartı (EkranTuruKart.cs)
            if (kip == "paket") { yield return Cek("00_ilk_kare"); yield return PaketTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }
            if (kip == "yuva") { yield return Cek("00_ilk_kare"); yield return YuvaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-27 Dolap'ta seçili yuva, on üç boy (EkranTuruYuva.cs)
            if (kip == "harf") { yield return Cek("00_ilk_kare"); yield return HarfTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-28 yazı tipinde olmayan harfler (EkranTuruHarf.cs)
            if (kip == "dolapyazi") { yield return Cek("00_ilk_kare"); yield return DolapYaziTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-27 Dolap yazıları, on üç boy × dokuz dil (EkranTuruDolapYazi.cs)
            if (kip == "yarimmac") { yield return Cek("00_ilk_kare"); yield return YarimMacTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2027-01-01 yarım maç kartı (EkranTuruYarim.cs)
            if (kip == "oynahal") { yield return Cek("00_ilk_kare"); yield return OynaHal(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23 Oyna'nın bütün hâlleri, on üç boy (EkranTuruOynaHal.cs)
            if (kip != null && kip.StartsWith("ogretici")) { yield return Cek("00_ilk_kare"); yield return OgreticiTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-26 Nasıl oynanır, dersler, ilk oynanış (EkranTuruOgretici.cs)
            if (kip != null && kip.StartsWith("okuma")) { yield return Cek("00_ilk_kare"); yield return OkumaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-27 parmağın okunuşu, nişan dersi (EkranTuruOkuma.cs)
            if (kip == "antiz" || kip == "antiziki") { yield return Cek("00_ilk_kare"); yield return AntIzTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-24 antrenmanda topun izi açık/kapalı (EkranTuruAntIz.cs)
            if (kip == "kaydirma") { yield return Cek("00_ilk_kare"); yield return KaydirmaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-25 kaydırırken sahne tek parça
            if (kip == "portre") { yield return Cek("00_ilk_kare"); yield return PortreAyni(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-24 rakibin kart resmi = sahnedeki figür
            if (kip == "rekabetboy") { yield return Cek("00_ilk_kare"); yield return RekabetBoy(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-23 Oyna sahnesi bütün boylarda
            if (kip == "rekabetvideo") { yield return Cek("00_ilk_kare"); yield return RekabetVideo(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }
            if (kip == "rekabet") { yield return Cek("00_ilk_kare"); yield return RekabetTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-22 Oyna rekabet sahnesi
            if (kip == "sandik") { yield return Cek("00_ilk_kare"); yield return SandikTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-20 görev sandığı (EkranTuruSandik.cs)
            if (kip == "koleksiyon") { yield return Cek("00_ilk_kare"); yield return KoleksiyonTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-19 albüm + dereceli maç sonu (EkranTuruKoleksiyon.cs)
            // 2026-12-19 HUD kısa turu (`ekran/kisa-hud-*`, gelişim belgesi #1 + #9): üç kamerada maç HUD'u, smaç hızı kartı (sen/rakip),
            // vuruş anında raket izi (sert/orta/yumuşak, oyuncu net mi), duraklat (×1 ve ×2 yazı, TR ve EN), öğretici kartı. Önce/sonra
            // karşılaştırması için tur kodu iki dalda aynıdır; yeni HUD API'si yansımayla çağrılır (yoksa atlanır).
            if (kip == "ustalik") { yield return Cek("00_ilk_kare"); yield return UstalikTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-20 vuruş ustalığı + son maçlar formu (EkranTuruUstalik.cs)
            if (kip == "dalga") { yield return DalgaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-19 vuruş dalgası gövde örtüşmesi (EkranTuruDalga.cs)
            if (kip == "reklamsonuc") { yield return Cek("00_ilk_kare"); yield return ReklamSonucTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-24 maç sonu teklifi, on üç boy (EkranTuruReklamYer.cs)
            if (kip == "gecis" || kip == "gecis1" || kip == "gecis2" || kip == "gecis3") { yield return Cek("00_ilk_kare"); yield return GecisTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2027-01-01 bütün ekran geçişleri (EkranTuruGecis.cs)
            if (kip == "gecissalon") { yield return Cek("00_ilk_kare"); yield return GecisSalonTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2027-01-01 menü geçişleri (EkranTuruGecis.cs)
            if (kip != null && kip.StartsWith("salon")) { yield return Cek("00_ilk_kare"); yield return SalonTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-27 Çevrimiçi "Salon" (EkranTuruSalon.cs)
            if (kip == "reklamyer") { yield return Cek("00_ilk_kare"); yield return ReklamYerTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-24 yeni reklam yerleri, on üç boy (EkranTuruReklamYer.cs)
            if (kip == "birikim") { yield return Cek("00_ilk_kare"); yield return BirikimTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }
            if (kip == "menudil") { dilP = true; yield return MenuNoktaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-25 menü turunun ikinci parçası (yedi dil + Dolap deneme)
            if (kip == "menu") { yield return Cek("00_ilk_kare"); yield return MenuNoktaTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-20 hazır noktaları, yüzen sekme çubuğu, bekleme anları (EkranTuruMenu.cs)
            if (kip == "inis") { yield return Cek("00_ilk_kare"); yield return InisTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-28 yumuşak iniş, on üç boy (EkranTuruInis.cs)
            if (kip == "kayip") { yield return Cek("00_ilk_kare"); yield return KayipTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-28 kayıp kartı, on üç boy (EkranTuruKayip.cs)
            if (kip == "karne") { yield return Cek("00_ilk_kare"); yield return KarneTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }   // 2026-12-20 rakip karnesi, yakın kayıp, arkadaş karnesi (EkranTuruKarne.cs)
            if (kip == "hud") { yield return HudTuru(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }
            if (kip == "dolap") { yield return Cek("00_ilk_kare"); yield return MenuTuru(); yield return DugmeKareleri(); yield return SevincKareleri(); yield return Varyantlar(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); yield return MacSonuTani(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Application.Quit(0); yield break; }
            yield return Cek("00_ilk_kare"); Tani("acilis"); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            yield return MenuTuru(); if (root.HudKatman != null) rap.AppendLine("açılış süresi (gerçek, CI yazılım render'ı): " + root.HudKatman.AcilisTani);
            Ayar.antrenman = true; Ayar.easy = true; Ayar.target = 5; Ayar.reduce = false; if (root.ui != null) root.ui.Kirlet();   // r11: Oyna sekmesi ilk açılış kurulumunda kalıyordu
            yield return MenuTuru("", true); Ayar.yaziTest = 2; yield return MenuTuru("x2_", true); Ayar.yaziTest = 0; root.ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
            // 2026-10-26 yön A: Türkçe Oyna (CI dili İngilizce), sonra eski dile dönülür. 2026-10-29: yalnız Oyna değil bütün menü
            // turu Türkçe de (normal ve ×2), yazı taraması iki dilde de çalışsın (YaziTara).
            { string d0 = Ayar.dil; Ayar.dil = "tr"; root.ui.Kirlet(); yield return MenuTuru("tr_", true); Ayar.yaziTest = 2; yield return MenuTuru("x2_tr_", true);
              Ayar.yaziTest = 0; Ayar.dil = d0; root.ui.Kirlet(); root.ui.SekmeAc(Sekme.Kariyer); root.ui.SekmeAc(Sekme.Oyna); yield return Bekle(5); }
            yield return PerdeTuru();   // 2026-10-27 yön C: perde v2 ve açılış anı kareleri
            var modeller = new System.Collections.Generic.List<string> { "oyuncak" }; if (Ayar.ModelVar("rocketbox")) modeller.Add("rocketbox");   // 2026-11-15: Gerçekçi ve Sade build'den çıktı
            if (Resources.Load<GameObject>("karakter/sade") != null) modeller.Add("sade");
            foreach (var mdl in modeller)
            {
                Ayar.model = mdl; Ayar.saha = "salon"; root.ModelDegisti(); root.SahaDegisti();
                yield return Bekle(40); yield return Cek(mdl + "_01_menu");
                yield return Mac(mdl);
            }
            yield return Varyantlar();   // 2026-10-27 model/varyant turu (ekran/model)
            yield return Gercekci();     // 2026-10-27 Gerçekçi aksesuarları (ekran/gercekci)
            yield return TuycukTuru();   // 2026-10-29 Tüycük (dördüncü model; maçla biter, AnaMenu'ye döner)
            foreach (var s in new[] { "neon", "turnuva", "okul", "park" })
            {
                Ayar.model = "oyuncak"; Ayar.saha = s; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = true;
                yield return Bekle(60); yield return Cek("saha_" + s);
            }
            // 2026-10-26 kadraj: her açı iki ekran oranında: 390×845 (19,5:9, uzun ekran; ad eki yok, eski karelerle aynı ad) ve
            // 375×667 (iPhone SE, 16:9; "_se"). Pencere boyu turun içinde değişir, sonunda eskisine döner.
            int w0 = Screen.width, h0 = Screen.height;
            foreach (var en in new[] { "", "_se" })
            {
                if (en == "_se") yield return Boyut(375, 667);
                foreach (var k in new[] { "alcak", "ust", "yayin" })
                {
                    Ayar.kamera = k; Ayar.saha = "salon"; root.SahaDegisti(); root.KameraDegisti(); root.StartMatch(false, false, false); botAcik = true;
                    yield return Bekle(60); yield return Cek("kamera_" + k + en); Kadraj("kamera_" + k + en);
                    yield return KadrajTepe(k + en, false);   // 2026-10-27 yüksek top (Core/Kadraj)
                }
            }
            yield return KadrajTepeEk(w0, h0);
            yield return Boyut(w0, h0);
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; Ayar.kamera = "yayin"; root.SahaDegisti(); root.KameraDegisti();
            yield return ImzaKare("imza_mermi", KariyerVeri.Global(1, 5), false);
            yield return ImzaKare("imza_duvar_azalt", KariyerVeri.Global(0, 5), true);
            yield return GirisKare();
            yield return GucKareleri();   // 2026-11-22 güç yayı + top kuyruğu
            yield return GorevKare();
            yield return SonucKare("sonuc_galibiyet", true, false, 0, "en");   rap.AppendLine("sonuc_galibiyet · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));   // tur 2: matris düz, ikincil düğme stili var olmalı
            yield return SonucKare("sonuc_galibiyet_azalt", true, true, 0, "en");
            yield return SonucKare("sonuc_buyuk_galibiyet", true, false, 2, "en");   // HUD ×1,3 sınırında (Ayar.YaziK); "Büyük" yazı
            yield return SonucKare("sonuc_tr_galibiyet", true, false, 0, "tr");
            yield return SonucKare("sonuc_yenilgi", false, false, 0, "en");   rap.AppendLine("sonuc_yenilgi · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));   // tur 2: matris düz, ikincil düğme stili var olmalı
            yield return SonucKare("sonuc_seviye", true, false, 0, "tr");   rap.AppendLine("sonuc_seviye · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));   // 2026-11-01 seviye şeridi
            // 2026-11-02 hedef eşya: yolda (çubuk + kalan, büyük yazı) ve bu maçla hazır ("Hedefin hazır" ikincil düğmesi)
            yield return SonucKare("sonuc_hedef_buyuk", true, false, 2, "tr");   rap.AppendLine("sonuc_hedef_buyuk · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));
            yield return SonucKare("sonuc_hedef_hazir", true, false, 0, "tr");   rap.AppendLine("sonuc_hedef_hazir · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));
            yield return FileKare();   // 2026-10-27 ekran/file: file yakın planı (ayrı satır, başka dallar da bu listeye ekliyor)
            yield return DuyarliTuru();   // 2026-10-27 duyarlı yerleşim: SE / 13 / Pro Max / iPad, çentik taklidi, taşma denetimi
            yield return MenuSahne();
            yield return PerfTuru();   // 2026-10-27 performans turu 2 (kare süresi ve GC, GÖRELİ; ayrı satır)
            rap.AppendLine("çeviri eksik (İngilizce, tur boyunca) · " + L.Eksik.Count); foreach (var e in L.Eksik) rap.AppendLine("   ! çeviri yok · \"" + e + "\"");
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            Application.Quit(0);
        }

        static int IzSinif(string k)
        {
            switch (k) { case "smash": case "jump": case "rth": case "bh_arka_smash": case "kill": case "bh_kill": return 2; case "drop": case "bh_drop": case "bh_arka_drop": case "net": case "bh_net": case "net_spin": case "net_spin_sag": case "bh_net_spin": case "bh_net_spin_sol": case "net_capraz": case "bh_net_capraz": case "block": case "block_govde": case "lunge": case "bh_lunge": return 0; default: return 1; }
        }
        static readonly string[] IZ_AD = { "yumusak", "orta", "sert" };
        IEnumerator HudTuru()
        {
            var hud = root.HudKatman; var shz = typeof(Hud).GetMethod("SmacHiziGoster"); var shzTani = typeof(Hud).GetField("ShzTani");
            string kam0 = Ayar.kamera, dil0 = Ayar.dil; Ayar.kariyerModu = false; Ayar.dil = "tr";
            foreach (var km in GameRoot.KAMERA_SIRA)
            {
                Ayar.kamera = km; root.KameraDegisti(); root.StartMatch(false, false, false); botAcik = true;
                yield return Bekle(120); yield return Cek("hud_" + km + "_ralli");
                // vuruş anı: her iz sınıfından ilk salınımda (sw > .45, sen ya da rakip) kare; en çok 45 sn
                var cekildi = new bool[3]; float t0 = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t0 < 45 && !(cekildi[0] && cekildi[1] && cekildi[2]))
                {
                    yield return null; var M = root.match; if (M == null || root.ekran != Ekran.Oyun) break;
                    foreach (var a in new[] { M.me, M.op })
                    {
                        if (a == null || a.sw < .45f || a.sw > .75f) continue; int k = IzSinif(a.clip); if (cekildi[k]) continue; cekildi[k] = true;
                        string ad = "hud_" + km + "_iz_" + IZ_AD[k] + "_" + (a == M.me ? "ben" : "rakip"); bool ben = a == M.me;
                        // aynı karede yakın çekim (iz dünya uzayında, kare ilerlemeden): oyuncu ve raket izi birlikte, önden-yandan
                        yield return YakinNokta(ad + "_yakin", Kit.W(a.x, a.y, 0) + Vector3.up * 1.1f, new Vector3(1.5f, .8f, 2.6f * (ben ? 1 : -1)), 600, 600);
                        string izT = "iz yok"; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.isMe == ben) { var tr = pv.GetComponentInChildren<TrailRenderer>(); if (tr != null) { var ck = tr.colorGradient.colorKeys; izT = "iz nokta " + tr.positionCount + " · renk " + (ck.Length > 0 ? "#" + ColorUtility.ToHtmlStringRGB(ck[0].color) : "?") + " · genişlik " + tr.widthCurve.Evaluate(.3f).ToString("F3") + " · süre " + tr.time.ToString("F2"); } }
                        yield return Cek(ad); rap.AppendLine(ad + " · klip " + a.clip + " · sw " + a.sw.ToString("F2") + " · " + izT);
                    }
                }
                if (shz != null)
                {
                    var tut = typeof(Hud).GetField("ShzTurTut"); if (tut != null) tut.SetValue(null, true);
                    shz.Invoke(hud, new object[] { 312f, true }); yield return Bekle(4); yield return Cek("hud_" + km + "_smac_sen"); rap.AppendLine("hud_" + km + "_smac_sen · " + shzTani.GetValue(hud));
                    shz.Invoke(hud, new object[] { 287f, false }); yield return Bekle(4); yield return Cek("hud_" + km + "_smac_rakip"); rap.AppendLine("hud_" + km + "_smac_rakip · " + shzTani.GetValue(hud));
                    if (tut != null) tut.SetValue(null, false);
                }
                root.Duraklat(); yield return Bekle(20); yield return Cek("hud_" + km + "_duraklat");
                if (km == GameRoot.KAMERA_SIRA[0])
                {
                    string yz0 = Ayar.yazi; Ayar.yazi = "buyuk"; yield return Bekle(10); yield return Cek("hud_duraklat_buyuk");   // HUD üst sınırı ×1,3 (Ayar.YaziK)
                    root.Devam(); if (shz != null) { var tut = typeof(Hud).GetField("ShzTurTut"); if (tut != null) tut.SetValue(null, true); shz.Invoke(hud, new object[] { 312f, true }); yield return Bekle(4); yield return Cek("hud_buyuk_smac"); rap.AppendLine("hud_buyuk_smac · " + shzTani.GetValue(hud)); if (tut != null) tut.SetValue(null, false); }
                    root.Duraklat(); Ayar.yazi = yz0; yield return Bekle(10);
                    Ayar.dil = "en"; yield return Bekle(10); yield return Cek("hud_duraklat_en"); Ayar.dil = "tr";
                    Ayar.ses = false; yield return Bekle(15); yield return Cek("hud_duraklat_ses_kapali"); Ayar.ses = true;
                }
                root.Devam(); botAcik = false; root.AnaMenu(); yield return Bekle(10);
            }
            Ayar.kamera = kam0; root.KameraDegisti();
            // öğretici kartı (i / ? / Bitir düğmeleri) ve antrenör katmanı
            root.DrilBaslat("drop"); yield return Bekle(60); yield return Cek("hud_ogretici_kart");
            botAcik = true; yield return Bekle(60 * 5); yield return Cek("hud_ogretici_oyun"); botAcik = false;
            root.DrilBitir(); { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 10 && root.ekran != Ekran.Bitti) yield return null; }
            root.AnaMenu(); yield return Bekle(10); Ayar.dil = dil0;
        }
        IEnumerator Mac(string mdl)
        {
            root.StartMatch(false, false, false); botAcik = false;
            yield return Bekle(45); yield return Cek(mdl + "_02_servis_once");
            Tani(mdl);
            yield return Yakin(mdl + "_03_ben", root.match.me, true);
            yield return Yakin(mdl + "_04_rakip", root.match.op, false);
            yield return YakinNokta(mdl + "_05_hakemler", CourtView.HAKEM1 + new Vector3(0, .5f, 0), new Vector3(3.2f, .6f, -2.6f));
            yield return YakinNokta(mdl + "_06_servis_hakemi", CourtView.HAKEM2 + new Vector3(0, .5f, 0), new Vector3(-2.8f, .7f, -2.2f));
            botAcik = true; iz = new StringBuilder(); temasSay = 0; temasN.Clear();
            temas = new StringBuilder("kim,klip,sw,once,sonra,uzanW,pay,dirsek,hedefx,hedefy,hedefz,kafax,kafay,kafaz\n");
            iz.AppendLine("kare,t,dt,kim,klip,faz,alt,vAn,x,y,solx,soly,solz,sagx,sagy,sagz,elx,ely,elz,sapEl,pencere,donuk,sw,kafax,kafay,kafaz,topx,topy,topz,kilit,uzanW,uzanSonra,dirsek,donus,donusAyak,kalca");
            for (int i = 0; i < 10; i++) { yield return Bekle(14); yield return Cek(mdl + "_1" + i + "_ralli"); if (i == 2) Kadraj(mdl + "_12_ralli"); }
            yield return Serit(mdl, true); yield return Serit(mdl, false);
            yield return GeriSerit(mdl);   // 2026-10-27 ekran/kosu
            File.WriteAllText(Path.Combine(dir, mdl + "_anim_iz.csv"), iz.ToString()); iz = null; KosuOzet(mdl);
            // Temas örneklemi (2026-10-27 gece, uzanma katmanı): ralli sürer, 70 temasa ya da 60 sn'ye dek yalnız temas kareleri.
            { float t0 = Time.realtimeSinceStartup; while (temasSay < 70 && Time.realtimeSinceStartup - t0 < 60) yield return null; }
            File.WriteAllText(Path.Combine(dir, mdl + "_temas.csv"), temas.ToString()); temas = null;
            botAcik = false;
            yield return KlipSeritleri(mdl);   // 2026-10-27 ekran/kosu
        }
        // Animasyon izi (2026-10-26 gece, build 40 incelemesi): ralli kareleri ve şerit boyunca HER karede iki oyuncunun klibi,
        // fazı, alt katman ağırlığı, ayak bileği/el kemiği dünya konumu, raket sapının ele uzaklığı, raket kafası ve top
        // (temas karesinde kafa–top aralığı: salınım topa değiyor mu) (<model>_anim_iz.csv).
        // Ayak kayması ve raket kayması gerçek Unity pozundan buradan ölçülür (Core taklidi değil).
        StringBuilder iz, temas; int temasSay; readonly Dictionary<bool, int> temasN = new Dictionary<bool, int>();
        // Temas karesi: Athlete.tmN değiştiği ilk karede raket kafasının temas noktasına uzaklığı, katmandan önce (once = klibin
        // kendi pozu) ve sonra; aynı kare, aynı top. Servis dışarıda (uzanma servise uygulanmaz).
        void TemasIz(PlayerView pv, Athlete a, Match M)
        {
            int n; if (!temasN.TryGetValue(pv.isMe, out n)) n = a.tmN; temasN[pv.isMe] = a.tmN;
            if (temas == null || a.tmN == n || a.sw <= 0 || (M.s != null && M.s.serve)) return;
            var h = Kit.W(a.tmX, a.tmY, a.tmZ); var k = pv.TaniKafa; temasSay++;
            temas.AppendLine((pv.isMe ? "me" : "op") + "," + pv.TaniKlip + "," + F(a.sw) + "," + F(pv.TaniUzanOnce) + "," + F(pv.TaniUzanSonra) + "," + F(pv.TaniUzanW) + "," + F(pv.TaniUzanPay) + "," + F(pv.TaniDirsek)
                + "," + F(h.x) + "," + F(h.y) + "," + F(h.z) + "," + F(k.x) + "," + F(k.y) + "," + F(k.z));
        }
        static string F(float v) { return v.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture); }
        void LateUpdate()
        {
            if ((iz == null && temas == null) || root == null || root.match == null || root.ekran != Ekran.Oyun) return;
            var M = root.match;
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None))
            {
                if (pv.hakem) continue; var a = pv.isMe ? M.me : M.op; Vector3 l, r, e; float se;
                TemasIz(pv, a, M); if (iz == null) continue;
                if (!pv.TaniAyak(out l, out r, out e, out se)) continue;
                float vAn = 0; var f = typeof(Athlete).GetField("vAn"); if (f != null) vAn = (float)f.GetValue(a);
                iz.AppendLine(Time.frameCount + "," + F(Time.realtimeSinceStartup) + "," + F(Mathf.Min(.05f, Time.unscaledDeltaTime)) + "," + (pv.isMe ? "me" : "op") + "," + pv.TaniKlip + "," + F(pv.TaniFaz) + "," + F(pv.TaniAlt) + "," + F(vAn) + "," + F(a.x) + "," + F(a.y) + ","
                    + F(l.x) + "," + F(l.y) + "," + F(l.z) + "," + F(r.x) + "," + F(r.y) + "," + F(r.z) + "," + F(e.x) + "," + F(e.y) + "," + F(e.z) + "," + F(se) + "," + (M.HitWindow() ? 1 : 0) + "," + (M.freeze > 0 ? 1 : 0)
                    + "," + F(a.sw) + "," + F(pv.TaniKafa.x) + "," + F(pv.TaniKafa.y) + "," + F(pv.TaniKafa.z) + "," + (M.s != null ? F(Kit.W(M.s.x, M.s.y, M.s.z).x) + "," + F(Kit.W(M.s.x, M.s.y, M.s.z).y) + "," + F(Kit.W(M.s.x, M.s.y, M.s.z).z) : ",,") + "," + F(pv.TaniKilit) + "," + F(pv.TaniUzanW) + "," + F(pv.TaniUzanSonra) + "," + F(pv.TaniDirsek)
                    + "," + F(a.donus) + "," + F(a.donusAyak) + "," + F(pv.TaniKalca));
                KosuIz(pv, a, l, r);
            }
        }

        // ---- Koşu (2026-10-27, ekran/kosu) ----
        // Geri çekilme: kendi çerçevede gidiş fileden > 120°, anlık hız > 2 m/s. Unity pozundan yerdeki ayak kayması: alçak
        // ayağın (bilek y < en alçak + 3 cm) kareler arası yatay hızı; bot ölçümü (BotMac KosuYonleri) Core'dan, bu gerçek iskeletten.
        class KosuSay { public int geri, yan, sirt, ileri; public double geriKay, ileriKay; public int geriKayN, ileriKayN; public Vector3 l0, r0; public bool var; }
        readonly Dictionary<bool, KosuSay> kosu = new Dictionary<bool, KosuSay>();
        static bool Geri(Athlete a, bool isMe, out float th)
        {
            float yan = isMe ? a.svx : -a.svx, ileri = isMe ? -a.svy : a.svy; th = Mathf.Atan2(yan, ileri) * Mathf.Rad2Deg;
            return a.vAn > 2 && Mathf.Abs(th) > 120;
        }
        void KosuIz(PlayerView pv, Athlete a, Vector3 l, Vector3 r)
        {
            KosuSay k; if (!kosu.TryGetValue(pv.isMe, out k)) kosu[pv.isMe] = k = new KosuSay();
            float dt = Mathf.Max(1e-3f, Mathf.Min(.05f, Time.unscaledDeltaTime)), th;
            if (k.var && root.match.freeze <= 0)
            {
                bool solAlt = l.y < r.y; Vector3 p = solAlt ? l : r, p0 = solAlt ? k.l0 : k.r0;
                float kay = new Vector2(p.x - p0.x, p.z - p0.z).magnitude / dt; bool yerde = Mathf.Abs(l.y - r.y) > .03f;
                if (Geri(a, pv.isMe, out th))
                {
                    k.geri++; if (Mathf.Abs(a.donusAyak) > 45) k.yan++; if (pv.TaniKlip != null && pv.TaniKlip.StartsWith("back")) k.sirt++;
                    if (yerde && kay < 12) { k.geriKay += kay; k.geriKayN++; }
                }
                else if (a.vAn > 2 && Mathf.Abs(th) < 60 && yerde && kay < 12) { k.ileri++; k.ileriKay += kay; k.ileriKayN++; }
            }
            k.l0 = l; k.r0 = r; k.var = true;
        }
        void KosuOzet(string mdl)
        {
            foreach (var kv in kosu)
            {
                var k = kv.Value;
                rap.AppendLine("kosu_ozet " + mdl + " " + (kv.Key ? "ben" : "rakip") + " · geri çekilme " + k.geri + " kare, yan dönük %" + (100f * k.yan / Mathf.Max(1, k.geri)).ToString("F0")
                    + ", fileye bakıp geri geri (back_*) %" + (100f * k.sirt / Mathf.Max(1, k.geri)).ToString("F0") + ", yerdeki ayak kayması ort " + (k.geriKay / Mathf.Max(1, k.geriKayN)).ToString("F2")
                    + " m/s · öne koşu " + k.ileri + " kare, ayak kayması ort " + (k.ileriKay / Mathf.Max(1, k.ileriKayN)).ToString("F2") + " m/s");
            }
            kosu.Clear(); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // Geri çekilme şeridi: ben arka sahaya giderken (en çok 40 sn beklenir) 12 kare, arka-sağ yukarıdan (dönüş ve gidiş
        // birlikte görünür); her karede klip, faz, gövde/bacak dönüşü, kalça farkı, gidiş açısı ve hız rapora.
        IEnumerator GeriSerit(string mdl)
        {
            float t0 = Time.realtimeSinceStartup, th = 0; var M = root.match;
            while (Time.realtimeSinceStartup - t0 < 40 && !(M.s != null && !M.between && Geri(M.me, true, out th))) yield return null;
            if (!Geri(M.me, true, out th)) { rap.AppendLine("kosu_geri " + mdl + " · 40 sn'de geri çekilme olmadı"); yield break; }
            PlayerView ben = null; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.isMe && !pv.hakem) ben = pv;
            for (int i = 0; i < 12; i++)
            {
                var a = M.me; Geri(a, true, out th); var p = Kit.W(a.x, a.y, 0) + Vector3.up * 1.0f;
                rap.AppendLine("kosu_geri " + mdl + " " + i.ToString("00") + " · klip " + (ben != null ? ben.TaniKlip : "-") + " faz " + (ben != null ? ben.TaniFaz.ToString("F2") : "-") + " gövde " + a.donus.ToString("F0") + "° bacak " + a.donusAyak.ToString("F0")
                    + "° kalça " + (ben != null ? ben.TaniKalca.ToString("F0") : "-") + "° gidiş " + th.ToString("F0") + "° hız " + a.vAn.ToString("F1") + " ayakKlip " + a.ayakKlip + " hazırlık " + a.prepA.ToString("F2"));
                yield return YakinNokta(mdl + "_geri_" + i.ToString("00"), p, new Vector3(3.0f, 2.2f, -3.4f));
                yield return null;
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // Klip şeritleri: her vuruş × taraf ve ayak işi klibi, maç dışı bir figürle (ShowPoz: yalnız klip, katman/IK yok) 6
        // kare yan yana (1920×480). Vuruş kliplerinde kareler hazırlıktan takibe eşit aralıklı, temas karesi dahil; döngülerde
        // faz 0..5/6. "klip_poz" satırı: temas karesi ve sağ elin gövdeye göre yanı (+ sağ: forehand, − sol: backhand çaprazı).
        static readonly string[] KLIP_SERIT = { "karsila", "smash", "clear", "drop", "jump", "rth", "bh_over", "drive", "bh_drive", "kill", "bh_kill", "low", "bh_low", "net", "lunge", "bh_lunge", "block", "serve", "serve_bh", "serve_flick",
            "fwd", "run", "chasse_r", "chasse_l", "kros_r", "kros_l", "geri_r", "geri_l", "back_r", "back_l", "split", "bh_drop", "bh_net", "net_spin", "net_spin_sag", "bh_net_spin", "bh_net_spin_sol", "net_capraz", "bh_net_capraz", "block_govde", "bh_arka_clear", "bh_arka_smash", "bh_arka_drop", "bh_arka_drive" };
        // ---- Yüz mimikleri (2026-12-22, Sprint şekil anahtarları; yasin: "Göz kapaklarının da mükemmel gözükmesi gerek her açıdan
        // hareketleri de garip durmamalı") ----
        // Sprint erkek ve kadın: kapak yedi açıdan (ön, iki 3/4, iki yan, alt, üst) beş hâlde (açık, çeyrek, yarı, üç çeyrek, kapalı);
        // ifadeler ve üst üste binen çiftler önden ve 3/4'ten; kırpma eğrisi 120 kare/sn örneklenir (video: gerçek hız ve ağır çekim).
        // Güçlü, Uzun ve maskotlar (ilkel kapak) aynı yedi açıdan yarı ve tam kapalı.
        static readonly string[] MIMIK_ACI_AD = { "on", "34sol", "34sag", "yansol", "yansag", "alt", "ust" };
        static readonly Vector3[] MIMIK_ACI = { new Vector3(0, .04f, .95f), new Vector3(-.64f, .05f, .7f), new Vector3(.64f, .05f, .7f), new Vector3(-.95f, .05f, .1f), new Vector3(.95f, .05f, .1f), new Vector3(0, -.58f, .75f), new Vector3(0, .62f, .72f) };
        static readonly string[][] MIMIK_IFADE = { new[] { "gulumse" }, new[] { "sirit_sol", "kas_kalk_sag" }, new[] { "sirit_sag", "kas_kalk_sol" }, new[] { "dudak_buk", "kas_uzgun" }, new[] { "agiz_ac" },
            new[] { "bagir", "kas_cat" }, new[] { "sasir", "kas_kalk_sol", "kas_kalk_sag", "gozler_iri" }, new[] { "dis_sik", "kas_cat", "kisik" }, new[] { "yanak_sis" }, new[] { "bak_sol" }, new[] { "bak_sag", "kas_kalk_sol" },
            new[] { "bak_yukari" }, new[] { "bak_asagi", "kas_uzgun" }, new[] { "kirp_sol", "gulumse" }, new[] { "kirp_sol", "kirp_sag", "gulumse" }, new[] { "kisik", "sirit_sol" }, new[] { "gulumse", "agiz_ac" } };
        IEnumerator MimikKareleri()
        {
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0);
            var liste = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("oyuncak", null), new KeyValuePair<string, string>("oyuncak", "kadin"), new KeyValuePair<string, string>("oyuncak", "guclu"), new KeyValuePair<string, string>("oyuncak", "uzun") };
            foreach (var m in new[] { "kedi", "tavsan", "panda", "hamambocegi" }) if (Ayar.ModelVar(m)) liste.Add(new KeyValuePair<string, string>(m, null));
            float ref0 = 0;
            // Court Pop gözlük ve bıyığıyla: yüz oynarken parçalar yüze gömülmesin, havada kalmasın (iki takım, Sprint erkek ve kadın)
            string[][] takim = { new[] { "cp_supernova", "cp_kont" }, new[] { "cp_8bit", "cp_usta" } };
            string[][] takIfade = { new[] { "agiz_ac" }, new[] { "bagir", "kas_cat" }, new[] { "yanak_sis" }, new[] { "kas_kalk_sol", "kas_kalk_sag", "sasir", "gozler_iri" }, new[] { "kirp_sol", "kirp_sag", "gulumse" }, new[] { "dis_sik", "kisik" } };
            foreach (var tip in new string[] { null, "kadin" })
                for (int ti = 0; ti < takim.Length; ti++)
                {
                    var g = new GameObject("mimik_takim"); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, yuz = takim[ti][0], biyik = takim[ti][1] };
                    var pv = PlayerView.Build(g.transform, "oyuncak", true, Kit.Hex("#3aa0ff"), false, gor); yield return null;
                    pv.ShowStatic(pos, 0, 0); yield return null;
                    Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr) || !pv.SekilYuzVar) { Destroy(g); continue; }
                    if (ref0 <= 0) { ref0 = yr; mimikRef0 = yr; } float olc = Mathf.Clamp(yr / ref0, .6f, 2.5f);
                    for (int i = 0; i < takIfade.Length; i++)
                        foreach (int a in new[] { 0, 2, 4 })
                        {
                            pv.IfadeTemizle(); foreach (var k in takIfade[i]) pv.Ifade(k, 1);
                            yield return YakinNokta("mimik_takim_" + (tip ?? "erkek") + "_" + takim[ti][0] + "_" + takim[ti][1] + "_" + string.Join("+", takIfade[i]) + "_" + MIMIK_ACI_AD[a], yp, MIMIK_ACI[a] * olc, 360, 360);
                        }
                    Destroy(g); yield return null;
                }
            foreach (var kv in liste)
            {
                string ad = "mimik_" + kv.Key + (kv.Value != null ? "_" + kv.Value : "");
                var g = new GameObject("mimik_vitrin"); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = kv.Value };
                var pv = PlayerView.Build(g.transform, kv.Key, true, Kit.Hex("#3aa0ff"), false, gor); yield return null;
                pv.ShowStatic(pos, 0, 0); yield return null;
                float basY, omuz; Vector3 sb; int ak; pv.VaryantOzet(out basY, out omuz, out sb, out ak);
                Vector3 bas = pos + Vector3.up * (basY > .3f ? basY : 1.4f); float olc = 1;
                Vector3 yp; float yr; if (pv.YuzNokta(out yp, out yr)) { if (ref0 <= 0) { ref0 = yr; mimikRef0 = yr; } bas = yp; olc = Mathf.Clamp(yr / ref0, .6f, 2.5f); }
                bool sekil = pv.SekilYuzVar, kapakS = pv.KapakSekilVar; rap.AppendLine(ad + " · şekil anahtarlı yüz " + (sekil ? "var" : kapakS ? "yalnız kapak" : "yok"));
                float[] haller = kapakS ? new[] { 0, .25f, .5f, .75f, 1 } : new[] { .5f, 1 };
                for (int a = 0; a < MIMIK_ACI.Length; a++)
                    foreach (var c in haller)
                    {
                        if (kapakS) { pv.IfadeTemizle(); pv.Ifade("kirp_sol", c); pv.Ifade("kirp_sag", c); } else pv.YuzZorla(c, 0, 0);
                        yield return YakinNokta(ad + "_kapak_" + MIMIK_ACI_AD[a] + "_" + Mathf.RoundToInt(c * 100), bas, MIMIK_ACI[a] * olc, 360, 360);
                    }
                if (!sekil && kapakS && pv.YuzAnahtarVar("kas_cat"))   // Güçlü, Uzun: gövde ağında aynı adlı kaş ve göz anahtarları, ağız ilkel
                    for (int i = 0; i < MIMIK_IFADE.Length; i++)
                        for (int a = 0; a < 3; a += 2)
                        {
                            pv.IfadeTemizle(); foreach (var k in MIMIK_IFADE[i]) pv.Ifade(k, 1); yield return null; yield return null;
                            yield return YakinNokta(ad + "_ifade_" + i.ToString("00") + "_" + string.Join("+", MIMIK_IFADE[i]) + "_" + MIMIK_ACI_AD[a], bas, MIMIK_ACI[a] * olc, 360, 360);
                        }
                if (sekil)
                {
                    for (int i = 0; i < MIMIK_IFADE.Length; i++)
                        for (int a = 0; a < 3; a += 2)
                        {
                            pv.IfadeTemizle(); foreach (var k in MIMIK_IFADE[i]) pv.Ifade(k, 1);
                            yield return YakinNokta(ad + "_ifade_" + i.ToString("00") + "_" + string.Join("+", MIMIK_IFADE[i]) + "_" + MIMIK_ACI_AD[a], bas, MIMIK_ACI[a] * olc, 360, 360);
                        }
                    // yüz noktaları: her noktaya küçük kırmızı küre (YuzaBagla); nötr ve bagir + kaşlar + yanak, önden ve 3/4'ten
                    var kureler = new List<GameObject>();
                    foreach (var nk in new[] { "ust_dudak", "alt_dudak", "cene", "yanak_sol", "yanak_sag", "kas_sol", "kas_sag" })
                    {
                        var t = pv.YuzNoktasi(nk); if (t == null) { rap.AppendLine(ad + " · yüz noktası yok: " + nk); continue; }
                        var k = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(k.GetComponent<Collider>()); k.transform.position = t.position; k.transform.localScale = Vector3.one * .012f;
                        k.GetComponent<Renderer>().material = Kit.Lit(Color.red, .2f); pv.YuzaBagla(k.transform, nk); kureler.Add(k);
                    }
                    foreach (var dur in new[] { "notr", "bagir" })
                        for (int a = 0; a < 3; a += 2)
                        {
                            pv.IfadeTemizle(); if (dur == "bagir") { pv.Ifade("bagir", 1); pv.Ifade("kas_kalk_sol", 1); pv.Ifade("kas_kalk_sag", 1); pv.Ifade("yanak_sis", .5f); }
                            yield return YakinNokta(ad + "_nokta_" + dur + "_" + MIMIK_ACI_AD[a], bas, MIMIK_ACI[a] * olc, 360, 360);
                        }
                    foreach (var k in kureler) Destroy(k);
                    // kırpma eğrisi (PlayerView.KirpEgri) 120 kare/sn; önden ve 3/4'ten
                    for (int a = 0; a < 2; a++)
                        for (int f = 0; f * (1 / 120f) < PlayerView.KirpSure + .06f; f++)
                        {
                            float c = PlayerView.KirpEgri(f / 120f); pv.IfadeTemizle(); pv.Ifade("kirp_sol", c); pv.Ifade("kirp_sag", c);
                            yield return YakinNokta(ad + "_video_" + (a == 0 ? "on" : "34") + "_" + f.ToString("000"), bas, MIMIK_ACI[a == 0 ? 0 : 2] * olc, 320, 320);
                        }
                    pv.IfadeTemizle();
                }
                Destroy(g); yield return null;
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        static readonly string[] HIZLI_SERIT = { "kill", "bh_kill", "drive", "bh_drive", "block" };
        // Yüz hâlleri: (kapak, açık ağız, yassı ağız). Figür fileye bakar, kamera yüzün önünde.
        static readonly Vector3[] YUZ_HAL = { Vector3.zero, new Vector3(1, 0, 0), new Vector3(.55f, .9f, 0), new Vector3(.95f, 0, .85f), new Vector3(.38f, .55f, 0) };
        static readonly string[] YUZ_AD = { "acik", "kirp", "efor", "burus", "mutlu" };
        float yuzRef;
        IEnumerator YuzKareleri()
        {
            var liste = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("oyuncak", null), new KeyValuePair<string, string>("oyuncak", "kadin"), new KeyValuePair<string, string>("oyuncak", "uzun"), new KeyValuePair<string, string>("oyuncak", "guclu") };
            foreach (var m in new[] { "kedi", "tavsan", "panda", "hamambocegi" }) if (Ayar.ModelVar(m)) liste.Add(new KeyValuePair<string, string>(m, null));
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0);
            foreach (var kv in liste)
            {
                string ad = kv.Key + (kv.Value != null ? "_" + kv.Value : "");
                var g = new GameObject("yuz_vitrin"); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = kv.Value };
                var pv = PlayerView.Build(g.transform, kv.Key, true, Kit.Hex("#3aa0ff"), false, gor); yield return null;
                pv.ShowStatic(pos, 0, 0); yield return null;
                float basY, omuz; Vector3 sb; int ak; pv.VaryantOzet(out basY, out omuz, out sb, out ak);
                Vector3 bas = pos + Vector3.up * (basY > .3f ? basY : 1.4f); Vector3 yon = new Vector3(0, .04f, .95f);
                // r424: maskotta baş y oyuncakla aynı (1.28) çıktı, gözler kadrajın üstünde kaldı: hedef yüz çerçevesinden, uzaklık baş ölçeğiyle.
                Vector3 yp; float yr; if (pv.YuzNokta(out yp, out yr)) { if (yuzRef <= 0 && kv.Key == "oyuncak") yuzRef = yr; bas = yp; if (yuzRef > 0) yon *= Mathf.Clamp(yr / yuzRef, .6f, 2.5f); }
                for (int i = 0; i < YUZ_HAL.Length; i++)
                {
                    bool ok = pv.YuzZorla(YUZ_HAL[i].x, YUZ_HAL[i].y, YUZ_HAL[i].z);
                    rap.AppendLine("yuz " + ad + " " + YUZ_AD[i] + " · parça " + (ok ? "var" : "yok") + " · baş y " + basY.ToString("F2"));
                    yield return YakinNokta(ad + "_yuz_" + i + "_" + YUZ_AD[i], bas, yon, 480, 480);
                }
                // Derinlik denemesi: kapalı göz + açık ağız, parçalar çerçevede .04 ve .08 öne (yüze gömülüyorsa hangisi yeter).
                foreach (var ek in new[] { .03f, .06f })
                {
                    Aksesuar.YuzZEk = ek; pv.YuzZorla(1, .9f, 0);
                    yield return YakinNokta(ad + "_yuz_z" + Mathf.RoundToInt(ek * 100), bas, yon, 480, 480);
                }
                Aksesuar.YuzZEk = 0; pv.YuzZorla(1, .9f, 0);
                yield return YakinNokta(ad + "_yuz_yan", bas, new Vector3(.75f, .06f, .55f) * (yon.z / .95f), 480, 480);   // yandan: kapak gözlük gibi çıkıntı yapmasın
                Destroy(g); yield return null;
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // Sayı arası yeni bekleme hareketleri (Dolap önizlemesinin yolu: ShowSevinc), oyuncak ve kedi, dört an.
        IEnumerator BeklemeKareleri()
        {
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0), hedef = pos + Vector3.up * 1.0f;
            foreach (var mdl in new[] { "oyuncak", "kedi" })
            {
                if (mdl != "oyuncak" && !Ayar.ModelVar(mdl)) continue;
                var g = new GameObject("bekleme_vitrin"); var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex("#3aa0ff")); yield return null;
                foreach (var id in new[] { "parmak_ucu", "cevir", "tuy" })
                    foreach (var t in new[] { .25f, .5f, .75f, 1.0f })
                    {
                        pv.ShowSevinc(pos, 0, id, t); yield return null; pv.ShowSevinc(pos, 0, id, t);
                        rap.AppendLine("bekleme " + mdl + " " + id + " t " + t.ToString("F2") + " · baş itme " + (pv.GirmeTani * 100).ToString("F1") + " cm");
                        yield return YakinNokta(mdl + "_bekleme_" + id + "_" + (int)(t * 100), hedef, new Vector3(1.3f, .5f, 2.6f), 480, 640);
                    }
                Destroy(g); yield return null;
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // Duran figürde bakış: başın önünde/yanında/üstünde beş nokta; düzeltme öncesi/sonrası sapma, önden yakın kare.
        static readonly Vector3[] BAKIS_NOKTA = { new Vector3(-1.6f, 0, 2), new Vector3(1.6f, 0, 2), new Vector3(0, 2.2f, 1.6f), new Vector3(0, -.9f, 2), new Vector3(2.4f, .6f, -.6f) };
        static readonly string[] BAKIS_AD = { "sol_on", "sag_on", "yukari", "asagi", "sag_arka" };
        IEnumerator BakisDuranKareleri()
        {
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0);
            foreach (var mdl in new[] { "oyuncak", "kedi" })
            {
                if (mdl != "oyuncak" && !Ayar.ModelVar(mdl)) continue;
                var g = new GameObject("bakis_vitrin"); var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex("#3aa0ff")); yield return null;
                pv.ShowStatic(pos, 0, 0); yield return null;
                float basY, omuz; Vector3 sb; int ak; pv.VaryantOzet(out basY, out omuz, out sb, out ak);
                Vector3 bas = pos + Vector3.up * (basY > .3f ? basY : 1.4f);
                for (int i = 0; i < BAKIS_NOKTA.Length; i++)
                {
                    bool ok = pv.BakisDene(bas + BAKIS_NOKTA[i]);
                    rap.AppendLine("bakis_duran " + mdl + " " + BAKIS_AD[i] + " · " + (ok ? "sapma önce " + pv.TaniBakisOnce.ToString("F0") + "° sonra " + pv.TaniBakisHata.ToString("F0") + "° · yüz gövdeye " + pv.TaniBakisYuz.ToString("F0") + "° istenen " + pv.TaniBakisHedef.ToString("F0") + "°" : "bakış kurulmadı"));
                    yield return YakinNokta(mdl + "_bakis_" + i + "_" + BAKIS_AD[i], bas, new Vector3(.35f, .1f, 1.3f), 480, 480);
                }
                Destroy(g); yield return null;
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // Maçta bakış: bot ralli oynarken rakibin yüzü fileden yakın planda, 8 kare; her karede başın tüyden sapması (°).
        IEnumerator BakisKareleri()
        {
            root.StartMatch(false, false, false); botAcik = true; yield return Bekle(45);
            float t0 = Time.realtimeSinceStartup; int n = 0;
            while (n < 8 && Time.realtimeSinceStartup - t0 < 60)
            {
                var M = root.match; if (M.s == null || M.between) { yield return null; continue; }
                PlayerView rk = null; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.isMe && !pv.hakem) rk = pv;
                if (rk == null) break; var a = M.op; var p = Kit.W(a.x, a.y, 0) + Vector3.up * 1.35f;
                rap.AppendLine("bakis " + n + " · düzeltme " + rk.TaniBakis.ToString("F0") + "° · tüyden sapma önce " + rk.TaniBakisOnce.ToString("F0") + "° sonra " + rk.TaniBakisHata.ToString("F0") + "° · yüz gövdeye " + rk.TaniBakisYuz.ToString("F0") + "° istenen " + rk.TaniBakisHedef.ToString("F0") + "° · klip " + rk.TaniKlip + " · tüy " + Kit.W(M.s.x, M.s.y, M.s.z).ToString("F1") + " · kapak " + rk.TaniKapak.ToString("F2"));
                yield return YakinNokta("bakis_rakip_" + n, p, new Vector3(.9f, .35f, -2.2f), 480, 640); n++;
                yield return Bekle(12);
            }
            // Hızlı vuruşlarda (kill, block, drive ve backhand'leri) korumadan sonra ön kolun gövdeye en derin girişi, 40 sn ralli.
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) { pv.TaniHizliGirme = 0; pv.TaniHizliYer = "-"; }
            { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 40) yield return null; }
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem) rap.AppendLine("hizli_girme " + (pv.isMe ? "ben" : "rakip") + " · " + (pv.TaniHizliGirme * 100).ToString("F1") + " cm (idle tabanı düşülmüş, kol kalınlığı payıyla) · " + pv.TaniHizliYer);
            botAcik = false; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        IEnumerator KlipSeritleri(string mdl, string[] klipler = null, int kareN = 6)
        {
            var g = new GameObject("klip_serit"); var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex("#3aa0ff"));
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0), hedef = pos + Vector3.up * 1.0f;   // yan çizginin 1,6 m dışı, kendi yarım: kortta oyuncu yok, ışık aynı
            yield return null;
            // Süre (koşu turu 2400 sn; r42 832 sn sürdü): ayak işi şeritleri yalnız varsayılan modelde, 2000 sn'den sonra şerit yok.
            foreach (var clip in klipler ?? KLIP_SERIT)
            {
                if (pv.Model == null || Time.realtimeSinceStartup > 2000) { rap.AppendLine("klip_poz " + mdl + " · süre sınırı, kalan şeritler atlandı"); break; }
                if (mdl != "oyuncak" && Match.ADIM_BOY.ContainsKey(clip)) continue;
                int n; if (!Match.CLIP_N.TryGetValue(clip, out n)) n = 8; float hit; bool vurus = Match.CLIP_HIT.TryGetValue(clip, out hit); int hitF = vurus ? Mathf.FloorToInt(hit * n) : -1;
                var ph = new float[kareN];
                for (int i = 0; i < kareN; i++) ph[i] = vurus || !Match.ADIM_BOY.ContainsKey(clip) ? (Mathf.RoundToInt(i * (n - 1) / (float)(kareN - 1)) + .5f) / n : i / (float)kareN;
                if (hitF >= 0) { int en = 0; for (int i = 1; i < kareN; i++) if (Mathf.Abs(ph[i] * n - .5f - hitF) < Mathf.Abs(ph[en] * n - .5f - hitF)) en = i; ph[en] = (hitF + .5f) / n; }
                yield return new WaitForEndOfFrame();
                var cg = new GameObject("klip_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 50;
                if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);   // 2026-12-20: menüde ana kamera sahneyi çizmez (UiKok maske 0); r450'de gorsel turunun bütün şeritleri düz lacivertti (GucKareleri sonrası AnaMenu)   // dar (320 px) karede hamledeki raket de sığsın
                cg.transform.position = pos + new Vector3(1.5f, .8f, 3.2f); cg.transform.LookAt(hedef);
                // Her kare kendi 320×480 dokusuna çizilip şeride kopyalanır (2026-11-05): eskiden altı kare tek dokuya c.rect ile
                // çiziliyordu; kamera her Render'da bütün dokuyu temizlediği için şeritte yalnız son kare (klibin sonundaki hazır
                // duruş) 1920 px'e yayılmış görünüyordu: hamle ve file vuruşu şeritleri "duruş" gibi okunuyordu.
                var rt = new RenderTexture(320, 480, 24); c.targetTexture = rt; c.aspect = 320f / 480f; var sb = new StringBuilder("klip_poz " + mdl + " " + clip + " · n " + n + " temas karesi " + hitF + " · el yanı");
                var tex = new Texture2D(320 * kareN, 480, TextureFormat.RGB24, false); var prev = RenderTexture.active;
                for (int i = 0; i < kareN; i++)
                {
                    pv.ShowPoz(pos, 0, clip, ph[i]); c.Render();
                    RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 320, 480), i * 320, 0); RenderTexture.active = prev;
                    Vector3 l, r, e; float se; if (pv.TaniAyak(out l, out r, out e, out se)) sb.Append(" " + (e.x - pos.x).ToString("F2") + (Mathf.Abs(ph[i] * n - .5f - hitF) < .01f ? "*" : ""));
                    if (pv.GirmeTani > .005f) sb.Append(" [baş " + (pv.GirmeTani * 100).ToString("F0") + " cm itildi]");
                }
                tex.Apply(); c.targetTexture = null;
                File.WriteAllBytes(Path.Combine(dir, mdl + "_klip_" + clip + ".png"), tex.EncodeToPNG());
                Destroy(tex); Destroy(cg); rt.Release(); Destroy(rt); rap.AppendLine(sb.ToString());
            }
            Destroy(g); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // Şerit: bir vuruşun hazırlığından takibine ardışık kareler, figürü yandan izleyen ikinci kamerayla (oyun durmaz).
        // Hazırlık başlayınca (prepA > .3) 18 kare, her karede bir çekim; sonra bir araya getirmek turun dışında (Python).
        IEnumerator Serit(string mdl, bool ben)
        {
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 40) { var a0 = ben ? root.match.me : root.match.op; if (a0.prepA > .3f && a0.sw <= 0 && root.match.s != null) break; yield return null; }
            for (int i = 0; i < 18; i++)
            {
                var a = ben ? root.match.me : root.match.op; var p = Kit.W(a.x, a.y, 0) + Vector3.up * 1.0f; float s = ben ? 1 : -1;
                yield return YakinNokta(mdl + "_serit_" + (ben ? "ben" : "rakip") + "_" + i.ToString("00"), p, new Vector3(3.4f, .5f, 1.2f * s));
                yield return null;
            }
        }

        // Menü kareleri: açılış perdesi kalkana kadar bekler (sesler hazırlanınca, en çok 12 sn).
        // 2026-11-13 kısa tur (yasin: düğme yerleşimi/simetri): kısa turda Dolap, Hızlı maç ve Ayarlar da çekilir ki yerleşim
        // düzeltmesi tam tur (90 dk) beklemeden görülsün.
        // 2026-11-19: kısa tur sevinç karelerini çekmiyordu (MenuTuru yalnız tam turda Sevinç sayfasına iner); yeni kemik katmanı
        // hareketleri (ter, tel) derleme dışında görülemiyordu. Sayfa açılır, iki hareketin iki anı çekilir.
        // 2026-11-20 (yasin: "maç sonu sevinçte buga girdi"; ekran kaydında maç 5-2 bitmiş, oyuncu uçak pozunda, kare donuk, sonuç
        // kartı gelmiyor): maç sonu akışı seçili dansla gerçek yoldan geçer (matchDone + bekleme → EndMatch); o sırada düşen hata
        // satırları rapora yazılır. Dolap kipinin en sonunda: takılırsa öbür kareler çekilmiş olur.
        IEnumerator MacSonuTani()
        {
            var hatalar = new System.Collections.Generic.List<string>();
            Application.LogCallback yaz = (m, st, t) => { if ((t == LogType.Exception || t == LogType.Error || t == LogType.Assert) && hatalar.Count < 12) hatalar.Add(t + ": " + m + " @ " + (st != null && st.Length > 500 ? st.Substring(0, 500) : st)); };
            Application.logMessageReceived += yaz;
            string ms0; Ayar.KOZ.TryGetValue(Kozmetik.MAC_SONU, out ms0); bool km0 = Ayar.kariyerModu; int tur = 0;
            // Kariyer yolu (yasin'in kaydı: 5-2 galibiyet, Uçak): her galibiyet sıradaki basamağı açar, üretilmiş rakipler (Core/Rakipler)
            // ve kendi modelleri sırayla gelir; son iki tur Hızlı maç.
            foreach (var sv in new[] { "ucak", "nanik" })
            {
                Ayar.KOZ[Kozmetik.MAC_SONU] = sv; Ayar.kariyerModu = sv == "ucak"; Ayar.kariyerSecim = -1;
                root.StartMatch(false, false, false); botAcik = false;
                { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 4) yield return null; }
                var mt = root.match; mt.sc[0] = 5; mt.sc[1] = 2; mt.matchDone = true; mt.between = true; mt.betweenT = 1.4f; float tz = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - tz < .8f) yield return null; if (tur == 0 || sv != "ucak") yield return Cek("macsonu_" + sv + "_a");
                while (root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - tz < 6) yield return null;
                rap.AppendLine("macsonu " + sv + " · rakip " + (mt.stil != null ? mt.stil.isim + "/" + mt.stil.model + (mt.stil.uretilen ? "/üretilmiş" : "") : "-") + " · kariyer " + Ayar.kariyerModu + " · ekran " + root.ekran + " · süre " + (Time.realtimeSinceStartup - tz).ToString("F1") + " · hata " + hatalar.Count);
                yield return Bekle(30); yield return Cek("macsonu_" + sv + "_b" + (tur++));
            }
            // Gerçek maç sayısı (2026-11-21): yukarıdaki turlar skoru elle bitiriyor; yasin'in kaydında maç gerçek bir vuruşla (file dibi
            // öldürme) bitti ve oyuncuda bıyık, kanat, ördek terlik vardı. Bot maç sayısına kadar oynar, sayı olayları gerçek yoldan gelir.
            {
                string dil0 = Ayar.dil; var koz0 = new System.Collections.Generic.Dictionary<string, string>(Ayar.KOZ);
                string[][] kombin = { new[] { "krema_biyik", "ejderha_kanat" }, new[] { "biyik", "kelebek_kanat" }, new[] { "krema_biyik", "melek_kanat" } };
                for (int gi = 0; gi < kombin.Length; gi++)
                {
                    Ayar.dil = "en"; Ayar.KOZ[Kozmetik.MAC_SONU] = "ucak"; Ayar.KOZ[Kozmetik.BIYIK] = kombin[gi][0]; Ayar.KOZ[Kozmetik.SIRT] = kombin[gi][1]; Ayar.KOZ["ayak"] = "ordek_terlik";
                    Ayar.kariyerModu = gi != 2; Ayar.kariyerSecim = -1; root.StartMatch(false, false, false); botAcik = true;
                    var mt = root.match; float t0 = Time.realtimeSinceStartup, enUzun = 0; int sayi = 0;
                    // 2026-11-26 renkli maç: ilk turda her vuruş türünden bir kare (iz ve yıldız rengi) ve bir sayı karesi (konfeti).
                    var renkGoruldu = new System.Collections.Generic.HashSet<string>(); int sayi0 = -1, ben0 = 99;
                    while (!mt.matchDone && Time.realtimeSinceStartup - t0 < 90)
                    {
                        if (gi == 0 && mt.sc[0] < mt.target - 1 && Time.realtimeSinceStartup - t0 > 45) mt.sc[0] = mt.target - 1; else if (gi != 0 && mt.sc[0] < mt.target - 1) mt.sc[0] = mt.target - 1;
                        if (mt.sc[1] > 2) mt.sc[1] = 2; sayi = mt.sc[0] + mt.sc[1];
                        if (gi == 0 && mt.s != null && !mt.s.dead && mt.s.t > .04f && mt.s.t < .2f && renkGoruldu.Count < 4 && renkGoruldu.Add(mt.s.type)) yield return Cek("renk_vurus_" + mt.s.type);
                        if (gi == 0 && sayi0 >= 0 && mt.sc[0] == ben0 + 1 && Time.realtimeSinceStartup - t0 < 44 && !renkGoruldu.Contains("#sayi")) { renkGoruldu.Add("#sayi"); yield return Bekle(5); yield return Cek("renk_sayi"); }
                        sayi0 = sayi; ben0 = mt.sc[0]; yield return null;
                    }
                    float tz = Time.realtimeSinceStartup; bool kazandi = mt.sc[0] > mt.sc[1];
                    while (root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - tz < 8) { enUzun = Mathf.Max(enUzun, Time.unscaledDeltaTime); yield return null; }
                    rap.AppendLine("macsonu gerçek " + gi + " · " + kombin[gi][0] + "+" + kombin[gi][1] + " · bitti " + mt.matchDone + " · kazandı " + kazandi + " · skor " + mt.sc[0] + "-" + mt.sc[1] + " · ekran " + root.ekran + " · süre " + (Time.realtimeSinceStartup - tz).ToString("F1") + " · en uzun kare " + enUzun.ToString("F2") + " · hata " + hatalar.Count);
                    botAcik = false; yield return Bekle(20); yield return Cek("macsonu_gercek_" + gi);
                }
                Ayar.dil = dil0; foreach (var kv in koz0) Ayar.KOZ[kv.Key] = kv.Value;
            }
            foreach (var h in hatalar) rap.AppendLine("macsonu hata · " + h);
            if (ms0 != null) Ayar.KOZ[Kozmetik.MAC_SONU] = ms0; Ayar.kariyerModu = km0; Application.logMessageReceived -= yaz;
        }
        IEnumerator SevincKareleri()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.vitrin == null) yield break;
            ui.SekmeAc(Sekme.Soyunma); ui.SoyunmaSegment(2); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_SEVINC); yield return Bekle(25);
            foreach (var sv in new[] { "ter", "tel", "raket_vur", "bas_salla", "nefes" }) { root.vitrin.Sevinc(sv); int k = 0; foreach (float an in new[] { .15f, .32f, .45f, .58f, .72f, .9f }) { root.vitrin.TestSevincT = an; root.vitrin.a = 20; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("sevinc_" + sv + "_" + k++); } }
            // 2026-11-20 yeni danslar ve kışkırtmalar: tur başına altı an (akış ve mimik parçalarının yeri okunsun); nanik bir de
            // maskot modellerde (dil ve kaş yeri modelden modele değişir).
            foreach (var sv in new[] { "kivir", "disko", "nanik", "gelgel", "opucuk", "cikcik", "can_salla", "kar_topu", "fisek" }) { root.vitrin.Sevinc(sv); int k = 0; foreach (float an in new[] { .1f, .3f, .5f, .7f, .9f, 1.1f }) { root.vitrin.TestSevincT = an; root.vitrin.a = 20; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("yeni_" + sv + "_" + k++); } }
            { string m0 = Ayar.model; foreach (var md in new[] { "kedi", "panda", "robot", "hamambocegi" }) { if (!Ayar.ModelVar(md)) continue; Ayar.model = md; root.ModelDegisti(); yield return Bekle(30); foreach (var sv in new[] { "nanik", "cikcik" }) { root.vitrin.Sevinc(sv); root.vitrin.TestSevincT = .5f; root.vitrin.a = 20; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("mimik_" + md + "_" + sv); if (root.vitrin.Fig != null) rap.AppendLine("mimik " + md + " " + sv + " · " + root.vitrin.Fig.MimikTani); } } Ayar.model = m0; root.ModelDegisti(); yield return Bekle(20); }
            root.vitrin.TestSevincT = -1;   // 2026-11-19: akış okunsun diye altı kare (yasin: "kalas gibi")
            ui.Geri(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }
        IEnumerator DugmeKareleri()
        {
            var ui = root != null ? root.ui : null; if (ui == null) yield break;
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(30); yield return Cek("dugme_soyunma");
            ui.SekmeAc(Sekme.Oyna); ui.HizliMacAc(); yield return Bekle(20); yield return Cek("dugme_hizli"); ui.Geri();
            ui.AyarlarAc(); yield return Bekle(20); yield return Cek("dugme_ayarlar"); ui.Geri(); yield return Bekle(5);
        }

        IEnumerator MenuTuru(string ek = "ilk_", bool hepsi = false)
        {
            var ui = root != null ? root.ui : null; if (ui == null) { Debug.Log("EkranTuru: menü kabuğu yok"); yield break; }
            float t0 = Time.realtimeSinceStartup; while (root.HudKatman != null && root.HudKatman.PerdeVar && Time.realtimeSinceStartup - t0 < 12) yield return null;
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); yield return Cek("menu_" + ek + "oyna"); rap.AppendLine("menu_" + ek + "oyna · " + ui.SahneDurumu);
            if (!hepsi) yield break;
            ui.SekmeAc(Sekme.Kariyer); yield return Bekle(20); yield return Cek("menu_" + ek + "kariyer");
            ui.KariyerUstaSekme(true); yield return Bekle(20); yield return Cek("menu_" + ek + "kariyer_usta"); ui.KariyerUstaSekme(false); yield return Bekle(5);   // 2026-12-22 Konsept 03 bitiş: Şampiyon yolu sekmesi
            ui.KupaVitrinAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "kupa_vitrini"); ui.Geri(); yield return Bekle(5);   // 2026-12-22 Konsept 03 faz 2
            yield return Harita(ui, ek);
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(30); yield return Cek("menu_" + ek + "soyunma");
            yield return Soyunma(ui, ek);
            ui.SekmeAc(Sekme.Profil); yield return Bekle(20); yield return Cek("menu_" + ek + "profil");
            yield return Profil(ui, ek);
            ui.SekmeAc(Sekme.Oyna); ui.HizliMacAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "hizli"); ui.Geri();
            ui.SekmeAc(Sekme.Oyna); ui.DigerModlarAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "diger_modlar"); ui.Geri();
            ui.SekmeAc(Sekme.Oyna); ui.DefterAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "rakip_defteri"); ui.Geri();
            ui.SekmeAc(Sekme.Oyna); ui.SonsuzAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "sonsuz"); ui.Geri(); yield return Bekle(5);   // 2026-12-22 Konsept 03 bitiş: Sonsuz ralli sayfası
            ui.SekmeAc(Sekme.Oyna); ui.SeviyeYoluAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "seviye_yolu"); ui.Geri();   // 2026-11-10 Seviye yolu
            // 2026-11-21 arkadaş maçı sayfası (Linux'ta Game Center yok: "giriş gerekiyor" durumu) ve hareket seçimi
            ui.SekmeAc(Sekme.Oyna); ui.OnlineSekmeAc(0); ui.ArkadasAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "arkadas"); ui.OnlineSekmeAc(1); yield return Bekle(8); yield return Cek("menu_" + ek + "arkadas_oda"); ui.OnlineSekmeAc(2); yield return Bekle(8); yield return Cek("menu_" + ek + "arkadas_gc"); ui.OnlineSekmeAc(0); ui.Geri();
            ui.SekmeAc(Sekme.Oyna); ui.HareketSecAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "hareket_sec"); ui.Geri();
            ui.GelisimAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "gelisim"); ui.Geri();   // 2026-11-10 oyuncu gelişimi
            ui.AyarlarAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "ayarlar");
            // 2026-12-14: Ayarlar'ın altı (Dil ızgarası, Hakkında) ilk ekranda görünmüyordu; YaziTara/Cakisma kaydırma penceresi dışını
            // saymadığı için dil çiplerinin "Hakkında"nın altına girmesini hiçbir tur yakalamadı. Her dilde ve boyda alt kare de çekilir.
            ui.SayfaSonaKaydir(); yield return Bekle(10); yield return Cek("menu_" + ek + "ayarlar_alt"); ui.Geri(); yield return Bekle(5);
            // 2026-10-26 adım 7–8: antrenman sayfası (örnek yıldızlarla), görev kartı, Günün maçı kartı
            var eskiP = Ayar.ilerleme; var dp = new Ilerleme(); dp.DrilKaydet("derin", 3); dp.DrilKaydet("drop", 2); dp.DrilKaydet("kose", 1); dp.DrilKaydet("servis", 2); foreach (var gy in new[] { 4, 6, 6, 8, 9 }) dp.DrilGecmisEkle("derin", gy, 12); foreach (var gy in new[] { 3, 5 }) dp.DrilGecmisEkle("drop", gy, 12); Ayar.ilerleme = dp;   // 2026-10-30: ilerleme çizgisi
            ui.AntrenmanAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "antrenman");
            ui.SayfaSonaKaydir(); yield return Bekle(10); yield return Cek("menu_" + ek + "antrenman_alt");   // r13: aldatıcı vuruş listesi
            ui.DrilKartAc("kose"); yield return Bekle(20); yield return Cek("menu_" + ek + "gorev_karti"); ui.Geri(); ui.Geri(); yield return Bekle(5);
            ui.GunlukAc(); yield return Bekle(20); yield return Cek("menu_" + ek + "gunun_maci"); ui.Geri();
            dp.GunlukKazan(Gunluk.Tarih(System.DateTime.Now)); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); yield return Cek("menu_" + ek + "oyna_gunluk_alindi");
            Ayar.ilerleme = eskiP; ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }

        // Harita kareleri: örnek ilerleme (Tur 1'de dört basamak, farklı yıldızlarla), sonra Tur 1 tamam + Tur 2 yarısı.
        IEnumerator Harita(UiKok ui, string ek)
        {
            var eski = Ayar.ilerleme;
            var p = new Ilerleme(); p.tur[0][0] = 7; p.tur[0][1] = 3; p.tur[0][2] = 5; p.tur[0][3] = 1; Ayar.ilerleme = p;
            ui.KariyerTurSec(0); yield return new WaitForSecondsRealtime(.9f);   // 2026-11-29 (fikir 02:06 #7): KayarakGir 380 ms + .28 sn; yazılım GL'de 20 kare kısa kalıp rakipsiz kare çekiliyordu
            yield return Cek("menu_" + ek + "harita_tur1");
            ui.KariyerTurSec(1); yield return Bekle(15); yield return Cek("menu_" + ek + "harita_tur2_kilitli");
            ui.KariyerTurSec(0); ui.MacKartAc(KariyerVeri.Global(0, 4)); yield return Bekle(20); yield return Cek("menu_" + ek + "mac_karti");
            ui.Geri(); ui.MacKartAc(KariyerVeri.Global(0, 5)); yield return Bekle(20); yield return Cek("menu_" + ek + "mac_karti_final_kilitli"); ui.Geri();
            var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = b % 2 == 0 ? 7 : 3; q.tur[1][0] = 3; q.tur[1][1] = 1; Ayar.ilerleme = q;
            ui.KariyerTurSec(1); yield return new WaitForSecondsRealtime(.9f); yield return Cek("menu_" + ek + "harita_tur2");
            ui.MacKartAc(KariyerVeri.Global(1, 2)); yield return Bekle(20); yield return Cek("menu_" + ek + "mac_karti_tur2"); ui.Geri();
            // 2026-10-26 adım 9: Tur 3 (Avrupa) ve Tur 4 (Dünya Finalleri) örnek ilerlemeyle, Usta yolu kilitli ve açık
            var r = new Ilerleme(); for (int t = 0; t < 2; t++) for (int b = 0; b < 6; b++) r.tur[t][b] = b % 3 == 0 ? 7 : 3; r.tur[2][0] = 7; r.tur[2][1] = 3; r.tur[2][2] = 1; Ayar.ilerleme = r;
            ui.KariyerTurSec(2); yield return new WaitForSecondsRealtime(.9f); yield return Cek("menu_" + ek + "harita_tur3");
            ui.MacKartAc(KariyerVeri.Global(2, 3)); yield return Bekle(20); yield return Cek("menu_" + ek + "mac_karti_tur3"); ui.Geri();
            ui.KariyerTurSec(3); yield return Bekle(15); yield return Cek("menu_" + ek + "harita_tur4_kilitli");
            for (int b = 0; b < 6; b++) r.tur[2][b] = 3; r.tur[3][0] = 7; r.tur[3][1] = 3;
            ui.KariyerTurSec(3); yield return new WaitForSecondsRealtime(.9f); yield return Cek("menu_" + ek + "harita_tur4");
            ui.MacKartAc(KariyerVeri.Global(3, 2)); yield return Bekle(20); yield return Cek("menu_" + ek + "mac_karti_tur4_imza"); ui.Geri();
            for (int b = 0; b < 6; b++) r.tur[3][b] = 3; r.UstaIsle(0, true, true); r.UstaIsle(1, true, false); r.UstaIsle(2, false, true);
            ui.KariyerTurSec(3); yield return new WaitForSecondsRealtime(.9f); yield return Cek("menu_" + ek + "harita_tur4_usta");
            ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); yield return Cek("menu_" + ek + "oyna_usta"); ui.SekmeAc(Sekme.Kariyer);
            Ayar.ilerleme = eski; ui.Kirlet(); ui.KariyerTurSec(-1); yield return Bekle(5);
        }

        // Soyunma odası (2026-10-26, ekipman v2 + karakter): Tarz ve Görünüm segmentleri, raket ve kordaj yuva sayfaları (model
        // kartları, 5 çubuk, ▲/▼). Oyuncunun kendi kaydıyla: seçim değiştirilmez, yalnız bakılır; sonunda Ekipman'a dönülür.
        IEnumerator Soyunma(UiKok ui, string ek)
        {
            // 2026-10-30 Oyun | Görünüm: Oyun (tarz üstte, sonda ayakkabı tabanı), Görünüm › Renk ve raket, şapka ve yüz denemesi
            ui.SoyunmaSegment(0); yield return Bekle(20); yield return Cek("menu_" + ek + "soyunma_oyun");
            ui.SayfaSonaKaydir(); yield return Bekle(10); yield return Cek("menu_" + ek + "soyunma_oyun_taban");
            ui.SoyunmaSegment(2); yield return Bekle(20); yield return Cek("menu_" + ek + "soyunma_gorunum");
            // 2026-11-08 (yasin TF: Sırt/Ayakkabı/Forma/Sevinç çipine dokununca boş sayfa): oyuncunun yolu, çip (KategoriGec), Şapka
            // sayfasının dibinden. Önce eski davranış (kayma korunur), sonra düzeltme; rapora kayma ve yükseklikler yazılır.
            foreach (var eski in new[] { true, false })
            {
                UiKok.KategoriUsteKaydir = !eski;
                ui.KarakterAc(UiKok.KAR_SAPKA); yield return Bekle(30); ui.DolapSonaKaydir(); yield return Bekle(10);
                rap.AppendLine("dolap şapka dibi · " + ui.DolapTani);
                foreach (var kt in new[] { UiKok.KAR_SIRT, UiKok.KAR_AYK, UiKok.KAR_KIYAFET, UiKok.KAR_SEVINC })
                {
                    ui.KategoriGec(kt); yield return Bekle(25); rap.AppendLine("dolap çip " + kt + (eski ? " eski" : " yeni") + " · " + ui.DolapTani);
                    if (ek == "") yield return Cek("menu_dolap_cip_" + kt + (eski ? "_eski" : ""));
                }
            }
            UiKok.KategoriUsteKaydir = true;
            // 2026-11-07 Dolap › Raket: kimlik kartı, gerginlik, sap ölçüsü; sayfa sonunda teknik sayfa
            ui.KarakterAc(UiKok.KAR_KIYAFET); ui.RaketIncele(true); yield return Bekle(40); yield return Cek("menu_" + ek + "dolap_raket");
            ui.SayfaSonaKaydir(); yield return Bekle(10); yield return Cek("menu_" + ek + "dolap_raket_teknik"); ui.RaketIncele(false);
            // 2026-11-19 Dolap İncele: vitrin bütün alanda, liste gizli; ikinci çağrı listeye döner.
            ui.KarakterAc(UiKok.KAR_KIYAFET); ui.DolapIncele(true); yield return Bekle(40); yield return Cek("menu_" + ek + "dolap_incele"); ui.DolapIncele(false); yield return Bekle(10); ui.DolapTam(true, false); yield return Bekle(30); yield return Cek("menu_" + ek + "dolap_tam"); ui.DolapTam(false, false); yield return Bekle(10);
            ui.KarakterAc(UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, "kep"); yield return Bekle(40); yield return Cek("menu_" + ek + "karakter_sapka_kep");
            ui.KarakterDene(Kozmetik.SAPKA, "buyucu"); yield return Bekle(30); yield return Cek("menu_" + ek + "karakter_sapka_buyucu");
            ui.KarakterAc(UiKok.KAR_TEN); ui.KarakterDene(Kozmetik.YUZ, "gunes"); yield return Bekle(40); yield return Cek("menu_" + ek + "karakter_yuz_gunes");
            // 2026-10-31 K2/K4: deneme kategoriler arasında kalır (yüz + şapka), alt çubuk "Hepsini al"; kombin satırı gövdenin başında
            ui.KategoriGec(UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, "kep"); yield return Bekle(40); yield return Cek("menu_" + ek + "dolap_hepsini_al");
            // 2026-11-02 hedef eşya: Tüy yetmeyen tek deneme → alt çubukta "Hedef yap"; hedef yapılınca "Hedefin · n Tüy kaldı".
            // Oyuncunun Tüy'ü ve hedefi kare için değişir, sonra geri konur.
            {
                var vt = root.vitrin; vt.deneTip = vt.deneSac = vt.deneAyk = vt.deneSapka = vt.deneYuz = vt.deneSevinc = vt.deneMacSonu = vt.deneSirt = null;
                // r119: tur oyuncusu Sv 1, ücretli şapkaların seviyesi gelmemişti (kare çekilmedi); kare için XP Sv 30'a çıkar, sonra geri.
                int xp0 = Ayar.gear.eko.xp; Ayar.gear.eko.xp = 0; for (int L_ = 1; L_ < 30; L_++) Ayar.gear.eko.xp += Gear.SvEsik(L_);
                string hid = null; foreach (var o in Kozmetik.Liste(Kozmetik.SAPKA)) if (hid == null && o.fiyat > 0 && Kozmetik.Durum(Ayar.gear, Kozmetik.SAPKA, o.id, Ayar.KOZ[Kozmetik.SAPKA]) == ModelDurum.Alinir) hid = o.id;
                if (hid != null)
                {
                    int tuy0 = Ayar.gear.eko.tuy; bool hv = Ayar.HedefMi(Kozmetik.SAPKA, hid); Ayar.gear.eko.tuy = 0; Ayar.HedefYaz(null, null);
                    ui.KarakterDene(Kozmetik.SAPKA, hid); yield return Bekle(30); yield return Cek("menu_" + ek + "dolap_hedef_yap");
                    Ayar.HedefYaz(Kozmetik.SAPKA, hid); ui.KarakterDene(Kozmetik.SAPKA, hid); yield return Bekle(20); yield return Cek("menu_" + ek + "dolap_hedefin");
                    Ayar.gear.eko.tuy = tuy0; if (!hv) Ayar.HedefYaz(null, null); vt.deneSapka = null; ui.KarakterDene(Kozmetik.SAPKA, null);
                }
                else rap.AppendLine("dolap_hedef: Sv 30'da da ücretli alınabilir şapka yok, kare çekilmedi");
                Ayar.gear.eko.xp = xp0;
            }
            // 2026-11-01 Sevinç: sayfa (Yumruk önizlemesi) ve üç hareketin tepe anı (vitrin döngüsü 1,6 / 2,4 sn)
            ui.KarakterAc(UiKok.KAR_SEVINC); yield return Bekle(25); yield return Cek("menu_" + ek + "sevinc");
            if (ek == "") foreach (var sv in new[] { "kollar", "zipla", "alkis", "zafer", "egil", "iyi_oyun", "ter", "tel" }) { root.vitrin.Sevinc(sv); yield return Bekle(sv == "zipla" ? 18 : 30); yield return Cek("sevinc_" + sv); }
            // 2026-11-12 danslar: ikişer kare (farklı evre), hareketi azalt kapalıyken (salınımlı hâli görünsün)
            if (ek == "") { bool dr = Ayar.reduce; Ayar.reduce = false; foreach (var sv in PlayerView.DANSLAR) { root.vitrin.Sevinc(sv); yield return Bekle(22); yield return Cek("dans_" + sv + "_1"); { var df = root.vitrin.Fig; if (df != null) rap.AppendLine("dans " + sv + " · bacak kod " + df.TaniBacakKod + " r " + df.TaniBacakR.ToString("F3") + " kalçaAta " + df.TaniKalcaAta); } yield return Bekle(13); yield return Cek("dans_" + sv + "_2"); } Ayar.reduce = dr; }
            // 2026-11-10 smaç hareketleri (Kozmetik.SMAC): her hareketin temas öncesi (u .3) ve sonrası (u .75) karesi; saat sabit.
            if (ek == "") foreach (var sm in new[] { "duz", "yay", "makas", "donerek" }) foreach (var su in new[] { .3f, .75f })
                { Vitrin.TestSmacT = .35f + su / Match.JUMP_HIZ; root.vitrin.Sevinc("smac:" + sm); yield return Bekle(4); yield return Cek("smac_" + sm + (su < .5f ? "_once" : "_sonra")); }
            Vitrin.TestSmacT = -1;
            root.vitrin.Sevinc(null);
            // 2026-10-26 karakter tasarımı: Karakter alt sayfaları (Tip, Saç, Ayakkabı, Ten), yakın planlar (Yüz, Ayak, Tutuş:
            // kamera yumuşak geçişini bitirsin diye 40 kare) ve deneme kartı (alınmamış öğe vitrinde, kayda yazılmaz).
            ui.KarakterAc(UiKok.KAR_TIP); yield return Bekle(30); yield return Cek("menu_" + ek + "karakter_tip");
            ui.KarakterDene(Kozmetik.TIP, "guclu"); yield return Bekle(30); yield return Cek("menu_" + ek + "karakter_tip_deneme");
            ui.KarakterAc(UiKok.KAR_SAC); yield return Bekle(40); yield return Cek("menu_" + ek + "karakter_sac_yuz");
            ui.KarakterDene(Kozmetik.SAC, "afro"); yield return Bekle(40); yield return Cek("menu_" + ek + "karakter_sac_deneme");
            ui.KarakterAc(UiKok.KAR_AYK); yield return Bekle(40); yield return Cek("menu_" + ek + "karakter_ayakkabi_ayak");
            ui.KarakterDene("ayakkabi", "karbon"); yield return Bekle(30); yield return Cek("menu_" + ek + "karakter_ayakkabi_deneme");
            ui.KarakterAc(UiKok.KAR_TEN); yield return Bekle(30); yield return Cek("menu_" + ek + "karakter_ten");
            // 2026-10-31 ten tonu Oyuncak atlasına uygulanıyor mu (yasin: "Ten renkleri değiştirilemiyor"): açık ve koyu ton
            { string tn0 = Ayar.GORUNUM["ten"];
              foreach (var tn in new[] { "t1", "t5" }) { Ayar.GORUNUM["ten"] = tn; root.vitrin.Yenile(); ui.KarakterAc(UiKok.KAR_TEN); yield return Bekle(30); yield return Cek("menu_" + ek + "karakter_ten_" + tn); rap.AppendLine("ten " + tn + " model " + Ayar.model + " · " + PlayerView.TenTani);
                var tsb = new StringBuilder(); foreach (var rr in root.vitrin.Fig.GetComponentsInChildren<Renderer>()) if (rr.enabled && !rr.name.StartsWith("raket")) foreach (var mm in rr.sharedMaterials) tsb.Append(rr.name + "=" + (mm == null ? "-" : mm.name + "/" + (mm.mainTexture != null ? mm.mainTexture.name : "dokusuz") + "/" + ColorUtility.ToHtmlStringRGB(mm.color)) + " ");
                rap.AppendLine("ten_fig " + tn + " · " + tsb); }
              Ayar.GORUNUM["ten"] = tn0; root.vitrin.Yenile(); rap.AppendLine("vitrin rt " + root.vitrin.rt.width + "x" + root.vitrin.rt.height + " ekran " + Screen.width + "x" + Screen.height); }
            ui.KarakterAc(UiKok.KAR_KIYAFET); ui.VitrinOdak(Vitrin.TUTUS, "drive"); yield return Bekle(40); yield return Cek("menu_" + ek + "yakin_tutus_forehand");
            ui.VitrinOdak(Vitrin.TUTUS, "bh_drive"); yield return Bekle(40); yield return Cek("menu_" + ek + "yakin_tutus_backhand");
            // 2026-10-30 raket incelemesi: şaft ve boğaz (raket_koyu) da kopyada mı; dönüşün iki açısı
            ui.RaketIncele(true); yield return Bekle(60); yield return Cek("menu_" + ek + "raket_incele"); yield return Bekle(45); yield return Cek("menu_" + ek + "raket_incele_2");
            // 2026-10-30 raket tezgâhı: her parça kendi kadrajında, sonra üç kafa şekli (kordaj iki renkli: teller şekle uyuyor mu)
            foreach (var pr in new[] { "kafa", "cerceve", "saft", "grip", "kordaj" }) { ui.RaketParcaSec(pr); yield return Bekle(90); yield return Cek("menu_" + ek + "tezgah_" + pr); }
            string k0 = Ayar.RGOR["kafa"], d0 = Ayar.RGOR["desen"], s0 = Ayar.RGOR["saft"];
            Ayar.RGOR["desen"] = "iki"; Ayar.RGOR["saft"] = "mavi";
            foreach (var sk in RaketSekil.SIRA)
            {
                Ayar.RGOR["kafa"] = sk; root.vitrin.Yenile(); ui.RaketParcaSec("kafa"); yield return Bekle(50); yield return Cek("menu_" + ek + "tezgah_sekil_" + sk);
                ui.RaketParcaSec("kordaj"); yield return Bekle(50); yield return Cek("menu_" + ek + "tezgah_sekil_" + sk + "_kordaj");
            }
            ui.RaketIncele(false); yield return Bekle(10); Ayar.RGOR["kafa"] = "kalp"; root.vitrin.Yenile(); ui.VitrinOdak(Vitrin.TUTUS, "drive"); yield return Bekle(50); yield return Cek("menu_" + ek + "tutus_kalp");
            // 2026-11-01 ışın raketleri: her ışın kaplaması tutuş kadrajında (çerçeve çekirdeği, hale, kordaj parlaması). Kaplama
            // seviye ister; tur geçici olarak xp'yi Sv 30'a çıkarır ve geri koyar (kayda yazmaz).
            {
                int xp0 = Ayar.gear.eko.xp; string kp0 = Ayar.GORUNUM["kaplama"]; Ayar.gear.eko.xp = 1000000;
                foreach (var o in Karakter.Gorunum("kaplama")) if (o.parla) { Ayar.GORUNUM["kaplama"] = o.id; root.vitrin.Yenile(); ui.RaketIncele(true); yield return Bekle(60); yield return Cek("menu_" + ek + "raket_isin_" + o.id); ui.RaketIncele(false); }   // r112: tutuş kadrajı raket kafasını kesiyordu; inceleme görünümü bütün raketi gösterir
                if (ek == "") { Ayar.GORUNUM["kaplama"] = "isin_gok"; root.vitrin.Yenile(); ui.RaketParcaSec("cerceve"); yield return Bekle(60); yield return Cek("menu_tezgah_isin"); ui.RaketParcaSec(null); }
                Ayar.gear.eko.xp = xp0; Ayar.GORUNUM["kaplama"] = kp0;
            }
            Ayar.RGOR["kafa"] = k0; Ayar.RGOR["desen"] = d0; Ayar.RGOR["saft"] = s0; root.vitrin.Yenile(); ui.RaketParcaSec(null);
            ui.SoyunmaSegment(0); yield return Bekle(20); yield return Cek("menu_" + ek + "atolye");
            // 2026-11-01 Tüy dükkânı (Editor sahte mağazası fiyat verir). 2026-11-12 inceleme (#7): yalnız İngilizce 1× çekiliyordu;
            // Türkçe ve büyük yazı taşması görülmüyordu, artık her geçişte (menu_dukkan, menu_tr_dukkan, menu_x2_dukkan).
            ui.DukkanAc(); yield return Bekle(120); yield return Cek("menu_" + ek + "dukkan"); ui.Geri(); yield return Bekle(10);
            ui.YuvaAc("raket"); yield return Bekle(20); yield return Cek("menu_" + ek + "yuva_raket"); ui.Geri(); yield return Bekle(5);
            ui.YuvaAc("tel"); yield return Bekle(20); yield return Cek("menu_" + ek + "yuva_kordaj"); ui.Geri(); yield return Bekle(5);
        }

        // Profil örnek ilerlemeyle (kaydedilmez, sonunda eskisi geri konur): ad, iki tur bitmiş (Yerel şampiyon + Asya fatihi
        // unvanları), maç/smaç sayısı; ad girilmemiş hâl yukarıdaki "profil" karesinde.
        IEnumerator Profil(UiKok ui, string ek)
        {
            var eski = Ayar.ilerleme;
            var p = new Ilerleme(); for (int t = 0; t < 2; t++) for (int b = 0; b < 6; b++) p.tur[t][b] = 7;
            p.Ad = "Yasin"; p.Unvan = "yerel"; for (int i = 0; i < 12; i++) p.MacSay(3); Ayar.ilerleme = p;
            ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Profil);   // sekme önbelleği eski ilerlemeyle kalmasın (r89: "Player", tek unvan) yield return Bekle(20); yield return Cek("menu_" + ek + "profil_ornek");
            // 2026-10-31: bütün turlar bitmiş (beş unvan çipi tek satıra sığmıyordu, IMG_1517)
            for (int t = 0; t < p.tur.Length; t++) for (int b = 0; b < p.tur[t].Length; b++) p.tur[t][b] = 7;
            p.Unvan = "asya"; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Profil); yield return Bekle(20); yield return Cek("menu_" + ek + "profil_tum");
            ui.SeviyeAniTur(4, 6); yield return Bekle(40); yield return Cek("menu_" + ek + "seviye_ani"); ui.SeviyeAniKapat();   // 2026-10-31 seviye atlama anı
            // 2026-11-07 tur töreni (stüdyo GD1/GD5): Asya Turu altın mühürle; ardından bronz (12/18) ve iki rakip yenilmemiş hâli
            ui.TurTorenTur(1, true, 1, 2); yield return Bekle(40); yield return Cek("menu_" + ek + "tur_toren"); ui.SeviyeAniKapat();
            { var es = (int[])p.tur[1].Clone(); var ym = new[] { 7, 7, 3, 3, 1, 1 }; for (int b = 0; b < 6; b++) p.tur[1][b] = ym[b];
              ui.TurTorenTur(1, true, 0, 1); yield return Bekle(40); yield return Cek("menu_" + ek + "tur_toren_bronz"); ui.SeviyeAniKapat(); p.tur[1] = es; }
            Ayar.ilerleme = eski; ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Profil); yield return Bekle(5);
        }

        // 2026-11-30 tur mekânı kareleri: sekiz turun ilk basamağında kariyer maçı (arka duvar görselin kortsuz kısmı mı) ve
        // o turun Kariyer kartı. Kırpım cihazda uygulanmıyordu ve hiçbir kare bunu göstermiyordu; bu kareler o boşluğu kapatır.
        // 2026-12-01 (yasin: online maç sonunda iki taraf kazananın dansını izlesin, kaybeden 1-2 sn sonra geçebilsin): kaybedenin
        // gördüğü kareler. Online oturum CI'da kurulamaz; GameRoot.EkranOnlineDans aynı akışı çevrimdışı maçta açar. Kareler:
        // 1, 4 ve 10 sn (CI'da kare yavaş, kamera oyun saatine bağlı: yolda, varmış, "Geçmek için dokun" çıkmış), sonra sonuç kartı.
        // Turda bekleme uzatılır (GameRoot.DansTut dansDeneme); gerçek süreler (2,8 ve 1,5 sn) cihazda denenir.
        IEnumerator OnlineDansKareleri()
        {
            Ayar.kariyerModu = false; root.AnaMenu(); yield return Bekle(10);
            root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60);
            root.EkranOnlineDans(true); var m = root.match; int hd = m.target; m.sc[0] = hd - 4; m.sc[1] = hd - 1; botAcik = false;   // oyuncu oynamaz: sayıyı rakip alır
            for (int bk = 0; bk < 1500 && !m.matchDone; bk++) yield return null;   // gerçek sayı: sevinç sayı değişince başlar
            if (!m.matchDone) { m.sc[1] = hd; m.matchDone = true; m.between = true; m.betweenT = 1.4f; }   // servis bendeyse sayı gelmez: elle bitir
            float tz = Time.realtimeSinceStartup;
            foreach (var an in new[] { 1.0f, 4.0f, 10.0f }) { while (Time.realtimeSinceStartup - tz < an) yield return null; yield return Cek("online_dans_" + an.ToString("F1").Replace(",", ".")); rap.AppendLine("online_dans " + an + " · ekran " + root.ekran + " · geç yazısı " + root.DansGecAcik + " · skor " + m.sc[0] + "-" + m.sc[1]); }
            root.EkranOnlineDans(false); for (int bk = 0; bk < 600 && root.ekran != Ekran.Bitti; bk++) yield return null;   // bekleme biter, kart gelir
            yield return Bekle(30); yield return Cek("online_dans_kart"); rap.AppendLine("online_dans kart · ekran " + root.ekran);
            root.AnaMenu(); yield return Bekle(10);
        }
        IEnumerator MekanKareleri()
        {
            var eski = Ayar.ilerleme; bool km = Ayar.kariyerModu;
            for (int t = 0; t < 8 && t < KariyerVeri.Turlar.Length; t++)
            {
                if (!KariyerVeri.Turlar[t].Var) continue;
                var q = new Ilerleme(); for (int a = 0; a < t; a++) for (int b = 0; b < KariyerVeri.BASAMAK; b++) q.tur[a][b] = 1; Ayar.ilerleme = q;
                Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(t, 0);
                root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60); yield return Cek("mekan_" + (t + 1) + "_mac");
                botAcik = false; root.AnaMenu(); Ayar.kariyerSecim = -1;
                if (root.ui != null) { root.ui.Kirlet(); root.ui.SekmeAc(Sekme.Oyna); root.ui.SekmeAc(Sekme.Kariyer); yield return Bekle(30); yield return Cek("mekan_" + (t + 1) + "_kart"); }
            }
            Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1; if (root.ui != null) root.ui.Kirlet();
        }
        // Patron maçında imza hazırlığı: örnek ilerlemeyle Tur 2 finali (Nova, mermi drive) ya da Tur 1 finali (Rocco, duvar
        // blok); bot oynar, hazırlık başlayınca (Athlete.imzaT > 0) birkaç kare sonra çekilir. En çok 60 sn beklenir.
        IEnumerator ImzaKare(string ad, int g, bool azalt)
        {
            var eski = Ayar.ilerleme; var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = 1; for (int b = 0; b < 5; b++) q.tur[1][b] = 1; Ayar.ilerleme = q;
            bool r0 = Ayar.reduce, km = Ayar.kariyerModu; Ayar.reduce = azalt; Ayar.kariyerModu = true; Ayar.kariyerSecim = g;
            root.StartMatch(false, false, false); botAcik = true;
            float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 60 && !(root.match.op.imzaT > 0 && root.match.op.imzaId != null)) yield return null;
            yield return Bekle(6); yield return Cek(ad + (root.match.op.imzaT > 0 ? "" : "_yok"));
            botAcik = false; Ayar.ilerleme = eski; Ayar.reduce = r0; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1;
        }
        // 2026-11-22 güç yayı ve top kuyruğu (Hud.GucYayi/Kuyruk): normal maçta rakibin topu erişime gelince bot durur, tur
        // dümdüz bir drop, clear ve smaç kaydırır; vuruştan 0,2 sn sonra çekilir (yay 0,87 sn, kuyruk 0,45 sn görünür).
        IEnumerator GucKareleri()
        {
            root.StartMatch(false, false, false);
            string[] ad = { "drop", "clear", "smac" }; float[] hiz = { .5f, 1.2f, 2.2f };
            for (int i = 0; i < 3; i++)
            {
                // r245: drop karesi "_yok" çıktı (erişim karesinde top sayı arasına düştü); vuruş tutana dek 30 sn içinde yeniden dene.
                float t0 = Time.realtimeSinceStartup; Reach R; bool ok = false;
                while (!ok && Time.realtimeSinceStartup - t0 < 30)
                {
                    botAcik = true; yield return null;
                    if (root.match.s != null && root.match.s.from == "op" && root.match.ReachInfo(out R)) { botAcik = false; ok = root.match.SwipeShot(new SwipeInput { dx = 0, dy = -200, speed = hiz[i], R = 40, dist = 4, side = 1 }); }
                }
                botAcik = false;
                float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < .2f) yield return null;
                yield return Cek("guc_yayi_" + ad[i] + (ok ? "" : "_yok"));
            }
            root.AnaMenu(); yield return Bekle(5);
        }
        // 2026-11-06 ek tur: rakip girişi (Tur 2 finali Nova, ilk kez; kamera yaklaşmanın ortası, kart ve laf) ve sonsuz ralli
        // oynanırken (sayaç: vuruş · hız · rekor). Giriş geri sayımla açılır, tur onu kapalı tuttuğu için burada bir an açılır.
        const float GIRIS_ORTA = .55f;
        IEnumerator GirisKare()
        {
            var eski = Ayar.ilerleme; var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = 1; for (int b = 0; b < 5; b++) q.tur[1][b] = 1; Ayar.ilerleme = q;
            bool km = Ayar.kariyerModu; Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(1, 5);
            string gor = PlayerPrefs.GetString("tuytop_rakip_giris", ""); PlayerPrefs.DeleteKey("tuytop_rakip_giris");
            GameRoot.geriKapali = false; root.StartMatch(false, false, false); GameRoot.geriKapali = true;
            // r124: yazılım GL'de 36 kare 1,2 sn'lik girişi aşıyordu (kare "_yok" çıktı); girişin ortasını bekle, en çok 36 kare.
            { int k = 0; while (k++ < 36 && root.girisT > GIRIS_ORTA) yield return null; }
            yield return Cek(root.girisT > 0 ? "rakip_giris" : "rakip_giris_yok");
            root.GirisAtla(); PlayerPrefs.SetString("tuytop_rakip_giris", gor);
            Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1;
            root.DrilBaslat(Sonsuz.ID); botAcik = true; yield return Bekle(60 * 8); yield return Cek("sonsuz_oyun"); botAcik = false;
        }
        // 2026-10-26: antrenman görevi oynanırken (köşe smacı: hedef köşe, sayaç kartı) ve sonuç ekranı; Günün maçı oynanırken.
        IEnumerator GorevKare()
        {
            root.DrilBaslat("kose"); botAcik = true; yield return Bekle(60 * 6); yield return Cek("gorev_kose_oyun");
            // 2026-10-30 vuruş laboratuvarı: düz drop oynanırken sonuç kartı ve top izi (bot ilk topları vurur)
            root.DrilBitir(); { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 10 && root.ekran != Ekran.Bitti) yield return null; }
            // 2026-10-30 ilk top kartı (yasin: "ilk vuruşta yazılar çok yer kaplıyor"): görev başlar başlamaz, bot vurmadan
            botAcik = false; root.DrilBaslat("drop"); yield return Bekle(40); yield return Cek("gorev_ilk_top");
            // 2026-10-30 görev gösterimi: ilk top vuruş yerinde durur, hareket canlanır (en çok 8 sn bekle)
            { float tg0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - tg0 < 8 && !(root.match.ogr != null && root.match.ogr.dur)) yield return null; yield return Bekle(20); yield return Cek("gorev_gosterim"); rap.AppendLine("gorev_gosterim · dur " + (root.match.ogr != null && root.match.ogr.dur)); }
            botAcik = true; { float t1 = Time.realtimeSinceStartup; int n0 = root.match.drOlcumNo; while (Time.realtimeSinceStartup - t1 < 40 && root.match.drOlcumNo < n0 + 2) yield return null; }
            yield return Bekle(10); yield return Cek("gorev_lab_kart"); rap.AppendLine("gorev_lab_kart · ölçüm " + (root.match.drOlcum != null ? root.match.drOlcum.ad + " " + root.match.drOlcum.hedef : "yok"));
            root.DrilBitir(); float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 10 && root.ekran != Ekran.Bitti) yield return null;
            yield return Bekle(20); yield return Cek("gorev_sonuc"); botAcik = false;
            root.GunlukBaslat(); botAcik = true; yield return Bekle(60 * 3); yield return Cek("gunun_maci_oyun"); botAcik = false;
        }
        // 2026-10-26 yön A sonuç ekranı: örnek ilerlemeyle (Tur 1 ilk basamak üç yıldız) ikinci basamak maçı 11–7 biter, gerçek
        // EndMatch akışı (GameRoot.EkranBitir) çalışır; yıldızlar düşüp Tüy/XP sayımı bitsin diye 3,5 sn gerçek zaman beklenir.
        // Kayda giden ödül (Tüy, XP) CI'nın geçici kaydıdır; ilerleme ve ayarlar sonunda geri konur.
        IEnumerator SonucKare(string ad, bool won, bool azalt, int yazi, string dil)
        {
            var eski = Ayar.ilerleme; var q = new Ilerleme(); q.tur[0][0] = 7; Ayar.ilerleme = q;
            bool r0 = Ayar.reduce, km = Ayar.kariyerModu; string d0 = Ayar.dil; Ayar.reduce = azalt; Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(0, 1);
            string y0 = Ayar.yazi; if (yazi > 0) Ayar.yazi = "buyuk"; Ayar.dil = dil;   // sonuç ekranı IMGUI: yaziTest değil YaziK (×1,3)
            root.StartMatch(false, false, false); botAcik = false;
            { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 4) yield return null; }   // r16: maç başı rakip kartı kalksın (gerçek akışta maç sonunda yok)
            // 2026-11-04: gerçek akışta her maç perdenin arkasında Resources.UnloadUnusedAssets'ten geçer (Hud bosalt); tur bu yolu
            // atlıyordu ve yalnız GUIStyle'da tutulan dokuların silinmesini (yasin'in kutusuz kart / zeminsiz düğme görüntüsü) görmedi.
            yield return Resources.UnloadUnusedAssets();
            // 2026-11-01 zafer anı: galibiyet gerçek maç sonu akışından geçer (matchDone + 1,4 sn bekleme → MatchEnd), kamera o
            // sürede kazanana döner; ilk karede yolun iki anı çekilir. sonuc_seviye: XP seviye eşiğinin hemen altında (seviye şeridi).
            if (ad == "sonuc_seviye") { int L, k, gr; Ayar.gear.OyuncuSv(out L, out k, out gr); if (gr > 0) Ayar.gear.eko.xp += gr - k - 5; }
            // Hedef kareleri: seviyesi gelmiş en pahalı ücretli kozmetik hedef; "hazır"da Tüy fiyatın 10 altında (galibiyet ödülü geçirir),
            // "büyük"te fiyatın üçte biri. Kayıt ve Tüy sonunda geri konur.
            string hedef0 = PlayerPrefs.HasKey(Hedef.ANAHTAR) ? PlayerPrefs.GetString(Hedef.ANAHTAR) : null; int tuyH0 = Ayar.gear.eko.tuy; bool hedefKare = ad.StartsWith("sonuc_hedef");
            if (hedefKare)
            {
                string hk = null, hi = null; int hf = 0;
                foreach (var kat in Kozmetik.KAT) foreach (var o in Kozmetik.Liste(kat)) if (o.fiyat > hf && Kozmetik.Durum(Ayar.gear, kat, o.id, Ayar.KOZ[kat]) == ModelDurum.Alinir) { hk = kat; hi = o.id; hf = o.fiyat; }
                if (hk == null) rap.AppendLine(ad + " · seviyesi gelmiş ücretli kozmetik yok, hedef satırı çıkmaz");
                else { Ayar.HedefYaz(hk, hi); Ayar.gear.eko.tuy = ad == "sonuc_hedef_hazir" ? hf - 10 : hf / 3; }
            }
            root.match.sc[0] = won ? 11 : 7; root.match.sc[1] = won ? 7 : 11;
            if (won)
            {
                var m = root.match; m.matchDone = true; m.between = true; m.betweenT = 1.4f; float tz = Time.realtimeSinceStartup;
                if (ad == "sonuc_galibiyet") foreach (var an in new[] { .45f, 1.0f }) { while (Time.realtimeSinceStartup - tz < an) yield return null; yield return Cek("zafer_an_" + an.ToString("F2").Replace(",", ".")); }
                while (root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - tz < 6) yield return null;
                if (root.ekran != Ekran.Bitti) { rap.AppendLine(ad + " · maç sonu akışı gelmedi, doğrudan bitiriliyor"); root.EkranBitir(true); }
            }
            else root.EkranBitir(false);
            float t0 = Time.realtimeSinceStartup;
            if (ad == "sonuc_galibiyet" || ad == "sonuc_tr_galibiyet")   // 2026-10-29 uçan tüyler (Hud.TuyUcus): yolda iki an
                foreach (var an in new[] { .8f, 1.1f }) { while (Time.realtimeSinceStartup - t0 < an) yield return null; yield return Cek(ad + "_tuy_" + an.ToString("F2").Replace(",", ".")); }
            // 2026-12-13 ödül sırası (Hud.SahneSonT): XP çubuğu Tüy bittikten sonra dolar. sonuc_galibiyet'te dolarken bir an (XP yarıda,
            // Tüy son değerinde); sonuc_tr_galibiyet'te 1 sn'de dokunuşla atlama (Hud.SonucAtla): kare son hâli göstermeli.
            if (ad == "sonuc_galibiyet") { while (Time.realtimeSinceStartup - t0 < 1.65f) yield return null; yield return Cek(ad + "_xp_1.65"); }
            if (ad == "sonuc_tr_galibiyet" && root.HudKatman != null) { while (Time.realtimeSinceStartup - t0 < 1f) yield return null; root.HudKatman.SonucAtla(); yield return Bekle(3); yield return Cek(ad + "_atla"); }
            while (Time.realtimeSinceStartup - t0 < 4.2f) yield return null;   // 3,5 → 4,2: sıralı sahne en uzun ~3,5 sn (3 yeni yıldız + seviye)
            yield return Cek(ad);
            Ayar.ilerleme = eski; Ayar.reduce = r0; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1; Ayar.yazi = y0; Ayar.dil = d0;
            if (hedefKare) { Ayar.gear.eko.tuy = tuyH0; if (hedef0 != null) PlayerPrefs.SetString(Hedef.ANAHTAR, hedef0); else PlayerPrefs.DeleteKey(Hedef.ANAHTAR); }
            root.AnaMenu(); yield return Bekle(5);
        }
        // ---- ekran/file (2026-10-27, yasin "file de standartlarda olmalı bant kısmı daha sert ama file hareketli olacak") ----
        // File yakın planı: dinlenik (ölçüler köşelerden rapora), ağa smaç (şişkinliğin tepesi ve 0,45 sn sonra yayılan dalga),
        // bant teması (bant az ve hızlı titrer, ağ az oynar), Hareketi azalt'ta aynı dalga (genlik ×0,35, zamanlama aynı).
        // Maç duraklatılır ve 1/240 sn adımlarla elle yürütülür: CI'da kare hızı düşük, an kareye bağlı kalmasın. Oyuncular
        // kadrajdan çekilir. Sayılar: görünen ağ/bant tepesi (m), yenilenen köşe, durulma ve uyku süresi (benzetim sn).
        IEnumerator FileKare()
        {
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
            yield return Bekle(30);
            var M = root.match; var nv = FindFirstObjectByType<NetView>(); if (nv == null) { rap.AppendLine("file: NetView YOK"); yield break; }
            root.paused = true; M.wait = 999; M.s = null; M.me.y = Court.L - .4f; M.op.y = .4f;
            for (int i = 0; i < 2400 && (M.net.active || M.net.glow > 0); i++) M.Update(1 / 240f);
            yield return Bekle(3);
            rap.AppendLine("=== file (ekran/file) · " + nv.Olcu());
            int u0 = nv.UykuKare; yield return Bekle(10); rap.AppendLine("file dinlenik: 10 karede uyuyan " + (nv.UykuKare - u0) + " · son yenilenen köşe " + nv.SonGuncel);
            Vector3 hedef = Kit.W(Court.MID - .5f, Court.NET, 1.05f), ofset = new Vector3(1.5f, .35f, -2.3f);
            yield return YakinNokta("file_01_dinlenik", hedef, ofset);
            // ağa smaç: 50 m/s, 1,0 m yükseklikte, file önünde 0,3 m'den
            yield return FileAt(M, nv, "file_02_ag_tepe", "file_03_ag_dalga", Court.MID - .5f, 1.0f, 50, hedef, ofset, false);
            yield return FileAt(M, nv, "file_04_bant", null, Court.MID - .5f, Court.NetLimit(Court.MID - .5f) - .04f, 20, hedef, ofset, false);
            yield return FileAt(M, nv, "file_05_ag_dalga_azalt", null, Court.MID - .5f, 1.0f, 50, hedef, ofset, true);
            M.net.sakin = Ayar.reduce; root.paused = false; M.wait = 0;
        }
        IEnumerator FileAt(Match M, NetView nv, string ad1, string ad2, float x, float z, float hiz, Vector3 hedef, Vector3 ofset, bool azalt)
        {
            M.net.sakin = azalt; M.between = false; M.wait = 999; M.me.y = Court.L - .4f; M.op.y = .4f;
            var s = new Shuttle { x = x, y = Court.NET + .3f, z = z, vy = -hiz, from = "me", type = "smash", kd = Shuttle.KD };
            s.landPred = Shuttle.Simulate(s.x, s.y, s.z, s.vx, s.vy, s.vz, true, s.kd); s.netPred = null; M.s = s;
            float t = 0, tHit = -1, agTepe = 0, bantTepe = 0, durul = -1, uyku = -1; string tur = "?";
            System.Func<float> agMax = () => { float m = 0; for (int i = 0; i <= 40; i++) { float xx = i / 40f * Court.CW, top = Court.NetLimit(xx); for (int j = 0; j < 10; j++) m = Mathf.Max(m, Mathf.Abs(M.net.Gorunen(xx, top - Court.BANT - (Court.AG_DERIN - Court.BANT) * (j + .5f) / 10))); } return m; };
            System.Func<float> bantMax = () => { float m = 0; for (int i = 0; i <= 40; i++) m = Mathf.Max(m, Mathf.Abs(M.net.BantAt(i / 40f * Court.CW))); return m; };
            // tepe anı: ağda temastan 0,07 sn sonra (şişkinlik en derin), bantta 0,03 sn sonra
            float an1 = z < Court.NetLimit(x) - Court.BANT ? .07f : .03f;
            for (int k = 0; k < 240 * 3 && (tHit < 0 || t - tHit < an1); k++) { if (M.s != null && !M.s.dead) M.Update(1 / 240f); else M.net.Advance(1 / 240f); t += 1 / 240f; if (tHit < 0 && M.s != null && (M.s.netHit || M.s.netCord)) { tHit = t; tur = M.s.agda ? "ağ" : M.s.netCord ? "kordon" : "bant"; } }
            float a1 = agMax(), b1 = bantMax(); yield return Bekle(2);
            int gunc = nv.SonGuncel; yield return YakinNokta(ad1, hedef, ofset);
            string sat = "file " + ad1 + ": tür " + tur + " hız " + hiz + " · tepe anı ağ " + (a1 * 100).ToString("0.0") + " cm bant " + (b1 * 1000).ToString("0.0") + " mm · yenilenen köşe " + gunc + "/792";
            float a2 = -1;
            for (int k = 0; k < 240 * 6; k++)
            {
                if (M.s != null && !M.s.dead) M.Update(1 / 240f); else M.net.Advance(1 / 240f); t += 1 / 240f;
                float am = agMax(), bm = bantMax(); agTepe = Mathf.Max(agTepe, am); bantTepe = Mathf.Max(bantTepe, bm);
                if (ad2 != null && a2 < 0 && t - tHit >= .45f) { a2 = am; yield return Bekle(2); sat += " · 0,45 sn ağ " + (am * 100).ToString("0.0") + " cm köşe " + nv.SonGuncel; yield return YakinNokta(ad2, hedef, ofset); }
                if (am > .001f) durul = -1; else if (durul < 0) durul = t - tHit;
                if (M.net.active || M.net.glow > 0) uyku = -1; else if (uyku < 0) { uyku = t - tHit; break; }
            }
            int u0 = nv.UykuKare; yield return Bekle(5);
            rap.AppendLine(sat + " · en çok ağ " + (agTepe * 100).ToString("0.0") + " cm bant " + (bantTepe * 1000).ToString("0.0") + " mm oran " + (bantTepe / Mathf.Max(1e-5f, agTepe)).ToString("0.000")
                + " · ağ durulma (<1 mm) " + durul.ToString("0.00") + " s uyku " + uyku.ToString("0.00") + " s · sonra 5 karede uyuyan " + (nv.UykuKare - u0) + (azalt ? " · Hareketi azalt" : ""));
            M.s = null;
        }
        // ---- ekran/file sonu ----

        // 2026-10-26 gece (yasin build 40: "menüler sahaya iç içe geçmiş"): maçtan menüye dönüşte menünün arkası. Ana kamera
        // menüde sahneyi çizmemeli (cullingMask 0), Oyna'nın fonu oyuncusuz bulanık salon karesi olmalı; saha değişince fon
        // yenilenmeli; duraklatıp Ana menü'ye çıkınca (bekleyen maç) Oyna "Maça devam et" göstermeli. Her karede kameranın
        // durumu rapora yazılır (görüntüde gözden kaçarsa sayı yakalar).
        // Performans turu 2 (2026-10-27, yasin: "Texturelar ve animasyonlar her yerde smooth ve performanslı akıcı olmalı"):
        // Game/KareOlcum ile bölüm bölüm kare süresi p50/p95/p99 ve kare başı GC. Bölümler: menü Oyna (afiş), Soyunma (vitrin),
        // hareketi azaltta Oyna (afiş durağan: kamera kapanmalı), gerçek perde (Oyna → maç kurulumu perde altında), her modelde
        // bot rallisi (anim izi ve temas kaydı kapalı: ölçüyü kirletmesin) ve açılış perdesi. Yazılım GL: sayılar GÖRELİ.
        // Rapor satırları "perf ...", "perf_tani ..."; kare yok (görüntü diğer turlarda).
        IEnumerator PerfTuru()
        {
            var ui = root.ui; var hud = root.HudKatman; if (ui == null || hud == null) yield break;
            var ol = gameObject.GetComponent<KareOlcum>(); if (ol == null) ol = gameObject.AddComponent<KareOlcum>();
            string m0 = Ayar.model; bool r0 = Ayar.reduce; int t0 = Ayar.target; iz = null; temas = null; botAcik = false;
            Ayar.target = 21;   // ölçüm sırasında maç bitmesin (ekran turu 5 sayıyla oynuyor)
            rap.AppendLine("=== perf (GÖRELİ: yazılım GL; bölümler ve turlar arası karşılaştırma) · ekran " + Screen.width + "x" + Screen.height + " · " + Kalite.Tani);
            root.AnaMenu(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30);
            ol.Basla(); yield return Bekle(150); rap.AppendLine(ol.Bitir("menu_oyna"));
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(30);
            ol.Basla(); yield return Bekle(120); rap.AppendLine(ol.Bitir("menu_soyunma"));
            rap.AppendLine("perf_tani soyunma · vitrin kamera " + (root.vitrin.Kam != null && root.vitrin.Kam.enabled ? "çiziyor" : "durgun"));
            Ayar.reduce = true; ui.SekmeAc(Sekme.Oyna); yield return Bekle(30);
            ol.Basla(); yield return Bekle(90); rap.AppendLine(ol.Bitir("menu_oyna_azalt"));
            rap.AppendLine("perf_tani azalt · afiş kamera " + (root.afis.Ciziyor ? "ÇİZİYOR (beklenen: durgun)" : "durgun"));
            Ayar.reduce = r0; yield return Bekle(10);
            ol.Basla(); root.Oyna(); yield return null;
            for (int i = 0; i < 900 && hud.PerdeVar; i++) yield return null;
            rap.AppendLine(ol.Bitir("perde_oyna"));
            var modeller = new List<string> { "oyuncak" }; if (Ayar.ModelVar("rocketbox")) modeller.Add("rocketbox"); if (Resources.Load<GameObject>("karakter/sade") != null) modeller.Add("sade");
            if (Ayar.ModelVar("tuycuk")) modeller.Add("tuycuk");   // 2026-10-29: Tüycük'ün ralli kare süresi de ölçülsün (sona eklenir, diğer satırlar aynı)
            foreach (var mdl in modeller)
            {
                Ayar.model = mdl; root.ModelDegisti(); root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60);
                foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) { pv.TaniDegisim = pv.TaniAra = pv.TaniPop = 0; pv.TaniDusen = 0; }
                ol.Basla(); yield return Bekle(240); rap.AppendLine(ol.Bitir("ralli_" + mdl));
                foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None))
                    if (!pv.hakem && pv.transform.parent == root.transform)
                        rap.AppendLine("perf_gecis " + mdl + " " + (pv.isMe ? "ben" : "rakip") + " · klip değişimi " + pv.TaniDegisim + " · geçiş sürerken " + pv.TaniAra + " · tek karede düşen ağırlık toplam " + pv.TaniDusen.ToString("0.00") + " · %25 üstü pop " + pv.TaniPop + " (eski kuralda geçiş sürerken her değişim düşerdi; GecisOlc)");
                botAcik = false;
            }
            // Sayı anı ve maç sonu (2026-11-12, yasin: "sayı olduktan sonraki animasyonda kasmalar, maç sonu sevinçte bazen donma"):
            // bot kısa bir maçı sonuna kadar oynar. "sayi_arasi" yalnız sayı arası kareleri (sevinç, sayı yazısı, kayıt), "mac_sonu"
            // maç sayısından kartın oturmasına kadar (zafer sevinci, EndMatch, kart). Takılma = p99/p50 ve en uzun kare; atlas satırı
            // dinamik yazı tipi atlasının bu bölümlerde kaç kez yeniden kurulduğunu yazar (beklenen 0).
            {
                Ayar.model = "oyuncak"; root.ModelDegisti(); Ayar.target = 3; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(30);
                // 2026-11-12 (r160/r162 90 dk sınırına takıldı): bot maçı yazılım GL'de dakikalar sürüyor. Skor 2–0'dan başlar, sınır 2400 kare.
                if (root.match != null && !root.match.matchDone) { root.match.sc[0] = 2; root.match.sc[1] = 0; }
                var olS = gameObject.AddComponent<KareOlcum>(); var olB = gameObject.AddComponent<KareOlcum>();
                olS.filtre = () => root.match != null && root.ekran == Ekran.Oyun && root.match.between && !root.match.matchDone;
                olB.filtre = () => root.match != null && (root.match.matchDone || root.ekran == Ekran.Bitti);
                int atlas0 = Hud.AtlasN; Olcum = true; olS.Basla(); olB.Basla();
                int bk = 0; for (int i = 0; i < 2400 && root.ekran != Ekran.Bitti; i++) yield return null;
                int atlasMac = Hud.AtlasN - atlas0; for (; bk < 200; bk++) yield return null;
                Olcum = false; rap.AppendLine(olS.Bitir("sayi_arasi")); rap.AppendLine(olB.Bitir("mac_sonu"));
                rap.AppendLine("perf_tani sayi · maç bitti " + (root.ekran == Ekran.Bitti ? "evet" : "HAYIR (süre doldu)") + " · font atlası yeniden kurulumu maçta " + atlasMac + " · maç sonunda " + (Hud.AtlasN - atlas0 - atlasMac));
                botAcik = false; Destroy(olS); Destroy(olB);
            }
            Ayar.model = m0; Ayar.target = t0; root.ModelDegisti(); root.AnaMenu(); yield return Bekle(20);
            ol.Basla(); hud.Acilis(); yield return null;
            for (int i = 0; i < 900 && hud.PerdeVar; i++) yield return null;
            rap.AppendLine(ol.Bitir("acilis"));
            // Yüklü dokular (DokuAyar içe aktarmasının oyuncuya ulaştığının kanıtı): boy, biçim, mip, okunabilirlik, bellek. Linux'ta
            // biçim DXT/BC (ASTC yalnız iOS); boy ve mip platformdan bağımsız. 128 px altı kod dokuları sayılmaz.
            long topB = 0; int dn = 0;
            foreach (var t in Resources.FindObjectsOfTypeAll<Texture2D>())
            {
                if (t == null || t.width < 128 && t.height < 128 || (t.hideFlags & HideFlags.HideAndDontSave) == HideFlags.HideAndDontSave && string.IsNullOrEmpty(t.name)) continue;
                long b = UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t); topB += b; dn++;
                rap.AppendLine("perf_doku " + (string.IsNullOrEmpty(t.name) ? "(adsız)" : t.name) + " " + t.width + "x" + t.height + " " + t.format + " mip " + t.mipmapCount + " okunur " + t.isReadable + " süzme " + t.filterMode + " aniso " + t.anisoLevel + " · " + (b / 1024) + " KB");
            }
            rap.AppendLine("perf_doku toplam " + dn + " doku · " + (topB / 1024) + " KB (GetRuntimeMemorySizeLong; geliştirme dışı oyuncuda 0 olabilir)");
            // 2026-12-03 inceleme (fikir 12:06 #5): sayfa kurulumunun en kötü süresi ve bellek artışı (UiKok.KurEnKotu) yalnız Ayarlar >
            // Tanı'daydı; sekmelere bölüm eklendikçe ağırlaşan kurulum turdan tura karşılaştırılsın diye rapora en yavaş beş. CI ms'i
            // cihazla aynı değil ama aynı makinede kıyaslanır; KB doğrudan anlamlı. Tur sonunda bir kez, ayırma önemsiz.
            var kur = new List<KeyValuePair<string, float>>(UiKok.KurEnKotu); kur.Sort((x, y) => y.Value.CompareTo(x.Value));
            if (kur.Count == 0) rap.AppendLine("perf_tani kurulum · ölçüm yok");
            for (int i = 0; i < kur.Count && i < 5; i++) { int kb; UiKok.KurKb.TryGetValue(kur[i].Key, out kb); rap.AppendLine("perf_tani kurulum · " + kur[i].Key + " " + kur[i].Value.ToString("0.0") + " ms " + kb + " KB"); }
            // 2026-11-12 (model thread): yüklü animasyon klibi ve ağ belleği. KarakterImport anahtar azaltmasının oyuncuya ulaştığının
            // ve ne kazandırdığının ölçüsü (önce/sonra aynı satır karşılaştırılır). Geliştirme dışı oyuncuda 0 olabilir.
            long animB = 0; int an = 0; foreach (var k in Resources.FindObjectsOfTypeAll<AnimationClip>()) { if (k == null) continue; animB += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(k); an++; }
            long agB = 0; int agN = 0; foreach (var k in Resources.FindObjectsOfTypeAll<Mesh>()) { if (k == null) continue; agB += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(k); agN++; }
            rap.AppendLine("perf_anim toplam " + an + " klip · " + (animB / 1024) + " KB");
            rap.AppendLine("perf_ag toplam " + agN + " ağ · " + (agB / 1024) + " KB");
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        IEnumerator MenuSahne()
        {
            var ui = root.ui; if (ui == null) yield break;
            ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30); yield return Cek("menu_macsonu_oyna"); rap.AppendLine("menu_macsonu_oyna · " + ui.SahneDurumu);
            ui.SekmeAc(Sekme.Kariyer); yield return Bekle(20); yield return Cek("menu_macsonu_kariyer"); rap.AppendLine("menu_macsonu_kariyer · " + ui.SahneDurumu);
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(30); yield return Cek("menu_macsonu_soyunma"); rap.AppendLine("menu_macsonu_soyunma · " + ui.SahneDurumu);
            string s0 = Ayar.saha; Ayar.saha = "park"; root.SahaDegisti(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30); yield return Cek("menu_park_oyna"); rap.AppendLine("menu_park_oyna · " + ui.SahneDurumu);
            Ayar.saha = s0; root.SahaDegisti(); yield return Bekle(5);
            root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60); botAcik = false; root.Duraklat(); yield return Bekle(10); yield return Cek("duraklat");
            root.AnaMenu(); yield return Bekle(30); yield return Cek("menu_bekleyen_oyna"); rap.AppendLine("menu_bekleyen_oyna · " + ui.SahneDurumu + " · bekleyen " + root.bekleyen);
            root.MacaDon(); yield return Bekle(30); yield return Cek("bekleyen_devam"); rap.AppendLine("bekleyen_devam · " + ui.SahneDurumu);
            // 2026-10-30 geri sayım: maç başı / duraklatmadan dönüş rakamı ("3" büyürken, "1" oturmuş)
            root.geriT = GameRoot.GERI * .9f; yield return null; yield return Cek("geri_sayim_3"); root.geriT = GameRoot.GERI * .2f; yield return null; yield return Cek("geri_sayim_1"); root.geriT = 0;
            root.AnaMenu(); yield return Bekle(10);
            // 2026-10-31 Usta (Ar-Ge U1/U4): ilk Usta maçı kartı ve oyuncunun ayağındaki iki erişim halkası
            bool e0 = Ayar.easy; Ayar.easy = false; root.HudKatman.UstaKartSifirla(); root.StartMatch(false, false, false); botAcik = true;
            yield return Bekle(20); yield return Cek("usta_kart");
            // halkalar yalnız rakibin vuruşundan sonra (top bize gelirken): o ana kadar bekle (en çok ~10 sn)
            for (int bk = 0; bk < 600 && !(root.match.s != null && root.match.s.from == "op" && !root.match.s.dead && root.match.s.y > Court.NET - 1 && root.match.s.t > .25f); bk++) yield return null;
            yield return Cek("usta_halka");
            // 2026-11-01 P3: duruş ayak izi dolu (oyuncu yerinde) karesi; bot yerine varmazsa yine çeker (rapor satırı söyler)
            // r104: tur botu kendi noktasına koştuğu için hiç "yerinde" olmuyordu; burada bot durur, oyuncu gibi duruş noktasına dokunulur.
            {
                botAcik = false; bool y = false; float dx, dy;
                for (int bk = 0; bk < 300 && !root.match.DurusNoktasi(out dx, out dy); bk++) yield return null;
                if (root.match.DurusNoktasi(out dx, out dy)) root.match.AkilliAdim(dx + .5f, dy + .3f, 1.4f);
                for (int bk = 0; bk < 120 && !(y = root.match.Yerinde()); bk++) yield return null;
                yield return Cek("usta_durus"); rap.AppendLine("usta_durus · yerinde " + y); botAcik = true;
            }
            // 2026-11-01 Sevinç maçta: benim sayımdan sonraki bekleme (en çok ~25 sn bot oyunu)
            // r104: bot benim sayımı beklerken maç bitiyordu; herhangi bir sayıdan sonra (rakibin sevinci de aynı kod) çekilir.
            { int sk0 = root.match.sc[0] + root.match.sc[1]; for (int bk = 0; bk < 1500 && root.match.sc[0] + root.match.sc[1] == sk0 && !root.match.matchDone; bk++) yield return null; yield return Bekle(14); yield return Cek("sevinc_sayi"); rap.AppendLine("sevinc_sayi · " + root.match.sc[0] + "-" + root.match.sc[1]); }
            botAcik = false;
            Ayar.easy = e0; root.HudKatman.UstaKartSifirla(); root.AnaMenu(); yield return Bekle(10);
            // 2026-10-31 K1: ilk maçtan sonra "Oyuncunu seç" (turda kendiliğinden açılmaz; burada elle), bir kart seçili, sonra Atla
            ui.OyuncuSecAc(); yield return Bekle(40); yield return Cek("oyuncu_sec");
            ui.OyuncuSecHazir(1); yield return Bekle(40); yield return Cek("oyuncu_sec_kart");
            ui.OyuncuSecAtla(); yield return Bekle(20); PlayerPrefs.DeleteKey("tuytop_oyuncu_sec");
        }
        // Yüksek top kadrajı (2026-10-27, yasin build 41 "Top yükseldiğinde kadrajdan çıkıyor"; Core/Kadraj). Gerçek bir clear
        // (BotMac FizikOlcumleri'nin clear'ı: dip çizginin 1 m önünden, 2,55 m'den; tepe ~7 m) ve aynalanmış hâli (rakibin dip
        // çizgiden clear'ı) tepe anında çekilir: kadraj_tepe_ben_<açı><ek>.png, kadraj_tepe_rakip_<açı><ek>.png. Rapor satırı
        // topun ekran konumunu iki yoldan yazar (Unity kamerası ve Core/Kadraj modeli: aynı olmalı, BotMac sayıları buna dayanır),
        // üst sınırı (skor kutusunun altı), takip eğimini, görüş çarpanını, işaretin alfasını ve yakın dip çizginin yerini.
        IEnumerator KadrajTepe(string ek, bool azalt)
        {
            bool r0 = Ayar.reduce; Ayar.reduce = azalt; string a = azalt ? "_azalt" : "";
            foreach (var kim in new[] { "ben", "rakip" })
            {
                root.StartMatch(false, false, false); botAcik = false; yield return Bekle(20);
                var M = root.match; bool ben = kim == "ben"; float L = Court.L;
                M.s = new Shuttle { x = Court.MID, y = L - 1f, z = 2.55f, vy = 3, vz = -2, from = "op" }; M.me.x = Court.MID - .4f; M.me.y = L - 1f;
                var P = M.ShotPlan(new SwipeInput { dy = -150, speed = 1.2f, R = 40 }, new Reach(), true); M.s = null;
                float hx = P.hx, hy = ben ? P.hy : L - P.hy, ty = ben ? Court.NET - P.d : Court.NET + P.d, tx = ben ? P.tx : 2 * Court.MID - P.tx, vx, vy, vz;
                if (!ben) { hx = 2 * Court.MID - hx; M.op.x = hx + .4f; M.op.y = hy; }
                Shuttle.Aim(hx, hy, P.hz, tx, ty, P.byAngle, P.val, out vx, out vy, out vz);
                var sf = typeof(Match).GetMethod("StartFlight", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                sf.Invoke(M, new object[] { ben ? "me" : "op", vx, vy, vz, hx, hy, P.hz, false, "clear", false, "good", false });
                float t0 = Time.realtimeSinceStartup;
                while (M.s != null && M.s.vz > 0 && Time.realtimeSinceStartup - t0 < 8) yield return null;
                string ad = "kadraj_tepe_" + kim + "_" + ek + a; yield return Cek(ad);
                var s = M.s; if (s == null) { rap.AppendLine(ad + " · top yok"); continue; }
                var w = root.cam.WorldToScreenPoint(Kit.W(s.x, s.y, s.z)); float H = Screen.height, sx, sy, dx, dy;
                BirdieSmash.Core.Kadraj.Izdus(root.kam, root.kadrajEgim, s.x, s.y, s.z, out sx, out sy); BirdieSmash.Core.Kadraj.Izdus(root.kam, root.kadrajEgim, Court.MID, L, 0, out dx, out dy);
                var isr = FindFirstObjectByType<KadrajIsaret>();
                bool gor = sy >= root.kam.ustPx && sy <= H && sx >= 0 && sx <= Screen.width;
                rap.AppendLine("kadraj_tepe " + ad + " · " + Screen.width + "x" + Screen.height + " · top z " + s.z.ToString("F2") + " (" + s.x.ToString("F1") + ", " + s.y.ToString("F1") + ") ekran Unity " + w.x.ToString("F0") + "," + (H - w.y).ToString("F0")
                    + " model " + sx.ToString("F0") + "," + sy.ToString("F0") + " · üst sınır " + root.kam.ustPx.ToString("F0") + " alt " + root.kam.altPx.ToString("F0") + " · " + (gor ? "GÖRÜNÜR" : "DIŞARIDA")
                    + " · eğim " + root.kadrajEgim.ToString("F1") + "° (tavan " + root.kam.egimAzami.ToString("F1") + ") görüş ×" + root.kadrajGenis.ToString("F2") + " · işaret " + (isr != null ? isr.SonAlfa.ToString("F2") : "-")
                    + " · yakinDip " + dy.ToString("F0") + " · azalt " + Ayar.reduce);
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
                // Tur 2 (GameRoot.KadrajSifirla): top tepedeyken duraklat › Ana menü; menünün ilk karesinde kamera düz olmalı (salon fonu
                // eğik/uzak çekilmesin). Satır: eğim 0.0, görüş ×1.00, kamera eğimi = çözüm eğimi. Kare: menu_kadraj_donus (fon düz).
                if (ben && !azalt && ek == "yayin")
                {
                    float egOnce = root.kadrajEgim; root.Duraklat(); root.AnaMenu(); root.ui.SekmeAc(Sekme.Kariyer); root.ui.SekmeAc(Sekme.Oyna); yield return Bekle(30); yield return Cek("menu_kadraj_donus");
                    rap.AppendLine("kadraj_menuye_donus · önce eğim " + egOnce.ToString("F1") + "° · şimdi eğim " + root.kadrajEgim.ToString("F1") + "° görüş ×" + root.kadrajGenis.ToString("F2") + " kamera x " + root.cam.transform.eulerAngles.x.ToString("F1") + "° (çözüm " + root.kam.p.ToString("F1") + "°)");
                }
            }
            Ayar.reduce = r0;
        }
        // Hareketi azalt (takip yok, işaret var) 390×845 Yayın'da ve Pro Max (430×932) Yayın'da.
        IEnumerator KadrajTepeEk(int w0, int h0)
        {
            yield return Boyut(w0, h0); Ayar.kamera = "yayin"; root.KameraDegisti(); yield return KadrajTepe("yayin", true);
            yield return Boyut(430, 932); root.KameraDegisti(); yield return KadrajTepe("yayin_pm", false);
        }
        // ---- 2026-10-27 duyarlı yerleşim (yasin build 41: "menüler ve sayfalar responsive, her telefonda açıkça gözükmeli") ----
        // Dört cihaz boyu, pencere pt cinsinden (1 piksel = 1 pt) ve güvenli alan taklidi (Guvenli.test; xvfb'de Screen.safeArea
        // tam ekran): SE 375×667 (çentik yok, durum çubuğu gizli: 0/0), iPhone 13 390×844 (47/34), Pro Max 430×932 (59/34), iPad
        // 768×1024 (24/20). Her boyda ana sayfalar, alt sayfalar ve sonuç ekranı; SE'de ayrıca ×2 yazı ve "Büyük" sonuç. Her
        // menü karesinde UiKok.TasmaDenetimi rapor.txt'ye "taşma <kare> · … · N sorun" satırı ve sorun listesini yazar; sonuç
        // karesinde Hud.SonucTani. Sonda toplam: "duyarlı özet". Kare adı menu_<boy>_<sayfa> (eski menu_* kareleri 390×845,
        // güvenli alansız: karşılaştırma için aynen kalır).
        static readonly string[] D_AD = { "se", "13", "pm", "ipad" };
        static readonly int[] D_W = { 375, 390, 430, 768 }, D_H = { 667, 844, 932, 1024 }, D_UST = { 0, 47, 59, 24 }, D_ALT = { 0, 34, 34, 20 };
        int dKare, dSorun;
        IEnumerator DuyarliTuru()
        {
            var ui = root.ui; if (ui == null) yield break;
            // Önceki bölüm (FileKare) maçta biter: menüye dönmeden ilk boy (SE) maç karesini ölçüyordu (r44: 0 öğe).
            root.AnaMenu(); yield return Bekle(10);
            int w0 = Screen.width, h0 = Screen.height; dKare = 0; dSorun = 0;
            for (int i = 0; i < D_AD.Length; i++)
            {
                Guvenli.test = true; Guvenli.ust = D_UST[i]; Guvenli.alt = D_ALT[i]; Guvenli.sol = 0; Guvenli.sag = 0;
                yield return Boyut(D_W[i], D_H[i]); if (Screen.width != D_W[i] || Screen.height != D_H[i]) rap.AppendLine("duyarlı " + D_AD[i] + ": pencere istenen boyda değil, kareler yine çekilir");
                yield return DuyarliSayfalar(ui, "menu_" + D_AD[i] + "_");
                if (D_AD[i] == "se") { Ayar.yaziTest = 2; yield return Bekle(10); yield return DuyarliSayfalar(ui, "menu_se_x2_", true); Ayar.yaziTest = 0; yield return Bekle(10); }
                yield return SonucKare("sonuc_" + D_AD[i], true, false, 0, "en"); rap.AppendLine("sonuc_" + D_AD[i] + " · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));
                if (D_AD[i] == "se") { yield return SonucKare("sonuc_se_buyuk", true, false, 2, "en"); rap.AppendLine("sonuc_se_buyuk · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok")); }
                root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60); yield return Cek("oyun_" + D_AD[i]); botAcik = false;
                // 2026-10-30 (yasin: sayıdan sonra çıkan yazı alttan üstten kesik): sayı yazısı tepe boyunda (≈0,2 sn), normal ve
                // en büyük yazıda; Hud.Kirpilan = bu karelerde kutusuna sığmayıp büyütülen etiket sayısı.
                for (int yz = 0; yz < (D_AD[i] == "se" ? 2 : 1); yz++)
                {
                    string yz0 = Ayar.yazi; if (yz == 1) { Ayar.yazi = "buyuk"; yield return Bekle(5); }   // maç HUD'u en çok ×1,3 (Ayar.YaziK)
                    var hk = root.HudKatman; int k0 = Hud.Kirpilan;
                    if (hk != null) { hk.Say(L.Cumle("Smaçla sayı aldın, çok sertti!"), Vector3.zero, Kit.Hex("#d8ff5a"), 1.6f, true); hk.Say(L.Cumle("Rakip bu sefer aldı"), Vector3.zero, Kit.Hex(Hud.RAKIP_HUD), 1.4f, true); }
                    float t2 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t2 < .22f) yield return null;
                    string ad = "oyun_" + D_AD[i] + (yz == 1 ? "_buyuk" : "") + "_sayi_yazi"; yield return Cek(ad); rap.AppendLine(ad + " · kırpılacak etiket " + (Hud.Kirpilan - k0));
                    // 2026-10-30 Ar-Ge #1: Tüycükler dilinde duraklat ekranı her boyda (SE'de büyük yazıyla da)
                    root.Duraklat(); yield return Bekle(5); yield return Cek("duraklat_" + D_AD[i] + (yz == 1 ? "_buyuk" : "")); root.Devam(); yield return Bekle(2);
                    Ayar.yazi = yz0;
                }
                root.AnaMenu(); yield return Bekle(10);
            }
            Guvenli.test = false; yield return Boyut(w0, h0); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
            rap.AppendLine("duyarlı özet · " + dKare + " menü karesi · " + dSorun + " sorun"); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        IEnumerator DuyarliSayfalar(UiKok ui, string ek, bool kisaca = false)
        {
            ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return DCek(ui, ek + "oyna");
            ui.SekmeAc(Sekme.Kariyer); yield return DCek(ui, ek + "kariyer");
            ui.MacKartAc(KariyerVeri.Global(0, 0)); yield return DCek(ui, ek + "mac_karti"); ui.Geri();
            ui.SekmeAc(Sekme.Soyunma); yield return DCek(ui, ek + "soyunma", 30);
            ui.SekmeAc(Sekme.Atolye); yield return DCek(ui, ek + "atolye", 20);
            if (!kisaca) { ui.SoyunmaSegment(UiKok.SEG_KARAKTER); yield return DCek(ui, ek + "karakter", 30); ui.SoyunmaSegment(0); yield return Bekle(5); }
            ui.SekmeAc(Sekme.Profil); yield return DCek(ui, ek + "profil");
            ui.SekmeAc(Sekme.Oyna); ui.HizliMacAc(); yield return DCek(ui, ek + "hizli"); ui.Geri();
            ui.SekmeAc(Sekme.Oyna); ui.SeviyeYoluAc(); yield return DCek(ui, ek + "seviye_yolu"); ui.Geri();
            ui.GelisimAc(); yield return DCek(ui, ek + "gelisim"); ui.Geri();
            ui.AyarlarAc(); yield return DCek(ui, ek + "ayarlar"); ui.Geri(); yield return Bekle(5);
            if (kisaca) yield break;
            ui.AntrenmanAc(); yield return DCek(ui, ek + "antrenman");
            ui.DrilKartAc("kose"); yield return DCek(ui, ek + "gorev_karti"); ui.Geri(); ui.Geri(); yield return Bekle(5);
            ui.GunlukAc(); yield return DCek(ui, ek + "gunun_maci"); ui.Geri(); yield return Bekle(5);
        }
        IEnumerator DCek(UiKok ui, string ad, int bekle = 20)
        {
            yield return Bekle(bekle); yield return Cek(ad); int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n)); dKare++; dSorun += n;
        }

        // 2026-10-27 yön C "Gün Batımı Salonu" perde v2 ve açılış anı: perdenin anları dondurularak çekilir (Hud.PerdeKare;
        // CI'da kare hızı düşük, gerçek zamanlı yakalama rastgele bir ana düşerdi). Ad eki = perde saati (ms). Her karenin sayıları
        // (top yeri/boyu/yönü, menü örtüsü, kayma, kaynak) rapora. Önce sekme göstergesinin konumu (kayma animasyonu karede
        // görünmez, sayıyla).
        IEnumerator PerdeTuru()
        {
            var hud = root.HudKatman; var ui = root.ui; if (hud == null || ui == null) yield break;
            ui.SekmeAc(Sekme.Kariyer); yield return Bekle(20); rap.AppendLine("sekme göstergesi (Kariyer) · " + ui.GostergeTani);
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); rap.AppendLine("sekme göstergesi (Oyna) · " + ui.GostergeTani);
            bool r0 = Ayar.reduce; Ayar.reduce = false;
            foreach (var k in new[] { .03f, .10f, .16f, .24f, .32f, .40f }) { ui.PerdeKaynakCta(); hud.PerdeKare(false, 1, k); yield return PerdeCek("gecis_kapanis_" + Ms(k)); }
            hud.PerdeKare(false, 2, .3f); yield return PerdeCek("gecis_kapali");
            hud.PerdeKare(false, 2, 1f, true); yield return PerdeCek("gecis_bekle");
            foreach (var k in new[] { .08f, .18f, .28f }) { hud.PerdeKare(false, 3, k); yield return PerdeCek("gecis_acilis_" + Ms(k)); }
            Ayar.reduce = true;
            hud.PerdeKare(false, 1, .1f); yield return PerdeCek("gecis_azalt_kapanis_0100");
            hud.PerdeKare(false, 2, .3f); yield return PerdeCek("gecis_azalt_kapali");
            hud.PerdeKare(false, 3, .12f); yield return PerdeCek("gecis_azalt_acilis_0120");
            Ayar.reduce = false;
            foreach (var k in new[] { 0f, .12f, .25f, .40f, .60f, .85f, 1.10f, 1.30f }) { hud.PerdeKare(true, 2, k); yield return PerdeCek("acilis_" + Ms(k)); }
            hud.PerdeKare(true, 2, 0, true); yield return PerdeCek("acilis_bekle");
            // 2026-10-30 (yasin: "gif takılmamalı, maçtaki topun aynısını 3B dönerken görmeliyim"): bekleme pozunda tam bir eksen
            // turu, 66 kare (40 ms → 2,64 sn/tur ≈ 2,4 rad/sn, oyundaki hız). Faz sabitlenir; GIF döngüsü dikişsiz.
            for (int i = 0; i < 66; i++) { Yukleyici.TestFaz = i * Mathf.PI * 2 / 66; hud.PerdeKare(true, 2, 0, true); yield return Bekle(2); yield return Cek("acilis_tur_" + i.ToString("00")); }
            Yukleyici.TestFaz = -1;
            foreach (var k in new[] { .08f, .18f }) { hud.PerdeKare(true, 3, k); yield return PerdeCek("acilis_patlama_" + Ms(k)); }
            Ayar.reduce = true; hud.PerdeKare(true, 2, .3f); yield return PerdeCek("acilis_azalt");
            Ayar.reduce = r0; hud.PerdeBirak(); yield return Bekle(10);
        }
        IEnumerator PerdeCek(string ad) { yield return Bekle(4); yield return Cek(ad); rap.AppendLine(ad + " · " + root.HudKatman.PerdeTani); }
        static string Ms(float t) { return Mathf.RoundToInt(t * 1000).ToString("0000"); }
        // 2026-10-27 model/varyant turu (yasin build 41: "3B model kaybolmuş, seçmeme rağmen görmedim"). r42'de tip ve saç
        // denemesi vitrinde uygulanıyordu ama göze farkı küçüktü (Güçlü omuz +%11, Afro saç sınırı kısa kesimden yalnız birkaç
        // cm geniş, tepesi Yüz kadrajından taşıyordu) ve Gerçekçi/Sade'de hiç parça yok. Burada her beden tipi, saç biçimi ve
        // ayakkabı modeli vitrinde (oyuncunun dokunuşuyla aynı yol: deneme) ve her tip maçta (seçim olarak, bir saç ve ayakkabıyla)
        // çekilir; her kare için rapora "varyant" satırı: PlayerView.VaryantOzet (yüklenen FBX, açık saç/ayakkabı parçası, aktif
        // renderer, baş yüksekliği, omuz, saç/ayakkabı sınırı), serinin ilkine göre fark ve beklenen parça açılmadıysa
        // "PARÇA YOK" / renderer yoksa "GÖRÜNMEZ". Sonra Gerçekçi seçiliyken Karakter sayfası (uyarı kartı) ve Ayarlar, Sade
        // maçı, modeller arası gidiş-dönüşten sonra maçta figür. Oyuncunun seçimi sonunda geri konur, kayda yazılmaz.
        static readonly string[,] VARYANT_MAC = { { "atlet", "afro", "karbon" }, { "kadin", "topuz", "hafif" }, { "uzun", "mohikan", "bilekli" }, { "guclu", "rasta", "yastikli" } };
        string AksTani()
        {
            var f = root.vitrin.Fig; var k = f != null ? f.AksesuarKok : null; if (k == null) return "aksesuar yok";
            return "parça " + k.GetComponentsInChildren<Renderer>().Length + " · baş r " + k.lossyScale.x.ToString("0.000") + " · merkez y " + k.position.y.ToString("0.00");
        }
        // Sırt kökü: dünya ölçeği x = omuz genişliği, y = boy oranı; omuz yüksekliği (kök y − figür tabanı) ve alt ucun yerden yüksekliği.
        string SirtTani()
        {
            var f = root.vitrin.Fig; var k = f != null ? f.SirtKok : null; if (k == null) return "sırt yok";
            var b = new Bounds(k.position, Vector3.zero); foreach (var r in k.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds); foreach (var r in f.GetComponentsInChildren<SkinnedMeshRenderer>()) if (r.name == "sirt_ag") b.Encapsulate(r.bounds);
            return "omuz " + k.lossyScale.x.ToString("0.000") + " · boy " + k.lossyScale.y.ToString("0.000") + " · kök y " + (k.position.y - f.transform.position.y).ToString("0.00") + " · alt uç y " + (b.min.y - f.transform.position.y).ToString("0.00");
        }
        IEnumerator Varyantlar()
        {
            var ui = root.ui; if (ui == null || Ayar.gear == null) yield break;
            string m0 = Ayar.model, t0 = Ayar.KOZ[Kozmetik.TIP], s0 = Ayar.KOZ[Kozmetik.SAC], a0 = Ayar.gear.ayakkabi;
            rap.AppendLine("=== varyantlar (vitrin: deneme yolu, maç: seçim) · ekran " + Screen.width + "x" + Screen.height);
            Ayar.model = "oyuncak"; Ayar.KOZ[Kozmetik.TIP] = "atlet"; Ayar.KOZ[Kozmetik.SAC] = "kisa"; Ayar.gear.ayakkabi = "klasik"; root.GorunumDegisti(); root.ModelDegisti();
            root.AnaMenu(); yield return Bekle(10); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20);
            VaryantTaban t = null;
            ui.KarakterAc(UiKok.KAR_TIP); yield return Bekle(20);
            foreach (var o in Kozmetik.Liste(Kozmetik.TIP))
            {
                ui.KarakterDene(Kozmetik.TIP, o.id); yield return Bekle(25); if (o.aks != null) { root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(6); } yield return Cek("model_vitrin_tip_" + o.id);
                VaryantSatir("vitrin tip=" + o.id, root.vitrin.Fig, PlayerView.ModelYolu("oyuncak", o.id), null, null, ref t);
                if (o.aks != null) { root.vitrin.a = 200; root.vitrin.v = 0; yield return Bekle(6); yield return Cek("model_vitrin_tip_" + o.id + "_arka"); }   // 2026-11-15 hayvan: kuyruk ve kulak arkadan
            }
            // 2026-11-15 hayvan tipi + şapka (kulak gizlenir, şapka geniş başa oturur) + yüz eşyası (öne taşınır); sonra eski son deneme (guclu) geri
            if (Kozmetik.Bul(Kozmetik.TIP, "kedi") != null)
            {
                ui.KarakterDene(Kozmetik.TIP, "kedi"); ui.KarakterDene(Kozmetik.SAPKA, "kep"); ui.KarakterDene(Kozmetik.YUZ, "gunes"); yield return Bekle(25); root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(6); yield return Cek("model_vitrin_hayvan_kedi_kep_gunes");
                ui.KarakterDene(Kozmetik.TIP, "panda"); ui.KarakterDene(Kozmetik.SAPKA, "noel_sapka"); ui.KarakterDene(Kozmetik.BIYIK, "krema_biyik"); yield return Bekle(25); root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(6); yield return Cek("model_vitrin_hayvan_panda_noel_biyik");
                ui.KarakterDene(Kozmetik.TIP, "tavsan"); ui.KarakterDene(Kozmetik.BIYIK, null); ui.KarakterDene(Kozmetik.SAPKA, "sombrero"); ui.KarakterDene(Kozmetik.YUZ, "yuvarlak"); ui.KarakterDene(Kozmetik.BEL, "tutu"); yield return Bekle(25); root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(6); yield return Cek("model_vitrin_hayvan_tavsan_sombrero_gozluk_tutu");
                if (Kozmetik.Bul(Kozmetik.TIP, "robot") != null) { ui.KarakterDene(Kozmetik.BEL, null); ui.KarakterDene(Kozmetik.TIP, "robot"); ui.KarakterDene(Kozmetik.SAPKA, "kep"); ui.KarakterDene(Kozmetik.BIYIK, "krema_biyik"); yield return Bekle(25); root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(6); yield return Cek("model_vitrin_robot_kep_biyik"); }
                if (Kozmetik.Bul(Kozmetik.TIP, "bocek") != null) { ui.KarakterDene(Kozmetik.SAPKA, null); ui.KarakterDene(Kozmetik.YUZ, null); ui.KarakterDene(Kozmetik.TIP, "bocek"); yield return Bekle(25); root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(6); yield return Cek("model_vitrin_bocek"); root.vitrin.a = 200; yield return Bekle(6); yield return Cek("model_vitrin_bocek_arka"); }
                // 2026-11-15 inceleme #1: hayvan/robot tipindeyken Saç sayfası (başta neden + Beden'e dönüş, soluk kartlar) ve yazı denetimi
                ui.KarakterDene(Kozmetik.SAPKA, null); ui.KategoriGec(UiKok.KAR_SAC); yield return Bekle(20); yield return Cek("model_sac_sayfa_hayvan"); { int hn; rap.AppendLine(ui.TasmaDenetimi("model_sac_sayfa_hayvan", out hn)); }
                ui.KategoriGec(UiKok.KAR_TIP); yield return Bekle(6);
                ui.KarakterDene(Kozmetik.SAPKA, null); ui.KarakterDene(Kozmetik.YUZ, null); ui.KarakterDene(Kozmetik.BIYIK, null); ui.KarakterDene(Kozmetik.BEL, null); ui.KarakterDene(Kozmetik.TIP, "guclu"); yield return Bekle(10);
            }
            t = null; ui.KarakterAc(UiKok.KAR_SAC); yield return Bekle(30);
            foreach (var o in Kozmetik.Liste(Kozmetik.SAC))
            {
                ui.KarakterDene(Kozmetik.SAC, o.id); yield return Bekle(20); yield return Cek("model_vitrin_sac_" + o.id);
                VaryantSatir("vitrin sac=" + o.id, root.vitrin.Fig, null, SacBekle(o), null, ref t);
            }
            t = null; ui.KarakterAc(UiKok.KAR_AYK); yield return Bekle(30);
            foreach (var a in Gear.GEAR["ayakkabi"].Values)
            {
                ui.KarakterDene("ayakkabi", a.id); yield return Bekle(25); yield return Cek("model_vitrin_ayk_" + a.id);
                VaryantSatir("vitrin ayk=" + a.id, root.vitrin.Fig, null, null, a.varlik ?? a.id, ref t);
            }
            // 2026-10-30 şapka ve yüz aksesuarları (Game/Aksesuar): yakın plan yüz; rapor satırı kökün dünya ölçeği (= baş yarıçapı)
            // Dönme kapalı ve açı 30° (önden üç çeyrek): dönen/donan vitrin yüz karelerini arkadan yakalıyordu (r67, r69), gözlük görünmüyordu.
            bool aksRd = Ayar.reduce, aksRs = Ayar.reduceSecim; Ayar.reduce = Ayar.reduceSecim = true;
            ui.KarakterAc(UiKok.KAR_SAPKA); yield return Bekle(30);
            foreach (var o in Kozmetik.Liste(Kozmetik.SAPKA)) { if (o.id == "yok") continue; ui.KarakterDene(Kozmetik.SAPKA, o.id); yield return Bekle(20); root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_vitrin_sapka_" + o.id); rap.AppendLine("vitrin sapka=" + o.id + " · " + AksTani()); }
            ui.KarakterAc(UiKok.KAR_TEN); yield return Bekle(30);
            foreach (var o in Kozmetik.Liste(Kozmetik.YUZ)) { if (o.id == "yok") continue; ui.KarakterDene(Kozmetik.YUZ, o.id); yield return Bekle(20); root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_vitrin_yuz_" + o.id); rap.AppendLine("vitrin yuz=" + o.id + " · " + AksTani()); }
            ui.KarakterDene(Kozmetik.YUZ, null);
            foreach (var o in Kozmetik.Liste(Kozmetik.BIYIK)) { if (o.id == "yok") continue; ui.KarakterDene(Kozmetik.BIYIK, o.id); yield return Bekle(20); root.vitrin.a = 30; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_vitrin_biyik_" + o.id); }
            ui.KarakterDene(Kozmetik.BIYIK, null);
            // 2026-11-01 Sırt: KayKit pelerinleri (Aksesuar.Sirt) arkadan üç çeyrek; sayfanın kendisi (tek satır şerit, 3 sütun, nadirlik) ayrıca
            ui.KarakterAc(UiKok.KAR_SIRT); yield return Bekle(30); yield return Cek("menu_karakter_sirt");
            foreach (var o in Kozmetik.Liste(Kozmetik.SIRT)) { if (o.id == "yok") continue; ui.KarakterDene(Kozmetik.SIRT, o.id); yield return Bekle(20); root.vitrin.a = 150; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_vitrin_sirt_" + o.id); rap.AppendLine("vitrin sirt=" + o.id + " · " + SirtTani()); }
            // 2026-11-12 Kol: kalkanlar sol-önden (kalkan yüzü görünür) ve arkadan; sırt denemesi temizlenir
            ui.KarakterDene(Kozmetik.SIRT, "yok");
            foreach (var o in Kozmetik.Liste(Kozmetik.KOL)) { if (o.id == "yok") continue; ui.KarakterDene(Kozmetik.KOL, o.id); yield return Bekle(20); root.vitrin.a = 60; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_vitrin_kol_" + o.id); root.vitrin.a = 300; yield return Bekle(4); yield return Cek("model_vitrin_kol_" + o.id + "_2"); }
            ui.KarakterDene(Kozmetik.KOL, "yok");
            // 2026-11-12 Bel: önden-yandan ve arkadan (kuyruk)
            foreach (var o in Kozmetik.Liste(Kozmetik.BEL)) { if (o.id == "yok") continue; ui.KarakterDene(Kozmetik.BEL, o.id); yield return Bekle(20); root.vitrin.a = 40; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_vitrin_bel_" + o.id); root.vitrin.a = 200; yield return Bekle(4); yield return Cek("model_vitrin_bel_" + o.id + "_2"); }
            ui.KarakterDene(Kozmetik.BEL, "yok");
            // 2026-11-14 Ayakkabı görünümü: sayfa + her görünüm yandan ve önden (vitrin AYAK odağı ayakları kadraja alır)
            ui.KarakterAc(UiKok.KAR_AYK); yield return Bekle(30); yield return Cek("menu_karakter_ayak");
            foreach (var o in Kozmetik.Liste(Kozmetik.AYAK)) { if (o.id == "yok") continue; ui.KarakterDene(Kozmetik.AYAK, o.id); yield return Bekle(20); root.vitrin.a = 70; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_vitrin_ayak_" + o.id); root.vitrin.a = 0; yield return Bekle(4); yield return Cek("model_vitrin_ayak_" + o.id + "_2"); }
            ui.KarakterDene(Kozmetik.AYAK, "yok");
            ui.KarakterDene(Kozmetik.SIRT, "yildiz_pelerin"); ui.KarakterDene(Kozmetik.SAPKA, "kapson"); yield return Bekle(20); root.vitrin.a = 200; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("menu_karakter_sirt_hepsini_al");
            Ayar.reduce = aksRd; Ayar.reduceSecim = aksRs;
            ui.SoyunmaSegment(0); yield return Bekle(5);
            // maçta: seçim olarak (Ayar.KOZ + ayakkabı modeli), GameRoot.Kur yolu; yakın plan önden ve arkadan
            t = null;
            for (int i = 0; i < VARYANT_MAC.GetLength(0); i++)
            {
                string tip = VARYANT_MAC[i, 0], sac = VARYANT_MAC[i, 1], ayk = VARYANT_MAC[i, 2];
                Ayar.KOZ[Kozmetik.TIP] = tip; Ayar.KOZ[Kozmetik.SAC] = sac; Ayar.gear.ayakkabi = ayk;
                root.StartMatch(false, false, false); botAcik = false; yield return Bekle(45);
                yield return Yakin("model_mac_" + tip, root.match.me, true);
                { var bv = Ben(); if (bv != null) rap.AppendLine("servis eli " + tip + " · klip " + bv.TaniKlip + " · servis kolu " + bv.TaniServisKol.ToString("0.00")); }
                var ka = Gear.GEAR["ayakkabi"][ayk];
                VaryantSatir("maç tip=" + tip + " sac=" + sac + " ayk=" + ayk, Ben(), PlayerView.ModelYolu("oyuncak", tip), SacBekle(Kozmetik.Bul(Kozmetik.SAC, sac)), ka.varlik ?? ka.id, ref t);
            }
            // pelerin maçta (koşu salınımı, yakın plan önden ve arkadan): seçim olarak
            Ayar.KOZ[Kozmetik.SIRT] = "golge_pelerin"; Ayar.KOZ[Kozmetik.SAPKA] = "kapson";
            root.StartMatch(false, false, false); botAcik = false; yield return Bekle(45);
            yield return Yakin("model_mac_pelerin", root.match.me, true);
            Ayar.KOZ[Kozmetik.SIRT] = "yok"; Ayar.KOZ[Kozmetik.SAPKA] = "yok";
            // ışın raketi maçta: renkli salınım izi ralli sırasında (botla birkaç saniye oynatılır)
            {
                int xp0 = Ayar.gear.eko.xp; string kp0 = Ayar.GORUNUM["kaplama"]; Ayar.gear.eko.xp = 1000000; Ayar.GORUNUM["kaplama"] = "isin_kizil";
                root.StartMatch(false, false, false); botAcik = true; yield return Bekle(150); yield return Cek("model_mac_isin_ralli"); yield return Yakin("model_mac_isin", root.match.me, true); botAcik = false;
                Ayar.gear.eko.xp = xp0; Ayar.GORUNUM["kaplama"] = kp0;
            }
            yield return Dizilis();
            // başka model seçiliyken: Karakter sayfası uyarı kartı (deneme figürü değiştirmez) ve Ayarlar'daki üç model
            Ayar.KOZ[Kozmetik.TIP] = "atlet"; Ayar.KOZ[Kozmetik.SAC] = "kisa"; Ayar.gear.ayakkabi = "klasik";
            if (Ayar.ModelVar("rocketbox")) {
            Ayar.model = "rocketbox"; root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); yield return Bekle(10);
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_TIP); yield return Bekle(10); ui.KarakterDene(Kozmetik.TIP, "guclu"); yield return Bekle(30); yield return Cek("model_gercekci_karakter_uyari");
            t = null; VaryantSatir("vitrin gerçekçi tip=guclu (parça beklenmez)", root.vitrin.Fig, "rocketbox", null, null, ref t);
            ui.SoyunmaSegment(0); ui.AyarlarAc(); yield return Bekle(20); yield return Cek("model_ayarlar_gercekci"); ui.Geri(); yield return Bekle(5);
            }
            // Sade maçta ve modeller arası gidiş-dönüş (rocketbox → sade → oyuncak): figür her seferinde çiziliyor mu
            foreach (var mdl in new[] { "sade", "oyuncak" })
            {
                if (!Ayar.ModelVar(mdl)) continue;
                Ayar.model = mdl; root.ModelDegisti(); root.StartMatch(false, false, false); botAcik = false; yield return Bekle(45);
                yield return Cek("model_gecis_" + mdl); t = null; VaryantSatir("maç geçiş model=" + mdl, Ben(), mdl, null, null, ref t);
                root.AnaMenu(); yield return Bekle(20); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); yield return Cek("model_gecis_" + mdl + "_vitrin");
                t = null; VaryantSatir("vitrin geçiş model=" + mdl, root.vitrin.Fig, mdl, null, null, ref t);
            }
            // 2026-11-21 forma deseni: Kıyafet sayfası (desen satırı) ve her desen önden + arkadan, bir kez de kedi tipinde.
            {
                string d0 = Ayar.GORUNUM["desen"], r0 = Ayar.gear.renk;
                Ayar.model = "oyuncak"; Ayar.KOZ[Kozmetik.TIP] = "atlet"; root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); yield return Bekle(10);
                ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(20);
                ui.DolapTam(true, false); yield return Bekle(30); yield return Cek("desen_sayfa"); { int dn; rap.AppendLine(ui.TasmaDenetimi("desen_sayfa", out dn)); } ui.DolapTam(false, false); yield return Bekle(10);
                foreach (var o in Karakter.Gorunum("desen"))
                {
                    if (o.id == "kumas") continue;
                    Ayar.GORUNUM["desen"] = o.id; root.GorunumDegisti(); root.vitrin.Yenile(); yield return Bekle(12);
                    root.vitrin.a = 20; root.vitrin.v = 0; yield return Bekle(6); yield return Cek("desen_" + o.id);
                    root.vitrin.a = 200; root.vitrin.v = 0; yield return Bekle(6); yield return Cek("desen_" + o.id + "_arka");
                    rap.AppendLine("desen " + o.id + " · doku " + (Desen.Doku(Desen.Coz(o.id, Ayar.gear.kumas)) != null ? "var" : "düz"));
                }
                Ayar.gear.renk = "beyaz"; Ayar.GearHesap(); Ayar.GORUNUM["desen"] = "gogus"; root.GorunumDegisti(); root.vitrin.Yenile(); yield return Bekle(12); root.vitrin.a = 20; yield return Bekle(6); yield return Cek("desen_gogus_beyaz");
                ui.KarakterDene(Kozmetik.TIP, "kedi"); Ayar.GORUNUM["desen"] = "v_kusak"; root.GorunumDegisti(); root.vitrin.Yenile(); yield return Bekle(25); root.vitrin.a = 20; yield return Bekle(6); yield return Cek("desen_v_kusak_kedi");
                ui.KarakterDene(Kozmetik.TIP, "atlet"); Ayar.GORUNUM["desen"] = d0; Ayar.gear.renk = r0; Ayar.GearHesap();
            }
            Ayar.KOZ[Kozmetik.TIP] = t0; Ayar.KOZ[Kozmetik.SAC] = s0; Ayar.gear.ayakkabi = a0; Ayar.model = m0;
            root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // ---- Gerçekçi aksesuarları (2026-10-27, ekran/gercekci) ----
        // yasin: "Gerçekçi de vücut özellikleri değil de sadece aksesuarlar değişmeli kafa bandı forma bileklik ayakkabı şort
        // tişört raket". Gerçekçi seçiliyken Karakter sayfaları (Ayakkabı, Kıyafet) ve her aksesuarın her seçeneği vitrinde
        // (ön yüz, dönme durur: hareketi azalt), sonra üç takım maçta (oyun kamerası + önden/arkadan yakın plan). Her kare için
        // rapora "gerçekçi" satırı: VaryantOzet (FBX, açık ayakkabı parçası, aktif renderer) + bölge başına ekrandan örneklenen
        // renk ve malzemenin rengi (forma, şort, ayakkabı, bant, bileklik, raket çerçevesi; parça kapalıysa "yok"). Bir seçimin
        // figüre yansıyıp yansımadığı bu sayılarla okunur. Seçim yalnız bu tur için, sonunda geri konur (kayda yazılmaz).
        // Sv 1 renkleri kullanılır: CI oyuncusu düşük seviyede, kilitli renk GorunumRenk'te null döner.
        static readonly string[,] GERCEKCI_MAC = {   // forma rengi, kumaş, şort, bant, bileklik, ayakkabı modeli, ayakkabı rengi
            { "fistik", "hafif", "siyah", "odak", "agir", "karbon", "siyah" }, { "mor", "esnek", "beyaz", "ter", "pamuk", "bilekli", "beyaz" },
            { "mavi", "klasik", "dogal", "yok", "yok", "klasik", "dogal" } };
        IEnumerator Gercekci()
        {
            var ui = root.ui; var gr = Ayar.gear; if (ui == null || gr == null) yield break;
            if (!Ayar.ModelVar("rocketbox")) { rap.AppendLine("=== gerçekçi · FBX yok (2026-11-15 build'den çıktı), bölüm atlandı"); yield break; }
            string m0 = Ayar.model, ay0 = gr.ayakkabi, b0 = gr.bant, bl0 = gr.bileklik, k0 = gr.kumas, r0 = gr.renk, s0 = Ayar.GORUNUM["sort"], ar0 = Ayar.GORUNUM["ayakkabi"], g0 = Ayar.RGOR["grip"], t0 = Ayar.RGOR["tel"];
            bool rd0 = Ayar.reduce, rs0 = Ayar.reduceSecim;
            rap.AppendLine("=== gerçekçi aksesuarlar (vitrin: önden, dönme kapalı; maç: seçim) · ekran " + Screen.width + "x" + Screen.height);
            Ayar.model = "rocketbox"; gr.ayakkabi = "klasik"; gr.bant = gr.bileklik = "yok"; gr.kumas = "klasik"; gr.renk = "mavi"; Ayar.GORUNUM["sort"] = Ayar.GORUNUM["ayakkabi"] = "dogal";
            Ayar.reduce = Ayar.reduceSecim = true; root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); yield return Bekle(10);
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20);
            var vt = root.vitrin;
            ui.KarakterAc(UiKok.KAR_AYK); yield return Bekle(30); yield return Cek("model_gercekci_karakter_ayakkabi");
            ui.KarakterAc(UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, "kep"); yield return Bekle(40); yield return Cek("model_gercekci_sapka_kep"); rap.AppendLine("gerçekçi sapka=kep · " + AksTani());
            ui.KarakterAc(UiKok.KAR_SIRT); ui.KarakterDene(Kozmetik.SIRT, "sovalye_pelerin"); yield return Bekle(40); root.vitrin.a = 150; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_gercekci_sirt"); rap.AppendLine("gerçekçi sirt · " + SirtTani());
            ui.KarakterAc(UiKok.KAR_TEN); ui.KarakterDene(Kozmetik.YUZ, "gunes"); yield return Bekle(40); yield return Cek("model_gercekci_yuz_gunes"); rap.AppendLine("gerçekçi yuz=gunes · " + AksTani());
            foreach (var yid in new[] { "biyik", "boya" }) { ui.KarakterDene(yid == "biyik" ? Kozmetik.BIYIK : Kozmetik.YUZ, yid); yield return Bekle(30); yield return Cek("model_gercekci_yuz_" + yid); }   // Gerçekçi'nin dar yüzünde (Aksesuar.Yuz)
            foreach (var a in Gear.GEAR["ayakkabi"].Values)
            {
                ui.KarakterDene("ayakkabi", a.id); vt.a = 20; vt.v = 0; yield return Bekle(25); yield return Cek("model_gercekci_vitrin_ayakkabi_" + a.id);
                GSatir("vitrin ayakkabi=" + a.id + " (beklenen parça " + (a.varlik ?? a.id) + ")", vt.Fig, vt.Kam, vt.rt);
            }
            ui.KarakterDene("ayakkabi", "klasik");
            foreach (var r in new[] { "siyah", "beyaz" })
            {
                Ayar.GORUNUM["ayakkabi"] = r; vt.Yenile(); vt.a = 20; vt.v = 0; yield return Bekle(20); yield return Cek("model_gercekci_vitrin_ayakkabi_renk_" + r);
                GSatir("vitrin ayakkabı rengi=" + r, vt.Fig, vt.Kam, vt.rt);
            }
            Ayar.GORUNUM["ayakkabi"] = "dogal";
            ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(30); yield return Cek("model_gercekci_karakter_kiyafet");
            vt.Odak(Vitrin.TAM);
            foreach (var r in new[] { "mavi", "fistik", "mor" }) { gr.renk = r; Ayar.GearHesap(); yield return GVitrin("forma_" + r, 0); }
            gr.renk = "beyaz"; Ayar.GearHesap();
            foreach (var k in Gear.GEAR["kumas"].Values) { gr.kumas = k.id; Ayar.GearHesap(); yield return GVitrin("kumas_" + k.id, 0); yield return GVitrin("kumas_" + k.id + "_arka", 180); }
            gr.kumas = "klasik"; gr.renk = "mavi"; Ayar.GearHesap();
            foreach (var o in Karakter.Gorunum("sort")) { if (o.sv > 1) continue; Ayar.GORUNUM["sort"] = o.id; yield return GVitrin("sort_" + o.id, 0); }
            Ayar.GORUNUM["sort"] = "dogal";
            vt.Odak(Vitrin.YUZ);
            foreach (var m in Gear.GEAR["bant"].Values) { gr.bant = m.id; Ayar.GearHesap(); yield return GVitrin("bant_" + m.id, 0); yield return GVitrin("bant_" + m.id + "_yan", 70); }
            gr.bant = "yok";
            foreach (var m in Gear.GEAR["bileklik"].Values) { gr.bileklik = m.id; Ayar.GearHesap(); vt.Odak(Vitrin.TUTUS, "drive"); yield return GVitrin("bileklik_" + m.id, float.NaN); }
            gr.bileklik = "yok"; Ayar.GearHesap();
            foreach (var g in new[] { new[] { "siyah", "beyaz" }, new[] { "kirmizi", "limon" } })
            { Ayar.RGOR["grip"] = g[0]; Ayar.RGOR["tel"] = g[1]; vt.Odak(Vitrin.TUTUS, "drive"); yield return GVitrin("raket_" + g[0] + "_" + g[1], float.NaN); }
            Ayar.RGOR["grip"] = g0; Ayar.RGOR["tel"] = t0; vt.Odak(Vitrin.TAM);
            // Sade (ucuz yol): şort rengi düz renk parçada; Karakter sayfaları
            if (Ayar.ModelVar("sade"))
            {
                Ayar.model = "sade"; root.ModelDegisti(); ui.KarakterAc(UiKok.KAR_AYK); yield return Bekle(30); yield return Cek("model_sade_karakter_ayakkabi");
                ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(20); yield return Cek("model_sade_karakter_kiyafet");
                foreach (var r in new[] { "dogal", "beyaz" }) { Ayar.GORUNUM["sort"] = r; yield return GVitrin("sort_" + r, 0, "sade"); }
                Ayar.GORUNUM["sort"] = "dogal"; Ayar.model = "rocketbox"; root.ModelDegisti();
            }
            ui.SoyunmaSegment(0); yield return Bekle(5);
            // maçta: seçim olarak (GameRoot.Kur yolu)
            Ayar.reduce = rd0; Ayar.reduceSecim = rs0;
            for (int i = 0; i < GERCEKCI_MAC.GetLength(0); i++)
            {
                gr.renk = GERCEKCI_MAC[i, 0]; gr.kumas = GERCEKCI_MAC[i, 1]; Ayar.GORUNUM["sort"] = GERCEKCI_MAC[i, 2]; gr.bant = GERCEKCI_MAC[i, 3]; gr.bileklik = GERCEKCI_MAC[i, 4];
                gr.ayakkabi = GERCEKCI_MAC[i, 5]; Ayar.GORUNUM["ayakkabi"] = GERCEKCI_MAC[i, 6]; Ayar.GearHesap();
                root.StartMatch(false, false, false); botAcik = false; yield return Bekle(45);
                string ad = "model_gercekci_mac_" + (i + 1); yield return Cek(ad);
                var ben = Ben(); string tanim = "forma " + gr.renk + " kumaş " + gr.kumas + " şort " + Ayar.GORUNUM["sort"] + " bant " + gr.bant + " bileklik " + gr.bileklik + " ayk " + gr.ayakkabi + "/" + Ayar.GORUNUM["ayakkabi"];
                if (ben == null) { rap.AppendLine("gerçekçi maç " + (i + 1) + " · FİGÜR YOK"); continue; }
                var p = ben.transform.position + Vector3.up * .95f;
                yield return GYakin(ad + "_on", ben, p, new Vector3(.9f, .3f, 2.6f), "maç " + (i + 1) + " önden · " + tanim);
                yield return GYakin(ad + "_arka", ben, p, new Vector3(-.7f, .6f, -2.6f), "maç " + (i + 1) + " arkadan · " + tanim);
            }
            gr.ayakkabi = ay0; gr.bant = b0; gr.bileklik = bl0; gr.kumas = k0; gr.renk = r0; Ayar.GORUNUM["sort"] = s0; Ayar.GORUNUM["ayakkabi"] = ar0; Ayar.model = m0;
            root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // ---- Tüycük (2026-10-29) ----
        // yasin: "Oyuncu modellerimi değiştirme" → "yeni 3d model önerin varsa yeni seçenek olarak ekle". Diğer modellerin bölümleri
        // ve kare adları değişmez; bu bölüm yalnız Tüycük'ü çeker: Oyna menüsü (afiş figürü), Soyunma vitrini, Karakter sayfaları
        // (Ayakkabı: beş model, Kıyafet), vitrinde üç forma rengi (tüy rengi; karın açığı), arkadan, kafa bandı, tutuş (forehand,
        // backhand: raket sağ eldivende), sonra maç (servis öncesi, ben/rakip yakın plan, üç ralli karesi). Her vitrin/maç karesine
        // "varyant tüycük" satırı (VaryantOzet: yüklenen FBX tuycuk mu, açık ayakkabı parçası, aktif renderer) ve GSatir bölge
        // renkleri. FBX build'de yoksa bölüm atlanır. Maçla biter: sonunda root.AnaMenu() (maçla biten bölümden sonra menü
        // bölümü bozuluyordu). Seçimler yalnız bu tur için, sonunda geri konur (kayda yazılmaz).
        IEnumerator TuycukTuru()
        {
            var ui = root.ui; var gr = Ayar.gear; if (ui == null || gr == null) yield break;
            if (!Ayar.ModelVar("tuycuk")) { rap.AppendLine("=== tüycük · FBX yok, bölüm atlandı"); yield break; }
            string m0 = Ayar.model, r0 = gr.renk, b0 = gr.bant, bl0 = gr.bileklik, ay0 = gr.ayakkabi; bool rd0 = Ayar.reduce, rs0 = Ayar.reduceSecim;
            rap.AppendLine("=== tüycük · ekran " + Screen.width + "x" + Screen.height);
            Ayar.model = "tuycuk"; gr.renk = "mavi"; gr.ayakkabi = "klasik"; gr.bant = gr.bileklik = "yok"; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti();
            root.AnaMenu(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(40); yield return Cek("tuycuk_01_menu");
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(30); yield return Cek("tuycuk_01_soyunma");
            VaryantTaban t = null; VaryantSatir("tüycük vitrin", root.vitrin.Fig, "tuycuk", null, null, ref t);
            Ayar.reduce = Ayar.reduceSecim = true; var vt = root.vitrin;
            ui.KarakterAc(UiKok.KAR_AYK); yield return Bekle(30); yield return Cek("model_tuycuk_karakter_ayakkabi");
            ui.KarakterAc(UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, "tavsan"); yield return Bekle(40); yield return Cek("model_tuycuk_sapka_tavsan"); rap.AppendLine("tüycük sapka=tavsan · " + AksTani());
            ui.KarakterAc(UiKok.KAR_SIRT); ui.KarakterDene(Kozmetik.SIRT, "yildiz_pelerin"); yield return Bekle(40); root.vitrin.a = 150; root.vitrin.v = 0; yield return Bekle(4); yield return Cek("model_tuycuk_sirt"); rap.AppendLine("tüycük sirt · " + SirtTani());
            t = null;
            foreach (var a in Gear.GEAR["ayakkabi"].Values)
            {
                ui.KarakterDene("ayakkabi", a.id); vt.a = 20; vt.v = 0; yield return Bekle(25); yield return Cek("model_tuycuk_vitrin_ayakkabi_" + a.id);
                VaryantSatir("tüycük vitrin ayk=" + a.id, vt.Fig, "tuycuk", null, a.varlik ?? a.id, ref t);
            }
            ui.KarakterDene("ayakkabi", "klasik");
            ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(30); yield return Cek("model_tuycuk_karakter_kiyafet");
            vt.Odak(Vitrin.TAM);
            foreach (var r in new[] { "mavi", "fistik", "mor" }) { gr.renk = r; Ayar.GearHesap(); yield return GVitrin("forma_" + r, 0, "tuycuk"); }
            gr.renk = "mavi"; Ayar.GearHesap(); yield return GVitrin("arka", 180, "tuycuk");
            vt.Odak(Vitrin.YUZ); yield return GVitrin("yuz", 0, "tuycuk");
            gr.bant = "ter"; Ayar.GearHesap(); yield return GVitrin("bant_ter", 0, "tuycuk"); gr.bant = "yok";
            gr.bileklik = "pamuk"; Ayar.GearHesap();
            foreach (var k in new[] { "drive", "bh_drive", "net", "serve" }) { vt.Odak(Vitrin.TUTUS, k); yield return GVitrin("tutus_" + k, float.NaN, "tuycuk"); }
            gr.bileklik = "yok"; Ayar.GearHesap(); vt.Odak(Vitrin.TAM);
            ui.SoyunmaSegment(0); yield return Bekle(5);
            Ayar.reduce = rd0; Ayar.reduceSecim = rs0;
            root.StartMatch(false, false, false); botAcik = false; yield return Bekle(45);
            yield return Cek("tuycuk_02_servis_once"); Tani("tuycuk");
            t = null; VaryantSatir("tüycük maç", Ben(), "tuycuk", null, "klasik", ref t);
            yield return Yakin("tuycuk_03_ben", root.match.me, true);
            yield return Yakin("tuycuk_04_rakip", root.match.op, false);
            botAcik = true;
            for (int i = 0; i < 3; i++) { yield return Bekle(14); yield return Cek("tuycuk_1" + i + "_ralli"); }
            botAcik = false;
            gr.renk = r0; gr.bant = b0; gr.bileklik = bl0; gr.ayakkabi = ay0; Ayar.model = m0; Ayar.GearHesap();
            root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // Vitrin karesi: figür yeniden kurulur, açı a (NaN = odağın kendi açısı, Tutuş), dönme kapalı; ekran + bölge satırı.
        IEnumerator GVitrin(string ad, float aci, string mdl = "gercekci")
        {
            var vt = root.vitrin; vt.Yenile(); if (!float.IsNaN(aci)) vt.a = aci; vt.v = 0; yield return Bekle(20);
            yield return Cek("model_" + mdl + "_vitrin_" + ad); GSatir("vitrin " + (mdl == "gercekci" ? "" : mdl + " ") + ad, vt.Fig, vt.Kam, vt.rt);
        }
        IEnumerator GYakin(string ad, PlayerView pv, Vector3 hedef, Vector3 ofset, string tanim)
        {
            yield return new WaitForEndOfFrame();
            var g = new GameObject("gercekci_kamera"); var c = g.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 40; if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);
            g.transform.position = hedef + ofset; g.transform.LookAt(hedef);
            var rt = new RenderTexture(720, 960, 24); c.targetTexture = rt; c.aspect = 720f / 960; c.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(720, 960, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 720, 960), 0, 0); tex.Apply(); RenderTexture.active = prev;
            File.WriteAllBytes(Path.Combine(dir, ad + ".png"), tex.EncodeToPNG()); Destroy(tex);
            GSatir(tanim, pv, c, rt);
            c.targetTexture = null; Destroy(g); rt.Release(); Destroy(rt);
        }
        // Bölge renkleri: her bölgenin bir noktası kameraya izdüşürülür, RT'den 5×5 ortalama (gamma, #rrggbb). Nokta: forma ve
        // bant/bileklik parçanın sınır merkezi (önden bakışta yüzeyine düşer), şort sol uyluğun üst beşte biri, ayakkabı sol ayak
        // ile parmak kemiği arası (iki ayağın ortası boşluktur). Yanına malzemenin rengi (doku × renk çarpanı).
        void GSatir(string ad, PlayerView pv, Camera c, RenderTexture rt)
        {
            if (pv == null || pv.Model == null) { rap.AppendLine("gerçekçi " + ad + " · FİGÜR YOK"); return; }
            string oz = pv.VaryantOzet(); var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); var prev = RenderTexture.active; RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply(); RenderTexture.active = prev;
            System.Func<Vector3, string> Orn = w =>
            {
                var sp = c.WorldToScreenPoint(w); if (sp.z <= 0) return "arkada";
                int x0 = Mathf.RoundToInt(sp.x * rt.width / Mathf.Max(1, c.pixelWidth)), y0 = Mathf.RoundToInt(sp.y * rt.height / Mathf.Max(1, c.pixelHeight));
                if (x0 < 2 || y0 < 2 || x0 >= rt.width - 2 || y0 >= rt.height - 2) return "kadraj dışı";
                Color s_ = Color.clear; for (int dx = -2; dx <= 2; dx++) for (int dy = -2; dy <= 2; dy++) s_ += tex.GetPixel(x0 + dx, y0 + dy); s_ /= 25;
                return "#" + ColorUtility.ToHtmlStringRGB(s_).ToLowerInvariant();
            };
            Transform ayak = null, parmak = null, uyluk = null, baldir = null;
            foreach (var t in pv.Model.GetComponentsInChildren<Transform>())
            {
                string n = t.name.ToLowerInvariant(); if (n.Contains("__")) continue; bool sol = n.EndsWith("_l") || n.EndsWith(".l") || n.Contains(" l ");
                if (!sol) continue;
                if (ayak == null && n.Contains("foot") && !n.Contains("step")) ayak = t; if (parmak == null && (n.Contains("toe") || n.Contains("ball"))) parmak = t;
                if (uyluk == null && (n.Contains("thigh") || n.Contains("upperleg"))) uyluk = t; if (baldir == null && (n.Contains("calf") || n.Contains("lowerleg"))) baldir = t;
            }
            var sb = new StringBuilder("gerçekçi " + ad + " · " + oz + " · bölge");
            foreach (var bolge in new[] { "forma", "sort", "ayakkabi", "bant", "bilek", "cerceve" })
            {
                Renderer r = null; foreach (var x in pv.Model.GetComponentsInChildren<Renderer>()) if (x.enabled && !(x is TrailRenderer) && PlayerView.Etiket(x.gameObject.name) == bolge) { r = x; break; }
                if (r == null) { sb.Append(" " + bolge + " yok"); continue; }
                Vector3 w = r.bounds.center;
                if (bolge == "ayakkabi" && ayak != null) w = parmak != null ? Vector3.Lerp(ayak.position, parmak.position, .6f) : ayak.position;
                if (bolge == "sort" && uyluk != null && baldir != null) w = Vector3.Lerp(uyluk.position, baldir.position, .2f);
                var m = r.sharedMaterial; string mr = m != null && m.HasProperty("_Color") ? "#" + ColorUtility.ToHtmlStringRGB(m.color).ToLowerInvariant() : "-";
                string tx = m != null && m.mainTexture != null ? " " + m.mainTexture.name : "";
                sb.Append(" " + bolge + " " + Orn(w) + " (malzeme " + mr + tx + (r.sharedMaterials.Length > 1 ? " +" + (r.sharedMaterials.Length - 1) : "") + ")");
            }
            Destroy(tex); rap.AppendLine(sb.ToString()); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }

        // Oyuncak oranı turu (2026-10-27, yasin: "Oyuncak 3B daha tıknaz sevimli karikatür tipler olmalıydı"): dört tip yan
        // yana (maç kamerası, önden, arkadan-yüksekten) ve 11 saç bir ızgarada (arkadan, yüksek kameradan, önden). Figürler
        // maç sahnesinde geçici bir düğümün altında kurulur (Ben() onları saymaz), benim figürüm çekim boyunca gizli.
        // Rapor satırı "siluet …": tipin ölçüsü (baş = baş kemiği yüksekliği, omuz, sınır kutusu boyu/eni) ve atlete göre fark;
        // ≥ %10 fark beklenir (yüksek kameradan ayırt edilsin).
        IEnumerator Dizilis()
        {
            var me = root.match != null ? root.match.me : null; var ben = Ben(); if (me == null || ben == null) yield break;
            var dugum = new GameObject("dizilis").transform; dugum.SetParent(root.transform, false);
            ben.gameObject.SetActive(false);
            Vector3 p0 = Kit.W(me.x, me.y, 0) + Vector3.forward * 1.2f;
            var tipler = Kozmetik.Liste(Kozmetik.TIP); var figs = new List<PlayerView>(); VaryantTaban t = null;
            for (int i = 0; i < tipler.Length; i++)
            {
                var g = new PlayerView.Gorunum { forma = Kit.Hex(Ayar.FORMA), cerceve = Kit.Hex("#e9eef0"), tip = tipler[i].id };
                var f = PlayerView.Build(dugum, "oyuncak", true, g.forma, false, g); f.ShowPoz(p0 + Vector3.right * ((i - (tipler.Length - 1) * .5f) * 1.0f), 0, "idle", 0); figs.Add(f);
            }
            yield return Bekle(8);
            for (int i = 0; i < figs.Count; i++)
            {
                VaryantSatir("dizilis tip=" + tipler[i].id, figs[i], PlayerView.ModelYolu("oyuncak", tipler[i].id), null, null, ref t);
                Bounds b; if (Sinir(figs[i], out b)) rap.AppendLine("siluet tip=" + tipler[i].id + " · boy " + (b.max.y - figs[i].transform.position.y).ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + " m · en " + b.size.x.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + " m (raket hariç)");
            }
            yield return Cek("model_dizilis_mac");
            yield return YakinNokta("model_dizilis_on", p0 + Vector3.up * .8f, new Vector3(0, .5f, 6.5f), 1280, 720);
            yield return YakinNokta("model_dizilis_arka", p0 + Vector3.up * .6f, new Vector3(0, 4.0f, -6.0f), 1280, 720);
            foreach (var f in figs) Destroy(f.gameObject); figs.Clear(); yield return null;
            // saç ızgarası: atlet, 11 saç, 2 sıra (önde 6, arkada 5), 0,85 m arayla
            var saclar = Kozmetik.Liste(Kozmetik.SAC); t = null;
            for (int i = 0; i < saclar.Length; i++)
            {
                int sira = i < 6 ? 0 : 1, k = sira == 0 ? i : i - 6, n = sira == 0 ? 6 : saclar.Length - 6;
                var g = new PlayerView.Gorunum { forma = Kit.Hex(Ayar.FORMA), cerceve = Kit.Hex("#e9eef0"), tip = "atlet", sacModel = saclar[i].id };
                var f = PlayerView.Build(dugum, "oyuncak", true, g.forma, false, g);
                f.ShowPoz(p0 + Vector3.right * ((k - (n - 1) * .5f) * .85f) + Vector3.forward * (sira * 1.1f), 0, "idle", 0); figs.Add(f);
            }
            yield return Bekle(8);
            for (int i = 0; i < figs.Count; i++) VaryantSatir("sac izgara sac=" + saclar[i].id, figs[i], null, SacBekle(saclar[i]), null, ref t);
            var orta = p0 + Vector3.forward * .55f + Vector3.up * 1.2f;
            yield return YakinNokta("model_sac_izgara_arka", orta, new Vector3(0, 1.6f, -5.5f), 1280, 720);
            yield return YakinNokta("model_sac_izgara_yuksek", orta, new Vector3(0, 6.5f, -3.5f), 1280, 720);
            yield return YakinNokta("model_sac_izgara_on", orta, new Vector3(0, .6f, 5.5f), 1280, 720);
            Destroy(dugum.gameObject); ben.gameObject.SetActive(true); yield return Bekle(2);
        }
        static bool Sinir(PlayerView pv, out Bounds b)
        {
            b = new Bounds(); bool var_ = false;
            foreach (var r in pv.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || r.name.StartsWith("raket") || r.name == "golge") continue;
                if (!var_) { b = r.bounds; var_ = true; } else b.Encapsulate(r.bounds);
            }
            return var_;
        }
        class VaryantTaban { public float bas, omuz; public Vector3 sac; }
        // Sahnedeki benim figürüm (GameRoot'un doğrudan çocuğu; vitrin ve afiş figürleri kendi düğümlerinin altında).
        PlayerView Ben() { foreach (Transform c in root.transform) { var pv = c.GetComponent<PlayerView>(); if (pv != null && pv.isMe && !pv.hakem) return pv; } return null; }
        static string SacBekle(KozmetikOge o) { return o.aks != null ? "ağ" : o.varlik ?? "yok"; }
        void VaryantSatir(string ad, PlayerView pv, string prefab, string sac, string ayk, ref VaryantTaban t)
        {
            if (pv == null) { rap.AppendLine("varyant " + ad + " · FİGÜR YOK"); return; }
            float b, o; Vector3 sb; int n; string oz = pv.VaryantOzet(out b, out o, out sb, out n);
            var ci = System.Globalization.CultureInfo.InvariantCulture; var sorun = new StringBuilder();
            if (n == 0 || !pv.gameObject.activeInHierarchy) sorun.Append(" GÖRÜNMEZ");
            if (prefab != null && pv.PrefabAdi != prefab) sorun.Append(" PARÇA YOK prefab " + pv.PrefabAdi + "≠" + prefab);
            string sacVar = pv.HazirSac ? "ağ" : pv.AcikSac ?? "yok"; if (sac != null && sacVar != sac) sorun.Append(" PARÇA YOK saç " + sacVar + "≠" + sac);
            if (ayk != null && (pv.AcikAyk ?? "yok") != ayk) sorun.Append(" PARÇA YOK ayk " + (pv.AcikAyk ?? "yok") + "≠" + ayk);
            string fark = "";
            if (t == null) t = new VaryantTaban { bas = b, omuz = o, sac = sb };
            else
            {
                System.Func<float, float, string> Y = (x, x0) => x > 0 && x0 > 0 ? ((x / x0 - 1) * 100).ToString("+0.0;-0.0;0.0", ci) + "%" : "-";
                fark = " · fark (serinin ilkine göre) baş " + Y(b, t.bas) + " omuz " + Y(o, t.omuz) + " saç gen " + Y(Mathf.Max(sb.x, sb.z), Mathf.Max(t.sac.x, t.sac.z)) + " saç boy " + Y(sb.y, t.sac.y);
            }
            rap.AppendLine("varyant " + ad + " · " + oz + fark + (sorun.Length > 0 ? " ·" + sorun : " · tamam"));
        }
        IEnumerator Bekle(int kare) { for (int i = 0; i < kare; i++) yield return null; }
        // 2026-12-18: Hızlı maç › Saha çipleri açık (yedi küçük kort, BWF çizgileri), Türkçe; sayfa aşağı kaydırılır ki çipler görünsün.
        IEnumerator HizliSahaKare()
        {
            // İlk deneme (r407) kaydırmayı 99999'a zorladı, sayfa boş göründü; şimdi saha ızgarası görünür alana kaydırılır.
            root.ui.HizliSahaAc(); yield return Bekle(40);
            var doc = root.ui.GetComponent<UnityEngine.UIElements.UIDocument>(); var kok = doc != null ? doc.rootVisualElement : null;
            var izgara = kok != null ? kok.Q(className: "saha-izgara") : null;
            if (izgara != null) { var sv = izgara.GetFirstAncestorOfType<UnityEngine.UIElements.ScrollView>(); if (sv != null) { sv.ScrollTo(izgara); yield return Bekle(20); } }
            yield return Cek("saha_secim"); root.ui.Geri(); yield return Bekle(5);
        }
        IEnumerator Boyut(int w, int h)
        {
            Screen.SetResolution(w, h, FullScreenMode.Windowed);
            for (int i = 0; i < 120 && (Screen.width != w || Screen.height != h); i++) yield return null;
            yield return Bekle(10); rap.AppendLine("ekran boyu istendi " + w + "x" + h + " · oldu " + Screen.width + "x" + Screen.height);
        }

        void Update()
        {
            kare = Time.frameCount;
            if (!botAcik || root == null || root.match == null || root.ekran != Ekran.Oyun) return;
            var M = root.match;
            if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && rng.NextDouble() < .08)
            {
                double u = rng.NextDouble();
                if (u < .45) M.SwipeServe((float)(rng.NextDouble() * 80 - 40), -60, .6f);
                else if (u < .7) M.SwipeServe((float)(rng.NextDouble() * 40 - 20), -70, 1.6f);
                else M.SwipeServe((float)(rng.NextDouble() * 160 - 80), -200, 1.8f);
            }
            Reach R;
            if (M.ReachInfo(out R) && rng.NextDouble() < botVurus)
            {
                double k = rng.NextDouble(); float sp = k < .2 ? .5f : k < .65 ? 1.2f : 2.2f;
                M.SwipeShot(new SwipeInput { dx = (float)(rng.NextDouble() * 200 - 100), dy = -(float)(80 + rng.NextDouble() * 220), speed = sp, R = 40, dist = (float)(rng.NextDouble() * 30), side = rng.NextDouble() < .5 ? -1 : 1 });
            }
        }

        IEnumerator Cek(string ad)
        {
            adim = ad; Debug.Log("EkranTuru kare " + Time.frameCount + " t=" + Time.realtimeSinceStartup.ToString("F1") + " → " + ad);
            yield return new WaitForEndOfFrame();
            // ScreenCapture modülü projede yok: kare sonunda arka tampondan oku (OnGUI HUD'u dahil).
            var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null;
            t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply();
            File.WriteAllBytes(Path.Combine(dir, ad + ".png"), t.EncodeToPNG()); Destroy(t);
            YaziTara(ad);
        }

        // 2026-10-29 yazı taraması (yasin: "tüm alternatif dillerde wordingler ve ekranda aldıkları alanlar düzgün olmalı").
        // Gözle 600 kareye bakmak "MATCH OF THE DA" gibi tek harflik kesilmeyi kaçırıyordu (r51–r53). Her karede görünen her
        // menü yazısı kendi metniyle ölçülür: tek satırlıksa ölçülen genişlik kutusundan, çok satırlıksa ölçülen yükseklik
        // kutusundan 1,5 birimden fazla büyükse "kesik"; kutu ekranın dışına taşıyorsa "taşma"; İngilizce arayüzde Türkçe harf
        // (ç ğ ı İ ö ş ü) kalan metin "çevrilmemiş". Sonuç yazi_tasma.txt (kare başına satır); maç içi IMGUI HUD bunun dışında.
        readonly StringBuilder tasma = new StringBuilder(); int tasmaSay;
        void YaziTara(string ad)
        {
            var k = root != null && root.ui != null ? root.ui.KokEleman : null; if (k == null || k.panel == null) return;
            float pw = k.layout.width, ph = k.layout.height; if (float.IsNaN(pw) || pw <= 0) return;
            bool en = Ayar.dil != "tr"; var gorulen = new HashSet<string>();
            k.Query<TextElement>().ForEach(te =>
            {
                string m = te.text; if (string.IsNullOrEmpty(m) || m.Trim().Length == 0) return;
                for (VisualElement e = te; e != null; e = e.parent)
                    if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden || e.resolvedStyle.opacity < .05f) return;
                var cr = te.contentRect; if (float.IsNaN(cr.width) || cr.width <= 0) return;
                var wb = te.worldBound; if (wb.yMax < 0 || wb.yMin > ph) return;   // kaydırmanın dışında kalan satır görünmüyor
                // 2026-11-07 (Kariyer yatay tur kartları): yatay kaydırmanın kenarında kalan (kısmen ya da tamamen dışarıdaki) kart kırpılır, taşma değildir.
                for (VisualElement e = te.parent; e != null; e = e.parent)
                    if (e is ScrollView ys && ys.mode == ScrollViewMode.Horizontal) { var vb = ys.contentViewport.worldBound; if (wb.xMin < vb.xMin - 1 || wb.xMax > vb.xMax + 1) return; break; }
                string neden = null;
                bool tek = te.resolvedStyle.whiteSpace == WhiteSpace.NoWrap;
                var o = tek ? te.MeasureTextSize(m, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined)
                            : te.MeasureTextSize(m, cr.width, VisualElement.MeasureMode.Exactly, 0, VisualElement.MeasureMode.Undefined);
                if (tek && o.x > cr.width + 1.5f) neden = "kesik genişlik " + o.x.ToString("F0") + ">" + cr.width.ToString("F0");
                else if (o.y > cr.height + 1.5f) neden = "kesik yükseklik " + o.y.ToString("F0") + ">" + cr.height.ToString("F0");
                // r55: sarılan yazıda dar kutu kelimeyi harf harf bölünce (ana ekran karo etiketi dikey harf dizisine dönmüştü)
                // yükseklik ölçüsü tutarlı kalıyor; kelime kutudan genişse ayrı yakalanır.
                else if (!tek && KelimeBolundu(te, m, cr.width, out float kw)) neden = "kelime bölündü " + kw.ToString("F0") + ">" + cr.width.ToString("F0");
                else if (wb.xMin < -1 || wb.xMax > pw + 1) neden = "taşma x " + wb.xMin.ToString("F0") + ".." + wb.xMax.ToString("F0") + " / " + pw.ToString("F0");
                if (neden == null && en && m.IndexOfAny(TR_HARF) >= 0 && m != "Türkçe") neden = "çevrilmemiş";   // dil seçeneği kendi adıyla yazılır; Türkçe dışı her dilde
                if (neden == null || !gorulen.Add(m + neden)) return;
                string sinif = string.Join(".", te.GetClasses()); string tm = m.Replace("\n", " ⏎ ");
                tasma.AppendLine(ad + " · " + neden + " · ." + sinif + " · \"" + tm + "\""); tasmaSay++;
            });
            OgeTara(ad, k, pw, ph);
            foreach (var b in Basilmaz(k)) { tasma.AppendLine(ad + " · basılmıyor (dokunulur görünüyor, dokunuşa kapalı) · " + b); tasmaSay++; }   // EkranTuruYaziBas.cs
            File.WriteAllText(Path.Combine(dir, "yazi_tasma.txt"), "toplam " + tasmaSay + "\n" + tasma);
            Cakisma(ad, k, pw, ph);
        }
        // Yazı çakışması ve simetri taraması (2026-11-14, yasin: "uygulama genelinde simetri, üst üste binen yazı kontrol edelim";
        // kurallar docs/arayuz_tasarim_dili.md §1–2). YaziTara her yazının KENDİ kutusuna sığıp sığmadığını ölçüyordu; Kariyer'de
        // "Gear 28/44" kutusuna sığıyordu ama kutu ilerleme çubuğunun üstüne binmişti, tarama yakalamadı. Burada:
        //  - görünen her yazının çizilen metin dikdörtgeni (ölçülen boyut, hizalamaya göre kutunun içinde) başka bir yazınınkiyle
        //    ya da bir çubukla (.stat-iz) 2×2 px'ten fazla kesişirse "çakışma";
        //  - ekran genişliğinin %70'inden geniş kartın (.kart, .tur-kart, .bilgi-kart …) sol ve sağ boşluğu 1,5 px'ten fazla farklıysa
        //    "asimetri" (yatay kaydırmadaki kartlar hariç).
        readonly StringBuilder cakisma = new StringBuilder(); int cakismaSay;
        // Kesilen dokunulur öğe taraması (2026-11-30, yasin, Çevrimiçi › Oda görseli: "Join butonu sığmamış, bu tarz sorunların hiç
        // olmaması lazım, kural koyup bir denetim de koyalım; her boyuttaki telefonda çalışmalı, taşmamalı"; kural §2.7). YaziTara
        // yalnız yazıyı ölçüyordu: "Join" yazısı kutusuna sığıyordu ama düğmenin kendisi kaydırma alanının sağ kenarında 4 pt
        // kesikti. Burada görünen her düğme, çip, kutucuk, sekme ve yazı alanının çizilen kutusu, onu kırpan her atanın (kaydırma
        // görünümü ya da koddan overflow: hidden) ve ekranın yatay sınırıyla karşılaştırılır; .75 pt'ten fazla dışarıdaysa "kesik öğe".
        // Yatay kaydırmanın içindeki öğe sayılmaz (kenarda kırpılması kalıbın kendisi). Sonuç yazi_tasma.txt'e, aynı toplama.
        static readonly string[] OGE_SINIF = { "dugme", "cip", "karo", "cta", "sekme", "dokunulur" };
        void OgeTara(string ad, VisualElement k, float pw, float ph)
        {
            var gorulen = new HashSet<string>();
            k.Query<VisualElement>().ForEach(v =>
            {
                bool oge = v is TextField; if (!oge) foreach (var c in OGE_SINIF) if (v.ClassListContains(c)) { oge = true; break; }
                if (!oge) return;
                for (VisualElement e = v; e != null; e = e.parent)
                    if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden || e.resolvedStyle.opacity < .05f) return;
                var wb = v.worldBound; if (float.IsNaN(wb.width) || wb.width <= 0 || wb.yMax < 0 || wb.yMin > ph) return;
                float sol = 0, sag = pw; string kim = "ekran";
                for (VisualElement e = v.parent; e != null; e = e.parent)
                {
                    if (e is ScrollView ys && ys.mode != ScrollViewMode.Vertical) return;
                    bool kirpar = (e.style.overflow.keyword == StyleKeyword.Undefined && e.style.overflow.value == Overflow.Hidden) || (e.parent is ScrollView ks && ks.contentViewport == e);   // USS'ten gelen overflow çözülmüş stilde okunmuyor; kaydırma görünümü ve koddan kırpılanlar
                    if (!kirpar) continue;
                    var eb = e.worldBound; if (float.IsNaN(eb.width) || eb.width <= 0) continue;
                    if (eb.yMax < wb.yMin || eb.yMin > wb.yMax) return;
                    if (eb.xMin > sol) { sol = eb.xMin; kim = OgeAd(e); }
                    if (eb.xMax < sag) { sag = eb.xMax; kim = OgeAd(e); }
                }
                if (wb.xMin >= sol - .75f && wb.xMax <= sag + .75f) return;
                string neden = "kesik öğe x " + wb.xMin.ToString("F0") + ".." + wb.xMax.ToString("F0") + " / " + sol.ToString("F0") + ".." + sag.ToString("F0") + " (" + kim + ")";
                var te = v.Q<TextElement>(); string m = te != null && !string.IsNullOrEmpty(te.text) ? te.text.Replace("\n", " ⏎ ") : "";
                if (!gorulen.Add(m + neden)) return;
                tasma.AppendLine(ad + " · " + neden + " · ." + string.Join(".", v.GetClasses()) + " · \"" + m + "\""); tasmaSay++;
            });
        }
        static string OgeAd(VisualElement e) { foreach (var c in e.GetClasses()) return "." + c; return e.GetType().Name; }
        class YK { public Rect r; public TextElement te; public VisualElement kat; }
        readonly List<YK> yaziKutu = new List<YK>(); readonly HashSet<string> cakGor = new HashSet<string>();
        void CakYaz(string ad, string neden, string a, string b) { if (!cakGor.Add(neden + a + b)) return; cakisma.AppendLine(ad + " · " + neden + " · \"" + a.Replace("\n", " ⏎ ") + "\"" + (b != null ? " ↔ \"" + b.Replace("\n", " ⏎ ") + "\"" : "")); cakismaSay++; }
        static readonly string[] KART_SINIF = { "kart", "tur-kart", "bilgi-kart", "ikincil-kart", "cubuk-kart", "oyuncu-kart", "hazir-kart" };
        static bool Gorunur(VisualElement x)
        {
            for (VisualElement e = x; e != null; e = e.parent)
                if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden || e.resolvedStyle.opacity < .05f) return false;
            return true;
        }
        static bool YatayKaydirmada(VisualElement x) { for (var e = x.parent; e != null; e = e.parent) { var sv = e as ScrollView; if (sv != null && sv.mode == ScrollViewMode.Horizontal) return true; } return false; }
        static bool AtaMi(VisualElement a, VisualElement b) { for (var e = b.parent; e != null; e = e.parent) if (e == a) return true; return false; }
        // Metnin görünen kutusu: içerik kutusu (dolgu hariç), atalardaki kırpıcıların (kaydırma görünümü, overflow: hidden)
        // içine kırpılmış. r169'da ölçülen metin boyuyla kurulan kutu sayfa (sheet) içinde yanlış dikey değerler verdi
        // (Kolay ↔ Kazan, 110 px aralı satırlar "çakışık"); flex akışında kutular üst üste binmez, binen kutu gerçekten
        // binmiştir. Kutusundan taşan metni YaziTara ("kesik yükseklik/genişlik") ayrıca yakalar.
        static Rect MetinKutu(TextElement te)
        {
            var wb = te.worldBound; var cr = te.contentRect; float sx = te.layout.width > 0 ? wb.width / te.layout.width : 1;
            return Kirp(te, new Rect(wb.xMin + cr.xMin * sx, wb.yMin + cr.yMin * sx, cr.width * sx, cr.height * sx));
        }
        // Atalardaki kaydırma penceresi ve overflow: hidden kutusuyla kırpar (görünmeyen kısım çakışma sayılmaz; r170: kaydırmanın
        // altında kalan çubuk alttaki sabit "Sıradaki maç" düğmesiyle çakışıyor sanılıyordu).
        static Rect Kirp(VisualElement el, Rect r)
        {
            for (var e = el.parent; e != null; e = e.parent)
            {
                var sv = e as ScrollView; Rect k;
                if (sv != null) k = sv.contentViewport.worldBound;
                else if (e.style.overflow.value == Overflow.Hidden) k = e.worldBound;
                else continue;
                float x0 = Mathf.Max(r.xMin, k.xMin), y0 = Mathf.Max(r.yMin, k.yMin), x1 = Mathf.Min(r.xMax, k.xMax), y1 = Mathf.Min(r.yMax, k.yMax);
                r = x1 > x0 && y1 > y0 ? Rect.MinMaxRect(x0, y0, x1, y1) : new Rect(r.x, r.y, 0, 0);
            }
            return r;
        }
        // Katman: metnin en yakın büyük (ekran genişliğinin %80'i) mutlak konumlu atası (alt sayfa, perde, açılır kart). Farklı
        // katmandaki yazılar çakışma sayılmaz: üstteki katman alttakini örter (r169: "Kapat" ↔ arkadaki sayfa başlığı).
        static VisualElement Katman(VisualElement te, float pw)
        {
            for (var e = te.parent; e != null; e = e.parent) if (e.resolvedStyle.position == Position.Absolute && e.worldBound.width > pw * .8f) return e;
            return null;
        }
        void Cakisma(string ad, VisualElement k, float pw, float ph)
        {
            yaziKutu.Clear(); cakGor.Clear();
            k.Query<TextElement>().ForEach(te =>
            {
                if (string.IsNullOrEmpty(te.text) || te.text.Trim().Length == 0 || !Gorunur(te)) return;
                var wb = te.worldBound; if (float.IsNaN(wb.width) || wb.width <= 0 || wb.yMax < 0 || wb.yMin > ph) return;
                if (YatayKaydirmada(te) && (wb.xMin < 0 || wb.xMax > pw)) return;
                var mr = MetinKutu(te); if (mr.width < 1 || mr.height < 1) return;
                yaziKutu.Add(new YK { r = mr, te = te, kat = Katman(te, pw) });
            });
            for (int i = 0; i < yaziKutu.Count; i++)
                for (int j = i + 1; j < yaziKutu.Count; j++)
                {
                    var A = yaziKutu[i]; var B = yaziKutu[j]; if (A.kat != B.kat || AtaMi(A.te, B.te) || AtaMi(B.te, A.te)) continue;
                    float ix = Mathf.Min(A.r.xMax, B.r.xMax) - Mathf.Max(A.r.xMin, B.r.xMin), iy = Mathf.Min(A.r.yMax, B.r.yMax) - Mathf.Max(A.r.yMin, B.r.yMin);
                    if (ix > 2 && iy > 2) CakYaz(ad, "yazı çakışması " + ix.ToString("F0") + "×" + iy.ToString("F0"), A.te.text, B.te.text);
                }
            k.Query<VisualElement>(className: "stat-iz").ForEach(bar =>
            {
                if (!Gorunur(bar)) return; var bb = Kirp(bar, bar.worldBound); if (float.IsNaN(bb.width) || bb.width <= 0 || bb.height <= 0) return;
                foreach (var y in yaziKutu)
                {
                    var r = y.r; var te = y.te; if (AtaMi(bar, te) || Katman(bar, pw) != y.kat) continue;
                    float ix = Mathf.Min(r.xMax, bb.xMax) - Mathf.Max(r.xMin, bb.xMin), iy = Mathf.Min(r.yMax, bb.yMax) - Mathf.Max(r.yMin, bb.yMin);
                    if (ix > 2 && iy > 2) CakYaz(ad, "yazı çubuğun üstünde " + ix.ToString("F0") + "×" + iy.ToString("F0"), te.text, null);
                }
            });
            foreach (var sn in KART_SINIF)
                k.Query<VisualElement>(className: sn).ForEach(kt =>
                {
                    if (!Gorunur(kt) || YatayKaydirmada(kt)) return; var wb = kt.worldBound; if (float.IsNaN(wb.width) || wb.width < pw * .7f || wb.yMax < 0 || wb.yMin > ph) return;
                    float sol = wb.xMin, sag = pw - wb.xMax;
                    if (Mathf.Abs(sol - sag) > 1.5f) CakYaz(ad, "asimetri ." + sn + " sol " + sol.ToString("F0") + " sağ " + sag.ToString("F0"), kt.name ?? sn, null);
                });
            File.WriteAllText(Path.Combine(dir, "yazi_cakisma.txt"), "toplam " + cakismaSay + "\n" + cakisma);
        }
        static bool KelimeBolundu(TextElement te, string m, float w, out float enGenis)
        {
            enGenis = 0;
            // 2026-12-13 (ja/zh): Japonca ve Çincede satır her karakterden kırılabilir; boşluksuz cümle "tek kelime" sayılıp
            // yanlış alarm veriyordu. Kana/Han karakteri kendi başına kelime sayılır. Taşan yükseklik yine "kesik yükseklik"le yakalanır.
            var sb = new System.Text.StringBuilder(m.Length * 2);
            foreach (char c in m) { if ((c >= '\u3040' && c <= '\u30FF') || (c >= '\u3400' && c <= '\u9FFF') || (c >= '\uFF00' && c <= '\uFFEF') || (c >= '\u3000' && c <= '\u303F')) sb.Append(' ').Append(c).Append(' '); else sb.Append(c); }
            foreach (var k in UiKok.SozcukParca(sb.ToString()))   // 2026-12-22: oyun gibi U+200B'de ve tireden sonra da kırar
            {
                float x = te.MeasureTextSize(k, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
                if (x > enGenis) enGenis = x;
            }
            return enGenis > w + 1.5f;
        }
        static readonly char[] TR_HARF = { 'ç', 'ğ', 'ı', 'İ', 'ö', 'ş', 'ü', 'Ç', 'Ğ', 'Ö', 'Ş', 'Ü' };

        // Yakın plan: ana kamerayı bir kareliğine figürün önüne al (HUD'suz, ayrı kamera ile RenderTexture'a).
        IEnumerator Yakin(string ad, Athlete o, bool ben)
        {
            var p = Kit.W(o.x, o.y, 0) + Vector3.up * 1.0f;
            float s = ben ? -1 : 1;   // ben -Z tarafındayım, yüzüm +Z'ye (fileye) bakar; önümden çekmek için fileden bak
            yield return YakinNokta(ad, p, new Vector3(1.2f, .6f, 3.2f * -s));
            yield return YakinNokta(ad + "_arka", p, new Vector3(-.8f, .7f, -3.2f * -s));
        }

        // Oyunun kendi ışığında yakın yüz (Oyna afişi ve Dolap vitrini; kendi ışıkları ve kameralarının katmanı): yüz, burun, kulak ve
        // boyun aynı tende mi. Sprint erkek ve kadın, önden ve 3/4'ten. Afiş ve vitrin ışıkları yalnız kendi figürlerini boyar.
        float mimikRef0;
        IEnumerator OyunIsigiYuz()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null || root.vitrin == null) { rap.AppendLine("oyun ışığı yüz: menü yok"); yield break; }
            string t0 = Ayar.KOZ[Kozmetik.TIP]; bool ant0 = Ayar.antrenman; Ayar.antrenman = true;   // afiş antrenman görüldükten sonra çizilir
            foreach (var tip in new[] { t0, "kadin" })
            {
                string ad = tip == "kadin" ? "kadin" : "erkek";
                Ayar.KOZ[Kozmetik.TIP] = tip; root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(60);
                yield return OyunIsigiCek("oyunisik_oyna_" + ad, root.afis.Ben, root.afis.Kam);
                yield return Cek("oyunisik_oyna_" + ad + "_ekran");
                ui.SekmeAc(Sekme.Soyunma); yield return Bekle(40); var vt = root.vitrin; vt.Odak(Vitrin.TAM); vt.a = 0; vt.v = 0; yield return Bekle(30);
                yield return OyunIsigiCek("oyunisik_dolap_" + ad, vt.Fig, vt.Kam);
                yield return Cek("oyunisik_dolap_" + ad + "_ekran");
            }
            Ayar.antrenman = ant0; Ayar.KOZ[Kozmetik.TIP] = t0; root.GorunumDegisti(); root.ModelDegisti();
        }
        // Kaynak kameranın baktığı yönden (o sahnenin ışığı ve katmanı), başı ve boynu içine alan yakın kare; bir de 35° yandan.
        IEnumerator OyunIsigiCek(string ad, PlayerView pv, Camera kam)
        {
            Vector3 yp; float yr;
            if (pv == null || kam == null || !pv.YuzNokta(out yp, out yr)) { rap.AppendLine("oyun ışığı yüz: figür yok (" + ad + ")"); yield break; }
            var hedef = yp + Vector3.down * yr * .25f; var yon = kam.transform.position - hedef; yon.y = 0; yon = yon.normalized;
            float uz = (mimikRef0 > 0 ? yr / mimikRef0 : 1) * 2.6f;
            yield return YakinNokta(ad + "_on", hedef, (yon + Vector3.up * .08f) * uz, 480, 480, kam);
            yield return YakinNokta(ad + "_35", hedef, (Quaternion.Euler(0, 35, 0) * yon + Vector3.up * .08f) * uz, 480, 480, kam);
        }

        IEnumerator YakinNokta(string ad, Vector3 hedef, Vector3 ofset, int w = 720, int h = 960, Camera kaynak = null)
        {
            yield return new WaitForEndOfFrame();
            var g = new GameObject("yakin_kamera"); var c = g.AddComponent<Camera>(); c.CopyFrom(kaynak != null ? kaynak : root.cam); c.ResetProjectionMatrix(); c.fieldOfView = kaynak != null ? 24 : 40; c.nearClipPlane = .02f;   // ana kamera özel (eksen dışı) matris taşır, 2026-10-26
            if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);   // menü açıkken ana kamera sahneyi çizmez (UiKok maske 0); r416'da yüz/bekleme kareleri boş çıktı
            g.transform.position = hedef + ofset; g.transform.LookAt(hedef);
            var rt = new RenderTexture(w, h, 24); c.targetTexture = rt; c.aspect = (float)w / h; c.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            RenderTexture.active = prev; c.targetTexture = null;
            File.WriteAllBytes(Path.Combine(dir, ad + ".png"), tex.EncodeToPNG());
            Destroy(tex); Destroy(g); rt.Release(); Destroy(rt);
        }

        // Tanı: her figürün renderer'ları (tür, açık mı, shader, render kuyruğu, saydamlık), dünya sınırları, baş yüksekliği.
        // Kadraj ölçümü (2026-10-27, kadraj incelemesi): çizgilerin ekran yüksekliği (piksel, yukarıdan), tekler genişliği, file
        // bandı, oyuncu boyları (model sınırının tepesi − ayak) ve kamera. r15/r22/r27 karşılaştırma tablosu bu satırlardan.
        void Kadraj(string ad)
        {
            var c = root.cam; float H = Screen.height;
            System.Func<Vector3, float> y = p => H - c.WorldToScreenPoint(p).y;
            System.Func<Vector3, float> x = p => c.WorldToScreenPoint(p).x;
            var sb = new StringBuilder("kadraj " + ad + " · " + Screen.width + "x" + Screen.height);
            sb.Append(" · uzakDip " + y(Kit.W(Court.MID, 0, 0)).ToString("F0") + " file " + y(Kit.W(Court.MID, Court.NET, 0)).ToString("F0") + " fileUst " + y(Kit.W(Court.MID, Court.NET, Court.NETP)).ToString("F0"));
            sb.Append(" yakinDip " + y(Kit.W(Court.MID, Court.L, 0)).ToString("F0") + " uzakCiftlerEn " + (x(Kit.W(Court.CW, 0, 0)) - x(Kit.W(0, 0, 0))).ToString("F0") + " yakinTeklerEn " + (x(Kit.W(Court.SR, Court.L, 0)) - x(Kit.W(Court.SL, Court.L, 0))).ToString("F0"));
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None))
            {
                if (pv.Model == null || pv.name.StartsWith("hakem")) continue; float tepe = -1; 
                foreach (var r in pv.Model.GetComponentsInChildren<Renderer>()) if (r.enabled && !(r is TrailRenderer)) tepe = Mathf.Max(tepe, r.bounds.max.y);
                var ayak = pv.transform.position; ayak.y = 0; var bas = ayak; bas.y = tepe;
                sb.Append(" " + pv.name + "Boy " + (y(ayak) - y(bas)).ToString("F0") + "@" + y(ayak).ToString("F0"));
            }
            var e = c.transform.eulerAngles; var m = c.projectionMatrix;
            sb.Append(" · kamera " + c.transform.position.ToString("F2") + " eğim " + e.x.ToString("F1") + " fov " + (2 * Mathf.Atan(1 / m.m11) * Mathf.Rad2Deg).ToString("F1") + " m12 " + m.m12.ToString("F3"));
            rap.AppendLine(sb.ToString()); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }

        void Tani(string mdl)
        {
            rap.AppendLine("=== " + mdl + " · ekran " + Screen.width + "x" + Screen.height + " · " + SystemInfo.graphicsDeviceName);
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None))
            {
                rap.AppendLine("-- " + pv.name + " poz " + pv.transform.position + (pv.Model != null ? " model ölçek " + pv.Model.lossyScale : " MODEL YOK"));
                if (pv.Model == null) continue;
                Bounds b = new Bounds(); bool ilk = true;
                foreach (var r in pv.Model.GetComponentsInChildren<Renderer>(true))
                {
                    var m = r.sharedMaterial; string sh = m == null ? "null" : m.shader == null ? "shader null" : m.shader.name;
                    string ek = m == null ? "" : " q" + m.renderQueue + " renk " + (m.HasProperty("_Color") ? m.color.ToString() : "-") + " mode " + (m.HasProperty("_Mode") ? m.GetFloat("_Mode").ToString() : "-") + " tex " + (m.mainTexture != null ? m.mainTexture.name + " " + m.mainTexture.width : "yok");
                    var smr = r as SkinnedMeshRenderer;
                    rap.AppendLine("   " + r.GetType().Name + " " + r.name + " açık " + r.enabled + "/" + r.gameObject.activeInHierarchy + " " + sh + ek + " sınır " + r.bounds.center + " " + r.bounds.size + (smr != null ? " kemik " + smr.bones.Length + " mesh " + (smr.sharedMesh != null ? smr.sharedMesh.vertexCount.ToString() : "YOK") : ""));
                    if (r.enabled) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
                }
                rap.AppendLine("   toplam sınır " + b.center + " boyut " + b.size + " · ileri " + pv.Model.forward + " yukarı " + pv.Model.up);
            }
        }
    }
}
