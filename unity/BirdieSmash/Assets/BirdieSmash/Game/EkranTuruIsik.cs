// Ekran turu: kort dolgu ışığı (2026-12-23, GameRoot.DOLGU). `ekran/kisa-isik-*` dalı → `-bskip isik`.
// Üç kortta (kariyer basamakları, sabit tohum) dolgu kapalı / .3 / .45 / .6: maç karesi, rakip ve oyuncu yakın planı; sonra dolgu açık ve
// kapalıyken kare süresi (sırayla üçer kez, aynı sahne).
using System.Collections;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator IsikTuru()
        {
            int th0 = Rakipler.Tohum; var p0 = Ayar.ilerleme; bool km = Ayar.kariyerModu; string m0 = Ayar.model, tn0 = Ayar.GORUNUM["ten"]; float d0 = GameRoot.DOLGU; var tek = new WaitForEndOfFrame();
            Ayar.model = "oyuncak"; root.ModelDegisti(); Rakipler.Tohum = 0; Ayar.kariyerModu = true; Ayar.kariyerSecim = -1;
            foreach (int g in new[] { 0, 3, 14, 23 })
            {
                var q = new Ilerleme(); for (int i = 0; i < g; i++) q.Isle(i, true, false, 7, 5, 7); Ayar.ilerleme = q; Ayar.GORUNUM["ten"] = g == 14 ? "t1" : g == 23 ? "t6" : "t3"; root.GorunumDegisti();
                root.StartMatch(false, false, false); botAcik = false; root.GirisAtla(); yield return Bekle(60); rap.AppendLine("isik basamak " + g + " rakip " + Match.KariyerRakip(g).isim);
                foreach (float d in new[] { 0, .3f, .45f, .6f })
                {
                    GameRoot.DOLGU = d; yield return Bekle(3); string ad = "isik_" + g + "_" + Mathf.RoundToInt(d * 100).ToString("D2");
                    yield return Cek(ad); yield return Yakin(ad + "_rakip", root.match.op, false); yield return Yakin(ad + "_sen", root.match.me, true);
                }
                if (g != 0) continue;
                for (int tur = 0; tur < 3; tur++) foreach (float d in new[] { 0, .45f })
                {
                    GameRoot.DOLGU = d; yield return Bekle(5); yield return tek; float t0 = Time.realtimeSinceStartup; for (int i = 0; i < 60; i++) yield return tek;
                    rap.AppendLine("isik kare · dolgu " + d.ToString("F2") + " · " + ((Time.realtimeSinceStartup - t0) / 60 * 1000).ToString("F1") + " ms (CI yazılım çizimi)");
                }
            }
            GameRoot.DOLGU = d0; Rakipler.Tohum = th0; Ayar.ilerleme = p0; Ayar.kariyerModu = km; Ayar.model = m0; Ayar.GORUNUM["ten"] = tn0; root.ModelDegisti(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
