// Nişan çözücü eşdeğerliği (2026-12-22 akıcılık denetimi). Shuttle.Aim'in ayırmasız, erken duran sürümü eski sürümle (aşağıda aynen)
// rastgele 60 bin vuruşta karşılaştırılır: çıkan hız BİT BİT aynı olmalı (oyun dengesi ve online tekrar değişmesin). Süre de yazılır.
//   dotnet: bu dosya + Core/*.cs (KareTempoOlc ile aynı kalıp). Çıkış kodu 0 = aynı.
using System; using System.Diagnostics; using BirdieSmash.Core;
static class AimOlc
{
    static void Eski(float fx, float fy, float fz, float tx, float ty, bool byAngle, float val, out float ovx, out float ovy, out float ovz, float kd)
    {
        const float FILE_PAY = Shuttle.FILE_PAY;
        float dx = tx - fx, dy = ty - fy, R = (float)Math.Sqrt(dx * dx + dy * dy); if (R < 1e-3f) R = 1e-3f;
        float ux = dx / R, uy = dy / R;
        Func<float, float, SimResult> sim = (v, a) => { float c = (float)Math.Cos(a); return Shuttle.Simulate(fx, fy, fz, ux * v * c, uy * v * c, v * (float)Math.Sin(a), false, kd); };
        Func<SimResult, float> range = r => (float)Math.Sqrt((r.x - fx) * (r.x - fx) + (r.y - fy) * (r.y - fy));
        Func<SimResult, float> pay = r => r.net == null ? -9 : r.net.z - r.net.lim;
        Func<float, float> hizBul = a => { float l = 1, h = 140; for (int k = 0; k < 18; k++) { float m = (l + h) / 2; if (range(sim(m, a)) < R) l = m; else h = m; } return (l + h) / 2; };
        float lo, hi, vv, aa;
        if (byAngle) { aa = val; vv = hizBul(aa); }
        else { vv = val; lo = -1.2f; hi = .9f; for (int k = 0; k < 18; k++) { float m = (lo + hi) / 2; if (range(sim(vv, m)) < R) lo = m; else hi = m; } aa = (lo + hi) / 2; }
        var r0 = sim(vv, aa);
        if (pay(r0) < FILE_PAY || (byAngle && Math.Abs(range(r0) - R) > .3f))
        {
            if (byAngle)
            {
                float dn = Math.Abs(fy - Court.NET) / Math.Max(.05f, Math.Abs(uy)), a0 = Math.Max(aa + .05f, (float)Math.Atan2(Court.NETH + FILE_PAY - fz, dn) + .05f);
                for (float a2 = a0; a2 < 1.45f; a2 += .06f) { float v2 = hizBul(a2); var r2 = sim(v2, a2); if (pay(r2) >= FILE_PAY && Math.Abs(range(r2) - R) < .3f) { vv = v2; aa = a2; break; } }
            }
            else if (pay(sim(vv, .9f)) >= FILE_PAY)
            {
                lo = aa; hi = .9f; for (int k = 0; k < 14; k++) { float m = (lo + hi) / 2; if (pay(sim(vv, m)) < FILE_PAY) lo = m; else hi = m; } aa = hi;
            }
        }
        float cc = (float)Math.Cos(aa);
        ovx = ux * vv * cc; ovy = uy * vv * cc; ovz = vv * (float)Math.Sin(aa);
    }
    static int Main()
    {
        var rn = new Random(20261222); const int N = 60000; int fark = 0; var a = new float[N, 8]; var e = new float[N, 3]; var y = new float[N, 3];
        for (int i = 0; i < N; i++)
        {   // kortun içi ve biraz dışı, yerden 3,2 m'ye; açı/hız modları, normal ve slice sürüklenmesi
            Func<float, float, float> u = (p, q) => p + (float)rn.NextDouble() * (q - p); bool ac = rn.Next(2) == 0;
            a[i, 0] = u(-.6f, Court.CW + .6f); a[i, 1] = u(-.6f, 2 * Court.NET + .6f); a[i, 2] = u(.05f, 3.2f); a[i, 3] = u(-.3f, Court.CW + .3f);
            a[i, 4] = rn.Next(10) == 0 ? u(0, 2 * Court.NET) : a[i, 1] < Court.NET ? u(Court.NET + .2f, 2 * Court.NET + .3f) : u(-.3f, Court.NET - .2f);
            a[i, 5] = ac ? 1 : 0; a[i, 6] = ac ? u(-.4f, 1.3f) : u(8, 120); a[i, 7] = rn.Next(4) == 0 ? Shuttle.KD * 1.35f : Shuttle.KD;
        }
        var w = Stopwatch.StartNew(); for (int i = 0; i < N; i++) Eski(a[i, 0], a[i, 1], a[i, 2], a[i, 3], a[i, 4], a[i, 5] > 0, a[i, 6], out e[i, 0], out e[i, 1], out e[i, 2], a[i, 7]); double tE = w.Elapsed.TotalMilliseconds;
        long g0 = GC.GetAllocatedBytesForCurrentThread(); w.Restart(); for (int i = 0; i < N; i++) Shuttle.Aim(a[i, 0], a[i, 1], a[i, 2], a[i, 3], a[i, 4], a[i, 5] > 0, a[i, 6], out y[i, 0], out y[i, 1], out y[i, 2], a[i, 7]); double tY = w.Elapsed.TotalMilliseconds; long g = GC.GetAllocatedBytesForCurrentThread() - g0;
        for (int i = 0; i < N; i++) for (int k = 0; k < 3; k++) if (BitConverter.SingleToInt32Bits(e[i, k]) != BitConverter.SingleToInt32Bits(y[i, k])) { if (fark++ < 5) Console.WriteLine("FARK " + i + "/" + k + " " + e[i, k] + " " + y[i, k]); }
        Console.WriteLine(N + " vuruş · eski " + (tE * 1000 / N).ToString("0.0") + " µs · yeni " + (tY * 1000 / N).ToString("0.0") + " µs · yeni çöp " + g + " B · farklı bileşen " + fark);
        Console.WriteLine(fark == 0 ? "TAMAM" : "HATA"); return fark == 0 ? 0 : 1;
    }
}
