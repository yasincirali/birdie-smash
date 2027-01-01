// Ekran okuyucu köprüsü (2026-12-26, tasarım şartnamesi erişilebilirlik bölümü). Etiketler Ekim'den beri öğelerde duruyordu (Erisim.Etiket)
// ama işletim sistemine hiç verilmiyordu: VoiceOver menüde tek bir öğe okumuyordu. Burada görünen sayfanın öğeleri Unity 6'nın
// AccessibilityHierarchy ağacına yazılır; okuyucu gezinir, çift dokunuş öğeye basar, iki parmak "z" hareketi geri döner.
//   · Okuyucu kapalıyken iş yok: yarım saniyede bir tek bayrak okunur, ağaç kurulmaz.
//   · Üstteki katman okunur: tören > alt sayfa > tam sayfa > sekme. Örtülen öğe ağaca girmez.
//   · Etiketsiz basılabilir öğe içindeki yazıyla, etiketsiz yazı kendisiyle okunur (açıklama cümleleri). Düğmenin içindeki yazı ikinci kez okunmaz.
//   · Kaydırılan listede görünmeyen öğe de ağaçtadır; odak gelince liste ona kayar.
//   · Sonuç kartı (IMGUI): Hud.SonucOku listesinden okunur ve basılır (ErisimSonuc, 2026-12-27).
//   · Maçta (IMGUI, Hud.cs) öğe yok: ekranın tamamı doğrudan dokunuşa açık tek düğüm (yalnız iOS), oyun bugünkü gibi oynanır.
// API 6000.0 belgesinden: AddNode, selected (6000.3'te adı invoked), dismissed, focusChanged, frameGetter, SendLayoutChanged/SendScreenChanged.
// Derleme kapısı Unity 2021 başvurusuyla koştuğu için Unity 6 kısmı #if içindedir; onu ekran turunun derlemesi denetler.
// Denetim: `ekran/kisa-erisim-*` (EkranTuruErisim.cs) her sayfanın okunacak listesini yazar, adsız düğme sayar, düğümden basar.
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
#if UNITY_6000_0_OR_NEWER
using UnityEngine.Accessibility;
#endif

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        readonly List<Erisim.Dugum> erListe = new List<Erisim.Dugum>(64);
        float erSon; int erBasKare; VisualElement erBasilacak, erOdak; bool erOdakYeni, erGeri; string erOdakAd;
        // Ekran turu okuyucu olmadan da ağacı kurdurur.
        public static bool ErisimZorla; public static string ErisimHata;

        // Şu an okunacak öğeler, üstteki katmandan, okuma sırasıyla.
        public List<Erisim.Dugum> ErisimListe()
        {
            erListe.Clear(); if (kok == null) return erListe;
            VisualElement toren = null; foreach (var v in kok.Children()) if (v.ClassListContains("seviye-ani")) toren = v;
            if (toren != null) { ErisimTopla(toren, null); return erListe; }
            if (gez.AcikAltSayfa != null && altKatman != null) { ErisimTopla(altKatman, null); return erListe; }
            bool tam = sayfa != null && sayfa.style.display == DisplayStyle.Flex;
            if (tam) ErisimTopla(sayfa, null); else { ErisimTopla(ust, null); ErisimTopla(icerik, null); }
            ErisimTopla(sekmeCubugu, null); return erListe;
        }
        void ErisimTopla(VisualElement e, string okunan)
        {
            if (e == null || e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.visibility == Visibility.Hidden || e.resolvedStyle.opacity < .05f || e is Katman && ((Katman)e).Kapali) return;   // Kapali: geçişte giden ekran
            var b = e.userData as ErisimBilgi; bool dolu = b != null && !string.IsNullOrEmpty(b.etiket); string rol = dolu ? b.rol : null;
            bool bas = rol == "dugme" || rol == "sekme" || rol == "kaydirici" || !dolu && Basilir(e) == e;
            if (dolu || bas || okunan == null && e is Label)
            {
                string ad = dolu ? b.etiket : bas ? ErisimYazi(e) : ((Label)e).text;
                ad = ad == null ? "" : ad.Replace("\u200B", "").TrimEnd(' ', '›').Trim();
                // Üst öğe zaten okunduysa içindeki düz yazı ikinci kez okunmaz; içteki düğme (ör. ana düğmedeki Zorluk) ayrı kalır, adı üstünkinde
                // geçiyorsa (paket kartındaki fiyat düğmesi) kalmaz.
                if ((okunan == null || bas && (ad.Length == 0 || !okunan.Contains(ad))) && (ad.Length > 0 || bas) && e.worldBound.width > 1 && e.worldBound.height > 1)
                    erListe.Add(new Erisim.Dugum { etiket = ad, rol = rol ?? (bas ? "dugme" : "metin"), deger = dolu ? b.deger : null, secili = dolu && b.secili, pasif = dolu && b.pasif, alan = e.worldBound, oge = e });
                okunan = ad;
            }
            if (rol == "kaydirici" || e is TextField) return;
            for (int i = 0; i < e.childCount; i++) ErisimTopla(e[i], okunan);
        }
        static string ErisimYazi(VisualElement e)
        {
            var s = new StringBuilder(); e.Query<Label>().ForEach(l => { if (!string.IsNullOrEmpty(l.text) && l.resolvedStyle.display != DisplayStyle.None) { if (s.Length > 0) s.Append(", "); s.Append(l.text); } });
            return s.ToString();
        }
        static ScrollView ErisimKaydir(VisualElement e) { return e.GetFirstAncestorOfType<ScrollView>(); }
        // Ekran pikseli, sol üst köken. Kaydırılan listenin dışında kalan öğe listenin kenarında bir çizgi olur (alt çubuğun üstüne binmesin).
        Rect ErisimCerceve(VisualElement e)
        {
            if (e == null || e.panel == null) return Rect.zero; var r = e.worldBound;
            for (var sv = ErisimKaydir(e); sv != null; sv = ErisimKaydir(sv))
            {
                var g = sv.contentViewport.worldBound;
                float x0 = Mathf.Clamp(r.xMin, g.xMin, g.xMax - 1), x1 = Mathf.Clamp(r.xMax, x0 + 1, g.xMax), y0 = Mathf.Clamp(r.yMin, g.yMin, g.yMax - 1), y1 = Mathf.Clamp(r.yMax, y0 + 1, g.yMax);
                r = Rect.MinMaxRect(x0, y0, x1, y1);
            }
            float pw = doc.rootVisualElement.layout.width; if (float.IsNaN(pw) || pw <= 0) return Rect.zero;
            float k = Screen.width / pw; return new Rect(r.x * k, r.y * k, r.width * k, r.height * k);
        }
        // Çift dokunuş: gerçek işaretçi olayı gönderilir, böylece ses, titreşim ve eylem parmakla basmakla aynı yoldan geçer.
        public bool ErisimBas(VisualElement e)
        {
            if (e == null || e.panel == null) return false;
            var tf = e as TextField ?? e.Q<TextField>(); if (tf != null) { tf.Focus(); return true; }
            var b = e.worldBound; var ek = e.panel.visualTree.worldBound;
            foreach (var k in new[] { new Vector2(.5f, .5f), new Vector2(.5f, .2f), new Vector2(.2f, .5f), new Vector2(.8f, .5f), new Vector2(.5f, .8f), new Vector2(.1f, .1f) })
            {
                var y = new Vector2(b.x + b.width * k.x, b.y + b.height * k.y); if (!ek.Contains(y)) continue;
                var p = e.panel.Pick(y); if (p == null || p != e && !e.Contains(p)) continue;
                var ayri = Basilir(p); if (ayri != null && ayri != e && e.Contains(ayri)) continue;   // içteki ayrı düğmeye denk gelen nokta
                var kokU = e.panel.visualTree;
                using (var o = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, mousePosition = y, button = 0, clickCount = 1 })) kokU.SendEvent(o);
                using (var o = PointerUpEvent.GetPooled(new Event { type = EventType.MouseUp, mousePosition = y, button = 0, clickCount = 1 })) kokU.SendEvent(o);
                return true;
            }
            return false;
        }
        public void ErisimKaydirici(VisualElement e, int yon)
        {
            var s = e as Slider; if (s == null) return; float adim = Mathf.Max(1, (s.highValue - s.lowValue) / 14f);
            s.value = Mathf.Clamp(s.value + yon * adim, s.lowValue, s.highValue);
            var b = e.userData as ErisimBilgi; if (b != null && b.deger != null) { int i = b.deger.IndexOf(' '); b.deger = Mathf.RoundToInt(s.value) + (i < 0 ? "" : b.deger.Substring(i)); }
        }

