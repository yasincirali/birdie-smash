// Maç sonu sevincinin kamerası (2026-12-22, yasin: "Maç sonu sevince de böyle bir sahne kuralım, çekim açısı vs profesyonel olmalı").
// Tekrarla (Core/TekrarKurgu) aynı yayın dili; saf C#, tool/unity_test/TekrarOlc.cs kortun her yerinde denetler.
//
// Neden değişti: eski kamera 0,9 sn'de yayın yerinden oyuncunun 70° yanına uçuyordu. Kart payı yüzünden 9,5 m geride duruyor, yolu
// yan tribünün içinden geçiyor, oyuncunun arkasında boş zemin kalıyordu. Yayında maç biter bitmez kameraman korta girer (BWF planı
// kamera 6: el kamerası, pano sınırını geçebilen tek kamera): alçak, önden, oyuncuya yürür; arkası tribündür.
//
// Çekim listesi (ekran saniyesi, son sayıdan):
//  0        ana kamera: son top yerde görünür                                     KES (.35 sn)
//  1 Kahraman  el kamerası, dizin hizasında, önden 28°, tam boy; oyuncuya .3 m/sn yürür   kart gelene dek (rakipte 1,25 sn)
//  2 Portre    aynı kamera öbür çapraza geçmiş (kesmede ≥ 30° açı farkı: 30° kuralı), göğüs hizası; çok yavaş salınan yarım daire.
//              Kart varken karakter kartın üstündeki bantta; kart kaldıkça sürer.
//  Tur şampiyonluğunda 2. çekim vinçle başlar: 2,3 m yukarıdan, dolu tribünden portreye iner (1,6 sn).
// Kayıpta (çevrimdışı) yok: kamera yayın açısında kalır. Online kaybeden kazananın dansını aynı iki çekimle izler, kendi yarısında
// değil rakibin yarısında (arkası uzak tribün). Hareketi azaltta yalnız 2. çekim, kıpırtısız.
using System;
using V = BirdieSmash.Core.TekrarKurgu.V;

namespace BirdieSmash.Core
{
    public static class ZaferKurgu
    {
        public const float KES = .35f, IKINCI = 1.25f, VINC = 1.6f;
        public const float ACI1 = 28, ACI2 = -14, SALINIM = 7, SALINIM_T = 9;   // derece, derece, derece, sn (tam gidiş dönüş)
        public const float OTUR = .16f, OTUR_T = .09f;
        const float UZAK1 = 3.9f, UZAK2 = 4.4f, YUK1 = .45f, YUK2 = .95f, ITME = .3f, BOY = 1.95f, BOY1 = 2.3f, EN1 = 1.75f, EN2 = 1.9f;
        // Kameraman korttaki boşlukta kalır: fileye .75 m, yan panoya .45 m, dip panoya .5 m.
        const float FILE_PAY = .75f, X_COK = 3.85f, Z_COK = Court.L / 2 + .75f;

