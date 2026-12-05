// App Preview kaydı (2026-12-04, yasin: "maç içi dikkat çekici görseller ... sandıktan örnek alıp bir video da hazırla").
// `-bsekran <klasör> -bskip video` ile koşar (unity-ekran.yml, `ekran/video-*` dalı). Apple 2.3.4: önizleme yalnız uygulamanın
// kendi ekran kaydı olabilir. Bulutta cihaz yok, xvfb + yazılım GL birkaç fps verir; gerçek zamanlı kayıt ağır çekim ve
// kare atlamalı olurdu. Bu yüzden oyun sabit adımla ilerletilir: Time.captureDeltaTime = 1/30 ve GameRoot.SabitDt = 1/30,
// her kare çizildikten sonra okunur. Sonuç, oyunun 30 fps'de gerçekten oynadığı kareler; kurgu (başlık, müzik) dışarıda.
// Maç bölümlerini mağaza botu (MagazaTuru.BotAdim) oynar; skor, ralli, smaç ve imza hazırlığı gerçek oyundan gelir.
// Boy 886×1920: App Store 6,9" ve 6,5" önizlemesinin kabul ettiği dikey boy. Kareler JPEG (PNG kare başı ~3 MB, 1000+ kare);
// CI her bölümü ffmpeg ile mp4'e çevirip kareleri siler.
// Dil: her bölüm TR ve EN (maç içi yazılar da çevrilir).
using System.Collections;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        const int VD_W = 886, VD_H = 1920, VD_FPS = 30;

        // 2026-12-05 (yasin: "oyunun en iyi, en eğlenceli, görsel olarak en ilgi çekici hâlleri ... smaç seslerini de koyabiliriz ...
        // en güçlü özelliklerimizi müşteri görebilmeli"). İkinci kurgu:
        //  - Maç bölümleri alçak kamerada (Ayarlar'daki seçenek): oyuncular yayın açısına göre belirgin büyük.
        //  - Ralli tur mekânında (şehir manzaralı arka duvar), üç mekânlık kısa geçit, maç sayısı + zafer kamerası + sevinç + sonuç kartı.
        //  - Oyna afişi (sen VS rakip, kışkırtma düellosu) açılış sahnesi.
        //  - Ses: her bölümün yanına <ad>.olay.txt (kare, olay, tür, isabet, kim). Kurgu, vuruş anlarına oyunun kendi kayıtlarını
        //    (Resources/ses/vurus_*.ogg) koyar. Oyuncunun sesi CI'da kaydedilemiyor (ses aygıtı yok, kare gerçek zamanlı değil).
        public static System.Action<GameEvent> OlayGunluk;
        System.Text.StringBuilder olay; int olayKare;

        // 2026-12-05: bulanıklık alt adımları + yeniden denemelerle tam video turu 55 dk'lık oyuncu sınırına sığmadı (r353: yalnız
        // tr maç bölümleri). `-bssec a+b` (dal `ekran/video-s-a+b`) yalnız adı bu öneklerden biriyle başlayan bölümleri koşar;
        // bölümler ayrı dallarda yan yana çekilir. Verilmezse hepsi. Mağaza turunda önekler iphone_tr, ipad_en gibi.
        static string[] sec;
        static bool Sec(string ad) { if (sec == null) return true; foreach (var s in sec) if (s.Length > 0 && ad.StartsWith(s)) return true; return false; }

        IEnumerator VideoTuru()
        {
            int w0 = Screen.width, h0 = Screen.height;
            Ayar.wins = Mathf.Max(Ayar.wins, 5); Ayar.kosIpucu = true; Ayar.fps = false; Ayar.easy = true; Ayar.reduce = false; Ayar.target = 11;
            Ayar.model = "oyuncak"; Ayar.kamera = "alcak"; root.ModelDegisti(); root.KameraDegisti();
            Guvenli.test = true; Guvenli.ust = 62 * VD_W / 440; Guvenli.alt = 34 * VD_W / 440; Guvenli.sol = 0; Guvenli.sag = 0;
            yield return Boyut(VD_W, VD_H); yield return PerdeBekle();
            Time.captureDeltaTime = 1f / VD_FPS; GameRoot.SabitDt = 1f / VD_FPS;
            OlayGunluk = e => { if (olay != null) olay.AppendLine(olayKare + " " + e.kind + " " + (e.type ?? "-") + " " + (e.quality ?? "-") + " " + (e.who ?? "-") + " " + (e.big ? "buyuk" : "-") + " " + (e.serve ? "servis" : "-")); };
            yield return Bekle(3);
            // captureDeltaTime ölçeksiz zamanı sabitlemiyor (r346: 0,054); menü animasyonları ölçeksiz zaman okur, kayıtta biraz hızlı akar.
            rap.AppendLine("video: dt " + Time.deltaTime.ToString("F4") + " · unscaledDt " + Time.unscaledDeltaTime.ToString("F4") + " · " + Screen.width + "x" + Screen.height);

            // r347: maç içi yazılar da dile bağlı ("SIÇRAYARAK SMAÇ · 303 km/s", "GALİBİYET"); her bölüm iki dilde kaydedilir.
            foreach (var dil in new[] { "tr", "en" })
            {
                Ayar.dil = dil; root.AnaMenu(); yield return Bekle(10); if (root.ui != null) root.ui.Kirlet();
                if (Sec(dil + "_ralli")) yield return VdRalli(dil + "_ralli", 300, 4);
                if (Sec(dil + "_smac")) yield return VdSmac(dil + "_smac", 300);
                if (Sec(dil + "_imza")) yield return VdImza(dil + "_imza", KariyerVeri.Global(1, 5), 180);
                if (Sec(dil + "_mekan")) yield return VdMekan(dil + "_mekan", new[] { 2, 5, 7 }, 50);
                if (Sec(dil + "_zafer")) yield return VdZafer(dil + "_zafer", 480);
                if (Sec(dil + "_oyna")) yield return VdOyna(dil + "_oyna", 120);
                if (Sec(dil + "_kariyer")) yield return VdKariyer(dil + "_kariyer", 105);
                if (Sec(dil + "_karakter")) yield return VdKarakter(dil + "_karakter", 150);
                if (Sec(dil + "_garip")) yield return VdGarip(dil + "_garip", 250);
            }
            OlayGunluk = null; Time.captureDeltaTime = 0; GameRoot.SabitDt = 0; Guvenli.test = false; Ayar.dil = "tr"; Ayar.saha = "salon"; root.SahaDegisti();
            Ayar.kamera = "yayin"; root.KameraDegisti();
            yield return Boyut(w0, h0);
        }

        // Kariyer maçı, t. turun b. basamağı (tur mekânı ve o turun rakibi); MekanKareleri ile aynı kurulum.
        Ilerleme vdEski; bool vdKm;
        void KariyerMaci(int t, int b)
        {
            vdEski = Ayar.ilerleme; vdKm = Ayar.kariyerModu;
            var q = new Ilerleme(); for (int a = 0; a < t; a++) for (int c = 0; c < KariyerVeri.BASAMAK; c++) q.tur[a][c] = 1; for (int c = 0; c < b; c++) q.tur[t][c] = 1; Ayar.ilerleme = q;
            Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(t, b);
            root.StartMatch(false, false, false); botAcik = false;
        }
        void KariyerBitir() { Ayar.ilerleme = vdEski; Ayar.kariyerModu = vdKm; Ayar.kariyerSecim = -1; }

        // Perde (açılış tüy topu / maç geçişi) kalkana dek bekle: r328'de smaç karesi açılış perdesine denk geldi.
        IEnumerator PerdeBekle()
        {
            float t0 = Time.realtimeSinceStartup; var h = root.HudKatman;
            while (h != null && h.PerdeVar && Time.realtimeSinceStartup - t0 < 90) yield return null;
            if (h != null && h.PerdeVar) rap.AppendLine("video: perde 90 sn'de kalkmadı");
        }

        // 2026-12-05 hareket bulanıklığı (yasin: "videodaki fps neden düşük geldi"): kayıtta kopya kare yok (ölçüldü), ama App Store
        // önizlemesi en çok 30 fps ve oyunun kareleri keskin: telefonda 60-120 Hz izlenen oyun 30 keskin karede kesik kesik
        // görünür. Kamera gibi davranılır: maç bölümlerinde her çıkış karesi için oyun 4 alt adım (1/120 sn) çizilir, son 3'ü
        // ortalanır (270° obtüratör). Hızlı top ve raket iz bırakır, göz hareketi akıcı okur; duran HUD yazısı keskin kalır.
        // Menü bölümleri tek adım: menü animasyonları ölçeksiz (gerçek) zaman okur, alt adım onları 4 kat hızlandırırdı.
        const int VD_ALT = 4, VD_KARISIM = 3;
        void AltAdim(int alt) { Time.captureDeltaTime = 1f / (VD_FPS * alt); GameRoot.SabitDt = 1f / (VD_FPS * alt); }

        // Bir bölümün kareleri: her çıkış karesinde (varsa) adım işlevi, kare sonunda okuma. adimF true dönerse bölüm erken biter.
        IEnumerator VdKayit(string ad, int n, System.Func<int, bool> adimF, int alt = 1)
        {
            string d = Path.Combine(dir, "video", ad); if (Directory.Exists(d)) Directory.Delete(d, true);   // yeniden deneme: önceki denemenin kareleri kalmasın
            Directory.CreateDirectory(d); adim = "video " + ad; olay = new System.Text.StringBuilder();
            var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); int i = 0;
            int[] top = alt > 1 ? new int[Screen.width * Screen.height * 3] : null; byte[] cik = alt > 1 ? new byte[Screen.width * Screen.height * 3] : null;
            AltAdim(alt); int kar = Mathf.Min(VD_KARISIM, alt);
            for (; i < n; i++)
            {
                olayKare = i; if (adimF != null && adimF(i)) break;
                for (int k = 0; k < alt; k++)
                {
                    yield return new WaitForEndOfFrame();
                    if (k < alt - kar) continue;
                    RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
                    if (alt == 1) { t.Apply(); break; }
                    var ham = t.GetRawTextureData(); bool ilk = k == alt - kar;
                    if (ilk) for (int j = 0; j < top.Length; j++) top[j] = ham[j]; else for (int j = 0; j < top.Length; j++) top[j] += ham[j];
                }
                if (alt > 1) { for (int j = 0; j < top.Length; j++) cik[j] = (byte)((top[j] + kar / 2) / kar); t.LoadRawTextureData(cik); t.Apply(); }
                File.WriteAllBytes(Path.Combine(d, i.ToString("D4") + ".jpg"), t.EncodeToJPG(95));
            }
            AltAdim(1);
            File.WriteAllText(Path.Combine(dir, "video", ad + ".olay.txt"), olay.ToString()); olay = null;
            Destroy(t); rap.AppendLine("video " + ad + " · " + i + " kare (" + (i / (float)VD_FPS).ToString("F1") + " sn)");
        }

        // Ralli: tur mekânında (t. tur, ilk basamak); ralli 3'e varana dek ileri sarılır (maç başı kartı kayda girmesin), sonra canlı.
        IEnumerator VdRalli(string ad, int n, int t)
        {
            KariyerMaci(t, 0); yield return PerdeBekle(); var M = root.match; M.sc[0] = 6; M.sc[1] = 5;
            yield return IleriSar(m => m.rally >= 3 && m.s != null && !m.s.dead, 60);
            yield return VdKayit(ad, n, i => { BotAdim(M, false); return false; }, VD_ALT);
            rap.AppendLine("video " + ad + " · ralli " + M.rally + " (en uzun " + M.maxRally + ") · skor " + M.sc[0] + "–" + M.sc[1]);
            KariyerBitir(); root.AnaMenu(); yield return Bekle(5);
        }

        // Smaç: Turnuva salonu; ralli 2'ye kadar ileri sarılır, sonra canlı; bot ilk baş üstü topta sıçrayıp smaçlar, ardından 2,5 sn
        // (sayı, sevinç) daha kaydedilir.
        // r348: mağaza botu hiç kaçırmaz, rakip de çoğu topu çevirir; sayı ancak smaçla gelir ve baş üstü top her rallide çıkmaz
        // (TR smaç 11 sn'de gelmedi, zafer 30 sn'de bitmedi). Bölüm kısa tutulur ve olmadıysa yeniden denenir (en çok VD_DENEME).
        const int VD_DENEME = 5; bool vdTamam;
        IEnumerator VdSmac(string ad, int n)
        {
            for (int dn = 1; dn <= VD_DENEME; dn++)
            {
                Ayar.saha = "turnuva"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
                yield return PerdeBekle(); var M = root.match; M.sc[0] = 9; M.sc[1] = 7; M.sonTip = null;
                yield return IleriSar(m => m.rally >= 2 && m.s != null && !m.s.dead, 60);
                int vurus = -1;
                yield return VdKayit(ad, n, i =>
                {
                    if (vurus < 0) { if (BotAdim(M, true)) vurus = i; }
                    else if (M.s == null || M.s.dead) BotAdim(M, false);
                    return (vurus >= 0 && i - vurus > 75) || (vurus < 0 && i > 200);   // 6,7 sn'de smaç yoksa bu deneme bırakılır
                }, VD_ALT);
                rap.AppendLine("video " + ad + " · deneme " + dn + " · " + (vurus >= 0 ? "smaç karesi " + vurus + " (" + M.sonTip + ")" : "SMAÇ OLMADI") + " · skor " + M.sc[0] + "–" + M.sc[1]);
                root.AnaMenu(); yield return Bekle(5);
                if (vurus >= 0) break;
            }
        }

        // İmza: patron basamağı; hazırlık (ışık + poz) başladığı anda kayıt açılır.
        IEnumerator VdImza(string ad, int g, int n)
        {
            var eski = Ayar.ilerleme; var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = 1; for (int b = 0; b < 5; b++) q.tur[1][b] = 1; Ayar.ilerleme = q;
            bool km = Ayar.kariyerModu; Ayar.kariyerModu = true; Ayar.kariyerSecim = g;
            root.StartMatch(false, false, false); botAcik = false;
            yield return PerdeBekle(); var M = root.match; M.sc[0] = 4; M.sc[1] = 3;
            yield return IleriSar(m => m.op.imzaT > 0 && m.op.imzaId != null, 60);
            bool var_ = M.op.imzaT > 0;
            yield return VdKayit(ad + (var_ ? "" : "_yok"), n, i => { BotAdim(M, false); return false; }, VD_ALT);
            rap.AppendLine("video " + ad + " · imza " + (var_ ? M.op.imzaId : "yok"));
            Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1; root.AnaMenu(); yield return Bekle(5);
        }

        // Mekân geçidi: verilen turların ilk maçından kısa canlı ralli kesitleri (her biri ayrı klip: <ad>_<tur>).
        IEnumerator VdMekan(string ad, int[] turlar, int n)
        {
            foreach (int t in turlar)
            {
                if (t >= KariyerVeri.Turlar.Length || !KariyerVeri.Turlar[t].Var) { rap.AppendLine("video " + ad + "_" + (t + 1) + " · tur yok"); continue; }
                KariyerMaci(t, 0); yield return PerdeBekle(); var M = root.match;
                yield return IleriSar(m => m.rally >= 2 && m.s != null && !m.s.dead, 60);
                yield return VdKayit(ad + "_" + (t + 1), n, i => { BotAdim(M, false); return false; }, VD_ALT);
                KariyerBitir(); root.AnaMenu(); yield return Bekle(5);
            }
        }

        // Maç sayısı ve zafer: 10–4'te bot smaçla oynar; maç bitince zafer kamerası, sevinç ve sonuç kartı kaydedilir (maç bittikten
        // sonra 7 sn). Maçın hangi karede bittiği rapora yazılır; kurgu oradan keser.
        IEnumerator VdZafer(string ad, int n)
        {
            for (int dn = 1; dn <= VD_DENEME; dn++)
            {
                Ayar.kariyerModu = false; Ayar.saha = "turnuva"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
                yield return PerdeBekle(); var M = root.match; M.sc[0] = M.target - 1; M.sc[1] = 4;
                // r359/r360: bot rakip her smaçı karşıladı, 5 deneme 55 dk'yı yedi ve maç bitmedi. Rakibin koşu hızı bu sahnede
                // yarıya iner (yorgun rakip): smaç yere düşer, maç sayısı gerçek oyun akışıyla gelir.
                M.stil = M.stil.Clone(); M.stil.hiz *= .45f;
                yield return IleriSar(m => m.rally >= 2 && m.s != null && !m.s.dead, 60);
                int bitti = -1;
                yield return VdKayit(ad, n, i =>
                {
                    if (bitti < 0 && i == 90) M.stil.hiz *= .1f;   // r367/r370: tr koşusunda .45 de yetmedi; 3 sn sonra rakip neredeyse durur
                    if (bitti < 0) { if (M.matchDone && M.sc[0] > M.sc[1]) bitti = i; else BotAdim(M, true); }
                    return (bitti >= 0 && i - bitti > 7 * VD_FPS) || (bitti < 0 && i > 270);   // 9 sn'de maç bitmediyse bu deneme bırakılır
                }, VD_ALT);
                rap.AppendLine("video " + ad + " · deneme " + dn + " · maç bitiş karesi " + bitti + " · skor " + M.sc[0] + "–" + M.sc[1] + " · ekran " + root.ekran);
                root.AnaMenu(); yield return Bekle(10);
                if (bitti >= 0) break;
            }
        }

        // Oyna afişi: sen VS rakip, kışkırtma düellosu (EkranTuru menu_kiskirt karelerinin kurulumu).
        IEnumerator VdOyna(string ad, int n)
        {
            var ui = root.ui; if (ui == null) yield break;
            bool a0 = Ayar.antrenman; Ayar.antrenman = true; ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return PerdeBekle(); yield return Bekle(20);
            yield return VdKayit(ad, n, null);
            Ayar.antrenman = a0;
        }

        IEnumerator VdKariyer(string ad, int n)
        {
            var ui = root.ui; if (ui == null) yield break;
            var eski = Ayar.ilerleme;
            var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = b % 2 == 0 ? 7 : 3; q.tur[1][0] = 7; q.tur[1][1] = 3; q.tur[1][2] = 1; Ayar.ilerleme = q;
            ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); yield return PerdeBekle();
            // Önce tur listesi, 1,2 sn sonra Tur 2 açılır: geçiş animasyonu kayda girer.
            yield return VdKayit(ad, n, i => { if (i == 36) ui.KariyerTurSec(1); return false; });
            Ayar.ilerleme = eski; ui.Kirlet(); ui.KariyerTurSec(-1); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }

        // Karakter: Soyunma › Karakter; her sn bir beden tipi denenir (alınmamış öğe kayda yazılmaz, MgKarakter ile aynı).
        IEnumerator VdKarakter(string ad, int n)
        {
            var ui = root.ui; if (ui == null) yield break;
            ui.SekmeAc(Sekme.Soyunma); ui.SoyunmaSegment(UiKok.SEG_KARAKTER); yield return Bekle(10);
            string kat = Ayar.VaryantGorunur ? Kozmetik.TIP : Kozmetik.SAC;
            if (Ayar.VaryantGorunur) { ui.KategoriGec(UiKok.KAR_TIP); yield return Bekle(5); }
            var l = Kozmetik.Liste(kat);
            yield return VdKayit(ad, n, i => { if (l.Length > 1 && i % VD_FPS == 15) ui.KarakterDene(kat, l[(1 + i / VD_FPS) % l.Length].id); return false; });
            ui.SoyunmaSegment(0); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }

        // Dolap'ta garip görünümler (2026-12-05, yasin: "tüy kazanma anını da koy, o tüylerle skinleri de gez, en garip skinleri de
        // göster"): Soyunma › Karakter'de sayfa sayfa gezilir, her 0,67 sn'de bir "garip" işaretli öğe denenir (karakter.json
        // garip: true). Denemeler birikir: sahne tepeden tırnağa garip bir oyuncuyla biter. Alınmamış öğe kayda yazılmaz.
        static readonly string[][] GARIP = {
            new[] { "s", "" + UiKok.KAR_SAPKA }, new[] { Kozmetik.SAPKA, "balkabagi" }, new[] { Kozmetik.SAPKA, "dondurma" }, new[] { Kozmetik.SAPKA, "ordek" },
            new[] { "s", "" + UiKok.KAR_TEN }, new[] { Kozmetik.YUZ, "dalgic" }, new[] { Kozmetik.YUZ, "krema_biyik" },
            new[] { "s", "" + UiKok.KAR_SIRT }, new[] { Kozmetik.SIRT, "supurge" }, new[] { Kozmetik.BEL, "tutu" }, new[] { Kozmetik.KOL, "pizza" },
            new[] { "s", "" + UiKok.KAR_AYK }, new[] { Kozmetik.AYAK, "dinozor" }, new[] { Kozmetik.AYAK, "ordek_terlik" } };
        void GaripAdim(UiKok ui, ref int g)
        {
            if (g >= GARIP.Length) return;
            if (GARIP[g][0] == "s") { ui.KategoriGec(int.Parse(GARIP[g][1])); g++; if (g >= GARIP.Length) return; }
            ui.KarakterDene(GARIP[g][0], GARIP[g][1]); g++;
        }
        IEnumerator VdGarip(string ad, int n)
        {
            var ui = root.ui; if (ui == null) yield break;
            ui.SekmeAc(Sekme.Soyunma); ui.SoyunmaSegment(UiKok.SEG_KARAKTER); yield return Bekle(10);
            int g = 0;
            yield return VdKayit(ad, n, i => { if (i % 20 == 8) GaripAdim(ui, ref g); if (i == n - 45 && root.vitrin != null) root.vitrin.Odak(Vitrin.TAM); /* son 1,5 sn tüm boy: hepsi bir arada */ return false; });
            rap.AppendLine("video " + ad + " · " + g + "/" + GARIP.Length + " adım");
            ui.SoyunmaSegment(0); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }
    }
}
