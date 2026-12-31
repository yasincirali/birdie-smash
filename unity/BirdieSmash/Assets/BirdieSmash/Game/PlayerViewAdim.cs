// Vuruşta ve vuruştan sonra ayak kaymaz (2026-12-31, yasin: "vuruş anında oyuncu kayıyor öne ya da yanlara", "smaçtaki kaymayı da düzelt, tüm vuruşları da
// kontrol et"). Ölçüm (bot maçı, 1.166 vuruş): Core vuranı temasın hemen ardından 17–18 m/s² ile tabana koşturur; smaçta oyuncu havadayken 0 → 5 m/s hızlanıyor,
// yerde ayaklar bu hıza yetişemeyip temastan sonraki 1 sn'de 50–70 cm sürükleniyordu. İki katman, ikisi de yalnız görünüm (Core'daki yer, hız, menzil, zaman aynı):
//  1) Yer: figür vuruşu bulunduğu yerde bitirir (havada savrulmaz, indiği yere basar), sonra kendi adımıyla hızlanıp Core'daki yerine yetişir. Adım klibi ve fazı
//     figürün kendi yolundan (Match.AyakIsi). Gelen topta temastan önce Core'un yerindedir.
//  2) Adım: yere basan ayak dünyada sabittir; gövde ondan uzaklaşınca önce topuk kalkar (parmak ucunda döner), sonra ayak KALKARAK yeni yerine basar. Yerde sürünme yolu yok.
// Kare başına ayırma yok.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        // ---- 1) Yer ----
        // Athlete'in yer ve ayak işi alanları: çizim süresince figürünkiler konur, bitince Core'unki geri yazılır (kural okumaz).
        struct FigurHal
        {
            public float x, y, qx, qy, svx, svy, vAn, runPh, adayT, ayakSure, yuruAltT, donus, donusAyak; public bool yuru; public int donSektor; public string klip, aday;
            public void Al(Athlete o) { x = o.x; y = o.y; qx = o.qx; qy = o.qy; svx = o.svx; svy = o.svy; vAn = o.vAn; runPh = o.runPh; adayT = o.adayT; ayakSure = o.ayakSure; yuruAltT = o.yuruAltT; donus = o.donus; donusAyak = o.donusAyak; yuru = o.yuru; donSektor = o.donSektor; klip = o.ayakKlip; aday = o.adayAd; }
            public void Ver(Athlete o) { o.x = x; o.y = y; o.qx = qx; o.qy = qy; o.svx = svx; o.svy = svy; o.vAn = vAn; o.runPh = runPh; o.adayT = adayT; o.ayakSure = ayakSure; o.yuruAltT = yuruAltT; o.donus = donus; o.donusAyak = donusAyak; o.yuru = yuru; o.donSektor = donSektor; o.ayakKlip = klip; o.adayAd = aday; }
        }
        // VY_HAVA: havada yatay ivme (m/s²; gerçekte 0, küçük pay gövde salınımı) · VY_BITIR: yere bastıktan sonra vuruşu bitirme süresi (sn) · VY_IVME, VY_HIZ: yetişirken
        const float VY_HAVA = 4f, VY_BITIR = .12f, VY_KALK = 5f, VY_FREN = 14f, VY_IVME = 22f, VY_HIZ = 5.8f, VY_ACIL = 70f, VY_YAKIN = .015f, VY_KOPUK = 2.6f;
        bool vyAcik, vyTakas, vyHava; int vyTm = -1; float vyT, vyVx, vyVy, vyCx = float.NaN, vyCy, vyCvx, vyCvy, vySaat; FigurHal vyFig, vyCore;
        public Vector2 TaniYerFark { get { return vyAcik ? new Vector2(vyFig.x - vyCore.x, vyFig.y - vyCore.y) : Vector2.zero; } }

        void YerGir(Athlete o, Match M, float dt)
        {
            if (hakem || M == null || kafa == null) return;
            float d = M.clock - vySaat; vySaat = M.clock; if (d < 0 || d > .1f) d = Mathf.Clamp(dt, 0, .05f);   // oyun saati: vuruş duraklaması ve ağır çekimde figür de durur
            float cvx = vyCvx, cvy = vyCvy; if (!float.IsNaN(vyCx) && d > 1e-5f) { cvx = (o.x - vyCx) / d; cvy = (o.y - vyCy) / d; if (cvx * cvx + cvy * cvy > 100) cvx = cvy = 0; }
            if (vyTm < 0) vyTm = o.tmN; bool vurdu = o.tmN != vyTm; vyTm = o.tmN;
            if (vurdu && M.s != null && !M.s.serve && M.s.from == Kim && !float.IsNaN(vyCx) && dt > 0 && dt < .1f)
            {   // temas: figür o anki hızıyla sürer (Core'un yeni koşusu gelmeden)
                if (!vyAcik) { vyFig.Al(o); vyFig.x = vyCx; vyFig.y = vyCy; vyVx = vyCvx; vyVy = vyCvy; vyAcik = true; } vyT = 0; vyHava = dusJ > .012f;
            }
            vyCx = o.x; vyCy = o.y; vyCvx = cvx; vyCvy = cvy; if (!vyAcik) return;
            float ex = o.x - vyFig.x, ey = o.y - vyFig.y, n = Mathf.Sqrt(ex * ex + ey * ey);
            if (M.s == null || dt >= .1f || M.matchDone || dansO != null || n > VY_KOPUK) { vyAcik = false; return; }   // yeni sayının dizilişi, maç sonu
            if (d > 1e-5f)
            {
                if (dusJ <= .012f) vyHava = false; bool hava = vyHava; if (!hava) vyT += d;   // yalnız vuruşun kendi sıçrayışında; ralli sekmesi (split) sayılmaz
                float ku = Mathf.Clamp01(vyT / VY_BITIR), iv = hava ? VY_HAVA : Mathf.Lerp(VY_KALK, VY_IVME, ku * ku);
                float tavan = Mathf.Max(VY_HIZ, Mathf.Sqrt(cvx * cvx + cvy * cvy) + 1) + Mathf.Max(0, n - 1) * 2; bool gel = !M.s.dead && M.s.from != Kim && M.icpt != null && M.icpt.who == Kim;
                if (gel) { float kal = Mathf.Max(M.icpt.t - M.s.t - (isMe ? .28f : .16f), .05f); iv = Mathf.Max(iv, Mathf.Clamp(4 * n / (kal * kal), VY_IVME, VY_ACIL)); tavan = Mathf.Max(tavan, Mathf.Min(1.5f * n / kal, 8)); }   // gelen topa Core'la birlikte varır
                float vk = Mathf.Sqrt(2 * Mathf.Max(iv, VY_IVME) * .7f * n);   // durabileceği kadar hız: hedefi aşmaz
                float hx = cvx, hy = cvy; if (n > 1e-4f) { hx += ex / n * vk; hy += ey / n * vk; } float h = Mathf.Sqrt(hx * hx + hy * hy); if (h > tavan) { hx *= tavan / h; hy *= tavan / h; }
                float ax = hx - vyVx, ay = hy - vyVy, a = Mathf.Sqrt(ax * ax + ay * ay); if (ax * vyVx + ay * vyVy < 0) iv = Mathf.Max(iv, VY_FREN); float k = a > iv * d ? iv * d / a : 1; vyVx += ax * k; vyVy += ay * k;
                if (!hava && vyT > VY_BITIR && n < VY_YAKIN + Mathf.Sqrt(cvx * cvx + cvy * cvy) * d && a < 1.5f) { vyFig.x = o.x; vyFig.y = o.y; vyVx = cvx; vyVy = cvy; if (cvx * cvx + cvy * cvy < .16f && o.vAn < .3f && vyFig.vAn < .6f || vyFig.klip == o.ayakKlip && Mathf.Abs(vyFig.runPh - o.runPh) < .03f) { vyAcik = false; return; } }
                else { vyFig.x += vyVx * d; vyFig.y += vyVy * d; }
            }
            vyCore.Al(o); vyFig.Ver(o); if (vyCore.yuru && vyCore.donSektor != 0) o.donSektor = vyCore.donSektor;   // dönüş yanı Core'daki koşununki: figür aynı yandan döner
            if (d > 1e-5f && M.freeze <= 0) Match.AyakIsi(o, dt, isMe); vyTakas = true;
        }
        void YerCik(Athlete o) { if (!vyTakas) return; vyTakas = false; vyFig.Al(o); vyCore.Ver(o); }

        // ---- 2) Adım ----
        // Oranlar bacak boyuna göre. AD_UZAK: basan ayak klipteki yerinden bu kadar uzaklaşınca adım · AD_YUK: adımın yüksekliği · AD_SURE: adımın süresi (sn)
        const float AD_UZAK = .36f, AD_YUK = .15f, AD_SURE = .17f, AD_SURE_MAX = .26f, AD_BURUN = 42f, AD_TOPUK = -22f, AD_GERGIN = .985f, AD_KALK = .035f, AD_YERDE = .02f, AD_ASILI = .06f, AD_BILEK = 34f, AD_YAN = 28f, AD_UC = 48f, AD_DIZ_HIZ = 1560f, AD_AYAK_HIZ = 900f, AD_YAN_MAX = 42f, AD_TOPUK_BOY = .08f, AD_BURUN_BOY = .2f, AD_DON = 40f, AD_SIYIR = .12f;
        readonly int[] adM = { 3, 3 };   // 0 havada (klipte) · 1 basılı · 2 adımda · 3 kapalı
        readonly Vector3[] adT = new Vector3[2], adH = new Vector3[2], adO = new Vector3[2], adA0 = new Vector3[2], adA = new Vector3[2], adD0 = new Vector3[2], adV = new Vector3[2], adUT = new Vector3[2], adUB = new Vector3[2], adUp = new Vector3[2], adHed = new Vector3[2], adYp = new Vector3[2]; readonly bool[] adSab = new bool[2], adU0 = new bool[2]; readonly Vector3[] adOf = new Vector3[2];
        readonly Quaternion[] adR = new Quaternion[2], adQ = new Quaternion[2], adSon = new Quaternion[2], adYq = new Quaternion[2]; readonly float[] adYl = new float[2], adYw = new float[2], adBs = new float[2], adDz = new float[2], adU = new float[2], adS = new float[2], adB = new float[2], adL = new float[2]; bool adKur; Vector3 adKok; float adBoy, adHiz;
        public int TaniAdim { get { return adM[0] + 4 * adM[1]; } }

        // Tabanın topuk ve burun noktası ayak kemiğinin yerelinde (hazır pozda, figür kurulurken).
        void AdimKur()
        {
            adKur = false; if (kBacak == null || bilek0 == null) return;
            for (int i = 0; i < 2; i++)
            {
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) return;
                adBoy = (kn.position - th.position).magnitude + (ft.position - kn.position).magnitude; Quaternion t = Quaternion.Inverse(ft.rotation); Vector3 f = ft.rotation * ayakBurun[i]; f.y = 0; f.Normalize();
                Vector3 alt = Vector3.down * bilek0[i]; adUT[i] = t * (alt - f * (AD_TOPUK_BOY * adBoy)); adUB[i] = t * (alt + f * (AD_BURUN_BOY * adBoy)); adUp[i] = t * Vector3.up;
            }
            adKur = true;
        }
        // Geniş basışta bacak yetsin diye leğen birkaç cm iner (SmacYuklen uygular: kol temastan önce yeni gövdeye göre çözülür).
        float adCok; const float AD_COK = .13f, AD_COK_BURUN = 10f, AD_ARA = .18f;
        float AdimCokmesi() { return adCok; }
        void AdimSifirla() { adCok = 0; adM[0] = adM[1] = 3; adO[0] = adO[1] = Vector3.zero; }

        void AdimBas(Athlete o, Match M, float dt)
        {
            if (hakem || !adKur || model == null || kBacak == null || kBacak[2] == null || kBacak[5] == null) return;
            Vector3 kok = transform.position; float git = Yatay(kok - adKok); adKok = kok; if (dt > .1f || git > .35f) AdimSifirla(); if (dt <= 0) return; adHiz = Mathf.Lerp(adHiz, Mathf.Min(8, git / dt), 1 - Mathf.Exp(-dt / .04f));
            bool acik = M != null && M.s != null && !M.matchDone && o.svAnim == null && (sevT < 0 || !sevDongu && o.yuru) && dansO == null; if (!acik && adM[0] == 3 && adM[1] == 3) { adCok = Mathf.MoveTowards(adCok, 0, dt * .4f); return; }
            float cok = 0; Vector3 ri = yaw.right, fw = yaw.forward; ri.y = fw.y = 0;
            for (int i = 0; i < 2; i++)
            {
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; Vector3 D = ft.position, H = th.position; Quaternion R = ft.rotation;
                float ty = D.y + (R * adUT[i]).y, by = D.y + (R * adUB[i]).y, hD = Mathf.Min(ty, by), uz = AD_UZAK * adBoy;
                Vector3 v = (D - adD0[i]) / dt; float dik = v.y; v.y = 0; adD0[i] = D; bool yerde = hD < AD_YERDE || hD < AD_ASILI && Mathf.Abs(dik) < .3f && v.sqrMagnitude < 2.25f;   // birkaç cm yukarıda asılı duran ayak da basıyor sayılır
                if (adM[i] == 3 || v.sqrMagnitude > 144) v = Vector3.zero; adV[i] = Vector3.Lerp(adV[i], yerde ? v : Vector3.zero, 1 - Mathf.Exp(-dt / (yerde ? .025f : .2f)));   // klipteki ayağın yerde sürünme hızı
                if (adM[i] == 3) { if (!acik) continue; adSon[i] = R; adO[i] = Vector3.zero; if (yerde) AdimYere(i, D, R); else { adM[i] = 0; adQ[i] = R; adS[i] = 1; adL[i] = 0; adA[i] = D; } }
                bool oteki = adM[1 - i] == 2 && adU[1 - i] < .55f;
                Vector3 A = D; Quaternion Q = R;
                if (adM[i] == 1)
                {
                    Vector3 F = AdimAyak(i, 0, adR[i]); float e = Yatay(D - F), don = Mathf.Abs(Mathf.DeltaAngle(AdimYon(i, R), AdimYon(i, adR[i])));
                    float pit = Mathf.Clamp(Mathf.Asin(Mathf.Clamp((ty - by) / ((AD_TOPUK_BOY + AD_BURUN_BOY) * adBoy), -1, 1)) * Mathf.Rad2Deg, AD_TOPUK, AD_BURUN), ger = AD_GERGIN * adBoy; if (hD > .01f) pit = Mathf.Max(pit, 0);
                    if (smE == 0 && dusJ < .02f) { Vector3 b0 = AdimAyak(i, AD_COK_BURUN, adR[i]) - H; float yat = Yatay(b0); if (yat < .8f * ger) cok = Mathf.Max(cok, adCok - b0.y - Mathf.Sqrt(ger * ger - yat * yat)); }
                    bool kop = false; while ((AdimAyak(i, pit, adR[i]) - H).magnitude > ger) { pit = pit < 0 ? 0 : pit + 4; if (pit > AD_BURUN) { pit = AD_BURUN; kop = true; break; } }
                    bool yeni = adYw[i] >= 1; if (yeni) kop = false; else adB[i] = Mathf.MoveTowards(adB[i], pit, 600 * dt); if (!yeni && !kop && (AdimAyak(i, adB[i], adR[i]) - H).magnitude > adBoy) adB[i] = pit;
                    AdimBasili(i, out A, out Q);
                    if (hD > AD_KALK && !yerde) { adM[i] = 0; adO[i] = A - D; adQ[i] = Q; adS[i] = 0; adL[i] = 0; }
                    else if (!yeni && (kop && Yatay(AdimErisim(i, D, H, adV[i] * .07f) - A) > .05f || (e > uz || don > AD_DON || adYl[i] > AD_YAN_MAX || !acik && e > .02f) && (!oteki || e > 1.6f * uz))) { AdimBasla(i, A, Q, AdimSure(D, A));
                    }
                    else if (!acik) { adM[i] = 3; }
                }
                if (adM[i] == 0)
                {
                    adO[i] *= Mathf.Exp(-dt / .07f); adO[i].y *= Mathf.Exp(-dt / .045f); adS[i] = Mathf.Min(1, adS[i] + dt / .1f); if (yerde && adL[i] <= 0) { adO[i].x = adA[i].x - D.x; adO[i].z = adA[i].z - D.z; } A = D + adO[i]; Q = Quaternion.Slerp(adQ[i], R, adS[i]); A.y = Mathf.Max(A.y, bilek0[i]);
                    // Klipte ayak yeri sıyırarak geçiyorsa (farkı kapatırken yerde sürünüyordu) hızına göre kaldırılır; klip basınca iner.
                    float taban = A.y + Mathf.Min((Q * adUT[i]).y, (Q * adUB[i]).y), hiz = Yatay(A - adA[i]) / dt, iste = yerde ? -Mathf.Max(0, taban) : Mathf.Max(0, Mathf.Min(AD_SIYIR * adBoy, .035f * hiz) - taban);   // yerin birkaç cm üstünde duran ayak iner, ışınlanmaz
                    adL[i] = Mathf.MoveTowards(adL[i], iste, dt * (iste > adL[i] ? 1.6f : 1.3f)); A.y = Mathf.Max(A.y + adL[i], 0);
                    if (yerde && taban + adL[i] < .014f) { if (Yatay(adO[i]) > .5f * uz) AdimBasla(i, A, Q, AdimSure(D, A) * .6f); else { AdimYere(i, A, Q); } }
                    else if (!acik && Yatay(adO[i]) < .01f) adM[i] = 3;
                }
                if (adM[i] == 2)
                {   // kalkar, taşınır, basar: hedef klipteki ayağın basış anındaki yeri + gövdenin gidişine göre biraz önü
                    adU[i] = Mathf.Min(1, adU[i] + dt / adS[i]); float u = adU[i], kal = (1 - u) * adS[i]; Vector3 on = adV[i] * (kal + (acik ? .07f : 0)); float m = on.magnitude; if (m > .8f * uz) on *= .8f * uz / m;
                    Vector3 h = D + on; h.y = Mathf.Max(bilek0[i], yerde ? 0 : D.y);
                    if (yerde) { h = AdimErisim(i, h, H, on); if (u >= .74f && adSab[i]) h = adHed[i]; else adSab[i] = u >= .74f; } else adSab[i] = false;   // son bölümde yer artık seçildi: ayak dünyada duran noktaya iner
                    if (!adU0[i]) h = Vector3.Lerp(h, adHed[i], Mathf.Exp(-dt / .03f)); adHed[i] = h;
                    float s = Yum((u - .11f) / .8f), yol = Yatay(h - adA0[i]);
                    if (adU0[i]) { adU0[i] = false; adOf[i] = adA0[i] - h; } A = Vector3.Lerp(adA0[i], h + adOf[i] * (1 - s), Yum(u / .4f)); A.y = Mathf.Max(Mathf.Lerp(adA0[i].y, h.y, u) + Mathf.Min(AD_YUK * adBoy, .035f + .3f * yol) * Mathf.Sin(Mathf.PI * u), bilek0[i]); Q = Quaternion.Slerp(adQ[i], R, s);
                    {   // taşınan ayak basan bacağın yanından geçer, içinden değil
                        Vector3 w = A - adA[1 - i]; w.y = 0; float la = Vector3.Dot(w, ri) * (i == 0 ? -1 : 1), il = Vector3.Dot(w, fw), ar = AD_ARA * adBoy, ek = ar * ar > il * il ? Mathf.Sqrt(ar * ar - il * il) - la : 0;
                        if (ek > 0) A += ri * ((i == 0 ? -1 : 1) * Mathf.Min(ek, ar) * Mathf.Sin(Mathf.PI * u));
                    }
                    if (u >= 1) { if (hD > AD_KALK && !yerde) { adM[i] = 0; adO[i] = A - D; adQ[i] = Q; adS[i] = 0; adL[i] = 0; } else { AdimYere(i, A, Q); } }
                }
                adA[i] = A; if (adM[i] == 3 || (adM[i] == 1 || Mathf.Abs(Diz(H, D, kn.position) - adDz[i]) < AD_DIZ_HIZ * dt) && (A - D).sqrMagnitude < 1e-8f && Quaternion.Angle(Q, R) < .15f && Quaternion.Angle(Q, adSon[i]) < 8) { adSon[i] = Q; adYw[i] *= Mathf.Exp(-dt / .05f); adBs[i] = adB[i]; adDz[i] = Diz(H, D, kn.position); continue; }
                Vector3 kut = kn.position - (H + D) * .5f; if (kut.sqrMagnitude < 1e-6f) kut = yaw.forward; if (adM[i] != 1) { A = DizSinir(i, H, A, (kn.position - H).magnitude, (D - kn.position).magnitude, dt); adA[i] = A; } IK(th, kn, ft, BacakBoy(H, A, adBoy), kut);
                float one, yan; AdimBilek(i, Q, kn.position - ft.position, out one, out yan);
                if (adM[i] == 1)
                {   adYl[i] = Mathf.Abs(yan);   // baldır ayağın üstünden öne yatınca topuk kalkar
                    if (one > AD_BILEK && adB[i] < AD_BURUN) { adB[i] = Mathf.Max(adB[i], Mathf.Min(Mathf.Min(AD_BURUN, Mathf.Max(0, adB[i]) + one - AD_BILEK), adBs[i] + (adYw[i] < 1 ? 100000 * dt : 0))); AdimBasili(i, out A, out Q); adA[i] = A; IK(th, kn, ft, BacakBoy(H, A, adBoy), kut); }
                }
                else
                {   // havada ayak baldırla döner: bilek ne öne ne yana sınırını aşar
                    float alt = Mathf.Min((Q * adUT[i]).y, (Q * adUB[i]).y); Vector3 f = (Q * (adUB[i] - adUT[i])).normalized; float yl = adYl[i] = Mathf.Max(AD_YAN, adYl[i] - 420 * dt); if (Mathf.Abs(yan) > yl) Q = Quaternion.AngleAxis(-(yan - Mathf.Sign(yan) * yl), f) * Q;
                    float fz = one > AD_BILEK ? one - AD_BILEK : one < -AD_UC ? one + AD_UC : 0; if (fz != 0) Q = Quaternion.AngleAxis(fz, Vector3.Cross(Q * adUp[i], f)) * Q;
                    Q = Quaternion.RotateTowards(adSon[i], Q, AD_AYAK_HIZ * dt); alt -= Mathf.Min((Q * adUT[i]).y, (Q * adUB[i]).y); if (alt > .003f) { A.y += alt; adA[i] = A; IK(th, kn, ft, BacakBoy(H, A, adBoy), kut); }   // burun aşağı dönünce yere değmesin
                }
                adYw[i] *= Mathf.Exp(-dt / .05f); adBs[i] = adB[i]; ft.rotation = adSon[i] = Q; adDz[i] = Diz(H, ft.position, kn.position);
            }
            cok = Mathf.Clamp(cok, 0, AD_COK * adBoy); adCok = Mathf.Lerp(adCok, cok, 1 - Mathf.Exp(-dt * (cok > adCok ? 26 : 9))); if (adCok < .0005f && cok == 0) adCok = 0;
        }
        // Diz kare başına insan hızından çok dönmez (havadaki bacak): ayak biraz geride kalır, yere girmez.
        static float Diz(Vector3 H, Vector3 A, Vector3 k) { return Vector3.Angle(k - H, A - k); }
        Vector3 DizSinir(int i, Vector3 H, Vector3 A, float a, float b, float dt)
        {
            Vector3 d = A - H; float n = d.magnitude; if (n < 1e-4f) return A; float f = 180 - Mathf.Acos(Mathf.Clamp((a * a + b * b - n * n) / (2 * a * b), -1, 1)) * Mathf.Rad2Deg, g = Mathf.Clamp(f, adDz[i] - AD_DIZ_HIZ * dt, adDz[i] + AD_DIZ_HIZ * dt); if (Mathf.Abs(f - g) < .1f) return A;
            float r = Mathf.Sqrt(a * a + b * b + 2 * a * b * Mathf.Cos(g * Mathf.Deg2Rad)), q = Yatay(d);
            if (g > f || q < .03f || r <= -d.y) { Vector3 y = H + d * (r / n); y.y = Mathf.Max(y.y, Mathf.Min(A.y, bilek0[i])); return y; }
            float o = Mathf.Sqrt(r * r - d.y * d.y) / q; return new Vector3(H.x + d.x * o, A.y, H.z + d.z * o);   // yükseklik korunur, ayak yatayda geride kalır

        }
        // Ayak yere basar: önce değen uç (topuk ya da burun) olduğu yerde kalır.
        void AdimYere(int i, Vector3 A, Quaternion Q)
        {
            adM[i] = 1; Vector3 t = A + Q * adUT[i], b = A + Q * adUB[i]; adR[i] = Quaternion.FromToRotation(Q * adUp[i], Vector3.up) * Q;
            Vector3 f = adR[i] * (adUB[i] - adUT[i]); float p = Mathf.Asin(Mathf.Clamp((t.y - b.y) / f.magnitude, -1, 1)) * Mathf.Rad2Deg; adB[i] = Mathf.Clamp(p, AD_TOPUK, AD_BURUN);
            if (p < 0) { t.y = 0; adH[i] = t; adT[i] = t + f; } else { b.y = 0; adT[i] = b; adH[i] = b - f; } adO[i] = Vector3.zero;
            Quaternion d = AdimDon(i, adB[i], adR[i]); adYp[i] = A - AdimAyak(i, adB[i], adR[i]); adYq[i] = Q * Quaternion.Inverse(d); adYw[i] = 1; adBs[i] = adB[i]; adYl[i] = 0;   // değdiği andaki pozdan düz basışa yumuşak geçer
        }
        void AdimBasili(int i, out Vector3 A, out Quaternion Q)
        {
            A = AdimAyak(i, adB[i], adR[i]); Q = AdimDon(i, adB[i], adR[i]); if (adYw[i] > .01f) { A += adYp[i] * adYw[i]; Q = Quaternion.Slerp(Quaternion.identity, adYq[i], adYw[i]) * Q; }
        }
        // Basılacak yer bacağın yetiştiği daireye çekilir (leğen en çok AD_COK iner): yetişmeyen yere basmaya çalışan ayak yerinde tepinirdi.
        Vector3 AdimErisim(int i, Vector3 h, Vector3 H, Vector3 on)
        {
            float g = AD_GERGIN * adBoy, dy = H.y + adCok - AD_COK * adBoy - bilek0[i] - .02f, r = .96f * Mathf.Sqrt(Mathf.Max(.04f * adBoy * adBoy, g * g - dy * dy)); Vector3 m = H + on * .5f, d = h - m; d.y = 0; float n = d.magnitude;
            if (n > r) { d *= r / n; h.x = m.x + d.x; h.z = m.z + d.z; } return h;
        }
        // Uzun adım uzun sürer: koşuda bacak öne savrulurken ayak ışınlanmaz.
        float AdimSure(Vector3 D, Vector3 A) { return Mathf.Clamp(AD_SURE - .03f + .1f * (Yatay(D - A) + adHiz * .2f), AD_SURE, AD_SURE_MAX); }
        void AdimBasla(int i, Vector3 A, Quaternion Q, float sure) { adM[i] = 2; adU[i] = 0; adSab[i] = false; adU0[i] = true; adS[i] = sure; adA0[i] = A; adQ[i] = Q; }
        // Basılı ayağın bileği: b > 0 parmak ucunda (topuk kalkık), b < 0 topukta.
        Quaternion AdimDon(int i, float b, Quaternion duz) { Vector3 f = duz * (adUB[i] - adUT[i]); f.y = 0; return Quaternion.AngleAxis(b, Vector3.Cross(Vector3.up, f.normalized)) * duz; }
        Vector3 AdimAyak(int i, float b, Quaternion duz) { Quaternion q = AdimDon(i, b, duz); return b >= 0 ? adT[i] - q * adUB[i] : adH[i] - q * adUT[i]; }
        // Baldırın ayağa göre yatışı: on + öne (ayak ucu yukarı bükülür), yan + ayağın sağına.
        void AdimBilek(int i, Quaternion q, Vector3 baldir, out float on, out float yan)
        {
            Vector3 u = q * adUp[i], f = (q * (adUB[i] - adUT[i])).normalized, r = Vector3.Cross(u, f); float d = Vector3.Dot(baldir, u);
            on = Mathf.Atan2(Vector3.Dot(baldir, f), d) * Mathf.Rad2Deg; yan = Mathf.Atan2(Vector3.Dot(baldir, r), d) * Mathf.Rad2Deg;
        }
        float AdimYon(int i, Quaternion q) { Vector3 f = q * ayakBurun[i]; return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; }
    }
}
