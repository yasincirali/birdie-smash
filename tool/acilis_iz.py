# Geçici ölçüm (yalnız ekran/kisa-acilis-* deneme dalı, ana dala girmez): açılışta her karenin süresi parçalara ayrılır.
import sys,re
S=sys.argv[1]+'/unity/BirdieSmash/Assets/BirdieSmash/Game/'
def d(f,a,b,n=1):
    t=open(S+f,encoding='utf-8-sig').read(); assert t.count(a)>=1,(f,a); t=t.replace(a,b,n); open(S+f,'w',encoding='utf-8').write(t)
d('Sfx.cs','        void IsitIsle()\n','        void IsitIsle() { AcilisIz.Bas(0); IsitIsle0(); AcilisIz.Bit(0); }\n        void IsitIsle0()\n')
d('GameRoot.cs','        void Update()\n','        void Update() { AcilisIz.Bas(1); Update0(); AcilisIz.Bit(1); }\n        void Update0()\n')
d('GameRoot.cs','        void LateUpdate()\n','        void LateUpdate() { AcilisIz.Bas(5); LateUpdate0(); AcilisIz.Bit(5); }\n        void LateUpdate0()\n')
d('GameRoot.cs','        void Awake()\n','        void Awake() { AcilisIz.Not("Awake"); Awake0(); AcilisIz.Not("Awake bitti"); }\n        void Awake0()\n')
d('PlayerView.cs','public void Show(Athlete o, Match M, float dt) {','public void Show(Athlete o, Match M, float dt) { AcilisIz.Bas(2); Show0(o, M, dt); AcilisIz.Bit(2); }\n        void Show0(Athlete o, Match M, float dt) {')
d('Hud.cs','        void Update()\n','        void Update() { AcilisIz.Bas(3); Update0(); AcilisIz.Bit(3); }\n        void Update0()\n')
d('Vitrin.cs','        void Update()\n','        void Update() { AcilisIz.Bas(4); Update0(); AcilisIz.Bit(4); }\n        void Update0()\n')
d('EkranTuru.cs','            if (kip == "kordaj") {','            if (kip == "acilis") { for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null; AcilisIz.Not("perde acildi"); for (int i = 0; i < 12; i++) yield return null; File.WriteAllText(Path.Combine(dir, "acilis.csv"), AcilisIz.Yaz()); yield return AcilisDene(); Application.Quit(0); yield break; }\n            if (kip == "kordaj") {')
open(S+'AcilisIz.cs','w').write('''using UnityEngine; using System.Collections; using System.Collections.Generic; using System.Text; using Unity.Profiling;
namespace BirdieSmash.Game
{
    [DefaultExecutionOrder(-32000)] public class AcilisIz : MonoBehaviour
    {
        const int N = 6; static readonly System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew(); static readonly double[] top = new double[N], bas = new double[N]; static readonly int[] der = new int[N]; static readonly StringBuilder sb = new StringBuilder(); static readonly StringBuilder not = new StringBuilder();
        static double Ms { get { return sw.Elapsed.TotalMilliseconds; } }
        public static void Bas(int i) { if (der[i]++ == 0) bas[i] = Ms; } public static void Bit(int i) { if (--der[i] == 0) top[i] += Ms - bas[i]; }
        public static void Not(string s) { not.AppendLine("# " + s + ";" + Time.realtimeSinceStartup.ToString("0.000") + ";kare " + Time.frameCount); }
        double t0, t1, t2, kam, kb; int gc; string kad = ""; ProfilerRecorder[] r; static readonly string[] AD = { "Triangles Count", "Draw Calls Count", "SetPass Calls Count", "Shadow Casters Count" };
        public static double geç;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Kur() { Not("ilk kod"); var g = new GameObject("iz"); DontDestroyOnLoad(g); g.AddComponent<AcilisIz>(); g.AddComponent<AcilisIzSon>(); }
        void Awake() { r = new ProfilerRecorder[AD.Length]; for (int i = 0; i < r.Length; i++) r[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, AD[i]); Camera.onPreRender += c => { kb = Ms; }; Camera.onPostRender += c => { kam += Ms - kb; kad += c.name + "=" + (Ms - kb).ToString("0") + "/" + c.pixelWidth + "x" + c.pixelHeight + " "; };
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += (x, c) => { kb = Ms; }; UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += (x, c) => { kam += Ms - kb; kad += c.name + "=" + (Ms - kb).ToString("0") + "/" + c.pixelWidth + "x" + c.pixelHeight + " "; }; sb.AppendLine("kare;an;toplam;update;guncelleme_sonrasi_cizim;sunum;isit;gameroot;show;hud;vitrin;lateroot;kamera;gc;ucgen;cizim;setpass;golge;kameralar"); StartCoroutine(Son()); }
        void Update()
        {
            double n = Ms; if (t0 > 0) { sb.Append(Time.frameCount - 1).Append(';').Append(Time.realtimeSinceStartup.ToString("0.000")); foreach (var v in new[] { n - t0, geç - t0, t2 - geç, n - t2 }) sb.Append(';').Append(v.ToString("0.0")); for (int i = 0; i < N; i++) sb.Append(';').Append(top[i].ToString("0.0")); sb.Append(';').Append(kam.ToString("0.0")).Append(';').Append(System.GC.CollectionCount(0) - gc); for (int i = 0; i < r.Length; i++) sb.Append(';').Append(r[i].Valid ? r[i].LastValue : -1); sb.Append(';').AppendLine(kad); }
            for (int i = 0; i < N; i++) top[i] = 0; kam = 0; kad = ""; gc = System.GC.CollectionCount(0); t0 = Ms;
        }
        IEnumerator Son() { var w = new WaitForEndOfFrame(); for (;;) { yield return w; t2 = Ms; } }
        public static string Yaz() { return not.ToString() + sb.ToString(); }
        public static void Gec() { geç = Ms; }
    }
    [DefaultExecutionOrder(32000)] public class AcilisIzSon : MonoBehaviour { public static Camera zor; void LateUpdate() { if (zor != null) zor.cullingMask = ~0; AcilisIz.Gec(); } }
}
''')

