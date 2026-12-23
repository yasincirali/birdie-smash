// Yalnız deneme dalı (kisa-tekrarpay, 2026-12-23): sayı tekrarında üçgen nereden geliyor. İki sürümde de aynı takımlarla aynı tekrar açılır; görünen her ağ sahibine göre toplanır.
using System.Collections; using System.Collections.Generic; using System.IO; using UnityEngine; using Unity.Profiling; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        const string TP_AGIR = "kadin|geriye|noel_sapka|noel_sakal|krema_biyik|ayi_pelerin|ag_kalkan|pullu_kusak|paten";
        string TpKok(Renderer r)
        {
            var pv = r.GetComponentInParent<PlayerView>(); if (pv != null) return pv.isMe ? "ben" : pv.hakem ? "hakem" : "rakip"; string s = r.transform.name; int n = 0; for (var t = r.transform.parent; t != null && t != root.transform && n < 6; t = t.parent, n++) s = t.name; return s;
        }
        void TpDok(string ad)
        {
            var d = new Dictionary<string, long[]>(); foreach (var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.isVisible) continue; var sm = r as SkinnedMeshRenderer; var mf = sm == null ? r.GetComponent<MeshFilter>() : null; var m = sm != null ? sm.sharedMesh : mf != null ? mf.sharedMesh : null; if (m == null) continue;
                long uc = 0; int g = Mathf.Max(m.subMeshCount, r.sharedMaterials.Length); for (int i = 0; i < g; i++) uc += (long)m.GetIndexCount(Mathf.Min(i, m.subMeshCount - 1)) / 3; string k = TpKok(r); long[] v; if (!d.TryGetValue(k, out v)) d[k] = v = new long[3]; v[0] += uc; v[1]++; if (r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) v[2] += uc;
            }
            var l = new List<KeyValuePair<string, long[]>>(d); l.Sort((a, b) => b.Value[0].CompareTo(a.Value[0])); string o = ""; foreach (var k in l) if (k.Value[0] > 300) o += " " + k.Key + "=" + k.Value[0] + "/" + k.Value[2] + "g"; rap.AppendLine("tekrarpay " + ad + " kamera " + root.cam.transform.position.ToString("F2") + " " + root.cam.transform.eulerAngles.ToString("F0") + " açı " + root.cam.fieldOfView.ToString("F0") + " skor " + root.match.sc[0] + "-" + root.match.sc[1] + o);
        }
        // Tekrarın aynı anı: hakemler tam (0), gövdesi sade (1), tümü sade (2); her hakemin ekrandaki boyu (piksel, 390 genişlikte) yazılır.
        IEnumerator TpHakem(string ad)
        {
            SabitDt = 1e-6f; yield return null; string b = ""; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.hakem && pv.transform.parent == root.transform) { var a0 = root.cam.WorldToScreenPoint(pv.transform.position); var a1 = root.cam.WorldToScreenPoint(pv.transform.position + Vector3.up * 1.7f); bool gor = false; foreach (var r in pv.GetComponentsInChildren<Renderer>(false)) gor |= r.isVisible; b += " hakem " + (gor ? "" : "görünmez ") + (a1 - a0).magnitude.ToString("F0") + "px z" + a0.z.ToString("F1") + " x" + a0.x.ToString("F0"); }
            for (int k = 0; k < 3; k++)
            {
                GameRoot.HakemTur = k; yield return null; yield return null; yield return new WaitForEndOfFrame(); b += " · tur" + k + " " + pfK[0].LastValue; var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); File.WriteAllBytes(Path.Combine(dir, "tp_" + ad + "_tur" + k + ".png"), t.EncodeToPNG()); Destroy(t);
            }
            GameRoot.HakemTur = -1; rap.AppendLine("tekrarpay " + ad + b); HzYaz();
        }
        IEnumerator TekrarPayTuru()
        {
            pfK = new ProfilerRecorder[PF_AD.Length]; for (int i = 0; i < pfK.Length; i++) try { pfK[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, PF_AD[i]); } catch (System.Exception) { }
            Ayar.antrenman = true; iz = null; temas = null; Ayar.model = "oyuncak"; Ayar.kariyerModu = true; Ayar.target = 21; GameRoot.TekrarZorla = true;
            string[] K = { Kozmetik.TIP, Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.YUZ, Kozmetik.BIYIK, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK };
            foreach (var h in new[] { "agir|" + TP_AGIR })
            {
                var p = h.Split('|'); var kart = new OyuncuKarti { ad = "hz", model = "oyuncak" }; for (int i = 0; i < K.Length; i++) { Ayar.KOZ[K[i]] = p[i + 1]; if (p[i + 1] != "yok") kart.gorunus[K[i]] = p[i + 1]; }
                adim = "tekrarpay " + p[0]; GameRoot.TurTohum = 4242; Random.InitState(4242); SabitDt = .05f; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(20);
                var st = root.match.stil; var k0 = st.kart; st.kart = kart; root.ModelDegisti(); st.kart = k0; yield return Bekle(6); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.transform.parent == root.transform) Hz(p[0] + ".figur." + (pv.isMe ? "ben" : pv.hakem ? "hakem" : "rakip"), HzFigur(pv), "adet");
                var gor = new HashSet<string>();
                for (int say = 1; say <= 2; say++)
                {
                    float t1 = Time.realtimeSinceStartup; while (!root.TekrarAktif && Time.realtimeSinceStartup - t1 < 240) { TekrarAvi(gor); if (SabitDt == 0) SabitDt = 1f / 30; HzKor(); yield return null; } botVurus = .2f; string ad = p[0] + say; if (!root.TekrarAktif) { rap.AppendLine("tekrarpay " + ad + " açılmadı"); break; }
                    SabitDt = 1f / 240; yield return HzOlc(ad + ".ilk", 6); TpDok(ad + ".ilk"); yield return Cek("tekrarpay_" + ad);
                    double t = 0; long en = 0; int n = 0; SabitDt = .1f; while (root.TekrarAktif && n < 120) { yield return null; if (!root.TekrarAktif) break; long v = pfK[0].LastValue; t += v; if (v > en) en = v; n++; if (n % 4 == 1) { TpDok(ad + "." + n + " üçgen " + v); yield return TpHakem(ad + "_" + n.ToString("00")); SabitDt = .1f; } }
                    Hz(ad + ".tum.ucgen", n > 0 ? t / n : 0, "adet"); Hz(ad + ".tum.ucgen_en", en, "adet"); Hz(ad + ".tum.kare", n, "adet"); SabitDt = .05f; HzYaz(); yield return Bekle(4);
                }
                botAcik = false; root.AnaMenu(); SabitDt = 0; yield return Bekle(5);
            }
            GameRoot.TekrarZorla = false; rap.AppendLine("hiz_bitti"); HzYaz();
        }
    }
}
