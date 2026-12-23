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
            float[] ys = { rzTepe, rzTepe + 26, yAlt - 40, yAlt }; float[] ya = { 0, 1, 1, 0 };
            // iki renkli paneller: ayrıma doğru söner
            int kose = 2 * 4 * (RZ_KOL + 1), ucgen = 2 * 3 * RZ_KOL * 6; const int CIZGI = 5; kose += CIZGI * 8; ucgen += CIZGI * 18; kose += 2 + (RZ_DILIM + 1) * 3; ucgen += RZ_DILIM * 6 + RZ_DILIM * 6;
            kose += 2 * (IS_X + 1) * (IS_Y + 1); ucgen += 2 * IS_X * IS_Y * 6;
            var m = ctx.Allocate(kose, ucgen); ushort n = 0;
            for (int s = 0; s < 2; s++)
            {
                Color c = s == 0 ? RZ_SOL : RZ_SAG; float yon = s == 0 ? -1 : 1; ushort ilk = n;
                for (int j = 0; j < 4; j++) for (int i = 0; i <= RZ_KOL; i++)
                {
                    float t = i / (float)RZ_KOL, u = Mathf.Lerp(12, W * .75f, t), a = Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - 12) / sol));
                    Kose(m, ref n, Mathf.Clamp(cx + yon * u - (ys[j] - cy) * RZ_EGIM, 0, W), ys[j], new Color(c.r, c.g, c.b, c.a * a * ya[j]));
                }
                for (int j = 0; j < 3; j++) for (int i = 0; i < RZ_KOL; i++) Dortgen(m, ilk + j * (RZ_KOL + 1) + i, ilk + j * (RZ_KOL + 1) + i + 1, ilk + (j + 1) * (RZ_KOL + 1) + i + 1, ilk + (j + 1) * (RZ_KOL + 1) + i, s == 0);
            }
            // çapraz ayrım: ortada beyaz, yanlarında iki rengin çizgisi
            Cizgi(m, ref n, cx, cy, 0, .9f, new Color(1, 1, 1, .5f), ys, ya); Cizgi(m, ref n, cx, cy, -26, 1.3f, Alfa(RZ_LIMON, .36f), ys, ya); Cizgi(m, ref n, cx, cy, -34, 1.3f, Alfa(RZ_LIMON, .2f), ys, ya);
            Cizgi(m, ref n, cx, cy, 26, 1.3f, Alfa(RZ_ORKIDE, .36f), ys, ya); Cizgi(m, ref n, cx, cy, 34, 1.3f, Alfa(RZ_ORKIDE, .2f), ys, ya);
            // Sahne ışığı (2026-12-23, yasin: "Top böyle ışıklandırmayla odakta olabilir"): çevre biraz kısılır, tepeden tüy topa inen yumuşak huzme
            // ve platformda bıraktığı oval. Hepsi figürlerin arkasında, köşe renginde ve durağan: patlama yok, yüzler olduğu gibi okunur.
            Isikla(m, ref n, W, h, TaniIsikKapali ? 0 : 1, yAlt);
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
        const int IS_X = 28, IS_Y = 16; public const float TOP_CIZGI = .195f;   // topun ortası, ölçek kutusunun tepesinden (h)
        public static bool TaniIsikKapali;   // ekran turu: ışığın payı için kapatılır
        void Isikla(MeshWriteData m, ref ushort n, float W, float h, float guc, float yAlt)
        {
            float cx = W / 2, ty = rzUst + TOP_CIZGI * h, ey = rzUst + Afis.AYAK_CIZGI * h, y0 = rzTepe, y1 = yAlt;
            for (int kat = 0; kat < 2; kat++)
            {
                ushort ilk = n;
                for (int j = 0; j <= IS_Y; j++) for (int i = 0; i <= IS_X; i++)
                {
                    float u = i / (float)IS_X * 2 - 1; u = Mathf.Sign(u) * Mathf.Pow(Mathf.Abs(u), 1.6f); float x = cx + u * W / 2, y = Mathf.Lerp(y0, y1, j / (float)IS_Y);   // ortada sık
                    // huzme: tepede dar, aşağı doğru açılır ve söner
                    float t = Mathf.Clamp01((y - y0) / Mathf.Max(1, ey - y0)), en = h * Mathf.Lerp(.085f, .36f, t), d = Mathf.Abs(x - cx) / en, huz = 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((d - .42f) / .58f));
                    float r2 = ((x - cx) * (x - cx) + (y - ty) * (y - ty)) / (h * h), top = Mathf.Exp(-r2 / (.115f * .115f)), sonu = 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((y - y1 + 34) / 34)), bas = Mathf.SmoothStep(0, 1, Mathf.Clamp01((y - y0) / 10 + .35f));
                    if (kat == 0) Kose(m, ref n, x, y, new Color(.015f, .045f, .14f, .52f * guc * (1 - Mathf.Clamp01(huz * Mathf.Lerp(1, .7f, t) + top)) * sonu * bas));
                    else Kose(m, ref n, x, y, new Color(1, .97f, .88f, guc * (.27f * huz * Mathf.Lerp(1, .34f, Mathf.Pow(t, .7f)) + .04f * top) * sonu * bas));
                }
                for (int j = 0; j < IS_Y; j++) for (int i = 0; i < IS_X; i++) Dortgen(m, ilk + j * (IS_X + 1) + i, ilk + j * (IS_X + 1) + i + 1, ilk + (j + 1) * (IS_X + 1) + i + 1, ilk + (j + 1) * (IS_X + 1) + i, false);
            }
        }
        float rzTepe;   // üst şeridin alt kenarı: paneller oradan başlar
        static Color Alfa(Color c, float a) { c.a = a; return c; }
        static void Kose(MeshWriteData m, ref ushort n, float x, float y, Color c) { m.SetNextVertex(new Vertex { position = new Vector3(x, y, Vertex.nearZ), tint = c }); n++; }
        static void Ucgen(MeshWriteData m, int a, int b, int c) { m.SetNextIndex((ushort)a); m.SetNextIndex((ushort)b); m.SetNextIndex((ushort)c); }
        static void Dortgen(MeshWriteData m, int a, int b, int c, int d, bool ters) { if (ters) { Ucgen(m, a, c, b); Ucgen(m, a, d, c); } else { Ucgen(m, a, b, c); Ucgen(m, a, c, d); } }
        static void Cizgi(MeshWriteData m, ref ushort n, float cx, float cy, float kay, float yari, Color c, float[] ys, float[] ya)
        {
            ushort ilk = n; for (int j = 0; j < 4; j++) { float x = cx + kay - (ys[j] - cy) * RZ_EGIM; var r = Alfa(c, c.a * ya[j]); Kose(m, ref n, x - yari, ys[j], r); Kose(m, ref n, x + yari, ys[j], r); }
            for (int j = 0; j < 3; j++) Dortgen(m, ilk + j * 2, ilk + j * 2 + 1, ilk + j * 2 + 3, ilk + j * 2 + 2, false);
        }
    }
}
