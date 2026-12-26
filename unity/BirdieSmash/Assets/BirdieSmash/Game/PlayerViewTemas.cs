// Omuz altı vuruşta temas (2026-12-26, yasin: "vuruş yapılan anlarda ... hangisi anatomik uygunsa o şekilde vurmalı"). Kural oyuncuyu topun
// hep aynı yanına koyar (~.45 m yanda, .25 m önde), kliplerde ise raket temasta .8–1,5 m önde: alçak, file, drive ve blok vuruşlarında
// raket kafası topu .7–1,1 m ile ıskalıyordu (bot maçı ortancası), çünkü yalnız el öteleniyor ve gövdenin içine giremiyordu. Burada
// el ile raket yönü birlikte çözülür (UstTemas'ın alt karşılığı): raket kafası topa oturur; el topun üstünde, gövde ve bacakların
// dışında; bilek ön kolla küçük açıda; çözüm klibin kendi eline ve raket yönüne en yakın olandır, yani vuruş ailesi okunur kalır.
// Kurallar ve topun yolu Core'da, değişmez.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        const float ALT_KALCA = .24f, ALT_DIZ = .45f, ALT_ACIK = .86f, ALT_GOVDE = .2f, ALT_EGIM = 34f;   // m, kol+raket boyunun oranı, gövde yarıçapı (m), °
        Vector3 altEl; bool altVar2, bilekAlt; float altRo, bilekAz = 0, bilekCok = 90;

        // Yer açma: raket (el → kafa ~1 m) koldan uzun olduğundan .25 m öndeki topa kırılmadan yetişemez; gerçek oyuncu son adımını topun
        // gerisinde bırakır. Figür hazırlıkta klibin temas uzaklığının YER_PAY'ı kadar geride kalır (en çok YER_MAX, YER_HIZ m/sn ile; ayak
        // kilidi adımı yere basar), vuruştan sonra yerine döner. Yalnız görünüm: Core'daki konum, menzil ve koşu aynı. yerAc: geriye, yerYan: raket yanına (m).
        const float YER_PAY = .8f, YER_MAX = .5f, YER_HIZ = 1.6f, YER_ONCE = .45f, RTH_ALTINA = .45f; float yerAc, yerYan;
        void YerAc(Athlete o, Match M, float dt)
        {
            string clip = o.prepA > .08f ? o.prepClip : null;
            float istek = 0, yan = 0; if (hakem || kafa == null || dt <= 0) return;
            if (o.sw > 0) { if (o.sw > .5f) { istek = yerAc; yan = yerYan; } }
            else if (o.svAnim != null || M.s == null && !M.between && M.server == Kim && o.svClip != null)
            {   // servis: top gövdenin baktığı yönde önünde kalır (çapraz kutuya dönünce omuzun yanına kaçıyordu); backhand serviste biraz solda
                float a = o.servisDon * Mathf.Deg2Rad, y = o.svClip == "serve_bh" || o.svClip == "serve_flick" ? SERVIS_YAN : -SERVIS_YAN;
                istek = SERVIS_ON * Mathf.Cos(a) + y * Mathf.Sin(a) - .45f; yan = -SERVIS_ON * Mathf.Sin(a) + y * Mathf.Cos(a);
            }
            else if (clip != null && Match.CLIP_HIT.ContainsKey(clip) && !UstVurus(clip) && !Match.BhUst(clip) && !clip.StartsWith("serve") && M.s != null && !M.s.dead && M.s.from != Kim)
            {
                Vector3? v = KafaVurusta(clip); float m = isMe ? 1 : -1, on = float.NaN;
                if (M.icpt != null && M.icpt.who == Kim && !float.IsNaN(o.prepT) && o.prepT < YER_ONCE) on = o.prepT > 0 && !isMe ? (o.y + o.svy * o.prepT * .5f - M.icpt.y) * m : (o.y - M.s.y) * m;
                if (v.HasValue && !float.IsNaN(on)) istek = Mathf.Clamp(v.Value.z * YER_PAY - on, 0, YER_MAX);
            }
            else if (clip == "rth" && M.s != null && !M.s.dead && M.s.from != Kim && M.icpt != null && M.icpt.who == Kim && !float.IsNaN(o.prepT) && o.prepT < YER_ONCE)
            {   // baş arkasından: gövde topun altına kayar (gerçekte sola sıçranır), kol başın üstünden yetişir
                float yb = ((o.prepT > 0 ? M.icpt.x : M.s.x) - o.x - o.svx * Mathf.Max(0, o.prepT) * .5f) * (isMe ? o.el : -o.el); yan = Mathf.Clamp(yb + RTH_ALTINA, -YER_MAX, 0);
            }
            yerAc = Mathf.MoveTowards(yerAc, istek, dt * YER_HIZ); yerYan = Mathf.MoveTowards(yerYan, yan, dt * YER_HIZ);
        }

        // Servis teması: top elden çıktığı yerden (Core/ServisAt) raketle buluşur; eskiden raket kafası topun .8 m solundaydı.
        const float SERVIS_ON = .9f, SERVIS_YAN = .2f, SERVIS_GIR = .16f, SERVIS_ALT = .1f;   // backhand servis: raket kafası topa alttan değer (merkezden .1 m), el omuzun altında kalır
        Vector3 ServisTemasi(Athlete o) { float z = o.svClip == "serve_bh" ? Match.SERVIS["kisa"].z : o.svClip == "serve_flick" ? Match.SERVIS["flick"].z : Match.SERVIS["yuksek"].z + SERVIS_ALT; return KW(o.x, o.y + (isMe ? -.45f : .45f), z - SERVIS_ALT); }

        // Boyun sınırı: baş gövdeye göre en çok BOYUN_MAX° yatar (insan boynu geriye ~60–70°, yana ~45°). Baş üstü backhand kliplerinde baş
        // gövdeden 83–85° geriye kırılıyordu; bakış katmanı da başı dünyaya göre sınırladığından eğik gövdede bunu görmüyordu.
        const float BOYUN_MAX = 52f; public float TaniBoyun;
        void BoyunSinir()
        {
            TaniBoyun = 0; if (kHead == null || bakEksen == null || kHip == null) return; if (kKol == null) ZincirKur(); if (kKol[0] == null || kKol[3] == null) return;
            Vector3 g = ((kKol[0].position + kKol[3].position) * .5f - kHip.position).normalized, b = bakEksen.up; float a = Vector3.Angle(g, b); TaniBoyun = a; if (a <= BOYUN_MAX) return;
            Vector3 ek = Vector3.Cross(b, g); if (ek.sqrMagnitude > 1e-8f) kHead.rotation = Quaternion.AngleAxis(a - BOYUN_MAX, ek.normalized) * kHead.rotation;
        }

        // Kalça payı: top uzaksa gövde ona kayar, dibindeyse geri çekilip yer açar; alçak topta dizler kırılır (ayaklar AyakKilit'te yerinde).
        Vector3 AltKalca(Vector3 hedef, float w)
        {
            Transform S = kKol[3], E = kKol[4], H = kKol[5]; float boy = (E.position - S.position).magnitude + (H.position - E.position).magnitude + (kafa.position - H.position).magnitude;
            Vector3 d = hedef - S.position; float n = d.magnitude; if (n < 1e-3f) return Vector3.zero;
            Vector3 k = d * ((n - boy * ALT_ACIK) / n), y = new Vector3(k.x, 0, k.z); if (y.magnitude > UZAN_KALCA_MAX) y = y.normalized * UZAN_KALCA_MAX;
            float cok = Mathf.Clamp((S.position.y - hedef.y - ALT_DIZ) * .5f, 0, ALT_KALCA);   // omuzdan ALT_DIZ'den alçak top: yarısı dizden
            return (y - Vector3.up * cok) * w;
        }
        // Ön kol ile raket arasında bileğin izin verdiği en küçük ve en büyük açı (°): raket elde sabit açıyla durduğundan kolla aynı doğruya
        // gelemez; çözüm bu aralıkta aranır, yoksa BilekAnatomi eli sonradan döndürüp raketi toptan ayırır. Tutuş model başına sabit, bir kez.
        void BilekAralik()
        {
            bilekAlt = true; if (!parmakKuruldu) ParmakKur(); Transform h = kKol[5], ix = kParmak != null ? kParmak[4] : null, pk = kParmak != null ? kParmak[5] : null, md = kParmak != null ? kParmak[6] : null, m3 = kParmak != null ? kParmak[7] : null;
            if (h == null || ix == null || pk == null || md == null || m3 == null) return;
            Vector3 dh = (md.position - h.position).normalized, k = Vector3.ProjectOnPlane(ix.position - pk.position, dh).normalized, n = Vector3.Cross(dh, k); if (Vector3.Dot(Vector3.ProjectOnPlane(m3.position - md.position, dh), n) < 0) n = -n;
            Vector3 r = (kafa.position - h.position).normalized; bilekAz = 180; bilekCok = 0;
            for (int i = 0; i <= 10; i++) for (int j = 0; j <= 5; j++)
            {
                float fl = Mathf.Lerp(-BILEK_GERI, BILEK_BUK, i / 10f) * Mathf.Deg2Rad, rd = Mathf.Lerp(-BILEK_ULN, BILEK_RAD, j / 5f) * Mathf.Deg2Rad;
                float a = Vector3.Angle((dh - k * Mathf.Tan(rd) - n * Mathf.Tan(fl)).normalized, r); bilekAz = Mathf.Min(bilekAz, a); bilekCok = Mathf.Max(bilekCok, a);
            }
        }
        // Noktanın gövde kapsülüne (kalça → boyun dibi) giren payı (m).
        float GovdeGir(Vector3 p, Vector3 a, Vector3 b, float r) { Vector3 ab = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-5f, ab.sqrMagnitude)); return Mathf.Max(0, r - (p - a - ab * t).magnitude); }

        void AltTemas()
        {
            Transform S = kKol[3], E = kKol[4], H = kKol[5]; float w = uzanW; Vector3 T = uzanHedef, up = yaw.up, ri = yaw.right, fw = yaw.forward;
            float la = (E.position - S.position).magnitude, lb = (H.position - E.position).magnitude, A = la + lb, L = (kafa.position - H.position).magnitude; if (L < 1e-4f) return;
            if (kOmurga.Count > 0)
            {   // omurga: yalnız kol ve raket açıkken yetişmeyen kadar topa eğilir
                Vector3 g = kOmurga[0].position, a = S.position - g; float eks = (T - S.position).magnitude - (A + L) * .97f;
                if (eks > .005f)
                {
                    Vector3 b = a + (T - S.position).normalized * eks, ek = Vector3.Cross(a, b); float th = Mathf.Min(Vector3.Angle(a, b), ALT_EGIM) * w;
                    if (ek.sqrMagnitude > 1e-8f && th > .01f) { int n = Mathf.Min(2, kOmurga.Count); for (int i = 0; i < n; i++) kOmurga[i].rotation = Quaternion.AngleAxis(th / n, ek.normalized) * kOmurga[i].rotation; }
                }
            }
            Vector3 s0 = S.position, h0 = H.position, r0 = (kafa.position - h0) / L, d = T - s0; float n0 = d.magnitude; if (n0 < 1e-3f) return; Vector3 u = d / n0;
            Vector3 kut0 = Vector3.ProjectOnPlane(E.position - s0, (h0 - s0).normalized); kut0 = kut0.sqrMagnitude > 1e-6f ? kut0.normalized : (ri - up).normalized;
            if (!basKuruldu) BasKur(); float olc = kHead != null ? kHead.lossyScale.x : 1, R = basR * olc; Vector3 mc = kHead != null ? kHead.TransformPoint(basYerel) : s0;
            Vector3 ga = kHip != null ? kHip.position : s0 - up * .5f, gb = kOmurga.Count > 0 ? kOmurga[kOmurga.Count - 1].position : s0; float yer = transform.position.y;
            Vector3 e1 = Vector3.ProjectOnPlane(up, u); e1 = e1.sqrMagnitude > 1e-6f ? e1.normalized : Vector3.ProjectOnPlane(fw, u).normalized; Vector3 e2 = Vector3.Cross(u, e1), eniyi = s0 + u * Mathf.Min(n0, A * .985f); float enk = float.MaxValue;
            if (!bilekAlt) BilekAralik();
            bool servisBh = cur == "serve_bh" || cur == "serve_flick"; float elUst = s0.y - .06f;
            bool yakin = altVar2 && (w < .999f || cur.StartsWith("serve"));
            if (n0 < (A + L) * .985f)
                for (int i = 0; i < 10; i++)
                {
                    float a = A * (.985f - .065f * i), x = (n0 * n0 + a * a - L * L) / (2 * n0), y2 = a * a - x * x; if (y2 < 0) continue; float y = Mathf.Sqrt(y2);
                    for (int k = 0; k < 20; k++)
                    {
                        float fi = k * Mathf.PI / 10; Vector3 h = s0 + u * x + (e1 * Mathf.Cos(fi) + e2 * Mathf.Sin(fi)) * y, hr = (T - h) / L, dir = DirsekYeri(s0, h, la, lb, kut0), on = (h - dir).normalized;
                        float bil = Vector3.Angle(on, hr);
                        float g = GovdeGir(h, ga, gb, ALT_GOVDE + .04f) + GovdeGir((h + dir) * .5f, ga, gb, ALT_GOVDE) + GovdeGir(h + hr * (L * .35f), ga, gb, ALT_GOVDE) + GovdeGir(h + hr * (L * .65f), ga, gb, ALT_GOVDE)
                            + Mathf.Max(0, R + .06f - (h - mc).magnitude) + Mathf.Max(0, R + .04f - (h + hr * (L * .35f) - mc).magnitude);
                        float c = (1 - Vector3.Dot(hr, r0)) * .35f + (h - h0).magnitude * .45f + Mathf.Max(0, bil - 35 - bilekAz) * .01f + (Mathf.Max(0, bilekAz + 3 - bil) + Mathf.Max(0, bil - bilekCok + 10)) * .08f + 10 * g
                            + Mathf.Max(0, yer + .3f - h.y) * 6 + Mathf.Max(0, -Vector3.Dot(h - ga, fw)) * 2;   // el yere ve gövdenin arkasına inmez
                        if (servisBh) c += Mathf.Max(0, h.y - elUst) * 14 + Mathf.Max(0, .16f - Vector3.Dot(h - ga, fw)) * 8;   // el göğüs hizasında ve önde, raket kafası aşağı bakar
                        if (altVar2) c += (h - s0 - (ri * altEl.x + up * altEl.y + fw * altEl.z)).magnitude * (yakin ? .8f : .2f);   // önceki karenin çözümüne yakın kal
                        if (c < enk) { enk = c; eniyi = h; }
                    }
                }
            Vector3 hd = Vector3.Lerp(h0, eniyi, w), rd = Vector3.Slerp(r0, (T - eniyi).normalized, w).normalized; var rot = H.rotation;
            IK(S, E, H, hd, kut0); H.rotation = Quaternion.FromToRotation(r0, rd) * rot;
            {   // ön kol dönmesi: raket kendi ekseninde bileği insan sınırında tutan en az dönüş; kareden kareye sürekli
                var hr0 = H.rotation; float sec = 0, en = float.MaxValue;
                for (int i = -18; i <= 18; i++) { float ro = i * 7.5f; H.rotation = Quaternion.AngleAxis(ro, rd) * hr0; float c = BilekAsim(1) + Mathf.Abs(ro) * .15f + (altVar2 ? Mathf.Abs(ro - altRo) * .1f : 0); if (c < en) { en = c; sec = ro; } }
                H.rotation = Quaternion.AngleAxis(sec, rd) * hr0; altRo = sec;
            }
            Vector3 es = eniyi - s0; altEl = new Vector3(Vector3.Dot(es, ri), Vector3.Dot(es, up), Vector3.Dot(es, fw)); altVar2 = true;
            TaniUzanW = w; TaniBilek = Vector3.Angle(H.position - E.position, rd); TaniUzanSonra = (uzanHedef - kafa.position).magnitude;
        }
    }
}
