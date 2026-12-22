// Ekran turu: Sprint III beden tipleri ve 11 yeni saç (2026-12-22, yasin: "birdie için yeni kaliteli saç modelleri, erkek ve kadın" +
// "modelin kadın halini üretelim"; karar kartı: "Yeni tip olarak ekle"). `ekran/kisa-sprint3*` dalı → `-bskip sprint`. Sonuçlar yasin'e
// TestFlight'tan önce gösterilir; aynı kareler yeni saç eklenince de yeter. Sıra: figür yakın planları (süre biterse en önemlisi elde
// kalsın), boyama, saçlar, şapka, ortak klipler, Dolap sayfaları (yazı taşma denetimiyle), maç.
using System.Collections;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static readonly string[] SPRINT_TIP = { "sprint", "sprint_kadin" };
        static readonly string[] SPRINT_KLIP = { "idle", "smash", "clear", "bh_over", "lunge", "bh_lunge", "serve", "run" };

        IEnumerator SprintTuru()
        {
            Vector3 pos = Kit.W(1.4f, Court.NET + 4.4f, 0);   // kort içi: yan tribün (3 Ara) çizgi dışındaki figürü (r473), file önden bakışı (r476) kapatıyordu
            foreach (var tip in SPRINT_TIP)
            {
                yield return SprintFigur("sprint_" + tip, pos, SprintGor(tip, "#3aa0ff"), true, true);
                yield return SprintFigur("sprint_" + tip + "_kirmizi", pos, SprintGor(tip, "#e23b3b"), true, false);
                yield return SprintFigur("sprint_" + tip + "_beyaz", pos, SprintGor(tip, "#f2f2ee"), true, false);
                var g = SprintGor(tip, "#d8ff5a"); g.ten = Kit.Hex("#7a4c33"); g.sac = Kit.Hex("#1d1b1b"); g.bant = Kit.Hex("#e23b3b"); g.bilek = Kit.Hex("#e23b3b");
                yield return SprintFigur("sprint_" + tip + "_koyu", pos, g, true, false);
                g = SprintGor(tip, "#3aa0ff"); g.desen = "cift_serit"; g.sac = Kit.Hex("#e8508f"); g.ten = Kit.Hex("#f6d7c3");
                yield return SprintFigur("sprint_" + tip + "_desen", pos, g, true, false);
                foreach (var s in new[] { "kep", "buyucu" }) { g = SprintGor(tip, "#3aa0ff"); g.sapka = s; g.yuz = s == "kep" ? "gunes" : null; yield return SprintFigur("sprint_" + tip + "_" + s, pos, g, false, false); }
                yield return SprintKlip(tip, pos);
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            foreach (var o in Kozmetik.Liste(Kozmetik.SAC))
            {
                if (o.aks == null || !o.aks.StartsWith("s3_")) continue;
                foreach (var tip in new[] { "sprint", "sprint_kadin", "atlet", "kadin" })
                {
                    var g = SprintGor(tip, "#3aa0ff"); g.sacModel = o.id; if (tip == "kadin") g.sac = Kit.Hex("#b8502a");
                    yield return SprintFigur("sac_" + o.id + "_" + tip, pos, g, false, false);
                }
            }
            { var g = SprintGor("sprint", "#3aa0ff"); g.sacModel = "afro"; yield return SprintFigur("sac_eski_afro_sprint", pos, g, false, false); }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());

            var ui = root.ui; if (ui == null || Ayar.gear == null) yield break;
            string m0 = Ayar.model, t0 = Ayar.KOZ[Kozmetik.TIP], s0 = Ayar.KOZ[Kozmetik.SAC], d0 = Ayar.dil; int tasma;
            Ayar.model = "oyuncak"; Ayar.antrenman = true; root.AnaMenu(); yield return Bekle(10);
            foreach (var dil in new[] { "tr", "en" })
            {
                Ayar.dil = dil; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_TIP); yield return Bekle(40);
                foreach (var tip in SPRINT_TIP)
                {
                    ui.KarakterDene(Kozmetik.TIP, tip); yield return Bekle(40); yield return Cek("dolap_" + dil + "_" + tip);
                    rap.AppendLine(ui.TasmaDenetimi("dolap_" + dil + "_" + tip, out tasma));
                }
                ui.KategoriGec(UiKok.KAR_SAC); yield return Bekle(60);
                foreach (var s in new[] { "s3_orgu", "s3_ikiz_topuz", "s3_dokulu" })
                {
                    ui.KarakterDene(Kozmetik.SAC, s); yield return Bekle(60); yield return Cek("dolap_" + dil + "_" + s);
                    rap.AppendLine(ui.TasmaDenetimi("dolap_" + dil + "_" + s, out tasma));
                }
                ui.KarakterDene(Kozmetik.SAC, null); ui.KarakterDene(Kozmetik.TIP, null); yield return Bekle(5);
            }
            // Her saç Dolap'ın kendi ışığında: yasin'e gösterilen kareler
            Ayar.dil = "tr"; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_SAC); yield return Bekle(40);
            foreach (var o in Kozmetik.Liste(Kozmetik.SAC))
            {
                if (o.aks == null || !o.aks.StartsWith("s3_")) continue;
                foreach (var tip in SPRINT_TIP) { ui.KarakterDene(Kozmetik.TIP, tip); ui.KarakterDene(Kozmetik.SAC, o.id); yield return Bekle(45); yield return Cek("goster_" + tip + "_" + o.id); }
            }
            ui.KarakterDene(Kozmetik.SAC, null); ui.KarakterDene(Kozmetik.TIP, null); yield return Bekle(5);
            Ayar.dil = d0; ui.Kirlet();
            VaryantTaban t = null;
            foreach (var tip in SPRINT_TIP)
            {
                Ayar.KOZ[Kozmetik.TIP] = tip; Ayar.KOZ[Kozmetik.SAC] = "kisa"; root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = false; yield return Bekle(60);
                yield return Cek("mac_" + tip); yield return Yakin("mac_yakin_" + tip, root.match.me, true);
                VaryantSatir("maç tip=" + tip, Ben(), PlayerView.ModelYolu("oyuncak", tip), "kisa", "klasik", ref t);
                botAcik = true; yield return Bekle(240); yield return Cek("mac_ralli_" + tip); yield return Bekle(120); yield return Cek("mac_ralli2_" + tip); botAcik = false;
                root.AnaMenu(); yield return Bekle(10);
            }
            Ayar.KOZ[Kozmetik.TIP] = t0; Ayar.KOZ[Kozmetik.SAC] = s0; Ayar.model = m0; root.GorunumDegisti();
        }
        static PlayerView.Gorunum SprintGor(string tip, string forma) { return new PlayerView.Gorunum { forma = Kit.Hex(forma), cerceve = Kit.Hex("#e9eef0"), tip = tip, sacModel = "kisa", aykModel = "klasik" }; }
        // Bir figür: baş önden üç çeyrek + arkadan; tam = bütün boy önden ve arkadan; yuz = kapalı göz, efor, gülme (göz kapağı yerinde mi).
        IEnumerator SprintFigur(string ad, Vector3 pos, PlayerView.Gorunum gor, bool tam, bool yuz)
        {
            var g = new GameObject("sprint_vitrin"); float t0 = Time.realtimeSinceStartup; var pv = PlayerView.Build(g.transform, "oyuncak", true, gor.forma, false, gor);
            float kur = (Time.realtimeSinceStartup - t0) * 1000; yield return null; pv.ShowStatic(pos, 0, 0); yield return null; yield return null;
            Vector3 bas; float r; if (!pv.YuzNokta(out bas, out r)) bas = pos + Vector3.up * 1.4f; int ucgen = 0;
            foreach (var rd in pv.GetComponentsInChildren<Renderer>()) { if (!rd.enabled) continue; var sm = rd as SkinnedMeshRenderer; var mf = rd.GetComponent<MeshFilter>(); var m = sm != null ? sm.sharedMesh : mf != null ? mf.sharedMesh : null; if (m != null) for (int i = 0; i < m.subMeshCount; i++) ucgen += (int)m.GetIndexCount(i) / 3; }
            rap.AppendLine(ad + " · " + pv.PrefabAdi + " · saç " + (pv.TipSac ?? gor.sacModel) + " · üçgen " + ucgen + " · kurulum " + kur.ToString("0") + " ms");
            if (tam)
            {
                yield return YakinNokta(ad + "_on", pos + Vector3.up * .82f, new Vector3(-.9f, .25f, 2.8f), 600, 840);
                yield return YakinNokta(ad + "_arka", pos + Vector3.up * .82f, new Vector3(.9f, .35f, -2.8f), 600, 840);
            }
            yield return YakinNokta(ad + "_bas", bas, new Vector3(-.62f, .18f, 1.25f), 480, 480);
            yield return YakinNokta(ad + "_bas_arka", bas, new Vector3(.8f, .22f, -1.2f), 480, 480);
            if (yuz) for (int i = 0; i < YUZ_HAL.Length; i++) { pv.YuzZorla(YUZ_HAL[i].x, YUZ_HAL[i].y, YUZ_HAL[i].z); yield return YakinNokta(ad + "_yuz_" + YUZ_AD[i], bas, new Vector3(0, .04f, 1.05f), 480, 480); }
            Destroy(g); yield return null;
        }
        // Klipler oyuncak.fbx'ten paylaşılır (_clips.json klipKaynak): figür gerçekten hareket ediyor mu, uzuv ya da saç gövdeye giriyor mu.
        IEnumerator SprintKlip(string tip, Vector3 pos)
        {
            var g = new GameObject("sprint_klip"); var gor = SprintGor(tip, "#3aa0ff"); var pv = PlayerView.Build(g.transform, "oyuncak", true, gor.forma, false, gor); yield return null;
            foreach (var k in SPRINT_KLIP)
            {
                if (!Match.CLIP_N.ContainsKey(k)) { rap.AppendLine("sprint klip yok: " + k); continue; }
                foreach (var u in new[] { .3f, .55f }) { pv.ShowPoz(pos, 0, k, u); yield return null; yield return YakinNokta("klip_" + tip + "_" + k + "_" + Mathf.RoundToInt(u * 100), pos + Vector3.up * .9f, new Vector3(1.6f, .35f, 3.0f), 480, 600); }
            }
            Destroy(g); yield return null;
        }
    }
}
