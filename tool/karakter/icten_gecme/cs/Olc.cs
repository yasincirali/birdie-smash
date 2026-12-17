using UnityEngine; using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Globalization;
public class MimikSet { public Transform kok; public Vector3 agiz; }
public partial class PV {
  public Transform transform, yaw, model, kHead, kHip, kafa; public Transform[] kKol, kBacak; public readonly List<Transform> kOmurga = new List<Transform>();
  public string PrefabAdi; public MimikSet mimik; public static Dictionary<string, Vector4> carp = new Dictionary<string, Vector4>();
  void ZincirKur() { }
  void MimikPoz(string id, float t, float w, bool rm) { }
  static Vector4? CarpismaBul(string ad) { Vector4 r; return carp.TryGetValue(ad, out r) ? r : (Vector4?)null; }
  public static Dictionary<string, float[]> govHam = new Dictionary<string, float[]>();
  
#if !ESKI
  static float[] GovdeBul(string ad) { float[] r; return System.Environment.GetEnvironmentVariable("GOVDESIZ") == null && govHam.TryGetValue(ad, out r) ? r : null; }
#endif
  public void Poz(string id, float t, float w) { SevincPoz(id, t, w, false); }
  #if ESKI
  public void Koru(string id) { GirmeKoru(); }
#else
  public void Koru(string id) { GovdeKoru(1); GirmeKoru(); if (System.Environment.GetEnvironmentVariable("RAKETSIZ") == null) RaketKoru(id, 1); }
#endif
  public void Kur() { BasKur(); }
  public Vector3 BasMerkez => kHead.TransformPoint(basYerel); public float BasYaricap => basR * kHead.lossyScale.x;
}
class Kapsul { public string ad, grup; public Transform b; public Vector3 a0, a1; public float rs, rf; public Vector3 s0, f0; }
static class Olc {
  static CultureInfo C = CultureInfo.InvariantCulture; static float F(string s) => float.Parse(s, C);
  class Model { public PV pv; public Dictionary<string, Transform> kem = new Dictionary<string, Transform>(); public Dictionary<string, Quaternion> idleLR = new Dictionary<string, Quaternion>(); public Dictionary<string, Vector3> idleLP = new Dictionary<string, Vector3>();
    public List<Kapsul> kap = new List<Kapsul>(); public List<Vector3> raket = new List<Vector3>(); public Transform el; public Vector3 kokP; public Quaternion yawR; }
  static string Grup(string b) {
    if (b == null) return null;
    if (b.StartsWith("thumb") || b.StartsWith("index") || b.StartsWith("middle") || b.StartsWith("ring") || b.StartsWith("pinky")) return "hand_" + b.Substring(b.Length - 1);
    if (b.StartsWith("ball") || b.StartsWith("foot")) return "foot_" + b.Substring(b.Length - 1);
    if (b.StartsWith("clavicle")) return "spine_03";
    if (b == "root") return "pelvis";
    return b;
  }
  static Model Yukle(string yol) {
    var m = new Model(); var pv = new PV(); m.pv = pv; pv.PrefabAdi = Path.GetFileNameWithoutExtension(yol);
    pv.transform = new Transform("pv"); pv.yaw = new Transform("yaw", pv.transform); pv.model = new Transform("model", pv.yaw); pv.model.localScale = Vector3.one * 1.75f;
    var bas = new Dictionary<string, Vector3>(); var uc = new Dictionary<string, Vector3>(); var ata = new Dictionary<string, string>(); var sira = new List<string>();
    var govde = new List<(string, Vector3)>(); Vector3 kafaP = Vector3.zero;
    foreach (var l in File.ReadAllLines(yol)) { var p = l.Split(' ');
      if (p[0] == "K") { sira.Add(p[1]); ata[p[1]] = p[2]; bas[p[1]] = new Vector3(F(p[3]),F(p[4]),F(p[5])); uc[p[1]] = new Vector3(F(p[6]),F(p[7]),F(p[8])); }
      else if (p[0] == "G") govde.Add((p[1], new Vector3(F(p[2]),F(p[3]),F(p[4]))));
      else if (p[0] == "R") m.raket.Add(new Vector3(F(p[1]),F(p[2]),F(p[3])));
      else if (p[0] == "A") kafaP = new Vector3(F(p[1]),F(p[2]),F(p[3])); }
    foreach (var n in sira) { var par = ata[n] == "-" ? pv.model : m.kem[ata[n]]; var t = new Transform(n, par); m.kem[n] = t; t.localPosition = bas[n] - (ata[n] == "-" ? Vector3.zero : bas[ata[n]]); }
    Func<string, Transform> K = n => m.kem.ContainsKey(n) ? m.kem[n] : null;
    pv.kHead = K("head"); pv.kHip = K("pelvis");
    pv.kKol = new[] { K("upperarm_l"), K("lowerarm_l"), K("hand_l"), K("upperarm_r"), K("lowerarm_r"), K("hand_r") };
    pv.kBacak = new[] { K("thigh_l"), K("calf_l"), K("foot_l"), K("thigh_r"), K("calf_r"), K("foot_r") };
    for (var t = pv.kKol[3].parent; t != null && t != pv.model; t = t.parent) if (t.name.Contains("spine")) pv.kOmurga.Insert(0, t);
    m.el = pv.kKol[5]; pv.kafa = new Transform("raket_kafa__cerceve", m.el); pv.kafa.position = pv.model.TransformPoint(kafaP);
    for (int i = 0; i < m.raket.Count; i++) m.raket[i] = m.el.InverseTransformPoint(pv.model.TransformPoint(m.raket[i]));
    // kapsüller: kemik baş→uç, köşeler baskın kemiğin grubuna
    var gr = govde.GroupBy(g => Grup(g.Item1)).Where(g => g.Key != null && m.kem.ContainsKey(g.Key));
    foreach (var g in gr) {
      var b = m.kem[g.Key]; Vector3 a0 = bas[g.Key], a1 = uc[g.Key];
      var zincir = new Dictionary<string, string> { {"pelvis","spine_01"},{"spine_01","spine_02"},{"spine_02","spine_03"},{"spine_03","neck_01"},{"neck_01","head"},
        {"upperarm_l","lowerarm_l"},{"lowerarm_l","hand_l"},{"upperarm_r","lowerarm_r"},{"lowerarm_r","hand_r"},{"thigh_l","calf_l"},{"calf_l","foot_l"},{"thigh_r","calf_r"},{"calf_r","foot_r"},{"foot_l","ball_l"},{"foot_r","ball_r"} };
      string cz; if (zincir.TryGetValue(g.Key, out cz) && bas.ContainsKey(cz)) a1 = bas[cz];
      if (g.Key == "hand_l" || g.Key == "hand_r") { var mc = "middle_01_" + g.Key.Substring(5); if (bas.ContainsKey(mc)) a1 = bas[g.Key] + (bas[mc] - bas[g.Key]) * 1.6f; }
      if (g.Key == "head") a1 = a0 + Vector3.up * (a1 - a0).magnitude;
      Vector3 ax = (a1 - a0); float La = ax.magnitude; Vector3 u = ax / La; Vector3 s = Vector3.ProjectOnPlane(Vector3.right, u).normalized; if (s.sqrMagnitude < .5f) s = Vector3.ProjectOnPlane(Vector3.forward, u).normalized; Vector3 fv = Vector3.Cross(u, s);
      var ts = new List<float>(); var xs = new List<float>(); var ys = new List<float>();
      float mx = 0, my = 0; foreach (var v in g) { var d = v.Item2 - a0; mx += Vector3.Dot(d, s); my += Vector3.Dot(d, fv); } mx /= g.Count(); my /= g.Count();
      a0 = a0 + s * mx + fv * my; a1 = a1 + s * mx + fv * my;
      foreach (var v in g) { var d = v.Item2 - a0; float tt = Vector3.Dot(d, u); ts.Add(tt); var pp = d - u * tt; xs.Add(Math.Abs(Vector3.Dot(pp, s))); ys.Add(Math.Abs(Vector3.Dot(pp, fv))); }
      ts.Sort(); xs.Sort(); ys.Sort(); Func<List<float>, float, float> Q = (L2, q) => L2[(int)Math.Min(L2.Count - 1, Math.Max(0, q * (L2.Count - 1)))];
      if (g.Count() < 6) continue;
      float t0 = Q(ts, .1f), t1 = Q(ts, .9f), rs = Q(xs, .85f), rf = Q(ys, .85f);
      // kapsül uçlarındaki yarım küre payı: segmenti yarıçap kadar içeri al
      
      var k = new Kapsul { ad = g.Key, b = b, rs = rs, rf = rf };
      Vector3 w0 = a0 + u * t0, w1 = a0 + u * t1;
      k.a0 = b.InverseTransformPoint(pv.model.TransformPoint(w0)); k.a1 = b.InverseTransformPoint(pv.model.TransformPoint(w1));
      k.s0 = Quaternion.Inverse(b.rotation) * s; k.f0 = Quaternion.Inverse(b.rotation) * fv; // yerel yönler (birim, model ölçeğinde)
      m.kap.Add(k);
    }
    foreach (var kv in m.kem) { m.idleLR[kv.Key] = kv.Value.localRotation; m.idleLP[kv.Key] = kv.Value.localPosition; }
    m.kokP = pv.transform.position; m.yawR = pv.yaw.localRotation;
    pv.Kur();
    // mimik yaklaşık: baş küresi (carpisma.json'daki bas)
    if (pv.PrefabAdi != "tuycuk" && PV.carp.ContainsKey(pv.PrefabAdi)) {
      var c = PV.carp[pv.PrefabAdi]; Transform boyun = pv.kHead.parent; Vector3 uu = pv.kHead.position - boyun.position; float L = uu.magnitude; uu /= L;
      Vector3 sv = Vector3.ProjectOnPlane(pv.kKol[3].parent.position - pv.kKol[0].parent.position, uu).normalized, f = Vector3.Cross(sv, uu);
      var kok = new Transform("mimik", pv.kHead); kok.position = pv.kHead.position + (sv * c.x + uu * c.y + f * c.z) * L; kok.localScale = Vector3.one * (c.w * L / pv.kHead.lossyScale.x);
      pv.mimik = new MimikSet { kok = kok, agiz = new Vector3(0, -.3f, .9f) };
    }
    return m;
  }
  static void Sifirla(Model m) { foreach (var kv in m.kem) { kv.Value.localRotation = m.idleLR[kv.Key]; kv.Value.localPosition = m.idleLP[kv.Key]; } m.pv.transform.position = m.kokP; m.pv.yaw.localRotation = m.yawR; }
  // dünya kapsülü
  struct DK { public string ad; public Vector3 a0, a1, s, f; public float rs, rf, rz; }
  static DK Dunya(Kapsul k) { var b = k.b; return new DK { ad = k.ad, a0 = b.TransformPoint(k.a0), a1 = b.TransformPoint(k.a1), s = b.rotation * k.s0, f = b.rotation * k.f0, rs = k.rs * b.S, rf = k.rf * b.S, rz = .5f * Math.Min(k.rs, k.rf) * b.S }; }
  // p noktası (yarıçap rp) kapsüle ne kadar giriyor (+: giriş, m)
  static float Giris(DK k, Vector3 p, float rp) {
    Vector3 ax = k.a1 - k.a0; float L2 = ax.sqrMagnitude; float t = L2 < 1e-12f ? 0 : Mathf.Clamp01(Vector3.Dot(p - k.a0, ax) / L2);
    Vector3 q = k.a0 + ax * t, d = p - q; float x = Vector3.Dot(d, k.s), y = Vector3.Dot(d, k.f); float z = (d - k.s * x - k.f * y).magnitude;
    float dist = d.magnitude; if (dist < 1e-6f) return Math.Min(k.rs, k.rf) + rp;
    // elips + uç küre: yön boyunca yarıçap
    float cx = x / dist, cy = y / dist, cz = z / dist; float re = 1f / (float)Math.Sqrt(cx * cx / (k.rs * k.rs) + cy * cy / (k.rf * k.rf) + cz * cz / (k.rz * k.rz));
    return re + rp - dist;
  }
  static readonly string[] GOVDE = { "pelvis", "spine_01", "spine_02", "spine_03", "neck_01" };
  static IEnumerable<(string, Vector3, float)> Ornek(DK k, int n, float bas = 0) { float r = (k.rs + k.rf) * .5f; for (int i = 0; i < n; i++) { float t = bas + (1 - bas) * i / (n - 1f); yield return (k.ad, k.a0 + (k.a1 - k.a0) * t, r); } }
  static Dictionary<string, float> Olcum(Model m) {
    var dk = m.kap.ToDictionary(k => k.ad, k => Dunya(k));
    if (m.pv.BasYaricap > 0) { var c = m.pv.BasMerkez; float R = m.pv.BasYaricap; dk["head"] = new DK { ad = "head", a0 = c, a1 = c, s = m.pv.yaw.right, f = m.pv.yaw.forward, rs = R, rf = R, rz = R }; } var sonuc = new Dictionary<string, float>();
    Action<string, float> Yaz = (anahtar, g) => { float e; if (!sonuc.TryGetValue(anahtar, out e) || g > e) sonuc[anahtar] = g; };
    Func<string, DK?> D = n => dk.ContainsKey(n) ? dk[n] : (DK?)null;
    foreach (var yan in new[] { "l", "r" }) {
      string o = yan == "l" ? "r" : "l";
      var tasiyan = new List<(string, Vector3, float)>();
      if (D("lowerarm_" + yan) != null) tasiyan.AddRange(Ornek(D("lowerarm_" + yan).Value, 6));
      if (D("hand_" + yan) != null) tasiyan.AddRange(Ornek(D("hand_" + yan).Value, 4));
      var ust = D("upperarm_" + yan) != null ? Ornek(D("upperarm_" + yan).Value, 4, .5f).ToList() : new List<(string, Vector3, float)>();
      var hedef = new List<string>(GOVDE) { "head", "thigh_l", "thigh_r", "lowerarm_" + o, "hand_" + o };
      foreach (var h in hedef) { var H = D(h); if (H == null) continue;
        foreach (var p in tasiyan) Yaz(p.Item1 + ">" + h, Giris(H.Value, p.Item2, p.Item3));
        if (h != "spine_03" && h != "neck_01") foreach (var p in ust) Yaz(p.Item1 + ">" + h, Giris(H.Value, p.Item2, p.Item3)); }
    }
    // raket (çerçeve + sap)
    foreach (var h in new List<string>(GOVDE) { "head", "thigh_l", "thigh_r", "calf_l", "calf_r", "upperarm_l", "lowerarm_l", "hand_l", "upperarm_r" }) { var H = D(h); if (H == null) continue;
      foreach (var rp in m.raket) Yaz("raket>" + h, Giris(H.Value, m.el.TransformPoint(rp), .006f * 1.75f)); }
    // bacaklar
    foreach (var a in new[] { "thigh_l", "calf_l", "foot_l" }) foreach (var b in new[] { "thigh_r", "calf_r", "foot_r" }) {
      var A = D(a); var B = D(b); if (A == null || B == null) continue; foreach (var p in Ornek(A.Value, 6)) Yaz(a + ">" + b, Giris(B.Value, p.Item2, p.Item3)); }
    return sonuc;
  }
  static void Main(string[] args) {
    // carpisma.json elle
    var tx = File.ReadAllText(args[0]); int i = 0;
    while ((i = tx.IndexOf("\"bas\"", i)) >= 0) { int q1 = tx.LastIndexOf('"', tx.LastIndexOf('{', i) - 1), q0 = tx.LastIndexOf('"', q1 - 1); int a = tx.IndexOf('[', i), b = tx.IndexOf(']', a); var p = tx.Substring(a + 1, b - a - 1).Split(','); PV.carp[tx.Substring(q0 + 1, q1 - q0 - 1)] = new Vector4(F(p[0]), F(p[1]), F(p[2]), F(p[3])); i = b; }
    i = 0; while ((i = tx.IndexOf("\"govde\"", i)) >= 0) { int q1 = tx.LastIndexOf('"', tx.LastIndexOf('{', i) - 1), q0 = tx.LastIndexOf('"', q1 - 1); int a = tx.IndexOf('[', i), b = tx.IndexOf(']', a); PV.govHam[tx.Substring(q0 + 1, q1 - q0 - 1)] = tx.Substring(a + 1, b - a - 1).Split(',').Select(F).ToArray(); i = b; }
    var hareketler = args[2].Split(','); float esik = .02f; bool ayrinti = args.Length > 3 && args[3] == "-v";
    foreach (var yol in Directory.GetFiles(args[1], "*.txt").OrderBy(x => x)) {
      var m = Yukle(yol); Sifirla(m); var taban = Olcum(m);
      if (Environment.GetEnvironmentVariable("TANI") != null) { foreach (var k in m.kap) { var d = Dunya(k); Console.WriteLine($"  kap {k.ad,-12} a0 {d.a0} a1 {d.a1} rs {d.rs*100:F1} rf {d.rf*100:F1}"); }
        foreach (var kv in taban.Where(x => x.Value > 0).OrderByDescending(x => x.Value)) Console.WriteLine($"  taban {kv.Key} {kv.Value*100:F1}");
        foreach (var id in hareketler) foreach (var tt in (Environment.GetEnvironmentVariable("TT") ?? "0.5").Split(',').Select(F)) { Sifirla(m); m.pv.Poz(id, tt, 1); m.pv.Koru(id); Dbg.Yaz(m.pv, id, tt); if (Environment.GetEnvironmentVariable("POZ") != null) Dok.Yaz(m.kem, m.pv.model, Environment.GetEnvironmentVariable("POZ") + "/" + m.pv.PrefabAdi + "_" + id + "_" + tt.ToString("F2", C) + ".txt"); if (false) Console.WriteLine($"  {id} t{tt} elR {m.pv.kKol[5].position} elL {m.pv.kKol[2].position} kafa {m.pv.kafa.position} bas {m.pv.kHead.position} yawF {m.pv.yaw.forward} kok {m.pv.transform.position}"); } }
      foreach (var id in hareketler) {
        float enCok = 0; string nerede = ""; float ne = 0; var cift = new Dictionary<string, float[]>();
        for (float t = 0; t <= 2.4f + 1e-4f; t += .04f) {
          Sifirla(m); m.pv.Poz(id, t, 1); m.pv.Koru(id); var o = Olcum(m);
          foreach (var kv in o) { float tb; taban.TryGetValue(kv.Key, out tb); float g = kv.Value - Math.Max(0, tb); if (g > esik) { float[] e; if (!cift.TryGetValue(kv.Key, out e) || g > e[0]) cift[kv.Key] = new[] { g, t }; }
            if (g > enCok) { enCok = g; nerede = kv.Key; ne = t; } }
        }
        Console.WriteLine($"{m.pv.PrefabAdi,-18} {id,-12} {enCok * 100,6:F1} cm  {nerede} t={ne:F2}" + (ayrinti ? "  | " + string.Join(" ", cift.OrderByDescending(c => c.Value[0]).Take(6).Select(c => $"{c.Key}:{c.Value[0] * 100:F1}@{c.Value[1]:F2}")) : ""));
      }
    }
  }
}
