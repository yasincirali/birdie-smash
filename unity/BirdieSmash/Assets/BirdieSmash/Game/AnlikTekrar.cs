// Anlık tekrar (2026-12-20, öneri belgesi #9; yasin "Hepsine başla", maç sonu "Maçın anı" düğmesi geri gelmez: "Önerilerin gibi
// ilerle"). Oyuncunun smaçla aldığı sayıdan ya da 12+ vuruşluk ralliyi kazandığı sayıdan sonra, sevinç bitince 2-3 sn yandan
// ağır çekim; dokununca geçilir. 19 Kasım'da kaldırılan Maçın anı (MacAni) klip + faz kaydediyordu; oynatma canlı görüntüden
// farklıydı (alt beden katmanı, üst kol, gövde dönüşü katmanları yeniden kurulmuyordu). Burada GÖRÜNEN poz kaydedilir: iki
// figürün ve topun bütün dönüşüm ağacı (kemikler, raket, aksesuar, gölge, takım diski) her karede yerel konum + dönüş olarak,
// PlayerView/ShuttleView işini bitirdikten sonra. Oynatma aynı değerleri geri yazar; ayak işi ve vuruş animasyonu canlıdaki
// karenin aynısıdır (yasin kuralı: ayak ve vuruş animasyonu net görünür). Simülasyon yeniden koşulmaz, Core'a dokunmaz.
//  - Bellek: halka tampon, KARE kare (60 Hz'de ~3 sn) × düğüm sayısı; maç başında bir kez ayrılır, karede ayırma yok.
//  - Zaman damgası ölçeksiz gerçek saat (oyunun kendi vuruş ağır çekimi kayıtta olduğu gibi kalır), 60 Hz'den sık kare atlanır.
//  - Oynatmada kareler arası ara değer (konum Lerp, dönüş Slerp): 0,55x ağır çekimde basamak görünmesin.
//  - Etkin/edilgin (SetActive) durumu da kaydedilir (topun hareket bulanıklığı kopyaları, yüz ifadesi); yalnız değişince yazılır.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public class AnlikTekrar
    {
        public const int HZ = 60, KARE = 240;   // 4 sn
        const float ORN = 1f / HZ;
        Transform[] dugum = new Transform[0]; GameObject[] go = new GameObject[0]; int n;
        Vector3[] p = new Vector3[0]; Quaternion[] q = new Quaternion[0]; bool[] ak = new bool[0];
        readonly float[] zt = new float[KARE];
        int bas, say; float saat, birik;
        Object kA, kB, kC;   // tamponun kurulduğu görünümler (rakip her maç yeniden kurulur)
        public float Saat { get { return saat; } }
        public int Say { get { return say; } }
        public int Dugum { get { return n; } }

        // Görünümler değiştiyse (yeni maç, yeni rakip, model) düğüm listesi ve tampon yeniden kurulur.
        public void Kur(Transform a, Transform b, Transform c)
        {
            if (a == kA && b == kB && c == kC && n > 0) { Sifirla(); return; }
            kA = a; kB = b; kC = c; var l = new List<Transform>(512);
            foreach (var k in new[] { a, b, c }) if (k != null) l.AddRange(k.GetComponentsInChildren<Transform>(true));
            n = l.Count; dugum = l.ToArray(); go = new GameObject[n]; for (int i = 0; i < n; i++) go[i] = dugum[i].gameObject;
            p = new Vector3[KARE * n]; q = new Quaternion[KARE * n]; ak = new bool[KARE * n]; Sifirla();
        }
        public void Sifirla() { bas = 0; say = 0; birik = 0; }
        public bool Gecerli(Transform a, Transform b, Transform c) { return a == kA && b == kB && c == kC && n > 0; }

        public void Kaydet(float dt)
        {
            saat += dt; birik += dt; if (birik < ORN && say > 0) return; birik = Mathf.Min(birik - ORN, ORN); if (birik < 0) birik = 0;
            int k = (bas + say) % KARE; if (say < KARE) say++; else bas = (bas + 1) % KARE;
            zt[k] = saat; int o = k * n;
            for (int i = 0; i < n; i++)
            {
                var t = dugum[i]; if (t == null) { ak[o + i] = false; continue; }
                p[o + i] = t.localPosition; q[o + i] = t.localRotation; ak[o + i] = go[i].activeSelf;
            }
        }

        // Tampondaki en eski ve en yeni zaman.
        public float Ilk { get { return say > 0 ? zt[bas] : 0; } }
        public float Son { get { return say > 0 ? zt[(bas + say - 1) % KARE] : 0; } }

        // t zamanındaki pozu yazar (tampon içinde kenetlenir). Etkin durumu en yakın önceki kareden.
        public void Uygula(float t)
        {
            if (say == 0) return;
            if (t <= Ilk) { Yaz(bas, bas, 0); return; }
            if (t >= Son) { int s = (bas + say - 1) % KARE; Yaz(s, s, 0); return; }
            int lo = 0, hi = say - 1;
            while (hi - lo > 1) { int m = (lo + hi) >> 1; if (zt[(bas + m) % KARE] <= t) lo = m; else hi = m; }
            int a = (bas + lo) % KARE, b = (bas + hi) % KARE; float d = zt[b] - zt[a];
            Yaz(a, b, d > 1e-5f ? Mathf.Clamp01((t - zt[a]) / d) : 0);
        }
        void Yaz(int a, int b, float f)
        {
            int oa = a * n, ob = b * n;
            for (int i = 0; i < n; i++)
            {
                var t = dugum[i]; if (t == null) continue;
                bool e = ak[oa + i]; if (go[i].activeSelf != e) go[i].SetActive(e);
                if (f <= 0) { t.localPosition = p[oa + i]; t.localRotation = q[oa + i]; }
                else { t.localPosition = Vector3.Lerp(p[oa + i], p[ob + i], f); t.localRotation = Quaternion.Slerp(q[oa + i], q[ob + i], f); }
            }
        }
        // Görünüm kökünün t zamanındaki yeri (2026-12-22, yayın kurgusu kamerayı kayıttan önceden çözer: Core/TekrarKurgu). Hiçbir
        // dönüşüme yazmaz. a kökünün indisi KokNo ile bir kez bulunur.
        public int KokNo(Transform t) { for (int i = 0; i < n; i++) if (dugum[i] == t) return i; return -1; }
        public Vector3 Konum(int no, float t)
        {
            if (say == 0 || no < 0 || no >= n) return Vector3.zero;
            if (t <= Ilk) return p[bas * n + no]; if (t >= Son) return p[(bas + say - 1) % KARE * n + no];
            int lo = 0, hi = say - 1; while (hi - lo > 1) { int m = (lo + hi) >> 1; if (zt[(bas + m) % KARE] <= t) lo = m; else hi = m; }
            int a = (bas + lo) % KARE, b = (bas + hi) % KARE; float d = zt[b] - zt[a];
            return Vector3.Lerp(p[a * n + no], p[b * n + no], d > 1e-5f ? Mathf.Clamp01((t - zt[a]) / d) : 0);
        }
        // Alt düğümün (kemik) t zamanındaki dünya yeri ve yönü: üst zinciri kayıttan bir kez toplanır (ZincirNo), sahneye yazmadan çarpılır.
        // Kayıtta ölçek yok; zincirdeki ölçekler maç boyunca sabittir, o anki değerleri okunur. false: düğüm kayıtta değil.
        public int[] ZincirNo(Transform t)
        {
            var l = new List<int>(); Transform k = t; while (k != null) { int i = KokNo(k); if (i < 0) break; l.Add(i); k = k.parent; }
            l.Reverse(); return l.ToArray();
        }
        public bool Dunya(int[] z, float t, out Vector3 yer, out Quaternion yon)
        {
            yer = Vector3.zero; yon = Quaternion.identity; if (say == 0 || z == null || z.Length == 0) return false;
            int lo = 0, hi = say - 1; while (hi - lo > 1) { int m = (lo + hi) >> 1; if (zt[(bas + m) % KARE] <= t) lo = m; else hi = m; }
            int k = (bas + (t >= Son ? say - 1 : lo)) % KARE; Vector3 olc = Vector3.one;
            foreach (int i in z) { if (dugum[i] == null) return false; yer += yon * Vector3.Scale(olc, p[k * n + i]); yon = yon * q[k * n + i]; olc = Vector3.Scale(olc, dugum[i].localScale); }
            return true;
        }
        // Oynatma sonunda canlı görünüme dönüş: son canlı kare (kayıt tekrar sürerken durur) her düğüme geri yazılır; görünüm kodu
        // her karede yazmadığı düğümler de (aksesuar, disk ölçeği) tekrar öncesindeki hâlinde kalsın.
        public void SonCanli() { if (say > 0) Uygula(Son); }
    }
}
