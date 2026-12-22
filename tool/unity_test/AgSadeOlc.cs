// Uzak model sadeleştirmesi (Editor/AgSade.cs), Unity'siz sınama (2026-12-22).
//   dotnet: bu dosya + unity/BirdieSmash/Assets/BirdieSmash/Editor/AgSade.cs. Bağımsız değişken yoksa üretilmiş ağlarla (küre, dikişli ve
//   açık uçlu boru) kuralları sınar: hedefe iner, köşe uydurmaz, açık kenar açılmaz, dikiş yerleri kaynaktaki köşelerdir, yüz ters dönmez.
//   sac <Resources/karakter/aks> <oran>: dolap saçlarının (s_*.bytes, BSA3) sade üçgen dizinlerini s_uzak.bytes'a yazar (SacAg.Uzak okur).
//     Saç dosyası değişince yeniden çalıştırılır; köşe sayısı tutmayan saç oyunda tam ağla çizilir.
//   <ag.bin> <cikti.bin> <oran>: FBX'ten çıkarılmış ağları sadeleştirir (uzak model önizlemesi).
using System; using System.Collections.Generic; using System.IO; using System.Text; using BirdieSmash.EditorTools;
static class AgSadeOlc
{
    static int hata; static void De(string ad, bool ok, string ek) { Console.WriteLine((ok ? "tamam  " : "HATA   ") + ad + " · " + ek); if (!ok) hata++; }
    static int AcikKenar(float[] p, int[] t)
    {
        var s = new Dictionary<string, int>(); Func<int, string> k = v => (p[v * 3] + 0f).ToString("R") + "," + (p[v * 3 + 1] + 0f).ToString("R") + "," + (p[v * 3 + 2] + 0f).ToString("R");
        for (int i = 0; i < t.Length; i += 3) for (int j = 0; j < 3; j++) { string a = k(t[i + j]), b = k(t[i + (j + 1) % 3]); string e = string.CompareOrdinal(a, b) < 0 ? a + "|" + b : b + "|" + a; int c; s.TryGetValue(e, out c); s[e] = c + 1; }
        int n = 0; foreach (var x in s.Values) if (x == 1) n++; return n;
    }
    static double Alan(float[] p, int[] t) { double A = 0; for (int i = 0; i < t.Length; i += 3) { double[] u = new double[3], v = new double[3]; for (int k = 0; k < 3; k++) { u[k] = p[t[i + 1] * 3 + k] - p[t[i] * 3 + k]; v[k] = p[t[i + 2] * 3 + k] - p[t[i] * 3 + k]; } double x = u[1] * v[2] - u[2] * v[1], y = u[2] * v[0] - u[0] * v[2], z = u[0] * v[1] - u[1] * v[0]; A += Math.Sqrt(x * x + y * y + z * z) / 2; } return A; }
    static int Main(string[] a)
    {
        if (a.Length == 3 && a[0] == "sac") return Sac(a[1], float.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture));
        if (a.Length == 3) return Dosya(a[0], a[1], float.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture));
        foreach (bool kure in new[] { true, false })
        {   // U yönünde ilk ve son sütun aynı yerde ayrı köşe (UV dikişi); boruda uçlar açık
            const int U = 48, V = 32; var p = new List<float>(); var t = new List<int>();
            for (int v = 0; v <= V; v++) for (int u = 0; u <= U; u++) { double f = (u % U) * 2 * Math.PI / U, h = Math.PI * v / V, r = kure ? (v == 0 || v == V ? 0 : Math.Sin(h)) : .5; p.Add((float)(r * Math.Cos(f))); p.Add(kure ? (float)Math.Cos(h) : 2f * v / V); p.Add((float)(r * Math.Sin(f))); }
            for (int v = 0; v < V; v++) for (int u = 0; u < U; u++) { int i = v * (U + 1) + u; t.AddRange(new[] { i, i + 1, i + U + 1, i + 1, i + U + 2, i + U + 1 }); }
            var P = p.ToArray(); var T = t.ToArray(); var once = AgSade.Sade(P, null, new[] { T }, 1f)[0]; var son = AgSade.Sade(P, null, new[] { T }, .3f)[0]; string ad = kure ? "küre" : "boru";
            De(ad + " hedef", son.Length <= once.Length * .31f, once.Length / 3 + " → " + son.Length / 3); int k0 = AcikKenar(P, once), k1 = AcikKenar(P, son); De(ad + " açık kenar", kure ? k1 == 0 : k1 <= k0 && k1 >= 8, k0 + " → " + k1);
            double A0 = Alan(P, once), A1 = Alan(P, son); De(ad + " yüzey", Math.Abs(A1 / A0 - 1) < .04, "alan oranı " + (A1 / A0).ToString("0.000"));
        }
        Console.WriteLine(hata == 0 ? "TAMAM" : "HATA " + hata); return hata == 0 ? 0 : 1;
    }
    // BSU1: 'BSU1', adet u16; saç başına: ad uzunluğu u8 + ad, köşe u16, alt ağ u8, alt ağ başına üçgen u16 + dizin u16×3.
    static int Sac(string kok, float oran)
    {
        var l = new List<string>(Directory.GetFiles(kok, "s_*.bytes")); l.Sort(string.CompareOrdinal); var o = new MemoryStream(); var w = new BinaryWriter(o); int adet = 0, t0 = 0, t1 = 0;
        foreach (var f in l)
        {
            var r = new BinaryReader(File.OpenRead(f)); if (new string(r.ReadChars(4)) != "BSA3") { r.Close(); continue; }
            string ad = Path.GetFileNameWithoutExtension(f); r.ReadByte(); int n = r.ReadUInt16(); r.ReadUInt16(); int al = r.ReadByte(); var k = new float[6]; for (int i = 0; i < 6; i++) k[i] = r.ReadSingle();
            var p = new float[n * 3]; for (int i = 0; i < p.Length; i++) p[i] = k[i % 3] + r.ReadUInt16() / 65535f * (k[3 + i % 3] - k[i % 3]); r.ReadBytes(n * 3 + n * 4); var t = new int[al][]; int top = 0, son = 0;
            for (int j = 0; j < al; j++) { r.ReadBytes(4); t[j] = new int[r.ReadUInt16() * 3]; for (int i = 0; i < t[j].Length; i++) t[j][i] = r.ReadUInt16(); top += t[j].Length / 3; }
            r.Close(); var u = AgSade.Sade(p, null, t, oran); adet++; w.Write((byte)ad.Length); w.Write(Encoding.ASCII.GetBytes(ad)); w.Write((ushort)n); w.Write((byte)al);
            foreach (var d in u) { w.Write((ushort)(d.Length / 3)); foreach (int v in d) w.Write((ushort)v); son += d.Length / 3; } t0 += top; t1 += son; Console.WriteLine(ad + " " + top + " → " + son);
        }
        using (var c = new BinaryWriter(File.Create(Path.Combine(kok, "s_uzak.bytes")))) { c.Write(Encoding.ASCII.GetBytes("BSU1")); c.Write((ushort)adet); c.Write(o.ToArray()); } Console.WriteLine(adet + " saç · " + t0 + " → " + t1); return 0;
    }
    static int Dosya(string g, string c, float oran)
    {
        var r = new BinaryReader(File.OpenRead(g)); var w = new BinaryWriter(File.Create(c)); int n = r.ReadInt32(); w.Write(n); var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int m = 0; m < n; m++)
        {
            int al = r.ReadInt32(), vn = r.ReadInt32(), tn = r.ReadInt32(); var adb = r.ReadBytes(al); var ham = r.ReadBytes(vn * 32); var kb = r.ReadBytes(vn * 4); var tb = r.ReadBytes(tn * 12);
            var p = new float[vn * 3]; Buffer.BlockCopy(ham, 0, p, 0, vn * 12); var k = new int[vn]; Buffer.BlockCopy(kb, 0, k, 0, vn * 4); var t = new int[tn * 3]; Buffer.BlockCopy(tb, 0, t, 0, tn * 12);
            var s = AgSade.Sade(p, k, new[] { t }, oran)[0]; Console.WriteLine(Encoding.UTF8.GetString(adb) + " " + tn + " → " + s.Length / 3 + " · açık kenar " + AcikKenar(p, t) + " → " + AcikKenar(p, s) + " · alan " + (Alan(p, s) / Alan(p, t)).ToString("0.000"));
            var o = new byte[s.Length * 4]; Buffer.BlockCopy(s, 0, o, 0, o.Length); w.Write(al); w.Write(vn); w.Write(s.Length / 3); w.Write(adb); w.Write(ham); w.Write(kb); w.Write(o);
        }
        w.Close(); Console.WriteLine("süre " + sw.ElapsedMilliseconds + " ms"); return 0;
    }
}
