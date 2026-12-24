// Konsept 03 yapı taşları (2026-12-22, yasin: "bu görsellere benzer bir atmosfer yaratacak şekilde menüleri revize et";
// plan sayfası https://claude.ai/artifact/DjMUHtnSYXBwTYd6LD15cG, faz 1). Biçim menu_stil.uss sonundaki Konsept 03 bloğunda.
//   · GorselBant: sayfanın tepesinde illüstrasyon, alta doğru zemine koyulaşan gölge, üstünde küçük limon BÜYÜK etiket + dar
//     italik büyük başlık + tek satır. Yazı resmin altındaki koyu bölgede (beyaz ~11:1); resim süs, ekran okuyucu yazıyı okur.
//   · GorselKart: aynı dil, basılabilir kart (Oyna'daki Hızlı maç / Çevrimiçi, Diğer modlar listesi); sağ altta ok.
//   · Diğer modlar (Gezinti.DIGER): Günün maçı, Sonsuz ralli, Antrenman tek listede. Oyna'da kalabalık çip satırı yerine iki büyük
//     kart + tek "Diğer modlar" satırı (konsept 01).
// Görseller yasin'in GPT çizimleri (Resources/ui/k3_*.jpg, 1152×768, Editor/DokuAyar "illustrasyon" sınıfı). Dosya yoksa bant
// düz zemin renginde kalır, yazı aynen görünür (görsel eksik diye ekran bozulmaz).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        static readonly Dictionary<string, Texture2D> k3Gorsel = new Dictionary<string, Texture2D>();
        static Texture2D K3Gorsel(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return null;
            Texture2D t; if (!k3Gorsel.TryGetValue(ad, out t)) { t = Resources.Load<Texture2D>("ui/" + ad); k3Gorsel[ad] = t; }
            return t;
        }
        // 2026-12-22 akıcılık denetimi (takılma): bant görselleri (1152×768) ve yedi kupa, sayfaya ilk dokunulan karede eşzamanlı
        // okunuyordu (Kupa vitrini yedisini birden). PortreIsit tiki (300 ms) sıradaki eksik görseli arka planda yükler: tikte en çok bir
        // istek, olası sıra: açık turun şehri, günün maçı, kupalar. Yüklenmeden dokunulursa eski yol (eşzamanlı). Hepsi ≈ 5 MB (ASTC 6×6);
        // en düşük basamakta (bellek < 1,8 GB) yapılmaz.
        static ResourceRequest k3Istek; static string k3IstekAd; static readonly List<string> k3Sira = new List<string>(); static bool k3SiraBitti;
        static void K3Isit()
        {
            if (k3SiraBitti || k3Istek != null || Kalite.Basamak == 0) return;
            if (k3Sira.Count == 0)
            {
                int sr = Ayar.ilerleme != null ? Ayar.ilerleme.Siradaki() : -1; int t = sr >= 0 ? KariyerVeri.TurOf(sr) : KariyerVeri.TUR - 1;
                k3Sira.Add(K3Tur(t)); if (t != 6) k3Sira.Add("k3_kupa_" + (t + 1));
                k3Sira.Add("k3_sonsuz"); for (int i = 0; i < 8; i++) { if (i != 6) k3Sira.Add("k3_kupa_" + (i + 1)); k3Sira.Add(K3Tur(i)); }
            }
            while (k3Sira.Count > 0 && k3Gorsel.ContainsKey(k3Sira[0])) k3Sira.RemoveAt(0);
            if (k3Sira.Count == 0) { k3SiraBitti = true; return; }
            k3IstekAd = k3Sira[0]; k3Istek = Resources.LoadAsync<Texture2D>("ui/" + k3IstekAd);
            k3Istek.completed += _ => { if (!k3Gorsel.ContainsKey(k3IstekAd)) k3Gorsel[k3IstekAd] = k3Istek.asset as Texture2D; k3Istek = null; };
        }
        // Tur görseli (1–8). Şanghay (7) çizimi henüz yok: gece arenası.
        static string K3Tur(int tur) { int n = tur + 1; return n >= 1 && n <= 8 && n != 7 ? "k3_tur_" + n : "k3_arena"; }
        // Hızlı maç sahası → bant görseli. Salon sahaları gece arenası; dış ve şehir sahaları tur şehirleri (CourtView.SIRA sırası:
        // Neon, Salon, Turnuva, Okul, Gece, Kulüp, Sokak).
        static readonly string[] K3_SAHA = { "k3_arena", "k3_arena", "k3_arena", "k3_tur_1", "k3_tur_2", "k3_tur_4", "k3_tur_6" };
        static string K3Saha(string saha) { int i = Array.IndexOf(CourtView.SIRA, saha); return i >= 0 && i < K3_SAHA.Length ? K3_SAHA[i] : "k3_arena"; }

        void K3Resim(VisualElement kap, string gorsel)
        {
            var t = K3Gorsel(gorsel);
            if (t != null) { var im = new Image { image = t, scaleMode = ScaleMode.ScaleAndCrop }; im.AddToClassList("k3-resim"); im.pickingMode = PickingMode.Ignore; kap.Add(im); }
            var g = new Image { image = Ikonlar.BantGolge, scaleMode = ScaleMode.StretchToFill }; g.AddToClassList("k3-golge"); g.pickingMode = PickingMode.Ignore; kap.Add(g);
        }
        VisualElement K3Yazilar(VisualElement kap, string etiket, string baslik, string satir, Texture2D etiketIkon, float baslikPx, bool buyukHarf = true)
        {
            var yz = new VisualElement(); yz.AddToClassList("k3-yazilar"); yz.pickingMode = PickingMode.Ignore; kap.Add(yz);
            if (!string.IsNullOrEmpty(etiket))
            {
                var er = new VisualElement(); er.AddToClassList("k3-etiket-satir"); er.pickingMode = PickingMode.Ignore; yz.Add(er);
                if (etiketIkon != null) er.Add(Ikon(etiketIkon, 14, LIMON));
                var el = Yazi(Buyuk(etiket), 12, "k3-etiket"); el.pickingMode = PickingMode.Ignore; er.Add(el);
            }
            var bl = Yazi(buyukHarf ? Buyuk(baslik) : baslik, baslikPx, "k3-baslik"); bl.pickingMode = PickingMode.Ignore; SatirSigdir(bl, buyukHarf ? .6f : .7f); yz.Add(bl);   // cümle düzenindeki başlık (Oyna kartları) önce küçülür, %70'te de sığmazsa sözcük arasından sarar, sözcük bölünmez (2026-12-24, 320 Malayca "Perlawan-an pantas")
            if (!string.IsNullOrEmpty(satir)) { var sl = Yazi(satir, 14, "k3-satir"); sl.pickingMode = PickingMode.Ignore; yz.Add(sl); }
            return yz;
        }

        // Sayfa tepesi bandı (dokunulmaz). Kısa ekranda (320×568) ve büyük yazıda alçalır (USS .kisa / .buyuk-yazi).
        // kahraman: bandın sağında oyuncunun KENDİ karakteri, smaç anında (Kahraman.cs; yasin 22 Ara: menüde seçtiği karakter görünsün).
        VisualElement GorselBant(string gorsel, string etiket, string baslik, string satir = null, Texture2D etiketIkon = null, bool kahraman = false)
        {
            var b = new VisualElement(); b.AddToClassList("k3-bant"); b.pickingMode = PickingMode.Ignore;
            K3Resim(b, gorsel); if (kahraman) { b.AddToClassList("k3-bant--kahraman"); b.Add(KahramanResim(Kahraman.Poz.Smac)); }
            K3Yazilar(b, etiket, baslik, satir, etiketIkon, Px(40, 34));
            Erisim.Etiket(b, (string.IsNullOrEmpty(etiket) ? "" : etiket + ", ") + baslik + (string.IsNullOrEmpty(satir) ? "" : ", " + satir), "baslik");
            return b;
        }

        // Oyuncunun kendi karakteri (Kahraman, saydam 540×720). Önbellekte varsa hemen; yoksa sayfa açılış karesinde FBX çizilmez,
        // menü durgunken (IsitmaSirasi: kare başına tek ağır çizim) bir kez çizilir ve yumuşakça belirir. Işıma yok, yalnız figür.
        Image KahramanResim(Kahraman.Poz poz)
        {
            var im = new Image { scaleMode = ScaleMode.ScaleToFit }; im.AddToClassList("k3-kahraman"); im.pickingMode = PickingMode.Ignore;
            var t = Kahraman.BenimHazir(poz); if (t != null) { im.image = t; return im; }
            im.style.opacity = 0; bool bitti = false;
            // 2026-12-22 akıcılık denetimi: çizim dört kareye bölündü (Kahraman.Adim), yoklama her kare: başlayınca art arda karelerde biter.
            im.schedule.Execute(() =>
            {
                Texture c; if (bitti || !IsitmaSirasi() || !Kahraman.Adim(poz, out c)) return; bitti = true; if (c == null) return;
                im.image = c; im.AddToClassList("k3-kahraman--belir"); im.style.opacity = 1;
            }).Every(0).StartingIn(100).Until(() => bitti || im.panel == null);
            return im;
        }

        // Basılabilir görsel kart. ikon: görsel yokken (ör. Antrenman) kartın sağında büyük soluk simge.
        VisualElement GorselKart(string gorsel, string etiket, string baslik, string satir, Action a, string erisim, string cls = null, Texture2D ikon = null, bool buyukHarf = true, float baslikPx = 26)
        {
            var d = new VisualElement(); d.AddToClassList("k3-kart"); d.AddToClassList("dokunulur"); if (cls != null) d.AddToClassList(cls);
            if (ikon != null) { var si = Ikon(ikon, 96, new Color(1, 1, 1, .16f)); si.AddToClassList("k3-kart-simge"); d.Add(si); }
            K3Resim(d, gorsel); K3Yazilar(d, etiket, baslik, satir, null, baslikPx, buyukHarf);
            var ok = new VisualElement(); ok.AddToClassList("k3-kart-ok"); ok.pickingMode = PickingMode.Ignore; ok.Add(Ikon(Ikonlar.Ok, 18, Color.white)); d.Add(ok);
            d.AddManipulator(new Clickable(() => { Tik(); a(); })); Erisim.Etiket(d, erisim, "dugme");
            return d;
        }

        // Oyna'nın "Diğer modlar" satırı: dört kare simgesi + ad, sağda soluk ipucu + ›; tam genişlik koyu satır (konsept 01).
        VisualElement DigerSatir()
        {
            var d = new VisualElement(); d.AddToClassList("k3-diger"); d.AddToClassList("dokunulur");
            var iz = new VisualElement(); iz.AddToClassList("k3-diger-izgara"); iz.pickingMode = PickingMode.Ignore; d.Add(iz);
            for (int i = 0; i < 4; i++) { var k = new VisualElement(); k.AddToClassList("k3-diger-kare"); k.pickingMode = PickingMode.Ignore; iz.Add(k); }
            var ad = Yazi(L.T("Diğer modlar"), 16, "k3-diger-ad"); ad.pickingMode = PickingMode.Ignore; d.Add(ad);
            // İpucu: Günün maçı alınmadıysa ödülüyle (oyuncunun bugün kaçırmak istemeyeceği şey, ama "kaçırma" dili yok), alındıysa yalnız adlar.
            var g = Bugun(); bool alindi = Ayar.ilerleme.GunlukAlindi(g.tarih);
            // r480: "Günün maçı · +100 Tüy" dar ekranda ve uzun dillerde kesiliyordu; ipucu yalnız ödül (tüy simgesiyle, §8.1).
            string ip = alindi ? null : L.T("+{0} Tüy", Gunluk.OdulTuy);
            if (ip != null) { d.Add(Ikon(Ikonlar.Tuy, 14, ALTIN)); var ipl = Yazi(ip, 13, "k3-diger-ipucu"); ipl.pickingMode = PickingMode.Ignore; d.Add(ipl); }
            d.Add(Ikon(Ikonlar.Ileri, 14, Color.white));
            d.AddManipulator(new Clickable(() => { Tik(); DigerModlarAc(); }));
            Erisim.Etiket(d, L.T("Diğer modlar") + (ip != null ? ", " + L.T("Günün maçı") + " " + ip : ""), "dugme");
            return d;
        }

        public void DigerModlarAc() { var once = gez.sekme; if (gez.sekme != Sekme.Oyna) gez.SekmeSec(Sekme.Oyna); gez.Ac(Gezinti.DIGER); Uygula(once, true); }

        // Diğer modlar sayfası: her mod bir görsel kart (etiket = ne tür, başlık = ad, satır = kısa vaat). Kart sırası konsept 02:
        // Günün maçı, Sonsuz ralli, Antrenman. Rakip Defteri faz 4'te bu listeye girer.
        void DigerKur(VisualElement p)
        {
            SayfaBasi(p, "Diğer modlar");
            var sv = Kaydirma(p); sv.AddToClassList("govde-kaydir"); var c = sv.contentContainer; c.AddToClassList("sekme-icerik"); c.AddToClassList("k3-liste");
            var g = Bugun(); bool alindi = Ayar.ilerleme.GunlukAlindi(g.tarih);
            string gs = alindi ? L.T("Bugünün ödülü alındı. Yarın yenisi.") : L.T(g.deg.ad) + " · " + L.T("+{0} Tüy", Gunluk.OdulTuy);
            c.Add(GorselKart(K3Tur(Mathf.Abs(g.gun) % 8), L.T("Bugün"), L.T("Günün maçı"), gs, GunlukAc, L.T("Günün maçı") + ", " + gs));
            int rk = GameRoot.SonsuzRekor; string ss = rk > 0 ? L.T("Rekorun {0} vuruş", rk) : L.T("Kaçırana kadar, her 5 vuruşta hızlanır");
            c.Add(GorselKart("k3_sonsuz", L.T("Dayanıklılık"), L.T("Sonsuz ralli"), ss, SonsuzAc, L.T("Sonsuz ralli") + ", " + ss));
            var pr = Ayar.ilerleme; string as_ = L.T("{0}/{1} yıldız", pr.AntrenmanYildiz, Dril.ToplamYildiz);
            c.Add(GorselKart(null, L.T("Teknik"), L.T("Antrenman"), as_, AntrenmanAc, L.T("Antrenman") + ", " + as_, "k3-kart--duz", Ikonlar.SekmeRaket));
            // 2026-12-22 faz 4: Rakip Defteri (K3Defter.cs)
            c.Add(GorselKart("k3_arena", L.T("Rehber"), L.T("Rakip Defteri"), L.T("Oyun tarzlarını tanı"), DefterAc, L.T("Rakip Defteri") + ", " + L.T("Oyun tarzlarını tanı")));
        }

        // Sonsuz ralli (2026-12-22 Konsept 03 bitiş, plan "Sonsuz ralli: kendi sayfası, rekorun, tek düğme"): Diğer modlar kartı artık
        // bu alt sayfayı açar (eskiden Antrenman'ı açıyordu; Antrenman'daki kart da kalır). Bantta senin karakterin, rekorun ya da
        // kural; altında rakip zorluğu ve yarım saha (Antrenman'daki aynı seçimler: Sonsuz.zorluk, Sonsuz.yarim, rekor zorluk başına).
        public void SonsuzAc() { var once = gez.sekme; if (gez.sekme != Sekme.Oyna) gez.SekmeSec(Sekme.Oyna); gez.Ac(Gezinti.SONSUZ); Uygula(once, true); }
        void SonsuzKur()
        {
            var c = AltSayfaKur(L.T("Sonsuz ralli"));
            string KURAL = L.T("Kaçırana kadar, her 5 vuruşta hızlanır");
            System.Func<string> rekorYaz = () => { int r = GameRoot.SonsuzRekor; return r > 0 ? L.T("Rekorun {0} vuruş", r) : KURAL; };
            var bnt = GorselBant("k3_sonsuz", L.T("Dayanıklılık"), L.T("Sonsuz ralli"), rekorYaz(), Ikonlar.Simsek, true); bnt.AddToClassList("k3-bant--sayfa"); c.Add(bnt);
            var bs = bnt.Q<Label>(className: "k3-satir");
            if (GameRoot.SonsuzRekor > 0) { var kr = Yazi(KURAL, 14, "ipucu"); kr.style.whiteSpace = WhiteSpace.Normal; c.Add(kr); }
            VisualElement oy = null;
            System.Func<string> ozet = () => L.T(Ayar.ZORLUK_AD[Mathf.Clamp(Sonsuz.zorluk, 0, 3)]) + (Sonsuz.yarim ? " · " + L.T("Yarım saha") : "");
            System.Action tazele = () =>
            {
                if (bs != null) bs.text = rekorYaz();
                if (oy != null) { var al = oy.Q<Label>(null, "dugme-alt"); if (al != null) al.text = ozet(); Erisim.Etiket(oy, L.T("Oyna") + ", " + L.T("Sonsuz ralli") + ", " + ozet(), "dugme"); }
            };
            c.Add(Grup(L.T("Rakip zorluğu")));
            var sz = Satir(); sz.AddToClassList("cip-sarar"); c.Add(sz); var zc = new VisualElement[4];
            for (int i = 0; i < 4; i++)
            {
                int v = i;
                zc[i] = Cip(L.T(Ayar.ZORLUK_AD[i]), Sonsuz.zorluk == v, () => { if (Sonsuz.zorluk == v) return; GameRoot.SonsuzZorlukSec(v); for (int j = 0; j < 4; j++) CipDurum(zc[j], j == v); tazele(); });
                if (K <= 1.35f) { zc[i].style.flexGrow = 1f; zc[i].style.flexBasis = 0f; }
                sz.Add(zc[i]);
            }
            var sy = Satir(); sy.AddToClassList("cip-sarar"); c.Add(sy); VisualElement yc = null, izc = null;
            yc = AnahtarCip(Cip(L.T("Yarım saha"), Sonsuz.yarim, () => { GameRoot.SonsuzYarimSec(!Sonsuz.yarim); CipDurum(yc, Sonsuz.yarim); tazele(); }));
            izc = AnahtarCip(Cip(L.T("Top izi"), AntIz.acik, () => { GameRoot.AntIzSec(!AntIz.acik); CipDurum(izc, AntIz.acik); }));   // 2026-12-24: Antrenman sayfasındaki aynı seçim
            sy.Add(yc); sy.Add(izc);
            AltEylem(oy = Dugme(L.T("Oyna"), () => { gez.AltKapat(); Uygula(gez.sekme, false); root.SonsuzOyna(); }, "dugme--birincil", K > 1.35f ? null : ozet(), 19));
            tazele();
        }
    }
}
