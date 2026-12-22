// Son işlem ve seyirci turu (2026-12-19, `ekran/kisa-sonislem-*` dalı, `-bskip sonislem`). yasin: "görseli bitti demeden önce
// farklı kameralarda ekran ölçümüyle doğrula" ve aynı gün "Vuruşlar adımlamaları ... çok net görmek istiyorum ... ışık patlama vs
// gibi şeylerle görünmez kılmayalım".
//  - Her saha × üç kamera (yayın, alçak, üstten): maç sürerken aynı kare son işlem kapalı (sonislem_<saha>_<kamera>_once.png)
//    ve açık (..._sonra.png) çizilir (CiftCek). sonislem.txt: oyuncu/hakem/tüy elipsleri (piksel), son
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
            {   // yalnız sınama dalı: menü dokunuş sesleri dökümü, saha kareleri atlanır
                Ayar.antrenman = true; Ayar.wins = 3; var ui = root.ui; root.AnaMenu(); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); yield return Bekle(90);
                foreach (var sk in new[] { Sekme.Oyna, Sekme.Kariyer, Sekme.Soyunma, Sekme.Atolye, Sekme.Profil }) { ui.SekmeAc(sk); yield return Bekle(30); sb.Append(ui.SesDokum(sk.ToString())); }
                ui.DukkanAc(); yield return Bekle(30); sb.Append(ui.SesDokum("Dukkan")); ui.Geri(); ui.SekmeAc(Sekme.Oyna); ui.AyarlarAc(); yield return Bekle(30); sb.Append(ui.SesDokum("Ayarlar")); ui.Geri(); yield return Bekle(5);
                foreach (var tur in Sfx.UI_TURLER) { Sfx.SonUi = "sentez"; root.sfx.UiSes(tur); sb.Append("tur ").Append(tur).Append(" | ").Append(Sfx.SonUi).Append('\n'); yield return Bekle(10); }
                Ayar.dugmeSes = 5; Sfx.SonUi = "sessiz"; root.sfx.UiSes("pop"); sb.Append("kapali pop | ").Append(Sfx.SonUi).Append('\n'); Ayar.dugmeSes = 0;
                sb.Append("tani · ").Append(Kalite.Tani).Append('\n'); File.WriteAllText(Path.Combine(dir, "sonislem.txt"), sb.ToString()); rap.Append(sb); yield break;
            }
#pragma warning disable CS0162
            string kam0 = Ayar.kamera; Ayar.model = "oyuncak";
            foreach (var sh in CourtView.SIRA)
            {
                Ayar.saha = sh; root.SahaDegisti();
                foreach (var km in GameRoot.KAMERA_SIRA)
                {
                    Ayar.kamera = km; root.KameraDegisti(); root.StartMatch(false, false, false); botAcik = true;
                    yield return Bekle(90);
                    string ad = "sonislem_" + sh + "_" + km;
                    yield return CiftCek(ad);
                    sb.Append(ad).Append(" · durum ").Append(SonIslem.Durum).Append(" · parlak ").Append(SonIslem.Parlak.Count);
                    foreach (var e in sonElips) if (e.z > 0)
                            sb.Append(" · elips ").Append((e.x * Screen.width).ToString("F0")).Append(',').Append(((1 - e.y) * Screen.height).ToString("F0"))
                              .Append(',').Append((e.z * Screen.width).ToString("F0")).Append(',').Append((e.w * Screen.height).ToString("F0"));   // merkez x, y (üstten), yarıçap x, y
                    sb.Append('\n');
                    botAcik = false; root.AnaMenu(); yield return Bekle(5);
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
                // pano köşeleri (2026-12-19, yasin: "Arka ve yan panoların birleşimleri nasıl"): sol ve sağ uzak köşe, kortun içinden
                foreach (int yan in new[] { -1, 1 })
                {
                    float kx = yan < 0 ? -CourtView.PANO_DIS : Court.CW + CourtView.PANO_DIS;
                    yield return YakinNokta("kose_" + sh + (yan < 0 ? "_sol" : "_sag"), Kit.W(kx, CourtView.PANO_Y, .45f), new Vector3(-yan * 2.6f, .9f, -3.0f), 1280, 720);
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

        // Aynı karenin iki çizimi (r414: zaman durdurulsa da kamera takibi ölçeksiz zamanla kıpırdıyordu, çiftler aynı kare değildi).
        // Kare bitince ana kamera ekran boyunda, kaliteyle aynı MSAA'lı bir hedefe iki kez çizilir: son işlem kapalı ve açık. HUD
        // (IMGUI) bu çizimlerde yok: karşılaştırma yalnız 3B sahne. Elipsler aynı anda okunur.
        Vector4[] sonElips = new Vector4[0];
        IEnumerator CiftCek(string ad)
        {
            yield return new WaitForEndOfFrame();
            var c = root.cam; int w = Screen.width, h = Screen.height;
            var rt = new RenderTexture(w, h, 24) { antiAliasing = Mathf.Max(1, QualitySettings.antiAliasing) }; var duz = new RenderTexture(w, h, 0);
            var eski = c.targetTexture; c.targetTexture = rt;
            foreach (var z in new[] { 0, 1 })
            {
                SonIslem.Zorla = z; SonIslem.Denetle(); c.Render(); Graphics.Blit(rt, duz);
                var on = RenderTexture.active; RenderTexture.active = duz;
                var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = on;
                File.WriteAllBytes(Path.Combine(dir, ad + (z == 0 ? "_once" : "_sonra") + ".png"), t.EncodeToPNG()); Destroy(t);
            }
            sonElips = SonIslem.Ornek != null ? SonIslem.Ornek.Elipsler() : new Vector4[0];
            c.targetTexture = eski; SonIslem.Zorla = -1; SonIslem.Denetle();
            rt.Release(); Destroy(rt); duz.Release(); Destroy(duz);
        }
    }
}
