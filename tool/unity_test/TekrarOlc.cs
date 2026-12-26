// Sayı tekrarı kurgusunun ölçümü ve önizleme kaydı (2026-12-22, Core/TekrarKurgu). Bot maçları oynar; tekrar tetikleyen her sayıda
// kurguyu kurar ve denetler. Unity gerekmez:
//   mcs -out:/tmp/tekrar.exe tool/unity_test/TekrarOlc.cs unity/BirdieSmash/Assets/BirdieSmash/Core/*.cs && mono /tmp/tekrar.exe [json klasörü]
//   mono /tmp/tekrar.exe say [maç]   her maç uzunluğunda maç başına kaç tekrar çıkıyor (TekrarKurgu.Olur; eski kural yanında)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BirdieSmash.Core;
using V = BirdieSmash.Core.TekrarKurgu.V;

static class TekrarOlc
{
    class Fr { public float t; public V me, op, top; public bool var; public string mc, oc; public float mp, opf, mt, ot, md, od; public V[] ayak; public float[] v; public object Kopya() { return MemberwiseClone(); } }
    class An { public List<Fr> f; public float tV, tS; public string vurus; public int ralli; public bool smac, gercek; public string ad; }
    static V W(float x, float y, float z) { return new V(x - Court.MID, z, Court.NET - y); }
    static string F(float v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }
    static string J(V v) { return "[" + F(v.x) + "," + F(v.y) + "," + F(v.z) + "]"; }
    static readonly Random rng = new Random(7);
    static V Al(List<Fr> f, float t, Func<Fr, V> g)
    {
        if (t <= f[0].t) return g(f[0]); if (t >= f[f.Count - 1].t) return g(f[f.Count - 1]);
        int lo = 0, hi = f.Count - 1; while (hi - lo > 1) { int m = (lo + hi) / 2; if (f[m].t <= t) lo = m; else hi = m; }
        float u = (t - f[lo].t) / Math.Max(1e-5f, f[hi].t - f[lo].t); return V.Ara(g(f[lo]), g(f[hi]), u);
    }
    // Rakibin gerçek ayakları: klip × faz tablosu (DOKUM=<dosya> tekrar_onizleme.py yazar; AYAK=<dosya> ile okunur). Yoksa kurgu hazır duruşu kullanır.
    static readonly Dictionary<string, float[]> AYAK = AyakOku();
    static Dictionary<string, float[]> AyakOku()
    {
        string y = Environment.GetEnvironmentVariable("AYAK"); if (y == null || !File.Exists(y)) return null; var d = new Dictionary<string, float[]>();
        foreach (var l in File.ReadAllLines(y)) { var p = l.Split(' '); d[p[0] + " " + p[1]] = p.Skip(2).Select(q => float.Parse(q, CultureInfo.InvariantCulture)).ToArray(); } return d;
    }
    static V[] Ayak(List<Fr> f, float t)
    {
        var q = f[0]; foreach (var z in f) if (Math.Abs(z.t - t) < Math.Abs(q.t - t)) q = z; float[] a; float u = q.opf % 1; if (u < 0) u += 1;
        if (!AYAK.TryGetValue(q.oc + " " + (int)Math.Round(u * 20), out a)) a = AYAK["idle 0"];
        double h = Math.PI - q.od * Math.PI / 180; float c = (float)Math.Cos(h), s = (float)Math.Sin(h); var r = new V[4];
        for (int i = 0; i < 2; i++)
        {
            float x0 = a[i * 6], y0 = a[i * 6 + 1], z0 = a[i * 6 + 2] - .115f, x1 = x0 + (a[i * 6 + 3] - x0) * .65f, y1 = y0 + (a[i * 6 + 4] - y0) * .65f, z1 = a[i * 6 + 5] + .058f;   // bilek → tabanın ortası, parmak kemiği ucu → ayakkabı burnu
            r[i * 2] = q.op + new V(x0 * c - y0 * s, z0, x0 * s + y0 * c); r[i * 2 + 1] = q.op + new V(x1 * c - y1 * s, z1, x1 * s + y1 * c);
        }
        return r;
    }
    static List<An> Topla(int mac)
    {
        var L = new List<An>(); int ilk = int.Parse(Environment.GetEnvironmentVariable("ILK") ?? "1"); bool yalnizGercek = Environment.GetEnvironmentVariable("GERCEK") == "1";   // GERCEK=1: yalnız maçta gerçekten kazanılan sayılar (türetilmiş düşüşte rakip topa varmış olur)
        for (int seed = ilk; seed < ilk + mac; seed++)
        {
            var st = Match.STIL[Match.STIL_SIRA[seed % 3]];
            var M = new Match(seed, new MatchOptions { easy = seed % 3 != 0, target = 21, stil = st, saha = "salon", bestRally = 99 });
            var f = new List<Fr>(); float clk = 0, tV = -1; string vur = null; An bek = null, syn = null; List<PathPt> yol = null; int guard = 0; const float dt = 1 / 60f; V son = new V();
            while (!M.over && guard++ < 60 * 1500)
            {
                Oyna(M);
                M.Update(dt); clk += dt;
                foreach (var e in M.events)
                {
                    if (e.kind == Ev.Hit && e.who == "me") { tV = clk; vur = M.s != null && M.s.serve ? null : M.s != null ? (M.s.vurus ?? M.s.type) : null; }
                    if (e.kind == Ev.Point && e.who == "me" && vur != null && clk - tV < 2.2f && !M.matchDone && syn == null)
                    { bool sm = M.s != null && M.s.from == "me" && (M.s.type == "smash" || M.s.type == "jump"); if (sm || e.k >= 8) bek = new An { tV = tV, tS = clk, vurus = vur, ralli = (int)e.k, smac = sm, gercek = true }; }
                    // her vuruş türünden kazanan top: rakip yetişmemiş sayılır, top tahmin edilen yolunda yere iner (oyuncular gerçek kayıttan)
                    if (!yalnizGercek && e.kind == Ev.Hit && e.who == "me" && vur != null && syn == null && bek == null && rng.NextDouble() < (vur == "kill" ? .05 : .5) && M.s != null && M.s.landPred != null && M.s.landPred.path != null && M.s.landPred.net != null && M.s.landPred.net.ok && M.s.landPred.t < 1.9f)
                    { yol = M.s.landPred.path; syn = new An { tV = clk, tS = clk + M.s.landPred.t + .07f, vurus = vur, ralli = 14, smac = vur == "smash" || vur == "kill" || vur == "jump" }; }
                }
                M.events.Clear();
                var s = M.s; if (s != null) son = W(s.x, s.y, Math.Max(.03f, s.z));
                string c; float ph; var r = new Fr { t = clk, me = W(M.me.x, M.me.y, Match.JumpH(M.me) * .5f), op = W(M.op.x, M.op.y, Match.JumpH(M.op) * .5f), top = son, var = s != null };
                M.PickClip(M.me, true, out c, out ph); r.mc = c; r.mp = ph; M.PickClip(M.op, false, out c, out ph); r.oc = c; r.opf = ph; r.md = M.me.donus; r.od = M.op.donus;
                r.mt = Math.Max(-.1f, Math.Min(.1f, M.me.svx * .02f)); r.ot = Math.Max(-.1f, Math.Min(.1f, M.op.svx * .02f)); r.v = s != null ? new[] { s.vx, s.vz, -s.vy } : new float[3];
                f.Add(r); if (f.Count > 240) f.RemoveAt(0);
                if (syn != null && clk > syn.tS + .5f)
                {
                    var g = new List<Fr>(); V h = Al(f, syn.tV, q => q.top); foreach (var q in f) { var z = (Fr)q.Kopya(); if (q.t >= syn.tV) { float u = q.t - syn.tV - .07f; int ix = Math.Max(0, Math.Min(yol.Count - 1, (int)(u / Shuttle.DT / 4))); var P = yol[ix]; z.top = u <= 0 ? h : W(P.x, P.y, Math.Max(.03f, P.z)); if (ix > 0) { var O = yol[ix - 1]; z.v = new[] { (P.x - O.x) * 60, (P.z - O.z) * 60, -(P.y - O.y) * 60 }; } } g.Add(z); }
                    syn.f = g; if (g[0].t < syn.tV - .3f) L.Add(syn); syn = null;
                }
                if (bek != null && clk - bek.tS > 1.1f) { bek.f = new List<Fr>(f); L.Add(bek); bek = null; }
            }
        }
        return L;
    }
    static TekrarKurgu.Kurgu Kur(An a, float asp)
    {
        return TekrarKurgu.Kur(new TekrarKurgu.Girdi { tVurus = a.tV, tSayi = a.tS, ilk = a.f[0].t, son = a.f[a.f.Count - 1].t, vurus = a.vurus, ben = t => Al(a.f, t, q => q.me), rakip = t => Al(a.f, t, q => q.op), top = t => Al(a.f, t, q => q.top), rakipAyak = AYAK == null ? (Func<float, V[]>)null : t => Ayak(a.f, t), asp = asp });
    }
    static void Yaz(string dir, string ad, An a, float asp)
    {
        var k = Kur(a, asp); var sb = new StringBuilder("{\"tur\":\"" + k.tur + "\",\"vurus\":\"" + a.vurus + "\",\"ralli\":" + a.ralli + ",\"asp\":" + F(asp) + ",\"sure\":" + F(k.sure) + ",\"kareler\":[");
        const float dt = 1 / 30f; int ci = 0; float t = k.cekim[0].bas; bool ilk = true;
        while (true)
        {
            var c = k.cekim[ci]; V p, b; float tv; TekrarKurgu.Kamera(k, c, t, out p, out b, out tv);
            var q = a.f.OrderBy(z => Math.Abs(z.t - t)).First();
            sb.Append(ilk ? "" : ",").Append("\n{\"c\":" + ci + ",\"t\":" + F(t - a.tV) + ",\"h\":" + F(TekrarKurgu.Hiz(k, c, t)) + ",\"yer\":\"" + c.yer + "\",\"p\":" + J(p) + ",\"b\":" + J(b) + ",\"tv\":" + F(tv)
                + ",\"me\":" + J(Al(a.f, t, z => z.me)) + ",\"op\":" + J(Al(a.f, t, z => z.op)) + ",\"top\":" + J(Al(a.f, t, z => z.top)) + ",\"v\":[" + string.Join(",", q.v.Select(F)) + "],\"mc\":\"" + q.mc + "\",\"mp\":" + F(q.mp) + ",\"oc\":\"" + q.oc + "\",\"opf\":" + F(q.opf)
                + ",\"mt\":" + F(q.mt) + ",\"ot\":" + F(q.ot) + ",\"md\":" + F(q.md) + ",\"od\":" + F(q.od) + "}"); ilk = false;
            for (int i = 0; i < 8; i++) { t = TekrarKurgu.Ilerle(k, k.cekim[ci], t, dt / 8); if (t >= k.cekim[ci].son) { ci++; if (ci >= k.cekim.Count) break; t = k.cekim[ci].bas; } }
            if (ci >= k.cekim.Count) break;
        }
        // sonraki 1 sn canlı kayıt gerekmez; olay zamanları önizleme sesi ve geçişi için
        sb.Append("],\"tDus\":" + F(k.tDus - a.tV) + ",\"dus\":" + J(k.dus) + "}"); File.WriteAllText(Path.Combine(dir, ad + ".json"), sb.ToString());
    }
    // ---- engeller (CourtView ölçüleri; dünya kutuları: x0,y0,z0, x1,y1,z1) ----
    class Kutu { public string ad; public float x0, y0, z0, x1, y1, z1; public Kutu(string a, float a0, float b0, float c0, float a1, float b1, float c1) { ad = a; x0 = a0; y0 = b0; z0 = c0; x1 = a1; y1 = b1; z1 = c1; }
        public float Uzak(V p) { float dx = Math.Max(0, Math.Max(x0 - p.x, p.x - x1)), dy = Math.Max(0, Math.Max(y0 - p.y, p.y - y1)), dz = Math.Max(0, Math.Max(z0 - p.z, p.z - z1)); return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz); }
        public bool Keser(V a, V b) { float t0 = 0, t1 = 1; return Dilim(a.x, b.x - a.x, x0, x1, ref t0, ref t1) && Dilim(a.y, b.y - a.y, y0, y1, ref t0, ref t1) && Dilim(a.z, b.z - a.z, z0, z1, ref t0, ref t1); }
        static bool Dilim(float o, float d, float l, float h, ref float t0, ref float t1) { if (Math.Abs(d) < 1e-6f) return o >= l && o <= h; float a = (l - o) / d, b = (h - o) / d; if (a > b) { float q = a; a = b; b = q; } t0 = Math.Max(t0, a); t1 = Math.Min(t1, b); return t0 <= t1; } }
    // saha: 0 panolu (salon, turnuva, okul, gece, neon) · 1 kulüp (komşu kort, yan tribün ve yan pano yok) · 2 sokak (yan pano yok)
    static List<Kutu> Engel(int saha)
    {
        var l = new List<Kutu>(); const float X = 4.3f, H = .75f, D = .25f; float en = (Court.CW + 2.5f - 1.6f) / 4, R = Court.L / 2, KO = TekrarKurgu.KORIDOR;
        foreach (float s in new[] { -1f, 1f })
        {
            Action<string, float, float, float, float, float, float> yan = (ad, a, b, c, d, e, f) => l.Add(new Kutu(ad, s > 0 ? a : -d, b, c, s > 0 ? d : -a, e, f));
            if (saha == 0) foreach (float q in new[] { -1f, 1f }) { float z0 = R + 1.25f - .8f - 3 * en, z1 = R + 1.25f - .8f; yan("yan pano", X, 0, q > 0 ? z0 : -z1, X + D, H, q > 0 ? z1 : -z0); yan("köşe pano", X - .8f, 0, q > 0 ? z1 : -z1 - .95f, X + D, H, q > 0 ? z1 + .95f : -z1); }
            if (saha != 1) for (int r = 0; r < 2; r++) yan("yan tribün+seyirci", X + .05f + r * .55f + (r == 0 ? 0 : 0), 0, -R - 1, X + .05f + (r + 1) * .55f, .55f + r * .42f, R + 1);
            if (saha != 1) yan("yan seyirci", X + .05f + .12f, .5f, -R - 1, X + 1.3f, 2.2f, R + 1);
            yan("yan duvar", saha == 1 ? 12.9f : 11, -1, -20, 14, 9, 11);
            if (saha == 1) { yan("komşu file", 5.05f, .76f, -.02f, 11.2f, 1.56f, .02f); yan("komşu direk", 5.03f, 0, -.03f, 5.07f, 1.56f, .03f); }
            yan("direk", 3.03f, 0, -.02f, 3.07f, 1.56f, .02f);
        }
        l.Add(new Kutu("file", -3.05f, .76f, -.015f, 3.05f, 1.55f, .015f));
        l.Add(new Kutu("baş hakem", -4.06f, 0, -.27f, -3.2f, 2.5f, .27f)); l.Add(new Kutu("servis hakemi", 3.4f, 0, -.15f, 3.9f, 1.35f, .35f)); l.Add(new Kutu("ölçer", 3.07f, 0, -.21f, 3.23f, 1.16f, -.19f));
        l.Add(new Kutu("uzak pano", -4.3f, 0, R + 1.25f, 4.3f, H, R + 1.5f)); l.Add(new Kutu("uzak tribün", -4.65f, 0, R + 1.45f, 4.65f, 2.3f, R + 2.6f)); l.Add(new Kutu("uzak duvar", -13, -1, 10.3f, 13, 9, 11));
        l.Add(new Kutu("yakın pano", -4.3f, 0, -R - 1.5f, 4.3f, H, -R - 1.25f)); l.Add(new Kutu("yakın tribün", -4.65f, 0, -R - 2.65f - KO - .3f + 1.4f - 0, 4.65f, 2.3f, -R - 1.25f - .3f - KO + 0)); l.Add(new Kutu("yakın duvar", -13, -1, -20, 13, 9, -R - 1.25f - .3f - KO - 3.2f));
        return l;
    }
    static void Denetle(List<An> L)
    {
        var enY = new Dictionary<string, float>(); var kesen = new Dictionary<string, int>(); var dis = new Dictionary<string, int>(); var hizlar = new List<float>(); int kare = 0, top = 0, topIc = 0, temasDis = 0, dusDis = 0, ayakDis = 0, n = 0, ortuk = 0, dusN = 0, anN = 0, anBin = 0, anArd = 0; var ara = new Dictionary<string, List<float>>(); float don = 0, zum = 0; string donAd = ""; float insan = 9;
        foreach (float asp in new[] { .4615f, .5622f, .75f }) for (int saha = 0; saha < 3; saha++)
        {
            var E = Engel(saha);
            foreach (var a in L)
            {
                var k = Kur(a, asp); n++; int ci = 0;
                foreach (var c in k.cekim)
                {
                    V oncekiY = new V(); float oncekiTv = 0; bool var = false; const float dt = 1 / 60f;
                    for (float t = c.bas; t < c.son; t = TekrarKurgu.Ilerle(k, c, t, dt))
                    {
                        V p, b, y; float tv, sx, sy; TekrarKurgu.Kamera(k, c, t, out p, out b, out tv); y = (b - p).Birim; kare++;
                        foreach (var e in E) { float u = e.Uzak(p), o; string ad = c.yer + " · " + e.ad; if (!enY.TryGetValue(ad, out o) || u < o) enY[ad] = u; }
                        V me = Al(a.f, t, q => q.me), op = Al(a.f, t, q => q.op), tp = Al(a.f, t, q => q.top); insan = Math.Min(insan, Math.Min((new V(me.x, p.y, me.z) - p).Boy, (new V(op.x, p.y, op.z) - p).Boy));
                        if (var) { float w = (float)(Math.Acos(Math.Min(1, V.Ic(y, oncekiY))) * 180 / Math.PI) / dt; hizlar.Add(w); if (w > don) { don = w; donAd = k.tur + " " + c.yer + " " + a.vurus; } zum = Math.Max(zum, Math.Abs((float)Math.Log(tv / oncekiTv)) / dt); } oncekiY = y; oncekiTv = tv; var = true;
                        V oz = c.topuIzle && t > k.tVurus + k.donma + .1f ? tp : new V(me.x, me.y + 1.1f, me.z);   // o anın öznesi görünür mü (file ağı saydam, sayılmaz)
                        foreach (var e in E) if (e.ad != "file" && e.Keser(p, oz)) { string ad = k.tur + " " + c.yer + " · " + e.ad; int o; kesen.TryGetValue(ad, out o); kesen[ad] = o + 1; }
                        if (t >= k.tVurus - .06f) { top++; if (TekrarKurgu.Izdus(p, b, tv, asp, tp, out sx, out sy) > 0 && Math.Abs(sx) < 1 && Math.Abs(sy) < .86f || !c.topuIzle && t > k.tVurus + k.donma) topIc++; else { int o; dis.TryGetValue(k.tur + " " + a.vurus, out o); dis[k.tur + " " + a.vurus] = o + 1; } }
                    }
                    { V p, b; float tv, sx, sy; if (ci == 0) { TekrarKurgu.Kamera(k, c, k.tVurus, out p, out b, out tv); TekrarKurgu.Izdus(p, b, tv, asp, k.temas, out sx, out sy); if (Math.Abs(sx) > .97f || Math.Abs(sy) > .86f) temasDis++; TekrarKurgu.Izdus(p, b, tv, asp, k.ben(k.tVurus), out sx, out sy); if (Math.Abs(sx) > .95f || Math.Abs(sy) > .86f) ayakDis++; }
                      else { TekrarKurgu.Kamera(k, c, k.tDus, out p, out b, out tv); TekrarKurgu.Izdus(p, b, tv, asp, k.dus, out sx, out sy); if (Math.Abs(sx) > .95f || Math.Abs(sy) > .86f) dusDis++; dusN++; { float ar = Enumerable.Range(0, 3).Average(i => { float q = TekrarKurgu.AyakAra(k, c.k1, i); anN++; if (q < 0) anBin++; if (q < -TekrarKurgu.ARDINDA) anArd++; return q; }); string kt = (a.gercek ? "" : "türetilmiş ") + k.tur; if (!ara.ContainsKey(kt)) ara[kt] = new List<float>(); ara[kt].Add(ar); if (saha == 0 && asp < .47f && ar < 0) { if (Environment.GetEnvironmentVariable("DOK") != null) Console.WriteLine("BIN " + a.vurus + " ara " + F(ar) + " kam " + J(c.k1) + " dus " + J(k.dus) + " ayak " + string.Join(" ", k.ayak[0].Select(J)) + " op " + J(k.rakip(k.tDus)) + " ben " + J(k.ben(k.tDus))); } } V m = k.ben(k.tDus); if (new Kutu("ben", m.x - .3f, 0, m.z - .3f, m.x + .3f, 1.7f, m.z + .3f).Keser(p, k.dus)) ortuk++; } }
                    ci++;
                }
            }
        }
        Console.WriteLine("denetim: " + n + " tekrar (3 ekran × 3 saha düzeni), " + kare + " kare");
        Console.WriteLine("  top kadrajda %" + F(100f * topIc / top) + " · temas dışarıda " + temasDis + " · ayak dışarıda " + ayakDis + " · düşüş dışarıda " + dusDis + " · düşüşü oyuncunun örttüğü " + ortuk + "/" + dusN + " · en hızlı çevirme " + F(don) + "°/sn (" + donAd + ") · en hızlı zum " + F(zum) + "/sn · oyuncuya en yakın " + F(insan) + " m");
        Console.WriteLine("  düşen top / rakibin ayakkabısı (" + (AYAK == null ? "hazır duruş" : "iskeletten") + "): " + string.Join(" | ", ara.Select(q => q.Key + " biniyor " + q.Value.Count(v => v < 0) + "/" + q.Value.Count + ", ayakkabının ardında " + q.Value.Count(v => v < -TekrarKurgu.ARDINDA))) + " · bütün anlarda biniyor %" + F(100f * anBin / anN) + ", ayakkabının ardında %" + F(100f * anArd / anN));
        hizlar.Sort(); Console.WriteLine("  çevirme hızı: ortanca " + F(hizlar[hizlar.Count / 2]) + " · %95 " + F(hizlar[hizlar.Count * 95 / 100]) + " · %99 " + F(hizlar[hizlar.Count * 99 / 100]) + "°/sn · topun kadraj dışı kareleri: " + string.Join(" | ", dis.OrderByDescending(q => q.Value).Select(q => q.Key + " " + q.Value)));
        Console.WriteLine("  kameraya en yakın engeller: " + string.Join(" | ", enY.OrderBy(q => q.Value).Take(9).Select(q => q.Key + " " + F(q.Value) + " m")));
        Console.WriteLine("  özneyi kesen engel (kare): " + (kesen.Count == 0 ? "yok" : string.Join(" | ", kesen.Select(q => q.Key + " " + q.Value))));
    }
    // Vuran oyuncu ikinci çekimde kadraj kenarında yarım mı: gövdenin (±.45 m) görünen payı %8–92 arası olan ekran süresi
    static void Yarim(List<An> L)
    {
        foreach (float asp in new[] { .4615f, .5622f, .75f }) foreach (var g in L.GroupBy(a => Kur(a, asp).tur).OrderBy(q => q.Key))
        {
            var ya = new List<float>(); var ta = new List<float>(); var yo = new List<float>(); var su = new List<float>(); var uz=new List<float>();
            foreach (var a in g)
            {
                var k = Kur(a, asp); var c = k.cekim[1]; const float dt = 1 / 120f; float y = 0, tam = 0, yok = 0, s = 0, kos = 0, enk = 0;
                for (float t = c.bas; t < c.son; t = TekrarKurgu.Ilerle(k, c, t, dt))
                {
                    V p, b; float tv, sx, sy; TekrarKurgu.Kamera(k, c, t, out p, out b, out tv); V me = Al(a.f, t, q => q.me);
                    float z = TekrarKurgu.Izdus(p, b, tv, asp, me + new V(0, 1.1f, 0), out sx, out sy), h = .45f / Math.Max(.1f, z) / (tv * asp); s += dt;
                    float pay = z < .3f ? 0 : Math.Max(0, Math.Min(1, sx + h) - Math.Max(-1, sx - h)) / (2 * h); if (pay > 0 && Math.Abs(sy) - 1.0f / z / tv > .84f) pay = 0;
                    if (pay < .08f) { yok += dt; kos = 0; } else if (pay > .92f) { tam += dt; kos = 0; } else { y += dt; kos += dt; enk = Math.Max(enk, kos); }
                }
                ya.Add(y); ta.Add(tam); yo.Add(yok); su.Add(s); uz.Add(enk);
            }
            ya.Sort(); uz.Sort(); Console.WriteLine(F(asp) + " " + g.Key + " n" + ya.Count + " · yarım ort " + F(ya.Average()) + " %90 " + F(ya[ya.Count * 9 / 10]) + " en çok " + F(ya.Last()) + " · kesintisiz %90 " + F(uz[uz.Count*9/10]) + " · tam ort " + F(ta.Average()) + " · yok " + F(yo.Average()) + " · çekim " + F(su.Average()));
        }
    }
    // Düşüşten çekim sonuna kadar rakip kadrajda nasıl: tam (başı ve iki yanı içeride), hiç yok ya da yarım (kenar ya da üst kesiyor).
    static void Bitis(List<An> L)
    {
        const float EN = .62f;   // maskotun kafası ve kolu gövdeden geniş (r838: balkabağı ±.4 m ile "yok" sayılıyor, ekranda yarım duruyordu)
        foreach (float asp in new[] { .4615f, .5622f, .75f }) foreach (var g in L.GroupBy(a => Kur(a, asp).tur).OrderBy(q => q.Key))
        {
            int n = 0, tam = 0, yok = 0, yan = 0, bas = 0, dis = 0; float tvT = 0;
            foreach (var a in g)
            {
                var k = Kur(a, asp); var c = k.cekim[1]; float t = Math.Min(c.son - .02f, k.tDus + .1f); V p, b; float tv, sx, sy, hx, hy; TekrarKurgu.Kamera(k, c, t, out p, out b, out tv); V op = Al(a.f, t, q => q.op);
                float z = TekrarKurgu.Izdus(p, b, tv, asp, op + new V(0, 1.0f, 0), out sx, out sy), h = EN / Math.Max(.1f, z) / (tv * asp); TekrarKurgu.Izdus(p, b, tv, asp, op + new V(0, 1.75f, 0), out hx, out hy);
                float pay = z < .3f ? 0 : Math.Max(0, Math.Min(1, sx + h) - Math.Max(-1, sx - h)) / (2 * h); if (pay > 0 && Math.Abs(sy) - 1.0f / z / tv > .84f) pay = 0;
                n++; tvT += tv; if (pay < .08f) yok++; else if (pay < .9f) yan++; else if (hy > .86f) bas++; else tam++; TekrarKurgu.Izdus(p, b, tv, asp, k.dus, out sx, out sy); if (Math.Abs(sx) > .95f || Math.Abs(sy) > .86f) dis++;
            }
            Console.WriteLine("bitiş " + F(asp) + " " + g.Key + " n" + n + " · rakip tam %" + F(100f * tam / n) + " · yok %" + F(100f * yok / n) + " · yandan yarım %" + F(100f * yan / n) + " · başı kesik %" + F(100f * bas / n) + " · tv " + F(tvT / n) + " · düşüş dışarıda " + dis);
        }
    }
    // Maç sonu: kazananın durabileceği her yer (40 cm ızgara), iki yarı, üç ekran, kart zamanında ya da dokunuşla erken (şampiyonlukta dar bant: belden yukarısı). Kamera engele .12 m'den
    // yakın olmamalı, baş ve ayak kadrajda kalmalı; yakın çekimden banda geçişte kare kare sıçrama olmamalı (60 kare/sn).
    static void Zafer()
    {
        float en = 9, yaTv = 0, sicY = 0, sicA = 0, sicP = 0, gov = 0, boyK = 9, boyB = 0; string ad = "", sicYer = ""; int n = 0, kot = 0, kes = 0, dis = 0; var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int saha = 0; saha < 3; saha++) { var E = Engel(saha); foreach (float asp in new[] { .4615f, .5622f, .75f }) foreach (int on in new[] { 1, -1 }) foreach (bool sam in new[] { false, true }) foreach (float yakin in new[] { sam ? ZaferKurgu.YAKIN_SAMP : ZaferKurgu.YAKIN, .4f, -1f })
            for (float x = -2.8f; x <= 2.81f; x += .8f) for (float z = .35f; z <= 7.2f; z += .7f)
            {
                var a = new V(x, 0, -on * z); var mr = ZaferKurgu.Merkez(a, on) - a; float oy = 0, ob = 0; V op = new V(), oc = new V(); int k0 = yakin < 0 ? 0 : (int)Math.Round(yakin * 60), son = k0 + 60 * 5;
                for (int i = 0; i < son; i++)
                {
                    int c = i < k0 ? 1 : 2; float t = (c == 1 ? i : i - k0) / 60f; V p, b; float tv, k; ZaferKurgu.Kamera(a, on, c, t, yakin < 0 ? -1 : k0 / 60f, sam, false, .12f, sam ? .27f : .40f, asp, out p, out b, out tv, out k);
                    float d = (new V(p.x, 0, p.z) - a).Boy, by = c == 1 ? 1.75f : 1.75f, ny = (by - p.y) / (d * tv) + k, na = (0 - p.y) / (d * tv) + k; V q = (new V(p.x, 0, p.z) - a).Birim;
                    if (i > 0) { float dy = Math.Max(Math.Abs(ny - oy), c == 2 && sam ? 0 : Math.Abs(na - ob)), da = (float)(Math.Acos(Math.Min(1, V.Ic(q, oc))) * 180 / Math.PI), dp = (p - op).Boy; if (dy > sicY) { sicY = dy; sicYer = J(a) + " kare " + (i - k0) + (sam ? " şampiyon" : ""); } sicA = Math.Max(sicA, da); sicP = Math.Max(sicP, dp); }
                    oy = ny; ob = na; oc = q; op = p; if (i % 9 != 0) continue; n++; yaTv = Math.Max(yaTv, tv); if (c == 1) { boyK = Math.Min(boyK, (ny - na) / 2); boyB = Math.Max(boyB, (ny - na) / 2); }
                    gov = Math.Max(gov, (float)(Math.Acos(Math.Max(-1, Math.Min(1, V.Ic(q, mr.Birim)))) * 180 / Math.PI)); if (ny > .9f || na < (sam && c == 2 ? -9 : -.88f)) dis++;
                    foreach (var e in E) { float u = e.Uzak(p); if (u < en) { en = u; ad = c + ". çekim · " + e.ad; } if (u < .12f) kot++; if (e.Keser(p, a + new V(0, 1, 0))) kes++; }
                }
            } }
        Console.WriteLine("maç sonu: " + n + " durum · engele en yakın " + F(en) + " m (" + ad + ") · .12 m'den yakın " + kot + " · özneyi kesen " + kes + " · baş/ayak kadraj dışı " + dis + " · karede en çok: ekranda " + F(sicY * 50) + " % (" + sicYer + "), açı " + F(sicA) + "°, kamera " + F(sicP * 100) + " cm · gövdeyle açı " + F(gov) + "° · yakında boy %" + F(boyK * 100) + "–" + F(boyB * 100) + " · en geniş tv " + F(yaTv) + " · " + sw.ElapsedMilliseconds + " ms");
    }
    // Maç başına tekrar sayısı: aynı bot maçlarında eski (3 tavan, 3 ara, uzun ralli muaf) ve yeni kural. Kurallar bozulursa 1 döner.
    static int Say(int mac)
    {
        int hata = 0; Console.WriteLine("hedef · maç · ort. toplam sayı · uygun sayı/maç · tekrar/maç eski → yeni · en çok eski → yeni · tekrarsız maç eski → yeni · en kısa ara eski → yeni");
        foreach (int hedef in new[] { 5, 7, 11, 15, 21 })
        {
            int top = 0, uygun = 0, bitti = 0; var es = new List<int>(); var ye = new List<int>(); int esAra = 99, yeAra = 99;
            for (int seed = 1; seed <= mac; seed++)
            {
                var M = new Match(seed, new MatchOptions { easy = seed % 3 != 0, target = hedef, stil = Match.STIL[Match.STIL_SIRA[seed % 3]], saha = "salon", bestRally = 99 });
                int e0 = 0, y0 = 0, eS = -99, yS = -99, guard = 0;
                while (!M.over && guard++ < 60 * 1500)
                {
                    Oyna(M); M.Update(1 / 60f);
                    foreach (var e in M.events) if (e.kind == Ev.Point && e.who == "me" && !M.matchDone)
                    {
                        bool sm = M.s != null && M.s.from == "me" && (M.s.type == "smash" || M.s.type == "jump"); int r = (int)e.k, no = M.sc[0] + M.sc[1]; if (sm || r >= 12) uygun++;
                        if ((sm || r >= 12) && e0 < 3 && (r >= 12 || no - eS >= 3)) { if (e0 > 0) esAra = Math.Min(esAra, no - eS); e0++; eS = no; }
                        if (TekrarKurgu.Olur(sm, r, hedef, y0, no, yS)) { if (y0 > 0) yeAra = Math.Min(yeAra, no - yS); y0++; yS = no; }
                    }
                    M.events.Clear();
                }
                if (M.over) bitti++; top += M.sc[0] + M.sc[1]; es.Add(e0); ye.Add(y0); if (y0 > TekrarKurgu.Tavan(hedef)) hata++;
            }
            if (yeAra < TekrarKurgu.ARA) hata++;
            Console.WriteLine(hedef + " · " + bitti + "/" + mac + " · " + F(top / (float)mac) + " · " + F(uygun / (float)mac) + " · " + F((float)es.Average()) + " → " + F((float)ye.Average()) + " · " + es.Max() + " → " + ye.Max() + " · " + es.Count(q => q == 0) + " → " + ye.Count(q => q == 0) + " · " + (esAra == 99 ? "-" : esAra.ToString()) + " → " + (yeAra == 99 ? "-" : yeAra.ToString()));
        }
        Console.WriteLine(hata == 0 ? "TAMAM" : "HATA " + hata); return hata == 0 ? 0 : 1;
    }
    // Sinematik sahneler: kaç sayıda kuruldu (kalanı eski kurgu), kamera hızı ve dönüşü, vuruşta/düşüşte kadraj. Ekran saatinde 60 kare/sn.
    static void SahneSay(List<An> L)
    {
        foreach (float asp in new[] { .4615f, .5622f, .75f }) foreach (var g in L.GroupBy(a => Kur(a, asp).tur).OrderBy(q => q.Key))
        {
            var ned = new Dictionary<string, int>(); int n = 0, yeni = 0, kare = 0, ic = 0, oy = 0, oyN = 0; float don = 0, hiz = 0, ivme = 0, sure = 0, enSure = 0, fark = 0, yakin = 9;
            foreach (var a in g)
            {
                var k = Kur(a, asp); n++; if (k.cekim[1].sahne == TekrarKurgu.Sahne.Yok) { int o; ned.TryGetValue(TekrarKurgu.Neden, out o); ned[TekrarKurgu.Neden] = o + 1; continue; } yeni++; sure += k.sure; enSure = Math.Max(enSure, k.sure); V op = new V(), oy0 = new V(); bool var = false; float ov = -1, tSon = 0; const float dt = 1 / 60f;
                for (int ci = 0; ci < 2; ci++)
                {
                    var c = k.cekim[ci]; if (!c.devam) var = false;
                    float tb = c.devam ? tSon : c.bas; for (float t = tb; t < c.son; tSon = t = TekrarKurgu.Ilerle(k, c, t, dt))
                    {
                        V p, b; float tv, sx, sy; TekrarKurgu.Kamera(k, c, t, out p, out b, out tv); V y = (b - p).Birim, tp = Al(a.f, t, q => q.top), me = Al(a.f, t, q => q.me); if (var) { float w = (float)(Math.Acos(Math.Min(1, V.Ic(y, oy0))) * 180 / Math.PI) / dt, v = (p - op).Boy / dt; don = Math.Max(don, w); hiz = Math.Max(hiz, v); if (ov >= 0) ivme = Math.Max(ivme, Math.Abs(v - ov)); if (t == tb && c.devam) fark = Math.Max(fark, Math.Abs((p - op).Boy - Math.Max(0, ov) * dt)); ov = v; } else ov = -1; op = p; oy0 = y; var = true;
                        { V o1 = Al(a.f, t, q => q.op); yakin = Math.Min(yakin, Math.Min((new V(me.x, me.y + 1, me.z) - p).Boy, (new V(o1.x, o1.y + 1, o1.z) - p).Boy)); }
                        if (t > k.tVurus - .05f && (ci == 1 || c.don > 0)) { kare++; if (TekrarKurgu.Izdus(p, b, tv, asp, tp, out sx, out sy) > 0 && Math.Abs(sx) < 1 && Math.Abs(sy) < .84f) ic++; }
                        if (ci == 0) { oyN++; float ax, ay, bx, by; TekrarKurgu.Izdus(p, b, tv, asp, me, out ax, out ay); TekrarKurgu.Izdus(p, b, tv, asp, me + new V(0, 1.9f, 0), out bx, out by); if (Math.Abs(ax) < .97f && ay > -.86f && Math.Abs(bx) < .97f && by < .86f) oy++; }
                    }
                }
            }
            if (n > 0) Console.WriteLine("sahne " + F(asp) + " " + g.Key + " · yeni " + yeni + "/" + n + " · süre ort " + F(sure / Math.Max(1, yeni)) + " en çok " + F(enSure) + " · top kadrajda %" + F(100f * ic / Math.Max(1, kare)) + " · oyuncu baştan ayağa %" + F(100f * oy / Math.Max(1, oyN)) + " · en hızlı dönüş " + F(don) + "°/sn, yol " + F(hiz) + " m/sn, kareler arası hız farkı " + F(ivme) + " · devam sıçraması " + F(fark) + " m · oyuncuya en yakın " + F(yakin) + " m · kurulmayan: " + string.Join(", ", ned.Select(q => q.Key + " " + q.Value)));
        }
    }
    static void Oyna(Match M)
    {
        if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && rng.NextDouble() < .05)
        { double u = rng.NextDouble(); if (u < .5) M.SwipeServe((float)(rng.NextDouble() * 60 - 30), -60, .6f); else if (u < .75) M.SwipeServe(0, -70, 1.6f); else M.SwipeServe((float)(rng.NextDouble() * 120 - 60), -200, 1.8f); }
        Reach R; if (M.ReachInfo(out R) && rng.NextDouble() < .14)
        {
            double k = rng.NextDouble(); float sp = R.over ? (k < .6 ? 2.3f : k < .8 ? 1.25f : .6f) : (k < .3 ? 2.0f : k < .7 ? 1.2f : .6f);
            M.SwipeShot(new SwipeInput { dx = (float)(rng.NextDouble() * 220 - 110), dy = -(float)(120 + rng.NextDouble() * 150), speed = sp, R = 52, dist = (float)(rng.NextDouble() * 25), side = 1 });
        }
    }
    static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false); if (args.Length > 0 && args[0] == "say") return Say(args.Length > 1 ? int.Parse(args[1]) : 60);
        if (args.Length > 0 && args[0] == "bitis") { Bitis(Topla(args.Length > 1 ? int.Parse(args[1]) : 5)); return 0; }
        var L = Topla(args.Length > 1 ? int.Parse(args[1]) : 12);
        Console.WriteLine("aday sayı: " + L.Count);
        TekrarKurgu.Yeni = Environment.GetEnvironmentVariable("ESKI") != "1";   // ESKI=1: 22 Aralık kurgusu
        if (Environment.GetEnvironmentVariable("DURAN") == "1") foreach (var a in L) for (int i = 0; i < a.f.Count; i++) { var q = a.f[i]; q.op = new V(-1.7f, 0, 3.8f); a.f[i] = q; }   // ekran turundaki gibi yetişemeyen, yerinde duran rakip
        if (TekrarKurgu.Yeni) SahneSay(L);
        foreach (var g in L.GroupBy(a => Kur(a, .462f).tur).OrderBy(g => g.Key)) { var d = g.Select(a => Kur(a, .462f).sure).ToList(); Console.WriteLine(g.Key + ": " + g.Count() + " · süre ort " + F(d.Average()) + " en çok " + F(d.Max()) + " · vuruş " + string.Join(" ", g.GroupBy(a => a.vurus).Select(q => q.Key + ":" + q.Count()))); }
        if (args.Length < 3) { if (L.Count > 0) { Denetle(L); Yarim(L); } Zafer(); }   // üçüncü bağımsız değişken: yalnız önizleme kaydı
        if (args.Length > 0)
        {
            Directory.CreateDirectory(args[0]);
            foreach (var g in L.GroupBy(a => Kur(a, .462f).tur)) { int n = 0; foreach (var a in g.OrderByDescending(a => a.ralli).Take(14)) Yaz(args[0], g.Key + "_" + (n++), a, .462f); }
        }
        if (args.Length > 0)
            foreach (var q in new[] { new { ad = "Zafer_ben", a = new V(.8f, 0, -4.6f), on = 1, sam = false }, new { ad = "Zafer_file", a = new V(-.9f, 0, -1.1f), on = 1, sam = false }, new { ad = "Zafer_sampiyon", a = new V(-.5f, 0, -5.6f), on = 1, sam = true }, new { ad = "Zafer_rakip", a = new V(-.7f, 0, 4.4f), on = -1, sam = false } })
            {
                var sb = new StringBuilder("{\"on\":" + q.on + ",\"yer\":" + J(q.a) + ",\"sampiyon\":" + (q.sam ? "true" : "false") + ",\"kareler\":["); int f = 0; float yk = q.sam ? ZaferKurgu.YAKIN_SAMP : ZaferKurgu.YAKIN, kart = ZaferKurgu.KES + yk;
                for (float t = 0; t < 4.6f; t += 1 / 30f, f++)
                {
                    int c = t < ZaferKurgu.KES ? 0 : t < kart ? 1 : 2; float u = c == 0 ? t : c == 1 ? t - ZaferKurgu.KES : t - kart;
                    V p = new V(), b = new V(); float tv = 0, k = 0; if (c > 0) ZaferKurgu.Kamera(q.a, q.on, c, u, yk, q.sam, false, q.on < 0 ? .14f : .12f, q.on < 0 ? .88f : .40f, .4615f, out p, out b, out tv, out k);
                    sb.Append(f > 0 ? "," : "").Append("\n{\"t\":" + F(t) + ",\"c\":" + c + ",\"p\":" + J(p) + ",\"b\":" + J(b) + ",\"tv\":" + F(tv) + ",\"k\":" + F(k) + "}");
                }
                sb.Append("],\"bak\":[" + J(ZaferKurgu.Merkez(q.a, q.on)) + "]}"); File.WriteAllText(Path.Combine(args[0], q.ad + ".json"), sb.ToString());
            }
        return 0;
    }
}
