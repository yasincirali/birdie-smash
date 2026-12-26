// Nasıl oynanır sayfası (2026-12-26, yasin: "How yo play kısmının da grafik ve öğreticiliği üst düzeye çıkmalı ... Her vuruşun nasıl
// yapılacağı eksiksiz şekilde öğrenilebilmeli"). Kaynak Core/Rehber: 35 vuruş, 6 bölüm; ders ve maç içi koç aynı metni kullanır.
//   · Üstte sabit canlı sahne (GameRootRehber.Sahne): oyuncunun kendi karakteri vuruşu yapar, parmak gerçek hızıyla topun üstünden kayar.
//   · Altında seçili vuruşun kartı: nasıl, hız bandı, yandan uçuş yolu, ne zaman, tek birincil düğme.
//   · Altında bölümler: başlık satırı n/m yazar, dokununca vuruşları açılır (aynı anda bir bölüm). En dipte oyunun öbür bilgileri.
// Kart ve liste yerinde yenilenir (RehberYaz): vuruş değişince sahne ve kaydırma kabı yeniden kurulmaz.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        string rehberSec, rehberGrup, rehberBiten; VisualElement rehberSahne, rehberParmak, rehberIc; Image rehberResim, rehberEl; ScrollView rehberSv, rehberBolumSv; readonly VisualElement[] rehberCip = new VisualElement[Rehber.GRUP.Length];
        Rehber.Iz rehberIz; float rehberMs; Vector2 rehberM; float rehberEgim; bool rehberCiz, rehberBosluk, rehberTemiz = true; Match rehberMac; bool rehberTut;

        public string RehberSecili { get { return rehberSec; } }
        public void RehberSecTur(string id) { RehberSec(id, false); }   // ekran turu
        // Dersten dönüş ve başka yerden açılış: sayfa o vuruşta açılır; bölüm bittiyse sıradaki bölüm önerilir.
        public void RehberAc(string vurus, string bitenGrup)
        {
            var v = Rehber.Bul(vurus); if (v != null) { rehberSec = v.id; rehberGrup = v.grup; } rehberBiten = bitenGrup;
            var once = gez.sekme; gez.Ac(Gezinti.NASIL); Uygula(once, true);
        }

        void NasilKur(VisualElement p)
        {
            SayfaBasi(p, "Nasıl oynanır");
            if (Rehber.Bul(rehberSec) == null) { var ilk = RehberSiradaki(null); rehberSec = ilk != null ? ilk.id : Rehber.LISTE[0].id; rehberGrup = Rehber.Bul(rehberSec).grup; }
            // Bölüm şeridi: altı bölüm tek dokunuş; seçili bölüm sahnedeki vuruşunki. Dokununca o bölümün ilk öğrenilmemiş vuruşu.
            var bs = new ScrollView(ScrollViewMode.Horizontal); bs.AddToClassList("koz-set-kaydir"); bs.AddToClassList("rehber-bolum"); bs.horizontalScrollerVisibility = ScrollerVisibility.Hidden; bs.verticalScrollerVisibility = ScrollerVisibility.Hidden; p.Add(bs); rehberBolumSv = bs;
            var br = Satir("koz-set"); bs.Add(br);
            for (int i = 0; i < rehberCip.Length; i++)
            {
                string gid = Rehber.GRUP[i].id; var cp = Cip(L.T(Rehber.GRUP[i].ad), false, () => { var l = Rehber.Gruptan(gid); Vurus ilk = l[0]; foreach (var x in l) if (!GameRoot.Ogrenilen.Contains(x.id)) { ilk = x; break; } RehberSec(ilk.id, true); });
                cp.AddToClassList("cip--serbest"); var eb = cp.userData as ErisimBilgi; if (eb != null) eb.rol = "sekme"; br.Add(cp); rehberCip[i] = cp;
            }
            var sh = new VisualElement(); sh.AddToClassList("rehber-sahne"); p.Add(sh); rehberSahne = sh; rehberMac = null; rehberCiz = false;
            // Boy ekranın payı: kısa telefonda da kartın adı ve düğmesi sahnenin altında görünür kalsın; büyük yazıda sahne küçülür.
            float ph = doc.rootVisualElement.layout.height; if (float.IsNaN(ph) || ph < 100) ph = 700; sh.style.height = Mathf.Clamp(Mathf.Round(ph * (K > 1.35f ? .22f : .275f)), 140, 400);
            rehberResim = new Image { scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; rehberResim.AddToClassList("tam"); sh.Add(rehberResim);
            rehberParmak = new VisualElement { pickingMode = PickingMode.Ignore }; rehberParmak.AddToClassList("tam"); rehberParmak.generateVisualContent += RehberParmakCiz; sh.Add(rehberParmak);
            rehberEl = new Image { image = Hud.ElDoku(), scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; rehberEl.AddToClassList("rehber-el"); rehberEl.style.opacity = 0; rehberElOp = 0; sh.Add(rehberEl);
            sh.Add(RehberOk(-1)); sh.Add(RehberOk(1));
            rehberSv = Kaydirma(p); rehberSv.AddToClassList("govde-kaydir"); rehberIc = rehberSv.contentContainer; rehberIc.AddToClassList("sekme-icerik");
            RehberYaz();
        }
        VisualElement RehberOk(int yon)
        {
            var o = new VisualElement(); o.AddToClassList("dugme"); o.AddToClassList("ikon-dugme"); IkincilYuzey(o); o.AddToClassList("rehber-ok"); o.AddToClassList(yon < 0 ? "rehber-ok--sol" : "rehber-ok--sag");
            var i = Ikon(Ikonlar.Geri, 18, Color.white); if (yon > 0) i.style.rotate = new Rotate(180); o.Add(i);
            o.AddManipulator(new Clickable(() => { Tik(); int n = Rehber.LISTE.Length, k = System.Array.IndexOf(Rehber.LISTE, Rehber.Bul(rehberSec)); RehberSec(Rehber.LISTE[(k + yon + n) % n].id, false); }));
            Erisim.Etiket(o, L.T(yon < 0 ? "Önceki vuruş" : "Sonraki vuruş"), "dugme"); return o;
        }
        void RehberSec(string id, bool basa)
        {
            var v = Rehber.Bul(id); if (v == null) return; rehberSec = v.id; rehberGrup = v.grup; rehberBiten = null; if (rehberIc == null || rehberIc.panel == null) return; RehberYaz(); if (basa && rehberSv != null) rehberSv.scrollOffset = Vector2.zero;
        }
        // Öğrenilmemiş sıradaki vuruş: önce verilenin bölümünde (ondan sonrakiler, sonra başı), sonra bölüm sırasıyla. Hepsi bittiyse null.
        static Vurus RehberSiradaki(Vurus v)
        {
            var b = GameRoot.Ogrenilen; int n = Rehber.LISTE.Length, k = v != null ? System.Array.IndexOf(Rehber.LISTE, v) : -1; Rehber.Bul(null);
            if (v != null) for (int i = 1; i < n; i++) { var x = Rehber.LISTE[(k + i) % n]; if (x.grup == v.grup && !b.Contains(x.id)) return x; }
            for (int i = 1; i <= n; i++) { var x = Rehber.LISTE[(k + i + n) % n]; if (x != v && !b.Contains(x.id)) return x; }
            return null;
        }
        // Maçta seviye isteyen aldatma: kilidi yazar (derste herkes dener).
        static int VurusSeviye(Vurus v) { var t = v.hile != null ? Aldatma.Bul(v.hile) : null; return t != null && (Ayar.gear == null || Ayar.gear.Seviye() < t.sv) ? t.sv : 0; }

        void RehberYaz()
        {
            var c = rehberIc; c.Clear(); var v = Rehber.Bul(rehberSec); var bilinen = GameRoot.Ogrenilen; bool ogrendi = bilinen.Contains(v.id); string ad = L.T(v.ad), nasil = L.T(v.nasil), zaman = L.T(v.zaman);
            for (int i = 0; i < rehberCip.Length; i++) { bool on = Rehber.GRUP[i].id == v.grup; CipDurum(rehberCip[i], on); if (on) { var cs = rehberCip[i]; rehberBolumSv.schedule.Execute(() => { if (cs.panel != null) rehberBolumSv.ScrollTo(cs); }).StartingIn(30); } }
            Erisim.Etiket(rehberSahne, L.T("Canlı gösterim") + ": " + ad + ". " + nasil, "metin");
            bool birincil = true;
            // Bölüm bitti: tek satır sonuç ve sıradaki bölüm (ekranın tek sarısı bu olur).
            if (rehberBiten != null && Rehber.Grup(rehberBiten) != null)
            {
                var g = Rehber.Grup(rehberBiten); int n = GameRoot.OgrenilenSay(g.id), m = Rehber.Gruptan(g.id).Count; var bk = Kart(); c.Add(bk);
                bk.Add(n >= m ? IkonYazi(true, L.T(g.ad) + " " + n + "/" + m, 16, "kalin", LIMON) : Yazi(L.T(g.ad) + " " + n + "/" + m, 16, "kalin")); var ck = Cubuk(n / (float)m, LIMON, 8); ck.style.marginTop = 8; ck.style.marginBottom = 8; bk.Add(ck);
                RehberGrup sira = n < m ? g : null; if (sira == null) foreach (var x in Rehber.GRUP) if (GameRoot.OgrenilenSay(x.id) < Rehber.Gruptan(x.id).Count) { sira = x; break; }
                if (sira != null) { string sid = sira.id; bk.Add(Dugme(L.T("Sıradaki ders"), () => root.DersOyna(sid), "dugme--birincil", L.T(sira.ad))); birincil = false; }
                else bk.Add(Yazi(L.T("Bütün vuruşları öğrendin."), 14));
            }
            var k = Kart(); k.AddToClassList("rehber-kart"); c.Add(k);
            var ust = Satir("rehber-ust"); k.Add(ust); var bas = Yazi(ad, 24, "kalin"); bas.AddToClassList("rehber-baslik"); SozcukSigdir(bas); Erisim.Etiket(bas, ad, "baslik"); ust.Add(bas);
            if (ogrendi) { var t = IkonYazi(true, L.T("Öğrendin"), 12, "durum-gecti", LIMON); t.style.flexShrink = 0; ust.Add(t); Erisim.Etiket(t, L.T("Öğrendin"), "metin"); }
            var ny = Yazi(nasil, 16); ny.style.whiteSpace = WhiteSpace.Normal; Erisim.Etiket(ny, nasil, "metin"); k.Add(ny);
            if (Rehber.HizAralik(v) != null) k.Add(RehberHiz(v));
            // Uçuş yolu ve "ne zaman": düğmenin üstünde; kısa ekranda ve büyük yazıda altında, birincil düğme kaydırmadan görünsün.
            var ay = new VisualElement(); ay.pickingMode = PickingMode.Ignore; ay.Add(RehberUcus(v)); bool dar = doc.rootVisualElement.layout.height < 740 || K > 1.2f; if (!dar) k.Add(ay);
            var zy = Yazi(zaman, 14, "ipucu"); zy.style.whiteSpace = WhiteSpace.Normal; Erisim.Etiket(zy, zaman, "metin"); ay.Add(zy);
            string id = v.id; var sonra = ogrendi ? RehberSiradaki(v) : null;
            // Tek birincil: öğrenilmemişse denemek, öğrenildiyse sıradaki vuruş.
            if (sonra != null) { string nid = sonra.id; k.Add(Dugme(L.T("Sıradaki vuruş"), () => RehberSec(nid, true), birincil ? "dugme--birincil" : null, L.T(sonra.ad))); k.Add(Dugme(L.T("Yeniden dene"), () => root.DersVurus(id))); }
            else k.Add(Dugme(L.T(ogrendi ? "Yeniden dene" : "Şimdi dene"), () => root.DersVurus(id), birincil ? "dugme--birincil" : null));
            // Kilit bilgisi düğmenin altında: derste engel değil, düğme sekme çubuğunun üstünde bütün kalsın.
            int sv = VurusSeviye(v); if (sv > 0) { var ks = Satir("rakip-satir"); ks.Add(Ikon(Ikonlar.Kilit, 14, SOLUK)); string kt = L.T("Maçta Sv {0} ile açılır, derste şimdi deneyebilirsin.", sv); var ky = Yazi(kt, 12, "soluk"); ky.style.marginLeft = 4; ky.style.whiteSpace = WhiteSpace.Normal; ky.style.flexShrink = 1; ks.Add(ky); Erisim.Etiket(ks, kt, "metin"); k.Add(ks); }
            if (v.gorev != null && Dril.Bul(v.gorev) != null)
            {
                string gid = v.gorev; var dene = Yazi(L.T("Görevde dene ›"), 14, "kalin"); dene.AddToClassList("nasil-dene"); dene.AddToClassList("dokunulur"); dene.pickingMode = PickingMode.Position; Erisim.Etiket(dene, L.T("Görevde dene"), "dugme");
                dene.AddManipulator(new Clickable(() => { Tik(); DrilKartAc(gid); })); k.Add(dene);
            }
            if (dar) k.Add(ay);
            c.Add(GrupSatir(L.T("Bütün vuruşlar"), Yazi(GameRoot.OgrenilenSay(null) + "/" + Rehber.LISTE.Length, 14, "soluk")));
            var satirlar = new List<VisualElement>();
            foreach (var g in Rehber.GRUP)
            {
                string gid = g.id; bool acik = rehberGrup == gid; int n = GameRoot.OgrenilenSay(gid); var l = Rehber.Gruptan(gid); var gs = new VisualElement(); gs.AddToClassList("liste-satir"); gs.AddToClassList("rehber-grup"); gs.AddToClassList("basilir");
                var yz = new VisualElement(); yz.AddToClassList("rehber-yazi"); yz.pickingMode = PickingMode.Ignore; yz.Add(Yazi(L.T(g.ad), 16, "kalin")); yz.Add(Yazi(L.T(g.alt), 12, "soluk")); gs.Add(yz);
                gs.Add(Sayac(n, l.Count)); var ok = Yazi("›", 18, "nasil-ok"); ok.EnableInClassList("nasil-ok--acik", acik); ok.style.flexShrink = 0; gs.Add(ok);
                gs.AddManipulator(new Clickable(() => { Tik(); rehberGrup = rehberGrup == gid ? null : gid; float y = rehberSv.scrollOffset.y; RehberYaz(); rehberSv.scrollOffset = new Vector2(0, y); }));
                Erisim.Etiket(gs, L.T(g.ad) + ", " + L.T(g.alt) + ", " + n + "/" + l.Count, "dugme", false, false, L.T(acik ? "açık" : "kapalı")); satirlar.Add(gs);
                if (acik) foreach (var x in l) satirlar.Add(RehberSatir(x, x == v, bilinen.Contains(x.id)));
            }
            c.Add(ListeGrup(satirlar.ToArray()));
            c.Add(Grup(L.T("Bilmen iyi olur"))); BilgiListe(c);
            c.Add(Bosluk(24));
        }
        VisualElement RehberSatir(Vurus v, bool secili, bool ogrendi)
        {
            var s = new VisualElement(); s.AddToClassList("liste-satir"); s.AddToClassList("rehber-satir"); s.AddToClassList("basilir"); s.EnableInClassList("rehber-satir--secili", secili);
            s.Add(JestSimge(v.jest, v.capraz, 32, secili ? LIMON : YAZI)); var yz = new VisualElement(); yz.AddToClassList("rehber-yazi"); yz.pickingMode = PickingMode.Ignore; s.Add(yz);
            yz.Add(Yazi(L.T(v.ad), 16)); var n = Yazi(L.T(v.nasil), 12, "soluk"); n.style.whiteSpace = WhiteSpace.Normal; yz.Add(n);
            int sv = VurusSeviye(v);
            if (ogrendi) s.Add(Ikon(Ikonlar.Tik, 18, LIMON)); else if (sv > 0) { var kl = Satir("rakip-satir"); kl.pickingMode = PickingMode.Ignore; kl.style.flexShrink = 0; kl.Add(Ikon(Ikonlar.Kilit, 14, SOLUK)); var ky = Yazi(L.T("Sv {0}", sv), 12, "durum-kilit"); ky.style.marginLeft = 4; kl.Add(ky); s.Add(kl); }
            string id = v.id; s.AddManipulator(new Clickable(() => { Tik(); RehberSec(id, true); }));
            Erisim.Etiket(s, L.T(v.ad) + ", " + L.T(v.nasil) + (ogrendi ? ", " + L.T("Öğrendin") : sv > 0 ? ", " + L.T("Sv {0} gerekli", sv) : ""), "dugme", secili); return s;
        }

        Label Sayac(int n, int m) { var l = Yazi(n + "/" + m, 14, n >= m ? "durum-gecti" : "soluk"); l.style.flexShrink = 0; l.style.whiteSpace = WhiteSpace.NoWrap; return l; }

        // ---- küçük çizimler ----
        static readonly Dictionary<string, Rehber.Iz> jestIz = new Dictionary<string, Rehber.Iz>();
        // Hareketin simgesi: parmağın gerçek yolu, ucunda ok; dokunuşta nokta ve halka, beklemede başta halka. Yavaş hareket ince, hızlı kalın.
        static VisualElement JestSimge(string jest, bool capraz, float pt, Color renk)
        {
            bool ayna = Ayar.solak; string an = jest + (ayna ? "!" : "") + (capraz ? "/" : ""); Rehber.Iz z; if (!jestIz.TryGetValue(an, out z)) { z = Rehber.Yol(jest, 1, ayna); if (capraz) Rehber.Egik(z, ayna ? 35 : -35); jestIz[an] = z; }
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.style.width = pt; e.style.height = pt; e.style.flexShrink = 0; e.AddToClassList("jest-simge");
            e.generateVisualContent += mgc =>
            {
                var p = mgc.painter2D; var m = new Vector2(pt / 2, pt / 2); p.strokeColor = renk; p.fillColor = renk; p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round;
                if (z.Sure < 100) { p.BeginPath(); p.Arc(m, pt * .16f, 0, 360); p.Fill(); p.lineWidth = 2; p.BeginPath(); p.Arc(m, pt * .36f, 0, 360); p.Stroke(); return; }
                float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f; for (int i = 0; i < z.n; i++) { x0 = Mathf.Min(x0, z.x[i]); x1 = Mathf.Max(x1, z.x[i]); y0 = Mathf.Min(y0, z.y[i]); y1 = Mathf.Max(y1, z.y[i]); }
                float s = (pt - 8) / Mathf.Max(110, Mathf.Max(x1 - x0, y1 - y0)); var o = m - new Vector2((x0 + x1) / 2, (y0 + y1) / 2) * s; int hz = Rehber.HizSinif(jest); p.lineWidth = hz > 0 ? 4 : hz < 0 ? 2 : 3;
                p.BeginPath(); p.MoveTo(o + new Vector2(z.x[0], z.y[0]) * s); for (int i = 1; i < z.n; i++) p.LineTo(o + new Vector2(z.x[i], z.y[i]) * s); p.Stroke();
                var q = o + new Vector2(z.x[z.n - 1], z.y[z.n - 1]) * s; int g = Mathf.Max(0, z.n - 4); var d = (q - (o + new Vector2(z.x[g], z.y[g]) * s)).normalized; float a = Mathf.Atan2(d.y, d.x), b = pt * .22f;
                p.BeginPath(); p.MoveTo(q - new Vector2(Mathf.Cos(a - .7f), Mathf.Sin(a - .7f)) * b); p.LineTo(q); p.LineTo(q - new Vector2(Mathf.Cos(a + .7f), Mathf.Sin(a + .7f)) * b); p.Stroke();
                if (z.bekle > 0) { p.lineWidth = 2; p.BeginPath(); p.Arc(o + new Vector2(z.x[0], z.y[0]) * s, 4, 0, 360); p.Stroke(); }
            };
            return e;
        }
        // Hız bandı: dersteki göstergenin aynısı (HudDers.DersHiz); hedef limon ve kalın, renk körlüğünde de yüksekliği farklı.
        VisualElement RehberHiz(Vurus v)
        {
            var sinir = Rehber.HizSinir(v); var ar = Rehber.HizAralik(v); float mx = Match.OGR_MAX; var kap = Satir("rehber-hiz"); string oku = "";
            for (int i = 0; i <= sinir.Length; i++)
            {
                float a = i == 0 ? 0 : sinir[i - 1], b = i < sinir.Length ? sinir[i] : mx, orta = (a + b) / 2; bool hedef = orta > ar[0] && orta < ar[1]; string ad = L.T(sinir.Length == 1 ? (i == 0 ? "Yavaş" : "Hızlı") : i == 0 ? "Yavaş" : i == 1 ? "Orta" : "Hızlı");
                if (v.atak && i == 1) hedef = true;
                var d = new VisualElement(); d.AddToClassList("rehber-hiz-dilim"); d.EnableInClassList("rehber-hiz-dilim--hedef", hedef); var y = Yazi(ad, 12, hedef ? "kalin" : null); d.Add(y); kap.Add(d); if (hedef) oku += (oku == "" ? "" : ", ") + ad;
            }
            Erisim.Etiket(kap, L.T("Parmak hızı") + ": " + oku, "metin"); return kap;
        }
        // Yandan uçuş yolu: vuruşun kendi gösteriminden, oyunun fiziğiyle (Match, dersDongu) bir kez hesaplanır ve saklanır.
        class Ucus { public float[] y, z; public int n; public float gelY, gelZ; }
        static readonly Dictionary<string, Ucus> ucuslar = new Dictionary<string, Ucus>();
        static Ucus UcusHesapla(string id)
        {
            Ucus u; if (ucuslar.TryGetValue(id, out u)) return u; var ly = new List<float>(); var lz = new List<float>();
            var M = new Match(41, new MatchOptions { easy = true, ogr = true, ders = new[] { id }, dersDongu = true }); Shuttle top = null;
            for (int i = 0; i < 60 * 14; i++)
            {
                M.Update(1 / 60f); M.events.Clear(); var s = M.s; if (top == null && s != null && s.from == "me" && !s.dead) { top = s; ly.Add(s.hy); lz.Add(s.hz); }
                if (top == null) continue; if (s != top || top.dead) break; ly.Add(top.y); lz.Add(top.z); if (top.z <= .02f) break;
            }
            u = new Ucus { y = ly.ToArray(), z = lz.ToArray(), n = ly.Count }; ucuslar[id] = u; return u;
        }
        VisualElement RehberUcus(Vurus v)
        {
            var kap = new VisualElement(); kap.AddToClassList("rehber-ucus"); kap.pickingMode = PickingMode.Ignore; var u = UcusHesapla(v.id); if (u.n < 3) { kap.style.display = DisplayStyle.None; return kap; }
            var ciz = new VisualElement { pickingMode = PickingMode.Ignore }; ciz.AddToClassList("rehber-ucus-ciz"); kap.Add(ciz);
            ciz.generateVisualContent += mgc =>
            {
                float W = ciz.contentRect.width, H = ciz.contentRect.height; if (float.IsNaN(W) || W < 40) return; var p = mgc.painter2D; p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round;
                float en = W - 24, tz = 3f; for (int i = 0; i < u.n; i++) tz = Mathf.Max(tz, u.z[i]); float ky = (H - 14) / tz; System.Func<float, float, Vector2> N = (y, z) => new Vector2(12 + (Court.L - y) / Court.L * en, H - 6 - z * ky);
                p.strokeColor = new Color(1, 1, 1, .45f); p.lineWidth = 2; p.BeginPath(); p.MoveTo(N(Court.L, 0)); p.LineTo(N(0, 0)); p.Stroke();
                foreach (float cy in new[] { Court.NET - Court.SSL, Court.NET + Court.SSL }) { var q = N(cy, 0); p.lineWidth = 1.5f; p.BeginPath(); p.MoveTo(q - new Vector2(0, 4)); p.LineTo(q + new Vector2(0, 2)); p.Stroke(); }
                p.strokeColor = Color.white; p.lineWidth = 3; p.BeginPath(); p.MoveTo(N(Court.NET, 0)); p.LineTo(N(Court.NET, 1.55f)); p.Stroke();
                // rakip saha hafif açık: top oraya düşer
                var a0 = N(0, 0); var a1 = N(Court.NET, 0); p.fillColor = new Color(1, 1, 1, .06f); p.BeginPath(); p.MoveTo(new Vector2(a1.x, 0)); p.LineTo(new Vector2(a0.x, 0)); p.LineTo(a0); p.LineTo(a1); p.ClosePath(); p.Fill();
                p.strokeColor = LIMON; p.lineWidth = 3; p.BeginPath(); p.MoveTo(N(u.y[0], u.z[0])); for (int i = 1; i < u.n; i++) p.LineTo(N(u.y[i], u.z[i])); p.Stroke();
                var b = N(u.y[0], u.z[0]); p.fillColor = Color.white; p.BeginPath(); p.Arc(b, 4, 0, 360); p.Fill(); var s = N(u.y[u.n - 1], 0); p.fillColor = LIMON; p.BeginPath(); p.Arc(s, 5, 0, 360); p.Fill();
            };
            var sen = Yazi(L.T("Sen"), 12, "rehber-ucus-ad"); sen.AddToClassList("rehber-ucus-ad--sen"); ciz.Add(sen); var rk = Yazi(L.T("Rakip"), 12, "rehber-ucus-ad"); rk.AddToClassList("rehber-ucus-ad--rakip"); ciz.Add(rk);
            return kap;
        }

        // ---- canlı sahne ----
        // Kare başı (UiKok.Update): sayfa açıkken sahne kamerası öğenin pikseline çizer; kapanınca bırakılır. Ayırma yok.
        void RehberTik()
        {
            var e = rehberSahne; bool acik = e != null && e.panel != null; if (!acik) { if (root.Sahne != null) root.SahneKapat(); rehberSahne = null; return; }
            float w = e.layout.width, h = e.layout.height, pw = doc.rootVisualElement.layout.width; if (float.IsNaN(w) || w < 20 || h < 20 || pw < 20) return;
            float s = Screen.width / pw; int en = Mathf.Clamp(Mathf.RoundToInt(w * s), 64, 1600), boy = Mathf.Clamp(Mathf.RoundToInt(h * s), 64, 1200); var S = root.Sahne;
            if (S == null || S.id != rehberSec || S.rt == null || S.rt.width != en || S.rt.height != boy) { root.SahneAc(rehberSec, en, boy); S = root.Sahne; rehberMac = null; }
            if (rehberResim.image != S.rt) rehberResim.image = S.rt; rehberResim.MarkDirtyRepaint();
            // parmak: gösteri boyunca topun üstünde; vuruştan sonra yerinde söner
            var M = S.M; var G = M.gosteri; var v = M.DersV; bool ciz = false;
            if (rehberMac != M) { rehberMac = M; rehberTut = false; }
            if (G.Acik && v != null)
            {
                bool dok = v.split && G.jest == "dokun"; if (!G.vurdu || !rehberTut)
                {
                    Vector3 d = dok ? Kit.W(M.op.x, M.op.y, 1.1f) : v.servis != null ? Kit.W(M.me.x + M.me.el * .95f, M.me.y, 1.25f) : M.s != null ? Kit.W(M.s.x, M.s.y, M.s.z) : Kit.W(M.me.x, M.me.y, 1.5f);
                    var vp = S.kam.WorldToViewportPoint(d); rehberTut = vp.z > 0; rehberM = new Vector2(vp.x * w, (1 - vp.y) * h); rehberEgim = 0;
                    if (v.capraz && M.s != null) { float k = M.DersYon(); var a = root.cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, 0)); var b = root.cam.WorldToScreenPoint(Kit.W(M.s.x + k * .6f, M.s.y - .6f, 0));   /* eğim maç kamerasından: maçta parmağın eğileceği kadar */ if (a.z > 0 && b.z > 0) rehberEgim = Mathf.Clamp(Mathf.Atan2(b.x - a.x, Mathf.Max(1, b.y - a.y)) * Mathf.Rad2Deg, -62, 62); }
                }
                rehberIz = G.iz; rehberBosluk = v.servis == null; rehberMs = (G.T - G.once) * 1000; ciz = rehberTut;
            }
            else rehberTut = false;
            rehberCiz = ciz; if (ciz || !rehberTemiz) { rehberParmak.MarkDirtyRepaint(); rehberTemiz = !ciz; }
            RehberElYaz(ciz, h);
        }
        Vector2 RehberNokta(int i, float k) { float r = rehberEgim * Mathf.Deg2Rad, cs = Mathf.Cos(r), sn = Mathf.Sin(r), x = rehberIz.x[i], y = rehberIz.y[i]; return rehberM + new Vector2(x * cs - y * sn, x * sn + y * cs) * k; }
        static float RehberOlcek(float h) { return h / 430f; }   // yolun en uzunu (210) sahnenin yarısı: top baş üstündeyken de ok ve el sahnenin içinde
        int RehberYer() { int p = 0; for (int i = 0; i < rehberIz.n; i++) if (rehberIz.t[i] <= rehberMs) p = i; return p; }
        void RehberElYaz(bool ciz, float h)
        {
            // El yalnız yaklaşırken ve basılı tutarken görünür, hareket başlayınca .12 sn'de solar: vuruşun kendisini (top, raket, baş) örtmesin;
            // hareketi noktanın ve kuyruğun kendisi gösterir.
            // Yalnız dönüşüm ve saydamlık yazılır: genişlik/display her karede sayfayı yeniden yerleştirirdi (docs/performans.md, duran sayfa).
            float op = ciz ? Mathf.Clamp01((rehberMs + 420) / 200) * (1 - Mathf.Clamp01((rehberMs - rehberIz.bekle - 20) / 120)) : 0;
            if (op <= .01f) { if (rehberElOp > 0) { rehberElOp = 0; rehberEl.style.opacity = 0; } return; }
            float bas = Mathf.Clamp01((rehberMs + 160) / 160), b = Mathf.Clamp(h * .22f, 40, 72) / REHBER_EL, e = REHBER_EL * b * Mathf.Lerp(1.12f, 1, bas); var t = RehberNokta(RehberYer(), RehberOlcek(h)); bool sol = root.Sahne != null && root.Sahne.M.me.el < 0;
            rehberElOp = op; rehberEl.style.opacity = op; float s = e / REHBER_EL; rehberEl.style.scale = new Scale(new Vector3(sol ? -s : s, s, 1)); rehberEl.style.translate = new Translate(t.x + e * (sol ? .36f : -.36f), t.y - e * .10f + (1 - bas) * 8, 0);
        }
        const float REHBER_EL = 72; float rehberElOp;
        void RehberParmakCiz(MeshGenerationContext mgc)
        {
            if (!rehberCiz || rehberIz == null || rehberIz.n < 2) return; float h = rehberParmak.contentRect.height, k = RehberOlcek(h); var p = mgc.painter2D; p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round; var z = rehberIz; int n = z.n, i0 = 0; while (i0 < n - 1 && z.t[i0 + 1] <= z.bekle) i0++;
            float al = 1 - Mathf.Clamp01((rehberMs - z.Sure) / 300);
            if (z.Sure > 100 && n - i0 > 3)
            {
                for (int g = 0; g < 2; g++)
                {
                    p.strokeColor = g == 0 ? new Color(.05f, .08f, .16f, .4f * al) : new Color(1, 1, 1, .8f * al); p.lineWidth = g == 0 ? 7 : 4; p.BeginPath(); bool cizik = false; for (int i = i0; i < n; i++) { if (rehberBosluk && z.x[i] * z.x[i] + z.y[i] * z.y[i] < 324) { cizik = false; continue; } var np = RehberNokta(i, k); if (cizik) p.LineTo(np); else { p.MoveTo(np); cizik = true; } } p.Stroke();   // topun çevresi açık kalır
                    var q = RehberNokta(n - 1, k); var d = (q - RehberNokta(Mathf.Max(i0, n - 4), k)).normalized; float a = Mathf.Atan2(d.y, d.x), b = 13; p.BeginPath(); p.MoveTo(q - new Vector2(Mathf.Cos(a - .65f), Mathf.Sin(a - .65f)) * b); p.LineTo(q); p.LineTo(q - new Vector2(Mathf.Cos(a + .65f), Mathf.Sin(a + .65f)) * b); p.Stroke();
                }
            }
            int yer = RehberYer(); for (int i = Mathf.Max(1, i0); i <= yer; i++) { float yas = (rehberMs - z.t[i]) / 400f; if (yas >= 1) continue; p.strokeColor = new Color(LIMON.r, LIMON.g, LIMON.b, (1 - yas) * .9f); p.lineWidth = 2 + 8 * (1 - yas); p.BeginPath(); p.MoveTo(RehberNokta(i - 1, k)); p.LineTo(RehberNokta(i, k)); p.Stroke(); }
            if (rehberMs < -160 || rehberMs > z.Sure + 420) return; var t = RehberNokta(yer, k);
            if (z.bekle > 0 && rehberMs > 0 && rehberMs < z.bekle + 30) { p.strokeColor = Color.white; p.lineWidth = 3; p.BeginPath(); p.Arc(t, 18, -90, -90 + 360 * Mathf.Clamp01(rehberMs / z.bekle)); p.Stroke(); }
            if (z.Sure < 100 && rehberMs > 0) { float o = Mathf.Clamp01(rehberMs / 420); p.strokeColor = new Color(LIMON.r, LIMON.g, LIMON.b, 1 - o); p.lineWidth = 3; p.BeginPath(); p.Arc(t, 10 + 26 * o, 0, 360); p.Stroke(); }
            if (rehberMs <= z.Sure) { p.fillColor = new Color(LIMON.r, LIMON.g, LIMON.b, .7f); p.BeginPath(); p.Arc(t, 7, 0, 360); p.Fill(); }
        }

        // ---- Antrenman'daki bölümler ----
        // Altı ders, sırayla; ilk bitmeyen "Sıradaki" işaretini alır. Dokununca ders kaldığı vuruştan başlar (öğrenilenler atlanır).
        void DersBolumleri(VisualElement c)
        {
            c.Add(GrupSatir(L.T("Vuruş dersleri"), Yazi(GameRoot.OgrenilenSay(null) + "/" + Rehber.LISTE.Length, 14, "soluk"))); var l = new List<VisualElement>(); bool siraVar = false;
            foreach (var g in Rehber.GRUP)
            {
                string gid = g.id; int n = GameRoot.OgrenilenSay(gid), m = Rehber.Gruptan(gid).Count; bool bitti = n >= m, sira = !bitti && !siraVar; siraVar |= sira;
                var s = new VisualElement(); s.AddToClassList("liste-satir"); s.AddToClassList("rehber-grup"); s.AddToClassList("basilir"); s.EnableInClassList("rehber-satir--secili", sira); var yz = new VisualElement(); yz.AddToClassList("rehber-yazi"); yz.pickingMode = PickingMode.Ignore; s.Add(yz);
                yz.Add(Yazi(L.T(g.ad), 16, "kalin")); yz.Add(Yazi((sira ? L.T("Sıradaki") + " · " : "") + L.T(g.alt), 12, "soluk")); var ck = Cubuk(n / (float)m, LIMON, 4); ck.style.marginTop = 6; yz.Add(ck);
                if (bitti) s.Add(Ikon(Ikonlar.Tik, 18, LIMON)); else s.Add(Sayac(n, m)); s.Add(Ikon(Ikonlar.Oyna, 16, YAZI));
                s.AddManipulator(new Clickable(() => { Tik(); root.DersOyna(gid); })); Erisim.Etiket(s, (sira ? L.T("Sıradaki") + ", " : "") + L.T("Ders") + ", " + L.T(g.ad) + ", " + L.T(g.alt) + ", " + n + "/" + m, "dugme"); l.Add(s);
            }
            c.Add(ListeGrup(l.ToArray())); var gs = GitSatir(L.T("Nasıl oynanır"), K > 1.35f ? null : L.T("Bütün vuruşlar"), () => SayfaAc(Gezinti.NASIL)); gs.style.marginTop = 8; gs.style.marginBottom = 8; c.Add(gs);
        }
    }
}
