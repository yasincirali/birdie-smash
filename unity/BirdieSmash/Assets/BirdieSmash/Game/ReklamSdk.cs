using System;
using UnityEngine;
using BirdieSmash.Core;
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
#endif

namespace BirdieSmash.Game
{
    // AdMob bağlantısı (2026-11-07, yasin: "şerit en başta bağlı olarak çıksın"). Google Mobile Ads Unity eklentisi
    // (Packages/manifest.json, OpenUPM). Yer kararları Game/Reklam.cs'de; ödüllü reklam kuralı Core/OdulluReklam.cs'de.
    //  - Sıra: UMP rıza bilgisi (AB/BK'de gerekirse Google'ın rıza formu) → rıza reklama izin veriyorsa MobileAds.Initialize.
    //    Rıza vermeyen ya da form açılamayan oyuncu reklamsız oynar; hiçbir şey kilitlenmez.
    //  - Şerit: 320×50 standart şerit, menüdeki şerit yerinin ortasına native olarak oturur (UiKok her kare yeri verir).
    //    Maçta, perde altında ve alt sayfa açıkken gizli. Yüklenmezse menüde yer açılmaz (2026-11-08, UiKok.ReklamSeritYeri).
    //  - Ödüllü: maç başında yüklenir, maç sonu kartı OdulluHazir'a bakar. Gösterilirken oyun sesi durur (iOS'ta eklenti Unity'yi
    //    duraklatır; Android'de AudioListener). Ödül yalnız SDK "ödül kazanıldı" deyince; yarıda kapanırsa yok.
    //  - Kimlikler: iOS 2026-11-11'den beri yasin'in AdMob hesabı (mağaza 1.0; birimler "Menu banner" ve "Match end reward").
    //    Android hattı yok, orada Google'ın TEST kimlikleri kalır; Android yayını gelince AdMob'da ayrı Android uygulaması açılır.
    //    TestFlight build'leri de gerçek reklam gösterir: geliştirici ve testçi kendi reklamına dokunmaz (geçersiz trafik).
    //  - Eklenti yalnız iOS/Android oyuncusunda çağrılır: Editor'de ve CI'ın Linux oyuncusunda (ekran turu) SDK yok, yer
    //    tutucu görünür; böylece ekran karesi reklamın içeriğine göre değişmez.
    public static class ReklamSdk
    {
#if UNITY_ANDROID
        const string SERIT_ID = "ca-app-pub-3940256099942544/6300978111", ODULLU_ID = "ca-app-pub-3940256099942544/5224354917", OTO_ID = "ca-app-pub-3940256099942544/5354046379";
        public const bool TEST_KIMLIK = true;
#else
        const string SERIT_ID = "ca-app-pub-6645967875947629/1662942089", ODULLU_ID = "ca-app-pub-6645967875947629/2951973024";
        // 2026-11-27 final/online maç sonu otomatik ödüllü reklam (rewarded interstitial): yasin'in AdMob birimi "Final reward".
        // 2026-12-14: kendiliğinden açılan video kalktı (Core/OdulluReklam notu); birim kimliği dokunulmadan duruyor, kod onu artık yüklemiyor.
        const string OTO_ID = "ca-app-pub-6645967875947629/1477358806";
        public const bool TEST_KIMLIK = false;
#endif
        const float SERIT_W = 320, SERIT_H = 50;

        static bool basladi, hazir;
        public static bool SeritYuklu { get; private set; }
        public static bool Hazir { get { return hazir; } }

