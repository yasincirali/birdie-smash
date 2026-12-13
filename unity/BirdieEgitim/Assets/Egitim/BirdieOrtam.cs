// ML-Agents ortamı, saf C# (2026-12-13, yasin: "ML-Agents ekleyelim ve rapor çıkarttıralım").
// Neden saf C#: Agent sınıfı (BirdieAjan) yalnız ince bir kabuk; gözlem, eylem, ödül ve rapor burada durur ki aynı dosya
// mono ile Unity'siz derlenip sezgisel botla koşsun (tool/mlagents/RaporDeneme.cs). Bulutta Unity yok, bu yüzden boru
// hattının kendisi Unity açılmadan sınanabilmeli.
// Neden oyun projesinde değil (unity/BirdieEgitim): ML-Agents paketi gRPC yerel kütüphanesi ve AI Inference paketini getirir.
// Oyunun manifest'ine girerse yayın build'i büyür ve açılışta yük gelir (yasin: "performans ve takılma sorunu yaşamamalıyız",
// boyut 117 → 97 MB yeni indi). Eğitim projesi Core'u kopyalar (tool/mlagents/hazirla.sh), oyuna tek bayt eklemez.
using System;
using System.Collections.Generic;
using BirdieSmash.Core;

namespace BirdieSmash.Egitim
{
    public sealed class OrtamAyar
    {
        public int g;          // kariyer basamağı (KariyerVeri.Global: tur × 6 + basamak)
        public int zorluk = 1; // 0 Kolay, 1 Orta, 2 Zor, 3 Usta (Game/Ayar.zorluk ile aynı anlam: yalnız rakibi belirler)
        public bool kolay = true; // otomatik koşu (Ayar.easy); false = ajan kendi koşar
        public int hedef = 11;
        public int seed;
    }

    public sealed class BirdieOrtam
    {
        // Sözleşme: BehaviorParameters bu sayılarla kurulur (EgitimSahnesi). Değişirse eski .onnx modeli geçersizdir.
        public const int GOZLEM = 26, SUREKLI = 6;
        public static readonly int[] AYRIK = { 4, 2 };   // dal 0: 0 bekle, 1 vur, 2 servis at, 3 split step; dal 1: kavisli vuruş
        public const float DT = 1f / 60f;   // BotMac ile aynı kare; Match.Update içeride 1/240 adımlar
        public const int KARE_KARAR = 4;    // 15 karar/sn: insan kaydırmasının tepki hızına yakın, eğitimi 4 kat hızlandırır
        const int KARE_TAVAN = 60 * 60 * 30;   // 30 dk oyun süresi: kilitlenen maç (ör. hiç servis atmayan ajan) kesilir

        // Game/Ayar.cs kopyası (Core'da değil, Game'de duruyor). Oyunda değişirse burası da değişir; rapor başlığı değerleri yazar.
        public static readonly float[] ZORLUK_RAKIP = { .85f, 1f, 1f, 1.15f };
        public static readonly float[] ZORLUK_LASTIK = { 1f, .7f, .3f, 0f };
        public static readonly string[] ZORLUK_AD = { "Kolay", "Orta", "Zor", "Usta" };

        public Match M; public OrtamAyar ayar = new OrtamAyar();
        public float vurusOdulu = .01f, servisCezasi = .002f;   // küçük biçimlendirme; asıl ödül sayı (±1)
        public RaporToplayici rapor;   // null = eğitim (sayım yok)
        // İnsan sınırları (2026-12-13, r7 sonrası): ilk ajan saniyede 15 kusursuz kararla oynadı ve her yerde %100 kazandı, zorluk
        // eğrisi ölçülemedi. insan = true: eylem GECIKME karar (≈200 ms, görsel tepki süresi) sonra uygulanır, kaydırmanın yönü/hızı
        // ve isabeti (dist) saçılır, elle koşu hedefi ±25 cm kayar. Sayılar tahmin (mobil oyuncu dokunuşu), gözlem sözleşmesi aynı.
        public bool insan = true;
        public const int GECIKME = 3; const float ISABET_S = 26, YON_S = 25, HIZ_S = .15f, KOSU_S = .25f;
        readonly float[][] bekC = new float[GECIKME + 1][]; readonly int[][] bekD = new int[GECIKME + 1][]; int bekI, bekN;
        System.Random ir = new System.Random(1);
        float Gauss() { double u = 1 - ir.NextDouble(), v = ir.NextDouble(); return (float)(Math.Sqrt(-2 * Math.Log(u)) * Math.Cos(2 * Math.PI * v)); }
        float odul; int kare; int sonVuran = -1; readonly string[] sonVurus = new string[2];

        public bool Bitti { get { return M == null || M.over || kare >= KARE_TAVAN; } }
        public bool Kesildi { get { return M != null && !M.over && kare >= KARE_TAVAN; } }

