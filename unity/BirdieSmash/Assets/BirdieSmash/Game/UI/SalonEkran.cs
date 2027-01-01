// Çevrimiçi sayfası "Salon" (2026-12-27, yasin: "online oyna menusunu de designini iyileştirmeliyiz … modern ve kullanışlı göze de hitap
// eden ui ve ux", seçimi "Salon", ardından "atmosferi daha profesyonel ve rekabetçi hale getirmeliyiz göz alıcı da olmalı"). Eskisi alttan
// açılan sayfaydı: karakter yoktu, aynı bilgi iki kez yazıyordu, rakip bulununca hiçbir an yaşanmadan maça geçiliyordu. Şimdi tam sayfa:
//   · Sahne (üst yarı): final gecesi salonu, ışığı "Mavi final" (yasin'in seçimi). k3_salon: Blender'da çizilmiş, ışıkları pişmiş tek resim, rakibin
//     köşesi karanlık; k3_salon_rakip: o köşenin ışıkları açık hâli (yalnız sağ parça), üstüne açılır. Solda SENİN karakterin, Oyna'daki rekabet sahnesinin aynı canlı figürü (Afis; Dolap'ta giydiğin her şeyle, raket omuzda).
//     Sağ köşe rakibin: kim olduğu bilinmezken arkadan ışık alan karanlık bir beden (k3_salon_golge). Yüz ya da ad uydurulmaz.
//   · Büyük ekran: sahnenin ortasındaki panoda ligin arması, aramada "?", rakip bulununca "VS".
//   · Plakalar: sen limon, rakip orkide (tasarım dili §8). Altında üç işin kapsülü (Dereceli · Oda · Arkadaşlar), işin paneli ve tek sarı eylem.
//   · Rakip bulundu: ışık onun köşesine vurur, rakibin GERÇEK kartındaki görünüşü (Style.kart → PlayerView.RakipMenu) kürsüye çıkar; lig, kupa
//     ve seviye karşılaştırılır, dereceli maçta kazanınca/kaybedince değişecek kupa Core/Lig'den hesaplanır. BULUNDU_SN sonra maça geçilir.
//     Maç paketleri bu sırada kaybolmaz: Core/Oturum maç kurulana kadar gelenleri tutar (erken).
// 2027-01-01 (yasin: "Dereceli oda ve arkadaşlara tıklayınca üstteki arena görseli resize olup tekrar yükleniyor ... smooth bir deneyim sunalım"):
// alt panel içeriği kadardı, sahne kalan yeri alıyordu: her sekmede başka boy, her değişimde bütün sahne yeniden ölçekleniyor ve figürün dokusu
// yeniden kuruluyordu. Artık panelin boyu sayfa açılırken bir kez belli olur (SalonBoyKur: en uzun hâller), sekme ve durum değişince yalnız
// alttaki sayfa kısa bir çapraz geçişle değişir (SalonSayfaAc); uzun listeler o boyun içinde kayar.
// Akıcılık: sahnede her karede çalışan kod yok. Hareket yalnız opaklık, kayma, dönme ve ölçek geçişleri (USS); canlı figür Oyna sahnesiyle
// aynı kamera, aynı doku, aynı basamak bütçesi ve ikisi hiçbir zaman birlikte çizmez. Hareketi azaltta ışıklar kıpırdamaz, figür durur.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // ---- sahnenin ölçüleri (tool/gorsel/salon/oyun.py aynı sayılarla çizer, doku.py keser) ----
        // SL_H: Afis ölçek kutusunun yüksekliği = 1. Resim bu kutunun üstünde SL_UST kadar daha uzar (uzun ekranda tavan), eni SL_EN.
        const float SL_EN = 1.6f, SL_UST = .25f, BULUNDU_SN = 2.6f; float SL_PLAKA { get { return K > 1.15f ? 64 : 52; } }   // büyük yazıda isim bandı bir boy yükselir
