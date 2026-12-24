// GEÇİCİ TANI (2026-12-25, ana sürüme girmez): tek karede ayrılan büyük belleği hangi adım ayırıyor? Duraklar arasındaki mono farkı.
using UnityEngine.Profiling;
namespace BirdieSmash.Game
{
    public static class CopIz
    {
        public static bool Acik; public static System.Text.StringBuilder Rap; static long son; static string once = "-"; static int gc; public static string Pencere = "";
        static readonly System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew(); static double t0;
        public static void N(string ad, bool hep = false)
        {
            if (!Acik) return; long m = Profiler.GetMonoUsedSizeLong(); int c = System.GC.CollectionCount(0); double t = sw.Elapsed.TotalMilliseconds;
            if (hep || m - son >= 49152 || c != gc) Rap.AppendLine("cop_iz " + Pencere + " kare " + UnityEngine.Time.frameCount + " · " + once + " > " + ad + " · " + (m - son) + " B · " + (t - t0).ToString("0.0") + " ms" + (c != gc ? " · GC" : ""));
            son = Profiler.GetMonoUsedSizeLong(); gc = c; once = ad; t0 = sw.Elapsed.TotalMilliseconds;
        }
    }
}
