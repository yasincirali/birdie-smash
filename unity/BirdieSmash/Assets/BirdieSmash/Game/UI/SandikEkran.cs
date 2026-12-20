// Görev sandığı ekranı (2026-12-20, öneri belgesi #7; kural Core/GorevSandik). İki yer:
//  - Oyna'da tek satır (günlük hediye ile seviye satırının arasında): sandık simgesi, "Görev sandığı", çentik çubuğu ve içindeki
//    eşyanın adı; sağda "7/12". Dolunca kenar turuncu olur ve sağ blok "Aç ›" der. Nokta, nabız, geri sayım yok (§8, §10).
//  - Satıra dokununca açılış anı (seviye anının iskeleti, AniIskelet): dolu değilse sandığın 12 çentiği, içindeki eşya ve tek
//    cümle kural; doluysa "Sandığı aç". Basınca ödül ÖNCE verilir (GorevSandik.Ac, tek EkoYaz: uygulama anın ortasında kapansa
//    da ödül kaybolmaz), sonra an oynar: sandık üç kez sallanır (.36 sn), kapak menteşesinden kalkıp söner (.26 sn, sahnenin içinde kalır: başlığın üstüne binmez), eşya kartı
//    büyüyerek çıkar (.26 sn); ses: seçim tıkı + ödül arpeji, titreşim "win". Eşyada "Dolap'ta gör" (sayfası açılır, vitrinde
//    giydirilir), Tüy'de kapanınca şeride uçar. Hareketi azalt: sallanma ve kapak yok, kart .2 sn'de solarak gelir.
//  - Dolu sandık Oyna sekmesinin "hazır" noktasını yakar (Game/UI/HazirNokta.cs, kimlik "gorev_sandigi"); açılınca söner.
// Çizim Painter2D ile (yeni doku/PNG yok): gövde güneş sarısı, kuşak koyu sarı, kontur CTA mürekkebi; kapak ayrı öğe ki dönebilsin.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Menü çubuğu/sekme noktası kancası (başka thread bağlar): açılacak sandık var mı.
        public bool SandikHazir() { return Ayar.gear != null && GorevSandik.Hazir(Ayar.gear, Ayar.gorev); }

        static readonly Color SANDIK_GOVDE = Kit.Hex("#FFC93C"), SANDIK_KUSAK = Kit.Hex("#E9A21E"), SANDIK_KONTUR = Kit.Hex("#1B2340"), SANDIK_KILIT = Kit.Hex("#C9EE4B");

        // Ekran turu (Game/EkranTuruSandik.cs) için: son kurulan satırdan anı açar, "Sandığı aç"a basar. Oyuncu yolu aynı yöntemler.
        VisualElement sandikK, sandikSatirSon; Action sandikAcEylem; static bool sandikNoktaKayitli;
        public bool SandikAniAc() { if (sandikK == null || sandikK.panel == null) return false; SandikAni(sandikK, sandikSatirSon); return true; }
        public void SandikAniKapat() { if (sandikAni != null) sandikAni.RemoveFromHierarchy(); sandikAni = null; sandikAcEylem = null; }
        public bool SandikAcBas() { var a = sandikAcEylem; if (a == null) return false; a(); return true; }

        // ---- Oyna satırı ----
        VisualElement SandikSatir(VisualElement k)
        {
            var g = Ayar.gear; if (g == null) return null; int gt = Ayar.gorev;
            GorevSandik.Baslat(g, gt);   // ilk kurulumda bir kez (sonra hiçbir şey yazmaz)
            if (!sandikNoktaKayitli) { sandikNoktaKayitli = true; HazirKaydet("gorev_sandigi", Sekme.Oyna, () => Ayar.gear != null && GorevSandik.Hazir(Ayar.gear, Ayar.gorev), "Açılacak görev sandığı var"); HazirYenile(); }
            int K = GorevSandik.KAPASITE, p = GorevSandik.Ilerleme(g, gt), bek = GorevSandik.Bekleyen(g, gt);
            var ic = GorevSandik.Icerik(g, GorevSandik.Siradaki(g)); string icAd = SandikIcAd(ic);
            var d = new VisualElement(); d.AddToClassList("sv-hedef"); d.AddToClassList("sandik-satir"); if (bek > 0) d.AddToClassList("sandik-satir--hazir");
            var simge = SandikCizim(28, false); simge.AddToClassList("sandik-satir-simge"); d.Add(simge);
            var sol = new VisualElement(); sol.AddToClassList("sv-hedef-sol"); sol.pickingMode = PickingMode.Ignore; d.Add(sol);
            string bas = L.T("Görev sandığı");
            sol.Add(Yazi(bas, 14, "kalin"));
            if (bek == 0) { var cb = Cubuk(p / (float)K, ALTIN, 5); cb.AddToClassList("sv-hedef-cubuk"); sol.Add(cb); }
            var a = Yazi(L.T("İçinde: {0}", icAd), 12, "soluk"); a.AddToClassList("sv-hedef-ac"); sol.Add(a);
            var sag = new VisualElement(); sag.AddToClassList("sv-hedef-sag"); sag.pickingMode = PickingMode.Ignore; d.Add(sag);
            if (bek > 0) sag.Add(Yazi(L.T("Aç") + " ›", 15, "kalin")); else sag.Add(Yazi(p + "/" + K, 16, "rakam"));
            d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() => { Tik(); SandikAni(k, d); })); sandikK = k; sandikSatirSon = d;
            Erisim.Etiket(d, bas + ", " + (bek > 0 ? L.T("Sandık dolu") + ", " + L.T("Sandığı aç") : L.T("{0}/{1} görev", p, K)) + ", " + L.T("İçinde: {0}", icAd), "dugme");
            return d;
        }
        static string SandikIcAd(SandikIcerik ic) { return ic.Esya ? L.T(ic.oge.ad) : L.T("+{0} Tüy", ic.tuy); }

        // ---- açılış anı ----
        VisualElement sandikAni;
        void SandikAni(VisualElement k, VisualElement satir)
        {
            if (sandikAni != null) sandikAni.RemoveFromHierarchy(); sandikAcEylem = null;
            var g = Ayar.gear; int gt = Ayar.gorev, K = GorevSandik.KAPASITE;
            var o = new VisualElement(); o.AddToClassList("seviye-ani"); o.AddToClassList("sandik-ani"); sandikAni = o; kok.Add(o);
            bool kapandi = false; int tuyOnce = -1;
            Action kapat = () =>
            {
                if (kapandi) return; kapandi = true; if (sandikAni == o) { sandikAni = null; sandikAcEylem = null; } AniSondur(o);
                if (tuyOnce >= 0) RekTuyUcur(tuyOnce, satir);
                if (k != null) k.schedule.Execute(() => OynaKur(k));
            };
            VisualElement ey; var ic = AniIskelet(o, kapat, out ey);
            ic.Add(Yazi(L.T("Görev sandığı"), 14, "seviye-ust"));
            var sahne = new VisualElement(); sahne.AddToClassList("sandik-sahne"); sahne.pickingMode = PickingMode.Ignore; ic.Add(sahne);
            var cizim = SandikCizim(132, true); sahne.Add(cizim); var kapak = cizim.Q<VisualElement>("sandik-kapak");
            int p = GorevSandik.Ilerleme(g, gt), bek = GorevSandik.Bekleyen(g, gt);
            var icerik = GorevSandik.Icerik(g, GorevSandik.Siradaki(g));
            var bilgi = new VisualElement(); bilgi.AddToClassList("sandik-bilgi"); ic.Add(bilgi);
            if (bek == 0)
            {
                bilgi.Add(Centikler(p, K));
                bilgi.Add(Yazi(L.T("{0}/{1} görev", p, K), 24, "rakam"));
                bilgi.Add(IcerikKart(icerik, L.T("İçinde"), true));
                var ku = Yazi(L.T("Maç görevlerini bitirdikçe dolar. İlerleme hiç silinmez, süre yok."), 14, "soluk"); ku.AddToClassList("sandik-kural"); bilgi.Add(ku);
                ey.Add(Dugme(L.T("Tamam"), kapat, "dugme--birincil"));
                Erisim.Etiket(ic, L.T("Görev sandığı") + ", " + L.T("{0}/{1} görev", p, K) + ", " + L.T("İçinde: {0}", SandikIcAd(icerik)), "metin");
            }
            else
            {
                bilgi.Add(Yazi(L.T("Sandık dolu"), 24, "kalin"));
                if (bek > 1) bilgi.Add(Yazi(L.T("{0} sandık daha bekliyor", bek - 1), 14, "soluk"));
                bilgi.Add(IcerikKart(icerik, L.T("İçinde"), true));   // içindeki önceden görünür (şans yok)
                VisualElement acDug = null;
                Action ac = () =>
                {
                    if (kapandi || acDug == null || !acDug.enabledSelf) return; acDug.SetEnabled(false); sandikAcEylem = null;
                    int once = g.eko.tuy; var ver = GorevSandik.Ac(g, Ayar.gorev); if (ver == null) { kapat(); return; }
                    Ayar.KaydetSonra(); kirli[(int)Sekme.Soyunma] = true; kirli[(int)Sekme.Profil] = true; ustKirli = true; HazirYenile();
                    if (!ver.Esya) tuyOnce = once;
                    Olcum.Kaydet(Olcum.OYUN, "gorev_sandigi_acildi", "no", GorevSandik.Acilan(g), "tur", ver.Esya ? ver.kat : "tuy", "deger", ver.Esya ? ver.oge.fiyat : ver.tuy);
                    SandikAcAni(cizim, kapak, bilgi, ey, ver, kapat);
                };
                acDug = Dugme(L.T("Sandığı aç"), ac, "dugme--birincil"); sandikAcEylem = ac;
                ey.Add(acDug); ey.Add(Dugme(L.T("Şimdi değil"), kapat, "dugme--hayalet"));
                Erisim.Etiket(ic, L.T("Görev sandığı") + ", " + L.T("Sandık dolu"), "metin");
                if (!Ayar.reduce) Salla(cizim, 2, 2.5f, 320);   // dolu sandık bir kez kıpırdar (açılışı çağırır), sürekli değil
            }
            root.sfx.UiSes("pop");
            if (Ayar.reduce) return;
            o.style.opacity = 0f; o.experimental.animation.Start(0f, 1f, 220, (v, t) => v.style.opacity = t);
            CanliTut(o, 600);
        }

        void SandikAcAni(VisualElement cizim, VisualElement kapak, VisualElement bilgi, VisualElement ey, SandikIcerik ver, Action kapat)
        {
            bilgi.Clear(); ey.Clear();
            var kart = IcerikKart(ver, ver.Esya ? L.T("Yeni eşya") : L.T("Sandıktan çıktı")); kart.AddToClassList("sandik-kart--buyuk"); bilgi.Add(kart);
            var g = Ayar.gear; int gt = Ayar.gorev, K = GorevSandik.KAPASITE, bek = GorevSandik.Bekleyen(g, gt);
            var sira = Yazi(bek > 0 ? L.T("{0} sandık daha bekliyor", bek) : L.T("Sıradaki") + " · " + L.T("{0}/{1} görev", GorevSandik.Ilerleme(g, gt), K), 12, "soluk"); sira.AddToClassList("sandik-sira"); bilgi.Add(sira);
            if (ver.Esya)
            {
                string dk = ver.kat + "|" + ver.oge.id;
                ey.Add(Dugme(L.T("Dolap'ta gör"), () => { kapat(); SekmeAc(Sekme.Soyunma); SeviyeDene(dk); }, "dugme--birincil"));
                ey.Add(Dugme(L.T("Tamam"), kapat, "dugme--hayalet"));
            }
            else ey.Add(Dugme(L.T("Tamam"), kapat, "dugme--birincil"));
            Erisim.Etiket(kart, (ver.Esya ? L.T("Yeni eşya") : L.T("Sandıktan çıktı")) + ", " + SandikIcAd(ver), "metin");
            root.sfx.UiSes("sec");
            if (Ayar.reduce)
            {
                if (kapak != null) kapak.style.opacity = 0f;
                kart.style.opacity = 0f; kart.experimental.animation.Start(0f, 1f, 200, (v, t) => v.style.opacity = t);
                root.sfx.UiSes("odul"); return;
            }
            // 1) sallanma .36 sn, 2) kapak .26 sn, 3) kart .26 sn (toplam ~.9 sn; dokunuş beklemez, düğmeler hemen basılır)
            kart.style.opacity = 0f; kart.style.scale = new Scale(Vector3.one * .6f);
            Salla(cizim, 3, 5f, 360);
            if (kapak != null) kapak.schedule.Execute(() =>
            {
                kapak.experimental.animation.Start(0f, 1f, 260, (v, t) =>
                {
                    float e = 1 - Mathf.Pow(1 - t, 3); v.style.rotate = new Rotate(new Angle(-28 * e, AngleUnit.Degree)); v.style.translate = new Translate(-4 * e, -10 * e, 0); v.style.opacity = 1 - t;
                });
                Yerel.Hap("win");
            }).StartingIn(360);
            kart.schedule.Execute(() =>
            {
                root.sfx.UiSes("odul");
                kart.experimental.animation.Start(0f, 1f, 260, (v, t) =>
                {
                    float e = 1 - Mathf.Pow(1 - t, 3), y = 1 + .08f * Mathf.Sin(Mathf.PI * t); v.style.opacity = Mathf.Clamp01(t * 1.6f); v.style.scale = new Scale(Vector3.one * Mathf.Lerp(.6f, 1f, e) * y);
                });
            }).StartingIn(520);
            CanliTut(cizim, 1000);
        }

        // Yatay sallanma (dönme, merkez alttan): n gidiş-dönüş, genlik derece, süre ms. Yalnız rotate (yerleşim yok).
        static void Salla(VisualElement v, int n, float derece, int ms)
        {
            v.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100), 0);
            v.experimental.animation.Start(0f, 1f, ms, (e, t) => e.style.rotate = new Rotate(new Angle(derece * (1 - t) * Mathf.Sin(t * n * 2 * Mathf.PI), AngleUnit.Degree)))
                .OnCompleted(() => v.style.rotate = StyleKeyword.Null);
        }

        // 12 çentik: dolu = dolu daire, boş = halka (yalnız renkle değil, biçimle).
        VisualElement Centikler(int p, int K)
        {
            var r = new VisualElement(); r.AddToClassList("sandik-centik"); r.pickingMode = PickingMode.Ignore;
            for (int i = 0; i < K; i++) { var c = new VisualElement(); c.AddToClassList("sandik-centik-oge"); if (i < p) c.AddToClassList("sandik-centik-oge--dolu"); r.Add(c); }
            return r;
        }

        // İçerik kartı: küçük resim (Dolap önbelleğinde hazırsa; ödül anına çizim işi girmez), ad, nadirlik ya da Tüy.
        // ciz: önbellekte yoksa küçük resim Dolap kuyruğuna girer (yalnız açılıştan önceki kartta; ödül anına çizim işi girmez,
        // açılışta aynı eşya önbellekten gelir).
        VisualElement IcerikKart(SandikIcerik ic, string ust, bool ciz = false)
        {
            var kart = new VisualElement(); kart.AddToClassList("sandik-kart"); kart.pickingMode = PickingMode.Ignore;
            kart.Add(Yazi(ust, 12, "soluk"));
            var sat = Satir("sandik-kart-satir"); sat.pickingMode = PickingMode.Ignore; kart.Add(sat);
            if (ic.Esya)
            {
                var rs = Portre.DeneHazir(ic.kat, ic.oge.id);
                if (rs != null || ciz)
                {
                    var im = new Image { image = rs, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; im.AddToClassList("sandik-kart-resim"); sat.Add(im);
                    if (rs == null) KucukSiraya(im, ic.kat, ic.oge.id);
                }
                var yz = new VisualElement(); yz.pickingMode = PickingMode.Ignore; yz.style.flexShrink = 1; sat.Add(yz);
                yz.Add(Yazi(L.T(ic.oge.ad), 18, "kalin"));
                string nd = NadirAd(ic.oge.nadir); if (nd != null) yz.Add(Yazi(nd, 12, "koz-nadir koz-nadir--" + ic.oge.nadir));
            }
            else { sat.Add(Ikon(Ikonlar.Tuy, 22, ALTIN)); sat.Add(Yazi(L.T("+{0} Tüy", Sayi(ic.tuy)), 22, "rakam")); }
            return kart;
        }

        // Sandık çizimi: gövde + kapak (ayrı öğe, menteşe sol alt). px = genişlik (yükseklik ~.82 px).
        VisualElement SandikCizim(float px, bool buyuk)
        {
            float w = px, h = px * .82f, kh = h * .36f;   // kapak yüksekliği
            var kap = new VisualElement(); kap.AddToClassList("sandik-cizim"); kap.pickingMode = PickingMode.Ignore; kap.style.width = w; kap.style.height = h; kap.style.flexShrink = 0;
            float lw = Mathf.Max(1.5f, px * (buyuk ? .028f : .07f));
            var govde = new VisualElement(); govde.pickingMode = PickingMode.Ignore; govde.style.position = Position.Absolute; govde.style.left = 0; govde.style.right = 0; govde.style.bottom = 0; govde.style.height = h - kh + lw;
            govde.generateVisualContent += mgc =>
            {
                var r = govde.contentRect; if (float.IsNaN(r.width) || r.width < 4) return; var pt = mgc.painter2D; float m = lw / 2, R = r.width * .08f;
                pt.lineWidth = lw; pt.strokeColor = SANDIK_KONTUR; pt.fillColor = SANDIK_GOVDE; pt.lineJoin = LineJoin.Round;
                KutuYol(pt, new Rect(m, m, r.width - lw, r.height - lw), R, false, true); pt.Fill(); pt.Stroke();
                pt.fillColor = SANDIK_KUSAK; float bw = r.width * .14f;   // iki dikey kuşak
                foreach (float x in new[] { r.width * .18f, r.width * .82f - bw }) { pt.BeginPath(); pt.MoveTo(new Vector2(x, m)); pt.LineTo(new Vector2(x + bw, m)); pt.LineTo(new Vector2(x + bw, r.height - m)); pt.LineTo(new Vector2(x, r.height - m)); pt.ClosePath(); pt.Fill(); pt.Stroke(); }
                float kw = r.width * .2f, kx = r.width / 2 - kw / 2, ky = m;   // kilit (kapakla gövdenin birleşiminde)
                pt.fillColor = SANDIK_KILIT; KutuYol(pt, new Rect(kx, ky, kw, r.height * .38f), kw * .25f, true, true); pt.Fill(); pt.Stroke();
                pt.fillColor = SANDIK_KONTUR; pt.BeginPath(); pt.Arc(new Vector2(r.width / 2, ky + r.height * .17f), kw * .14f, new Angle(0, AngleUnit.Degree), new Angle(360, AngleUnit.Degree)); pt.Fill();
            };
            kap.Add(govde);
            var kapak = new VisualElement { name = "sandik-kapak" }; kapak.pickingMode = PickingMode.Ignore; kapak.style.position = Position.Absolute; kapak.style.left = 0; kapak.style.right = 0; kapak.style.top = 0; kapak.style.height = kh;
            kapak.style.transformOrigin = new TransformOrigin(Length.Percent(4), Length.Percent(100), 0);
            kapak.generateVisualContent += mgc =>
            {
                var r = kapak.contentRect; if (float.IsNaN(r.width) || r.width < 4) return; var pt = mgc.painter2D; float m = lw / 2;
                pt.lineWidth = lw; pt.strokeColor = SANDIK_KONTUR; pt.fillColor = SANDIK_GOVDE; pt.lineJoin = LineJoin.Round;
                // kubbeli kapak: alt düz, üst yay
                float x0 = m, x1 = r.width - m, y1 = r.height - m, tep = m;
                pt.BeginPath(); pt.MoveTo(new Vector2(x0, y1)); pt.LineTo(new Vector2(x0, r.height * .45f));
                pt.BezierCurveTo(new Vector2(x0, tep), new Vector2(x1, tep), new Vector2(x1, r.height * .45f)); pt.LineTo(new Vector2(x1, y1)); pt.ClosePath(); pt.Fill(); pt.Stroke();
                pt.fillColor = SANDIK_KUSAK; float bw = r.width * .14f;
                foreach (float x in new[] { r.width * .18f, r.width * .82f - bw })
                { pt.BeginPath(); pt.MoveTo(new Vector2(x, y1)); pt.LineTo(new Vector2(x, r.height * .22f)); pt.LineTo(new Vector2(x + bw, r.height * .18f)); pt.LineTo(new Vector2(x + bw, y1)); pt.ClosePath(); pt.Fill(); pt.Stroke(); }
            };
            kap.Add(kapak);
            return kap;
        }
        // Köşeleri yuvarlak dikdörtgen yolu (ust/alt: o kenarın köşeleri yuvarlansın mı).
        static void KutuYol(Painter2D pt, Rect r, float R, bool ust, bool alt)
        {
            float ru = ust ? R : 0, ra = alt ? R : 0; pt.BeginPath();
            pt.MoveTo(new Vector2(r.xMin + ru, r.yMin)); pt.LineTo(new Vector2(r.xMax - ru, r.yMin)); if (ru > 0) pt.ArcTo(new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMin + ru), ru);
            pt.LineTo(new Vector2(r.xMax, r.yMax - ra)); if (ra > 0) pt.ArcTo(new Vector2(r.xMax, r.yMax), new Vector2(r.xMax - ra, r.yMax), ra);
            pt.LineTo(new Vector2(r.xMin + ra, r.yMax)); if (ra > 0) pt.ArcTo(new Vector2(r.xMin, r.yMax), new Vector2(r.xMin, r.yMax - ra), ra);
            pt.LineTo(new Vector2(r.xMin, r.yMin + ru)); if (ru > 0) pt.ArcTo(new Vector2(r.xMin, r.yMin), new Vector2(r.xMin + ru, r.yMin), ru);
            pt.ClosePath();
        }
    }
}
