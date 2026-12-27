// Maç sonu sevincinin kamerası (2026-12-22, yasin: "Maç sonu sevince de böyle bir sahne kuralım, çekim açısı vs profesyonel olmalı").
// Tekrarla (Core/TekrarKurgu) aynı yayın dili; saf C#, tool/unity_test/TekrarOlc.cs kortun her yerinde denetler.
//
// Neden böyle: yayında maç biter bitmez kameraman korta girer (BWF planı kamera 6: el kamerası, pano sınırını geçebilen tek kamera):
// alçak, önden, oyuncuya yürür; arkası tribündür.
//
// 2026-12-26 (yasin: "Maç sonu sevinç ve bitiş dashboard geçişi düzeltilmeli. Sevinç yakın olanda çok kısa kalıyor."): yakın çekim 1,07 sn
// sürüyordu, danslar 2,4 sn'lik bir tur; hareketin %45'i görünürken kart sert bir kesmeyle geliyor, kamera oyuncunun öbür yanına
// (78–102°) atlıyordu. Artık:
//  0        ana kamera: son top yerde görünür                                     KES (.35 sn)
//  Yakın    el kamerası, diz hizasında, önden 28°, tam boy; oyuncuya yürür, çevresinde ağır ağır döner. Bir tam dans turu (YAKIN, 2,4 sn);
//           tur şampiyonluğunda 2,3 m yukarıdan vinçle iner ve YAKIN_SAMP sürer. Kazananı izleyen online kaybeden de aynı tek çekimi görür.
//  Kart     KESME YOK: aynı kamera GEC sn'de geri çekilip doğrulur, oyuncu kartın üstündeki banda küçülür; dönüş aynı yönde, aynı hızda
//           sürer ve çok yavaş bir salınıma oturur. Kart kaldıkça sevinç bantta devam eder. Bant çok darsa belden yukarısı.
// Dokununca kart hemen gelir, kamera o an neredeyse oradan aynı geçişi yapar. Kayıpta (çevrimdışı) yok: kamera yayın açısında kalır.
// Hareketi azaltta yalnız bant, kıpırtısız, süre eskisi gibi.
using System;
using V = BirdieSmash.Core.TekrarKurgu.V;

namespace BirdieSmash.Core
{
    public static class ZaferKurgu
    {
        public const float KES = .35f, YAKIN = 2.4f, YAKIN_SAMP = 2.9f, VINC = 1.2f, GEC = .45f;
        public const float ACI1 = 28, SALINIM = 7, SALINIM_T = 9;   // derece, derece, sn (tam gidiş dönüş)
        public const float OTUR = .16f, OTUR_T = .09f;
        const float RAD = (float)Math.PI / 180, DON = 5, DON_T = 2.6f;   // yakın çekimin dönüşü: derece/sn (salınımın başlangıç hızıyla aynı), sonra durulur
        const float UZAK1 = 3.9f, UZAK2 = 4.4f, YUK1 = .45f, YUK2 = .95f, ITME = .6f, BOY = 1.95f, BOY1 = 2.3f, BOY1_SON = 2.02f, EN1 = 1.75f, EN1_SON = 1.52f, EN2 = 1.9f, BEL = .72f, BAS = 1.72f;
        // Kameraman korttaki boşlukta kalır: fileye .75 m, yan panoya .45 m, dip panoya .5 m.
        const float FILE_PAY = .75f, X_COK = 3.85f, Z_COK = Court.L / 2 + .75f;

        static bool Uygun(V p, int on) { return p.z * -on >= FILE_PAY && p.z * -on <= Z_COK && Math.Abs(p.x) <= X_COK; }
        static V Nokta(V a, float aci, float d, float y) { return new V(a.x + (float)Math.Sin(aci) * d, y, a.z + (float)Math.Cos(aci) * d); }
        // aci: dünyada, +z'den. Oyuncunun önü fileye bakar (on = +1 ben, −1 rakip); gövde sevinçte kameraya döndüğü için açı yalnız arka planı seçer:
        // önden başlanır (arkada dip tribün), kamera fileye ya da panoya girecekse yana açılır (arkada yan tribün), sonra yaklaşır.
        struct Yol { public float aci, d, d2; public int yon; }
        static Yol Plan(V a, int on)
        {
            int yan = Yan(a); float n = on > 0 ? 0 : (float)Math.PI; Yol y = new Yol { d = -1 };
            for (float k = 1; k > .6f && y.d < 0; k -= .08f) for (float ek = 0; ek <= 172 && y.d < 0; ek += 4) for (int s = 1; s >= -1 && y.d < 0; s -= 2)
                    {   // çekimin bütün dönüşü boş yerde kalmalı; iki yönden biri yeter
                        float ac = n + on * yan * (ACI1 + s * ek) * RAD; for (int w = 1; w >= -1; w -= 2) if (Yay(a, on, ac, -on * yan * w, UZAK1 * k, 0)) { y.aci = ac; y.d = UZAK1 * k; y.yon = -on * yan * w; break; }
                    }
            if (y.d < 0) { V q = Nokta(a, n + on * yan * 90 * RAD, UZAK1 * .6f, 0); q = Sikistir(q, on); y.aci = (float)Math.Atan2(q.x - a.x, q.z - a.z); y.d = (q - a).Boy; }
            y.d2 = y.d; if (y.yon != 0) for (float e = UZAK2; e > y.d; e -= .1f) if (Yay(a, on, y.aci, y.yon, e, DON * DON_T * .6f)) { y.d2 = e; break; }
            return y;
        }
        static bool Yay(V a, int on, float aci, int yon, float d, float bas) { for (float u = bas; u <= DON * (DON_T + .6f) + SALINIM; u += 4) if (!Uygun(Nokta(a, aci + yon * u * RAD, d, 0), on)) return false; return true; }
        static V Sikistir(V q, int on) { return new V(Math.Max(-X_COK, Math.Min(X_COK, q.x)), q.y, -on * Math.Max(FILE_PAY, Math.Min(Z_COK, -on * q.z))); }
        // Yakın çekimin t anındaki dönüşü (derece): DON hızıyla başlar, DON_T'den sonra .6 sn'lik yumuşak duruş (online'da uzun bekleme).
        static float Donus(float t) { t = Math.Max(0, t); return DON * (t < DON_T ? t : DON_T + .6f * (1 - (float)Math.Exp(-(t - DON_T) / .6f))); }
        // Sevinçte gövde bu noktaya döner (PlayerView.zaferBak): çekimin orta açısı, iki aşamada da aynı. Kart gelirken gövde sıçramaz.
        public static V Merkez(V ayak, int on) { ayak.y = 0; var y = Plan(ayak, on); return Nokta(ayak, y.aci + y.yon * DON * YAKIN * .6f * RAD, y.d, 0); }
        public static int Yan(V ayak) { return ayak.x >= 0 ? -1 : 1; }   // kortun boş yanı
        static float Ara(float a, float b, float g) { return a + (b - a) * g; }
        static float Yumus(float u) { u = Math.Max(0, Math.Min(1, u)); return u * u * u * (u * (u * 6 - 15) + 10); }

