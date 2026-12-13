// Maç sonu ödüllü reklam kuralı (2026-11-07). Karar kaydı: arge/yapilacaklar.md "7 Kas 14:30 incelemesi" (inceleme turu
// kuralı + geliştirme thread'inin ekonomi kararı). Bu dosya saf mantıktır (UnityEngine yok), BotMac'te sınanır; reklamı
// yükleyip gösteren Game/ReklamSdk.cs, düğmeyi çizen Hud.
//
//  - Ek ödül +%50 Tüy, yalnız Tüy: XP, yıldız ve görev değişmez. Taban maçın Tüy ödülüdür (zorluk çarpanı ve maç ekleri
//    uygulanmış hâli, kartta görünen sayı). "Katla" denmez: ödül iki katı değil (düğme "Ödüle +%50 · reklam izle").
//  - [Eski] Günde en çok 1 (yerel gün). Gerekçe tool/ekonomi_denge.py: günlük ~527 Tüy, reklam +~44 (%8); Sv 30'da kozmetik payı
//    %34 → ~%43, hedef bandı %30–45. 2× ya da günde 2 bunu ~%53'e çıkarır ("her şeyi alamaz" kararı, yasin 1 Kas).
//  - 2026-12-03 (yasin kartı, 1.0 testinde "maç sonu reklamı her zaman göstermeyelim mi"): GUNLUK 1 → 5, yani ilk 3 galibiyetten
//    sonra her uygun maçta teklif, günde en çok 5 izleme. Gelir önceliği bilerek seçildi; kozmetik payı yukarıdaki %45 bandını
//    aşabilir. Tüy kıtlığı şikâyeti gelirse ilk ayar burası (ya da Ek oranı), fiyat dosyaları değil.
//  - 2026-12-14 (profil değerlendirmesi C6): ölçüm aracı modeller/kol/bel/ayakı ve bu reklamı saymıyordu; doğru ölçüyle Sv 30
//    payı reklamsız ~%9'du. Reklamı artırmak "oyunu bozmayan reklam" hedefine ters düştüğü için fiyatlar yarıya indi ve Günün maçı
//    ödülü 100 oldu; GUNLUK ve Ek aynı. Şimdi reklamsız ~%24, günde 2 ~%34, 5 ~%50 (tool/ekonomi_denge.py).
//  - İlk 3 galibiyete kadar hiç (yeni oyuncu önce oyunu tanır), maç başına en çok 1 (düğme tek yuvada, bir kez).
//  - Kartın tek ikincil yuvası doluysa (antrenman önerisi, yükselt, Usta daveti, maçın anı…) o maç teklif yok; ana düğme
//    hiç yer değiştirmez.
//  - 3 ardışık ret (teklif görüldü, izlenmeden kart kapandı) → sonraki 3 maç teklif yok. Ret sayılır, ceza değildir.
//  - Teklif yalnız taban Tüy >= ODUL_ESIK (40) olan maçta (inceleme 10 Kas 19:49 #4): 5 sayılık kayıp 15 Tüy, izleyen +8 alıp günün
//    tek hakkını yakıyordu; ilk izleme "+8" ise oyuncu bir daha izlemez. 40 = en kısa galibiyet tabanı, yani her galibiyet ve görevli/uzun
//    kayıp uygun kalır (teselli teklifi tamamen kalkmaz). Günlük sayı (1) ve +%50 değişmez.
//  - Yarıda kapanan reklam ödül vermez, sayaç da yanmaz (yazı suçlamaz; düğme o maç bir daha çıkmaz).
//  - 2026-12-14 (yasin: "oyun deneyimini baltalamayan reklam", rapor /mnt/project-files/birdie/reklam_onerileri.md, paket 1+2+3+5
//    onaylandı): kendiliğinden açılan video (27 Kasım, GIRIS_SN geri sayımı) kalktı; reklam artık yalnız oyuncu düğmeye basınca açılır.
//    Online maç sonu: "+20 Tüy · reklam izle" teklifi, kendi sayacı günde ONLINE_GUNLUK (3), ret/sus kuralı normal maçla ortak.
//    Tur ve Usta finali: "+%100" teklifi (FinalEk), başka ikincil yuvanın ve sus'un önüne geçer, ret sayılmaz (finalde bir kez).
//    Yeni yerler: günlük hediye (HEDIYE_TUY bedava + izleyene HEDIYE_REKLAM_TUY, günde bir kez), kostüm denemesi (bir maç giy,
//    günde DENEME_GUNLUK), sezon ödülünü katlama (sezonda bir kez, Game/Derece.cs). Hepsi ilk 3 galibiyetten sonra (hediyenin
//    bedava kısmı hariç) ve hepsi ortak günlük tavana (TOPLAM_GUNLUK = 10 izleme) girer. Kayıt geriye uyumlu: eski 4 alanlı
//    "gun|bugun|ret|sus" okunur, yeni alanlar sona eklenir. Tüy miktarları ekonomi işiyle çakışabilir; ayar noktası burası.
using System;

