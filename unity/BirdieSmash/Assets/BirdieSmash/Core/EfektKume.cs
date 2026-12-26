// Vuruş, düşüş ve sayı efektleri (2026-12-24, yasin: "Vuruş efektleri ışıkları vs bir inceler misin, kalitemize yakışır olmalılar").
// Saf C# (UnityEngine yok): hareket ve dörtgenler burada hesaplanır, Game/Fx.cs tek ağa yazıp tek malzemeyle çizer. Aynı kod Unity'siz
// önizlemede koşar (tool/unity_test/EfektOnizle.cs), oyundaki görüntüyle aynı sayıları verir.
//
// Dil (19 Ara kuralı: ayak ve vuruş hareketi hep net görünür, ışık patlaması yok):
//  - Efekt ışık değil madde ve çizgidir: raketten kopan kaz tüyü, yerden kalkan toz, havayı kesen fırça çizgisi, kâğıt konfeti.
//    Hiçbiri eklemeli karışmaz; parlamaz, arkasındakini beyazlatmaz.
//  - Yön topundur: halka raket yüzünde (normali topun çıkış yönü) açılır, kesikler topun yoluna uzar, toz topun geliş yönüne savrulur.
//  - Güç sayı ve boyla okunur: yumuşak vuruşta yalnız küçük halka, drive'da iki kesik, smaçta tüy + kesik, sıçrayarak smaçta ikinci halka.
//  - Renk raket izi ve parmak iziyle aynı (PlayerView.YAY_*): sert limon, yumuşak gök, orta beyaz; rakibin smacı lila.
//  - Vuruş efektleri gövdenin ve raketin gerisine itilir (`arka`): kameradan aynı yerde aynı boyda görünür, oyuncuyu örtmez.
// Dizi ve tamponlar bir kez ayrılır; vuruş anında ve karede bellek ayrılmaz.
using System;

namespace BirdieSmash.Core
{
    public sealed class EfektKume
    {
        public enum Tur { Tuy, Konfeti, Toz, Halka, Nisan, YerIz, YerHalka, Kesik }
        public struct Renk { public float r, g, b; public Renk(float r, float g, float b) { this.r = r; this.g = g; this.b = b; }
            public Renk Ac(float k) { return new Renk(r + (1 - r) * k, g + (1 - g) * k, b + (1 - b) * k); } }
        struct P
        {
            public Tur tur; public float x, y, z, vx, vy, vz, t, omur, b0, b1, en, don, donH, faz, nx, ny, nz, a, hiz; public int kare, cesit; public bool arka; public Renk c;
        }
        // Kamera ve gövdelerin gerisi: kamera sistemi (dünya), iki oyuncunun kamera derinliği (Fx.Tick yazar).
        public struct Bakis { public float px, py, pz, rx, ry, rz, ux, uy, uz, fx, fy, fz; }
        public const int EN_COK = 128, EN_DORTGEN = 640, KOSE = 11;   // köşe: konum 3, renk 4, doku 2, aşınma 1, gövdenin gerisinde mi 1 (yalnız önizleme okur)
        readonly P[] p = new P[EN_COK]; int n; uint tohum = 2463534242;
        public readonly float[] kose = new float[EN_DORTGEN * 4 * KOSE];
        public int Say { get { return n; } }
        public int Dortgen { get; private set; }
        public int kademe = 2;       // Kalite.Basamak: 0'da sayı yarıya iner, ikinci halka ve kesik çizilmez
        public bool azalt;           // Hareketi azalt: savrulan ve büyüyen hiçbir şey yok; yalnız yer izi söner
        public static readonly Renk BEYAZ = new Renk(1, 1, 1), LIMON = new Renk(.788f, .933f, .294f), GOK = new Renk(.49f, .745f, 1), ACIK_GOK = new Renk(.86f, .95f, 1), ALTIN = new Renk(.976f, .824f, .447f),
            TURUNCU = new Renk(1, .54f, .24f), LILA = new Renk(.914f, .608f, 1), TOZ = new Renk(.90f, .93f, .91f);

        float R() { tohum ^= tohum << 13; tohum ^= tohum >> 17; tohum ^= tohum << 5; return (tohum & 0xffffff) / 16777216f; }
        float R(float a, float b) { return a + (b - a) * R(); }
        public void Tohum(uint t) { tohum = t == 0 ? 1 : t; }
        public void Temizle() { n = 0; Dortgen = 0; pen = new Pen(); }
        int Adet(int k) { return kademe > 0 ? k : (k + 1) / 2; }
        int Yeni(Tur tur, float x, float y, float z, float omur, float b0, float b1, Renk c, float a)
        {
            int i = n; if (n < EN_COK) n++; else { i = 0; for (int k = 1; k < n; k++) if (p[k].t / p[k].omur > p[i].t / p[i].omur) i = k; }   // doluysa en yaşlısı gider
            p[i] = new P { tur = tur, x = x, y = y, z = z, omur = omur, b0 = b0, b1 = b1, en = 1, c = c, a = a, ny = 1 }; return i;
        }
        // Verilen yöne dik iki eksen.
        static void Dik(float x, float y, float z, out float ax, out float ay, out float az, out float bx, out float by, out float bz)
        {
            if (Math.Abs(y) < .95f) { ax = z; ay = 0; az = -x; } else { ax = 1; ay = 0; az = 0; }
            float l = (float)Math.Sqrt(ax * ax + ay * ay + az * az); ax /= l; ay /= l; az /= l; bx = y * az - z * ay; by = z * ax - x * az; bz = x * ay - y * ax;
        }