        // Kartın kayışı (Hud) ve kameranın banda geçişi aynı eğri: kart ayakların altından gelir, bedenin üstünden geçmez. Çabuk kalkar, yumuşak oturur.
        public static float Gecis(float t) { return Yumus((float)Math.Pow(Math.Max(0, t / GEC), .75)); }

        // cekim 1 yakın, 2 kart; t: çekimin başından (sn); yakin: kart gelene dek yakın çekimin sürdüğü süre (sn; < 0: yakın çekim olmadı, karta kesildi).
        // ust/alt: karakterin karttaki bandı, ust1/alt1: yakın çekiminki (ekranın üstünden oran). kay: eksen dışı kayma (NDC, + yukarı).
        // Kamera düz bakar, karakter bandına mercek kaydırmayla oturur (mimari çekimdeki gibi): dikeyler dik kalır, karakter basılmaz.
        // alt1: yakın çekimde ayakların en alt yeri; yayın bandı varken onun üstü (2026-12-27).
        public const float UST1 = .14f, ALT1 = .88f;
        public static void Kamera(V ayak, int on, int cekim, float t, float yakin, bool sampiyon, bool azalt, float ust, float alt, float asp, out V p, out V bak, out float tv, out float kay, float alt1 = ALT1)
        {
            ayak.y = 0; var y = Plan(ayak, on); t = Math.Max(0, t); float g = cekim == 1 ? 0 : yakin < 0 || azalt ? 1 : Gecis(t);
            float t1 = cekim == 1 ? t : Math.Max(0, yakin) + t, don = Donus(cekim == 1 ? t : yakin);
            if (cekim == 2 && !azalt) don += SALINIM * (float)Math.Sin(2 * Math.PI * t / SALINIM_T);
            // yakın çekimin o anki hâli (kart gelirken de sürer) ile bant çekimi arasında tek, kesmesiz yol
            float d = y.d - ITME * (1 - (float)Math.Exp(-t1 / 1.3f)), yuk = YUK1, yak = Yumus((t1 - .5f) / 1.7f), boy = Ara(BOY1, BOY1_SON, yak);   // sıçrayış geniş, inişten sonra oyuncu büyür
            if (sampiyon && !azalt && t1 < VINC) { float u = 1 - t1 / VINC; yuk += 2.3f * u * u * u; }
            // Kart uzunsa (şampiyonluk, yıldızlı görev) bant ekranın %17'sine dek inerdi, oyuncu minicik kalırdı: o zaman belden yukarısı,
            // saçı başlığın hemen altında, bacakları kartın arkasında.
            float dar = g * Yumus((.205f - (alt - ust)) / .03f), tab = dar * BEL;
            d = Ara(d, y.d2, g); yuk = Ara(yuk, YUK2, g); boy = Ara(boy, Ara(BOY, BAS, dar), g); float en = Ara(Ara(EN1, EN1_SON, yak), EN2, g), dol = Ara(.92f, .85f, g); ust = Ara(UST1, ust, g); alt = Ara(alt1, alt, g);
            p = Sikistir(Nokta(ayak, y.aci + y.yon * don * RAD, d, yuk), on);
            float nt = 1 - 2 * ust, nb = 1 - 2 * alt, bant = Math.Max(.25f, nt - nb), orta = (nt + nb) / 2, uz = (new V(p.x, 0, p.z) - ayak).Boy;
            tv = Math.Max((boy - tab) / (uz * bant * dol), en / (2 * uz * asp * .92f));
            // Kesmeden sonra kadraj oturur (2026-12-25, "arcade hız hissi"): %OTUR geniş başlar, ~.3 sn'de yerine kapanır. Yalnız genişler, özne taşmaz.
            if (!azalt && !(sampiyon && (cekim == 1 || yakin >= 0))) tv *= 1 + OTUR * (float)Math.Exp(-t1 / OTUR_T);
            bak = new V(ayak.x, p.y, ayak.z); kay = Ara(orta - ((boy + tab) / 2 - p.y) / (uz * tv), nt - (boy - p.y) / (uz * tv), dar);
        }
    }
}
