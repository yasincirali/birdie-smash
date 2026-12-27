// Efekt kümesi denetimi (2026-12-24): bellek ayırmaz, taşmaz, bozuk sayı üretmez, "Hareketi azalt"ta savrulan bir şey yok, düşük basamakta seyrek.
// mcs -out:/tmp/eolc.exe tool/unity_test/EfektOlc.cs unity/BirdieSmash/Assets/BirdieSmash/Core/EfektKume.cs && mono /tmp/eolc.exe
using System; using BirdieSmash.Core;
class EfektOlc
{
    static int hata; static void De(bool ok, string s) { Console.WriteLine((ok ? "tamam " : "HATA  ") + s); if (!ok) hata++; }
    static EfektKume.Bakis B() { return new EfektKume.Bakis { py = 5.2f, pz = -13.5f, rx = 1, uy = .945f, uz = .326f, fy = -.326f, fz = .945f }; }
    static int Bir(EfektKume E, int sinif) { E.Temizle(); E.Vurus(0, 2.4f, -5, 0, -.2f, 1, sinif, false, EfektKume.LIMON); E.Adim(.02f); var b = B(); var g = new EfektKume.Govde { x = 0, z = -5, derin = 10 }; return E.Ciz(ref b, ref g, ref g); }
    static int Main()
    {
        var E = new EfektKume(); var b = B(); var g1 = new EfektKume.Govde { x = 0, z = -5, derin = 9.6f }; var g2 = new EfektKume.Govde { x = 0, z = 5, derin = 19 }; int enCok = 0; bool bozuk = false;
        Action<int> kos = n => { for (int i = 0; i < n; i++) { int s = i % 5; if (i % 7 == 0) E.Vurus(.3f, 2.3f, i % 2 == 0 ? -5 : 5, .1f, s == 4 ? -1 : .2f, i % 2 == 0 ? 1 : -1, s, i % 35 == 0, EfektKume.VurusRenk(s, i % 2 == 0)); if (i % 11 == 0) { E.YereDus(.2f, 3, 0, i % 3, s > 2, EfektKume.LIMON); E.Konfeti(0, .1f, 3, 16, 3, 5, 2, .2f, EfektKume.LIMON, EfektKume.ALTIN, EfektKume.GOK); } if (i % 5 == 0) E.AyakToz(0, -4, 1, 0, 1, .2f); E.Adim(1 / 60f); int q = E.Ciz(ref b, ref g1, ref g2); if (q > enCok) enCok = q; for (int k = 0; k < q * 4 * EfektKume.KOSE; k++) if (float.IsNaN(E.kose[k]) || float.IsInfinity(E.kose[k])) bozuk = true; } };
        kos(2000); GC.Collect(); int gc0 = GC.CollectionCount(0); long m0 = GC.GetTotalMemory(true); kos(60000); long m1 = GC.GetTotalMemory(false);
        De(GC.CollectionCount(0) - gc0 <= 1 && m1 - m0 < 20000, "60 bin karede bellek: " + (m1 - m0) + " bayt, çöp toplama " + (GC.CollectionCount(0) - gc0)); De(!bozuk, "bozuk sayı yok"); De(enCok <= EfektKume.EN_DORTGEN, "en çok dörtgen " + enCok + " / " + EfektKume.EN_DORTGEN);
        var sw = System.Diagnostics.Stopwatch.StartNew(); kos(20000); Console.WriteLine("kare başı işlemci (mono, yoğun hâl): " + (sw.Elapsed.TotalMilliseconds * 1000 / 20000).ToString("F1") + " µs");
        int[] n2 = new int[5], n0 = new int[5]; for (int s = 0; s < 5; s++) { E.kademe = 2; n2[s] = Bir(E, s); E.kademe = 0; n0[s] = Bir(E, s); }
        Console.WriteLine("vuruş başına dörtgen (yumuşak, orta, düz sert, smaç, sıçrayarak): " + string.Join(" ", n2) + " · düşük basamak " + string.Join(" ", n0)); De(n2[4] > n2[3] && n2[3] > n2[2] && n2[2] > n2[0], "güç arttıkça parça artar"); De(n0[4] < n2[4] && n0[3] < n2[3], "düşük basamak seyrek");
        E.kademe = 2; E.azalt = true; int azaltN = 0; for (int s = 0; s < 5; s++) azaltN += Bir(E, s); E.Temizle(); E.YereDus(0, 3, 0, 1, true, EfektKume.LIMON); E.Konfeti(0, 0, 0, 16, 3, 5, 2, .2f, EfektKume.LIMON, EfektKume.LIMON, EfektKume.LIMON); E.AyakToz(0, 0, 1, 0, 3, .3f); De(azaltN == 0 && E.Say == 1, "hareketi azalt: vuruşta 0, düşüşte yalnız yer izi (" + E.Say + ")");
        // gövdenin gerisi: ekrandaki yer değişmeden derinlik artar
        E.azalt = false; E.Temizle(); E.Vurus(0, 2.4f, -5, 0, 0, 1, 3, false, EfektKume.LIMON); E.Adim(.05f); var yok = new EfektKume.Govde(); E.Ciz(ref b, ref yok, ref yok); float[] a = (float[])E.kose.Clone(); E.Ciz(ref b, ref g1, ref yok); float fark = 0, dA = 0, dB = 0;
        for (int k = 0; k < 4; k++) { int o = k * EfektKume.KOSE; float[] p = new float[2], d = new float[2]; for (int t = 0; t < 2; t++) { var q = t == 0 ? a : E.kose; float x = q[o] - b.px, y = q[o + 1] - b.py, z = q[o + 2] - b.pz; d[t] = y * b.fy + z * b.fz; p[t] = x / d[t]; } fark = Math.Max(fark, Math.Abs(p[0] - p[1])); dA = d[0]; dB = d[1]; }
        De(fark < 1e-4f && dB > dA + .1f, "gövdenin gerisine itilince ekranda yer sabit (fark " + fark.ToString("E1") + "), derinlik " + dA.ToString("F2") + " → " + dB.ToString("F2"));
        // vuruş penceresi: üç biçim, vurunca hemen kapanır, alçak topta yere gömülmez, hareketi azaltta boyu oynamaz
        E.Temizle(); E.kademe = 2; int[] bc = new int[3]; float enAlt = 9; for (int k = 0; k < 3; k++) { E.Pencere(true, 0, .4f, -5, 1.86f, k, .5f); E.Adim(.2f); bc[k] = E.Ciz(ref b, ref g1, ref g2); for (int o = 0; o < bc[k] * 4; o++) enAlt = Math.Min(enAlt, E.kose[o * EfektKume.KOSE + 1]); }
        De(bc[0] > 0 && bc[2] > bc[0] && enAlt > .012f, "pencere: düz, kesik, çift dörtgen " + string.Join(" ", bc) + ", en alçak köşe " + enAlt.ToString("F3") + " m");
        E.PencereVur(); E.Pencere(false, 0, 0, 0, 0, 0, 0); int say = 0; while (E.PenVar && say < 60) { E.Adim(1 / 60f); E.Ciz(ref b, ref g1, ref g2); say++; } De(say <= 4 && E.Ciz(ref b, ref g1, ref g2) == 0, "vurunca pencere " + say + " karede kapanır");
        E.azalt = true; E.Pencere(true, 0, 2, -5, 1.86f, 0, 1); E.Adim(.01f); E.Ciz(ref b, ref g1, ref g2); float k0 = E.kose[0]; E.Pencere(true, 0, 2, -5, 1.86f, 0, -1); E.Adim(.3f); E.Ciz(ref b, ref g1, ref g2); De(Math.Abs(k0 - E.kose[0]) < 1e-5f, "hareketi azalt: pencerenin boyu oynamaz"); E.azalt = false; E.Temizle();
        Console.WriteLine(hata == 0 ? "EfektOlc: hepsi tamam" : "EfektOlc: " + hata + " HATA"); return hata;
    }
}
