// Hacimli saç raket ve el değince ezilir (2026-12-22, VurusYolu.cs'in devamı). Yol başın dışına alındıktan sonra bile Afro, Disko Bulutu gibi
// baştan 10 cm taşan saçlar hazırlıkta raketin yolunda duruyordu; raket saçın içinden geçiyor, saç kıpırdamıyordu. Şimdi raket kafası, sapı
// ve elin saçın içine giren noktaları yalnız altındaki saçı başa doğru yumuşakça bastırır, raket geçince saç geri kabarır. Ezilme sınırlıdır
// (saç kalınlığının EZ_ORAN'ına yumuşakça doyar, siluet korunur) ve zamanda yumuşaktır: ne bastırırken ne kabarırken tek karede atlar.
// Yalnız görünüş ve yalnız temas sürerken çalışır: değmeyen karede bir uzaklık karşılaştırması, sonra özgün ağ geri takılır. Ağ kopyası
// ilk değmede bir kez alınır, karede ayırma yok.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        const float EZ_PAY = .10f, EZ_GEN = .30f, EZ_YUM = .40f, EZ_KAT = .12f, EZ_ORAN = .70f, EZ_ALT = .07f, EZ_BAS = 26f, EZ_GERI = 7f;   // birim baş (~14 cm): raket payı, tam ezilen genişlik, yumuşak kenar, ezilen katmanın kalınlığı, en çok ezilen pay, kafatası üstünde kalan en az saç; bastırma ve geri kabarma hızı (1/sn)
        MeshFilter ezF; Mesh ezAsil, ezAg; Vector3[] ezV, ezY, ezS; float[] ezR, ezE, ezUst; float ezMax; bool ezKuruldu, ezAcik; Transform ezAksesuar; string SacHazir;
        Vector3 ezMer, ezEn, ezBoy; readonly Vector3[] ezN = new Vector3[36]; readonly float[] ezNr = new float[36], ezNg = new float[36];
        public float TaniEz { get; private set; }   // bu karede en çok ezilme (birim baş), ekran turu için
        void SacEzKur()
        {
            ezKuruldu = true; ezAksesuar = aksesuar; ezF = null; ezAcik = false; if (ezAg != null) Destroy(ezAg); ezAg = null; if (aksesuar == null || kafa == null || hakem) return;
            foreach (var f in aksesuar.GetComponentsInChildren<MeshFilter>())
            {
                if (f.sharedMesh == null || !f.sharedMesh.isReadable) continue;
                if (f.name == "sac") { ezF = f; break; }
                if (SacHazir != null && Aksesuar.Hazir(SacHazir) != null && f.sharedMesh == Aksesuar.Hazir(SacHazir).mesh) { ezF = f; break; }
            }
            if (ezF == null) return; ezAsil = ezF.sharedMesh; ezV = ezAsil.vertices; int n = ezV.Length; ezY = new Vector3[n]; ezS = new Vector3[n]; ezR = new float[n]; ezE = new float[n]; ezUst = new float[n]; ezMax = 0;
            for (int i = 0; i < n; i++) { var w = ezV[i] - SacAg.MERKEZ; float r = Mathf.Max(1e-5f, w.magnitude); ezY[i] = w / r; ezR[i] = r; ezUst[i] = Mathf.Max(1e-4f, (r - SacAg.Kafatasi(ezY[i]) - EZ_ALT) * EZ_ORAN); if (r > ezMax) ezMax = r; }
            var mf = kafa.GetComponent<MeshFilter>(); var b = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds : new Bounds(Vector3.zero, new Vector3(.2f, .26f, .01f)); Vector3 e = b.extents; ezMer = b.center;
            // raket kafasının iki geniş ekseni (ince eksen kordaj düzleminin dikidir)
            if (e.x <= e.y && e.x <= e.z) { ezEn = Vector3.up * e.y; ezBoy = Vector3.forward * e.z; } else if (e.y <= e.z) { ezEn = Vector3.right * e.x; ezBoy = Vector3.forward * e.z; } else { ezEn = Vector3.right * e.x; ezBoy = Vector3.up * e.y; }
        }
        // Uzak model (PlayerView.Uzak) saçın ağını değiştirirken ezik kopya takılı kalmasın: geçişten önce asıl ağ geri takılır, geçişten sonra asıl ağ
        // yenisidir. Sade saç aynı köşeleri kullanır (yalnız üçgen dizini farklı), bu yüzden köşe başına hesap ve sürmekte olan ezilme aynen geçerli.
        void SacEzBirak() { if (ezF != null && ezAcik) { ezAcik = false; ezF.sharedMesh = ezAsil; } }
        void SacEzAg()
        {
            if (ezF == null || ezF.sharedMesh == ezAsil) return; if (ezF.sharedMesh == null || ezF.sharedMesh.vertexCount != ezV.Length) { ezKuruldu = false; return; }
            ezAsil = ezF.sharedMesh; if (ezAg != null) Destroy(ezAg); ezAg = null;
        }
        int ezSay;
        void EzNokta(Transform k, Vector3 dunya, float pay)
        {
            var w = k.InverseTransformPoint(dunya) - SacAg.MERKEZ; float r = w.magnitude; if (r - pay > ezMax || r < .3f) return; var y = w / r;
            ezN[ezSay] = y; ezNg[ezSay] = r; ezNr[ezSay++] = Mathf.Max(r - pay, SacAg.Kafatasi(y) + .03f);
        }
        // Poz bütün korumalardan sonra kesinleşince çağrılır. dt 0: tek kare poz (geri kabarma beklenmez).
        void SacEz(float dt)
        {
            if (solak && aynaIc > 0) { ezIstek = true; ezDt = dt; return; }   // solakta görünen (aynalanmış) pozda, AynaKapat'ta
            if (!ezKuruldu || ezAksesuar != aksesuar) SacEzKur(); if (ezF == null || kKol == null || kKol[5] == null) return;
            Transform k = ezF.transform, h = kKol[solak ? 2 : 5]; Vector3 mer = kafa.TransformPoint(ezMer), el = h.position; ezSay = 0;
            float uz = (k.InverseTransformPoint(mer) - SacAg.MERKEZ).magnitude, uzEl = (k.InverseTransformPoint(el) - SacAg.MERKEZ).magnitude, sol = kKol[2] != null ? (k.InverseTransformPoint(kKol[solak ? 5 : 2].position) - SacAg.MERKEZ).magnitude : 9;
            if (uz < ezMax + 1.2f || uzEl < ezMax + .8f || sol < ezMax + .8f)
            {
                Vector3 a = kafa.TransformVector(ezEn), b = kafa.TransformVector(ezBoy), sap = mer - el;
                for (int i = 0; i < 12; i++) { float t = i * Mathf.PI / 6; EzNokta(k, mer + a * Mathf.Cos(t) + b * Mathf.Sin(t), EZ_PAY); }
                for (int i = 0; i < 4; i++) { float t = i * Mathf.PI / 2; EzNokta(k, mer + (a * Mathf.Cos(t) + b * Mathf.Sin(t)) * .5f, EZ_PAY); }
                EzNokta(k, mer, EZ_PAY); for (int i = 1; i <= 5; i++) EzNokta(k, el + sap * (i * .12f), EZ_PAY);
                for (int s = 0; s < 2; s++)
                {
                    Transform ua = kKol[s * 3], fa = kKol[s * 3 + 1], w = kKol[s * 3 + 2], p = kParmak != null ? kParmak[s * 4 + 2] : null; if (ua == null || w == null || fa == null) continue;
                    Vector3 W = w.position, F = fa.position; EzNokta(k, W, .30f); if (p != null) { var d = p.position - W; EzNokta(k, W + d * .9f, .36f); EzNokta(k, W + d * 1.7f, .30f); }
                    EzNokta(k, Vector3.Lerp(F, W, .35f), .30f); EzNokta(k, Vector3.Lerp(F, W, .65f), .30f); EzNokta(k, F, .32f); EzNokta(k, (ua.position + F) * .5f, .34f);
                }
            }
            if (ezSay == 0 && !ezAcik) { TaniEz = 0; return; }
            float bas = dt > 0 ? 1 - Mathf.Exp(-dt * EZ_BAS) : 1, geri = dt > 0 ? 1 - Mathf.Exp(-dt * EZ_GERI) : 1, en = 0;
            for (int i = 0; i < ezV.Length; i++)
            {
                float r = ezR[i], ez = 0, eski = ezE[i]; Vector3 y = ezY[i];
                for (int j = 0; j < ezSay; j++)
                {
                    float x = r - ezNr[j] + EZ_KAT; if (x <= 0) continue; float c = y.x * ezN[j].x + y.y * ezN[j].y + y.z * ezN[j].z; if (c <= .5f) continue;
                    float dik = ezNg[j] * Mathf.Sqrt(Mathf.Max(0, 1 - c * c)); if (dik >= EZ_GEN + EZ_YUM) continue;
                    float t = dik <= EZ_GEN ? 1 : 1 - (dik - EZ_GEN) / EZ_YUM; t = t * t * (3 - 2 * t);
                    float g = (x - EZ_KAT * x / (EZ_KAT + x)) * t; if (g > ez) ez = g;   // x → KAT·x/(KAT+x): katmanların sırası korunur, hepsi raketin altında kalır
                }
                if (ez > 0) ez = ezUst[i] * (1 - Mathf.Exp(-ez / ezUst[i]));   // sınıra yumuşakça doyar: ten görünmez, saçın biçimi kaybolmaz
                ez = eski + (ez - eski) * (ez > eski ? bas : geri);
                ezE[i] = ez; if (ez > en) en = ez; float q = r - ez; ezS[i] = SacAg.MERKEZ + y * q;
            }
            TaniEz = en;
            if (en < .004f) { if (ezAcik) { ezAcik = false; ezF.sharedMesh = ezAsil; System.Array.Clear(ezE, 0, ezE.Length); } return; }
            if (ezAg == null) { ezAg = Instantiate(ezAsil); ezAg.name = "sac_ez"; ezAg.MarkDynamic(); }
            ezAg.SetVertices(ezS); if (!ezAcik) { ezAcik = true; ezF.sharedMesh = ezAg; }
        }
    }
}
