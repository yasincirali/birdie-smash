// Görev sandığı (2026-12-20, yasin: öneri belgesi "Birdie Smash: deneyim, bağlayıcılık ve menü önerileri" #7, "Hepsine başla").
// Neden: maç görevleri (Core/Gorev.cs) bitince yalnız o maçın Tüy'üne +15 ekliyordu; maçtan maça taşınan bir hedef yoktu. Biten
// her görev sandığa bir çentik koyar; sandık dolunca Oyna'daki satır "Aç" olur, açılış anında içindeki eşya ya da Tüy verilir.
//
// Kurallar (yasin'in kuralları, değişmez):
//   · İlerleme hiç sıfırlanmaz ve saat yok: süre, geri sayım, "kaçırma" yok. Dolu sandık açılana kadar bekler; dolu sandıkta
//     biten görevler sonraki sandığa sayılır (taşan çentik kaybolmaz, birden çok sandık birikebilir).
//   · Rastgele sandık değil: içindeki eşya önceden görünür ("İçinde: …") ve aynı kayıtta hep aynıdır. Seçim belirlenimli
//     (rendezvous karması, sandık numarası + eşya kimliği); oyuncu bir eşyayı satın alırsa ya da seviye atlayıp yeni bir eşya
//     uygun olursa önizleme o an yenilenir, açılışta verilen şey önizlemenin aynısıdır (Icerik tek yerden okur).
//   · Ödül yalnız görünüş ya da Tüy: güç yok (Kozmetik zaten güç alanını reddeder), online eşit güç ilkesine dokunmaz.
//   · Reklam yok: sandık reklamla hızlanmaz, açılmaz, katlanmaz.
//
// Sayım: biten görevlerin ömür boyu sayısı zaten var (Ayar.gorev, tuytop_v2 "gorev"; GameRoot Ev.Gorev'de artar, antrenman
// adımları saymaz). Sandık ayrı sayaç tutmaz: ilerleme = gorevToplam − başlangıç − KAPASITE × açılan. Böylece görev sayımı tek
// yerde kalır ve eski sürümün yazdığı gorev sayısı da sandığa gider.
//
// Kayıt biçimi (yeni anahtar YOK, Koleksiyon ile aynı yol): Gear'in ekonomi kaydındaki "acik" listesine satır.
//   "sandik_bas:<n>"  sandığın başladığı görev sayısı (ilk açılışta bir kez yazılır)
//   "sandik:<k>"      k. sandık açıldı (1, 2, …); aynı numara ikinci kez yazılamaz: çift dokunuş, iki cihaz, yeniden deneme
//                     iki ödül vermez
// Ödül (Tüy ya da "kat:id" sahipliği) ve "sandik:<k>" aynı EkoYaz'da yazılır: "ödül verildi ama sandık açılmadı" (iki kez alma)
// ya da tersi olmaz. tuytop_ekonomi ve tuytop_v2 iCloud görüntüsünde birlikte seçilir (BulutKayit.METIN, XP kuralı); başka
// kopyadan gelen görev sayısı açılanların gerisinde kalırsa ilerleme 0'da durur, açılmış sandık geri alınmaz. Eski sürüm acik
// listesini okur ve aynen geri yazar. "sandik" bir Kozmetik kategorisi ya da Gear yuvası adı değildir (BotMac kilitler).
//
// Başlangıç: özelliği ilk gören oyuncu görev sayısının KAPASITE eksiğinden başlar (en az 0). Hiç görevi olmayan sıfırdan,
// önceden görev bitirmiş oyuncu bir sandığı dolu bulur ve özelliği hemen bir açılışla tanır. Geriye dönük tek sandık; daha
// fazlası verilmez (yüzlerce görevi olan oyuncuya onlarca sandık ekonomiyi bir anda şişirirdi).
//
// SAYILAR (yasin 2026-12-20 20:06 "12 görev, 300 Tüy"; üç ayardan seçti): KAPASITE 12 görev (~8 maç, günde 5 maçta ~1,6 günde bir), eşya fiyat tavanı
// 300 Tüy, uygun eşya kalmayınca 200 Tüy. Ölçüm tool/ekonomi_denge.py "görev sandığı" satırları. Değişince BotMac
// GorevSandiklari() tablosu da güncellenir.
// Bu dosya saf mantıktır (Unity'siz, BotMac GorevSandiklari()).
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    // Sandığın içeriği: kozmetik (kat + oge) ya da Tüy (oge null, tuy > 0).
    public class SandikIcerik { public string kat; public KozmetikOge oge; public int tuy; public bool Esya { get { return oge != null; } } }

    public static class GorevSandik
    {
        public static int KAPASITE = 12, FIYAT_TAVAN = 300, TUY = 200;   // yasin onayı 20 Ara (dosya başı)
        public const string BAS_ONEK = "sandik_bas:", ACILAN_ONEK = "sandik:";
        // Sandıktan çıkabilen kategoriler: Dolap'ın Tüy ile satılan görünüşleri. Smaç hareketi seviyeyle açılır, satılmaz (girmez);
        // oyuncu modelleri ve beden tipleri tavanın üstünde (girmez). Maç sonu'nda Sevinç ile ortak hareket bir kez sayılır.
        public static readonly string[] KATLAR = { Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.YUZ, Kozmetik.SEVINC, Kozmetik.MAC_SONU, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK, Kozmetik.BIYIK };

        // Başlangıç satırı yoksa yazar (EkoYaz). Dönüş: yazıldı mı. Menü ilk kurulurken bir kez çağrılır.
        public static bool Baslat(Gear g, int gorevToplam)
        {
            if (g == null || Bas(g) >= 0) return false;
            g.eko.acik.Add(BAS_ONEK + Math.Max(0, gorevToplam - KAPASITE)); g.EkoYaz(); return true;
        }
        // Başlangıç görev sayısı; satır yoksa −1. Birden çok satır varsa (iki cihaz aynı anda başlattı) en küçüğü: oyuncu lehine.
        public static int Bas(Gear g)
        {
            int en = -1; if (g == null) return en;
            foreach (var x in g.eko.acik)
            {
                if (!x.StartsWith(BAS_ONEK, StringComparison.Ordinal)) continue; int n;
                if (int.TryParse(x.Substring(BAS_ONEK.Length), out n) && n >= 0 && (en < 0 || n < en)) en = n;
            }
            return en;
        }
        // Açılan sandık sayısı: geçerli "sandik:<k>" satırları (k ≥ 1, her numara bir kez).
        public static int Acilan(Gear g)
        {
            int n = 0; if (g == null) return 0;
            foreach (var x in g.eko.acik)
            {
                if (!x.StartsWith(ACILAN_ONEK, StringComparison.Ordinal)) continue; int k;
                if (int.TryParse(x.Substring(ACILAN_ONEK.Length), out k) && k >= 1) n++;
            }
            return n;
        }
        // Başlatılmamışsa başlatılmış gibi hesaplar (yazmadan): önizleme Baslat'tan önce de doğru sayıyı gösterir.
        static int Ham(Gear g, int gorevToplam)
        {
            int b = Bas(g); if (b < 0) b = Math.Max(0, gorevToplam - KAPASITE);
            return Math.Max(0, gorevToplam - b - KAPASITE * Acilan(g));
        }
        // Şu anki sandığın çentiği: 0..KAPASITE (dolu sandıkta KAPASITE; taşan Bekleyen'de).
        public static int Ilerleme(Gear g, int gorevToplam) { return Math.Min(KAPASITE, Ham(g, gorevToplam)); }
        // Açılmayı bekleyen dolu sandık sayısı (0, 1, 2 …).
        public static int Bekleyen(Gear g, int gorevToplam) { return Ham(g, gorevToplam) / KAPASITE; }
        // Menü "hazır" noktası için kanca (menü çubuğu işi): açılacak sandık var mı.
        public static bool Hazir(Gear g, int gorevToplam) { return Bekleyen(g, gorevToplam) > 0; }
        // Bu görev sandığı mı doldurdu (maç içi "Görev tamam" yazısına ek): görev sayısı once → sonra.
        public static bool Doldu(Gear g, int once, int sonra) { return g != null && sonra > once && Ham(g, sonra) / KAPASITE > Ham(g, once) / KAPASITE; }
        // Sıradaki sandığın numarası (1'den). Açılanlardan sonraki ilk boş numara: satır eksik ya da bozuksa numara tekrar yazılmaz.
        public static int Siradaki(Gear g) { if (g == null) return 1; int no = Acilan(g) + 1; while (g.eko.acik.Contains(ACILAN_ONEK + no)) no++; return no; }

        // Sandığın içeriği (belirlenimli). Uygun eşya: KATLAR'da, sahip olunmayan, seviyesi gelmiş, fiyatı 1..FIYAT_TAVAN.
        // Her uygun eşyaya (sandık no, kat:id) karması verilir, en küçüğü kazanır (rendezvous): liste sırası ya da yeni eşya eklenmesi
        // öbür eşyaların sırasını değiştirmez, önizleme yalnız gerçekten yeni bir aday en küçük karmayı alırsa değişir.
        public static SandikIcerik Icerik(Gear g, int no)
        {
            var o = new SandikIcerik { tuy = TUY }; if (g == null) return o;
            int sv = g.Seviye(); uint en = uint.MaxValue;
            foreach (var k in KATLAR) foreach (var e in Kozmetik.Liste(k))
                {
                    if (e.fiyat <= 0 || e.fiyat > FIYAT_TAVAN || e.sv > sv) continue;
                    if (k == Kozmetik.MAC_SONU && Kozmetik.Bul(Kozmetik.SEVINC, e.id) != null) continue;
                    if (Kozmetik.Sahip(g, k, e.id)) continue;
                    uint h = Karma(no, k + ":" + e.id);
                    if (o.oge == null || h < en) { en = h; o.kat = k; o.oge = e; o.tuy = 0; }
                }
            return o;
        }
        static uint Karma(int no, string s)
        {
            uint h = 2166136261U; unchecked { foreach (char c in s) { h ^= c; h *= 16777619U; } }   // FNV-1a: sürümler arası sabit (string.GetHashCode değil)
            return Gunluk.Karma(h ^ Gunluk.Karma((uint)no * 2654435761U ^ 0x5a17d1cU));
        }

        // Sandığı aç: dolu sandık varsa içerik verilir ve "sandik:<no>" aynı EkoYaz'da yazılır. Dönüş: verilen içerik (null: açılmadı).
        public static SandikIcerik Ac(Gear g, int gorevToplam)
        {
            if (g == null || !Hazir(g, gorevToplam)) return null;
            if (Bas(g) < 0) g.eko.acik.Add(BAS_ONEK + Math.Max(0, gorevToplam - KAPASITE));
            int no = Siradaki(g);
            var ic = Icerik(g, no);
            if (ic.Esya) g.eko.acik.Add(ic.kat + ":" + ic.oge.id); else g.eko.tuy += ic.tuy;
            g.eko.acik.Add(ACILAN_ONEK + no); g.EkoYaz();
            return ic;
        }
    }
}
