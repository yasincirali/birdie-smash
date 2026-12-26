// Konsept 03 faz 2: Kariyer (2026-12-22, yasin: "bu görsellere benzer bir atmosfer yaratacak şekilde menüleri revize et";
// konsept 01 "Kariyer · Turlar"). Seçili turun bloğu artık üç parça:
//   1) görsel bant: tur şehri (k3_tur_N), "TUR 02 / 08" etiketi, dar italik tur adı, "3/6 maç kazanıldı", sağda turun kupası
//      (kazanılmadıysa koyu siluet; dokununca Kupa vitrini);
//   2) maç programı: altı satır, her birinde maçın yeri ve altında rakip · tarz (2026-12-26 tasarım şartnamesi: "Durak", "—" ve kilit
//      sırada ne olduğunu söylemiyordu; konseptteki "—" kalktı). Kilidin nasıl açıldığı başlığın altında bir kez yazar. Şimdiki satır koyu zemin + solda limon çizgi + "Şimdi" yazısı (yalnız renk değil). Açık
//      satıra dokununca o durağın maç kartı (eski düğüm çizgisinin işi);
//   3) sıradaki maç kartı (KariyerSiradaki, sen–VS–rakip + Oyna) bunların altında, tur kutuları en altta.
// Kupa vitrini (Gezinti.KUPA): sekiz turun kupası yasin'in GPT çizimleriyle (Resources/ui/k3_kupa_N.png, arka planı kesildi).
// Kazanılan renkli, kazanılmayan koyu siluet + kilit/sıradaki yazısı. Şanghay (7) çizimi gelene kadar kod kupası simgesi.
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        static Texture2D K3Kupa(int tur) { int n = tur + 1; return n >= 1 && n <= 8 ? K3Gorsel("k3_kupa_" + n) : null; }   // 2026-12-22: kupa_7 de Yasin'in görsellerinde vardı (yalnız tur_7 Şanghay manzarası eksik)
        static readonly Color KUPA_SILUET = new Color(.10f, .17f, .36f, 1f);

        static int TurKazanilan(Ilerleme p, int t) { int kaz = 0; for (int b = 0; b < KariyerVeri.BASAMAK; b++) if (p.Kazanildi(KariyerVeri.Global(t, b))) kaz++; return kaz; }
        static bool KupaVar(Ilerleme p, int t) { return t < KariyerVeri.Turlar.Length && KariyerVeri.Turlar[t].Var && p.Kazanildi(KariyerVeri.Global(t, KariyerVeri.BASAMAK - 1)); }

        Image KupaResim(int t, float px, bool var_)
        {
            var tx = K3Kupa(t);
            if (tx == null) { var ik = Ikon(Ikonlar.Kupa, px * .6f, var_ ? ALTIN : SOLUK); ik.AddToClassList("k3-kupa-yedek"); return ik; }
            var im = new Image { image = tx, scaleMode = ScaleMode.ScaleToFit, tintColor = var_ ? Color.white : KUPA_SILUET };
            im.style.width = px; im.style.height = px; im.AddToClassList("k3-kupa"); return im;
        }

        // Seçili turun bandı. Tur kilitliyse satır kilit nedenini yazar.
        VisualElement KariyerBant(int tr)
        {
            var p = Ayar.ilerleme; bool acik = p.TurAcik(tr); int kaz = TurKazanilan(p, tr);
            string etiket = L.T("Tur {0}/{1}", (tr + 1).ToString("00"), KariyerVeri.TUR.ToString("00"));
            string satir = !acik ? KilitNedeni(tr) : kaz >= KariyerVeri.BASAMAK ? L.T("Tamamlandı") : L.T("{0}/{1} maç kazanıldı", kaz, KariyerVeri.BASAMAK);
            var b = GorselBant(K3Tur(tr), etiket, L.T(TurAd(tr)), satir); b.AddToClassList("k3-bant--kariyer");
            bool var_ = KupaVar(p, tr);
            var kp = new VisualElement(); kp.AddToClassList("k3-bant-kupa"); kp.AddToClassList("dokunulur"); b.Add(kp);
            kp.Add(KupaResim(tr, Px(132, 110), var_));
            kp.AddManipulator(new Clickable(() => { Tik(); KupaVitrinAc(); }));
            Erisim.Etiket(kp, L.T("Kupa vitrini") + ", " + L.T(TurAd(tr)) + ", " + L.T(var_ ? "Kazanıldı" : "Kazanılmadı"), "dugme");
            return b;
        }

        VisualElement K3Program(int t, int sira)
        {
            var p = Ayar.ilerleme; var kap = new VisualElement(); kap.AddToClassList("k3-program");
            var bas = Yazi(L.T("Maç programı"), 16, "k3-program-bas"); Erisim.Etiket(bas, L.T("Maç programı"), "baslik"); kap.Add(bas);
            if (p.TurAcik(t) && !p.Acik(KariyerVeri.Global(t, KariyerVeri.BASAMAK - 1))) { var nl = Yazi(L.T("Bir maçı kazanınca sıradaki açılır."), 13, "soluk"); nl.AddToClassList("k3-prg-not"); kap.Add(nl); }
            for (int b = 0; b < KariyerVeri.BASAMAK; b++)
            {
                int g = KariyerVeri.Global(t, b); bool kaz = p.Kazanildi(g), acik = p.Acik(g), simdi = g == sira && acik && !kaz, final = b == KariyerVeri.BASAMAK - 1;
                var r = new VisualElement(); r.AddToClassList("k3-prg-satir");
                if (simdi) r.AddToClassList("k3-prg-satir--simdi"); if (!acik) r.AddToClassList("k3-prg-satir--kilit");
                var no = Yazi((b + 1).ToString("00"), 16, "k3-prg-no"); no.pickingMode = PickingMode.Ignore; r.Add(no);
                var st = KariyerVeri.Rakip(g); string yer = L.T(KariyerVeri.Al(g).yer), rakip = st.isim + " · " + L.T(st.ad);
                var yz = new VisualElement(); yz.AddToClassList("k3-prg-yazilar"); yz.pickingMode = PickingMode.Ignore; r.Add(yz);
                var yl = Yazi(yer, 16, "k3-prg-yer"); yl.pickingMode = PickingMode.Ignore; SozcukSigdir(yl); yz.Add(yl);
                var rl = Yazi(rakip, 13, "k3-prg-rakip"); rl.pickingMode = PickingMode.Ignore; SozcukSigdir(rl); yz.Add(rl);
                var sag = new VisualElement(); sag.AddToClassList("k3-prg-durum"); sag.pickingMode = PickingMode.Ignore; r.Add(sag);
                string durum;
                if (kaz) { var tk = Ikon(Ikonlar.Tik, 18, LIMON); sag.Add(tk); durum = L.T("Kazanıldı"); if (g == basAniDen && basAniA > basAniDen && !Ayar.reduce) BasamakBuyut(tk, .6f, 200); }   // az önce kazanılan durak: ✓ bir kez büyür
                else if (simdi) { sag.Add(Ikon(Ikonlar.Ileri, 12, LIMON)); sag.Add(Yazi(L.T("Şimdi"), 13, "k3-prg-simdi")); durum = L.T("Şimdi"); }
                else if (final) { sag.Add(Ikon(Ikonlar.Kupa, 18, acik ? ALTIN : SOLUK)); durum = L.T(acik ? "Açık" : "Kilitli"); }
                else if (!acik) { sag.Add(Ikon(Ikonlar.Kilit, 14, SOLUK)); durum = L.T("Kilitli"); }
                else { sag.Add(Ikon(Ikonlar.Ileri, 12, SOLUK)); durum = L.T("Açık"); }
                if (acik) { r.AddToClassList("dokunulur"); int gg = g; r.AddManipulator(new Clickable(() => { Tik(r); MacKartAc(gg); })); }
                Erisim.Etiket(r, (b + 1) + ", " + yer + ", " + st.isim + ", " + L.T(st.ad) + ", " + durum, acik ? "dugme" : "metin");
                kap.Add(r);
            }
            return kap;
        }

        public void KupaVitrinAc() { var once = gez.sekme; gez.Ac(Gezinti.KUPA); Uygula(once, true); }

        void KupaVitrinKur(VisualElement sayfaK)
        {
            SayfaBasi(sayfaK, "Kupa vitrini");
            var sv = Kaydirma(sayfaK); sv.AddToClassList("govde-kaydir"); var c = sv.contentContainer; c.AddToClassList("sekme-icerik");
            var p = Ayar.ilerleme; int kz = 0, top = 0, sira = -1;
            for (int t = 0; t < KariyerVeri.TUR; t++) { if (t >= KariyerVeri.Turlar.Length || !KariyerVeri.Turlar[t].Var) continue; top++; if (KupaVar(p, t)) kz++; else if (sira < 0) sira = t; }
            var oz = Yazi(L.T("{0}/{1} kazanıldı", kz, top), 14, "soluk"); oz.AddToClassList("k3-vitrin-ozet"); c.Add(oz);
            var iz = new VisualElement(); iz.AddToClassList("k3-vitrin"); c.Add(iz);
            for (int t = 0; t < KariyerVeri.TUR; t++)
            {
                if (t >= KariyerVeri.Turlar.Length || !KariyerVeri.Turlar[t].Var) continue;
                bool var_ = KupaVar(p, t), siradaki = t == sira;
                var h = new VisualElement(); h.AddToClassList("k3-vitrin-hucre"); h.AddToClassList("dokunulur"); if (var_) h.AddToClassList("k3-vitrin-hucre--var"); if (siradaki) h.AddToClassList("k3-vitrin-hucre--sira");
                var ks = new VisualElement(); ks.AddToClassList("k3-vitrin-kupa"); ks.pickingMode = PickingMode.Ignore; h.Add(ks);
                var im = KupaResim(t, Px(112, 96), var_); im.pickingMode = PickingMode.Ignore; ks.Add(im);
                if (!var_ && !siradaki && !p.TurAcik(t)) { var kl = Ikon(Ikonlar.Kilit, 16, YAZI); kl.AddToClassList("k3-vitrin-kilit"); kl.pickingMode = PickingMode.Ignore; ks.Add(kl); }
                var ad = Yazi(L.T(TurAd(t)), 14, "k3-vitrin-ad"); ad.pickingMode = PickingMode.Ignore; SozcukSigdir(ad); h.Add(ad);
                string d = L.T(var_ ? "Kazanıldı" : siradaki ? "Sıradaki" : p.TurAcik(t) ? "Açık" : "Kilitli");
                var dl = Yazi(d, 12, var_ ? "k3-vitrin-var" : "soluk"); dl.pickingMode = PickingMode.Ignore; h.Add(dl);
                int tt = t; h.AddManipulator(new Clickable(() => { Tik(); KariyerTurSec(tt); SekmeAc(Sekme.Kariyer); }));
                Erisim.Etiket(h, L.T(TurAd(t)) + ", " + L.T("Kupa") + ", " + d, "dugme");
                iz.Add(h);
            }
        }
    }
}
