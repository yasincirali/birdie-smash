// Unity'siz rapor denemesi (2026-12-13): eğitim projesinin saf C# ortamını (BirdieOrtam + RaporToplayici) Core ile mono'da
// derler, sezgisel politikayla bütün basamakları oynatır. Neden: bulutta Unity yok; boru hattı (gözlem, eylem, ödül, rapor)
// ML-Agents'a bağlanmadan önce burada sınanır ve eğitimli ajanın raporu için "eğitimsiz oyuncu" tabanı verir.
//   bash tool/mlagents/rapor_deneme.sh [maç sayısı] [zorluklar, ör. 1 ya da 0,1,2,3] [kolay 1|0] [çıktı.md]
using System;
using System.Linq;
using BirdieSmash.Egitim;

static class RaporDeneme
{
    static int Main(string[] a)
    {
        int n = a.Length > 0 ? int.Parse(a[0]) : 4;
        int[] z = a.Length > 1 ? a[1].Split(',').Select(int.Parse).ToArray() : new[] { 1 };
        bool kolay = a.Length > 2 ? a[2] != "0" : true;
        string cikti = a.Length > 3 ? a[3] : "/tmp/birdie_ml_rapor.md";
        var plan = new RaporPlani(z, kolay, 11, n); var rapor = new RaporToplayici { politika = "sezgisel bot (eğitimsiz taban)" };
        var o = new BirdieOrtam { rapor = rapor }; var gz = new float[BirdieOrtam.GOZLEM]; var c = new float[BirdieOrtam.SUREKLI]; var d = new int[BirdieOrtam.AYRIK.Length];
        int hata = 0; OrtamAyar ay; var t0 = DateTime.Now;
        while ((ay = plan.Siradaki()) != null)
        {
            o.Kur(ay);
            while (!o.Bitti)
            {
                o.Gozlem(gz);
                foreach (var v in gz) if (float.IsNaN(v) || v < -1.001f || v > 1.001f) { Console.WriteLine("HATA: gözlem aralık dışı " + v); hata++; break; }
                o.Sezgisel(c, d); o.Eylem(c, d); o.Ilerle(); o.OdulAl();
                if (hata > 5) return 1;
            }
        }
        System.IO.File.WriteAllText(cikti, rapor.Markdown());
        Console.WriteLine(plan.Toplam + " maç, " + (DateTime.Now - t0).TotalSeconds.ToString("0") + " sn → " + cikti);
        return hata > 0 ? 1 : 0;
    }
}
