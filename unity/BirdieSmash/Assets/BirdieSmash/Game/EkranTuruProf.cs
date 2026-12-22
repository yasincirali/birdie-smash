// Yalnız ölçüm dalı (birleşmez): geliştirme oyuncusunda bütün profil işaretleri kaydedilir, uzun karelerin ve rallinin en pahalıları yazılır.
using System.Collections; using System.Collections.Generic; using System.IO; using UnityEngine; using Unity.Profiling; using Unity.Profiling.LowLevel.Unsafe; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        readonly List<ProfilerRecorder> prK = new List<ProfilerRecorder>(); readonly List<string> prAd = new List<string>(); double[] prTop; long[] prEn; int prKare;
        void PrKur()
        {
            foreach (var k in prK) k.Dispose(); prK.Clear(); prAd.Clear();
            var l = new List<ProfilerRecorderHandle>(); ProfilerRecorderHandle.GetAvailable(l);
            foreach (var h in l) { var d = ProfilerRecorderHandle.GetDescription(h); if (d.UnitType != ProfilerMarkerDataUnit.TimeNanoseconds) continue; prK.Add(new ProfilerRecorder(h, 1, ProfilerRecorderOptions.StartImmediately | ProfilerRecorderOptions.SumAllSamplesInFrame)); prAd.Add(d.Category + "/" + d.Name); }
            prTop = new double[prK.Count]; prEn = new long[prK.Count]; rap.AppendLine("prof işaret " + prK.Count);
        }
        void PrSil() { System.Array.Clear(prTop, 0, prTop.Length); prKare = 0; }
        void PrOku() { prKare++; for (int i = 0; i < prK.Count; i++) prTop[i] += prK[i].LastValue; }
        string PrIlk(double[] v, int n, double bol)
        {
            var ix = new int[v.Length]; var k = new double[v.Length]; for (int i = 0; i < ix.Length; i++) { ix[i] = i; k[i] = -v[i]; }
            System.Array.Sort(k, ix); var s = new System.Text.StringBuilder(); for (int i = 0; i < n && i < ix.Length; i++) s.Append("\n      ").Append((v[ix[i]] / bol / 1e6).ToString("0.0")).Append(" ms ").Append(prAd[ix[i]]); return s.ToString();
        }
        IEnumerator PrYuk(string ad, int n = 25)
        {
            yield return Bekle(6); PrSil(); float t0 = Time.realtimeSinceStartup; for (int i = 0; i < n; i++) { yield return null; PrOku(); }
            rap.AppendLine("prof " + ad + " · kare ort " + ((Time.realtimeSinceStartup - t0) * 1000 / n).ToString("0.0") + " ms" + PrIlk(prTop, 45, n)); Debug.Log("prof " + ad);
        }
        IEnumerator PrAcilis(string ad, System.Action ac, System.Action kapat)
        {
            yield return Bekle(15); PrKur(); yield return Bekle(3); ac(); float son = Time.realtimeSinceStartup, en = 0; int enI = 0; double[] enV = null;
            double[] sonraki = null; bool al = false;
            for (int i = 0; i < 25; i++)
            {
                yield return null; float s = Time.realtimeSinceStartup; var v = new double[prK.Count]; for (int k = 0; k < v.Length; k++) v[k] = prK[k].LastValue;
                if (i < 5) rap.AppendLine("prof okuma " + ad + " " + i + " · geçen " + ((s - son) * 1000).ToString("0") + " ms · kare " + Time.frameCount + PrIlk(v, 5, 1));
                if (al) { sonraki = v; al = false; }   // işaretler bir kare geriden gelir: uzun karenin kendisi bir sonraki okumada
                if (s - son > en) { en = s - son; enI = i; enV = v; al = true; } son = s;
            }
            if (sonraki != null) enV = sonraki;
            rap.AppendLine("prof açılış " + ad + " · en uzun kare " + (en * 1000).ToString("0") + " ms (sıra " + enI + ")" + PrIlk(enV, 28, 1)); Debug.Log("prof " + ad); if (kapat != null) kapat(); yield return Bekle(5);
        }
        IEnumerator ProfTuru()
        {
            var ui = root.ui; Ayar.antrenman = true; iz = null; temas = null; botAcik = false; for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            rap.AppendLine("prof · compute " + SystemInfo.supportsComputeShaders + " · gpu " + SystemInfo.graphicsDeviceName + " · " + SystemInfo.graphicsDeviceVersion);
            root.AnaMenu(); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return PfSure(10);
            for (int tur = 1; tur <= 2; tur++)
            {
                yield return PrAcilis("kariyer" + tur, () => ui.SekmeAc(Sekme.Kariyer), null); yield return PrAcilis("kupa" + tur, ui.KupaVitrinAc, ui.Geri);
                yield return PrAcilis("profil" + tur, () => ui.SekmeAc(Sekme.Profil), null); yield return PrAcilis("diger" + tur, ui.DigerModlarAc, ui.Geri); yield return PrAcilis("oyna" + tur, () => ui.SekmeAc(Sekme.Oyna), null);
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
    }
}
