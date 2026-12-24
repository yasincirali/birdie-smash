// Dört maskotun boynu, kol ucu ve kolluğu (`ekran/kisa-kedi-*`, `-bskip kedi`). Yalnız deneme dalında.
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
        IEnumerator KediTuru()
        {
            var ui = root.ui; if (ui == null) yield break; var sb = new StringBuilder("=== kedi\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "kedi.txt"), sb.ToString()); yield return Cek("00_ilk_kare");
            Ayar.dil = "tr"; Ayar.antrenman = true; Ayar.saha = "salon"; root.SahaDegisti(); yield return Bekle(20);
            var gizli = new List<GameObject>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { pv.gameObject.SetActive(false); gizli.Add(pv.gameObject); }
            Vector3 on = new Vector3(0, .12f, 1f), cap = new Vector3(-.8f, .15f, .8f), yan = new Vector3(1f, .12f, .05f), arka = new Vector3(-.3f, .15f, -1f); var l = new List<string> { "kedi", "panda", "tavsan", "robot" }; var g = new List<PlayerView.Gorunum> { Y8Gor(), Y8Gor(), Y8Gor(), Y8Gor() };
            YuIsik(true); yield return Y8Tablo("a_bas", l, g, new[] { on, cap, yan, arka }, 1.7f, 1.5f, null, 0, false, false, sb); yield return Y8Tablo("a_boy", l, g, new[] { on, cap, yan, arka }, 3.1f, .95f); yield return Y8Tablo("a_sade", l, g, new[] { on, cap, yan, arka }, 1.7f, 1.5f, null, 0, false, true);
            foreach (var k in new[] { "smash|.45", "smash|.55", "jump|.5", "bh_low|.5", "bh_kill|.5", "bh_net|.5", "bh_arka_clear|.55", "run|.3" }) { var q = k.Split('|'); yield return Y8Tablo("b_" + q[0] + q[1].Replace(".", ""), l, g, new[] { on, yan, new Vector3(.6f, .15f, -.8f), arka }, 1.9f, 1.25f, q[0], float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture)); }
            foreach (var sr in new[] { "gezgin_pelerin", "ayi_pelerin", "sovalye_pelerin", "ruh_pelerin", "ejderha_kanat" }) { var gs = new List<PlayerView.Gorunum>(); foreach (var m in l) { var x = Y8Gor(); x.sirt = sr; gs.Add(x); } var ar = new Vector3(.6f, .15f, -.8f); yield return Y8Tablo("d_" + sr, l, gs, new[] { on, ar, arka }, 2.4f, 1.1f); yield return Y8Tablo("d_" + sr + "_smash", l, gs, new[] { on, ar, arka }, 2.4f, 1.2f, "smash", .5f); yield return Y8Tablo("d_" + sr + "_bh", l, gs, new[] { on, ar, arka }, 2.4f, 1.1f, "bh_low", .5f); }
            foreach (var d in Desen.SIRA) if (d != "duz") { var gd = new List<PlayerView.Gorunum>(); foreach (var m in l) { var x = Y8Gor(); x.desen = d; gd.Add(x); } yield return Y8Tablo("c_desen_" + d, l, gd, new[] { on, arka }, 2.4f, 1.0f); }
            YuIsik(false); foreach (var o in gizli) if (o != null) o.SetActive(true); yaz();
            foreach (var m in l) foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(420, 912, 68, 34), new Vector4(430, 932, 59, 34), new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20), new Vector4(1024, 1366, 24, 20) })
            {
                if (m != "kedi" && b.x != 320 && b.x != 402 && b.x != 1024) continue;
                Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.test = true; yield return Boyut((int)b.x, (int)b.y); string bk = m + "_" + (int)b.x + "x" + (int)b.y;
                Y8Giy(m, null, null, null, "duz"); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(35); yield return Cek("f_" + bk + "_dolap"); ui.SekmeAc(Sekme.Oyna); yield return Bekle(40); yield return Cek("f_" + bk + "_oyna"); if (b.x != 402 && (m != "kedi" || b.x != 320 && b.x != 1024)) { sb.AppendLine(bk + " bitti"); yaz(); continue; }
                foreach (var pl in new[] { null, "sovalye_pelerin" })
                {
                    if (pl != null && b.x != 402) continue; Y8Giy(m, null, null, pl, "duz");
                    GameRoot.TurTohum = 4242; Random.InitState(4242); SabitDt = 1f / 30; root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); for (int i = 0; i < 8; i++) { yield return Bekle(20); yield return Cek("g_" + bk + (pl != null ? "_pelerin" : "") + "_mac" + i); }
                    botAcik = false; SabitDt = 0; GameRoot.TurTohum = 0; root.AnaMenu(); yield return Bekle(5);
                } sb.AppendLine(bk + " bitti"); yaz();
            }
            Guvenli.test = false; sb.AppendLine("bitti"); yaz();
        }
    }
}
