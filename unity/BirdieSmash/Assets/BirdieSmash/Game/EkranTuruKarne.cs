// Ekran turu: rakip karnesi, rövanş, yakın kayıp ve arkadaş karnesi (2026-12-20, öneri belgesi #2, #5, #12). `ekran/kisa-karne-*` dalı →
// `-bskip karne`. Yalnız yeni yüzler:
//   · Maç başı rakip kartı: karne satırı ("Aranızda 1–4 · Son maç 19–21 · Baş rakip"); TR, EN, JA, TH ve EN Büyük yazı.
//   · Kariyerde yakın kayıp (9–11): "Çok yakındı", fark satırı, en çok kaçan vuruş ipucu, ana düğme "Rövanş", başlıkta baş rakip;
//     TR, EN, JA, DA ve EN Büyük yazı.
//   · Baş rakibe galibiyet (Hızlı maç): "Baş rakibini yendin."; TR, EN.
//   · Çevrimiçi › Arkadaşlar: sezon listesi ve satırdaki karne. Linux'ta Game Center yok: Online.TurArkadas örnek liste verir.
//     TR, EN, JA, TH, EN ×2 yazı. YaziTara/Cakisma her karede (UI Toolkit); IMGUI kartlarda Hud.SonucTani rapora.
// Örnek kayıtlar turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator KarneTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("karne: menü yok"); yield break; }
            string[] anah = { Ayar.KARNE, Ayar.KARNE_SON, Ayar.ARK_KARNE }; var eski = new Dictionary<string, string>();
            foreach (var k in anah) if (PlayerPrefs.HasKey(k)) eski[k] = PlayerPrefs.GetString(k);
            string d0 = Ayar.dil, y0 = Ayar.yazi, hr0 = Ayar.hizliRakip; bool km0 = Ayar.kariyerModu; var ilr0 = Ayar.ilerleme;
            Ayar.antrenman = true;
            var hv = KariyerVeri.HizliHavuz(Ayar.ilerleme); string sid = hv.Count > 0 ? hv[0] : "nova";   // seçilebilir ilk rakip (havuz dışı seçim rastgeleye düşer)

            // 1) maç başı rakip kartı (Hızlı maç, havuzun ilk rakibi): 1–4, son maç 19–21, baş rakip
            foreach (var dl in new[] { "tr", "en", "ja", "th", "en_buyuk" })
            {
                PlayerPrefs.SetString(Ayar.KARNE, sid + ":1:4;vex:2:1"); PlayerPrefs.SetString(Ayar.KARNE_SON, sid + ":19-21");
                Ayar.dil = dl == "en_buyuk" ? "en" : dl; Ayar.yazi = dl == "en_buyuk" ? "buyuk" : y0; Ayar.kariyerModu = false; Ayar.hizliRakip = sid;
                root.AnaMenu(); yield return Bekle(5); root.StartMatch(false, false, false); botAcik = false;
                // perde (yükleme ekranı) açılana kadar bekle, sonra kartın girişi (.22 sn) bitsin
                { float t1 = Time.realtimeSinceStartup; while (root.HudKatman != null && root.HudKatman.PerdeKapali && Time.realtimeSinceStartup - t1 < 15) yield return null; }
                yield return Bekle(3); root.rakipKartT = 1.5f;
                { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < .45f) yield return null; }
                yield return Cek("karne_kart_" + dl); rap.AppendLine("karne_kart_" + dl + " · " + (root.kartKarne ?? "SATIR YOK"));
            }
            Ayar.yazi = y0;

            // 2) kariyerde yakın kayıp: 9–11, drop 3 kez kaçtı, bu rakiple 0–2 (maçla 0–3: baş rakip)
            foreach (var dl in new[] { "tr", "en", "ja", "da", "en_buyuk" })
            {
                var q = new Ilerleme(); q.tur[0][0] = 7; Ayar.ilerleme = q; Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(0, 1);
                Ayar.dil = dl == "en_buyuk" ? "en" : dl; Ayar.yazi = dl == "en_buyuk" ? "buyuk" : y0;
                root.AnaMenu(); yield return Bekle(5); root.StartMatch(false, false, false); botAcik = false;
                string ka = Ayar.KarneAnahtar(root.match.stil); PlayerPrefs.SetString(Ayar.KARNE, ka + ":0:2"); PlayerPrefs.SetString(Ayar.KARNE_SON, ka + ":8-11");
                { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 4) yield return null; }   // rakip kartı kalksın
                var m = root.match; m.sc[0] = 9; m.sc[1] = 11; m.kacan["drop"] = 3; root.EkranBitir(false);
                { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 4.2f) yield return null; }
                yield return Cek("yakin_kayip_" + dl); rap.AppendLine("yakin_kayip_" + dl + " · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));
            }
            Ayar.yazi = y0; Ayar.ilerleme = ilr0; Ayar.kariyerSecim = -1;

            // 3) baş rakibe galibiyet (Hızlı maç, 1–4 → 2–4)
            foreach (var dl in new[] { "tr", "en" })
            {
                PlayerPrefs.SetString(Ayar.KARNE, sid + ":1:4"); Ayar.dil = dl; Ayar.kariyerModu = false; Ayar.hizliRakip = sid;
                root.AnaMenu(); yield return Bekle(5); root.StartMatch(false, false, false); botAcik = false;
                { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 4) yield return null; }
                var m = root.match; m.sc[0] = 11; m.sc[1] = 8; root.EkranBitir(true);
                { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 4.2f) yield return null; }
                yield return Cek("bas_rakip_yendin_" + dl); rap.AppendLine("bas_rakip_yendin_" + dl + " · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));
            }

            // 4) Çevrimiçi › Arkadaşlar: sezon listesi + satır karnesi (örnek Game Center listesi)
            root.AnaMenu(); yield return Bekle(5);
            Online.TurArkadas = new List<Online.Arkadas> { new Online.Arkadas { id = "G:1", ad = "Deniz" }, new Online.Arkadas { id = "G:2", ad = "Mehmet Can" }, new Online.Arkadas { id = "G:3", ad = "Selin" }, new Online.Arkadas { id = "G:4", ad = "Kerem" } };
            int sz = Sezon.No(System.DateTime.UtcNow); string ak = "";
            ak = RakipKarne.ArkYaz(ak, "G:9", "Yabanci", true, sz);   // arkadaş değil: sezon listesinde görünmemeli
            for (int i = 0; i < 3; i++) ak = RakipKarne.ArkYaz(ak, "G:1", "Deniz", i < 2, sz);
            for (int i = 0; i < 4; i++) ak = RakipKarne.ArkYaz(ak, "G:2", "Mehmet Can", i == 0, sz);
            ak = RakipKarne.ArkYaz(ak, "G:3", "Selin", true, sz - 1); ak = RakipKarne.ArkYaz(ak, "G:3", "Selin", false, sz - 1);   // yalnız geçen sezon: toplam
            PlayerPrefs.SetString(Ayar.ARK_KARNE, ak);
            foreach (var dl in new[] { "tr", "en", "ja", "th", "en_x2" })
            {
                Ayar.dil = dl == "en_x2" ? "en" : dl; Ayar.yaziTest = dl == "en_x2" ? 2 : 0; ui.Kirlet();
                ui.OnlineSekmeAc(2); ui.ArkadasAc(); ui.OnlineSekmeAc(2); yield return Bekle(25);
                yield return Cek("arkadas_karne_" + dl); rap.AppendLine("arkadas_karne_" + dl + " · sezon listesi " + Ayar.ArkSezon().Count + " kayıt");
                root.AnaMenu(); yield return Bekle(5);
            }
            Ayar.yaziTest = 0; Online.TurArkadas = null;

            foreach (var k in anah) { if (eski.ContainsKey(k)) PlayerPrefs.SetString(k, eski[k]); else PlayerPrefs.DeleteKey(k); }
            Ayar.dil = d0; Ayar.yazi = y0; Ayar.hizliRakip = hr0; Ayar.kariyerModu = km0; Ayar.ilerleme = ilr0; ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