        // sinif: 0 yumuşak (drop, file, blok), 1 orta (clear, lift), 2 düz sert (drive, push), 3 smaç ve file önü, 4 sıçrayarak smaç. d: topun çıkış yönü (birim).
        public static int Sinif(string tur, bool buyuk, bool arka) { switch (tur) { case "smash": case "jump": case "kill": return arka ? 2 : buyuk ? 4 : 3; case "drive": case "push": return 2; case "drop": case "block": return 0; default: return 1; } }
        public static Renk VurusRenk(int sinif, bool ben) { return sinif >= 3 ? (ben ? (sinif == 4 ? ALTIN : LIMON) : LILA) : sinif == 0 ? ACIK_GOK : BEYAZ; }
        // Halka (2026-12-26, yasin: "vuruş anında top üzerinde çıkan halkaları da gözden geçirelim", "vuruş animasyonunu bozmamalı hem de vuruş için
        // bir etki yarattığı belli olacak şekilde çıkmalı"): darbe gibi okunur: temas anında raket kafasının hemen dışında kalın doğar, hızla açılıp
        // incelir ve uçlarından çekilerek biter. H0, H1: yarıçap (m), HK: ilk kalınlık (yarı, m), HT: ömür. Hep oyuncunun ve raketin gerisinde.
        static readonly float[] H0 = { .15f, .15f, .16f, .17f, .19f }, H1 = { .38f, .43f, .50f, .72f, .86f }, HK = { .054f, .054f, .062f, .086f, .098f }, HT = { .22f, .24f, .22f, .27f, .30f };
        static readonly int[] TUYN = { 0, 1, 1, 4, 6 }, KESN = { 0, 0, 2, 3, 4 };
        public void Vurus(float x, float y, float z, float dx, float dy, float dz, int sinif, bool servis, Renk c, float bekle = 0)
        {
            float l = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz); if (l < 1e-4f) { dx = 0; dy = 0; dz = 1; l = 1; } dx /= l; dy /= l; dz /= l;
            if (azalt) return; float ax, ay, az, bx, by, bz; Dik(dx, dy, dz, out ax, out ay, out az, out bx, out by, out bz);
            if (servis) { int s = Yeni(Tur.Halka, x, y, z, .20f, .10f, .26f, BEYAZ, .9f); p[s].en = .024f; Eksen(s, dx, dy, dz); return; }
            int h = Yeni(Tur.Halka, x, y, z, HT[sinif], H0[sinif], H1[sinif], c, 1); p[h].en = HK[sinif]; p[h].cesit = sinif; Eksen(h, dx, dy, dz);
            if (sinif == 4 && kademe > 0) { int h2 = Yeni(Tur.Halka, x + dx * 1.7f, y + dy * 1.7f, z + dz * 1.7f, .24f, .12f, .40f, c, 1); p[h2].en = .034f; p[h2].cesit = 1; Eksen(h2, dx, dy, dz); p[h2].t = -bekle - .05f; }
            int kn = kademe > 0 ? KESN[sinif] : 0; float a0 = R(0, 6.28f);
            for (int i = 0; i < kn; i++)
            {
                float a = a0 + i * 6.283f / kn + R(-.35f, .35f), r = R(.10f, .24f) * (sinif >= 3 ? 1.35f : 1), ca = (float)Math.Cos(a) * r, sa = (float)Math.Sin(a) * r, geri = R(-.35f, 0);
                int k = Yeni(Tur.Kesik, x + ax * ca + bx * sa + dx * geri, y + ay * ca + by * sa + dy * geri, z + az * ca + bz * sa + dz * geri, R(.13f, .18f) * (sinif >= 3 ? 1.25f : 1), sinif >= 3 ? 1.15f : .75f, sinif >= 3 ? 1.6f : 1.0f, c.Ac(.35f), .85f);
                Eksen(k, dx, dy, dz); float v = sinif >= 3 ? 19 : 11; p[k].vx = dx * v; p[k].vy = dy * v; p[k].vz = dz * v; p[k].en = R(.06f, .10f); p[k].cesit = (int)(R() * 4) & 3; p[k].t = -bekle - .012f * i; p[k].arka = true;
            }
            Tuyler(x, y, z, dx, dy, dz, Adet(TUYN[sinif]), sinif >= 3 ? 5.5f : 2.6f, true);
        }
        void Eksen(int i, float x, float y, float z) { p[i].nx = x; p[i].ny = y; p[i].nz = z; p[i].don = R(0, 6.283f); p[i].arka = true; }
        // Kopan tüy: topun yönünde fırlar, hava onu hemen durdurur (tüyün son hızı ~0,8 m/sn), salınarak iner.
        public void Tuyler(float x, float y, float z, float dx, float dy, float dz, int adet, float v, bool arka)
        {
            if (azalt) return;
            for (int i = 0; i < adet; i++)
            {
                int k = Yeni(Tur.Tuy, x, y, z, R(.65f, 1.05f), R(.20f, .29f), 0, BEYAZ, 1); float u = v * R(.35f, 1);
                p[k].vx = dx * u + R(-1, 1) * v * .60f; p[k].vy = dy * u + R(-.35f, 1) * v * .42f; p[k].vz = dz * u + R(-1, 1) * v * .60f; p[k].don = R(0, 6.283f); p[k].donH = R(-3.5f, 3.5f); p[k].kare = (int)(R() * 8); p[k].hiz = R(9, 15) * (R() < .5f ? -1 : 1); p[k].cesit = R() < .55f ? 0 : 1; p[k].faz = R(0, 6.283f); p[k].arka = arka;
            }
        }
        // Tam orta: topun çevresine kapanan ince nişan çemberi (hedefin ortası), ışıksız.
        public void TamOrta(float x, float y, float z, Renk c) { if (azalt) return; int k = Yeni(Tur.Nisan, x, y, z, .36f, 1.0f, .60f, c, 1); p[k].arka = true; }
        // Yere düşüş: g topun geliş hızı (yatay yönü toz ve izi belirler).
        public void YereDus(float x, float z, float gx, float gz, bool sert, Renk c)
        {
            float l = (float)Math.Sqrt(gx * gx + gz * gz); if (l < 1e-3f) { gx = 0; gz = 1; } else { gx /= l; gz /= l; }
            if (sert || azalt) { int i = Yeni(Tur.YerIz, x + gx * .16f, .008f, z + gz * .16f, 2.2f, sert ? .95f : .5f, 0, TOZ, azalt ? (sert ? .5f : .35f) : sert ? .28f : .2f); p[i].nx = gx; p[i].nz = gz; p[i].ny = 0; p[i].en = sert ? .55f : .4f; }
            if (azalt) return;
            int h = Yeni(Tur.YerHalka, x, .010f, z, sert ? .40f : .26f, .12f, sert ? .88f : .36f, c, .85f); p[h].don = R(0, 6.283f);
            int nt = Adet(sert ? 4 : 2);
            for (int i = 0; i < nt; i++)
            {
                float a = (i - (nt - 1) * .5f) * .62f + R(-.38f, .38f), ca = (float)Math.Cos(a), sa = (float)Math.Sin(a), yx = gx * ca - gz * sa, yz = gx * sa + gz * ca, v = R(.45f, 1.6f) * (sert ? 1.5f : .7f);
                TozKoy(x + yx * .08f, 0, z + yz * .08f, yx * v, .15f, yz * v, R(.28f, .52f) * (sert ? 1.15f : .7f), R(.34f, .46f), .62f, TOZ);
            }
        }
        void TozKoy(float x, float y, float z, float vx, float vy, float vz, float boy, float omur, float a, Renk c)
        { int k = Yeni(Tur.Toz, x, y, z, omur, boy, boy * 1.15f, c, a); p[k].vx = vx; p[k].vy = vy; p[k].vz = vz; p[k].cesit = R() < .5f ? 0 : 1; p[k].en = R() < .5f ? -1 : 1; }
        // Ayak tozu: koşuda topuğun gerisinde tek küçük küme, balıklamada üç.
        public void AyakToz(float x, float z, float gx, float gz, int adet, float boy)
        {
            if (azalt) return; float l = (float)Math.Sqrt(gx * gx + gz * gz); if (l > 1e-3f) { gx /= l; gz /= l; }
            for (int i = 0; i < Adet(adet); i++) TozKoy(x - gx * .14f + R(-.07f, .07f) * adet, 0, z - gz * .14f + R(-.05f, .05f) * adet, -gx * .6f + R(-.4f, .4f), .1f, -gz * .6f, boy * R(.8f, 1.15f), R(.26f, .36f), .55f, TOZ);
        }
        // Yerde açılan ince halka (split step, smaç gücü dolunca ayak altında, zafer inişi).
        public void YerHalka(float x, float z, float r0, float r1, float omur, Renk c) { if (azalt) return; int h = Yeni(Tur.YerHalka, x, .010f, z, omur, r0, r1, c, .85f); p[h].don = R(0, 6.283f); }
        // Kâğıt konfeti: yukarı fışkırır, yavaşlar, dönerek iner. en0, en1: çıkış hızı; yay: yatay açılma.
        public void Konfeti(float x, float y, float z, int adet, float v0, float v1, float yay, float boy, Renk c0, Renk c1, Renk c2)
        {
            if (azalt) return; adet = Adet(adet);
            for (int i = 0; i < adet; i++)
            {
                int k = Yeni(Tur.Konfeti, x, y, z, R(.85f, 1.35f), boy * R(.8f, 1.2f), 0, i % 3 == 0 ? c0 : i % 3 == 1 ? c1 : c2, 1); float a = R(0, 6.283f), h = R(.25f, 1) * yay;
                p[k].vx = (float)Math.Cos(a) * h; p[k].vz = (float)Math.Sin(a) * h; p[k].vy = R(v0, v1); p[k].don = R(0, 6.283f); p[k].donH = R(-4, 4); p[k].kare = (int)(R() * 8); p[k].hiz = R(12, 20) * (R() < .5f ? -1 : 1); p[k].faz = R(0, 6.283f);
            }
        }
        // Servis kurulunca yerde kalan iz .25 sn'de söner (eski Fx.IzSondur kuralı).
        public void IzSondur() { for (int i = 0; i < n; i++) if (p[i].tur == Tur.YerIz) p[i].omur = Math.Min(p[i].omur, p[i].t + .25f); }
        // Ekran turu: halkaların yaşını sabitler (EkranTuruDalga).
        public int HalkaSay() { int s = 0; for (int i = 0; i < n; i++) if (p[i].tur == Tur.Halka || p[i].tur == Tur.YerHalka) s++; return s; }
        public void HalkaYas(float u) { for (int i = 0; i < n; i++) if (p[i].tur == Tur.Halka || p[i].tur == Tur.YerHalka) p[i].t = p[i].omur * u; }

