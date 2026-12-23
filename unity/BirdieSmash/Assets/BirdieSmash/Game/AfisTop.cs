// Oyna'daki rekabet sahnesinin tüy topu (2026-12-23, yasin: "Vs yerine aralarında tepede ağır dönen ve göz alıcı bir shuttlecock
// olsa"). VS yazısının yerinde, iki oyuncunun arasında ve başlarının hizasının üstünde; figürlerin arkasında durur, kalkan raket
// önünden geçer. Maçtaki top (ShuttleView) uzaktan okunsun diye sadedir (düz dilim tüyler, tek renk); burada top ekranda ~20 kat
// büyük, bu yüzden ayrı ağ: 16 kaz tüyü (sap, iki yanı farklı genişlikte ve yüzer gibi bükük yaprak, komşusunun üstüne biner,
// kenarında yer yer ayrık lif), iki sıra dolama iplik, deri kaplı mantar ve bandı. Ölçüler BWF Kural 2 (mm): mantar Ø26, tüy 64,
// ağız Ø~64. Tek ağ, tek malzeme, tek çizim (Birdie/TuyTop). Dokusu kodla bir kez üretilir.
// Hareket: kendi ekseninde ağır döner (bir tur ~7 sn), eksen 19° yatık ve düşeyin çevresinde çok yavaş gezer (~21 sn): kâh etek
// ağzı kâh mantar görünür. Hareketi azaltta durur.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public class AfisTop : MonoBehaviour
    {
        public const string YOL = "shader/BirdieTuyTop", AD = "Birdie/TuyTop";
        public const float BOY = 88, ORTA = 21;   // mm: baştan başa boy; mantarın üst yüzünden topun orta noktasına
        const float DONUS = .9f, GEZI = .3f, EGIM = 19, ONE = 10;   // rad/sn, rad/sn, derece, derece (ağzı kameraya hafif açık)
        static readonly Color SEN = new Color(.8f, .95f, .31f), O = new Color(.94f, .384f, .675f);   // eski VS'nin iki rengi: V limon, S orkide
        Transform eksen, govde; float faz, gezi = -.9f;
        // Dokunulunca (2026-12-23, yasin: "oyuncular da belki bi interaksiyona girebilir, dokunmaya çalışmak vs gibi"): top görünmez bir ipe
        // asılı gibi sallanır, hızlanır, yerine döner. kay: yerinden kayma (m), hiz: m/sn, don: ek dönüş (rad/sn).
        Vector3 kay, hiz; float don; const float YAY = 26, SONUM = 2.1f, KAY_EN = .24f;
        public Vector3 Kay { get { return kay; } }
        public void Durt(Vector3 v) { hiz = Vector3.ClampMagnitude(hiz + v, 1.7f); don = Mathf.Clamp(don + v.magnitude * 7 * (v.x > 0 ? -1 : 1), -11, 11); }
        // Raketin başı topun içine girmez: değdiyse top dışarı itilir ve raketin hızıyla savrulur. merkez: raket başı, r: en yakın uzaklık.
        public bool Degdi(Vector3 merkez, Vector3 raketHiz, float r)
        {
            Vector3 n = transform.position - merkez; float m = n.magnitude; if (m >= r || m < 1e-4f) return false; n /= m; kay += n * (r - m); transform.position += n * (r - m);
            float v = Mathf.Max(.35f, Vector3.Dot(raketHiz, n)) - Vector3.Dot(hiz, n); if (v > 0) Durt(n * Mathf.Min(v, 1.1f)); return true;
        }

        public static AfisTop Build(Transform ust)
        {
            var sh = Resources.Load<Shader>(YOL); if (sh == null) sh = Shader.Find(AD); if (sh == null) return null;
            var g = new GameObject("tuytop_afis"); g.transform.SetParent(ust, false); var a = g.AddComponent<AfisTop>();
            a.eksen = new GameObject("eksen").transform; a.eksen.SetParent(g.transform, false);
            var m = new Material(sh) { name = "tuytop_afis", mainTexture = Doku() }; m.SetColor("_Sol", SEN); m.SetColor("_Sag", O);
            var o = Kit.MeshObj("govde", a.eksen, Ag(), m); a.govde = o.transform; a.govde.localPosition = new Vector3(0, -ORTA / BOY, 0); a.govde.localScale = Vector3.one / BOY;
            a.Dur(); return a;
        }
        // Boyu 1 birim: çağıran yerini ve boyunu (metre) verir.
        public void Yer(Vector3 p, float boy) { transform.position = p; transform.localScale = Vector3.one * boy; }
        public void Adim(float dt)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(dt * 120), 1, 8); float h = Mathf.Min(dt, .066f) / n; for (int i = 0; i < n; i++) { hiz += (-YAY * kay - SONUM * hiz) * h; kay = Vector3.ClampMagnitude(kay + hiz * h, KAY_EN); } don *= Mathf.Exp(-dt * .9f);
            faz = Mathf.Repeat(faz + dt * (DONUS + don) + Mathf.PI * 2, Mathf.PI * 2); gezi = Mathf.Repeat(gezi + dt * GEZI, Mathf.PI * 2); Dur();
        }
        public Vector3 Eksen { get { return eksen.up; } }
        public float Faz { set { faz = value; gezi = value * GEZI / DONUS - .9f; Dur(); } }   // ekran turu ve önizleme
        void Dur()
        {   // kamera +z'de: ekran sağı −x
            var yatik = Quaternion.AngleAxis(EGIM, new Vector3(Mathf.Cos(gezi), 0, Mathf.Sin(gezi))); var sal = Quaternion.AngleAxis(-kay.x * 95, Vector3.forward) * Quaternion.AngleAxis(kay.z * 60, Vector3.right);   // kaydığı yana doğru etek geride kalır
            eksen.localRotation = sal * Quaternion.AngleAxis(ONE, Vector3.right) * yatik * Quaternion.AngleAxis(faz * Mathf.Rad2Deg, Vector3.up);
        }

        // ---- ağ (mm; y yukarı = etek ağzı, y 0 = mantarın üst yüzü) ----
        const int N = 16; const float R0 = 10.4f, R1 = 31.2f, H1 = 62, YAPRAK = .4f;
        static List<Vector3> v; static List<Vector2> uv; static List<Color32> c; static List<int> t;
        static float Rast(int i) { float s = Mathf.Sin(i * 127.1f + 11.7f) * 43758.545f; return s - Mathf.Floor(s); }
        static Color32 Boya(float r, float g, float b, float ao) { return new Color(r, g, b, ao); }
        static void Dort(int a, int b, int d, int e) { t.Add(a); t.Add(b); t.Add(d); t.Add(a); t.Add(d); t.Add(e); }
        public static Mesh Ag()
        {
            v = new List<Vector3>(); uv = new List<Vector2>(); c = new List<Color32>(); t = new List<int>();
            for (int i = 0; i < N; i++) Tuy(i);
            for (int s = 0; s < 2; s++) for (int k = 0; k < 2; k++) Iplik(s == 0 ? .2f : .335f, k);
            Mantar();
            var m = new Mesh { name = "tuytop_afis" }; m.SetVertices(v); m.SetUVs(0, uv); m.colors32 = c.ToArray(); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
            v = null; uv = null; c = null; t = null; return m;
        }
        // Yaprağın yarı genişliği (mm): dipte dardan açılır, uçta yuvarlanır; bir yanı dar bir yanı geniş (kanat tüyü).
        static float En(float u, bool genis) { float a = Mathf.Sin(Mathf.Clamp01(u / .62f) * Mathf.PI * .5f), b = u > .8f ? Mathf.Sqrt(Mathf.Max(0, 1 - (u - .8f) * (u - .8f) / .0408f)) : 1; return (genis ? 9.2f : 6.4f) * Mathf.Lerp(.16f, 1, a) * b; }
        static void Tuy(int i)
        {
            float a = i * Mathf.PI * 2 / N; Vector3 er = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), et = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)), y = Vector3.up;
            float boy = 1 + (Rast(i) - .5f) * .016f, bur = (15 + (Rast(i + 40) - .5f) * 5) * Mathf.Deg2Rad, ton = .97f + .03f * Rast(i + 80);
            Vector3 Sap(float s) { return er * (Mathf.Lerp(R0, R1, s) + .9f * s * s) + y * (H1 * boy * s - 2.5f * (1 - s)); }
            // yaprak: iki yüz, 19 sıra × 7 kolon; kenarda iki üç yerde lif ayrığı
            const int S = 18, K = 6; int ay1 = 5 + (int)(Rast(i + 7) * 7), ay2 = 4 + (int)(Rast(i + 19) * 8);
            for (int yuz = 0; yuz < 2; yuz++)
            {
                int ilk = v.Count;
                for (int j = 0; j <= S; j++)
                {
                    float u = j / (float)S; u = 1 - (1 - u) * (1 - u) * .35f - (1 - u) * .65f; float s = Mathf.Lerp(YAPRAK, 1, u); var p = Sap(s);
                    for (int k = 0; k <= K; k++)
                    {
                        float x = (k - K / 2) / (float)(K / 2), g = En(u, x > 0) * (1 + (Rast(i * 31 + j * 7 + (x > 0 ? 3 : 0)) - .5f) * .035f); if (k == K && j == ay1 || k == 0 && j == ay2) g *= .88f;
                        float X = x * g, lif = Mathf.Abs(x) * g * .5f * (1 - .35f * u);   // lifler uca doğru eğik: yaprağın kenarı sapın bağından ileride
                        v.Add(p + et * (X * Mathf.Cos(bur)) + er * (X * Mathf.Sin(bur) - X * X * .022f) + y * lif);
                        uv.Add(new Vector2((yuz == 0 ? .5f + x * .5f : .5f + x * .5f) * .74f + .005f, u)); float ao = yuz == 0 ? Mathf.Lerp(.84f, 1, u) : Mathf.Lerp(.5f, .88f, u);
                        c.Add(yuz == 0 ? Boya(ton, ton, ton * .985f, ao) : Boya(ton * .93f, ton * .95f, ton, ao));
                    }
                }
                for (int j = 0; j < S; j++) for (int k = 0; k < K; k++) { int q = ilk + j * (K + 1) + k; if (yuz == 0) Dort(q, q + K + 1, q + K + 2, q + 1); else Dort(q, q + 1, q + K + 2, q + K + 1); }
            }
            // sap: altı köşe boru, dipte 1,15 mm uçta 0,4 mm; dış yüzde biraz dışarıda durur
            int b = v.Count; const int D = 6, B = 5;
            for (int j = 0; j <= B; j++) { float s = j / (float)B * .985f, r = Mathf.Lerp(1.15f, .38f, s); var p = Sap(s) + er * .12f; for (int k = 0; k <= D; k++) { float w = k * Mathf.PI * 2 / D; v.Add(p + (er * Mathf.Cos(w) + et * Mathf.Sin(w)) * r); uv.Add(new Vector2(.86f, .9f)); c.Add(Boya(1, .985f, .93f, Mathf.Lerp(.85f, 1, s) * (Mathf.Cos(w) < -.2f ? .85f : 1))); } }
            for (int j = 0; j < B; j++) for (int k = 0; k < D; k++) { int q = b + j * (D + 1) + k; Dort(q, q + D + 1, q + D + 2, q + 1); }
        }
        // İplik: sapların bir önünden bir arkasından geçen iki kol (dolama bağ).
        static void Iplik(float s, int kol)
        {
            const int P = 96, D = 5; int ilk = v.Count; float R = Mathf.Lerp(R0, R1, s) + .9f * s * s, Y = H1 * s - 2.5f * (1 - s);
            var ip = Color.Lerp(s > .25f ? SEN : O, Color.white, .3f);
            for (int j = 0; j <= P; j++)
            {
                float a = j * Mathf.PI * 2 / P, d = Mathf.Cos(a * N * .5f + kol * Mathf.PI); var er = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); float r = R + d * 1.35f, yy = Y + (kol == 0 ? .45f : -.45f) * Mathf.Sin(a * N * .5f);
                for (int k = 0; k <= D; k++) { float w = k * Mathf.PI * 2 / D; v.Add(er * (r + .62f * Mathf.Cos(w)) + Vector3.up * (yy + .62f * Mathf.Sin(w))); uv.Add(new Vector2(.86f, .7f)); c.Add(Boya(ip.r, ip.g, ip.b, d > 0 ? .95f : .7f)); }
            }
            for (int j = 0; j < P; j++) for (int k = 0; k < D; k++) { int q = ilk + j * (D + 1) + k; Dort(q, q + 1, q + D + 2, q + D + 1); }
        }
        // Mantar: alt yarısı basık küre, üstü kısa silindir; üst kenarında renkli bant.
        static void Mantar()
        {
            const int S = 33; const float R = 13; var pr = new List<Vector3>();   // yarıçap, y, bölge (0 deri, 1 bant, 2 bant kenarı, 3 üst yüz)
            for (int j = 0; j <= 9; j++) { float w = (1 - j / 9f) * Mathf.PI * .5f; pr.Add(new Vector3(R * Mathf.Cos(w), -11 - 13.2f * Mathf.Sin(w), 0)); }
            pr.Add(new Vector3(R, -8, 0)); pr.Add(new Vector3(R + .25f, -7.8f, 1)); pr.Add(new Vector3(R + .3f, -5, 1)); pr.Add(new Vector3(R + .25f, -2.2f, 1)); pr.Add(new Vector3(R - .1f, -2f, 0)); pr.Add(new Vector3(R - .35f, -.7f, 0)); pr.Add(new Vector3(R - 1.2f, 0, 0));
            int ilk = v.Count; foreach (var q in pr) for (int i = 0; i <= S; i++)
                {
                    float ku = (i > S / 2 ? i - 1 : i) / (float)(S - 1), a = ku * Mathf.PI * 2; v.Add(new Vector3(Mathf.Cos(a) * q.x, q.y, Mathf.Sin(a) * q.x));
                    if (q.z == 1) { uv.Add(new Vector2(.86f, .7f)); var bn = i <= S / 2 ? SEN : O;   // ortadaki kolon iki kez: renk sınırı keskin
                        c.Add(Boya(bn.r, bn.g, bn.b, .97f)); } else { uv.Add(new Vector2(.77f + .22f * Mathf.PingPong(ku * 6, 1), .02f + .5f * Mathf.InverseLerp(-24.2f, 0, q.y))); c.Add(Boya(.95f, .87f, .73f, q.y > -2.1f ? .82f : 1)); }
                }
            for (int j = 0; j + 1 < pr.Count; j++) for (int i = 0; i < S; i++) { int q = ilk + j * (S + 1) + i; Dort(q, q + S + 1, q + S + 2, q + 1); }
            int o = v.Count; v.Add(Vector3.zero); uv.Add(new Vector2(.86f, .3f)); c.Add(Boya(.9f, .82f, .7f, .45f));
            for (int i = 0; i <= S; i++) { float a = i * Mathf.PI * 2 / S; v.Add(new Vector3(Mathf.Cos(a) * (R - 1.2f), 0, Mathf.Sin(a) * (R - 1.2f))); uv.Add(new Vector2(.86f, .3f)); c.Add(Boya(.95f, .88f, .76f, .6f)); }
            for (int i = 0; i < S; i++) { t.Add(o); t.Add(o + 2 + i); t.Add(o + 1 + i); }
        }
        // Doku 256 × 256: solda (%75) yaprak (saptan uca eğik lifler, ince telek kanalları, dipte hav), sağda deri taneleri, üstte düz iplik/sap.
        static Texture2D doku;
        public static Texture2D Doku()
        {
            if (doku != null) return doku; const int W = 256; var px = new Color32[W * W];
            for (int y = 0; y < W; y++) for (int x = 0; x < W; x++)
                {
                    float U = x / (float)W, V = y / (float)W, d; bool tuy = U < .752f;
                    if (tuy)
                    {
                        float q = (U - .005f) / .74f * 2 - 1, aq = Mathf.Abs(q), f = V * 58 - aq * (13 - 4 * V) + (q < 0 ? .37f : 0); int sira = Mathf.FloorToInt(f); float k = f - sira;
                        d = 1.02f - .11f * Mathf.Pow(Mathf.Abs(k * 2 - 1), 3) - .035f * Rast(sira + (q < 0 ? 500 : 0)) - .05f * Mathf.Clamp01(1 - aq * 5) - .05f * aq * aq;   // lif arası oluk, lif tonu, sap dibi, kenar
                        if (Rast(sira * 3 + (q < 0 ? 900 : 0)) > .9f && aq > .45f) d -= .16f * Mathf.Clamp01((aq - .45f) * 3);   // ayrık lif
                    }
                    else d = V > .6f ? .97f + .03f * Rast(x * 3 + y * 7) : .955f + .045f * Rast(x / 2 * 131 + y / 2 * 17) - (Rast(x / 3 * 57 + y / 3 * 211) > .93f ? .05f : 0);
                    px[y * W + x] = new Color(Mathf.Min(1, d), Mathf.Min(1, d), Mathf.Min(1, d), tuy ? 1 : 0);
                }
            doku = new Texture2D(W, W, TextureFormat.RGBA32, true) { name = "tuytop_afis", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4 }; doku.SetPixels32(px); doku.Apply(true, true); return doku;
        }
    }
}
