// Maç sonu yayın bandı (2026-12-27, yasin: "maç sonu sevinç ve sonuç ekranı arasındaki geçişi iyileştirmemiz lazım", üç önizlemeden
// "Yayın bandı olsun"). Önce kart, başlık, skor ve düğmeler .45 sn'de tek parça geliyordu; düğme de ödüller sayılırken 2,25 sn basılmıyordu.
// Şimdi sıra televizyon yayınındaki gibi:
//  1 Bant      sevinç sürerken skor alt bantta soldan kayar (BANT_T), üstünde sonucun adı (GALİBİYET, ŞAMPİYON, BU SEFER RAKİP ALDI).
//              Galibiyette son sayı bandın üstünde işler (BANT_SAYI): 10 → 11.
//  2 Açılış    kart AYNI banttan açılır: bandın üst kenarı kartın yerine çıkar, altı ekranın dibine iner, skor kesilmeden kendi satırına oturur.
//              Kamera aynı eğride geri çekilir (ZaferKurgu.Gecis). Sonucun adı bantta söner, yukarıda oyuncunun arkasında belirir.
//  3 Satırlar  ödül kutusu, büyük düğme ve bağlantılar bandın altından sırayla açılır (SATIR_*), sonra Tüy ve XP sayar.
//  Kayıp       aynı dil, sakin: bant orkide, yaylanma yok, kamera yayın açısında; kort kısılır, senin oyuncun soluklanır.
// Dokunan beklemez: büyük düğme geldiği andan basılır (ödül zaten cüzdanda); yalnız seviye ya da lig atlandıysa ilk dokunuş o anı gösterir.
// Bant gelmeden geçen (dokunuş) ya da bantsız biten maçta (hükmen, antrenman) zemin eskisi gibi alttan kayar. Hareketi azaltta kayma yok, .2 sn solma.
// Başlık iki yerde çizilebilir: kahraman düzeninde sahnede, oyuncunun hemen arkasında (Birdie/SahneYazi, derinlik sınamalı: raket yazının önünden
// geçer, eskiden yazının altında karışıyordu); gölgelendirici yoksa ya da iki satırsa IMGUI'de.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class Hud
    {
        const float BANT_T = .95f, BANT_T_KAYIP = .5f, BANT_GEL = .5f, BANT_SAYI = .5f, KIL_T = .6f;   // KIL_T: düğmeler yerine oturmadan basılmaz
        const float SATIR_YILDIZ = .3f, SATIR_KUTU = .28f, SATIR_CTA = .36f, SATIR_IKINCIL = .42f, SATIR_ALT = .46f;
        static readonly Color BANT_YAZI = Kit.Hex("#141A08");
        bool bantAcik, bantIsindi; float bantV, bantV0; float bTop, bAlt, bX0, bX1, bEg, bSkY, bS = 1; GUIStyle bSkor, bAd, bSek; float bStS = -1, bStK = -1; string bStDil;
        bool kayipTam, kayipIp;   // kayıp kartı bu açılışta tam ekran mı (sahneye yer yok) · ipucu satırı sığıyor mu

        static float Yay(float t, float f, float z) { if (t <= 0) return 0; float w = 2 * Mathf.PI * f, d = w * Mathf.Sqrt(1 - z * z); return 1 - Mathf.Exp(-z * w * t) * (Mathf.Cos(d * t) + z * w / d * Mathf.Sin(d * t)); }
        static float Bes(float u) { u = 1 - Mathf.Clamp01(u); return 1 - u * u * u * u * u; }
        // Eğik kenar: sağ altı dolu üçgen, bandın kenar boyunda bir kez üretilir. Ters köşe aynı dokunun 180° dönüğü.
        Texture2D egikT; int egikW, egikH;
        Texture2D EgikKenar(int w, int h)
        {
            if (egikT != null && egikW == w && egikH == h) return egikT; if (egikT != null) Destroy(egikT); egikW = w; egikH = h;
            egikT = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; var px = new Color32[w * h]; float n = Mathf.Sqrt(w * w + h * h);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(((x + .5f) * h - (y + .5f) * w) / n + .5f)));   // y dokuda aşağıdan
            egikT.SetPixels32(px); egikT.Apply(false, true); return egikT;
        }
        // Üst kenarı sağa kaymış paralelkenar (yayın bandının eğimi): x0/x1 alt sol ve üst sağ uç.
        void EgikBant(float x0, float x1, float y0, float y1, float eg, Color c)
        {
            if (Event.current.type != EventType.Repaint || y1 <= y0) return; x0 = Mathf.Round(x0); x1 = Mathf.Round(x1); y0 = Mathf.Round(y0); y1 = Mathf.Round(y1); eg = Mathf.Round(eg);
            if (eg < 1) { Fill(new Rect(x0, y0, x1 - x0, y1 - y0), c); return; }
            var t = egikT != null ? egikT : EgikKenar(Mathf.Clamp(Mathf.RoundToInt(eg), 4, 256), Mathf.Clamp(Mathf.RoundToInt(y1 - y0), 8, 512)); var o = GUI.color; GUI.color = c;
            GUI.DrawTextureWithTexCoords(new Rect(x0, y0, eg, y1 - y0), t, new Rect(0, 0, 1, 1)); GUI.DrawTextureWithTexCoords(new Rect(x1 - eg, y0, eg, y1 - y0), t, new Rect(1, 1, -1, -1));
            GUI.color = o; Fill(new Rect(x0 + eg, y0, x1 - x0 - 2 * eg, y1 - y0), c);
        }
        Color BantRenk(bool won) { return !won ? A_MERCAN : (root.ekran == Ekran.Bitti ? root.bittiSampiyon : root.SonSampiyon) ? A_ALTIN : A_LIMON; }
        void BantOlc(Match M)
        {
            float s = Mathf.Min(W / 390f, H / 844f), kt = W / H < .62f ? Mathf.Max(s, 11f / 12f * W / 375f) : s, k = kt * Ayar.YaziK; bS = s;
            if (bSkor == null || Mathf.Abs(bStS - s) > .001f || Mathf.Abs(bStK - k) > .001f || bStDil != Ayar.dil)
            {
                FontYukle(); Ikonlar.Hazirla(); bStS = s; bStK = k; bStDil = Ayar.dil; bSkor = AStil(fBaslik, 50 * k, TextAnchor.MiddleCenter, false); bAd = AStil(fEkstra, 12 * k, TextAnchor.UpperCenter, false); bSek = AStil(fBaslik, 29 * k, TextAnchor.MiddleCenter, false);
            }
            float h = Mathf.Max(36 * s, bSkor.CalcHeight(Ic("0"), 200)) + 3 * s + bAd.CalcHeight(Ic("S"), 100), pay = 6 * s, bw = Mathf.Min(rx - lx + 4 * u, 420 * s); bEg = 23 * s;
            bAlt = Mathf.Round(Mathf.Min(H * .926f, H - bot - 8 * s)); bTop = Mathf.Round(bAlt - h - 2 * pay); bSkY = bTop + pay; bX0 = (W - bw) / 2; bX1 = bX0 + bw;
            BantUst = (bTop - 3 * s - 37 * s) / H; EgikKenar(Mathf.Max(4, Mathf.RoundToInt(bEg)), Mathf.Max(8, Mathf.RoundToInt(bAlt - bTop)));
        }
        public float BantUst { get; private set; }   // ad etiketinin üst kenarı, ekranın üstünden oran (GameRoot.ZaferKamera; 0: daha ölçülmedi)
        // Skor satırı: halka + sayı – sayı + halka, adlar altında. Bantta ve kartta aynı çizim. pop: soldaki sayının büyümesi. Dönen: satırın boyu.
        float SkorSatir(Match M, int ben, float y, float s, float f, GUIStyle ss, GUIStyle sa, float al, float pop)
        {
            string a = Sayi(ben), b = Sayi(M.sc[1]); float aw = ss.CalcSize(Ic(Sayi(M.sc[0]))).x, bw = ss.CalcSize(Ic(b)).x, dw = 30 * s, gp = 12 * s;
            float tw = f + gp + aw + dw + bw + gp + f, cx = W / 2 - tw / 2, sh = Mathf.Max(f, ss.CalcHeight(Ic(a), 200));
            Yuz(new Rect(cx, y + (sh - f) / 2, f, f), A_LIMON, al, false); cx += f + gp; var ar = new Rect(cx, y, aw, sh); var m = GUI.matrix; if (pop > .001f) GUIUtility.ScaleAroundPivot(new Vector2(1 + pop, 1 + pop), ar.center);
            Yaz(ar, a, ss, A_LIMON, al); GUI.matrix = m; cx += aw; Yaz(new Rect(cx, y, dw, sh), "–", ss, A_SOLUK, al); cx += dw;
            Yaz(new Rect(cx, y, bw, sh), b, ss, A_YAZI, al); cx += bw + gp; Yuz(new Rect(cx, y + (sh - f) / 2, f, f), A_MERCAN, al, true);
            float nx0 = W / 2 - tw / 2, ah = sa.CalcHeight(Ic("S"), 100);
            Yaz(new Rect(nx0 - 20 * s, y + sh + 3 * s, f + 40 * s, ah), L.T("Sen"), sa, A_LIMON, al);   // kişi adı büyük harfe çevrilmez ("Mika" → "MİKA" yanlış okunuyordu); "Sen" de yanında aynı yazılır
            Yaz(new Rect(cx - 30 * s, y + sh + 3 * s, f + 60 * s, ah), M.RakipAd(false), sa, A_SOLUK, al);
            return sh + ah;
        }
        // Maç bitti, kart daha gelmedi: bant. Ölçü ve harfler yakın çekime kesilen karede hazırlanır (bant kayarken iş kalmasın).
        void BantMac(Match M)
        {
            float t = root.SonT; if (t < 0) { bantAcik = bantIsindi = false; return; }
            bool won = M.sc[0] > M.sc[1]; float t0 = Ayar.reduce ? ZaferKurgu.KES : won || root.RakipZafer ? BANT_T : BANT_T_KAYIP;
            if (t > .1f) BantOlc(M); if (t < ZaferKurgu.KES) { bantAcik = false; return; }   // ölçü kesmeden önce hazır: kamera ayakları bandın üstüne koyar (BantUst)
            if (!bantIsindi && Event.current.type == EventType.Repaint)
            {
                bantIsindi = true; if (portreBen == null) portreBen = Portre.BenimHazir(); if (portreRk == null) portreRk = Portre.RakipMacHazir(M.stil);
                var gm = GUI.matrix; GUI.matrix = Matrix4x4.Translate(new Vector3(0, H * 3, 0)) * gm; BantCiz(M, won, 9, 1); GUI.matrix = gm; if (won) BaslikIsit(BuyukO(root.SonBaslik(true)));
            }
            bantV = t - t0; if (bantV < 0) { bantAcik = false; return; }
            bantAcik = true; BantCiz(M, won, bantV, 1); if (root.DansGecAcik) DansGecYaz();
        }
        // 2026-12-01 (yasin: "kaybeden geçebilmeli 1 2 sn sonra"): online maç sonunda rakibin dansı izlenirken, 1,5 sn sonra. Bandın etiketinin üstünde,
        // koşu ipucuyla aynı kutu; dokunma alanı tüm ekran.
        void DansGecYaz()
        {
            string gp = L.T("Geçmek için dokun"); var gst = Sigdir(Stil(small, Mathf.RoundToInt(12 * fu), FontStyle.Bold), gp, rx - lx); var gsz = gst.CalcSize(Ic(gp)); float gw = Mathf.Min(rx - lx, gsz.x + 20 * u), y = bTop - 40 * bS - gsz.y - 16 * u; if (hudKutu == null) HudKutular();
            Boya(new Rect((lx + rx - gw) / 2, y, gw, gsz.y + 8 * u), hudKutu, Color.white); Shadowed(new Rect(lx, y + 3 * u, rx - lx, gsz.y + 2 * u), gp, gst, Color.white);
        }
        bool bantSayi;
        void BantCiz(Match M, bool won, float v, float al)
        {
            bool rm = Ayar.reduce; float q = BantYer(won, v), dx = (1 - q) * -(bX1 + 20 * bS); if (rm) al *= Mathf.Clamp01(v / .2f);
            var m = GUI.matrix; GUI.matrix = Matrix4x4.Translate(new Vector3(dx, 0, 0)) * m; var rk = BantRenk(won);
            EgikBant(bX0, bX1, bTop, bAlt, bEg, new Color(A_INK.r, A_INK.g, A_INK.b, .95f * al)); BantCizgi(bX0, bX1, bTop, bEg, new Color(rk.r, rk.g, rk.b, al));
            bool sayi = !won || rm || v >= BANT_SAYI; float vp = v - BANT_SAYI;
            SkorSatir(M, sayi ? M.sc[0] : Mathf.Max(0, M.sc[0] - 1), bSkY, bS, 36 * bS, bSkor, bAd, al, won && !rm && vp > 0 && vp < .8f ? .3f * Mathf.Exp(-9 * vp) : 0);
            GUI.matrix = m; BantSekme(BuyukO(root.ekran == Ekran.Bitti ? root.bittiBas : root.SonBaslik(won)), rk, v, al, bTop);
            if (Event.current.type == EventType.Repaint && m.isIdentity) { if (won && !rm && sayi && !bantSayi) Yerel.Hap("tick"); bantSayi = sayi; }
        }
        static float BantYer(bool won, float v) { return Ayar.reduce ? 1 : won ? Mathf.Min(1.012f, Yay(v, 2.4f, .8f)) : Bes(v / BANT_GEL); }
        void BantCizgi(float x0, float x1, float y, float eg, Color c) { float h = Mathf.Max(2, Mathf.Round(3 * bS)); Fill(new Rect(Mathf.Round(x0 + eg), y - h, Mathf.Round(x1 - x0 - eg), h), c); }
        // Bandın üstündeki ad etiketi: bandın renginde, ondan biraz sonra gelir.
        void BantSekme(string ad, Color rk, float v, float al, float yu)
        {
            v -= .12f; if (string.IsNullOrEmpty(ad) || al <= 0 || v <= 0 && !Ayar.reduce) return; float q = Ayar.reduce ? 1 : Bes(v / .42f), h = 37 * bS, eg = h * .3f; var st = Sigdir(bSek, ad, bX1 - bX0 - 96 * bS); float tw = st.CalcSize(Ic(ad)).x;
            float x = bX0 + bEg - 3 * bS - (1 - q) * (tw + bX0 + 80 * bS), y1 = yu - Mathf.Max(2, Mathf.Round(3 * bS)), w = tw + 34 * bS + eg; EgikBant(x, x + w, y1 - h, y1, eg, new Color(rk.r, rk.g, rk.b, al));
            Yaz(new Rect(x + eg / 2, y1 - h, w - eg, h), ad, st, BANT_YAZI, al);
        }

        // ---- kartın açılışı ----
        // Zemin: bant varsa ondan açılır, yoksa alttan kayar. yh: üst kenarın varacağı yer, gz: üstündeki yumuşak geçiş.
        void ZeminAc(Match M, float yh, float gz, float t, float g, bool rm, float al)
        {
            bool won = M.sc[0] > M.sc[1]; const float A = .985f;   // .94'te dar bantta kartın arkasında kalan ayakkabılar hayalet gibi görünüyordu (şampiyonluk kartı)
            if (rm && bantAcik && al < 1) BantCiz(M, won, 9, 1 - al);
            bool bnt = bantAcik && !rm && g < 1; float a = A * (rm ? al : 1), y = Mathf.Round(bnt ? Mathf.LerpUnclamped(bTop, yh, g) : yh + (rm ? 0 : (H - yh + 90 * bS) * (1 - g)));   // tam pikselde: kesirli yerde geçişle zemin arasında bir satır kort kalıyordu (375×667'de yeşil çizgi)
            var o = GUI.color; if (gz >= 1) { GUI.color = new Color(A_INK.r, A_INK.g, A_INK.b, a * (bnt ? g : 1)); GUI.DrawTexture(new Rect(-W, y - gz, W * 3, gz), ZeminGecis(), ScaleMode.StretchToFill); }
            GUI.color = new Color(A_INK.r, A_INK.g, A_INK.b, a);
            if (!bnt) { GUI.DrawTexture(new Rect(-W, y - 1, W * 3, H - y + 3), Texture2D.whiteTexture); GUI.color = o; return; }
            GUI.color = o; float v = bantV0 + t, dx = (1 - BantYer(won, v)) * -(bX1 + 20 * bS), eg = bEg * (1 - g), x0 = Mathf.Lerp(bX0, -4, g) + dx, x1 = Mathf.Lerp(bX1, W + 4, g) + dx, alt = Mathf.Lerp(bAlt, H + 3, ZaferKurgu.Gecis(t * 1.7f)); var rk = BantRenk(won);
            EgikBant(x0, x1, y, alt, eg, new Color(A_INK.r, A_INK.g, A_INK.b, Mathf.Lerp(.95f, A, g))); BantCizgi(x0, x1, y, eg, new Color(rk.r, rk.g, rk.b, 1 - g));
            BantSekme(BuyukO(root.bittiBas), rk, v, 1 - Mathf.Clamp01(t / .12f), y);
        }
        // Skor satırının kartın içine oturuşu: bandın yerinden ve boyundan kesintisiz.
        void SkorOtur(Match M, float y, float t, float g, bool rm)
        {
            if (rm || g >= 1) return; if (!bantAcik) { GUI.matrix = Matrix4x4.Translate(new Vector3(0, (H - y + 90 * bS) * (1 - g), 0)) * GUI.matrix; return; }
            float k = Mathf.Lerp(bS / Mathf.Max(.01f, aS), 1, g), dx = (1 - BantYer(M.sc[0] > M.sc[1], bantV0 + t)) * -(bX1 + 20 * bS);
            GUI.matrix = Matrix4x4.TRS(new Vector3(W / 2 * (1 - k) + dx, Mathf.Lerp(bSkY, y, g) - y * k, 0), Quaternion.identity, new Vector3(k, k, 1)) * GUI.matrix;
        }
        // Satırın açılışı: üst kenarından menteşeli, kısa. Matrisi kurar, saydamlığı döner; çağıran matrisi geri koyar.
        float SatirAc(Matrix4x4 m, float t, float t0, float y, float s, bool rm, float al)
        {
            GUI.matrix = m; if (rm || !overHazir) return al; float q = Bes((t - t0) / .38f), k = .94f + .06f * q; if (q >= 1) return al;
            GUI.matrix = Matrix4x4.TRS(new Vector3(0, y * (1 - k) - (1 - q) * 20 * s, 0), Quaternion.identity, new Vector3(1, k, 1)) * m; return al * Mathf.Clamp01((t - t0) / .1f);
        }
        // Seviye ya da lig atlandıysa o an gösterilmeden düğmeye basılmaz (yasin 1 Kas: "level atlanırsa o bilgi net şekilde gözlenebilmeli").
        bool OnemliAn { get { return root.odul != null && root.odul.sonra > root.odul.once || DereceSeritVar(root.dereceAni); } }
        // Büyük düğme ödüllerle dolar: gelirken koyu sarı, soldan parlar; sahne bitince küçük bir yaylanma. < 0: hep dolu.
        float CtaDolum(float t, bool rm) { if (rm || root.odul == null || !root.bittiKazandi) return -1; float t0 = TuyBasT() - .1f, u = Mathf.Clamp01((t - t0) / Mathf.Max(.1f, SahneSonT(root.odul) - t0)); return 1 - Mathf.Pow(1 - u, 1.6f); }
        static readonly Color CTA_KOYU = new Color(.79f, .73f, .62f);
        void CtaZemin(Rect r, float s, float al, float dol)
        {
            if (dol < 0 || dol >= 1) { KutuCiz(r, aCtaS, al); return; } if (Event.current.type != EventType.Repaint) return;
            var g = GUI.color; GUI.color = new Color(CTA_KOYU.r, CTA_KOYU.g, CTA_KOYU.b, al); aCtaS.Draw(r, false, false, false, false); GUI.color = g;
            float w = r.width * dol; if (w < 24 * s) return; GUI.BeginGroup(new Rect(r.x, r.y, w, r.height)); KutuCiz(new Rect(0, 0, r.width, r.height), aCtaS, al); GUI.EndGroup();
        }
        // Hedef yıldızları tek satırda (kahraman düzeni): yıldız + koşul. Sığmazsa false, eski üç sütun çizilir.
        GUIStyle ysTaban, ysTek;
        bool YildizSatir(float x, ref float y, float w, float s, float t, bool rm, float al)
        {
            var R = root; int n = Mathf.Clamp(R.bittiYildizN, 1, 3); if (R.bittiKosul == null || R.bittiKosul.Length < n) return false;
            if (ysTaban != aKosul) { ysTaban = aKosul; ysTek = new GUIStyle(aKosul) { wordWrap = false, alignment = TextAnchor.MiddleLeft }; }
            float ik = 21 * s, ar = 5 * s, top_ = 0, bos = 12 * s; GUIStyle st = ysTek;
            for (int fs = ysTek.fontSize; ; fs--) { st = Stil(ysTek, fs); top_ = (n - 1) * bos; for (int i = 0; i < n; i++) top_ += ik + ar + st.CalcSize(Ic(R.bittiKosul[i])).x; if (top_ <= w) break; if (fs <= Mathf.CeilToInt(11f / 12f * ysTek.fontSize)) return false; }
            float h = 26 * s, ek = Mathf.Min(16 * s, (w - top_) / (n + 1)), cx = W / 2 - (top_ + ek * (n - 1)) / 2;
            for (int i = 0; i < n; i++)
            {
                bool var_ = (R.bittiMaske & (1 << i)) != 0, yeni = (R.bittiYeniMaske & (1 << i)) != 0; float a = rm ? al : yeni ? Mathf.Clamp01((t - YildizAn(i)) / .25f) : al, sc = rm || !yeni ? 1 : Mathf.LerpUnclamped(1.9f, 1, GeriYay(a)), tw = st.CalcSize(Ic(R.bittiKosul[i])).x; var c = new Vector2(cx + ik / 2, y + h / 2);
                if (yeni && a < 1) Tex(new Rect(cx, c.y - ik / 2, ik, ik), Ikonlar.YildizBos, new Color(1, 1, 1, .35f * al));
                var m = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(sc, sc), c); Tex(new Rect(cx, c.y - ik / 2, ik, ik), var_ ? Ikonlar.YildizDolu : Ikonlar.YildizBos, var_ ? new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, Mathf.Min(a, al)) : new Color(1, 1, 1, .45f * al)); GUI.matrix = m;
                Yaz(new Rect(cx + ik + ar, y, tw + 2, h), R.bittiKosul[i], st, var_ ? A_YAZI : A_SOLUK, al); cx += ik + ar + tw + bos + ek;
            }
            y += h + 8 * s; return true;
        }
        // Kayıpta senin oyuncun (Konsept 03, 22 Ara: eller dizde soluklanma): kısılmış kortun önünde, kartın hemen üstünde.
        void KayipSahne(float yz, float s, float g, bool rm, float al)
        {
            float a = rm ? al : Mathf.Clamp01(g / .55f), oy = rm ? al : Mathf.SmoothStep(0, 1, (g - .45f) / .55f), ko = root.RakipZafer ? .97f : kayipPoz != null ? .92f : .5f;   // oyuncunun resmi varsa önce kort kararır, sonra resim gelir (arkadaki rakiple karışmasın)
            Fill(new Rect(-W, 0, W * 3, H), new Color(A_INK.r, A_INK.g, A_INK.b, ko * a));
            if (kayipPoz == null || heroUst <= 0) return; float ust = heroUst * H + 6 * s, h = Mathf.Min(yz - ust + 22 * s, 270 * s); if (h < 110 * s) return; float w = h * Kahraman.EN / Kahraman.BOY;
            var o = GUI.color; GUI.color = new Color(1, 1, 1, oy); GUI.DrawTexture(new Rect(W / 2 - w / 2, yz + 14 * s - h + (rm ? 0 : (1 - oy) * 14 * s), w, h), kayipPoz, ScaleMode.ScaleToFit, true); GUI.color = o;
        }

        // ---- sahnedeki başlık ----
        GameObject bslKok; TextMesh bslYaz, bslGolge; Material bslMat, bslGolMat, bslZemMat; Transform bslZem; bool bslDenendi; static readonly int ID_RENK = Shader.PropertyToID("_Color");
        bool bslAcik; Vector2 bslYer; float bslA, bslS; Color bslRenk;
        bool BaslikVar()
        {
            if (bslDenendi) return bslKok != null; bslDenendi = true; var sh = Resources.Load<Shader>("shader/BirdieSahneYazi"); if (sh == null || !sh.isSupported) return false;
            bslKok = new GameObject("mac_sonu_baslik"); bslMat = new Material(sh); bslGolMat = new Material(sh); bslZemMat = new Material(sh) { mainTexture = ZeminGecis() };
            bslYaz = BaslikYazi("yazi", bslMat); bslGolge = BaslikYazi("golge", bslGolMat);
            var z = new GameObject("zemin"); z.transform.SetParent(bslKok.transform, false); bslZem = z.transform; var ag = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(.5f, -.5f), new Vector3(-.5f, .5f), new Vector3(.5f, .5f) }, uv = new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(1, 0) }, triangles = new[] { 0, 2, 1, 1, 2, 3 } };
            z.AddComponent<MeshFilter>().sharedMesh = ag; BaslikCizer(z.AddComponent<MeshRenderer>(), bslZemMat); bslKok.SetActive(false); return true;
        }
        static void BaslikCizer(MeshRenderer r, Material m) { r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; }
        TextMesh BaslikYazi(string ad, Material m)
        {
            var g = new GameObject(ad); g.transform.SetParent(bslKok.transform, false); var r = g.AddComponent<MeshRenderer>(); var t = g.AddComponent<TextMesh>(); BaslikCizer(r, m);
            t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center; t.characterSize = 1; t.richText = false; return t;
        }
        string bslMetin; Font bslF; int bslPx = -1;
        bool BaslikSigar(string bs, int px, float w) { var st = Sigdir(Stil(aBas, px), bs, w); return st.font != null && st.CalcSize(Ic(bs)).x <= w + 1; }
        void BaslikYaz(string bs, Font f, int px)
        {
            if (bslMetin != bs || bslF != f || bslPx != px) { bslMetin = bs; bslF = f; bslPx = px; bslYaz.font = bslGolge.font = f; bslYaz.fontSize = bslGolge.fontSize = px; bslYaz.text = bslGolge.text = bs; }
            if (bslMat.mainTexture != f.material.mainTexture) bslMat.mainTexture = bslGolMat.mainTexture = f.material.mainTexture;
        }
        // Kart gelmeden harfler son boylarında hazırlanır (kartın açıldığı karede yazı tipi atlası dolmasın).
        void BaslikIsit(string bs) { if (!BaslikVar() || string.IsNullOrEmpty(bs)) return; float w = Mathf.Min(rx - lx, 420 * bS); var st = Sigdir(Stil(bSek, Mathf.RoundToInt(56 * bStK)), bs, w); st.font.RequestCharactersInTexture(bs, st.fontSize); BaslikYaz(bs, st.font, st.fontSize); }
        // Over'dan (Repaint): başlığın ekrandaki yeri. Sahneye GameRoot kamerayı kurduktan sonra yerleşir; aynı karede çizilir, kayma olmaz.
        bool BaslikSahne(string bs, GUIStyle st, Rect r, Color c, float a, float dy, float s)
        {
            if (Event.current.type == EventType.Repaint) { BaslikYaz(bs, st.font, st.fontSize); bslYer = new Vector2(r.center.x, r.center.y + dy); bslRenk = c; bslA = a; bslS = s; bslAcik = overHazir; } return true;
        }
        public void BaslikYerlestir(Camera cam, Vector3 oyuncu)
        {
            if (bslKok == null) return; bool ac = bslAcik && root.ekran == Ekran.Bitti && overHazir && root.ZaferVar; if (bslKok.activeSelf != ac) bslKok.SetActive(ac); if (!ac) { if (root.ekran != Ekran.Bitti) bslAcik = false; return; }
            var ct = cam.transform; float z = Mathf.Max(1, Vector3.Dot(oyuncu - ct.position, ct.forward) + .95f), px = 2 * z / (cam.projectionMatrix.m11 * Screen.height); int hh = Screen.height;   // px: o uzaklıkta bir ekran pikseli (m)
            var q = ct.rotation; bslYaz.transform.SetPositionAndRotation(cam.ScreenToWorldPoint(new Vector3(bslYer.x, hh - bslYer.y, z)), q); bslGolge.transform.SetPositionAndRotation(cam.ScreenToWorldPoint(new Vector3(bslYer.x, hh - bslYer.y - 5 * bslS, z + .1f)), q);
            bslYaz.transform.localScale = bslGolge.transform.localScale = Vector3.one * px * 10;   // TextMesh: characterSize 1'de 10 piksel = 1 birim
            float zh = hh * .24f; bslZem.SetPositionAndRotation(cam.ScreenToWorldPoint(new Vector3(Screen.width / 2f, hh - zh / 2 + 2, z + .25f)), q); float pz = px * (z + .25f) / z; bslZem.localScale = new Vector3(Screen.width * 1.1f * pz, (zh + 4) * pz, 1);
            bslMat.SetColor(ID_RENK, new Color(bslRenk.r, bslRenk.g, bslRenk.b, bslA)); bslGolMat.SetColor(ID_RENK, new Color(0, 0, 0, .45f * bslA)); bslZemMat.SetColor(ID_RENK, new Color(A_INK.r, A_INK.g, A_INK.b, .6f * bslA));
        }

        // ---- ekran okuyucu (UI/ErisimKopru): sonuç kartının yazıları ve düğmeleri ----
        // Kart IMGUI; öğeleri yalnız okuyucu açıkken (OkuAcik) Repaint'te toplanır. Çift dokunuş OkuBas ile aynı düğme yolundan geçer (IgTik).
        public struct OkuOge { public string ad, anahtar; public bool dugme; public Rect yer; }
        public bool OkuAcik; public readonly List<OkuOge> SonucOku = new List<OkuOge>(16); string okuBas; int okuBasKare;
        void Oku(Rect r, string ad, bool dugme = false, string ek = null) { if (!OkuAcik || !overAcik || Event.current.type != EventType.Repaint || !overHazir || string.IsNullOrEmpty(ad)) return; int i = SonucOku.Count; while (!dugme && i > 0 && SonucOku[i - 1].dugme) i--;   // önce yazılar (sonuç, skor, ödül), sonra düğmeler
            SonucOku.Insert(i, new OkuOge { ad = (string.IsNullOrEmpty(ek) ? ad : ad + ", " + ek).Replace('\n', ' ').Replace("\u200B", ""), anahtar = ad, dugme = dugme, yer = r }); }
        public void OkuBas(string ad) { okuBas = ad; okuBasKare = Time.frameCount; }
        bool OkuBasildi(string ad) { if (okuBas == null || ad == null || Event.current.type != EventType.Repaint) return false; if (Time.frameCount - okuBasKare > 30) { okuBas = null; return false; } if (okuBas != ad) return false; okuBas = null; return true; }
        void OkuMetin(Match M, OdulSonuc od, float x, float w, float yB, float yS, float yO, float yY)
        {
            if (!OkuAcik || Event.current.type != EventType.Repaint) return; var R = root;
            Oku(new Rect(x, top, w, Mathf.Max(20, yB - top)), (R.bittiBas ?? "") + (string.IsNullOrEmpty(R.bittiUst) ? "" : ", " + R.bittiUst) + (string.IsNullOrEmpty(R.bittiAltNot) ? "" : ", " + R.bittiAltNot));
            Oku(new Rect(x, yS, w, 60 * aS), R.bittiSkor ?? L.T("Sen") + " " + M.sc[0] + ", " + M.RakipAd(false) + " " + M.sc[1]);
            if (R.bittiNeden != null && !ayrinti) Oku(new Rect(x, yS + 60 * aS, w, 40 * aS), R.bittiNeden + (string.IsNullOrEmpty(R.bittiCare) ? "" : ". " + R.bittiCare));   // çarenin tamamı, ekranda kısalsa da
            if (ayrinti) { Oku(new Rect(x, yO, w, Mathf.Max(20, yY - yO)), R.bittiBilgi); return; }
            if (R.bittiMaske >= 0 && R.bittiKosul != null) { string ys = ""; int n = Mathf.Min(Mathf.Clamp(R.bittiYildizN, 1, 3), R.bittiKosul.Length), k = 0; for (int i = 0; i < n; i++) { bool v = (R.bittiMaske & (1 << i)) != 0; if (v) k++; ys += ", " + (v ? "✓ " : "✗ ") + R.bittiKosul[i]; } Oku(new Rect(x, yO, w, 26 * aS), L.T("{0}/3 yıldız", k).Replace("/3", "/" + n) + ys); }
            if (od != null) Oku(new Rect(x, yO, w, Mathf.Max(20, yY - yO)), L.T("Tüy") + " +" + od.tuy + ", " + L.T("Toplam {0}", Ayar.gear.eko.tuy) + ", XP +" + od.xp + (od.sonra > od.once ? ", " + L.T("Seviye atladın") + " " + L.T("Sv {0}", od.sonra) : "") + (string.IsNullOrEmpty(onbAlt) ? "" : ", " + onbAlt));
        }
    }
}
