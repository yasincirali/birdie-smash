// Tanıtım filmi çekimleri (2026-12-27, yasin: "bana cool ve kaliteli tanıtım videosu da çek"). Yalnız deneme dalı `video/tanitim-*`,
// `-bskip tanitim -bstsatir "<satır>"`: oyuncuya giren kod değişmez. Çekimler tool/tanitim/cekim.txt'den metinle gelir; kamera ve hız
// değişince yeniden derlemek gerekmez. Üç tür:
//  olay : sahnelenen tek vuruş (AkisOlay ile aynı yol: gerçek vuruş, gerçek fizik), kendi kameramız, ağır çekim eğrisi, HUD yok.
//  mac  : bot oynar, HUD'lu gerçek oyun ekranı; kare başına ekran yerleri ve kaydırmalar yazılır (parmak izi kurguda bunlardan).
//  dok  : figürlerin derisi + kemik matrisleri ikiliye yazılır; sinematik ışıklı sahne aynı karakterle Blender'da çizilir.
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    [DefaultExecutionOrder(2000)]
    class TanitimKam : MonoBehaviour
    {
        public GameRoot root; public System.Action<Camera> her; static readonly MethodInfo UZ = typeof(GameRoot).GetMethod("UzakModel", BindingFlags.Instance | BindingFlags.NonPublic), IS = typeof(GameRoot).GetMethod("CekimIsigi", BindingFlags.Instance | BindingFlags.NonPublic);
        void LateUpdate()
        {
            if (her == null || root == null || root.cam == null) return; her(root.cam);
            UZ.Invoke(root, new object[] { true }); IS.Invoke(root, new object[] { true, root.cam.transform.eulerAngles.y });
        }
    }
    public partial class EkranTuru
    {
        class TnAnahtar { public float t, fov = 40, rol; public char pa = '0', la = '0'; public Vector3 p, l; }
        static readonly CultureInfo TK = CultureInfo.InvariantCulture;
        static float TnF(string s, float v = 0) { float f; return s != null && float.TryParse(s, NumberStyles.Float, TK, out f) ? f : v; }
        static string TnAl(Dictionary<string, string> d, string k, string v = null) { string s; return d.TryGetValue(k, out s) ? s : v; }
        static Vector3 TnV(string s, out char anc) { anc = s[0]; var p = s.Substring(1).Split(','); return new Vector3(TnF(p[0]), TnF(p[1]), TnF(p[2])); }
        Texture2D tnTex; TanitimKam tnKam; readonly StringBuilder tnLog = new StringBuilder();

        IEnumerator TanitimTuru()
        {
            var a = System.Environment.GetCommandLineArgs(); string yol = null; for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-bstsatir") yol = a[i + 1];
            yield return Cek("00_ilk_kare"); if (yol == null || !File.Exists(yol)) { rap.AppendLine("satır dosyası yok"); yield break; }
            Ayar.antrenman = true; Ayar.reduce = false; Ayar.kariyerModu = false; Ayar.target = 21; Ayar.fps = false; Ayar.wins = Mathf.Max(5, Ayar.wins); Ayar.kosIpucu = true; Ayar.gear.eko.xp = 1000000; Ayar.easy = true;
            { var q = new Ilerleme(); for (int t = 0; t < 8; t++) for (int b = 0; b < 6; b++) q.tur[t][b] = 7; Ayar.ilerleme = q; }
            QualitySettings.antiAliasing = 0; root.cam.allowMSAA = false; tnKam = gameObject.AddComponent<TanitimKam>(); tnKam.root = root; Match.TanitimSade = true;
            { float t = Time.realtimeSinceStartup; while (root.HudKatman.PerdeVar && Time.realtimeSinceStartup - t < 60) yield return null; }
            foreach (var ham in File.ReadAllLines(yol))
            {
                var sat = ham.Trim(); if (sat.Length == 0 || sat[0] == '#') continue;
                var d = new Dictionary<string, string>(); foreach (var p in sat.Split('|')) { int e = p.IndexOf('='); if (e > 0) d[p.Substring(0, e).Trim()] = p.Substring(e + 1).Trim(); }
                string tur = TnAl(d, "tur", "olay"), ad = TnAl(d, "ad", "adsiz"); adim = "tanitim " + ad; float t0 = Time.realtimeSinceStartup;
                var bo = TnAl(d, "boy", "1080x1920").Split('x'); int W = int.Parse(bo[0]), H = int.Parse(bo[1]);
                if (tur != "dok") { if (Screen.width != W || Screen.height != H) yield return Boyut(W, H); if (tnTex == null || tnTex.width != Screen.width || tnTex.height != Screen.height) { if (tnTex != null) Destroy(tnTex); tnTex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); } }
                Guvenli.test = true; Guvenli.ust = H * .079f; Guvenli.alt = H * .043f; Guvenli.sol = Guvenli.sag = 0; Ayar.dil = TnAl(d, "dil", "tr"); if (root.ui != null) root.ui.Kirlet();
                IEnumerator k = tur == "dok" ? TnDok(ad, d) : tur == "mac" ? TnMac(ad, d) : tur == "kart" ? TnKart(ad, d) : tur == "giris" ? TnGiris(ad, d) : tur == "dolap" ? TnDolap(ad, d) : TnOlay(ad, d);
                while (true) { bool devam; try { devam = k.MoveNext(); } catch (System.Exception x) { rap.AppendLine(ad + " HATA " + x); break; } if (!devam) break; yield return k.Current; }
                tnKam.her = null; TnSade(true); root.HudKatman.enabled = true; SabitDt = HudDt = 0; Time.captureDeltaTime = 0; root.ekranMekan = -1; root.AnaMenu(); yield return Bekle(8);
                rap.AppendLine(ad + " · " + tur + " · " + (Time.realtimeSinceStartup - t0).ToString("F0") + " sn"); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
        }

        // görünüş: "kedi;sapka=viking;renk=kirmizi;g.desen=yildiz"
        void TnGiyin(string s)
        {
            var p = (s ?? "oyuncak").Split(';'); foreach (var k in new List<string>(Ayar.KOZ.Keys)) Ayar.KOZ[k] = Kozmetik.Varsayilan(k); Ayar.KOZ[Kozmetik.SAC] = "sprint"; Ayar.gear.renk = "mavi"; Ayar.GORUNUM["desen"] = "kumas"; Ayar.GORUNUM["sac"] = Ayar.GORUNUM["ten"] = "dogal"; Ayar.solak = false;
            Ayar.model = Ayar.ModelVar(p[0]) ? p[0] : "oyuncak";
            for (int i = 1; i < p.Length; i++) { int e = p[i].IndexOf('='); if (e < 0) continue; string k = p[i].Substring(0, e), v = p[i].Substring(e + 1); if (k == "renk") Ayar.gear.renk = v; else if (k.StartsWith("g.")) Ayar.GORUNUM[k.Substring(2)] = v; else if (k == "kafa" || k == "saft" || k == "grip" || k == "tel") Ayar.RGOR[k] = v; else Ayar.KOZ[k] = v; }
            Ayar.GearHesap();
        }
        IEnumerator TnMacKur(Dictionary<string, string> d)
        {
            TnGiyin(TnAl(d, "me")); Ayar.saha = TnAl(d, "saha", "turnuva"); Ayar.hizliRakip = TnAl(d, "op", "nova"); Ayar.kamera = TnAl(d, "aci", "yayin"); root.KameraDegisti(); root.ModelDegisti(); root.GorunumDegisti(); root.SahaDegisti();
            GameRoot.TurTohum = (int)TnF(TnAl(d, "tohum"), 4242); root.ekranMekan = (int)TnF(TnAl(d, "mekan"), 0) - 1; Ayar.kariyerModu = d.ContainsKey("kariyer"); Ayar.kariyerSecim = Ayar.kariyerModu ? (int)TnF(d["kariyer"]) : -1; botAcik = false; Match.TanitimHile = TnAl(d, "hile", "0") == "1";
            root.StartMatch(false, false, false); root.GirisAtla(); root.rakipKartT = 0; root.geriT = 0;
            if (d.ContainsKey("rk")) { var st = root.match.stil; st.isim = TnAl(d, "rkad", "Rakip"); st.kart = new OyuncuKarti { ad = st.isim, model = d["rk"] }; st.renk = TnAl(d, "rkrenk", "#8a4fd0"); st.yedek = st.renk; st.macSonu = TnAl(d, "rkdans", "robot"); st.kayipUzun = st.kayipOrta = null; root.ModelDegisti(); root.GorunumDegisti(); }
            { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < 90 && (Time.realtimeSinceStartup - t < 2 || AkSira("sfx", "artSira") > 0)) { HzKor(); yield return null; } }
            Random.InitState(7); rng = new System.Random((int)TnF(TnAl(d, "bot"), 11)); if (d.ContainsKey("imzap") && root.match.stil != null) root.match.stil.imzaP = TnF(d["imzap"]);
        }
        IEnumerator TnYaz(string ad, int n)
        {
            yield return new WaitForEndOfFrame(); RenderTexture.active = null; tnTex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); tnTex.Apply(false);
            string k = Path.Combine(dir, "kl_" + ad); if (n == 0) Directory.CreateDirectory(k); File.WriteAllBytes(Path.Combine(k, n.ToString("00000") + ".jpg"), tnTex.EncodeToJPG(96));
        }

        // ---- kamera ----
        // kam: "t:P>L@fov/rol; …" P ve L = çapa harfi + x,y,z (dünya ekseni: x sağ, y yukarı, z fileye doğru). Çapalar: 0 kort ortası, F vuruş yerinin
        // zemini (sabit), C temas noktası (sabit), B ben (canlı), K rakip (canlı), T top (canlı), D top (uçuş yönü ekseninde).
        List<TnAnahtar> TnKamera(string s)
        {
            var l = new List<TnAnahtar>(); foreach (var q in s.Split(';'))
            {
                var x = q.Trim(); if (x.Length == 0) continue; var k = new TnAnahtar(); int i = x.IndexOf(':'); k.t = TnF(x.Substring(0, i)); x = x.Substring(i + 1); int at = x.IndexOf('@'); if (at > 0) { var fr = x.Substring(at + 1).Split('/'); k.fov = TnF(fr[0], 40); if (fr.Length > 1) k.rol = TnF(fr[1]); x = x.Substring(0, at); }
                var pl = x.Split('>'); k.p = TnV(pl[0], out k.pa); k.l = TnV(pl[1], out k.la); l.Add(k);
            }
            return l;
        }
        Vector3 tnF, tnC, tnYon = Vector3.forward, tnTop; float tnT;
        Vector3 TnCapa(char c, Vector3 v)
        {
            var M = root.match;
            switch (c)
            {
                case 'F': return tnF + v; case 'C': return tnC + v;
                case 'B': { var w = AK_ME.GetValue(root) as PlayerView; return (w != null ? w.transform.position : Kit.W(M.me.x, M.me.y, 0)) + v; }
                case 'K': return Kit.W(M.op.x, M.op.y, 0) + v;
                case 'T': return tnTop + v;
                case 'D': { var f = tnYon; var r = Vector3.Cross(Vector3.up, f).normalized; return tnTop + r * v.x + Vector3.up * v.y + f * v.z; }
                default: return v;
            }
        }
        static float TnCr(float a, float b, float c, float d, float u) { return .5f * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u * u * u); }
        static Vector3 TnCr(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float u) { return new Vector3(TnCr(a.x, b.x, c.x, d.x, u), TnCr(a.y, b.y, c.y, d.y, u), TnCr(a.z, b.z, c.z, d.z, u)); }
        void TnKamKoy(Camera cam, List<TnAnahtar> l)
        {
            if (l == null || l.Count == 0) return; int i = 0; while (i < l.Count - 2 && tnT >= l[i + 1].t) i++; TnAnahtar b = l[i], c = l[Mathf.Min(i + 1, l.Count - 1)], a = l[Mathf.Max(0, i - 1)], e = l[Mathf.Min(l.Count - 1, i + 2)];
            float u = c.t > b.t ? Mathf.Clamp01((tnT - b.t) / (c.t - b.t)) : 0; if (l.Count == 2) u = u * u * (3 - 2 * u);
            var s = root.shuttle; if (s != null && root.match.s != null) tnTop = s.BodyPos;
            var p = TnCr(TnCapa(a.pa, a.p), TnCapa(b.pa, b.p), TnCapa(c.pa, c.p), TnCapa(e.pa, e.p), u); var bak = TnCr(TnCapa(a.la, a.l), TnCapa(b.la, b.l), TnCapa(c.la, c.l), TnCapa(e.la, e.l), u);
            float fov = TnCr(a.fov, b.fov, c.fov, e.fov, u), rol = TnCr(a.rol, b.rol, c.rol, e.rol, u); if (p.y < .06f) p.y = .06f;
            cam.transform.SetPositionAndRotation(p, Quaternion.LookRotation(bak - p, Vector3.up) * Quaternion.Euler(0, 0, rol));
            cam.projectionMatrix = Matrix4x4.Perspective(fov, (float)Screen.width / Screen.height, .05f, cam.farClipPlane);
        }
        // hiz: "τ:k; τ:k" (τ temasa göre maç saati, doğrusal ara değer)
        static float TnEgri(float[][] h, float t) { if (h.Length == 0) return 1; if (t <= h[0][0]) return h[0][1]; for (int i = 1; i < h.Length; i++) if (t < h[i][0]) return Mathf.Lerp(h[i - 1][1], h[i][1], (t - h[i - 1][0]) / (h[i][0] - h[i - 1][0])); return h[h.Length - 1][1]; }
        static float[][] TnHiz(string s) { var l = new List<float[]>(); if (s != null) foreach (var q in s.Split(';')) { var p = q.Split(':'); if (p.Length == 2) l.Add(new[] { TnF(p[0]), TnF(p[1], 1) }); } return l.ToArray(); }

        // Sinematik çekimde oyunun yardımcı çizgileri (yükseklik, iniş, erişim halkası), vuruş dalgası ve salınım izi çizilmez: figür ve top yalın görünür.
        void TnSade(bool g)
        {
            if (root.fx != null) root.fx.DalgaGorunur(g); if (root.shuttle == null) return;
            foreach (var l in root.shuttle.GetComponentsInChildren<LineRenderer>(true)) l.enabled = g;
            foreach (var r in root.shuttle.GetComponentsInChildren<MeshRenderer>(true)) { string n = r.name; if (n.StartsWith("inis") || n.StartsWith("durus") || n.StartsWith("hedef")) r.enabled = g; }
            if (g) return;
            foreach (var l in root.GetComponentsInChildren<LineRenderer>(false)) l.enabled = false;
            foreach (var t in root.GetComponentsInChildren<TrailRenderer>(false)) { t.emitting = false; t.Clear(); }
        }

        // ---- olay ----
        IEnumerator TnOlay(string ad, Dictionary<string, string> d)
        {
            yield return TnMacKur(d); var M = root.match; float N = Court.NET, O = Court.MID; var sw = TnAl(d, "sw", "-200,2.3,3").Split(','); string besle = TnAl(d, "besle", "ust");
            var SW = EfSw(TnF(sw[0]), TnF(sw[1]), TnF(sw[2]), sw.Length > 3 ? TnF(sw[3]) : 0); if (d.ContainsKey("smac")) Ayar.KOZ[Kozmetik.SMAC] = d["smac"];
            root.HudKatman.enabled = TnAl(d, "hud", "0") == "1"; SabitDt = HudDt = Time.captureDeltaTime = 1f / 60;
            M.s = null; M.icpt = null; M.between = false; M.matchDone = false; M.sc[0] = 3; M.sc[1] = 2; bool son = TnAl(d, "son", "0") == "1"; if (son) { M.sc[0] = M.target - 1; M.sc[1] = M.target - 3; } M.wait = 999; M.freeze = 0; for (int i = 0; i < 40; i++) { HzKor(); yield return null; }
            var op = TnAl(d, "opyer", "-1.7,3.8").Split(','); float ox = O + TnF(op[0]), oy = N - TnF(op[1]);
            M.energy = TnAl(d, "sicra", "1") == "1" ? 1 : .2f; M.me.nefes = M.op.nefes = 1; M.me.stun = M.op.stun = 0; M.flow = false; M.me.x = O; M.me.y = N + 3.4f; M.op.x = ox; M.op.y = oy; M.me.tx = float.NaN; M.me.vx = M.me.vy = 0; M.events.Clear(); for (int i = 0; i < 12; i++) { HzKor(); yield return null; }
            if (besle == "smac") EfUcur(M, "op", "smash", O, N - 4.4f, 2.6f, O + .9f, N + 4.6f, false, 40);
            else if (besle == "ust") EfUcur(M, "op", "clear", O + .3f, N - 5.2f, 2.3f, O + .35f, N + 5.2f, true, .95f); else if (besle == "duz") EfUcur(M, "op", "drive", O, N - 3.8f, 1.75f, O + .4f, N + 5.6f, false, 38); else EfUcur(M, "op", "drop", O, N - 1.8f, .9f, O + .3f, N + 1.6f, true, 1.25f);
            M.op.x = ox; M.op.y = oy; M.op.tx = float.NaN; M.op.vx = M.op.vy = 0; var I = M.icpt; if (I == null || I.who != "me") { rap.AppendLine(ad + ": plan yok"); yield break; }
            float yan = TnF(TnAl(d, "yan"), 0); M.me.x = I.x + (yan > 0 ? -yan : .45f) * M.me.el; M.me.y = I.y + (I.overhead ? .15f : .35f); tnF = Kit.W(M.me.x, M.me.y, 0); tnC = Kit.W(I.x, I.y, I.z);
            var kam = TnKamera(d["kam"]); var hiz = TnHiz(TnAl(d, "hiz")); float bas = TnF(TnAl(d, "bas"), -.6f), sure = TnF(TnAl(d, "sure"), 3), clkVur = 0, clk0 = M.clock, oran = 1; bool vurdu = false, kac = TnAl(d, "kac", "1") == "1"; var top = M.s; int n = 0, bekle = 0; tnT = 0; tnTop = tnC;
            bool sade = TnAl(d, "sade", "1") == "1"; tnKam.her = c => { TnKamKoy(c, kam); if (sade) TnSade(false); }; CourtView.YakinUc(true);
            while (n < sure * 60 && ++bekle < 1500)
            {
                float tau = vurdu ? M.clock - clkVur : top.t - I.t; bool yaz = vurdu || tau >= bas;
                if (!vurdu && M.s == top && M.icpt != null && top.t >= M.icpt.t - .004f) { vurdu = M.SwipeShot(SW); if (!vurdu) { rap.AppendLine(ad + ": vuruş kabul edilmedi"); break; } clkVur = M.clock; tnLog.AppendLine(ad + " " + n + " VURUS " + M.sonTip + " z " + M.me.tmZ.ToString("F2", TK)); }
                if (vurdu && kac && !M.between && !M.matchDone) { M.op.x = ox; M.op.y = oy; M.op.tx = float.NaN; M.op.stun = 1; if (M.icpt != null && M.icpt.who == "op") M.icpt.leave = true; }
                M.freeze = 0; if (M.slowT > 0) { M.slowT = 0; M.slow = 1; }
                float k = yaz ? Mathf.Max(.02f, TnEgri(hiz, tau)) : 1; SabitDt = HudDt = Mathf.Clamp(k / 60f / oran, .0004f, .05f); Time.captureDeltaTime = k / 60f; float c0 = M.clock; float dt = SabitDt; if (yaz) tnT = n / 60f;
                if (!yaz) HzKor(); yield return null; if (!yaz) HzKor(); if (M.clock > c0 && !M.over) oran = Mathf.Clamp((M.clock - c0) / dt, .3f, 1.2f);
                CourtView.YakinUc(true);
                if (yaz)
                {
                    var v = root.shuttle.BodyPos - tnTop; if (M.s != null && !M.s.dead) { var hv = new Vector3(M.s.vx, M.s.vz, -M.s.vy); if (hv.sqrMagnitude > 1) { hv = hv.normalized; hv.y *= .35f; tnYon = Vector3.Slerp(tnYon, hv.normalized, .25f); } }
                    if (n % 30 == 0) tnLog.AppendLine(ad + " " + n + " tau " + tau.ToString("F3", TK) + " k " + k.ToString("F2", TK) + " top " + tnTop.ToString("F2") + " dead " + (M.s == null || M.s.dead));
                    yield return TnYaz(ad, n); n++;
                }
            }
            rap.AppendLine(ad + " · " + n + " kare"); File.WriteAllText(Path.Combine(dir, "olaylar.txt"), tnLog.ToString()); GameRoot.TurTohum = 0;
        }

        // ---- mac (HUD'lu gerçek oyun) ----
        float tnEr, tnSv; bool tnSmac, tnBlok; float[] tnJest; string tnDuvar;
        void TnBot(Match M, int smacRalli, StringBuilder sb, int n)
        {
            bool jv = tnJest != null;
            float dt = 1f / 60;
            if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null) { tnSv += dt; if (tnSv < .35f) return; tnSv = 0; M.SwipeServe(18, -70, 1.6f); sb.AppendLine("KAYDIR " + n + " 18 -70 1.6 servis"); return; }
            Reach R; if (M.s == null || M.s.from != "op" || !M.ReachInfo(out R)) { tnEr = 0; return; }
            tnEr += dt; if (tnEr < .10f) return; var sw = new SwipeInput { R = 40, dist = 4, side = 1 }; tnEr = 0;
            if (tnDuvar != null)
            {   // duvar blok provası: duruş yokken clear, duruş açıkken smaç (bloklanır) ya da drop (okunur)
                bool acik = M.op.imzaT > 0 && M.op.imzaId == "duvarblok";
                if (acik && !R.over && M.s.z > 1.1f) { tnEr = .10f; return; }
                if (acik && R.over) { M.energy = 1; if (tnDuvar == "smac") { sw.dx = 26; sw.dy = -230; sw.speed = 2.4f; tnBlok = true; } else { sw.dx = 12; sw.dy = -110; sw.speed = .5f; tnSmac = true; } }
                else { sw.dx = (float)(rng.NextDouble() * 60 - 30); sw.dy = -200; sw.speed = 1.2f; M.energy = Mathf.Min(M.energy, .9f); }
            }
            else if (R.over && M.rally >= smacRalli && Mathf.Abs(M.me.y - Court.NET) > 2.6f) { M.energy = 1; sw.dx = 26; sw.dy = -230; sw.speed = 2.4f; if (jv) { sw.dx = tnJest[0]; sw.dy = tnJest[1]; sw.speed = tnJest[2]; sw.bekle = tnJest[3]; } tnSmac = true; }
            else { double k = rng.NextDouble(); if (R.over || k < .5) { sw.dx = (float)(rng.NextDouble() * 140 - 70); sw.dy = -200; sw.speed = 1.2f; } else if (k < .75) { sw.dx = (float)(rng.NextDouble() * 80 - 40); sw.dy = -120; sw.speed = .5f; } else { sw.dx = (float)(rng.NextDouble() * 180 - 90); sw.dy = -160; sw.speed = 1.8f; } M.energy = Mathf.Min(M.energy, .9f); }
            bool ok = M.SwipeShot(sw); sb.AppendLine("KAYDIR " + n + " " + sw.dx.ToString("F0", TK) + " " + sw.dy.ToString("F0", TK) + " " + sw.speed.ToString("F1", TK) + " " + (ok ? M.sonTip : "red"));
        }
        IEnumerator TnMac(string ad, Dictionary<string, string> d)
        {
            int denN = (int)TnF(TnAl(d, "dene"), 5); string kos = TnAl(d, "kos", "smac"); bool serbest = TnAl(d, "serbest", "0") == "1"; tnDuvar = TnAl(d, "duvar"); tnJest = null; if (d.ContainsKey("jest")) { tnJest = new float[4]; var jp = d["jest"].Split(','); for (int i = 0; i < jp.Length && i < 4; i++) tnJest[i] = TnF(jp[i]); }
            for (int dene = 0; dene < denN; dene++)
            {
                d["bot"] = ((int)TnF(TnAl(d, "bot0"), 11) + dene).ToString(); d["tohum"] = ((int)TnF(TnAl(d, "tohum0"), 4242) + dene * 31).ToString(); yield return TnMacKur(d); var M = root.match; M.gorevler.Clear(); var sb = new StringBuilder(); int smR = (int)TnF(TnAl(d, "smacralli"), 5); float enCok = TnF(TnAl(d, "sure"), 12);
                M.sc[0] = (int)TnF(TnAl(d, "ben"), 9); M.sc[1] = (int)TnF(TnAl(d, "rakip"), 7); bool son = TnAl(d, "son", "0") == "1"; if (son && !d.ContainsKey("ben")) { M.sc[0] = M.target - 1; M.sc[1] = M.target - 3; }
                if (d.ContainsKey("hedef")) M.target = (int)TnF(d["hedef"]);
                M.server = "me"; M.wait = 0; typeof(Match).GetMethod("SetupServe", EF_OZEL).Invoke(M, null); SabitDt = HudDt = Time.captureDeltaTime = 1f / 60; tnSmac = tnBlok = false; tnEr = tnSv = 0; for (int i = 0; i < 30; i++) { HzKor(); yield return null; }
                tnF = Kit.W(M.me.x, M.me.y, 0); if (d.ContainsKey("kam")) { var kam = TnKamera(d["kam"]); bool sade = TnAl(d, "sade", "1") == "1"; tnKam.her = c => { TnKamKoy(c, kam); if (sade) TnSade(false); }; root.HudKatman.enabled = false; }
                bool online = TnAl(d, "online", "0") == "1"; int birak = (int)TnF(TnAl(d, "birak"), 0), sonN = 0; root.EkranOnlineDans(online); string imz = null; int okN = 0; int n = 0, s0 = M.sc[0], s1 = M.sc[1], ben = M.me.tmN, op = M.op.tmN, bitK = -1; bool kazandi = false, olu = false, akis = false; float sonra = TnF(TnAl(d, "sonra"), 1.6f);
                while (n < enCok * 60)
                {
                    tnT = n / 60f; if (tnKam.her != null) { M.freeze = 0; CourtView.YakinUc(true); } bool birakti = birak > 0 && M.rally >= birak && M.s != null && M.s.from == "op"; if (birakti) M.me.stun = Mathf.Max(M.me.stun, .3f); else TnBot(M, smR, sb, n);
                    if (online && M.matchDone) { sonN++; if (root.RakipZafer && TN_T0.GetValue(root) is float ts0 && ts0 >= 0) TN_T0.SetValue(root, Time.unscaledTime - sonN / 60f); if (sonN == 168) AK_GEC.SetValue(root, true); }   // turun kareleri yavaş: süre kareyle sayılır (gerçekte 2,8 sn)
                    if (tnBlok && !M.between && M.s != null && M.s.from == "op") M.me.stun = Mathf.Max(M.me.stun, .3f);
                    if (!serbest && tnSmac && !M.between && M.s != null && M.s.from == "me") { M.op.stun = 1; if (M.icpt != null && M.icpt.who == "op") M.icpt.leave = true; }
                    yield return null; yield return TnYaz(ad, n);
                    var c = root.cam; var b = root.shuttle.BodyPos; var q = c.WorldToViewportPoint(b); var m = c.WorldToViewportPoint(Kit.W(M.me.x, M.me.y, .9f)); sb.AppendLine("K " + n + " " + q.x.ToString("F4", TK) + " " + q.y.ToString("F4", TK) + " " + m.x.ToString("F4", TK) + " " + m.y.ToString("F4", TK) + " " + M.clock.ToString("F3", TK));
                    if (M.me.tmN != ben) { ben = M.me.tmN; sb.AppendLine("VUR " + n + " me " + (M.s != null ? M.s.type : "-") + " " + (M.s != null ? M.s.Speed.ToString("F1", TK) : "0")); }
                    if (M.op.tmN != op) { op = M.op.tmN; sb.AppendLine("VUR " + n + " op " + (M.s != null ? M.s.type : "-") + " " + (M.s != null ? M.s.Speed.ToString("F1", TK) : "0")); }
                    { string im = M.op.imzaT > 0 ? M.op.imzaId : null; if (im != imz) { imz = im; sb.AppendLine("IMZA " + n + " " + (im ?? "-")); } if (M.okudun != okN) { okN = M.okudun; sb.AppendLine("OKUDUN " + n); } }
                    if (M.s != null && M.s.dead != olu) { olu = M.s.dead; if (olu) sb.AppendLine("YER " + n); } if (M.flow != akis) { akis = M.flow; sb.AppendLine("AKIS " + n + " " + akis); }
                    if (bitK < 0 && (M.sc[0] != s0 || M.sc[1] != s1)) { bitK = n; kazandi = M.sc[0] != s0; sb.AppendLine("SAYI " + n + " " + (kazandi ? "ben" : "rakip")); if (!kazandi && kos != "kayip" && kos != "blok" && kos != "imza") break; }
                    n++; if (bitK >= 0 && n > bitK + sonra * 60) break;
                }
                rap.AppendLine(ad + " deneme " + dene + " · " + n + " kare · kazandı " + kazandi + " · smaç " + tnSmac); SabitDt = HudDt = 0; Time.captureDeltaTime = 0;
                bool tuttu = kos == "hile" ? kazandi && M.hileler > 0 && M.sonHile != null : kos == "imza" ? bitK >= 0 && M.imzaSay > 0 : kos == "blok" ? bitK >= 0 && !kazandi && tnBlok : kos == "oku" ? kazandi && M.okudun > 0 : kos == "kayip" ? bitK >= 0 && !kazandi : kazandi && tnSmac; rap.AppendLine("   hile " + M.hileler + " " + M.sonHile + " imza " + M.imzaSay + " okudun " + M.okudun + " karşı " + (M.stil != null ? M.stil.isim : "-"));
                if (tuttu) { File.WriteAllText(Path.Combine(dir, "mac_" + ad + ".txt"), sb.ToString()); break; }
                var k = Path.Combine(dir, "kl_" + ad); if (dene < denN - 1 && Directory.Exists(k)) Directory.Delete(k, true); else File.WriteAllText(Path.Combine(dir, "mac_" + ad + ".txt"), sb.ToString()); tnKam.her = null; root.AnaMenu(); yield return Bekle(6);
            }
            GameRoot.TurTohum = 0; root.EkranOnlineDans(false);
        }
        // ---- giris: tur finali girişi (yürüyüş + VS kartı), gerçek akış ----
        IEnumerator TnGiris(string ad, Dictionary<string, string> d)
        {
            yield return TnMacKur(d); root.AnaMenu(); yield return Bekle(8); string gor = PlayerPrefs.GetString("tuytop_rakip_giris", ""); PlayerPrefs.DeleteKey("tuytop_rakip_giris");
            Ayar.kariyerModu = true; Ayar.kariyerSecim = (int)TnF(TnAl(d, "kariyer"), 5); GameRoot.TurTohum = (int)TnF(TnAl(d, "tohum"), 4242); root.ekranMekan = (int)TnF(TnAl(d, "mekan"), 0) - 1;
            GameRoot.geriKapali = false; SabitDt = HudDt = Time.captureDeltaTime = 1f / 60; root.StartMatch(false, false, false); GameRoot.geriKapali = true; botAcik = false; int n = 0, enCok = (int)(TnF(TnAl(d, "sure"), 6) * 60);
            rap.AppendLine(ad + ": giriş " + root.GirisSure.ToString("F2", TK) + " sn · yürüyüş " + root.PatronYuruyor + " · final " + root.PatronFinal);
            while (n < enCok && root.girisT > 0) { yield return null; yield return TnYaz(ad, n); n++; }
            rap.AppendLine(ad + ": " + n + " kare · " + root.HudKatman.VsTani); PlayerPrefs.SetString("tuytop_rakip_giris", gor); root.GirisAtla(); SabitDt = HudDt = 0; Time.captureDeltaTime = 0; GameRoot.TurTohum = 0;
        }
        // ---- dolap: gerçek Dolap sayfasında parça deneme (dizi: "sn:sayfa=5; sn:sapka=viking; sn:aci=25; sn:hiz=40") ----
        IEnumerator TnDolap(string ad, Dictionary<string, string> d)
        {
            TnGiyin(TnAl(d, "me")); root.AnaMenu(); root.ModelDegisti(); root.GorunumDegisti(); yield return Bekle(20); var ui = root.ui; bool r0 = Ayar.reduce, rs0 = Ayar.reduceSecim; if (TnAl(d, "sade", "1") == "1") Ayar.reduce = Ayar.reduceSecim = true;
            ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(30); var l = new List<KeyValuePair<float, string>>(); foreach (var q in TnAl(d, "dizi", "").Split(';')) { var p = q.Trim().Split(':'); if (p.Length == 2) l.Add(new KeyValuePair<float, string>(TnF(p[0]), p[1])); }
            int i = 0, n = 0, K = (int)(TnF(TnAl(d, "sure"), 5) * 60); float aci = root.vitrin.a, hiz = 0;
            System.Action<string> yap = x =>
            {
                int e = x.IndexOf('='); if (e < 0) return; string k = x.Substring(0, e), v = x.Substring(e + 1);
                if (k == "sayfa") ui.KarakterAc((int)TnF(v)); else if (k == "gec") ui.KategoriGec((int)TnF(v)); else if (k == "aci") aci = TnF(v); else if (k == "hiz") hiz = TnF(v); else if (k == "tak") { var t = v.Split('/'); if (t.Length == 2) { Ayar.KOZ[t[0]] = t[1]; root.GorunumDegisti(); ui.Kirlet(); } } else ui.KarakterDene(k, v);
            };
            while (i < l.Count && l[i].Key < 0) { yap(l[i++].Value); yield return Bekle(40); }
            SabitDt = HudDt = Time.captureDeltaTime = 1f / 60;
            while (n < K)
            {
                while (i < l.Count && l[i].Key <= n / 60f) { yap(l[i].Value); rap.AppendLine(ad + " kare " + n + " " + l[i].Value + " · " + ui.DolapTani); i++; }
                aci += hiz / 60f; root.vitrin.a = aci; yield return null; yield return TnYaz(ad, n); n++;
            }
            SabitDt = HudDt = 0; Time.captureDeltaTime = 0; yield return Cek("dolap_" + ad); Ayar.reduce = r0; Ayar.reduceSecim = rs0; ui.Kirlet();
        }
        static readonly FieldInfo TN_T0 = typeof(GameRoot).GetField("dansT0", EF_OZEL);

        // ---- kart: kayıp kartı (gerçek maç sonu akışı) ----
        IEnumerator TnKart(string ad, Dictionary<string, string> d)
        {
            yield return TnMacKur(d); var M = root.match; if (d.ContainsKey("hedef")) M.target = (int)TnF(d["hedef"]); M.sc[0] = (int)TnF(TnAl(d, "ben"), 14); M.sc[1] = (int)TnF(TnAl(d, "rakip"), 15); if (d.ContainsKey("kacan")) M.kacan[d["kacan"]] = (int)TnF(TnAl(d, "kacanSay"), 3); ReklamHazirTest = false; bool won = M.sc[0] > M.sc[1];
            root.EkranBitir(won); int n = 0; float t0 = Time.realtimeSinceStartup; float sure = TnF(TnAl(d, "sure"), 6);
            while (Time.realtimeSinceStartup - t0 < sure) { if (n % 2 == 0) tnLog.AppendLine(ad + " kare " + (n / 2) + " t " + (Time.realtimeSinceStartup - t0).ToString("F3", TK)); if (n % 2 == 0) yield return TnYaz(ad, n / 2); n++; yield return null; }
            yield return Cek("kart_" + ad); rap.AppendLine(ad + " · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "") + " · düğme " + root.bittiDugme + " · alt " + root.bittiAltNot); File.WriteAllText(Path.Combine(dir, "olaylar.txt"), tnLog.ToString()); GameRoot.TurTohum = 0;
        }

        // ---- dok: figürü ikiliye yaz ----
        class TnParca { public Renderer r; public int bas, say; public bool deri; }
        IEnumerator TnDok(string ad, Dictionary<string, string> d)
        {
            TnGiyin(TnAl(d, "me")); var g = PlayerView.Benim(); PlayerView pv; string opId = TnAl(d, "op");
            if (opId != null) { var ost = Match.STIL[opId]; var of = PlayerView.RakipForma(ost); var og = PlayerView.RakipMenu(ost, of); og.sapka = null; pv = PlayerView.Build(root.transform, PlayerView.ModelAd(og), false, of, false, og); } else pv = PlayerView.Build(root.transform, Ayar.model, true, g.forma, false, g); yield return null; yield return null;
            bool sekilli = TnAl(d, "yuz", "0") == "1"; string poz = TnAl(d, "poz", "sevinc"), id = TnAl(d, "id", "zafer"); float sure = TnF(TnAl(d, "sure"), 2.4f), hz = TnF(TnAl(d, "hz"), 120), t0 = TnF(TnAl(d, "bas"), 0); int K = Mathf.Max(1, Mathf.RoundToInt(sure * hz)); SabitDt = 1 / hz; Time.captureDeltaTime = 1 / hz;
            // rekabet: "sn:DURUS; sn:DURUS/ayak" — Oyna afişinin duruşları (Rekabet.cs), kendi ritmi ve yayıyla; ayak 1 sol 2 sağ tepinme, 3 sıçrama
            var rkS = new List<KeyValuePair<float, string>>(); foreach (var q in TnAl(d, "dizi", "0:YASLI").Split(';')) { var p = q.Trim().Split(':'); if (p.Length == 2) rkS.Add(new KeyValuePair<float, string>(TnF(p[0]), p[1])); }
            var bakP = TnV("0" + TnAl(d, "bak", "0,1.25,4"), out _); int rkI = -1; float rkBas = 0, rkSon = -1; Durus rkD = null; var rkE = new float[Durus.N]; var ritim = typeof(Rekabet).GetMethod("Ritim", BindingFlags.Static | BindingFlags.NonPublic);
            System.Action<float> rkKoy = t =>
            {
                if (t <= rkSon) return; float h = rkSon < 0 ? 1 / hz : t - rkSon; rkSon = t;
                while (rkI + 1 < rkS.Count && t >= rkS[rkI + 1].Key) { rkI++; var a2 = rkS[rkI].Value.Split('/'); rkD = (Durus)typeof(Rekabet).GetField(a2[0], BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).GetValue(null); rkBas = t; if (a2.Length > 1) { int ay = (int)TnF(a2[1]); if (ay == 3) pv.RekabetZipla(3.2f); else pv.RekabetTepin(ay - 1); } }
                ritim.Invoke(null, new object[] { rkD, t - rkBas, t, rkE }); pv.RekabetPoz(Vector3.zero, 0, rkD, rkE, bakP, h, t, false, null);
            };
            System.Action<float> koy = t => { if (poz == "rekabet") rkKoy(t); else if (poz == "smac") pv.ShowSmac(Vector3.zero, 0, id, t); else if (poz == "vitrin") pv.ShowVitrin(Vector3.zero, 0); else if (poz == "klip") pv.ShowPoz(Vector3.zero, 0, id, t / sure); else pv.ShowSevinc(Vector3.zero, 0, id, t); };
            koy(t0); yield return null; koy(t0); var pl = new List<TnParca>(); var skW = new List<float[]>(); var dug = new List<Transform>(); var ix = new Dictionary<Transform, int>(); System.Func<Transform, int> no = t => { int i; if (!ix.TryGetValue(t, out i)) { ix[t] = i = dug.Count; dug.Add(t); } return i; };
            var js = new StringBuilder("{\"parcalar\":["); var kaplama = new Dictionary<Texture, string>(); int pn = 0;
            using (var ag = new BinaryWriter(File.Create(Path.Combine(dir, "dk_" + ad + ".ag"))))
            {
                foreach (var r in pv.GetComponentsInChildren<Renderer>(true))
                {
                    var sm = r as SkinnedMeshRenderer; Mesh m = sm != null ? sm.sharedMesh : r.GetComponent<MeshFilter>() != null ? r.GetComponent<MeshFilter>().sharedMesh : null; if (m == null || r is TrailRenderer || r is LineRenderer) continue; if (!m.isReadable) { rap.AppendLine(ad + ": okunmaz ağ " + r.name + " / " + m.name); continue; }
                    if (r.name.Contains("golge") || r.name.Contains("maske") || r.name.Contains("disk")) continue;
                    long off = ag.BaseStream.Position; var v = m.vertices; var nr = m.normals; var uv = m.uv; var u2 = m.uv2; if (nr.Length != v.Length) { nr = new Vector3[v.Length]; } Vector3[] bs = null;
                    if (sm != null && m.blendShapeCount > 0 && !sekilli) { bs = new Vector3[v.Length]; var dv = new Vector3[v.Length]; for (int b = 0; b < m.blendShapeCount; b++) { float w = sm.GetBlendShapeWeight(b); if (Mathf.Abs(w) < .01f) continue; m.GetBlendShapeFrameVertices(b, 0, dv, null, null); float fw = m.GetBlendShapeFrameWeight(b, 0); for (int i = 0; i < v.Length; i++) bs[i] += dv[i] * (w / Mathf.Max(.001f, fw)); } }
                    for (int i = 0; i < v.Length; i++) { var q = bs != null ? v[i] + bs[i] : v[i]; ag.Write(q.x); ag.Write(q.y); ag.Write(q.z); } foreach (var q in nr) { ag.Write(q.x); ag.Write(q.y); ag.Write(q.z); }
                    for (int i = 0; i < v.Length; i++) { var q = i < uv.Length ? uv[i] : Vector2.zero; ag.Write(q.x); ag.Write(q.y); } for (int i = 0; i < v.Length; i++) { var q = i < u2.Length ? u2[i] : Vector2.zero; ag.Write(q.x); ag.Write(q.y); }
                    var bw = m.boneWeights; bool deri = sm != null && bw.Length == v.Length && sm.bones.Length > 0; if (deri) foreach (var b in bw) { ag.Write((short)b.boneIndex0); ag.Write((short)b.boneIndex1); ag.Write((short)b.boneIndex2); ag.Write((short)b.boneIndex3); ag.Write(b.weight0); ag.Write(b.weight1); ag.Write(b.weight2); ag.Write(b.weight3); }
                    var alt = new StringBuilder(); for (int s = 0; s < m.subMeshCount; s++) { var tr = m.GetTriangles(s); alt.Append(s > 0 ? "," : "").Append(tr.Length); foreach (var i in tr) ag.Write(i); }
                    if (deri) { var bp = m.bindposes; foreach (var b in bp) for (int i = 0; i < 3; i++) for (int j = 0; j < 4; j++) ag.Write(b[i, j]); }
                    js.Append(pn++ > 0 ? "," : "").Append("{\"ad\":\"").Append(r.name).Append("\",\"off\":").Append(off).Append(",\"v\":").Append(v.Length).Append(",\"deri\":").Append(deri ? 1 : 0).Append(",\"ucgen\":[").Append(alt).Append("],\"dugum\":").Append(no(r.transform)).Append(",\"kemik\":[");
                    if (deri) for (int i = 0; i < sm.bones.Length; i++) js.Append(i > 0 ? "," : "").Append(sm.bones[i] != null ? no(sm.bones[i]) : no(r.transform)); js.Append("],\"bind\":").Append(deri ? m.bindposes.Length : 0).Append(",\"acik\":").Append(r.enabled && r.gameObject.activeInHierarchy ? 1 : 0).Append(",\"mat\":["); int mi = 0;
                    foreach (var mt in r.sharedMaterials)
                    {
                        js.Append(mi++ > 0 ? "," : "").Append("{"); if (mt != null)
                        {
                            js.Append("\"ad\":\"").Append(mt.name.Replace("\"", "")).Append("\",\"golge\":\"").Append(mt.shader.name).Append("\",\"kuyruk\":").Append(mt.renderQueue);
                            foreach (var pr in new[] { "_Color", "_EmissionColor", "_TintColor", "_Kar", "_Vur" }) if (mt.HasProperty(pr)) { var c = mt.GetColor(pr); js.Append(",\"").Append(pr).Append("\":[").Append(c.r.ToString("F4", TK)).Append(",").Append(c.g.ToString("F4", TK)).Append(",").Append(c.b.ToString("F4", TK)).Append(",").Append(c.a.ToString("F4", TK)).Append("]"); }
                            foreach (var pr in new[] { "_Glossiness", "_Metallic", "_BumpScale" }) if (mt.HasProperty(pr)) js.Append(",\"").Append(pr).Append("\":").Append(mt.GetFloat(pr).ToString("F3", TK));
                            foreach (var pr in new[] { "_MainTex", "_BumpMap" }) if (mt.HasProperty(pr)) { var tx = mt.GetTexture(pr); if (tx == null) continue; string dn; if (!kaplama.TryGetValue(tx, out dn)) { dn = "dkt_" + (string.IsNullOrEmpty(tx.name) ? ad + "_" + kaplama.Count : tx.name.Replace("/", "_").Replace(" ", "_")) + ".png"; kaplama[tx] = dn; if (!File.Exists(Path.Combine(dir, dn))) TnDoku(tx, Path.Combine(dir, dn)); } js.Append(",\"").Append(pr).Append("\":\"").Append(dn).Append("\""); if (pr == "_MainTex") { var st = mt.GetTextureScale(pr); var so = mt.GetTextureOffset(pr); js.Append(",\"st\":[").Append(st.x.ToString("F4", TK)).Append(",").Append(st.y.ToString("F4", TK)).Append(",").Append(so.x.ToString("F4", TK)).Append(",").Append(so.y.ToString("F4", TK)).Append("]"); } }
                        }
                        js.Append("}");
                    }
                    js.Append("]}"); pl.Add(new TnParca { r = r, say = sekilli && sm != null ? m.blendShapeCount : 0 });
                }
            }
            js.Append("],\"dugum\":["); for (int i = 0; i < dug.Count; i++) js.Append(i > 0 ? "," : "").Append("\"").Append(dug[i].name).Append("\""); js.Append("],\"kare\":").Append(K).Append(",\"hz\":").Append(hz.ToString("F1", TK)).Append(",\"poz\":\"").Append(poz).Append("\",\"id\":\"").Append(id).Append("\"}");
            File.WriteAllText(Path.Combine(dir, "dk_" + ad + ".json"), js.ToString());
            using (var hr = new BinaryWriter(File.Create(Path.Combine(dir, "dk_" + ad + ".hrk")))) for (int f = 0; f < K; f++)
                {
                    koy(t0 + f / hz); foreach (var t in dug) { var w = t.localToWorldMatrix; for (int i = 0; i < 3; i++) for (int j = 0; j < 4; j++) hr.Write(w[i, j]); } if (sekilli) { var l = new List<float>(); foreach (var p in pl) for (int b = 0; b < p.say; b++) l.Add(((SkinnedMeshRenderer)p.r).GetBlendShapeWeight(b)); skW.Add(l.ToArray()); } foreach (var p in pl) hr.Write((byte)(p.r != null && p.r.enabled && p.r.gameObject.activeInHierarchy ? 1 : 0)); if (f % 4 == 3) yield return null;
                }
            if (sekilli)
            {   // yalnız kullanılan şekiller: köşe ve normal farkları + kare başına ağırlık (0–1)
                var sj = new StringBuilder("["); int k0 = 0, sn = 0; var kul = new List<int>();
                using (var sw = new BinaryWriter(File.Create(Path.Combine(dir, "dk_" + ad + ".sek")))) for (int pi = 0; pi < pl.Count; pi++)
                    {
                        if (pl[pi].say == 0) continue; var m = ((SkinnedMeshRenderer)pl[pi].r).sharedMesh; var dv = new Vector3[m.vertexCount]; var dn = new Vector3[m.vertexCount];
                        for (int b = 0; b < pl[pi].say; b++, k0++) { float en = 0; foreach (var w in skW) en = Mathf.Max(en, Mathf.Abs(w[k0])); if (en < .5f) continue; int fr = m.GetBlendShapeFrameCount(b) - 1; m.GetBlendShapeFrameVertices(b, fr, dv, dn, null); foreach (var q in dv) { sw.Write(q.x); sw.Write(q.y); sw.Write(q.z); } foreach (var q in dn) { sw.Write(q.x); sw.Write(q.y); sw.Write(q.z); } sj.Append(sn++ > 0 ? "," : "").Append("{\"p\":").Append(pi).Append(",\"ad\":\"").Append(m.GetBlendShapeName(b)).Append("\",\"tam\":").Append(m.GetBlendShapeFrameWeight(b, fr).ToString("F1", TK)).Append(",\"v\":").Append(m.vertexCount).Append("}"); kul.Add(k0); }
                    }
                using (var sa = new BinaryWriter(File.Create(Path.Combine(dir, "dk_" + ad + ".sag")))) foreach (var w in skW) foreach (int i in kul) sa.Write(w[i]);
                File.WriteAllText(Path.Combine(dir, "dk_" + ad + ".sekil.json"), sj.Append("]").ToString()); rap.AppendLine(ad + " · " + sn + " şekil");
            }
            rap.AppendLine(ad + " · " + pl.Count + " parça · " + dug.Count + " düğüm · " + K + " kare · " + Ayar.model); Destroy(pv.gameObject); SabitDt = 0; Time.captureDeltaTime = 0;
        }
        static void TnDoku(Texture t, string yol)
        {
            var rt = RenderTexture.GetTemporary(t.width, t.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Graphics.Blit(t, rt); var o = RenderTexture.active; RenderTexture.active = rt; var x = new Texture2D(t.width, t.height, TextureFormat.RGBA32, false); x.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0); x.Apply(); RenderTexture.active = o; RenderTexture.ReleaseTemporary(rt); File.WriteAllBytes(yol, x.EncodeToPNG()); Destroy(x);
        }
    }
}
