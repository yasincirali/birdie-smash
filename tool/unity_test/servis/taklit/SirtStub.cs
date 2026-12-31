using UnityEngine;
namespace BirdieSmash.Game { public class SirtHareket : MonoBehaviour { public bool Canli { get { return false; } } }
public static class SirtAg { public static bool Var(string id) => false; public static Transform Kur(params object[] a) => null; public static GameObject Duz(Transform k,string i)=>null; public static Aksesuar.HazirVeri Ayak(string id, Color? r=null)=>null; public static Mesh Uzak(Mesh m)=>null; }
public static class SapkaAg { public static Mesh Tuysuz(Mesh m,string s)=>m; public static float[] Maskot(string b,out float e){e=1;return null;} public static bool Var(string id)=>false; public static Transform Kur(params object[] a)=>null; }
public static class YuzAg { public static bool Var(string id)=>false; public static Transform Kur(params object[] a)=>null; } }
namespace UnityEngine { public struct CombineInstance{public Mesh mesh;public int subMeshIndex;public Matrix4x4 transform;} public static class ShimEk{ public static void CombineMeshes(this Mesh m,CombineInstance[] c,bool a=true,bool b=true){} } }
namespace BirdieSmash.Game { public static class Fx { public static Color VurusRenk(string s)=>Color.white; } }