        // Menü her karede çağırır (UiKok); bir kez çalışır. 2026-11-08 (inceleme turu): rıza formu ve iOS izin penceresi
        // oyuncu ilk maçını bitirmeden açılmaz. Önceden ilk açılışta, perde kalkarken, tek topa vurmadan "reklam ortaklarımız…"
        // diyaloğu geliyordu: yeni kurulan arcade oyunu en sık o anda silinir, izin de değer görülmeden reddedilir (ödüllü
        // reklam doluluğu düşer). Badminton League / Tennis Clash da ilk maçı rızasız oynatıp ilk menü dönüşünde sorar.
        // UMP şartı "reklam isteğinden önce rıza"dır; o ana kadar SDK hiç başlamadığı için istek de yok, menüde yer de yok.
        // Koşul: antrenman bitti VE en az bir maç (galibiyet ya da bu sürümden beri sayılan maç). Yarıda bırakan ikinci
        // açılışta da antrenmana döner; rıza yine maçtan sonra gelir. Yeni anahtar yok.
        public static bool IlkMacBitti { get { return Ayar.antrenman && (Ayar.wins > 0 || (Ayar.ilerleme != null && Ayar.ilerleme.Mac > 0)); } }
        // 2026-12-14 (yasin: "Bu ekidklerim hepsini düzeltelim"; profil değerlendirmesi B3, UiKok.sekmeBekle notu): ilk maçtan
        // dönüşte rıza formu, "Oyuncunu seç" ve yeni açılan sekmelerle aynı anda geliyordu. Form artık İKİNCİ maç bittikten sonraki
        // menü dönüşünde (oyuncu menüyü bir kez sakin görmüş, hareket seçimini yapmış olur). SDK formdan önce başlamadığı için
        // ilk iki maçta reklam isteği de yok; reklam yerleri ve kuralları değişmedi. Devirle gelen (≥ 2 galibiyet) hemen görür.
        public static bool RizaZamani { get { return Ayar.antrenman && (Ayar.wins >= 2 || (Ayar.ilerleme != null && Ayar.ilerleme.Mac >= 2)); } }
        public static void Baslat()
        {
            if (basladi || !RizaZamani) return; basladi = true;   // 2026-11-08: Reklamsız da başlar; ödüllü reklam isteyene açık kalır, şeridi UiKok istemez
            Olcum.Huni("riza_formu");
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            try
            {
                ConsentInformation.Update(new ConsentRequestParameters(), hata =>
                {
                    if (hata != null) Debug.LogWarning("Reklam rızası güncellenemedi: " + hata.Message);
                    ConsentForm.LoadAndShowConsentFormIfRequired(f =>
                    {
                        if (f != null) Debug.LogWarning("Reklam rıza formu: " + f.Message);
                        OlcumUnity.UmpDurumu(UmpDurum());   // ölçüm izni de formun yanıtına bağlı (Game/OlcumUnity)
                        if (ConsentInformation.CanRequestAds()) Ilklendir();
                    });
                });
                if (ConsentInformation.CanRequestAds()) Ilklendir();   // önceki oturumda verilmiş rıza: beklemeden
            }
            catch (Exception e) { Debug.LogWarning("Reklam başlatılamadı: " + e.Message); }
#endif
        }

        // Ölçüm için açılışta bölge sorusu (2026-12-14, Game/OlcumUnity): UMP bilgisi güncellenir, FORM AÇILMAZ ve reklam isteği
        // yapılmaz (form hâlâ ikinci maçtan sonra, Baslat). Sonuç: 1 rıza gerekmez, 2 rıza alındı, 0 bilinmiyor/gerekli ama yok.
        public static void RizaBolgesi(Action<int> sonuc)
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            try
            {
                ConsentInformation.Update(new ConsentRequestParameters(), hata =>
                {
                    if (hata != null) { Debug.LogWarning("Rıza bölgesi okunamadı: " + hata.Message); sonuc(0); return; }
                    sonuc(UmpDurum());
                });
            }
            catch (Exception e) { Debug.LogWarning("Rıza bölgesi okunamadı: " + e.Message); sonuc(0); }
#else
            sonuc(1);
#endif
        }

#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
        static int UmpDurum()
        {
            try { var d = ConsentInformation.ConsentStatus; return d == ConsentStatus.NotRequired ? 1 : d == ConsentStatus.Obtained ? 2 : 0; }
            catch { return 0; }
        }
        static BannerView serit; static bool seritAcik; static int sonX = int.MinValue, sonY = int.MinValue;
        static Rect sonPx; static int sonSw, sonSh;
        static RewardedAd odullu; static bool odulluYukleniyor; static float odulluSonDeneme = -999;

        static void Ilklendir()
        {
            if (hazir) return; hazir = true;
            MobileAds.RaiseAdEventsOnUnityMainThread = true;
            MobileAds.SetiOSAppPauseOnBackground(true);   // tam ekran reklam sürerken oyun ve ses durur
            // Yaş derecesi 4+ (store_listing/yas_derecesi.md): reklam içeriği de genel izleyici (G) sınırında kalır.
            MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.G });
            MobileAds.Initialize(durum => { OdulluHazirla(); });
        }
