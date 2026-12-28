// Ekran turu: yumuşak iniş (2026-12-28, yasin "Evet, girsin"; Core/Ilerleme.InisBasla). `ekran/kisa-inis-*` → `-bskip inis`.
// Maç sonu kartının alt notu on üç boyda: ilk maç kazanıldı ve kaybedildi ("Rakip şimdilik yavaş…"), üçüncü galibiyet ("Rakip artık kendi
// hızında."). Dokuz dil 320×568'de. Rapor satırında alt not, kademe ve kartın tanısı (TAŞIYOR varsa). Kayıtlar turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator InisTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("inis: menü yok"); yield break; }
            string d0 = Ayar.dil, kr0 = PlayerPrefs.GetString(Ayar.KARNE, ""), ks0 = PlayerPrefs.GetString(Ayar.KARNE_SON, ""); bool km0 = Ayar.kariyerModu; var ilr0 = Ayar.ilerleme; int w0 = Ayar.wins, z0 = Ayar.zorluk, tuy0 = Ayar.gear.eko.tuy, xp0 = Ayar.gear.eko.xp, yw = Screen.width, yh = Screen.height;
            Ayar.antrenman = true; Ayar.zorluk = 1; Ayar.kariyerModu = true; ReklamHazirTest = false; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            var boylar = new[] {
                new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
                new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
                new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
                new Vector4(1024, 1366, 24, 20) };
            var isler = new List<KeyValuePair<Vector4, string[]>>(); int tasan = 0, kare = 0; string tasanlar = "";
            foreach (var b in boylar) foreach (var h in new[] { "ilk_kazandi", "ilk_kaybetti", "bitti" }) isler.Add(new KeyValuePair<Vector4, string[]>(b, new[] { h, "tr" }));
            foreach (var d in new[] { "en", "da", "id", "ms", "ja", "ko", "zh", "th" }) isler.Add(new KeyValuePair<Vector4, string[]>(boylar[0], new[] { "ilk_kazandi", d }));
            foreach (var j in isler)
            {
                var b = j.Key; string h = j.Value[0]; int bw = (int)b.x, bh = (int)b.y; Guvenli.ust = b.z; Guvenli.alt = b.w;
                if (Screen.width != bw || Screen.height != bh) { yield return Boyut(bw, bh); if (Screen.width != bw || Screen.height != bh) { rap.AppendLine("inis " + bw + "x" + bh + " pencere istenen boyda açılmadı"); continue; } }
                Ayar.dil = j.Value[1]; Ayar.wins = h == "bitti" ? 3 : 0; var q = new Ilerleme(); if (h == "bitti") { q.InisBasla(); q.YardimIsle(true); q.YardimIsle(true); } Ayar.ilerleme = q; Ayar.kariyerSecim = -1;
                Ayar.gear.eko.xp = 0; Ayar.gear.eko.tuy = 0; if (h == "bitti") for (int L_ = 1; L_ < 3; L_++) Ayar.gear.eko.xp += Gear.SvEsik(L_); PlayerPrefs.DeleteKey(Ayar.KARNE); PlayerPrefs.DeleteKey(Ayar.KARNE_SON);   // yeni oyuncu: ilk galibiyet seviye atlatır (en dolu kart)
                root.AnaMenu(); yield return Bekle(5); root.StartMatch(false, false, h != "bitti"); botAcik = false;
                { float t1 = Time.realtimeSinceStartup; while (root.HudKatman != null && root.HudKatman.PerdeKapali && Time.realtimeSinceStartup - t1 < 15) yield return null; }
                { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 3.5f) yield return null; }
                bool kaz = h != "ilk_kaybetti"; var m = root.match; m.sc[0] = kaz ? m.target : m.target - 3; m.sc[1] = kaz ? m.target - 3 : m.target; m.matchDone = true; root.EkranBitir(kaz);   // matchDone: galibiyet kartı gerçek düzeninde (oyuncu üstte)
                { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 5.5f) yield return null; }
                string ad = "inis_" + h + "_" + bw + "x" + bh + "_" + j.Value[1], tani = root.HudKatman != null ? root.HudKatman.SonucTani ?? "" : "hud yok"; yield return Cek(ad); kare++;
                if (tani.Contains("TAŞIYOR")) { tasan++; tasanlar += " " + ad; }
                rap.AppendLine(ad + " · yardım " + Ayar.ilerleme.Yardim + " · alt not: " + (root.bittiAltNot ?? "YOK") + " · " + tani);
            }
            // Zincir: tek kayıtla art arda altı maç (ilk maç + beş galibiyet). Yardım üçüncü galibiyette bitmeli, sonra bir daha gelmemeli.
            Guvenli.ust = 62; Guvenli.alt = 34; yield return Boyut(402, 874); Ayar.dil = "tr"; Ayar.wins = 0; Ayar.ilerleme = new Ilerleme(); Ayar.kariyerSecim = -1; string zincir = ""; bool dogru = true; int[] bekle = { IlkMac.YARDIM, 3, 2, 1, 0, 0 };
            for (int i = 0; i < 6; i++)
            {
                root.AnaMenu(); yield return Bekle(5); root.StartMatch(false, false, i == 0); botAcik = false; { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 3.5f) yield return null; }
                var m = root.match; int yd = m.yardim; float pay = m.kontrolPay; if (yd != bekle[i] || i > 0 && pay != (yd > 0 ? 0 : 1)) dogru = false;
                m.sc[0] = m.target; m.sc[1] = m.target - 3; m.matchDone = true; root.EkranBitir(true); { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 5.5f) yield return null; }
                yield return Cek("inis_zincir_" + (i + 1)); kare++;
                zincir += "\n  maç " + (i + 1) + ": yardım " + yd + " · rakibin ek gücü " + pay + " · rakip hızı " + m.stil.hiz.ToString("F3") + " · kart: " + (root.bittiAltNot ?? "-");
            }
            rap.AppendLine("yumuşak iniş zinciri · " + (dogru ? "DOĞRU: yardım üçüncü galibiyette bitti" : "YANLIŞ") + zincir);
            rap.AppendLine("yumuşak iniş özet · " + kare + " kare · " + tasan + " taşan" + tasanlar);
            PlayerPrefs.SetString(Ayar.KARNE, kr0); PlayerPrefs.SetString(Ayar.KARNE_SON, ks0); Ayar.dil = d0; Ayar.kariyerModu = km0; Ayar.ilerleme = ilr0; Ayar.wins = w0; Ayar.zorluk = z0; Ayar.gear.eko.tuy = tuy0; Ayar.gear.eko.xp = xp0; Ayar.kariyerSecim = -1; Guvenli.test = false;
            yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
