// Rekabet sahnesinin beden katmanı (2026-12-22, yasin: "Oyna sayfasında oyuncumuz ve rakip büyük rekabeti yansıtacak cool ve
// birbirlerini sinir eden bir sahne göstermeli" · "Animasyon fizik atmosfer ve mimikler gerçekçi ve eğlenceli olmalı").
// Sevinç katmanından (SevincPoz) farkı: o, klibin üstüne belirli süreli bir pozu ağırlıkla bindirir ve hareketler arasında her
// seferinde boşta duruşa döner. Atışmada iki figür sürekli birbirine tepki verir; hareket yarıda kesilip başkasına geçebilir.
// Burada her kanal (kalça, gövde, baş, iki el, raket yönü, parmaklar) hedef duruşa sönümlü yayla gider:
//  - Ağırlık: kalça yavaş, gövde ondan hızlı, eller en hızlı yay; hareket kalçadan başlar, el ve raket geriden gelip biraz aşar.
//  - Ayak: yere basan ayak dünyada sabittir (kayma yok). Hedef yeri değişince ayak kalkar, yay çizip basar; önce ağırlık öbür
//    ayağa geçer, iki ayak birden kalkmaz. Tepinmede kalça iniş darbesiyle çöker.
//  - Anatomi: kollar iki kemik IK, sonra oyunun kendi korumaları (GovdeKoru, GirmeKoru, BilekAnatomi, RaketKoru); bacak %98,5
//    boydan fazla uzamaz (kalça alçalır), baş/boyun sınırlı. Hesap sağ ellidir; solakta sahne ters verilir, poz sonda aynalanır (RekabetTers).
// Ölçüler bedene göre: L = kol boyu, H = bacak boyu; aynı duruş dört beden tipinde ve maskotlarda çalışır. Karede ayırma yok.
using UnityEngine;

namespace BirdieSmash.Game
{
    // Yüz ifadesi, 0–1 (bakYan − sol + sağ, bakDik − aşağı + yukarı; sağ/sol karakterin kendi tarafı). Alanlar yüz ağının şekil
    // anahtarlarıyla bire bir (kirp_sol/sag, kisik, gozler_iri, bak_*, kas_kalk_*, kas_cat, kas_uzgun, gulumse, sirit_*, dudak_buk,
    // agiz_ac, bagir, sasir, dis_sik, yanak_sis); anahtarı olmayan modelde YuzUygula eldeki parçalara (kapak, ağız, dil) indirger.
    public struct YuzIfade
    {
        public float kirp, kirpSag, kisik, iri, bakYan, bakDik, kasSol, kasSag, cat, uzgun, gulus, siritSol, siritSag, buk, ac, bagir, sas, dis, yanak, dil;
        public static YuzIfade Git(YuzIfade a, YuzIfade b, float k)
        {
            a.kirp += (b.kirp - a.kirp) * k; a.kirpSag += (b.kirpSag - a.kirpSag) * k; a.kisik += (b.kisik - a.kisik) * k; a.iri += (b.iri - a.iri) * k; a.bakYan += (b.bakYan - a.bakYan) * k; a.bakDik += (b.bakDik - a.bakDik) * k;
            a.kasSol += (b.kasSol - a.kasSol) * k; a.kasSag += (b.kasSag - a.kasSag) * k; a.cat += (b.cat - a.cat) * k; a.uzgun += (b.uzgun - a.uzgun) * k; a.gulus += (b.gulus - a.gulus) * k;
            a.siritSol += (b.siritSol - a.siritSol) * k; a.siritSag += (b.siritSag - a.siritSag) * k; a.buk += (b.buk - a.buk) * k; a.ac += (b.ac - a.ac) * k; a.bagir += (b.bagir - a.bagir) * k;
            a.sas += (b.sas - a.sas) * k; a.dis += (b.dis - a.dis) * k; a.yanak += (b.yanak - a.yanak) * k; a.dil += (b.dil - a.dil) * k;
            return a;
        }
    }

    // Hedef duruş: kanal dizisi + yüz + hız. Kurucu zinciri okunur kalsın diye alan adları kısa; bütün örnekler statik.
    public class Durus
    {
        // Kanallar. El hedefi: omuzdan (sağ, yukarı, ileri) L biriminde; orta/yuz 1 iken kaynak göğüs ortası ya da yüzün ortası.
        public const int KX = 0, KY = 1, KZ = 2, DON = 3, LEG = 4, GX = 5, GY = 6, GZ = 7, BX = 8, BY = 9, BZ = 10, BAK = 11, OMZ = 12,
            RX = 13, RD = 16, RY = 19, RO = 22, RB = 23, SX = 24, SD = 27, SO = 30, SB = 31, PAR = 32, ISR = 33, ORT = 34, N = 35,
            FLX = 0, FLZ = 1, FLY = 2, FRX = 3, FRZ = 4, FRY = 5;
        public readonly float[] v = new float[N]; public readonly float[] ayak = { -.02f, .1f, -10, .03f, -.12f, 16 }; public YuzIfade yuz; public float hiz = 1, acik; public float yakin, topa, topBak; public float topAlt = -.8f; public Vector3 topOmuz = new Vector3(.1f, 1.05f, .2f); public bool serbest;   // topa: raketin başı tüy topa uzanır (0–1), topBak: gözü topta   // serbest: raket tüy topun önünden geçebilir (çevirme, vuruş); yakin: geniş aralıkta ortaya bir adım atar (RekabetYakin); acik: bakış kameraya ne kadar açılır (0 rakibe – 1 seyirciye)
        public Durus() { v[BAK] = 1; Raket(.5f, .55f, .55f); Dirsek(1, -.2f, -.6f); SolDirsek(-1, -.2f, -.6f); Sag(.26f, -.68f, .2f); Sol(-.26f, -.8f, .06f); El(.55f); }
        public Durus(Durus a) { System.Array.Copy(a.v, v, N); System.Array.Copy(a.ayak, ayak, 6); yuz = a.yuz; hiz = a.hiz; acik = a.acik; yakin = a.yakin; serbest = a.serbest; topa = a.topa; topBak = a.topBak; topOmuz = a.topOmuz; topAlt = a.topAlt; }
        Durus Y(int i, float a, float b, float c) { v[i] = a; v[i + 1] = b; v[i + 2] = c; return this; }
        public Durus Kalca(float sag, float yuk, float ileri) { return Y(KX, sag, yuk, ileri); }                       // H birimi
        public Durus Govde(float egil, float bur, float yat) { return Y(GX, egil, bur, yat); }                          // ° (+ öne, + sağa dön, + sola yat)
        public Durus Bas(float egil, float don, float yat, float bak = 1) { v[BAK] = bak; return Y(BX, egil, don, yat); }   // bak: rakibe bakma ağırlığı
        public Durus Omuz(float kalkik) { v[OMZ] = kalkik; return this; }                                               // köprücük, °
        public Durus Don(float derece, float legen = 0) { v[DON] = derece; v[LEG] = legen; return this; }              // ayaklarla dönüş, yalnız legen dönüşü
        public Durus Sag(float x, float y, float z, float orta = 0, float yuzde = 0) { v[RO] = orta; v[RB] = yuzde; return Y(RX, x, y, z); }
        public Durus Dirsek(float x, float y, float z) { return Y(RD, x, y, z); }
        public Durus Raket(float x, float y, float z) { return Y(RY, x, y, z); }
        public Durus Sol(float x, float y, float z, float orta = 0, float yuzde = 0) { v[SO] = orta; v[SB] = yuzde; return Y(SX, x, y, z); }
        public Durus SolDirsek(float x, float y, float z) { return Y(SD, x, y, z); }
        public Durus El(float yumruk) { v[PAR] = v[ISR] = v[ORT] = yumruk; return this; }                              // sol parmaklar 0 açık – 1 yumruk
        public Durus El(float yumruk, float isaret, float orta) { v[PAR] = yumruk; v[ISR] = isaret; v[ORT] = orta; return this; }
        public Durus Ayak(float solX, float solZ, float solY, float sagX, float sagZ, float sagY) { ayak[0] = solX; ayak[1] = solZ; ayak[2] = solY; ayak[3] = sagX; ayak[4] = sagZ; ayak[5] = sagY; return this; }
        public Durus Yuz(YuzIfade y) { yuz = y; return this; }
        public Durus Acik(float a) { acik = a; return this; }
        public Durus Hiz(float h) { hiz = h; return this; }
        public Durus Yakin(float k = 1) { yakin = k; return this; }
        public Durus Topa(float uzan, float bak = 1) { topa = uzan; topBak = bak; serbest = true; return this; }
        public Durus Omuz(float x, float y, float z, float alt) { topOmuz = new Vector3(x, y, z); topAlt = alt; return this; }   // uzanınca sağ omuzun figürün yerine göre yeri (m; sıçramada tepe anında); alt: raket topa yandan (0) mı alttan (−1) mı değer
        public Durus Serbest() { serbest = true; return this; }
    }

