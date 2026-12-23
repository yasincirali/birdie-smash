// Şapkanın saça oturması (2026-12-22). Şapkalar eski, daha yüksek başa ve saça göre çizilmişti: Sprint'in tepesi .72, eskisi .95 olunca
// saksı, fes, kedi kulağı ve benzerleri havada kaldı. Artık şapka da saç gibi başın gerçek yerine ve eğimine oturur (PlayerView.SacOturt) ve
// takılı saçın o noktadaki yüksekliğine iner. Birim baş çerçevesi (Aksesuar.Kur); yükseklik SacAg.Izgara'dan okunur. Listede olmayan şapka
// (kep, bere, miğfer, başlık…) kendi yüksekliğinde kalır. Önizleme ve ölçüm aynı hesabı yapar: tool/karakter/sprint/dolap/sapka.py.
// Maskotta (2026-12-23) aynı tablo, maskotun kendi baş yüzeyiyle (SapkaAg.Maskot); önizlemesi tool/karakter/sirt/maskot.py.
// Yalnız görünüş; maçta hiçbir hesaba girmez.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public static class SapkaOturus
    {
        enum Tur { Halka, Nokta, Hava, Indir }
        class Yer { public Tur t; public float a, b, y0, gom, olcek = 1; }
        // Halka: r yarıçaplı tabanı y0'da duran şapka, saça gom kadar gömülür. Nokta: ±x, z'de duran çift (kulak, boynuz). Hava: saçın tepesinden
        // bosluk kadar yukarıda süzülür. Indir: başı saran şapka, sabit pay (baş tepesi Sprint'ten alçak bedende o kadar daha).
        static Yer Halka(float r, float y0, float gom, float olcek = 1) { return new Yer { t = Tur.Halka, a = r, y0 = y0, gom = gom, olcek = olcek }; }
        static Yer Nokta(float x, float z, float y0, float gom) { return new Yer { t = Tur.Nokta, a = x, b = z, y0 = y0, gom = gom }; }
        static Yer Hava(float bosluk, float y0) { return new Yer { t = Tur.Hava, a = bosluk, y0 = y0 }; }
        static Yer Indir(float dy) { return new Yer { t = Tur.Indir, a = dy }; }
        static readonly Dictionary<string, Yer> TABLO = new Dictionary<string, Yer> {
            { "fes", Halka(.72f, .62f, .10f, .92f) }, { "cam_agaci", Halka(.45f, .82f, .06f) }, { "hediye_sapka", Halka(.62f, .77f, .05f) }, { "kaktus", Halka(.50f, .80f, .06f) },
            { "kardan_sapka", Halka(.45f, .80f, .05f) }, { "ordek", Halka(.40f, .98f, .05f) }, { "kurbaga", Halka(.45f, .85f, .05f) }, { "top_sapka", Halka(.62f, .85f, .05f) },
            { "orumcek", Halka(.40f, .90f, .05f) }, { "tac", Halka(.86f, .98f, .04f, .8f) },
            { "kedi", Nokta(.55f, 0, .92f, .10f) }, { "seytan", Nokta(.50f, .22f, .90f, .06f) }, { "tek_boynuz", Nokta(0, .50f, .90f, .05f) },
            { "hale", Hava(.42f, 1.71f) }, { "simit", Hava(.40f, 1.66f) }, { "ufo", Hava(.45f, 1.78f) }, { "isik_tac", Hava(.35f, 1.53f) },
            { "dondurma", Indir(-.36f) }, { "mantar", Indir(-.32f) }, { "pervane", Indir(-.20f) }, { "tencere", Indir(-.20f) }, { "hasir", Indir(-.15f) }, { "sombrero", Indir(-.20f) },
            { "dev_tuy", Indir(-.20f) }, { "buyucu", Indir(-.12f) }, { "cupcake", Indir(-.10f) }, { "kavuk", Indir(-.05f) },
            { "balkabagi", Indir(-.06f) } };
        // Omza inen ve çeneyi saran başlıklar dik durur: başın eğimiyle dönünce Kırmızı başlığın yakası ağzı kapatıyor, Balkabağı çeneyi açıyordu (r590).
        static readonly HashSet<string> DIK = new HashSet<string> { "kirmizi_baslik", "hayalet", "balkabagi" };

        // sprintSac: Sprint'in kendi saçı (FBX parçası) görünüyor; ağı okunmadığı için dikenlerin baş yüzeyinden yüksekliği sabit alınır.
        public static void Hesap(string sapka, SacAg.Secim sac, bool sprintSac, string beden, out float dy, out float olcek)
        {
            Yer y; dy = 0; olcek = 1; if (sapka == null || !TABLO.TryGetValue(sapka, out y)) return; olcek = y.olcek;
            var g = SacAg.Izgara(SacAg.Yeni(sac.aks) ? sac.aks : null, beden, sac.sapka); if (g == null) { olcek = 1; return; }
            float ek = sprintSac ? (beden == "oyuncak_kadin" ? .13f : .30f) : 0, h = 0;
            if (y.t == Tur.Halka) { for (int i = 0; i < 16; i++) h += Bak(g, y.a * y.olcek * Mathf.Cos(i * Mathf.PI / 8), y.a * y.olcek * Mathf.Sin(i * Mathf.PI / 8)); dy = h / 16 + ek - y.gom - y.y0 * y.olcek; }
            else if (y.t == Tur.Nokta) dy = (Bak(g, y.a, y.b) + Bak(g, -y.a, y.b)) * .5f + ek - y.gom - y.y0;
            else if (y.t == Tur.Hava) dy = Tepe(g) + ek * 1.7f + y.a - y.y0;
            else { var s = SacAg.Izgara(null, "oyuncak", 0); dy = y.a + Tepe(SacAg.Izgara(null, beden, 0)) - Tepe(s); }
        }
        // yer: PlayerView.SacOturt ile başa oturtulmuş düğüm, üstü birim baş çerçevesi (Aksesuar.Kur kökü). Dönüş: şapkanın çizileceği düğüm.
        public static Transform Uygula(Transform yer, string sapka, SacAg.Secim sac, bool sprintSac, string beden)
        {
            float en; var mg = SapkaAg.Maskot(beden, out en); if (mg != null) return Maskot(yer, sapka, beden, mg, en);
            float dy, o; Hesap(sapka, sac, sprintSac, beden, out dy, out o); var t = new GameObject("sapka").transform; t.SetParent(DIK.Contains(sapka) ? yer.parent : yer, false);
            t.localPosition = new Vector3(0, dy, 0); t.localScale = new Vector3(o, o, o); return t;
        }
        // Maskot (2026-12-23): yer birim baş. Üste konan parça baş yüzeyine iner; başı saran şapka tepeye göre iner ve başın eni kadar genişler.
        // Tüycük'ün başı koni gibi: biraz daha iner. Hamamböceğinin gözleri tepeden çıkar: şapka gözü örtmesin diye biraz yukarıda durur.
        // Court Pop parçaları (cp_) saçsız insan tepesine göre çizildi (Aksesuar "tepe" düğümü bunun altına girer), yalnız tepe farkı kadar iner.
        static Transform Maskot(Transform yer, string sapka, string beden, float[] g, float en)
        {
            float dy, ex = 1, ey = 1; Yer y; TABLO.TryGetValue(sapka, out y); bool cp = sapka.StartsWith("cp_");
            if (y != null && y.t == Tur.Halka) { float h = 0; for (int i = 0; i < 16; i++) h += Bak(g, y.a * y.olcek * Mathf.Cos(i * Mathf.PI / 8), y.a * y.olcek * Mathf.Sin(i * Mathf.PI / 8)); dy = h / 16 - y.gom - y.y0 * y.olcek; ex = ey = y.olcek; }
            else if (y != null && y.t == Tur.Nokta) dy = (Bak(g, y.a, y.b) + Bak(g, -y.a, y.b)) * .5f - y.gom - y.y0;
            else if (y != null && y.t == Tur.Hava) dy = Tepe(g) + y.a - y.y0;
            else
            {
                dy = (y != null ? y.a : 0) + Tepe(g) - Tepe(SacAg.Izgara(null, "oyuncak", 0)); ex = en;
                if (beden == "tuycuk") { if (sapka == "hayalet") ex *= 1.3f; else if (sapka == "cp_bas") ex *= 1.25f; else if (!cp) dy -= .14f; }
                else if (!cp && sapka != "hayalet") dy += beden == "hamambocegi" ? .10f : beden == "hamambocegi_erkek" ? .06f : 0;
            }
            var t = new GameObject("sapka").transform; t.SetParent(yer, false); t.localPosition = new Vector3(0, dy, 0); t.localScale = new Vector3(ex, ey, ex); return t;
        }
        static float Tepe(float[] g) { float m = -9; foreach (var y in g) if (y > m) m = y; return m; }
        static float Bak(float[] g, float x, float z) { return g[SacAg.Goz(x) * SacAg.IZ + SacAg.Goz(z)]; }
    }
}
