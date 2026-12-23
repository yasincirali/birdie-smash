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

        IEnumerator DesenTuru()
        {
            var ui = root != null ? root.ui : null; yield return Cek("00_ilk_kare"); if (ui == null) yield break; const string MAVI = "#4fb8ff";
            var gizli = new List<GameObject>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { gizli.Add(pv.gameObject); pv.gameObject.SetActive(false); }
            foreach (var d in Desen.SIRA)
            {
                yield return DesenFigur("a_" + d, "oyuncak", null, d, MAVI, null, 0, "on", "yan", "arka"); var tx = Desen.Doku(d);
                if (tx != null) rap.AppendLine("desen dokusu " + d + " · " + tx.width + "x" + tx.height + " " + tx.format + " mip " + tx.mipmapCount + " · " + (UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(tx) / 1024) + " KB (bu platform)");
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            int i = 0; string[] renk = { "#ff5a5a", "#f2f6f4", "#2a2f33", "#ffc94a", "#3f4fa8", "#d8ff5a" };
            foreach (var t in new[] { "kadin", "uzun", "guclu" }) foreach (var d in new[] { "v_kusak", "yan_serit", "k_nefes", "kazak" }) yield return DesenFigur("b_" + t + "_" + d, "oyuncak", t, d, renk[i++ % renk.Length], null, 0, "on", "arka");
            foreach (var m in new[] { "kedi", "hamambocegi", "robot", "tavsan" }) if (Ayar.ModelVar(m)) foreach (var d in new[] { "gogus", "v_kusak", "kazak" }) yield return DesenFigur("c_" + m + "_" + d, m, null, d, renk[i++ % renk.Length], null, 0, "on", "yan", "tam");
            foreach (var d in Desen.SIRA) if (d != "duz") foreach (var r in new[] { "#f2f6f4", "#2a2f33", "#ff5a5a" }) yield return DesenFigur("d_" + d + "_" + r.Substring(1), "oyuncak", null, d, r, null, 0, "on");
            string[] poz = { "smash", "clear", "run", "bh_over", "lunge", "rth" }; i = 0;
            foreach (var d in Desen.SIRA) if (d != "duz") { yield return DesenFigur("e_" + d + "_" + poz[i % 6], "oyuncak", i % 3 == 0 ? "guclu" : i % 3 == 1 ? null : "kadin", d, renk[i % 6], poz[i % 6], .45f, "tam", "arka"); i++; }
            // uzak model (#326): sade ağda desen ve sırt biyesi yerinde mi (üçgen sayısı raporda düşmeli)
            foreach (var t in new[] { null, "kadin", "uzun", "guclu" }) foreach (var d in new[] { "v_kusak", "kazak", "yan_serit" }) yield return DesenFigur("u_" + (t ?? "sprint") + "_" + d, "oyuncak", t, d, t == null ? MAVI : "#ff5a5a", null, 0, "on", "arka", "tam");
            foreach (var m in new[] { "kedi", "hamambocegi" }) if (Ayar.ModelVar(m)) yield return DesenFigur("u_" + m + "_v_kusak", m, null, "v_kusak", "#ff5a5a", null, 0, "on", "tam");
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            foreach (var o in gizli) if (o != null) o.SetActive(true);
            // Dolap karoları: mavi ve beyaz formada; sonra maç kamerası (kayıtlı seçim geri yazılır).
            string m0 = Ayar.model, d0 = Ayar.GORUNUM["desen"], r0 = Ayar.gear.renk; int t0 = Ayar.target; Ayar.model = "oyuncak"; root.ModelDegisti();
            foreach (var r in new[] { "mavi", "beyaz" })
            {
                Ayar.gear.renk = r; Ayar.GearHesap(); root.GorunumDegisti(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(20); ui.DolapTam(true, false); yield return Bekle(30); yield return Cek("f_dolap_" + r);
                foreach (var ud in FindObjectsByType<UIDocument>(FindObjectsSortMode.None)) if (ud.rootVisualElement != null) ud.rootVisualElement.Query<ScrollView>().ForEach(sv => sv.scrollOffset = new Vector2(sv.scrollOffset.x, 190));
                yield return Bekle(20); yield return Cek("f_dolap_" + r + "_asagi"); ui.DolapTam(false, false); yield return Bekle(5); root.AnaMenu(); yield return Bekle(10);
            }
            yield return DesenEkranlar(ui);
            Ayar.target = 21; var ol = gameObject.GetComponent<KareOlcum>(); if (ol == null) ol = gameObject.AddComponent<KareOlcum>();
            foreach (var q in new[] { "duz|mavi", "v_kusak|mavi", "omuz|kirmizi", "yan_serit|beyaz" })
            {
                var a = q.Split('|'); Ayar.GORUNUM["desen"] = a[0]; Ayar.gear.renk = a[1]; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti(); root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60);
                ol.Basla(); yield return Bekle(80); rap.AppendLine(ol.Bitir("ralli_" + a[0])); yield return Cek("g_mac_" + a[0]); yield return Bekle(25); yield return Cek("g_mac_" + a[0] + "_2"); botAcik = false;
            }
            Ayar.model = m0; Ayar.target = t0; Ayar.GORUNUM["desen"] = d0; Ayar.gear.renk = r0; Ayar.GearHesap(); root.GorunumDegisti(); root.ModelDegisti(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
