// "Günün maçı hazır" yerel bildirimi (2026-12-14, profil değerlendirmesi C2; yasin: "bu eksiklerin hepsini düzeltelim").
// Oyunda geri çağıran hiçbir şey yoktu: Günün maçı her gün yenilenir ama oyuncu ancak uygulamayı kendisi açınca görür.
// Kural (seri baskısı ve suçluluk dili yok, best practice: isteğe bağlı, seyrek, değerli an sonrasında sorulur):
//  - İzin ilk açılışta istenmez. Oyuncu bir Günün maçını kazanınca (değeri gördüğü an) Oyna'da küçük bir kart sorar:
//    "Haber ver" iOS izin penceresini açar, "Şimdi değil" kartı kapatır; kart en çok SOR_AZAMI kez çıkar, iOS'ta
//    reddedilince hiç çıkmaz. Ayarlar › Ses ve his › "Günün maçı bildirimi" ile her zaman açılıp kapanır (tuytop_bildirim).
//  - Kuyrukta en çok bir bildirim: uygulama arka plana geçerken yarına (oyuncunun bugün oynadığı saat, 10:00–21:00 arasına
//    sıkıştırılır) tek bildirim kurulur, uygulama açılınca silinir. Böylece oyuncu her gün açıyorsa hiç bildirim görmez;
//    gelmediği günün ertesi tek bir hatırlatma alır, sonra uygulamayı yeniden açana kadar hiçbir şey gelmez (üst üste
//    bildirim, "serin bozulacak" ya da rozet yok).
//  - Metin yarının değiştiricisini ve ödülünü söyler ("Bugün: Altın ralli · kazanınca +100 Tüy"): tek bilgi, tek eylem.
// iOS dışında (Editor, Android) sessiz: Destek false, Ayarlar satırı ve kart görünmez. Yerli köprü Plugins/iOS/BirdieBildirim.mm.
using UnityEngine;
using BirdieSmash.Core;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace BirdieSmash.Game
{
    public static class Bildirim
    {
        public const string ANAHTAR = "tuytop_bildirim", SOR_ANAHTAR = "tuytop_bildirim_sor";
        public const int SOR_AZAMI = 2, SAAT_EN_ERKEN = 10, SAAT_EN_GEC = 21;
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void BirdieBildirimDurumSor();
        [DllImport("__Internal")] static extern int BirdieBildirimDurum();
        [DllImport("__Internal")] static extern void BirdieBildirimIzin();
        [DllImport("__Internal")] static extern void BirdieBildirimIptal();
        [DllImport("__Internal")] static extern void BirdieBildirimPlanla(string baslik, string metin, int saniye);
        public static bool Destek { get { return true; } }
#else
        public static bool Destek { get { return false; } }
#endif
        /// Oyuncunun seçimi: -1 hiç sorulmadı, 0 kapalı, 1 açık.
        public static int Secim { get { return PlayerPrefs.GetInt(ANAHTAR, -1); } }
        public static bool Acik { get { return Secim == 1; } }
        /// iOS izni: -1 bilinmiyor (okunuyor ya da iOS dışı), 0 sorulmadı, 1 reddedildi, 2 izin var.
        public static int Sistem
        {
            get
            {
#if UNITY_IOS && !UNITY_EDITOR
                try { return BirdieBildirimDurum(); } catch { return -1; }
#else
                return -1;
#endif
            }
        }
        public static bool Reddedildi { get { return Sistem == 1; } }
        /// Oyna'daki tek seferlik kart çıkabilir mi (Günün maçı galibiyetinden sonra GameRoot sorar).
        public static bool Sorulabilir { get { return Destek && Secim == -1 && PlayerPrefs.GetInt(SOR_ANAHTAR, 0) < SOR_AZAMI && (Sistem == 0 || Sistem == 2); } }

        public static void DurumSor()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { BirdieBildirimDurumSor(); } catch { }
#endif
        }
        public static void Ac()
        {
            PlayerPrefs.SetInt(ANAHTAR, 1); Ayar.KaydetSonra(); Olcum.Kaydet(Olcum.BILDIRIM, "bildirim_acildi", "sistem", Sistem);
#if UNITY_IOS && !UNITY_EDITOR
            try { if (Sistem != 2) BirdieBildirimIzin(); } catch { }   // reddedilmişse iOS pencere açmaz; Ayarlar satırı notu söyler
#endif
        }
        public static void Kapat() { Olcum.Kaydet(Olcum.BILDIRIM, "bildirim_kapatildi"); PlayerPrefs.SetInt(ANAHTAR, 0); Ayar.KaydetSonra(); Iptal(); }
        /// "Şimdi değil": seçim değişmez (sorulmadı kalır), yalnız sorma sayısı artar.
        public static void Ertele() { Olcum.Kaydet(Olcum.BILDIRIM, "bildirim_ertelendi"); PlayerPrefs.SetInt(SOR_ANAHTAR, PlayerPrefs.GetInt(SOR_ANAHTAR, 0) + 1); Ayar.KaydetSonra(); }
        public static void Iptal()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { BirdieBildirimIptal(); } catch { }
#endif
        }
        /// Bildirim anı: yarın, bugünkü saat [SAAT_EN_ERKEN, SAAT_EN_GEC] aralığına sıkıştırılmış, tam saat.
        public static System.DateTime Zaman(System.DateTime simdi)
        {
            int s = Mathf.Clamp(simdi.Hour, SAAT_EN_ERKEN, SAAT_EN_GEC);
            return simdi.Date.AddDays(1).AddHours(s);
        }
        /// Arka plana geçişte: eskisini sil, açıksa yarına tek bildirim kur.
        public static void Planla(System.DateTime simdi)
        {
            Iptal();
            if (!Destek || !Acik || Sistem != 2) return;
            var z = Zaman(simdi); int sn = (int)(z - simdi).TotalSeconds; if (sn < 60) return;
            var g = Gunluk.Bugun(z);
            string baslik = L.T("Günün maçı hazır"), metin = L.T("Bugün: {0} · kazanınca +{1} Tüy", L.T(g.deg.ad), Gunluk.OdulTuy);
#if UNITY_IOS && !UNITY_EDITOR
            try { BirdieBildirimPlanla(baslik, metin, sn); } catch { }
#else
            if (baslik == null || metin == null) return;   // iOS dışı: kurulacak bir şey yok
#endif
        }
    }
}
