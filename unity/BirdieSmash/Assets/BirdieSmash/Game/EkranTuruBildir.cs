// Yalnız deneme dalı (PR'a girmez): "Uygunsuz reklamı bildir" satırı Ayarlar'ın dibinde, on üç boy. `ekran/kisa-bildir-*` → `-bskip bildir`.
// Her boyda iki kare: satır ve dokunulmuş hâli (alt satırda "Adres kopyalandı"; e-posta CI'da açılmaz, yazı elle konur).
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        int biKare, biSorun; readonly System.Text.StringBuilder biSorunlu = new System.Text.StringBuilder();
        IEnumerator BiCek(UiKok ui, string ad) { yield return Cek(ad); int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n)); biKare++; if (n > 0) { biSorun++; biSorunlu.Append(" " + ad + ":" + n); } }
        static void BiDibe(UiKok ui)
        {
            var k = ui.KokEleman; if (k == null) return; ScrollView son = null;
            k.Query<ScrollView>().ForEach(sv => { if (sv.resolvedStyle.display != DisplayStyle.None && sv.worldBound.height > 100) son = sv; });
            if (son != null) son.scrollOffset = new Vector2(0, Mathf.Max(0, son.contentContainer.layout.height - son.contentViewport.layout.height));
        }
        // Satırın kendisi görünsün: kaydırma alanını satıra getirir (×2 yazıda dip kare satırı göstermiyordu).
        static bool BiSatira(UiKok ui)
        {
            var k = ui.KokEleman; if (k == null) return false; string ad = L.T("Uygunsuz reklamı bildir"); VisualElement satir = null;
            k.Query<TextElement>().ForEach(te => { if (satir == null && te.text == ad) satir = te; });
            if (satir == null) return false; var sv = satir.GetFirstAncestorOfType<ScrollView>(); if (sv == null) return false;
            for (var e = satir.parent; e != null && e != sv; e = e.parent) if (e.ClassListContains("dugme")) { satir = e; break; }
            sv.ScrollTo(satir); return true;
        }
        static bool BiDokun(UiKok ui)
        {
            var k = ui.KokEleman; if (k == null) return false; string ad = L.T("Uygunsuz reklamı bildir"); bool ok = false;
            k.Query<TextElement>().ForEach(te => { if (ok || te.text != ad) return; for (var e = te.parent; e != null; e = e.parent) { var a = e.Q<Label>(className: "dugme-alt"); if (a != null) { a.text = L.T("Adres kopyalandı: {0}", UiKok.DESTEK_POSTA_YAZI); ok = true; return; } } });
            return ok;
        }
        IEnumerator BildirTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("bildir: menü yok"); yield break; }
            int yw = Screen.width, yh = Screen.height; string d0 = Ayar.dil; Ayar.dil = "tr"; Ayar.antrenman = true;
            var boylar = new[] {
                new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
                new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
                new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
                new Vector4(1024, 1366, 24, 20) };
            var hal = new System.Collections.Generic.List<string[]>();
            foreach (var b in boylar) hal.Add(new[] { b.x + "", b.y + "", b.z + "", b.w + "", "tr", "1" });
            hal.Add(new[] { "390", "845", "0", "0", "ms", "1" }); hal.Add(new[] { "390", "845", "0", "0", "th", "1" }); hal.Add(new[] { "390", "845", "0", "0", "en", "2" }); hal.Add(new[] { "320", "568", "20", "0", "tr", "2" });
            foreach (var h in hal)
            {
                int bw = int.Parse(h[0]), bh = int.Parse(h[1]); Guvenli.test = true; Guvenli.ust = float.Parse(h[2]); Guvenli.alt = float.Parse(h[3]); Guvenli.sol = Guvenli.sag = 0;
                yield return Boyut(bw, bh); if (Screen.width != bw || Screen.height != bh) { rap.AppendLine("bildir " + bw + "x" + bh + " pencere istenen boyda açılmadı"); continue; }
                Ayar.dil = h[4]; Ayar.yaziTest = int.Parse(h[5]) == 2 ? 2 : 0; string on = "bi_" + bw + "x" + bh + (h[4] == "tr" ? "" : "_" + h[4]) + (h[5] == "2" ? "_x2" : "");
                ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10); ui.AyarlarAc(); yield return Bekle(20); BiDibe(ui); yield return Bekle(8);
                yield return BiCek(ui, on);
                rap.AppendLine(on + " · satır bulundu " + BiDokun(ui)); yield return Bekle(4); BiDibe(ui); yield return Bekle(6); yield return BiCek(ui, on + "_dokundu");
                rap.AppendLine(on + " · satıra kaydırıldı " + BiSatira(ui)); yield return Bekle(8); yield return BiCek(ui, on + "_satir");
                ui.Geri(); yield return Bekle(8); Ayar.yaziTest = 0;
            }
            rap.AppendLine("bildir özet · " + biKare + " kare · " + biSorun + " sorun" + (biSorun > 0 ? " ·" + biSorunlu : ""));
            Guvenli.test = false; Ayar.dil = d0; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
