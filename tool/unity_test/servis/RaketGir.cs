// RaketGir: raketin bütün parçaları (sap dibi, sap, şaft, çerçeve, tel) ve raket eli hareketin her karesinde figürün kendi ağıyla karşılaştırılır (2026-12-31,
// yasin: "Raketin içten geçme sorunu var uzun serviste bunu önleyelim"). Kapsül ya da kesit değil: kemiklere giydirilmiş üçgenler. Bir nokta ağın içindeyse
// (sarım sayısı ≥ ½) derinliği en yakın yüzeye uzaklığıdır. Raketi tutan elin üçgenleri raketle karşılaştırılmaz; o el ve ön kol ayrıca başa, gövdeye, bacağa bakar.
using System; using System.Collections.Generic; using System.Linq; using System.Reflection; using System.Threading.Tasks; using UnityEngine; using BirdieSmash.Core; using BirdieSmash.Game;

public class RaketGir
{
    public static readonly string[] PARCA = { "dip", "sap", "şaft", "çerçeve", "tel", "ön kol", "el" }, BOLGE = { "baş", "gövde", "boş kol", "boş el", "raket kolu", "bacak", "eşya", "top", "zemin" };
    public struct Kayit { public float derin, an; public Vector3 yer; }
    public readonly Kayit[,] en = new Kayit[7, 9]; public readonly float[] kare = new float[7 * 9];
    readonly Transform kokT, pv; readonly int re; readonly Transform[] kol; readonly List<(int p, Vector3 v)> rak = new List<(int, Vector3)>();
    class Parca { public Renderer r; public Mesh m; public int[] uc; public byte[] bol; public Vector3[] w; public byte[] vb; }
    readonly List<Parca> ps = new List<Parca>(); readonly HashSet<Transform> raketElKemik = new HashSet<Transform>();
    static object A(PlayerView p, string n) { return typeof(PlayerView).GetField(n, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).GetValue(p); }
    public int Ucgen, Nokta; int elAdim = 3; readonly Dictionary<Transform, int> bolum = new Dictionary<Transform, int>();

