// Yenilenen dolap şapkaları (2026-12-23, yasin: "Varolan … kalitesiz olan itemlerin de kalitelerini artırmalısın"). 28 şapka Sprint başında
// dokulu tek ağ olarak modellendi (tool/karakter/sirt/sapka1-5.py, dosya: BSA4 tür 5). Eski şapkalar küre, silindir ve köşeli parçalardı;
// başın eski, yüksek ölçüsüne göre çizildikleri için saçın içinde ya da havada duruyorlardı (kalite/dolap_saclari/sapkalar/SAPKALAR.md).
//   Oturma : köşe, baş merkezinden baktığı yönde takanın baş yüzeyinin Sprint'ten farkı kadar kayar (dört beden ve maskotlar, sapka_beden).
//            Bant, kulak ve taç ayrıca takılı saçın o yöndeki yüksekliği kadar çıkar: bant saçın içinden geçmez. Hesap bas.py ile aynı.
//   Boya   : kep, bere, sorguç ve kulaklık kapağı forma rengiyle çarpılır (ilk alt ağ), arma ve biye kendi renginde kalır.
// Eski ağlı şapkalar Aksesuar.Sapka + SapkaOturus yolunda kalır. Yalnız görünüş; maçta hiçbir hesaba girmez, ışıma yok.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class SapkaAg
    {
        const float PM = .72f * Mathf.PI; static readonly Vector3 MER = new Vector3(0, -.25f, 0);
        static int PO, AZ; static float[] R0; class Bas { public float dy; public float[] R; } static Dictionary<string, Bas> baslar; static readonly Dictionary<string, float[]> sprint = new Dictionary<string, float[]>();
        static readonly Dictionary<string, float[]> sacYuk = new Dictionary<string, float[]>(); static readonly Dictionary<string, Mesh> ag = new Dictionary<string, Mesh>(); static readonly Dictionary<string, Material> mal = new Dictionary<string, Material>();
        public static bool Var(string id) { var k = SirtAg.Oku(id); return k != null && k.tur == 5; }
        internal static void Bosalt(HashSet<string> kal, HashSet<Texture> doku) { SirtAg.Birak(mal, kal, doku); SirtAg.Birak(ag, kal, doku); }   // SirtAg.Bosalt

        // BSH1: beden u8, PO u8, AZ u8, Sprint baş yüzeyi i16/8192 [PO×AZ]; beden başına ad 20, dy f32, yüzey; sonra Sprint saçı (FBX parçası) olan
        // beden u8: ad 20, saç yüksekliği tablosu.
        static bool BasOku()
        {
            if (baslar != null) return baslar.Count > 0; baslar = new Dictionary<string, Bas>(); var ta = Resources.Load<TextAsset>("karakter/aks/sapka_beden"); if (ta == null) { Debug.LogWarning("şapka: sapka_beden yok"); return false; }
            using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(ta.bytes)))
            {
                if (new string(r.ReadChars(4)) != "BSH1") { Debug.LogWarning("şapka: sapka_beden biçimi"); return false; }
                int n = r.ReadByte(); PO = r.ReadByte(); AZ = r.ReadByte(); R0 = Dizi(r);
                for (int i = 0; i < n; i++) { string ad = Ad(r); baslar[ad] = new Bas { dy = r.ReadSingle(), R = Dizi(r) }; }
                n = r.ReadByte(); for (int i = 0; i < n; i++) { string ad = Ad(r); sprint[ad] = Dizi(r); }
            }
            Resources.UnloadAsset(ta); return true;
        }
        static string Ad(System.IO.BinaryReader r) { return System.Text.Encoding.ASCII.GetString(r.ReadBytes(20)).TrimEnd('\0'); }
        static float[] Dizi(System.IO.BinaryReader r) { var a = new float[PO * AZ]; for (int i = 0; i < a.Length; i++) a[i] = r.ReadInt16() / 8192f; return a; }
        static void Goz(Vector3 d, out float x, out float y) { x = Mathf.Repeat(Mathf.Atan2(d.x, d.z) / (2 * Mathf.PI), 1f) * AZ; y = Mathf.Acos(Mathf.Clamp(d.y, -1, 1)) / PM * (PO - 1); }
        static float Ornek(float[] g, Vector3 d)
        {
            float x, y; Goz(d, out x, out y); y = Mathf.Clamp(y, 0, PO - 1.001f); int i = (int)x % AZ, k = (i + 1) % AZ, j = (int)y; float f = x - Mathf.Floor(x);
            return Mathf.Lerp(Mathf.Lerp(g[j * AZ + i], g[j * AZ + k], f), Mathf.Lerp(g[(j + 1) * AZ + i], g[(j + 1) * AZ + k], f), y - j);
        }

        // Takılı saçın baş yüzeyinden yüksekliği (yön tablosu): gözdeki en yüksek köşe, komşunun en yükseği, sonra iki kez 1-2-1.
        static float[] SacYuk(string aks, int kip, bool sprintSac, string beden, Bas b)
        {
            string k = (sprintSac ? "sprint" : aks) + "|" + beden + "|" + kip; float[] h; if (sacYuk.TryGetValue(k, out h)) return h;
            if (sprintSac) { if (!sprint.TryGetValue(beden, out h)) h = new float[PO * AZ]; sacYuk[k] = h; return h; }
            h = new float[PO * AZ]; var v = SacAg.Noktalar(aks, beden, kip);
            if (v != null)
            {
                foreach (var p in v) { var w = p - MER; float r = w.magnitude, x, y; var d = w / Mathf.Max(1e-6f, r); Goz(d, out x, out y); int j = Mathf.RoundToInt(y), i = Mathf.RoundToInt(x) % AZ; if (j < PO) h[j * AZ + i] = Mathf.Max(h[j * AZ + i], r - Ornek(b.R, d)); }
                float m = 0; for (int i = 0; i < AZ * 2; i++) m = Mathf.Max(m, h[i]); for (int i = 0; i < AZ * 2; i++) h[i] = m; var q = new float[h.Length];
                for (int j = 0; j < PO; j++) for (int i = 0; i < AZ; i++) { float e = -9; for (int a = -1; a <= 1; a++) for (int c = -1; c <= 1; c++) e = Mathf.Max(e, h[Mathf.Clamp(j + a, 0, PO - 1) * AZ + (i + c + AZ) % AZ]); q[j * AZ + i] = e; }
                for (int t = 0; t < 2; t++)
                {
                    for (int j = 0; j < PO; j++) for (int i = 0; i < AZ; i++) h[j * AZ + i] = (q[j * AZ + (i + AZ - 1) % AZ] + 2 * q[j * AZ + i] + q[j * AZ + (i + 1) % AZ]) / 4;
                    for (int j = 0; j < PO; j++) for (int i = 0; i < AZ; i++) q[j * AZ + i] = (h[Mathf.Max(0, j - 1) * AZ + i] + 2 * h[j * AZ + i] + h[Mathf.Min(PO - 1, j + 1) * AZ + i]) / 4;
                }
                h = q;
            }
            sacYuk[k] = h; return h;
        }
        // Halka (taç): çevredeki ortalama ile en yükseğin ortası; taç yuvarlak kalır.
        static float[] Halka(float[] h) { var o = new float[h.Length]; for (int j = 0; j < PO; j++) { float t = 0, m = -9; for (int i = 0; i < AZ; i++) { t += h[j * AZ + i]; m = Mathf.Max(m, h[j * AZ + i]); } for (int i = 0; i < AZ; i++) o[j * AZ + i] = .5f * t / AZ + .5f * m; } return o; }

        // Eski ağlı şapkalar maskotta (2026-12-23, SapkaOturus.Uygula): başın üstten yükseklik haritası (SacAg.Izgara düzeni) ve enin Sprint'e oranı.
        // Maskotun tepesi birim başta .09-.22, eski şapkanın çizildiği baş .95: boynuz, taç, tencere yarım baş yukarıda kalıyordu. İnsanda null.
        static readonly Dictionary<string, KeyValuePair<float[], float>> maskot = new Dictionary<string, KeyValuePair<float[], float>>();
        public static float[] Maskot(string beden, out float en)
        {
            en = 1; Bas b; if (beden == null || beden.StartsWith("oyuncak") || beden == "eski_kadin" || !BasOku() || !baslar.TryGetValue(beden, out b)) return null;
            KeyValuePair<float[], float> k; if (maskot.TryGetValue(beden, out k)) { en = k.Value; return k.Key; }
            var g = new float[SacAg.IZ * SacAg.IZ]; for (int i = 0; i < g.Length; i++) g[i] = -9;
            for (int i = 0; i < 70; i++) for (int j = 0; j < 120; j++)
            {
                float po = i * .6f * Mathf.PI / 69, a = j * 2 * Mathf.PI / 120; var d = new Vector3(Mathf.Sin(po) * Mathf.Sin(a), Mathf.Cos(po), Mathf.Sin(po) * Mathf.Cos(a));
                var p = MER + d * Ornek(b.R, d) + new Vector3(0, b.dy, 0); SacAg.Isle(g, p);
            }
            en = En(b.R) / En(R0); maskot[beden] = new KeyValuePair<float[], float>(g, en); return g;
        }
        // Noktanın (birim baş) baş yüzeyinden uzaklığı: ekran turu havada kalan şapkayı bununla bulur
        public static float Bosluk(string beden, Vector3 p) { Bas b; if (!BasOku() || !baslar.TryGetValue(beden, out b)) return 99; var w = p - MER - new Vector3(0, b.dy, 0); float r = w.magnitude; return r - Ornek(b.R, w / Mathf.Max(1e-6f, r)); }
        // Tepeden .7 aşağıdaki yarıçapın çevre ortalaması
        static float En(float[] R)
        {
            float t = 0; for (int i = 0; i < AZ; i++) for (int j = 0; j < PO; j++) { float po = j * PM / (PO - 1), r = R[j * AZ + i]; if (Mathf.Cos(po) * r < R[i] - .7f || j == PO - 1) { t += Mathf.Sin(po) * r; break; } }
            return t / AZ;
        }

        // yer: başa oturtulmuş düğüm (insanda PlayerView.SacOturt'lu cp_yer, maskotta birim baş). false: bu şapka yeni değil, eski yol çizsin.
        public static bool Kur(Transform yer, string id, Color forma, string beden, SacAg.Secim sac, bool sprintSac)
        {
            if (!Var(id) || !BasOku()) return false; if (beden == "eski_kadin") beden = "oyuncak_kadin"; Bas b; if (beden == null || !baslar.TryGetValue(beden, out b)) { beden = "oyuncak"; b = baslar[beden]; }
            var k = SirtAg.Oku(id); string an = id + "|" + beden + "|" + (sprintSac ? "sprint" : sac.aks) + "|" + sac.sapka; Mesh m;
            if (!ag.TryGetValue(an, out m) || m == null) { m = Yap(k, b, beden, sac, sprintSac, id); m.name = an; ag[an] = m; }
            var ms = k.boyali > 0 ? k.boyali * 3 < k.ucgen.Length ? new[] { Mal(id, forma, k.parlak), Mal(id, Color.white, k.parlak) } : new[] { Mal(id, forma, k.parlak) } : new[] { Mal(id, Color.white, k.parlak) };
            Kit.MeshObj("aks", yer, m, ms[0], true).GetComponent<MeshRenderer>().sharedMaterials = ms; return true;
        }
        static Material Mal(string id, Color c, float parlak)
        {
            string a = id + "|" + ColorUtility.ToHtmlStringRGB(c); Material m; if (mal.TryGetValue(a, out m) && m != null) return m;
            m = Kit.LitTex(c, Resources.Load<Texture2D>("karakter/sirt_" + id), parlak); Kit.Bump(m, Resources.Load<Texture2D>("karakter/sirt_" + id + "_n")); m.name = "sirt_" + id; Kit.Paylas(m); mal[a] = m; return m;
        }
        // Tüycük'ün başı gövdesidir (2026-12-23): başı tümden örten üç başlık kısalır ve gözlerin üstünde biter, kapşonların omuz yakası takılmaz
        // (yoksa yaka gözlerin önünden geçiyordu). Değerler tool/karakter/sirt/bas.py TUYCUK_KISA ile aynı.
        static float Kisa(string id, string beden) { return beden != "tuycuk" ? 1 : id == "balkabagi" ? .62f : id == "kirmizi_baslik" || id == "kapson" ? .65f : 1; }
        // Tüycük'ün tepe tüyü kapalı şapkaların içinden çıkıyordu (2026-12-23): açık şapkalar dışında tüysüz ağ takılır. Üç tüy forma ağının en küçük
        // adalarıdır (168'er üçgen; gövde 1800, kol ve bacak 450+). bas.py TUY_KALIR ve tuysuz ile aynı.
        static readonly HashSet<string> TUY_KALIR = new HashSet<string> { "kedi", "kulaklik", "tavsan", "seytan", "tac", "hale", "simit", "geyik", "isik_tac", "cicek_tac", "tek_boynuz", "cp_bas", "cp_tuytaci" };
        public static bool TuyKalir(string sapka) { return TUY_KALIR.Contains(sapka); }
        static readonly Dictionary<Mesh, Mesh> tuysuz = new Dictionary<Mesh, Mesh>();
        public static Mesh Tuysuz(Mesh m, string sapka)
        {
            Mesh o; if (m == null || !Aksesuar.Var(sapka) || TUY_KALIR.Contains(sapka) || tuysuz.ContainsValue(m) || !m.isReadable) return m; if (tuysuz.TryGetValue(m, out o) && o != null) return o;
            var v = m.vertices; var yer = new Dictionary<Vector3, int>(); var p = new int[v.Length]; for (int i = 0; i < v.Length; i++) { int q; if (!yer.TryGetValue(v[i], out q)) yer[v[i]] = q = i; p[i] = q; }
            System.Func<int, int> kok = x => { while (p[x] != x) { p[x] = p[p[x]]; x = p[x]; } return x; };
            var t = m.triangles; for (int i = 0; i < t.Length; i += 3) { p[kok(t[i])] = kok(t[i + 1]); p[kok(t[i + 1])] = kok(t[i + 2]); }
            var say = new Dictionary<int, int>(); for (int i = 0; i < t.Length; i += 3) { int q = kok(t[i]), a; say.TryGetValue(q, out a); say[q] = a + 1; }
            o = Object.Instantiate(m); o.name = m.name + "_tuysuz"; for (int s = 0; s < m.subMeshCount; s++) { var al = new List<int>(); var g = m.GetTriangles(s); for (int i = 0; i < g.Length; i += 3) if (say[kok(g[i])] * 36 >= t.Length) { al.Add(g[i]); al.Add(g[i + 1]); al.Add(g[i + 2]); } o.SetTriangles(al, s); }
            tuysuz[m] = o; return o;
        }
        static Mesh Yap(SirtKalip k, Bas b, string beden, SacAg.Secim sac, bool sprintSac, string id)
        {
            int n = k.n; bool insan = beden.StartsWith("oyuncak"); float[] h = null, hh = null; if (insan && (sprintSac || SacAg.Yeni(sac.aks))) { h = SacYuk(sac.aks, sac.sapka, sprintSac, beden, b); hh = Halka(h); }
            // 2026-12-23: çarşafta (pay 3) baş farkı Tüycük'te çevre boyunca ortalanır, yoksa sırtı açılır. Sert şapka (pay 4: tencere, fes, kavuk, kek,
            // pervaneli bere) ve hamamböceğinde çarşaf da başın 68° enine göre kalıp olarak büyür, biçimi değişmez. kay: göz kapakları açıkta kalsın.
            bool hamam = beden.StartsWith("hamambocegi"), tuycuk = beden == "tuycuk"; float[] rh = null; float olcek = 1, kay = 0, boy = 1;
            // Hamamböceğinde öbür örten şapkalar ve taç da kalıp olarak büyür (2026-12-23): gözün üstünden geçen köşe tek başına itilince büyücünün kuşağı
            // külahtan ayrılıyor, taç ve miğfer göze göre bükülüyordu. Saçı izleyenler (pay 1: kulak, boynuz, üste konan) ve iki kumaş başlık baş yüzeyinde kalır.
            bool kalip = hamam && id != "kapson" && id != "kirmizi_baslik"; for (int i = 0; i < n && kalip; i++) if (k.kemik[i * 4] == 1) kalip = false;
            for (int i = 0; i < n && rh == null; i++) if (kalip || k.kemik[i * 4] >= 3)
            {
                bool ince = k.kemik[i * 4] < 3;
                rh = new float[R0.Length]; for (int j = 0; j < rh.Length; j++) rh[j] = b.R[j] - R0[j]; rh = Halka(rh); float s68 = Mathf.Sin(68 * Mathf.Deg2Rad);
                olcek = 1 + Ornek(rh, new Vector3(s68, Mathf.Cos(68 * Mathf.Deg2Rad), 0)) * s68 / .98f + (beden == "oyuncak_uzun" ? .05f : hamam ? .04f : 0) + (hamam && k.kemik[i * 4] == 3 ? .10f : ince ? .05f : 0);
                kay = Ornek(rh, Vector3.up) + (beden == "hamambocegi_erkek" ? .38f : hamam ? .28f : insan || tuycuk ? 0 : .06f) + (ince ? .06f : 0); if (ince) boy = 1 + (olcek - 1) * .5f;
            }
            var v = new Vector3[n]; var nr = new Vector3[n]; var uv = new Vector2[n]; var alt = new Vector3(0, b.dy, 0); float ks = Kisa(id, beden);
            for (int i = 0; i < n; i++)
            {
                var p = SirtAg.V(k.v, i); int c = k.capaNo[i], pay = k.kemik[i * 4]; var q = c == 255 ? p : SirtAg.V(k.capa, c); if (ks < 1) { p.y = .72f + (p.y - .72f) * ks; q.y = .72f + (q.y - .72f) * ks; } var d = (q - MER) / Mathf.Max(1e-6f, (q - MER).magnitude);   // çapalı parça bütün olarak kayar
                float e = pay == 3 && tuycuk ? Ornek(rh, d) : Ornek(b.R, d) - Ornek(R0, d); if (h != null && pay == 1) e += Ornek(h, d); else if (h != null && pay == 2) e += Ornek(hh, d);
                v[i] = (kalip || pay == 4 || pay == 3 && hamam ? new Vector3(p.x * olcek, p.y * boy + kay, p.z * olcek) : p + d * e) + alt; nr[i] = SirtAg.V(k.nr, i).normalized; if (ks < 1) { nr[i].y /= ks; nr[i] = nr[i].normalized; } if (boy > 1) nr[i] = new Vector3(nr[i].x / olcek, nr[i].y / boy, nr[i].z / olcek).normalized; uv[i] = new Vector2(k.uv[i * 2], k.uv[i * 2 + 1]);
            }
            var m = new Mesh(); m.vertices = v; m.normals = nr; m.uv = uv; var uc = k.ucgen; if (ks < 1 && id != "balkabagi") { uc = (int[])uc.Clone(); for (int i = 0; i < uc.Length; i += 3) if (SirtAg.V(k.v, uc[i]).y <= -.66f && SirtAg.V(k.v, uc[i + 1]).y <= -.66f && SirtAg.V(k.v, uc[i + 2]).y <= -.66f) uc[i + 1] = uc[i + 2] = uc[i]; }
            SirtAg.AltAg(m, uc, k.boyali * 3 < k.ucgen.Length ? k.boyali : 0); m.RecalculateTangents(); m.RecalculateBounds(); return m;
        }
    }
}
