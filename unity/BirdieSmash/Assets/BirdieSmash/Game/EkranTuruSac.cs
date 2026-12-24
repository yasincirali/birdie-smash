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
            // DENEME (yalnız bu deneme dalı, PR'a girmez): Güçlü ve Uzun'da her saç beş açıdan (3/4 iki yan, yan, arka, yandan arka)
            foreach (var tip in new[] { "guclu", "uzun" })
            {
                ui.KarakterDene(Kozmetik.TIP, tip); yield return Bekle(15);
                foreach (var o in Kozmetik.Liste(Kozmetik.SAC))
                {
                    ui.KarakterDene(Kozmetik.SAC, o.id); yield return Bekle(12);
                    yield return SacKare("ts_" + tip + "_" + o.id + "_34a", 40); yield return SacKare("ts_" + tip + "_" + o.id + "_34b", -40); yield return SacKare("ts_" + tip + "_" + o.id + "_yan", 90);
                    yield return SacKare("ts_" + tip + "_" + o.id + "_arka", 180); yield return SacKare("ts_" + tip + "_" + o.id + "_yarka", 135);
                }
            }
            ui.KarakterDene(Kozmetik.TIP, null); yield return Bekle(10);
            foreach (var o in Kozmetik.Liste(Kozmetik.SAC))
            {
                ui.KarakterDene(Kozmetik.SAC, o.id); yield return Bekle(12);
                yield return SacKare("sac_" + o.id + "_on", 20); yield return SacKare("sac_" + o.id + "_yan", 90); yield return SacKare("sac_" + o.id + "_arka", 215);
                VaryantSatir("sac=" + o.id, root.vitrin.Fig, null, SacBekle(o), null, ref t);
            }
            // Şapkaların saça oturması (SapkaOturus): bütün şapkalar üç saçla; saça oturanlar ve boyna inenler öbür bedenlerde de.
            foreach (var id in new[] { "kisa", "kut_bob", "sprint" })
            {
                ui.KarakterDene(Kozmetik.SAC, id); foreach (var sp in Kozmetik.Liste(Kozmetik.SAPKA)) if (sp.id != "yok") { ui.KarakterDene(Kozmetik.SAPKA, sp.id); yield return Bekle(12); yield return SacKare("sac_sapka_" + sp.id + "_" + id, 20); }
            }
            ui.KarakterDene(Kozmetik.SAC, "kisa");
            foreach (var tip in new[] { "kadin", "guclu", "uzun" })
            {
                ui.KarakterDene(Kozmetik.TIP, tip); foreach (var sp in new[] { "kep", "kedi", "fes", "kaktus", "tac", "mantar", "kirmizi_baslik", "hayalet", "balkabagi", "kapson", "demir", "ayi" }) { ui.KarakterDene(Kozmetik.SAPKA, sp); yield return Bekle(12); yield return SacKare("sac_sapkatip_" + sp + "_" + tip, 20); }
            }
            ui.KarakterDene(Kozmetik.TIP, null);
            ui.KarakterDene(Kozmetik.SAPKA, null); yield return Bekle(6);
            string b0 = Ayar.gear.bant; Ayar.gear.bant = "ter"; Ayar.GearHesap(); root.GorunumDegisti(); yield return Bekle(10);
            foreach (var id in new[] { "kazima", "afro", "pompadur", "iki_orgu", "ruzgar", "geriye" }) { ui.KarakterDene(Kozmetik.SAC, id); yield return Bekle(12); yield return SacKare("sac_bant_" + id, 20); }
            Ayar.gear.bant = b0; Ayar.GearHesap(); ui.KarakterDene(Kozmetik.SAC, null); yield return Bekle(5); ui.SoyunmaSegment(0); yield return Bekle(5);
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
