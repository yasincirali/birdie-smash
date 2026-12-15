// Birdie Smash yerel bildirim köprüsü (iOS, 2026-12-14). C# tarafı Game/Bildirim.cs; kural orada.
// Tek bildirim kimliği ("gunun_maci"): yeni planlama eskisinin yerine geçer, kuyrukta hiçbir zaman birden fazla bekleyen yok.
// Sunucu ya da uzak bildirim (APNs) yok: UNUserNotificationCenter yerel isteği, izin yalnız uyarı + ses (rozet sayısı yok).
// Durum: -1 henüz okunmadı, 0 sorulmadı, 1 reddedildi, 2 izin var (geçici/kısa süreli izin de 2). İzin ve ayar okuması
// eşzamansızdır; C# her açılışta DurumSor çağırır, sonucu sonraki karelerde Durum'dan okur.
// ARC açık ya da kapalı derlenir: bloklar yalnız sayı ve geçici nesne yakalar.
#import <Foundation/Foundation.h>
#import <UserNotifications/UserNotifications.h>

static volatile int bsBildirimDurum = -1;
static NSString *const bsBildirimKimlik = @"gunun_maci";

static int bsDurumCevir(UNAuthorizationStatus s)
{
    if (s == UNAuthorizationStatusNotDetermined) return 0;
    if (s == UNAuthorizationStatusDenied) return 1;
    return 2;
}

extern "C" void BirdieBildirimDurumSor(void)
{
    [[UNUserNotificationCenter currentNotificationCenter] getNotificationSettingsWithCompletionHandler:^(UNNotificationSettings *ayar) {
        bsBildirimDurum = bsDurumCevir(ayar.authorizationStatus);
    }];
}

extern "C" int BirdieBildirimDurum(void) { return bsBildirimDurum; }

extern "C" void BirdieBildirimIzin(void)
{
    [[UNUserNotificationCenter currentNotificationCenter] requestAuthorizationWithOptions:(UNAuthorizationOptionAlert | UNAuthorizationOptionSound)
        completionHandler:^(BOOL izin, NSError *hata) { bsBildirimDurum = izin ? 2 : 1; }];
}

extern "C" void BirdieBildirimIptal(void)
{
    UNUserNotificationCenter *m = [UNUserNotificationCenter currentNotificationCenter];
    [m removePendingNotificationRequestsWithIdentifiers:@[bsBildirimKimlik]];
    [m removeDeliveredNotificationsWithIdentifiers:@[bsBildirimKimlik]];
}

// saniye: şimdiden kaç saniye sonra (C# yerel saatle hesaplar). Aynı kimlikle eklenen istek eskisinin yerine geçer.
extern "C" void BirdieBildirimPlanla(const char *baslik, const char *metin, int saniye)
{
    if (metin == NULL || saniye < 60) return;
    UNMutableNotificationContent *ic = [[UNMutableNotificationContent alloc] init];
    if (baslik != NULL) ic.title = [NSString stringWithUTF8String:baslik];
    ic.body = [NSString stringWithUTF8String:metin];
    ic.sound = [UNNotificationSound defaultSound];
    UNTimeIntervalNotificationTrigger *tetik = [UNTimeIntervalNotificationTrigger triggerWithTimeInterval:(NSTimeInterval)saniye repeats:NO];
    UNNotificationRequest *istek = [UNNotificationRequest requestWithIdentifier:bsBildirimKimlik content:ic trigger:tetik];
    [[UNUserNotificationCenter currentNotificationCenter] addNotificationRequest:istek withCompletionHandler:nil];
}
