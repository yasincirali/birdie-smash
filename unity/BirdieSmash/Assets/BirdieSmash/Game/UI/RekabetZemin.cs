// Oyna'daki rekabet sahnesinin zemini (2026-12-22): figürlerin arkasında iki renge ayrılan arena (solda senin limonun,
// sağda rakibin orkidesi), ortada çapraz ayrım çizgileri, ayaklarının altında ince halkalı platform. Işıma, patlama yok
// (yasin 19 Ara: ayak ve hareket hep açık seçik görünmeli); hareket etmez, yalnız ölçü değişince bir kez çizilir. Tek ağ, dokusuz
// (köşe rengi): Oyna'ya bir çizim çağrısı ekler.
using UnityEngine;
using UnityEngine.UIElements;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        float rzUst, rzOlcek;   // kutunun üst payı ve ölçek yüksekliği (AfisYerlestir)
        static readonly Color RZ_SOL = new Color(.11f, .47f, .59f, .55f), RZ_SAG = new Color(.59f, .157f, .47f, .55f), RZ_LIMON = new Color(.8f, .95f, .31f), RZ_ORKIDE = new Color(.94f, .384f, .675f), RZ_PLATFORM = new Color(.047f, .118f, .33f, .72f);
        const float RZ_EGIM = .28f; const int RZ_KOL = 8, RZ_DILIM = 56;
        void RekabetZeminCiz(MeshGenerationContext ctx)
        {
            var r = ctx.visualElement.contentRect; float W = r.width, h = rzOlcek; if (W <= 1 || h <= 1 || float.IsNaN(W)) return;
            float cx = W / 2, cy = rzUst + .5f * h, yAlt = rzUst + .905f * h, sol = W * .52f;
            // 2026-12-25: paneller, çizgiler ve ışık üst şeridin alt kenarında bitiyordu; sayfa aşağı çekilince düz bir dikiş görünüyordu. Şimdi
            // şeridin arkasında yukarı doğru sürer ve tavanda söner (RZ_TAVAN); dururken görünen kısım aynı.
            float ek = rzTepe + RZ_TAVAN, yT = rzTepe - ek; float[] ys = { yT, yT + ek * .4f, yT + ek * .75f, rzTepe + 26, yAlt - 40, yAlt }; float[] ya = { 0, .35f, .8f, 1, 1, 0 }; int SIRA = ys.Length, KOL = RZ_KOL + 1;
            // iki renkli paneller: ayrıma doğru söner
            int kose = 2 * SIRA * (KOL + 1), ucgen = 2 * (SIRA - 1) * KOL * 6; const int CIZGI = 5; kose += CIZGI * 2 * SIRA; ucgen += CIZGI * (SIRA - 1) * 6; kose += 2 + (RZ_DILIM + 1) * 3; ucgen += RZ_DILIM * 6 + RZ_DILIM * 6;
            kose += 2 * (IS_X + 1) * (IS_Y + IS_EK + 1); ucgen += 2 * IS_X * (IS_Y + IS_EK) * 6; kose += LAMBA_KOSE; ucgen += LAMBA_UCGEN;
            var m = ctx.Allocate(kose, ucgen); ushort n = 0;
            for (int s = 0; s < 2; s++)
            {
                Color c = s == 0 ? RZ_SOL : RZ_SAG; float yon = s == 0 ? -1 : 1; ushort ilk = n;
                for (int j = 0; j < SIRA; j++) for (int i = 0; i <= KOL; i++)
                {   // son kolon: eğim yukarıda paneli yana iter, kenarda boşluk kalmasın
                    float t = Mathf.Min(1, i / (float)RZ_KOL), u = Mathf.Lerp(12, W * .75f, t) + (i > RZ_KOL ? ek * RZ_EGIM + 60 : 0), a = Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - 12) / sol));
                    Kose(m, ref n, Mathf.Clamp(cx + yon * u - (ys[j] - cy) * RZ_EGIM, 0, W), ys[j], new Color(c.r, c.g, c.b, c.a * a * ya[j]));
                }
                for (int j = 0; j < SIRA - 1; j++) for (int i = 0; i < KOL; i++) Dortgen(m, ilk + j * (KOL + 1) + i, ilk + j * (KOL + 1) + i + 1, ilk + (j + 1) * (KOL + 1) + i + 1, ilk + (j + 1) * (KOL + 1) + i, s == 0);
            }
            // çapraz ayrım: ortada beyaz, yanlarında iki rengin çizgisi
            Cizgi(m, ref n, cx, cy, 0, .9f, new Color(1, 1, 1, .5f), ys, ya); Cizgi(m, ref n, cx, cy, -26, 1.3f, Alfa(RZ_LIMON, .36f), ys, ya); Cizgi(m, ref n, cx, cy, -34, 1.3f, Alfa(RZ_LIMON, .2f), ys, ya);
            Cizgi(m, ref n, cx, cy, 26, 1.3f, Alfa(RZ_ORKIDE, .36f), ys, ya); Cizgi(m, ref n, cx, cy, 34, 1.3f, Alfa(RZ_ORKIDE, .2f), ys, ya);
            // Sahne ışığı (2026-12-23, yasin: "Top böyle ışıklandırmayla odakta olabilir"): çevre biraz kısılır, tepeden tüy topa inen yumuşak huzme
            // ve platformda bıraktığı oval. Hepsi figürlerin arkasında, köşe renginde ve durağan: patlama yok, yüzler olduğu gibi okunur.
            Isikla(m, ref n, W, h, TaniIsikKapali ? 0 : 1, yAlt, yT);
            // platform: koyu elips ve iki renkli ince halka
            float ey = rzUst + Afis.AYAK_CIZGI * h, ex = Mathf.Min(W * .47f, h * .62f), eb = h * .05f; ushort orta = n; Kose(m, ref n, cx, ey, RZ_PLATFORM); ushort hal = n;
            for (int i = 0; i <= RZ_DILIM; i++)
            {
                float a = i / (float)RZ_DILIM * Mathf.PI * 2, c = Mathf.Cos(a), s = Mathf.Sin(a); var renk = Color.Lerp(RZ_LIMON, RZ_ORKIDE, Mathf.SmoothStep(0, 1, Mathf.Clamp01(c * 3 + .5f)));
                Kose(m, ref n, cx + c * ex, ey + s * eb, RZ_PLATFORM); Kose(m, ref n, cx + c * (ex + 1.6f), ey + s * (eb + 1.6f), Alfa(renk, Mathf.Lerp(.8f, .4f, s)));
            }
            // ışığın platforma düştüğü oval
            ushort isO = n; Kose(m, ref n, cx, ey, new Color(1, .97f, .88f, TaniIsikKapali ? 0 : .2f)); ushort isH = n; for (int i = 0; i <= RZ_DILIM; i++) { float a = i / (float)RZ_DILIM * Mathf.PI * 2; Kose(m, ref n, cx + Mathf.Cos(a) * h * .34f, ey + Mathf.Sin(a) * eb * .82f, new Color(1, .97f, .88f, 0)); }
            for (int i = 0; i < RZ_DILIM; i++) Ucgen(m, isO, isH + i, isH + i + 1);
            for (int i = 0; i < RZ_DILIM; i++)
            {
                int k = hal + i * 2; Ucgen(m, orta, k, k + 2); Dortgen(m, k, k + 1, k + 3, k + 2, false);
            }
        }
        const int IS_X = 28, IS_Y = 16, IS_EK = 6, LAMBA_KOSE = 4 + 4 + 2 * 13, LAMBA_UCGEN = 6 + 6 + 12 * 3 + 12 * 3; const float RZ_TAVAN = 330; public const float TOP_CIZGI = .195f;   // topun ortası, ölçek kutusunun tepesinden (h)
        public static bool TaniIsikKapali;   // ekran turu: ışığın payı için kapatılır
        void Isikla(MeshWriteData m, ref ushort n, float W, float h, float guc, float yAlt, float yT)
        {
            float cx = W / 2, ty = rzUst + TOP_CIZGI * h, ey = rzUst + Afis.AYAK_CIZGI * h, y0 = rzTepe, y1 = yAlt;
            // Huzmenin iki kenarı yukarı doğru uzatılınca tavanda bir noktada buluşur: lamba orada asılı. Üst şeridin arkasında, sayfa çekilince görünür.
            float yL = y0 - .085f / .275f * (ey - y0); float[] yk = { yT, Mathf.Lerp(yT, yL, .5f), yL - 1, yL, Mathf.Lerp(yL, y0, .33f), Mathf.Lerp(yL, y0, .66f) };
            for (int kat = 0; kat < 2; kat++)
            {
                ushort ilk = n;
                for (int j = 0; j <= IS_Y + IS_EK; j++) for (int i = 0; i <= IS_X; i++)
                {
                    float y = j < IS_EK ? yk[j] : Mathf.Lerp(y0, y1, (j - IS_EK) / (float)IS_Y);
                    // huzme: tepede dar, aşağı doğru açılır ve söner
                    float tu = Mathf.Min(1, (y - y0) / Mathf.Max(1, ey - y0)), t = Mathf.Max(0, tu), en = h * Mathf.Max(.012f, Mathf.LerpUnclamped(.085f, .36f, tu));
                    // Kolonlar huzmeyle birlikte açılır: ortadaki dokuzar kolon huzmenin içinde, gerisi kenara kadar. Işığın kenarı tepede de düz kalır.
                    int k = i - IS_X / 2, ka = k < 0 ? -k : k; float ic = Mathf.Min(en, W * .46f), x = cx + (k < 0 ? -1 : 1) * (ka <= 9 ? ic * ka / 9f : Mathf.Lerp(ic, W / 2, Mathf.Pow((ka - 9) / (IS_X / 2 - 9f), 1.3f)));
                    float d = Mathf.Abs(x - cx) / en, huz = y < yL - .5f ? 0 : 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((d - .42f) / .58f));
                    float r2 = ((x - cx) * (x - cx) + (y - ty) * (y - ty)) / (h * h), top = Mathf.Exp(-r2 / (.115f * .115f)), sonu = 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((y - y1 + 34) / 34)), bas = kat == 1 ? 1 : Mathf.SmoothStep(0, 1, Mathf.Clamp01((y - yT) / Mathf.Max(1, (y0 - yT) * .9f)));
                    if (kat == 0) Kose(m, ref n, x, y, new Color(.015f, .045f, .14f, .52f * guc * (1 - Mathf.Clamp01(huz * Mathf.Lerp(1, .7f, t) + top)) * sonu * bas));
                    else Kose(m, ref n, x, y, new Color(1, .97f, .88f, guc * (.27f * huz * Mathf.Lerp(1, .34f, Mathf.Pow(t, .7f)) + .04f * top) * sonu * bas));
                }
                for (int j = 0; j < IS_Y + IS_EK; j++) for (int i = 0; i < IS_X; i++) Dortgen(m, ilk + j * (IS_X + 1) + i, ilk + j * (IS_X + 1) + i + 1, ilk + (j + 1) * (IS_X + 1) + i + 1, ilk + (j + 1) * (IS_X + 1) + i, false);
            }
            Lamba(m, ref n, cx, yL, h / 300f, guc);
        }
        // Tavandan sarkan küçük sahne lambası: askı, gövde, altında ışıklı cam.
        static void Lamba(MeshWriteData m, ref ushort n, float cx, float y, float s, float guc)
        {
            Color govde = new Color(.035f, .075f, .17f, 1), kenar = new Color(.09f, .17f, .34f, 1), cam = new Color(1, .97f, .88f, .95f * guc);
            ushort a = n; Kose(m, ref n, cx - .9f * s, y - 64 * s, Alfa(kenar, 0)); Kose(m, ref n, cx + .9f * s, y - 64 * s, Alfa(kenar, 0)); Kose(m, ref n, cx + .9f * s, y - 11 * s, kenar); Kose(m, ref n, cx - .9f * s, y - 11 * s, kenar); Dortgen(m, a, a + 1, a + 2, a + 3, false);
            ushort g = n; Kose(m, ref n, cx - 5 * s, y - 13 * s, kenar); Kose(m, ref n, cx + 5 * s, y - 13 * s, kenar); Kose(m, ref n, cx + 9 * s, y, govde); Kose(m, ref n, cx - 9 * s, y, govde); Dortgen(m, g, g + 1, g + 2, g + 3, false);
            for (int k = 0; k < 2; k++)   // camın yumuşak çevresi, sonra cam
            {
                float ex = (k == 0 ? 15 : 8) * s, eb = (k == 0 ? 7 : 2.4f) * s; Color c = k == 0 ? Alfa(cam, .3f * guc) : cam; ushort o = n; Kose(m, ref n, cx, y, c); ushort hk = n;
                for (int i = 0; i < 12; i++) { float q = i / 12f * Mathf.PI * 2; Kose(m, ref n, cx + Mathf.Cos(q) * ex, y + Mathf.Sin(q) * eb, k == 0 ? Alfa(c, 0) : c); }
                for (int i = 0; i < 12; i++) Ucgen(m, o, hk + i, hk + (i + 1) % 12);
            }
        }
        float rzTepe;   // üst şeridin alt kenarı: paneller oradan başlar
        static Color Alfa(Color c, float a) { c.a = a; return c; }
        static void Kose(MeshWriteData m, ref ushort n, float x, float y, Color c) { m.SetNextVertex(new Vertex { position = new Vector3(x, y, Vertex.nearZ), tint = c }); n++; }
        static void Ucgen(MeshWriteData m, int a, int b, int c) { m.SetNextIndex((ushort)a); m.SetNextIndex((ushort)b); m.SetNextIndex((ushort)c); }
        static void Dortgen(MeshWriteData m, int a, int b, int c, int d, bool ters) { if (ters) { Ucgen(m, a, c, b); Ucgen(m, a, d, c); } else { Ucgen(m, a, b, c); Ucgen(m, a, c, d); } }
        static void Cizgi(MeshWriteData m, ref ushort n, float cx, float cy, float kay, float yari, Color c, float[] ys, float[] ya)
        {
            ushort ilk = n; for (int j = 0; j < ys.Length; j++) { float x = cx + kay - (ys[j] - cy) * RZ_EGIM; var r = Alfa(c, c.a * ya[j]); Kose(m, ref n, x - yari, ys[j], r); Kose(m, ref n, x + yari, ys[j], r); }
            for (int j = 0; j < ys.Length - 1; j++) Dortgen(m, ilk + j * 2, ilk + j * 2 + 1, ilk + j * 2 + 3, ilk + j * 2 + 2, false);
        }
    }
}
