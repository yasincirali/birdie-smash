// İlk maç (2026-12-14, yasin: "Bu ekidklerim hepsini düzeltelim"; profil değerlendirmesi B1).
// Yeni oyuncunun 5 sayılık ilk maçı Ayar.zorluk'tan (varsayılan Orta) geliyordu: 3 adımlık dersten sonra ekipmansız oyuncu
// ilk maçı sık kaybediyordu, ilk oturumun en büyük bırakma anı. İlk maç artık oyuncunun ayarından bağımsız yumuşak bir rakiple
// oynanır: Kolay'ın lastik bandı, sert profil yok, hız ×RAKIP_K ve YARDIM kademesi (Match.YardimUygula ile aynı ölçek).
// Ayar.zorluk'a dokunulmaz: ikinci maç oyuncunun seçtiği (ya da varsayılan) zorlukta. Ölçüm (Denge.cs "ilk", 300 maç, zayıf bot
// pHit .035): Orta %35, Kolay %44, ,85+2 %75, ,8+3 %85, ,85+4 %88. Seçilen ,8+3: zayıf oyuncu da çoğunlukla kazanır, rakip
// yine top döndürür (fark +2,3; 5–0 değil). Kariyer ayar botu (.07) %98.
namespace BirdieSmash.Core
{
    public static class IlkMac
    {
        public const float RAKIP_K = .8f;
        public const int YARDIM = 3;
        public static void Uygula(MatchOptions o)
        {
            if (o == null || !o.ilk) return;
            o.rakipK = RAKIP_K; o.lastik = 1f; o.sert = false; o.yardim = YARDIM; o.kontrol = false;   // geç okumanın rakip payı da yok (Match.KontrolRakip)
        }
    }
}
