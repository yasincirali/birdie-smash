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
            for (int i = 0; i < 25; i++) { yield return null; float s = Time.realtimeSinceStartup; if (s - son > en) { en = s - son; enI = i; enV = new double[prK.Count]; for (int k = 0; k < enV.Length; k++) enV[k] = prK[k].LastValue; } son = s; }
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
            Ayar.target = 21; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(40); PrKur();
            PlayerView ben = null; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.isMe && pv.transform.parent == root.transform) ben = pv;
            var sm = ben.GetComponentsInChildren<SkinnedMeshRenderer>(true); yield return PrYuk("ralli");
            foreach (var r in sm) r.updateWhenOffscreen = false; yield return PrYuk("ralli_sinir_sabit"); foreach (var r in sm) r.updateWhenOffscreen = true;
            foreach (var r in sm) r.quality = SkinQuality.Bone1; yield return PrYuk("ralli_tek_kemik"); foreach (var r in sm) r.quality = SkinQuality.Auto;
            foreach (var r in sm) r.forceRenderingOff = true; yield return PrYuk("ralli_ben_derisiz"); foreach (var r in sm) r.forceRenderingOff = false;
            foreach (var r in sm) { float a0 = Time.realtimeSinceStartup; r.forceRenderingOff = true; yield return Bekle(3); a0 = Time.realtimeSinceStartup; yield return Bekle(8); rap.AppendLine("prof gizli " + r.name + " köşe " + (r.sharedMesh != null ? r.sharedMesh.vertexCount : 0) + " malzeme " + r.sharedMaterials.Length + " · kare " + ((Time.realtimeSinceStartup - a0) * 1000 / 8).ToString("0") + " ms"); r.forceRenderingOff = false; }
            { var l = new List<Material>(); }
            QualitySettings.antiAliasing = 0; yield return PrYuk("ralli_msaa0"); QualitySettings.antiAliasing = 4;
            botAcik = false; root.match.between = root.match.between; root.paused = true; yield return PrYuk("duraklat"); root.paused = false;
        }
    }
}
