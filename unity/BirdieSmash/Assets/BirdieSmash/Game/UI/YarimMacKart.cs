// Yarım maç kartı (2027-01-01, yasin IMG_2147: "Bunu daha güzel bir buton ve layout ile gösterelim, buton ekranın simetrisini bozuyor").
// Önce: tam genişlik sarı "Maça devam et", altında tam genişlik mavi yeni maç düğmesi; mavi düğme kartlara yapışıyordu, adı da maçı
// sildiğini söylemiyordu. Şimdi büyük düğmenin yerinde tek kart: skor tabelası sahnenin aynası (sen solda, rakip sağda, tire tam
// ortada), altında eşit iki düğme. Bırakınca yeni maç başlamaz; sayfa bekleyen maç yokkenki hâline, "Maça başla"ya döner.
// Onay (§7.7) aynı kartın içinde, aynı boyda: tabelanın yerini soru, düğmelerin yerini "Vazgeç" ve "Maçı bırak" alır, sayfa yerinden
// oynamaz ve yeniden kurulmaz. Yanlış silmeye karşı: "Maçı bırak"a iki kez basan parmak ikincide "Vazgeç"e denk gelir; silen düğme
// "Devam et"in yerinde olduğu için ilk 0,4 sn basılmaz ve sarı değildir.
// Kartta tabelanın boyu sorunun boyundan kısa kalamaz (büyük yazı, uzun dil): en az boy sorudan ölçülür, geçişte zıplama olmaz.
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        public static float yarimOnayBekle = .4f;   // ekran turu uzatır
        VisualElement YarimKart(VisualElement k)
        {
            var kart = new VisualElement(); kart.AddToClassList("yarim-kart");
            string modAd = root.BekleyenMod, etiket = L.T("Yarım kalan maç") + (modAd != null ? " · " + L.T(modAd) : ""); var st = root.BekleyenRakip; string rakip = st != null ? st.isim : L.T("Rakip");
            int ben = root.BekleyenSayi(0), o = root.BekleyenSayi(1);

            var ustK = new VisualElement(); ustK.AddToClassList("yarim-ust"); ustK.pickingMode = PickingMode.Ignore; kart.Add(ustK);
            var tabela = new VisualElement(); tabela.AddToClassList("yarim-tabela"); tabela.pickingMode = PickingMode.Ignore; ustK.Add(tabela);
            var et = Yazi(etiket, 13, "yarim-etiket"); SatirSigdir(et); tabela.Add(et);
            var satir = new VisualElement(); satir.AddToClassList("yarim-skor"); satir.pickingMode = PickingMode.Ignore; tabela.Add(satir);
            satir.Add(YarimTaraf(L.T("Sen"), ben, true)); var tire = Yazi("–", 34, "yarim-sayi"); tire.AddToClassList("yarim-tire"); satir.Add(tire); satir.Add(YarimTaraf(rakip, o, false));
            Erisim.Etiket(tabela, etiket + ", " + L.T("Sen") + " " + ben + ", " + rakip + " " + o, "metin");

            var soruK = new VisualElement(); soruK.AddToClassList("yarim-soru-kap"); soruK.pickingMode = PickingMode.Ignore; ustK.Add(soruK);
            var soru = Yazi(L.T("Yarım maç ({0}) silinir.", root.BekleyenSkor), 17, "yarim-soru"); soruK.Add(soru);
            soru.RegisterCallback<GeometryChangedEvent>(e => { float h = Mathf.Ceil(soru.layout.height); if (h > ustK.layout.height + .5f && !(Mathf.Abs(ustK.style.minHeight.value.value - h) < 1f)) ustK.style.minHeight = h; });

            var dg = new VisualElement(); dg.AddToClassList("yarim-dugmeler"); dg.pickingMode = PickingMode.Ignore; kart.Add(dg);
            float acilis = 0; System.Action<bool> onay = null; VisualElement devam = null;
            var birak = YarimDugme(L.T("Maçı bırak"), () => onay(true), null); dg.Add(birak);
            devam = YarimDugme(L.T("Devam et"), () => { PerdeKaynakYaz(devam); root.MacaDon(); }, "dugme--birincil"); dg.Add(devam);
            Erisim.Etiket(devam, L.T("Maça devam et"), "dugme");
            var vazgec = YarimDugme(L.T("Vazgeç"), () => onay(false), null); dg.Add(vazgec);
            var sil = YarimDugme(L.T("Maçı bırak"), () =>
            {
                if (Time.realtimeSinceStartup - acilis < yarimOnayBekle) return;
                root.YarimBirak(); k.schedule.Execute(() => { OynaKur(k); AfisGuncelle(true); IsaretGuncelle(); });
            }, null); dg.Add(sil);
            onay = ac =>
            {
                if (ac) { acilis = Time.realtimeSinceStartup; if (dg.layout.height > 1) dg.style.minHeight = dg.layout.height; if (kart.layout.height > 1) kart.style.minHeight = kart.layout.height; }
                tabela.style.visibility = ac ? Visibility.Hidden : Visibility.Visible; soruK.style.visibility = ac ? Visibility.Visible : Visibility.Hidden;
                birak.style.display = devam.style.display = ac ? DisplayStyle.None : DisplayStyle.Flex; vazgec.style.display = sil.style.display = ac ? DisplayStyle.Flex : DisplayStyle.None;
            };
            onay(false); yarimOnay = onay; return kart;
        }
        // Tabelanın bir yanı: ad dışta, sayı tireye bitişik. İki yan eşit genişler, tire adların boyundan bağımsız tam ortada kalır.
        VisualElement YarimTaraf(string ad, int sayi, bool sol)
        {
            var t = new VisualElement(); t.AddToClassList("yarim-taraf"); if (!sol) t.AddToClassList("yarim-taraf--sag"); t.pickingMode = PickingMode.Ignore;
            var a = Yazi(ad, 17, "yarim-ad"); var s = Yazi(sayi.ToString(), 34, "yarim-sayi"); s.AddToClassList(sol ? "yarim-sayi--sen" : "yarim-sayi--rakip");
            if (sol) { t.Add(a); t.Add(s); } else { t.Add(s); t.Add(a); } return t;
        }
        // Kartın düğmesi: ortak düğme bileşeni, yazı ortada ve tek satır (sığmazsa küçülür). Birincilin oku ve çizgileri yarım genişlikte yazıyı
        // ortadan kaydırıyordu, USS gizler.
        VisualElement YarimDugme(string t, System.Action a, string cls)
        {
            var d = Dugme(t, a, cls, null, 17); var l = d.Q<Label>(null, "dugme-yazi"); if (l != null) SatirSigdir(l, .7f); return d;
        }
        System.Action<bool> yarimOnay; public void TaniYarimOnay(bool ac) { if (yarimOnay != null) yarimOnay(ac); }   // ekran turu: onay adımı
    }
}
