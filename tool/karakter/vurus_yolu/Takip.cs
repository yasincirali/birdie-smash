// Vuruştan sonraki takip (takip.py): PlayerView'ın kol zinciri uzanma dahil, mono'da. Uzan/UzanKol kaynaktan alınır (U.cs), Core yerine küçük vekiller.
using UnityEngine; using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Globalization;
public class AthS { public float jump, sw, swHiz, tmX, tmY, tmZ, x, y, svx, svy, prepT = float.NaN; public int tmN; }
public class ShS { public bool serve; public string from; public bool dead; public float x, y, z; } public class IcS { public string who = "me"; public float x, y, z; } public class MacS { public ShS s; public IcS icpt; }
static class Kit { public static Vector3 W(float x, float y, float z) => new Vector3(x, z, y); }
public partial class PV { Vector3? hazirKafa = null; string Kim => "me"; Vector3? KafaVurusta(string c) => null; public float TaniJ; public bool isMe; readonly Dictionary<string, Vector3> kafaHit = new Dictionary<string, Vector3>();
  bool UzanHazir(AthS o, MacS M) => o.sw <= 0 && !float.IsNaN(o.prepT) && o.prepT < UST_GIR && o.prepT > -UST_GEC;
  // T: temas noktası (köke göre: sağ, yukarı, öne). o.tmN temasta artar. Kök j kadar yükselir (oyundaki sıçrama + UstYukselt).
  public void Adim(string clip, float ph, AthS o, MacS M, float dt) {
    cur = clip; if (!vurusOmuz.ContainsKey(clip)) { UstKol(clip, ph, 1); Vector3 a = kKol[3].position; vurusOmuz[clip] = new Vector4(a.x, a.y, a.z, (kKol[4].position - a).magnitude + (kKol[5].position - kKol[4].position).magnitude + (kafa.position - kKol[5].position).magnitude); kafaHit[clip] = kafa.position; return; }
    float j = Mathf.Sin(Mathf.Min(1, o.jump) * Mathf.PI) * .5f; j += UstYukselt(o, M, clip, j, dt); TaniJ = j; transform.position = Vector3.up * j;
    UstKol(clip, ph, 1); VurusYolu(clip, ph, 1); hazirKafa = UzanHazir(o, M) ? kafaHit[clip] : (Vector3?)null;
    Uzan(o, M, 0); UzanKol(); TakipYolu(o); BasCekil(o, ph, kHead.rotation); GirmeKoru(); BilekAnatomi(); }
}
static class T { static CultureInfo C = CultureInfo.InvariantCulture; static float F(string s) => float.Parse(s, C);
  static void Main(string[] a) {   // carpisma.json k.txt prefab mod cikti yol.bytes
    var tx = File.ReadAllText(a[0]); int i = 0;
    while ((i = tx.IndexOf("\"bas\"", i)) >= 0) { int q1 = tx.LastIndexOf('"', tx.LastIndexOf('{', i) - 1), q0 = tx.LastIndexOf('"', q1 - 1); int x = tx.IndexOf('[', i), b = tx.IndexOf(']', x); var p = tx.Substring(x + 1, b - x - 1).Split(','); PV.carp[tx.Substring(q0 + 1, q1 - q0 - 1)] = new Vector4(F(p[0]), F(p[1]), F(p[2]), F(p[3])); i = b; }
    PV.YOL_YOL = a[5]; var pv = new PV(); pv.PrefabAdi = a[2]; pv.transform = new Transform("pv"); pv.yaw = new Transform("yaw", pv.transform); pv.model = new Transform("model", pv.yaw); pv.model.localScale = Vector3.one * 1.75f;
    var kem = new List<Transform>(); var ad = new Dictionary<string, int>(); var sr = new StreamReader(a[1]); string l; bool kur = false; var say = new BinaryWriter(File.Create(a[4])); Func<string, Transform> K = n => ad.ContainsKey(n) ? kem[ad[n]] : null;
    var o = new AthS(); var M = new MacS { s = new ShS { from = "me" } };
    while ((l = sr.ReadLine()) != null) {
      var p = l.Split(' '); if (p[0] == "K") { var t = new Transform(p[1], p[2] == "-" ? pv.model : kem[ad[p[2]]]); ad[p[1]] = kem.Count; kem.Add(t); continue; }
      pv.transform.position = Vector3.zero; foreach (var t in kem) { var v = sr.ReadLine().Split(' '); t.position = new Vector3(F(v[0]), F(v[1]), F(v[2])) * 1.75f; t.rotation = new Quaternion(F(v[3]), F(v[4]), F(v[5]), F(v[6])); }
      if (!kur) { kur = true; pv.kHead = K("head"); pv.kHip = K("pelvis"); pv.kafa = K("kafa"); pv.kKol = new[] { "upperarm_l", "lowerarm_l", "hand_l", "upperarm_r", "lowerarm_r", "hand_r" }.Select(K).ToArray(); pv.kBacak = new Transform[6]; foreach (var n in new[] { "spine_01", "spine_02", "spine_03" }) if (K(n) != null) pv.kOmurga.Add(K(n)); pv.Kur(); }
      // F klip faz sw swHiz jump prepT x y z temas(0/1) dt topY ben(0/1)
      if (p[1] != "-") { o.sw = F(p[3]); o.swHiz = F(p[4]); o.jump = F(p[5]); o.prepT = F(p[6]); o.tmX = F(p[7]); o.tmZ = F(p[8]); o.tmY = F(p[9]); if (p[10] == "1") o.tmN++; pv.isMe = p[13] == "1"; M.s.from = o.sw > 0 ? "me" : "op"; M.s.x = o.tmX; M.s.y = o.tmY; M.s.z = F(p[12]); M.icpt = new IcS { x = o.tmX, y = o.tmY, z = F(p[12]) }; pv.Adim(p[1], F(p[2]), o, M, F(p[11])); }
      foreach (var t in kem) { var q = t.position / 1.75f; var r = t.rotation; foreach (var x in new[] { q.x, q.y, -q.z, -r.x, -r.y, r.z, r.w }) say.Write(x); } say.Write(pv.TaniUzanW); say.Write(pv.TaniBilekAsim); say.Write(pv.TaniJ);
    } say.Close(); } }