#endif

        // Şerit yeri ekran pikselinde (sol üst köken) ya da null = gizle. UiKok her kare çağırır; değişmeyince iş yapmaz.
        public static void Serit(Rect? px)
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            if (!hazir) return;
            if (px == null) { if (serit != null && seritAcik) { serit.Hide(); seritAcik = false; } return; }
            // 2026-12-04 inceleme (fikir 17:09 #5, pil): Oyna boştayken her kare yerel köprü (GetDeviceScale) + güvenli alan okunuyordu.
            // Yer ve ekran boyu (Kalite basamağı çözünürlüğü değiştirir) aynıysa ve şerit açıksa hesap yok; gizleme yolu yukarıda aynı.
            if (serit != null && seritAcik && px.Value == sonPx && Screen.width == sonSw && Screen.height == sonSh) return;
            sonPx = px.Value; sonSw = Screen.width; sonSh = Screen.height;
            float olc = MobileAds.Utils.GetDeviceScale(); if (olc <= 0) olc = 1;
            // 2026-11-07 (yasin cihaz karesi: şerit kartların üstünde, sola yaslı): Kalite basamağı çözünürlüğü %85 / %70'e indiriyor
            // (Screen.SetResolution); Screen pikseli artık yerel piksel değil. Nokta = Screen pikseli / (ölçek × Screen/yerel genişlik).
            int sysW = Display.main.systemWidth; if (sysW > 0 && Screen.width > 0) olc *= (float)Screen.width / sysW;
            var r = px.Value;
            float kx = r.x + (r.width - SERIT_W * olc) / 2, ky = r.y + (r.height - SERIT_H * olc) / 2;
#if UNITY_IOS
            // 2026-11-07 (yasin TF 100 karesi: şerit ortalandı ama sekme düğmelerinin üstüne biniyor): eklentinin iOS tarafı
            // (GADUPluginUtil positionView:customPosition:) özel konumu ekranın değil GÜVENLİ ALANIN sol üstüne ekliyor; çentikli
            // telefonda şerit üst pay kadar (≈50–60 nokta) aşağı kayıyordu. Yer ekran pikselinde geldiği için payı burada düşüyoruz.
            var sa = Screen.safeArea; kx -= sa.xMin; ky -= Mathf.Max(0, Screen.height - sa.yMax);
#endif
            int x = Mathf.RoundToInt(kx / olc), y = Mathf.RoundToInt(ky / olc);
            if (serit == null)
            {
                serit = new BannerView(SERIT_ID, AdSize.Banner, x, y); sonX = x; sonY = y; seritAcik = true;
                serit.OnBannerAdLoaded += () => { if (!SeritYuklu) Olcum.Reklam(Olcum.Y_SERIT, Olcum.R_YUKLENDI); SeritYuklu = true; };
                serit.OnBannerAdLoadFailed += h => { SeritYuklu = false; Olcum.Reklam(Olcum.Y_SERIT, Olcum.R_YUKLENEMEDI, "kod", h.GetCode()); Debug.LogWarning("Reklam şeridi yüklenemedi: " + h.GetMessage()); };
                serit.OnAdImpressionRecorded += () => Olcum.Reklam(Olcum.Y_SERIT, Olcum.R_ACILDI);
                serit.OnAdClicked += () => Olcum.Reklam(Olcum.Y_SERIT, Olcum.R_DOKUNULDU);
                serit.OnAdPaid += v => Olcum.Reklam(Olcum.Y_SERIT, Olcum.R_GELIR, "deger", v.Value / 1e6, "para", v.CurrencyCode);
                serit.LoadAd(new AdRequest());
                return;
            }
            if (x != sonX || y != sonY) { serit.SetPosition(x, y); sonX = x; sonY = y; }
            if (!seritAcik) { serit.Show(); seritAcik = true; }
#endif
        }

        public static bool OdulluHazir
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            get { return odullu != null && odullu.CanShowAd(); }
#else
            // 2026-12-24: CI'da AdMob yok; reklam yerleri turu (EkranTuruReklamYer.cs) "yüklü" hâlini ReklamZorla ile çizer. Cihazda bu dal yok.
            get { return EkranTuru.Acik && (EkranTuru.ReklamZorla || EkranTuru.ReklamHazirTest); }
