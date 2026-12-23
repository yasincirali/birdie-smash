// Uzak model için ağ sadeleştirme (2026-12-22, akıcılık). Sprint gövdesi 40–46 bin üçgen; maçta rakip ~290 piksel, hakem ~500 piksel
// boyunda (2556 piksellik telefonda) ve her ışık geçişinde yeniden çiziliyor. Bu sınıf aynı ağın az üçgenli hâlini çıkarır: ikinci derece
// hata ölçüsüyle (Garland–Heckbert) kenar daraltma, köşe YERİ DEĞİŞMEZ (a köşesi komşu b köşesine iner), bu yüzden doku yeri, kemik
// ağırlığı ve normal elde ne varsa odur; yeni değer uydurulmaz. Dikişte (aynı yerde iki köşe: UV ya da sert normal) yalnız dikiş boyunca,
// açık kenarda (kol ağzı, yaka) yalnız kenar boyunca iner: parçalar arasında boşluk açılmaz, doku kaymaz. Yüzü ters döndüren iniş yasak.
// Unity türü kullanmaz (tool/unity_test/AgSadeOlc.cs dotnet ile sınar); KarakterImport içe aktarımda çağırır, FBX dosyası değişmez.
using System;
using System.Collections.Generic;

namespace BirdieSmash.EditorTools
{
    public static class AgSade
    {
        class Q { public double a, b, c, d, e, f, g, h, i, j;   // xx xy xz xw yy yz yw zz zw ww
            public void Ekle(double x, double y, double z, double w, double k) { a += k * x * x; b += k * x * y; c += k * x * z; d += k * x * w; e += k * y * y; f += k * y * z; g += k * y * w; h += k * z * z; i += k * z * w; j += k * w * w; }
            public void Ekle(Q o) { a += o.a; b += o.b; c += o.c; d += o.d; e += o.e; f += o.f; g += o.g; h += o.h; i += o.i; j += o.j; }
            public double Hata(double x, double y, double z) { return a * x * x + 2 * b * x * y + 2 * c * x * z + 2 * d * x + e * y * y + 2 * f * y * z + 2 * g * y + h * z * z + 2 * i * z + j; } }
        struct Aday : IComparable<Aday> { public double m; public int a, b, sa, sb; public int CompareTo(Aday o) { int c = m.CompareTo(o.m); if (c != 0) return c; c = a.CompareTo(o.a); return c != 0 ? c : b.CompareTo(o.b); } }

