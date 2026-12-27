// Bekleme anları (2026-12-20, öneri belgesi #8; yasin "Hepsine başla"). "Rakip aranıyor… N sn" düz yazısı ve "yükleniyor…"
// satırları beklemeyi uzun gösteriyordu. İki parça, ikisi de var olan dilden:
//   · Tüy dönüşü (TuyDon): açılış ve perdedeki çizilmiş tüy topun 16 karelik eksen dönüşü (Resources/ui/tuy_don, Yukleyici.serit),
//     küçük boyda bir satırın başında. Sıralama, oda, arkadaş listesi ve mağaza fiyatı beklerken. Logo pozu (mantar sağ altta).
//   · Eşleşme kartı 2026-12-27'de Salon sahnesine taşındı (SalonEkran.cs: karanlık köşedeki rakip, süre halkası).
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
    }
}
