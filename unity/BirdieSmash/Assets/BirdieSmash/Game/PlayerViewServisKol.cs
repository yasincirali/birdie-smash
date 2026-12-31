// Servis kolu (2026-12-31, yasin'in servis yönergesi §3, §5–7, §10–11): raket kolu serviste klipten değil raketten geriye kurulur.
//  1) Temas anı kapalı çözüm: tel merkezi mantarın gerisinde, tel yüzü topun görünen çıkış yönüne (ServisPlan.GorHiz) dik, sap o düzlemin
//     içinde. El bu raketten ve tutuştan bulunur, kol iki kemik IK ile ele gider. Yüz hatası aranmaz, sıfır kurulur.
//  2) Salınım temas pozundan geriye sarılır, hız temasta doruktadır: backhand'de raket el çevresinde (baş parmak itişi), uzun serviste bütün kol
//     anahtar pozlardan geçer (SV_*), temas anahtarı 1'den gelir. Kısa ile flick aynı hazırlık ve geri çekiştir, fark yalnız son SK_ILERI sn'nin hızında.
//  3) Tutuş (Tutus): sap avuçta çapraz oturur, parmaklar sapın çevresine sarılır; backhand'de baş parmak sapın arka yüzünde, forehand'de V.
//     Raket ve parmak ölçüleri modelden bir kez okunur (TutusKur), kare başına ayırma yok.
// Sayılar ayar değeridir. Kaynağı olanlar: raket kafası temasta kısa 6,2 ± 0,6, flick 13,7 ± 1,2 m/sn, dirsek 140° / 149° (Chulalongkorn 2019, 14
// oyuncu); yüksek serviste dirsek 148° (Hussain, 6 oyuncu, 60 Hz: zayıf). Yüksek serviste raket hızı için kaynak yok.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        // ---- Tutuş ----
        sealed class Tutus
        {
            public float saft, yuvar, yer, avuc, uzun; public bool bas; public int yuz;   // sapın elin uzunluğuyla açısı (°), raketin sap çevresinde dönüşü (°), avuçtaki yeri (el boyu oranı), avuç yüksekliği (el boyu oranı), tutulan yerin sap ortasından uzaklığı (m); baş parmak sapın arkasında mı; topa bakan yüz (+ avuç, − el sırtı)
            public Vector3 pp; public Quaternion pr; public Vector3 kafa;   // çözülen: raketin eldeki yeri; kafa merkezinin elin yerelindeki yeri
            public readonly Quaternion[] parmak = new Quaternion[15];
        }
        Tutus tutBh, tutFh; bool tutKuruldu, tutVar; Transform[] tutKemik; Quaternion[] tutTaban, tutSon; Pose tutPTaban, tutPSon; bool tutAcik; Vector3 tutN, tutS, tutKafaY; Quaternion elNotr;
        static readonly string[] PARMAKLAR = { "thumb", "index", "middle", "ring", "pinky" };
        void TutusKur()
        {
            tutKuruldu = true; tutVar = false; if (kKol == null) ZincirKur(); if (!parmakKuruldu) ParmakKur(); Transform H = kKol[5], pv = kafa != null ? kafa.parent : null; if (H == null || pv == null || pv.parent != H) return;
            tutKemik = new Transform[15]; for (int i = 0; i < 5; i++) for (int j = 0; j < 3; j++) { string ad = PARMAKLAR[i] + "_0" + (j + 1); if ((tutKemik[i * 3 + j] = Cocuk(H, m => m.StartsWith(ad))) == null) return; }
            tutTaban = new Quaternion[15]; tutSon = new Quaternion[15]; YuzNormal(); tutKafaY = kafa.localPosition; tutS = kafa.localPosition.normalized; tutN = Vector3.ProjectOnPlane(kafa.localRotation * yuzYerel, tutS).normalized; elNotr = H.localRotation;
            tutBh = new Tutus { saft = SK_BSAP, yuvar = SK_BYUV, yer = .8f, avuc = .25f, uzun = SK_UZB, bas = true, yuz = -1 };
            tutFh = new Tutus { saft = SK_FSAP, yuvar = SK_FYUV, yer = .8f, avuc = .25f, uzun = SK_UZF, yuz = 1 };
            var eski = new Quaternion[15]; for (int i = 0; i < 15; i++) eski[i] = tutKemik[i].localRotation; TutusCoz(tutBh); for (int i = 0; i < 15; i++) tutKemik[i].localRotation = eski[i]; TutusCoz(tutFh); for (int i = 0; i < 15; i++) tutKemik[i].localRotation = eski[i]; tutVar = true;
        }
        // Elin çerçevesi (yerel): d bilek → orta parmak kökü, k serçe → işaret kökü, n avuç yönü. Sap avuçta çapraz, parmaklar çevresine teğet kapanır.
        void TutusCoz(Tutus t)
        {
            Transform H = kKol[5]; float olc = H.lossyScale.x; var ters = Quaternion.Inverse(H.rotation); Vector3 W = H.position; Vector3 Y(Vector3 v) { return ters * (v - W) / olc; }
            Vector3 mcp = Y(tutKemik[6].position), d = mcp.normalized, k = Vector3.ProjectOnPlane(Y(tutKemik[3].position) - Y(tutKemik[12].position), d).normalized, n = Vector3.Cross(d, k); if (Vector3.Dot(Y(tutKemik[8].position) - mcp, n) < 0) n = -n;
            float boy = mcp.magnitude, a = t.saft * Mathf.Deg2Rad; Vector3 A = d * Mathf.Cos(a) + k * Mathf.Sin(a), F = Quaternion.AngleAxis(t.yuvar, A) * n, P = d * (boy * t.yer) + n * (boy * t.avuc);
            t.pr = Quaternion.LookRotation(F, A) * Quaternion.Inverse(Quaternion.LookRotation(tutN, tutS)); t.pp = P + A * t.uzun; t.kafa = t.pp + t.pr * tutKafaY;
            float r = .0113f, rp = .0085f; Vector3 q = Vector3.ProjectOnPlane(d, A).normalized;   // sap yarıçapı (KitBash ölçüsü × olc = 2 cm), parmağın yarı kalınlığı; q: sapa dik, parmak ucuna doğru
            for (int f = 1; f < 5; f++)
            {   // dört parmak: her boğum sapa teğet
                float yay = f == 1 && !t.bas ? .25f : f == 1 ? .12f : 0; Vector3 duz = (d + k * yay).normalized;
                for (int j = 0; j < 3; j++)
                {
                    Transform b = tutKemik[f * 3 + j]; Vector3 o = Y(b.position), sonra = j < 2 ? Y(tutKemik[f * 3 + j + 1].position) : o + (o - Y(tutKemik[f * 3 + 1].position)), yon = (sonra - o).normalized;
                    // parmağın düzlemi (duz, n): sapın bu düzlemi kestiği yer
                    Vector3 yan = Vector3.Cross(duz, n).normalized; float s = Vector3.Dot(o - P, yan) / Mathf.Max(.2f, Mathf.Abs(Vector3.Dot(A, yan))) * Mathf.Sign(Vector3.Dot(A, yan)); Vector3 c = P + A * s - o; float cx = Vector3.Dot(c, duz), cy = Vector3.Dot(c, n), m = Mathf.Sqrt(cx * cx + cy * cy), R = r + rp;
                    float ac = Mathf.Atan2(cy, cx) - (m > R ? Mathf.Asin(R / m) : Mathf.PI / 2); if (j == 0) ac = Mathf.Clamp(ac, 0, 1.6f);
                    Vector3 hedef = duz * Mathf.Cos(ac) + n * Mathf.Sin(ac); b.rotation = H.rotation * (Quaternion.FromToRotation(yon, hedef) * (ters * b.rotation));
                }
            }
            // baş parmak: backhand'de sap boyunca arka yüzde, forehand'de öbür parmakların karşısından çapraz
            {
                Transform b1 = tutKemik[0], b2 = tutKemik[1], b3 = tutKemik[2]; Vector3 kok = Y(b1.position); float s0 = Vector3.Dot(kok - P, A), l2 = (Y(b3.position) - Y(b2.position)).magnitude, R = r + rp * 1.15f;
                Vector3 yan = (t.bas ? n * .95f - q * .3f : n * .35f - q * .95f).normalized, uc = P + A * (s0 + (t.bas ? .082f : .066f)) + yan * R, bas2 = P + A * (s0 + (t.bas ? .028f : .02f)) + (yan * .6f - q * .8f).normalized * (R * 1.35f);
                Don(b1, Y(b2.position), bas2); Vector3 b2p = Y(b2.position), v = uc - b2p; Vector3 orta = b2p + v.normalized * Mathf.Min(l2, v.magnitude * .55f) + yan * .006f; Don(b2, Y(b3.position), orta); Vector3 b3p = Y(b3.position); Don(b3, b3p + (b3p - Y(b2.position)), b3p + (t.bas ? A : (A * .75f + (n * .9f + q * .3f) * .65f)) * .02f);
                void Don(Transform b, Vector3 simdi, Vector3 hedef) { Vector3 o = Y(b.position); b.rotation = H.rotation * (Quaternion.FromToRotation(simdi - o, hedef - o) * (ters * b.rotation)); }
            }
            for (int i = 0; i < 15; i++) t.parmak[i] = tutKemik[i].localRotation;
        }
        // w: klipteki elden tutuşa geçiş; fh: backhand → forehand; bas: kavrama (0 gevşek, 1 sıkı): gevşekken parmaklar birkaç derece açılır.
        void TutusUygula(float w, float fh, float bas)
        {
            Transform pv = kafa.parent; if (!tutAcik) { tutAcik = true; tutPSon = new Pose(new Vector3(float.NaN, 0, 0), Quaternion.identity); }
            if (pv.localPosition != tutPSon.position || pv.localRotation != tutPSon.rotation) tutPTaban = new Pose(pv.localPosition, pv.localRotation);   // klip bu kemiği yazmadıysa kendi yazdığımızdan sürmeyelim
            pv.localPosition = Vector3.Lerp(tutPTaban.position, Vector3.Lerp(tutBh.pp, tutFh.pp, fh), w); pv.localRotation = Quaternion.Slerp(tutPTaban.rotation, Quaternion.Slerp(tutBh.pr, tutFh.pr, fh), w); tutPSon = new Pose(pv.localPosition, pv.localRotation);
            float g = (1 - bas) * .1f;
            for (int i = 0; i < 15; i++) { var b = tutKemik[i]; if (b.localRotation != tutSon[i]) tutTaban[i] = b.localRotation; b.localRotation = tutSon[i] = Quaternion.Slerp(tutTaban[i], fh <= 0 ? tutBh.parmak[i] : fh >= 1 ? tutFh.parmak[i] : Quaternion.Slerp(tutBh.parmak[i], tutFh.parmak[i], fh), w * (1 - g)); }
        }

        // ---- Kol ----
        // SK_ILERI*: ileri salınımın süresi (sn), SK_US*: hızlanmanın üssü (temastaki hız = üs × yol / süre), SK_GERI: backhand'de raketin geri çekilişi (°)
        float skW, skAn = -1, skFh; Vector3 skN, skYerT, skYerN; bool skTemas, skKisa; public float TaniServisKol;
        const float SK_BTETA = 39.222f, SK_FTETA = 32.005f, SK_BEKLE = 9, SK_GERI = 17.5f, SK_ILERIB = .13f, SK_USK = 2.94f, SK_USF = 6.74f, SK_ELG = .041f;
        const float SK_ILERIF = .218f, SK_USY = 1.621f, SK_FBEK = 1.757f, SK_KFTETA = 27.884f, SK_KFYAV = .061f, SK_KFHIZ = 3.009f;   // SK_KF*: kapalı forehand kısa: sapın açısı, yavaşlamanın süresi (sn), temastaki hız (anahtar/sn)
        const float SK_UZB = -.034f, SK_UZF = .03f, SK_BSAP = 81.261f, SK_BYUV = -46.237f, SK_FSAP = 74, SK_FYUV = 26.351f;   // tutuş (B backhand, F forehand): tutulan yerin sap ortasından uzaklığı (m, − kafaya yakın), sapın elle açısı ve sap çevresinde dönüş (°)
        const float SK_BKX = .144f, SK_BKY = 1.127f, SK_BKZ = -.682f, SK_FKX = -.558f, SK_FKY = -.201f, SK_FKZ = -.796f, SK_KFKX = -.879f, SK_KFKY = -.349f, SK_KFKZ = .138f; float SdVur { get { return skKisa ? SD_KFVUR : SD_VUR; } }
        const float SK_GIR = .16f, SK_CIK = .24f, SK_DON = .15f, SK_TUT = .24f;   // SK_TUT: beklerken kısa servis tutuşunda duran elin uzun serviste sapın ucuna kayması (sn)

        // Topun görünen çıkış yönü (dünya): planlıysa gerçek hız, beklerken kutunun ortası.
        static Vector3 Dik(Vector3 yatay, float a) { return yatay * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a); }
        Vector3 ServisCikis(Athlete o, Match M, bool tam = false)
        {
            var p = o.svAnim != null ? o.svAnim.plan : null; if (p == null) return ServisYonu(o, M); float x, y, z; p.GorHiz(out x, out y, out z); Vector3 v = (KW(x, y, z) - KW(0, 0, 0)).normalized;
            float g = Mathf.SmoothStep(0, 1, o.svAnim.t / Mathf.Min(SK_DON, o.svAnim.d * .5f)); Vector3 h = ServisYonu(o, M);
            if (tam) return v;
            if (ElSirti(o.svClip))
            {   // kısa ile kısa uzun aynı hazırlıkla başlar: yüz kısa servisin dikliğinde bekler, topun gerçek dikliğine son hızlanmada döner
                float a = Match.SERVIS["kisa"].aci, son = Mathf.SmoothStep(0, 1, 1 - (o.svAnim.d - o.svAnim.t) / SK_ILERIB); Vector3 d = Vector3.ProjectOnPlane(v, Vector3.up).normalized; h = Dik(Vector3.ProjectOnPlane(h, Vector3.up).normalized, a); v = son >= 1 ? v : Vector3.Slerp(Dik(d, a), v, son);
            }
            return g >= 1 ? v : Vector3.Slerp(h, v, g);
        }
        // Raketin pozundan (tel merkezi c, sap l, topa bakan yön n) elin dünya yeri ve dönüşü.
        void ElBul(Tutus t, Vector3 c, Vector3 l, Vector3 n, out Vector3 el, out Quaternion q)
        {
            var pv = Quaternion.LookRotation(n * t.yuz, l) * Quaternion.Inverse(Quaternion.LookRotation(tutN, tutS)); q = pv * Quaternion.Inverse(t.pr); el = c - q * (t.kafa * kKol[5].lossyScale.x);
        }
        static void SapYonu(Vector3 n, float teta, bool sag, out Vector3 l)
        {
            Vector3 e1 = Vector3.Cross(n, Vector3.up).normalized; if (sag) e1 = -e1; Vector3 e2 = -Vector3.ProjectOnPlane(Vector3.up, n).normalized; float a = teta * Mathf.Deg2Rad; l = e1 * Mathf.Cos(a) + e2 * Mathf.Sin(a);
        }
        // Kol zincirini ele götürür; bileğin dönüşünün yarısı ön kola.
        void KolCoz(Vector3 el, Quaternion q, Vector3 kut)
        {
            Transform S = kKol[3], E = kKol[4], H = kKol[5]; H.localRotation = elNotr; IK(S, E, H, el, kut); H.rotation = q; OnKolPay(E.rotation * elNotr);
        }
        Vector3 SkKut(float x, float y, float z) { return yaw.right * x + yaw.up * y + yaw.forward * z; }

        // Backhand (kısa, flick): raket temas pozundan elin çevresinde geriye sarılır; a = raketin geri açısı (°, + geride).
        void KolBh(Vector3 T, Vector3 n, float a)
        {
            Vector3 l, el; Quaternion q; SapYonu(n, SK_BTETA, false, out l); ElBul(tutBh, T - n * MANTAR, l, n, out el, out q); var don = Quaternion.AngleAxis(-a, Vector3.Cross(l, n));
            KolCoz(el - n * (SK_ELG * Mathf.Clamp(a / Mathf.Max(1, SK_GERI), -1.4f, 1)), don * q, SkKut(SK_BKX, SK_BKY, SK_BKZ));
        }
        // Forehand savurma: 6 anahtar poz arası Catmull–Rom. 0 bekleyiş (backhand tutuşu), 1 raket yukarıdan raket yanına, 2 geride, 3 en alçak (raket bacağın
        // dışından), 4 temas (hesaplanır), 5–6 takip (boştaki omza). el: omuzdan (kol boyu birimi), sap ve avuç: gövdenin çerçevesinde yönler.
        static readonly Vector3[] SV_EL = { Vector3.zero, new Vector3(.741f, .463f, .194f), new Vector3(.673f, -.299f, .435f), new Vector3(.51f, -1, 1), Vector3.zero, new Vector3(.848f, .608f, .717f), new Vector3(.964f, .395f, .881f) };
        static readonly Vector3[] SV_SAP = { Vector3.zero, new Vector3(.511f, -.786f, .774f), new Vector3(.611f, -.285f, -.295f), new Vector3(1.264f, -1.067f, -1.252f), Vector3.zero, new Vector3(-.519f, .67f, .463f), new Vector3(-1.297f, -.248f, .687f) };
        static readonly Vector3[] SV_AVUC = { Vector3.zero, new Vector3(1, -.862f, -.032f), new Vector3(.565f, .94f, .745f), new Vector3(1, .504f, -.565f), Vector3.zero, new Vector3(-.811f, .036f, .41f), new Vector3(.318f, -1, -.318f) };
        readonly Vector3[] svE = new Vector3[7], svL = new Vector3[7], svF = new Vector3[7];
        // p: anahtar sırası (0–6); T, n: temas yeri ve yönü (dünya); fh: tutuş payı.
        void KolFh(Athlete o, Match M, Vector3 T, Vector3 n, float p, float fh)
        {
            Vector3 om = kKol[3].position, l, el; Quaternion q; float kol = (kKol[4].position - om).magnitude + (kKol[5].position - kKol[4].position).magnitude; var y = SdYon(sdSimdi - sdHedef);
            for (int i = 1; i < 7; i++) if (i != 4) { svE[i] = om + y * SV_EL[i] * kol; svL[i] = y * SV_SAP[i].normalized; svF[i] = y * SV_AVUC[i].normalized; }
            if (svOlcu != null) svE[3] += Vector3.up * (.035f + 3 * Mathf.Max(0, ServisPlan.ORTA.omuzY - svOlcu.omuzY));   // omzu alçak bedende en alçak poz yere göre aynı yükseklikte: raket zemine girmez
            if (p < 2)
            {   // bekleyişteki kısa servis duruşunun kendisi (KolBh): geçiş oradan başlar, ilk karede sıçramaz
                Vector3 nb = Dik(Vector3.ProjectOnPlane(ServisYonu(o, M), Vector3.up).normalized, Match.SERVIS["kisa"].aci); SapYonu(nb, SK_BTETA, false, out l); ElBul(tutBh, BhTemasi(o) - nb * MANTAR, l, nb, out el, out q);
                var don = Quaternion.AngleAxis(-SK_BEKLE, Vector3.Cross(l, nb)); svE[0] = el - nb * (SK_ELG * SK_BEKLE / SK_GERI); svL[0] = don * l; svF[0] = don * -nb;
            }
            // temas pozu gövdeyle birlikte döner
            var g = Quaternion.AngleAxis(Mathf.DeltaAngle(sdHedef + SdVur + sdFark, sdSimdi), Vector3.up); SapYonu(n, skKisa ? SK_KFTETA : SK_FTETA, true, out l); ElBul(tutFh, T - n * MANTAR, l, n, out el, out q);
            var kok = new Vector3(sdKok.x, 0, sdKok.z); svE[4] = kok + g * (el - kok); svL[4] = g * l; svF[4] = g * n;
            int a = Mathf.Clamp((int)p, 0, 5); float u = p - a; Vector3 nt = svF[4], lt = svL[4];
            // temasta raket kafası tam topun çıkış yönüne gider: el ve sap o yönde ilerler, yüz sapla birlikte döner
            float hE = Mathf.Max(0, Vector3.Dot(svE[5] - svE[3], nt) * .5f), hL = (svL[5] - svL[3]).magnitude * .5f; el = Egri(svE, a, u, nt * hE); l = Egri(svL, a, u, nt * hL).normalized; Vector3 f = Vector3.ProjectOnPlane(Egri(svF, a, u, lt * -hL), l).normalized;
            q = Quaternion.LookRotation(f, l) * Quaternion.Inverse(Quaternion.LookRotation(tutN, tutS)) * Quaternion.Inverse(Quaternion.Slerp(tutBh.pr, tutFh.pr, fh));
            KolCoz(el, q, Vector3.Lerp(SkKut(SK_BKX, SK_BKY, SK_BKZ), skKisa ? Vector3.Lerp(SkKut(SK_FKX, SK_FKY, SK_FKZ), SkKut(SK_KFKX, SK_KFKY, SK_KFKZ), Mathf.Clamp01(p - 2.5f)) : SkKut(SK_FKX, SK_FKY, SK_FKZ), Mathf.Clamp01(p * .7f)));
        }
        static Vector3 Egri(Vector3[] k, int a, float u, Vector3 m4)
        {
            Vector3 p1 = k[a], p2 = k[a + 1], m1 = a > 0 ? (p2 - k[a - 1]) * .5f : p2 - p1, m2 = a < 5 ? (k[a + 2] - p1) * .5f : p2 - p1; if (a == 4) m1 = m4; else if (a == 3) m2 = m4; float u2 = u * u, u3 = u2 * u;
            return p1 * (2 * u3 - 3 * u2 + 1) + m1 * (u3 - 2 * u2 + u) + p2 * (3 * u2 - 2 * u3) + m2 * (u3 - u2);
        }

        static float Hizlan(float kl, float sure, float us) { float u = 1 - Mathf.Clamp01(kl / sure); return 1 - Mathf.Pow(u, us); }   // 1 → 0; temasta hız us / sure

        void ServisKol(Athlete o, Match M, float dt)
        {
            TaniServisKol = 0; if (hakem || kafa == null || anim == null) return; if (!tutKuruldu) TutusKur(); if (!tutVar) return;
            bool sira = ServisSirasi(o, M) && ServisKlibi(cur), benim = M.s != null && M.s.serve && M.s.from == Kim && o.tmN > 0;
            if (o.svAnim != null) skTemas = true; else if (sira || !benim) { if (sira) skTemas = false; if (sira || skAn < 0 && o.sw <= 0) skAn = -1; }
            if (o.svAnim == null && skTemas && o.sw > 0) { skAn = (1 - o.sw) / Mathf.Max(.01f, o.swHiz); } else if (skAn >= 0) skAn += dt; if (o.svAnim != null) skAn = -1;
            float bit = skFh > .5f ? .3f : .14f; bool acik = sira || skAn >= 0 && skAn < bit; if (skAn >= bit + SK_CIK) { skAn = -1; skTemas = false; }
            skW = M.reduce && dt > .1f ? acik ? 1 : 0 : Mathf.MoveTowards(skW, acik ? 1 : 0, dt / (acik ? SK_GIR : SK_CIK)); if (o.svAnim != null && o.svAnim.d - o.svAnim.t < .08f || skAn == 0) skW = 1; if (skW <= 0) { tutAcik = false; return; }
            float w = Mathf.SmoothStep(0, 1, skW); Transform S = kKol[3], E = kKol[4], H = kKol[5]; Quaternion s0 = S.localRotation, e0 = E.localRotation, h0 = H.localRotation;
            bool fh = !ElSirti(o.svClip); Vector3 T = fh ? ServisTemasi(o) : TemasSimdi(o), n = skAn >= 0 && skN != Vector3.zero ? skN : ServisCikis(o, M); float kl = o.svAnim != null ? o.svAnim.d - o.svAnim.t : 0, d = o.svAnim != null ? o.svAnim.d : 1, bas;
            if (!fh)
            {
                skFh = Mathf.MoveTowards(skFh, 0, dt / .15f); bool flick = o.svClip == "serve_flick"; float us = flick ? SK_USF : SK_USK, a, ileri = Mathf.Min(SK_ILERIB, d * .45f);
                if (skAn >= 0) { float hiz = SK_GERI * us / SK_ILERIB, yol = flick ? 52 : 15; a = -yol * (1 - Mathf.Exp(-skAn * hiz / yol)); bas = 1 - Mathf.Clamp01(skAn / .15f); }
                else if (o.svAnim == null) { a = SK_BEKLE; bas = 0; }
                else if (kl > ileri) { a = Mathf.Lerp(SK_BEKLE, SK_GERI, Mathf.SmoothStep(0, 1, o.svAnim.t / Mathf.Max(.02f, d - ileri))); bas = 0; }
                else { a = SK_GERI * Hizlan(kl, ileri, us); bas = 1 - kl / ileri; }
                TakipYeri(ref T, ref n); if (skAn < 0) skN = ServisCikis(o, M, true); KolBh(T, n, a);
            }
            else
            {
                if (o.svAnim != null) skKisa = o.svAnim.plan != null && o.svAnim.plan.tur == ServisPlan.FH_KISA; else if (skAn < 0) skKisa = false; bool ben = o.svClip == "serve_gec";
                float ileri = Mathf.Min(SK_ILERIF, d * .42f), p, son = 2 * SK_USY / ileri, yol = skKisa ? .5f : 2;   // son: temastaki hız (anahtar/sn)
                if (skKisa) son = SK_KFHIZ;
                if (skAn >= 0) { p = 4 + yol * (1 - Mathf.Exp(-skAn * son / yol)); bas = 1 - Mathf.Clamp01(skAn / .25f); }
                else if (o.svAnim == null) { p = SK_FBEK; bas = 0; }
                else if (kl > ileri) { float g = o.svAnim.t / Mathf.Max(.02f, d - ileri); p = Mathf.Lerp(ben ? 0 : SK_FBEK, 2, Mathf.SmoothStep(0, 1, g)); bas = 0; }
                else if (skKisa && kl < SK_KFYAV) { float u = 1 - SK_KFYAV / ileri, p0 = 2 + 2 * Mathf.Pow(u, SK_USY), v0 = 2 * SK_USY / ileri * Mathf.Pow(u, SK_USY - 1) * SK_KFYAV, s = 1 - kl / SK_KFYAV, s2 = s * s, s3 = s2 * s; p = p0 * (2 * s3 - 3 * s2 + 1) + v0 * (s3 - 2 * s2 + s) + 4 * (3 * s2 - 2 * s3) + son * SK_KFYAV * (s3 - s2); bas = 1 - kl / ileri; }   // uzun servisin savurması son anda yavaşlar
                else { p = 4 - 2 * Hizlan(kl, ileri, SK_USY); bas = 1 - kl / ileri; }
                skFh = ben && o.svAnim != null ? Mathf.SmoothStep(0, 1, o.svAnim.t / Mathf.Min(SK_TUT, d * .4f)) : 1; if (skAn < 0) skN = n;
                KolFh(o, M, T, n, p, skFh);
            }
            if (w < 1) { S.localRotation = Quaternion.Slerp(s0, S.localRotation, w); E.localRotation = Quaternion.Slerp(e0, E.localRotation, w); H.localRotation = Quaternion.Slerp(h0, H.localRotation, w); }
            TutusUygula(w, skFh, bas); TaniServisKol = w;
        }
Vector3 BhTemasi(Athlete o) { float x, y, z; ServisPlan.Beden("kisa", o.svBeden, out x, out y, out z); ServisPlan.Kort(isMe, o.el, o.servisHedef, ServisPlan.KOK_YAN + x, ServisPlan.KOK_ON + y, out x, out y); return KW(o.x + x, o.y + y, z); }
        // Takipte kol göğse göre yerinde kalır: gövde toparlanırken eski temas yerine uzanan ön kol karından geçiyordu (21–40 cm).
        void TakipYeri(ref Vector3 T, ref Vector3 n)
        {
            if (skAn < 0) { skN = n; skYerT = Vector3.zero; return; } if (kOmurga.Count == 0) return; var g = kOmurga[kOmurga.Count - 1]; var ters = Quaternion.Inverse(g.rotation);
            if (skAn == 0 || skYerT == Vector3.zero) { skYerT = ters * (T - g.position); skYerN = ters * n; } else { T = g.position + g.rotation * skYerT; n = g.rotation * skYerN; }
        }
    }
}
