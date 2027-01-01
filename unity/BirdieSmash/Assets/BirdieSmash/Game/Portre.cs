// Karakter portresi (2026-10-31, sanat yönü ilk paketi; yasin "yap"): üst çubuktaki avatar, Profil kartı ve rakip
// avatarları genel bir insan simgesiydi; oyuncunun Dolap'ta kurduğu karakter hiçbir sayfada görünmüyordu. Burada aynı FBX
// sahneden uzakta (+600 m; Vitrin +500, Afiş −500) kurulur, baş kemiğinden saç/şapka tepesine dek kadrajlanır, ayrı bir
// kamerayla saydam zeminli küçük bir RT'ye BİR KEZ çizilir ve figür silinir. Anahtar (model + görünüm özeti) değişmedikçe
// aynı RT döner; her karede çizim yok (bütçe §7.3). Saydam zemin: avatarın forma/rakip rengi dairesi arkada kalır.
// En çok 8 portre bellekte (256² ≈ 256 KB her biri); fazlası en eskiden atılır.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class Portre
    {
        static readonly Vector3 YER = new Vector3(600, 0, 0);
        const int BOY = 256, SINIR = 8, KSINIR = 80;
        // 2026-12-22 kalite turu (yasin TF 289: "genel kalite iyileştirmesi"): Dolap kartının resmi (.koz-resim, kartla gerilir) 3×
        // ekranda ~255 px çiziliyordu, 160'lık doku ~1,6× büyütülüp yumuşuyordu (saç, şapka, yüz kartları). Kalite basamağına göre
        // 240 / 200 / 160: üst basamakta 80 × 225 KB ≈ 18 MB (eskisi 8 MB), çizim süresi figür kurulumunda (FBX), piksel sayısında değil.
        static int KBOY { get { return Kalite.Basamak == 2 ? 240 : Kalite.Basamak == 1 ? 200 : 160; } }
        static Transform kok; static Camera kam; static Light isik;
        static readonly Dictionary<string, RenderTexture> rt = new Dictionary<string, RenderTexture>();
        static readonly List<string> sira = new List<string>();
        // Dolap küçük resimleri (2026-10-31, sanat paketi 1): saç/şapka/yüz kartları yalnız adla anlatılıyordu ("Anime", "Ananas"
        // ne demek?). Her kart oyuncunun bugünkü görünüşüne o öğe takılmış bir baş portresi gösterir. Ayrı ve daha büyük bir
        // önbellek (17 saç + 8 şapka + 6 yüz sığsın, 160² ≈ 100 KB her biri, MSAA'sız): portrelerle birbirini atmasınlar.
        // 2026-11-12 (inceleme 17:05): tavan 40 → 80. Katalog 64 resimli karta çıktı (şapka 26, sırt 15, saç 11, yüz 6, kol 6),
        // sezon koleksiyonlarıyla 100'ü geçiyor; Şapka → Sırt → Şapka gezintisinde en eski 24 resim atılıp yeniden çiziliyordu
        // (her biri ana iş parçacığında FBX figürü, 45 ms aralıkla: 26 şapka ≈ 1,2 sn boş kutu). 80 × 100 KB ≈ 8 MB doku, oyun
        // boyunca kalır (Dolap kapanınca bırakan bir kanca yok); bugünkü katalog tamamen, iki büyük kategori birlikte sığar.
        // Disk önbelleği ve yalnız başı etkileyen dar anahtar ayrı iş, önce ekran turunda ölçüm.
        static readonly Dictionary<string, RenderTexture> krt = new Dictionary<string, RenderTexture>();
        static readonly List<string> ksira = new List<string>();

        // 2026-11-23 inceleme (fikir 02:06 #4, r249 Profil karesi): rakip portreleri aynı 8'lik önbellekte; Dünya Turu rotası
        // ve aşamalar yedi sekiz rakip çizince oyuncunun güncel portresi en eskiden atılıp yok ediliyordu. Üst çubuk avatarı
        // anahtar değişmediği için yeniden kurulmuyor, yok edilen dokuyu gösterip boş daire kalıyordu. Güncel "ben" anahtarı
        // atılmaz (yalnız o; eski görünüşlerin portreleri yine sırayla atılır, bellek sınırı aynı).
        static string benSon;
        public static Texture Benim() { var g = PlayerView.Benim(); benSon = "ben|" + Ayar.model + g.Anahtar(); return Al(benSon, g, true); }
        // Önbellekte varsa hemen döner, yoksa null ve çizmez (2026-11-22 inceleme, fikir 12:06 #2): Atölye başlığı her yükseltmede
        // kurulur; görünüş Dolap'ta değiştiyse eşzamanlı FBX çizimi dokunuş karesine düşmesin, ısıtma menü durgunken.
        public static Texture BenimHazir()
        {
            var g = PlayerView.Benim(); RenderTexture t;
            return rt.TryGetValue("ben|" + Ayar.model + g.Anahtar(), out t) && t != null && t.IsCreated() ? t : null;
        }
        public static Texture Rakip(Style st)
        {
            if (st == null) return null; var g = PlayerView.RakipMenu(st); bool ikiz = PlayerView.RakipIkiz(g);   // 2026-12-24: Oyna sahnesindeki figürle aynı forma ve şapka
            return Al(RakipAnahtar(st, g, ikiz), g, false, ikiz);
        }
        // Maçın içindeki portre (VS kartı, maç sonu): korttaki figürle aynı, şapkası başında.
        public static Texture RakipMac(Style st) { if (st == null) return null; var g = PlayerView.Rakip(st, PlayerView.RakipForma(st)); return Al(RakipAnahtar(st, g, false), g, false); }
        public static Texture RakipMacHazir(Style st) { return st == null ? null : Hazir(RakipAnahtar(st, PlayerView.Rakip(st, PlayerView.RakipForma(st)), false)); }
        // Önbellekte varsa hemen döner, yoksa null ve çizmez (2026-11-21 inceleme, fikir 17:06 #1/#2): Kariyer "Sıradaki maç"
        // şeridi kurulurken eşzamanlı FBX çizimi dokunuş karesine düşmesin; ısıtma menü durgunken KariyerEkran'dan gelir.
        public static Texture RakipHazir(Style st)
        {
            if (st == null) return null; var g = PlayerView.RakipMenu(st); return Hazir(RakipAnahtar(st, g, PlayerView.RakipIkiz(g)));
        }
        static Texture Hazir(string a) { RenderTexture t; return rt.TryGetValue(a, out t) && t != null && t.IsCreated() ? t : null; }
        static string RakipAnahtar(Style st, PlayerView.Gorunum g, bool ikiz) { return (ikiz ? "rki|" : "rk|") + PlayerView.ModelAd(g) + st.isim + st.ad + g.Anahtar(); }

        // Kozmetik.SAC / SAPKA / YUZ öğesi takılı bugünkü görünüş. Saç küçük resminde şapka çıkarılır (saç görünsün).
        static PlayerView.Gorunum DeneGorunum(string kat, string id)
        {
            var g = PlayerView.Benim(); g.solak = false;   // kart resimlerinde raket yok: el değişince katalog yeniden çizilmez
            if (kat == Kozmetik.SAC) { g.sacModel = id; g.sapka = null; } else if (kat == Kozmetik.SAPKA) g.sapka = id; else if (kat == Kozmetik.YUZ) g.yuz = id; else if (kat == Kozmetik.BIYIK) g.biyik = id; else if (kat == Kozmetik.SIRT) g.sirt = id; else if (kat == Kozmetik.KOL) g.kol = id; else if (kat == Kozmetik.BEL) g.bel = id; else if (kat == Kozmetik.AYAK) g.ayak = id;
            return g;
        }
        // İnceleme 2026-11-15 12:05 #3: anahtar bütün görünüştü (Gorunum.Anahtar: raket rengi, tel, grip, ayakkabı…). Katalog 166
        // resimli karta çıktı (#110) ve tavan 80; tel rengini değiştirmek bile bütün baş resimlerini geçersiz kılıp kare kare
        // yeniden çizdiriyordu. Raket hiçbir küçük resme girmez (Ciz raketi gizler), baş kadrajı çeneden yukarısı, Kol/Ayakkabı
        // kadrajı kendi ağının sınırı: anahtar yalnız o kadrajda görünen alanları taşır. Saç şapka resminde görünür (şapkanın
        // altından), o yüzden baş kategorilerinde saç anahtarda kalır. Bilinmeyen kategori bütün gövdeyi taşır (raket hariç).
        static string DeneAnahtar(string kat, string id, PlayerView.Gorunum g)
        {
            string ortak = "" + g.forma + "|" + g.ten + "|" + g.tip + "|" + g.kumas + "|" + g.sirt;
            string bas = "|" + g.sac + "|" + g.sacModel + "|" + g.sapka + "|" + g.yuz + "|" + g.biyik + "|" + g.bant + (g.sacParla ? "|p" : "");
            string govde = "|" + g.bilek + "|" + g.kol + "|" + g.bel + "|" + g.sort, alt = "|" + g.ayakkabi + "|" + g.aykModel + "|" + g.ayak + "|" + g.sort;
            string dar = kat == Kozmetik.SAC || kat == Kozmetik.SAPKA || kat == Kozmetik.YUZ || kat == Kozmetik.BIYIK ? ortak + bas : kat == Kozmetik.KOL ? ortak + govde : kat == Kozmetik.AYAK ? ortak + alt : ortak + bas + govde + alt;
            return "kc|" + kat + "|" + id + "|" + Ayar.model + "|" + dar;
        }
        // Önbellekte varsa hemen döner (kart kurulurken çizim beklemesin); yoksa null: çağıran Dene'yi sırayla, kare kare çağırır.
        public static Texture DeneHazir(string kat, string id)
        {
            var g = DeneGorunum(kat, id); RenderTexture t; return krt.TryGetValue(DeneAnahtar(kat, id, g), out t) && t != null && t.IsCreated() ? t : null;
        }
        public static Texture Dene(string kat, string id)
        {
            var g = DeneGorunum(kat, id); return Al(DeneAnahtar(kat, id, g), g, true, KBOY, krt, ksira, KSINIR, kat == Kozmetik.SIRT, kat == Kozmetik.KOL, kat == Kozmetik.AYAK);
        }

        // Düşük bellek uyarısı (2026-11-13 inceleme 22:12, fikir #2): Cokme.DusukBellek yalnız UnloadUnusedAssets + GC
        // yapıyordu; bu statik sözlüklerdeki RT'ler onunla serbest kalmaz (~8 MB küçük resim). Uyarıda küçük resim önbelleği
        // en yeni KALAN karta iner: Dolap açıksa görünen kartlar en son çizilenlerdir, kutuları boşalmaz; geri kalanı Dolap
        // gezintisinde mevcut sıralı çizimle (kare başına bir kart) yeniden dolar. Portreler (8 × 256 KB) dokunulmaz: üst
        // çubuk avatarı ve Profil kartı aynı RT'yi gösterir, silinirse kutu boşalır.
        const int KALAN = 16;
        public static void Bosalt()
        {
            while (ksira.Count > KALAN) { var e = ksira[0]; ksira.RemoveAt(0); RenderTexture o; if (krt.TryGetValue(e, out o) && o != null) { o.Release(); Object.Destroy(o); } krt.Remove(e); }
        }

        static Texture Al(string anahtar, PlayerView.Gorunum g, bool ben, bool ikiz = false) { return Al(anahtar, g, ben, BOY, rt, sira, SINIR, false, false, false, ikiz); }
        static Texture Al(string anahtar, PlayerView.Gorunum g, bool ben, int boy, Dictionary<string, RenderTexture> on, List<string> sr, int sinir, bool arka = false, bool kol = false, bool ayak = false, bool ikiz = false)
        {
            RenderTexture t; if (on.TryGetValue(anahtar, out t) && t != null && t.IsCreated()) return t;
            // D6 (2026-10-31): RT içeriği kaybolmuşsa (arka plandan dönüş, bellek baskısı) eski nesne yok edilmeden yerine yenisi
            // konuyordu; bellek sızıntısı. Önce eskisi bırakılır.
            if (t != null) { t.Release(); Object.Destroy(t); on.Remove(anahtar); }
            try { t = Ciz(g, ben, boy, arka, kol, ayak, ikiz); } catch (System.Exception e) { Debug.LogWarning("Birdie Smash portre çizilemedi: " + e.Message); return null; }
            if (t == null) return null; if (!ben) t.name = PlayerView.GorOzet(g, ikiz);   // ekran turu (kip "portre") resmin hangi görünüşle çizildiğini buradan okur
            on[anahtar] = t; sr.Remove(anahtar); sr.Add(anahtar);
            Buda(on, sr, sinir); return t;
        }
        static void Buda(Dictionary<string, RenderTexture> on, List<string> sr, int sinir)
        {
            while (sr.Count > sinir)
            {
                int ei = 0; while (ei < sr.Count - 1 && (sr[ei] == benSon || tutulan.ContainsKey(sr[ei]))) ei++; if (ei == sr.Count - 1) break;   // son eklenen atılmaz: çağıran onu birazdan gösterecek
                var e = sr[ei]; sr.RemoveAt(ei); RenderTexture o; if (on.TryGetValue(e, out o) && o != null) { o.Release(); Object.Destroy(o); } on.Remove(e);
            }
        }
        // Ekranda duran rakip yüzü atılmaz (2027-01-01): Oyna'daki Şampiyon yolu kartı kurulu kalırken başka sayfalarda sekiz yüz daha çizilince
        // kartın yüzü yok ediliyor, yerinde beyaz daire kalıyordu. Sayfa yüzü RakipTut ile tutar, kapanınca RakipSal ile bırakır (UiKok.RakipAvatarIc).
        static readonly Dictionary<string, int> tutulan = new Dictionary<string, int>();
        public static string RakipTut(Style st) { if (st == null) return null; var g = PlayerView.RakipMenu(st); string a = RakipAnahtar(st, g, PlayerView.RakipIkiz(g)); int n; tutulan.TryGetValue(a, out n); tutulan[a] = n + 1; return a; }
        public static void RakipSal(string a) { int n; if (a == null || !tutulan.TryGetValue(a, out n)) return; if (n > 1) tutulan[a] = n - 1; else { tutulan.Remove(a); Buda(rt, sira, SINIR); } }

        // Tam boy (2026-12-20, görsel sonuç kartı: SonucKarti): Dolap'ta kurulan kıyafetin tamamı (ayakkabıdan şapkaya, raket sağ
        // elde) paylaşım kartına girsin diye ayaktan tepeye kadraj. Önbelleğe girmez: kart çizilince çağıran yok eder (en ×1,5 boy).
        // ben false: rakip, kendi görünüşüyle (stil.json / üretilmiş / online kart) ve oyuncuya dönük (−20°).
        public static RenderTexture TamBoy(bool ben, Style st, int en)
        {
            PlayerView.Gorunum g; if (ben) g = PlayerView.Benim(); else { if (st == null) return null; g = PlayerView.Rakip(st, Kit.Hex(Match.OpRenk(st, Ayar.FORMA))); }
            Kur(); int boy = Mathf.RoundToInt(en * 1.5f);
            var fig = PlayerView.Build(kok, PlayerView.ModelAd(g), ben, g.forma, false, g);
            float fov0 = kam.fieldOfView;
            try
            {
                fig.ShowStatic(YER, ben ? 22 : -22, 0);
                Bounds b = new Bounds(); bool var = false;
                foreach (var r in fig.GetComponentsInChildren<Renderer>(true))
                {
                    if (r.gameObject.name == "golge" || r.gameObject.name == "takim_disk" || r is TrailRenderer) { r.enabled = false; continue; }
                    if (!r.enabled || !r.gameObject.activeInHierarchy || !(r is MeshRenderer || r is SkinnedMeshRenderer)) continue;
                    // r460: kart boş çıktı; figürün dışında (sahne kökünde, YER'den uzak) duran bir ağ sınırı yüzlerce metreye
                    // açıyordu, kamera uzak düzlemin ötesine çekiliyordu. Yalnız figürün yanındaki (2,5 m) ağlar kadraja girer.
                    var c = r.bounds.center; if (Mathf.Abs(c.x - YER.x) > 2.5f || Mathf.Abs(c.z - YER.z) > 2.5f || r.bounds.size.y > 4) continue;
                    if (!var) { b = r.bounds; var = true; } else b.Encapsulate(r.bounds);
                }
                if (!var) b = new Bounds(YER + Vector3.up * .9f, new Vector3(.8f, 1.8f, .5f));
                float alt = Mathf.Min(b.min.y, YER.y), ust = b.max.y, yari = (ust - alt) * .5f * 1.06f, orta = (ust + alt) * .5f;
                float yariEn = b.extents.x * 1.1f; kam.fieldOfView = 26; float tv = Mathf.Tan(kam.fieldOfView * .5f * Mathf.Deg2Rad), oran = en / (float)boy;
                float d = Mathf.Max(yari / tv, yariEn / (tv * oran)) + b.extents.z;
                var hedef = new Vector3(b.center.x, orta, b.center.z);
                kam.transform.position = hedef + new Vector3(0, yari * .06f, d); kam.transform.LookAt(hedef);
                isik.transform.position = hedef + new Vector3(-.9f, .9f, 1.6f); isik.range = 6; isik.enabled = true;
                var gec = RenderTexture.GetTemporary(en, boy, 16, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 4);
                try
                {
                    kam.aspect = oran; kam.targetTexture = gec; kam.Render();
                    var t = new RenderTexture(en, boy, 0, RenderTextureFormat.ARGB32) { name = "tam_boy" }; t.Create();
                    Graphics.Blit(gec, t); return t;
                }
                finally { kam.targetTexture = null; kam.ResetAspect(); isik.enabled = false; isik.range = 4; RenderTexture.ReleaseTemporary(gec); }
            }
            catch (System.Exception e) { Debug.LogWarning("Birdie Smash tam boy çizilemedi: " + e.Message); return null; }
            finally { kam.fieldOfView = fov0; fig.gameObject.SetActive(false); fig.Sil(); }
        }

        static void Kur()
        {
            if (kok != null) return;
            var g = new GameObject("portre"); Object.DontDestroyOnLoad(g); kok = g.transform;
            var cg = new GameObject("portre_kamera"); cg.transform.SetParent(kok, false); kam = cg.AddComponent<Camera>();
            kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = new Color(0, 0, 0, 0); kam.fieldOfView = 24;
            kam.nearClipPlane = .05f; kam.farClipPlane = 10; kam.enabled = false; kam.allowHDR = false; kam.allowMSAA = true;
            // önden-sol yumuşak anahtar ışık (Afiş'le aynı yön): yüz zeminden koyu kalmasın; menzil kısa, yalnız portre figürü
            var lg = new GameObject("portre_isik"); lg.transform.SetParent(kok, false); isik = lg.AddComponent<Light>();
            isik.type = LightType.Point; isik.range = 4; isik.intensity = 1.7f; isik.shadows = LightShadows.None; isik.renderMode = LightRenderMode.ForcePixel; isik.enabled = false;
        }

        // 2026-11-30 inceleme (fikir 22:07 #5): her baş kartı figürün TÜM ağlarını pişirip her biri için yeni köşe dizisi ayırıyordu
        // (40+ kartlık şapka ızgarasında sürekli GC). Baş bandına değmeyen ağ (sınır kutusu bandın altında/üstünde) pişirilmez; köşeler
        // paylaşılan listeye okunur. Kadraj aynı: yalnız bandın dışındaki köşeler zaten atılıyordu; ölçüm boşsa yedek merkez kalır.
        static readonly List<Vector3> basKose = new List<Vector3>(4096);
        static float BasOrtaX(Transform fig, float bY, float ust, float yedek)
        {
            float mn = float.MaxValue, mx = float.MinValue; var m = new Mesh();
            try
            {
                foreach (var sk in fig.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    if (!sk.enabled || RaketAlti(sk.transform, fig)) continue;
                    var b = sk.bounds; if (b.max.y < bY || b.min.y > ust + .05f) continue;
                    sk.BakeMesh(m, true); var M = Matrix4x4.TRS(sk.transform.position, sk.transform.rotation, Vector3.one); m.GetVertices(basKose); var vs = basKose;
                    for (int i = 0; i < vs.Count; i++) { var w = M.MultiplyPoint3x4(vs[i]); if (w.y < bY || w.y > ust + .05f) continue; if (w.x < mn) mn = w.x; if (w.x > mx) mx = w.x; }
                }
            }
            finally { Object.Destroy(m); }
            // akıl kontrolü: baş genişliği 0,1–0,8 m dışındaysa (kol başın üstünde vb.) ölçüm atılır
            return mn <= mx && mx - mn > .1f && mx - mn < .8f ? (mn + mx) * .5f : yedek;
        }
        static bool RaketAlti(Transform t, Transform kok) { for (; t != null && t != kok; t = t.parent) if (t.name.ToLowerInvariant().StartsWith("raket")) return true; return false; }
        // arka (2026-11-01 Sırt): pelerin küçük resmi arkadan üç çeyrek, baştan beline kadar (pelerin sırtta, yüzden görünmez).
        // kol (2026-11-12, inceleme 17:05): kalkan üst kolda, baş kadrajının dışında kalıyordu; altı Kol kartı aynı baş portresini
        // gösteriyordu ("aynı resim, farklı ad" satın almayı durdurur). Kol kartında kadraj kalkanın kendi sınırlarına oturur,
        // kamera figürün dönüşünden bağımsız olarak kalkanın bulunduğu yandan, üç çeyrek önden bakar. Kalkan bulunamazsa baş kadrajı.
        static RenderTexture Ciz(PlayerView.Gorunum g, bool ben, int boy, bool arka = false, bool kol = false, bool ayak = false, bool ikiz = false)
        {
            Kur();
            var fig = PlayerView.Build(kok, PlayerView.ModelAd(g), ben, g.forma, false, g);
            try
            {
                if (ikiz) fig.MaskotAyir(g.forma);
                fig.ShowStatic(YER, arka ? 155 : ben ? 18 : -18, 0);   // üç çeyrek, kameraya dönük (yön 0 = kameraya)
                // gölge ve raket portreye girmez (r94: rakip portresinde raket sapı yüzün önünden geçiyordu)
                foreach (var r in fig.GetComponentsInChildren<Renderer>(true)) { if (r.gameObject.name == "golge" || r is TrailRenderer || RaketAlti(r.transform, fig.transform)) r.enabled = false; }
                Transform bas = null;
                foreach (var tr in fig.GetComponentsInChildren<Transform>(true))
                { string n = tr.name.ToLowerInvariant(); if (n.Contains("__")) continue; if (n == "head" || n.EndsWith(" head")) { bas = tr; break; } }
                float ust = float.MinValue; foreach (var r in fig.GetComponentsInChildren<Renderer>()) if (r.enabled && !r.gameObject.name.StartsWith("raket") && !(r is TrailRenderer) && PlayerView.Etiket(r.gameObject.name) != "kulak") ust = Mathf.Max(ust, r.bounds.max.y);   // kulak/anten yüzü küçültmesin
                if (ust == float.MinValue) ust = YER.y + 1.8f;
                Bounds kb = new Bounds(); bool kalkan = false;
                if (kol && fig.KolKok != null)
                    foreach (var r in fig.KolKok.GetComponentsInChildren<Renderer>()) if (r.enabled) { if (!kalkan) { kb = r.bounds; kalkan = true; } else kb.Encapsulate(r.bounds); }
                // 2026-11-14 Ayakkabı görünümü kartı: kadraj iki ayakkabının sınırına (kalkan yolunun aynısı); bulunamazsa baş kadrajı
                if (ayak && fig.AyakKok != null)
                    foreach (var p in fig.AyakKok) if (p != null) foreach (var r in p.GetComponentsInChildren<Renderer>()) if (r.enabled) { if (!kalkan) { kb = r.bounds; kalkan = true; } else kb.Encapsulate(r.bounds); }
                // 2026-11-22 inceleme (r240): "Görünüm yok" kartında aksesuar yok, kadraj başa düşüyor ve ayakkabı ızgarasının ilk
                // kartı yüz gösteriyordu. Görünüm yoksa ayak kemikleri (Vitrin AYAK odağıyla aynı ad süzgeci) ile yer arası kadrajlanır:
                // kart tabandaki ayakkabıyı gösterir. Kemik de yoksa eski baş kadrajı.
                if (ayak && !kalkan)
                    foreach (var tr in fig.GetComponentsInChildren<Transform>(true))
                    {
                        string n = tr.name.ToLowerInvariant();
                        if (!n.Contains("foot") || n.Contains("step") || n.Contains("ik") || n.Contains("roll")) continue;
                        var p = tr.position; var b = new Bounds(new Vector3(p.x, (p.y + YER.y) * .5f, p.z), new Vector3(.16f, Mathf.Max(p.y - YER.y, .05f) + .04f, .22f));
                        if (!kalkan) { kb = b; kalkan = true; } else kb.Encapsulate(b);
                    }
                if (kalkan)
                {
                    var govde = new Vector3(bas != null ? bas.position.x : YER.x, kb.center.y, bas != null ? bas.position.z : YER.z);
                    var yan = kb.center - govde; yan.y = 0; yan = yan.sqrMagnitude > 1e-6f ? yan.normalized : Vector3.left;
                    var yon = (yan * .8f + Vector3.forward * .6f).normalized;
                    float r2 = Mathf.Max(kb.extents.magnitude * 1.5f, .12f), d2 = r2 / Mathf.Tan(kam.fieldOfView * .5f * Mathf.Deg2Rad);
                    kam.transform.position = kb.center + yon * d2 + Vector3.up * r2 * .15f; kam.transform.LookAt(kb.center);
                    isik.transform.position = kb.center + yon * .9f + new Vector3(0, .5f, 0); isik.enabled = true;
                }
                float bY = bas != null ? bas.position.y : ust - .35f; if (ust < bY + .1f) ust = bY + .3f;
                // kadraj: çene (baş kemiğinin biraz altı) ile tepe arası; tepe payı %8
                float alt = bY - (ust - bY) * (arka ? 2.6f : .35f), yari = (ust - alt) * .5f * 1.08f, orta = (ust + alt) * .5f;
                float d = yari / Mathf.Tan(kam.fieldOfView * .5f * Mathf.Deg2Rad);
                var hedef = new Vector3(bas != null ? bas.position.x : YER.x, orta, bas != null ? bas.position.z : YER.z);
                // 2026-11-13 (yasin: "buton içerisindeki resource'lar kaymasın"): kadraj baş kemiğine göre ortalanıyordu. Kemik boyunda,
                // yüzün gerisinde; figür üç çeyrek döndüğü için (ben +18°, rakip −18°) yüz ekranda yana kayıyordu: Profil'de oyuncunun
                // yüzü halkanın sağına, Kariyer'de rakibin yüzü soluna yaslanıp kesiliyordu. Yatay merkez artık başın görünen ağından
                // (kemiğin üstündeki köşeler: baş + saç) ölçülür; ölçülemezse eski kemik merkezi.
                if (!kalkan) hedef.x = BasOrtaX(fig.transform, bY, ust, hedef.x);
                if (!kalkan)
                {
                    kam.transform.position = hedef + new Vector3(0, yari * .12f, d); kam.transform.LookAt(hedef);
                    isik.transform.position = hedef + new Vector3(-.6f, .5f, .9f); isik.enabled = true;
                }
                // 4× MSAA geçici yüzeye çizilir, MSAA'sız kalıcı dokuya çözülür: bellekte kalan yalnız boy² × 4 bayt
                // D6: Render istisna atarsa geçici yüzey de bırakılsın (finally)
                var gec = RenderTexture.GetTemporary(boy, boy, 16, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 4);
                try
                {
                    kam.targetTexture = gec; kam.Render();
                    var t = new RenderTexture(boy, boy, 0, RenderTextureFormat.ARGB32) { name = "portre" }; t.Create();
                    Graphics.Blit(gec, t); return t;
                }
                finally { kam.targetTexture = null; isik.enabled = false; RenderTexture.ReleaseTemporary(gec); }
            }
            finally { fig.gameObject.SetActive(false); fig.Sil(); }
        }
    }
}
