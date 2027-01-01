// ÜRETİLİR (yalnız deneme dalı): Yeni cihazı. Game/Bulut.cs Esitle/Yaz ile aynı adımlar, iCloud deposu yerel kopya + zaman damgası.
using System; using System.Collections.Generic; using BirdieSmash.Core; using Ortak;
namespace Yeni
{
    public class Cihaz : ICihaz
    {
        class K : IKayit { public Dictionary<string,string> d; public string Get(string k) { string v; return d.TryGetValue(k, out v) ? v : null; } public void Set(string k, string v) { d[k] = v; } }
        readonly K k; Gear g; public Depo Dp; public Cihaz(Dictionary<string,string> d, Depo p) { k = new K { d = d }; Dp = p; }
        string M(string a) { return k.Get(a); }
        void Esitle()
        {
            if (!Dp.acik) return; string b = Dp.Oku(); var kr = BulutKayit.Karsilastir(M("tuytop_ekonomi"), b, M(TuyDukkan.ANAHTAR));
            if (kr == BulutKayit.Karar.Yukle)
            {
                string eski = M(TuyDukkan.ANAHTAR); BulutKayit.Ac(b, (a, v) => k.Set(a, v), (a, v) => { });
                var r = BulutKayit.YukleSonrasiBirlestir(M("tuytop_ekonomi"), BulutKayit.BulutDefterMetni(b), eski);
                if (r != null) { k.Set("tuytop_ekonomi", r[0]); k.Set(TuyDukkan.ANAHTAR, r[1]); Yaz(); }
            }
            else if (kr == BulutKayit.Karar.Birlestir) { var r = BulutKayit.SatinBirlestir(M("tuytop_ekonomi"), M(TuyDukkan.ANAHTAR), b); k.Set("tuytop_ekonomi", r[0]); k.Set(TuyDukkan.ANAHTAR, r[1]); Yaz(); }
            else if (kr == BulutKayit.Karar.Yaz) Yaz();
        }
        void Yaz() { if (!Dp.acik) return; if (!BulutKayit.Yazilabilir(M("tuytop_ekonomi"), Dp.Oku(), M(TuyDukkan.ANAHTAR))) return; var s = BulutKayit.Goruntu(M, a => null); if (s != null) Dp.Yaz(s); }
        public void Ac() { Esitle(); g = new Gear(k, 0); int ad; Kozmetik.EmekliIade(g, out ad); }
        public int Al(int p, string id) { int n = TuyDukkan.Teslim(g, k, TuyDukkan.PAKETLER[p].id, id); Yaz(); return n; }
        public int Oyna(bool won, DateTime t) { int o = g.eko.tuy; g.Odul(won, false, 7, false, 0, 3, t); Yaz(); return g.eko.tuy - o; }
        public int Gorunum(Random r)
        {
            var l = new List<string[]>(); foreach (var kat in new[] { Kozmetik.SAPKA, Kozmetik.MODEL, Kozmetik.YUZ }) foreach (var o in Kozmetik.Liste(kat)) if (o.fiyat > 0 && Kozmetik.AlOlur(g, kat, o.id, null)) l.Add(new[] { kat, o.id, o.fiyat + "" });
            if (l.Count == 0) return 0; var x = l[r.Next(l.Count)]; int o0 = g.eko.tuy; if (!Kozmetik.Al(g, x[0], x[1], null)) throw new Exception("görünüm alınmadı"); if (o0 - g.eko.tuy != int.Parse(x[2])) throw new Exception("görünüm fiyatı"); return int.Parse(x[2]);
        }
        public int Ekipman(Random r)
        {
            var l = new List<string[]>(); int f, kp; foreach (var y in Gear.YUVA) if (g.YukseltOlur(y.k, out f, out kp)) l.Add(new[] { y.k, null, f + "" });
            foreach (var y in Gear.MODEL_YUVA) foreach (var m in Gear.GEAR[y].Values) if (g.AlOlur(y, m.id)) l.Add(new[] { y, m.id, m.fiyat + "" });
            if (l.Count == 0) return 0; var x = l[r.Next(l.Count)]; int o0 = g.eko.tuy; if (!(x[1] == null ? g.Yukselt(x[0]) : g.Al(x[0], x[1]))) throw new Exception("ekipman alınmadı"); if (o0 - g.eko.tuy != int.Parse(x[2])) throw new Exception("ekipman fiyatı"); return int.Parse(x[2]);
        }
        public void Xp(int n) { g.eko.xp += n; g.EkoYaz(); }
        public void Kazan(int n) { g.ReklamOduluSabit(n); Yaz(); }
        public int Tuy { get { return g.eko.tuy; } }
        public int Satin { get { return g.eko.satin; } }
        public int Toplam { get { return TuyDukkan.Toplam(M(TuyDukkan.ANAHTAR)); } }
        public string Sahip { get { var a = new List<string>(g.eko.acik); a.Sort(string.CompareOrdinal); var s = string.Join(",", a); foreach (var y in Gear.YUVA) s += "|" + y.k + g.eko.sv[y.k]; return s + "|xp" + g.eko.xp; } }
        public int Alabilir { get { int n = 0, f, kp; foreach (var y in Gear.YUVA) if (g.YukseltOlur(y.k, out f, out kp)) n++; foreach (var y in Gear.MODEL_YUVA) foreach (var m in Gear.GEAR[y].Values) if (g.AlOlur(y, m.id)) n++; return n; } }
    }
}
