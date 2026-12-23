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
        public override uint GetVersion() { return 18; }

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
                var m = r.sharedMesh; if (m == null || tam.Contains(m) || m.blendShapeCount > 0 || m.name.Contains("yuz") || r.name.Contains("yuz")) continue; if (!ayriYuz && !r.name.StartsWith("sac_") && BasTasir(r)) continue; var alt = new int[m.subMeshCount][]; int top = 0; for (int s = 0; s < alt.Length; s++) { if (m.GetTopology(s) != MeshTopology.Triangles) { top = 0; break; } alt[s] = m.GetTriangles(s); top += alt[s].Length / 3; }
                if (top < UZAK_EN_AZ) continue;
                var v = m.vertices; var yer = new float[v.Length * 3]; for (int i = 0; i < v.Length; i++) { yer[i * 3] = v[i].x; yer[i * 3 + 1] = v[i].y; yer[i * 3 + 2] = v[i].z; }
                var bw = m.boneWeights; int[] kemik = null; if (bw.Length == v.Length) { kemik = new int[v.Length]; for (int i = 0; i < v.Length; i++) kemik[i] = bw[i].boneIndex0; }
                var yeni = AgSade.Sade(yer, kemik, alt, UZAK_ORAN);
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

        // Forma deseni (2026-11-21, yasin: kıyafet katmanı "önce C, sonra A"): her modelin forma ağı (<önek>_forma__forma) içe aktarımda
        // desen UV'si alır. Oyuncak ve hayvan modellerinde forma düz renkti, UV'si gövde atlasında tek hücreye düşüyordu ve kullanılmıyordu
        // (PlayerView: atlas modelde düz takım rengi); o yüzden UV0 güvenle yeniden yazılır. Eşleme bağlanma pozunda silindirik ve
        // AYNALI: u = |açı| / π (0 = göğüs ortası, 1 = sırt ortası), v = forma yüksekliği (0 bel, 1 yaka). Aynalı olduğu için dikiş
        // yok (sağ ve sol yan aynı u'yu alır, üçgen dokunun boyunca gerilmez); bedeli: desen sağ/sol simetrik olur (sırt numarası gibi
        // yönlü yazı yok, çapraz kuşak V olur). Ön yönü ayak → parmak kemiğinden (aşağıda).
        // Tüycük'ün tüy gövdesi (tc_tuy__forma) desen almaz.
        // Çenenin altındaki açık leke (2026-12-23): boyun ayrı ağ, başın altına girerken normali dışa bakıyor, çene altı ise aşağı bakıyor; aynı yerde
        // iki ayrı ışık tırtıklı bir sınır çiziyordu. Başın içinde ve dışına BOYUN_PAY'a kadar olan boyun köşeleri en yakın baş normaline yumuşar. Yalnız normal değişir.
        const float BOYUN_PAY = .05f / 1.75f;   // 5 cm oyunda; model 1 birim boyunda
        static void BoyunIsik(GameObject g)
        {
            SkinnedMeshRenderer bas = null, govde = null; foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { if (r.name == "sp_yuz__deri") bas = r; else if (r.name == "oy_govde__govde") govde = r; }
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
        void OnPostprocessModel(GameObject g)
        {
            if (!Karakter()) return;
            var formalar = new System.Collections.Generic.List<(Mesh m, Matrix4x4 w)>(); Vector3 ayak = Vector3.zero; int ayakN = 0;
            var uv2Ag = new System.Collections.Generic.HashSet<Mesh>();   // Sprint: atlas UV'si korunur, desen UV'si UV2
            foreach (var r in g.GetComponentsInChildren<Renderer>(true))
            {
                Mesh m = r is SkinnedMeshRenderer sk ? sk.sharedMesh : r.GetComponent<MeshFilter>() != null ? r.GetComponent<MeshFilter>().sharedMesh : null;
                if (m == null) continue; string ad = r.name;
                if (ad.EndsWith("__forma") && ad.Contains("_forma__")) formalar.Add((m, r.transform.localToWorldMatrix));
                else if (ad.EndsWith("__forma") && ad.StartsWith("sp_")) { formalar.Add((m, r.transform.localToWorldMatrix)); uv2Ag.Add(m); }
            }
            // Ön yönü: ayak kemiğinden parmak kemiğine (bağlanma pozunda ayak ucu öndedir). r238/r239: ayakkabı ağı kutusu ölçütü
            // oyuncakta ön ile arkayı ters verdi (ön desenler sırtta), kemik ölçütüne geçildi; kemik yoksa -Z.
            foreach (var t in g.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant(); if (n.Contains("__") || !n.Contains("foot") || n.Contains("ik") || n.Contains("roll")) continue;
                foreach (Transform ch in t) { string cn = ch.name.ToLowerInvariant(); if (cn.Contains("toe") || cn.Contains("ball")) { var d = ch.position - t.position; d.y = 0; if (d.sqrMagnitude > 1e-8f) { ayak += d.normalized; ayakN++; } break; } }
            }
            foreach (var (m, w) in formalar)
            {
                var v = m.vertices; if (v.Length == 0) continue; var p = new Vector3[v.Length]; Vector3 mn = Vector3.positiveInfinity, mx = Vector3.negativeInfinity;
                for (int i = 0; i < v.Length; i++) { p[i] = w.MultiplyPoint3x4(v[i]); mn = Vector3.Min(mn, p[i]); mx = Vector3.Max(mx, p[i]); }
                Vector3 c = (mn + mx) * .5f; Vector3 ileri = ayakN > 0 && ayak.sqrMagnitude > 1e-6f ? ayak.normalized : Vector3.back, yan = Vector3.Cross(Vector3.up, ileri); float h = Mathf.Max(1e-4f, mx.y - mn.y);
                var uv = new Vector2[v.Length];
                for (int i = 0; i < v.Length; i++)
                {
                    Vector3 d = p[i] - c; float a = Mathf.Abs(Mathf.Atan2(Vector3.Dot(d, yan), Vector3.Dot(d, ileri))) / Mathf.PI;
                    uv[i] = new Vector2(a, (p[i].y - mn.y) / h);
                }
                if (uv2Ag.Contains(m)) m.uv2 = uv; else m.uv = uv;
            }
            BoyunIsik(g); UzakUret(g);
            if (formalar.Count > 0) Debug.Log("Birdie Smash: desen UV " + Path.GetFileNameWithoutExtension(assetPath) + " · " + formalar.Count + " forma ağı · ön " + (ayakN > 0 ? "parmak kemiğinden (" + ayakN + ")" : "-Z"));
        }
    }
}
