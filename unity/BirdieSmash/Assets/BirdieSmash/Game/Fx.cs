// Dünya uzayı efektleri. 2026-12-24 (yasin: "Vuruş efektleri ışıkları vs bir inceler misin, kalitemize yakışır olmalılar") yenilendi:
//   vuruş, düşüş ve sayı efektleri Core/EfektKume'de hesaplanır (dil ve kurallar orada), burada TEK ağ ve TEK malzemeyle çizilir. Eskiden üç
//   parçacık sistemi (eklemeli yıldız, elips tüy, ışık çizgisi) ve vuruş başına LineRenderer halkası vardı; dokular 32 piksel ve kodla çiziliydi.
//   Atlas Blender'da hazırlanan tüy, konfeti ve toz kareleri + fırça çizimleri (tool/efekt/). Saat oyunun saatidir (Tick dt): duraklatınca durur,
//   anlık tekrarda ağır çekimle akar.
//   koşu çizgisi ve erişim halkası: yalnız Usta'da (koşu sende); erişim 1,15 m.
//   antrenman hedef alanı: rakip kortunda soluk limon bant + kesikli kenar ("Hedef" yazısı Hud'da).
// Hareketi azalt: savrulan ve büyüyen hiçbir efekt yok, yalnız yer izi söner. Kalite basamağı 0: parça sayısı yarıya iner.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public class Fx : MonoBehaviour
    {
        readonly EfektKume kume = new EfektKume(); Mesh ag; MeshRenderer agR; Material agM; bool agBos = true; Camera cam; int isit;
        static readonly VertexAttributeDescriptor[] KOSE = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4) };
        const MeshUpdateFlags HIZLI = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;
        public static string Durum = "?";   // ekran turu raporu: atlas ve gölgelendirici bulundu mu
        public int Dortgen { get { return kume.Dortgen; } }   // ekran turu raporu: o an çizilen dörtgen sayısı
        LineRenderer kosu, erisim, hedefKenar; Transform kosuNokta, hedefBant; Material hedefM; bool hedefNisan;

        public static Fx Build(Transform root, Camera cam)
        {
            var g = new GameObject("efekt"); g.transform.SetParent(root, false); var f = g.AddComponent<Fx>(); f.cam = cam; f.Init(); return f;
        }
        void Init()
        {
            var sh = Resources.Load<Shader>("shader/BirdieEfekt"); if (sh == null || !sh.isSupported) sh = Shader.Find("Sprites/Default"); var tx = Resources.Load<Texture2D>("efekt/efekt_atlas");
            Durum = (sh != null ? sh.name : "gölgelendirici yok") + " · atlas " + (tx != null ? tx.width + " " + tx.format : "yok");
            agM = new Material(sh); if (tx != null) agM.mainTexture = tx;
            ag = new Mesh { name = "efekt_ag" }; ag.MarkDynamic(); ag.SetVertexBufferParams(EfektKume.EN_DORTGEN * 4, KOSE);
            var ix = new ushort[EfektKume.EN_DORTGEN * 6]; for (int i = 0; i < EfektKume.EN_DORTGEN; i++) { int v = i * 4, o = i * 6; ix[o] = (ushort)v; ix[o + 1] = (ushort)(v + 2); ix[o + 2] = (ushort)(v + 1); ix[o + 3] = (ushort)v; ix[o + 4] = (ushort)(v + 3); ix[o + 5] = (ushort)(v + 2); }
            ag.SetIndexBufferParams(ix.Length, IndexFormat.UInt16); ag.SetIndexBufferData(ix, 0, 0, ix.Length); ag.subMeshCount = 1; ag.SetSubMesh(0, new SubMeshDescriptor(0, 0), HIZLI); ag.bounds = new Bounds(Vector3.zero, Vector3.one * 60);
            var g = Kit.MeshObj("efekt_ag", transform, ag, agM); agR = g.GetComponent<MeshRenderer>(); agR.receiveShadows = false; agR.enabled = tx != null;
            kume.Tohum((uint)Random.Range(1, int.MaxValue));
            var mavi = new Color(79 / 255f, 184 / 255f, 1, .5f);
            kosu = Kit.Line("kosu", transform, Kit.Clear(mavi, Kit.DashTex(2, 5)), false, true); kosu.textureMode = LineTextureMode.Tile; kosu.widthMultiplier = .04f;
            kosuNokta = Kit.Prim(PrimitiveType.Quad, "kosu_nokta", transform, Vector3.zero, new Vector3(.3f, .3f, 1), Kit.Clear(new Color(mavi.r, mavi.g, mavi.b, .6f), Kit.RadialTex())).transform; kosuNokta.rotation = Quaternion.Euler(90, 0, 0);
            erisim = Kit.Line("erisim", transform, Kit.Clear(new Color(mavi.r, mavi.g, mavi.b, .16f)), true, true); erisim.widthMultiplier = .025f;
            hedefM = Kit.Clear(new Color(.847f, 1, .353f, .10f));
            hedefBant = Kit.Prim(PrimitiveType.Quad, "hedef_bant", transform, Vector3.zero, Vector3.one, hedefM).transform; hedefBant.rotation = Quaternion.Euler(90, 0, 0);
            hedefKenar = Kit.Line("hedef_kenar", transform, Kit.Clear(new Color(.847f, 1, .353f, .6f), Kit.DashTex(6, 5)), true, true); hedefKenar.textureMode = LineTextureMode.Tile; hedefKenar.widthMultiplier = .04f;
        }
        void OnDestroy() { if (ag != null) Destroy(ag); if (agM != null) Destroy(agM); }
        // ---- Renkli maç (2026-11-26) ---- top izi (ShuttleView) hâlâ bu tür renklerini taşır; efektlerin rengi EfektKume.VurusRenk'te.
        public static readonly Color TURUNCU = new Color(1, .54f, .24f), GOK = new Color(.48f, .84f, 1), PEMBE = new Color(1, .54f, .82f), NANE = new Color(.55f, 1, .78f);
        public static Color VurusRenk(string type)
        {
            switch (type) { case "smash": case "jump": case "kill": return TURUNCU; case "drive": case "push": return GOK; case "drop": case "block": return PEMBE; default: return NANE; }
        }
        // ---- Olaylar (GameRoot.OnEvent, GameRootTekrar, Hud) ----
        // Vuruş: at temas noktası, cikis topun hızı (dünya). tur uçuş türü ya da vuruşun adı; ben: rakibin smacı lila.
        public void Vurus(Vector3 at, Vector3 cikis, string tur, bool buyuk, bool arka, bool servis, bool ben, bool akis, float bekle = 0)
        {
            Hazir(); if (ben) kume.PencereVur(); int s = EfektKume.Sinif(tur, buyuk, arka); kume.Vurus(at.x, at.y, at.z, cikis.x, cikis.y, cikis.z, s, servis, akis && ben ? EfektKume.ALTIN : EfektKume.VurusRenk(s, ben), bekle);   // bekle: temas donması; hava çizgisi topla birlikte kalkar
        }
        public void TamOrta(Vector3 at, bool okudun = false) { Hazir(); kume.TamOrta(at.x, at.y, at.z, okudun ? EfektKume.GOK : EfektKume.ALTIN); }   // altın: hedefteki iç halka = tam orta
        public void YereDus(Vector3 yer, Vector3 gelis, bool sert, bool ben) { Hazir(); kume.YereDus(yer.x, yer.z, gelis.x, gelis.z, sert, ben ? EfektKume.LIMON : EfektKume.LILA); }
        public void Tuy(Vector3 at, int adet, float hiz) { Hazir(); kume.Tuyler(at.x, at.y, at.z, 0, .2f, 0, adet, hiz, false); }
        public void AyakToz(Vector3 yer, Vector3 gidis, int adet, float boy) { Hazir(); kume.AyakToz(yer.x, yer.z, gidis.x, gidis.z, adet, boy); }
        public void YerHalka(Vector3 yer, float r0, float r1, float sure, EfektKume.Renk c) { Hazir(); kume.YerHalka(yer.x, yer.z, r0, r1, sure, c); }
        // Kâğıt konfeti: benim sayım limon/altın/gök, rakibinki az ve lila (kutlama benim).
        public void Konfeti(Vector3 at, int adet, bool ben = true, float guc = 1, float boy = .20f)
        {
            Hazir(); if (ben) kume.Konfeti(at.x, at.y, at.z, adet, 3.2f * guc, 5.6f * guc, 2.2f, boy, EfektKume.LIMON, EfektKume.ALTIN, EfektKume.GOK); else kume.Konfeti(at.x, at.y, at.z, adet, 2.2f, 3.4f, 1.2f, boy, EfektKume.LILA, EfektKume.LILA, EfektKume.BEYAZ);
        }
        // Ekranın üst bandından süzülen konfeti (sayı ve maç sonu, Hud): kameraya 6 m uzakta, dar yayılır.
        public void KonfetiEkran(Vector3 at, int adet) { Hazir(); kume.Konfeti(at.x, at.y, at.z, adet, .4f, 1.6f, 1.5f, .17f, EfektKume.LIMON, EfektKume.ALTIN, EfektKume.GOK); }
        void Hazir() { kume.azalt = Ayar.reduce; kume.kademe = Kalite.Basamak; }
        // Ekran turu (`ekran/kisa-dalga-*`, EkranTuru.DalgaTuru): halkanın gövdeyle örtüşmesi aynı karede halkalı/halkasız çizimin farkıyla ölçülür. Oyun çağırmaz.
        public void DalgaTest(Vector3 at, bool yer) { if (yer) kume.YerHalka(at.x, at.z, .3f, 1.1f, .4f, EfektKume.ALTIN); else kume.Vurus(at.x, at.y, at.z, 0, -.3f, 1, 4, false, EfektKume.LIMON); }
        public int DalgaSayisi { get { return kume.HalkaSay(); } }
        public void DalgaGorunur(bool g) { agR.enabled = g; }
        public void DalgaYas(float t) { kume.HalkaYas(Mathf.Clamp(t, 0, .99f)); }
        // 2026-11-13 (yasin: "sayı olduktan sonra topun gölgesi servis pozisyonundayken bir süre daha kalıyor"): servis kurulunca yerde kalan iz .25 sn'de söner.
        public void IzSondur() { kume.IzSondur(); }
        // Gölgelendirici ısıtma (2026-11-07, Ar-Ge 02:06 #1): Metal yeni varyantı ilk çizimde derler. Maç perdesi kapalıyken kameranın önünde
        // görünmeyen (alfa 0) tek dörtgen iki kare çizilir; ilk vuruş takılmaz.
        public void Isit() { isit = 2; }
        public void Temizle() { kume.Temizle(); AgYaz(0); }

        void AgYaz(int q)
        {
            if (q == 0 && agBos) return; agBos = q == 0;
            if (q > 0) ag.SetVertexBufferData(kume.kose, 0, 0, q * 4 * EfektKume.KOSE, 0, HIZLI);
            ag.SetSubMesh(0, new SubMeshDescriptor(0, q * 6), HIZLI);
        }
        // Gövdenin gerisi (2026-12-19, yasin: "Halkayı da düzelt"): vuruş efektleri oyuncunun gövde merkezinin GOVDE_ARKA gerisine itilir.
        const float GOVDE_ARKA = .7f;
        static EfektKume.Govde Govde(Vector3 b, Vector3 cp, Vector3 fw) { b.y = 1; return new EfektKume.Govde { x = b.x, z = b.z, derin = Vector3.Dot(b - cp, fw) + GOVDE_ARKA }; }
        // kameraya göre dörtgenler: kamera bu karede henüz yerleşmemiş olabilir (GameRoot.Update sonu), bir kare gecikme gözle seçilmez.
        void Dortgenler(Vector3 ben, Vector3 rakip)
        {
            if (cam == null) return; if (kume.Say == 0 && !kume.PenVar && isit <= 0) { AgYaz(0); return; }
            var t = cam.transform; var cp = t.position; var r = t.right; var u = t.up; var f = t.forward;
            if (isit > 0) { isit--; var k = kume.kose; var o = cp + f * 3; for (int i = 0; i < 4; i++) { int j = i * EfektKume.KOSE; var v = o + r * ((i == 1 || i == 2) ? .05f : -.05f) + u * (i > 1 ? .05f : -.05f); k[j] = v.x; k[j + 1] = v.y; k[j + 2] = v.z; k[j + 3] = k[j + 4] = k[j + 5] = 1; k[j + 6] = 0; k[j + 7] = k[j + 8] = .01f; k[j + 9] = k[j + 10] = 0; } AgYaz(1); return; }
            var b = new EfektKume.Bakis { px = cp.x, py = cp.y, pz = cp.z, rx = r.x, ry = r.y, rz = r.z, ux = u.x, uy = u.y, uz = u.z, fx = f.x, fy = f.y, fz = f.z };
            var g1 = Govde(ben, cp, f); var g2 = Govde(rakip, cp, f); AgYaz(kume.Ciz(ref b, ref g1, ref g2));
        }

        // Vuruş penceresi (Hud.Halo'dan taşındı, 2026-12-26; kural ve boy aynı: Match.ReachInfo, GameRoot.HitR). hitR: vuruş yarıçapı, metre.
        void Pencere(Match M, bool oyun, float hitR)
        {
            Reach I = default(Reach); bool on = oyun && hitR > 0 && M != null && M.s != null && Hud.VurusHalkasi(M) && M.ReachInfo(out I); if (!on) { kume.Pencere(false, 0, 0, 0, 0, 0, 0); return; }
            Hazir(); var w = Kit.W(M.s.x, M.s.y, M.s.z); kume.Pencere(true, w.x, w.y, w.z, hitR, I.kill ? 2 : I.lunge || I.uzan ? 1 : 0, Mathf.Sin(Time.unscaledTime * 1000 / 60));
        }
        public void Tick(Match M, float dt, bool oyun, Vector3 ben, Vector3 rakip, float hitR = 0)
        {
            Pencere(M, oyun, hitR); kume.Adim(dt); Dortgenler(ben, rakip);
            // Usta: koşu çizgisi ve erişim halkası
            bool usta = oyun && M != null && !M.easy && M.s != null;
            kosu.enabled = false; kosuNokta.gameObject.SetActive(false); erisim.enabled = usta;
            if (usta)
            {
                Kit.Ellipse(erisim, Kit.W(M.me.x, M.me.y, .009f), 1.15f, 1.15f);
                if (M.me.HasTarget) { var a0 = Kit.W(M.me.x, M.me.y, .01f); var b0 = Kit.W(M.me.tx, M.me.ty, .01f); if ((b0 - a0).magnitude > .4f) { kosu.enabled = true; kosu.positionCount = 2; kosu.SetPosition(0, a0); kosu.SetPosition(1, b0); kosuNokta.gameObject.SetActive(true); kosuNokta.position = b0; } }
            }
            // antrenman hedef alanı
            float[] h = HedefAlan(oyun ? M : null);
            hedefBant.gameObject.SetActive(h != null); hedefKenar.enabled = h != null;
            if (h != null)
            {
                var hv = M.OgrA() != null ? M.OgrA().v : null; bool ni = hv != null && hv.nisan; if (ni != hedefNisan) { hedefNisan = ni; hedefM.color = new Color(.847f, 1, .353f, ni ? .42f : .10f); hedefKenar.widthMultiplier = ni ? .09f : .04f; }   // nişan ölçümünde hedef tek işarettir, daha belirgin
                float x0 = h[0], x1 = h[1], y0 = h[2], y1 = h[3]; hedefBant.position = Kit.W((x0 + x1) / 2, (y0 + y1) / 2, .006f); hedefBant.localScale = new Vector3(x1 - x0, y1 - y0, 1);
                hedefKenar.positionCount = 4; hedefKenar.SetPosition(0, Kit.W(x0, y0, .008f)); hedefKenar.SetPosition(1, Kit.W(x1, y0, .008f)); hedefKenar.SetPosition(2, Kit.W(x1, y1, .008f)); hedefKenar.SetPosition(3, Kit.W(x0, y1, .008f));
            }
        }
        // Hedef alanı [x0, x1, y0, y1]: Temel derste vuruş türünün bandı (kort genişliği), antrenman görevinde görevin alanı
        // (2026-10-26, Core/Dril.DrilAlan: köşe smacında sırayla sol/sağ köşe, kısa serviste servis kutusunun ön bandı).
        // Alanı olmayan görevde (aldatma, savunma, file öldürme, split) bant çizilmez: ölçü düşüş yerinde değil.
        static float[] HedefAlan(Match M)
        {
            var oa = M != null ? M.OgrA() : null; if (oa == null || oa.bilgi != null) return null;
            // 2026-11-30 (yasin: "halfcourtta sınır belirten çizgiler kaldırılabilir olmalı"): Sonsuz ralli ve Serbest antrenmanda bant
            // yalnız yarım sahanın sınırını gösterir; tercih kapalıysa çizilmez (kural aynı). Yıldızlı görevlerin hedef bandı kalır:
            // orada bant görevin kendisi.
            if (oa.dril != null) { if (!GameRoot.antSinir && (oa.dril.id == Sonsuz.ID || oa.dril.id == Sonsuz.SerbestTanim.id)) return null; return M.DrilAlan(); }
            if (oa.v != null && oa.v.nisan) return M.NisanAlan();   // nişan ölçümü: sıradaki hedef (Core/Ders)
            if (oa.servis != null) return null; string k = M.OgrIstenen(oa); float[] h;
            if (k == null || !Match.OGR_HEDEF.TryGetValue(k, out h)) return null; hBuf[0] = Court.SL; hBuf[1] = Court.SR; hBuf[2] = h[0]; hBuf[3] = h[1]; return hBuf;
        }
        // Tek tampon (2026-11-11, fikir 23:05 #8): Tick her karede, Hud karede 2+ kez soruyordu; okuyan hemen kullanır, saklamaz.
        static readonly float[] hBuf = new float[4];
        public Vector3? HedefMerkez(Match M)
        {
            var h = HedefAlan(M); if (h == null) return null; return Kit.W((h[0] + h[1]) / 2, (h[2] + h[3]) / 2, .01f);
        }
    }
}
