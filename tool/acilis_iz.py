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
d('EkranTuru.cs','            if (kip == "kordaj") {','            if (kip == "acilis") { for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null; AcilisIz.Not("perde acildi"); for (int i = 0; i < 12; i++) yield return null; File.WriteAllText(Path.Combine(dir, "acilis.csv"), AcilisIz.Yaz()); Application.Quit(0); yield break; }\n            if (kip == "kordaj") {')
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
    [DefaultExecutionOrder(32000)] public class AcilisIzSon : MonoBehaviour { void LateUpdate() { AcilisIz.Gec(); } }
}
''')
