// Ders ekranı (2026-12-26, Core/Ders notu): parmağın yolu, vuruş kartı ve maç içi koç satırı. IMGUI'deki maç göstergesinin parçası
// (Hud), biçimi aynı: lacivert yarı saydam kutu, limon = sen/doğru, altın = düzelt.
// Yerleşim kuralları:
//   · Kart yalnız tribün bandında durur; iki oyuncunun ayakları, raketi ve topun düştüğü yer açık kalır (yasin 19 Ara kuralı). Top
//     uçarken kart geri bildirime döner: ne çıktı, tek düzeltme. Aynı yer, göz zaten oraya bakıyor.
//   · "Göster" ve "Geç" altta, smaç gücü çubuğunun üstünde iki köşede: başparmağın kaydırdığı orta alan boş.
//   · Parmak gerçek hızıyla kayar (Rehber.Yol); hızlı vuruşta göz yetişsin diye arkasında .4 sn sönen kuyruk kalır.
// Kare başı ayırma yok: yol noktaları ve yazılar yalnız vuruş, basamak ya da dil değişince kurulur.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class Hud
    {
        static readonly string[] ASAMA_AD = { "İzle", "Şimdi sen", "Maçtaki gibi" };
        static readonly Color DERS_LIMON = new Color(.788f, .933f, .294f), DERS_ALTIN = new Color(.976f, .824f, .447f), DERS_GOK = new Color(.663f, .839f, 1f), DERS_KUTU = new Color(27 / 255f, 35 / 255f, 64 / 255f, .78f);
        static Texture2D elDoku;

        // İşaret parmağı uzanmış el: tek renk, mürekkep kenarlı (simge seti gibi koddan çizilir, bir kez).
        static float Kapsul(Vector2 p, Vector2 a, Vector2 b, float r) { var ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-5f, ab.sqrMagnitude)); return (p - a - ab * t).magnitude - r; }
        static float YumusakAlt(float a, float b, float k) { float h = Mathf.Clamp01(.5f + .5f * (b - a) / k); return Mathf.Lerp(b, a, h) - k * h * (1 - h); }
        public static Texture2D ElDoku()
        {
            if (elDoku != null) return elDoku; const int N = 128; var px = new Color32[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                var p = new Vector2((x + .5f) / N, 1 - (y + .5f) / N);   // y aşağı; parmak ucu (.36, .10)
                float parmak = Kapsul(p, new Vector2(.36f, .16f), new Vector2(.37f, .56f), .072f);
                float el = YumusakAlt(Kapsul(p, new Vector2(.44f, .66f), new Vector2(.60f, .68f), .19f), Kapsul(p, new Vector2(.47f, .82f), new Vector2(.60f, .82f), .13f), .05f);
                float o1 = Kapsul(p, new Vector2(.50f, .48f), new Vector2(.50f, .60f), .066f), o2 = Kapsul(p, new Vector2(.63f, .51f), new Vector2(.62f, .62f), .062f), o3 = Kapsul(p, new Vector2(.745f, .56f), new Vector2(.73f, .66f), .055f);
                float bas = Kapsul(p, new Vector2(.19f, .56f), new Vector2(.36f, .74f), .062f);
                float d = Mathf.Min(YumusakAlt(YumusakAlt(parmak, el, .03f), bas, .04f), Mathf.Min(o1, Mathf.Min(o2, o3)));
                float cizgi = Mathf.Min(Mathf.Abs(p.x - .435f) + (p.y > .60f || p.y < .44f ? 9 : 0), Mathf.Min(Mathf.Abs(p.x - .567f) + (p.y > .60f || p.y < .47f ? 9 : 0), Mathf.Abs(p.x - .688f) + (p.y > .62f || p.y < .50f ? 9 : 0)));
                float dis = Mathf.Clamp01(.5f - (d - .022f) * N), ic = Mathf.Clamp01(.5f - (d + .008f) * N) * Mathf.Clamp01((cizgi - .006f) * N + .5f);
                var c = Color.Lerp(new Color(.106f, .137f, .25f), Color.white, ic); c.a = dis; px[(N - 1 - y) * N + x] = c;
            }
            elDoku = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "ders_el", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave }; elDoku.SetPixels32(px); elDoku.Apply(true, true); return elDoku;
        }

        // Ders göstergesinin saati: kare başına bir kez ilerler; ekran turunda sabit adım (HudDt), videoda gerçek hız görünsün.
        float dersSaat; int dersSaatKare = -1;
        float DersSaat { get { if (dersSaatKare != Time.frameCount) { dersSaatKare = Time.frameCount; dersSaat += EkranTuru.HudDt > 0 ? EkranTuru.HudDt : Mathf.Min(.1f, Time.unscaledDeltaTime); } return dersSaat; } }

        // ---- parmağın yolu ----
        Rehber.Iz dersYol; string dersYolJ; float dersYolK; bool dersYolA; float dersYolT; int dersYolAsama = -1; Match dersYolM; int dersYolI = -1;
        Rehber.Iz DersYol(Match M, string jest)
        {
            bool ayna = M.me.el < 0; if (dersYol == null || dersYolJ != jest || dersYolK != M.hizK || dersYolA != ayna) { dersYol = Rehber.Yol(jest, M.hizK, ayna); dersYolJ = jest; dersYolK = M.hizK; dersYolA = ayna; }
            return dersYol;
        }
        // Yolun merkezi (parmağın topu kestiği yer): top, serviste oyuncunun önü, split'te rakip.
        bool DersMerkez(Match M, Vurus v, bool split, out Vector2 m)
        {
            Vector3 w = split ? Kit.W(M.op.x, M.op.y, 1.1f) : v.servis != null ? Kit.W(M.me.x + M.me.el * .95f, M.me.y, 1.25f) : M.s != null ? Kit.W(M.s.x, M.s.y, M.s.z) : Vector3.zero;
            var sp = root.cam.WorldToScreenPoint(w); m = new Vector2(sp.x, H - sp.y); return sp.z > 0;
        }
        // Çapraz vuruşta izin ekrandaki eğimi: vuruşun kort yönü zeminden ekrana (GameRoot.Yonlu'nun tersi), yani çizilen yön aynen
        // kaydırılınca top o köşeye gider. Düz vuruşta kenardan bakışın küçük eğimi de girer.
        float DersEgim(Match M, Vurus v)
        {
            if (v.servis != null || M.s == null || v.jest == "asagi" || v.jest == "yatay" || v.jest == "v") return 0;
            float k = M.DersYon(); var a = root.cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, 0)); var b = root.cam.WorldToScreenPoint(Kit.W(M.s.x + k * .6f, M.s.y - .6f, 0)); if (a.z <= 0 || b.z <= 0) return 0;
            return Mathf.Clamp(Mathf.Atan2(b.x - a.x, Mathf.Max(1, b.y - a.y)) * Mathf.Rad2Deg, -62, 62);
        }
        static Vector2 Don(float x, float y, float cs, float sn) { return new Vector2(x * cs - y * sn, x * sn + y * cs); }

        // yol: hafif beyaz şerit + ok; ms: parmağın saati (−1 = parmak yok, yalnız yol). kendi: oyuncunun son kaydırması (altın/limon).
        void DersYolCiz(Rehber.Iz z, Vector2 m, float egim, float ms, float alfa, bool yolVar)
        {
            float K = RefK, rad = egim * Mathf.Deg2Rad, cs = Mathf.Cos(rad), sn = Mathf.Sin(rad); int n = z.n, i0 = 0; while (i0 < n - 1 && z.t[i0 + 1] <= z.bekle) i0++;
            if (yolVar && n - i0 > 2)
            {
                var k0 = new Color(.05f, .08f, .16f, .38f * alfa); var c0 = new Color(1, 1, 1, .62f * alfa); int ad = Mathf.Max(1, (n - i0) / 12);
                for (int g = 0; g < 2; g++) { var on = m + Don(z.x[i0], z.y[i0], cs, sn) * K; for (int i = i0 + ad; ; i += ad) { int j = Mathf.Min(i, n - 1); var q = m + Don(z.x[j], z.y[j], cs, sn) * K; if (z.x[j] * z.x[j] + z.y[j] * z.y[j] < 256 && j < n - 1) { on = q; continue; } if ((on - m).sqrMagnitude < 256 * K * K) on = m + (q - m).normalized * 16 * K; Cizgi(on, q, (g == 0 ? 10 : 6) * K, g == 0 ? k0 : c0); on = q; if (j == n - 1) break; } }
                var u0 = m + Don(z.x[n - 3], z.y[n - 3], cs, sn) * K; var u1 = m + Don(z.x[n - 1], z.y[n - 1], cs, sn) * K; var dir = (u1 - u0).normalized; if (dir.sqrMagnitude > .1f) Ok(u1, u1 + dir * 9 * K, new Color(1, 1, 1, .9f * alfa), true);
            }
            if (ms < -9000) return;
            float son = z.Sure; int p = 0; for (int i = 0; i < n; i++) if (z.t[i] <= ms) p = i;
            // kuyruk: parmağın geçtiği yer .4 sn'de söner; hız arttıkça uzun ve kalın görünür
            for (int i = Mathf.Max(1, i0); i <= p; i++) { float yas = (ms - z.t[i]) / 400f; if (yas >= 1) continue; var a = m + Don(z.x[i - 1], z.y[i - 1], cs, sn) * K; var b = m + Don(z.x[i], z.y[i], cs, sn) * K; Cizgi(a, b, (3 + 11 * (1 - yas)) * K, new Color(DERS_LIMON.r, DERS_LIMON.g, DERS_LIMON.b, (1 - yas) * .85f * alfa)); }
            // parmak: yaklaşırken büyük ve soluk, basınca küçülür ve halka verir, kalkınca söner
            float bas = Mathf.Clamp01((ms + 160) / 160), kalk = Mathf.Clamp01((ms - son) / 220); float ga = alfa * Mathf.Clamp01((ms + 420) / 200) * (1 - kalk); if (ga <= .01f) return;
            var t = m + Don(z.x[p], z.y[p], cs, sn) * K; float hr = 11 * K * Mathf.Lerp(1.8f, 1, bas);
            if (z.bekle > 0 && ms > 0 && ms < z.bekle + 30) { float w = Mathf.Clamp01(ms / z.bekle), R = 26 * K; Tex(new Rect(t.x - R, t.y - R, 2 * R, 2 * R), ringK, new Color(1, 1, 1, .5f * ga)); float R2 = R * w; Tex(new Rect(t.x - R2, t.y - R2, 2 * R2, 2 * R2), disk, new Color(DERS_GOK.r, DERS_GOK.g, DERS_GOK.b, .45f * ga)); }
            Tex(new Rect(t.x - hr, t.y - hr, 2 * hr, 2 * hr), disk, new Color(DERS_LIMON.r, DERS_LIMON.g, DERS_LIMON.b, .55f * ga)); Tex(new Rect(t.x - hr, t.y - hr, 2 * hr, 2 * hr), ringK, new Color(1, 1, 1, .95f * ga));
            ga *= 1 - Mathf.Clamp01((ms - z.bekle - 20) / 120); if (ga <= .01f) return;   // el hareket başlayınca solar: topu ve vuruşu örtmesin, hareketi nokta ve kuyruk gösterir
            float e = 66 * K * Mathf.Lerp(1.12f, 1, bas), sol = root.match != null && root.match.me.el < 0 ? -1 : 1;   // solak oyuncuda el de aynalı
            var er = new Rect(t.x - e * (sol > 0 ? .36f : .64f), t.y - e * .10f + (1 - bas) * 10 * K, e, e); var gc = GUI.color; GUI.color = new Color(1, 1, 1, ga); GUI.DrawTextureWithTexCoords(er, ElDoku(), sol > 0 ? new Rect(0, 0, 1, 1) : new Rect(1, 0, -1, 1)); GUI.color = gc;
        }

        void DersIz(Match M)
        {
            if (Event.current.type != EventType.Repaint) return; var o = M.ogr; var v = M.DersV; float simdi = DersSaat; Vector2 m;
            if (dersYolM != M || dersYolI != o.i || dersYolAsama != o.asama) { dersYolM = M; dersYolI = o.i; dersYolAsama = o.asama; dersYolT = simdi; }
            var G = M.gosteri;
            if (G.Acik && o.asama == 0)
            {
                bool dok = G.jest == "dokun" && v.split; if (!DersMerkezTut(M, v, dok, G, out m)) return; float eg = dok || v.split ? 0 : gosteriEgim;
                float ms = (G.T - G.once) * 1000; if (G.jest != "dokun") DersYolCiz(G.iz, m, eg, ms, 1, true); else { DersDokunCiz(m, ms); }
                return;
            }
            // Şimdi sen: top durdu (ya da servis sırası), hayalet el aynı hareketi tekrar tekrar gösterir; oyuncu dokununca çekilir
            if (o.asama == 1)
            {
                bool split = v.split && !M.split; bool servis = v.servis != null && M.s == null && M.svPending == null && !M.between && M.wait <= 0;
                if ((M.s != null && o.dur || servis) && (!v.split || split) && !root.Parmak && DersMerkez(M, v, split, out m))
                {
                    if (!dersBekler) { dersBekler = true; dersYolT = simdi; } var z = DersYol(M, v.split ? "dokun" : v.jest); float tur = z.Sure + 1500, ms = Ayar.reduce ? -9999 : (simdi - dersYolT) * 1000 % tur - 420;
                    if (z.n > 0 && z.Sure > 100) DersYolCiz(z, m, DersEgim(M, v), ms, 1, true); else DersDokunCiz(m, Ayar.reduce ? 40 : ms);
                }
                else dersBekler = false;
            }
            // Karşılaştırma: tutmayan vuruştan sonra oyuncunun kendi yolu (altın), istenen yolun üstünde
            if (o.asama > 0 && !M.dersTuttu && M.dersParmak != null && M.s != null && M.s.from == "me" && !M.s.dead && !v.split && !v.dokun)
            {
                var sp = root.cam.WorldToScreenPoint(Kit.W(M.s.hx, M.s.hy, M.s.hz)); if (sp.z <= 0) return; m = new Vector2(sp.x, H - sp.y); var z = M.dersParmak; float K = RefK;
                DersYolCiz(DersYol(M, v.jest), m, 0, -9999, .55f, true);
                int ad = Mathf.Max(1, z.n / 24); for (int i = ad; i < z.n; i += ad) Cizgi(m + new Vector2(z.x[i - ad], z.y[i - ad]) * K, m + new Vector2(z.x[i], z.y[i]) * K, 4 * K, new Color(DERS_ALTIN.r, DERS_ALTIN.g, DERS_ALTIN.b, .9f));
            }
        }
        bool dersBekler; Vector2 gosteriM; float gosteriEgim; Gosteri gosteriG; float gosteriSonT;
        // Gösteri sırasında merkez sabit tutulur: vuruştan sonra top gider, kalkan parmak yerinde sönsün.
        bool DersMerkezTut(Match M, Vurus v, bool split, Gosteri G, out Vector2 m)
        {
            if (gosteriG != G || G.T < gosteriSonT || !G.vurdu) { if (!DersMerkez(M, v, split, out gosteriM)) { m = gosteriM; gosteriSonT = G.T; return false; } gosteriEgim = DersEgim(M, v); gosteriG = G; }
            gosteriSonT = G.T; m = gosteriM; return true;
        }
        void DersDokunCiz(Vector2 m, float ms)
        {
            float K = RefK, h = Mathf.Clamp01(ms / 420); if (ms > 0 && h < 1) { float R = Mathf.Lerp(12, 46, h) * K; Tex(new Rect(m.x - R, m.y - R, 2 * R, 2 * R), ringK, new Color(DERS_LIMON.r, DERS_LIMON.g, DERS_LIMON.b, 1 - h)); }
            var z = dokunIz ?? (dokunIz = Rehber.Yol("dokun")); DersYolCiz(z, m, 0, ms, 1, false);
        }
        Rehber.Iz dokunIz;

        // ---- vuruş kartı ----
        string dkAd, dkNasil, dkDil, dkBolum, dkSon, dkIpucu; Vurus dkV; int dkNo = -1, dkI = -1; float dkT = -9; bool dkOk; float dkSp = -1, dkIzHiz; Rehber.Iz dkIz;
        float DersKart(Match M, float y)
        {
            var o = M.ogr; var v = M.DersV; float w = ColW, x = ColX, iw = w - 24 * u, simdi = DersSaat;
            if (dkV != v || dkDil != L.Dil || dkI != o.i) { dkV = v; dkDil = L.Dil; dkI = o.i; dkAd = L.T(v.ad); dkNasil = L.T(v.nasil); int n = 0, k = 0; for (int i = 0; i < o.liste.Count; i++) if (o.liste[i].v != null) { n++; if (i <= o.i) k++; } dkBolum = n > 1 ? k + "/" + n : null; }
            if (dkNo != M.dersNo) { dkNo = M.dersNo; if (M.dersSonuc != null && o.asama > 0) { dkT = simdi; dkOk = M.dersTuttu; dkSp = M.dersSonuc.tap || M.dersSonuc.tip == "block" ? -1 : M.dersSonuc.sp; dkSon = (dkOk ? "✓ " : "✗ ") + L.T(dkOk ? v.ad : Rehber.Cikan(M.dersSonuc)); dkIpucu = M.dersIpucu != null ? L.T(M.dersIpucu) : null; } }
            bool sonuc = o.asama > 0 && simdi - dkT < 2.6f;
            var bs = Stil(leftB, Mathf.RoundToInt(16 * fu)); var ys = SarStil(Stil(left, Mathf.RoundToInt(14 * fu)), TextAnchor.UpperLeft); var cs = Stil(leftB, Mathf.RoundToInt(12 * fu));
            string asama = L.T(ASAMA_AD[o.asama]); float aw = cs.CalcSize(Ic(asama)).x + 20 * u, bw = dkBolum != null ? cs.CalcSize(Ic(dkBolum)).x + 8 * u : 0;
            string ikinci = sonuc ? dkIpucu ?? L.T(o.asama == 2 || M.dersTuttu ? "Tam istenen vuruş" : v.nasil) : dkNasil; float b = Mathf.Max(1, fu / u), h1 = 24 * u * b, h2 = ys.CalcHeight(Ic(ikinci), iw), hb = Rehber.HizAralik(v) != null ? 16 * u + 14 * u * b : 0, h = 8 * u + h1 + h2 + hb + 10 * u;
            var r = new Rect(x, y, w, h); if (hudKutu == null) HudKutular(); Boya(r, hudKutu, new Color(1, 1, 1, .95f)); blocks.Add(r);
            if (sonuc) Fill(new Rect(x, y + 8 * u, 4 * u, h - 16 * u), dkOk ? DERS_LIMON : DERS_ALTIN);
            float yy = y + 8 * u;
            if (sonuc) SimgeliYaz(new Rect(x + 12 * u, yy, iw, h1), dkSon, Sigdir(bs, dkSon, iw - 26 * u), dkOk ? DERS_LIMON : DERS_ALTIN);
            else
            {
                Etk(new Rect(x + 12 * u, yy, iw - aw - bw, h1), dkAd, Sigdir(bs, dkAd, iw - aw - bw - 6 * u));
                if (bw > 0) { GUI.color = new Color(1, 1, 1, .8f); Etk(new Rect(x + w - 12 * u - aw - bw, yy, bw, h1), dkBolum, cs); GUI.color = Color.white; }
                var ar = new Rect(x + w - 12 * u - aw + 4 * u, yy + 1 * u, aw - 4 * u, h1 - 4 * u); Boya(ar, hudRay, o.asama == 0 ? DERS_GOK : o.asama == 1 ? DERS_LIMON : Color.white);
                GUI.color = A_CTA_MUREKKEP; Etk(new Rect(ar.x + 8 * u, ar.y, ar.width - 8 * u, ar.height), asama, cs); GUI.color = Color.white;
            }
            yy += h1; GUI.Label(new Rect(x + 12 * u, yy, iw, h2), ikinci, ys); yy += h2;
            if (hb > 0) DersHiz(M, v, x + 12 * u, yy + 5 * u, iw, sonuc);
            DersDugme(M);
            return y + h + 8 * u;
        }
        // Hız göstergesi: üç bölge, vuruşun hedefi limon; ibre parmağın (gösterirken öğretmenin, kaydırırken senin) hızı.
        void DersHiz(Match M, Vurus v, float bx, float y, float bw, bool sonuc)
        {
            var sinir = Rehber.HizSinir(v); var ar = Rehber.HizAralik(v); float h = 14 * u * Mathf.Max(1, fu / u), mx = Match.OGR_MAX, b0 = 0; var st = Stil(tiny, Mathf.RoundToInt(11 * fu), FontStyle.Bold);
            for (int i = 0; i <= sinir.Length; i++) { float b1 = i < sinir.Length ? sinir[i] : mx; Fill(new Rect(bx + bw * b0 / mx, y, bw * (b1 - b0) / mx - 2 * u, h), new Color(1, 1, 1, .14f)); b0 = b1; }
            Fill(new Rect(bx + bw * ar[0] / mx, y, bw * (ar[1] - ar[0]) / mx - 2 * u, h), new Color(DERS_LIMON.r, DERS_LIMON.g, DERS_LIMON.b, .95f));
            b0 = 0; for (int i = 0; i <= sinir.Length; i++)
            {
                float b1 = i < sinir.Length ? sinir[i] : mx, orta = (b0 + b1) / 2; string ad = L.T(sinir.Length == 1 ? (i == 0 ? "Yavaş" : "Hızlı") : i == 0 ? "Yavaş" : i == 1 ? "Orta" : "Hızlı"); var zr = new Rect(bx + bw * b0 / mx, y - 1 * u, bw * (b1 - b0) / mx - 2 * u, h + 2 * u);
                GUI.color = orta > ar[0] && orta < ar[1] ? A_CTA_MUREKKEP : new Color(.84f, .89f, 1); GUI.Label(zr, ad, Sigdir(st, ad, zr.width - 2)); GUI.color = Color.white; b0 = b1;
            }
            float igne = -1; string tip; float sp;
            if (M.ogr.asama == 0) { var G = M.gosteri; if (G.Acik && !v.split && G.iz.Sure > 100) { float ms = (G.T - G.once) * 1000; if (ms > G.iz.bekle && ms < G.iz.Sure + 450) { if (dkIz != G.iz) { dkIz = G.iz; dkIzHiz = Rehber.Girdi(G.iz, 40).speed / M.hizK; } igne = dkIzHiz; } } }
            else if (root.Parmak) { root.CanliOkuma(out tip, out sp); if (sp > .05f) igne = sp; } else if (sonuc) igne = dkSp;
            if (igne >= 0) { float ix = bx + bw * Mathf.Min(igne, mx) / mx; for (int i = 0; i < 6; i++) Fill(new Rect(ix - (i + .5f) * u, y + h + (1 + i) * u, (2 * i + 1) * u, 1 * u + .5f), Color.white); Fill(new Rect(ix - 1 * u, y + h - 3 * u, 2 * u, 4 * u), Color.white); }
        }
        // İlk açılışta sağdaki düğme bütün dersi geçer ("Maça geç"); menüdeki derste yalnız bu vuruşu, son vuruşta dersi bitirir.
        void DersDugme(Match M)
        {
            var o = M.ogr; if (o.bitisT > 0 || o.bitti) return; float y = H - bot - 34 * u - BH - 14 * u * nefesA; bool son = o.i == o.liste.Count - 1; string gs = L.T("Göster"), gk = o.kisa ? "Maça geç" : son ? "Bitir" : "Geç", gc = L.T(gk);
            if (o.asama > 0) { float gw = Mathf.Max(BH, btn.CalcSize(Ic(gs)).x + 24 * u); if (Button(new Rect(lx, y, gw, BH), "Göster")) M.DersIzle(); }
            float cw = Mathf.Max(BH, btn.CalcSize(Ic(gc)).x + 24 * u); if (Button(new Rect(rx - cw, y, cw, BH), gk)) { if (o.kisa || son) root.OgrGec(); else M.DersGec(); }
        }
        // Skor kutusunun yerinde ders ilerlemesi: bölümün adı ve vuruş başına bir parça (öğrenilen limon, şimdiki beyaz, kalan soluk).
        void DersBaslik(Match M, Rect kr)
        {
            var o = M.ogr; int n1 = o.liste.Count; var g = Rehber.Grup(o.bolum); string ad = L.T(g != null ? g.ad : o.bolum == null && n1 > 1 ? "Temel ders" : "Antrenman"); Shadowed(new Rect(kr.x, kr.y, kr.width, kr.height - 10 * u), ad, Sigdir(Stil(mid, Mathf.RoundToInt(Mathf.Min(18 * fu, (kr.height - 10 * u) * .72f))), ad, kr.width - 12 * u), Color.white);
            int n = o.liste.Count; if (n < 2) return; float bw = kr.width - 24 * u, ara = 3 * u, pw = (bw - ara * (n - 1)) / n;
            for (int i = 0; i < n; i++) Fill(new Rect(kr.x + 12 * u + i * (pw + ara), kr.yMax - 12 * u, pw, 4 * u), i < o.i ? DERS_LIMON : i == o.i ? Color.white : new Color(1, 1, 1, .28f));
        }

        // ---- maç içi koç satırı ----
        string kocYazi, kocDil; Vurus kocV; string kocAnah; Rehber.Iz kocZ;
        void KocCiz(Match M)
        {
            var v = root.Koc; if (v == null || M.ogr != null) return; if (kocV != v || kocDil != L.Dil) { kocV = v; kocDil = L.Dil; kocYazi = L.T(v.ad) + ": " + L.T(v.nasil); }
            float a = Mathf.Clamp01(Mathf.Min((3.2f - root.KocT) / .15f, root.KocT / .3f)), ik = 34 * u, w = rx - lx, tw = w - ik - 30 * u; var st = SarStil(Stil(left, Mathf.RoundToInt(13 * fu), FontStyle.Bold), TextAnchor.MiddleLeft); float th = st.CalcHeight(Ic(kocYazi), tw), h = Mathf.Max(ik + 8 * u, th + 12 * u);
            var r = new Rect(lx, H - bot - 34 * u - 14 * u * nefesA - h, w, h); if (hudKutu == null) HudKutular(); Boya(r, hudKutu, new Color(1, 1, 1, .95f * a));
            Rehber.Iz z; bool ay = M.me.el < 0; string kan = v.jest + (v.capraz ? "/" : "") + (ay ? "!" : ""); if (kocAnah != kan) { kocAnah = kan; kocZ = Rehber.Yol(v.jest, 1, ay); if (v.capraz) Rehber.Egik(kocZ, ay ? 35 : -35); } z = kocZ; JestCiz(z, new Rect(r.x + 8 * u, r.center.y - ik / 2, ik, ik), new Color(DERS_LIMON.r, DERS_LIMON.g, DERS_LIMON.b, a), 3 * u);
            GUI.color = new Color(1, 1, 1, a); GUI.Label(new Rect(r.x + ik + 18 * u, r.y, tw, h), kocYazi, st); GUI.color = Color.white;
        }
        // Hareketin küçük simgesi (koç satırı): yol kutuya sığdırılır, ucunda ok; dokunuşta dolu nokta.
        void JestCiz(Rehber.Iz z, Rect r, Color c, float kal)
        {
            if (z.Sure < 100) { float q = r.width * .3f; Tex(new Rect(r.center.x - q, r.center.y - q, 2 * q, 2 * q), disk, c); Tex(new Rect(r.center.x - r.width / 2, r.center.y - r.width / 2, r.width, r.width), ringK, c); return; }
            float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f; for (int i = 0; i < z.n; i++) { x0 = Mathf.Min(x0, z.x[i]); x1 = Mathf.Max(x1, z.x[i]); y0 = Mathf.Min(y0, z.y[i]); y1 = Mathf.Max(y1, z.y[i]); }
            float k = (r.width - 8 * u) / Mathf.Max(60, Mathf.Max(x1 - x0, y1 - y0)); var o = r.center - new Vector2((x0 + x1) / 2, (y0 + y1) / 2) * k; int ad = Mathf.Max(1, z.n / 14), son = 0; Vector2 on = o + new Vector2(z.x[0], z.y[0]) * k;
            for (int i = ad; ; i += ad) { int j = Mathf.Min(i, z.n - 1); var q = o + new Vector2(z.x[j], z.y[j]) * k; Cizgi(on, q, kal, c); if (j == z.n - 1) { var d = (q - (o + new Vector2(z.x[son], z.y[son]) * k)).normalized; float ang = Mathf.Atan2(d.y, d.x), b = 9 * u; Cizgi(q, q - new Vector2(Mathf.Cos(ang - .6f), Mathf.Sin(ang - .6f)) * b, kal, c); Cizgi(q, q - new Vector2(Mathf.Cos(ang + .6f), Mathf.Sin(ang + .6f)) * b, kal, c); break; } on = q; son = j; }
        }
    }
}
