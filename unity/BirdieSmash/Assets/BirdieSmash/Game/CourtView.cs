// Kort: BWF ölçülü zemin ve çizgiler (13,40 × 6,10 m; tekler yan çizgisi 0,46 m içeride; kısa servis 1,98 m; çiftler
// uzun servis 0,76 m), direkler. Çizgiler 4 cm, zeminden 2 mm yukarıda (z-fighting yok).
// 2026-10-24 (HTML ile aynı kararlar):
//  - Saha temaları (yasin 2026-10-21): salon, turnuva, okul (ahşap), gece. Yalnız görünüm değişir, fizik aynı; kariyerde
//    saha basamağın mekânından gelir.
//  - Seyirci yalnız rakibin arkasında (yasin 2026-10-22, HTML 429f48a): dip çizginin gerisinde 0,8 m reklam panosu, üstünden
//    görünen 2 sıra oturan seyirci; yanlarda tribün yok (yayın görüntüsünde yanlar boş). Doluluk sahaya göre.
//  - Yayın ışığı (HTML dd0994d, seçenek C): kortun dışı kararır, kort üstü aydınlık; file çevresinde üç tavan lambası havuzu.
//  - Hakem sandalyeleri: baş hakem filenin bir ucunda yüksek sandalyede, servis hakemi karşı uçta alçak sandalyede,
//    yanında 1,15 m servis ölçeri. Hakem figürleri GameRoot'ta (oyuncularla aynı FBX).
//  - File iki yarı arasında: 3B sahnede derinlik sırası kendiliğinden doğru (HTML'de ressam sırası elle kuruluyordu).
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    // 2026-12-18: zemin dokusu (0 düz, 2 asfalt; tahta ayrıca), komsu (yanlarda iki komşu kort: kulüp salonu).
    public class Saha { public string ad, kort, tek, cevre, ust; public bool tahta, neon, komsu; public float dol; public int doku; }

    public static partial class CourtView   // 2026-12-22 partial: yakın uç (Game/CourtYakinUc.cs)
    {
        public static readonly Dictionary<string, Saha> SAHA = new Dictionary<string, Saha> {
            // Renkler (2026-10-26, yasin "sahalar aslında uygun çizilmeli, renkler de o şekilde olmalı"): gerçek kort gibi tek
            // renk yeşil mat (BWF onaylı matlar yeşil; tekler bandı ayrı renk DEĞİL), mat yanda 0,5 m, dipte 1 m taşar
            // (BWF tesis şartnamesi), dışı koyu zemin. Turnuvada mavi zemin (yayın görüntüsü), okulda ahşap, gecede koyu mavi.
            {"salon",  new Saha{ad="Salon",kort="#2e7a4f",tek="#2e7a4f",cevre="#2b3a42",ust="#11181d",dol=.6f}},
            {"turnuva",new Saha{ad="Turnuva",kort="#237a4b",tek="#237a4b",cevre="#1d3b6e",ust="#0b1424",dol=.92f}},
            {"okul",   new Saha{ad="Okul (ahşap)",kort="#b98451",tek="#b98451",cevre="#8a5a33",ust="#21170f",tahta=true,dol=.3f}},
            {"park",   new Saha{ad="Gece",kort="#2d5e7d",tek="#2d5e7d",cevre="#1b2a38",ust="#090f18",dol=.38f}},
            // Neon salon (2026-11-26, yasin örnek görselle: "Ekte eklediğim görsele benzer bir saha atmosferi yaratılmalı"): koyu
            // mavi-mor salon, yeşil mat, parlayan açık camgöbeği çizgiler, yanlarda neon panolar ve bulanık ışık lekeleri. Kort ölçüsü,
            // fizik ve topun arkasındaki koyu orta şerit (beyaz tüy okunsun, 6 Kas kuralı) aynı; değişen yalnız ışık ve renk.
            // 26 Kas ikinci tur (ilk gerçek kare r274): oyun kamerası yukarıdan bakar, arka duvar görünmez; kare Salon'dan zor
            // ayrılıyordu. Mat koyulaştı, yayın ışığı kısıldı (1,6 → 1,05, 44°), yan renkli ışıklar korta yaklaştı ve güçlendi,
            // atmosfer kortun kendisinde okunur. Aynı gün akşam (yasin TF'de: "saha çizimleri profesyonel olmalı, neon saha çizimi
            // bulanık olmuş"): çizgi halesi 40 cm'lik bulanık banttı; çizgi keskin beyaz kalır, hale yalnız 10 cm ve %40 (ışıma ölçülü).
            {"neon",   new Saha{ad="Neon salon",kort="#22705a",tek="#22705a",cevre="#1d1b4c",ust="#0c0a2a",dol=.7f,neon=true}},
            // Amatör sahalar (2026-12-18, yasin: "Yeni amatör sahalar eklenebilir"). Ölçü, çizgi (Court.Cizgiler) ve fizik aynı;
            // değişen zemin ve çevre. Kulüp salonu: üç kortlu salonun ortası, kiremit rengi PU zemin, iki yanda komşu kortların
            // çizgisi ve filesi, az seyirci, floresan tavan. Sokak kortu: mahalle aralığında asfalta boyanmış kort, tuğla duvar,
            // ampul zinciri ve sokak lambası. Topun arkası koyu kalır (6 Kas kuralı: beyaz tüy okunsun).
            {"kulup",  new Saha{ad="Kulüp salonu",kort="#a5503a",tek="#a5503a",cevre="#5d5852",ust="#15171a",dol=.14f,komsu=true}},
            {"sokak",  new Saha{ad="Sokak kortu",kort="#44484e",tek="#44484e",cevre="#2e3136",ust="#0e0f13",dol=.32f,doku=2}}};
        public static readonly string[] SIRA = { "neon", "salon", "turnuva", "okul", "park", "kulup", "sokak" };
        public const string AKIS = "akis_cizgileri";
        public static string SonSaha;   // son kurulan kortun sahası (kariyerde Ayar.saha değil, turun mekânı)

        public static GameObject Build(Transform root, string sahaId, out Color clear)
        {
            Saha T; if (!SAHA.TryGetValue(sahaId ?? "salon", out T)) T = SAHA["salon"];
            // Tur mekânında kortun çevresi manzaranın zeminidir (yasin 2026-11-30 gece: "kortun o görselle entegre olması lazım,
            // sırıtmamalı o ortam"). Arka duvar şehir/sahil/salon iken kortun dışı her turda aynı gri-mavi salon zeminiydi; kort
            // manzaraya yapıştırılmış gibi duruyordu. Çevre zemin ve dış zemin rengi görseldeki zeminden (ahşap, teras taşı, iskele,
            // kırmızı halı…) alınır, tavan ışığı manzaranın tonuna kayar (30 Kas %20, 1 Ara %45 + manzara dolgusu, Isik). Kort matı, çizgiler, fizik, tribün ve topun
            // arkasındaki koyuluk aynı (çevre görseldeki rengin ~%55'i: yayın ışığı altında görseldeki tona çıkar, beyaz tüy okunur).
            string cevreHex = T.cevre, ustHex = T.ust; mekanIsik = null; mekanDolgu = null;
            if (CevreTur >= 0 && CevreTur < MEKAN_ZEMIN.Length && Resources.Load<Texture2D>("ui/mekan_" + (CevreTur + 1)) != null)
            { cevreHex = MEKAN_ZEMIN[CevreTur][0]; ustHex = MEKAN_ZEMIN[CevreTur][1]; mekanIsik = MEKAN_ZEMIN[CevreTur][2]; mekanDolgu = MEKAN_DOLGU[CevreTur]; }
            var k = new GameObject("kort_" + sahaId).transform; k.SetParent(root, false); clear = Kit.Hex(ustHex);
            var arena = Kit.Prim(PrimitiveType.Plane, "salon", k, new Vector3(0, -.012f, 0), new Vector3(6, 1, 6), Kit.Lit(Kit.Hex(ustHex), .05f));
            arena.GetComponent<Renderer>().receiveShadows = true;
            // Çevre zemin: kulüp salonunda üç kortu da taşıyacak genişlikte; tahta ve asfalt sahalarda kortla aynı dokunun koyusu
            // (desen dünya ölçüsünde hizalı, kort kenarında kesilmez: ZeminDoku).
            float cg = T.komsu ? 3 * Court.CW + 2 * KOMSU_ARA + 3.2f : Court.CW + 3.2f, cu = Court.L + 4.2f;
            var cm = T.tahta ? Kit.LitTex(Color.white, Parke(Kit.Hex(cevreHex)), .45f) : T.doku == 2 ? Kit.LitTex(Color.white, Asfalt(Kit.Hex(cevreHex)), .08f) : Kit.Lit(Kit.Hex(cevreHex), .2f);
            var cevre = Kit.Prim(PrimitiveType.Cube, "cevre", k, new Vector3(0, -.008f, 0), new Vector3(cg, .01f, cu), cm);
            if (T.tahta) ZeminDoku(cevre, cg, cu, PARKE_EN, PARKE_BOY); else if (T.doku == 2) ZeminDoku(cevre, cg, cu, 1.6f, 1.6f);
            cevre.GetComponent<Renderer>().receiveShadows = true;
            if (T.neon)
            {   // Neon kenar tüpü: çevre zeminin dış sınırında pembe parlayan şerit (yukarıdan bakan kamerada da görünen tek neon
                // imza). Eklemeli, yerden 3 mm; uzun kenarlar u, kısa kenarlar v doğrultusunda sönen dokuyla.
                float gx = (Court.CW + 3.2f) / 2, gy = (Court.L + 4.2f) / 2; var pembe = new Color(1f, .3f, .8f, .6f);
                foreach (float yon in new[] { -1f, 1f })
                {
                    Kit.Prim(PrimitiveType.Cube, "neon_tup", k, new Vector3(yon * gx, -.003f, 0), new Vector3(.36f, .002f, gy * 2), Kit.Additive(pembe, SeritTex()));
                    Kit.Prim(PrimitiveType.Cube, "neon_tup", k, new Vector3(0, -.003f, yon * gy), new Vector3(gx * 2, .002f, .36f), Kit.Additive(pembe, SeritTex(true)));
                }
            }
            // Kort zemini: çizgilerin dışında yanda 0,5 m, dipte 1 m güvenlik alanı (BWF tesis şartnamesi), hepsinde aynı.
            // Parke (2026-12-18, yasin: "parkeli sahamızı da yenileyelim onun görüntüsünü beğenmiyorum"): eski doku 76 cm'lik sekiz
            // kalın tahtaydı, derzleri koyu; kamera boyuna baktığı için kort baştan sona kalın dikey çizgilerle bölünüyordu. Yeni
            // doku gerçek spor parkesi: 7 cm'lik akçaağaç lamelleri, şaşırtmalı tahta ekleri, lamel başına hafif ton farkı, ince
            // damar ve vernik parlaklığı (Kit.ParkeTex). Derz ve ekler çizgiden çok sönük kalır; kort çizgisiyle yarışmaz.
            float kg = Court.CW + 1f, ku = Court.L + 2f;
            Material km = T.tahta ? Kit.LitTex(Color.white, Parke(Kit.Hex(T.kort)), .5f) : T.doku == 2 ? Kit.LitTex(Color.white, Asfalt(Kit.Hex(T.kort)), .1f) : Kit.Lit(Kit.Hex(T.kort), .3f);
            var floor = Kit.Prim(PrimitiveType.Cube, "kort", k, new Vector3(0, -.004f, 0), new Vector3(kg, .01f, ku), km);
            if (T.tahta) ZeminDoku(floor, kg, ku, PARKE_EN, PARKE_BOY); else if (T.doku == 2) ZeminDoku(floor, kg, ku, 1.6f, 1.6f);
            // Mat ruloları kalktı (2026-12-18, yasin: "sahalar dikine çizgi şeklinde olmamalı"): rulolar arası %3 ton farkı (2026-11-05)
            // oyun kamerasından kortu boyuna dört şeride bölen dikey bantlar gibi okunuyordu. Mat tek düz renk; BWF çizgileri tek çizgi.
            floor.GetComponent<Renderer>().receiveShadows = true;
            if (!T.tahta && T.tek != T.kort)
            {
                var tek = Kit.Prim(PrimitiveType.Cube, "tekler", k, new Vector3(0, -.0035f, 0), new Vector3(Court.SR - Court.SL, .01f, Court.L), Kit.Lit(Kit.Hex(T.tek), .3f));
                tek.GetComponent<Renderer>().receiveShadows = true;
            }

            // Çizgiler (2026-10-26, yasin build 38 "saha doğru çizilememiş"): Unity ekran turu gösterdi ki çizgi üçgenleri aşağı
            // bakıyordu (sarım ters), yukarıdan bakan kamera arka yüzü kırpıyordu: kortta hiç çizgi görünmüyordu. Sarım
            // düzeltildi, yükseklik 6 mm (zemin 1 mm, mat üstü 1,5 mm; 15 m'deki derinlik hassasiyetinde titremesin).
            var v = new List<Vector3>(); var tr = new List<int>(); const float w = .04f, h = .006f;
            System.Action<float, float, float, float> seg = (x1, y1, x2, y2) =>
            {
                Vector3 a = Kit.W(x1, y1, h), b = Kit.W(x2, y2, h), d = (b - a).normalized, n = Vector3.Cross(Vector3.up, d) * (w / 2);
                int i = v.Count; v.Add(a - n); v.Add(a + n); v.Add(b + n); v.Add(b - n);
                tr.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
            };
            // BWF Kural 1: ölçüler çizgilerin dış kenarına, çizgi sınırladığı alana dahil. Bu yüzden çizgi ekseni kendi
            // alanının içine yarım genişlik (2 cm) kayar: dış sınır içeri, tekler kenarı tekler alanına, kısa servis ve
            // çiftler uzun servis çizgisi servis karesine. Orta çizgi iki servis karesinin ortak sınırı, ortadan geçer.
            // 2026-12-18: çizgiler tek kaynaktan (Core/Court.Cizgiler, BotMac ölçüleri denetler); menüdeki küçük kort da aynısını çizer.
            float N = Court.NET;
            foreach (var c in Court.Cizgiler()) CizgiSeg(seg, c, 0);
            var m = new Mesh { name = "cizgiler" }; m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds();
            if (T.neon)
            {   // Neon: çizgi ışık hesaplamaz (gölgede de parlak), çevresinde 5 kat genişlikte eklemeli camgöbeği hale. Hale ağı akış
                // ağıyla aynı yoldan kurulur; çizgi kenarına göre ±2,5 genişlik, yerden 1,5 mm yukarıda.
                Kit.MeshObj("cizgiler", k, m, Kit.Unlit(new Color(.94f, 1f, 1f)));
                var hv = new List<Vector3>(); for (int i = 0; i < v.Count; i += 4)
                {
                    Vector3 c0 = (v[i] + v[i + 1]) / 2, c1 = (v[i + 2] + v[i + 3]) / 2, n2 = (v[i + 1] - v[i]) * 1.3f, uz = (c1 - c0).normalized * .03f, yuk = Vector3.up * .0015f;
                    hv.Add(c0 - uz - n2 + yuk); hv.Add(c0 - uz + n2 + yuk); hv.Add(c1 + uz + n2 + yuk); hv.Add(c1 + uz - n2 + yuk);
                }
                var hm = new Mesh { name = "neon_hale" }; hm.SetVertices(hv); hm.SetTriangles(tr, 0); hm.RecalculateBounds();
                var hu = new Vector2[hv.Count]; for (int i = 0; i < hu.Length; i += 4) { hu[i] = new Vector2(0, 0); hu[i + 1] = new Vector2(1, 0); hu[i + 2] = new Vector2(1, 1); hu[i + 3] = new Vector2(0, 1); }
                hm.uv = hu; Kit.MeshObj("neon_hale", k, hm, Kit.Additive(new Color(.35f, .95f, 1f, .4f), SeritTex()));
            }
            else Kit.MeshObj("cizgiler", k, m, Kit.Lit(new Color(.95f, .97f, .95f), .2f)).GetComponent<Renderer>().receiveShadows = true;
            // Akış (HTML cizgiler(true)): üst üste tam ortada çizgiler altın olur ve nabız atar (alfa .75 + .25·sin(t/180 ms)),
            // 2,4 kat kalın. Ayrı ağ, kapalı başlar; GameRoot akışta açar ve rengini sürer.
            var av = new List<Vector3>(); for (int i = 0; i < v.Count; i += 4)
            {
                Vector3 c0 = (v[i] + v[i + 1]) / 2, c1 = (v[i + 2] + v[i + 3]) / 2, n2 = (v[i + 1] - v[i]) * 1.2f;
                av.Add(c0 - n2 + Vector3.up * .001f); av.Add(c0 + n2 + Vector3.up * .001f); av.Add(c1 + n2 + Vector3.up * .001f); av.Add(c1 - n2 + Vector3.up * .001f);
            }
            var am = new Mesh { name = "akis" }; am.SetVertices(av); am.SetTriangles(tr, 0); am.RecalculateBounds();
            var ag = Kit.MeshObj(AKIS, k, am, Kit.Clear(new Color(1, .886f, .47f, .85f))); ag.GetComponent<Renderer>().enabled = false;

            var post = Kit.Lit(Kit.Hex("#e9eef0"), .5f);
            foreach (float x in new[] { 0f, Court.CW })
                Kit.Prim(PrimitiveType.Cylinder, "direk", k, Kit.W(x, N, Court.NETP / 2), new Vector3(.04f, Court.NETP / 2, .04f), post)
                   .GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            if (T.komsu) KomsuKortlar(k, T, w, h);
            Tribun(k, T); if (Reklam.KENAR_PANO && !T.komsu && T.doku != 2) KenarPano(k); Sandalyeler(k); Isik(k, T.neon); ArkaPlan(k, sahaId ?? "salon");   // amatör sahalarda LED kenar panosu yok
            YakinUcKur(k, T, sahaId ?? "salon");   // 2026-12-22: yalnız tekrar ve maç sonu çekimlerinde açılan yakın uç (tribün, pano, duvar)
            SonSaha = sahaId ?? "salon"; SonIslem.ParlakTopla(k);   // 2026-12-19: son işlemin parlama kaynakları (yalnız ışık ve panolar)
            return k.gameObject;
        }

        // Zemin dokusu dünya ölçüsünde: tekrar boyu (en × boy m) sabit, desen küpün ortasına değil kortun eksenine hizalı; kort ve
        // çevre küpü farklı boyda olsa da lamel ve ekler kenarda kesilmeden sürer (iki küp de kortun ortasında).
        public const float PARKE_EN = .56f, PARKE_BOY = 1.12f, KOMSU_ARA = 2f;   // parke tekrarı (8 lamel × 7 cm); kulüpte kortlar arası 2 m (BWF önerisi)
        static void ZeminDoku(GameObject g, float sx, float sz, float te, float tb)
        {
            var m = g.GetComponent<Renderer>().material; float ru = sx / te, rv = sz / tb;
            m.mainTextureScale = new Vector2(ru, rv); m.mainTextureOffset = new Vector2(Mathf.Repeat(-ru / 2, 1), Mathf.Repeat(-rv / 2, 1));
        }
        static readonly Dictionary<Color, Texture2D> parkeOnbellek = new Dictionary<Color, Texture2D>(), asfaltOnbellek = new Dictionary<Color, Texture2D>();
        static Texture2D Parke(Color c) { Texture2D t; if (!parkeOnbellek.TryGetValue(c, out t) || t == null) parkeOnbellek[c] = t = Kit.ParkeTex(c); return t; }
        static Texture2D Asfalt(Color c) { Texture2D t; if (!asfaltOnbellek.TryGetValue(c, out t) || t == null) asfaltOnbellek[c] = t = Kit.AsfaltTex(c); return t; }
        // Court.Cizgiler dikdörtgeni → çizgi ekseni (uzun kenar boyunca, eni 4 cm); dx: komşu kortun yatay kayması.
        static void CizgiSeg(System.Action<float, float, float, float> seg, float[] c, float dx)
        {
            if (c[2] - c[0] >= c[3] - c[1]) { float y = (c[1] + c[3]) / 2; seg(c[0] + dx, y, c[2] + dx, y); }
            else { float x = (c[0] + c[2]) / 2; seg(x + dx, c[1], x + dx, c[3]); }
        }
        // Kulüp salonu komşuları (2026-12-18): iki yanda 2 m arayla aynı ölçüde iki kort (zemin, çizgi, direk, file). Oyunla ilgisi
        // yok: çarpıştırıcı yok, gölge yok, çizgi biraz sönük (gözü oynanan kort çeksin). Tek ağ, iki file ağı.
        static void KomsuKortlar(Transform k, Saha T, float w, float h)
        {
            var g = new GameObject("komsu_kortlar").transform; g.SetParent(k, false);
            var v = new List<Vector3>(); var tr = new List<int>();
            System.Action<float, float, float, float> seg = (x1, y1, x2, y2) =>
            {
                Vector3 a = Kit.W(x1, y1, h), b = Kit.W(x2, y2, h), d = (b - a).normalized, n = Vector3.Cross(Vector3.up, d) * (w / 2);
                int i = v.Count; v.Add(a - n); v.Add(a + n); v.Add(b + n); v.Add(b - n);
                tr.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
            };
            var zm = Kit.Lit(Kit.Hex(T.kort) * .94f, .3f); var post = Kit.Lit(Kit.Hex("#d9dee0"), .4f);
            var file = Kit.Clear(new Color(.12f, .12f, .14f, .75f), Kit.NetTex()); var serit = Kit.Lit(new Color(.92f, .93f, .92f), .3f);
            foreach (float yon in new[] { -1f, 1f })
            {
                float dx = yon * (Court.CW + KOMSU_ARA);
                var z = Kit.Prim(PrimitiveType.Cube, "komsu_zemin", g, new Vector3(dx, -.0045f, 0), new Vector3(Court.CW + 1f, .01f, Court.L + 2f), zm);
                z.GetComponent<Renderer>().receiveShadows = true;
                foreach (var c in Court.Cizgiler()) CizgiSeg(seg, c, dx);
                foreach (float x in new[] { 0f, Court.CW })
                    Kit.Prim(PrimitiveType.Cylinder, "komsu_direk", g, Kit.W(x + dx, Court.NET, Court.NETP / 2), new Vector3(.04f, Court.NETP / 2, .04f), post);
                // file: 76 cm derin, üstü 1,524 m (orta); göz dokusu ağın UV'sinde 4 cm'de bir tekrar (Sprites/Default _ST okumaz)
                float ust = 1.524f, alt = ust - .76f; var fm = new Mesh { name = "komsu_file" };
                fm.vertices = new[] { Kit.W(dx, Court.NET, alt), Kit.W(dx + Court.CW, Court.NET, alt), Kit.W(dx + Court.CW, Court.NET, ust), Kit.W(dx, Court.NET, ust) };
                float ru = Court.CW / .04f, rv = .76f / .04f; fm.uv = new[] { new Vector2(0, 0), new Vector2(ru, 0), new Vector2(ru, rv), new Vector2(0, rv) };
                fm.triangles = new[] { 0, 2, 1, 0, 3, 2 }; fm.RecalculateBounds(); Kit.MeshObj("komsu_file", g, fm, file);
                Kit.Prim(PrimitiveType.Cube, "komsu_file_serit", g, Kit.W(dx + Court.MID, Court.NET, ust - .019f), new Vector3(Court.CW, .038f, .012f), serit);
            }
            var m = new Mesh { name = "komsu_cizgiler" }; m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds();
            Kit.MeshObj("komsu_cizgiler", g, m, Kit.Lit(new Color(.84f, .85f, .84f), .2f)).GetComponent<Renderer>().receiveShadows = true;
            foreach (var c in g.GetComponentsInChildren<Collider>()) Object.Destroy(c);
            foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        // Rakibin arkası: pano (0,8 m, 2 m'lik dönüşümlü renk), arkasında 2 basamak, oturan seyirci (gövde + baş, bazen saç).
        static void Tribun(Transform k, Saha T)
        {
            var root = new GameObject("tribun").transform; root.SetParent(k, false); Seyirciler.Clear(); Ledler.Clear();
            Kalabalik KB; if (!KALABALIK.TryGetValue(SahaId(T), out KB)) KB = new Kalabalik(0, 2, 2); kb = KB;
            string[] giysi = { "#e85d4f", "#3f7fd8", "#f2c14e", "#f4f1ea", "#2c3e50", "#8e5bd1", "#3fb37f", "#ff8a3c", "#d94f8a", "#5fc4d9" }, ten = { "#f1c9a5", "#d9a57a", "#a8714a", "#6e4a2f", "#f5d6bb" };
            var mats = new Dictionary<string, Material>(); System.Func<string, Material> M = hx => { Material mm; if (!mats.TryGetValue(hx, out mm)) { mats[hx] = mm = Kit.Lit(Kit.Hex(hx), .15f); mm.enableInstancing = true; } return mm; };
            // GPU örnekleme (2026-11-06 ek tur fikir 8, perf): seyirci aynı kapsül/küre ağıyla renk başına tek malzeme; örnekleme
            // açıkken aynı ağ + malzeme tek çizimde gider (Standard destekler). Birleştirilmiş mesh değil: seyirci hareket ediyor (fikir 2).
            var rnd = new System.Random(7); float X0 = -1.6f, X1 = Court.CW + 1.6f, pano = -1.3f, DER = .55f, YUK = .42f;
            ArkaPano(root, T);
            for (int r = 0; r < 2; r++)
            {
                float ya = pano - .15f - r * DER, z = .55f + r * YUK;
                Kit.Prim(PrimitiveType.Cube, "basamak", root, Kit.W(Court.MID, ya - DER / 2, z / 2), new Vector3(X1 - X0, z, DER), M(r == 0 ? "#1f2e37" : "#16222a"));
                for (float x = X0 + .3f; x < X1 - .2f; x += .55f)
                {
                    if (rnd.NextDouble() > T.dol) continue; float xx = x + (float)(rnd.NextDouble() - .5) * .1f, yy = ya - DER * .5f;
                    var sy = new Seyirci { x = xx, sira = r, faz = (float)rnd.NextDouble() * 6.28f, guc = .6f + (float)rnd.NextDouble() * .4f };
                    if (SeyirciKit.Hazir) Figur(sy, root, Kit.W(xx, yy, z), Quaternion.Euler(0, 180, 0), rnd, giysi, ten, rnd.NextDouble() < KB.ayakta);
                    else EskiFigur(sy, root, xx, yy, z, Vector3.zero, rnd, M, giysi, ten, false);
                    Seyirciler.Add(sy);
                }
            }
            if (SeyirciKit.Hazir) PankartBayrak(root, KB, rnd);
            if (!T.komsu) YanTribun(root, T, rnd, M, giysi, ten);   // kulüp salonunda yanlar komşu kort
        }

        // Yan tribünler (2026-12-03, yasin 1.0 adayını denerken: "tüm maçlarda arkaplan tribünler ve kort bir ortam yaratmalı,
        // online arkadaşlık maçında ve diğerinde de"). 22 Ekim kararı "yanlarda tribün yok" idi; kortun yanları düz zeminde boş
        // kalıyor, salon hissi yalnız rakibin arkasından geliyordu. Her maç türü aynı Build'den geçtiği için tek yerde: kenar
        // panolarının hemen arkasında (yan çizgiden 1,3 m dışarıda; dikey telefonda yalnız uzak yarının kenarı görünür) iki basamak, arka tribünle aynı seyirci, renk ve doluluk. Uzaklık:
        // dip panodan file ötesine kadar (kamera arkadan baktığı için yakın yarının kenarı zaten ekran dışında; orada seyirci
        // çizmek boşa). Maliyet: arka tribünle aynı örneklenmiş malzemeler (renk başına tek çizim), gölge yok, çarpıştırıcı yok.
        // Seyirci TribunTick'te kendi yüzünün baktığı yöne (korta) eğilir (Seyirci.kor).
        static void YanTribun(Transform root, Saha T, System.Random rnd, System.Func<string, Material> M, string[] giysi, string[] ten)
        {
            const float DIS = 1.3f, DER = .55f, YUK = .42f, Y0 = -1.0f;   // 1,6 m telefonda kadraj dışında kaldı (r342); panonun hemen arkası
            float Y1 = Court.NET + 2.6f;
            foreach (int yan in new[] { -1, 1 })
            {
                Vector3 kor = Kit.W(-yan * .06f, 0, 0) - Kit.W(0, 0, 0);   // korta doğru 6 cm
                for (int r = 0; r < 2; r++)
                {
                    float xa = yan < 0 ? -DIS - r * DER : Court.CW + DIS + r * DER, z = .55f + r * YUK, xs = xa + yan * DER * .5f;
                    var b = Kit.Prim(PrimitiveType.Cube, "yan_basamak", root, Kit.W(xs, (Y0 + Y1) / 2, z / 2), new Vector3(DER, z, Y1 - Y0), M(r == 0 ? "#1f2e37" : "#16222a"));
                    b.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    for (float y = Y0 + .3f; y < Y1 - .2f; y += .55f)
                    {
                        if (rnd.NextDouble() > T.dol) continue; float yy = y + (float)(rnd.NextDouble() - .5) * .1f;
                        var sy = new Seyirci { x = xs, sira = r, faz = (float)rnd.NextDouble() * 6.28f, guc = .6f + (float)rnd.NextDouble() * .4f, kor = kor };
                        // figür basamağın ortasından 15 cm geride (r445: yan tribün kenar panosunun 5 cm gerisinde; öne sarkan bacak + korta eğilme
                        // pano yüzünün önüne çıkıyordu). Bacak ucu artık pano kasasının içinde/gerisinde kalır.
                        if (SeyirciKit.Hazir) Figur(sy, root, Kit.W(xs + yan * .15f, yy, z), Quaternion.Euler(0, yan < 0 ? 90 : -90, 0), rnd, giysi, ten, rnd.NextDouble() < kb.ayakta);
                        else EskiFigur(sy, root, xs, yy, z, new Vector3(yan, 0, 0), rnd, M, giysi, ten, true);
                        Seyirciler.Add(sy);
                    }
                }
            }
        }

        // Kort kenarı panoları (yasin 2026-11-07: "reklam panosuna ya da sağa sola perspektifler eklenebilir mi?"). Gerçek
        // turnuvada yan çizgilerin dışında da alçak LED panolar durur; ekrandan yer çalmadan reklam/duyuru taşır. Yer: yan çizgiden
        // 1,25 m dışarıda (hakem sandalyelerinin sırtlığı −0,99 / CW+0,79'da, pano onların arkasında kalır), filenin iki yanında
        // 1 m boşluk (hakemler ve servis ölçer açık görünsün), dipten 0,5 m içeride biter. Yüz korta döner; kamera arkadan baktığı
        // için panolar kendiliğinden perspektifle daralır. Ledler'e eklenir: LedYaz olay yazısı arka panoyla birlikte kenarlarda da
        // dönüşümlü görünür. Oyuna etkisi yok (yasin: "oyunu etkilememesi gerekir"): çarpıştırıcı yok (top ve oyuncu fiziği Core'da,
        // sahne nesnesine bakmaz), kortun 1,25 m dışında; kamera arkadan baktığı için kenara kaçan oyuncunun önüne geçmez.
        // Maliyet: 12 yüz + 12 örneklenmiş kasa, ışıksız malzeme, gölge yok. Reklam SDK'sı (oyun içi reklam ağı) gelince doku buradan değişir; şimdilik yalnız kendi yazımız.
        // Kenar ve köşe panoları (2026-12-19 ikinci tur; ölçüler ve gerekçe aşağıda "Pano dizilimi"nde).
        static void KenarPano(Transform k)
        {
            var root = new GameObject("kenar_pano").transform; root.SetParent(k, false);
            var kasa = KasaMat();
            float en = PanoEn, yB = PANO_Y, xL = -PANO_DIS, xR = Court.CW + PANO_DIS, c = PANO_KOSE;
            // Her yanda aynı sıra: uzak yarıda 3, yakın yarıda 2 pano; fileye iki yandan eşit boşluk.
            string[] yazi = { "BIRDIE SMASH", "SMASH 300", "BIRDIE SMASH", "SMASH 300", "BIRDIE SMASH" }; string[] renk = { "#c4ed3f", "#ff9a3c", "#c4ed3f", "#ff9a3c", "#c4ed3f" };
            float uzakBas = yB + c, uzakSon = uzakBas + 3 * en, yakinBas = Court.NET + (Court.NET - uzakSon);
            foreach (int yan in new[] { -1, 1 })
            {
                float x = yan < 0 ? xL : xR; int pi = 0;
                foreach (var bas in new[] { new Vector2(uzakBas, 3), new Vector2(yakinBas, 2) })
                    for (int i = 0; i < (int)bas.y; i++, pi++)
                    {
                        float y0 = bas.x + en * i;
                        var tex = LedDoku(yazi[pi % yazi.Length], renk[pi % renk.Length], LedSutun(en));
                        var yuz = APano(root, "kenar_led", new Vector2(x, y0), new Vector2(x, y0 + en), kasa, Kit.Clear(Color.white, tex));
                        Ledler.Add(new Led { m = yuz.material, varsayilan = tex });
                    }
                // köşe: arka sıranın ucundan kenar sırasının başına 45° pano (sabit yazı; olay yazısı göstermez)
                var kt = LedDoku("BIRDIE", "#c4ed3f", LedSutun(c * 1.41421f));
                APano(root, "kenar_led", new Vector2(yan < 0 ? xL + c : xR - c, yB), new Vector2(x, yB + c), kasa, Kit.Clear(Color.white, kt));
            }
        }

        // ---- Pano dizilimi (2026-12-19, yasin: "Tabela dizilimini düzeltelim. Gerçekçi, düzgün olmalı"; aynı akşam "birleşme
        // yerleri gerçek bir korttaki panolar gibi olmalı ... arka ve yanlardakilerin birleşme yerlerinden bahsediyorum") ----
        // İlk dizilimde arka sıra 2 m'lik dik levhalarla soldan doluyordu (kısa uç, kayık, iki renkli kasa), kenar panoları 0,5 m
        // içeride bitiyordu. İlk düzeltmede (r445) levhalar eşit ve simetrik oldu ama köşede iki dik levha uç uca çarpışıyordu.
        // Gerçek turnuvada (BWF tesis şartnamesi: "A-boards") panolar A-pano: öne bakan yüzü geriye eğik, tabanı derin, kendi
        // başına duran birimler; köşede uç uca değmez, araya 45° bir köşe panosu girer. Burada:
        //  - Her pano bir A-pano birimi: 0,75 m yükseklik, ön yüz 15° geriye eğik, taban derinliği 0,25 m; birimler arası 3 cm derz.
        //  - LED bandı ön yüzün ortasında 0,30 m; nokta kare kalsın diye sütun sayısı yüzün oranından (LedSutun).
        //  - Arka sıra kortun ortasına göre simetrik dört eşit pano; kenar sıraları aynı enle (uzakta 3, yakında 2), fileye iki
        //    yandan eşit boşluk; iki uzak köşede 45° köşe panosu (ayak 0,8 m) arka sıranın ucunu kenar sırasının başına bağlar.
        //  - Kenar panosu çizgisi yan çizginin 1,25 m dışı, arka sıra dip çizginin 1,25 m gerisi (kadraj ve tribün bu çizgilere
        //    göre kurulu; şartnamedeki 2 / 1,5 m'ye çekmek arka panoyu yayın kamerasında kadraj dışına iterdi).
        //  - Amatör sahalarda (kulüp salonu, sokak kortu) kenar ve köşe yok; arka sıra uçtan uca dört basılı branda A-pano.
        // Oyuna etkisi yok: çarpıştırıcı yok, gölge yok.
        public const float PANO_DIS = 1.25f, PANO_Y = -1.25f, PANO_YUK = .75f, PANO_EGIM = 15f, PANO_DERIN = .25f, PANO_ARA = .03f, PANO_KOSE = .8f, PANO_BANT = .30f;
        const string PANO_KASA = "#1d2b3a";
        static bool KenarVar(Saha T) { return Reklam.KENAR_PANO && !T.komsu && T.doku != 2; }
        public static float PanoEn { get { return (Court.CW + 2 * PANO_DIS - 2 * PANO_KOSE) / 4; } }   // köşeli dizilimde arka pano eni (kenarlar da aynı)
        static int LedSutun(float en) { return Mathf.Max(12, Mathf.RoundToInt((en - PANO_ARA - .08f) / PANO_BANT * 9)); }
        static Material kasaMat;
        static Material KasaMat() { if (kasaMat == null) { kasaMat = Kit.Lit(Kit.Hex(PANO_KASA), .15f); Kit.Paylas(kasaMat); } return kasaMat; }
        static Texture2D LedDoku(string ys, string rs, int sut = 50)
        {
            string an = ys + rs + sut; Texture2D tex; if (!ledOnbellek.TryGetValue(an, out tex) || tex == null) { tex = Kit.LedTex(ys, Kit.Hex(rs), Kit.Hex("#0d1420"), sut); ledOnbellek[an] = tex; }
            return tex;
        }
        // A-pano birimi: a → b kort koordinatında (x eni, y boyu) ön yüzün alt çizgisi; yüz kortun ortasına bakar. Döner: bant yüzü.
        static Renderer APano(Transform root, string ad, Vector2 a, Vector2 b, Material kasa, Material bant)
        {
            Vector2 m = (a + b) / 2, d = b - a; float L = d.magnitude - PANO_ARA;
            Vector2 n = new Vector2(-d.y, d.x).normalized; if (Vector2.Dot(n, new Vector2(Court.MID, Court.NET) - m) < 0) n = -n;
            Vector3 bak = (Kit.W(n.x, n.y, 0) - Kit.W(0, 0, 0)).normalized;
            var g = new GameObject("a_pano").transform; g.SetParent(root, false); g.localPosition = Kit.W(m.x, m.y, 0); g.localRotation = Quaternion.LookRotation(bak, Vector3.up);
            float h = PANO_YUK, t = Mathf.Tan(PANO_EGIM * Mathf.Deg2Rad), D = PANO_DERIN, x = L / 2, zt = -h * t;
            var v = new List<Vector3>(); var tr = new List<int>(); var mrk = new Vector3(0, h / 2, -D / 2);
            System.Action<Vector3, Vector3, Vector3, Vector3> yuz4 = (p0, p1, p2, p3) =>
            {
                int i = v.Count; v.Add(p0); v.Add(p1); v.Add(p2); v.Add(p3);
                var nn = Vector3.Cross(p1 - p0, p2 - p0); bool ters = Vector3.Dot(nn, (p0 + p2) / 2 - mrk) < 0;   // Unity: ön yüz saat yönünde; dışa bakmıyorsa sırayı çevir
                if (!ters) tr.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); else tr.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
            };
            Vector3 fa = new Vector3(-x, 0, 0), fb = new Vector3(x, 0, 0), fc = new Vector3(x, h, zt), fd = new Vector3(-x, h, zt);
            Vector3 ba = new Vector3(-x, 0, -D), bb = new Vector3(x, 0, -D), bc = new Vector3(x, h, -D), bd = new Vector3(-x, h, -D);
            yuz4(fa, fb, fc, fd); yuz4(bb, ba, bd, bc); yuz4(fd, fc, bc, bd); yuz4(fa, fd, bd, ba); yuz4(fb, bb, bc, fc);
            var ms = new Mesh { name = "a_pano" }; ms.SetVertices(v); ms.SetTriangles(tr, 0); ms.RecalculateNormals(); ms.RecalculateBounds();
            var go = Kit.MeshObj("pano", g, ms, kasa); var gr = go.GetComponent<Renderer>(); gr.receiveShadows = false;
            float egik = h / Mathf.Cos(PANO_EGIM * Mathf.Deg2Rad);
            var q = Kit.Prim(PrimitiveType.Quad, ad, g, new Vector3(0, h / 2, zt / 2) + new Vector3(0, t, 1).normalized * .004f, new Vector3(L - .08f, PANO_BANT, 1), bant);
            q.transform.localRotation = Quaternion.Euler(-PANO_EGIM, 0, 0) * Quaternion.Euler(0, 180, 0);
            var cl = q.GetComponent<Collider>(); if (cl != null) Object.Destroy(cl);
            var qr = q.GetComponent<Renderer>(); qr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; qr.receiveShadows = false;
            if (egik < PANO_BANT) Debug.LogWarning("pano bandı yüzden büyük");
            return qr;
        }
        static readonly Dictionary<string, Material> brandaMat = new Dictionary<string, Material>();
        static void ArkaPano(Transform root, Saha T)
        {
            bool amator = T.komsu || T.doku == 2, kenar = KenarVar(T); string sid = SahaId(T);
            float xL = -PANO_DIS, xR = Court.CW + PANO_DIS, x0 = kenar ? xL + PANO_KOSE : xL, en = ((xR - (kenar ? PANO_KOSE : 0)) - x0) / 4;
            string[] yazi = { "BIRDIE SMASH", "SMASH 300", "SMASH 300", "BIRDIE SMASH" }; string[] renk = { "#c4ed3f", "#ff9a3c", "#ff9a3c", "#c4ed3f" };
            for (int i = 0; i < 4; i++)
            {
                Material m; Texture2D tex = null;
                if (amator)
                {   // basılı branda: kulüpte lacivert zemin beyaz yazı, sokakta sarı/kırmızı zemin koyu yazı; ışıklı değil (Lit)
                    string anahtar = sid + i % 2;
                    if (!brandaMat.TryGetValue(anahtar, out m) || m == null)
                    {
                        bool sokak = T.doku == 2; string yz = i % 2 == 0 ? "BIRDIE SMASH" : "SMASH 300";
                        var bt = Kit.PankartTex(yz, Kit.Hex(sokak ? "#1d2b3a" : "#f4f1ea"), Kit.Hex(sokak ? (i % 2 == 0 ? "#f2c14e" : "#e85d4f") : (i % 2 == 0 ? "#24406b" : "#2f5d8a")), 70 + i % 2);
                        brandaMat[anahtar] = m = Kit.LitTex(Color.white, bt, .05f); Kit.Paylas(m);
                    }
                }
                else { tex = LedDoku(yazi[i], renk[i], LedSutun(en)); m = Kit.Clear(Color.white, tex); }
                var r = APano(root, amator ? "branda" : "led", new Vector2(x0 + en * i, PANO_Y), new Vector2(x0 + en * (i + 1), PANO_Y), KasaMat(), m);
                if (!amator) Ledler.Add(new Led { m = r.material, varsayilan = tex });
            }
        }

        // ---- Canlı tribün ve LED (2026-11-06 ek tur, fikir 2 ve 3; yasin "10 yaratıcı fikir … uygula") ----
        // Ses ralliye tepki veriyordu (Sfx: 8/12/16 vuruşta "ooo", 10+ ralli sonrası alkış), görüntü vermiyordu: seyirci heykeldi.
        // GameRoot her kare TribunTick'i çağırır; durum (heyecan, sıçrama, dalga) GameRoot'ta, burada yalnız poz:
        //  - boşta: kişi başına fazlı, 1 cm'lik nefes;
        //  - heyecan (ralli 6→12 arası 0→1): öne eğilme (6 cm, korta doğru) ve biraz daha hızlı kıpırdanma;
        //  - sıçrama (sayı sonu, smaçta tam): kişi başına güç ve x'e göre gecikmeyle en çok 15 cm;
        //  - dalga (15+ ralli, bir kez): soldan sağa 7 m/sn, geçtiği kişi 14 cm kalkar.
        // Genlik bilerek küçük: hareket topun arkasında, gözü topa değil sahneye çekmeli (VFX kuralı: dikkat çekici ama dağıtmayan).
        // Hareketi azaltta hiç çağrılmaz (GameRoot), seyirci yerinde kalır.
        // 2026-12-19 (yasin gelişim listesi madde 5): seyirci tek ağlı alçak poligon figür (SeyirciKit), poz değiştirerek tepki verir:
        //  - boşta: oturur (ya da ayakta bekler), 1 cm'lik nefes;
        //  - heyecan: öne eğilir; coşkusu yüksek olan (heyecan × kişisel güç > .45) alkışlar (iki poz arası ~3,6 Hz);
        //  - sıçrama (benim sayım, 8+ ralli): güçlüler ayağa kalkıp kollarını kaldırır, ötekiler oturduğu yerde kollar yukarı + zıplama;
        //    sıçrama bitince 1,6 sn alkış;
        //  - dalga: geçtiği kişi ayağa kalkıp kollarını kaldırır (gerçek stadyum dalgası).
        // Pankart ve bayrak tutanlar pozunu korur; bayrak sallanır (heyecanla genişler). Hareketi azaltta TribunTick hiç çağrılmaz.
        // Eski kapsül yol (EskiFigur) yalnız gölgelendirici yoksa: govde/bas/sac alanları onun için.
        public class Seyirci
        {
            public Transform govde, bas, sac; public Vector3 g0, b0, s0, kor; public float x, faz, guc; public int sira;   // kor: korta doğru eğilme (yan tribün); sıfırsa arka tribün yönü
            public Transform t; public MeshFilter mf; public SeyirciKit.Poz taban, simdi; public Vector3 p0; public Quaternion r0; public Transform ek; public int tur;   // tur 0 seyirci, 1 pankart, 2 bayrak
        }
        public static readonly List<Seyirci> Seyirciler = new List<Seyirci>();
        static float alkisSon = -99, oncekiSicra;
        public static void TribunTick(float t, float heyecan, float sicra, float dalgaX)
        {
            Vector3 one = Kit.W(0, .06f, 0) - Kit.W(0, 0, 0);   // korta doğru 6 cm
            if (oncekiSicra > 0 && sicra <= 0) alkisSon = t + 1.6f; oncekiSicra = sicra;
            bool alkisVakti = t < alkisSon;
            Kipirdat(Seyirciler, t, heyecan, sicra, dalgaX, one, alkisVakti); if (YakinUcAcik) Kipirdat(yakinSeyirci, t, heyecan, sicra, dalgaX, one, alkisVakti);   // yakın dip 180° dönmüş kökte: yerel yön aynı
        }
        static void Kipirdat(List<Seyirci> l, float t, float heyecan, float sicra, float dalgaX, Vector3 one, bool alkisVakti)
        {
            for (int i = 0; i < l.Count; i++)
            {
                var s = l[i];
                float y = .01f * Mathf.Sin(t * (1.3f + heyecan * 1.5f) + s.faz);
                float gec = Mathf.Clamp01(sicra * 1.15f - Mathf.Abs(s.x - Court.MID) * .03f);
                float zip = sicra > 0 ? Mathf.Sin(gec * Mathf.PI) : 0;
                bool dalga = false;
                if (dalgaX > -50) { float d = Mathf.Abs(s.x - dalgaX); if (d < .8f) { dalga = d < .55f; if (s.mf == null) y += .14f * Mathf.Cos(d / .8f * Mathf.PI * .5f); } }
                Vector3 egil = (s.kor.sqrMagnitude > 0 ? s.kor : one) * heyecan * s.guc;
                if (s.mf == null)
                {   // eski kapsül figür
                    if (s.govde == null) continue; y += .15f * s.guc * zip; Vector3 o = Vector3.up * y + egil;
                    s.govde.localPosition = s.g0 + o; s.bas.localPosition = s.b0 + o * 1.15f; if (s.sac != null) s.sac.localPosition = s.s0 + o * 1.15f;
                    continue;
                }
                if (s.t == null) continue;
                var p = s.taban;
                if (s.tur == 0)
                {
                    bool otur = !SeyirciKit.Ayakta(s.taban);
                    if (dalga) p = SeyirciKit.Poz.AyaktaYukari;
                    else if (zip > .05f) p = s.guc > .78f || !otur ? SeyirciKit.Poz.AyaktaYukari : SeyirciKit.Poz.OturYukari;
                    else if (otur && (alkisVakti && s.guc > .66f || heyecan * s.guc > .45f)) p = ((int)(t * 7.2f + s.faz * 3)) % 2 == 0 ? SeyirciKit.Poz.AlkisA : SeyirciKit.Poz.AlkisB;
                    else if (!otur && heyecan * s.guc > .6f) p = SeyirciKit.Poz.AyaktaYukari;
                    if (p != SeyirciKit.Poz.AyaktaYukari || s.taban == SeyirciKit.Poz.Ayakta) y += .15f * s.guc * zip;   // oturarak zıplar; ayağa kalkan zıplamaz (boyu yeter)
                }
                else y += .12f * s.guc * zip;
                if (p != s.simdi) { s.simdi = p; s.mf.sharedMesh = SeyirciKit.Ag(p); }
                s.t.localPosition = s.p0 + Vector3.up * y + egil;
                if (s.tur == 2 && s.ek != null) s.ek.localRotation = Quaternion.Euler(0, 28 * Mathf.Sin(t * 3.1f + s.faz) * (.35f + .65f * Mathf.Max(heyecan, zip)), 0);
            }
        }

        // ---- figür kurulumu (2026-12-19) ----
        // Saha başına kalabalık: doluluk Saha.dol'da; burada ayakta oranı, pankart ve bayrak sayısı. Kulüp salonu az ve dağınık
        // (kort kenarında izleyen kulüp arkadaşları, yarısı ayakta), sokak kortu komşular (çoğu ayakta, tek el yazısı pankart), okul
        // tribünü öğrenciler (birkaçı ayakta, bir pankart). Turnuva dolu, en çok bayrak.
        public class Kalabalik { public float ayakta; public int pankart, bayrak; public Kalabalik(float a, int p, int b) { ayakta = a; pankart = p; bayrak = b; } }
        static readonly Dictionary<string, Kalabalik> KALABALIK = new Dictionary<string, Kalabalik> {
            {"salon", new Kalabalik(0, 2, 2)}, {"turnuva", new Kalabalik(.04f, 3, 4)}, {"neon", new Kalabalik(.06f, 2, 2)}, {"park", new Kalabalik(.08f, 1, 1)},
            {"okul", new Kalabalik(.2f, 1, 0)}, {"kulup", new Kalabalik(.5f, 0, 0)}, {"sokak", new Kalabalik(.8f, 1, 0)} };
        static Kalabalik kb = new Kalabalik(0, 2, 2);
        static string SahaId(Saha T) { foreach (var kv in SAHA) if (kv.Value == T) return kv.Key; return "salon"; }
        static readonly string[] SAC_RENK = { "#1e1610", "#2b1d14", "#4a3220", "#6b4a2b", "#b89060", "#7c7c80" }, ALT_RENK = { "#2c3e50", "#1d2b3a", "#3b3f46", "#4a3f35", "#24406b", "#2f3a2f" };
        static MaterialPropertyBlock mpb;
        static void Figur(Seyirci sy, Transform root, Vector3 yer, Quaternion yon, System.Random rnd, string[] giysi, string[] ten, bool ayakta)
        {
            sy.taban = sy.simdi = ayakta ? SeyirciKit.Poz.Ayakta : SeyirciKit.Poz.Otur;
            var g = new GameObject("seyirci"); g.transform.SetParent(root, false);
            g.transform.localPosition = yer; g.transform.localRotation = yon * Quaternion.Euler(0, (float)(rnd.NextDouble() - .5) * 16, 0);
            g.transform.localScale = Vector3.one * (.93f + (float)rnd.NextDouble() * .13f);
            sy.mf = g.AddComponent<MeshFilter>(); sy.mf.sharedMesh = SeyirciKit.Ag(sy.taban);
            var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = SeyirciKit.Malzeme;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            if (mpb == null) mpb = new MaterialPropertyBlock();
            Color tn = Kit.Hex(ten[rnd.Next(ten.Length)]);
            mpb.SetColor(SeyirciKit.ID_GIYSI, Kit.Hex(giysi[rnd.Next(giysi.Length)])); mpb.SetColor(SeyirciKit.ID_TEN, tn);
            mpb.SetColor(SeyirciKit.ID_SAC, rnd.NextDouble() < .12 ? tn * .92f : Kit.Hex(SAC_RENK[rnd.Next(SAC_RENK.Length)]));   // %12 kel/çok kısa saç
            mpb.SetColor(SeyirciKit.ID_ALT, Kit.Hex(ALT_RENK[rnd.Next(ALT_RENK.Length)]));
            r.SetPropertyBlock(mpb);
            sy.t = g.transform; sy.p0 = g.transform.localPosition; sy.r0 = g.transform.localRotation;
        }
        // Gölgelendirici yüklenemezse (eski cihaz, bozuk yapı) önceki kapsül + küre figür.
        static void EskiFigur(Seyirci sy, Transform root, float xx, float yy, float z, Vector3 yan, System.Random rnd, System.Func<string, Material> M, string[] giysi, string[] ten, bool yanTribun)
        {
            sy.govde = Kit.Prim(PrimitiveType.Capsule, "seyirci", root, Kit.W(xx, yy, z + .27f), yanTribun ? new Vector3(.28f, .27f, .36f) : new Vector3(.36f, .27f, .28f), M(giysi[rnd.Next(giysi.Length)])).transform;
            sy.bas = Kit.Prim(PrimitiveType.Sphere, "bas", root, Kit.W(xx, yy, z + .66f), Vector3.one * .22f, M(ten[rnd.Next(ten.Length)])).transform;
            if (rnd.NextDouble() < .55) sy.sac = Kit.Prim(PrimitiveType.Sphere, "sac", root, yanTribun ? Kit.W(xx - yan.x * .015f, yy, z + .7f) : Kit.W(xx, yy - .015f, z + .7f), new Vector3(.23f, .16f, .23f), M("#1e1610")).transform;
            sy.g0 = sy.govde.localPosition; sy.b0 = sy.bas.localPosition; if (sy.sac != null) sy.s0 = sy.sac.localPosition;
            foreach (var c in new Component[] { sy.govde, sy.bas, sy.sac }) if (c != null) { var rr = c.GetComponent<Renderer>(); if (yanTribun) rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var cl = c.GetComponent<Collider>(); if (cl != null) Object.Destroy(cl); }
        }
        // Pankart ve bayrak: yalnız arka tribünde (kameraya bakan), topun yolu olan orta şeridin (MID ± 2 m) dışında; ön sıra
        // öncelikli (arka sıra pankartı önündekini örtmesin diye pankart yalnız ön sırada). Seçilen seyircinin pozu sabitlenir.
        static readonly Dictionary<Texture2D, Material> ekMat = new Dictionary<Texture2D, Material>();
        static Material EkMat(Texture2D t) { Material m; if (!ekMat.TryGetValue(t, out m) || m == null) { ekMat[t] = m = Kit.LitTex(Color.white, t, .08f); Kit.Paylas(m); } return m; }
        static void PankartBayrak(Transform root, Kalabalik K, System.Random rnd)
        {
            var aday = new List<Seyirci>(); foreach (var s in Seyirciler) if (s.mf != null && s.kor.sqrMagnitude == 0 && Mathf.Abs(s.x - Court.MID) > 2f && !SeyirciKit.Ayakta(s.taban)) aday.Add(s);
            for (int i = aday.Count - 1; i > 0; i--) { int j = rnd.Next(i + 1); var tmp = aday[i]; aday[i] = aday[j]; aday[j] = tmp; }
            var alinan = new List<float>(); int pk = 0, by = 0, sayac = 0;
            System.Func<Seyirci, bool> uzak = s => { foreach (var x in alinan) if (Mathf.Abs(x - s.x) < 1.2f) return false; return true; };
            foreach (var s in aday)
            {
                if (pk < K.pankart && s.sira == 0 && uzak(s))
                {
                    int ti = rnd.Next(4); s.tur = 1; s.taban = s.simdi = SeyirciKit.Poz.OturYukari; s.mf.sharedMesh = SeyirciKit.Ag(s.taban);
                    float en = .8f, boy = en * (5 * 6 + 16) / SeyirciKit.PankartOran(ti);
                    var q = Kit.Prim(PrimitiveType.Quad, "pankart", s.t, SeyirciKit.PANKART_ORTA, new Vector3(en, boy, 1), EkMat(SeyirciKit.PankartTex(ti)));
                    q.transform.localRotation = Quaternion.Euler(-8, 180, 0); var qr = q.GetComponent<Renderer>(); qr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; qr.receiveShadows = false;
                    alinan.Add(s.x); pk++; continue;
                }
                if (by < K.bayrak && uzak(s))
                {
                    s.tur = 2; s.taban = s.simdi = SeyirciKit.Poz.Bayrak; s.mf.sharedMesh = SeyirciKit.Ag(s.taban);
                    var piv = new GameObject("bayrak").transform; piv.SetParent(s.t, false); piv.localPosition = SeyirciKit.BAYRAK_EL; s.ek = piv;
                    var sap = Kit.Prim(PrimitiveType.Cube, "bayrak_sap", piv, new Vector3(0, .2f, 0), new Vector3(.018f, .72f, .018f), EkMat(SeyirciKit.BayrakTex(4)));
                    var bez = Kit.Prim(PrimitiveType.Quad, "bayrak_bez", piv, new Vector3(.21f, .4f, 0), new Vector3(.42f, .27f, 1), EkMat(SeyirciKit.BayrakTex(sayac++)));
                    bez.transform.localRotation = Quaternion.Euler(0, 180, 0);
                    foreach (var rr in new[] { sap.GetComponent<Renderer>(), bez.GetComponent<Renderer>() }) { rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; rr.receiveShadows = false; }
                    alinan.Add(s.x); by++;
                }
                if (pk >= K.pankart && by >= K.bayrak) break;
            }
        }
        // LED panolar: önce üretilmiş dokular, yalnız değişince atanır (kare başı doku üretimi yok). null = varsayılan yazı.
        public class Led { public Material m; public Texture2D varsayilan; public Texture2D simdi; }
        public static readonly List<Led> Ledler = new List<Led>();
        static readonly Dictionary<string, Texture2D> ledOnbellek = new Dictionary<string, Texture2D>();
        public static void LedYaz(string yazi, string renk)
        {
            Texture2D tx = null;
            if (yazi != null && !ledOnbellek.TryGetValue(yazi + renk, out tx)) { tx = Kit.LedTex(yazi, Kit.Hex(renk), Kit.Hex("#0d1420")); ledOnbellek[yazi + renk] = tx; }
            for (int i = 0; i < Ledler.Count; i++)
            {
                var l = Ledler[i]; if (l.m == null) continue;
                var hedef = tx != null && i % 2 == 0 ? tx : l.varsayilan;   // dönüşümlü: biri yeni yazı, biri marka (pano dizisi tek renk afişe dönmesin)
                if (l.simdi == hedef) continue; l.simdi = hedef; l.m.mainTexture = hedef;
            }
        }

        // Baş hakem: filenin bir ucunda (x −0,75), 1,5 m oturaklı yüksek sandalye (BWF tesis şartnamesi: oturma yüksekliği
        // fileyle aynı, ~1,55 m), sırtlık ve ayaklık; servis hakemi karşı uçta (x CW+0,6) 0,45 m normal sandalyede,
        // önünde 1,15 m servis ölçeri. HAKEM1/2 = oturak üst yüzü (PlayerView.ShowSit kalçayı buraya oturtur).
        // 2026-10-26: eskiden yüksek sandalyenin oturağı yoktu, hakem ayaklığın üstünde ayakta duruyordu.
        // Ayaklık oturağın 0,5 m altında (2026-10-26): 0,93 m'deyken oturak−ayaklık 0,6 m'ydi, 1,75 m'lik insanın diz–taban
        // boyu ~0,5 m; ayaklar boşlukta sallanıyordu. Ayaklık oturağın önünde 0,42 m (diz izdüşümü).
        public const float BH_X = -.75f, SH_X = Court.CW + .6f, BH_Z = 1.5f, SH_Z = .45f, AYAKLIK_Y = BH_Z - .48f, AYAKLIK_ILERI = .42f;
        public static readonly Vector3 HAKEM1 = Kit.W(BH_X, Court.NET, BH_Z + .03f), HAKEM2 = Kit.W(SH_X, Court.NET - .1f, SH_Z + .025f);
        static void Sandalyeler(Transform k)
        {
            var g = new GameObject("sandalyeler").transform; g.SetParent(k, false); var metal = Kit.Lit(Kit.Hex("#cfd6d4"), .6f); var koyu = Kit.Lit(Kit.Hex("#3a4a52"), .3f);
            float x0 = BH_X, N = Court.NET;
            foreach (float dx in new[] { -.22f, .22f }) foreach (float dy in new[] { -.22f, .22f })
                Kit.Prim(PrimitiveType.Cylinder, "ayak", g, Kit.W(x0 + dx, N + dy, BH_Z / 2), new Vector3(.035f, BH_Z / 2, .035f), metal);
            Kit.Prim(PrimitiveType.Cube, "oturak", g, Kit.W(x0, N, BH_Z), new Vector3(.5f, .05f, .5f), koyu);
            Kit.Prim(PrimitiveType.Cube, "sirtlik", g, Kit.W(x0 - .24f, N, BH_Z + .3f), new Vector3(.04f, .55f, .5f), koyu);
            Kit.Prim(PrimitiveType.Cube, "ayaklik", g, Kit.W(x0 + AYAKLIK_ILERI, N, AYAKLIK_Y - .02f), new Vector3(.3f, .04f, .5f), metal);
            foreach (float dy in new[] { -.22f, .22f }) Kit.Prim(PrimitiveType.Cube, "ayaklik_kol", g, Kit.W(x0 + (.2f + AYAKLIK_ILERI) / 2, N + dy, AYAKLIK_Y - .02f), new Vector3(AYAKLIK_ILERI - .2f + .04f, .025f, .025f), metal);
            for (int i = 1; i <= 3; i++) Kit.Prim(PrimitiveType.Cube, "basamak", g, Kit.W(x0 + .24f, N, BH_Z * i / 4), new Vector3(.06f, .03f, .46f), metal);
            float x1 = SH_X;
            foreach (float dx in new[] { -.17f, .17f }) foreach (float dy in new[] { -.17f, .17f })
                Kit.Prim(PrimitiveType.Cylinder, "ayak", g, Kit.W(x1 + dx, N - .1f + dy, SH_Z / 2), new Vector3(.03f, SH_Z / 2, .03f), metal);
            Kit.Prim(PrimitiveType.Cube, "oturak", g, Kit.W(x1, N - .1f, SH_Z), new Vector3(.4f, .05f, .4f), koyu);
            Kit.Prim(PrimitiveType.Cube, "sirtlik", g, Kit.W(x1 + .19f, N - .1f, SH_Z + .25f), new Vector3(.04f, .45f, .4f), koyu);
            Kit.Prim(PrimitiveType.Cylinder, "olcer", g, Kit.W(Court.CW + .1f, Court.NET + .2f, .575f), new Vector3(.02f, .575f, .02f), Kit.Lit(new Color(.94f, .94f, .94f), .4f));
            Kit.Prim(PrimitiveType.Cube, "olcer_cizgi", g, Kit.W(Court.CW + .1f, Court.NET + .2f, 1.15f), new Vector3(.16f, .02f, .02f), Kit.Lit(new Color(.94f, .94f, .94f), .4f));
        }

        // Arka plan (stüdyo incelemesi 2026-11-05, sanat 2 ve 6): tribünün üstü düz siyah boşluktu ("ışığı kapalı salon").
        // Tribün arkasına dikey degrade duvar (alt açık, üst saha rengine kararır) ve sahaya özgü tek imza: Gece parkında ağaç
        // siluetleri ve yıldızlar. Işık hesaplamayan malzeme, gölge yok; kort ve top okunurluğuna dokunmaz (kortun ≥ 2 m gerisi).
        static readonly Dictionary<string, string[]> ARKA = new Dictionary<string, string[]> {
            {"salon",new[]{"#22313d","#11181d"}},{"turnuva",new[]{"#24457a","#0b1424"}},{"okul",new[]{"#5a3c24","#21170f"}},{"park",new[]{"#2b2457","#10163a"}},{"neon",new[]{"#2c2470","#0d0b2e"}},
            {"kulup",new[]{"#474c52","#15171a"}},{"sokak",new[]{"#2a2224","#0e0f13"}}};
        // Tur çevresi (2026-11-16 inceleme, fikir 17:05 #1): kariyerin 48 maçının 30'u "turnuva" sahasında ve şehir yalnız maç
        // kartında yazıyordu; Dünya Finalleri ile Efsaneler'in 12 maçı birebir aynı salondu. Kort (BWF mavisi, çizgiler) ve fizik
        // AYNI; yalnız çevre değişir: duvar degradesi, LED şerit vurgusu ve altı flama çiftinden turun üçü. Turun finali
        // (6. basamak) salon ışığı %15 kısık, armatürler tam: "final gecesi". Yalnız kariyer maçında ve turnuva sahasında;
        // Cevre null = bugünkü görünüm. GameRoot kort anahtarına Cevre'yi katar: tur değişince kort bir kez, maç perdesinin
        // arkasında (Kur → MacKur) yeniden kurulur; maç içinde hiçbir şey değişmez. Tur kimliği metinde, renk süs (anlam taşımaz).
        public static string Cevre; public static bool CevreFinal;
        // Tur mekânı (yasin 2026-11-29: "her turnuvada oynarken o temada bir sahada oynama yapılabilir mi, arka plan tribünler buna
        // göre"): kariyer maçında arka duvar, o turun Kariyer kartındaki illüstrasyonun üst kısmı olur (Resources/ui/mekan_<tur+1>).
        // Kort, çizgiler, fizik ve ön tribün aynı; değişen yalnız rakibin arkasındaki duvar. -1 = kariyer dışı, bugünkü görünüm.
        public static int CevreTur = -1; public const int MEKAN_SAYI = 8;   // Resources/ui/mekan_1..8
        // {duvar üst, duvar alt, LED} + flama çifti sırası (cift dizisindeki indisler)
        static readonly Dictionary<string, string[]> CEVRE = new Dictionary<string, string[]> {
            {"asya",new[]{"#5a2a3e","#160b14","#ff7a5c"}},{"avrupa",new[]{"#2b3f66","#0c1220","#8fb8ff"}},{"dunya",new[]{"#3a2f63","#0d0b1e","#f2c14e"}},
            {"pasifik",new[]{"#1d4f5c","#08171c","#5fe0c8"}},{"amerika",new[]{"#5c2430","#14080c","#ff9a62"}},{"buyukkupa",new[]{"#5a1f1f","#160808","#f2c14e"}},
            {"efsaneler",new[]{"#4a3a1c","#140f06","#ffd27a"}}};
        static readonly Dictionary<string, int[]> CEVRE_FLAMA = new Dictionary<string, int[]> {
            {"asya",new[]{0,4,1}},{"avrupa",new[]{1,3,5}},{"dunya",new[]{4,1,0}},{"pasifik",new[]{2,1,5}},{"amerika",new[]{3,5,1}},{"buyukkupa",new[]{0,4,3}},{"efsaneler",new[]{4,1,2}}};
        static string[] CevreRenk(string saha) { string[] c; return saha == "turnuva" && Cevre != null && CEVRE.TryGetValue(Cevre, out c) ? c : null; }
        // Flama malzemeleri renge göre önbellekte (Kit.Unlit her çağrıda yeni Material yaratır; tur değişiminde kort yeniden kurulunca
        // 24 malzeme birikmesin).
        static readonly Dictionary<Color, Material> flamaMat = new Dictionary<Color, Material>();
        static Material FlamaMat(Color c) { Material m; if (!flamaMat.TryGetValue(c, out m) || m == null) flamaMat[c] = m = Kit.Unlit(c); return m; }
        static void ArkaPlan(Transform k, string saha)
        {
            var mg = CevreTur >= 0 ? Resources.Load<Texture2D>("ui/mekan_" + (CevreTur + 1)) : null;
            if (mg != null) { MekanDuvar(k, mg); return; }
            string[] r; if (!ARKA.TryGetValue(saha, out r)) r = ARKA["salon"];
            var cr = CevreRenk(saha); if (cr != null) r = cr;
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false); tex.wrapMode = TextureWrapMode.Clamp; Color a = Kit.Hex(r[0]), b = Kit.Hex(r[1]);
            if (cr != null && CevreFinal) { a = Color.Lerp(Color.black, a, .85f); b = Color.Lerp(Color.black, b, .85f); }
            for (int i = 0; i < 64; i++) tex.SetPixel(0, i, Color.Lerp(a, b, Mathf.SmoothStep(0, 1, i / 63f))); tex.Apply();
            const float Y = -3.6f, GEN = 22, YUK = 9;
            Kit.Prim(PrimitiveType.Quad, "arka_duvar", k, Kit.W(Court.MID, Y, YUK / 2 - .2f), new Vector3(GEN, YUK, 1), Kit.Clear(Color.white, tex));
            if (saha == "kulup") { KulupDuvar(k, Y + .05f, GEN); return; }
            if (saha == "sokak") { SokakDuvar(k, Y + .05f, GEN); return; }
            if (saha != "park") { UstSalon(k, saha, Y + .05f, GEN); return; }
            var sil = Kit.Unlit(Kit.Hex("#0d1426")); var rnd = new System.Random(11);
            float[] xs = { -4.6f, -2.9f, Court.CW + 2.6f, Court.CW + 4.2f, Court.CW + 5.8f };
            foreach (float x in xs)
            {
                float h = 2.2f + (float)rnd.NextDouble() * 1.4f, c = 1.3f + (float)rnd.NextDouble() * .6f;
                Kit.Prim(PrimitiveType.Cylinder, "agac_govde", k, Kit.W(x, Y + .3f, h / 2), new Vector3(.22f, h / 2, .22f), sil);
                Kit.Prim(PrimitiveType.Sphere, "agac_tac", k, Kit.W(x, Y + .3f, h + c * .3f), new Vector3(c, c * 1.1f, c), sil);
            }
            var yild = Kit.Clear(new Color(1, .96f, .85f, .8f), Kit.RadialTex());
            for (int i = 0; i < 26; i++) { float s = .05f + (float)rnd.NextDouble() * .07f;
                Kit.Prim(PrimitiveType.Quad, "yildiz", k, Kit.W(Court.MID + ((float)rnd.NextDouble() - .5f) * GEN * .9f, Y + .05f, 4.2f + (float)rnd.NextDouble() * 4.3f), new Vector3(s, s, 1), yild); }
        }

        // Tur mekânı duvarı: görselin fileden yukarısı (gökyüzü, şehir, salon tavanı; v .42–1, yanlardan %4 kırpılır, en-boy duvara
        // yakın) 22 × 9 m'lik arka duvara gerilir. Beyaz tüy açık gökyüzünün önünde de okunsun diye %70 parlaklık (6 Kas kuralı:
        // topun arkası koyu kalır), final basamağında %58 ("final gecesi"). Görselin kendi tribünü/silueti olduğu için ikinci kat,
        // armatür ve flamalar (UstSalon) bu duvarda kurulmaz. Doku maç perdesinin arkasında, kort kurulurken bir kez yüklenir.
        // 2026-11-29 inceleme (fikir 12:06 #1): sabit %70 aydınlık turlarda yetmiyordu. Ölçüm: görselin duvara gerilen kısmında
        // (v .42–1, u .04–.96) parlaklığın %90 dilimi × çarpan, beyaz tüye karşı WCAG kontrastı. %70'te tur 3: 3,5 · 5: 3,2 ·
        // 6: 3,4 · 8: 2,9 (gökyüzü/pencere önünde tüy geç okunuyordu, zorluk sanattan geliyordu). Tablo her turu ≥4,5'e çeker;
        // 1, 2, 4, 7 zaten ≥4,5, değişmedi. Final basamağı tablo × .83 (eski .58/.70 oranı, "final gecesi"). Görsel değişirse
        // tablo yeniden ölçülür. shortcut: elle ölçülmüş tablo, görseller sık değişirse içe aktarmada ölçüme geç.
        // 2026-11-30 (yasin: "arka plana seçtiğimiz manzaralar içinde saha ve file de var, saçmalık oluyor"): v .42'den yukarısı
        // görseldeki filenin üst bandını, direklerini ve kort kenarını da alıyordu; gerçek kortun arkasında ikinci bir file
        // görünüyordu. Artık yalnız filenin üstü: v .64–1 (sekiz görselde direk ucu en yüksek v .63). Duvar 22 × 9 m kaldığı için
        // en-boy bozulmasın diye yanlardan da kırpılır (u .207–.793, 900 × 369 px ≈ 2,44:1). Parlaklık tablosu yeni kırpımda aynı
        // yöntemle yeniden ölçüldü: yalnız tur 3 .60 → .58 (4,45 → 4,71); ötekiler ≥4,5 (1: 5,1 · 2: 4,5 · 4: 9,9 · 5: 4,5 ·
        // 6: 4,7 · 7: 12,9 · 8: 4,9). Kariyer kartı (DunyaTuru.MekanSahne) aynı gece aynı kortsuz kısma geçti.
        // 2026-12-01: dosyalar kortsuz dilime kırpıldı ve dilimin tamamı duvara oturuyor (aşağıda); tablo tam dilimde yeniden
        // ölçüldü, sekiz tur da ≥4,5 kaldı (1: 5,2 · 2: 4,6 · 3: 4,8 · 4: 9,2 · 5: 4,5 · 6: 4,7 · 7: 9,9 · 8: 5,0), değişmedi.
        // Tur başına {çevre zemin, dış zemin, ışık tonu}: mekan_<n>.jpg'nin zemin ve gökyüzü örneklerinden (ortanca renk; çevre
        // ×.55, dış ×.30). 1 salon ahşabı · 2 teras kiremiti · 3 taş döşeme · 4 arena mavisi · 5 ahşap iskele · 6 çatı betonu ·
        // 7 kırmızı halı · 8 açık taş. Görsel değişirse yeniden örneklenir.
        static readonly string[][] MEKAN_ZEMIN = {
            new[]{"#765323","#402d13","#ffd9a0"}, new[]{"#6f402f","#3d231a","#ffb49a"}, new[]{"#61534e","#352d2b","#dfe6f2"}, new[]{"#17386a","#0b1424","#cfe0ff"},
            new[]{"#6f4c29","#3c2916","#e6f6ff"}, new[]{"#725c57","#3e322f","#ffc0b0"}, new[]{"#5a1420","#2a0a10","#c2d2ff"}, new[]{"#7b6a5c","#433a32","#e8fbf0"},
            // 9–18 (2026-12-01, yasin: "hızlı maç, antrenman ve online için ortamlar"): aynı yöntemle örneklendi; gece/arena
            // görsellerinde (11, 12, 13, 17) zemin örneği neredeyse siyah çıktı, çizgi ve gölge okunsun diye elle açıldı.
            new[]{"#856645","#483826","#e5e8e9"}, new[]{"#72380f","#3e1f08","#ecd3c2"}, new[]{"#1c3a26","#0d1c13","#cec6e7"}, new[]{"#232458","#11122e","#c6c3ec"}, new[]{"#12274a","#0a1528","#b9c0cc"},
            new[]{"#6a5f45","#3a3426","#e4eee8"}, new[]{"#8b593f","#4c3122","#dff2fe"}, new[]{"#3f301e","#221a10","#fbece9"}, new[]{"#0e2a5c","#081732","#b8c2d1"}, new[]{"#351e22","#1d1013","#fed5cc"},
            new[]{"#5a3a40","#30201f","#d2d0ed"}, new[]{"#20214b","#111229","#c3d5f8"} };   // 19 çöl stadyumu (taş teras, elle açıldı; alt %20 kırpılı) · 20 kış şehri
        static string mekanIsik, mekanDolgu;   // Build → Isik: o kortun tavan ışığı tonu ve manzara dolgusu (null = tur mekânı yok)
        // Manzaranın ufka yakın gök/ışık rengi (görselden): 1 salon lambası · 2 gün batımı · 3 bulutlu gök · 4 arena mavisi ·
        // 5 açık gök · 6 akşam pembesi · 7 gece stadyumu · 8 tropik gök.
        static readonly string[] MEKAN_DOLGU = { "#ffb060", "#ff8a5c", "#9ca8bc", "#3a6ad0", "#4dbaf4", "#ff9a80", "#6f8fe0", "#6fd8e0",
            "#a7b4b5", "#c06b34", "#5a42af", "#4038be", "#2a4a80", "#a6c5b2", "#93d3fd", "#f3c0b5", "#24509a", "#fb7256", "#6a63c4", "#3673e6" };
        static readonly float[] MEKAN_PARLAK = { .70f, .70f, .58f, .70f, .58f, .60f, .70f, .54f,
            .62f, .70f, .70f, .70f, .70f, .58f, .60f, .62f, .70f, .70f, .70f, .70f };   // 9–18: aynı ölçüm (beyaz tüy / duvarın orta bandı ≥ 4,6)
        // Kariyer dışı ortamlar (2026-12-01, yasin: "hızlı maç için de yeni ortamlar üretelim", "hızlı maç antrenman ve online için
        // ortamlar ürettir"; görseller onun GPT üretimi, mekan_9..20.jpg, alt %10 zemin şeridi kırpılı). CevreTur dizini (dosya no - 1):
        // hızlı maç sahaya göre sabit (oyuncu sahayı seçer, ortamı ona uyar), antrenman üçü arasında maç tohumuyla döner, online
        // kariyer mekânları + iki online görseli arasından iki telefonda aynı (Oturum.ortak). Yalnız görünüm.
        public static readonly Dictionary<string, int> MEKAN_HIZLI = new Dictionary<string, int> { {"salon",8},{"okul",9},{"park",10},{"neon",11},{"turnuva",12} };
        public static readonly int[] MEKAN_ANTRENMAN = { 13, 14, 15 }, MEKAN_ONLINE = { 16, 17, 18, 19 };
        static void MekanDuvar(Transform k, Texture2D mg)
        {
            const float Y = -3.6f, GEN = 22, YUK = 11.4f, MEKAN_TABAN = -.2f, MEKAN_ALT = .3f;   // duvar -0,2..11,2 m (geniş kadrajda üstü boş kalmasın)
            float p = CevreTur >= 0 && CevreTur < MEKAN_PARLAK.Length ? MEKAN_PARLAK[CevreTur] : .7f; if (CevreFinal) p *= .83f;
            // 2026-11-30 gece (yasin TF'de: "hala ortam arka planında kort çizili gözüküyor"): kırpım malzemenin doku kaydırmasıyla
            // (mainTextureOffset/Scale) veriliyordu, ama Kit.Clear'ın gölgelendiricisi Sprites/Default _MainTex_ST'yi okumaz; iki
            // kırpım da (v .42 ve v .64) cihazda hiç uygulanmadı, görselin tamamı (kort ve file dahil) duvara geriliyordu. Kırpım
            // artık ağın kendi UV'sinde: gölgelendiriciden bağımsız. Kare kilidi: ekran turu `saha` kipi mekan_<n> kareleri.
            // 2026-12-01 (yasin TF'de: "arka plandaki görsellerin yüksek çözünürlüklü olmaları gerek, bulanık gibi görünüyor"):
            // iki neden vardı. (1) 1536×1024 görsel 1024'e küçültülüp içe aktarılıyor, üstelik yalnız kortsuz %36'sı kullanılıyordu
            // (246 satır). (2) O dilimin ortadaki %59'u 22 m'lik duvara geriliyordu: duvarın tamamı ekrana sığdığı için ~600 kaynak
            // piksel 1170 ekran pikseline yayılıyordu (2 kat büyütme). Şimdi görsel dosyada kortsuz dilime kırpılı (1536×366, tam
            // boy içe aktarılır, DokuAyar) ve dilimin TAMAMI 22 m'ye oturur: 1536 kaynak piksel, büyütme yok. En-boy korunur,
            // resim 5,24 m yüksek; üstü duvarın tepesine kadar resmin en üst satırıyla (dosyada üst 64 satır gökyüzü/tavan rengine
            // yumuşakça erir: palmiye ve kiriş düz kesilmez, yasin "long arc shotlarda da sırıtmamalı") uzar ve yukarı doğru kararır: yüksek clear'da kameranın gördüğü yer boş kalmaz, top orada koyu zeminde okunur.
            // Kırpım ağın UV'sinde (30 Kas: Sprites/Default _MainTex_ST okumaz). Kare kilidi: ekran turu `saha` kipi mekan_<n>_mac.
            // 2026-12-01 ikinci not (yasin: "manzara ortalanmalı"): eski eşlemede dilimin yalnız ortadaki %59'u duvardaydı ve oyun
            // kamerası duvarın ortadaki ~7,5 m'sini, seyircinin üstünde ~1–3 m'lik bandı görür: güneş, kule gibi odaklar kadrajın
            // kenarında kesiliyordu. Dilimin tamamı 22 m'ye oturunca manzara %59 boyuna iner, odaklar kadraja girer. Düşeyde resim
            // MEKAN_ALT'tan (0,3 m) başlar: siluet (resmin alt %10–45'i) 0,8–2,7 m'ye, seyircinin hemen üstündeki banda düşer.
            // İlk deneme 1,9 m idi (geniş kadrajlı tek kareden ölçülmüştü): r334 karelerinde oyun kamerasında siluet ekranın üstüne
            // çıktı, yalnız alt uzantının şeritleri göründü; geri alındı. Resmin altı ve üstü kendi kenar satırıyla uzar ve kararır
            // (altı tribünün arkasında). Yatayda duvar ve resim kort eksenine ortalı (Court.MID).
            var m = Kit.Clear(new Color(p, p, p, 1), mg);
            var g = Kit.Prim(PrimitiveType.Quad, "mekan_duvar", k, Kit.W(Court.MID, Y, MEKAN_TABAN + YUK / 2), new Vector3(GEN, YUK, 1), m);
            float rh = GEN * mg.height / Mathf.Max(1, mg.width);                          // resmin duvardaki yüksekliği (en-boy korunur)
            float y1 = (MEKAN_ALT - MEKAN_TABAN) / YUK - .5f, y2 = Mathf.Min(.5f, y1 + rh / YUK);   // resmin alt ve üst kenarı (yerel y)
            var ag = new Mesh { name = "mekan_duvar" };
            ag.vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(.5f, -.5f), new Vector3(-.5f, y1), new Vector3(.5f, y1),
                                  new Vector3(-.5f, y2), new Vector3(.5f, y2), new Vector3(-.5f, .5f), new Vector3(.5f, .5f) };
            ag.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1), new Vector2(1, 1) };
            Color alt = new Color(.25f, .25f, .25f, 1), ust = new Color(.45f, .45f, .45f, 1);
            ag.colors = new[] { alt, alt, Color.white, Color.white, Color.white, Color.white, ust, ust };
            ag.triangles = new[] { 0, 3, 1, 3, 0, 2, 2, 5, 3, 5, 2, 4, 4, 7, 5, 7, 4, 6 }; ag.RecalculateBounds();
            g.GetComponent<MeshFilter>().sharedMesh = ag;
        }

        // UV tekrarlı düzlem (Sprites/Default _MainTex_ST okumaz; tekrar ağın UV'sinde).
        static GameObject DuzlemUV(Transform p, string ad, Vector3 merkez, float en, float boy, float ru, float rv, Material m)
        {
            var g = new GameObject(ad); g.transform.SetParent(p, false); var me = new Mesh { name = ad };
            Vector3 sx = new Vector3(en / 2, 0, 0), sy = new Vector3(0, boy / 2, 0);
            me.vertices = new[] { merkez - sx - sy, merkez + sx - sy, merkez + sx + sy, merkez - sx + sy };
            me.uv = new[] { new Vector2(0, 0), new Vector2(ru, 0), new Vector2(ru, rv), new Vector2(0, rv) };
            me.triangles = new[] { 0, 2, 1, 0, 3, 2 }; me.RecalculateBounds();
            g.AddComponent<MeshFilter>().sharedMesh = me; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return g;
        }
        // Kulüp salonu duvarı (2026-12-18): boyalı briket duvar (degrade), iki yanda ahşap duvar barları (İsveç merdiveni), yüksekte
        // buzlu pencere şeridi, tavanda iki sıra floresan. İkinci kat tribün ve LED şerit yok: amatör salon. Orta şerit boş.
        static void KulupDuvar(Transform k, float Y, float GEN)
        {
            var g = new GameObject("kulup_duvar").transform; g.SetParent(k, false);
            var bar = Kit.Unlit(new Color(.5f, .38f, .24f)); var cer = Kit.Unlit(new Color(.2f, .22f, .25f)); var cam = Kit.Unlit(new Color(.13f, .19f, .26f));
            foreach (float yon in new[] { -1f, 1f })
            {
                for (int i = 0; i < 3; i++)
                {   // duvar barı: 0,9 m eninde, 2,6 m boyunda; iki dikme, 16 basamak
                    float x = Court.MID + yon * (3.4f + i * 1.25f);
                    foreach (float dx in new[] { -.43f, .43f }) Kit.Prim(PrimitiveType.Quad, "duvar_bar", g, Kit.W(x + dx, Y + .03f, 1.35f), new Vector3(.07f, 2.6f, 1), bar);
                    for (int b = 0; b < 16; b++) Kit.Prim(PrimitiveType.Quad, "bar_basamak", g, Kit.W(x, Y + .035f, .2f + b * .155f), new Vector3(.86f, .035f, 1), bar);
                }
                for (int i = 0; i < 4; i++)
                {   // pencere şeridi: z 4,6–5,6 m, koyu buzlu cam, ince kasa
                    float x = Court.MID + yon * (3.2f + i * 1.9f); if (Mathf.Abs(x - Court.MID) > GEN / 2 - .8f) continue;
                    Kit.Prim(PrimitiveType.Quad, "pencere_kasa", g, Kit.W(x, Y + .03f, 5.1f), new Vector3(1.6f, 1.1f, 1), cer);
                    Kit.Prim(PrimitiveType.Quad, "pencere", g, Kit.W(x, Y + .035f, 5.1f), new Vector3(1.48f, .98f, 1), cam);
                }
            }
            var flo = Kit.Additive(new Color(.92f, .97f, 1f, .55f), Kit.RadialTex());
            for (int sira = 0; sira < 2; sira++) for (int i = 0; i < 4; i++) foreach (float yon in new[] { -1f, 1f })
                {
                    float x = Court.MID + yon * (2.9f + i * 1.9f), z = 6.6f + sira * .9f; if (Mathf.Abs(x - Court.MID) > GEN / 2 - .6f) continue;
                    Kit.Prim(PrimitiveType.Quad, "floresan", g, Kit.W(x, Y + .04f, z), new Vector3(1.5f - sira * .3f, .16f, 1), flo);
                }
            // duvar saati (sağda, pencerelerin altında)
            Kit.Prim(PrimitiveType.Quad, "saat", g, Kit.W(Court.MID + 6.2f, Y + .03f, 3.7f), new Vector3(.55f, .55f, 1), Kit.Clear(new Color(.85f, .86f, .84f, .9f), Kit.RadialTex()));
            foreach (var c in g.GetComponentsInChildren<Collider>()) Object.Destroy(c);
        }
        // Sokak kortu duvarı (2026-12-18): tuğla duvar (4 m), iki yanda sokak lambası, iki yanda sarkan ampul zinciri, sağda kepenkli
        // dükkân. Işıksız malzeme; tuğla %45'e karartılmış (beyaz tüy önünde okunur). Orta şerit yalnız tuğla.
        static void SokakDuvar(Transform k, float Y, float GEN)
        {
            var g = new GameObject("sokak_duvar").transform; g.SetParent(k, false);
            var tm = Kit.Clear(new Color(.42f, .42f, .42f, 1), Kit.TuglaTex());
            DuzlemUV(g, "tugla", Kit.W(Court.MID, Y + .02f, 1.85f), GEN, 4.1f, GEN / 2f, 4.1f / 1f, tm);   // bir doku tekrarı 2 × 1 m
            Kit.Prim(PrimitiveType.Quad, "duvar_baslik", g, Kit.W(Court.MID, Y + .025f, 3.95f), new Vector3(GEN, .12f, 1), Kit.Unlit(new Color(.2f, .19f, .19f)));
            // kepenk (sağ): yatay oluklu gri metal
            var kp = Kit.Unlit(new Color(.3f, .31f, .33f)); var ol = Kit.Unlit(new Color(.22f, .23f, .25f)); float kx = Court.MID + 6.3f;
            Kit.Prim(PrimitiveType.Quad, "kepenk", g, Kit.W(kx, Y + .03f, 1.25f), new Vector3(2.6f, 2.5f, 1), kp);
            for (int i = 1; i < 14; i++) Kit.Prim(PrimitiveType.Quad, "kepenk_oluk", g, Kit.W(kx, Y + .035f, i * .18f), new Vector3(2.6f, .025f, 1), ol);
            Kit.Prim(PrimitiveType.Quad, "kepenk_kutu", g, Kit.W(kx, Y + .035f, 2.62f), new Vector3(2.8f, .28f, 1), Kit.Unlit(new Color(.18f, .19f, .2f)));
            // sokak lambaları: direk + kol + sıcak ışık lekesi
            var dm = Kit.Unlit(new Color(.1f, .11f, .12f)); var lek = Kit.Additive(new Color(1f, .82f, .55f, .55f), Kit.RadialTex());
            foreach (float yon in new[] { -1f, 1f })
            {
                float x = Court.MID + yon * 8.4f;
                Kit.Prim(PrimitiveType.Quad, "lamba_direk", g, Kit.W(x, Y + .04f, 2.6f), new Vector3(.12f, 5.2f, 1), dm);
                Kit.Prim(PrimitiveType.Quad, "lamba_kol", g, Kit.W(x - yon * .45f, Y + .042f, 5.15f), new Vector3(.9f, .08f, 1), dm);
                Kit.Prim(PrimitiveType.Quad, "lamba_isik", g, Kit.W(x - yon * .85f, Y + .05f, 5.0f), new Vector3(2.2f, 2.2f, 1), lek);
            }
            // ampul zinciri: duvarın üstünde iki yanda sarkan kablo, 35 cm arayla sıcak ampuller (orta şerit dışında)
            var kab = Kit.Unlit(new Color(.08f, .08f, .09f)); var amp = Kit.Additive(new Color(1f, .78f, .45f, .9f), Kit.RadialTex()); var hale = Kit.Additive(new Color(1f, .7f, .4f, .22f), Kit.RadialTex());
            foreach (float yon in new[] { -1f, 1f })
            {
                float xa = Court.MID + yon * 2.7f, xb = Court.MID + yon * 9.6f;
                for (float t = 0; t <= 1.0001f; t += 1f / 20)
                {
                    float x = Mathf.Lerp(xa, xb, t), z = 4.55f - .45f * 4 * t * (1 - t);
                    Kit.Prim(PrimitiveType.Quad, "ampul", g, Kit.W(x, Y + .01f, z - .07f), new Vector3(.09f, .11f, 1), amp);
                    Kit.Prim(PrimitiveType.Quad, "ampul_hale", g, Kit.W(x, Y + .005f, z - .07f), new Vector3(.36f, .36f, 1), hale);
                    if (t < 1) { float x2 = Mathf.Lerp(xa, xb, t + 1f / 20), z2 = 4.55f - .45f * 4 * (t + .05f) * (1 - t - .05f);
                        var kb = Kit.Prim(PrimitiveType.Quad, "kablo", g, Kit.W((x + x2) / 2, Y + .012f, (z + z2) / 2), new Vector3(Mathf.Sqrt((x2 - x) * (x2 - x) + (z2 - z) * (z2 - z)), .02f, 1), kab);
                        kb.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(z2 - z, x2 - x) * Mathf.Rad2Deg); }
                }
            }
            foreach (var c in g.GetComponentsInChildren<Collider>()) Object.Destroy(c);
        }

        // Salonun üstü (2026-11-06, yasin: "yüksek clearlarda daha gerçeğe uygun kaplamalarla doldurulmalı"; öneri artifact'i YAP).
        // Top tepedeyken kamera tribünün üstüne bakıyor, orası tek degrade duvardı. Araştırma (BWF tesis şartnamesi, yayın
        // görüntüleri, muadiller): topun arkası koyu ve mat kalır ki beyaz tüy okunsun; ışık kortun tam üstünde değil iki yanda
        // armatür sıraları; tribünün üstünde ikinci kat oturma ve önünde LED şerit; uzaklaştıkça karanlık. Uygulama:
        //  - İkinci kat tribün: tek dörtgen, kendi ürettiğimiz 256×48 doku (soluk baş noktaları, yukarı doğru kararır). Sahne
        //    nesnesi değil doku: yüzlerce kapsül yerine tek çizim.
        //  - Önünde ince LED şerit (sahanın vurgu rengi, %45 parlaklık): yayın salonlarının ikinci kat bandı.
        //  - Tavan: duvarın üst üçte biri zaten koyu; iki yanda (orta 5 m boş) üç sıra armatür ışığı, sönük ışınsal leke (ışık hesabı yok).
        //  - Sahaya göre tek imza: turnuvada ülke flamaları, okulda okul flamaları ve basketbol potası, salonda akustik paneller.
        // Orta şerit (topun yolu, MID ± 2,5 m) yalnız koyu tribün dokusu taşır; parlak öğe yok. Hepsi tek seferlik basit geometri.
        static readonly Dictionary<string, string> VURGU = new Dictionary<string, string> { {"salon","#7fd3c7"},{"turnuva","#c4ed3f"},{"okul","#ffb35c"},{"neon","#5ff3ff"} };
        static void UstSalon(Transform k, string saha, float Y, float GEN)
        {
            var g = new GameObject("ust_salon").transform; g.SetParent(k, false);
            string vr; if (!VURGU.TryGetValue(saha, out vr)) vr = VURGU["salon"]; var cr = CevreRenk(saha); if (cr != null) vr = cr[2];
            // ikinci kat: z 2,5–4,3 m
            const float Z0 = 2.5f, Z1 = 4.3f;
            Kit.Prim(PrimitiveType.Quad, "ikinci_kat", g, Kit.W(Court.MID, Y + .02f, (Z0 + Z1) / 2), new Vector3(GEN * .92f, Z1 - Z0, 1), Kit.Clear(Color.white, KalabalikTex(saha)));
            var led = Kit.Hex(vr); led.a = .45f;
            Kit.Prim(PrimitiveType.Quad, "led_serit", g, Kit.W(Court.MID, Y + .03f, Z0 - .12f), new Vector3(GEN * .92f, .14f, 1), Kit.Clear(led));
            // armatür sıraları: iki yanda, üç sıra (z 6,2 / 7,0 / 7,8), ortada boşluk
            var lek = Kit.Additive(new Color(1, .95f, .82f, .5f), Kit.RadialTex());
            for (int sira = 0; sira < 3; sira++)
            {
                float z = 6.2f + sira * .8f, boy = .55f - sira * .1f;
                for (int i = 0; i < 4; i++) foreach (float yon in new[] { -1f, 1f })
                {
                    float x = Court.MID + yon * (2.8f + i * 1.6f); if (Mathf.Abs(x - Court.MID) > GEN / 2 - .6f) continue;
                    Kit.Prim(PrimitiveType.Quad, "armatur", g, Kit.W(x, Y + .04f, z), new Vector3(boy * 1.6f, boy * .5f, 1), lek);
                }
            }
            if (saha == "turnuva")
            {   // ülke flamaları: ikinci katın üstünde, orta şerit dışında; iki renkli dikey bant (bayrak deseni değil, renk çifti)
                string[][] cift = { new[]{"#d8323c","#f4f1ea"}, new[]{"#1f5fbf","#f2c14e"}, new[]{"#2e9a5a","#f4f1ea"}, new[]{"#f4f1ea","#c8102e"}, new[]{"#111111","#f2c14e"}, new[]{"#0b3d91","#d8323c"} };
                int n = 0; int[] fs; if (cr == null || !CEVRE_FLAMA.TryGetValue(Cevre, out fs)) fs = null;
                for (float x = Court.MID - GEN * .44f; x < Court.MID + GEN * .44f; x += 1.15f)
                {
                    if (Mathf.Abs(x - Court.MID) < 2.5f) continue; var c = fs != null ? cift[fs[n++ % fs.Length]] : cift[n++ % cift.Length];
                    Kit.Prim(PrimitiveType.Quad, "flama", g, Kit.W(x - .17f, Y + .03f, Z1 + .55f), new Vector3(.34f, .7f, 1), FlamaMat(Kit.Hex(c[0]) * .8f));
                    Kit.Prim(PrimitiveType.Quad, "flama", g, Kit.W(x + .17f, Y + .03f, Z1 + .55f), new Vector3(.34f, .7f, 1), FlamaMat(Kit.Hex(c[1]) * .8f));
                }
            }
            else if (saha == "okul")
            {   // okul flamaları (iki uzun, sol ve sağ) + sağda basketbol potası (pano + çember), orta şerit boş
                foreach (float yon in new[] { -1f, 1f })
                    Kit.Prim(PrimitiveType.Quad, "okul_flama", g, Kit.W(Court.MID + yon * 5.4f, Y + .03f, Z1 + 1.1f), new Vector3(.9f, 1.8f, 1), Kit.Unlit(Kit.Hex(yon < 0 ? "#8e2b2b" : "#24406b") * .85f));
                float px = Court.MID + 7.6f;
                Kit.Prim(PrimitiveType.Quad, "pota_pano", g, Kit.W(px, Y + .2f, 3.7f), new Vector3(1.6f, 1.05f, 1), Kit.Unlit(new Color(.82f, .8f, .74f)));
                Kit.Prim(PrimitiveType.Quad, "pota_cerceve", g, Kit.W(px, Y + .21f, 3.55f), new Vector3(.55f, .4f, 1), Kit.Unlit(new Color(.55f, .3f, .2f)));
                Kit.Prim(PrimitiveType.Cylinder, "pota_cember", g, Kit.W(px, Y + .45f, 3.2f), new Vector3(.45f, .01f, .45f), Kit.Unlit(Kit.Hex("#e0662a")));
            }
            else if (saha == "neon") NeonSalon(g, Y);
            else
            {   // salon: akustik duvar panelleri, iki yanda 3×2 ızgara, duvardan biraz açık
                var pm = Kit.Unlit(new Color(.17f, .23f, .28f));
                for (int i = 0; i < 3; i++) for (int j = 0; j < 2; j++) foreach (float yon in new[] { -1f, 1f })
                    Kit.Prim(PrimitiveType.Quad, "akustik", g, Kit.W(Court.MID + yon * (3.6f + i * 1.9f), Y + .03f, Z1 + .6f + j * .95f), new Vector3(1.6f, .8f, 1), pm);
            }
            foreach (var c in g.GetComponentsInChildren<Collider>()) Object.Destroy(c);
        }
        // Neon salon duvarı (örnek görsel): iki yanda dikey neon panolar (pembe, mor, camgöbeği, mavi), üstte beyaz şerit
        // armatürler ve bulanık ışık lekeleri (bokeh). Hepsi eklemeli, ışık hesabı yok, tek seferlik. Orta şerit (MID ± 2,5 m)
        // boş: top tepedeyken arkası koyu kalır. Aynı tohum: her açılışta aynı duvar.
        static void NeonSalon(Transform g, float Y)
        {
            var rnd = new System.Random(26); var yumusak = Kit.RadialTex();
            string[] renk = { "#ff4fc8", "#8b5cff", "#38e8ff", "#3f7bff", "#ff3d7f" };
            foreach (float yon in new[] { -1f, 1f })
                for (int i = 0; i < 4; i++)
                {
                    float x = Court.MID + yon * (3.3f + i * 1.75f), h = .9f + (float)rnd.NextDouble() * .9f, z = .9f + (float)rnd.NextDouble() * 1.2f;
                    var c = Kit.Hex(renk[rnd.Next(renk.Length)]);
                    Kit.Prim(PrimitiveType.Quad, "neon_pano", g, Kit.W(x, Y + .03f, z), new Vector3(.8f, h, 1), Kit.Additive(new Color(c.r, c.g, c.b, .55f), PanoTex()));
                    Kit.Prim(PrimitiveType.Quad, "neon_pano_hale", g, Kit.W(x, Y + .025f, z), new Vector3(1.9f, h + 1f, 1), Kit.Additive(new Color(c.r, c.g, c.b, .22f), yumusak));
                }
            // şerit armatürler: iki yanda, tavana doğru içe yaklaşan (perspektif) beyaz-mavi uzun lekeler
            for (int s = 0; s < 3; s++) foreach (float yon in new[] { -1f, 1f })
            {
                float x = Court.MID + yon * (6.8f - s * 1.1f), z = 5.6f + s * .9f;
                Kit.Prim(PrimitiveType.Quad, "neon_armatur", g, Kit.W(x, Y + .04f, z), new Vector3(1.6f - s * .3f, .32f, 1), Kit.Additive(new Color(.85f, .93f, 1f, .7f), yumusak));
            }
            // bokeh: 22 yumuşak daire, iki yan bölgede, farklı boy ve renkte
            for (int i = 0; i < 22; i++)
            {
                float yon = i % 2 == 0 ? -1 : 1, x = Court.MID + yon * (2.8f + (float)rnd.NextDouble() * 7.5f), z = .5f + (float)rnd.NextDouble() * 6.5f, b = .35f + (float)rnd.NextDouble() * .8f;
                var c = Kit.Hex(renk[rnd.Next(renk.Length)]);
                Kit.Prim(PrimitiveType.Quad, "bokeh", g, Kit.W(x, Y + .035f, z), new Vector3(b, b, 1), Kit.Additive(new Color(c.r, c.g, c.b, .18f + (float)rnd.NextDouble() * .2f), yumusak));
            }
        }
        // Neon pano dokusu: kenarları yumuşak, ortası dolu dikdörtgen (eklemeli malzemede parlayan tabela).
        static Texture2D panoTex, seritTex, seritTexV;
        static Texture2D PanoTex()
        {
            if (panoTex != null) return panoTex; const int N = 32; panoTex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float dx = Mathf.Min(x, N - 1 - x) / 6f, dy = Mathf.Min(y, N - 1 - y) / 6f, a = Mathf.Clamp01(Mathf.Min(dx, dy));
                panoTex.SetPixel(x, y, new Color(1, 1, 1, a * a));
            }
            panoTex.Apply(); return panoTex;
        }
        // Çizgi halesi dokusu: u boyunca ortası parlak, kenara doğru sönen bant (v sabit).
        static Texture2D SeritTex(bool dikey = false)
        {
            if (dikey)
            {
                if (seritTexV != null) return seritTexV; const int M = 32; seritTexV = new Texture2D(2, M, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < M; y++) { float d = Mathf.Abs(y - (M - 1) / 2f) / ((M - 1) / 2f), a = Mathf.Pow(1 - d, 2.2f); seritTexV.SetPixel(0, y, new Color(1, 1, 1, a)); seritTexV.SetPixel(1, y, new Color(1, 1, 1, a)); }
                seritTexV.Apply(); return seritTexV;
            }
            if (seritTex != null) return seritTex; const int N = 32; seritTex = new Texture2D(N, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int x = 0; x < N; x++) { float d = Mathf.Abs(x - (N - 1) / 2f) / ((N - 1) / 2f), a = Mathf.Pow(1 - d, 2.2f); seritTex.SetPixel(x, 0, new Color(1, 1, 1, a)); seritTex.SetPixel(x, 1, new Color(1, 1, 1, a)); }
            seritTex.Apply(); return seritTex;
        }
        // İkinci kat kalabalığı: koyu zemin üstünde soluk giysi/baş noktaları; satırlar yukarı doğru kararır ve seyrelir.
        static Texture2D KalabalikTex(string saha)
        {
            const int W = 256, H = 48; var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[W * H]; Color zemin = saha == "okul" ? new Color(.16f, .12f, .09f) : new Color(.08f, .11f, .15f);
            for (int i = 0; i < px.Length; i++) px[i] = zemin;
            string[] giysi = { "#e85d4f", "#3f7fd8", "#f2c14e", "#f4f1ea", "#8e5bd1", "#3fb37f", "#ff8a3c", "#5fc4d9" };
            var rnd = new System.Random(5);
            for (int sira = 0; sira < 4; sira++)
            {
                int y0 = 4 + sira * 11; float sol = .55f - sira * .1f;   // yukarı (y büyük) kararır
                for (int x = 2; x < W - 2; x += 4)
                {
                    if (rnd.NextDouble() > .78) continue; var c = Color.Lerp(zemin, Kit.Hex(giysi[rnd.Next(giysi.Length)]), sol);
                    var bas = Color.Lerp(zemin, new Color(.85f, .68f, .52f), sol * .8f); int xx = x + rnd.Next(2);
                    for (int dy = 0; dy < 5; dy++) for (int dx = 0; dx < 3; dx++) px[(y0 + dy) * W + xx + dx] = c;
                    for (int dy = 5; dy < 7; dy++) for (int dx = 0; dx < 2; dx++) px[(y0 + dy) * W + xx + dx] = bas;
                }
            }
            tex.SetPixels(px); tex.Apply(false, true); return tex;
        }

        // 2026-12-22 akıcılık ölçümü (r505): iki hakem maçın üçgenlerinin yarısıydı (836 binin 438 bini). Sprint gövdesi 32 bin üçgen ve
        // seçilen her piksel ışığı onu bir kez daha çizer (neon kortta ölçülen kazanç 836 → 775 bin, r524; kareler gözle aynı); oysa hakemler 50°'lik ışık havuzunun dışında oturur (oturuş boyunda yarıçap ~3,5 m, hakem
        // ~3,9 m). Hakemler ayrı katmanda, tavan lambaları o katmanı atlar: güneş, gölge, yan ve mekân ışığı aynen sürer.
        public const int HAKEM_KATMAN = 29;
        // Tekrarda figürler (2026-12-26, r1119/r1121/r1124 dökümü): piksel ışığı her parçayı bir kez daha çizdirir; uçuşta 26 parçalı iki oyuncu ve üç dört ışık
        // canlı rallinin yükünü aşıyordu. Tekrar boyunca figürler bu katmanlara geçer: mekân dolgusunun, küçük parçalarda (göz, ağız, düğme, bant) üstlerindeki
        // lambanın da köşe başına hesaplanan eşi boyar (ek çizimi yok). Gövde, kollar ve bacaklar lamba ışığını piksel başına alır, kort ışığı aynen kalır.
        public const int TEKRAR_BEN_KUCUK = 24, TEKRAR_RAKIP_KUCUK = 25, TEKRAR_HAKEM = 26, TEKRAR_GOVDE = 27;
        const int TEKRAR_LAMBASIZ = 1 << TEKRAR_BEN_KUCUK | 1 << TEKRAR_RAKIP_KUCUK | 1 << TEKRAR_HAKEM, TEKRAR_MASKE = TEKRAR_LAMBASIZ | 1 << TEKRAR_GOVDE;
        static void KoseIsigi(Light l, int maske, float kat)
        {
            var g = new GameObject(l.name + "_es"); g.transform.SetParent(l.transform, false); var e = g.AddComponent<Light>(); e.type = LightType.Point; e.range = l.range; e.intensity = l.intensity * kat; e.color = l.color;
            e.shadows = LightShadows.None; e.renderMode = LightRenderMode.ForceVertex; e.cullingMask = maske;
        }
        // Yayın ışığı: tavanda kortun boyunca üç lamba (HTML lamba havuzları NET×.45, NET, NET×1.55), sıcak beyaz.
        static void Isik(Transform k, bool neon = false)
        {
            if (neon)
            {   // Neon: iki yandan alçak renkli dolgu (solda pembe, sağda camgöbeği): oyuncuların kenarında görseldeki renkli parıltı.
                // Gölge yok, menzil kısa: kort zemininin ortası yayın ışığında kalır, yeşil mat rengini korur.
                for (int yi = 0; yi < 2; yi++)
                {
                    float x = yi == 0 ? -1f : Court.CW + 1f; var c = yi == 0 ? new Color(1f, .35f, .85f) : new Color(.3f, .9f, 1f);
                    var g = new GameObject("neon_dolgu"); g.transform.SetParent(k, false); var l = g.AddComponent<Light>(); l.type = LightType.Point;
                    g.transform.position = Kit.W(x, Court.NET, 1.3f); l.range = 9; l.intensity = 2.2f; l.color = c; l.shadows = LightShadows.None;
                }
            }
            if (mekanIsik != null && mekanDolgu != null)
            {   // Manzaradan gelen ışık (yasin 2026-12-01: "ışık atmosfer de uyumlu olmalı demiştik"; 30 Kas'taki %20 tavan tonu cihazda
                // fark edilmedi). Rakibin arkasında, duvarın önünde tek nokta ışık: gün batımında turuncu, gecede mavi, sahilde gök
                // mavisi. Uzak kortu, rakibin sırtını ve tribünü manzaranın rengine boyar; yakın kort tavan ışığında kalır (top ve
                // çizgiler okunur). Gölge yok, kortla birlikte kurulup yıkılır. Sahne ışığı (güneş, ortam) bilerek aynı: onlar
                // menü portrelerini de aydınlatır, tura göre değişseydi portre önbelleği renk alırdı.
                var g = new GameObject("mekan_dolgu"); g.transform.SetParent(k, false); var l = g.AddComponent<Light>(); l.type = LightType.Point;
                g.transform.position = Kit.W(Court.MID, -2.2f, 3.2f); l.range = 13; l.intensity = 2.4f; l.color = Kit.Hex(mekanDolgu); l.shadows = LightShadows.None; l.cullingMask = ~TEKRAR_MASKE; KoseIsigi(l, TEKRAR_MASKE, 1);
            }
            foreach (float y in new[] { Court.NET * .45f, Court.NET, Court.NET * 1.55f })
            {
                var g = new GameObject("lamba"); g.transform.SetParent(k, false); var l = g.AddComponent<Light>(); l.type = LightType.Spot;
                g.transform.position = Kit.W(Court.MID, y, 9); g.transform.rotation = Quaternion.Euler(90, 0, 0);
                // Stüdyo incelemesi (2026-11-05, sanat 3): 62° → 50°, ışık havuzu kortu toplar, kenarlar hafif kararır (doğal vinyet).
                l.spotAngle = neon ? 44 : 50; l.range = 16; l.cullingMask = ~(1 << HAKEM_KATMAN | TEKRAR_LAMBASIZ); l.intensity = neon ? 1.05f : 1.6f; l.color = neon ? new Color(.9f, .95f, 1f) : new Color(1, .965f, .88f); l.shadows = LightShadows.None;
                if (mekanIsik != null) l.color = Color.Lerp(l.color, Kit.Hex(mekanIsik), .45f);
                if (y != Court.NET) KoseIsigi(l, 1 << (y > Court.NET ? TEKRAR_BEN_KUCUK : TEKRAR_RAKIP_KUCUK), .9f);
            }
        }
    }
}
