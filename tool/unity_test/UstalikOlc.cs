// Vuruş ustalığı eşik ölçümü (2026-12-20, Core/Ustalik). Bot maçlarında (11 sayı, Kolay ve Usta karışık) çizgi başına maç
// ortalaması: temas ve tam orta. Eşikler buna göre: bronz ~3–5 maç, gümüş ~20, altın ~80 (yaygın vuruş). Bot insan değil;
// sayı büyüklük sırasını verir. Kural kontrolleri BotMac Ustaliklar()'da.
//   mcs -out:/tmp/ustolc.exe tool/unity_test/UstalikOlc.cs unity/BirdieSmash/Assets/BirdieSmash/Core/*.cs && mono /tmp/ustolc.exe
using System;
using BirdieSmash.Core;

static class UstalikOlc
{
    static int Main()
    {
        var R = new Random(5); int M_ = 40; var kul = new double[Ustalik.N]; var tam = new double[Ustalik.N];
        for (int m = 0; m < M_; m++)
        {
            var M = new Match(300 + m, new MatchOptions { easy = m % 3 != 0, target = 11 }); int g = 0;
            while (!M.over && g++ < 60 * 60 * 40)
            {
                if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && R.NextDouble() < .05) M.SwipeServe((float)(R.NextDouble() * 80 - 40), -60, .6f);
                Reach I;
                if (M.s != null && M.s.from == "op" && M.ReachInfo(out I) && R.NextDouble() < .15)
                {
                    bool onu = Math.Abs(M.s.y - Court.NET) < Match.FILE_BOLGE && M.s.z < 2; double k = R.NextDouble();
                    float sp = onu ? (float)(.2 + R.NextDouble() * .5) : k < .3 ? .5f : k < .7 ? 1.2f : 2.2f;
                    bool kav = R.NextDouble() < .2;
                    M.SwipeShot(new SwipeInput { dx = (float)(R.NextDouble() * 200 - 100), dy = -(float)(80 + R.NextDouble() * 220), speed = sp, R = 40, dist = (float)(R.NextDouble() * 40), side = R.NextDouble() < .5 ? -1 : 1, curved = kav, kavis = kav ? (R.NextDouble() < .5 ? -1 : 1) : 0 });
                }
                M.Update(1f / 60f);
            }
            for (int i = 0; i < Ustalik.N; i++) { kul[i] += M.ustKul[i]; tam[i] += M.ustTam[i]; }
        }
        Console.WriteLine("çizgi          temas/maç  tam/maç   bronz  gümüş  altın   (maç: bronz/gümüş/altın)");
        for (int i = 0; i < Ustalik.N; i++)
        {
            double t = tam[i] / M_; var e = Ustalik.ESIK[i];
            Func<int, string> mc = x => t > 0 ? (x / t).ToString("0") : "—";
            Console.WriteLine(string.Format("{0,-14} {1,8:0.0} {2,8:0.0}   {3,5} {4,6} {5,6}   ({6}/{7}/{8})", Ustalik.ID[i], kul[i] / M_, t, e[0], e[1], e[2], mc(e[0]), mc(e[1]), mc(e[2])));
        }
        return 0;
    }
}
