// Sevinçte katı cisim (2026-12-28, yasin: "maç sonu sevincinde raket skinler ve oyuncunun vücudu katı obje olarak görmeliyiz.
// Zemin file vb aralarında geçiş olmamalı"). Ölçüm (gerçek ağlar, 26 maç sonu sevinci × 11 model): raket kulak, disko, cık cık, öpücükte
// zemine 13–43 cm giriyordu; el ve ön kol iri başlı maskotların yüzüne 5–12, Tüycük'ün yumurtasına 10–23 cm batıyordu; galibiyetlerin
// ~%40'ı fileye 1,3 m'den yakın bitiyor, kollar ve raket fileden geçiyordu.
// GirmeKoru/GovdeKoru (tek küre, 5 elips) hâlâ rallinin koruması. Sevinçte onların yerini bu çözücü alır:
//  - Yüzey: her modelin baş ve gövdesinin ölçülmüş uzaklık haritası (karakter/kati.bytes, tool/karakter/kati_olc.py), kol ve bacak
//    yarıçapları, el küreleri, tabanın uç noktaları. Takılı şapka, saç ve yüz eşyası haritaya figür ilk oynarken bir kez eklenir.
//  - Çözüm: kolun noktaları yüzeyin dışına itilir (kemik boyu sabit), raket çerçevesi ve sapı el çevresinde döner, bilek insan sınırında
//    kalır; sığmayan pay kolu taşır. Ayak tabanı zemine oturur. Saklı durum yok: aynı kare aynı poz, geçişler süreklidir. Ayırma yok.
//  - File: kazanan fileye yakınsa yalnız GÖRÜNÜM geriye alınır; yakın çekime kesmede (kare zaten değişirken) ya da kesme yoksa yavaşça.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        class KatiVeri { public Vector3 c; public bool basVar; public float[] bas, sac, gov; public Vector3[] k = new Vector3[7]; public float[] ua = new float[2], fa = new float[2], th = new float[2], ca = new float[2]; public Vector4[] el = new Vector4[4]; public Vector4[] ayak; }
        static Dictionary<string, KatiVeri> katiHep; static int kPO, kAZ, kGA, kARA, kUC;
        static KatiVeri KatiBul(string ad)
        {
            if (katiHep == null)
            {
                katiHep = new Dictionary<string, KatiVeri>(); var ta = Resources.Load<TextAsset>("karakter/kati"); if (ta == null) return null;
                using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(ta.bytes)))
                {
                    if (new string(r.ReadChars(4)) != "KTI3") return null; int n = r.ReadByte(); kPO = r.ReadByte(); kAZ = r.ReadByte(); kGA = r.ReadByte(); kARA = r.ReadByte(); kUC = r.ReadByte(); r.ReadUInt16();
                    System.Func<float> f = () => r.ReadInt16() / 2048f; System.Func<Vector3> v3 = () => { float x = f(), y = f(); return new Vector3(x, y, f()); };
                    for (int i = 0; i < n; i++)
                    {
                        string a = System.Text.Encoding.ASCII.GetString(r.ReadBytes(20)).TrimEnd('\0'); var d = new KatiVeri { bas = new float[kPO * kAZ], sac = new float[kPO * kAZ], gov = new float[(6 * kARA + 1) * kGA], ayak = new Vector4[2 * kUC] };
                        d.c = v3(); for (int k = 0; k < d.bas.Length; k++) { d.bas[k] = f(); d.basVar |= d.bas[k] > 0; } for (int k = 0; k < d.sac.Length; k++) d.sac[k] = f();
                        for (int k = 0; k < 7; k++) d.k[k] = v3(); for (int k = 0; k < d.gov.Length; k++) d.gov[k] = f();
                        for (int s = 0; s < 2; s++) { d.ua[s] = f(); d.fa[s] = f(); for (int k = 0; k < 2; k++) { var c = v3(); d.el[s * 2 + k] = new Vector4(c.x, c.y, c.z, f()); } }
                        for (int s = 0; s < 2; s++) { d.th[s] = f(); d.ca[s] = f(); for (int k = 0; k < kUC; k++) { var c = v3(); d.ayak[s * kUC + k] = new Vector4(c.x, c.y, c.z, f()); } }
                        katiHep[a] = d;
                    }
                }
            }
            KatiVeri o; return ad != null && katiHep.TryGetValue(ad, out o) ? o : null;
        }
        KatiVeri kv; bool katiEsya; float katiL, katiOlc;   // L boşta pozunda ölçülür; kemik ölçeğiyle birlikte büyür
        float[] kBas; float kBasMak, kGovMak;
        Vector3 kBasC, kBasS, kBasU, kBasF; readonly Transform[] kKes = new Transform[7]; readonly Vector3[] kKesC = new Vector3[7], kKesS = new Vector3[7], kKesF = new Vector3[7];
        readonly Vector3[] kElC = new Vector3[4], kUcC = new Vector3[2 * 16]; readonly Transform[] kUcK = new Transform[2 * 16]; readonly float[] kTaban = new float[2 * KOL_N];
        // bu karenin dünya yerleri
        Vector3 wBasC, wBasS, wBasU, wBasF; readonly Vector3[] wK = new Vector3[7], wKS = new Vector3[7], wKF = new Vector3[7]; float wL;
        Vector3 rMer, rBoy, rEn; float rBoyY, rEnY;   // raket çerçevesi, elin yerelinde: merkez, iki yarı eksen
        // BasKur'dan (boşta pozunun ilk karesi, eşyalar takılmadan): ölçülmüş yüzeyi kemiklere yerel sakla.
        void KatiKur()
        {
            kv = null; katiEsya = false; if (hakem || kHead == null || kKol == null || kBacak == null) return; var d = KatiBul(PrefabAdi); if (d == null) return;
            Transform boyun = kHead.parent, kl = kKol[0] != null ? kKol[0].parent : null, kr = kKol[3] != null ? kKol[3].parent : null; if (boyun == null || kl == null || kr == null) return;
            for (int i = 0; i < 6; i++) if (kKol[i] == null || kBacak[i] == null) return; for (int i = 0; i < GOVDE_KES; i++) if (gKem[i] == null) return;
            Vector3 u = kHead.position - boyun.position; float L = u.magnitude; if (L < 1e-4f) return; u /= L; Vector3 sv = Vector3.ProjectOnPlane(kr.position - kl.position, u).normalized, f = Vector3.Cross(sv, u);
            katiOlc = Mathf.Max(1e-4f, kHead.lossyScale.x); katiL = L; System.Func<Vector3, Vector3> D = v => (sv * v.x + u * v.y + f * v.z) * L;
            kBas = (float[])d.bas.Clone(); kBasMak = 0; foreach (var x in kBas) kBasMak = Mathf.Max(kBasMak, x); kGovMak = 0; foreach (var x in d.gov) kGovMak = Mathf.Max(kGovMak, x);
            kBasC = kHead.InverseTransformPoint(kHead.position + D(d.c)); kBasS = kHead.InverseTransformDirection(sv); kBasU = kHead.InverseTransformDirection(u); kBasF = kHead.InverseTransformDirection(f);
            for (int k = 0; k < 7; k++)
            {
                var b = kKes[k] = k == 6 && !d.basVar ? kHead : gKem[Mathf.Clamp(k - 1, 0, GOVDE_KES - 1)];
                kKesC[k] = b.InverseTransformPoint(kHead.position + D(d.k[k])); kKesS[k] = b.InverseTransformDirection(sv); kKesF[k] = b.InverseTransformDirection(f);
            }
            for (int i = 0; i < 4; i++) { var h = kKol[i / 2 * 3 + 2]; kElC[i] = h.InverseTransformPoint(h.position + D(d.el[i])); }
            for (int i = 0; i < 2 * kUC && i < kUcC.Length; i++) { Transform a = kBacak[i / kUC * 3 + 2], t = d.ayak[i].w > .5f ? Cocuk(a, m => m.StartsWith("ball") || m.StartsWith("toe")) : null; kUcK[i] = t = t != null ? t : a; kUcC[i] = t.InverseTransformPoint(t.position + D(d.ayak[i])); }
            kv = d; KatiDunya(); for (int s = 0; s < 2; s++) { KolOku(s); for (int k = 0; k < KOL_N; k++) { Vector3 n; kTaban[s * KOL_N + k] = Mathf.Max(0, Mathf.Max(GovGir(KolNokta(s, k), KolR(s, k), out n), BasGir(KolNokta(s, k), KolR(s, k), out n))) / wL; } }
        }
        // Raketin gerçek ölçüsü (raket kafası skinle değişir) ve başa takılı eşyalar: ilk Show'da, perde kapalıyken bir kez.
        static readonly List<Vector3> kNok = new List<Vector3>(); static readonly List<int> kUcg = new List<int>();
        void KatiEsya()
        {
            katiEsya = true; if (kv == null) return; var h = kKol[5]; rBoyY = 0;
            if (kafa != null)
            {   // çerçevenin kutusundan: en uzun iki eksen çerçeve düzlemi
                Bounds b = new Bounds(); bool var_ = false; Matrix4x4 m = kafa.worldToLocalMatrix;
                foreach (var mf in kafa.parent.GetComponentsInChildren<MeshFilter>()) { if (mf.sharedMesh == null || !mf.name.StartsWith("raket_kafa") && !mf.name.StartsWith("raket_tel")) continue; var r = mf.GetComponent<Renderer>(); if (r == null || !r.enabled) continue; var mb = mf.sharedMesh.bounds; var q = m * mf.transform.localToWorldMatrix; for (int i = 0; i < 8; i++) { var p = q.MultiplyPoint3x4(mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))); if (!var_) { b = new Bounds(p, Vector3.zero); var_ = true; } else b.Encapsulate(p); } }
                if (var_)
                {
                    Vector3 sap = kafa.position - h.position, mer = kafa.TransformPoint(b.center); var ek = new[] { kafa.TransformVector(new Vector3(b.extents.x, 0, 0)), kafa.TransformVector(new Vector3(0, b.extents.y, 0)), kafa.TransformVector(new Vector3(0, 0, b.extents.z)) };
                    int bo = 0, ince = 0; for (int i = 1; i < 3; i++) { if (Mathf.Abs(Vector3.Dot(ek[i].normalized, sap)) > Mathf.Abs(Vector3.Dot(ek[bo].normalized, sap))) bo = i; } ince = -1; for (int i = 0; i < 3; i++) if (i != bo && (ince < 0 || ek[i].sqrMagnitude < ek[ince].sqrMagnitude)) ince = i; int en = 3 - bo - ince;
                    rMer = h.InverseTransformPoint(mer); rBoy = h.InverseTransformVector(ek[bo]); rEn = h.InverseTransformVector(ek[en]); rBoyY = 1;
                }
            }
            for (int s = 0; s < 2; s++) KolEsyaKur(s);
            if (!kv.basVar) return;
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>()) if (r.enabled && r.name.StartsWith("sac_")) { for (int k = 0; k < kBas.Length; k++) { int j = k % kAZ; kBas[k] = Mathf.Max(kBas[k], kv.sac[solak ? k - j + (kAZ - j) % kAZ : k]); } break; }   // modelin kendi saçı
            Matrix4x4 H = kHead.worldToLocalMatrix; float iL = katiOlc / katiL;   // kemik yereli → L
            foreach (var mf in kHead.GetComponentsInChildren<MeshFilter>())
            {
                var ag = mf.sharedMesh; var r = mf.GetComponent<Renderer>(); if (ag == null || r == null || !r.enabled || !ag.isReadable || ag.vertexCount > 30000) continue;
                ag.GetVertices(kNok); var q = H * mf.transform.localToWorldMatrix; for (int i = 0; i < kNok.Count; i++) kNok[i] = (q.MultiplyPoint3x4(kNok[i]) - kBasC) * iL;
                for (int alt = 0; alt < ag.subMeshCount; alt++)
                {
                    ag.GetTriangles(kUcg, alt);
                    for (int t = 0; t + 2 < kUcg.Count; t += 3)
                    {
                        Vector3 a = kNok[kUcg[t]], b = kNok[kUcg[t + 1]] - a, c = kNok[kUcg[t + 2]] - a; int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(Mathf.Max(b.sqrMagnitude, Mathf.Max(c.sqrMagnitude, (b - c).sqrMagnitude))) / .35f), 1, 12);
                        for (int i = 0; i <= n; i++) for (int j = 0; i + j <= n; j++) BasEkle(a + b * ((float)i / n) + c * ((float)j / n));
                    }
                }
            }
            kNok.Clear(); kUcg.Clear(); foreach (var x in kBas) kBasMak = Mathf.Max(kBasMak, x);
        }
        // Kola takılı eşya (kalkan, dev yüzük, çelenk): ön kola göre en uç KE_N noktası. Kolun ekseninden payını aşmıyorsa (bileklik) sayılmaz.
        const int KE_N = 8; readonly Vector3[] kEsP = new Vector3[2 * KE_N]; readonly Vector3[] kEsD = new Vector3[2]; readonly bool[] kEsVar = new bool[2];
        void KolEsyaKur(int s)
        {
            Transform fa = kKol[s * 3 + 1], h = kKol[s * 3 + 2]; int o = solak ? 1 - s : s; kEsVar[o] = false; Vector3 ek = fa.InverseTransformPoint(h.position), top = Vector3.zero; float bo = ek.magnitude; ek /= bo; kNok.Clear();
            foreach (var mf in fa.GetComponentsInChildren<MeshFilter>())
            {
                var ag = mf.sharedMesh; var r = mf.GetComponent<Renderer>(); if (ag == null || r == null || !r.enabled || !ag.isReadable || mf.name.StartsWith("raket_") || kafa != null && mf.transform.IsChildOf(kafa.parent)) continue;
                var v = new List<Vector3>(); ag.GetVertices(v); var q = fa.worldToLocalMatrix * mf.transform.localToWorldMatrix; foreach (var p in v) { var x = q.MultiplyPoint3x4(p); kNok.Add(x); top += x; }
            }
            if (kNok.Count == 0) return; top /= kNok.Count; float mak = 0; foreach (var p in kNok) mak = Mathf.Max(mak, Vector3.ProjectOnPlane(p, ek).magnitude); float olc = katiL * kHead.lossyScale.x / katiOlc / Mathf.Max(1e-4f, fa.lossyScale.x); if (mak < .75f * olc) return;
            Vector3 d = Vector3.ProjectOnPlane(top, ek); if (d.magnitude < .12f * olc) d = Vector3.zero;   // halka: yönü yok, yalnız itilir
            Vector3 a = Mathf.Abs(Vector3.Dot(ek, Vector3.up)) < .9f ? Vector3.Cross(ek, Vector3.up).normalized : Vector3.Cross(ek, Vector3.right).normalized, b = Vector3.Cross(ek, a);
            for (int k = 0; k < KE_N; k++) { float w = k * 2 * Mathf.PI / KE_N; Vector3 y = a * Mathf.Cos(w) + b * Mathf.Sin(w) + ek * ((k & 1) == 0 ? .5f : -.5f), en = top; float m = float.MinValue; foreach (var p in kNok) { float t = Vector3.Dot(p, y); if (t > m) { m = t; en = p; } } kEsP[o * KE_N + k] = solak ? Ters(en) : en; }
            kEsD[o] = solak ? Ters(d) : d; kEsVar[o] = true;
        }
        // Kalkan bedenin öbür yanına baksın: ön kol kendi ekseninde döner (insan ön kolunun yaptığı gibi), sonra kalan pay kolu iter.
        void KolEsyaCevir(int s)
        {
            if (!kEsVar[s] || kEsD[s] == Vector3.zero) return; Transform fa = kKol[s * 3 + 1]; Vector3 ek = (kW[s] - kE[s]).normalized, d = Vector3.ProjectOnPlane(fa.TransformVector(kEsD[s]), ek), n; float g = -1;
            for (int k = 0; k < KE_N; k++) { Vector3 p = fa.TransformPoint(kEsP[s * KE_N + k]); g = Mathf.Max(g, Mathf.Max(BasGir(p, 0, out n), GovGir(p, 0, out n))); }
            float yak = Mathf.SmoothStep(0, 1, (g / wL + .6f) / .7f); if (yak <= 0) return;
            Vector3 m = Vector3.Lerp(kE[s], kW[s], .5f), orta = kv.basVar && m.y > wK[5].y ? wBasC : wK[4]; Vector3 hed = Vector3.ProjectOnPlane(m - orta, ek); if (hed.sqrMagnitude < 1e-8f || d.sqrMagnitude < 1e-10f) return;
            float a = Vector3.SignedAngle(d, hed, ek); a *= yak * (1 - Mathf.SmoothStep(0, 1, (Mathf.Abs(a) - 150) / 30)); fa.rotation = Quaternion.AngleAxis(Mathf.Clamp(a, -110, 110), ek) * fa.rotation;
        }
        void BasEkle(Vector3 p)
        {
            float d = p.magnitude; if (d < .9f) return; d = Mathf.Min(d, 4.5f); float s = Vector3.Dot(p, kBasS) * Yan;   // solakta hesap dünyası aynalı
            int i = Mathf.RoundToInt(Mathf.Acos(Mathf.Clamp(Vector3.Dot(p, kBasU) / p.magnitude, -1, 1)) / Mathf.PI * (kPO - 1)), j = Mathf.RoundToInt(Mathf.Atan2(s, Vector3.Dot(p, kBasF)) / (2 * Mathf.PI) * kAZ); j = (j % kAZ + kAZ) % kAZ;
            if (i == 0 || i == kPO - 1) { for (j = 0; j < kAZ; j++) if (kBas[i * kAZ + j] < d) kBas[i * kAZ + j] = d; } else if (kBas[i * kAZ + j] < d) kBas[i * kAZ + j] = d;
        }
        void KatiDunya()
        {
            wL = katiL * kHead.lossyScale.x / katiOlc; wBasC = kHead.TransformPoint(kBasC); wBasS = kHead.TransformDirection(kBasS); wBasU = kHead.TransformDirection(kBasU); wBasF = kHead.TransformDirection(kBasF);
            for (int k = 0; k < 7; k++) { var b = kKes[k]; wK[k] = b.TransformPoint(kKesC[k]); wKS[k] = b.TransformDirection(kKesS[k]); wKF[k] = b.TransformDirection(kKesF[k]); }
        }
        // p merkezli r yarıçaplı topun başa girişi (m; ≤ 0 dışarıda), n dışa doğru.
        float BasGir(Vector3 p, float r, out Vector3 n)
        {
            n = Vector3.up; if (!kv.basVar) return -1; Vector3 v = p - wBasC; float d = v.magnitude; if (d > kBasMak * wL + r) return -1; if (d < 1e-5f) { n = wBasF; return r + wL; }
            n = v / d; float a = Mathf.Acos(Mathf.Clamp(Vector3.Dot(n, wBasU), -1, 1)) / Mathf.PI * (kPO - 1), z = Mathf.Atan2(Vector3.Dot(n, wBasS), Vector3.Dot(n, wBasF)) / (2 * Mathf.PI) * kAZ; if (z < 0) z += kAZ;
            int i = Mathf.Min((int)a, kPO - 2), j = (int)z % kAZ, j1 = (j + 1) % kAZ; float x = a - i, y = z - (int)z; i *= kAZ;
            return Mathf.Lerp(Mathf.Lerp(kBas[i + j], kBas[i + j1], y), Mathf.Lerp(kBas[i + kAZ + j], kBas[i + kAZ + j1], y), x) * wL + r - d;
        }
        // Baş yüzeyinde (eşyalarıyla) yon doğrultusundaki bilek yeri: elin payı dışarıda. Ölçülmemiş modelde eski hedef.
        Vector3 BasYuz(Vector3 yon, Vector3 eski)
        {
            if (kv == null || !kv.basVar) return eski; KatiDunya(); yon.Normalize(); Vector3 n; float r = .75f * wL; return wBasC + yon * (kBasMak * wL + r - .01f + Mathf.Min(0, BasGir(wBasC + yon * (kBasMak * wL + r - .01f), r, out n)));
        }
        float GovR(int sat, float z) { z -= Mathf.Floor(z / kGA) * kGA; int j = (int)z % kGA; return Mathf.Lerp(kv.gov[sat * kGA + j], kv.gov[sat * kGA + (j + 1) % kGA], z - (int)z); }
        float GovGir(Vector3 p, float r, out Vector3 n)
        {
            float en = -1; n = wKF[2];
            for (int k = 0; k < 6; k++)
            {
                Vector3 a = wK[k + 1] - wK[k]; float aa = a.sqrMagnitude; if (aa < 1e-10f) continue; float t = Vector3.Dot(p - wK[k], a) / aa; if (t < 0 || t > 1) continue;
                Vector3 q = p - (wK[k] + a * t); if (q.sqrMagnitude > (kGovMak * wL + r) * (kGovMak * wL + r)) continue;
                Vector3 sv = Vector3.Lerp(wKS[k], wKS[k + 1], t).normalized, fv = Vector3.ProjectOnPlane(Vector3.Lerp(wKF[k], wKF[k + 1], t), sv).normalized; float x = Vector3.Dot(q, sv), y = Vector3.Dot(q, fv), d = Mathf.Sqrt(x * x + y * y), z = d > 1e-5f ? Mathf.Atan2(x, y) / (2 * Mathf.PI) * kGA : 0;
                float st = (k + t) * kARA; int i = Mathf.Min((int)st, 6 * kARA - 1); st -= i;
                float R = Mathf.Lerp(GovR(i, z), GovR(i + 1, z), st), Rp = Mathf.Lerp(GovR(i, z + 1), GovR(i + 1, z + 1), st), Rm = Mathf.Lerp(GovR(i, z - 1), GovR(i + 1, z - 1), st);
                float uc = k == 0 ? Mathf.SmoothStep(0, 1, t * 2) : k == 5 && kv.basVar ? 1 - Mathf.SmoothStep(0, 1, t * 2 - 1) : 1;   // legenin altı bacağın, boynun üstü başın: geçiş yumuşak
                float g = (R * wL + r) * uc - d; if (g <= en) continue; en = g;
                Vector3 ra = d > 1e-5f ? (sv * x + fv * y) / d : fv, te = d > 1e-5f ? (sv * y - fv * x) / d : sv; float eg = Mathf.Clamp((Rp - Rm) / (4 * Mathf.PI / kGA) / Mathf.Max(.2f, R), -1, 1); n = (ra - te * eg).normalized;
            }
            return en;
        }
        static float Kapsul(Vector3 p, float r, Vector3 a, Vector3 b, float rk, out Vector3 n)
        {
            Vector3 d = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, d) / Mathf.Max(1e-10f, d.sqrMagnitude)); n = p - (a + d * t); float u = n.magnitude; n = u > 1e-5f ? n / u : Vector3.up; return r + rk - u;
        }
        // ---- Kol noktaları: 0–1 üst kol (.6, dirsek), 2–3 ön kol, 4 bilek, 5–6 elin iki küresi ----
        const int KOL_N = 7; const float KATI_BOS = .004f;
        readonly Vector3[] kE = new Vector3[2], kW = new Vector3[2], kS = new Vector3[2], kE0 = new Vector3[2], kW0 = new Vector3[2]; readonly Vector3[] kO = new Vector3[4]; readonly float[] kLa = new float[2], kLb = new float[2]; readonly Quaternion[] kElQ = new Quaternion[2];
        void KolOku(int s)
        {
            kS[s] = kKol[s * 3].position; kE[s] = kE0[s] = kKol[s * 3 + 1].position; kW[s] = kW0[s] = kKol[s * 3 + 2].position; kLa[s] = (kE[s] - kS[s]).magnitude; kLb[s] = (kW[s] - kE[s]).magnitude; kElQ[s] = kKol[s * 3 + 2].rotation;
            for (int k = 0; k < 2; k++) kO[s * 2 + k] = kKol[s * 3 + 2].TransformPoint(kElC[s * 2 + k]) - kW[s];
        }
        Vector3 KolNokta(int s, int k)
        {
            switch (k) { case 0: return Vector3.Lerp(kS[s], kE[s], .6f); case 1: return kE[s]; case 2: return Vector3.Lerp(kE[s], kW[s], .35f); case 3: return Vector3.Lerp(kE[s], kW[s], .7f); case 4: return kW[s]; default: return kW[s] + kO[s * 2 + k - 5]; }
        }
        float KolR(int s, int k) { return (k == 0 ? kv.ua[s] : k < 5 ? kv.fa[s] : kv.el[s * 2 + k - 5].w) * wL; }
        void KolIt(int s, int k, Vector3 v)
        {
            switch (k) { case 0: kE[s] += v; break; case 1: kE[s] += v; break; case 2: kE[s] += v * .65f; kW[s] += v * .55f; break; case 3: kE[s] += v * .3f; kW[s] += v * .9f; break; default: kW[s] += v; break; }
        }
        void KolBoy(int s) { Vector3 d = kE[s] - kS[s]; kE[s] = kS[s] + d.normalized * kLa[s]; d = kW[s] - kE[s]; float m = d.magnitude; if (m < 1e-5f) return; kW[s] += d * ((kLb[s] - m) / m * .7f); kE[s] -= d * ((kLb[s] - m) / m * .3f); d = kE[s] - kS[s]; kE[s] = kS[s] + d.normalized * kLa[s]; d = kW[s] - kE[s]; kW[s] = kE[s] + d.normalized * kLb[s]; }
        void KolYaz(int s, bool elDunya)
        {
            Transform a = kKol[s * 3], b = kKol[s * 3 + 1], c = kKol[s * 3 + 2]; a.rotation = Quaternion.FromToRotation(b.position - a.position, kE[s] - a.position) * a.rotation; b.rotation = Quaternion.FromToRotation(c.position - b.position, kW[s] - b.position) * b.rotation; if (elDunya) c.rotation = kElQ[s];
        }
        // Kolun bütün noktalarını engellerin dışına iter (el dönüşü sabit alınır); dönen: kalan en derin giriş.
        float KolCoz(int s, int tur, bool sag)
        {
            float kal = 0; int o = 1 - s;
            for (int i = 0; i < tur; i++)
            {
                kal = 0;
                for (int k = 0; k < KOL_N; k++)
                {
                    float r = KolR(s, k), izin = k < 1 ? kTaban[s * KOL_N + k] * wL : 0; Vector3 n, p = KolNokta(s, k);
                    float d = GovGir(p, r, out n) - izin; if (d > 0) { KolIt(s, k, n * d); p += n * d; kal = Mathf.Max(kal, d); }
                    if (k > 0) { d = BasGir(p, r, out n); if (d > 0) { KolIt(s, k, n * d); p += n * d; kal = Mathf.Max(kal, d); } }
                    if (k < 1) continue;
                    d = r + KATI_BOS - p.y; if (d > 0) { KolIt(s, k, Vector3.up * d); p.y += d; } if (katiFile && (d = FileGir(p, r)) > 0) { n = new Vector3(0, 0, isMe ? -d : d); KolIt(s, k, n); p += n; }
                    if (p.y < kBacak[0].position.y + r) for (int b = 0; b < 4; b++) { int j = (b >> 1) * 3 + (b & 1); d = Kapsul(p, r, kBacak[j].position, kBacak[j + 1].position, ((b & 1) == 0 ? kv.th[b >> 1] : kv.ca[b >> 1]) * wL, out n); if (d > 0) { KolIt(s, k, n * d); p += n * d; } }
                    if (sag && k > 1) { d = Kapsul(p, r, kE[o], kW[o], kv.fa[o] * wL, out n); if (d > 0) { KolIt(s, k, n * (d * .5f)); KolIt(o, 3, n * (d * -.5f)); } for (int e = 0; e < 2; e++) { Vector3 q = p - (kW[o] + kO[o * 2 + e]); d = r + kv.el[o * 2 + e].w * wL - q.magnitude; if (d > 0) { q.Normalize(); KolIt(s, k, q * (d * .5f)); KolIt(o, 5, q * (d * -.5f)); } } }
                }
                KolBoy(s); if (sag) KolBoy(o); if (kal < .001f) break;
            }
            return kal;
        }
        // Kol eşyasının uçları başın, gövdenin ve bacakların dışına (kol taşınır, eşya ön kolla rijit).
        void KolEsyaIt(int s)
        {
            if (!kEsVar[s]) return; Transform fa = kKol[s * 3 + 1];
            for (int i = 0; i < 4; i++)
            {
                float mak = 0; Vector3 it = Vector3.zero;
                for (int k = 0; k < KE_N; k++)
                {
                    Vector3 p = fa.TransformPoint(kEsP[s * KE_N + k]), n, t = Vector3.zero; float d = BasGir(p, 0, out n); if (d > 0) t += n * d; d = GovGir(p, 0, out n); if (d > 0) t += n * d; d = KATI_BOS - p.y; if (d > 0) t.y += d;
                    for (int b = 0; b < 4; b++) { int j = (b >> 1) * 3 + (b & 1); d = Kapsul(p, 0, kBacak[j].position, kBacak[j + 1].position, ((b & 1) == 0 ? kv.th[b >> 1] : kv.ca[b >> 1]) * wL, out n); if (d > 0) t += n * d; }
                    float m = t.magnitude; if (m > mak) { mak = m; it = t; }
                }
                if (mak < .002f) return; KolIt(s, 3, it); KolBoy(s); KolYaz(s, s == 1); KolOku(s);
            }
        }
        // Raketin noktaları: 0–3 sap, 4–13 çerçeve (elips), 14 merkez.
        const int RAK_N = 15;
        // ---- File (2026-12-28) ----
        // Kazananların ~%40'ı fileye 1,3 m'den yakın bitiriyor; dans ederken kol, raket ve ayak fileden geçiyordu. (1) Yakın çekime kesmede figür
        // fileden DANS_PAY uzağa alınır (GameRoot.ZaferCekimSec → DansaKes, kesmenin altında; kamera, gölge ve halka da oraya bakar). (2) Kesmeye kadar, ve yakın çekimi olmayan
        // figürde (çevrimdışı kayıpta kazanan rakip, "iyi oyun" diyen kaybeden) geriye bir sekmeyle çıkar: ayaklar yerde kaymaz. (3) O ana kadar ve
        // sayı arası sevinçlerde kol ve raket için file düzlemi bandın altında duvardır. Core'daki yer ve skor değişmez.
        const float DANS_PAY = 1.5f, SEKME_PAY = 1.25f, SELAM_PAY = 1.05f, SEKME = .46f, FILE_UST = 1.58f;
        bool katiFile; float zaferGeri; Athlete dansO;
        // Yakın çekime (ya da karta) kesilirken: oyuncu o yerde, fileden payıyla kalır. Eskiden Core onu dans boyunca üs noktasına yürütüyordu:
        // bacaklar geri geri koşuyor, birbirinin içinden geçiyordu. Poz kesmenin altında değişir, harman yok.
        public void DansaKes(Athlete o)
        {
            if (dansO != null || o == null || anim == null || hakem) return; dansO = o.Dansci(DANS_PAY); zaferGeri = 0; if (sevT >= 0) sevW = 1; AyakBirak(); kaySonX = float.NaN; kayT = KAY_SURE; jGor = 0; cur = "idle"; prev = prev2 = null; blend = 1; altW = 0; altKlip = altOnce = null; if (akisJ != null) { akisTaban.Sifirla(); akisSon.Sifirla(); }
        }
        // Figürün göründüğü yer (kamera, halka, kıvılcım buraya bakar).
        public Vector3 DansYeri(Athlete o, float y) { if (dansO != null) o = dansO; return Kit.W(o.x, o.y + (isMe ? 1 : -1) * zaferGeri, y); }
        // Show'un sonunda: sevinç sürüyorsa korumaları (maç bitince kollar kesmeyi beklerken de) ve elindeki eşyası. false: sevinç yok.
        bool SevincKoruEsya(Match M) { if (sevT < 0) return false; katiFile = true; SevincKoru(sevId, sevDongu && M.matchDone ? Mathf.Max(sevW, Mathf.Clamp01(sevT / .2f)) : sevW); katiFile = false; SevincEsya(sevId, sevT, sevW, M.reduce); return true; }
        // Fileye yakın bitende kollar, figür fileden açılana dek (kesme ya da sekmenin yarısı) vuruşun sonunda kalır.
        bool FiledeBekle() { return sevDongu && dansO == null && sevAth != null && Mathf.Abs(sevAth.y - Court.NET) < SEKME_PAY && (zaferBak != null || sevT < .1f + SEKME * .5f); }
        void AyakBirak() { for (int i = 0; i < 2; i++) { kilitli[i] = false; kilitO[i] = Vector3.zero; } }
        float FiledenGeri(Athlete o, float dt, ref float j)
        {
            if (!sevDongu || sevT < 0 || dansO != null) { if (zaferGeri != 0) { zaferGeri = 0; AyakBirak(); } return 0; }
            {
                float t = sevT + dt, hed = Mathf.Max(0, (sevId == "iyi_oyun" ? SELAM_PAY : SEKME_PAY) - Mathf.Abs(o.y - Court.NET)), u = Mathf.Clamp01(zaferBak != null ? t / (SEKME * .8f) : (t - .1f) / SEKME);
                if (hed > .02f && u > 0 && u < 1) { zaferGeri = hed * Mathf.SmoothStep(0, 1, u); if (!Ayar.reduce) j += (.05f + .11f * hed) * 4 * u * (1 - u); AyakBirak(); } else if (u >= 1 && zaferGeri != hed) { zaferGeri = hed; AyakBirak(); }
            }
            return (isMe ? 1 : -1) * zaferGeri;
        }
        // Bandın altında, direkler arasında file düzlemini geçen pay (m).
        float FileGir(Vector3 p, float r) { if (!katiFile || Mathf.Abs(p.x) > 3.1f) return 0; float d = r + .015f + (isMe ? p.z : -p.z); return d <= 0 ? 0 : d * (1 - Mathf.SmoothStep(0, 1, (p.y - r - FILE_UST + .06f) / .14f)); }
        Vector3 RakNokta(int k, Vector3 mer, Vector3 bo, Vector3 en)
        {
            if (k < 4) return (mer - bo) * (.4f + .2f * k); if (k == 14) return mer; float a = (k - 4) * Mathf.PI / 5; return mer + bo * Mathf.Cos(a) + en * Mathf.Sin(a);
        }
        // Raketi el çevresinde döndürerek çıkarır; sığmayan pay kolay döner (el taşınır).
        float RaketCoz(int tur, bool solRakette, out Vector3 kalan)
        {
            Transform h = kKol[5]; Vector3 w = kW[1], mer = h.TransformPoint(rMer) - h.position, bo = h.TransformVector(rBoy), en = h.TransformVector(rEn); Quaternion Q = Quaternion.identity; float r = .085f * wL, kal = 0; kalan = Vector3.zero;
            for (int i = 0; i < tur; i++)
            {
                kal = 0; kalan = Vector3.zero;
                for (int k = 0; k < RAK_N; k++)
                {
                    Vector3 q = RakNokta(k, mer, bo, en), p = w + q, n, it = Vector3.zero; float d;
                    d = BasGir(p, r, out n); if (d > 0) it += n * d; d = GovGir(p + it, r, out n); if (d > 0) it += n * d; d = r + KATI_BOS - (p + it).y; if (d > 0) it.y += d; if (katiFile && (d = FileGir(p + it, r)) > 0) it.z += isMe ? -d : d;
                    if (!solRakette) { d = Kapsul(p + it, r, kE[0], kW[0] + kO[1], kv.el[1].w * wL * .8f, out n); if (d > 0) it += n * d; d = Kapsul(p + it, r, kS[0], kE[0], kv.ua[0] * wL, out n); if (d > 0) it += n * d; }
                    if (p.y < kBacak[0].position.y + .2f) for (int b = 0; b < 4; b++) { int j = (b >> 1) * 3 + (b & 1); d = Kapsul(p + it, r, kBacak[j].position, kBacak[j + 1].position, ((b & 1) == 0 ? kv.th[b >> 1] : kv.ca[b >> 1]) * wL, out n); if (d > 0) it += n * d; }
                    float m = it.magnitude; if (m < 1e-5f) continue; if (m > kal) { kal = m; kalan = it; }
                    var dq = Quaternion.FromToRotation(q, q + it); Q = dq * Q; mer = dq * mer; bo = dq * bo; en = dq * en;
                }
                if (kal < .002f) break;
            }
            if (Q != Quaternion.identity) { h.rotation = Q * h.rotation; kElQ[1] = h.rotation; }
            return kal;
        }
        readonly Quaternion[] katiA = new Quaternion[6], katiB = new Quaternion[6]; public float TaniKatiKal;   // son karede çözülemeyen giriş (m)
        // Sevinç pozunun bütün korumaları (eski zincirin yerine): w sevincin ağırlığı. w = 0'da rallinin korumasıyla aynı sonuç: geçişte sıçrama yok.
        void SevincKoru(string id, float w)
        {
            if (kv == null || w <= 0) { GovdeKoru(w); GirmeKoru(); BilekAnatomi(); RaketKoru(id, w); return; }
            if (!katiEsya) KatiEsya(); float we = w * w * (3 - 2 * w); KatiDunya(); AyakYere(we);
            float kt = Mathf.SmoothStep(0, 1, w / .6f); bool tam = kt > .999f; if (!tam) { for (int i = 0; i < 6; i++) katiB[i] = kKol[i].localRotation; GirmeKoru(); BilekAnatomi(); for (int i = 0; i < 6; i++) { katiA[i] = kKol[i].localRotation; kKol[i].localRotation = katiB[i]; } }
            KatiCoz(id != null && System.Array.IndexOf(SOL_RAKETTE, id) >= 0);
            if (!tam) for (int i = 0; i < 6; i++) kKol[i].localRotation = Quaternion.Slerp(katiA[i], kKol[i].localRotation, kt);
        }
        void KatiCoz(bool solRakette)
        {
            KatiDunya(); Transform LH = kKol[2], SH = kKol[5]; Vector3 solYer = SH.InverseTransformPoint(LH.position); Quaternion solDon = Quaternion.Inverse(SH.rotation) * LH.rotation; Vector3 kalan = Vector3.zero;
            KolOku(0); KolOku(1);
            for (int d = 0; d < 4; d++)
            {
                if (d > 0) { kW[1] += kalan; KolBoy(1); }
                KolCoz(1, 8, true); KolYaz(1, true); KolOku(1); KolEsyaIt(1);
                float k = 0; kalan = Vector3.zero; if (rBoyY > 0) k = RaketCoz(6, solRakette, out kalan);
                if (solRakette) { kW[0] = SH.TransformPoint(solYer); KolBoy(0); }
                if (d == 0) { KolYaz(0, false); KolOku(0); KolEsyaCevir(0); KolOku(0); }
                KolCoz(0, 8, false); KolYaz(0, false); KolOku(0); KolEsyaIt(0); if (solRakette) LH.rotation = SH.rotation * solDon;
                BilekAnatomi(); KolOku(0); KolOku(1);
                if (rBoyY > 0) { k = RaketKalan(out kalan); TaniKatiKal = k; if (k < .003f) break; } else break;
            }
        }
        // Bilek sınırından sonra raketin kalan girişi: bir sonraki turda el bu kadar taşınır.
        float RaketKalan(out Vector3 kalan)
        {
            Transform h = kKol[5]; Quaternion q = h.rotation; float k = RaketCoz(1, true, out kalan); h.rotation = q; kElQ[1] = q; return k;
        }
        // Taban zemine oturur: önce figür kalkar (iki ayağın daha az batanı kadar), kalan pay ayak bileğinden.
        void AyakYere(float w)
        {
            float a0 = float.MaxValue, a1 = float.MaxValue; for (int i = 0; i < kUC; i++) { a0 = Mathf.Min(a0, kUcK[i].TransformPoint(kUcC[i]).y); a1 = Mathf.Min(a1, kUcK[kUC + i].TransformPoint(kUcC[kUC + i]).y); }
            a0 = Mathf.Max(0, -a0) * w; a1 = Mathf.Max(0, -a1) * w; float m = Mathf.Min(a0, a1); if (m > 0) transform.position += Vector3.up * m;
            for (int s = 0; s < 2; s++) AyakTasi(s, Vector3.up * ((s == 0 ? a0 : a1) - m));
            // Ayak kilidi iki ayağı üst üste ya da çapraz bırakmış olabilir: baldırlar birbirine değmeyecek kadar açılır.
            Vector3 yan = Vector3.ProjectOnPlane(yaw.right, Vector3.up).normalized; float pay = (kv.ca[0] + kv.ca[1]) * 1.12f * wL;
            for (int i = 0; i < 3; i++)
            {
                float en = 0, yer = 1; for (int k = 0; k < 6; k++)
                {   // sağ baldırın noktaları sol baldıra göre; bilekte ayakkabı payı
                    float t = k * .2f; Vector3 p = Vector3.Lerp(kBacak[4].position, kBacak[5].position, t), a = kBacak[1].position, d = kBacak[2].position - a, q = p - (a + d * Mathf.Clamp01(Vector3.Dot(p - a, d) / Mathf.Max(1e-8f, d.sqrMagnitude)));
                    float x = Vector3.Dot(q, yan), py = pay * (1 + .45f * t * t), g = Mathf.Sqrt(Mathf.Max(0, py * py - (q - yan * x).sqrMagnitude)) - x; if (g > en) { en = g; yer = Mathf.Max(.35f, t); }   // bacaklar çaprazsa x < 0: sağ yine sağa
                }
                if (en < .001f) break; en = Mathf.Min(en, 1.2f * pay) * .5f * w / yer; AyakTasi(0, yan * -en); AyakTasi(1, yan * en);
            }
        }
        void AyakTasi(int s, Vector3 v)
        {
            if (v.sqrMagnitude < 2.5e-7f) return; Transform th = kBacak[s * 3], kn = kBacak[s * 3 + 1], ft = kBacak[s * 3 + 2]; var q = ft.rotation; Vector3 kutup = kn.position - (th.position + ft.position) * .5f;
            IK(th, kn, ft, ft.position + v, kutup.sqrMagnitude > 1e-6f ? kutup : yaw.forward); ft.rotation = q;
        }
    }
}
