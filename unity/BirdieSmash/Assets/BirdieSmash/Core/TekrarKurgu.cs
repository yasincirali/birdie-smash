// Sayı tekrarının kurgusu (2026-12-22, yasin: "Sayı tekrar kesitleri de cool açı ve görselde olmalı gerçekçi açılarda olmalı" ve
// "profesyonel bir spor yayınları kurgucusu gibi üret bu sahneleri"). Saf C#: kamera yerleri, çekim sırası, hız ve kadraj Unity'siz
// ölçülür (tool/unity_test/TekrarOlc.cs), aynı sayılar önizlemede ve oyunda çizer. GameRootTekrar yalnız sonucu kameraya yazar.
//
// Kaynak: BWF World Tour TV Production Guidelines. Kamera planı: 1 ana, 2 yakın takip, 3/7 dip çizgi sağ/sol, 4/5 yan, 6 el,
// 8 file (A-panoların ARKASINDA), 9 karşı, 10 genel; yarı final ve finalde vinç (jib). Bütün kameralar A-pano sınırının dışında.
// Tekrar: en uygun açı seçilir, aynı an birden çok açıdan verilebilir, tekrar silme geçişiyle (wipe) açılıp kapanır.
// Kurgu kuralları (yayın yönetmenliği):
//  - Bir tekrar = tek soru. Önce NASIL vurdu (yakın, ağır), sonra NEREYE düştü (geniş, topu izler). Fazla kesme yok: en çok iki çekim.
//  - Kesme hareketin üstünde: temastan sonra, raket inerken. İkinci çekim temastan bir an önce başlar (aynı an iki açıdan: göz bağlar).
//  - 180° kuralı: iki kamera kortun AYNI yanında; top iki çekimde de ekranda aynı yöne gider (YonIsareti ölçümü denetler).
//  - Hız vuruşta en düşük, koşuda ve uçuşta yüksek (EVS kolu gibi); düşüşte bir kez daha yavaşlar.
//  - Kamera ayaktadır: yalnız çevirme (pan/tilt), zum ve çok küçük itme; yalnız vinç yer değiştirir (≤ 1 m/sn).
// Dünya koordinatı (Unity): x sağ, y yukarı, z fileden rakibe +; ben z < 0. Kit.W ile aynı.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public static partial class TekrarKurgu
    {
        // Hangi sayıdan sonra tekrar gelir (2026-12-23, yasin: "Bu pozisyon tekrarlarını da biraz azaltabiliriz"). Önce maçta 3 tekrar ve en az 3 sayı
        // ara vardı, uzun ralli araya uymuyordu; kısa maçta arka arkaya sayılarda tekrar çıkabiliyordu. Maç başına sayım: TekrarOlc.cs `say`.
        public const int RALLI = 12, ARA = 6;                                  // RALLI: uzun ralli sayılan vuruş; ARA: iki tekrar arasında en az sayı
        public static int Tavan(int hedef) { return hedef <= 11 ? 1 : 2; }     // 5, 7 ve 11 sayılık maçta 1; 15 ve 21 sayılıkta 2
        // sayiNo: maçta oynanan toplam sayı; sonSayi: son tekrarın sayısı (yoksa çok küçük); olan: bu maçta gösterilen tekrar
        public static bool Olur(bool smac, int ralli, int hedef, int olan, int sayiNo, int sonSayi)
        { return (smac || ralli >= RALLI) && olan < Tavan(hedef) && sayiNo - sonSayi >= ARA; }

        public struct V
        {
            public float x, y, z; public V(float a, float b, float c) { x = a; y = b; z = c; }
            public static V operator +(V a, V b) { return new V(a.x + b.x, a.y + b.y, a.z + b.z); }
            public static V operator -(V a, V b) { return new V(a.x - b.x, a.y - b.y, a.z - b.z); }
            public static V operator *(V a, float k) { return new V(a.x * k, a.y * k, a.z * k); }
            public float Boy { get { return (float)Math.Sqrt(x * x + y * y + z * z); } }
            public static float Ic(V a, V b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
            public static V Capraz(V a, V b) { return new V(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); }
            public static V Ara(V a, V b, float k) { return a + (b - a) * k; }
            public V Birim { get { float n = Boy; return n > 1e-6f ? this * (1 / n) : new V(0, 0, 1); } }
        }

        // Tekrar türü: seçim vuruşun adından (Shuttle.vurus / type) ve vuruş yerinden.
        public enum Tur { Smac, Sicrama, FileOnu, Ralli }
        // Kamera yerleri (BWF planındaki karşılığı).
        public enum Yer { File, FileKarsi, Dip, Vinc, Karsi }

        public class Cekim
        {
            public Yer yer; public float bas, son;      // kayıt zamanı aralığı
            public V k0, k1;                             // kamera yeri: çekim başı ve sonu (File'da 10 cm itme, Vinç'te yol; ötekiler sabit)
            public bool topuIzle;                        // false: oyuncu ortada; true: oyuncudan topun düşeceği yere çevirme + zum
            public float enAz0, enAz1;                   // çekim ölçeği: öznenin uzaklığında kadrajın en küçük dikey boyu (m)
            public V kay; public V yon0, yon1; public float tv0, tv1;   // çözülen kadraj (Coz)
            public float cevir = .85f; public bool bensiz; public List<Ornek> ornek;   // çevirmenin uçuşa oranı; vinçte düşüş kadrajı bensiz (Yarim: vuran kenarda yarım kalmasın)
            // sinematik sahneler (TekrarSahne.cs)
            public Sahne sahne; public bool devam, dip; public float a0, a1, r0, r1, y0, y1, don, yavas = .3f, ucus = .8f, tepe, inis; public float[] saat, tvT; public V[] yonT; public V k2, k3;   // devam: önceki çekimden kesmesiz sürer
            public float sure, hizCarp = 1;              // ekrandaki süre (sn, hızlar uygulanmış); süre tavanı için çarpan
        }
        public class Girdi
        {
            public float tVurus, tSayi, ilk, son;        // kayıt saatinde: son vuruşum, sayı, tamponun başı ve sonu
            public string vurus;                         // son vuruşumun adı (Shuttle.vurus / type)
            public Func<float, V> ben, rakip, top;       // kayıttan: ayak noktaları (zıplama y'de) ve topun merkezi
            public int el = 1;                          // vuranın raket eli (1 sağ, −1 sol): kamera raket kolunun yanında
            public Func<float, V[]> rakipAyak;           // rakibin ayakları (sol bilek, sol burun, sağ bilek, sağ burun); null: kökten hazır duruş
            public float asp = .462f;                    // ekran eni / boyu
        }
        public class Kurgu
        {
            public Tur tur; public int yan; public List<Cekim> cekim = new List<Cekim>(); public V dus, temas; public float sure;
            public float tVurus, tDus, donma, asp; public Func<float, V> ben, rakip, top; public V[][] ayak; public float puan;   // ayak: düşüşten sonraki üç anda rakibin ayakları (Binme)
        }

        // ---- kamera yerleri (m). File kamerası: yan pano sırasının filedeki boşluğunda (|z| < 1,9), pano çizgisinin hizasında.
        // Dip: arka panonun arkasındaki kamera koridorunda, kortun köşesine yakın. Vinç: aynı koridorda, kolu 2,7–3,5 m.
        public const float FILE_X = 4.12f, FILE_Z = 1.3f, DIP_X = 2.5f, DIP_Y = 1.25f, DIP_Z = -8.85f, KORIDOR = 1.4f;
        public const float SURE_AZAMI = 2.6f;   // 2026-12-25: 3,2 → 2,6 (yasin: "arcade hız hissini de öldürmemeli"); kısalan koşu ve uçuş, temas ve düşüş aynı ağırlıkta
        public const float KESME = .13f, BINDIRME = .05f, SONRA = .28f;   // temastan sonra kesme; ikinci çekim temastan önce başlar; düşüşten sonra bekleme
        const float SERIT = .8f, YANPAY = .86f; // kadrajın kullanılabilir payı: üst/alt "TEKRAR" şeritleri %8 + nefes; yanlarda %14
        const float TV_AZ = .1f, TV_COK = .52f; // objektif sınırı: dikey yarım açı 6°–27,5° (gerçek yayın kamerasının orta-uzun ucu)

        public static Tur TurSec(string vurus, V ben)
        {
            if (vurus == "jump") return Tur.Sicrama;
            bool file = ben.z > -2.6f;   // kısa servis çizgisinin (1,98) bir adım gerisine kadar
            if (file && vurus != "clear" && vurus != "lift") return Tur.FileOnu;
            if (vurus == "smash" || vurus == "kill") return Tur.Smac;
            return Tur.Ralli;
        }

        // Kortun hangi yanından: önce oyuncunun karşı yanı. File önünde top o yandan ayakkabının ardında ya da üstünde kalıyorsa ve oyuncu
        // öbür kameraya fazla yakın değilse bütün tekrar öbür yandan çekilir (iki çekim yine aynı yanda: 180° kuralı bozulmaz).
        public static Kurgu Kur(Girdi g)
        {
            if (Yeni) { var sk = SahneKur(g); if (sk != null) return sk; }
            float x = g.ben(g.tVurus).x; int y = x * g.el > .35f ? -g.el : g.el; var k = KurYan(g, y); if (k.tur != Tur.FileOnu || k.puan < .1f || -y * x > 1.2f) return k;
            var o = KurYan(g, -y); return o.puan < k.puan - .1f && Tam(o) ? o : k;
        }
        // Vuruş çekiminde ayaklar ve temas noktası kadrajın içinde mi (yakın kamerada taşabilir).
        static bool Tam(Kurgu k)
        {
            V p, b; float tv, x, y; Kamera(k, k.cekim[0], k.tVurus, out p, out b, out tv); foreach (V w in new[] { k.temas, k.ben(k.tVurus) }) { Izdus(p, b, tv, k.asp, w, out x, out y); if (Math.Abs(x) > .92f || Math.Abs(y) > .84f) return false; } return true;
        }
        static Kurgu Temel(Girdi g, int yan)
        {
            var k = new Kurgu { ben = g.ben, rakip = g.rakip ?? (t => new V(0, 0, 50)), top = g.top, asp = g.asp, tVurus = g.tVurus };
            V b = g.ben(g.tVurus); k.tur = TurSec(g.vurus, b); k.temas = g.top(g.tVurus);
            // Vuruş donması: oyun temasta 60–160 ms durur ve kayıt bunu olduğu gibi taşır; .3× oynatınca yarım saniyelik donuk kare
            // olurdu. Kaç sn sürdüğü topun kıpırdamadığı süreden okunur, oynatma o aralığı hızlı geçer (Hiz).
            while (k.donma < .25f && (g.top(g.tVurus + k.donma + 1 / 120f) - k.temas).Boy < .03f) k.donma += 1 / 120f;
            float tV = g.tVurus + k.donma;
            k.tDus = Math.Max(tV + .1f, Math.Min(g.tSayi, g.son)); k.dus = g.top(k.tDus);
            // Yan: oyuncunun karşı yanı (kamera uzak kalır, sahne derinleşir); ortadayken raket kolunun yanı (+x: sağ elli, −x: solak; raket öne açık).
            k.yan = yan;
            Func<float, V[]> fa = t => (g.rakipAyak != null ? g.rakipAyak(t) : null) ?? HazirAyak(k.rakip(t)); k.ayak = new[] { fa(k.tDus), fa(k.tDus + SONRA / 2), fa(k.tDus + SONRA) };
            return k;
        }
        static Kurgu KurYan(Girdi g, int yan)
        {
            var k = Temel(g, yan); float tV = g.tVurus + k.donma;
            float s = k.yan, once;
            var c1 = new Cekim(); var c2 = new Cekim { topuIzle = true };
            switch (k.tur)
            {
                case Tur.Sicrama:   // alçak file kamerası: sıçrama tribünün üstüne, tavana açılır; sonra vuruşun arkasından düşüşe
                    once = .62f; c1.yer = Yer.File; c1.k0 = new V(s * FILE_X, .62f, -FILE_Z); c1.k1 = new V(s * (FILE_X - .06f), .62f, -FILE_Z - .1f); c1.enAz0 = 4f; c1.enAz1 = 3.7f;
                    c2.yer = Yer.Dip; c2.k0 = c2.k1 = new V(s * DIP_X, DIP_Y, DIP_Z); c2.enAz0 = 4.2f; c2.enAz1 = 3.4f; break;
                case Tur.Smac:
                    once = .55f; c1.yer = Yer.File; c1.k0 = new V(s * FILE_X, 1.05f, -FILE_Z); c1.k1 = new V(s * (FILE_X - .06f), 1.05f, -FILE_Z - .1f); c1.enAz0 = 3.8f; c1.enAz1 = 3.5f;
                    c2.yer = Yer.Dip; c2.k0 = c2.k1 = new V(s * DIP_X, DIP_Y, DIP_Z); c2.enAz0 = 4.2f; c2.enAz1 = 3.4f; break;
                case Tur.FileOnu:   // bant hizasında kendi yanımız: temas ve topun bandı geçişi; sonra filenin öbür yanından düşüş
                    once = .5f; c1.yer = Yer.File; c1.k0 = new V(s * FILE_X, 1.3f, -.95f); c1.k1 = new V(s * (FILE_X - .06f), 1.3f, -1f); c1.enAz0 = 3.5f; c1.enAz1 = 3.2f;
                    c2.yer = Yer.FileKarsi; c2.k0 = c2.k1 = new V(s * FILE_X, .95f, FILE_Z); c2.enAz0 = 3.2f; c2.enAz1 = 2.8f; break;
                default:            // uzun ralli: vuruşa kısa bir yakın, sonra vinç bütün uçuşu ve iki oyuncuyu gösterir
                    once = .42f; c1.yer = Yer.File; c1.k0 = new V(s * FILE_X, 1.25f, -FILE_Z); c1.k1 = c1.k0; c1.enAz0 = 3.6f; c1.enAz1 = 3.5f;
                    c2.yer = Yer.Vinc; c2.k0 = new V(s * 2.6f, 3.6f, DIP_Z); c2.k1 = new V(s * 2.0f, 3.0f, DIP_Z); c2.enAz0 = 4.6f; c2.enAz1 = 4.6f; break;
            }
            c1.bas = Math.Max(g.ilk, g.tVurus - once); c1.son = tV + KESME;
            c2.bas = c2.yer == Yer.FileKarsi ? tV : Math.Max(g.ilk, g.tVurus - BINDIRME); c2.son = Math.Max(Math.Min(k.tDus + SONRA, g.son), c2.bas + .3f);
            k.cekim.Add(c1); k.cekim.Add(c2);
            // Süre tavanı: vuruş çekimine dokunulmaz. Uçuş önce en çok gerçek hıza (1,1×) kadar hızlanır; yetmezse ikinci çekim uçuşun
            // sonundan başlar (yayında olduğu gibi aradaki uçuş atlanır, düşüş atlanmaz).
            c1.sure = Sure(k, c1); c2.sure = Sure(k, c2); float yer2 = SURE_AZAMI - c1.sure;
            if (c2.sure > yer2) { float ucus = Ucus(k); c2.hizCarp = Math.Min(c2.sure / yer2, 1.1f / ucus); c2.sure = Sure(k, c2); while (c2.sure > yer2 && c2.bas < k.tDus - .5f) { c2.bas += 1 / 60f; c2.sure = Sure(k, c2); } }
            k.sure = c1.sure + c2.sure; Coz(k, c1); Coz(k, c2);
            // İkinci çekimin yeri: önce kurgudaki yer; top rakibin ayakkabısına biniyorsa, ben düşüş yerinin önünde duruyorsam ya da kadraj
            // kenarında yarım kalıyorsam kamera aynı yanda kayar ya da yükselir (yasin 2026-12-22, file önünde beyaz top beyaz ayakkabının
            // üstünde seçilmiyordu: "Evet, kaydır"). Her adım bir bedel taşır: kazanç yoksa yer değişmez. Son iki file adımı kendi yarımızın
            // yanıdır (düşüş ağın arkasından görünür): top ayakkabının dış yanına değdiğinde en açık görüş oradan.
            {
                V a0 = c2.k0, a1 = c2.k1; float en = Puan(k, c2), ix = 0, iy = 0, iz = 0; bool dip = c2.yer != Yer.FileKarsi;
                foreach (float dy in dip ? DIP_Y_ARA : FILE_Y_ARA) foreach (float d in dip ? DIP_X_ARA : FILE_Z_ARA)
                {
                    if (en < .05f) break; float dx = dip ? s * d : 0, dz = dip ? 0 : d;
                    Tasi(c2, a0, a1, dx, dy, dz); Coz(k, c2); float e = Puan(k, c2) + .015f * Math.Abs(d) + .02f * dy; if (e < en - .01f) { en = e; ix = dx; iy = dy; iz = dz; }
                }
                Tasi(c2, a0, a1, ix, iy, iz); Coz(k, c2);
                // Vuran hâlâ kenarda yarım kalıyorsa: çevirme erken biter (kadrajdan hızlı çıkar) ya da vinç yalnız düşüşe iner.
                if (Yarim(k, c2) > YARIM)
                {
                    float iyi = en, icv = c2.cevir; bool ib = false;
                    foreach (bool bz in c2.yer == Yer.Vinc ? new[] { false, true } : new[] { false }) foreach (float cv in CEVIR_ARA) foreach (float d in dip ? DIP_X_ARA : FILE_Z_ARA)
                    {
                        if (iyi < .05f) break; float dx = dip ? s * d : ix, dz = dip ? iz : d; c2.cevir = cv; c2.bensiz = bz; Tasi(c2, a0, a1, dx, iy, dz); Coz(k, c2);
                        float e = Puan(k, c2) + .015f * Math.Abs(d) + .02f * iy + .05f * (.85f - cv) + (bz ? .03f : 0); if (e < iyi - .01f) { iyi = e; icv = cv; ib = bz; ix = dx; iz = dz; }
                    }
                    en = iyi; c2.cevir = icv; c2.bensiz = ib; Tasi(c2, a0, a1, ix, iy, iz); Coz(k, c2);
                }
                k.puan = en;
            }
            return k;
        }
        static readonly float[] DIP_X_ARA = { 0, .8f, -.8f, -1.6f, 1.3f }, DIP_Y_ARA = { 0, .7f }, FILE_Z_ARA = { 0, -.4f, .5f, 1.2f, 2f, 2.8f, -3.4f, -4.2f }, FILE_Y_ARA = { 0, .5f, 1f, 1.6f };
        static void Tasi(Cekim c, V a0, V a1, float x, float y, float z) { var d = new V(x, y, z); c.k0 = a0 + d; c.k1 = a1 + d; }
        static float Puan(Kurgu k, Cekim c) { return (c.yer == Yer.FileKarsi && c.k0.z > 0 ? 0 : Engel(k, c)) + .8f * Binme(k, c) + Math.Min(.5f, Math.Max(0, Yarim(k, c) - YARIM)); }
        // Vuran oyuncunun ikinci çekimde kadraj kenarında kesintisiz yarım kaldığı en uzun ekran süresi (sn). Çevirme sırasında kenardan geçmesi
        // olağan; kenarda takılıp kalması değil: ya tam görünür ya hiç.
        public const float YARIM = .2f; static readonly float[] CEVIR_ARA = { .85f, .6f, .42f };
        // Kayıttan okunan yerler çekim başına bir kez toplanır (Hazirla): aday kadrajlar yalnız hesap yapar, tekrar açılırken kare düşmez.
        public struct Ornek { public float t; public V ben, top; }
        static List<Ornek> Hazirla(Kurgu k, Cekim c)
        { var l = new List<Ornek>(); for (float t = c.bas; t < c.son; t += Hiz(k, c, t) * YDT) l.Add(new Ornek { t = t, ben = k.ben(t), top = Ortalama(k.top, t, c) }); return l; }
        const float YDT = 1 / 30f;
        public static float Yarim(Kurgu k, Cekim c)
        {
            if (c.ornek == null) c.ornek = Hazirla(k, c); float en = 0, kos = 0;
            foreach (var o in c.ornek)
            {
                V p, b; float tv, sx, sy, u = c.son > c.bas ? Yum((o.t - c.bas) / (c.son - c.bas)) : 0; p = V.Ara(c.k0, c.k1, u); Izle(k, c, o.t, p, o.top, out b, out tv);
                float z = Izdus(p, b, tv, k.asp, o.ben + new V(0, 1.1f, 0), out sx, out sy), h = .45f / Math.Max(.1f, z) / (tv * k.asp);
                float pay = z < .3f || Math.Abs(sy) - 1 / z / tv > .84f ? 0 : (Math.Min(1, sx + h) - Math.Max(-1, sx - h)) / (2 * h); if (pay > .08f && pay < .92f) en = Math.Max(en, kos += YDT); else kos = 0;
            }
            return en;
        }
        // Hazır duruştaki ayaklar (yüzü fileye dönük): iskelet verilmezse.
        static V[] HazirAyak(V r) { float o = r.z >= 0 ? -1 : 1; return new[] { new V(r.x - .28f, .1f, r.z), new V(r.x - .28f, .1f, r.z + o * .37f), new V(r.x + .28f, .1f, r.z), new V(r.x + .28f, .1f, r.z + o * .37f) }; }
        // Yerdeki topla rakibin ayakkabısı arasında ekranda görünen boşluk (topun uzaklığında metre; eksi: biniyor). Top oyunda 3,2 kat
        // büyütülmüş çizilir (yarıçap ~10 cm), ayakkabı ~11 cm yarıçaplı kapsül.
        public const float TOP_R = .1f, AYK_R = .11f, BOSLUK = .03f, ARDINDA = .2f;
        public static float AyakAra(Kurgu k, V p, int an)   // an: 0 düşüş, 1 ve 2 sonrası
        {
            V m = new V(k.dus.x, Math.Max(k.dus.y, TOP_R * .8f), k.dus.z), f = (m - p).Birim, r = V.Capraz(new V(0, 1, 0), f).Birim, u = V.Capraz(f, r); float uz = (m - p).Boy, en = 9;
            var l = k.ayak[an]; for (int i = 0; i < 4; i += 2)
                {
                    V a = l[i] - p, b = l[i + 1] - p; float za = Math.Max(.2f, V.Ic(a, f)), zb = Math.Max(.2f, V.Ic(b, f)), ax = V.Ic(a, r) * uz / za, ay = V.Ic(a, u) * uz / za, bx = V.Ic(b, r) * uz / zb, by = V.Ic(b, u) * uz / zb;
                    float dx = bx - ax, dy = by - ay, n = dx * dx + dy * dy, t = n > 1e-8f ? Math.Max(0, Math.Min(1, -(ax * dx + ay * dy) / n)) : 0, x = ax + dx * t, y = ay + dy * t;
                    float ara = (float)Math.Sqrt(x * x + y * y) - TOP_R - AYK_R; if (ara < 0 && za + (zb - za) * t < uz) ara -= ARDINDA;   // ayakkabı önde: top seçilmemekle kalmaz, görünmez
                    en = Math.Min(en, ara);
                }
            return en;
        }
        // Üç anın ortalaması: rakip adım atar, hiçbir yer hepsinde açık olmayabilir.
        static float Binme(Kurgu k, Cekim c) { float s = 0; for (int i = 0; i < 3; i++) s += Math.Max(0, Math.Min(1.5f, (BOSLUK - AyakAra(k, c.k1, i)) / .3f)); return s / 3; }
        // Düşüş anında gövdem düşüş yerini örtüyor mu (1) ya da kadraj kenarında yarım mı (en çok .8)? 0 = temiz.
        static float Engel(Kurgu k, Cekim c)
        {
            float en = 0; for (int i = 0; i < 3; i++)
            {
                float t = k.tDus + (i - 1) * .14f; V p, b; float tv, sx, sy, dx, dy; Kamera(k, c, t, out p, out b, out tv); V me = k.ben(t);
                float z = Izdus(p, b, tv, k.asp, new V(me.x, 1f, me.z), out sx, out sy), zd = Izdus(p, b, tv, k.asp, k.dus, out dx, out dy); if (z < .3f) continue;
                float yarim = .48f / z / (tv * k.asp), alt = Math.Abs(sx) - yarim, ust = Math.Abs(sx) + yarim;
                if (z < zd && Math.Abs(sx - dx) < yarim + .05f) en = Math.Max(en, 1); else if (alt < 1 && ust > 1) en = Math.Max(en, .8f * Math.Min(1, (1 - alt) / yarim));
            }
            return en;
        }

        // ---- kadraj çözümü: gösterilecek noktalar (oyuncu ayaktan raket ucuna, temas, düşüş yeri, rakip) kullanılabilir alana sığar ----
        static void Govde(List<V> l, V ayak, V p, float boy, float yarim)
        {
            V r = V.Capraz(new V(0, 1, 0), (ayak - p).Birim).Birim * yarim; l.Add(new V(ayak.x, ayak.y - .05f, ayak.z) + r * .6f); l.Add(new V(ayak.x, ayak.y - .05f, ayak.z) - r * .6f);
            l.Add(new V(ayak.x, ayak.y + boy, ayak.z)); l.Add(new V(ayak.x, ayak.y + boy * .7f, ayak.z) + r); l.Add(new V(ayak.x, ayak.y + boy * .7f, ayak.z) - r);
        }
        static void Sigdir(V p, List<V> l, float asp, float enAzTv, out V yon, out float tv, float enCok = TV_COK)
        {
            V m = new V(); foreach (var q in l) m = m + q; yon = (m * (1f / l.Count) - p).Birim; tv = enAzTv;
            for (int it = 0; it < 6; it++)
            {
                float x0 = 9, x1 = -9, y0 = 9, y1 = -9; V r = V.Capraz(new V(0, 1, 0), yon).Birim, u = V.Capraz(yon, r);
                foreach (var q in l) { V d = q - p; float z = Math.Max(.05f, V.Ic(d, yon)), x = V.Ic(d, r) / z, y = V.Ic(d, u) / z; x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
                yon = (yon + r * ((x0 + x1) / 2) + u * ((y0 + y1) / 2)).Birim; tv = Math.Max(enAzTv, Math.Max((y1 - y0) / 2 / SERIT, (x1 - x0) / 2 / (asp * YANPAY)));
            }
            tv = Math.Max(TV_AZ, Math.Min(enCok, tv));
        }
        static void Coz(Kurgu k, Cekim c)
        {
            float tV = k.tVurus; V b = k.ben(tV); var l = new List<V>(); float boy = k.temas.y > 1.7f ? 2.35f : 2.0f;
            Govde(l, b, c.k0, boy, .62f); l.Add(k.temas); l.Add(new V(k.temas.x, k.temas.y + .25f, k.temas.z)); V ort = b + new V(0, 1.15f, 0);
            if (!c.topuIzle)
            {   // topun çıkacağı yön (file) tarafında biraz boşluk: bakış payı
                l.Add(new V(k.temas.x, k.temas.y, k.temas.z + .35f)); V y; float tv, u = (ort - c.k0).Boy; Sigdir(c.k0, l, k.asp, c.enAz0 / 2 / u, out y, out tv);
                c.kay = c.k0 + y * u - b; c.tv0 = tv; c.tv1 = tv * c.enAz1 / c.enAz0; return;
            }
            // file karşısı neredeyse sabit durur (kısa uçuşta oyuncudan düşüşe çevirmek savruk olurdu): bandın üstünden düşüşe açık bir kadrajla başlar
            if (c.yer == Yer.FileKarsi) { l.Clear(); V m = V.Ara(k.temas, k.dus, .45f); l.Add(m); l.Add(new V(k.dus.x, .2f, k.dus.z)); l.Add(new V(k.dus.x, 1.6f, k.dus.z)); }
            Sigdir(c.k0, l, k.asp, c.enAz0 / 2 / (ort - c.k0).Boy, out c.yon0, out c.tv0);
            V r = k.rakip(k.tDus), be = k.ben(k.tDus), ds = new V(k.dus.x, Math.Min(k.dus.y, .3f), k.dus.z); float us = (ds - c.k1).Boy, az = c.enAz1 / 2 / us; V yy; float tt;
            V yr = V.Capraz(new V(0, 1, 0), (ds - c.k1).Birim).Birim * .32f; bool rk = false; var e = new List<V> { ds + yr, ds - yr, new V(ds.x, .9f, ds.z), new V(ds.x, -.25f, ds.z) }; Sigdir(c.k1, e, k.asp, az, out c.yon1, out c.tv1);
            foreach (bool ben in c.yer == Yer.Vinc && !c.bensiz ? new[] { false, true } : new[] { false })
            {   // rakip (ve vinçte ben) düşüşün yanına rahat sığıyorsa kadraja girer; sığmıyorsa yalnız düşüş
                var e2 = new List<V>(e); Govde(e2, ben ? be : r, c.k1, ben ? 1.9f : 1.7f, ben ? .4f : .6f); Sigdir(c.k1, e2, k.asp, az, out yy, out tt);
                if (tt < Math.Min(TV_COK - .01f, Math.Max(az, .1f) * (c.yer == Yer.Vinc ? 2.6f : 2f))) { e = e2; c.yon1 = yy; c.tv1 = tt; if (!ben) rk = true; }
            }
            if (!rk) RakipKenar(k, c, r, ds, e, az);
        }

        // Düşüş kadrajına sığmayan rakip kenarda yarım durmaz (r838: küçük iPhone'da balkabağının yarısı): kadraj ondan uzağa kayar, düşüş ekranın
        // DUS_KENAR'ından öteye gitmez; kayma yetmezse rakip bütün girecek kadar açılır, o da olmazsa kadraj eskisi gibi kalır.
        const float RAKIP_EN = .66f, DUS_KENAR = .74f;
        static void RakipKenar(Kurgu k, Cekim c, V r, V ds, List<V> e, float az)
        {
            float sx, sy, dx, dy, z = Izdus(c.k1, c.k1 + c.yon1, c.tv1, k.asp, r + new V(0, 1, 0), out sx, out sy); if (z < .3f) return;
            float h = RAKIP_EN / z / (c.tv1 * k.asp), yon = sx < 0 ? -1 : 1, ic = yon * sx - h; if (ic >= 1) return;   // iç kenarı zaten dışarıda
            Izdus(c.k1, c.k1 + c.yon1, c.tv1, k.asp, ds, out dx, out dy); V sag = V.Capraz(new V(0, 1, 0), c.yon1).Birim; float kay = 1.02f - ic;
            if (-yon * dx <= DUS_KENAR && yon * dx + kay <= DUS_KENAR) { c.yon1 = (c.yon1 - sag * (yon * kay * c.tv1 * k.asp)).Birim; return; }
            V yy; float tt; var e2 = new List<V>(e); Govde(e2, r, c.k1, 1.8f, RAKIP_EN); Sigdir(c.k1, e2, k.asp, az, out yy, out tt); if (tt < Math.Min(TV_COK - .01f, Math.Max(az, .1f) * 2.6f)) { c.yon1 = yy; c.tv1 = tt; }
        }
        static float Yum(float u) { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); }
        static float Ara(float a, float b, float u) { return a + (b - a) * u; }
        static float Ucus(Kurgu k) { return k.tur == Tur.Ralli ? 1.05f : k.tur == Tur.FileOnu ? .75f : .8f; }
        // Oynatma hızı (kayıt sn / ekran sn). İlk çekim: koşu 1,15×, temasın çevresinde süper ağır .3×, savuruşta .8×.
        // İkinci çekim: uçuş .8× (ralli 1,05×: uzun uçuş), düşüşten hemen önce .36×, sonra 1×. Oyunun vuruş donması hızlı geçilir.
        // 2026-12-25 hız rampası: ağır çekim yalnız temasta ve düşüşte; girişi ve çıkışı hızlı, arası oyunun kendi hızında.
        public static float Hiz(Kurgu k, Cekim c, float t)
        {
            if (c.sahne != Sahne.Yok) return SahneHiz(k, c, t);
            float d = t - k.tVurus; if (d >= 0 && d < k.donma - 1 / 120f) return 2.4f; if (d > 0) d -= k.donma;
            if (!c.topuIzle)
            {
                float yavas = k.tur == Tur.Ralli ? .42f : k.tur == Tur.FileOnu ? .36f : .3f;
                return d < 0 ? Ara(1.15f, yavas, Yum((d + .2f) / .14f)) : Ara(yavas, .8f, Yum((d - .04f) / .08f));
            }
            float e = t - k.tDus, u = Ucus(k); return e < 0 ? Ara(u * c.hizCarp, .36f, Yum((e + .13f) / .1f)) : Ara(.36f, 1f, Yum((e - .02f) / .1f));
        }
        static float Sure(Kurgu k, Cekim c) { float s = 0; const float D = 1f / 480f; for (float t = c.bas; t < c.son; t += D) s += D / Hiz(k, c, t); return s; }

        // Kamera pozu: kayıt zamanı t'de çekim c (p yer, bak hedef, tv dikey yarım açının tanjantı). Durumsuz: kayıt baştan sona bilindiği
        // için operatör gecikmesi yok; hedef ±PENCERE sn'lik ortalama (ani adımda sıçramaz).
        const float PENCERE = .2f;
        public static void Kamera(Kurgu k, Cekim c, float t, out V p, out V bak, out float tv)
        {
            if (c.sahne != Sahne.Yok) { SahneKamera(k, c, t, out p, out bak, out tv); return; }
            float u = c.son > c.bas ? Yum((t - c.bas) / (c.son - c.bas)) : 0; p = V.Ara(c.k0, c.k1, u);
            if (!c.topuIzle)
            {   // oyuncuyu izler; dikey takip yarım (sıçrama kadrajın içinde yükselsin, zemin de kaysın)
                V b = Ortalama(k.ben, t, c); float yv = k.ben(k.tVurus).y; bak = new V(b.x, yv + (b.y - yv) * .5f, b.z) + c.kay; tv = Ara(c.tv0, c.tv1, u); return;
            }
            Izle(k, c, t, p, Ortalama(k.top, t, c), out bak, out tv);
        }
        // İkinci çekimin bakışı: p kamera yeri, top yumuşatılmış top yeri.
        static void Izle(Kurgu k, Cekim c, float t, V p, V top, out V bak, out float tv)
        {
            float tV = k.tVurus + k.donma, w = Yum((t - tV) / Math.Max(.12f, (k.tDus - tV) * c.cevir));
            // çevirme yönle ara değerlenir (nokta değil): yakın oyuncudan uzak düşüşe geçişte dönüş hızı eşit; ortada topa doğru bükülür
            V d = V.Ara(c.yon0, c.yon1, w), s = (top - p).Birim; d = V.Ara(d, s, .8f * (float)Math.Sin(Math.PI * w)).Birim;
            tv = (float)Math.Exp(Ara((float)Math.Log(c.tv0), (float)Math.Log(c.tv1), w));
            // top kadrajdan çıkmaz: kenar payını aşan kısım kadar çevirir (yumuşatılmış top yeri; temastan sonra .1 sn'de devreye girer)
            {
                V r = V.Capraz(new V(0, 1, 0), d).Birim, up = V.Capraz(d, r); float z = Math.Max(.2f, V.Ic(s, d)), g = Yum((t - tV) / .1f), xs = .7f * tv * k.asp, ys = .68f * tv, x = V.Ic(s, r) / z, y = V.Ic(s, up) / z;
                float ex = x > xs ? x - xs : x < -xs ? x + xs : 0, ey = y > ys ? y - ys : y < -ys ? y + ys : 0; d = (d + r * (ex * g) + up * (ey * g)).Birim;
            }
            bak = p + d * 5;
        }
        static V Ortalama(Func<float, V> f, float t, Cekim c)
        {
            V s = new V(); float n = 0; for (int i = -4; i <= 4; i++) { float a = i * PENCERE / 4, g = 1 - Math.Abs(i) / 5f; s = s + f(Math.Max(c.bas - .1f, Math.Min(c.son + .1f, t + a))) * g; n += g; } return s * (1 / n);
        }
        // Kadraj: noktanın ekran yeri (−1…1, sağ ve yukarı +); derinlik ≤ 0 ise kameranın arkasında.
        public static float Izdus(V p, V bak, float tv, float asp, V w, out float sx, out float sy)
        {
            V f = (bak - p).Birim, r = V.Capraz(new V(0, 1, 0), f).Birim, up = V.Capraz(f, r), d = w - p; float z = V.Ic(d, f);
            sx = V.Ic(d, r) / Math.Max(.01f, z) / (tv * asp); sy = V.Ic(d, up) / Math.Max(.01f, z) / tv; return z;
        }
    }
}
