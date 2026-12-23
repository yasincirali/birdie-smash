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
        IEnumerator SeyrekTuru()
        {
            yield return Bekle(60); yield return Cek("00_ilk_kare"); Ayar.saha = "salon"; Ayar.model = "oyuncak"; Ayar.reduce = false; GameRoot.TekrarZorla = false; GameRoot.TekrarTurda = true;
            int[] H = { 7, 11, 21, 7, 11 }; int t0 = Ayar.target; bool hata = false;
            for (int i = 0; i < H.Length; i++)
            {
                yield return Boyut(268, 583); Ayar.target = H[i]; root.StartMatch(false, false, false); root.GirisAtla(); botAcik = true; botVurus = .2f; SabitDt = 1f / 30; yield return Bekle(5);
                float t = Time.realtimeSinceStartup; int n = 0, son = -99, enAz = 99; string s = ""; int a = 0, b = 0;
                while (root.ekran == Ekran.Oyun && root.match != null && !root.match.matchDone && Time.realtimeSinceStartup - t < 780)
                {
                    a = root.match.sc[0]; b = root.match.sc[1];
                    if (root.TekrarAktif)
                    {
                        n++; int no = a + b; if (son > 0) enAz = Mathf.Min(enAz, no - son); son = no; s += " " + a + "–" + b + " (" + (root.TekrarNeden == 1 ? "smaç" : "ralli " + root.TekrarRalli) + ")";
                        while (root.TekrarAktif && root.TekrarIlerleme < .3f) yield return null;
                        if (i < 3) { bool ba = botAcik; botAcik = false; yield return Cek("sey_" + H[i] + "_" + n); botAcik = ba; }
                        root.TekrarAtla(); while (root.TekrarAktif) yield return null;
                    }
                    yield return null;
                }
                bool bitti = root.match != null && root.match.matchDone, kotu = n > (H[i] <= 11 ? 1 : 2) || enAz < 6; hata |= kotu;
                rap.AppendLine("seyrek " + (root.match != null ? root.match.target : 0) + " sayı · " + (bitti ? "bitti" : "süre doldu") + " " + a + "–" + b + " · " + n + " tekrar:" + (s == "" ? " yok" : s) + (enAz < 99 ? " · en kısa ara " + enAz : "") + (kotu ? " · KURAL DIŞI" : "") + " · " + (Time.realtimeSinceStartup - t).ToString("F0") + " sn");
                File.WriteAllText(Path.Combine(dir, "seyrek.txt"), rap.ToString()); SabitDt = 0; botAcik = false; root.AnaMenu(); yield return Bekle(10);
            }
            Ayar.target = t0; GameRoot.TekrarTurda = false; rap.AppendLine(hata ? "seyrek: KURAL DIŞI" : "seyrek: kural tuttu");
        }
    }
}
