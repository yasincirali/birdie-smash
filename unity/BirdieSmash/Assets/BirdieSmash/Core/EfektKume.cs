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
        public const int EN_COK = 128, KOSE = 11;   // köşe: konum 3, renk 4, doku 2, aşınma 1, gövdenin gerisinde mi 1 (yalnız önizleme okur)
        readonly P[] p = new P[EN_COK]; int n; uint tohum = 2463534242;
        public readonly float[] kose = new float[EN_COK * 4 * KOSE];
        public int Say { get { return n; } }
        public int Dortgen { get; private set; }
        public int kademe = 2;       // Kalite.Basamak: 0'da sayı yarıya iner, ikinci halka ve kesik çizilmez
        public bool azalt;           // Hareketi azalt: savrulan ve büyüyen hiçbir şey yok; yalnız yer izi söner
        public static readonly Renk BEYAZ = new Renk(1, 1, 1), LIMON = new Renk(.788f, .933f, .294f), GOK = new Renk(.49f, .745f, 1), ACIK_GOK = new Renk(.78f, .90f, 1), ALTIN = new Renk(.976f, .824f, .447f),
            TURUNCU = new Renk(1, .54f, .24f), LILA = new Renk(.914f, .608f, 1), TOZ = new Renk(.90f, .93f, .91f);

        float R() { tohum ^= tohum << 13; tohum ^= tohum >> 17; tohum ^= tohum << 5; return (tohum & 0xffffff) / 16777216f; }
        float R(float a, float b) { return a + (b - a) * R(); }
        public void Tohum(uint t) { tohum = t == 0 ? 1 : t; }
        public void Temizle() { n = 0; Dortgen = 0; }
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
        static readonly float[] H0 = { .16f, .20f, .22f, .30f, .34f }, H1 = { .32f, .44f, .54f, .96f, 1.22f }, HT = { .20f, .22f, .20f, .26f, .30f };
        static readonly int[] TUYN = { 0, 1, 1, 4, 6 }, KESN = { 0, 0, 2, 3, 4 };
        public void Vurus(float x, float y, float z, float dx, float dy, float dz, int sinif, bool servis, Renk c, float bekle = 0)
        {
            float l = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz); if (l < 1e-4f) { dx = 0; dy = 0; dz = 1; l = 1; } dx /= l; dy /= l; dz /= l;
            if (azalt) return; float ax, ay, az, bx, by, bz; Dik(dx, dy, dz, out ax, out ay, out az, out bx, out by, out bz);
            if (servis) { int s = Yeni(Tur.Halka, x, y, z, .18f, .12f, .28f, BEYAZ, .7f); Eksen(s, dx, dy, dz); return; }
            int h = Yeni(Tur.Halka, x, y, z, HT[sinif], H0[sinif], H1[sinif], c, sinif >= 2 ? .95f : .8f); Eksen(h, dx, dy, dz);
            if (sinif == 4 && kademe > 0) { int h2 = Yeni(Tur.Halka, x + dx * .9f, y + dy * .9f, z + dz * .9f, .26f, .22f, .72f, c.Ac(.45f), .8f); Eksen(h2, dx, dy, dz); p[h2].t = -.05f; }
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
        public void TamOrta(float x, float y, float z, Renk c) { if (azalt) return; int k = Yeni(Tur.Nisan, x, y, z, .30f, 1.25f, .74f, c, 1); p[k].arka = true; }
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
            if (dt <= 0) return;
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
            int q = 0;
            for (int i = 0; i < n; i++)
            {
                if (p[i].t < 0) continue; float u = p[i].t / p[i].omur, a = p[i].a, boy = p[i].b0, asin = 0, e = 1 - (1 - u) * (1 - u) * (1 - u); float u0, v0, u1, v1;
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
                        Buyuk(0, out u0, out v0, out u1, out v1); boy = p[i].b0 + (p[i].b1 - p[i].b0) * e; asin = Math.Max(0, (u - .25f) / .75f); float ex, ey, ez, gx, gy, gz; Dik(p[i].nx, p[i].ny, p[i].nz, out ex, out ey, out ez, out gx, out gy, out gz);
                        // Halka kameraya çok yatık kalırsa (yandan bakış) çizgiye inmesin: normali en çok ~55° yatık görünsün diye kameraya çevrilir.
                        float vx = c.px - x, vy = c.py - y, vz = c.pz - z, vl = (float)Math.Sqrt(vx * vx + vy * vy + vz * vz); vx /= vl; vy /= vl; vz /= vl; float nd = p[i].nx * vx + p[i].ny * vy + p[i].nz * vz;
                        if (Math.Abs(nd) < .57f) { float s = nd < 0 ? -1 : 1, k = .57f - Math.Abs(nd), mx = p[i].nx * s + vx * k * 1.5f, my = p[i].ny * s + vy * k * 1.5f, mz = p[i].nz * s + vz * k * 1.5f, ml = (float)Math.Sqrt(mx * mx + my * my + mz * mz); Dik(mx / ml, my / ml, mz / ml, out ex, out ey, out ez, out gx, out gy, out gz); }
                        float cs = (float)Math.Cos(p[i].don + u * .5f) * boy, sn = (float)Math.Sin(p[i].don + u * .5f) * boy; ax = ex * cs + gx * sn; ay = ey * cs + gy * sn; az = ez * cs + gz * sn; bx = gx * cs - ex * sn; by = gy * cs - ey * sn; bz = gz * cs - ez * sn; break;
                    }
                    case Tur.Nisan: { Buyuk(1, out u0, out v0, out u1, out v1); float k = Math.Min(1, u / .45f); k = 1 - (1 - k) * (1 - k) * (1 - k); boy = p[i].b0 + (p[i].b1 - p[i].b0) * k; a *= Math.Min(1, u * 9); asin = Math.Max(0, (u - .5f) / .5f); Dondur(ref c, .35f * (1 - k), boy, boy, out ax, out ay, out az, out bx, out by, out bz); break; }
                    case Tur.YerIz: { Buyuk(2, out u0, out v0, out u1, out v1); ax = p[i].nx * boy * .5f; ay = 0; az = p[i].nz * boy * .5f; bx = -p[i].nz * boy * p[i].en; by = 0; bz = p[i].nx * boy * p[i].en; asin = u > .35f ? (u - .35f) / .65f : 0; break; }
                    case Tur.YerHalka: { Buyuk(3, out u0, out v0, out u1, out v1); boy = p[i].b0 + (p[i].b1 - p[i].b0) * e; asin = Math.Max(0, (u - .3f) / .7f); float cs = (float)Math.Cos(p[i].don) * boy, sn = (float)Math.Sin(p[i].don) * boy; ax = cs; ay = 0; az = sn; bx = -sn; by = 0; bz = cs; break; }
                    default:
                    {   // kesik: topun yoluna uzar, eni kameraya döner; doğarken uzar, sonra kuyruğundan erir
                        float bo = (p[i].b0 + (p[i].b1 - p[i].b0) * e) * .5f, w = p[i].en * (1 - .5f * u); u0 = p[i].cesit * .25f; u1 = u0 + .25f; v1 = 1 - 896 / 1024f; v0 = 1 - 960 / 1024f; asin = u; float vx = c.px - x, vy = c.py - y, vz = c.pz - z;
                        ax = p[i].nx * bo; ay = p[i].ny * bo; az = p[i].nz * bo; bx = vy * p[i].nz - vz * p[i].ny; by = vz * p[i].nx - vx * p[i].nz; bz = vx * p[i].ny - vy * p[i].nx; float l = (float)Math.Sqrt(bx * bx + by * by + bz * bz), vl = (float)Math.Sqrt(vx * vx + vy * vy + vz * vz); if (l < 1e-4f) l = 1; w *= Math.Min(1, l / vl * 2.4f) * Math.Min(1, .3f + vl * .06f); /* yol kameraya bakınca kısalan çizgi üçgene dönmesin */ bx *= w / l; by *= w / l; bz *= w / l; break;
                    }
                }
                // Gövdenin gerisi: köşeler kameradan aynı oranda uzaklaştırılır (benzeşim), ekrandaki yer ve boy değişmez.
                float it = 1; if (p[i].arka) { float d = (x - c.px) * c.fx + (y - c.py) * c.fy + (z - c.pz) * c.fz; if (d > .1f) { float h = Geri(ref g1, x, z, d, Geri(ref g2, x, z, d, d)); it = h / d; } }
                for (int k = 0; k < 4; k++)
                {
                    float su = k == 0 || k == 3 ? -1 : 1, sv = k < 2 ? -1 : 1; int o = q * KOSE;
                    kose[o] = c.px + (x + ax * su + bx * sv - c.px) * it; kose[o + 1] = c.py + (y + ay * su + by * sv - c.py) * it; kose[o + 2] = c.pz + (z + az * su + bz * sv - c.pz) * it;
                    kose[o + 3] = r.r; kose[o + 4] = r.g; kose[o + 5] = r.b; kose[o + 6] = a; kose[o + 7] = su < 0 ? u0 : u1; kose[o + 8] = sv < 0 ? v0 : v1; kose[o + 9] = asin; kose[o + 10] = p[i].arka ? 1 : 0; q++;
                }
            }
            Dortgen = q / 4; return Dortgen;
        }
        static float Geri(ref Govde g, float x, float z, float d, float en) { if (g.derin <= 0) return en; float dx = g.x - x, dz = g.z - z; if (dx * dx + dz * dz > ERIS * ERIS) return en; return Math.Max(en, Math.Max(g.derin, d + RAKET_ARKA)); }
        static void Dondur(ref Bakis c, float a, float bx_, float by_, out float ax, out float ay, out float az, out float bx, out float by, out float bz)
        {
            float cs = (float)Math.Cos(a) * .5f, sn = (float)Math.Sin(a) * .5f; ax = (c.rx * cs + c.ux * sn) * bx_; ay = (c.ry * cs + c.uy * sn) * bx_; az = (c.rz * cs + c.uz * sn) * bx_; bx = (c.ux * cs - c.rx * sn) * by_; by = (c.uy * cs - c.ry * sn) * by_; bz = (c.uz * cs - c.rz * sn) * by_;
        }
        // Atlas (Resources/efekt/efekt_atlas.png, 1024; tool/efekt/): 128'lik hücre satırları 0 tüy ucu, 1 hav, 2 konfeti, 3-4 toz; y 640'ta dört 256'lık çizim; y 896'da dört 256×64 kesik.
        static void Hucre(int k, int s, out float u0, out float v0, out float u1, out float v1) { u0 = k * .125f + .001f; u1 = u0 + .123f; v1 = 1 - s * .125f - .001f; v0 = v1 - .123f; }
        static void Buyuk(int k, out float u0, out float v0, out float u1, out float v1) { u0 = k * .25f; u1 = u0 + .25f; v1 = 1 - 640 / 1024f; v0 = v1 - .25f; }
    }
}