#endif
        }

        // Maç başında (GameRoot): yüklü değilse yükle. Başarısız yüklemeden sonra 60 sn beklenir (ağsız oyuncuyu yormaz).
        public static void OdulluHazirla()
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            if (!hazir || odulluYukleniyor || OdulluHazir || Time.realtimeSinceStartup - odulluSonDeneme < 60) return;
            odulluYukleniyor = true; odulluSonDeneme = Time.realtimeSinceStartup;
            RewardedAd.Load(ODULLU_ID, new AdRequest(), (ad, hata) =>
            {
                odulluYukleniyor = false;
                if (hata != null || ad == null) { Olcum.Reklam("odullu", Olcum.R_YUKLENEMEDI, "kod", hata != null ? hata.GetCode() : -1); Debug.LogWarning("Ödüllü reklam yüklenemedi: " + (hata != null ? hata.GetMessage() : "boş")); return; }
                odullu = ad; odulluSonDeneme = -999; Olcum.Reklam("odullu", Olcum.R_YUKLENDI);
            });
#endif
        }

        // bitti(true) yalnız SDK ödül kazanıldı dediyse; kapanınca bir kez çağrılır. yer: ölçüm için reklam yeri (Core/Olcum.Y_*);
        // aşamalar burada yazılır (açıldı, dokunuldu, tamamlandı / yarıda kapandı / açılamadı, gelir), çağıran yalnız dokunuşu yazar.
        public static void OdulluGoster(Action<bool> bitti, string yer = "yok")
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            if (!OdulluHazir) { Olcum.Reklam(yer, Olcum.R_ACILAMADI, "neden", hazir ? "yuklu_degil" : "sdk_baslamadi"); bitti(false); return; }
            var ad = odullu; odullu = null; bool kazandi = false, kapandi = false, acildi = false;
            Action kapat = () =>
            {
                if (kapandi) return; kapandi = true; AudioListener.pause = false;
                if (acildi) { Olcum.Reklam(yer, kazandi ? Olcum.R_TAMAMLANDI : Olcum.R_YARIDA); if (kazandi) Olcum.Huni("ilk_reklam_izlendi", "yer", yer); }
                ad.Destroy(); odulluSonDeneme = -999; OdulluHazirla(); bitti(kazandi);
            };
            ad.OnAdFullScreenContentOpened += () => { acildi = true; Olcum.Reklam(yer, Olcum.R_ACILDI); };
            ad.OnAdClicked += () => Olcum.Reklam(yer, Olcum.R_DOKUNULDU, "reklama", 1);
            ad.OnAdPaid += v => Olcum.Reklam(yer, Olcum.R_GELIR, "deger", v.Value / 1e6, "para", v.CurrencyCode);
            ad.OnAdFullScreenContentClosed += () => kapat();
            ad.OnAdFullScreenContentFailed += h => { Debug.LogWarning("Ödüllü reklam açılamadı: " + h.GetMessage()); Olcum.Reklam(yer, Olcum.R_ACILAMADI, "kod", h.GetCode()); kazandi = false; acildi = false; kapat(); };
            AudioListener.pause = true;
            ad.Show(odul => kazandi = true);
#else
            Olcum.Reklam(yer, Olcum.R_ACILAMADI, "neden", "sdk_yok");
            bitti(false);
#endif
        }

        // ---- gizlilik seçenekleri (2026-12-14, reklam paketi 5. madde) ----
        // AB/BK'de rıza veren oyuncu kararını değiştirebilmeli (UMP şartı). Ayarlar'daki satır yalnız UMP "gerekli" derse görünür.
        public static bool GizlilikGerekli
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            get { try { return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required; } catch { return false; } }
#else
            get { return false; }
#endif
        }
        public static void GizlilikAc()
        {
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            try
            {
                ConsentForm.ShowPrivacyOptionsForm(hata =>
                {
                    if (hata != null) Debug.LogWarning("Gizlilik seçenekleri açılamadı: " + hata.Message);
                    OlcumUnity.UmpDurumu(UmpDurum());
                    if (ConsentInformation.CanRequestAds()) Ilklendir();
                });
            }
            catch (Exception e) { Debug.LogWarning("Gizlilik seçenekleri açılamadı: " + e.Message); }
#endif
        }
    }
}
