// Ekran turu: menü geçişleri (2027-01-01, yasin: "Dereceli oda ve arkadaşlara tıklayınca üstteki arena görseli resize olup tekrar yükleniyor";
// "her erkan geçişini yumuşak ve kalteli yapmak"). `ekran/kisa-gecissalon-*` → `-bskip gecissalon`.
//   · gecissalon: Çevrimiçi'nde üç sekme arasında gidip gelme, art arda hızlı dokunuş, arama ve rakip bulundu; on üç boyda. Her karede sahnenin
//     parçaları yerinde mi, figürün dokusu aynı mı, panelde en çok iki sayfa mı; bitince panel tek sayfa mı. Üç karede bir ekrandan okunur: sahnenin
//     (isim bandının üstü) tek pikseli bile değişmemeli. Figür donuk (Afis.TaniDt 0). Sonda "geçiş salon özet · N boy · M sorun".
// Bulutta bir kare yüzlerce ms sürer, geçiş bir karede biterdi: panelin saati turda kare başına 16 ms ilerletilir (PanelSaat; yansımayla, yalnız tur).
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    // UI Toolkit'in zamanlayıcı ve geçiş saati. Bulunamazsa Kur false döner, tur gerçek saatle koşar ve bunu yazar.
    public static class PanelSaat
    {
        static long ms; static object eski; static PropertyInfo oz; static FieldInfo alan;
        static long Oku() { return ms; }
        public static void Ilerle(int d) { ms += d; }
        public static bool Kur(IPanel p)
        {
            const BindingFlags F = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            oz = null; alan = null; System.Type dt = null; if (p == null) return false;
            for (var t = p.GetType(); t != null && dt == null; t = t.BaseType)
            {
                foreach (var x in t.GetProperties(F | BindingFlags.DeclaredOnly)) if (x.Name == "TimeSinceStartup" && x.CanWrite && typeof(System.Delegate).IsAssignableFrom(x.PropertyType)) { oz = x; dt = x.PropertyType; }
                if (dt == null) foreach (var x in t.GetFields(F | BindingFlags.DeclaredOnly)) if (x.Name.IndexOf("TimeSinceStartup", System.StringComparison.OrdinalIgnoreCase) >= 0 && typeof(System.Delegate).IsAssignableFrom(x.FieldType)) { alan = x; dt = x.FieldType; }
            }
            if (dt == null) return false;
            try
            {
                ms = (long)(Time.realtimeSinceStartup * 1000); var d = System.Delegate.CreateDelegate(dt, typeof(PanelSaat).GetMethod("Oku", BindingFlags.Static | BindingFlags.NonPublic));
                if (oz != null) { eski = oz.GetGetMethod(true) != null ? oz.GetValue(p, null) : null; oz.SetValue(p, d, null); } else { eski = alan.GetValue(p); alan.SetValue(p, d); } return true;
            }
            catch (System.Exception x) { Debug.LogWarning("PanelSaat: " + x.Message); oz = null; alan = null; return false; }
        }
        // Gerçek saate dönerken geri gitmesin diye gerçek zamana kadar ilerletilir.
        public static void Birak(IPanel p) { if (oz != null) oz.SetValue(p, eski, null); else if (alan != null) alan.SetValue(p, eski); oz = null; alan = null; }
    }

    public partial class UiKok
    {
        public IPanel TaniPanel { get { return kok != null ? kok.panel : null; } }
        // Sahnenin parçaları (panel birimi, dünya): sahne, arena, figür, karanlık beden, büyük ekran, iki isim bandı, sekme kapsülü.
        public List<Rect> TaniSalonYer() { var l = new List<Rect>(); foreach (var v in new VisualElement[] { slSahne, slKoyu, slFigur, slGolge, slPano, slPlakaBen, slPlakaRak, slSeg }) l.Add(v != null ? v.worldBound : new Rect()); return l; }
        public Texture TaniSalonFigur { get { return slFigur != null ? slFigur.image : null; } }
        public int TaniSalonSayfa { get { int n = 0; foreach (var k in new[] { slIc, slGov }) if (k != null) foreach (var c in k.Children()) if (c.ClassListContains("salon-sayfa")) n++; return n; } }
        public bool TaniSalonGecis { get { return slGiden != null; } }
        public float TaniSalonBant { get { return slPlakaBen != null ? slPlakaBen.worldBound.yMin : 0; } }
        public float TaniSalonFazla { get { return slPanel != null && slSayfa != null ? slPanel.layout.height + slEylem.layout.height - slSayfa.layout.height : 0; } }
    }

    public partial class EkranTuru
    {
        int geSorun; string geIlk;
        Color32[] GeOku(out int w, out int h) { w = Screen.width; h = Screen.height; var t = new Texture2D(w, h, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, w, h), 0, 0); var p = t.GetPixels32(); Destroy(t); return p; }
        // Alt panelin (alttan bant piksel) komşusundan belirgin ayrılan noktalarının payı: yazı ve kenar; düz zeminde sıfır.
        static float GeDolu(Color32[] p, int w, int bant) { int n = 0, t = 0; for (int y = 2; y < bant - 8; y += 2) for (int x = 2; x < w - 2; x += 2) { var a = p[y * w + x]; var b = p[y * w + x - 2]; var c = p[(y - 2) * w + x]; t++; if (Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) > 30 || Mathf.Abs(a.r - c.r) + Mathf.Abs(a.g - c.g) + Mathf.Abs(a.b - c.b) > 30) n++; } return t > 0 ? n / (float)t : 0; }
        void GeHata(string ne) { geSorun++; if (geIlk == null) geIlk = ne; }
        IEnumerator GecisSalonTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("geçiş salon: menü ya da afiş yok"); yield break; }
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            var af = root.afis; int yw = Screen.width, yh = Screen.height, k0 = Derece.Ben.kupa, mc0 = Derece.Ben.mac, en0 = Derece.Ben.enYuksekLig; bool an0 = Ayar.antrenman, r0 = Ayar.reduce; string d0 = Ayar.dil; int boy = 0, top = 0;
            Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; UiKok.TaniSalon = true;
            for (int i = 0; i < RB_AD.Length; i++)
            {
                yield return SaBoy(i); if (!saBoyOldu) continue; yield return SaAc(ui); SaKur(ui, "yerlesme"); float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 1.2f) yield return null;   // giriş, ölçü örnekleri ve doku (0,25 sn) otursun
                af.TaniDt = 0; yield return Bekle(4); bool saat = PanelSaat.Kur(ui.TaniPanel); geSorun = 0; geIlk = null; float enFark = 0; int kare = 0, enSayfa = 0; var ilk = ui.TaniSalonYer(); var dk = ui.TaniSalonFigur; yield return new WaitForEndOfFrame(); int w, h; var a = GeOku(out w, out h);
                float pw = ui.TaniPanel.visualTree.layout.width; int bant = Mathf.Clamp(h - Mathf.FloorToInt(ui.TaniSalonBant * w / Mathf.Max(1, pw)) + 3, 0, h);   // pikselde alttan: bandın üstünden ekranın tepesine
                // şerit: ilk altı geçiş, geçiş başına on kare (göz için); alt içerik hiçbir karede iki uçtakinin yarısının altına düşmemeli (boş kare)
                bool resim = RB_AD[i] == "320x568" || RB_AD[i] == "402x874" || RB_AD[i] == "820x1180"; const int SG = 200; int SH = SG * h / w; var serit = resim ? new Texture2D(SG * 10, SH * 6, TextureFormat.RGB24, false) : null; int sira = 0; float onceDolu = GeDolu(a, w, bant), enBos = 1;
                // adım: sekme (0–2), kaç kare sonra sıradaki. Önce tam geçişler, sonra art arda dokunuş, sonda Dereceli.
                foreach (var ad in new[] { new[] { 1, 18 }, new[] { 2, 18 }, new[] { 1, 18 }, new[] { 0, 18 }, new[] { 2, 18 }, new[] { 0, 18 }, new[] { 1, 2 }, new[] { 2, 1 }, new[] { 0, 2 }, new[] { 1, 3 }, new[] { 0, 1 }, new[] { 2, 5 }, new[] { 1, 2 }, new[] { 0, 22 } })
                {
                    ui.OnlineSekmeAc(ad[0]); var dolular = new List<float>();
                    for (int k = 0; k < ad[1]; k++)
                    {
                        PanelSaat.Ilerle(16); yield return null; kare++; yield return new WaitForEndOfFrame(); var y = ui.TaniSalonYer(); string yer = " · sekme " + ad[0] + " kare " + k;
                        for (int q = 0; q < y.Count; q++) { float f = Mathf.Max(Mathf.Abs(y[q].x - ilk[q].x) + Mathf.Abs(y[q].y - ilk[q].y), Mathf.Abs(y[q].width - ilk[q].width) + Mathf.Abs(y[q].height - ilk[q].height)); enFark = Mathf.Max(enFark, f); if (f > .05f) GeHata("parça " + q + " oynadı " + f.ToString("F1") + yer); }
                        if (ui.TaniSalonFigur != dk || af.rt != dk) GeHata("figürün dokusu yenilendi" + yer); enSayfa = Mathf.Max(enSayfa, ui.TaniSalonSayfa);
                        if (sira < 6) { int ws, hs; var g = GeOku(out ws, out hs); dolular.Add(GeDolu(g, ws, bant)); if (serit != null && k % 2 == 0 && k < 20) for (int yy = 0; yy < SH - 4; yy++) for (int xx = 0; xx < SG - 4; xx++) serit.SetPixel(k / 2 * SG + xx, (5 - sira) * SH + yy, g[yy * hs / (SH - 4) * ws + xx * ws / (SG - 4)]); }
                        if (k % 3 != 0 && k != ad[1] - 1) continue; int w2, h2, n = 0; var b = GeOku(out w2, out h2); if (b.Length != a.Length) { GeHata("kare boyu" + yer); continue; }
                        for (int p = bant * w; p < a.Length; p++) if (Mathf.Abs(a[p].r - b[p].r) + Mathf.Abs(a[p].g - b[p].g) + Mathf.Abs(a[p].b - b[p].b) > 12) n++; if (n > 0) GeHata("sahnede " + n + " piksel değişti" + yer);
                    }
                    if (sira < 6) { float sonDolu = dolular[dolular.Count - 1], uc = Mathf.Max(.0001f, Mathf.Min(onceDolu, sonDolu)); foreach (var f in dolular) enBos = Mathf.Min(enBos, f / uc); onceDolu = sonDolu; } sira++;
                }
                if (enBos < .5f) GeHata("boş kare: alt içerik %" + (enBos * 100).ToString("F0")); if (serit != null) { serit.Apply(); System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, "gecissalon_" + RB_AD[i] + ".png"), serit.EncodeToPNG()); Destroy(serit); }
                if (enSayfa > 2) GeHata("aynı anda " + enSayfa + " sayfa"); if (ui.TaniSalonSayfa != 1) GeHata("geçiş bitti, " + ui.TaniSalonSayfa + " sayfa kaldı");
                if (saat) PanelSaat.Birak(ui.TaniPanel);
                // arama, rakip bulundu, oda kodu: sahne aynı yerde mi (kısa ekranda sığmayan hâl yer açabilir: yazılır, sorun sayılmaz)
                string hal = ""; foreach (var hh in new[] { "ara", "ara_bot", "bulunamadi", "oda_kod", "oda_hata", "agyok", "bulundu" }) { SaKur(ui, hh); yield return Bekle(6); for (int q = 0; q < 60 && ui.TaniSalonGecis; q++) yield return null; yield return Bekle(3); var y = ui.TaniSalonYer(); hal += " " + hh + " " + (y[0].height - ilk[0].height).ToString("F0") + "/" + ui.TaniSalonFazla.ToString("F0"); }
                rap.AppendLine("geçiş salon " + RB_AD[i] + " · " + kare + " kare · saat " + (saat ? "16 ms" : "gerçek") + " · sahne " + ilk[0].height.ToString("F0") + " · en büyük oynama " + enFark.ToString("F2") + " · en çok " + enSayfa + " sayfa · en az alt içerik %" + (enBos * 100).ToString("F0") + " · hâller (sahne farkı/taşan)" + hal + " · " + geSorun + " sorun" + (geIlk != null ? " · ilk: " + geIlk : ""));
                boy++; top += geSorun; af.TaniDt = -1; SaTemiz(ui);
            }
            rap.AppendLine("geçiş salon özet · " + boy + " boy · " + top + " sorun");
            Online.TurArkadas = null; UiKok.TaniSalon = false; SaLig(k0, mc0); Derece.Ben.enYuksekLig = en0; Ayar.dil = d0; Ayar.antrenman = an0; Ayar.reduce = r0; Guvenli.test = false; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
