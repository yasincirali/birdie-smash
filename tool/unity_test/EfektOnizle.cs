// Vuruş efektlerinin Unity'siz önizlemesi (2026-12-24): EkranTuruEfekt'in efekt_meta.txt'sini okur, Core/EfektKume'yi aynı kameralarla koşar,
// kare başına dörtgenleri yazar; tool/efekt/onizle.py bunları turun efektsiz karelerinin (p_*.mp4) üstüne çizer.
// Kullanım: mcs -out:/tmp/eo.exe tool/unity_test/EfektOnizle.cs unity/BirdieSmash/Assets/BirdieSmash/Core/EfektKume.cs && mono /tmp/eo.exe efekt_meta.txt salon_smac smash > kose.txt
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using BirdieSmash.Core;
class EfektOnizle
{
    static float[] Capraz(float[] a, float[] b) { return new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] }; }
    static float Ic(float[] a, float[] b) { return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; }
    static float[] Birim(float[] a) { float l = (float)Math.Sqrt(Ic(a, a)); return new[] { a[0] / l, a[1] / l, a[2] / l }; }
    static void Main(string[] ar)
    {
        var K = CultureInfo.InvariantCulture; string ad = ar[1], tur = ar[2]; bool buyuk = tur == "jump", tam = ar.Length > 3 && ar[3].Contains("tam"), sayi = ar.Length > 3 && ar[3].Contains("sayi"), servis = tur == "serve";
        var E = new EfektKume(); E.Tohum(77); var cik = new StreamWriter(Console.OpenStandardOutput()); int me = -1, op = -1, dead = 0; bool ilk = true; float hx = 0, hy = 0, hz = 0;
        foreach (var l in File.ReadLines(ar[0]))
        {
            var s = l.Split(' '); if (s[0] != ad) continue; var m = new float[4, 4]; for (int i = 0; i < 16; i++) m[i / 4, i % 4] = float.Parse(s[2 + i], K); var f = new float[18]; for (int i = 0; i < 18; i++) f[i] = float.Parse(s[18 + i], K);
            int me1 = int.Parse(s[36]), op1 = int.Parse(s[37]), d1 = int.Parse(s[38]); if (me < 0) { me = me1; op = op1; dead = d1; if (servis) me--; }
            bool ben = me1 != me, rakip = op1 != op; if (!servis && !ad.Contains("rakip")) { if (ben) E.PencereVur(); bool pn = me1 == 0 || me1 == me && ilk && !ben; if (ben) { pn = false; ilk = false; } E.Pencere(pn, f[0], f[1], f[2], 1.857f, tur == "kill" ? 2 : tur == "block" ? 1 : 0, (float)Math.Sin(int.Parse(s[1]) / 60f * 16.67f)); }   // vuruş penceresi: ilk temasa kadar açık
            if (ben || rakip)
            {
                int o = ben ? 6 : 9, si = EfektKume.Sinif(tur, buyuk, false); E.Vurus(f[o], f[o + 1], f[o + 2], f[3], f[4], f[5], si, servis, EfektKume.VurusRenk(si, ben), float.Parse(s[39], K)); if (tam) E.TamOrta(f[o], f[o + 1], f[o + 2], EfektKume.ALTIN); me = me1; op = op1;
            }
            if (d1 == 1 && dead == 0)
            {
                bool sert = tur == "smash" || tur == "jump" || tur == "kill"; bool benim = !ad.Contains("rakip"); E.YereDus(f[0], f[2], hx, hz, sert, benim ? EfektKume.LIMON : EfektKume.LILA);
                if (sayi) { if (benim) E.Konfeti(f[0], .1f, f[2], 16, 3.2f, 5.6f, 2.2f, .20f, EfektKume.LIMON, EfektKume.ALTIN, EfektKume.GOK); else E.Konfeti(f[0], .1f, f[2], 5, 2.2f, 3.4f, 1.2f, .17f, EfektKume.LILA, EfektKume.LILA, EfektKume.BEYAZ); }
            }
            dead = d1; if (d1 == 0) { hx = f[3]; hy = f[4]; hz = f[5]; }
            // kamera: matrisin satırlarından
            var r0 = new[] { m[0, 0], m[0, 1], m[0, 2] }; var r1 = new[] { m[1, 0], m[1, 1], m[1, 2] }; var r3 = new[] { m[3, 0], m[3, 1], m[3, 2] }; var fw = Birim(r3); float a0 = Ic(r0, fw), a1 = Ic(r1, fw);
            var ri = Birim(new[] { r0[0] - a0 * fw[0], r0[1] - a0 * fw[1], r0[2] - a0 * fw[2] }); var up = Birim(new[] { r1[0] - a1 * fw[0], r1[1] - a1 * fw[1], r1[2] - a1 * fw[2] });
            var c12 = Capraz(r1, r3); var c20 = Capraz(r3, r0); var c01 = Capraz(r0, r1); float det = Ic(r0, c12); var cp = new float[3]; for (int i = 0; i < 3; i++) cp[i] = -(m[0, 3] * c12[i] + m[1, 3] * c20[i] + m[3, 3] * c01[i]) / det;
            var B = new EfektKume.Bakis { px = cp[0], py = cp[1], pz = cp[2], rx = ri[0], ry = ri[1], rz = ri[2], ux = up[0], uy = up[1], uz = up[2], fx = fw[0], fy = fw[1], fz = fw[2] };
            Func<int, EfektKume.Govde> G = o => new EfektKume.Govde { x = f[o], z = f[o + 2], derin = (f[o] - cp[0]) * fw[0] + (1 - cp[1]) * fw[1] + (f[o + 2] - cp[2]) * fw[2] + .7f };
            var g1 = G(12); var g2 = G(15); int q = E.Ciz(ref B, ref g1, ref g2); cik.WriteLine("kare " + s[1] + " " + q);
            for (int i = 0; i < q * 4; i++)
            {
                int o = i * EfektKume.KOSE; float x = E.kose[o], y = E.kose[o + 1], z = E.kose[o + 2]; float cx = r0[0] * x + r0[1] * y + r0[2] * z + m[0, 3], cy = r1[0] * x + r1[1] * y + r1[2] * z + m[1, 3], cw = r3[0] * x + r3[1] * y + r3[2] * z + m[3, 3];
                cik.Write((cx / cw).ToString("F5", K) + " " + (cy / cw).ToString("F5", K) + " " + cw.ToString("F3", K)); for (int k = 3; k < 11; k++) cik.Write(" " + E.kose[o + k].ToString("F4", K)); cik.WriteLine();
            }
            E.Adim(1 / 60f);
        }
        cik.Flush();
    }
}
