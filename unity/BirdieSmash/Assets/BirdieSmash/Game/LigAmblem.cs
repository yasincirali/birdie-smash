// Lig amblemleri (2026-12-19, gelişim belgesi madde 8 "altı lig için ayrı amblem"): altı ligin hepsinde aynı kupa simgesi vardı
// (ArkadasUgs lig kartı). Her lig kendi amblemini taşır; aynı amblem lig kartında, sıralama satırında, dereceli maç sonunda
// (Game/HudDerece.cs) ve Profil'deki kalıcı sezon rozetlerinde görünür.
// Biçim: koddan çizilen kalkan (Ikonlar gibi açılışta değil, ilk istendiğinde; 6 × 128² RGBA ≈ 400 KB). Neden resim dosyası
// değil: renkler tasarım dilinin rol renkleri, şekil oyunun kendi dili (tüy top) ve uygulama boyutu büyümez.
//   · Hepsi aynı aile: mürekkep konturlu kalkan (tasarım dili §8.2.3 kontur), metal kenar, koyu yüz, ortada beyaz tüy top.
//   · Lig yükseldikçe süs artar (renk tek başına anlam taşımasın, §8.2.5): Bronz düz kalkan, Gümüş bir şerit, Altın iki şerit,
//     Platin yanlarda kanat, Elmas kanat + tepede taş, Şampiyon kanat + taç. Renk körü oyuncu ligi şekilden de okur.
//   · Renkler: bronz/gümüş/altın metal tonları, Platin turkuaz, Elmas gök (--sky ailesi), Şampiyon orkide yüz + altın taç
//     (orkide "rakip" rengi ama yüzde koyu tonuyla; sarı --sun hiç yok: sarı yalnız eylem, §8.2.6).
using UnityEngine;

namespace BirdieSmash.Game
{
    public static class LigAmblem
    {
        static readonly Texture2D[] doku = new Texture2D[6];
        static readonly string[] KENAR = { "#D9A066", "#DDE6F2", "#F9D272", "#9FEAE0", "#A9D6FF", "#F9D272" };
        static readonly string[] YUZ = { "#7A4A22", "#66728E", "#A8781F", "#23746F", "#2F5FC0", "#7A3AA6" };
        static readonly Color MUREKKEP = new Color(.106f, .137f, .251f, 1);   // #1B2340
        public static Color Renk(int lig) { return Kit.Hex(KENAR[Mathf.Clamp(lig, 0, 5)]); }

