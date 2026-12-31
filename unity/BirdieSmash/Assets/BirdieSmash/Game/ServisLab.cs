#if UNITY_EDITOR || DEVELOPMENT_BUILD
// Servis laboratuvarı (2026-12-31, yasin'in servis yönergesi §13). Servisi kare kare durdurup ölçen geliştirme sahnesi; ürün derlemesine girmez.
//  Açılış: Editor'de menü "Birdie Smash > Animation > Service Laboratory" (Editor/ServisLabMenu.cs), geliştirme derlemesinde -bsservislab.
//  Maçın kendi kodu koşar (Core/Match, PlayerView, ShuttleView): laboratuvarın ayrı pozu yok. Zaman sabit adımlı; geri sarma baştan
//  yeniden koşturur (aynı tohum, aynı adım = aynı kare). Kayıt, ekonomi, ölçüm ve reklam başlamaz (GameRoot kurulmaz).
//  Sayılar PlayerViewServisLab.ServisOlc'tan: Unity'siz servis testi de aynı işlevi okur.
//  Renkler: yeşil hedefte, sarı uyarı, kırmızı hatalı, camgöbeği topun fizik yönü, turuncu raketin (animasyonun) yönü.
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public class ServisLab : MonoBehaviour
    {
        public const string ISTEK = "birdie_servislab";   // Editor menüsü bu anahtarı açar (SessionState), oyun kipine geçer
        static bool? istek;
        public static bool Istek
        {
            get
            {
                if (istek == null)
                {
                    istek = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-bsservislab") >= 0;
#if UNITY_EDITOR
                    if (UnityEditor.SessionState.GetBool(ISTEK, false)) istek = true;
#endif
                }
                return istek.Value;
            }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sil() { istek = null; }   // alan yeniden yüklemesi kapalıyken
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Boot() { if (Istek && FindFirstObjectByType<ServisLab>() == null) new GameObject("servis_lab").AddComponent<ServisLab>(); }

        // Yönergedeki servis türleri (oyundaki adları: kisa, flick, yuksek; dördüncüsü oyunda kapalı).
        public static readonly string[] TUR = { "kisa", "flick", "yuksek", ServisPlan.FH_KISA }, TUR_AD = { "A Backhand Short", "B Backhand Flick", "C Forehand High", "D Forehand Short (off)" };
        public static readonly string[] KAM = { "Front", "Side", "Back", "Top", "Isometric", "Grip close-up", "Foot close-up", "Racket impact close-up", "Shuttle release close-up", "Full court" };
        static readonly string[] CIZ = { "Skeleton", "Joint axes", "IK targets", "Pole vectors", "Racket shaft", "Racket face normal", "String bed center", "Shuttle cork", "Shuttle velocity", "Racket head trajectory", "Foot contacts", "Center of mass", "1.15 m limit", "Net clearance", "Service boundaries" };
        static readonly int[] FPS = { 30, 60, 90, 120, 0 }; static readonly float[] HIZ = { .1f, .25f, .5f, 1 };
        const float BASTA = .5f, SONDA = .9f;   // bekleyiş ve temastan sonra gösterilen süre (sn)

        int model, raket, tur, kam = 1, fps = 1, hiz = 3; bool solak, ben = true, sagKutu = true, azalt, dongu = true, oynar; float hedef;
        readonly bool[] ciz = new bool[15];
        Transform sahne; Camera cam; Light isik; Match M; PlayerView pm, po; ShuttleView top; Transform mantar; System.Random rng;
        int kare, temasKare = -1, birakKare = -1, takipKare = -1, basKare = -1, olay; float sure, biriken; ServisOlcumu o, oT; bool olcVar, temasVar; float cizgiM = 9, ayakKay, kemik; readonly Vector3[] ayak0 = new Vector3[2]; readonly float[] boy0 = new float[8];
        readonly List<Vector3> iz = new List<Vector3>(512); readonly List<float> zaman = new List<float>(512); Vector2 kay; Material cizM; bool hazir; string hata;
        static readonly BindingFlags OZEL = BindingFlags.NonPublic | BindingFlags.Instance;

        PlayerView Vuran { get { return ben ? pm : po; } }
        Athlete VuranA { get { return ben ? M.me : M.op; } }

        void Start()
        {
            Application.targetFrameRate = 60;
            foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None)) c.gameObject.SetActive(false);
            var cg = new GameObject("kamera"); cg.transform.SetParent(transform, false); cam = cg.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.nearClipPlane = .03f; cam.farClipPlane = 80; cam.fieldOfView = 38;
            var lg = new GameObject("isik"); lg.transform.SetParent(transform, false); isik = lg.AddComponent<Light>(); isik.type = LightType.Directional; isik.intensity = .85f; isik.shadows = LightShadows.Soft; lg.transform.rotation = Quaternion.Euler(52, -24, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.55f, .58f, .6f);
            foreach (int i in new[] { 4, 5, 6, 8, 9, 12 }) ciz[i] = true; model = Mathf.Max(0, System.Array.IndexOf(Ayar.MODELLER, "oyuncak")); Yenile();
        }
        void OnDestroy() { ServisPlan.KISA_FH = false; if (cizM != null) Destroy(cizM); }

        // Seçim değişti: sahne ve figürler baştan kurulur.
        void Yenile()
        {
            hazir = false; hata = null; if (sahne != null) Destroy(sahne.gameObject); sahne = new GameObject("sahne").transform; sahne.SetParent(transform, false);
            string md = Ayar.MODELLER[model]; if (!Ayar.ModelVar(md)) { hata = md + ": modelin FBX'i bu projede yok"; return; }
            Match m = Mac(); if (m == null) { hata = "servis kurulamadı"; return; }
            Color bg; CourtView.Build(sahne, "salon", out bg); cam.backgroundColor = bg; NetView.Build(sahne, m.net);
            var g = PlayerView.Benim(); g.model = md; g.solak = solak && ben; g.kafa = RaketSekil.SIRA[raket]; pm = PlayerView.Build(sahne, md, true, g.forma, false, g);
            var r = PlayerView.Rakip(null, Kit.Hex("#e2553b")); r.model = md; r.solak = solak && !ben; r.kafa = RaketSekil.SIRA[raket]; po = PlayerView.Build(sahne, md, false, r.forma, false, r);
            top = ShuttleView.Build(sahne); top.cam = cam; mantar = null; foreach (var t in top.GetComponentsInChildren<Transform>(true)) if (t.name == "mantar") mantar = t;
            hazir = true; Bastan(); Tara();
        }
        Match Mac()
        {   // istenen servisi (kim, kutu, tür) veren ilk tohum
            for (int t = 1; t < 600; t++)
            {
                var m = new Match(t, new MatchOptions { easy = true, target = 21, solak = solak && ben, stil = KariyerVeri.RakipTaban(1), reduce = azalt }); if (solak && !ben) m.op.el = -1;
                m.server = ben ? "me" : "op"; m.sc[ben ? 0 : 1] = sagKutu ? 0 : 1; typeof(Match).GetMethod("SetupServe", OZEL).Invoke(m, null); if (ben || m.op.svTur == (tur == 3 ? "kisa" : TUR[tur])) { m.reduce = azalt; if (!ben) m.wait = BASTA; return m; }
            }
            return null;
        }
        void Bastan()
        {
            M = Mac(); if (M == null) { hazir = false; return; } rng = new System.Random(7); kare = 0; sure = 0; biriken = 0; olay = VuranA.tmN; iz.Clear(); zaman.Clear(); basKare = temasKare = birakKare = takipKare = -1; temasVar = false; cizgiM = 9; ayakKay = kemik = 0;
            for (int i = 0; i < 24; i++) { M.Update(1 / 60f); pm.Show(M.me, M, 1 / 60f); po.Show(M.op, M, 1 / 60f); } Olc();
        }
        float Dt() { return FPS[fps] > 0 ? 1f / FPS[fps] : (float)(1 / 120.0 + rng.NextDouble() * (1 / 30.0 - 1 / 120.0)); }
        // Bir kare ileri: oyunun kendi sırası (Match, figürler, top).
        void Adim()
        {
            float dt = Dt(); var a = VuranA;
            if (ben && basKare < 0 && sure >= BASTA) { ServisPlan.KISA_FH = tur == 3; float dy = tur == 1 ? -45 : tur == 2 ? -200 : -60; M.SwipeServe(hedef * -dy * .95f, dy, tur == 1 ? 1.6f : tur == 2 ? 1.8f : .6f); ServisPlan.KISA_FH = false; }
            if (temasKare < 0 || sure < SONDA + zaman[temasKare]) M.Update(dt); pm.Show(M.me, M, dt); po.Show(M.op, M, dt); top.Show(M, M.s, dt, false, default(Vector2)); kare++; sure += dt; zaman.Add(sure);
            if (basKare < 0 && a.svAnim != null) basKare = kare - 1; if (birakKare < 0 && a.svAnim != null && a.svAnim.d - a.svAnim.t <= (ServisPlan.Forehand(a.svAnim.plan.tur) ? PlayerView.LAB_DUS : PlayerView.LAB_DUSK)) birakKare = kare - 1;
            if (temasKare < 0 && a.tmN != olay) temasKare = kare - 1; if (takipKare < 0 && temasKare >= 0 && sure >= zaman[temasKare] + .2f) takipKare = kare - 1; Olc();
        }
        void Olc()
        {
            var v = Vuran; olcVar = v.ServisOlc(VuranA, M, M.s != null ? mantar : null, out o); if (!olcVar) return; if (iz.Count < 512) iz.Add(o.r.StringBedCenter);
            if (temasKare == kare - 1 && !temasVar && temasKare >= 0) { oT = o; temasVar = true; }
            for (int i = 0; i < 2; i++) { Vector3 u = v.LabAyakUcu(i); if (kare == 0) ayak0[i] = u; else if (temasKare < 0) ayakKay = Mathf.Max(ayakKay, Vector3.ProjectOnPlane(u - ayak0[i], Vector3.up).magnitude); if (temasKare < 0) cizgiM = Mathf.Min(cizgiM, Cizgi(u)); }
            for (int i = 0; i < 8; i++) { int k = i / 2 * 3 + i % 2; float b = (v.LabKemik(k).position - v.LabKemik(k + 1).position).magnitude; if (kare == 0) boy0[i] = b; else kemik = Mathf.Max(kemik, Mathf.Abs(b / boy0[i] - 1)); }
        }
        static float Cizgi(Vector3 u) { float x = u.x + Court.MID, y = Court.NET - u.z, en = 9; foreach (var c in CIZGI) { float dx = Mathf.Max(c[0] - x, Mathf.Max(0, x - c[2])), dy = Mathf.Max(c[1] - y, Mathf.Max(0, y - c[3])); en = Mathf.Min(en, Mathf.Sqrt(dx * dx + dy * dy) - .05f); } return en; }
        static readonly float[][] CIZGI = Court.Cizgiler();
        // Bütün servis bir kez koşar: temas, bırakış ve takip kareleri bulunur, sonra başa döner.
        int son; void Tara() { int g = 0; while ((temasKare < 0 || sure < zaman[temasKare] + SONDA) && g++ < 900) Adim(); son = kare; int b = basKare, t = temasKare, r = birakKare, k = takipKare; float kay = ayakKay, km = kemik, cz = cizgiM; var ot = oT; bool tv = temasVar; Bastan(); basKare = b; temasKare = -1; sT = t; sR = r; sK = k; sB = b; sKay = kay; sKm = km; sCz = cz; sO = ot; sVar = tv; basKare = -1; }
        int sT, sR, sK, sB; float sKay, sKm, sCz; ServisOlcumu sO; bool sVar;   // taramanın sonucu (servisin bütünü)
        void Git(int k) { k = Mathf.Clamp(k, 0, son); if (k < kare) Bastan(); while (kare < k) Adim(); }

        void Update()
        {
            if (!hazir) return;
            if (Input.GetKeyDown(KeyCode.Space)) oynar = !oynar; if (Input.GetKeyDown(KeyCode.RightArrow)) { oynar = false; Git(kare + 1); } if (Input.GetKeyDown(KeyCode.LeftArrow)) { oynar = false; Git(kare - 1); }
            if (oynar) { biriken += Time.unscaledDeltaTime * HIZ[hiz]; while (biriken > 0 && kare < son) { float s0 = sure; Adim(); biriken -= sure - s0; } if (kare >= son) { if (dongu) Git(0); else oynar = false; } }
            Kamera();
        }
        void Kamera()
        {
            var v = Vuran; float yon = ben ? 0 : 180; Vector3 g = v.LabKemik(12).position + Vector3.up * .15f, on = Quaternion.Euler(0, yon, 0) * Vector3.forward, sag = Quaternion.Euler(0, yon, 0) * Vector3.right * (solak ? -1 : 1), yer, bak = g; bak.y = .85f; g.y = .85f;
            switch (kam)
            {
                case 0: yer = g + on * 3.2f + Vector3.up * .35f; break;
                case 1: yer = g + sag * 3.4f + Vector3.up * .35f; break;
                case 2: yer = g - on * 3.4f + Vector3.up * .5f; break;
                case 3: yer = g + Vector3.up * 4f - on * .02f; break;
                case 4: yer = g + (on * -1.9f + sag * 2.1f) + Vector3.up * 2f; break;
                case 5: bak = olcVar ? o.r.GripCenter : g; yer = bak + on * .55f - sag * .35f + Vector3.up * .25f; break;
                case 6: bak = (v.LabAyakUcu(0) + v.LabAyakUcu(1)) * .5f + Vector3.up * .08f; yer = bak + sag * 1.1f + on * .7f + Vector3.up * .45f; break;
                case 7: bak = sVar ? sO.temasYeri : g; yer = bak + on * .55f + sag * .6f + Vector3.up * .25f; break;
                case 8: bak = sVar ? sO.temasYeri + Vector3.up * .15f : g; yer = bak - sag * 1.1f + on * .4f + Vector3.up * .15f; break;
                default: yer = new Vector3(8.6f, 5.2f, 0); bak = new Vector3(0, .6f, 0); break;
            }
            cam.transform.position = yer; cam.transform.rotation = Quaternion.LookRotation(bak - yer, kam == 3 ? on : Vector3.up);
        }

        // ---- Panel ----
        void OnGUI()
        {
            float k = Mathf.Max(1, Screen.height / 900f); GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k, H = Screen.height / k;
            GUILayout.BeginArea(new Rect(8, 8, 250, H - 100), GUI.skin.box); kay = GUILayout.BeginScrollView(kay);
            GUILayout.Label("Service Laboratory"); bool deg = false; GUI.changed = false;
            Sec("Character", Ayar.MODEL_AD, ref model); Sec("Racket", RaketSekil.SIRA, ref raket); Sec("Serve", TUR_AD, ref tur); if (tur == 3) ben = true;
            solak = GUILayout.Toggle(solak, " Left-handed"); ben = !GUILayout.Toggle(!ben, " AI opponent serves"); sagKutu = GUILayout.Toggle(sagKutu, " Right service court (even score)"); azalt = GUILayout.Toggle(azalt, " Reduced motion");
            GUILayout.Label("Target: " + (ben ? hedef.ToString("+0.00;-0.00;0") + " (-1 left line, +1 right line)" : "chosen by AI")); hedef = Mathf.Round(GUILayout.HorizontalSlider(hedef, -1, 1) * 20) / 20;
            GUILayout.Label("Frame rate: " + (FPS[fps] > 0 ? FPS[fps].ToString() : "variable 30-120")); fps = Mathf.RoundToInt(GUILayout.HorizontalSlider(fps, 0, FPS.Length - 1)); deg = GUI.changed; GUI.changed = false;
            GUILayout.Label("Camera"); kam = GUILayout.SelectionGrid(kam, KAM, 2); GUILayout.Label("Draw"); for (int i = 0; i < CIZ.Length; i++) ciz[i] = GUILayout.Toggle(ciz[i], " " + CIZ[i]);
            GUILayout.EndScrollView(); GUILayout.EndArea(); if (deg) { oynar = false; Yenile(); }
            if (hata != null) { GUI.Label(new Rect(270, 20, 500, 30), hata); return; } if (!hazir) return;
            GUILayout.BeginArea(new Rect(W - 300, 8, 292, H - 100), GUI.skin.box); Sayilar(); GUILayout.EndArea();
            GUILayout.BeginArea(new Rect(8, H - 88, W - 16, 80), GUI.skin.box); GUILayout.BeginHorizontal();
            if (GUILayout.Button(oynar ? "Pause" : "Play", GUILayout.Width(60))) { if (!oynar && kare >= son) Git(0); oynar = !oynar; } if (GUILayout.Button("<", GUILayout.Width(28))) { oynar = false; Git(kare - 1); } if (GUILayout.Button(">", GUILayout.Width(28))) { oynar = false; Git(kare + 1); }
            for (int i = 0; i < HIZ.Length; i++) if (GUILayout.Toggle(hiz == i, HIZ[i] + "x", GUI.skin.button, GUILayout.Width(48))) hiz = i; dongu = GUILayout.Toggle(dongu, " Loop", GUILayout.Width(60));
            if (GUILayout.Button("Start")) { oynar = false; Git(sB); } if (GUILayout.Button("Release")) { oynar = false; Git(sR + 1); } if (GUILayout.Button("Impact")) { oynar = false; Git(sT + 1); } if (GUILayout.Button("Follow-through")) { oynar = false; Git(sK + 1); }
            GUILayout.EndHorizontal(); GUILayout.Label(string.Format("Frame {0}/{1}   {2:0.000} s   {3}", kare, son, sure, Evre())); int y = Mathf.RoundToInt(GUILayout.HorizontalSlider(kare, 0, son)); if (y != kare) { oynar = false; Git(y); }
            GUILayout.EndArea();
        }
        string Evre()
        {
            if (kare <= sB) return "ready stance"; if (kare <= sR) return "backswing, shuttle held"; if (kare <= sT) return "forward swing, shuttle in free fall"; if (kare == sT + 1) return "IMPACT"; if (kare <= sK) return "follow-through"; return "recovery";
        }
        static void Sec(string ad, string[] l, ref int i) { GUILayout.BeginHorizontal(); GUILayout.Label(ad, GUILayout.Width(66)); if (GUILayout.Button("<", GUILayout.Width(22))) i = (i + l.Length - 1) % l.Length; GUILayout.Label(l[Mathf.Clamp(i, 0, l.Length - 1)]); if (GUILayout.Button(">", GUILayout.Width(22))) i = (i + 1) % l.Length; GUILayout.EndHorizontal(); }
        static readonly Color YESIL = new Color(.35f, .95f, .45f), SARI = new Color(1, .85f, .25f), KIRMIZI = new Color(1, .35f, .3f), CAM = new Color(.25f, .95f, 1), TURUNCU = new Color(1, .6f, .15f);
        static Color Renk(float v, float iyi, float kotu) { return v <= iyi ? YESIL : v <= kotu ? SARI : KIRMIZI; }
        void Satir(string ad, string deger, Color c) { GUILayout.BeginHorizontal(); GUILayout.Label(ad, GUILayout.Width(168)); var e = GUI.color; GUI.color = c; GUILayout.Label(deger); GUI.color = e; GUILayout.EndHorizontal(); }
        void Sayilar()
        {
            GUILayout.Label("This frame"); if (!olcVar) { GUILayout.Label("racket mesh not found"); return; } var w = Color.white;
            Satir("Face error to launch", o.yuz.ToString("0.0") + "°", kare == sT + 1 ? Renk(o.yuz, 5, 10) : w); Satir("Wrist flexion / radial", o.bilekBuk.ToString("0") + "° / " + o.bilekYan.ToString("0") + "°", w); Satir("Wrist limit correction", o.bilekDuzelt.ToString("0") + "°", Renk(o.bilekDuzelt, 5, 20));
            Satir("Forearm rotation", o.onKol.ToString("0") + "°", w); Satir("Elbow / shoulder", o.dirsek.ToString("0") + "° / " + o.omuz.ToString("0") + "°", w); Satir("Knees left / right", o.dizSol.ToString("0") + "° / " + o.dizSag.ToString("0") + "°", w); Satir("Chest / pelvis yaw", o.govde.ToString("0") + "° / " + o.legen.ToString("0") + "°", w);
            Satir("Racket to floor", (o.kafaYer * 100).ToString("0") + " cm", o.kafaYer > .02f ? YESIL : KIRMIZI); Satir("Racket to body axis", (o.kafaGovde * 100).ToString("0") + " cm", o.kafaGovde > .14f ? YESIL : SARI);
            GUILayout.Space(6); GUILayout.Label("Impact"); if (!sVar) return; var t = sO;
            Satir("Face error", t.yuz.ToString("0.0") + "°", Renk(t.yuz, 5, 10)); Satir("Shaft to string normal", t.saftDik.ToString("0.0") + "°", Renk(Mathf.Abs(t.saftDik - 90), 1, 3)); Satir("Cork to string gap", t.mantarTel.ToString("0.0") + " mm", Renk(Mathf.Abs(t.mantarTel), 5, 15)); Satir("Cork from bed center", t.mantarOrta.ToString("0.0") + " mm", Renk(t.mantarOrta, 5, 40));
            Satir("Shuttle top (real size)", t.topUstGercek.ToString("0.000") + " m", Renk(t.topUstGercek, 1.15f, 1.15f)); Satir("Shuttle top (as drawn)", t.topUst.ToString("0.000") + " m", Renk(t.topUst, 1.15f, 1.15f)); Satir("Elbow", t.dirsek.ToString("0") + "°", w); Satir("Wrist flexion / radial", t.bilekBuk.ToString("0") + "° / " + t.bilekYan.ToString("0") + "°", w);
            GUILayout.Space(6); GUILayout.Label("Whole serve"); Satir("Planted foot slide", (sKay * 1000).ToString("0.0") + " mm", Renk(sKay * 1000, 5, 20)); Satir("Nearest court line", (sCz * 100).ToString("0") + " cm", sCz > 0 ? YESIL : KIRMIZI); Satir("Bone length change", (sKm * 100).ToString("0.00") + " %", Renk(sKm, .001f, .01f));
            Satir("Contact events", (M.me.tmN + M.op.tmN).ToString(), w); Satir("Time to impact", (sT >= 0 && sB >= 0 ? Sure(sT) - Sure(sB) : 0).ToString("0.000") + " s", w);
        }
        float Sure(int k) { return FPS[fps] > 0 ? k / (float)FPS[fps] : 0; }

        // ---- Çizimler ----
        void Cz(Vector3 a, Vector3 b, Color c) { GL.Color(c); GL.Vertex(a); GL.Vertex(b); }
        void Nokta(Vector3 p, float r, Color c) { Cz(p - Vector3.right * r, p + Vector3.right * r, c); Cz(p - Vector3.up * r, p + Vector3.up * r, c); Cz(p - Vector3.forward * r, p + Vector3.forward * r, c); }
        void Halka(Vector3 m, float r, Color c) { for (int i = 0; i < 24; i++) { float a = i * Mathf.PI / 12, b = (i + 1) * Mathf.PI / 12; Cz(m + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * r, m + new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)) * r, c); } }
        void OnRenderObject()
        {
            if (!hazir || !olcVar || Camera.current != cam) return; if (cizM == null) { cizM = new Material(Shader.Find("Hidden/Internal-Colored")); cizM.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always); cizM.SetInt("_ZWrite", 0); }
            cizM.SetPass(0); GL.PushMatrix(); GL.MultMatrix(Matrix4x4.identity); GL.Begin(GL.LINES); var v = Vuran; var r = o.r; Color yz = kare == sT + 1 ? Renk(o.yuz, 5, 10) : TURUNCU;
            if (ciz[0]) { for (int i = 0; i < 4; i++) { Cz(v.LabKemik(i * 3).position, v.LabKemik(i * 3 + 1).position, Color.white); Cz(v.LabKemik(i * 3 + 1).position, v.LabKemik(i * 3 + 2).position, Color.white); } Cz(v.LabKemik(12).position, v.LabKemik(13).position, Color.white); Cz(v.LabKemik(13).position, v.LabKemik(14).position, Color.white); Cz(v.LabKemik(0).position, v.LabKemik(3).position, Color.white); Cz(v.LabKemik(6).position, v.LabKemik(9).position, Color.white); }
            if (ciz[1]) for (int i = 0; i < 15; i++) { var t = v.LabKemik(i); Cz(t.position, t.position + t.right * .07f, Color.red); Cz(t.position, t.position + t.up * .07f, Color.green); Cz(t.position, t.position + t.forward * .07f, Color.blue); }
            if (ciz[2]) { Nokta(o.temasYeri - o.cikis * .0492f, .05f, SARI); Nokta(v.LabKemik(solak ? 2 : 5).position, .04f, SARI); }
            if (ciz[3]) for (int i = 0; i < 2; i++) { int k = i * 3; Vector3 d = v.LabKemik(k + 1).position; Cz(d, d + v.LabKutup(i == 0 == solak) * .2f, SARI); }
            if (ciz[4]) { Cz(r.GripBottom, r.GripTop, YESIL); Cz(r.ShaftStart, r.ShaftEnd, TURUNCU); Cz(r.RacketHeadLeft, r.RacketHeadRight, TURUNCU); Cz(r.ShaftEnd, r.RacketHeadTop, TURUNCU); }
            if (ciz[5]) Cz(r.StringBedCenter, r.StringBedCenter + r.StringBedNormal * .45f, yz); if (ciz[6]) Nokta(r.StringBedCenter, .03f, yz);
            if (ciz[7]) Nokta(o.mantar, .04f, CAM); if (ciz[8]) Cz(o.temasYeri, o.temasYeri + o.cikis * .6f, CAM);
            if (ciz[9]) for (int i = 1; i < iz.Count; i++) Cz(iz[i - 1], iz[i], i - 1 <= sT ? TURUNCU : SARI);
            if (ciz[10]) for (int i = 0; i < 2; i++) { Vector3 u = v.LabAyakUcu(i); Halka(u + Vector3.up * .005f, .07f, Cizgi(u) > 0 ? YESIL : KIRMIZI); }
            if (ciz[11]) { Nokta(o.agirlik, .05f, Color.magenta); Vector3 y = o.agirlik; y.y = .005f; Cz(o.agirlik, y, Color.magenta); Halka(y, .04f, Color.magenta); }
            if (ciz[12]) { Vector3 m = new Vector3(o.temasYeri.x, 1.15f, o.temasYeri.z); Color c = Renk(sVar ? sO.topUst : 0, 1.15f, 1.15f); Halka(m, .35f, c); Cz(m - Vector3.up * 1.15f, m, c); }
            if (ciz[13] && M.s != null) { var a = M.s; float d = Court.NET - a.y; if (Mathf.Abs(a.vy) > .1f && d / a.vy > 0) { float tt = d / a.vy; var s = a.Clone(); float x = s.x, y = s.y, z = s.z, p = s.vx, q = s.vy, w = s.vz; for (int i = 0; i < 480 && (y - Court.NET) * (a.y - Court.NET) > 0; i++) Shuttle.Step(ref x, ref y, ref z, ref p, ref q, ref w, s.kd, Shuttle.DT); Vector3 f = Kit.W(x, Court.NET, Court.NetLimit(x)); Cz(f, Kit.W(x, Court.NET, z), z > f.y ? YESIL : KIRMIZI); } }
            if (ciz[14]) { var b = M.serveBox; Vector3 a0 = Kit.W(b.x0, b.y0, .01f), a1 = Kit.W(b.x1, b.y0, .01f), a2 = Kit.W(b.x1, b.y1, .01f), a3 = Kit.W(b.x0, b.y1, .01f); Cz(a0, a1, CAM); Cz(a1, a2, CAM); Cz(a2, a3, CAM); Cz(a3, a0, CAM); }
            GL.End(); GL.PopMatrix();
        }
    }
}
#endif
