// Yalnız ekran dalı (`ekran/kisa-yan-*`, `-bskip yan`): yana kaymanın önce/sonra videosu. Her maç karesi iki kez çekilir (zaman durur):
// a_ kayma kapalı (bugünkü hâl), b_ açık. Dört ekran boyunda iki çizgi topu.
using System.Collections;
using System.IO;
using UnityEngine;
using Unity.Profiling;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        void YanKare(string ad)
        {
            var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply();
            File.WriteAllBytes(Path.Combine(dir, ad + ".jpg"), t.EncodeToJPG(88)); Destroy(t);
        }
        IEnumerator YanTuru()
        {
            yield return Bekle(60); yield return Cek("00_ilk_kare"); Ayar.saha = "salon"; Ayar.model = "oyuncak"; Ayar.reduce = false; GameRoot.TekrarZorla = false;
            int[,] b = { { 744, 1133, 24, 20, 1 }, { 744, 1133, 24, 20, 0 }, { 480, 852, 30, 0, 0 }, { 1024, 1366, 24, 20, 0 }, { 660, 1434, 93, 51, 0 }, { 603, 1311, 93, 51, 0 }, { 480, 852, 30, 0, 1 } }; string[] ad = { "mini_smac", "mini", "kucuk", "ipad", "promax", "16pro", "kucuk_smac" };
            pfK = new ProfilerRecorder[PF_AD.Length]; for (int i = 0; i < pfK.Length; i++) try { pfK[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, PF_AD[i]); } catch (System.Exception) { }
            for (int i = 0; i < ad.Length; i++) if (i == 0 || i == 5)   // son hâl: iPad mini'de smaç ve 16 Pro
            {
                bool sag = b[i, 4] == 1; Match.TestSol = !sag; Match.TestSag = sag; Ayar.kamera = "yayin"; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b[i, 2] / 3f; Guvenli.alt = b[i, 3] / 3f; yield return Boyut(b[i, 0] / 3, b[i, 1] / 3); root.KameraDegisti();
                float t0 = Time.realtimeSinceStartup; int olay = 0, toplam = 0; botVurus = .2f;
                while (olay < 1 && Time.realtimeSinceStartup - t0 < 480)
                {
                    if (root.ekran != Ekran.Oyun) { root.StartMatch(false, false, false); root.GirisAtla(); botAcik = true; SahneKapat(true); SabitDt = .05f; yield return Bekle(5); }
                    if (root.TekrarAktif) root.TekrarAtla(); SahneKapat(true); var M = root.match; float h = root.YanHedef();
                    bool bas = M != null && M.s != null && M.s.from == "op" && M.icpt != null && M.icpt.who == "me" && M.icpt.t - M.s.t > .5f && (sag ? M.icpt.overhead && M.icpt.x - Court.MID > 2 && h > .3f : h < (b[i, 0] > 700 ? -.35f : -.9f));
                    if (!bas) { yield return null; continue; }
                    olay++; int n = 0, son = 0; float enX = 0; string vur = ""; double[] ua = new double[4], ub = new double[4]; long ea = 0, eb = 0; int un = 0; bool sure = false; SabitDt = 1e-6f; botAcik = false; SahneKapat(false); Guvenli.ust = b[i, 2]; Guvenli.alt = b[i, 3]; yield return Boyut(b[i, 0], b[i, 1]); botAcik = !sag; SabitDt = 1f / 30;
                    while (n < 80 && son < 10 && root.ekran == Ekran.Oyun && !root.TekrarAktif)
                    {
                        Reach R; if (sag && vur == "" && M.s != null && M.s.from == "op" && M.icpt != null && M.icpt.t - M.s.t < .07f && M.ReachInfo(out R)) { M.SwipeShot(new SwipeInput { dx = -30, dy = -270, speed = 2.4f, R = 52, dist = 6, side = 1 }); }
                        if (M.s != null && M.s.from == "me") vur = M.s.type;
                        yield return new WaitForEndOfFrame(); string k = ad[i] + "_" + olay + "_" + n.ToString("D3"); float x = root.YanTani; YanKare("b_" + k); enX = Mathf.Max(enX, Mathf.Abs(x));
                        bool ba = botAcik; botAcik = false; SabitDt = 1e-6f; GameRoot.YanGizle = true; yield return null; var vb = new long[4]; for (int z = 0; z < 4; z++) vb[z] = pfK[z].Valid ? pfK[z].LastValue : 0; yield return new WaitForEndOfFrame(); YanKare("a_" + k);
                        GameRoot.YanGizle = false; yield return null;
                        if (Mathf.Abs(x) > .3f) { for (int z = 0; z < 4; z++) { ub[z] += vb[z]; ua[z] += pfK[z].Valid ? pfK[z].LastValue : 0; } ea = System.Math.Max(ea, pfK[0].LastValue); eb = System.Math.Max(eb, vb[0]); un++; }
                        if (!sure && Mathf.Abs(x) > .8f * Mathf.Min(1, Mathf.Abs(root.YanHedef())) && Mathf.Abs(x) > .35f) { sure = true; yield return YanSure(ad[i], x); }
                        SabitDt = 1f / 30; botAcik = ba; n++; toplam++;
                        bool uzak = M.icpt != null && M.icpt.who == "me" && M.s != null; son = !uzak && Mathf.Abs(x) < .04f && n > 25 ? son + 1 : 0; yield return null;
                    }
                    rap.AppendLine("yan " + ad[i] + " " + olay + " · " + n + " kare · en çok kayma " + enX.ToString("F2") + " m · vuruş " + vur + " · kaymış " + un + " kare: üçgen " + YanF(ua[0] / un) + " → " + YanF(ub[0] / un) + " · en çok " + ea + " → " + eb + " · çizim " + YanF(ua[2] / un) + " → " + YanF(ub[2] / un) + " · " + (Time.realtimeSinceStartup - t0).ToString("F0") + " sn"); File.WriteAllText(Path.Combine(dir, "yan.txt"), rap.ToString());
                }
                if (olay == 0) rap.AppendLine("yan " + ad[i] + " · çizgi topu çıkmadı"); SahneKapat(false); SabitDt = 0; botAcik = false; root.AnaMenu(); yield return Bekle(10);
            }
            yield return YanDur(b, 5);
            Match.TestSol = Match.TestSag = false; Guvenli.test = false; Ayar.kamera = "yayin"; root.KameraDegisti(); File.WriteAllText(Path.Combine(dir, "yan.txt"), rap.ToString());
        }
        static string YanF(double v) { return v.ToString("0"); }
        // Aynı anın çizim süresi, kayma kapalı ve açık (dönüşümlü 14'er kez): bulut makinesinin hızı iki tarafta aynı.
        IEnumerator YanSure(string ad, float x)
        {
            var l = new[] { new System.Collections.Generic.List<double>(), new System.Collections.Generic.List<double>() }; var sw = new System.Diagnostics.Stopwatch(); bool ba = botAcik; botAcik = false; SabitDt = 1e-6f; var t = new Texture2D(4, 4, TextureFormat.RGB24, false);
            for (int i = 0; i < 28; i++) { GameRoot.YanGizle = i % 2 == 0; yield return null; sw.Restart(); yield return new WaitForEndOfFrame(); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, 4, 4), 0, 0); if (i > 3) l[i % 2].Add(sw.Elapsed.TotalMilliseconds); }
            Destroy(t); GameRoot.YanGizle = false; SabitDt = 1f / 30; botAcik = ba; l[0].Sort(); l[1].Sort(); rap.AppendLine("yan süre " + ad + " · kayma " + x.ToString("F2") + " m · ortanca kare " + l[0][l[0].Count / 2].ToString("F1") + " → " + l[1][l[1].Count / 2].ToString("F1") + " ms");
        }
        // Kameranın bugünkü gibi durduğu yerler: servis atışı, sayı tekrarı, hareketi azalt.
        IEnumerator YanDur(int[,] b, int q)
        {
            Guvenli.ust = b[q, 2] / 3f; Guvenli.alt = b[q, 3] / 3f; yield return Boyut(b[q, 0] / 3, b[q, 1] / 3); root.KameraDegisti(); Match.TestSol = true; Match.TestSag = false;
            float t0 = Time.realtimeSinceStartup, sx = 0, tx = 0, kx = 0; int ser = 0, tk = 0; bool once = true; GameRoot.TekrarZorla = true; botVurus = .2f; root.StartMatch(false, false, false); root.GirisAtla(); botAcik = true; SabitDt = .05f; yield return Bekle(5);
            while (Time.realtimeSinceStartup - t0 < 240 && (ser < 14 || tk < 12) && root.ekran == Ekran.Oyun)
            {
                var M = root.match; SahneKapat(true);
                if (root.TekrarAktif)
                {
                    SabitDt = 1e-6f; GameRoot.YanGizle = true; yield return null; yield return new WaitForEndOfFrame(); var p0 = root.cam.transform.position; var m0 = root.cam.projectionMatrix; float g0 = root.YanTani; GameRoot.YanGizle = false; yield return null; yield return new WaitForEndOfFrame();
                    if (root.TekrarAktif) { float d = (root.cam.transform.position - p0).magnitude; for (int z = 0; z < 16; z++) d = Mathf.Max(d, Mathf.Abs(root.cam.projectionMatrix[z] - m0[z])); tx = Mathf.Max(tx, d); kx = Mathf.Max(kx, Mathf.Abs(g0)); tk++; }
                    if (tk == 6) { SahneKapat(false); yield return null; yield return Cek("yan_tekrar"); } SabitDt = .2f; yield return null; SabitDt = .05f; continue;
                }
                bool var = M != null && M.s != null; if (var && once == false) { ser++; sx = Mathf.Max(sx, Mathf.Abs(root.YanTani)); } once = var; yield return null;
            }
            rap.AppendLine("yan dur · servis " + ser + " atış, en çok kayma " + sx.ToString("F3") + " m · tekrar " + tk + " kare, kapalı/açık kamera farkı en çok " + tx.ToString("F5") + " (alttaki kayma " + kx.ToString("F2") + " m)");
            botAcik = false; SahneKapat(false); GameRoot.TekrarZorla = false; root.AnaMenu(); yield return Bekle(10);
            Ayar.reduce = true; float ax = 0, hx = 0; int an = 0; t0 = Time.realtimeSinceStartup; root.StartMatch(false, false, false); root.GirisAtla(); botAcik = true; SabitDt = .05f; yield return Bekle(5);
            while (Time.realtimeSinceStartup - t0 < 150 && (hx < .8f || an < 300) && root.ekran == Ekran.Oyun) { SahneKapat(true); if (root.TekrarAktif) root.TekrarAtla(); ax = Mathf.Max(ax, Mathf.Abs(root.YanTani)); hx = Mathf.Max(hx, Mathf.Abs(root.YanHedef())); an++; yield return null; }
            rap.AppendLine("yan azalt · " + an + " kare · kayma en çok " + ax.ToString("F3") + " m (açıkken istenecek olan " + hx.ToString("F2") + " m)"); Ayar.reduce = false; SabitDt = 0; botAcik = false; SahneKapat(false); root.AnaMenu(); yield return Bekle(10);
        }
        // Çizgi topu aranırken sahne çizilmez (bulutta kare 0,65 sn): kameralar boş maskeyle döner.
        readonly System.Collections.Generic.Dictionary<Camera, int> maske = new System.Collections.Generic.Dictionary<Camera, int>();
        void SahneKapat(bool kapat)
        {
            if (kapat) foreach (var c in Camera.allCameras) { if (c.cullingMask != 0) { maske[c] = c.cullingMask; c.cullingMask = 0; } }
            else { foreach (var m in maske) if (m.Key != null) m.Key.cullingMask = m.Value; maske.Clear(); }
        }
    }
}
