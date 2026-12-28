// Profil kartı denetimi (2026-12-28): `ekran/kisa-profilkart-*` → `-bskip profilkart`. On üç boy × dokuz dil, beş boyda büyük yazı.
// Kural: kartın içindeki her yazı kartın içinde biter. Son satır ("Görünümünü değiştir") sarmaya açıkken kutusu tam yazı kadarsa da sorundur:
// bir satırlık yer alıp iki satır çiziliyor, ikinci satır kartın altına düşüyor ve taşma denetimi bunu göremiyor. Öteki yazılarda sınırda
// duran yalnız yazılır (r1417: tek sözcükler hep sınırda, iki satıra bölünmüyor). Son satır "profilkart_sonuc GEÇTİ/GEÇMEDİ".
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static List<string> PkBak(VisualElement kart, StringBuilder not)
        {
            var l = new List<string>(); var kb = kart.worldBound;
            kart.Query<Label>().ForEach(t =>
            {
                if (string.IsNullOrEmpty(t.text) || !Gorunur(t)) return; var b = t.worldBound; var cr = t.contentRect; if (float.IsNaN(b.width) || cr.width <= 1) return;
                float y1 = t.MeasureTextSize(t.text, cr.width, VisualElement.MeasureMode.Exactly, 0, VisualElement.MeasureMode.Undefined).y, y2 = t.MeasureTextSize(t.text, cr.width - .5f, VisualElement.MeasureMode.Exactly, 0, VisualElement.MeasureMode.Undefined).y;
                bool sarar = t.resolvedStyle.whiteSpace == WhiteSpace.Normal; float olcek = b.width / t.layout.width;
                if (b.xMin < kb.xMin - .75f || b.xMax > kb.xMax + .75f || b.yMin + (sarar ? y1 : b.height / olcek) * olcek > kb.yMax + .75f) l.Add("kartın dışında: " + t.text);
                else if (sarar && y2 > cr.height + 1.5f && t.text.IndexOf(' ') > 0)
                {
                    string m = "sınırda sarıyor: " + t.text + " (kutu " + cr.width.ToString("0.00") + ", yazı " + t.MeasureTextSize(t.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x.ToString("0.00") + ")";
                    if (t.parent.ClassListContains("profil-degistir")) l.Add(m); else not.AppendLine("  not · " + m);
                }
                // Sözcük harften bölünmez (Oyunc/u). Japonca ve Çincede her harften sonra satır kırılır, sayılmaz.
                if (sarar) foreach (var sz in UiKok.SozcukParca(t.text))
                {
                    bool cjk = false; foreach (char h in sz) if (h >= '\u3000' && h <= '\u9FFF') cjk = true; if (cjk || sz.Length < 2) continue;
                    float sw = t.MeasureTextSize(sz, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x; if (sw > cr.width + 1) l.Add("sözcük bölünüyor: " + sz + " (" + sw.ToString("0") + " > " + cr.width.ToString("0") + ")");
                }
            });
            return l;
        }
        IEnumerator ProfilKartTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            var u = root.ui; int olcu = 0, sorun = 0, xp = 5; for (int l = 1; l < 3; l++) xp += Gear.SvEsik(l); bool sinama = false, sinamaB = false; string d0 = Ayar.dil;
            Ayar.antrenman = true; Ayar.wins = 5; UiKok.OdulAnlariKapali = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; Ayar.gear.eko.xp = xp; root.AnaMenu(); u.TekTikTemizle();
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(int.Parse(wh[0]), int.Parse(wh[1]));
                // iOS yazı basamakları 1,12 · 1,24 · 1,35; Ayarlar "Büyük" 1,3. Dar telefonlarda (320, 360) düzenin değiştiği yer basamak basamak.
                foreach (float k in i == 0 || i == 8 ? new[] { 0f, 1.12f, 1.24f, 1.3f, 1.6f, 2f } : i == 1 || i == 3 || i == 10 ? new[] { 0f, 1.3f, 1.6f, 2f } : new[] { 0f })
                    foreach (var dl in new[] { "tr", "en", "da", "id", "ms", "ja", "ko", "zh", "th" })
                    {
                        Ayar.dil = dl; Ayar.yaziTest = k; u.Kirlet(); u.SekmeAc(Sekme.Profil); yield return Bekle(12); string ad = "pk_" + RB_AD[i] + "_" + dl + (k > 0 ? "_x" + k.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture) : "");
                        yield return Cek(ad); var kart = u.KokEleman.Q<VisualElement>(null, "profil-kart"); olcu++; if (kart == null) { sorun++; rap.AppendLine(ad + " · KART YOK"); continue; }
                        var not = new StringBuilder(); var s = PkBak(kart, not); sorun += s.Count; foreach (var x in s) rap.AppendLine(ad + " · " + x); var dg = kart.Q<VisualElement>(null, "profil-degistir").Q<Label>();
                        rap.AppendLine(ad + " · kart " + kart.layout.height.ToString("0") + " · değiştir " + dg.contentRect.width.ToString("0.00") + "×" + dg.contentRect.height.ToString("0") + " " + dg.resolvedStyle.whiteSpace + (s.Count == 0 ? " · geçti" : "")); rap.Append(not);
                        // Denetimin sınaması: düzeltme geri alınınca 320x568 Türkçede sorun görülmeli.
                        if (i == 0 && k == 0 && dl == "tr") { dg.style.whiteSpace = WhiteSpace.Normal; yield return Bekle(6); if (dg.resolvedStyle.whiteSpace == WhiteSpace.Normal) { var es = PkBak(kart, not); sinama = es.Count > 0; foreach (var x in es) rap.AppendLine("  eski hâl · " + x); } yield return Cek(ad + "_eski"); rap.AppendLine("profilkart denetim sınaması · eski hâl " + dg.resolvedStyle.whiteSpace + " · " + (sinama ? "bulundu" : "BULUNAMADI")); }
                        if (i == 0 && k == 1.3f && dl == "tr") { kart.RemoveFromClassList("profil-kart--dikey"); yield return Bekle(8); var es = PkBak(kart, not); foreach (var x in es) { if (x.StartsWith("sözcük")) sinamaB = true; rap.AppendLine("  yan yana hâl · " + x); } yield return Cek(ad + "_eski"); rap.AppendLine("profilkart sözcük sınaması · " + (sinamaB ? "bulundu" : "BULUNAMADI")); }
                    }
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            Ayar.dil = d0; Ayar.yaziTest = 0; Guvenli.test = false; u.Kirlet();
            rap.AppendLine("profilkart_sonuc " + (sorun == 0 && sinama && sinamaB ? "GEÇTİ" : "GEÇMEDİ") + " · ölçüm " + olcu + " · sorun " + sorun);
        }
    }
}
