// 2026-12-23: rallideki sade ağdan tam ağa (tekrar, maç sonu, menü) ve geri geçişte sıçrama var mı (kisa-gecis). Yalnız deneme dalı.
// Her karenin sonunda ekran okunur; senin oyuncunun ağı değiştiği karenin iki öncesi, kendisi ve iki sonrası yazılır.
using System.Collections; using System.Collections.Generic; using System.IO; using UnityEngine; using BirdieSmash.Core;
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
        IEnumerator GecisTuru()
        {
            var koz0 = new Dictionary<string, string>(Ayar.KOZ); int t0 = Ayar.target; Ayar.antrenman = true; iz = null; temas = null; GameRoot.TekrarZorla = true; gcNo = 0; Ayar.target = 11;
            foreach (var h in new[] { "kadin|geriye|noel_sapka|ayi_pelerin|kilim|pullu_kusak|paten", "kedi|sprint|kep|top_tupu|yok|yok|yok" })
            {
                var p = h.Split('|'); string[] K = { Kozmetik.TIP, Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK }; for (int i = 0; i < K.Length; i++) Ayar.KOZ[K[i]] = p[i];
                gcAd = "gecis_" + p[0]; adim = gcAd; root.ModelDegisti(); GameRoot.TurTohum = 4242; SabitDt = .05f; root.StartMatch(false, false, false); botAcik = true; gcAc = true; StartCoroutine(GecisKaydi());
                yield return Bekle(90); var gor = new HashSet<string>(); float r0 = Time.realtimeSinceStartup;
                while (!root.TekrarAktif && root.match != null && !root.match.matchDone && Time.realtimeSinceStartup - r0 < 300) { TekrarAvi(gor); yield return null; }
                rap.AppendLine("gecis " + gcAd + " tekrar " + (root.TekrarAktif ? "açıldı" : "açılmadı")); SabitDt = .05f; r0 = Time.realtimeSinceStartup;
                while (root.TekrarAktif && Time.realtimeSinceStartup - r0 < 200) yield return null; yield return Bekle(8);
                r0 = Time.realtimeSinceStartup; while (root.match != null && !root.match.matchDone && Time.realtimeSinceStartup - r0 < 240) { var M = root.match; if (M.sc[0] < 10) M.sc[0] = 10; M.sc[1] = 3; M.op.stun = 1; if (root.TekrarAktif) root.TekrarAtla(); yield return null; }
                rap.AppendLine("gecis " + gcAd + " maç bitti " + (root.match != null && root.match.matchDone)); r0 = Time.realtimeSinceStartup; yield return Bekle(90);
                botAcik = false; SabitDt = 0; root.AnaMenu(); yield return Bekle(12); gcAc = false; yield return Bekle(3); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            GameRoot.TekrarZorla = false; GameRoot.TurTohum = 0; Ayar.target = t0; Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value;
        }
    }
}