#if UNITY_6000_0_OR_NEWER
        AccessibilityHierarchy erAgac; int erImza, erYer; string erSayfa; bool erMac;
        readonly Dictionary<VisualElement, AccessibilityNode> erDugum = new Dictionary<VisualElement, AccessibilityNode>();
        public int ErisimDugumSay { get { return erAgac == null ? 0 : erAgac.rootNodes.Count; } }

        // Karede bir çağrılır (UiKok.Update başı); asıl iş 0,4 sn'de bir ve yalnız okuyucu açıkken.
        void ErisimAdim(bool menu)
        {
            if (erBasilacak != null && --erBasKare <= 0) { var h = erBasilacak; erBasilacak = null; ErisimBas(h); erSon = Time.unscaledTime + .15f; }
            if (erGeri) { erGeri = false; if (menu) Geri(); erSon = 0; }
            if (Time.unscaledTime < erSon) return; erSon = Time.unscaledTime + .4f;
            if (!ErisimZorla && !AssistiveSupport.isScreenReaderEnabled) { if (erAgac != null) ErisimSil(); if (root.HudKatman != null) root.HudKatman.OkuAcik = false; return; }
            var hd = root.HudKatman; bool sonuc = !menu && hd != null && root.ekran == Ekran.Bitti; if (hd != null) hd.OkuAcik = sonuc;
            if (sonuc && hd.SonucOku.Count > 0) { try { ErisimSonuc(hd); } catch (System.Exception x) { ErisimHata = x.Message; Debug.LogException(x); } return; }
            if (!menu && erSonIm != 0) { erSonIm = 0; erMac = false; }
            if (!menu) { if (!erMac) { try { ErisimMac(); } catch (System.Exception x) { ErisimHata = x.Message; erMac = true; Debug.LogException(x); } } return; }
            if (erOdakYeni) { erOdakYeni = false; ErisimGoster(erOdak); }
            var l = ErisimListe(); int im = 17, yer = 17;
            foreach (var d in l) unchecked
            {
                im = im * 31 + d.etiket.GetHashCode(); im = im * 31 + (d.deger != null ? d.deger.GetHashCode() : 0); im = im * 31 + d.rol.GetHashCode() + (d.secili ? 7 : 0) + (d.pasif ? 13 : 0); im = im * 31 + d.oge.GetHashCode();
                yer = yer * 31 + Mathf.RoundToInt(d.alan.x) * 7919 + Mathf.RoundToInt(d.alan.y); yer = yer * 31 + Mathf.RoundToInt(d.alan.width) * 7919 + Mathf.RoundToInt(d.alan.height);
            }
            if (erAgac != null && !erMac && im == erImza && AssistiveSupport.activeHierarchy == erAgac)
            {
                if (yer != erYer) { erYer = yer; erAgac.RefreshNodeFrames(); AssistiveSupport.notificationDispatcher.SendLayoutChanged(); }
                return;
            }
            erImza = im; erYer = yer; ErisimKur(l);
        }
        void ErisimKur(List<Erisim.Dugum> l)
        {
            var h = new AccessibilityHierarchy(); erDugum.Clear(); AccessibilityNode odak = null, ilk = null;
            foreach (var d in l)
            {
                var n = h.AddNode(d.etiket); var oge = d.oge; if (ilk == null) ilk = n;
                n.role = d.rol == "dugme" || d.rol == "sekme" ? AccessibilityRole.Button : d.rol == "baslik" ? AccessibilityRole.Header : d.rol == "resim" ? AccessibilityRole.Image : d.rol == "kaydirici" ? AccessibilityRole.Slider : AccessibilityRole.StaticText;
                n.state = (d.secili ? AccessibilityState.Selected : AccessibilityState.None) | (d.pasif ? AccessibilityState.Disabled : AccessibilityState.None);
                if (!string.IsNullOrEmpty(d.deger)) n.value = d.deger;
                n.frameGetter = () => ErisimCerceve(oge);
                // Olaylar yalnız not alır, iş bir sonraki karede: ağaç kendi olayı içinde yeniden kurulmasın.
                n.focusChanged += (nn, var_) => { if (var_) { erOdak = oge; erOdakAd = nn.label; erOdakYeni = true; } };
                n.dismissed += () => { erGeri = true; return true; };
                if (d.rol == "kaydirici") { n.incremented += () => { ErisimKaydirici(oge, 1); erSon = 0; }; n.decremented += () => { ErisimKaydirici(oge, -1); erSon = 0; }; }
                else if (n.role == AccessibilityRole.Button) n.selected += () => { ErisimGoster(oge); erBasilacak = oge; erBasKare = 3; return true; };
                erDugum[oge] = n;
            }
            // Odak: aynı öğe, sayfa yeniden kurulduysa aynı adlı öğe; yeni sayfa ya da alt sayfa açıldıysa onun başı.
            string ad = gez.sekme + "/" + gez.Ust; bool yeniSayfa = ad != erSayfa && gez.Ust != null; erSayfa = ad;
            if (!yeniSayfa && erOdak != null && !erDugum.TryGetValue(erOdak, out odak)) foreach (var d in l) if (d.etiket == erOdakAd) { odak = erDugum[d.oge]; break; }
            erAgac = h; erMac = false; h.RefreshNodeFrames(); AssistiveSupport.activeHierarchy = h;
            if (yeniSayfa) AssistiveSupport.notificationDispatcher.SendScreenChanged(ilk); else AssistiveSupport.notificationDispatcher.SendLayoutChanged(odak);
        }
        // Sonuç kartı (2026-12-27): IMGUI kartın yazıları ve düğmeleri (Hud.SonucOku). İlk açılışta odak sonuçta; düğmeler değişince (Ayrıntılar) ağaç yenilenir.
        int erSonIm;
        void ErisimSonuc(Hud hd)
        {
            var l = hd.SonucOku; int im = 23; foreach (var o in l) unchecked { im = im * 31 + o.ad.GetHashCode() + (o.dugme ? 7 : 0); im = im * 31 + Mathf.RoundToInt(o.yer.y / 4); } if (im == 0) im = 1; if (erAgac != null && im == erSonIm && AssistiveSupport.activeHierarchy == erAgac) return;
            bool ilk = erSonIm == 0; erSonIm = im; var h = new AccessibilityHierarchy(); erDugum.Clear(); erOdak = null; erSayfa = null; AccessibilityNode bas = null;
            foreach (var o in l)
            {
                var n = h.AddNode(o.ad); if (bas == null) bas = n; var yer = o.yer; string an = o.anahtar; n.role = o.dugme ? AccessibilityRole.Button : bas == n ? AccessibilityRole.Header : AccessibilityRole.StaticText;
                n.frameGetter = () => yer; if (o.dugme) n.selected += () => { hd.OkuBas(an); return true; };
            }
            erAgac = h; erMac = true; h.RefreshNodeFrames(); AssistiveSupport.activeHierarchy = h; if (ilk) AssistiveSupport.notificationDispatcher.SendScreenChanged(bas); else AssistiveSupport.notificationDispatcher.SendLayoutChanged(null);
        }
        // Maç ve duraklatma IMGUI: öğe adı yok. Ekranın tamamı dokunuşu oyuna geçirir (allowsDirectInteraction, yalnız iOS);
        // yoksa okuyucu açıkken kaydırma ve dokunma oyuna ulaşmaz, oyuncu maçtan çıkamaz.
        void ErisimMac()
        {
            var h = new AccessibilityHierarchy(); erDugum.Clear(); erOdak = null; erSayfa = null;
            var n = h.AddNode("Birdie Smash");
#if UNITY_IOS && !UNITY_EDITOR
            n.allowsDirectInteraction = true;   // belgede yalnız iOS; başka platformda yazılmaz (r1183: ekran turunda maç düğümü kurulmadı)
#endif
            n.frameGetter = () => new Rect(0, 0, Screen.width, Screen.height);
            erAgac = h; erMac = true; h.RefreshNodeFrames(); AssistiveSupport.activeHierarchy = h; AssistiveSupport.notificationDispatcher.SendScreenChanged(n);
        }
        void ErisimSil() { erSonIm = 0; if (AssistiveSupport.activeHierarchy == erAgac) AssistiveSupport.activeHierarchy = null; erAgac = null; erImza = 0; erMac = false; erDugum.Clear(); erOdak = null; erSayfa = null; }
#else
        public int ErisimDugumSay { get { return 0; } }
        void ErisimAdim(bool menu) { }
#endif
        void ErisimGoster(VisualElement e)
        {
            if (e == null || e.panel == null) return;
            for (var sv = ErisimKaydir(e); sv != null; sv = ErisimKaydir(sv)) { var g = sv.contentViewport.worldBound; var r = e.worldBound; if (r.yMin < g.yMin - 1 || r.yMax > g.yMax + 1 || r.xMin < g.xMin - 1 || r.xMax > g.xMax + 1) sv.ScrollTo(e); }
        }
    }
}