static readonly Rect SL_PANO = new Rect(-.166f, .231f, .332f, .164f);   // büyük ekranın içi: x ortadan, y kutunun tepesinden (kutu yüksekliği = 1)
        static readonly Rect SL_RAKIP = new Rect(-.13f, -.25f, .93f, 1.25f), SL_GOLGE = new Rect(-.125f, .27f, .475f, .585f);   // sağ köşenin ışıklı parçası ve karanlıktaki beden (doku.py yazar)
        VisualElement slSahne, slKat, slPano, slPanel, slEylem, slSeg, slIsik, slAltKat, slIc, slGov, slSayfa, slGiden; Image slKoyu, slAcik, slGolge, slFigur; Label slPanoYazi, slVs; Image slPanoArma; VisualElement slBasi;
        VisualElement slPlakaBen, slPlakaRak; Label slAd, slAlt, slBenAd, slBenAlt; Image slRakArma, slBenArma;
        bool slBulundu, slAgYok; float slBulunduT; System.Action slBasla; Oturum slOturum; string slNot; bool slSiraAcik, slSezonAcik;
        static readonly Dictionary<string, Texture2D> slDoku = new Dictionary<string, Texture2D>();
        public bool SalonAcik { get { return gez.Acik(Gezinti.ARKADAS); } }

        void SalonKur(VisualElement p)
        {
            if (!Ugs.Bayrak) onlineSekme = 2;
            arkListe = null; ugsKab = null; onlineAlt = null; ugsSayac = null;
            var s = new VisualElement(); s.AddToClassList("salon"); p.Add(s);
            SalonSahneKur(s);
            SayfaBasi(s, "Çevrimiçi"); { var b = s.Q(null, "sayfa-basi"); slBasi = b; if (b != null) b.AddToClassList("salon-basi"); }
            var alt = slAltKat = new VisualElement(); alt.AddToClassList("salon-alt"); s.Add(alt); alt.style.paddingBottom = altBosluk + (Kisa ? 8 : 16);
            slIc = new VisualElement(); slIc.AddToClassList("salon-ic"); alt.Add(slIc); slSeg = null; if (Ugs.Bayrak) SalonSekmeKur(slIc);
            slGov = new VisualElement(); slGov.AddToClassList("salon-gov"); slIc.Add(slGov); slSayfa = slGiden = null; slHal = null; if (slSeg != null) SalonBoyKur();
            slAgYok = AgYok(); SalonYenile(); SalonIzle(s);
        }
        // ---- alt panel: sabit boy, içinde değişen sayfa ----
        // Boy: listesi olmayan hâllerin en uzunu. Görünmeyen örnekleri bir kez akışa konur, yerleşim en uzununu kendisi bulur; boy öğrenilince örnekler
        // kalkar ve aynı ekran/dil/yazı için saklanır. Yalnız bir sekme varsa (Ugs kapalı) panel eskisi gibi içeriği kadardır.
        static string slBoyAnah; static float slBoy; int slOlc; string slHal;   // slOlc: 0 gerçek sayfa; 1 dereceli, 2 oda, 3 oda açık, 4 rakip bulunamadı (örnek)
        void SalonBoyKur()
        {
            float pw, ph; PanelBoyu(out pw, out ph); string anah = pw.ToString("F0") + "x" + ph.ToString("F0") + "|" + K.ToString("F2") + "|" + Ayar.dil + "|" + Kisa + Yerel.PaylasVar;
            if (anah == slBoyAnah) { slGov.style.height = slBoy; return; }
            var p0 = slPanel; var e0 = slEylem; var a0 = onlineAlt; var gov = slGov; int n = Kisa ? 3 : 4;   // kısa ekranda "bulunamadı" kendi sırasında yer açar (SalonBuyut): sahne onun için hep küçük durmasın
            for (int h = 1; h <= n; h++)
            {
                var g = new VisualElement { pickingMode = PickingMode.Ignore }; g.AddToClassList("salon-olcu"); gov.Add(g); slPanel = new VisualElement(); slPanel.AddToClassList("salon-panel"); g.Add(slPanel); slEylem = new VisualElement(); slEylem.AddToClassList("salon-eylem"); g.Add(slEylem);
                slOlc = h; try { if (h == 2 || h == 3) SalonOda(); else SalonDereceli(); } finally { slOlc = 0; }
            }
            slPanel = p0; slEylem = e0; onlineAlt = a0;
            gov.schedule.Execute(() =>
            {
                if (gov.panel == null || gov != slGov) return; float boy = 0; var l = new List<VisualElement>(); foreach (var g in gov.Children()) if (g.ClassListContains("salon-olcu")) { l.Add(g); boy = Mathf.Max(boy, g.layout.height); }
                if (!(boy > 1)) return; slBoyAnah = anah; slBoy = boy; if (gov.style.height.keyword != StyleKeyword.Undefined) gov.style.height = boy; foreach (var g in l) g.RemoveFromHierarchy();
            }).StartingIn(400);
        }
        // Panele sığmayan kısa hâl (liste değil): yer bir kez açılır ve sayfa kapanana kadar öyle kalır, sonraki sekmelerde geri oynamaz.
        void SalonBuyut(VisualElement sayfa_)
        {
            if (slSeg == null || sayfa_ != slSayfa || slPanel == null || slSayfa.panel == null || slHal == null || slHal.EndsWith("+")) return;
            float g = slPanel.layout.height + slEylem.layout.height - slSayfa.layout.height; if (!(g > 1)) return;
            float boy = slGov.layout.height + g; if (slGov.style.height.keyword == StyleKeyword.Undefined && Mathf.Abs(slGov.style.height.value.value - boy) < 1) return; slGov.style.height = boy;
        }
        // Yeni sayfa eskisinin üstüne gelir: yazılar kısa bir çapraz geçişle değişir, ana düğme yeni düğme tam görünene kadar altta durur (sarı hiç sönmez).
        // Art arda dokunuşta bekleyen geçiş birikmez: giden en çok bir sayfadır. yon: sekme sağdaysa +1, soldaysa −1, sekme değişmediyse 0.
        const int SL_GECIS = 260;   // ms (USS .salon-sayfa--giden ile birlikte)
        void SalonSayfaAc(bool tam, bool ortala, bool gecis, int yon)
        {
            if (slGiden != null) { slGiden.RemoveFromHierarchy(); slGiden = null; }
            var eski = slSayfa; var s = slSayfa = new VisualElement(); s.AddToClassList("salon-sayfa"); if (slSeg == null) s.AddToClassList("salon-sayfa--akis"); (tam && slSeg != null ? slIc : slGov).Add(s);
            if (tam && slSeg != null && slBoy > 1 && slGov.style.height.keyword == StyleKeyword.Undefined && slGov.style.height.value.value > slBoy + 1) slGov.style.height = slBoy;   // SalonBuyut'un açtığı yer aramada geri verilir: rakip bulununca arena küçük kalmasın (320x568)
            var sv = Kaydirma(s, ortala); sv.AddToClassList("salon-kaydir"); if (ortala) sv.contentContainer.style.justifyContent = Justify.Center; slPanel = new VisualElement(); slPanel.AddToClassList("salon-panel"); sv.Add(slPanel);
            slEylem = new VisualElement(); slEylem.AddToClassList("salon-eylem"); if (K > 1.35f && Kisa) sv.Add(slEylem); else s.Add(slEylem);   // kısa ekranda çok büyük yazı: sabit düğme bilgiye yer bırakmıyordu (r1329), hepsi birlikte kayar
            slPanel.RegisterCallback<GeometryChangedEvent>(e => SalonBuyut(s)); slEylem.RegisterCallback<GeometryChangedEvent>(e => SalonBuyut(s));
            if (eski == null) return;
            var od = eski.panel != null ? eski.panel.focusController.focusedElement as VisualElement : null; if (od != null && eski.Contains(od)) od.Blur();   // kod alanının klavyesi sayfayla birlikte kapanır
            if (!gecis || eski.panel == null) { eski.RemoveFromHierarchy(); return; }
            slGiden = eski; eski.pickingMode = PickingMode.Ignore; eski.Query<VisualElement>().ForEach(v => v.pickingMode = PickingMode.Ignore); eski.AddToClassList("salon-sayfa--giden");
            s.AddToClassList("salon-sayfa--gelen"); if (yon != 0) s.AddToClassList(yon > 0 ? "salon-sayfa--sag" : "salon-sayfa--sol");
            int f0 = Time.frameCount, tik = 0; s.schedule.Execute(() => { if (++tik < 2 || Time.frameCount <= f0) return; s.RemoveFromClassList("salon-sayfa--gelen"); s.RemoveFromClassList("salon-sayfa--sag"); s.RemoveFromClassList("salon-sayfa--sol"); }).Every(0).Until(() => tik >= 2 && Time.frameCount > f0);   // başlangıç hâli bir kez çizilmeden kalkarsa geçiş hiç oynamaz
            slGov.schedule.Execute(() => { if (slGiden == eski) { eski.RemoveFromHierarchy(); slGiden = null; } }).StartingIn(SL_GECIS);
        }
        // Sayfanın kimliği: değişirse geçiş, aynıysa (liste geldi, sayaç, hata notu) yerinde yenileme. Sondaki "+": boyu belirsiz liste, panel içinde kayar.
        string SalonHalAd(bool ara)
        {
            if (slBulundu) return "bulundu"; if (slAgYok) return "agyok" + ara; if (ara) return "ara";
            if (onlineSekme == 1) { var h = UgsAg.hal; return h == UgsAg.Hal.Kuruyor ? "oda_kur" : h == UgsAg.Hal.Bekliyor || h == UgsAg.Hal.Bagli ? string.IsNullOrEmpty(UgsAg.kod) ? "oda_bag" : "oda_kod" : "oda"; }
            return onlineSekme == 2 ? "arkadas+" : slSiraAcik ? "sira+" : slSezonAcik ? "sezon+" : UgsEsles.hal == UgsEsles.Hal.Bulunamadi ? "bulunamadi" : "dereceli";
        }

        static bool AgYok() { return !EkranTuru.Acik ? Application.internetReachability == NetworkReachability.NotReachable : TaniAgYok; }
        public static bool TaniAgYok;   // ekran turu: bağlantı yok hâli

        // ---- sahne ----
        static Texture2D SlDoku(string ad) { Texture2D t; if (!slDoku.TryGetValue(ad, out t) || t == null) { t = Resources.Load<Texture2D>("ui/" + ad); slDoku[ad] = t; } return t; }
        // Sahnenin dört dokusu yalnız bu sayfa açıkken bellekte (~3 MB); maç başlarken bırakılır, sayfa yeniden açılınca geri gelir.
        void SalonDoku(bool ver)
        {
            if (slKoyu == null) return; if (ver && slKoyu.image != null) return;
            slKoyu.image = ver ? SlDoku("k3_salon") : null; slAcik.image = ver ? SlDoku("k3_salon_rakip") : null; slGolge.image = ver ? SlDoku("k3_salon_golge") : null; foreach (var v in slIsik.Children()) ((Image)v).image = ver ? SlDoku("k3_salon_isik") : null;
            if (!ver) { foreach (var t in slDoku.Values) if (t != null) Resources.UnloadAsset(t); slDoku.Clear(); }
        }
        // Menü dururken arka planda, tikte en çok bir istek (UiKok.PortreIsit, 300 ms): sayfaya ilk dokunuşta dört doku birden okunmasın.
        static readonly string[] SL_DOKU = { "k3_salon", "k3_salon_golge", "k3_salon_rakip", "k3_salon_isik" }; static ResourceRequest slIstek;
        void SalonIsit()
        {
            if (slIstek != null || k3Istek != null || Kalite.Basamak == 0 || root == null || root.ekran != Ekran.Menu) return;
            foreach (var ad in SL_DOKU)
            {
                Texture2D t; if (slDoku.TryGetValue(ad, out t) && t != null) continue;
                slIstek = Resources.LoadAsync<Texture2D>("ui/" + ad); slIstek.completed += _ => { var d = slIstek.asset as Texture2D; if (root != null && root.ekran == Ekran.Menu) slDoku[ad] = d; slIstek = null; }; return;
            }
        }
        Image SlResim(string ad, string cls) { var im = new Image { image = ad != null ? SlDoku(ad) : null, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; im.AddToClassList("salon-resim"); if (cls != null) im.AddToClassList(cls); return im; }
        void SalonSahneKur(VisualElement s)
        {
            slSahne = new VisualElement { pickingMode = PickingMode.Ignore }; slSahne.AddToClassList("salon-sahne"); s.Add(slSahne);
            slKat = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform }; slKat.AddToClassList("salon-kat"); slSahne.Add(slKat);
            slKat.Add(slKoyu = SlResim("k3_salon", null)); slKat.Add(slAcik = SlResim("k3_salon_rakip", "salon-acik"));
            slPano = new VisualElement { pickingMode = PickingMode.Ignore }; slPano.AddToClassList("salon-pano"); slKat.Add(slPano);
            slPanoArma = new Image { scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; slPanoArma.AddToClassList("salon-pano-arma"); slPano.Add(slPanoArma);
            slPanoYazi = Yazi("", 40, "salon-pano-yazi"); slPano.Add(slPanoYazi);
            // aramada salonu tarayan dört ışık: yalnız döner (USS geçişi), durunca saydam
            slIsik = new VisualElement { pickingMode = PickingMode.Ignore }; slIsik.AddToClassList("salon-isiklar"); slKat.Add(slIsik);
            for (int i = 0; i < 4; i++) { var im = SlResim("k3_salon_isik", "salon-isik"); im.tintColor = i == 1 ? LIMON : i == 2 ? RAKIP : new Color(.82f, .89f, 1); im.usageHints = UsageHints.DynamicTransform; slIsik.Add(im); }
            slKat.Add(slGolge = SlResim("k3_salon_golge", "salon-golge"));
            slFigur = new Image { scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; slFigur.AddToClassList("salon-resim"); slKat.Add(slFigur);
            slVs = Yazi("VS", 40, "salon-pano-yazi"); slVs.AddToClassList("salon-vs"); slVs.pickingMode = PickingMode.Ignore; slKat.Add(slVs);   // figürlerin önünde: rakibin raketi ya da büyük başı örtmesin
            var ust = new Image { image = Ikonlar.BantGolge, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; ust.AddToClassList("salon-ust-golge"); slSahne.Add(ust);
            slPlakaBen = SalonPlaka(true, out slBenAd, out slBenAlt, out slBenArma); slPlakaRak = SalonPlaka(false, out slAd, out slAlt, out slRakArma);
            slSahne.RegisterCallback<GeometryChangedEvent>(e => SalonYerlestir());
        }
        VisualElement SalonPlaka(bool ben, out Label ad, out Label alt, out Image arma)
        {
            var p = new VisualElement { pickingMode = PickingMode.Ignore }; p.AddToClassList("salon-plaka"); p.AddToClassList(ben ? "salon-plaka--ben" : "salon-plaka--rakip"); slSahne.Add(p);
            p.generateVisualContent += ctx => SalonPlakaCiz(ctx, ben);
            arma = new Image { scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; arma.AddToClassList("salon-plaka-arma"); p.Add(arma);
            var y = new VisualElement { pickingMode = PickingMode.Ignore }; y.AddToClassList("salon-plaka-yazi"); p.Add(y);
            ad = Yazi("", 17, "kalin"); alt = Yazi("", 13, "soluk"); YaziTavan(ad, 23); YaziTavan(alt, 17); p.style.height = SL_PLAKA; foreach (var l in new[] { ad, alt }) { l.style.whiteSpace = WhiteSpace.NoWrap; l.style.unityTextAlign = ben ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight; y.Add(l); float tb = l.style.fontSize.value.value; l.RegisterCallback<GeometryChangedEvent>(e => PlakaBoy(l, tb)); l.userData = tb; }
            return p;
        }
        // Banttaki satırın boyu bandın eninden: 11'e kadar küçülür, sonra "…". Metin değişince de ölçülür (r1343: uzun addan sonra gelen kısa ad 8,5'te kalıyordu).
        void PlakaBoy(Label l, float taban)
        {
            float w = l.contentRect.width, f = l.resolvedStyle.fontSize; if (!(w > 8) || !(f > 0) || string.IsNullOrEmpty(l.text)) return;
            float gen = l.MeasureTextSize(l.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x * taban / f; if (!(gen > 0)) return;
            float boy = Mathf.Clamp(Mathf.Floor(taban * (w - 2) / gen * 2) / 2, YAZI_MIN, taban); if (BoyDegis(boy, f)) l.style.fontSize = boy;
        }
        void PlakaBoylari() { foreach (var l in new[] { slBenAd, slBenAlt, slAd, slAlt }) if (l != null && l.userData is float) PlakaBoy(l, (float)l.userData); }
        // Yayın bandı: ortaya bakan kenarı eğik, üstünde tarafın renginde ince çizgi. Ölçü değişince bir kez çizilir.
        static readonly Color SL_BANT = new Color(.031f, .082f, .25f, .95f);
        static void SalonPlakaCiz(MeshGenerationContext ctx, bool ben)
        {
            var r = ctx.visualElement.layout; float w = r.width, h = r.height, e = h * .3f; if (float.IsNaN(w) || w < 2) return; var m = ctx.Allocate(8, 12); ushort n = 0; Color k = ben ? LIMON : RAKIP;
            float a = ben ? 0 : e, b = ben ? w : w, c = ben ? w - e : w, d = 0;   // üst sol, üst sağ, alt sağ, alt sol
            Kose(m, ref n, a, 0, SL_BANT); Kose(m, ref n, b, 0, SL_BANT); Kose(m, ref n, c, h, SL_BANT); Kose(m, ref n, d, h, SL_BANT); Dortgen(m, 0, 1, 2, 3, false);
            Kose(m, ref n, a, 0, k); Kose(m, ref n, b, 0, k); Kose(m, ref n, b - (ben ? .7f : 0), 2, k); Kose(m, ref n, a - (ben ? 0 : .7f), 2, k); Dortgen(m, 4, 5, 6, 7, false);
        }

        // Kadraj: ayak çizgisi plakaların hemen üstünde. Ölçek hem ene hem boya sığar (figürler başlığın altında kalır); resim kalan yeri doldurur.
        float slOnceW, slOnceH, slOlcek;
        void SalonYerlestir()
        {
            if (slSahne == null || slSahne.panel == null) return; float W = slSahne.layout.width, H = slSahne.layout.height; if (float.IsNaN(W) || W < 2 || H < 2) return;
            float yan = 0, ustPay = guvPay.x; if (Genis) for (VisualElement v = slSahne; v != null; v = v.hierarchy.parent) yan += v.layout.x; if (float.IsNaN(yan)) yan = 0;   // yerleşimden: worldBound açılış kaymasını (24 pt) da sayıyordu
            float bas = 44, ayak = H - SL_PLAKA - 2, h = Mathf.Min(W / .92f, (ayak - bas * .45f) / .60f); slOlcek = h = Mathf.Max(h, 120);
            if (Mathf.Abs(W - slOnceW) + Mathf.Abs(H - slOnceH) + Mathf.Abs(slKat.style.top.value.value + ustPay) < .5f && slFigur.image == (root.afis != null ? root.afis.rt : null)) return; slOnceW = W; slOnceH = H;
            if (Genis)   // iPad: isim bantları ve alt panel sahne gibi ekranın kenarına kadar; içindekiler sütunda kalır
            {
                var alt = slAltKat; if (alt != null) { alt.style.marginLeft = alt.style.marginRight = -yan; alt.style.paddingLeft = alt.style.paddingRight = 16 + yan; }
                slPlakaBen.style.left = -yan; slPlakaBen.style.paddingLeft = 16 + yan; slPlakaRak.style.right = -yan; slPlakaRak.style.paddingRight = 16 + yan; slPlakaBen.style.width = slPlakaRak.style.width = W * .49f + yan;
            }
            slKat.style.top = -ustPay; slKat.style.left = -yan; slKat.style.right = -yan; float katW = W + 2 * yan, cx = katW / 2, y0 = ustPay + ayak - Afis.AYAK_CIZGI * h;
            // resim: figürlerin ölçeği h; ekran daha genişse (iPad) ya da daha uzunsa resim ayak çizgisinden büyütülür, boş yer kalmaz
            float rw = h * SL_EN, buy = Mathf.Max(1, Mathf.Max((katW + 2) / rw, (ustPay + ayak) / ((Afis.AYAK_CIZGI + SL_UST) * h)));
            float pb = h * buy, py = ustPay + ayak - Afis.AYAK_CIZGI * pb; Yer(slKoyu, cx - rw * buy / 2, py - SL_UST * pb, rw * buy, (1 + SL_UST) * pb);
            Yer(slAcik, cx + SL_RAKIP.x * pb, py + SL_RAKIP.y * pb, SL_RAKIP.width * pb, SL_RAKIP.height * pb); Yer(slGolge, cx + SL_GOLGE.x * h, y0 + SL_GOLGE.y * h, SL_GOLGE.width * h, SL_GOLGE.height * h);
            slPano.style.visibility = py + SL_PANO.y * pb < ustPay + bas - 6 ? Visibility.Hidden : Visibility.Visible;   // kısa sahnede büyük ekran başlığın arkasında kalır: yazısı başlıkla çakışmasın
            Yer(slPano, cx + SL_PANO.x * pb, py + SL_PANO.y * pb, SL_PANO.width * pb, SL_PANO.height * pb); slVs.style.visibility = py + SL_PANO.y * pb < ustPay - 4 ? Visibility.Hidden : Visibility.Visible; slPanoYazi.style.fontSize = Mathf.Round(SL_PANO.height * pb * .74f); Yer(slVs, cx - .25f * pb, py + (SL_PANO.y - SL_PANO.height * .25f) * pb, .5f * pb, SL_PANO.height * 1.5f * pb); slVs.style.fontSize = Mathf.Round(SL_PANO.height * pb * .92f);
            for (int i = 0; i < slIsik.childCount; i++) Yer(slIsik[i], cx + (i - 1.5f) * .24f * pb - .11f * pb, py - .06f * pb, .22f * pb, .95f * pb);
            if (root.afis != null)
            {
                float ek = Mathf.Min(.3f * h, Mathf.Max(0, y0)); Yer(slFigur, cx - W / 2, y0 - ek, W, h + ek); float pp = doc.rootVisualElement.layout.width > 1 ? Screen.width / doc.rootVisualElement.layout.width : 1;
                root.afis.UstPay(ek / h); root.afis.UstSinir = 1; root.afis.Cozunurluk((h + ek) * pp, W / (h + ek)); if (slFigur.image != root.afis.rt) slFigur.image = root.afis.rt;
            }
        }
        // Boyu sabit kutudaki yazı (isim bandı, kod haneleri): "çok büyük yazı" ayarında kutunun dışına taşmasın (r1316).
        static void YaziTavan(Label l, float px) { if (l.style.fontSize.value.value > px) l.style.fontSize = px; }
        static void Yer(VisualElement v, float x, float y, float w, float h) { v.style.left = x; v.style.top = y; v.style.width = w; v.style.height = h; }

        // Figürler: Oyna sahnesinin kamerası. Rakip yalnız gerçekten bağlanınca (kartıyla) kurulur.
        void SalonAfis()
        {
            SalonDoku(true); var a = root.afis; if (a == null) return; a.Salon = true; Style st = slBulundu ? SalonRakip() : null;
            a.Ac(st, st != null ? Kit.Hex(Match.OpRenk(st, Ayar.FORMA)) : Color.white); slOnceW = 0; SalonYerlestir();
        }
        Style SalonRakip()
        {
            var ot = slOturum; var st = Match.STIL[Match.STIL_SIRA[0]].Clone(); st.isim = SalonRakipAd(); st.kart = ot != null ? ot.rakip : null; return st;   // GameRoot.OnlineMacKur ile aynı kimlik
        }
        string SalonRakipAd() { var k = slOturum != null ? slOturum.rakip : null; return k != null && !string.IsNullOrEmpty(k.ad) ? k.ad : L.T("Rakip"); }

        // ---- sekmeler ----
        static readonly string[] SL_SEKME = { "Dereceli", "Oda", "Arkadaşlar" };
        void SalonSekmeKur(VisualElement alt)
        {
            var seg = slSeg = new VisualElement(); seg.AddToClassList("salon-seg"); alt.Add(seg); Erisim.Etiket(seg, L.T("Çevrimiçi"), "grup");
            var th = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform }; th.AddToClassList("salon-seg-secili"); seg.Add(th); th.style.translate = new Translate(Length.Percent(onlineSekme * 100), 0);
            for (int i = 0; i < 3; i++)
            {
                int ii = i; var d = new VisualElement(); d.AddToClassList("salon-seg-oge"); seg.Add(d);
                d.Add(Ikon(i == 0 ? Ikonlar.Kupa : i == 1 ? Ikonlar.Kilit : Ikonlar.Arkadas, 16, Color.white)); var y = Yazi(L.T(SL_SEKME[i]), 14, "kalin"); y.style.whiteSpace = WhiteSpace.NoWrap; d.Add(y);
                d.AddManipulator(new Clickable(() => { if (onlineSekme == ii) return; Tik(d); SalonSekme(ii); })); Erisim.Etiket(d, L.T(SL_SEKME[i]), "sekme", onlineSekme == i);
            }
            float taban = seg.Q<Label>().style.fontSize.value.value; seg.RegisterCallback<GeometryChangedEvent>(e => SalonSekmeBoy(taban)); SalonSekmeBoya();
        }
        // Üç ad aynı boyda: en uzun ad kendi üçte birine sığana kadar üçü birlikte küçülür. Ölçü şeridin eninden (adların değil): duran sayfa yeniden
        // yerleşmez. (SatirSigdir burada döngü kurar: simgeyle ortalanan adın eni kendi yazısından gelir, r1319.)
        void SalonSekmeBoy(float taban)
        {
            float w = slSeg != null ? slSeg.contentRect.width / 3 : 0, en = 0; if (!(w > 20)) return; var l = new List<Label>(); foreach (var d in slSeg.Children()) { var y = d.Q<Label>(); if (y != null) l.Add(y); }
            bool simge = slSeg[1].Q<Image>() != null && slSeg[1].Q<Image>().resolvedStyle.display != DisplayStyle.None;
            foreach (var y in l) { float f = y.resolvedStyle.fontSize; if (!(f > 0)) return; en = Mathf.Max(en, y.MeasureTextSize(y.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x * taban / f); }
            if (en <= 0) return; if (simge && en * YAZI_MIN / taban > w - 36) { simge = false; for (int i = 1; i < 4; i++) { var im = slSeg[i].Q<Image>(); if (im != null) im.style.display = DisplayStyle.None; } }
            float boy = Mathf.Clamp(Mathf.Floor(taban * (w - 14 - (simge ? 22 : 0)) / en * 2) / 2, YAZI_MIN, taban); foreach (var y in l) if (Mathf.Abs(y.resolvedStyle.fontSize - boy) > .3f) y.style.fontSize = boy;
        }
        int slYon;
        void SalonSekme(int i)
        {
            slYon = i == onlineSekme ? 0 : i > onlineSekme ? 1 : -1; onlineSekme = i; slSiraAcik = slSezonAcik = false; ugsYaziyor = false; if (slSeg != null) { slSeg[0].style.translate = new Translate(Length.Percent(i * 100), 0); SalonSekmeBoya(); } SalonYenile();
        }
        void SalonSekmeBoya()
        {
            for (int i = 0; i < 3; i++) { var d = slSeg[i + 1]; bool on = onlineSekme == i; d.EnableInClassList("salon-seg-oge--secili", on); var im = d.Q<Image>(); if (im != null) im.tintColor = on ? CTA_MUREKKEP : new Color(.84f, .89f, 1); var b = d.userData as ErisimBilgi; if (b != null) b.secili = on; }
        }

        // ---- izleme: 200 ms'de bir yalnız tamsayı karşılaştırma ----
        void SalonIzle(VisualElement s)
        {
            IVisualElementScheduledItem iz = null; int isikN = 0;
            iz = s.schedule.Execute(() =>
            {
                if (s.panel == null) { iz.Pause(); return; } if (sayfaGiden != null && s.parent == sayfaGiden) return;   // çıkıyor: kamera artık öteki ekranın
                if (slFigur.image != (root.afis != null ? root.afis.rt : null)) SalonYerlestir();
                if (slBulundu) { SalonBulunduAdim(); return; }
                bool ag = AgYok(); if (ag != slAgYok) { slAgYok = ag; if (!ag && ugsListeYok) { ugsListe = null; ugsListeYok = false; } SalonYenile(); return; }
                if (UgsEsles.Araniyor && !Ayar.reduce && ++isikN % 7 == 0) SalonTara();
                if (onlineSekme != 2 && UgsSurum() != ugsGorulen && !(ugsYaziyor && UgsYapi() == ugsYapiGorulen)) UgsYenile();
                if (onlineSekme == 2 && arkListe != null && Online.ArkadasDurum != arkGorulen) SalonYenile();
            }).Every(200);
        }
        void SalonTara() { for (int i = 0; i < slIsik.childCount; i++) slIsik[i].style.rotate = new Rotate(new Angle(Random.Range(-26f, 26f), AngleUnit.Degree)); }

        // ---- durum → ekran ----
        void SalonYenile()
        {
            if (slGov == null) return; bool ara = UgsEsles.Araniyor && !slBulundu, tam = ara || slBulundu; string hal = SalonHalAd(ara); int yon = slYon; slYon = 0;
            if (slSayfa == null || hal != slHal) SalonSayfaAc(tam, slSeg != null && ara && !slAgYok, slHal != null && !Ayar.reduce, yon); else { slPanel.Clear(); slEylem.Clear(); } slHal = hal;
            ugsKab = slPanel; ugsGorulen = UgsSurum(); ugsYapiGorulen = UgsYapi(); ugsSayac = null; arkListe = null;
            if (slSeg != null) slSeg.EnableInClassList("salon-seg--gizli", tam);   // gizliyken yerini tam sayfa kullanır (arama ve "rakip bulundu" panelin tepesinden başlar)
            slSahne.EnableInClassList("salon--ara", ara); slSahne.EnableInClassList("salon--bulundu", slBulundu); slSahne.EnableInClassList("salon--yok", slAgYok && !slBulundu);
            if (ara) SalonTara(); if (slBasi != null) slBasi.style.display = slBulundu ? DisplayStyle.None : DisplayStyle.Flex;   // bu iki buçuk saniyede geri yok; başlık raketlerin üstüne binmesin
            string ben = Derece.Kupa >= 0 ? Derece.LigAdi + " · " + Derece.Kupa : Derece.LigAdi;
            slBenAd.text = L.T("Sen"); slBenAlt.text = onlineSekme == 0 || ara || slBulundu && Online.dereceli ? ben : L.T("Seviye {0}", Ayar.gear != null ? Ayar.gear.Seviye() : 1); SlArma(slBenArma, slBulundu && Online.dereceli ? Derece.Kupa : -2);
            if (slBulundu) { SalonBulunduKur(); return; }
            SlArma(slRakArma, -2); SalonPano(ara ? "?" : null);
            if (slNot != null) { var n = Bilgi(slNot); n.AddToClassList("salon-uyari"); slPanel.Add(n); slNot = null; }
            if (slAgYok) { SalonRak(L.T("Rakibin"), L.T("Bağlantı yok")); SalonAgYok(); return; }
            if (ara) { SalonRak(L.T("Aranıyor"), L.T("Puanına yakın biri")); SalonAra(); return; }
            if (onlineSekme == 0) { SalonRak(L.T("Rakibin"), L.T("Puanına yakın biri")); if (slSiraAcik) SalonSira(); else if (slSezonAcik) SalonSezon(); else SalonDereceli(); }
            else if (onlineSekme == 1) SalonOda(); else SalonArkadas();
        }
        void SalonRak(string ad, string alt) { if (slOlc > 0) return; slAd.text = ad; slAlt.text = alt; PlakaBoylari(); Erisim.Etiket(slPlakaRak, ad + ", " + alt, "metin"); Erisim.Etiket(slPlakaBen, slBenAd.text + ", " + slBenAlt.text, "metin"); }
        static Texture2D LigDoku(int kupa) { return LigAmblem.Buyuk(kupa < 0 ? -1 : Lig.LigNo(kupa)); }
        static void SlArma(Image im, int kupa) { bool var = kupa > -2; im.style.display = var ? DisplayStyle.Flex : DisplayStyle.None; if (var) im.image = LigDoku(kupa); }
        void SalonPano(string yazi) { bool y = yazi != null; slPanoYazi.text = yazi ?? ""; slPanoYazi.style.display = y ? DisplayStyle.Flex : DisplayStyle.None; slPanoArma.style.display = y ? DisplayStyle.None : DisplayStyle.Flex; if (!y) slPanoArma.image = LigDoku(Derece.Kupa); }
        void SalonAna(string ad, System.Action a, string alt = null) { onlineAlt = Dugme(ad, a, "dugme--birincil", alt, 20); slEylem.Add(onlineAlt); }
        void SalonIkinci(string ad, System.Action a) { var d = Dugme(ad, a, null, null, 16); slEylem.Add(d); }

        // Dereceli: arma, lig, kupa, sonraki basamağa kalan; altta sıralama ve sezon karoları.
        void SalonDereceli()
        {
            var sat = new VisualElement { pickingMode = PickingMode.Ignore }; sat.AddToClassList("salon-lig"); slPanel.Add(sat);
            var ar = new Image { image = LigDoku(Derece.Kupa), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; ar.AddToClassList("salon-lig-arma"); sat.Add(ar);
            var y = new VisualElement { pickingMode = PickingMode.Ignore }; y.AddToClassList("salon-lig-yazi"); sat.Add(y); var ust = new VisualElement { pickingMode = PickingMode.Ignore }; ust.AddToClassList("salon-lig-ust"); y.Add(ust);
            int kupa = Derece.Kupa; string alt;
            if (kupa >= 0)
            {
                var ad = Yazi(Derece.LigAdi, 24, "kalin"); ad.style.whiteSpace = WhiteSpace.NoWrap; ad.style.flexGrow = 1; SatirSigdir(ad, .6f); ust.Add(ad); var kp = Yazi(kupa.ToString(L.Kultur), 26, "salon-sayi"); ust.Add(kp); ust.Add(Yazi(L.T("kupa"), 13, "soluk"));
                int bas, son; bool var = Lig.Basamak(kupa, out bas, out son); y.Add(SalonCubuk(var ? Mathf.InverseLerp(bas, son, kupa) : 1));
                alt = var ? L.T("{0} için {1} kupa", L.T(Lig.Ad(son)), son - kupa) : L.T("En üst ligdesin");
            }
            else
            {
                var ad = Yazi(L.T("Yerleşme maçları"), 22, "kalin"); ad.style.whiteSpace = WhiteSpace.NoWrap; ad.style.flexGrow = 1; SatirSigdir(ad, .6f); ust.Add(ad); ust.Add(Yazi(Derece.Ben.mac + "/" + Lig.YERLESTIRME, 26, "salon-sayi"));
                var bs = new VisualElement { pickingMode = PickingMode.Ignore }; bs.AddToClassList("salon-basamaklar"); y.Add(bs); for (int i = 0; i < Lig.YERLESTIRME; i++) { var b = new VisualElement(); b.AddToClassList("salon-basamak"); if (i < Derece.Ben.mac) b.AddToClassList("salon-basamak--dolu"); bs.Add(b); }
                alt = L.T("{0} maç sonra ligin belli olur", Lig.YERLESTIRME - Derece.Ben.mac);
            }
            var al = Yazi(alt, 14, "soluk"); if (K <= 1.35f) SatirSigdir(al, .8f); y.Add(al); Erisim.Etiket(sat, Derece.LigAdi + (kupa >= 0 ? ", " + kupa + " " + L.T("kupa") : "") + ". " + alt, "metin");
            // tek seferlik notlar (yarıda kalan maç, biten sezon): eski sayfadaki cümleler
            bool olc = slOlc > 0; string yn = olc ? null : Derece.YarimNot(); if (yn != null) { SalonNot(yn); Derece.YarimNotGoruldu(); }
            string snLig; int snTuy; if (!olc && Derece.SezonNotu(out snLig, out snTuy)) { SalonNot(snTuy > 0 ? L.T("Sezon bitti. En yüksek ligin {0} oldu: +{1} Tüy eklendi.", L.T(snLig), snTuy) : L.T("Yeni sezon başladı. Kupaların sezon sonunda azaldı, ligin tabanı korunur.")); Derece.SezonNotuGoruldu(); }
            if (!olc) SezonKatlaDugme(slPanel, SalonYenile);
            if (UgsAg.Aktif && !olc) SalonNot(L.T("Açık bir odan var. Dereceli aramak için Oda sekmesinden iptal et."));
            if (olc ? slOlc == 4 : UgsEsles.hal == UgsEsles.Hal.Bulunamadi) { SalonNot(L.T("Şu an uygun rakip bulunamadı. Biraz sonra dene ya da Oda sekmesinden arkadaşınla oyna.")); SalonBot(); }
            else if (!olc && UgsEsles.hal == UgsEsles.Hal.Hata) SalonNot(L.T("Dereceli arama şu an çalışmıyor. Arkadaşlar sekmesinden Game Center ile oynayabilirsin."));
            else
            {
                if (!olc && ugsListe == null && !ugsListeYukleniyor && !ugsListeYok && !TaniSalon) UgsListeYukle();
                var ks = new VisualElement(); ks.AddToClassList("salon-karolar"); slPanel.Add(ks); bool sg = !(Dar && K <= 1.35f);   // 320 pt: iki karoda simge yazının yerini alıyordu ("Leaderboar-d")
                ks.Add(SalonKaro(Ikonlar.SekmeKupa, new Color(.84f, .89f, 1), L.T("Sıralama"), SalonSiram(), () => { slSiraAcik = true; SalonYenile(); }, sg));
                ks.Add(SalonKaro(Ikonlar.Tuy, ALTIN, L.T("Sezon {0}", Sezon.Gorunen(System.DateTime.UtcNow)), L.T("{0} Tüy", Derece.SezonOdulu > 0 ? Derece.SezonOdulu : Sezon.ODUL[0]), () => { slSezonAcik = true; SalonYenile(); }, sg));
                var bl = Yazi(L.T("11 sayı · Ekipmanlar eşit · Kazanınca kupa ve Tüy"), 13, "salon-alt-not"); SatirSigdir(bl, .8f); slPanel.Add(bl);
            }
            SalonAna(L.T("Rakip bul"), SalonAraBasla);
        }
        void SalonAraBasla() { if (UgsEsles.Araniyor || UgsAg.Aktif) return; Online.DereceliAra(); SalonYenile(); }
        string SalonSiram()
        {
            if (slOlc > 0) return L.T("Henüz hazır değil"); if (ugsListeYukleniyor) return L.T("Yükleniyor…"); if (ugsListe == null || ugsListeYok) return L.T("Henüz hazır değil");
            foreach (var r in ugsListe) if (r.ben) return L.T("{0}. sıra", r.sira); return L.T("İlk maçınla açılır");
        }
        void SalonNot(string t) { var n = Bilgi(t); n.AddToClassList("salon-uyari"); slPanel.Add(n); }
        VisualElement SalonCubuk(float o) { var iz = new VisualElement { pickingMode = PickingMode.Ignore }; iz.AddToClassList("salon-cubuk"); var d = new VisualElement(); d.AddToClassList("salon-cubuk-dolu"); d.style.width = Length.Percent(Mathf.Clamp01(o) * 100); iz.Add(d); return iz; }
        VisualElement SalonKaro(Texture2D ik, Color renk, string ad, string deger, System.Action a, bool simge = true)
        {
            var k = new VisualElement(); k.AddToClassList("salon-karo"); k.AddToClassList("basilir"); if (simge) k.Add(Ikon(ik, 20, renk)); var y = new VisualElement { pickingMode = PickingMode.Ignore }; y.AddToClassList("salon-karo-yazi"); k.Add(y);
            var bs = Yazi(ad, 12, "soluk"); SozcukSigdir(bs); y.Add(bs); var dg = Yazi(deger, 16, "kalin"); if (K <= 1.35f) SatirSigdir(dg, .8f); y.Add(dg); if (a != null) { k.Add(Ikon(Ikonlar.Ileri, 14, new Color(.84f, .89f, 1))); k.AddManipulator(new Clickable(() => { Tik(k); a(); })); } Erisim.Etiket(k, ad + ", " + deger, a != null ? "dugme" : "metin"); return k;
        }
        // Bot teklifi: ne kazanılıp ne kazanılmadığı düğmenin üstünde (GameRoot.BotBaslat)
        void SalonBot() { var k = SalonKaro(Ikonlar.Raket, ALTIN, L.T("Kupa değişmez, Tüy ve XP kazanırsın"), L.T("Botla oyna"), () => root.BotBaslat()); k.AddToClassList("salon-karo--tam"); k.Q(null, "salon-karo-yazi").style.flexDirection = FlexDirection.ColumnReverse; slPanel.Add(k); }

        void SalonGeriSatir(string ad, System.Action a) { var g = Satir("arali"); slPanel.Add(g); g.Add(Grup(ad)); var d = Dugme(L.T("Kapat"), a, "kucuk-dugme", null, 14); d.style.flexShrink = 0; g.Add(d); }
        void SalonSira()
        {
            SalonGeriSatir(L.T("Sıralama · tüm oyuncular"), () => { slSiraAcik = false; SalonYenile(); });
            if (ugsListeYukleniyor) slPanel.Add(BeklemeSatir(L.T("Sıralama yükleniyor…"))); else if (ugsListe == null || ugsListeYok) slPanel.Add(Bilgi(L.T("Sıralama henüz hazır değil."))); else if (ugsListe.Count == 0) slPanel.Add(Bilgi(L.T("Henüz sıralamada kimse yok. İlk çevrimiçi maçını oyna.")));
            else foreach (var r in ugsListe)
            {
                var w = new VisualElement { pickingMode = PickingMode.Ignore }; w.AddToClassList("salon-sira"); if (r.ben) w.AddToClassList("salon-sira--ben"); slPanel.Add(w);
                var no = Yazi(r.sira.ToString(), 15, "salon-sira-no"); w.Add(no); var ar = new Image { image = LigDoku(r.kupa), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; ar.AddToClassList("salon-sira-arma"); w.Add(ar);
                var ad = Yazi(r.ad + (r.ben ? " · " + L.T("sen") : ""), 16, r.ben ? "kalin" : null); ad.style.flexGrow = 1; ad.style.minWidth = 0; w.Add(ad); var kp = Yazi(r.kupa.ToString(L.Kultur), 16, "kalin"); kp.style.flexShrink = 0; w.Add(kp);
                Erisim.Etiket(w, r.sira + ". " + r.ad + ", " + r.kupa + " " + L.T("kupa"), "metin");
            }
            SalonAna(L.T("Rakip bul"), SalonAraBasla);
        }
        // Sezon karosu: her ligin sezon sonu ödülü (Core/Sezon.ODUL); senin satırın işaretli.
        void SalonSezon()
        {
            SalonGeriSatir(L.T("Sezon sonu ödülü"), () => { slSezonAcik = false; SalonYenile(); }); int ben = Derece.Ben.Yerlesti ? Derece.Ben.enYuksekLig : -1;
            slPanel.Add(Bilgi(L.T("Sezon {0} · {1} kaldı", Sezon.Gorunen(System.DateTime.UtcNow), Derece.SezonKalan()) + ". " + L.T("Bu sezon çıktığın en yüksek lig sayılır.")));
            for (int i = Lig.LIGLER.Length - 1; i >= 0; i--)
            {
                var w = new VisualElement { pickingMode = PickingMode.Ignore }; w.AddToClassList("salon-sira"); if (i == ben) w.AddToClassList("salon-sira--ben"); slPanel.Add(w);
                var ar = new Image { image = LigAmblem.Buyuk(i), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; ar.AddToClassList("salon-sira-arma"); w.Add(ar); var ad = Yazi(L.T(Lig.LIGLER[i].ad) + (i == ben ? " · " + L.T("sen") : ""), 16, "kalin"); ad.style.flexGrow = 1; w.Add(ad);
                w.Add(Ikon(Ikonlar.Tuy, 16, ALTIN)); var t = Yazi(Sezon.ODUL[i].ToString(L.Kultur), 16, "kalin"); t.style.marginLeft = 4; w.Add(t); Erisim.Etiket(w, L.T(Lig.LIGLER[i].ad) + ", " + L.T("{0} Tüy", Sezon.ODUL[i]), "metin");
            }
            SalonAna(L.T("Rakip bul"), SalonAraBasla);
        }

        // Arama: süre halkası, bot teklifi (BOT_SN), iptal. Halka saniyede bir yeniden çizilir (UgsYenile sayacı yazınca).
        VisualElement slHalka;
        void SalonAra()
        {
            var hk = slHalka = new VisualElement { pickingMode = PickingMode.Ignore }; hk.AddToClassList("salon-halka"); slPanel.Add(hk); hk.generateVisualContent += SalonHalkaCiz;
            ugsSayacSn = UgsEsles.saniye; ugsSayac = Yazi(UgsSayacMetni(), 28, "salon-sayi"); hk.Add(ugsSayac);
            var b = Yazi(L.T("Puanına yakın bir rakip aranıyor"), 18, "kalin"); b.AddToClassList("salon-orta"); slPanel.Add(b); var u = Yazi(L.T("Uygulamayı açık tut."), 14, "soluk"); u.AddToClassList("salon-orta"); slPanel.Add(u);
            if (UgsEsles.saniye >= BOT_SN) SalonBot(); SalonIkinci(L.T("Aramayı iptal et"), () => { Online.Kapat(); SalonYenile(); });
        }
        // Halka: iz ve üstünde geçen süre. Kenarı 0,8 birimlik saydam geçişle yumuşar (UI Toolkit ağında kenar yumuşatma yok); uçları yuvarlak.
        static void SalonHalkaCiz(MeshGenerationContext ctx)
        {
            var r = ctx.visualElement.contentRect; float R = Mathf.Min(r.width, r.height) / 2 - 4; if (!(R > 6)) return; var o = r.center;
            Yay(ctx, o, R, 6, 0, 1, new Color(.17f, .35f, .68f)); float k = Mathf.Clamp01(UgsEsles.saniye / (float)UgsEsles.SURE); if (k <= 0) return;
            Yay(ctx, o, R, 6, 0, k, LIMON); Yay(ctx, new Vector2(o.x, o.y - R), 1.5f, 3, 0, 1, LIMON); float u = k * 2 * Mathf.PI; Yay(ctx, new Vector2(o.x + Mathf.Sin(u) * R, o.y - Mathf.Cos(u) * R), 1.5f, 3, 0, 1, LIMON);
        }
        static void Yay(MeshGenerationContext ctx, Vector2 o, float R, float en, float bas, float son, Color c)
        {
            int n = Mathf.Max(8, Mathf.CeilToInt(96 * (son - bas) * Mathf.Min(1, R / 20 + .25f))); var m = ctx.Allocate((n + 1) * 4, n * 18); Color s = c; s.a = 0; float[] y = { R - en / 2 - .8f, R - en / 2, R + en / 2, R + en / 2 + .8f };
            for (int i = 0; i <= n; i++) { float a = (bas + (son - bas) * i / n) * 2 * Mathf.PI, sx = Mathf.Sin(a), cy = -Mathf.Cos(a); for (int j = 0; j < 4; j++) m.SetNextVertex(new Vertex { position = new Vector3(o.x + sx * Mathf.Max(0, y[j]), o.y + cy * Mathf.Max(0, y[j]), Vertex.nearZ), tint = j == 0 || j == 3 ? s : c }); }
            for (int i = 0; i < n; i++) for (int j = 0; j < 3; j++) { ushort a = (ushort)(i * 4 + j), b = (ushort)(a + 1), d = (ushort)(a + 4), e = (ushort)(a + 5); m.SetNextIndex(a); m.SetNextIndex(b); m.SetNextIndex(e); m.SetNextIndex(a); m.SetNextIndex(e); m.SetNextIndex(d); }
        }

        void SalonAgYok()
        {
            var b = Yazi(L.T("İnternet bağlantısı yok"), 22, "kalin"); b.AddToClassList("salon-orta"); b.style.marginTop = 8; slPanel.Add(b); var u = Yazi(L.T("Bağlantın gelince sayfa kendiliğinden yenilenir."), 15, "soluk"); u.AddToClassList("salon-orta"); slPanel.Add(u);
            SalonBot(); SalonAna(L.T("Yeniden dene"), () => { slAgYok = AgYok(); SalonYenile(); });
        }

        // Oda: boşta kod alanı (altıncı harfte kendiliğinden katılır) ve "Oda kur"; açıkken büyük kod, gönder, kopyala, kapat.
        void SalonOda()
        {
            bool olc = slOlc > 0; if (!olc) slSayfa.EnableInClassList("salon-sayfa--sik", UgsAg.hal == UgsAg.Hal.Hata);   // iki satırlık hata yazısı boşluktan yer alır, arena yerinde kalır
            if (!olc && UgsAg.hal == UgsAg.Hal.Kuruyor) { SalonRak(L.T("Arkadaşın"), L.T("Kodla gelir")); slPanel.Add(BeklemeSatir(L.T("Oda hazırlanıyor…"))); return; }
            if (olc ? slOlc == 3 : UgsAg.hal == UgsAg.Hal.Bekliyor || UgsAg.hal == UgsAg.Hal.Bagli)
            {
                SalonRak(L.T("Arkadaşın"), L.T("Bekleniyor…")); string k = olc ? "MMMMMM" : UgsAg.kod;
                if (string.IsNullOrEmpty(k)) { slPanel.Add(BeklemeSatir(L.T("Odaya bağlanıyor…"))); SalonIkinci(L.T("Odayı kapat"), () => { Online.Kapat(); SalonYenile(); }); return; }
                var b = Yazi(L.T("Oda kodun"), 15, "soluk"); b.AddToClassList("salon-orta"); slPanel.Add(b); var kb = SalonKutular(k, true); slPanel.Add(kb); Erisim.Etiket(kb, L.T("Oda kodun: {0}", string.Join(" ", k.ToCharArray())), "metin");
                var ks = new VisualElement(); ks.AddToClassList("salon-karolar"); slPanel.Add(ks); VisualElement kd = null;
                kd = Dugme(L.T("Kopyala"), () => { GUIUtility.systemCopyBuffer = k; var l = kd.Q<Label>(null, "dugme-yazi"); if (l != null) l.text = L.T("Kopyalandı"); }, null, null, 15); kd.AddToClassList("salon-yari"); ks.Add(kd);
                var kp = Dugme(L.T("Odayı kapat"), () => { Online.Kapat(); SalonYenile(); }, null, null, 15); kp.AddToClassList("salon-yari"); ks.Add(kp);
                var n = Yazi(L.T("Arkadaşın bu kodu yazınca maç başlar. Uygulamayı açık tut."), 14, "salon-alt-not"); slPanel.Add(n);
                if (Yerel.PaylasVar) SalonAna(L.T("Kodu gönder"), () => Yerel.Paylas(L.T("Birdie Smash'te maça gel! Kod: {0}", k))); return;
            }
            SalonRak(L.T("Arkadaşın"), L.T("Kodla gelir"));
            var bs = Satir("arali"); slPanel.Add(bs); bs.Add(Grup(L.T("Arkadaşının kodunu yaz"))); TextField tf = null;
            var yp = Dugme(L.T("Yapıştır"), () => { string g = KodAyikla(GUIUtility.systemCopyBuffer); if (g != null && tf != null) tf.value = g; }, "kucuk-dugme", null, 14); yp.style.flexShrink = 0; bs.Add(yp);
            var sat = SalonKutular(ugsGirdi, false); slPanel.Add(sat); tf = new TextField { value = ugsGirdi, maxLength = 6 }; tf.AddToClassList("ad-alan"); Erisim.Etiket(tf, L.T("Arkadaşının oda kodu"), "metin_alani", false, false, ugsGirdi); sat.Add(tf); var alan = tf;
            System.Action yaz = () => { string g = Kod(alan.value); for (int i = 0; i < 6; i++) { ((Label)sat[i][0]).text = i < g.Length ? g[i].ToString() : ""; sat[i].EnableInClassList("oda-kutu--sira", ugsYaziyor && i == g.Length); } };
            tf.RegisterValueChangedCallback(e => { ugsGirdi = Kod(e.newValue); yaz(); if (ugsGirdi.Length == 6 && !UgsAg.Aktif) { ugsYaziyor = false; alan.Blur(); UgsKatil(); } });
            tf.RegisterCallback<FocusInEvent>(e => { ugsYaziyor = true; yaz(); }); tf.RegisterCallback<FocusOutEvent>(e => { ugsYaziyor = false; yaz(); }); yaz();
            if (!olc && UgsAg.hal == UgsAg.Hal.Hata) SalonNot(UgsAg.kodYanlis ? L.T("Bu kodla oda bulunamadı. Kodu kontrol et ya da arkadaşından yenisini iste.") : L.T("Çevrimiçi oda şu an kurulamadı. Arkadaşlar sekmesinden Game Center ile çağırabilirsin."));
            else { var n = Yazi(L.T("Altıncı harfte kendiliğinden katılırsın"), 14, "salon-alt-not"); slPanel.Add(n); }
            if (UgsEsles.Araniyor && !olc) return;
            var yd = new VisualElement { pickingMode = PickingMode.Ignore }; yd.AddToClassList("oda-yada"); slEylem.Add(yd); { var c1 = new VisualElement(); c1.AddToClassList("oda-yada-cizgi"); yd.Add(c1); yd.Add(Yazi(L.T("ya da"), 13, "soluk")); var c2 = new VisualElement(); c2.AddToClassList("oda-yada-cizgi"); yd.Add(c2); }   // çizgi düğmenin hemen üstünde: ikisi bir arada okunur
            SalonAna(L.T("Oda kur"), UgsOdaKur, L.T("Özel maç, kupa değişmez."));
        }
        static string Kod(string g) { if (string.IsNullOrEmpty(g)) return ""; var b = new System.Text.StringBuilder(6); foreach (char c in g) if (char.IsLetterOrDigit(c) && c < 128 && b.Length < 6) b.Append(char.ToUpperInvariant(c)); return b.ToString(); }
        // Panodaki metnin içindeki kod: gönderilen ileti "… Kod: ABC123" bütün hâlde yapıştırılabilir (son 6 haneli büyük harf/rakam öbeği).
        static string KodAyikla(string s)
        {
            if (string.IsNullOrEmpty(s)) return null; string son = null; foreach (var p in s.Split(' ', '\n', '\t', ':', '.', ',', '!', '"')) if (p.Length == 6) { bool iyi = true; foreach (char c in p) if (!(c >= 'A' && c <= 'Z' || c >= '0' && c <= '9')) iyi = false; if (iyi) son = p; }
            if (son == null && s.Trim().Length == 6) son = Kod(s.Trim()); return son != null && son.Length == 6 ? son : null;
        }
        VisualElement SalonKutular(string k, bool dolu)
        {
            var s = new VisualElement(); s.AddToClassList("oda-kod"); for (int i = 0; i < 6; i++) { var kt = new VisualElement { pickingMode = PickingMode.Ignore }; kt.AddToClassList("oda-kutu"); if (i == 5) kt.AddToClassList("oda-kutu--son"); if (dolu) kt.AddToClassList("salon-kutu--dolu"); var y = Yazi(k != null && i < k.Length ? k[i].ToString() : "", 28, "salon-sayi"); YaziTavan(y, 36); kt.Add(y); s.Add(kt); } return s;
        }

        // Arkadaşlar: Game Center listesi (satırdaki düğme davet eder); kart ve karne ArkadasEkran'daki kurallar.
        void SalonArkadas()
        {
            SalonRak(L.T("Arkadaşın"), "Game Center"); arkListe = new VisualElement(); slPanel.Add(arkListe); ArkListeKur();
            var gr = Dugme(L.T("Game Center'da rastgele eşleş"), () => root.OnlineAra(), "kucuk-dugme", null, 14); gr.style.alignSelf = Align.FlexStart; gr.style.marginTop = 12; slPanel.Add(gr);
            SalonAna(L.T("Arkadaş ekle"), () => Online.ArkadasEkle(), L.T("Game Center arkadaşlık isteği"));
        }

        // ---- rakip bulundu ----
        // GameRoot.OnlineTik çağırır: selamlaşma bitti, rakibin kartı elimizde. true: an burada oynanır, sonunda basla çalışır. Menü dışında
        // (sonuç ekranında kabul edilen davet) false: eskisi gibi hemen perde.
        public bool SalonBulundu(Oturum ot, System.Action basla)
        {
            if (root.ekran != Ekran.Menu || ot == null || kok == null) return false;
            slOturum = ot; slBasla = basla; slBulundu = true; slBulunduT = Time.realtimeSinceStartup; slSiraAcik = slSezonAcik = false; ugsYaziyor = false;
            if (!SalonAcik || gez.Ust != Gezinti.ARKADAS) { var once = gez.sekme; gez.AltKapat(); gez.Ac(Gezinti.ARKADAS); Uygula(once, true); } else { SalonYenile(); SalonAfis(); }
            return true;
        }
        void SalonBulunduKur()
        {
            var k = slOturum != null ? slOturum.rakip : null; string ad = SalonRakipAd(); bool der = Online.dereceli; int ku = k != null ? k.kupa : -1;
            SalonRak(ad, der ? (ku >= 0 ? L.T(Lig.Ad(ku)) + " · " + ku : L.T("Yerleşme maçları")) : L.T("Seviye {0}", k != null ? k.seviye : 1)); SlArma(slRakArma, der ? ku : -2); SalonPano("");
            var b = Yazi(Buyuk(L.T("Rakip bulundu")), Px(40, 32), "salon-bulundu"); b.style.whiteSpace = WhiteSpace.NoWrap; SatirSigdir(b, .5f); slPanel.Add(b); Erisim.Etiket(b, L.T("Rakip bulundu") + ": " + ad, "baslik");
            if (der) { SalonKiyas(Derece.Kupa >= 0 ? Derece.LigAdi : "–", L.T("Lig"), ku >= 0 ? L.T(Lig.Ad(ku)) : "–"); SalonKiyas(Derece.Kupa >= 0 ? Derece.Kupa.ToString(L.Kultur) : "–", Buyuk1(L.T("kupa")), ku >= 0 ? ku.ToString(L.Kultur) : "–"); }
            SalonKiyas((Ayar.gear != null ? Ayar.gear.Seviye() : 1).ToString(), L.T("Seviye"), (k != null ? k.seviye : 1).ToString());
            int kz, ky; if (der && Derece.Beklenen(k, out kz, out ky))
            {
                var ks = new VisualElement { pickingMode = PickingMode.Ignore }; ks.AddToClassList("salon-karolar"); slPanel.Add(ks);
                ks.Add(SalonSonuc(L.T("Kazanırsan"), "+" + kz, true)); ks.Add(SalonSonuc(L.T("Kaybedersen"), ky == 0 ? "0" : "−" + ky, false));
            }
            slPanel.Add(Yazi(der ? L.T("11 sayı · Ekipmanlar eşit") : L.T("11 sayı · Kupa değişmez"), 14, "salon-alt-not"));
            var iz = SalonCubuk(1); iz.AddToClassList("salon-geri"); slEylem.Add(iz); var d = iz[0]; d.style.transitionProperty = new List<StylePropertyName> { "width" }; d.style.transitionTimingFunction = new List<EasingFunction> { EasingMode.Linear }; d.style.transitionDuration = new List<TimeValue> { new TimeValue(BULUNDU_SN, TimeUnit.Second) };
            d.schedule.Execute(() => d.style.width = Length.Percent(0)).StartingIn(40);
        }
        void SalonKiyas(string a, string ad, string b)
        {
            var w = new VisualElement { pickingMode = PickingMode.Ignore }; w.AddToClassList("salon-kiyas"); slPanel.Add(w); var x = Yazi(a, 18, "salon-kiyas-ben"); var o = Yazi(ad, 14, "soluk"); var y = Yazi(b, 18, "salon-kiyas-rakip"); foreach (var l in new[] { x, y }) { l.style.flexGrow = 1; l.style.flexBasis = 0; l.style.whiteSpace = WhiteSpace.NoWrap; SatirSigdir(l, .6f); }
            y.style.unityTextAlign = TextAnchor.MiddleRight; w.Add(x); w.Add(o); w.Add(y); Erisim.Etiket(w, ad + ": " + L.T("Sen") + " " + a + ", " + L.T("Rakip") + " " + b, "metin");
        }
        VisualElement SalonSonuc(string ad, string v, bool iyi) { var k = new VisualElement { pickingMode = PickingMode.Ignore }; k.AddToClassList("salon-sonuc"); if (iyi) k.AddToClassList("salon-sonuc--iyi"); k.Add(Yazi(ad, 14, "soluk")); var sy = Yazi(v + " " + L.T("kupa"), 24, "salon-sayi"); if (K <= 1.35f) SatirSigdir(sy, .6f); k.Add(sy); Erisim.Etiket(k, ad + ": " + v + " " + L.T("kupa"), "metin"); return k; }
        void SalonBulunduAdim()
        {
            if (TaniSalon) return;
            if (Online.oturum != slOturum || slOturum == null || slOturum.durum != Oturum.Durum.Hazir) { SalonBulunduBitir(); slNot = L.T("Rakip ayrıldı. Yeniden arayabilirsin."); SalonYenile(); SalonAfis(); return; }
            if (Time.realtimeSinceStartup - slBulunduT < BULUNDU_SN || slBasla == null) return; var b = slBasla; slBasla = null; b();   // perde kapanırken sahne yerinde kalır; maç kurulunca sayfa kapanır (SalonMacBasladi)
        }
        void SalonBulunduBitir() { slBulundu = false; slBasla = null; slOturum = null; }
        public void SalonMacBasladi() { SalonBulunduBitir(); SalonDoku(false); }
    }
}
