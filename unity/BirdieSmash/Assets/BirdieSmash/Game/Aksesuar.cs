// Şapka ve yüz aksesuarları (2026-10-30, Soyunma › Görünüm; yasin onayı, öneri artifact 2dg4HEiYCrqaPdwzHKP12S).
// Neden FBX parçası değil: aksesuarlar dört modelin hepsinde (Oyuncak 3B, Gerçekçi, Sade, Tüycük) görünmeli; her model için
// Blender'da ayrı parça oturtmak dört FBX'i yeniden üretmek demek (oyuncak tipi başına ~30 dk). Burada parçalar basit
// geometrilerden (küre, silindir, koni, halka, tüp) Unity'de kurulur ve kafa kemiğine bağlanır; ölçü her modelde aynı
// yoldan gelir: kafa bandı halkası (__bant, dört FBX'te de var, gizliyken de ağı durur) baş çevresini verir. Baş çerçevesi:
// merkez = bant halkasının ortası, yarıçap = halkanın ortalama yatay yarıçapı, yukarı = figürün dikeyi, ileri = bas__ →
// goz__ işareti. Parçalar bu çerçevede birim yarıçaplı başa göre yazılır (alın bandı y=0, tepe ~+0,95, göz ~-0,38).
// Yalnız görünüş: maçta hiçbir hesaba girmez (Core/Kozmetik güç alanını yasaklar).
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public static class Aksesuar
    {
        public static bool Var(string id) { return !string.IsNullOrEmpty(id) && id != "yok"; }
        // 2026-12-22 Court Pop: "sacli" şapka (Vak Vak, Tüy Tacı, Bas Vuruşu) saçın üstüne oturur, saçı kısaltmaz ve gizlemez.
        public static bool SacOrter(string sapka) { if (!Var(sapka)) return false; var o = Kozmetik.Bul(Kozmetik.SAPKA, sapka); return o == null || !o.sacli; }
        // Kendi bıyığı olan yüz eşyası (Noel Baba sakalı) takılıyken ayrı bıyık çizilmez.
        public static bool BiyikOrter(string yuz) { return yuz == "noel_sakal"; }

        // Baş çerçevesini ölçer ve aksesuarları kurar. Dönüş: kök (kafa kemiğinin çocuğu) ya da null.
        // 2026-10-30 r65: BakeMesh yolu baş merkezini modelin ölçeksiz yerel koordinatında verdi (oyuncak: merkez y .83, baş
        // gerçekte ~1,5 m; gerçekçi 1,01): aksesuar gövdenin içinde kaldı, hiçbir karede görünmedi. Şimdi çapa bas__isaret
        // (VekilDuzelt'ten sonra baş kemiğine oturan, kalibrasyonun kullandığı işaret) ve cetvel goz__isaret: Blender'da tam
        // .2 birim önde, aradaki dünya uzaklığı / .2 = model biriminin dünya karşılığı. Bant halkasının işarete göre yeri ve
        // yarıçapı _clips.json "bant" alanından (Blender ölçümü). Alan yoksa eski BakeMesh yolu yedek.
        // sacAks (2026-11-14): saç biçimi baş çerçevesine takılan hazır ağ (karakter.json sac_model[].aks); şapka takılıyken çağıran
        // null verir (saç şapkanın altında kısa kesime döner, PlayerView.Varyant). Saç ve yüz ağlarında SAC_YER rengindeki alt ağ
        // oyuncunun saç rengini alır (SacBoya).
        public static Transform Kur(Transform model, Transform kafa, Vector3 dikey, PlayerView.BantMeta bant, string sapka, string yuz, Color forma, Color? sac, string sacAks = null, string hayvan = null, System.Action<Transform> yeniSac = null, string biyik = null, string sacId = null, float yuzGeri = 0, string tip = null, System.Action<Transform, Transform> oturt = null, System.Func<Transform, Transform> sapkaYer = null, string prefab = null, System.Func<Transform, bool> yeniSapka = null)
        {
            if (model == null || kafa == null || (!Var(sapka) && !Var(yuz) && !Var(biyik) && !Var(sacAks) && !Var(hayvan) && yeniSac == null)) return null;
            Transform bas = null, goz = null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) { if (t.name.StartsWith("bas__")) bas = t; else if (t.name.StartsWith("goz__")) goz = t; }
            Vector3 ileri = bas != null && goz != null ? Vector3.ProjectOnPlane(goz.position - bas.position, dikey) : Vector3.zero;
            if (ileri.sqrMagnitude < 1e-8f) ileri = Vector3.ProjectOnPlane(model.forward, dikey);
            Vector3 c; float r;
            if (bant != null && bas != null && goz != null)
            {
                float s = (goz.position - bas.position).magnitude / .2f;
                c = bas.position + dikey.normalized * bant.dz * s + ileri.normalized * bant.df * s; r = bant.r * s;
            }
            else if (!BantHalkasi(model, dikey, out c, out r)) return null;
            // Elipsoit (BantMeta yan/ust/on/arka): birim baş (yan x, tepe y, ön z) ölçülen başa gerilir, merkez öne/arkaya kayar.
            float yan = 1, ust = 1, on = 1, arka = 1;
            if (bant != null && bant.yan > 0 && bant.ust > 0 && bant.on > 0 && bant.arka > 0) { yan = bant.yan; ust = bant.ust; on = bant.on; arka = bant.arka; }
            c += ileri.normalized * r * (on - arka) * .5f;
            var kok = new GameObject("aksesuar").transform; kok.SetParent(kafa, true);
            kok.position = c; kok.rotation = Quaternion.LookRotation(ileri.normalized, dikey.normalized);
            float ls = kafa.lossyScale.x; kok.localScale = new Vector3(yan, ust, (on + arka) * .5f) * (r / Mathf.Max(1e-5f, ls));
            // Court Pop parçaları milimetresine başa göre modellendi; çerçevenin başa göre kayması ve eğimi (PlayerView.SacOturt) onlarda geri alınır.
            Transform cpk = kok; if (oturt != null && !Var(hayvan)) { cpk = new GameObject("cp_yer").transform; cpk.SetParent(kok, false); oturt(cpk, kok); }
            if (yeniSac != null) yeniSac(kok);   // tel dokulu saç (2026-12-22, SacAg)
            else if (Var(sacAks)) HazirAg(sacAks.StartsWith("cp_") ? cpk : kok, sacAks);
            // Hayvan tipi (2026-11-15; karakter.json tipler[].aks, tool/karakter/ozel_aksesuar.py HAYVAN): başı tümden örten kafa + kulak.
            // Kulak şapkanın altında kalır (şapka takılıyken kurulmaz). Hayvan kafası saçlı baştan geniş (yan 1,46'ya karşı 1,10) ama aynı
            // yükseklikte: şapka yalnız ende ve derinlikte büyür, tepeye aynı yerden oturur. Yüz eşyası insan yüzüne göre çizildi (göz hizası
            // z ≈ 1,0); hayvan yüzü .4 önde ve aşağı doğru geri kaçıyor, bu yüzden öne taşınır ve göz hizası çevresinde 15° yatırılır.
            Transform sk = kok, yk = kok;
            if (Var(hayvan))
            {
                HazirAg(kok, hayvan + "_kafa"); if (!Var(sapka)) HazirAg(kok, hayvan + "_kulak");
                sk = new GameObject("hv_sapka").transform; sk.SetParent(kok, false); sk.localScale = new Vector3(1.28f, 1f, 1.26f);
                yk = new GameObject("hv_yuz").transform; yk.SetParent(kok, false);
                var dn = Quaternion.Euler(15f, 0f, 0f); var eksen = new Vector3(0f, -.4f, 1.41f);
                yk.localRotation = dn; yk.localPosition = dn * (new Vector3(0f, 0f, .40f) - eksen) + eksen;
            }
            if (Var(sapka) && (yeniSapka == null || Var(hayvan) || !yeniSapka(cpk)))   // yenilenen şapkayı SapkaAg çizer (2026-12-23)
            {
                var so = Kozmetik.Bul(Kozmetik.SAPKA, sapka); if (cpk == kok && sapkaYer != null && !Var(hayvan)) sk = sapkaYer(kok);   // maskot: kendi baş yüzeyine (SapkaOturus.Maskot, 2026-12-23)
                else if (so != null && so.sacli && !Var(hayvan)) sk = cpk;
                if (so != null && so.sacli && sapka != "cp_bas")
                {   // saçın ölçülmüş tepesine (karakter.json sac_model[].tepe; hayvan başında ve saçsız modelde kazıtılmış baş)
                    var se = Var(hayvan) ? null : Kozmetik.Bul(Kozmetik.SAC, sacId); if (se == null || se.tepe == null) se = Kozmetik.Bul(Kozmetik.SAC, "kel");
                    var tk = new GameObject("tepe").transform; tk.SetParent(sk, false); if (se != null && se.tepe != null) { float ty; if (tip == null || se.tepeTip == null || !se.tepeTip.TryGetValue(tip, out ty)) ty = se.tepe[1]; tk.localPosition = new Vector3(se.tepe[0], ty, se.tepe[2]); }
                    sk = tk;
                }
                else if (sapkaYer != null && cpk != kok && (so == null || !so.sacli)) sk = sapkaYer(cpk);   // öbür şapkalar: insan başında başın gerçek yerine ve saçın üstüne (SapkaOturus)
                Sapka(sk, sapka, forma);
            }
            // Court Pop gözlük ve bıyıkları Sprint'in yüzüne göre ölçüldü; yüzü daha geride olan tipte (yuzGeri) o kadar geri alınır.
            var yc = Var(hayvan) ? yk : cpk; if (yuzGeri != 0) { yc = new GameObject("yuz_geri").transform; yc.SetParent(Var(hayvan) ? yk : cpk, false); yc.localPosition = new Vector3(0, 0, -yuzGeri); }
            // Uzun tipin ağzı daha aşağıda ve önde (2026-12-22, tool/karakter/court_pop ile dört tipte çizilip ölçüldü): bıyık yanakta kalmasın.
            var bc = yc; if (tip == "uzun" && !Var(hayvan)) { bc = new GameObject("biyik_yer").transform; bc.SetParent(yc, false); bc.localPosition = new Vector3(0, -.16f, .05f); }
            // Maskotun yuvarlak yüzü insanınkinden önde: bıyık .04–.10 (birim baş) içeride kalıp görünmüyordu (2026-12-23, kare r866); Sprint'teki kadar öne alınır.
            else if (tip == "maskot" && !Var(hayvan)) { bc = new GameObject("biyik_yer").transform; bc.SetParent(yc, false); bc.localPosition = new Vector3(0, 0, .16f); }
            // 2026-12-22 yenilenen yüz ürünleri (YuzAg): kendi yerini ve bedene uyumunu taşır; çerçevenin eşit olmayan ölçeği dışında, ortak kökte.
            Transform ortak = null; System.Func<string, bool> yeniYuz = id =>
            {
                if (!YuzAg.Var(id)) return false; if (ortak == null) { ortak = new GameObject("aksesuarlar").transform; ortak.SetParent(kafa, false); }
                return YuzAg.Kur(model, kafa, ortak, ileri, dikey, id, Var(hayvan) ? null : prefab, forma, sac, yk);
            };
            if (Var(biyik) && !BiyikOrter(yuz) && !yeniYuz(biyik)) Yuz(biyik.StartsWith("cp_") ? bc : yk, biyik, forma, on > 1);
            if (Var(yuz) && !yeniYuz(yuz)) Yuz(yuz.StartsWith("cp_") ? yc : yk, yuz, forma, on > 1);   // elipsoit oranı yalnız Oyuncak'larda: tombul yüz, öne çıkan dudak
            if (sac.HasValue) SacBoya(kok, sac.Value);
            if (ortak != null) { kok.SetParent(ortak, false); kok = ortak; }
            foreach (var rd in kok.GetComponentsInChildren<Renderer>()) rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return kok;
        }

        // Saç rengi (2026-11-14): ozel_aksesuar.py saç kabuğunu, kaşı ve sakalı SAC_YER (#5a3a24) ile yazar; oyuncu bir saç rengi
        // seçtiyse (null = "Modelin rengi": kahve kalır) o alt ağın malzemesi o renkle değişir. Paylaşılan önbellek malzemesine
        // dokunulmaz, yeni malzeme bu figüründür (PlayerView.Sil temizler).
        static readonly Color32 SAC_YER = new Color32(0x5a, 0x3a, 0x24, 255);
        static void SacBoya(Transform kok, Color sac)
        {
            Material yeni = null;
            foreach (var rd in kok.GetComponentsInChildren<MeshRenderer>())
            {
                var ms = rd.sharedMaterials; bool d = false;
                for (int i = 0; i < ms.Length; i++)
                {
                    if (ms[i] == null || ms[i].name.StartsWith("dolap_sac")) continue; Color32 c = ms[i].color;
                    if (Mathf.Abs(c.r - SAC_YER.r) > 2 || Mathf.Abs(c.g - SAC_YER.g) > 2 || Mathf.Abs(c.b - SAC_YER.b) > 2) continue;
                    if (yeni == null) yeni = Mat(sac, .2f);
                    ms[i] = yeni; d = true;
                }
                if (d) rd.sharedMaterials = ms;
            }
        }

        // Bant halkası: deri ağı o anki pozla pişirilir (BakeMesh), dünya noktalarına çevrilir; merkez ortalama, yarıçap dikeye
        // dik düzlemdeki ortalama uzaklık. Bant gizli olsa da (bant takılı değil) ağ okunur.
        static bool BantHalkasi(Transform model, Vector3 dikey, out Vector3 c, out float r)
        {
            c = Vector3.zero; r = 0; var pts = new List<Vector3>();
            foreach (var rd in model.GetComponentsInChildren<Renderer>(true))
            {
                if (PlayerView.Etiket(rd.gameObject.name) != "bant") continue;
                var t = rd.transform; Mesh m = null;
                var sk = rd as SkinnedMeshRenderer;
                if (sk != null && sk.sharedMesh != null) { m = new Mesh(); sk.BakeMesh(m, true); var M = Matrix4x4.TRS(t.position, t.rotation, Vector3.one); foreach (var v in m.vertices) pts.Add(M.MultiplyPoint3x4(v)); Object.Destroy(m); }
                else { var mf = rd.GetComponent<MeshFilter>(); if (mf != null && mf.sharedMesh != null) foreach (var v in mf.sharedMesh.vertices) pts.Add(t.TransformPoint(v)); }
            }
            if (pts.Count < 8) return false;
            foreach (var p in pts) c += p; c /= pts.Count;
            foreach (var p in pts) r += Vector3.ProjectOnPlane(p - c, dikey).magnitude; r /= pts.Count;
            return r > 1e-4f;
        }

        // ---- Mimik parçaları (2026-11-20, yasin: "kışkırtıcı mimikler eklenebilir"; PlayerView.MimikPoz sürer) ----
        // Yüzler sabit ağ olduğundan mimik baş çerçevesine (Kur ile aynı: bas/goz işaretleri + bant ölçüsü, birim baş: yan x, tepe y,
        // ön z) takılan dil ve iki kaşla verilir. Ağız ve göz yeri modelden modele değişir; ölçüler üretim betiklerindeki yüz
        // geometrisinden (tool/karakter/maskot.py BAS_C/BAS_R/BANT_Z, tuycuk.py GZ; Oyuncak için Yuz() içindeki bıyık ölçümü)
        // birim başa çevrildi. Oyuncak'ın kendi kaşı var (çift kaş olmasın: yalnız dil); robotun vizöründe kaş okunmaz (yalnız dil).
        // Üç ilkel, sevinç dışında kapalı; yeni doku ya da ağ dosyası yok (uygulama boyutu değişmez).
        public class MimikSet { public YuzSet yuz; public Transform kok, dil; public readonly Transform[] kas = new Transform[2]; public Vector3 agiz, kasYer, elMerkez, elR; }   // elR > 0: baş elipsoidi (birim baş), kaş kalkarken alın yüzeyini izler
        static readonly Color DIL_RENK = new Color(.94f, .41f, .54f), KAS_RENK = new Color(.17f, .14f, .19f);
        public static MimikSet MimikKur(Transform model, Transform kafa, Vector3 dikey, PlayerView.BantMeta bant, string modelAd, string prefabAd = null)
        {
            if (model == null || kafa == null || bant == null) return null;
            Transform bas = null, goz = null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) { if (t.name.StartsWith("bas__")) bas = t; else if (t.name.StartsWith("goz__")) goz = t; }
            if (bas == null || goz == null) return null;
            // Tüycük'ün yüzü gövde ağına bağlı, baş kemiği dönünce parçalar yüzden ayrılıyor (r215: dil gözün yanında): onda mimik yok.
            if (modelAd == "tuycuk") return null;
            Vector3 ileri = Vector3.ProjectOnPlane(goz.position - bas.position, dikey);
            if (ileri.sqrMagnitude < 1e-8f) ileri = Vector3.ProjectOnPlane(model.forward, dikey);
            float s = (goz.position - bas.position).magnitude / .2f, r = bant.r * s;
            Vector3 c = bas.position + dikey.normalized * bant.dz * s + ileri.normalized * bant.df * s;
            float yan = 1, ust = 1, on = 1, arka = 1;
            if (bant.yan > 0 && bant.ust > 0 && bant.on > 0 && bant.arka > 0) { yan = bant.yan; ust = bant.ust; on = bant.on; arka = bant.arka; }
            c += ileri.normalized * r * (on - arka) * .5f;
            var m = new MimikSet(); bool kasVar = false; string ad = modelAd ?? "";
            // r215: maskot kaşları görünmedi (alın yüzeyine gömülü kaldı): öne alındı ve kalınlaştırıldı; robotta dil ışıklı ağzın hizasına indi.
            // r216: kaşlar etkin ama görünmüyordu: Capsule ilkeli build'de çizilmiyor (dil Sphere, o çiziliyor). Kaş da uzatılmış küre oldu.
            // Maskot alnı dik kıvrılıyor (y .06'da yüzey z .78, y .22'de .63): sabit z kaşı ya gömüyor ya havada bırakıyordu, yüzeyden hesaplanır.
            if (ad == "kedi" || ad == "tavsan" || ad == "panda") { m.agiz = new Vector3(0, -.80f, 1.03f); m.kasYer = new Vector3(.45f, .06f, .78f); m.elMerkez = new Vector3(0, -.5325f, 0); m.elR = new Vector3(1.183f, 1.036f, 1.095f); kasVar = true; }
            else if (ad == "robot") m.agiz = new Vector3(0, -1.12f, .98f);
            else if (ad.StartsWith("hamambocegi")) { m.agiz = new Vector3(0, -1.13f, 1.28f); m.kasYer = new Vector3(.59f, .10f, 1.13f); kasVar = true; }   // şiş göz küresinin üst önü
            else if (prefabAd == "oyuncak") m.agiz = new Vector3(0, -.89f, 1.12f);
            else if (prefabAd == "oyuncak_kadin") m.agiz = new Vector3(0, -.89f, 1.07f);   // Sprint kadın: yüz 6–7 mm geride   // Sprint ağzı (2026-12-21, r471–r479 yakın planlarından)
            else m.agiz = new Vector3(0, -1.0f, .96f);
            // r217: kaşlar üç kare turunda da görünmedi (etkin, ölçüsü doğru, yeri hesapla alın yüzeyinde; neden bulunamadı). Görülmeden
            // doğrulanamayan parça gönderilmez: kaş kapalı, dil açık. Kaş kodu duruyor; açmak için bu satırı kaldır ve kare turunda doğrula.
            kasVar = false;
            m.kok = new GameObject("mimik").transform; m.kok.SetParent(kafa, true);
            m.kok.position = c; m.kok.rotation = Quaternion.LookRotation(ileri.normalized, dikey.normalized);
            m.kok.localScale = new Vector3(yan, ust, (on + arka) * .5f) * (r / Mathf.Max(1e-5f, kafa.lossyScale.x));
            m.dil = P(PrimitiveType.Sphere, m.kok, m.agiz, new Vector3(.2f, .07f, .01f), Mat(DIL_RENK, .45f)).transform;
            if (kasVar) for (int i = 0; i < 2; i++) m.kas[i] = P(PrimitiveType.Sphere, m.kok, new Vector3((i == 0 ? -1 : 1) * m.kasYer.x, m.kasYer.y, m.kasYer.z), new Vector3(.36f, .09f, .09f), Mat(KAS_RENK, .1f)).transform;
            foreach (var rd in m.kok.GetComponentsInChildren<Renderer>()) rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;   // yüzde gölge lekesi olmasın
            m.kok.gameObject.SetActive(false);
            m.yuz = YuzKur(m.kok, string.IsNullOrEmpty(prefabAd) ? ad : prefabAd, m.agiz, model);   // tip başına göz yeri (oyuncak_kadin…)
            return m;
        }

        // ---- Göz kapağı ve ağız (2026-12-19, yasin: gelişim belgesi #3 "göz kırpsın; kaybedilen sayıda yüz buruşturma, smaçta efor
        // yüzü") ----
        // Gözler gövde ağının içinde (ayrı göz ağı ya da kemik yok; eklemek on bir FBX'i yeniden kurmak ve boyutu büyütmek demekti).
        // Kapak, gözün önünde ten/kürk renginde yassı bir elipsoit: üst kenarı gözün üstünde sabit, aşağı inerek gözü örter (k 0
        // açık, 1 kapalı). Kapalıyken alt kenarında koyu kirpik çizgisi. Ağız aynı çerçevede, dilin kökünde koyu bir oval (efor: "Haa"
        // açık ağız, buruşma: yassı geniş). Yerler Blender'da ölçüldü (FBX + atlas, boşta pozu, bu çerçevede; dört Oyuncak tipi ve
        // dört maskot Cycles yakın planıyla kapalı/yarı kapalı/açık karşılaştırıldı, /mnt/project-files/birdie/yuz/). Robot (vizör)
        // ve Tüycük (yüz gövde ağında, mimik çerçevesi yok) kapsam dışı. Maçta kare başına ayırma yok; parçalar yalnız kapanınca açılır.
        // r416–r429 (Unity ekran turu, yakın plan açık/kapalı karşılaştırması): Blender ölçümü Unity'de kapağı gözün 0,07–0,24 birim
        // altına koyuyordu (Blender'daki işaret pozu Unity'dekinden farklı); y, x ve ağız derinliği Unity karelerinden düzeltildi.
        // GOZ: x (göz merkezinin yandan uzaklığı), y, z (göz önü), yarı en, yarı boy; birim baş (çerçeve ölçeğinde).
        static readonly Dictionary<string, Vector3[]> GOZ = new Dictionary<string, Vector3[]> {
            // 2026-12-21 Sprint III (oyuncak = atlet): Blender ölçümü (±.395, -.48, .987) Unity'de kapağı gözün dışına ve altına koydu,
            // yüze gömdü (r471 yakın planı: kapak yanakta, z+.06'da bile göz önünde değil). Unity karesinden: göz merkezi ±.29, -.38,
            // göz akı yarı en .24, boy .13; derinlik göz şişkinliği için öne alındı.
            // 2026-12-22 göz kapağı: kapalıyken göz akı üstten ve iç köşeden açıkta kalıyor, iris kapağın içinden çıkıyordu (r507). Göz akının
            // Unity karesindeki kutusuna göre kapak biraz genişledi ve dışa kaydı, 2 cm yukarı çıktı; kalınlığı arttı ve öne alındı (göz şişkinliğini örter).
            { "oyuncak",       new[] { new Vector3(.33f, -.36f, 1.075f), new Vector3(.29f, .16f, .075f) } },
            { "oyuncak_guclu", new[] { new Vector3(.35f, -.315f, .985f), new Vector3(.17f, .105f, .05f) } },
            // 2026-12-22 Sprint kadın (yasin'in Birdie_Smash_Female.glb'si): iskelet aynı, yüz ön yüzeyi 6–7 mm geride, göz yeri ve boyu aynı.
            { "oyuncak_kadin", new[] { new Vector3(.33f, -.36f, 1.035f), new Vector3(.29f, .16f, .075f) } },
            { "oyuncak_uzun",  new[] { new Vector3(.36f, -.435f, 1.049f), new Vector3(.17f, .105f, .05f) } },
            { "kedi",          new[] { new Vector3(.43f, -.44f, 1.087f), new Vector3(.165f, .25f, .05f) } },
            { "tavsan",        new[] { new Vector3(.435f, -.44f, 1.087f), new Vector3(.17f, .25f, .05f) } },
            { "panda",         new[] { new Vector3(.45f, -.42f, 1.093f), new Vector3(.13f, .13f, .05f) } },
            { "hamambocegi",   new[] { new Vector3(.54f, -.45f, 1.383f), new Vector3(.40f, .40f, .08f) } },
            { "hamambocegi_erkek", new[] { new Vector3(.54f, -.45f, 1.383f), new Vector3(.40f, .40f, .08f) } } };
        static readonly Dictionary<string, Color> KAPAK_RENK = new Dictionary<string, Color> {
            { "kedi", new Color(.94f, .60f, .24f) }, { "tavsan", new Color(.94f, .91f, .89f) }, { "panda", new Color(.18f, .17f, .20f) },
            { "hamambocegi", new Color(.71f, .32f, .10f) }, { "hamambocegi_erkek", new Color(.42f, .18f, .08f) } };
        // Ağız (yüz ifadesi için; dilin kökü m.agiz başka yerde, o kalır): dudak/ağız çizgisinin üstü, Cycles yakın planıyla seçildi.
        static readonly Dictionary<string, Vector3> AGIZ = new Dictionary<string, Vector3> {
            // Sprint (2026-12-21): z 1.0 ve 1.06 yüzün arkasında kaldı (r471, r475); 1.16 göründü ama gülüşün altına düştü (r479), y yukarı.
            { "oyuncak", new Vector3(0, -.87f, 1.16f) }, { "oyuncak_guclu", new Vector3(0, -1.04f, 1.14f) }, { "oyuncak_kadin", new Vector3(0, -.87f, 1.11f) },
            { "oyuncak_uzun", new Vector3(0, -1.13f, 1.15f) }, { "kedi", new Vector3(0, -1.03f, 1.16f) }, { "tavsan", new Vector3(0, -1.06f, 1.10f) },
            { "panda", new Vector3(0, -1.05f, 1.10f) }, { "hamambocegi", new Vector3(0, -1.32f, 1.30f) }, { "hamambocegi_erkek", new Vector3(0, -1.32f, 1.30f) } };
        static readonly Color KIRPIK_RENK = new Color(.12f, .08f, .07f), AGIZ_RENK = new Color(.30f, .07f, .09f);
        public class YuzSet
        {
            public Transform kok, agiz; public readonly Transform[] kapak = new Transform[2], kirpik = new Transform[2]; public Vector3 goz, gozB, agizYer; public float agizOlcek = 1; public Material kapakMat; public bool kirpikVar; public float sonK = -1, sonA = -1, sonY = -1;
            // şekil anahtarlı yüz (Sprint): ilkel kapak/ağız yok; üç katman (oto: kırpma/efor/buruşma, mim: sevinç kaşları, dis: Ifade) en büyüğüyle birleşir
            public SkinnedMeshRenderer sm; public Dictionary<string, int> bs; public float[] son; public Transform[] nokta; public Vector3[] noktaP; public float[][] noktaD; public bool tam; public readonly float[] oto = new float[KANAL.Length], mim = new float[KANAL.Length], dis = new float[KANAL.Length]; public bool kirli;
        }
        static YuzSet YuzKur(Transform mimikKok, string ad, Vector3 agiz, Transform model = null)
        {
            // Şekil anahtarlı yüz: Sprint'te bütün yüz (SekilYuz), Güçlü/Uzun/maskotlarda yalnız göz kapağı (kirp_*, tool/karakter/sprint/kapak.py);
            // o zaman ağız ilkeli kalır, ilkel kapak kurulmaz.
            var kirpAg = KirpAg(model);
            if (kirpAg != null && TamYuz(kirpAg)) return SekilYuz(mimikKok, kirpAg, ad);   // bütün yüz: ağzın içi de şekil anahtarında (Sprint; Güçlü/Uzun agiz_insan.py)
            Vector3[] g; if (!GOZ.TryGetValue(ad, out g)) return kirpAg != null ? SekilYuz(mimikKok, kirpAg) : null;
            var y = new YuzSet(); y.goz = g[0]; y.gozB = g[1]; Vector3 ay; y.agizYer = AGIZ.TryGetValue(ad, out ay) ? ay : agiz; y.agizOlcek = ad.StartsWith("oyuncak") ? 1.2f : 1f;
            y.kok = new GameObject("yuz").transform; y.kok.SetParent(mimikKok.parent, false);
            y.kok.localPosition = mimikKok.localPosition; y.kok.localRotation = mimikKok.localRotation; y.kok.localScale = mimikKok.localScale;
            Color kr; if (!KAPAK_RENK.TryGetValue(ad, out kr)) kr = new Color(.87f, .70f, .59f);
            y.kapakMat = Mat(kr * .96f, .15f); y.kirpikVar = ad != "panda"; var km = Mat(KIRPIK_RENK, .1f);
            for (int i = 0; i < 2; i++)
            {
                if (kirpAg != null) continue;
                y.kapak[i] = P(PrimitiveType.Sphere, y.kok, Vector3.zero, Vector3.one, y.kapakMat).transform; y.kapak[i].gameObject.SetActive(false);
                if (y.kirpikVar) { y.kirpik[i] = P(PrimitiveType.Sphere, y.kok, Vector3.zero, Vector3.one, km).transform; y.kirpik[i].gameObject.SetActive(false); }
            }
            y.agiz = P(PrimitiveType.Sphere, y.kok, y.agizYer, Vector3.one, Mat(AGIZ_RENK, .2f)).transform; y.agiz.gameObject.SetActive(false);
            foreach (var rd in y.kok.GetComponentsInChildren<Renderer>(true)) { rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; rd.receiveShadows = false; }
            if (kirpAg != null) SekilBagla(y, kirpAg);
            return y;
        }
        // Oyuncak'ta kapak oyuncunun ten rengini alır (atlas ten hücresi Unity'de boyanıyor).
        public static void YuzTen(YuzSet y, Color ten) { if (y != null && y.kapakMat != null) y.kapakMat.color = ten * .96f; }
        // Ekran turu: parçaları yüzden öne alma denemesi (çerçeve birimi); maçta hep 0.
        public static float YuzZEk;
        public static void YuzYenile(YuzSet y) { if (y != null) y.sonK = y.sonA = y.sonY = -1; }
        // k: kapak 0 (açık) – 1 (kapalı); agizAc 0–1 (açık oval), agizYay 0–1 (yassı geniş buruşma). Yalnız değişince yazar.
        public static void YuzAyar(YuzSet y, float k, float agizAc, float agizYay)
        {
            if (y == null || y.kok == null) return;
            if (y.sm != null)
            {
                if (y.tam) { YuzSekil(y, k, 0, 0, agizAc, agizYay, 0, 0); return; }
                y.oto[K_KIRP_SOL] = y.oto[K_KIRP_SAG] = Mathf.Clamp01(k); y.kirli = true; Uygula(y);   // kapak şekil anahtarı, ağız ilkel
            }
            k = Mathf.Clamp01(k); agizAc = Mathf.Clamp01(agizAc); agizYay = Mathf.Clamp01(agizYay);
            if (Mathf.Abs(k - y.sonK) > .004f)
            {
                y.sonK = k; bool v = k > .04f;
                for (int i = 0; i < 2; i++)
                {
                    float sx = i == 0 ? -1 : 1, rx = y.gozB.x, ry = y.gozB.y, d = y.gozB.z, h = ry * k;
                    var t = y.kapak[i]; if (t == null) continue; if (t.gameObject.activeSelf != v) t.gameObject.SetActive(v);
                    if (v)
                    {   // birim küre (çap 1): ölçek = 2 × yarı eksen
                        t.localPosition = new Vector3(sx * y.goz.x, y.goz.y + ry - h, y.goz.z - d * .3f + YuzZEk);
                        t.localScale = new Vector3(2 * rx, 2 * Mathf.Max(.002f, h), 2 * d);
                    }
                    var c = y.kirpik[i]; if (c == null) continue; bool kv = k > .55f;
                    if (c.gameObject.activeSelf != kv) c.gameObject.SetActive(kv);
                    if (kv) { c.localPosition = new Vector3(sx * y.goz.x, y.goz.y + ry - 2 * h + .012f, y.goz.z + d * .55f + YuzZEk); c.localScale = new Vector3(2 * rx * .92f, .035f, .03f); }
                }
            }
            AgizCiz(y, agizAc, agizYay);
        }
        // İlkel ağız (yüzü ayrı ağda olmayan modeller): açık oval / yassı buruşma
        static void AgizCiz(YuzSet y, float agizAc, float agizYay)
        {
            if (y.agiz == null) return;
            float a = Mathf.Max(agizAc, agizYay);
            if (Mathf.Abs(agizAc - y.sonA) > .004f || Mathf.Abs(agizYay - y.sonY) > .004f)
            {
                y.sonA = agizAc; y.sonY = agizYay; bool v = a > .04f;
                if (y.agiz.gameObject.activeSelf != v) y.agiz.gameObject.SetActive(v);
                if (v)
                {   // açık: yuvarlak oval (en .22, boy .17); buruşma: yassı geniş (.34 × .06). İkisi karışabilir.
                    float w = Mathf.Lerp(.22f, .34f, agizYay / Mathf.Max(.001f, agizAc + agizYay)) * a * y.agizOlcek, hh = Mathf.Lerp(.17f, .06f, agizYay / Mathf.Max(.001f, agizAc + agizYay)) * a * y.agizOlcek;
                    y.agiz.localPosition = y.agizYer + new Vector3(0, -hh * .3f, .03f + YuzZEk); y.agiz.localScale = new Vector3(w, Mathf.Max(.01f, hh), .06f);
                }
            }
        }
        // dil 0–1 (uzama), dilYan ° (iki yana), w sevinç ağırlığı (kaşlar onunla belirir), kalk/tek baş yarıçapı oranı, kiz ° (+ çatık).
        public static void MimikAyar(MimikSet m, float dil, float dilYan, float w, float kalk, float tek, float kiz)
        {
            if (m == null || m.kok == null) return;
            var y = m.yuz;
            if (y != null && y.sm != null)
            {   // Sprint: kaşlar yüzün kendi kaşı (şekil anahtarı); kalk/tek baş yarıçapı oranı (en çok ~.12), kiz ° (+ çatık, − üzgün)
                System.Array.Clear(y.mim, 0, y.mim.Length);
                y.mim[K_KALK_SOL] = Mathf.Clamp01((kalk + tek) / .12f) * w; y.mim[K_KALK_SAG] = Mathf.Clamp01(kalk / .12f) * w;
                y.mim[K_CAT] = Mathf.Clamp01(kiz / 20f) * w; y.mim[K_UZGUN] = Mathf.Clamp01(-kiz / 18f) * w;
                y.mim[K_AGIZ_AC] = dil > .02f ? .5f * Mathf.Clamp01(dil) : 0; y.kirli = true; Uygula(y);
            }
            bool dv = dil > .02f; if (m.dil != null && m.dil.gameObject.activeSelf != dv) m.dil.gameObject.SetActive(dv);
            if (dv && m.dil != null)
            {   // kök ağzın içinde kalır, uç öne ve aşağı uzar
                var q = Quaternion.Euler(28, dilYan, 0);
                m.dil.localRotation = q; m.dil.localScale = new Vector3(.26f, .09f, .44f * dil); m.dil.localPosition = m.agiz + q * new Vector3(0, 0, .15f * dil);   // r215: Oyuncak'ta dil zor seçiliyordu
            }
            bool kv = w > .02f && (kalk != 0 || tek != 0 || kiz != 0);
            for (int i = 0; i < 2; i++)
            {
                var k = m.kas[i]; if (k == null) continue;
                if (k.gameObject.activeSelf != kv) k.gameObject.SetActive(kv); if (!kv) continue;
                int sx = i == 0 ? -1 : 1;   // 0 = sol kaş
                float ky = m.kasYer.y + (kalk + (i == 0 ? tek : 0)) * w, kz = m.kasYer.z;
                if (m.elR.x > 0) { float xx = m.kasYer.x / m.elR.x, yy = (ky - m.elMerkez.y) / m.elR.y; kz = m.elR.z * Mathf.Sqrt(Mathf.Max(.05f, 1 - xx * xx - yy * yy)) + .03f; }
                k.localPosition = new Vector3(sx * m.kasYer.x, ky, kz);
                k.localRotation = Quaternion.Euler(0, 0, sx * kiz * w);   // dış uç yukarı = çatık
                k.localScale = new Vector3(.36f * w, .09f, .09f);
            }
        }

        // ---- Şekil anahtarlı yüz (2026-12-22, yasin: "Animasyon fizik atmosfer ve mimikler gerçekçi ve eğlenceli olmalı", "Göz
        // kapaklarının da mükemmel gözükmesi gerek her açıdan hareketleri de garip durmamalı") ----
        // Sprint (erkek, kadın) yüz ağında şekil anahtarları var (tool/karakter/sprint/mimik.py): göz katmanı kapak çizgisinde kırpılır,
        // kirpik ve kaş onunla iner; ağız dudak hattı eğrileriyle açılır (koyu iç, üst/alt diş, dil), çene ve yanak ten ağıyla oynar.
        // Kapak yüzden taşmaz (eski elipsoit kapak yandan tümsekti) ve ten başın kendi teni. Kırpan anahtarlar (kirp_*, kisik) doğrusal
        // değil: ara kareleri (~25, ~50, ~75) var, ağırlık burada karelere bölünür. Dışarıdan Ifade(ad, 0–1) ile sürülür (Oyna sahnesi).
        public static readonly string[] KANAL = { "kirp_sol", "kirp_sag", "kisik", "gozler_iri", "bak_sol", "bak_sag", "bak_yukari", "bak_asagi",
            "kas_kalk_sol", "kas_kalk_sag", "kas_cat", "kas_uzgun", "gulumse", "sirit_sol", "sirit_sag", "dudak_buk", "agiz_ac", "bagir", "sasir", "dis_sik", "yanak_sis" };
        const int K_KIRP_SOL = 0, K_KIRP_SAG = 1, K_KISIK = 2, K_YUKARI = 6, K_KALK_SOL = 8, K_KALK_SAG = 9, K_CAT = 10, K_UZGUN = 11, K_GUL = 12, K_AGIZ_AC = 16, K_DIS_SIK = 19, AGIZ0 = 12;
        static readonly float[] KIRP_KARE = { .25f, .5f, .75f, 1f }, KISIK_KARE = { .5f, 1f };
        static SkinnedMeshRenderer KirpAg(Transform model)
        {
            if (model == null) return null;
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (r.sharedMesh != null && r.sharedMesh.blendShapeCount > 0)
                    for (int i = 0; i < r.sharedMesh.blendShapeCount; i++) { string n = r.sharedMesh.GetBlendShapeName(i); if (n == "kirp_sol" || n.EndsWith(".kirp_sol")) return r; }
            return null;
        }
        // Bütün yüz şekil anahtarlı mı: ağzın içi de anahtarda (Sprint'in yüz ağı; Güçlü ve Uzun'un gövde ağı, agiz_insan.py).
        static bool TamYuz(SkinnedMeshRenderer sm)
        {
            if (sm == null || sm.sharedMesh == null) return false; var me = sm.sharedMesh;
            for (int i = 0; i < me.blendShapeCount; i++) { string n = me.GetBlendShapeName(i); if (n == "agiz_ac" || n.EndsWith(".agiz_ac")) return true; }
            return false;
        }
        static void SekilBagla(YuzSet y, SkinnedMeshRenderer sm)
        {
            y.sm = sm; y.bs = new Dictionary<string, int>(); var me = sm.sharedMesh;
            for (int i = 0; i < me.blendShapeCount; i++) { string n = me.GetBlendShapeName(i); int d = n.LastIndexOf('.'); y.bs[d >= 0 ? n.Substring(d + 1) : n] = i; }
            // tam: ağız da şekil anahtarlı (Sprint'in yüz ağı; Güçlü/Uzun gövde ağı). Maskotlarda yalnız kapak, ağız ilkel.
            y.tam = TamYuz(sm);
            y.son = new float[me.blendShapeCount]; for (int i = 0; i < y.son.Length; i++) y.son[i] = -1;
            int kabuk; if (y.bs.TryGetValue("kabuk_ic", out kabuk)) y.son[kabuk] = 0;   // yüzün değil: SirtAg yazar, yüz katmanı sıfırlamasın
            y.kirli = true; Uygula(y);
        }
        static YuzSet SekilYuz(Transform mimikKok, SkinnedMeshRenderer sm, string ad = null)
        {
            var y = new YuzSet();
            y.kok = new GameObject("yuz").transform; y.kok.SetParent(mimikKok.parent, false);   // YuzNokta için çerçeve (parçası yok)
            y.kok.localPosition = mimikKok.localPosition; y.kok.localRotation = mimikKok.localRotation; y.kok.localScale = mimikKok.localScale;
            SekilBagla(y, sm); if (ad != null && y.tam) { NoktaKur(y, ad); y.kirli = true; Uygula(y); }
            return y;
        }
        // ---- Yüz noktaları: yüz eşyaları (bıyık, sakal, gözlük, yüz boyası) mimikle birlikte oynasın ----
        // karakter/<model>_mimik.json (tool/karakter/sprint/mimik.py): ust_dudak, alt_dudak, cene, yanak_sol/sag, kas_sol/sag noktalarının
        // mimik çerçevesindeki yeri ve her şekil anahtarındaki kayması. Her nokta yüz çerçevesinin (y.kok) çocuğu bir Transform; Uygula ağırlıklar
        // değişince yerini yazar. Eşya YuzaBagla ile bir noktaya bağlanır (dünya pozu korunur, sonra noktayla kayar).
        [System.Serializable] class NoktaJs { public string ad; public float[] p; }
        [System.Serializable] class AnahtarJs { public string ad; public float[] d; }
        [System.Serializable] class MimikJs { public NoktaJs[] nokta; public AnahtarJs[] anahtar; }
        static void NoktaKur(YuzSet y, string ad)
        {
            var ta = Resources.Load<TextAsset>("karakter/" + ad + "_mimik"); if (ta == null) return;
            var j = JsonUtility.FromJson<MimikJs>(ta.text); if (j == null || j.nokta == null) return;
            int na = j.nokta.Length; y.nokta = new Transform[na]; y.noktaP = new Vector3[na]; y.noktaD = new float[y.son.Length][];
            for (int a = 0; a < na; a++)
            {
                var t = new GameObject("nokta_" + j.nokta[a].ad).transform; t.SetParent(y.kok, false);
                y.noktaP[a] = new Vector3(j.nokta[a].p[0], j.nokta[a].p[1], j.nokta[a].p[2]); t.localPosition = y.noktaP[a]; y.nokta[a] = t;
            }
            if (j.anahtar != null) foreach (var k in j.anahtar) { int i; if (k.d != null && k.d.Length == na * 3 && y.bs.TryGetValue(k.ad, out i)) y.noktaD[i] = k.d; }
            Resources.UnloadAsset(ta);
        }
        public static Transform YuzNoktasi(YuzSet y, string ad)
        {
            if (y == null || y.nokta == null) return null;
            foreach (var t in y.nokta) if (t != null && t.name == "nokta_" + ad) return t;
            return null;
        }
        // Yüz eşyasını bir yüz noktasına bağlar (ust_dudak: bıyık, cene: sakal, yanak_*: yanak boyası, kas_*: kaş üstü). Nokta yoksa false.
        public static bool YuzaBagla(YuzSet y, Transform parca, string ad)
        {
            var t = YuzNoktasi(y, ad); if (t == null || parca == null) return false; parca.SetParent(t, true); return true;
        }

        public static bool SekilVar(YuzSet y) { return y != null && y.sm != null && y.tam; }   // bütün yüz şekil anahtarlı (Sprint)
        public static bool KapakSekil(YuzSet y) { return y != null && y.sm != null; }
        public static bool AnahtarVar(YuzSet y, string ad) { return y != null && y.bs != null && y.bs.ContainsKey(ad); }
        // Dış katman (sahne, tur): ad KANAL'dan biri, w 0–1. Oto ve sevinç katmanıyla en büyüğü alınır.
        public static bool Ifade(YuzSet y, string ad, float w)
        {
            if (y == null || y.sm == null) return false; int i = System.Array.IndexOf(KANAL, ad); if (i < 0) return false;
            w = Mathf.Clamp01(w); if (Mathf.Abs(y.dis[i] - w) < 1e-4f) return true; y.dis[i] = w; y.kirli = true; Uygula(y); return true;
        }
        // Dış katmanın tamamı tek seferde (KANAL sırası; rekabet sahnesi her karede yazar).
        public static void Ifadeler(YuzSet y, float[] w)
        {
            if (y == null || y.sm == null) return; for (int i = 0; i < y.dis.Length && i < w.Length; i++) { float a = Mathf.Clamp01(w[i]); if (Mathf.Abs(y.dis[i] - a) > 1e-4f) { y.dis[i] = a; y.kirli = true; } }
            Uygula(y);
        }
        public static void IfadeTemizle(YuzSet y) { if (y == null || y.sm == null) return; System.Array.Clear(y.dis, 0, y.dis.Length); y.kirli = true; Uygula(y); }
        public static void MimikSifirla(MimikSet m) { var y = m != null ? m.yuz : null; if (y == null || y.sm == null) return; System.Array.Clear(y.mim, 0, y.mim.Length); y.kirli = true; Uygula(y); }
        // Oto katman (PlayerView.Yuz): kapan (kırpma, sıkıca kapama) 0–1, kis (kısık göz), ac (efor "Haa"), yay (diş sıkma/buruşma), gul, cat (kaş).
        public static void YuzSekil(YuzSet y, float kapan, float kis, float gul, float ac, float yay, float cat, float bakY)
        {
            if (y == null || y.sm == null) return; var o = y.oto;
            o[K_KIRP_SOL] = o[K_KIRP_SAG] = Mathf.Clamp01(kapan); o[K_KISIK] = Mathf.Clamp01(kis); o[K_GUL] = Mathf.Clamp01(gul);
            o[K_AGIZ_AC] = Mathf.Clamp01(ac); o[K_DIS_SIK] = Mathf.Clamp01(yay); o[K_CAT] = Mathf.Clamp01(cat); o[K_YUKARI] = Mathf.Clamp01(bakY);
            y.kirli = true; Uygula(y);
        }
        static readonly float[] kv = new float[64], vb = new float[KANAL.Length];
        static void Uygula(YuzSet y)
        {
            if (!y.kirli || y.sm == null) return; y.kirli = false; int n = KANAL.Length; var v = vb;
            for (int i = 0; i < n; i++) v[i] = Mathf.Clamp01(Mathf.Max(y.oto[i], Mathf.Max(y.mim[i], y.dis[i])));
            float kap = Mathf.Max(v[K_KIRP_SOL], v[K_KIRP_SAG]);
            v[K_KISIK] *= 1 - kap;                       // kapanmış göz ayrıca kısılmaz (iki kırpma toplanıp gözü alta itmesin)
            v[K_YUKARI] *= 1 - kap; v[K_YUKARI + 1] *= 1 - kap;   // kapalı kapağın üstünde iris görünmesin
            float t = 0; for (int i = AGIZ0; i < n; i++) t += v[i];
            if (t > 1.3f) for (int i = AGIZ0; i < n; i++) v[i] *= 1.3f / t;   // ağız anahtarları üst üste binince dişler taşmasın
            for (int i = 0; i < y.son.Length; i++) kv[i] = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == K_KIRP_SOL || i == K_KIRP_SAG) Kare(y, KANAL[i], KIRP_KARE, v[i]);
                else if (i == K_KISIK) Kare(y, KANAL[i], KISIK_KARE, v[i]);
                else { int j; if (y.bs.TryGetValue(KANAL[i], out j)) kv[j] = v[i]; }
            }
            bool degisti = false;
            for (int i = 0; i < y.son.Length; i++) if (Mathf.Abs(kv[i] - y.son[i]) > .002f) { y.son[i] = kv[i]; y.sm.SetBlendShapeWeight(i, kv[i] * 100); degisti = true; }
            if (degisti && y.nokta != null)
                for (int a = 0; a < y.nokta.Length; a++)
                {
                    Vector3 p = y.noktaP[a];
                    for (int i = 0; i < y.son.Length; i++) { var d = y.noktaD[i]; if (d != null && y.son[i] > 0) p += y.son[i] * new Vector3(d[a * 3], d[a * 3 + 1], d[a * 3 + 2]); }
                    y.nokta[a].localPosition = p;
                }
        }
        // c 0–1 → ara karelerin üçgen (şapka) ağırlıkları: c f[i]'de yalnız o kare 1; araları doğrusal.
        static void Kare(YuzSet y, string ad, float[] f, float c)
        {
            for (int i = 0; i < f.Length; i++)
            {
                int j; if (!y.bs.TryGetValue(i == f.Length - 1 ? ad : ad + "~" + Mathf.RoundToInt(f[i] * 100), out j)) continue;
                float a = i == 0 ? 0 : f[i - 1], w;
                if (c <= a) w = 0; else if (c <= f[i]) w = (c - a) / (f[i] - a); else w = i == f.Length - 1 ? 1 : Mathf.Clamp01((f[i + 1] - c) / (f[i + 1] - f[i]));
                kv[j] = w;
            }
        }

        static Material Mat(Color c, float parlak = .25f) { return Kit.Lit(c, parlak); }
        static GameObject P(PrimitiveType t, Transform k, Vector3 p, Vector3 s, Material m, Vector3 aci = default(Vector3))
        {
            var g = Kit.Prim(t, "aks", k, p, s, m); g.transform.localRotation = Quaternion.Euler(aci); return g;
        }
        static GameObject Ag(Transform k, Mesh mesh, Material m, Vector3 p, Vector3 aci, Vector3 s)
        {
            var g = Kit.MeshObj("aks", k, mesh, m, true); g.transform.localPosition = p; g.transform.localRotation = Quaternion.Euler(aci); g.transform.localScale = s; return g;
        }

        static void Sapka(Transform k, string id, Color forma)
        {
            if (HazirAg(k, id)) return;
            var fm = Mat(forma, .3f); var koyu = Mat(Color.Lerp(forma, Color.black, .45f), .3f);
            switch (id)
            {
                case "kep": case "kep_ters":
                    {
                        // tepe kubbesi bandın hemen üstünde biter (bant düzleminde yarıçap 0,95 < baş); siper öne ya da (ters) arkaya
                        float yon = id == "kep" ? 1 : -1;
                        P(PrimitiveType.Sphere, k, new Vector3(0, .32f, 0), new Vector3(2.16f, 1.34f, 2.16f), fm);
                        P(PrimitiveType.Cylinder, k, new Vector3(0, .26f, .92f * yon), new Vector3(1.25f, .025f, 1.05f), koyu, new Vector3(-8 * yon, 0, 0));
                        P(PrimitiveType.Sphere, k, new Vector3(0, .98f, 0), Vector3.one * .16f, koyu);
                        break;
                    }
                case "bere":
                    P(PrimitiveType.Sphere, k, new Vector3(0, .26f, -.02f), new Vector3(2.2f, 1.55f, 2.2f), fm);
                    P(PrimitiveType.Cylinder, k, new Vector3(0, .1f, -.02f), new Vector3(2.16f, .16f, 2.16f), koyu);
                    P(PrimitiveType.Sphere, k, new Vector3(0, 1.08f, -.06f), Vector3.one * .42f, Mat(Color.white, .1f));
                    break;
                case "buyucu":
                    {
                        var mor = Mat(new Color(.33f, .2f, .6f), .3f); var sari = Mat(new Color(1, .82f, .3f), .5f);
                        P(PrimitiveType.Cylinder, k, new Vector3(0, .3f, 0), new Vector3(2.9f, .025f, 2.9f), mor);
                        Ag(k, Onb("koni20", () => Koni(20)), mor, new Vector3(0, .28f, 0), new Vector3(-14, 0, 0), new Vector3(1.0f, 2.3f, 1.0f));
                        P(PrimitiveType.Cylinder, k, new Vector3(0, .36f, 0), new Vector3(2.02f, .08f, 2.02f), sari);
                        P(PrimitiveType.Sphere, k, new Vector3(.45f, .95f, .55f), Vector3.one * .16f, sari);
                        P(PrimitiveType.Sphere, k, new Vector3(-.35f, 1.35f, .2f), Vector3.one * .12f, sari);
                        break;
                    }
                case "sovalye":
                    {
                        var metal = Mat(new Color(.72f, .75f, .8f), .85f); var siyah = Mat(new Color(.05f, .05f, .07f), .1f);
                        P(PrimitiveType.Sphere, k, new Vector3(0, .02f, 0), new Vector3(2.28f, 2.36f, 2.3f), metal);
                        P(PrimitiveType.Cube, k, new Vector3(0, -.36f, 1.1f), new Vector3(1.25f, .11f, .12f), siyah);
                        P(PrimitiveType.Cube, k, new Vector3(0, -.62f, 1.06f), new Vector3(.08f, .42f, .12f), siyah);
                        Ag(k, Onb("tup_kask", () => Tup(new[] { new Vector3(0, .98f, -.05f), new Vector3(0, 1.4f, -.35f), new Vector3(0, 1.45f, -.85f), new Vector3(0, 1.1f, -1.25f) }, new[] { .14f, .22f, .2f, .05f }, 8)), fm, Vector3.zero, Vector3.zero, Vector3.one);
                        break;
                    }
                case "kulaklik":
                    {
                        var siyah = Mat(new Color(.1f, .1f, .12f), .5f);
                        var yay = new List<Vector3>(); var rs = new List<float>();
                        for (int i = 0; i <= 12; i++) { float a = Mathf.PI * i / 12; yay.Add(new Vector3(Mathf.Cos(a) * 1.06f, -.25f + Mathf.Sin(a) * 1.27f, -.05f)); rs.Add(.09f); }
                        Ag(k, Onb("tup_kulaklik", () => Tup(yay.ToArray(), rs.ToArray(), 8)), siyah, Vector3.zero, Vector3.zero, Vector3.one);
                        foreach (int sx in new[] { -1, 1 })
                        {
                            P(PrimitiveType.Cylinder, k, new Vector3(1.08f * sx, -.45f, -.05f), new Vector3(.62f, .13f, .62f), siyah, new Vector3(0, 0, 90));
                            P(PrimitiveType.Cylinder, k, new Vector3(1.2f * sx, -.45f, -.05f), new Vector3(.4f, .04f, .4f), fm, new Vector3(0, 0, 90));
                        }
                        break;
                    }
                case "tavsan":
                    {
                        var beyaz = Mat(new Color(.97f, .95f, .93f), .2f); var pembe = Mat(new Color(1, .65f, .74f), .2f);
                        P(PrimitiveType.Cylinder, k, new Vector3(0, .42f, -.02f), new Vector3(2.06f, .05f, 2.06f), beyaz);
                        foreach (int sx in new[] { -1, 1 })
                        {
                            P(PrimitiveType.Capsule, k, new Vector3(.38f * sx, 1.45f, -.05f), new Vector3(.38f, .85f, .2f), beyaz, new Vector3(0, 0, -12 * sx));
                            P(PrimitiveType.Capsule, k, new Vector3(.385f * sx, 1.47f, .02f), new Vector3(.2f, .66f, .1f), pembe, new Vector3(0, 0, -12 * sx));
                        }
                        break;
                    }
            }
        }

        static void Yuz(Transform k, string id, Color forma, bool oyuncak)
        {
            var siyah = Mat(new Color(.06f, .06f, .08f), .7f);
            switch (id)
            {
                case "gunes":
                    foreach (int sx in new[] { -1, 1 }) P(PrimitiveType.Cube, k, new Vector3(.34f * sx, -.4f, 1.0f), new Vector3(.5f, .3f, .06f), siyah, new Vector3(0, 14 * sx, 0));
                    P(PrimitiveType.Cube, k, new Vector3(0, -.36f, 1.04f), new Vector3(.3f, .06f, .05f), siyah);
                    foreach (int sx in new[] { -1, 1 }) P(PrimitiveType.Cube, k, new Vector3(.66f * sx, -.34f, .55f), new Vector3(.05f, .05f, .85f), siyah, new Vector3(0, -12 * sx, 0));
                    break;
                case "yuvarlak":
                    {
                        var cerceve = Mat(new Color(.55f, .38f, .18f), .6f);
                        foreach (int sx in new[] { -1, 1 }) Ag(k, Onb("halka_gozluk", () => Halka(24, 8, .16f, .032f)), cerceve, new Vector3(.32f * sx, -.4f, 1.0f), new Vector3(0, 12 * sx, 0), Vector3.one);
                        P(PrimitiveType.Cube, k, new Vector3(0, -.36f, 1.04f), new Vector3(.18f, .04f, .04f), cerceve);
                        foreach (int sx in new[] { -1, 1 }) P(PrimitiveType.Cube, k, new Vector3(.64f * sx, -.36f, .55f), new Vector3(.04f, .04f, .85f), cerceve, new Vector3(0, -12 * sx, 0));
                        break;
                    }
                case "biyik":
                    {
                        var kahve = Mat(new Color(.22f, .13f, .07f), .15f);
                        // 2026-10-30 (ekran turu r70: bıyık ve boya yüzün içinde kalıyordu): dört Oyuncak FBX'inde yüz yüzeyi Blender'da
                        // birim başa göre ölçüldü (bpy, FBX'teki bas/goz işaretlerinden): burun ucu y −.78…−.84 z ≈1.08, dudak üstü x ±.18
                        // y −.9 z .98–1.04, yanak x .5 y −.62…−.74 z .81–.93. Bıyık dudak üstüne (yarıçap .08, arka yüzü yüzeyde), boya
                        // yanağın önüne. Gerçekçi'de yüz dar (yanak z ≈.68, dudak üstü ≈.85): eski bıyık yerinde kalır, boya içeri çekilir.
                        // Sade ve Tüycük ölçülemedi (yüz ayrı parça değil), Gerçekçi değerleriyle kalır.
                        float y = oyuncak ? -.9f : -.86f, z = oyuncak ? 1.06f : .94f;
                        foreach (int sx in new[] { -1, 1 }) P(PrimitiveType.Capsule, k, new Vector3(.2f * sx, y, z), new Vector3(.18f, .2f, .16f), kahve, new Vector3(0, 18 * sx, 72 * sx));
                        break;
                    }
                case "korsan":
                    P(PrimitiveType.Cylinder, k, new Vector3(-.33f, -.4f, .99f), new Vector3(.4f, .03f, .36f), siyah, new Vector3(90, -14, 0));
                    Ag(k, Onb("halka_bant", () => Halka(32, 6, 1.03f, .03f)), siyah, new Vector3(0, -.05f, 0), new Vector3(-90 + 18, 0, 22), Vector3.one);
                    break;
                case "boya":
                    {
                        var c1 = Mat(forma, .1f); var c2 = Mat(Color.white, .1f); float z = oyuncak ? .92f : .74f;
                        foreach (int sx in new[] { -1, 1 })
                        {
                            P(PrimitiveType.Cube, k, new Vector3(.5f * sx, -.62f, z), new Vector3(.36f, .07f, .05f), c1, new Vector3(0, 32 * sx, 0));
                            P(PrimitiveType.Cube, k, new Vector3(.5f * sx, -.74f, z - .02f), new Vector3(.34f, .07f, .05f), c2, new Vector3(0, 32 * sx, 0));
                        }
                        break;
                    }
                // 2026-11-12 Yılbaşı: yüz eşyası da hazır ağdan gelebilir (sakal, kırmızı burun; birim baş çerçevesi, ozel_aksesuar.py)
                default: HazirAg(k, id); break;
            }
        }

        // ---- Hazır 3B eşyalar (2026-11-01, yasin: "internette hazır bedava ürünleri kullanabilirsin"; karar: yalnız bedava) ----
        // KayKit Adventurers 1.0 ve Skeletons 1.0 (CC0) şapka ve pelerinleri, tool/karakter/kaykit_aksesuar.py ile birim
        // çerçevede Resources/karakter/aks/<id>.bytes olarak yazılır (biçim betiğin başında). Renk başına bir alt ağ, düz
        // malzeme: doku yok, sıkıştırma/mipmap paleti bulandırmaz, sahnedeki yordamsal aksesuarlarla aynı ışık.
        public class HazirVeri { public Mesh mesh; public Material[] mats; public int tur; public float altY; public bool konc; }   // konc: bileğin üstüne çıkan ayakkabı (Ayak)
        static readonly Dictionary<string, HazirVeri> hazir = new Dictionary<string, HazirVeri>();
        public static HazirVeri Hazir(string id)
        {
            if (!Var(id)) return null;
            HazirVeri h; if (hazir.TryGetValue(id, out h)) return h;
            var ta = Resources.Load<TextAsset>("karakter/aks/" + id); h = null;
            if (ta != null)
            {
                try { h = Coz(ta.bytes); }
                catch (System.Exception e) { Debug.LogWarning("aksesuar " + id + ": " + e.Message); h = null; }
                Resources.UnloadAsset(ta);
            }
            if (h != null) Boya(h, Kozmetik.Bul(Kozmetik.SAPKA, id) ?? Kozmetik.Bul(Kozmetik.SIRT, id) ?? Kozmetik.Bul(Kozmetik.KOL, id) ?? Kozmetik.Bul(Kozmetik.BEL, id) ?? Kozmetik.Bul(Kozmetik.SAC, id) ?? Kozmetik.Bul(Kozmetik.YUZ, id) ?? Kozmetik.Bul(Kozmetik.BIYIK, id) ?? Kozmetik.Bul(Kozmetik.AYAK, id));
            // 2026-11-15 tip parçaları (hv_: hayvan/robot kafası, kulak, kuyruk) hafifçe kendinden ışır: vitrin ışığında beyaz kürk gri,
            // yüz çizgileri donuk okunuyordu (r187). Renkle orantılı olduğundan koyu parça koyu kalır, açık renk ve robot ışıkları canlanır.
            if (h != null && h.mats != null && id.StartsWith("hv_")) foreach (var m in h.mats) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", m.color * .3f); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
            if (h != null && h.mats != null) foreach (var m in h.mats) Kit.Paylas(m);   // 2026-11-11: önbellekte; PlayerView.Sil silmesin (Kit.Paylasilan)
            hazir[id] = h; return h;
        }
        // Veri rengi (karakter.json "renk") en çok üçgenli alt ağın rengi olur; mistik öğede o alt ağ hafifçe kendinden ışır
        // (Standard _EMISSION, raket parlamasıyla aynı yol): gece renkli pelerin karanlık sahnede kaybolmasın, "büyülü" okunsun.
        static void Boya(HazirVeri h, KozmetikOge o)
        {
            if (o == null || h.mats.Length == 0 || o.id.StartsWith("cp_")) return;   // Court Pop parçaları tek malzemeyi paylaşır: birine verilen ışıma hepsini ağartır (r516)
            int ana = 0, enc = -1; for (int a = 0; a < h.mats.Length; a++) { int n = (int)h.mesh.GetIndexCount(a); if (n > enc) { enc = n; ana = a; } }
            if (o.renk != null) h.mats[ana].color = Kit.Hex(o.renk);
            if (o.nadir == "mistik") { var m = h.mats[ana]; m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", m.color * .45f); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
        }
        static HazirVeri Coz(byte[] b)
        {
            using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(b)))
            {
                string bicim = new string(r.ReadChars(4)); if (bicim == "BSA2") return Coz2(r); if (bicim != "BSA1") throw new System.Exception("biçim");
                var h = new HazirVeri { tur = r.ReadByte() }; int n = r.ReadUInt16();
                var v = new Vector3[n]; var nr = new Vector3[n]; float alt = 0;
                for (int i = 0; i < n; i++)
                {
                    v[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); nr[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                    alt = Mathf.Min(alt, v[i].y);
                }
                int alt_n = r.ReadByte(); var tris = new List<int[]>(); var mats = new Material[alt_n];
                for (int a = 0; a < alt_n; a++)
                {
                    var c = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte()); int tn = r.ReadUInt16(); var t = new int[tn * 3];
                    for (int i = 0; i < t.Length; i++) t[i] = r.ReadUInt16();
                    tris.Add(t); mats[a] = Mat(c, .2f);
                }
                // Yazım sırasında karşılıklı yüzleri birbirini götüren köşede normal sıfır kalıyor (paten, kanvas, roket; 2026-12-23, r836). Işıkta tanımsız
                // renk veriyor, parlama süzgeci onu yayınca ayağın çevresi simsiyah bir leke oluyordu: normal, köşenin yüzlerinden kurulur.
                for (int i = 0; i < n; i++)
                {
                    if (nr[i].sqrMagnitude > 1e-6f) continue; Vector3 en = Vector3.zero;
                    foreach (var t in tris) for (int j = 0; j < t.Length; j += 3) if (t[j] == i || t[j + 1] == i || t[j + 2] == i) { var y = Vector3.Cross(v[t[j + 1]] - v[t[j]], v[t[j + 2]] - v[t[j]]); if (y.sqrMagnitude > en.sqrMagnitude) en = y; }
                    float b0 = en.magnitude; nr[i] = b0 > 0 ? en / b0 : Vector3.up;   // en büyük yüz: ortalama yine sıfırlanırdı
                }
                // iki yüz: pelerinler tek düzlem, şapka içi de görünür olabilir (IkiYuz ile aynı kural, alt ağ başına). Ayakkabı (tur 4) kapalı
                // hacimdir ve sarımı dışa bakar (ayakkabi.py): tek yüz, yarı üçgen. Bilek çevresinde y .55'i aşan ağ konçludur: Ayak baldıra bağlar.
                bool tek = h.tur == 4; var vv = new List<Vector3>(v); var nn = new List<Vector3>(nr);
                if (!tek) for (int i = 0; i < n; i++) { vv.Add(v[i]); nn.Add(-nr[i]); }
                var m = new Mesh { name = "aks" }; m.SetVertices(vv); m.SetNormals(nn); m.subMeshCount = alt_n;
                if (tek)
                {
                    var bw = new BoneWeight[n];
                    for (int i = 0; i < n; i++)
                    {
                        float w = v[i].z < .02f ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.42f, .58f, v[i].y)) : 0; if (w > .9f) h.konc = true;
                        bw[i] = new BoneWeight { boneIndex0 = 0, boneIndex1 = 1, weight0 = 1 - w, weight1 = w };
                    }
                    if (h.konc) { m.boneWeights = bw; m.bindposes = new[] { Matrix4x4.identity, Matrix4x4.identity }; }
                }
                for (int a = 0; a < alt_n; a++)
                {
                    var t = tris[a]; if (tek) { m.SetTriangles(t, a); continue; }
                    var o = new int[t.Length * 2];
                    for (int i = 0; i < t.Length; i += 3) { o[i] = t[i]; o[i + 1] = t[i + 1]; o[i + 2] = t[i + 2]; o[t.Length + i] = t[i] + n; o[t.Length + i + 1] = t[i + 2] + n; o[t.Length + i + 2] = t[i + 1] + n; }
                    m.SetTriangles(o, a);
                }
                m.RecalculateBounds(); h.mesh = m; h.mats = mats; h.altY = alt; return h;
            }
        }
        // BSA2 (2026-12-22, Court Pop; yazan tool/karakter/court_pop/cevir.py): yumuşak normalli, dokulu, tek alt ağ. Renk bütün parçaların
        // ortak dokusundan (karakter/cp_renk, 256², düz renk hücreleri) gelir: parça başına bir çizim, tek malzeme. Ağlar kapalı ve dışa
        // bakan sarımlı olduğu için BSA1'deki gibi arka yüz kopyası yazılmaz. Konum kutuya göre 16 bit, normal 8 bit.
        static Material cpMat;
        static HazirVeri Coz2(System.IO.BinaryReader r)
        {
            var h = new HazirVeri { tur = r.ReadByte() }; int n = r.ReadUInt16(), tn = r.ReadUInt16();
            var a = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); var b = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            var v = new Vector3[n]; var nr = new Vector3[n]; var uv = new Vector2[n]; var t = new int[tn * 3]; const float K = 1f / 65535f;
            for (int i = 0; i < n; i++) { float x = r.ReadUInt16() * K, y = r.ReadUInt16() * K, z = r.ReadUInt16() * K; v[i] = new Vector3(Mathf.Lerp(a.x, b.x, x), Mathf.Lerp(a.y, b.y, y), Mathf.Lerp(a.z, b.z, z)); }
            for (int i = 0; i < n; i++) { float x = r.ReadSByte(), y = r.ReadSByte(), z = r.ReadSByte(); nr[i] = new Vector3(x, y, z).normalized; }
            for (int i = 0; i < n; i++) { float x = r.ReadUInt16() * K, y = r.ReadUInt16() * K; uv[i] = new Vector2(x, y); }
            for (int i = 0; i < t.Length; i++) t[i] = r.ReadUInt16();
            var m = new Mesh { name = "aks2" }; m.SetVertices(new List<Vector3>(v)); m.SetNormals(new List<Vector3>(nr)); m.SetUVs(0, new List<Vector2>(uv)); m.SetTriangles(t, 0); m.RecalculateBounds();
            if (cpMat == null) { cpMat = Kit.LitTex(Color.white, Resources.Load<Texture2D>("karakter/cp_renk"), .38f); cpMat.name = "court_pop"; Kit.Paylas(cpMat); }
            h.mesh = m; h.mats = new[] { cpMat }; h.altY = a.y; return h;
        }
        // PlayerView.Sol/Sag ile aynı ad kuralı (dört modelin kemik adları)
        static bool Sol(string n) { return n.EndsWith(".l") || n.EndsWith("_l") || n.Contains(" l ") || n.Contains("left"); }
        static bool Sag(string n) { return n.EndsWith(".r") || n.EndsWith("_r") || n.Contains(" r ") || n.Contains("right"); }
        static GameObject HazirObj(Transform k, HazirVeri h)
        {
            var g = Kit.MeshObj("aks", k, h.mesh, h.mats[0], true); g.GetComponent<MeshRenderer>().sharedMaterials = h.mats; return g;
        }
        static bool HazirAg(Transform k, string id)
        {
            var h = Hazir(id); if (h == null || h.tur != 0) return false; HazirObj(k, h); return true;
        }

        // Sırt eşyası (pelerin): göğüs kemiğine (boynun ebeveyni) bağlanır. Çerçeve: omuz çizgisi ortası (upperarm sol/sağ),
        // birim = omuz genişliği, z=0 sırt yüzeyi (omuz yüksekliğinde gövdenin en arka noktası; BakeMesh bir kez). KayKit
        // pelerini figürün topuğuna iner (3 baş boylu gövde); bizim modellerde koşuyu ve hamleyi kapatmasın diye boyu, alt ucu
        // omuz yüksekliğinin %45'inde (diz arkası) kalacak kadar kısaltılır; omuzluk gibi kısa parçalar olduğu gibi kalır.
        // 2026-12-22: BSA4 ürünler (pelerin, kanat, kuyruk, jetpack…) aynı çerçeveyi kullanır ama deri ağıdır, Game/SirtAg.cs kurar.
        public static Transform Sirt(Transform model, Vector3 dikey, string id, string beden = null)
        {
            bool yeni = SirtAg.Var(id); var h = yeni ? null : Hazir(id); if (model == null || (!yeni && (h == null || h.tur != 1))) return null;
            Transform bas = null, goz = null, ol = null, or_ = null, boyun = null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant();
                if (t.name.StartsWith("bas__")) bas = t; else if (t.name.StartsWith("goz__")) goz = t;
                if (n.Contains("__")) continue;
                if (n.Contains("upperarm")) { if (Sol(n)) ol = t; else if (Sag(n)) or_ = t; }
                if (boyun == null && n.Contains("neck")) boyun = t;
            }
            if (ol == null || or_ == null || boyun == null || boyun.parent == null) return null;
            Vector3 up = dikey.normalized;
            Vector3 ileri = bas != null && goz != null ? Vector3.ProjectOnPlane(goz.position - bas.position, up) : Vector3.zero;
            if (ileri.sqrMagnitude < 1e-8f) ileri = Vector3.ProjectOnPlane(model.forward, up);
            ileri.Normalize(); var sag = Vector3.Cross(up, ileri);
            Vector3 om = (ol.position + or_.position) * .5f; float w = Vector3.ProjectOnPlane(ol.position - or_.position, up).magnitude;
            if (w < 1e-4f) return null;
            if (yeni) return SirtAg.Kur(model, boyun.parent, om, Quaternion.LookRotation(ileri, up), w, id, beden);
            float arka = 0; bool bulundu = false;
            foreach (var rd in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (!rd.enabled || rd.sharedMesh == null) continue;
                string et = PlayerView.Etiket(rd.gameObject.name); if (et == "bant" || et == "bilek" || rd.name.StartsWith("raket")) continue;
                var m = new Mesh(); rd.BakeMesh(m, true); var M = Matrix4x4.TRS(rd.transform.position, rd.transform.rotation, Vector3.one);
                foreach (var v in m.vertices)
                {
                    var d = M.MultiplyPoint3x4(v) - om;
                    if (Mathf.Abs(Vector3.Dot(d, up)) > .12f * w || Mathf.Abs(Vector3.Dot(d, sag)) > .3f * w) continue;
                    float z = Vector3.Dot(d, ileri); if (!bulundu || z < arka) { arka = z; bulundu = true; }
                }
                Object.Destroy(m);
            }
            if (!bulundu) arka = -.25f * w;
            float omuzY = Vector3.Dot(om - model.position, up);
            float boy = h.altY < -.8f ? Mathf.Min(1f, .55f * omuzY / (w * -h.altY)) : 1f;
            var kok = new GameObject("sirt").transform; kok.SetParent(boyun.parent, true);
            kok.position = om + ileri * (arka - .01f * w); kok.rotation = Quaternion.LookRotation(ileri, up);
            float ls = boyun.parent.lossyScale.x; kok.localScale = new Vector3(w, w * boy, w) / Mathf.Max(1e-5f, ls);
            HazirObj(kok, h);
            if (h.altY < -.8f) kok.gameObject.AddComponent<PelerinSalinim>();
            return kok;
        }

        // Kol eşyası (2026-11-12, kalkan; tur 2): raketsiz (sol) ön kol kemiğine bağlanır, kolla birlikte döner. Çerçeve: köken ön kolun
        // ortasında KOL YÜZEYİNDE, +z koldan dışarı (gövdenin tersi), +y bileğe doğru, birim = ön kol boyu × KOL_OLCEK. Kol kalınlığı
        // tipten tipe değişir (güçlü tipin kolu atletinkinden kalın): yüzey, boşta pozunda pişirilen derinin dışa bakan en uç noktasından
        // ölçülür (Sirt ile aynı yöntem); kalkanın arka yüzü oraya oturur, kola gömülmez ve havada durmaz. Gövde iç tarafta kaldığı
        // için ölçüye girmez (yalnız dışa doğru bileşene bakılır).
        const float KOL_OLCEK = 1.7f, KOL_BOSLUK = .05f, KOL_BILEK = .12f;
        public static Transform Kol(Transform model, Vector3 dikey, string id, bool solak = false)
        {
            bool yeni = SirtAg.Var(id); var h = yeni ? null : Hazir(id); if (model == null || (!yeni && (h == null || h.tur != 2))) return null;   // yeni: dokulu ağ (2026-12-23, SirtAg.Duz)
            Transform bas = null, goz = null, ust = null, on = null, el = null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant();
                if (t.name.StartsWith("bas__")) bas = t; else if (t.name.StartsWith("goz__")) goz = t;
                if (n.Contains("__")) continue;
                if (ust == null && n.Contains("upperarm") && (solak ? Sag(n) : Sol(n))) ust = t;   // raketsiz kol
            }
            if (ust == null) return null;
            foreach (var t in ust.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant(); if (n.Contains("__")) continue;
                if (on == null && (n.Contains("forearm") || n.Contains("lowerarm"))) on = t;
                else if (on != null && el == null && t.IsChildOf(on) && (n.Contains("hand") || n.Contains("wrist")) && !n.Contains("ik") && !n.Contains("slot")) el = t;
            }
            if (on == null || el == null) return null;
            Vector3 up = dikey.normalized, eks = el.position - on.position; float L = eks.magnitude; if (L < 1e-4f) return null; eks /= L;
            Vector3 ileri = bas != null && goz != null ? Vector3.ProjectOnPlane(goz.position - bas.position, up) : Vector3.zero;
            if (ileri.sqrMagnitude < 1e-8f) ileri = Vector3.ProjectOnPlane(model.forward, up);
            ileri.Normalize(); var sag = Vector3.Cross(up, ileri); if (solak) sag = -sag;
            Vector3 dis = Vector3.ProjectOnPlane(-sag, eks);   // sol kolun dışı = figürün solu, ön kol eksenine dik
            if (dis.sqrMagnitude < .04f) dis = Vector3.ProjectOnPlane(-ileri, eks);   // kol tam yana açıksa: arka yüz
            dis.Normalize(); var yan = Vector3.Cross(eks, dis);
            Vector3 orta = on.position + eks * L * .5f; float yuzey = 0; bool bulundu = false;
            foreach (var rd in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (!rd.enabled || rd.sharedMesh == null) continue;
                string et = PlayerView.Etiket(rd.gameObject.name); if (et == "bilek" || rd.name.StartsWith("raket")) continue;
                var m = new Mesh(); rd.BakeMesh(m, true); var M = Matrix4x4.TRS(rd.transform.position, rd.transform.rotation, Vector3.one);
                foreach (var v in m.vertices)
                {
                    var d = M.MultiplyPoint3x4(v) - orta;
                    if (Mathf.Abs(Vector3.Dot(d, eks)) > .3f * L || Mathf.Abs(Vector3.Dot(d, yan)) > .45f * L) continue;
                    float z = Vector3.Dot(d, dis); if (z > .8f * L) continue;   // kola ait olmayan uzak nokta
                    if (!bulundu || z > yuzey) { yuzey = z; bulundu = true; }
                }
                Object.Destroy(m);
            }
            // 2026-11-12: ölçü kol yüzeyini bulamazsa (ince kollu tipte kutuya yalnız gövde noktası düşerse değer eksi çıkar) kalkan kolun
            // içine ya da gövdeyle kol arasına gömülür; makul aralığın dışındaki ölçü yerine tipik kol yarıçapı kullanılır.
            if (!bulundu || yuzey < .08f * L || yuzey > .5f * L) yuzey = .22f * L;
            var kok = new GameObject("kol").transform; kok.SetParent(on, true);
            // 2026-11-12 (yasin: "kalkan güzel gözükmüyor"): 1,8 ölçekli düz plaka gövdeyi kesiyordu. Kalkan küçüldü (1,7; çizim yarıçapı .62 → .56), bileğe doğru kaydı
            // (dirsek tarafı üst kola ve gövdeye girmesin) ve koldan kayış payı kadar açık durur; kayışlar boşluğu doldurur.
            kok.position = orta + dis * (yuzey + KOL_BOSLUK * L) + eks * (KOL_BILEK * L); kok.rotation = Quaternion.LookRotation(dis, eks);
            float ls = on.lossyScale.x; kok.localScale = Vector3.one * (L * KOL_OLCEK / Mathf.Max(1e-5f, ls));
            var g = yeni ? SirtAg.Duz(kok, id) : HazirObj(kok, h); g.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return kok;
        }

        // Bel eşyası (2026-11-12; tur 3): leğen kemiğine bağlanır (etek, kemer, kuyruk, simit). Çerçeve: köken iki kalça ekleminin ortasının
        // BEL_YUK birim üstü, +y yukarı, +z öne, birim = kalça eklemleri arası (tiple ölçeklenir: güçlü tipte geniş, kadında dar). Deriden
        // bel ölçmek denendi (tool/karakter/aks_giy.py): ağırlık boyaması tipten tipe değiştiği için tutarsız çıktı; kemik ölçüsü dört
        // oyuncak tipinde gövdeyi yarı genişlik ≈ .75, öne ≈ .65, arkaya ≈ .45 veriyor, eşyalar bu paya göre çizilir (ozel_aksesuar.py).
        const float BEL_YUK = .25f;
        public static Transform Bel(Transform model, Vector3 dikey, string id, string beden = null)
        {
            if (SirtAg.Var(id)) return Sirt(model, dikey, id, beden);   // 2026-12-23: tütü, yaprak etek, ejderha kuyruğu, havlu gövde yüzeyine uyar
            var h = Hazir(id); if (model == null || h == null || h.tur != 3) return null;
            Transform bas = null, goz = null, legen = null, sol = null, sag = null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant();
                if (t.name.StartsWith("bas__")) bas = t; else if (t.name.StartsWith("goz__")) goz = t;
                if (n.Contains("__") || n.Contains("ik") || n.Contains("twist")) continue;
                if (legen == null && (n.Contains("pelvis") || n.Contains("hips"))) legen = t;
                if (n.Contains("thigh") || n.Contains("upleg")) { if (sol == null && Sol(n)) sol = t; else if (sag == null && Sag(n)) sag = t; }
            }
            if (legen == null || sol == null || sag == null) return null;
            Vector3 up = dikey.normalized; float w = (sol.position - sag.position).magnitude; if (w < 1e-4f) return null;
            Vector3 ileri = bas != null && goz != null ? Vector3.ProjectOnPlane(goz.position - bas.position, up) : Vector3.zero;
            if (ileri.sqrMagnitude < 1e-8f) ileri = Vector3.ProjectOnPlane(model.forward, up);
            var kok = new GameObject("bel").transform; kok.SetParent(legen, true);
            kok.position = (sol.position + sag.position) * .5f + up * (BEL_YUK * w); kok.rotation = Quaternion.LookRotation(ileri.normalized, up);
            float ls = legen.lossyScale.x; kok.localScale = Vector3.one * (w / Mathf.Max(1e-5f, ls));
            var g = HazirObj(kok, h); g.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return kok;
        }

        // Maskot bacağı (2026-12-22, yasin: "Evet, geçir"): dolap ayakkabılarının bilek ağzı ve koncu Sprint çorabına göre örülü; kedide
        // çizme ve botun, Tüycük'te hepsinin içinden bacak çıkıyordu. Bacağın ayakkabı çerçevesindeki kesiti iki yükseklikte (y .45 ve .80)
        // yazılı: dışa kayma, ileri kayma, yarı en, yarı boy; önce sol, sonra sağ ayak (tool/karakter/sprint/bacak_olc.py). Ağız ve konç
        // Sprint kesitinden maskotun kesitine taşınır; taban, burun ve burundaki süsler yerinde kalır.
        static readonly float[] BACAK_SPRINT = { -0.004f, -0.249f, 0.264f, 0.154f, -0.055f, -0.188f, 0.308f, 0.190f, -0.004f, -0.242f, 0.264f, 0.156f, -0.065f, -0.103f, 0.317f, 0.200f };
        static readonly float[] BACAK_BOCEK = { -0.073f, -0.259f, 0.238f, 0.098f, -0.143f, -0.175f, 0.320f, 0.140f, -0.071f, -0.255f, 0.239f, 0.096f, -0.126f, -0.099f, 0.332f, 0.151f };
        static readonly float[] BACAK_KALIN = { -0.020f, -0.251f, 0.378f, 0.164f, -0.079f, -0.174f, 0.465f, 0.212f, -0.021f, -0.241f, 0.383f, 0.162f, -0.064f, -0.097f, 0.481f, 0.228f };
        static readonly float[] BACAK_TUYCUK = { 0.003f, -0.256f, 0.421f, 0.206f, -0.074f, -0.160f, 0.450f, 0.226f, 0.003f, -0.246f, 0.421f, 0.213f, -0.062f, -0.080f, 0.450f, 0.241f };
        static float[] Bacak(string ad)
        {
            switch (ad)
            {
                case "hamambocegi": case "hamambocegi_erkek": return BACAK_BOCEK;
                case "kedi": case "panda": case "robot": case "tavsan": return BACAK_KALIN;
                case "tuycuk": return BACAK_TUYCUK;
                default: return null;
            }
        }
        static float Yumusak(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        static Mesh BacagaUydur(Mesh asil, string id, float[] b, int s)
        {
            return Onb("bacak_" + id + "_" + (b == BACAK_BOCEK ? "b" : b == BACAK_KALIN ? "k" : "t") + s, () =>
            {
                var m = Object.Instantiate(asil); var v = m.vertices; float yon = s == 0 ? -1 : 1; int o = s * 8;
                for (int i = 0; i < v.Length; i++)
                {
                    var p = v[i]; float q = Yumusak(.10f, .42f, p.y) * (1 - Yumusak(.02f, .16f, p.z)); if (q <= 0) continue;
                    float t = Mathf.Clamp((p.y - .45f) / .35f, 0, 1.3f); System.Func<float[], int, float> al = (d, k) => Mathf.LerpUnclamped(d[o + k], d[o + 4 + k], t);
                    float x = yon * al(b, 0) + (p.x - yon * al(BACAK_SPRINT, 0)) * (al(b, 2) + .05f) / (al(BACAK_SPRINT, 2) + .05f);
                    float z = al(b, 1) + (p.z - al(BACAK_SPRINT, 1)) * (al(b, 3) + .03f) / (al(BACAK_SPRINT, 3) + .03f);
                    v[i] = new Vector3(Mathf.Lerp(p.x, x, q), p.y, Mathf.Lerp(p.z, z, q));
                }
                m.vertices = v; m.RecalculateBounds(); return m;
            });
        }
        // Ayakkabı görünümü (2026-11-14; tur 4): her ayağa bir kopya, ekipman ayakkabısının yerine. Çerçeve ekipman ayakkabısının
        // kendisinden ölçülür (ayakkabı ağı BakeMesh, ayak yere basarken; tip ve ayakkabı modeli ne olursa olsun aynı yol): sağ/sol
        // ayrı, zemin düzleminde temel bileşen yönü = burun (ileriye çevrilir), köken taban ortası, birim = ayakkabı boyu, x ekseni
        // ayakkabı enine gerilir. Ölçüden sonra ekipman ayakkabısı gizlenir; görünüm ayak kemiğine bağlanır, ayakla döner.
        // Ayakkabı parçası olmayan modelde (Sade, Tüycük) ölçü yok: null döner, figür ekipman ayakkabısıyla kalır.
        // tool/karakter/aks_giy.py aynı ölçüyü Blender'da yapar (önizleme). Yalnız görünüş: Core'a hiçbir değer gitmez.
        public static Transform[] Ayak(Transform model, Vector3 dikey, string id, string modelAd = null, Color? renk = null)
        {
            var h = SirtAg.Ayak(id, renk) ?? Hazir(id); if (model == null || h == null || h.tur != 4) return null;
            Transform bas = null, goz = null, ayakL = null, ayakR = null; SkinnedMeshRenderer ayk = null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant();
                if (t.name.StartsWith("bas__")) bas = t; else if (t.name.StartsWith("goz__")) goz = t;
                if (n.Contains("__")) { if (ayk == null && t.gameObject.activeInHierarchy && PlayerView.Etiket(t.name) == "ayakkabi") ayk = t.GetComponent<SkinnedMeshRenderer>(); continue; }
                if (n.Contains("foot") && !n.Contains("ik") && !n.Contains("roll") && !n.Contains("step")) { if (ayakL == null && Sol(n)) ayakL = t; else if (ayakR == null && Sag(n)) ayakR = t; }
            }
            if (ayk == null || ayk.sharedMesh == null || ayakL == null || ayakR == null) return null;
            Vector3 up = dikey.normalized;
            Vector3 ileri = bas != null && goz != null ? Vector3.ProjectOnPlane(goz.position - bas.position, up) : Vector3.zero;
            if (ileri.sqrMagnitude < 1e-8f) ileri = Vector3.ProjectOnPlane(model.forward, up);
            ileri.Normalize(); var sag = Vector3.Cross(up, ileri);
            // r179 (ekran turu): TRS(konum, dönüş, 1) ile dünyaya çevrilen pişmiş ağ ayakkabıyı ayağın önüne ve altına koydu: oyuncak
            // FBX'te ölçek modelin üst düğümünde, BakeMesh onu (r65 bant notundaki gibi) taşımıyor. İki dönüşüm de denenir; iki
            // tarafın ağırlık merkezi ayak kemiklerine en yakın düşen seçilir (ölçek nerede durursa dursun doğru olan kazanır).
            var m = new Mesh(); ayk.BakeMesh(m, false); var ham = m.vertices; Object.Destroy(m); if (ham.Length < 8) return null;
            var adaylar = new[] { ayk.transform.localToWorldMatrix, Matrix4x4.TRS(ayk.transform.position, ayk.transform.rotation, Vector3.one) };
            Vector3[] v = null; Vector3 cx = Vector3.zero; float enIyi = float.MaxValue;
            foreach (var M in adaylar)
            {
                var w = new Vector3[ham.Length]; Vector3 c = Vector3.zero; for (int i = 0; i < ham.Length; i++) { w[i] = M.MultiplyPoint3x4(ham[i]); c += w[i]; } c /= ham.Length;
                Vector3 cl = Vector3.zero, cr = Vector3.zero; int nl = 0, nr = 0; var ls = Vector3.Cross(up, ileri);
                for (int i = 0; i < w.Length; i++) { if (Vector3.Dot(w[i] - c, ls) < 0) { cl += w[i]; nl++; } else { cr += w[i]; nr++; } }
                if (nl == 0 || nr == 0) continue; cl /= nl; cr /= nr;
                float e = Mathf.Min((cl - ayakL.position).magnitude + (cr - ayakR.position).magnitude, (cl - ayakR.position).magnitude + (cr - ayakL.position).magnitude);
                if (e < enIyi) { enIyi = e; v = w; cx = c; }
            }
            if (v == null) return null;
            var kok = new List<Transform>();
            for (int s = 0; s < 2; s++)
            {
                float sg = s == 0 ? -1 : 1; Transform kemik = Vector3.Dot(ayakL.position - cx, sag) * sg > 0 ? ayakL : ayakR;
                // zemin düzleminde temel bileşen (2B kovaryans): ayağın dışa dönük açısı da yakalanır
                double mf = 0, ml = 0; int say = 0;
                for (int i = 0; i < v.Length; i++) { var d = v[i] - cx; if (Vector3.Dot(d, sag) * sg <= 0) continue; mf += Vector3.Dot(d, ileri); ml += Vector3.Dot(d, sag); say++; }
                if (say < 4) continue; mf /= say; ml /= say;
                double sff = 0, sll = 0, sfl = 0;
                for (int i = 0; i < v.Length; i++) { var d = v[i] - cx; if (Vector3.Dot(d, sag) * sg <= 0) continue; double a = Vector3.Dot(d, ileri) - mf, b = Vector3.Dot(d, sag) - ml; sff += a * a; sll += b * b; sfl += a * b; }
                float th = .5f * Mathf.Atan2((float)(2 * sfl), (float)(sff - sll));
                Vector3 f = (ileri * Mathf.Cos(th) + sag * Mathf.Sin(th)).normalized, l = Vector3.Cross(up, f);
                float f0 = float.MaxValue, f1 = float.MinValue, l0 = float.MaxValue, l1 = float.MinValue, y0 = float.MaxValue;
                for (int i = 0; i < v.Length; i++)
                {
                    var d = v[i] - cx; if (Vector3.Dot(d, sag) * sg <= 0) continue;
                    float a = Vector3.Dot(d, f), b = Vector3.Dot(d, l); f0 = Mathf.Min(f0, a); f1 = Mathf.Max(f1, a); l0 = Mathf.Min(l0, b); l1 = Mathf.Max(l1, b); y0 = Mathf.Min(y0, Vector3.Dot(v[i], up));
                }
                float L = f1 - f0, W = l1 - l0; if (L < 1e-4f) continue;
                Vector3 o = cx + f * ((f0 + f1) * .5f) + l * ((l0 + l1) * .5f); o += up * (y0 - Vector3.Dot(o, up));
                var k = new GameObject(s == 0 ? "ayak_sol" : "ayak_sag").transform; k.SetParent(kemik, false);
                k.position = o; k.rotation = Quaternion.LookRotation(f, up);
                // x = en, y ve z = boy; kemiğin ölçeğine bölünür (oyuncak FBX'te kemik ölçeği 1 değil; Bel ile aynı varsayım: kemik ölçeği eşit)
                k.localScale = new Vector3(W, L, L) / Mathf.Max(1e-5f, kemik.lossyScale.x);
                Transform baldir = kemik.parent; var bk = Bacak(modelAd); var ag = bk != null ? BacagaUydur(h.mesh, id, bk, s) : h.mesh;
                if (h.konc && baldir != null)
                {   // Konç (2026-12-22, yasin: "ayak bilekleri ... anatomiye uygun olmalı"): çizme, bot ve paten ayakla birlikte dönünce koncu
                    // baldırdan ayrılıyordu. Bileğin üstü baldır kemiğini, altı ayağı izler; arası yumuşak geçer (ağırlık Coz'da).
                    var ust = new GameObject(s == 0 ? "konc_sol" : "konc_sag").transform; ust.SetParent(baldir, false); ust.position = k.position; ust.rotation = k.rotation;
                    ust.localScale = new Vector3(W, L, L) / Mathf.Max(1e-5f, baldir.lossyScale.x);
                    var go = new GameObject("aks"); go.transform.SetParent(k, false); go.layer = kemik.gameObject.layer;
                    var sk = go.AddComponent<SkinnedMeshRenderer>(); sk.sharedMesh = ag; sk.sharedMaterials = h.mats; sk.bones = new[] { k, ust }; sk.rootBone = k;
                    var sb = ag.bounds; sb.Expand(.5f); sk.localBounds = sb; sk.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                }
                else { var ho = HazirObj(k, h); ho.GetComponent<MeshFilter>().sharedMesh = ag; ho.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }
                kok.Add(k);
            }
            ayk.enabled = false;   // ekipman ayakkabısı görünmez (ağı ve kemiği durur: ayak kilidi ve tanı bundan etkilenmez)
            return kok.ToArray();
        }

        // Sarım yönü elle tutturulmaz: her ağ iki yüzlü yazılır (arka yüz ters normalle ayrı köşeler), hangi taraftan bakılsa dolu.
        static Mesh IkiYuz(Mesh m)
        {
            var v = new List<Vector3>(m.vertices); var nr = new List<Vector3>(m.normals); var t = new List<int>(m.triangles); int n = v.Count, tn = t.Count;
            for (int i = 0; i < n; i++) { v.Add(v[i]); nr.Add(-nr[i]); }
            for (int i = 0; i < tn; i += 3) { t.Add(t[i] + n); t.Add(t[i + 2] + n); t.Add(t[i + 1] + n); }
            var o = new Mesh(); o.SetVertices(v); o.SetNormals(nr); o.SetTriangles(t, 0); o.RecalculateBounds();
            Object.Destroy(m); return o;   // ara ağ sahipsiz kalıyordu (2026-11-15)
        }
        // 2026-11-15 (inceleme turu): yordamsal ağlar her figür kurulumunda baştan yapılıyor, PlayerView.Sil yalnız malzemeleri
        // topladığı için Dolap'taki her deneme dokunuşu iki Mesh'i maç perdesine kadar sahipsiz bırakıyordu. Parametreler sabit
        // (5 çağrı yeri), ağ paylaşılır: anahtarla kalıcı önbellek. UnloadUnusedAssets dokunmasın diye işaretli; figür ağı
        // silmez (sharedMesh), tek kopya oyun boyu yaşar (birkaç KB).
        static readonly Dictionary<string, Mesh> ycache = new Dictionary<string, Mesh>();
        static Mesh Onb(string a, System.Func<Mesh> yap)
        {
            Mesh m; if (ycache.TryGetValue(a, out m) && m != null) return m;
            m = yap(); m.name = "aks_" + a; m.hideFlags = HideFlags.DontUnloadUnusedAsset; ycache[a] = m; return m;
        }
        // ---- yordamsal ağlar (birim ölçüde; kök ölçeği baş yarıçapı) ----
        static Mesh Koni(int n)
        {
            var v = new List<Vector3>(); var t = new List<int>();
            v.Add(new Vector3(0, 1, 0)); for (int i = 0; i < n; i++) { float a = 2 * Mathf.PI * i / n; v.Add(new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a))); }
            for (int i = 0; i < n; i++) { int a = 1 + i, b = 1 + (i + 1) % n; t.Add(0); t.Add(b); t.Add(a); }
            var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); return IkiYuz(m);
        }
        // Halka: xy düzleminde yarıçap R, kesit yarıçapı rr (gözlük çerçevesi, korsan bandının kayışı).
        static Mesh Halka(int n, int k, float R, float rr)
        {
            var v = new List<Vector3>(); var t = new List<int>();
            for (int i = 0; i < n; i++)
            {
                float a = 2 * Mathf.PI * i / n; var c = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0);
                for (int j = 0; j < k; j++) { float b = 2 * Mathf.PI * j / k; v.Add(c * (R + rr * Mathf.Cos(b)) + Vector3.forward * rr * Mathf.Sin(b)); }
            }
            for (int i = 0; i < n; i++) for (int j = 0; j < k; j++)
                {
                    int a = i * k + j, b = ((i + 1) % n) * k + j, c = ((i + 1) % n) * k + (j + 1) % k, d = i * k + (j + 1) % k;
                    t.Add(a); t.Add(b); t.Add(c); t.Add(a); t.Add(c); t.Add(d);
                }
            var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); return IkiYuz(m);
        }
        // Tüp: noktalar boyunca değişen yarıçap (kulaklık yayı, kask tüyü).
        static Mesh Tup(Vector3[] p, float[] r, int k)
        {
            var v = new List<Vector3>(); var t = new List<int>(); int n = p.Length;
            for (int i = 0; i < n; i++)
            {
                var d = (p[Mathf.Min(n - 1, i + 1)] - p[Mathf.Max(0, i - 1)]).normalized;
                var u = Vector3.Cross(d, Mathf.Abs(d.y) < .9f ? Vector3.up : Vector3.right).normalized; var w = Vector3.Cross(d, u);
                for (int j = 0; j < k; j++) { float a = 2 * Mathf.PI * j / k; v.Add(p[i] + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * r[i]); }
            }
            for (int i = 0; i < n - 1; i++) for (int j = 0; j < k; j++)
                {
                    int a = i * k + j, b = (i + 1) * k + j, c = (i + 1) * k + (j + 1) % k, d = i * k + (j + 1) % k;
                    t.Add(a); t.Add(c); t.Add(b); t.Add(a); t.Add(d); t.Add(c);
                }
            var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); return IkiYuz(m);
        }
    }
}
