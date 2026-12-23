using UnityEngine; using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Globalization;
public class MimikSet { public Transform kok; public Vector3 agiz; }
public partial class PV {
  public Transform transform, yaw, model, kHead, kHip, kafa; public Transform[] kKol, kBacak; public readonly List<Transform> kOmurga = new List<Transform>();
  public string PrefabAdi, cur; public MimikSet mimik; public static Dictionary<string, Vector4> carp = new Dictionary<string, Vector4>(); public bool hakem = false; public object anim = new object(); public Quaternion calib = Quaternion.identity; public static string YOL_YOL;
  void ZincirKur() { } void MimikPoz(string id, float t, float w, bool rm) { }
  static Vector4? CarpismaBul(string ad) { Vector4 r; return carp.TryGetValue(ad, out r) ? r : (Vector4?)null; }
  public static Dictionary<string, float[]> govHam = new Dictionary<string, float[]>(); static float[] GovdeBul(string ad) { float[] r; return govHam.TryGetValue(ad, out r) ? r : null; }
  static float ClipTime(string c, float ph) { int n; return BirdieSmash.Core.Match.CLIP_N.TryGetValue(c, out n) && n > 1 ? Mathf.Clamp01((ph * n - .5f) / (n - 1)) : Mathf.Clamp01(ph); }
  public void Kur() { BasKur(); }
  public void Poz(string clip, float ph, string mod) { cur = clip; if (mod.Contains("u")) UstKol(clip, ph, 1);
#if YOL
    if (mod.Contains("y")) VurusYolu(clip, ph, 1);
#endif
    if (mod.Contains("g")) GirmeKoru(); if (mod.Contains("b")) BilekAnatomi(); }
  public float Asim => TaniBilekAsim;
}
static class Match { public static Dictionary<string, float> CLIP_HIT = BirdieSmash.Core.Match.CLIP_HIT; }
static class P {
  static CultureInfo C = CultureInfo.InvariantCulture; static float F(string s) => float.Parse(s, C);
  static void Main(string[] a) {   // carpisma.json kemik.txt model mod cikti.bin
    var tx = File.ReadAllText(a[0]); int i = 0;
    while ((i = tx.IndexOf("\"bas\"", i)) >= 0) { int q1 = tx.LastIndexOf('"', tx.LastIndexOf('{', i) - 1), q0 = tx.LastIndexOf('"', q1 - 1); int x = tx.IndexOf('[', i), b = tx.IndexOf(']', x); var p = tx.Substring(x + 1, b - x - 1).Split(','); PV.carp[tx.Substring(q0 + 1, q1 - q0 - 1)] = new Vector4(F(p[0]), F(p[1]), F(p[2]), F(p[3])); i = b; }
    PV.YOL_YOL = a.Length > 5 ? a[5] : null; var pv = new PV(); pv.PrefabAdi = a[2]; pv.transform = new Transform("pv"); pv.yaw = new Transform("yaw", pv.transform); pv.model = new Transform("model", pv.yaw); pv.model.localScale = Vector3.one * 1.75f;
    var kem = new List<Transform>(); var ust = new List<int>(); var ad = new Dictionary<string, int>(); var sr = new StreamReader(a[1]); string l; bool kur = false; var say = new BinaryWriter(File.Create(a[4]));
    Func<string, Transform> K = n => ad.ContainsKey(n) ? kem[ad[n]] : null; var yaz = new[] { "upperarm_l", "lowerarm_l", "hand_l", "upperarm_r", "lowerarm_r", "hand_r" };
    while ((l = sr.ReadLine()) != null) {
      var p = l.Split(' ');
      if (p[0] == "K") { var t = new Transform(p[1], p[2] == "-" ? pv.model : kem[ad[p[2]]]); ad[p[1]] = kem.Count; kem.Add(t); continue; }
      string clip = p[1]; float ph = F(p[3]); foreach (var t in kem) { var v = sr.ReadLine().Split(' '); t.position = new Vector3(F(v[0]), F(v[1]), F(v[2])) * 1.75f; t.rotation = new Quaternion(F(v[3]), F(v[4]), F(v[5]), F(v[6])); }
      if (!kur) { kur = true; pv.kHead = K("head"); pv.kHip = K("pelvis"); pv.kKol = yaz.Select(K).ToArray(); pv.kBacak = new Transform[6]; pv.Kur(); }
      pv.Poz(clip, ph, a[3]);
      foreach (var n in yaz) { var t = K(n); var q = t.position / 1.75f; var r = t.rotation; foreach (var x in new[] { q.x, q.y, -q.z, -r.x, -r.y, r.z, r.w }) say.Write(x); } say.Write(pv.Asim); say.Write(pv.GirmeTani);
    }
    say.Close();
  }
}
