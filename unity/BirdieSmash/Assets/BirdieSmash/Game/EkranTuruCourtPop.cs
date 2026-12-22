// Ekran turu: Court Pop saç, bıyık ve aksesuarları (2026-12-22, yasin'in paketi; Aksesuar.Coz2, tool/karakter/court_pop). `ekran/kisa-courtpop-*`
// dalı → `-bskip courtpop`. Kareler: yedi hazır kombin iki Sprint'te (atlet, kadın) önden ve arkadan; saçın üstüne oturan şapkalar farklı
// saçlarda; iki kombinle vuruş şeritleri; sevinç pozları; Dolap'ın Saç, Yüz ve Şapka sayfaları (TR, EN ve diğer dillerde taşma raporu); maç anı.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        // saç, bıyık, yüz, şapka
        static readonly string[][] CP_KOMBIN = {
            new[] { "cp_kizil", "cp_kont", "cp_kaptan", "yok" }, new[] { "cp_disko", "cp_serif", "cp_supernova", "yok" }, new[] { "cp_ikiz", "cp_lokum", "yok", "cp_vakvak" }, new[] { "cp_alev", "cp_yildirim", "cp_8bit", "yok" },
            new[] { "cp_kutup", "cp_usta", "cp_bashakem", "yok" }, new[] { "cp_ananas", "cp_feslegen", "yok", "cp_bas" }, new[] { "cp_kutup", "cp_kont", "yok", "cp_tuytaci" } };
        static readonly string[] CP_SERIT = { "smash", "clear", "bh_over", "bh_arka_clear", "bh_arka_smash", "drive", "lunge", "bh_net", "serve", "run", "jump" };
        static PlayerView.Gorunum CpGor(string tip, string[] k)
        {
            var g = PlayerView.Benim(); g.tip = tip; g.sacModel = k[0]; g.biyik = k[1]; g.yuz = k[2]; g.sapka = k[3]; g.sirt = g.kol = g.bel = "yok"; g.ayak = "yok"; g.sac = null; return g;
        }
        IEnumerator CpBas(string tip, string[] k, string ad, Vector3 pos)
        {
            var g = new GameObject("cp_vitrin"); var pv = PlayerView.Build(g.transform, "oyuncak", true, Kit.Hex("#3aa0ff"), false, CpGor(tip, k)); yield return null;
            pv.ShowStatic(pos, 0, 0); yield return null; Vector3 bas; float r; if (!pv.YuzNokta(out bas, out r)) bas = pos + Vector3.up * 1.4f; bas += Vector3.up * .16f;
            yield return YakinNokta("cp_" + tip + "_" + ad + "_on", bas, new Vector3(-.45f, .08f, 1.25f), 480, 540); yield return YakinNokta("cp_" + tip + "_" + ad + "_yan", bas, new Vector3(1.3f, .1f, .1f), 480, 540); yield return YakinNokta("cp_" + tip + "_" + ad + "_arka", bas, new Vector3(-.5f, .2f, -1.2f), 480, 540);
            int uc = 0, ciz = 0; foreach (var rd in pv.GetComponentsInChildren<Renderer>()) { if (!rd.enabled) continue; var sk = rd as SkinnedMeshRenderer; var mf = rd.GetComponent<MeshFilter>(); var m = sk != null ? sk.sharedMesh : mf != null ? mf.sharedMesh : null; if (m == null) continue; for (int s = 0; s < m.subMeshCount; s++) uc += (int)m.GetIndexCount(s) / 3; ciz += rd.sharedMaterials.Length; }
            rap.AppendLine("courtpop " + tip + " " + string.Join("+", k) + " · üçgen " + uc + " · çizim " + ciz + " · " + pv.VaryantOzet()); Destroy(g); yield return null;
        }
        // klipler/goz/bas/son: başka klip, bakış ve faz aralığı (raketin saça girişi: SacEz, VurusYolu).
        IEnumerator CpSerit(string tip, string[] k, string ad, Vector3 pos, string[] klipler = null, Vector3? goz = null, float bas = 0, float son = 1)
        {
            const int N = 7; var g = new GameObject("cp_serit"); var pv = PlayerView.Build(g.transform, "oyuncak", true, Kit.Hex("#3aa0ff"), false, CpGor(tip, k)); yield return null;
            foreach (var sk in pv.GetComponentsInChildren<SkinnedMeshRenderer>(true)) sk.forceMatrixRecalculationPerRender = true;   // aynı karede ardışık pozlar: yoksa gövde ilk pozda kalır, saç kafadan ayrı görünür (r516)
            float ezEn = 0; foreach (var clip in klipler ?? CP_SERIT)
            {
                yield return new WaitForEndOfFrame(); var cg = new GameObject("klip_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 70; if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);
                cg.transform.position = pos + (goz ?? new Vector3(.8f, .9f, 1.5f)); cg.transform.LookAt(pos + Vector3.up * 1.05f);
                var rt = new RenderTexture(320, 480, 24); c.targetTexture = rt; c.aspect = 320f / 480f; var tex = new Texture2D(320 * N, 480, TextureFormat.RGB24, false); var prev = RenderTexture.active;
                for (int i = 0; i < N; i++) { pv.ShowPoz(pos, 0, clip, Mathf.Lerp(bas, son, (i + .5f) / N)); ezEn = Mathf.Max(ezEn, pv.TaniEz); c.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 320, 480), i * 320, 0); RenderTexture.active = prev; }
                tex.Apply(); c.targetTexture = null; File.WriteAllBytes(Path.Combine(dir, "cp_serit_" + tip + "_" + ad + "_" + clip + ".png"), tex.EncodeToPNG()); Destroy(tex); Destroy(cg); rt.Release(); Destroy(rt);
            }
            rap.AppendLine("saç ezilmesi " + tip + " " + ad + " en çok " + ezEn.ToString("F2") + " (birim baş)"); Destroy(g); yield return null;
        }
        IEnumerator CourtPopTuru()
        {
            { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 5) yield return null; }
            string m0 = Ayar.model, d0 = Ayar.dil; var koz0 = new Dictionary<string, string>(Ayar.KOZ); Ayar.model = "oyuncak"; Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0);
            for (int i = 0; i < CP_KOMBIN.Length; i++) foreach (var tip in new[] { "atlet", "kadin" }) yield return CpBas(tip, CP_KOMBIN[i], "kombin" + (i + 1), pos);
            foreach (var tip in new[] { "guclu", "uzun" }) foreach (int i in new[] { 0, 2, 5 }) yield return CpBas(tip, CP_KOMBIN[i], "kombin" + (i + 1), pos);
            foreach (var s in new[] { "sprint", "kisa", "kel", "afro", "topuz", "bulut", "cp_disko", "cp_alev", "cp_ananas" }) foreach (var h in new[] { "cp_vakvak", "cp_tuytaci", "cp_bas" }) yield return CpBas("atlet", new[] { s, "yok", "yok", h }, s + "_" + h, pos);
            yield return CpBas("atlet", new[] { "cp_kizil", "yok", "yok", "kep" }, "kep_altinda", pos); yield return CpBas("atlet", new[] { "sprint", "cp_usta", "noel_sakal", "yok" }, "sakal_ustu", pos);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            yield return CpSerit("atlet", new[] { "cp_disko", "cp_usta", "cp_kaptan", "cp_tuytaci" }, "disko_tac", pos); yield return CpSerit("kadin", new[] { "cp_ananas", "yok", "cp_supernova", "cp_bas" }, "ananas_kulaklik", pos);
            foreach (var gs in new[] { "afro", "cp_disko", "cp_ikiz", "cp_ananas", "bulut" }) foreach (var arka in new[] { true, false })
                yield return CpSerit(gs == "cp_ikiz" ? "kadin" : "atlet", new[] { gs, "yok", "yok", "yok" }, "giris_" + gs + (arka ? "_arka" : "_on"), pos, new[] { "rth", "clear", "serve" }, arka ? new Vector3(-.8f, 1.8f, -2.1f) : new Vector3(.7f, 1.3f, 1.5f), .1f, .9f);
            foreach (var gt in new[] { "guclu", "uzun" }) yield return CpSerit(gt, new[] { "afro", "yok", "yok", "yok" }, "giris_afro", pos, new[] { "rth", "clear", "bh_kill" }, new Vector3(-.8f, 1.8f, -2.1f), .1f, .9f);
            foreach (var sv in new[] { "selam", "helikopter", "zipla", "disko", "ucak" }) { var g = CpGor("atlet", new[] { "cp_disko", "cp_usta", "cp_kaptan", "cp_tuytaci" }); var t = KhCiz("cp_sevinc_" + sv, () => Kahraman.Deneme(g, Kahraman.Poz.Sevinc, sv)); if (t != null) Destroy(t); yield return null; }
            // Dolap sayfaları
            if (root.ui != null)
            {
                root.AnaMenu(); yield return Bekle(10); var ui = root.ui; bool rd0 = Ayar.reduce, rs0 = Ayar.reduceSecim; Ayar.reduce = Ayar.reduceSecim = true; int n;
                foreach (var dl in new[] { "tr", "en", "da", "id", "ja", "ko", "ms", "th", "zh" })
                {
                    Ayar.dil = dl; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(10); ui.KarakterAc(UiKok.KAR_TEN); ui.KarakterDene(Kozmetik.BIYIK, "cp_kont"); ui.KarakterDene(Kozmetik.YUZ, "cp_kaptan"); yield return Bekle(60); root.vitrin.a = 25; yield return Bekle(6); yield return Cek("cp_dolap_yuz_" + dl); rap.AppendLine(ui.TasmaDenetimi("cp_dolap_yuz_" + dl, out n));
                    ui.DolapSonaKaydir(); yield return Bekle(10); yield return Cek("cp_dolap_biyik_" + dl); rap.AppendLine(ui.TasmaDenetimi("cp_dolap_biyik_" + dl, out n));
                    ui.KategoriGec(UiKok.KAR_SAC); ui.KarakterDene(Kozmetik.SAC, "cp_disko"); yield return Bekle(60); yield return Cek("cp_dolap_sac_" + dl); rap.AppendLine(ui.TasmaDenetimi("cp_dolap_sac_" + dl, out n));
                    ui.KategoriGec(UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, "cp_vakvak"); yield return Bekle(60); yield return Cek("cp_dolap_sapka_" + dl); rap.AppendLine(ui.TasmaDenetimi("cp_dolap_sapka_" + dl, out n));
                }
                Ayar.reduce = rd0; Ayar.reduceSecim = rs0; Ayar.dil = d0; ui.Kirlet();
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            // maç anı: iki kombin, iki Sprint
            foreach (var mk in new[] { new[] { "atlet", "2" }, new[] { "kadin", "0" } })
            {
                var k = CP_KOMBIN[int.Parse(mk[1])]; Ayar.KOZ[Kozmetik.TIP] = mk[0]; Ayar.KOZ[Kozmetik.SAC] = k[0]; Ayar.KOZ[Kozmetik.BIYIK] = k[1]; Ayar.KOZ[Kozmetik.YUZ] = k[2]; Ayar.KOZ[Kozmetik.SAPKA] = k[3];
                root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60); yield return Cek("cp_mac_" + mk[0] + "_1"); yield return Bekle(90); yield return Cek("cp_mac_" + mk[0] + "_2"); botAcik = false; root.AnaMenu(); yield return Bekle(10);
            }
            foreach (var kv in koz0) Ayar.KOZ[kv.Key] = kv.Value; Ayar.model = m0;
        }
    }
}
