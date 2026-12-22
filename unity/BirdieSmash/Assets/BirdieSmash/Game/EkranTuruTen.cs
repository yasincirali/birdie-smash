// Ekran turu: ten tonları (2026-12-22, gri ten düzeltmesi: PlayerView.TenIsik). `ekran/kisa-ten-*` dalı → `-bskip ten`.
// Kareler: ten_<tip>_<ton> (Dolap vitrini, dört beden × yedi ton, sabit açı), ten_kort_<basamak>_sen / _rakip (kariyerin ilk altı
// rakibi, maç içi yakın plan; sen sırayla altı ton). Rapor: her karede boyanan ton (TenTani).
using System.Collections;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator TenTuru()
        {
            var ui = root.ui; if (ui == null || Ayar.gear == null) yield break; string tn0 = Ayar.GORUNUM["ten"], tp0 = Ayar.KOZ[Kozmetik.TIP]; var p0 = Ayar.ilerleme; bool km = Ayar.kariyerModu;
            Ayar.model = "oyuncak"; root.ModelDegisti(); root.AnaMenu(); yield return Bekle(10); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_TEN); yield return Bekle(30);
            foreach (var tip in new[] { "atlet", "kadin", "guclu", "uzun" })
            {
                Ayar.KOZ[Kozmetik.TIP] = tip;
                foreach (var o in Karakter.Gorunum("ten"))
                {
                    Ayar.GORUNUM["ten"] = o.id; root.GorunumDegisti(); root.vitrin.Yenile(); yield return Bekle(12); root.vitrin.a = 20; root.vitrin.v = 0; yield return Bekle(3); yield return Cek("ten_" + tip + "_" + o.id);
                    rap.AppendLine("ten " + tip + " " + o.id + " · " + PlayerView.TenTani);
                }
            }
            ui.SoyunmaSegment(0); Ayar.KOZ[Kozmetik.TIP] = "atlet"; Ayar.kariyerModu = true;
            for (int g = 0; g < 6; g++)
            {
                var p = new Ilerleme(); for (int i = 0; i < g; i++) p.Isle(i, true, false, 7, 5, 7); Ayar.ilerleme = p; Ayar.kariyerSecim = -1; Ayar.GORUNUM["ten"] = "t" + (g + 1); root.GorunumDegisti();
                root.StartMatch(false, false, false); botAcik = false; root.GirisAtla(); yield return Bekle(45);
                rap.AppendLine("ten kort " + g + " · rakip " + Match.KariyerRakip(p.Siradaki()).isim); yield return Yakin("ten_kort_" + g + "_sen", root.match.me, true); yield return Yakin("ten_kort_" + g + "_rakip", root.match.op, false);
            }
            Ayar.GORUNUM["ten"] = tn0; Ayar.KOZ[Kozmetik.TIP] = tp0; Ayar.ilerleme = p0; Ayar.kariyerModu = km; root.AnaMenu(); yield return Bekle(5);
        }
    }
}
