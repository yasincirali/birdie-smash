// Ekran turu: online maçın başındaki rakip kartı (2026-12-27). `ekran/kisa-kart-*` → `-bskip kart`.
//   · On üç boy × dereceli, yerleşme, oda, arkadaş karnesi, uzun ad, kartsız; iki boyda dokuz dil ve ×2 yazı; sonda botlu ve hızlı maç (kartları değişmemeli).
//   · Oturum sahte, ağ yok: maç gerçek yoldan kurulur (OnlineMacKur), sonra oturum bırakılır; derece kaydına dokunulmaz.
using System.Collections;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class GameRoot
    {
        public void TaniOnlineMac(Oturum ot) { Online.dereceli = false; Online.oturum = ot; OnlineMacKur(); Online.oturum = null; }
        public void TaniOnlineKart(OyuncuKarti k, string ad, bool dereceli, string karne)
        {
            var st = match.stil.Clone(); st.isim = ad; st.kart = k; match.stil = st; kartKarne = karne; onlineYol = dereceli ? OnlineYol.Dereceli : OnlineYol.Oda; rakipKartT = 1.2f;
        }
    }

    public partial class EkranTuru
    {
        static readonly string[] KT_HAL = { "dereceli", "yerlesme", "oda", "karne", "uzunad", "kartsiz" };
        IEnumerator KtCek(string ad, string hal)
        {
            bool uzun = hal == "uzunad"; string isim = uzun ? "ShuttleKing_Istanbul_2026_Pro" : "Deniz"; int kupa = hal == "yerlesme" ? -1 : 946;
            var k = hal == "kartsiz" ? null : new OyuncuKarti { ad = isim, model = "robot", kupa = kupa, seviye = 14 };
            root.TaniOnlineKart(k, k == null ? L.T("Rakip") : isim, hal == "dereceli" || hal == "yerlesme" || uzun, hal == "karne" ? L.T("Bu sezon {0}–{1}", 2, 1) + " · " + L.T("toplam {0}–{1}", 5, 3) : null);
            for (int i = 0; i < 4; i++) { root.rakipKartT = 1.2f; yield return null; }
            root.rakipKartT = 1.2f; yield return Cek(ad + hal); rap.AppendLine(ad + hal + " · " + isim + " · " + (root.OnlineKartAlt() ?? "yalnız ad"));
        }
        IEnumerator KartTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            Ayar.antrenman = true; Ayar.dil = "tr"; Ayar.hareket = 0; Ayar.model = "oyuncak"; root.ModelDegisti(); Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; botAcik = false; int kupa0 = Derece.Kupa;
            root.TaniOnlineMac(SaRakip("robot", "Deniz", 946, 14)); yield return Bekle(30);
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); string on = "kt_" + RB_AD[i] + "_"; Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i];
                yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) rap.AppendLine(on + " BOY TUTMADI " + Screen.width + "x" + Screen.height); Ayar.dil = "tr"; yield return Bekle(6);
                foreach (var hal in KT_HAL) yield return KtCek(on, hal);
                if (i != 0 && i != 7) continue;
                foreach (var dl in new[] { "en", "id", "ms", "da", "ja", "ko", "zh", "th" }) { Ayar.dil = dl; yield return KtCek(on + dl + "_", "dereceli"); yield return KtCek(on + dl + "_", "yerlesme"); yield return KtCek(on + dl + "_", "karne"); }
                Ayar.dil = "tr"; Ayar.yaziTest = 2; yield return Bekle(6); foreach (var hal in new[] { "dereceli", "karne", "uzunad" }) yield return KtCek(on + "x2_", hal); Ayar.yaziTest = 0;
            }
            Guvenli.ust = 47; Guvenli.alt = 34; yield return Boyut(390, 844);
            root.AnaMenu(); yield return Bekle(10); root.StartMatch(false, false, false); yield return Bekle(10); root.rakipKartT = 1.2f; yield return Cek("kt_hizli_mac"); rap.AppendLine("hızlı maç · tarz " + root.match.stil.ad);
            root.AnaMenu(); yield return Bekle(10); root.BotBaslat(); yield return Bekle(10); for (int i = 0; i < 300 && root.HudKatman.PerdeVar; i++) yield return null; root.rakipKartT = 1.2f; yield return Bekle(3); root.rakipKartT = 1.2f; yield return Cek("kt_bot_mac"); rap.AppendLine("bot maçı · tarz " + root.match.stil.ad + " · kupa değişimi " + (Derece.Kupa - kupa0));
            root.AnaMenu(); Guvenli.test = false;
        }
    }
}
