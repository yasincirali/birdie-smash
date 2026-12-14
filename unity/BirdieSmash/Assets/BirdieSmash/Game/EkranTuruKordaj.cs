// Uzak rakip raketinin ölçümü (2026-12-14, yasin: "rakibin raketinin içi beyaz gözüküyor, bunu çözmüştük ama yeniden başımıza
// geldi; best-practice çözümü uygulayalım ve kalıcı olsun"). `ekran/kisa-kordaj-*` dalında `-bskip kordaj` ile koşar.
// Neden ölçüm: üç düzeltme (30 Eki, 14 Kas ×2) gözle ve tek ekranla yapıldı; hata cihazın çözünürlüğüne, MSAA'sına, raketin
// açısına ve salınım izine bağlı olduğu için ekran görüntüsünde çoğu zaman görünmüyordu. Bu tur sorunu sayıya çevirir:
//   · Ana kamera cihaz boyunda bir RenderTexture'a çizer (iPhone 1170×2532 MSAA 4, orta 995×2152 MSAA 2, düşük 819×1772 MSAA
//     yok; Kalite basamaklarının çözünürlük ve MSAA'sı). KordajGuncelle de bu boya göre ölçer, yani cihazdaki alfa kullanılır.
//   · Ralli sürerken rakip raketinin kafa içi (tel ağının elipsinin %60'ı: çerçeve borusu dışarıda kalır) örneklenir: aynı kare
//     bir kez raketle, bir kez raket (çerçeve, teller, sap, salınım izi, imza küresi) gizlenerek çizilir. Raketin o piksele kattığı
//     parlaklık dY = Y(raketli) - Y(raketsiz). Gerçek kordaj uzaktan ince bir pustur (tel örtüsü ~%17, dY ≈ .05); "içi beyaz"
//     dY ≥ .15 olan örnektir.
//   · kordaj.txt: faz başına örnek sayısı, beyaz örnek oranı, ortalama ve en büyük dY, salınım izi açıkken/kapalıyken ayrı.
//     Kenardan görülen kafa (kısa/uzun yarı eksen < .35) ölçülmez. tool/kordaj_kapi.py bu dosyayla ekran işini kırmızı yapar. kordaj_<faz>.png: en kötü 16 örneğin kafa kırpıntısı (×3).
// Mağaza build'inde çalışmaz (EkranTuru yalnız -bsekran ile açılır).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        public const float KORDAJ_BEYAZ_DY = .15f;
        struct KordajOrnek { public float ort, maks, beyaz; public bool iz; public Color32[] kirp; public int kw, kh; public string klip; }

        IEnumerator KordajTuru()
        {
            var sb = new StringBuilder("# faz ornek beyaz_oran ort_dY maks_dY iz_acik_ornek iz_acik_beyaz iz_kapali_beyaz tel_alfa_ort\n");
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; Ayar.reduce = false; Ayar.antrenman = true; root.SahaDegisti();
            var fazlar = new[] {
                new { ad = "yuksek", w = 1170, h = 2532, aa = 4, iz = true },
                new { ad = "orta", w = 995, h = 2152, aa = 2, iz = true },
                new { ad = "dusuk", w = 819, h = 1772, aa = 1, iz = true },
                new { ad = "yuksek_izsiz", w = 1170, h = 2532, aa = 4, iz = false },
            };
            foreach (var f in fazlar)
            {
                root.StartMatch(false, false, false); botAcik = true; yield return Bekle(30);
                var ornek = new List<KordajOrnek>(); float alfaTop = 0; int alfaN = 0;
                var rt = new RenderTexture(f.w, f.h, 24) { antiAliasing = f.aa, name = "kordaj_" + f.ad }; rt.Create();
                var cam = root.cam; var eskiHedef = cam.targetTexture; cam.targetTexture = rt;
                float t0 = Time.realtimeSinceStartup; int kareN = 0;
                while (ornek.Count < 60 && Time.realtimeSinceStartup - t0 < 420)
                {
                    yield return new WaitForEndOfFrame(); kareN++;
                    var op = Rakip(); if (op == null) continue;
                    var iz = op.Model != null ? op.Model.GetComponentInChildren<TrailRenderer>(true) : null;
                    if (iz != null && !f.iz) { iz.Clear(); iz.emitting = false; iz.enabled = false; }
                    bool izVar = iz != null && iz.enabled && iz.positionCount > 1;
                    if (kareN % (izVar ? 1 : 4) != 0) continue;
                    KordajOrnek o;
                    if (!KordajOlc(op, cam, rt, out o)) continue;
                    o.iz = izVar; o.klip = op.TaniKlip; ornek.Add(o);
                    if (op.TaniTelAlfa >= 0) { alfaTop += op.TaniTelAlfa; alfaN++; }
                }
                cam.targetTexture = eskiHedef; rt.Release(); Destroy(rt); botAcik = false;
                { var opd = Rakip(); sb.AppendLine("yol " + f.ad + " " + (opd != null ? opd.KordajYolu : "-") + " gölgelendirici " + Kordaj.Durum); }
                int n = ornek.Count, nb = 0, ni = 0, nib = 0, nkb = 0; float ort = 0, maks = 0;
                foreach (var o in ornek) { ort += o.ort; maks = Mathf.Max(maks, o.maks); bool b = o.beyaz > .25f; if (b) nb++; if (o.iz) { ni++; if (b) nib++; } else if (b) nkb++; }
                sb.AppendLine("faz " + f.ad + " " + n + " " + (n > 0 ? nb / (float)n : 0).ToString("0.000") + " " + (n > 0 ? ort / n : 0).ToString("0.000") + " " + maks.ToString("0.000")
                    + " " + ni + " " + (ni > 0 ? nib / (float)ni : 0).ToString("0.000") + " " + (n - ni > 0 ? nkb / (float)(n - ni) : 0).ToString("0.000") + " " + (alfaN > 0 ? alfaTop / alfaN : -1).ToString("0.000"));
                ornek.Sort((a, b) => b.beyaz.CompareTo(a.beyaz));
                for (int i = 0; i < Mathf.Min(6, ornek.Count); i++) sb.AppendLine("  enkotu " + f.ad + " " + i + " beyaz " + ornek[i].beyaz.ToString("0.00") + " ort " + ornek[i].ort.ToString("0.000") + " iz " + ornek[i].iz + " klip " + ornek[i].klip);
                KordajMozaik(f.ad, ornek);
                File.WriteAllText(Path.Combine(dir, "kordaj.txt"), sb.ToString());
                root.AnaMenu(); yield return Bekle(10);
            }
            rap.Append(sb);
        }

        PlayerView Rakip() { var t = root.transform.Find("rakip"); return t != null ? t.GetComponent<PlayerView>() : null; }

        // Aynı kareyi raketli ve raketsiz çizer; kafa içindeki örnek noktalarda dY'yi ölçer.
        bool KordajOlc(PlayerView op, Camera cam, RenderTexture rt, out KordajOrnek o)
        {
            o = default(KordajOrnek);
            MeshFilter tel = null;
            foreach (var mf in op.Model.GetComponentsInChildren<MeshFilter>()) if (mf.name.StartsWith("raket_tel") && !mf.name.StartsWith("raket_tel2")) { tel = mf; break; }
            if (tel == null || tel.sharedMesh == null) return false;
            var b = tel.sharedMesh.bounds; Vector3 sz = b.size; int[] ax = { 0, 1, 2 }; System.Array.Sort(ax, (p, q) => sz[q].CompareTo(sz[p]));
            Vector3 eL = Vector3.zero, eS = Vector3.zero; eL[ax[0]] = b.extents[ax[0]]; eS[ax[1]] = b.extents[ax[1]];
            var noktalar = new List<Vector2>(); float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f;
            for (int i = 0; i <= 6; i++) for (int j = 0; j <= 6; j++)
                {
                    float u = (i / 6f * 2 - 1) * .6f, v = (j / 6f * 2 - 1) * .6f; if (u * u + v * v > .36f) continue;
                    var s = cam.WorldToScreenPoint(tel.transform.TransformPoint(b.center + eL * u + eS * v)); if (s.z <= 0) return false;
                    noktalar.Add(new Vector2(s.x, s.y));
                }
            foreach (var c in new[] { eL, -eL, eS, -eS }) { var s = cam.WorldToScreenPoint(tel.transform.TransformPoint(b.center + c)); x0 = Mathf.Min(x0, s.x); x1 = Mathf.Max(x1, s.x); y0 = Mathf.Min(y0, s.y); y1 = Mathf.Max(y1, s.y); }
            float boy = Mathf.Max(x1 - x0, y1 - y0); if (boy < 6) return false;   // kafa ekranda 6 px'ten küçükse (arkası dönük/yandan) ölçülmez
            // Kenardan görülen kafa ölçülmez (r393): elips ekranda bir çizgiye inince iç noktalar çerçeve borusunun üstüne düşüyor,
            // açık renk çerçeve "içi beyaz" sayılıyordu (kırpıntılarda dolgu yoktu). Kısa yarı eksen uzununun %35'inden azsa atlanır.
            float yL = YariEksen(cam, tel.transform, b.center, eL), yS = YariEksen(cam, tel.transform, b.center, eS);
            if (Mathf.Min(yL, yS) < .35f * Mathf.Max(yL, yS)) return false;
            int pad = Mathf.CeilToInt(boy * .35f) + 2;
            int rx = Mathf.Clamp(Mathf.FloorToInt(x0) - pad, 0, rt.width - 1), ry = Mathf.Clamp(Mathf.FloorToInt(y0) - pad, 0, rt.height - 1);
            int rw = Mathf.Clamp(Mathf.CeilToInt(x1) + pad - rx, 1, rt.width - rx), rh = Mathf.Clamp(Mathf.CeilToInt(y1) + pad - ry, 1, rt.height - ry);
            var ile = Oku(rt, rx, ry, rw, rh);
            // raketsiz: raket pivotunun altındaki her çizici (çerçeve, teller, sap, iz, imza küresi, hale)
            var gizli = new List<Renderer>(); var piv = tel.transform.parent;
            foreach (var r in piv.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; gizli.Add(r); }
            cam.Render(); var siz = Oku(rt, rx, ry, rw, rh);
            foreach (var r in gizli) r.enabled = true;
            float top = 0, mx = 0; int beyaz = 0;
            foreach (var p in noktalar)
            {
                int px = Mathf.Clamp(Mathf.RoundToInt(p.x) - rx, 0, rw - 1), py = Mathf.Clamp(Mathf.RoundToInt(p.y) - ry, 0, rh - 1);
                float d = Y(ile[py * rw + px]) - Y(siz[py * rw + px]); top += Mathf.Max(0, d); mx = Mathf.Max(mx, d); if (d >= KORDAJ_BEYAZ_DY) beyaz++;
            }
            o.ort = top / noktalar.Count; o.maks = mx; o.beyaz = beyaz / (float)noktalar.Count; o.kirp = ile; o.kw = rw; o.kh = rh;
            return true;
        }
        static float YariEksen(Camera cam, Transform t, Vector3 m, Vector3 e)
        {
            Vector3 a = cam.WorldToScreenPoint(t.TransformPoint(m)), b = cam.WorldToScreenPoint(t.TransformPoint(m + e));
            return new Vector2(b.x - a.x, b.y - a.y).magnitude;
        }
        static float Y(Color32 c) { return (.2126f * c.r + .7152f * c.g + .0722f * c.b) / 255f; }
        static Color32[] Oku(RenderTexture rt, int x, int y, int w, int h)
        {
            var onceki = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(x, y, w, h), 0, 0); t.Apply(false);
            var px = t.GetPixels32(); Object.Destroy(t); RenderTexture.active = onceki; return px;
        }
        // En kötü 16 örneğin kırpıntısı, 4×4 ızgara, her hücre 96 px (en yakın komşu büyütme).
        void KordajMozaik(string ad, List<KordajOrnek> ornek)
        {
            const int H = 96, N = 4; var t = new Texture2D(H * N, H * N, TextureFormat.RGB24, false); var px = new Color32[H * N * H * N];
            for (int k = 0; k < Mathf.Min(N * N, ornek.Count); k++)
            {
                var o = ornek[k]; int cx = k % N, cy = N - 1 - k / N; int s = Mathf.Max(o.kw, o.kh);
                for (int y = 0; y < H; y++) for (int x = 0; x < H; x++)
                    {
                        int sx = x * s / H, sy = y * s / H; if (sx >= o.kw || sy >= o.kh) continue;
                        px[(cy * H + y) * H * N + cx * H + x] = o.kirp[sy * o.kw + sx];
                    }
            }
            t.SetPixels32(px); t.Apply(false); File.WriteAllBytes(Path.Combine(dir, "kordaj_" + ad + ".png"), t.EncodeToPNG()); Destroy(t);
        }
    }
}
