// Yenilenen sekiz skin (2026-12-23, `ekran/kisa-yeni8-*` dalı, `-bskip yeni8`): kedi, tavşan, panda, robot, kürk pelerin, ejderha kanatları, pilot gözlüğü,
// gür kaşlar. Tablolar (açı, desen, vuruş, göz kırpma, sade ağ), on üç ekran boyunda Dolap ve Oyna, beş boyda maç, üçgen ve doku belleği.
// Aynı tur eski hâlde de koşar (önce kareleri).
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
        static readonly string[] Y8_MASKOT = { "panda", "robot", "kedi", "tavsan" }, Y8_TIP = { "atlet", "kadin", "guclu", "uzun" };
        static readonly string[] Y8_TABLO = { "oyuncak", "oyuncak:kadin", "oyuncak:guclu", "oyuncak:uzun", "tuycuk", "kedi", "tavsan", "panda", "robot", "hamambocegi", "hamambocegi_erkek" };
        static PlayerView.Gorunum Y8Gor(string tip = null) { return new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, sacModel = tip != null ? "kisa" : null }; }
        // Her sütun bir figür, her satır bir açı. klip null ise duruş; ifade kapağı kapatır.
        IEnumerator Y8Tablo(string ad, List<string> mdl, List<PlayerView.Gorunum> gor, Vector3[] aci, float uzaklik, float boy, string klip = null, float faz = 0, bool kapali = false, bool uzak = false, StringBuilder sb = null)
        {
            const int G = 300; var kok = new GameObject("y8"); var fig = new List<PlayerView>(); var yer = new List<Vector3>(); int n = mdl.Count;
            for (int i = 0; i < n; i++) { var d = new GameObject(mdl[i]).transform; d.SetParent(kok.transform, false); fig.Add(PlayerView.Build(d, mdl[i], true, gor[i].forma, false, gor[i])); yer.Add(Kit.W(Court.MID, Court.NET + 3f, 0) + Vector3.right * (i - (n - 1) * .5f) * 4f); }
            yield return null;
            for (int i = 0; i < n; i++)
            {
                if (sb != null) { long yk = HzFigur(fig[i]); fig[i].Uzak(true); sb.AppendLine("üçgen " + ad + " " + mdl[i] + " " + (gor[i].tip ?? "") + " · yakın " + yk + " · sade " + HzFigur(fig[i])); fig[i].Uzak(false); }
                if (uzak) fig[i].Uzak(true); if (klip == null) fig[i].ShowStatic(yer[i], 0, 0); else fig[i].ShowPoz(yer[i], 0, klip, faz);
            }
            yield return Bekle(3); if (kapali) { foreach (var f in fig) PfKapat(f); yield return null; }
            yield return new WaitForEndOfFrame(); var kg = new GameObject("tablo_kamera"); var c = kg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 40; c.nearClipPlane = .02f; if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);
            var rt = new RenderTexture(G, G, 24); c.targetTexture = rt; c.aspect = 1; var tex = new Texture2D(G * n, G * aci.Length, TextureFormat.RGB24, false);
            for (int i = 0; i < n; i++) for (int a = 0; a < aci.Length; a++)
            {
                var h = yer[i] + Vector3.up * boy; kg.transform.position = h + aci[a].normalized * uzaklik; kg.transform.LookAt(h); c.Render(); var once = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, G, G), i * G, (aci.Length - 1 - a) * G); RenderTexture.active = once;
            }
            tex.Apply(); c.targetTexture = null; File.WriteAllBytes(Path.Combine(dir, ad + ".png"), tex.EncodeToPNG()); Destroy(tex); Destroy(kg); rt.Release(); Destroy(rt); Destroy(kok); yield return null;
        }
        void Y8Giy(string mdl, string tip, string yuz, string sirt, string desen)
        {
            Ayar.model = Ayar.ModelVar(mdl) ? mdl : "oyuncak"; Ayar.KOZ[Kozmetik.TIP] = tip ?? "atlet"; Ayar.KOZ[Kozmetik.YUZ] = yuz ?? "yok"; Ayar.KOZ[Kozmetik.SIRT] = sirt ?? "yok"; Ayar.GORUNUM["desen"] = desen ?? "duz"; root.GorunumDegisti(); root.ModelDegisti();
        }
        // Yüz ürünleri ve bıyıklar dört maskotun yeni yüzünde (`ekran/kisa-yeni8y-*`, `-bskip yeni8y`): yuz_alan.bytes maskot bölümü yenilendi mi.
        IEnumerator Yeni8YuzTuru()
        {
            yield return Cek("00_ilk_kare"); Ayar.saha = "salon"; root.SahaDegisti(); yield return Bekle(20); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) pv.gameObject.SetActive(false);
            YuIsik(true); var ms = new List<string>(Y8_MASKOT); foreach (var kat in new[] { Kozmetik.YUZ, Kozmetik.BIYIK }) foreach (var o in Kozmetik.Liste(kat))
            {
                if (o.id == "yok") continue; var l = new List<PlayerView.Gorunum>(); foreach (var m in ms) { var g = Y8Gor(); if (kat == Kozmetik.YUZ) g.yuz = o.id; else g.biyik = o.id; l.Add(g); }
                yield return Y8Tablo("y_" + kat + "_" + o.id, ms, l, new[] { new Vector3(.25f, .12f, 1f), new Vector3(-.8f, .15f, .8f), new Vector3(1f, .12f, .05f) }, 1.7f, 1.5f); rap.AppendLine(kat + " " + o.id);
            }
            YuIsik(false); rap.AppendLine("bitti");
        }
        IEnumerator Yeni8Turu()
        {
            var ui = root.ui; if (ui == null) yield break; var sb = new StringBuilder("=== yenilenen sekiz skin (ekran/kisa-yeni8)\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "yeni8.txt"), sb.ToString()); yield return Cek("00_ilk_kare");
            string m0 = Ayar.model, d0 = Ayar.dil, de0 = Ayar.GORUNUM["desen"]; var koz0 = new Dictionary<string, string>(Ayar.KOZ); Ayar.dil = "tr"; Ayar.antrenman = true; Ayar.saha = "salon"; root.SahaDegisti(); yield return Bekle(20);
            var gizli = new List<GameObject>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { pv.gameObject.SetActive(false); gizli.Add(pv.gameObject); }
            Vector3 on = new Vector3(.25f, .12f, 1f), capraz = new Vector3(-.8f, .15f, .8f), yan = new Vector3(1f, .12f, .05f), arka = new Vector3(-.3f, .15f, -1f); var dort = new[] { on, capraz, yan, arka };
            YuIsik(true);
            // 1) maskotlar: açı, baş yakın, kapalı göz, sade ağ, vuruşlar
            var ms = new List<string>(Y8_MASKOT); System.Func<System.Action<PlayerView.Gorunum>, List<PlayerView.Gorunum>> mg = f => { var l = new List<PlayerView.Gorunum>(); foreach (var m in ms) { var g = Y8Gor(); if (f != null) f(g); l.Add(g); } return l; };
            yield return Y8Tablo("a_maskot", ms, mg(null), dort, 3.1f, .95f, null, 0, false, false, sb); yield return Y8Tablo("a_maskot_bas", ms, mg(null), new[] { on, capraz, yan }, 1.7f, 1.5f); yield return Y8Tablo("a_maskot_goz_kapali", ms, mg(null), new[] { on, capraz }, 1.7f, 1.5f, null, 0, true);
            yield return Y8Tablo("a_maskot_sade", ms, mg(null), dort, 3.1f, .95f, null, 0, false, true); yaz();
            foreach (var k in new[] { "smash|.45", "smash|.6", "clear|.5", "bh_arka|.5", "lunge|.5", "jump|.5", "run|.3", "serve|.4" }) { var q = k.Split('|'); yield return Y8Tablo("b_" + q[0] + "_" + q[1].Substring(1), ms, mg(null), new[] { arka, on, yan }, 3.6f, .95f, q[0], float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture)); }
            // 2) maskot formasında desenler
            foreach (var d in Desen.SIRA) if (d != "duz") { var de = d; yield return Y8Tablo("c_desen_" + d, ms, mg(g => g.desen = de), new[] { on, arka }, 2.6f, .85f); }
            // 3) pelerin ve kanat on bir bedende
            var tm = new List<string>(); var tt = new List<string>(); foreach (var t in Y8_TABLO) { var q = t.Split(':'); tm.Add(q[0]); tt.Add(q[0] == "oyuncak" ? (q.Length > 1 ? q[1] : "atlet") : null); }
            foreach (var s in new[] { "ayi_pelerin", "ejderha_kanat" })
            {
                System.Func<List<PlayerView.Gorunum>> l = () => { var r = new List<PlayerView.Gorunum>(); foreach (var t in tt) { var g = Y8Gor(t); g.sirt = s; r.Add(g); } return r; };
                yield return Y8Tablo("d_" + s, tm, l(), new[] { new Vector3(-.75f, .3f, -2.5f), new Vector3(.75f, .2f, 2.5f), yan }, 3.4f, 1.1f, null, 0, false, false, sb); yield return Y8Tablo("d_" + s + "_smash", tm, l(), new[] { new Vector3(-.75f, .3f, -2.5f), yan }, 3.8f, 1.1f, "smash", .5f); yield return Y8Tablo("d_" + s + "_kosu", tm, l(), new[] { new Vector3(-.75f, .3f, -2.5f), yan }, 3.8f, 1.1f, "run", .3f);
            }
            // 4) gözlük ve kaş dört bedende
            var bm = new List<string> { "oyuncak", "oyuncak", "oyuncak", "oyuncak" };
            foreach (var y in new[] { "pilot", "kalin_kas" })
            {
                System.Func<List<PlayerView.Gorunum>> l = () => { var r = new List<PlayerView.Gorunum>(); foreach (var t in Y8_TIP) { var g = Y8Gor(t); g.yuz = y; r.Add(g); } return r; };
                yield return Y8Tablo("e_" + y, bm, l(), new[] { on, capraz, yan, arka }, 1.25f, 1.45f, null, 0, false, false, sb); yield return Y8Tablo("e_" + y + "_goz_kapali", bm, l(), new[] { on, capraz }, 1.25f, 1.45f, null, 0, true);
            }
            YuIsik(false); yaz(); foreach (var g in gizli) if (g != null) g.SetActive(true);
            // 5) doku belleği (bu platformun sıkıştırması; telefonunki derleme günlüğünde)
            foreach (var m in Y8_MASKOT) { var t = Resources.Load<Texture2D>("karakter/" + m + "_govde"); if (t != null) sb.AppendLine("doku " + m + " · " + t.width + "x" + t.height + " " + t.format + " mip " + t.mipmapCount + " · " + UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t) / 1024 + " KB"); }
            // 6) on üç boy: Dolap, Oyna; beş boyda maç
            string[][] takim = { new[] { "panda", "panda", null, "ayi_pelerin", "duz" }, new[] { "robot", "robot", null, null, "v_kusak" }, new[] { "kedi", "kedi", null, null, "duz" }, new[] { "tavsan", "tavsan", null, "ejderha_kanat", "kazak" }, new[] { "pilot", "oyuncak", "pilot", "ejderha_kanat", "duz" }, new[] { "kas", "oyuncak", "kalin_kas", "ayi_pelerin", "duz" } };
            int hep = 0; foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(420, 912, 68, 34), new Vector4(430, 932, 59, 34), new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20), new Vector4(1024, 1366, 24, 20) })
            {
                Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.test = true; yield return Boyut((int)b.x, (int)b.y); string bk = (int)b.x + "x" + (int)b.y; if (Screen.width != (int)b.x) sb.AppendLine("HATA: pencere " + bk + " açılmadı");
                foreach (var t in takim)
                {
                    Y8Giy(t[1], null, t[2], t[3], t[4]); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(30); string ad = "f_" + bk + "_" + t[0] + "_dolap"; yield return Cek(ad); int n; string r = ui.TasmaDenetimi(ad, out n); hep += n; if (n > 0) sb.AppendLine(r);
                    ui.SekmeAc(Sekme.Oyna); yield return Bekle(40); ad = "f_" + bk + "_" + t[0] + "_oyna"; yield return Cek(ad); r = ui.TasmaDenetimi(ad, out n); hep += n; if (n > 0) sb.AppendLine(r);
                }
                if (b.x == 320 || b.x == 402 || b.x == 440 || b.x == 768 || b.x == 1024) foreach (var t in takim)
                {
                    Y8Giy(t[1], null, t[2], t[3], t[4]); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); for (int i = 0; i < 3; i++) { yield return Bekle(35); yield return Cek("g_" + bk + "_" + t[0] + "_mac" + i); } botAcik = false; root.AnaMenu(); yield return Bekle(5);
                }
                sb.AppendLine(bk + " bitti"); yaz();
            }
            // 7) Dolap'ta karakter ve desen sayfaları: üç boy
            foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(402, 874, 62, 34), new Vector4(1024, 1366, 24, 20) })
            {
                Guvenli.ust = b.z; Guvenli.alt = b.w; yield return Boyut((int)b.x, (int)b.y); string bk = (int)b.x + "x" + (int)b.y;
                foreach (var m in Y8_MASKOT) { Y8Giy(m, null, null, null, "v_kusak"); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(15); ui.KarakterAc(UiKok.KAR_TIP); yield return Bekle(40); yield return Cek("h_" + bk + "_" + m + "_beden"); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(30); yield return Cek("h_" + bk + "_" + m + "_forma"); }
                Y8Giy("oyuncak", null, "pilot", null, "duz"); ui.KarakterAc(UiKok.KAR_TEN); yield return Bekle(40); yield return Cek("h_" + bk + "_yuz"); ui.KarakterAc(UiKok.KAR_SIRT); yield return Bekle(40); yield return Cek("h_" + bk + "_sirt");
            }
            Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value; Ayar.model = m0; Ayar.dil = d0; Ayar.GORUNUM["desen"] = de0; root.GorunumDegisti(); root.ModelDegisti(); Guvenli.test = false; yield return Boyut(390, 845);
            sb.AppendLine("taşma denetimi toplam " + hep + " sorun"); sb.AppendLine("bitti"); yaz();
        }
    }
}
