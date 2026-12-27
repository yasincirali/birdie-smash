// Yalnız deneme dalı: eski Çevrimiçi sayfasının "önce" videosu (gerçek zaman damgalı kareler). Ana sürüme girmez.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator SalonOnce()
        {
            var ui = root.ui; for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Ayar.model = "oyuncak"; root.ModelDegisti(); Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = 124; Guvenli.alt = 68; Ayar.gear.eko.xp = 0; for (int s = 1; s < 12; s++) Ayar.gear.eko.xp += Gear.SvEsik(s);
            Derece.Ben.kupa = 912; Derece.Ben.mac = 23; Derece.Ben.enYuksekLig = Lig.LigNo(912); yield return Boyut(804, 1748); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); ui.OnlineSekmeAc(0); ui.ArkadasAc(); yield return Bekle(30);
            float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 2.6f) yield return OnceKare("a", t0);
            UgsEsles.hal = UgsEsles.Hal.Araniyor; UgsEsles.saniye = 0; UgsEsles.surum++; yield return Bekle(4); t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 3.4f) { int sn = (int)(Time.realtimeSinceStartup - t0); if (sn != UgsEsles.saniye) { UgsEsles.saniye = sn; UgsEsles.surum++; } yield return OnceKare("b", t0); }
            // eşleşme bulununca eski akış: perde ve maç
            t0 = Time.realtimeSinceStartup; bool kuruldu = false; root.HudKatman.Perde(() => { UgsEsles.hal = UgsEsles.Hal.Yok; UgsEsles.surum++; root.StartMatch(false, false, false); kuruldu = true; });
            while (Time.realtimeSinceStartup - t0 < 6f) yield return OnceKare("c", t0); rap.AppendLine("salon önce · kuruldu " + kuruldu);
        }
        IEnumerator OnceKare(string on, float t0)
        {
            yield return new WaitForEndOfFrame(); int ms = (int)((Time.realtimeSinceStartup - t0) * 1000); var tx = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; tx.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); File.WriteAllBytes(Path.Combine(dir, "so_" + on + "_" + ms.ToString("00000") + ".jpg"), tx.EncodeToJPG(92)); Destroy(tx);
        }
    }
}
