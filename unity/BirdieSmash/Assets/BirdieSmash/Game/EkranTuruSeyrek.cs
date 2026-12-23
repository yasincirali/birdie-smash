// Yalnız ekran dalı (`ekran/kisa-seyrek-*`, `-bskip seyrek`): seyrek tekrar kuralı gerçek maçta. Bot 7, 11 ve 21 sayılık maçı sonuna kadar oynar,
// tekrarlar kendiliğinden gelir (TekrarZorla kapalı); kaçıncı sayıda geldiği yazılır. Beklenen: 7 ve 11'de en çok 1, 21'de en çok 2, arada en az 6 sayı.
using System.Collections;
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
        IEnumerator SeyrekTuru()
        {
            yield return Bekle(60); yield return Cek("00_ilk_kare"); Ayar.saha = "salon"; Ayar.model = "oyuncak"; Ayar.reduce = false; GameRoot.TekrarZorla = false; GameRoot.TekrarTurda = true;
            int[] H = { 7, 11, 21, 11, 21, 7 }; int[,] b = { { 480, 852, 30, 0 }, { 1024, 1366, 24, 20 }, { 603, 1311, 93, 51 } }; string[] ad = { "kucuk", "ipad", "16pro" };
            int t0 = Ayar.target; bool hata = false; bool[] cekildi = new bool[3]; Guvenli.test = true; float bas = Time.realtimeSinceStartup;
            for (int i = 0; i < H.Length && Time.realtimeSinceStartup - bas < 2600; i++)
            {
                int q = cekildi[1] ? 0 : 1; cekildi[0] = true;
                yield return SeyrekBoy(b, q, 3); Ayar.target = H[i]; root.StartMatch(false, false, false); root.GirisAtla(); botAcik = true; botVurus = .2f; SabitDt = .05f; yield return Bekle(5);
                float t = Time.realtimeSinceStartup; int kareSay = 0, n = 0, son = -99, enAz = 99; string s = ""; int a = 0, c = 0;
                while (root.ekran == Ekran.Oyun && root.match != null && !root.match.matchDone && Time.realtimeSinceStartup - t < 1100)
                {
                    SahneKapat(true); kareSay++;
                    a = root.match.sc[0]; c = root.match.sc[1];
                    if (root.TekrarAktif)
                    {
                        n++; int no = a + c; if (son > 0) enAz = Mathf.Min(enAz, no - son); son = no; s += " " + a + "–" + c + " (" + (root.TekrarNeden == 1 ? "smaç" : "ralli " + root.TekrarRalli) + ")";
                        if (!cekildi[q])
                        {   // giriş, orta, çıkış ve maça dönüş kareleri gerçek boyda; boy değişirken zaman durur
                            cekildi[q] = true; SahneKapat(false); string k = "sey_" + ad[q] + "_"; SabitDt = 1e-6f; yield return SeyrekBoy(b, q, 1); SabitDt = 1f / 30;
                            for (int f = 0; f < 5; f++) { yield return Cek(k + "0_giris" + f); yield return Bekle(2); }
                            while (root.TekrarAktif && root.TekrarIlerleme < .5f) yield return null; yield return Cek(k + "1_orta");
                            while (root.TekrarAktif && root.TekrarIlerleme < .93f) yield return null; for (int f = 0; f < 9; f++) { yield return Cek(k + "2_cikis" + f + (root.TekrarAktif ? "" : "_mac")); yield return Bekle(3); }
                            SabitDt = 1e-6f; yield return SeyrekBoy(b, q, 3); SabitDt = .05f;
                        }
                        else { root.TekrarAtla(); while (root.TekrarAktif) yield return null; }
                    }
                    yield return null;
                }
                bool bitti = root.match != null && root.match.matchDone; if (bitti) { a = root.match.sc[0]; c = root.match.sc[1]; }
                SahneKapat(false); bool sonda = false; for (int f = 0; bitti && f < 160 && root.ekran == Ekran.Oyun; f++) { sonda |= root.TekrarAktif; yield return null; }   // maçı bitiren sayıdan sonra 8 sn tekrar gelmemeli
                bool kotu = n > (H[i] <= 11 ? 1 : 2) || enAz < 6 || sonda; hata |= kotu;
                rap.AppendLine("seyrek " + H[i] + " sayı · " + ad[q] + " · " + (bitti ? "bitti" : "süre doldu") + " " + a + "–" + c + " · " + n + " tekrar:" + (s == "" ? " yok" : s) + (enAz < 99 ? " · en kısa ara " + enAz : "") + " · maç sonunda tekrar " + (sonda ? "VAR" : "yok") + (kotu ? " · KURAL DIŞI" : "") + " · " + (Time.realtimeSinceStartup - t).ToString("F0") + " sn · " + kareSay + " kare");
                File.WriteAllText(Path.Combine(dir, "seyrek.txt"), rap.ToString()); SabitDt = 0; botAcik = false; root.AnaMenu(); yield return Bekle(10);
            }
            Guvenli.test = false;
            Ayar.target = t0; GameRoot.TekrarTurda = false; rap.AppendLine(hata ? "seyrek: KURAL DIŞI" : "seyrek: kural tuttu");
        }
    }
}
