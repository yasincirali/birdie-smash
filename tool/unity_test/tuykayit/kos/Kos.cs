extern alias e; extern alias y;
using System; using System.Collections.Generic; using Ortak;
static class Kos
{
    static int hata; static readonly Dictionary<string,int> say = new Dictionary<string,int>();
    static void H(string s) { string k = s.Split(':')[0]; int n; say.TryGetValue(k, out n); say[k] = n + 1; if (n < 3) Console.WriteLine("HATA " + s); hata++; }
    static readonly int[] PK = { 1000, 3500, 8000, 20000 };
    static ICihaz C(bool yeni, Dictionary<string,string> d, Depo p) { return yeni ? (ICihaz)new y::Yeni.Cihaz(d, p) : new e::Eski.Cihaz(d, p); }
    static int Main()
    {
        var T0 = new DateTime(2027, 1, 1, 12, 0, 0);
        // 1) tek cihaz: eski sürümde oyna, al, harca; güncelle; bakiye ve sahiplik aynı, eski alım ekipman da alabilir; sonra her işlem tam tutar; arada eski sürüme dönüp gelme
        for (int tohum = 0; tohum < 3000; tohum++)
        {
            var r = new Random(tohum); var d = new Dictionary<string,string>(); var dp = new Depo { s = new Sunucu(), acik = tohum % 3 != 0 }; bool yeni = false; var c = C(false, d, dp); c.Ac(); int beklenen = c.Tuy, satin = 0, islem = 0; c.Xp(r.Next(0, 60000));
            for (int i = 0; i < 60; i++)
            {
                if (i == 20 || i > 20 && r.Next(12) == 0)
                {
                    string s0 = c.Sahip; int t0 = c.Tuy, a0 = c.Alabilir; bool onceki = yeni; yeni = i == 20 || r.Next(4) != 0; dp.cevrimici = r.Next(3) != 0; c = C(yeni, d, dp); c.Ac();
                    if (c.Tuy != t0) H("gecis bakiye: " + tohum + " " + i + " " + t0 + "→" + c.Tuy); if (c.Sahip != s0) H("gecis sahiplik: " + tohum + " " + i);
                    if (i == 20 && (c.Satin != 0 || c.Alabilir != a0)) H("eski alım kısıtlandı: " + tohum);
                    if (!yeni) satin = -1; else if (satin < 0) satin = c.Satin;
                }
                int g0 = c.Tuy - c.Satin;
                switch (r.Next(7))
                {
                    case 0: { int p = r.Next(4); if (i < 20 || r.Next(2) == 0) { string id = "I" + islem++; if (c.Al(p, id) != PK[p]) H("teslim: " + tohum); beklenen += PK[p]; if (yeni) satin += PK[p]; if (c.Al(p, id) != 0) H("iki kez teslim: " + tohum); } break; }
                    case 1: case 2: beklenen += c.Oyna(r.Next(2) == 0, T0.AddDays(i)); break;
                    case 3: case 4: { int f = c.Gorunum(r); beklenen -= f; if (yeni) satin = Math.Max(0, satin - f); break; }
                    case 5: { int f = c.Ekipman(r); beklenen -= f; if (yeni && f > g0) H("ekipman paket Tüy'ü harcadı: " + tohum); break; }
                    case 6: { int n = r.Next(100); c.Kazan(n); beklenen += n; break; }
                }
                if (c.Tuy != beklenen || c.Tuy < 0) { H("bakiye: " + tohum + " " + i + " " + c.Tuy + "≠" + beklenen); break; }
                if (yeni && satin >= 0 && c.Satin != satin) { H("paket payı: " + tohum + " " + i + " " + c.Satin + "≠" + satin); break; }
                if (c.Satin < 0 || c.Satin > c.Tuy) H("pay sınırı: " + tohum);
            }
            // 2) silip yeniden kurma: iCloud açıkken hepsi döner
            if (dp.acik) { dp.cevrimici = true; c = C(true, d, dp); c.Ac(); int t1 = c.Tuy; string s1 = c.Sahip; var dp2 = new Depo { s = dp.s }; var c2 = C(true, new Dictionary<string,string>(), dp2); c2.Ac(); if (c2.Tuy != t1 || c2.Sahip != s1 || c2.Satin != c.Satin) H("yeniden kurma: " + tohum + " " + t1 + "→" + c2.Tuy); }
        }
        Console.WriteLine("tek cihaz bitti, hata " + hata);
        // 3) iki/üç telefon; kip 0 hepsi yeni · 1 karışık, sonunda hepsi güncellenir · 2 hepsi eski · 3 karışık kalır. oyun: 0 yalnız alım, 1 maçlı; gy: aynı alımın öbür telefonda ya da aynısında yeniden teslimi + geri yükle
        // yogun: çok sık çevrimdışı alım (en kötü hâl); değilse gerçeğe yakın: en çok iki alım, çoğu zaman çevrimiçi
        for (int yogun = 1; yogun >= 0; yogun--) for (int gy = 0; gy < 2; gy++) for (int kip = 0; kip < 4; kip++) for (int oyun = 0; oyun < 2; oyun++)
        {
            int kayip = 0, fazla = 0, N = 2500; long ky = 0, fz = 0;
            for (int tohum = 0; tohum < N; tohum++)
            {
                var r = new Random(tohum * 7 + kip); var sv = new Sunucu(); int n = 2 + r.Next(2), alinan = 0, no = 0, macTuy = 0; var ids = new List<int>(); var cs = new ICihaz[n]; var ds = new Depo[n]; var vs = new Dictionary<string,string>[n]; var yn = new bool[n];
                for (int i = 0; i < n; i++) { ds[i] = new Depo { s = sv }; vs[i] = new Dictionary<string,string>(); yn[i] = kip == 0 || kip % 2 == 1 && (i == 0 || i > 1 && r.Next(2) == 0); cs[i] = C(yn[i], vs[i], ds[i]); cs[i].Ac(); }
                for (int a = 0; a < 25; a++)
                {
                    int i = r.Next(n); ds[i].cevrimici = r.Next(yogun == 1 ? 3 : 10) != 0;
                    switch (r.Next(5))
                    {
                        case 0: if (yogun == 1 || no < 2) { int p = r.Next(4); cs[i].Al(p, "T" + no++); ids.Add(p); alinan += PK[p]; } break;
                        case 1: cs[i].Ac(); break; case 2: cs[i] = C(yn[i], vs[i], ds[i]); cs[i].Ac(); break;
                        case 3: if (oyun == 1) macTuy += cs[i].Oyna(r.Next(2) == 0, T0.AddDays(a)); break;
                        case 4: if (gy == 1) { if (no > 0) { int q = r.Next(no); cs[i].Al(ids[q], "T" + q); } cs[i].Ac(); } break;
                    }
                }
                if (kip == 1) for (int i = 0; i < n; i++) yn[i] = true;
                for (int i = 0; i < n; i++) { ds[i].cevrimici = true; cs[i] = C(yn[i], vs[i], ds[i]); } for (int tur = 0; tur < 4; tur++) for (int i = 0; i < n; i++) cs[i].Ac();
                int enAz = int.MaxValue, enCok = 0; foreach (var c in cs) { enAz = Math.Min(enAz, c.Tuy); enCok = Math.Max(enCok, c.Tuy); }
                if (enAz < alinan) { kayip++; ky += alinan - enAz; if (kip == 0) H("çok cihaz kayıp: " + tohum + " " + enAz + "<" + alinan); }
                if (enCok > alinan + macTuy) { fazla++; fz += enCok - alinan - macTuy; if (kip == 0) H("çok cihaz fazla: gy" + gy + " oyun" + oyun + " " + tohum + " " + enCok + ">" + (alinan + macTuy)); }
            }
            Console.WriteLine("çok cihaz · " + (yogun == 1 ? "yoğun · " : "olağan · ") + new[] { "hepsi yeni", "karışık sonra güncel", "hepsi eski", "karışık kalır" }[kip] + (oyun == 1 ? " + maç" : "") + (gy == 1 ? " + yeniden teslim/geri yükle" : "") + ": " + N + " deneme, kayıp " + kayip + " (" + ky + "), fazla " + fazla + " (" + fz + ")");
        }
        foreach (var kv in say) Console.WriteLine(kv.Key + ": " + kv.Value); Console.WriteLine(hata == 0 ? "TÜY KAYIT TAMAM" : "TÜY KAYIT HATA " + hata); return hata == 0 ? 0 : 1;
    }
}
