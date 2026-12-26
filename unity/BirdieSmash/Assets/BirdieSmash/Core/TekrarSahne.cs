// Sinematik tekrar sahneleri (2026-12-25, yasin: "Yeni sahneler hazırla", ölçütü: "Sahneler sinematik ve heyecan verici, göz alıcı ve arcade
// havayı bozmayacak şekilde olmalı"). TekrarKurgu'nun yayın kurgusunun üstüne dört sahne; saf C#, ölçümü yine tool/unity_test/TekrarOlc.cs.
//  - Girdap (sıçrayarak smaç): temasta an donar, kamera oyuncunun önünden arkasına döner, an çözülünce topun peşinden filenin üstünden
//    karşı sahaya uçar. Kesme yok, tek plan.
//  - Meydan (smaç): dizin altından, önden kahraman açısı; sonra karşı sahanın yerinden: smaç objektifin üstüne gelir, önünde yere vurur.
//  - Hamle (file önü): yere yakın kamera hamleyle birlikte kayar; sonra filenin ardındaki yer kamerası: top bandı aşıp önüne düşer.
//  - Kurtarış (savunma, uzun ralli): alçak kamera yandan oyuncunun ardına dolanır; vuruşla birlikte havalanır, topla karşı sahaya iner.
// Değişmeyen kurallar: vuruş anında ayak ve raket kadrajda; süre tavanı aynı (SURE_AZAMI); tekrar sayısı aynı (Olur). Kayıt yetmezse ya da yer
// yoksa null döner, TekrarKurgu'nun eski kurgusu oynar. Maçı bitiren sayıda tekrar yine yok: orada sevinç var.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public static partial class TekrarKurgu
    {
        public enum Sahne { Yok, Kol, Kovala, Karsi }   // Kol: oyuncunun çevresinde dönen/kayan kamera; Kovala: topun peşinden uçan; Karsi: karşı sahada yerde duran
        public static bool Yeni = true;                 // false: 22 Aralık kurgusu (yan yana video ve ölçüm için)
        const float DON = .5f, ADIM = 1 / 240f, OZ = 1.15f;     // DON: temasta donan an (ekran sn)
        const int ORNEK = 13; public static string Neden = "";   // Neden: sinematik sahne niçin kurulmadı (ölçüm için)

        // Kadraj ilk yerde tutmazsa kol biraz daha yana, sonra kortun öbür yanına geçer.
        static Kurgu SahneKur(Girdi g)
        {
            foreach (bool ucan in new[] { false, true })   // karşı sahada kameraya yer yoksa ikinci seçenek: topun peşinden uçan sahne
            { bool dur = false; foreach (int y in new[] { 1, -1 }) foreach (float a in KOL_ACI) { if (dur) continue; var k = SahneDene(g, y, a, ucan); if (k != null) return k; if (Neden == "kısa") return null; dur = Neden != "kadraj"; } }
            return null;
        }
        static readonly float[] KOL_ACI = { 0, 14, 28 };
        static Kurgu SahneDene(Girdi g, int yanK, float aci, bool ucan)
        {
            var k = Temel(g, 1); float tV = k.tVurus, tC = tV + k.donma; V b = k.ben(tV);
            if (k.tDus - tC < .16f || k.dus.z < .25f || tV - g.ilk < .32f) { Neden = "kısa"; return null; }   // top karşı yarıya düşmediyse ya da uçuş görünmeyecek kadar kısaysa eski kurgu
            bool savunma = k.tur == Tur.Ralli && k.temas.y < 1.2f; k.yan = (b.x * g.el > (k.tur == Tur.Smac || k.tur == Tur.Ralli ? 1.3f : k.tur == Tur.Sicrama ? .4f : .7f) ? -g.el : g.el) * yanK;   // raket kolunun yanı (vuruş gövdenin önünde açık görünür); yer yoksa kortun ortası
            var c1 = new Cekim { yer = Yer.File, sahne = Sahne.Kol }; var c2 = new Cekim { yer = Yer.Dip, topuIzle = true }; float once = .5f;
            if (ucan && (k.tur == Tur.Sicrama || k.tur == Tur.Ralli)) return null;
            switch (ucan ? k.tur == Tur.Smac ? Tur.Sicrama : Tur.Ralli : k.tur)
            {
                case Tur.Sicrama: Kol(c1, 42, 150, 3.6f, 3.3f, .5f, 1.6f); c1.don = ucan ? .3f : DON; c1.yavas = .32f; c2.sahne = Sahne.Kovala; c2.ucus = .62f; c2.tepe = .5f; once = .52f; break;
                case Tur.Smac: Kol(c1, 28 + aci, 42 + aci, 4f, 3.6f, .4f, .65f); c1.yavas = .28f; c2.sahne = Sahne.Karsi; c2.ucus = .62f; break;
                case Tur.FileOnu: float on = k.yan == g.el ? 0 : 24;   // raketin öbür yanındaysa biraz önden: vuruş gövdenin arkasında kalmasın
                    Kol(c1, 84 - on + aci, 72 - on + aci, 3.5f, 3.2f, .35f, .6f); c1.yavas = .34f; c2.sahne = Sahne.Karsi; c2.ucus = .62f; break;
                default: bool onde = k.temas.y < 1.95f;   // baş altı vuruş gövdenin önünde: arkaya dolanan kamera onu kapatır, yanda kalır
                    Kol(c1, onde ? 52 : 84, onde ? 108 : 148, 3.4f, 3.3f, savunma ? .4f : .9f, 1.35f); c1.yavas = .42f; c2.sahne = Sahne.Kovala; c2.ucus = 1.05f; c2.tepe = 1.5f; once = savunma ? .5f : .4f; break;
            }
            bool tek = c2.sahne == Sahne.Kovala; c2.devam = tek; c1.bas = Math.Max(g.ilk, tV - once); c1.son = tek ? tC : tC + .16f; if (c1.don > 0) { c1.son = tV + Math.Max(k.donma, .02f); }
            c2.bas = tek ? c1.son : tV - BINDIRME; c2.son = Math.Max(Math.Min(k.tDus + SONRA + .04f, g.son), k.tDus + .1f);
            c2.ucus = Math.Min(c2.ucus, (k.tDus - tC) / (tek ? .55f : .35f));   // çok kısa uçuş uzatılır: kamera savrulmasın, top izlenebilsin
            // Süre tavanı: önce uçuş hızlanır, sonra koşu kısalır, en son donan an.
            for (int i = 0; i < 60; i++)
            {
                c1.sure = Sure(k, c1); c2.sure = Sure(k, c2); k.sure = c1.sure + c2.sure; if (k.sure <= SURE_AZAMI) break;
                if (c2.ucus * c2.hizCarp < (tek ? Math.Min(1.35f, (k.tDus - tC) / .45f) : 1.35f)) c2.hizCarp *= 1.05f; else if (c1.bas < tV - .32f) c1.bas += .02f; else if (c1.don > .3f) c1.don -= .02f; else break;
            }
            if (k.sure > SURE_AZAMI + .001f) { Neden = "uzun"; return null; }
            k.cekim.Add(c1); k.cekim.Add(c2); Saatle(k, c1); Saatle(k, c2); KolCoz(k, c1);
            if (tek) KovalaKur(k, c1, c2); else if (!KarsiKur(k, c2)) { Neden = "yer"; return null; }
            if (!Tam(k)) { Neden = "kadraj"; return null; } Neden = ""; return k;
        }
        static void Kol(Cekim c, float a0, float a1, float r0, float r1, float y0, float y1) { c.a0 = a0; c.a1 = a1; c.r0 = r0; c.r1 = r1; c.y0 = y0; c.y1 = y1; }

        // ---- hız: donan an dışında eski kurguyla aynı dil (hızlı giriş, temasta ağır, uçuş akıcı, düşüşte bir kez daha ağır) ----
        static float SahneHiz(Kurgu k, Cekim c, float t)
        {
            float d = t - k.tVurus, w = Math.Max(k.donma, .02f);
            if (c.don > 0 && d >= 0) return w / c.don;                                             // an donar, yalnız kamera döner
            if (d >= 0 && d < k.donma - 1 / 120f) return c.sahne == Sahne.Kol ? 1.3f : 2.4f; if (d > 0) d = Math.Max(0, d - k.donma);
            if (c.sahne == Sahne.Kol) return d < 0 ? Ara(1.15f, c.yavas, Yum((d + .2f) / .14f)) : Ara(c.yavas, .8f, Yum((d - .04f) / .08f));
            float e = t - k.tDus, u = c.ucus * c.hizCarp, giris = c.devam ? Ara(.3f, u, Yum(d / .07f)) : u;
            return e < 0 ? Ara(giris, .4f, Yum((e + .12f) / .1f)) : Ara(.4f, 1f, Yum((e - .02f) / .1f));
        }
        // Kayıt zamanı → çekimin başından beri ekran zamanı: kamera ekran saatiyle yürür, ağır çekimde de aynı akıcılıkta.
        static void Saatle(Kurgu k, Cekim c)
        { int n = Math.Max(2, (int)Math.Ceiling((c.son - c.bas) / ADIM) + 1); c.saat = new float[n]; for (int i = 1; i < n; i++) c.saat[i] = c.saat[i - 1] + ADIM / Hiz(k, c, c.bas + (i - .5f) * ADIM); }
        static float Ekran(Cekim c, float t) { float u = Math.Max(0, (t - c.bas) / ADIM); int i = Math.Min(c.saat.Length - 2, (int)u); return Ara(c.saat[i], c.saat[i + 1], Math.Min(1, u - i)); }

        // dt ekran saniyesi sonrası kayıt zamanı. Yeni sahnelerde ekran saatinden okunur: adım donmanın başını atlayıp kamerayı bir karede iki kat yürütmez.
        public static float Ilerle(Kurgu k, Cekim c, float t, float dt)
        {
            if (c.saat == null) return t + Hiz(k, c, t) * dt;
            int n = c.saat.Length - 1, i = Math.Max(0, Math.Min(n - 1, (int)((t - c.bas) / ADIM))); float s = Ekran(c, t) + dt; if (s >= c.saat[n]) return c.son + (s - c.saat[n]) * .3f;
            while (i < n - 1 && c.saat[i + 1] < s) i++; return c.bas + (i + Math.Min(1, (s - c.saat[i]) / Math.Max(1e-6f, c.saat[i + 1] - c.saat[i]))) * ADIM;
        }

        // ---- Kol: oyuncuya göre açı (0 fileden, 90 yandan, 180 arkadan), uzaklık, yükseklik; oyuncuyla birlikte yürür ----
        static V KolYer(Kurgu k, Cekim c, float t, float u)
        {
            V b = Ortalama(k.ben, t, c); float e = c.don > 0 ? u * u * u * (u * (6 * u - 15) + 10) : Yum(u), a = Ara(c.a0, c.a1, e) * (float)Math.PI / 180, r = Ara(c.r0, c.r1, e);
            float z = b.z + r * (float)Math.Cos(a), x = b.x + k.yan * r * (float)Math.Sin(a), y = Ara(c.y0, c.y1, e);
            { float d = -.45f - z; z = -.45f - .5f * (d + (float)Math.Sqrt(d * d + .2f)); float dz = z - b.z; if (a < 1.571f) x = b.x + k.yan * (float)Math.Sqrt(Math.Max(.2f, r * r - dz * dz)); }   // yumuşak sınır: kamera duvara çarpar gibi durmaz                                                             // file önünde: ağa girmez
            z = Math.Max(z, -8.95f); y = Math.Max(y, Ara(y, 1.2f, Yum((-7.1f - z) / .6f)));        // dip panosunun (z −7,95 … −8,2, .75 m) üstünden geçer
            { float d = Math.Abs(x) - 3.75f; if (d > -3) x = Math.Sign(x) * (3.75f - .5f * (-d + (float)Math.Sqrt(d * d + .12f))); }   // yan panolar: yumuşak sınır
            return new V(x, y, z);
        }
        static void KolCoz(Kurgu k, Cekim c)
        {
            float top = c.saat[c.saat.Length - 1]; c.yonT = new V[ORNEK]; c.tvT = new float[ORNEK]; V uz = k.temas - k.ben(k.tVurus); float boy = k.temas.y > 1.7f ? 2.35f : 2f; int j = 0;
            for (int i = 0; i < ORNEK; i++)
            {
                float s = top * i / (ORNEK - 1); while (j < c.saat.Length - 1 && c.saat[j] < s) j++; float t = c.bas + j * ADIM; V p = KolYer(k, c, t, s / top), b = Ortalama(k.ben, t, c); var l = new List<V>();
                float g = Yum((t - k.tVurus + .3f) / .2f); Govde(l, b, p, Ara(1.95f, boy, g), .6f); V m = b + new V(0, 1.6f, 0); l.Add(V.Ara(m, b + uz, g)); l.Add(V.Ara(m, b + uz + new V(0, .22f, .2f), g)); Sigdir(p, l, k.asp, .3f, out c.yonT[i], out c.tvT[i], .7f);
            }
            for (int tur = 0; tur < 2; tur++) for (int i = 1; i < ORNEK - 1; i++) c.tvT[i] = Math.Max(c.tvT[i], (c.tvT[i - 1] + c.tvT[i + 1]) / 2);   // mercek nabız gibi atmaz
        }
        static void KolKamera(Kurgu k, Cekim c, float t, out V p, out V yon, out float tv)
        {
            float u = Ekran(c, t) / c.saat[c.saat.Length - 1], f = u * (ORNEK - 1); int i = Math.Max(0, Math.Min(ORNEK - 2, (int)f)); f = Math.Min(1, f - i); p = KolYer(k, c, t, u);
            V a = c.yonT[Math.Max(0, i - 1)], b = c.yonT[i], d = c.yonT[i + 1], e = c.yonT[Math.Min(ORNEK - 1, i + 2)]; yon = Egri(a, b, d, e, f).Birim;
            tv = Egri(new V(c.tvT[Math.Max(0, i - 1)], 0, 0), new V(c.tvT[i], 0, 0), new V(c.tvT[i + 1], 0, 0), new V(c.tvT[Math.Min(ORNEK - 1, i + 2)], 0, 0), f).x;
        }
        static V Egri(V a, V b, V c, V d, float f) { float f2 = f * f, f3 = f2 * f; return b * (1.5f * f3 - 2.5f * f2 + 1) + c * (-1.5f * f3 + 2 * f2 + .5f * f) + a * (-.5f * f3 + f2 - .5f * f) + d * (.5f * f3 - .5f * f2); }   // Catmull–Rom

        // ---- Kovala: kolun bittiği yerden filenin üstünden düşüşün ardına ----
        static void KovalaKur(Kurgu k, Cekim c1, Cekim c)
        {
            V yon, e0; float tv; KolKamera(k, c1, c1.son, out e0, out yon, out tv); V b = k.ben(c1.son), h = new V(k.dus.x - b.x, 0, k.dus.z - b.z).Birim; float az0 = c.tepe > 1 ? 3f : 2.4f, geri = Math.Max(az0, Math.Min(5f, (new V(k.dus.x - e0.x, 0, k.dus.z - e0.z)).Boy - 8f));
            // İniş yeri: rakibin içinden geçmez, rakip objektifi doldurmaz, topla kameranın arasında durmaz. Gerekirse yana, geriye, yukarı kayar.
            V sag = new V(h.z, 0, -h.x), yerD = new V(k.dus.x, 0, k.dus.z), e1 = yerD - h * geri; float iyi = 99; var secilen = e1; c.k0 = e0; c.yon0 = yon; c.tv0 = tv; c.inis = Ekran(c, k.tDus);
            V rD = k.rakip(k.tDus); bool dip = c.dip = k.dus.z < 2.6f; if (dip) { V d = yerD - new V(rD.x, 0, rD.z); d = d.Boy > .5f && d.z < -.2f * d.Boy ? d.Birim : new V(0, 0, -1); h = (d * -1 + h).Birim; sag = new V(h.z, 0, -h.x); }   // file dibine düşen top: rakip topun ardında, kareye girer
            foreach (float m in new[] { 1f, 1.3f, 1.6f, .8f, .65f, .5f, .35f }) foreach (float yk in new[] { 0f, .6f, 1.1f }) foreach (float q in KOVALA_YAN)
            {
                V a = yerD - h * (geri * m) + sag * q; if (Math.Abs(a.x) > 2.95f || Math.Abs(a.z) < .4f) continue; a.y = InisY(c, a.z) + yk; float bed = Math.Abs(q) * .07f + (m < 1 ? dip ? 0 : .5f * (1 - m) : (m - 1) * .5f) + yk * (dip ? .5f : .15f);
                if (a.z < -.05f && a.y + (.1f - a.y) * -a.z / (k.dus.z - a.z) < 1.68f) bed += .6f;   // yerdeki top ağın içinden değil, bandın üstünden görünür
                for (float dt = -.24f; dt < .33f; dt += .08f)
                {
                    V rk = k.rakip(k.tDus + dt), g = new V(rk.x, 1f, rk.z) - a, f = k.top(k.tDus + dt) - a; float yak = new V(g.x, 0, g.z).Boy; bed += .12f * Math.Max(0, 2f - yak); if (yak < 1.1f) bed += .3f;
                    float ac = Math.Abs(DuzAci(g, f)); if (yak < new V(f.x, 0, f.z).Boy + .1f) bed += .16f * Math.Max(0, 1 - ac / (Math.Max(.5f, 1.05f - .12f * yak) / Math.Max(.5f, yak) + .06f)); else if (dip) bed += .5f * Math.Max(0, ac - .3f);
                }
                if (bed > iyi) continue; Yolla(c, h, a);
                for (float t = k.tDus - .8f; t < k.tDus; t += .05f)
                {   // uçarken top rakibin yüzünü örtmez
                    if (t < c.bas) continue; V o = Yol(c.k0, c.k1, c.k2, c.k3, Yamuk(Math.Min(1, Ekran(c, t) / Math.Max(.1f, c.inis)))), rk = k.rakip(t), y1 = rk + new V(0, 1.5f, 0) - o, y2 = k.top(t) - o; if (y1.Boy > y2.Boy && V.Ic(y1.Birim, y2.Birim) > Math.Cos(.36f / y1.Boy + .08f / y2.Boy)) bed += .4f;
                }
                if (bed < iyi) { iyi = bed; secilen = a; }
            }
            e1 = secilen; Yolla(c, h, e1);
            V ds = new V(k.dus.x, .1f, k.dus.z), r = rD; var l = new List<V> { ds + new V(.35f, 0, 0), ds - new V(.35f, 0, 0), ds + new V(0, .8f, 0), ds - new V(0, .3f, 0) }; float az = (c.tepe > 1 ? .3f : .36f) * az0 / geri, tt; V yy; Sigdir(e1, l, k.asp, az, out c.yon1, out c.tv1);
            var l2 = new List<V>(l); Govde(l2, r, e1, 1.75f, .55f); Sigdir(e1, l2, k.asp, az, out yy, out tt); if (tt < (dip ? .62f : .5f)) { c.yon1 = yy; c.tv1 = dip ? tt * 1.1f : tt; return; }   // rakip rahat sığıyorsa çaresizliği de görünür
            if (dip) { V u = yerD - new V(e1.x, 0, e1.z); l.Add(yerD + u.Birim * Math.Max(1f, 6.6f - yerD.z) + new V(0, .9f, 0)); Sigdir(e1, l, k.asp, az, out yy, out tt); if (tt < .64f) { c.yon1 = yy; c.tv1 = tt; } }   // sığmıyorsa düz zemin yerine çizgiler ve tribün
        }
        static float DuzAci(V a, V b) { return (float)Math.Acos(Math.Max(-1, Math.Min(1, (a.x * b.x + a.z * b.z) / Math.Max(.01f, new V(a.x, 0, a.z).Boy * new V(b.x, 0, b.z).Boy)))); }
        static void Yolla(Cekim c, V h, V e1)
        {
            V e0 = c.k0, y0 = new V(e1.x - e0.x, 0, e1.z - e0.z).Birim; float L = (e1 - e0).Boy; V p1 = e0 + y0 * (L * .3f), p2 = e1 - (y0 + h).Birim * (L * .3f); p1.y = e0.y + c.tepe; p2.y = e1.y + c.tepe;
            for (int i = 0; i < 8; i++) { float en = 9; for (float u = 0; u <= 1; u += .05f) { V q = Yol(e0, p1, p2, e1, u); if (Math.Abs(q.z) < .5f) en = Math.Min(en, q.y); } if (en > 1.95f) break; p1.y += .25f; p2.y += .25f; }
            c.k1 = p1; c.k2 = p2; c.k3 = e1;
        }
        static float InisY(Cekim c, float z) { return Ara(2.35f, c.tepe > 1 ? 1.7f : 1.15f, Yum((z - .1f) / 1.2f)); }   // filenin berisinde kalıyorsa bandın üstünden bakar
        static V Yol(V a, V b, V c, V d, float u) { float v = 1 - u; return a * (v * v * v) + b * (3 * v * v * u) + c * (3 * v * u * u) + d * (u * u * u); }
        static readonly float[] KOVALA_YAN = { 0, .7f, -.7f, 1.3f, -1.3f, 1.9f, -1.9f };
        static float Yamuk(float u) { const float A = .28f, V0 = 1 / (1 - A); return u < A ? V0 * u * u / (2 * A) : u > 1 - A ? 1 - V0 * (1 - u) * (1 - u) / (2 * A) : V0 * (u - A / 2); }   // eşit hızlan, düz uç, eşit yavaşla
        static void KovalaKamera(Kurgu k, Cekim c, float t, out V p, out V yon, out float tv)
        {
            float s = Ekran(c, t), u = Math.Min(1, s / Math.Max(.1f, c.inis)), w = Yamuk(u); p = Yol(c.k0, c.k1, c.k2, c.k3, w) + (c.k3 - c.k2).Birim * (.12f * Math.Max(0, s - c.inis));
            V hed = Ortalama(k.top, t, c), y = (hed - p).Birim; float g = Yum(s / (c.tepe > 1 ? .34f : .24f)), h = c.dip ? Yum((u - .4f) / .45f) : Yum((u - .55f) / .45f); yon = V.Ara(V.Ara(c.yon0, y, g).Birim, c.yon1, h).Birim;
            tv = Ara(Ara(c.tv0, .56f, Yum(u / .4f)), c.tv1, h);   // uçarken geniş açı (hız hissi), inerken toplar
            // top kadrajdan çıkmaz
            V d = yon, r = V.Capraz(new V(0, 1, 0), d).Birim, up = V.Capraz(d, r); V tp = k.top(t) - p; float z = V.Ic(tp, d); if (z > .3f) { float xs = .78f * tv * k.asp, ys = Ara(.7f, .82f, h) * tv, x = V.Ic(tp, r) / z, yv = V.Ic(tp, up) / z, ex = x > xs ? x - xs : x < -xs ? x + xs : 0, ey = yv > ys ? yv - ys : yv < -ys ? yv + ys : 0; yon = (d + r * (ex * g) + up * (ey * g)).Birim; }
        }

        // ---- Karsi: karşı sahada, düşüşün ardında yere yakın; topu ve vuranı aynı kadrajda karşılar ----
        static bool KarsiKur(Kurgu k, Cekim c)
        {
            V b = k.ben(k.tVurus), h = new V(k.dus.x - b.x, 0, k.dus.z - b.z).Birim, sag = new V(h.z, 0, -h.x); float en = 9; V iyi = new V(); bool yakin = k.tur == Tur.FileOnu;
            c.enAz0 = yakin ? 2.9f : 3.1f; c.enAz1 = yakin ? 1.7f : 1.9f; c.cevir = 1f; c.yer = Yer.Karsi; c.ornek = Hazirla(k, c); var rk = new V[ORN_K]; for (int i = 0; i < ORN_K; i++) rk[i] = k.rakip(Ara(c.bas, c.son, i / (ORN_K - 1f)));
            foreach (float r in yakin ? new[] { 1.7f, 2.2f } : new[] { 1.8f, 2.3f, 2.8f }) foreach (float a in KARSI_ACI) foreach (float y in new[] { .42f, .8f })
            {
                float q = a * (float)Math.PI / 180; V p = new V(k.dus.x, 0, k.dus.z) + h * (r * (float)Math.Cos(q)) + sag * (r * (float)Math.Sin(q)); p.y = y;
                if (Math.Abs(p.x) > (p.z > 6.5f ? 3.2f : 3.9f) || p.z > 7.65f || p.z < .7f || p.z < 1f && Math.Abs(p.x) > 2.7f) continue;   // panoların içinde, hakem ve direkten uzak
                float bed = Math.Abs(a) / 260 + (y > .5f ? .06f : 0) + Math.Abs(r - 2.2f) * .15f, bin = 0; for (int i = 0; i < 3; i++) bin += Math.Max(0, Math.Min(1.5f, (BOSLUK - AyakAra(k, p, i)) / .3f)) / 3; bed += .5f * bin; if (bed > en) continue;
                c.k0 = c.k1 = p; Coz(k, c);
                for (int i = 0; i < ORN_K && bed < en; i++)
                {   // rakip objektifi doldurmasın, topun ve vuranın önünde durmasın
                    float t = Ara(c.bas, c.son, i / (ORN_K - 1f)), tv, sx, sy, ox, oy; V bak; var o = c.ornek[Math.Min(c.ornek.Count - 1, En(c.ornek, t))]; Izle(k, c, t, p, o.top, out bak, out tv); float yak = (new V(rk[i].x, p.y, rk[i].z) - p).Boy; bed += .5f * Math.Max(0, 1.3f - yak);
                    float z = Izdus(p, bak, tv, k.asp, rk[i] + new V(0, 1, 0), out sx, out sy); if (z < .3f) continue; float w = .55f / z / (tv * k.asp), pay = Math.Max(0, Math.Min(1, sx + w) - Math.Max(-1, sx - w)) / 2; bed += .35f * Math.Max(0, pay - .28f);
                    bool erken = t < k.tVurus + k.donma + .1f; float zo = Izdus(p, bak, tv, k.asp, erken ? o.ben + new V(0, 1.2f, 0) : k.top(t), out ox, out oy); if (zo > z && Math.Abs(ox - sx) < w + .06f) bed += t > k.tDus - .08f ? .4f : .22f;   // topun yere değdiği an en önemlisi
                }
                if (bed < en) { en = bed; iyi = p; }
            }
            if (en > 1.1f) return false; c.k0 = c.k1 = iyi; Coz(k, c); return true;
        }
        const int ORN_K = 9; static int En(List<Ornek> l, float t) { int i = 0; while (i + 1 < l.Count && l[i + 1].t <= t) i++; return i; }
        static readonly float[] KARSI_ACI = { 0, 18, -18, 36, -36, 52, -52, 68, -68 };

        // Vuruşta mercek kısa bir an sıkışır, düşüşte kamera hafifçe sarsılır (arcade darbesi; parlama yok). Ekran saatiyle, durumsuz.
        static void Darbe(Kurgu k, Cekim c, float t, ref V yon, ref float tv)
        {
            float a = t - k.tVurus, s; if (a >= 0 && c.sahne != Sahne.Kovala) { s = Ekran(c, t) - Ekran(c, k.tVurus); tv *= 1 - .07f * (float)Math.Exp(-s / .07f) * Yum(s / .03f); }
            if (t < k.tDus || c.sahne == Sahne.Kol || k.tur == Tur.Ralli) return; s = Ekran(c, t) - Ekran(c, k.tDus); float g = (k.tur == Tur.FileOnu ? .35f : 1f) * .016f * (float)Math.Exp(-s / .09f); yon = (yon + new V(g * .5f * (float)Math.Sin(s * 95), g * (float)Math.Cos(s * 80), 0) * tv).Birim;
        }
        static void SahneKamera(Kurgu k, Cekim c, float t, out V p, out V bak, out float tv)
        {
            V yon; t = Math.Max(c.bas, Math.Min(c.son, t));
            if (c.sahne == Sahne.Kol) KolKamera(k, c, t, out p, out yon, out tv); else if (c.sahne == Sahne.Kovala) KovalaKamera(k, c, t, out p, out yon, out tv);
            else { p = c.k0; Izle(k, c, t, p, Ortalama(k.top, t, c), out bak, out tv); yon = (bak - p).Birim; }
            Darbe(k, c, t, ref yon, ref tv); bak = p + yon * 5;
        }
    }
}