open(S+'EkranTuruAcilisDene.cs','w').write("""using UnityEngine; using System.IO; using System.Text; using System.Reflection; using System.Collections; using System.Collections.Generic; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        StringBuilder ad = new StringBuilder(); Component AdAl(string n) { return (Component)typeof(GameRoot).GetField(n, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(root); }
        IEnumerator AdOlc(string ad0) { yield return null; yield return null; float t = Time.realtimeSinceStartup; for (int i = 0; i < 3; i++) yield return null; ad.AppendLine(ad0 + ";" + ((Time.realtimeSinceStartup - t) * 1000 / 3).ToString("0")); File.WriteAllText(Path.Combine(dir, "dene.csv"), ad.ToString()); }
        IEnumerator AdGizle(string isim, System.Func<Renderer, bool> f, params string[] kim)
        {
            var l = new List<Renderer>(); foreach (var k in kim) { var c = AdAl(k); if (c != null) foreach (var r in c.GetComponentsInChildren<Renderer>(true)) if (r.enabled && (f == null || f(r))) { r.enabled = false; l.Add(r); } }
            yield return AdOlc(isim + "(" + l.Count + ")"); foreach (var r in l) if (r != null) r.enabled = true;
        }
        void AdDok(string on)
        {
            foreach (var k in new[] { "me", "op", "shuttle", "hk1", "hk2" }) { var c = AdAl(k); if (c == null) continue; ad.AppendLine("# " + on + " " + k + " yer " + c.transform.position.ToString("F2")); foreach (var r in c.GetComponentsInChildren<Renderer>(true)) { var m = r is SkinnedMeshRenderer ? ((SkinnedMeshRenderer)r).sharedMesh : r.GetComponent<MeshFilter>() != null ? r.GetComponent<MeshFilter>().sharedMesh : null; long u = 0; if (m != null) for (int i = 0; i < m.subMeshCount; i++) u += m.GetIndexCount(i) / 3; if (r.gameObject.activeInHierarchy && r.enabled) ad.AppendLine("  " + r.name + ";gor " + (r.isVisible ? 1 : 0) + ";ucgen " + u + ";orta " + r.bounds.center.ToString("F2") + ";boy " + r.bounds.size.ToString("F2") + ";" + (r.sharedMaterial != null ? r.sharedMaterial.shader.name + "/" + r.sharedMaterial.renderQueue : "-")); } }
            var cam = root.cam; ad.AppendLine("# " + on + " kamera " + cam.transform.position.ToString("F2") + " " + cam.transform.eulerAngles.ToString("F1")); var rt = new RenderTexture(390, 845, 24); var h = cam.targetTexture; int ms = cam.cullingMask; cam.cullingMask = ~0; cam.targetTexture = rt; cam.Render(); cam.targetTexture = h; cam.cullingMask = ms; var e = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(390, 845, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 390, 845), 0, 0); t.Apply(); RenderTexture.active = e; File.WriteAllBytes(Path.Combine(dir, on + ".png"), t.EncodeToPNG()); Destroy(rt);
        }
        IEnumerator AcilisDene()
        {
            AcilisIzSon.zor = root.cam; yield return AdOlc("menu hepsi"); AdDok("menu"); yield return AdGizle("menu ben gizli", null, "me"); yield return AdGizle("menu ben raket gizli", r => r.name.Contains("raket") || r.name.Contains("tel") || r.name.Contains("sap"), "me"); yield return AdGizle("menu rakip gizli", null, "op"); yield return AdGizle("menu top gizli", null, "shuttle"); yield return AdGizle("menu hakem gizli", null, "hk1", "hk2"); yield return AdGizle("menu figurler gizli", null, "me", "op", "hk1", "hk2", "shuttle"); yield return AdOlc("menu hepsi 2"); AcilisIzSon.zor = null;
            root.StartMatch(false, false, false); botAcik = false; for (int i = 0; i < 80; i++) yield return null; var M = root.match; ad.AppendLine("# mac servis " + M.server + " s " + (M.s != null) + " klip " + M.me.svClip); yield return AdOlc("servis bekle"); AdDok("servis"); yield return AdGizle("servis ben gizli", null, "me"); yield return AdGizle("servis ben raket gizli", r => r.name.Contains("raket") || r.name.Contains("tel") || r.name.Contains("sap"), "me"); yield return AdGizle("servis rakip gizli", null, "op"); yield return AdGizle("servis top gizli", null, "shuttle"); yield return AdOlc("servis bekle 2");
            File.WriteAllText(Path.Combine(dir, "dene.csv"), ad.ToString());
        }
    }
}
""")
if len(sys.argv)>2 and sys.argv[2]=='duz':
    d('Hud.cs','        public bool PerdeKapali {','        public static bool Duz = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-bsduz") >= 0; int acilisCizim; public bool AcilisOrtuk { get { return Duz && perdeAcilis && perdeEvre == 2 && ++acilisCizim > 4; } }\n        public bool PerdeKapali {')
    d('UI/UiKok.cs','SahneCiz(pv || o > 0, true);','SahneCiz((pv || o > 0) && !(hud != null && hud.AcilisOrtuk), true);')
