// Ekran turu: günlük ödüller üç güne kadar bekler (2026-12-31, üç oyunun manifestosu; Core/Gunluk.BIRIK).
// `ekran/kisa-birikim-*` → `-bskip birikim`. Oyuncu dört gündür girmemiş: Oyna'da bekleyen hediye (+90), Diğer modlar ve
// Günün maçı sayfasında bekleyen maç. Yanında her gün giren oyuncu (tek hediye, bugünkü maç): eskisiyle aynı görünmeli.
//   · On üç boy Türkçe; 320×568 ve 390×844'te dokuz dil ve ×2 yazı. Her karede UiKok.TasmaDenetimi; sonda özet.
// Örnek durum kaydedilmez: ilerleme, dil ve hediye kaydı turun sonunda eski hâline döner.
using System.Collections;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator BrCek(UiKok ui, string on, bool donen)
        {
            var z = System.DateTime.Now; var p = new Ilerleme(); p.Ad = "Yasin"; for (int i = 0; i < 12; i++) p.MacSay(3);
            p.GunlukKazan(Gunluk.Tarih(z.AddDays(donen ? -4 : -1))); if (donen) p.GunlukKazan(Gunluk.Tarih(z)); Ayar.ilerleme = p;
            var d = new OdulluReklam.Durum(); OdulluReklam.HediyeAl(d, OdulluReklam.Gun(z.AddDays(donen ? -4 : -1))); PlayerPrefs.SetString(OdulluReklam.ANAHTAR, d.Yaz());
            ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); yield return RyCek(ui, on + "oyna"); RyDibe(ui); yield return Bekle(5); yield return RyCek(ui, on + "hediye");
            ui.DigerModlarAc(); yield return Bekle(25); yield return RyCek(ui, on + "diger"); ui.Geri(); yield return Bekle(8);
            ui.GunlukAc(); yield return Bekle(25); yield return RyCek(ui, on + "gunun_maci"); ui.Geri(); yield return Bekle(8);
        }
        IEnumerator BirikimTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("birikim: menü yok"); yield break; }
            int yw = Screen.width, yh = Screen.height; string d0 = Ayar.dil, rek0 = PlayerPrefs.GetString(OdulluReklam.ANAHTAR, ""); var p0 = Ayar.ilerleme; int w0 = Ayar.wins;
            Ayar.antrenman = true; Ayar.dil = "tr"; Ayar.wins = 10; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); string on = "br_" + RB_AD[i] + "_"; Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i];
                yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) { rap.AppendLine(on + " BOY TUTMADI " + Screen.width + "x" + Screen.height); continue; }
                Ayar.dil = "tr"; yield return BrCek(ui, on, true); if (RB_AD[i] == "390x844") yield return BrCek(ui, on + "hergun_", false);
                if (RB_AD[i] != "320x568" && RB_AD[i] != "390x844") continue;
                foreach (var dl in new[] { "en", "id", "ms", "da", "ja", "ko", "zh", "th" }) { Ayar.dil = dl; yield return BrCek(ui, on + dl + "_", true); }
                foreach (var dl in new[] { "tr", "en" }) { Ayar.dil = dl; Ayar.yaziTest = 2; yield return BrCek(ui, on + dl + "_x2_", true); Ayar.yaziTest = 0; } Ayar.dil = "tr";
            }
            rap.AppendLine("birikim özet · " + ryKare + " kare · " + rySorun + " sorun" + (rySorun > 0 ? " ·" + rySorunlu : ""));
            Guvenli.test = false; Ayar.dil = d0; Ayar.ilerleme = p0; Ayar.wins = w0; PlayerPrefs.SetString(OdulluReklam.ANAHTAR, rek0); yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
