// ServisYonOlc: servislerin Unity'siz ölçümü ve kapısı (2026-12-31, yasin'in servis yönergesi §16–17). Kullanım: servis_olc.sh.
//  Core ile PlayerView/ShuttleView'in kendisi derlenir; UnityEngine yerine taklit/ geçer, karakterler FBX'ten çevrilir (cevir.py). Klipler, kemik
//  zinciri ve servis kodu gerçektir; gölgelendirici, ışık ve animasyon karıştırması yaklaşıktır: resimleri Unity çıktısı DEĞİLDİR.
//  olc  : tür × kutu × hedef × kare hızı × el × beden × ben/rakip × azaltılmış hareket; hedefi tutmayan satırda çıkış kodu 1.
//  kare : bir servisin kareleri (ham rgb) ve üstüne çizilecek noktalar (json satırı); servis_resim.py resim ve video yapar.
//  tutus, kayma, elyeri: topun elde yeri, elin sapta yeri ve vuruştan sonra ayağın yerde sürünmesi; kapıda da koşar. ralli: bot maçında vuruş çevresinde ayak kayması (yalnız ölçüm).
//  sure : kare başına PlayerView süresi ve ayırdığı bellek (bu makinede; telefon ölçümü değildir).
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Linq; using System.Reflection; using System.Text;
using UnityEngine; using BirdieSmash.Core; using BirdieSmash.Game;

static class ServisYonOlc
{
    static readonly BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance; static Dictionary<string, string> arg;
    static string G(string k, string v) { string x; return arg.TryGetValue(k, out x) ? x : v; }
    // Hedefler (yönerge §17). Kare hızı düşükken temas karesi temasın kendisinden bir kareye kadar sonradır; sınır yine aynı.
    const float YAN = 1;   // backhand kısa ve flick: temas yeri iki omuzun arasında (hedefe bakan çerçevede, omuzların ortasından; yarı omuz genişliği)
    const float YUZ = 5, MANTAR_MM = 5, TOP_UST = 1.15f, AYAK_MM = 5, KEMIK = .001f;
    // Kolun gövde kesitine girişi (kol kalınlığı dahil, m). Yumurta gövdeli Tüycük ve kabuklu hamam böceğinde kol zaten göbeğe yaslı; sınır, önceki sürümün uzun servisi kadar.
    const float KOL = .05f, KOL_GOBEK = .12f, KOL_SOL = .08f;   // solakta poz aynanın kendisi, kesitler ise sağ elin ölçüsü (3–7 cm sahte fark)

