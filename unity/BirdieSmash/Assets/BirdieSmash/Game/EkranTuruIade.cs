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
            Ayar.dil = "tr"; Ayar.Yukle(); int n, t; D(Ayar.gear.eko.tuy == 120 + bek, "iade " + bek + " Tüy, cüzdan " + Ayar.gear.eko.tuy); D(Ayar.IadeNotu(out n, out t) && n == 9 && t == bek, "not " + n + " eşya " + t);
            foreach (var k in new[] { Kozmetik.SAPKA, Kozmetik.SAC, Kozmetik.YUZ, Kozmetik.BIYIK, Kozmetik.AYAK }) D(Kozmetik.Bul(k, Ayar.KOZ[k]) != null, "takılı " + k + " → " + Ayar.KOZ[k]);
            Ayar.Kaydet(); Ayar.Yukle(); D(Ayar.gear.eko.tuy == 120 + bek, "ikinci açılış, cüzdan " + Ayar.gear.eko.tuy);
            Ayar.antrenman = true;   // ilk maç ekranında kart yok
            root.GorunumDegisti(); root.ModelDegisti(); int hep = 0;
            foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(420, 912, 68, 34), new Vector4(430, 932, 59, 34), new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20), new Vector4(1024, 1366, 24, 20) })
            {
                Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.test = true; yield return Boyut((int)b.x, (int)b.y); string bk = (int)b.x + "x" + (int)b.y; if (Screen.width != (int)b.x) D(false, "pencere " + bk);
                foreach (var d in b.x == 320 || b.x == 402 ? new[] { "tr", "en", "id", "ms", "da", "ja", "ko", "zh", "th" } : new[] { "tr" })
                {
                    Ayar.dil = d; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(d == "tr" ? 40 : 15); string ad = "a_" + bk + "_" + d; yield return Cek(ad); int q; string r = ui.TasmaDenetimi(ad, out q); hep += q; if (q > 0) sb.AppendLine(r);
                }
                Ayar.dil = "tr"; ui.Kirlet(); yaz();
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
