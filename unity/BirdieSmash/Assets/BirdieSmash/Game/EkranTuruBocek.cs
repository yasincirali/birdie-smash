// Hamamböceğinin kanat kılıfı pelerinin altında (2026-12-24, `ekran/kisa-bocek-*`, `-bskip bocek`): altı pelerin, iki renk, önce ve sonra; peleringsiz duruş, Dolap, Oyna ve maç. Yalnız deneme dalında.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static bool Kisa2 = true;
        IEnumerator BocekTuru()
        {
            var ui = root.ui; if (ui == null) yield break; var sb = new StringBuilder("=== bocek\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "bocek.txt"), sb.ToString()); yield return Cek("00_ilk_kare");
            Ayar.dil = "tr"; Ayar.antrenman = true; Ayar.saha = "salon"; root.SahaDegisti(); yield return Bekle(20);
            var gizli = new List<GameObject>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { pv.gameObject.SetActive(false); gizli.Add(pv.gameObject); }
            string[] P = { "gezgin_pelerin", "ayi_pelerin", "sovalye_pelerin", "yildiz_pelerin", "golge_pelerin", "ruh_pelerin" }; Vector3 on = new Vector3(.25f, .12f, 1f), yan = new Vector3(1f, .12f, .05f), arka = new Vector3(-.3f, .3f, -1f), arka2 = new Vector3(.7f, .3f, -1f);
            foreach (var g in gizli) if (g != null) g.SetActive(true);
            foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(402, 874, 62, 34), new Vector4(1024, 1366, 24, 20) })
            {
                Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.test = true; yield return Boyut((int)b.x, (int)b.y); string bk = (int)b.x + "x" + (int)b.y;
                foreach (var kisi in new[] { "hamambocegi|yildiz_pelerin", "gercekci|golge_pelerin", "panda|ruh_pelerin" }) foreach (var hal in new[] { "once", "sonra" })
                {
                    SirtAg.KabukKapali = hal == "once"; Ayar.model = "tavsan"; root.GorunumDegisti(); root.ModelDegisti(); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(3); ui.SekmeAc(Sekme.Oyna); yield return Bekle(2); var q = kisi.Split('|'); Ayar.model = q[0]; Ayar.KOZ[Kozmetik.SAPKA] = "yok"; Ayar.KOZ[Kozmetik.YUZ] = "yok"; Ayar.KOZ[Kozmetik.SIRT] = q[1]; root.GorunumDegisti(); root.ModelDegisti(); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(15); ui.KarakterAc(UiKok.KAR_AYK); yield return Bekle(20);
                    ui.KarakterAc(UiKok.KAR_SIRT); int k0 = 0; foreach (int k in new[] { 1, 2, 4, 8, 14, 30 }) { yield return Bekle(k - k0); k0 = k; yield return Cek("h_" + bk + "_" + q[0] + "_" + hal + "_" + k.ToString("00")); }
                    ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
                }
                SirtAg.KabukKapali = false; sb.AppendLine(bk + " savrulma bitti"); yaz();
            }
            Guvenli.test = false; sb.AppendLine("bitti"); yaz(); if (Kisa2) yield break;
            YuIsik(true);
            foreach (var b in new[] { "hamambocegi", "hamambocegi_erkek" })
            {
                System.Func<List<string>> M = () => { var l = new List<string>(); foreach (var p in P) l.Add(b); return l; }; System.Func<List<PlayerView.Gorunum>> l2 = () => { var l = new List<PlayerView.Gorunum>(); foreach (var p in P) { var g = Y8Gor(); g.sirt = p; l.Add(g); } return l; };
                foreach (var hal in new[] { "once", "sonra" })
                {
                    SirtAg.KabukKapali = hal == "once";
                    yield return Y8Tablo("a_" + b + "_durus_" + hal, M(), l2(), new[] { arka, yan, on }, 3.4f, 1.1f, null, 0, false, false, hal == "sonra" ? sb : null);
                    foreach (var k in new[] { "smash|.4", "smash|.55", "jump|.5", "bh_arka_clear|.55", "bh_arka_smash|.4", "clear|.45", "lunge|.5", "run|.3" }) { var q = k.Split('|'); yield return Y8Tablo("b_" + b + "_" + q[0] + q[1].Substring(1) + "_" + hal, M(), l2(), new[] { arka, arka2, yan }, 3.4f, 1.1f, q[0], float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture)); }
                }
                SirtAg.KabukKapali = false; yaz();
                // pelerinsiz ve katı eşyalı: kılıf yerinde durur
                var e = new[] { "yok", "ejderha_kanat", "jetpack", "kaplumbaga" }; var me = new List<string>(); var ge = new List<PlayerView.Gorunum>(); foreach (var s in e) { me.Add(b); var g = Y8Gor(); if (s != "yok") g.sirt = s; ge.Add(g); }
                yield return Y8Tablo("c_" + b + "_pelerinsiz", me, ge, new[] { arka, yan, on }, 3.4f, 1.1f, null, 0, false, false, sb); yield return Y8Tablo("c_" + b + "_goz_kapali", M(), l2(), new[] { on }, 2.2f, 1.4f, null, 0, true); yaz();
            }
            YuIsik(false); foreach (var g in gizli) if (g != null) g.SetActive(true); int hep = 0;
            foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(420, 912, 68, 34), new Vector4(430, 932, 59, 34), new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20), new Vector4(1024, 1366, 24, 20) })
            {
                Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.test = true; yield return Boyut((int)b.x, (int)b.y); string bk = (int)b.x + "x" + (int)b.y;
                Ayar.model = "hamambocegi"; Ayar.KOZ[Kozmetik.SAPKA] = "yok"; Ayar.KOZ[Kozmetik.YUZ] = "yok"; Ayar.KOZ[Kozmetik.SIRT] = "yildiz_pelerin"; root.GorunumDegisti(); root.ModelDegisti(); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(15); ui.KarakterAc(UiKok.KAR_SIRT); yield return Bekle(35);
                string ad = "f_" + bk + "_dolap"; yield return Cek(ad); int n; string r = ui.TasmaDenetimi(ad, out n); hep += n; ui.SekmeAc(Sekme.Oyna); yield return Bekle(40); yield return Cek("f_" + bk + "_oyna");
                if (b.x == 320 || b.x == 440 || b.x == 1024) foreach (var p in new[] { "yildiz_pelerin", "yok" }) { Ayar.KOZ[Kozmetik.SIRT] = p; root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); for (int i = 0; i < 4; i++) { yield return Bekle(30); yield return Cek("g_" + bk + "_" + p + "_mac" + i); } botAcik = false; root.AnaMenu(); yield return Bekle(5); }
                sb.AppendLine(bk + " bitti"); yaz();
            }
            Guvenli.test = false; sb.AppendLine("taşma toplam " + hep); sb.AppendLine("bitti"); yaz();
        }
    }
}
