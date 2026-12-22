// Ekran turu: Oyna'daki rekabet sahnesi (2026-12-22). `ekran/kisa-rekabet-*` dalı → `-bskip rekabet`.
//   · Kariyerin ilk altı rakibiyle jestler ve dokunma tepkileri, 390 × 845'te; zaman sabit adımla (Afis.TaniDt) ilerler, kare hızına bağlı değil.
//   · Rakip eşleşmesi: afişteki figürün adı kartta yazan adla aynı mı (rapor "ad").
//   · Boylar: 320 × 568, 375 × 667, 430 × 932, iPad; ×2 yazı; hareketi azalt; maskotlar ve Tüycük; dokununca sevinç.
//   · Süre: bir pozun ve bir çizim isteğinin CPU maliyeti (iki figür), en uzun ve ortalama.
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator RekabetTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("rekabet: menü ya da afiş yok"); yield break; }
            var af = root.afis; var p0 = Ayar.ilerleme; string d0 = Ayar.dil, m0 = Ayar.model; bool r0 = Ayar.reduce; int yw = Screen.width, yh = Screen.height; Ayar.antrenman = true; Ayar.dil = "tr"; Ayar.reduce = false;
            yield return Boyut(390, 845); var ad = new System.Collections.Generic.List<string>(Rekabet.Adlar);
            for (int g = 0; g < 6; g++)
            {
                RekabetBasamak(g); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30);
                var st = Match.KariyerRakip(Ayar.ilerleme.Siradaki()); int say = 0; ui.GetComponent<UIDocument>().rootVisualElement.Query<Label>().ForEach(l => { if (l.text != null && l.text.Contains(st.isim)) say++; });
                rap.AppendLine("rekabet ad · basamak " + g + " kart " + st.isim + " (" + say + " yazı) afiş " + af.TaniRakip + (say > 0 && af.TaniRakip == st.isim ? " EŞ" : " FARKLI"));
                string a = ad[g % ad.Count]; af.Rek.Oynat(a, g % 2 == 0); for (int k = 0; k < 4; k++) { yield return RekabetIlerle(af, k == 0 ? .7f : 1.1f); yield return Cek("rk_" + g + "_" + a + "_" + k); }
                af.Dokun(false); yield return RekabetIlerle(af, 1.1f); yield return Cek("rk_" + g + "_dokun_rakip"); yield return RekabetIlerle(af, 2.6f); af.Dokun(true); yield return RekabetIlerle(af, .8f); yield return Cek("rk_" + g + "_dokun_sen");
            }
            RekabetBasamak(1); ui.Kirlet(); yield return Bekle(10);
            for (int i = 6; i < ad.Count; i++) { af.Rek.Oynat(ad[i], i % 2 == 0); for (int k = 0; k < 3; k++) { yield return RekabetIlerle(af, k == 0 ? .7f : 1.1f); yield return Cek("rk_1_" + ad[i] + "_" + k); } }
            // süre: 300 adım, iki figür
            { var sw = new System.Diagnostics.Stopwatch(); double top = 0, en = 0; af.TaniDt = 0; for (int i = 0; i < 300; i++) { sw.Restart(); af.TaniAdim(1 / 60f); double ms = sw.Elapsed.TotalMilliseconds; top += ms; if (ms > en) en = ms; } rap.AppendLine("rekabet süre · iki figür poz " + (top / 300).ToString("F3") + " ms ort, " + en.ToString("F3") + " ms en uzun (CI işlemcisi)"); }
            // seçili sevinç, rakip başını sallar
            af.Sevinc(); yield return RekabetIlerle(af, .8f); yield return Cek("rk_sevinc_0"); yield return RekabetIlerle(af, .8f); yield return Cek("rk_sevinc_1");
            foreach (var mdl in new[] { "kedi", "hamambocegi", "robot", "tuycuk" })
            {
                if (!Ayar.ModelVar(mdl)) continue; Ayar.model = mdl; ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30);
                af.Rek.Oynat("yaklas", true); yield return RekabetIlerle(af, 2.8f); yield return Cek("rk_" + mdl + "_0"); af.Rek.Oynat("d_patlar", false); yield return RekabetIlerle(af, 1.9f); yield return Cek("rk_" + mdl + "_1");
            }
            Ayar.model = m0; ui.Kirlet();
            foreach (var b in new[] { new Vector2Int(320, 568), new Vector2Int(375, 667), new Vector2Int(430, 932), new Vector2Int(820, 1180) })
            {
                yield return Boyut(b.x, b.y); ui.Kirlet(); yield return Bekle(20); string bk = b.x + "x" + b.y;
                af.Rek.Oynat("capraz", true); yield return RekabetIlerle(af, 2.4f); yield return Cek("rk_" + bk + "_capraz"); af.Rek.Oynat("d_sahte", false); yield return RekabetIlerle(af, 1.5f); yield return Cek("rk_" + bk + "_smac");
            }
            yield return Boyut(390, 845); Ayar.reduce = true; ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); af.TaniDt = -1; yield return Bekle(30); yield return Cek("rk_azalt");
            rap.AppendLine("rekabet azalt · afiş kamera " + (af.Ciziyor ? "ÇİZİYOR (beklenen: durgun)" : "durgun")); af.Dokun(false); yield return Bekle(20); yield return Cek("rk_azalt_dokun"); Ayar.reduce = false;
            Ayar.yaziTest = 2; ui.Kirlet(); yield return Bekle(20); yield return Cek("rk_x2"); Ayar.yaziTest = 0;
            yield return RekabetSure(ui, af);
            Ayar.ilerleme = p0; Ayar.dil = d0; Ayar.reduce = r0; af.TaniDt = -1; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        IEnumerator RekabetSure(UiKok ui, Afis af)
        {
            // akıcılık: telefon pikselinde (3×) Oyna'nın karesi; sahne tam boy, %75, %60, %50 doku ve sahne kapalı
            yield return Boyut(1170, 2532); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); af.TaniDt = -1; yield return Bekle(30);
            foreach (var ol in new[] { 1f, .75f, .6f, .5f, 0f, 1f })
            {
                Afis.TaniOlcek = ol > 0 ? ol : 1; ui.Kirlet(); yield return Bekle(12); Afis.TaniKapali = ol <= 0; yield return Bekle(4);
                float t0 = Time.realtimeSinceStartup; int n = 40; for (int i = 0; i < n; i++) yield return null; rap.AppendLine("rekabet kare · doku " + (ol > 0 ? ol.ToString("F2") + " (" + af.rt.width + "×" + af.rt.height + ")" : "sahne durgun") + " · " + ((Time.realtimeSinceStartup - t0) / n * 1000).ToString("F1") + " ms (CI yazılım çizimi)");
                if (ol == .75f || ol == .6f || ol == 1f) yield return Cek("rk_doku_" + (int)(ol * 100)); Afis.TaniKapali = false;
            }
            Afis.TaniOlcek = 1;
            foreach (int aa in new[] { 1, 2, 4 })
            {
                Afis.TaniAA = aa; ui.Kirlet(); yield return Bekle(12); float t0 = Time.realtimeSinceStartup; int n = 30; for (int i = 0; i < n; i++) yield return null;
                rap.AppendLine("rekabet kare · kenar yumuşatma " + aa + "× (doku " + af.rt.antiAliasing + "×) · " + ((Time.realtimeSinceStartup - t0) / n * 1000).ToString("F1") + " ms (CI yazılım çizimi)"); yield return Cek("rk_aa_" + aa);
            }
            Afis.TaniAA = 0;
        }
        // `ekran/kisa-rekabetvideo-*`: oyunun kendi ekranından video kareleri (15 kare/sn, sabit adım, v_0000.jpg …) ve kare süresi ölçümü.
        IEnumerator RekabetVideo()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("rekabet video: menü ya da afiş yok"); yield break; }
            var af = root.afis; var p0 = Ayar.ilerleme; string d0 = Ayar.dil, m0 = Ayar.model; bool r0 = Ayar.reduce; int yw = Screen.width, yh = Screen.height, no = 0; Ayar.antrenman = true; Ayar.dil = "tr"; Ayar.reduce = false;
            yield return Boyut(585, 1267);
            // basamak, maskot (boş = Sprint), süre, dokunuşlar (sn; eksi = kendi oyuncun)
            var sahne = new[] { (0, "", 7f, new float[0]), (1, "", 4.5f, new[] { .8f }), (4, "", 4.5f, new[] { .8f }), (5, "", 5.5f, new[] { .7f, 1.1f, 1.5f }), (3, "", 6f, new[] { -.6f, -3.1f }), (1, "hamambocegi", 4f, new[] { .8f }) };
            foreach (var (g, mdl, sure, dok) in sahne)
            {
                Ayar.model = mdl == "" ? m0 : mdl; RekabetBasamak(g); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30); af.TaniDt = 0; yield return RekabetIlerle(af, 1f);
                int n = Mathf.RoundToInt(sure * 15), d = 0;
                for (int i = 0; i < n; i++)
                {
                    if (d < dok.Length && i / 15f >= Mathf.Abs(dok[d])) { rap.AppendLine("video dokun " + no + (dok[d] < 0 ? " sen" : " rakip")); af.Dokun(dok[d] < 0); d++; }
                    for (int k = 0; k < 4; k++) af.TaniAdim(1 / 60f);
                    yield return null; yield return new WaitForEndOfFrame();
                    var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply();
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, "v_" + (no++).ToString("D4") + ".jpg"), t.EncodeToJPG(88)); Destroy(t);
                }
                rap.AppendLine("video sahne bitti " + g + " " + mdl + " kare " + no);
            }
            // Telefon pikselinde (3×) dört eşleşme; süzülen şapka (simit, hale, ufo) takan rakip sabit tohumla aranır.
            yield return Boyut(1170, 2532); int th0 = Rakipler.Tohum;
            foreach (var (g, mdl) in new[] { (0, ""), (1, ""), (5, ""), (3, "kedi"), (1, "simit") })
            {
                bool sp = mdl == "simit"; if (sp) for (int t = 0; t < 300; t++) { Rakipler.Tohum = t; var k = PlayerView.Rakip(Match.KariyerRakip(g), Color.white); if (k != null && PlayerView.ModelAd(k) == "oyuncak" && (k.sapka == "simit" || k.sapka == "hale" || k.sapka == "ufo")) { rap.AppendLine("rekabet süzülen şapka · tohum " + t + " " + k.sapka); break; } }
                Ayar.model = mdl == "" || sp ? m0 : mdl; RekabetBasamak(g); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30);
                af.Rek.Oynat("gozum", true); yield return RekabetIlerle(af, 1.5f); yield return Cek("rk_3x_" + g + "_" + (mdl == "" ? "sprint" : mdl));
            }
            Rakipler.Tohum = th0;
            Ayar.model = m0; RekabetBasamak(1); ui.Kirlet(); yield return RekabetSure(ui, af);
            Ayar.ilerleme = p0; Ayar.dil = d0; Ayar.reduce = r0; af.TaniDt = -1; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        static void RekabetBasamak(int g) { var p = new Ilerleme(); p.Ad = "Yasin"; for (int i = 0; i < g; i++) p.Isle(i, true, false, 7, 5, 7); Ayar.ilerleme = p; }
        static IEnumerator RekabetIlerle(Afis af, float sn) { af.TaniDt = 0; int n = Mathf.RoundToInt(sn * 60); for (int i = 0; i < n; i++) af.TaniAdim(1 / 60f); yield return null; yield return null; }
    }
}
