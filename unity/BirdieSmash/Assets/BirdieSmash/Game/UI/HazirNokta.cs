// "Hazır" noktaları (2026-12-20, öneri belgesi #3; yasin "Hepsine başla"). Geri dönen oyuncu ilk bakışta seni bekleyen şeyi görsün:
// alt çubukta ilgili sekmenin simgesinde sade nokta, sayfanın içinde ilgili kutucuğun köşesinde aynı nokta. Kural (§8, §10):
//   · Sekmede yalnız alınabilecek ödül (2026-12-26 tasarım şartnamesi: nokta iki üç sekmede birden yanınca "buraya bak" demiyordu).
//     Harcanmamış puan, yeni eşya, yeni rozet ve alınabilir yükseltme sekmeyi yakmaz; kendi kartında durur. Teklif, reklam ya da
//     "kaçırma" dili yok; sayı, "YENİ" yazısı, titreşen nokta yok. Ödül alınınca söner.
//   · Hepsi aynı nokta (.sekme-nokta / .hazir-nokta: 8 pt, beyaz halkalı). Ekran okuyucu sekmede neyin beklediğini duyar
//     (ErisimBilgi.deger), yalnız renge kalmaz.
// Yerleşik kaynaklar (sekme → olay): Oyna = bugünkü bedava günlük hediye (reklamlı ikinci hediye teklif olduğu için sayılmaz);
// Profil = alınmamış set ödülü; görev sandığı kendi dosyasından kaydolur. Kariyer, Atölye ve Dolap'ta nokta yok.
// Kanca (öteki işler için: ustalık kademesi, rakip karnesi, görev sandığı…): UiKok.HazirKaydet("kimlik", Sekme.Profil,
// () => koşul, "Ekran okuyucu cümlesi") bir kez (aynı kimlik yerini alır); durum değişince UiKok.HazirYenile(); sayfa içinde
// kutucuğa UiKok.HazirNoktaEkle(kutucuk, koşul). Koşul sekme değişiminde ve menüye dönüşte okunur (karede değil): ucuz olmalı.
// Oyna'da yarım maç işareti (iki çubuk) varken nokta gizlenir: aynı köşe, işaret önceliklidir (üst üste binme yok).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        class HazirKaynak { public string kimlik, erisim; public Sekme sekme; public Func<bool> bekliyor; }
        static readonly List<HazirKaynak> hazirKaynak = new List<HazirKaynak>();
        static UiKok sonKok;
        static bool yerlesikKuruldu;

        // Kanca: sekmede bekleyen bir şey kaydeder. erisim: ekran okuyucunun sekmede duyacağı kısa cümle, Türkçe anahtar (okunurken L.T;
        // dokuz dil sözlüğüne eklenmeli).
        public static void HazirKaydet(string kimlik, Sekme sekme, Func<bool> bekliyor, string erisim)
        {
            if (string.IsNullOrEmpty(kimlik) || bekliyor == null) return;
            for (int i = 0; i < hazirKaynak.Count; i++) if (hazirKaynak[i].kimlik == kimlik) { hazirKaynak.RemoveAt(i); break; }
            hazirKaynak.Add(new HazirKaynak { kimlik = kimlik, sekme = sekme, bekliyor = bekliyor, erisim = erisim });
        }
        public static void HazirSil(string kimlik) { hazirKaynak.RemoveAll(k => k.kimlik == kimlik); }
        // Durum değişti (ödül alındı, yeni rozet geldi): sekme noktaları yeniden okunur.
        public static void HazirYenile() { if (sonKok != null && sonKok.kuruldu) sonKok.IsaretGuncelle(); }
        // Sayfa içi nokta: kutucuğun sağ üst köşesi. Kutucuk yeniden kurulduğunda yeniden çağrılır (sayfalar zaten yeniden kurulur).
        public static VisualElement HazirNoktaEkle(VisualElement hedef, bool goster)
        {
            if (hedef == null) return null; var n = hedef.Q<VisualElement>(null, "hazir-nokta");
            if (n == null) { n = new VisualElement(); n.AddToClassList("hazir-nokta"); n.pickingMode = PickingMode.Ignore; hedef.Add(n); }
            n.style.display = goster ? DisplayStyle.Flex : DisplayStyle.None; return n;
        }

        // Sekmede bekleyen var mı; varsa ekran okuyucu cümleleri listeye eklenir (liste null olabilir).
        bool HazirVar(Sekme s, List<string> erisim)
        {
            bool v = false;
            foreach (var k in hazirKaynak)
            {
                if (k.sekme != s) continue; bool b = false;
                try { b = k.bekliyor(); } catch (Exception e) { Debug.LogWarning("Birdie Smash: hazır noktası " + k.kimlik + " okunamadı: " + e.Message); }
                if (!b) continue; v = true; if (erisim != null && !string.IsNullOrEmpty(k.erisim)) erisim.Add(k.erisim);
            }
            return v;
        }

        void HazirYerlesik()
        {
            sonKok = this; if (yerlesikKuruldu) return; yerlesikKuruldu = true;
            HazirKaydet("gunluk_hediye", Sekme.Oyna, () => sonKok != null && sonKok.root != null && !sonKok.root.bekleyen && OdulluReklam.HediyeAsama(GameRoot.RekDurum(), GameRoot.RekGun()) == 0, "Günlük hediye hazır");
            HazirKaydet("set_odulu", Sekme.Profil, () => Ayar.gear != null && Koleksiyon.Bekleyen(Ayar.gear) > 0, "Alınacak set ödülü var");
        }
    }
}
