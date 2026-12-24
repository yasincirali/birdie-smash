// Raket eli turu (2026-12-24, `ekran/kisa-raketeli-*` dalı, `-bskip raketeli`). yasin: "kullandığı raket elini seçebilmeli sağlak mı
// solak mı"; "bu sporun doğasında ve anatomisinde olacak şekilde". Kareler:
//  - e_<beden>_<poz>: sağlak (solda) ve solak (sağda) yan yana; Sprint bütün vuruşlarda, diğer bedenler dört pozda. Forma yazısı düz kalır.
//  - s_<boy>_...: Dolap'taki seçim, 320×568'den iPad'e on üç boy, TR/EN/Tayca, ×1 ve ×2 yazı; dokunuştan önce ve sonra; bir maskotta.
//  - o_<boy>: Oyna sahnesi solak. v_####: solak oyuncuyla 12 sn'lik maç (30 kare/sn sabit adım, videoya dizilir). t_: anlık tekrar.
//  - rapor.txt: iki elde maç boyunca en büyük bilek düzeltmesi, kare hatası.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator RaketEliCift(string ad, string mdl, string tip, string sirt, string kol, string[] pozlar)
        {
            Vector3 o = Kit.W(Court.MID, Court.NET + 5f, 0); var g = new GameObject("raketeli"); var pv = new PlayerView[2];
            for (int i = 0; i < 2; i++)
            {
                var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, sirt = sirt, kol = kol, solak = i == 1 };
                pv[i] = PlayerView.Build(g.transform, mdl, true, gor.forma, false, gor);
            }
            yield return null;
            foreach (var p in pozlar)
            {
                var q = p.Split(':'); float f = q.Length > 1 ? float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture) : 0, yon = q.Length > 2 ? float.Parse(q[2], System.Globalization.CultureInfo.InvariantCulture) : 0;
                for (int k = 0; k < 2; k++)
                {
                    for (int i = 0; i < 2; i++) { var yer = o + Vector3.right * (i == 0 ? -.85f : .85f); float y = i == 0 ? yon : -yon; if (q[0] == "dur") pv[i].ShowStatic(yer, y, 0); else pv[i].ShowPoz(yer, y, q[0], f); }
                    yield return null;
                }
                yield return YakinNokta("e_" + ad + "_" + q[0] + (yon > 90 ? "_arka" : ""), o + Vector3.up * 1.05f, new Vector3(0, .25f, 4.3f), 720, 560);
            }
            Destroy(g); yield return null;
        }
        // Karşılaştırma videosu: her vuruş yarım hızda, sağlak solda, solak sağda; oyundaki gibi arkadan. Kareler c_####.jpg (30 kare/sn).
        int ciftNo;
        IEnumerator RaketEliFilm(string mdl, string[] klipler)
        {
            Vector3 o = Kit.W(Court.MID, Court.NET + 3f, 0); var g = new GameObject("raketeli_film"); var pv = new PlayerView[2]; int w = 960, h = 720;
            for (int i = 0; i < 2; i++) { var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), solak = i == 1 }; pv[i] = PlayerView.Build(g.transform, mdl, true, gor.forma, false, gor); }
            var kg = new GameObject("raketeli_kamera"); var c = kg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 36; c.nearClipPlane = .02f; if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);
            kg.transform.position = o + new Vector3(0, 1.75f, -4.6f); kg.transform.LookAt(o + Vector3.up * 1.05f); var rt = new RenderTexture(w, h, 24); c.targetTexture = rt; c.aspect = (float)w / h; yield return null;
            foreach (var kl in klipler)
                for (int n = 0; n < 36; n++)
                {
                    float f = Mathf.Clamp01(n / 30f); for (int i = 0; i < 2; i++) pv[i].ShowPoz(o + Vector3.right * (i == 0 ? -.95f : .95f), i == 0 ? 8 : -8, kl, Mathf.Min(f, .99f)); yield return new WaitForEndOfFrame();
                    c.Render(); RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, "c_" + (ciftNo++).ToString("D4") + ".jpg"), t.EncodeToJPG(90)); Destroy(t);
                }
            rap.AppendLine("raket eli film " + mdl + " · " + string.Join(" ", klipler) + " · son kare " + ciftNo); c.targetTexture = null; Destroy(kg); Destroy(g); rt.Release(); Destroy(rt); yield return null;
        }
        IEnumerator RaketEliTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("raket eli: menü yok"); yield break; }
            string m0 = Ayar.model, d0 = Ayar.dil; bool s0 = Ayar.solak; Ayar.dil = "tr"; Ayar.antrenman = true; Ayar.model = "oyuncak";
            // 1) seçim: en küçük telefondan iPad'e
            foreach (var bo4 in RAKETELI_BOY)
            {
                var b = new Vector2Int(bo4[0], bo4[1]); bool dort = b.x == 320 || b.y == 667 || b.x == 440 || b.x == 1024;   // İngilizce ve maskot kareleri dört boyda
                yield return Cihaz(b.x, b.y); string bo = b.x + "x" + b.y;
                foreach (var dil in new[] { "tr", "en", "th" })
                {
                    if (dil == "th" && b.x != 320 || dil == "en" && !dort) continue;
                    Ayar.dil = dil; Ayar.solak = false; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5); ui.SekmeAc(Sekme.Soyunma); ui.KarakterAc(UiKok.KAR_TIP); yield return Bekle(50); yield return Cek("s_" + bo + "_" + dil + "_1_sag");
                    if (dil != "tr") continue; ui.ElSecTur(true); yield return Bekle(50); yield return Cek("s_" + bo + "_tr_2_sol"); if (!Ayar.solak || root.vitrin.Fig == null || !root.vitrin.Fig.Solak) rap.AppendLine("HATA raket eli: dokunuş figürü solak yapmadı " + bo);
                }
                Ayar.dil = "tr"; Ayar.yaziTest = 2; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5); ui.SekmeAc(Sekme.Soyunma); ui.KarakterAc(UiKok.KAR_TIP); yield return Bekle(50); yield return Cek("s_" + bo + "_x2"); Ayar.yaziTest = 0;
                if (dort) { Ayar.solak = false; Ayar.model = "panda"; root.GorunumDegisti(); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5); ui.SekmeAc(Sekme.Soyunma); ui.KarakterAc(UiKok.KAR_TEN); yield return Bekle(50); yield return Cek("s_" + bo + "_panda_1"); ui.ElSecTur(true); yield return Bekle(50); yield return Cek("s_" + bo + "_panda_2_sol"); }
                Ayar.solak = true;
                Ayar.model = "oyuncak"; root.GorunumDegisti(); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(60); yield return Cek("o_" + bo + "_solak");
            }
            Guvenli.test = false; yield return Boyut(585, 1267);
            // 2) maç: iki elde bilek düzeltmesi, solakta video ve anlık tekrar
            for (int e = 0; e < 2; e++)
            {
                Ayar.solak = e == 1; root.GorunumDegisti(); GameRoot.TekrarZorla = e == 1; root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); yield return Bekle(5); SabitDt = 1f / 30; float asim = 0; int no = 0, tekrar = 0;
                PlayerView ben = null; foreach (var p in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!p.hakem && p.isMe && p.transform.parent == root.transform && p.Solak == (e == 1)) ben = p;
                for (int i = 0; i < 30 * (e == 0 ? 8 : 12) && root.ekran == Ekran.Oyun; i++)
                {
                    if (ben != null) asim = Mathf.Max(asim, ben.TaniBilekAsim);
                    if (e == 0) { yield return null; continue; }
                    yield return new WaitForEndOfFrame();
                    var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply();
                    File.WriteAllBytes(Path.Combine(dir, "v_" + (no++).ToString("D4") + ".jpg"), t.EncodeToJPG(85)); Destroy(t); yield return null;
                }
                if (e == 1)
                {   // anlık tekrar: video içinde açılmadıysa beklenir, beş kare (r1013'te video içinde hiç açılmadı)
                    float t0 = Time.realtimeSinceStartup; var gor = new HashSet<string>(); while (!root.TekrarAktif && root.ekran == Ekran.Oyun && Time.realtimeSinceStartup - t0 < 300) { TekrarAvi(gor); yield return null; }
                    SabitDt = 0; foreach (var x in new[] { .08f, .25f, .42f, .6f, .8f }) { float t1 = Time.realtimeSinceStartup; while (root.TekrarAktif && root.TekrarIlerleme < x && Time.realtimeSinceStartup - t1 < 60) yield return null; if (!root.TekrarAktif) break; yield return Cek("t_" + (++tekrar)); }
                }
                rap.AppendLine("raket eli " + (e == 0 ? "sağlak" : "solak") + " maç · en büyük bilek düzeltmesi " + asim.ToString("F1") + "° · tekrar karesi " + tekrar + " · figür " + (ben != null));
                SabitDt = 0; botAcik = false; GameRoot.TekrarZorla = false; root.AnaMenu(); yield return Bekle(10);
            }
            // 3) bedenler yan yana (maç figürleri gizli)
            Ayar.solak = false; root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = false; root.GirisAtla(); yield return Bekle(20);
            var gizli = new List<GameObject>(); foreach (var p in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!p.hakem && p.transform.parent == root.transform) { gizli.Add(p.gameObject); p.gameObject.SetActive(false); }
            yield return RaketEliFilm("oyuncak", new[] { "serve_bh", "clear", "smash", "bh_arka_clear", "rth", "drive", "net", "lunge", "bh_lunge" }); yield return RaketEliFilm("panda", new[] { "smash", "bh_arka_clear", "lunge" });
            yield return RaketEliCift("sprint", "oyuncak", null, null, null, new[] { "dur", "dur:0:180", "serve_bh:.4:20", "clear:.62:20", "smash:.55:20", "bh_arka_clear:.5:20", "lunge:.5:20", "bh_lunge:.5:20", "net:.5:20", "drive:.5:20", "rth:.5:20" });
            foreach (var tip in new[] { "kadin", "uzun", "guclu" }) yield return RaketEliCift(tip, "oyuncak", tip, null, null, RAKETELI_AZ);
            foreach (var m in ANATOMI_MASKOT) if (Ayar.ModelVar(m)) yield return RaketEliCift(m, m, null, null, null, RAKETELI_AZ);
            yield return RaketEliCift("pelerin", "oyuncak", null, "sovalye_pelerin", "kalkan", new[] { "dur:0:20", "smash:.55:150", "clear:.62:150" }); yield return RaketEliCift("canta", "oyuncak", null, "raket_canta", "pizza", new[] { "dur:0:150", "smash:.55:150" }); yield return RaketEliCift("kanat", "oyuncak", "kadin", "yarasa_kanat", null, new[] { "dur:0:150", "clear:.62:150" });
            foreach (var x in gizli) if (x != null) x.SetActive(true); root.AnaMenu(); yield return Bekle(10);
            Ayar.model = m0; Ayar.dil = d0; Ayar.solak = s0; root.GorunumDegisti();
        }
        // Kısa tur (`ekran/kisa-raketelib-*`, `-bskip raketelib`): insan bedenleri birkaç vuruşta yan yana ve kare başı çöp A/B'si. Hız turunda (r1021) iki
        // solağın çöpü main'den 8,6 KB/kare yüksek okundu; orada ralli de farklıydı. Burada aynı koşuda, aynı tohumla sağlak ve solak ikişer kez
        // ölçülür; Unity'nin sayacı (yoksa mono farkı) kare kare okunur, ortanca olay sıçramalarından etkilenmez.
        IEnumerator RaketEliKisa()
        {
            string m0 = Ayar.model; bool s0 = Ayar.solak; Ayar.antrenman = true; Ayar.dil = "tr"; var koz0 = new Dictionary<string, string>(Ayar.KOZ); Ayar.model = "oyuncak"; Ayar.solak = false; root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = false; root.GirisAtla(); yield return Bekle(20);
            var gizli = new List<GameObject>(); foreach (var p in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!p.hakem && p.transform.parent == root.transform) { gizli.Add(p.gameObject); p.gameObject.SetActive(false); }
            foreach (var tip in new[] { null, "kadin", "uzun", "guclu" }) yield return RaketEliCift(tip ?? "sprint", "oyuncak", tip, null, null, new[] { "dur:0:20", "dur:0:160", "clear:.62:20", "smash:.55:20", "smash:.55:160", "bh_arka_clear:.5:20", "rth:.62:20", "lunge:.5:20", "bh_lunge:.5:20" });
            foreach (var x in gizli) if (x != null) x.SetActive(true); root.AnaMenu(); yield return Bekle(10);
            var cp = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame"); rap.AppendLine("çöp sayacı " + cp.Valid);
            foreach (var k in new[] { "tip=kadin", "sac_model=geriye", "sapka=noel_sapka", "sirt=ayi_pelerin", "kol=ag_kalkan", "bel=pullu_kusak", "ayak=paten" }) { var q = k.Split('='); Ayar.KOZ[q[0]] = q[1]; }
            Ayar.kariyerModu = true; Ayar.target = 21;
            for (int t = 0; t < 4; t++)
            {
                bool sol = t % 2 == 1; Ayar.solak = sol; root.ModelDegisti(); GameRoot.TurTohum = 4242; Random.InitState(4242); rng = new System.Random(4242); SabitDt = .05f; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(5);
                var st = root.match.stil; var kart = new OyuncuKarti { ad = "hz", model = "oyuncak", solak = sol }; foreach (var k in Ayar.KOZ) kart.gorunus[k.Key] = k.Value; var kart0 = st.kart; st.kart = kart; root.match.op.el = sol ? -1 : 1; root.ModelDegisti(); st.kart = kart0; yield return Bekle(30);
                var l = new List<long>(); double top = 0; int olay = root.match.sc[0] + root.match.sc[1]; bool sy = cp.Valid && cp.LastValue > 0; long mo = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(); int gc = System.GC.CollectionCount(0);
                for (int i = 0; i < 480; i++) { yield return null; long m = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(); int c = System.GC.CollectionCount(0); long v = sy ? cp.LastValue : c == gc ? System.Math.Max(0, m - mo) : 0; mo = m; gc = c; l.Add(v); top += v; } l.Sort();
                rap.AppendLine("çöp " + (sol ? "solak" : "sağlak") + " · ortanca " + l[240] + " · %90 " + l[432] + " · en çok " + l[479] + " · ortalama " + (top / 480).ToString("F0") + " B/kare · kaynak " + (sy ? "sayaç" : "mono farkı") + " · sayı " + (root.match.sc[0] + root.match.sc[1] - olay));
                botAcik = false; root.AnaMenu(); SabitDt = 0; yield return Bekle(10);
            }
            cp.Dispose(); GameRoot.TurTohum = 0; Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value; Ayar.model = m0; Ayar.solak = s0; root.ModelDegisti();
        }
        static readonly int[][] RAKETELI_BOY = { new[] { 320, 568 }, new[] { 360, 800 }, new[] { 375, 667 }, new[] { 375, 812 }, new[] { 390, 844 }, new[] { 393, 852 }, new[] { 402, 874 }, new[] { 420, 912 }, new[] { 430, 932 }, new[] { 440, 956 }, new[] { 744, 1133 }, new[] { 820, 1180 }, new[] { 1024, 1366 } };
        static readonly string[] RAKETELI_AZ = { "dur:0:20", "smash:.55:20", "bh_arka_clear:.5:20", "lunge:.5:20" };
    }
}
