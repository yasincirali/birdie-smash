// Kişiye göre kaydırma hızı (2026-12-13, yasin: "diğer geliştirmeler için de ... paralel başla"; özet önerisi Vuruş #1).
// Drop (< 0,75) ve smaç/drive (> 1,7) eşikleri px/ms olarak herkese aynıydı. Kaydırması doğal olarak yavaş olan oyuncu smaç
// isteyip drive/clear alıyor, hızlı oyuncu drop isteyip clear alıyordu ("smaç istedim drive çıktı"). Temel derste oyuncunun
// yavaş istenen (kısa servis, drop) ve hızlı istenen (smaç, sıçrayarak smaç, drive, file vuruşu) kaydırmaları ölçülür; ders
// bitince tek bir çarpan (k) çıkar ve oyuncunun ham hızı k'ya bölünerek oyunun ölçeğine çevrilir (Match.hizK, ShotPlan).
// Kural değişmez: ShotPlan'ın eşikleri, gücü, hedefi aynı; yalnız "bu parmak için hızlı ne demek" okunur. Online'da paket
// temas noktası + çıkış hızı taşır (Core/Uzak), karşı telefon girdiyi yeniden sınıflandırmaz: çarpan yalnız yerel girdiyi
// okur, iki oyuncunun vuruşları aynı fizikten çıkar (eşit şartlar bozulmaz).
//
// 2026-12-14 (yasin: "Bu eksiklerimin hepsini düzeltelim"; profil değerlendirmesi B4): "Antrenmanı geç" ölçümü de atlıyordu ve
// oyun bir daha önermiyordu; ayrışmayan ölçüm sessizce 0 dönüyordu. Artık ölçülmemiş oyuncunun (ders atlandı ya da sonuç 0)
// gerçek maç vuruşlarının ham hızı toplanır (Match.hamHiz, servis ve dokunuş hariç) ve PASIF_N vuruşta bir kez Pasif() çalışır:
// alt çeyreğin medyanı "yavaş", üst beşte birin medyanı "hızlı" sayılır, Hesapla'dan çıkan k bire doğru yarıya çekilir ve
// [PASIF_ALT, PASIF_UST] içinde tutulur. Etiketsiz veri olduğu için temkinli: dersin ölçümünden daha az oynatır. Sonuç yine
// çıkmazsa (ayrışma yok) oyuncu varsayılan eşiklerle sürer ve Ayarlar bunu söyler (Ayar.hizDurum); toplama durur.
//
// Seçim: k, yavaş medyanı drop'a (s/k < 0,75) ve hızlı medyanı smaça (f/k > 1,7) düşüren aralığın (s/0,75, f/1,7)
// geometrik ortası. Aralık boşsa (oyuncunun yavaşı ile hızlısı birbirine eşiklerin oranından, 2,27 kattan yakın) tek çarpanla
// ikisi birden tutmaz; smaç öne alınır (en büyük hayal kırıklığı ve yanlış drop rakibe kolay top), drop renkli izle öğretilir.
// Sınır [0,65, 1,5]: aşırı bir ölçüm (ör. dersi parmağı kaldırmadan geçmek) oyunu tanınmaz yapmasın. Az örnek (< 2+2) ya da
// ayrışmayan ölçüm (f < 1,3·s) sonuç vermez (0): oyuncu eski eşiklerle oynar. Sayılar tahmin; ralli kayıtlarıyla doğrulanmalı.
// Bilinen yanlılık: ders adımı iki başarıda biter, yani başarılı denemeler eşiğin doğru tarafındadır; ölçü en çok zorlanan
// (çok ıskalayan) oyuncuda kayar. Bu istenen yöndür.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public static class HizOlcek
    {
        public const float DROP = .75f, SMAC = 1.7f, EN_AZ_K = .65f, EN_COK_K = 1.5f, AYRIS = 1.3f, SMAC_PAY = 1.08f;
        public const int EN_AZ = 2;
        public const int PASIF_N = 30, PASIF_TAVAN = 80; public const float PASIF_ALT = .8f, PASIF_UST = 1.25f, PASIF_CEK = .5f;
        // İstenen vuruşun hız sınıfı: -1 yavaş, 1 hızlı, 0 ölçülmez (clear/lift/slice/blok hızla değil yön ve uzunlukla okunur).
        public static int Sinif(string istenen)
        {
            switch (istenen) { case "kisa": case "drop": return -1; case "smash": case "jump": case "drive": case "kill": return 1; }
            return 0;
        }
        public static float Medyan(List<float> l)
        {
            var a = new List<float>(l); a.Sort(); int n = a.Count; if (n == 0) return 0;
            return n % 2 == 1 ? a[n / 2] : (a[n / 2 - 1] + a[n / 2]) / 2;
        }
        // 0 = ölçü yok (eski eşikler). Döndürülen k: oyunun gördüğü hız = ham / k.
        public static float Hesapla(List<float> yavas, List<float> hizli)
        {
            if (yavas == null || hizli == null || yavas.Count < EN_AZ || hizli.Count < EN_AZ) return 0;
            float s = Medyan(yavas), f = Medyan(hizli); if (s <= 0 || f < s * AYRIS) return 0;
            float alt = s / DROP, ust = f / SMAC, k = alt < ust ? (float)Math.Sqrt(alt * ust) : ust / SMAC_PAY;
            return Math.Max(EN_AZ_K, Math.Min(EN_COK_K, k));
        }
        // Maç içi ölçüm (yukarıdaki 2026-12-14 notu). 0 = sonuç yok (az vuruş ya da ayrışma yok).
        public static float Pasif(List<float> ham)
        {
            if (ham == null || ham.Count < PASIF_N) return 0;
            var a = new List<float>(ham); a.Sort(); int n = a.Count, alt = Math.Max(EN_AZ, n / 4), ust = Math.Max(EN_AZ, n / 5);
            var yavas = a.GetRange(0, alt); var hizli = a.GetRange(n - ust, ust);
            float k = Hesapla(yavas, hizli); if (k <= 0) return 0;
            k = 1 + (k - 1) * PASIF_CEK; return Math.Max(PASIF_ALT, Math.Min(PASIF_UST, k));
        }
    }
}