        public void Adim(float dt)
        {
            if (dt <= 0) return; PenAdim(dt);
            for (int i = n - 1; i >= 0; i--)
            {
                p[i].t += dt; if (p[i].t >= p[i].omur) { p[i] = p[--n]; continue; } if (p[i].t <= 0) continue;
                switch (p[i].tur)
                {
                    case Tur.Tuy: { float k = (float)Math.Exp(-7.5f * dt), s = (float)Math.Sin(p[i].faz + p[i].t * 7.5f); p[i].vx *= k; p[i].vz *= k; p[i].vy = p[i].vy * k - .8f * (1 - k); p[i].x += (p[i].vx + s * .35f) * dt; p[i].y += p[i].vy * dt; p[i].z += p[i].vz * dt; break; }
                    case Tur.Konfeti: { float k = (float)Math.Exp(-2.6f * dt), s = (float)Math.Sin(p[i].faz + p[i].t * 6); p[i].vx *= k; p[i].vz *= k; p[i].vy = p[i].vy * k - 9 * dt * k; if (p[i].vy < -1.5f) p[i].vy = -1.5f; p[i].x += (p[i].vx + s * .5f) * dt; p[i].y += p[i].vy * dt; p[i].z += p[i].vz * dt; break; }
                    case Tur.Toz: { float k = (float)Math.Exp(-5 * dt); p[i].vx *= k; p[i].vy *= k; p[i].vz *= k; p[i].x += p[i].vx * dt; p[i].y += p[i].vy * dt; p[i].z += p[i].vz * dt; break; }
                    case Tur.Kesik: p[i].x += p[i].vx * dt; p[i].y += p[i].vy * dt; p[i].z += p[i].vz * dt; break;
                }
                if ((p[i].tur == Tur.Tuy || p[i].tur == Tur.Konfeti)) { p[i].don += p[i].donH * dt; if (p[i].y < .03f) { p[i].y = .03f; p[i].vx = p[i].vz = 0; p[i].donH = p[i].hiz = 0; } }
            }
        }

