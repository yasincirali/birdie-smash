// Ekran okuyucu (VoiceOver/TalkBack) için etiket kaydı (komple-oyun tasarımı §2.4, Ek A.3; 2026-10-26).
// Her etkileşimli öğe etiketini, rolünü ve durumunu burada taşır (ErisimBilgi, VisualElement.userData). Ağacı kuran ve işletim
// sistemine veren köprü: ErisimKopru.cs (2026-12-26). Roller: "dugme" | "sekme" | "kaydirici" | "baslik" | "resim" | "metin".
using UnityEngine;
using UnityEngine.UIElements;

namespace BirdieSmash.Game
{
    public class ErisimBilgi { public string etiket, rol, deger; public bool secili, pasif; }

    public static class Erisim
    {
        public struct Dugum { public string etiket, rol, deger; public bool secili, pasif; public Rect alan; public VisualElement oge; }

        public static void Etiket(VisualElement el, string etiket, string rol, bool secili = false, bool pasif = false, string deger = null)
        {
            if (el == null) return; el.userData = new ErisimBilgi { etiket = etiket, rol = rol, secili = secili, pasif = pasif, deger = deger };
        }
    }
}
