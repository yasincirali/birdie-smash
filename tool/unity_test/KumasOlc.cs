// Sırt ürünü uydurması ve pelerin kumaşı: Core/SirtKalip.cs ↔ tool/karakter/sirt (numpy) kare kare fark, süre ve ayırma ölçümü.
// python3 tool/karakter/sirt/parite.py /tmp/kumas && mcs -out:/tmp/kumas.exe tool/unity_test/KumasOlc.cs unity/BirdieSmash/Assets/BirdieSmash/Core/SirtKalip.cs && mono /tmp/kumas.exe /tmp/kumas unity/BirdieSmash/Assets/Resources/karakter/aks
using System;
using System.IO;
using BirdieSmash.Core;
static class KumasOlc
{
    static float[] F(BinaryReader r, int n) { var a = new float[n]; for (int i = 0; i < n; i++) a[i] = r.ReadSingle(); return a; }
    static SirtM M(float[] a, int i) { return new SirtM { xx = a[i], xy = a[i + 1], xz = a[i + 2], yx = a[i + 3], yy = a[i + 4], yz = a[i + 5], zx = a[i + 6], zy = a[i + 7], zz = a[i + 8], px = a[i + 9], py = a[i + 10], pz = a[i + 11] }; }
    static int Main(string[] a)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        SirtBeden.Yukle(File.ReadAllBytes(Path.Combine(a[1], "sirt_beden.bytes"))); int kotu = 0;
        foreach (var y in Directory.GetFiles(a[0], "*.bin"))
            using (var r = new BinaryReader(File.OpenRead(y)))
            {
                string t = System.Text.Encoding.ASCII.GetString(r.ReadBytes(20)).TrimEnd('\0'), id = System.Text.Encoding.ASCII.GetString(r.ReadBytes(20)).TrimEnd('\0'); int n = r.ReadInt32(); float w = r.ReadSingle(); var V = F(r, n * 3);
                var k = SirtKalip.Oku(File.ReadAllBytes(Path.Combine(a[1], id + ".bytes"))); var b = SirtBeden.Bul(t); float[] D, men; var O = k.Uydur(b, out D, out men); float e = 0; for (int i = 0; i < V.Length; i++) e = Math.Max(e, Math.Abs(V[i] - O[i]));
                int kare = r.ReadInt32(), dn = r.ReadInt32(); float en = 0; int asan = 0; double ms = 0; long gc = 0;
                if (kare > 0)
                {
                    var s = new SirtKumas(D, b, w); var sw = new System.Diagnostics.Stopwatch(); var iv = (float[])typeof(SirtKumas).GetField("v", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(s);
                    for (int f = 0; f < kare; f++)
                    {
                        var g = F(r, 24); var A = M(g, 0); var P = M(g, 12); var c = F(r, 15); var L = F(r, 54); float dt = r.ReadSingle(); var p = F(r, dn); var hv = F(r, dn); Array.Copy(c, s.capa, 15); Array.Copy(L, s.uzuv, 54);
                        long g0 = GC.CollectionCount(0); sw.Start(); if (f == 0) s.Basla(A, P); else s.Adim(A, P, dt, false); sw.Stop(); gc += GC.CollectionCount(0) - g0;
                        float q = 0; for (int i = 0; i < dn; i++) q = Math.Max(q, Math.Abs(p[i] - s.p[i]) / w); en = Math.Max(en, q); if (q > .003f) asan++;
                        Array.Copy(p, s.p, dn); Array.Copy(hv, iv, dn);   // her kare numpy durumundan başlar: temas kararsızlığı birikip farkı şişirmesin
                    }
                    ms = sw.Elapsed.TotalMilliseconds / kare;
                }
                bool iyi = e < .004f && en < .15f && asan <= kare / 8;   // uzuv kapsülünün önü/arkası eşikte: tek karelik sıçrama yuvarlamadan gelir
                if (!iyi) kotu++; Console.WriteLine("{0,-16} {1,-16} uydurma farkı {2:0.0000}  kumaş farkı {3:0.0000} (w), {7} karede > 0,003  {4} kare  {5:0.0000} ms/kare {6}", t, id, e, en, kare, ms, iyi ? "" : "  << FARK", asan);
            }
        return kotu;
    }
}
