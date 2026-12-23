// Yalnız deneme dalı (kisa-oynapay, 2026-12-23): Oyna sahnesinde üçgen kime ait. Hız turuyla aynı rakip, tohum ve adım.
using System.Collections; using System.Collections.Generic; using UnityEngine; using Unity.Profiling; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        string TpKok(Renderer r)
        {
            var pv = r.GetComponentInParent<PlayerView>(); if (pv != null) return (pv.isMe ? "ben:" : "rakip:") + r.transform.name; string s = r.transform.name; int n = 0; for (var t = r.transform.parent; t != null && t != root.transform && n < 6; t = t.parent, n++) s = t.name; return s;
        }
        void TpDok(string ad)
        {
            var d = new Dictionary<string, long[]>(); foreach (var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.isVisible) continue; var sm = r as SkinnedMeshRenderer; var mf = sm == null ? r.GetComponent<MeshFilter>() : null; var m = sm != null ? sm.sharedMesh : mf != null ? mf.sharedMesh : null; if (m == null) continue;
                long uc = 0; int g = Mathf.Max(m.subMeshCount, r.sharedMaterials.Length); for (int i = 0; i < g; i++) uc += (long)m.GetIndexCount(Mathf.Min(i, m.subMeshCount - 1)) / 3; string k = TpKok(r); long[] v; if (!d.TryGetValue(k, out v)) d[k] = v = new long[3]; v[0] += uc; v[1]++; if (r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) v[2] += uc;
            }
            var l = new List<KeyValuePair<string, long[]>>(d); l.Sort((a, b) => b.Value[0].CompareTo(a.Value[0])); string o = ""; foreach (var k in l) if (k.Value[0] > 300) o += " " + k.Key + "=" + k.Value[0] + "/" + k.Value[2] + "g"; rap.AppendLine("oynapay " + ad + " kamera " + root.cam.transform.position.ToString("F2") + " " + root.cam.transform.eulerAngles.ToString("F0") + " açı " + root.cam.fieldOfView.ToString("F0") + "" + o);
        }
        IEnumerator OynaPayTuru()
        {
            pfK = new ProfilerRecorder[PF_AD.Length]; for (int i = 0; i < pfK.Length; i++) try { pfK[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, PF_AD[i]); } catch (System.Exception) { }
            Ayar.antrenman = true; iz = null; temas = null; botAcik = false; var gor = new HashSet<string>(); var ui = root.ui; var af = root.afis;
            for (int t = 1; t < 300 && gor.Count < 3; t++)
            {
                Rakipler.Tohum = t; var rk = PlayerView.Rakip(Match.KariyerRakip(Ayar.ilerleme.Siradaki()), Color.white); if (rk == null || rk.model != null || !gor.Add(rk.tip ?? "yok")) continue; string ad = rk.tip ?? "yok"; adim = "oynapay " + ad;
                rap.AppendLine("oynapay rakip tohumu " + t + " tip " + ad); root.AnaMenu(); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(5); ui.SekmeAc(Sekme.Oyna); yield return Bekle(12); if (af != null) af.TaniDt = .2f; Random.InitState(4242);
                for (int k = 0; k < 4; k++) { yield return HzOlc("oyna_" + ad + k, 50); TpDok(ad + k + " üçgen " + pfK[0].LastValue); } yield return Cek("oynapay_" + ad); if (af != null) af.TaniDt = -1; HzYaz();
            }
            rap.AppendLine("hiz_bitti"); HzYaz();
        }
    }
}
