// Deneme turu (23 Aralık): kariyerin 23. basamağında maçın ilk sayısı, servis şeridindeki görev satırı; en küçük iPhone'da en uzun dillerle.
using System.Collections;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator GorevBoy()
        {
            int th0 = Rakipler.Tohum, yw = Screen.width, yh = Screen.height; var p0 = Ayar.ilerleme; bool km = Ayar.kariyerModu; string m0 = Ayar.model, d0 = Ayar.dil;
            Ayar.model = "oyuncak"; root.ModelDegisti(); Rakipler.Tohum = 0; Ayar.kariyerModu = true; Ayar.kariyerSecim = -1; Guvenli.test = true;
            foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(402, 874, 62, 34) })
            {
                Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.sol = Guvenli.sag = 0; yield return Boyut((int)b.x, (int)b.y);
                foreach (var dl in b.x < 330 ? new[] { "en", "tr", "de", "da", "id", "ms", "th", "ja", "ko", "zh" } : new[] { "en", "de" })
                {
                    Ayar.dil = dl; var q = new Ilerleme(); for (int k = 0; k < 23; k++) q.Isle(k, true, false, 7, 5, 7); Ayar.ilerleme = q;
                    root.StartMatch(false, false, false); botAcik = false; root.GirisAtla(); yield return Bekle(60);
                    yield return Cek("gv_" + (int)b.x + "x" + (int)b.y + "_" + dl);
                }
            }
            Guvenli.test = false; Rakipler.Tohum = th0; Ayar.ilerleme = p0; Ayar.kariyerModu = km; Ayar.model = m0; Ayar.dil = d0; root.ModelDegisti(); yield return Boyut(yw, yh); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