        // Dörtgenler: g1, g2 iki oyuncunun gövdesinin gerisi (kamera derinliği; 0 = yok), b1, b2 gövdenin yatay yeri ve erişimi.
        public struct Govde { public float x, z, derin; }
        const float ERIS = 1.9f, RAKET_ARKA = .30f;
        public int Ciz(ref Bakis c, ref Govde g1, ref Govde g2)
        {
            int q = 0; PenCiz(ref q, ref c, ref g1, ref g2);
            for (int i = 0; i < n; i++)
            {
                if (p[i].t < 0) continue; if (q + 4 > EN_DORTGEN * 4) break; float u = p[i].t / p[i].omur, a = p[i].a, boy = p[i].b0, asin = 0, e = 1 - (1 - u) * (1 - u) * (1 - u); float u0, v0, u1, v1;
                float ax, ay, az, bx, by, bz, x = p[i].x, y = p[i].y, z = p[i].z; Renk r = p[i].c;
                switch (p[i].tur)
                {
                    case Tur.Tuy: case Tur.Konfeti:
                    {
                        bool t = p[i].tur == Tur.Tuy; int kare = ((int)Math.Floor(p[i].kare + p[i].hiz * p[i].t * (1 - .45f * u)) % 8 + 8) % 8; Hucre(kare, t ? p[i].cesit : 2, out u0, out v0, out u1, out v1);
                        a *= u > .72f ? (1 - u) / .28f : 1; boy *= Math.Min(1, .55f + p[i].t * 9); Dondur(ref c, p[i].don, t ? boy * .80f : boy, t ? boy * 1.12f : boy, out ax, out ay, out az, out bx, out by, out bz); break;
                    }
                    case Tur.Toz:
                    {
                        Hucre(Math.Min(7, (int)(u * 8)), 3 + p[i].cesit, out u0, out v0, out u1, out v1); if (p[i].en < 0) { float w = u0; u0 = u1; u1 = w; }
                        boy = p[i].b0 + (p[i].b1 - p[i].b0) * e; Dondur(ref c, 0, boy, boy, out ax, out ay, out az, out bx, out by, out bz); y += boy * .34f; a *= 1 - .35f * u; break;   // hücrede kümenin altı ortanın .17 altında
                    }
                    case Tur.Halka:
                    {
                        float ex, ey, ez, gx, gy, gz; Dik(p[i].nx, p[i].ny, p[i].nz, out ex, out ey, out ez, out gx, out gy, out gz);
                        // Halka kameraya çok yatık kalırsa (yandan bakış) çizgiye inmesin: normali en çok ~50° yatık görünsün diye kameraya çevrilir.
                        float vx = c.px - x, vy = c.py - y, vz = c.pz - z, vl = (float)Math.Sqrt(vx * vx + vy * vy + vz * vz); vx /= vl; vy /= vl; vz /= vl; float nd = p[i].nx * vx + p[i].ny * vy + p[i].nz * vz;
                        if (Math.Abs(nd) < .64f) { float s = nd < 0 ? -1 : 1, k = .64f - Math.Abs(nd), mx = p[i].nx * s + vx * k * 1.5f, my = p[i].ny * s + vy * k * 1.5f, mz = p[i].nz * s + vz * k * 1.5f, ml = (float)Math.Sqrt(mx * mx + my * my + mz * mz); Dik(mx / ml, my / ml, mz / ml, out ex, out ey, out ez, out gx, out gy, out gz); }
                        sx = x; sy = y; sz = z; sex = ex; sey = ey; sez = ez; sgx = gx; sgy = gy; sgz = gz; sIt = Itme(ref c, ref g1, ref g2, x, y, z, 3.4f); sYer = false;
                        // Tekrarın yakın kamerasında (4-5 m) çizgi muz gibi kalınlaşmasın, kamera halkanın içinden geçerken halka sönsün; oyun kamerası 12 m'den uzakta, etkilenmez.
                        a *= Math.Max(0, Math.Min(1, (vl - 1.6f) / 1.6f)); if (a <= .01f) continue; float yakin = Math.Min(1, .34f + .055f * vl);
                        int sn = p[i].cesit, yn = sn >= 3 ? 3 : 2; float yr = p[i].b0 + (p[i].b1 - p[i].b0) * e, yk = p[i].en * yakin * (.40f + .60f * (1 - u) * (1 - u)), cek = Math.Max(0, (u - .35f) / .65f), don = p[i].don + u * .6f, er = Math.Max(0, (u - .45f) / .55f) * .75f;
                        float hed = 6.2832f / yn, uz = hed * (.90f - .62f * cek * cek);
                        for (int k = 0; k < yn; k++) Serit(ref q, ref c, yr, yk, yk, don + hed * k + cek * .5f, uz, kademe > 0 ? 18 : 10, 1, r, a, a, er, 1);
                        if (sn >= 3 && kademe > 0 && u > .12f) for (int k = 0; k < 3; k++) Serit(ref q, ref c, yr * 1.17f, yk * .34f, yk * .34f, don + hed * k + .55f + cek * .4f, uz * .46f, 9, 1, r, a, a, er, 1);
                        continue;
                    }
                    case Tur.Nisan:
                    {   // tam orta: dört kısa yay topun çevresine kapanır, vuruş halkasının dışında durur (iki halka üst üste binmez)
                        float k = Math.Min(1, u / .38f); k = 1 - (1 - k) * (1 - k) * (1 - k); float yr = p[i].b0 + (p[i].b1 - p[i].b0) * k, cek = Math.Max(0, (u - .55f) / .45f), uz = 1.02f * (1 - cek * cek), kk = .030f * (1 - .3f * cek); a *= Math.Min(1, u * 9);
                        sx = x; sy = y; sz = z; sex = c.rx; sey = c.ry; sez = c.rz; sgx = c.ux; sgy = c.uy; sgz = c.uz; sIt = Itme(ref c, ref g1, ref g2, x, y, z); sYer = false;
                        for (int m = 0; m < 4; m++) Serit(ref q, ref c, yr, kk, kk, .7854f + m * 1.5708f - uz * .5f - .5f * (1 - k), uz, kademe > 0 ? 9 : 6, 2, r, a, a, 0, 0);
                        continue;
                    }
                    case Tur.YerIz: { Buyuk(2, out u0, out v0, out u1, out v1); ax = p[i].nx * boy * .5f; ay = 0; az = p[i].nz * boy * .5f; bx = -p[i].nz * boy * p[i].en; by = 0; bz = p[i].nx * boy * p[i].en; asin = u > .35f ? (u - .35f) / .65f : 0; break; }
                    case Tur.YerHalka:
                    {   // yere yatık: iki fırça yayı açılırken incelir
                        sx = x; sy = y; sz = z; sex = 1; sey = 0; sez = 0; sgx = 0; sgy = 0; sgz = 1; sIt = 1; sYer = true; float yr = (p[i].b0 + (p[i].b1 - p[i].b0) * e) * .85f, cek = Math.Max(0, (u - .4f) / .6f), yk = (.012f + p[i].b1 * .030f) * (.35f + .65f * (1 - u)), uz = 3.1416f * (.92f - .6f * cek * cek);
                        for (int k = 0; k < 2; k++) Serit(ref q, ref c, yr, yk, yk, p[i].don + 3.1416f * k + cek * .5f, uz, kademe > 0 ? 18 : 10, 1, r, a, a, cek * .7f, 1);
                        continue;
                    }
                    default:
                    {   // kesik: topun yoluna uzar, eni kameraya döner; doğarken uzar, sonra kuyruğundan erir
                        float bo = (p[i].b0 + (p[i].b1 - p[i].b0) * e) * .5f, w = p[i].en * (1 - .5f * u); u0 = p[i].cesit * .25f; u1 = u0 + .25f; v1 = 1 - 896 / 1024f; v0 = 1 - 960 / 1024f; asin = u; float vx = c.px - x, vy = c.py - y, vz = c.pz - z;
                        ax = p[i].nx * bo; ay = p[i].ny * bo; az = p[i].nz * bo; bx = vy * p[i].nz - vz * p[i].ny; by = vz * p[i].nx - vx * p[i].nz; bz = vx * p[i].ny - vy * p[i].nx; float l = (float)Math.Sqrt(bx * bx + by * by + bz * bz), vl = (float)Math.Sqrt(vx * vx + vy * vy + vz * vz); if (l < 1e-4f) l = 1; w *= Math.Min(1, l / vl * 2.4f) * Math.Min(1, .3f + vl * .06f); /* yol kameraya bakınca kısalan çizgi üçgene dönmesin */ bx *= w / l; by *= w / l; bz *= w / l; break;
                    }
                }
                // Gövdenin gerisi: köşeler kameradan aynı oranda uzaklaştırılır (benzeşim), ekrandaki yer ve boy değişmez.
                float it = p[i].arka ? Itme(ref c, ref g1, ref g2, x, y, z) : 1;
                for (int k = 0; k < 4; k++)
                {
                    float su = k == 0 || k == 3 ? -1 : 1, sv = k < 2 ? -1 : 1; int o = q * KOSE;
                    kose[o] = c.px + (x + ax * su + bx * sv - c.px) * it; kose[o + 1] = c.py + (y + ay * su + by * sv - c.py) * it; kose[o + 2] = c.pz + (z + az * su + bz * sv - c.pz) * it;
                    kose[o + 3] = r.r; kose[o + 4] = r.g; kose[o + 5] = r.b; kose[o + 6] = a; kose[o + 7] = su < 0 ? u0 : u1; kose[o + 8] = sv < 0 ? v0 : v1; kose[o + 9] = asin; kose[o + 10] = p[i].arka ? 1 : 0; q++;
                }
            }
            Dortgen = q / 4; return Dortgen;
        }
        static float Itme(ref Bakis c, ref Govde g1, ref Govde g2, float x, float y, float z, float eris = ERIS) { float d = (x - c.px) * c.fx + (y - c.py) * c.fy + (z - c.pz) * c.fz; return d > .1f ? Geri(ref g1, x, z, d, Geri(ref g2, x, z, d, d, eris), eris) / d : 1; }

