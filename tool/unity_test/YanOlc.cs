// Yana kayma ölçümü (2026-12-23, Core/Kadraj.Yan): bot maçlarında oyuncunun gövdesi ve vuruş anında raketi kadrajda mı, kamera ne kadar
// ve ne hızla kayıyor. Unity gerekmez:
//   mcs -out:/tmp/yan.exe tool/unity_test/YanOlc.cs unity/BirdieSmash/Assets/BirdieSmash/Core/*.cs && mono /tmp/yan.exe
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BirdieSmash.Core;

static class YanOlc
{
    static Random rng; static string F(double v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
    static void Oyna(Match M)
    {
        if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && rng.NextDouble() < .05)
        { double u = rng.NextDouble(); if (u < .5) M.SwipeServe((float)(rng.NextDouble() * 60 - 30), -60, .6f); else M.SwipeServe((float)(rng.NextDouble() * 120 - 60), -200, 1.8f); }
        Reach R; if (M.ReachInfo(out R) && rng.NextDouble() < .14)
        {
            double k = rng.NextDouble(); float sp = R.over ? (k < .6 ? 2.3f : k < .8 ? 1.25f : .6f) : (k < .3 ? 2.0f : k < .7 ? 1.2f : .6f);
            M.SwipeShot(new SwipeInput { dx = (float)(rng.NextDouble() * 220 - 110), dy = -(float)(120 + rng.NextDouble() * 150), speed = sp, R = 52, dist = (float)(rng.NextDouble() * 25), side = 1 });
        }
    }
    static float Yari(Kadraj.Kamera c, float e, float y, float z)
    { double r = (c.p - e) * Math.PI / 180; float dy = z - c.h, dz = Court.NET - y - c.Z; return (float)(-dy * Math.Sin(r) + dz * Math.Cos(r)) * c.tv * Kadraj.Genis(c, e) * c.asp; }
    static int Main()
    {
        // en, boy, üst ve alt güvenli alan (pt)
        var E = new[] { new[] { 320, 568, 20, 0 }, new[] { 375, 667, 20, 0 }, new[] { 402, 874, 62, 34 }, new[] { 440, 956, 62, 34 }, new[] { 744, 1133, 24, 20 }, new[] { 1024, 1366, 24, 20 } }; int hata = 0; string[] ad = { "Yayın", "Alçak", "Üstten" };
        Console.WriteLine("ekran · açı · taşan kare (gövde %5'ten çok) önce → sonra · yarısı dışarıda · vuruşta raket dışarıda · kamera kıpırdayan kare · en çok kayma m · hız %99 / en çok m/sn · yön değişimi/dk");
        for (int ki = 0; ki < 3; ki++) foreach (var q in E)
        {
            var c = Kadraj.Coz(q[0], q[1], 0, q[3], q[0], q[1] - q[2] - q[3], ki); int n = 0, t0 = 0, t1 = 0, y0 = 0, y1 = 0, v = 0, r0 = 0, r1 = 0, kip = 0, yon = 0; float azami = 0, sonV = 0, clk = 0; int sm = 0, s0 = 0, s1 = 0; float eks = 0, ptT = -9; var H = new List<float>(); rng = new Random(7);
            for (int seed = 1; seed <= 10; seed++)
            {
                ptT = 9e9f; var M = new Match(seed, new MatchOptions { easy = seed % 3 != 0, target = 11, stil = Match.STIL[Match.STIL_SIRA[seed % 3]], saha = "salon", bestRally = 99 }); var T = new Kadraj.Takip(); var Y = new Kadraj.Yan(); int g = 0;
                while (!M.over && g++ < 60 * 900)
                {
                    Oyna(M); M.Update(1 / 60f); clk += 1 / 60f; float e = T.Egim(c, M.s, M.clock, false), x = Y.Ilerle(c, e, M, false);
                    foreach (var ev in M.events) if (ev.kind == Ev.Hit && ev.who == "me" && M.s != null) { v++; float yr = Yari(c, e, M.s.y, M.s.z), rx = M.s.x - Court.MID; if (Math.Abs(rx) + .1f > yr) r0++; if (Math.Abs(rx - x) + .1f > yr) r1++; }
                    foreach (var ev in M.events) if (ev.kind == Ev.Hit && ev.who == "me" && M.s != null && (M.s.type == "smash" || M.s.type == "jump")) ptT = M.clock;
                    // Baş üstü forehand hazırlığında ve smacın ardından (yakınlaşma sürerken) raketin sağdaki ucu: gövdenin 1,15 m sağı, 1,5 m yükseklik.
                    bool haz = M.icpt != null && M.icpt.who == "me" && M.icpt.overhead && M.s != null && M.s.from == "op" && M.icpt.t - M.s.t < .5f, ard = M.clock >= ptT && M.clock - ptT < .25f;
                    if (haz || ard) { sm++; float pz = ard ? 1 + .09f * (float)Math.Pow(.0005, M.clock - ptT) : 1, yr = Yari(c, e, M.me.y, 1.5f) / pz, ya2 = haz && M.icpt.x < M.me.x - .25f ? -1 : 1, sag = M.me.x - Court.MID + ya2 * 1.15f; if (sag * ya2 > yr) s0++; if ((sag - x) * ya2 > yr) { s1++; eks = Math.Max(eks, ((sag - x) * ya2 - yr) / yr / 2 * 100); } }
                    M.events.Clear(); if (M.s == null) continue; n++; float ya = Yari(c, e, M.me.y, 1.1f), b = M.me.x - Court.MID, G = .45f;
                    float d0 = (Math.Abs(b) + G - ya) / (2 * G), d1 = (Math.Abs(b - x) + G - ya) / (2 * G); if (d0 > .05f) t0++; if (d1 > .05f) t1++; if (d0 > .5f) y0++; if (d1 > .5f) y1++;
                    if (Math.Abs(x) > .02f) kip++; azami = Math.Max(azami, Math.Abs(x)); H.Add(Math.Abs(Y.V)); if (Math.Abs(Y.V) > .1f) { if (sonV != 0 && Math.Sign(Y.V) != Math.Sign(sonV)) yon++; sonV = Y.V; }
                }
            }
            H.Sort(); if (y1 > 0) hata++;
            Console.WriteLine(q[0] + "×" + q[1] + " · " + ad[ki] + " · %" + F(100.0 * t0 / n) + " → %" + F(100.0 * t1 / n) + " · %" + F(100.0 * y0 / n) + " → %" + F(100.0 * y1 / n) + " · " + r0 + " → " + r1 + "/" + v + " · smaç raketi " + F(100.0 * s0 / Math.Max(1, sm)) + "% → " + F(100.0 * s1 / Math.Max(1, sm)) + "% (en çok %" + F(eks) + ") · %" + F(100.0 * kip / n) + " · " + F(azami) + " · " + F(H[H.Count * 99 / 100]) + " / " + F(H.Last()) + " · " + F(yon / (clk / 60)));
        }
        Console.WriteLine(hata == 0 ? "TAMAM" : "YARISI DIŞARIDA KALAN: " + hata); return hata == 0 ? 0 : 1;
    }
}
