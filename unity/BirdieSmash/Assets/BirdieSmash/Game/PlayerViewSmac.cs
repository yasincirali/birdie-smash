// Baş üstü vuruşta kalkış ve iniş adımı (2026-12-28, yasin: "backcourt ve normal smaçlarda garip bir adımlama mı yapıyor"). Kare kare ölçüm
// (230 baş üstü vuruş): figür diz kırmadan 50–70 cm yükseliyor (normal smaçta ayakta duruş bacağıyla), makas pozu gerçek inişten ~.15 sn önce
// bitiyor, iki ayak bitişik iniyor ve gövde 4 m/sn ile giderken basan ayak kayıyordu. Burada yalnız bacaklar ve leğen yüksekliği kurulur:
//   yüklen (diz kırılır) → bas, bacak açılana dek ayak yerde, parmak ucu en son kalkar → raket bacağı geride toplanır → temasta bacaklar yer
//   değiştirir → önce sol ayak geride, dışa dönük iner, diz karşılar → sağ ayak öne basar, koşu o adımdan sürer.
// Kaynak: badmintonhouse.ca "scissor jump" (raket bacağından 30–45° diz kırıp it, temasta bacak değiştir, sol ayak ucuyla geride in, sağ ayakla
// merkeze adım), badminton-insight.com arka saha adımları (sağ bacağı arkadan öne getir, bacaklar açık kalsın, koşar adımla dön).
// Yükseklik, temas noktası, konum ve hız Core'dan geldiği gibi. Kare başına ayırma yok.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        // Oranlar bacak boyuna göre (11 modelde aynı kural). COK: yüklenmede kalçanın inişi (diz ~135° → ~105°); YUK: yüklenme süresi (sn).
        const float SM_COK = .15f, SM_YUK = .16f, SM_ESNE = .06f, SM_TOPLA = .13f, SM_MAKAS = .17f, SM_AYAK = .2f, SM_BURUN = 38f, SM_GERGIN = .985f, SM_IN = .16f;
        const float SM_FAZ = .94f, SM_FAZ_KOSU = .77f;   // öne adım / koşu döngüsünde "sol geride basıyor, sağ öne basmak üzere" anı (klipten ölçüldü: sol bilek leğenin .16 m gerisinde; 0 = sağ basış)
        int smE; float smT, smQ, smCok, smTepe, smJ, smSw, smBoy, smAmp, smTemasT; int smTm = -1; bool smVurdu, inTaban;   // smE: 0 yerde · 1 kalkış (ayak basılı) · 2 havada · 3 indi
        readonly Vector3[] smP = new Vector3[2], smL = new Vector3[2], smO = new Vector3[2]; readonly float[] smB = new float[2];
        public int TaniSmac { get { return smE; } }
        // Vuruştan sonra havadayken bacaklar bu katmanda: alttaki ayak işi klibi leğeni şimdiden devralır, inişte sıçrama kalmaz.
        bool SmacTabanHazir { get { return smE == 3 || smE == 2 && smVurdu && smTemasT > .1f; } }

        // Havada yön klibi donar (geri ↔ öne geçerken leğen sallanmasın); vuruştan sonra öne koşu devralabilir.
        bool SmacKlipDonuk(Athlete o) { return altKlip != null && (smE == 1 || smE == 2 && !(smVurdu && (o.ayakKlip == "fwd" || o.ayakKlip == "run"))); }

        static float Yum(float u) { u = Mathf.Clamp01(u); return u * u * (3 - 2 * u); }

        // Leğen: kalkıştan önce yüklenme, inişte karşılama. Uzan'dan sonra, AyakKilit'ten önce (kalcaKay: ayaklar yerinde kalır, diz kırılır).
        void SmacYuklen(Athlete o, Match M, float dt)
        {
            if (hakem || model == null || kHip == null) return; if (kBacak == null) ZincirKur();
            if (kBacak[0] == null || kBacak[2] == null || kBacak[3] == null || kBacak[5] == null || bilek0 == null) return;
            if (dt > .1f) { smE = 0; smCok = 0; }
            smBoy = (kBacak[1].position - kBacak[0].position).magnitude + (kBacak[2].position - kBacak[1].position).magnitude;
            float h = 0;
            if (smE == 0 && o.sw <= 0 && o.prepA > .5f && !float.IsNaN(o.prepT) && UstVurus(o.prepClip) && M.s != null && !M.s.dead)
                h = Yum((SM_YUK + (o.prepClip == "jump" ? Match.SALINIM_JUMP : UST_GIR - .03f) - o.prepT) / SM_YUK);
            smCok = Mathf.Lerp(smCok, h, 1 - Mathf.Exp(-dt * (h > smCok ? 30 : 22))); if (smCok < .002f && h == 0) smCok = 0;
            float in_ = smE == 3 ? smAmp * SM_ESNE * Yum(smT / .07f) * (1 - Yum((smT - .07f) / .2f)) : 0;
            float d = (SM_COK * smCok + in_) * smBoy; if (d <= 1e-4f) return;
            kHip.position -= Vector3.up * d; kalcaKay -= Vector3.up * d;
        }

        // Ayaklar: AyakKilit'ten sonra; onun bıraktığı poz taban, bu katman farkı yazar ve inişten sonra söndürür.
        void SmacAyak(Athlete o, Match M, float dt, bool suslu)
        {
            if (hakem || model == null || kHip == null || kBacak == null || kBacak[2] == null || kBacak[5] == null || bilek0 == null || smBoy < .05f || dt <= 0) return;
            float j = transform.position.y, sdt = o.sw > 0 && o.sw == smSw ? 0 : dt; smSw = o.sw; bool dusuyor = j < smJ - 1e-4f; smJ = j;
            if (smTm < 0) smTm = o.tmN; if (o.tmN != smTm) { smTm = o.tmN; if (smE > 0) { smVurdu = true; smTemasT = 0; } }
            if (smE == 0)
            {
                bool ust = UstVurus(o.sw > 0 ? cur : o.prepA > .08f ? o.prepClip : null); if (!ust || j < .015f) { SmacBirak(0, dt); SmacBirak(1, dt); return; }
                smE = 1; smT = smQ = smTemasT = 0; smTepe = j; smVurdu = o.sw > 0;
                for (int i = 0; i < 2; i++) { smP[i] = kBacak[i * 3 + 2].position; smP[i].y = Mathf.Max(bilek0[i], smP[i].y - j); smB[i] = 0; smR0[i] = kBacak[i * 3 + 2].rotation; } smYaw0 = yaw.rotation;
            }
            smT += sdt; if (smVurdu) smTemasT += sdt; smTepe = Mathf.Max(smTepe, j);
            Vector3 up = Vector3.up, fw = yaw.forward, ri = yaw.right; fw.y = 0; ri.y = 0; fw.Normalize(); ri.Normalize();
            Vector3 O = (kBacak[0].position + kBacak[3].position) * .5f;
            if (smE == 1)
            {   // bacak açılana dek ayak yerde; topuk kalkar, sonra ayak ucu
                bool kalkti = true;
                for (int i = 0; i < 2; i++)
                {
                    float n = (smP[i] - kBacak[i * 3].position).magnitude, fazla = n - smBoy * SM_GERGIN, topuk = SM_AYAK * smBoy * Mathf.Sin(SM_BURUN * Mathf.Deg2Rad);
                    if (fazla < topuk && Yatay(smP[i] - O) < .75f * smBoy) kalkti = false;
                    float y = Mathf.Clamp(fazla * 1.1f, 0, topuk); smB[i] = Mathf.Asin(Mathf.Clamp01(y / (SM_AYAK * smBoy))) * Mathf.Rad2Deg;
                    SmacBas(i, smP[i] + up * y, smB[i], 0, 0, false, fw, ri, 40, dt);
                }
                if (kalkti) { smE = 2; smT = 0; for (int i = 0; i < 2; i++) smL[i] = Yerel(kBacak[i * 3 + 2].position - O, fw, ri); }
                else if (dusuyor && j < .02f) SmacIn(o, false);   // küçük yükseliş: ayak yerden kesilmedi
                return;
            }
            if (smE == 2)
            {
                smAmp = Mathf.Clamp01((smTepe - .12f) / .26f) * (suslu ? .25f : 1);   // kartındaki süslü smaç hareketi (SmacHareket) bacağı kendisi savurur
                if (smVurdu || !float.IsNaN(o.prepT) && o.sw <= 0 && o.prepT < .06f && o.prepT > -.02f) smQ = Mathf.Min(1, smQ + sdt / SM_MAKAS);
                float q = Yum(smQ), t = Yum(smT / SM_TOPLA), k = 4 * q * (1 - q), son = q * Mathf.Clamp01(1 - j / Mathf.Max(.1f, smTepe * .8f));   // son: yere uzanma
                bool indi = false;
                for (int i = 0; i < 2; i++)
                {   // x yana, y aşağı, z fileye (bacak boyu oranı): toplanma → makas
                    Vector3 a = i == 0 ? new Vector3(-.15f, -.88f, .10f) : new Vector3(.16f, -.74f, -.34f), b = i == 0 ? new Vector3(-.17f, -.84f - .08f * son, -.30f) : new Vector3(.17f, -.80f - .06f * son, .32f);
                    Vector3 orta = i == 0 ? new Vector3(-.15f, -.90f, .04f) : new Vector3(.16f, -.90f, -.06f), v = Vector3.Lerp(orta, Vector3.Lerp(a, b, q), smAmp); if (i == 1) v.y += .10f * k * smAmp;   // geçerken diz çeker
                    v = Vector3.Lerp(smL[i], v, t);
                    Vector3 p = O + (ri * v.x + up * v.y + fw * v.z) * smBoy; float yer = bilek0[i];
                    float burun = Mathf.Lerp(smB[i], i == 0 ? 30 : 30 - 22 * q, t);
                    if (p.y < yer) { p.y = yer; if (i == 0 || q > .5f || smVurdu) indi |= dusuyor; burun = 0; }
                    SmacBas(i, p, burun, i == 0 ? -12 - 26 * q * smAmp : 26 - 16 * q, t, false, fw, ri, 18, dt);
                }
                if (indi || dusuyor && j < .012f || j <= 0) SmacIn(o, true);
                return;
            }
            // İndi: sol ayak AyakKilit'te basılı kalır, gövde üstünden geçer; sağ ayak havadan öne basar ve o da kilide geçer (yerde sürünme yok).
            {
                Vector3 B = kBacak[5].position; if (inTaban) { inTaban = false; smO[1] = smP[1] - B; smP[0] = B; } float u = smT / SM_IN, bv = Yatay(B - smP[0]) / dt; smP[0] = B;
                bool basti = u > .25f && B.y - bilek0[1] < .06f && bv < 1.5f || u >= 1.4f;   // alttaki koşu da sağ ayağını bastı
                Vector3 p = B + smO[1] * (1 - Yum(u)); p.y = Mathf.Max(p.y, bilek0[1]) + .045f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(u)) * Mathf.Clamp01((B.y - bilek0[1]) / .08f); if (basti) p.y = Mathf.Max(bilek0[1], Mathf.Min(p.y, B.y));
                SmacBirak(0, dt); SmacBas(1, p, 0, 0, 0, true, fw, ri, 14, dt);
                if (basti || j > .05f) { if (basti) Kilitle(1, p); smE = 0; }
            }
        }
        void Kilitle(int i, Vector3 p) { kilitli[i] = true; kilitP[i] = new Vector3(p.x, bilek0[i], p.z); kilitO[i] = Vector3.zero; }
        // Düşüş: yükseklik katmanları (Core'un sıçrama yayı, topa göre yükselme) ayrı ayrı kapanınca figür havada bir an asılı kalıp son iki karede
        // 9 m/sn ile düşüyordu. Vuruştan sonra gövde tek bir serbest düşüşle iner; vuruş gelmediyse düşüş yalnız bu ivmeyi aşmaz.
        const float DUSUS = 13f; float dusJ, dusV, dusSw; int dusTm = -1; bool dusSerbest;
        float Dusus(Athlete o, float j, float dt)
        {
            if (dt <= 0 || dt > .1f) { dusV = 0; dusSerbest = false; return dusJ = j; }
            if (dusTm < 0) dusTm = o.tmN; if (o.tmN != dusTm) { dusTm = o.tmN; dusSerbest = UstVurus(o.clip) && j > .02f; dusV = 0; }
            bool don = o.sw > 0 && o.sw == dusSw; dusSw = o.sw;   // vuruş duraklaması
            if (dusSerbest && dusJ <= 0 && j <= .01f) dusSerbest = false;
            if (dusSerbest ? don || dusV == 0 && j > dusJ : j >= dusJ) { dusV = 0; return dusJ = don ? Mathf.Max(j, dusJ) : j; }
            dusV = dusSerbest ? dusV + DUSUS * dt : Mathf.Min((dusJ - j) / dt, dusV + DUSUS * dt); return dusJ = Mathf.Max(0, dusJ - dusV * dt);
        }
        static float Yatay(Vector3 v) { return Mathf.Sqrt(v.x * v.x + v.z * v.z); }
        Vector3 Yerel(Vector3 d, Vector3 fw, Vector3 ri) { return new Vector3(Vector3.Dot(d, ri), d.y, Vector3.Dot(d, fw)) / smBoy; }
        void SmacIn(Athlete o, bool hava)
        {
            smE = 3; smT = 0; if (!hava) smAmp = .3f;
            Kilitle(0, kBacak[2].position); kilitli[1] = false; kilitO[1] = Vector3.zero; smO[1] = smP[1] = kBacak[5].position; smB[1] = hava ? 8 : 0; inTaban = true;
            if (hava && o.yuru && o.ayakKlip != null) o.runPh = o.ayakKlip.EndsWith("_l", System.StringComparison.Ordinal) ? 0 : o.ayakKlip == "run" ? SM_FAZ_KOSU : SM_FAZ;   // koşu inen adımdan sürer (yalnız görünüm fazı; kural okumaz)
        }
        // Ayağı p'ye basar: burun = ayak ucu aşağı (°), disa = ayak ucunun fileden sapması (°, + sağa). hiz: ayağın ve dizin yeni yöne dönüş hızı (1/sn).
        readonly Quaternion[] smR0 = new Quaternion[2], smRot = new Quaternion[2], smUyl = new Quaternion[2], smBal = new Quaternion[2]; readonly Vector3[] smKut = new Vector3[2]; readonly float[] smBir = new float[2]; readonly bool[] smDev = new bool[2]; Quaternion smYaw0;
        Vector3 DizYonu(int i) { Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; Vector3 k = kn.position - (th.position + ft.position) * .5f; return k.sqrMagnitude > 1e-6f ? k.normalized : yaw.forward; }
        void SmacBas(int i, Vector3 p, float burun, float disa, float yonW, bool klipten, Vector3 fw, Vector3 ri, float hiz, float dt)
        {
            Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; Vector3 k0 = DizYonu(i);
            Quaternion r = klipten ? ft.rotation : yonW > 0 ? yaw.rotation * Quaternion.Inverse(smYaw0) * smR0[i] : smR0[i];
            if (yonW > 0)
            {   // havada ayak ucu fileye döner (geri giderken yana bakıyordu)
                Vector3 b = r * ayakBurun[i]; b.y = 0; if (b.sqrMagnitude > 1e-5f) r = Quaternion.AngleAxis((disa - Vector3.SignedAngle(fw, b, Vector3.up)) * yonW, Vector3.up) * r;
            }
            if (burun != 0) { Vector3 b = r * ayakBurun[i]; b.y = 0; r = Quaternion.AngleAxis(burun, b.sqrMagnitude > 1e-5f ? Vector3.Cross(Vector3.up, b.normalized) : ri) * r; }
            if (!smDev[i])
            {   // uyluk ve baldırın kendi ekseninde dönüşü diz yönüne bağlanır: alttaki klip değişince bacak burulmasın
                smDev[i] = true; smRot[i] = ft.rotation; smKut[i] = k0;
                smUyl[i] = Quaternion.Inverse(Quaternion.LookRotation(kn.position - th.position, k0)) * th.rotation; smBal[i] = Quaternion.Inverse(Quaternion.LookRotation(ft.position - kn.position, k0)) * kn.rotation;
            }
            float e = 1 - Mathf.Exp(-dt * hiz); smRot[i] = Quaternion.Slerp(smRot[i], r, e); smKut[i] = Vector3.Slerp(smKut[i], klipten ? k0 : (fw + ri * (i == 0 ? -.22f : .22f)).normalized, e * .7f);
            IK(th, kn, ft, BacakBoy(th.position, p, smBoy), smKut[i]); SmacBurgu(i, 1); ft.rotation = smRot[i]; smBir[i] = 1;
        }
        void SmacBurgu(int i, float w)
        {
            Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; Vector3 a = kn.position - th.position, b = ft.position - kn.position;
            Quaternion kr = Quaternion.LookRotation(b, smKut[i]) * smBal[i], k1 = kn.rotation; th.rotation = Quaternion.Slerp(th.rotation, Quaternion.LookRotation(a, smKut[i]) * smUyl[i], w); kn.rotation = Quaternion.Slerp(k1, kr, w);
        }
        // Bacak alttaki adıma dönerken ayağın ve dizin yönü .12 sn'de karışır (yer zaten AyakKilit'te).
        void SmacBirak(int i, float dt)
        {
            smDev[i] = false; if (smBir[i] <= 0) return; smBir[i] = Mathf.Max(0, smBir[i] - dt / .12f); float w = Yum(smBir[i]); if (w <= 0) return;
            Transform ft = kBacak[i * 3 + 2]; Vector3 p = ft.position; Quaternion r = Quaternion.Slerp(ft.rotation, smRot[i], w);
            IK(kBacak[i * 3], kBacak[i * 3 + 1], ft, p, Vector3.Slerp(DizYonu(i), smKut[i], w)); SmacBurgu(i, w); ft.rotation = r;
        }
    }
}
