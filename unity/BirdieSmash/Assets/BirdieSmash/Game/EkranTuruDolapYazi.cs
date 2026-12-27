// Ekran turu: Dolap'ta sığmayan yazılar (2026-12-27). `ekran/kisa-dolapyazi-*` → `-bskip dolapyazi`.
//   · Bütün Dolap sayfaları Türkçe on üç, öteki sekiz dil altı boyda ölçülür (UiKok.TasmaDenetimi: kaydırınca açılan yerler dahil). Kare: Türkçe her boyda, öteki
//     diller iki boyda; Ayakkabı sayfası model çiplerine kaydırılıp ayrıca çekilir. İki boyda ×2 yazı. Sonda "dolapyazı özet · N ölçüm · M sorun".
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Soyunma sayfasında, metni böyle başlayan ilk etiketi görünen alanın ortasına getirir. false: etiket yok.
        public bool TaniDolapKaydir(string metin)
        {
            Label l = null; sekmeKok[(int)Sekme.Soyunma].Query<Label>().ForEach(x => { if (l == null && x.text.StartsWith(metin) && x.panel != null) l = x; }); if (l == null) return false;
            var sv = l.GetFirstAncestorOfType<ScrollView>(); if (sv == null) return false; float ust = l.worldBound.center.y - sv.contentViewport.worldBound.center.y;
            sv.scrollOffset = new Vector2(sv.scrollOffset.x, Mathf.Max(0, sv.scrollOffset.y + ust)); return true;
        }
    }

    public partial class EkranTuru
    {
        int dyOlcu, dySorun;
        IEnumerator DyBak(UiKok ui, string ad, int sayfa, bool kare)
        {
            ui.KarakterAc(sayfa); yield return Bekle(kare ? 14 : 6); if (kare) yield return Cek(ad);
            int n; string s = ui.TasmaDenetimi(ad, out n); dyOlcu++; if (n > 0) dySorun++; if (n > 0 || kare) rap.AppendLine(s);
            if (kare && (sayfa == UiKok.KAR_RAKET || sayfa == UiKok.KAR_KIYAFET) && ui.TaniDolapKaydir(L.T(sayfa == UiKok.KAR_RAKET ? "Şaft" : "Şort rengi") + " · ")) { yield return Bekle(8); yield return Cek(ad + "_alt"); }
            if (!kare || sayfa != UiKok.KAR_AYK) yield break;
            if (ui.TaniDolapKaydir(L.T("Tabanla aynı"))) { yield return Bekle(8); yield return Cek(ad + "_cip"); } else rap.AppendLine(ad + " · model çipleri yok");
        }
        IEnumerator DolapYaziTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("dolapyazı: menü yok"); yield break; }
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            string d0 = Ayar.dil; int yw = Screen.width, yh = Screen.height; Ayar.antrenman = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; var diller = new[] { "tr", "en", "id", "ms", "da", "ja", "ko", "zh", "th" };
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) rap.AppendLine(RB_AD[i] + " BOY TUTMADI");
                foreach (var dl in diller)
                {
                    if (dl != "tr" && i != 0 && i != 3 && i != 7 && i != 9 && i != 10 && i != 12) continue;
                    Ayar.dil = dl; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(10); bool cek = dl == "tr" || i == 3 || i == 10;
                    foreach (int k in UiKok.KarSayfalar()) yield return DyBak(ui, "dy_" + RB_AD[i] + "_" + dl + "_" + k, k, cek && (k == UiKok.KAR_AYK || k == UiKok.KAR_KIYAFET || k == UiKok.KAR_RAKET || k == UiKok.KAR_SEVINC));
                }
                if (i != 3 && i != 10) continue;
                foreach (var dl in new[] { "tr", "ms", "ja" }) { Ayar.dil = dl; Ayar.yaziTest = 2; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(12); foreach (int k in new[] { UiKok.KAR_AYK, UiKok.KAR_KIYAFET, UiKok.KAR_RAKET }) yield return DyBak(ui, "dy_" + RB_AD[i] + "_" + dl + "_" + k + "_x2", k, dl != "ja"); Ayar.yaziTest = 0; }
            }
            Ayar.dil = d0; Ayar.yaziTest = 0; Guvenli.test = false; yield return Boyut(yw, yh); rap.AppendLine("dolapyazı özet · " + dyOlcu + " ölçüm · " + dySorun + " sorun");
        }
    }
}
