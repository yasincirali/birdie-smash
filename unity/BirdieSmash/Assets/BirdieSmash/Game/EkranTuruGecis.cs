// 2026-12-23: rallideki sade ağdan tam ağa (tekrar, maç sonu, menü) ve geri geçişte sıçrama var mı (kisa-gecis). Yalnız deneme dalı.
// Her karenin sonunda ekran okunur; senin oyuncunun ağı değiştiği karenin iki öncesi, kendisi ve iki sonrası yazılır.
using System.Collections; using System.Collections.Generic; using System.IO; using UnityEngine; using Unity.Profiling; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class PlayerView { public int SadeHal { get { return sadeTur; } } }
    public partial class EkranTuru
    {
        bool gcAc; string gcAd = ""; int gcNo;
        PlayerView GcBen() { return System.Array.Find(FindObjectsByType<PlayerView>(FindObjectsSortMode.None), q => q.isMe && q.transform.parent == root.transform); }
        void GcYaz(Texture2D t, string ad) { File.WriteAllBytes(Path.Combine(dir, ad + ".png"), t.EncodeToPNG()); }
        IEnumerator GecisKaydi()
        {
            var hal = new Texture2D[3]; int n = 0, son = -1, kalan = 0; string ad = ""; for (int i = 0; i < 3; i++) hal[i] = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            while (gcAc)
            {
                yield return new WaitForEndOfFrame(); var pv = GcBen(); int h = pv != null && root.ekran == Ekran.Oyun ? pv.SadeHal : root.ekran == Ekran.Oyun ? -1 : -2;
                var t = hal[n % 3]; RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); n++;
                if (h != son && n > 3 && gcNo < 40)
                {
                    ad = gcAd + "_" + (++gcNo).ToString("00") + "_" + son + "den" + h + "e"; rap.AppendLine("gecis " + ad + " · kare " + Time.frameCount + " · tekrar " + root.TekrarAktif + " · bitti " + (root.match != null && root.match.matchDone) + " · ekran " + root.ekran);
                    GcYaz(hal[(n - 3 + 3) % 3], ad + "_a"); GcYaz(hal[(n - 2 + 3) % 3], ad + "_b"); GcYaz(t, ad + "_c"); kalan = 2;
                }
                else if (kalan > 0) { GcYaz(t, ad + (kalan == 2 ? "_d" : "_e")); kalan--; }
                son = h;
            }
            foreach (var t in hal) Destroy(t);
        }
        // Tekrarın aynı anı: hakemler sade ve tam (kare ikisinde de duruyor).
        Color32[] HkOku() { var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); var c = t.GetPixels32(); Destroy(t); return c; }
        static int HkFark(Color32[] a, Color32[] b) { int n = 0; for (int i = 0; i < a.Length; i++) if (Mathf.Abs(a[i].r - b[i].r) > 6 || Mathf.Abs(a[i].g - b[i].g) > 6 || Mathf.Abs(a[i].b - b[i].b) > 6) n++; return n; }
        // Çekimin her karesi: saat dururken gizli, hep çizilen, yine gizli. Gizli iki okumanın farkı gürültüdür; hep ile fark onu aşarsa hakem görünürken gizlenmiş demektir.
        IEnumerator HkHerKare(string ad)
        {
            string d = HkDurum(); if (!d.Contains("hakem 0 ")) { rap.AppendLine("kare " + ad + " çizili" + d); yield break; }
            SabitDt = 1e-6f; yield return null; var c = new Color32[3][]; for (int k = 0; k < 3; k++) { GameRoot.HakemHep = k == 1; yield return null; yield return null; yield return new WaitForEndOfFrame(); c[k] = HkOku(); }
            GameRoot.HakemHep = false; int f = HkFark(c[0], c[1]), g = HkFark(c[0], c[2]); rap.AppendLine("kare " + ad + " fark " + f + " gürültü " + g + d); SabitDt = .05f;
            if (f > g + 20) for (int k = 0; k < 2; k++) { var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); t.SetPixels32(c[k]); t.Apply(); GcYaz(t, "FARK_" + ad + (k == 0 ? "_gizli" : "_hep")); Destroy(t); }
        }
        ProfilerRecorder[] hkU;
        string HkDurum() { string b = ""; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.hakem && pv.transform.parent == root.transform) { int c = 0; foreach (var r in pv.GetComponentsInChildren<Renderer>(false)) if (r.enabled && !r.forceRenderingOff) c++; b += " · hakem " + c + " parça " + root.cam.WorldToViewportPoint(pv.transform.position + Vector3.up).ToString("F2"); } return b; }
        IEnumerator HakemKare(string ad)
        {
            SabitDt = 1e-6f; yield return null; yield return null;
            for (int k = 0; k < 2; k++)
            {
                GameRoot.HakemHep = k == 1; for (int q = 0; q < 5; q++) yield return null; yield return new WaitForEndOfFrame(); if (hkU == null) { hkU = new ProfilerRecorder[1]; hkU[0] = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"); yield return null; yield return null; yield return null; yield return new WaitForEndOfFrame(); } rap.AppendLine("kadraj " + ad + (k == 0 ? "_sade" : "_tam") + " üçgen " + hkU[0].LastValue + HkDurum()); var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); GcYaz(t, ad + (k == 0 ? "_sade" : "_tam")); Destroy(t);
            }
            GameRoot.HakemHep = false; yield return null; SabitDt = .05f;
        }
        IEnumerator GecisTuru()
        {
            var koz0 = new Dictionary<string, string>(Ayar.KOZ); int t0 = Ayar.target; string m0 = Ayar.model; Ayar.antrenman = true; iz = null; temas = null; GameRoot.TekrarZorla = true; gcNo = 0; Ayar.target = 11;
            foreach (var h in new[] { "kadin|geriye|noel_sapka|ayi_pelerin|kilim|pullu_kusak|paten", "kadin|sprint|kep|yok|yok|yok|kanvas", "kadin|sprint|yok|yok|yok|yok|roket" })
            {
                var p = h.Split('|'); Ayar.model = p[0] == "kedi" ? "kedi" : p[0] == "bocek" ? "hamambocegi" : "oyuncak"; string[] K = { Kozmetik.TIP, Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK }; for (int i = 0; i < K.Length; i++) Ayar.KOZ[K[i]] = p[i];
                gcAd = "gecis_" + p[6]; adim = gcAd; root.ModelDegisti(); GameRoot.TurTohum = 4242; SabitDt = .05f; root.StartMatch(false, false, false); botAcik = true; 
                yield return Bekle(90); var gor = new HashSet<string>(); float r0 = Time.realtimeSinceStartup;
                while (!root.TekrarAktif && root.match != null && !root.match.matchDone && Time.realtimeSinceStartup - r0 < 300) { TekrarAvi(gor); yield return null; }
                rap.AppendLine("gecis " + gcAd + " tekrar " + (root.TekrarAktif ? "açıldı" : "açılmadı")); SabitDt = .05f; r0 = Time.realtimeSinceStartup;
                { int q = 0; while (root.TekrarAktif && Time.realtimeSinceStartup - r0 < 420) { yield return null; q++; if (!root.TekrarAktif) break; yield return HkHerKare(gcAd + "_t" + q.ToString("000")); if (q % 9 == 5 && root.TekrarAktif) yield return HakemKare(gcAd + "_tekrar" + (q / 9)); } } yield return Bekle(8);
                r0 = Time.realtimeSinceStartup; while (root.TekrarAktif && Time.realtimeSinceStartup - r0 < 60) { root.TekrarAtla(); yield return null; } yield return Bekle(40); { var M = root.match; if (M != null) { M.sc[0] = 11; M.sc[1] = 7; M.matchDone = true; M.between = true; M.betweenT = 1.4f; } }
                rap.AppendLine("gecis " + gcAd + " maç bitti " + (root.match != null && root.match.matchDone)); r0 = Time.realtimeSinceStartup; for (int q = 0; q < 400 && root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - r0 < 420; q++) { yield return new WaitForEndOfFrame(); if (q % 12 == 0 && q < 132) { var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); GcYaz(t, gcAd + "_son" + (q / 12).ToString("00")); Destroy(t); if (q % 24 == 0) yield return HakemKare(gcAd + "_sevinc" + (q / 24)); } if (q < 100 && root.match != null && root.match.matchDone) yield return HkHerKare(gcAd + "_s" + q.ToString("000")); yield return null; } rap.AppendLine("gecis " + gcAd + " son ekran " + root.ekran); yield return Bekle(20);
                botAcik = false; SabitDt = 0; root.AnaMenu(); yield return Bekle(12); gcAc = false; yield return Bekle(3); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            GameRoot.TekrarZorla = false; GameRoot.TurTohum = 0; Ayar.target = t0; Ayar.model = m0; Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value;
        }
    }
}
