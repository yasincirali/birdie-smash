// Dolap'tan kaldırılan eşyaların iadesi (2026-12-23, `ekran/kisa-iade-*` dalı, `-bskip iade`): eski sürümün kaydı oyunun kendi açılış yolundan okunur;
// iade kartı on üç boyda ve dokuz dilde, "Tamam"dan sonrası, Dolap sayfaları, kombin ve ikinci açılış. Yalnız deneme dalında.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator IadeTuru()
        {
            var ui = root.ui; if (ui == null) yield break; var sb = new StringBuilder("=== iade\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "iade.txt"), sb.ToString()); yield return Cek("00_ilk_kare");
            System.Action<bool, string> D = (ok, ne) => { sb.AppendLine((ok ? "tamam: " : "HATA: ") + ne); yaz(); };
            // eski sürümün kaydı: dokuz eşyanın hepsi alınmış, beşi takılı, bir kombinde de duruyor
            var acik = new List<object>(); int bek = 0; foreach (var e in Kozmetik.Emekliler) { acik.Add("\"" + e.kat + ":" + e.id + "\""); bek += e.fiyat; }
            acik.Add("\"sapka:viking\""); PlayerPrefs.SetString("tuytop_ekonomi", "{\"tuy\":120,\"xp\":9000,\"gun\":\"\",\"esit\":false,\"sv\":{},\"acik\":[" + string.Join(",", acik) + "]}");
            var gv = Json.Obj(Json.Parse(PlayerPrefs.GetString("tuytop_gorunum", "{}"))) ?? new Dictionary<string, object>();
            gv[Kozmetik.SAPKA] = "boynuz"; gv[Kozmetik.SAC] = "ananas"; gv[Kozmetik.YUZ] = "yildiz_gozluk"; gv[Kozmetik.BIYIK] = "pos_biyik"; gv[Kozmetik.AYAK] = "tombul_taban"; PlayerPrefs.SetString("tuytop_gorunum", Json.Write(gv));
            PlayerPrefs.SetString("tuytop_kombin", "[{\"model\":\"oyuncak\",\"koz_sapka\":\"boynuz\",\"koz_sac_model\":\"alev\",\"koz_yuz\":\"yildiz_gozluk\",\"koz_biyik\":\"pos_biyik\",\"koz_ayak\":\"tombul_taban\"},{\"model\":\"oyuncak\",\"koz_sapka\":\"ordek\",\"koz_sac_model\":\"ananas\"},{\"model\":\"oyuncak\",\"koz_sapka\":\"top_sapka\",\"koz_yuz\":\"pos_biyik\"}]"); PlayerPrefs.SetString("tuytop_kombin_aktif", "0");
            Ayar.dil = "tr"; Ayar.Yukle(); int n, t; D(Ayar.gear.eko.tuy == 120 + bek, "iade " + bek + " Tüy, cüzdan " + Ayar.gear.eko.tuy); D(Ayar.IadeNotu(out n, out t) && n == 9 && t == bek, "not " + n + " eşya " + t);
            foreach (var k in new[] { Kozmetik.SAPKA, Kozmetik.SAC, Kozmetik.YUZ, Kozmetik.BIYIK, Kozmetik.AYAK }) D(Kozmetik.Bul(k, Ayar.KOZ[k]) != null, "takılı " + k + " → " + Ayar.KOZ[k]);
            Ayar.Kaydet(); Ayar.Yukle(); D(Ayar.gear.eko.tuy == 120 + bek, "ikinci açılış, cüzdan " + Ayar.gear.eko.tuy);
            Ayar.antrenman = true;   // ilk maç ekranında kart yok
            {
                const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var al = typeof(UiKok).GetField("kombinler", F); al.SetValue(ui, null); typeof(UiKok).GetMethod("KombinYukle", F).Invoke(ui, null);
                var kl = (List<Dictionary<string, object>>)al.GetValue(ui); int kn = 0;
                foreach (var d in kl) { if (d == null) continue; kn++; typeof(UiKok).GetMethod("KombinGiy", F).Invoke(ui, new object[] { d }); yield return Bekle(20); foreach (var k in new[] { Kozmetik.SAPKA, Kozmetik.SAC, Kozmetik.YUZ, Kozmetik.BIYIK, Kozmetik.AYAK }) D(Kozmetik.Bul(k, Ayar.KOZ[k]) != null, "kombin " + kn + " " + k + " → " + Ayar.KOZ[k]); }
                D(kn == 3, "kombin sayısı " + kn); D(Ayar.gear.eko.tuy == 120 + bek, "kombinden sonra cüzdan " + Ayar.gear.eko.tuy);
            }
            var pYeni = Ayar.ilerleme; var pIleri = IleriOyuncu(); int xp0 = Ayar.gear.eko.xp, xpI = 300; for (int L = 1; L < 27; L++) xpI += Gear.SvEsik(L);
            root.GorunumDegisti(); root.ModelDegisti(); int hep = 0;
            foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(420, 912, 68, 34), new Vector4(430, 932, 59, 34), new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20), new Vector4(1024, 1366, 24, 20) })
            {
                Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.test = true; yield return Boyut((int)b.x, (int)b.y); string bk = (int)b.x + "x" + (int)b.y; if (Screen.width != (int)b.x) D(false, "pencere " + bk);
                foreach (var d in b.x == 320 || b.x == 402 ? new[] { "tr", "en", "id", "ms", "da", "ja", "ko", "zh", "th" } : new[] { "tr" })
                {
                    Ayar.dil = d; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(d == "tr" ? 40 : 15); string ad = "a_" + bk + "_" + d; yield return Cek(ad); int q; string r = ui.TasmaDenetimi(ad, out q); hep += q; if (q > 0) sb.AppendLine(r);
                }
                Ayar.dil = "tr"; ui.Kirlet(); yaz();
                { Ayar.ilerleme = pIleri; Ayar.gear.eko.xp = xpI; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(40); string ad = "a_" + bk + "_ileri"; yield return Cek(ad); int q; string r = ui.TasmaDenetimi(ad, out q); hep += q; if (q > 0) sb.AppendLine(r); Ayar.ilerleme = pYeni; Ayar.gear.eko.xp = xp0; ui.Kirlet(); yaz(); }
                if (b.x == 320 || b.x == 440 || b.x == 1024) { root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); for (int i = 0; i < 3; i++) { yield return Bekle(35); yield return Cek("m_" + bk + "_mac" + i); } botAcik = false; root.AnaMenu(); yield return Bekle(5); }
            }
            Ayar.IadeNotuSil(); Ayar.Kaydet(); Ayar.Yukle(); Ayar.antrenman = true; D(!Ayar.IadeNotu(out n, out t), "Tamam'dan sonra not yok"); D(Ayar.gear.eko.tuy == 120 + bek, "üçüncü açılış, cüzdan " + Ayar.gear.eko.tuy);
            foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(402, 874, 62, 34), new Vector4(1024, 1366, 24, 20) })
            {
                Guvenli.ust = b.z; Guvenli.alt = b.w; yield return Boyut((int)b.x, (int)b.y); string bk = (int)b.x + "x" + (int)b.y; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(30); yield return Cek("b_" + bk + "_oyna_tamam");
                ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); foreach (var s in new[] { UiKok.KAR_SAC, UiKok.KAR_SAPKA, UiKok.KAR_TEN, UiKok.KAR_SIRT }) { ui.KarakterAc(s); yield return Bekle(35); yield return Cek("c_" + bk + "_dolap_" + s); }
            }
            Guvenli.test = false; sb.AppendLine("taşma toplam " + hep); sb.AppendLine("bitti"); yaz();
        }
    }
}
