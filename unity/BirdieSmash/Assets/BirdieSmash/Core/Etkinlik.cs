// Yılbaşı dönemi (2026-12-17, yasin: "yılbaşı skin ve hareketleri eklenebilir"). Dönem yalnız GÖRÜNÜŞ değiştirir: Dolap'ın
// set şeridi ilk açılışta Yılbaşı çipiyle gelir, Oyna zemininde hafif kar ve ışık yanar (Hareketi azalt açıkken yok).
// Satış, fiyat ve ödül dönemden bağımsızdır: Gunluk.cs ve TuyDukkan.cs kuralı (süreli/kaçırılabilir özel ödül, süreli teklif,
// geri sayım yok) burada da geçerli. Tarih cihazın yerel saatidir (Gunluk ile aynı); sunucu yok, saati oynamak yalnız süsü değiştirir.
using System;

namespace BirdieSmash.Core
{
    public static class Etkinlik
    {
        public const string YILBASI = "yilbasi";
        // 20 Aralık – 7 Ocak, iki uç dahil.
        public static bool Yilbasi(DateTime t) { return t.Month == 12 && t.Day >= 20 || t.Month == 1 && t.Day <= 7; }
    }
}