        public static Texture2D Doku(int lig)
        {
            lig = Mathf.Clamp(lig, 0, 5); if (doku[lig] != null) return doku[lig];
            const int n = 128, ss = 3; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "lig_amblem_" + lig };
            var px = new Color32[n * n]; Color kenar = Kit.Hex(KENAR[lig]), yuz = Kit.Hex(YUZ[lig]);
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float r = 0, g = 0, b = 0, a = 0;
                    for (int sy = 0; sy < ss; sy++) for (int sx = 0; sx < ss; sx++)
                        {
                            float fx = (x + (sx + .5f) / ss) / n * 2 - 1, fy = (y + (sy + .5f) / ss) / n * 2 - 1;
                            var c = Ornek(lig, fx, fy, kenar, yuz); r += c.r * c.a; g += c.g * c.a; b += c.b * c.a; a += c.a;
                        }
                    float k = ss * ss; Color o = a > 0 ? new Color(r / a, g / a, b / a, a / k) : new Color(0, 0, 0, 0);
                    px[y * n + x] = o;
                }
            t.SetPixels32(px); t.Apply(false, true); doku[lig] = t; return t;
        }

        // 2026-12-27 Çevrimiçi "Salon": Blender'da çizilmiş 3B arma (k3_lig_*, 252²; aynı aile ve aynı süs sırası: düz kalkan → şerit → kanat → taş → taç).
        // lig −1: yerleşme maçları (ligi henüz belli değil). Dosya yoksa koddan çizilen amblem.
        static readonly Texture2D[] buyuk = new Texture2D[7];
        public static Texture2D Buyuk(int lig)
        {
            lig = Mathf.Clamp(lig, -1, 5); if (buyuk[lig + 1] == null) buyuk[lig + 1] = Resources.Load<Texture2D>("ui/k3_lig_" + (lig < 0 ? "y" : lig.ToString()));
            return buyuk[lig + 1] != null ? buyuk[lig + 1] : Doku(Mathf.Max(0, lig));
        }

        // Kalkan: üst düz (yuvarlak köşe), yanlar ortadan sonra kavisle sivri alta iner. k: ölçek (1 dış kontur).
        static bool Kalkan(float x, float y, float k)
        {
            x /= k; y = (y + .06f) / k;   // ağırlık merkezi biraz yukarı: taç/taş için üstte yer
            const float ust = .66f, alt = -.86f, yari = .6f, kirilma = .04f;
            if (y > ust || y < alt) return false;
            float hw = y >= kirilma ? yari : yari * Mathf.Sqrt(Mathf.Clamp01(1 - Mathf.Pow((kirilma - y) / (kirilma - alt), 2)));
            if (Mathf.Abs(x) > hw) return false;
            float kr = .14f; if (y > ust - kr && Mathf.Abs(x) > yari - kr) { float dx = Mathf.Abs(x) - (yari - kr), dy = y - (ust - kr); return dx * dx + dy * dy <= kr * kr; }
            return true;
        }
        // Tüy top: mantar (daire) altta, etek (yamuk) yukarı açılır; etekte iki koyu tüy çizgisi.
        static int Tuy(float x, float y)
        {
            float cx = 0, cy = -.32f;
            float d = (x - cx) * (x - cx) + (y - cy) * (y - cy); if (d < .13f * .13f) return 1;
            if (y > -.26f && y < .34f) { float u = (y + .26f) / .6f, hw = .07f + .2f * u; if (Mathf.Abs(x) < hw) { if (Mathf.Abs(Mathf.Abs(x) - hw * .45f) < .022f && u > .12f) return 2; return 1; } }
            return 0;
        }
        static bool Serit(float x, float y, float yc) { return Mathf.Abs(y - yc + Mathf.Abs(x) * .35f) < .045f; }   // aşağı bakan ok biçimli şerit (chevron)
        static bool Kanat(float x, float y)
        {   // kalkanın iki yanında üç tüylü kanat
            float ax = Mathf.Abs(x); if (ax < .5f || ax > .97f) return false;
            for (int i = 0; i < 3; i++) { float yc = .22f - i * .2f, uz = .97f - i * .1f; if (ax <= uz && Mathf.Abs(y - (yc - (ax - .5f) * .55f)) < .075f) return true; }
            return false;
        }
        static bool Tas(float x, float y) { float cy = .8f; return Mathf.Abs(x) / .17f + Mathf.Abs(y - cy) / .16f <= 1; }
        static bool Tac(float x, float y)
        {
            if (y < .62f || y > .98f || Mathf.Abs(x) > .42f) return false;
            if (y < .74f) return true;   // taç bandı
            float u = (x + .42f) / .84f * 4; float tepe = .74f + .24f * (1 - Mathf.Abs((u - Mathf.Floor(u)) * 2 - 1));   // dört diş
            return y <= tepe;
        }
        static Color Ornek(int lig, float x, float y, Color kenar, Color yuz)
        {
            const float K = .07f;   // mürekkep kontur kalınlığı (ölçek farkı)
            bool kanat = lig >= 3, tas = lig == 4, tac = lig == 5;
            // arka plan süsleri (kanat, taç, taş) kalkanın arkasında, kendi konturlarıyla
            Color c = new Color(0, 0, 0, 0);
            if (kanat) c = Konturlu(x, y, Kanat, kenar, .03f);
            if (tac) { var tc = Konturlu(x, y, Tac, Kit.Hex("#F9D272"), .03f); if (tc.a > 0) c = tc; }
            if (tas) { var ts = Konturlu(x, y, Tas, Kit.Hex("#E6F4FF"), .03f); if (ts.a > 0) c = ts; }
            if (Kalkan(x, y, 1)) c = MUREKKEP;
            if (Kalkan(x, y, 1 - K)) c = kenar;
            if (Kalkan(x, y, 1 - K * 2.4f)) c = yuz;
            if (Kalkan(x, y, 1 - K * 2.4f))
            {
                if (lig >= 1 && Serit(x, y, -.5f)) c = Color.Lerp(kenar, yuz, .15f);
                if (lig >= 2 && Serit(x, y, -.64f)) c = Color.Lerp(kenar, yuz, .15f);
                int tp = Tuy(x, y + .1f); if (tp == 1) c = Color.white; else if (tp == 2) c = Color.Lerp(yuz, Color.white, .35f);
                // üstten ışık (tasarım dili §10.3 "ışık hep yukarıdan"): yüzün üst üçte biri hafif açık
                if (tp == 0 && y > .3f) c = Color.Lerp(c, Color.white, .08f);
            }
            return c;
        }
        static Color Konturlu(float x, float y, System.Func<float, float, bool> f, Color ic, float k)
        {
            if (f(x, y)) return ic;
            if (f(x + k, y) || f(x - k, y) || f(x, y + k) || f(x, y - k)) return MUREKKEP;
            return new Color(0, 0, 0, 0);
        }
    }
}
