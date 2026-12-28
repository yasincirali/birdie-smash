// Geç okuma (2026-12-27, yasin: "tek parmakla oynamak ya yer yön hassasiyetiyle ilgili neler daha da geliştirilebilir" → "İlk üçünü
// hazırla"). Bugün vuruş, parmağın topa değdiği ilk karede olur: yön ve hız 1-2 karelik, 10-25 px'lik izden okunuyor, hareketin çoğu
// daha yapılmamış oluyordu (benzetim: topun üstünden geçen kaydırmaların %22'si yanlış tür, yan sapma 1,1 m). Derste ise top durduğu
// için bütün hareket okunur; oyuncu derste öğrendiğini maçta bulamıyordu.
//
// Kural: temas aynı (topa değme ya da belirgin kaydırma), vuruş ondan en çok MS ms sonra, parmak kalkarsa hemen. Bu sürede hareketin
// geri kalanı görülür; yön kaydırmanın kirişi, hız o kirişin ortalamasıdır. Top beklerken ilerlemeye devam eder ve vuruş onun o anki
// yerinden çıkar: temas anı, raket, ses ve titreşim yine aynı andır. Top erişimden çıkacaksa ya da vuruşun sınıfı (baş üstü, file
// öldürme) bir sonraki karede değişecekse beklenmez (Match.BeklemeBiter). İsabet (tam orta) ilk temastan okunur, bugünküyle aynı.
//
// Yasin telefonda denedi (TestFlight 335) ve seçti (28 Aralık): herkeste açık. Acik = false eski okumadır; yalnız BotMac ve ekran turu
// karşılaştırma için kapatır, oyunda kapatan yer yok.
using System;

namespace BirdieSmash.Core
{
    public class GecOku
    {
        public static bool Acik = true;
        // MS: beklemenin süresi (kazanç 50-60 ms'de doyuyor). YOL: okunacak en kısa yol; parmak daha azını gittiyse en çok MS_SON beklenir.
        // UZUN: bu kadar yol görüldüyse MS_KISA yeter (hızlı ve uzun kaydırma daha çabuk vurur). Yol referans px (640 yükseklik).
        // KIPIRTI: parmak topun üstüne basmış ama daha kaymamışsa süre başlamaz. Eskiden bu karede yönsüz bir drop çıkıyordu: tut-kaydır
        // aldatmaları ancak pencere açılmadan basılırsa oluyor, "yalnız dokun" (güvenli clear) topun üstünde çalışmıyordu.
        // DONUS: parmak hâlâ kıvrılıyorsa (slice, spin file, ters yay, V) düz kaydırmanın süresi yetmez; hareket bitsin diye MS_DONUS'e kadar
        // beklenir. Ölçü dönüşün sıklığıdır (rad/px): başparmağın kendi yayı ~.002, rehberdeki yaylar .0075-.013; düz kaydırmanın vuruşu gecikmez.
        public const float MS_DONUS = 170, DONUS = .24f, DONUS_SIK = .0045f, DONUS_PX = 14;
        public const float MS = 60, MS_SON = 130, MS_KISA = 30, YOL = 70, UZUN = 130, KIPIRTI = 18, BITTI = 24;
        public bool bekliyor, kaydi; public float t0, ilk, d, R, yan;   // kaydi: parmak beklerken gerçekten kaymaya başladı; ilk: temas anı
        public void Sifirla() { bekliyor = false; }
        public void Basla(float now, float dist, float r, float side) { bekliyor = true; kaydi = false; t0 = ilk = now; d = dist; R = r; yan = side; }
        // yol: parmağın bastığı yere uzaklığı; durdu: parmağın son hamlesi kaç ms önce bitti; kalkti / biter: daha fazla beklenemez.
        public bool Vur(float now, float yol, float durdu, bool donuyor, bool kalkti, bool biter)
        {
            if (!bekliyor) return false; if (kalkti || biter) return true; if (yol < KIPIRTI) { t0 = now; return false; }
            kaydi = true;            float g = now - t0; if (donuyor && durdu < BITTI && g < MS_DONUS) return false;
            return yol >= YOL && (g >= MS || durdu >= BITTI) || g >= MS_SON || yol >= UZUN && g >= MS_KISA;
        }

