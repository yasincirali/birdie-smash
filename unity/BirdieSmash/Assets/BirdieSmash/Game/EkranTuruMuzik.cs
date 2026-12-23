// Ekran turu: menü müziği (2026-12-22, yasin "daha profesyonel bişey koyalım", Touch of Funk). `ekran/kisa-muzik-*` dalı → `-bskip muzik`.
// CI'da ses kartı yok, kulakla da duyulmaz: müzik kaynağının hâli ölçülür (klip, düzey, çalıyor mu, konum) ve rapora TAMAM/HATA yazılır.
//   · Ayarlar: Normal, Az, Kapalı, Ses kapalı. · Maça girişte sönme süresi, maçta sessizlik, menüye dönünce kaldığı yerden sürme.
//   · Döngü: son saniyeye sarılır, başa dönüşte çalmaya devam. · Kaynak dışarıdan durursa (arama, kulaklık) kaldığı yerden sürme.
//   · Odak kaybı ve dönüşü. · Lisanslar sayfasında atıf (kare).
using System.Collections;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator MuzikTuru()
        {
            int hata = 0; System.Action<string, bool, string> yaz = (ad, tamam, ek) => { if (!tamam) hata++; rap.AppendLine("muzik " + (tamam ? "TAMAM" : "HATA") + " · " + ad + " · " + ek); };
            float t0 = Time.realtimeSinceStartup; while ((root.sfx == null || root.sfx.MuzikKaynagi == null) && Time.realtimeSinceStartup - t0 < 30) yield return null;
            var m = root.sfx != null ? root.sfx.MuzikKaynagi : null; if (m == null) { yaz("yükleme", false, "30 sn'de kaynak yok"); yield break; }
            var c = m.clip; yaz("klip", c.length > 141 && c.length < 143.5f && c.channels == 2 && c.frequency == 44100 && c.loadType == AudioClipLoadType.Streaming && m.loop, c.length.ToString("0.00") + " sn, " + c.frequency + " Hz, " + c.channels + " kanal, " + c.loadType + ", döngü " + m.loop);
            PaketOku(yaz, c.length);
            bool mz0 = Ayar.muzik, az0 = Ayar.muzikAz, ses0 = Ayar.ses; Ayar.antrenman = true; root.ui.SekmeAc(Sekme.Oyna);

            // Açılış perdesi kapalıyken müzik çalmaz (tasarım böyle). Yazılım çiziminde perde 20-40 sn kapalı kalıyor: r603 ve r611'de ilk
            // ölçümler perdenin altında kaldı, "Normal" ve "Az" boş yere HATA verdi.
            Ayar.ses = true; Ayar.muzik = true; Ayar.muzikAz = false; float tp = Time.realtimeSinceStartup; bool perdedeSustu = true;
            while (!root.sfx.menude() && Time.realtimeSinceStartup - tp < 90) { if (m.isPlaying) perdedeSustu = false; yield return null; }
            yaz("açılış perdesi", root.sfx.menude() && perdedeSustu, "perde " + (Time.realtimeSinceStartup - tp).ToString("0.0") + " sn sonra kalktı, altında müzik " + (perdedeSustu ? "yok" : "çaldı")); yield return Sure(6); int p0 = m.timeSamples; yield return Sure(1); int p1 = m.timeSamples;
            yaz("Normal", m.isPlaying && Yakin(m.volume, .3f) && p1 != p0, "düzey " + m.volume.ToString("0.000") + ", 1 sn'de " + ((p1 - p0) / 44100f).ToString("0.00") + " sn ilerledi");
            Ayar.muzikAz = true; yield return Sure(5); yaz("Az", m.isPlaying && Yakin(m.volume, .135f), "düzey " + m.volume.ToString("0.000"));
            Ayar.muzik = false; yield return Sure(4); yaz("Kapalı", !m.isPlaying && m.volume < .003f, "düzey " + m.volume.ToString("0.000") + ", çalıyor " + m.isPlaying);
            Ayar.muzik = true; Ayar.muzikAz = false; yield return Sure(5); yaz("yeniden Normal", m.isPlaying && Yakin(m.volume, .3f), "düzey " + m.volume.ToString("0.000"));
            Ayar.ses = false; yield return Sure(4); yaz("Ses kapalı", !m.isPlaying && m.volume < .003f, "düzey " + m.volume.ToString("0.000")); Ayar.ses = true; yield return Sure(5);

            // maça giriş: perde kapanırken söner; maçta susar; dönüşte kaldığı yerden
            int once = m.timeSamples; float tm = Time.realtimeSinceStartup, yari = -1, bitis = -1; root.StartMatch(false, false, false); botAcik = false;
            while (Time.realtimeSinceStartup - tm < 8) { float g = Time.realtimeSinceStartup - tm; if (yari < 0 && m.volume < .15f) yari = g; if (bitis < 0 && !m.isPlaying) bitis = g; yield return null; }
            int durdu = m.timeSamples; yaz("maça giriş", yari > 0 && bitis > 0 && bitis < 5 && m.volume < .003f, "yarıya " + yari.ToString("0.00") + " sn, sustu " + bitis.ToString("0.00") + " sn"); yield return Cek("muzik_macta");
            root.AnaMenu(); float ta = Time.realtimeSinceStartup; while (!m.isPlaying && Time.realtimeSinceStartup - ta < 10) yield return null; int don = m.timeSamples; yield return Sure(5);
            yaz("menüye dönüş", m.isPlaying && Yakin(m.volume, .3f) && Mathf.Abs(don - durdu) < 44100, "durduğu yer " + (durdu / 44100f).ToString("0.00") + ", başladığı yer " + (don / 44100f).ToString("0.00") + ", maç öncesi " + (once / 44100f).ToString("0.00"));

            // döngü dikişi
            m.timeSamples = c.samples - 44100; yield return Sure(3); yaz("başa sarma", m.isPlaying && m.timeSamples < 44100 * 5, "3 sn sonra konum " + (m.timeSamples / 44100f).ToString("0.00") + " sn");
            // ses motoru kaynağı durdurursa
            int k0 = m.timeSamples; m.Stop(); yield return Sure(1); yaz("durdurulunca sürme", m.isPlaying && m.timeSamples >= k0 - 4410 && m.timeSamples < k0 + 44100 * 3, "önce " + (k0 / 44100f).ToString("0.00") + ", sonra " + (m.timeSamples / 44100f).ToString("0.00"));
            // arka plan: dinleyici durur, odak gider ve gelir
            root.sfx.SendMessage("OnApplicationFocus", false, SendMessageOptions.DontRequireReceiver); AudioListener.pause = true; yield return Sure(2); int a0 = m.timeSamples; yield return Sure(1); int a1 = m.timeSamples;
            AudioListener.pause = false; root.sfx.SendMessage("OnApplicationFocus", true, SendMessageOptions.DontRequireReceiver); yield return Sure(4);
            yaz("arka plan ve dönüş", m.isPlaying && Yakin(m.volume, .3f) && m.timeSamples != a1, "arkada " + ((a1 - a0) / 44100f).ToString("0.00") + " sn ilerledi, dönüşte konum " + (m.timeSamples / 44100f).ToString("0.00") + ", düzey " + m.volume.ToString("0.000"));

            var lt = Resources.Load<TextAsset>("lisanslar"); yaz("atıf metni", lt != null && lt.text.Contains("Touch of Funk") && lt.text.Contains("CC BY 4.0"), "Resources/lisanslar.txt");
            foreach (var dl in new[] { "tr", "en" }) { Ayar.dil = dl; root.ui.Kirlet(); root.ui.LisansAc(); yield return Bekle(30); yield return Cek("muzik_lisans_" + dl); root.ui.Geri(); root.ui.Geri(); yield return Bekle(10); }
            // yasin 2026-12-23: "tüm boyutlardaki telefonlarda düzgün gözükmeli": Lisanslar 13 boyda (aksam/TUR.md listesi), güvenli alan
            // taklidiyle; her karede TasmaDenetimi. En dar ekranda İngilizce de çekilir.
            var boylar = new[] {
                new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
                new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
                new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
                new Vector4(1024, 1366, 24, 20) };
            int lBoy = 0, lSorun = 0, lDar = 0;   // 320 pt: bütün uygulama ×0,85 küçülür, sekme çubuğu ve gövde yazısı 11 pt altına iner (her sayfada aynı); ayrı sayılır
            foreach (var b in boylar)
            {
                int w = (int)b.x, h = (int)b.y; Guvenli.test = true; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.sol = 0; Guvenli.sag = 0;
                yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) { rap.AppendLine("muzik lisans " + w + "x" + h + ": pencere istenen boyda açılmadı"); continue; }
                lBoy++;
                foreach (var dl in w == 320 ? new[] { "tr", "en" } : new[] { "tr" })
                {
                    Ayar.dil = dl; root.ui.Kirlet(); root.ui.LisansAc(); yield return Bekle(20); string ad = "muzik_lisans_" + w + "x" + h + (dl == "tr" ? "" : "_" + dl); yield return Cek(ad);
                    int n; rap.AppendLine(root.ui.TasmaDenetimi(ad, out n)); if (w >= 375) lSorun += n; else lDar += n; root.ui.Geri(); root.ui.Geri(); yield return Bekle(5);
                }
            }
            Guvenli.test = false; yaz("Lisanslar boyları", lBoy == boylar.Length && lSorun == 0, lBoy + "/" + boylar.Length + " boy, 375 pt ve üstünde " + lSorun + " sorun, 320 pt'de " + lDar);
            yield return Boyut(390, 845);
            Ayar.dil = "tr"; Ayar.muzik = mz0; Ayar.muzikAz = az0; Ayar.ses = ses0; rap.AppendLine("muzik toplam hata " + hata);
        }
        // Paketteki gerçek ses verisi: .resource dosyalarındaki FSB5 başlıkları (mod 15 = Vorbis). İçe aktarmanın kaliteyi düşürmediğinin kanıtı.
        void PaketOku(System.Action<string, bool, string> yaz, float sn)
        {
            long enB = 0; uint mod = 0; string ad = "-";
            foreach (var f in Directory.GetFiles(Application.dataPath, "*.resource", SearchOption.AllDirectories))
            {
                var b = File.ReadAllBytes(f);
                for (int i = 0; i + 60 < b.Length; i++)
                {
                    if (b[i] != 'F' || b[i + 1] != 'S' || b[i + 2] != 'B' || b[i + 3] != '5') continue;
                    long veri = System.BitConverter.ToUInt32(b, i + 20); if (veri > enB && i + veri <= b.Length) { enB = veri; mod = System.BitConverter.ToUInt32(b, i + 24); ad = Path.GetFileName(f); }
                }
            }
            float kbit = enB * 8f / sn / 1000; yaz("paketteki bit hızı", mod == 15 && kbit > 256 && kbit < 420, kbit.ToString("0") + " kbit/sn, " + (enB / 1e6f).ToString("0.00") + " MB, mod " + mod + ", " + ad);
        }
        static bool Yakin(float a, float b) { return Mathf.Abs(a - b) < .01f; }
        IEnumerator Sure(float sn) { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < sn) yield return null; }
    }
}
