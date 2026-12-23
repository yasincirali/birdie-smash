// Ekran turu: akıcılık ölçümü (2026-12-22, yasin: "bir agent da uygulama menü ve oyun içi akıcılığı denetlesin, iyileştirmeleri
// yapsın"). `ekran/kisa-perf-*` dalı → `-bskip perf`. Tam turdaki PerfTuru'nun kısa ve ayrıntılı kardeşi; "akici ..." satırları.
//  1) Takılma: sayfanın İLK açılışında en uzun kare (kupa vitrini, kariyer, soyunma, arkadaş, günün maçı, diğer modlar) ve menü
//     kahramanı çizilirken en uzun kare. Yazılım GL'de kare zaten uzun: satır en uzun kareyi o ekranın ortancasıyla birlikte yazar.
//  2) Kar açıkken ve kapalıyken menü karesi.
//  3) Ralli çizim yükü: üçgen, köşe, çizim çağrısı, SetPass (ProfilerRecorder; GPU'dan bağımsız, telefonda da aynı sayılar) her şey
//     açıkken ve parçalar tek tek gizliyken: fark o parçanın payıdır (oyuncular, hakemler, hakem gölgesi, kort + tribün).
//  4) Maç sonu kare başı çöp: arayüz (Hud) açık/kapalı, oyuncular açık/kapalı → 13 KB/karenin kaynağı.
// Kare görüntüsü yok. Yalnız -bsekran ile çalışır, oyuncuda hiç kurulmaz.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Unity.Profiling;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static readonly string[] PF_AD = { "Triangles Count", "Vertices Count", "Draw Calls Count", "SetPass Calls Count" };
        static readonly string[] PF_TR = { "üçgen", "köşe", "çizim", "setpass" };
        ProfilerRecorder[] pfK;

        IEnumerator PfYuk(string ad, int kareN = 40)
        {
            yield return Bekle(4); var top = new long[PF_AD.Length]; var olc = gameObject.GetComponent<KareOlcum>(); olc.Basla();
            for (int i = 0; i < kareN; i++) { yield return null; for (int k = 0; k < pfK.Length; k++) if (pfK[k].Valid) top[k] += pfK[k].LastValue; }
            string sure = olc.Bitir(ad); int c = sure.IndexOf(" · p99/p50"); if (c > 0) sure = sure.Substring(0, c);
            string s = "akici yük " + ad; for (int k = 0; k < top.Length; k++) s += " · " + PF_TR[k] + " " + (pfK[k].Valid ? (top[k] / kareN).ToString() : "yok");
            rap.AppendLine(s + " · " + sure);
        }
        // Bir işin açtığı en uzun kare: iş aynı karede yapılır, sonraki 25 kare ölçülür.
        IEnumerator PfTakilma(string ad, System.Action ac, System.Action kapat)
        {
            yield return Bekle(20); float t0 = Time.realtimeSinceStartup; ac(); float senk = (Time.realtimeSinceStartup - t0) * 1000, en = 0; var l = new List<float>();
            float son = t0; for (int i = 0; i < 25; i++) { yield return null; float s = Time.realtimeSinceStartup; float d = (s - son) * 1000; son = s; l.Add(d); en = Mathf.Max(en, d); }
            l.Sort(); rap.AppendLine("akici takılma " + ad + " · çağrı " + senk.ToString("0.0") + " ms · en uzun kare " + en.ToString("0.0") + " ms · ortanca " + l[l.Count / 2].ToString("0.0") + " ms");
            if (kapat != null) kapat(); yield return Bekle(10);
        }
        int pfUzakN;
        // Deri ağı karede bir kez hesaplanır: aynı karede ağ değiştirip ikinci kez çizmek gövdeyi düşürür (r597, "does not match the expected
        // mesh data size"). Her hâl kendi karesinde çizilir, maç bu sırada durur (SabitDt). Oyunda ağ kare başında bir kez değişir.
        IEnumerator PfUzak(PlayerView pv)
        {
            SabitDt = 1e-6f; yield return null;
            var g = new GameObject("pf_kamera"); var c = g.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false; Vector3 hed = pv.transform.position + Vector3.up * .8f; c.transform.position = root.cam.transform.position; c.transform.LookAt(hed);
            c.fieldOfView = 2 * Mathf.Atan(1.15f / Vector3.Distance(c.transform.position, hed)) * Mathf.Rad2Deg; string ad = "akici_uzak" + (++pfUzakN) + (pv.hakem ? "_hakem" : pv.isMe ? "_ben" : "_rakip"); var px = new Color32[2][];
            var rt = RenderTexture.GetTemporary(800, 1040, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 4); var duz = RenderTexture.GetTemporary(800, 1040, 0, RenderTextureFormat.ARGB32);
            for (int k = 0; k < 2; k++)
            {
                GameRoot.UzakKapali = k == 0; yield return null; yield return new WaitForEndOfFrame(); if (pv.Uzakta != (k == 1)) rap.AppendLine("akici " + ad + " · ağ beklenen hâlde değil"); PfFigur(pv); c.targetTexture = rt; c.Render(); c.targetTexture = null; Graphics.Blit(rt, duz); var t = new Texture2D(800, 1040, TextureFormat.RGB24, false); var once = RenderTexture.active; RenderTexture.active = duz; t.ReadPixels(new Rect(0, 0, 800, 1040), 0, 0); RenderTexture.active = once; t.Apply();
                px[k] = t.GetPixels32(); File.WriteAllBytes(Path.Combine(dir, ad + (k == 0 ? "_tam" : "_sade") + ".png"), t.EncodeToPNG()); Destroy(t);
            }
            int deg = 0; for (int i = 0; i < px[0].Length; i++) if (Mathf.Max(Mathf.Abs(px[0][i].r - px[1][i].r), Mathf.Abs(px[0][i].g - px[1][i].g), Mathf.Abs(px[0][i].b - px[1][i].b)) > 24) deg++;
            rap.AppendLine("akici " + ad + " · fark > 24/255: %" + (100f * deg / px[0].Length).ToString("0.00") + " piksel"); GameRoot.UzakKapali = false; SabitDt = 0; RenderTexture.ReleaseTemporary(rt); RenderTexture.ReleaseTemporary(duz); Destroy(g);
        }
        // Sade ağ pozlarda da bozulmamalı (yasin 2026-12-19: ayak hareketi ve vuruş net okunmalı): eklem ağırlıkları kenar çökertmede
        // karışır, hata dik duran figürde değil hamle, sıçrama ve kaldırılan kolda çıkar. Her klip için üst sıra tam, alt sıra sade
        // ağ; silüet örtüşmesi (kesişim/birleşim) en kötü fazdan rapora yazılır. Kortun 700 m dışında, düz zeminde: arka plan karışmaz.
        static readonly string[] PF_POZ = { "serve", "serve_gec", "serve_bh", "smash", "jump", "kill", "net", "net_spin", "net_capraz", "bh_net", "lunge", "bh_lunge", "bh_kill", "run", "split", "chasse_r", "geri_r" };
        // Açık kamera iki tam kare çizer, sonra okunur: deri hesabı karenin kendi akışında yapılır. Elle Render(), ağın ya da pozun değiştiği
        // karede eski deriyi çizer ya da gövdeyi düşürür (r597, r613).
        IEnumerator PfCek(Camera c, RenderTexture rt, Texture2D kare)
        {
            c.targetTexture = rt; c.enabled = true; yield return new WaitForEndOfFrame(); yield return new WaitForEndOfFrame(); c.enabled = false;
            var once = RenderTexture.active; RenderTexture.active = rt; kare.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); kare.Apply(); RenderTexture.active = once; c.targetTexture = null;
        }
        IEnumerator PfUzakPoz(string tip)
        {
            const int N = 6, EN = 300, BOY = 380; var g = new GameObject("pf_poz"); var renk = Kit.Hex("#ff7a3a");
            var pv = PlayerView.Build(g.transform, "oyuncak", false, renk, false, new PlayerView.Gorunum { forma = renk, cerceve = Kit.Hex("#e9eef0"), tip = tip }); yield return null;
            Vector3 pos = new Vector3(700, 0, 0); var cg = new GameObject("pf_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false;
            c.cullingMask = ~(1 << 5); c.clearFlags = CameraClearFlags.SolidColor; Color32 zemin = new Color32(255, 0, 255, 255); c.backgroundColor = zemin; c.fieldOfView = 42; c.aspect = EN / (float)BOY;
            cg.transform.position = pos + new Vector3(1.5f, .8f, 3.2f); cg.transform.LookAt(pos + Vector3.up * 1.05f);
            var rt = new RenderTexture(EN, BOY, 24, RenderTextureFormat.ARGB32); var kare = new Texture2D(EN, BOY, TextureFormat.RGB24, false);
            foreach (var clip in PF_POZ)
            {
                adim = "poz " + tip + " " + clip;
                var serit = new Texture2D(EN * N, BOY * 2, TextureFormat.RGB24, false); float enKotu = 1, top = 0; int kotuFaz = 0;
                for (int i = 0; i < N; i++)
                {
                    float ph = (i + .5f) / N; Color32[] tam = null;
                    for (int k = 0; k < 2; k++)
                    {
                        pv.Uzak(k == 1); pv.ShowPoz(pos, 0, clip, ph); yield return PfCek(c, rt, kare);
                        var px = kare.GetPixels32(); serit.SetPixels32(i * EN, (1 - k) * BOY, EN, BOY, px);
                        if (k == 0) { tam = px; continue; }
                        int kes = 0, bir = 0;
                        for (int q = 0; q < px.Length; q++) { bool a = tam[q].g > 24 || tam[q].r < 230 || tam[q].b < 230, b = px[q].g > 24 || px[q].r < 230 || px[q].b < 230; if (a && b) kes++; if (a || b) bir++; }
                        float o = bir > 0 ? kes / (float)bir : 0; top += o; if (o < enKotu) { enKotu = o; kotuFaz = i; }
                    }
                }
                serit.Apply(); File.WriteAllBytes(Path.Combine(dir, "akici_poz_" + tip + "_" + clip + ".png"), serit.EncodeToPNG()); Destroy(serit);
                rap.AppendLine("akici poz " + tip + " " + clip + " · silüet örtüşmesi ortalama " + (top / N).ToString("0.000") + " · en kötü " + enKotu.ToString("0.000") + " (kare " + (kotuFaz + 1) + "/" + N + ")"); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());   // tur kesilirse sayılar kalsın
            }
            Destroy(kare); rt.Release(); Destroy(rt); Destroy(cg); Destroy(g);
        }
        // Sade ağ göz kapağını bozmamalı: her modelde tam ve sade hâl, göz kapalı; şekil anahtarı taşıyan ağ sayısı iki hâlde aynı kalmalı.
        void PfKapat(PlayerView pv) { pv.IfadeTemizle(); if (!pv.Ifade("kirp_sol", 1)) pv.YuzZorla(1, 0, 0); else pv.Ifade("kirp_sag", 1); }
        IEnumerator PfUzakGoz()
        {
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0); float olc0 = 0; var cg = new GameObject("pf_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false; c.cullingMask = ~(1 << 5); c.fieldOfView = 40; c.aspect = 1;
            var rt = new RenderTexture(400, 400, 24, RenderTextureFormat.ARGB32); var kare = new Texture2D(400, 400, TextureFormat.RGB24, false);
            foreach (var kv in new[] { "oyuncak|atlet", "oyuncak|kadin", "oyuncak|guclu", "oyuncak|uzun", "kedi|", "tavsan|", "hamambocegi|", "panda|", "robot|" })
            {
                var a = kv.Split('|'); if (a[0] != "oyuncak" && !Ayar.ModelVar(a[0])) continue; string ad = a[0] + (a[1] != "" ? "_" + a[1] : ""); adim = "goz " + ad;
                var g = new GameObject("pf_goz"); var pv = PlayerView.Build(g.transform, a[0], false, Kit.Hex("#3aa0ff"), false, new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = a[1] != "" ? a[1] : null }); yield return null;
                pv.ShowStatic(pos, 0, 0); yield return null; Vector3 yp, yon = new Vector3(.35f, .04f, .95f); float yr; if (!pv.YuzNokta(out yp, out yr)) { yp = pos + Vector3.up * 1.4f; yr = 0; }
                if (olc0 <= 0) olc0 = yr; if (olc0 > 0 && yr > 0) yon *= Mathf.Clamp(yr / olc0, .6f, 2.5f); string s = "akici goz " + ad;
                for (int k = 0; k < 2; k++)
                {
                    pv.Uzak(k == 1); PfKapat(pv); yield return null; int anahtar = 0, agN = 0, sade = 0;
                    foreach (var r in pv.GetComponentsInChildren<SkinnedMeshRenderer>(false)) { var m = r.sharedMesh; if (m == null) continue; if (m.blendShapeCount > 0) { agN++; anahtar += m.blendShapeCount; } if (m.name.Contains("_uzak")) sade++; }
                    s += (k == 0 ? " · tam: " : " · sade: ") + "anahtarlı ağ " + agN + " anahtar " + anahtar + " sade ağ " + sade; cg.transform.position = yp + yon; cg.transform.LookAt(yp); yield return PfCek(c, rt, kare); File.WriteAllBytes(Path.Combine(dir, "akici_goz_" + ad + (k == 0 ? "_tam" : "_sade") + ".png"), kare.EncodeToPNG());
                }
                rap.AppendLine(s); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Destroy(g); yield return null;
            }
            Destroy(cg); Destroy(kare); rt.Release(); Destroy(rt);
        }
        // Saç ve şapka sade gövdeyle uyuşmalı (#327 şapkayı saça oturtur): tam ve sade hâl yan yana, dört saç × dört şapka hâli, 3/4 önden ve arkadan.
        // Sade eşi olan bütün ürünler (şapka, sırt, kol, bel, ayakkabı) rakibin maçtaki boyunda, tam ve sade, önden ve arkadan (kisa-uzakurun). Rapora
        // belirgin değişen pikselin figüre oranı yazılır; büyük olanlara gözle bakılır.
        // Senin oyuncun maç kamerasından, tam ve sade, değişik anlarda (kisa-bensade): dört tip, ikisi giyinik.
        IEnumerator BenSadeTuru()
        {
            var koz0 = new Dictionary<string, string>(Ayar.KOZ); int t0 = Ayar.target; Ayar.antrenman = true; Ayar.target = 21; iz = null; temas = null; pfUzakN = 0;
            foreach (var h in new[] { "uzun|", "kedi|kep+top_tupu", "bocek|", "atlet|", "kadin|geriye", "guclu|noel_sapka+ayi_pelerin+kilim+pullu_kusak+paten", "kadin|kep+top_tupu+kurabiye+tutu+bulut_taban", "atlet|sombrero+fasulye+ag_kalkan+kazan+yayli" })
            {
                var p = h.Split('|'); Ayar.KOZ[Kozmetik.TIP] = p[0]; Ayar.KOZ[Kozmetik.SAC] = p[1] == "geriye" ? "geriye" : "sprint"; var u = p[1].Split('+'); Ayar.KOZ[Kozmetik.SAPKA] = u.Length > 1 ? u[0] : "yok"; Ayar.KOZ[Kozmetik.SIRT] = u.Length > 1 ? u[1] : "yok"; Ayar.KOZ[Kozmetik.KOL] = u.Length > 2 ? u[2] : "yok"; Ayar.KOZ[Kozmetik.BEL] = u.Length > 3 ? u[3] : "yok"; Ayar.KOZ[Kozmetik.AYAK] = u.Length > 4 ? u[4] : "yok";
                adim = "bensade " + h; root.ModelDegisti(); GameRoot.TurTohum = 4242; SabitDt = .05f; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(50); rap.AppendLine("bensade " + h);
                for (int k = 0; k < 6; k++)
                {
                    SabitDt = .05f; yield return Bekle(5 + k * 3); var pv = System.Array.Find(FindObjectsByType<PlayerView>(FindObjectsSortMode.None), q => q.isMe && q.transform.parent == root.transform); if (pv != null) yield return PfUzak(pv);
                }
                botAcik = false; SabitDt = 0; root.AnaMenu(); yield return Bekle(5); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            GameRoot.TurTohum = 0; Ayar.target = t0; Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value;
        }
        IEnumerator PfUzakUrun()
        {
            const int B = 320; Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0); var cg = new GameObject("pf_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false; c.cullingMask = ~(1 << 5); c.fieldOfView = 24; c.aspect = 1;
            var rt = new RenderTexture(B, B, 24, RenderTextureFormat.ARGB32); rt.antiAliasing = 4; var kare = new Texture2D(B, B, TextureFormat.RGB24, false); int sayfa = 0, sade = 0, hep = 0; double t0 = 0, t1 = 0; Texture2D serit = null; int yer = 0; string adlar = "";
            foreach (var mdl in new[] { "oyuncak", "kedi" }) foreach (var kat in mdl == "kedi" ? new[] { Kozmetik.SAPKA } : new[] { Kozmetik.SAPKA, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK }) foreach (var o in Kozmetik.Liste(kat))
            {
                var kal = SirtAg.Oku(o.id); if (kal == null || kal.uzak == null) continue; adim = "uzak ürün " + mdl + " " + o.id; hep++;
                if (serit == null) { serit = new Texture2D(B * 12, B * 2, TextureFormat.RGB24, false); yer = 0; adlar = ""; }
                var go = new GameObject("pf_urun"); var gg = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = "atlet", sacModel = "sprint" }; HzTak(gg, kat, o.id); var pv = PlayerView.Build(go.transform, mdl, false, gg.forma, false, gg); yield return null; pv.ShowStatic(pos, 0, 0); yield return null; yield return null;
                var px = new Color32[4][]; long u0 = HzFigur(pv), u1 = 0;
                for (int k = 0; k < 2; k++)
                {
                    pv.Uzak(k == 1); if (k == 1) u1 = HzFigur(pv); yield return null;
                    for (int a = 0; a < 2; a++) { cg.transform.position = pos + (a == 0 ? new Vector3(1.6f, 2.2f, 4.6f) : new Vector3(-1.6f, 2.2f, -4.6f)); cg.transform.LookAt(pos + Vector3.up * .95f); yield return PfCek(c, rt, kare); px[k * 2 + a] = kare.GetPixels32(); serit.SetPixels32((yer * 2 + a) * B, (1 - k) * B, B, B, px[k * 2 + a]); }
                }
                string s = ""; for (int a = 0; a < 2; a++) { int f = 0; for (int i = 0; i < px[a].Length; i++) { var p = px[a][i]; var q = px[2 + a][i]; if (Mathf.Max(Mathf.Abs(p.r - q.r), Mathf.Max(Mathf.Abs(p.g - q.g), Mathf.Abs(p.b - q.b))) > 40) f++; } s += " " + (a == 0 ? "ön" : "arka") + " " + f; }
                bool tak = pv.GetComponentsInChildren<Renderer>(false).Length > 0 && System.Linq.Enumerable.Any(pv.GetComponentsInChildren<Renderer>(false), r => { var sm = r as SkinnedMeshRenderer; var mf = r.GetComponent<MeshFilter>(); var m = sm != null ? sm.sharedMesh : mf != null ? mf.sharedMesh : null; return m != null && m.name.EndsWith("|uzak"); }); if (tak) sade++;
                rap.AppendLine("uzakurun " + mdl + " " + kat + "." + o.id + " · figür " + u0 + " → " + u1 + " · ürün " + kal.ucgen.Length / 3 + " → " + kal.uzak.Length / 3 + " · sade " + tak + " · değişen piksel" + s); t0 += kal.ucgen.Length / 3; t1 += kal.uzak.Length / 3; adlar += " " + o.id;
                Destroy(go); yield return null; if (++yer == 6) { serit.Apply(); File.WriteAllBytes(Path.Combine(dir, "uzakurun_" + (++sayfa).ToString("00") + ".png"), serit.EncodeToPNG()); rap.AppendLine("uzakurun sayfa " + sayfa + adlar); Destroy(serit); serit = null; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); yield return Resources.UnloadUnusedAssets(); }
            }
            if (serit != null) { serit.Apply(); File.WriteAllBytes(Path.Combine(dir, "uzakurun_" + (++sayfa).ToString("00") + ".png"), serit.EncodeToPNG()); rap.AppendLine("uzakurun sayfa " + sayfa + adlar); }
            rap.AppendLine("uzakurun bitti · " + sade + "/" + hep + " ürün sade · ürün üçgeni " + t0 + " → " + t1); Destroy(cg); Destroy(kare); rt.Release(); Destroy(rt);
        }
        IEnumerator PfUzakSapka()
        {
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0); var cg = new GameObject("pf_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false; c.cullingMask = ~(1 << 5); c.fieldOfView = 34; c.aspect = 1;
            var rt = new RenderTexture(300, 300, 24, RenderTextureFormat.ARGB32); var kare = new Texture2D(300, 300, TextureFormat.RGB24, false); var sac = new[] { "sprint", "geriye", "afro", "orgu", "kut_bob" }; var sapka = new[] { "yok", "kep", "tac", "fes", "ayi" };
            foreach (var tip in new[] { "atlet", "kadin", "guclu" }) foreach (var sc in sac)
                {
                    if (Kozmetik.Bul(Kozmetik.SAC, sc) == null) { rap.AppendLine("akici sapka · saç yok: " + sc); continue; }
                    adim = "sapka " + tip + " " + sc; var serit = new Texture2D(300 * sapka.Length * 2, 600, TextureFormat.RGB24, false); int saded = 0;
                    for (int h = 0; h < sapka.Length; h++)
                    {
                        var g = new GameObject("pf_sapka"); var pv = PlayerView.Build(g.transform, "oyuncak", false, Kit.Hex("#3aa0ff"), false, new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, sacModel = sc, sapka = sapka[h] }); yield return null;
                        pv.ShowStatic(pos, 0, 0); yield return null; Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr)) yp = pos + Vector3.up * 1.4f; yp += Vector3.up * .12f;
                        for (int k = 0; k < 2; k++)
                        {
                            pv.Uzak(k == 1); if (k == 1) foreach (var f in pv.GetComponentsInChildren<MeshFilter>(false)) if (f.sharedMesh != null && f.sharedMesh.name.EndsWith("_uzak")) saded++;
                            for (int a = 0; a < 2; a++) { cg.transform.position = yp + (a == 0 ? new Vector3(.75f, .2f, 1.6f) : new Vector3(-.75f, .3f, -1.6f)); cg.transform.LookAt(yp); yield return PfCek(c, rt, kare); serit.SetPixels32((h * 2 + a) * 300, (1 - k) * 300, 300, 300, kare.GetPixels32()); }
                        }
                        Destroy(g); yield return null;
                    }
                    serit.Apply(); File.WriteAllBytes(Path.Combine(dir, "akici_sapka_" + tip + "_" + sc + ".png"), serit.EncodeToPNG()); Destroy(serit); rap.AppendLine("akici sapka " + tip + " " + sc + " · sade dolap saçı " + saded + "/" + sapka.Length);
                }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Destroy(cg); Destroy(kare); rt.Release(); Destroy(rt);
        }
        // Bütün dolap saçları tam ve sade, iki bedende önden ve arkadan: sade saçın altından ten görünmesin (r656: örgünün tepesinde leke). Rapora
        // iki hâl arasında belirgin değişen pikselin yüzdesi yazılır.
        IEnumerator PfUzakSac()
        {
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0); var cg = new GameObject("pf_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false; c.cullingMask = ~(1 << 5); c.fieldOfView = 34; c.aspect = 1;
            const int B = 200; var rt = new RenderTexture(B, B, 24, RenderTextureFormat.ARGB32); var kare = new Texture2D(B, B, TextureFormat.RGB24, false); var tip = new[] { "atlet", "uzun" }; Vector3[] yon = { new Vector3(-.75f, .3f, 1.6f), new Vector3(-.75f, .9f, -1.5f), new Vector3(.75f, .3f, -1.6f) };
            foreach (var o in Kozmetik.Liste(Kozmetik.SAC))
            {
                if (o.aks == null) continue; adim = "sac " + o.id; var serit = new Texture2D(B * 6, B * 2, TextureFormat.RGB24, false); string s = "";
                for (int h = 0; h < 2; h++)
                {
                    var g = new GameObject("pf_sac"); var pv = PlayerView.Build(g.transform, "oyuncak", false, Kit.Hex("#3aa0ff"), false, new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip[h], sacModel = o.id }); yield return null;
                    pv.ShowStatic(pos, 0, 0); yield return null; Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr)) yp = pos + Vector3.up * 1.4f; yp += Vector3.up * .05f; var tam = new Color32[3][];
                    for (int k = 0; k < 2; k++)
                    {
                        pv.Uzak(k == 1);
                        for (int a = 0; a < 3; a++)
                        {
                            cg.transform.position = yp + yon[a]; cg.transform.LookAt(yp); yield return PfCek(c, rt, kare); var px = kare.GetPixels32(); serit.SetPixels32((h * 3 + a) * B, (1 - k) * B, B, B, px); if (k == 0) { tam[a] = px; continue; }
                            int f = 0; for (int i = 0; i < px.Length; i++) if (Mathf.Max(Mathf.Abs(px[i].r - tam[a][i].r), Mathf.Abs(px[i].g - tam[a][i].g), Mathf.Abs(px[i].b - tam[a][i].b)) > 40) f++; s += " " + (100f * f / px.Length).ToString("0.0");
                        }
                    }
                    Destroy(g); yield return null;
                }
                serit.Apply(); File.WriteAllBytes(Path.Combine(dir, "akici_sac_" + o.id + ".png"), serit.EncodeToPNG()); Destroy(serit); rap.AppendLine("akici sac " + o.id + " · fark > 40/255 yüzde:" + s);
            }
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Destroy(cg); Destroy(kare); rt.Release(); Destroy(rt);
        }
        // Raket değince ezilen saç (SacEz) ile sade model geçişi birlikte: ezikken geçilir, bırakılınca doğru ağ takılı kalmalı (sade hâlde sade,
        // tam hâlde tam). Solda tam ezik, sağda sade ezik.
        IEnumerator PfUzakEz()
        {
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0); var cg = new GameObject("pf_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false; c.cullingMask = ~(1 << 5); c.fieldOfView = 34; c.aspect = 1;
            const int B = 300; var rt = new RenderTexture(B, B, 24, RenderTextureFormat.ARGB32); var kare = new Texture2D(B, B, TextureFormat.RGB24, false); var saclar = new[] { "afro", "anime", "cp_disko" }; var serit = new Texture2D(B * 2, B * saclar.Length, TextureFormat.RGB24, false);
            for (int h = 0; h < saclar.Length; h++)
            {
                adim = "ezik saç " + saclar[h]; var g = new GameObject("pf_ez"); var pv = PlayerView.Build(g.transform, "oyuncak", false, Kit.Hex("#3aa0ff"), false, new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = "atlet", sacModel = saclar[h] }); yield return null;
                string klip = null; float faz = 0, en = 0; foreach (var k in new[] { "smash", "jump", "bh_arka", "kill", "serve" }) for (int i = 0; i < 40; i++) { pv.ShowPoz(pos, 0, k, i / 40f); if (pv.TaniEz > en) { en = pv.TaniEz; klip = k; faz = i / 40f; } }
                if (klip == null) { rap.AppendLine("akici ezik " + saclar[h] + " · değen kare yok"); Destroy(g); yield return null; continue; }
                pv.ShowPoz(pos, 0, "idle", .1f); MeshFilter f = null; foreach (var m in pv.GetComponentsInChildren<MeshFilter>(true)) if (m.name == "sac") f = m; System.Func<string> ag = () => f == null || f.sharedMesh == null ? "yok" : f.sharedMesh.name + ":" + (f.sharedMesh.triangles.Length / 3); string s = "bırakık " + ag();
                pv.ShowPoz(pos, 0, klip, faz); Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr)) yp = pos + Vector3.up * 1.4f; cg.transform.position = yp + new Vector3(-.95f, .55f, 1.5f); cg.transform.LookAt(yp + Vector3.up * .08f); s += " · ezik " + ag(); yield return PfCek(c, rt, kare); serit.SetPixels32(0, (saclar.Length - 1 - h) * B, B, B, kare.GetPixels32());
                pv.Uzak(true); pv.ShowPoz(pos, 0, klip, faz + .002f); s += " · sadeye geç " + ag() + " ez " + pv.TaniEz.ToString("0.00"); yield return PfCek(c, rt, kare); serit.SetPixels32(B, (saclar.Length - 1 - h) * B, B, B, kare.GetPixels32());
                pv.ShowPoz(pos, 0, "idle", .1f); s += " · bırak " + ag(); pv.ShowPoz(pos, 0, klip, faz); pv.Uzak(false); s += " · tama geç " + ag(); pv.ShowPoz(pos, 0, klip, faz + .002f); s += " · ezik " + ag(); pv.ShowPoz(pos, 0, "idle", .1f); s += " · bırak " + ag();
                rap.AppendLine("akici ezik " + saclar[h] + " " + klip + " " + faz.ToString("0.00") + " en çok " + en.ToString("0.00") + " · " + s); Destroy(g); yield return null;
            }
            serit.Apply(); File.WriteAllBytes(Path.Combine(dir, "akici_ezik.png"), serit.EncodeToPNG()); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Destroy(serit); Destroy(cg); Destroy(kare); rt.Release(); Destroy(rt);
        }
        // Yüz mimikleri (#333) sade gövdeyle de aynı: iki Sprint, beş ifade, tam üstte sade altta.
        static readonly string[][] PF_IFADE = { new[] { "kas_kalk_sol", "kas_kalk_sag" }, new[] { "kas_uzgun" }, new[] { "yanak_sis" }, new[] { "kirp_sol", "kirp_sag" }, new[] { "agiz_ac", "kas_cat" } };
        IEnumerator PfUzakMimik()
        {
            Vector3 pos = Kit.W(-1.6f, Court.NET + 3.5f, 0); var cg = new GameObject("pf_kamera"); var c = cg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false; c.cullingMask = ~(1 << 5); c.fieldOfView = 34; c.aspect = 1;
            const int B = 300; var rt = new RenderTexture(B, B, 24, RenderTextureFormat.ARGB32); var kare = new Texture2D(B, B, TextureFormat.RGB24, false); var serit = new Texture2D(B * PF_IFADE.Length * 2, B * 2, TextureFormat.RGB24, false); var tip = new[] { "atlet", "kadin" };
            for (int h = 0; h < 2; h++)
            {
                adim = "mimik " + tip[h]; var g = new GameObject("pf_mimik"); var pv = PlayerView.Build(g.transform, "oyuncak", false, Kit.Hex("#3aa0ff"), false, new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip[h] }); yield return null;
                pv.ShowStatic(pos, 0, 0); yield return null; Vector3 yp; float yr; if (!pv.YuzNokta(out yp, out yr)) yp = pos + Vector3.up * 1.4f; cg.transform.position = yp + new Vector3(-.45f, .05f, 1.15f); cg.transform.LookAt(yp); string s = "";
                for (int i = 0; i < PF_IFADE.Length; i++)
                {
                    Color32[] tam = null;
                    for (int k = 0; k < 2; k++)
                    {
                        pv.Uzak(k == 1); pv.IfadeTemizle(); bool ok = true; foreach (var a in PF_IFADE[i]) ok &= pv.Ifade(a, 1); if (!ok) s += " (ifade yok)"; yield return PfCek(c, rt, kare); var px = kare.GetPixels32(); serit.SetPixels32((h * PF_IFADE.Length + i) * B, (1 - k) * B, B, B, px); if (k == 0) { tam = px; continue; }
                        int f = 0; for (int q = 0; q < px.Length; q++) if (Mathf.Max(Mathf.Abs(px[q].r - tam[q].r), Mathf.Abs(px[q].g - tam[q].g), Mathf.Abs(px[q].b - tam[q].b)) > 24) f++; s += " · " + string.Join("+", PF_IFADE[i]) + " %" + (100f * f / px.Length).ToString("0.00");
                    }
                }
                rap.AppendLine("akici mimik " + tip[h] + " tam/sade fark > 24/255" + s); Destroy(g); yield return null;
            }
            serit.Apply(); File.WriteAllBytes(Path.Combine(dir, "akici_mimik.png"), serit.EncodeToPNG()); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); Destroy(serit); Destroy(cg); Destroy(kare); rt.Release(); Destroy(rt);
        }
        // Uzak model kısa turu (`ekran/kisa-uzak-*` → `-bskip uzak`): perf turunun tamamı 50 dakika sürüyor, burada yalnız sade ağ var. Aynı
        // rallide sade ağ kapalı ve açık yük, aynı karede iki hâl yakından, sonra iki Sprint'te poz şeritleri.
        IEnumerator UzakTuru()
        {
            if (gameObject.GetComponent<KareOlcum>() == null) gameObject.AddComponent<KareOlcum>();
            pfK = new ProfilerRecorder[PF_AD.Length]; for (int i = 0; i < pfK.Length; i++) try { pfK[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, PF_AD[i]); } catch (System.Exception) { }
            int t0 = Ayar.target; bool a0 = Ayar.antrenman; iz = null; temas = null; botAcik = false; Ayar.antrenman = true;
            rap.AppendLine("=== uzak model turu (süreler GÖRELİ: yazılım GL) · " + Screen.width + "x" + Screen.height + " · " + Kalite.Tani);
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            Ayar.target = 21; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60);
            for (int k = 0; k < 2; k++) { GameRoot.UzakKapali = true; yield return PfYuk("ralli_tam_" + (k + 1), 30); GameRoot.UzakKapali = false; yield return PfYuk("ralli_sade_" + (k + 1), 30); }
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.transform.parent == root.transform) { rap.AppendLine("akici " + (pv.hakem ? "hakem" : pv.isMe ? "ben" : "rakip") + " sade " + pv.Uzakta); if (!pv.isMe) yield return PfUzak(pv); }
            yield return Cek("akici_mac_sade"); GameRoot.UzakKapali = true; yield return null; yield return Cek("akici_mac_tam"); GameRoot.UzakKapali = false;
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); botAcik = false; Ayar.target = t0; Ayar.antrenman = a0; root.AnaMenu(); yield return Bekle(5);   // pozlar menüde: ana kamera sahneyi çizmez, tur hızlanır
            yield return PfUzakEz();
            yield return PfUzakMimik();
            yield return PfUzakSac();
            yield return PfUzakSapka();
            yield return PfUzakGoz();
            foreach (var tp in new[] { "atlet", "kadin" }) yield return PfUzakPoz(tp);
            foreach (var k in pfK) if (k.Valid) k.Dispose();
        }
        int pfHakemN;
        void PfHakem(PlayerView pv)
        {
            var g = new GameObject("pf_kamera"); var c = g.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.enabled = false; c.fieldOfView = 12;
            c.transform.position = root.cam.transform.position; c.transform.LookAt(pv.transform.position + Vector3.up * .7f);
            var rt = RenderTexture.GetTemporary(480, 640, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 4); var duz = RenderTexture.GetTemporary(480, 640, 0, RenderTextureFormat.ARGB32);
            var lamba = new List<Light>(); foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.name == "lamba") lamba.Add(l);
            var px = new Color32[2][]; string ad = "akici_hakem" + (++pfHakemN);
            for (int k = 0; k < 2; k++)
            {
                var m0 = new int[lamba.Count]; for (int i = 0; i < lamba.Count; i++) { m0[i] = lamba[i].cullingMask; if (k == 0) lamba[i].cullingMask = ~0; }
                c.targetTexture = rt; c.Render(); c.targetTexture = null; for (int i = 0; i < lamba.Count; i++) lamba[i].cullingMask = m0[i];
                Graphics.Blit(rt, duz); var t = new Texture2D(480, 640, TextureFormat.RGB24, false); var once = RenderTexture.active; RenderTexture.active = duz; t.ReadPixels(new Rect(0, 0, 480, 640), 0, 0); RenderTexture.active = once; t.Apply();
                px[k] = t.GetPixels32(); File.WriteAllBytes(Path.Combine(dir, ad + (k == 0 ? "_lambali" : "_lambasiz") + ".png"), t.EncodeToPNG()); Destroy(t);
            }
            int deg = 0, en = 0; for (int i = 0; i < px[0].Length; i++) { int d = Mathf.Max(Mathf.Abs(px[0][i].r - px[1][i].r), Mathf.Abs(px[0][i].g - px[1][i].g), Mathf.Abs(px[0][i].b - px[1][i].b)); if (d > 6) deg++; en = Mathf.Max(en, d); }
            rap.AppendLine("akici " + ad + " · lambasız fark: %" + (100f * deg / px[0].Length).ToString("0.00") + " piksel > 6/255 · en çok " + en + "/255"); RenderTexture.ReleaseTemporary(rt); RenderTexture.ReleaseTemporary(duz); Destroy(g);
        }
        void PfFigur(PlayerView pv)
        {
            long uc = 0; int ag = 0; float y0 = float.MaxValue, y1 = float.MinValue; var kam = root.cam;
            foreach (var r in pv.GetComponentsInChildren<Renderer>(false))
            {
                var sm = r as SkinnedMeshRenderer; var mf = sm == null ? r.GetComponent<MeshFilter>() : null; var m = sm != null ? sm.sharedMesh : mf != null ? mf.sharedMesh : null;
                if (!r.enabled || m == null) continue; ag++; int gecis = Mathf.Max(m.subMeshCount, r.sharedMaterials.Length);
                for (int i = 0; i < gecis; i++) uc += (long)m.GetIndexCount(Mathf.Min(i, m.subMeshCount - 1)) / 3;   // fazla malzeme son alt ağı yeniden çizer (forma baskısı)
                if (sm == null) continue; var b = r.bounds;
                for (int k = 0; k < 8; k++) { var v = kam.WorldToScreenPoint(b.center + Vector3.Scale(b.extents, new Vector3((k & 1) * 2 - 1, (k & 2) - 1, (k & 4) / 2 - 1))); if (v.z <= 0) continue; y0 = Mathf.Min(y0, v.y); y1 = Mathf.Max(y1, v.y); }
            }
            float boy = y1 > y0 ? (y1 - y0) / Screen.height : 0;
            rap.AppendLine("akici figür " + (pv.hakem ? "hakem" : pv.isMe ? "ben" : "rakip") + " · üçgen " + uc + " · ağ " + ag + " · ekran boyu %" + (boy * 100).ToString("0.0") + " (2556 piksellik telefonda ≈" + (boy * 2556).ToString("0") + " px)");
        }
        static IEnumerator PfSure(float sn) { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < sn) yield return null; }

        IEnumerator AkiciTuru()
        {
            var ui = root.ui; var hud = root.HudKatman; var ol = gameObject.GetComponent<KareOlcum>(); if (ol == null) ol = gameObject.AddComponent<KareOlcum>();
            pfK = new ProfilerRecorder[PF_AD.Length]; for (int i = 0; i < pfK.Length; i++) try { pfK[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, PF_AD[i]); } catch (System.Exception) { }
            string m0 = Ayar.model; int t0 = Ayar.target; bool a0 = Ayar.antrenman; iz = null; temas = null; botAcik = false; Ayar.antrenman = true;
            rap.AppendLine("=== akıcılık turu (süreler GÖRELİ: yazılım GL; üçgen/çizim/çöp sayıları cihazla aynı) · " + Screen.width + "x" + Screen.height + " · " + Kalite.Tani);
            for (int i = 0; i < 900 && hud.PerdeVar; i++) yield return null;
            root.AnaMenu(); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna);

            // Menü durgun: kahraman ilk kez çizilir, görseller arka planda yüklenir (oyuncu Oyna'da 12 sn durdu).
            ol.Basla(); yield return PfSure(12); rap.AppendLine(ol.Bitir("menu_ilk_12sn"));
            yield return PfTakilma("diger_modlar", ui.DigerModlarAc, ui.Geri);
            yield return PfTakilma("gunun_maci", ui.GunlukAc, ui.Geri);
            yield return PfTakilma("arkadas", ui.ArkadasAc, ui.Geri);
            yield return PfTakilma("kariyer", () => ui.SekmeAc(Sekme.Kariyer), null);
            yield return PfTakilma("kupa_vitrini", ui.KupaVitrinAc, ui.Geri);
            yield return PfTakilma("profil", () => ui.SekmeAc(Sekme.Profil), null);
            yield return PfTakilma("soyunma", () => ui.SekmeAc(Sekme.Soyunma), null);
            yield return PfTakilma("oyna_donus", () => ui.SekmeAc(Sekme.Oyna), null);
            // Menü kahramanı: bantlı sayfa açık durur, menü durgunlaşınca (1,5 sn) çizilir; en uzun kare çizimin bedelidir.
            Kahraman.Bosalt(); ui.GunlukAc(); yield return Bekle(20); ol.Basla();
            { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 15 && Kahraman.BenimHazir(Kahraman.Poz.Smac) == null) yield return null; yield return Bekle(5); }
            rap.AppendLine(ol.Bitir("menu_kahraman_cizim")); rap.AppendLine("akici kahraman hazır " + (Kahraman.BenimHazir(Kahraman.Poz.Smac) != null) + " · kadraj " + Kahraman.SonKadraj);
            yield return Bekle(20); yield return Cek("akici_kahraman"); ui.Geri(); yield return Bekle(20);
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(30);   // kar yalnız Oyna'da görünür (öteki sayfaların zemini opak)
            ol.Basla(); yield return Bekle(150); rap.AppendLine(ol.Bitir("menu_oyna_karsiz"));
            ui.KarDene(true); yield return Bekle(20); yield return Cek("akici_kar_1"); yield return Bekle(20); yield return Cek("akici_kar_2");
            ol.Basla(); yield return Bekle(150); rap.AppendLine(ol.Bitir("menu_oyna_kar")); ui.KarDene(false);

            // Ralli yükü
            Ayar.target = 21; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60);
            var oy = new List<GameObject>(); var hk = new List<GameObject>(); GameObject kort = null;
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.transform.parent == root.transform) (pv.hakem ? hk : oy).Add(pv.gameObject);
            foreach (Transform t in root.transform) if (t.name.StartsWith("kort_") && t.gameObject.activeInHierarchy) kort = t.gameObject;
            System.Action<List<GameObject>, bool> goster = (l, ac) => { foreach (var g in l) if (g != null) foreach (var r in g.GetComponentsInChildren<Renderer>(true)) r.forceRenderingOff = !ac; };
            yield return PfYuk("ralli_hepsi", 120);
            goster(oy, false); yield return PfYuk("ralli_oyuncusuz"); goster(oy, true);
            goster(hk, false); yield return PfYuk("ralli_hakemsiz"); goster(hk, true);
            var golge = new List<KeyValuePair<Renderer, UnityEngine.Rendering.ShadowCastingMode>>();
            foreach (var g in hk) foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { golge.Add(new KeyValuePair<Renderer, UnityEngine.Rendering.ShadowCastingMode>(r, r.shadowCastingMode)); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            yield return PfYuk("ralli_hakem_golgesiz"); foreach (var k in golge) k.Key.shadowCastingMode = k.Value;
            if (kort != null) { var l = new List<GameObject> { kort }; goster(l, false); yield return PfYuk("ralli_kortsuz"); goster(l, true); }
            { int z0 = SonIslem.Zorla; SonIslem.Zorla = 0; yield return PfYuk("ralli_sonislemsiz"); SonIslem.Zorla = z0; }
            { int p0 = QualitySettings.pixelLightCount; QualitySettings.pixelLightCount = 1; yield return PfYuk("ralli_tek_piksel_isik"); QualitySettings.pixelLightCount = p0; }
            // Hakem lambasız: aynı karede eski (lamba maskesi hepsi) ve yeni hâl yakından çekilir, fark rapora yazılır.
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.hakem && pv.transform.parent == root.transform) PfHakem(pv);
            // Uzak model (Game/UzakAg.cs): aynı karede tam ve sade ağ, maç kamerasının yerinden yakınlaştırılmış; üçgen ve piksel farkı.
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.isMe && pv.transform.parent == root.transform) yield return PfUzak(pv);
            // Uzak figür için sade ağ (LOD) gerekli mi: figürün kendi üçgeni ve ekrandaki boyu (piksel başına üçgen).
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.transform.parent == root.transform) PfFigur(pv);
            // Beden tipleri (anatomi ve saç işi üçgeni ~15 binden ~36 bine çıkarıyor): sen her tiple, aynı maç, aynı ölçüm.
            var koz0 = new Dictionary<string, string>(Ayar.KOZ);
            foreach (var o in Kozmetik.Liste(Kozmetik.TIP))
            {
                Ayar.model = "oyuncak"; Ayar.KOZ[Kozmetik.TIP] = o.id; root.ModelDegisti(); root.StartMatch(false, false, false); botAcik = true; yield return Bekle(40);
                foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.isMe && pv.transform.parent == root.transform) PfFigur(pv);
                yield return PfYuk("ralli_tip_" + o.id, 60);
            }
            // En ağır saç (yenilenen dolap saçları 4–9 bin üçgen): üstteki tiple birlikte, rakip değişmez.
            foreach (var sid in new[] { "geriye", "ruzgar", "orgu" }) if (Kozmetik.Bul(Kozmetik.SAC, sid) != null)
                {
                    Ayar.KOZ[Kozmetik.TIP] = Kozmetik.Varsayilan(Kozmetik.TIP); Ayar.KOZ[Kozmetik.SAC] = sid; root.ModelDegisti(); root.StartMatch(false, false, false); botAcik = true; yield return Bekle(40);
                    foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.isMe && pv.transform.parent == root.transform) PfFigur(pv);
                    yield return PfYuk("ralli_sac_" + sid, 60); break;
                }
            Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value; Ayar.model = m0; root.ModelDegisti();
            // Anlık tekrar (yayın kameraları, #322): yakın uç (dolu tribün) yalnız tekrarda açılır; tekrarın yükü, aynı çekimde uç açık ve kapalı.
            GameRoot.TekrarZorla = true; root.StartMatch(false, false, false); botAcik = true; rap.AppendLine("akici rallide yakın uç açık " + CourtView.YakinUcAcik);
            { float t1 = Time.realtimeSinceStartup; while (!root.TekrarAktif && Time.realtimeSinceStartup - t1 < 240) { if (root.match != null && root.match.sc[1] > 5) root.match.sc[1] = 0; yield return null; } }
            if (!root.TekrarAktif) rap.AppendLine("akici tekrar: 240 sn'de tetiklenmedi");
            else
            {
                SabitDt = 1f / 240; yield return PfYuk("tekrar", 15); string once = root.TekrarTani; CourtView.YakinUc(false); yield return PfYuk("tekrar_yakin_ucsuz", 15);
                rap.AppendLine("akici tekrar · " + once + " → " + root.TekrarTani + " · sürüyor " + root.TekrarAktif); if (root.TekrarAktif) CourtView.YakinUc(true); SabitDt = 0; root.TekrarAtla(); rap.AppendLine("akici tekrar sonrası yakın uç açık " + CourtView.YakinUcAcik);
            }
            GameRoot.TekrarZorla = false;
            botAcik = false;

            // Maç sonu: çöpün kaynağı
            Ayar.target = 3; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(30);
            if (root.match != null && !root.match.matchDone) { root.match.sc[0] = 2; root.match.sc[1] = 0; }
            Olcum = true; for (int i = 0; i < 2400 && root.ekran != Ekran.Bitti; i++) yield return null;
            rap.AppendLine("akici maç bitti " + (root.ekran == Ekran.Bitti)); yield return Bekle(60);
            ol.Basla(); yield return Bekle(80); rap.AppendLine(ol.Bitir("mac_sonu_hepsi"));
            hud.enabled = false; yield return Bekle(3); ol.Basla(); yield return Bekle(80); rap.AppendLine(ol.Bitir("mac_sonu_arayuzsuz")); hud.enabled = true;
            var acik = new List<GameObject>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.transform.parent == root.transform) { acik.Add(pv.gameObject); pv.gameObject.SetActive(false); }
            yield return Bekle(3); ol.Basla(); yield return Bekle(80); rap.AppendLine(ol.Bitir("mac_sonu_oyuncusuz")); foreach (var g in acik) g.SetActive(true);
            Olcum = false; botAcik = false; Ayar.model = m0; Ayar.target = t0; Ayar.antrenman = a0; root.AnaMenu(); yield return Bekle(5);
            foreach (var k in pfK) if (k.Valid) k.Dispose();
        }
    }
}
