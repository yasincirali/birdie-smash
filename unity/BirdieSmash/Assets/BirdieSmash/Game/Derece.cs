// Dereceli maç kaydı (2026-11-27, yasin: "ranka göre rakip bul, skor ve rank listesi"): Core/Lig'in Glicko-2 + kupa + lig
// yapısı artık oyuna bağlı. Durum yerelde (PlayerPrefs "tuytop_lig", Lig.Yaz biçimi); asıl doğrulama (iki tarafın sonucunu
// sunucuda eşleştirme) Cloud Code ile sonraki dilim. Bu yüzden skor listesi şimdilik doğrulanmamış sayılır (ArkadasUgs.cs notu).
// İlk 5 maç yerleştirme: kupa gösterilmez, gizli puan oturur (Lig.YERLESTIRME).
// 2026-12-14 sezon (Core/Sezon): Ben ilk okunduğunda ve her maç sonu sezon denetlenir; sezon bittiyse kupa %60'a iner, en
// yüksek lige göre Tüy cüzdana eklenir ve "geçen sezon" notu Çevrimiçi sayfası açılana kadar bekler (SezonNotu).
// Kayıt iCloud görüntüsünde (BulutKayit.METIN); buluttan yeni lig gelince Bulut.Esitle/Yaz Unut() çağırır.
// 2026-12-14 bekleyen yenilgi (profil değerlendirmesi C5, yasin: "Bu eksiklerimi hepsini düzeltelim"): dereceli maç başlarken
// yerel bir kayıt yazılır (BEKLEYEN, hemen diske); maç normal biterse Uygula onu siler. Uygulamayı kapatıp maçı yarıda bırakan
// (ya da telefonu kapanan) oyuncunun kaydı kalır: bir sonraki açılışta o maç yenilgi işlenir ve lig kartı bir kez söyler. Neden
// gerekli: uygulama kapanınca kendi telefonunda sonuç hiç yazılmıyordu, kaybeden kupasını koruyordu. Cihaza özel, buluta gitmez.
using BirdieSmash.Core;
using UnityEngine;

namespace BirdieSmash.Game
{
    public static class Derece
    {
        const string ANAHTAR = Lig.ANAHTAR;
        // 2026-12-14 sezon ödülünü katlama (reklam paketi 3): sezon sonunda Tüy alan oyuncu bir sonraki sezon bitene kadar bir kez
        // reklam izleyip aynı miktarı (+%100) daha alabilir. Yerel: "bitenSezon;tuy"; izlenince ya da yeni sezon ödülüyle silinir.
        const string KATLA_ANAHTAR = "tuytop_sezon_katla";
        public static int SezonKatlaTuy { get { var p = PlayerPrefs.GetString(KATLA_ANAHTAR, "").Split(';'); int t; return p.Length >= 2 && int.TryParse(p[1], out t) && t > 0 ? t : 0; } }
        public static void SezonKatlandi() { PlayerPrefs.DeleteKey(KATLA_ANAHTAR); Ayar.KaydetSonra(); }
        const string NOT_ANAHTAR = "tuytop_sezon_not";   // yerel, buluta gitmez: "bitenSezon;rozetLig;tuy" (bir kez gösterilir)
        const string BEKLEYEN = "tuytop_lig_bekleyen";   // yerel: yarıda kalan dereceli maçın rakip kupası (dosya başı 2026-12-14)
        static LigDurum ben; static bool bekleyenBakildi; static int yarimFark = int.MinValue;
        public static LigDurum Ben { get { if (ben == null) { ben = Lig.Oku(PlayerPrefs.GetString(ANAHTAR, "")); SezonDenetle(); BekleyenDenetle(); } return ben; } }
        // Önbelleği bırakır (bulut ligi yerele yazınca): sonraki okuma PlayerPrefs'ten.
        public static void Unut() { ben = null; }

