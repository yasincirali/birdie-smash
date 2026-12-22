// Kare hızı kararının sınavı (Core/KareTempo, 2026-12-22 akıcılık denetimi): eski düz ortalama ile kesik ortalama aynı kare dizilerinde.
//   mcs -nologo -out:kt.exe tool/unity_test/KareTempoOlc.cs unity/BirdieSmash/Assets/BirdieSmash/Core/KareTempo.cs && mono kt.exe
// Beklenen: 60 ya da 120 Hz'i tutan telefonda 3 sn içine düşen en çok üç uzun kare (toplam 1,2 sn'ye dek) karar değiştirmez;
// sürekli yavaş telefonda (22 ms / 12 ms) karar eskisi gibi iner.
using System;
using BirdieSmash.Core;
static class KareTempoOlc
{
    static int hata;
    static float Duz(float taban, float[] uzun) { float top = 0; int n = 0, k = 0; while (top < 3) { float d = n > 20 && k < uzun.Length && n % 20 == 0 ? uzun[k++] : taban; top += d; n++; } return top / n; }
    static float Kesik(float taban, float[] uzun) { var t = new KareTempo(); float o; int n = 0, k = 0; while (true) { float d = n > 20 && k < uzun.Length && n % 20 == 0 ? uzun[k++] : taban; n++; if (t.Ekle(d, out o)) return o; } }
    static void Sina(string ad, float taban, float[] uzun, float esik, bool tutar)
    {
        float a = Duz(taban, uzun), b = Kesik(taban, uzun); bool ea = a <= esik, eb = b <= esik;
        Console.WriteLine(ad + " · eski " + (a * 1000).ToString("F1") + " ms " + (ea ? "tutuyor" : "TUTMUYOR") + " · yeni " + (b * 1000).ToString("F1") + " ms " + (eb ? "tutuyor" : "TUTMUYOR") + " · beklenen " + (tutar ? "tutuyor" : "TUTMUYOR"));
        if (eb != tutar) { hata++; Console.WriteLine("HATA: " + ad); }
    }
    static int Main()
    {
        float s60 = 1 / 60f, s120 = 1 / 120f, e60 = 1 / 50f, e120 = 1 / 100f;
        Sina("60 Hz düz", s60, new float[0], e60, true); Sina("120 Hz düz", s120, new float[0], e120, true);
        Sina("60 Hz + 300, 250 ms", s60, new[] { .3f, .25f }, e60, true); Sina("120 Hz + 300, 250 ms", s120, new[] { .3f, .25f }, e120, true);
        Sina("60 Hz + 3 × 400 ms", s60, new[] { .4f, .4f, .4f }, e60, true); Sina("120 Hz + 3 × 400 ms", s120, new[] { .4f, .4f, .4f }, e120, true);
        Sina("yavaş telefon 22 ms", .022f, new float[0], e60, false); Sina("yavaş telefon 22 ms + uzunlar", .022f, new[] { .3f, .2f }, e60, false);
        Sina("120'yi tutamayan 12 ms", .012f, new float[0], e120, false); Sina("sık takılan (her 20 karede 60 ms, 15 kez)", s60, new[] { .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f }, e60, true);
        Console.WriteLine(hata == 0 ? "TAMAM" : hata + " hata"); return hata;
    }
}
