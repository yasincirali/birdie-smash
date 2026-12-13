// Lig sezonu (2026-12-14, yasin: "diğer geliştirmeler ... paralel başla", "1,2,3,5 bunlar yap tek pr da mergele"). Lig.SezonBitir
// yazılmıştı ama hiçbir yerden çağrılmıyordu: sezon hiç bitmiyordu. Bu dosya saf karar mantığıdır (Unity'siz, BotMac Sezonlar()).
//
// Sezon herkes için aynı takvimdir (oyuncuya göre değil): BASLANGIC'tan itibaren GUN günlük dilimler, UTC. Böylece Oyna'daki geri
// sayım ve sıralama listesi bütün oyuncularda aynı anda döner; sunucu (Cloud Code, sonraki dilim) aynı No()'yu hesaplar.
//   · GUN = 28: Lig.cs'in ilk tasarım notu "4 hafta" diyordu. Kısa sezon (1-2 hafta) kupayı sık keser, oyuncu lig atlamaya
//     yetişemez; uzun sezon (2-3 ay) geri sayımı anlamsız kılar. 4 hafta ayda bir dönüş nedeni verir. Öneri değer, yasin değiştirebilir.
//   · BASLANGIC 2026-12-14 Pazartesi 00:00 UTC (TR 03:00). İlk sezon 11 Ocak 2027'de biter.
//   · ODUL: sezon boyunca ulaşılan en yüksek lige (Lig.LIGLER sırası) göre Tüy. Bilerek ölçülü: kupa hâlâ istemciye güveniyor
//     (Game/Derece.cs; iki telefonla kendine karşı oynayarak kasılabilir). En üstte 500 Tüy ayda bir, en küçük paketin (1.000)
//     yarısı; Sv 30 ödülüyle (500) aynı tavan. Kasılsa da ekonomiyi bozmaz; sunucu doğrulaması gelince yükseltilebilir.
//
// Denetle kuralları:
//   · Kayıtta sezon yoksa (-1: bu sürümden önceki kayıt ya da hiç dereceli oynamamış): bugünün sezonu yazılır, sıfırlama ve ödül YOK.
//     Güncelleyen oyuncunun kupası ilk açılışta kesilmez.
//   · Kayıt geçmiş sezondaysa: her geçen sezon için bir Lig.SezonBitir (%60). Ödül yalnız ilk biten sezona (oyuncunun gerçekten
//     oynadığı sezon); sonrakilerde rozet -1 olduğu için ödül 0. En çok 12 sezon işlenir (bir yıl; sonrası zaten tabana iner).
//   · Kayıt gelecek sezondaysa (saat geri alındı): dokunulmaz, sezon geri sarılmaz.
// Saati ileri alan oyuncu sezonu erken bitirebilir; ödülü yalnız o sezonda yerleşip oynadıysa alır ve kupası %40 düşer. Sunucu saati
// sunucu doğrulamasıyla gelir.
using System;

namespace BirdieSmash.Core
{
    public static class Sezon
    {
        public const int GUN = 28;
        public static readonly DateTime BASLANGIC = new DateTime(2026, 12, 14, 0, 0, 0, DateTimeKind.Utc);
        public static readonly int[] ODUL = { 50, 100, 150, 250, 350, 500 };   // Bronz, Gümüş, Altın, Platin, Elmas, Şampiyon
        const int EN_COK = 12;

        // Sezon numarası (0: ilk sezon). BASLANGIC'tan önce negatiftir (taban bölme).
        public static int No(DateTime utc)
        {
            double g = (utc.ToUniversalTime() - BASLANGIC).TotalDays;
            return (int)Math.Floor(g / GUN);
        }
        public static DateTime Bitis(int no) { return BASLANGIC.AddDays((double)(no + 1) * GUN); }
        public static TimeSpan Kalan(DateTime utc) { var k = Bitis(No(utc)) - utc.ToUniversalTime(); return k < TimeSpan.Zero ? TimeSpan.Zero : k; }
        // Menüde gösterilen sezon adı: "Sezon 1" (No 0).
        public static int Gorunen(DateTime utc) { return Math.Max(1, No(utc) + 1); }

        public static int Odul(int lig) { return lig < 0 ? 0 : ODUL[Math.Min(lig, ODUL.Length - 1)]; }

        public class Devir { public bool degisti; public int biten = -1, rozet = -1, tuy; }

        public static Devir Denetle(LigDurum a, DateTime utc)
        {
            var d = new Devir(); int simdi = No(utc);
            if (a.sezon < 0) { a.sezon = simdi; d.degisti = true; return d; }
            if (a.sezon >= simdi) return d;
            int n = Math.Min(simdi - a.sezon, EN_COK); d.biten = a.sezon; d.degisti = true;
            for (int i = 0; i < n; i++)
            {
                int r = Lig.SezonBitir(a);
                if (i == 0) { d.rozet = r; d.tuy = Odul(r); }
            }
            a.sezon = simdi;
            return d;
        }
    }
}
