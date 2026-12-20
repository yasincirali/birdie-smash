// Bekleme anları (2026-12-20, öneri belgesi #8; yasin "Hepsine başla"). "Rakip aranıyor… N sn" düz yazısı ve "yükleniyor…"
// satırları beklemeyi uzun gösteriyordu. İki parça, ikisi de var olan dilden:
//   · Tüy dönüşü (TuyDon): açılış ve perdedeki çizilmiş tüy topun 16 karelik eksen dönüşü (Resources/ui/tuy_don, Yukleyici.serit),
//     küçük boyda bir satırın başında. Sıralama, oda, arkadaş listesi ve mağaza fiyatı beklerken. Logo pozu (mantar sağ altta).
//   · Eşleşme kartı (EslesmeKart): dereceli aramada sen (portren, ligin) ve rakip yuvası. Yuvada rakip kartı karışır: renkler
//     sırayla yuvaya kayar (kart destesi gibi), içinde soru işaretli siluet. Gerçek bir rakibin yüzü gösterilmez (bilmediğimiz biri
//     için yüz uydurmak yalan olurdu); renkler kariyer tarzlarının renkleri. Sayaç ve "Uygulamayı açık tut." aynen altta.
// Hareket: yalnız translate/opacity/rotate, öğe başına tek zamanlayıcı, öğe panelden düşünce durur; çizim yalnız doku koordinatı
// (ayırma yok). Hareketi azaltta tüy durur (tek poz), kart karışmaz (sabit soru işareti). Parlama yok.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        const float TUY_DON_HIZ = 1.2f;   // rad/sn: açılıştakinin (2,4) yarısı; küçük boyda ve düşük menü kare hızında karıncalanmasın

        // Küçük dönen tüy top. Doku yoksa (eski kopya) boş kutu döner: yanındaki yazı yine okunur.
        VisualElement TuyDon(float boy)
        {
            var kab = new VisualElement(); kab.AddToClassList("tuy-don"); kab.pickingMode = PickingMode.Ignore;
            kab.style.width = boy; kab.style.height = boy; kab.style.flexShrink = 0;
            var tx = root != null && root.yukleyici != null ? root.yukleyici.serit : null; if (tx == null) return kab;
            var im = new Image { image = tx, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore };
            im.style.position = Position.Absolute; im.style.left = 0; im.style.top = 0; im.style.width = boy; im.style.height = boy;
            im.style.rotate = new Rotate(new Angle(179f, AngleUnit.Degree));   // karede mantar sol üstte (−135°): logo pozu 44°
            kab.Add(im); TuyKare(im, 0);
            if (Ayar.reduce) return kab;
            IVisualElementScheduledItem iz = null; float t0 = Time.realtimeSinceStartup;
            iz = im.schedule.Execute(() =>
            {
                if (im.panel == null) { iz.Pause(); return; }
                const float AXP = Mathf.PI * 2 / 16; float faz = (Time.realtimeSinceStartup - t0) * TUY_DON_HIZ;
                TuyKare(im, Mathf.FloorToInt(Mathf.Repeat(faz, AXP) / AXP * 16) % 16);
            }).Every(33);
            return kab;
        }
        static void TuyKare(Image im, int fi) { im.uv = new Rect((fi % 4) * .25f, 1 - (fi / 4 + 1) * .25f, .25f, .25f); }

        // "… yükleniyor" satırı: tüy + yazı (Bilgi ile aynı boy ve renk).
        VisualElement BeklemeSatir(string m)
        {
            var r = new VisualElement(); r.AddToClassList("bekleme-satir"); r.pickingMode = PickingMode.Ignore;
            r.Add(TuyDon(Mathf.Round(22 * Mathf.Min(K, 1.35f))));
            var y = Bilgi(m); y.style.flexShrink = 1; y.style.marginLeft = 8; r.Add(y);
            Erisim.Etiket(r, m, "metin"); return r;
        }

        // Dereceli arama kartı. Sayaç etiketi çağırana döner (UgsYenile yerinde günceller, kart yeniden kurulmaz).
        Label EslesmeKart(VisualElement kab)
        {
            var k = Kart("eslesme-kart"); k.style.marginTop = 10; kab.Add(k);
            var sat = new VisualElement(); sat.AddToClassList("eslesme-satir"); sat.pickingMode = PickingMode.Ignore; k.Add(sat);
            // sen
            var sen = new VisualElement(); sen.AddToClassList("eslesme-taraf"); sen.pickingMode = PickingMode.Ignore; sat.Add(sen);
            var av = new VisualElement(); av.AddToClassList("avatar"); av.AddToClassList("eslesme-yuva"); av.pickingMode = PickingMode.Ignore; av.style.backgroundColor = Kit.Hex(Ayar.FORMA); BenAvatar(av, 56); sen.Add(av);
            var sy = Yazi(L.T("Sen"), 14, "kalin"); sy.style.marginTop = 6; sen.Add(sy);
            var ly = Yazi(Derece.Kupa >= 0 ? Derece.Kupa + " " + L.T("kupa") : Derece.LigAdi, 12, "soluk"); ly.style.whiteSpace = WhiteSpace.Normal; ly.style.unityTextAlign = TextAnchor.MiddleCenter; sen.Add(ly);
            // VS
            var vs = Yazi("VS", 24, "eslesme-vs"); vs.pickingMode = PickingMode.Ignore; sat.Add(vs);
            // rakip yuvası
            var rk = new VisualElement(); rk.AddToClassList("eslesme-taraf"); rk.pickingMode = PickingMode.Ignore; sat.Add(rk);
            var yuva = new VisualElement(); yuva.AddToClassList("eslesme-yuva"); yuva.AddToClassList("eslesme-yuva--rakip"); yuva.pickingMode = PickingMode.Ignore; rk.Add(yuva);
            var kart = new VisualElement(); kart.AddToClassList("eslesme-kartcik"); kart.pickingMode = PickingMode.Ignore; yuva.Add(kart);
            kart.Add(Ikon(Ikonlar.SekmeKisi, 34, new Color(1, 1, 1, .9f)));
            var soru = Yazi("?", 18, "eslesme-soru"); soru.pickingMode = PickingMode.Ignore; kart.Add(soru);
            var ry = Yazi(L.T("Rakip"), 14, "kalin"); ry.style.marginTop = 6; rk.Add(ry);
            var py = Yazi(L.T("Puanına yakın biri"), 12, "soluk"); py.style.whiteSpace = WhiteSpace.Normal; py.style.unityTextAlign = TextAnchor.MiddleCenter; rk.Add(py);
            // sayaç
            var sc = Yazi(UgsSayacMetni(), 14, "kalin"); sc.style.whiteSpace = WhiteSpace.Normal; sc.style.marginTop = 10; sc.style.unityTextAlign = TextAnchor.MiddleCenter; k.Add(sc);
            Erisim.Etiket(sat, L.T("Sen") + ", " + L.T("Rakip") + ": " + L.T("Puanına yakın biri"), "metin");
            var renk = KarismaRenkleri(); kart.style.backgroundColor = renk[0];
            if (!Ayar.reduce)
            {
                int i = 0; IVisualElementScheduledItem iz = null;
                iz = kart.schedule.Execute(() =>
                {
                    if (kart.panel == null) { iz.Pause(); return; }
                    // yeni kart yuvada küçükten büyür: sınıf bir tik "alt"ta (anında), sonra geçişle yerine (USS .eslesme-kartcik)
                    i = (i + 1) % renk.Count; kart.AddToClassList("eslesme-kartcik--gir"); kart.style.backgroundColor = renk[i];
                    kart.schedule.Execute(() => kart.RemoveFromClassList("eslesme-kartcik--gir")).StartingIn(30);
                }).Every(420);
            }
            return sc;
        }
        static List<Color> karismaRenk;
        static List<Color> KarismaRenkleri()
        {
            if (karismaRenk != null) return karismaRenk; karismaRenk = new List<Color>();
            try { foreach (var st in KariyerVeri.Stil.Values) if (!string.IsNullOrEmpty(st.renk)) { var c = Kit.Hex(st.renk); if (!karismaRenk.Contains(c)) karismaRenk.Add(c); if (karismaRenk.Count >= 8) break; } } catch (System.Exception) { }
            if (karismaRenk.Count < 2) { karismaRenk.Clear(); foreach (var h in new[] { "#E8505B", "#3AA0FF", "#9B6BFF", "#2EB872", "#FF8A3D" }) karismaRenk.Add(Kit.Hex(h)); }
            return karismaRenk;
        }
    }
}
