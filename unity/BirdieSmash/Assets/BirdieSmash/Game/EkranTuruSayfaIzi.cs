// Yalnız deneme dalı (2026-12-23): sayfa açılışındaki uzun karenin hangi motor adımında geçtiği. Her PlayerLoop adımı saatlenir; 60 ms'yi aşan kare dökümüyle yazılır.
using System.Collections; using System.Collections.Generic; using UnityEngine; using UnityEngine.LowLevel; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static readonly System.Diagnostics.Stopwatch siSaat = System.Diagnostics.Stopwatch.StartNew(); static readonly Dictionary<string, double> siAd = new Dictionary<string, double>(); static double siBas; static string siKam = "";
        struct SiIz { }
        static PlayerLoopSystem SiSar(PlayerLoopSystem s, string ust)
        {
            if (s.subSystemList == null || s.subSystemList.Length == 0) return s; var l = new List<PlayerLoopSystem>();
            foreach (var c0 in s.subSystemList)
            {
                var c = SiSar(c0, c0.type != null ? c0.type.Name : "?"); if (c.subSystemList != null && c.subSystemList.Length > 0) { l.Add(c); continue; }
                string ad = ust + "/" + (c.type != null ? c.type.Name : "?"); double b = 0;
                l.Add(new PlayerLoopSystem { type = typeof(SiIz), updateDelegate = () => b = siSaat.Elapsed.TotalMilliseconds }); l.Add(c);
                l.Add(new PlayerLoopSystem { type = typeof(SiIz), updateDelegate = () => { double d = siSaat.Elapsed.TotalMilliseconds - b, v; siAd.TryGetValue(ad, out v); siAd[ad] = v + d; } });
            }
            s.subSystemList = l.ToArray(); return s;
        }
        static string SiDok() { var l = new List<KeyValuePair<string, double>>(siAd); l.Sort((a, b) => b.Value.CompareTo(a.Value)); string o = ""; for (int i = 0; i < l.Count && i < 6; i++) if (l[i].Value > 3) o += " " + l[i].Key + "=" + l[i].Value.ToString("F0"); return o + (siKam != "" ? " kameralar" + siKam : ""); }
        IEnumerator SayfaIziTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null; Ayar.antrenman = true; iz = null; temas = null; botAcik = false; Rakipler.Tohum = 1;
            root.AnaMenu(); root.ui.Kirlet(); root.ui.SekmeAc(Sekme.Oyna); yield return Bekle(60);
            PlayerLoop.SetPlayerLoop(SiSar(PlayerLoop.GetCurrentPlayerLoop(), "")); Camera.onPostRender += c => siKam += " " + c.name + "/" + c.cullingMask; var ui = root.ui; yield return null;
            var l = new List<KeyValuePair<string, System.Action>> {
                new KeyValuePair<string, System.Action>("diger", ui.DigerModlarAc), new KeyValuePair<string, System.Action>("kariyer", () => ui.SekmeAc(Sekme.Kariyer)), new KeyValuePair<string, System.Action>("kupa", ui.KupaVitrinAc), new KeyValuePair<string, System.Action>("profil", () => ui.SekmeAc(Sekme.Profil)),
                new KeyValuePair<string, System.Action>("soyunma", () => ui.SekmeAc(Sekme.Soyunma)), new KeyValuePair<string, System.Action>("oyna", () => ui.SekmeAc(Sekme.Oyna)) };
            int[] BEK = { 15, 15, 15, 25, 40, 9 };
            for (int tur = 0; tur < BEK.Length; tur++) foreach (var s in l)
            {
                for (int f = -BEK[tur]; f < 25; f++)
                {
                    if (f == 0) { double c0 = siSaat.Elapsed.TotalMilliseconds; s.Value(); rap.AppendLine("sayfaiz " + tur + " " + s.Key + " çağrı " + (siSaat.Elapsed.TotalMilliseconds - c0).ToString("F0")); }
                    siAd.Clear(); siKam = ""; int gc = System.GC.CollectionCount(0); siBas = siSaat.Elapsed.TotalMilliseconds; yield return null; double d = siSaat.Elapsed.TotalMilliseconds - siBas;
                    if (d > 60) rap.AppendLine("sayfaiz " + tur + " " + s.Key + " kare " + f + " " + d.ToString("F0") + " ms" + (System.GC.CollectionCount(0) > gc ? " GC" : "") + SiDok());
                }
                if (s.Key == "diger" || s.Key == "kupa") ui.Geri();
            }
            rap.AppendLine("hiz_bitti"); HzYaz();
        }
    }
}