    public RaketGir(PlayerView p, bool sol, int seyrek = 1)
    {
        kokT = p.transform; pv = ((Transform)A(p, "kafa")).parent; var kf = (Transform)A(p, "kafa"); kol = (Transform[])A(p, "kKol"); var hip = (Transform)A(p, "kHip"); var bas = (Transform)A(p, "kHead"); var bac = (Transform[])A(p, "kBacak");
        // raket: yerel noktalar. Eksen: elden kafaya.
        Vector3 s = kf.localPosition.normalized; float kaf = kf.localPosition.magnitude, olc = pv.lossyScale.x; float s0 = 9, s1 = -9;
        foreach (var mf in pv.GetComponentsInChildren<MeshFilter>(true)) if (mf.name.StartsWith("raket_sap")) foreach (var v in mf.sharedMesh.vertices) { float y = Vector3.Dot(pv.InverseTransformPoint(mf.transform.TransformPoint(v)), s); s0 = Math.Min(s0, y); s1 = Math.Max(s1, y); }
        var gor = new HashSet<(int, int, int)>(); float hw = 0, h0 = 9, h1 = -9; Vector3 yanE = Vector3.zero; var kafaN = new List<Vector3>();
        foreach (var mf in pv.GetComponentsInChildren<MeshFilter>(true)) { var rr = mf.GetComponent<Renderer>(); if (rr == null || !rr.enabled || mf.sharedMesh == null) continue; if (G_ != null) Console.Error.WriteLine("raket " + mf.name + " " + mf.sharedMesh.vertexCount); if (mf.name.StartsWith("raket_tel")) continue; foreach (var v0 in Sik(mf.sharedMesh, mf.transform.lossyScale.x))
        {
            var v = pv.InverseTransformPoint(mf.transform.TransformPoint(v0)); if (!gor.Add(((int)MathF.Round(v.x * olc * 80), (int)MathF.Round(v.y * olc * 80), (int)MathF.Round(v.z * olc * 80)))) continue; float y = Vector3.Dot(v, s), d = (v - s * y).magnitude * olc;
            int k = y < s0 + .03f / olc ? 0 : y < s1 ? 1 : d < .02f && y * olc < kaf * olc - .1f ? 2 : 3; rak.Add((k, v)); if (k == 3) { kafaN.Add(v); h0 = Math.Min(h0, y); h1 = Math.Max(h1, y); if (d > hw) { hw = d; yanE = (v - s * y).normalized; } }
        } }
        float mr = (h0 + h1) / 2, yr = (h1 - h0) / 2 * .93f; for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++) { float a = i / 4.5f, b = j / 4.5f; if (a * a + b * b < 1) rak.Add((4, s * (mr + yr * a) + yanE * (hw / olc * .93f * b))); }
        re = sol ? 0 : 3;   // solakta poz aynalanır: raket sol elde durur (kemik ağacında yine sağ elin altında)
        foreach (var t in kol[re + 2].GetComponentsInChildren<Transform>(true)) raketElKemik.Add(t);
        foreach (var r in kokT.GetComponentsInChildren<Renderer>(false))
        {
            if (!r.enabled || r is LineRenderer || r is TrailRenderer || r.transform.IsChildOf(pv)) continue; Mesh m = r is SkinnedMeshRenderer q ? q.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh; if (m == null || m.vertexCount == 0) continue;
            string ad = r.name, sn = r.sharedMaterial != null ? r.sharedMaterial.shader.name : ""; bool top = ad.StartsWith("Cone__"); if (top || seyrek > 1 && (ad.StartsWith("sac") || ad.StartsWith("ayk"))) continue; if (sn != "Standard" && sn != "Birdie/TuyTop" || r.transform.position.y < -5) { if (G_ != null) Console.Error.WriteLine("atla " + ad + " " + sn); continue; }
            var pr = new Parca { r = r, m = m, vb = new byte[m.vertexCount] };
            for (int i = 0; i < m.vertexCount; i++)
            {
                Transform b = r.transform; if (r is SkinnedMeshRenderer sk) { float enb = -1; for (int k = 0; k < 4; k++) if (m.bw[i * 4 + k] > enb) { enb = m.bw[i * 4 + k]; b = sk.bones[m.bi[i * 4 + k]]; } }
                int bb; if (!bolum.TryGetValue(b, out bb)) bolum[b] = bb = Bol(b, bas, hip, bac, r is SkinnedMeshRenderer); pr.vb[i] = (byte)bb;
            }
            var u = new List<int>(); var bl = new List<byte>(); foreach (var t in m.alt) for (int i = 0; i + 2 < t.Length; i += 3) { u.Add(t[i]); u.Add(t[i + 1]); u.Add(t[i + 2]); bl.Add(pr.vb[t[i]]); } pr.uc = u.ToArray(); pr.bol = bl.ToArray(); ps.Add(pr); Ucgen += bl.Count;
            if (G_ != null) Console.Error.WriteLine($"beden {ad} {sn} üçgen {bl.Count} bölge {string.Join(",", bl.GroupBy(x => x).Select(x => x.Key + ":" + x.Count()))}");
        }
        if (seyrek > 1) { var q = rak.Where((x, i) => i % seyrek == 0).ToList(); rak.Clear(); rak.AddRange(q); } elAdim = 3 * seyrek; Nokta = rak.Count; if (G_ != null) Console.Error.WriteLine($"raket nokta {string.Join(",", rak.GroupBy(x => x.p).Select(x => PARCA[x.Key] + ":" + x.Count()))} kafa yarı en {hw:F3} boy {(h1 - h0) * olc:F3}");
    }
    // Köşeler yetmez (sapın yalnız iki ucunda köşe var): kenarlar da 12 mm'de bir örneklenir.
    static IEnumerable<Vector3> Sik(Mesh m, float olc)
    {
        foreach (var t in m.alt) for (int i = 0; i + 2 < t.Length; i += 3) for (int k = 0; k < 3; k++) { Vector3 a = m.vertices[t[i + k]], b = m.vertices[t[i + (k + 1) % 3]]; int n = 1 + (int)((b - a).magnitude * olc / .012f); for (int j = 0; j <= n; j++) yield return Vector3.Lerp(a, b, j / (float)n); }
    }
    public static bool Kesin; public static string G_;
    int Bol(Transform b, Transform bas, Transform hip, Transform[] bac, bool skn)
    {   // 0 baş 1 gövde 2 boş kol 3 boş el 4 raket kolu 5 bacak 6 eşya 9 raket eli
        for (var x = b; x != null && x != kokT; x = x.parent) { if (x == bas) return 0; if (raketElKemik.Contains(x)) return 9; if (x == kol[5 - re]) return 3; if (x == kol[3 - re]) return 2; if (x == kol[re]) return 4; if (x == bac[0] || x == bac[3]) return 5; } return 1;
    }
    Vector3[] T0; byte[] TB; Vector3[] kMin = new Vector3[10], kMax = new Vector3[10];
    readonly List<Vector3> elN = new List<Vector3>(); readonly List<byte> elP = new List<byte>();
    // Bir kare. an: temasa göre süre (sn). top: mantar ucu, eksen yönü (null: yok ya da vuruldu).
    public void Bak(float an, Vector3? topM, Vector3 topY)
    {
        var tl = new List<Vector3>(Ucgen * 3); var bl = new List<byte>(Ucgen); elN.Clear(); elP.Clear(); for (int i = 0; i < 10; i++) { kMin[i] = Vector3.one * 99; kMax[i] = Vector3.one * -99; } Array.Clear(kare, 0, kare.Length);
        foreach (var p in ps)
        {
            if (!p.r.enabled || !p.r.gameObject.activeInHierarchy || p.r.transform.lossyScale.x < 1e-3f) continue; var m = p.m; int n = m.vertexCount; var w = p.w ?? (p.w = new Vector3[n]);
            if (p.r is SkinnedMeshRenderer s) { var bm = new Matrix4x4[s.bones.Length]; for (int i = 0; i < bm.Length; i++) bm[i] = s.bones[i].localToWorldMatrix * m.bindposes[i]; var mv = s.Sekilli(); Parallel.For(0, n, i => { Vector3 q = Vector3.zero; for (int k = 0; k < 4; k++) { float a = m.bw[i * 4 + k]; if (a > 0) q += bm[m.bi[i * 4 + k]].MultiplyPoint3x4(mv[i]) * a; } w[i] = q; }); }
            else { var M = p.r.transform.localToWorldMatrix; for (int i = 0; i < n; i++) w[i] = M.MultiplyPoint3x4(m.vertices[i]); }
            for (int i = 0; i < p.bol.Length; i++) { int b = p.bol[i]; if (b == 9) continue; for (int k = 0; k < 3; k++) { var v = w[p.uc[i * 3 + k]]; tl.Add(v); kMin[b] = Vector3.Min(kMin[b], v); kMax[b] = Vector3.Max(kMax[b], v); } bl.Add((byte)b); }
            for (int i = 0; i < n; i += elAdim) if (p.vb[i] == 9) { elN.Add(w[i]); elP.Add(6); } else if (p.vb[i] == 4 && Vector3.Dot(w[i] - Vector3.Lerp(kol[re + 1].position, kol[re + 2].position, .4f), kol[re + 2].position - kol[re + 1].position) > 0) { elN.Add(w[i]); elP.Add(5); }
        }
        T0 = tl.ToArray(); TB = bl.ToArray(); Izgara(); var M2 = pv.localToWorldMatrix; int nR = rak.Count, nn = nR + elN.Count; var son = new (int p, int b, float d, Vector3 y)[nn];
        Parallel.For(0, nn, i =>
        {
            son[i].b = -1; bool rk = i < nR; Vector3 v = rk ? M2.MultiplyPoint3x4(rak[i].v) : elN[i - nR]; int pr = rk ? rak[i].p : elP[i - nR]; son[i].p = pr; son[i].y = v;
            if (rk && v.y < 0) { son[i].b = 8; son[i].d = -v.y; }
            if (rk && topM != null) { const float topBoy = ShuttleView.L; var c = topM.Value; float t = Vector3.Dot(v - c, topY); if (t > -.02f && t < topBoy) { float R = t < ShuttleView.Rc ? ShuttleView.Rc : Mathf.Lerp(ShuttleView.Rb, ShuttleView.Rt, (t - ShuttleView.Rc) / (topBoy - ShuttleView.Rc)), d = R - (v - c - topY * t).magnitude; if (d > son[i].d) { son[i].b = 7; son[i].d = d; } } }
            bool ic = false; for (int b = 0; b < 9 && !ic; b++) ic = (rk || b != 4) && v.x > kMin[b].x && v.y > kMin[b].y && v.z > kMin[b].z && v.x < kMax[b].x && v.y < kMax[b].y && v.z < kMax[b].z; if (!ic) return;
            if (iz_ != null) { int h = Hucre(v); if (h < 0 || !iz_.TryGetValue(h, out var lu)) return; int sy = 0; foreach (int k in lu) if (rk || TB[k] != 4) sy += Isin(T0[k * 3] - v, T0[k * 3 + 1] - v, T0[k * 3 + 2] - v); if (sy == 0) return; }
            double sar = 0; float en2 = 99; int eb = -1;
            for (int k = 0; k < TB.Length; k++)
            {
                if (!rk && TB[k] == 4) continue; Vector3 a = T0[k * 3] - v, b = T0[k * 3 + 1] - v, c = T0[k * 3 + 2] - v; float la = a.magnitude, lb = b.magnitude, lc = c.magnitude;
                sar += 2 * MathF.Atan2(Vector3.Dot(a, Vector3.Cross(b, c)), la * lb * lc + Vector3.Dot(a, b) * lc + Vector3.Dot(b, c) * la + Vector3.Dot(c, a) * lb); if (Math.Min(la, Math.Min(lb, lc)) > .25f) continue; float d2 = Uzak(a, b, c); if (d2 < en2) { en2 = d2; eb = TB[k]; }
            }
            if (Math.Abs(sar) / (4 * Math.PI) < .5) return; float dd = MathF.Sqrt(en2); if (dd > son[i].d) { son[i].b = eb; son[i].d = dd; }
        });
        foreach (var x in son) if (x.b >= 0) { ref var e = ref en[x.p, x.b]; if (x.d > e.derin) { e.derin = x.d; e.an = an; e.yer = x.y; } if (x.d > kare[x.p * 9 + x.b]) kare[x.p * 9 + x.b] = x.d; }
    }
    // Hız için: x ekseni boyunca ışının ağdan işaretli geçiş sayısı; dışarıda görünen nokta elenir, içeride görünen sarım sayısıyla doğrulanır (kesin=1: eleme yok).
    Dictionary<int, List<int>> iz_; const float HC = .025f; int Hucre(Vector3 v) { int a = (int)(v.y / HC), b = (int)MathF.Floor(v.z / HC) + 2000; return a < 0 ? -1 : a * 8192 + b; }
    void Izgara()
    {
        if (Kesin) { iz_ = null; return; } iz_ = new Dictionary<int, List<int>>(4096);
        for (int k = 0; k < TB.Length; k++) { Vector3 a = T0[k * 3], b = T0[k * 3 + 1], c = T0[k * 3 + 2]; int y0 = Math.Max(0, (int)(Math.Min(a.y, Math.Min(b.y, c.y)) / HC)), y1 = (int)(Math.Max(a.y, Math.Max(b.y, c.y)) / HC), z0 = (int)MathF.Floor(Math.Min(a.z, Math.Min(b.z, c.z)) / HC) + 2000, z1 = (int)MathF.Floor(Math.Max(a.z, Math.Max(b.z, c.z)) / HC) + 2000; for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++) { int h = y * 8192 + z; if (!iz_.TryGetValue(h, out var l)) iz_[h] = l = new List<int>(8); l.Add(k); } }
    }
    static int Isin(Vector3 a, Vector3 b, Vector3 c)
    {
        float d1 = a.y * b.z - a.z * b.y, d2 = b.y * c.z - b.z * c.y, d3 = c.y * a.z - c.z * a.y; bool p = d1 > 0 && d2 > 0 && d3 > 0, n = d1 < 0 && d2 < 0 && d3 < 0; if (!p && !n) return 0; return (a.x * d2 + b.x * d3 + c.x * d1) / (d1 + d2 + d3) > 0 ? p ? 1 : -1 : 0;
    }
    // Başlangıç noktasının üçgene uzaklığının karesi.
    static float Uzak(Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a; float d1 = -Vector3.Dot(ab, a), d2 = -Vector3.Dot(ac, a); if (d1 <= 0 && d2 <= 0) return a.sqrMagnitude; float d3 = -Vector3.Dot(ab, b), d4 = -Vector3.Dot(ac, b); if (d3 >= 0 && d4 <= d3) return b.sqrMagnitude; float vc = d1 * d4 - d3 * d2; if (vc <= 0 && d1 >= 0 && d3 <= 0) return (a + ab * (d1 / (d1 - d3))).sqrMagnitude;
        float d5 = -Vector3.Dot(ab, c), d6 = -Vector3.Dot(ac, c); if (d6 >= 0 && d5 <= d6) return c.sqrMagnitude; float vb = d5 * d2 - d1 * d6; if (vb <= 0 && d2 >= 0 && d6 <= 0) return (a + ac * (d2 / (d2 - d6))).sqrMagnitude; float va = d3 * d6 - d5 * d4; if (va <= 0 && d4 - d3 >= 0 && d5 - d6 >= 0) return (b + (c - b) * ((d4 - d3) / (d4 - d3 + d5 - d6))).sqrMagnitude;
        float dn = 1 / (va + vb + vc); return (a + ab * (vb * dn) + ac * (vc * dn)).sqrMagnitude;
    }
}