        public void Kur(OrtamAyar a)
        {
            ayar = a; kare = 0; odul = 0; sonVuran = -1; sonVurus[0] = sonVurus[1] = null; bekN = 0; bekI = 0; ir = new System.Random(a.seed * 7 + 3);
            int z = Math.Max(0, Math.Min(3, a.zorluk));
            M = new Match(a.seed, new MatchOptions { easy = a.kolay, target = a.hedef, stil = KariyerVeri.Rakip(a.g), rakipK = ZORLUK_RAKIP[z], sert = z >= 2, lastik = ZORLUK_LASTIK[z] });
        }

        public float OdulAl() { var r = odul; odul = 0; return r; }

        public bool ServisAtabilir { get { return M.s == null && !M.between && M.server == "me" && M.wait <= 0 && !M.over && M.svPending == null; } }
        public bool Vurabilir { get { return M.HitWindow(); } }

        static float N(float v, float a, float b) { return Math.Max(-1f, Math.Min(1f, (v - a) / (b - a) * 2f - 1f)); }

        // 26 sayı, hepsi ~[-1, 1]. Kort: x enine [0, CW], y boyuna; ben y > NET, rakip y < NET.
        public void Gozlem(float[] o)
        {
            var me = M.me; var op = M.op; var s = M.s; int i = 0;
            o[i++] = N(me.x, 0, Court.CW); o[i++] = N(me.y, Court.NET, Court.L);
            o[i++] = N(op.x, 0, Court.CW); o[i++] = N(op.y, 0, Court.NET);
            bool var_ = s != null && !s.dead;
            o[i++] = var_ ? 1 : 0;
            o[i++] = var_ ? N(s.x, 0, Court.CW) : 0; o[i++] = var_ ? N(s.y, 0, Court.L) : 0; o[i++] = var_ ? N(s.z, 0, 8) : 0;
            o[i++] = var_ ? Math.Max(-1, Math.Min(1, s.vx / 30)) : 0; o[i++] = var_ ? Math.Max(-1, Math.Min(1, s.vy / 30)) : 0; o[i++] = var_ ? Math.Max(-1, Math.Min(1, s.vz / 30)) : 0;
            Reach R; bool pen = M.ReachInfo(out R);
            o[i++] = pen ? 1 : 0; o[i++] = pen && R.lunge ? 1 : 0; o[i++] = pen && R.over ? 1 : 0; o[i++] = pen && R.kill ? 1 : 0; o[i++] = pen ? Math.Min(1, R.d / 3) : 0;
            o[i++] = ServisAtabilir ? 1 : 0; o[i++] = M.server == "me" ? 1 : 0; o[i++] = M.between ? 1 : 0;
            o[i++] = Math.Min(1f, M.sc[0] / (float)ayar.hedef); o[i++] = Math.Min(1f, M.sc[1] / (float)ayar.hedef);   // uzatmada 1de durur
            o[i++] = me.nefes; o[i++] = op.nefes;
            o[i++] = var_ && s.from == "me" ? 1 : 0;
            o[i++] = ayar.kolay ? 1 : 0; o[i++] = ayar.zorluk / 3f;
        }

        // c: 0-1 koşu hedefi (x, y), 2 kaydırma yanı, 3 kaydırma ileri/geri, 4 hız, 5 taraf (forehand/backhand ipucu).
        public void Eylem(float[] c, int[] d)
        {
            if (insan)
            {   // halka tampon: bu kararı sıraya koy, GECIKME karar önceki kararı uygula (ilk kararlarda bekle)
                if (bekC[0] == null) for (int i = 0; i <= GECIKME; i++) { bekC[i] = new float[SUREKLI]; bekD[i] = new int[AYRIK.Length]; }
                Array.Copy(c, bekC[bekI], SUREKLI); Array.Copy(d, bekD[bekI], AYRIK.Length); bekI = (bekI + 1) % (GECIKME + 1);
                if (++bekN <= GECIKME) { if (ServisAtabilir) odul -= servisCezasi; return; }
                c = bekC[bekI]; d = bekD[bekI];
            }
            if (!ayar.kolay)
            {
                float x = (c[0] + 1) / 2 * Court.CW, y = Court.NET + .3f + (c[1] + 1) / 2 * (Court.L + .5f - Court.NET - .3f);
                if (insan) { x += Gauss() * KOSU_S; y += Gauss() * KOSU_S; }
                M.RunTo(x, y, .3f);
            }
            if (d[0] == 1 && Vurabilir)
            {
                float dy = 120 + (c[3] + 1) / 2 * (-300 - 120);   // +120 (geri, yumuşak) … −300 (öne, sert): BotMac'in aralığı
                float dx = c[2] * 150, sp = .4f + (c[4] + 1), dist = 30;
                if (insan) { dx += Gauss() * YON_S; dy *= 1 + Gauss() * HIZ_S; sp = Math.Max(.3f, sp * (1 + Gauss() * HIZ_S)); dist = Math.Abs(Gauss()) * ISABET_S; }
                M.SwipeShot(new SwipeInput { dx = dx, dy = dy, speed = sp, R = 40, dist = dist, side = c[5] < 0 ? -1 : 1, curved = d[1] == 1 });
            }
            else if (d[0] == 2 && ServisAtabilir)
            {
                float sp = .4f + (c[4] + 1), dx = c[2] * 80; if (insan) { dx += Gauss() * YON_S * .5f; sp = Math.Max(.3f, sp * (1 + Gauss() * HIZ_S)); }
                M.SwipeServe(dx, -60 - (c[3] + 1) / 2 * 140, sp);
            }
            else if (d[0] == 3) M.OnTouchDown();
            if (ServisAtabilir) odul -= servisCezasi;   // servisi bekletmek ödülsüz kalmasın, yoksa ajan maçı dondurmayı öğrenir
        }

