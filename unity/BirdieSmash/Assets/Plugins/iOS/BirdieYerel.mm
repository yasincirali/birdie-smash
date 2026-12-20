// Birdie Smash yerel köprüsü (iOS). Unity'de karşılığı olmayan üç sistem hizmeti; C# tarafı Game/Yerel.cs.
//   1) Titreşim deseni: HTML oyunu deseni ([ms, bekleme, ms, ...]) Flutter kabuğuna gönderiyordu, kabuk
//      (lib/main.dart _haptic) her darbeyi süresine göre UIImpactFeedbackGenerator'a çeviriyordu: ≥40 ms heavy,
//      ≥22 medium, ≥12 light, altı selection; tek indisler bekleme. Burada aynı çeviri, aynı eşikler: oyuncu HTML
//      sürümündeki dokuyu (vuruş türü, tel gerginliği, sıyırma, slice) aynen hisseder. Core Haptics gerekmedi.
//   2) Dynamic Type: sistemin tercih edilen yazı boyutu (UIContentSizeCategory) gövde metni oranı olarak (L = 1).
//   3) Hareketi azalt: UIAccessibilityIsReduceMotionEnabled (HTML prefers-reduced-motion karşılığı).
//   4) Başka uygulamanın sesi (2026-10-30, menü müziği): AVAudioSession secondaryAudioShouldBeSilencedHint. Unity oturumu
//      Ambient kategoride (PlayerSettings.muteOtherAudioSources = false, CiBuild) açtığı için oyuncunun müziği susmaz;
//      ipucu "evet" derse menü müziği hiç başlamaz.
// ARC açık ya da kapalı derlenir: üreteçler bir kez ayrılır ve hiç bırakılmaz, bloklar yalnız sayı yakalar.
#import <UIKit/UIKit.h>
#import <AVFoundation/AVFoundation.h>
#include <string.h>

static UIImpactFeedbackGenerator *bsAgir = nil, *bsOrta = nil, *bsHafif = nil;
static UISelectionFeedbackGenerator *bsSecim = nil;

static void bsIsit(void)
{
    // Stüdyo incelemesi (2026-11-05, teknik sanat 6): prepare Taptic motorunu birkaç saniye hazır tutar; hazır değilken ilk
    // darbe bir kare (~16–30 ms) geç gelebiliyordu. Ralli vuruşları birkaç saniye arayla geldiği için her darbeden sonra yeniden.
    [bsAgir prepare]; [bsOrta prepare]; [bsHafif prepare]; [bsSecim prepare];
}

static void bsHazirla(void)
{
    if (bsAgir != nil) return;
    bsAgir = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleHeavy];
    bsOrta = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
    bsHafif = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
    bsSecim = [[UISelectionFeedbackGenerator alloc] init];
    bsIsit();
}

static void bsDarbe(int ms)
{
    if (ms <= 0) return;
    bsHazirla();
    // 2026-11-11 inceleme (fikir 19:05 #4): süre dört üretece eşleniyor, şiddet hep tamdı; Sfx.Desen'in tel gerginliği (±%8) ve
    // perfect ×1,15 farkı çoğu vuruşta aynı basamakta kalıp elde kayboluyordu. Basamak içinde şiddet süreyle artar (basamağın
    // tepesi eskisi gibi tam), 22 lb ile 30 lb raket elde de ayrışır. Core Haptics yok (7 Kas kararı); tek UIKit çağrısı.
    UIImpactFeedbackGenerator *g = nil; double k = 1.0;
    if (ms >= 40) { g = bsAgir; k = 0.7 + 0.3 * MIN(1.0, (ms - 40) / 30.0); }
    else if (ms >= 22) { g = bsOrta; k = 0.6 + 0.4 * MIN(1.0, (ms - 22) / 18.0); }
    else if (ms >= 12) { g = bsHafif; k = 0.6 + 0.4 * MIN(1.0, (ms - 12) / 10.0); }
    if (g == nil) [bsSecim selectionChanged];
    else if (@available(iOS 13.0, *)) [g impactOccurredWithIntensity:k];
    else [g impactOccurred];
    bsIsit();
}

extern "C" void BirdieTitresim(const int *desen, int n)
{
    if (desen == NULL || n <= 0) return;
    if (n > 32) n = 32;
    double t = 0;
    for (int i = 0; i < n; i++)
    {
        int ms = desen[i];
        if (i % 2 == 1) { if (ms > 0) t += ms / 1000.0; continue; }
        if (ms <= 0) continue;
        if (t <= 0) { bsDarbe(ms); continue; }
        dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)(t * NSEC_PER_SEC)), dispatch_get_main_queue(), ^{ bsDarbe(ms); });
    }
}

// Gövde metni boyu / 17 pt (Apple HIG Dynamic Type tablosu: xS 14 … xxxL 23, erişilebilirlik 28 … 53).
extern "C" float BirdieYaziOlcek(void)
{
    NSString *c = [UIApplication sharedApplication].preferredContentSizeCategory;
    if (c == nil) return 1;
    if ([c isEqualToString:UIContentSizeCategoryExtraSmall]) return 14 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategorySmall]) return 15 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryMedium]) return 16 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryLarge]) return 1;
    if ([c isEqualToString:UIContentSizeCategoryExtraLarge]) return 19 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryExtraExtraLarge]) return 21 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryExtraExtraExtraLarge]) return 23 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryAccessibilityMedium]) return 28 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryAccessibilityLarge]) return 33 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryAccessibilityExtraLarge]) return 40 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryAccessibilityExtraExtraLarge]) return 47 / 17.0f;
    if ([c isEqualToString:UIContentSizeCategoryAccessibilityExtraExtraExtraLarge]) return 53 / 17.0f;
    return 1;
}

