// Menü yapı taşları (UI Toolkit, 2026-10-26): yazı, düğme, seçim çipi, kart, simge. Biçim Resources/ui/menu_stil.uss.te,
// burada yalnız davranış ve yazı boyutu.
// Neden yazı boyutu kodda: USS'te em/rem yok (yalnız px ve %), Dynamic Type çarpanı (Ayar.MenuYaziK) stil dosyasından
// verilemiyor. Her yazı oluşturulurken taban boyut × K yazılır; K değişince menü baştan kurulur (yalnız o an, karede değil).
// Neden düğme Button değil VisualElement + Clickable: varsayılan temanın .unity-button kuralları (çerçeve, gri zemin,
// :hover) ile yarışmamak için; dokunma alanı (≥ 44 pt) ve basılı görünüm (:active) USS'te.
// Neden simgeler dokudan: ✓ ⚙ 🔒 gibi glifler varsayılan yazı tipinde olmayabilir (cihazda kare kutu görünür riski);
// simgeler açılışta bir kez koddan çizilir (Kit dokuları gibi), Image.tintColor ile boyanır. Seçili durum yalnız renkle
// verilmez: çipte ✓ simgesi, sekmede üst çizgi + kalın yazı.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // 2026-10-26 Yayın Gecesi paleti (menu_stil.uss kök değişkenleriyle aynı değerler; kodda boyanan simgeler ve dokular için).
        // CAMGOBEGI adı geriye uyum için kaldı: seçili/şimdi rengi artık limon (bkz. menu_stil.uss başı); GOK ikincil veri.
        // 2026-10-27 yön C "Gün Batımı Salonu" (yasin karar kartı): değerler USS kökündeki C değerleri. Adlar aynı kaldı (başka
        // dallar bu adları kullanıyor): CAMGOBEGI = TURUNCU = seçili/şimdi/ilerleme; LIMON yalnız "sen"; MERCAN = rakip (değeri
        // orkide, birincil eylemin turuncu ailesinden ayrılsın diye; neden ve ölçü menu_stil.uss başında); KOYU = sıcak
        // koyu yazı/simge (turuncu ve limon üstünde Lc 63 / 86); MUREKKEP = zemin.
        // 2026-11-22 Stadyum Pop (yasin: "stadyum pop tan devam edelim, ama ai unslop olmalı"): değerler menu_stil.uss kökü.
        // Adlar yine aynı (başka dallar kullanıyor). TURUNCU / CAMGOBEGI artık sarı #FFC93C: "bas, şimdi, seçili" tek vurgu.
        // MUREKKEP = kort mavisi zemin; KOYU = mürekkep #1B2340 (sarı üstünde 10:1); SEKME_SOLUK beyaz sekme çubuğunda soluk simge.
        public static readonly Color LIMON = Kit.Hex("#C9EE4B"), CAMGOBEGI = Kit.Hex("#FFC93C"), GOK = Kit.Hex("#A9D6FF"), MERCAN = Kit.Hex("#E99BFF"), ALTIN = Kit.Hex("#F9D272"),
            SOLUK = Kit.Hex("#D6E2FF"), KOYU = Kit.Hex("#1B2340"), MUREKKEP = Kit.Hex("#2659BE"), YAZI = Kit.Hex("#FFFFFF");
        public static readonly Color TURUNCU = Kit.Hex("#FFC93C"), CTA_MUREKKEP = Kit.Hex("#1B2340"), CTA_OK = Kit.Hex("#FFC93C"), RAKIP = Kit.Hex("#E99BFF"), SEKME_SOLUK = Kit.Hex("#5A6690"), SEKME_ACIK = Kit.Hex("#DCE5FF");   // SEKME_ACIK: mürekkep yüzen çubukta seçili olmayan simge (≈13:1)
        // Birincil eylem degradesi (yön C: taslakta yatay #FF7A5C → #FFA04D). Dokuda dikey, çünkü 9 dilimde yan dilimler
        // sabit kalır, orta gerilir: dikey degrade her genişlikte aynı görünür. Alt ton #FF7A5C değil #FF9458: alt satır
        // (14–15 pt) koyu yazı orada durur; #FF7A5C üstünde Lc 53 (sınırın altı), #FF9458 üstünde 60,7, altı satırın ortasında 62.
        // 2026-11-22 Stadyum Pop: sarı, üstte bir tık açık; alt dudak Egik(golge) ile koyu sarı (3B tıknaz düğme, mürekkep konturu USS).
        public static readonly Color CTA_UST = Kit.Hex("#FFD34C"), CTA_ORTA = Kit.Hex("#FFCB40"), CTA_ALT = Kit.Hex("#FFC535");   // 2026-12-22 Konsept 03: menünün düz sarısı (maç sonu büyük düğmesi)

        public const float YAZI_MIN = 11;
        // Avatar içi (2026-10-31): karakter portresi (Portre) varsa dairenin içinde, yoksa eski insan simgesi.
        void AvatarIc(VisualElement av, Texture portre, int ikonPx)
        {
            if (portre == null) { av.Add(Ikon(Ikonlar.Kisi, ikonPx, KOYU)); return; }
            av.AddToClassList("avatar--portre"); var im = new Image { image = portre, scaleMode = ScaleMode.ScaleAndCrop }; im.AddToClassList("avatar-resim"); im.pickingMode = PickingMode.Ignore; av.Add(im);
        }
        // Yazı rolleri (2026-12-26, tasarım şartnamesi): menüde yalnız 11 · 13 · 15 · 17 · 22 · 28 · 34 boyları vardır (sekme, dipnot, açıklama,
        // gövde/düğme, başlık 2, başlık 1, büyük başlık). Çağrı yerindeki ara boylar burada en yakın üst role oturur; tek kapı burasıdır.
        // 11'in altı (ölçeğe ters bölünmüş vitrin yazısı) ve 36'nın üstü (skor, seviye sayısı gibi gösteri sayıları) olduğu gibi kalır.
        static float Rol(float px)
        {
            if (px <= 11f || px > 36f) return px;
            return px < 14f ? 13f : px < 16f ? 15f : px < 20f ? 17f : px < 26f ? 22f : px < 31f ? 28f : 34f;
        }
        Label Yazi(string t, float px, string cls = null)
        {
            var l = new Label(t); l.AddToClassList("yazi"); if (cls != null) l.AddToClassList(cls);
            // 2026-10-27 (duyarlı yerleşim): taban ne olursa olsun en az 11 birim (panel birimi telefonda ≥ 1 pt; Apple HIG en küçük
            // okunur boy 11 pt). Eskiden kilit rozetleri 10, "Sistem" ×0,9'da 11'lik etiketler 10 çıkıyordu.
            l.style.fontSize = Mathf.Max(YAZI_MIN, Mathf.Round(Rol(px) * K)); l.pickingMode = PickingMode.Ignore;
            if (SembolVar(t)) { l.AddToClassList("sembol"); if (temaFontVar) l.style.unityFontDefinition = temaFont; }
            return l;
        }
        // Sembol (2026-10-26, Barlow geçişi): ✓ ✗ ★ ◆ Barlow'da yok (kare kutu çıkar). Bu glifleri taşıyan yazı temanın kendi
        // yazı tipinde kalır (bugünkü görünüş birebir): tema yazı tipi kökten (Barlow atanmamış belge kökü) ilk yerleşimde
        // okunur (UiKok.Update), o ana kadar kurulan .sembol yazılara o an yazılır.
        static bool SembolVar(string t) { return t != null && t.IndexOfAny(SEMBOL) >= 0; }
        static readonly char[] SEMBOL = { '✓', '✗', '★', '☆', '◆' };
        StyleFontDefinition temaFont; bool temaFontVar;
        void TemaFontOku()
        {
            if (temaFontVar || doc == null || doc.rootVisualElement == null) return;
            var fd = doc.rootVisualElement.resolvedStyle.unityFontDefinition;
            if (fd.fontAsset == null && fd.font == null) return;
            temaFont = new StyleFontDefinition(fd); temaFontVar = true;
            kok.Query<Label>(null, "sembol").ForEach(l => l.style.unityFontDefinition = temaFont);
        }
        // Yayın başlığı (2026-10-26, yön A): Barlow Condensed italik, BÜYÜK harf (Türkçe i → İ, ı → I; CultureInfo("tr-TR")
        // iOS'ta değişmez kültür modunda güvenilmez). En uzun kelime satıra sığmazsa yazı küçülür (KelimeSigdir): ×2'de
        // "ŞAMPİYONASI" hece ortasından bölünmesin; boşluktan sarma serbest.
        Label Baslik(string t, float px, string cls = null)
        {
            var l = Yazi(Buyuk(t), px, "baslik"); if (cls != null) l.AddToClassList(cls); KelimeSigdir(l); return l;
        }
        public static string Buyuk(string s)
        {
            if (string.IsNullOrEmpty(s)) return s; if (!L.En) s = s.Replace('i', 'İ').Replace('ı', 'I');
            return s.ToUpperInvariant();
        }
        void KelimeSigdir(Label l, float minOran = .6f)
        {
            float taban = l.style.fontSize.value.value;
            l.RegisterCallback<GeometryChangedEvent>(e => KelimeOlc(l, taban, minOran));
        }
        // Tek satıra sığdır (2026-11-16 inceleme, fikir 02:05 #7; r163 "MAHALLE SALONU" plakada iki satırdı, kutucuklar sekme
        // çubuğuna dayanıyordu): bütün yazı taban boyutun %75'ine kadar küçülerek tek satıra sığıyorsa öyle; sığmıyorsa KelimeOlc
        // (sarma serbest, sözcük bölünmez). Hedef hep taban boyuttan hesaplanır: boyut değişince yeniden ölçmek aynı sonucu verir,
        // GeometryChanged döngüsü kurmaz (r133 dersi). Büyük yazıda (K > 1,35) çağrılmaz: orada okunurluk önce, sarma kalır.
        void SatirSigdir(Label l, float minOran = .75f)
        {
            float taban = l.style.fontSize.value.value;
            l.RegisterCallback<GeometryChangedEvent>(e =>
            {
                float w = l.contentRect.width; if (float.IsNaN(w) || w <= 1 || taban <= 0 || string.IsNullOrEmpty(l.text)) return;
                float simdi = l.resolvedStyle.fontSize; if (float.IsNaN(simdi) || simdi <= 0) return;
                var o = l.MeasureTextSize(l.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined);
                float gen = o.x * taban / simdi; if (float.IsNaN(gen) || gen <= 0) return;
                float hedef = Mathf.Min(taban, Mathf.Floor(taban * (w - 2) / gen * 2) / 2);
                if (hedef < taban * minOran) { KelimeOlc(l, taban, .6f); return; }
                if (BoyDegis(hedef, simdi)) l.style.fontSize = hedef;
            });
        }
        // Yanında ok duran kısa yazı (2026-12-28, 320x568 Profil "Görünümünü değiştir"): kutu tam yazı kadar olunca yuvarlama payı yüzünden
        // bir satırlık yer alıp iki satır çiziliyor, ikinci satır kartın altından taşıyordu. Satıra sığıyorsa sarma kapanır (boy aynı kalır);
        // sığmıyorsa (büyük yazı) eskisi gibi sözcük arasından sarar ve kart uzar.
        static void SigarsaTekSatir(Label l, VisualElement satir, VisualElement yan)
        {
            satir.RegisterCallback<GeometryChangedEvent>(e =>
            {
                float yer = satir.contentRect.width - yan.layout.width - yan.resolvedStyle.marginLeft - yan.resolvedStyle.marginRight; if (float.IsNaN(yer) || yer <= 1 || string.IsNullOrEmpty(l.text)) return;
                float gen = l.MeasureTextSize(l.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x; if (float.IsNaN(gen) || gen <= 0) return;
                var ws = gen <= yer - 1 ? WhiteSpace.NoWrap : WhiteSpace.Normal; if (l.resolvedStyle.whiteSpace != ws) l.style.whiteSpace = ws;
            });
        }
        // Kısa tek satır (fiyat): boy tutuyorsa ya da 11'e kadar küçülünce sığıyorsa hiç sarmaz, tutmuyorsa sözcük arasından iki satır.
        // Sarma serbestken tam sınırdaki yazı (320×568 "750 Feathers", 78 birimlik kart) bir satırlık yer alıp iki satır çiziliyordu
        // (r1376, r1377). Yazı kabının bütün genişliğini alır (width %100; kap da kartın genişliğinde olmalı): genişlik yazıdan gelirse
        // her küçülme kabı da daraltıp ölçüyü kovalıyordu (r1378). Yazının eni yalnız taban boyda ölçülür, sonuç yalnız kaba bağlıdır.
        void TekSatirYaDaSar(Label l)
        {
            float taban = l.style.fontSize.value.value, gen = 0; l.style.width = Length.Percent(100);
            l.RegisterCallback<GeometryChangedEvent>(e =>
            {
                float w = l.contentRect.width; if (float.IsNaN(w) || w <= 1 || taban <= 0 || string.IsNullOrEmpty(l.text)) return;
                float simdi = l.resolvedStyle.fontSize; if (float.IsNaN(simdi) || simdi <= 0) return;
                if (gen <= 0 || Mathf.Abs(simdi - taban) < .1f) { var o = l.MeasureTextSize(l.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined); gen = o.x * taban / simdi; }
                if (float.IsNaN(gen) || gen <= 0) { gen = 0; return; }
                float hedef = Mathf.Min(taban, Mathf.Floor(taban * (w - 1) / gen * 2) / 2);
                bool tek = hedef >= Mathf.Min(taban, Mathf.Max(YAZI_MIN, taban * .9f)); var ws = tek ? WhiteSpace.NoWrap : WhiteSpace.Normal;
                if (l.resolvedStyle.whiteSpace != ws) l.style.whiteSpace = ws;
                if (!tek) KelimeOlc(l, taban, .6f); else if (BoyDegis(hedef, simdi)) l.style.fontSize = hedef;
            });
        }
        static void KelimeOlc(Label l, float taban, float minOran)
        {
            float w = l.contentRect.width; if (float.IsNaN(w) || w <= 1 || taban <= 0 || string.IsNullOrEmpty(l.text)) return;
            float simdi = l.resolvedStyle.fontSize; if (float.IsNaN(simdi) || simdi <= 0) return;
            float en = 0; foreach (var k in SozcukParca(l.text)) { var o = l.MeasureTextSize(k, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined); if (o.x > en) en = o.x; }
            float gen = en * taban / simdi; if (float.IsNaN(gen) || gen <= 0) return;
            float hedef = Mathf.Clamp(Mathf.Floor(taban * Mathf.Min(1, (w - 2) / gen) * 2) / 2, Mathf.Min(taban, Mathf.Max(YAZI_MIN, Mathf.Round(taban * minOran))), taban);   // 2026-10-27: küçülme de 11'in altına inmez
            if (BoyDegis(hedef, simdi)) l.style.fontSize = hedef;
        }
        // Yazı ölçüsü boyla tam orantılı değil: 15'te "14,5" çıkan hedef 14,5'te "15" çıkabiliyor ve sayfa her karede yeniden yerleşiyordu
        // (2026-12-26, r1185). Yarım puntoluk büyüme yapılmaz; küçülme ve gerçek büyüme (kap genişleyince) eskisi gibi.
        static bool BoyDegis(float hedef, float simdi) { return hedef < simdi - .25f || hedef > simdi + .75f; }
        // Dokulu öğe (eğik plaka, gradyan): arka plan dokusu koddan, dilim değerleri USS'te (sınıf).
        static void Doku(VisualElement v, Texture2D t) { if (t != null) v.style.backgroundImage = new StyleBackground(t); }
        // Ana düğme biçimi: üst satır kalın, isteğe bağlı alt satır küçük.
        VisualElement Dugme(string t, Action a, string cls = null, string alt = null, float px = 16)
        {
            var d = new VisualElement(); d.AddToClassList("dugme"); if (cls != null) d.AddToClassList(cls);
            if (cls == "dugme--birincil") Doku(d, Ikonlar.SariDudak ?? Ikonlar.JoleSari);   // 2026-11-29 konsept birebir: parlak sarı yüzey (UiOge Jole)
            // 2026-11-29 (yasin: "seçtiğimiz buton tipleri tüm uygulamada aynı olmamalı mı, ana sayfada cam diğer yerlerde farklı"):
            // ikincil düğmeler (sınıfsız, ikincil kart, küçük düğme) ana sayfa kutucuklarıyla aynı camsı parlak yüzeyi alır. Sarı =
            // birincil, cam = ikincil; hayalet, pasif ve seçim çipleri kendi görünüşünde kalır (anlamları farklı).
            else if (cls == null || cls == "ikincil-kart" || cls == "kucuk-dugme") { Doku(d, Ikonlar.JoleCam); d.AddToClassList("dugme--cam"); }
            // 2026-12-22 Konsept 03 bitiş (yasin: "buton komponent iyileştirmeleri de bitirilmeli"): hayalet, deneme bırak, model seç ve
            // simge düğmesi ayrı CSS kutularıydı (kare kenar, kendi yarıçapı, alt kenar). Hepsi aynı ikincil yüzey: tek ortak bileşen.
            // Pasif düğme kendi soluk dokusunda (aynı köşe ve dilim), basınca kıpırdamaz.
            else if (cls == "dugme--hayalet" || cls == "deneme-birak" || cls == "model-dugme" || cls == "ikon-dugme") { Doku(d, Ikonlar.JoleCam); d.AddToClassList("dugme--cam"); }
            else if (cls == "dugme--pasif") { Doku(d, Ikonlar.JolePasif ?? Ikonlar.JoleCam); d.AddToClassList("dugme--cam"); }
            // 2026-11-22 inceleme (fikir 17:06 #2): sondaki "  ›" / "  ↗" yazının parçasıydı, VoiceOver her satırda oku da okuyordu
            // ve iki ok kalıbı vardı (Nasıl oynanır satırları oku ayrı öğe çiziyor). Ok burada ayrılır: sağda dokunulmaz ayrı öğe,
            // erişim adı oksuz; "↗" dış bağlantı demek, etikete "Tarayıcıda açılır" kendiliğinden eklenir. Çağrı yerleri aynı.
            string ok = null;
            if (t != null && t.Length > 3 && (t.EndsWith("  ›") || t.EndsWith("  ↗"))) { ok = t.Substring(t.Length - 1); t = t.Substring(0, t.Length - 3); d.AddToClassList("dugme--ok"); }
            var ic = new VisualElement(); ic.AddToClassList("dugme-ic"); ic.pickingMode = PickingMode.Ignore; d.Add(ic);
            ic.Add(Yazi(t, px, "dugme-yazi"));
            if (!string.IsNullOrEmpty(alt)) ic.Add(Yazi(alt, px * .78f, "dugme-alt"));
            if (ok != null) { var ol = Yazi(ok, px + 2, "dugme-ok"); ol.pickingMode = PickingMode.Ignore; d.Add(ol); }
            // 2026-12-22 Konsept 03: birincil düğme yazısı solda, sağda iki çapraz çizgi ve mürekkep ok (konsept "Maça başla  //  →").
            // Süs; dokunuş ve ekran okuyucu düğmenin kendisinde. Kendi oku olan düğmede ("  ›") eklenmez.
            else if (cls == "dugme--birincil")
            {
                d.AddToClassList("dugme--k3ok");
                var cz = new Image { image = Ikonlar.CtaCizgi, scaleMode = ScaleMode.StretchToFill, tintColor = new Color(.78f, .5f, .02f, .28f) }; cz.AddToClassList("k3-cizgi"); cz.pickingMode = PickingMode.Ignore; d.Add(cz);
                var okk = new VisualElement(); okk.AddToClassList("k3-ok"); okk.pickingMode = PickingMode.Ignore; okk.Add(Ikon(Ikonlar.Ok, 22, CTA_MUREKKEP)); d.Add(okk);
            }
            string olcAd = t; if (a != null) d.AddManipulator(new Clickable(() => { Tik(d); Olcum.Dugme(L.Kaynak(olcAd), null); a(); }));   // ölçüm: düğme adı Türkçe anahtar (L.Kaynak); 2026-11-06: çip ve büyük düğme gibi her düğme dokunuşta ince tık (hareketi azaltta Hap susar); 2026-11-19 ses de burada (Tik)
            string et = string.IsNullOrEmpty(alt) ? t : t + ", " + alt; if (ok == "↗") et += ". " + L.T("Tarayıcıda açılır");
            Erisim.Etiket(d, et, "dugme", false, a == null);
            return d;
        }
        VisualElement Pasif(string t, string alt = null) { var d = Dugme(t, null, "dugme--pasif", alt); return d; }
        // Elle kurulan simge düğmesi (ok, büyüt, oynat) ortak ikincil yüzeyi alsın (2026-12-22 düğme sistemi).
        void IkincilYuzey(VisualElement d) { Doku(d, Ikonlar.JoleCam); d.AddToClassList("dugme--cam"); }
        // Seçim çipi: seçili olan ✓ ile de okunur (renk körlüğü); dokununca hafif titreşim (HTML/IMGUI Chip ile aynı).
        VisualElement Cip(string t, bool secili, Action a, string alt = null, bool sar = false)
        {
            var d = new VisualElement(); d.AddToClassList("dugme"); d.AddToClassList("cip"); if (secili) d.AddToClassList("cip--secili");
            // 2026-11-30 (yasin, Profil › Unvan görseli: "butonlar hala standart hale gelememiş, ayrışma olmamalı"): seçim çipi de
            // diğer düğmelerle aynı yüzeyi taşır: seçili değilken cam (ikincil), seçiliyken sarı. Sarı yüzey çipin içinde hazır
            // durur, USS .cip--secili ile görünür; böylece seçimi sınıfla değiştiren her yer (CipDurum, Ayarlar, Antrenman) aynı
            // kalır. Sekme şeridi ve kapsül segment çipleri yüzeysizdir (USS renk tonu saydam: alt çizgi ve kayan başparmak dili).
            Doku(d, Ikonlar.JoleCam); var sy = new VisualElement(); sy.AddToClassList("cip-sari"); sy.pickingMode = PickingMode.Ignore; Doku(sy, Ikonlar.JoleSari); d.Add(sy);
            var ic = new VisualElement(); ic.AddToClassList("cip-ic"); ic.pickingMode = PickingMode.Ignore; d.Add(ic);
            if (secili) { var tk = Ikon(Ikonlar.Tik, 16, KOYU); tk.AddToClassList("cip-tik"); ic.Add(tk); }   // 2026-11-07: seçili dili turuncu çerçeve + ✓ (krem dolgu kalktı); segment sekmesinde ✓ gizli (USS); 2026-11-22 Stadyum Pop: sarı dolgu üstünde mürekkep ✓
            var yz = new VisualElement(); yz.AddToClassList("cip-yazilar"); yz.pickingMode = PickingMode.Ignore; ic.Add(yz);
            var ty = Yazi(t, 14, "dugme-yazi"); yz.Add(ty); if (!string.IsNullOrEmpty(alt)) yz.Add(Yazi(alt, 12, "dugme-alt"));
            // 2026-12-23 (r709/r716 iPad Dolap: "Erkek Hamamböceği" 103>72, "Bu görünüşü kaydet" 100>72): dar sütunda iki sözcüklü ad
            // tek satıra 11 pt'de de sığmıyordu. sar: ad sözcük arasından iki satıra iner, sözcük bölünmez (gerekirse SozcukSigdir küçültür).
            // 2026-12-25 (r1085 iPad ×2: "Erkek Hamamböceği" 77>74): flex-shrink artık satır içi değil USS'te (.cip--sar .dugme-yazi);
            // satır içi değer büyük yazının "küçülme" kuralını eziyor, iki satırlık ad 3 pt kırpılıyordu.
            if (sar) { d.AddToClassList("cip--sar"); ty.style.whiteSpace = WhiteSpace.Normal; ty.style.unityTextAlign = TextAnchor.MiddleCenter; SozcukSigdir(ty); }   // 2026-11-29 (fikir 22:06 #4): 11,5 basamak dışı ve HIG 11 alt sınırına yapışıktı → 12
            if (a != null) d.AddManipulator(new Clickable(() => { Tik(d); Olcum.Dugme("cip_" + L.Kaynak(t), null); a(); }));
            Erisim.Etiket(d, string.IsNullOrEmpty(alt) ? t : t + ", " + alt, "dugme", secili, a == null);
            Sigdir(d, .7f, sar ? new[] { "dugme-alt" } : null); return d;
        }
        // Çipin seçili hâlini yerinde yazar (çerçeve sınıfı, ✓, erişim durumu); sayfa kurulmadan aç/kapa için (2026-11-22, fikir 12:06 #6).
        void CipDurum(VisualElement d, bool secili)
        {
            d.EnableInClassList("cip--secili", secili); var ic = d.Q(className: "cip-ic"); var tk = d.Q(className: "cip-tik");
            if (secili && tk == null && ic != null) { tk = Ikon(Ikonlar.Tik, 16, d.ClassListContains("cip--anahtar") ? YAZI : KOYU); tk.AddToClassList("cip-tik"); ic.Insert(0, tk); }
            else if (!secili && tk != null) tk.RemoveFromHierarchy();
            var eb = d.userData as ErisimBilgi; if (eb != null) eb.secili = secili;
        }
        // Aç/kapa çipi (2026-12-03 inceleme, fikir 02:05 #1; §8.2 kural 6): Antrenman'da Top izi / Saha sınırı tek seçimli zorluk
        // çipleriyle aynı sarıdaydı; ekranda beş sarı yüzey vardı ve oyuncu "Top izi"ni "Kolay" gibi dörtten bir seçim sanıyordu.
        // Sarı yalnız birincil eylem + tek seçim + aktif sekme. Açık aç/kapa = cam yüzey + beyaz ✓ + kalın yazı (biçimle okunur,
        // renkle değil); kapalı = bugünkü cam. Limon "sen/kazanç" rolünde olduğu için kenar rengi olarak kullanılmadı. Satır
        // boyu yetmeyen yerde (Antrenman çip satırı) kullanılır; yer olan yerde AnahtarSatir tercih edilir.
        VisualElement AnahtarCip(VisualElement d)
        {
            d.AddToClassList("cip--anahtar"); var tk = d.Q<Image>(className: "cip-tik"); if (tk != null) tk.tintColor = YAZI;
            return d;
        }
        // Aç/kapa satırı (2026-11-10 inceleme, fikir 02:05 #2): Ayarlar'da Ses/Müzik/Titreşim/Hareket tek seçimli çiplerle aynı
        // görünüyordu (turuncu çerçeve + ✓) ve çip metni durumla değişiyordu ("Ses açık" ↔ "Ses kapalı"): eylem mi durum mu
        // okunmuyordu, "Titreşim açık" TR'de kesiliyordu. HIG kalıbı: solda sabit ad, sağda anahtar. Durum üç yolla okunur:
        // topun konumu, topta ✓ (renk körlüğü) ve anahtarın solunda "açık/kapalı" yazısı (Duraklat'taki "Ses: açık" yazılı satır
        // kararıyla aynı dil). Bütün satır dokunma alanı (≥ 56 pt). a null ise pasif (ör. sistemden gelen Hareketi azalt).
        // İnceleme 2026-11-15 12:05 #4–#6: (1) satır artık ayrı cam düğme değil, §6.4 liste satırı (.liste-satir, ≥56); dört
        // anahtar ListeGrup'la tek cam kartta, aralarında ayırıcı (iOS Ayarlar kalıbı). (2) Görünen "açık/kapalı" yazısı kalktı:
        // durum topun konumu (biçim, renkten bağımsız) + açıkta ✓ ile görünür, erişim etiketi durumu yine söyler. (3) Dokununca
        // top yerinde kayar (.18 sn, USS translate) ve ray solar; eskiden sayfa baştan kurulup top yeni yerde beliriyordu.
        // Çağıranın sayfa yenilemesi DegistiSonra ile geçiş bitince gelir; hareketi azaltta geçiş 0 sn (USS .az-hareket).
        VisualElement AnahtarSatir(string ad, bool acik, Action a, string not = null)
        {
            var d = new VisualElement(); d.AddToClassList("liste-satir"); d.AddToClassList("anahtar-satir"); if (a == null) d.AddToClassList("anahtar-satir--pasif");
            var yz = new VisualElement(); yz.AddToClassList("anahtar-yazilar"); yz.pickingMode = PickingMode.Ignore; d.Add(yz);
            // 2026-12-24 (tur r1024, 320 pt ×2): uzun tek sözcük ("istatistiklerini") harf ortasından bölünüyordu; sığmazsa yazı küçülür.
            { var adY = Yazi(ad, 15, "dugme-yazi"); SozcukSigdir(adY); yz.Add(adY); } if (!string.IsNullOrEmpty(not)) yz.Add(Yazi(not, 12, "dugme-alt"));
            var ray = new VisualElement(); ray.AddToClassList("anahtar"); if (acik) ray.AddToClassList("anahtar--acik"); ray.pickingMode = PickingMode.Ignore; d.Add(ray);
            var top = new VisualElement(); top.AddToClassList("anahtar-top"); top.pickingMode = PickingMode.Ignore; ray.Add(top);
            var tik = Ikon(Ikonlar.Tik, 14, MUREKKEP); tik.pickingMode = PickingMode.Ignore; top.Add(tik); tik.style.display = acik ? DisplayStyle.Flex : DisplayStyle.None;
            string etiket = string.IsNullOrEmpty(not) ? ad : ad + ", " + not; bool durum = acik;
            if (a != null) d.AddToClassList("basilir");
            if (a != null) d.AddManipulator(new Clickable(() =>
            {
                Yerel.Hap("tick"); durum = !durum;
                ray.EnableInClassList("anahtar--acik", durum); tik.style.display = durum ? DisplayStyle.Flex : DisplayStyle.None;
                Erisim.Etiket(d, etiket, "dugme", durum, false, L.T(durum ? "açık" : "kapalı"));
                a();
            }));
            Erisim.Etiket(d, etiket, "dugme", acik, a == null, L.T(acik ? "açık" : "kapalı"));
            return d;
        }
        // Değerli satır (2026-11-16 inceleme, fikir 17:05 #6; iOS Ayarlar "Zil sesi: Yansıma ›" kalıbı): solda sabit ad, sağda
        // seçili değer + ›; dokununca sıradakine döner. Üç kademeli küçük ses ayarı için ayrı başlık + çip satırı gerekmesin.
        // Değer yazıyla görünür (renk yok), erişim etiketi yeni değeri söyler; tıkta tick. Bütün satır dokunma alanı (≥ 56 pt).
        VisualElement DegerSatir(string ad, string[] degerler, int secili, Action<int> a)
        {
            var d = new VisualElement(); d.AddToClassList("liste-satir"); d.AddToClassList("anahtar-satir");
            var yz = new VisualElement(); yz.AddToClassList("anahtar-yazilar"); yz.pickingMode = PickingMode.Ignore; d.Add(yz);
            yz.Add(Yazi(ad, 15, "dugme-yazi"));
            int s = Mathf.Clamp(secili, 0, degerler.Length - 1);
            // 2026-12-05 inceleme (fikir 07:09 #4): sağdaki "›" HIG'de "başka sayfaya gider" demek, burada değer yerinde dönüyordu
            // (GitSatir'ın › işareti doğru kalır). İşaret kalktı; yeni değer .14 sn opaklıkla gelir (yalnız dokunuşta, USS geçişi),
            // hareketi azaltta yalnız yazı değişir.
            var dg = Yazi(degerler[s], 15, "dugme-alt"); dg.AddToClassList("deger-yazi"); dg.pickingMode = PickingMode.Ignore; d.Add(dg);
            d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() =>
            {
                Yerel.Hap("tick"); s = (s + 1) % degerler.Length; dg.text = degerler[s];
                if (!Ayar.reduce) { dg.style.opacity = 0f; dg.schedule.Execute(() => dg.style.opacity = 1f).StartingIn(16); }
                Erisim.Etiket(d, ad, "dugme", false, false, degerler[s]); a(s);
            }));
            Erisim.Etiket(d, ad, "dugme", false, false, degerler[s]);
            return d;
        }
        // Git satırı (2026-11-28 finalize): DegerSatir görünüşü (solda ad, sağda değer + ›), dokununca başka yeri açar. Tek başına
        // duran küçük hap düğmeler (Saha, Nasıl oynanır, Atölye yönlendirmesi) iPad'de sahipsiz yüzüyordu; liste satırı tam genişlik.
        VisualElement GitSatir(string ad, string deger, Action a)
        {
            var d = new VisualElement(); d.AddToClassList("liste-satir"); d.AddToClassList("anahtar-satir");
            var yz = new VisualElement(); yz.AddToClassList("anahtar-yazilar"); yz.pickingMode = PickingMode.Ignore; d.Add(yz);
            yz.Add(Yazi(ad, 15, "dugme-yazi"));
            var dg = Yazi((string.IsNullOrEmpty(deger) ? "" : deger + "  ") + "›", 15, "dugme-alt"); dg.AddToClassList("deger-yazi"); dg.pickingMode = PickingMode.Ignore; d.Add(dg);
            d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() => { Tik(); a(); }));
            Erisim.Etiket(d, ad, "dugme", false, false, deger);
            return ListeGrup(d);
        }
        // Maç uzunluğu + tahmini süre (2026-12-14, profil değerlendirmesi B6 "kısa oturum garantisi"): kısa oturumlu oyuncu maça
        // girmeden ne kadar süreceğini görür. Süre tahmindir (5 sayı ~2 dk, Hızlı maç seçicisindeki "Yaklaşık 2 dakika" ile aynı;
        // 11 ~5, 21 ~10 aynı orandan); TestFlight süre ölçümü gelince burası ayarlanır.
        static string SayiSure(int n) { return L.T("{0} sayı · ~{1} dk", n, n <= 5 ? 2 : n <= 7 ? 3 : n <= 11 ? 5 : n <= 15 ? 7 : 10); }   // 2026-12-17: 7 ve 15 sayı (kariyer)
        // §6.4 grup: satırlar tek cam kartta, aralarında 1 pt ayırıcı (simgesiz satırda inset 16), son satırdan sonra yok.
        VisualElement ListeGrup(params VisualElement[] satirlar)
        {
            var g = new VisualElement(); g.AddToClassList("liste-grup");
            int n = 0;   // null satır atlanır (yalnız bazı cihazlarda olan satır, ör. iOS bildirimi; 2026-12-14)
            for (int i = 0; i < satirlar.Length; i++)
            {
                if (satirlar[i] == null) continue;
                if (n++ > 0) { var ay = new VisualElement(); ay.AddToClassList("liste-ayirac"); ay.pickingMode = PickingMode.Ignore; g.Add(ay); }
                g.Add(satirlar[i]);
            }
            return g;
        }
        // Anahtar satırının sayfa yenilemesi: top kayarken sayfa baştan kurulmasın, geçiş (.18 sn) bitince. Hareketi azaltta hemen.
        void DegistiSonra() { if (Ayar.reduce || kok == null) Degisti(); else kok.schedule.Execute(() => Degisti()).StartingIn(200); }
        // Sığdır (2026-10-26, r13): dar çiplerde (segment, tutuş) tek kelimelik etiket hece ortasından bölünmesin ("Chara cter",
        // "Shoe s"). Etiket tek satıra alınır; çipin iç genişliğine sığmıyorsa yazı boyutu en çok minOran'a kadar küçülür.
        // Neden kodda: Unity 6000.0'da USS'te otomatik yazı boyutu yok. Hesap her seferinde taban boyuttan yapılır (şimdiki
        // boyuttan değil), çip genişliği yazıdan değil satırdan geldiği için GeometryChanged döngüye girmez.
        // 2026-11-07 dar çip kuralı (yasin "yap", arayüz cilası): her çipte etiket ve alt yazı tek satır; sığmazsa küçülür
        // (11 pt altına inmez). Cip() bunu kendisi çağırır; ikinci çağrı (eski çağıranlar) bir şey eklemez.
        void Sigdir(VisualElement d, float minOran = .7f, string[] siniflar = null)
        {
            if (d.ClassListContains("sigdir")) return; d.AddToClassList("sigdir");
            foreach (var sinif in siniflar ?? new[] { "dugme-yazi", "dugme-alt" })
            {
                var l = d.Q<Label>(null, sinif); if (l == null) continue;
                l.style.whiteSpace = WhiteSpace.NoWrap; l.style.flexShrink = 0f; float taban = l.style.fontSize.value.value;
                d.RegisterCallback<GeometryChangedEvent>(e => SigdirOlc(d, l, taban, minOran));
            }
        }
        // Satırın kırılabildiği parçalar (2026-12-22, 39 taşma): Unity boşlukta, sıfır genişlikli boşlukta (U+200B, Tayca sözcük
        // araları dil/th.json'da) ve tireden sonra kırar (r506 ×2 "Behind-the-/back"). Ölçüm de bu parçalarla yapılır; yalnız
        // boşlukla bölmek tireli adları ve boşluksuz Tayca cümleyi tek sözcük sayıp boşuna küçültüyordu.
        internal static System.Collections.Generic.List<string> SozcukParca(string m)
        {
            var l = new System.Collections.Generic.List<string>(); if (string.IsNullOrEmpty(m)) return l; int b = 0;
            for (int i = 0; i < m.Length; i++)
            {
                char c = m[i];
                if (c == ' ' || c == '\n' || c == '\t' || c == '\u200B') { if (i > b) l.Add(m.Substring(b, i - b)); b = i + 1; }
                else if (c == '-' && i > b) { l.Add(m.Substring(b, i - b + 1)); b = i + 1; }
            }
            if (m.Length > b) l.Add(m.Substring(b)); return l;
        }
        // Sözcük sığdır (2026-11-07, r127 Profil ×2 "Neighbourhoo/d player"): sarılan yazıda en uzun sözcük kaba sığmıyorsa Unity
        // onu harf ortasından böler. Yazı boyutu, en uzun sözcük satıra sığana kadar küçülür (11 pt altına inmez); sarma kalır.
        void SozcukSigdir(Label l)
        {
            float taban = l.style.fontSize.value.value; if (taban <= 0) return;
            // 2026-12-01 inceleme (fikir 02:06 #6, TAKILMA YOK): geri çağırım her yerleşim değişiminde (yalnız y kayması, kardeş
            // büyümesi, zorluk satırı açılınca) metni Split ile bölüp ölçüyordu (her seferinde dizi + dizgiler). Genişlik, metin ve
            // çözülmüş boyut aynıysa sonuç da aynı: atla. En uzun sözcük metin değişince bir kez bulunur. Boyut değişince bir tur
            // daha koşar (eski davranıştaki doğrulama turu).
            float sonW = -1, sonBoy = -1; string sonMetin = null, uzun = ""; int degisim = 0;
            l.RegisterCallback<GeometryChangedEvent>(e =>
            {
                float w = l.contentRect.width, simdi = l.resolvedStyle.fontSize; if (float.IsNaN(w) || w <= 1 || float.IsNaN(simdi) || simdi <= 0) return;
                if (Mathf.Abs(w - sonW) < .5f && simdi == sonBoy && ReferenceEquals(l.text, sonMetin)) return;
                if (!ReferenceEquals(l.text, sonMetin)) { degisim = 0; uzun = ""; foreach (var sz in SozcukParca(l.text)) if (sz.Length > uzun.Length) uzun = sz; }
                sonW = w; sonBoy = simdi; sonMetin = l.text; if (uzun.Length < 2) return;
                float gen = l.MeasureTextSize(uzun, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x * taban / simdi; if (gen <= 0) return;
                float hedef = Mathf.Clamp(Mathf.Floor(taban * Mathf.Min(1, (w - 2) / gen) * 2) / 2, Mathf.Min(taban, YAZI_MIN), taban);
                // 2026-11-19 inceleme (fikir 02:05 Ayarlar #1, r197 "Settings" 11 pt): büyümeyen etiketin genişliği yazının kendisi;
                // oran hep 1'in az altında kalıp her GeometryChanged'de yarım punto indiriyordu (19 → 11, 16 yerleşim turu). Sözcük
                // şimdiki boyutta zaten sığıyorsa küçültme yok; büyüme (kap genişleyince) serbest.
                if (hedef < simdi && gen * simdi / taban <= w) return;
                // 2026-12-26 (r1147 Koleksiyon "Kort", Dolap "Panda" kardeşlerinden küçüktü): etiketin genişliği yazının kendisiyken piksele
                // yuvarlama yarım birim eksik bırakıyor, her turda yarım punto iniyordu. Eksik bir birimden azsa yazı küçülmez, kutu bir birim genişler.
                float eksik = gen * simdi / taban - w; if (hedef < simdi && eksik < 1f) { l.style.minWidth = Mathf.Ceil(gen * simdi / taban) + 1; return; }
                // Büyüyüp küçülme döngüsü (2026-12-26, r1185 Malayca Profil: duran sayfa her karede yeniden yerleşiyordu): genişliği yazıya bağlı
                // satırda yazı büyüyünce yeri daralıyor, küçülünce açılıyor. Dört değişimden sonra yalnız küçülür, böylece durur.
                if (Mathf.Abs(hedef - simdi) > .25f && (hedef < simdi || degisim < 4)) { degisim++; l.style.fontSize = hedef; }
            });
        }
        static void SigdirOlc(VisualElement d, Label l, float taban, float minOran)
        {
            // Yatay kayan şeritte çip yazısı kadar geniştir (cip--serbest): kap yazıya göre, küçültme ve "…" yok (2026-12-26, "File ö…").
            if (d.ClassListContains("cip--serbest")) return;
            float w = d.contentRect.width; if (float.IsNaN(w) || w <= 1 || taban <= 0) return;
            var ik = d.Q<Image>(null, "ikon");
            float ikPay = 0;
            if (ik != null && ik.parent != null && ik.resolvedStyle.display != DisplayStyle.None && ik.parent.resolvedStyle.flexDirection == FlexDirection.Row) { ikPay = ik.resolvedStyle.width + ik.resolvedStyle.marginLeft + ik.resolvedStyle.marginRight; w -= ikPay; }
            float simdi = l.resolvedStyle.fontSize; if (float.IsNaN(simdi) || simdi <= 0) return;
            var olc = l.MeasureTextSize(l.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined);
            float gen = olc.x * taban / simdi; if (float.IsNaN(gen) || gen <= 0) return;
            // 2026-11-14 (yasin: tasarım dili, r170 İngilizce maç kartı "Medi…"): dört eşit zorluk çipinde seçili çipin ✓'i yazının
            // yerini yiyordu; en küçük boyutta da sığmayan seçili yazı kesiliyordu. Sığmıyorsa ✓ gizlenir, seçili durum turuncu çerçeve,
            // dolgu ve kalın yazıyla okunur (docs/arayuz_tasarim_dili.md §3: "✓ ya da çerçeve"; ekran okuyucuda "seçili" kalır).
            float enAz = Mathf.Min(taban, Mathf.Max(YAZI_MIN, Mathf.Round(taban * minOran)));
            if (ikPay > 0 && ik.ClassListContains("cip-tik") && gen * enAz / taban > w - 2) { ik.style.display = DisplayStyle.None; w += ikPay; }
            float hedef = Mathf.Clamp(Mathf.Floor(taban * Mathf.Min(1, (w - 2) / gen) * 2) / 2, Mathf.Min(taban, Mathf.Max(YAZI_MIN, Mathf.Round(taban * minOran))), taban);   // 2026-10-27: küçülme de 11'in altına inmez
            // Grup ölçüsü (2026-11-14 inceleme, fikir 02:05 #1; r168 İngilizce "Tournament" öbür üç saha adından küçüktü): satır
            // "sigdir-grup" ise her çip kendi hedefini etikete yazar, satırdaki ana yazılar hedeflerin en küçüğünü alır. Eşit
            // seçenek eşit görünür. Her çipin kendi hedefi taban boyuttan hesaplandığı için en küçük sabit kalır, döngü kurmaz.
            // Yarım puntoluk ileri geri (2026-12-27, r1285 Tayca Dolap ve ayakkabı: duran sayfa her karede yeniden yerleşiyordu): BoyDegis kuralı burada da.
            bool grup = d.parent != null && d.parent.ClassListContains("sigdir-grup") && l.ClassListContains("dugme-yazi");
            if (!grup && !BoyDegis(hedef, simdi)) hedef = simdi;
            if (grup)
            {
                if (l.userData is float && hedef > (float)l.userData && hedef <= (float)l.userData + .75f) hedef = (float)l.userData;
                l.userData = hedef; float enK = hedef;
                foreach (var kd in d.parent.Children()) { var kl = kd.Q<Label>(null, "dugme-yazi"); if (kl != null && kl.userData is float) enK = Mathf.Min(enK, (float)kl.userData); }
                foreach (var kd in d.parent.Children()) { var kl = kd.Q<Label>(null, "dugme-yazi"); if (kl != null && kl != l && kl.userData is float && Mathf.Abs(kl.resolvedStyle.fontSize - enK) > .25f) kl.style.fontSize = enK; }
                hedef = enK;
            }
            if (Mathf.Abs(hedef - simdi) > .25f) l.style.fontSize = hedef;
            // 2026-11-08 (yasin: "alanlarından butonlarda taşan"): en küçük boyutta da sığmayan yazı çipin dışına taşıyordu (r142 sap
            // çipleri "Kontrol +3 · drive −3" 103 > 77 pt). Alt yazı iki satıra sarılır; ana yazı kesilmez, "…" ile biter (tam metin
            // erişilebilirlik etiketinde). Ölçü tek satır genişliği olduğundan sonuç sarmadan bağımsız, döngü kurmaz.
            bool sigmaz = gen * hedef / taban > w - 2, alt = l.ClassListContains("dugme-alt");
            if (alt) { l.style.whiteSpace = sigmaz ? WhiteSpace.Normal : WhiteSpace.NoWrap; l.style.flexShrink = sigmaz ? 1f : 0f; l.style.maxWidth = sigmaz ? new StyleLength(w) : new StyleLength(StyleKeyword.None); }
            else { l.style.flexShrink = sigmaz ? 1f : 0f; l.style.overflow = sigmaz ? Overflow.Hidden : Overflow.Visible; l.style.textOverflow = sigmaz ? TextOverflow.Ellipsis : TextOverflow.Clip; }
        }
        Image Ikon(Texture2D t, float pt, Color c)
        {
            var i = new Image { image = t, scaleMode = ScaleMode.ScaleToFit, tintColor = c }; i.AddToClassList("ikon");
            float s = Mathf.Round(pt * Mathf.Min(K, 1.6f)); i.style.width = s; i.style.height = s; i.pickingMode = PickingMode.Ignore; return i;
        }
        // Durum işareti + yazı (2026-11-20 inceleme, fikir 17:06 #2): metindeki ✓/✗ öneki yazının TAMAMINI .sembol ile tema yazı
        // tipine düşürüyordu (yan yana iki aile, rakam genişliği farklı, kalın sınıf etkisiz). İşaret dokudan ikon, yazı Nunito'da
        // kalır (iOS Label: ikon + metin). Anlam yalnız renkte değil: tik/çarpı biçimi + yazı. Erişim etiketi çağıranda.
        VisualElement IkonYazi(bool tik, string t, float px, string cls, Color c)
        {
            var s = new VisualElement(); s.AddToClassList("ikon-yazi"); s.pickingMode = PickingMode.Ignore;
            var i = Ikon(tik ? Ikonlar.Tik : Ikonlar.Carpi, px, c); i.style.marginRight = 4; i.style.flexShrink = 0f; s.Add(i);
            var l = Yazi(t, px, cls); l.style.whiteSpace = WhiteSpace.Normal; l.style.flexShrink = 1f; s.Add(l);
            return s;
        }
        VisualElement Kart(string cls = null) { var k = new VisualElement(); k.AddToClassList("kart"); if (cls != null) k.AddToClassList(cls); return k; }
        // Yatay sıra; varsayılan sınıf "secim" (çip sırası: büyük yazıda alt alta dizilir), başka sıralar kendi sınıfını verir.
        VisualElement Satir(string cls = "secim") { var s = new VisualElement(); s.AddToClassList("satir"); if (cls != null) s.AddToClassList(cls); return s; }
        Label Grup(string t) { var l = Yazi(t, 13, "grup"); Erisim.Etiket(l, t, "baslik"); return l; }
        // Başlık + sağda sayaç (2026-11-21 inceleme, fikir 17:06 #5/#6): Kupa rafı kalıbı; Profil'de aynı tür bilgi tek biçimde.
        VisualElement GrupSatir(string t, VisualElement sag) { var r = Satir("arali"); r.AddToClassList("grup-satir"); r.Add(Grup(t)); r.Add(sag); return r; }
        VisualElement Bosluk(float pt) { var b = new VisualElement(); b.style.height = pt; b.pickingMode = PickingMode.Ignore; return b; }
        // İlerleme çubuğu (XP, basamak): yüzde 0..1.
        VisualElement Cubuk(float oran, Color c, float h = 8)
        {
            var z = new VisualElement(); z.AddToClassList("cubuk"); z.style.height = h; z.pickingMode = PickingMode.Ignore;
            var d = new VisualElement(); d.AddToClassList("cubuk-dolu"); d.style.width = Length.Percent(Mathf.Clamp01(oran) * 100); d.style.backgroundColor = c; z.Add(d);
            return z;
        }
        // 2026-11-30 (yasin, 1.0 öncesi: "sayfaların akıcı scrolları düzelmeli"): parmak kalktıktan sonraki eylemsiz kayma ve kenar
        // esnemesi ScrollView'un içindeki zamanlayıcıyla 16 ms'de bir adım atıyordu (Unity 6000.0 varsayılanı). Menü kaydırırken
        // 120 Hz'de (Kalite) kare 8,3 ms: içerik bir karede kayıp bir karede duruyor, ara ara üç kare bekliyordu; gözle titreme.
        // 1 ms = her karede bir adım (adım zaten geçen süreyle hesaplanır, hız kare hızından bağımsız kalır). Ayar ilk dokunuşta,
        // ScrollView'un kendi PointerDown'undan önce (kök TrickleDown) yazılır: setter zamanlayıcıyı hemen başlatıyor ve ilk
        // çalışmada sınırlar henüz sıfırsa geri yaylanma kaydırma yerini (KaydirmaGeri, OrtayaKaydir) 0'a atardı; ScrollView'un
        // PointerDown'u sınırları kurup bu zamanlayıcıyı duraklatır, bırakışta devam ettirir. Fare olayında ScrollView duraklatmaz,
        // o yüzden yalnız dokunuşta. Her ata ScrollView'a (sayfa gövdesi + içteki yatay şerit) bir kez, değer zaten 1 ise yazılmaz.
        static void AkiciAtalet(VisualElement t)
        {
            for (var p = t; p != null; p = p.hierarchy.parent) { var sv = p as ScrollView; if (sv != null && sv.elasticAnimationIntervalMs != 1) sv.elasticAnimationIntervalMs = 1; }
        }
        // 2026-11-30 akşam (yasin build 225'i denedi: "slide edip bıraktığımda ... pürüzsüz akmıyor"): bırakış hızı Unity'nin kendi
        // hesabıyla tutarsızdı. ScrollView (6000.0 ApplyTouchScrolling) hızı olay başına kaymayı sabit 1/240 sn'ye bölüp her olayda
        // %4 ağırlıkla ortalıyor; iPhone dokunuşu kare başına bir olay verdiği için (120/60 Hz) uzun sürüklemede içerik bırakınca
        // parmağın 2-4 katı hıza sıçrıyor, kısa fiskede yarı hızda kalıyor; parmak durup kalkınca da hız sönmüyor, sayfa yine fırlıyor.
        // Bırakış anında hız parmağın son 0,1 sn'lik gerçek yolundan (zaman damgalı) hesaplanıp ScrollView'a yazılır; yavaşlama
        // (0,135/sn = iOS "normal") ve sınır davranışı Unity'de kalır. Alan özel (m_Velocity): yansıma, link.xml'de korunur; alan
        // bulunamazsa (Unity sürümü değişti) Unity'nin kendi hızı kalır. Kök TrickleDown, ScrollView'un bırakış işleyicisinden önce.
        const int FISKE_N = 16; static readonly float[] fiskeT = new float[FISKE_N]; static readonly Vector2[] fiskeP = new Vector2[FISKE_N];
        static int fiskeYaz, fiskeSay, fiskePid = -1;
        static readonly System.Reflection.FieldInfo svHiz = typeof(ScrollView).GetField("m_Velocity", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        static void FiskeBasla(int pid, Vector2 p) { fiskePid = pid; fiskeSay = 0; FiskeEkle(pid, p); }
        static void FiskeEkle(int pid, Vector2 p)
        {
            if (pid != fiskePid) return;
            fiskeYaz = (fiskeYaz + 1) % FISKE_N; fiskeT[fiskeYaz] = Time.unscaledTime; fiskeP[fiskeYaz] = p; if (fiskeSay < FISKE_N) fiskeSay++;
        }
        static void FiskeBirak(int pid, VisualElement hedef)
        {
            if (pid != fiskePid || fiskeSay == 0 || svHiz == null) { fiskePid = -1; return; }
            fiskePid = -1;
            ScrollView sv = null; for (var p = hedef; p != null && sv == null; p = p.hierarchy.parent) sv = p as ScrollView;
            // Yalnız gerçekten sürüklenen ScrollView (içerik kabı işaretçiyi yakalamış): düğmeye dokunuşta hız yazılsaydı bir sonraki
            // dokunuş "kaymayı durdur" sayılıp yutulurdu.
            if (sv == null || sv.scrollDecelerationRate <= 0 || hedef != sv.contentContainer || !sv.contentContainer.HasPointerCapture(pid)) return;
            float simdi = Time.unscaledTime, tSon = fiskeT[fiskeYaz]; Vector2 pSon = fiskeP[fiskeYaz];
            Vector2 v = Vector2.zero;
            if (simdi - tSon <= .06f)   // parmak son 60 ms içinde kıpırdadı; daha uzun durduysa bırakış hızı 0 (iOS gibi)
            {
                int eski = fiskeYaz;
                for (int k = 1; k < fiskeSay; k++) { int i = (fiskeYaz - k + FISKE_N) % FISKE_N; if (tSon - fiskeT[i] > .1f) break; eski = i; }
                float dt = tSon - fiskeT[eski];
                if (dt < .015f) return;   // tek karelik dokunuş: ölçülecek yol yok, Unity'nin değeri kalır
                v = (pSon - fiskeP[eski]) / dt;
            }
            v = -v; if (sv.mode == ScrollViewMode.Vertical) v.x = 0; else if (sv.mode == ScrollViewMode.Horizontal) v.y = 0;
            v = Vector2.ClampMagnitude(v, 8000f);
            svHiz.SetValue(sv, v);
        }
        // Dikey kaydırmalı gövde; içerik en az görünür alan kadar uzun (alttaki "boşluk" esnesin, birincil düğme başparmak
        // bölgesine insin).
        // Kaydırma kabının çizim konumu ekran pikseline: görüş penceresine kesir kadar kayma (Kaydirma içindeki not).
        public static bool PikselPayiAcik = true;   // ekran turu önce/sonra karşılaştırması için kapatılabilir
        static void PikselPayi(ScrollView sv)
        {
            var pn = sv.panel; float pw = pn != null ? pn.visualTree.layout.width : 0, pp = pw > 1 ? Screen.width / pw : 0;   // panel noktası başına ekran pikseli (Duyarli ile aynı)
            if (pp <= 0 || !PikselPayiAcik) { if (!PikselPayiAcik && sv.contentViewport.style.translate.keyword != StyleKeyword.Null) sv.contentViewport.style.translate = StyleKeyword.Null; return; } var kc = sv.contentContainer; float y = kc.transform.position.y, x = kc.transform.position.x; if (float.IsNaN(y)) return;
            float py = Mathf.Round(y * pp) / pp - y, px = Mathf.Round(x * pp) / pp - x;
            var t = sv.contentViewport.style.translate.value; if (Mathf.Abs(t.x.value - px) < .001f && Mathf.Abs(t.y.value - py) < .001f) return;
            sv.contentViewport.style.translate = new Translate(px, py, 0);
        }
        ScrollView Kaydirma(VisualElement ebeveyn, bool tamBoy = false, bool solma = true)
        {
            var sv = new ScrollView(ScrollViewMode.Vertical); sv.AddToClassList("kaydir"); sv.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            sv.verticalScrollerVisibility = ScrollerVisibility.Hidden; sv.touchScrollBehavior = ScrollView.TouchScrollBehavior.Elastic;
            // 2026-11-29 (yasin: "sayfalarda kaydırırken kasıyor gibi, her sayfa akıcı olmalı her telefonda"): kaydırma içerik kabının
            // konumunu değiştirir; ipucu yokken UI Toolkit her karede kabın altındaki bütün öğelerin (uzun sayfada binlerce yazı
            // dörtgeni) köşelerini CPU'da yeniden dönüştürüp GPU'ya yüklüyordu. GroupTransform kabı tek dönüşümle kaydırır, köşeler
            // yerinde kalır. Yalnız dikey sayfa gövdesine: içteki yatay şeritler (Dolap) kendi kabını küçük maliyetle taşır.
            sv.contentContainer.usageHints = UsageHints.GroupTransform;
            // İnceleme 2026-11-20 22:10 (fikir 22:06 #6, HIG "kaydırma göstergesini koru"): Unity'nin masaüstü çubuğu gizli, yerine
            // hiçbir şey yoktu; uzun sayfada (Seviye yolu, Kariyer, Ayarlar, büyük yazı) nerede olduğun görünmüyordu. iOS kalıbı: ince
            // kapsül yalnız kaydırırken belirir, durunca 0,6 sn sonra solar. Yalnız değer değişince yazılır; boy değişmedikçe yerleşim
            // yazılmaz (translate + opacity), ayırma yok. Hareketi azaltta solma geçişi yok (USS .az-hareket).
            var gos = new VisualElement(); gos.AddToClassList("kaydir-gosterge"); gos.pickingMode = PickingMode.Ignore; sv.hierarchy.Add(gos);
            float gosBoy = -1; bool gosAcik = false; IVisualElementScheduledItem gosSol = null;
            sv.verticalScroller.valueChanged += v =>
            {
                // 2026-12-22 (yasin: "titreme var yazılarda"; ölçüm r564/r583). Sayfa dururken yazılar oynamıyor (0 pt). Kaydırırken UI Toolkit
                // içerik kabını tam NOKTAYA yuvarlıyor, ekran pikseline değil; panel ölçeği tam sayı değil (375 noktalık tasarım, iPhone 16 Pro'da
                // 1206/375 = 3,22 piksel/nokta). Her kaydırma adımı yazıyı pikselin başka bir kesrine düşürüyor, harf kenarları kare kare farklı
                // örnekleniyor: titreme. Kaydırmanın kendisine (değer, hız, eylemsiz yavaşlama) dokunulmaz; yalnız görüş penceresi, kabın çizildiği
                // yeri en yakın ekran pikseline getirecek kadar (1 noktadan az) kaydırılır. Kap yerleştikten sonra okunur (kendi olayı önce kayıtlı).
                PikselPayi(sv);
                Kalite.Hareket();   // parmak kalktıktan sonra süren eylemsiz kayma da yüksek hızda (Kalite)
                float vh = sv.contentViewport.layout.height, ch = sv.contentContainer.layout.height, ust = sv.verticalScroller.highValue;
                if (float.IsNaN(vh) || float.IsNaN(ch) || ch <= vh + 1 || ust <= 0) return;
                float boy = Mathf.Round(Mathf.Max(24, vh * vh / ch));
                if (boy != gosBoy) { gosBoy = boy; gos.style.height = boy; }
                gos.style.translate = new Translate(0, (vh - boy) * Mathf.Clamp01(v / ust), 0);
                if (!gosAcik) { gosAcik = true; gos.style.opacity = 1; }
                if (gosSol == null) gosSol = gos.schedule.Execute(() => { gosAcik = false; gos.style.opacity = 0; }).StartingIn(600); else gosSol.ExecuteLater(600);   // her kaydırma solmayı 0,6 sn öteler
            };
            if (tamBoy) sv.contentViewport.RegisterCallback<GeometryChangedEvent>(e => { float h = sv.contentViewport.layout.height; if (!float.IsNaN(h)) sv.contentContainer.style.minHeight = h; });
            if (solma) AltSolma(sv);
            ebeveyn.Add(sv); return sv;
        }
        // 2026-12-23 (yasin IMG_1972, iPhone 16 Pro: "Hızlı maç / Çevrimiçi" kartları sekme çubuğunun üstünde yazının ortasından
        // kesiliyordu; asıl çözüm çubuğun alçalması): kaydırırken altta içerik kaldıkça sayfanın dibinde 28 nokta yumuşak solma; en
        // üstte ve sonda yok, son satır tam görünür. Renk sayfanın kendi zemininden (ilk dolu arka plan rengi); zemini doku olan sayfada (Oyna gradyanı) K3 sayfa zemini.
        // Yalnız görünürlük değişince yazılır (ayırma yok); renk bir kez, ilk yerleşimde okunur.
        static readonly Color SOLMA_VARSAYILAN = new Color(0x12 / 255f, 0x35 / 255f, 0x76 / 255f);
        void AltSolma(ScrollView sv)
        {
            var sol = new Image { image = Ikonlar.SolmaAk, scaleMode = ScaleMode.StretchToFill }; sol.AddToClassList("kaydir-solma"); sol.AddToClassList("sayfa-solma"); sol.pickingMode = PickingMode.Ignore; sv.hierarchy.Add(sol);
            bool renkVar = false;
            System.Action guncelle = () =>
            {
                if (!renkVar && sv.panel != null)
                {
                    var c = SOLMA_VARSAYILAN;
                    for (var e = sv.hierarchy.parent; e != null; e = e.hierarchy.parent)
                    {
                        var rs = e.resolvedStyle; if (rs.backgroundImage.texture != null || rs.backgroundImage.sprite != null) break;
                        if (rs.backgroundColor.a > .95f) { c = rs.backgroundColor; break; }
                    }
                    sol.tintColor = c; renkVar = true;
                }
                // r905 (koordinatör): sayfa en üstteyken solma kartların alt kenarını ve köşelerini örtüyordu. Sayfa açıldığında içerik
                // olduğu gibi, çerçeveler tam görünür; solma yalnız kaydırmaya başlanınca ve altta içerik kaldıkça.
                var vs = sv.verticalScroller; bool kalan = vs.highValue > 2 && vs.value > 2 && vs.value < vs.highValue - 2; var ds = kalan ? DisplayStyle.Flex : DisplayStyle.None;
                if (sol.resolvedStyle.display != ds) sol.style.display = ds;
            };
            sv.verticalScroller.valueChanged += v => guncelle(); sv.RegisterCallback<GeometryChangedEvent>(e => guncelle()); sv.contentContainer.RegisterCallback<GeometryChangedEvent>(e => guncelle());
        }
    }

    // Koddan çizilen simgeler (beyaz + alfa; boya Image.tintColor). 96 px, 2×2 örnekleme ile kenar yumuşatma.
    public static class Ikonlar
    {
        public static Texture2D Tik, Geri, Ileri, Halka, Disli, Kilit, Oyna, Kupa, Raket, Kisi, Tisort, Gradyan, YildizDolu, YildizBos, Yukari, Asagi, Yuz, Ayak, Tutus, Solma, SolmaAk, ZeminSon, Buyut, Arkadas, Arti;
        // 2026-11-23 alt bant (yasin: "ikonlar daha minimalist olabilir"): sekme simgeleri tek kalınlıkta çizgi (iOS SF Symbols
        // kalıbı); dolu simgeler menünün içinde (Oyna düğmesi, karolar) kalır. Önizleme menu-ux-ui-2026-11-23/sekme_ikon.png.
        public static Texture2D SekmeOyna, SekmeKupa, SekmeTisort, SekmeKisi, SekmeRaket, Kalem;
        public static Texture2D JoleSariBuyuk, JoleSari, JoleCam, JoleAcik, JoleSariDuz, JoleAcikDuz, JoleKoyu;
        // 2026-12-22 Konsept 03 (yasin: "bu görsellere benzer bir atmosfer yaratacak şekilde menüleri revize et"): birincil düğmenin
        // sağındaki iki çapraz çizgi ve ok (Dugme), sekme çubuğu yerine tam genişlik koyu lacivert (USS).
        public static Texture2D CtaCizgi, Ok, BantGolge, SariDudak, JolePasif;
        public static Texture2D TusMavi, TusSari;   // 2026-12-23 Arcade tuşları (yasin seçimi "4"): alt çubuk tuşları ve zemin dokusu (UiOge Tus)   // 2026-11-29 konsept birebir düğme yüzeyleri (Jole, aşağıda)
        // 2026-10-26 Yayın Gecesi: simgeler (tüy, şimşek, hedef, güneş, çarpı, açık kilit) ve şekil dokuları (eğik düğme,
        // yayın plakası, etiket şeridi, basamak çizgisi, altın kutucuk, ışık süpürmesi, ışın). Hepsi 2× çözünürlükte (1 pt =
        // 2 doku pikseli; USS'te -unity-slice-scale: 0.5), açılışta bir kez; her biri birkaç KB.
        public static Texture2D Tuy, Simsek, Hedef, Gunes, Carpi, AcikKilit, EgikLimonKucuk, Plaka, Serit, Parilti, Isinlar, Isik, GunesDisk;
        static bool hazir;
        // 2026-12-02 inceleme (fikir 07:06 #5, TAKILMA YOK): ~31 simge ve düğme dokusu açılış karesinde CPU'da çiziliyor; süre
        // bilinmiyordu. Önce ölçülür (Ayarlar > Tanı, FPS katmanı açıkken "Simgeler: N ms"); 20 ms'yi aşarsa Editor'de PNG'ye fırınlanır.
        public static float HazirlaMs = -1f;
        public static void Hazirla()
        {
            if (hazir) return; hazir = true;
            var sw = System.Diagnostics.Stopwatch.StartNew(); HazirlaIc(); HazirlaMs = (float)sw.Elapsed.TotalMilliseconds;
        }
        static void HazirlaIc()
        {
            Tik = Ciz((x, y) => Cizgi(x, y, -.62f, .02f, -.15f, -.45f, .15f) || Cizgi(x, y, -.15f, -.45f, .66f, .52f, .15f));
            Geri = Ciz((x, y) => Cizgi(x, y, .28f, .62f, -.26f, 0, .13f) || Cizgi(x, y, -.26f, 0, .28f, -.62f, .13f));
            Ileri = Ciz((x, y) => Cizgi(x, y, -.28f, .62f, .26f, 0, .13f) || Cizgi(x, y, .26f, 0, -.28f, -.62f, .13f));
            Halka = Ciz((x, y) => { float r = Mathf.Sqrt(x * x + y * y); return Mathf.Abs(r - .68f) < .14f; });
            Disli = Ciz((x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x); float dis = .7f + .22f * Mathf.Clamp01((Mathf.Cos(8 * a) - .05f) * 3);
                return r < dis && r > .3f;
            });
            Kilit = Ciz((x, y) =>
            {
                bool govde = Mathf.Abs(x) < .58f && y > -.82f && y < .08f && !((x * x + (y + .34f) * (y + .34f)) < .02f);
                float r = Mathf.Sqrt(x * x + (y - .1f) * (y - .1f)); bool kulp = y > .05f && Mathf.Abs(r - .36f) < .11f;
                return govde || kulp;
            }, 0, .12f);
            Oyna = Ciz((x, y) => { float x0 = -.42f, x1 = .66f; if (x < x0 || x > x1) return false; float h = .62f * (x1 - x) / (x1 - x0); return Mathf.Abs(y) < h; });
            Kupa = Ciz((x, y) =>
            {
                bool kase = (y > .3f && y < .78f && Mathf.Abs(x) < .52f) || (y <= .3f && (x * x + (y - .3f) * (y - .3f)) < .52f * .52f && y > -.2f);
                bool sap = Mathf.Abs(x) < .09f && y <= -.1f && y > -.55f; bool taban = Mathf.Abs(x) < .4f && y <= -.55f && y > -.78f;
                bool kulak = Mathf.Abs(Mathf.Sqrt((Mathf.Abs(x) - .55f) * (Mathf.Abs(x) - .55f) + (y - .42f) * (y - .42f)) - .2f) < .07f && Mathf.Abs(x) > .52f;
                return kase || sap || taban || kulak;
            });
            Raket = Ciz((x, y) =>
            {
                float ex = x / .42f, ey = (y - .28f) / .56f, e = Mathf.Sqrt(ex * ex + ey * ey);
                bool cerceve = Mathf.Abs(e - 1) * .45f < .07f; bool sap = Cizgi(x, y, 0, -.3f, 0, -.92f, .09f);
                bool tel = e < 1 && (Mathf.Repeat(x + 1, .21f) < .035f || Mathf.Repeat(y + 1, .21f) < .035f);
                return cerceve || sap || tel;
            });
            // Dolap sekmesi (2026-10-30): tişört; omuzlar ve kollar yatay, yaka oyuğu. Atölye sekmesi raket simgesini alır.
            Tisort = Ciz((x, y) =>
            {
                bool govde = Mathf.Abs(x) < .42f && y > -.78f && y < .55f; bool kol = y < .55f && y > .1f && Mathf.Abs(x) < .82f && (y - .1f) > (Mathf.Abs(x) - .42f) * -.2f && Mathf.Abs(x) - .42f < (y - .05f) * .9f;
                bool yaka = x * x + (y - .62f) * (y - .62f) < .2f * .2f; return (govde || kol) && !yaka;
            }, 0, .11f);
            Kisi = Ciz((x, y) =>
            {
                bool bas = (x * x + (y - .42f) * (y - .42f)) < .29f * .29f; float sx = x / .72f, sy = (y + .82f) / .72f;
                bool omuz = sx * sx + sy * sy < 1 && y > -.86f && y < .02f; return bas || omuz;
            }, 0, .08f);
            const float W = .075f;
            System.Func<float, float, float, float, float, bool> Hal = (x, y, cx, cy, r) => Mathf.Abs(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r) < W;
            // 2026-11-30 (yasin, yakın çekim: "tam merkezde olmalı ikonlar"): üçgen .11 birim (28 pt simgede 1,5 pt) sağdaydı; kutusu
            // artık ortada, ağırlık merkezi için yalnız .04 sağ pay.
            SekmeOyna = Ciz((x, y) => Hat(x, y, W, true, -.45f, .58f, .53f, 0, -.45f, -.58f));
            SekmeKupa = Ciz((x, y) => (Mathf.Abs(x) > .46f && Hal(Mathf.Abs(x), y, .6f, .5f, .16f)) || (y < .28f && Hal(x, y, 0, .28f, .46f))
                || Hat(x, y, W, false, -.46f, .28f, -.46f, .72f, .46f, .72f, .46f, .28f) || Cizgi(x, y, 0, -.18f, 0, -.56f, W) || Cizgi(x, y, -.3f, -.62f, .3f, -.62f, W));
            SekmeTisort = Ciz((x, y) => Hat(x, y, W, false, -.2f, .64f, -.44f, .64f, -.8f, .3f, -.6f, .08f, -.42f, .2f, -.42f, -.7f, .42f, -.7f, .42f, .2f, .6f, .08f, .8f, .3f, .44f, .64f, .2f, .64f)
                || (y < .64f && Hal(x, y, 0, .64f, .2f)));
            SekmeKisi = Ciz((x, y) => Hal(x, y, 0, .36f, .25f) || (y > -.74f && Hal(x, y, 0, -.74f, .6f)));
            // 2026-12-05 Profil kartında ad düzenleme: çizgi kalem (sekme simgeleriyle aynı kalınlık), 45° eğik gövde + uç + yüksük çizgisi.
            Kalem = Ciz((x, y) => Hat(x, y, W, true, -.66f, -.66f, -.54f, -.26f, .4f, .68f, .68f, .4f, -.26f, -.54f) || Cizgi(x, y, .2f, .48f, .48f, .2f, W));
            // 2026-11-26 (yasin: raket görseli daha gerçekçi): gerçek oranlı raket, çizim ve gerekçe RaketCizim.SekmeIc'te. Önceki 34° eğik
            // oval kafa raket boyunun yarısıydı, büyüteç/tenis raketi gibi okunuyordu.
            SekmeRaket = Ciz((x, y) => RaketCizim.SekmeIc(x, y, W));
            // Arkadaş maçı (2026-11-21): iki kişi, arkadaki biraz küçük ve sağda (Kisi'nin biçimi; arada boşluk ki iki figür okunur).
            Arkadas = Ciz((x, y) =>
            {
                System.Func<float, float, float, bool> kisi = (cx, cy, k) =>
                {
                    float px = (x - cx) / k, py = (y - cy) / k; bool bas = (px * px + (py - .42f) * (py - .42f)) < .29f * .29f;
                    float sx = px / .72f, sy = (py + .82f) / .72f; return bas || (sx * sx + sy * sy < 1 && py > -.86f && py < .02f);
                };
                bool on = kisi(-.26f, -.06f, .78f), arka = kisi(.36f, .08f, .66f);
                bool kenar = kisi(-.26f, -.06f, .9f) && !on;   // öndekinin çevresinde ince boşluk: arkadaki onun arkasında kalır
                return on || (arka && !kenar && !on);
            });
            Arti = Ciz((x, y) => (Mathf.Abs(x) < .12f && Mathf.Abs(y) < .66f) || (Mathf.Abs(y) < .12f && Mathf.Abs(x) < .66f));
            // Kariyer yıldızları (2026-10-26): alınan dolu, alınmayan yalnız çerçeve (renk körlüğü: biçim farkı, renk değil).
            YildizDolu = Ciz((x, y) => Yildiz(x, y, .92f)); YildizBos = Ciz((x, y) => Yildiz(x, y, .92f) && !Yildiz(x, y, .58f));
            // Stat çubuğunun artı/eksi işareti (2026-10-26, ekipman v2 ▲ ▼): glif değil çizim (yazı tipinde olmayabilir); yönü
            // biçimle verir, rengi ek bilgidir (renk körlüğü).
            Yukari = Ciz((x, y) => y > -.55f && y < .6f && Mathf.Abs(x) < (.6f - y) * .62f); Asagi = Ciz((x, y) => y < .55f && y > -.6f && Mathf.Abs(x) < (y + .6f) * .62f);
            // Vitrin odak düğmeleri (2026-11-07 stüdyo incelemesi AD2): yazı yerine simge; "Face" kategori satırında da yazıyordu.
            // Yüz = halka baş + iki göz + gülüş; Ayak = ayakkabı silueti (taban + burun); Tutuş = sargılı raket sapı (eğik boşluklar).
            // 2026-11-19 Dolap "İncele" (büyüt): dört köşe ayracı, sistemin tam ekran simgesi kalıbı.
            Buyut = Ciz((x, y) => { float ax = Mathf.Abs(x), ay = Mathf.Abs(y); return ax > .25f && ay > .25f && ax < .75f && ay < .75f && (ax > .6f || ay > .6f); });
            Yuz = Ciz((x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y); bool halka = Mathf.Abs(r - .74f) < .12f;
                bool goz = ((x - .27f) * (x - .27f) + (y - .2f) * (y - .2f)) < .012f || ((x + .27f) * (x + .27f) + (y - .2f) * (y - .2f)) < .012f;
                float g = Mathf.Sqrt(x * x + (y + .02f) * (y + .02f)); bool gulus = y < -.12f && Mathf.Abs(g - .4f) < .07f && Mathf.Abs(x) < .32f;
                return halka || goz || gulus;
            });
            Ayak = Ciz((x, y) =>
            {
                bool taban = y > -.62f && y < -.42f && x > -.8f && x < .82f; bool topuk = x > -.8f && x < -.18f && y >= -.42f && y < .4f;
                float ex = (x - .12f) / .7f, ey = (y + .42f) / .42f; bool burun = y >= -.42f && ex * ex + ey * ey < 1;
                bool bag = Cizgi(x, y, -.1f, .08f, .18f, -.06f, .05f);
                return (taban || topuk || burun) && !bag;
            }, .06f, .14f);
            Tutus = Ciz((x, y) =>
            {
                bool sap = Mathf.Abs(x) < .24f && y > -.86f && y < .5f && Mathf.Repeat(y - x * .9f + 2, .3f) > .07f;
                bool govde = Mathf.Abs(x) < .08f && y >= .5f && y < .92f; bool bilezik = Mathf.Abs(x) < .3f && y > .44f && y < .56f;
                return sap || govde || bilezik;
            });
            // Alt sayfa kaydırma solması (2026-11-07 UX2): kart renginde (#261A30) aşağı doğru opaklaşan 1×32 şerit; içerik
            // sürüyorsa listenin altında durur ("Hard" yarım kesik görünüp hata sanılıyordu, Saha bölümü fark edilmiyordu).
            Solma = new Texture2D(1, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int i = 0; i < 32; i++) Solma.SetPixel(0, i, new Color(0x1A / 255f, 0x3F / 255f, 0x95 / 255f,   /* 2026-11-22 Stadyum Pop: alt sayfa #1A3F95 */ Mathf.SmoothStep(1, 0, i / 31f)));
            Solma.Apply(false, true);
            // 2026-12-23 sayfa solması: beyaz, aşağı doğru opaklaşan şerit; rengi her sayfada kendi zemininden (Image.tintColor, AltSolma).
            SolmaAk = new Texture2D(1, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int i = 0; i < 32; i++) SolmaAk.SetPixel(0, i, new Color(1, 1, 1, Mathf.SmoothStep(1, 0, i / 31f)));
            SolmaAk.Apply(false, true);
            // Oyna sekmesinin zemini: USS'te gradyan yok. 2026-10-26: renk ve duraklar yön A'ya göre YayinDokulari'nda.
            Gradyan = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            YayinDokulari();
        }

        // ---- Yayın Gecesi dokuları ----
        // Cam plaka (2026-11-14 gece, docs/arayuz_tasarim_dili.md §6): menu_stil.uss --cam2 / --cam ile aynı iki değer; doku
        // dikey degrade (üst açık, alt koyu) ve yarı saydam, salonun ışığı arkadan sezilir. Opaklık .84/.80: yazı okunur kalır.
        static readonly Color CAM_UST = new Color(34 / 255f, 84 / 255f, 190 / 255f, .90f), CAM_ALT = new Color(18 / 255f, 46 / 255f, 126 / 255f, .86f);   // 2026-11-22 Stadyum Pop: lacivert-mavi panel
        static readonly Color NAVY = Kit.Hex("#1B4197"), NAVY2 = Kit.Hex("#1E4DB3"), INK = Kit.Hex("#123576");   // 2026-12-22 Konsept 03: zemin #123576 (alt uç zeminle dikişsiz birleşsin)   // 2026-11-22 Stadyum Pop: INK = Oyna zemininin alt koyu mavisi   // 2026-10-27 yön C: kart, düğme, zemin (adlar A'dan)
        static void YayinDokulari()
        {
            // Oyna zemini (yön A a-fade): üstte koyu (durum çubuğu ve üst şerit okunsun), ortada saydama yakın (afiş ve salon),
            // altta tam mürekkep (plaka, düğme ve kutucuklar). Eski yeşil-siyah gradyanın yerine.
            var px = new Color32[64]; float[] dur = { 0, .22f, .48f, .82f, 1 }, al = { .85f, .15f, .2f, 1, 1 };
            for (int i = 0; i < 64; i++)
            {
                float u = 1 - i / 63f, a = al[al.Length - 1];   // u: yukarıdan aşağı
                for (int k = 0; k < dur.Length - 1; k++) if (u >= dur[k] && u <= dur[k + 1]) { a = Mathf.Lerp(al[k], al[k + 1], Mathf.SmoothStep(0, 1, (u - dur[k]) / (dur[k + 1] - dur[k]))); break; }
                px[i] = new Color(INK.r, INK.g, INK.b, a);
            }
            Gradyan.SetPixels32(px); Gradyan.Apply();
            // Salon görselinin alt ucu zemine erir (2026-12-23, r624: yeşil saha "Sıradaki maç" yazısının, iPad'de başlığın ortasından bıçak gibi kesiliyordu).
            ZeminSon = new Texture2D(1, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int i = 0; i < 32; i++) ZeminSon.SetPixel(0, i, new Color(INK.r, INK.g, INK.b, Mathf.SmoothStep(1, 0, i / 31f))); ZeminSon.Apply(false, true);
            // 2026-12-22 Konsept 03 görsel bandı: resmin üst yarısı açık, alta doğru zemin rengine (#123576) koyulaşır; yazı bandın
            // altında okunur (beyaz ~11:1 tam koyu bölgede). 1×64, alfa yukarıdan aşağı 0 → .1 → .96.
            BantGolge = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var bg = new Color32[64];
            for (int i = 0; i < 64; i++) { float u = 1 - i / 63f; float a = u < .3f ? .1f * u / .3f : Mathf.Lerp(.1f, .96f, Mathf.SmoothStep(0, 1, (u - .3f) / .7f)); bg[i] = new Color(INK.r, INK.g, INK.b, a); }
            BantGolge.SetPixels32(bg); BantGolge.Apply(false, true);
            // 2026-12-22 kalite turu (yasin TF 289: "Tüy görselinin de kalitesi çok düşük"): eski tüy 96 px, 2×2 örneklemeli bir elips +
            // sap idi; Tüy dükkânında 96 pt (3× ekranda ~290 px) çizilince kenarı basamaklı ve bulanıktı. Biçim aynı kimlikte (eğik
            // yaprak + sap) ama tüy gibi: kıvrık sap ekseni, uzun ve ucu yuvarlak asimetrik yaprak, kenarda dört yarık, yaprakta incelen sap çizgisi; büyük
            // sürümde uca doğru eğik hafif tel olukları. Çizim 2×2 örnekli (TuyCiz). TuyBuyuk ilk istendiğinde çizilir (masaüstünde ~35 ms; açılışa binmesin, yalnız dükkân ister). İki boy: Tuy 96 px (≤26 pt, sayaç ve satırlar),
            // TuyBuyuk 256 px (dükkân başlığı 96 pt, paket demetleri ~42 pt). Mip yok (arayüz kuralı, DokuAyar): küçük boyda büyük
            // dokunun küçültülmesi pırıl pırıl olurdu, bu yüzden boy başına ayrı doku.
            Tuy = TuyCiz(96, false, 2);
            Simsek = Ciz((x, y) => IcindeMi(x, y, new[] { .18f, .9f, -.5f, -.08f, -.02f, -.08f, -.2f, -.9f, .5f, .1f, .02f, .1f }));
            Hedef = Ciz((x, y) => { float r = Mathf.Sqrt(x * x + y * y); return Mathf.Abs(r - .78f) < .1f || Mathf.Abs(r - .46f) < .1f || r < .18f; });
            Gunes = Ciz((x, y) => { float r = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x); return r < .38f || (r > .52f && r < .9f && Mathf.Abs(Mathf.Repeat(a + Mathf.PI / 8, Mathf.PI / 4) - Mathf.PI / 8) < .13f); });
            Carpi = Ciz((x, y) => Cizgi(x, y, -.55f, -.55f, .55f, .55f, .14f) || Cizgi(x, y, -.55f, .55f, .55f, -.55f, .14f));
            AcikKilit = Ciz((x, y) =>
            {
                bool govde = Mathf.Abs(x) < .58f && y > -.82f && y < .08f && !((x * x + (y + .34f) * (y + .34f)) < .02f);
                float r = Mathf.Sqrt((x - .5f) * (x - .5f) + (y - .25f) * (y - .25f)); bool kulp = y > .2f && Mathf.Abs(r - .3f) < .1f;
                return govde || kulp || (Mathf.Abs(x - .2f) < .1f && y > .05f && y < .25f);
            });
            // OYNA düğmesi (a-cta): eğik kenarlı (sol kenar "/" 14 pt, sağ kenar aynı), dikey gradyan #E6FF73 → #D8FF3A (%55) →
            // #B9E61F, altta 4 pt koyu iç gölge. 9 dilim: yan dilimler 16 pt (32 doku pikseli), yükseklik 80 pt.
            // 2026-10-27 yön C: limon yerine gün batımı degradesi (UiKok.CTA_UST/ORTA/ALT, yukarıda); ad geriye uyum için aynı.
            // 2026-10-29 Tüycükler: Egik artık eğik değil, yuvarlak köşeli jöle düğme (aşağıda); ad ve dilimler geriye uyum için aynı.
            // 2026-11-06 ince kenar (yasin: "profesyonel ve lightweight"): alttaki 5 pt koyu dudak kalktı (golge 0); derinlik degradeden.
            // 2026-11-22 Stadyum Pop: koyu sarı alt dudak geri geldi (boyun %10'u; 3B tıknaz düğme), kontur USS'te mürekkep.
            // 2026-11-29 inceleme (fikir 17:06 #6): Oyna artık JoleSariBuyuk; EgikLimon, AltinKaro ve AltinIz hiçbir yerde kullanılmıyordu
            // ama her açılışta ana iş parçacığında piksel piksel üretiliyordu (~78 bin örnek, ~110 KB). Üretimleri kalktı; Egik, EgikDugme için durur.
            // 2026-11-29 (yasin düğme seçimi 1–4 "B · Konsept birebir", ChatGPT konsepti): parlak yuvarlak yüzey, üst yarıda beyaz
            // parlama, sol üstte yansıma çizgisi, altta koyu taban. Önerim parlaksız C idi (§10.1 jenerik kalıp); seçim onun, burada
            // birebir. Yazı, simge ve durumlar kodda kalır; doku yalnız yüzey. Yarıçap doku pikseli (USS dilim ölçeği 0,5 → 2 piksel/pt).
            JoleSariBuyuk = Jole(64, Kit.Hex("#FFE27D"), Kit.Hex("#FFBE1A"), Kit.Hex("#D9960F"), .5f);   // Oyna (80 pt; kısa ekranda 68)
            JoleSari = Jole(44, Kit.Hex("#FFE27D"), Kit.Hex("#FFBE1A"), Kit.Hex("#D9960F"), .5f);        // birincil 56 pt, dişli, sekme hapı
            JoleCam = Jole(32, new Color(.27f, .50f, .90f, .96f), new Color(.11f, .31f, .72f, .96f), Kit.Hex("#14306F"), .32f);   // ikincil kutucuk
            JoleAcik = Jole(44, Kit.Hex("#F6F8FF"), Kit.Hex("#D8E2FA"), Kit.Hex("#9FB4E6"), .7f);        // Tüy/profil hapı
            JoleKoyu = Jole(44, Kit.Hex("#2E3B6E"), Kit.Hex("#1B2340"), Kit.Hex("#121830"), .16f);   // 2026-12-20 yüzen sekme çubuğu (menü önerisi v3): mürekkep yüzey
            // 2026-12-22 Konsept 03: birincil ve ikincil yüzey düz (parlama, yansıma çizgisi ve beyaz kenar yok); sarı üstten alta
            // #FFD34C → #FFC535 (konsept görsellerinden ölçüldü), ikincil lacivert #2B58AE → #1F4A9C. Yarıçaplar ve 9 dilim aynı.
            JoleSariBuyuk = Duz(64, Kit.Hex("#FFD34C"), Kit.Hex("#FFC535")); JoleSari = Duz(44, Kit.Hex("#FFD34C"), Kit.Hex("#FFC535"));
            JoleCam = Duz(32, Kit.Hex("#2B58AE"), Kit.Hex("#1F4A9C"), new Color(1, 1, 1, .13f), 2);
            // 2026-12-22 kalite turu (yasin TF 289: "butonlarda sorun var"): ikincil düğmenin ince açık kenarı CSS kenarıydı ve kare kutuya
            // çiziliyordu; artık dokuda, köşeyle birlikte yuvarlanır (2 doku pikseli = 1 pt, beyaz %13). Çip de aynı yüzeyi taşır.
            // Birincil ve Oyna: koyu sarı alt dudak CSS alt kenarıydı, yarıçapı doku köşesiyle tutmuyordu (alt köşede lacivert kıymık).
            // Dudak dokuda: 14 pt köşe, 4 pt dudak; 3 doku pikseli/pt (USS dilim ölçeği 1/3), 3× ekranda büyütmesiz keskin kenar.
            JolePasif = Duz(32, Kit.Hex("#1C3F85"), Kit.Hex("#183877"), new Color(1, 1, 1, .06f), 2);   // 2026-12-22: pasif düğme, ikincil ile aynı köşe; soluk
            SariDudak = Dudakli(42, 12, Kit.Hex("#FFD34C"), Kit.Hex("#FFC535"), new Color32(214, 151, 16, 255));
            // 2026-12-23 Arcade tuşları (yasin "4 · Arcade tuşları"; çizim konsept03/sekme_tasarim/4_arcade_tuslari_v2.jpg): tuş tek dokuda,
            // 9 dilim: 2 pt mürekkep kontur, yüzde üstten alta renk geçişi, altında tuşun kendi renginin koyusu kalınlık (mavi 5 pt,
            // basılı sarı 3 pt), yüzün üst köşelerini izleyen ince ışık kenarı (üst dilimin içinde söner, gerilmez). Ek katman ve
            // karede çizim yok: doku açılışta bir kez üretilir, seçim değişince yalnız backgroundImage değişir.
            TusMavi = Tus(42, 15, new Color32(50, 104, 206, 255), new Color32(33, 82, 176, 255), new Color32(14, 46, 112, 255));
            TusSari = Tus(42, 9, new Color32(255, 216, 102, 255), new Color32(255, 201, 60, 255), new Color32(201, 138, 18, 255));
            // Birincil düğmenin sağında iki çapraz çizgi (konsept "//"), beyaz maske; boya Image.tintColor. 48×96 doku, 24×48 pt.
            CtaCizgi = Sekil(48, 96, (x, y, ic) => { float u = x - (y - 48) * .42f; return (u > 4 && u < 12) || (u > 22 && u < 30); }, (x, y) => Color.white, Color.clear, 0);
            // Ok (konsept "→"): gövde + iki kanat, tek kalınlık.
            Ok = Ciz((x, y) => Cizgi(x, y, -.66f, 0, .6f, 0, .12f) || Cizgi(x, y, .62f, 0, .14f, .48f, .12f) || Cizgi(x, y, .62f, 0, .14f, -.48f, .12f));
            JoleSariDuz = JoleSari; JoleAcikDuz = JoleAcik;   // 2026-11-30: bütün yüzeyler tabansız, ayrı doku gerekmez (aşağıda Jole)
            // Etiket şeridi (a-kick "SIRADAKİ MAÇ"): düz limon, küçük eğim (−12°), 22 pt.
            // 2026-10-27 yön C: dolgusuz altın çerçeve + altın yazı (C taslağı .etk span); ekranda tek doygun dolgu OYNA kalsın.
            // 2026-10-29 Tüycükler: eğik şerit yerine hap (yarıçap 20 doku pikseli; USS .serit yan dilimi 22). Dolgusuz altın çerçeve aynı.
            EgikLimonKucuk = Sekil(48, 44, (x, y, ic) => YuvarlakIc(x, y, 48, 44, 20, ic),
                (x, y) => new Color(UiKok.ALTIN.r, UiKok.ALTIN.g, UiKok.ALTIN.b, .10f), new Color(UiKok.ALTIN.r, UiKok.ALTIN.g, UiKok.ALTIN.b, 1), 3);
            // Yayın plakası (a-plate): üç köşe 14 pt yuvarlak, sağ alt 18 pt kesik; soldan sağa navy2 → navy; 1 pt ince çerçeve.
            // 2026-10-29 Tüycükler: sağ alt kesik kalktı, dört köşe yuvarlak; altta 6 doku pikseli (3 pt) koyu "dudak" (jöle kart).
            Plaka = Sekil(96, 96, (x, y, ic) => PlakaIc(x, y, 96, 96, ic), (x, y) => Color.Lerp(CAM_ALT, CAM_UST, y / 95f), new Color(1, 1, 1, .16f), 2);   // 2026-11-06: alt dudak kalktı, eşit 1 pt kenar   // 2026-11-14 gece: cam (§6), üstten alta açık→koyu, kenar .16
            // Şimdiki basamak (a-pips .cur): limon / soluk limon çapraz çizgi; düz renk yerine desen, yalnız renkle değil.
            Serit = new Texture2D(96, 10, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var sp = new Color32[96 * 10]; for (int y = 0; y < 10; y++) for (int x = 0; x < 96; x++) { bool on = Mathf.Repeat(x + y * .36f, 12) < 6; sp[y * 96 + x] = on ? (Color32)LIMON_D : (Color32)new Color(LIMON_D.r, LIMON_D.g, LIMON_D.b, .35f); }
            Serit.SetPixels32(sp); Serit.Apply();
            // Işık süpürmesi (a-cta::after): beyaz, eğik, iki yandan sönen bant.
            Parilti = Sekil(64, 64, (x, y, ic) => true, (x, y) => { float k = (x - (y - 32) * .36f) / 64f; float a = Mathf.Clamp01(1 - Mathf.Abs(k - .5f) * 2); return new Color(1, 1, 1, a * a * .55f); }, Color.clear, 0);
            // Maç sonu ışınları (a-rays): 18 ışın, merkezden dışa sönen; Hud döndürür (hareketi azaltta yok).
            Isinlar = Sekil(256, 256, (x, y, ic) => true, (x, y) =>
            {
                float dx = (x - 128) / 128f, dy = (y - 128) / 128f, r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg + 180;
                float isin = Mathf.Repeat(a, 20) < 7 ? 1 : 0; float maske = Mathf.Clamp01((.7f - r) / .5f); return new Color(1, 1, 1, isin * maske * Mathf.Clamp01(r * 4));
            }, Color.clear, 0);
            Isik = Kit.RadialTex(64);
            // 2026-10-29 (yasin: "uygulama içi sanat tasarımı splashteki loading'i örnek alacak"): açılış perdesinin güneş diski
            // tek dokuda (Hud.PERDE_C renkleri, 24 dilim, iç halkalar 24-gen; yarıçaplar Hud.PERDE_F'in iç halkaları, en dışta
            // ince gül halkası). Menü zemininde, Kariyer'in şimdiki basamak rozetinde aynı disk: açılıştan menüye tek resim dili.
            // Kenarlar 1 piksel yumuşatılır (perde dokusu keskin, ama orada 96 pt; burada ekran boyu).
            {
                const int n = 512, N = 24; var px2 = new Color32[n * n]; var R = new float[5]; R[0] = 1;
                for (int i = 1; i < 5; i++) R[i] = Hud.PERDE_F[i][0] / Hud.PERDE_F[1][0] * .87f;
                float sec = Mathf.PI * 2 / N, pk = 1.5f / n;
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                    {
                        float dx = (x + .5f) / n * 2 - 1, dy = (y + .5f) / n * 2 - 1, r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx); if (a < 0) a += Mathf.PI * 2;
                        bool dilim = Mathf.FloorToInt(a / sec) % 2 == 0; float lok = Mathf.Repeat(a - Mathf.PI / N, sec) - sec / 2, rg = r * Mathf.Cos(lok) / Mathf.Cos(sec / 2);
                        Color c = Color.clear;   // dıştan içe: her halka bir öncekinin üstüne kenar yumuşatmasıyla biner (ara çizgi kalmaz)
                        for (int i = 0; i < 5; i++)
                        {
                            float ka = Mathf.Clamp01((R[i] - (i == 0 ? r : rg)) / pk + .5f); if (ka <= 0) break;
                            var ci = Kit.Hex(Hud.PERDE_C[i, dilim ? 1 : 0]); c = i == 0 ? new Color(ci.r, ci.g, ci.b, ka) : new Color(Mathf.Lerp(c.r, ci.r, ka), Mathf.Lerp(c.g, ci.g, ka), Mathf.Lerp(c.b, ci.b, ka), c.a);
                        }
                        px2[y * n + x] = c;
                    }
                GunesDisk = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                GunesDisk.SetPixels32(px2); GunesDisk.Apply(false, true);
            }
        }
        static readonly Color LIMON_D = Kit.Hex("#FFC93C");   // 2026-11-22 Stadyum Pop sarı   // 2026-10-27 yön C: şimdiki basamak deseni turuncu (seçili/şimdi rengi); ad A'dan
        // Yuvarlak köşeli kutu (r doku pikseli) + ince çerçeve: IMGUI maç sonu kartları ve düğmeleri için (GUIStyle.border = r+2,
        // 9 dilim). IMGUI'de 1 doku pikseli = 1 ekran pikseli olduğu için Hud ölçek değişince yeniden üretir.
        public static Texture2D Kutu(int r, Color dolgu, Color cerceve, float kalin)
        {
            int n = r * 2 + 4;
            return Sekil(n, n, (x, y, ic) =>
            {
                if (x < ic || x > n - ic || y < ic || y > n - ic) return false;
                float cx = Mathf.Clamp(x, r, n - r), cy = Mathf.Clamp(y, r, n - r), dx = x - cx, dy = y - cy; return dx * dx + dy * dy <= (r - ic) * (r - ic);
            }, (x, y) => dolgu, cerceve, kalin);
        }
        // 2026-12-19 maç HUD'u Stadyum Pop'a (gelişim belgesi #1): menüdeki basılabilir yüzeyin IMGUI eşi. Yuvarlak köşe r, yanlarda ve
        // üstte kalin piksel mürekkep kontur, altta alt piksel (USS .dugme: 2 pt kontur, alt 4; birincil alt 5). Gölge yok (§8.2.3);
        // kontur kalınlığı seçili/değil aynı, yalnız dolgu değişir. 9 dilim: sol/sağ/üst r+2, alt r+2+(alt−kalin) (TiknazAlt).
        public static Texture2D Tiknaz(int r, Color dolgu, Color kontur, float kalin, float alt)
        {
            int n = r * 2 + 6 + Mathf.CeilToInt(alt);
            return Sekil(n, n, (x, y, ic) => YuvarlakIc(x, y, n, n, r, ic),
                (x, y) => YuvarlakIc(x - kalin, y - alt, n - 2 * kalin, n - kalin - alt, Mathf.Max(1, r - kalin), 0) ? dolgu : kontur, kontur, 0);
        }
        public static int TiknazAlt(int r, float kalin, float alt) { return r + 2 + Mathf.CeilToInt(alt - kalin); }
        // Eğik limon düğme dokusu istenen ekran ölçeğinde (IMGUI: yan dilim = egim + 2 piksel).
        public static Texture2D EgikDugme(int w, int h, int egim) { return Egik(w, h, egim, UiKok.CTA_UST, UiKok.CTA_ORTA, UiKok.CTA_ALT, 0); }   // 2026-11-06: menüyle aynı, dudaksız   // 2026-10-27 yön C degradesi
        // 2026-10-29 Tüycükler (yasin: menüler neşeli dilde, "sadece renk değil"): eskiden eğik dikdörtgendi (sol ve sağ kenar
        // egim kadar yatık). Şimdi yuvarlak köşeli (yarıçap egim + 4, yan dilim egim + 4'e sığar; IMGUI çağıranı aynı kalır),
        // gradyan aynı; altta golge kadar koyu "dudak" (%30 siyah, eski iç gölgeden belirgin): düğme kabarık ve basılabilir okunur.
        static Texture2D Egik(int w, int h, int egim, Color ust, Color orta, Color alt, int golge)
        {
            float r = Mathf.Min(egim + 4, h / 2f, w / 2f);
            return Sekil(w, h, (x, y, ic) => YuvarlakIc(x, y, w, h, r, ic), (x, y) =>
            {
                float v = 1 - y / (float)h; Color c = v < .55f ? Color.Lerp(ust, orta, v / .55f) : Color.Lerp(orta, alt, (v - .55f) / .45f);
                if (golge > 0 && y < golge) c = Color.Lerp(c, Color.black, .30f); return c;
            }, Color.clear, 0);
        }
        // Parlak düğme yüzeyi (2026-11-29 konsept birebir). Kare doku, 9 dilim (dilim = r): köşeler sabit, orta satır/sütun gerilir.
        // Parlama ve yansıma çizgisi üst dilimde ve sol üst köşede durur ki gerilince bozulmasın; taban (r/4) alt dilimde.
        // tabansız sürüm önce yalnız alt çubuk ve sekme hapındaydı (2026-11-29, yasin alt bant görseli: "altlarındaki gölgeyi kaldırsak, beğenmedim; ikonlar ortalı olmalı"): alt
        // sekme çubuğu ve seçili sekme hapı koyu taban bandı olmadan; bant hapın görsel ortasını yukarı kaydırıyor, simge aşağıda
        // duruyormuş gibi görünüyordu. Diğer düğmeler basılabilir yüzey olarak tabanını korur.
        // 2026-11-30 (yasin: "buton tiplerindeki gölgeleri de kaldıralım, gölgeler kalitesiz gösteriyor"): koyu taban bandı hiçbir
        // yüzeyde yok (Oyna, birincil, cam kutucuk, üst haplar, dişli, çipler). taban rengi imzada kalır: çağrılar değişmesin,
        // karar geri dönerse tek satır. Basılma hissi basış animasyonundan gelir (USS :active), banttan değil.
        static Texture2D Jole(int r, Color ust, Color alt, Color taban, float parlak)
        {
            int n = 2 * r + 8, tb = 0;
            return Sekil(n, n, (x, y, ic) => YuvarlakIc(x, y, n, n, r, ic), (x, y) =>
            {
                if (y < tb) return taban;
                float k = (y - tb) / (n - tb); Color c = Color.Lerp(alt, ust, k);
                // üst parlama: içe çekilmiş yuvarlak bant, aşağı doğru sönen beyaz
                if (YuvarlakIc(x - r * .22f, y - n * .55f, n - r * .44f, n * .45f - r * .14f, r * .7f, 0)) c = Color.Lerp(c, Color.white, parlak * Mathf.Clamp01((y - n * .55f) / (n * .3f)) * .8f + parlak * .2f);
                // yansıma çizgisi: sol üst köşede kısa beyaz kapsül
                float cy = n - r * .36f; if (Cizgi(x, y, r * .5f, cy - r * .03f, r * .92f, cy + r * .05f, r * .085f)) c = Color.Lerp(c, Color.white, .85f);
                return c;
            }, new Color(1, 1, 1, .35f), 2);
        }
        // 2026-12-22 Konsept 03: düz yüzey (Jole'nin parlamasız, yansımasız, kenarsız hali); 9 dilim Jole ile aynı (dilim = r).
        static Texture2D Duz(int r, Color ust, Color alt, Color kenar = default(Color), float kenarKalin = 0)
        {
            int n = 2 * r + 8;
            return Sekil(n, n, (x, y, ic) => YuvarlakIc(x, y, n, n, r, ic), (x, y) => Color.Lerp(alt, ust, y / (float)n), kenar, kenarKalin);
        }
        // Dudaklı düz yüzey (2026-12-22 kalite turu): üst yüz yuvarlak dikdörtgen, altında aynı yarıçapla "lip" piksel aşağı kaymış koyu
        // taban; yalnız altta görünür. 9 dilim: sol/sağ/üst = r, alt = r + lip, ortada 8 piksel düz şerit (gerilir). Dilimlerin içinde
        // kalsın diye yüzün alt köşe merkezi tam alt dilimin üst sınırında (y = r + lip). Örnekleme: kenar ve yüz/dudak sınırı
        // yumuşak (renk de örnek başına karışır; 2×2: 3 piksel/pt'de yeter, masaüstünde ~3 ms).
        static Texture2D Dudakli(int r, int lip, Color ust, Color alt, Color dudak)
        {
            int w = 2 * r + 8, h = 2 * r + 8 + lip; var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    float rr = 0, gg = 0, bb = 0; int say = 0;
                    for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                        {
                            float fx = x + .25f + .5f * sx, fy = y + .25f + .5f * sy;
                            bool yuz = YuvarlakIc(fx, fy - lip, w, h - lip, r, 0), taban = YuvarlakIc(fx, fy, w, h - lip, r, 0);
                            if (!yuz && !taban) continue;
                            Color c = yuz ? Color.Lerp(alt, ust, (fy - lip) / (h - lip)) : dudak; rr += c.r; gg += c.g; bb += c.b; say++;
                        }
                    px[y * w + x] = say == 0 ? new Color32(0, 0, 0, 0) : (Color32)new Color(rr / say, gg / say, bb / say, say / 4f);
                }
            t.SetPixels32(px); t.Apply(false, true); return t;
        }
        // Arcade tuşu (2026-12-23): 3 doku pikseli = 1 pt. Dış şekil mürekkep (6 px kontur); içinde altta "lip" piksel koyu kalınlık,
        // üstünde yüz (ust → alt geçiş); yüzde 3 px içeriden 3,6 px kalın beyaz ışık kenarı, üstten r/2'ye kadar tam, r'de sıfır
        // (üst dilim r piksel: ışık gerilen orta şeride girmez). 9 dilim: sol/sağ/üst = r, alt = r + lip.
        static Texture2D Tus(int r, int lip, Color ust, Color alt, Color dudak)
        {
            const float k = 6; Color ink = Kit.Hex("#1B2340");
            int w = 2 * r + 8, h = 2 * r + 8 + lip; var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    float rr = 0, gg = 0, bb = 0; int say = 0;
                    for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                        {
                            float fx = x + .25f + .5f * sx, fy = y + .25f + .5f * sy;
                            if (!YuvarlakIc(fx, fy, w, h, r, 0)) continue;
                            Color c;
                            if (!YuvarlakIc(fx, fy, w, h, r, k)) c = ink;
                            else if (!YuvarlakIc(fx, fy - lip, w, h - lip, r, k)) c = dudak;
                            else
                            {
                                c = Color.Lerp(alt, ust, (fy - lip - k) / (h - lip - 2 * k));
                                if (YuvarlakIc(fx, fy - lip, w, h - lip, r, k + 3) && !YuvarlakIc(fx, fy - lip, w, h - lip, r, k + 6.6f))
                                {
                                    float d = (h - k) - fy, sol = d < r * .5f ? 1 : Mathf.Clamp01(1 - (d - r * .5f) / (r * .5f));
                                    c = Color.Lerp(c, Color.white, .3f * sol);
                                }
                            }
                            rr += c.r; gg += c.g; bb += c.b; say++;
                        }
                    px[y * w + x] = say == 0 ? new Color32(0, 0, 0, 0) : (Color32)new Color(rr / say, gg / say, bb / say, say / 4f);
                }
            t.SetPixels32(px); t.Apply(false, true); return t;
        }
        static bool YuvarlakIc(float x, float y, float w, float h, float r, float ic)
        {
            if (x < ic || x > w - ic || y < ic || y > h - ic) return false;
            float cx = Mathf.Clamp(x, r, w - r), cy = Mathf.Clamp(y, r, h - r), dx = x - cx, dy = y - cy; return dx * dx + dy * dy <= (r - ic) * (r - ic);
        }
        static bool PlakaIc(float x, float y, int w, int h, float ic) { return YuvarlakIc(x, y, w, h, 28, ic); }   // 2026-10-29: kesik köşe kalktı
        // Şekil dokusu: ic(x, y, içe pay) şeklin içinde mi; renk(x, y) dolgu; cerceveKalin > 0 ise kenarda ince çerçeve.
        // 2×2 örnekleme ile kenar yumuşatma. y aşağıdan yukarı (Texture2D satır sırası).
        // Apply(false, true): GPU'ya yüklenince CPU kopyası bırakılır (2026-10-27 performans; dokular bir kez çizilir, okunmaz).
        static Texture2D Sekil(int w, int h, Func<float, float, float, bool> ic, Func<float, float, Color> renk, Color cerceve, float cerceveKalin)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    int say = 0, kenar = 0;
                    for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                        {
                            float fx = x + .25f + .5f * sx, fy = y + .25f + .5f * sy;
                            if (ic(fx, fy, 0)) { say++; if (cerceveKalin > 0 && !ic(fx, fy, cerceveKalin)) kenar++; }
                        }
                    if (say == 0) { px[y * w + x] = new Color32(0, 0, 0, 0); continue; }
                    Color c = renk(x + .5f, y + .5f); if (kenar > 0) c = Color.Lerp(c, new Color(Mathf.Lerp(c.r, cerceve.r, cerceve.a), Mathf.Lerp(c.g, cerceve.g, cerceve.a), Mathf.Lerp(c.b, cerceve.b, cerceve.a), Mathf.Max(c.a, cerceve.a)), kenar / (float)say);
                    c.a *= say / 4f; px[y * w + x] = c;
                }
            t.SetPixels32(px); t.Apply(false, true); return t;
        }
        // Çokgen içinde mi (x0,y0,x1,y1,... simge birimi −1..1; ışın sayımı).
        static bool IcindeMi(float x, float y, float[] p)
        {
            bool ic = false; int n = p.Length / 2;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                float xi = p[i * 2], yi = p[i * 2 + 1], xj = p[j * 2], yj = p[j * 2 + 1];
                if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) ic = !ic;
            }
            return ic;
        }
        // Beş köşeli yıldız (dış yarıçap r, iç .45r): çokgen içinde mi (ışın sayımı).
        static bool Yildiz(float x, float y, float r)
        {
            bool ic = false; int n = 10; y += .06f;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                float ai = Mathf.PI / 2 + i * Mathf.PI / 5, aj = Mathf.PI / 2 + j * Mathf.PI / 5, ri = i % 2 == 0 ? r : r * .45f, rj = j % 2 == 0 ? r : r * .45f;
                float xi = Mathf.Cos(ai) * ri, yi = Mathf.Sin(ai) * ri, xj = Mathf.Cos(aj) * rj, yj = Mathf.Sin(aj) * rj;
                if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) ic = !ic;
            }
            return ic;
        }
        // Çoklu çizgi (sekme simgeleri): noktalar x0,y0,x1,y1…; kapali ise son nokta ilkine bağlanır.
        static bool Hat(float x, float y, float yari, bool kapali, params float[] p)
        {
            int n = p.Length / 2, m = kapali ? n : n - 1;
            for (int i = 0; i < m; i++) { int j = (i + 1) % n; if (Cizgi(x, y, p[2 * i], p[2 * i + 1], p[2 * j], p[2 * j + 1], yari)) return true; }
            return false;
        }
        static bool Cizgi(float x, float y, float ax, float ay, float bx, float by, float yari)
        {
            float vx = bx - ax, vy = by - ay, wx = x - ax, wy = y - ay; float t = Mathf.Clamp01((wx * vx + wy * vy) / (vx * vx + vy * vy));
            float dx = wx - vx * t, dy = wy - vy * t; return dx * dx + dy * dy < yari * yari;
        }
        // Kaydırılmış çizim (2026-11-13, yasin: "menülerdeki buton içerisindeki resource'ların kayıp kaymadığını görüntüle"): ayakkabı,
        // kilit, tişört ve kişi simgeleri kendi çerçevelerinde aşağıda (ayakkabı sol altta) çiziliyordu; 44 pt'lik kare düğmede ve
        // kariyer basamağı halkasında simge ortadan kaymış görünüyordu. Biçim aynı kalır, sınır kutusu ortaya taşınır (dx, dy birim
        // çerçevede; ölçü: tool/unity_test yerine 200×200 örnekle bbox merkezi).
        // Tüy simgesi (yukarıda): birim çerçevede (−1..1, y yukarı) alfa; n piksel, ss×ss örnek. detay: tel olukları (yalnız büyükte).
        static Texture2D TuyCiz(int n, bool detay, int ss)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float top = 0, a = 1f / ss;
                    for (int sy = 0; sy < ss; sy++) for (int sx = 0; sx < ss; sx++) top += TuyAlfa((x + a * (sx + .5f)) / n * 2 - 1, (y + a * (sy + .5f)) / n * 2 - 1, detay);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(top / (ss * ss) * 255));
                }
            t.SetPixels32(px); t.Apply(false, true); return t;
        }
        static Texture2D tuyBuyuk;
        public static Texture2D TuyBuyuk { get { if (tuyBuyuk == null) tuyBuyuk = TuyCiz(256, true, 2); return tuyBuyuk; } }
        static readonly float[] TUY_CENTIK = { .32f, 1, .20f, .02f, -1, .15f, .58f, -1, .12f, -.12f, 1, .14f };   // (u, taraf, boy) × 4
        static float[] tuyCentikW;   // yarığın kenardaki yaprak yarı genişliği (bir kez)
        const float TUY_U0 = -.52f, TUY_L = 1.50f, TUY_SOL = .27f, TUY_SAG = .20f;
        static float TuyProfil(float t) { return Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Clamp01(t), .62f)), .55f); }   // uzun, ucu yuvarlak
        static float TuyAlfa(float x, float y, bool detay)
        {
            const float s = .70710678f; float u = (x + y) * s * 1.06f + .02f, v = (-x + y) * s;   // 45° eğik eksen: u sap boyunca, v yana
            float d = v - (-.08f * u * u + .04f);                                                 // kıvrık sap ekseninden uzaklık
            float qt = Mathf.Clamp01((u + .98f) / .6f);
            if (u > -.98f && u < TUY_U0 + .08f && Mathf.Abs(d) < .02f + .02f * qt) return 1;     // çıplak kalem
            float t = (u - TUY_U0) / TUY_L; if (t <= 0 || t >= 1) return 0;
            float pr = TuyProfil(t);
            if (d >= 0 ? d >= TUY_SOL * pr : -d >= TUY_SAG * pr) return 0;                        // yaprak dışı (sol geniş, sağ dar)
            if (tuyCentikW == null)
            {
                tuyCentikW = new float[TUY_CENTIK.Length / 3];
                for (int i = 0; i < tuyCentikW.Length; i++) tuyCentikW[i] = (TUY_CENTIK[i * 3 + 1] > 0 ? TUY_SOL : TUY_SAG) * TuyProfil((TUY_CENTIK[i * 3] - TUY_U0) / TUY_L);
            }
            for (int i = 0; i < TUY_CENTIK.Length; i += 3)
            {   // kenardan uca doğru eğik ince yarık (tüyün ayrılmış telleri)
                float u0 = TUY_CENTIK[i], yan = TUY_CENTIK[i + 1], L = TUY_CENTIK[i + 2], w0 = tuyCentikW[i / 3];
                if (Cizgi(u, d, u0, yan * w0 * 1.05f, u0 + L * .9f, yan * w0 * .35f, .018f)) return 0;
            }
            float st = Mathf.Clamp01((u - TUY_U0) / (TUY_L * .85f));
            if (u < TUY_U0 + TUY_L * .88f && Mathf.Abs(d) < .018f * (1 - st) + .005f) return 0;   // yapraktaki sap çizgisi (uca doğru incelir)
            if (detay && Mathf.Abs(d) > .04f) { float g = Mathf.Repeat((u - Mathf.Abs(d) * 1.1f) * 11f, 1f); if (Mathf.Abs(g - .5f) < .07f) return .75f; }   // tel olukları: saptan dışa ve uca
            return 1;
        }
        static Texture2D Ciz(Func<float, float, bool> ic, float dx, float dy) { return Ciz((x, y) => ic(x - dx, y - dy)); }
        static Texture2D Ciz(Func<float, float, bool> ic)
        {
            const int n = 96; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    int say = 0;
                    for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++) { float fx = (x + .25f + .5f * sx) / n * 2 - 1, fy = (y + .25f + .5f * sy) / n * 2 - 1; if (ic(fx, fy)) say++; }
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(say * 255 / 4));
                }
            t.SetPixels32(px); t.Apply(false, true); return t;
        }
    }
}
