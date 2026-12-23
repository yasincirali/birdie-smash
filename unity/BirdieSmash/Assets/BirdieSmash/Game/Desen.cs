// Forma deseni (2026-11-21, yasin: kıyafet katmanı, karar kartında "Önce C, sonra A"). Desen yalnız görünüştür, hiçbir değeri etkilemez.
// C: kumaşın görünüşü işlevinden ayrıldı. Kumaşın oyun etkisi Ayar.gear.kumas'tan gelmeye devam eder; görünüş Ayar.GORUNUM["desen"]:
//    "kumas" = giyilen kumaşın kendi görünüşü (varsayılan, eski kayıtlarda da bu), "duz" = desensiz, "k_<kumas>" = sahip olunan başka
//    bir kumaşın görünüşü. Kumaş görünüşü o kumaşa sahip olunca açılır (Dolap'ta kilitli kare "Atölye'de").
// A: kumaştan bağımsız desenler, seviyeyle açılır (renkler gibi ücretsiz; fiyat kararı dev thread'in).
// 2026-12-22 (yasin: kalitesiz formaların kalitesi artsın): desenler kodda 128² piksel piksel çiziliyordu, çizgiler dikişte ve kıvrımda
// kırılıyordu. Artık her desen Blender'da bağlanma pozundaki yerden hesaplanan bir maske dokusudur (tool/karakter/forma,
// Resources/karakter/forma_<desen>.png, 1024 × 512): dikiş, file ve çizgi formanın önünde, arkasında ve kolunda birleşir. Renkler
// Birdie/Forma gölgelendiricisinde katılır; renk değişince doku üretilmez. Yerleşim: Editor/KarakterImport.DesenUv (UV2).
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public static class Desen
    {
        static readonly Color LACI = Kit.Hex("#1b2a55"), LIMON = Kit.Hex("#d8ff5a"), BEYAZ = Kit.Hex("#fbf6e6"), MERCAN = Kit.Hex("#ff5a3c");

        // Seçimi ve giyilen kumaşı tek desen kimliğine indirger ("kumas" → kumaşın görünüşü; klasik = düz).
        public static string Coz(string secim, string kumas)
        {
            if (string.IsNullOrEmpty(secim) || secim == "kumas") return string.IsNullOrEmpty(kumas) || kumas == "klasik" ? "duz" : "k_" + kumas;
            return secim == "k_klasik" ? "duz" : secim;
        }

        // Baskı ve vurgu rengi forma renginin parlaklığına göre: açık formada lacivert + mercan (sarıda beyaz), orta tonda beyaz + lacivert,
        // koyu formada beyaz + limon. Sınırlar 12 forma renginde ölçüldü; varsayılan formanın baskısı da .78'de laciverte döner.
        static float Parlaklik(Color c) { return .3f * c.r + .59f * c.g + .11f * c.b; }
        public static void Renkler(Color c, out Color kar, out Color vur)
        {
            float l = Parlaklik(c);
            if (l > .75f) { kar = LACI; vur = c.g > .7f && c.b < .5f ? BEYAZ : MERCAN; }
            else { kar = BEYAZ; vur = l > .42f ? LACI : LIMON; }
        }
        static float Kaldir(Color c) { return Mathf.Max(0, .35f - Parlaklik(c)) * .5f; }   // siyah formada tonlar kapanmasın

        public static Texture2D Doku(string desen) { return string.IsNullOrEmpty(desen) || desen == "duz" ? null : Resources.Load<Texture2D>("karakter/forma_" + desen); }

        static Shader golge; static bool denendi; static Texture2D dokuma;
        // Desenin malzemesi; düz desende, doku ya da gölgelendirici yoksa null (çağıran varsayılan formayı kurar). Figüre özeldir
        // (Kit.Topla, PlayerView.Sil siler): maske dokusu statik önbellekte tutulmaz, kullanılmayınca bellekten çıkabilir.
        public static Material Malzeme(string desen, Color c)
        {
            var tx = Doku(desen); if (tx == null) return null;
            if (!denendi) { denendi = true; golge = Resources.Load<Shader>("shader/BirdieForma"); if (golge == null) golge = Shader.Find("Birdie/Forma"); if (golge != null && !golge.isSupported) golge = null; }
            if (golge == null) return null;
            Color kar, vur; Renkler(c, out kar, out vur);
            var m = new Material(golge) { name = "forma_" + desen }; m.color = c; m.SetColor("_Kar", kar); m.SetColor("_Vur", vur); m.mainTexture = tx;
            m.SetTexture("_Dokuma", Dokuma()); m.SetFloat("_DokumaGuc", desen == "kazak" ? 0 : .12f); m.SetFloat("_Kaldir", Kaldir(c)); m.SetFloat("_Glossiness", desen == "kazak" ? .1f : .25f);
            if (Kit.Topla != null) Kit.Topla.Add(m); return m;
        }
        // Pike dokuma: 64², 8 × 8 çapraz ilmek, mip'li (uzakta ortalamaya söner, titremez). Döşenir.
        static Texture2D Dokuma()
        {
            if (dokuma != null) return dokuma; const int N = 64; dokuma = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 2, name = "forma_dokuma" };
            var px = new Color32[N * N]; float k = 2 * Mathf.PI * 8 / N;
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { byte b = (byte)Mathf.RoundToInt(127.5f + 127.5f * Mathf.Cos((x + y) * k) * Mathf.Cos((x - y) * k)); px[y * N + x] = new Color32(b, b, b, 255); }
            dokuma.SetPixels32(px); dokuma.Apply(true, true); return dokuma;
        }

        // Dolap karosu: formanın önden küçük resmi (tool/karakter/forma/onizleme.py; Resources/karakter/forma_onizleme.bytes, PNG şerit, aynı
        // maske kanalları + alfa siluet). Renk oyunda katılır. 2026-11-23'ten beri kural aynı: yalnız son iki renk tutulur; yeni sayfa
        // kurulurken eski karolar hâlâ ağaçta olabilir, o yüzden bir önceki renk hemen yok edilmez, ondan eskisi edilir.
        const int OW = 96, OH = 68;
        public static readonly string[] SIRA = { "duz", "k_hafif", "k_nefes", "k_esnek", "gogus", "yan_serit", "cift_serit", "omuz", "degrade", "v_kusak", "amblem", "kazak" };
        static Color32[] serit; static int seritEn;
        static readonly Dictionary<string, Texture2D> onizleme = new Dictionary<string, Texture2D>();
        static readonly List<string> onizlemeRenk = new List<string>();
        public static Texture2D Onizleme(string desen, Color c)
        {
            if (string.IsNullOrEmpty(desen)) desen = "duz"; int no = System.Array.IndexOf(SIRA, desen); if (no < 0) return null;
            string rk = ColorUtility.ToHtmlStringRGB(c), k = desen + "|" + rk; Texture2D t;
            if (onizleme.TryGetValue(k, out t) && t != null) return t;
            if (serit == null)
            {
                var ta = Resources.Load<TextAsset>("karakter/forma_onizleme"); if (ta == null) return null;
                var s = new Texture2D(2, 2, TextureFormat.RGBA32, false); if (!s.LoadImage(ta.bytes) || s.width < SIRA.Length * OW || s.height < OH) { Object.Destroy(s); return null; }
                serit = s.GetPixels32(); seritEn = s.width; Object.Destroy(s);
            }
            if (onizlemeRenk.Remove(rk)) onizlemeRenk.Add(rk);   // kullanım sırası: geri dönülen renk en yeni sayılır, atılmaz
            else
            {
                onizlemeRenk.Add(rk);
                while (onizlemeRenk.Count > 2)
                {
                    string eski = "|" + onizlemeRenk[0]; onizlemeRenk.RemoveAt(0); var sil = new List<string>();
                    foreach (var kv in onizleme) if (kv.Key.EndsWith(eski)) { if (kv.Value != null) Object.Destroy(kv.Value); sil.Add(kv.Key); }
                    foreach (var s in sil) onizleme.Remove(s);
                }
            }
            t = new Texture2D(OW, OH, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "desen_on_" + desen };
            var px = new Color32[OW * OH]; Color kar, vur; Renkler(c, out kar, out vur); float kal = Kaldir(c);
            for (int y = 0; y < OH; y++) for (int x = 0; x < OW; x++)
            {
                var q = serit[y * seritEn + no * OW + x]; float r = q.r / 255f, g = q.g / 255f, b = q.b / 255f, ton = b * 1.12f, ek = kal * Mathf.Clamp01(b - .35f);
                Color s = new Color(c.r * ton + ek, c.g * ton + ek, c.b * ton + ek); s = Color.Lerp(s, kar * ton, r); s = Color.Lerp(s, vur * ton, g); s.a = q.a / 255f; px[y * OW + x] = s;
            }
            t.SetPixels32(px); t.Apply(false, true); onizleme[k] = t; return t;
        }
    }
}
