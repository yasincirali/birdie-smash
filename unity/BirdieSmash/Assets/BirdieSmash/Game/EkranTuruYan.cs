// Yalnız ekran dalı (`ekran/kisa-yan-*`, `-bskip yan`): yana kaymanın önce/sonra videosu. Her maç karesi iki kez çekilir (zaman durur):
// a_ kayma kapalı (bugünkü hâl), b_ açık. Dört ekran boyunda iki çizgi topu.
using System.Collections;
using System.IO;
using UnityEngine;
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
            for (int i = 0; i < ad.Length; i++)
            {
                bool sag = b[i, 4] == 1; Match.TestSol = !sag; Match.TestSag = sag; Ayar.kamera = "yayin"; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b[i, 2] / 3f; Guvenli.alt = b[i, 3] / 3f; yield return Boyut(b[i, 0] / 3, b[i, 1] / 3); root.KameraDegisti();
                float t0 = Time.realtimeSinceStartup; int olay = 0, toplam = 0; botVurus = .2f;
                while (olay < 1 && Time.realtimeSinceStartup - t0 < 480)
                {
                    if (root.ekran != Ekran.Oyun) { root.StartMatch(false, false, false); root.GirisAtla(); botAcik = true; SahneKapat(true); SabitDt = .05f; yield return Bekle(5); }
                    if (root.TekrarAktif) root.TekrarAtla(); SahneKapat(true); var M = root.match; float h = root.YanHedef();
                    bool bas = M != null && M.s != null && M.s.from == "op" && M.icpt != null && M.icpt.who == "me" && M.icpt.t - M.s.t > .5f && (sag ? M.icpt.overhead && M.icpt.x - Court.MID > 2 && h > .3f : h < (b[i, 0] > 700 ? -.35f : -.5f));
                    if (!bas) { yield return null; continue; }
                    olay++; int n = 0, son = 0; float enX = 0; string vur = ""; SabitDt = 1e-6f; botAcik = false; SahneKapat(false); Guvenli.ust = b[i, 2]; Guvenli.alt = b[i, 3]; yield return Boyut(b[i, 0], b[i, 1]); botAcik = !sag; SabitDt = 1f / 30;
                    while (n < 80 && son < 10 && root.ekran == Ekran.Oyun && !root.TekrarAktif)
                    {
                        Reach R; if (sag && vur == "" && M.s != null && M.s.from == "op" && M.icpt != null && M.icpt.t - M.s.t < .07f && M.ReachInfo(out R)) { M.SwipeShot(new SwipeInput { dx = -30, dy = -270, speed = 2.4f, R = 52, dist = 6, side = 1 }); }
                        if (M.s != null && M.s.from == "me") vur = M.s.type;
                        yield return new WaitForEndOfFrame(); string k = ad[i] + "_" + olay + "_" + n.ToString("D3"); float x = root.YanTani; YanKare("b_" + k); enX = Mathf.Max(enX, Mathf.Abs(x));
                        bool ba = botAcik; botAcik = false; SabitDt = 1e-6f; GameRoot.YanGizle = true; yield return null; yield return new WaitForEndOfFrame(); YanKare("a_" + k);
                        GameRoot.YanGizle = false; SabitDt = 1f / 30; botAcik = ba; n++; toplam++;
                        bool uzak = M.icpt != null && M.icpt.who == "me" && M.s != null; son = !uzak && Mathf.Abs(x) < .04f && n > 25 ? son + 1 : 0; yield return null;
                    }
                    rap.AppendLine("yan " + ad[i] + " " + olay + " · " + n + " kare · en çok kayma " + enX.ToString("F2") + " m · vuruş " + vur + " · " + (Time.realtimeSinceStartup - t0).ToString("F0") + " sn"); File.WriteAllText(Path.Combine(dir, "yan.txt"), rap.ToString());
                }
                if (olay == 0) rap.AppendLine("yan " + ad[i] + " · çizgi topu çıkmadı"); SahneKapat(false); SabitDt = 0; botAcik = false; root.AnaMenu(); yield return Bekle(10);
            }
            Match.TestSol = Match.TestSag = false; Guvenli.test = false; Ayar.kamera = "yayin"; root.KameraDegisti(); File.WriteAllText(Path.Combine(dir, "yan.txt"), rap.ToString());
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
