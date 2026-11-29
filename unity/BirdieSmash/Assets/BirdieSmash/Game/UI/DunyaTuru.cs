// Kariyer "Dünya Turu" (2026-11-22, yasin seçimi; artifact 19MR43zwtCSMgJxmpkLeNM "önerin gibi ilerle": A Dünya Turu + B'nin durak
// ödülleri + finallerde C'nin turnuva tablosu). Kalıp kaynağı Tennis Clash / Golf Clash: kariyer şehir şehir bir dünya turu, her tur
// kendi mekânının görseliyle büyük bir kart, yeni şehri açmak hedef. 11-19'daki tek başlık ‹ Tur n › yerine sekiz tur kartı yatay
// şeritte yan yana: oyuncu nerede olduğunu, neyin bittiğini ve sıradakinin neye benzediğini tek bakışta görür (oklarla tek tek
// gezmek gerekmez). Kart dokunuşu turu seçer (KariyerTurSec, eski okların işi); seçili kart turuncu çerçeve + ✓ değil, "Seçili"
// erişim adı ve çerçeve kalınlığıyla da ayrılır. Kilitli tur da seçilip incelenebilir (eski davranış).
// Mekân görseli doku değil, Painter2D ile çizilen basit sahne (gökyüzü bantları, tohumlu şehir silueti ya da salon tavanı/tribün,
// perspektif kort ve file): yeni varlık dosyası yok, boyut büyümez, her tur hep aynı görünür. Yalnız yerleşim değişince çizilir.
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    // Tur başına sahne: gökyüzü üst/alt, siluet rengi, salon mu, güneş/ay. Sıra kariyer.json tur sırasıyla aynı.
    public class MekanSahne : VisualElement
    {
        struct Tema { public Color ust, alt, siluet, pencere, zemin, kort; public bool salon, gunes; public int tohum; }
        static Tema T(string u, string a, string s, string p, string z, string k, bool salon, bool gunes, int tohum)
        { return new Tema { ust = Kit.Hex(u), alt = Kit.Hex(a), siluet = Kit.Hex(s), pencere = Kit.Hex(p), zemin = Kit.Hex(z), kort = Kit.Hex(k), salon = salon, gunes = gunes, tohum = tohum }; }
        // 2026-11-29 inceleme (fikir 02:06 #4, önerilen A; yasin B/C diyebilir): kort her turda oyun kortuyla aynı yeşil, tema
        // yalnız gökyüzü, siluet ve tribünde. İki gece temasındaki mavi kort (#3A5FCF) mavi kartla kaynaşıp kart kenarını siliyordu.
        static readonly Tema[] TEMA = {
            T("#3A2A24", "#6B4A35", "#2A1E19", "#FFE7B0", "#B9824C", "#2F8A57", true, false, 3),     // Yerel yol: mahalle salonu, ahşap zemin
            T("#FF9A76", "#FFD3A5", "#6B3A5A", "#FFE9C8", "#3E9A5C", "#2F8A57", false, true, 11),   // Asya: gün batımı
            T("#6C86A8", "#C7D3E0", "#3B4F6B", "#FFFFFF", "#4A7E6A", "#2F6A57", false, false, 5),  // Avrupa: bulutlu gri-mavi
            T("#0E1433", "#26306A", "#151B40", "#FFE9B0", "#2A3570", "#2F8A57", true, false, 9),   // Dünya Finalleri: gece arenası
            T("#4FB3E8", "#BDE7F7", "#2A6F8F", "#FFFFFF", "#3E9A5C", "#2F8A57", false, true, 21),  // Pasifik: açık gün
            T("#F2784B", "#FFC56E", "#5A2E3A", "#FFE1A8", "#3E8A5C", "#2F7A57", false, true, 17),  // Amerika: akşam
            T("#1E1633", "#4A3566", "#2A1F44", "#F9D272", "#2E2850", "#2F8A57", false, false, 13), // Büyük Kupa: gece, altın pencereler
            T("#2BB3A3", "#BFF0E4", "#1C5E57", "#FFFFFF", "#3E9A6C", "#2F8A67", false, true, 7) }; // Efsaneler: Bali
        readonly int tur;
        // Mekân illüstrasyonu (yasin 2026-11-29: "sıra sıra üretilecek görselleri çizdirt"): Oyna'nın arena görseliyle aynı stilde,
        // tur başına bir arka plan (Resources/ui/mekan_<tur+1>.jpg, ChatGPT'de üretildi). Görsel gelen tur onu gösterir, gelmeyen
        // tur Painter2D sahnesini aynen çizer; sekiz görsel sırayla eklendiği için ikisi bir süre yan yana yaşar.
        public MekanSahne(int tur)
        {
            this.tur = Mathf.Clamp(tur, 0, TEMA.Length - 1); pickingMode = PickingMode.Ignore;
            var g = Resources.Load<Texture2D>("ui/mekan_" + (this.tur + 1));
            if (g == null) { generateVisualContent += Ciz; return; }
            var im = new Image { image = g, scaleMode = ScaleMode.ScaleAndCrop, pickingMode = PickingMode.Ignore };
            im.style.position = Position.Absolute; im.style.left = 0; im.style.right = 0; im.style.top = 0; im.style.bottom = 0; Add(im);
        }

        void Ciz(MeshGenerationContext mgc)
        {
            float W = contentRect.width, H = contentRect.height; if (float.IsNaN(W) || W < 2 || H < 2) return;
            var t = TEMA[tur]; var pz = mgc.painter2D; uint s = (uint)(t.tohum * 2654435761u + 1);
            System.Func<float> r = () => { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return (s % 10000) / 10000f; };
            float hz = H * .55f;
            for (int i = 0; i < 10; i++) Dik(pz, 0, hz * i / 10f, W, hz / 10f + 1, Color.Lerp(t.ust, t.alt, i / 9f));   // gökyüzü: 10 bant, Painter2D degrade çizmez
            if (t.salon)
            {
                for (int i = 0; i < 6; i++) { float x = W * (i + .5f) / 6; Daire(pz, new Vector2(x, hz * .18f), 4, t.pencere); }   // tavan ışıkları
                for (int row = 0; row < 4; row++) for (float x = 3; x < W; x += 6 + r() * 3) Daire(pz, new Vector2(x, hz * .5f + row * hz * .11f + r() * 2), 1.5f + r(), new Color(1, 1, 1, .25f + r() * .3f));   // tribün
            }
            else
            {
                if (t.gunes) Daire(pz, new Vector2(W * .8f, hz * .3f), H * .1f, new Color(1, .95f, .8f, .85f));
                float x = 0; while (x < W) { float w = 10 + r() * 20, h = hz * (.2f + r() * .5f); Dik(pz, x, hz - h, w, h, t.siluet); if (r() > .55f) for (int k = 0; k < 4; k++) Dik(pz, x + 3 + (k % 2) * 6, hz - h + 5 + (k / 2) * 7, 2.5f, 3.5f, t.pencere * new Color(1, 1, 1, .5f)); x += w + 1; }
            }
            Dik(pz, 0, hz, W, H - hz, t.zemin);
            // 2026-11-27 (yasin: "saha çizimleri her yerde nizami olmalı"): mekân kortu artık Oyna sahnesiyle aynı BWF ölçüsünde
            // (UiKok.BwfCizgiler/BwfFile): iğne deliği kamerası 2,2 m yükseklikte, file ekranın %80'i, tek/çift yan çizgi, kısa ve
            // uzun servis, orta çizgi, 1,55 m file. Eskiden dört çizgi + düz şerit file idi. Uzak çizgi ufkun hemen altında.
            const float MESAFE = 2f, UZUN = 13.4f, GENIS = 6.1f, KAM = 2.2f;
            float F = (MESAFE + UZUN * .5f) * W * .8f / GENIS, yo = hz - F * KAM / (MESAFE + UZUN) + 3;
            var P3 = UiKok.KortKamera(0, MESAFE + UZUN * .5f, KAM, F, W / 2, yo, 0, 0);   // önden (sapma 0): eski D = MESAFE + (1−v)·UZUN ile aynı
            System.Func<float, float, Vector2> P = (u, v) => P3(u, v, 0);
            pz.fillColor = t.kort; pz.BeginPath(); pz.MoveTo(P(0, 0)); pz.LineTo(P(1, 0)); pz.LineTo(P(1, 1)); pz.LineTo(P(0, 1)); pz.ClosePath(); pz.Fill();
            pz.lineJoin = LineJoin.Round; pz.strokeColor = new Color(1, 1, 1, .85f); pz.lineWidth = 1.5f; UiKok.BwfCizgiler(pz, P);
            UiKok.BwfFile(pz, P3, 1f);
        }
        static void Dik(Painter2D pz, float x, float y, float w, float h, Color c)
        { pz.fillColor = c; pz.BeginPath(); pz.MoveTo(new Vector2(x, y)); pz.LineTo(new Vector2(x + w, y)); pz.LineTo(new Vector2(x + w, y + h)); pz.LineTo(new Vector2(x, y + h)); pz.ClosePath(); pz.Fill(); }
        static void Daire(Painter2D pz, Vector2 m, float rr, Color c)
        { pz.fillColor = c; pz.BeginPath(); pz.Arc(m, rr, Angle.Degrees(0), Angle.Degrees(360)); pz.ClosePath(); pz.Fill(); }
    }

    public partial class UiKok
    {
        // 2026-11-23 (yasin "Career akışını hiç beğenmiyorum; önündeki turnuva ya da yarışları daha net görmeli, ilerleme ux tasarımı
        // çok çirkin"; seçenek sayfası Q3WbQ4HGx1Pv6VhfwXpBpV, Kariyer seçilmedi → önerilen A "Sıradaki maç önde"). 11-22'deki sekiz
        // geniş tur kartı şeridi sayfanın yarısını kaplıyor, sıradaki maç en altta kesik kalıyordu; bir kartta beş ilerleme ölçüsü üst
        // üste biniyordu (6/6 maç, 15/18 yıldız, çubuk, mühür, "8 yükseltme eksik"). Şimdi üç blok, yukarıdan aşağı:
        // 1) sıradaki maç kartı (KariyerSiradaki): mekân sahnesi, sen ve rakip yüzü, tek Oyna;
        // 2) seçili turun duraklar çizgisi (TurAltKur): altı durak bağlı bir çizgide, altında Grup–Çeyrek–Yarı–Final etiketleri;
        //    ilerleme tek ölçü "Durak n/6"; yıldız ve mühür bu sayfadan kalktı (maç kartında ve maç sonucunda duruyor);
        // 3) sekiz tur kutusu (TurKutular): dokunulan tur 2. bloğa gelir.
        // Mekân sahnesi (MekanSahne) ve durak ödülü (DurakOdul) 11-22 Dünya Turu'ndan aynen kaldı.
        VisualElement turKutular, turAltKap;

        // Sıradaki maç: kariyerin tek birincil eylemi sayfanın en üstünde (eski sabit "Sıradaki maç" şeridinin ve en alttaki kesik
        // durağın yerine). Oyna doğrudan maça gider (eski yol şerit → maç kartı → Oyna iki dokunuştu); zorluk/yıldız görevi
        // görmek isteyen yüzler satırına dokunur, maç kartı açılır. Kariyer bitince Usta yolu kartı bu yerde.
        VisualElement KariyerSiradaki(Ilerleme p, int sira)
        {
            if (p.HepsiBitti || sira < 0) return UstaKart();
            int tr = KariyerVeri.TurOf(sira); bool veri = tr < KariyerVeri.Turlar.Length && KariyerVeri.Turlar[tr].Var;
            var k = Kart("kar-hero");
            var sh = new VisualElement(); sh.AddToClassList("kar-hero-sahne"); sh.pickingMode = PickingMode.Ignore; k.Add(sh);
            sh.Add(new MekanSahne(tr) { style = { position = Position.Absolute, left = 0, right = 0, top = 0, bottom = 0 } });
            // 2026-11-26 inceleme (fikir 07:06 #3, Kariyer A "ilerleme tek ölçü"): sahnedeki "Tur n" rozeti kalktı; tur adı etiket
            // satırında, numara blok başlığında. Sayfada tek ölçü "Durak n/6".
            var gv = new VisualElement(); gv.AddToClassList("kar-hero-govde"); k.Add(gv);
            if (!veri || !p.Acik(sira))
            {
                var ad = Yazi(L.T(TurAd(tr)), 20, "kalin"); SozcukSigdir(ad); gv.Add(ad);
                var ky = Yazi(KilitNedeni(tr), 14, "soluk"); ky.style.whiteSpace = WhiteSpace.Normal; gv.Add(ky);
                Erisim.Etiket(gv, L.T(TurAd(tr)) + ", " + KilitNedeni(tr), "metin");
                return k;
            }
            var kb = KariyerVeri.Al(sira); var st = KariyerVeri.Rakip(sira);
            var ust = new VisualElement(); ust.AddToClassList("kar-hero-ust"); gv.Add(ust);
            var et = Yazi(L.T(TurAd(tr)) + " · " + L.T(kb.yer), 13, "soluk"); et.AddToClassList("esnek-yatay-sifir"); et.style.whiteSpace = WhiteSpace.Normal; ust.Add(et);
            var od = DurakOdul(sira); if (od != null) ust.Add(od);
            // Sen – VS – rakip: sen limon halkayla, rakip orkide (rol renkleri §8); adlar yazıyla da var, renk tek başına anlam taşımaz.
            // VS beyaz + mürekkep konturu: sarı yalnız Oyna'da kalsın (ekranda tek sarı eylem).
            var vs = new VisualElement(); vs.AddToClassList("kar-vs"); vs.AddToClassList("dokunulur"); gv.Add(vs);
            var ben = new VisualElement(); ben.AddToClassList("kar-yuz"); ben.AddToClassList("kar-yuz--sen"); ben.style.backgroundColor = Kit.Hex(Ayar.FORMA); ben.pickingMode = PickingMode.Ignore; BenAvatar(ben, 26); vs.Add(ben);
            var sa = new VisualElement(); sa.AddToClassList("kar-vs-ad"); sa.pickingMode = PickingMode.Ignore; vs.Add(sa); string benAd = p.Ad ?? L.T("Sen"); var bn = Yazi(benAd, 16, "kalin"); SozcukSigdir(bn); sa.Add(bn);
            // 2026-11-28 inceleme (fikir 17:06 #2): rakip adıyla dururken oyuncu "Sen"di; muadil VS ekranları iki tarafı da adıyla
            // gösterir. Profil'de yazılan ad burada görünür (yoksa "Sen"); erişim etiketi yine "Sen" ile başlar ki kim olduğu karışmasın.
            // 2026-11-26 inceleme (fikir 07:06 #2): Oyna doğrudan maça gidiyor, kademe yalnız maç kartındaydı; oyuncu Usta'da kaybedip
            // "kariyer çok zor" sanabiliyordu. "Sen"in altında bugünkü kademe (rakibin altındaki tarz satırıyla simetrik); satır yüzlerle
            // aynı dokunuş, maç kartında değişir. Yeni düğme yok.
            var zk = Yazi(L.T(Ayar.ZorlukAd), 12, "soluk"); SozcukSigdir(zk); sa.Add(zk);
            var v = Yazi("VS", 20, "kar-vs-yazi"); vs.Add(v);   // r260: ortak .vs sınıfı mutlak konumlu (Oyna sahnesi) ve büyük yazıda gizli; burada akışta kendi sınıfı
            var ra = new VisualElement(); ra.AddToClassList("kar-vs-ad"); ra.AddToClassList("kar-vs-ad--rakip"); ra.pickingMode = PickingMode.Ignore; vs.Add(ra);
            var rn = Yazi(st.isim, 16, "kalin"); SozcukSigdir(rn); ra.Add(rn); var rt = Yazi(L.T(st.ad), 12, "soluk"); SozcukSigdir(rt); ra.Add(rt);
            var rav = new VisualElement(); rav.AddToClassList("kar-yuz"); rav.AddToClassList("kar-yuz--rakip"); rav.style.backgroundColor = Kit.Hex(st.renk); rav.pickingMode = PickingMode.Ignore; vs.Add(rav);
            RakipAvatarIc(rav, st, 26, 20);
            vs.AddManipulator(new Clickable(() => { Tik(vs); MacKartAc(sira); }));
            Erisim.Etiket(vs, L.T("Maç ayrıntısı") + ": " + L.T("Sen") + (p.Ad != null ? ", " + p.Ad : "") + ", " + L.T("Zorluk") + " " + L.T(Ayar.ZorlukAd) + ", " + st.isim + ", " + L.T(st.ad), "dugme");
            var oy = Dugme(L.T("Oyna"), () => KariyerOyna(sira), "dugme--birincil", null, 19); oy.AddToClassList("kar-oyna");
            Erisim.Etiket(oy, L.T("Oyna") + ": " + L.T(kb.yer) + ", " + st.isim, "dugme"); gv.Add(oy);
            // 2026-11-26 inceleme (fikir 07:06 #4): yeni durağa gelişte (basamak animasyonu, bir kez) yeni rakip kartta hazır duruyordu;
            // "yeni rakip geldi" anı yalnız alttaki çizgideydi. Basamaktan sonra rakip yüzü + adı sağdan kayarak girer, VS yaylanır,
            // Oyna girişe katılmaz (inline geçiş .dugme basılma geçişini ezer, görünmez düğme de dokunuş alırdı). Yalnız transform/opacity (yeniden yerleşim yok); hareketi azaltta yok, ses/titreşim basamaktan kalır.
            if (basAniA == sira && basAniDen >= 0 && !Ayar.reduce)
            { KayarakGir(rav, 24f, 380); KayarakGir(ra, 24f, 380); BasamakBuyut(v, .9f, 480); }
            // 2026-11-29 inceleme (fikir 12:06 #4): yeni tura geçişte salon resmi bir karede değişiyordu; tur bitirmenin ödülü olan
            // "yeni yer" an olmuyordu. Basamak ✓'inden sonra sahne bir kez yerleşir (1,06→1 + belirme, .45 sn ease-out, yavaş).
            // Yalnız transform/opacity, doku kurulumda yüklü. Hareketi azaltta yok; ses/titreşim basamaktan kalır.
            if (basAniA == sira && basAniDen >= 0 && KariyerVeri.TurOf(basAniDen) != tr && !Ayar.reduce) MekanAcil(sh, 300);
            return k;
        }

        static void MekanAcil(VisualElement v, int gecikmeMs)
        {
            v.style.opacity = 0f; v.style.scale = new Scale(new Vector2(1.06f, 1.06f));
            v.style.transitionProperty = new System.Collections.Generic.List<StylePropertyName> { new StylePropertyName("opacity"), new StylePropertyName("scale") };
            v.style.transitionDuration = new System.Collections.Generic.List<TimeValue> { new TimeValue(.45f, TimeUnit.Second) };
            v.style.transitionTimingFunction = new System.Collections.Generic.List<EasingFunction> { new EasingFunction(EasingMode.EaseOut) };
            v.schedule.Execute(() => { v.style.opacity = 1f; v.style.scale = new Scale(Vector2.one); Kalite.Hareket(); }).StartingIn(gecikmeMs);
        }

        static void KayarakGir(VisualElement v, float dx, int gecikmeMs)
        {
            v.style.opacity = 0f; v.style.translate = new Translate(dx, 0);
            v.style.transitionProperty = new System.Collections.Generic.List<StylePropertyName> { new StylePropertyName("opacity"), new StylePropertyName("translate") };
            v.style.transitionDuration = new System.Collections.Generic.List<TimeValue> { new TimeValue(.28f, TimeUnit.Second) };
            v.style.transitionTimingFunction = new System.Collections.Generic.List<EasingFunction> { new EasingFunction(EasingMode.EaseOut) };
            v.schedule.Execute(() => { v.style.opacity = 1f; v.style.translate = new Translate(0, 0); Kalite.Hareket(); }).StartingIn(gecikmeMs);
        }

        // Tur kutusu dokunuşu sekmeyi baştan kurmaz (11-22 TurSecYerinde kalıbı): kutuların seçili sınıfı değişir, yalnız duraklar
        // bloğu yeniden kurulur, .12 sn belirir ve görünür alana gelir (kutular sayfanın dibinde, blok üstünde). Basamak animasyonu
        // yeniden oynamaz. Kutular panelde değilse eski SekmeKur yolu.
        void TurSecYerinde(int t)
        {
            var iz = turKutular?.Q(null, "kar-tur-izgara");
            if (iz == null || turAltKap == null || turAltKap.panel == null || t < 0 || t >= iz.childCount) { KariyerTurSec(t); return; }
            int once = kariyerTur; kariyerTur = t;
            if (once >= 0 && once < iz.childCount) KutuSecili(iz[once], false); KutuSecili(iz[t], true);
            basAniDen = basAniA = -1;
            TurAltKur(turAltKap, t, Ayar.ilerleme.Siradaki(), true);
            var sv = turAltKap.GetFirstAncestorOfType<ScrollView>(); var hedef = turAltKap;
            if (sv != null) sv.schedule.Execute(() => { if (hedef.panel != null) YumusakKaydir(sv, hedef); }).StartingIn(32);
        }
        // 2026-11-26 inceleme (fikir 07:06 #5): ScrollTo anında atlıyordu; kutular sayfanın dibinde, blok üstte, oyuncu nereye gittiğini
        // kaybediyordu (HIG: konum değişimi izlenebilir olsun). Hedef zaten görünürse kaymaz; .25 sn ease-out, oyuncu sürüklerse
        // (ofset bizim yazdığımızdan saparsa) bırakır. Hareketi azaltta anında. Karede tek ofset yazımı, ayırma yok.
        static void YumusakKaydir(ScrollView sv, VisualElement hedef)
        {
            float y0 = sv.scrollOffset.y, ust = hedef.worldBound.yMin - sv.contentContainer.worldBound.yMin, vh = sv.contentViewport.layout.height;
            if (ust >= y0 && ust + hedef.layout.height <= y0 + vh) return;
            float y1 = Mathf.Clamp(ust, 0f, Mathf.Max(0f, sv.verticalScroller.highValue));
            if (Ayar.reduce) { sv.scrollOffset = new Vector2(sv.scrollOffset.x, y1); return; }
            float t0 = Time.unscaledTime, son = y0; bool bitti = false;
            sv.schedule.Execute(() =>
            {
                if (sv.panel == null || Mathf.Abs(sv.scrollOffset.y - son) > 1f) { bitti = true; return; }
                float k = Mathf.Clamp01((Time.unscaledTime - t0) / .25f); k = 1f - (1f - k) * (1f - k) * (1f - k);
                son = Mathf.Lerp(y0, y1, k); sv.scrollOffset = new Vector2(sv.scrollOffset.x, son); Kalite.Hareket();
                if (k >= 1f) bitti = true;
            }).Every(16).Until(() => bitti);
        }
        static void KutuSecili(VisualElement k, bool s)
        {
            k.EnableInClassList("kar-tur-kutu--secili", s);
            if (k.userData is ErisimBilgi b) { string sec = ", " + L.T("Seçili"); if (b.etiket.EndsWith(sec)) b.etiket = b.etiket.Substring(0, b.etiket.Length - sec.Length); if (s) b.etiket += sec; b.secili = s; }
        }

        // Seçili turun bloğu: başlık "Tur n · ad" + tek ölçü (Durak n/6 ya da Tamamlandı), hikâye/hazırlık, duraklar çizgisi;
        // son turda altında Usta yolu (kariyer bitmediyse; bittiyse Usta kartı en üstte).
        // sol: içerik yeni iç kapta solgun doğar ve 16 ms sonra belirir (ekrandaki kaba eklense önce 1→0 sönerdi; AntrenmanEkran kalıbı).
        void TurAltKur(VisualElement kap, int tr, int sira, bool sol = false)
        {
            kap.Clear();
            if (sol && !Ayar.reduce) { var ic = new VisualElement(); ic.AddToClassList("koz-solgun"); ic.schedule.Execute(() => ic.RemoveFromClassList("koz-solgun")).StartingIn(16); kap.Add(ic); kap = ic; }
            var p = Ayar.ilerleme; var tv = tr < KariyerVeri.Turlar.Length ? KariyerVeri.Turlar[tr] : null; bool veri = tv != null && tv.Var, acik = p.TurAcik(tr);
            var kart = Kart("kar-tur"); kap.Add(kart);
            var bas = new VisualElement(); bas.AddToClassList("kar-tur-bas"); kart.Add(bas);
            var ad = Yazi(L.T("Tur {0}", tr + 1) + " · " + L.T(TurAd(tr)), 17, "kalin"); ad.AddToClassList("esnek-yatay-sifir"); ad.style.whiteSpace = WhiteSpace.Normal; bas.Add(ad);
            string olcu = null;
            if (veri && acik)
            {
                int kaz = 0; for (int b = 0; b < KariyerVeri.BASAMAK; b++) if (p.Kazanildi(KariyerVeri.Global(tr, b))) kaz++;
                olcu = kaz >= KariyerVeri.BASAMAK ? L.T("Tamamlandı") : L.T("Durak {0}/{1}", kaz + 1, KariyerVeri.BASAMAK);
                var ol = Yazi(olcu, 14, kaz >= KariyerVeri.BASAMAK ? "altin" : "kalin"); ol.AddToClassList("kar-tur-olcu"); bas.Add(ol);
            }
            Erisim.Etiket(bas, ad.text + (olcu != null ? ", " + olcu : ""), "baslik");
            kart.Add(TurAlt(tr, tv));
            if (!acik) { var ky = Yazi(KilitNedeni(tr), 13, "soluk"); ky.AddToClassList("kar-tur-not"); ky.style.whiteSpace = WhiteSpace.Normal; kart.Add(ky); }
            if (veri) kart.Add(TurDuraklar(tr, sira));
            var eks = EksikSatir(tr, tv); if (eks != null) kart.Add(eks);
            if (veri && tr == KariyerVeri.TUR - 1 && !p.HepsiBitti) kap.Add(UstaKart());   // 2026-10-26: Usta yolu son turun altında
        }

        // Duraklar çizgisi: altı düğüm yan yana (BasamakNokta: geçilen ✓, şimdiki sarı halka + yüz, açık numara, kilitli kilit,
        // final kupa; dokununca o durağın maç kartı), arkalarında tek düz çizgi (YolCiz, geçilen kesit limon). Altında aşama
        // etiketleri düğüm gruplarına yayılır: grup turunda Grup (1–3) · Çeyrek · Yarı · Final, diğerlerinde Duraklar (1–4) · Yarı ·
        // Final (kariyer.json'da 5. basamak yarı final, 6. final). Şimdiki aşama sarı + kalın (yalnız renk değil). Düğüm 44 pt sabit:
        // en dar telefonda (320 pt) altı düğüm sığsın diye kart iç boşluğu 6.
        VisualElement TurDuraklar(int t, int sira)
        {
            var p = Ayar.ilerleme; var kap = new VisualElement(); kap.AddToClassList("kar-adim");
            var cizgi = new VisualElement(); cizgi.AddToClassList("kar-adim-cizgi"); cizgi.pickingMode = PickingMode.Ignore; kap.Add(cizgi);
            var sr = new VisualElement(); sr.AddToClassList("kar-adim-dugumler"); kap.Add(sr);
            var dugumler = new System.Collections.Generic.List<VisualElement>(); int gecilen = -1;
            for (int b = 0; b < KariyerVeri.BASAMAK; b++)
            {
                int g = KariyerVeri.Global(t, b); var slot = new VisualElement(); slot.AddToClassList("kar-adim-slot"); sr.Add(slot);
                var dg = BasamakNokta(g, sira, slot); slot.Add(dg); dugumler.Add(dg); if (p.Kazanildi(g)) gecilen = b;
            }
            int gc = gecilen;
            // 2026-11-27 inceleme (fikir 17:06 #4): yeni geçilen durakta yalnız ✓ büyüyordu, yol kesiti hazır dolu çiziliyordu. Basamak
            // animasyonu varsa (bir kez, BasamakAniHazirla) yeni kesitler .45 sn ease-out ile dolar, ✓ ile aynı anda (120 ms) başlar.
            // Yalnız bu öğe yeniden boyanır (yerleşim yok); hareketi azaltta doğrudan son hâl, ses/titreşim basamaktan kalır.
            int yDen = -1, yA = -1; float dol = 1f;
            if (basAniDen >= 0 && basAniA > basAniDen && !Ayar.reduce)
            {
                yDen = basAniDen; yA = basAniA; dol = 0f; float bas = -1; IVisualElementScheduledItem it = null;
                it = cizgi.schedule.Execute(() =>
                {
                    if (cizgi.panel == null) { it.Pause(); return; }
                    if (bas < 0) bas = Time.unscaledTime;
                    float u = Mathf.Clamp01((Time.unscaledTime - bas) / .45f); dol = 1 - (1 - u) * (1 - u) * (1 - u);
                    cizgi.MarkDirtyRepaint(); if (u >= 1) it.Pause();
                }).Every(16).StartingIn(120);
            }
            cizgi.generateVisualContent += mgc => YolCiz(mgc, cizgi, dugumler, gc, t, yDen, yA, dol);
            kap.RegisterCallback<GeometryChangedEvent>(e => cizgi.MarkDirtyRepaint());
            bool grup = GrupTuru(t);
            string[] ad = grup ? new[] { "Grup", "Çeyrek", "Yarı", "Final" } : new[] { "Duraklar", "Yarı", "Final" };
            int[] n = grup ? new[] { 3, 1, 1, 1 } : new[] { 4, 1, 1 };
            var et = new VisualElement(); et.AddToClassList("kar-adim-etiket"); et.pickingMode = PickingMode.Ignore; kap.Add(et);
            for (int i = 0, b0 = 0; i < ad.Length; b0 += n[i], i++)
            {
                bool simdi = false, tamam = true, acik = false;
                for (int b = b0; b < b0 + n[i]; b++) { int g = KariyerVeri.Global(t, b); if (!p.Kazanildi(g)) tamam = false; if (p.Acik(g)) acik = true; if (g == sira && p.Acik(g)) simdi = true; }
                var l = Yazi(L.T(ad[i]), 12, simdi ? "durum-simdi" : tamam || acik ? "kalin" : "soluk"); if (simdi) l.AddToClassList("kalin");
                l.style.flexGrow = n[i]; l.style.flexBasis = 0; l.style.unityTextAlign = TextAnchor.MiddleCenter; SozcukSigdir(l); et.Add(l);
            }
            return kap;
        }

        // Sekiz tur kutusu (4 × 2; büyük yazıda 2 sütun): rozet (✓ bitti, sarı numara = buradasın, numara = açık, kilit) + tur adı.
        // Seçili kutu beyaz çerçeve (sarı "şimdi"ye ayrıldı) ve "Seçili" erişim adı. Başlık "Dünya turu" (n / 8 yalnız erişim adında).
        VisualElement TurKutular(int secili, int sira)
        {
            var p = Ayar.ilerleme; var kap = Kart("kar-turlar");
            int simdi = p.HepsiBitti || sira < 0 ? KariyerVeri.TUR : KariyerVeri.TurOf(sira) + 1;
            var bas = new VisualElement(); bas.AddToClassList("kar-tur-bas"); kap.Add(bas);
            var ba = Yazi(L.T("Dünya turu"), 17, "kalin"); ba.AddToClassList("esnek-yatay-sifir"); bas.Add(ba);
            // 2026-11-26 (fikir 07:06 #3): görünen "n / 8" kalktı (kutulardaki ✓ ve "buradasın" rozeti aynı şeyi söylüyor); erişimde kalır.
            Erisim.Etiket(bas, L.T("Dünya turu") + ", " + L.T("Tur {0}/{1}", Mathf.Min(simdi, KariyerVeri.TUR), KariyerVeri.TUR), "baslik");
            var iz = new VisualElement(); iz.AddToClassList("kar-tur-izgara"); kap.Add(iz);
            for (int t = 0; t < KariyerVeri.TUR; t++) iz.Add(TurKutu(t, t == secili, sira));
            return kap;
        }
        VisualElement TurKutu(int t, bool secili, int sira)
        {
            var p = Ayar.ilerleme; bool acik = p.TurAcik(t); var tv = t < KariyerVeri.Turlar.Length ? KariyerVeri.Turlar[t] : null; bool veri = tv != null && tv.Var;
            int kaz = 0; if (veri) for (int b = 0; b < KariyerVeri.BASAMAK; b++) if (p.Kazanildi(KariyerVeri.Global(t, b))) kaz++;
            bool bitti = veri && kaz == KariyerVeri.BASAMAK, burada = veri && sira >= 0 && KariyerVeri.TurOf(sira) == t && !bitti;
            var k = new VisualElement(); k.AddToClassList("kar-tur-kutu"); k.AddToClassList("dokunulur");
            if (secili) k.AddToClassList("kar-tur-kutu--secili"); if (!acik) k.AddToClassList("kar-tur-kutu--kilit");
            var r = new VisualElement(); r.AddToClassList("kar-tur-rozet"); r.pickingMode = PickingMode.Ignore; k.Add(r);
            r.AddToClassList(bitti ? "kar-tur-rozet--bitti" : burada ? "kar-tur-rozet--simdi" : acik ? "kar-tur-rozet--acik" : "kar-tur-rozet--kilit");
            if (bitti) r.Add(Ikon(Ikonlar.Tik, 16, KOYU));
            else if (!acik) r.Add(Ikon(Ikonlar.Kilit, 14, SOLUK));
            else
            {
                // rozet 30 pt sabit; rakam en çok 18 pt (BasamakNokta'daki 44 pt halka kuralı), daralmaz, ortada
                var nl = Yazi((t + 1).ToString(), 14, "kalin"); nl.style.fontSize = Mathf.Min(nl.style.fontSize.value.value, 18f); nl.style.flexShrink = 0f;
                nl.style.paddingTop = 0f; nl.style.paddingBottom = 0f; nl.style.unityTextAlign = TextAnchor.MiddleCenter; nl.style.color = burada ? KOYU : YAZI; r.Add(nl);
            }
            var ad = Yazi(L.T(TurAd(t)), 12, "kar-tur-ad"); ad.pickingMode = PickingMode.Ignore; SozcukSigdir(ad); k.Add(ad);
            int tt = t; k.AddManipulator(new Clickable(() => { Tik(k); if (tt != kariyerTur) TurSecYerinde(tt); }));
            string d = L.T(bitti ? "Bitti" : burada ? "Buradasın" : acik ? "Açık" : "Kilitli");
            Erisim.Etiket(k, L.T("Tur {0}/{1}", t + 1, KariyerVeri.TUR) + ", " + L.T(TurAd(t)) + ", " + d + (secili ? ", " + L.T("Seçili") : ""), "dugme", secili);
            return k;
        }

        // Seçili turun altındaki tek satır: hikâye + (eksikse) hazırlık. Ad ve ölçü başlıkta; burada tekrar edilmez.
        VisualElement TurAlt(int t, KariyerTur tv)
        {
            var kb = new VisualElement(); kb.AddToClassList("tur-alt");
            if (tv != null && tv.hikaye.Length > 0) { var hy = Yazi(L.T(tv.hikaye), 14, "soluk"); hy.AddToClassList("tur-hikaye"); kb.Add(hy); }
            return kb;
        }

        // 2026-11-29 inceleme (fikir 02:06 #1, #6): eksik satırı hikâye ile duraklar arasındaydı, okuma akışını bölüyordu; artık
        // kartın son satırı (ne, neden, nerede, ne yapmalı). 27 Kas'ta araya giren yorum satırın devamını yutmuş, "N yükseltme
        // eksik" yazısı hiç eklenmiyordu; yalnız nedensiz "Atölye'ye git" kalmıştı.
        VisualElement EksikSatir(int t, KariyerTur tv)
        {
            if (tv == null || !Ayar.ilerleme.TurAcik(t)) return null;
            int ep = EkipmanPuani(); if (ep >= tv.epMin) return null;
            var hz = Satir("arali"); hz.style.alignItems = Align.Center; hz.AddToClassList("kar-tur-eksik");
            // 2026-11-21 inceleme (#4): tek sayı; "Ekipman 0/3 · 3 yükseltme eksik" aynı eksiği iki kez söylüyordu.
            // 2026-11-27 (fikir 17:06 #2): sarı yalnız Oyna ve "şimdi" düğümünde (§8.2 #6), bu yazı soluk.
            var ek = Yazi(L.T("{0} yükseltme eksik", tv.epMin - ep), 13, "kalin"); ek.AddToClassList("soluk"); ek.AddToClassList("esnek-yatay"); SozcukSigdir(ek); hz.Add(ek);
            hz.Add(Dugme(L.T("Atölye'ye git"), () => SekmeAc(Sekme.Atolye), "kucuk-dugme"));
            return hz;
        }

        // Grup turu (Dünya Finalleri, Efsaneler Kupası): ilk basamağın yeri "grup" içeriyorsa (kariyer.json ham verisi, çeviri
        // anahtarı değil).
        static bool GrupTuru(int t) { if (t >= KariyerVeri.Turlar.Length || !KariyerVeri.Turlar[t].Var) return false; var y = KariyerVeri.Al(KariyerVeri.Global(t, 0)).yer; return y != null && y.Contains("grup"); }

        // Durak ödülü (B'nin kalıbı: her duraktaki kazanç önceden görünür). Değerler Core/Gear.Odul'den: basamağın ilk galibiyeti +60 Tüy,
        // ilk kez alınan her yıldız +20. Uydurma sayı yok; maçın kendi galibiyet Tüy'ü (uzunluğa göre) burada yazılmaz, maç kartında.
        // 2026-11-23: rota kalktı; ödül sıradaki maç kartının üst satırında (final durağında kupa ve sonraki tur, 11-26).
        VisualElement DurakOdul(int g)
        {
            var p = Ayar.ilerleme;
            // 2026-11-26 inceleme (fikir 07:06 #6): final durağında kart sessizdi, turun en değerli maçı sıradan okunuyordu. Gerçek
            // ödüller gösterilir: tur kupası (Profil kupa yuvası) ve son tur değilse sonraki turun açılması. Sayı yok, yeni ödül yok.
            if (KariyerVeri.Final(g) && KariyerVeri.BasOf(g) == KariyerVeri.BASAMAK - 1 && !p.Kazanildi(g))
            {
                int tr = KariyerVeri.TurOf(g); bool son = tr >= KariyerVeri.TUR - 1;
                string fy = L.T("Kupa") + (son ? "" : " · " + L.T("Tur {0} açılır", tr + 2));
                var fr = Satir("durak-odul"); fr.pickingMode = PickingMode.Ignore; fr.Add(Ikon(Ikonlar.Kupa, 13, ALTIN)); fr.Add(Yazi(fy, 12, "altin"));
                Erisim.Etiket(fr, L.T("Final ödülü") + ": " + fy, "metin");
                return fr;
            }
            int eksik = 0; for (int i = 0; i < 3; i++) if ((p.Maske(g) & (1 << i)) == 0) eksik++;
            string y; if (!p.Kazanildi(g)) y = "+60"; else if (eksik > 0) y = "+" + 20 * eksik; else return null;
            var r = Satir("durak-odul"); r.pickingMode = PickingMode.Ignore; r.Add(Ikon(Ikonlar.Tuy, 13, ALTIN)); r.Add(Yazi(y, 12, "altin"));
            Erisim.Etiket(r, p.Kazanildi(g) ? L.T("Eksik yıldızlar {0} Tüy", 20 * eksik) : L.T("İlk galibiyet 60 Tüy"), "metin");
            return r;
        }
    }
}
