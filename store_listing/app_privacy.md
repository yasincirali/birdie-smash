# App Store Connect › App Privacy cevapları — Birdie Smash

> **2026-11-07: AdMob bağlandı (Game/ReklamSdk.cs).** Aşağıdaki "Data Not Collected" reklamsız sürüm içindir. Reklamlı
> 1.0 için cevap **Yes, we collect data**: Identifiers › Device ID (yalnız ATT izni verilirse IDFA), Usage Data › Advertising
> Data + Product Interaction, Diagnostics › Performance/Crash (Google SDK); hepsi amaç **Third-Party Advertising**,
> kimliğe bağlı değil (Not Linked to You); Device ID ve Advertising Data için "Used to Track You" = Yes (ATT izniyle).
> Kaynak: Google'ın "AdMob App Store data disclosure" sayfası; SDK sürümü değişince yeniden bakılır.

> **2026-11-29: çevrim içi maç (1.0 gönderimi, ASC'de bu satırlar EKLENİR).** Unity Gaming Services (`Game/Ugs*.cs`):
> anonim giriş (Authentication), Relay (maç verisi anlık geçer, saklanmaz → bildirilmez), Lobby (dereceli bekleme odası,
> arama bitince silinir → bildirilmez), Leaderboards (kupa puanı + anonim oyuncu kimliği, kalıcı). Ek cevaplar:
> - **Identifiers › User ID**: amaç **App Functionality**, Linked to You **Yes** (anonim UGS hesabına bağlı; temkinli cevap), Tracking **No**.
> - **User Content › Gameplay Content** (sıralamadaki kupa puanı): **App Functionality**, Linked **Yes**, Tracking **No**.
> - Oyuncunun yazdığı ad gönderilmez (`UgsSira.AD_ACIK = false`) → Name/Other User Content toplanmaz. Ad açılırsa Other User
>   Content eklenir ve App Store 1.2 süzgeç + bildir/engelle ister.
> - Game Center arkadaş listesi yalnız cihazda gösterilir, arkadaş maçı verisi Apple'dan geçer → Apple'ın verisi, bildirilmez.
> Gizlilik politikası sürüm 3 (murphysoft `legal/birdie-smash/`) bu satırlarla aynı.

Tarih: 2026-10-24 · Kod: `main` @ 9e781a2 · Sonuç (reklamsız sürüm): **Data Not Collected**. 2026-11-08: reklamlı 1.0 için satırlar aşağıda güncellendi (Unity oyunu, AdMob, uygulama içi satın alma, iCloud); 1.0 cevabı **Yes, we collect data** (üstteki not).

## Sorulacak ilk soru

**"Do you or your third-party partners collect data from this app?"** → **No, we do not collect data from this app.**

Apple'ın tanımı: "collect" = veriyi cihazdan çıkarıp senin ya da ortaklarının, isteği o anda karşılamaktan daha uzun süre okuyabileceği biçimde saklaması. Yalnız cihazda işlenen veri "collected" sayılmaz. Apple'ın kendi topladığı veriyi (Game Center, App Store istatistikleri, Apple'ın çökme raporları) geliştirici bildirmez ("You are not responsible for disclosing data collected by Apple").

## Neden "No" (doğrulama, 2026-10-24)

- **Oyun** (`assets/game/index.html`): içinde tek bir `http://` / `https://` adresi yok. `fetch(` çağrıları yalnız dosyaya gömülü `data:image/...;base64` sprite'larını açıyor (oyuncu, rakip, hakem, ekipman görselleri). `XMLHttpRequest`, `WebSocket`, `sendBeacon`, çerez, analitik yok (`gtag` eşleşmeleri base64 verisinin içindeki rastgele harfler).
- **Kayıt**: yalnız `localStorage`, anahtarlar `tuytop_v2`, `tuytop_ekonomi`, `tuytop_gear`, `tuytop_basarim`, `tuytop_antrenman`, `tuytop_mod`, `tuytop_saha`, `tuytop_len`, `tuytop_raket_gor`. Cihazdan çıkmaz.
- **Oyun** (Unity, `unity/BirdieSmash`; 2026-10-25'ten beri Flutter kabuğu yerine): kendi kodumuz ağ isteği atmaz, analitik/çökme raporu paketi yok. Ağa çıkan üç parça: Google Mobile Ads SDK (`Game/ReklamSdk.cs`), StoreKit üzerinden satın alma (`Game/Magaza.cs`), iCloud anahtar-değer kaydı (`Game/Bulut.cs`, oyuncunun kendi iCloud'u, bize gelmez).
- **Game Center**: oyun yalnız başarım kimliklerini (`bs_kariyer_1` vb.) Apple'ın hizmetine gönderir; oyuncu kimliğini okumaz/saklamaz, geliştiriciye ulaşan bir şey yok. Apple'ın topladığı veri → bildirilmez.
- **İzinler**: Info.plist'te hiçbir `NS...UsageDescription` yok (kamera, mikrofon, konum, rehber, fotoğraf istenmiyor). Bildirim yok.
- **Reklam / izleme**: 1.0'da Google AdMob (menü şeridi + ödüllü reklam). IDFA yalnız App Tracking Transparency izni verilirse Google'a gider; izin yoksa kişiselleştirilmemiş reklam. Veri Google'a gider, bize gelmez; App Privacy'de "Third-Party Advertising" amaçlı bildirilir.
  "Used to Track = Yes" ancak ATT penceresi gerçekten çıkıyorsa doğru: AdMob "IDFA açıklaması" mesajı yayında olmalı (YAPMAN_GEREKENLER AdMob 2. adım, 2026-11-10).
- **Satın alma**: StoreKit ile "Reklamsız" ve Tüy paketleri. Ödeme ve satın alma geçmişi Apple'da; kendi sunucumuz yok, makbuz yalnız cihazda doğrulanır → bizim için "toplanmaz".

## Veri türü başına gerekçe

| Veri türü (ASC adı) | Cevap | Neden |
|---|---|---|
| Contact Info (Name, Email, Phone, Physical Address, Other) | Toplanmaz | Hesap ya da form yok; hiçbir metin girişi yok. |
| Health & Fitness | Toplanmaz | HealthKit yok; "nefes" yalnız oyun içi değer. |
| Financial Info (Payment, Credit, Other) | Toplanmaz | Ödeme Apple'da (StoreKit); kart bilgisi bize gelmez. |
| Location (Precise, Coarse) | Toplanmaz | Konum izni ve API'si yok. |
| Sensitive Info | Toplanmaz | — |
| Contacts | Toplanmaz | Rehber izni yok. |
| User Content (Emails/Texts, Photos/Videos, Audio, Gameplay Content, Customer Support, Other) | Toplanmaz | Gameplay Content (skor, ilerleme, ekipman) yalnız cihazda `localStorage`'da. Başarım durumu Apple'ın Game Center'ına gider → Apple'ın verisi, bildirilmez. Mikrofon yok. |
| Browsing History | Toplanmaz | WebView yalnız yerel dosyayı açar; dış sayfa yok. |
| Search History | Toplanmaz | Arama yok. |
| Identifiers (User ID, Device ID) | **1.0: Device ID toplanır** (Third-Party Advertising, Not Linked, Used to Track = Yes) | Kendi kullanıcı kimliğimiz yok; Game Center kimliği okunmuyor. IDFA yalnız ATT izniyle Google Mobile Ads SDK'ya gider. Reklamsız sürümde: toplanmaz. |
| Purchases (Purchase History) | Toplanmaz | Satın alma StoreKit ile Apple'da; geçmiş bize ya da üçüncü tarafa gitmez. |
| Usage Data (Product Interaction, Advertising Data, Other) | **1.0: Advertising Data + Product Interaction toplanır** (Third-Party Advertising, Not Linked; Advertising Data Used to Track = Yes) | Kendi analitiğimiz yok; Google Mobile Ads SDK reklam gösterimi/tıklaması toplar. |
| Diagnostics (Crash, Performance, Other) | **1.0: Performance + Crash toplanır** (Third-Party Advertising, Not Linked) | Kendi çökme raporumuz yok; Google SDK kendi tanılama verisini toplar. Apple'ın çökme raporları Apple'ın verisi, bildirilmez. |
| Surroundings (Environment Scanning) | Toplanmaz | Kamera/AR yok. |
| Body (Hands, Head) | Toplanmaz | Kamera/AR yok. |
| Other Data | Toplanmaz | — |

## 2026-12-14: oyun içi ölçüm (GameAnalytics) eklendi

Kod hazır (`Core/Olcum.cs`, `Game/OlcumUnity.cs`), ama GitHub sırları `GA_GAME_KEY` ve `GA_SECRET_KEY` tanımlanana kadar derlemede
GameAnalytics paketi yok ve hiçbir olay cihazdan çıkmaz; o güne kadar yukarıdaki cevaplar geçerli. Sırlar eklenip ilk derleme
App Store'a gönderilmeden ÖNCE App Store Connect › App Privacy'de şunlar eklenir (gizlilik metni de aynı gün: tek kaynağı
murphysoft deposu, https://murphysoft.app/birdie-smash/privacy/ ve /gizlilik/; eklenecek paragraf aşağıda):

| Veri türü (ASC adı) | Amaç | Kimliğe bağlı mı | İzleme mi |
|---|---|---|---|
| Usage Data › Product Interaction (ekran, düğme, maç, reklam yeri, dükkân adımları) | Analytics | Hayır | Hayır |
| Identifiers › Device ID (GameAnalytics'in rastgele cihaz kimliği / IDFV) | Analytics | Hayır | Hayır |
| Purchases › Purchase History (paket kimliği, fiyat, para birimi) | Analytics | Hayır | Hayır |
| Diagnostics › Other Diagnostic Data (reklam yükleme/mağaza hata kodları) | Analytics | Hayır | Hayır |

- Gönderilmeyen: ad, e-posta, oyuncu kartındaki ad, Game Center kimliği, konum. IDFA'yı GameAnalytics yalnız oyuncu iOS
  izin penceresinde izin verdiyse okur; reklam satırındaki "Tracking" cevabı (AdMob) değişmez.
- Rıza: AB/BK/İsviçre'de olaylar Google rıza formu yanıtlanana kadar yalnız bellekte bekler; form ölçüme (TCF amaç 1 ve 8)
  izin vermezse silinir. Her yerde Ayarlar › "Oyun istatistiklerini paylaş" ile kapatılabilir.
- GameAnalytics Apple'ın gizlilik bildirimi listesindeki SDK'lardandır; paketin kendi `PrivacyInfo.xcprivacy` dosyası derlemeye girer.

### Adım adım (App Store Connect, yaklaşık 10 dakika)

Product Interaction ve Device ID reklam için zaten işaretli; onlara yalnız amaç eklenir. İki kutu yeni.

1. App Store Connect › Uygulamalar › Birdie Smash › sol menüde **App Privacy** › Data Types yanında **Edit**.
2. Şu iki kutuyu işaretle, **Save**: Purchases › **Purchase History**; Diagnostics › **Other Diagnostic Data**.
   (Usage Data › Product Interaction ve Identifiers › Device ID zaten işaretli, dokunma.)
3. Sayfada her satırın yanındaki düzenleme bağlantısıyla dört türü sırayla aç:
   - **Product Interaction**: amaçlara **Analytics** ekle (Third-Party Advertising kalır) › Linked to you: **No** › Tracking: **No**.
   - **Device ID**: **Analytics** ekle (Third-Party Advertising kalır) › Linked: **No** › Tracking: **Yes** olarak kalır (AdMob/ATT).
   - **Purchase History**: yalnız **Analytics** › Linked: **No** › Tracking: **No**.
   - **Other Diagnostic Data**: yalnız **Analytics** › Linked: **No** › Tracking: **No**.
4. Sağ üstte **Publish**. Değişiklik yeni sürüm göndermeden de yayınlanır; anahtarlı ilk yapı incelemeye girmeden önce yapılmış olsun.

### Gizlilik metnine eklenecek paragraf

TR: "Oyunu iyileştirmek için GameAnalytics ile anonim oyun istatistikleri toplarız: açılan ekranlar ve süreleri, basılan
düğmeler, maç sonuçları, reklam ve Tüy dükkânı adımları, satın alınan paket ve fiyatı, hata kodları. Ad, e-posta, oyuncu adı,
Game Center kimliği ya da konum gönderilmez; GameAnalytics cihazı rastgele bir kimlikle sayar. AB, BK ve İsviçre'de bu veri
yalnız rıza formunda izin verirseniz gönderilir. Ayarlar › Oyun istatistiklerini paylaş ile her zaman kapatabilirsiniz.
GameAnalytics'in gizlilik politikası: https://gameanalytics.com/privacy"

EN: "To improve the game we collect anonymous gameplay statistics with GameAnalytics: screens opened and time spent, buttons
tapped, match results, ad and feather shop steps, the pack bought and its price, and error codes. We do not send your name,
email, player name, Game Center ID or location; GameAnalytics counts devices with a random identifier. In the EU, UK and
Switzerland this data is sent only if you allow it in the consent form. You can turn it off at any time in Settings › Share
game statistics. GameAnalytics privacy policy: https://gameanalytics.com/privacy"

### GameAnalytics panelinde yapılacaklar

Hesap açıldıktan sonra yalnız oyunu eklemek yeter; kaynak para birimi (`Tuy`) ve öğe türleri (`mac`, `dukkan`, `menu`,
`diger`) derleme sırasında oyunun ayar dosyasına CI tarafından yazılır, panelde tanımlanmaz. İsteğe bağlı: veri geldikten sonra
Funnels'ta `huni:01_…` → `huni:18_ilk_satin_alma` adımlarıyla bir huni kur.

## Bu cevap ne zaman değişir

Şunlardan biri eklenirse cevap "Yes" olur ve gizlilik metni (`legal/gizlilik.md`, `legal/privacy.md`) aynı değişiklikte güncellenir:
- çökme raporu / analitik SDK'sı (ör. Firebase) → Diagnostics, Usage Data, Identifiers;
- kendi sunucumuza skor/sıralama ya da bulut kaydı (kendi sunucumuz) → Gameplay Content, User ID;
- reklam → Advertising Data, Device ID, büyük ihtimalle "Tracking";
- uygulama içi satın alma → Purchase History (StoreKit'in kendi verisi Apple'ındır; kendi sunucumuzda makbuz tutarsak bildirilir).

iCloud ile ilerleme eşitleme (kabukta `{tip: 'kayit'}` için yer ayrılmış, şu an yok) kullanıcının kendi iCloud hesabına yazılırsa Apple'ın hizmetidir; yine de o gün bu dosya ve gizlilik metni yeniden gözden geçirilir.

## Privacy Manifest notu

Unity hattı (2026-11-07): kendi iOS eklentilerimiz (`BirdieAcilis.mm`, `BirdieBulut.mm`) `NSUserDefaults`'u doğrudan kullanır (PlayerPrefs ve HTML ilerleme devri); bu Apple'ın "required reason API" listesindedir. Gerekçe `Assets/Plugins/iOS/PrivacyInfo.xcprivacy` içinde: UserDefaults CA92.1 (yalnız uygulamanın kendi verisi), takip yok, toplanan veri yok. Unity bu dosyayı derlemede kendi UnityFramework manifestiyle birleştirir. Eski WebView kabuğu notu ("oyun localStorage kullanır, kabuk UserDefaults çağırmıyor") yalnız Flutter hattı için geçerliydi. Yükleme sonrası ITMS-91053 e-postası gelirse eksik kategori buraya eklenir; App Privacy cevabı değişmez.
