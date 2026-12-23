// Ekran turu: yenilenen yüz ürünleri (2026-12-22, YuzAg, tool/karakter/sprint/yuz_urun). `ekran/kisa-yuzurun-*` dalı → `-bskip yuzurun`.
// Şeritler (her şerit tek png, soldan sağa açılar): 26 ürün Sprint'te; takımlar öbür üç tipte ve maskotlarda; mimiklerle; şapka ve saçlarla; Dolap'ın
// Yüz sayfası; maç anı. rapor.txt: ürünün üçgeni, çizim sayısı ve figürün toplamı.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static readonly string[] YU_BIYIK = { "biyik", "pos_biyik", "krema_biyik", "tuy_biyik" };
        static readonly string[] YU_YUZ = { "kecisakal", "noel_sakal", "gunes", "yuvarlak", "kare_gozluk", "pilot", "yildiz_gozluk", "kalp_gozluk", "spor_gozluk", "monokl", "korsan", "vizor", "dalgic", "duduk", "kirmizi_burun", "vampir_dis", "sakiz", "boya", "pirilti", "nefes_bandi", "yara_bandi", "kalin_kas" };
        // bıyık, yüz
        static readonly string[][] YU_TAKIM = { new[] { "pos_biyik", "gunes" }, new[] { "krema_biyik", "yildiz_gozluk" }, new[] { "tuy_biyik", "korsan" }, new[] { "biyik", "pilot" }, new[] { "yok", "noel_sakal" }, new[] { "yok", "kecisakal" }, new[] { "yok", "dalgic" }, new[] { "yok", "kalin_kas" }, new[] { "yok", "boya" }, new[] { "yok", "vizor" }, new[] { "yok", "monokl" }, new[] { "yok", "duduk" } };
        static readonly Vector3[] YU_ACI = { new Vector3(0, .04f, .95f), new Vector3(-.64f, .05f, .7f), new Vector3(-.95f, .05f, .02f), new Vector3(.64f, .05f, .7f), new Vector3(0, -.58f, .75f) };
        static readonly string[][] YU_IFADE = { new string[0], new[] { "gulumse" }, new[] { "agiz_ac" }, new[] { "bagir", "kas_cat" }, new[] { "sasir", "kas_kalk_sol", "kas_kalk_sag" } };
        // kapak ve kaş anahtarlı öbür bedenler (sprint/kapak.py): model, tip, bıyık, yüz
        static readonly string[][] YU_KAPAK = { new[] { "oyuncak", "guclu", "biyik", "duduk" }, new[] { "oyuncak", "uzun", "biyik", "duduk" }, new[] { "oyuncak", "guclu", "yok", "noel_sakal" }, new[] { "oyuncak", "uzun", "yok", "noel_sakal" }, new[] { "oyuncak", "guclu", "yok", "kecisakal" }, new[] { "oyuncak", "uzun", "pos_biyik", "vampir_dis" }, new[] { "oyuncak", "guclu", "krema_biyik", "kalin_kas" }, new[] { "oyuncak", "uzun", "krema_biyik", "kalin_kas" }, new[] { "oyuncak", "guclu", "yok", "dalgic" }, new[] { "oyuncak", "uzun", "yok", "korsan" }, new[] { "oyuncak", "atlet", "yok", "korsan" }, new[] { "oyuncak", "atlet", "yok", "kalin_kas" }, new[] { "kedi", "atlet", "yok", "kalin_kas" }, new[] { "tavsan", "atlet", "yok", "monokl" }, new[] { "panda", "atlet", "yok", "dalgic" }, new[] { "hamambocegi", "atlet", "yok", "korsan" }, new[] { "hamambocegi_erkek", "atlet", "yok", "yuvarlak" } };
        static readonly string[][] YU_KAPAK_IFADE = { new string[0], new[] { "kirp_sol", "kirp_sag" }, new[] { "kas_cat", "kisik", "gulumse" }, new[] { "kas_kalk_sol", "kas_kalk_sag", "agiz_ac" }, new[] { "kas_uzgun", "bagir" } };
        // her telefon boyu (yasin, 2026-12-23: "tüm boyutlardaki telefonlarda düzgün gözükmeli"): genişlik, yükseklik, güvenli üst, güvenli alt (pt)
        static readonly int[][] YU_BOY = { new[] { 320, 568, 0, 0 }, new[] { 375, 667, 0, 0 }, new[] { 375, 812, 44, 34 }, new[] { 390, 844, 47, 34 }, new[] { 393, 852, 59, 34 }, new[] { 402, 874, 62, 34 }, new[] { 420, 912, 68, 34 }, new[] { 430, 932, 59, 34 }, new[] { 440, 956, 62, 34 }, new[] { 744, 1133, 24, 20 }, new[] { 820, 1180, 24, 20 }, new[] { 1024, 1366, 24, 20 } };
        static PlayerView.Gorunum YuGor(string tip, string sac, string biyik, string yuz, string sapka)
        {
            var g = PlayerView.Benim(); g.tip = tip; g.sacModel = sac; g.biyik = biyik; g.yuz = yuz; g.sapka = sapka; g.sirt = g.kol = g.bel = "yok"; g.ayak = "yok"; g.sac = null; return g;
        }
        // Açıları tek png'ye yan yana çizer. once: her kareden önce çağrılır (mimik hâli gibi), kare sayısı kadar.
        IEnumerator YuSerit(string ad, PlayerView pv, Vector3 pos, Vector3[] aci, System.Action<int> once = null, float yakin = 1.12f)
        {
            const int W = 420, H = 460; Vector3 bas; float r; if (!pv.YuzNokta(out bas, out r)) { bas = pos + Vector3.up * 1.4f; r = 0; }
            // Açılar başa göredir (duruşta baş ~20° dönük). Yüz çerçevesi olmayan modelde (Tüycük) ürünün kendisi ortalanır.
            Quaternion yon = pv.YuzKok != null ? pv.YuzKok.rotation : Quaternion.identity; if (r <= 0) foreach (var rd in pv.GetComponentsInChildren<Renderer>()) if (rd.gameObject.name == "yuz_urun") { yon = rd.transform.rotation; bas = rd.transform.TransformPoint(0, .66f, .05f); yakin *= 1.4f; break; }
            if (yuRef <= 0 && r > 0) yuRef = r; float olc = (r > 0 ? Mathf.Clamp(r / yuRef, 1f, 1.4f) : 1) * yakin; var tex = new Texture2D(W * aci.Length, H, TextureFormat.RGB24, false);
            for (int i = 0; i < aci.Length; i++)
            {
                if (once != null) { once(i); yield return null; }
                yield return new WaitForEndOfFrame(); var cg = new GameObject("yu_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 40; if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);
                cg.transform.position = bas + yon * aci[i] * olc; cg.transform.LookAt(bas); c.nearClipPlane = .02f; var rt = new RenderTexture(W, H, 24); c.targetTexture = rt; c.aspect = (float)W / H; c.Render();
                var prev = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, W, H), i * W, 0); RenderTexture.active = prev; c.targetTexture = null; Destroy(cg); rt.Release(); Destroy(rt);
            }
            tex.Apply(); File.WriteAllBytes(Path.Combine(dir, ad + ".png"), tex.EncodeToPNG()); Destroy(tex);
        }
        float yuRef;
        // Yakın plan şeritleri düz beyaz ışıkta: gece salonunun mor ışığında ürünün kendi rengi okunmuyordu (r591).
        readonly List<Light> yuKapali = new List<Light>(); GameObject yuIsik; Color yuOrtam; UnityEngine.Rendering.AmbientMode yuOrtamTur; bool yuSis;
        void YuIsik(bool ac)
        {
            if (ac)
            {
                foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.enabled) { l.enabled = false; yuKapali.Add(l); }
                yuOrtam = RenderSettings.ambientLight; yuOrtamTur = RenderSettings.ambientMode; yuSis = RenderSettings.fog; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.50f, .52f, .56f); RenderSettings.fog = false; yuIsik = new GameObject("yu_isik");
                for (int i = 0; i < 2; i++) { var l = new GameObject("l").AddComponent<Light>(); l.transform.SetParent(yuIsik.transform, false); l.type = LightType.Directional; l.color = i == 0 ? new Color(1, .97f, .92f) : new Color(.86f, .92f, 1); l.intensity = i == 0 ? .85f : .35f; l.shadows = i == 0 ? LightShadows.Soft : LightShadows.None; l.transform.rotation = Quaternion.Euler(i == 0 ? 38 : 20, i == 0 ? 205 : 60, 0); }
            }
            else { Destroy(yuIsik); foreach (var l in yuKapali) if (l != null) l.enabled = true; yuKapali.Clear(); RenderSettings.ambientMode = yuOrtamTur; RenderSettings.ambientLight = yuOrtam; RenderSettings.fog = yuSis; }
        }
        static void YuSay(PlayerView pv, out int urun, out int cizim, out int hepsi)
        {
            urun = cizim = hepsi = 0;
            foreach (var rd in pv.GetComponentsInChildren<Renderer>())
            {
                if (!rd.enabled) continue; var sk = rd as SkinnedMeshRenderer; var mf = rd.GetComponent<MeshFilter>(); var m = sk != null ? sk.sharedMesh : mf != null ? mf.sharedMesh : null; if (m == null) continue; int u = 0; for (int s = 0; s < m.subMeshCount; s++) u += (int)m.GetIndexCount(s) / 3;
                hepsi += u; if (rd.gameObject.name == "yuz_urun") { urun += u; cizim += m.subMeshCount; }
            }
        }
        IEnumerator YuBir(string ad, string model, PlayerView.Gorunum gor, Vector3 pos, Vector3[] aci)
        {
            var g = new GameObject("yu_vitrin"); var pv = PlayerView.Build(g.transform, model, true, Kit.Hex("#3aa0ff"), false, gor); yield return null; pv.ShowStatic(pos, 0, 0); yield return null;
            int u, c, h; YuSay(pv, out u, out c, out h); rap.AppendLine("yuzurun " + ad + " · ürün üçgeni " + u + " · çizim " + c + " · figür " + h); yield return YuSerit("yu_" + ad, pv, pos, aci); Destroy(g); yield return null;
        }
        IEnumerator YuzUrunTuru()
        {
            { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 5) yield return null; }
            string m0 = Ayar.model, d0 = Ayar.dil; var koz0 = new Dictionary<string, string>(Ayar.KOZ); Ayar.model = "oyuncak"; Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0); var uc = new[] { YU_ACI[0], YU_ACI[1], YU_ACI[2] }; YuIsik(true);
            foreach (var b in YU_BIYIK) yield return YuBir("a_" + b, "oyuncak", YuGor("atlet", "sprint", b, "yok", "yok"), pos, YU_ACI);
            foreach (var y in YU_YUZ) yield return YuBir("a_" + y, "oyuncak", YuGor("atlet", "sprint", "yok", y, "yok"), pos, YU_ACI);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            foreach (var tip in new[] { "kadin", "guclu", "uzun" }) foreach (var t in YU_TAKIM) yield return YuBir("b_" + tip + "_" + t[0] + "_" + t[1], "oyuncak", YuGor(tip, tip == "kadin" ? "atkuyrugu" : "kisa", t[0], t[1], "yok"), pos, uc);
            foreach (var m in new[] { "tuycuk", "kedi", "tavsan", "panda", "robot", "hamambocegi", "hamambocegi_erkek" }) if (Ayar.ModelVar(m)) foreach (var t in YU_TAKIM) yield return YuBir("c_" + m + "_" + t[0] + "_" + t[1], m, YuGor("atlet", "sprint", t[0], t[1], "yok"), pos, uc);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            // yüz oynarken: ürün yüzle birlikte hareket etmeli (soldan sağa YU_IFADE)
            foreach (var tip in new[] { "atlet", "kadin" })
                foreach (var t in new[] { new[] { "biyik", "yok" }, new[] { "pos_biyik", "gunes" }, new[] { "krema_biyik", "kalin_kas" }, new[] { "tuy_biyik", "yuvarlak" }, new[] { "yok", "noel_sakal" }, new[] { "yok", "kecisakal" }, new[] { "yok", "duduk" }, new[] { "yok", "vampir_dis" }, new[] { "yok", "sakiz" }, new[] { "yok", "dalgic" }, new[] { "yok", "boya" }, new[] { "yok", "monokl" } })
                {
                    var g = new GameObject("yu_mimik"); var pv = PlayerView.Build(g.transform, "oyuncak", true, Kit.Hex("#3aa0ff"), false, YuGor(tip, tip == "kadin" ? "atkuyrugu" : "sprint", t[0], t[1], "yok")); yield return null; pv.ShowStatic(pos, 0, 0); yield return null;
                    foreach (int a in new[] { 0, 3 }) yield return YuSerit("yu_e_" + tip + "_" + t[0] + "_" + t[1] + (a == 0 ? "_on" : "_34"), pv, pos, new[] { YU_ACI[a], YU_ACI[a], YU_ACI[a], YU_ACI[a], YU_ACI[a] }, i => { pv.IfadeTemizle(); foreach (var k in YU_IFADE[i]) pv.Ifade(k, 1); });
                    Destroy(g); yield return null;
                }
            foreach (var t in YU_KAPAK)
            {
                if (!Ayar.ModelVar(t[0])) continue; var g = new GameObject("yu_kapak"); var pv = PlayerView.Build(g.transform, t[0], true, Kit.Hex("#3aa0ff"), false, YuGor(t[1], "kisa", t[2], t[3], "yok")); yield return null; pv.ShowStatic(pos, 0, 0); yield return null;
                yield return YuSerit("yu_f_" + t[0] + "_" + t[1] + "_" + t[3], pv, pos, new[] { YU_ACI[0], YU_ACI[0], YU_ACI[0], YU_ACI[0], YU_ACI[0] }, i => { pv.IfadeTemizle(); foreach (var k in YU_KAPAK_IFADE[i]) pv.Ifade(k, 1); });
                Destroy(g); yield return null;
            }
            // saç, bıyık, yüz, şapka
            foreach (var k in new[] { new[] { "sprint", "pos_biyik", "gunes", "kep" }, new[] { "kisa", "yok", "noel_sakal", "noel_sapka" }, new[] { "afro", "biyik", "korsan", "yok" }, new[] { "kel", "yok", "noel_sakal", "yok" }, new[] { "kisa", "tuy_biyik", "monokl", "top_sapka" }, new[] { "cp_disko", "yok", "spor_gozluk", "yok" }, new[] { "uzay", "yok", "dalgic", "yok" }, new[] { "sprint", "yok", "vizor", "bere" }, new[] { "perde", "yok", "pilot", "yok" }, new[] { "kisa", "krema_biyik", "kare_gozluk", "kapson" }, new[] { "kel", "yok", "korsan", "yok" }, new[] { "kisa", "yok", "kalin_kas", "kep" } })
                yield return YuBir("d_" + k[0] + "_" + k[1] + "_" + k[2] + "_" + k[3], "oyuncak", YuGor("atlet", k[0], k[1], k[2], k[3]), pos, uc);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            YuIsik(false);
            if (root.ui != null)
            {
                root.AnaMenu(); yield return Bekle(10); var ui = root.ui; bool rd0 = Ayar.reduce, rs0 = Ayar.reduceSecim; Ayar.reduce = Ayar.reduceSecim = true; Ayar.dil = "tr"; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(10); ui.KarakterAc(UiKok.KAR_TEN);
                foreach (var y in new[] { "gunes", "noel_sakal", "dalgic", "kalin_kas" }) { ui.KarakterDene(Kozmetik.YUZ, y); yield return Bekle(60); root.vitrin.a = 25; yield return Bekle(6); yield return Cek("yu_dolap_" + y); }
                ui.DolapSonaKaydir(); ui.KarakterDene(Kozmetik.YUZ, "yok"); ui.KarakterDene(Kozmetik.BIYIK, "pos_biyik"); yield return Bekle(60); yield return Cek("yu_dolap_pos_biyik"); Ayar.reduce = rd0; Ayar.reduceSecim = rs0; Ayar.dil = d0; ui.Kirlet();
            }
            foreach (var k in new[] { new[] { "atlet", "sprint", "pos_biyik", "gunes" }, new[] { "kadin", "atkuyrugu", "yok", "noel_sakal" }, new[] { "atlet", "kisa", "krema_biyik", "kecisakal" } })
            {
                Ayar.KOZ[Kozmetik.TIP] = k[0]; Ayar.KOZ[Kozmetik.SAC] = k[1]; Ayar.KOZ[Kozmetik.BIYIK] = k[2]; Ayar.KOZ[Kozmetik.YUZ] = k[3]; Ayar.KOZ[Kozmetik.SAPKA] = "yok";
                root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60); yield return Cek("yu_mac_" + k[0] + "_" + k[3] + "_1"); yield return Bekle(90); yield return Cek("yu_mac_" + k[0] + "_" + k[3] + "_2"); botAcik = false; root.AnaMenu(); yield return Bekle(10);
            }
            if (root.ui != null)
            {   // Dolap ve maç her ekran boyunda: taşma ve çakışma denetimi rapor.txt'de ("taşma yu_boy_…")
                var ui = root.ui; int w0 = Screen.width, h0 = Screen.height; bool rd0 = Ayar.reduce, rs0 = Ayar.reduceSecim; Ayar.reduce = Ayar.reduceSecim = true; Ayar.dil = "tr"; dKare = 0; dSorun = 0;
                foreach (var b in YU_BOY)
                {
                    Guvenli.test = true; Guvenli.ust = b[2]; Guvenli.alt = b[3]; Guvenli.sol = Guvenli.sag = 0; string ek = "yu_boy_" + b[0] + "x" + b[1]; yield return Boyut(b[0], b[1]); ui.Kirlet();
                    ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(5); ui.KarakterAc(UiKok.KAR_TEN);
                    ui.KarakterDene(Kozmetik.BIYIK, "yok"); ui.KarakterDene(Kozmetik.YUZ, "noel_sakal"); yield return DCek(ui, ek + "_noel_sakal", 40);
                    ui.KarakterDene(Kozmetik.YUZ, "dalgic"); ui.KarakterDene(Kozmetik.BIYIK, "krema_biyik"); ui.DolapSonaKaydir(); yield return DCek(ui, ek + "_dalgic", 40);
                    if (b[0] != 320 && b[0] != 440 && b[0] != 1024) continue;
                    Ayar.KOZ[Kozmetik.TIP] = "atlet"; Ayar.KOZ[Kozmetik.SAC] = "kisa"; Ayar.KOZ[Kozmetik.BIYIK] = "pos_biyik"; Ayar.KOZ[Kozmetik.YUZ] = "gunes"; Ayar.KOZ[Kozmetik.SAPKA] = "yok";
                    root.StartMatch(false, false, false); botAcik = true; yield return Bekle(90); yield return Cek(ek + "_mac"); botAcik = false; root.AnaMenu(); yield return Bekle(10);
                }
                Guvenli.test = false; yield return Boyut(w0, h0); Ayar.reduce = rd0; Ayar.reduceSecim = rs0; Ayar.dil = d0; ui.Kirlet(); rap.AppendLine("yüz ürünü boyları · " + dKare + " kare · " + dSorun + " sorun"); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            foreach (var kv in koz0) Ayar.KOZ[kv.Key] = kv.Value; Ayar.model = m0;
        }
    }
}
