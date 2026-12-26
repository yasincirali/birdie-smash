// Kılavuz izi (2026-12-26, yasin: "öğretici kılavuz çizgileri ... modern tasarıma kavuşturalım"): derslerde ve Nasıl oynanır sahnesinde
// parmağın yolu. Önce ekrana parça parça dikdörtgenle çiziliyordu: ek yerleri görünüyor, ucu ayrı duruyor ve oyuncunun üstünden geçiyordu.
// Şimdi sahnenin içinde tek parça yumuşak şerit:
//   · Derinliği topun ve gövdenin gerisi (Fx.Govde ile aynı kural): oyuncu, raket ve ayaklar hep izin ÖNÜNDE kalır.
//   · Ekrandaki yeri ve boyu birebir parmağınki: nokta kameradan geçen ışın üstünde geriye itilir. Zeminin altına düşen kısım aynı ışında
//     zemine yatar, kaybolmaz.
//   · Durağan yol ince ve başta soluk; yönü ucu ve üstünden akan limon ışık söyler, ışığın boyu parmağın hızıdır.
// Tek ağ, tek malzeme, tek çizim çağrısı; kare başı ayırma yok. Çizilecek bir şey yokken çizici kapalı.
using UnityEngine;
using UnityEngine.Rendering;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public class KilavuzIz
    {
        const int EN_COK = 640; const float GOVDE_ARKA = .7f, ZEMIN = .035f;
        static readonly Color32 BEYAZ = new Color32(255, 255, 255, 255), LIMON = new Color32(201, 238, 75, 255), GOK = new Color32(169, 214, 255, 255), ALTIN = new Color32(249, 210, 114, 255);
        static readonly Bounds SINIR = new Bounds(Vector3.zero, Vector3.one * 80);   // ayıklanmasın: ağ her karede kamerayla yer değiştirir
        readonly Vector3[] v = new Vector3[EN_COK]; readonly Color32[] c = new Color32[EN_COK]; readonly Vector2[] uv = new Vector2[EN_COK]; readonly ushort[] ix = new ushort[EN_COK * 3]; int nv, ni;
        readonly Mesh ag; readonly MeshRenderer ciz; static Texture2D doku;
        // şerit tamponu: nokta (referans pikseli, y aşağı), yarı en, renk
        readonly Vector2[] sp = new Vector2[96]; readonly float[] sw = new float[96]; readonly Color32[] sc = new Color32[96]; int sn;
        Vector3 cp, r, u, ana; float D, s, kal = 1; bool sonBos = true;

        public KilavuzIz(Transform kok)
        {
            ag = new Mesh { name = "kilavuz_iz" }; ag.MarkDynamic(); ag.bounds = SINIR;
            var g = Kit.MeshObj("kilavuz_iz", kok, ag, Kit.Clear(Color.white, Doku())); ciz = g.GetComponent<MeshRenderer>(); ciz.receiveShadows = false; ciz.lightProbeUsage = LightProbeUsage.Off; ciz.reflectionProbeUsage = ReflectionProbeUsage.Off; ciz.enabled = false;
        }
        // Sol yarı: şeridin kesiti (ortası dolu, kenarı ince lacivert gölge: açık kortta da okunur). Sağ yarı: yumuşak kenarlı disk.
        static Texture2D Doku()
        {
            if (doku != null) return doku; const int W = 128, H = 64; var px = new Color32[W * H];
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                float a, k; if (x < H) { float t = Mathf.Abs((y + .5f) / H * 2 - 1); k = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.52f, .70f, t)); a = Mathf.Max(k, .42f * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.60f, 1, t)))); }
                else { float dx = (x - H + .5f) / H * 2 - 1, dy = (y + .5f) / H * 2 - 1, d = Mathf.Sqrt(dx * dx + dy * dy); k = 1; a = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.80f, .94f, d)); }
                px[y * W + x] = new Color32((byte)Mathf.Lerp(20, 255, k), (byte)Mathf.Lerp(28, 255, k), (byte)Mathf.Lerp(56, 255, k), (byte)(a * 255));
            }
            doku = new Texture2D(W, H, TextureFormat.RGBA32, true) { name = "kilavuz_iz", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave }; doku.SetPixels32(px); doku.Apply(true, true); return doku;
        }

        // Kare başı: Bitir'e kadar eklenenler çizilir. merkez: yolun sıfır noktası (top); govde: oyuncunun yeri; olcek: referans pikselinin ekran
        // yüksekliğine oranı (maçta 1/640); kalinlik: küçük sahnede çizgi okunur kalsın diye en çarpanı.
        public void Basla(Camera cam, Vector3 merkez, Vector3 govde, float olcek, float kalinlik = 1)
        {
            kal = kalinlik;
            var t = cam.transform; cp = t.position; r = t.right; u = t.up; var f = t.forward; float d = Mathf.Max(.1f, Vector3.Dot(merkez - cp, f)); govde.y = 1;
            ana = (merkez - cp) / d; D = Mathf.Max(d, Vector3.Dot(govde - cp, f) + GOVDE_ARKA); s = 2 * olcek / Mathf.Max(.01f, cam.projectionMatrix.m11); nv = ni = 0;
        }
        public void Bitir()
        {
            bool bos = ni == 0; if (bos && sonBos) return; sonBos = bos; ciz.enabled = !bos; if (bos) return;
            ag.Clear(true); ag.SetVertices(v, 0, nv, MeshUpdateFlags.DontRecalculateBounds); ag.SetColors(c, 0, nv); ag.SetUVs(0, uv, 0, nv); ag.SetTriangles(ix, 0, ni, 0, false); ag.bounds = SINIR;
        }
        public void Temizle() { nv = ni = 0; Bitir(); }

        Vector3 P(float x, float y)
        {
            var d = ana + r * (x * s) - u * (y * s); var p = cp + d * D; if (p.y < ZEMIN && d.y < -.001f) p = cp + d * Mathf.Min(D, (ZEMIN - cp.y) / d.y); return p;
        }
        static Color32 Al(Color32 k, float a) { k.a = (byte)(Mathf.Clamp01(a) * 255); return k; }
        void Ekle(Vector2 p, float w, Color32 k) { if (sn < sp.Length) { sp[sn] = p; sw[sn] = w * kal; sc[sn++] = k; } }
        void Serit()
        {
            if (sn > 1 && nv + sn * 2 <= EN_COK && ni + sn * 6 <= ix.Length)
            {
                int b = nv; Vector2 yn = Vector2.up;
                for (int i = 0; i < sn; i++)
                {
                    var d = sp[Mathf.Min(sn - 1, i + 1)] - sp[Mathf.Max(0, i - 1)]; if (d.sqrMagnitude > 1e-4f) yn = d.normalized; var n = new Vector2(-yn.y, yn.x) * sw[i];
                    v[nv] = P(sp[i].x + n.x, sp[i].y + n.y); uv[nv] = new Vector2(.25f, 0); c[nv++] = sc[i]; v[nv] = P(sp[i].x - n.x, sp[i].y - n.y); uv[nv] = new Vector2(.25f, 1); c[nv++] = sc[i];
                    if (i > 0) { int q = b + i * 2; ix[ni++] = (ushort)(q - 2); ix[ni++] = (ushort)(q - 1); ix[ni++] = (ushort)q; ix[ni++] = (ushort)q; ix[ni++] = (ushort)(q - 1); ix[ni++] = (ushort)(q + 1); }
                }
            }
            sn = 0;
        }
        void Disk(Vector2 p, float R, Color32 k)
        {
            if (nv + 4 > EN_COK || ni + 6 > ix.Length) return; int b = nv; R *= kal;
            for (int i = 0; i < 4; i++) { float x = i == 1 || i == 2 ? 1 : -1, y = i > 1 ? 1 : -1; v[nv] = P(p.x + x * R, p.y + y * R); uv[nv] = new Vector2(.75f + .24f * x, .5f + .48f * y); c[nv++] = k; }
            ix[ni++] = (ushort)b; ix[ni++] = (ushort)(b + 1); ix[ni++] = (ushort)(b + 2); ix[ni++] = (ushort)b; ix[ni++] = (ushort)(b + 2); ix[ni++] = (ushort)(b + 3);
        }
        void Halka(Vector2 p, float R, float w, float oran, Color32 k)
        {
            const int N = 32; int n = Mathf.Max(2, Mathf.CeilToInt(N * oran)); for (int i = 0; i <= n; i++) { float a = -Mathf.PI / 2 + 2 * Mathf.PI * oran * i / n; Ekle(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (R * kal), w, k); } Serit();
        }

        static Vector2 Don(float x, float y, float cs, float sn) { return new Vector2(x * cs - y * sn, x * sn + y * cs); }
        // yolun ms anındaki noktası (örneklerin arası doğrusal: akış karede takılmaz)
        static Vector2 An(Rehber.Iz z, float ms, float cs, float sn)
        {
            int n = z.n; if (n == 0) return Vector2.zero; if (ms <= z.t[0]) return Don(z.x[0], z.y[0], cs, sn); if (ms >= z.t[n - 1]) return Don(z.x[n - 1], z.y[n - 1], cs, sn);
            int a = 0, b = n - 1; while (b - a > 1) { int o = (a + b) / 2; if (z.t[o] <= ms) a = o; else b = o; } float k = (ms - z.t[a]) / Mathf.Max(.001f, z.t[b] - z.t[a]); return Don(Mathf.Lerp(z.x[a], z.x[b], k), Mathf.Lerp(z.y[a], z.y[b], k), cs, sn);
        }
        // Parmağın ekrandaki yeri (referans pikseli, y aşağı): el simgesi de buraya konur.
        public static Vector2 Nokta(Rehber.Iz z, float ms, float egim) { float e = egim * Mathf.Deg2Rad; return An(z, ms, Mathf.Cos(e), Mathf.Sin(e)); }

        // Tek parça ok: başta ince ve soluk, sona doğru açılır, aynı şerit uçta sivrilir.
        void Cizgi(Rehber.Iz z, float t0, float cs, float sn_, Color32 k, float alfa, float kalin)
        {
            const int N = 30; float son = z.Sure; Vector2 q = Vector2.zero, once = Vector2.zero;
            for (int i = 0; i <= N; i++) { float o = i / (float)N; once = i < N - 1 ? q : once; q = An(z, Mathf.Lerp(t0, son, o), cs, sn_); Ekle(q, kalin * Mathf.Lerp(.55f, 1, o), Al(k, alfa * Mathf.Lerp(.30f, 1, Mathf.Clamp01(o * 1.6f)))); }
            var d = (q - once).normalized; if (d.sqrMagnitude > .1f) { var u8 = Al(k, alfa); Ekle(q + d * .4f, kalin * 1.02f, u8); Ekle(q + d * .5f, kalin * 3.1f, u8); Ekle(q + d * (.5f + kalin * kal * 4.6f), .1f, u8); }
            Serit();
        }
        // Gösterim: ms parmağın saati (< −9000: yalnız durağan yol, "Hareketi azalt").
        public void Yol(Rehber.Iz z, float egim, float ms, float alfa)
        {
            float e = egim * Mathf.Deg2Rad, cs = Mathf.Cos(e), sn_ = Mathf.Sin(e), t0 = z.bekle, son = z.Sure; bool var_ = son - t0 > 60 && z.n > 3;
            if (var_) Cizgi(z, t0, cs, sn_, BEYAZ, .80f * alfa, 2.7f);
            if (ms < -9000 || !var_) return;
            // geçilen yol limon kalır ve parmak kalktıktan sonra .5 sn'de söner: çok hızlı vuruşta da göz yönü yakalar
            float iz = Mathf.Clamp01(1 - (ms - son - 120) / 420); iz *= iz;
            if (ms > t0 && iz > .01f) { const int N = 24; float t1 = Mathf.Min(ms, son); for (int i = 0; i <= N; i++) { float o = i / (float)N; Ekle(An(z, Mathf.Lerp(t0, t1, o), cs, sn_), Mathf.Lerp(2.4f, 4.6f, o), Al(LIMON, alfa * iz * Mathf.Lerp(.25f, .95f, o))); } Serit(); }
            // ışığın başı: son 110 ms'nin yolu, hız arttıkça uzar
            float kuy = Mathf.Clamp01(1 - (ms - son) / 160);
            if (ms > t0 && kuy > .01f) { const int N = 14; float a = Mathf.Clamp(ms - 110, t0, son), b = Mathf.Min(ms, son); if (b - a > 4) { for (int i = 0; i <= N; i++) { float o = i / (float)N; Ekle(An(z, Mathf.Lerp(a, b, o), cs, sn_), 1 + 6.5f * o * kuy, Al(LIMON, alfa * kuy * o)); } Serit(); } }
        }
        // Parmağın değdiği nokta: basınca oturur, beklemede çevresinde halka dolar, kalkınca söner.
        public void Parmak(Rehber.Iz z, float egim, float ms, float alfa)
        {
            float bas = Mathf.Clamp01((ms + 160) / 160), a = alfa * Mathf.Clamp01((ms + 420) / 200) * (1 - Mathf.Clamp01((ms - z.Sure) / 200)); if (a <= .01f) return; bas = 1 - (1 - bas) * (1 - bas); var p = Nokta(z, ms, egim);
            if (z.bekle > 0 && ms > 0 && ms < z.bekle + 60) { float w = Mathf.Clamp01(ms / z.bekle); Halka(p, 21, 2.6f, 1, Al(BEYAZ, .35f * a)); Halka(p, 21, 3.2f, Mathf.Max(.04f, w), Al(GOK, a)); }
            Disk(p, 15 * Mathf.Lerp(1.7f, 1, bas), Al(LIMON, .38f * a)); Disk(p, 7.5f, Al(BEYAZ, a));
        }
        // Tek dokunuş: yayılan ince halka.
        public void Dokun(float ms, float alfa) { float h = Mathf.Clamp01(ms / 460); if (ms > 0 && h < 1) { float k = 1 - (1 - h) * (1 - h); Halka(Vector2.zero, Mathf.Lerp(12, 44, k), Mathf.Lerp(4, 1.6f, h), 1, Al(LIMON, alfa * (1 - h * h))); } }
        // Karşılaştırma: istenen yol soluk beyaz, oyuncunun kendi yolu altın.
        public void Kendi(Rehber.Iz z) { if (z.n > 2) Cizgi(z, z.t[0], 1, 0, ALTIN, .98f, 3); }
        public void Yalniz(Rehber.Iz z, float egim, float alfa) { float e = egim * Mathf.Deg2Rad; Cizgi(z, z.bekle, Mathf.Cos(e), Mathf.Sin(e), BEYAZ, alfa, 2.7f); }
    }
}
