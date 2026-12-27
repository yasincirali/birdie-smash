// Kalıcı ayarlar ve ilerleme. Anahtarlar ve değer biçimi HTML localStorage ile aynı (PlayerPrefs'te string):
//   tuytop_v2       JSON {rally, wins, kariyer, gorev, sampiyon}   (HTML best)
//   tuytop_len      'len5' | 'len11' | 'len21' (varsayılan len5)   tuytop_mod 'k' | 's'   tuytop_saha   tuytop_model
//   tuytop_gear / tuytop_ekonomi (Core/Gear)   tuytop_raket_gor JSON {grip, tel, tel2, desen}   tuytop_antrenman '1'
//   tuytop_hizli_rakip (2026-11-11) Hızlı maçta seçilen rakip tarzı (stil id); boş = rastgele
//   tuytop_son_maclar (2026-11-14) son 10 maç "g:ben:rakip:zorluk;…" (SonMaclar / SonMacYaz); iCloud METIN listesinde
//   tuytop_karne (2026-11-11) rakip başına sonuç "stil:galibiyet:yenilgi;…" (Karne / KarneYaz); iCloud METIN listesinde
//   tuytop_karne_son (2026-12-20) rakip başına son skor "stil:ben-rakip;…" (KarneSon); iCloud METIN listesinde
//   tuytop_ark_karne (2026-12-20) Game Center arkadaş karnesi, sezonluk + toplam (Core/RakipKarne); yalnız cihazda
//   tuytop_el       (2026-12-24) raket eli "sol" | "sag"; yoksa sağlak. iCloud METIN listesinde
//   tuytop_puan     mağaza puanı istenme sayısı (0..3, HTML puanBak ile ortak)
//   tuytop_ilerleme (2026-10-26, kariyer haritası) JSON {v, tur: [[maske×6]×4]} (Core/Ilerleme: yıldız bit maskesi). İlk
//                   açılışta tuytop_v2.kariyer'den taşınır; tuytop_v2.kariyer yazılmaya devam eder (= Tur 1'de geçilen
//                   basamak; eski build'e dönen oyuncunun kaydı bozulmasın, geri gelince ikisi birleştirilir).
// 2026-10-26 ekipman v2 ve karakter (adım 4 ve 6; Ek A.6):
//   tuytop_gear     + kumas, renk, grip, kordaj (forma okunur, silinmez, eski build için yazılmaya devam eder; Core/Gear)
//   tuytop_ekonomi  + acik: ["yuva:id"] (Tüy ile alınmış ya da v1'den taşınmış modeller)
//   tuytop_ilerleme + tarz, unvan, ad, mac, smac (Core/Ilerleme)
//   tuytop_gorunum  (yeni) JSON {ten, sac, ayakkabi, kaplama} (Core/Karakter görünüm öğeleri; yoksa hepsi "modelin rengi":
//                   var olan oyuncunun görünümü değişmez). tuytop_raket_gor ayrı kalır.
//                   + tip, sac_model (2026-10-26 karakter tasarımı; Core/Kozmetik): yoksa listenin ilki (Standart, Kısa kesim) =
//                   var olan oyuncunun görünüşü. Sahiplik tuytop_ekonomi.acik'te ("tip:id", "sac_model:id"); ayakkabı MODELİ
//                   tuytop_gear.ayakkabi (Core/Gear, 7. model yuvası), ayakkabı RENGİ burada (ayakkabi).
// HTML → Unity devri (Core/Devir): ilk açılışta kabuğun NSUserDefaults'a yazdığı HTML değerleri bir kez kabul edilir,
// sonra tuytop_html_devir bayrağı konur. Bayraktan sonra kabuk (eski HTML build'i) bir daha yazmaz.
// HTML'de karşılığı olmayan Unity anahtarları: tuytop_easy, tuytop_reduce (elle zorlanan; sistem ayarı ayrıca okunur),
// tuytop_kamera ('yayin' | 'alcak' | 'ust'; 2026-10-26, yasin "kamera açısı seçtirilebilir"), tuytop_ses, tuytop_muzik ('1' varsayılan; 2026-10-30 menü müziği), tuytop_muzik_az ('1' = müzik Az düzeyde, 2026-12-03; açık/kapalı yine tuytop_muzik), tuytop_titresim ('1' varsayılan; 2026-11-07 titreşimin kendi anahtarı, yoksa açık = eski oyuncu değişmez), tuytop_dil, tuytop_yazi ('sistem' | 'normal' | 'buyuk'). HTML'den gelen tuytop_fps ('1' = gizli kare hızı
// göstergesi açık) ve tuytop_basarim (Game/Basarim) aynı adla okunur.
// Hareketi azalt (2026-10-25 eşitlik turu): HTML yalnız sistemin "Hareketi Azalt"ını izliyordu; Unity ikisini birleştirir:
// reduce = sistem || elle. Eski Unity kayıtlarında tuytop_reduce hep yazıldığı için 0 "zorlanmadı" sayılır.
// Yazı boyutu: HTML Dynamic Type izlemiyordu (px yazı, text-size-adjust:100%); Unity'de "Sistem" iOS'un tercih edilen
// yazı boyutunu izler (IMGUI yerleşimi taşmasın diye 0,9–1,3 arası), "Büyük" 1,3. VoiceOver için UI Toolkit (plan faz 6).
// 2026-10-26: menüler UI Toolkit'e geçti (Game/UI); menüde "Sistem" ×2'ye kadar (MenuYaziK), maç içi HUD ×1,3'te kalır.
// Önceki Unity demosu (2026-10-24 ilk tur) tuytop_target / tuytop_rally / tuytop_wins / tuytop_kariyer'i ayrı int yazıyordu:
// ilk açılışta bunlar okunup yeni biçime taşınır, eski anahtar silinmez (geri dönüşte kayıt kaybolmasın).
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public class PrefsKayit : IKayit
    {
        public string Get(string k) { return PlayerPrefs.HasKey(k) ? PlayerPrefs.GetString(k, null) : null; }
        // 2026-12-05 inceleme (fikir 07:09 #1, TAKILMA YOK): her Set senkron PlayerPrefs.Save çağırıyordu; Core'un ekonomi yazımları
        // (Kozmetik.Al, Gear.Al, EkoYaz/GearYaz, ödül) hep buradan geçtiği için Dolap "Hepsini al" n parça = n tam disk yazımı,
        // tek Ayar.Kaydet = dört yazım. Şimdi Set yalnız belleğe yazar ve bayrak koyar; GameRoot.LateUpdate aynı karenin sonunda
        // TEK Save yapar. Alım yine aynı karede diske iner (kayıp penceresi değişmedi), yalnız yazım sayısı bire indi.
        public void Set(string k, string v) { PlayerPrefs.SetString(k, v); Ayar.DiskKirli = true; }
    }

    public static class Ayar
    {
        // Zorluk (2026-11-05, yasin: "birden fazla zorluk modu seçilebilir, rakibin zorluğunu da kullanabilirsin"): dört kademe tek
        // sayıda. 0 Kolay (otomatik koşu, rakip yumuşak) · 1 Orta (otomatik koşu, rakip normal = eski Kolay) · 2 Zor (koşmak sende,
        // geç kalınca koşu yardımı) · 3 Usta (koşmak sende, yardımsız, rakip güçlü = eski Usta'nın bir üstü). easy/kosuYardim eski
        // okuyucular için türetilmiş kalır (Match, tur betikleri); yazanlar kademeye çevrilir. Kayıt tuytop_zorluk; yoksa eski
        // tuytop_easy'den taşınır (1 → Orta, 0 → Usta), oyuncunun bugünkü oyunu değişmez.
        // 2026-11-14 (yasin: "zorluk seviyesi rakibin zorluğunu ifade etsin. Manuel hareket ayrı bir özellik olarak beklesin"):
        // zorluk artık YALNIZ rakibi belirler: ×k (ZORLUK_RAKIP), lastik bant ve Zor/Usta'da sert profil (Match.sert: Usta gücü,
        // hız, hücum, hata; eskiden elle koşuya bağlıydı). Her kademenin rakibi eskisiyle birebir; oyuncunun koşusu ayrı `hareket`.
        public static int zorluk = 1;
        public static readonly string[] ZORLUK_AD = { "Kolay", "Orta", "Zor", "Usta" };
        public static readonly float[] ZORLUK_RAKIP = { .85f, 1f, 1f, 1.15f };   // rakip hız ×k, hata ÷k (UstaGucu ile aynı ölçek)
        // Oyuncu hareketi (2026-11-14, Ayarlar › Oyuncu hareketi; tuytop_hareket): 0 Otomatik (oyuncu topa kendisi koşar, sen
        // vurursun) · 1 Yardımlı (koşmak sende, geç kalırsan oyuncun koşar) · 2 Elle (her adım senin dokunuşunla). Kayıt yoksa eski
        // zorluktan taşınır (Kolay/Orta → Otomatik, Zor → Yardımlı, Usta → Elle): oyuncunun bugünkü koşusu değişmez.
        public static int hareket = 0;
        // 2026-11-21 (yasin: "assisted, semi-assisted ve pro olacak şekilde seçilebilsin"): adlar Yardımlı · Yarı yardımlı · Pro.
        // Değerler ve anahtar aynı (0/1/2): oyuncunun seçimi değişmez, yalnız adı. İlk açılışta bir kez sorulur (UiKok.HareketSec).
        public static readonly string[] HAREKET_AD = { "Yardımlı", "Yarı yardımlı", "Pro" };
        // Şampiyon yolu (2026-11-10, fikir 8 Kas 00:09 #2, yasin "üçünü de al"): kariyer sonrası merdiven seçili zorlukta oynanır;
        // Ad buradan okunur ki kart, sonuç ve profil aynı desin. 2026-11-13 (inceleme 12:05 #5): Usta'da ad değişmiyor
        // ("Usta yolu" iki ayrı mod gibi görünüyordu, kart cümleleri ad değişimini anlatmaya harcanıyordu); zorluk kartta "Usta" etiketiyle.
        public static bool UstaZor => zorluk >= 3;
        public static string YolAd => "Şampiyon yolu";
        public static string ZorlukAd => ZORLUK_AD[Mathf.Clamp(zorluk, 0, 3)];
        public static float RakipK => ZORLUK_RAKIP[Mathf.Clamp(zorluk, 0, 3)];
        // Lastik bant (Match.lastik notu, 2026-11-11): geride kalınca rakibin gevşemesi yalnız alt kademelerde tam.
        public static readonly float[] ZORLUK_LASTIK = { 1f, .7f, .3f, 0f };
        public static float Lastik => ZORLUK_LASTIK[Mathf.Clamp(zorluk, 0, 3)];
        // Raket eli (2026-12-24, yasin: "kullandığı raket elini seçebilmeli sağlak mı solak mı"): yalnız kendi oyuncunun. Kural tarafı
        // Match.YanK, görünüş PlayerView (poz aynalama); erişim, hız ve isabet iki elde aynı.
        public static bool solak = false;
        public static bool easy { get => hareket == 0; set { if (value != easy) hareket = value ? 0 : 2; } }
        public static bool kosuYardim { get => hareket == 1; set { if (!easy) hareket = value ? 1 : 2; } }
        // Seyirci düzeyi (2026-11-11 inceleme, fikir 23:05 #6; tuytop_seyirci 0 kapalı · 1 az · 2 normal, yoksa normal = eski oyuncu
        // değişmez): uğultu, ooo, alkış, coşku ve tribün nefesi. Raket, file, düdük ve müzik etkilenmez (Sfx.trb).
        public static int seyirci = 2;
        // Düğme sesi paketi (2026-11-22): tuytop_dugme_ses 0 Tüy … 5 Kapalı (Sfx.PAKETLER); yoksa 0 = 22 Kasım sesleri.
        public static int dugmeSes = 0;
        // Kaydırma eşiği (2026-11-12 inceleme, fikir 07:05 #5; tuytop_kaydirma 0 kısa · 1 normal · 2 uzun, yoksa normal = eski
        // davranış). Yalnız "vuruş sayıldı mı" eşiği (70 ref px mesafe, 0,45 hız) ölçeklenir; güç/yön (ShotPlan) aynı. Online açılınca
        // eşik yerel girdi sınıflandırması olarak kalır (eşit güç bozulmaz). Küçük el/tek el/motor zorluğu için Kısa.
        public static int kaydirma = 1;
        public static float KaydirmaK { get { return kaydirma <= 0 ? .8f : kaydirma >= 2 ? 1.2f : 1; } }
        // Kişiye göre vuruş hızı (2026-12-13, Core/HizOlcek): Temel derste ölçülen çarpan; tuytop_hiz_olcek, 0 ya da yok = ölçülmemiş
        // (çarpan 1, eski davranış). Kaydırma eşiğinden ayrı: o "vuruş sayıldı mı"yı, bu vuruş türü eşiklerini (drop/smaç) ölçekler.
        // Yalnız bu cihazda (iCloud listesinde değil): parmak hızı cihaza ve ekrana bağlı, yeni cihazda Temel ders yeniden ölçer.
        public static float hizOlcek = 0;
        public static float HizK { get { return hizOlcek > 0 ? hizOlcek : 1; } }
        // 2026-12-14 (B4, Core/HizOlcek notu): ölçümün kaynağı Ayarlar'da söylenir. 0 ölçülmedi · 1 Temel ders · 2 maçlardan ·
        // 3 denendi, ayrışmadı (varsayılan eşikler). Anahtar tuytop_hiz_durum; eski kayıtta hizOlcek > 0 ise 1 sayılır.
        // hizPasif: ölçülmemiş oyuncunun maç vuruşları (ham hız), tuytop_hiz_pasif; PASIF_N'e ulaşınca bir kez değerlendirilir.
        public static int hizDurum = 0;
        public static readonly System.Collections.Generic.List<float> hizPasif = new System.Collections.Generic.List<float>();
        public static bool HizTopla => hizOlcek <= 0 && hizDurum != 3 && antrenman;
        // Kontrol denemesi (2026-12-27, yasin "İlk üçünü hazırla"): üç okuma ayrı ayrı açılır, hepsi kapalı gelir; kapalıyken oyun birebir
        // eskidir. Ayarlar'ın gizli Tanı bölümünden (başlığa 5 dokunuş). Anahtar tuytop_deneme: açık olanların harfleri (g geç okuma, n kişisel nişan, c çizgi payı).
        public static bool denemeGec, denemeNisan, denemeCizgi;
        // Kişiye göre nişan (Core/Nisan): derste ölçülür, tuytop_nisan "w;b;el". Boş ya da öbür elle ölçülmüş = eski okuma. Yalnız bu cihazda.
        static string nisanKayit = "", nisanOkunan; static bool nisanEl; static NisanOlcu nisanO;
        public static NisanOlcu NisanK { get { if (!denemeNisan) return new NisanOlcu(); if (!ReferenceEquals(nisanOkunan, nisanKayit) || nisanEl != solak) { nisanOkunan = nisanKayit; nisanEl = solak; nisanO = NisanOlcu.Oku(nisanKayit, solak); } return nisanO; } }
        public static void NisanYaz(NisanOlcu o) { nisanKayit = o.Yaz(solak); PlayerPrefs.SetString("tuytop_nisan", nisanKayit); PlayerPrefs.Save(); }
        public static void DenemeYaz() { PlayerPrefs.SetString("tuytop_deneme", (denemeGec ? "g" : "") + (denemeNisan ? "n" : "") + (denemeCizgi ? "c" : "")); PlayerPrefs.Save(); DenemeUygula(); }
        public static void DenemeUygula() { GecOku.Acik = denemeGec; }
        public static float SeyirciK { get { return seyirci <= 0 ? 0 : seyirci == 1 ? .4f : 1; } }
        public static bool reduce, reduceSecim, reduceSistem, ses = true, muzik = true, muzikAz, titresim = true, kariyerModu, antrenman, sampiyon, fps, kosIpucu;
        public static int target = 5, kariyer, bestRally, wins, gorev, puan; public static int devirSayisi = -1;
        // Kariyer ilerlemesi (yıldızlar, turlar). kariyerSecim: haritadan seçilen basamak (genel indeks); -1 = sıradaki.
        // Kaydedilmez: haritadan bir basamağı yeniden oynamak "sıradaki"yi değiştirmesin.
        public static Ilerleme ilerleme = new Ilerleme(); public static int kariyerSecim = -1;
        // Son kariyer yenilgisi (2026-12-05 inceleme, fikir 07:09 #5): maç sonu "Tekrar dene" diyordu, menüdeki kart değişmeyen "Oyna".
        // Yalnız oturum belleği (yeni kayıt anahtarı yok): uygulama yeniden açılınca dünkü yenilgiyi hatırlatmak gerekmiyor.
        public static int kariyerSonG = -1; public static string kariyerSonSkor;
        // Oyun verisi (Core/KariyerVeri) Resources/veri'den: sahne yüklenmeden, her şeyden önce.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void VeriKaynagi() { KariyerVeri.Kaynak = ad => { var t = Resources.Load<TextAsset>("veri/" + ad); return t != null ? t.text : null; }; KariyerVeri.Sifirla(); }
        // Hızlı maç rakibi (2026-11-11 inceleme, fikir 22:05 #1): "" = rastgele (bugünkü davranış). Havuzda olmayan id (kayıt
        // bozuk ya da tarz sonradan kalktı) kullanımda rastgeleye düşer (GameRoot.StartMatch); burada doğrulanmaz.
        public static string hizliRakip = "";
        // Rakip karnesi (2026-11-11 inceleme, fikir 23:05 #2): sabit rakip kadrosunun ("Vex beni hep yeniyor") rövanş nedeni.
        // Kariyer, Hızlı maç ve Günün maçı sayılır; antrenman/görev/Sonsuz sayılmaz (GameRoot.EndMatch). Okuma her seferinde
        // kayıttan (menüde birkaç çip; iCloud eşitlemesi metni değiştirebilir, ayrı önbellek tutulmaz).
        public const string KARNE = "tuytop_karne";
        // İnceleme 2026-11-20 22:10 (fikir 22:06 #5): üretilmiş rakibin id'si temel tarzın id'si; o anahtarla yazılsa adlı rakibin
        // karnesine karışırdı, bu yüzden hiç yazılmıyordu ve rövanşta "aranızda 0–1" görünmüyordu. Ad kariyer boyunca tekil
        // (Core/Rakipler), anahtar "u_" + ad; biçim ve tuytop_karne aynı (tohum değişirse eski girişler sessizce yetim kalır).
        public static string KarneAnahtar(BirdieSmash.Core.Style st) { return st == null ? null : st.uretilen ? "u_" + st.isim : st.id; }
        public static bool Karne(string stil, out int g, out int y)
        {
            g = y = 0; if (string.IsNullOrEmpty(stil)) return false;
            foreach (var p in Str(KARNE, "").Split(';'))
            {
                var f = p.Split(':'); if (f.Length != 3 || f[0] != stil) continue;
                int.TryParse(f[1], out g); int.TryParse(f[2], out y); return g + y > 0;
            }
            return false;
        }
        public static void KarneYaz(string stil, bool won)
        {
            if (string.IsNullOrEmpty(stil) || stil.IndexOf(':') >= 0 || stil.IndexOf(';') >= 0) return;
            int g, y; Karne(stil, out g, out y); if (won) g++; else y++;
            var sb = new System.Text.StringBuilder(); sb.Append(stil).Append(':').Append(g).Append(':').Append(y);
            foreach (var p in Str(KARNE, "").Split(';')) { if (p.Length == 0 || p.StartsWith(stil + ":")) continue; sb.Append(';').Append(p); }
            try { PlayerPrefs.SetString(KARNE, sb.ToString()); } catch { }
        }
        // 2026-12-20 (öneri belgesi #2, #12; Core/RakipKarne): baş rakip, son skor (tuytop_karne_son, iCloud METIN listesinde) ve
        // Game Center arkadaş karnesi (tuytop_ark_karne, yalnız cihazda).
        public const string KARNE_SON = "tuytop_karne_son", ARK_KARNE = "tuytop_ark_karne";
        public static string BasRakip() { return BirdieSmash.Core.RakipKarne.BasRakip(Str(KARNE, "")); }
        public static bool KarneSon(string anahtar, out int ben, out int rakip) { return BirdieSmash.Core.RakipKarne.SonSkor(Str(KARNE_SON, ""), anahtar, out ben, out rakip); }
        public static void KarneSonYaz(string anahtar, int ben, int rakip) { try { PlayerPrefs.SetString(KARNE_SON, BirdieSmash.Core.RakipKarne.SonSkorYaz(Str(KARNE_SON, ""), anahtar, ben, rakip)); } catch { } }
        static int SezonNo { get { return BirdieSmash.Core.Sezon.No(System.DateTime.UtcNow); } }
        public static BirdieSmash.Core.RakipKarne.Arkadas ArkKarne(string id) { return BirdieSmash.Core.RakipKarne.ArkBul(Str(ARK_KARNE, ""), id, SezonNo); }
        public static void ArkKarneYaz(string id, string ad, bool won) { try { PlayerPrefs.SetString(ARK_KARNE, BirdieSmash.Core.RakipKarne.ArkYaz(Str(ARK_KARNE, ""), id, ad, won, SezonNo)); } catch { } }
        public static System.Collections.Generic.List<BirdieSmash.Core.RakipKarne.Arkadas> ArkSezon() { return BirdieSmash.Core.RakipKarne.SezonListesi(Str(ARK_KARNE, ""), SezonNo); }
        // Son maçlar (2026-11-14 inceleme, fikir 07:05 #1): Profil'de toplamlar hep artar, gelişimi göstermez; Kolay'dan Orta'ya
        // geçen oyuncu "farkı kapatıyor muyum" sorusunun cevabını son 10 maçta okur. Karne ile aynı maçlar sayılır (antrenman,
        // görev, Sonsuz yok). Biçim "g:ben:rakip:zorluk;…", en yeni başta, en çok 10. iCloud METIN listesinde. Seri/alev/kıyas yok.
        public const string SON_MACLAR = "tuytop_son_maclar"; public const int SON_MAC_SINIR = 10;
        public struct SonMac { public bool g; public int ben, rakip, zorluk; }
        public static System.Collections.Generic.List<SonMac> SonMaclar()
        {
            var l = new System.Collections.Generic.List<SonMac>();
            foreach (var p in Str(SON_MACLAR, "").Split(';'))
            {
                var f = p.Split(':'); int g, b, r, z;
                if (f.Length != 4 || !int.TryParse(f[0], out g) || !int.TryParse(f[1], out b) || !int.TryParse(f[2], out r) || !int.TryParse(f[3], out z)) continue;
                l.Add(new SonMac { g = g == 1, ben = b, rakip = r, zorluk = Mathf.Clamp(z, 0, 3) }); if (l.Count >= SON_MAC_SINIR) break;
            }
            return l;
        }
        public static void SonMacYaz(bool won, int ben, int rakip, int z)
        {
            var sb = new System.Text.StringBuilder(); sb.Append(won ? 1 : 0).Append(':').Append(ben).Append(':').Append(rakip).Append(':').Append(Mathf.Clamp(z, 0, 3));
            int n = 1;
            foreach (var p in Str(SON_MACLAR, "").Split(';')) { if (p.Length == 0 || n >= SON_MAC_SINIR) continue; sb.Append(';').Append(p); n++; }
            try { PlayerPrefs.SetString(SON_MACLAR, sb.ToString()); } catch { }
        }
        public static string saha = "neon", model = "oyuncak", kamera = "yayin", dil = "tr", yazi = "sistem"; static float yaziSistem = 1;
        public static float YaziK { get { return yazi == "normal" ? 1 : yazi == "buyuk" ? 1.3f : Mathf.Clamp(yaziSistem, .9f, 1.3f); } }
        // Menü yazı ölçeği (2026-10-26, UI Toolkit menü kabuğu): flex yerleşimde metin sarılır, kart uzar, gövde kayar; bu
        // yüzden "Sistem" iOS'un tercih edilen boyutunu ×2'ye kadar izler (HIG Dynamic Type). Maç içi HUD IMGUI'de kaldığı
        // için YaziK ×1,3 sınırını korur (oyun alanını kapatmasın; tasarım §2.4 bilinçli sapma). "Büyük" en az 1,3; menüde sistem
        // yazısı daha büyükse onu izler (2026-11-08 inceleme, fikir 22:08 #4: iOS'ta büyük yazı kullanan "Büyük"ü seçince menü
        // ×2'den ×1,3'e küçülüyordu; "Normal" bilinçli olarak sistemi yok sayar ve kalır, 7 Kas 00:03 kararı).
        // yaziTest yalnız ekran turu içindir (EkranTuru ×2 karesi), kaydedilmez.
        public static float yaziTest;
        public static float MenuYaziK { get { if (yaziTest > 0) return yaziTest; return yazi == "normal" ? 1 : yazi == "buyuk" ? Mathf.Max(1.3f, Mathf.Clamp(yaziSistem, .9f, 2f)) : Mathf.Clamp(yaziSistem, .9f, 2f); } }
        // Sistem ayarları (hareketi azalt, yazı boyutu) açılışta ve uygulama öne her geldiğinde okunur.
        public static void SistemOku() { reduceSistem = Yerel.HareketAzalt(); reduce = reduceSecim || reduceSistem; yaziSistem = Yerel.YaziOlcek(); if (dilSistem && Application.isMobilePlatform) dil = SistemDil(); }   // masaüstü/CI: ekran turları dili kendisi kurar, odak dönüşü ezmesin
        // Unity iOS'ta systemLanguage NSLocale preferredLanguages'tan gelir; uygulama başına dil seçimi oraya yansır. Cihazda yansımadığı
        // görülürse BirdieYerel.mm'den NSBundle.mainBundle.preferredLocalizations[0] okunur (TF'te bir kez doğrulanacak).
        public static bool dilSistem = true;
        // Sistem dili (2026-12-13 çok dil): önce iOS'un uygulama için seçtiği ilk dil (Malayca SystemLanguage'da yok, zh-Hant/zh-Hans
        // ayrımı da yalnız orada), yoksa Unity'nin SystemLanguage'ı. Desteklenmeyen dil İngilizce. Basitleştirilmiş Çince İngilizce kalır:
        // geleneksel yazı karakteri farklı, Çin anakarası mağazada kapalı.
        public static string SistemDil()
        {
            string t = Yerel.TercihDil();
            if (!string.IsNullOrEmpty(t))
            {
                t = t.ToLowerInvariant();
                if (t.StartsWith("zh")) return t.Contains("hant") || t.EndsWith("-tw") || t.EndsWith("-hk") || t.EndsWith("-mo") ? "zh" : "en";
                if (t.StartsWith("nb") || t.StartsWith("no")) return "en";
                string k = t.Length >= 2 ? t.Substring(0, 2) : t; if (k == "in") k = "id";   // eski iOS Endonezce kodu
                return L.Gecerli(k) ? k : "en";
            }
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Turkish: return "tr";
                case SystemLanguage.Indonesian: return "id";
                case SystemLanguage.Danish: return "da";
                case SystemLanguage.Japanese: return "ja";
                case SystemLanguage.Korean: return "ko";
                case SystemLanguage.ChineseTraditional: return "zh";
                case SystemLanguage.Thai: return "th";
                default: return "en";
            }
        }
        // GSE = yalnız ekipman (5 çubuk ve yükseltme önizlemesi bunu anlatır), GS = ekipman + oyun tarzı (maç fiziği bunu
        // okur). Tarz ekipman kartına girmez: güç ekipmandan, tarz karakterden (tasarım §5.1).
        public static Gear gear; public static GearStats GS = GearStats.Notr, GSE = GearStats.Notr;
        public static readonly Dictionary<string, string> GORUNUM = new Dictionary<string, string> { { "ten", "dogal" }, { "sac", "dogal" }, { "ayakkabi", "dogal" }, { "kaplama", "model" }, { "sort", "dogal" }, { "desen", "kumas" } };   // sort: 2026-10-27 şort rengi (Gerçekçi, Sade)
        public static readonly Dictionary<string, string> KOZ = new Dictionary<string, string> { { Kozmetik.TIP, "atlet" }, { Kozmetik.SAC, "kisa" }, { Kozmetik.SAPKA, "yok" }, { Kozmetik.YUZ, "yok" }, { Kozmetik.SEVINC, "yumruk" }, { Kozmetik.SMAC, "duz" }, { Kozmetik.SIRT, "yok" }, { Kozmetik.KOL, "yok" }, { Kozmetik.BEL, "yok" }, { Kozmetik.AYAK, "yok" }, { Kozmetik.BIYIK, "yok" }, { Kozmetik.MAC_SONU, "zafer" } };
        // 2026-12-14 kostüm denemesi (reklam paketi 3, Core/OdulluReklam.Yer.Deneme): reklam izleyen oyuncu alınmamış bir kozmetiği
        // bir sonraki gerçek maçında (antrenman ve görev sayılmaz) giyer. Diske hiç yazılmaz: kayıt eski seçimi yazar, uygulama
        // kapanırsa eski seçim döner. Maç bitip menüye ya da yeni maça geçilince eski seçim geri gelir. Dolap'ta aynı kategoride
        // başka seçim (ya da eşyayı satın alma) denemeyi bitirir, geri alma yapmaz.
        public static string denemeKat, denemeId, denemeEski; static bool denemeMac;
        public static bool DenemeSuruyor { get { return denemeKat != null; } }
        public static void DenemeGiy(string kat, string id)
        {
            DenemeBitir(); if (!KOZ.ContainsKey(kat) || id == null) return;
            denemeEski = KOZ[kat]; KOZ[kat] = id; denemeKat = kat; denemeId = id; denemeMac = false;
        }
        public static bool DenemeBitir()
        {
            if (denemeKat == null) return false;
            KOZ[denemeKat] = denemeEski; denemeKat = denemeId = denemeEski = null; denemeMac = false; return true;
        }
        public static void DenemeIptal(string kat) { if (denemeKat == kat) { denemeKat = denemeId = denemeEski = null; denemeMac = false; } }
        // Maç kurulurken: önceki maçta giyildiyse biter; gerçek maçsa bu maç denemenin maçıdır.
        public static bool DenemeMacBasi(bool gercekMac)
        {
            if (denemeKat == null) return false;
            if (denemeMac) return DenemeBitir();
            if (gercekMac) denemeMac = true; return false;
        }
        // Maç sonu kartından menüye dönülürken: deneme o maçta giyildiyse biter.
        public static bool DenemeMacBitti() { return denemeKat != null && denemeMac && DenemeBitir(); }
        // Ayakkabı görünüşü (2026-10-30, Soyunma Oyun/Görünüm ayrımı): taban (güç) Gear "ayakkabi" seçimi Oyun'da; figürde görünen
        // model Görünüm'de, sahip olunan ayakkabılardan. "taban" = tabanla aynı model (eski kayıtların görünüşü değişmez).
        public static string AYK_GOR = "taban";
        public static string AykGorunum { get { return gear == null ? null : AYK_GOR != "taban" && gear.Sahip("ayakkabi", AYK_GOR) ? AYK_GOR : gear.ayakkabi; } }
        // 2026-10-30 Dolap › Raket: kafa ("oval" | "izometrik" | "kalp"; Game/RaketSekil) ve şaft ("model" = FBX'in koyu grisi ya da
        // bir raket rengi). Aynı anahtarda (tuytop_raket_gor) yeni alan: eski kayıtta yoksa varsayılan, eski sürüm bilmediği
        // alanı yok sayar (Json okuyucu yalnız RGOR'daki anahtarları arar).
        public static readonly Dictionary<string, string> RGOR = new Dictionary<string, string> { { "grip", "siyah" }, { "tel", "beyaz" }, { "tel2", "kirmizi" }, { "desen", "tek" }, { "kafa", "oval" }, { "saft", "model" } };
        public static string FORMA { get { return GS.forma; } }
        static readonly PrefsKayit kayit = new PrefsKayit();
        public static IKayit Kayit { get { return kayit; } }   // 2026-11-01 Tüy dükkânı defteri (Core/TuyDukkan)

        static int EskiInt(string k, int d) { try { return PlayerPrefs.HasKey(k) ? PlayerPrefs.GetInt(k, d) : d; } catch { return d; } }
        static string Str(string k, string d) { try { return PlayerPrefs.HasKey(k) ? PlayerPrefs.GetString(k, d) : d; } catch { return d; } }

        // Hedef eşya (2026-11-02, Core/Hedef): tek kayıt, Dolap/Atölye "Hedef yap" yazar, maç sonu kartı okur. Eşya alınınca ya da
        // bulunamayınca kayıt burada silinir (oyuncu "hedefin" diye artık sahip olduğu bir şeyi görmesin).
        public static Hedef.Bilgi HedefBilgi()
        {
            string k = Str(Hedef.ANAHTAR, null); if (k == null || gear == null) return new Hedef.Bilgi();
            var b = Hedef.Coz(gear, k, kat => KOZ.ContainsKey(kat) ? KOZ[kat] : null);
            if (!b.gecerli) HedefYaz(null, null);
            return b;
        }
        public static bool HedefMi(string kat, string id) { return Str(Hedef.ANAHTAR, null) == Hedef.Yaz(kat, id); }
        public static void HedefYaz(string kat, string id)
        {
            try { if (kat == null) PlayerPrefs.DeleteKey(Hedef.ANAHTAR); else PlayerPrefs.SetString(Hedef.ANAHTAR, Hedef.Yaz(kat, id)); PlayerPrefs.Save(); } catch { }
        }

        public static void Yukle()
        {
            Bulut.Esitle(); GameRoot.OgrenilenYenile();   // 2026-11-01 iCloud: yeni kurulumda ilerleme buluttan gelir; HTML devrinden ve okumadan önce
            devirSayisi = Devir.Kabul(kayit);   // Kaydet'ten önce: HTML değeri Unity varsayılanıyla ezilmesin
            var b = Json.Obj(Json.Parse(Str("tuytop_v2", null)));
            if (b != null) { bestRally = (int)Json.Num(b, "rally", 0); wins = (int)Json.Num(b, "wins", 0); kariyer = (int)Json.Num(b, "kariyer", 0); gorev = (int)Json.Num(b, "gorev", 0); sampiyon = Json.Bool(b, "sampiyon", false); }
            else { bestRally = EskiInt("tuytop_rally", 0); wins = EskiInt("tuytop_wins", 0); kariyer = EskiInt("tuytop_kariyer", 0); sampiyon = kariyer >= Match.KARIYER.Length; }   // ilk tur Unity kaydını taşı
            ilerleme = Ilerleme.Oku(Str(Ilerleme.ANAHTAR, null), kariyer, sampiyon); kariyer = ilerleme.Tur1Gecilen(); if (kariyer >= Match.KARIYER.Length) sampiyon = true;
            string len = Str("tuytop_len", null);
            if (len == "len5" || len == "len11" || len == "len21") target = int.Parse(len.Substring(3));
            else { int t = EskiInt("tuytop_target", 5); target = t == 11 || t == 21 ? t : 5; }   // bilinmeyen (eski len7 dahil) 5 olur
            zorluk = Mathf.Clamp(EskiInt("tuytop_zorluk", EskiInt("tuytop_easy", 1) == 1 ? 1 : 3), 0, 3);
            hareket = Mathf.Clamp(EskiInt("tuytop_hareket", zorluk <= 1 ? 0 : zorluk == 2 ? 1 : 2), 0, 2);
            solak = Str("tuytop_el", "sag") == "sol";
            kosIpucu = EskiInt("tuytop_kos_ipucu", 0) == 1;   // 2026-10-29: "Dokun: oraya koş" koşu sende ilk maçta görüldü
            saha = Str("tuytop_saha", "neon");   // 2026-11-26: yeni oyuncu Neon salonda başlar (yasin örnek görseli); kaydedilmiş seçim aynı kalır
            if (!CourtView.SAHA.ContainsKey(saha)) saha = "salon";
            hizliRakip = Str("tuytop_hizli_rakip", "");
            // 2026-11-20 her rakip ayrı biri (Core/Rakipler): oyuncunun rakip dünyası bu tohumdan. İlk açılışta rastgele yazılır,
            // sonra hiç değişmez (aynı basamağın rakibi aynı kişi); iCloud METIN listesinde, yeni cihazda aynı rakipler.
            int rt; string rs = Str(Rakipler.ANAHTAR, null);
            if (rs == null || !int.TryParse(rs, out rt) || rt == 0) { rt = new System.Random().Next(1, int.MaxValue); try { PlayerPrefs.SetString(Rakipler.ANAHTAR, rt.ToString()); } catch { } }
            Rakipler.Tohum = rt;
            // 2026-10-27 (yasin build 41: "3B model kaybolmuş, seçmeme rağmen görmedim"): build 40 notu Ayarlar'da "Sade" vaat
            // ediyordu, Resources'ta sade.fbx vardı (ekran turu her turda maçını çekiyor) ama seçenek yoktu ve "sade" kaydı burada
            // oyuncak'a dönüyordu. Artık geçerli model (MODELLER); FBX'i olmayan build'de yine oyuncak'a düşer.
            model = Str("tuytop_model", "oyuncak"); if (model == "sportif" || model == "aday") model = "rocketbox"; if (!ModelVar(model)) model = "oyuncak";
            kamera = Str("tuytop_kamera", "yayin"); if (System.Array.IndexOf(GameRoot.KAMERA_SIRA, kamera) < 0) kamera = "yayin";
            reduceSecim = EskiInt("tuytop_reduce", 0) == 1; ses = EskiInt("tuytop_ses", 1) == 1; muzik = EskiInt("tuytop_muzik", 1) == 1; muzikAz = PlayerPrefs.GetInt("tuytop_muzik_az", 0) == 1; titresim = EskiInt("tuytop_titresim", 1) == 1; seyirci = Mathf.Clamp(EskiInt("tuytop_seyirci", 2), 0, 2); dugmeSes = Mathf.Clamp(EskiInt("tuytop_dugme_ses", 0), 0, 5); SistemOku();
            kaydirma = Mathf.Clamp(EskiInt("tuytop_kaydirma", 1), 0, 2);
            { string dn = Str("tuytop_deneme", ""); denemeGec = dn.IndexOf('g') >= 0; denemeNisan = dn.IndexOf('n') >= 0; denemeCizgi = dn.IndexOf('c') >= 0; nisanKayit = Str("tuytop_nisan", ""); DenemeUygula(); }
            float hk; hizOlcek = float.TryParse(Str("tuytop_hiz_olcek", "0"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out hk) && hk >= HizOlcek.EN_AZ_K && hk <= HizOlcek.EN_COK_K ? hk : 0;
            hizDurum = Mathf.Clamp(EskiInt("tuytop_hiz_durum", hizOlcek > 0 ? 1 : 0), 0, 3); if (hizOlcek > 0 && (hizDurum == 0 || hizDurum == 3)) hizDurum = 1;
            hizPasif.Clear(); foreach (var ps in Str("tuytop_hiz_pasif", "").Split(',')) { float pv; if (float.TryParse(ps, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out pv) && pv > 0 && hizPasif.Count < HizOlcek.PASIF_TAVAN) hizPasif.Add(pv); }
            yazi = Str("tuytop_yazi", "sistem"); if (yazi != "normal" && yazi != "buyuk") yazi = "sistem"; fps = Str("tuytop_fps", "0") == "1";
            int pu; puan = int.TryParse(Str("tuytop_puan", "0"), out pu) ? Mathf.Clamp(pu, 0, Ozet.PUAN_AZAMI) : Ozet.PUAN_AZAMI;
            kariyerModu = Str("tuytop_mod", "s") == "k"; antrenman = Str("tuytop_antrenman", "0") == "1";
            // Dil: HTML navigator.language 'tr' ile başlıyorsa Türkçe, değilse İngilizce. Unity'de sistem dili; ayarda elle seçilirse tuytop_dil.
            // 2026-11-12 inceleme (fikir 12:05 #3): "Sistem" dili. Önce Kaydet her seferinde tuytop_dil yazdığı için ilk açılışın dili kalıcıydı;
            // iOS Ayarlar › Birdie Smash › Dil'den (CFBundleLocalizations en, tr) değiştiren oyuncunun oyunu değişmiyordu. Artık değer yoksa
            // "sistem" sayılır ve SistemOku her dönüşte dili yeniden okur; tr/en yalnız oyuncu çipe dokununca yazılır. Eski oyuncunun kayıtlı
            // tr/en değeri olduğu gibi okunur (sıfırlanmaz, tuytop_* değişmezi); isterse Sistem çipine geçer.
            string dk = Str("tuytop_dil", "sistem"); dilSistem = !L.Gecerli(dk); dil = dilSistem ? SistemDil() : dk;
            var rg = Json.Obj(Json.Parse(Str("tuytop_raket_gor", null)));
            // desen 'tek' | 'iki' (HTML RGOR.desen ile aynı). 2026-10-26: denetim 'capraz' bekliyordu, yazılan değer 'iki' olduğu
            // için "Ana ve çapraz ayrı" seçimi her açılışta 'tek'e dönüyordu; eski 'capraz' kaydı da 'iki' sayılır.
            if (rg != null) foreach (var k in new List<string>(RGOR.Keys)) { string v = Json.Str(rg, k, null); if (k == "desen" && v == "capraz") v = "iki"; if (v != null && (k == "desen" ? v == "tek" || v == "iki" : k == "kafa" ? System.Array.IndexOf(RaketSekil.SIRA, v) >= 0 : k == "saft" ? v == "model" || Vitrin.RAK_RENK.ContainsKey(v) : Vitrin.RAK_RENK.ContainsKey(v))) RGOR[k] = v; }
            gear = new Gear(kayit, wins); gear.kariyerModu = kariyerModu; gelisim = null;   // dağılım yeni kayıttan okunsun (GearHesap)
            // Dolap'tan kaldırılan eşyaların Tüy'ü bir kez geri verilir; not Oyna'da "Tamam"a basılana kadar durur (AnaEkran.IadeKart).
            { int adet, iade = Kozmetik.EmekliIade(gear, out adet); if (iade > 0) PlayerPrefs.SetString(IADE_ANAHTAR, adet + "|" + iade); }   // toplanmaz: iCloud kaydı yerine geçerse iade yeni cüzdanda bir kezdir
            if (gear.renk == "sampiyon" && !sampiyon) gear.renk = "mavi";   // v1 kuralı (forma = Şampiyon), artık renkte
            // Görünüm (karakter): bilinmeyen değer varsayılana düşer; seviyesi düşmüş gibi görünen değer (bozuk XP) silinmez,
            // ekranda Karakter.Oge ile yine geçerli öğeye çözülür.
            var gv = Json.Obj(Json.Parse(Str("tuytop_gorunum", null)));
            if (gv != null) foreach (var k in new List<string>(GORUNUM.Keys)) { string v = Json.Str(gv, k, null); if (v != null && System.Array.Exists(Karakter.Gorunum(k), o => o.id == v)) GORUNUM[k] = v; }
            // Tip ve saç biçimi: kayıtta yoksa varsayılan; varsa sahip sayılır (Kozmetik.Koru: hiçbir seçim elden alınmaz).
            // 2026-11-20: modele taşınan tip (kedi, tavşan, panda, robot, böcek) seçiliyse oyuncu o modele geçer; sahiplikler de taşınır.
            // Seçili model sahip sayılır (Koru): ücretsizken Tüycük seçmiş oyuncu onu kaybetmez. Gerçekçi/Sade veride yok, dokunulmaz.
            string tasinan = Kozmetik.TipModel(gear, gv != null ? Json.Str(gv, Kozmetik.TIP, null) : null);
            if (tasinan != null && ModelVar(tasinan)) model = tasinan;
            if (ModelSecenek(model)) Kozmetik.Koru(gear, Kozmetik.MODEL, model);
            // 2026-12-22: bıyık "yuz" kategorisinden ayrıldı; kayıtlı bıyık seçimi yeni yuvasına geçer (takılı bıyık kaybolmaz).
            if (gv != null) { string y0 = Json.Str(gv, Kozmetik.YUZ, null), b0 = Json.Str(gv, Kozmetik.BIYIK, null); if (Kozmetik.Tasi(ref y0, ref b0)) { gv[Kozmetik.YUZ] = y0; gv[Kozmetik.BIYIK] = b0; } }
            foreach (var k in Kozmetik.KAT) KOZ[k] = Kozmetik.Koru(gear, k, gv != null ? Json.Str(gv, k, Kozmetik.Varsayilan(k)) : Kozmetik.Varsayilan(k));
            // 2026-12-21 (yasin: Sprint III taban model): eski varsayılan saç "Kısa kesim" her oyuncuya kayıtlı (ilk açılışta yazılır), yeni
            // taban saç Sprint. Atlet tipinde Kısa kesim'de duran oyuncu bir kez Sprint'e geçer; Dolap'tan Kısa kesim'e dönebilir, bir daha dokunulmaz.
            if (PlayerPrefs.GetInt("tuytop_sprint_sac", 0) == 0)
            {
                if (model == "oyuncak" && KOZ[Kozmetik.TIP] == "atlet" && KOZ[Kozmetik.SAC] == "kisa" && Kozmetik.Bul(Kozmetik.SAC, "sprint") != null) KOZ[Kozmetik.SAC] = "sprint";
                PlayerPrefs.SetInt("tuytop_sprint_sac", 1);
            }
            // 2026-12-22 (yasin: "Kadın versiyonu da buraya ekle"): Atletik kadın da Sprint'in kadın hali oldu; eski varsayılan At kuyruğu'nda
            // duran kadın oyuncu bir kez Sprint saçına (kadın modelde Sprint'in at kuyruğu) geçer; Dolap'tan geri dönebilir, bir daha dokunulmaz.
            if (PlayerPrefs.GetInt("tuytop_sprint_kadin_sac", 0) == 0)
            {
                if (model == "oyuncak" && KOZ[Kozmetik.TIP] == "kadin" && KOZ[Kozmetik.SAC] == "atkuyrugu" && Kozmetik.Bul(Kozmetik.SAC, "sprint") != null) KOZ[Kozmetik.SAC] = "sprint";
                PlayerPrefs.SetInt("tuytop_sprint_kadin_sac", 1);
            }
            AYK_GOR = gv != null ? Json.Str(gv, "ayk_gor", "taban") : "taban";
            GearHesap();
            Kaydet();
        }
        const string IADE_ANAHTAR = "tuytop_iade_not";
        public static bool IadeNotu(out int adet, out int tuy)
        {
            adet = tuy = 0; var p = PlayerPrefs.GetString(IADE_ANAHTAR, "").Split('|');
            return p.Length == 2 && int.TryParse(p[0], out adet) && int.TryParse(p[1], out tuy) && tuy > 0;
        }
        public static void IadeNotuSil() { PlayerPrefs.DeleteKey(IADE_ANAHTAR); KaydetSonra(); }
        // Ayarlar › Oyuncu görünümü seçenekleri (kimlik, etiket). Sade ve Tüycük yalnız FBX'i build'deyse (Resources) gösterilir.
        // 2026-10-29 Tüycük (yasin: "Oyuncu modellerimi değiştirme" → "yeni 3d model önerin varsa yeni seçenek olarak ekle"):
        // dördüncü seçenek sona eklendi; var olan sıra ve varsayılan "oyuncak" değişmez. Kayıt değeri "tuycuk"; FBX'i olmayan
        // build'de Yukle onu bilinmeyen model gibi oyuncak'a düşürür.
        // 2026-11-20 Hamamböceği (yasin: "eklemlerini bizim uygulamaya uygun hale getirelim"): beşinci seçenek sona eklendi; Tüycük gibi
        // Oyuncak iskeleti, klipleri ve beş ayakkabısı (tool/karakter/maskot.py). Kayıt değeri "hamambocegi".
        // Aynı gün erkek tipi (yasin: "bir erkek hamam böceği ekle renklendir ve oyuna ekle"): ayrı FBX, kayıt değeri "hamambocegi_erkek".
        // Aynı gün kedi, tavşan, panda, robot (yasin: "tümden vücuda çevrilip player modelde yer almalı, toy 3d dışı ücretli"):
        // eski beden tipleri tam gövdeli model oldu; Oyuncak 3B dışındaki modeller Tüy ile alınır (karakter.json modeller, Kozmetik.MODEL).
        public static readonly string[] MODELLER = { "oyuncak", "rocketbox", "sade", "tuycuk", "hamambocegi", "hamambocegi_erkek", "kedi", "tavsan", "panda", "robot" }, MODEL_AD = { "Oyuncak 3B", "Gerçekçi", "Sade", "Tüycük", "Hamamböceği", "Erkek Hamamböceği", "Kedi", "Tavşan", "Panda", "Robot" };
        // Maskot: tek bedenli, Oyuncak iskeletli ve beş ayakkabılı modeller (Tüycük dışındakiler tool/karakter/maskot.py).
        public static bool Maskot(string m) { return m != null && m != "oyuncak" && Kozmetik.Bul(Kozmetik.MODEL, m) != null; }
        // Dolap'ta sunulan modeller = veride satılanlar (2026-11-07'de 4 → 2 inmişti; 2026-11-20 yasin modelleri mağazaya açtı).
        // Gerçekçi ve Sade veride yok: kayıtlı seçim olarak yaşar, yeni oyuncuya sunulmaz.
        public static bool ModelSecenek(string m) { return Kozmetik.Bul(Kozmetik.MODEL, m) != null; }
        public static bool ModelVar(string m)
        {
            // 2026-11-15 (yasin: "kaldır"): Gerçekçi (rocketbox) ve Sade'nin FBX ve dokuları (~15 MB) build'den çıktı; 7 Kasım'dan
            // beri yeni oyuncuya sunulmuyorlardı. Kayıtlı "rocketbox"/"sade" seçimi Yukle'de Oyuncak 3B'ye düşer (dosya yok); beden
            // tipi, saç, renk ve aksesuar seçimleri kayıtta durur ve Oyuncak'ta görünür. Kod yolları kaldı: FBX geri konursa çalışır.
            if (m == "oyuncak") return true;
            if (m != "rocketbox" && m != "sade" && !Maskot(m)) return false; // Tur 2: varlık sınaması küçük <model>_clips.json ile (FBX ile hep birlikte gelir; PlayerView onu da okur): FBX'i
            // yüklemek (ağ + 26 klip, ~2 MB) o modeli seçmeyen oyuncuda da her açılışta Ayar.Yukle'de belleğe alıyordu.
            int v;
            if (!modelVar.TryGetValue(m, out v)) { var js = Resources.Load<TextAsset>("karakter/" + m + "_clips"); v = js != null ? 1 : 0; if (js != null) Resources.UnloadAsset(js); modelVar[m] = v; }
            return v == 1;
        }
        static readonly Dictionary<string, int> modelVar = new Dictionary<string, int>();
        // Beden tipi ve saç biçimi parçaları yalnız oyuncak ailesinin FBX'lerinde (oyuncak_<tip>.fbx) var.
        public static bool VaryantGorunur { get { return model == "oyuncak"; } }
        // 2026-10-27 (yasin: "Gerçekçi de vücut özellikleri değil de sadece aksesuarlar değişmeli"): Gerçekçi'de beden/yüz/saç
        // tek, ama beş ayakkabı modeli (rocketbox.fbx ayk_<varlik>__ayakkabi) ve şort ağı var. Sade'de şort ağı var, ayakkabı
        // modeli yok (renk taban parçasında görünür). Oyuncak'ta şort gövde atlasında: şort rengi orada görünmez, sunulmaz.
        // Tüycük (2026-10-29) Oyuncak'ın beş ayakkabı parçasını aynı ayak kemikleriyle taşır: model görünür. Şortu yok (tek parça gövde).
        public static bool AykModelGorunur { get { return model == "oyuncak" || model == "rocketbox" || Maskot(model); } }
        public static bool SortGorunur { get { return model == "rocketbox" || model == "sade"; } }
        // 2026-11-10 oyuncu gelişimi (Core/Gelisim): GS = ekipman + tarz + gelişim. GSE yalnız ekipman kalır (Atölye çubukları
        // ekipmanı anlatır); gelişimin payı kendi sayfasında yüzdeyle yazılır. Eşit şartlarda ekipman seviyesi gibi etkisiz.
        // 2026-11-11: Atölye çubukları ekipman çubuğunun ucuna gelişimin payını ayrı tonla ekler (GelisimCubuk); GSE yine
        // yalnız ekipman, yani ekipman karşılaştırmaları (yükseltme önizlemesi, model kartı) değişmez.
        public static int[] GelisimCubuk() { return Gelisim.CubukPayi(GSE, gelisim, gear == null || (gear.eko.esit && !kariyerModu)); }
        public static void GearHesap()
        {
            gear.kariyerModu = kariyerModu; GSE = gear.Hesap();
            if (gelisim == null) gelisim = Gelisim.Oku(Str(Gelisim.ANAHTAR, null), gear.Seviye());
            GS = Gelisim.Uygula(Karakter.Uygula(GSE, Tarz), gelisim, gear.eko.esit && !kariyerModu); AldatmaKur();
        }
        public static int[] gelisim;
        public static int GelisimBos { get { return gear == null || gelisim == null ? 0 : Gelisim.Bos(gelisim, gear.Seviye()); } }
        public static bool GelisimVer(int dal) { if (!Gelisim.Ver(gelisim, dal, gear.Seviye())) return false; GelisimYaz(); return true; }
        public static bool GelisimGeriAl(int dal) { if (!Gelisim.GeriAl(gelisim, dal)) return false; GelisimYaz(); return true; }
        // 2026-12-05 inceleme (fikir 12:09 #6): Gelişim'de basılı tutarken (~14 adım/sn) her adım dizge + SetString + tam GearHesap
        // yapıyordu. Tutma sırasında yalnız dizi değişir (sayfa yalnız gelisim dizisini okur, GS'yi okuyan yüzey açık değil);
        // yazım ve hesap bırakınca (GelisimTutmaBitti) ya da uygulama arka plana giderken (Kaydet) bir kez.
        public static bool gelisimTutuluyor; static bool gelisimKirli;
        public static void GelisimTutmaBitti() { gelisimTutuluyor = false; if (gelisimKirli) GelisimYaz(); }
        static void GelisimYaz() { if (gelisimTutuluyor) { gelisimKirli = true; return; } gelisimKirli = false; try { PlayerPrefs.SetString(Gelisim.ANAHTAR, Gelisim.Yaz(gelisim)); } catch { } KaydetSonra(); GearHesap(); }
        // Aldatıcı vuruşlar (2026-10-26, Core/Aldatma): seviye kapısı maça buradan gider (her maç kurulumunda GearHesap çağrılır);
        // ilk fırsat açıklaması bir kez gösterilir, görülenler ilerleme kaydında (tuytop_ilerleme.aldatmaGor).
        static void AldatmaKur()
        {
            Match.OyuncuSv = gear.Seviye(); if (ilerleme == null) return;
            Match.HileGorulen.Clear(); foreach (var id in ilerleme.AldatmaGorulen) Match.HileGorulen.Add(id);
            Match.HileGorulduKaydet = id => { ilerleme.AldatmaGor(id); PlayerPrefs.SetString(Ilerleme.ANAHTAR, ilerleme.Yaz()); };
        }
        // Geçerli oyun tarzı: kayıttaki tarz, seviyesi geldiyse (Core/Karakter.Gecerli).
        public static string Tarz { get { return Karakter.Gecerli(ilerleme != null ? ilerleme.Tarz : "dengeli", gear != null ? gear.Seviye() : 1); } }
        // Görünüm öğesinin rengi (null = modelin kendi rengi). Seviyesi gelmemiş öğe görünmez (varsayılan).
        // Forma deseni açık mı (2026-11-21): kumaş görünüşü o kumaşa sahip olunca, diğerleri seviyeyle.
        public static bool DesenAcik(GorunumOge o) { return o != null && (o.kumas != null ? gear != null && gear.Sahip("kumas", o.kumas) : gear == null || o.sv <= gear.Seviye()); }
        // Desen yalnız ayrı forma ağı olan modelde görünür (Tüycük'ün forması tüy gövdesi).
        public static bool DesenGorunur { get { return model != "tuycuk"; } }
        public static string GorunumRenk(string kat)
        {
            string id; if (!GORUNUM.TryGetValue(kat, out id)) return null; var o = Karakter.Oge(kat, id);
            return o != null && (gear == null || o.sv <= gear.Seviye()) ? o.renk : null;
        }
        // Seçili saç boyası parlıyor mu (mistik boyalar; seviyesi gelmemişse GorunumRenk gibi yok sayılır).
        public static bool SacParla { get { string id; if (!GORUNUM.TryGetValue("sac", out id)) return false; var o = Karakter.Oge("sac", id); return o != null && o.parla && o.renk != null && (gear == null || o.sv <= gear.Seviye()); } }
        // Seçili raket kaplaması ışın mı (parla = ışın; seviyesi gelmemişse yok sayılır).
        public static bool KaplamaIsin { get { string id; if (!GORUNUM.TryGetValue("kaplama", out id)) return false; var o = Karakter.Oge("kaplama", id); return o != null && o.parla && o.renk != null && (gear == null || o.sv <= gear.Seviye()); } }
        // Menüde ertelenen kayıt (2026-11-15 inceleme, fikir 22:05 #1; yasin 15 Kas "takılma olmamalı"): Dolap/Ayarlar/Gelişim'de
        // her dokunuş tam kayıt (ilerleme + görünüş JSON'ları, GearYaz/EkoYaz) ve senkron PlayerPrefs.Save ödüyordu; çip çipe hızlı
        // dokunan oyuncu her seferinde tek kare kaybediyordu. Kozmetik seçim, ayar, gelişim puanı ve sahip olunan eşyayı takma artık
        // yalnız kirli bayrağı koyar; GameRoot.Update son dokunuştan KAYIT_GECIK sonra (menüde) ya da sayı arasında (maçta) TEK kez
        // yazar, arka plana geçiş (OnApplicationPause) beklemeden yazar. Satın alma, yükseltme, Tüy, IAP, ödül ve maç başlangıcı
        // eskisi gibi hemen Kaydet() çağırır (ekonomi güvenliği): kayıp penceresi en çok KAYIT_GECIK ve yalnız görünüş/ayar.
        public const float KAYIT_GECIK = .6f;
        public static bool KayitKirli { get; private set; }
        public static bool DiskKirli;   // PrefsKayit.Set yazdı, kare sonunda tek PlayerPrefs.Save bekliyor (GameRoot.LateUpdate)
        public static float KayitT { get; private set; }
        public static void KaydetSonra() { KayitKirli = true; KayitT = Time.unscaledTime + KAYIT_GECIK; }
        public static void Kaydet()
        {
            KayitKirli = false;
            if (gelisimKirli) { gelisimKirli = false; try { PlayerPrefs.SetString(Gelisim.ANAHTAR, Gelisim.Yaz(gelisim)); } catch { } GearHesap(); }
            if (ilerleme != null) { kariyer = ilerleme.Tur1Gecilen(); PlayerPrefs.SetString(Ilerleme.ANAHTAR, ilerleme.Yaz()); }
            kayit.Set("tuytop_v2", Json.Write(new Dictionary<string, object> { { "rally", (double)bestRally }, { "wins", (double)wins }, { "kariyer", (double)kariyer }, { "gorev", (double)gorev }, { "sampiyon", sampiyon } }));
            PlayerPrefs.SetString("tuytop_len", "len" + target); PlayerPrefs.SetString("tuytop_saha", saha); PlayerPrefs.SetString("tuytop_hizli_rakip", hizliRakip ?? ""); PlayerPrefs.SetString("tuytop_model", model); PlayerPrefs.SetString("tuytop_kamera", kamera);
            PlayerPrefs.SetString("tuytop_mod", kariyerModu ? "k" : "s"); if (antrenman) PlayerPrefs.SetString("tuytop_antrenman", "1");
            PlayerPrefs.SetString("tuytop_el", solak ? "sol" : "sag"); PlayerPrefs.SetInt("tuytop_zorluk", zorluk); PlayerPrefs.SetInt("tuytop_hareket", hareket); PlayerPrefs.SetInt("tuytop_easy", easy ? 1 : 0); PlayerPrefs.SetInt("tuytop_reduce", reduceSecim ? 1 : 0); PlayerPrefs.SetInt("tuytop_ses", ses ? 1 : 0); PlayerPrefs.SetInt("tuytop_muzik", muzik ? 1 : 0); PlayerPrefs.SetInt("tuytop_muzik_az", muzikAz ? 1 : 0); PlayerPrefs.SetInt("tuytop_titresim", titresim ? 1 : 0); PlayerPrefs.SetInt("tuytop_seyirci", seyirci); PlayerPrefs.SetInt("tuytop_dugme_ses", dugmeSes); PlayerPrefs.SetInt("tuytop_kaydirma", kaydirma); PlayerPrefs.SetString("tuytop_hiz_olcek", hizOlcek > 0 ? hizOlcek.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) : "0"); PlayerPrefs.SetInt("tuytop_hiz_durum", hizDurum); { var hb = new System.Text.StringBuilder(); foreach (var hv in hizPasif) { if (hb.Length > 0) hb.Append(','); hb.Append(hv.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)); } PlayerPrefs.SetString("tuytop_hiz_pasif", hb.ToString()); } if (kosIpucu) PlayerPrefs.SetInt("tuytop_kos_ipucu", 1);
            PlayerPrefs.SetString("tuytop_dil", dilSistem ? "sistem" : dil); PlayerPrefs.SetString("tuytop_puan", puan.ToString()); PlayerPrefs.SetString("tuytop_yazi", yazi); PlayerPrefs.SetString("tuytop_fps", fps ? "1" : "0");
            var rg = new Dictionary<string, object>(); foreach (var kv in RGOR) rg[kv.Key] = kv.Value; PlayerPrefs.SetString("tuytop_raket_gor", Json.Write(rg));
            var gv = new Dictionary<string, object>(); foreach (var kv in GORUNUM) gv[kv.Key] = kv.Value; foreach (var kv in KOZ) gv[kv.Key] = kv.Key == denemeKat ? denemeEski : kv.Value; gv["ayk_gor"] = AYK_GOR; PlayerPrefs.SetString("tuytop_gorunum", Json.Write(gv));
            if (gear != null) { gear.GearYaz(); gear.EkoYaz(); }
            PlayerPrefs.Save(); DiskKirli = false;
        }
    }
}
