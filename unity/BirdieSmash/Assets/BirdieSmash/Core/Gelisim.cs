// Oyuncu gelişimi (2026-11-10, yasin: "Kariyer yolu ve progression karakter gelişimi istediğim gibi değil, 3A oyunların
// levelling'lerine de, benzer oyunlardaki best practice'lere bakarak ilerle"; benchmark
// arge/fikirler/2026-11-10_kariyer_gelisim_benchmark.md §4.3). Seviye o güne kadar yalnız kapı açıyordu: oyuncunun KENDİSİ
// hiç gelişmiyor, bütün güç ekipmandaydı. Artık her seviye bir gelişim puanı verir ve oyuncu onu beş daldan birine koyar.
// Kurallar:
//   · Puan yalnız seviyeden gelir: Sv 30'da 29 puan. Tüy'le, reklamla, parayla alınmaz (yasin 1 Kas: seviye ve Tüy ayrı).
//   · Dal başına tavan 10, beş dal = 50 yuva: her şeyi doldurmak imkânsız, oyuncu yaklaşık üç dal seçer (yapı kararı).
//   · Dağıtım ücretsiz geri alınır (yanlış seçim cezası yok, denemek serbest); rastgelelik, süre, seri yok.
//   · Etki küçük ve ekipmanın altında: dal tavanında güç/kontrol/tatlı nokta +%10, koşu +%8, yorulma ÷1,15. Ekipman yuva
//     seviyesi tek başına %18'e kadar çıkar; gelişim onun yerine geçmez, üstüne biner.
//   · Eşit şartlarda (kariyer dışı "eşit" maç) etkisizdir: ekipman seviyesiyle aynı kural (Gear.KSv).
//   · Puan seviyeden hesaplanır, ayrıca saklanmaz: eski kayıtla açan oyuncu seviyesi kadar puanı hazır bulur. Kayıt yalnız
//     dağılımdır ("tuytop_gelisim" = "g,k,t,c,d"); bozuk ya da fazla dağılım okurken kırpılır, puan asla eksiye düşmez.
//   · 2026-11-26 (yasin karar kartı "İki dalı kaldır, etkiyi büyüt"; önceki mesajı: "Growth ilerledikçe skillerim gelişmeli,
//     kötü design edilmiş skilleri kaldıralım"): Tatlı nokta ve Dayanıklılık maçta en az hissedilen iki daldı (pencere ve
//     yorulma farkı göze görünmüyor). Kalktılar; oyuncuya Güç, Kontrol, Çabukluk kalır ve puan başına etki iki katı: dal
//     tavanında güç/kontrol +%20, koşu +%16. Bu, "ekipmanın altında" kuralını bilerek esnetir (yuva tavanı %18): yasin'in
//     seçtiği kartta +%20 yazıyordu. Kayıt biçimi aynı kalır (beş alan, eski sürümle ve bulutla uyumlu); kalkan dalların
//     puanı okurken sıfırlanır, yani oyuncuya boş puan olarak geri döner. 29 puan / 30 yuva: Sv 30'da bile bir dal eksik kalır.
//   · 2026-12-12 (yasin: "karakter oyun içi yetenek kategorileri artırılabilir mi? 3 kategori az gibi"): üç dal eklendi, altı
//     dal / 60 yuva. 26 Kas dersi korunur: yeni dal yalnız maçta GÖZLE görülen bir şeyi değiştirir, pencere/oran gibi gizli
//     sayıyı değil. Sıçrama = smaç enerjisi (çubuk ekranda dolar; tavanda iki temiz vuruş sıçrayış smaçı açar, nötrde üç),
//     Uzanma = son anda uzanıp yetişme menzili (ekranda "Uzandın!"), Aldatma = aldatma vuruşunda rakibin yanlış adımı ve
//     donması uzar (rakip figür ters yöne gider). Örnek: Mario Tennis'in Güç/Hız/Teknik/Kontrol/Erişim ayrımı, spor
//     oyunlarının tek ekranda 5–7 yetenek kuralı. Yeni dallar ayrı çarpanla (GearStats.sicrama/erisim/aldat) gelir, tarzın
//     ve ekipmanın alanlarını (enerji, uzanma, slice) büyütmez: Smaşçı/Duvar tarz anları ve Kesici raket kapısı (aldatma.json
//     "slice en az +12") gelişimle yanlışlıkla açılmasın. 29 puan / 60 yuva: oyuncu yine yaklaşık üç dal seçer (10 Kas yapısı).
//     Kayıt sekiz alana uzar ("g,k,t,c,d,s,u,a"); eski sürüm ilk beşi okur, fazlasını yok sayar (geri uyumlu).
using System;

