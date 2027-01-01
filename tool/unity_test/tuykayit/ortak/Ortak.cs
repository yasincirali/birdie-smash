using System; using System.Collections.Generic;
namespace Ortak
{
    public interface ICihaz { void Ac(); int Al(int p, string id); int Oyna(bool won, DateTime t); int Gorunum(Random r); int Ekipman(Random r); void Xp(int n); void Kazan(int n); int Tuy { get; } int Satin { get; } int Toplam { get; } string Sahip { get; } int Alabilir { get; } }
    public class Sunucu { public string v; public long t; public static long saat; }
    // iCloud anahtar-değer deposu: cihazın yerel kopyası; çevrimiçi olunca en son yazılan kazanır.
    public class Depo { public Sunucu s; string v; long t; public bool acik = true, cevrimici = true;
        public void Es() { if (!cevrimici) return; if (s.t > t) { v = s.v; t = s.t; } else if (t > s.t) { s.v = v; s.t = t; } }
        public string Oku() { Es(); return v; } public void Yaz(string x) { v = x; t = ++Sunucu.saat; Es(); } }
}
