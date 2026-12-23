// Yalnız ekran dalı (`ekran/kisa-yarimson-*`, `-bskip yarimson`): tekrarın ikinci açısının sonu. En küçük iPhone, 16 Pro ve iPad'de her vuruş türünden bir
// tekrar; çevirmenin ortası, düşüş ve son kare. Rakip maskot (geniş kafa) olsun diye maç başka rakiple yeniden açılır.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        // Sayım için sahne çizilmez (bulutta kare 0,65 sn, r838'de hiçbir maç bitmedi): kameralar boş maskeyle döner, oyun kuralı ve tekrar aynen işler.
        readonly System.Collections.Generic.Dictionary<Camera, int> maske = new System.Collections.Generic.Dictionary<Camera, int>();
        void SahneKapat(bool kapat)
        {
            if (kapat) foreach (var c in Camera.allCameras) { if (c.cullingMask != 0) { maske[c] = c.cullingMask; c.cullingMask = 0; } }
            else { foreach (var m in maske) if (m.Key != null) m.Key.cullingMask = m.Value; maske.Clear(); }
        }
        IEnumerator SeyrekBoy(int[,] b, int q, int bol)
        {
            Guvenli.ust = b[q, 2] / (float)bol; Guvenli.alt = b[q, 3] / (float)bol; Guvenli.sol = Guvenli.sag = 0; yield return Boyut(b[q, 0] / bol, b[q, 1] / bol);
        }
        IEnumerator YarimSonTuru()
        {
            yield return Bekle(60); Ayar.saha = "salon"; Ayar.model = "oyuncak"; Ayar.reduce = false; int[,] b = { { 480, 852, 30, 0 }, { 603, 1311, 93, 51 }, { 1024, 1366, 24, 20 } }; string[] ad = { "kucuk", "16pro", "ipad" }; Guvenli.test = true;
            for (int q = 0; q < 3; q++)
            {
                yield return SeyrekBoy(b, q, 3); GameRoot.TekrarZorla = true; root.StartMatch(false, false, false); root.GirisAtla(); botAcik = true; yield return Bekle(5);
                float t0 = Time.realtimeSinceStartup; var gorulen = new HashSet<string>(); int say = 0, atla = 0;
                while (gorulen.Count < 4 && say < 6 && Time.realtimeSinceStartup - t0 < 1000)
                {
                    while (!root.TekrarAktif && root.ekran == Ekran.Oyun && Time.realtimeSinceStartup - t0 < 1000) { SahneKapat(true); TekrarAvi(gorulen); if (SabitDt == 0) SabitDt = .05f; yield return null; }
                    if (!root.TekrarAktif) break; string tur = root.TekrarTani.Split(' ')[0];
                    if (gorulen.Contains(tur) && !(tur == "FileOnu" && say < 5 && ++atla < 9)) { root.TekrarAtla(); while (root.TekrarAktif) yield return null; continue; }
                    gorulen.Add(tur); say++; SahneKapat(false); SabitDt = 1e-6f; yield return SeyrekBoy(b, q, 1); SabitDt = 1f / 30; string k = "ys_" + ad[q] + "_" + say + "_" + tur + "_"; int n = 0;
                    foreach (float e in new[] { .5f, .66f, .8f, .92f }) { while (root.TekrarAktif && root.TekrarIlerleme < e) yield return null; if (!root.TekrarAktif) break; yield return Cek(k + (n++)); }
                    rap.AppendLine("yarimson " + ad[q] + " " + say + " " + tur + " · " + root.TekrarTani); File.WriteAllText(Path.Combine(dir, "yarimson.txt"), rap.ToString());
                    root.TekrarAtla(); while (root.TekrarAktif) yield return null; SabitDt = 1e-6f; yield return SeyrekBoy(b, q, 3); SabitDt = .05f;
                }
                SahneKapat(false); SabitDt = 0; botVurus = .2f; botAcik = false; GameRoot.TekrarZorla = false; root.AnaMenu(); yield return Bekle(10);
            }
            Guvenli.test = false;
        }
    }
}
