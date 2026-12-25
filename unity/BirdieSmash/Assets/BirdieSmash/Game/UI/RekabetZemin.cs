// Oyna'daki rekabet sahnesinin zemini (2026-12-22): figürlerin arkasında iki renge ayrılan arena (solda senin limonun,
// sağda rakibin orkidesi), yukarıda saklanan UFO'dan topa inen ışık ve ayaklarının altında ince halkalı platform. Işıma, patlama yok
// (yasin 19 Ara: ayak ve hareket hep açık seçik görünmeli); hareket etmez, yalnız ölçü değişince bir kez çizilir. Üç kat: köşe
// renkli zemin, UFO resmi (k3_ufo, yalnız sayfa aşağı çekilince) ve dokulu ışıklar (k3_isik).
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
            int kose = 2 * SIRA * (KOL + 1), ucgen = 2 * (SIRA - 1) * KOL * 6; kose += SIRA * (KS_KOLON + 1); ucgen += (SIRA - 1) * KS_KOLON * 6; kose += 1 + (RZ_DILIM + 1) * 2; ucgen += RZ_DILIM * 9; kose += 2 * (1 + 4 * (IZ_DILIM + 1)); ucgen += 2 * IZ_DILIM * 21;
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
            // Sahne ışığı (2026-12-23, yasin: "Top böyle ışıklandırmayla odakta olabilir"; 2026-12-25: "Işık yapay oldu, sahnenin hissine uygun
            // olmalı"): tek kaynak, yukarıdan topa ve platforma. Salon kenarlara doğru karanlığa gömülür, ışığın çevresinde tribün seçilir. İki
            // tarafın rengi hüzme değil, salonun kendi rengi (paneller). Hepsi figürlerin arkasında ve durağan; yüzler okunur.
            float guc = TaniIsikKapali ? 0 : 1; int kis = n;
            for (int j = 0; j < SIRA; j++) for (int i = 0; i <= KS_KOLON; i++) { float t = i / (float)KS_KOLON * 2 - 1, x = cx + t * W / 2, u = Mathf.Abs(x - cx) / h; Kose(m, ref n, x, ys[j], new Color(.010f, .030f, .095f, guc * ya[j] * Mathf.Lerp(.20f, .66f, Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - .06f) / .56f))))); }
            for (int j = 0; j < SIRA - 1; j++) for (int i = 0; i < KS_KOLON; i++) { int k = kis + j * (KS_KOLON + 1) + i; Dortgen(m, k, k + 1, k + KS_KOLON + 2, k + KS_KOLON + 1, false); }
            // platform: koyu elips ve iki renkli ince halka
            float ey = rzUst + Afis.AYAK_CIZGI * h, ex = Mathf.Min(W * .47f, h * .62f), eb = h * .05f; ushort orta = n; Kose(m, ref n, cx, ey, RZ_PLATFORM); ushort hal = n;
            for (int i = 0; i <= RZ_DILIM; i++)
            {
                float a = i / (float)RZ_DILIM * Mathf.PI * 2, c = Mathf.Cos(a), s = Mathf.Sin(a); var renk = Color.Lerp(RZ_LIMON, RZ_ORKIDE, Mathf.SmoothStep(0, 1, Mathf.Clamp01(c * 3 + .5f)));
                Kose(m, ref n, cx + c * ex, ey + s * eb, RZ_PLATFORM); Kose(m, ref n, cx + c * (ex + 1.6f), ey + s * (eb + 1.6f), Alfa(renk, Mathf.Lerp(.8f, .4f, s)));
            }
            for (int i = 0; i < RZ_DILIM; i++)
            {
                int k = hal + i * 2; Ucgen(m, orta, k, k + 2); Dortgen(m, k, k + 1, k + 3, k + 2, false);
            }
            // ışığın düştüğü yer: platformda kenarı eriyen havuz, topun çevresinde hafif aydınlık
            Hale(m, ref n, cx, ey, .46f * h, .066f * h, ISIK_ORTA, .62f * guc, 3.0f); Hale(m, ref n, cx, rzUst + TOP_CIZGI * h, .34f * h, .34f * h, ISIK_ORTA, .20f * guc, 3.4f);
        }
        const int IZ_DILIM = 32, KS_KOLON = 10; const float RZ_TAVAN = 330; public const float TOP_CIZGI = .195f;   // topun ortası, ölçek kutusunun tepesinden (h)
        static readonly Color ISIK_ORTA = new Color(.80f, .90f, 1), ISIK_SICAK = new Color(1, .95f, .84f);
        // Yumuşak oval aydınlık: ortadan kenara çan eğrisiyle söner. Figürlerin arkasında kalır, hiçbirini örtmez.
        static void Hale(MeshWriteData m, ref ushort n, float x, float y, float rx, float ry, Color c, float a, float sert)
        {
            ushort o = n; Kose(m, ref n, x, y, Alfa(c, a)); int h1 = n;
            for (int j = 1; j <= 4; j++) for (int i = 0; i <= IZ_DILIM; i++) { float t = j / 4f, q = i / (float)IZ_DILIM * Mathf.PI * 2; Kose(m, ref n, x + Mathf.Cos(q) * rx * t, y + Mathf.Sin(q) * ry * t, Alfa(c, j == 4 ? 0 : a * Mathf.Exp(-t * t * sert))); }
            for (int i = 0; i < IZ_DILIM; i++) { Ucgen(m, o, h1 + i, h1 + i + 1); for (int j = 0; j < 3; j++) { int k = h1 + j * (IZ_DILIM + 1) + i; Dortgen(m, k, k + IZ_DILIM + 1, k + IZ_DILIM + 2, k + 1, false); } }
        }
        // Gizli UFO (2026-12-25, yasin: "Aşağı çektikçe gizli bir ufodan geldiği gözükse"): ışık onun ortasından çıkar. Dururken üst
        // şeridin arkasında ve kapalı; sayfa çekildikçe önce ışığın camı, sonra karanlıktan gövdesi ve kubbedeki silüet belirir.
        // UFO_*: resimdeki yerler, gövde yarıçapı 1 (tool/gorsel/ufo_uret.py yazdırır). Yükseklik en uzun çekmede kubbe görünsün diye sınırlı.
        const float UFO_YARI = 1.02f, UFO_BOY = .918f, UFO_TEPE = .522f, UFO_ORTA_Y = .2206f, UFO_ORTA_R = .180f;
        Image ufoImg; VisualElement isikKat; float ufR, ufY, ufPay, ufEn;   // yarıçap, gövde ortası, ışık yuvasının şeridin üstünde kalan payı
        void UfoKur()
        {
            ufEn = 0; ufoImg = new Image { image = K3Gorsel("k3_ufo"), scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; ufoImg.style.position = Position.Absolute; ufoImg.style.display = DisplayStyle.None; afisZemin.Add(ufoImg);
            K3Gorsel("k3_isik"); isikKat = new VisualElement { pickingMode = PickingMode.Ignore }; isikKat.AddToClassList("tam"); isikKat.generateVisualContent += IsikCiz; afisZemin.Add(isikKat);
        }
        void UfoYerlestir(float W, float h)
        {
            float ey = rzUst + Afis.AYAK_CIZGI * h, R = Mathf.Min(210, Mathf.Min(.52f * h, W * .44f)), pay = Mathf.Min(70, .31f * (ey - rzTepe)), Y = rzTepe - pay - UFO_ORTA_Y * R;
            if (Mathf.Abs(R - ufR) + Mathf.Abs(pay - ufPay) + Mathf.Abs(Y - ufY) + Mathf.Abs(W - ufEn) < .5f) return; ufR = R; ufPay = pay; ufY = Y; ufEn = W; if (ufoImg == null) return;
            ufoImg.style.left = W / 2 - UFO_YARI * ufR; ufoImg.style.top = ufY - UFO_TEPE * ufR; ufoImg.style.width = 2 * UFO_YARI * ufR; ufoImg.style.height = UFO_BOY * ufR; isikKat.MarkDirtyRepaint(); UfoGoster(ayKay);
        }
        void UfoGoster(float y)
        {
            if (ufoImg == null) return; bool ac = y > ufPay * .5f && ufoImg.image != null; var d = ac ? DisplayStyle.Flex : DisplayStyle.None; if (ufoImg.style.display.value != d) ufoImg.style.display = d;
            if (ac) ufoImg.style.opacity = .12f + .88f * Mathf.SmoothStep(0, 1, Mathf.Clamp01((y - ufPay * .8f) / (.62f * ufR + ufPay * .2f)));
        }
        void IsikCiz(MeshGenerationContext ctx)
        {
            float W = ctx.visualElement.contentRect.width, h = rzOlcek; var dk = K3Gorsel("k3_isik"); if (W <= 1 || h <= 1 || float.IsNaN(W) || dk == null || TaniIsikKapali) return;
            // hüzme ve pusu tek dörtgen (dokuda pay var, kenarları görünmez); altı platformun ön yayına kadar iner
            float cx = W / 2, ey = rzUst + Afis.AYAK_CIZGI * h, yo = ufY + UFO_ORTA_Y * ufR, yari = Mathf.Max(ufR * 1.28f, .62f * h), alt = ey + .13f * (ey - yo); var m = ctx.Allocate(6 + 2 * HZ_SATIR, 6 + HZ_SATIR * 6, dk); var uv = m.uvRegion; ushort n = 0;
            for (int j = 0; j <= HZ_SATIR; j++) { float v = j / (float)HZ_SATIR, y = Mathf.Lerp(yo, alt, v); var c = Color.Lerp(ISIK_SICAK, ISIK_ORTA, Mathf.SmoothStep(0, 1, v / .55f)); KoseD(m, ref n, uv, cx - yari, y, 1, 1 + v * 418, c); KoseD(m, ref n, uv, cx + yari, y, 419, 1 + v * 418, c); }
            for (int j = 0; j < HZ_SATIR; j++) Dortgen(m, j * 2, j * 2 + 1, j * 2 + 3, j * 2 + 2, false);
            float r = UFO_ORTA_R * ufR * 1.62f, ry = r * .30f; int k = n;   // cam: gövde henüz karanlıktayken de parlar
            var cam = Color.Lerp(ISIK_SICAK, Color.white, .5f); KoseD(m, ref n, uv, cx - r, yo - ry, 430, 0, cam); KoseD(m, ref n, uv, cx + r, yo - ry, 510, 0, cam); KoseD(m, ref n, uv, cx + r, yo + ry, 510, 40, cam); KoseD(m, ref n, uv, cx - r, yo + ry, 430, 40, cam); Dortgen(m, k, k + 1, k + 2, k + 3, false);
        }
        const int HZ_SATIR = 6; const float DOKU_W = 510, DOKU_H = 420;
        static void KoseD(MeshWriteData m, ref ushort n, Rect uv, float x, float y, float px, float py, Color c) { m.SetNextVertex(new Vertex { position = new Vector3(x, y, Vertex.nearZ), tint = c, uv = new Vector2(uv.x + uv.width * px / DOKU_W, uv.y + uv.height * (1 - py / DOKU_H)) }); n++; }
        public static bool TaniIsikKapali;   // ekran turu: ışığın payı için kapatılır
        float rzTepe;   // üst şeridin alt kenarı: paneller oradan başlar
        static Color Alfa(Color c, float a) { c.a = a; return c; }
        static void Kose(MeshWriteData m, ref ushort n, float x, float y, Color c) { m.SetNextVertex(new Vertex { position = new Vector3(x, y, Vertex.nearZ), tint = c }); n++; }
        static void Ucgen(MeshWriteData m, int a, int b, int c) { m.SetNextIndex((ushort)a); m.SetNextIndex((ushort)b); m.SetNextIndex((ushort)c); }
        static void Dortgen(MeshWriteData m, int a, int b, int c, int d, bool ters) { if (ters) { Ucgen(m, a, c, b); Ucgen(m, a, d, c); } else { Ucgen(m, a, b, c); Ucgen(m, a, c, d); } }
    }
}
