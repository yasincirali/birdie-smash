// Ekran turu: paketten gelen Tüy yalnız görünüm içindir (2026-12-31, üç oyunun manifestosu). `ekran/kisa-paket-*` → `-bskip paket`.
//   · Cüzdanda 4.040 Tüy, 4.000'i paketten: dükkân (paketlerin üstündeki cümle, ekipman hedefi), raket yuvası (kademe ve model
//     düğmeleri), Dolap'ta kozmetik. Yanında aynı bakiyenin hepsi kazanılmış hâli: ekipman eskisi gibi alınır.
//   · On üç boy Türkçe; 320×568 ve 390×844'te dokuz dil ve ×2 yazı. Her karede UiKok.TasmaDenetimi; sonda özet.
// Örnek durum kaydedilmez: ekonomi ve hedef turun sonunda eski hâline döner.
using System.Collections;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator PkCek(UiKok ui, string on, int satin)
        {
            var g = Ayar.gear; g.eko.tuy = 4040; g.eko.satin = satin; Ayar.HedefYaz("raket", "agir"); ui.Kirlet(); ui.SekmeAc(Sekme.Atolye); yield return Bekle(10);
            ui.YuvaAc("raket"); yield return Bekle(25); yield return RyCek(ui, on + "yuva"); ui.Geri(); yield return Bekle(8);
            ui.DukkanAc(); yield return Bekle(25); yield return RyCek(ui, on + "dukkan"); ui.Geri(); yield return Bekle(8);
        }
        IEnumerator PaketTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("paket: menü yok"); yield break; }
            var g = Ayar.gear; int tuy0 = g.eko.tuy, sat0 = g.eko.satin, xp0 = g.eko.xp, yw = Screen.width, yh = Screen.height; string d0 = Ayar.dil, hd0 = PlayerPrefs.GetString(Hedef.ANAHTAR, "");
            Ayar.antrenman = true; Ayar.dil = "tr"; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; g.eko.xp = 300; for (int L_ = 1; L_ < 12; L_++) g.eko.xp += Gear.SvEsik(L_);
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); string on = "pk_" + RB_AD[i] + "_"; Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i];
                yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) { rap.AppendLine(on + " BOY TUTMADI " + Screen.width + "x" + Screen.height); continue; }
                Ayar.dil = "tr"; yield return PkCek(ui, on, 4000); if (RB_AD[i] == "390x844") yield return PkCek(ui, on + "kazanilmis_", 0);
                if (RB_AD[i] != "320x568" && RB_AD[i] != "390x844") continue;
                foreach (var dl in new[] { "en", "id", "ms", "da", "ja", "ko", "zh", "th" }) { Ayar.dil = dl; yield return PkCek(ui, on + dl + "_", 4000); }
                foreach (var dl in new[] { "tr", "en" }) { Ayar.dil = dl; Ayar.yaziTest = 2; yield return PkCek(ui, on + dl + "_x2_", 4000); Ayar.yaziTest = 0; } Ayar.dil = "tr";
            }
            rap.AppendLine("paket özet · " + ryKare + " kare · " + rySorun + " sorun" + (rySorun > 0 ? " ·" + rySorunlu : ""));
            Guvenli.test = false; g.eko.tuy = tuy0; g.eko.satin = sat0; g.eko.xp = xp0; Ayar.dil = d0; PlayerPrefs.SetString(Hedef.ANAHTAR, hd0); yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