        // Şerit: yarıçapı r olan yay, a0'dan uz kadar, seg dörtgen. Halkalar düz bir resmin büyütülmesiyle değil şeritle çizilir: her ekranda kenarı keskin,
        // kalınlığı istediğimiz ölçüde. uc 0 kapalı halka, 1 uçları incelen fırça, 2 yuvarlak uçlu çizgi. bant 0 mürekkep kenarlı çizgi, 1 fırça (atlas y 960, 992).
        // Merkez, eksenler ve gerileme önce s* alanlarına yazılır. Yerin altına inen köşe kendi bakış ışını üstünde yere çekilir (alçak topta halka korta gömülmesin).
        float sx, sy, sz, sex, sey, sez, sgx, sgy, sgz, sIt; bool sYer;
        void Serit(ref int q, ref Bakis c, float r, float kIc, float kDis, float a0, float uz, int seg, int uc, Renk rk, float aIc, float aDis, float asin, int bant)
        {
            if (uz <= .01f || q + seg * 4 > EN_DORTGEN * 4) return; float da = uz / seg, cd = (float)Math.Cos(da), sd = (float)Math.Sin(da), cs = (float)Math.Cos(a0), sn = (float)Math.Sin(a0), uk = Math.Min(1, uz * r / (kIc + kDis) * .029f) / seg, ust = 1 - (bant == 1 ? 993 : 961) / 1024f, alt = ust - 30 / 1024f; if (bant == 2) ust = alt = 1 - 976 / 1024f;   // bant 2: düz dolgu (çizginin ortası)
           
            float uclu = uc == 2 && seg >= 5 ? Math.Min(.2f, kDis * 1.2f / (uz * r)) : 0, f1 = 0;   // yuvarlak uç: iki baştaki dörtgenler ucun içine sığdırılır, uç sivri kalmaz
            for (int i = 0; i < seg; i++)
            {
                float cs2, sn2, f0 = f1; if (uclu > 0) { f1 = Orta(i + 1, seg, uclu); float a1 = a0 + uz * f1; cs2 = (float)Math.Cos(a1); sn2 = (float)Math.Sin(a1); } else { f1 = (float)(i + 1) / seg; cs2 = cs * cd - sn * sd; sn2 = sn * cd + cs * sd; }
                float g0 = Uc(uc, f0, uz * r, kDis), g1 = Uc(uc, f1, uz * r, kDis);
                Kose(ref q, ref c, cs, sn, r - kIc * g0, rk, aIc, i * uk, alt, asin); Kose(ref q, ref c, cs2, sn2, r - kIc * g1, rk, aIc, (i + 1) * uk, alt, asin); Kose(ref q, ref c, cs2, sn2, r + kDis * g1, rk, aDis, (i + 1) * uk, ust, asin); Kose(ref q, ref c, cs, sn, r + kDis * g0, rk, aDis, i * uk, ust, asin);
                cs = cs2; sn = sn2;
            }
        }
        static float Orta(int i, int seg, float u) { return i <= 0 ? 0 : i >= seg ? 1 : i == 1 ? u * .3f : i == seg - 1 ? 1 - u * .3f : i == 2 ? u : i == seg - 2 ? 1 - u : u + (1 - 2 * u) * (i - 2) / (seg - 4f); }
        static float Uc(int uc, float f, float boy, float k) { if (uc == 0) return 1; if (uc == 1) { float s = 4 * f * (1 - f); return s <= 0 ? 0 : (float)Math.Sqrt(s) * (.55f + .45f * f); } float d = Math.Min(f, 1 - f) * boy / Math.Max(1e-4f, k * 1.2f); return d >= 1 ? 1 : (float)Math.Sqrt(Math.Max(0, d * (2 - d))) * .9f + .1f; }
        void Kose(ref int q, ref Bakis c, float cs, float sn, float r, Renk rk, float a, float u, float v, float asin)
        {
            float x = sx + (sex * cs + sgx * sn) * r - c.px, y = sy + (sey * cs + sgy * sn) * r - c.py, z = sz + (sez * cs + sgz * sn) * r - c.pz, t = sIt; if (!sYer && y < 0 && c.py + y * t < .014f) t = (c.py - .014f) / -y; int o = q * KOSE;
            kose[o] = c.px + x * t; kose[o + 1] = c.py + y * t; kose[o + 2] = c.pz + z * t; kose[o + 3] = rk.r; kose[o + 4] = rk.g; kose[o + 5] = rk.b; kose[o + 6] = a; kose[o + 7] = .002f + .996f * u; kose[o + 8] = v; kose[o + 9] = asin; kose[o + 10] = sYer ? 0 : 1; q++;
        }

