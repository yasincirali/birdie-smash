// Karakter FBX içe aktarımı (Resources/karakter/<model>.fbx: oyuncak = KayKit Rogue, rocketbox = Sports_Male_04):
// Legacy animasyon, anahtar azaltma (aşağıda 2026-11-12). Yeniden örnekleme AÇIK (2026-10-26, Unity ekran turu r8): kapalıyken Unity
// FBX'in Euler eğrilerini bileşen bileşen ara-değerliyor; Rocketbox (Biped) köprücük/kol açıları ±180° sınırında
// olduğundan anahtarlar arasında kollar başın arkasına savruluyordu (Blender'da aynı karede eller göğüs hizasında).
// Örnekleme her kareyi FBX SDK ile doğru sırada çözüp kuaterniyona çevirir; anahtar karelerde değer aynı kalır.
// Klipler tool/karakter/unity_fbx.py'nin yazdığı <model>_clips.json'daki kare aralıklarından bölünür.
// Malzeme içe alınır (gömülü doku, InPrefab): deri modellerin yüz/saç dokusu modelin kendisinden gelir; PlayerView
// yalnız forma/çerçeve parçalarını boyar. Eski tek renkli prototipte (oyuncu.fbx) malzeme kapalıydı, gerek kalmadı.
// 2026-11-12 (model thread, bellek): animasyon sıkıştırması Off → KeyframeReduction, hata payları 0.2 (Unity varsayılanı 0.5).
// Off'ta yeniden örneklenmiş 33 klip × 933 kare × 53 kemik × 10 kanal (konum/dönüş/ölçek) sabit olsa bile her karede saklanıyordu:
// model başına ~8 MB eğri; maçta 4 figür farklı tip FBX'i yükleyebildiği için ~30 MB. Kemiklerin çoğunda konum ve ölçek sabit,
// azaltma onları iki anahtara indirir; dönüşte 0.2° sınırı kol zincirinde raket ucunda ~1–2 cm eder (erişim IK p90 0.15 m'nin altında).
// Örnekleme açık kalır (Euler sınırı sorunu yukarıda); azaltma örneklenmiş kuaterniyon eğrisine uygulanır.
// 2026-11-21 (boyut, yasin: "oyun boyutunun makul düzeyde tutulması, küçültülmesi"): _clips.json'da klipKaynak başka bir modeli
// gösteriyorsa (maskotlar → tuycuk) bu FBX'in animasyonu içe aktarılmaz; PlayerView.KlipleriBagla kaynağın kliplerini ekler.
// Altı maskot × ~3,3 MB eğri build'den çıkar. Ağ sıkıştırması Low: yalnız paket boyutunu küçültür (çalışma belleği aynı),
// Low köşe konumunu en az nicemler; el ve yüz ayrıntısında görünür kayma beklenmez (ekran turu Dolap/Yüz karesi kontrol).
// GetVersion: ayar değişince Unity (CI Library önbelleği dahil) FBX'leri yeniden içe aktarsın.
// Klip bölme OnPreprocessAnimation'da: defaultClipAnimations (take adı) OnPreprocessModel'de henüz dolu olmayabilir.
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BirdieSmash.EditorTools
{
    public class KarakterImport : AssetPostprocessor
    {
        [System.Serializable] class Clip { public string name; public int first, last; public bool loop; }
        [System.Serializable] class Meta { public int fps; public float scale; public Clip[] clips; public string klipKaynak; }

        // 4 (2026-11-21 akşam): maskotların klip paylaşımı geri alındı (ekran turu r227: kedi klip şeritlerinde altı karenin altısı
        // aynı pozdaydı, paylaşılan klipler örneklenmiyordu). _clips.json'dan klipKaynak kalktı; sürüm artışı CI Library
        // önbelleğinde animasyonsuz içe aktarılmış maskot FBX'lerini yeniden içe aktartır.
        // 5: animasyon sıkıştırması KeyframeReduction → Optimal.
        // 6: forma ağına desen UV'si (OnPostprocessModel). 7–8: ön yönü düzeltmesi (8: kemik ölçütü).
        // 9 (2026-11-29, yasin: "boyutu küçültebiliyor muyuz"): paylaşım geri açıldı; donmanın nedeni kök nesne adıydı (PlayerView.KlipleriBagla).
        // 10 (2026-12-21, Sprint III taban model): sp_*__forma ağlarının UV0'ı boya atlasını gösterir; desen UV'si UV2'ye yazılır.
        // 11 (2026-12-22, yüz mimikleri): şekil anahtarları içe alınır (Sprint yüzü, tool/karakter/sprint/mimik.py); şekil normali alınmaz
        // (katmanlar yüzeyde kayar, taban normali yeter; bellek).
        // 14 (2026-12-22, akıcılık): büyük deri ağlarının sade hâli (uzak model) içe aktarımda üretilir (UzakUret, Editor/AgSade).
        // 18 (2026-12-23, göz kapakları): Güçlü, Uzun, hamamböceği ve maskotların gövde ağında kırpma/kaş/bakış anahtarları (kapak.py).
        // 19 (2026-12-23, Güçlü ve Uzun ağzı): alt yüz yeniden örüldü, Sprint'in ağız katmanları ve ağız anahtarları (agiz_insan.py).
        // 30 (2026-12-23, forma desenleri): forma ağları UV2'de yeni desen yerleşimini taşır (SprintUv, MaskotUv); sırt biyesi oy_govde'nin son alt ağıdır (BiyeUv).
        // 34 (2026-12-23): dört maskotun yeni gövdesi; tişört desen yerleşimini hazır getirir (DesenHazir).
        // 36 (2026-12-23, Güçlü ve Uzun gözü): göz yuvası duvarı, iris deliği tıkacı, kapak kenarında iki yüzlü şeritler (goz_insan.py).
        // 37 (2026-12-23, çene altı): boynun normali başın normaline yumuşar (BoyunIsik), tek ağlı Güçlü ve Uzun'da çene ile boyun arası (GidiYumusat);
        // 31 (2026-12-23): tuycuk.fbx okunabilir (16–19 ve 30 aynı akşamın paketleri: bilek, forma sırtı, göz kapağı, ağız, forma deseni; 20–22 deneme
        // derlemelerinin bulut önbelleğinde kullanıldı, atlandı).
        // 40 (2026-12-24, hamamböceği): pelerin takılıyken kanat kılıfını içeri alan şekil anahtarı (KabukIc).
        // 41 (2026-12-24): kemik ağırlıkları sıkıştırmanın 1/31 adımına yuvarlanır (AgirlikYuvarla).
        // 42 (2026-12-24): kedi.fbx yenilendi, yanak tutamları kısa ve kürk renginde.
        // 45 (2026-12-24): kedi, panda, robot, tavsan.fbx: boyun yakayı doldurur (43 anatomi, 44 yüz).
        // 46 (2026-12-24): insan bedenlerinin FBX'i kol_dikis.py'den geçti (koltuk altı ve sırt dikişi).
        // 47 (2026-12-24): Güçlü ve Uzun yüzü: kırpma zamanı (goz_insan), saç kenarı (sac_sakak), yuvarlak yanak şişirme (yanak_sis).
        public override uint GetVersion() { return 48047; }

        bool Karakter() { var p = assetPath.Replace('\\', '/'); return p.Contains("Resources/karakter/") && p.EndsWith(".fbx"); }

        // Resources/karakter dokuları: *_n = normal haritası (aksi hâlde sRGB renk sayılır, normaller bozuk çıkar).
        // *_mg = doğrusal, alfa smoothness'tır, saydamlık değil. En çok 1024 px (mobil bellek; 4 figür aynı dokuyu paylaşır).
        void OnPreprocessTexture()
        {
            var p = assetPath.Replace('\\', '/'); if (!p.Contains("Resources/karakter/")) return;
            var ti = (TextureImporter)assetImporter; string ad = Path.GetFileNameWithoutExtension(p);
            ti.maxTextureSize = 1024; ti.mipmapEnabled = true;
            if (ad.EndsWith("_n")) { ti.textureType = TextureImporterType.NormalMap; ti.sRGBTexture = false; }
            else if (ad.EndsWith("_mg")) { ti.textureType = TextureImporterType.Default; ti.sRGBTexture = false; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.alphaIsTransparency = false; ti.maxTextureSize = 512; }
        }

        void OnPreprocessModel()
        {
            if (!Karakter()) return;
            var mi = (ModelImporter)assetImporter;
            mi.animationType = ModelImporterAnimationType.Legacy;
            mi.importAnimation = true; mi.resampleCurves = true; mi.animationCompression = ModelImporterAnimationCompression.Optimal;   // 2026-11-21 boyut: iOS raporunda Animations 36,6 MB; Optimal eğri başına yoğun/seyrek saklamayı seçer, hata payları aynı (.2)
            mi.animationRotationError = .2f; mi.animationPositionError = .2f; mi.animationScaleError = .2f;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
            mi.useFileScale = true; mi.globalScale = 1;
            mi.importBlendShapes = true; mi.importBlendShapeNormals = ModelImporterNormals.None; mi.importCameras = false; mi.importLights = false;
            mi.meshCompression = ModelImporterMeshCompression.Low;
            mi.isReadable = true;   // tanıtım dalı: figür dökümü (EkranTuruTanitim.TnDok) bütün ağları okur
            if (Path.GetFileNameWithoutExtension(assetPath) == "tuycuk") mi.isReadable = true;   // tepe tüyü kapalı şapkada çalışma anında ayıklanır (SapkaAg.Tuysuz)
            var meta = MetaOku(); if (meta != null && PaylasilanKlip(meta)) mi.importAnimation = false;
        }

        Meta MetaOku()
        {
            string json = Path.Combine(Path.GetDirectoryName(assetPath), Path.GetFileNameWithoutExtension(assetPath) + "_clips.json");
            return File.Exists(json) ? JsonUtility.FromJson<Meta>(File.ReadAllText(json)) : null;
        }
        bool PaylasilanKlip(Meta m) { return !string.IsNullOrEmpty(m.klipKaynak) && m.klipKaynak != Path.GetFileNameWithoutExtension(assetPath); }

        void OnPreprocessAnimation()
        {
            if (!Karakter()) return;
            var mi = (ModelImporter)assetImporter;
            string json = Path.Combine(Path.GetDirectoryName(assetPath), Path.GetFileNameWithoutExtension(assetPath) + "_clips.json");
            if (!File.Exists(json)) { Debug.LogWarning("Birdie Smash: " + json + " yok, klipler bölünmedi"); return; }
            var meta = JsonUtility.FromJson<Meta>(File.ReadAllText(json)); if (meta == null || PaylasilanKlip(meta)) return;
            var def = mi.defaultClipAnimations; string take = def.Length > 0 ? def[0].takeName : null;
            var arr = new ModelImporterClipAnimation[meta.clips.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                var c = meta.clips[i];
                arr[i] = new ModelImporterClipAnimation { name = c.name, takeName = take ?? c.name, firstFrame = c.first, lastFrame = c.last, loopTime = c.loop, wrapMode = c.loop ? WrapMode.Loop : WrapMode.ClampForever };
            }
            mi.clipAnimations = arr;
        }

        // Uzak model: 600 üçgenden büyük her deri ağının %30 üçgenli hâli, alt varlık olarak FBX'in yanına eklenir ve kökteki UzakAg'a bağlanır
        // (Game/UzakAg.cs). Raket ve küçük parçalar tam kalır; yüz de (sp_yuz ve şekil
        // anahtarı olan her ağ): mimik anahtarları sadeleşen ağda kaybolur, göz kapağı ile dudak en az üçgenle bile okunmalı.
        // Yüzü ayrı ağda olmayan modelde (maskotlar, Güçlü, Uzun) başı taşıyan gövde de tam kalır: göz kapağı parçaları o yüzeye göre durur. Köşeler kaynaktan kopya: yer, normal, teğet, UV, UV2, renk, kemik ağırlığı.
        const int UZAK_EN_AZ = 600; const float UZAK_ORAN = .3f;
        static bool BasTasir(SkinnedMeshRenderer r)
        {
            var bw = r.sharedMesh.boneWeights; var k = r.bones; int n = 0; if (bw.Length == 0) return false;
            foreach (var b in bw) { var t = b.boneIndex0 < k.Length ? k[b.boneIndex0] : null; if (t != null && (t.name.StartsWith("head") || t.name.StartsWith("neck"))) n++; }
            return n * 10 >= bw.Length;
        }
        void UzakUret(GameObject g)
        {
            bool ayriYuz = false; foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (r.name.StartsWith("sp_yuz")) ayriYuz = true;
            var tam = new System.Collections.Generic.List<Mesh>(); var uzak = new System.Collections.Generic.List<Mesh>(); int t0 = 0, t1 = 0;
            foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var m = r.sharedMesh; if (m == null || tam.Contains(m) || m.blendShapeCount > 0 || m.name.Contains("yuz") || r.name.Contains("yuz")) continue; if (!ayriYuz && !r.name.StartsWith("sac_") && BasTasir(r)) continue; int biye = r.name.StartsWith("oy_govde") && m.subMeshCount > r.sharedMaterials.Length ? 1 : 0; var alt = new int[m.subMeshCount - biye][]; int top = 0; for (int s = 0; s < alt.Length; s++) { if (m.GetTopology(s) != MeshTopology.Triangles) { top = 0; break; } alt[s] = m.GetTriangles(s); top += alt[s].Length / 3; }
                if (top < UZAK_EN_AZ) continue;
                var v = m.vertices; var yer = new float[v.Length * 3]; for (int i = 0; i < v.Length; i++) { yer[i * 3] = v[i].x; yer[i * 3 + 1] = v[i].y; yer[i * 3 + 2] = v[i].z; }
                var bw = m.boneWeights; int[] kemik = null; if (bw.Length == v.Length) { kemik = new int[v.Length]; for (int i = 0; i < v.Length; i++) kemik[i] = bw[i].boneIndex0; }
                var yeni = AgSade.Sade(yer, kemik, alt, UZAK_ORAN);
                if (biye > 0)
                {   // sırt biyesi (BiyeUv) gövde üçgenlerinin eşidir: sade gövdeden yeniden toplanır; iki kopya birlikte sadeleşseydi biye hiç seyrelmez, pay gövdeden kesilirdi
                    var u2 = m.uv2; var bt = new System.Collections.Generic.List<int>(); foreach (var d in yeni) for (int i = 0; i < d.Length; i += 3) if (u2[d[i]].x >= 0 && u2[d[i + 1]].x >= 0 && u2[d[i + 2]].x >= 0) { bt.Add(d[i]); bt.Add(d[i + 1]); bt.Add(d[i + 2]); }
                    System.Array.Resize(ref yeni, yeni.Length + 1); yeni[yeni.Length - 1] = bt.ToArray();
                }
                var no = new int[v.Length]; for (int i = 0; i < no.Length; i++) no[i] = -1; var kul = new System.Collections.Generic.List<int>();
                foreach (var d in yeni) for (int i = 0; i < d.Length; i++) { if (no[d[i]] < 0) { no[d[i]] = kul.Count; kul.Add(d[i]); } d[i] = no[d[i]]; }
                var u = new Mesh { name = m.name + "_uzak" }; u.vertices = Sec(v, kul); if (m.normals.Length == v.Length) u.normals = Sec(m.normals, kul); if (m.tangents.Length == v.Length) u.tangents = Sec(m.tangents, kul);
                if (m.uv.Length == v.Length) u.uv = Sec(m.uv, kul); if (m.uv2.Length == v.Length) u.uv2 = Sec(m.uv2, kul); if (m.colors32.Length == v.Length) u.colors32 = Sec(m.colors32, kul);
                if (bw.Length == v.Length) u.boneWeights = Sec(bw, kul); u.bindposes = m.bindposes; u.subMeshCount = yeni.Length; int son = 0; for (int s = 0; s < yeni.Length; s++) { u.SetTriangles(yeni[s], s, false); son += yeni[s].Length / 3; }
                u.bounds = m.bounds; MeshUtility.Optimize(u); MeshUtility.SetMeshCompression(u, ModelImporterMeshCompression.Low); context.AddObjectToAsset(u.name, u); tam.Add(m); uzak.Add(u); t0 += top; t1 += son;
            }
            if (tam.Count == 0) return; var b = g.AddComponent<BirdieSmash.Game.UzakAg>(); b.tam = tam.ToArray(); b.uzak = uzak.ToArray();
            Debug.Log("Birdie Smash: uzak model " + Path.GetFileNameWithoutExtension(assetPath) + " · " + tam.Count + " ağ · üçgen " + t0 + " → " + t1);
        }
        static T[] Sec<T>(T[] a, System.Collections.Generic.List<int> no) { var o = new T[no.Count]; for (int i = 0; i < o.Length; i++) o[i] = a[no[i]]; return o; }

        // Forma deseni yerleşimi (2026-12-22): desen dokusu (Resources/karakter/forma_<desen>, 2:1) tek yerleşimi paylaşır, bütün modellerin forma
        // ağı onu UV2'den okur (Birdie/Forma). UV0'a dokunulmaz. Aynı eşlemenin üretim yanı: tool/karakter/forma/yerlesim.py; biri değişirse ikisi.
        //   ön panel u 0–.5, arka panel u .5–1, v .17–.98 · sağ kol u .012–.472, sol kol u .512–.972, v .018–.118 (kol ağzı bandı .124–.150)
        //   (.492, .10) koyu biye · (.492, .03) düz forma rengi
        // Sprint gövdeleri (sp_*): v atlasın v'si; u panel ortasından çevre yolu (|x| + öne arkaya gidilen yol), gövdenin yanı dokuda tek
        // piksele yığılmaz. Omuz dikişinin fitili ve sırt biyeleri gövde paneline düşer: desende altlarındaki rengi alır, yarım çizgi kalmaz.
        // Maskotlar (<önek>_forma__forma, göğüste yumurta biçimli kuşak): ön ve arka yarı aynı panellere açıyla sarılır, yan çizgideki köşeler
        // ikiye ayrılır; hamamböceğinin eldivenleri düz renk noktasına gider. Tüycük'ün tüy gövdesi (tc_tuy__forma) desen almaz.
        // Ön yönü ayak → parmak kemiğinden (r238/r239: ayakkabı kutusu ölçütü oyuncakta ters verdi); kemik yoksa -Z.
        static readonly Vector2 BIYE = new Vector2(.492f, .10f), DUZ = new Vector2(.492f, .03f);
        static float Yum(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }
        // Bedenin gövde ağından ölçüler: k metre → Sprint metresi, yc yan dikişin yeri, za z + zb = atlas v.
        struct Olcu { public bool var; public float k, yc, za, zb; }
        static Vector2 GovdeUv(bool on, float x, float y, float va)
        {
            float v = (va - .5f) * 2 + .06f, a = Mathf.Abs(x), yol = a + (.70f - .48f * Yum(.62f, .80f, v)) * Yum(.03f, .10f, a) * Mathf.Max(.118f - Mathf.Abs(y), 0);
            return new Vector2((on ? .25f : .75f) + 1.05f * Mathf.Sign(x) * yol, v);
        }
        static int Hucre(Vector2 u) { return u.y > .5f ? -1 : Mathf.FloorToInt((u.x - .5f) * 12); }   // -1 gövde paneli, 0 kol, 2 koyu, 3 kol ağzı
        static Vector3[] Yerel(Mesh m, Matrix4x4 w, Vector3 ileri)   // x karakterin sağı, y önü, z yukarı
        {
            var v = m.vertices; Vector3 yan = Vector3.Cross(Vector3.up, ileri); for (int i = 0; i < v.Length; i++) { var p = w.MultiplyPoint3x4(v[i]); v[i] = new Vector3(Vector3.Dot(p, yan), Vector3.Dot(p, ileri), p.y); } return v;
        }
        static Olcu GovdeOlc(Mesh m, Matrix4x4 w, Vector3 ileri)
        {
            var p = Yerel(m, w, ileri); var u = m.uv; var o = new Olcu(); if (u.Length != p.Length) return o; double xx = 0, xu = 0, n = 0, z = 0, zz = 0, h = 0, zh = 0; float on = float.MaxValue, ar = float.MinValue;
            for (int i = 0; i < p.Length; i++)
            {
                if (Hucre(u[i]) >= 0) continue; bool f = u[i].x < .5f; float x = u[i].x - (f ? .25f : .75f); xx += p[i].x * p[i].x; xu += x * p[i].x; n++; z += p[i].z; zz += p[i].z * p[i].z; h += u[i].y; zh += p[i].z * u[i].y;
                if (f) on = Mathf.Min(on, p[i].y); else ar = Mathf.Max(ar, p[i].y);
            }
            if (n < 8 || xx < 1e-9) return o; o.var = true; o.k = (float)(xu / xx) / 1.05f; o.yc = (on + ar) / 2; o.za = (float)((n * zh - z * h) / (n * zz - z * z)); o.zb = (float)((h - o.za * z) / n); return o;
        }
        static void SprintUv(Mesh m, Matrix4x4 w, Vector3 ileri, Olcu o, bool kolluk)
        {
            var p = Yerel(m, w, ileri); var u = m.uv; if (u.Length != p.Length) return; var r = new Vector2[p.Length];
            // kolun ekseni: omuz dikişi (hücrede en alt v) → kol ağzı (en üst v); fitil dikiş ucunda, astar kol ağzında
            Vector3 A = Vector3.zero, B = Vector3.zero; float v0 = 9, v1 = -9; int na = 0, nb = 0;
            if (kolluk)
            {
                for (int i = 0; i < p.Length; i++) if (Hucre(u[i]) == 0) { v0 = Mathf.Min(v0, u[i].y); v1 = Mathf.Max(v1, u[i].y); }
                for (int i = 0; i < p.Length; i++) if (Hucre(u[i]) == 0 && p[i].x > 0) { if (u[i].y < v0 + 2e-4f) { A += p[i]; na++; } else if (u[i].y > v1 - 2e-4f) { B += p[i]; nb++; } }
                if (na > 0 && nb > 0) { A /= na; B = B / nb - A; B /= Mathf.Max(1e-9f, B.sqrMagnitude); } else kolluk = false;
            }
            for (int i = 0; i < p.Length; i++)
            {
                int h = Hucre(u[i]); float s = p[i].x > 0 ? .012f : .512f;
                if (h < 0) { bool on = u[i].x < .5f; r[i] = GovdeUv(on, (u[i].x - (on ? .25f : .75f)) / 1.05f, (p[i].y - o.yc) * o.k, u[i].y); }
                else if (h == 0) r[i] = new Vector2(s + (u[i].x - .5039f) / .0752f * .46f, .018f + (u[i].y - .0039f) / .0342f * .100f);
                else if (h == 3) r[i] = new Vector2(s + (u[i].x - .7529f) / .0752f * .46f, .124f + (u[i].y - .0518f) / .0273f * .026f);
                else if (kolluk && Vector3.Dot(new Vector3(Mathf.Abs(p[i].x), p[i].y, p[i].z) - A, B) < .55f) r[i] = GovdeUv(p[i].y > o.yc, p[i].x * o.k, (p[i].y - o.yc) * o.k, p[i].z * o.za + o.zb);
                else r[i] = BIYE;
            }
            m.uv2 = r;
        }
        // Sırt biyeleri (oy_govde'de, atlasın koyu hücresinde, tek yanda kalan bağlı parça; yaka iki yana uzanır): UV2 = gövde paneli, üçgenleri
        // ağın sonuna ikinci kez, ayrı alt ağ olarak eklenir. Desensiz formada figürün malzeme sayısı bu alt ağa yetmez, çizilmez (görünüş ve
        // çizim sayısı aynı); desenli formada PlayerView ona formanın malzemesini verir ve biye altındaki deseni sürdürür. İçe aktarımda
        // yapılır: oyuncuda ağlar okunamaz (r594: "Not allowed to access uv2", isReadable kapalı).
        static int BiyeUv(Mesh m, Matrix4x4 w, Vector3 ileri, Olcu o)
        {
            var p = Yerel(m, w, ileri); var u = m.uv; if (u.Length != p.Length) return 0; var b = new int[p.Length]; for (int i = 0; i < b.Length; i++) b[i] = i;
            int Bul(int i) { while (b[i] != i) i = b[i] = b[b[i]]; return i; }
            bool Koyu(int i) { return Hucre(u[i]) == 2 && u[i].y < 1 / 12f; }
            var yer = new System.Collections.Generic.Dictionary<Vector3, int>();   // normal dikişinde ayrılan köşeler aynı parça sayılsın
            for (int i = 0; i < p.Length; i++) if (Koyu(i)) { int k; if (yer.TryGetValue(p[i], out k)) b[Bul(i)] = Bul(k); else yer[p[i]] = i; }
            var t = m.triangles; for (int i = 0; i < t.Length; i += 3) if (Koyu(t[i]) && Koyu(t[i + 1]) && Koyu(t[i + 2])) { b[Bul(t[i])] = Bul(t[i + 1]); b[Bul(t[i + 1])] = Bul(t[i + 2]); }
            var kutu = new System.Collections.Generic.Dictionary<int, Bounds>(); for (int i = 0; i < p.Length; i++) if (Koyu(i)) { int k = Bul(i); Bounds q; if (kutu.TryGetValue(k, out q)) q.Encapsulate(p[i]); else q = new Bounds(p[i], Vector3.zero); kutu[k] = q; }
            var r = new Vector2[p.Length]; int say = 0;
            for (int i = 0; i < p.Length; i++)
            {
                r[i] = new Vector2(-1, -1); if (!Koyu(i)) continue; var q = kutu[Bul(i)]; if (q.min.x * q.max.x <= 0 || q.center.y > o.yc || q.size.z * o.k < .06f) continue;
                r[i] = GovdeUv(false, p[i].x * o.k, (p[i].y - o.yc) * o.k, p[i].z * o.za + o.zb); say++;
            }
            if (say == 0) return 0; m.uv2 = r; var bt = new System.Collections.Generic.List<int>(); for (int i = 0; i < t.Length; i += 3) if (r[t[i]].x >= 0 && r[t[i + 1]].x >= 0 && r[t[i + 2]].x >= 0) { bt.Add(t[i]); bt.Add(t[i + 1]); bt.Add(t[i + 2]); }
            m.subMeshCount++; m.SetTriangles(bt.ToArray(), m.subMeshCount - 1, false); return say;
        }
        // Kedi, tavşan, panda ve robotun tişörtü (tool/karakter/maskot2) yerleşimi UV0'da hazır getirir: panel, kol ve yan dikiş ağda kurulur.
        static bool DesenHazir(Mesh m) { var u = m.uv; if (u.Length != m.vertexCount) return false; foreach (var q in u) if (q.y > .5f) { m.uv2 = u; return true; } return false; }
        static void MaskotUv(SkinnedMeshRenderer sk, Vector3 ileri)
        {
            var m = sk.sharedMesh; var p = Yerel(m, sk.transform.localToWorldMatrix, ileri); var bw = m.boneWeights; var kemik = sk.bones; int n = p.Length; var gov = new bool[n]; Vector3 mn = Vector3.positiveInfinity, mx = Vector3.negativeInfinity;
            for (int i = 0; i < n; i++)
            {   // eldiven (el ve kol kemiği) desen almaz
                string k = bw.Length == n && bw[i].boneIndex0 < kemik.Length && kemik[bw[i].boneIndex0] != null ? kemik[bw[i].boneIndex0].name.ToLowerInvariant() : "spine";
                gov[i] = k.Contains("spine") || k.Contains("clav") || k.Contains("neck") || k.Contains("pelvis") || k.Contains("hips"); if (gov[i]) { mn = Vector3.Min(mn, p[i]); mx = Vector3.Max(mx, p[i]); }
            }
            Vector3 c = (mn + mx) / 2, y = (mx - mn) / 2; var uv = new System.Collections.Generic.List<Vector2>(); var kay = new System.Collections.Generic.List<int>(); var ek = new System.Collections.Generic.Dictionary<int, int>();
            Vector2 Uv(int i, bool on)
            {
                if (!gov[i]) return DUZ;
                float x = (p[i].x - c.x) / Mathf.Max(1e-5f, y.x), d = (p[i].y - c.y) / Mathf.Max(1e-5f, y.y), a = Mathf.Min(Mathf.Atan2(Mathf.Abs(x), on ? Mathf.Max(d, 0) : Mathf.Max(-d, 0)) / (Mathf.PI / 2), 1), h = (p[i].z - mn.z) / Mathf.Max(1e-5f, mx.z - mn.z);
                float z = .440f + (h - .30f) / .48f * .160f;   // görünen kuşak (h .30–.78) desenin göğüs bölümünü gösterir
                float v = Mathf.Clamp((1.37f * z + .02f - .5f) * 2 + .06f, .19f, .96f), en = Mathf.Lerp(.21f, .165f, Yum(.50f, .62f, v));   // kol oyuğunun hizasında panel daralır: oyuğun kenarı kuşağın yanına düşmesin
                return new Vector2((on ? .25f : .75f) + Mathf.Sign(x) * a * en, v);
            }
            // İlk kullanan yüz köşenin panelini belirler; öteki panelden de kullanılan yan köşe ağın sonuna eklenir. Ağ Clear edilmez: okunamaz
            // ağda Clear'dan sonra yazma reddediliyor, kuşak ve eldiven boş kalıyordu (r594). Ekleme tutmazsa kuşak yerinde kalır, yalnız yan dikiş bölünmez.
            var yon = new int[n]; var alt = new int[m.subMeshCount][];
            for (int i = 0; i < n; i++) { kay.Add(i); uv.Add(Uv(i, p[i].y > c.y)); }
            for (int s = 0; s < alt.Length; s++)
            {
                var t = alt[s] = m.GetTriangles(s);
                for (int i = 0; i < t.Length; i += 3)
                {
                    bool on = p[t[i]].y + p[t[i + 1]].y + p[t[i + 2]].y > c.y * 3; int yn = on ? 1 : 2;
                    for (int j = 0; j < 3; j++)
                    {
                        int q = t[i + j]; if (!gov[q]) continue; if (yon[q] == 0) { yon[q] = yn; uv[q] = Uv(q, on); }
                        if (yon[q] == yn) continue; int e; if (!ek.TryGetValue(q, out e)) { e = kay.Count; ek[q] = e; kay.Add(q); uv.Add(Uv(q, on)); } t[i + j] = e;
                    }
                }
            }
            m.uv2 = uv.GetRange(0, n).ToArray(); if (kay.Count == n) return;
            var v = Al(m.vertices, kay); var nr = Al(m.normals, kay); var tg = Al(m.tangents, kay); var u0 = Al(m.uv, kay); var w4 = Al(bw, kay);
            m.vertices = v; if (m.vertexCount != kay.Count) { Debug.LogError("Birdie Smash: maskot kuşağı bölünemedi " + sk.name + " · " + m.vertexCount + "/" + kay.Count); return; }
            if (nr != null) m.normals = nr; if (tg != null) m.tangents = tg; if (u0 != null) m.uv = u0; m.uv2 = uv.ToArray(); if (w4 != null) m.boneWeights = w4;
            for (int s = 0; s < alt.Length; s++) m.SetTriangles(alt[s], s, false);
            Debug.Log("Birdie Smash: maskot kuşağı " + sk.name + " · " + n + " + " + ek.Count + " köşe");
        }
        static T[] Al<T>(T[] a, System.Collections.Generic.List<int> no) { if (a == null || a.Length == 0) return null; var o = new T[no.Count]; for (int i = 0; i < o.Length; i++) o[i] = a[no[i]]; return o; }
        // Çenenin altındaki açık leke (2026-12-23): boyun ayrı ağ, başın altına girerken normali dışa bakıyor, çene altı ise aşağı bakıyor; aynı yerde
        // iki ayrı ışık tırtıklı bir sınır çiziyordu. Başın içinde ve dışına BOYUN_PAY'a kadar olan boyun köşeleri en yakın baş normaline yumuşar. Yalnız normal değişir.
        const float BOYUN_PAY = .05f / 1.75f;   // 5 cm oyunda; model 1 birim boyunda
        static void BoyunIsik(GameObject g)
        {
            SkinnedMeshRenderer bas = null, govde = null; foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { if (r.name == "sp_yuz__deri") bas = r; else if (r.name == "oy_govde__govde") govde = r; }
            if (bas == null && govde != null && govde.sharedMesh != null && (g.name.StartsWith("oyuncak_guclu") || g.name.StartsWith("oyuncak_uzun"))) { GidiYumusat(g, govde); return; }
            if (bas == null || govde == null || bas.sharedMesh == null || govde.sharedMesh == null) return;
            Matrix4x4 bw = bas.transform.localToWorldMatrix, gw = govde.transform.localToWorldMatrix, gt = govde.transform.worldToLocalMatrix; Vector3[] bv = bas.sharedMesh.vertices, bn = bas.sharedMesh.normals;
            for (int i = 0; i < bv.Length; i++) { bv[i] = bw.MultiplyPoint3x4(bv[i]); bn[i] = bw.MultiplyVector(bn[i]).normalized; }
            var m = govde.sharedMesh; var v = m.vertices; var n = m.normals; var w = m.boneWeights; var k = govde.bones; if (n.Length != v.Length || w.Length != v.Length) return;
            var boyun = new bool[k.Length]; for (int i = 0; i < k.Length; i++) boyun[i] = k[i] != null && (k[i].name == "neck_01" || k[i].name == "head"); int say = 0;
            for (int i = 0; i < v.Length; i++)
            {
                float a = (boyun[w[i].boneIndex0] ? w[i].weight0 : 0) + (boyun[w[i].boneIndex1] ? w[i].weight1 : 0) + (boyun[w[i].boneIndex2] ? w[i].weight2 : 0) + (boyun[w[i].boneIndex3] ? w[i].weight3 : 0); if (a <= .3f) continue;
                Vector3 p = gw.MultiplyPoint3x4(v[i]); int en = 0; float ed = float.MaxValue; for (int j = 0; j < bv.Length; j++) { float d = (bv[j] - p).sqrMagnitude; if (d < ed) { ed = d; en = j; } }
                float u = Mathf.Clamp01(1 - Mathf.Max(0, Vector3.Dot(p - bv[en], bn[en])) / BOYUN_PAY); if (u <= 0) continue; u = u * u * (3 - 2 * u);
                n[i] = gt.MultiplyVector(Vector3.Lerp(gw.MultiplyVector(n[i]).normalized, bn[en], u)).normalized; say++;
            }
            if (say > 0) { m.normals = n; Debug.Log("Birdie Smash: boyun ışığı " + g.name + " · " + say + " köşe"); }
        }
        // Güçlü ve Uzun'da baş ile boyun tek ağ: çene altı aşağı, boyun öne bakıyor, geçiş tek sıra üçgende bitip tırtıklı bir çizgi çiziyordu.
        // Baş–boyun birleşmesinden GIDI_PAY'a kadar olan köşelerin normali çevresinin ortalamasına yumuşar. Yaka ve biye ayrı parça, dokunulmaz.
        // Çene kendi ışığını korur: baş ağırlığı GIDI_CENE'den 1'e çıkarken etki söner (r892: Güçlü'nün çene ucu açılıyor, altında yeni leke çıkıyordu).
        const float GIDI_PAY = .06f / 1.75f, GIDI_S = .03f / 1.75f, GIDI_CENE = .4f;
        static void GidiYumusat(GameObject g, SkinnedMeshRenderer govde)
        {
            var m = govde.sharedMesh; var v = m.vertices; var n = m.normals; var w = m.boneWeights; var k = govde.bones; if (n.Length != v.Length || w.Length != v.Length) return; int b0 = -1, b1 = -1; for (int i = 0; i < k.Length; i++) if (k[i] != null) { if (k[i].name == "head") b0 = i; else if (k[i].name == "neck_01") b1 = i; }
            if (b0 < 0 || b1 < 0) return; Matrix4x4 gw = govde.transform.localToWorldMatrix, gt = govde.transform.worldToLocalMatrix; var h = new float[v.Length]; var b = new float[v.Length];
            for (int i = 0; i < v.Length; i++) { v[i] = gw.MultiplyPoint3x4(v[i]); n[i] = gw.MultiplyVector(n[i]).normalized; h[i] = Agirlik(w[i], b0); b[i] = Agirlik(w[i], b1); }
            int say = GidiNormal(v, n, m.triangles, h, b); if (say == 0) return; for (int i = 0; i < n.Length; i++) n[i] = gt.MultiplyVector(n[i]).normalized;
            m.normals = n; Debug.Log("Birdie Smash: gıdı ışığı " + g.name + " · " + say + " köşe");
        }
        static float Agirlik(BoneWeight w, int b) { return (w.boneIndex0 == b ? w.weight0 : 0) + (w.boneIndex1 == b ? w.weight1 : 0) + (w.boneIndex2 == b ? w.weight2 : 0) + (w.boneIndex3 == b ? w.weight3 : 0); }
        static int GidiKok(int[] ata, int x) { while (ata[x] != x) x = ata[x] = ata[ata[x]]; return x; }
        public static int GidiNormal(Vector3[] v, Vector3[] n, int[] t, float[] bas, float[] boyun)   // n yerinde değişir; değişen köşe sayısı
        {
            // aynı yerdeki köşeler (doku dikişi) tek düğüm; bağlı parçalar
            var ilk = new System.Collections.Generic.Dictionary<long, int>(); var dugum = new int[v.Length]; var ata = new int[v.Length];
            for (int i = 0; i < v.Length; i++) { ata[i] = i; long a = ((long)Mathf.RoundToInt(v[i].x * 1e5f) + 1000000) * 4000037L * 4000037L + ((long)Mathf.RoundToInt(v[i].y * 1e5f) + 1000000) * 4000037L + Mathf.RoundToInt(v[i].z * 1e5f) + 1000000; int d; if (!ilk.TryGetValue(a, out d)) ilk[a] = d = i; dugum[i] = d; }
            for (int i = 0; i < t.Length; i += 3) for (int j = 1; j < 3; j++) ata[GidiKok(ata, dugum[t[i + j]])] = GidiKok(ata, dugum[t[i]]);
            var say = new System.Collections.Generic.Dictionary<int, int>(); int en = -1; for (int i = 0; i < v.Length; i++) if (dugum[i] == i && bas[i] > .1f && boyun[i] > .1f) { int r = GidiKok(ata, i), c; say.TryGetValue(r, out c); say[r] = c + 1; if (en < 0 || c + 1 > say[en]) en = r; }
            if (en < 0) return 0; var aday = new System.Collections.Generic.List<int>(); var ek = new System.Collections.Generic.List<int>(); var top = new Vector3[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                if (GidiKok(ata, dugum[i]) != en || bas[i] + boyun[i] <= .3f) continue; top[dugum[i]] += n[i];
                if (dugum[i] == i) { aday.Add(i); if (bas[i] > .1f && boyun[i] > .1f) ek.Add(i); }
            }
            var yeni = new System.Collections.Generic.Dictionary<int, Vector3>(); foreach (int i in aday) top[i] = top[i].normalized;
            foreach (int i in aday)
            {
                float d2 = float.MaxValue; foreach (int j in ek) d2 = Mathf.Min(d2, (v[j] - v[i]).sqrMagnitude); float u = Mathf.Clamp01(1 - Mathf.Sqrt(d2) / GIDI_PAY); if (u <= 0) continue; u = u * u * (3 - 2 * u); float c = Mathf.Clamp01((bas[i] - GIDI_CENE) / (1 - GIDI_CENE)); u *= 1 - c * c * (3 - 2 * c); if (u <= 0) continue; Vector3 o = Vector3.zero;
                foreach (int j in aday) { float d = (v[j] - v[i]).sqrMagnitude; if (d < 9 * GIDI_S * GIDI_S) o += top[j] * Mathf.Exp(-d / (2 * GIDI_S * GIDI_S)); }
                yeni[i] = Vector3.Lerp(top[i], o.normalized, u).normalized;
            }
            for (int i = 0; i < v.Length; i++) { Vector3 o; if (yeni.TryGetValue(dugum[i], out o)) n[i] = o; }
            return yeni.Count;
        }
        // Hamamböceğinin sırtındaki kanat kılıfı (iki sert levha, leğene bağlı) gövde geriye yaslanınca pelerinin içinden çıkıyordu. "kabuk_ic" anahtarı kılıfın
        // köşelerini karnın eksenine toplar; karın kapalı bir ağ olduğu için arkada boşluk kalmaz. SirtAg.Kur pelerin takılınca açar. Renk paleti: karın 2., kılıf 4. göz.
        // Önizleme ve ölçüm: tool/karakter/sirt/kabuk.py (aynı hesap).
        static void KabukIc(SkinnedMeshRenderer r)
        {
            var m = r.sharedMesh; var v = m.vertices; var uv = m.uv; var bw = m.boneWeights; var bp = m.bindposes; var ke = r.bones; if (uv.Length != v.Length || bw.Length != v.Length || bp.Length != ke.Length) return;
            var govde = new bool[ke.Length]; Vector3 bas = Vector3.zero, legen = Vector3.zero;
            for (int i = 0; i < ke.Length; i++) { if (ke[i] == null) continue; string n = ke[i].name.ToLowerInvariant(); var y = bp[i].inverse.MultiplyPoint3x4(Vector3.zero); if (n == "head") bas = y; if (n == "pelvis") legen = y; govde[i] = n == "pelvis" || n.StartsWith("spine"); }
            var up = (bas - legen).normalized; if (up.sqrMagnitude < .5f) { Debug.LogWarning("Birdie Smash: hamamböceğinde baş ya da leğen kemiği yok"); return; }
            var karin = new System.Collections.Generic.List<int>(); var kilif = new System.Collections.Generic.List<int>(); float lo = 1e9f, hi = -1e9f;
            for (int i = 0; i < v.Length; i++)
            {
                if (!govde[bw[i].boneIndex0]) continue; if (Mathf.Abs(uv[i].x - .4375f) < .04f) kilif.Add(i); if (Mathf.Abs(uv[i].x - .1875f) >= .04f) continue;
                karin.Add(i); float h = Vector3.Dot(v[i], up); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h);
            }
            float boy = hi - lo; if (karin.Count == 0 || kilif.Count == 0) { Debug.LogWarning("Birdie Smash: hamamböceğinde karın ya da kılıf bulunamadı"); return; }
            var d = new Vector3[v.Length];
            foreach (int i in kilif)
            {
                float h = Mathf.Clamp(Vector3.Dot(v[i], up), lo + .25f * boy, hi - .20f * boy); var o = Vector3.zero; int n = 0;
                foreach (int j in karin) if (Mathf.Abs(Vector3.Dot(v[j], up) - h) < .12f * boy) { o += v[j]; n++; }
                if (n == 0) return; o /= n; d[i] = o + up * (h - Vector3.Dot(o, up)) - v[i];
            }
            m.AddBlendShapeFrame("kabuk_ic", 100, d, null, null); Debug.Log("Birdie Smash: kabuk_ic · " + kilif.Count + " kılıf, " + karin.Count + " karın köşesi");
        }

        // Ağ sıkıştırması (meshCompression Low) kemik ağırlığını 1/31 adımla saklar: büyükten küçüğe aşağı yuvarlar, artanı (3/31'e kadar) en küçük
        // ağırlığa verir. Binde birlik bir pay %10 olabiliyor, köşe omuzda 4 cm'ye kadar kayıyordu (2026-12-24, r974'te pişmiş ağla ölçüldü; dört kemik
        // çizilen kalitede tişört omuzda kırışıyor, yakanın üstünde deri tırtıklı duruyordu). Burada ağırlıklar en yakın 1/31'e yuvarlanır, sıkıştırma
        // onları olduğu gibi saklar. Köşe, üçgen ve dosya boyu değişmez.
        const int AGIRLIK_ADIM = 31;
        static void AgirlikYuvarla(Mesh m)
        {
            var bw = m.boneWeights; if (bw.Length == 0 || bw.Length != m.vertexCount) return; var w = new float[4]; var n = new int[4];
            for (int i = 0; i < bw.Length; i++)
            {
                var b = bw[i]; w[0] = b.weight0; w[1] = b.weight1; w[2] = b.weight2; w[3] = b.weight3; if (w[1] <= 0) continue;
                float top = 0; for (int k = 0; k < 4; k++) { if (w[k] < .001f) w[k] = 0; top += w[k]; } if (top <= 0) continue;
                int kalan = AGIRLIK_ADIM; for (int k = 0; k < 4; k++) { w[k] = w[k] / top * AGIRLIK_ADIM; n[k] = Mathf.FloorToInt(w[k] + 1e-4f); w[k] -= n[k]; kalan -= n[k]; }
                for (; kalan > 0; kalan--) { int e = 0; for (int k = 1; k < 4; k++) if (w[k] > w[e]) e = k; n[e]++; w[e] = -1; }
                int son = 0; float t = 0; for (int k = 0; k < 4; k++) { if (n[k] > 0) son = k; w[k] = n[k] > 0 ? (n[k] + .02f) / AGIRLIK_ADIM : 0; }   // .02: kayan nokta yüzünden bir adım aşağı düşmesin
                for (int k = 0; k < 4; k++) if (k != son) t += w[k]; w[son] = 1 - t;
                b.weight0 = w[0]; b.weight1 = w[1]; b.weight2 = w[2]; b.weight3 = w[3]; bw[i] = b;
            }
            m.boneWeights = bw;
        }
        void OnPostprocessModel(GameObject g)
        {
            if (!Karakter()) return;
            // Ön yönü ayak → parmak kemiğinden, BAĞLANMA pozunda: dosyadaki kemik düğümleri kliplerin ilk karesinde durabiliyor (yeni maskot dosyalarında
            // ayaklar yana dönüktü, desenin önü yana kayıyordu: r712).
            Vector3 ayak = Vector3.zero; int ayakN = 0; var ag = g.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (var r in ag)
            {
                var ke = r.bones; var bp = r.sharedMesh != null ? r.sharedMesh.bindposes : null; if (bp == null || bp.Length != ke.Length) continue;
                for (int i = 0; i < ke.Length; i++)
                {
                    if (ke[i] == null) continue; string n = ke[i].name.ToLowerInvariant(); if (!n.Contains("foot") || n.Contains("ik") || n.Contains("roll")) continue;
                    for (int j = 0; j < ke.Length; j++)
                    {
                        if (ke[j] == null || ke[j].parent != ke[i]) continue; string cn = ke[j].name.ToLowerInvariant(); if (!cn.Contains("toe") && !cn.Contains("ball")) continue;
                        var w = r.transform.localToWorldMatrix; Vector3 d = w.MultiplyPoint3x4(bp[j].inverse.MultiplyPoint3x4(Vector3.zero)) - w.MultiplyPoint3x4(bp[i].inverse.MultiplyPoint3x4(Vector3.zero)); d.y = 0; if (d.sqrMagnitude > 1e-8f) { ayak += d.normalized; ayakN++; } break;
                    }
                }
                if (ayakN > 0) break;
            }
            Vector3 ileri = ayakN > 0 && ayak.sqrMagnitude > 1e-6f ? ayak.normalized : Vector3.back; var olcu = new Olcu(); int forma = 0, biye = 0;
            foreach (var r in ag) if (r.sharedMesh != null && r.name.StartsWith("sp_tisort")) olcu = GovdeOlc(r.sharedMesh, r.transform.localToWorldMatrix, ileri);
            foreach (var r in ag)
            {
                var m = r.sharedMesh; if (m == null || m.vertexCount == 0) continue; var w = r.transform.localToWorldMatrix;
                if (olcu.var && r.name.StartsWith("sp_") && r.name.EndsWith("__forma")) { SprintUv(m, w, ileri, olcu, r.name.StartsWith("sp_kolluk")); forma++; }
                else if (olcu.var && r.name.StartsWith("oy_govde")) biye += BiyeUv(m, w, ileri, olcu);
                else if (r.name.EndsWith("_forma__forma")) { if (!DesenHazir(m)) MaskotUv(r, ileri); forma++; }
                else if (r.name.StartsWith("hb_govde")) KabukIc(r);
            }
            BoyunIsik(g); foreach (var r in ag) if (r.sharedMesh != null) AgirlikYuvarla(r.sharedMesh); UzakUret(g);
            if (forma > 0) Debug.Log("Birdie Smash: desen UV " + Path.GetFileNameWithoutExtension(assetPath) + " · " + forma + " forma ağı · sırt biyesi " + biye + " köşe · ön " + (ayakN > 0 ? "parmak kemiğinden (" + ayakN + ") " + ileri.ToString("F2") : "-Z"));
        }
    }
}
