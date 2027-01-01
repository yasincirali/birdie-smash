// Bulut kaydı (2026-11-01, yasin: "paywall ile tüy aldırma ya da IAP altyapısı düşünmeliyiz"). Tüy paketi tüketilen
// (consumable) üründür: Apple onu geri yüklemez. Kayıt yalnız telefonda kalırsa uygulamayı silen oyuncu parayla aldığı
// Tüy'ü kaybeder. Bu yüzden ilerleme anahtarları iCloud anahtar-değer deposuna tek bir anlık görüntü olarak yansıtılır
// (Game/Bulut.cs + Plugins/iOS/BirdieBulut.mm). Bu dosya saf karar mantığıdır; BotMac'te sınanır.
//
// Ne gider: yalnız ilerleme ve sahiplik (ekonomi, ekipman, ilerleme, kariyer, görünüm, kombinler, rekorlar). Cihaz
// tercihleri (ses, müzik, hareketi azalt, yazı boyu, kamera, dil, FPS) gitmez: her cihazın kendi ayarıdır.
//
// Karar kuralı (geri ödeme açığı olmadan): ilerleme yalnız artar, o yüzden ölçü XP'dir.
//   · Yerelde ekonomi kaydı yoksa (yeni kurulum ya da silinip yeniden kurulmuş) ve bulutta görüntü varsa → buluttan yükle.
//   · Bulutun XP'si yereldekinden büyükse (başka cihazda oynandı) → buluttan yükle.
//   · Yerel kazanır ama bulutta yerelin bilmediği satın alma işlemleri varsa (başka cihazda alındı) → Birlestir: o işlemlerin
//     Tüy'ü yerel cüzdana eklenir, defterler birleşir; yerel ilerlemenin geri kalanı korunur.
//   · Diğer her durumda yerel kazanır ve buluta yazılır. Tüy'e bakılmaz: aynı XP'de bulutta daha çok Tüy olması,
//     oyuncunun yerelde harcadığı anlamına gelir; buluttan yüklemek harcamayı geri verirdi.
//   · Lig (tuytop_lig, 2026-12-14) kendi ölçüsüyle seçilir (LigSec): dereceli maç XP vermez (GameRoot.EndMatchOnline), o yüzden
//     yalnız online oynanan cihazda XP ölçüsü ligin hangi kopyasının yeni olduğunu söyleyemez. Ölçü oynanan dereceli maç sayısı
//     (mac; yalnız artar, sezon sonu da düşürmez), eşitse sezon; yine eşitse yerel. Görüntünün geri kalanı XP kuralıyla gelir.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public static class BulutKayit
    {
        public const string BULUT_ANAHTAR = "kayit";
        public static readonly string[] METIN = { "tuytop_v2", "tuytop_gear", "tuytop_ekonomi", "tuytop_ilerleme", "tuytop_raket_gor", "tuytop_gorunum",
            "tuytop_antrenman", "tuytop_basarim", "tuytop_kombin", "tuytop_kombin_aktif", "tuytop_oyuncu_sec", "tuytop_model", "tuytop_len", "tuytop_mod",
            "tuytop_saha", "tuytop_puan", "tuytop_html_devir", Hedef.ANAHTAR, TuyDukkan.ANAHTAR, Gelisim.ANAHTAR, "tuytop_karne", "tuytop_karne_son", "tuytop_son_maclar", Rakipler.ANAHTAR, Lig.ANAHTAR, "tuytop_el", "tuytop_ogrenilen" };   // 2026-12-24 raket eli (Ayar.solak)   // 2026-12-14 dereceli lig (kupa, gizli puan, sezon): yeniden kuran ya da telefon değiştiren kupasını kaybetmesin   // 2026-11-20 rakip tohumu (yeni cihazda aynı rakipler)   // 2026-11-14 son maçlar (Ayar.SON_MACLAR)   // 2026-11-11 rakip karnesi (Ayar.KARNE)   // 2026-11-10 gelişim dağılımı: yeni cihazda puanlar yeniden dağıtılmasın
        public static readonly string[] SAYI = { "tuytop_usta_kart", "tuytop_rally", "tuytop_wins", "tuytop_kariyer", "tuytop_target", Sonsuz.ANAHTAR, Sonsuz.ANAHTAR + "_1", Sonsuz.ANAHTAR + "_2", Sonsuz.ANAHTAR + "_3", Sonsuz.ANAHTAR + "_y", Sonsuz.ANAHTAR + "_1_y", Sonsuz.ANAHTAR + "_2_y", Sonsuz.ANAHTAR + "_3_y" };   // 2026-11-06 sonsuz ralli rekoru (int); 2026-11-27 zorluk başına rekor

        public enum Karar { Yaz, Yukle, Bos, Birlestir }

        // Yerel anahtar okuyucuları: metin (yoksa null) ve sayı (yoksa null).
        public static string Goruntu(Func<string, string> metin, Func<string, int?> sayi)
        {
            var m = new Dictionary<string, object>(); var s = new Dictionary<string, object>();
            foreach (var k in METIN) { var v = metin(k); if (v != null) m[k] = v; }
            foreach (var k in SAYI) { var v = sayi(k); if (v.HasValue) s[k] = (double)v.Value; }
            if (m.Count == 0 && s.Count == 0) return null;
            return Json.Write(new Dictionary<string, object> { { "s", 1.0 }, { "xp", (double)Xp(metin("tuytop_ekonomi")) }, { "al", (double)TuyDukkan.Toplam(metin(TuyDukkan.ANAHTAR)) }, { "m", m }, { "i", s } });
        }

        public static int Xp(string ekonomi) { var e = Json.Obj(Json.Parse(ekonomi)); return e == null ? -1 : (int)Json.Num(e, "xp", 0); }

        public static Karar Karsilastir(string yerelEkonomi, string bulut, string yerelDefter = null)
        {
            var b = Json.Obj(Json.Parse(bulut)); if (b == null || Json.Obj(b.ContainsKey("m") ? b["m"] : null) == null) return yerelEkonomi == null ? Karar.Bos : Karar.Yaz;
            int bx = (int)Json.Num(b, "xp", -1), yx = Xp(yerelEkonomi);
            if (yerelEkonomi == null || yx < 0) return Karar.Yukle;
            if (bx > yx) return Karar.Yukle;
            return Eksik(yerelDefter, bulut).Count > 0 ? Karar.Birlestir : Karar.Yaz;
        }

        static TuyDukkan.Defter BulutDefter(string bulut)
        {
            var b = Json.Obj(Json.Parse(bulut)); var m = b != null ? Json.Obj(b.ContainsKey("m") ? b["m"] : null) : null;
            return TuyDukkan.Defter.Oku(m != null ? Json.Str(m, TuyDukkan.ANAHTAR, null) : null);
        }
        // Görüntünün taşıdığı defter (yoksa boş defter). Ac görüntüde olmayan anahtarı yerelde bırakır: hiç alım yapmamış cihazın görüntüsü
        // yüklenince yerel defter "bunlar zaten cüzdanda" der, oysa cüzdan değişmiştir. YukleSonrasiBirlestir bununla çağrılır (2027-01-01).
        public static string BulutDefterMetni(string bulut) { return BulutDefter(bulut).Yaz(); }
        // Bulutta olup yerel defterde olmayan işlem kimlikleri.
        public static List<string> Eksik(string yerelDefter, string bulut)
        {
            var y = TuyDukkan.Defter.Oku(yerelDefter); var l = new List<string>();
            foreach (var x in BulutDefter(bulut).islem) if (!y.islem.Contains(x)) l.Add(x);
            return l;
        }
        // Birlestir: eksik işlemlerin Tüy'ü cüzdana eklenir; dönüş {yeni ekonomi, yeni defter}. Miktarı bilinen eksik işlemler (Defter.mik,
        // 2027-01-01) tek tek toplanır; eski defterde miktar yok, orada toplamların farkı geçer. İkisinden büyüğü: hiçbir alım yutulmaz,
        // eksik işlemlerin gerçek toplamı da aşılmaz.
        public static string[] SatinBirlestir(string yerelEko, string yerelDefter, string bulut)
        {
            var y = TuyDukkan.Defter.Oku(yerelDefter); var bd = BulutDefter(bulut);
            int bilinen = 0; foreach (var kv in bd.mik) if (!y.islem.Contains(kv.Key)) { bilinen += kv.Value; y.mik[kv.Key] = kv.Value; }
            int fark = System.Math.Max(bilinen, bd.toplam - y.toplam), gor = System.Math.Min(fark, System.Math.Max(bilinen, bd.gorunum - y.gorunum));   // 2026-12-31 gor: görünüm Tüy'ü olarak gelen kısım
            foreach (var x in bd.islem) y.islem.Add(x); y.toplam += fark; y.gorunum += gor; y.reklamsiz |= bd.reklamsiz;   // Reklamsız başka cihazda alındıysa da gelir (2026-11-08)
            var e = Json.Obj(Json.Parse(yerelEko)) ?? new Dictionary<string, object>();
            e["tuy"] = Json.Num(e, "tuy", 0) + fark; if (gor > 0) e["satin"] = Json.Num(e, "satin", 0) + gor;
            return new[] { Json.Write(e), y.Yaz() };
        }

        // Oturum içi yazma kapısı (2026-11-10 inceleme, fikir 22:09 #1). Esitle yalnız açılışta çalışır; Yaz (maç sonu, arka plana
        // geçiş) bulutu okumadan yazıyordu. Yeni kurulumda iCloud deposu ilk açılışta henüz inmemiş olabilir (boş okunur, oyuncu
        // Sv 1'den başlar) ya da ikinci cihaz arka planda açık kalmış olabilir: ilk Yaz büyük ilerlemeyi ve başka cihazda alınan
        // Tüy/Reklamsız defterini ezerdi. Artık yalnız karar "Yaz" iken yazılır; bulut öndeyse (Yukle) ya da bulutta yerelin
        // bilmediği satın alma varsa (Birlestir) bu oturumda yazılmaz, sonraki açılışın Esitle'si yükler/birleştirir. Oturum
        // içinde buluttan yeniden yüklemek (Ayar bellekte) yapılmadı: menü yeniden kurulumu bulutta sınanamaz.
        public static bool Yazilabilir(string yerelEko, string bulut, string yerelDefter) { return Karsilastir(yerelEko, bulut, yerelDefter) == Karar.Yaz; }

        // Yukle'de yerel satın alma kaybolmasın (aynı tur): bulut öndeyken bu cihazda yapılmış ve buluta henüz yazılmamış satın
        // almalar (yukarıdaki kapı yazmayı durdurduğu için artık mümkün) yüklenen cüzdana eklenir. SatinBirlestir'in tersi:
        // eski yerel defter "bulut" rolünde. Eksik yoksa null (dokunma).
        public static string[] YukleSonrasiBirlestir(string yuklenenEko, string yuklenenDefter, string eskiYerelDefter)
        {
            if (string.IsNullOrEmpty(eskiYerelDefter)) return null;
            var m = new Dictionary<string, object>(); m[TuyDukkan.ANAHTAR] = eskiYerelDefter;
            var g = new Dictionary<string, object>(); g["m"] = m; string sanal = Json.Write(g);
            var eski = TuyDukkan.Defter.Oku(eskiYerelDefter);
            if (Eksik(yuklenenDefter, sanal).Count == 0 && !(eski.reklamsiz && !TuyDukkan.Defter.Oku(yuklenenDefter).reklamsiz)) return null;
            return SatinBirlestir(yuklenenEko, yuklenenDefter, sanal);
        }

        // Lig kopyası seçimi (yukarıdaki kural). bulut: tam görüntü JSON'u. Dönüş: yerelde durması gereken lig metni (ikisi de yoksa null).
        public static string LigSec(string yerel, string bulut)
        {
            var b = Json.Obj(Json.Parse(bulut)); var m = b != null ? Json.Obj(b.ContainsKey("m") ? b["m"] : null) : null;
            string bl = m != null ? Json.Str(m, Lig.ANAHTAR, null) : null;
            if (string.IsNullOrEmpty(bl)) return yerel; if (string.IsNullOrEmpty(yerel)) return bl;
            LigDurum y = Lig.Oku(yerel), u = Lig.Oku(bl);
            if (u.mac != y.mac) return u.mac > y.mac ? bl : yerel;
            return u.sezon > y.sezon ? bl : yerel;
        }

        // Görüntüyü yerele açar: yazıcılar anahtar başına çağrılır. Görüntüde olmayan ilerleme anahtarı silinmez (eski sürümün
        // bilmediği yeni anahtar yerelde kalır).
        public static int Ac(string bulut, Action<string, string> metinYaz, Action<string, int> sayiYaz)
        {
            var b = Json.Obj(Json.Parse(bulut)); if (b == null) return 0; int n = 0;
            var m = Json.Obj(b.ContainsKey("m") ? b["m"] : null); var s = Json.Obj(b.ContainsKey("i") ? b["i"] : null);
            if (m != null) foreach (var k in METIN) { var v = Json.Str(m, k, null); if (v != null) { metinYaz(k, v); n++; } }
            if (s != null) foreach (var k in SAYI) { object v; if (s.TryGetValue(k, out v) && v is double) { sayiYaz(k, (int)(double)v); n++; } }
            return n;
        }
    }
}
