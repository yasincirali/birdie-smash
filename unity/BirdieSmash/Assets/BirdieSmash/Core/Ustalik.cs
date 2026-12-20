// Vuruş ustalığı (2026-12-20, yasin "Hepsine başla"; öneri belgesi https://claude.ai/artifact/CLPXdW41VLLdPhaKArkpNp #1).
// Kariyer bitince de "becerim gelişiyor" hedefi: dokuz vuruşun her biri için bronz, gümüş, altın kademe. Sayılan şey o vuruşun
// TAM ORTA (perfect) temasıdır: toplam vuruş sayısı oynamayı ödüllendirirdi, tam orta ise zamanlamayı ve doğru kaydırmayı
// (beceri). Kurallar:
//   · Güç yok: kademe hiçbir GearStats değerine dokunmaz (online eşit güç, 7 Kas). Ödül yalnız görünüm: bronz ve gümüş
//     Profil'deki madalya, altın bir unvan (veri/karakter.json, sayac "ust_<id>"; Karakter.Kazanildi sayacı Ilerleme.Sayac'tan okur).
//   · Süre yok, kaçırılmaz, geri alınmaz: sayaç yalnız artar, kademe eşiği sabittir (Gunluk/TuyDukkan kuralı).
//   · Raket izi rengi ödül olmadı: iz rengi 19 Ara'dan beri vuruş türünü söylüyor (PlayerView yay sınıfı, iki oyuncuda aynı;
//     rakibin smaç hazırlığı okunur). Ödül rengi o okumayı bozardı.
//   · Yalnız maçta (antrenman/görev/Sonsuz yok): beceri unvanlarıyla aynı yer (GameRoot.EndMatch, Ilerleme.MacSay).
//   · Bir vuruş birden çok çizgiye girebilir: backhand drop hem Drop hem Backhand. File önündeki baş altı drop (Match.FileOnu)
//     Drop sayılmaz, kendi üç file çizgisine girer; spin file Slice'a girmez (kendi çizgisi var). Smaç = smaç + sıçrayarak smaç.
// Eşikler (UstalikOlc, tool/unity_test/UstalikOlc.cs; bot ölçümü, gerçek oyuncuda değişir): yaygın vuruşlarda bronz birkaç maç,
// gümüş ~20 maç, altın ~80 maç; seyrek vuruşlarda (kill, çapraz/spin file, backhand) eşikler küçük ki altın erişilebilir kalsın.
// Kullanım sayacı (vurusKul): bütün temaslar, tam orta şart değil. Profil'deki "En çok vuruşun" buradan (öneri #6).
using System;

namespace BirdieSmash.Core
{
    public static class Ustalik
    {
        // N ustalık çizgisi; KUL_N kullanım sayacı (ilk N aynı çizgiler + ustalığı olmayan clear/lift, push, blok: "en çok" dürüst
        // olsun, oyunun en sık vuruşu clear sayılmadan "en çok drop" yazmasın).
        public const int N = 9, KUL_N = 12;
        public static readonly string[] ID = { "drop", "drive", "slice", "kill", "smac", "backhand", "file_duz", "file_capraz", "file_spin", "clear", "push", "blok" };
        // Oyuncuya görünen ad: oyunun var olan vuruş adları (Dril.VurusAdi, kortta yazan), yeni çeviri gerekmez.
        public static readonly string[] AD = { "Drop", "Drive", "Slice", "File vuruşu", "Smaç", "Backhand", "File dibi", "Çapraz file", "Spin file", "Clear", "Push", "Blok" };
        public static readonly string[] KADEME_AD = { "Bronz", "Gümüş", "Altın" };
        public const int KADEME = 3;
        // {bronz, gümüş, altın} tam orta sayısı.
        public static readonly int[][] ESIK = {
            new[] { 20, 100, 400 },   // drop          (bot 5,3 tam/maç → 4/19/76 maç)
            new[] { 10, 50, 200 },    // drive         (bot az vurur; insan ölçümü GameAnalytics'ten gelince)
            new[] { 10, 50, 200 },    // slice         (2,6 → 4/19/76)
            new[] { 10, 50, 200 },    // kill          (bot az vurur)
            new[] { 15, 75, 300 },    // smaç          (4,3 → 3/17/69)
            new[] { 15, 60, 250 },    // backhand      (3,3 → 5/18/76)
            new[] { 25, 120, 480 },   // file dibi     (6,0 → 4/20/80)
            new[] { 8, 40, 150 },     // çapraz file   (1,9 → 4/21/79)
            new[] { 8, 40, 150 },     // spin file     (1,8 → 4/22/83)
        };
        public const string SAYAC_ON = "ust_";

