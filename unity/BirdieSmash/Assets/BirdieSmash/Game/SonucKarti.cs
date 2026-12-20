// Görsel sonuç kartı (2026-12-20, öneri belgesi #4; yasin "Hepsine başla"). Önce paylaşım yalnız Günün maçında iki satır yazıydı
// (GameRoot.GunlukPaylas). Şimdi kariyer tur finali, lig terfisi, ralli ya da smaç rekoru ve Günün maçında maç sonu kartındaki
// Paylaş simgesi 1080 × 1350 (4:5, sosyal akışların dikey oranı) bir resim üretir ve sistem paylaş sayfasına resim + tek satır verir.
// Kartta: anın adı (Tur şampiyonu, Terfi, Yeni rekor, Günün maçı), skor (sen limon, rakip mercan: §8.1 rol renkleri), en uzun
// ralli, en hızlı smaç (km/s), senin tam boy oyuncun (Dolap'taki kıyafetin, Portre.TamBoy), rakibin tam boy figürü ve adı, logo.
// Kişisel bilgi yok: oyuncunun Game Center adı, kimliği, cihaz bilgisi yazılmaz; online rakibin adı da (başka bir gerçek kişi)
// "Rakip" diye geçer. Çizim UI Toolkit'le ayrı bir panelde RenderTexture'a (ekranda görünmez), sonra PNG. Yazı tipi menüyle aynı
// (Nunito, sayılar Baloo; Asya dillerinde panel yedek listesi, L.YedekKur). Renkler arayüz tasarım dili §8.1 (Stadyum Pop).
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class SonucKarti
    {
        public const int EN = 1080, BOY = 1350;
        public class Veri
        {
            public string an, yer, rakipAd, ralliEt, ralliDeger, smacEt, smacDeger; public int skorBen, skorRakip; public bool kazandi;
            public Style rakip;
        }
        static readonly Color INK = Kit.Hex("#2659BE"), INK_ALT = Kit.Hex("#163C8E"), CAM = new Color(.09f, .25f, .60f, .80f), SUN = Kit.Hex("#FFC93C"),
            MUREKKEP = Kit.Hex("#1B2340"), LIMON = Kit.Hex("#C9EE4B"), MERCAN = Kit.Hex("#E99BFF"), MU = Kit.Hex("#D6E2FF");
        public static bool Calisiyor { get; private set; }

        // Kartı çizer, PNG'yi yola yazar; bitti(yol ya da null) çağrılır. Ekran turu da kullanır (paylaşmadan).
        public static IEnumerator Ciz(Veri v, string yol, System.Action<string> bitti)
        {
            if (Calisiyor) { if (bitti != null) bitti(null); yield break; }
            Calisiyor = true; GameObject go = null; PanelSettings ps = null; RenderTexture rt = null, benT = null, rakT = null; Texture2D zemin = null, oku = null; string sonuc = null;
            try
            {
                benT = Portre.TamBoy(true, null, 440); rakT = v.rakip != null ? Portre.TamBoy(false, v.rakip, 400) : null;
                rt = new RenderTexture(EN, BOY, 24, RenderTextureFormat.ARGB32) { name = "sonuc_karti" }; rt.Create();
                var kaynak = Resources.Load<PanelSettings>("ui/PanelSettings");   // Editor'de üretilen varlık UI gölgelendirici başvurusunu taşır (UiKok.Panel)
                ps = kaynak != null ? Object.Instantiate(kaynak) : ScriptableObject.CreateInstance<PanelSettings>();
                if (ps.themeStyleSheet == null) { var tema = Resources.Load<ThemeStyleSheet>("ui/tema"); if (tema != null) ps.themeStyleSheet = tema; }
                ps.targetTexture = rt; ps.scaleMode = PanelScaleMode.ConstantPixelSize; ps.scale = 1; ps.clearColor = true; ps.colorClearValue = INK; ps.sortingOrder = -50;
                L.YedekKur(ps);
                go = new GameObject("sonuc_karti"); go.SetActive(false); var doc = go.AddComponent<UIDocument>(); doc.panelSettings = ps; go.SetActive(true);
                zemin = new Texture2D(1, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int i = 0; i < 128; i++) zemin.SetPixel(0, i, Color.Lerp(INK_ALT, INK, i / 127f)); zemin.Apply();
                Kur(doc.rootVisualElement, v, zemin, benT, rakT);
            }
            catch (System.Exception e) { Debug.LogWarning("Birdie Smash sonuç kartı kurulamadı: " + e.Message); Temizle(go, ps, rt, benT, rakT, zemin, null); Calisiyor = false; if (bitti != null) bitti(null); yield break; }
            // Panel RT'ye kendi döngüsünde çizer: iki kare + kare sonu (yerleşim ve çizim).
            yield return null; yield return null; yield return new WaitForEndOfFrame();
            try
            {
                var eski = RenderTexture.active; RenderTexture.active = rt;
                oku = new Texture2D(EN, BOY, TextureFormat.RGB24, false); oku.ReadPixels(new Rect(0, 0, EN, BOY), 0, 0); oku.Apply(); RenderTexture.active = eski;
                File.WriteAllBytes(yol, oku.EncodeToPNG()); sonuc = yol;
            }
            catch (System.Exception e) { Debug.LogWarning("Birdie Smash sonuç kartı yazılamadı: " + e.Message); }
            Temizle(go, ps, rt, benT, rakT, zemin, oku); Calisiyor = false;
            if (bitti != null) bitti(sonuc);
        }
        static void Temizle(GameObject go, PanelSettings ps, RenderTexture rt, RenderTexture a, RenderTexture b, Texture2D z, Texture2D o)
        {
            if (go != null) Object.Destroy(go); if (ps != null) Object.Destroy(ps);
            foreach (var r in new[] { rt, a, b }) if (r != null) { r.Release(); Object.Destroy(r); }
            if (z != null) Object.Destroy(z); if (o != null) Object.Destroy(o);
        }

        static Font govde, kalin, sayi;
        static void Fontlar() { if (govde == null) govde = Resources.Load<Font>("fonts/Nunito-SemiBold"); if (kalin == null) kalin = Resources.Load<Font>("fonts/Nunito-ExtraBold"); if (sayi == null) sayi = Resources.Load<Font>("fonts/Baloo2-ExtraBold"); }
        static VisualElement Kutu(VisualElement ust, float x, float y, float w, float h)
        {
            var e = new VisualElement(); var s = e.style; s.position = Position.Absolute; s.left = x; s.top = y; s.width = w; s.height = h; ust.Add(e); return e;
        }
        static Label Yazi(VisualElement ust, string t, float x, float y, float w, float h, int boy, Color c, Font f, TextAnchor hiza)
        {
            var l = new Label(t); var s = l.style; s.position = Position.Absolute; s.left = x; s.top = y; s.width = w; s.height = h;
            s.fontSize = boy; s.color = c; s.unityTextAlign = hiza; s.whiteSpace = WhiteSpace.NoWrap; s.overflow = Overflow.Hidden;
            s.marginLeft = s.marginRight = s.marginTop = s.marginBottom = 0; s.paddingLeft = s.paddingRight = s.paddingTop = s.paddingBottom = 0;
            // Asya dillerinde Nunito/Baloo'da harf yok: panelin yedek listesi çizer (L.YedekKur); Latin yazıda tasarımın yazı tipi.
            if (f != null && L.DilFont() == null) s.unityFontDefinition = FontDefinition.FromFont(f); else if (L.DilFont() != null) s.unityFontDefinition = FontDefinition.FromFont(L.DilFont());
            ust.Add(l); return l;
        }
        static void Resim(VisualElement ust, Texture t, float x, float y, float w, float h)
        {
            if (t == null) return; var i = new Image { image = t, scaleMode = ScaleMode.ScaleToFit }; var s = i.style; s.position = Position.Absolute; s.left = x; s.top = y; s.width = w; s.height = h; ust.Add(i);
        }
        static void Koseler(IStyle s, float r) { s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = r; }

        static void Kur(VisualElement kok, Veri v, Texture2D zemin, Texture ben, Texture rakip)
        {
            Fontlar(); kok.style.position = Position.Absolute; kok.style.left = 0; kok.style.top = 0; kok.style.width = EN; kok.style.height = BOY;
            var z = new Image { image = zemin, scaleMode = ScaleMode.StretchToFill }; z.style.position = Position.Absolute; z.style.left = 0; z.style.top = 0; z.style.width = EN; z.style.height = BOY; kok.Add(z);
            // üst şerit: logo + marka adı solda, anın çipi sağda
            Resim(kok, Resources.Load<Texture2D>("logo"), 56, 48, 104, 104);
            Resim(kok, Resources.Load<Texture2D>("ui/marka_ad"), 172, 66, 300, 68);
            if (!string.IsNullOrEmpty(v.an))
            {
                float cw = 470; var cip = Kutu(kok, EN - 56 - cw, 66, cw, 68); cip.style.backgroundColor = SUN; Koseler(cip.style, 34);
                Yazi(cip, v.an, 24, 0, cw - 48, 68, 34, MUREKKEP, kalin, TextAnchor.MiddleCenter);
            }
            // oyuncular: sen solda önde, rakip sağda biraz geride (Oyna afişinin dizilişi)
            Resim(kok, rakip, 600, 200, 420, 630);
            Resim(kok, ben, 50, 170, 470, 705);
            Yazi(kok, L.T("Sen"), 60, 870, 440, 52, 38, LIMON, kalin, TextAnchor.MiddleCenter);
            if (!string.IsNullOrEmpty(v.rakipAd)) Yazi(kok, v.rakipAd, 600, 870, 420, 52, 38, MERCAN, kalin, TextAnchor.MiddleCenter);
            // skor
            Yazi(kok, v.skorBen.ToString(), 60, 920, 420, 200, 180, LIMON, sayi, TextAnchor.MiddleRight);
            Yazi(kok, "–", 480, 920, 120, 200, 150, Color.white, sayi, TextAnchor.MiddleCenter);
            Yazi(kok, v.skorRakip.ToString(), 600, 920, 420, 200, 180, MERCAN, sayi, TextAnchor.MiddleLeft);
            // iki istatistik kutusu (cam yüzey .80: resim üstündeki kart kuralı, §6.1)
            bool iki = !string.IsNullOrEmpty(v.smacDeger); float kw = iki ? 470 : 600, ky = 1124, kh = 140;
            float x1 = iki ? 56 : (EN - kw) / 2;
            KutuYaz(kok, x1, ky, kw, kh, v.ralliEt, v.ralliDeger);
            if (iki) KutuYaz(kok, EN - 56 - kw, ky, kw, kh, v.smacEt, v.smacDeger);
            if (!string.IsNullOrEmpty(v.yer)) Yazi(kok, v.yer, 56, 1284, EN - 112, 44, 32, MU, govde, TextAnchor.MiddleCenter);
        }
        static void KutuYaz(VisualElement kok, float x, float y, float w, float h, string et, string deger)
        {
            var k = Kutu(kok, x, y, w, h); k.style.backgroundColor = CAM; Koseler(k.style, 28);
            Yazi(k, et, 28, 16, w - 56, 40, 30, MU, govde, TextAnchor.MiddleCenter);
            Yazi(k, deger, 28, 54, w - 56, 76, 62, Color.white, sayi, TextAnchor.MiddleCenter);
        }
    }
}
