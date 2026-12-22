// Kortun yakın ucu (2026-12-22, yasin: "Sayı tekrar kesitleri de cool açı ve görselde olmalı gerçekçi açılarda olmalı", "Maç sonu
// sevince de böyle bir sahne"). Oyun kamerası hep yakın dipten baktığı için kortun yalnız uzak ucu kurulu: yakın dipte tribün, pano ve
// duvar yok, yan tribünler ağdan 2,6 m sonra bitiyor. Yayın açıları (filenin yanından ya da oyuncunun önünden) o boşluğu gösterirdi.
// Bu grup boşluğu doldurur; oyun sırasında KAPALIDIR (çizim, seyirci hareketi yok), yalnız tekrar ve maç sonu çekimlerinde açılır.
//  - Uzak uç kort ortasına göre 180° dönmüş kopyasıyla kapanır: aynı A-panolar, aynı iki basamak, aynı duvar.
//  - Basamaklar arka panonun 1,4 m gerisinde başlar (TekrarKurgu.KORIDOR): gerçek salondaki kameraman koridoru; Dip ve Vinç
//    kameraları orada durur, tribünün içine girmez.
//  - İkinci kat kalabalığı kısa mesafeden bakılınca kare kare noktaya dönüyordu: üstüne alan derinliği gibi yumuşak bir doku gelir.
//  - Kulüp salonunda yanlar komşu kort, sokakta tuğla: orada yan pano/LED yok (uzak uçtaki kuralla aynı).
// Maliyet: ~65 figür (aynı örneklenmiş malzeme), gölge yok, çarpıştırıcı yok; kapalıyken sıfır.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static partial class CourtView
    {
        static GameObject yakinUc; static readonly List<Seyirci> yakinSeyirci = new List<Seyirci>();
        public static bool YakinUcAcik { get { return yakinUc != null && yakinUc.activeSelf; } }
        public static void YakinUc(bool acik) { if (yakinUc != null && yakinUc.activeSelf != acik) yakinUc.SetActive(acik); }

        const float YAKIN_KAY = TekrarKurgu.KORIDOR + .1f, YAKIN_DUVAR = 2.55f, YAN_DUVAR = 11f, YAN_DUVAR_KULUP = 12.9f;
        static void YakinUcKur(Transform k, Saha T, string saha)
        {
            yakinSeyirci.Clear();
            var kok = new GameObject("yakin_uc").transform; kok.SetParent(k, false); yakinUc = kok.gameObject;
            var don = new GameObject("don").transform; don.SetParent(kok, false); don.localRotation = Quaternion.Euler(0, 180, 0);   // dünya kökü kortun ortası: 180° dönüş uzak ucu yakına taşır
            string[] giysi = { "#e85d4f", "#3f7fd8", "#f2c14e", "#f4f1ea", "#2c3e50", "#8e5bd1", "#3fb37f", "#ff8a3c", "#d94f8a", "#5fc4d9" }, ten = { "#f1c9a5", "#d9a57a", "#a8714a", "#6e4a2f", "#f5d6bb" };
            var basamak = new[] { Kit.Lit(Kit.Hex("#1f2e37"), .15f), Kit.Lit(Kit.Hex("#16222a"), .15f) };
            var rnd = new System.Random(19); const float DER = .55f, YUK = .42f;

            // panolar: arka sıra; kenarda eksik üçüncü pano ve 45° köşe
            ArkaPano(don, T);
            if (KenarVar(T))
            {
                float en = PanoEn, c = PANO_KOSE, yB = PANO_Y, xL = -PANO_DIS, xR = Court.CW + PANO_DIS;
                foreach (int yan in new[] { -1, 1 })
                {
                    float x = yan < 0 ? xL : xR; var tex = LedDoku("BIRDIE SMASH", "#c4ed3f", LedSutun(en));
                    var yuz = APano(don, "kenar_led", new Vector2(x, yB + c), new Vector2(x, yB + c + en), KasaMat(), Kit.Clear(Color.white, tex)); Ledler.Add(new Led { m = yuz.material, varsayilan = tex });
                    APano(don, "kenar_led", new Vector2(yan < 0 ? xL + c : xR - c, yB), new Vector2(x, yB + c), KasaMat(), Kit.Clear(Color.white, LedDoku("BIRDIE", "#c4ed3f", LedSutun(c * 1.41421f))));
                }
            }

            // dip tribün
            float X0 = -1.6f, X1 = Court.CW + 1.6f;
            for (int r = 0; r < 2; r++)
            {
                float ya = -1.45f - YAKIN_KAY - r * DER, z = .55f + r * YUK; Basamak(don, Kit.W(Court.MID, ya - DER / 2, z / 2), new Vector3(X1 - X0, z, DER), basamak[r]);
                for (float x = X0 + .3f; x < X1 - .2f; x += .55f) Otur(don, T, rnd, giysi, ten, x, ya - DER * .5f, z, r, 180, Vector3.zero, true);
            }
            // yan tribünlerin devamı (uzak yarının tribünü Court.NET + 2,6'da biter), dip panonun hizasına kadar
            if (!T.komsu)
                foreach (int yan in new[] { -1, 1 }) for (int r = 0; r < 2; r++)
                {
                    float y0 = Court.NET + 2.6f, y1 = Court.L + 1f, z = .55f + r * YUK, xs = (yan < 0 ? -1.3f - r * DER : Court.CW + 1.3f + r * DER) + yan * DER * .5f;
                    Basamak(kok, Kit.W(xs, (y0 + y1) / 2, z / 2), new Vector3(DER, z, y1 - y0), basamak[r]);
                    var kor = Kit.W(-yan * .06f, 0, 0) - Kit.W(0, 0, 0);
                    for (float y = y0 + .3f; y < y1 - .2f; y += .55f) Otur(kok, T, rnd, giysi, ten, xs + yan * .15f, y, z, r, yan < 0 ? 90 : -90, kor, false);
                }

            // duvarlar: yakın dip (uzaktakinin aynısı) ve iki yan
            var geri = new GameObject("dip_duvar").transform; geri.SetParent(don, false); geri.localPosition = Kit.W(0, -YAKIN_DUVAR, 0) - Kit.W(0, 0, 0);
            ArkaPlan(geri, saha);
            bool resim = CevreTur >= 0 && Resources.Load<Texture2D>("ui/mekan_" + (CevreTur + 1)) != null;
            Color ta, tb; if (resim) { ta = Kit.Hex(MEKAN_ZEMIN[Mathf.Min(CevreTur, MEKAN_ZEMIN.Length - 1)][1]); tb = Kit.Hex(MEKAN_DOLGU[Mathf.Min(CevreTur, MEKAN_DOLGU.Length - 1)]) * .32f; tb.a = 1; }
            else { string[] ar; if (!ARKA.TryGetValue(saha, out ar)) ar = ARKA["salon"]; var cr = CevreRenk(saha); if (cr != null) ar = cr; ta = Kit.Hex(ar[0]); tb = Kit.Hex(ar[1]); }
            var dt = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 64; i++) dt.SetPixel(0, i, Color.Lerp(ta, tb, Mathf.SmoothStep(0, 1, i / 63f))); dt.Apply(false, true);
            var dm = Kit.Clear(Color.white, dt); float xd = T.komsu ? YAN_DUVAR_KULUP : YAN_DUVAR, z0 = -(Court.L / 2 + 3.6f + YAKIN_DUVAR), z1 = Court.L / 2 + 3.6f;
            bool kat = !resim && saha != "park" && saha != "sokak" && saha != "kulup"; Material km = kat ? Kit.Clear(Color.white, KalabalikYumusakTex(saha)) : null;
            foreach (int yan in new[] { -1, 1 })
            {
                var y = new GameObject("yan_duvar").transform; y.SetParent(kok, false); y.localPosition = new Vector3(yan * xd, 0, (z0 + z1) / 2); y.localRotation = Quaternion.Euler(0, yan * 90, 0);   // Quad'ın görünen yüzü −z: korta döner
                Kit.Prim(PrimitiveType.Quad, "duvar", y, new Vector3(0, 4.3f, 0), new Vector3(z1 - z0, 9, 1), dm);
                if (kat) Kit.Prim(PrimitiveType.Quad, "ikinci_kat_yumusak", y, new Vector3(0, 3.4f, -.05f), new Vector3((z1 - z0) * .94f, 1.8f, 1), km);
            }
            if (kat)
            {   // uzak ve yakın dipteki ikinci kat: noktalı dokunun önüne yumuşağı (UstSalon: z 2,5–4,3; duvardan 2 cm önde)
                Vector3 b = new Vector3(22 * .92f, 1.8f, 1);
                Kit.Prim(PrimitiveType.Quad, "ikinci_kat_yumusak", kok, Kit.W(Court.MID, -3.6f + .05f + .025f, 3.4f), b, km); Kit.Prim(PrimitiveType.Quad, "ikinci_kat_yumusak", geri, Kit.W(Court.MID, -3.6f + .05f + .025f, 3.4f), b, km);
            }
            kok.gameObject.SetActive(false);
        }
        static void Basamak(Transform p, Vector3 yer, Vector3 boy, Material m)
        {
            var r = Kit.Prim(PrimitiveType.Cube, "yakin_basamak", p, yer, boy, m).GetComponent<Renderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        static void Otur(Transform p, Saha T, System.Random rnd, string[] giysi, string[] ten, float x, float y, float z, int sira, float yon, Vector3 kor, bool dip)
        {
            if (rnd.NextDouble() > T.dol || !SeyirciKit.Hazir) return;   // eski kapsül figür yolunda yakın uç seyircisiz kalır (yalnız basamak ve duvar)
            float s = (float)(rnd.NextDouble() - .5) * .1f; if (dip) x += s; else y += s;
            var sy = new Seyirci { x = x, sira = sira, faz = (float)rnd.NextDouble() * 6.28f, guc = .6f + (float)rnd.NextDouble() * .4f, kor = kor };
            Figur(sy, p, Kit.W(x, y, z), Quaternion.Euler(0, yon, 0), rnd, giysi, ten, rnd.NextDouble() < kb.ayakta); yakinSeyirci.Add(sy);
        }
        // İkinci kat, odak dışı: her kişi yumuşak bir gövde + baş lekesi (keskin piksel yok), yukarı doğru kararır. Aynı koyu zemin.
        static readonly Dictionary<string, Texture2D> yumusakTex = new Dictionary<string, Texture2D>();
        static Texture2D KalabalikYumusakTex(string saha)
        {
            string an = saha == "okul" ? "okul" : ""; Texture2D tex; if (yumusakTex.TryGetValue(an, out tex) && tex != null) return tex;
            const int W = 512, H = 64; Color zemin = saha == "okul" ? new Color(.16f, .12f, .09f) : new Color(.08f, .11f, .15f); var px = new Color[W * H]; for (int i = 0; i < px.Length; i++) px[i] = zemin;
            string[] giysi = { "#e85d4f", "#3f7fd8", "#f2c14e", "#f4f1ea", "#8e5bd1", "#3fb37f", "#ff8a3c", "#5fc4d9" }; var rnd = new System.Random(5);
            System.Action<float, float, float, Color, float> leke = (cx, cy, r, c, g) =>
            {
                for (int y = Mathf.Max(0, (int)(cy - r)); y <= Mathf.Min(H - 1, (int)(cy + r)); y++) for (int x = (int)(cx - r); x <= (int)(cx + r); x++)
                    { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / r; if (d >= 1) continue; int i = y * W + (x + W) % W; px[i] = Color.Lerp(px[i], c, g * (1 - d * d) * (1 - d * d)); }
            };
            for (int sira = 3; sira >= 0; sira--) for (float x = 4; x < W - 3; x += 8.5f)
            {
                if (rnd.NextDouble() > .82) continue; float sol = .62f - sira * .11f, cx = x + (float)rnd.NextDouble() * 3, cy = 8 + sira * 14;
                leke(cx, cy, 6.5f, Color.Lerp(zemin, Kit.Hex(giysi[rnd.Next(giysi.Length)]), sol), .95f); leke(cx, cy + 6.5f, 3.6f, Color.Lerp(zemin, new Color(.85f, .68f, .52f), sol * .85f), .95f);
            }
            tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; tex.SetPixels(px); tex.Apply(false, true); yumusakTex[an] = tex; return tex;
        }
    }
}
