// Ekran turu: menü yazılarında titreme ölçümü (2026-12-22, yasin: "Titreme falan var yazılarda", Kariyer › Şampiyon yolu ekranı).
// `ekran/kisa-titreme-*` dalı → `-bskip titreme`. Kare görüntüsü yalnız sayfa başına bir tane; asıl çıktı rapor.txt "titreme ..." satırları.
// Her sayfada ve iki kare hedefinde (60, 120): (1) durgun 180 kare: her görünür yazının dünya kutusu ve yazı boyu her karede; kıpırdayan
// yazı sayısı, en büyük kayma (pt), yazı boyu değişimi, yazılara gelen GeometryChanged sayısı, Image dokusu değişimi (kahraman yeniden
// çizimi); (2) kaydırma: içerik her karede 1,37 pt kayarken yazının içeriğe göre konumu sabit mi, ekran pikselinde kesirli konum oranı;
// (3) sekme değişimi: açılıştan sonraki 1-30. karede yazıların son yerinden uzaklığı (yerleşim sıçraması). Yalnız -bsekran ile.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        class TtKayit { public Rect r0; public float fs0, dx, dy, dw, dfs; public int geo; }

        List<TextElement> TtYazilar()
        {
            var l = new List<TextElement>(); var k = root.ui != null ? root.ui.KokEleman : null; if (k == null) return l;
            float W = k.layout.width, H = k.layout.height;
            k.Query<TextElement>().ForEach(t =>
            {
                if (t.panel == null || string.IsNullOrEmpty(t.text) || t.resolvedStyle.display == DisplayStyle.None || t.resolvedStyle.visibility != Visibility.Visible) return;
                var b = t.worldBound; if (float.IsNaN(b.x) || b.width < 1 || b.yMax < 0 || b.y > H || b.xMax < 0 || b.x > W) return;
                for (var p = t.parent; p != null; p = p.parent) if (p.resolvedStyle.display == DisplayStyle.None || p.resolvedStyle.opacity < .01f) return;
                l.Add(t);
            });
            return l;
        }

        IEnumerator TitremeSayfa(string ad, int hz)
        {
            Kalite.TestHedef = hz; yield return Bekle(60);
            var k = root.ui.KokEleman; float pp = k.layout.width > 1 ? Screen.width / k.layout.width : 1;
            // (1) durgun
            var yz = TtYazilar(); var kay = new Dictionary<TextElement, TtKayit>(); var geoCb = new Dictionary<TextElement, EventCallback<GeometryChangedEvent>>();
            foreach (var t in yz)
            {
                var kk = new TtKayit { r0 = t.worldBound, fs0 = t.resolvedStyle.fontSize }; kay[t] = kk;
                EventCallback<GeometryChangedEvent> cb = e => kk.geo++; t.RegisterCallback(cb); geoCb[t] = cb;
            }
            var resim = new Dictionary<Image, Texture>(); k.Query<Image>().ForEach(im => { if (im.panel != null) resim[im] = im.image; }); int resimDeg = 0;
            int kipKare = 0, kesirli = 0, olcum = 0;
            for (int f = 0; f < 180; f++)
            {
                yield return null; bool kip = false;
                foreach (var kv in kay)
                {
                    var t = kv.Key; var r = t.worldBound; if (t.panel == null) continue; var c = kv.Value;
                    float dx = Mathf.Abs(r.x - c.r0.x), dy = Mathf.Abs(r.y - c.r0.y), dw = Mathf.Abs(r.width - c.r0.width), dfs = Mathf.Abs(t.resolvedStyle.fontSize - c.fs0);
                    if (dx > .01f || dy > .01f || dw > .01f || dfs > .01f) kip = true;
                    c.dx = Mathf.Max(c.dx, dx); c.dy = Mathf.Max(c.dy, dy); c.dw = Mathf.Max(c.dw, dw); c.dfs = Mathf.Max(c.dfs, dfs);
                    olcum++; float px = r.x * pp, py = r.y * pp; if (Mathf.Abs(px - Mathf.Round(px)) > .01f || Mathf.Abs(py - Mathf.Round(py)) > .01f) kesirli++;
                }
                if (kip) kipKare++;
                foreach (var im in new List<Image>(resim.Keys)) if (im.image != resim[im]) { resimDeg++; resim[im] = im.image; }
            }
            int oynayan = 0, geoTop = 0; float enX = 0, enY = 0, enW = 0, enFs = 0; string enAd = "";
            foreach (var kv in kay)
            {
                var c = kv.Value; geoTop += c.geo; float m = Mathf.Max(c.dx, c.dy, c.dw);
                if (m > .01f || c.dfs > .01f) { oynayan++; if (m >= Mathf.Max(enX, enY, enW)) enAd = kv.Key.text.Length > 30 ? kv.Key.text.Substring(0, 30) : kv.Key.text; }
                enX = Mathf.Max(enX, c.dx); enY = Mathf.Max(enY, c.dy); enW = Mathf.Max(enW, c.dw); enFs = Mathf.Max(enFs, c.dfs);
            }
            foreach (var kv in geoCb) kv.Key.UnregisterCallback(kv.Value);
            rap.AppendLine("titreme " + ad + " " + hz + " Hz durgun · " + kay.Count + " yazı · kıpırdayan " + oynayan + " · kıpırdanan kare " + kipKare + "/180 · en çok x " + enX.ToString("0.00") + " y " + enY.ToString("0.00") + " en " + enW.ToString("0.00") + " pt · boy " + enFs.ToString("0.00") + " pt · GeometryChanged " + geoTop + " · doku değişimi " + resimDeg + " · kesirli piksel %" + (olcum > 0 ? 100f * kesirli / olcum : 0).ToString("0") + (oynayan > 0 ? " · en çok kıpırdayan \"" + enAd + "\"" : ""));
            // (2) kaydırma
            ScrollView sv = null; float svH = 0; k.Query<ScrollView>().ForEach(s => { if (s.panel != null && s.resolvedStyle.display != DisplayStyle.None && s.worldBound.height > svH && s.verticalScroller.highValue > 20) { sv = s; svH = s.worldBound.height; } });
            if (sv != null)
            {
                sv.scrollOffset = Vector2.zero; yield return Bekle(5);
                var cc = sv.contentContainer; var ic = new List<TextElement>(); foreach (var t in TtYazilar()) if (cc.Contains(t)) ic.Add(t);
                var rel = new Dictionary<TextElement, Vector2>(); foreach (var t in ic) rel[t] = t.worldBound.position - cc.worldBound.position;
                float enSap = 0; int kes = 0, top = 0, adim = 0; float ofs = 0;
                for (int f = 0; f < 90 && ofs < sv.verticalScroller.highValue - 2; f++)
                {
                    ofs += 1.37f; sv.scrollOffset = new Vector2(0, ofs); yield return null; adim++;
                    foreach (var t in ic) { if (t.panel == null) continue; var r = t.worldBound; var d = r.position - cc.worldBound.position - rel[t]; enSap = Mathf.Max(enSap, d.magnitude); float py = r.y * pp; top++; if (Mathf.Abs(py - Mathf.Round(py)) > .01f) kes++; }
                }
                // yavaş kaydırma (sürükleme gibi mutlak konum, kare başı 0,15 pt) ve eylemsiz yavaşlama (ScrollView gibi: konum += hız, hız × 0,94;
                // konum her kare scrollOffset'ten geri okunur, yuvarlama birikirse burada görünür)
                {
                    sv.scrollOffset = Vector2.zero; yield return Bekle(3); var t0 = ic.Count > 0 ? ic[0] : null; float y0 = t0 != null ? t0.worldBound.y : 0, onceY = y0; int adimKare = 0; float enAtla = 0;
                    for (int f = 1; f <= 60; f++) { sv.scrollOffset = new Vector2(0, f * .15f); yield return null; if (t0 == null) continue; float y = t0.worldBound.y; float d = Mathf.Abs(y - onceY) * pp; if (d > .01f) adimKare++; enAtla = Mathf.Max(enAtla, d); onceY = y; }
                    float yavasYol = t0 != null ? (y0 - t0.worldBound.y) : 0;
                    sv.scrollOffset = Vector2.zero; yield return Bekle(3); float hiz = 18, beklenen = 0; int kare = 0;
                    while (hiz > .02f && kare < 240) { beklenen += hiz; sv.scrollOffset = new Vector2(0, sv.scrollOffset.y + hiz); hiz *= .94f; kare++; yield return null; }
                    rap.AppendLine("titreme " + ad + " " + hz + " Hz yavaş · 60 kare × 0,15 pt: yol " + yavasYol.ToString("0.00") + " pt (beklenen 9,00) · yer değiştiren kare " + adimKare + " · kare başı en büyük sıçrama " + enAtla.ToString("0.00") + " px · yavaşlama: yol " + sv.scrollOffset.y.ToString("0.00") + " pt (yuvarlamasız " + beklenen.ToString("0.00") + ") · " + kare + " kare");
                }
                rap.AppendLine("titreme " + ad + " " + hz + " Hz kaydırma · " + ic.Count + " yazı · " + adim + " kare · içeriğe göre en çok sapma " + enSap.ToString("0.00") + " pt · ekran pikselinde kesirli dikey konum %" + (top > 0 ? 100f * kes / top : 0).ToString("0"));
                sv.scrollOffset = Vector2.zero; yield return Bekle(10);
            }
            else rap.AppendLine("titreme " + ad + " " + hz + " Hz kaydırma · kaydırılacak içerik yok");
            yield return Cek("titreme_" + ad + "_" + hz);
        }

        // Sekme açılışından sonraki kareler: yazıların son yerine uzaklığı (yerleşim sonradan oturuyor mu).
        IEnumerator TitremeSekme(string ad, Sekme s, System.Action ek)
        {
            root.ui.SekmeAc(Sekme.Profil); yield return Bekle(40);
            root.ui.SekmeAc(s); if (ek != null) ek();
            var iz = new List<Dictionary<string, Rect>>();
            for (int f = 0; f < 40; f++)
            {
                yield return null; var d = new Dictionary<string, Rect>();
                foreach (var t in TtYazilar()) { string a = t.text; int n = 0; while (d.ContainsKey(a + "#" + n)) n++; d[a + "#" + n] = t.worldBound; }
                iz.Add(d);
            }
            var son = iz[iz.Count - 1]; var s2 = "titreme sekme " + ad + " · son yerinden en çok uzaklık:";
            foreach (int f in new[] { 0, 1, 2, 4, 9, 19, 29 })
            {
                float en = 0; int fark = 0; foreach (var kv in iz[f]) { Rect r; if (!son.TryGetValue(kv.Key, out r)) continue; float m = Mathf.Max(Mathf.Abs(r.x - kv.Value.x), Mathf.Abs(r.y - kv.Value.y), Mathf.Abs(r.width - kv.Value.width)); if (m > .01f) fark++; en = Mathf.Max(en, m); }
                s2 += " kare " + (f + 1) + " " + en.ToString("0.0") + " pt (" + fark + " yazı)";
            }
            rap.AppendLine(s2);
        }

        // Bir ölçekte, bir sayfada: hızlı (1,37 pt/kare) ve yavaş (0,3 pt/kare) kaydırmada başvuru yazısının ekran pikseli konumu her kare.
        // Kesirli konum oranı, kare başı piksel adımı (en az/en çok; beklenen 1,37 × ölçek), durduğu kare (takılma). video: yavaş kaydırma
        // karelerinden yazı bölgesinin kırpıntısı (önce/sonra videosu buluttan sonra birleştirilir).
        IEnumerator TitremeOlcek(string ad, bool acik, bool video)
        {
            UiKok.PikselPayiAcik = acik; var k = root.ui.KokEleman; float pp = k.layout.width > 1 ? Screen.width / k.layout.width : 1;
            ScrollView sv = null; float svH = 0; k.Query<ScrollView>().ForEach(s => { if (s.panel != null && s.resolvedStyle.display != DisplayStyle.None && s.worldBound.height > svH && s.verticalScroller.highValue > 60) { sv = s; svH = s.worldBound.height; } });
            if (sv == null) { rap.AppendLine("titreme ölçek " + ad + " · kaydırılacak içerik yok"); yield break; }
            var cc = sv.contentContainer; TextElement ref_ = null; foreach (var t in TtYazilar()) if (cc.Contains(t) && t.worldBound.y > sv.worldBound.y + svH * .55f) { ref_ = t; break; }
            if (ref_ == null) { rap.AppendLine("titreme ölçek " + ad + " · başvuru yazısı yok"); yield break; }
            string[] tur = { "hızlı", "yavaş" }; float[] adim = { 1.37f, .3f };
            for (int ti = 0; ti < 2; ti++)
            {
                sv.scrollOffset = Vector2.zero; yield return Bekle(4); float once = ref_.worldBound.y * pp; int kes = 0, dur = 0, n = 0; float enAz = 999, enCok = 0, top = 0;
                for (int f = 1; f <= 60; f++)
                {
                    sv.scrollOffset = new Vector2(0, f * adim[ti]); yield return null;
                    if (video && ti == 1) yield return TitremeKirp(ad + (acik ? "_sonra_" : "_once_") + f.ToString("00"), ref_, pp);
                    float y = ref_.worldBound.y * pp, d = once - y; once = y; n++; top += d;
                    if (Mathf.Abs(y - Mathf.Round(y)) > .01f) kes++; if (Mathf.Abs(d) < .01f) dur++; enAz = Mathf.Min(enAz, d); enCok = Mathf.Max(enCok, d);
                }
                rap.AppendLine("titreme ölçek " + ad + " " + (acik ? "düzeltme AÇIK" : "düzeltme kapalı") + " · ölçek " + pp.ToString("0.000") + " px/nokta · " + tur[ti] + " " + adim[ti].ToString("0.00") + " pt/kare (beklenen " + (adim[ti] * pp).ToString("0.00") + " px) · kesirli piksel %" + (100f * kes / n).ToString("0") + " · kare başı adım " + enAz.ToString("0.00") + "–" + enCok.ToString("0.00") + " px, ortalama " + (top / n).ToString("0.00") + " · duran kare " + dur + "/" + n);
            }
            sv.scrollOffset = Vector2.zero; yield return Bekle(3);
        }
        // Kare sonunda ekranın başvuru yazısı çevresindeki bölgesi (ekran pikseli, büyütmesiz) PNG.
        IEnumerator TitremeKirp(string ad, TextElement t, float pp)
        {
            yield return new WaitForEndOfFrame();
            // ScreenCapture modülü projede yok (Packages/manifest.json): arka tampondan ReadPixels (y aşağıdan).
            int w = Mathf.Min(Screen.width, 640), h = 240; int x0 = 0, yUst = Mathf.Clamp(Mathf.RoundToInt(t.worldBound.y * pp) - 60, 0, Screen.height - h);
            int y0 = Screen.height - yUst - h;
            var kr = new Texture2D(w, h, TextureFormat.RGB24, false); var onceRt = RenderTexture.active; RenderTexture.active = null;
            kr.ReadPixels(new Rect(x0, y0, w, h), 0, 0); kr.Apply(); RenderTexture.active = onceRt;
            File.WriteAllBytes(Path.Combine(dir, "titreme_video_" + ad + ".png"), kr.EncodeToPNG()); Destroy(kr);
        }

        IEnumerator TitremeTuru()
        {
            Ayar.antrenman = true; var ui = root.ui; if (ui == null) yield break; ui.Kirlet(); yield return Bekle(30);
            rap.AppendLine("titreme turu · pencere " + Screen.width + "x" + Screen.height + " · " + Kalite.Tani);
            foreach (var hz in new[] { 60, 120 })
            {
                ui.SekmeAc(Sekme.Oyna); yield return TitremeSayfa("oyna", hz);
                ui.SekmeAc(Sekme.Kariyer); ui.KariyerUstaSekme(false); yield return TitremeSayfa("kariyer", hz);
                ui.KariyerUstaSekme(true); yield return TitremeSayfa("kariyer_usta", hz); ui.KariyerUstaSekme(false);
                ui.SekmeAc(Sekme.Soyunma); yield return TitremeSayfa("dolap", hz);
                ui.SekmeAc(Sekme.Atolye); yield return TitremeSayfa("atolye", hz);
                ui.SekmeAc(Sekme.Profil); yield return TitremeSayfa("profil", hz);
            }
            Kalite.TestHedef = 60;
            yield return TitremeSekme("kariyer_usta", Sekme.Kariyer, () => ui.KariyerUstaSekme(true));
            yield return TitremeSekme("oyna", Sekme.Oyna, null);
            yield return TitremeSekme("dolap", Sekme.Soyunma, null);
            Kalite.TestHedef = 0;
            // Telefon ölçeklerinde hızlı ve yavaş kaydırma, düzeltme kapalı/açık (koordinatör: 3,22 iPhone 16 Pro, 3,0 ve 2,0).
            int w0 = Screen.width, h0 = Screen.height;
            foreach (var bo in new[] { new Vector2Int(1206, 2622), new Vector2Int(1125, 2436), new Vector2Int(750, 1624) })
            {
                yield return Boyut(bo.x, bo.y); ui.Kirlet(); yield return Bekle(20);
                foreach (var sayfa in new[] { Sekme.Kariyer, Sekme.Soyunma })
                {
                    ui.SekmeAc(sayfa); yield return Bekle(40);
                    foreach (bool acik in new[] { false, true }) yield return TitremeOlcek((sayfa == Sekme.Kariyer ? "kariyer" : "dolap") + "_" + bo.x, acik, bo.x == 1206 && sayfa == Sekme.Soyunma);   // Kariyer bu boyda kaymıyor (r615)
                }
            }
            UiKok.PikselPayiAcik = true;
            // Alt sekme çubuğu geniş ekranda (koordinatör, r599 820×1180: tek simgeye çöküyordu). "önce" = main'deki ortalama (satır içi Center),
            // "sonra" = USS düzeltmesi (align-self: stretch). Telefon ve iki iPad boyu.
            foreach (var bo in new[] { new Vector2Int(390, 845), new Vector2Int(768, 1024), new Vector2Int(820, 1180) })
            {
                yield return Boyut(bo.x, bo.y); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30);
                VisualElement cb = null; ui.KokEleman.Query<VisualElement>(null, "sekme-cubugu--k3").ForEach(v => { if (cb == null && v.panel != null) cb = v; });
                if (cb == null) { rap.AppendLine("titreme sekme çubuğu " + bo.x + " · bulunamadı"); continue; }
                foreach (bool sonra in new[] { false, true })
                {
                    cb.style.alignSelf = sonra ? new StyleEnum<Align>(StyleKeyword.Null) : new StyleEnum<Align>(Align.Center); yield return Bekle(6);
                    float enAz = 9999; int n = 0; foreach (var c in cb.Children()) { if (c.resolvedStyle.display == DisplayStyle.None) continue; n++; enAz = Mathf.Min(enAz, c.worldBound.width); }
                    rap.AppendLine("titreme sekme çubuğu " + bo.x + "x" + bo.y + (sonra ? " sonra" : " önce (main)") + " · çubuk " + cb.worldBound.width.ToString("0") + " pt · " + n + " sekme · en dar " + enAz.ToString("0") + " pt");
                    yield return Cek("titreme_sekme_" + bo.x + (sonra ? "_sonra" : "_once"));
                }
                cb.style.alignSelf = StyleKeyword.Null;
            }
            yield return Boyut(w0, h0); ui.Kirlet(); yield return Bekle(20);
            // Kahraman smaç pozu (temas anı, u .50): önden (yön 0) ve bantta kullanılan üç çeyrek (yön 40), iki model, dört smaç hareketi.
            string m0 = Ayar.model; var koz0 = new Dictionary<string, string>(Ayar.KOZ);
            foreach (var mdl in new[] { "oyuncak|atlet", "oyuncak|kadin", "kedi|", "hamambocegi|" })
                foreach (var sm in new[] { "duz", "yay" })
                    foreach (var yon in new[] { 0f, 40f })
                        foreach (var sinir in new[] { 180f, -1f })
                        {
                            var par = mdl.Split('|'); Kahraman.TestYon = yon; Kahraman.TestBasSinir = sinir; var g = KhGor(par[0], par[1]);
                            var t = KhCiz("titreme_kahraman_" + par[0] + par[1] + "_" + sm + "_yon" + (int)yon + (sinir > 0 ? "_once" : "_sonra"), () => Kahraman.Deneme(g, Kahraman.Poz.Smac, sm)); if (t != null) Destroy(t); yield return null;
                        }
            Kahraman.TestYon = float.NaN; Kahraman.TestBasSinir = -1; Ayar.model = m0; foreach (var kv in koz0) Ayar.KOZ[kv.Key] = kv.Value;
        }
    }
}