extern "C" int BirdieHareketAzalt(void)
{
    return UIAccessibilityIsReduceMotionEnabled() ? 1 : 0;
}

// Düşük güç modu (2026-10-26, ProMotion 120 Hz önerisi): açıkken maç 60 Hz'de kalır (pil isteği kullanıcının).
extern "C" int BirdieDusukGuc(void)
{
    return [[NSProcessInfo processInfo] isLowPowerModeEnabled] ? 1 : 0;
}

// Isıl durum (2026-11-11 inceleme, fikir 21:05 #3): 0 normal, 1 ılık, 2 sıcak (serious), 3 kritik. Kalite aynı 5 sn'lik
// okumada sıcakta 120 Hz'i ve bir kalite basamağını bırakır; iOS'un kendisi kısıp kare atlatmasından önce oyun yavaşlar.
extern "C" int BirdieIsil(void)
{
    return (int)[[NSProcessInfo processInfo] thermalState];
}

// Paylaş (stüdyo incelemesi 2026-11-05, oyun tasarımı 4 "meydan okuma"): Günün maçı herkese aynı; sonuç iki satır metin
// olarak sistem paylaş sayfasıyla gider. Sunucu, hesap, takip yok; metni oyuncu görür ve kendisi gönderir. iPad'de sayfa
// ekranın alt ortasından açılır (popover kaynağı zorunlu).
extern "C" void BirdiePaylas(const char *metin)
{
    if (metin == NULL) return;
    NSString *s = [NSString stringWithUTF8String:metin];
    dispatch_async(dispatch_get_main_queue(), ^{
        UIViewController *kok = nil;
        for (UIScene *sc in [UIApplication sharedApplication].connectedScenes)
            if ([sc isKindOfClass:[UIWindowScene class]]) for (UIWindow *w in ((UIWindowScene *)sc).windows) if (w.isKeyWindow) kok = w.rootViewController;
        if (kok == nil) return;
        while (kok.presentedViewController != nil) kok = kok.presentedViewController;
        UIActivityViewController *av = [[UIActivityViewController alloc] initWithActivityItems:@[s] applicationActivities:nil];
        if (av.popoverPresentationController != nil)
        {
            av.popoverPresentationController.sourceView = kok.view;
            av.popoverPresentationController.sourceRect = CGRectMake(kok.view.bounds.size.width / 2, kok.view.bounds.size.height - 80, 1, 1);
        }
        [kok presentViewController:av animated:YES completion:nil];
    });
}

// Görsel sonuç kartı (2026-12-20, Game/SonucKarti): PNG dosyası + yazı. Resim yüklenemezse yalnız yazı paylaşılır (eski davranış).
extern "C" void BirdiePaylasGorsel(const char *yol, const char *metin)
{
    NSString *p = yol != NULL ? [NSString stringWithUTF8String:yol] : nil;
    NSString *s = metin != NULL ? [NSString stringWithUTF8String:metin] : nil;
    dispatch_async(dispatch_get_main_queue(), ^{
        UIImage *img = p != nil ? [UIImage imageWithContentsOfFile:p] : nil;
        NSMutableArray *ogeler = [NSMutableArray array];
        if (img != nil) [ogeler addObject:img];
        if (s != nil && s.length > 0) [ogeler addObject:s];
        if (ogeler.count == 0) return;
        UIViewController *kok = nil;
        for (UIScene *sc in [UIApplication sharedApplication].connectedScenes)
            if ([sc isKindOfClass:[UIWindowScene class]]) for (UIWindow *w in ((UIWindowScene *)sc).windows) if (w.isKeyWindow) kok = w.rootViewController;
        if (kok == nil) return;
        while (kok.presentedViewController != nil) kok = kok.presentedViewController;
        UIActivityViewController *av = [[UIActivityViewController alloc] initWithActivityItems:ogeler applicationActivities:nil];
        if (av.popoverPresentationController != nil)
        {
            av.popoverPresentationController.sourceView = kok.view;
            av.popoverPresentationController.sourceRect = CGRectMake(kok.view.bounds.size.width / 2, kok.view.bounds.size.height - 80, 1, 1);
        }
        [kok presentViewController:av animated:YES completion:nil];
    });
}

// Uygulama dili (2026-12-13 çok dil): Bundle'ın tercih ettiği yerelleştirme. preferredLocalizations, CFBundleLocalizations ile
// kullanıcının dil sırasını eşleştirir (iOS Ayarlar › Birdie Smash › Dil seçimi dahil). Unity dönen char*'ı free() ile bırakır:
// strdup zorunlu.
extern "C" char *BirdieTercihDil(void)
{
    NSString *d = [[[NSBundle mainBundle] preferredLocalizations] firstObject];
    if (d == nil) d = [[NSLocale preferredLanguages] firstObject];
    const char *c = d != nil ? [d UTF8String] : "";
    return strdup(c != NULL ? c : "");
}

extern "C" int BirdieDigerSesCaliyor(void)
{
    return [[AVAudioSession sharedInstance] secondaryAudioShouldBeSilencedHint] ? 1 : 0;
}