        public void Ilerle()
        {
            for (int k = 0; k < KARE_KARAR && !Bitti; k++)
            {
                M.Update(DT); kare++;
                for (int e = 0; e < M.events.Count; e++)
                {
                    var ev = M.events[e];
                    if (ev.kind == Ev.Hit)
                    {
                        int w = ev.who == "me" ? 0 : 1; sonVurus[w] = ev.text ?? ev.type; sonVuran = w;
                        if (w == 0) { odul += vurusOdulu; if (rapor != null) rapor.Vurus(ayar, sonVurus[0], ev.serve); }
                    }
                    else if (ev.kind == Ev.Point)
                    {
                        bool ben = ev.who == "me"; odul += ben ? 1 : -1;
                        if (rapor != null) rapor.Sayi(ayar, ben, (int)ev.k, ev.text, sonVuran == 0, sonVuran >= 0 ? sonVurus[sonVuran] : "servis yok");
                        sonVuran = -1; sonVurus[0] = sonVurus[1] = null;
                    }
                }
                M.events.Clear();
            }
            if (Bitti && rapor != null) rapor.Mac(ayar, M.sc[0], M.sc[1], Kesildi);
        }

        // Sezgisel politika: ML-Agents Heuristic() ve Unity'siz deneme bunu kullanır. BotMac.Bot'tan daha kararlı (her pencerede
        // vurur, servisi bekletmez, elle koşuda topun duruş noktasına gider) ki rapor tabanı "eğitimsiz ama makul oyuncu" olsun.
        readonly Random rng = new Random(11);
        public void Sezgisel(float[] c, int[] d)
        {
            for (int i = 0; i < c.Length; i++) c[i] = 0; d[0] = 0; d[1] = 0;
            float x, y;
            if (!ayar.kolay)
            {
                if (M.DurusNoktasi(out x, out y)) { c[0] = N(x, 0, Court.CW); c[1] = N(y, Court.NET + .3f, Court.L + .5f); }
                else { c[0] = 0; c[1] = -.2f; }   // orta, biraz önde bekle
            }
            if (ServisAtabilir && rng.NextDouble() < .1) { d[0] = 2; c[2] = (float)(rng.NextDouble() * 2 - 1); c[3] = (float)(rng.NextDouble() * 2 - 1); c[4] = (float)(rng.NextDouble() * 2 - 1); return; }
            if (Vurabilir && rng.NextDouble() < .35)
            {
                d[0] = 1; c[2] = (float)(rng.NextDouble() * 2 - 1); c[3] = (float)(rng.NextDouble() * 1.6 - .4); c[4] = (float)(rng.NextDouble() * 2 - 1);
                c[5] = rng.NextDouble() < .5 ? -1 : 1; d[1] = rng.NextDouble() < .1 ? 1 : 0; return;
            }
            if (M.s != null && M.s.from == "op" && rng.NextDouble() < .05) d[0] = 3;
        }
    }

    // Rapor planı: her (zorluk, basamak) için n maç. Ortam bitince sıradakini alır; bitince null.
    public sealed class RaporPlani
    {
        readonly Queue<OrtamAyar> kuyruk = new Queue<OrtamAyar>();
        public int Toplam { get; private set; }
        public RaporPlani(int[] zorluklar, bool kolay, int hedef, int n)
        {
            int seed = 1000;
            foreach (int z in zorluklar)
                for (int g = 0; g < KariyerVeri.TUR * KariyerVeri.BASAMAK; g++)
                    if (KariyerVeri.Var(g))
                        for (int i = 0; i < n; i++) kuyruk.Enqueue(new OrtamAyar { g = g, zorluk = z, kolay = kolay, hedef = hedef, seed = seed++ });
            Toplam = kuyruk.Count;
        }
        public OrtamAyar Siradaki() { return kuyruk.Count > 0 ? kuyruk.Dequeue() : null; }
        public int Kalan { get { return kuyruk.Count; } }
    }
}
