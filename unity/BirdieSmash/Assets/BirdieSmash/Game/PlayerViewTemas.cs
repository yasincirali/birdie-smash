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
        Vector3 altEl, altF; bool altVar2; float altDon; public float TaniYol;

        // Yer açma: raket (el → kafa ~1 m) koldan uzun olduğundan .25 m öndeki topa kırılmadan yetişemez; gerçek oyuncu son adımını topun
        // gerisinde bırakır. Figür hazırlıkta klibin temas uzaklığının YER_PAY'ı kadar geride kalır (en çok YER_MAX, YER_HIZ m/sn ile; ayak
        // kilidi adımı yere basar), vuruştan sonra yerine döner. Yalnız görünüm: Core'daki konum, menzil ve koşu aynı. yerAc: geriye, yerYan: raket yanına (m).
        const float YER_PAY = .8f, YER_MAX = .5f, YER_HIZ = 1.6f, YER_DON = .35f, YER_ONCE = .45f, YER_BOL = .15f, RTH_ALTINA = .45f; float yerAc, yerYan;
        void YerAc(Athlete o, Match M, float dt)
        {
            string clip = o.prepA > .08f ? o.prepClip : null;
            float istek = 0, yan = 0; if (hakem || kafa == null || dt <= 0) return;
            if (o.sw > 0) { if (o.sw > (sdVar ? SD_BIRAK : .5f)) { istek = yerAc; yan = yerYan; } }
            else if (o.svAnim != null || M.s == null && !M.between && M.server == Kim && o.svClip != null)
            {   // servis: bütün servisler aynı yerden (PlayerViewServis)
                ServisYeri(o, out istek, out yan);
            }
            else if (clip != null && Match.CLIP_HIT.ContainsKey(clip) && !UstVurus(clip) && !Match.BhUst(clip) && !clip.StartsWith("serve") && M.s != null && !M.s.dead && M.s.from != Kim)
            {
                Vector3? v = KafaVurusta(clip); float m = isMe ? 1 : -1, on = float.NaN;
                if (M.icpt != null && M.icpt.who == Kim && !float.IsNaN(o.prepT) && o.prepT < YER_ONCE) on = o.prepT > 0 && !isMe ? (o.y + o.svy * o.prepT * .5f - M.icpt.y) * m : (o.y - M.s.y) * m;
                if (!float.IsNaN(on))
                {
                    float hy, ho; if (TemasYeriHedef(clip, (o.prepT > 0 && !isMe ? M.icpt.z : M.s.z) > DUZ_TOP, out hy, out ho))
                    {   // sap topun yönüne dik gelsin: top kolun dibinde değil, yanda ve önde kalır
                        float cy = ((o.prepT > 0 && M.icpt != null ? M.icpt.x : M.s.x) - o.x - o.svx * Mathf.Max(0, o.prepT) * .5f) * (isMe ? o.el : -o.el);
                        istek = Mathf.Clamp(Payli(ho - on), -YER_MAX, YER_MAX); yan = Mathf.Clamp(Payli(cy - hy), -YER_MAX, YER_MAX);
                    }
                    else if (v.HasValue) istek = Mathf.Clamp(v.Value.z * YER_PAY - on, 0, YER_MAX);
                }
            }
            else if (clip == "rth" && M.s != null && !M.s.dead && M.s.from != Kim && M.icpt != null && M.icpt.who == Kim && !float.IsNaN(o.prepT) && o.prepT < YER_ONCE)
            {   // baş arkasından: gövde topun altına kayar (gerçekte sola sıçranır), kol başın üstünden yetişir
                float yb = ((o.prepT > 0 ? M.icpt.x : M.s.x) - o.x - o.svx * Mathf.Max(0, o.prepT) * .5f) * (isMe ? o.el : -o.el); yan = Mathf.Clamp(yb + RTH_ALTINA, -YER_MAX, 0);
            }
            else if (clip == "clear" && M.s != null && !M.s.dead && M.s.from != Kim && M.icpt != null && M.icpt.who == Kim && !float.IsNaN(o.prepT) && o.prepT < YER_ONCE)
            {   // clear: top omuzun hemen üstünde, raket hafif geriye yatık (gerçekte ~105°; ISBS ölçümü)
                float m = isMe ? 1 : -1, on = o.prepT > 0 && !isMe ? (o.y + o.svy * o.prepT * .5f - M.icpt.y) * m : (o.y - M.s.y) * m; istek = Mathf.Clamp(CLEAR_ON - on, -.25f, 0);
            }
            float hiz = dt * (istek == 0 && yan == 0 ? YER_DON : YER_HIZ); yerAc = Mathf.MoveTowards(yerAc, istek, hiz); yerYan = Mathf.MoveTowards(yerYan, yan, hiz);
        }

        // Kayma yalnız gereken kadar: istenen yere YER_BOL yakınsa gövde yerinde kalır (ayak kaymasın).
        static float Payli(float d) { return Mathf.Sign(d) * Mathf.Max(0, Mathf.Abs(d) - YER_BOL); }

        // Topun gövdeye göre istenen yeri (m, yan: + raket tarafı); listede olmayan klip kendi temas uzaklığını kullanır.
        const float DUZ_TOP = .75f;   // m: bundan yüksekte karşılanan top düz vuruştur, gövde ona yaklaşır
        static bool TemasYeriHedef(string c, bool duz, out float yan, out float on)
        {
            bool bh = c.StartsWith("bh_"); yan = 0; on = 0; if (!duz || c == "block_govde") return false;
            yan = bh ? -.9f : .9f; on = bh ? .4f : .8f; return true;
        }
        // Servis teması: top elden çıktığı yerden (Core/ServisAt) raketle buluşur; eskiden raket kafası topun .8 m solundaydı.
        const float CLEAR_ON = .1f;
        const float SERVIS_GIR = .16f, SERVIS_ALT = 0;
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
        // Noktanın gövde kapsülüne (kalça → boyun dibi) giren payı (m).
        float GovdeGir(Vector3 p, Vector3 a, Vector3 b, float r) { Vector3 ab = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-5f, ab.sqrMagnitude)); return Mathf.Max(0, r - (p - a - ab * t).magnitude); }

        void AltTemas()
        {
            Quaternion tutus = kafa.parent.localRotation; if (uzanKavis) KavisTutus(tutus, 1);   // çözüm hep aynı tutuşla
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
            if (uzanKavis) T = KavisHedef(T, S.position, A + L);
            Vector3 s0 = S.position, h0 = H.position, r0 = (kafa.position - h0) / L, d = T - s0; float n0 = d.magnitude; if (n0 < 1e-3f) return; Vector3 u = d / n0;
            Vector3 kut0 = Vector3.ProjectOnPlane(E.position - s0, (h0 - s0).normalized); kut0 = uzanKavis ? KAVIS_DIRSEK.x * ri + KAVIS_DIRSEK.y * up + KAVIS_DIRSEK.z * fw : kut0.sqrMagnitude > 1e-6f ? kut0.normalized : (ri - up).normalized;   // savurmada çözüm klipten bağımsız
            if (!basKuruldu) BasKur(); float olc = kHead != null ? kHead.lossyScale.x : 1, R = basR * olc; Vector3 mc = kHead != null ? kHead.TransformPoint(basYerel) : s0;
            Vector3 ga = kHip != null ? kHip.position : s0 - up * .5f, gb = kOmurga.Count > 0 ? kOmurga[kOmurga.Count - 1].position : s0; float yer = transform.position.y;
            Vector3 e1 = Vector3.ProjectOnPlane(up, u); e1 = e1.sqrMagnitude > 1e-6f ? e1.normalized : Vector3.ProjectOnPlane(fw, u).normalized; Vector3 e2 = Vector3.Cross(u, e1), eniyi = s0 + u * Mathf.Min(n0, A * .985f); float enk = float.MaxValue;
            ElKur(); Vector3 enF = altVar2 ? yaw.rotation * altF : YuzNormal(), fOnce = enF; float surek = altVar2 ? .15f : 0; Vector3 enK = kut0;
            bool servisBh = cur == "serve_bh" || cur == "serve_flick"; float elUst = s0.y, yuksek = servisBh ? 0 : 3 * Mathf.Clamp01((T.y - s0.y - .15f) / .3f);
            bool servisOn = !servisBh && cur.StartsWith("serve");
            bool yakin = altVar2 && (w < .999f || cur.StartsWith("serve"));
            Vector3 onceEl = ri * altEl.x + up * altEl.y + fw * altEl.z; float enI = 0, enJ = 0;
            void Dene(float i, float j)
            {   // i: kolun açıklığı, j: elin omuz–top ekseni çevresindeki yeri
                float a = A * (.985f - .065f * i), x = (n0 * n0 + a * a - L * L) / (2 * n0), y2 = a * a - x * x; if (y2 < 0) return; float y = Mathf.Sqrt(y2), fi = j * Mathf.PI / 10;
                Vector3 h = s0 + u * x + (e1 * Mathf.Cos(fi) + e2 * Mathf.Sin(fi)) * y, hr = (T - h) / L; float onde = Vector3.Dot(h - ga, fw), c0 = (uzanKavis ? i * SV_ACIK : (1 - Vector3.Dot(hr, r0)) * .2f + (h - h0).magnitude * .45f)
                    + Mathf.Max(0, yer + .3f - h.y) * 6 + Mathf.Max(0, -onde) * 2;   // el yere ve gövdenin arkasına inmez
                if (servisBh) c0 += Mathf.Max(0, h.y - elUst) * 14 + Mathf.Max(0, .16f - onde) * 8;   // el göğüs hizasında ve önde
                if (servisOn) c0 += Mathf.Max(0, h.y - elUst + .12f) * 14;   // forehand servis: el göğsün altında, raket kafası aşağıdan gelir
                if (yuksek > 0) c0 += Mathf.Max(0, h.y - T.y + .25f) * yuksek;   // omuzdan yüksek top: el topun altında, raket kafası yukarıda
                if (altVar2) c0 += (h - s0 - onceEl).magnitude * (uzanKavis ? SV_YAKIN : yakin ? 1.4f : .8f);   // önceki karenin çözümüne yakın kal
                if (c0 >= enk) return;
                c0 += 10 * (GovdeGir(h, ga, gb, ALT_GOVDE + .04f) + GovdeGir(h + hr * (L * .35f), ga, gb, ALT_GOVDE) + GovdeGir(h + hr * (L * .65f), ga, gb, ALT_GOVDE)
                    + Mathf.Max(0, R + .06f - (h - mc).magnitude) + Mathf.Max(0, R + .04f - (h + hr * (L * .35f) - mc).magnitude));
                for (int q = 0; q < 2 && c0 < enk; q++)
                {   // dirsek: önce klipteki yanda; ön kolla sap arası çok kapalıysa sapın arkasına açılır
                    Vector3 kut = q == 0 ? kut0 : (kut0 * .4f - hr).normalized, dir = DirsekYeri(s0, h, la, lb, kut), on = (h - dir).normalized;
                    float c = c0 + 10 * GovdeGir((h + dir) * .5f, ga, gb, ALT_GOVDE) + (q == 1 ? .25f + Mathf.Max(0, dir.y - s0.y - .05f) * 8 : 0);
                    if (c < enk) { Vector3 f; c += ElCoz(on, (s0 - dir).normalized, hr, fOnce, surek, enk - c, out f); if (c < enk) { enk = c; eniyi = h; enF = f; enK = kut; enI = i; enJ = j; } }
                    if (Vector3.Dot(on, hr) > .2f) return;
                }
            }
            bool tut = uzanKavis && kavisK <= 0 && kavisX < 0 && altVar2; if (tut) { eniyi = s0 + yaw.rotation * kavisEl; enF = yaw.rotation * kavisF; enK = yaw.rotation * kavisKut; }   // takip: temas çözümü gövdeyle sürer
            else if (n0 < (A + L) * .985f)
            {   // önce seyrek tarama, sonra en iyinin çevresinde iki kat ince
                for (int i = 0; i < 10; i += 2) for (int j = 0; j < 20; j += 2) Dene(i, j);
                for (float ad = 1; ad > .4f; ad *= .5f) { float ci = enI, cj = enJ; for (int m = 0; m < 9; m++) if (m != 4) Dene(Mathf.Clamp(ci + (m % 3 - 1) * ad, 0, 9), cj + (m / 3 - 1) * ad); }
            }
            Vector3 hd = Vector3.Lerp(h0, eniyi, w), rd = tut ? yaw.rotation * kavisSap : (T - eniyi).normalized; if (uzanKavis && !tut) { kavisEl = YawYerel(eniyi - s0); kavisF = YawYerel(enF); kavisKut = YawYerel(enK); kavisSap = YawYerel(rd); } var rot = H.rotation;
            if (uzanKavis) { KavisTutus(tutus, w); KavisUygula(eniyi, enK, rd, enF, w); } else {
            IK(S, E, H, hd, Vector3.Slerp(kut0, enK, w));
            // sap klipteki yönden çözüme en kısa yoldan gider, kendi ekseninde dönme ayrı yayılır (tek dönüşe karıştırınca raket gövdenin arkasından dolanıyordu)
            Vector3 fs = Quaternion.FromToRotation(r0, rd) * (rot * elF), ff = Vector3.ProjectOnPlane(enF, rd).normalized, sd = Vector3.Slerp(r0, rd, w).normalized;
            float don = Mathf.Atan2(Vector3.Dot(Vector3.Cross(fs, ff), rd), Vector3.Dot(fs, ff)) * Mathf.Rad2Deg; if (altVar2) { if (don - altDon > 180) don -= 360; else if (don - altDon < -180) don += 360; } altDon = don;
            H.rotation = Quaternion.AngleAxis(don * w, sd) * Quaternion.FromToRotation(r0, sd) * rot;
            if (w < .999f && BilekAsim(1) > .5f)
            {   // ara karede bilek sınırı aşılıyorsa en yakın sınır içi dönme: yoksa BilekAnatomi eli çevirip raketi yolundan çıkarır
                Vector3 f, fy = H.rotation * elF, yz = yuzD; float ta = elTaraf; elTaraf = servisBh ? 1 : 0; yuzD = fy; ElCoz((H.position - E.position).normalized, (S.position - E.position).normalized, sd, fy, .5f, float.MaxValue, out f); yuzD = yz; elTaraf = ta; H.rotation = ElDon(sd, f);
            }
            OnKolPay(rot); }
            TaniYol = BilekAsim(1); altF = YawYerel(enF);
            Vector3 es = eniyi - s0; altEl = new Vector3(Vector3.Dot(es, ri), Vector3.Dot(es, up), Vector3.Dot(es, fw)); altVar2 = true;
            TaniUzanW = w; TaniBilek = Vector3.Angle(H.position - E.position, rd); TaniUzanSonra = (uzanHedef - kafa.position).magnitude;
        }
    }
}
