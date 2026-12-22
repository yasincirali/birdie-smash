// Kare hızı kararı için ortalama (2026-12-22 akıcılık denetimi, yasin: "uygulama menu ve oyun içi akıcılığı denetlesin").
// Kalite iki karar verir: 60 Hz'de kare süresi tutmuyorsa basamak iner (çözünürlük, MSAA, gölge), 120 Hz tutmuyorsa 60'a döner.
// İkisi de son ~3 sn'nin DÜZ ortalamasına bakıyordu. Perde altında kort + figür kurulumu, sayfa kurulumu, FBX'ten portre çizimi
// gibi tek seferlik uzun kareler (200–400 ms) pencereye girince toplam 500 ms fazlalık sağlam bir telefonu "tutamıyor" gösteriyordu:
// 120 Hz oturum boyunca kapanıyor, basamak iniyor ve çözünürlük o oturumda geri gelmiyordu (Kalite: çözünürlük yalnız inişte değişir).
// Kesik ortalama: penceredeki en uzun KES kare sayılmaz. Gerçekten yavaş telefonda her kare uzundur, üçünü atmak sonucu değiştirmez.
// Saf C# (UnityEngine yok): sınav tool/unity_test/KareTempoOlc.cs.
namespace BirdieSmash.Core
{
    public class KareTempo
    {
        public const int KES = 3; public const float PENCERE = 3f;
        float top, u0, u1, u2; int n;   // u0 ≥ u1 ≥ u2: penceredeki en uzun üç kare
        public int Kare { get { return n; } }
        public void Sifirla() { top = 0; n = 0; u0 = u1 = u2 = 0; }
        // Kareyi ekler. Pencere (atılan kareler dahil değil) dolunca true ve kesik ortalama; pencere sıfırlanır.
        public bool Ekle(float dt, out float ort)
        {
            top += dt; n++;
            if (dt > u0) { u2 = u1; u1 = u0; u0 = dt; } else if (dt > u1) { u2 = u1; u1 = dt; } else if (dt > u2) u2 = dt;
            float kalan = top - u0 - u1 - u2; ort = 0; if (n <= KES || kalan < PENCERE) return false;
            ort = kalan / (n - KES); Sifirla(); return true;
        }
    }
}
