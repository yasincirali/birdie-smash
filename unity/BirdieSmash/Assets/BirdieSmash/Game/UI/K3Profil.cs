// Konsept 03 faz 5 (2026-12-22, yasin: menüler konsept görsellerinin havasında; konsept 04 "Oyuncu ve ayarlar"):
//   · Profil'de "Kariyerim" listesi: Kupa vitrini, Rakip Defteri, Çevrimiçi lig, Tüy dükkânı ve Ayarlar; her satır küçük görsel
//     (yasin'in çizimlerinden kırpım ya da oyunun simgesi) + ad + tek satır + ›. Sayfaya yeni veri eklemez, var olan yerlere yol.
//   · Ayarlar'da grup başlıkları küçük BÜYÜK harf (konsept "SES VE HİS"), anahtarlar açıkken limon (USS).
using System;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        Label GrupK3(string t) { var l = Yazi(Buyuk(t), 12, "grup"); l.AddToClassList("grup--k3"); Erisim.Etiket(l, t, "baslik"); return l; }

        VisualElement K3Satir(Texture2D resim, Texture2D simge, string ad, string alt, Action a)
        {
            var d = new VisualElement(); d.AddToClassList("k3-liste-satir"); d.AddToClassList("dokunulur");
            var kp = new VisualElement(); kp.AddToClassList("k3-liste-resim"); kp.pickingMode = PickingMode.Ignore; d.Add(kp);
            if (resim != null) { var im = new Image { image = resim, scaleMode = ScaleMode.ScaleAndCrop }; im.pickingMode = PickingMode.Ignore; im.AddToClassList("tam"); kp.Add(im); }
            else if (simge != null) kp.Add(Ikon(simge, 22, Color.white));
            var yz = new VisualElement(); yz.AddToClassList("k3-liste-yazilar"); yz.pickingMode = PickingMode.Ignore; d.Add(yz);
            yz.Add(Yazi(ad, 16, "k3-liste-ad")); if (!string.IsNullOrEmpty(alt)) yz.Add(Yazi(alt, 12, "k3-liste-alt"));
            d.Add(Ikon(Ikonlar.Ileri, 12, SOLUK));
            d.AddManipulator(new Clickable(() => { Tik(d); a(); }));
            Erisim.Etiket(d, ad + (string.IsNullOrEmpty(alt) ? "" : ", " + alt), "dugme");
            return d;
        }

        VisualElement ProfilKariyerim()
        {
            var k = new VisualElement(); k.AddToClassList("k3-kariyerim");
            k.Add(Yazi(L.T("Kariyerim"), 16, "k3-program-bas"));
            var p = Ayar.ilerleme; int kz = 0, top = 0; for (int t = 0; t < KariyerVeri.TUR; t++) { if (t >= KariyerVeri.Turlar.Length || !KariyerVeri.Turlar[t].Var) continue; top++; if (KupaVar(p, t)) kz++; }
            k.Add(K3Satir(K3Kupa(7) ?? K3Kupa(0), Ikonlar.Kupa, L.T("Kupa vitrini"), L.T("{0}/{1} kazanıldı", kz, top), KupaVitrinAc));
            int n = KariyerVeri.HizliHavuz(p).Count;
            k.Add(K3Satir(K3Gorsel("k3_arena"), Ikonlar.Kisi, L.T("Rakip Defteri"), L.T("Oyun tarzlarını tanı") + " · " + n + "/" + KariyerVeri.StilSira.Length, DefterAc));
            if (Online.Bayrak) k.Add(K3Satir(null, Ikonlar.Arkadas, L.T("Çevrimiçi"), Derece.LigAdi, () => HareketOnce(ArkadasAc)));
            k.Add(K3Satir(null, Ikonlar.Tuy, L.T("Tüy dükkânı"), L.T("Cüzdanında {0} Tüy", UiKok.Sayi(Ayar.gear.eko.tuy)), DukkanAc));
            k.Add(K3Satir(null, Ikonlar.Disli, L.T("Ayarlar"), null, AyarlarAc));
            return k;
        }
    }
}
