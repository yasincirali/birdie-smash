// Yüz ürünleri (2026-12-22, yasin: "Varolan bıyık sakal yüz itemlerini ... kaltesix olan itemlerin de kalitelerini artırmalısın"): bıyık,
// sakal, gözlük, maske, bant ve yüz boyası. Eski parçalar küp ve kapsülden kuruluyordu ya da dokusuz, köşeli ağlardı (BSA1); yüze göre
// değil birim başa göre durdukları için havada kalıyor, gözün içine giriyor, ağız açılınca yerinde kalıyordu.
// Yeni ürün Sprint'in yüzünde bir kez modellenir (tool/karakter/sprint/yuz_urun/urunler.py, metre, başın dinlenme uzayı) ve burada:
//   yer    : kafa bandı ağının bindpose'uyla başa oturur; işaret noktalarından kurulan çerçevedeki ~1 cm kayma ve eğim yoktur (Yer);
//   beden  : yüz yüzeyi farkı kadar taşınır (yuz_alan.bytes, tool/karakter/sprint/yuz_urun/alan.py): bıyık her bedende burunla dudak
//            arasında, boya tende kalır; gözlük bükülmez, göz aralığına göre ölçeklenir, sapı kulağa gider;
//   mimik  : Sprint yüzünün şekil anahtarları varsa aynı adlı anahtarlar ürüne de kurulur (ten, üst dudak, alt dudak, kaş alanı) ve YuzTakip
//            ağırlıkları yüzden kopyalar: ağız açılınca sakal çeneyle iner, bıyık üst dudakta kalır, gür kaş kaşla kalkar.
// Yalnız görünüş; maçta hiçbir hesaba girmez. Dosya biçimi BSA4 (kit.py yaz; beşinci bayt öbür ağlardaki gibi tur, 0 = baş).
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class YuzAg
    {
        class Mal { public int tur; public Color renk; public float a, parlak, metal, isi; }
        class Veri { public Vector3[] v, n; public Vector2[] uv, ornek; public byte[] kat, goz; public int[][] t, u; public Mal[] mal; }
        static readonly Dictionary<string, Veri> veri = new Dictionary<string, Veri>();
        static readonly Dictionary<string, Mesh> ag = new Dictionary<string, Mesh>();
        static readonly Dictionary<string, Material> malzeme = new Dictionary<string, Material>();
        const float AZ0 = -180, AZ1 = 180, YB0 = .60f, YB1 = .96f;   // örnek noktasının aralığı (kit.py)
        // Ortam yansıması olmayan sahnede tam metal siyaha döner: metallik burada kısılır, rengi ışık taşır.
        const float METAL = .12f;

        // model: figür, kafa: baş kemiği, prefab: FBX adı (oyuncak_guclu, kedi…). yedek: bandı ölçülemeyen modelde (Tüycük) birim baş çerçevesi.
        // Dönüş: false = bu ürünün yeni dosyası yok (çağıran eski yola düşer).
        public static bool Kur(Transform model, Transform kafa, Transform kok, Vector3 ileri, Vector3 dikey, string id, string prefab, Color forma, Color? sac, Transform yedek)
        {
            var d = Oku(id); if (d == null) return false;
            BedenVeri b = null; AlanOku(); if (prefab != null) bedenler.TryGetValue(prefab, out b);
            var g = new GameObject("yuz_urun"); var t = g.transform; Vector3 p; Quaternion q; float s;
            bool yerli = false;
            if (b != null && Yer(model, kafa, ileri, dikey, b, out p, out q, out s)) { yerli = true; t.SetParent(kok, false); t.position = p; t.rotation = q; t.localScale = Vector3.one * (s / Mathf.Max(1e-5f, kok.lossyScale.x)); }
            else
            {   // birim baş çerçevesi: Sprint'in ölçüsüyle (oyuncak_clips.json bant) metre → birim
                BedenVeri o; if (!bedenler.TryGetValue("oyuncak", out o)) { Object.Destroy(g); return false; } b = o; var ol = new Vector3(.1267f, .1412f, .1480f); var m = SacAg.Merkez("oyuncak");
                t.SetParent(yedek != null ? yedek : kok, false); t.localScale = new Vector3(1 / ol.x, 1 / ol.y, 1 / ol.z); t.localPosition = m - new Vector3(o.bant.x / ol.x, o.bant.y / ol.y, o.bant.z / ol.z);
            }
            var yuz = Yuz(model); string k = id + "|" + b.ad + (yuz != null ? "|m" : ""); Mesh me; if (!ag.TryGetValue(k, out me) || me == null) { me = Yap(d, b, yuz != null); me.name = id; ag[k] = me; }
            var ms = new Material[d.mal.Length]; for (int i = 0; i < ms.Length; i++) ms[i] = Malzeme(d.mal[i], forma, sac);
            Renderer rd; Transform[] kemik = null; Matrix4x4[] bagla = null;
            if (b.ad == GOVDE_YUZ && yerli) GovdeKemik(model, kafa, t, out kemik, out bagla);
            if (kemik != null)
            {
                if (me.bindposes.Length == 0) { me.bindposes = bagla; me.boneWeights = GovdeAgirlik(me); }
                var sm = g.AddComponent<SkinnedMeshRenderer>(); sm.sharedMesh = me; sm.bones = kemik; sm.rootBone = kemik[0]; var kt = me.bounds; var kb = new Bounds(bagla[0].MultiplyPoint3x4(kt.center), Vector3.zero);
                for (int i = 0; i < 8; i++) kb.Encapsulate(bagla[0].MultiplyPoint3x4(kt.center + Vector3.Scale(kt.extents * 1.3f, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i >> 1 & 2) - 1)))); sm.localBounds = kb; rd = sm;
            }
            else if (yuz != null && me.blendShapeCount > 0)
            {
                var sm = g.AddComponent<SkinnedMeshRenderer>(); sm.sharedMesh = me; var kutu = me.bounds; kutu.Expand(.08f); sm.localBounds = kutu; sm.updateWhenOffscreen = false; rd = sm;
                g.AddComponent<YuzTakip>().Bagla(yuz, sm);
            }
            else { g.AddComponent<MeshFilter>().sharedMesh = me; rd = g.AddComponent<MeshRenderer>(); }
            rd.sharedMaterials = ms; rd.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; return true;
        }
        public static bool Var(string id) { return Oku(id) != null; }
        // Rallide çizilen seyrek eş (2026-12-23): Noel sakalı tek başına 8 bin üçgendi, figürün en pahalı parçası. Liste ürünün kendi köşelerini kullanır
        // (tool/karakter/sprint/yuz_urun/sade_yuz.py, maçtaki boyda ölçülür); yalnız kullanılan köşeler taşınır, mimik anahtarları ve deri aynı sırada kalır.
        static readonly Dictionary<Mesh, Mesh> uzak = new Dictionary<Mesh, Mesh>();
        public static Mesh Uzak(Mesh m)
        {
            Mesh x; Veri d; if (m == null) return null; if (uzak.TryGetValue(m, out x) && x != null) return x;
            if (!veri.TryGetValue(m.name, out d) || d == null || d.u == null || d.v.Length != m.vertexCount || d.t.Length != m.subMeshCount || !m.isReadable) return null;
            var no = new int[d.v.Length]; var sec = new List<int>(); var t = new int[d.u.Length][];
            for (int j = 0; j < t.Length; j++) { t[j] = new int[d.u[j].Length]; for (int i = 0; i < t[j].Length; i++) { int k = d.u[j][i]; if (no[k] == 0) { sec.Add(k); no[k] = sec.Count; } t[j][i] = no[k] - 1; } }
            x = new Mesh(); x.name = m.name + "|uzak"; x.vertices = Sec(m.vertices, sec); x.normals = Sec(m.normals, sec); x.uv = Sec(m.uv, sec); if (m.tangents.Length > 0) x.tangents = Sec(m.tangents, sec);
            if (m.bindposes.Length > 0) { x.bindposes = m.bindposes; x.boneWeights = Sec(m.boneWeights, sec); }
            x.subMeshCount = t.Length; for (int j = 0; j < t.Length; j++) x.SetTriangles(t[j], j, false); x.bounds = m.bounds; var f = new Vector3[d.v.Length];
            for (int i = 0; i < m.blendShapeCount; i++) { m.GetBlendShapeFrameVertices(i, 0, f, null, null); x.AddBlendShapeFrame(m.GetBlendShapeName(i), 100, Sec(f, sec), null, null); }
            x.UploadMeshData(true); uzak[m] = x; return x;
        }
        static T[] Sec<T>(T[] a, List<int> s) { var o = new T[s.Count]; for (int i = 0; i < o.Length; i++) o[i] = a[s[i]]; return o; }

        // Bandın bindpose'u ağ uzayını baş kemiğine bağlar: ağ uzayının eksenleri figürün sağ/yukarı/ön yönlerine en yakın olanlarla eşlenir
        // (içe aktarma x'i çevirir), ölçek ve köken bant kutusundan gelir. Pozdan bağımsızdır.
        static bool Yer(Transform model, Transform kafa, Vector3 ileri, Vector3 dikey, BedenVeri b, out Vector3 p, out Quaternion q, out float s)
        {
            p = Vector3.zero; q = Quaternion.identity; s = 1;
            foreach (var sk in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (PlayerView.Etiket(sk.gameObject.name) != "bant" || sk.sharedMesh == null) continue;
                var bp = sk.sharedMesh.bindposes; var bn = sk.bones;
                for (int i = 0; i < bn.Length && i < bp.Length; i++)
                {
                    if (bn[i] != kafa) continue; var w = kafa.localToWorldMatrix * bp[i]; var kutu = sk.sharedMesh.bounds;
                    float uy, uz; Vector3 yy = Eksen(w, dikey, kutu.size, out uy), zz = Eksen(w, ileri, kutu.size, out uz);
                    if (uy < 1e-5f || uz < 1e-5f || Mathf.Abs(Vector3.Dot(yy.normalized, zz.normalized)) > .2f) return false;
                    s = (uy / b.boy.y + uz / b.boy.z) * .5f; if (Mathf.Abs(uy / b.boy.y - uz / b.boy.z) > .12f * s) { Debug.LogWarning("yüz ürünü yeri: bant ölçüsü tutmadı " + b.ad + " " + uy / b.boy.y + " " + uz / b.boy.z); return false; }
                    q = Quaternion.LookRotation(zz.normalized, yy.normalized); p = w.MultiplyPoint3x4(kutu.center) - q * (b.bant * s); return true;
                }
            }
            return false;
        }
        static Vector3 Eksen(Matrix4x4 w, Vector3 yon, Vector3 boy, out float uzun)   // yön'e en yakın ağ ekseni (dünyada) ve kutunun o yöndeki dünya boyu
        {
            Vector3 en = Vector3.zero; float iyi = 0; uzun = 0;
            for (int k = 0; k < 3; k++)
            {
                var e = Vector3.zero; e[k] = 1; var d = w.MultiplyVector(e); float c = Vector3.Dot(d.normalized, yon.normalized);
                if (Mathf.Abs(c) <= iyi) continue; iyi = Mathf.Abs(c); en = d * Mathf.Sign(c); uzun = d.magnitude * boy[k];
            }
            return en;
        }
        // Tüycük'ün yüzü gövdesinde: gözü ve ağzı göğüs ile boyun kemiğinin arasında bükülür. Ürün baş kemiğine katı bağlanırsa baş dönünce yüzden
        // kayar; aynı iki kemiğe, yüz ağının ağırlığıyla bağlanır (tc_govde__govde: ağız ~.05 boyun, göz ~.43, bant ~.9).
        const string GOVDE_YUZ = "tuycuk";
        static void GovdeKemik(Transform model, Transform kafa, Transform t, out Transform[] kemik, out Matrix4x4[] bagla)
        {
            kemik = null; bagla = null; SkinnedMeshRenderer bant = null, govde = null; int bk = -1, bb = -1, gg = -1, gb = -1;
            foreach (var sk in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (sk.sharedMesh == null) continue; var bn = sk.bones; int kf = -1, by = -1, go = -1;
                for (int i = 0; i < bn.Length; i++) { if (bn[i] == null) continue; if (bn[i] == kafa) kf = i; else if (bn[i].name == "neck_01") by = i; else if (bn[i].name == "spine_03") go = i; }
                string e = PlayerView.Etiket(sk.gameObject.name); if (e == "bant" && kf >= 0 && by >= 0) { bant = sk; bk = kf; bb = by; } else if (e == "govde" && by >= 0 && go >= 0) { govde = sk; gb = by; gg = go; }
            }
            if (bant == null || govde == null) return; var bp = bant.sharedMesh.bindposes; var gp = govde.sharedMesh.bindposes;
            var agdan = (kafa.localToWorldMatrix * bp[bk]).inverse * t.localToWorldMatrix; var boyun = bp[bb] * agdan;   // ürün → boyun kemiği (dinlenme)
            kemik = new[] { bant.bones[bb], govde.bones[gg] }; bagla = new[] { boyun, gp[gg] * gp[gb].inverse * boyun };
        }
        static BoneWeight[] GovdeAgirlik(Mesh me)
        {
            var v = me.vertices; var w = new BoneWeight[v.Length];
            for (int i = 0; i < w.Length; i++) { float y = v[i].y, k = y < .7f ? Mathf.Lerp(.05f, .43f, (y - .58f) / .12f) : Mathf.Lerp(.43f, .9f, (y - .7f) / .158f); w[i].boneIndex0 = 0; w[i].weight0 = k; w[i].boneIndex1 = 1; w[i].weight1 = 1 - k; }
            return w;
        }
        // Mimik anahtarı taşıyan yüz ya da gövde ağı: Sprint'te bütün yüz, Güçlü/Uzun'da kaş ve göz (kapak.py). Kaşı oynamayan bedende null: ürün
        // sabit ağdır. Takılı ürünün anahtarları MIM önekini taşır ve atlanır: ne burası ne de yüzü arayan kod (Aksesuar) ürünü yüz sansın.
        const string MIM = "yu_";
        static float MimikBoy(string ad) { return ad == "oyuncak_guclu" ? .88f : ad == "oyuncak_uzun" ? 1.1f : 1f; }   // kaş yolu Sprint'inkine oranı (kapak.py)
        static SkinnedMeshRenderer Yuz(Transform model)
        {
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (r.sharedMesh != null && r.GetComponent<YuzTakip>() == null && Sekil(r.sharedMesh, "kas_cat") >= 0) return r;
            return null;
        }
        public static int Kaynak(Mesh yuz, string ad) { return Sekil(yuz, ad.Substring(MIM.Length)); }
        static int Sekil(Mesh m, string ad)
        {
            for (int i = 0; i < m.blendShapeCount; i++) { string n = m.GetBlendShapeName(i); if (n == ad || n.EndsWith("." + ad)) return i; }
            return -1;
        }

        static Material Malzeme(Mal m, Color forma, Color? sac)
        {
            if (m.tur == 0) return SacAg.Malzeme(0, sac ?? m.renk, false);
            if (m.tur == 1) return SacAg.Malzeme(1, m.renk, false);
            var c = m.tur == 4 ? forma : m.renk; bool saydam = m.a < .999f; string k = m.tur + ColorUtility.ToHtmlStringRGB(c) + "|" + m.a.ToString("0.00") + m.parlak.ToString("0.00") + m.metal.ToString("0.00") + m.isi.ToString("0.00"); Material x;
            if (malzeme.TryGetValue(k, out x) && x != null) return x;
            c.a = m.tur == 2 ? m.a : 1; x = m.tur == 2 ? Kit.Lit(c, m.parlak) : Kit.LitTex(c, Resources.Load<Texture2D>("karakter/yuz_urun"), m.parlak); x.name = "yuz_urun"; x.SetFloat("_Metallic", m.metal * METAL);
            if (saydam)
            {   // Cam: Standard "Transparent" (yansıma camda kalır, alfa yalnız rengi soldurur). Boya ve sim: "Fade", yoksa dokunun boş yeri de parlar.
                bool cam = m.parlak > .7f; x.SetFloat("_Mode", cam ? 3 : 2); x.SetOverrideTag("RenderType", "Transparent"); x.SetInt("_SrcBlend", (int)(cam ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.SrcAlpha)); x.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                x.SetInt("_ZWrite", 0); x.EnableKeyword(cam ? "_ALPHAPREMULTIPLY_ON" : "_ALPHABLEND_ON"); x.renderQueue = 3000;
            }
            if (m.isi > 0) { x.EnableKeyword("_EMISSION"); x.SetColor("_EmissionColor", c * m.isi); x.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
            Kit.Paylas(x); malzeme[k] = x; return x;
        }

        static Veri Oku(string id)
        {
            if (!Aksesuar.Var(id)) return null; Veri d; if (veri.TryGetValue(id, out d)) return d; var ta = Resources.Load<TextAsset>("karakter/aks/" + id);
            if (ta != null)
            {
                try
                {
                    using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(ta.bytes)))
                        if (new string(r.ReadChars(4)) == "BSA4")
                        {
                            r.ReadByte(); int n = r.ReadUInt16(), a = r.ReadByte(); d = new Veri(); const float K = 1f / 65535f; var lo = V3(r); var hi = V3(r) - lo;
                            d.v = new Vector3[n]; d.n = new Vector3[n]; d.uv = new Vector2[n]; d.ornek = new Vector2[n]; d.t = new int[a][]; d.mal = new Mal[a];
                            for (int i = 0; i < n; i++) { float x = r.ReadUInt16() * K, y = r.ReadUInt16() * K, z = r.ReadUInt16() * K; d.v[i] = lo + new Vector3(x * hi.x, y * hi.y, z * hi.z); }
                            for (int i = 0; i < n; i++) { float x = r.ReadSByte(), y = r.ReadSByte(), z = r.ReadSByte(); d.n[i] = new Vector3(x, y, z).normalized; }
                            for (int i = 0; i < n; i++) { float x = r.ReadUInt16() * K, y = r.ReadUInt16() * K; d.uv[i] = new Vector2(x, y); }
                            d.kat = r.ReadBytes(n); d.goz = r.ReadBytes(n);
                            for (int i = 0; i < n; i++) { float x = r.ReadUInt16() * K, y = r.ReadUInt16() * K; d.ornek[i] = new Vector2(AZ0 + x * (AZ1 - AZ0), YB0 + y * (YB1 - YB0)); }
                            for (int j = 0; j < a; j++)
                            {
                                var m = new Mal { tur = r.ReadByte() }; byte cr = r.ReadByte(), cg = r.ReadByte(), cb = r.ReadByte(); m.renk = new Color32(cr, cg, cb, 255);
                                m.a = r.ReadByte() / 255f; m.parlak = r.ReadByte() / 255f; m.metal = r.ReadByte() / 255f; m.isi = r.ReadByte() / 255f; d.mal[j] = m;
                                var t = new int[r.ReadUInt16() * 3]; for (int i = 0; i < t.Length; i++) t[i] = r.ReadUInt16(); d.t[j] = t;
                            }
                            if (r.BaseStream.Position < r.BaseStream.Length) { d.u = new int[a][]; for (int j = 0; j < a; j++) { var t = new int[r.ReadUInt16() * 3]; for (int i = 0; i < t.Length; i++) t[i] = r.ReadUInt16(); d.u[j] = t; } }   // sade eş (sade_yuz.py)
                        }
                }
                catch (System.Exception e) { Debug.LogWarning("yüz ürünü " + id + ": " + e.Message); d = null; }
                Resources.UnloadAsset(ta);
            }
            veri[id] = d; return d;
        }
        static Vector3 V3(System.IO.BinaryReader r) { float x = r.ReadSingle(), y = r.ReadSingle(), z = r.ReadSingle(); return new Vector3(x, y, z); }

        // ---- alan dosyası (alan.py yaz): beden kaymaları ve mimik alanları ----
        class BedenVeri { public string ad; public float s; public Vector3 e0, e1, bant, boy; public Vector3[] d; }
        class Mimik { public string ad; public Vector3[][] g = new Vector3[5][]; }
        static Dictionary<string, BedenVeri> bedenler; static readonly List<Mimik> mimikler = new List<Mimik>(); static int NA, NY, KA, KY; static float Y0, Y1, KA0, KA1, KY0, KY1;
        static void AlanOku()
        {
            if (bedenler != null) return; bedenler = new Dictionary<string, BedenVeri>(); var ta = Resources.Load<TextAsset>("karakter/aks/yuz_alan"); if (ta == null) { Debug.LogWarning("yüz ürünü: yuz_alan yok"); return; }
            using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(ta.bytes)))
            {
                if (new string(r.ReadChars(4)) != "YAL1") { Debug.LogWarning("yüz ürünü: yuz_alan biçimi"); return; }
                int n = r.ReadByte(); NA = r.ReadByte(); NY = r.ReadByte(); Y0 = r.ReadSingle(); Y1 = r.ReadSingle(); r.ReadSingle(); r.ReadSingle();
                for (int i = 0; i < n; i++)
                {
                    var b = new BedenVeri { ad = Ad(r), s = r.ReadSingle(), e0 = V3(r), e1 = V3(r), bant = V3(r), boy = V3(r), d = new Vector3[NA * NY] };
                    for (int k = 0; k < b.d.Length; k++) { float x = r.ReadInt16(), y = r.ReadInt16(), z = r.ReadInt16(); b.d[k] = new Vector3(x, y, z) / 20000f; }
                    bedenler[b.ad] = b;
                }
                n = r.ReadByte(); KA = r.ReadByte(); KY = r.ReadByte(); KA0 = r.ReadSingle(); KA1 = r.ReadSingle(); KY0 = r.ReadSingle(); KY1 = r.ReadSingle();
                for (int i = 0; i < n; i++)
                {
                    var m = new Mimik { ad = Ad(r) }; int kat = r.ReadByte();
                    for (int j = 0; j < 4; j++)
                    {
                        if ((kat >> j & 1) == 0) continue; float o = r.ReadSingle(); var g = new Vector3[KA * KY];
                        for (int k = 0; k < g.Length; k++) { float x = r.ReadSByte(), y = r.ReadSByte(), z = r.ReadSByte(); g[k] = new Vector3(x, y, z) * o; }
                        m.g[j + 1] = g;
                    }
                    mimikler.Add(m);
                }
            }
            Resources.UnloadAsset(ta);
        }
        static string Ad(System.IO.BinaryReader r) { return System.Text.Encoding.ASCII.GetString(r.ReadBytes(20)).TrimEnd('\0'); }
        static Vector3 Ornek(Vector3[] g, int nx, int ny, float x, float y)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt(x), 0, nx - 2), j = Mathf.Clamp(Mathf.FloorToInt(y), 0, ny - 2); float f = Mathf.Clamp01(x - i), h = Mathf.Clamp01(y - j);
            return Vector3.Lerp(Vector3.Lerp(g[i * ny + j], g[(i + 1) * ny + j], f), Vector3.Lerp(g[i * ny + j + 1], g[(i + 1) * ny + j + 1], f), h);
        }
        static Mesh Yap(Veri d, BedenVeri b, bool mimik)
        {
            int n = d.v.Length; var v = (Vector3[])d.v.Clone();
            if (b.ad != "oyuncak") for (int i = 0; i < n; i++)
            {
                var o = d.ornek[i]; float w = d.goz[i] / 255f; var kay = Ornek(b.d, NA, NY, (o.x + 180) / 360 * (NA - 1), (o.y - Y0) / (Y1 - Y0) * (NY - 1));
                v[i] = Vector3.Lerp(b.e1 + (d.v[i] - b.e0) * b.s, d.v[i] + kay, w);
            }
            var m = new Mesh(); m.SetVertices(new List<Vector3>(v)); m.SetNormals(new List<Vector3>(d.n)); m.SetUVs(0, new List<Vector2>(d.uv)); m.subMeshCount = d.t.Length;
            for (int j = 0; j < d.t.Length; j++) m.SetTriangles(d.t[j], j);
            m.RecalculateBounds(); foreach (var x in d.mal) if (x.tur < 2) { m.RecalculateTangents(); break; }
            float boy = MimikBoy(b.ad); if (mimik) foreach (var k in mimikler)
            {
                Vector3[] f = null;
                for (int i = 0; i < n; i++)
                {
                    var g = k.g[d.kat[i]]; if (g == null) continue; var o = d.ornek[i]; if (f == null) f = new Vector3[n];
                    f[i] = Ornek(g, KA, KY, (o.x - KA0) / (KA1 - KA0) * (KA - 1), (o.y - KY0) / (KY1 - KY0) * (KY - 1)) * boy;
                }
                if (f != null) m.AddBlendShapeFrame(MIM + k.ad, 100, f, null, null);
            }
            return m;   // okunur kalır: Portre ağı BakeMesh ile pişirir
        }
    }

    // Yüzün şekil anahtarı ağırlıklarını ürüne taşır (yalnız değişince yazar). Yüzü süren kod (Aksesuar.Uygula) ürünü bilmez.
    [DefaultExecutionOrder(200)]
    public class YuzTakip : MonoBehaviour
    {
        SkinnedMeshRenderer yuz, ben; int sayi; int[] kaynak; float[] son;
        public void Bagla(SkinnedMeshRenderer y, SkinnedMeshRenderer b)
        {
            yuz = y; sayi = y.sharedMesh.blendShapeCount; ben = b; int n = b.sharedMesh.blendShapeCount; kaynak = new int[n]; son = new float[n];
            for (int i = 0; i < n; i++) kaynak[i] = YuzAg.Kaynak(y.sharedMesh, b.sharedMesh.GetBlendShapeName(i));
            LateUpdate();
        }
        void LateUpdate()
        {
            if (yuz == null || ben == null || yuz.sharedMesh == null || yuz.sharedMesh.blendShapeCount != sayi) return;   // anahtarsız bir ağ takılıysa (sade model) bekle
            for (int i = 0; i < kaynak.Length; i++)
            {
                if (kaynak[i] < 0) continue; float w = yuz.GetBlendShapeWeight(kaynak[i]); if (Mathf.Abs(w - son[i]) < .05f) continue; son[i] = w; ben.SetBlendShapeWeight(i, w);
            }
        }
    }
}