        public static int Bul(string id) { for (int i = 0; i < KUL_N; i++) if (ID[i] == id) return i; return -1; }

        // Bu temas hangi çizgilere girer (iyi mi kötü mü bakmaz; tam orta şartını çağıran koyar). fileTur: file önü baş altı
        // drop'ta Match.FileTur ("duz"/"capraz"/"spin"), değilse null.
        public static void Isaretle(int[] say, string type, bool bh, bool slice, string fileTur)
        {
            if (say == null || say.Length < N || type == null) return;
            if (fileTur != null) { int f = fileTur == "spin" ? 8 : fileTur == "capraz" ? 7 : 6; say[f]++; }
            else
            {
                if (type == "drop") say[0]++;
                if (slice) say[2]++;
            }
            if (type == "drive") say[1]++;
            if (type == "kill") say[3]++;
            if (type == "smash" || type == "jump") say[4]++;
            if (bh) say[5]++;
            if (say.Length >= KUL_N) { if (type == "clear" || type == "lift") say[9]++; else if (type == "push") say[10]++; else if (type == "block") say[11]++; }
        }

        // Kademe: 0 yok, 1 bronz, 2 gümüş, 3 altın.
        public static int Kademe(int i, int n) { if (i < 0 || i >= N) return 0; int k = 0; foreach (var e in ESIK[i]) if (n >= e) k++; return k; }
        // Sıradaki eşik (altında 0).
        public static int SonrakiEsik(int i, int n) { int k = Kademe(i, n); return k >= KADEME ? 0 : ESIK[i][k]; }
        // Bir önceki eşikten bir sonrakine ilerleme (0–1); altında 1.
        public static float Oran(int i, int n)
        {
            int k = Kademe(i, n); if (k >= KADEME) return 1; int a = k == 0 ? 0 : ESIK[i][k - 1], b = ESIK[i][k];
            return Math.Max(0, Math.Min(1, (n - a) / (float)(b - a)));
        }
        // Altın unvanın sayaç adı (karakter.json) ve unvanın kendisi mi.
        public static string Sayac(int i) { return SAYAC_ON + ID[i]; }
        public static bool UnvanMi(UnvanBilgi u) { return u != null && u.sayac != null && u.sayac.StartsWith(SAYAC_ON, StringComparison.Ordinal); }
        public static UnvanBilgi Unvan(int i) { string s = Sayac(i); foreach (var u in Karakter.Unvanlar) if (u.sayac == s) return u; return null; }

        // En çok kullanılan vuruş (Profil "En çok vuruşun"): en az ENCOK_EN_AZ temastan sonra; beraberlikte veri sırası. Yoksa −1.
        // Backhand bir yön, Slice bir kesiş biçimi: aynı temas Drop/Drive/Clear olarak da sayıldığı için ikisi kıyasa girmez; kalan
        // çizgiler ayrık (her temas tam birinde), yüzde doğru çıkar.
        public const int ENCOK_EN_AZ = 30;
        public static int EnCok(Func<int, int> kul, out int pay, out int toplam)
        {
            pay = 0; toplam = 0; int en = -1;
            for (int i = 0; i < KUL_N; i++) { if (i == 2 || i == 5) continue; int n = Math.Max(0, kul(i)); toplam += n; if (n > pay) { pay = n; en = i; } }
            return toplam >= ENCOK_EN_AZ ? en : -1;
        }

        // Maçtan önceki ve sonraki sayaçlardan yeni kademeler: {çizgi, kademe} (maç sonu notu).
        public static System.Collections.Generic.List<int[]> Yeni(int[] once, Func<int, int> sonra)
        {
            var l = new System.Collections.Generic.List<int[]>();
            for (int i = 0; i < N; i++) { int k0 = Kademe(i, once[i]), k1 = Kademe(i, sonra(i)); if (k1 > k0) l.Add(new[] { i, k1 }); }
            return l;
        }
    }
}
