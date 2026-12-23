// Yalnız deneme dalı (2026-12-24): (1) sayı tekrarının kare süresi neden uzuyor: aynı donmuş anda parçalar tek tek kapatılıp süre ölçülür;
// (2) Kariyer'in ikinci açılışındaki uzun kare her açılışta mı var, hangi karede, çöp toplama mı.
using System.Collections; using System.Collections.Generic; using UnityEngine; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static double ShOrta(List<double> l) { l.Sort(); return l.Count == 0 ? 0 : l[l.Count / 2]; }
        double shMs;
        IEnumerator ShKare(int n) { var l = new List<double>(); yield return null; yield return null; yield return null; for (int i = 0; i < n; i++) { yield return null; l.Add(Time.unscaledDeltaTime * 1000); } shMs = ShOrta(l); }
        static bool ShUrun(Renderer r) { foreach (var m in r.sharedMaterials) if (m != null && m.HasProperty("_MainTex") && m.mainTexture != null && m.mainTexture.name.StartsWith("sirt_")) return true; return false; }
        IEnumerator ShTekrar()
        {
            var koz0 = new Dictionary<string, string>(Ayar.KOZ); string m0 = Ayar.model; int tg0 = Ayar.target; Ayar.antrenman = true; iz = null; temas = null; Ayar.model = "oyuncak"; Ayar.kariyerModu = true; Ayar.target = 21; GameRoot.TekrarZorla = true;
            string[] K = { Kozmetik.TIP, Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.YUZ, Kozmetik.BIYIK, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK };
            foreach (var h in new[] { "eskitakim|kadin|geriye|cp_tuytaci|noel_sakal|krema_biyik|ayi_pelerin|ugur_bocegi|kazan|yok", "yenitakim|kadin|geriye|noel_sapka|noel_sakal|krema_biyik|ayi_pelerin|ag_kalkan|pullu_kusak|paten", "yalin|kadin|geriye|yok|yok|yok|yok|yok|yok|yok" })
            {
                var p = h.Split('|'); for (int i = 0; i < K.Length; i++) Ayar.KOZ[K[i]] = p[i + 1]; adim = "sontekrar " + p[0]; root.ModelDegisti(); GameRoot.TurTohum = 4242; Random.InitState(4242); SabitDt = .05f; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(20);
                var gor = new HashSet<string>(); float t1 = Time.realtimeSinceStartup; while (!root.TekrarAktif && Time.realtimeSinceStartup - t1 < 240) { TekrarAvi(gor); if (SabitDt == 0) SabitDt = 1f / 30; HzKor(); yield return null; } botVurus = .2f; if (!root.TekrarAktif) { rap.AppendLine("sontekrar " + p[0] + " açılmadı"); continue; }
                SabitDt = .1f; int n = 0; while (root.TekrarAktif && n < 26)
                {
                    yield return null; n++; if (n != 3 && n != 9 && n != 20) continue; SabitDt = 1e-6f; string s = "sontekrar " + p[0] + " kare " + n + " kamera " + root.cam.transform.position.ToString("F1"); yield return ShKare(7); double tam = shMs; s += " · tam " + tam.ToString("F0");
                    PlayerView ben = null; var hepsi = new List<PlayerView>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.transform.parent == root.transform) { hepsi.Add(pv); if (pv.isMe) ben = pv; } if (ben == null) break;
                    var mat = new HashSet<Material>(); var urun = new List<Renderer>(); var gov = new List<Renderer>(); foreach (var r in ben.GetComponentsInChildren<Renderer>()) if (r.enabled) { gov.Add(r); if (ShUrun(r)) urun.Add(r); foreach (var m in r.sharedMaterials) if (m != null && m.IsKeywordEnabled("_NORMALMAP")) mat.Add(m); }
                    foreach (var m in mat) m.DisableKeyword("_NORMALMAP"); yield return ShKare(7); s += " · kabartmasız(" + mat.Count + ") " + shMs.ToString("F0"); foreach (var m in mat) m.EnableKeyword("_NORMALMAP");
                    foreach (var r in urun) r.enabled = false; yield return ShKare(7); s += " · dokulu ürünsüz(" + urun.Count + ") " + shMs.ToString("F0"); foreach (var r in urun) r.enabled = true;
                    foreach (var r in gov) r.enabled = false; yield return ShKare(7); s += " · oyuncusuz(" + gov.Count + ") " + shMs.ToString("F0"); foreach (var r in gov) r.enabled = true;
                    yield return ShKare(7); s += " · yine tam " + shMs.ToString("F0") + " · ölçü " + HzOlcek().ToString("F0"); rap.AppendLine(s); HzYaz(); SabitDt = .1f;
                }
                botAcik = false; root.AnaMenu(); SabitDt = 0; yield return Bekle(5);
            }
            GameRoot.TekrarZorla = false; GameRoot.TurTohum = 0; Ayar.target = tg0; Ayar.model = m0; Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value; root.ModelDegisti(); root.AnaMenu(); yield return Bekle(5);
        }
        IEnumerator ShSayfa()
        {
            var ui = root.ui; ui.Kirlet(); foreach (var s in new[] { Sekme.Kariyer, Sekme.Soyunma, Sekme.Profil })
                for (int d = 1; d <= 6; d++)
                {
                    adim = "sonsayfa " + s + d; ui.SekmeAc(Sekme.Oyna); yield return PfSure(3); int gc = System.GC.CollectionCount(0); long mono = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(); var l = new List<double>(); ui.SekmeAc(s); float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 2.5f || l.Count < 6) { yield return null; l.Add(Time.unscaledDeltaTime * 1000); }
                    int en = 0; for (int i = 1; i < l.Count; i++) if (l[i] > l[en]) en = i; string ilk = ""; for (int i = 0; i < 10 && i < l.Count; i++) ilk += " " + l[i].ToString("F0"); rap.AppendLine("sonsayfa " + s + " açılış " + d + " en uzun " + l[en].ToString("F0") + " ms, kare " + en + "/" + l.Count + " · çöp " + (System.GC.CollectionCount(0) - gc) + " · bellek farkı " + ((UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() - mono) / 1024) + " KB · ilk kareler" + ilk); HzYaz();
                }
            ui.SekmeAc(Sekme.Oyna); yield return PfSure(2);
        }
    }
}
