// Tüy dükkânı (2026-11-01, yasin: "paywall ile tüy aldırma ya da IAP altyapısı düşünmeliyiz, sınırımız olmayacak"; karar
// kartı: önce iCloud). Gerçek parayla yalnız Tüy satılır (tüketilen ürün). Rastgele sandık, süreli teklif, geri sayım yok;
// fiyat hep mağazanın yerel fiyatıyla gösterilir (Game/Magaza.cs, StoreKit). Bu dosya saf mantıktır, BotMac'te sınanır.
//
// Defter (tuytop_satin, buluta da gider): işlenmiş işlem kimlikleri ve toplam satın alınan Tüy. StoreKit bir işlemi
// uygulama kapanıp açılınca yeniden teslim edebilir; aynı kimlik ikinci kez Tüy vermez. "toplam" bulut kararında kullanılır:
// başka cihazda satın alınmış Tüy, XP aynı olsa da kaybolmasın (Core/BulutKayit).
// 2026-12-31: paketten gelen Tüy yalnız görünüm içindir (Gear.Ekonomi.satin). "gorunum" = toplam'ın bu kural geldikten sonra
// alınan kısmı; bulut birleşmesi yalnız onu görünüm Tüy'ü sayar, eskiden alınmış Tüy eskisi gibi her yerde geçer.
// 2027-01-01: "mik" = işlem başına Tüy (bu sürümden sonraki alımlar). Yalnız toplamlara bakan birleşme, iki cihaz birbirinden habersiz
// alım yapınca (1.000 + 1.000, iki toplam da 1.000) bir alımı yutuyordu: parayla alınmış Tüy kaybolmasın (BulutKayit.SatinBirlestir).
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public class TuyPaketi { public string id, ad; public int tuy, ek; }   // ek: tabana göre bonus yüzdesi (kartta "+%17")

    public static class TuyDukkan
    {
        public const string ANAHTAR = "tuytop_satin";
        // Ürün kimlikleri App Store Connect'te birebir aynı yazılır (YAPMAN_GEREKENLER.md). Sıra = dükkândaki sıra.
        public static readonly TuyPaketi[] PAKETLER =
        {
            new TuyPaketi { id = "com.birdiesmash.app.tuy1000", ad = "Bir avuç Tüy", tuy = 1000, ek = 0 },
            new TuyPaketi { id = "com.birdiesmash.app.tuy3500", ad = "Tüy kesesi", tuy = 3500, ek = 17 },
            new TuyPaketi { id = "com.birdiesmash.app.tuy8000", ad = "Tüy sandığı", tuy = 8000, ek = 35 },
            new TuyPaketi { id = "com.birdiesmash.app.tuy20000", ad = "Tüy hazinesi", tuy = 20000, ek = 68 },
        };
        // Reklamsız (2026-11-08, geliştirme thread'i kararı 7 Kas 20:24; ekonomi/iap_ve_skin_plani_2026-11.md §3): tek seferlik,
        // tüketilmeyen ürün. Yalnız menü reklam şeridini kaldırır; Tüy/XP vermez, ödüllü reklam isteyene açık kalır. Sahiplik aynı
        // defterde ("reklamsiz": 1), böylece iCloud birleştirmesi onu da taşır; eski sürüm alanı tanımaz, okurken yok sayar.
        public const string REKLAMSIZ = "com.birdiesmash.app.reklamsiz";
        public static TuyPaketi Bul(string id) { foreach (var p in PAKETLER) if (p.id == id) return p; return null; }

        public class Defter
        {
            public readonly HashSet<string> islem = new HashSet<string>(); public int toplam, gorunum; public bool reklamsiz;
            public readonly SortedDictionary<string, int> mik = new SortedDictionary<string, int>(System.StringComparer.Ordinal);
            public static Defter Oku(string s)
            {
                var d = new Defter(); var o = Json.Obj(Json.Parse(s)); if (o == null) return d;
                d.toplam = (int)Json.Num(o, "toplam", 0); d.gorunum = (int)Json.Num(o, "gorunum", 0); d.reklamsiz = Json.Num(o, "reklamsiz", 0) > 0; object l;
                if (o.TryGetValue("islem", out l) && l is List<object>) foreach (var x in (List<object>)l) if (x is string) d.islem.Add((string)x);
                var mk = Json.Obj(o.ContainsKey("mik") ? o["mik"] : null); if (mk != null) foreach (var kv in mk) if (kv.Value is double && (double)kv.Value > 0) d.mik[kv.Key] = (int)(double)kv.Value;
                return d;
            }
            public string Yaz()
            {
                var l = new List<object>(); foreach (var x in islem) l.Add(x); l.Sort((p, q) => string.CompareOrdinal((string)p, (string)q));
                var o = new Dictionary<string, object> { { "toplam", (double)toplam }, { "islem", l } };
                if (gorunum > 0) o["gorunum"] = (double)gorunum;
                if (mik.Count > 0) { var mo = new Dictionary<string, object>(); foreach (var kv in mik) mo[kv.Key] = (double)kv.Value; o["mik"] = mo; }
                if (reklamsiz) o["reklamsiz"] = 1.0;   // yalnız alındıysa: almayanın defteri eski biçimde kalır
                return Json.Write(o);
            }
        }

        // Satın alınan paketi teslim eder: Tüy cüzdana, işlem deftere. Dönüş: verilen Tüy (0 = bilinmeyen ürün ya da tekrar).
        // Kayıt: cüzdan EkoYaz ile, defter kayit'a; çağıran ardından buluta yazar.
        public static int Teslim(Gear g, IKayit k, string urun, string islemKimligi)
        {
            if (urun == REKLAMSIZ) { ReklamsizTeslim(k, islemKimligi); return 0; }
            var p = Bul(urun); if (p == null || g == null) return 0;
            var d = Defter.Oku(k.Get(ANAHTAR)); string kim = string.IsNullOrEmpty(islemKimligi) ? null : islemKimligi;
            if (kim != null && d.islem.Contains(kim)) return 0;
            g.eko.tuy += p.tuy; g.eko.satin += p.tuy; g.EkoYaz();
            if (kim != null) { d.islem.Add(kim); d.mik[kim] = p.tuy; } d.toplam += p.tuy; d.gorunum += p.tuy; k.Set(ANAHTAR, d.Yaz());
            return p.tuy;
        }
        public static int Toplam(string defter) { return Defter.Oku(defter).toplam; }
        // Reklamsız sahipliğini yazar (satın alma, geri yükleme ya da mağaza makbuzu). Dönüş: yeni mi işaretlendi.
        public static bool ReklamsizTeslim(IKayit k, string islemKimligi)
        {
            var d = Defter.Oku(k.Get(ANAHTAR)); bool yeni = !d.reklamsiz; d.reklamsiz = true;
            if (!string.IsNullOrEmpty(islemKimligi)) d.islem.Add(islemKimligi);
            k.Set(ANAHTAR, d.Yaz()); return yeni;
        }
        public static bool Reklamsiz(string defter) { return Defter.Oku(defter).reklamsiz; }
    }
}
