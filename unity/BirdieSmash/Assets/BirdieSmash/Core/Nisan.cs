// Kişiye göre nişan (2026-12-27, yasin "İlk üçünü hazırla"; araştırma: "Tek parmakla yer ve yön hassasiyeti", 3. öneri).
// Oyun kaydırmanın yönünü topun YERDEKİ izdüşümünden okur (GameRoot.Yonlu). Topu havada gördüğü yerden hedefe doğru kaydıran oyuncunun
// yönü buna göre fazla açılır: aynı hareketle top yan çizginin dışına gider (benzetim: yanlış bölge %38 yerine %64). İki tarz da doğaldır,
// biri seçilirse öbürü bozulur; bu yüzden derste üç hedefe (sol, orta, sağ) ikişer kaydırmayla ölçülür.
//   w: 0 topun yerdeki izinden, 1 topun kendisinden nişan alıyor (arası karışım). b: parmağın değişmeyen kayması (derece, + sağa).
// Ölçülmemiş oyuncu (Var = false) bugünkü gibi okunur. Yalnız yerel girdi: karşı telefon temas noktası ve çıkış hızını alır (Core/Uzak).
using System;
using System.Collections.Generic;
using System.Globalization;

namespace BirdieSmash.Core
{
    public struct NisanOrnek { public float yer, top, parmak; }   // derece, 0 = yukarı, + sağa: hedefe yerdeki izden / topun kendisinden bakınca ve parmağın yönü

    public struct NisanOlcu
    {
        public bool var; public float w, b;
        // Az örnek, dağınık parmak ya da ölçüye sığmayan sonuç: ölçü yok (eski okuma). Sayılar benzetimden.
        public const int EN_AZ = 5; public const float DAGINIK = 13, B_TAVAN = 9, W_CEK = 25, B_CEK = 1.2f;
        // En küçük kareler: parmak = yer + w·(top − yer) + b. w ve b sıfıra çekilir (W_CEK derece², B_CEK örnek): altı kaydırma az, küçük bir
        // sapma için oyuncunun nişanı değiştirilmesin.
        public static NisanOlcu Hesapla(List<NisanOrnek> l)
        {
            var o = new NisanOlcu(); int n = l == null ? 0 : l.Count; if (n < EN_AZ) return o;
            double sx = 0, sy = 0, sxx = 0, sxy = 0; foreach (var q in l) { double x = q.top - q.yer, y = q.parmak - q.yer; sx += x; sy += y; sxx += x * x; sxy += x * y; }
            double N = n + B_CEK, A = sxx + W_CEK - sx * sx / N, w = Math.Max(0, Math.Min(1, (sxy - sx * sy / N) / Math.Max(1e-3, A))), b = (sy - w * sx) / N, h = 0;
            foreach (var q in l) { double e = q.parmak - q.yer - w * (q.top - q.yer) - b; h += e * e; }
            if (Math.Sqrt(h / Math.Max(1, n - 2)) > DAGINIK) return o;
            o.var = true; o.w = (float)w; o.b = (float)Math.Max(-B_TAVAN, Math.Min(B_TAVAN, b)); return o;
        }
        public string Yaz(bool solak) { return var ? w.ToString("0.###", CultureInfo.InvariantCulture) + ";" + b.ToString("0.##", CultureInfo.InvariantCulture) + ";" + (solak ? "sol" : "sag") : ""; }
        // Öbür elle ölçülen nişan kullanılmaz: başparmağın kayması aynalanır, ama ölçü değildir.
        public static NisanOlcu Oku(string s, bool solak)
        {
            var o = new NisanOlcu(); var p = (s ?? "").Split(';'); float w, b; if (p.Length != 3 || p[2] != (solak ? "sol" : "sag")) return o;
            if (!float.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out w) || !float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out b) || !(w >= 0 && w <= 1 && Math.Abs(b) <= B_TAVAN)) return o;
            o.var = true; o.w = w; o.b = b; return o;
        }
    }
}
