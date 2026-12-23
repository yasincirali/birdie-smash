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
    // Saçın altındaki baş (s_beden.bytes, BSB2; SacAg.BedenOku ile aynı çerçeve ve ızgara). r656: örgünün ince iç yüzeyi seyrelince kiriş başın
    // altına indi, tepede ten göründü. Pay: üçgenin başa uzaklığı (örnek noktalarda en azı). Delik: tam saçın örttüğü yönlerden kaçında en dıştaki sade
    // yüzey başın altında kalıyor (en kötü beden).
    const double PAY = .012; static double SAPMA = .02; const int KAYIP = 40, LEKE = 8;
    class Bas
    {
        const double PM = .72 * Math.PI, MY = -.25; int PO, AZ; float[] yuzey; readonly List<float[]> fark = new List<float[]>();
        public Bas(string f)
        {
            var r = new BinaryReader(File.OpenRead(f)); if (new string(r.ReadChars(4)) != "BSB2") throw new Exception("s_beden biçimi"); int n = r.ReadByte(); PO = r.ReadByte(); AZ = r.ReadByte(); yuzey = D(r, PO * AZ);
            for (int i = 0; i < n; i++) { r.ReadBytes(16); fark.Add(D(r, PO * AZ)); D(r, AZ); r.ReadBytes(16); } r.Close();
        }
        static float[] D(BinaryReader r, int n) { var a = new float[n]; for (int i = 0; i < n; i++) a[i] = r.ReadInt16() / 8192f; return a; }
        double O(float[] g, double x, double y, double z)
        {
            double a = Math.Atan2(x, z) / (2 * Math.PI); a = (a - Math.Floor(a)) * AZ; double h = Math.Min(PO - 1.001, Math.Acos(Math.Max(-1, Math.Min(1, y))) / PM * (PO - 1)); int i = (int)a % AZ, k = (i + 1) % AZ, j = (int)h; double f = a - Math.Floor(a), e = h - j;
            return (g[j * AZ + i] * (1 - f) + g[j * AZ + k] * f) * (1 - e) + (g[(j + 1) * AZ + i] * (1 - f) + g[(j + 1) * AZ + k] * f) * e;
        }
        // Her bedende saç köşeleri başın o yöndeki farkı kadar kayar (SacAg.Kose), arası düz kalır: pay bütün bedenlerde ölçülür.
        public (double, double) Pay(double[] a, double[] b, double[] c)
        {
            double en = 9, cok = -9; const int N = 5; var q = new double[9];
            foreach (var fk in fark)
            {
                for (int m = 0; m < 3; m++) { var p = m == 0 ? a : m == 1 ? b : c; double x = p[0], y = p[1] - MY, z = p[2], r = Math.Max(1e-6, Math.Sqrt(x * x + y * y + z * z)), k = 1 + O(fk, x / r, y / r, z / r) / r; q[m * 3] = x * k; q[m * 3 + 1] = y * k; q[m * 3 + 2] = z * k; }
                for (int i = 0; i <= N; i++) for (int j = 0; j + i <= N; j++)
                    {
                        double u = i / (double)N, v = j / (double)N, w = 1 - u - v, x = q[0] * w + q[3] * u + q[6] * v, y = q[1] * w + q[4] * u + q[7] * v, z = q[2] * w + q[5] * u + q[8] * v, r = Math.Sqrt(x * x + y * y + z * z); if (r < 1e-6) continue;
                        double e = r - O(yuzey, x / r, y / r, z / r) - O(fk, x / r, y / r, z / r); if (e > .5) return (e, e); en = Math.Min(en, e); cok = Math.Max(cok, e);
                    }
            }
            return (en, cok);
        }
        const int HP = 150, HA = 300;
        // Yön başına en dıştaki saç yüzeyinin başa uzaklığı (−9: saç yok).
        double[] Harita(float[] p, int[][] t, float[] fk)
        {
            var g = new double[HP * HA]; for (int i = 0; i < g.Length; i++) g[i] = -9; var q = new double[p.Length];
            for (int i = 0; i < p.Length; i += 3) { double x = p[i], y = p[i + 1] - MY, z = p[i + 2], r = Math.Max(1e-6, Math.Sqrt(x * x + y * y + z * z)), k = 1 + O(fk, x / r, y / r, z / r) / r; q[i] = x * k; q[i + 1] = y * k; q[i + 2] = z * k; }
            foreach (var d in t) for (int m = 0; m < d.Length; m += 3)
                {
                    int a = d[m] * 3, b = d[m + 1] * 3, c = d[m + 2] * 3; double en = 0; for (int k = 0; k < 3; k++) en = Math.Max(en, Math.Max(Math.Abs(q[a + k] - q[b + k]), Math.Max(Math.Abs(q[b + k] - q[c + k]), Math.Abs(q[a + k] - q[c + k])))); int N = Math.Min(90, Math.Max(2, (int)(en / .008)));
                    for (int i = 0; i <= N; i++) for (int j = 0; j + i <= N; j++)
                        {
                            double u = i / (double)N, v = j / (double)N, w = 1 - u - v, x = q[a] * w + q[b] * u + q[c] * v, y = q[a + 1] * w + q[b + 1] * u + q[c + 1] * v, z = q[a + 2] * w + q[b + 2] * u + q[c + 2] * v, r = Math.Sqrt(x * x + y * y + z * z); if (r < .3) continue;
                            int hp = (int)(Math.Acos(Math.Max(-1, Math.Min(1, y / r))) / Math.PI * HP); double az = Math.Atan2(x, z) / (2 * Math.PI); int ha = (int)((az - Math.Floor(az)) * HA) % HA; if (hp >= HP) hp = HP - 1; double e = r - O(yuzey, x / r, y / r, z / r) - O(fk, x / r, y / r, z / r); if (e > g[hp * HA + ha]) g[hp * HA + ha] = e;
                        }
                }
            return g;
        }
        // Dönüş: en kötü bedende (batan yön, saçın içinde açılan en büyük delik, delik toplamı, saçın kenarından eksilen yön). Yön 1,2°×1,2°.
        public (int, int, int, int) Delik(float[] p, int[][] once, int[][] son)
        {
            int bat = 0, buyuk = 0, ic = 0, kenar = 0, U = (int)(.7 * HP) * HA;
            foreach (var fk in fark)
            {
                var a = Harita(p, once, fk); var b = Harita(p, son, fk); int s0 = 0, s1 = 0, s2 = 0; var yok = new bool[a.Length]; for (int i = 5 * HA; i < U; i++) if (a[i] > .004) { if (b[i] < -8) yok[i] = true; else if (b[i] < -.001) s0++; }
                for (int i = 5 * HA; i < U; i++)
                {
                    if (!yok[i]) continue; var y = new Stack<int>(); y.Push(i); yok[i] = false; int n = 0; bool kn = false;
                    while (y.Count > 0) { int c = y.Pop(), hp = c / HA, ha = c % HA; n++; foreach (int d in new[] { c - HA, c + HA, hp * HA + (ha + 1) % HA, hp * HA + (ha + HA - 1) % HA }) { if (d < 0 || d >= a.Length || a[d] <= .004) { kn = true; continue; } if (yok[d]) { yok[d] = false; y.Push(d); } } }
                    if (kn) s2 += n; else { s1 += n; buyuk = Math.Max(buyuk, n); }
                }
                bat = Math.Max(bat, s0); ic = Math.Max(ic, s1); kenar = Math.Max(kenar, s2);
            }
            return (bat, buyuk, ic, kenar);
        }
    }
    // Görünür kayıp (r665: örgülerin ucu kaybolmuştu; başın üstüne bakan Delik bunu görmez). 8 yandan ve üstten dik izdüşümde tam saçın en öndeki
    // yüzeyi sade saçta yoksa ya da .1'den fazla geride kalıyorsa kayıp sayılır. Dönüş: en kötü bakışta (kayıp binde, en büyük kayıp leke binde).
    static (int, int) Kayip(float[] p, int[][] once, int[][] son)
    {
        const int B = 160; int enk = 0, enl = 0; double[] mn = { 9, 9, 9 }, mx = { -9, -9, -9 }; foreach (var d in once) foreach (int v in d) for (int k = 0; k < 3; k++) { mn[k] = Math.Min(mn[k], p[v * 3 + k]); mx[k] = Math.Max(mx[k], p[v * 3 + k]); }
        double cx = (mn[0] + mx[0]) / 2, cy = (mn[1] + mx[1]) / 2, cz = (mn[2] + mx[2]) / 2, R = Math.Sqrt((mx[0] - mn[0]) * (mx[0] - mn[0]) + (mx[1] - mn[1]) * (mx[1] - mn[1]) + (mx[2] - mn[2]) * (mx[2] - mn[2])) / 2;
        for (int b = 0; b < 9; b++)
        {
            double az = b * Math.PI / 4, yk = b == 8 ? Math.PI / 2 : .35, ca = Math.Cos(az), sa = Math.Sin(az), cv = Math.Cos(yk), sv = Math.Sin(yk);
            double[] Ciz(int[][] t)
            {
                var g = new double[B * B]; for (int i = 0; i < g.Length; i++) g[i] = -99; double S = (B - 2) / (2 * R); var e = new double[9];
                foreach (var d in t) for (int m = 0; m < d.Length; m += 3)
                    {
                        for (int k = 0; k < 3; k++) { int v = d[m + k] * 3; double x = p[v] - cx, y = p[v + 1] - cy, z = p[v + 2] - cz, o = x * sa + z * ca; e[k * 3] = B / 2.0 + (x * ca - z * sa) * S; e[k * 3 + 1] = B / 2.0 + (y * cv - o * sv) * S; e[k * 3 + 2] = o * cv + y * sv; }
                        double al = (e[3] - e[0]) * (e[7] - e[1]) - (e[6] - e[0]) * (e[4] - e[1]); if (Math.Abs(al) < 1e-9) continue;
                        int x0 = Math.Max(0, (int)Math.Min(e[0], Math.Min(e[3], e[6]))), x1 = Math.Min(B - 1, (int)Math.Max(e[0], Math.Max(e[3], e[6])) + 1), y0 = Math.Max(0, (int)Math.Min(e[1], Math.Min(e[4], e[7]))), y1 = Math.Min(B - 1, (int)Math.Max(e[1], Math.Max(e[4], e[7])) + 1);
                        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                            {
                                double u = ((x - e[0]) * (e[7] - e[1]) - (e[6] - e[0]) * (y - e[1])) / al, v = ((e[3] - e[0]) * (y - e[1]) - (x - e[0]) * (e[4] - e[1])) / al; if (u < 0 || v < 0 || u + v > 1) continue;
                                double z = e[2] + u * (e[5] - e[2]) + v * (e[8] - e[2]); if (z > g[y * B + x]) g[y * B + x] = z;
                            }
                    }
                return g;
            }
            var a0 = Ciz(once); var a1 = Ciz(son); int dolu = 0, kay = 0, leke = 0; var yok = new bool[B * B]; for (int i = 0; i < yok.Length; i++) if (a0[i] > -90) { dolu++; if (a1[i] < a0[i] - .1) { yok[i] = true; kay++; } }
            for (int i = 0; i < yok.Length; i++) { if (!yok[i]) continue; var s = new Stack<int>(); s.Push(i); yok[i] = false; int n = 0; while (s.Count > 0) { int c = s.Pop(); n++; foreach (int d in new[] { c - 1, c + 1, c - B, c + B }) if (d >= 0 && d < yok.Length && yok[d]) { yok[d] = false; s.Push(d); } } leke = Math.Max(leke, n); }
            enk = Math.Max(enk, kay * 1000 / Math.Max(1, dolu)); enl = Math.Max(enl, leke * 1000 / Math.Max(1, dolu));
        }
        return (enk, enl);
    }
    // BSU1: 'BSU1', adet u16; saç başına: ad uzunluğu u8 + ad, köşe u16, alt ağ u8, alt ağ başına üçgen u16 + dizin u16×3.
    static int Sac(string kok, float oran)
    {
        var sp = Environment.GetEnvironmentVariable("SAPMA"); if (sp != null) SAPMA = double.Parse(sp, System.Globalization.CultureInfo.InvariantCulture);
        var l = new List<string>(); foreach (var f in Directory.GetFiles(kok, "s_*.bytes")) { var b = File.ReadAllBytes(f); if (b.Length > 4 && Encoding.ASCII.GetString(b, 0, 4) == "BSA3") l.Add(f); } l.Sort(string.CompareOrdinal);
        var bas = new Bas(Path.Combine(kok, "s_beden.bytes")); var blok = new byte[l.Count][]; var say = new int[l.Count, 8]; var son = new float[l.Count];
        System.Threading.Tasks.Parallel.For(0, l.Count, h =>
        {
            var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(l[h]))); r.ReadBytes(4); var o = new MemoryStream(); var w = new BinaryWriter(o);
            string ad = Path.GetFileNameWithoutExtension(l[h]); r.ReadByte(); int n = r.ReadUInt16(); r.ReadUInt16(); int al = r.ReadByte(); var k = new float[6]; for (int i = 0; i < 6; i++) k[i] = r.ReadSingle();
            var p = new float[n * 3]; for (int i = 0; i < p.Length; i++) p[i] = k[i % 3] + r.ReadUInt16() / 65535f * (k[3 + i % 3] - k[i % 3]); r.ReadBytes(n * 3 + n * 4); var t = new int[al][];
            for (int j = 0; j < al; j++) { r.ReadBytes(4); t[j] = new int[r.ReadUInt16() * 3]; for (int i = 0; i < t[j].Length; i++) t[j][i] = r.ReadUInt16(); say[h, 0] += t[j].Length / 3; }
            int[][] u = null; foreach (float o1 in new[] { oran, .45f, .6f, .8f, 1f }) { if (o1 < oran) continue; son[h] = o1; u = AgSade.Sade(p, null, t, o1, bas.Pay, PAY, SAPMA); var ky = Kayip(p, t, u); say[h, 6] = ky.Item1; say[h, 7] = ky.Item2; var d = bas.Delik(p, t, u); say[h, 2] = d.Item1; say[h, 3] = d.Item2; say[h, 4] = d.Item3; say[h, 5] = d.Item4; if (d.Item1 <= 10 && d.Item2 <= 12 && d.Item3 <= 150 && d.Item4 <= 350 && ky.Item1 <= KAYIP && ky.Item2 <= LEKE) break; }   // ten gösteren saç daha sık kalır
            w.Write((byte)ad.Length); w.Write(Encoding.ASCII.GetBytes(ad)); w.Write((ushort)n); w.Write((byte)al);
            foreach (var d in u) { w.Write((ushort)(d.Length / 3)); foreach (int v in d) w.Write((ushort)v); say[h, 1] += d.Length / 3; } blok[h] = o.ToArray();
        });
        int t0 = 0, t1 = 0, del = 0, leke = 0; for (int h = 0; h < l.Count; h++) { t0 += say[h, 0]; t1 += say[h, 1]; del = Math.Max(del, say[h, 2] + say[h, 3]); Console.WriteLine(Path.GetFileNameWithoutExtension(l[h]) + " " + say[h, 0] + " → " + say[h, 1] + " (" + son[h].ToString("0.00") + ") · ten: batan " + say[h, 2] + " en büyük delik " + say[h, 3] + " (toplam " + say[h, 4] + ") kenar " + say[h, 5] + " · görünür kayıp ‰" + say[h, 6] + " leke ‰" + say[h, 7]); leke = Math.Max(leke, say[h, 7]); }
        using (var c = new BinaryWriter(File.Create(Path.Combine(kok, "s_uzak.bytes")))) { c.Write(Encoding.ASCII.GetBytes("BSU1")); c.Write((ushort)l.Count); foreach (var b in blok) c.Write(b); }
        De("saç altında ten", del <= 22, l.Count + " saç · " + t0 + " → " + t1 + " üçgen · en kötü " + del + " yön (31.500 içinde)"); De("görünür kayıp", leke <= LEKE, "en büyük leke ‰" + leke); return hata == 0 ? 0 : 1;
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
