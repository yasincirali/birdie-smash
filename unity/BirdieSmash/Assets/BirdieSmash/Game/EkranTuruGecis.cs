// 2026-12-23: rallideki sade ağdan tam ağa (tekrar, maç sonu, menü) ve geri geçişte sıçrama var mı (kisa-gecis). Yalnız deneme dalı.
// Her karenin sonunda ekran okunur; senin oyuncunun ağı değiştiği karenin iki öncesi, kendisi ve iki sonrası yazılır.
using System.Collections; using System.Collections.Generic; using System.IO; using UnityEngine; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        public int SadeHal { get { return sadeTur; } }
        // Pozlu ağın dünyadaki gerçek köşe sınırı, parça başına (r.bounds ile karşılaştırılır).
        public bool SitGercek(SkinnedMeshRenderer r, out Bounds g) { g = new Bounds(); var t = new Mesh(); r.BakeMesh(t, true); var vs = t.vertices; Destroy(t); if (vs.Length == 0) return false; var m = r.transform.localToWorldMatrix; g = new Bounds(m.MultiplyPoint3x4(vs[0]), Vector3.zero); foreach (var v in vs) g.Encapsulate(m.MultiplyPoint3x4(v)); return true; }
    }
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
        string GcFig() { string b = ""; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.transform.parent == root.transform) { var c = root.cam; float z = c.WorldToScreenPoint(pv.transform.position + Vector3.up * .85f).z; b += " " + (pv.isMe ? "ben" : pv.hakem ? "hakem" : "rakip") + " tur" + pv.SadeHal + " boy %" + (z > 0 ? 170f * c.projectionMatrix.m11 / (2 * z) : 0).ToString("F1"); } return b; }
        // Oturan hakemin dar kutusu: k=1'de kutu dev (hep çizilir), k=0'da oyundaki kutu. İki kare aynıysa dar kutu görünen hakemi ya da gölgeyi kesmiyor.
        Dictionary<SkinnedMeshRenderer, Bounds> kutuEski;
        void KutuBuyut(bool ac)
        {
            if (!ac) { if (kutuEski != null) foreach (var k in kutuEski) if (k.Key != null) k.Key.localBounds = k.Value; kutuEski = null; return; }
            kutuEski = new Dictionary<SkinnedMeshRenderer, Bounds>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.hakem && pv.transform.parent == root.transform) foreach (var r in pv.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { var b = r.localBounds; kutuEski[r] = b; r.localBounds = new Bounds(b.center, Vector3.one * 60 / Mathf.Max(1e-4f, (r.rootBone != null ? r.rootBone : r.transform).lossyScale.y)); }
        }
        string KutuSina()
        {
            string o = ""; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.hakem && pv.transform.parent == root.transform)
            {
                var pl = GeometryUtility.CalculateFrustumPlanes(root.cam); int top = 0, dis = 0, gor = 0, kad = 0; var g = new Bounds(); var kb = new Bounds(); bool ilk = true;
                foreach (var r in pv.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (r.enabled && r.gameObject.activeInHierarchy && r.sharedMesh != null)
                { Bounds x; if (!pv.SitGercek(r, out x)) continue; top++; var k = r.bounds; if (!(k.Contains(x.min) && k.Contains(x.max))) dis++; if (r.isVisible) gor++; if (GeometryUtility.TestPlanesAABB(pl, k)) kad++; if (ilk) { g = x; kb = k; ilk = false; } else { g.Encapsulate(x); kb.Encapsulate(k); } }
                o += " | hakem parca=" + top + " tasan=" + dis + " cizilen=" + gor + " kadrajda=" + kad + " ag=" + g.size.ToString("F2") + " kutu=" + kb.size.ToString("F2") + " yer=" + g.center.ToString("F2");
            }
            return o;
        }
        IEnumerator HakemKare(string ad)
        {
            SabitDt = 1e-6f; yield return null; yield return null;
            for (int k = 0; k < 2; k++)
            {
                KutuBuyut(k == 1); rap.AppendLine("cift " + ad + " " + k + GcFig() + KutuSina()); yield return null; yield return null; yield return new WaitForEndOfFrame(); var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); GcYaz(t, ad + (k == 0 ? "_sade" : "_tam")); Destroy(t);
            }
            KutuBuyut(false); yield return null; SabitDt = .05f;
        }
        IEnumerator GecisTuru()
        {
            var koz0 = new Dictionary<string, string>(Ayar.KOZ); int t0 = Ayar.target; string m0 = Ayar.model; Ayar.antrenman = true; iz = null; temas = null; GameRoot.TekrarZorla = true; gcNo = 0; Ayar.target = 11;
            foreach (var h in new[] { "kadin|geriye|noel_sapka|ayi_pelerin|kilim|pullu_kusak|paten", "kedi|sprint|kep|top_tupu|yok|yok|yok" })
            {
                var p = h.Split('|'); Ayar.model = p[0] == "kedi" ? "kedi" : p[0] == "bocek" ? "hamambocegi" : "oyuncak"; string[] K = { Kozmetik.TIP, Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK }; for (int i = 0; i < K.Length; i++) Ayar.KOZ[K[i]] = p[i];
                gcAd = "gecis_" + p[0]; adim = gcAd; root.ModelDegisti(); GameRoot.TurTohum = 4242; SabitDt = .05f; root.StartMatch(false, false, false); botAcik = true; gcAc = true; StartCoroutine(GecisKaydi());
                yield return Bekle(90); var gor = new HashSet<string>(); float r0 = Time.realtimeSinceStartup;
                while (!root.TekrarAktif && root.match != null && !root.match.matchDone && Time.realtimeSinceStartup - r0 < 300) { TekrarAvi(gor); yield return null; }
                rap.AppendLine("gecis " + gcAd + " tekrar " + (root.TekrarAktif ? "açıldı" : "açılmadı")); SabitDt = .05f; r0 = Time.realtimeSinceStartup;
                { int q = 0; while (root.TekrarAktif && Time.realtimeSinceStartup - r0 < 260) { yield return null; if (++q % 5 == 3 && root.TekrarAktif) yield return HakemKare(gcAd + "_tekrar" + (q / 5)); } } yield return Bekle(8);
                r0 = Time.realtimeSinceStartup; while (root.TekrarAktif && Time.realtimeSinceStartup - r0 < 60) { root.TekrarAtla(); yield return null; } yield return Bekle(40); { var M = root.match; if (M != null) { M.sc[0] = 11; M.sc[1] = 7; M.matchDone = true; M.between = true; M.betweenT = 1.4f; } }
                rap.AppendLine("gecis " + gcAd + " maç bitti " + (root.match != null && root.match.matchDone)); r0 = Time.realtimeSinceStartup; for (int q = 0; q < 400 && root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - r0 < 200; q++) { yield return new WaitForEndOfFrame(); if (q % 12 == 0 && q < 132) { var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); GcYaz(t, gcAd + "_son" + (q / 12).ToString("00")); Destroy(t); } yield return null; } rap.AppendLine("gecis " + gcAd + " son ekran " + root.ekran); yield return Bekle(20);
                botAcik = false; SabitDt = 0; root.AnaMenu(); yield return Bekle(12); gcAc = false; yield return Bekle(3); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            GameRoot.TekrarZorla = false; GameRoot.TurTohum = 0; Ayar.target = t0; Ayar.model = m0; Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value;
        }
    }
}
