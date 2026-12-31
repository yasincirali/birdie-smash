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
        int smE; float smT, smInJ, smQ, smCok, smTepe, smJ, smSw, smBoy, smAmp, smTemasT; int smTm = -1; bool smVurdu, inTaban;   // smE: 0 yerde · 1 kalkış (ayak basılı) · 2 havada · 3 indi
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
            float d = (SM_COK * smCok + in_) * smBoy + AdimCokmesi(); if (d <= 1e-4f) return;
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
                bool ust = UstVurus(o.sw > 0 ? cur : o.prepA > .08f ? o.prepClip : null); if (!ust || j < .015f || dusuyor) { SmacBirak(0, dt); SmacBirak(1, dt); return; }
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
            // İndi: sol ayak bastığı yerde kalır (gövde üstünden geçerken topuk kalkar), sağ ayak havadan öne basar. Alttaki koşu o ayağı aynı yerde
            // basınca AyakKilit'e geçer; kaldırınca ya da bacak açılınca ayak adım atarak alttaki klibe katılır (yerde sürünme, tek karede atlama yok).
            if (inTaban) { inTaban = false; smM[0] = 1; smM[1] = 2; smP[0].y = bilek0[0]; smU[0] = smU[1] = 0; for (int i = 0; i < 2; i++) { smB0[i] = kBacak[i * 3 + 2].position; smO[i] = smP[i] - AyakHedef(i, O, fw, ri, j); } }
            bool bitti = true;
            for (int i = 0; i < 2; i++)
            {
                if (smM[i] == 0) { SmacBirak(i, dt); continue; }
                kilitli[i] = false; kilitO[i] = kilitB[i] = Vector3.zero; kilitU[i] = 1;
                Vector3 B0 = kBacak[i * 3 + 2].position, B = AyakHedef(i, O, fw, ri, j); float bv = Yatay(B0 - smB0[i]) / dt; float by = smB0[i].y; smB0[i] = B0; bool asili = smAsili, atladi = Mathf.Max(bv, Mathf.Abs(B0.y - by) / dt) > 11;
                if (smM[i] == 1)
                {
                    float fazla = (smP[i] - kBacak[i * 3].position).magnitude - smBoy * SM_GERGIN, topuk = SM_AYAK * smBoy * Mathf.Sin(SM_BURUN * Mathf.Deg2Rad);
                    if (!asili && B.y - bilek0[i] < KILIT_Y && Yatay(smP[i] - B) < .18f && smT > .04f) { SmacBas(i, smP[i], 0, 0, 0, true, fw, ri, 14, dt); smM[i] = 0; Kilitle(i, smP[i]); continue; }
                    if (fazla < topuk && !(!asili && smT > .05f && B.y - bilek0[i] > .04f && bv > 1))
                    {
                        float y = Mathf.Clamp(fazla * 1.1f, 0, topuk); smB[i] = Mathf.MoveTowards(smB[i], Mathf.Asin(Mathf.Clamp01(y / (SM_AYAK * smBoy))) * Mathf.Rad2Deg, 300 * dt);
                        SmacBas(i, smP[i] + up * y, smB[i], i == 0 ? -12 - 26 * smAmp : 10, 1, false, fw, ri, 18, dt); bitti = false; continue;
                    }
                    smM[i] = 2; smU[i] = 0; smO[i] = smP[i] + up * Mathf.Clamp(fazla * 1.1f, 0, topuk) - B;
                }
                else if (atladi) { smU[i] = 0; smO[i] = smP[i] - B; }   // alttaki klip değişti: ayak olduğu yerden yeni hedefe gider
                bitti = false; smU[i] += dt; float u = smU[i] / SM_IN;
                Vector3 p = B + smO[i] * (1 - Yum(u)); bool basti = asili ? u >= 1 : u > .25f && B.y - bilek0[i] < .06f && bv < 1.5f && Yatay(p - B) < .15f || u >= 1.4f;   // alttaki koşu da bu ayağını bastı
                p.y = Mathf.Max(p.y, bilek0[i]) + .045f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(u)) * Mathf.Clamp01(Mathf.Max(B0.y - bilek0[i], Yatay(smO[i]) * .25f) / .08f); if (basti) p.y = Mathf.Max(bilek0[i], Mathf.Min(p.y, B.y));
                SmacBas(i, p, 0, 0, 0, true, fw, ri, 14, dt); smP[i] = p;
                if (basti) { if (asili) { smM[i] = 1; smB[i] = 0; } else { smM[i] = 0; if (B.y - bilek0[i] < .06f) Kilitle(i, p); } }
            }
            smInJ = Mathf.Min(smInJ, j); if (bitti || j > smInJ + .05f) { smE = 0; smM[0] = smM[1] = 0; }
        }
        // İnen ayağın gideceği yer: alttaki klibin ayağı. Vuruş klibi havadaki pozda bekliyorsa (sıçradı, indi, daha vurmadı) o ayak yerden 20 cm yukarıda
        // asılı kalıyordu: o zaman kalçanın altına, yere basar.
        readonly int[] smM = new int[2]; readonly float[] smU = new float[2]; readonly Vector3[] smB0 = new Vector3[2]; bool smAsili;   // smM: 0 klipte · 1 basılı · 2 adımda
        Vector3 AyakHedef(int i, Vector3 O, Vector3 fw, Vector3 ri, float j)
        {
            Vector3 b = kBacak[i * 3 + 2].position; smAsili = altW < .5f && kBacak[2].position.y - bilek0[0] - j > .07f && kBacak[5].position.y - bilek0[1] - j > .07f; if (!smAsili) return b;
            b = O + (i == 0 ? ri * -.17f + fw * -.2f : ri * .17f + fw * .22f) * smBoy; b.y = bilek0[i]; return b;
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
            smE = 3; smT = 0; smInJ = smJ; if (!hava) smAmp = .3f;
            smP[0] = kBacak[2].position; smP[1] = kBacak[5].position; smB[1] = 0; inTaban = true;
            if (hava && o.yuru && o.ayakKlip != null) o.runPh = o.ayakKlip.EndsWith("_l", System.StringComparison.Ordinal) ? 0 : o.ayakKlip == "run" ? SM_FAZ_KOSU : SM_FAZ;   // koşu inen adımdan sürer (yalnız görünüm fazı; kural okumaz)
        }
        // Ayağı p'ye basar: burun = ayak ucu aşağı (°), disa = ayak ucunun fileden sapması (°, + sağa). hiz: ayağın ve dizin yeni yöne dönüş hızı (1/sn).
        readonly Quaternion[] smR0 = new Quaternion[2], smRot = new Quaternion[2], smUyl = new Quaternion[2], smBal = new Quaternion[2]; readonly Vector3[] smKut = new Vector3[2]; readonly float[] smBir = new float[2]; readonly bool[] smDev = new bool[2]; Quaternion smYaw0;
