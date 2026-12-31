#if UNITY_EDITOR || DEVELOPMENT_BUILD || BIRDIE_TEST
// Servis ölçümü (2026-12-31, yasin'in servis yönergesi §6, §13, §16–17). Servis laboratuvarı (ServisLab) ve Unity'siz servis testi
// (tool/unity_test/servis) aynı kodu okur: ekranda görülen sayı ile testin geçirdiği sayı aynıdır. Ürün derlemesine girmez.
// Ölçüler kare çizildikten sonraki, görünen pozdan alınır (solakta aynalanmış pozdan); hiçbir şeyi değiştirmez.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    // Raketin başvuru noktaları (dünya, m), modelin kendi ağından.
    public struct RaketNoktalari { public Vector3 GripBottom, GripCenter, GripTop, ShaftStart, ShaftEnd, StringBedCenter, StringBedNormal, RacketHeadTop, RacketHeadLeft, RacketHeadRight, Shaft; }
    public struct ServisOlcumu
    {
        public RaketNoktalari r; public bool temas;               // temas: servis bu karede ya da daha önce çıktı
        public Vector3 temasYeri, cikis, mantar, agirlik;         // görünen temas yeri, topun görünen çıkış yönü, topun mantarı, yaklaşık ağırlık merkezi
        public float yuz, saftDik, mantarTel, mantarOrta;         // tel yüzünün çıkış yönünden sapması (°), sapın tel normaline dikliği (°, 90 = dik), mantarın tele boşluğu ve tel ortasından uzaklığı (mm)
        public float bilekBuk, bilekYan, onKol, dirsek, omuz;     // raket kolu (°): bilek + avuca / + başparmak yanına, ön kolun dönüşü, dirsek (180 = düz), üst kolun gövdeyle açısı
        public float bilekDuzelt, dizSol, dizSag, govde, legen;   // anatomi sınırının düzelttiği açı (°), dizler (180 = düz), göğsün ve leğenin dönüklüğü (° dünya)
        public float topAlt, topUst, topUstGercek;                // topun yerden yüksekliği (m): çizilen top ve gerçek boyda top (tüyün tepesi; 1,15 m kuralı buna bakar)
        public float kafaYer, kafaGovde, ayakSol, ayakSag;        // raket kafasının yere ve gövde eksenine en yakın noktası (m), ayak ucunun yerden yüksekliği (m)
    }
    public partial class PlayerView
    {
        public const float TOP_BOY = .085f, TOP_MANTAR = .0135f;   // gerçek tüy topu: boy, mantar yarıçapı (m)
        public const float LAB_DUS = ST_DUS, LAB_DUSK = ST_DUSK;   // topun bırakılmasından temasa (sn)
        RaketSekil.Cerceve labC; bool labCer, labVar; Transform labSap; Vector3 labT, labN;
        public bool RaketOku(out RaketNoktalari n)
        {
            n = default(RaketNoktalari); if (!labCer) { if (!RaketSekil.CerceveBul(model, out labC)) return false; labCer = true; foreach (var x in model.GetComponentsInChildren<MeshFilter>(true)) if (x.name.StartsWith("raket_sap")) labSap = x.transform; }
            var t = labC.tel.transform; Vector3 L = t.TransformVector(labC.L), S = t.TransformVector(labC.S); n.Shaft = L.normalized; n.StringBedCenter = t.TransformPoint(labC.c0); n.StringBedNormal = Vector3.Cross(L, S).normalized;
            n.RacketHeadTop = n.StringBedCenter + L * labC.a; n.RacketHeadRight = n.StringBedCenter + S * labC.b; n.RacketHeadLeft = n.StringBedCenter - S * labC.b; n.ShaftEnd = n.StringBedCenter - L * labC.a;
            float alt = 0, ust = 1; if (labSap != null)
            {   // tutma yeri: kendi ağının sap boyunca iki ucu
                var b = labSap.GetComponent<MeshFilter>().sharedMesh.bounds; alt = 9; ust = -9;
                for (int i = 0; i < 8; i++) { var v = labSap.TransformPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i >> 1 & 1) * 2 - 1, (i >> 2 & 1) * 2 - 1))); float u = Vector3.Dot(v - n.StringBedCenter, n.Shaft); alt = Mathf.Min(alt, u); ust = Mathf.Max(ust, u); }
            }
            n.GripBottom = n.StringBedCenter + n.Shaft * alt; n.GripTop = n.ShaftStart = n.StringBedCenter + n.Shaft * ust; n.GripCenter = (n.GripBottom + n.GripTop) * .5f; return true;
        }
        // Eklem yerleri (laboratuvarın iskelet çizimi): omuz, dirsek, el × 2, kalça, diz, bilek × 2. Dizi çağıranındır.
        public Transform LabKemik(int i) { if (kKol == null || kBacak == null) ZincirKur(); return i < 6 ? kKol[i] : i < 12 ? kBacak[i - 6] : i == 12 ? kHip : i == 13 ? (kOmurga.Count > 0 ? kOmurga[kOmurga.Count - 1] : null) : kHead; }
        // Ayak ucu (burnun yere bastığı yer): ayak düz basarken bir kez ölçülür, sonra ayakla birlikte döner; topuk kalkınca burun yerinde kalmalı.
        readonly Vector3[] labUc = new Vector3[2];
        public Vector3 LabAyakUcu(int i)
        {
            var f = kBacak[i * 3 + 2]; if (labUc[i] == Vector3.zero) { Vector3 b = f.rotation * ayakBurun[i]; b.y = 0; labUc[i] = Quaternion.Inverse(f.rotation) * (b.normalized * SD_BURUN - Vector3.up * (f.position.y - transform.position.y)); }
            return f.position + f.rotation * labUc[i];
        }
        // Boştaki elin raket kafasına uzaklığı (m; bilek, parmak kökü, parmak ucu): kafa düz bir disk sayılır.
        // Kolun (0 sol, 1 sağ kemik zinciri) gövde kesitlerine en derin girişi (m; ≤ 0 girmiyor): GovdeKoru'nun okuduğu ölçü.
        public float LabKolGir(int k) { if (govdeN == 0) return 0; GovdeDunya(); return KolGovdeGir(k); }
        public float LabElRaket(RaketNoktalari r)
        {
            int f = solak ? 1 : 0; float en = 9, R = (r.RacketHeadTop - r.StringBedCenter).magnitude; Vector3 k = kParmak[f * 4 + 2].position, u = kParmak[f * 4 + 3].position;
            for (int i = 0; i < 4; i++) { Vector3 v = (i == 0 ? kKol[f * 3 + 2].position : i == 1 ? k : i == 2 ? u : u * 1.5f - k * .5f) - r.StringBedCenter; float h = Vector3.Dot(v, r.StringBedNormal), y = Mathf.Max(0, (v - r.StringBedNormal * h).magnitude - R); en = Mathf.Min(en, Mathf.Sqrt(h * h + y * y)); }
            return en;
        }
        public Vector3 LabKutup(bool raket) { int k = raket != solak ? 3 : 0; return (kKol[k + 1].position - (kKol[k].position + kKol[k + 2].position) * .5f).normalized; }   // dirseğin gerçekte açıldığı yön

        public bool ServisOlc(Athlete o, Match M, Transform topMantar, out ServisOlcumu m)
        {
            m = default(ServisOlcumu); if (!RaketOku(out m.r)) return false; if (!parmakKuruldu) ParmakKur(); if (kKol == null || kBacak == null) ZincirKur(); int s = solak ? 0 : 1; Transform S = kKol[s * 3], E = kKol[s * 3 + 1], H = kKol[s * 3 + 2];
            m.temas = M.s != null && M.s.serve && M.s.from == Kim; float x, y, z;
            if (o.svAnim != null && o.svAnim.plan != null) { var p = o.svAnim.plan; p.GorHiz(out x, out y, out z); labT = Kit.W(p.hx + p.gx, p.hy + p.gy, p.hz + p.gz); labN = new Vector3(x, z, -y).normalized; labVar = true; }
            else if (!m.temas && skAn < 0) labVar = false;
            m.temasYeri = labVar ? labT : m.r.StringBedCenter; m.cikis = labVar ? labN : new Vector3(0, .3f, isMe ? 1 : -1).normalized; m.mantar = topMantar != null ? topMantar.position : m.temasYeri;   // çıkış plandan: takipte de aynı karşılaştırma
            Vector3 n = m.r.StringBedNormal; if (Vector3.Dot(n, m.cikis) < 0) n = -n; m.r.StringBedNormal = n; m.yuz = Vector3.Angle(n, m.cikis); m.saftDik = Vector3.Angle(n, m.r.Shaft);
            Vector3 D = m.temasYeri - m.r.StringBedCenter; m.mantarTel = (Vector3.Dot(D, n) - MANTAR) * 1000; m.mantarOrta = Vector3.ProjectOnPlane(D, n).magnitude * 1000;
            LabBilek(s, out m.bilekBuk, out m.bilekYan); m.dirsek = Vector3.Angle(S.position - E.position, H.position - E.position); Transform gg = kOmurga.Count > 0 ? kOmurga[kOmurga.Count - 1] : kHip; m.omuz = Vector3.Angle(E.position - S.position, kHip.position - gg.position);
            Vector3 a = (H.position - E.position).normalized; m.onKol = Vector3.Angle(Vector3.ProjectOnPlane(S.position - E.position, a), Vector3.ProjectOnPlane(kParmak[s * 4].position - kParmak[s * 4 + 1].position, a)); m.bilekDuzelt = TaniBilekEl[1];
            m.dizSol = Vector3.Angle(kBacak[0].position - kBacak[1].position, kBacak[2].position - kBacak[1].position); m.dizSag = Vector3.Angle(kBacak[3].position - kBacak[4].position, kBacak[5].position - kBacak[4].position);
            Vector3 om = kKol[3].position - kKol[0].position, kl = kBacak[3].position - kBacak[0].position; m.govde = Mathf.Atan2(-om.z, om.x) * Mathf.Rad2Deg; m.legen = Mathf.Atan2(-kl.z, kl.x) * Mathf.Rad2Deg;
            float yer = transform.position.y; m.topAlt = m.temasYeri.y - yer - TOP_MANTAR * 3.2f; m.topUst = m.temasYeri.y - yer + ShuttleView.L; m.topUstGercek = m.temasYeri.y - yer + TOP_BOY;
            m.kafaYer = Mathf.Min(Mathf.Min(m.r.RacketHeadTop.y, m.r.ShaftEnd.y), Mathf.Min(m.r.RacketHeadLeft.y, m.r.RacketHeadRight.y)) - yer; m.kafaGovde = 9;
            for (int i = 2; i <= 10; i++)
            {
                Vector3 v = Vector3.Lerp(H.position, m.r.StringBedCenter, i / 10f); if (v.y - yer > 1.5f) continue; Vector3 e = Vector3.Lerp(kHip.position, gg.position, Mathf.Clamp01((v.y - kHip.position.y) / Mathf.Max(.05f, gg.position.y - kHip.position.y)));
                m.kafaGovde = Mathf.Min(m.kafaGovde, new Vector2(v.x - e.x, v.z - e.z).magnitude - (i >= 9 ? .1f : 0));
            }
            m.ayakSol = kBacak[2].position.y - yer; m.ayakSag = kBacak[5].position.y - yer;
            // Ağırlık merkezi: bölüm kütle payları (Winter; baş .08, gövde .5, üst kol .028, ön kol + el .022, uyluk .1, baldır + ayak .061). Oyuncak oranında yaklaşık.
            Vector3 c = kHead.position * .08f + (kHip.position + gg.position) * .25f; for (int i = 0; i < 2; i++) { int k = i * 3; c += (kKol[k].position + kKol[k + 1].position) * .014f + (kKol[k + 1].position + kKol[k + 2].position) * .011f + (kBacak[k].position + kBacak[k + 1].position) * .05f + (kBacak[k + 1].position + kBacak[k + 2].position) * .0305f; }
            m.agirlik = c / 1.002f; return true;
        }
        void LabBilek(int s, out float fl, out float rd)
        {
            Transform fa = kKol[s * 3 + 1], h = kKol[s * 3 + 2]; Vector3 W = h.position, dh = (kParmak[s * 4 + 2].position - W).normalized, k = Vector3.ProjectOnPlane(kParmak[s * 4].position - kParmak[s * 4 + 1].position, dh).normalized, n = Vector3.Cross(dh, k), c = Vector3.ProjectOnPlane(kParmak[s * 4 + 3].position - kParmak[s * 4 + 2].position, dh);
            if (Vector3.Dot(c, n) < 0) n = -n; Vector3 df = (W - fa.position).normalized; float z = Vector3.Dot(df, dh); fl = Mathf.Atan2(-Vector3.Dot(df, n), z) * Mathf.Rad2Deg; rd = Mathf.Atan2(-Vector3.Dot(df, k), z) * Mathf.Rad2Deg;
        }
    }
}
#endif
