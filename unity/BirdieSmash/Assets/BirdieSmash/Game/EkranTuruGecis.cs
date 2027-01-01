// Ekran turu: menü geçişleri (2027-01-01, yasin: "Dereceli oda ve arkadaşlara tıklayınca üstteki arena görseli resize olup tekrar yükleniyor";
// "her erkan geçişini yumuşak ve kalteli yapmak"). `ekran/kisa-gecissalon-*` → `-bskip gecissalon`.
//   · gecissalon: Çevrimiçi'nde üç sekme arasında gidip gelme, art arda hızlı dokunuş, arama ve rakip bulundu; on üç boyda. Her karede sahnenin
//     parçaları yerinde mi, figürün dokusu aynı mı, panelde en çok iki sayfa mı; bitince panel tek sayfa mı. Üç karede bir ekrandan okunur: sahnenin
//     (isim bandının üstü) tek pikseli bile değişmemeli. Figür donuk (Afis.TaniDt 0). Sonda "geçiş salon özet · N boy · M sorun".
//   · gecis, gecis1–3: bütün ekran geçişleri (sekmeler, tam sayfa açma ve geri, sayfadan sayfaya, alt sayfa, kenardan kaydırma, reklam bandı, art arda
//     dokunuş); gecis1–3 on üç boyu üç işe böler. Her karede ekran seyrek örneklenir: içerik iki uçtakinin yarısının altına düşmemeli (boş kare), tek
//     bir adım toplam değişimin yüzde 45'inden büyük olmamalı (kesme), bitince ekran baştan kurulan hâliyle aynı olmalı (artık yok).
// Bulutta bir kare yüzlerce ms sürer, geçiş bir karede biterdi: panelin saati turda kare başına 16 ms ilerletilir (PanelSaat; yansımayla, yalnız tur).
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
        // gecis turu: bitince artık kaldı mı; alt sayfa, kenar ve reklam bandı elle sürülür.
        public string TaniGecisArtik()
        {
            var b = new System.Text.StringBuilder(); int n = 0; if (gecisVar) b.Append(" geçiş bitmedi"); if (gcKopya != null) b.Append(" kopya duruyor");
            foreach (var k in sekmeKok) { if (k.resolvedStyle.display != DisplayStyle.None) n++; if (((Katman)k).Kapali || k.ClassListContains("cikis") || k.ClassListContains("giris")) b.Append(" sekme temizlenmedi"); }
            bool sekmede = gez.Derinlik - (gez.AcikAltSayfa != null ? 1 : 0) == 0; if (n != (sekmede ? 1 : 0)) b.Append(" " + n + " sekme açık");
            var oteki = sayfa == sayfaA ? sayfaB : sayfaA; if (oteki.childCount > 0 || oteki.resolvedStyle.display != DisplayStyle.None) b.Append(" öteki sayfa dolu");
            if (sekmeCubugu.ClassListContains("cikis") || sekmeCubugu.ClassListContains("giris") || Mathf.Abs(alan.resolvedStyle.translate.y) > .1f) b.Append(" çubuk ya da alan oturmadı"); return b.ToString();
        }
        public void TaniAltKapat() { AltKapatKay(); }
        public void TaniSayfa(string s) { SayfaAc(s); }
        public void TaniKenar(float x) { if (x == 0) { kenarX = 0; kenarDx = 0; kenarHiz = 0; kenarT = Time.realtimeSinceStartup; kenarSurukle = false; } else if (x < 0) KenarBirak(); else KenarSurukle(x); }
        public void TaniBant(bool ac) { seritAcildi = ac; if (reklamEl != null) reklamEl.style.height = ac ? Bant : 0f; }
        public bool TaniBas(string etiket) { var d = ErisimListe().Find(x => x.etiket != null && x.etiket.StartsWith(etiket)); return d.oge != null && ErisimBas(d.oge); }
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

        // ---- bütün ekran geçişleri ----
        const int GE_N = 96; static readonly Color32 GE_ZEMIN = new Color32(0x12, 0x35, 0x76, 255);
        // Ekranın seyrek örneği: GE_N sütun, en boya göre satır; her nokta 2×2 pikselin ortalaması.
        Color32[] GeOrnek(out float dolu, Texture2D[] serit, int sx, int sy)
        {
            int w, h; var p = GeOku(out w, out h); int sut = GE_N, sat = Mathf.RoundToInt(GE_N * (float)h / w); var o = new Color32[sut * sat]; int n = 0;
            for (int y = 0; y < sat; y++) for (int x = 0; x < sut; x++)
            {
                int px = Mathf.Min(w - 2, (int)((x + .5f) * w / sut)), py = Mathf.Min(h - 2, (int)((y + .5f) * h / sat)); Color32 a = p[py * w + px], b = p[py * w + px + 1], c = p[(py + 1) * w + px], d = p[(py + 1) * w + px + 1];
                var k = o[y * sut + x] = new Color32((byte)((a.r + b.r + c.r + d.r) / 4), (byte)((a.g + b.g + c.g + d.g) / 4), (byte)((a.b + b.b + c.b + d.b) / 4), 255); if (Mathf.Abs(k.r - GE_ZEMIN.r) + Mathf.Abs(k.g - GE_ZEMIN.g) + Mathf.Abs(k.b - GE_ZEMIN.b) > 40) n++;
            }
            dolu = n / (float)o.Length; if (serit != null && serit[0] != null) { var im = serit[0]; int G = im.width / 10, H = Mathf.Min(G * h / w, GE_H); for (int y = 0; y < H; y++) for (int x = 0; x < G - 4; x++) im.SetPixel(sx * G + x, im.height - 1 - (sy * GE_H + H - 1 - y), p[Mathf.Min(h - 1, y * h / H) * w + Mathf.Min(w - 1, x * w / (G - 4))]); } return o;
        }
        const int GE_H = 340;
        // İki örneğin farkı, 4×4 noktalık öbek ortalamalarıyla: kayan ince yazı tam değişim sayılmasın.
        static float GeFark(Color32[] a, Color32[] b)
        {
            if (a.Length != b.Length) return 999; double t = 0; int n = 0, sat = a.Length / GE_N;
            for (int y = 0; y + 4 <= sat; y += 4) for (int x = 0; x + 4 <= GE_N; x += 4) { int r = 0, g = 0, m = 0; for (int q = 0; q < 16; q++) { int i = (y + q / 4) * GE_N + x + q % 4; r += a[i].r - b[i].r; g += a[i].g - b[i].g; m += a[i].b - b[i].b; } t += Mathf.Abs(r) + Mathf.Abs(g) + Mathf.Abs(m); n++; }
            return (float)(t / 48 / Mathf.Max(1, n));
        }
        IEnumerator GeIlerle(int n) { for (int i = 0; i < n; i++) { PanelSaat.Ilerle(16); yield return null; } }
        IEnumerator GecisTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("geçiş: menü ya da afiş yok"); yield break; }
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            var af = root.afis; int yw = Screen.width, yh = Screen.height, bol = kip.Length > 5 ? kip[5] - '0' : 0, boy = 0, top = 0; bool an0 = Ayar.antrenman, r0 = Ayar.reduce; string d0 = Ayar.dil; int w0 = Ayar.wins; var p0 = Ayar.ilerleme;
            Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Ayar.wins = 10; Ayar.ilerleme = IleriOyuncu(); Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; UiKok.TaniSalon = true;
            for (int i = 0; i < RB_AD.Length; i++)
            {
                if (bol > 0 && i % 3 != bol - 1) continue; yield return SaBoy(i); if (!saBoyOldu) continue; bool resim = RB_AD[i] == "320x568" || RB_AD[i] == "402x874" || RB_AD[i] == "820x1180"; geSorun = 0; geIlk = null; af.TaniDt = 0;
                ui.Kirlet(); root.AnaMenu(); float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 1.2f) yield return null; bool saat = PanelSaat.Kur(ui.TaniPanel);
                // Dolap'ın vitrini ilk girişte döner: bir kez gezilir ki ölçüde yalnız geçiş kalsın
                foreach (var q in new[] { Sekme.Soyunma, Sekme.Kariyer, Sekme.Atolye, Sekme.Profil, Sekme.Oyna }) { ui.SekmeAc(q); yield return GeIlerle(20); }
                var ad = new List<string>(); var is_ = new List<System.Action>(); System.Action<string, System.Action> ek = (a, b) => { ad.Add(a); is_.Add(b); };
                ek("oyna>kariyer", () => ui.SekmeAc(Sekme.Kariyer)); ek("kariyer>şampiyon", () => { if (!ui.TaniBas(L.T(Ayar.YolAd))) GeHata("şampiyon yolu düğmesi bulunamadı"); }); ek("şampiyon>turlar", () => { if (!ui.TaniBas(L.T("Turlar"))) GeHata("turlar düğmesi bulunamadı"); });
                ek("kariyer>dolap", () => ui.SekmeAc(Sekme.Soyunma)); ek("dolap>atölye", () => ui.SekmeAc(Sekme.Atolye)); ek("atölye>profil", () => ui.SekmeAc(Sekme.Profil)); ek("profil>dükkân", () => ui.DukkanAc()); ek("dükkân>geri", () => ui.Geri()); ek("profil>oyna", () => ui.SekmeAc(Sekme.Oyna));
                ek("oyna>ayarlar", () => ui.AyarlarAc()); ek("ayarlar>lisanslar", () => ui.TaniSayfa(Gezinti.LISANS)); ek("lisanslar>geri", () => ui.Geri()); ek("ayarlar>geri", () => ui.Geri());
                ek("oyna>çevrimiçi", () => { ui.OnlineSekmeAc(0); ui.ArkadasAc(); }); ek("çevrimiçi>geri", () => ui.Geri()); ek("oyna>hızlı maç", () => ui.HizliMacAc()); ek("hızlı maç>kapat", () => ui.TaniAltKapat());
                ek("bant: oyna>kariyer", () => ui.SekmeAc(Sekme.Kariyer)); ek("bant: kariyer>oyna", () => ui.SekmeAc(Sekme.Oyna)); ek("bant: oyna>ayarlar", () => ui.AyarlarAc()); ek("bant: ayarlar>geri", () => ui.Geri());
                Texture2D[] sr = { resim ? new Texture2D(1500, GE_H * (ad.Count + 2), TextureFormat.RGB24, false) : null }; var satir = new System.Text.StringBuilder(); float enAdim = 0, enBos = 1, enArtik = 0;
                for (int g = 0; g < ad.Count; g++)
                {
                    bool bant = ad[g].StartsWith("bant"); ui.TaniBant(bant); if (bant && !ad[g - 1].StartsWith("bant")) yield return GeIlerle(24);
                    yield return new WaitForEndOfFrame(); float d0_, d1 = 1, dk = 1; var a = GeOrnek(out d0_, sr, 0, g); var kare = new List<Color32[]> { a }; var dl = new List<float> { d0_ }; is_[g]();
                    for (int k = 0; k < 24; k++) { PanelSaat.Ilerle(16); yield return null; yield return new WaitForEndOfFrame(); float d; int ss = k < 4 ? k : k == 6 ? 4 : k == 9 ? 5 : k == 12 ? 6 : k == 17 ? 7 : -1; kare.Add(GeOrnek(out d, ss >= 0 ? sr : null, 1 + ss, g)); dl.Add(d); }
                    string artik = ui.TaniGecisArtik(); if (artik != "") GeHata(ad[g] + ":" + artik); yield return GeIlerle(6); float ts = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - ts < .4f) yield return null;
                    yield return new WaitForEndOfFrame(); var son = GeOrnek(out d1, sr, 9, g); kare.Add(son); float toplam = Mathf.Max(1f, GeFark(a, son)), adim = 0; int adimK = 0; for (int k = 1; k < kare.Count; k++) { float f = GeFark(kare[k], kare[k - 1]) / toplam; if (f > adim) { adim = f; adimK = k; } }
                    int bosK = 0; for (int k = 1; k < dl.Count; k++) if (dl[k] < dk * Mathf.Min(d0_, d1)) { dk = dl[k] / Mathf.Max(.001f, Mathf.Min(d0_, d1)); bosK = k; }
                    ui.Kirlet(); yield return GeIlerle(20); ts = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - ts < .5f) yield return null; yield return new WaitForEndOfFrame(); float bosver; float fk = GeFark(son, GeOrnek(out bosver, null, 0, 0));
                    if (fk > 2 && sr[0] != null) { yield return new WaitForEndOfFrame(); int fw, fh; var fp = GeOku(out fw, out fh); var fb = new Texture2D(fw, fh, TextureFormat.RGBA32, false); fb.SetPixels32(fp); fb.Apply(); File.WriteAllBytes(Path.Combine(dir, "kurulu_" + RB_AD[i] + "_" + g + ".png"), fb.EncodeToPNG()); Destroy(fb); }
                    enAdim = Mathf.Max(enAdim, adim); enBos = Mathf.Min(enBos, dk); enArtik = Mathf.Max(enArtik, fk);
                    float esik = ad[g] == "hızlı maç>kapat" ? .62f : .45f;   // kayan alt sayfa resimli: bir karelik kayma bile noktaların yarısını değiştirir (r1543, kareler yumuşak)
                    if (adim > esik && sr[0] != null)
                    {   // kesmenin iki yanındaki ikişer kare, örnek boyunda
                        int sat = a.Length / GE_N; var tn = new Texture2D(GE_N * 5, sat, TextureFormat.RGBA32, false); for (int q = 0; q < 5; q++) { int kn = Mathf.Clamp(adimK - 2 + q, 0, kare.Count - 1); if (kare[kn].Length == a.Length) tn.SetPixels32(q * GE_N, 0, GE_N, sat, kare[kn]); }
                        tn.Apply(); File.WriteAllBytes(Path.Combine(dir, "kesme_" + RB_AD[i] + "_" + g + ".png"), tn.EncodeToPNG()); Destroy(tn);
                    }
                    if (adim > esik) GeHata(ad[g] + ": kesme, kare " + adimK + " toplamın %" + (adim * 100).ToString("F0")); if (dk < .5f) GeHata(ad[g] + ": boş kare " + bosK + " içerik %" + (dk * 100).ToString("F0")); if (fk > 2.5f) GeHata(ad[g] + ": bitiş kurulu hâlden farklı " + fk.ToString("F1"));
                    satir.Append(" | " + ad[g] + " adım %" + (adim * 100).ToString("F0") + "@" + adimK + " içerik %" + (dk * 100).ToString("F0") + " son " + fk.ToString("F1"));
                }
                ui.TaniBant(false); yield return GeIlerle(20);
                // kenardan kaydırıp geri: bırakınca alttaki ekran yerinde mi (Ayarlar ve Çevrimiçi, ikisi de Oyna'nın üstünde)
                foreach (var hedef in new[] { "ayarlar", "çevrimiçi" })
                {
                    if (hedef == "ayarlar") ui.AyarlarAc(); else { ui.OnlineSekmeAc(0); ui.ArkadasAc(); } yield return GeIlerle(30); float pw = ui.TaniPanel.visualTree.layout.width; ui.TaniKenar(0); Color32[] onc = null; float bv, kes = 0; int kesK = 0;
                    for (int k = 1; k <= 8; k++) { ui.TaniKenar(pw * .1f * k); yield return GeIlerle(1); } ui.TaniKenar(-1);
                    for (int k = 0; k < 30; k++) { PanelSaat.Ilerle(16); yield return null; yield return new WaitForEndOfFrame(); int ss = k < 3 ? k : k < 24 && k % 3 == 2 ? 2 + k / 3 : -1; if (ss > 9) ss = -1; var o = GeOrnek(out bv, ss >= 0 ? sr : null, Mathf.Max(0, ss), ad.Count + (hedef == "ayarlar" ? 0 : 1)); if (onc != null && k > 2) { float f = GeFark(o, onc); if (f > kes) { kes = f; kesK = k; } } onc = o; }
                    string artik = ui.TaniGecisArtik(); if (artik != "") GeHata("kenar " + hedef + ":" + artik); satir.Append(" | kenar " + hedef + " en büyük kare farkı " + kes.ToString("F1") + "@" + kesK); if (kes > 14) GeHata("kenar " + hedef + ": sıçrama " + kes.ToString("F1"));
                }
                // art arda dokunuş: her biri bir öncekinin geçişi bitmeden
                foreach (var hz in new System.Action[] { () => ui.SekmeAc(Sekme.Kariyer), () => ui.SekmeAc(Sekme.Oyna), () => ui.SekmeAc(Sekme.Soyunma), () => ui.SekmeAc(Sekme.Oyna), () => ui.AyarlarAc(), () => ui.TaniSayfa(Gezinti.LISANS), () => ui.Geri(), () => ui.Geri(), () => ui.ArkadasAc(), () => ui.Geri(), () => ui.ArkadasAc(), () => ui.OnlineSekmeAc(2), () => ui.Geri(), () => ui.SekmeAc(Sekme.Profil), () => ui.SekmeAc(Sekme.Atolye), () => ui.HizliMacAc(), () => ui.Geri(), () => ui.SekmeAc(Sekme.Oyna) }) { hz(); yield return GeIlerle(3); }
                yield return GeIlerle(30); { string artik = ui.TaniGecisArtik(); if (artik != "") GeHata("art arda dokunuş:" + artik); float bv; yield return new WaitForEndOfFrame(); var x1 = GeOrnek(out bv, null, 0, 0); ui.Kirlet(); yield return GeIlerle(20); float ts = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - ts < .5f) yield return null; yield return new WaitForEndOfFrame(); float f = GeFark(x1, GeOrnek(out bv, null, 0, 0)); satir.Append(" | art arda son " + f.ToString("F1")); if (f > 3.5f) GeHata("art arda dokunuş: bitiş farklı " + f.ToString("F1")); }
                if (saat) PanelSaat.Birak(ui.TaniPanel); if (sr[0] != null) { sr[0].Apply(); File.WriteAllBytes(Path.Combine(dir, "gecis_" + RB_AD[i] + ".png"), sr[0].EncodeToPNG()); Destroy(sr[0]); }
                rap.AppendLine("geçiş " + RB_AD[i] + " · saat " + (saat ? "16 ms" : "gerçek") + " · en büyük adım %" + (enAdim * 100).ToString("F0") + " · en az içerik %" + (enBos * 100).ToString("F0") + " · bitiş farkı " + enArtik.ToString("F1") + " · " + geSorun + " sorun" + (geIlk != null ? " · ilk: " + geIlk : "") + satir); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
                boy++; top += geSorun; af.TaniDt = -1;
            }
            rap.AppendLine("geçiş özet · " + boy + " boy · " + top + " sorun");
            UiKok.TaniSalon = false; Ayar.dil = d0; Ayar.antrenman = an0; Ayar.reduce = r0; Ayar.wins = w0; Ayar.ilerleme = p0; Guvenli.test = false; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
