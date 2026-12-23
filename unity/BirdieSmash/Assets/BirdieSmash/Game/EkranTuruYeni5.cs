// Yenilenen beş skin (2026-12-23, `ekran/kisa-yeni5-*`, `-bskip yeni5`): Yıldırım perçem, Spagetti, Tüy bıyık, Tüy top kalkanı, Ruh omuzluğu.
// Bütün bedenlerde açı ve vuruş tabloları, saçların üstünde şapkalar, on üç boyda Dolap ve Oyna, üç boyda maç. Yalnız deneme dalında.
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
        static readonly string[] Y8_TABLO = { "oyuncak", "oyuncak:kadin", "oyuncak:guclu", "oyuncak:uzun", "tuycuk", "kedi", "tavsan", "panda", "robot", "hamambocegi", "hamambocegi_erkek" };
        // Oyuncu karede maçtaki kadar iri (~220 piksel/m, 3x telefon); kamera kare başına kesirli piksel kayar ve hafif döner.
        IEnumerator Y5Titre(string ad, PlayerView.Gorunum gor, bool on)
        {
            const int G = 240, N = 12; var o = new GameObject("y5_titre"); var pv = PlayerView.Build(o.transform, "oyuncak", true, gor.forma, false, gor); var yer = Kit.W(Court.MID, Court.NET + 3f, 0); yield return null; pv.ShowStatic(yer, 0, 0); yield return null; yield return new WaitForEndOfFrame();
            var kg = new GameObject("titre_kamera"); var c = kg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 10; c.nearClipPlane = .1f; if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);
            var rt = new RenderTexture(G, G, 24); rt.antiAliasing = Mathf.Max(1, QualitySettings.antiAliasing); c.targetTexture = rt; c.aspect = 1; var tex = new Texture2D(G * N, G, TextureFormat.RGB24, false); var h = yer + Vector3.up * 1.55f;
            for (int i = 0; i < N; i++) { float a = (on ? 0 : 180) + 8 + i * .6f; var y = Quaternion.Euler(0, a, 0) * new Vector3(0, .18f, 1).normalized; kg.transform.position = h + y * 6.3f + new Vector3(i * .0017f, i * .0011f, 0); kg.transform.rotation = Quaternion.LookRotation(-y); c.Render(); var once = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, G, G), i * G, 0); RenderTexture.active = once; }
            tex.Apply(); c.targetTexture = null; File.WriteAllBytes(Path.Combine(dir, ad + ".png"), tex.EncodeToPNG()); Destroy(tex); Destroy(kg); rt.Release(); Destroy(rt); Destroy(o); yield return null;
        }
        IEnumerator Yeni5Turu()
        {
            var ui = root.ui; if (ui == null) yield break; var sb = new StringBuilder("=== yenilenen beş skin\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "yeni5.txt"), sb.ToString()); yield return Cek("00_ilk_kare");
            Ayar.dil = "tr"; Ayar.antrenman = true; Ayar.saha = "salon"; root.SahaDegisti(); yield return Bekle(20);
            var gizli = new List<GameObject>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { pv.gameObject.SetActive(false); gizli.Add(pv.gameObject); }
            Vector3 on = new Vector3(.25f, .12f, 1f), capraz = new Vector3(-.8f, .15f, .8f), yan = new Vector3(1f, .12f, .05f), arka = new Vector3(-.3f, .25f, -1f), sol = new Vector3(-1f, .1f, .1f); YuIsik(true);
            var tm = new List<string>(); var tt = new List<string>(); foreach (var t in Y8_TABLO) { var q = t.Split(':'); tm.Add(q[0]); tt.Add(q[0] == "oyuncak" ? (q.Length > 1 ? q[1] : "atlet") : null); }
            var bm = new List<string> { "oyuncak", "oyuncak", "oyuncak", "oyuncak" };
            foreach (var h in new[] { "yildirim", "spagetti" })
            {
                System.Func<string, Color?, List<PlayerView.Gorunum>> l = (sapka, renk) => { var r = new List<PlayerView.Gorunum>(); foreach (var t in Y8_TIP) { var g = Y8Gor(t); g.sacModel = h; g.sapka = sapka; if (renk != null) g.sac = renk; r.Add(g); } return r; };
                yield return Y8Tablo("a_" + h, bm, l(null, null), new[] { on, capraz, yan, arka }, 2.3f, 1.6f, null, 0, false, false, sb); yield return Y8Tablo("a_" + h + "_sari", bm, l(null, Kit.Hex("#e8c26a")), new[] { on, arka }, 2.3f, 1.6f); yield return Y8Tablo("a_" + h + "_sade", bm, l(null, null), new[] { on, arka }, 2.3f, 1.6f, null, 0, false, true);
                foreach (var k in new[] { "smash|.5", "jump|.5", "lunge|.5" }) { var q = k.Split('|'); yield return Y8Tablo("a_" + h + "_" + q[0], bm, l(null, null), new[] { arka, yan }, 3.4f, 1.1f, q[0], float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture)); }
                foreach (var s in new[] { "kep" }) if (Kozmetik.Bul(Kozmetik.SAPKA, s) != null) yield return Y8Tablo("b_" + h + "_" + s, bm, l(s, null), new[] { on, arka }, 2.3f, 1.6f); yaz();
            }
            System.Func<System.Action<PlayerView.Gorunum>, List<PlayerView.Gorunum>> hepsi = f => { var r = new List<PlayerView.Gorunum>(); foreach (var t in tt) { var g = Y8Gor(t); f(g); r.Add(g); } return r; };
            yield return Y8Tablo("c_tuy_biyik", tm, hepsi(g => g.biyik = "tuy_biyik"), new[] { on, capraz, yan }, 1.6f, 1.5f, null, 0, false, false, sb); yaz();
            foreach (var y in new[] { "sac_yildirim", "sac_yildirim_n", "sac_spagetti", "sac_spagetti_n", "yuz_tuy", "yuz_tuy_n", "sirt_tuy_kalkan", "sirt_tuy_kalkan_n", "sirt_ruh_pelerin", "sirt_ruh_pelerin_n", "sirt_ayi_pelerin", "sirt_ayi_pelerin_n", "sirt_ejderha_kanat", "sirt_ejderha_kanat_n" }) { var t = Resources.Load<Texture2D>("karakter/" + y); sb.AppendLine("doku " + y + (t == null ? " YOK" : " · " + t.width + "x" + t.height + " " + t.format + " mip " + t.mipmapCount + " · " + UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t) / 1024 + " KB")); } yaz();
            foreach (var u in new[] { "kol|tuy_kalkan", "sirt|ruh_pelerin", "sirt|ayi_pelerin", "sirt|ejderha_kanat" })
            {
                var q = u.Split('|'); System.Action<PlayerView.Gorunum> giy = g => { if (q[0] == "kol") g.kol = q[1]; else g.sirt = q[1]; }; var A = q[0] == "kol" ? new[] { sol, capraz, arka } : new[] { arka, capraz, yan };
                yield return Y8Tablo("d_" + q[1], tm, hepsi(giy), A, 3.4f, 1.1f, null, 0, false, false, sb); yield return Y8Tablo("d_" + q[1] + "_sade", tm, hepsi(giy), A, 3.4f, 1.1f, null, 0, false, true);
                foreach (var k in new[] { "smash|.5", "bh_arka|.5", "lunge|.5", "run|.3" }) { var z = k.Split('|'); yield return Y8Tablo("d_" + q[1] + "_" + z[0], tm, hepsi(giy), new[] { arka, A[0] == arka ? yan : sol }, 3.8f, 1.1f, z[0], float.Parse(z[1], System.Globalization.CultureInfo.InvariantCulture)); } yaz();
            }
            YuIsik(false); foreach (var g in gizli) if (g != null) g.SetActive(true);
            // takım: model, saç, bıyık, kol, sırt
            string[][] takim = { new[] { "yildirim", "oyuncak", "yildirim", "yok", "tuy_kalkan", "ruh_pelerin" }, new[] { "spagetti", "oyuncak", "spagetti", "tuy_biyik", "yok", "ayi_pelerin" }, new[] { "panda", "panda", "kisa", "yok", "tuy_kalkan", "ejderha_kanat" }, new[] { "bocek", "hamambocegi", "kisa", "yok", "yok", "ayi_pelerin" } };
            System.Action<string[]> G = t => { Ayar.model = t[1]; Ayar.KOZ[Kozmetik.TIP] = "atlet"; Ayar.KOZ[Kozmetik.SAC] = t[2]; Ayar.KOZ[Kozmetik.SAPKA] = "yok"; Ayar.KOZ[Kozmetik.YUZ] = "yok"; Ayar.KOZ[Kozmetik.BIYIK] = t[3]; Ayar.KOZ[Kozmetik.KOL] = t[4]; Ayar.KOZ[Kozmetik.SIRT] = t[5]; root.GorunumDegisti(); root.ModelDegisti(); };
            int hep = 0; foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(420, 912, 68, 34), new Vector4(430, 932, 59, 34), new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20), new Vector4(1024, 1366, 24, 20) })
            {
                Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.test = true; yield return Boyut((int)b.x, (int)b.y); string bk = (int)b.x + "x" + (int)b.y;
                foreach (var t in takim)
                {
                    G(t); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(15); ui.KarakterAc(UiKok.KAR_SAC); yield return Bekle(35); string ad = "f_" + bk + "_" + t[0] + "_dolap"; yield return Cek(ad); int n; string r = ui.TasmaDenetimi(ad, out n); hep += n; if (n > 0) sb.AppendLine(r);
                    if (t[5] != "yok") { ui.KarakterAc(UiKok.KAR_SIRT); yield return Bekle(35); yield return Cek("f_" + bk + "_" + t[0] + "_sirt"); }
                    ui.SekmeAc(Sekme.Oyna); yield return Bekle(40); ad = "f_" + bk + "_" + t[0] + "_oyna"; yield return Cek(ad); r = ui.TasmaDenetimi(ad, out n); hep += n; if (n > 0) sb.AppendLine(r);
                }
                if (b.x == 320 || b.x == 402 || b.x == 440 || b.x == 1024) foreach (var t in takim) { G(t); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); for (int i = 0; i < 3; i++) { yield return Bekle(35); yield return Cek("g_" + bk + "_" + t[0] + "_mac" + i); } botAcik = false; root.AnaMenu(); yield return Bekle(5); }
                sb.AppendLine(bk + " bitti"); yaz();
            }
            Guvenli.test = false; sb.AppendLine("taşma toplam " + hep); sb.AppendLine("bitti"); yaz();
        }
    }
}
