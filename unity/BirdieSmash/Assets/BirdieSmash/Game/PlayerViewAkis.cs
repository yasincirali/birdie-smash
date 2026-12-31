// Poz sürekliliği (2026-12-28, yasin: "akıcılık, animasyonlarda sıkıcılık, performans konusunda sorun olmaması gerekiyor"): maç kare kare ölçüldüğünde
// eklemler bir karede 20–120° atlıyordu; klip aynı kalırken ayak işi katmanı değişince, düzeltme katmanı (üst kol, uzanma, ayak kilidi) açılıp
// kapanınca. Çözüm animasyonda bilinen "eylemsizlik": atlayan kemiğin eski yönü kaybolmaz, aradaki fark SURE içinde söner. Süren hareket (salınım,
// adım) gecikmez: yalnız önceki karelerin hızına göre beklenmedik sıçrama tutulur. Yönler figürün köküne göre okunur, üst kemikten alta yazılır: üst
// kol kendi ekseninde dönüp ön kol geri alınca (görünmeyen dönüş) el ve raket yerinde kalır. Kare başına ayırma yok; Core'a dokunmaz.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        sealed class Eylem
        {
            const float SURE = .13f, EN_AZ = 7f, HIZ = 480f, ORAN = 2.2f;   // sn; ° + °/sn·dt: bir karede olağan sayılan dönüş; önceki kareye oran
            readonly Quaternion[] hedef, fark, yeni; readonly float[] adim, sure; readonly bool[] acik; int dolu;
            public readonly float[] Kalan; public readonly bool[] Tut;   // farkın ne kadarı gösterilsin (temasta raket kolu 0: raket topu bulur) · yeni sıçrama tutulsun mu
            public int TaniSay; public bool Suruyor;   // son karede söndürülen fark var
            public Eylem(int n) { hedef = new Quaternion[n]; fark = new Quaternion[n]; yeni = new Quaternion[n]; adim = new float[n]; sure = new float[n]; acik = new bool[n]; Kalan = new float[n]; Tut = new bool[n]; }
            public void Sifirla() { dolu = 0; for (int i = 0; i < acik.Length; i++) acik[i] = false; }
            public void Uygula(Transform[] j, Quaternion kok, float dt)
            {
                float sinir = EN_AZ + HIZ * dt; Quaternion ters = Quaternion.Inverse(kok); int ilk = -1;
                for (int i = 0; i < j.Length; i++)
                {
                    if (j[i] == null) continue;
                    Quaternion h = ters * j[i].rotation; float a = dolu > 0 ? Quaternion.Angle(hedef[i], h) : 0;
                    if (dolu > 1 && a > sinir && a > adim[i] * ORAN && Tut[i])
                    {   // sıçrama: gösterilen yön kaldığı yerden sürer
                        Quaternion gor = acik[i] ? hedef[i] * Quaternion.Slerp(Quaternion.identity, fark[i], Pay(sure[i])) : hedef[i];
                        fark[i] = Quaternion.Inverse(h) * gor; sure[i] = 0; acik[i] = true; a = adim[i]; TaniSay++;
                    }
                    if (a > .01f) adim[i] = Mathf.Max(a, adim[i] * .5f);   // vuruş duraklaması (aynı kare birkaç kez) hızı unutturmaz
                    hedef[i] = h; yeni[i] = h;
                    if (!acik[i]) continue;
                    sure[i] += dt / SURE; if (sure[i] >= 1) { acik[i] = false; continue; }
                    if (ilk < 0) ilk = i; yeni[i] = h * Quaternion.Slerp(Quaternion.identity, fark[i], Pay(sure[i]) * Kalan[i]);
                }
                if (dolu < 2) dolu++;
                Suruyor = ilk >= 0; if (Suruyor) for (int i = ilk; i < j.Length; i++) if (j[i] != null) j[i].rotation = kok * yeni[i];
            }
            static float Pay(float u) { return 1 - u * u * (3 - 2 * u); }
        }
        Transform[] akisJ; int akisAlt, akisUst; Eylem akisTaban, akisSon;   // sıra: leğen, omurga.., baş | sol kol | sağ kol | bacaklar
        void AkisKur()
        {
            if (kBacak == null || kKol == null) ZincirKur();
            var l = new System.Collections.Generic.List<Transform>(20); l.Add(kHip); l.AddRange(kOmurga); l.Add(kHead); akisAlt = l.Count; l.AddRange(kKol); akisUst = l.Count; l.AddRange(kBacak);
            akisJ = l.ToArray(); akisTaban = new Eylem(akisJ.Length); akisSon = new Eylem(akisJ.Length);
        }
        // Örneklenen poz: ayak işi katmanı ya da klip bir karede değişince gövde sürer. Temas ve kilit katmanları bunun üstüne çözer, raket topu yine bulur.
        void AkisTaban(Athlete o, float dt)
        {
            if (hakem || model == null || kHip == null) return; if (akisJ == null || akisJ[0] != kHip) AkisKur();
            if (dt > .1f || o.sw >= 1 && ServisKlibi(cur)) { akisTaban.Sifirla(); akisSon.Sifirla(); } if (dt <= 0) return;   // servisin temas karesi: poz çözümün kendisi (takılan karede de raket topta)
            bool salinim = o.sw > .3f || o.sw <= 0 && o.prepT < .1f;   // salınımda ve takipte gövde ile kollar klibin kendi hızında: vuruş yumuşamaz
            for (int i = 0; i < akisJ.Length; i++) { akisTaban.Kalan[i] = 1; akisTaban.Tut[i] = i >= akisUst ? smE == 0 : i == 0 || !salinim; }   // basan ayak klipteki yerinde kalır
            akisTaban.Uygula(akisJ, yaw.rotation, dt);
        }
        // Bütün düzeltmelerden sonra: açılıp kapanan katmanın farkı. Temasa .1 sn kala, takibin başında ve servis salınımında gövde ile raket kolu çözümün
        // kendisidir (hareketi azaltta hızlı salınımı düzeltirken kolu omzun içinden geçiriyordu).
        void AkisSon(Athlete o, float dt)
        {
            if (hakem || akisJ == null || dt <= 0) return;
            float w = o.sw > 0 ? Mathf.Clamp01((.6f - o.sw) / .25f) : o.svAnim != null ? Mathf.Clamp01(1 - o.svAnim.t / .08f) : float.IsNaN(o.prepT) ? 1 : Mathf.Clamp01((o.prepT - .02f) / .1f);
            for (int i = 0; i < akisJ.Length; i++) { float k = i >= akisUst ? 0 : i >= akisAlt && i < akisAlt + 3 ? 1 : w; akisSon.Kalan[i] = k; akisSon.Tut[i] = k > .99f; }   // bacaklar burada yumuşatılmaz: basan ayağı kilit (AyakKilit) yerinde tutar
            akisSon.Uygula(akisJ, yaw.rotation, dt); if (akisSon.Suruyor) BilekAnatomi();   // ara karede de bilek insan sınırında
        }
        public int TaniAkis { get { return akisSon == null ? 0 : akisTaban.TaniSay + akisSon.TaniSay; } }
    }
}