        // yer: 3n, kemik: köşenin baskın kemiği (null olabilir), alt: alt ağların üçgen dizileri (köşe indisleri). oran: kalacak üçgen oranı.
        // pay (isteğe bağlı): üçgenin altında kalması gereken yüzeye uzaklığı, en az ve en çok (saçın altındaki baş); payEnAz'ın altına inen ya da zaten altındaysa
        // daha da inen daraltma yasak, yüzeyi kesen üçgen (saç dibi) hiç değişmez: seyrelen üçgen kirişi başın içine batıp ten göstermesin.
        // sapma (isteğe bağlı): inen köşenin eski yüzeylerine alan ağırlıklı ortalama uzaklığının üst sınırı. Hata ölçüsü alanla çarpılı olduğundan ince
        // uzun parça (örgü ucu) ucuz görünüp kısalıyordu (r665: arkadaki örgüler kayboldu, boncuklar havada kaldı); sınır onu tutar.
        // Dönüş: aynı köşe dizisine bakan yeni üçgen dizileri (alt ağ sırası aynı).
        public static int[][] Sade(float[] yer, int[] kemik, int[][] alt, float oran, Func<double[], double[], double[], (double, double)> pay = null, double payEnAz = 0, double sapma = 0)
        {
            int n = yer.Length / 3; var kume = new int[n]; var ilk = new Dictionary<(float, float, float), int>(n);
            for (int v = 0; v < n; v++) { var k = (yer[v * 3] + 0f, yer[v * 3 + 1] + 0f, yer[v * 3 + 2] + 0f); int r; if (!ilk.TryGetValue(k, out r)) { r = v; ilk[k] = v; } kume[v] = r; }
            var yuz = new List<int[]>(); var yuzAlt = new List<int>();
            for (int s = 0; s < alt.Length; s++) for (int t = 0; t + 2 < alt[s].Length; t += 3)
                { int a = alt[s][t], b = alt[s][t + 1], c = alt[s][t + 2]; if (kume[a] == kume[b] || kume[b] == kume[c] || kume[a] == kume[c]) continue; yuz.Add(new[] { a, b, c }); yuzAlt.Add(s); }
            var canli = new bool[yuz.Count]; for (int i = 0; i < canli.Length; i++) canli[i] = true; int kalan = yuz.Count, hedef = Math.Max(4, (int)(yuz.Count * oran));
            var komsu = new List<int>[n]; for (int i = 0; i < yuz.Count; i++) foreach (int v in yuz[i]) { int r = kume[v]; if (komsu[r] == null) komsu[r] = new List<int>(8); komsu[r].Add(i); }
            var q = new Q[n]; var agir = new double[n]; for (int v = 0; v < n; v++) if (komsu[v] != null) q[v] = new Q();
            double[] P(int v) { return new double[] { yer[v * 3], yer[v * 3 + 1], yer[v * 3 + 2] }; }
            double[] Dik(double[] a, double[] b, double[] c) { double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = c[0] - a[0], vy = c[1] - a[1], vz = c[2] - a[2]; return new[] { uy * vz - uz * vy, uz * vx - ux * vz, ux * vy - uy * vx }; }
            double Boy(double[] v) { return Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]); }
            for (int i = 0; i < yuz.Count; i++)
            {
                var a = P(yuz[i][0]); var N = Dik(a, P(yuz[i][1]), P(yuz[i][2])); double L = Boy(N); if (L < 1e-18) continue; double x = N[0] / L, y = N[1] / L, z = N[2] / L, w = -(x * a[0] + y * a[1] + z * a[2]);
                foreach (int v in yuz[i]) { q[kume[v]].Ekle(x, y, z, w, L * .5); agir[kume[v]] += L * .5; }
            }
            // Kenar türü: kaç yüz paylaşıyor (1 = açık kenar), iki yanın köşeleri farklı mı (dikiş).
            void Kenar(int a, int b, out int say, out bool dikis)
            {
                say = 0; dikis = false; int wa = -1, wb = -1;
                foreach (int f in komsu[a]) { if (!canli[f]) continue; int va = -1, vb = -1; foreach (int v in yuz[f]) { if (kume[v] == a) va = v; else if (kume[v] == b) vb = v; } if (vb < 0) continue; say++; if (wa < 0) { wa = va; wb = vb; } else if (wa != va || wb != vb) dikis = true; }
            }
            for (int i = 0; i < yuz.Count; i++) for (int k = 0; k < 3; k++)
                {
                    int a = kume[yuz[i][k]], b = kume[yuz[i][(k + 1) % 3]]; int say; bool dikis; Kenar(a, b, out say, out dikis); if (say != 1 && !dikis) continue;
                    var A = P(a); var B = P(b); var N = Dik(P(yuz[i][0]), P(yuz[i][1]), P(yuz[i][2])); double[] e = { B[0] - A[0], B[1] - A[1], B[2] - A[2] };   // kenarı tutan dik düzlem
                    double[] m = { N[1] * e[2] - N[2] * e[1], N[2] * e[0] - N[0] * e[2], N[0] * e[1] - N[1] * e[0] }; double L = Boy(m); if (L < 1e-18) continue; double w = -(m[0] * A[0] + m[1] * A[1] + m[2] * A[2]) / L, kat = (say == 1 ? 12 : 3) * (e[0] * e[0] + e[1] * e[1] + e[2] * e[2]);
                    q[a].Ekle(m[0] / L, m[1] / L, m[2] / L, w, kat); q[b].Ekle(m[0] / L, m[1] / L, m[2] / L, w, kat); agir[a] += kat; agir[b] += kat;
                }
            var surum = new int[n]; var sira = new SortedSet<Aday>();
            double Maliyet(int a, int b) { var p = P(b); var pa = P(a); double L2 = (p[0] - pa[0]) * (p[0] - pa[0]) + (p[1] - pa[1]) * (p[1] - pa[1]) + (p[2] - pa[2]) * (p[2] - pa[2]);
                double h = Math.Max(0, q[a].Hata(p[0], p[1], p[2])) + Math.Max(0, q[b].Hata(p[0], p[1], p[2])); if (kemik != null && kemik[a] != kemik[b]) h = h * 4 + L2 * L2 * .02; return h + L2 * L2 * 1e-4; }   // eklem yerinde ağ sık kalsın
            void Adaylar(int a) { var gor = new HashSet<int>(); foreach (int f in komsu[a]) if (canli[f]) foreach (int v in yuz[f]) { int b = kume[v]; if (b == a || !gor.Add(b)) continue; sira.Add(new Aday { m = Maliyet(a, b), a = a, b = b, sa = surum[a], sb = surum[b] }); sira.Add(new Aday { m = Maliyet(b, a), a = b, b = a, sa = surum[b], sb = surum[a] }); } }
            for (int v = 0; v < n; v++) if (kume[v] == v && komsu[v] != null) Adaylar(v);

