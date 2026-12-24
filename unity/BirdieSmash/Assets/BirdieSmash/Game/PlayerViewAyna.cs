// Solak oyuncu (2026-12-24, yasin: "kullandığı raket elini seçebilmeli sağlak mı solak mı" · "bu sporun doğasında ve anatomisinde
// olacak şekilde"). Gerçek badmintonda solağın ayak işi ve vuruşu sağlağınkinin yan aynasıdır: hamle ve son adım hep raket bacağıyla,
// forehand/backhand köşeleri yer değiştirir, ön-arka geometrisi aynı kalır. Bu yüzden ikinci klip takımı yok, FBX'e dokunulmaz:
//  - Solağın bütün karesi x'i ters dünyada SAĞLAK gibi hesaplanır (KW, AynaGir): klip, uzanma, ayak kilidi, bilek sınırı, sevinç aynı yol.
//  - Kare bitince poz iskelette aynalanır: her kemik eşinin (…_l ↔ …_r) yerel dönüşünü x aynasıyla alır, orta kemikler kendisininkini.
//    Bağlama pozu 11 modelde de tam simetrik (ölçüm: eş kemik farkı < 0,01 mm, eş eksenler x aynası), bu yüzden eklem açıları birebir
//    sağlağınki kadar insan sınırının içindedir. Ağ, doku, yüz, saç ve formadaki yazı aynalanmaz: negatif ölçek yok, yazı düz okunur.
//  - Raket kendi düzlemine göre simetriktir; pozu sol ele, dönüşü düzgün (ters çevrilmemiş) olarak yazılır.
// Sonraki karenin hesabı aynalanmamış pozdan sürer (AynaAc saklananı geri yazar): kliplerin sürmediği kemik iki taraf arasında gidip gelmez.
// Maliyet yalnız solakta: kare başına ~55 kemiğin dönüşü okunup yazılır, ayırma yok. Sağlakta her çağrı ilk satırda döner.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        bool solak;   // bu figür raketi sol elde tutar (Gorunum.solak); Show'da Athlete.el ile aynı
        public bool Solak { get { return solak; } }
        int aynaIc; bool aynali;   // aynaIc > 0: sağlak hesabın içinde; aynali: kemiklerde şu an aynalanmış (görünen) poz var
        Transform[] aynaK; int[] aynaEs; Quaternion[] aynaQ; int aynaKok = -1, aynaHip = -1; Vector3 aynaHipP; Transform aynaPivot; Vector3 aynaPivP; Quaternion aynaPivQ;
        readonly List<Transform> aynaYan = new List<Transform>(); readonly List<Vector3> aynaYanP = new List<Vector3>(); readonly List<Quaternion> aynaYanQ = new List<Quaternion>();   // figür kökünün altındaki serbest parçalar (gölge, disk, sevinç eşyası) ve servis topu
        readonly List<Transform> aynaUst = new List<Transform>(); int aynaTop;   // ilk aynaTop tanesi servis topu, kalanı baş/göz işareti

        static Vector3 Ters(Vector3 v) { v.x = -v.x; return v; }
        static Quaternion Ters(Quaternion q) { return new Quaternion(q.x, -q.y, -q.z, q.w); }   // x aynası: M·R·M
        // Kort noktası hesap dünyasında (solakta x ters). Kit.W'nin sıfırı orta çizgidir.
        Vector3 KW(float x, float y, float z) { var v = Kit.W(x, y, z); if (solak) v.x = -v.x; return v; }
        float Yan { get { return solak ? -1 : 1; } }

        // Model kurulup kalibre edilince (eşyalar takılmadan önce) bir kez: kemik eşleri.
        void AynaKur(Gorunum gor)
        {
            solak = false; if (hakem || gor == null || !gor.solak || model == null || anim == null) return;
            var ad = new Dictionary<string, int>(); var l = new List<Transform>();
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) foreach (var b in r.bones) if (b != null && !ad.ContainsKey(b.name)) { ad[b.name] = l.Count; l.Add(b); }
            if (l.Count == 0) return; aynaK = l.ToArray(); aynaEs = new int[aynaK.Length]; aynaQ = new Quaternion[aynaK.Length];
            for (int i = 0; i < aynaK.Length; i++)
            {
                string n = aynaK[i].name; int j; bool L = n.EndsWith("_l", System.StringComparison.Ordinal), R = n.EndsWith("_r", System.StringComparison.Ordinal);
                if (!L && !R) { aynaEs[i] = i; if (aynaK[i] == kHip) aynaHip = i; continue; }
                if (!ad.TryGetValue(n.Substring(0, n.Length - 1) + (L ? "r" : "l"), out j)) { Debug.LogWarning("solak: eş kemik yok " + n + " (" + PrefabAdi + "), figür sağlak çizilir"); aynaK = null; return; }
                aynaEs[i] = j;
            }
            for (int i = 0; i < aynaK.Length; i++) { bool ust = false; for (int j = 0; j < aynaK.Length && !ust; j++) ust = j != i && aynaK[i].IsChildOf(aynaK[j]); if (!ust) { aynaKok = i; break; } }
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (t.name == "raket_pivot") { aynaPivot = t; break; }
            if (aynaKok < 0 || aynaHip < 0 || aynaPivot == null) { Debug.LogWarning("solak: iskelet eksik (" + PrefabAdi + "), figür sağlak çizilir"); aynaK = null; return; }
            // Maskotun bilekliği sağ ön kola derili: raket koluyla birlikte sola geçer (eş kemiğe bağlanır, ağ aynı).
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (Etiket(r.gameObject.name) == "bilek") { var b = r.bones; for (int i = 0; i < b.Length; i++) { int k; if (b[i] != null && ad.TryGetValue(b[i].name, out k)) b[i] = aynaK[aynaEs[k]]; } r.bones = b; }
            aynaUst.Clear(); aynaTop = 0;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.StartsWith("Cone__", System.StringComparison.Ordinal) || t.name.StartsWith("Sphere__mantar", System.StringComparison.Ordinal)) aynaUst.Insert(aynaTop++, t);
                else if (t.name.EndsWith("__isaret", System.StringComparison.Ordinal)) aynaUst.Add(t);
            }
            solak = true;
        }

        // Dışarıdan gelen yer ve açı hesap dünyasına (yalnız en dıştaki çağrıda; Ac'tan önce).
        void AynaGir(ref Vector3 pos, ref float yawDeg) { if (solak && aynaIc == 0) { pos.x = -pos.x; yawDeg = -yawDeg; } }

        // Hesabı aç: kemiklere aynalanmamış poz geri yazılır. İç içe çağrıda yalnız sayaç.
        void AynaAc()
        {
            if (!solak || aynaIc++ > 0 || !aynali) return; aynali = false;
            transform.position = Ters(transform.position); yaw.localRotation = Ters(yaw.localRotation);
            for (int i = 0; i < aynaK.Length; i++) aynaK[i].localRotation = aynaQ[i];
            aynaK[aynaHip].localPosition = aynaHipP; aynaPivot.localPosition = aynaPivP; aynaPivot.localRotation = aynaPivQ;
            for (int i = 0; i < aynaYan.Count; i++) if (aynaYan[i] != null) { aynaYan[i].localPosition = aynaYanP[i]; aynaYan[i].localRotation = aynaYanQ[i]; }
            aynaYan.Clear(); aynaYanP.Clear(); aynaYanQ.Clear();
        }

        // Hesap bitti: poz saklanır ve aynalanır.
        readonly Vector3[] aynaUstP = new Vector3[6]; readonly Quaternion[] aynaUstQ = new Quaternion[6];
        void AynaKapat(bool kurulum = false)
        {
            if (!solak || --aynaIc > 0) return; aynaIc = 0;
            var kok = aynaK[aynaKok]; Quaternion yq = yaw.rotation, kq = Quaternion.Inverse(yq) * kok.rotation; Vector3 kp = yaw.InverseTransformPoint(kok.position);
            // iskelet dışı nesneler: servis topu (klip sürer; yalnız görünürken), kurulumda baş/göz işaretleri (eşyanın önü onlardan)
            int sn = 0; for (int i = 0; i < aynaUst.Count && sn < aynaUstP.Length; i++) if (aynaUst[i].localScale.x > .001f && (kurulum || i < aynaTop)) { YanEkle(aynaUst[i]); sn++; }
            for (int i = 0; i < sn; i++) { aynaUstP[i] = yaw.InverseTransformPoint(aynaYan[i].position); aynaUstQ[i] = Quaternion.Inverse(yq) * aynaYan[i].rotation; }
            for (int i = 0; i < aynaK.Length; i++) aynaQ[i] = aynaK[i].localRotation;
            aynaHipP = aynaK[aynaHip].localPosition; aynaPivP = aynaPivot.localPosition; aynaPivQ = aynaPivot.localRotation;

            transform.position = Ters(transform.position); yaw.localRotation = Ters(yaw.localRotation); yq = yaw.rotation;
            for (int i = 0; i < aynaK.Length; i++) if (i != aynaKok) aynaK[i].localRotation = Ters(aynaQ[aynaEs[i]]);
            kok.position = yaw.TransformPoint(Ters(kp)); kok.rotation = yq * Ters(kq);
            aynaK[aynaHip].localPosition = Ters(aynaHipP);
            // raket: hiyerarşide sağ elin altında kalır, yeri ve dönüşü sol elden
            Transform el = kKolAyna(); aynaPivot.position = el.TransformPoint(Ters(aynaPivP)); aynaPivot.rotation = el.rotation * Ters(aynaPivQ);
            for (int i = 0; i < sn; i++) { aynaYan[i].position = yaw.TransformPoint(Ters(aynaUstP[i])); aynaYan[i].rotation = yq * Ters(aynaUstQ[i]); }
            // figür kökünün serbest çocukları (kökün ekseninde yan yer değiştirir)
            YanCevir(shadow); YanCevir(takimDisk);
            if (esyaKok != null && esyaKok.gameObject.activeSelf) { YanCevir(canK); YanCevir(karTop); YanCevir(roket); if (roketIz != null) for (int i = 0; i < roketIz.Length; i++) YanCevir(roketIz[i]); if (kivilcim != null) for (int i = 0; i < kivilcim.Length; i++) YanCevir(kivilcim[i]); }
            aynali = true;
            if (ezIstek) { ezIstek = false; SacEz(ezDt); }   // saç ezilmesi görünen rakete göre (saç aynalanmaz)
        }
        Transform aynaElSol; Transform kKolAyna() { if (aynaElSol == null) aynaElSol = aynaK[aynaEs[System.Array.IndexOf(aynaK, aynaPivot.parent)]]; return aynaElSol; }
        void YanEkle(Transform t) { aynaYan.Add(t); aynaYanP.Add(t.localPosition); aynaYanQ.Add(t.localRotation); }
        void YanCevir(Transform t) { if (t == null) return; YanEkle(t); t.localPosition = Ters(t.localPosition); t.localRotation = Ters(t.localRotation); }
        bool ezIstek; float ezDt;

        // Yüz ifadesi kafanın kendi yerelinde: aynada bakış yönü ve tek yanlı kanallar yer değiştirir.
        YuzIfade YuzTers(YuzIfade f)
        {
            if (!solak) return f; f.bakYan = -f.bakYan; float a = f.kasSol; f.kasSol = f.kasSag; f.kasSag = a; a = f.siritSol; f.siritSol = f.siritSag; f.siritSag = a; return f;
        }
    }
}
