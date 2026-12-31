// Raket yüzü (2026-12-28, yasin: "topa temas noktası falan da daha doğru şekilde yapılmalı, uzun kısa servis ve tüm vuruşlarda").
// Raket kafasının yeri topa oturuyordu ama yüzü topa bakmıyordu: temas karesinde tellerin normali ile topun yön değişimi arası ortalama
// 60° idi (962 temas; vuruşa göre ortanca 40–79°), serviste raket topa 0,3 m/sn ile değiyordu. Gerçekte itiş tellere diktir:
// normal = topun çıkış hızı − geliş hızı. Elin yeri, sapın yönü ve ön kol dönmesi birlikte seçilir (ElCoz): yüz bu yöne bakar, bilek ve
// ön kol insan sınırında kalır. Yalnız görünüm: topun yolu, zamanı ve temas yeri Core'da.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        const float MANTAR = .0135f * 3.2f + .006f;   // mantar yarıçapı (ShuttleView.Rc) + tel payı: mantar telin önünde, içinde değil
        const float ONKOL_MAX = 88f;                  // ön kol dönmesi nötrden iki yana (°; AAOS 80–90)
        Vector3 yuzD, topHiz; Vector3 yuzYerel; Transform yuzKafa; public float TaniYuz;

        // Tel yüzeyinin dünya normali (kafanın en ince ekseni; kafa şekli değişse de eksen aynı).
        Vector3 YuzNormal()
        {
            if (yuzKafa != kafa)
            {
                yuzKafa = kafa; yuzYerel = Vector3.forward; var mf = kafa.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null) { Vector3 b = mf.sharedMesh.bounds.size; yuzYerel = b.x < b.y && b.x < b.z ? Vector3.right : b.y < b.z ? Vector3.up : Vector3.forward; }
            }
            return kafa.TransformDirection(yuzYerel).normalized;
        }
        Vector3 HizW(Shuttle s) { return KW(s.vx, s.vy, s.vz) - KW(0, 0, 0); }
        // Vuruş ailesinin beklenen çıkış hızı (temastan önce; temasta gerçek hız gelir): fileye doğru, m/sn ve °.
        Vector3 BeklenenHiz(string c)
        {
            float v = 12, a = 50;
            if (c == "clear" || c == "bh_over" || c == "bh_arka_clear") { v = 28; a = 32; }
            else if (c == "smash" || c == "jump" || c == "rth" || c == "bh_arka_smash") { v = 50; a = -8; }
            else if (c == "drop" || c == "bh_drop" || c == "bh_arka_drop") { v = 14; a = 8; }
            else if (c == "drive" || c == "bh_drive") { v = 28; a = 8; }
            else if (c == "kill" || c == "bh_kill") { v = 32; a = -14; }
            else if (c != null && (c.StartsWith("block") || c.StartsWith("bh_block"))) { v = 10; a = 28; }
            Vector3 on = (KW(0, isMe ? -1 : 1, 0) - KW(0, 0, 0)).normalized; return on * (v * Mathf.Cos(a * Mathf.Deg2Rad)) + Vector3.up * (v * Mathf.Sin(a * Mathf.Deg2Rad));
        }
        Vector3 ServisYonu(Athlete o, Match M)
        {
            var b = M.serveBox; string t = o.svClip == "serve_bh" ? "kisa" : o.svClip == "serve_flick" ? "flick" : "yuksek";
            Vector3 d = KW((b.x0 + b.x1) * .5f, (b.y0 + b.y1) * .5f, 0) - KW(o.x, o.y, 0); d.y = 0; d.Normalize(); float a = Match.SERVIS[t].aci; return d * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a);
        }
        // Yüzün istenen yöne açısı (°, telin iki yüzü bir) — n: dünya normali.
        float YuzAci(Vector3 n) { return Mathf.Acos(Mathf.Clamp01(Mathf.Abs(Vector3.Dot(n, yuzD)))) * Mathf.Rad2Deg; }
        // El çözümü (pozu değiştirmeden, yalnız vektör): sap hr yönündeyken raketin kendi ekseninde en iyi dönüşü. Ceza: yüz açısı, bileğin ve ön
        // kolun insan sınırını aşması, önceki kareden uzaklık. on: dirsek → el, ust: dirsek → omuz (birim); f: tel normalinin yönü.
        Vector3 elR, elF, elDh, elK, elN; bool elParmak; float elRk, elRn, elRd, elFk, elFn, elFd, elGk, elGn, elGd;
        const int EL_ADIM = 24; const float YUZ_PAY = .02f; float elTaraf;   // topa bakan yüz: + avuç (forehand), − el sırtı (backhand); 0 = fark etmez
        static readonly float GERI_T = Mathf.Tan((-BILEK_GERI + 4) * Mathf.Deg2Rad), BUK_T = Mathf.Tan((BILEK_BUK - 4) * Mathf.Deg2Rad), ULN_T = Mathf.Tan((-BILEK_ULN + 3) * Mathf.Deg2Rad), RAD_T = Mathf.Tan((BILEK_RAD - 3) * Mathf.Deg2Rad);
        static readonly float[] EL_C = new float[EL_ADIM], EL_S = new float[EL_ADIM];
        // Backhand vuruşta top elin sırtı yönündeki yüzle, forehandde avuç içi yönündekiyle karşılanır.
        static bool ElSirti(string c) { return c != null && (c.StartsWith("bh_") || c == "serve_bh" || c == "serve_flick" || c == "block_govde"); }
        void ElKur()
        {
            if (!parmakKuruldu) ParmakKur(); if (EL_C[0] == 0) for (int i = 0; i < EL_ADIM; i++) { float a = i * 2 * Mathf.PI / EL_ADIM; EL_C[i] = Mathf.Cos(a); EL_S[i] = Mathf.Sin(a); }
            Transform h = kKol[5]; var q = Quaternion.Inverse(h.rotation); elR = (q * (kafa.position - h.position)).normalized; elF = Vector3.ProjectOnPlane(q * YuzNormal(), elR).normalized; elTaraf = 0;
            Transform ix = kParmak[4], pk = kParmak[5], md = kParmak[6], m3 = kParmak[7]; elParmak = ix != null && pk != null && md != null && m3 != null; if (!elParmak) return;
            elDh = (q * (md.position - h.position)).normalized; elK = Vector3.ProjectOnPlane(q * (ix.position - pk.position), elDh).normalized; elN = Vector3.Cross(elDh, elK); if (Vector3.Dot(q * (m3.position - md.position), elN) < 0) elN = -elN;
            Vector3 gL = Vector3.Cross(elR, elF); elRk = Vector3.Dot(elR, elK); elRn = Vector3.Dot(elR, elN); elRd = Vector3.Dot(elR, elDh); elFk = Vector3.Dot(elF, elK); elFn = Vector3.Dot(elF, elN); elFd = Vector3.Dot(elF, elDh); elGk = Vector3.Dot(gL, elK); elGn = Vector3.Dot(gL, elN); elGd = Vector3.Dot(gL, elDh);
            elTaraf = (elFn < 0 ? -1 : 1) * (ElSirti(cur) ? -1 : 1);
        }
        static float Asan(float a, float az, float cok) { return a < az ? az - a : a > cok ? a - cok : 0; }
        float ElCoz(Vector3 on, Vector3 ust, Vector3 hr, Vector3 fOnce, float surek, float en, out Vector3 f)
        {
            Vector3 p = yuzD - hr * Vector3.Dot(yuzD, hr); float pl = p.magnitude; p = pl > 1e-3f ? p / pl : Vector3.ProjectOnPlane(yaw.right, hr).normalized; Vector3 q = Vector3.Cross(hr, p);
            Vector3 u = ust - on * Vector3.Dot(ust, on); float ul = u.magnitude, onMax = ONKOL_MAX + 70 * (1 - ul); f = p; bool oldu = false; float a0 = Vector3.Dot(on, hr);
            for (int i = 0; i < EL_ADIM; i++)
            {
                Vector3 fw = p * EL_C[i] + q * EL_S[i]; float ku = EL_C[i] * pl, c = Mathf.Acos(Mathf.Clamp(elTaraf == 0 ? Mathf.Abs(ku) : ku * elTaraf, -1, 1)) * 57.3f * YUZ_PAY + surek * (1 - Vector3.Dot(fw, fOnce)); if (c >= en) continue;
                if (elParmak)
                {
                    Vector3 gw = Vector3.Cross(hr, fw); float b0 = Vector3.Dot(on, fw), c0 = Vector3.Dot(on, gw), x = a0 * elRk + b0 * elFk + c0 * elGk, y = a0 * elRn + b0 * elFn + c0 * elGn, z = a0 * elRd + b0 * elFd + c0 * elGd;
                    if (z <= 0 || -y < z * GERI_T || -y > z * BUK_T || -x < z * ULN_T || -x > z * RAD_T) c += (Asan(Mathf.Atan2(-y, z) * 57.3f, -BILEK_GERI + 4, BILEK_BUK - 4) + Asan(Mathf.Atan2(-x, z) * 57.3f, -BILEK_ULN + 3, BILEK_RAD - 3)) * .2f; if (c >= en) continue;
                    if (ul > .05f) { Vector3 k = hr * elRk + fw * elFk + gw * elGk; k -= on * Vector3.Dot(k, on); c += Mathf.Max(0, Vector3.Angle(k, u) - onMax) * .03f; }
                }
                if (c < en) { en = c; f = fw; oldu = true; }
            }
            return oldu ? en : float.MaxValue;   // en: aşılmaması gereken ceza; hiçbir dönüş altında kalmadıysa çözüm yok
        }
        // hr: sap, f: tel normali → elin dünya dönüşü.
        Quaternion ElDon(Vector3 hr, Vector3 f) { return Quaternion.LookRotation(hr, f) * Quaternion.Inverse(Quaternion.LookRotation(elR, elF)); }
        Vector3 YawYerel(Vector3 v) { return Quaternion.Inverse(yaw.rotation) * v; }
        // Dönmenin yarısı ön kol kemiğine: el tek başına dönünce bilek derisi burulur.
        void OnKolPay(Quaternion once)
        {
            Transform E = kKol[4], H = kKol[5]; var son = H.rotation; Vector3 a = (H.position - E.position).normalized; var f = son * Quaternion.Inverse(once);
            float t = 2 * Mathf.Atan2(f.x * a.x + f.y * a.y + f.z * a.z, f.w) * Mathf.Rad2Deg; t = Mathf.Repeat(t + 180, 360) - 180; if (Mathf.Abs(t) < .5f) return;
            var hp = H.position; E.rotation = Quaternion.AngleAxis(t * .5f, a) * E.rotation; H.rotation = son; H.position = hp;
        }
    }
}
