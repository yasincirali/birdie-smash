// 2026-12-23, yalnız deneme dalı: ürün dosyasının ilk yüklenişi neyi bekliyor? Aynı dosyalar üç hâlde yüklenir: (A) sahne çizilirken, (B) hiçbir kamera çizmezken,
// (C) çizerken ama yüklemeden hemen önce 4 × 4'lük boş bir doku ekran kartına gönderilip beklemenin kendisi ölçülerek. Fark çizim beklemesi, B dosyanın kendi işi.
using System.Collections; using System.Collections.Generic; using System.IO; using UnityEngine; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static double YkOrta(List<double> l) { if (l.Count == 0) return 0; l.Sort(); return l[l.Count / 2]; }
        IEnumerator YukleTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null; yield return Bekle(20);
            var ids = new List<string>(); foreach (var kat in new[] { Kozmetik.SAPKA, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK }) foreach (var o in Kozmetik.Liste(kat)) if (!ids.Contains(o.id)) ids.Add(o.id);
            yield return Resources.UnloadUnusedAssets(); var sw = new System.Diagnostics.Stopwatch();
            foreach (var hal in new[] { "A", "B", "C" })
            {
                double[] top = new double[4], en = new double[4]; var ort = new[] { new List<double>(), new List<double>(), new List<double>(), new List<double>() }; var kare = new List<double>(); int n = 0; var kapali = new List<Camera>();
                if (hal == "B") { foreach (var c in Camera.allCameras) { c.enabled = false; kapali.Add(c); } for (int i = 0; i < 8; i++) yield return null; }
                foreach (var id in ids)
                {
                    adim = "yukle " + hal + " " + id; yield return null; kare.Add(Time.unscaledDeltaTime * 1000); var ms = new double[4]; if (hal == "B") foreach (var c in Camera.allCameras) { c.enabled = false; kapali.Add(c); }
                    if (hal == "C") { sw.Restart(); var b = new Texture2D(4, 4, TextureFormat.RGBA32, false); b.Apply(false, true); var rt = RenderTexture.GetTemporary(4, 4, 0); Graphics.Blit(b, rt); var ro = new Texture2D(4, 4, TextureFormat.RGBA32, false); RenderTexture.active = rt; ro.ReadPixels(new Rect(0, 0, 4, 4), 0, 0); RenderTexture.active = null; ms[3] = sw.Elapsed.TotalMilliseconds; RenderTexture.ReleaseTemporary(rt); Destroy(b); Destroy(ro); }
                    sw.Restart(); var t = Resources.Load<Texture2D>("karakter/sirt_" + id); ms[0] = sw.Elapsed.TotalMilliseconds; sw.Restart(); var tn = Resources.Load<Texture2D>("karakter/sirt_" + id + "_n"); ms[1] = sw.Elapsed.TotalMilliseconds;
                    sw.Restart(); var ta = Resources.Load<TextAsset>("karakter/aks/" + id); int boy = ta != null ? ta.bytes.Length : 0; ms[2] = sw.Elapsed.TotalMilliseconds;
                    if (t == null || tn == null) { if (ta != null) Resources.UnloadAsset(ta); continue; }
                    n++; for (int i = 0; i < 4; i++) { top[i] += ms[i]; ort[i].Add(ms[i]); if (ms[i] > en[i]) en[i] = ms[i]; }
                    rap.AppendLine("yukle " + hal + " " + id + " renk " + ms[0].ToString("F1") + " normal " + ms[1].ToString("F1") + " ag " + ms[2].ToString("F1") + " bekleme " + ms[3].ToString("F1") + " · ag " + (boy / 1024) + " KB · doku " + t.width + " " + t.format + " · kare " + (Time.unscaledDeltaTime * 1000).ToString("F0"));
                    Resources.UnloadAsset(t); Resources.UnloadAsset(tn); if (ta != null) Resources.UnloadAsset(ta);
                }
                foreach (var c in kapali) if (c != null) c.enabled = true; rap.AppendLine("yukleozet " + hal + " urun " + n + " orta renk/normal/ag/bekleme " + YkOrta(ort[0]).ToString("F1") + " / " + YkOrta(ort[1]).ToString("F1") + " / " + YkOrta(ort[2]).ToString("F1") + " / " + YkOrta(ort[3]).ToString("F1") + " · en " + en[0].ToString("F1") + " / " + en[1].ToString("F1") + " / " + en[2].ToString("F1") + " / " + en[3].ToString("F1") + " · kare orta " + YkOrta(kare).ToString("F0")); HzYaz(); yield return Bekle(5);
            }
        }
    }
}
