// Ekran turu: menü hazır noktaları, yüzen sekme çubuğu, soketli Oyna ve bekleme anları (2026-12-20, öneri belgesi #3, #8, #10).
// `ekran/kisa-menu-*` dalı → `-bskip menu`. Aynı tur main'de de koşar (önce kareleri): yalnız herkese açık API kullanır.
//   · Örnek durum: bir set tamam ve ödülü bekliyor, görülmemiş bir sezon rozeti, dağıtılmamış gelişim puanı, Tüy'ü yeten
//     yükseltme, Dolap'ta yeni açılmış eşya. Günlük hediye CI'da hep ilk aşamada (kayıt boş).
//   · Üç iPhone boyu (375×667, 390×845, 430×932) × beş sekme TR; 390'da EN, JA, TH, DA ve EN ×2 yazı; 320×568'de TR ve JA.
//   · Bekleme: dereceli arama (üç kare, kartın karışması), hareketi azaltta tek kare, oda kuruluyor.
// Her karede YaziTara + Cakisma (Cek). Örnek durum kaydedilmez: ekonomi, ilerleme ve kayıtlar turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator MenuNoktaTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("menu: menü yok"); yield break; }
            var g = Ayar.gear; var acik0 = new HashSet<string>(g.eko.acik); int tuy0 = g.eko.tuy, xp0 = g.eko.xp; var p0 = Ayar.ilerleme; string d0 = Ayar.dil;
            var gel0 = Ayar.gelisim != null ? (int[])Ayar.gelisim.Clone() : null;
            int rozGor0 = PlayerPrefs.GetInt("tuytop_rozet_gorulen", -1), dolGor0 = PlayerPrefs.GetInt("tuytop_dolap_gorulen_sv", -1);
            Ayar.antrenman = true;
            // örnek durum
            var p = new Ilerleme(); p.Ad = "Yasin"; for (int i = 0; i < 12; i++) p.MacSay(3); Ayar.ilerleme = p;
            foreach (var kat in Koleksiyon.SAYILAN) foreach (var o in Kozmetik.Liste(kat)) if (o.koleksiyon == "kort") g.eko.acik.Add(kat + ":" + o.id);
            Koleksiyon.RozetEkle(g, 0, 2);
            g.eko.xp = 2600; g.eko.tuy = 4000; if (Ayar.gelisim != null) for (int i = 0; i < Ayar.gelisim.Length; i++) Ayar.gelisim[i] = 0;
            PlayerPrefs.SetInt("tuytop_rozet_gorulen", 0); PlayerPrefs.SetInt("tuytop_dolap_gorulen_sv", 1);
            rap.AppendLine("menu örnek: sv " + g.Seviye() + ", gelişim boş " + Ayar.GelisimBos + ", set bekleyen " + Koleksiyon.Bekleyen(g) + ", rozet " + Koleksiyon.Rozetler(g).Count + ", yükseltme " + root.YukseltAlinir(g.Seviye()));
            ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20);

            int yw = Screen.width, yh = Screen.height;
            // 2026-12-23 (yasin: "tüm boyutlardaki telefonlarda düzgün gözükmeli her değişikliği o açıdan da değerlendirip çıkmalıyız"):
            // en küçük iPhone'dan Pro Max'e ve iPad'e kadar, her boy kendi güvenli alanıyla (üst/alt pt; Guvenli.test). Her karede
            // UiKok.TasmaDenetimi (taşma, kesik, sözcük bölünmesi, üst üste yazı, sekme çubuğu çakışması, dokunma alanı) rapora
            // yazılır; sonda "menü boyları özet". Eski üç boy (375x667, 390x845, 430x932) aynı adla kalır, karşılaştırma için.
            var boylar = new[] {
                new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
                new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
                new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
                new Vector4(1024, 1366, 24, 20) };
            var sekmeler = new[] { Sekme.Oyna, Sekme.Kariyer, Sekme.Soyunma, Sekme.Atolye, Sekme.Profil };
            // yalnız deneme dalı: bütün boylar desenli formayla (kırmızı kazak, Yasin'in seçimi)
            string dsn0 = Ayar.GORUNUM["desen"], rnk0 = Ayar.gear.renk; Ayar.GORUNUM["desen"] = "kazak"; Ayar.gear.renk = "kirmizi"; RekabetBasamak(1); Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti(); ui.Kirlet(); yield return Bekle(40);
            Ayar.dil = "tr"; int mbKare = 0, mbSorun = 0, mbBoy = 0; var mbSorunlu = new System.Text.StringBuilder();
            foreach (var b in boylar)
            {
                int bw = (int)b.x, bh = (int)b.y; Guvenli.test = true; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.sol = 0; Guvenli.sag = 0;
                yield return Boyut(bw, bh); string bk = bw + "x" + bh;
                if (Screen.width != bw || Screen.height != bh) { rap.AppendLine("menü boyu " + bk + ": pencere istenen boyda açılmadı, atlandı"); continue; }
                mbBoy++; int bs = 0;
                foreach (var s in sekmeler)
                {
                    string ad = "mn_" + s.ToString().ToLowerInvariant() + "_" + bk; yield return SekmeKare(ad, ui, s);
                    int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n)); mbKare++; mbSorun += n; bs += n;
                }
                ui.SekmeAc(Sekme.Soyunma); yield return Bekle(12); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(12); ui.DolapTam(true, false); yield return Bekle(20);
                foreach (var ud in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsSortMode.None)) if (ud.rootVisualElement != null) UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.ScrollView>(ud.rootVisualElement).ForEach(sv => sv.scrollOffset = new Vector2(sv.scrollOffset.x, 190));
                yield return Bekle(12); yield return Cek("mn_desen_" + bk); { int n; rap.AppendLine(ui.TasmaDenetimi("mn_desen_" + bk, out n)); mbKare++; mbSorun += n; bs += n; }
                foreach (var ud in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsSortMode.None)) if (ud.rootVisualElement != null) UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.ScrollView>(ud.rootVisualElement).ForEach(sv => sv.scrollOffset = new Vector2(sv.scrollOffset.x, 430));
                yield return Bekle(12); yield return Cek("mn_desen2_" + bk);
                ui.DolapTam(false, false); yield return Bekle(4); root.AnaMenu(); yield return Bekle(4);
                ui.SekmeAc(Sekme.Profil); yield return Bekle(10); ui.ProfilKaydir("koleksiyon-kart"); yield return Bekle(12); yield return Cek("mn_profil_kol_" + bk);
                { int n; rap.AppendLine(ui.TasmaDenetimi("mn_profil_kol_" + bk, out n)); mbKare++; mbSorun += n; bs += n; }
                if (bs > 0) mbSorunlu.Append(" " + bk + ":" + bs);
                ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
            }
            yield return Boyut(390, 845);
            foreach (var dl in new[] { "en", "ja", "th", "da", "zh", "ko", "id", "ms" })
            {
                Ayar.dil = dl; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(12); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(12); ui.DolapTam(true, false); yield return Bekle(20);
                foreach (var ud in FindObjectsByType<UnityEngine.UIElements.UIDocument>(FindObjectsSortMode.None)) if (ud.rootVisualElement != null) UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.ScrollView>(ud.rootVisualElement).ForEach(sv => sv.scrollOffset = new Vector2(sv.scrollOffset.x, 430));
                yield return Bekle(12); yield return Cek("mn_desen2_" + dl);
                ui.DolapTam(false, false); yield return Bekle(4); root.AnaMenu(); yield return Bekle(4);
            }
            Ayar.dil = "tr"; ui.Kirlet();
            Ayar.GORUNUM["desen"] = dsn0; Ayar.gear.renk = rnk0; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti(); ui.Kirlet();
            Guvenli.test = false;
            rap.AppendLine("menü boyları özet · " + mbBoy + " boy · " + mbKare + " kare · " + mbSorun + " sorun" + (mbSorun > 0 ? " ·" + mbSorunlu : ""));
            yield return Boyut(390, 845);
            foreach (var dl in new[] { "en", "ja", "th", "da" })
            {
                Ayar.dil = dl; ui.Kirlet();
                yield return SekmeKare("mn_oyna_" + dl, ui, Sekme.Oyna); yield return SekmeKare("mn_atolye_" + dl, ui, Sekme.Atolye); yield return SekmeKare("mn_soyunma_" + dl, ui, Sekme.Soyunma);
            }
            Ayar.dil = "en"; Ayar.yaziTest = 2; ui.Kirlet(); yield return SekmeKare("mn_oyna_x2_en", ui, Sekme.Oyna); yield return SekmeKare("mn_profil_x2_en", ui, Sekme.Profil); Ayar.yaziTest = 0;
            yield return Boyut(320, 568);
            Ayar.dil = "tr"; ui.Kirlet(); yield return SekmeKare("mn_oyna_320", ui, Sekme.Oyna); yield return SekmeKare("mn_atolye_320", ui, Sekme.Atolye);
            Ayar.dil = "ja"; ui.Kirlet(); yield return SekmeKare("mn_atolye_320_ja", ui, Sekme.Atolye);
            yield return Boyut(390, 845);

            // bekleme anları
            Ayar.dil = "tr"; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
            UgsEsles.hal = UgsEsles.Hal.Araniyor; UgsEsles.saniye = 7; UgsEsles.surum++;
            ui.OnlineSekmeAc(0); ui.ArkadasAc(); yield return Bekle(30);
            for (int i = 0; i < 3; i++) { yield return Cek("mn_eslesme_" + i); float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < .23f) yield return null; }
            { bool r0 = Ayar.reduce; Ayar.reduce = true; ui.Kirlet(); ui.OnlineSekmeAc(0); yield return Bekle(20); yield return Cek("mn_eslesme_azalt"); Ayar.reduce = r0; }
            Ayar.dil = "en"; ui.Kirlet(); ui.OnlineSekmeAc(0); yield return Bekle(20); yield return Cek("mn_eslesme_en");
            Ayar.dil = "tr"; UgsEsles.hal = UgsEsles.Hal.Yok; UgsEsles.surum++;
            UgsAg.hal = UgsAg.Hal.Kuruyor; UgsAg.surum++; ui.OnlineSekmeAc(1); yield return Bekle(20); yield return Cek("mn_oda_kuruluyor");
            UgsAg.hal = UgsAg.Hal.Yok; UgsAg.surum++;
            ui.Geri(); yield return Bekle(10);

            // geri yükle
            g.eko.acik.Clear(); foreach (var x in acik0) g.eko.acik.Add(x); g.eko.tuy = tuy0; g.eko.xp = xp0; Ayar.ilerleme = p0; Ayar.dil = d0;
            if (gel0 != null && Ayar.gelisim != null) for (int i = 0; i < gel0.Length && i < Ayar.gelisim.Length; i++) Ayar.gelisim[i] = gel0[i];
            if (rozGor0 < 0) PlayerPrefs.DeleteKey("tuytop_rozet_gorulen"); else PlayerPrefs.SetInt("tuytop_rozet_gorulen", rozGor0);
            if (dolGor0 < 0) PlayerPrefs.DeleteKey("tuytop_dolap_gorulen_sv"); else PlayerPrefs.SetInt("tuytop_dolap_gorulen_sv", dolGor0);
            yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        IEnumerator SekmeKare(string ad, UiKok ui, Sekme s)
        {
            if (s != Sekme.Oyna) ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(s); yield return Bekle(24);   // sekme genişliği geçişi (,24 sn) otursun
            { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < .45f) yield return null; }
            yield return Cek(ad); rap.AppendLine(ad + " · gösterge " + ui.GostergeTani);
        }
    }
}
