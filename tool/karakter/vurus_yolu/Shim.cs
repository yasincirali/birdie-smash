using System.Linq; using System; using System.Collections.Generic;
namespace UnityEngine {
public struct Vector3 {
  public float x, y, z;
  public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
  public static Vector3 zero => new Vector3(0,0,0); public static Vector3 one => new Vector3(1,1,1);
  public static Vector3 up => new Vector3(0,1,0); public static Vector3 right => new Vector3(1,0,0); public static Vector3 forward => new Vector3(0,0,1);
  public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x+b.x,a.y+b.y,a.z+b.z);
  public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x-b.x,a.y-b.y,a.z-b.z);
  public static Vector3 operator -(Vector3 a) => new Vector3(-a.x,-a.y,-a.z);
  public static Vector3 operator *(Vector3 a, float d) => new Vector3(a.x*d,a.y*d,a.z*d);
  public static Vector3 operator *(float d, Vector3 a) => new Vector3(a.x*d,a.y*d,a.z*d);
  public static Vector3 operator /(Vector3 a, float d) => new Vector3(a.x/d,a.y/d,a.z/d);
  public static bool operator ==(Vector3 a, Vector3 b) => (a-b).sqrMagnitude < 1e-10f;
  public static bool operator !=(Vector3 a, Vector3 b) => !(a==b);
  public override bool Equals(object o) => o is Vector3 v && v == this; public override int GetHashCode() => 0;
  public float sqrMagnitude => x*x+y*y+z*z; public float magnitude => (float)Math.Sqrt(sqrMagnitude);
  public Vector3 normalized { get { float m = magnitude; return m > 1e-5f ? this / m : zero; } }
  public void Normalize() { var n = normalized; x = n.x; y = n.y; z = n.z; }
  public static float Dot(Vector3 a, Vector3 b) => a.x*b.x+a.y*b.y+a.z*b.z;
  public static Vector3 Cross(Vector3 a, Vector3 b) => new Vector3(a.y*b.z-a.z*b.y, a.z*b.x-a.x*b.z, a.x*b.y-a.y*b.x);
  public static Vector3 ProjectOnPlane(Vector3 v, Vector3 n) { float s = Dot(n,n); if (s < 1e-15f) return v; return v - n * (Dot(v,n)/s); }
  public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { t = Mathf.Clamp01(t); return a + (b-a)*t; }
  public static float Distance(Vector3 a, Vector3 b) => (a-b).magnitude;
  public static float Angle(Vector3 a, Vector3 b) { float d = (float)Math.Sqrt(a.sqrMagnitude*b.sqrMagnitude); if (d < 1e-15f) return 0; return (float)(Math.Acos(Mathf.Clamp(Dot(a,b)/d,-1,1))*180/Math.PI); }
  public static float SignedAngle(Vector3 a, Vector3 b, Vector3 ax) { float an = Angle(a,b); float s = Math.Sign(Dot(ax, Cross(a,b))); return an * (s == 0 ? 1 : s); }
  public static Vector3 Slerp(Vector3 a, Vector3 b, float t) {
    t = Mathf.Clamp01(t); float ma = a.magnitude, mb = b.magnitude; if (ma < 1e-6f || mb < 1e-6f) return Lerp(a,b,t);
    Vector3 na = a/ma, nb = b/mb; float d = Mathf.Clamp(Dot(na,nb),-1,1); float th = (float)Math.Acos(d)*t;
    Vector3 rel = (nb - na*d); if (rel.sqrMagnitude < 1e-10f) { rel = Cross(na, Math.Abs(na.x) < .9f ? right : up); }
    rel = rel.normalized; return (na*(float)Math.Cos(th) + rel*(float)Math.Sin(th)) * (ma + (mb-ma)*t); }
  public override string ToString() => $"({x:F3}, {y:F3}, {z:F3})"; public string ToString(string f) => ToString();
}
public struct Vector4 { public float x,y,z,w; public Vector4(float x,float y,float z,float w){this.x=x;this.y=y;this.z=z;this.w=w;} }
public struct Quaternion {
  public float x,y,z,w; public Quaternion(float x,float y,float z,float w){this.x=x;this.y=y;this.z=z;this.w=w;}
  public static Quaternion identity => new Quaternion(0,0,0,1);
  public static Quaternion operator *(Quaternion a, Quaternion b) => new Quaternion(
    a.w*b.x + a.x*b.w + a.y*b.z - a.z*b.y, a.w*b.y + a.y*b.w + a.z*b.x - a.x*b.z,
    a.w*b.z + a.z*b.w + a.x*b.y - a.y*b.x, a.w*b.w - a.x*b.x - a.y*b.y - a.z*b.z);
  public static Vector3 operator *(Quaternion q, Vector3 v) {
    Vector3 u = new Vector3(q.x,q.y,q.z); float s = q.w;
    return u*(2*Vector3.Dot(u,v)) + v*(s*s - Vector3.Dot(u,u)) + Vector3.Cross(u,v)*(2*s); }
  public static bool operator ==(Quaternion a, Quaternion b) => Math.Abs(Dot(a,b)) > 1 - 1e-7f;
  public static bool operator !=(Quaternion a, Quaternion b) => !(a==b);
  public override bool Equals(object o) => o is Quaternion q && q == this; public override int GetHashCode() => 0;
  static float Dot(Quaternion a, Quaternion b) => a.x*b.x+a.y*b.y+a.z*b.z+a.w*b.w;
  Quaternion N() { float m = (float)Math.Sqrt(x*x+y*y+z*z+w*w); return m < 1e-9f ? identity : new Quaternion(x/m,y/m,z/m,w/m); }
  public static Quaternion AngleAxis(float deg, Vector3 ax) { ax = ax.normalized; if (ax.sqrMagnitude < 1e-9f) return identity; float h = deg*(float)Math.PI/360; float s = (float)Math.Sin(h); return new Quaternion(ax.x*s, ax.y*s, ax.z*s, (float)Math.Cos(h)); }
  public static Quaternion Inverse(Quaternion q) => new Quaternion(-q.x,-q.y,-q.z,q.w);
  public static Quaternion FromToRotation(Vector3 a, Vector3 b) {
    a = a.normalized; b = b.normalized; float d = Vector3.Dot(a,b);
    if (d > 1 - 1e-7f) return identity;
    if (d < -1 + 1e-7f) { Vector3 ax = Vector3.Cross(a, Vector3.right); if (ax.sqrMagnitude < 1e-6f) ax = Vector3.Cross(a, Vector3.up); return AngleAxis(180, ax); }
    Vector3 c = Vector3.Cross(a,b); return new Quaternion(c.x,c.y,c.z,1+d).N(); }
  public static float Angle(Quaternion a, Quaternion b) { float d = Math.Min(Math.Abs(Dot(a.N(),b.N())), 1f); return d > 1 - 1e-6f ? 0 : (float)(Math.Acos(d)*2*180/Math.PI); }
  public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { return SlerpU(a,b,Mathf.Clamp01(t)); }
  public static Quaternion SlerpUnclamped(Quaternion a, Quaternion b, float t) => SlerpU(a,b,t);
  static Quaternion SlerpU(Quaternion a, Quaternion b, float t) {
    float d = Dot(a,b); if (d < 0) { b = new Quaternion(-b.x,-b.y,-b.z,-b.w); d = -d; }
    if (d > .9995f) return new Quaternion(a.x+(b.x-a.x)*t, a.y+(b.y-a.y)*t, a.z+(b.z-a.z)*t, a.w+(b.w-a.w)*t).N();
    double th = Math.Acos(d), s = Math.Sin(th); float wa = (float)(Math.Sin((1-t)*th)/s), wb = (float)(Math.Sin(t*th)/s);
    return new Quaternion(a.x*wa+b.x*wb, a.y*wa+b.y*wb, a.z*wa+b.z*wb, a.w*wa+b.w*wb).N(); }
  public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDeg) { float an = Angle(from,to); if (an < 1e-4f) return to; return SlerpU(from,to,Math.Min(1f, maxDeg/an)); }
  public static Quaternion Euler(float x, float y, float z) => AngleAxis(y, Vector3.up) * AngleAxis(x, Vector3.right) * AngleAxis(z, Vector3.forward);
  public static Quaternion LookRotation(Vector3 f, Vector3 u) { f = f.normalized; Vector3 r = Vector3.Cross(u,f).normalized; u = Vector3.Cross(f,r);
    var q1 = FromToRotation(Vector3.forward, f); var u1 = q1 * Vector3.up; return FromToRotation(u1, u) * q1; }
}
public static class Mathf {
  public const float PI = (float)Math.PI, Rad2Deg = 180f/(float)Math.PI, Deg2Rad = (float)Math.PI/180f;
  public static float Sin(float a) => (float)Math.Sin(a); public static float Tan(float a) => (float)Math.Tan(a); public static float Cos(float a) => (float)Math.Cos(a);
  public static float Sqrt(float a) => (float)Math.Sqrt(a); public static float Abs(float a) => Math.Abs(a);
  public static float Pow(float a, float b) => (float)Math.Pow(a,b); public static float Floor(float a) => (float)Math.Floor(a);
  public static float Atan2(float y, float x) => (float)Math.Atan2(y,x); public static float Acos(float a) => (float)Math.Acos(a);
  public static float Min(float a, float b) => Math.Min(a,b); public static float Max(float a, float b) => Math.Max(a,b);
  public static int Min(int a, int b) => Math.Min(a,b); public static int Max(int a, int b) => Math.Max(a,b);
  public static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v; public static float Clamp01(float v) => Clamp(v,0,1);
  public static float Lerp(float a, float b, float t) => a + (b-a)*Clamp01(t);
  public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); t = -2*t*t*t + 3*t*t; return b*t + a*(1-t); }
  public static float Repeat(float t, float l) => Clamp(t - Floor(t/l)*l, 0, l);
  public static float Sign(float f) => f >= 0 ? 1 : -1;
  public static float MoveTowards(float c, float t, float d) => Math.Abs(t-c) <= d ? t : c + Math.Sign(t-c)*d;
  public static float PingPong(float t, float l) { t = Repeat(t, l*2); return l - Math.Abs(t - l); }
}
public class GameObject { public bool activeSelf = true, activeInHierarchy = true; public void SetActive(bool b) { activeSelf = b; } }
public class Transform : System.Collections.IEnumerable {
  public string name; Transform par; public readonly List<Transform> cocuk = new List<Transform>();
  public Vector3 localPosition = Vector3.zero; public Quaternion localRotation = Quaternion.identity; public Vector3 localScale = Vector3.one;
  public GameObject gameObject = new GameObject();
  public Transform(string n, Transform p = null) { name = n; parent = p; }
  public Transform parent { get => par; set { par?.cocuk.Remove(this); par = value; par?.cocuk.Add(this); } }
  public System.Collections.IEnumerator GetEnumerator() => cocuk.GetEnumerator();
  public T[] GetComponentsInChildren<T>() where T : class { var l = new List<Transform>(); System.Action<Transform> g = null; g = t => { l.Add(t); foreach (var c in t.cocuk) g(c); }; g(this); return l.Select(x => x as T).ToArray(); }
  public float S => par == null ? localScale.x : par.S * localScale.x;
  public Vector3 lossyScale => new Vector3(S,S,S);
  public Quaternion rotation { get => par == null ? localRotation : par.rotation * localRotation; set => localRotation = par == null ? value : Quaternion.Inverse(par.rotation) * value; }
  public Vector3 position { get => par == null ? localPosition : par.TransformPoint(localPosition); set => localPosition = par == null ? value : par.InverseTransformPoint(value); }
  public Vector3 TransformPoint(Vector3 p) => position + rotation * (p * S);
  public Vector3 InverseTransformPoint(Vector3 p) => Quaternion.Inverse(rotation) * (p - position) / S;
  public Vector3 TransformDirection(Vector3 d) => rotation * d; public Vector3 InverseTransformDirection(Vector3 d) => Quaternion.Inverse(rotation) * d;
  public Vector3 up => rotation * Vector3.up; public Vector3 right => rotation * Vector3.right; public Vector3 forward => rotation * Vector3.forward;
  public bool IsChildOf(Transform t) { for (var x = this; x != null; x = x.par) if (x == t) return true; return false; }
  public Transform Find(string n) { foreach (var c in cocuk) if (c.name == n) return c; return null; }
}
public static class Time { public static int frameCount; }
}
namespace UnityEngine {
public struct Vector2 {
  public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; }
  public static Vector2 operator *(Vector2 a, float k) => new Vector2(a.x*k, a.y*k);
  public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { t = Mathf.Clamp01(t); return new Vector2(a.x+(b.x-a.x)*t, a.y+(b.y-a.y)*t); }
}
}
