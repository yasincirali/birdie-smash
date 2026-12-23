// Dolap saçları (2026-12-22, yasin: "İkisine de başla", kalitesiz saçların yenilenmesi). Eski saçların hepsi aynı miğfer kabuğundan
// çıkıyordu (FBX parçası) ya da dokusuz, köşeli ağlardı (BSA1). Yeni saç gerçek tutamlardan kurulur (tool/karakter/sprint/dolap/saclar.py),
// Sprint'in saçı gibi tel dokusu ve normali taşır, bir kez birim baş çerçevesinde (Aksesuar.Kur) modellenir: bütün bedenler aynı dosyayı
// (Resources/karakter/aks/s_<id>.bytes) kullanır, FBX'ler büyümez, yalnız takılan saç yüklenir. Bedenlerin başı aynı olmadığı için ağ
// yüklenirken üç düzeltme yapılır (s_beden.bytes; ölçen ve aynı hesabı önizlemede yapan tool/karakter/sprint/dolap/beden.py):
//   beden farkı : köşe, o yöndeki baş yüzeyi farkı kadar içeri ya da dışarı alınır (deri saçın içinden çıkmaz, saç havada kalmaz);
//   kafa bandı  : bant takılıysa altındaki saç bandın içine sıkışır, üstünde ve altında kabarır;
//   şapka       : örten şapkanın altında saç başa yatar, uzunluğu şapkanın altından görünür. Hacimli saç "şapka altı" kesimine (s_alt) döner.
// Yalnız görünüş; maçta hiçbir hesaba girmez.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class SacAg
    {
        public static bool Yeni(string aks) { return aks != null && aks.StartsWith("s_"); }
        // Şapkayla birlikte uzunluğu korunan saçlar; listede olmayan (topuz, diken, ibik, bulut…) şapkayla kısa kesime döner.
        static readonly HashSet<string> YATAR = new HashSet<string> { "kisa", "yan", "kazima", "mullet", "orgu", "kut_bob", "dalgali", "perde", "kase", "iki_orgu", "kivircik", "geriye" };
        // Saça dokunmayan şapkalar (kulak, boynuz, hale, taç, kulaklık), tepeye oturanlar (altındaki saç yatar) ve başın tamamını örtenler (uzun
        // saç da kısalır). Listede olmayan şapka örtücüdür (kep, bere, miğfer…). 2026-12-23: Dev tüy top ve Dondurma kafa artık başı sarıyor.
        static readonly HashSet<string> ACIK = new HashSet<string> { "kedi", "kulaklik", "tavsan", "seytan", "tac", "hale", "simit", "ufo", "geyik", "isik_tac", "cicek_tac", "tek_boynuz" };
        static readonly HashSet<string> TEPE = new HashSet<string> { "kaktus", "ordek", "hediye_sapka", "kardan_sapka", "cam_agaci", "orumcek", "kurbaga" };
        static readonly HashSet<string> TAM = new HashSet<string> { "sovalye", "demir", "ayi", "kapson", "hayalet", "balkabagi", "kirmizi_baslik" };
        public struct Secim { public string aks; public int sapka; public bool parcaGizle; }   // sapka: 0 yok, 1 örten, 2 tepeye oturan, 3 yenilenen örten (saç yalnız şapkanın içinde yatar, ensede dolgun kalır)
        // Görünüşteki saç ve şapkaya göre çizilecek ağ. aks null: saç FBX parçası (Sprint) ya da yok (kel).
        public static Secim Sec(string sac, string sapka)
        {
            var o = sac != null ? Kozmetik.Bul(Kozmetik.SAC, sac) : null; var s = new Secim { aks = o != null ? o.aks : null };
            if (o == null || !Aksesuar.SacOrter(sapka) || (o.aks == null && o.varlik == null)) return s;   // saçın üstüne oturan şapka (sacli) saça dokunmaz
            bool acik = ACIK.Contains(sapka), tam = TAM.Contains(sapka); int kip = acik ? 0 : TEPE.Contains(sapka) ? 2 : SapkaAg.Var(sapka) ? 3 : 1;
            if (acik && (YATAR.Contains(sac) || sac == "sprint")) return s;
            if (YATAR.Contains(sac) && Yeni(o.aks) && !tam) { s.sapka = kip; return s; }
            // Başı tümden örtmeyen şapkada ense görünür: s_alt'ın düz sıraları yerine kısa kesimin dokulu tutamları; at kuyruğu ensede toplanıp iner (2026-12-23)
            s.parcaGizle = true; if (tam) s.aks = "s_alt"; else { s.aks = sac == "atkuyrugu" && (kip == 1 || kip == 3) ? "s_alt_kuyruk" : "s_kisa"; s.sapka = kip; } return s;
        }
        // Dolap › Şapka notu: bu saç seçili şapkanın (yoksa örten bir şapkanın) altında kısa kesime döner mi.
        public static bool Kisalir(string sac, string sapka) { var s = Sec(sac, Aksesuar.Var(sapka) ? sapka : "kep"); return s.parcaGizle && s.aks != "s_alt_kuyruk"; }
        // SapkaAg: çizilen saçın köşeleri (birim baş çerçevesi)
        public static Vector3[] Noktalar(string aks, string beden, int sapka) { var d = Oku(aks); return d == null ? null : Kose(d, beden, false, sapka); }

        class Veri { public Vector3[] v, n; public Vector2[] uv; public int esnek; public int[][] t; public int[] tur; public Color32[] renk; }
        static readonly Dictionary<string, Veri> veri = new Dictionary<string, Veri>();
        static readonly Dictionary<string, Mesh> ag = new Dictionary<string, Mesh>();
        static readonly Dictionary<string, Material> mal = new Dictionary<string, Material>();
        static readonly Vector3 MER = new Vector3(0, -.25f, 0); const float PO_MAX = .72f * Mathf.PI, YAPISIK = .045f;

        // kok: Aksesuar.Kur'un birim baş çerçevesi. beden: s_beden.bytes adı (Beden). Dönüş: ağ bulunamadıysa null (saçsız kalır, çökme yok).
        public static GameObject Kur(Transform kok, string id, string beden, bool bant, int sapka, Color renk, bool parla)
        {
            var d = Oku(id); if (d == null) return null; var ms = new Material[d.tur.Length];
            for (int i = 0; i < ms.Length; i++) ms[i] = d.tur[i] == 3 ? Kendi(id) : Malzeme(d.tur[i], d.tur[i] == 0 ? renk : (Color)d.renk[i], parla && d.tur[i] == 0);
            string k = id + "|" + beden + (bant ? "|b" : "") + "|" + sapka; Mesh m;
            if (!ag.TryGetValue(k, out m) || m == null) { m = Yap(d, d.t, beden, bant, sapka); m.name = id; ag[k] = m; uzakKur[m] = () => { var ut = UzakDizin(id, d); return ut == null ? null : Yap(d, ut, beden, bant, sapka); }; }
            var g = Kit.MeshObj("sac", kok, m, ms[0], true); g.GetComponent<MeshRenderer>().sharedMaterials = ms; return g;
        }
        // Uzak model (Game/UzakAg.cs): aynı köşeler, ~%35 üçgen. Dizinler tool/unity_test/AgSadeOlc.cs "sac" ile önceden hesaplanır
        // (s_uzak.bytes, BSU1). İlk istekte kurulur ve saklanır. Dosyada olmayan ya da köşe sayısı tutmayan saç: null, tam ağ kalır.
        static readonly Dictionary<Mesh, System.Func<Mesh>> uzakKur = new Dictionary<Mesh, System.Func<Mesh>>(); static readonly Dictionary<Mesh, Mesh> uzakAg = new Dictionary<Mesh, Mesh>();
        static Dictionary<string, KeyValuePair<int, int[][]>> uzakDizin;
        public static Mesh Uzak(Mesh m)
        {
            if (m == null) return null; Mesh u; if (uzakAg.TryGetValue(m, out u)) return u; System.Func<Mesh> f; if (!uzakKur.TryGetValue(m, out f)) return null;
            u = f(); if (u != null) u.name = m.name + "_uzak"; uzakAg[m] = u; return u;
        }
        static int[][] UzakDizin(string id, Veri d)
        {
            if (uzakDizin == null)
            {
                uzakDizin = new Dictionary<string, KeyValuePair<int, int[][]>>(); var ta = Resources.Load<TextAsset>("karakter/aks/s_uzak"); if (ta == null) { Debug.LogWarning("saç: s_uzak yok"); return null; }
                try
                {
                    using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(ta.bytes)))
                    {
                        if (new string(r.ReadChars(4)) != "BSU1") throw new System.Exception("biçim"); int n = r.ReadUInt16();
                        for (int s = 0; s < n; s++)
                        {
                            string ad = System.Text.Encoding.ASCII.GetString(r.ReadBytes(r.ReadByte())); int v = r.ReadUInt16(); var t = new int[r.ReadByte()][];
                            for (int j = 0; j < t.Length; j++) { t[j] = new int[r.ReadUInt16() * 3]; for (int i = 0; i < t[j].Length; i++) t[j][i] = r.ReadUInt16(); } uzakDizin[ad] = new KeyValuePair<int, int[][]>(v, t);
                        }
                    }
                }
                catch (System.Exception e) { Debug.LogWarning("saç uzak: " + e.Message); }
                Resources.UnloadAsset(ta);
            }
            KeyValuePair<int, int[][]> k; if (!uzakDizin.TryGetValue(id, out k) || k.Key != d.v.Length || k.Value.Length != d.t.Length) { Debug.LogWarning("saç uzak eskimiş: " + id); return null; } return k.Value;
        }
        // Sprint kadın ile eski kadın aynı FBX adını taşır; ayıran bant yarıçapı (.134 ve .1005).
        public static string Beden(string prefab, float bantR) { return prefab == "oyuncak_kadin" && bantR < .12f ? "eski_kadin" : prefab ?? "oyuncak"; }

        // Alt ağ türü 3: saçın kendi pişmiş dokusu (tool/karakter/blender), yalnız o saç takılınca yüklenir. s_yildirim → karakter/sac_yildirim + _n
        static Material Kendi(string id)
        {
            Material m; if (mal.TryGetValue(id, out m) && m != null) return m; string y = "karakter/sac_" + (id.StartsWith("s_") ? id.Substring(2) : id);
            m = Kit.LitTex(Color.white, Resources.Load<Texture2D>(y), .4f); Kit.Bump(m, Resources.Load<Texture2D>(y + "_n")); m.name = "dolap_sac"; Kit.Paylas(m); mal[id] = m; return m;
        }
        public static Material Malzeme(int tur, Color c, bool parla)   // yüz ürünleri de kullanır (YuzAg: bıyık, sakal, kaş)
        {
            string k = tur + ColorUtility.ToHtmlStringRGBA(c) + (parla ? "p" : ""); Material m; if (mal.TryGetValue(k, out m) && m != null) return m;
            if (tur == 2) m = Kit.Lit(c, .35f);
            else { m = Kit.LitTex(c, Resources.Load<Texture2D>("karakter/oyuncak_dolap_sac"), .4f); Kit.Bump(m, Resources.Load<Texture2D>("karakter/oyuncak_dolap_sac_n")); }
            m.name = "dolap_sac"; if (parla) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * .5f); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
            Kit.Paylas(m); mal[k] = m; return m;
        }

        // BSA3: 'BSA3', tür u8 (0 baş), köşe u16, esnek köşe u16 (baştakiler; bant bunları sıkıştırır), alt ağ u8, kutu 6×f32, konum u16×3,
        // normal i8×3, uv u16×2; alt ağ: tür u8 (0 saç rengi × tel dokusu, 1 sabit renk × tel dokusu, 2 düz renk), rgb, üçgen u16, dizin u16×3.
        static Veri Oku(string id)
        {
            Veri d; if (veri.TryGetValue(id, out d)) return d; var ta = Resources.Load<TextAsset>("karakter/aks/" + id);
            if (ta != null)
            {
                try
                {
                    using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(ta.bytes)))
                    {
                        if (new string(r.ReadChars(4)) != "BSA3") throw new System.Exception("biçim");
                        r.ReadByte(); int n = r.ReadUInt16(); d = new Veri { esnek = r.ReadUInt16() }; int a = r.ReadByte(); const float K = 1f / 65535f;
                        var lo = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); var hi = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()) - lo;
                        d.v = new Vector3[n]; d.n = new Vector3[n]; d.uv = new Vector2[n]; d.t = new int[a][]; d.tur = new int[a]; d.renk = new Color32[a];
                        for (int i = 0; i < n; i++) { float x = r.ReadUInt16() * K, y = r.ReadUInt16() * K, z = r.ReadUInt16() * K; d.v[i] = lo + new Vector3(x * hi.x, y * hi.y, z * hi.z); }
                        for (int i = 0; i < n; i++) { float x = r.ReadSByte(), y = r.ReadSByte(), z = r.ReadSByte(); d.n[i] = new Vector3(x, y, z).normalized; }
                        for (int i = 0; i < n; i++) { float x = r.ReadUInt16() * K, y = r.ReadUInt16() * K; d.uv[i] = new Vector2(x, y); }
                        for (int j = 0; j < a; j++)
                        {
                            d.tur[j] = r.ReadByte(); byte cr = r.ReadByte(), cg = r.ReadByte(), cb = r.ReadByte(); d.renk[j] = new Color32(cr, cg, cb, 255);
                            var t = new int[r.ReadUInt16() * 3]; for (int i = 0; i < t.Length; i++) t[i] = r.ReadUInt16(); d.t[j] = t;
                        }
                    }
                }
                catch (System.Exception e) { Debug.LogWarning("saç " + id + ": " + e.Message); d = null; }
                Resources.UnloadAsset(ta);
            }
            else Debug.LogWarning("saç ağı yok: " + id);
            veri[id] = d; return d;
        }

        // Kafa bandı ağının kutu ortası, saçların modellendiği çerçevede. Oyundaki çerçeve (bas/goz işaretleri) başa göre ~1 cm geride ve
        // aşağıda kuruluyor (r515: ince saçlarda alından ten çıktı); PlayerView aradaki farkı bandın kendisinden ölçüp saçı başa oturtur.
        public static Vector3 Merkez(string beden) { BedenOku(); BedenVeri b; return bedenler.TryGetValue(beden, out b) || bedenler.TryGetValue("oyuncak", out b) ? b.merkez : Vector3.zero; }
        class BedenVeri { public float[] fark, bant; public float yari; public Vector3 merkez; }
        static Dictionary<string, BedenVeri> bedenler; static float[] yuzey; static int PO, AZ;
        static void BedenOku()
        {
            if (bedenler != null) return; bedenler = new Dictionary<string, BedenVeri>(); var ta = Resources.Load<TextAsset>("karakter/aks/s_beden"); if (ta == null) { Debug.LogWarning("saç: s_beden yok"); return; }
            using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(ta.bytes)))
            {
                if (new string(r.ReadChars(4)) != "BSB2") { Debug.LogWarning("saç: s_beden biçimi"); return; }
                int n = r.ReadByte(); PO = r.ReadByte(); AZ = r.ReadByte(); yuzey = Dizi(r, PO * AZ);
                for (int i = 0; i < n; i++) { string ad = System.Text.Encoding.ASCII.GetString(r.ReadBytes(16)).TrimEnd('\0'); bedenler[ad] = new BedenVeri { fark = Dizi(r, PO * AZ), bant = Dizi(r, AZ), yari = r.ReadSingle(), merkez = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()) }; }
            }
            Resources.UnloadAsset(ta);
        }
        static float[] Dizi(System.IO.BinaryReader r, int n) { var a = new float[n]; for (int i = 0; i < n; i++) a[i] = r.ReadInt16() / 8192f; return a; }
        static float Az(float x, float z) { return Mathf.Repeat(Mathf.Atan2(x, z) / (2 * Mathf.PI), 1f) * AZ; }
        static float Ornek(float[] g, Vector3 d)
        {
            float x = Az(d.x, d.z), y = Mathf.Clamp(Mathf.Acos(Mathf.Clamp(d.y, -1, 1)) / PO_MAX * (PO - 1), 0, PO - 1.001f); int i = (int)x % AZ, k = (i + 1) % AZ, j = (int)y; float f = x - Mathf.Floor(x);
            return Mathf.Lerp(Mathf.Lerp(g[j * AZ + i], g[j * AZ + k], f), Mathf.Lerp(g[(j + 1) * AZ + i], g[(j + 1) * AZ + k], f), y - j);
        }
        // Birim baş çerçevesinde d yönündeki kafatasının MER'e uzaklığı (SacEz: ezilen saç başın içine girmez).
        public static readonly Vector3 MERKEZ = MER; public static float Kafatasi(Vector3 d) { BedenOku(); return yuzey != null ? Ornek(yuzey, d) : 1; }
        static float Sm(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }
        // Başın ve takılı saçın üstten yükseklik haritası (birim baş, IZ×IZ göz, ±IZ_W): şapka bununla saça oturur (SapkaOturus). aks null: çıplak baş.
        public const int IZ = 24; const float IZ_W = 1.2f; static readonly Dictionary<string, float[]> izgara = new Dictionary<string, float[]>();
        public static int Goz(float x) { return Mathf.Clamp(Mathf.FloorToInt((x + IZ_W) / (2 * IZ_W) * IZ), 0, IZ - 1); }
        public static float[] Izgara(string aks, string beden, int sapka)
        {
            string k = aks + "|" + beden + "|" + sapka; float[] g; if (izgara.TryGetValue(k, out g)) return g; BedenOku(); BedenVeri b;
            if (bedenler.Count == 0) return null; if (!bedenler.TryGetValue(beden, out b)) b = bedenler["oyuncak"];
            g = new float[IZ * IZ]; for (int i = 0; i < g.Length; i++) g[i] = -9;
            for (int i = 0; i < 70; i++) for (int j = 0; j < 120; j++)
            {
                float po = i * .6f * Mathf.PI / 69, a = j * 2 * Mathf.PI / 120; var y = new Vector3(Mathf.Sin(po) * Mathf.Sin(a), Mathf.Cos(po), Mathf.Sin(po) * Mathf.Cos(a));
                Isle(g, MER + y * (Ornek(yuzey, y) + Ornek(b.fark, y)));
            }
            var d = aks != null ? Oku(aks) : null; if (d != null) foreach (var p in Kose(d, beden, false, sapka)) Isle(g, p);
            izgara[k] = g; return g;
        }
        public static void Isle(float[] g, Vector3 p) { if (Mathf.Abs(p.x) >= IZ_W || Mathf.Abs(p.z) >= IZ_W) return; int i = Goz(p.x) * IZ + Goz(p.z); if (p.y > g[i]) g[i] = p.y; }
        static Vector3[] Kose(Veri d, string beden, bool bant, int sapka)
        {
            BedenOku(); var v = (Vector3[])d.v.Clone(); BedenVeri b = null; if (bedenler.Count > 0 && !bedenler.TryGetValue(beden, out b)) b = bedenler["oyuncak"];
            if (b != null) for (int i = 0; i < v.Length; i++)
            {
                var w = v[i] - MER; float r = Mathf.Max(1e-6f, w.magnitude); var y = w / r;
                if (sapka != 0) r -= Mathf.Max(0, r - Ornek(yuzey, y) - YAPISIK) * (sapka == 1 ? Sm(-.40f, -.02f, v[i].y) : sapka == 3 ? Sm(-.26f, -.06f, v[i].y) : Sm(.45f, .75f, v[i].y));
                var p = MER + y * (r + Ornek(b.fark, y));
                if (bant && sapka == 0 && i < d.esnek)
                {
                    float q = Mathf.Sqrt(p.x * p.x + p.z * p.z), a = Az(p.x, p.z); int k = (int)a % AZ; float R = Mathf.Lerp(b.bant[k], b.bant[(k + 1) % AZ], a - Mathf.Floor(a));
                    float g = (1 - Sm(b.yari, b.yari + .22f, Mathf.Abs(p.y))) * (1 - Sm(.30f, .50f, q - R)), s = 1 - Mathf.Max(0, q - R) * g / Mathf.Max(1e-6f, q); p.x *= s; p.z *= s;
                }
                v[i] = p;
            }
            return v;
        }
        static Mesh Yap(Veri d, int[][] dizin, string beden, bool bant, int sapka)
        {
            var v = Kose(d, beden, bant, sapka); var m = new Mesh(); m.SetVertices(new List<Vector3>(v)); m.SetNormals(new List<Vector3>(d.n)); m.SetUVs(0, new List<Vector2>(d.uv)); m.subMeshCount = d.t.Length;
            for (int j = 0; j < dizin.Length; j++) m.SetTriangles(dizin[j], j);
            m.RecalculateTangents(); m.RecalculateBounds(); m.UploadMeshData(false); return m;   // okunur kalır: raket değince ezilir (SacEz)
        }
    }
}