namespace BirdieSmash.Core
{
    public static class Gelisim
    {
        public const string ANAHTAR = "tuytop_gelisim";
        public const int DAL = 8, TAVAN = 10;
        public const int GUC = 0, KONTROL = 1, TATLI = 2, CABUK = 3, DAYAN = 4, SICRAMA = 5, UZANMA = 6, ALDATMA = 7;
        // Ekranda ve oyunda olan dallar (sıra = ekran ve radar köşe sırası: sağda teknik, solda atletik). TATLI ve DAYAN yalnız
        // kayıt uyumu için dizide durur.
        public static readonly int[] GORUNEN = { GUC, KONTROL, ALDATMA, CABUK, UZANMA, SICRAMA };
        public static bool Kalkti(int dal) { return dal == TATLI || dal == DAYAN; }
        // Adlar takım çubuklarıyla aynı (Gear.CUBUK_AD): oyuncu aynı beş kavramı iki yerde iki adla görmesin.
        public static readonly string[] AD = { "Güç", "Kontrol", "Tatlı nokta", "Çabukluk", "Dayanıklılık", "Sıçrama", "Uzanma", "Aldatma" };
        public static readonly string[] NE = { "Smaç ve derin vuruş daha hızlı", "Vuruş nişan aldığın yere daha yakın düşer", "Temiz vuruş penceresi genişler", "Topa daha çabuk koşarsın", "Uzun rallide daha geç yorulursun",
            "Sıçrayarak smaç hakkı daha çabuk dolar", "Uzaktaki topa uzanıp yetişirsin", "Aldattığın rakip yanlış yöne daha uzun gider" };
        // Puan başına etki (çarpan artışı). Sıçrama .05: tavanda 1,5 → temiz vuruş başına .34 × 1,5 = .51, iki temiz vuruş
        // enerjiyi doldurur (nötrde üç; Nefes alan bileklik 1,4 ile ikiye inmez). Uzanma .015: uzanış menzili 2,1 → 2,4 m
        // (Duvar tarzı +%6). Aldatma .025: rakibin aldanma süresi tavanda +%25 (Kesici raket +%15).
        static readonly float[] ETKI = { .02f, .02f, 0, .016f, 0, .05f, .015f, .025f };

        public static int Toplam(int sv) { return Math.Max(0, Math.Min(30, sv) - 1); }
        public static int Harcanan(int[] p) { int t = 0; for (int i = 0; i < p.Length; i++) t += p[i]; return t; }
        public static int Bos(int[] p, int sv) { return Math.Max(0, Toplam(sv) - Harcanan(p)); }

        public static int[] Oku(string kayit, int sv)
        {
            var p = new int[DAL];
            if (!string.IsNullOrEmpty(kayit))
            {
                var s = kayit.Split(',');
                for (int i = 0; i < DAL && i < s.Length; i++) { int v; if (!Kalkti(i) && int.TryParse(s[i], out v)) p[i] = Math.Max(0, Math.Min(TAVAN, v)); }
            }
            // Seviyenin verdiğinden fazlası (elle bozulmuş kayıt, XP'si düşmüş kayıt): sondan başlayarak kırpılır.
            int fazla = Harcanan(p) - Toplam(sv);
            for (int i = DAL - 1; i >= 0 && fazla > 0; i--) { int d = Math.Min(p[i], fazla); p[i] -= d; fazla -= d; }
            return p;
        }
        public static string Yaz(int[] p) { return string.Join(",", p); }

        public static bool VerOlur(int[] p, int dal, int sv) { return dal >= 0 && dal < p.Length && !Kalkti(dal) && p[dal] < TAVAN && Bos(p, sv) > 0; }
        public static bool Ver(int[] p, int dal, int sv) { if (!VerOlur(p, dal, sv)) return false; p[dal]++; return true; }
        public static bool GeriAl(int[] p, int dal) { if (dal < 0 || dal >= p.Length || p[dal] <= 0) return false; p[dal]--; return true; }

        // Ekranda yazılan yüzde: dalın şu anki etkisi (tam sayıya yuvarlanmış).
        public static int Yuzde(int dal, int n) { return (int)Math.Round(ETKI[dal] * n * 100); }

        // 2026-11-11 (inceleme turu, fikir 02:05 #1): Atölye "Takımın şimdi" çubukları ekipmanı anlatır ama oyuncu aynı beş adı
        // burada puanla büyütüyor; çubuğun ucunda gelişimin payı ayrı tonla ve "+n" yazısıyla görünmezse puan vermenin görünür
        // ödülü kalmıyor. Pay = Cubuklar(ekipman + gelişim) − Cubuklar(ekipman); tarz yine girmez. Eşit şartlarda sıfır.
        public static int[] CubukPayi(GearStats gse, int[] p, bool esit)
        {
            var a = Gear.Cubuklar(gse); var b = Gear.Cubuklar(Uygula(gse, p, esit));
            for (int i = 0; i < a.Length; i++) a[i] = Math.Max(0, b[i] - a[i]);
            return a;
        }

        public static GearStats Uygula(GearStats g, int[] p, bool esit)
        {
            if (esit || p == null || Harcanan(p) == 0) return g;
            var o = g.Kopya();
            o.guc *= 1 + ETKI[GUC] * p[GUC]; o.kontrol *= 1 + ETKI[KONTROL] * p[KONTROL]; o.tatli *= 1 + ETKI[TATLI] * p[TATLI];
            o.kosu *= 1 + ETKI[CABUK] * p[CABUK]; o.yorK /= 1 + ETKI[DAYAN] * p[DAYAN];
            if (p.Length >= DAL) { o.sicrama *= 1 + ETKI[SICRAMA] * p[SICRAMA]; o.erisim *= 1 + ETKI[UZANMA] * p[UZANMA]; o.aldat *= 1 + ETKI[ALDATMA] * p[ALDATMA]; }
            return o;
        }
    }
}
