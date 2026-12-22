// Ekran turu: menü müziği (2026-12-22, yasin "daha profesyonel bişey koyalım", Touch of Funk). `ekran/kisa-muzik-*` dalı → `-bskip muzik`.
// CI'da ses kartı yok, kulakla da duyulmaz: müzik kaynağının hâli ölçülür (klip, düzey, çalıyor mu, konum) ve rapora TAMAM/HATA yazılır.
//   · Ayarlar: Normal, Az, Kapalı, Ses kapalı. · Maça girişte sönme süresi, maçta sessizlik, menüye dönünce kaldığı yerden sürme.
//   · Döngü: son saniyeye sarılır, başa dönüşte çalmaya devam. · Kaynak dışarıdan durursa (arama, kulaklık) kaldığı yerden sürme.
//   · Odak kaybı ve dönüşü. · Lisanslar sayfasında atıf (kare).
using System.Collections;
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
            var c = m.clip; yaz("klip", c.length > 141 && c.length < 143.5f && c.channels == 2 && c.frequency == 44100 && c.loadType == AudioClipLoadType.CompressedInMemory && m.loop, c.length.ToString("0.00") + " sn, " + c.frequency + " Hz, " + c.channels + " kanal, " + c.loadType + ", döngü " + m.loop);
            bool mz0 = Ayar.muzik, az0 = Ayar.muzikAz, ses0 = Ayar.ses; Ayar.antrenman = true; root.ui.SekmeAc(Sekme.Oyna);

            Ayar.ses = true; Ayar.muzik = true; Ayar.muzikAz = false; yield return Sure(6); int p0 = m.timeSamples; yield return Sure(1); int p1 = m.timeSamples;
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
            Ayar.dil = "tr"; Ayar.muzik = mz0; Ayar.muzikAz = az0; Ayar.ses = ses0; rap.AppendLine("muzik toplam hata " + hata);
        }
        static bool Yakin(float a, float b) { return Mathf.Abs(a - b) < .01f; }
        IEnumerator Sure(float sn) { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < sn) yield return null; }
    }
}
