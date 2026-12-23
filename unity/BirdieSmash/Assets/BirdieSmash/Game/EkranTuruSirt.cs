// Ekran turu: sırt ürünleri (2026-12-22, `ekran/kisa-sirt-*` dalı, `-bskip sirt`; Game/SirtAg.cs). Doğrulama kanıtı: PR'a giden kareler ve sirt.txt.
//  1. Yenilenen 16 ürün Sprint'te arkadan, yandan ve önden; seçilmiş ürünler kadın, güçlü, uzun ve maskotlarda arkadan.
//  2. Uzun saç, at kuyruğu ve büyük şapka pelerin yakasıyla; baş üstü ve arka saha vuruş pozlarında pelerin ve kanat.
//  3. Maç kamerasından 60 Hz bot rallisi (saniyede 30 kare jpg, video için): kumaşın kare başına süresi rapora. Pelerinsiz aynı ölçüm karşılaştırma için.
//  4. Dolap vitrini, anlık tekrar ve maç sonu sevinci.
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
        static readonly string[] SIRT_YENI = { "gezgin_pelerin", "ayi_pelerin", "sovalye_pelerin", "yildiz_pelerin", "golge_pelerin", "ruh_pelerin", "yarasa_kanat", "ejderha_kanat", "melek_kanat", "kelebek_kanat", "tavus", "jetpack", "kaplumbaga", "hediye_cuvali", "lolipop", "saz",
            "top_tupu", "kurma", "balon", "seker_baston", "havai_fisek", "cam_sirt", "supurge", "fasulye", "davul", "yelpaze", "raket_canta" };   // 2026-12-23: sırtın kalanı da dokulu ağda
        static readonly Vector3 SIRT_ARKA = new Vector3(-.75f, .35f, -2.5f), SIRT_ON = new Vector3(.75f, .25f, 2.5f), SIRT_YAN = new Vector3(2.6f, .2f, -.35f);

        IEnumerator SirtFigur(string ad, string mdl, string tip, string sirt, string sac, string sapka, string klip, float faz, StringBuilder sb, params KeyValuePair<string, Vector3>[] acilar)
        {
            Vector3 pos = Kit.W(Court.MID, Court.NET + 3f, 0); var g = new GameObject("sirt_vitrin");
            var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, sirt = sirt, sacModel = sac, sapka = sapka };
            var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex("#3aa0ff"), false, gor); yield return null; pv.ShowStatic(pos, 0, 0); yield return Bekle(3);
            if (klip != null) { for (int i = 0; i <= 8; i++) { pv.ShowPoz(pos, 0, klip, faz * i / 8f); yield return null; } }   // poza kumaşla birlikte gelinir
            SkinnedMeshRenderer ag = null; foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) if (r.name == "sirt_ag") ag = r;
            sb.AppendLine(ad + " · " + (ag == null ? (System.Array.IndexOf(SIRT_YENI, sirt) >= 0 ? "HATA: ağ yok" : "eski yol") : ag.sharedMesh.vertexCount + " köşe · " + ag.sharedMesh.triangles.Length / 3 + " üçgen · doku " + (ag.sharedMaterial.mainTexture != null ? ag.sharedMaterial.mainTexture.width + "" : "YOK") + " · normal " + (ag.sharedMaterial.GetTexture("_BumpMap") != null) + " · kutu " + ag.bounds.size.ToString("F2")));
            foreach (var a in acilar) yield return YakinNokta(ad + "_" + a.Key, pos + Vector3.up * .95f, a.Value, 480, 600);
            Destroy(g); yield return null;
        }
        static KeyValuePair<string, Vector3> Aci(string a, Vector3 v) { return new KeyValuePair<string, Vector3>(a, v); }

        IEnumerator SirtRalli(string sirt, bool kare, StringBuilder sb)
        {
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; root.SahaDegisti(); Ayar.KOZ[Kozmetik.SIRT] = sirt; root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); yield return Bekle(30);
            SirtAg.TaniMs = 0; SirtAg.TaniKare = 0; SabitDt = 1f / 60; int n = 0; float t0 = Time.realtimeSinceStartup, bas = -1;
            while (n < 720 && Time.realtimeSinceStartup - t0 < 420)
            {
                if (root.match == null || root.ekran != Ekran.Oyun) break; if (bas < 0 && !root.match.between && root.match.s != null) { bas = n; SirtAg.TaniMs = 0; SirtAg.TaniKare = 0; }
                if (kare && bas >= 0 && n % 2 == 0)
                {
                    yield return new WaitForEndOfFrame(); var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply();
                    File.WriteAllBytes(Path.Combine(dir, "ralli_" + sirt + "_" + (n / 2).ToString("000") + ".jpg"), t.EncodeToJPG(82)); Destroy(t);
                }
                if (bas >= 0) n++; yield return null;
            }
            SabitDt = 0; botAcik = false; sb.AppendLine("ralli " + sirt + " · " + n + " kare · kumaş " + (SirtAg.TaniKare > 0 ? (SirtAg.TaniMs / SirtAg.TaniKare).ToString("F4") + " ms/kare (işlemci, CI) · " + SirtAg.TaniKare + " adım" : "yok") + " · toplam kare " + ((Time.realtimeSinceStartup - t0) * 1000 / Mathf.Max(1, n)).ToString("F1") + " ms (yazılım GL)");
            root.AnaMenu(); yield return Bekle(8);
        }

        // Kol ve bel eşyaları (2026-12-23, `ekran/kisa-kolbel-*` dalı, `-bskip kolbel`): dokuz ürün önden, arkadan ve yandan; dört beden, maskotlar, üç vuruş pozu, bir maç anı.
        static readonly string[] KOL_YENI = { "dur", "celenk", "dev_yuzuk", "donut", "tuy_kalkan" }, BEL_YENI = { "tutu", "yaprak_etek", "ejderha_kuyruk", "havlu" },
            KOL_KALAN = { "kapak", "kalkan", "pizza", "yildiz_kalkan", "kurabiye", "kar_tanesi", "kabak_kalkan", "ag_kalkan", "ugur_bocegi", "tef", "kilim" }, BEL_KALAN = { "noel_kemer", "seytan_kuyruk", "simit_bel", "kedi_kuyruk", "kazan", "obi", "pullu_kusak", "kilt", "makaron_kusak" };   // kalan 20 (2026-12-23): tablo ve maç anı `kisa-utablo-*` turunda
        string kbSirt;
        IEnumerator KolBelFigur(string ad, string mdl, string tip, string kol, string bel, string klip, StringBuilder sb, params KeyValuePair<string, Vector3>[] acilar)
        {
            Vector3 pos = Kit.W(Court.MID, Court.NET + 3f, 0); var g = new GameObject("kolbel_vitrin"); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, kol = kol, bel = bel, sirt = kbSirt };
            var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex("#3aa0ff"), false, gor); yield return null; pv.ShowStatic(pos, 0, 0); yield return Bekle(3); if (klip != null) { pv.ShowPoz(pos, 0, klip, .5f); yield return Bekle(2); }
            int n = 0; foreach (var r in g.GetComponentsInChildren<Renderer>()) if (r.sharedMaterial != null && r.sharedMaterial.name.StartsWith("sirt_")) n++; sb.AppendLine(ad + " · yeni ağ " + n + (n == (kol != null ? 1 : 0) + (bel != null ? 1 : 0) + (kbSirt != null ? 1 : 0) ? "" : " HATA"));
            foreach (var a in acilar) yield return YakinNokta(ad + "_" + a.Key, pos + Vector3.up * .8f, a.Value, 480, 600);
            Destroy(g); yield return null;
        }
        IEnumerator KolBelTuru()
        {
            var sb = new StringBuilder("=== kol ve bel eşyaları (ekran/kisa-kolbel)\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "kolbel.txt"), sb.ToString()); yield return Cek("00_ilk_kare");
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) pv.gameObject.SetActive(false);
            var ar = Aci("arka", SIRT_ARKA); var on = Aci("on", new Vector3(-1.1f, .25f, 2.3f)); var yn = Aci("yan", new Vector3(-2.6f, .2f, .1f));
            foreach (var k in KOL_YENI) yield return KolBelFigur("k_" + k, "oyuncak", null, k, null, null, sb, on, yn, ar); foreach (var b in BEL_YENI) yield return KolBelFigur("b_" + b, "oyuncak", null, null, b, null, sb, on, yn, ar); yaz();
            var cift = new[] { new[] { "dur", "tutu" }, new[] { "celenk", "ejderha_kuyruk" }, new[] { "dev_yuzuk", "yaprak_etek" }, new[] { "donut", "havlu" } };
            foreach (var t in new[] { "kadin", "guclu", "uzun" }) foreach (var c in cift) yield return KolBelFigur("c_" + t + "_" + c[0] + "_" + c[1], "oyuncak", t, c[0], c[1], null, sb, on, ar);
            foreach (var m in new[] { "tuycuk", "kedi", "tavsan", "panda", "robot", "hamambocegi" }) if (Ayar.ModelVar(m)) foreach (var c in cift) yield return KolBelFigur("d_" + m + "_" + c[0] + "_" + c[1], m, null, c[0], c[1], null, sb, on); yaz();
            foreach (var c in cift) foreach (var kl in new[] { "smash", "bh_arka_clear", "bh_over", "lunge", "run", "geri_l", "serve_bh" }) yield return KolBelFigur("e_" + kl + "_" + c[0] + "_" + c[1], "oyuncak", null, c[0], c[1], kl, sb, ar, on);
            foreach (var s in new[] { "sovalye_pelerin", "ayi_pelerin", "ejderha_kanat", "melek_kanat" }) { kbSirt = s; foreach (var kl in new[] { null, "run", "smash", "lunge" }) yield return KolBelFigur("f_" + s + "_" + (kl ?? "dur"), "oyuncak", null, null, "ejderha_kuyruk", kl, sb, ar); } kbSirt = null;
            sb.AppendLine("bitti"); yaz();
        }
        // Ayakkabılar (2026-12-23, `ekran/kisa-ayk-*` dalı, `-bskip ayk`): 14 dolap ve dört ekipman ayakkabısı önden, yandan ve arkadan; dört beden, maskotlar, koşu ve
        // hamle, boyalı saya; maç kamerasından her biri (küçükken tanınıyor mu) ve Dolap.
        static readonly string[] AYK_YENI = { "kanvas", "tombul_taban", "cizme", "yuksek_bilek", "takunya", "elf", "kabak_pabuc", "ordek_terlik", "tavsan_patik", "paten", "dinozor", "yayli", "roket", "bulut_taban" }, AYK_EKIPMAN = { "hafif", "yastikli", "bilekli", "karbon" };
        IEnumerator AykFigur(string ad, string mdl, string tip, string ayak, string model, string boya, string klip, float faz, StringBuilder sb, params KeyValuePair<string, Vector3>[] acilar)
        {
            Vector3 pos = Kit.W(Court.MID, Court.NET + 3f, 0); var g = new GameObject("ayk_vitrin"); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, ayak = ayak, aykModel = model }; if (boya != null) gor.ayakkabi = Kit.Hex(boya);
            var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex("#3aa0ff"), false, gor); yield return null; pv.ShowStatic(pos, 0, 0); yield return Bekle(3); if (klip != null) { pv.ShowPoz(pos, 0, klip, faz); yield return Bekle(2); }
            int n = 0, uc = 0; Bounds b = new Bounds(pos, Vector3.zero); if (pv.AyakKok != null) foreach (var p in pv.AyakKok) if (p != null) foreach (var r in p.GetComponentsInChildren<Renderer>()) { if (r.sharedMaterial != null && r.sharedMaterial.name.StartsWith("sirt_")) n++; b.Encapsulate(r.bounds); var mf = r.GetComponent<MeshFilter>(); var sk = r as SkinnedMeshRenderer; var me = mf != null ? mf.sharedMesh : sk != null ? sk.sharedMesh : null; if (me != null) uc += me.triangles.Length / 3; }
            sb.AppendLine(ad + " · yeni ağ " + n + (n == 2 ? "" : " HATA") + " · " + uc + " üçgen · alt y " + (b.min.y - pos.y).ToString("F3") + " · parça " + (pv.AcikAyk ?? "yok"));
            foreach (var a in acilar) yield return YakinNokta(ad + "_" + a.Key, pos + Vector3.up * (klip == null ? .22f : .5f), a.Value * (klip == null ? 1 : 1.9f), 480, 420);
            Destroy(g); yield return null;
        }
        IEnumerator AykTuru()
        {
            var sb = new StringBuilder("=== ayakkabılar (ekran/kisa-ayk)\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "ayk.txt"), sb.ToString()); yield return Cek("00_ilk_kare"); var gizli = new List<GameObject>();
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { pv.gameObject.SetActive(false); gizli.Add(pv.gameObject); }
            var on = Aci("on", new Vector3(.75f, .55f, 1.15f)); var yn = Aci("yan", new Vector3(1.4f, .25f, .05f)); var ar = Aci("arka", new Vector3(-.45f, .55f, -1.3f));
            foreach (var a in AYK_YENI) yield return AykFigur("a_" + a, "oyuncak", null, a, null, null, null, 0, sb, on, yn, ar); yaz();
            foreach (var a in AYK_EKIPMAN) { yield return AykFigur("b_" + a, "oyuncak", null, null, a, null, null, 0, sb, on, yn, ar); foreach (var r in new[] { "#e23b3b", "#2f7de1", "#1c1f26" }) yield return AykFigur("b_" + a + "_" + r.Substring(1), "oyuncak", null, null, a, r, null, 0, sb, on); } yaz();
            foreach (var t in new[] { "kadin", "guclu", "uzun" }) { foreach (var a in new[] { "cizme", "paten", "ordek_terlik", "elf" }) yield return AykFigur("c_" + t + "_" + a, "oyuncak", t, a, null, null, null, 0, sb, on, ar); yield return AykFigur("c_" + t + "_bilekli", "oyuncak", t, null, "bilekli", null, null, 0, sb, on); } yaz();
            foreach (var m in new[] { "tuycuk", "kedi", "tavsan", "panda", "robot", "hamambocegi" }) if (Ayar.ModelVar(m)) { foreach (var a in new[] { "cizme", "kanvas", "tavsan_patik" }) yield return AykFigur("d_" + m + "_" + a, m, null, a, null, null, null, 0, sb, on); yield return AykFigur("d_" + m + "_karbon", m, null, null, "karbon", null, null, 0, sb, on); } yaz();
            foreach (var a in new[] { "cizme", "paten", "yayli", "roket" }) foreach (var k in new[] { "run", "lunge", "smash", "jump" }) yield return AykFigur("e_" + a + "_" + k, "oyuncak", null, a, null, null, k, .5f, sb, yn, ar); yaz();
            foreach (var g in gizli) if (g != null) g.SetActive(true);
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; root.SahaDegisti(); Ayar.KOZ[Kozmetik.AYAK] = "yok"; root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); yield return Bekle(60);
            foreach (var a in AYK_YENI) { Ayar.KOZ[Kozmetik.AYAK] = a; root.GorunumDegisti(); if (root.ekran != Ekran.Oyun) { root.StartMatch(false, false, false); root.GirisAtla(); } yield return Bekle(25); yield return Cek("m_" + a); } Ayar.KOZ[Kozmetik.AYAK] = "yok"; root.GorunumDegisti();
            botAcik = false; root.AnaMenu(); yield return Bekle(10); var ui = root.ui;
            if (ui != null && Ayar.gear != null) { ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_AYK); yield return Bekle(60); yield return Cek("f_dolap_izgara"); foreach (var a in new[] { "ordek_terlik", "roket", "cizme" }) { ui.KarakterDene(Kozmetik.AYAK, a); yield return Bekle(30); yield return Cek("f_dolap_" + a); } ui.KarakterDene(Kozmetik.AYAK, null); yield return Bekle(5); }
            sb.AppendLine("bitti"); yaz();
        }
        // Şapkalar (2026-12-23, `ekran/kisa-sapka-*` dalı, `-bskip sapka`; Game/SapkaAg.cs): 28 şapka kısa saçla ve Sprint saçıyla; dört beden, maskotlar, uzun saçların
        // arkadan görünüşü, baş üstü pozlar, hepsi takılı oyuncunun üçgen toplamı, maç kamerası ve Dolap.
        static readonly string[] SAPKA_YENI = { "kep", "kep_ters", "bere", "kedi", "kulaklik", "tavsan", "buyucu", "yildiz", "demir", "sovalye", "tac", "kapson", "kemik_buyucu", "mantar", "top_sapka", "dev_tuy", "balkabagi", "cicek_tac", "kurbaga", "tek_boynuz", "hasir", "sombrero", "viking", "noel_sapka", "kirmizi_baslik", "dondurma", "isik_tac", "geyik", "ayi", "seytan", "boynuz", "hale", "pervane", "tencere", "kaktus", "ordek", "simit", "ufo", "hediye_sapka", "kardan_sapka", "cam_agaci", "orumcek", "hayalet", "fes", "kavuk", "cupcake" };
        IEnumerator SapkaFigur(string ad, string mdl, string tip, string sac, string sapka, string klip, float faz, StringBuilder sb, params KeyValuePair<string, Vector3>[] acilar)
        {
            Vector3 pos = Kit.W(Court.MID, Court.NET + 3f, 0); var g = new GameObject("sapka_vitrin"); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = tip, sacModel = sac, sapka = sapka };
            var pv = PlayerView.Build(g.transform, mdl, true, Kit.Hex("#3aa0ff"), false, gor); yield return null; pv.ShowStatic(pos, 0, 0); yield return Bekle(3); if (klip != null) { pv.ShowPoz(pos, 0, klip, faz); yield return Bekle(2); }
            int uc = 0; Transform bas = null; foreach (var t in g.GetComponentsInChildren<Transform>()) if (bas == null && t.name.ToLowerInvariant() == "head") bas = t;
            foreach (var r in g.GetComponentsInChildren<MeshRenderer>()) if (r.sharedMaterial != null && r.sharedMaterial.name == "sirt_" + sapka) uc += r.GetComponent<MeshFilter>().sharedMesh.triangles.Length / 3;
            sb.AppendLine(ad + " · " + uc + " üçgen" + (uc == 0 && System.Array.IndexOf(SAPKA_YENI, sapka) >= 0 ? " HATA: yeni ağ yok" : "") + (bas == null ? " HATA: baş yok" : ""));
            var m = bas != null ? bas.position + Vector3.up * .16f : pos + Vector3.up * 1.4f; foreach (var a in acilar) yield return YakinNokta(ad + "_" + a.Key, m, a.Value, 460, 460);
            Destroy(g); yield return null;
        }
        // Bütün şapkalar yedi maskotta (2026-12-23, `ekran/kisa-msapka-*` dalı, `-bskip msapka`): her şapka bir tablo (üst sıra önden, alt sıra yandan; soldan
        // sağa MASKOT sırası), köşelerin baş yüzeyine en yakın uzaklığı (birim baş), maç kamerası (yakın ve uzak oyuncu ayrı maskot, aynı şapka) ve Dolap.
        static readonly string[] MASKOT = { "panda", "kedi", "tavsan", "robot", "tuycuk", "hamambocegi", "hamambocegi_erkek" };
        IEnumerator MaskotSapkaTuru()
        {
            var sb = new StringBuilder("=== maskotta şapkalar (ekran/kisa-msapka)\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "msapka.txt"), sb.ToString()); yield return Cek("00_ilk_kare"); var gizli = new List<GameObject>();
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { pv.gameObject.SetActive(false); gizli.Add(pv.gameObject); }
            var hepsi = new List<string>(); foreach (var o in Kozmetik.Liste(Kozmetik.SAPKA)) if (Aksesuar.Var(o.id)) hepsi.Add(o.id); const int G = 230; sb.AppendLine(hepsi.Count + " şapka · " + string.Join(" ", MASKOT));
            foreach (var s in hepsi)
            {
                var g = new GameObject("msapka"); var fig = new List<PlayerView>(); var yer = new List<Vector3>();
                for (int i = 0; i < MASKOT.Length; i++)
                {
                    var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), sapka = s }; var d = new GameObject(MASKOT[i]).transform; d.SetParent(g.transform, false);
                    fig.Add(PlayerView.Build(d, MASKOT[i], true, Kit.Hex("#3aa0ff"), false, gor)); yer.Add(Kit.W(Court.MID, Court.NET + 3f, 0) + Vector3.right * (i - 3) * 3.2f);
                }
                yield return null; for (int i = 0; i < fig.Count; i++) fig[i].ShowStatic(yer[i], 0, 0); yield return Bekle(3); yield return new WaitForEndOfFrame();
                var kg = new GameObject("tablo_kamera"); var c = kg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 40; c.nearClipPlane = .02f; if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);
                var rt = new RenderTexture(G, G, 24); c.targetTexture = rt; c.aspect = 1; var tex = new Texture2D(G * MASKOT.Length, G * 2, TextureFormat.RGB24, false); var satir = new StringBuilder(s);
                for (int i = 0; i < MASKOT.Length; i++)
                {
                    Transform kok = null; foreach (var t in fig[i].GetComponentsInChildren<Transform>()) if (t.name == "aksesuar") { kok = t; break; }
                    if (kok == null) { satir.Append(" HATA:kök yok"); continue; }
                    float yk = 99, alt = 99; int n = 0; float en, tepe = -9; foreach (var h0 in SapkaAg.Maskot(MASKOT[i], out en) ?? new float[1]) tepe = Mathf.Max(tepe, h0); foreach (var mf in kok.GetComponentsInChildren<MeshFilter>()) { if (mf.sharedMesh == null) continue; foreach (var v in mf.sharedMesh.vertices) { var q = kok.InverseTransformPoint(mf.transform.TransformPoint(v)); yk = Mathf.Min(yk, SapkaAg.Bosluk(MASKOT[i], q)); alt = Mathf.Min(alt, q.y); n++; } }
                    bool havada = s == "hale" || s == "simit" || s == "ufo"; satir.Append(" " + yk.ToString("F2")); if (n == 0 || (!havada && yk > .06f && alt > tepe - .15f)) satir.Append(" HATA:" + MASKOT[i]);
                    float r = kok.lossyScale.y; var h = kok.position + Vector3.up * r * .35f;
                    for (int a = 0; a < 2; a++)
                    {
                        kg.transform.position = h + (a == 0 ? new Vector3(.75f, .22f, 1.35f) : new Vector3(1.55f, .15f, 0)).normalized * r * 8.5f; kg.transform.LookAt(h); c.Render(); var once = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, G, G), i * G, (1 - a) * G); RenderTexture.active = once;
                    }
                }
                tex.Apply(); c.targetTexture = null; File.WriteAllBytes(Path.Combine(dir, "t_" + s + ".png"), tex.EncodeToPNG()); Destroy(tex); Destroy(kg); rt.Release(); Destroy(rt); Destroy(g); sb.AppendLine(satir.ToString()); yaz(); yield return null;
            }
            // Yenilenen iki yılbaşı şapkası insanda: dört beden, dört saç
            var on = Aci("on", new Vector3(.75f, .22f, 1.35f)); var yn = Aci("yan", new Vector3(1.55f, .15f, 0f)); var ar = Aci("arka", new Vector3(-.75f, .30f, -1.35f));
            foreach (var s in new[] { "isik_tac", "geyik" }) { foreach (var h in new[] { "kisa", "sprint", "afro", "topuz" }) yield return SapkaFigur("i_" + s + "_" + h, "oyuncak", null, h, s, null, 0, sb, on, yn); foreach (var t in new[] { "kadin", "guclu", "uzun" }) yield return SapkaFigur("i_" + s + "_" + t, "oyuncak", t, t == "kadin" ? "kut_bob" : "kisa", s, null, 0, sb, on, ar); } yaz();
            foreach (var g in gizli) if (g != null) g.SetActive(true);
            string model0 = Ayar.model; Ayar.saha = "salon"; Ayar.model = MASKOT[0]; root.SahaDegisti(); root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); yield return Bekle(60);
            for (int i = 0; i < hepsi.Count; i++)
            {
                if (root.ekran != Ekran.Oyun) { root.StartMatch(false, false, false); root.GirisAtla(); }
                Ayar.model = MASKOT[i % 7]; Ayar.KOZ[Kozmetik.SAPKA] = hepsi[i]; var st = root.match.stil; if (st != null) { st.kart = null; st.model = MASKOT[(i + 3) % 7]; st.gor = new RakipGorunum { sapka = hepsi[i] }; }
                root.GorunumDegisti(); yield return Bekle(25); yield return Cek("m_" + hepsi[i] + "_" + MASKOT[i % 7] + "_" + MASKOT[(i + 3) % 7]);
            }
            botAcik = false; root.AnaMenu(); yield return Bekle(10); var ui = root.ui;
            if (ui != null && Ayar.gear != null) for (int i = 0; i < 7; i++)
            {
                Ayar.model = MASKOT[i]; Ayar.KOZ[Kozmetik.SAPKA] = new[] { "geyik", "isik_tac", "tac", "seytan", "tencere", "boynuz", "tek_boynuz" }[i]; root.GorunumDegisti(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_SAPKA); yield return Bekle(50); yield return Cek("h_dolap_" + MASKOT[i] + "_" + Ayar.KOZ[Kozmetik.SAPKA]);
            }
            yield return GiyiliKalir(sb, model0); yaz(); Ayar.model = model0; foreach (var y in GIYILI) Ayar.KOZ[y] = "yok"; root.GorunumDegisti(); sb.AppendLine("bitti"); yaz();
        }
        // Takım giyili, Dolap'ta 70'ten fazla başka ürüne bakılır, sonra maça girilir (2026-12-23): SirtAg.Bosalt giyili ürünün dokusunu ya da ağını silmemeli.
        // Yazılan: oyuncunun üstündeki ürün çizicisi sayısı; ağı, malzemesi ya da rengi eksik olan HATA.
        static readonly string[] GIYILI = { Kozmetik.SAPKA, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK };
        IEnumerator GiyiliKalir(StringBuilder sb, string insan)
        {
            var ui = root.ui; if (ui == null || Ayar.gear == null) yield break;
            var takim = new[] { new[] { insan, "tac", "sovalye_pelerin", "kalkan", "kilt", "yayli" }, new[] { "hamambocegi", "buyucu", "jetpack", "pizza", "simit_bel", "paten" }, new[] { "kedi", "sovalye", "fasulye", "donut", "tutu", "roket" } };
            for (int k = 0; k < takim.Length; k++)
            {
                if (root.ekran == Ekran.Oyun) { root.AnaMenu(); yield return Bekle(10); }
                Ayar.model = takim[k][0]; for (int i = 0; i < GIYILI.Length; i++) Ayar.KOZ[GIYILI[i]] = takim[k][i + 1]; root.GorunumDegisti(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_SIRT); yield return Bekle(50); yield return Cek("g_" + k + "_1_once");
                if (k == 1)
                {   // iri başta uzun şapka kadrajda mı: en küçük, en büyük telefon ve iPad (Vitrin.OdakPoz)
                    int w0 = Screen.width, h0 = Screen.height; foreach (var b in new[] { new Vector2Int(320, 568), new Vector2Int(375, 667), new Vector2Int(440, 956), new Vector2Int(1024, 1366) }) foreach (var m in new[] { "hamambocegi", "hamambocegi_erkek", "tuycuk" }) { yield return Cihaz(b.x, b.y); Ayar.model = m; root.GorunumDegisti(); yield return Bekle(50); yield return Cek("k_" + b.x + "x" + b.y + "_" + m); }
                    Guvenli.test = false; yield return Boyut(w0, h0); Ayar.model = takim[k][0]; root.GorunumDegisti(); yield return Bekle(20);
                }
                int bakilan = 0; foreach (var yuva in new[] { Kozmetik.SIRT, Kozmetik.SAPKA }) { foreach (var o in Kozmetik.Liste(yuva)) if (Aksesuar.Var(o.id) && o.id != Ayar.KOZ[yuva]) { ui.KarakterDene(yuva, o.id); bakilan++; yield return Bekle(3); } ui.KarakterDene(yuva, null); yield return Bekle(5); }
                yield return Bekle(40); yield return Cek("g_" + k + "_2_sonra"); sb.AppendLine("giyili " + string.Join(" ", takim[k]) + " · bakılan " + bakilan);
                root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); yield return Bekle(60); yield return Cek("g_" + k + "_3_mac");
                foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None))
                {
                    if (pv.hakem) continue; int n = 0, kotu = 0; var ad = new HashSet<string>();
                    foreach (var r in pv.GetComponentsInChildren<Renderer>()) { bool urun = false; foreach (var m in r.sharedMaterials) { if (m == null) { kotu++; continue; } if (!m.name.StartsWith("sirt_", System.StringComparison.Ordinal)) continue; urun = true; ad.Add(m.name); if (m.mainTexture == null) kotu++; } if (!urun) continue; n++; var mf = r.GetComponent<MeshFilter>(); var sr = r as SkinnedMeshRenderer; if ((mf == null || mf.sharedMesh == null) && (sr == null || sr.sharedMesh == null)) kotu++; }
                    sb.AppendLine("  maçta " + pv.name + " · ürün çizicisi " + n + " · " + string.Join(" ", ad) + (kotu > 0 ? " HATA: eksik " + kotu : ""));
                }
                botAcik = false; yield return null;
            }
            root.AnaMenu(); yield return Bekle(10);
        }
        // Ürünler farklı ekran boylarında (2026-12-23, yasin: "tüm boyutlardaki telefonlarda düzgün gözükmeli"; `ekran/kisa-urunboy-*` dalı, `-bskip urunboy`): altı takım, altı
        // boy, Oyna afişi ve Dolap. Bakılan: uzun şapka ve geniş kanat kadrajda mı, sahnede kaba (eski) ürün kaldı mı.
        // Pencere boyu ve o cihazın çentik / ev çizgisi payı (1 piksel = 1 pt; değerler EkranTuruMenu ile aynı).
        IEnumerator Cihaz(int w, int h)
        {
            Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = h == 568 || h == 667 ? 20 : h == 874 || h == 956 ? 62 : w > 700 ? 24 : 40; Guvenli.alt = h == 568 || h == 667 ? 0 : w > 700 ? 20 : 34; Guvenli.test = true; yield return Boyut(w, h);
        }
        IEnumerator UrunBoyTuru()
        {
            var ui = root.ui; if (ui == null) yield break; string m0 = Ayar.model, d0 = Ayar.dil; Ayar.dil = "tr"; Ayar.antrenman = true;
            string[][] takim = {   // ad, model, şapka, sırt, kol, bel, ayak
                new[] { "havlu", "oyuncak", "yok", "jetpack", "yok", "havlu", "dinozor" }, new[] { "yilbasi", "oyuncak", "geyik", "hediye_cuvali", "celenk", "yok", "elf" }, new[] { "genis", "oyuncak", "sombrero", "tavus", "dev_yuzuk", "tutu", "paten" },
                new[] { "ejderha", "oyuncak", "viking", "ejderha_kanat", "yok", "ejderha_kuyruk", "cizme" }, new[] { "panda", "panda", "isik_tac", "melek_kanat", "donut", "yok", "yok" }, new[] { "tuycuk", "tuycuk", "buyucu", "sovalye_pelerin", "yok", "yok", "yok" },
                new[] { "balon", "oyuncak", "yok", "balon", "yok", "yok", "yok" }, new[] { "fasulye", "oyuncak", "yok", "fasulye", "yok", "yok", "yok" }, new[] { "cam", "tavsan", "yok", "cam_sirt", "yok", "yok", "yok" }, new[] { "yelpaze", "tuycuk", "yok", "yelpaze", "yok", "yok", "yok" },   // bu dördü: en uzun ve en geniş sırt eşyaları
                new[] { "kazan", "oyuncak", "yok", "yok", "kilim", "kazan", "yok" }, new[] { "simit", "tuycuk", "yok", "yok", "kabak_kalkan", "simit_bel", "yok" }, new[] { "kuyruk", "kedi", "yok", "yok", "ag_kalkan", "seytan_kuyruk", "yok" } };   // kol ve belin en genişleri
            foreach (var b in new[] { new Vector2Int(320, 568), new Vector2Int(375, 667), new Vector2Int(360, 800), new Vector2Int(402, 874), new Vector2Int(440, 956), new Vector2Int(820, 1180) })
            {
                yield return Cihaz(b.x, b.y);
                foreach (var t in takim)
                {
                    if (!Ayar.ModelVar(t[1])) continue; Ayar.model = t[1]; Ayar.KOZ[Kozmetik.SAPKA] = t[2]; Ayar.KOZ[Kozmetik.SIRT] = t[3]; Ayar.KOZ[Kozmetik.KOL] = t[4]; Ayar.KOZ[Kozmetik.BEL] = t[5]; Ayar.KOZ[Kozmetik.AYAK] = t[6]; root.GorunumDegisti();
                    ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(40); yield return Cek("u_" + b.x + "x" + b.y + "_" + t[0] + "_dolap"); ui.SekmeAc(Sekme.Oyna); yield return Bekle(60); yield return Cek("u_" + b.x + "x" + b.y + "_" + t[0] + "_oyna");
                }
            }
            foreach (var k in new[] { Kozmetik.SAPKA, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK }) Ayar.KOZ[k] = "yok"; Ayar.model = m0; Ayar.dil = d0; root.GorunumDegisti(); Guvenli.test = false; yield return Boyut(390, 845);
        }
        // Son 49 ürün bir arada (2026-12-23, `ekran/kisa-kalan49-*` dalı, `-bskip kalan49`): 18 takım 18 şapka, 11 sırt, 11 kol ve 9 bel ürününün hepsini
        // en az bir kez giyer; dört beden ve yedi maskot döner. Her takım yedi ekran boyunda (320×568 … iPad 1024×1366) Dolap ve Oyna'da, üç boyda maçta çekilir.
        static readonly string[] SAPKA_KALAN = { "ayi", "seytan", "boynuz", "hale", "pervane", "tencere", "kaktus", "ordek", "simit", "ufo", "hediye_sapka", "kardan_sapka", "cam_agaci", "orumcek", "hayalet", "fes", "kavuk", "cupcake" };
        IEnumerator Kalan49Turu()
        {
            var ui = root.ui; if (ui == null) yield break; var sb = new StringBuilder("=== son 49 ürün (ekran/kisa-kalan49)\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "kalan49.txt"), sb.ToString());
            string m0 = Ayar.model, d0 = Ayar.dil, t0 = Ayar.KOZ[Kozmetik.TIP], s0 = Ayar.KOZ[Kozmetik.SAC]; Ayar.dil = "tr"; Ayar.antrenman = true; Ayar.saha = "salon"; root.SahaDegisti();
            // 1) Tüycük'ün tepe tüyü kapalı şapkada gizli, açık şapkada duruyor mu (ağ okunamazsa ayıklama sessizce atlanır)
            foreach (var s in new[] { "tencere", "hayalet", "fes", "hale", "simit" })
            {
                var g = new GameObject("tuy"); var pv = PlayerView.Build(g.transform, "tuycuk", true, Kit.Hex("#3aa0ff"), false, new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), sapka = s }); yield return null; bool gizli = false;
                foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) if (r.sharedMesh != null && r.sharedMesh.name.EndsWith("_tuysuz")) gizli = true; bool bek = !SapkaAg.TuyKalir(s); sb.AppendLine("tüy " + s + " · " + (gizli ? "gizli" : "duruyor") + (gizli == bek ? "" : " HATA")); Destroy(g); yield return null;
            }
            yaz(); var boylar = new[] { new Vector2Int(320, 568), new Vector2Int(375, 667), new Vector2Int(360, 800), new Vector2Int(402, 874), new Vector2Int(440, 956), new Vector2Int(820, 1180), new Vector2Int(1024, 1366) };
            foreach (var b in boylar)
            {
                yield return Cihaz(b.x, b.y); string on = b.x + "x" + b.y + "_"; bool mac = b.x == 320 || b.x == 440 || b.x == 1024;
                for (int i = 0; i < SAPKA_KALAN.Length; i++) { KalanGiy(i); ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(30); yield return Cek("k_" + on + i.ToString("00") + "_dolap"); ui.SekmeAc(Sekme.Oyna); yield return Bekle(40); yield return Cek("k_" + on + i.ToString("00") + "_oyna"); }
                if (mac) for (int i = 0; i < SAPKA_KALAN.Length; i++) { KalanGiy(i); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); yield return Bekle(35); yield return Cek("k_" + on + i.ToString("00") + "_mac"); botAcik = false; root.AnaMenu(); yield return Bekle(5); }
                sb.AppendLine(on + " bitti"); yaz();
            }
            foreach (var k in new[] { Kozmetik.SAPKA, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL }) Ayar.KOZ[k] = "yok"; Ayar.model = m0; Ayar.dil = d0; Ayar.KOZ[Kozmetik.TIP] = t0; Ayar.KOZ[Kozmetik.SAC] = s0; root.GorunumDegisti(); Guvenli.test = false; yield return Boyut(390, 845); sb.AppendLine("bitti"); yaz();
        }
        void KalanGiy(int i)
        {
            var q = TABLO[i % TABLO.Length].Split(':'); Ayar.model = Ayar.ModelVar(q[0]) ? q[0] : "oyuncak"; Ayar.KOZ[Kozmetik.TIP] = q.Length > 1 ? q[1] : "atlet"; Ayar.KOZ[Kozmetik.SAPKA] = SAPKA_KALAN[i]; Ayar.KOZ[Kozmetik.SIRT] = SIRT_YENI[16 + i % 11]; Ayar.KOZ[Kozmetik.KOL] = KOL_KALAN[(i + 3) % 11]; Ayar.KOZ[Kozmetik.BEL] = BEL_KALAN[i % 9]; root.GorunumDegisti(); root.ModelDegisti();
        }
        // Dokulu sırt, kol ve bel ürünleri dört bedende ve yedi maskotta (2026-12-23, `ekran/kisa-utablo-*` dalı, `-bskip utablo`): her ürün bir tablo
        // (üst sıra arka çapraz, alt sıra ön çapraz; soldan TABLO sırasıyla). Ardından sırtın son 11 ürünü maçta ve Dolap'ta.
        static readonly string[] TABLO = { "oyuncak", "oyuncak:kadin", "oyuncak:guclu", "oyuncak:uzun", "tuycuk", "kedi", "tavsan", "panda", "robot", "hamambocegi", "hamambocegi_erkek" };
        IEnumerator UrunTabloTuru()
        {
            var sb = new StringBuilder("=== ürün tabloları (ekran/kisa-utablo)\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "utablo.txt"), sb.ToString()); yield return Cek("00_ilk_kare"); var gizli = new List<GameObject>();
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { pv.gameObject.SetActive(false); gizli.Add(pv.gameObject); }
            const int G = 230; foreach (var tur in new[] { Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL }) foreach (var o in Kozmetik.Liste(tur))
            {
                if (!SirtAg.Var(o.id)) continue; var g = new GameObject("utablo"); var fig = new List<PlayerView>(); var yer = new List<Vector3>();
                for (int i = 0; i < TABLO.Length; i++)
                {
                    var q = TABLO[i].Split(':'); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = q.Length > 1 ? q[1] : null, sacModel = q[0] == "oyuncak" ? "kisa" : null }; if (tur == Kozmetik.SIRT) gor.sirt = o.id; else if (tur == Kozmetik.KOL) gor.kol = o.id; else gor.bel = o.id;
                    var d = new GameObject(TABLO[i]).transform; d.SetParent(g.transform, false); fig.Add(PlayerView.Build(d, q[0], true, Kit.Hex("#3aa0ff"), false, gor)); yer.Add(Kit.W(Court.MID, Court.NET + 3f, 0) + Vector3.right * (i - 5) * 4f);
                }
                yield return null; for (int i = 0; i < fig.Count; i++) fig[i].ShowStatic(yer[i], 0, 0); yield return Bekle(3); yield return new WaitForEndOfFrame();
                var kg = new GameObject("tablo_kamera"); var c = kg.AddComponent<Camera>(); c.CopyFrom(root.cam); c.ResetProjectionMatrix(); c.fieldOfView = 40; c.nearClipPlane = .02f; if (c.cullingMask == 0) c.cullingMask = ~(1 << 5);
                var rt = new RenderTexture(G, G, 24); c.targetTexture = rt; c.aspect = 1; var tex = new Texture2D(G * TABLO.Length, G * 2, TextureFormat.RGB24, false); var satir = new StringBuilder(o.id);
                for (int i = 0; i < TABLO.Length; i++)
                {
                    bool var_ = false; foreach (var t in fig[i].GetComponentsInChildren<Renderer>()) if (t.sharedMaterial != null && t.sharedMaterial.name.StartsWith("sirt_" + o.id)) var_ = true; satir.Append(var_ ? " ok" : " HATA:" + TABLO[i]); var h = yer[i] + Vector3.up * 1.15f;
                    for (int a = 0; a < 2; a++) { kg.transform.position = h + (a == 0 ? SIRT_ARKA : SIRT_ON).normalized * 3.6f; kg.transform.LookAt(h); c.Render(); var once = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, G, G), i * G, (1 - a) * G); RenderTexture.active = once; }
                }
                tex.Apply(); c.targetTexture = null; File.WriteAllBytes(Path.Combine(dir, "t_" + tur + "_" + o.id + ".png"), tex.EncodeToPNG()); Destroy(tex); Destroy(kg); rt.Release(); Destroy(rt); Destroy(g); sb.AppendLine(satir.ToString()); yaz(); yield return null;
            }
            foreach (var g in gizli) if (g != null) g.SetActive(true); Ayar.model = "oyuncak"; Ayar.saha = "salon"; root.SahaDegisti(); root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); yield return Bekle(60);
            for (int i = 16; i < SIRT_YENI.Length; i++) { int j = i - 16; Ayar.KOZ[Kozmetik.SIRT] = SIRT_YENI[i]; Ayar.KOZ[Kozmetik.KOL] = KOL_KALAN[j % KOL_KALAN.Length]; Ayar.KOZ[Kozmetik.BEL] = BEL_KALAN[j % BEL_KALAN.Length]; root.GorunumDegisti(); if (root.ekran != Ekran.Oyun) { root.StartMatch(false, false, false); root.GirisAtla(); } yield return Bekle(25); yield return Cek("n_" + SIRT_YENI[i] + "_" + Ayar.KOZ[Kozmetik.KOL] + "_" + Ayar.KOZ[Kozmetik.BEL]); }
            Ayar.KOZ[Kozmetik.SIRT] = Ayar.KOZ[Kozmetik.KOL] = Ayar.KOZ[Kozmetik.BEL] = "yok"; root.GorunumDegisti();
            botAcik = false; root.AnaMenu(); yield return Bekle(10); var ui = root.ui;
            if (ui != null && Ayar.gear != null) { ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_SIRT); yield return Bekle(60); yield return Cek("h_dolap_izgara"); for (int i = 16; i < SIRT_YENI.Length; i++) { ui.KarakterDene(Kozmetik.SIRT, SIRT_YENI[i]); yield return Bekle(30); yield return Cek("h_dolap_" + SIRT_YENI[i]); } ui.KarakterDene(Kozmetik.SIRT, null); }
            sb.AppendLine("bitti"); yaz();
        }
        IEnumerator SapkaTuru()
        {
            var sb = new StringBuilder("=== şapkalar (ekran/kisa-sapka)\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "sapka.txt"), sb.ToString()); yield return Cek("00_ilk_kare"); var gizli = new List<GameObject>();
            foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { pv.gameObject.SetActive(false); gizli.Add(pv.gameObject); }
            var on = Aci("on", new Vector3(.75f, .22f, 1.35f)); var yn = Aci("yan", new Vector3(1.55f, .15f, 0f)); var ar = Aci("arka", new Vector3(-.75f, .30f, -1.35f));
            foreach (var s in SAPKA_YENI) yield return SapkaFigur("a_" + s, "oyuncak", null, "kisa", s, null, 0, sb, on, yn, ar); yaz();
            foreach (var s in SAPKA_YENI) yield return SapkaFigur("b_" + s, "oyuncak", null, "sprint", s, null, 0, sb, on); yaz();
            foreach (var t in new[] { "kadin", "guclu", "uzun" }) foreach (var s in new[] { "kep", "buyucu", "sovalye", "kedi", "tac", "kapson", "kulaklik" }) yield return SapkaFigur("c_" + t + "_" + s, "oyuncak", t, t == "kadin" ? "kut_bob" : "kisa", s, null, 0, sb, on, ar); yaz();
            foreach (var m in new[] { "tuycuk", "kedi", "tavsan", "panda", "robot", "hamambocegi", "hamambocegi_erkek" }) if (Ayar.ModelVar(m)) foreach (var s in new[] { "kep", "buyucu", "sovalye", "tac", "kurbaga" }) yield return SapkaFigur("d_" + m + "_" + s, m, null, null, s, null, 0, sb, on); yaz();
            foreach (var h in new[] { "atkuyrugu", "orgu", "iki_orgu", "dalgali", "mullet", "afro" }) foreach (var s in new[] { "kep", "buyucu", "bere" }) yield return SapkaFigur("e_" + h + "_" + s, "oyuncak", h == "dalgali" ? "kadin" : null, h, s, null, 0, sb, ar);
            foreach (var h in new[] { "topuz", "iki_orgu", "afro" }) foreach (var s in new[] { "tac", "tavsan", "kulaklik", "cicek_tac" }) yield return SapkaFigur("e_" + h + "_" + s, "oyuncak", null, h, s, null, 0, sb, on);
            foreach (var s in new[] { "sombrero", "hasir", "yildiz", "viking", "noel_sapka" }) { yield return SapkaFigur("f_" + s, "oyuncak", null, "kisa", s, null, 0, sb, on, ar); foreach (var k in new[] { "smash", "clear", "rth" }) yield return SapkaFigur("f_" + s + "_" + k, "oyuncak", null, "kisa", s, k, .5f, sb, on); } yaz();
            // hepsi takılı oyuncu: üçgen toplamı
            foreach (var dolu in new[] { false, true })
            {
                var g = new GameObject("butce"); var gor = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), sacModel = "kisa" }; if (dolu) { gor.sapka = "tac"; gor.sirt = "ayi_pelerin"; gor.kol = "celenk"; gor.bel = "yaprak_etek"; gor.ayak = "paten"; }
                var pv = PlayerView.Build(g.transform, "oyuncak", true, Kit.Hex("#3aa0ff"), false, gor); yield return null; pv.ShowStatic(Kit.W(Court.MID, Court.NET + 3f, 0), 0, 0); yield return Bekle(3); int uc = 0, ciz = 0; long doku = 0; var dk = new HashSet<Texture>();
                foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (!r.enabled) continue; var sk = r as SkinnedMeshRenderer; var mf = r.GetComponent<MeshFilter>(); var ms = sk != null ? sk.sharedMesh : mf != null ? mf.sharedMesh : null; if (ms == null) continue; for (int i = 0; i < ms.subMeshCount; i++) uc += (int)ms.GetIndexCount(i) / 3; ciz += r.sharedMaterials.Length; foreach (var mt in r.sharedMaterials) if (mt != null) foreach (var ad in mt.GetTexturePropertyNames()) { var t = mt.GetTexture(ad); if (t != null) dk.Add(t); } }
                foreach (var t in dk) doku += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t); sb.AppendLine("bütçe " + (dolu ? "hepsi takılı" : "ürünsüz") + " · " + uc + " üçgen · " + ciz + " çizim · doku " + (doku / 1048576f).ToString("F1") + " MB"); if (dolu) yield return YakinNokta("g_hepsi_on", Kit.W(Court.MID, Court.NET + 3f, 0) + Vector3.up * .95f, SIRT_ON, 480, 600); Destroy(g); yield return null;
            }
            yaz(); foreach (var g in gizli) if (g != null) g.SetActive(true);
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; root.SahaDegisti(); root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = true; root.GirisAtla(); yield return Bekle(60);
            foreach (var a in SAPKA_YENI) { Ayar.KOZ[Kozmetik.SAPKA] = a; root.GorunumDegisti(); if (root.ekran != Ekran.Oyun) { root.StartMatch(false, false, false); root.GirisAtla(); } yield return Bekle(25); yield return Cek("m_" + a); } Ayar.KOZ[Kozmetik.SAPKA] = "yok"; root.GorunumDegisti();
            // Sırt, kol ve bel ürünleri de maç kamerasında: sıfır normal son işlemde siyah lekeye büyür, yalnız burada görünür (2026-12-23).
            for (int i = 0; i < SIRT_YENI.Length; i++) { Ayar.KOZ[Kozmetik.SIRT] = SIRT_YENI[i]; Ayar.KOZ[Kozmetik.KOL] = KOL_YENI[i % KOL_YENI.Length]; Ayar.KOZ[Kozmetik.BEL] = BEL_YENI[i % BEL_YENI.Length]; root.GorunumDegisti(); if (root.ekran != Ekran.Oyun) { root.StartMatch(false, false, false); root.GirisAtla(); } yield return Bekle(25); yield return Cek("n_" + SIRT_YENI[i] + "_" + Ayar.KOZ[Kozmetik.KOL] + "_" + Ayar.KOZ[Kozmetik.BEL]); }
            Ayar.KOZ[Kozmetik.SIRT] = Ayar.KOZ[Kozmetik.KOL] = Ayar.KOZ[Kozmetik.BEL] = "yok"; root.GorunumDegisti();
            botAcik = false; root.AnaMenu(); yield return Bekle(10); var ui = root.ui;
            if (ui != null && Ayar.gear != null) { ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_SAPKA); yield return Bekle(60); yield return Cek("h_dolap_izgara"); foreach (var a in new[] { "kep", "tavsan", "kurbaga" }) { ui.KarakterDene(Kozmetik.SAPKA, a); yield return Bekle(30); yield return Cek("h_dolap_" + a); } ui.KarakterDene(Kozmetik.SAPKA, null); }
            sb.AppendLine("bitti"); yaz();
        }
        IEnumerator SirtTuru()
        {
            var sb = new StringBuilder("=== sırt ürünleri (ekran/kisa-sirt)\n"); System.Action yaz = () => File.WriteAllText(Path.Combine(dir, "sirt.txt"), sb.ToString());
            yield return Cek("00_ilk_kare"); string sirt0 = Ayar.KOZ[Kozmetik.SIRT], tip0 = Ayar.KOZ[Kozmetik.TIP], sac0 = Ayar.KOZ[Kozmetik.SAC];
            var gizli = new List<GameObject>(); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.transform.parent == root.transform) { gizli.Add(pv.gameObject); pv.gameObject.SetActive(false); }
            var ar = Aci("arka", SIRT_ARKA); var on = Aci("on", SIRT_ON); var yn = Aci("yan", SIRT_YAN);
            foreach (var s in SIRT_YENI) yield return SirtFigur("a_" + s, "oyuncak", null, s, null, null, null, 0, sb, ar, yn, on);
            yaz();
            foreach (var t in new[] { "kadin", "guclu", "uzun" }) foreach (var s in new[] { "sovalye_pelerin", "ayi_pelerin", "melek_kanat", "tavus", "jetpack", "saz" }) yield return SirtFigur("b_" + t + "_" + s, "oyuncak", t, s, null, null, null, 0, sb, ar);
            yield return SirtFigur("b_kadin_golge", "oyuncak", "kadin", "golge_pelerin", null, null, null, 0, sb, ar, on);
            foreach (var m in new[] { "tuycuk", "kedi", "tavsan", "panda", "robot", "hamambocegi", "hamambocegi_erkek" }) if (Ayar.ModelVar(m)) foreach (var s in new[] { "sovalye_pelerin", "ejderha_kanat", "kaplumbaga" }) yield return SirtFigur("c_" + m + "_" + s, m, null, s, null, null, null, 0, sb, ar);
            yaz();
            foreach (var q in new[] { new[] { null, "atkuyrugu", "sovalye_pelerin" }, new[] { null, "orgu", "ayi_pelerin" }, new[] { null, "mullet", "golge_pelerin" }, new[] { "kadin", "sprint", "yildiz_pelerin" }, new[] { "kadin", "dalgali", "ayi_pelerin" }, new[] { "kadin", "iki_orgu", "melek_kanat" }, new[] { null, "rasta", "ruh_pelerin" } })
                yield return SirtFigur("d_sac_" + q[1] + "_" + q[2], "oyuncak", q[0], q[2], q[1], null, null, 0, sb, ar, yn);
            foreach (var q in new[] { new[] { "sovalye", "sovalye_pelerin" }, new[] { "kapson", "ayi_pelerin" }, new[] { "sombrero", "melek_kanat" } }) yield return SirtFigur("d_sapka_" + q[0], "oyuncak", null, q[1], null, q[0], null, 0, sb, ar, yn);
            foreach (var s in new[] { "sovalye_pelerin", "yarasa_kanat", "hediye_cuvali" }) foreach (var k in new[] { "smash", "jump", "rth", "bh_arka_clear", "bh_arka_smash", "lunge" }) yield return SirtFigur("e_" + s + "_" + k, "oyuncak", null, s, null, null, k, .5f, sb, ar);
            foreach (var g in gizli) if (g != null) g.SetActive(true); yaz();
            // Dolap vitrini: pelerin sırttan; dönüşten sonra oturuyor ve çizim duruyor mu
            var ui = root.ui;
            if (ui != null && Ayar.gear != null)
            {
                root.AnaMenu(); yield return Bekle(10); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_SAC); yield return Bekle(20);
                foreach (var s in new[] { "ayi_pelerin", "yildiz_pelerin", "kelebek_kanat", "tavus" })
                {
                    ui.KarakterDene(Kozmetik.SIRT, s); yield return Bekle(20); root.vitrin.a = 150; root.vitrin.v = 0; yield return Bekle(12); yield return Cek("f_dolap_" + s); sb.AppendLine("dolap " + s + " · " + SirtTani());
                    float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 15 && root.vitrin.Fig != null && root.vitrin.Fig.SirtCanli) yield return null; sb.AppendLine("  " + (Time.realtimeSinceStartup - t0).ToString("0.0") + " sn sonra uyudu" + (root.vitrin.Fig != null && root.vitrin.Fig.SirtCanli ? " HATA: uyumadı" : ""));
                }
                ui.KarakterDene(Kozmetik.SIRT, null); yield return Bekle(5);
            }
            yaz();
            yield return SirtRalli("sovalye_pelerin", true, sb); yaz(); yield return SirtRalli("ayi_pelerin", false, sb); yield return SirtRalli("yok", false, sb); yaz();
            // anlık tekrar ve maç sonu sevinci: yan ve ön kameralar
            Ayar.KOZ[Kozmetik.SIRT] = "golge_pelerin"; root.GorunumDegisti(); GameRoot.TekrarZorla = true; root.StartMatch(false, false, false); botAcik = true;
            {
                float t0 = Time.realtimeSinceStartup; var gorulen = new HashSet<string>(); while (!root.TekrarAktif && root.ekran == Ekran.Oyun && Time.realtimeSinceStartup - t0 < 300) { TekrarAvi(gorulen); yield return null; } SabitDt = 0; int n = 0;
                foreach (var e in new[] { .08f, .25f, .42f, .6f, .8f }) { float t1 = Time.realtimeSinceStartup; while (root.TekrarAktif && root.TekrarIlerleme < e && Time.realtimeSinceStartup - t1 < 60) yield return null; if (!root.TekrarAktif) break; yield return Cek("g_tekrar_" + (++n)); }
                sb.AppendLine("tekrar karesi " + n + " · hız sonra " + SirtAg.Hiz);
            }
            botAcik = false; GameRoot.TekrarZorla = false; root.AnaMenu(); yield return Bekle(10); yaz();
            foreach (var s in new[] { "ayi_pelerin", "ejderha_kanat" })
            {
                Ayar.KOZ[Kozmetik.SIRT] = s; root.GorunumDegisti(); root.StartMatch(false, false, false); botAcik = false; root.GirisAtla(); { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 4) yield return null; }
                var M = root.match; M.sc[0] = 11; M.sc[1] = 7; M.matchDone = true; M.between = true; M.betweenT = 1.4f; float ts = Time.realtimeSinceStartup; int son = -1, n = 0;
                while (Time.realtimeSinceStartup - ts < 40 && root.ekran == Ekran.Oyun) { int c = root.ZaferCekimNo; if (c != son) { son = c; n = 0; yield return Bekle(2); yield return Cek("h_sevinc_" + s + "_c" + c); } else if (++n == 14) yield return Cek("h_sevinc_" + s + "_c" + c + "_b"); yield return null; }
                root.AnaMenu(); yield return Bekle(10);
            }
            Ayar.KOZ[Kozmetik.SIRT] = sirt0; Ayar.KOZ[Kozmetik.TIP] = tip0; Ayar.KOZ[Kozmetik.SAC] = sac0; root.GorunumDegisti(); sb.AppendLine("bitti"); yaz();
        }
    }
}
