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
            var boylar = new[] { new Vector2Int(375, 667), new Vector2Int(390, 845), new Vector2Int(430, 932) };
            var sekmeler = new[] { Sekme.Oyna, Sekme.Kariyer, Sekme.Soyunma, Sekme.Atolye, Sekme.Profil };
            Ayar.dil = "tr";
            foreach (var b in boylar)
            {
                yield return Boyut(b.x, b.y); string bk = b.x + "x" + b.y;
                foreach (var s in sekmeler) yield return SekmeKare("mn_" + s.ToString().ToLowerInvariant() + "_" + bk, ui, s);
                ui.SekmeAc(Sekme.Profil); yield return Bekle(10); ui.ProfilKaydir("koleksiyon-kart"); yield return Bekle(12); yield return Cek("mn_profil_kol_" + bk);
                ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
            }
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
