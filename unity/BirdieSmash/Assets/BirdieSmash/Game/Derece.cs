// Dereceli maç kaydı (2026-11-27, yasin: "ranka göre rakip bul, skor ve rank listesi"): Core/Lig'in Glicko-2 + kupa + lig
// yapısı artık oyuna bağlı. Durum yerelde (PlayerPrefs "tuytop_lig", Lig.Yaz biçimi); asıl doğrulama (iki tarafın sonucunu
// sunucuda eşleştirme) Cloud Code ile sonraki dilim. Bu yüzden skor listesi şimdilik doğrulanmamış sayılır (ArkadasUgs.cs notu).
// İlk 5 maç yerleştirme: kupa gösterilmez, gizli puan oturur (Lig.YERLESTIRME).
// 2026-12-14 sezon (Core/Sezon): Ben ilk okunduğunda ve her maç sonu sezon denetlenir; sezon bittiyse kupa %60'a iner, en
// yüksek lige göre Tüy cüzdana eklenir ve "geçen sezon" notu Çevrimiçi sayfası açılana kadar bekler (SezonNotu).
// Kayıt iCloud görüntüsünde (BulutKayit.METIN); buluttan yeni lig gelince Bulut.Esitle/Yaz Unut() çağırır.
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
        static LigDurum ben;
        public static LigDurum Ben { get { if (ben == null) { ben = Lig.Oku(PlayerPrefs.GetString(ANAHTAR, "")); SezonDenetle(); } return ben; } }
        // Önbelleği bırakır (bulut ligi yerele yazınca): sonraki okuma PlayerPrefs'ten.
        public static void Unut() { ben = null; }

        // Sezon bitti mi (Core/Sezon.Denetle). Ödül Ayar.gear yüklüyse verilir; değilse sezon ilerletilmez, sonraki okumada denenir.
        static void SezonDenetle()
        {
            if (ben == null) return;
            if (ben.sezon >= 0 && ben.sezon < Sezon.No(System.DateTime.UtcNow) && Ayar.gear == null) return;
            var d = Sezon.Denetle(ben, System.DateTime.UtcNow); if (!d.degisti) return;
            if (d.tuy > 0) { Ayar.gear.eko.tuy += d.tuy; Ayar.gear.EkoYaz(); PlayerPrefs.SetString(KATLA_ANAHTAR, d.biten + ";" + d.tuy); }
            else if (d.biten >= 0) PlayerPrefs.DeleteKey(KATLA_ANAHTAR);   // ödülsüz biten sezon: eski katlama hakkı da biter
            if (d.biten >= 0 && (ben.Yerlesti || d.tuy > 0)) { PlayerPrefs.SetString(NOT_ANAHTAR, d.biten + ";" + d.rozet + ";" + d.tuy); oturumNot = null; }   // hiç yerleşmemişe not yok
            PlayerPrefs.SetString(ANAHTAR, Lig.Yaz(ben)); Ayar.KaydetSonra();
            if (d.biten >= 0 && ben.Yerlesti) UgsSira.Gonder(ben.kupa);   // sıralama listesi "son skor": kesilen kupa görünsün (bulut maç sonu/arka planda yazılır)
        }

        // Geçen sezonun sonucu: lig adı (rozet yoksa null) ve Tüy. Goruldu() kalıcı notu siler ama bu oturumda Çevrimiçi sayfası
        // yeniden kurulsa da (UgsKur sık çağrılır) not durur; gorulenDahil false iken (Oyna çipi) yalnız görülmemiş not sayılır.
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

        // Maç bitti: sonucu işler, görünen kupa farkını döner (yerleşmede 0).
        public static int Uygula(bool kazandi, OyuncuKarti rakip)
        {
            SezonDenetle();   // menü açıkken sezon döndüyse maç yeni sezona yazılsın
            int fark = Lig.Sonuc(Ben, Rakip(rakip), kazandi);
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
