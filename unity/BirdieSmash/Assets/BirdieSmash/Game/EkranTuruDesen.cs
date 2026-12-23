// Forma desenleri (2026-12-22, `ekran/kisa-desen-*` dalı, `-bskip desen`): her desen Sprint'te önden, yandan, arkadan; dört beden, dört
// maskot; açık, koyu ve sarı forma; kol kalkık vuruş ve koşu pozu; Dolap karoları; maç kamerasından gerçek uzaklık. Rapora doku belleği ve çizim sayısı.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator DesenFigur(string ad, string mdl, string tip, string desen, string renk, string poz, float t, params string[] yon)
        {
            Vector3 pos = Kit.W(Court.MID, Court.NET + 3f, 0); var g = new GameObject("desen_vitrin");
            var gor = new PlayerView.Gorunum { forma = Kit.Hex(renk), cerceve = Kit.Hex("#e9eef0"), tip = tip, desen = desen }; var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex(renk), false, gor); yield return null;
            if (ad.StartsWith("u_")) pv.Uzak(true); if (poz == null) pv.ShowStatic(pos, 0, 0); else pv.ShowPoz(pos, 0, poz, t); yield return null; yield return null;
            float boy = mdl == "oyuncak" ? .92f : .95f;
            foreach (var y in yon)
            {
                Vector3 k = y == "on" ? new Vector3(.35f, .2f, 1.5f) : y == "yan" ? new Vector3(1.45f, .2f, .3f) : y == "arka" ? new Vector3(-.3f, .3f, -1.5f) : new Vector3(1.6f, .3f, 2.3f);
                yield return YakinNokta(ad + "_" + y, pos + Vector3.up * (y == "tam" ? .85f : boy), k, y == "tam" ? 420 : 400, y == "tam" ? 560 : 400);
            }
            int cizim = 0, ucgen = 0; string uyari = "";
            foreach (var r in g.GetComponentsInChildren<Renderer>()) if (r.enabled) { var sk = r as SkinnedMeshRenderer; var m = sk != null ? sk.sharedMesh : r.GetComponent<MeshFilter>() != null ? r.GetComponent<MeshFilter>().sharedMesh : null; cizim += Mathf.Max(r.sharedMaterials.Length, 1); if (m != null) for (int s = 0; s < Mathf.Min(m.subMeshCount, r.sharedMaterials.Length); s++) ucgen += (int)m.GetIndexCount(s) / 3; if (r.name.EndsWith("__forma") && desen != "duz" && (r.sharedMaterial == null || r.sharedMaterial.shader.name != "Birdie/Forma")) uyari = " · UYARI gölgelendirici " + (r.sharedMaterial != null ? r.sharedMaterial.shader.name : "yok"); }
            rap.AppendLine("desen " + ad + " · " + desen + " · çizim " + cizim + " · üçgen " + ucgen + uyari); Destroy(g); yield return null;
        }

        // Yasin 23 Aralık: "tüm boyutlardaki telefonlarda düzgün gözükmeli". Oyna'daki yakın figür ve Dolap karoları: küçük, orta, büyük telefon,
        // iPad ve gerçek telefon pikseli (1206 × 2622; kırmızı kazak onun ekran görüntüsündeki seçim).
        IEnumerator DesenEkranlar(UiKok ui)
        {
            string d0 = Ayar.GORUNUM["desen"], r0 = Ayar.gear.renk; int w0 = Screen.width, h0 = Screen.height; var p0 = Ayar.ilerleme; bool an0 = Ayar.antrenman; Ayar.antrenman = true; RekabetBasamak(1);   // ilk maç ekranı değil, rekabet sahnesi
            foreach (var g in new[] { new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(440, 956, 62, 34), new Vector4(1024, 1366, 24, 20), new Vector4(1206, 2622, 186, 102) })   // en, boy, güvenli alan üst, alt
            {
                var b = new Vector2Int((int)g.x, (int)g.y); yield return Boyut(b.x, b.y); Guvenli.test = true; Guvenli.ust = g.z; Guvenli.alt = g.w; Guvenli.sol = Guvenli.sag = 0; string bk = b.x + "x" + b.y;
                foreach (var q in b.x > 1200 ? new[] { "kazak|kirmizi", "v_kusak|mavi", "k_nefes|beyaz", "amblem|yesil" } : new[] { "kazak|kirmizi" })
                {
                    var a = q.Split('|'); Ayar.GORUNUM["desen"] = a[0]; Ayar.gear.renk = a[1]; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti(); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(60); yield return Cek("h_oyna_" + bk + "_" + a[0]);
                }
                ui.SekmeAc(Sekme.Soyunma); yield return Bekle(15); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(15); ui.DolapTam(true, false); yield return Bekle(25);
                foreach (var ud in FindObjectsByType<UIDocument>(FindObjectsSortMode.None)) if (ud.rootVisualElement != null) ud.rootVisualElement.Query<ScrollView>().ForEach(sv => sv.scrollOffset = new Vector2(sv.scrollOffset.x, 190));
                yield return Bekle(15); yield return Cek("h_dolap_" + bk); ui.DolapTam(false, false); yield return Bekle(5); root.AnaMenu(); yield return Bekle(5);
            }
            Guvenli.test = false; yield return Boyut(w0, h0); Ayar.ilerleme = p0; Ayar.antrenman = an0; Ayar.GORUNUM["desen"] = d0; Ayar.gear.renk = r0; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti(); ui.Kirlet(); yield return Bekle(10);
        }

        // yalnız deneme dalı: Dolap'ın iki düzeltmesi üç boyda; desenli formayla ralli, sade (#351) ve tam gövde, kort dolgusu (#342) açık ve kapalı, aynı donmuş karede
        IEnumerator DesenTuru()
        {
            var ui = root != null ? root.ui : null; yield return Cek("00_ilk_kare"); if (ui == null) yield break;
            string m0 = Ayar.model, d0 = Ayar.GORUNUM["desen"], r0 = Ayar.gear.renk; int t0 = Ayar.target, w0 = Screen.width, h0 = Screen.height; Ayar.model = "oyuncak"; Ayar.antrenman = true; Ayar.GORUNUM["desen"] = "kazak"; Ayar.gear.renk = "kirmizi"; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti();
            foreach (var g in new[] { new Vector4(320, 568, 20, 0), new Vector4(440, 956, 62, 34), new Vector4(1024, 1366, 24, 20) }) foreach (var dl in new[] { "tr", "en" })
            {
                yield return Boyut((int)g.x, (int)g.y); Guvenli.test = true; Guvenli.ust = g.z; Guvenli.alt = g.w; Guvenli.sol = Guvenli.sag = 0; string bk = (int)g.x + "x" + (int)g.y + "_" + dl; Ayar.dil = dl; ui.Kirlet();
                ui.SekmeAc(Sekme.Soyunma); yield return Bekle(15); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(15); ui.DolapTam(true, false); yield return Bekle(25);
                foreach (int kay in new[] { 190, 430 })
                {
                    foreach (var ud in FindObjectsByType<UIDocument>(FindObjectsSortMode.None)) if (ud.rootVisualElement != null) ud.rootVisualElement.Query<ScrollView>().ForEach(sv => sv.scrollOffset = new Vector2(sv.scrollOffset.x, kay));
                    yield return Bekle(12); yield return Cek("h_dolap_" + bk + "_" + kay); int n; rap.AppendLine(ui.TasmaDenetimi("h_dolap_" + bk + "_" + kay, out n));
                }
                ui.DolapTam(false, false); yield return Bekle(5); root.AnaMenu(); yield return Bekle(5);
            }
            Guvenli.test = false; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            yield return Boyut(804, 1748); Ayar.target = 21; float ts0 = Time.timeScale, dg0 = GameRoot.DOLGU; bool uz0 = GameRoot.UzakKapali;
            foreach (var q in new[] { "kazak|kirmizi|", "v_kusak|mavi|", "yan_serit|beyaz|", "omuz|siyah|", "gogus|kirmizi|kedi" })
            {
                var a = q.Split('|'); string ek = a[0] + (a[2] == "" ? "" : "_" + a[2]); Ayar.model = a[2] == "" ? "oyuncak" : a[2]; Ayar.GORUNUM["desen"] = a[0]; Ayar.gear.renk = a[1]; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti(); root.StartMatch(false, false, false); botAcik = true; yield return Bekle(70); Time.timeScale = 0;
                foreach (var h in new[] { "sade_isik", "tam_isik", "sade_isiksiz", "tam_isiksiz" })
                {
                    GameRoot.UzakKapali = h.StartsWith("tam"); GameRoot.DOLGU = h.EndsWith("isiksiz") ? 0 : dg0; yield return Bekle(4); int uc = 0; var l = new List<PlayerView>(); root.SahneOyunculari(l);
                    foreach (var pv in l) foreach (var r in pv.GetComponentsInChildren<SkinnedMeshRenderer>()) if (r.enabled && r.sharedMesh != null) for (int s = 0; s < Mathf.Min(r.sharedMesh.subMeshCount, r.sharedMaterials.Length); s++) uc += (int)r.sharedMesh.GetIndexCount(s) / 3;
                    rap.AppendLine("ralli " + ek + " " + h + " · iki oyuncu " + uc + " üçgen · " + (l.Count > 0 ? "ben uzakta " + l[0].Uzakta : ""));
                    yield return Cek("r_" + ek + "_" + h); yield return Yakin("y_" + ek + "_" + h, root.match.me, true); if (h.EndsWith("isik")) yield return Yakin("z_" + ek + "_" + h, root.match.op, false);
                }
                GameRoot.UzakKapali = uz0; GameRoot.DOLGU = dg0; Time.timeScale = ts0; botAcik = false; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); root.AnaMenu(); yield return Bekle(5);
            }
            yield return Boyut(w0, h0); Ayar.model = m0; Ayar.target = t0; Ayar.GORUNUM["desen"] = d0; Ayar.gear.renk = r0; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