    public partial class PlayerView
    {
        // ---- yay durumu ----
        class RekabetDurum
        {
            public readonly float[] x = new float[Durus.N], hv = new float[Durus.N], ek = new float[Durus.N]; public bool ilk = true;
            public readonly Vector3[] yer = new Vector3[2], bas0 = new Vector3[2]; public readonly float[] donus = new float[2], ayT = { -1, -1 }, basDon0 = new float[2], ayBoy = new float[2]; public readonly bool[] vur = new bool[2];
            public YuzIfade yuz; public float kirpSay = 1.5f, kirpT = -1, gozT, darbe, darbeV, nefes, dT = 9, topAci, topW, cevir, topKol, topAlt = -.8f, zip, zipV; public Vector3 kafaO;
            public Durus d; public readonly float[] once = new float[Durus.N], hedef = new float[Durus.N];
        }
        RekabetDurum rk;
        // Yay frekansı (Hz) ve sönümü, kanal başına: kalça ağır, gövde orta, baş ve eller çevik, raket ucu aşar.
        static readonly float[] RK_F = YayTablo(false), RK_Z = YayTablo(true);
        static float[] YayTablo(bool sonum)
        {
            var t = new float[Durus.N]; System.Action<int, int, float, float> g = (a, b, f, z) => { for (int i = a; i <= b; i++) t[i] = sonum ? z : f; };
            g(Durus.KX, Durus.LEG, 1.9f, .78f); g(Durus.GX, Durus.GZ, 2.4f, .7f); g(Durus.BX, Durus.BZ, 3.1f, .72f); g(Durus.BAK, Durus.BAK, 3, 1); g(Durus.OMZ, Durus.OMZ, 3.2f, .75f);
            g(Durus.RX, Durus.RX + 2, 3.2f, .72f); g(Durus.RD, Durus.RD + 2, 2.6f, 1); g(Durus.RY, Durus.RY + 2, 2.9f, .58f); g(Durus.RO, Durus.RB, 2.8f, 1);
            g(Durus.SX, Durus.SX + 2, 3.4f, .7f); g(Durus.SD, Durus.SD + 2, 2.6f, 1); g(Durus.SO, Durus.SB, 2.8f, 1); g(Durus.PAR, Durus.ORT, 5, .9f);
            return t;
        }
        // Dokununca seçili sevinç: atışma duruşunun üstüne, sevinç katmanının kendisiyle (süre ve ağırlık Afis'te).
        public void RekabetSevinc(string id, float t, float w) { if (id == null || w <= .001f) return; AynaAc(); RekabetSevincIc(id, t, w); AynaKapat(); }
        void RekabetSevincIc(string id, float t, float w) { SevincPoz(id, t, w, Ayar.reduce); GovdeKoru(w); GirmeKoru(); BilekAnatomi(); RaketKoru(id, w); SevincEsya(id, t, w, Ayar.reduce); if (rk != null && mimik != null && Aksesuar.SekilVar(mimik.yuz) && !Bekleme(id)) YuzUygula(YuzIfade.Git(rk.yuz, SEVINC_YUZ, w)); }
        static readonly YuzIfade SEVINC_YUZ = new YuzIfade { gulus = .85f, kisik = .3f, ac = .35f, kasSol = .5f, kasSag = .5f };
        public void RekabetSifirla() { rk = null; }
        // Darbe: tepinmede ya da irkilmede kalçaya verilen hız (H/sn, aşağı +). Ayak: 0 sol, 1 sağ.
        public void RekabetTepin(int ayak) { if (rk == null || rk.ayT[ayak] >= 0) return; rk.ayT[ayak] = 0; rk.bas0[ayak] = rk.yer[ayak]; rk.basDon0[ayak] = rk.donus[ayak]; rk.vur[ayak] = true; }
        public void RekabetDurt() { if (rk == null) return; rk.darbeV += .8f; rk.hv[Durus.BZ] += 60; rk.hv[Durus.OMZ] += 70; }   // dokunuldu: omuz ve baş kısa bir sarsılır
        // Sıçrama (topa yetişmeye): yerden çıkış hızı (m/sn); havada serbest düşüş, inişte dizler çöker (darbe).
        // oda: başın üstünde kalan yer (m); sıçrama onu aşmaz, şapka üst şeridin arkasına girmez.
        public void RekabetZipla(float v, float oda = 9) { if (rk == null || rk.zip > 0 || rk.zipV > 0) return; rk.zipV = Mathf.Min(v * Mathf.Sqrt(Mathf.Max(.5f, RekabetTepe / 1.66f)), Mathf.Sqrt(2 * 9.81f * oda)); rk.zip = 1e-4f; }
        public Vector3 RaketBas { get { return kafa != null ? kafa.position : Vector3.zero; } }
        public Vector3 RekabetGolge;   // disk gölgesinin kayması: ışık ortada ve tepede, gölge dışa düşer (Afis)
        public Vector3 RekabetYakin;   // yakın duruşlarda ortaya atılan adım (dünya; Afis aralığı açtığı kadar)
        // Şapkanın başın ekseninden en uzak yanı ve başın üstüne çıkan boyu (m): geniş siperli ya da çok yüksek şapkada yakın duruşta ortaya
        // adım atılmaz, şapka tüy topa ve ötekinin yüzüne girer. 1 = tam adım, 0 = adım yok, eksi = geri.
        public float RekabetAdimPay()
        {
            Transform k = null; foreach (var t in GetComponentsInChildren<Transform>()) if (t.name == "sapka") { k = t; break; } if (k == null) return 1;
            float yan = 0, ust = 0; Vector3 b = RekabetBas; foreach (var f in k.GetComponentsInChildren<MeshFilter>()) { if (f.sharedMesh == null) continue; var q = f.sharedMesh.bounds; for (int i = 0; i < 8; i++) { var c = f.transform.TransformPoint(q.center + Vector3.Scale(q.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) * .5f - 1))) - b; ust = Mathf.Max(ust, c.y); c.y = 0; yan = Mathf.Max(yan, c.magnitude * .8f); } }
            return 1 - Mathf.Max(Mathf.Clamp((yan - .24f) / .1f, 0, 2.1f), Mathf.Clamp01((ust - .52f) / .1f));   // eksi: sombrero gibi çok geniş siperde yarım adım geri durur
        }
        public System.Action RekabetBasti;   // tepinen ayak yere değdi (kamera sarsıntısı, ses)
        public Vector3 RekabetBas { get { return kHead != null ? kHead.position : transform.position + Vector3.up * 1.4f; } }

        // Başın tepesi (yerden, saç/kulak payıyla): baş küresi varsa ondan.
        public float RekabetTepe { get { float r = BasR(); return (RekabetBas.y - transform.position.y) + (r > 0 ? 1.9f * r : .3f); } }

        // Yukarı uzanan her parçanın (saç, şapka, kulak, balon, sırt eşyası) tepe noktaları, kendi ekseninde: figür kurulunca bir kez ölçülür.
        // Her karede yalnız bunlar ve raketin ucu dönüştürülür; Afis kamerayı en yükseğine göre açar (kesilen şapka ve raket kalmaz).
        readonly System.Collections.Generic.List<Vector3> tepeN = new System.Collections.Generic.List<Vector3>(); readonly System.Collections.Generic.List<Transform> tepeT = new System.Collections.Generic.List<Transform>(); int tepeSay;   // ilk tepeSay nokta tepe, kalanı yana açılan parça (kanat, balon, geniş siper)
        public Vector3 RekabetTepeYer { get; private set; } public Vector3 RekabetUc { get; private set; }
        public void RekabetTepeOlc()
        {
            tepeN.Clear(); tepeT.Clear(); if (kHead == null) return; float alt = transform.position.y + RekabetTepe - .2f;
            foreach (var f in GetComponentsInChildren<MeshFilter>())
            {
                Transform t = f.transform; if (f.sharedMesh == null || kKol != null && kKol[5] != null && t.IsChildOf(kKol[5])) continue; var r = f.GetComponent<Renderer>(); if (r == null || !r.enabled) continue;   // sağ elin altı: raket (solakta da hiyerarşide orada)
                var q = f.sharedMesh.bounds; Vector3 yk = t.InverseTransformDirection(Vector3.up); int ek = Mathf.Abs(yk.x) > Mathf.Abs(yk.y) ? (Mathf.Abs(yk.x) > Mathf.Abs(yk.z) ? 0 : 2) : Mathf.Abs(yk.y) > Mathf.Abs(yk.z) ? 1 : 2, a = (ek + 1) % 3, b = (ek + 2) % 3;
                // kutunun üst yüzünün ortası ve yarı yolda dört köşesi: kubbe ve sivri şapkada kutu köşesi boş kalır
                for (int i = 0; i < 5; i++)
                {
                    Vector3 c = q.center; c[ek] += Mathf.Sign(yk[ek]) * q.extents[ek]; if (i > 0) { c[a] += ((i & 1) * 2 - 1) * q.extents[a] * .55f; c[b] += (i > 2 ? 1 : -1) * q.extents[b] * .55f; }
                    if (t.TransformPoint(c).y > alt) { tepeN.Add(c); tepeT.Add(t); }
                }
            }
            // Sırt eşyası derili ağdır (SirtAg): kutusu eşya kökünün ekseninde, kanatta her yan kendi menteşesiyle döner.
            var sa = SirtDeri(); if (sa != null) for (int i = 0; i < 8; i++) { Transform t; Vector3 c = SirtKose(sa, i, out t); if (t.TransformPoint(c).y > alt) { tepeN.Add(c); tepeT.Add(t); } }
            tepeSay = tepeN.Count;
            if (sa != null) for (int i = 0; i < 8; i++) { Transform t; Vector3 c = SirtKose(sa, i, out t), g = t.TransformPoint(c) - transform.position; g.y = 0; if (g.magnitude > .45f) { tepeN.Add(c); tepeT.Add(t); } }
            foreach (var f in GetComponentsInChildren<MeshFilter>())
            {
                Transform t = f.transform; if (f.sharedMesh == null || kKol != null && kKol[5] != null && t.IsChildOf(kKol[5])) continue; var r = f.GetComponent<Renderer>(); if (r == null || !r.enabled) continue; var q = f.sharedMesh.bounds;
                for (int i = 0; i < 8; i++) { Vector3 c = q.center + Vector3.Scale(q.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) * .5f - 1)), g = t.TransformPoint(c) - transform.position; g.y = 0; if (g.magnitude > .5f) { tepeN.Add(c); tepeT.Add(t); } }
            }
        }
        SkinnedMeshRenderer SirtDeri() { foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>()) if (r.name == "sirt_ag" && r.enabled && r.sharedMesh != null && r.bones != null && r.bones.Length > 0 && r.bones[0] != null) return r; return null; }
        static Vector3 SirtKose(SkinnedMeshRenderer r, int i, out Transform t)
        {
            var q = r.sharedMesh.bounds; Vector3 c = q.center + Vector3.Scale(q.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) * .5f - 1) * .95f); var b = r.bones; int n = b.Length, k = 0;
            if (n > 2 && b[n - 2] != null && b[n - 1] != null && b[n - 2].name == "sirt_y0" && b[n - 1].name == "sirt_y1") k = c.x < 0 ? n - 2 : n - 1; t = b[k]; return k == 0 ? c : r.sharedMesh.bindposes[k].MultiplyPoint3x4(c);
        }
        // Üst şeride en yakın nokta (us: üst sınırın eğimi); raketin ucu da sayılır.
        public Vector3 RekabetTepeBul(float us)
        {
            Vector3 en = kHead != null ? new Vector3(kHead.position.x, transform.position.y + RekabetTepe, kHead.position.z) : transform.position + Vector3.up * 1.7f; float e = en.y + us * en.z;
            for (int i = 0; i < tepeSay; i++) { if (tepeT[i] == null) continue; Vector3 p = tepeT[i].TransformPoint(tepeN[i]); float v = p.y + us * p.z; if (v > e) { e = v; en = p; } }
            RekabetTepeYer = en; if (kafa != null && kKol != null && kKol[5] != null) { Vector3 h = kKol[solak ? 2 : 5].position, p = h + (kafa.position - h) * 1.27f; RekabetUc = p; p.y = Mathf.Max(p.y - .01f, kafa.position.y + .13f); if (p.y + us * p.z > e) en = p; } else RekabetUc = en; return en;   // raketi RaketAlan da sınırda tutar: payı küçük; yatık rakette çember sapın ekseninden yukarıdadır (.13)
        }

        // Ekranın yan kenarına en yakın nokta (m): |x| + yn·z; kanat, balon ve raketin ucu.
        public float RekabetYanBul(float x0, float z0, float yn)
        {
            float e = Mathf.Abs(RekabetUc.x - x0) + yn * (RekabetUc.z - z0); for (int i = tepeSay; i < tepeN.Count; i++) if (tepeT[i] != null) { Vector3 p = tepeT[i].TransformPoint(tepeN[i]); e = Mathf.Max(e, Mathf.Abs(p.x - x0) + yn * (p.z - z0)); } return e;
        }

        // Karenin pozu. d: hedef duruş; ek: duruşun kendi ritmi (Rekabet.Ritim, yaydan sonra eklenir); bak: bakılan nokta; w: katman ağırlığı.
        public void RekabetPoz(Vector3 pos, float yawDeg, Durus d, float[] ek, Vector3 bak, float dt, float ph, bool donuk, YuzIfade? tepki = null)
        {
            AynaGir(ref pos, ref yawDeg); AynaAc(); if (solak) { bak = Ters(bak); RekabetTers(); }
            RekabetPozIc(pos, yawDeg, d, ek, bak, dt, ph, donuk, tepki); if (solak) RekabetTers(); AynaKapat();
        }
        void RekabetTers() { RekabetYakin = Ters(RekabetYakin); TopYer = Ters(TopYer); TopDurak = Ters(TopDurak); TopEksen = Ters(TopEksen); alanK = Ters(alanK); RekabetGolge = Ters(RekabetGolge); }   // sahne girdileri hesap dünyasına ve geri (PlayerViewAyna)
        void RekabetPozIc(Vector3 pos, float yawDeg, Durus d, float[] ek, Vector3 bak, float dt, float ph, bool donuk, YuzIfade? tepki)
        {
            pozP = -1; ShowPozIc(pos, yawDeg, "idle", .25f);   // kemikler her karede boşta pozundan başlar
            if (anim == null || d == null) return; var hy = tepki ?? d.yuz; if (kKol == null) ZincirKur(); if (kKol == null || kBacak == null || kHip == null) return;
            for (int i = 0; i < 6; i++) if (kKol[i] == null || kBacak[i] == null) return;
            if (rk == null) { rk = new RekabetDurum(); rk.nefes = ph * 7; rk.kirpSay = .8f + Random.value * 2.5f; }
            Vector3 up = yaw.up, ri = yaw.right, fw = yaw.forward; float H = (kBacak[1].position - kBacak[0].position).magnitude + (kBacak[2].position - kBacak[1].position).magnitude;
            float L = (kKol[4].position - kKol[3].position).magnitude + (kKol[5].position - kKol[4].position).magnitude;
            var x = rk.x;
            // Oyunculuk: duruş değişince önce kısa bir ters hazırlık (ani irkilme ve vuruşta yok), sonra hedefi aşan tepki, sonra oturma.
            if (rk.d != d) { if (rk.d != null) { System.Array.Copy(x, rk.once, Durus.N); rk.dT = 0; } rk.d = d; } rk.dT += dt;
            float asim = donuk || rk.dT > .62f ? 0 : d.hiz < 2 && rk.dT < .13f ? -1.16f : .2f * (1 - Mathf.SmoothStep(0, 1, (rk.dT - .3f) / .32f)); if (d.hiz < 1) asim *= .35f;   // ağır, havalı geçişte abartı yok
            for (int i = 0; i < Durus.N; i++) rk.hedef[i] = i < Durus.RO && i != Durus.BAK || i >= Durus.SX && i < Durus.SO ? d.v[i] + (d.v[i] - rk.once[i]) * asim : d.v[i];
            if (rk.ilk || donuk) { System.Array.Copy(d.v, x, Durus.N); System.Array.Clear(rk.hv, 0, Durus.N); rk.yuz = hy; }
            else
            {   // yarı örtük yay, en çok 1/120 sn adım
                int n = Mathf.Clamp(Mathf.CeilToInt(dt * 120), 1, 8); float h = Mathf.Min(dt, .066f) / n;
                for (int s = 0; s < n; s++)
                {
                    for (int i = 0; i < Durus.N; i++) { float w0 = RK_F[i] * d.hiz * 6.2831853f; rk.hv[i] += (w0 * w0 * (rk.hedef[i] - x[i]) - 2 * RK_Z[i] * w0 * rk.hv[i]) * h; x[i] += rk.hv[i] * h; }
                    rk.darbeV += (-420 * rk.darbe - 22 * rk.darbeV) * h; rk.darbe += rk.darbeV * h;
                }
                rk.yuz = YuzIfade.Git(rk.yuz, hy, 1 - Mathf.Exp(-dt * 11 * Mathf.Max(1, d.hiz)));
            }
            for (int i = 0; i < Durus.N; i++) rk.ek[i] = donuk || ek == null ? 0 : ek[i];
            // nefes: göğüs ve omuz; öfkede hızlanır, dinginde yavaş
            rk.nefes += dt * Mathf.Lerp(1.7f, 4.2f, rk.yuz.cat); float nef = donuk ? 0 : Mathf.Sin(rk.nefes);
            float don = x[Durus.DON];

            // tüy topa uzanırken kolu ve raketi yetişecek kadar ortaya adım atar (kısa kollu maskot daha çok; ötekine çarpmayacak kadar)
            Vector3 adimL = d.yakin > 0 ? yaw.InverseTransformVector(RekabetYakin) * d.yakin : Vector3.zero;
            if (d.topa > 0 && TopBoy > 0 && kafa != null)
            {
                // el omuzun önünde, çenenin altında durur; raket oradan yukarı, topun altına uzanır. Omuzun yatayda ne kadar geride durması gerektiği buradan çıkar
                Vector3 omz = yaw.position + ri * d.topOmuz.x + up * d.topOmuz.y + fw * d.topOmuz.z, v = TopNokta(0, d.topAlt) + (TopDurak - TopYer) - omz; float sap = (kafa.position - kKol[5].position).magnitude, dy = v.y + .08f, yat = Mathf.Abs(v.x), geri = Mathf.Clamp(v.z + .4f, -.3f, 0);
                float git = Mathf.Clamp(yat - Mathf.Sqrt(Mathf.Max(.01f, sap * sap - dy * dy - (v.z - geri) * (v.z - geri))) - L * .66f - (modelAdi == "tuycuk" ? .2f : Mathf.Max(0, BasR() - .2f) * 1.6f), -.24f, Mathf.Max(0, Mathf.Abs(TopYer.x - yaw.position.x) - .42f)); adimL = yaw.InverseTransformVector(new Vector3(Mathf.Sign(v.x) * git, 0, geri));
            }

            // ---- ayaklar: boşta pozundaki yerden kurulu açıklık + duruşun kayması; dönüşte kök çevresinde ----
            for (int i = 0; i < 2; i++)
            {
                Transform ft = kBacak[i * 3 + 2]; Vector3 y0 = yaw.InverseTransformPoint(ft.position); rk.ayBoy[i] = y0.y;
                float hx = (i == 0 ? -.17f : .17f) * H + d.ayak[i * 3] * H, hz = d.ayak[i * 3 + 1] * H; var hedef = Quaternion.AngleAxis(d.v[Durus.DON], Vector3.up) * new Vector3(hx, 0, hz); hedef += adimL; float hd = d.ayak[i * 3 + 2] + d.v[Durus.DON];
                if (rk.ilk || donuk) { rk.yer[i] = hedef; rk.donus[i] = hd; rk.ayT[i] = -1; }
                else if (rk.ayT[i] < 0 && rk.ayT[1 - i] < 0 && ((hedef - rk.yer[i]).magnitude > .035f * H || Mathf.Abs(hd - rk.donus[i]) > 9)) { rk.ayT[i] = 0; rk.bas0[i] = rk.yer[i]; rk.basDon0[i] = rk.donus[i]; rk.vur[i] = false; }
                if (rk.ayT[i] >= 0)
                {
                    float sure = rk.vur[i] ? .34f : .26f / Mathf.Clamp(d.hiz, .8f, 1.8f); rk.ayT[i] += dt / sure; float u = Mathf.Clamp01(rk.ayT[i]), e = u * u * (3 - 2 * u);
                    rk.yer[i] = Vector3.Lerp(rk.bas0[i], hedef, e); rk.donus[i] = Mathf.LerpAngle(rk.basDon0[i], hd, e);
                    // adımda alçak yay; tepinmede yavaş kalkıp hızla iner
                    rk.yer[i].y = rk.vur[i] ? .26f * H * (u < .68f ? Mathf.Sin(u / .68f * Mathf.PI * .5f) : 1 - (u - .68f) / .32f * ((u - .68f) / .32f)) : .075f * H * Mathf.Sin(u * Mathf.PI);
                    if (rk.ayT[i] >= 1) { rk.ayT[i] = -1; rk.yer[i].y = 0; if (rk.vur[i]) { rk.darbeV += 1.9f; if (RekabetBasti != null) RekabetBasti(); } else rk.darbeV += .25f; rk.vur[i] = false; }
                }
            }
            // ağırlık havadaki ayağın karşısına geçer
            float tas = 0; for (int i = 0; i < 2; i++) if (rk.ayT[i] >= 0) tas += (i == 0 ? 1 : -1) * Mathf.Sin(Mathf.Clamp01(rk.ayT[i]) * Mathf.PI) * (rk.vur[i] ? .09f : .05f);

            // sıçrama: iki ayak ve kalça aynı balistik yayda
            if (donuk) { rk.zip = 0; rk.zipV = 0; } else if (rk.zip > 0) { rk.zipV -= 9.81f * dt; rk.zip += rk.zipV * dt; if (rk.zip <= 0) { rk.zip = 0; rk.zipV = 0; rk.darbeV += 1.25f; if (RekabetBasti != null) RekabetBasti(); } }
            float hava = Mathf.Clamp01(rk.zip / .05f);

            // ---- kalça ----
            Vector3 orta = (rk.yer[0] + rk.yer[1]) * .5f; orta.y = 0; var DON = Quaternion.AngleAxis(don, Vector3.up);
            Vector3 uf0 = kBacak[0].position, uf1 = kBacak[3].position; Vector3 kok = (uf0 + uf1) * .5f - kHip.position;   // kalça kemiğinden uyluk başları ortasına
            float kx = x[Durus.KX] + rk.ek[Durus.KX] + tas, ky = x[Durus.KY] + rk.ek[Durus.KY] - rk.darbe, kz = x[Durus.KZ] + rk.ek[Durus.KZ];
            float yuk = rk.ayBoy[0] + H * (.965f + ky) + nef * .003f * H;
            Vector3 ky0 = yaw.TransformPoint(orta + DON * new Vector3(kx * H, 0, kz * H)) + up * yuk;
            kHip.rotation = Quaternion.AngleAxis(don + x[Durus.LEG] + rk.ek[Durus.LEG], up) * Quaternion.AngleAxis(-kx * 55, fw) * kHip.rotation;   // yük binen kalça hafif yükselir
            kHip.position = ky0 - Quaternion.AngleAxis(don + x[Durus.LEG], up) * kok;
            Vector3 dri = DON2(up, don) * ri, dfw = DON2(up, don) * fw;
            // bacak yetmiyorsa kalça iner (ayak yerden kopmaz, diz kilitlenmez)
            float T = H * .985f; float in_ = 0;
            for (int i = 0; i < 2; i++)
            {
                Vector3 a = yaw.TransformPoint(rk.yer[i]) + up * rk.ayBoy[i], v = kBacak[i * 3].position - a; float dik = Vector3.Dot(v, up), yan2 = v.sqrMagnitude - dik * dik; if (yan2 >= T * T) continue;
                in_ = Mathf.Max(in_, dik - Mathf.Sqrt(T * T - yan2));
            }
            kHip.position -= up * in_; kHip.position += up * rk.zip;
            for (int i = 0; i < 2; i++)
            {
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; var fr = Quaternion.AngleAxis(rk.donus[i], up) * ft.rotation; rkAyR[i] = AyakDuz(i, ft, rk.donus[i], up, ri, fw);
                Vector3 a = yaw.TransformPoint(rk.yer[i]) + up * (rk.ayBoy[i] + rk.zip); float u = rk.ayT[i] >= 0 ? Mathf.Clamp01(rk.ayT[i]) : 0;
                float uc = rk.ayT[i] >= 0 ? (rk.vur[i] ? -14 : 22) * Mathf.Sin(u * Mathf.PI) : 0;   // adımda topuk önce kalkar
                Quaternion q = Quaternion.AngleAxis(rk.donus[i], up); Vector3 yonA = q * fw, yanA = q * ri; float dis = i == 0 ? -1 : 1;
                IK(th, kn, ft, a, yonA + yanA * .12f * dis + up * .15f); ft.rotation = Quaternion.AngleAxis(uc + 32 * hava, yanA) * rkAyR[i];   // havada parmak ucu aşağı
            }

            // ---- omurga: üç kemiğe yayılır ----
            float gx = x[Durus.GX] + rk.ek[Durus.GX] - nef * .8f, gy = x[Durus.GY] + rk.ek[Durus.GY], gz = x[Durus.GZ] + rk.ek[Durus.GZ] - kx * 40;
            int on_ = kOmurga.Count; for (int i = 0; i < on_; i++) { float p = 1f / on_; var b = kOmurga[i]; b.rotation = Quaternion.AngleAxis(gy * p, up) * Quaternion.AngleAxis(gx * p, dri) * Quaternion.AngleAxis(gz * p, dfw) * b.rotation; }
            // köprücük: omuz kaldırma
            float om = x[Durus.OMZ] + rk.ek[Durus.OMZ] + nef * 1.2f; if (kKol[0].parent != null && kKol[3].parent != null) { kKol[0].parent.rotation = Quaternion.AngleAxis(-om, dfw) * kKol[0].parent.rotation; kKol[3].parent.rotation = Quaternion.AngleAxis(om, dfw) * kKol[3].parent.rotation; }

            // ---- baş: rakibe bakış + duruşun açısı ----
            if (kHead != null && bakEksen != null)
            {
                bakW = Mathf.Clamp01(x[Durus.BAK]); if (rk.ilk || donuk) bakIlk = true; BakisUygula(bak, donuk ? 1 / 30f : dt, false);
                float bx = x[Durus.BX] + rk.ek[Durus.BX], by = x[Durus.BY] + rk.ek[Durus.BY], bz = x[Durus.BZ] + rk.ek[Durus.BZ]; Vector3 yf = bakEksen != null ? Vector3.ProjectOnPlane(bakEksen.forward, up).normalized : dfw, yr = Vector3.Cross(up, yf);
                var boyun = kHead.parent; if (boyun != null) boyun.rotation = Quaternion.AngleAxis(by * .35f, up) * Quaternion.AngleAxis(bx * .35f, yr) * Quaternion.AngleAxis(bz * .35f, yf) * boyun.rotation;
                kHead.rotation = Quaternion.AngleAxis(by * .65f, up) * Quaternion.AngleAxis(bx * .65f, yr) * Quaternion.AngleAxis(bz * .65f, yf) * kHead.rotation;
            }

            // ---- kollar: göğsün eksenlerinde ----
            Vector3 sR = kKol[3].position, sL = kKol[0].position, gri = (sR - sL).normalized, gfw = Vector3.Cross(gri, up).normalized, mid = (sR + sL) * .5f; Vector3 yuzN = YuzOrta(mid, L, up);
            for (int s = 0; s < 2; s++)
            {
                int e = s == 0 ? Durus.SX : Durus.RX, h = s == 0 ? Durus.SD : Durus.RD, o = s == 0 ? Durus.SO : Durus.RO, b = s == 0 ? Durus.SB : Durus.RB;
                Vector3 kay = Vector3.Lerp(Vector3.Lerp(s == 0 ? sL : sR, mid, Mathf.Clamp01(x[o])), yuzN, Mathf.Clamp01(x[b]));
                Vector3 hd = kay + (gri * (x[e] + rk.ek[e]) + up * (x[e + 1] + rk.ek[e + 1]) + gfw * (x[e + 2] + rk.ek[e + 2])) * L, ku = gri * x[h] + up * x[h + 1] + gfw * x[h + 2]; if (s == 1 && rk.topW > .01f && kafa != null) { float w = Mathf.SmoothStep(0, 1, rk.topW); hd = Vector3.Lerp(hd, TopEl(sR, L, (kafa.position - kKol[5].position).magnitude, TopNokta(1 - Mathf.Clamp01(rk.ek[Durus.RX + 2] * 10)), donuk ? -1 : dt), w); ku = Vector3.Lerp(ku.normalized, TOP_DIRSEK, w); }
                IK(kKol[s * 3], kKol[s * 3 + 1], kKol[s * 3 + 2], hd, ku);
            }
            rk.topAlt = donuk ? d.topAlt : Mathf.Lerp(rk.topAlt, d.topAlt, 1 - Mathf.Exp(-dt * 10)); rk.topW = donuk ? d.topa : Mathf.Lerp(rk.topW, TopBoy > 0 ? d.topa : 0, 1 - Mathf.Exp(-dt * 8)); Vector3 rkYon = gri * (x[Durus.RY] + rk.ek[Durus.RY]) + up * (x[Durus.RY + 1] + rk.ek[Durus.RY + 1]) + gfw * (x[Durus.RY + 2] + rk.ek[Durus.RY + 2]);
            if (rk.topW > .01f)
            {   // raketin başı topun kendi yanına, biraz alttan değer; yetişmezse ucu ona bakar
                Vector3 e = kKol[5].position, p = TopNokta(1 - Mathf.Clamp01(rk.ek[Durus.RX + 2] * 10)), yn = (p - TopYer).normalized; float sap = (kafa.position - e).magnitude, r = TopBoy * .27f + .085f;
                for (int i = 0; i < 5; i++) { p = e + (p - e).normalized * sap; Vector3 q = p - TopYer; if (q.magnitude < r) p = TopYer + (q.normalized + yn * .7f).normalized * r; }   // el yakınsa baş topun yanından geçer, içinden değil
                rkYon = Vector3.Slerp(rkYon.normalized, (p - e).normalized, Mathf.SmoothStep(0, 1, rk.topW));
            }
            RaketDik(kKol[5], rkYon);
            if (rk.topW > .01f) RaketCevir(donuk ? -1 : dt);
            RaketAlan(up); TopKac(d, donuk ? -1 : dt); GovdeKoru(1); GirmeKoru(); BilekAnatomi(); RaketKoru("", 1); RaketKac(up); RaketAlan(up); ParmakUygula(x[Durus.PAR], x[Durus.ISR], x[Durus.ORT]);
            if (shadow != null) { Vector3 y = kHip.position; y.y = transform.position.y + .003f; shadow.position = y + RekabetGolge; }
            RekabetYuz(dt, donuk); rk.ilk = false;
        }
        // Raket ucu görünür alanda kalır: yerin 3 cm üstü, üst şeridin altı, ekranın yan kenarları. Taşan uç sınıra çekilir, boy
        // korunduğu için fark derinliğe (arkaya) yatar. Alan verilmemişse yalnız zemin.
        Vector3 alanK; float alanUst, alanYan;
        public void RekabetAlan(Vector3 kamera, float ust, float yan) { alanK = kamera; alanUst = ust; alanYan = yan; }
        void RaketAlan(Vector3 up)
        {
            if (kafa == null) return; Transform h = kKol[5]; Vector3 e = h.position, v = (kafa.position - e) * 1.27f, u = v; float L = v.magnitude; if (L < 1e-4f) return; bool oldu = false;
            for (int i = 0; i < 8; i++)
            {
                Vector3 t = e + u, t0 = t; float z = alanK.z - t.z; t.y = Mathf.Max(t.y, yaw.position.y + .03f);
                if (alanYan > 0) { t.y = Mathf.Min(t.y, alanK.y + z * alanUst - .05f); float x = z * alanYan - .1f; t.x = Mathf.Clamp(t.x, alanK.x - x, alanK.x + x); }
                if ((t - t0).sqrMagnitude < 1e-6f) break; oldu = true; u = t - e; float eksik = L * L - u.sqrMagnitude; if (eksik > 0) u.z -= Mathf.Sqrt(eksik) * .5f; u = u.normalized * L;
            }
            if (oldu) h.rotation = Quaternion.FromToRotation(v, u) * h.rotation;
        }
        // Raket ötekinin başına ve gövdesine değmez: değecekse en az açıyla yukarı kalkar (aralık 1,5 m, uzanan raket yetişiyor).
        public PlayerView RekabetOteki;
        static float Uzak(Vector3 a, Vector3 b, Vector3 p) { Vector3 d = b - a; return (a + d * Mathf.Clamp01(Vector3.Dot(p - a, d) / Mathf.Max(d.sqrMagnitude, 1e-6f)) - p).magnitude; }
        float RaketAcik(Vector3 e, Vector3 uc)
        {
            var o = RekabetOteki; float m = Uzak(e, uc, (solak ? Ters(o.RekabetBas) : o.RekabetBas) + Vector3.up * .16f) - .25f; Vector3 a = o.kHip.position, b = (o.kKol[0].position + o.kKol[3].position) * .5f; if (solak) { a = Ters(a); b = Ters(b); }
            for (int i = 0; i <= 3; i++) m = Mathf.Min(m, Uzak(e, uc, Vector3.Lerp(a, b, i / 3f)) - .2f); return m;
        }
        void RaketKac(Vector3 up)
        {
            if (kafa == null || RekabetOteki == null || RekabetOteki.kKol == null || RekabetOteki.kHip == null || RekabetOteki.kKol[0] == null || RekabetOteki.kKol[3] == null) return;
            Transform h = kKol[5]; Vector3 e = h.position, v = (kafa.position - e) * 1.27f; if (RaketAcik(e, e + v) >= 0) return;
            Vector3 ax = Vector3.Cross(v, up); if (ax.sqrMagnitude < 1e-6f) return; ax.Normalize(); float lo = 0, hi = 0;
            for (hi = 8; hi <= 120; hi += 8) if (RaketAcik(e, e + Quaternion.AngleAxis(hi, ax) * v) >= 0) break; if (hi > 120) return; lo = hi - 8;
            for (int i = 0; i < 5; i++) { float m = (lo + hi) * .5f; if (RaketAcik(e, e + Quaternion.AngleAxis(m, ax) * v) >= 0) hi = m; else lo = m; }
            h.rotation = Quaternion.AngleAxis(hi, ax) * h.rotation;
        }
        // Ortadaki tüy top (2026-12-23, Game/AfisTop): raketin başı ekranda onun önünde durmasın. Kameradan bakınca biniyorsa raket, başının
        // durduğu yana doğru en az açıyla yatar (yumuşak, en çok 40°); bilek sınırı sonra yine uygulanır. Çapraz rakette başlar topun iki yanına ayrılır.
        public Vector3 TopYer, TopDurak, TopEksen; public float TopBoy;   // boy 0: top yok
        static readonly float[] TOP_Y = { -.42f, -.2f, .1f, .4f }, TOP_R = { .14f, .15f, .25f, .37f };   // eksen boyunca yer ve yarıçap (boy birimi)
        float TopAcik(Vector3 e, Vector3 bas)
        {   // raket sapı ve başı ile topun görünen aralığı (m, topun derinliğinde)
            float m = 9; for (int i = 0; i < 4; i++)
            {
                Vector3 y = TopYer + TopEksen * (TOP_Y[i] * TopBoy) - alanK; float D = y.magnitude; y /= D;
                Vector3 a = e - alanK, b = bas - alanK; a = a * (D / Mathf.Max(.1f, Vector3.Dot(a, y))) - y * D; b = b * (D / Mathf.Max(.1f, Vector3.Dot(b, y))) - y * D;
                float rr = TOP_R[i] * TopBoy; m = Mathf.Min(m, Mathf.Min(b.magnitude - .15f, Uzak(a, b, Vector3.zero) - .03f) - rr);
            }
            return m;
        }
        // Raket başının topa değeceği yer: figürün kendi yanı, biraz alttan ve kameraya yakın (topun arkasında kaybolmasın). ara: 0 değer, 1 bir karış uzakta.
        Vector3 TopNokta(float ara) { return TopNokta(ara, rk != null ? rk.topAlt : -.8f); }
        Vector3 TopNokta(float ara, float alt) { return TopYer + new Vector3(yaw.position.x < TopYer.x ? -.75f : .75f, alt, .3f).normalized * (TopBoy * .27f + .092f + .12f * ara); }
        // Raketin yönü aynı kalır, el sapın çevresinde (ön kolun dönüşüyle) bileğin rahat olduğu açıya döner; yoksa bilek sınırı raketi toptan uzağa iter.
        void RaketCevir(float dt)
        {
            if (!parmakKuruldu) ParmakKur(); if (kParmak == null || kParmak[4] == null || kParmak[5] == null || kParmak[6] == null || kParmak[7] == null) return;
            Transform h = kKol[5]; Vector3 e = h.position, ax = (kafa.position - e).normalized, dh = (kParmak[6].position - e).normalized, k = Vector3.ProjectOnPlane(kParmak[4].position - kParmak[5].position, dh).normalized;
            Vector3 n = Vector3.Cross(dh, k); if (Vector3.Dot(Vector3.ProjectOnPlane(kParmak[7].position - kParmak[6].position, dh), n) < 0) n = -n; Vector3 df = (e - kKol[4].position).normalized; float en = 1e9f, sec = 0;
            for (int q = -100; q <= 100; q += 5)
            {
                Vector3 f = Quaternion.AngleAxis(-q, ax) * df; float z = Vector3.Dot(f, dh), fl = Mathf.Atan2(-Vector3.Dot(f, n), z) * Mathf.Rad2Deg, rd = Mathf.Atan2(-Vector3.Dot(f, k), z) * Mathf.Rad2Deg;
                float c = Mathf.Abs(fl - Mathf.Clamp(fl, -BILEK_GERI, BILEK_BUK)) + Mathf.Abs(rd - Mathf.Clamp(rd, -BILEK_ULN, BILEK_RAD)) + .12f * Mathf.Abs(q) + .1f * Mathf.Abs(q - rk.cevir); if (c < en) { en = c; sec = q; }
            }
            rk.cevir = dt < 0 ? sec : Mathf.Lerp(rk.cevir, sec, 1 - Mathf.Exp(-dt * 12)); h.rotation = Quaternion.AngleAxis(rk.cevir * Mathf.SmoothStep(0, 1, rk.topW), ax) * h.rotation;
        }
        // O noktaya raketi götüren el: omuz, el ve raket başı üçgeni. El yüzün önünde ve altta, dirsek aşağıda. Kol, bilek zorlanmadan
        // (ön kolla raket arası en çok ~55°) ne kadar açılabiliyorsa o kadar açılır; yakındaysa dirsek bükülür.
        static readonly Vector3 TOP_DIRSEK = Vector3.down;
        Vector3 TopEl(Vector3 omuz, float L, float sap, Vector3 p, float dt)
        {
            Vector3 D = p - omuz, on = new Vector3(yaw.position.x < TopYer.x ? 1 : -1, -.2f, .25f); float m = D.magnitude; if (m < 1e-3f) return omuz + on * L * .5f; D /= m; Vector3 n = Vector3.ProjectOnPlane(on, D).normalized; float en = 1e9f, sec = .9f, R = BasR(); if (R <= 0) R = .2f;
            for (float u = .92f; u > .4f; u -= .04f)
            {
                Vector3 h = El(omuz, D, n, m, L * u, sap), k = h - omuz; float b = k.magnitude; if (b < 1e-3f) continue; Vector3 dk = Vector3.ProjectOnPlane(TOP_DIRSEK, k).normalized, dir = omuz + k * .5f + dk * Mathf.Sqrt(Mathf.Max(0, L * L * .25f - b * b * .25f));
                float c = Mathf.Max(0, Vector3.Angle(h - dir, p - h) - 55) + (.92f - u) * 45 + 500 * Mathf.Max(0, R + .15f - (h - RekabetBas).magnitude); if (c < en) { en = c; sec = u; }
            }
            rk.topKol = dt < 0 || rk.topKol <= 0 ? sec : Mathf.Lerp(rk.topKol, sec, 1 - Mathf.Exp(-dt * 10)); return El(omuz, D, n, m, L * rk.topKol, sap);
        }
        static Vector3 El(Vector3 omuz, Vector3 D, Vector3 n, float m, float a, float sap)
        {
            if (m >= a + sap) return omuz + D * a; a = Mathf.Max(a, Mathf.Abs(m - sap)); float c = (a * a + m * m - sap * sap) / (2 * m); return omuz + D * c + n * Mathf.Sqrt(Mathf.Max(0, a * a - c * c));
        }
        void TopKac(Durus d, float dt)
        {
            if (rk == null || kafa == null) return; Transform h = kKol[5]; Vector3 e = h.position, v = kafa.position - e, ax = (e - alanK).normalized; float ist = 0;
            if (TopBoy > 0 && !d.serbest && v.y > 0 && TopAcik(e, e + v) < 0)
            {
                Vector3 c = TopYer - alanK, b = e + v - alanK; float yan = Mathf.Abs(rk.topAci) > 2 ? Mathf.Sign(rk.topAci) : Vector3.Dot(Vector3.Cross(c, b), Vector3.up) >= 0 ? -1 : 1;   // başladığı yanda kalır, iki yan arasında gidip gelmez
                float ac = 40;
                for (float q = 4; q <= 40; q += 4) if (TopAcik(e, e + Quaternion.AngleAxis(q * yan, ax) * v) >= 0) { ac = q; break; }
                float lo = ac - 4, hi = ac; for (int i = 0; i < 3; i++) { float m = (lo + hi) * .5f; if (TopAcik(e, e + Quaternion.AngleAxis(m * yan, ax) * v) >= 0) hi = m; else lo = m; }
                ist = hi * yan;
            }
            rk.topAci = dt < 0 || rk.ilk ? ist : Mathf.Lerp(rk.topAci, ist, 1 - Mathf.Exp(-dt * 7)); if (Mathf.Abs(rk.topAci) > .05f) h.rotation = Quaternion.AngleAxis(rk.topAci, ax) * h.rotation;
        }
        static Quaternion DON2(Vector3 up, float d) { return Quaternion.AngleAxis(d, up); }
        readonly Quaternion[] rkAyR = new Quaternion[2];
        // Boşta pozunda ayaklar dışa ve parmak ucuna dönük olabilir: burun yönü istenen açıya, taban yere paralel.
        Quaternion AyakDuz(int i, Transform ft, float aci, Vector3 up, Vector3 ri, Vector3 fw)
        {
            Vector3 burun = ft.rotation * ayakBurun[i], yat = Vector3.ProjectOnPlane(burun, up); if (yat.sqrMagnitude < 1e-6f) return ft.rotation;
            Vector3 ist = Quaternion.AngleAxis(aci, up) * fw; return Quaternion.FromToRotation(burun.normalized, ist) * ft.rotation;
        }
        // Yüzün önü (el hedefi): baş çerçevesi varsa ağız-göz arası, yoksa baş kemiğinden.
        Vector3 YuzOrta(Vector3 mid, float L, Vector3 up)
        {
            float r = BasR(); if (r > 0 && mimik.kok != null) return mimik.kok.TransformPoint(0, -.6f, 1.02f);
            return kHead != null ? kHead.position + up * L * .15f + (bakEksen != null ? bakEksen.forward : yaw.forward) * L * .45f : mid + up * L * .5f;
        }

        // ---- sol elin parmakları: her eklemin bükümü ölçülür, istenene getirilir (0 düz – 1 yumruk). Sağ el raketi tutar, dokunulmaz ----
        Transform[] rkPar;
        void ParmakUygula(float diger, float isaret, float ortap)
        {
            var h = kKol[2]; if (h == null || kParmak == null || kParmak[1] == null || kParmak[2] == null || kParmak[3] == null) return;
            if (rkPar == null) { rkPar = new Transform[12]; string[] ad = { "index", "middle", "ring", "pinky" }; for (int f = 0; f < 4; f++) for (int j = 0; j < 3; j++) { string n = ad[f] + "_0" + (j + 1); rkPar[f * 3 + j] = Cocuk(h, m => m.StartsWith(n)); } }
            Vector3 W = h.position, dh = (kParmak[2].position - W).normalized, k = Vector3.ProjectOnPlane(kParmak[0].position - kParmak[1].position, dh).normalized, n0 = Vector3.Cross(dh, k); if (Vector3.Dot(kParmak[3].position - kParmak[2].position, n0) < 0) n0 = -n0;
            Vector3 ax = Vector3.Cross(dh, n0);   // dh'yi avuca götüren dönüş ekseni
            for (int f = 0; f < 4; f++)
            {
                float c = Mathf.Clamp01(f == 0 ? isaret : f == 1 ? ortap : diger); Vector3 onceki = dh;
                for (int j = 0; j < 3; j++)
                {
                    var p = rkPar[f * 3 + j]; if (p == null) break; var q = j < 2 ? rkPar[f * 3 + j + 1] : null;
                    float ist = Mathf.Lerp(j == 0 ? 4 : 6, j == 0 ? 72 : j == 1 ? 88 : 62, c);
                    if (q == null) { p.rotation = Quaternion.AngleAxis(ist - 14, ax) * p.rotation; break; }
                    Vector3 y = Vector3.ProjectOnPlane(q.position - p.position, ax).normalized; float var_ = Vector3.SignedAngle(onceki, y, ax); p.rotation = Quaternion.AngleAxis(ist - var_, ax) * p.rotation;
                    onceki = Vector3.ProjectOnPlane(q.position - p.position, ax).normalized;
                }
            }
        }

        // ---- yüz: ifade + göz kırpma ----
        void RekabetYuz(float dt, bool donuk)
        {
            var f = rk.yuz; float kirp = 0; rk.kirpSay -= dt;
            if (!donuk && rk.kirpT < 0 && rk.kirpSay <= 0) { rk.kirpT = 0; rk.kirpSay = 1.8f + Random.value * 3.2f; }
            if (rk.kirpT >= 0) { rk.kirpT += dt; kirp = KirpEgri(rk.kirpT); if (rk.kirpT >= KIRP_KAPA + KIRP_TUT + KIRP_AC) rk.kirpT = -1; }
            rk.gozT = f.kirpSag > .4f && !donuk ? rk.gozT + dt : 0; f.kirpSag = Zarf(rk.gozT, .12f, .22f, .42f, .6f);   // göz kırpma jesti: tek göz, bir kez
            rkKirp = kirp; f.kirp = Mathf.Max(f.kirp, kirp); YuzUygula(f);
        }
        // İki taraf aynı maskotsa rakibin gövdesi takım rengine çalan koyu tona döner, yan yana ayırt edilsin (yalnız bu sahne).
        public void MaskotAyir(Color forma)
        {
            string ad = modelAdi ?? ""; if (!(ad == "kedi" || ad == "tavsan" || ad == "panda" || ad == "robot" || ad.StartsWith("hamambocegi"))) return;
            foreach (var r in model.GetComponentsInChildren<Renderer>(true)) if (Etiket(r.gameObject.name) == "govde") { var m = new Material(r.sharedMaterial); r.sharedMaterial = m; m.color = m.color * Color.Lerp(Color.white, forma * .5f, .6f); }
            var km = mimik != null && mimik.yuz != null ? mimik.yuz.kapakMat : null; if (km != null) km.color = km.color * Color.Lerp(Color.white, forma * .5f, .6f);   // göz kapağı da koyu: kırparken parlak kapak görünüyordu
        }
        // Maskot kaşı (yalnız bu sahnede, ilk karede kurulur): çatık = iç uç aşağı, alay = tek kaş yukarı, korku = iç uç yukarı.
        Transform[] rkKas; bool rkKasBak;
        bool MaskotKas(YuzIfade f)
        {
            if (!rkKasBak)
            {
                rkKasBak = true; string ad = modelAdi ?? "";
                if (mimik.kok != null && (ad == "kedi" || ad == "tavsan" || ad == "panda" || ad.StartsWith("hamambocegi")))
                {
                    rkKas = new Transform[2]; var yk = new GameObject("rk_yuz").transform; yk.SetParent(mimik.kok.parent, false); yk.localPosition = mimik.kok.localPosition; yk.localRotation = mimik.kok.localRotation; yk.localScale = mimik.kok.localScale;   // mimik kökü dil yokken kapalı
                    var mt = Kit.Lit(new Color(.13f, .09f, .1f), .1f);
                    for (int i = 0; i < 2; i++) { rkKas[i] = Kit.Prim(PrimitiveType.Sphere, "rk_kas", yk, mimik.kasYer, new Vector3(.56f, .19f, .24f), mt).transform; var r = rkKas[i].GetComponent<Renderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
                }
            }
            if (rkKas == null) return false; bool hb = mimik.elR.x <= 0; string ad0 = modelAdi;
            for (int i = 0; i < 2; i++)
            {
                int sx = i == 0 ? -1 : 1; float kalk = i == 0 ? f.kasSol : f.kasSag, y = mimik.kasYer.y + (hb ? -.27f : -.2f) + (hb ? .2f : .1f) * kalk - .1f * f.cat, z = mimik.kasYer.z + (hb ? .34f : 0);
                float egik = 0, don = 14; if (!hb) { float xx = mimik.kasYer.x / mimik.elR.x, yy = (y - mimik.elMerkez.y) / mimik.elR.y; z = mimik.elR.z * Mathf.Sqrt(Mathf.Max(.05f, 1 - xx * xx - yy * yy)) - (ad0 == "panda" ? .06f : -.01f); egik = -Mathf.Atan2(yy / mimik.elR.y, Mathf.Sqrt(Mathf.Max(.05f, 1 - xx * xx - yy * yy)) / mimik.elR.z) * Mathf.Rad2Deg; don = 24; }   // 2026-12-23: kaş küreye yatar; baş yukarı bakınca başın dışında asılı duruyordu
                rkKas[i].localPosition = new Vector3(sx * mimik.kasYer.x * .95f, y, z); rkKas[i].localRotation = Quaternion.Euler(egik, sx * don, sx * ((hb ? 15 : 8) + 22 * f.cat - 30 * f.uzgun + 8 * kalk));
            }
            return true;
        }
        float rkKirp;   // yalnız kırpma (ifadenin kapalı gözü hariç)
        static readonly float[] rkKanal = new float[21];   // Aksesuar.KANAL sırası
        void YuzUygula(YuzIfade f)
        {
            if (mimik == null) return; f = YuzTers(f);
            // İnsan (Sprint) yüzü şekil anahtarlı: kaş, göz, ağız ve bakış ifadeyle oynar (#333). Şekil anahtarı olmayan insan yüzünde
            // yalnız kırpma ve dil. Maskotta göz ayrı bir küre: kapak yarım inebilir ve kaş takılabilir, öfke ve alay oradan okunur.
            if (Aksesuar.SekilVar(mimik.yuz))
            {
                var k = rkKanal; k[0] = Mathf.Max(rkKirp, f.kirp); k[1] = Mathf.Max(rkKirp, Mathf.Max(f.kirp, f.kirpSag)); k[2] = f.kisik; k[3] = f.iri; k[4] = Mathf.Max(0, -f.bakYan); k[5] = Mathf.Max(0, f.bakYan); k[6] = Mathf.Max(0, f.bakDik); k[7] = Mathf.Max(0, -f.bakDik);
                k[8] = f.kasSol; k[9] = f.kasSag; k[10] = f.cat; k[11] = f.uzgun; k[12] = f.gulus; k[13] = f.siritSol; k[14] = f.siritSag; k[15] = f.buk; k[16] = f.ac; k[17] = f.bagir; k[18] = f.sas; k[19] = f.dis; k[20] = f.yanak;
                Aksesuar.Ifadeler(mimik.yuz, k); if (f.dil > .02f) { mimKare = Time.frameCount; if (!mimik.kok.gameObject.activeSelf) mimik.kok.gameObject.SetActive(true); Aksesuar.MimikAyar(mimik, f.dil, 0, 0, 0, 0, 0); } return;
            }
            bool kas = MaskotKas(f); if (mimik.yuz != null) Aksesuar.YuzAyar(mimik.yuz, kas ? Mathf.Max(rkKirp, .12f + .26f * Mathf.Max(f.kisik, f.cat) - .3f * f.iri) : rkKirp, 0, 0);
            if (f.dil > .02f && mimik.kok != null) { mimKare = Time.frameCount; if (!mimik.kok.gameObject.activeSelf) mimik.kok.gameObject.SetActive(true); Aksesuar.MimikAyar(mimik, f.dil, 0, 1, 0, 0, 0); }
        }
    }
}