        static bool Uygun(V p, int on) { return p.z * -on >= FILE_PAY && p.z * -on <= Z_COK && Math.Abs(p.x) <= X_COK; }
        static V Nokta(V a, int on, int yan, float aci, float d, float y) { float r = aci * (float)Math.PI / 180; return new V(a.x + yan * (float)Math.Sin(r) * d, y, a.z + on * (float)Math.Cos(r) * d); }
        // Oyuncunun önü fileye bakar (on = +1 ben, −1 rakip); gövde sevinçte kameraya döndüğü için açı yalnız arka planı seçer: önden
        // başlanır (arkada dip tribün), kamera fileye ya da panoya girecekse yana açılır (arkada yan tribün), sonra yaklaşır.
        // kesen: birinci çekimin yönü; ikinci çekim ondan en az FARK derece ayrı durur (daha azı kesmede sıçrama gibi okunur).
        public const float FARK = 32;
        public static V Yer(V ayak, int on, int yan, float aci, float d, float y, V? kesen = null)
        {
            Func<V, bool> ayri = p => { if (!kesen.HasValue) return true; V a = (new V(p.x, 0, p.z) - ayak).Birim, b = (new V(kesen.Value.x, 0, kesen.Value.z) - ayak).Birim; return V.Ic(a, b) < Math.Cos(FARK * Math.PI / 180); };
            for (float k = 1; k > .6f; k -= .08f) for (float ek = 0; ek <= 172; ek += 4) foreach (int s in new[] { 1, -1 })
                    { V p = Nokta(ayak, on, yan, aci + s * ek, d * k, y); if (Uygun(p, on) && ayri(p)) return p; }
            V q = Nokta(ayak, on, yan, 90, d * .6f, y); return new V(Math.Max(-X_COK, Math.Min(X_COK, q.x)), y, -on * Math.Max(FILE_PAY, Math.Min(Z_COK, -on * q.z)));
        }
        // Çekimin ortası: sevinçte gövde o anki kameraya döner (PlayerView.zaferBak). Dönüş kesmenin altında değişir, ekranda görünmez.
        public static V Merkez(V ayak, int on, int cekim) { ayak.y = 0; return cekim == 2 ? Ikinci(ayak, on) : Yer(ayak, on, Yan(ayak), ACI1, UZAK1, YUK1); }
        static V Ikinci(V ayak, int on) { ayak.y = 0; int yan = Yan(ayak); return Yer(ayak, on, yan, ACI2, UZAK2, YUK2, Yer(ayak, on, yan, ACI1, UZAK1, YUK1)); }
        public static int Yan(V ayak) { return ayak.x >= 0 ? -1 : 1; }   // kortun boş yanı

        // cekim 1/2, t: çekimin başından (sn), bant: karakterin duracağı yer (ekranın üstünden oran). kay: eksen dışı kayma (NDC, + yukarı).
        // Kamera düz bakar, karakter bandına mercek kaydırmayla oturur (mimari çekimdeki gibi): dikeyler dik kalır, karakter basılmaz.
        public static void Kamera(V ayak, int on, int cekim, float t, bool sampiyon, bool azalt, float ust, float alt, float asp, out V p, out V bak, out float tv, out float kay)
        {
            int yan = Yan(ayak); float boy, en, dol; V m; ayak.y = 0;
            if (cekim == 1)
            {
                p = Yer(ayak, on, yan, ACI1, UZAK1, YUK1); V ic = ayak - p; ic.y = 0; p = p + ic.Birim * Math.Min(.55f, ITME * Math.Max(0, t)); boy = BOY1; en = EN1; dol = .92f;
            }
            else
            {
                p = Ikinci(ayak, on);
                if (!azalt)
                {   // salınım: oyuncunun çevresinde ±7°; sınırı aşan uçta durur (Uygun)
                    float a = (float)(Math.Atan2(p.x - ayak.x, p.z - ayak.z) + SALINIM * Math.PI / 180 * Math.Sin(2 * Math.PI * t / SALINIM_T)), d = (new V(p.x, 0, p.z) - ayak).Boy;
                    var q = new V(ayak.x + (float)Math.Sin(a) * d, p.y, ayak.z + (float)Math.Cos(a) * d); q.x = Math.Max(-X_COK, Math.Min(X_COK, q.x)); q.z = -on * Math.Max(FILE_PAY, Math.Min(Z_COK, -on * q.z)); p = q;
                    if (sampiyon && t < VINC) { float u = t / VINC; u = 1 - (1 - u) * (1 - u) * (1 - u); p.y += 2.3f * (1 - u); }
                }
                boy = BOY; en = EN2; dol = .85f;
            }
            m = ayak + new V(0, boy / 2, 0); float nt = 1 - 2 * ust, nb = 1 - 2 * alt, bant = Math.Max(.25f, nt - nb), orta = (nt + nb) / 2, uz = (new V(p.x, 0, p.z) - ayak).Boy;
            tv = Math.Max(boy / (uz * bant * dol), en / (2 * uz * asp * .92f));
            // Kesmeden sonra kadraj oturur (2026-12-25, "arcade hız hissi"): %OTUR geniş başlar, ~.3 sn'de yerine kapanır. Yalnız genişler, özne taşmaz.
            if (!azalt && !(cekim == 2 && sampiyon)) tv *= 1 + OTUR * (float)Math.Exp(-Math.Max(0, t) / OTUR_T);
            bak = new V(ayak.x, p.y, ayak.z); kay = orta - (m.y - p.y) / (uz * tv);
        }
    }
}