        // Sezon bitti mi (Core/Sezon.Denetle). Ödül Ayar.gear yüklüyse verilir; değilse sezon ilerletilmez, sonraki okumada denenir.
        static void SezonDenetle()
        {
            if (ben == null) return;
            if (ben.sezon >= 0 && ben.sezon < Sezon.No(System.DateTime.UtcNow) && Ayar.gear == null) return;
            var d = Sezon.Denetle(ben, System.DateTime.UtcNow); if (!d.degisti) return;
            // 2026-12-19 kalıcı sezon rozeti (Core/Koleksiyon.RozetEkle): Tüy ödülüyle aynı EkoYaz'da, aynı kayıtta (iki kez yazılmaz).
            if (d.rozet >= 0 && d.biten >= 0 && Koleksiyon.RozetEkle(Ayar.gear, d.biten, d.rozet) && d.tuy <= 0) Ayar.gear.EkoYaz();
            if (d.tuy > 0) { Ayar.gear.eko.tuy += d.tuy; Ayar.gear.EkoYaz(); PlayerPrefs.SetString(KATLA_ANAHTAR, d.biten + ";" + d.tuy); }
            else if (d.biten >= 0) PlayerPrefs.DeleteKey(KATLA_ANAHTAR);   // ödülsüz biten sezon: eski katlama hakkı da biter
            if (d.biten >= 0 && (ben.Yerlesti || d.tuy > 0)) { PlayerPrefs.SetString(NOT_ANAHTAR, d.biten + ";" + d.rozet + ";" + d.tuy); oturumNot = null; }   // hiç yerleşmemişe not yok
            PlayerPrefs.SetString(ANAHTAR, Lig.Yaz(ben)); Ayar.KaydetSonra();
            if (d.biten >= 0 && ben.Yerlesti) UgsSira.Gonder(ben.kupa);   // sıralama listesi "son skor": kesilen kupa görünsün (bulut maç sonu/arka planda yazılır)
        }

        // Dereceli maç kuruldu (GameRoot.OnlineMacKur): sonuç yazılmadan uygulama kapanırsa sonraki açılışta yenilgi.
        public static void MacBasladi(OyuncuKarti rakip)
        {
            var _ = Ben;   // önce bekleyen denetimi bu süreçte yapılsın: yeni kayıt aynı oturumda yenilgi sayılmasın
            PlayerPrefs.SetString(BEKLEYEN, (rakip != null ? rakip.kupa : -1).ToString()); PlayerPrefs.Save();
        }
        // Süreç başına bir kez (Unut sonrası yeniden okuma yeniden işlemez): önceki oturumdan kalan kayıt yenilgi olur.
        static void BekleyenDenetle()
        {
            if (bekleyenBakildi) return; bekleyenBakildi = true;
            if (!PlayerPrefs.HasKey(BEKLEYEN)) return;
            int k; if (!int.TryParse(PlayerPrefs.GetString(BEKLEYEN, ""), out k)) k = -1;
            PlayerPrefs.DeleteKey(BEKLEYEN);
            yarimFark = Lig.Sonuc(ben, Rakip(new OyuncuKarti { kupa = k }), false);
            PlayerPrefs.SetString(ANAHTAR, Lig.Yaz(ben)); Ayar.KaydetSonra();
        }
        // Lig kartının tek seferlik notu: yarıda kalan maç yenilgi sayıldı (fark yerleşmede 0).
        public static string YarimNot()
        {
            if (yarimFark == int.MinValue) return null;
            return Ben.Yerlesti && yarimFark != 0 ? L.T("Yarıda kalan dereceli maçın yenilgi sayıldı: {0} kupa.", "−" + System.Math.Abs(yarimFark)) : L.T("Yarıda kalan dereceli maçın yenilgi sayıldı.");
        }
        public static void YarimNotGoruldu() { yarimFark = int.MinValue; }

        // Geçen sezonun sonucu: lig adı (rozet yoksa null) ve Tüy. Goruldu() kalıcı notu siler ama bu oturumda Çevrimiçi sayfası
        // yeniden kurulsa da (SalonYenile sık çağrılır) not durur; gorulenDahil false iken (Oyna çipi) yalnız görülmemiş not sayılır.
        static string oturumNot;
        public static bool SezonNotu(out string lig, out int tuy, bool gorulenDahil = true)
        {
            lig = null; tuy = 0; if (Ben == null) return false;
            string s = PlayerPrefs.GetString(NOT_ANAHTAR, ""); if (string.IsNullOrEmpty(s) && gorulenDahil) s = oturumNot; if (string.IsNullOrEmpty(s)) return false;
            var p = s.Split(';'); int r, t; if (p.Length < 3 || !int.TryParse(p[1], out r) || !int.TryParse(p[2], out t)) { PlayerPrefs.DeleteKey(NOT_ANAHTAR); oturumNot = null; return false; }
            if (r >= 0 && r < Lig.LIGLER.Length) lig = Lig.LIGLER[r].ad; tuy = t; return true;
        }
        public static void SezonNotuGoruldu()
        {
            if (!PlayerPrefs.HasKey(NOT_ANAHTAR)) return;
            oturumNot = PlayerPrefs.GetString(NOT_ANAHTAR, ""); PlayerPrefs.DeleteKey(NOT_ANAHTAR); Ayar.KaydetSonra();
        }

