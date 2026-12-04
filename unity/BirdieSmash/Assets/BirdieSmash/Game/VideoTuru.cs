// App Preview kaydı (2026-12-04, yasin: "maç içi dikkat çekici görseller ... sandıktan örnek alıp bir video da hazırla").
// `-bsekran <klasör> -bskip video` ile koşar (unity-ekran.yml, `ekran/video-*` dalı). Apple 2.3.4: önizleme yalnız uygulamanın
// kendi ekran kaydı olabilir. Bulutta cihaz yok, xvfb + yazılım GL birkaç fps verir; gerçek zamanlı kayıt ağır çekim ve
// kare atlamalı olurdu. Bu yüzden oyun sabit adımla ilerletilir: Time.captureDeltaTime = 1/30 ve GameRoot.SabitDt = 1/30,
// her kare çizildikten sonra okunur. Sonuç, oyunun 30 fps'de gerçekten oynadığı kareler; kurgu (başlık, müzik) dışarıda.
// Maç bölümlerini mağaza botu (MagazaTuru.BotAdim) oynar; skor, ralli, smaç ve imza hazırlığı gerçek oyundan gelir.
// Boy 886×1920: App Store 6,9" ve 6,5" önizlemesinin kabul ettiği dikey boy. Kareler JPEG (PNG kare başı ~3 MB, 1000+ kare);
// CI her bölümü ffmpeg ile mp4'e çevirip kareleri siler.
// Dil: maç bölümleri yalnız TR (HUD'da metin az, kurgu iki dilde aynı görüntüyü kullanır); menü bölümleri TR ve EN.
using System.Collections;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        const int VD_W = 886, VD_H = 1920, VD_FPS = 30;

        IEnumerator VideoTuru()
        {
            int w0 = Screen.width, h0 = Screen.height;
            Ayar.wins = Mathf.Max(Ayar.wins, 5); Ayar.kosIpucu = true; Ayar.fps = false; Ayar.easy = true; Ayar.reduce = false; Ayar.target = 11;
            Ayar.model = "oyuncak"; Ayar.kamera = "yayin"; root.ModelDegisti(); root.KameraDegisti();
            Guvenli.test = true; Guvenli.ust = 62 * VD_W / 440; Guvenli.alt = 34 * VD_W / 440; Guvenli.sol = 0; Guvenli.sag = 0;
            yield return Boyut(VD_W, VD_H); yield return PerdeBekle();
            Time.captureDeltaTime = 1f / VD_FPS; GameRoot.SabitDt = 1f / VD_FPS;
            yield return Bekle(3);
            // captureDeltaTime'ın ölçeksiz zamana etkisi belgede yazmıyor; menü animasyonları unscaledDeltaTime okur. Rapora yazılır.
            rap.AppendLine("video: dt " + Time.deltaTime.ToString("F4") + " · unscaledDt " + Time.unscaledDeltaTime.ToString("F4") + " · " + Screen.width + "x" + Screen.height);

            Ayar.dil = "tr"; if (root.ui != null) root.ui.Kirlet();
            yield return VdRalli("tr_ralli", 300);
            // Smaç alçak kamerada (oyuncunun Ayarlar'dan seçebildiği kamera): ralli geniş, smaç yakın; kurguda çeşitlilik.
            Ayar.kamera = "alcak"; root.KameraDegisti(); yield return VdSmac("tr_smac", 330); Ayar.kamera = "yayin"; root.KameraDegisti();
            Ayar.saha = "turnuva"; root.SahaDegisti();
            yield return VdImza("tr_imza", KariyerVeri.Global(1, 5), 180);
            foreach (var dil in new[] { "tr", "en" })
            {
                Ayar.dil = dil; root.AnaMenu(); yield return Bekle(10); if (root.ui != null) root.ui.Kirlet();
                yield return VdKayit(dil + "_oyna", 75, null);
                yield return VdKariyer(dil + "_kariyer", 105);
                yield return VdKarakter(dil + "_karakter", 150);
            }
            Time.captureDeltaTime = 0; GameRoot.SabitDt = 0; Guvenli.test = false; Ayar.dil = "tr"; Ayar.saha = "salon"; root.SahaDegisti();
            yield return Boyut(w0, h0);
        }

        // Perde (açılış tüy topu / maç geçişi) kalkana dek bekle: r328'de smaç karesi açılış perdesine denk geldi.
        IEnumerator PerdeBekle()
        {
            float t0 = Time.realtimeSinceStartup; var h = root.HudKatman;
            while (h != null && h.PerdeVar && Time.realtimeSinceStartup - t0 < 90) yield return null;
            if (h != null && h.PerdeVar) rap.AppendLine("video: perde 90 sn'de kalkmadı");
        }

        // Bir bölümün kareleri: her karede (varsa) adım işlevi, kare sonunda okuma. adim true dönerse bölüm erken biter.
        IEnumerator VdKayit(string ad, int n, System.Func<int, bool> adimF)
        {
            string d = Path.Combine(dir, "video", ad); Directory.CreateDirectory(d); adim = "video " + ad;
            var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); int i = 0;
            for (; i < n; i++)
            {
                if (adimF != null && adimF(i)) break;
                yield return new WaitForEndOfFrame();
                RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply();
                File.WriteAllBytes(Path.Combine(d, i.ToString("D4") + ".jpg"), t.EncodeToJPG(95));
            }
            Destroy(t); rap.AppendLine("video " + ad + " · " + i + " kare (" + (i / (float)VD_FPS).ToString("F1") + " sn)");
        }

        // Ralli: Turnuva salonu; ralli 3'e varana dek ileri sarılır (maç başı kartı ve servis beklemesi kayda girmesin), sonra canlı.
        IEnumerator VdRalli(string ad, int n)
        {
            Ayar.saha = "turnuva"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
            yield return PerdeBekle(); var M = root.match; M.sc[0] = 6; M.sc[1] = 5;
            yield return IleriSar(m => m.rally >= 3 && m.s != null && !m.s.dead, 60);
            yield return VdKayit(ad, n, i => { BotAdim(M, false); return false; });
            rap.AppendLine("video " + ad + " · ralli " + M.rally + " (en uzun " + M.maxRally + ") · skor " + M.sc[0] + "–" + M.sc[1]);
        }

        // Smaç: ralli 2'ye kadar ileri sarılır, sonra canlı; bot ilk baş üstü topta sıçrayıp smaçlar, sayı sevinci 2 sn daha kaydedilir.
        IEnumerator VdSmac(string ad, int n)
        {
            root.AnaMenu(); yield return Bekle(5);
            Ayar.saha = "turnuva"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
            yield return PerdeBekle(); var M = root.match; M.sc[0] = 9; M.sc[1] = 7; M.sonTip = null;
            yield return IleriSar(m => m.rally >= 2 && m.s != null && !m.s.dead, 60);
            int vurus = -1;
            yield return VdKayit(ad, n, i =>
            {
                if (vurus < 0) { if (BotAdim(M, true)) vurus = i; }
                else if (M.s == null || M.s.dead) BotAdim(M, false);
                return vurus >= 0 && i - vurus > 2 * VD_FPS;
            });
            rap.AppendLine("video " + ad + " · " + (vurus >= 0 ? "smaç karesi " + vurus + " (" + M.sonTip + ")" : "SMAÇ OLMADI") + " · skor " + M.sc[0] + "–" + M.sc[1]);
        }

        // İmza: patron basamağı; imza hazırlığı başlayınca 1 sn geri gidilemediği için hazırlık başladığı anda kayıt açılır.
        IEnumerator VdImza(string ad, int g, int n)
        {
            root.AnaMenu(); yield return Bekle(5);
            var eski = Ayar.ilerleme; var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = 1; for (int b = 0; b < 5; b++) q.tur[1][b] = 1; Ayar.ilerleme = q;
            bool km = Ayar.kariyerModu; Ayar.kariyerModu = true; Ayar.kariyerSecim = g;
            root.StartMatch(false, false, false); botAcik = false;
            yield return PerdeBekle(); var M = root.match; M.sc[0] = 4; M.sc[1] = 3;
            yield return IleriSar(m => m.op.imzaT > 0 && m.op.imzaId != null, 60);
            bool var_ = M.op.imzaT > 0;
            yield return VdKayit(ad + (var_ ? "" : "_yok"), n, i => { BotAdim(M, false); return false; });
            rap.AppendLine("video " + ad + " · imza " + (var_ ? M.op.imzaId : "yok"));
            Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1;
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
    }
}
