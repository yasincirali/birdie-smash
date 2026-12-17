using UnityEngine; using System;
static class Dbg { public static void Yaz(PV pv, string id, float t) {
  Console.WriteLine($"{id} t{t:F2} elR {pv.kKol[5].position} elL {pv.kKol[2].position} dirsekR {pv.kKol[4].position} omuzR {pv.kKol[3].position} bas {pv.BasMerkez} R {pv.BasYaricap:F3} kafa {pv.kafa.position} headbone {pv.kHead.position}"); } }
static class Dok { public static void Yaz(System.Collections.Generic.Dictionary<string, Transform> kem, Transform model, string yol) {
  using (var w = new System.IO.StreamWriter(yol)) foreach (var kv in kem) { var t = kv.Value; var p = model.InverseTransformPoint(t.position); var q = Quaternion.Inverse(model.rotation) * t.rotation;
    w.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1} {2} {3} {4} {5} {6} {7}", kv.Key, p.x, p.y, p.z, q.x, q.y, q.z, q.w)); } } }