        // Geri sayım metni: "12 gün", son gün "5 sa", son saat "40 dk".
        public static string SezonKalan()
        {
            var k = Sezon.Kalan(System.DateTime.UtcNow);
            if (k.TotalDays >= 1) return L.T("{0} gün", (int)System.Math.Ceiling(k.TotalDays));
            if (k.TotalHours >= 1) return L.T("{0} sa", (int)System.Math.Ceiling(k.TotalHours));
            return L.T("{0} dk", System.Math.Max(1, (int)System.Math.Ceiling(k.TotalMinutes)));
        }
        // Bu sezon şimdiye kadar hak edilen sezon sonu ödülü (yerleşip bu sezon dereceli oynamadıysa 0).
        public static int SezonOdulu { get { return Ben.Yerlesti ? Sezon.Odul(Ben.enYuksekLig) : 0; } }
        public static int Puan { get { return (int)System.Math.Round(Ben.r); } }                // eşleştirme anahtarı: gizli puan
        public static int Kupa { get { return Ben.Yerlesti ? Ben.kupa : -1; } }                 // -1: yerleşmemiş
        public static string LigAdi { get { return Ben.Yerlesti ? L.T(Lig.Ad(Ben.kupa)) : L.T("Yerleşme maçları {0}/{1}", Ben.mac, Lig.YERLESTIRME); } }

        // Rakip kartından rakibin Glicko durumunu kurar: kupa gizli puanın izdüşümü (Lig.Sonuc'taki kupa=(r-1200)*1.2 tersi), belirsizlik orta.
        static LigDurum Rakip(OyuncuKarti k)
        {
            var r = new LigDurum();
            if (k != null && k.kupa >= 0) { r.r = 1200 + k.kupa / 1.2; r.rd = 120; }
            return r;
        }

        // Maçtan önce: bu rakibe karşı kazanınca eklenecek, kaybedince gidecek kupa (Uygula ile aynı hesap; lig tabanının altına inilmez).
        // Yerleşme maçında kupa yazılmadığı için false.
        public static bool Beklenen(OyuncuKarti rakip, out int kazanc, out int kayip)
        {
            kazanc = kayip = 0; if (!Ben.Yerlesti) return false; var r = Rakip(rakip);
            kazanc = Lig.KupaFarki(Ben, r, true); kayip = Ben.kupa - System.Math.Max(Ben.taban, Ben.kupa + Lig.KupaFarki(Ben, r, false)); return true;
        }

        // Maç bitti: sonucu işler, görünen kupa farkını döner (yerleşmede 0).
        // 2026-12-19 dereceli maç sonu anı (gelişim belgesi madde 8; Core/LigAni, çizim Game/HudDerece.cs): son Uygula'nın önce/sonra
        // durumu. Maç sonu kartı okur; sonraki maç kurulunca GameRoot sıfırlar.
        public static LigAni SonAni;
        public static int Uygula(bool kazandi, OyuncuKarti rakip)
        {
            SezonDenetle();   // menü açıkken sezon döndüyse maç yeni sezona yazılsın
            PlayerPrefs.DeleteKey(BEKLEYEN);   // maç bitti: yarıda kalmadı
            bool yerOnce = Ben.Yerlesti; int kupaOnce = Ben.kupa;
            int fark = Lig.Sonuc(Ben, Rakip(rakip), kazandi);
            SonAni = LigAni.Kur(yerOnce, kupaOnce, Ben, fark);
            PlayerPrefs.SetString(ANAHTAR, Lig.Yaz(Ben)); Ayar.KaydetSonra();
            UgsSira.Gonder(Ben.kupa);   // 2026-11-28 (yasin: "leaderboard tüm online oynayan insanlara göre olmalı"): yerleşmede de yazılır (kupa 0), liste ilk maçtan itibaren herkesi gösterir
            return fark;
        }

        public static string Ozet(int fark)
        {
            if (!Ben.Yerlesti) return L.T("Yerleşme maçı {0}/{1}", Ben.mac, Lig.YERLESTIRME);
            return (fark >= 0 ? "+" : "−") + System.Math.Abs(fark) + " " + L.T("kupa") + " · " + L.T(Lig.Ad(Ben.kupa));
        }
    }
}
