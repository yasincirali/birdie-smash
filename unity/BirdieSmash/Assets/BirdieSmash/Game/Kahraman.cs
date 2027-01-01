// Menü kahramanı (2026-12-22, Konsept 03 menü revizyonu, paralel parça; yasin 22 Ara 00:54: "menülerde oyuncunun kendi seçtiği
// karakter görünsün, maskot da olsa, ve havalı dursun"). Oyna/Profil/sonuç/Şampiyon Yolu bantları için ortak 3B kahraman çizimi:
// oyuncunun KENDİ karakteri (Oyuncak 3B ve dört beden tipi, Tüycük, hamamböcekleri, kedi, tavşan, panda, robot; Sprint gelince o da,
// çünkü yalnız PlayerView.Build'i çağırır) saydam zeminli bir dokuya BİR KEZ çizilir. Pozlar yalnız oyunun kendi kliplerinden ve
// katmanlarından gelir (yeni kemik açısı yok; yasin 21 Ara: eklemler ve bilek insan anatomisinin dışına çıkmaz, sağ elle gerçek
// badminton; PlayerView'in koruma katmanları, Sprint'le gelen bilek sınırı dahil, Show* içinde zaten çalışır):
//   Smac   : sıçrayarak smaçın temas anı (raket başın üstünde, kol uzanmış), Dolap'ta seçili smaç hareketiyle. Bu pozda baş tüye
//            bakar (klip), yüz yukarı döner: alttan bakan kamerada (r487/r490) yalnız çene ya da maskotların başının arkası görünüyordu.
//            r494 denemesinde (u .30/.40/.46 × yön 20/40 × kamera ±) yüzü en iyi gösteren: u .46, yön 40°, kamera 8° üstten.
//   Sevinc : Dolap'ta seçili maç sonu sevincinin zirvesi (PlayerView.ShowSevinc, kazanma ekranı)
//   Kayip  : "nefes": eller dizde soluklanma (oyunun kendi kayıp/dinlenme tepkisi, Afiş ve maçta zaten oynuyor)
//   Rakip  : rakibin kendi görünüşü, afiş duruşu (raket omuzda), oyuncuya dönük
// Görünüş: alçak üç çeyrek kamera (aşağıdan hafif yukarı; smaçta hafif üstten), karakter kareyi doldurur, önden-solda sıcak anahtar ışık. Kenar ışığı:
// ince limon (#C9EE4B, sol ve üst kenar) ve mavi (#7DBEFF, sağ kenar) şerit, çizilen karenin kendi siluetinden: kenara 1–3 piksel
// içerideki pikseller renge karışır. Noktasal arka ışık r478/r487'de hiç görünmedi (Standard'da sırt ışığı silüete düşmüyor), bu
// yüzden 2B. Işıma/bulanıklık/parlama patlaması YOK (yasin 19 Ara: efekt ayak işini ve vuruşu örtmez): şerit keskin, figürün içinde
// kalır, dışarı taşmaz; ince parçalar (raket teli, sap, anten) boyanmaz (karşı yanı da boşsa kenar sayılmaz).
// Kadraj: önce ağ sınırlarından kaba kadraj, sonra çizilen karenin kendisinden ince ayar (kulak, anten, raket kesilmez).
// Bütçe (Portre ile aynı kural): anahtar (poz + model + görünüş + seçili hareket) değişmedikçe aynı doku döner, her karede çizim yok.
// 540×720 RGBA ≈ 1,5 MB her biri (CPU kopyası atılır), en çok 6 (≈ 9 MB); güncel "ben" anahtarları (üç poz) atılmaz. Hazir* çizmez
// (dokunuş karesine FBX kurulumu düşmesin), Isit() menü durgunken çağrılır ve çağrı başına en çok bir poz çizer.
// Doku Texture2D: RT gibi arka plana geçişte içeriği kaybolmaz. Renk önçarpımsız (UI Toolkit düz alfa karıştırır, kenarda koyu hale yok).
// Hareketi azalt: kare durağan bir resimdir, hareket yok; sıçrama/sevinç pozu tam çizilsin diye çizim süresince Ayar.reduce kapalı
// tutulur ve hemen geri konur (maç ve Dolap önizlemesi kuralı değişmez).
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class Kahraman
    {
        public enum Poz { Smac, Sevinc, Kayip }
        public const int EN = 540, BOY = 720;
        public static readonly Color KENAR_LIMON = new Color(0xC9 / 255f, 0xEE / 255f, 0x4B / 255f), KENAR_MAVI = new Color(0x7D / 255f, 0xBE / 255f, 1f);
        static readonly Vector3 YER = new Vector3(700, 0, 0);   // Portre +600, Vitrin +500, Afiş −500
        const int SINIR = 6;
        const float FOV = 26, BAKIS = 7, PAY = .045f;   // dikey görüş, aşağıdan yukarı bakış (°), kenar payı (kare oranı)
        // 2026-12-22 (yasin ekranı, Şampiyon yolu: "bilek fazla kırık"): .46 temastan hemen önceydi, raket başın arkasında, bilek kanca
        // gibi geriye bükük. Tarama r566 (u .40–.66, dört smaç, iki model): .50 temas anı, kol yukarı uzanmış, bilek düz; yüz yine görünür.
        const float SMAC_U = .50f, SMAC_YON = 40, SMAC_BAKIS = -8;   // temas anı (.47), üç çeyrek yön, kamera hafif üstten (yüz görünsün)
        // 2026-12-22 (koordinatör, Yasin'in Şampiyon yolu ekranı): temasta baş tüye bakarken fazla geriye yatıyor, kapak sahnesinde yüz
        // görünmüyor, kedide yalnız çene. Klibe dokunulmaz; yalnız menü kahramanında başın dikeyden sapması BAS_SINIR'a indirilir, fazlası
        // yarı yarıya boyun ve baştan geri alınır (yüz hâlâ yukarı, topa bakar; önden okunur).
        const float BAS_SINIR = 28;
        public static float TestBasSinir = -1;
        const float SMAC_BAS = .35f;    // PlayerView.ShowSmac döngü başı (hazırlık)
        const string KAYIP = "nefes";
        const int KENAR = 3;            // kenar şeridi (piksel, 540 genişlikte)
        // 2026-12-22 (yasin ekranı, Şampiyon yolu bandı): limon/mavi şerit telefonda figürün çevresinde kesik payı gibi açık yeşil bir
        // kenar olarak okunuyordu (kesilmiş çıkartma). Kapalı: figür arka plana kendi ışığıyla oturur. Kod durur, açmak tek satır.
        public static bool KENAR_SERIT = false;
        static Transform kok; static Camera kam; static Light anahtar;
        static readonly Dictionary<string, Texture2D> on = new Dictionary<string, Texture2D>();
        static readonly List<string> sira = new List<string>();
        static readonly string[] benSon = new string[3];

        // ---- oyuncunun kendi karakteri ----
        public static Texture Benim(Poz p) { string a = BenAnahtar(p); Texture2D t; if (Var(a, out t)) return t; return Ekle(a, Ciz(PlayerView.Benim(), true, p, PozId(p), false)); }
        public static Texture BenimHazir(Poz p) { Texture2D t; return Var(BenAnahtar(p), out t) ? t : null; }
        // Menü durgunken çağrılır (ör. schedule.Every(300)): eksik ilk pozu çizer, çizdiyse true. Sıra: Smac (Oyna/Profil), Sevinc, Kayip.
        public static bool Isit()
        {
            foreach (Poz p in new[] { Poz.Smac, Poz.Sevinc, Poz.Kayip }) { Texture2D t; if (!Var(BenAnahtar(p), out t)) { Benim(p); return true; } }
            return false;
        }

        // ---- adımlı çizim (2026-12-22 akıcılık denetimi) ----
        // Tek çağrıda FBX kurulumu + üç küçük deneme çizimi + 540×720 okuma + 389 bin piksellik kenar geçişi aynı kareye biniyordu (CI'da
        // poz başına 45–290 ms). Menü yolu artık kare başına bir adım atar: figür ve poz → kadraj → son çizim ve okuma → kenar (arka iş
        // parçacığı) → doku. Sonuç Benim() ile aynı pikseller (aynı işlevler, aynı sıra). Figür adımlar arasında kapalı durur.
        // true: bitti (t null olabilir: çizilemedi). false: sonraki kare yine çağır.
        class Is { public string a; public int evre; public float son; public PlayerView fig; public Poz p; public Kadraj k; public Texture2D t; public System.Threading.Tasks.Task kenar; }
        static Is isi;
        public static bool Adim(Poz p, out Texture t)
        {
            string a = BenAnahtar(p); Texture2D h; t = null; if (Var(a, out h)) { t = h; return true; }
            float simdi = Time.unscaledTime;
            if (isi != null && isi.a != a) { if (simdi - isi.son < 2) return false; IsBirak(); }   // başka poz çiziliyor: bitmesini bekle; yarım kalmışsa bırak
            if (isi == null) isi = new Is { a = a, p = p };
            isi.son = simdi;
            try
            {
                switch (isi.evre)
                {
                    case 0: isi.fig = FigurKur(PlayerView.Benim(), true, p, PozId(p)); break;
                    case 1: isi.fig.gameObject.SetActive(true); isi.k = KadrajBul(isi.fig.transform, Bakis(true, p)); break;
                    case 2: isi.fig.gameObject.SetActive(true); isi.t = SonCiz(isi.k); FigurSil(isi.fig); isi.fig = null; isi.t.GetRawTextureData<Color32>().CopyTo(Tampon()); isi.kenar = System.Threading.Tasks.Task.Run((System.Action)KenarTampon); break;
                    default:
                        if (!isi.kenar.IsCompleted) return false;
                        if (isi.kenar.IsFaulted) throw isi.kenar.Exception;
                        isi.t.SetPixels32(tampon); isi.t.Apply(false, true); var r = isi.t; isi = null; t = Ekle(a, r); return true;
                }
                if (isi.fig != null) isi.fig.gameObject.SetActive(false);
                isi.evre++; return false;
            }
            catch (System.Exception e) { Debug.LogWarning("Birdie Smash kahraman çizilemedi: " + e.Message); IsBirak(); return true; }
        }
        static void IsBirak()
        {
            if (isi == null) return; var i = isi; isi = null;
            if (i.kenar != null) { try { i.kenar.Wait(); } catch (System.Exception) { } }   // tampon ortak: yenisi başlamadan bitsin (birkaç ms)
            if (i.fig != null) FigurSil(i.fig); if (i.t != null) Object.Destroy(i.t);
        }
        static Color32[] tampon; static Color32[] Tampon() { return tampon ?? (tampon = new Color32[EN * BOY]); }
        static void KenarTampon() { Kenar(tampon); }

        // ---- rakip (Şampiyon Yolu, Rakip Defteri) ----
        public static Texture Rakip(Style st)
        {
            if (st == null) return null; var g = RakipGor(st); string a = RakipAnahtar(st, g); Texture2D t;
            if (Var(a, out t)) return t; return Ekle(a, Ciz(g, false, Poz.Smac, RakipAks(st), false));
        }
        public static Texture RakipHazir(Style st) { if (st == null) return null; Texture2D t; return Var(RakipAnahtar(st, RakipGor(st)), out t) ? t : null; }

        // Düşük bellek (Cokme.DusukBellek): güncel "ben" pozları ve ekranda duran rakipler dışında hepsi bırakılır.
        public static void Bosalt()
        {
            IsBirak(); tampon = null; maske = null;
            for (int i = sira.Count - 1; i >= 0; i--) { var e = sira[i]; if (Atilmaz(e)) continue; Birak(e); sira.RemoveAt(i); }
        }

        // Ekran turu (EkranTuruKahraman): önbelleğe girmeyen, okunabilir tek çizim; çağıran yok eder.
        public static Texture2D Deneme(PlayerView.Gorunum g, Poz p, string id = null) { return Ciz(g, true, p, id ?? PozId(p), true); }
        public static Texture2D DenemeRakip(Style st) { return st == null ? null : Ciz(RakipGor(st), false, Poz.Smac, RakipAks(st), true); }
        // Ekran turu raporu: son çizimin kadrajı ve ince ayar turları.
        public static string SonKadraj = "-";
        // Ekran turu: smaç anı ve figür yönü denemesi (−1 / NaN = varsayılan).
        public static float TestSmacU = -1, TestYon = float.NaN, TestBakis = float.NaN;

        // ---- seçimler ----
        static string Secim(string kat) { string v; return Ayar.KOZ.TryGetValue(kat, out v) && v != null ? v : Kozmetik.Varsayilan(kat); }
        static string PozId(Poz p) { return p == Poz.Smac ? Secim(Kozmetik.SMAC) : p == Poz.Sevinc ? Secim(Kozmetik.MAC_SONU) : KAYIP; }
        static string BenAnahtar(Poz p) { string a = "kh|" + (int)p + "|" + PozId(p) + "|" + Ayar.model + PlayerView.Benim().Anahtar(); benSon[(int)p] = a; return a; }
        static PlayerView.Gorunum RakipGor(Style st) { return PlayerView.RakipMenu(st); }
        static string RakipAnahtar(Style st, PlayerView.Gorunum g) { return "khr|" + PlayerView.ModelAd(g) + st.id + st.isim + st.ad + g.Anahtar(); }
        // Rakip raket omuzda (Afiş'in Smaşçı hareketi). r478: "kavus" (Duvar) kollar kavuşukken raketin kafası yüzün önüne geliyordu;
        // kahraman karesinde yüz görünmeli, bütün rakipler omuz duruşunda.
        static string RakipAks(Style st) { return "omuz"; }
        // Sevincin çizilecek anı: zafer sıçrayışın tepesinde, zıpla dönüşün sonunda (sırt kameraya dönmesin), danslar zirvede,
        // ötekiler kollar kalkınca biraz sonra (en çok döngünün sonundan .3 sn önce).
        static float SevincAn(string id)
        {
            if (id == "zafer") return .42f;
            if (id == "zipla") return .56f;
            if (PlayerView.Dans(id)) return PlayerView.SevincZirve(id);
            return Mathf.Min(PlayerView.SevincZirve(id) + .15f, PlayerView.SevincSure(id) - .3f);
        }

        static bool Var(string a, out Texture2D t) { return on.TryGetValue(a, out t) && t != null; }
        static void Birak(string a) { Texture2D o; if (on.TryGetValue(a, out o) && o != null) Object.Destroy(o); on.Remove(a); }
        static Texture Ekle(string a, Texture2D t)
        {
            Birak(a); if (t == null) return null;
            on[a] = t; sira.Remove(a); sira.Add(a); Buda();
            return t;
        }
        static void Buda()
        {
            while (sira.Count > SINIR)
            {
                int ei = -1; for (int i = 0; i < sira.Count - 1; i++) if (!Atilmaz(sira[i])) { ei = i; break; }   // son eklenen atılmaz: çağıran onu birazdan gösterecek
                if (ei < 0) break; Birak(sira[ei]); sira.RemoveAt(ei);
            }
        }
        // Ekranda duran rakip resmi atılmaz (2027-01-01): Rakip Defteri'nde dördüncü rakip açılınca önbellek doluyor, sayfada duran ilk resimler yok
        // ediliyor ve yerlerinde beyaz kutu kalıyordu. Sayfa resmi RakipTut ile tutar, kapanınca RakipSal ile bırakır ve önbellek yine SINIR'a iner (sayfa açıkken en çok 9).
        static readonly Dictionary<string, int> tutulan = new Dictionary<string, int>();
        static bool Atilmaz(string a) { return System.Array.IndexOf(benSon, a) >= 0 || tutulan.ContainsKey(a); }
        public static string RakipTut(Style st) { if (st == null) return null; string a = RakipAnahtar(st, RakipGor(st)); int n; tutulan.TryGetValue(a, out n); tutulan[a] = n + 1; return a; }
        public static void RakipSal(string a) { int n; if (a == null || !tutulan.TryGetValue(a, out n)) return; if (n > 1) tutulan[a] = n - 1; else { tutulan.Remove(a); Buda(); } }

        static void Kur()
        {
            if (kok != null) return;
            var g = new GameObject("kahraman"); Object.DontDestroyOnLoad(g); kok = g.transform;
            var cg = new GameObject("kahraman_kamera"); cg.transform.SetParent(kok, false); kam = cg.AddComponent<Camera>();
            kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = new Color(0, 0, 0, 0); kam.fieldOfView = FOV;
            kam.nearClipPlane = .05f; kam.farClipPlane = 30; kam.enabled = false; kam.allowHDR = false; kam.allowMSAA = true;
            var lg = new GameObject("kahraman_anahtar"); lg.transform.SetParent(kok, false); anahtar = lg.AddComponent<Light>();
            anahtar.type = LightType.Point; anahtar.color = new Color(1f, .93f, .84f); anahtar.intensity = 2.1f; anahtar.shadows = LightShadows.None;
            anahtar.renderMode = LightRenderMode.ForcePixel; anahtar.enabled = false;
        }

        static void BasSinirla(Transform bas, Vector3 yerelUst, float sinir)
        {
            if (bas == null || yerelUst.sqrMagnitude < .5f || sinir >= 180) return;
            Vector3 ust = bas.rotation * yerelUst; float a = Vector3.Angle(ust, Vector3.up); if (a <= sinir) return;
            Vector3 eksen = Vector3.Cross(ust, Vector3.up); if (eksen.sqrMagnitude < 1e-6f) return; eksen.Normalize();
            float fazla = a - sinir; var boyun = bas.parent;
            if (boyun != null) boyun.rotation = Quaternion.AngleAxis(fazla * .5f, eksen) * boyun.rotation;   // yarısı boyundan
            ust = bas.rotation * yerelUst; a = Vector3.Angle(ust, Vector3.up); if (a <= sinir) return;
            eksen = Vector3.Cross(ust, Vector3.up); if (eksen.sqrMagnitude < 1e-6f) return;
            bas.rotation = Quaternion.AngleAxis(a - sinir, eksen.normalized) * bas.rotation;   // kalanı baştan
        }

        static Texture2D Ciz(PlayerView.Gorunum g, bool ben, Poz p, string id, bool okunur)
        {
            if (g == null) return null;
            IsBirak(); PlayerView fig = null;   // yarım adımlı iş varsa kenar tamponu (maske) ortak
            try
            {
                fig = FigurKur(g, ben, p, id); var t = SonCiz(KadrajBul(fig.transform, Bakis(ben, p)));
                var px = t.GetPixels32(); Kenar(px); t.SetPixels32(px); t.Apply(false, !okunur); return t;
            }
            catch (System.Exception e) { Debug.LogWarning("Birdie Smash kahraman çizilemedi: " + e.Message); return null; }
            finally { if (fig != null) FigurSil(fig); }
        }
        static float Bakis(bool ben, Poz p) { return ben && p == Poz.Smac ? SMAC_BAKIS : BAKIS; }
        static void FigurSil(PlayerView fig) { fig.gameObject.SetActive(false); fig.Sil(); }
        static PlayerView FigurKur(PlayerView.Gorunum g, bool ben, Poz p, string id)
        {
            Kur(); bool r0 = Ayar.reduce; PlayerView fig = null;
            try
            {
                Ayar.reduce = false;
                fig = PlayerView.Build(kok, PlayerView.ModelAd(g), ben, g.forma, false, g);
                // üç çeyrek, kameraya dönük (yön 0 = kameraya); rakip ters yana; smaçta yan duruş
                float yon = !float.IsNaN(TestYon) ? TestYon : !ben ? -26 : p == Poz.Smac ? SMAC_YON * (g.solak ? -1 : 1) : 26;   // smaçta raketli kol öndedir (solakta ayna)
                if (!ben) { fig.ShowPoz(YER, yon, "idle", .25f); fig.AfisPoz(id, .8f, 1); }
                else if (p == Poz.Smac)
                {
                    var bk = fig.BasKemik; Vector3 basUst = bk != null ? Quaternion.Inverse(bk.rotation) * Vector3.up : Vector3.zero;   // kurulum duruşunda başın "yukarı"sı (dik)
                    fig.ShowSmac(YER, yon, id, SMAC_BAS + (TestSmacU >= 0 ? TestSmacU : SMAC_U) / Match.JUMP_HIZ);
                    BasSinirla(bk, basUst, TestBasSinir >= 0 ? TestBasSinir : BAS_SINIR);
                }
                else fig.ShowSevinc(YER, yon, id, p == Poz.Kayip ? .6f : SevincAn(id));
                foreach (var r in fig.GetComponentsInChildren<Renderer>(true))
                    if (r.gameObject.name == "golge" || r.gameObject.name == "takim_disk" || r is TrailRenderer || r is ParticleSystemRenderer) r.enabled = false;
                return fig;
            }
            catch { if (fig != null) FigurSil(fig); throw; }
            finally { Ayar.reduce = r0; }
        }

        // Kaba kadraj: figürün yanındaki (YER'den 2,5 m) ağların sınır kutularının köşeleri kamera uzayına alınır, uzaklık hepsi
        // payla sığacak kadar, açısal merkez kareye oturur. Sınır kutusu bol olabilir (r478/r487: deri ağı sınırı ve pişirilmiş köşeler
        // ölçekli kemik zinciriyle şaşıyordu), doğru kadrajı ince ayar çizilen kareden bulur.
        static readonly List<Vector3> kose = new List<Vector3>(256);
        struct Kadraj { public Vector3 T; public Quaternion R; public float d, h; }
        static Kadraj KadrajBul(Transform fig, float bakis)
        {
            kose.Clear();
            foreach (var r in fig.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy || !(r is MeshRenderer || r is SkinnedMeshRenderer)) continue;
                var c = r.bounds.center; if (Mathf.Abs(c.x - YER.x) > 2.5f || Mathf.Abs(c.z - YER.z) > 2.5f || r.bounds.size.y > 4) continue;
                Kutu(r.bounds);
            }
            if (kose.Count == 0) Kutu(new Bounds(YER + Vector3.up * .9f, new Vector3(.8f, 1.8f, .5f)));
            float bk = (float.IsNaN(TestBakis) ? bakis : TestBakis) * Mathf.Deg2Rad;
            var R = Quaternion.LookRotation(new Vector3(0, Mathf.Sin(bk), -Mathf.Cos(bk)));   // kamera +z'de, figüre ve hafif yukarı bakar
            var Ri = Quaternion.Inverse(R); Vector3 mn = kose[0], mx = kose[0]; foreach (var v in kose) { mn = Vector3.Min(mn, v); mx = Vector3.Max(mx, v); }
            Vector3 T = (mn + mx) * .5f; float oran = EN / (float)BOY;
            float tv = Mathf.Tan(FOV * .5f * Mathf.Deg2Rad) * (1 - 2 * PAY), th = tv * oran, d = 3;
            for (int tur = 0; tur < 3; tur++)
            {
                d = 0; foreach (var w in kose) { var l = Ri * (w - T); d = Mathf.Max(d, Mathf.Abs(l.y) / tv - l.z, Mathf.Abs(l.x) / th - l.z); }
                float ya = float.MaxValue, yu = float.MinValue, xa = float.MaxValue, xu = float.MinValue;
                foreach (var w in kose) { var l = Ri * (w - T); float z = l.z + d; if (z < .05f) continue; float y = l.y / z, x = l.x / z; ya = Mathf.Min(ya, y); yu = Mathf.Max(yu, y); xa = Mathf.Min(xa, x); xu = Mathf.Max(xu, x); }
                if (ya > yu) break;
                T += R * new Vector3((xa + xu) * .5f * d, (ya + yu) * .5f * d, 0);
            }
            kam.fieldOfView = FOV; kam.aspect = oran;
            int duzelt; try { duzelt = Incelt(R, ref T, ref d, tv, th); } finally { kam.ResetAspect(); }
            SonKadraj = "uzaklık " + d.ToString("F2") + " · ince ayar " + duzelt + " " + IncelTani;
            return new Kadraj { T = T, R = R, d = d, h = Mathf.Max(mx.y - mn.y, .6f) };
        }
        // Son çizim: kadraj bulunmuş figür 540×720'ye çizilir ve okunur (kenar geçişi ve Apply çağırana kalır).
        static Texture2D SonCiz(Kadraj k)
        {
            Vector3 T = k.T; var R = k.R; float d = k.d;
            kam.fieldOfView = FOV; kam.aspect = EN / (float)BOY;
            kam.transform.SetPositionAndRotation(T - R * Vector3.forward * d, R);
            // anahtar ışık önden-solda, yukarıda (Portre/Afiş yönü); menzil figürün boyuna göre
            Vector3 ileri = R * Vector3.forward, sag = R * Vector3.right; float h = k.h;
            anahtar.transform.position = T - ileri * (1.1f * h) - sag * (.7f * h) + Vector3.up * (.55f * h); anahtar.range = 2.6f * h + 1;
            // Gözbebeği ile göz akı arasında birkaç mm var. 16 bit derinlik ve 0,05 yakın düzlemle ~5,5 m uzaklıkta
            // çözünürlük ~9 mm kalıyordu: iris göz akıyla çakışıp çizgili beyaz görünüyordu. 24 bit + figüre yakın düzlem.
            var gec = RenderTexture.GetTemporary(EN, BOY, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 4);
            var duz = RenderTexture.GetTemporary(EN, BOY, 0, RenderTextureFormat.ARGB32); var prev = RenderTexture.active;
            float yakin0 = kam.nearClipPlane, uzak0 = kam.farClipPlane; kam.nearClipPlane = Mathf.Max(.05f, d * .35f); kam.farClipPlane = d * 2 + 2;
            anahtar.enabled = true;
            try
            {
                kam.targetTexture = gec; kam.Render(); kam.targetTexture = null; Graphics.Blit(gec, duz);
                var t = new Texture2D(EN, BOY, TextureFormat.RGBA32, false) { name = "kahraman", wrapMode = TextureWrapMode.Clamp };
                RenderTexture.active = duz; t.ReadPixels(new Rect(0, 0, EN, BOY), 0, 0, false); RenderTexture.active = prev;
                return t;
            }
            finally { kam.targetTexture = null; kam.ResetAspect(); kam.nearClipPlane = yakin0; kam.farClipPlane = uzak0; anahtar.enabled = false; RenderTexture.active = prev; RenderTexture.ReleaseTemporary(gec); RenderTexture.ReleaseTemporary(duz); }
        }

        // Önçarpımlı → düz alfa, sonra kenar şeridi. Bir piksel limon kenardadır: kendisi opak, solunda (ya da üstünde) k ≤ KENAR
        // piksel ötede boşluk var VE karşı yanda KENAR+1 piksel boyunca figür sürüyor (ince parça değil). Güç 1 → 0 kenardan içeri.
        // Mavi aynı kural sağdan. Yalnız figürün içindeki pikseller değişir; alfa değişmez (dışarı taşma, hale yok).
        static byte[] maske;
        static void Kenar(Color32[] px)
        {
            int n = px.Length; if (maske == null || maske.Length != n) maske = new byte[n];
            for (int i = 0; i < n; i++)
            {
                var c = px[i]; maske[i] = c.a;
                if (c.a > 0 && c.a < 255) { float k = 255f / c.a; px[i] = new Color32((byte)Mathf.Min(255, c.r * k), (byte)Mathf.Min(255, c.g * k), (byte)Mathf.Min(255, c.b * k), c.a); }
            }
            if (!KENAR_SERIT) return;
            for (int y = 0; y < BOY; y++)
                for (int x = 0; x < EN; x++)
                {
                    int i = y * EN + x; if (maske[i] < 128) continue;
                    float lim = Mathf.Max(Serit(x, y, -1, 0), Serit(x, y, 0, 1) * .8f), mav = Serit(x, y, 1, 0);
                    if (lim <= 0 && mav <= 0) continue;
                    Color c = px[i];
                    c = lim >= mav ? Color.Lerp(c, KENAR_LIMON, lim * .85f) : Color.Lerp(c, KENAR_MAVI, mav * .85f);
                    px[i] = new Color32((byte)(c.r * 255), (byte)(c.g * 255), (byte)(c.b * 255), px[i].a);
                }
        }
        // (dx, dy) yönünde kenara uzaklığa göre güç (y yukarı: dy 1 = üst kenar).
        static float Serit(int x, int y, int dx, int dy)
        {
            for (int k = 1; k <= KENAR; k++)
            {
                int xx = x + dx * k, yy = y + dy * k;
                bool bos = xx < 0 || yy < 0 || xx >= EN || yy >= BOY || maske[yy * EN + xx] < 128;
                if (!bos) continue;
                for (int j = 1; j <= KENAR + 1; j++)   // karşı yan da figür olmalı (raket teli, sap, anten boyanmaz)
                {
                    int ox = x - dx * j, oy = y - dy * j;
                    if (ox < 0 || oy < 0 || ox >= EN || oy >= BOY || maske[oy * EN + ox] < 128) return 0;
                }
                return 1 - (k - 1) / (float)KENAR;
            }
            return 0;
        }

        // İnce ayar: kaba kadraj bir kez küçük (135×180, MSAA'sız) çizilir, saydam olmayan piksellerin kutusu okunur; kutu kareyi
        // payıyla doldurana ve ortalanana dek kamera kaydırılır ve uzaklık ölçeklenir (en çok üç tur). Ölçülen, çizilenin kendisidir:
        // kaba ölçüm bir parçayı kaçırsa da baş ya da raket kesilmez. Kutu kenara değiyorsa (kesik) önce geniş adımla uzaklaşılır.
        const int OW = 135, OH = 180; static Texture2D olcT; static string IncelTani = "";
        static int Incelt(Quaternion R, ref Vector3 T, ref float d, float tv, float th)
        {
            if (olcT == null) olcT = new Texture2D(OW, OH, TextureFormat.RGBA32, false);
            float tv0 = Mathf.Tan(FOV * .5f * Mathf.Deg2Rad), th0 = tv0 * (EN / (float)BOY); int n = 0; IncelTani = "";
            var gec = RenderTexture.GetTemporary(OW, OH, 16, RenderTextureFormat.ARGB32); var prev = RenderTexture.active;
            try
            {
                for (int tur = 0; tur < 3; tur++)
                {
                    kam.transform.SetPositionAndRotation(T - R * Vector3.forward * d, R);
                    kam.targetTexture = gec; kam.Render(); kam.targetTexture = null;
                    RenderTexture.active = gec; olcT.ReadPixels(new Rect(0, 0, OW, OH), 0, 0, false); RenderTexture.active = prev;
                    var px = olcT.GetPixels32(); int x0 = OW, x1 = -1, y0 = OH, y1 = -1;
                    for (int i = 0; i < px.Length; i++) if (px[i].a > 24) { int x = i % OW, y = i / OW; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
                    if (x1 < 0) { IncelTani += "boş"; break; }
                    float xa = (x0 / (float)OW * 2 - 1) * th0, xu = ((x1 + 1) / (float)OW * 2 - 1) * th0, ya = (y0 / (float)OH * 2 - 1) * tv0, yu = ((y1 + 1) / (float)OH * 2 - 1) * tv0;
                    float yari = Mathf.Max((yu - ya) * .5f / tv, (xu - xa) * .5f / th), cx = (xa + xu) * .5f, cy = (ya + yu) * .5f;
                    bool kesik = x0 == 0 || y0 == 0 || x1 == OW - 1 || y1 == OH - 1;
                    IncelTani += (tur > 0 ? "/" : "") + yari.ToString("F2") + (kesik ? "k" : "");
                    if (!kesik && Mathf.Abs(yari - 1) < .03f && Mathf.Abs(cx) < .012f && Mathf.Abs(cy) < .012f) break;
                    T += R * new Vector3(cx * d, cy * d, 0); d *= kesik ? Mathf.Max(yari, 1) * 1.25f : yari; n++;
                }
            }
            finally { kam.targetTexture = null; RenderTexture.active = prev; RenderTexture.ReleaseTemporary(gec); }
            return n;
        }
        static void Kutu(Bounds b) { for (int i = 0; i < 8; i++) kose.Add(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))); }
    }
}
