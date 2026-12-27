// Hud'un 20 Aralık 2026 eklemeleri (öneri belgesi #4, #9, #11; GameRootTekrar ile birlikte). Ayrı dosya: Hud.cs aynı gün başka
// işlerde de değişiyor; orada üç bağlantı satırı var (OnGUI tekrar kolu, Play'de VS kartı, Over'da Paylaş simgesi).
//  - TekrarCiz: anlık tekrar sürerken maç göstergesinin yerine üstte ve altta ince mürekkep şerit (yüksekliğin %8'i: ayak ve
//    raket ucu kadrajın içinde kalır), üst şeritte "TEKRAR" çipi ve nedeni (Smaç / N vuruşluk ralli), alt şeritte "Geçmek için dokun"
//    ve ince limon ilerleme çizgisi. Parlama, flaş, ışık patlaması yok (yasin 19 Ara: ayak işi ve vuruş net görünür).
//  - PatronVsKart: tur finalinde rakip kartının yerine VS kartı: solda senin portren (limon halka), ortada VS, sağda patron
//    (mercan halka); altında patronun adı ve yeri, imza vuruşunun adı ve girişteki sözü. Portreler GameRoot.PatronKur'da perde
//    kapalıyken çizilir; burada yalnız hazır olan okunur (karede FBX kurulmaz). Dokununca giriş geçer.
//  - PaylasSimge: maç sonu alt satırının sağında kare simge (iOS paylaş işareti: açık kutu ve yukarı ok, çizgiyle), ≥ 44 pt.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class Hud
    {
        GUIStyle tekCip, tekAlt, vsSt; float tekPx = -1; string tekNedenYazi; int tekNedenN = -1, tekNedenR = -1; string tekNedenDil;
        // Silme (2026-12-22): yayınların tekrar geçişi (BWF kılavuzu: tekrar her zaman silmeyle açılıp kapanır). Ekranı soldan sağa geçen
        // 14° yatık mürekkep bant, önünde limon, arkasında turuncu ince çizgi. s 0–1 örter, tam örtüldüğü anda sahne değişir, 1–2 açar.
        // Parlama ve beyaz flaş yok; Hareketi azaltta tekrar da silme de hiç başlamaz.
        void SilmeCiz(float s)
        {
            if (Event.current.type != EventType.Repaint) return;
            float e = s;   // sabit hız: örtme ve açma tek kesintisiz geçiş gibi okunur
            const float ACI = 14; float rad = ACI * Mathf.Deg2Rad, boy = H * 1.3f + W * .5f, yari = (W * Mathf.Cos(rad) + H * Mathf.Sin(rad)) / 2 + 6 * u, ince = 14 * u, ara = 7 * u;
            float yol = 2 * yari + 2 * (ince + ara), x = W / 2 + (e - 1) * yol; var m = GUI.matrix;
            GUIUtility.RotateAroundPivot(ACI, new Vector2(W / 2, H / 2)); float y = (H - boy) / 2;
            Fill(new Rect(x - yari, y, 2 * yari, boy), A_CTA_MUREKKEP); Fill(new Rect(x + yari + ara, y, ince, boy), A_LIMON); Fill(new Rect(x - yari - ara - ince, y, ince, boy), A_TURUNCU);
            GUI.matrix = m;
        }
        void TekrarCiz()
        {
            float px = Mathf.Round(13 * fu);
            if (tekCip == null || Mathf.Abs(px - tekPx) > .5f)
            {
                tekPx = px; tekCip = new GUIStyle(leftB) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(14 * fu), wordWrap = false, clipping = TextClipping.Overflow };
                tekAlt = new GUIStyle(left) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(13 * fu), wordWrap = false };
            }
            if (tekNedenN != root.TekrarNeden || tekNedenR != root.TekrarRalli || tekNedenDil != L.Dil)
            { tekNedenN = root.TekrarNeden; tekNedenR = root.TekrarRalli; tekNedenDil = L.Dil; tekNedenYazi = tekNedenN == 1 ? L.T("Smaç") : L.T("{0} vuruşluk ralli", tekNedenR); }
            var ink = A_CTA_MUREKKEP; float bant = Mathf.Round(H * .08f);
            Fill(new Rect(0, 0, W, bant), ink); Fill(new Rect(0, H - bant, W, bant), ink);
            // üst şerit: güvenli alanın altında, solda çip (sarı + mürekkep: "şimdi" rolü), yanında neden
            float cy = Mathf.Max(top - 4 * u, (bant - 30 * u) / 2), ch = Mathf.Min(30 * u, bant - cy - 4 * u); if (ch < 22 * u) { ch = 22 * u; cy = bant - ch - 2 * u; }
            string ad = L.T("TEKRAR"); float cw = tekCip.CalcSize(Ic(ad)).x + 24 * u; var cr = new Rect(lx, cy, cw, ch);
            Fill(cr, A_TURUNCU); Yaz(cr, ad, tekCip, ink, 1);
            Yaz(new Rect(cr.xMax + 10 * u, cy, rx - cr.xMax - 10 * u, ch), tekNedenYazi, Stil(tekAlt, 0), A_SOLUK, 1);
            // alt şerit: geçme yazısı ve ilerleme (güvenli alanın üstünde)
            float ay = H - bant, ah = Mathf.Max(22 * u, bant - bot + 6 * u);
            Yaz(new Rect(lx, ay + 4 * u, rx - lx, Mathf.Min(ah, bant - 8 * u)), L.T("Geçmek için dokun"), tekAlt, A_SOLUK, 1);
            Fill(new Rect(0, ay, W * root.TekrarIlerleme, Mathf.Max(2, 2 * u)), A_LIMON);
            if (EkranTuru.Acik && Event.current.type == EventType.Repaint) TekrarTani = "tekrar · bant " + bant + " px · ilerleme " + root.TekrarIlerleme.ToString("F2") + " · " + tekNedenYazi + " · " + root.TekrarTani;
        }
        public string TekrarTani = "";

        // VS kartı (tur finali girişi). Yükseklik içerikten; yazılar tek satır, Sigdir ile küçülür (§1 hiçbir dilde binmez).
        string vsYer, vsImza, vsLaf, vsDil; Style vsStil; string vsLafKaynak;
        public string VsTani = "";
        float PatronVsKart(Match M, float y)
        {
            var st = M.stil; float gt = root.GirisSure - root.girisT;
            float gk = Ayar.reduce ? 1 : Mathf.Clamp01((gt - (root.PatronYuruyor ? .5f : .05f)) / .25f); gk = 1 - (1 - gk) * (1 - gk);
            if (gk <= 0) return y;
            if (vsStil != st || vsDil != L.Dil || vsLafKaynak != root.girisLaf)
            {
                vsStil = st; vsDil = L.Dil; vsLafKaynak = root.girisLaf; var kb = KariyerVeri.Al(st.kariyer); var im = KariyerVeri.Imza(st.imza);
                vsYer = kb != null ? L.T(st.ad) + " · " + L.T(kb.yer) : L.T(st.ad);
                vsImza = im != null ? L.T("İmza vuruşu") + ": " + L.T(im.ad) : null;
                vsLaf = root.girisLaf != null ? "“" + L.T(root.girisLaf) + "”" : null;
            }
            if (vsSt == null || vsSt.fontSize != Mathf.RoundToInt(30 * fu)) vsSt = new GUIStyle(leftB) { font = fSiyah != null ? fSiyah : leftB.font, fontSize = Mathf.RoundToInt(30 * fu), alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Overflow };
            float w = ColW, x = ColX, p = 16 * u, pr = 62 * u, iw = w - 2 * p;
            float h = p + pr + 8 * u + 24 * u + 18 * u + (vsImza != null ? 20 * u : 0) + (vsLaf != null ? 22 * u : 0) + p;
            float y0 = y; y -= (1 - gk) * 10 * u;
            var r = new Rect(x, y, w, h); blocks.Add(r);
            GUI.color = new Color(1, 1, 1, gk); GUI.Box(r, GUIContent.none, card); GUI.color = Color.white;
            var oc = Kit.Hex(Match.OpRenk(st, Ayar.FORMA));
            // portreler: halka (rol rengi) + saydam zeminli portre RT
            var benR = new Rect(x + p, y + p, pr, pr); var rakR = new Rect(x + w - p - pr, y + p, pr, pr);
            Tex(benR, disk, new Color(A_NAVY3.r, A_NAVY3.g, A_NAVY3.b, gk)); Tex(rakR, disk, new Color(A_NAVY3.r, A_NAVY3.g, A_NAVY3.b, gk));
            var bt = Portre.BenimHazir(); var rt = Portre.RakipMacHazir(st);
            if (bt != null) Tex(benR, bt, new Color(1, 1, 1, gk)); if (rt != null) Tex(rakR, rt, new Color(1, 1, 1, gk));
            Tex(benR, ring, new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, gk)); Tex(rakR, ring, new Color(A_MERCAN.r, A_MERCAN.g, A_MERCAN.b, gk));
            Yaz(new Rect(benR.xMax, y + p, rakR.x - benR.xMax, pr), "VS", vsSt, A_TURUNCU, gk);
            float yy = y + p + pr + 8 * u;
            string isim = st.isim ?? st.ad; Yaz(new Rect(x + p, yy, iw, 24 * u), isim, Sigdir(Stil(leftB, Mathf.RoundToInt(20 * fu)), isim, iw), oc, gk); yy += 24 * u;
            Yaz(new Rect(x + p, yy, iw, 18 * u), vsYer, Sigdir(Stil(left, Mathf.RoundToInt(12 * fu)), vsYer, iw), A_SOLUK, gk); yy += 18 * u;
            if (vsImza != null) { Yaz(new Rect(x + p, yy, iw, 20 * u), vsImza, Sigdir(Stil(leftB, Mathf.RoundToInt(14 * fu)), vsImza, iw), A_ALTIN, gk); yy += 20 * u; }
            if (vsLaf != null) { Yaz(new Rect(x + p, yy, iw, 22 * u), vsLaf, Sigdir(Stil(leftB, Mathf.RoundToInt(14 * fu)), vsLaf, iw), A_YAZI, gk); }
            if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition)) root.GirisAtla();
            if (EkranTuru.Acik && Event.current.type == EventType.Repaint) VsTani = "vs kartı " + r + " · portre ben " + (bt != null) + " rakip " + (rt != null) + " · yürüyüş " + root.PatronYuruyor + " · " + isim + " · " + vsImza;
            return y0 + h + 8 * u;
        }

        // Paylaş simgesi: ikincil düğmenin kutusu (aDugS), içinde açık üstlü kutu + yukarı ok, beyaz çizgi.
        bool PaylasSimge(Rect r, float s, float al)
        {
            blocks.Add(r); bool bas = r.Contains(Event.current.mousePosition) && Input.GetMouseButton(0);
            var m = GUI.matrix; if (bas && !Ayar.reduce) GUIUtility.ScaleAroundPivot(new Vector2(.98f, .98f), r.center);
            KutuCiz(r, bas ? aKutuBasS : aDugS, al);
            var c = new Color(A_YAZI.r, A_YAZI.g, A_YAZI.b, al); var o = new Vector2(r.center.x, r.center.y - aAltPay * .5f); float k = r.height * .17f, lw = 2.5f * s;
            bool hazir = !root.PaylasHazirlaniyor; if (!hazir) c.a *= .5f;
            // kutu: üstü açık (ok ortadan çıkar)
            Cizgi(o + new Vector2(-k * .45f, -k * .15f), o + new Vector2(-k, -k * .15f), lw, c); Cizgi(o + new Vector2(-k, -k * .15f), o + new Vector2(-k, k * 1.1f), lw, c);
            Cizgi(o + new Vector2(-k, k * 1.1f), o + new Vector2(k, k * 1.1f), lw, c); Cizgi(o + new Vector2(k, k * 1.1f), o + new Vector2(k, -k * .15f), lw, c);
            Cizgi(o + new Vector2(k, -k * .15f), o + new Vector2(k * .45f, -k * .15f), lw, c);
            // ok
            Cizgi(o + new Vector2(0, k * .55f), o + new Vector2(0, -k * 1.25f), lw, c);
            Cizgi(o + new Vector2(0, -k * 1.25f), o + new Vector2(-k * .45f, -k * .8f), lw, c); Cizgi(o + new Vector2(0, -k * 1.25f), o + new Vector2(k * .45f, -k * .8f), lw, c);
            string oad = L.T("Sonucu paylaş"); Oku(r, oad, true); GUI.matrix = m; bool b = IgTik(r, "pop", oad) && hazir; if (b) Olcum.Dugme(L.Kaynak(L.T("Sonucu paylaş")), null); return b;
        }
    }
}