namespace BirdieSmash.Core
{
    public static class OdulluReklam
    {
        public const string ANAHTAR = "tuytop_odullu_reklam";
        public const int ILK_GALIBIYET = 3, GUNLUK = 5, RET_SERI = 3, SUS_MAC = 3, ODUL_ESIK = 40;

        // 2026-11-27 (yasin): final ve online maç sonu kendiliğinden açılan "rewarded interstitial" eklenmişti (GIRIS_SN geri
        // sayımlı giriş). 2026-12-14 kaldırıldı (yukarıdaki not); yerine aşağıdaki isteğe bağlı teklifler.
        public const int ONLINE_TUY = 20, ONLINE_GUNLUK = 3, DENEME_GUNLUK = 2, TOPLAM_GUNLUK = 10;
        public const int HEDIYE_TUY = 30, HEDIYE_REKLAM_TUY = 40;
        public static int Ek(int tuy) { return tuy <= 0 ? 0 : (int)Math.Floor(tuy * .5 + .5); }
        public static int FinalEk(int tuy) { return tuy <= 0 ? 0 : tuy; }   // finalde +%100

        public enum Yer { Normal, Online, Final, Hediye, Deneme, Sezon }

        public class Durum
        {
            public string gun = ""; public int bugun, ret, sus;
            // 2026-12-14: online (bugünkü online izleme), toplam (bugün tüm yerler), deneme (kostüm denemesi),
            // hediye (bugün: 0 alınmadı, 1 bedava alındı, 2 reklamlı da alındı).
            public int online, toplam, deneme, hediye;
            public static Durum Oku(string s)
            {
                var d = new Durum(); if (string.IsNullOrEmpty(s)) return d;
                var p = s.Split('|'); if (p.Length < 4) return d;
                int n; d.gun = p[0]; if (int.TryParse(p[1], out n)) d.bugun = n; if (int.TryParse(p[2], out n)) d.ret = n; if (int.TryParse(p[3], out n)) d.sus = n;
                if (p.Length > 4 && int.TryParse(p[4], out n)) d.online = n;
                if (p.Length > 5 && int.TryParse(p[5], out n)) d.toplam = n;
                if (p.Length > 6 && int.TryParse(p[6], out n)) d.deneme = n;
                if (p.Length > 7 && int.TryParse(p[7], out n)) d.hediye = n;
                // eski kayıt: toplam yazılmamışsa o günün normal izlemeleri sayılır
                if (p.Length <= 5) d.toplam = d.bugun;
                return d;
            }
            public string Yaz() { return gun + "|" + bugun + "|" + ret + "|" + sus + "|" + online + "|" + toplam + "|" + deneme + "|" + hediye; }
            public int Bugun(string g) { return gun == g ? bugun : 0; }
            public int Online(string g) { return gun == g ? online : 0; }
            public int Toplam(string g) { return gun == g ? toplam : 0; }
            public int Deneme(string g) { return gun == g ? deneme : 0; }
            public int Hediye(string g) { return gun == g ? hediye : 0; }
            public void Gunle(string g) { if (gun == g) return; gun = g; bugun = online = toplam = deneme = hediye = 0; }
        }

