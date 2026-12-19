using System.Collections.Generic;
// Ortak yardımcılar: koordinat çevirisi, malzeme, prosedürel doku ve mesh.
// Neden kodla: demo sahnesi tek satır sahne dosyası olmadan, her Unity sürümünde aynı kurulsun;
// sanatçı varlıkları geldikçe bu fabrikalar yerini prefab'lara bırakır.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class Kit
    {
        // Oyun koordinatı (x eni, y boyu, z yükseklik) → Unity dünyası. Ben -Z tarafındayım, file Z=0.
        public static Vector3 W(float x, float y, float z) { return new Vector3(x - Court.MID, z, Court.NET - y); }
        public static Vector2 FromWorld(Vector3 p) { return new Vector2(p.x + Court.MID, Court.NET - p.z); }

        static Shader std, spr;
        // 2026-11-11 inceleme (fikir 23:05 #1): figür kurulurken yaratılan malzemeler bu listeye de yazılır ki figür silinince
        // onlar da silinsin (PlayerView.Sil). Eskiden Dolap'ta her deneme kartı figürü yeniden kuruyor, ~20 malzeme maç
        // perdesindeki UnloadUnusedAssets'e kadar bellekte kalıyordu. Liste yalnız PlayerView.Build süresince doludur.
        public static System.Collections.Generic.List<Material> Topla;
        // Statik önbelleğe giren malzeme (PlayerView dokuM/sacM, Aksesuar hazır ağları) burada işaretlenir; Topla'ya düşmüş olsa da
        // PlayerView.Sil onu silmez (başka figür kullanıyor olabilir; LRU'dan düşse bile). Yeni statik malzeme önbelleği = Paylas.
        public static readonly System.Collections.Generic.HashSet<Material> Paylasilan = new System.Collections.Generic.HashSet<Material>();
        public static void Paylas(Material m) { if (m != null) Paylasilan.Add(m); }
        public static Material Lit(Color c, float smooth = .25f)
        {
            if (std == null) std = Shader.Find("Standard");
            var m = new Material(std); m.color = c; m.SetFloat("_Glossiness", smooth); if (Topla != null) Topla.Add(m); return m;
        }
        public static Material LitTex(Color c, Texture t, float smooth = .25f) { var m = Lit(c, smooth); m.mainTexture = t; return m; }
        // Standard: teğet uzayı normal haritası (doku içe aktarımda "Normal map" türünde olmalı: KarakterImport) ve
        // metal/parlaklık haritası (R metal, A smoothness). Anahtar kelimeyi açmadan doku atamak hiçbir şey çizmez.
        public static void Bump(Material m, Texture n, float scale = 1f)
        {
            if (n == null) return; m.SetTexture("_BumpMap", n); m.SetFloat("_BumpScale", scale); m.EnableKeyword("_NORMALMAP");
        }
        public static void Gloss(Material m, Texture mg, float scale = 1f)
        {
            if (mg == null) return; m.SetTexture("_MetallicGlossMap", mg); m.SetFloat("_GlossMapScale", scale); m.EnableKeyword("_METALLICGLOSSMAP");
        }
        // Spor parkesi (okul sahası; 2026-12-18 yenilendi, yasin: "parkeli sahamızı da yenileyelim onun görüntüsünü beğenmiyorum").
        // Eski doku 64 px'te 8 kalın tahtaydı (kortta 76 cm'lik şeritler, koyu derz): kamera boyuna baktığı için kort kalın dikey
        // çizgilere bölünüyordu. Yeni doku gerçek salon parkesi: 256 × 512 px'te 8 lamel (her biri 32 px = 7 cm; bir tekrar
        // 0,56 × 1,12 m, CourtView.PARKE_EN/BOY), her lamelde iki şaşırtmalı tahta eki, tahta başına ±%4 ton ve hafif sıcak/soğuk
        // kayma, lamel boyunca damar (iki yavaş dalga + ince kumlanma), çok sönük derz (%10) ve ek (%14). Mipmap + trilinear +
        // 8× anizotropi: yatık bakışta desen titremez (2026-10-27 performans turu 2 notu). Taban rengi tahtanın ortalamasıdır.
        public static Texture2D ParkeTex(Color baseC)
        {
            const int W = 256, H = 512, LW = 32, N = W / LW; var t = new Texture2D(W, H, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat; t.filterMode = FilterMode.Trilinear; t.anisoLevel = 8;
            var px = new Color32[W * H]; var rnd = new System.Random(18);
            var ek = new int[N, 2]; var ton = new float[N, 2]; var sic = new float[N, 2]; var faz = new float[N];
            for (int i = 0; i < N; i++)
            {
                int e0 = rnd.Next(H); ek[i, 0] = e0; ek[i, 1] = (e0 + H / 2 + rnd.Next(-90, 90) + H) % H; faz[i] = (float)rnd.NextDouble() * 6.28f;
                for (int j = 0; j < 2; j++) { ton[i, j] = .96f + (float)rnd.NextDouble() * .08f; sic[i, j] = ((float)rnd.NextDouble() - .5f) * .05f; }
            }
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                {
                    int l = x / LW, xl = x % LW; int a = ek[l, 0], b = ek[l, 1];
                    // hangi tahta: ekler arasında döngüsel (0 = a..b, 1 = b..a)
                    bool ilk = a < b ? (y >= a && y < b) : (y >= a || y < b); int tb = ilk ? 0 : 1;
                    float k = ton[l, tb], s = sic[l, tb];
                    float d = .035f * Mathf.Sin(xl * .42f + 2.4f * Mathf.Sin(y * .021f + faz[l]) + faz[l]) + .015f * Mathf.Sin(xl * 1.9f + y * .006f + faz[l] * 2);
                    float kum = ((float)rnd.NextDouble() - .5f) * .03f; k *= 1 + d + kum;
                    if (xl == 0) k *= .9f; else if (xl == 1) k *= .97f;              // lamel derzi
                    if (y == a || y == b) k *= .86f; else if (y == (a + 1) % H || y == (b + 1) % H) k *= .96f;   // tahta eki
                    px[y * W + x] = new Color(Mathf.Clamp01(baseC.r * k * (1 + s)), Mathf.Clamp01(baseC.g * k), Mathf.Clamp01(baseC.b * k * (1 - s * 1.5f)), 1);
                }
            t.SetPixels32(px); t.Apply(true, true); return t;
        }
        // Asfalt (sokak kortu, 2026-12-18): 128 px'lik tekrar (1,6 m), iki katlı değer gürültüsü (±%5) ve agrega taneleri (%5'i
        // açık, %4'ü koyu nokta). Desen ufak ve sönük: kortta yön vermez, çizgiler okunur.
        public static Texture2D AsfaltTex(Color baseC)
        {
            const int N = 128; var t = new Texture2D(N, N, TextureFormat.RGBA32, true); t.wrapMode = TextureWrapMode.Repeat; t.filterMode = FilterMode.Trilinear; t.anisoLevel = 8;
            var rnd = new System.Random(41); var g = new float[16 * 16]; for (int i = 0; i < g.Length; i++) g[i] = (float)rnd.NextDouble();
            System.Func<float, float, float> deger = (u, v) =>
            {
                int x0 = Mathf.FloorToInt(u), y0 = Mathf.FloorToInt(v); float fx = u - x0, fy = v - y0; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
                System.Func<int, int, float> G = (i, j) => g[((j % 16 + 16) % 16) * 16 + ((i % 16 + 16) % 16)];
                return Mathf.Lerp(Mathf.Lerp(G(x0, y0), G(x0 + 1, y0), fx), Mathf.Lerp(G(x0, y0 + 1), G(x0 + 1, y0 + 1), fx), fy);
            };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
                {
                    float k = 1 + (deger(x / 16f, y / 16f) - .5f) * .07f + (deger(x / 4f + 3, y / 4f + 7) - .5f) * .04f; double r = rnd.NextDouble();
                    if (r < .05) k *= 1.16f; else if (r < .09) k *= .84f;
                    px[y * N + x] = new Color(Mathf.Clamp01(baseC.r * k), Mathf.Clamp01(baseC.g * k), Mathf.Clamp01(baseC.b * k), 1);
                }
            t.SetPixels32(px); t.Apply(true, true); return t;
        }
        // Tuğla duvar (sokak kortunun arkası): 128 × 64 px'te 25 × 12,5 cm'lik tuğla sıraları (16 × 8 px; tekrar 2 × 1 m), yarım şaşırtma,
        // tuğla başına ton farkı, koyu derz. Işıksız malzemede (Clear) çarpan renkle karartılır.
        public static Texture2D TuglaTex()
        {
            const int W = 128, H = 64; var t = new Texture2D(W, H, TextureFormat.RGBA32, true); t.wrapMode = TextureWrapMode.Repeat; t.filterMode = FilterMode.Trilinear; t.anisoLevel = 4;
            var rnd = new System.Random(9); var ton = new float[8 * 9]; for (int i = 0; i < ton.Length; i++) ton[i] = .8f + (float)rnd.NextDouble() * .35f;
            var px = new Color32[W * H]; Color tug = new Color(.55f, .27f, .2f), derz = new Color(.33f, .3f, .28f);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                {
                    int sira = y / 8, kx = (x + (sira % 2) * 8) % W, bi = kx / 16; bool dz = y % 8 == 0 || kx % 16 == 0;
                    float k = ton[(sira * 9 + bi) % ton.Length] * (1 + ((float)rnd.NextDouble() - .5f) * .08f);
                    px[y * W + x] = dz ? derz : new Color(tug.r * k, tug.g * k, tug.b * k, 1);
                }
            t.SetPixels32(px); t.Apply(true, true); return t;
        }

        // Saydam, iki yüzlü, köşe rengi çarpan (file, iz, gölge): Sprites/Default her yapıda bulunur.
        public static Material Clear(Color c, Texture tex = null)
        {
            if (spr == null) spr = Shader.Find("Sprites/Default");
            var m = new Material(spr); m.color = c; if (tex != null) m.mainTexture = tex; return m;
        }

        public static Texture2D RadialTex(int n = 64)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false); t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float dx = (x + .5f) / n * 2 - 1, dy = (y + .5f) / n * 2 - 1, r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1 - r); a = a * a * (3 - 2 * a);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px); t.Apply(); return t;
        }

        // File gözü: 1 px çizgili kare desen; mesh UV'si 4 cm'de bir tekrarlar.
        public static Texture2D NetTex()
        {
            const int n = 16; var t = new Texture2D(n, n, TextureFormat.RGBA32, true); t.wrapMode = TextureWrapMode.Repeat; t.filterMode = FilterMode.Trilinear; t.anisoLevel = 4;
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    bool line = x == 0 || y == 0 || x == n - 1 || y == n - 1;
                    px[y * n + x] = line ? new Color32(255, 255, 255, 200) : new Color32(255, 255, 255, 0);
                }
            t.SetPixels32(px); t.Apply(true); return t;
        }

        public static GameObject Prim(PrimitiveType t, string name, Transform parent, Vector3 pos, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(t); g.name = name; g.transform.SetParent(parent, false);
            g.transform.localPosition = pos; g.transform.localScale = scale;
            var col = g.GetComponent<Collider>(); if (col != null) Object.Destroy(col);
            g.GetComponent<Renderer>().sharedMaterial = m; return g;
        }

        public static GameObject MeshObj(string name, Transform parent, Mesh mesh, Material m, bool shadows = false)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false);
            g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m;
            r.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return g;
        }

        // Işıksız düz renk (tüy kenarı, iplik bağı çizgileri): Unlit/Color derinlik yazar, ışıktan etkilenmez.
        static Shader unl, add;
        public static Material Unlit(Color c) { if (unl == null) unl = Shader.Find("Unlit/Color"); var m = new Material(unl ?? spr ?? Shader.Find("Sprites/Default")); m.color = c; return m; }
        // Eklemeli (HTML globalCompositeOperation='lighter'): iz ve hale. Yoksa Sprites/Default'a düşer.
        public static Material Additive(Color c, Texture t = null)
        {
            if (add == null) add = Shader.Find("Legacy Shaders/Particles/Additive");
            if (add == null) return Clear(c, t);
            var m = new Material(add); m.SetColor("_TintColor", c * .5f); if (t != null) m.mainTexture = t; return m;
        }
        // Eklemeli malzemenin rengi ve alfası (2026-12-14): Legacy Particles/Additive rengi _TintColor'dan okur, `m.color` (_Color)
        // yok sayılır. İmza küresi `m.color` yazıyordu: ısıtmadaki .004 alfa da imza rengi de çizime hiç ulaşmıyor, rakip raketinin
        // kafasında tam beyaz bir küre çiziliyordu. Eklemeli bir malzemenin rengi hep buradan yazılır (tool/kordaj_kapi.py denetler).
        public static void AdditiveRenk(Material m, Color c)
        {
            if (m == null) return; if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", c * .5f); else m.color = c;
        }
        public static Color AdditiveRenk(Material m)
        {
            if (m == null) return Color.clear; return m.HasProperty("_TintColor") ? m.GetColor("_TintColor") * 2f : m.color;
        }
        // Kesikli çizgi dokusu (HTML setLineDash): u boyunca dolu/boş; LineRenderer textureMode=Tile ile tekrarlar.
        // LED pano dokusu (2026-11-05): 3×5 nokta yazı tipi, her harf 4 sütun; yanan nokta renkli, sönük nokta zeminden biraz açık
        // (gerçek LED panoda sönük diyot da seçilir). Nokta 2×2 piksel + 1 piksel ara, Point süzgeç: uzaktan bile keskin.
        static readonly Dictionary<char, string> LED_HARF = new Dictionary<char, string> {
            {'A',"010101111101101"},{'B',"110101110101110"},{'D',"110101101101110"},{'E',"111100110100111"},{'H',"101101111101101"},
            {'I',"111010010010111"},{'L',"100100100100111"},{'M',"101111111101101"},{'R',"110101110101101"},{'S',"011100010001110"},
            {'Y',"101101010010010"},{'0',"111101101101111"},{'3',"111001011001111"},{' ',"000000000000000"},
            // 2026-11-11 (Ar-Ge 07:05, 1): 5 Kas yazı tipi yalnız "BIRDIE SMASH" harflerini taşıyordu; 6 Kas canlı panolar "MATCH POINT"ı
            // "MAH I", "RALLY 15"i "RALLY" yazıyordu (bilinmeyen harf sessizce atlanır). Tam Latin alfabe + rakamlar + ! · -.
            {'C',"111100100100111"},{'F',"111100110100100"},{'G',"111100101101111"},{'J',"001001001101111"},{'K',"101101110101101"},
            {'N',"110101101101101"},{'O',"010101101101010"},{'P',"110101110100100"},{'Q',"010101101110011"},{'T',"111010010010010"},
            {'U',"101101101101111"},{'V',"101101101101010"},{'W',"101101111111101"},{'X',"101101010101101"},{'Z',"111001010100111"},
            {'1',"010110010010111"},{'2',"111001111100111"},{'4',"101101111001001"},{'5',"111100111001111"},{'6',"111100111101111"},
            {'7',"111001001010010"},{'8',"111101111101111"},{'9',"111101111001111"},{'!',"010010010000010"},{'·',"000000010000000"},
            {'-',"000000111000000"}};
        // Türkçe büyük harf ASCII karşılığına (ToUpperInvariant sonrası): 3×5 noktada noktalı/kuyruklu harf okunmaz.
        static char LedKarakter(char c)
        {
            c = char.ToUpperInvariant(c);
            switch (c) { case 'Ş': return 'S'; case 'İ': case 'I': return 'I'; case 'Ü': return 'U'; case 'Ö': return 'O'; case 'Ç': return 'C'; case 'Ğ': return 'G'; default: return c; }
        }
        // sut: sütun sayısı (2026-12-19 A-pano: nokta kare kalsın diye yüzün en/boy oranına göre; varsayılan 50)
        public static Texture2D LedTex(string yazi, Color on, Color bg, int sut = 50)
        {
            int SUT = Mathf.Max(8, sut); const int SAT = 9, P = 3; var t = new Texture2D(SUT * P, SAT * P, TextureFormat.RGBA32, false); t.filterMode = FilterMode.Point; t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[t.width * t.height]; Color32 zemin = bg * .6f + Color.black * .4f; for (int i = 0; i < px.Length; i++) px[i] = zemin;   // Color32: doku başına ~65 KB yerine ~16 KB geçici dizi (performans incelemesi 2026-11-05)
            var lit = new bool[SUT, SAT]; int gen = yazi.Length * 4 - 1, x0 = Mathf.Max(0, (SUT - gen) / 2);
            for (int c = 0; c < yazi.Length; c++) { string g; if (!LED_HARF.TryGetValue(LedKarakter(yazi[c]), out g)) {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    Debug.LogWarning("LED glifi yok: '" + yazi[c] + "' (" + yazi + ")");   // sessiz atlama yarım kelimeyi 6 gün sakladı
#endif
                    continue; }
                for (int r = 0; r < 5; r++) for (int q = 0; q < 3; q++) if (g[r * 3 + q] == '1') { int xx = x0 + c * 4 + q; if (xx < SUT) lit[xx, 2 + r] = true; } }
            Color32 sonuk = Color.Lerp(bg, on, .12f), yan = on;
            for (int a = 0; a < SUT; a++) for (int b = 0; b < SAT; b++) { Color32 c = lit[a, b] ? yan : sonuk; int yy = (SAT - 1 - b) * P;
                for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) px[(yy + j) * t.width + a * P + i] = c; }
            t.SetPixels32(px); t.Apply(); return t;
        }
        // Seyirci pankartı (2026-12-19): bez zemin üstüne fırçayla boyanmış kalın harfler. LED ile aynı 3×5 glif; her glif noktası dolu
        // kare (nokta matrisi değil), harf başına ±1 px titreme (elle boyanmış), kenarda koyu şerit. Mipmap'li: uzaktan titremez.
        public static Texture2D PankartTex(string yazi, Color harf, Color bez, int tohum)
        {
            const int P = 6, KEN = 5; int gen = Mathf.Max(1, yazi.Length * 4 - 1), W = gen * P + 2 * KEN + 8, H = 5 * P + 2 * KEN + 6;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, true); t.filterMode = FilterMode.Trilinear; t.wrapMode = TextureWrapMode.Clamp; t.anisoLevel = 2;
            var px = new Color32[W * H]; var rnd = new System.Random(tohum); Color32 kenar = bez * .72f;
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                { float k = .96f + (float)rnd.NextDouble() * .06f; bool kn = y < 2 || y >= H - 2 || x < 2 || x >= W - 2; Color b = (kn ? (Color)kenar : bez) * k; b.a = 1; px[y * W + x] = b; }
            int x0 = KEN + 4, y0 = KEN + 3;
            for (int c = 0; c < yazi.Length; c++)
            {
                string g; if (!LED_HARF.TryGetValue(LedKarakter(yazi[c]), out g)) continue; int jx = rnd.Next(-1, 2), jy = rnd.Next(-1, 2);
                for (int r = 0; r < 5; r++) for (int q = 0; q < 3; q++) if (g[r * 3 + q] == '1')
                            for (int i = -1; i <= P; i++) for (int j = -1; j <= P; j++)
                                {
                                    int xx = x0 + (c * 4 + q) * P + i + jx, yy = y0 + (4 - r) * P + j + jy; if (xx < 0 || yy < 0 || xx >= W || yy >= H) continue;
                                    bool ic = i >= 0 && i < P && j >= 0 && j < P; if (!ic && rnd.NextDouble() < .5) continue;   // fırça kenarı
                                    px[yy * W + xx] = harf;
                                }
            }
            t.SetPixels32(px); t.Apply(true, true); return t;
        }
        public static Texture2D DashTex(int on = 3, int off = 4)
        {
            int n = on + off; var t = new Texture2D(n * 4, 1, TextureFormat.RGBA32, false); t.wrapMode = TextureWrapMode.Repeat; t.filterMode = FilterMode.Point;
            for (int i = 0; i < n * 4; i++) t.SetPixel(i, 0, i / 4 < on ? Color.white : new Color(1, 1, 1, 0)); t.Apply(); return t;
        }
        // Çember dokusu (IMGUI hale ve halkaları için): kalınlık ölçeğe göre piksel.
        public static Texture2D RingTex(int n, float kalin)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false); t.wrapMode = TextureWrapMode.Clamp; var px = new Color32[n * n]; float R = n / 2f - 1;
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                { float r = Mathf.Sqrt((x + .5f - n / 2f) * (x + .5f - n / 2f) + (y + .5f - n / 2f) * (y + .5f - n / 2f)); float a = Mathf.Clamp01(kalin / 2 - Mathf.Abs(r - (R - kalin / 2)) + .5f); px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255)); }
            t.SetPixels32(px); t.Apply(); return t;
        }
        // Kesik halka (2026-10-29, Ar-Ge 1): uzanma halesi yalnız turuncu rengiyle "düz halka"dan ayrılıyordu; renk körü oyuncu için
        // biçim de ayrışır (HIG: yalnız renkle anlam yok). parca = kesik sayısı; her parçanın %60'ı dolu, köşeler yumuşak.
        public static Texture2D RingKesikTex(int n, float kalin, int parca)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false); t.wrapMode = TextureWrapMode.Clamp; var px = new Color32[n * n]; float R = n / 2f - 1, yay = n * Mathf.PI / parca;
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float dx = x + .5f - n / 2f, dy = y + .5f - n / 2f, r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Clamp01(kalin / 2 - Mathf.Abs(r - (R - kalin / 2)) + .5f);
                    float f = Mathf.Repeat((Mathf.Atan2(dy, dx) + Mathf.PI) / (2 * Mathf.PI) * parca, 1), kenar = Mathf.Min(f, .6f - f) * yay;   // parça kenarına uzaklık (px)
                    a *= Mathf.Clamp01(kenar + .5f); px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px); t.Apply(); return t;
        }
        // flat: yere yatık (iniş halkası, yer çizgisi); değilse kameraya dönük (iz, yükseklik çizgisi).
        public static LineRenderer Line(string name, Transform parent, Material m, bool loop = false, bool flat = false)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false); var l = g.AddComponent<LineRenderer>(); l.sharedMaterial = m; l.loop = loop; l.useWorldSpace = true;
            l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.receiveShadows = false; l.numCapVertices = 0;
            if (flat) { g.transform.rotation = Quaternion.Euler(90, 0, 0); l.alignment = LineAlignment.TransformZ; } else l.alignment = LineAlignment.View;
            return l;
        }
        public static void Ellipse(LineRenderer l, Vector3 c, float rx, float rz, int n = 48)
        {
            l.positionCount = n; for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n; l.SetPosition(i, c + new Vector3(Mathf.Cos(a) * rx, 0, Mathf.Sin(a) * rz)); }
        }

        // D1 (2026-10-31): HUD her OnGUI'de (kare başına birkaç kez) aynı sabit dizileri ayrıştırıyordu. Sonuç dize başına önbellekte;
        // dizeler kaynakta sabit (palet), sözlük küçük kalır. Yalnız ana iş parçacığından çağrılır.
        static readonly System.Collections.Generic.Dictionary<string, Color> hexOnbellek = new System.Collections.Generic.Dictionary<string, Color>();
        public static Color Hex(string h)
        {
            Color c; if (h == null) return Color.magenta; if (hexOnbellek.TryGetValue(h, out c)) return c;
            if (!ColorUtility.TryParseHtmlString(h, out c)) c = Color.magenta; if (hexOnbellek.Count < 512) hexOnbellek[h] = c; return c;
        }
    }
}
