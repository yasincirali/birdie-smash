// Alçak poligon seyirci (2026-12-19, yasin gelişim listesi madde 5: "kapsül-küre figürler yerine alçak poligon, 3-4 pozlu
// (alkış, kollar yukarı, ayağa kalk) seyirci; pankart ve bayrak"). Eski figür bir kapsül gövde + küre baş (+ küre saç) idi: üç
// çizim nesnesi, kol yok, tepki yalnız zıplama. Yeni figür tek ağ: leğen, baldır/bacak, sivrilen gövde, iki parçalı kollar, düşük
// çokgenli baş ve saç kepi (~230 üçgen). Ağlar açılışta koddan bir kez üretilir (varlık dosyası yok, uygulama boyutu aynı) ve bütün
// tribün paylaşır; figür poz değiştirince yalnız MeshFilter.sharedMesh değişir.
// Pozlar (origin oturakta: basamak üst yüzü, figürün ortası; ayakta pozda ayak tabanı):
//   Otur (eller dizde) · AlkisA / AlkisB (alkış, iki kare) · OturYukari (oturarak kollar yukarı) · Bayrak (sağ kol yukarıda bayrak
//   sapı) · Ayakta (ayakta, kollar yanda) · AyaktaYukari (ayağa kalkıp kollar yukarı).
// Renk köşe maskesinde (r ten, g giysi, b saç, a alt giysi), değer Birdie/Seyirci gölgelendiricisinde figür başına örnek özelliği.
// Yön: ağın +Z'si figürün önü (korta bakar), +Y yukarı.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public static class SeyirciKit
    {
        public enum Poz { Otur, AlkisA, AlkisB, OturYukari, Bayrak, Ayakta, AyaktaYukari }
        static Mesh[] agi;
        static Material malzeme;
        public static readonly int ID_GIYSI = Shader.PropertyToID("_Giysi"), ID_TEN = Shader.PropertyToID("_Ten"), ID_SAC = Shader.PropertyToID("_Sac"), ID_ALT = Shader.PropertyToID("_Alt");

        public static Mesh Ag(Poz p) { if (agi == null) Kur(); return agi[(int)p]; }
        public static bool Ayakta(Poz p) { return p == Poz.Ayakta || p == Poz.AyaktaYukari; }

        // Tek malzeme. Önce DemoKurulum'un ürettiği örneklemeli malzeme (örnekleme türevi build'de kalsın), yoksa gölgelendiriciden,
        // o da yoksa Standard (renk figür başına özellik bloğundan okunmaz; o durumda Kit.Lit ile eski yola dönülür: Hazir false).
        public static Material Malzeme
        {
            get
            {
                if (malzeme != null) return malzeme;
                var hazir = Resources.Load<Material>("shader/SeyirciMat");
                if (hazir != null && hazir.shader != null && hazir.shader.isSupported) malzeme = new Material(hazir);
                else { var sh = Resources.Load<Shader>("shader/BirdieSeyirci"); if (sh == null) sh = Shader.Find("Birdie/Seyirci"); if (sh != null && sh.isSupported) malzeme = new Material(sh); }
                if (malzeme != null) { malzeme.enableInstancing = true; Kit.Paylas(malzeme); }
                return malzeme;
            }
        }
        public static bool Hazir { get { return Malzeme != null; } }

        // ---- ağ üretimi ----
        static readonly Color32 TEN = new Color32(255, 0, 0, 0), GIYSI = new Color32(0, 255, 0, 0), SAC = new Color32(0, 0, 255, 0), ALT = new Color32(0, 0, 0, 255);
        class Yapici
        {
            public readonly List<Vector3> v = new List<Vector3>(); public readonly List<Color32> c = new List<Color32>(); public readonly List<int> t = new List<int>();
            public void Tri(Vector3 a, Vector3 b, Vector3 d, Color32 k) { int i = v.Count; v.Add(a); v.Add(b); v.Add(d); c.Add(k); c.Add(k); c.Add(k); t.Add(i); t.Add(i + 1); t.Add(i + 2); }
            public void Dort(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Color32 k) { Tri(a, b, d, k); Tri(a, d, e, k); }
            // 8 köşeli kutu: alt yüz a0..a3, üst yüz b0..b3 aynı sırada. Unity'de ön yüz kameradan saat yönünde görünür; yüzler
            // dışa bakacak sırayla (DortT) dizilir (tool sarım denetimi: 12/12 üçgenin normali dışarı).
            void DortT(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Color32 k) { Dort(a, e, d, b, k); }
            public void Kutu8(Vector3[] a, Vector3[] b, Color32 k)
            {
                DortT(a[0], a[3], a[2], a[1], k);           // alt
                DortT(b[0], b[1], b[2], b[3], k);           // üst
                for (int i = 0; i < 4; i++) { int j = (i + 1) % 4; DortT(a[i], a[j], b[j], b[i], k); }
            }
            // a → b ekseni boyunca en × derinlik kesitli kutu
            public void Kol(Vector3 a, Vector3 b, float en, float der, Color32 k)
            {
                Vector3 d = (b - a).normalized; Vector3 r = Mathf.Abs(Vector3.Dot(d, Vector3.forward)) > .9f ? Vector3.up : Vector3.forward;
                Vector3 s = Vector3.Cross(d, r).normalized * (en * .5f), u = Vector3.Cross(s.normalized, d).normalized * (der * .5f);
                var A = new[] { a - s - u, a + s - u, a + s + u, a - s + u }; var B = new[] { b - s - u, b + s - u, b + s + u, b - s + u };
                Kutu8(A, B, k);
            }
            // y0'dan y1'e sivrilen gövde (alt en/der → üst en/der), z kayması
            public void Govde(float y0, float y1, float en0, float en1, float der0, float der1, float z, Color32 k)
            {
                var A = new[] { new Vector3(-en0 / 2, y0, z - der0 / 2), new Vector3(en0 / 2, y0, z - der0 / 2), new Vector3(en0 / 2, y0, z + der0 / 2), new Vector3(-en0 / 2, y0, z + der0 / 2) };
                var B = new[] { new Vector3(-en1 / 2, y1, z - der1 / 2), new Vector3(en1 / 2, y1, z - der1 / 2), new Vector3(en1 / 2, y1, z + der1 / 2), new Vector3(-en1 / 2, y1, z + der1 / 2) };
                Kutu8(A, B, k);
            }
            // Düşük çokgenli küre (dilim × halka), düz gölgeli. halka0..halka1 arası (saç kepi için üst kısım).
            public void Kure(Vector3 o, float r, Vector3 olcek, int dilim, int halka, int h0, int h1, Color32 k)
            {
                System.Func<int, int, Vector3> P = (i, j) =>
                {
                    float teta = Mathf.PI * j / halka, fi = 2 * Mathf.PI * i / dilim + Mathf.PI / dilim;
                    return o + Vector3.Scale(new Vector3(Mathf.Sin(teta) * Mathf.Cos(fi), Mathf.Cos(teta), Mathf.Sin(teta) * Mathf.Sin(fi)) * r, olcek);
                };
                for (int j = h0; j < h1; j++) for (int i = 0; i < dilim; i++)
                    {
                        Vector3 a = P(i, j), b = P(i + 1, j), d = P(i + 1, j + 1), e = P(i, j + 1);
                        if (j == 0) Tri(a, d, e, k); else if (j == halka - 1) Tri(a, b, e, k); else Dort(a, b, d, e, k);
                    }
            }
            // Yumuşak gölgeli bölgeler (baş, saç): normal merkezden köşeye (r421: düz yüzlü başta göz hizasında parlak bir halka
            // "vizör" gibi okunuyordu). Gövde ve kollar düz yüzlü kalır (alçak poligon çizgisi).
            readonly List<int> yb = new List<int>(), ys = new List<int>(); readonly List<Vector3> yo = new List<Vector3>();
            public void YumusakBas() { yb.Add(v.Count); }
            public void YumusakSon(Vector3 o) { ys.Add(v.Count); yo.Add(o); }
            public Mesh Ag(string ad)
            {
                var m = new Mesh { name = ad }; m.SetVertices(v); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateNormals();
                if (yb.Count > 0)
                {
                    var n = new List<Vector3>(); m.GetNormals(n);
                    for (int k = 0; k < yb.Count; k++) for (int i = yb[k]; i < ys[k]; i++) n[i] = (v[i] - yo[k]).normalized;
                    m.SetNormals(n);
                }
                m.RecalculateBounds(); m.UploadMeshData(true); return m;
            }
        }

        struct Kollar { public Vector3 dirL, elL, dirR, elR; }
        static Kollar K(Vector3 dir, Vector3 el) { return new Kollar { dirL = new Vector3(-dir.x, dir.y, dir.z), elL = new Vector3(-el.x, el.y, el.z), dirR = dir, elR = el }; }

        static void Kur()
        {
            agi = new Mesh[7];
            // Oturan beden: omuz (±.20, .47, −.02). Değerler sağ kol için; sol aynası.
            agi[(int)Poz.Otur] = Oturan("seyirci_otur", K(new Vector3(.215f, .27f, .07f), new Vector3(.12f, .17f, .22f)));
            // alkış: eller göğüs üstünde, ön kollar dike yakın (r414: göğüs hizasındaki eller uzaktan "kollar kavuşturulmuş" okunuyordu)
            agi[(int)Poz.AlkisA] = Oturan("seyirci_alkis_a", K(new Vector3(.25f, .33f, .10f), new Vector3(.16f, .56f, .19f)));
            agi[(int)Poz.AlkisB] = Oturan("seyirci_alkis_b", K(new Vector3(.21f, .34f, .12f), new Vector3(.045f, .57f, .22f)));
            agi[(int)Poz.OturYukari] = Oturan("seyirci_otur_yukari", K(new Vector3(.30f, .69f, .02f), new Vector3(.36f, .92f, .04f)));
            var bk = K(new Vector3(.215f, .27f, .07f), new Vector3(.12f, .17f, .22f)); bk.dirR = new Vector3(.27f, .66f, .05f); bk.elR = new Vector3(.30f, .86f, .07f);
            agi[(int)Poz.Bayrak] = Oturan("seyirci_bayrak", bk);
            agi[(int)Poz.Ayakta] = Ayakta("seyirci_ayakta", K(new Vector3(.235f, .87f, -.01f), new Vector3(.23f, .65f, .05f)));
            agi[(int)Poz.AyaktaYukari] = Ayakta("seyirci_ayakta_yukari", K(new Vector3(.31f, 1.34f, 0f), new Vector3(.38f, 1.58f, .03f)));
        }
        // Bayrak sapının tutulduğu el (Bayrak pozunda sağ el), figürün yerel uzayında
        public static readonly Vector3 BAYRAK_EL = new Vector3(.30f, .86f, .07f);
        // Pankart: OturYukari pozunda iki elin arası
        public static readonly Vector3 PANKART_ORTA = new Vector3(0, .98f, .06f);

        static void Bas(Yapici y, Vector3 o)
        {
            y.YumusakBas(); y.Kure(o, .115f, new Vector3(1, 1.08f, .96f), 7, 5, 0, 5, TEN);
            y.Kure(o + new Vector3(0, .012f, -.012f), .124f, new Vector3(1.02f, 1.02f, 1.02f), 7, 5, 0, 2, SAC); y.YumusakSon(o);   // saç kepi: üst iki halka
            y.Kol(o + new Vector3(0, -.13f, 0), o + new Vector3(0, -.08f, 0), .07f, .07f, TEN);                       // boyun
        }
        static void KolCiz(Yapici y, Vector3 omuz, Vector3 dirsek, Vector3 el)
        {
            y.Kol(omuz, dirsek, .085f, .085f, GIYSI);   // üst kol (kısa kollu tişört değil: giysi)
            y.Kol(dirsek, el, .075f, .075f, TEN);       // ön kol + el
        }
        static Mesh Oturan(string ad, Kollar k)
        {
            var y = new Yapici();
            y.Govde(0, .15f, .30f, .30f, .24f, .24f, -.02f, ALT);                  // leğen
            foreach (float sx in new[] { -1f, 1f })
            {
                // baldır öne, bacak aşağı. Diz .28'de (r414: .33'te öne eğilen ön sıranın bacağı pano yüzünün önüne çıkıyordu)
                y.Kol(new Vector3(sx * .08f, .08f, -.02f), new Vector3(sx * .09f, .10f, .28f), .13f, .12f, ALT);
                y.Kol(new Vector3(sx * .09f, .12f, .28f), new Vector3(sx * .095f, -.36f, .30f), .105f, .105f, ALT);
            }
            y.Govde(.13f, .50f, .29f, .36f, .19f, .21f, -.03f, GIYSI);             // gövde
            Bas(y, new Vector3(0, .645f, -.01f));
            KolCiz(y, new Vector3(-.20f, .47f, -.02f), k.dirL, k.elL); KolCiz(y, new Vector3(.20f, .47f, -.02f), k.dirR, k.elR);
            return y.Ag(ad);
        }
        static Mesh Ayakta(string ad, Kollar k)
        {
            var y = new Yapici();
            foreach (float sx in new[] { -1f, 1f }) y.Kol(new Vector3(sx * .08f, 0, 0), new Vector3(sx * .085f, .70f, -.01f), .12f, .12f, ALT);
            y.Govde(.62f, .80f, .30f, .30f, .23f, .23f, -.01f, ALT);
            y.Govde(.78f, 1.14f, .29f, .37f, .19f, .21f, -.02f, GIYSI);
            Bas(y, new Vector3(0, 1.285f, -.01f));
            KolCiz(y, new Vector3(-.205f, 1.11f, -.02f), k.dirL, k.elL); KolCiz(y, new Vector3(.205f, 1.11f, -.02f), k.dirR, k.elR);
            return y.Ag(ad);
        }

        // Bayrak bezi (3 şerit) ve sapı. Kulüp renk çiftleri; gerçek ülke bayrağı değil (turnuvada ülke flamaları ArkaPlan'da).
        static readonly string[][] BAYRAK = { new[] { "#e85d4f", "#f4f1ea", "#e85d4f" }, new[] { "#3f7fd8", "#f2c14e", "#3f7fd8" }, new[] { "#3fb37f", "#f4f1ea", "#3fb37f" }, new[] { "#8e5bd1", "#c4ed3f", "#8e5bd1" }, new[] { "#ff8a3c", "#1d2b3a", "#ff8a3c" } };
        static readonly Dictionary<int, Texture2D> bayrakTex = new Dictionary<int, Texture2D>();
        public static Texture2D BayrakTex(int i)
        {
            i = ((i % BAYRAK.Length) + BAYRAK.Length) % BAYRAK.Length; Texture2D t;
            if (bayrakTex.TryGetValue(i, out t) && t != null) return t;
            t = new Texture2D(6, 3, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 3; y++) for (int x = 0; x < 6; x++) t.SetPixel(x, y, Kit.Hex(BAYRAK[i][2 - y]));
            t.Apply(); bayrakTex[i] = t; return t;
        }
        static readonly Dictionary<string, Texture2D> pankartTex = new Dictionary<string, Texture2D>();
        static readonly string[] PANKART = { "SMASH!", "BIRDIE!", "RALLY!", "GO GO!" };
        // [harf, bez]. Beyaz bez yok: pankart topun yolundan uzakta da olsa beyaz leke beyaz tüyle yarışmasın (6 Kas kuralı).
        static readonly string[][] PANKART_RENK = { new[] { "#f4f1ea", "#d8453a" }, new[] { "#1d2b3a", "#f2c14e" }, new[] { "#f4f1ea", "#3f7fd8" }, new[] { "#1d2b3a", "#c4ed3f" } };
        public static Texture2D PankartTex(int i)
        {
            i = ((i % PANKART.Length) + PANKART.Length) % PANKART.Length; string a = PANKART[i] + i; Texture2D t;
            if (pankartTex.TryGetValue(a, out t) && t != null) return t;
            t = Kit.PankartTex(PANKART[i], Kit.Hex(PANKART_RENK[i][0]), Kit.Hex(PANKART_RENK[i][1]), 40 + i); pankartTex[a] = t; return t;
        }
        public static float PankartOran(int i) { i = ((i % PANKART.Length) + PANKART.Length) % PANKART.Length; return (PANKART[i].Length * 4 - 1) * 6 + 18; }
    }
}
