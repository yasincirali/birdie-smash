// Poz sürekliliği (2026-12-28, yasin: "akıcılık, animasyonlarda sıkıcılık, performans konusunda sorun olmaması gerekiyor"): oyunun kendi maçı kare
// kare ölçüldüğünde eklemler bir karede 20–120° atlıyordu; klip aynı kalırken ayak işi katmanı değişince, düzeltme katmanı (üst kol, uzanma, ayak
// kilidi) açılıp kapanınca. Çözüm animasyonda bilinen "eylemsizlik": atlayan eklemin eski yönü kaybolmaz, aradaki fark SURE içinde söner. Süren
// hareket (salınım, adım) gecikmez: yalnız önceki karelerin hızına göre beklenmedik sıçrama tutulur. Kare başına ayırma yok; Core'a dokunmaz.
using UnityEngine;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        sealed class Eylem
        {
            const float SURE = .13f, EN_AZ = 7f, HIZ = 480f, ORAN = 2.2f;   // sn; ° + °/sn·dt: bir karede olağan sayılan dönüş; önceki kareye oran
            readonly Quaternion[] hedef, fark; readonly float[] adim, sure; readonly bool[] acik; int dolu;
            public int TaniSay;
            public Eylem(int n) { hedef = new Quaternion[n]; fark = new Quaternion[n]; adim = new float[n]; sure = new float[n]; acik = new bool[n]; }
            public void Sifirla() { dolu = 0; for (int i = 0; i < acik.Length; i++) acik[i] = false; }
            // kalan: farkın en çok ne kadarı gösterilsin (temasa yaklaşırken 0'a iner: raket topu bulur)
            public void Uygula(Transform[] j, int bas, int son, float dt, float kalan = 1)
            {
                float sinir = EN_AZ + HIZ * dt;
                for (int i = bas; i < son; i++)
                {
                    var t = j[i]; if (t == null) continue;
                    Quaternion h = t.localRotation;
                    if (dolu > 1)
                    {
                        float a = Quaternion.Angle(hedef[i], h);
                        if (a > sinir && a > adim[i] * ORAN && kalan > .01f)
                        {   // sıçrama: gösterilen yön kaldığı yerden sürer
                            Quaternion gor = acik[i] ? hedef[i] * Quaternion.Slerp(Quaternion.identity, fark[i], Pay(sure[i])) : hedef[i];
                            fark[i] = Quaternion.Inverse(h) * gor; sure[i] = 0; acik[i] = true; a = adim[i]; TaniSay++;
                        }
                        adim[i] = Mathf.Max(a, adim[i] * .5f);
                    }
                    else adim[i] = 0;
                    hedef[i] = h;
                    if (!acik[i]) continue;
                    sure[i] += dt / SURE; if (sure[i] >= 1) { acik[i] = false; continue; }
                    t.localRotation = h * Quaternion.Slerp(Quaternion.identity, fark[i], Pay(sure[i]) * kalan);
                }
            }
            public void Bitir() { if (dolu < 2) dolu++; }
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
        void AkisTaban(float dt)
        {
            if (hakem || model == null || kHip == null) return; if (akisJ == null) AkisKur();
            if (dt > .1f) { akisTaban.Sifirla(); akisSon.Sifirla(); } if (dt <= 0) return;
            akisTaban.Uygula(akisJ, 0, akisUst, dt);
            for (int i = 0; i < 2; i++) akisTaban.Uygula(akisJ, akisUst + i * 3, akisUst + i * 3 + 3, dt, kilitli[i] ? 0 : 1);   // basan ayak klipteki yerinde kalır (kayma ölçümü)
            akisTaban.Bitir();
        }
        // Bütün düzeltmelerden sonra: açılıp kapanan katmanın farkı. Raket kolu ve gövde vuruşta (temasa .1 sn kala ve takibin başında) serbesttir.
        void AkisSon(float dt, bool vurus, float kalan)
        {
            if (hakem || akisJ == null || dt <= 0) return;
            int sag = akisAlt + 3;
            akisSon.Uygula(akisJ, 0, akisAlt, dt, vurus ? kalan : 1); akisSon.Uygula(akisJ, akisAlt, sag, dt); akisSon.Uygula(akisJ, sag, akisUst, dt, vurus ? kalan : 1);
            akisSon.Bitir();   // bacaklar burada yumuşatılmaz: basan ayağı kilit (AyakKilit) yerinde tutar
        }
        public int TaniAkis { get { return akisSon == null ? 0 : akisTaban.TaniSay + akisSon.TaniSay; } }
    }
}