    static Transform kok; static PlayerView pm, po; static ShuttleView sv; static Transform mantar; static Camera cam; static readonly List<Light> isik = new List<Light>(); static System.Random dt;
    static int Main(string[] a)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; arg = a.Skip(1).Select(x => x.Split('=', 2)).ToDictionary(x => x[0], x => x[1]);
        Resources.KOK = G("repo", "") + "/unity/BirdieSmash/Assets/Resources/"; Resources.VERI = G("veri", "") + "/"; KariyerVeri.Kaynak = ad => { var t = Resources.Load<TextAsset>("veri/" + ad); return t != null ? t.text : null; };
        RenderSettings.ambientSkyColor = Kit.Hex("#a9b6bd"); RenderSettings.ambientEquatorColor = Kit.Hex("#77858c"); RenderSettings.ambientGroundColor = Kit.Hex("#3a4a40");
        Ayar.Yukle(); Ayar.model = G("model", "oyuncak"); Ayar.reduce = false; Ayar.antrenman = false; bool sol = G("solak", "0") == "1"; dt = new System.Random(3);
        Sahne(); pm = Figur(true, sol); po = Figur(false, sol); sv = ShuttleView.Build(kok); foreach (var t in sv.GetComponentsInChildren<Transform>(true)) if (t.name == "mantar") mantar = t;
        if (a[0] == "elyeri") return ElYeri(sol);
        if (a[0] == "gorun") return Gorun(sol);
        if (a[0] == "kayma") return Kayma(sol); if (a[0] == "gir") return Gir(sol); if (a[0] == "tutus") return Tutus(sol); if (a[0] == "ralli") return Ralli(sol); return a[0] == "olc" ? Olc(sol) : a[0] == "sure" ? Sure(sol) : Kare(sol);
    }

    // elyeri: elin saptaki yeri. Dört parmağın sap boyunca kapladığı yer temasta sargının içinde kalır, uzun serviste kısadakinden sapın ucuna yakındır; el sapta 60 karede
    // kare başına ELKAY'dan çok kaymaz (tutuş değişirken tek karede atlamasın). Solak aynanın kendisidir, ayrıca ölçülmez. m, sap ekseninde; 0: sapın elin bağlandığı yeri, + raket kafasına.
    const float ELKAY = .02f, ELPAY = .015f;
    static int ElYeri(bool sol)
    {
        int hata = 0; foreach (var kim in new[] { "me", "op" }) { float kisa = 9; foreach (var tur in new[] { "kisa", "flick", "yuksek" })
        {
            var M = Mac(kim, "R", tur, sol, false); if (M == null) continue; var o = kim == "me" ? M.me : M.op; var p = kim == "me" ? pm : po; Func<string, object> A = n => typeof(PlayerView).GetField(n, F | BindingFlags.Public).GetValue(p);
            float son = float.NaN, enb = 0, bek = 0, lo = 9, hi = -9, orta = float.NaN, g0 = 9, g1 = -9; bool at = false, bitti = false;
            for (int i = 0; i < 240 && !(M.s != null && !M.s.serve); i++)
            {
                if (i == 40 && kim == "me") At(M, tur, 0); Bir(M, 1 / 60f); var kf = (Transform)A("kafa"); var pv = kf.parent; var kp = (Transform[])A("tutKemik"); if (kp == null || kp[6] == null) continue; Vector3 s = kf.localPosition.normalized; float ol = pv.lossyScale.x, x = Vector3.Dot(pv.InverseTransformPoint(kp[6].position), s) * ol;
                if (g0 > 8) foreach (var mf in pv.GetComponentsInChildren<MeshFilter>(true)) if (mf.name.StartsWith("raket_sap")) foreach (var v in mf.sharedMesh.vertices) { float y = Vector3.Dot(pv.InverseTransformPoint(mf.transform.TransformPoint(v)), s) * ol; g0 = Math.Min(g0, y); g1 = Math.Max(g1, y); }
                if (i == 35) bek = x; if (i > 30 && !float.IsNaN(son)) enb = Math.Max(enb, Math.Abs(x - son)); son = x; if (o.svAnim != null) at = true;
                if (at && !bitti && M.s != null) { bitti = true; orta = x; for (int q = 3; q < 15; q++) { float y = Vector3.Dot(pv.InverseTransformPoint(kp[q].position), s) * ol; lo = Math.Min(lo, y); hi = Math.Max(hi, y); } }
            }
            if (tur == "kisa") kisa = orta; bool kotu = !bitti || lo < g0 || hi > g1 + ELPAY || enb > ELKAY || tur == "flick" && Math.Abs(orta - kisa) > .002f || tur == "yuksek" && orta > kisa - .08f;
            if (kotu) { hata++; Console.Error.WriteLine($"HATA {Ayar.model} {(sol ? "sol" : "sağ")} {kim} {tur}: el sapta {lo * 100:F1}..{hi * 100:F1} cm (sargı {g0 * 100:F1}..{g1 * 100:F1}), karede en çok {enb * 1000:F0} mm"); }
            Console.WriteLine($"{Ayar.model},{(sol ? "sol" : "sag")},{kim},{tur},{bek:F3},{orta:F3},{lo:F3},{hi:F3},{enb * 1000:F0}");
        } }
        Console.Error.WriteLine($"{Ayar.model} {(sol ? "sol" : "sağ")} elyeri: {hata} hata"); return hata > 0 ? 1 : 0;
    }

    // gir: raketin içinden geçtiği yerler (RaketGir). Bekleyişten vuruştan SON sn sonrasına kadar, kare kare; vuruştan önceki son .03 sn'de top sayılmaz.
    const float GIR_RAKET = .01f, GIR_KOL = .035f, GIR_KOL_GOBEK = .1f;   // m; raket hiçbir yere girmez; ön kolun gövdeye değmesi (kalın kol, yumurta gövde) bu kadarla sınırlı
    static int Gir(bool sol)
    {
        int hata = 0, kareler = 0; float SON = float.Parse(G("son", ".9")), hz = float.Parse(G("hz", "120")), esik = float.Parse(G("esik", ".01")); bool iz = G("iz", "0") == "1"; if (G("ad", "0") == "1") RaketGir.G_ = "1"; RaketGir.Kesin = G("kesin", "0") == "1"; RaketGir rm = new RaketGir(pm, sol), ro = new RaketGir(po, sol); RaketGir.G_ = null;
        foreach (var kim in G("kim", "me").Split(',')) foreach (var kutu in G("kutu", "R").Split(',')) foreach (var tur in G("tur", "kisa,flick,yuksek").Split(',')) foreach (var hd in (kim == "me" ? G("hedef", "0") : "0").Split(','))
        {
            if (kim == "op" && tur == ServisPlan.FH_KISA) continue; var M = Mac(kim, kutu, tur, sol, false); if (M == null) continue; bool me = kim == "me"; var o = me ? M.me : M.op; var p = me ? pm : po; var r = me ? rm : ro;
            for (int i = 0; i < 45; i++) Bir(M, 1 / 60f); if (me) At(M, tur, float.Parse(hd)); float sonra = -1, bek = 0; var kes = new float[63]; var derin = new float[63]; var ani = new float[63]; int kare = 0;
            for (int g = 0; g < 3000; g++)
            {
                Bir(M, 1 / hz); if (M.s != null && sonra < 0) sonra = 0; else if (sonra >= 0) sonra += 1 / hz; if (sonra > SON || M.s != null && M.s.dead) break; if (o.svAnim == null && sonra < 0) { bek += 1 / hz; if (bek > .1f) { if (!me && g % 8 != 0) continue; } }
                float an = o.svAnim != null ? o.svAnim.t - o.svAnim.d : sonra >= 0 ? sonra : -9; var l = (List<Transform>)typeof(PlayerView).GetMethod("ServisTopu", F).Invoke(p, null); bool tp = l != null && l.Count > 0 && l[0].gameObject.activeInHierarchy && l[0].localScale.x > .001f && sonra < 0 && an < -.03f; r.Bak(an, tp ? l[0].position : (Vector3?)null, tp ? -(l[0].rotation * Vector3.forward) : Vector3.zero); kare++;
                bool sv = o.svAnim != null || sonra >= 0 && sonra <= .3f; for (int i = 0; i < 63; i++) if ((i / 9 < 5 || sv) && r.kare[i] > derin[i]) { derin[i] = r.kare[i]; ani[i] = an; }   // kol: yalnız servisin kendisi (bekleyiş ve ralli klibi başka iş)
                string s = ""; for (int i = 0; i < 63; i++) if (r.kare[i] > esik) { kes[i] += 1 / hz; s += $" {RaketGir.PARCA[i / 9]}>{RaketGir.BOLGE[i % 9]} {r.kare[i] * 1000:F0}"; } if (iz) { var kl = (Transform[])typeof(PlayerView).GetField("kKol", F | BindingFlags.Public).GetValue(p); Vector3 z = Quaternion.Inverse(p.transform.rotation) * (kl[sol ? 2 : 5].position - p.transform.position), z2 = Quaternion.Inverse(p.transform.rotation) * (((Transform)typeof(PlayerView).GetField("kafa", F | BindingFlags.Public).GetValue(p)).position - p.transform.position), z3 = Quaternion.Inverse(p.transform.rotation) * (kl[sol ? 5 : 2].position - p.transform.position); Console.WriteLine($"{an:F3} el {z.x:F2} {z.y:F2} {z.z:F2} kafa {z2.x:F2} {z2.y:F2} {z2.z:F2} bos {z3.x:F2} {z3.y:F2} {z3.z:F2}{s}"); }
            }
            for (int i = 0; i < 63; i++) { var e = (derin: derin[i], an: ani[i]); float sn_ = i / 9 < 5 ? GIR_RAKET : Ayar.model == "tuycuk" || Ayar.model.StartsWith("hamam") ? GIR_KOL_GOBEK : GIR_KOL; if (e.derin > sn_) { hata++; Console.Error.WriteLine($"HATA {Ayar.model} {(sol ? "sol" : "sağ")} {kim} {kutu} {tur} hedef {hd}: {RaketGir.PARCA[i / 9]} {RaketGir.BOLGE[i % 9]} içinde {e.derin * 1000:F0} mm (temasa göre {e.an:F2} sn)"); } if (e.derin > esik) { Console.WriteLine($"{Ayar.model},{(sol ? "sol" : "sag")},{kim},{kutu},{tur},{hd},{RaketGir.PARCA[i / 9]},{RaketGir.BOLGE[i % 9]},{e.derin * 1000:F0},{e.an:F3},{kes[i] * 1000:F0}"); } }
            kareler += kare;
        }
        Console.Error.WriteLine($"{Ayar.model} {(sol ? "sol" : "sağ")} gir: {kareler} kare, {hata} hata"); return hata > 0 ? 1 : 0;
    }

    // kayma: vuruş karesinden sonraki toparlanma dahil kare kare ayak, kök, leğen, göğüs (m; öne ve raket yanına). yerde: bilek klibin yere basma eşiğinin altında.
    static int Kayma(bool sol)
    {
        int hata = 0;
        Func<PlayerView, string, object> A = (p_, n_) => typeof(PlayerView).GetField(n_, F | BindingFlags.Public).GetValue(p_); bool doku = G("dok", "0") == "1"; float SON = float.Parse(G("son", "1.2"));
        foreach (var kim in G("kim", "me").Split(',')) foreach (var kutu in G("kutu", "R,L").Split(',')) foreach (var tur in G("tur", "kisa,flick,yuksek").Split(',')) foreach (var hd in (kim == "me" ? G("hedef", "0") : "0").Split(','))
        {
            var M = Mac(kim, kutu, tur, sol, false); if (M == null) continue; bool me = kim == "me"; var o = me ? M.me : M.op; var p = me ? pm : po; for (int i = 0; i < 45; i++) Bir(M, 1 / 60f); if (me) At(M, tur, float.Parse(hd));
            int g = 0; while (o.svAnim == null && g++ < 400) Bir(M, 1 / 60f); if (o.svAnim == null) continue; while (M.s == null && g++ < 900) Bir(M, 1 / 60f);
            var bac = (Transform[])A(p, "kBacak"); var hip = (Transform)A(p, "kHip"); var om = (List<Transform>)A(p, "kOmurga"); var b0 = (float[])A(p, "bilek0"); float yon = me ? 1 : -1; int el = sol ? -1 : 1;
            Vector3 k0 = p.transform.position, h0 = hip.position, c0 = om[om.Count - 1].position; var a = new[] { bac[2].position, bac[5].position }; var ilk = new[] { a[0], a[1] }; var top = new float[2]; var enb = new float[2]; var parca = new float[2]; float ox = o.x, oy = o.y, govKay = 0, govEn = 0; Vector3 hO = h0; float hizEn = 0;
            for (int k = 1; k <= SON * 60; k++)
            {
                Bir(M, 1 / 60f); string sat = ""; bool iki = true;
                for (int i = 0; i < 2; i++) { var q = bac[i * 3 + 2].position; bool y0 = a[i].y < b0[i] + .02f, y1 = q.y < b0[i] + .02f; var d = q - a[i]; d.y = 0; if (y0 && y1) { top[i] += d.magnitude; parca[i] += d.magnitude; enb[i] = Math.Max(enb[i], parca[i]); } else parca[i] = 0; iki &= y0 && y1; sat += $" ayak{i} {(q.y - b0[i]) * 1000:F0}/{d.magnitude * 1000:F0}"; a[i] = q; }
                var v = hip.position - hO; v.y = 0; hO = hip.position; if (iki) { govKay += v.magnitude; govEn = Math.Max(govEn, govKay); } else govKay = 0; hizEn = Math.Max(hizEn, v.magnitude * 60);
                Vector3 r = (p.transform.position - k0) * yon, h = (hip.position - h0) * yon, c = (om[om.Count - 1].position - c0) * yon;
                if (doku) Console.WriteLine($"{k,3} sw {o.sw:F2} klip {p.TaniKlip,-10} core {(o.x - ox) * yon * el:F2},{-(o.y - oy) * yon:F2} kok {r.x * el:F2},{r.z:F2} leğen {h.x * el:F2},{h.z:F2} göğüs {c.x * el:F2},{c.z:F2}{sat}");
                if (M.s == null || M.s.dead || k > 20 && o.prepA > .08f) break;
            }
            if (Math.Max(enb[0], enb[1]) > SURUNME) { hata++; Console.Error.WriteLine($"HATA {Ayar.model} {(sol ? "sol" : "sağ")} {kim} {kutu} {tur}: vuruştan sonra ayak {Math.Max(enb[0], enb[1]) * 100:F0} cm sürünüyor"); }
            Console.WriteLine($"{Ayar.model},{(sol ? "sol" : "sag")},{kim},{kutu},{tur},{hd},{top[0] * 1000:F0},{top[1] * 1000:F0},{enb[0] * 1000:F0},{enb[1] * 1000:F0},{govEn * 1000:F0},{hizEn:F2}");
        }
        Console.Error.WriteLine($"{Ayar.model} {(sol ? "sol" : "sağ")} kayma: {hata} hata"); return hata > 0 ? 1 : 0;
    }

    // ralli: bot maçında vuruşun .15 sn öncesinden .25 sn sonrasına basılı ayağın kayması ve iki ayak yerdeyken leğenin gidişi (klibe göre).
    static int Ralli(bool sol)
    {
        Func<PlayerView, string, object> A = (p_, n_) => typeof(PlayerView).GetField(n_, F | BindingFlags.Public).GetValue(p_); var R = new Dictionary<string, List<float[]>>(); int N = int.Parse(G("mac", "3")); var enk = new List<(float v, string s)>();
        foreach (var kolay in new[] { true, false }) for (int m = 0; m < N; m++)
        {
            var r = new System.Random(100 + m); var M = new Match(100 + m, new MatchOptions { easy = kolay, sert = !kolay, target = 5, solak = sol, stil = KariyerVeri.RakipTaban(kolay ? m % 3 : 3 + m % 3) }); Shuttle kt = null; float gec = 0; int g = 0;
            var tam = new[] { new Queue<(Vector3 a, Vector3 b, Vector3 h, string k)>(), new Queue<(Vector3 a, Vector3 b, Vector3 h, string k)>() }; var tm = new int[2]; var kal = new[] { -1, -1 }; var ad = new string[2]; var sp = new float[2];
            while (!M.over && g++ < 60 * 300)
            {
                if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null && r.NextDouble() < .05) { double u = r.NextDouble(); if (u < .5) M.SwipeServe((float)(r.NextDouble() * 80 - 40), -60, .6f); else M.SwipeServe((float)(r.NextDouble() * 160 - 80), -200, 1.8f); }
                Reach re; if (M.ReachInfo(out re) && r.NextDouble() < .12) { double k = r.NextDouble(); M.SwipeShot(new SwipeInput { dx = (float)(r.NextDouble() * 200 - 100), dy = r.NextDouble() < .08 ? 120 : -(float)(80 + r.NextDouble() * 220), speed = k < .2 ? .5f : k < .65 ? 1.2f : 2.2f, R = 40, dist = (float)(r.NextDouble() * 50), side = r.NextDouble() < .5 ? -1 : 1 }); }
                if (!kolay && M.s != null && !M.s.dead) { if (M.s != kt) { kt = M.s; gec = .3f; if (M.s.from == "me") M.RunTo(Court.MID, Court.NET + 3.3f, .8f); } if (M.s.from == "op" && gec > 0 && M.clock - M.opHitAt >= gec && M.icpt != null && M.icpt.who == "me") { gec = -1; M.RunTo(M.icpt.x, M.icpt.y, 1.2f); } }
                Bir(M, 1 / 60f);
                for (int i = 0; i < 2; i++)
                {
                    var p = i == 0 ? pm : po; var o = i == 0 ? M.me : M.op; var bac = (Transform[])A(p, "kBacak"); if (bac == null) continue; var b0 = (float[])A(p, "bilek0"); var hip = (Transform)A(p, "kHip"); tam[i].Enqueue((bac[2].position, bac[5].position, hip.position, p.TaniKlip)); while (tam[i].Count > 25) tam[i].Dequeue();
                    if (o.tmN != tm[i]) { tm[i] = o.tmN; if (M.s != null && !M.s.serve) { kal[i] = 15; ad[i] = null; sp[i] = Mathf.Sqrt(o.svx * o.svx + o.svy * o.svy); } }
                    if (kal[i] >= 0) { if (kal[i] == 14) ad[i] = p.TaniKlip; if (kal[i]-- == 0)
                    {
                        var L = tam[i].ToArray(); float en = 0, gv = 0, gp = 0, yan = 0, on = 0; var pr = new float[2];
                        for (int k = 1; k < L.Length; k++) { bool iki = true; for (int f = 0; f < 2; f++) { Vector3 x = f == 0 ? L[k - 1].a : L[k - 1].b, y = f == 0 ? L[k].a : L[k].b; bool yr = x.y < b0[f] + .02f && y.y < b0[f] + .02f; iki &= yr; var d = y - x; d.y = 0; if (yr) { pr[f] += d.magnitude; if (pr[f] > en) en = pr[f]; yan += Mathf.Abs(d.x); on += Mathf.Abs(d.z); } else pr[f] = 0; } var h = L[k].h - L[k - 1].h; h.y = 0; gp = iki ? gp + h.magnitude : 0; gv = Math.Max(gv, gp); }
                        var c = ad[i] ?? "?"; if (!R.ContainsKey(c)) R[c] = new List<float[]>(); R[c].Add(new[] { en, gv, yan, on, sp[i] }); enk.Add((en, $"{(kolay ? "kolay" : "usta")} mac {m} sn {g / 60f:F2} {(i == 0 ? "ben" : "rakip")} {c} ayak {en * 100:F0} cm govde {gv * 100:F0} cm hiz {sp[i]:F1}"));
                    } }
                }
            }
        }
        foreach (var k in R.OrderByDescending(x => x.Value.Count)) { var v = k.Value; float O(int i) => v.Average(x => x[i]); float Y(int i, float q) => v.Select(x => x[i]).OrderBy(x => x).ElementAt((int)(q * (v.Count - 1))); Console.WriteLine($"{Ayar.model,-12} {k.Key,-14} n {v.Count,4} ayak kayma ort {O(0) * 100:F0} p50 {Y(0, .5f) * 100:F0} p90 {Y(0, .9f) * 100:F0} cm | govde {O(1) * 100:F0} p90 {Y(1, .9f) * 100:F0} | yan/on {O(2) * 100:F0}/{O(3) * 100:F0} | hiz {O(4):F1}"); }
        foreach (var e in enk.OrderByDescending(x => x.v).Take(6)) Console.WriteLine("EN " + e.s); return 0;
    }

    // tutus: beklerken ve bırakmadan hemen önce topun gövdeye göre yeri. uzak: omuzların ortasından yatay uzaklık / kol boyu; yan: yarı omuz genişliği (+ raket yanı); on: m; dirsek: boştaki kol (°); y: topun mantarı (m).
    const float TUT_UZAK = 1.8f, TUT_DIRSEK0 = 55, TUT_DIRSEK1 = 130, SURUNME = .3f;   // kol boyu; °; vuruştan sonra ayağın yerde en çok sürünmesi (m)
    static int Tutus(bool sol)
    {
        int hata = 0;
        Func<PlayerView, string, object> A = (p_, n_) => typeof(PlayerView).GetField(n_, F | BindingFlags.Public).GetValue(p_);
        foreach (var tur in G("tur", "kisa,flick,yuksek").Split(','))
        {
            var M = Mac("me", "R", tur, sol, false); var o = M.me; for (int i = 0; i < 45; i++) Bir(M, 1 / 60f); string sat = ""; 
            string Olc_() { var kol = (Transform[])A(pm, "kKol"); var l = (List<Transform>)typeof(PlayerView).GetMethod("ServisTopu", F).Invoke(pm, null); int b = sol ? 3 : 0, r = 3 - b; if (l == null || l.Count == 0 || !l[0].gameObject.activeInHierarchy) return "yok"; Vector3 om = (kol[0].position + kol[3].position) * .5f, sg = Vector3.ProjectOnPlane(kol[r].position - kol[b].position, Vector3.up); float yg = sg.magnitude * .5f; sg = sg.normalized; var on = sol ? Vector3.Cross(Vector3.up, sg) : Vector3.Cross(sg, Vector3.up); Vector3 v = l[0].position - om; v.y = 0; float kb = (kol[1].position - kol[0].position).magnitude + (kol[2].position - kol[1].position).magnitude; Vector3 S = kol[b].position, E = kol[b + 1].position, H = kol[b + 2].position; return $"{v.magnitude / kb:F2},{Vector3.Dot(v, sg) / yg:F2},{Vector3.Dot(v, on):F2},{Vector3.Angle(S - E, H - E):F0},{l[0].position.y - pm.transform.position.y:F2}"; }
            string bek = Olc_(); At(M, tur, 0); int g = 0; while (o.svAnim == null && g++ < 400) Bir(M, 1 / 60f); float dus = float.Parse(G("dusbas", tur == "yuksek" ? ".36" : ".18")); while (o.svAnim != null && o.svAnim.d - o.svAnim.t > dus) Bir(M, 1 / 60f); sat = Olc_();
            // bırakıştan sonra topun yatay yolu (m) ve bırakma anında yatay hızının sıçraması (m/sn): el topu gideceği hızla bırakmalı
            Vector3 Yer_() { var l = (List<Transform>)typeof(PlayerView).GetMethod("ServisTopu", F).Invoke(pm, null); var y = l[0].position; y.y = 0; return y; }
            float D_ = tur == "yuksek" ? .34f : .16f; Vector3 p0 = Yer_(), v0 = Vector3.zero, bas = Vector3.zero, v1 = Vector3.zero, ilk = Vector3.zero; bool var0 = false; float sic = -1; int say = 0;
            while (o.svAnim != null) { float k0 = o.svAnim.d - o.svAnim.t; Bir(M, 1 / 120f); if (o.svAnim == null) break; float k1 = o.svAnim.d - o.svAnim.t; Vector3 y = Yer_(), v = (y - p0) * 120; if (k1 > D_) { v0 = v; var0 = true; } else { if (k0 > D_) ilk = p0; else if (++say == 2) { v1 = v; if (var0) sic = (v1 - v0).magnitude; } bas = y; } p0 = y; if (G("iz", "0") == "1") Console.WriteLine($"{k1:F3} {y.x:F3} {y.z:F3} v {v.x:F2} {v.z:F2}"); }
            sat += $",{(bas - ilk).magnitude:F2},{sic:F2}";
            Console.WriteLine($"{Ayar.model},{(sol ? "sol" : "sag")},{tur},{bek},{sat}");
            foreach (var x_ in new[] { bek, sat }) { var q = x_.Split(','); if (q.Length < 5 || float.Parse(q[0]) > TUT_UZAK || float.Parse(q[3]) < TUT_DIRSEK0 || float.Parse(q[3]) > TUT_DIRSEK1) { hata++; Console.Error.WriteLine($"HATA {Ayar.model} {(sol ? "sol" : "sağ")} {tur}: top elde kötü yerde ({x_})"); } }
        }
        Console.Error.WriteLine($"{Ayar.model} {(sol ? "sol" : "sağ")} tutus: {hata} hata"); return hata > 0 ? 1 : 0;
    }
    static PlayerView Figur(bool ben, bool sol) { var c = Kit.Hex(ben ? "#3b7be2" : "#e2553b"); var g = ben ? PlayerView.Benim() : PlayerView.Rakip(null, c); g.solak = sol; g.model = Ayar.model; g.forma = c; if (G("raket", "") != "") g.kafa = G("raket", ""); return PlayerView.Build(kok, Ayar.model, ben, c, false, g); }
    static void Zaman(float d) { Time.unscaledDeltaTime = Time.deltaTime = d; Time.time += d; Time.unscaledTime = Time.time; Time.frameCount++; }
    static void Bir(Match M, float d) { Zaman(d); M.Update(d); pm.Show(M.me, M, d); po.Show(M.op, M, d); sv.Show(M, M.s, d, false, default(Vector2)); }
    static float Dt(string fps) { return fps == "deg" ? dt.NextDouble() < .1 ? .075f : (float)(1 / 120.0 + dt.NextDouble() * (1 / 30.0 - 1 / 120.0)) : 1 / float.Parse(fps); }
    static Match Mac(string kim, string kutu, string tur, bool sol, bool azalt)
    {
        for (int t = 1; t < 900; t++)
        {
            var M = new Match(t, new MatchOptions { easy = true, target = 21, solak = sol && kim == "me", stil = KariyerVeri.RakipTaban(1) }); if (sol) M.op.el = -1; M.server = kim; M.sc[kim == "me" ? 0 : 1] = kutu == "R" ? 0 : 1;
            typeof(Match).GetMethod("SetupServe", F).Invoke(M, null); if (kim == "me" || M.op.svTur == tur) { M.reduce = azalt; if (kim != "me") M.wait = .9f; return M; }
        }
        return null;
    }
    static void At(Match M, string tur, float hedef) { ServisPlan.KISA_FH = tur == ServisPlan.FH_KISA; float dy = tur == "flick" ? -45 : tur == "yuksek" ? -200 : -60; M.SwipeServe(hedef * -dy * .95f, dy, tur == "flick" ? 1.6f : tur == "yuksek" ? 1.8f : .6f); ServisPlan.KISA_FH = false; }

    const string BAS = "beden,el,kim,kutu,tur,hedef,fps,azalt,yuz,saftDik,mantarTel,mantarOrta,topUst,topUstGercek,topAlt,bilekBuk,bilekYan,onKol,dirsek,omuz,dizSol,dizSag,bilekDuzelt,kafaHiz,ayakKay,cizgi,kemik,olay,kafaYer,kafaGovde,elRaket,raketKol,bosKol,fileFizik,fileGorunen,topKaydi,elHiz,temasSn,yan,dirsekY";
    static int Olc(bool sol)
    {
        int hata = 0, n = 0; if (G("baslik", "1") == "1") Console.WriteLine(BAS); if (ServisPlan.KISA_FH) { Console.Error.WriteLine("HATA forehand kısa servis açık geliyor"); return 1; }
        foreach (var kim in G("kim", "me,op").Split(',')) foreach (var kutu in G("kutu", "R,L").Split(',')) foreach (var tur in G("tur", "kisa,flick,yuksek").Split(',')) foreach (var hd in (kim == "me" ? G("hedef", "-1,0,1") : "0").Split(',')) foreach (var fps in G("fps", "60").Split(',')) foreach (var az in G("azalt", "0").Split(','))
        { if (kim == "op" && tur == ServisPlan.FH_KISA) continue; n++; var h = Servis(kim, kutu, tur, float.Parse(hd), fps, sol, az == "1"); if (h != null) { hata++; Console.Error.WriteLine($"HATA {Ayar.model} {(sol ? "sol" : "sağ")} {kim} {kutu} {tur} hedef {hd} fps {fps} azalt {az}: {h}"); } }
        Console.Error.WriteLine($"{Ayar.model} {(sol ? "sol" : "sağ")}: {n} servis, {hata} hata"); return hata > 0 ? 1 : 0;
    }
    static string Servis(string kim, string kutu, string tur, float hedef, string fps, bool sol, bool azalt)
    {
        var M = Mac(kim, kutu, tur, sol, azalt); if (M == null) return "servis kurulamadı"; bool me = kim == "me"; var o = me ? M.me : M.op; var p = me ? pm : po; for (int i = 0; i < 45; i++) Bir(M, 1 / 60f); if (me) At(M, tur, hedef);
        int g = 0; while (o.svAnim == null && g++ < 400) Bir(M, Dt(fps)); if (o.svAnim == null) return "servis başlamadı"; int el = sol ? 2 : 5; float sn = o.svAnim.d;
        Vector3 a0 = p.LabAyakUcu(0), a1 = p.LabAyakUcu(1), kO = Vector3.zero, eO = Vector3.zero; float kay = 0, cz = 9, kem = 0, yer = 9, gov = 9, duz = 0, elR = 9, rK = -1, bK = -1, hiz = 0, elH = 0, klO = 1; int olay = o.tmN; var boy = new float[8]; for (int i = 0; i < 8; i++) boy[i] = Boy(p, i); ServisOlcumu m = default(ServisOlcumu); Vector3 tutulan = Vector3.zero; bool sonra = false;
        for (int k = 0; k < 900; k++)
        {
            float d = Dt(fps); klO = o.svAnim != null ? o.svAnim.d - o.svAnim.t : klO; if (k > 0) Bir(M, d); sonra = M.s != null; if (!p.ServisOlc(o, M, sonra ? mantar : null, out m)) return "raket ağı yok";
            Vector3 u0 = p.LabAyakUcu(0), u1 = p.LabAyakUcu(1); kay = Mathf.Max(kay, Mathf.Max((u0 - a0).magnitude, (u1 - a1).magnitude)); cz = Mathf.Min(cz, Mathf.Min(Cizgi(u0), Cizgi(u1))); for (int i = 0; i < 8; i++) kem = Mathf.Max(kem, Mathf.Abs(Boy(p, i) / boy[i] - 1));
            yer = Mathf.Min(yer, m.kafaYer); gov = Mathf.Min(gov, m.kafaGovde); duz = Mathf.Max(duz, m.bilekDuzelt); Vector3 e = p.LabKemik(el).position; if (k > 0) elH = Mathf.Max(elH, (e - eO).magnitude / d); eO = e;
            rK = Mathf.Max(rK, p.LabKolGir(sol ? 0 : 1)); bK = Mathf.Max(bK, p.LabKolGir(sol ? 1 : 0));
            if (o.svAnim == null || o.svAnim.d - o.svAnim.t < .1f) elR = Mathf.Min(elR, p.LabElRaket(m.r)); if (sonra) { hiz = (m.r.StringBedCenter - kO).magnitude / Mathf.Max(1e-3f, klO); break; } kO = m.r.StringBedCenter; tutulan = m.mantar;
        }
        if (!sonra) return "temas yok"; float yan, dirY; { Vector3 a_ = p.LabKemik(0).position, b_ = p.LabKemik(3).position, on_ = Quaternion.Euler(0, (me ? 0 : 180) + o.servisHedef * (sol ? -1 : 1), 0) * Vector3.right, v_ = m.temasYeri - (a_ + b_) * .5f; yan = Vector3.Dot(v_, on_) * (sol ? -1 : 1) / (o.svBeden ?? ServisPlan.ORTA).omuz; dirY = p.LabKemik(sol ? 1 : 4).position.y - p.LabKemik(sol ? 0 : 3).position.y; } olay = o.tmN - olay; float tk = new Vector3(M.s.gx, M.s.gy, M.s.gz).magnitude;
        float nF = 0, nG = 0, gX, gY, gZ; bool gecti = false; var top = M.s;   // file üstünde: fizik yolunun ve çizilen topun payı (fileyi geçtiği an, m)
        for (int i = 0; i < 40; i++)
        {
            float yO, zO, fO = top.z, py = top.y; top.Gor(out gX, out yO, out zO); Bir(M, 1 / 60f); if (M.s != top) break; top.Gor(out gX, out gY, out gZ);
            if ((py - Court.NET) * (top.y - Court.NET) <= 0 && !gecti) { gecti = true; float u = (Court.NET - py) / (top.y - py); nF = fO + (top.z - fO) * u - Court.NetLimit(top.x); }
            if ((yO - Court.NET) * (gY - Court.NET) <= 0 && nG == 0) { float u = (Court.NET - yO) / (gY - yO); nG = zO + (gZ - zO) * u - Court.NetLimit(gX); }
            if (i >= 18) continue; ServisOlcumu q; p.ServisOlc(o, M, mantar, out q); elR = Mathf.Min(elR, p.LabElRaket(q.r)); rK = Mathf.Max(rK, p.LabKolGir(sol ? 0 : 1)); bK = Mathf.Max(bK, p.LabKolGir(sol ? 1 : 0));   // takip: raket boştaki elden, kollar gövdeden geçmez
        }
        Console.WriteLine(string.Join(",", new object[] { Ayar.model, sol ? "sol" : "sag", kim, kutu, tur, hedef, fps, azalt ? 1 : 0, S(m.yuz, 2), S(m.saftDik, 1), S(m.mantarTel, 1), S(m.mantarOrta, 1), S(m.topUst, 3), S(m.topUstGercek, 3), S(m.topAlt, 3), S(m.bilekBuk, 0), S(m.bilekYan, 0), S(m.onKol, 0), S(m.dirsek, 0), S(m.omuz, 0), S(m.dizSol, 0), S(m.dizSag, 0), S(duz, 0), S(hiz, 1), S(kay * 1000, 2), S(cz * 1000, 0), S(kem * 100, 3), olay, S(yer * 1000, 0), S(gov * 1000, 0), S(elR * 1000, 0), S(rK * 1000, 0), S(bK * 1000, 0), S(nF * 1000, 0), S(nG * 1000, 0), S(tk, 2), S(elH, 1), S(sn, 3) , S(yan, 2), S(dirY, 2) }));
        var h = new StringBuilder(); void Bak(bool iyi, string s) { if (!iyi) h.Append(s + " "); }
        Bak(m.yuz <= YUZ, "yüz " + S(m.yuz, 1) + "°"); Bak(Mathf.Abs(m.mantarTel) <= MANTAR_MM && m.mantarOrta <= MANTAR_MM, "mantar " + S(m.mantarTel, 1) + "/" + S(m.mantarOrta, 1) + " mm"); Bak(m.topUst < TOP_UST, "top " + S(m.topUst, 2) + " m"); Bak(kay * 1000 <= AYAK_MM, "ayak " + S(kay * 1000, 1) + " mm");
        Bak(cz > 0, "çizgi"); if (!ServisPlan.Forehand(tur)) { Bak(Mathf.Abs(yan) <= YAN, "vuruş yanda " + S(yan, 1) + " yarı omuz"); Bak(dirY > -.05f, "dirsek aşağıda " + S(dirY * 100, 0) + " cm"); } Bak(kem <= KEMIK, "kemik"); Bak(olay == 1, olay + " temas"); Bak(yer > 0, "raket yerde " + S(yer * 1000, 0) + " mm"); Bak(elR > .015f, "boştaki el raketten " + S(elR * 1000, 0) + " mm"); float ks = Ayar.model == "tuycuk" || Ayar.model.StartsWith("hamam") ? KOL_GOBEK : sol || tur == ServisPlan.FH_KISA ? KOL_SOL : KOL; Bak(rK <= ks, "raket kolu gövdede " + S(rK * 1000, 0) + " mm"); Bak(bK <= ks, "boştaki kol gövdede " + S(bK * 1000, 0) + " mm"); Bak(nF <= 0 || nG > 0, "çizilen top filenin içinden"); Bak(gov > .1f, "raket gövdede " + S(gov * 1000, 0) + " mm"); return h.Length > 0 ? h.ToString() : null;
    }
    static string S(float v, int n) { return v.ToString("F" + n); }
    static float Boy(PlayerView p, int i) { int k = i / 2 * 3 + i % 2; return (p.LabKemik(k).position - p.LabKemik(k + 1).position).magnitude; }
    static float Cizgi(Vector3 u) { float x = u.x + Court.MID, y = Court.NET - u.z, en = 9; foreach (var c in Court.Cizgiler()) { float dx = Mathf.Max(c[0] - x, Mathf.Max(0, x - c[2])), dy = Mathf.Max(c[1] - y, Mathf.Max(0, y - c[3])); en = Mathf.Min(en, Mathf.Sqrt(dx * dx + dy * dy) - .05f); } return en; }

    // ---- Süre ve bellek ----
    static int Sure(bool sol)
    {
        foreach (var tur in G("tur", "kisa,flick,yuksek").Split(','))
        {
            double en = 1e9; long bayt = 0; for (int t = 0; t < int.Parse(G("tekrar", "40")); t++)
            {
                var M = Mac("me", "R", tur, sol, false); for (int i = 0; i < 45; i++) Bir(M, 1 / 60f); At(M, tur, 0); var sw = new System.Diagnostics.Stopwatch(); int n = 0; long b0 = 0, bt = 0;
                for (int i = 0; i < 60; i++) { Zaman(1 / 60f); M.Update(1 / 60f); b0 = GC.GetAllocatedBytesForCurrentThread(); sw.Start(); pm.Show(M.me, M, 1 / 60f); sw.Stop(); bt += GC.GetAllocatedBytesForCurrentThread() - b0; po.Show(M.op, M, 1 / 60f); n++; } en = Math.Min(en, sw.Elapsed.TotalMilliseconds / n); if (t > 1) bayt = Math.Max(bayt, bt / n);
            }
            Console.WriteLine($"{tur}: {en * 1000:F0} µs/kare, {bayt} bayt/kare");
        }
        return 0;
    }

    // ---- Resim ----
    static void Kutu(string n, Vector3 p, Vector3 s, Color c) { Kit.Prim(PrimitiveType.Cube, n, kok, p, s, Kit.Unlit(c)); }
    static void Sahne()
    {
        kok = new GameObject("sahne").transform; Color cz = new Color(.92f, .95f, .93f); Kutu("zemin", new Vector3(0, -.06f, 0), new Vector3(16, .1f, 24), new Color(.13f, .30f, .26f)); Kutu("kort", new Vector3(0, -.055f, 0), new Vector3(Court.CW, .1f, Court.L), new Color(.18f, .47f, .38f));
        foreach (var c in Court.Cizgiler()) Kutu("c", Kit.W((c[0] + c[2]) / 2, (c[1] + c[3]) / 2, -.045f), new Vector3(c[2] - c[0], .1f, c[3] - c[1]), cz);
        if (G("file", "1") == "1") { Kutu("bant", new Vector3(0, 1.5f, 0), new Vector3(Court.CW, .075f, .02f), cz); for (int i = 0; i <= 60; i++) Kutu("ip", new Vector3(-Court.CW / 2 + Court.CW * i / 60f, 1.12f, 0), new Vector3(.005f, .76f, .005f), new Color(.1f, .12f, .12f)); for (int i = 0; i <= 10; i++) Kutu("ip", new Vector3(0, .75f + .072f * i, 0), new Vector3(Court.CW, .005f, .005f), new Color(.1f, .12f, .12f)); }
        var g = new GameObject("isik"); g.transform.SetParent(kok); var s = g.AddComponent<Light>(); s.type = LightType.Directional; s.intensity = .75f; g.transform.rotation = Quaternion.Euler(52, -24, 0); isik.Add(s); cam = new GameObject("kam").AddComponent<Camera>();
    }
    // Laboratuvarın on kamerası (ServisLab.KAM ile aynı sıra ve yerler) ve "donen:<açı>".
    static void Kamera(string k, PlayerView v, bool ben, bool sol, ServisOlcumu o, float asp)
    {
        Vector3 on = Quaternion.Euler(0, ben ? 0 : 180, 0) * Vector3.forward, sag = Quaternion.Euler(0, ben ? 0 : 180, 0) * Vector3.right * (sol ? -1 : 1), g = kokG, bak = g, yer, tm = temasYeri; float fov = float.Parse(G("fov", "38"));
        switch (k)
        {
            case "Front": yer = g + on * 3.2f + Vector3.up * .35f; break; case "Side": yer = g + sag * 3.4f + Vector3.up * .35f; break; case "Side2": yer = g - sag * 3.4f + Vector3.up * .35f; break; case "Back": yer = g - on * 3.4f + Vector3.up * .5f; break; case "Top": yer = g + Vector3.up * 4 - on * .02f; break;
            case "Isometric": yer = g + on * -1.9f + sag * 2.1f + Vector3.up * 2; break; case "Grip": bak = o.r.GripCenter; yer = bak + on * .55f - sag * .35f + Vector3.up * .25f; break; case "Grip2": bak = o.r.GripCenter; yer = bak - on * .35f + sag * .5f + Vector3.up * .3f; break;
            case "Grip3": bak = o.r.GripCenter; yer = bak + on * .35f + sag * 1.05f + Vector3.up * .12f; break;
            case "Sap":
                {   // sapa bağlı kamera: sap hep yatay, dibi solda, kafası sağda
                    Vector3 L = o.r.Shaft.normalized, f = Vector3.ProjectOnPlane(v.LabKemik(sol ? 2 : 5).position - o.r.GripCenter, L).normalized; f = Quaternion.AngleAxis(float.Parse(G("sapaci", "35")), L) * f; bak = o.r.GripCenter; cam.transform.position = bak - f * .8f; cam.transform.rotation = Quaternion.LookRotation(f, Vector3.Cross(f, L)); float ts = Mathf.Tan(fov * .5f * Mathf.Deg2Rad); cam.projectionMatrix = Matrix4x4.Frustum(-ts * asp, ts * asp, -ts, ts, 1, 80); return;
                }
            case "Foot": bak = (v.LabAyakUcu(0) + v.LabAyakUcu(1)) * .5f + Vector3.up * .08f; yer = bak + sag * 1.1f + on * .7f + Vector3.up * .45f; break; case "Impact": bak = tm; yer = bak + on * 1.05f + sag * 1f + Vector3.up * .4f; break; case "Release": bak = tm + Vector3.up * .15f; yer = bak - sag * 1.1f + on * .4f + Vector3.up * .15f; break;
            case "Tutus": bak = Vector3.Lerp(g + on * .3f, new Vector3(tm.x, g.y, tm.z), .55f) - Vector3.up * .08f; yer = bak + on * 2.1f - sag * .5f + Vector3.up * .4f; break;   // topun elde durduğu yer ve tutuş: hep gövdenin önünden
            case "Zemin": bak = new Vector3(g.x, .1f, g.z) + on * .02f; yer = bak + on * 1.25f + sag * .95f + Vector3.up * .5f; break;   // yere sabit kamera: ayaklar ve zemindeki işaret
            case "Court": yer = new Vector3(8.6f, 5.2f, 0); bak = new Vector3(0, .6f, 0); break;
            case "Mac": { var q = Mactan(); cam.transform.position = new Vector3(0, q.h, q.Z); cam.transform.rotation = Quaternion.Euler(q.p, 0, 0); cam.projectionMatrix = Matrix4x4.Frustum(-q.tv * asp, q.tv * asp, -q.tv, q.tv, 1, 80); return; }
            default: yer = g + Quaternion.Euler(0, float.Parse(k.Substring(6)), 0) * -on * 3.2f + Vector3.up * .6f; break;
        }
        cam.transform.position = yer; cam.transform.rotation = Quaternion.LookRotation(bak - yer, k == "Top" ? on : Vector3.up); float t = Mathf.Tan(fov * .5f * Mathf.Deg2Rad); cam.projectionMatrix = Matrix4x4.Frustum(-t * asp, t * asp, -t, t, 1, 80);
    }
    // gorun: servis beklerken eldeki topun oyun kamerasında görünen payı (0–1). Top boştaki elin yanında, başın arkasında kalmayan kutuda (sağlakta sağ) en az
    // GORUN'u görünür; öbür kutuda iri başlı bedenlerde figür başıyla örter (önceki sürümde de öyleydi), yalnız yazılır.
    const float GORUN = .6f;
    static int Say(int W, int H, List<Transform> k) { var r = Cizici.Cerceve(cam, k, isik, W, H, (x, y) => Vector3.zero); int n = 0; for (int i = 0; i < W * H; i++) if (r[i * 3] > .9f && r[i * 3 + 1] < .1f && r[i * 3 + 2] > .9f) n++; return n; }
    static int Gorun(bool sol)
    {
        int W = 390, H = 844; var mor = Kit.Unlit(new Color(1, 0, 1)); var top = (List<Transform>)typeof(PlayerView).GetMethod("ServisTopu", F).Invoke(pm, null);
        foreach (var t in top) foreach (var r in t.GetComponentsInChildren<Renderer>(true)) { r.mpb = null; for (int i = 0; i < r.mat.Length; i++) r.mat[i] = mor; }
        string satir = ""; bool hata = false; foreach (var kutu in new[] { "R", "L" })
        {
            var M = Mac("me", kutu, "kisa", sol, false); for (int i = 0; i < 45; i++) Bir(M, 1 / 60f); ServisOlcumu m; pm.ServisOlc(M.me, M, null, out m); Kamera("Mac", pm, true, sol, m, (float)W / H); int g = Say(W, H, new List<Transform> { kok }), tam = Say(W, H, top); float pay = tam > 0 ? (float)g / tam : 0;
            hata |= kutu == "R" != sol && pay < GORUN; satir += $" {kutu} {pay:F2}";
        }
        Console.Error.WriteLine($"{(hata ? "HATA " : "")}gorun {G("model", "oyuncak")} solak={sol}: beklerken eldeki topun görünen payı{satir}");
        return 0;
    }
    static Vector3 kokG, temasYeri;
    // ekran=en,boy (nokta): maç kamerası o telefonun kadrajıyla
    static Kadraj.Kamera Mactan() { var e = G("ekran", "390,844").Split(','); float w = float.Parse(e[0]), h = float.Parse(e[1]); return Kadraj.Coz(w, h, 0, 34, w, h - 81, 0); }
    static Vector3[] ayakG = new Vector3[0];
    // Sap kamerası dönerken zemine ve topa girer: o karede yalnız servisçi çizilir.
    static readonly List<GameObject> gizli = new List<GameObject>();
    static void SapGizle(PlayerView p, bool ac)
    {
        if (ac) { foreach (var g in gizli) g.SetActive(true); gizli.Clear(); return; }
        for (int i = 0; i < kok.childCount; i++) { var g = kok.GetChild(i).gameObject; if (g != p.gameObject && g.activeSelf && g.GetComponent<Light>() == null && g.name != "kam") { g.SetActive(false); gizli.Add(g); } }
        var l = (List<Transform>)typeof(PlayerView).GetMethod("ServisTopu", F).Invoke(p, null); if (l != null) foreach (var x in l) if (x.gameObject.activeSelf) { x.gameObject.SetActive(false); gizli.Add(x.gameObject); }
    }
    static int Kare(bool sol)
    {
        string kim = G("kim", "me"), tur = G("tur", "kisa"); bool me = kim == "me"; int W = int.Parse(G("w", "360")), H = int.Parse(G("h", "360")), ss = 2, once = int.Parse(G("once", "40")), son = int.Parse(G("son", "24")); var kam = G("kam", "Side").Split(','); string fps = G("fps", "60"); bool dondur = kam.Any(x => x == "donen"); float hedef = float.Parse(G("hedef", "0")); bool azalt = G("azalt", "0") == "1";
        // 1. koşu: temas karesi ve yeri; 2. koşu: çizim
        int temas = -1; for (int kosu = 0; kosu < 2; kosu++)
        {
            var M = Mac(kim, G("kutu", "R"), tur, sol, azalt); var o = me ? M.me : M.op; var p = me ? pm : po; int olay = o.tmN; for (int i = 0; i < 45; i++) Bir(M, 1 / 60f); if (me) At(M, tur, hedef); var f = kosu == 1 ? File.Create(G("cik", "/tmp/kare.rgb")) : null; if (kosu == 1 && G("isaret", "0") == "1") foreach (var y_ in ayakG) { var c_ = Kit.Hex("#ffd940"); Kutu("isaret", new Vector3(y_.x, .006f, y_.z), new Vector3(.34f, .004f, .016f), c_); Kutu("isaret", new Vector3(y_.x, .006f, y_.z), new Vector3(.016f, .004f, .34f), c_); }
            ServisOlcumu m; for (int k = 0; k < 400; k++)
            {
                Bir(M, 1 / float.Parse(fps)); p.ServisOlc(o, M, M.s != null ? mantar : null, out m); if (kosu == 0) { if (o.tmN != olay) { temas = k; { var bc = (Transform[])p.GetType().GetField("kBacak", F).GetValue(p); ayakG = new[] { bc[2].position, bc[5].position }; } temasYeri = m.temasYeri; kokG = G("sabit", "0") == "1" ? (ayakG[0] + ayakG[1]) * .5f : p.LabKemik(12).position; kokG.y = .85f; break; } continue; }
                int d = k - temas; if (d < -once) continue; if (d > son) break;
                foreach (var ka in kam) { bool sap = ka == "Sap"; if (sap) SapGizle(p, false); Kamera(ka == "donen" ? "donen:" + (d + once) * 360f / (once + son + 1) : ka, p, me, sol, m, (float)W / H); Yaz(f, W, H, ss); if (sap) SapGizle(p, true); Console.WriteLine(Nokta(p, o, M, m, d, ka, sol)); }
            }
            if (f != null) f.Close();
        }
        return 0;
    }
    static void Yaz(FileStream f, int W, int H, int ss)
    {
        var r = Cizici.Cerceve(cam, new List<Transform> { kok }, isik, W * ss, H * ss, (x, y) => new Vector3(.07f, .1f, .14f)); var b = new byte[W * H * 3];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) for (int c = 0; c < 3; c++) { float t = 0; for (int j = 0; j < ss; j++) for (int k = 0; k < ss; k++) t += Mathf.Clamp01(r[((y * ss + j) * W * ss + x * ss + k) * 3 + c]); b[(y * W + x) * 3 + c] = (byte)(t / (ss * ss) * 255 + .5f); }
        f.Write(b, 0, b.Length);
    }
    static string N2(Vector3 w) { var e = Quaternion.Inverse(cam.transform.rotation) * (w - cam.transform.position); if (e.z < .05f) return "null"; var pm_ = cam.projectionMatrix; return $"[{pm_.m00 * e.x / e.z * .5f + .5f:F4},{.5f - pm_.m11 * e.y / e.z * .5f:F4}]"; }
    static string Nokta(PlayerView p, Athlete o, Match M, ServisOlcumu m, int d, string k, bool sol)
    {
        var r = m.r; var s = new StringBuilder("{\"d\":" + d + ",\"kam\":\"" + k + "\",\"iskelet\":["); for (int i = 0; i < 15; i++) s.Append((i > 0 ? "," : "") + N2(p.LabKemik(i).position)); s.Append("],\"grip\":[" + N2(r.GripBottom) + "," + N2(r.GripTop) + "],\"kafaUc\":[" + N2(r.ShaftEnd) + "," + N2(r.RacketHeadTop) + "," + N2(r.RacketHeadLeft) + "," + N2(r.RacketHeadRight) + "],\"orta\":" + N2(r.StringBedCenter) + ",\"normal\":" + N2(r.StringBedCenter + r.StringBedNormal * .45f));
        Vector3 y = m.temasYeri; y.y = 1.15f; s.Append(",\"temas\":" + N2(m.temasYeri) + ",\"cikis\":" + N2(m.temasYeri + m.cikis * .6f) + ",\"mantar\":" + (M.s != null ? N2(m.mantar) : "null") + ",\"sinir\":[" + N2(y - new Vector3(.35f, 0, 0)) + "," + N2(y + new Vector3(.35f, 0, 0)) + "],\"ayak\":[" + N2(p.LabAyakUcu(0)) + "," + N2(p.LabAyakUcu(1)) + "],\"agirlik\":" + N2(m.agirlik));
        s.Append($",\"yuz\":{S(m.yuz, 1)},\"dirsek\":{S(m.dirsek, 0)},\"bilek\":[{S(m.bilekBuk, 0)},{S(m.bilekYan, 0)}],\"topUst\":{S(m.topUstGercek, 2)},\"gir\":[{S(p.LabKolGir(0), 3)},{S(p.LabKolGir(1), 3)}]}}"); return s.ToString();
    }
}
