// Sırt ürünleri: pelerin, kanat, kuyruk ve taşınan eşyalar (2026-12-22, yasin: "Varolan … forma pelerin gibi kalitesiz olan itemlerin de
// kalitelerini artırmalısın"). Ağ Sprint gövdesinde modellendi (tool/karakter/sirt), Core/SirtKalip bedene uydurur; burada deri ağı kurulur:
// omuz ve yaka gövdenin kendi kemikleriyle bükülür, pelerinin eteği 20 yumuşak kemikle (SirtKumas), kanat iki menteşeyle hareket eder.
// Ürün başına tek malzeme, tek çizim; doku yalnız takılınca yüklenir. Işıma yok (yasin 19 Ara: ışık patlaması yok), "mistik" renkten okunur.
// Boy ve açıklık arkadan bakan maç kamerasına göre seçildi: etek diz üstünde biter, kanat kolun ve raketin yolundan geride durur.
// Dosyası BSA4 olmayan eski ürünler (Aksesuar.Sirt, BSA1) ve hayvan kuyruğu değişmedi. Yalnız görünüş; maçta hiçbir hesaba girmez.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class SirtAg
    {
        static readonly Dictionary<string, SirtKalip> kalip = new Dictionary<string, SirtKalip>();
        static readonly Dictionary<string, Material> mal = new Dictionary<string, Material>();
        class Uygun { public Mesh ag; public float[] dugum, mentese; }
        static readonly Dictionary<string, Uygun> uygun = new Dictionary<string, Uygun>();
        public static bool Var(string id) { return Oku(id) != null; }
        // Takılmayan ürünleri bırakır (2026-12-23, hız turu r792): önbellekler Dolap'ta bakılan her ürünün iki dokusunu, ağını ve kalıbını oyun kapanana dek
        // tutuyordu, bütün ürünlere bakınca 200 doku (+%8 bellek). Maç kurulurken perdenin arkasında (GameRoot.StartMatch), bellek uyarısında (Cokme) ve Dolap'ta
        // bakılan ürün ESIK'i geçince (Oku) çağrılır. Doku ve ağ hemen silinir: r805'te birikme bitti ama Dolap gezilirken en yüksek an düşmemişti, çünkü silme
        // maçın perdesini bekliyordu. Bir çizicide duran (malzeme adı "sirt_" + kimlik), giyili ya da o an okunan (ek) ürüne dokunulmaz.
        const int ESIK = 24; static int esik = ESIK;
        public static int Bosalt(string ek = null)
        {
            var kal = new HashSet<string>(Ayar.KOZ.Values); if (ek != null) kal.Add(ek); var ms = new List<Material>(); var doku = new HashSet<Texture>();
            foreach (var r in Resources.FindObjectsOfTypeAll<Renderer>()) { r.GetSharedMaterials(ms); foreach (var m in ms) if (m != null && m.name.StartsWith("sirt_", System.StringComparison.Ordinal)) { int b = m.name.IndexOf(' '); kal.Add(b < 0 ? m.name.Substring(5) : m.name.Substring(5, b - 5)); } }
            foreach (var a in new List<string>(ayak.Keys)) if (!kal.Contains(Kimlik(a))) { foreach (var m in ayak[a].mats) At(m, doku); Object.Destroy(ayak[a].mesh); ayak.Remove(a); }
            foreach (var m in new List<Mesh>(uzak.Keys)) if (m == null || !kal.Contains(Kimlik(m.name))) { Object.Destroy(uzak[m]); uzak.Remove(m); }
            Birak(mal, kal, doku); foreach (var a in new List<string>(uygun.Keys)) if (!kal.Contains(Kimlik(a))) { Object.Destroy(uygun[a].ag); uygun.Remove(a); }
            Birak(duz, kal, doku); SapkaAg.Bosalt(kal, doku); int n = 0, k = 0;
            foreach (var a in new List<string>(kalip.Keys)) if (kalip[a] != null) { if (kal.Contains(a)) k++; else { kalip.Remove(a); n++; } }   // null kalır: "bu ürün eski biçim" bilgisi
            foreach (var t in doku) if (t != null) Resources.UnloadAsset(t);
            esik = Mathf.Max(ESIK, k + 12); return n;
        }
        internal static string Kimlik(string anahtar) { int c = anahtar.IndexOf('|'); return c < 0 ? anahtar : anahtar.Substring(0, c); }
        static void At(Material m, HashSet<Texture> doku) { if (m == null) return; Kit.Paylasilan.Remove(m); foreach (var a in m.GetTexturePropertyNames()) { var t = m.GetTexture(a); if (t != null && t.name.StartsWith("sirt_", System.StringComparison.Ordinal)) doku.Add(t); } Object.Destroy(m); }
        internal static void Birak<T>(Dictionary<string, T> d, HashSet<string> kal, HashSet<Texture> doku) where T : Object { foreach (var a in new List<string>(d.Keys)) if (!kal.Contains(Kimlik(a))) { var m = d[a] as Material; if (m != null) At(m, doku); else Object.Destroy(d[a]); d.Remove(a); } }
        internal static SirtKalip Oku(string id)
        {
            if (!Aksesuar.Var(id)) return null; SirtKalip k; if (kalip.TryGetValue(id, out k)) return k;
            var ta = Resources.Load<TextAsset>("karakter/aks/" + id);
            if (ta != null)
            {
                var b = ta.bytes;
                if (b.Length > 4 && b[0] == 'B' && b[1] == 'S' && b[2] == 'A' && (b[3] == '4' || b[3] == '5')) try { k = SirtKalip.Oku(b); } catch (System.Exception e) { Debug.LogWarning("sırt " + id + ": " + e.Message); k = null; }
                Resources.UnloadAsset(ta);
            }
            if (k != null && !SirtBeden.Yuklu)
            {
                var tb = Resources.Load<TextAsset>("karakter/aks/sirt_beden"); if (tb == null) { Debug.LogWarning("sırt: sirt_beden yok"); return null; }
                SirtBeden.Yukle(tb.bytes); Resources.UnloadAsset(tb);
            }
            if (k != null) { int c = 0; foreach (var q in kalip.Values) if (q != null) c++; if (c >= esik) Bosalt(id); }
            kalip[id] = k; return k;
        }
        static Material Malzeme(string id)
        {
            Material m; if (mal.TryGetValue(id, out m) && m != null) return m;
            m = Kit.LitTex(Color.white, Resources.Load<Texture2D>("karakter/sirt_" + id), .22f); Kit.Bump(m, Resources.Load<Texture2D>("karakter/sirt_" + id + "_n")); m.name = "sirt_" + id; Kit.Paylas(m); mal[id] = m; return m;
        }
        // Çerçeveyi Aksesuar.Sirt ölçer (boşta klibinin ilk karesi): om iki üst kol ekleminin ortası, w omuz genişliği, gogus göğüs kemiği.
        public static Transform Kur(Transform model, Transform gogus, Vector3 om, Quaternion yon, float w, string id, string beden)
        {
            var k = Oku(id); var b = k == null ? null : SirtBeden.Bul(k.Tablo(beden)); if (b == null) return null;
            var kok = new GameObject("sirt").transform; kok.SetParent(gogus, true); kok.position = om; kok.rotation = yon; kok.localScale = Vector3.one * (w / Mathf.Max(1e-5f, gogus.lossyScale.x));
            int gn = SirtKalip.KEMIK.Length, yn = k.satir > 0 ? (k.satir + 1) * SirtKalip.SUTUN : k.kanat > 0 || k.tur == 3 ? 2 : 0; var kemik = new Transform[gn + yn]; var M0 = kok.localToWorldMatrix;
            var ad = new Dictionary<string, Transform>(); foreach (var t in model.GetComponentsInChildren<Transform>(true)) { string s = t.name.ToLowerInvariant(); if (!s.Contains("__") && !ad.ContainsKey(s)) ad[s] = t; }
            var bag = new Matrix4x4[gn + yn]; Transform x;
            for (int i = 0; i < gn; i++) { kemik[i] = i > 0 && ad.TryGetValue(SirtKalip.KEMIK[i], out x) ? x : kok; bag[i] = i > 0 ? kemik[i].worldToLocalMatrix * M0 : Matrix4x4.identity; }
            var pv = model.GetComponentInParent<PlayerView>(); bool sol = pv != null && pv.Solak, cevir = sol && k.satir == 0 && k.kanat == 0 && k.tur != 3; string an = id + "|" + b.ad + (cevir ? "|ters" : sol ? "|sol" : ""); Uygun u;   // solağın kurulum duruşu ayna: bağ matrisleri ayrı, ağ paylaşılmaz. Çapraz taşınan eşya (raket çantası, saz, süpürge) da ayna: üst ucu raket omzuna değil öbür omza gelir (dokularda yazı yok)
            if (!uygun.TryGetValue(an, out u) || u.ag == null) { u = new Uygun(); u.ag = Ag(k, b, u, cevir); u.ag.name = an; uygun[an] = u; }
            for (int i = 0; i < yn; i++)
            {
                if (k.tur == 3) { kemik[gn + i] = ad.TryGetValue(i == 0 ? "thigh_l" : "thigh_r", out x) ? x : kemik[gn - 1]; bag[gn + i] = kemik[gn + i].worldToLocalMatrix * M0; continue; }   // etek ucu uyluğu izler: koşu ve hamlede bacak eteğin içinden çıkmaz
                var t = new GameObject("sirt_y" + i).transform; t.SetParent(kok, false);
                if (k.satir > 0) { t.localPosition = V(u.dugum, i); t.localRotation = SirtHareket.Duzen(u.dugum, i, k.satir); }
                else t.localPosition = new Vector3((i == 0 ? -1 : 1) * u.mentese[0], u.mentese[1], u.mentese[2]);
                kemik[gn + i] = t; bag[gn + i] = Matrix4x4.TRS(t.localPosition, t.localRotation, Vector3.one).inverse;
            }
            u.ag.bindposes = bag;   // modelin yerinden bağımsız: aynı bedende her kurulumda aynı matrisler
            // Ağ modelin altında değil yanında: PlayerView ve Aksesuar modelin deri ağlarını (gövde ölçüsü, boya, dik duruş) dolaşır, pelerin onlara karışmasın.
            var g = new GameObject("sirt_ag"); g.transform.SetParent(model.parent != null ? model.parent : model, false); g.layer = model.gameObject.layer;
            var r = g.AddComponent<SkinnedMeshRenderer>(); r.sharedMesh = u.ag; r.bones = kemik; r.rootBone = kok; r.sharedMaterial = Malzeme(id); r.quality = SkinQuality.Bone4; r.updateWhenOffscreen = false; r.skinnedMotionVectors = false;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; var lb = u.ag.bounds; if (k.satir > 0) { lb.Encapsulate(lb.min - new Vector3(.15f, .05f, .5f)); lb.Encapsulate(lb.max + new Vector3(.15f, 0, 0)); } else lb.Expand(.1f); r.localBounds = lb;
            if (k.satir > 0 && b.Kilifli) KabukIc(model);
            if (yn > 0 && k.tur != 3) { var h = kok.gameObject.AddComponent<SirtHareket>(); h.Kur(k, b, u.dugum, kemik, bag, ad, model, w, r); }
            return kok;
        }
        // Hamamböceğinde pelerin: sert kanat kılıfı içeri alınır (KarakterImport.KabukIc). Geriye yaslanınca pelerinin arkasından çıkıyordu (2026-12-24, r953).
        static void KabukIc(Transform model)
        {
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { int i = r.sharedMesh != null ? r.sharedMesh.GetBlendShapeIndex("kabuk_ic") : -1; if (i >= 0) r.SetBlendShapeWeight(i, 100); }
        }
        // Ayakkabı (tür 4; tool/karakter/sirt/ayak*.py): çerçeveyi, bacağa uydurmayı ve konçu Aksesuar.Ayak kurar, burası ağı ve malzemeyi verir.
        // Ekipman ayakkabısında (ayk_*) ilk alt ağ saya: seçili ayakkabı rengiyle çarpılır, taban, topuk ve bağcık kendi renginde kalır.
        static readonly Dictionary<string, Aksesuar.HazirVeri> ayak = new Dictionary<string, Aksesuar.HazirVeri>();
        public static Aksesuar.HazirVeri Ayak(string id, Color? renk = null)
        {
            var k = Oku(id); if (k == null || k.tur != 4) return null; if (k.boyali == 0) renk = null;
            string an = renk.HasValue ? id + "|" + ColorUtility.ToHtmlStringRGB(renk.Value) : id; Aksesuar.HazirVeri h; if (ayak.TryGetValue(an, out h) && h.mesh != null && h.mats[0] != null) return h;
            Aksesuar.HazirVeri asil = null; if (an != id) asil = Ayak(id);
            var m = asil != null ? asil.mesh : AyakAgi(k, id); var t = Resources.Load<Texture2D>("karakter/sirt_" + id); var nm = Resources.Load<Texture2D>("karakter/sirt_" + id + "_n");
            System.Func<Color, Material> yap = c => { var q = Kit.LitTex(c, t, k.parlak); Kit.Bump(q, nm); q.name = "sirt_" + id; Kit.Paylas(q); return q; };
            h = new Aksesuar.HazirVeri { mesh = m, tur = 4, konc = m.boneWeights.Length > 0, mats = k.boyali > 0 ? new[] { yap(renk ?? Color.white), asil != null ? asil.mats[1] : yap(Color.white) } : new[] { yap(Color.white) } };
            ayak[an] = h; return h;
        }
        static Mesh AyakAgi(SirtKalip k, string id)
        {
            var v = new Vector3[k.n]; var nr = new Vector3[k.n]; var uv = new Vector2[k.n]; var bw = new BoneWeight[k.n]; bool konc = false;
            for (int i = 0; i < k.n; i++)
            {
                v[i] = V(k.v, i); nr[i] = V(k.nr, i).normalized; uv[i] = new Vector2(k.uv[i * 2], k.uv[i * 2 + 1]);
                float w = v[i].z < .02f ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.42f, .58f, v[i].y)) : 0; if (w > .9f) konc = true; bw[i] = new BoneWeight { boneIndex0 = 0, boneIndex1 = 1, weight0 = 1 - w, weight1 = w };   // Aksesuar.Coz ile aynı: bileğin üstü baldırı izler
            }
            var m = new Mesh { name = id + "|ayak" }; m.vertices = v; m.normals = nr; m.uv = uv; AltAg(m, k.ucgen, k.boyali); m.RecalculateTangents(); if (konc) { m.boneWeights = bw; m.bindposes = new[] { Matrix4x4.identity, Matrix4x4.identity }; } m.RecalculateBounds(); return m;
        }
        internal static void AltAg(Mesh m, int[] t, int boyali)
        {
            if (boyali == 0) { m.triangles = t; return; }
            var a = new int[boyali * 3]; var b = new int[t.Length - a.Length]; System.Array.Copy(t, a, a.Length); System.Array.Copy(t, a.Length, b, 0, b.Length); m.subMeshCount = 2; m.SetTriangles(a, 0); m.SetTriangles(b, 1);
        }
        // Kol eşyası (tür 2): kemiksiz düz ağ, çerçeveyi Aksesuar.Kol kurar. Aynı biçim ve doku yolu.
        static readonly Dictionary<string, Mesh> duz = new Dictionary<string, Mesh>();
        public static GameObject Duz(Transform kok, string id)
        {
            var k = Oku(id); if (k == null) return null; Mesh m;
            if (!duz.TryGetValue(id, out m) || m == null)
            {
                var v = new Vector3[k.n]; var nr = new Vector3[k.n]; var uv = new Vector2[k.n]; for (int i = 0; i < k.n; i++) { v[i] = V(k.v, i); nr[i] = V(k.nr, i).normalized; uv[i] = new Vector2(k.uv[i * 2], k.uv[i * 2 + 1]); }
                m = new Mesh { name = id }; m.vertices = v; m.normals = nr; m.uv = uv; m.triangles = k.ucgen; m.RecalculateTangents(); m.RecalculateBounds(); duz[id] = m;
            }
            return Kit.MeshObj("aks", kok, m, Malzeme(id), true);
        }
        internal static Vector3 V(float[] a, int i) { return new Vector3(a[i * 3], a[i * 3 + 1], a[i * 3 + 2]); }
        // Ayna eş kemik (SirtKalip.KEMIK: 1-2 köprücük, 3-4 üst kol).
        static int Es(int i) { return i == 1 || i == 3 ? i + 1 : i == 2 || i == 4 ? i - 1 : i; }
        static int[] TersSarim(int[] t) { t = (int[])t.Clone(); for (int i = 0; i + 2 < t.Length; i += 3) { int q = t[i + 1]; t[i + 1] = t[i + 2]; t[i + 2] = q; } return t; }
        static Mesh Ag(SirtKalip k, SirtBeden b, Uygun u, bool cevir)
        {
            var o = k.Uydur(b, out u.dugum, out u.mentese); int n = k.n; var v = new Vector3[n]; var nr = new Vector3[n]; var uv = new Vector2[n]; var bw = new BoneWeight[n];
            for (int i = 0; i < n; i++)
            {
                v[i] = V(o, i); nr[i] = V(k.nr, i).normalized; uv[i] = new Vector2(k.uv[i * 2], k.uv[i * 2 + 1]); int j = i * 4;
                bw[i] = new BoneWeight { boneIndex0 = k.kemik[j], boneIndex1 = k.kemik[j + 1], boneIndex2 = k.kemik[j + 2], boneIndex3 = k.kemik[j + 3], weight0 = k.agirlik[j], weight1 = k.agirlik[j + 1], weight2 = k.agirlik[j + 2], weight3 = k.agirlik[j + 3] };
                if (cevir) { v[i].x = -v[i].x; nr[i].x = -nr[i].x; bw[i].boneIndex0 = Es(bw[i].boneIndex0); bw[i].boneIndex1 = Es(bw[i].boneIndex1); bw[i].boneIndex2 = Es(bw[i].boneIndex2); bw[i].boneIndex3 = Es(bw[i].boneIndex3); }
            }
            var m = new Mesh(); m.vertices = v; m.normals = nr; m.uv = uv; m.triangles = cevir ? TersSarim(k.Ucgen(b)) : k.Ucgen(b); m.boneWeights = bw; m.RecalculateTangents(); m.RecalculateBounds(); return m;
        }
        // Rallide çizilen seyrek eş (üçgenlerin ~%50'si, tool/karakter/sirt/sade_denetle.py; PlayerView.UrunSade ister). Yalnız kullanılan köşeler taşınır, deri ve bağlama aynı kalır.
        static readonly Dictionary<Mesh, Mesh> uzak = new Dictionary<Mesh, Mesh>();
        public static Mesh Uzak(Mesh m)
        {
            Mesh u; if (m == null) return null; if (uzak.TryGetValue(m, out u) && u != null) return u;
            int c = m.name.IndexOf('|'); SirtKalip k; if (!kalip.TryGetValue(c < 0 ? m.name : m.name.Substring(0, c), out k) || k == null || k.uzak == null || k.n != m.vertexCount || !m.isReadable) return null;
            // Yakın ağda bilerek düşürülen üçgen (SapkaAg.Yap: kısalan çarşafın alt şeridi) uzakta da çizilmez.
            var acik = new bool[k.n]; for (int s = 0; s < m.subMeshCount; s++) { var g = m.GetTriangles(s); for (int i = 0; i + 2 < g.Length; i += 3) if (g[i] != g[i + 1]) { acik[g[i]] = acik[g[i + 1]] = acik[g[i + 2]] = true; } }
            var no = new int[k.n]; var sec = new List<int>(); var t = new int[k.uzak.Length]; for (int i = 0; i < t.Length; i++) { int v = k.uzak[i]; if (no[v] == 0) { sec.Add(v); no[v] = sec.Count; } t[i] = no[v] - 1; }
            for (int i = 0; i + 2 < t.Length; i += 3) if (!acik[k.uzak[i]] || !acik[k.uzak[i + 1]] || !acik[k.uzak[i + 2]]) t[i + 1] = t[i + 2] = t[i];
            if (m.name.EndsWith("|ters")) t = TersSarim(t);
            var v0 = m.vertices; var n0 = m.normals; var u0 = m.uv; var t0 = m.tangents; var b0 = m.boneWeights; if (b0.Length == 0) b0 = new BoneWeight[v0.Length]; int n = sec.Count; var v1 = new Vector3[n]; var n1 = new Vector3[n]; var u1 = new Vector2[n]; var t1 = new Vector4[n]; var b1 = new BoneWeight[n];
            for (int i = 0; i < n; i++) { int j = sec[i]; v1[i] = v0[j]; n1[i] = n0[j]; u1[i] = u0[j]; t1[i] = t0[j]; b1[i] = b0[j]; }
            u = new Mesh { name = m.name + "|uzak" }; u.vertices = v1; u.normals = n1; u.uv = u1; u.tangents = t1; if (m.bindposes.Length > 0) { u.boneWeights = b1; u.bindposes = m.bindposes; } AltAg(u, t, m.subMeshCount > 1 ? k.uzakBoyali : 0); u.RecalculateBounds(); u.UploadMeshData(true) /* bellekteki ikinci kopya bırakılır, sade ağ bir daha okunmaz */; uzak[m] = u; return u;
        }
        // Tekrar ağır çekimi: kumaşın zamanı gövdeninkiyle aynı aksın (GameRoot.TekrarOynat yazar). Kesme: çekim değişti, kumaş yeni poza oturur.
        public static float Hiz = 1; public static int Kesme;
        // Ekran turu ölçümü: kumaşın kare başına işlemci süresi
        public static double TaniMs; public static int TaniKare;
    }

    // Yumuşak kemikler: poz bütün korumalarıyla kurulduktan (GameRoot.Update) sonra, çizimden önce. Hareketi azalt açıkken rüzgâr ve savrulma yok.
    [DefaultExecutionOrder(60)]
    public class SirtHareket : MonoBehaviour
    {
        const float UYKU = 1.2f;   // gövde bu kadar süre hiç kıpırdamadıysa hesap durur (Dolap vitrini, menüler)
        static readonly string[] UZUV = { "thigh_l", "calf_l", "thigh_r", "calf_r", "calf_l", "foot_l", "calf_r", "foot_r", "upperarm_l", "lowerarm_l", "upperarm_r", "lowerarm_r", "lowerarm_l", "hand_l", "lowerarm_r", "hand_r" };
        SirtKalip k; SirtKumas kumas; Transform[] kemik, uc; Matrix4x4[] bag; Quaternion[] duzen; float[] dugum; Transform raket, gogus, legen; Matrix4x4 gogusBag, legenBag; Vector3 raketUc; float w; bool ilk = true; int kesme; Renderer ciz;
        float durgun; Vector3 sonYer; Quaternion sonYon; float sonUzuv;
        public bool Canli { get { return enabled && durgun < UYKU; } }
        static readonly int C = SirtKalip.SUTUN;

        // Düğümün ekseni: aşağı komşudan yukarı komşuya y, sağ-sol komşular x (kumas.py cer ile aynı).
        public static Quaternion Duzen(float[] a, int i, int R)
        {
            int r = i / C, c = i % C; var y = SirtAg.V(a, Mathf.Max(r - 1, 0) * C + c) - SirtAg.V(a, Mathf.Min(r + 1, R) * C + c); var x = SirtAg.V(a, r * C + Mathf.Min(c + 1, C - 1)) - SirtAg.V(a, r * C + Mathf.Max(c - 1, 0));
            y.Normalize(); x = (x - y * Vector3.Dot(x, y)).normalized; var z = Vector3.Cross(x, y); return z.sqrMagnitude < .5f ? Quaternion.identity : Quaternion.LookRotation(z, y);
        }
        public void Kur(SirtKalip kalip, SirtBeden b, float[] dug, Transform[] kemikler, Matrix4x4[] baglar, Dictionary<string, Transform> ad, Transform model, float omuz, Renderer r)
        {
            k = kalip; kemik = kemikler; bag = baglar; w = omuz; dugum = dug; ciz = r; gogus = transform.parent; gogusBag = gogus.worldToLocalMatrix * transform.localToWorldMatrix; kesme = SirtAg.Kesme; if (k.satir == 0) return;
            legen = kemik[8]; legenBag = bag[8]; uc = new Transform[UZUV.Length]; for (int i = 0; i < uc.Length; i++) { Transform t; uc[i] = ad.TryGetValue(UZUV[i], out t) ? t : gogus; }
            duzen = new Quaternion[(k.satir + 1) * C]; for (int i = 0; i < duzen.Length; i++) duzen[i] = Duzen(dug, i, k.satir);
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) { if (raket == null && t.name.StartsWith("raket_pivot")) raket = t; }
            if (raket != null) foreach (var t in raket.GetComponentsInChildren<Renderer>(true)) if (t.name.StartsWith("raket_kafa")) { raketUc = raket.InverseTransformPoint(t.bounds.center); break; }
            kumas = new SirtKumas(dug, b, w); Otur();
        }
        static SirtM S(Matrix4x4 m) { return new SirtM { xx = m.m00, xy = m.m10, xz = m.m20, yx = m.m01, yy = m.m11, yz = m.m21, zx = m.m02, zy = m.m12, zz = m.m22, px = m.m03, py = m.m13, pz = m.m23 }; }
        static void Yaz(float[] a, int i, Vector3 v) { a[i] = v.x; a[i + 1] = v.y; a[i + 2] = v.z; }
        Matrix4x4 Kemik(int i) { return i == 0 ? gogus.localToWorldMatrix * gogusBag : kemik[i].localToWorldMatrix * bag[i]; }
        void Girdi()
        {
            for (int c = 0; c < C; c++) { int a = k.ustKemik[c * 2], b = k.ustKemik[c * 2 + 1]; float u = k.ustPay[c * 2 + 1]; var d = SirtAg.V(dugum, c); var p = Kemik(a).MultiplyPoint3x4(d); if (u > .001f) p = Vector3.Lerp(p, Kemik(b).MultiplyPoint3x4(d), u); Yaz(kumas.capa, c * 3, p); }
            for (int i = 0; i < uc.Length; i += 2) { Vector3 p = uc[i].position, q = uc[i + 1].position; if (i >= 12) q += (q - p) * .55f; Yaz(kumas.uzuv, i * 3, p); Yaz(kumas.uzuv, i * 3 + 3, q); }   // ön kol eli de örter
            int o = uc.Length * 3; if (raket != null) { Yaz(kumas.uzuv, o, raket.position); Yaz(kumas.uzuv, o + 3, raket.TransformPoint(raketUc)); } else { Yaz(kumas.uzuv, o, uc[15].position); Yaz(kumas.uzuv, o + 3, uc[15].position); }
        }
        void Otur()
        {   // yeni poz (kurulum, sahneye konma, ışınlanma, tekrar çekimi): savrulmadan, asılı durduğu yerden başlar
            Girdi(); var g = S(Kemik(0)); var l = S(legen.localToWorldMatrix * legenBag); kumas.Basla(g, l); for (int i = 0; i < 16; i++) kumas.Adim(g, l, 1f / 60, true); Dagit();
        }
        void Dagit()
        {
            float o = transform.lossyScale.x / w; bool ol = Mathf.Abs(o - 1) > .001f;   // Dolap'ta "giydim" anı (Vitrin.Belir): etek yakadan uzayarak oturur
            for (int c = 0; c < C; c++)
            {
                int a = k.ustKemik[c * 2], b = k.ustKemik[c * 2 + 1]; float u = k.ustPay[c * 2 + 1]; var q = Kemik(a).rotation; if (u > .001f) q = Quaternion.Slerp(q, Kemik(b).rotation, u);
                kemik[9 + c].SetPositionAndRotation(SirtAg.V(kumas.p, c), q * duzen[c]);
            }
            for (int i = C; i < duzen.Length; i++) { var p = SirtAg.V(kumas.p, i); if (ol) p = Vector3.LerpUnclamped(SirtAg.V(kumas.p, i % C), p, o); kemik[9 + i].SetPositionAndRotation(p, Duzen(kumas.p, i, k.satir)); }
        }
        void LateUpdate()
        {
            float dt = (EkranTuru.Acik && EkranTuru.SabitDt > 0 ? EkranTuru.SabitDt : Mathf.Min(.05f, Time.unscaledDeltaTime)) * SirtAg.Hiz;
            var y = gogus.position; var q = gogus.rotation; bool kesildi = ilk || kesme != SirtAg.Kesme; kesme = SirtAg.Kesme;
            float uz = 0; if (kumas != null) for (int i = 1; i < uc.Length; i += 2) { var p = uc[i].position; uz += p.x * (i + 1) + p.y * (i + 2) + p.z * (i + 3); }
            if (kesildi || (y - sonYer).sqrMagnitude > 1e-9f || Quaternion.Angle(q, sonYon) > .05f || Mathf.Abs(uz - sonUzuv) > 1e-3f || Mathf.Abs(transform.lossyScale.x / w - 1) > .001f) durgun = 0; else durgun += Mathf.Min(.05f, Time.unscaledDeltaTime);   // kumaşın saatiyle aynı: tek uzun karede (takılma, uygulamaya dönüş) havada donmasın
            var hiz = kesildi || dt <= 0 ? Vector3.zero : (y - sonYer) / dt; if (hiz.sqrMagnitude > 2500 * w * w) hiz = Vector3.zero; sonYer = y; sonYon = q; sonUzuv = uz; ilk = false;
            if (durgun >= UYKU && !kesildi) return;
            if (kumas == null) { Kanat(hiz, dt); return; }
            System.Diagnostics.Stopwatch sw = EkranTuru.Acik ? System.Diagnostics.Stopwatch.StartNew() : null;
            if (kesildi) Otur(); else { Girdi(); if (kumas.Adim(S(Kemik(0)), S(legen.localToWorldMatrix * legenBag), dt, Ayar.reduce)) Dagit(); else Otur(); }
            if (sw != null) { SirtAg.TaniMs += sw.Elapsed.TotalMilliseconds; SirtAg.TaniKare++; }
        }

        // Kanat ve kuyruk: iki menteşe, yay. Koşarken geriye toplanır, düşerken yukarı açılır, dururken nefes gibi çırpar.
        float ga, gh, ya, yh, za, zh, faz;
        static void Yay(ref float a, ref float h, float hedef, float dt) { h += (80 * (hedef - a) - 12 * h) * dt; a += h * dt; }
        void Kanat(Vector3 hiz, float dt)
        {
            if (Ayar.reduce) { kemik[9].localRotation = kemik[10].localRotation = Quaternion.identity; return; }
            if (dt <= 0) return; dt = Mathf.Min(dt, 1f / 30); var yerel = Quaternion.Inverse(transform.rotation) * hiz / w; float ileri = yerel.z, yan = yerel.x, dik = hiz.y / w; bool kelebek = k.kanat == 3;
            faz += dt * (kelebek ? 4.2f : 2.1f) * (1 + Mathf.Min(1.2f, Mathf.Abs(ileri) * .12f)); if (faz > 6.2831853f) faz -= 6.2831853f; float cirp = Mathf.Sin(faz) * (kelebek ? 7f : 3f);
            Yay(ref ga, ref gh, Mathf.Clamp(ileri * 2.2f, -3f, 16f), dt); Yay(ref ya, ref yh, Mathf.Clamp(-dik * 2.4f, -9f, 14f), dt); Yay(ref za, ref zh, Mathf.Clamp(-yan * 1.6f, -8f, 8f), dt);
            if (k.kanat == 2) { var t = Quaternion.Euler(-Mathf.Clamp(ga * .6f + ya * .3f, -4f, 10f), 0, za + cirp * .25f); kemik[9].localRotation = t * Quaternion.Euler(0, 0, cirp * .3f); kemik[10].localRotation = t * Quaternion.Euler(0, 0, -cirp * .3f); return; }
            for (int i = 0; i < 2; i++) { float s = i == 0 ? -1 : 1; kemik[9 + i].localRotation = Quaternion.Euler(0, s * (ga + (kelebek ? cirp : cirp * .4f) + (kelebek ? 4f : 0)), s * (ya + (kelebek ? 0 : cirp)) + za * .4f); }
        }
        void OnDestroy() { if (ciz != null) Destroy(ciz.gameObject); }
    }
}
