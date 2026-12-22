// Ekran turu: dolap saçları (2026-12-22, yasin: "İkisine de başla"). `ekran/kisa-sac-*` dalı → `-bskip sac`. Tam Dolap turu her
// saçı bir açıdan, saatlik turun sonunda çekiyordu; ten saçın içinden çıkıyor mu, bant ve şapka altında ne oluyor görünmüyordu.
// Kareler: sac_<id>_on / _yan / _arka (vitrin, sabit açı), sac_bant_<id>, sac_sapka_<şapka>_<id>, sac_sapkatip_<şapka>_<tip>, sac_mac_<tip> (maç içi yakın plan).
using System.Collections;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator SacTuru()
        {
            var ui = root.ui; if (ui == null || Ayar.gear == null) yield break;
            Ayar.model = "oyuncak"; Ayar.KOZ[Kozmetik.TIP] = "atlet"; Ayar.KOZ[Kozmetik.SAC] = "kisa"; Ayar.KOZ[Kozmetik.SAPKA] = "yok"; root.GorunumDegisti(); root.ModelDegisti();
            root.AnaMenu(); yield return Bekle(10); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20);
            VaryantTaban t = null; ui.KarakterAc(UiKok.KAR_SAC); yield return Bekle(30);
            ui.KarakterDene(Kozmetik.SAC, "kisa");
            foreach (var tip in new[] { "atlet", "kadin", "guclu", "uzun" })
            {
                ui.KarakterDene(Kozmetik.TIP, tip); foreach (var sp in new[] { "kep", "kedi", "fes", "kaktus", "tac", "mantar", "kirmizi_baslik", "hayalet", "balkabagi", "kapson", "demir", "ayi" }) { ui.KarakterDene(Kozmetik.SAPKA, sp); yield return Bekle(12); yield return SacKare("sac_sapkatip_" + sp + "_" + tip, 20); }
            }
            yield break;
        }
        IEnumerator SacTuruKalan()
        {
            var ui = root.ui; VaryantTaban t = null; yield return null;
            foreach (var c in new[] { new[] { "atlet", "afro" }, new[] { "kadin", "iki_orgu" }, new[] { "guclu", "pompadur" }, new[] { "uzun", "kazima" } })
            {
                Ayar.KOZ[Kozmetik.TIP] = c[0]; Ayar.KOZ[Kozmetik.SAC] = c[1]; root.StartMatch(false, false, false); botAcik = false; yield return Bekle(45);
                yield return Yakin("sac_mac_" + c[0], root.match.me, true);
                t = null; VaryantSatir("maç tip=" + c[0] + " sac=" + c[1], Ben(), PlayerView.ModelYolu("oyuncak", c[0]), SacBekle(Kozmetik.Bul(Kozmetik.SAC, c[1])), null, ref t);
            }
        }
        IEnumerator SacKare(string ad, float aci) { root.vitrin.a = aci; root.vitrin.v = 0; yield return Bekle(5); root.vitrin.a = aci; root.vitrin.v = 0; yield return Bekle(1); yield return Cek(ad); }
    }
}