        // ---- Vuruş penceresi: top vurulabilir olduğu sürece çevresindeki halka ----
        // Eskiden Hud.Halo'ydu: 128 piksellik doku ekranın üçte birine büyütülüyor (bulanık, kalın), üstüne yeşil bir perde seriliyor ve hepsi oyuncunun ÖNÜNE
        // çiziliyordu. Anlam aynı: dış halka parmağın geçmesi gereken alan (düz: vur, kesik: uzan, çift: file üstü), iç altın halka tam orta. Şimdi oyuncunun ve
        // raketin gerisinde, ince, mürekkep kenarlı. Vurunca iç halkaya doğru kapanıp vuruş halkasına yerini bırakır; pencere vurulmadan biterse yalnız söner.
        struct Pen { public bool on, vur; public float x, y, z, r, t, son, nabiz; public int bicim; }
        Pen pen; const float PEN_AC = .12f, PEN_VUR = .055f, PEN_SON = .12f; static readonly Renk UZAN = new Renk(.663f, .839f, 1);
        public bool PenVar { get { return pen.on || pen.son > 0; } }
        // bicim 0 düz, 1 kesik (uzan), 2 çift (file üstü). r: yarıçap (m); nabiz -1..1.
        public void Pencere(bool on, float x, float y, float z, float r, int bicim, float nabiz)
        {
            if (on) { if (!pen.on) { pen = new Pen { on = true }; } pen.x = x; pen.y = y; pen.z = z; pen.r = r; pen.bicim = bicim; pen.nabiz = nabiz; }
            else if (pen.on) { pen.on = false; pen.son = pen.vur ? PEN_VUR : PEN_SON; }
        }
        public void PencereVur() { if (pen.on) pen.vur = true; }
        void PenAdim(float dt) { if (pen.on) pen.t += dt; else if (pen.son > 0) pen.son -= dt; }
        void PenCiz(ref int q, ref Bakis c, ref Govde g1, ref Govde g2)
        {
            if (!PenVar) return; float ac = pen.on ? Math.Min(1, .35f + .65f * pen.t / PEN_AC) : 1, k = 1 - Math.Min(1, pen.t / PEN_AC), r = pen.r, ri = pen.r * .33f, a = ac, ai = ac;
            if (!azalt) r *= 1 + .14f * k * k * k + .025f * pen.nabiz;
            if (!pen.on) { float s = 1 - pen.son / (pen.vur ? PEN_VUR : PEN_SON); a = 1 - s * s; if (pen.vur) { if (!azalt) ri *= 1 - .55f * s * (2 - s); a = Math.Max(0, 1 - s * 2.5f); ai = 1 - s * s * s; } else ai = a; }   // vuruşta dış halka hemen çekilir, altın halka topun üstüne kapanır
            float d = (pen.x - c.px) * c.fx + (pen.y - c.py) * c.fy + (pen.z - c.pz) * c.fz; if (d < .1f) return; float h = d + RAKET_ARKA; h = Math.Max(h, Math.Max(g1.derin, g2.derin));   // halka geniş: iki oyuncunun da gerisinde, yere inen yerde kortun hemen üstünde
            sx = pen.x; sy = pen.y; sz = pen.z; sex = c.rx; sey = c.ry; sez = c.rz; sgx = c.ux; sgy = c.uy; sgz = c.uz; sIt = h / d; sYer = false; int sg = kademe > 0 ? 64 : 52; Renk rk = pen.bicim == 2 ? ALTIN : pen.bicim == 1 ? UZAN : LIMON; float w = pen.r * .034f;
            if (a > 0) {
            Serit(ref q, ref c, r * .86f, r * .14f, r * .125f, 0, 6.2832f, sg / 2, 0, rk, 0, .20f * a, 0, 2);   // içe doğru sönen ince bant: halkanın içi açık kalır
            if (pen.bicim == 1) { for (int i = 0; i < 12; i++) Serit(ref q, ref c, r, w, w, i * .5236f, .32f, 7, 2, rk, a, a, 0, 0); }
            else Serit(ref q, ref c, r, w, w, 0, 6.2832f, sg, 0, rk, a, a, 0, 0);
            if (pen.bicim == 2) Serit(ref q, ref c, r * .8f, w * .6f, w * .6f, 0, 6.2832f, sg, 0, rk, a, a, 0, 0);
            }
            Serit(ref q, ref c, ri, w * .62f, w * .62f, 0, 6.2832f, sg / 2, 0, ALTIN, ai, ai, 0, 0);
        }
        static float Geri(ref Govde g, float x, float z, float d, float en, float eris) { if (g.derin <= 0) return en; float dx = g.x - x, dz = g.z - z; if (dx * dx + dz * dz > eris * eris) return en; return Math.Max(en, Math.Max(g.derin, d + RAKET_ARKA)); }
        static void Dondur(ref Bakis c, float a, float bx_, float by_, out float ax, out float ay, out float az, out float bx, out float by, out float bz)
        {
            float cs = (float)Math.Cos(a) * .5f, sn = (float)Math.Sin(a) * .5f; ax = (c.rx * cs + c.ux * sn) * bx_; ay = (c.ry * cs + c.uy * sn) * bx_; az = (c.rz * cs + c.uz * sn) * bx_; bx = (c.ux * cs - c.rx * sn) * by_; by = (c.uy * cs - c.ry * sn) * by_; bz = (c.uz * cs - c.rz * sn) * by_;
        }
        // Atlas (Resources/efekt/efekt_atlas.png, 1024; tool/efekt/): 128'lik hücre satırları 0 tüy ucu, 1 hav, 2 konfeti, 3-4 toz; y 640'ta 256'lık yer izi (üçüncü göz); y 896'da dört 256×64 kesik; y 960 ve 992'de iki halka şeridi (1024×32, tool/efekt/serit.py).
        static void Hucre(int k, int s, out float u0, out float v0, out float u1, out float v1) { u0 = k * .125f + .001f; u1 = u0 + .123f; v1 = 1 - s * .125f - .001f; v0 = v1 - .123f; }
        static void Buyuk(int k, out float u0, out float v0, out float u1, out float v1) { u0 = k * .25f; u1 = u0 + .25f; v1 = 1 - 640 / 1024f; v0 = v1 - .25f; }
    }
}
