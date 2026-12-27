// Ekran turu: Dolap'ta seçili yuva (2026-12-27). `ekran/kisa-yuva-*` → `-bskip yuva`.
//   · Her kategori sırayla seçili × on üç boy (yuvaların görünmediği kısa ve geniş ekranda aynı seçim çip şeridinde), denenen ve seçili yuva, ×2 yazı,
//     iki uzun dil. "eski": yalnız kareyi karşılaştırmak için 27 Aralık öncesinin saydam sarı zemini.
//   · Denetim: UiKok.TasmaDenetimi; seçili yuvanın zemini saydam değil, ✓ rozeti var. Sonda "yuva özet · N kare · M sorun".
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Dönüş: "" iyi. Görünmeyen yuva (kısa/geniş ekran) sayılmaz.
        public string TaniYuva(int i, bool eski)
        {
            VisualElement d; if (!yuvaEl.TryGetValue(i, out d) || d.panel == null || d.worldBound.width < 2) return "yuva görünmüyor (çip şeridi)";
            var y = d.Q<Label>(className: "dolap-yuva-yazi");
            if (eski) { d.style.backgroundColor = new Color(1, .788f, .235f, .22f); if (y != null) y.style.color = Color.white; return ""; }
            d.style.backgroundColor = StyleKeyword.Null; if (y != null) y.style.color = StyleKeyword.Null;
            string s = ""; if (d.resolvedStyle.backgroundColor.a < .95f) s += " ZEMİN SAYDAM " + d.resolvedStyle.backgroundColor.a.ToString("F2"); if (d.Q(className: "dolap-yuva-tik") == null) s += " ROZET YOK";
            foreach (var kv in yuvaEl) if (kv.Key != i && kv.Value.ClassListContains("dolap-yuva--secili")) s += " İKİ SEÇİLİ"; return s;
        }
    }

    public partial class EkranTuru
    {
        int yvKare, yvSorun;
        IEnumerator YvCek(UiKok ui, string ad, int kat, bool eski = false)
        {
            string s = ui.TaniYuva(kat, eski); yield return Bekle(12); if (!eski) s = ui.TaniYuva(kat, false); yield return Cek(ad); int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n) + " · yuva" + (s == "" ? " iyi" : " " + s)); yvKare++; if (!eski && (n > 0 || s.IndexOf("SAYDAM") >= 0 || s.IndexOf("YOK") >= 0 || s.IndexOf("İKİ") >= 0)) yvSorun++;
            if (eski) { ui.TaniYuva(kat, false); yield return Bekle(2); }
        }
        IEnumerator YuvaTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("yuva: menü yok"); yield break; }
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            string d0 = Ayar.dil; int yw = Screen.width, yh = Screen.height; bool an0 = Ayar.antrenman; Ayar.antrenman = true; Ayar.dil = "tr"; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); string on = "yv_" + RB_AD[i] + "_"; Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) { rap.AppendLine(on + " pencere istenen boyda açılmadı, atlandı"); yvSorun++; continue; }
                Ayar.dil = "tr"; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20);
                foreach (int k in UiKok.KarSayfalar()) { ui.KarakterAc(k); yield return YvCek(ui, on + k, k); }
                ui.KarakterAc(UiKok.KAR_KIYAFET); yield return YvCek(ui, on + "eski", UiKok.KAR_KIYAFET, true);
                ui.KarakterAc(UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, "kep"); yield return Bekle(20); yield return YvCek(ui, on + "deneme", UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, null);
                if (i != 3 && i != 7) continue;
                Ayar.yaziTest = 2; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return YvCek(ui, on + "x2", UiKok.KAR_KIYAFET); Ayar.yaziTest = 0;
                foreach (var dl in new[] { "ms", "ja" }) { Ayar.dil = dl; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); foreach (int k in new[] { UiKok.KAR_KIYAFET, UiKok.KAR_AYK, UiKok.KAR_SEVINC }) { ui.KarakterAc(k); yield return YvCek(ui, on + k + "_" + dl, k); } }
            }
            Ayar.dil = d0; Ayar.antrenman = an0; Ayar.yaziTest = 0; Guvenli.test = false; yield return Boyut(yw, yh); rap.AppendLine("yuva özet · " + yvKare + " kare · " + yvSorun + " sorun");
        }
    }
}
