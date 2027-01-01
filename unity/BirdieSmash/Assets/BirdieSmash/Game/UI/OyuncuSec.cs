// İlk maçtan sonra "Oyuncunu seç" (2026-10-31, Ar-Ge "Usta modu ve Dolap" K1; yasin "ilerle ve devam et"). Araştırma
// (karakter_olusturma.md): kısa oturumlu spor oyunlarında oyuncu ilk dakikada editöre sokulmaz (Tennis Clash, Badminton
// League hazır karakterle başlatır); kimlik bağı ilk maçtan SONRA, tek ekranda, hazır seçeneklerle kurulur. Kurallar:
//   · Bir kez: ilk maçtan menüye dönüşte, görünüş hâlâ varsayılansa ve Oyuncak 3B seçiliyse (beden ve saç yalnız orada).
//     Görünüşünü değiştirmiş eski oyuncuya hiç çıkmaz. Kayıt tuytop_oyuncu_sec ("1" = gösterildi).
//   · Dolap'ın üstünde alt sayfa: vitrin üstte kalır, karta dokunmak oyuncuyu canlı değiştirir. Altı kart yalnız ücretsiz,
//     Sv 1'de açık parçalardan: kilitli öğe, fiyat, Tüy yok (ilk dakikada "satın al" görmesin).
//   · Rastgele (yine yalnız açık parçalar), "Bununla oyna" (kalır, Oyna'ya döner). "Atla" düğmesi 2026-12-01'de kalktı (aşağıda).
//     Tutamakla aşağı çekip kapatmak seçili kartı bırakır (her şey Dolap'ta yine değişir, geri dönüşsüz bir şey yok).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        const string OYUNCU_SEC_ANAHTAR = "tuytop_oyuncu_sec";
        // ad, tip, saç biçimi, saç rengi, ten, forma, grip, kordaj, ayakkabı rengi (hepsi Sv 1, ücretsiz; veri/karakter.json, gear.json)
        static readonly string[][] HAZIR = {
            new[] { "Şimşek", "atlet", "kisa", "siyah", "t2", "mavi", "siyah", "beyaz", "beyaz" },
            new[] { "Rüzgâr", "kadin", "atkuyrugu", "kahve", "t1", "mor", "beyaz", "limon", "beyaz" },
            new[] { "Güneş", "atlet", "yan", "sari", "t4", "fistik", "turuncu", "beyaz", "siyah" },
            new[] { "Yıldız", "kadin", "yan", "siyah", "t5", "beyaz", "mor", "pembe", "beyaz" },
            new[] { "Kartal", "atlet", "atkuyrugu", "kahve", "t3", "beyaz", "mavi", "limon", "siyah" },
            new[] { "Fırtına", "kadin", "kisa", "sari", "t6", "mavi", "kirmizi", "beyaz", "dogal" },
        };
        Dictionary<string, object> oyuncuSecOnce; int oyuncuSecSecili = -1;
        readonly List<VisualElement> hazirKart = new List<VisualElement>();

        // MenuyeDon'dan: gösterilmeli mi (bir kez, varsayılan görünüşte, Oyuncak 3B'de).
        bool OyuncuSecGerekli()
        {
            if (OdulAnlariKapali || PlayerPrefs.GetString(OYUNCU_SEC_ANAHTAR, "") == "1" || !Ayar.VaryantGorunur || root.match == null || root.match.ogr != null) return false;
            foreach (var k in Kozmetik.KAT) if (Ayar.KOZ[k] != Kozmetik.Varsayilan(k)) return false;
            foreach (var k in new[] { "ten", "sac", "ayakkabi" }) if (Ayar.GORUNUM[k] != "dogal") return false;
            return Ayar.gear.renk == "mavi";
        }
        public void OyuncuSecAc()
        {
            PlayerPrefs.SetString(OYUNCU_SEC_ANAHTAR, "1"); Ayar.KaydetSonra();
            oyuncuSecOnce = KombinSimdi(); oyuncuSecSecili = -1;
            var once = gez.sekme; gez.SekmeSec(Sekme.Soyunma); karAlt = KarGecerli(KAR_TIP); gez.Ac(Gezinti.SEC); Uygula(once, true);
        }
        void HazirUygula(string[] h)
        {
            var gr = Ayar.gear;
            if (Kozmetik.Sahip(gr, Kozmetik.TIP, h[1])) Ayar.KOZ[Kozmetik.TIP] = h[1];
            if (Kozmetik.Sahip(gr, Kozmetik.SAC, h[2])) Ayar.KOZ[Kozmetik.SAC] = h[2];
            Ayar.KOZ[Kozmetik.SAPKA] = Kozmetik.Varsayilan(Kozmetik.SAPKA); Ayar.KOZ[Kozmetik.YUZ] = Kozmetik.Varsayilan(Kozmetik.YUZ); Ayar.KOZ[Kozmetik.SIRT] = Kozmetik.Varsayilan(Kozmetik.SIRT); Ayar.KOZ[Kozmetik.KOL] = Kozmetik.Varsayilan(Kozmetik.KOL); Ayar.KOZ[Kozmetik.BEL] = Kozmetik.Varsayilan(Kozmetik.BEL); Ayar.KOZ[Kozmetik.AYAK] = Kozmetik.Varsayilan(Kozmetik.AYAK); Ayar.KOZ[Kozmetik.BIYIK] = Kozmetik.Varsayilan(Kozmetik.BIYIK);
            Ayar.GORUNUM["sac"] = h[3]; Ayar.GORUNUM["ten"] = h[4]; Ayar.GORUNUM["ayakkabi"] = h[8];
            if (gr.RenkAcik(h[5], Ayar.sampiyon)) gr.renk = h[5];
            Ayar.RGOR["grip"] = h[6]; Ayar.RGOR["tel"] = h[7];
            Ayar.GearHesap(); Ayar.KaydetSonra(); root.vitrin.Yenile(); kirli[(int)Sekme.Profil] = true;
        }
        void OyuncuSecKur()
        {
            var c = AltSayfaKur(L.T("Oyuncunu seç"));
            c.Add(Yazi(L.T("Birini seç, üstte hemen gör. Her şeyi sonra Dolap'ta değiştirebilirsin."), 14, "etiket"));   // 2026-12-02 (fikir 12:06 #4, §10.3): 13/15 → 14/16
            var iz = Satir("izgara"); iz.AddToClassList("hazir-izgara"); c.Add(iz); hazirKart.Clear();
            for (int i = 0; i < HAZIR.Length; i++)
            {
                int ii = i; var h = HAZIR[i]; bool on = oyuncuSecSecili == i;
                var k = Kart("hazir-kart"); k.AddToClassList("dugme"); if (on) k.AddToClassList("secili");
                var ust = Satir("rakip-satir"); ust.pickingMode = PickingMode.Ignore; k.Add(ust);
                { var ik = Ikon(Ikonlar.Tik, 14, TURUNCU); ik.AddToClassList("hareket-tik"); ik.style.marginRight = Dar ? 0 : 4; ust.Add(ik); }   // 2026-12-02 inceleme (fikir 12:06 #3): display açıp kapamak seçimde adı 18 pt sağa itiyordu; ✓ yerini hep tutar.
                // 2026-12-05 inceleme (fikir 17:09 #1): KOYU ✓ mavi kartta ≈2,1:1 görünmüyordu ve tek karede atlıyordu; kontrol seçimiyle (#248)
                // aynı kalıp: TURUNCU ✓, görünürlük .secili sınıfından (uss .hazir-kart.secili .hareket-tik), satır içi stil yazımı yok.
                var adY = Yazi(L.T(h[0]), 16, "kalin"); SozcukSigdir(adY); ust.Add(adY);   // 2027-01-01 (r1526, 320 pt: "Şimşe/k", "Rüzgâ/r"): ad harf ortasından bölünmez (dar kart payı USS .dar .hazir-kart)
                // Üç renk noktası (forma, ten, saç) + yazıyla beden/saç: kart yalnız renkle ayırt edilmez.
                var nk = Satir("rakip-satir"); nk.pickingMode = PickingMode.Ignore; k.Add(nk);
                GearModel fm; if (Gear.RENK.TryGetValue(h[5], out fm) && fm.renk != null) nk.Add(Nokta(fm.renk));
                var tn = Karakter.Oge("ten", h[4]); if (tn != null && tn.renk != null) nk.Add(Nokta(tn.renk));
                var sc = Karakter.Oge("sac", h[3]); if (sc != null && sc.renk != null) nk.Add(Nokta(sc.renk));
                string alt = L.T(Kozmetik.Oge(Kozmetik.TIP, h[1]).ad) + " · " + L.T(Kozmetik.Oge(Kozmetik.SAC, h[2]).ad);
                var altY = Yazi(alt, 12, "ipucu"); altY.AddToClassList("hazir-alt"); k.Add(altY);
                k.AddManipulator(new Clickable(() => { HazirSecGoster(ii); HazirUygula(HAZIR[ii]); root.vitrin.Oturt(); Tik(); }));
                Erisim.Etiket(k, L.T(h[0]) + ", " + alt, "dugme", on); iz.Add(k); hazirKart.Add(k);
            }
            // r100: alt sayfa vitrini fazla örtüyordu; Rastgele tek satırda (büyük yazıda alt alta, USS).
            var ds = Satir("arali"); ds.AddToClassList("hazir-dugmeler"); c.Add(ds);
            var rd = Dugme(L.T("Rastgele"), () => { HazirSecGoster(RastgeleHazir()); HazirUygula(HAZIR[oyuncuSecSecili]); root.vitrin.Oturt(); Tik(); }, null, null, 15); rd.AddToClassList("hazir-dugme"); ds.Add(rd);
            // 2026-11-20 inceleme (fikir 12:06 #5): "Atla" seçilen görünümü sessizce geri alıyordu, kart seçilince gizleniyordu.
            // 2026-12-01 inceleme (fikir 12:06 #1): seçimden önce de "Bununla oyna" ile aynı sonucu veriyordu (görünüş hâlâ eskisi),
            // ilk maçtan sonraki ilk menü anında aynı işi yapan iki çıkış vardı. Düğme kalktı; tek çıkış "Bununla oyna". Tutamakla
            // kapatma aynı kalır. OyuncuSecAtla yalnız ekran turu için durur.
            AltEylem(Sesli(Dugme(L.T("Bununla oyna"), () => { root.sfx.Yukselt(); OyuncuSecKapat(); SecimAni(); }, "dugme--birincil", null, 19), SES_AL));
        }
        // EkranTuru için: bir kartı seç / Atla.
        public void OyuncuSecHazir(int i) { HazirSecGoster(i); HazirUygula(HAZIR[i]); }   // oturma dönüşü yok: kare sabit açıda alınsın
        // 2026-11-23 inceleme (fikir 22:06 #4): "Rastgele" seçili kartı da çekebiliyordu (1/6 ölü dokunuş); seçili varsa dışarıda.
        int RastgeleHazir()
        {
            int n = HAZIR.Length; return oyuncuSecSecili < 0 ? Random.Range(0, n) : (oyuncuSecSecili + 1 + Random.Range(0, n - 1)) % n;
        }
        // Kart dokunuşu (2026-11-15 inceleme, fikir 22:05 #4): alt sayfa (altı kart + düğmeler) her dokunuşta baştan kuruluyor ve
        // senkron kayıt yapılıyordu; ekran oyuncunun İLK maçından hemen sonra, ilk izlenim anı. Artık yalnız eski kartın seçili
        // sınıfı/✓'i kalkar, yenisine eklenir (erişim bilgisi de); kayıt ertelenir (Ayar.KaydetSonra). Figür (vitrin) aynı.
        void HazirSecGoster(int i)
        {
            for (int j = 0; j < hazirKart.Count; j++)
            {
                bool on = j == i; var k = hazirKart[j]; if (on) k.AddToClassList("secili"); else k.RemoveFromClassList("secili");
                var b = k.userData as ErisimBilgi; if (b != null) b.secili = on;
            }
            oyuncuSecSecili = i;
        }
        // Kimlik anı (2026-11-20 inceleme, fikir 12:06 #4): "Bununla oyna"da figür durağandı. Kapanış Oyna sekmesine döner; orada
        // görünen figür VS afişindeki (vitrin Soyunma dışında kapalı), o yüzden afişin kendi sevinci (oyuncuya dokununca oynayan
        // aynı yol, süre PlayerView.SevincSure) bir kez oynar. Yeni ayırma yok. Hareketi azaltta yok (Yukselt sesi kalır).
        void SecimAni()
        {
            if (Ayar.reduce || oyuncuSecSecili < 0 || root.afis == null || !root.afis.Acik) return;
            root.afis.Sevinc();
        }
        public void OyuncuSecAtla() { if (oyuncuSecOnce != null) KombinGiy(oyuncuSecOnce); OyuncuSecKapat(); }
        VisualElement Nokta(string hex) { var n = new VisualElement(); n.AddToClassList("renk-nokta"); n.style.backgroundColor = Kit.Hex(hex); n.pickingMode = PickingMode.Ignore; return n; }
        void OyuncuSecKapat() { var once = gez.sekme; gez.AltKapat(); gez.SekmeSec(Sekme.Oyna); Uygula(once, true); Kirlet(); }
    }
}
