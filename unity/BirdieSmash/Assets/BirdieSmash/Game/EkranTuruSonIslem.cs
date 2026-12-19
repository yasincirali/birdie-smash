// Son işlem ve seyirci turu (2026-12-19, `ekran/kisa-sonislem-*` dalı, `-bskip sonislem`). yasin: "görseli bitti demeden önce
// farklı kameralarda ekran ölçümüyle doğrula" ve aynı gün "Vuruşlar adımlamaları ... çok net görmek istiyorum ... ışık patlama vs
// gibi şeylerle görünmez kılmayalım".
//  - Her saha × üç kamera (yayın, alçak, üstten): maç sürerken zaman durdurulur (timeScale 0), aynı kare son işlem kapalı
//    (sonislem_<saha>_<kamera>_once.png) ve açık (..._sonra.png) çekilir. sonislem.txt: oyuncu/hakem/tüy elipsleri (piksel), son
//    işlem durumu, renk uzayı. tool/sonislem_olc.py iki kareyi karşılaştırır: oyuncu elipsi içinde fark ve kenar keskinliği,
//    parlamanın nereye düştüğü, kırpılan piksel oranı.
//  - Seyirci yakın çekimleri (tribun_<saha>_<durum>.png): boşta, heyecan (alkış), sayı sevinci (kalkış/kollar yukarı), dalga.
//    Durum TribunTick'e doğrudan verilir (GameRoot'un o karedeki değerini ezer).
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator SonIslemTuru()
        {
            var sb = new StringBuilder("# sonislem turu · " + Screen.width + "x" + Screen.height + " · renk uzayı " + QualitySettings.activeColorSpace + "\n");
            string kam0 = Ayar.kamera; Ayar.model = "oyuncak";
            foreach (var sh in CourtView.SIRA)
            {
                Ayar.saha = sh; root.SahaDegisti();
                foreach (var km in GameRoot.KAMERA_SIRA)
                {
                    Ayar.kamera = km; root.KameraDegisti(); root.StartMatch(false, false, false); botAcik = true;
                    yield return Bekle(90);
                    float ts = Time.timeScale; Time.timeScale = 0; yield return Bekle(3);
                    string ad = "sonislem_" + sh + "_" + km;
                    SonIslem.Zorla = 0; yield return Bekle(2); yield return Cek(ad + "_once");
                    SonIslem.Zorla = 1; yield return Bekle(2); yield return Cek(ad + "_sonra");
                    sb.Append(ad).Append(" · durum ").Append(SonIslem.Durum).Append(" · parlak ").Append(SonIslem.Parlak.Count);
                    if (SonIslem.Ornek != null)
                        foreach (var e in SonIslem.Ornek.Elipsler()) if (e.z > 0)
                                sb.Append(" · elips ").Append((e.x * Screen.width).ToString("F0")).Append(',').Append(((1 - e.y) * Screen.height).ToString("F0"))
                                  .Append(',').Append((e.z * Screen.width).ToString("F0")).Append(',').Append((e.w * Screen.height).ToString("F0"));   // merkez x, y (üstten), yarıçap x, y
                    sb.Append('\n');
                    SonIslem.Zorla = -1; Time.timeScale = ts; botAcik = false; root.AnaMenu(); yield return Bekle(5);
                }
                // seyirci yakın çekimi: arka tribün ortası, korttan bakış (yatay kare)
                root.StartMatch(false, false, false); botAcik = false; yield return Bekle(30);
                float t0 = Time.timeScale; Time.timeScale = 0;
                var hedef = Kit.W(Court.MID + 1.6f, -2.0f, 1.0f); var ofs = new Vector3(0, .5f, -6.2f);
                var durumlar = new[] { "bosta", "heyecan", "sevinc", "dalga" };
                foreach (var d in durumlar)
                {
                    float hey = d == "heyecan" ? 1 : 0, sic = d == "sevinc" ? .5f : 0, dal = d == "dalga" ? Court.MID + 1.6f : -99;
                    for (int i = 0; i < 3; i++) { CourtView.TribunTick(Time.time + i * .07f, hey, sic, dal); yield return null; }
                    CourtView.TribunTick(Time.time, hey, sic, dal);
                    yield return YakinNokta("tribun_" + sh + "_" + d, hedef, ofs, 1280, 720);
                }
                // yan tribün (sol), yayın kamerasının gördüğü uzak yarı
                CourtView.TribunTick(Time.time, 0, 0, -99);
                yield return YakinNokta("tribun_" + sh + "_yan", Kit.W(-1.8f, 2.2f, 1.0f), new Vector3(4.5f, .9f, -2.5f), 1280, 720);
                Time.timeScale = t0; root.AnaMenu(); yield return Bekle(5);
            }
            Ayar.kamera = kam0; root.KameraDegisti();
            sb.Append("tani · ").Append(Kalite.Tani).Append('\n');
            File.WriteAllText(Path.Combine(dir, "sonislem.txt"), sb.ToString());
            rap.Append(sb);
        }
    }
}
