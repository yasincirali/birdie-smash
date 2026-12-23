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
            int[,] b = { { 1024, 1366, 24, 20 }, { 480, 852, 30, 0 }, { 603, 1311, 93, 51 }, { 660, 1434, 93, 51 }, { 603, 1311, 93, 51 } }; string[] ad = { "ipad", "kucuk", "16pro", "promax", "16pro_alcak" };
            for (int i = 0; i < ad.Length; i++)
            {
                Ayar.kamera = i == 4 ? "alcak" : "yayin"; Guvenli.test = true; Guvenli.ust = b[i, 2]; Guvenli.alt = b[i, 3]; Guvenli.sol = Guvenli.sag = 0; int kw = b[i, 0] / 3, kh = b[i, 1] / 3; Guvenli.ust = b[i, 2] / 3f; Guvenli.alt = b[i, 3] / 3f; yield return Boyut(kw, kh); root.KameraDegisti();
                float t0 = Time.realtimeSinceStartup; int olay = 0, toplam = 0; botVurus = .2f;
                while (olay < 1 && Time.realtimeSinceStartup - t0 < 600)
                {
                    if (root.ekran != Ekran.Oyun) { root.StartMatch(false, false, false); root.GirisAtla(); botAcik = true; SabitDt = .05f; yield return Bekle(5); }
                    if (root.TekrarAktif) root.TekrarAtla(); var M = root.match; float h = root.YanHedef();
                    bool bas = M != null && M.s != null && M.icpt != null && M.icpt.who == "me" && M.icpt.t - M.s.t > .45f && (h < (i == 0 ? -.4f : -.5f));
                    if (!bas) { yield return null; continue; }
                    olay++; int n = 0, son = 0; float enX = 0; SabitDt = 1e-6f; botAcik = false; Guvenli.ust = b[i, 2]; Guvenli.alt = b[i, 3]; yield return Boyut(b[i, 0], b[i, 1]); botAcik = true; SabitDt = 1f / 30;
                    while (n < 110 && son < 14 && root.ekran == Ekran.Oyun && !root.TekrarAktif)
                    {
                        yield return new WaitForEndOfFrame(); string k = ad[i] + "_" + olay + "_" + n.ToString("D3"); float x = root.YanTani; YanKare("b_" + k); enX = Mathf.Max(enX, Mathf.Abs(x));
                        bool ba = botAcik; botAcik = false; SabitDt = 1e-6f; GameRoot.YanGizle = true; yield return null; yield return new WaitForEndOfFrame(); YanKare("a_" + k);
                        GameRoot.YanGizle = false; SabitDt = 1f / 30; botAcik = ba; n++; toplam++;
                        bool uzak = M.icpt != null && M.icpt.who == "me" && M.s != null; son = !uzak && Mathf.Abs(x) < .04f && n > 25 ? son + 1 : 0; yield return null;
                    }
                    rap.AppendLine("yan " + ad[i] + " " + olay + " · " + n + " kare · en çok kayma " + enX.ToString("F2") + " m · top x " + (M.s != null ? (M.s.x - Court.MID).ToString("F2") : "-")); File.WriteAllText(Path.Combine(dir, "yan.txt"), rap.ToString()); SabitDt = .05f;
                }
                SabitDt = 0; botAcik = false; root.AnaMenu(); yield return Bekle(10); rap.AppendLine("yan " + ad[i] + " · " + olay + " olay · " + toplam + " kare · " + (Time.realtimeSinceStartup - t0).ToString("F0") + " sn");
            }
            Guvenli.test = false; Ayar.kamera = "yayin"; root.KameraDegisti();
        }
    }
}
