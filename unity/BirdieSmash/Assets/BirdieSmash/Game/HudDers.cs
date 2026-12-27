// Ders ekranı (2026-12-26, Core/Ders notu): üç basamağın rayı, vuruş kartı, parmağın yolu ve maç içi koç satırı. IMGUI'deki maç
// göstergesinin parçası (Hud). 2026-12-27 (yasin: "öğretici kılavuz çizgileri, info alanı ... modern tasarıma kavuşturalım"): hepsi tek
// yüzey dili (docs/arayuz_tasarim_dili.md §13): dolu lacivert, ince açık kenar, tam yuvarlak uç; kortun çizgileri arkasından okunmaz.
// Yerleşim kuralları:
//   · En üstte, duraklat düğmesiyle aynı boyda ray: İzle, Şimdi sen, Maçtaki gibi. Oyuncunun o an ne yapacağı ilk okunan şey.
//   · Kart yalnız tribün bandında durur; iki oyuncunun ayakları, raketi ve topun düştüğü yer açık kalır (yasin 19 Ara kuralı). Top
//     uçarken kart geri bildirime döner: ne çıktı, tek düzeltme. Aynı yer, göz zaten oraya bakıyor.
//   · "Göster" ve "Geç" altta, smaç gücü çubuğunun üstünde iki köşede: başparmağın kaydırdığı orta alan boş.
//   · Parmağın yolu sahnenin içinde, oyuncunun GERİSİNDE çizilir (KilavuzIz.cs): vuruşu ve ayakları örtmez, gerçek hızıyla akar.
// Kare başı ayırma yok: yol noktaları ve yazılar yalnız vuruş, basamak ya da dil değişince kurulur.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class Hud
    {
        static readonly string[] ASAMA_AD = { "İzle", "Şimdi sen", "Maçtaki gibi" };
        static readonly Color DERS_LIMON = new Color(.788f, .933f, .294f), DERS_ALTIN = new Color(.976f, .824f, .447f), DERS_GOK = new Color(.663f, .839f, 1f);
        static readonly Color DERS_YUZEY = new Color(27 / 255f, 35 / 255f, 64 / 255f, .95f), DERS_KENAR = new Color(1, 1, 1, .12f), DERS_SOLUK = new Color(1, 1, 1, .68f);
        static Texture2D elDoku;

        // İşaret parmağı uzanmış el: beyaz, ince lacivert kenar ve yumuşak gölge (simge seti gibi koddan çizilir, bir kez).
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
                float golge = 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((d - .006f) / .055f)), dis = Mathf.Max(Mathf.Clamp01(.5f - (d - .012f) * N) * .9f, golge * golge * .45f), ic = Mathf.Clamp01(.5f - (d + .002f) * N) * Mathf.Clamp01((cizgi - .006f) * N + .5f);
                var c = Color.Lerp(new Color(.106f, .137f, .25f), Color.white, ic); c.a = Mathf.Max(dis, ic); px[(N - 1 - y) * N + x] = c;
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
        bool DersMerkez(Match M, Vurus v, bool split, out Vector3 w)
        {
            w = split ? Kit.W(M.op.x, M.op.y, 1.1f) : v.servis != null ? Kit.W(M.me.x + M.me.el * .95f, M.me.y, 1.25f) : M.s != null ? Kit.W(M.s.x, M.s.y, M.s.z) : Vector3.zero;
            return root.cam.WorldToScreenPoint(w).z > 0;
        }
        // Çapraz vuruşta izin ekrandaki eğimi: vuruşun kort yönü zeminden ekrana (GameRoot.Yonlu'nun tersi), yani çizilen yön aynen
        // kaydırılınca top o köşeye gider. Düz vuruşta kenardan bakışın küçük eğimi de girer.
        float DersEgim(Match M, Vurus v)
        {
            if (v.servis != null || M.s == null || v.jest == "asagi" || v.jest == "yatay" || v.jest == "v") return 0;
            float k = M.DersYon(); var a = root.cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, 0)); var b = root.cam.WorldToScreenPoint(Kit.W(M.s.x + k * .6f, M.s.y - .6f, 0)); if (a.z <= 0 || b.z <= 0) return 0;
            return Mathf.Clamp(root.NisanEgim(k, Mathf.Atan2(b.x - a.x, Mathf.Max(1, b.y - a.y)) * Mathf.Rad2Deg), -62, 62);
        }
        // Her karede kamera yerleştikten sonra (GameRoot.Update sonu): yol sahnenin içindedir, el simgesi ise göstergede (DersElCiz).
        Rehber.Iz elZ; Vector2 elM; float elEgim, elMs; bool elVar;
        public void DersIzKur(KilavuzIz k)
        {
            elVar = drilVar = false; var M = root.match; if (root.ekran != Ekran.Oyun || root.paused || root.TekrarAktif || M == null || M.ogr == null || M.me == null) { k.Temizle(); return; }
            H = Screen.height; k.Basla(root.cam, Kit.W(M.me.x, M.me.y, 1), root.OyuncuYeri, 1 / 640f); if (M.DersV != null) DersIz(M, k); else DrilIz(M, k); k.Bitir();
        }
        bool DersBasla(KilavuzIz k, Vector3 w, bool rakip = false) { var sp = root.cam.WorldToScreenPoint(w); k.Basla(root.cam, w, rakip ? Kit.W(root.match.op.x, root.match.op.y, 1) : root.OyuncuYeri, 1 / 640f); elM = new Vector2(sp.x, H - sp.y); return sp.z > 0; }
        void DersGoster(KilavuzIz k, Rehber.Iz z, float egim, float ms) { k.Yol(z, egim, ms, 1); if (ms < -9000) return; k.Parmak(z, egim, ms, 1); elZ = z; elEgim = egim; elMs = ms; elVar = true; }

        void DersIz(Match M, KilavuzIz k)
        {
            var o = M.ogr; var v = M.DersV; float simdi = DersSaat; Vector3 w; if (v.nisan) return;   // nişan ölçümü: yol gösterilmez, yalnız hedef parlar
            if (dersYolM != M || dersYolI != o.i || dersYolAsama != o.asama) { dersYolM = M; dersYolI = o.i; dersYolAsama = o.asama; dersYolT = simdi; }
            var G = M.gosteri;
            if (G.Acik && o.asama == 0)
            {
                bool dok = G.jest == "dokun" && v.split; if (!DersMerkezTut(M, v, dok, G, out w) || !DersBasla(k, w, dok)) return; float ms = (G.T - G.once) * 1000;
                if (G.jest != "dokun") DersGoster(k, G.iz, dok || v.split ? 0 : gosteriEgim, ms); else DersDokun(k, ms);
                return;
            }
            // Şimdi sen: top durdu (ya da servis sırası), hayalet el aynı hareketi tekrar tekrar gösterir; oyuncu dokununca çekilir
            if (o.asama == 1)
            {
                bool split = v.split && !M.split; bool servis = v.servis != null && M.s == null && M.svPending == null && !M.between && M.wait <= 0;
                if ((M.s != null && o.dur || servis) && (!v.split || split) && !root.Parmak && DersMerkez(M, v, split, out w) && DersBasla(k, w, split))
                {
                    if (!dersBekler) { dersBekler = true; dersYolT = simdi; } var z = DersYol(M, v.split ? "dokun" : v.jest); float tur = z.Sure + 1500, ms = Ayar.reduce ? -9999 : (simdi - dersYolT) * 1000 % tur - 420;
                    if (!z.Dokunus) DersGoster(k, z, DersEgim(M, v), ms); else DersDokun(k, Ayar.reduce ? 40 : ms);
                }
                else dersBekler = false;
            }
            // Karşılaştırma: tutmayan vuruştan sonra oyuncunun kendi yolu (altın), istenen yol soluk beyaz
            if (o.asama > 0 && !M.dersTuttu && M.dersParmak != null && M.s != null && M.s.from == "me" && !M.s.dead && !v.split && !v.dokun && DersBasla(k, Kit.W(M.s.hx, M.s.hy, M.s.hz)))
            {
                k.Yalniz(DersYol(M, v.jest), 0, .55f); k.Kendi(M.dersParmak);
            }
        }
        // Antrenman görevi: hareket yalnız ilk topta bir kez gösterilir (Core OgrDurdur gösterim topu; serviste ilk servis), sonra oyuncu dener.
        bool drilVar; Rect drilKutu;
        void DrilIz(Match M, KilavuzIz k)
        {
            var o = M.ogr; var a = M.OgrA(); if (a == null || a.bilgi != null || a.drill || a.iz == null || a.dril != null && a.servis != null && o.dene > 0) return;
            if (a.servis != null ? M.s != null || M.svPending != null : !o.dur || M.s == null) { dersBekler = false; return; }
            if (!DersBasla(k, a.servis != null ? Kit.W(M.me.x + M.me.el * .95f, M.me.y, 1.25f) : Kit.W(M.s.x, M.s.y, M.s.z))) return;
            float simdi = DersSaat; if (!dersBekler) { dersBekler = true; dersYolT = simdi; } var z = DersYol(M, a.iz); DersGoster(k, z, 0, Ayar.reduce ? -9999 : (simdi - dersYolT) * 1000 % (z.Sure + 1500) - 420);
            float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f; for (int i = 0; i < z.n; i++) { x0 = Mathf.Min(x0, z.x[i]); x1 = Mathf.Max(x1, z.x[i]); y0 = Mathf.Min(y0, z.y[i]); y1 = Mathf.Max(y1, z.y[i]); }
            drilKutu = Rect.MinMaxRect(elM.x + x0 * RefK, elM.y + y0 * RefK, elM.x + x1 * RefK, elM.y + y1 * RefK); drilVar = true;
        }
        void DersDokun(KilavuzIz k, float ms) { var z = dokunIz ?? (dokunIz = Rehber.Yol("dokun")); k.Dokun(ms, 1); k.Parmak(z, 0, ms, 1); elZ = z; elEgim = 0; elMs = ms; elVar = true; }
        Rehber.Iz dokunIz;
        // El yalnız yaklaşırken ve basılı tutarken görünür; hareket başlayınca .12 sn'de solar: topu ve vuruşu örtmesin, yönü ve hızı iz gösterir.
        const float EL_BOY = 50;
        void DersElCiz()
        {
            if (!elVar || Event.current.type != EventType.Repaint) return; float ms = elMs, K = RefK, a = Mathf.Clamp01((ms + 420) / 200) * (1 - Mathf.Clamp01((ms - elZ.Sure) / 220)) * (1 - Mathf.Clamp01((ms - elZ.bekle - 20) / 120)); if (a <= .01f) return;
            float bas = Mathf.Clamp01((ms + 160) / 160), e = EL_BOY * K * Mathf.Lerp(1.12f, 1, bas), sol = root.match.me.el < 0 ? -1 : 1; var t = elM + KilavuzIz.Nokta(elZ, ms, elEgim) * K;   // solak oyuncuda el de aynalı
            var er = new Rect(t.x - e * (sol > 0 ? .36f : .64f), t.y - e * .10f + (1 - bas) * 10 * K, e, e); var gc = GUI.color; GUI.color = new Color(1, 1, 1, a); GUI.DrawTextureWithTexCoords(er, ElDoku(), sol > 0 ? new Rect(0, 0, 1, 1) : new Rect(1, 0, -1, 1)); GUI.color = gc;
        }
        bool dersBekler; Vector3 gosteriM; float gosteriEgim; Gosteri gosteriG; float gosteriSonT;
        // Gösteri sırasında merkez sabit tutulur: vuruştan sonra top gider, kalkan parmak yerinde sönsün.
        bool DersMerkezTut(Match M, Vurus v, bool split, Gosteri G, out Vector3 m)
        {
            if (gosteriG != G || G.T < gosteriSonT || !G.vurdu) { if (!DersMerkez(M, v, split, out gosteriM)) { m = gosteriM; gosteriSonT = G.T; return false; } gosteriEgim = DersEgim(M, v); gosteriG = G; }
            gosteriSonT = G.T; m = gosteriM; return true;
        }

        // ---- yüzeyler: kart, ray ve düğmeler aynı lacivert; ekran ölçeği değişince yeniden üretilir (Hud.HudKutular gibi) ----
        GUIStyle dersKutu, dersRay, dersHap, dersBant; Texture2D[] dersT; float dersU = -1; int dersH;
        static GUIStyle Dilim(Texture2D t, int b) { var st = new GUIStyle(); st.normal.background = t; st.border = new RectOffset(b, b, b, b); return st; }
        void DersYuzey()
        {
            if (dersT != null && Mathf.Abs(dersU - u) < .001f && dersH == Mathf.RoundToInt(BH) && dersT[0] != null) return; if (dersT != null) foreach (var t in dersT) if (t != null) Destroy(t);
            dersU = u; dersH = Mathf.RoundToInt(BH); int rk = Mathf.Max(4, Mathf.RoundToInt(16 * u)), rr = Mathf.Max(4, dersH / 2 - 2), rh = Mathf.Max(3, Mathf.FloorToInt((BH - 8 * u) / 2) - 2), rb = Mathf.Max(1, Mathf.FloorToInt(4 * u) - 2); float k = Mathf.Max(1, u * .75f);
            dersT = new[] { Ikonlar.Kutu(rk, DERS_YUZEY, DERS_KENAR, k), Ikonlar.Kutu(rr, DERS_YUZEY, DERS_KENAR, k), Ikonlar.Kutu(rh, Color.white, new Color(1, 1, 1, 0), 0), Ikonlar.Kutu(rb, Color.white, new Color(1, 1, 1, 0), 0) };
            dersKutu = Dilim(dersT[0], rk + 2); dersRay = Dilim(dersT[1], rr + 2); dersHap = Dilim(dersT[2], rh + 2); dersBant = Dilim(dersT[3], rb + 2);
        }

        // ---- basamak rayı: İzle · Şimdi sen · Maçtaki gibi ----
        readonly float[] rayX = new float[3], rayW = new float[3]; float hapX, hapW = -1; string rayDil; float rayU = -1, rayEn; Match rayM; int rayI = -1;
        void DersRay(Match M)
        {
            DersYuzey(); var o = M.ogr; float cw = ColW, x = lx, w = rx - BH - 8 * u - lx; if (ColX + cw <= rx - BH - 8 * u) { x = ColX; w = cw; }   // geniş ekranda kartla aynı sütun
            var r = new Rect(x, top, w, BH); Boya(r, dersRay, Color.white); blocks.Add(r); float p = 4 * u, iw = w - 2 * p; var st = TekSatir(Stil(mid, Mathf.RoundToInt(13 * fu)), ref rayStil, ref rayTaban);
            if (rayDil != L.Dil || rayU != fu || rayEn != iw)
            {   // genişlik sözcüğe göre; sığmazsa oranla daralır, yazı kutusuna kadar küçülür (Sigdir)
                rayDil = L.Dil; rayU = fu; rayEn = iw; float top_ = 0; for (int i = 0; i < 3; i++) top_ += rayW[i] = st.CalcSize(Ic(L.T(ASAMA_AD[i]))).x + 12 * u; float bos = (iw - top_) / 3, xx = 0;
                for (int i = 0; i < 3; i++) { rayW[i] = bos >= 0 ? rayW[i] + bos : rayW[i] * iw / top_; rayX[i] = xx; xx += rayW[i]; } hapW = -1;
            }
            int a = Mathf.Clamp(o.asama, 0, 2); if (Event.current.type == EventType.Repaint)
            {
                bool atla = hapW < 0 || Ayar.reduce || rayM != M; rayM = M; float k = atla ? 1 : 1 - Mathf.Exp(-DersKare * 16); hapX = Mathf.Lerp(hapX, rayX[a], k); hapW = Mathf.Lerp(Mathf.Max(0, hapW), rayW[a], k);
                Boya(new Rect(x + p + hapX, top + p, hapW, BH - 2 * p), dersHap, a == 0 ? DERS_GOK : a == 1 ? DERS_LIMON : Color.white);
            }
            for (int i = 0; i < 3; i++)
            {
                string t = L.T(ASAMA_AD[i]); var ir = new Rect(x + p + rayX[i] + 4 * u, top + p, rayW[i] - 8 * u, BH - 2 * p); var s = Sigdir(st, t, ir.width);
                GUI.color = i == a ? A_CTA_MUREKKEP : i < a ? new Color(1, 1, 1, .9f) : DERS_SOLUK; Etk(ir, t, s);
            }
            GUI.color = Color.white;
        }
        // Ray ve düğme yazısı: kalın, ortalı, tek satır, beyaz (renk GUI.color'dan). Yazı boyu değişince yeniden kurulur.
        GUIStyle rayStil, rayTaban, tusStil, tusTaban;
        GUIStyle TekSatir(GUIStyle t, ref GUIStyle s, ref GUIStyle taban) { if (s == null || taban != t) { taban = t; s = new GUIStyle(t) { font = fKalin, wordWrap = false, alignment = TextAnchor.MiddleCenter }; s.normal.textColor = Color.white; } return s; }
        float dersKareT, dersKare; int dersKareNo = -1; float DersKare { get { float s = DersSaat; if (dersKareNo != Time.frameCount) { dersKareNo = Time.frameCount; dersKare = Mathf.Clamp(s - dersKareT, 0, .1f); dersKareT = s; } return dersKare; } }

        // ---- görev rayı (2026-12-27): antrenman görevi, Sonsuz ralli, Serbest antrenman ve bilgi adımları. Solda sayaç, sağda Bitir ----
        // Bitir duraklatın yanında: rayda kalır ki kart kapalıyken de basılsın, başparmağın kaydırdığı altta durup yanlışlıkla basılmasın.
        void GorevRay(Match M)
        {
            DersYuzey(); var o = M.ogr; var a = M.OgrA(); float cw = ColW, x = lx, w = rx - BH - 8 * u - lx, p = 4 * u; if (ColX + cw <= rx - BH - 8 * u) { x = ColX; w = cw; }
            var r = new Rect(x, top, w, BH); Boya(r, dersRay, Color.white); blocks.Add(r); var st = TekSatir(Stil(mid, Mathf.RoundToInt(13 * fu)), ref rayStil, ref rayTaban); float tw = 0;
            if (a != null && o.bitisT <= 0 && !o.bitti)
            {
                string bt = L.T("Bitir"); tw = Mathf.Min(w * .42f, Mathf.Max(BH * 1.3f, st.CalcSize(Ic(bt)).x + 26 * u)); var hr = new Rect(x + w - p - tw, top + p, tw, BH - 2 * p); bool on = root.ekran == Ekran.Oyun && !root.paused;
                bool bas = on && Event.current.type == EventType.Repaint && Input.GetMouseButton(0) && hr.Contains(Event.current.mousePosition); Boya(hr, dersHap, new Color(1, 1, 1, bas ? .3f : .16f)); Etk(new Rect(hr.x + 8 * u, hr.y, tw - 16 * u, hr.height), bt, Sigdir(st, bt, tw - 16 * u));
                if (on && GUI.Button(new Rect(hr.x - p, top, tw + 2 * p, BH), GUIContent.none, GUIStyle.none)) { DugmeSes("pop"); Olcum.Dugme("Bitir", null); root.OgrGec(); }
                tw += p;
            }
            bool goster = drilVar && a != null && a.dril != null, rekor = a != null && a.dril == Sonsuz.Tanim && GameRoot.SonsuzRekor > 0 && o.isabet > GameRoot.SonsuzRekor; if (a != null) OgrYazi(o, a);
            string t = goster ? L.T("Böyle kaydır, sonra sen dene") : a == null || a.bilgi != null ? L.T("Antrenman") : a.dril == Sonsuz.SerbestTanim ? L.T(a.bas) : ogrSayac; var yr = new Rect(x + 14 * u, top + p, w - tw - 24 * u, BH - 2 * p);
            GUI.color = goster ? DERS_GOK : rekor ? DERS_LIMON : Color.white; Etk(yr, t, SigdirSar(st, t, yr.width)); GUI.color = Color.white;   // uzun dilde (ms, 320) iki satır, kesilmez
        }
        // Büyük vuruş halkası gösterimde yok: el, top ve raket açık görünsün. Derste yalnız "Maçtaki gibi", görevde gösterim bitince.
        public static bool VurusHalkasi(Match M) { return M.ogr == null || (M.DersV != null ? M.ogr.asama == 2 : !M.ogr.dur); }
        // Kartın tarif satırı 15 (açıklama rolü). Tek kelime alt satıra düşecekse 14'te tek satırda kalır; ona da sığmayan 15'te sarar.
        GUIStyle KartYazi(string t, float w)
        {
            var b15 = Stil(left, Mathf.RoundToInt(15 * fu)); if (b15.CalcSize(Ic(t)).x > w - 4 * u) { var b14 = Stil(left, Mathf.RoundToInt(14 * fu)); if (b14.CalcSize(Ic(t)).x <= w - 4 * u) return SarStil(b14, TextAnchor.UpperLeft); }
            return SarStil(b15, TextAnchor.UpperLeft);
        }
        // Kart içi yuvarlak düğme: görünen disk 30 birim, dokunma alanı BH (≥ 44 pt).
        bool KartDugme(Vector2 c, string t, string ad)
        {
            float R = 15 * u; var r = new Rect(c.x - BH / 2, c.y - BH / 2, BH, BH); blocks.Add(r); bool bas = Event.current.type == EventType.Repaint && Input.GetMouseButton(0) && r.Contains(Event.current.mousePosition);
            Tex(new Rect(c.x - R, c.y - R, 2 * R, 2 * R), disk, new Color(1, 1, 1, bas ? .3f : .16f)); Etk(new Rect(c.x - R, c.y - R, 2 * R, 2 * R), t, TekSatir(Stil(mid, Mathf.RoundToInt(15 * u)), ref simStil, ref simTaban));
            bool b = GUI.Button(r, GUIContent.none, GUIStyle.none); if (b) { DugmeSes("pop"); Olcum.Dugme(ad, null); } return b;
        }
        GUIStyle simStil, simTaban;
        // Kart kapalıyken sağ kenarda duran tek "i" (duraklatla aynı disk).
        bool KenarBilgi(float x, float y)
        {
            var r = new Rect(x, y, BH, BH); blocks.Add(r); Tex(r, disk, DERS_YUZEY); Tex(r, ringK, DERS_KENAR); Etk(r, "i", TekSatir(Stil(mid, Mathf.RoundToInt(17 * u)), ref kenStil, ref kenTaban));
            bool b = GUI.Button(r, GUIContent.none, GUIStyle.none); if (b) { DugmeSes("pop"); Olcum.Dugme("i", null); } return b;
        }
        GUIStyle kenStil, kenTaban;
        // Dersin bölümü ve kaçıncı vuruş ("Arka saha · 1/3"); tek vuruşluk derste null. sayi: yalnız "1/3".
        string DersBolum(Training o, out string sayi)
        {
            int n = 0, k = 0; for (int i = 0; i < o.liste.Count; i++) if (o.liste[i].v != null) { n++; if (i <= o.i) k++; }
            var g = Rehber.Grup(o.bolum); string ba = g != null ? L.T(g.ad) : o.bolum == null && n > 1 ? L.T("Temel ders") : null; sayi = n > 1 ? k + "/" + n : null; return n > 1 ? (ba != null ? ba + " · " : "") + sayi : null;
        }
        // Duraklat ekranının satırı: "Smaç · Arka saha · 1/3 · Şimdi sen".
        string DersYeri(Match M)
        {
            var a = M.OgrA(); if (a == null) return L.T("Antrenman"); string s, b = DersBolum(M.ogr, out s); if (a.v == null) return L.T(a.bas);
            return L.T(a.v.ad) + (b != null ? " · " + b : "") + " · " + L.T(ASAMA_AD[Mathf.Clamp(M.ogr.asama, 0, 2)]);
        }

        // ---- vuruş kartı ----
        string dkAd, dkNasil, dkDil, dkBolum, dkSon, dkIpucu; Vurus dkV; int dkNo = -1, dkI = -1; float dkT = -9; bool dkOk; float dkSp = -1, dkIzHiz; Rehber.Iz dkIz;
        float DersKart(Match M, float y)
        {
            DersYuzey(); y = top + BH + 8 * u; var o = M.ogr; var v = M.DersV; float w = ColW, x = ColX, pay = 16 * u, iw = w - 2 * pay, simdi = DersSaat;
            if (dkM != M) { dkM = M; dkV = null; dkOk = false; dkT = dkBitT = dkMesajT = -9; }   // yeni ders: eski dersin sonucu ve sözü kalmasın
            if (dkV != v || dkDil != L.Dil || dkI != o.i)
            {
                if (dkV != null && dkV != v && dkOk && simdi - dkT < 6 && o.asama == 0) { dkBit = "✓ " + L.T(dkV.ad); dkBitT = simdi; }   // vuruş öğrenildi: yeni vuruş gelmeden kısa bir an adı ve "Öğrendin"
                dkV = v; dkDil = L.Dil; dkI = o.i; dkAd = L.T(v.ad); dkNasil = L.T(v.nasil); dkBolum = DersBolum(o, out dkSayi); dkTop = -1;
            }
            if (v.nisan && dkTop != o.n) { dkTop = o.n; dkSayi = dkBolum = Mathf.Min(o.n + 1, Match.NISAN_TOP) + "/" + Match.NISAN_TOP; }
            if (dkNo != M.dersNo) { dkNo = M.dersNo; if (M.dersSonuc != null && o.asama > 0) { dkT = simdi; dkOk = M.dersTuttu; dkSp = M.dersSonuc.tap || M.dersSonuc.tip == "block" ? -1 : M.dersSonuc.sp; dkSon = (dkOk ? "✓ " : "✗ ") + L.T(dkOk ? v.ad : Rehber.Cikan(M.dersSonuc)); dkIpucu = M.dersIpucu != null ? L.T(M.dersIpucu) : null; } }
            bool sonuc = o.asama > 0 && simdi - dkT < 2.6f && !(v.nisan && dkOk), bit = !sonuc && o.asama == 0 && simdi - dkBitT < 1.5f;
            var bs = Stil(leftB, Mathf.RoundToInt(17 * fu)); var cs = Stil(left, Mathf.RoundToInt(13 * fu));
            string ikinci = bit ? L.T("Öğrendin") : simdi - dkMesajT < 2.4f ? dkMesaj : sonuc ? dkIpucu ?? L.T(o.asama == 2 || M.dersTuttu ? "Tam istenen vuruş" : v.nasil) : dkNasil; var ys = KartYazi(ikinci, iw); float b = Mathf.Max(1, fu / u), h1 = 26 * u * b, h2 = ys.CalcHeight(Ic(ikinci), iw), hb = Rehber.HizAralik(v) != null ? 22 * u * b : 0, h = 8 * u + h1 + h2 + hb + 8 * u;
            var r = new Rect(x, y, w, h); Boya(r, dersKutu, Color.white); blocks.Add(r);
            float yy = y + 8 * u; string sag = dkBolum; float sw = sag != null ? cs.CalcSize(Ic(sag)).x + 2 : 0; if (sag != null && sw > iw * .5f - 8 * u || sag != null && bs.CalcSize(Ic(dkAd)).x > iw - sw - 10 * u) { sag = dkSayi; sw = cs.CalcSize(Ic(sag)).x + 2; }
            if (bit) SimgeliYaz(new Rect(x + pay, yy, iw, h1), dkBit, Sigdir(bs, dkBit, iw - 26 * u), DERS_LIMON);
            else if (sonuc) SimgeliYaz(new Rect(x + pay, yy, iw, h1), dkSon, Sigdir(bs, dkSon, iw - 26 * u), dkOk ? DERS_LIMON : DERS_ALTIN);
            else
            {
                Etk(new Rect(x + pay, yy, iw - sw - 8 * u, h1), dkAd, Sigdir(bs, dkAd, iw - sw - 10 * u));
                if (sag != null) { GUI.color = DERS_SOLUK; Etk(new Rect(x + w - pay - sw, yy + 4 * u * b, sw, h1), sag, cs); GUI.color = Color.white; }
            }
            yy += h1; GUI.Label(new Rect(x + pay, yy, iw, h2), ikinci, ys); yy += h2;
            if (hb > 0) DersHiz(M, v, x + pay, yy + 4 * u, iw, hb - 4 * u, sonuc);
            DersDugme(M);
            return y + h + 8 * u;
        }
        static readonly string[] HIZ_AD = { "Yavaş", "Orta", "Hızlı" }; string hizDil; float hizFu, hizW;
        // Sayının sözü ("Güzel! Şimdi maçtaki gibi", "Bir de duran topta dene") kartın ikinci satırında.
        Match dkM; string dkMesaj; float dkMesajT = -9; public void DersMesaj(string t) { if (string.IsNullOrEmpty(t)) return; dkMesaj = L.Cumle(t); dkMesajT = DersSaat; }
        int dkTop = -1; string dkSayi, dkBit; float topuz = -1, dkBitT = -9;
        // Hız göstergesi: ince ray, vuruşun hedef bölgesi limon; topuz parmağın (gösterirken öğretmenin, kaydırırken senin) hızı.
        void DersHiz(Match M, Vurus v, float bx, float y, float bw, float sh, bool sonuc)
        {
            float igne = -1; string tip; float sp;
            if (M.ogr.asama == 0) { var G = M.gosteri; if (G.Acik && !v.split && !G.iz.Dokunus) { float ms = (G.T - G.once) * 1000; if (ms > G.iz.bekle && ms < G.iz.Sure + 700) { if (dkIz != G.iz) { dkIz = G.iz; dkIzHiz = Rehber.Girdi(G.iz, 40).speed / M.hizK; } igne = dkIzHiz; } } }
            else if (root.Parmak) { root.CanliOkuma(out tip, out sp); if (sp > .05f) igne = sp; } else if (sonuc) igne = dkSp;
            var ar = Rehber.HizAralik(v); HizRay(ar[0], ar[1], Rehber.HizSinir(v), igne, bx, y, bw, sh);
        }
        // Dersin ve antrenman görevinin ortak hız rayı. a..b hedef hız, sinir bölge eşikleri (adı bulmak için), igne < 0 topuz yok.
        void HizRay(float a, float b, float[] sinir, float igne, float bx, float y, float bw, float sh)
        {
            // Hedefin adı rayın sağında: üç ad ayrı satır tutmasın, kart kısa kalsın ve rakibin başı görünsün. Yer en uzun ada göre, ders içinde kıpırdamaz.
            float h = 8 * u, mx = Match.OGR_MAX; b = Mathf.Min(b, mx); var st = Stil(leftB, Mathf.RoundToInt(13 * fu)); if (hizDil != L.Dil || hizFu != fu) { hizDil = L.Dil; hizFu = fu; hizW = 0; foreach (var s in HIZ_AD) hizW = Mathf.Max(hizW, st.CalcSize(Ic(L.T(s))).x + 2); }
            float lw = Mathf.Min(hizW, bw * .4f), tam = bw; bw -= lw + 12 * u; float hd = (a + b) / 2; int no = 0; while (no < sinir.Length && hd > sinir[no]) no++; string ad = L.T(HIZ_AD[sinir.Length == 1 && no == 1 ? 2 : no]);
            float ly = st.CalcSize(Ic(ad)).y; GUI.color = DERS_LIMON; Etk(new Rect(bx + tam - lw, y + (sh - ly) / 2, lw, ly), ad, Sigdir(st, ad, lw)); GUI.color = Color.white; y += (sh - h) / 2;
            Boya(new Rect(bx, y, bw, h), dersBant, new Color(1, 1, 1, .18f)); float a0 = bx + bw * a / mx, a1 = bx + bw * b / mx; Boya(new Rect(a0, y, a1 - a0, h), dersBant, DERS_LIMON);
            if (Event.current.type != EventType.Repaint) return; if (igne < 0) { topuz = -1; return; }
            topuz = topuz < 0 ? (Ayar.reduce ? igne : 0) : topuz; topuz = Ayar.reduce ? igne : Mathf.Lerp(topuz, igne, 1 - Mathf.Exp(-DersKare * 22));
            float ix = Mathf.Clamp(bx + bw * Mathf.Min(topuz, mx) / mx, bx + 5 * u, bx + bw - 5 * u), cy = y + h / 2, R = 9 * u, r2 = 6.5f * u; Tex(new Rect(ix - R, cy - R, 2 * R, 2 * R), disk, new Color(27 / 255f, 35 / 255f, 64 / 255f, 1)); Tex(new Rect(ix - r2, cy - r2, 2 * r2, 2 * r2), disk, Color.white);
        }
        // İlk açılışta sağdaki düğme bütün dersi geçer ("Maça geç"); menüdeki derste yalnız bu vuruşu, son vuruşta dersi bitirir.
        void DersDugme(Match M)
        {
            var o = M.ogr; if (o.bitisT > 0 || o.bitti) return; float y = H - bot - 34 * u - BH - 14 * u * nefesA; bool son = o.i == o.liste.Count - 1; string gk = o.kisa ? "Maça geç" : son ? "Bitir" : "Geç";
            if (o.asama > 0 && !M.DersV.nisan && DersTus(lx, y, "Göster", false)) M.DersIzle();
            if (DersTus(rx, y, gk, true)) { if (o.kisa || son) root.OgrGec(); else M.DersGec(); }
        }
        // Hap düğme: ray ve duraklatla aynı yüzey. x: soldakinde sol kenar, sağdakinde sağ kenar.
        bool DersTus(float x, float y, string t, bool sagda)
        {
            var st = TekSatir(Stil(mid, Mathf.RoundToInt(15 * fu)), ref tusStil, ref tusTaban); string m = L.T(t); float w = Mathf.Min((rx - lx) * .48f, Mathf.Max(BH * 1.5f, st.CalcSize(Ic(m)).x + 40 * u)); var r = new Rect(sagda ? x - w : x, y, w, BH); blocks.Add(r);
            bool bas = Event.current.type == EventType.Repaint && Input.GetMouseButton(0) && r.Contains(Event.current.mousePosition); Boya(r, dersRay, Color.white); if (bas) Boya(new Rect(r.x + 4 * u, r.y + 4 * u, r.width - 8 * u, r.height - 8 * u), dersHap, new Color(1, 1, 1, .16f));
            Etk(new Rect(r.x + 8 * u, r.y, r.width - 16 * u, r.height), m, Sigdir(st, m, r.width - 16 * u)); bool b = GUI.Button(r, GUIContent.none, GUIStyle.none); if (b) { DugmeSes("pop"); Olcum.Dugme(L.Kaynak(t), null); } return b;
        }

        // ---- maç içi koç satırı ----
        string kocYazi, kocDil; Vurus kocV; Rehber.Iz kocZ;
        void KocCiz(Match M)
        {
            var v = root.Koc; if (v == null || M.ogr != null) return; if (M.s == null && !M.between && M.svPending == null) return;   /* servis şeridi aynı yerde */ if (kocV != v || kocDil != L.Dil) { kocV = v; kocDil = L.Dil; bool ay = M.me.el < 0; kocZ = Rehber.Yol(v.jest, 1, ay); if (v.capraz) Rehber.Egik(kocZ, ay ? 35 : -35); kocYazi = L.T(v.ad) + ": " + L.T(v.nasil); }
            float a = Mathf.Clamp01(Mathf.Min((3.2f - root.KocT) / .15f, root.KocT / .3f)), ik = 34 * u, w = rx - lx, tw = w - ik - 30 * u; var st = SarStil(Stil(left, Mathf.RoundToInt(13 * fu), FontStyle.Bold), TextAnchor.MiddleLeft); float th = st.CalcHeight(Ic(kocYazi), tw), h = Mathf.Max(ik + 8 * u, th + 12 * u);
            var r = new Rect(lx, H - bot - 34 * u - 14 * u * nefesA - h, w, h); DersYuzey(); Boya(r, dersKutu, new Color(1, 1, 1, a));
            JestCiz(kocZ, new Rect(r.x + 8 * u, r.center.y - ik / 2, ik, ik), new Color(DERS_LIMON.r, DERS_LIMON.g, DERS_LIMON.b, a));
            GUI.color = new Color(1, 1, 1, a); GUI.Label(new Rect(r.x + ik + 18 * u, r.y, tw, h), kocYazi, st); GUI.color = Color.white;
        }
        // Hareketin küçük simgesi (koç satırı): yol kutuya sığdırılır, ucunda ok; dokunuşta dolu nokta ve halka. Bir kez dokuya çizilir:
        // ekranda parça parça dikdörtgen yerine tek pürüzsüz çizgi (2026-12-27), kare başına tek çizim.
        Texture2D jestDoku; Rehber.Iz jestZ;
        void JestCiz(Rehber.Iz z, Rect r, Color c)
        {
            if (jestDoku == null || jestZ != z) { if (jestDoku != null) Destroy(jestDoku); jestZ = z; jestDoku = JestDoku(z); } Tex(r, jestDoku, c);
        }
        static Texture2D JestDoku(Rehber.Iz z)
        {
            const int N = 96; const float K = 4.6f; var px = new Color32[N * N]; var p = new List<Vector2>(); bool nokta = z.Dokunus; Vector2 o1 = Vector2.zero, o2 = Vector2.zero, uc = Vector2.zero, orta = new Vector2(N / 2f, N / 2f);
            if (!nokta)
            {
                float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f; for (int i = 0; i < z.n; i++) { x0 = Mathf.Min(x0, z.x[i]); x1 = Mathf.Max(x1, z.x[i]); y0 = Mathf.Min(y0, z.y[i]); y1 = Mathf.Max(y1, z.y[i]); }
                float k = (N - 26) / Mathf.Max(60, Mathf.Max(x1 - x0, y1 - y0)); int ad = Mathf.Max(1, z.n / 16); for (int i = 0; ; i += ad) { int j = Mathf.Min(i, z.n - 1); p.Add(orta + new Vector2(z.x[j] - (x0 + x1) / 2, z.y[j] - (y0 + y1) / 2) * k); if (j == z.n - 1) break; }
                uc = p[p.Count - 1]; var d = (uc - p[Mathf.Max(0, p.Count - 3)]).normalized; float a = Mathf.Atan2(d.y, d.x); o1 = uc - new Vector2(Mathf.Cos(a - .7f), Mathf.Sin(a - .7f)) * 24; o2 = uc - new Vector2(Mathf.Cos(a + .7f), Mathf.Sin(a + .7f)) * 24;
            }
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                var q = new Vector2(x + .5f, N - y - .5f); float m = 1e9f; if (nokta) { float R = (q - orta).magnitude; m = Mathf.Min(R - 20, Mathf.Abs(R - 38) - 3.4f); }
                else { for (int i = 1; i < p.Count; i++) m = Mathf.Min(m, Kapsul(q, p[i - 1], p[i], K)); m = Mathf.Min(m, Mathf.Min(Kapsul(q, uc, o1, K), Kapsul(q, uc, o2, K))); }
                px[y * N + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(.5f - m) * 255));
            }
            var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "ders_jest", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave }; t.SetPixels32(px); t.Apply(true, true); return t;
        }
    }
}
