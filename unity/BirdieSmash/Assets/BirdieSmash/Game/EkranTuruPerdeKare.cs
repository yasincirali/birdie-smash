using UnityEngine; using System.IO; using System.Text; using System.Collections; using System.Collections.Generic;
namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator PerdeKareTuru()
        {
            var sb = new StringBuilder("n;evre;ortu;maske;ms\n"); var son = new List<Texture2D>(); var ad = new List<string>(); int n = 0, sonra = 0; float t = Time.realtimeSinceStartup; var hud = root.HudKatman; var w = new WaitForEndOfFrame();
            while (sonra < 5 && n < 900)
            {
                yield return w; int e = hud.DeneEvre; float a = Time.realtimeSinceStartup; n++; var x = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); x.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); x.Apply();
                son.Add(x); ad.Add(n.ToString("000") + "_e" + e); sb.AppendLine(n + ";" + e + ";" + hud.PerdeOrtu.ToString("0.000") + ";" + root.cam.cullingMask + ";" + ((a - t) * 1000).ToString("0")); if (e == 2 && son.Count > 2) { Destroy(son[0]); son.RemoveAt(0); ad.RemoveAt(0); } if (e == 0) sonra++; t = Time.realtimeSinceStartup;
            }
            for (int i = 0; i < son.Count; i++) File.WriteAllBytes(Path.Combine(dir, "k" + ad[i] + ".png"), son[i].EncodeToPNG());
            for (int i = 0; i < 20; i++) yield return null; yield return w; { var x = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); x.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); x.Apply(); File.WriteAllBytes(Path.Combine(dir, "son.png"), x.EncodeToPNG()); }
            File.WriteAllText(Path.Combine(dir, "perde.csv"), sb.ToString()); Ayar.antrenman = true; Ayar.Kaydet(); PlayerPrefs.Save(); yield return null;
        }
    }
}