        public static string Gun(DateTime t) { return t.Year + "-" + t.Month + "-" + t.Day; }

        static bool Ortak(Durum d, string gun, int galibiyet, bool reklamHazir)
        {
            return reklamHazir && galibiyet >= ILK_GALIBIYET && d.Toplam(gun) < TOPLAM_GUNLUK;
        }

        // Bu maçın kartında teklif çıkar mı? reklamHazir: SDK'da yüklenmiş, gösterilebilir reklam var.
        public static bool Uygun(Durum d, string gun, int galibiyet, int odulTuy, bool baskaIkincil, bool buMacKullanildi, bool reklamHazir)
        {
            if (!reklamHazir || buMacKullanildi || baskaIkincil || odulTuy < ODUL_ESIK) return false;
            if (galibiyet < ILK_GALIBIYET || d.sus > 0) return false;
            return d.Bugun(gun) < GUNLUK && d.Toplam(gun) < TOPLAM_GUNLUK;
        }

        // Yerine göre teklif. Normal = yukarıdaki kural. Online: maçın Tüy ödülü yok, sabit ONLINE_TUY; kendi günlük sayacı,
        // ret/sus ortak. Final: başka ikincilin ve sus'un önüne geçer (finalde bir kez), yalnız ortak kurallar.
        public static bool Uygun(Yer yer, Durum d, string gun, int galibiyet, int odulTuy, bool baskaIkincil, bool buMacKullanildi, bool reklamHazir)
        {
            switch (yer)
            {
                case Yer.Normal: return Uygun(d, gun, galibiyet, odulTuy, baskaIkincil, buMacKullanildi, reklamHazir);
                case Yer.Online:
                    if (buMacKullanildi || baskaIkincil || d.sus > 0) return false;
                    return Ortak(d, gun, galibiyet, reklamHazir) && d.Online(gun) < ONLINE_GUNLUK;
                case Yer.Final:
                    if (buMacKullanildi || odulTuy <= 0) return false;
                    return Ortak(d, gun, galibiyet, reklamHazir);
                case Yer.Hediye:
                    return Ortak(d, gun, galibiyet, reklamHazir) && d.Hediye(gun) == 1;
                case Yer.Deneme:
                    return Ortak(d, gun, galibiyet, reklamHazir) && d.Deneme(gun) < DENEME_GUNLUK;
                case Yer.Sezon:
                    return Ortak(d, gun, galibiyet, reklamHazir);
            }
            return false;
        }

        // Günlük hediye: 0 bedava hazır, 1 reklamlı ikinci hediye sırada, 2 bugünlük bitti.
        public static int HediyeAsama(Durum d, string gun) { return d.Hediye(gun); }
        public static bool HediyeAl(Durum d, string gun)
        {
            if (d.Hediye(gun) != 0) return false;
            d.Gunle(gun); d.hediye = 1; return true;
        }

        // İzlendi, ödül hak edildi: günlük sayaç artar, ret serisi sıfırlanır.
        public static void Izlendi(Durum d, string gun) { Izlendi(d, gun, Yer.Normal); }
        public static void Izlendi(Durum d, string gun, Yer yer)
        {
            d.Gunle(gun); d.toplam++;
            switch (yer)
            {
                case Yer.Normal: d.bugun++; d.ret = 0; break;
                case Yer.Online: d.online++; d.ret = 0; break;
                case Yer.Hediye: d.hediye = 2; break;
                case Yer.Deneme: d.deneme++; break;
            }
        }

        // Kart kapandı. teklifGoruldu: düğme bu maç ekrana çizildi; izlendi: ödül alındı.
        // Sus sayacı yalnız teklif çıkabilecekken geçen maçlarda değil, her bitmiş maçta azalır (3 maç = 3 maç).
        public static void KartKapandi(Durum d, bool teklifGoruldu, bool izlendi)
        {
            if (d.sus > 0) { d.sus--; return; }
            if (!teklifGoruldu || izlendi) return;
            d.ret++; if (d.ret >= RET_SERI) { d.ret = 0; d.sus = SUS_MAC; }
        }
    }
}