            bool Acik(int a) { var s = new Dictionary<int, int>(); foreach (int f in komsu[a]) if (canli[f]) foreach (int v in yuz[f]) { int b = kume[v]; if (b == a) continue; int c; s.TryGetValue(b, out c); s[b] = c + 1; } foreach (var k in s) if (k.Value != 2) return true; return false; }
            var esle = new Dictionary<int, int>();
            bool Olur(int a, int b)
            {
                if (sapma > 0) { var h = P(b); if (q[a].Hata(h[0], h[1], h[2]) > sapma * sapma * agir[a]) return false; }
                esle.Clear(); int ortak = 0;
                foreach (int f in komsu[a])
                {
                    if (!canli[f]) continue; int va = -1, vb = -1; foreach (int v in yuz[f]) { if (kume[v] == a) va = v; else if (kume[v] == b) vb = v; }
                    if (vb < 0) continue; ortak++; int o; if (esle.TryGetValue(va, out o)) { if (o != vb) return false; } else esle[va] = vb;
                }
                if (ortak == 0 || ortak > 2) return false; if (Acik(a) && ortak != 1) return false; if (ortak == 1 && !Acik(b)) return false;
                var na = new HashSet<int>(); foreach (int f in komsu[a]) if (canli[f]) foreach (int v in yuz[f]) na.Add(kume[v]);
                var nb = new HashSet<int>(); foreach (int f in komsu[b]) if (canli[f]) foreach (int v in yuz[f]) nb.Add(kume[v]);
                int k = 0; foreach (int v in na) if (v != a && v != b && nb.Contains(v)) k++; if (k != ortak) return false;   // bağ koşulu: yüzey kendine yapışmasın
                foreach (int f in komsu[a])
                {
                    if (!canli[f]) continue; int va = -1; bool bVar = false; foreach (int v in yuz[f]) { if (kume[v] == a) va = v; if (kume[v] == b) bVar = true; }
                    if (bVar) continue; if (!esle.ContainsKey(va)) return false;   // bu yanın b'de karşılığı yok: dikiş kopar
                    var e = Dik(P(yuz[f][0]), P(yuz[f][1]), P(yuz[f][2])); var y = Dik(P(kume[yuz[f][0]] == a ? b : yuz[f][0]), P(kume[yuz[f][1]] == a ? b : yuz[f][1]), P(kume[yuz[f][2]] == a ? b : yuz[f][2]));
                    double le = Boy(e), ly = Boy(y); if (ly < 1e-14) return false; if (le > 1e-14 && (e[0] * y[0] + e[1] * y[1] + e[2] * y[2]) / (le * ly) < .35) return false;
                    if (pay != null)
                    {
                        var e0 = pay(P(yuz[f][0]), P(yuz[f][1]), P(yuz[f][2])); if (e0.Item1 < 0 && e0.Item2 > 0) return false;
                        if (e0.Item2 > 0 && pay(P(kume[yuz[f][0]] == a ? b : yuz[f][0]), P(kume[yuz[f][1]] == a ? b : yuz[f][1]), P(kume[yuz[f][2]] == a ? b : yuz[f][2])).Item1 < Math.Min(payEnAz, e0.Item1) - 1e-6) return false;
                    }
                }
                return true;
            }
            while (kalan > hedef && sira.Count > 0)
            {
                var c = sira.Min; sira.Remove(c); if (surum[c.a] != c.sa || surum[c.b] != c.sb || !Olur(c.a, c.b)) continue;
                foreach (int f in komsu[c.a])
                {
                    if (!canli[f]) continue; bool bVar = false; foreach (int v in yuz[f]) if (kume[v] == c.b) bVar = true;
                    if (bVar) { canli[f] = false; kalan--; continue; }
                    for (int k = 0; k < 3; k++) if (kume[yuz[f][k]] == c.a) yuz[f][k] = esle[yuz[f][k]]; komsu[c.b].Add(f);
                }
                q[c.b].Ekle(q[c.a]); agir[c.b] += agir[c.a]; surum[c.a]++; surum[c.b]++; komsu[c.a].Clear(); komsu[c.b].RemoveAll(f => !canli[f]); Adaylar(c.b);
            }
            var cik = new List<int>[alt.Length]; for (int s = 0; s < alt.Length; s++) cik[s] = new List<int>();
            for (int i = 0; i < yuz.Count; i++) if (canli[i]) cik[yuzAlt[i]].AddRange(yuz[i]);
            var son = new int[alt.Length][]; for (int s = 0; s < alt.Length; s++) son[s] = cik[s].ToArray(); return son;
        }
    }
}