// Uyluk ve baldırın kendi ekseninde dönüşü tek kuraldan: menteşe boştaki duruşta (diz kırık) ölçülür, sonra bükülme hep diz yönünden kurulur.
        // Diz yönü de kemikten okunur; bacak düzken geometriden okununca yön ters çıkıp uyluk bir karede yarım tur dönüyordu.
        void SmacKur()
        {
            for (int i = 0; i < 2; i++)
            {
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) return;
                Vector3 k = kn.position - (th.position + ft.position) * .5f; if (k.sqrMagnitude < 1e-5f) k = ft.rotation * ayakBurun[i];
                k = Vector3.Cross(ft.position - th.position, k);   // diz menteşesi: uyluk da baldır da buna dik, diz tam bükülünce de yön belirsizleşmez
                smUyl[i] = Quaternion.Inverse(Quaternion.LookRotation(kn.position - th.position, k)) * th.rotation; smBal[i] = Quaternion.Inverse(Quaternion.LookRotation(ft.position - kn.position, k)) * kn.rotation;
            }
        }
        Vector3 DizYonu(int i) { return Vector3.Cross(kBacak[i * 3].rotation * Quaternion.Inverse(smUyl[i]) * Vector3.up, (kBacak[i * 3 + 2].position - kBacak[i * 3].position).normalized); }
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
                { smDev[i] = true; smRot[i] = ft.rotation; smKut[i] = k0; }
            float e = 1 - Mathf.Exp(-dt * hiz); smRot[i] = Quaternion.Slerp(smRot[i], r, e); smKut[i] = Vector3.Slerp(smKut[i], klipten ? k0 : (fw + ri * (i == 0 ? -.22f : .22f)).normalized, e * .7f);
            IK(th, kn, ft, BacakBoy(th.position, p, smBoy), smKut[i]); smBir[i] = Mathf.Min(1, smBir[i] + dt / .08f); SmacBurgu(i, Yum(smBir[i])); ft.rotation = smRot[i];
        }
        void SmacBurgu(int i, float w)
        {
            Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; Vector3 a = kn.position - th.position, b = ft.position - kn.position, h = Vector3.Cross(ft.position - th.position, smKut[i]); if (h.sqrMagnitude < 1e-8f) return;
            Quaternion kr = Quaternion.LookRotation(b, h) * smBal[i], k1 = kn.rotation; th.rotation = Quaternion.Slerp(th.rotation, Quaternion.LookRotation(a, h) * smUyl[i], w); kn.rotation = Quaternion.Slerp(k1, kr, w);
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