        // Kaydırmanın son hamlesi: durmadan ve dönmeden giden parça. Baştaki bekleme (aldatma jesti), topa koşturan yavaş sürükleme ve
        // sondaki duruş (parmak durup kalkmadan önceki kareler) hızı düşürmesin diye dışarıda kalır.
        public const float SURE = 300, SURE_YAY = 1200, ORAN = .25f, DUR = .1f, RAMPA = 34;
        public static void Hamle(float[] x, float[] y, float[] t, int n, float sure, out int a, out int c)
        {
            c = n - 1; a = 0; if (n < 2) { a = c = Math.Max(0, n - 1); return; }
            float tepe = 0; for (int i = n - 1; i > 0 && t[n - 1] - t[i - 1] <= sure; i--) tepe = Math.Max(tepe, Hiz(x, y, t, i));
            float esik = Math.Max(DUR, tepe * ORAN); while (c > 1 && Hiz(x, y, t, c) < esik) c--;
            a = c; float yavas = 0; int once = c; while (a > 0 && t[c] - t[a - 1] <= sure)
            {
                float h = Hiz(x, y, t, a), sx = x[a] - x[a - 1], sy = y[a] - y[a - 1];
                if (a < c && (h < DUR || sx * (x[c] - x[a]) + sy * (y[c] - y[a]) < 0)) break;   // parmak duruyordu ya da geri döndü (V): yalnız son kol
                if (h >= esik) { yavas = 0; once = a - 1; } else if ((yavas += t[a] - t[a - 1]) > RAMPA) { a = once; break; }   // hızlanma birkaç karedir; daha uzun süren yavaşlık koşu sürüklemesidir
                a--;
            }
        }
        static float Hiz(float[] x, float[] y, float[] t, int i) { return Hyp(x[i] - x[i - 1], y[i] - y[i - 1]) / Math.Max(4, t[i] - t[i - 1]); }
        // Yön ve hız: son hamlenin kirişi. speed ham (px/ms), Match.hizK'ya bölünmez. Dönen: hamle biteli kaç ms oldu.
        public static float Kiris(float[] x, float[] y, float[] t, int n, out float dx, out float dy, out float speed)
        {
            int a, c; Hamle(x, y, t, n, SURE, out a, out c); dx = x[c] - x[a]; dy = y[c] - y[a]; speed = Hyp(dx, dy) / Math.Max(16, t[c] - t[a]); return n > 0 ? t[n - 1] - t[c] : 0;
        }
        // Parmak daha hareket ederken okunan hız, bütün hareketin ortalamasından yüksektir (insan eli ortada en hızlıdır); ders ise hareketi
        // bütün okur ve kişinin ölçeğini (HizOlcek) ondan çıkarır. Pay ikisini yaklaştırır. Benzetim: %10'u üç hareket biçiminde (ortada
        // tepe, yarı yarıya, sonda tepe) en dengeli olan; %25 sonda hızlanan parmağın smacını clear yapıyordu, pay yokken orta hız smaca kaçıyordu.
        public const float ORTA = 1.1f;
        public static float Tahmin(float speed, float durdu, bool basili) { return basili && durdu < BITTI ? speed / ORTA : speed; }
        // Aldatma jestlerinin bütün izden okunan ikisi (Aldatma.JestOku 300 ms'lik ize bakar): tut-kaydırın bekleme süresi, V'nin dönüş yeri.
        // JestOku V'yi izin ortasından böler; parmak V'yi bitirip durunca ya da geç okununca köşe ortada kalmıyordu.
        public static void Jest(float[] x, float[] y, float[] t, int n, ref SwipeInput sw)
        {
            int i0 = 1; while (i0 < n && Hyp(x[i0] - x[0], y[i0] - y[0]) <= KIPIRTI) i0++; if (i0 >= n) return; int c = n - 1, a = i0 - 1;
            if (sw.bekle <= 0 && t[c] - t[i0] < 600) sw.bekle = Math.Max(0, (t[a] - t[0]) / 1000f);
            if (t[c] - t[a] > 600) return;   // topa koştururken yön değiştirmek V değildir
            for (int b = a + 1; b < c && !sw.kirik; b++)
            {
                float ux = x[b] - x[a], uy = y[b] - y[a], vx = x[c] - x[b], vy = y[c] - y[b]; if (Hyp(ux, uy) <= 20 || Hyp(vx, vy) <= 25) continue;
                double da = Math.Abs(Math.Atan2(vy, vx) - Math.Atan2(uy, ux)); if (da > Math.PI) da = 2 * Math.PI - da; if (da > 2.3) { sw.kirik = true; sw.kavis = 0; }
            }
        }
        // Parmak kıvrılıyor mu: ilk ve son KIPIRTI px'lik parçanın yönü DONUS'tan çok ve sık ayrışıyor (V'de geri dönüş de sayılır).
        public static bool Donuyor(float[] x, float[] y, int n)
        {
            if (n < 4) return false; int c = n - 1, b = 0; while (b < c && Hyp(x[b] - x[0], y[b] - y[0]) < DONUS_PX) b++;
            int s = b; while (s < c && Hyp(x[s] - x[b], y[s] - y[b]) < DONUS_PX) s++; int k = c; while (k > b && Hyp(x[c] - x[k], y[c] - y[k]) < DONUS_PX) k--; if (s >= c || k <= b) return false;
            double a1 = Math.Atan2(y[s] - y[b], x[s] - x[b]), a2 = Math.Atan2(y[c] - y[k], x[c] - x[k]), da = Math.Abs(a2 - a1); if (da > Math.PI) da = 2 * Math.PI - da; return da > DONUS && da > DONUS_SIK * (Hyp(x[c] - x[b], y[c] - y[b]) - KIPIRTI);
        }
        // Yay (slice, spin file): eski iki ölçü, yalnız son hamlede. Topa koştururken çizilen eğri slice sayılmaz.
        public static bool Kavisli(float[] x, float[] y, float[] t, int n, out int yon)
        {
            int a, c; yon = 0; Hamle(x, y, t, n, SURE_YAY, out a, out c); if (c - a < 3) return false; int m = (a + c + 1) / 2;
            double a1 = Math.Atan2(y[m] - y[a], x[m] - x[a]), a2 = Math.Atan2(y[c] - y[m], x[c] - x[m]), da = Math.Abs(a2 - a1); if (da > Math.PI) da = 2 * Math.PI - da;
            yon = Aldatma.Kavis(x, y, a, c + 1); if (yon == 0 && da > .8 && Hyp(x[c] - x[m], y[c] - y[m]) > 25) yon = (x[m] - x[a]) * (y[c] - y[m]) - (y[m] - y[a]) * (x[c] - x[m]) < 0 ? -1 : 1;
            return yon != 0;
        }
        static float Hyp(float a, float b) { return (float)Math.Sqrt(a * a + b * b); }
    }

    public partial class Match
    {
        // Bekleyen vuruş bir sonraki karede (dt oyun saniyesi) kaçacak ya da sınıf değiştirecek mi: top erişimden çıkıyor, baş üstünden
        // aşağı iniyor, öldürme bölgesini bırakıyor ya da uzanma gerektiriyor. Öyleyse vuruş bu karede olur; smaç isteyen drive almaz.
        // sinif: parmak kaymaya başladıysa sınıf değişimi de sayılır; topun üstünde bekleyen parmak için yalnız erişim (tut-kaydır bozulmasın).
        public bool BeklemeBiter(float dt, bool sinif)
        {
            Reach I, J; if (!ReachInfo(out I)) return true;
            if (!Erisim(s.x + s.vx * dt, s.y + s.vy * dt, s.z + s.vz * dt, me.x, me.y, out J)) return true;
            return sinif && (I.kill && !J.kill || I.over && !J.over || J.lunge && !I.lunge || J.uzan && !I.uzan);
        }
    }
}
