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
//   · Takip aşamaları (2026-12-15, yasin: "hala raket kafası tamamen beyaz oluyor bazen, sadece takipte oluyor"): ilk tur
//     antrenman rakibiyle ve ilk 60 örneğe kadar ölçüyordu; iz açıkken her kare örneklendiği için 60 örnek birkaç salınımdan
//     doluyor, kariyer rakibinin smacı ve takipteki dönüşü hiç ölçülmüyordu. "takip" ve "takip_dusuk" Tur 3 kariyer rakibiyle
//     (aldatma da açık) yalnız vuruştan sonraki takip karelerini (sw > 0 ve sonraki .15 sn) sayar, salınım başına en çok 6 örnek.
//     Kariyer maçı 5 sayı: biten maç faz süresince yeniden başlatılır (yol satırında "mac N").
//     Her beyaz örnekte iz tek başına da gizlenip çizilir: iz_sebep = iz gizlenince beyazlığın kalkması. "dolu" = kafa içinin
//     yarısından çoğunda dY ≥ .35 (kafa tamamen beyaz); takip aşamalarında hiç olmamalı.
//   · Kenardan görülen kafa elipsin gerçek eksenleriyle ayıklanır (r394: kafa çapraz kenardan görülünce iki eksenin ekran boyu
//     da büyük kalıyor, çizgi gibi kafa ölçülüyordu): ekrandaki iki yarı eksen vektörünün tekil değer oranı < .35 ise atlanır.
//   · 2026-12-17 (yasin: "raket headinde beyaz hala çiziyor bazı koşullarda ve double çizgi oluyor"): takip üç kamerada
//     (takip, takip_alcak, takip_ust) ve "halka" fazında imza hazırlığı sürekli açık; her örnekte çift çizgi ışınları (cift,
//     KordajOrnek notu). En çok çift olan 16 örnek kordaj_<faz>_cift.png. Kapı: her fazda cift_oran ≤ %5.
// Mağaza build'inde çalışmaz (EkranTuru yalnız -bsekran ile açılır).
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        public const float KORDAJ_BEYAZ_DY = .15f;
        public const float KORDAJ_DOLU_DY = .35f;
        // Çift çizgi (2026-12-17, yasin: "double çizgi oluyor artık onun da olmaması gerekiyor"): kafanın çevresinde KORDAJ_CIFT_ISIN
        // ışın, tel elipsinin kenarından (1.0; çerçeve borusu ~1.02–1.11, teller ölçüme girmesin) 1.6 katına; her ışında raketin kattığı parlaklık dY ≥ KORDAJ_CIFT_DY olan koşular sayılır
        // (aradaki boşluk en az iki örnek dY < KORDAJ_CIFT_BOS). İki ayrı koşu = çerçevenin yanında ikinci bir çizgi (çift çerçeve,
        // kafanın iki yanında artık iz şeridi). Işınların %25'inden fazlasında çift olan örnek "cift".
        public const int KORDAJ_CIFT_ISIN = 32; public const float KORDAJ_CIFT_DY = .10f, KORDAJ_CIFT_BOS = .04f;
        struct KordajOrnek { public float ort, maks, beyaz, dolu, izsizBeyaz, cift; public bool iz, imza; public Color32[] kirp; public int kw, kh; public string klip; }

        IEnumerator KordajTuru()
        {
            var sb = new StringBuilder("# faz ornek beyaz_oran ort_dY maks_dY iz_acik_ornek iz_acik_beyaz iz_kapali_beyaz tel_alfa_ort dolu_oran iz_sebep_oran cift_oran\n");
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; Ayar.reduce = false; Ayar.antrenman = true; root.SahaDegisti();
            // 2026-12-17 (yasin: "raket headinde beyaz hala çiziyor bazı koşullarda ve double çizgi oluyor"): r402 yalnız Yayın
            // kamerasıyla ve halka yalnız 3 örnekte göründü. Şimdi takip üç kamerada (Ayarlar › Kamera: yayin, alcak, ust) ve
            // "halka" fazında imza hazırlığı sürekli açık (aldatma ve patron imzaları sırayla, PlayerView.TestImza). takip_dusuk
            // (r402'de takip ile aynı sonuç) süre için çıkarıldı; düşük çözünürlük ilk üç fazda.
            var fazlar = new[] {
                new { ad = "yuksek", w = 1170, h = 2532, aa = 4, iz = true, takip = false, kamera = "yayin", halka = false, sure = 420f },
                new { ad = "orta", w = 995, h = 2152, aa = 2, iz = true, takip = false, kamera = "yayin", halka = false, sure = 420f },
                new { ad = "dusuk", w = 819, h = 1772, aa = 1, iz = true, takip = false, kamera = "yayin", halka = false, sure = 420f },
                new { ad = "yuksek_izsiz", w = 1170, h = 2532, aa = 4, iz = false, takip = false, kamera = "yayin", halka = false, sure = 420f },
                new { ad = "takip", w = 1170, h = 2532, aa = 4, iz = true, takip = true, kamera = "yayin", halka = false, sure = 480f },
                new { ad = "takip_alcak", w = 1170, h = 2532, aa = 4, iz = true, takip = true, kamera = "alcak", halka = false, sure = 360f },
                new { ad = "takip_ust", w = 1170, h = 2532, aa = 4, iz = true, takip = true, kamera = "ust", halka = false, sure = 300f },
                new { ad = "halka", w = 1170, h = 2532, aa = 4, iz = true, takip = true, kamera = "yayin", halka = true, sure = 300f },
                // karşılaştırma (yasin: "Kendi raketimde bu sorun hiç yok"): rakip raketi oyuncununki gibi (PlayerView.TestSade); kapıya girmez
                new { ad = "takip_sade", w = 1170, h = 2532, aa = 4, iz = true, takip = true, kamera = "yayin", halka = false, sure = 300f },
            };
            string[] halkaImza = { "aldatma", "duvarblok", "golgeflick", "yildirim", "tuldrop", "mermi" };
            var ilr0 = Ayar.ilerleme; bool km0 = Ayar.kariyerModu, an0 = Ayar.antrenman; int ks0 = Ayar.kariyerSecim; string kam0 = Ayar.kamera;
            foreach (var f in fazlar)
            {
                if (Ayar.kamera != f.kamera) { Ayar.kamera = f.kamera; root.KameraDegisti(); }
                PlayerView.TestSade = f.ad.EndsWith("_sade");
                if (f.takip)
                {   // Tur 3 kariyer rakibi (aldatma açık, Core/Aldatma.RakipHileAcik): ilk iki tur ve Tur 3'ün ilk üç basamağı geçilmiş
                    var q = new Ilerleme(); for (int t = 0; t < 2; t++) for (int b = 0; b < q.tur[t].Length; b++) q.tur[t][b] = 1; for (int b = 0; b < 3 && b < q.tur[2].Length; b++) q.tur[2][b] = 1;
                    Ayar.ilerleme = q; Ayar.antrenman = false; Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(2, 3);
                }
                else { Ayar.ilerleme = ilr0; Ayar.antrenman = true; Ayar.kariyerModu = km0; Ayar.kariyerSecim = ks0; }
                root.StartMatch(false, false, false); botAcik = true; yield return Bekle(30);
                var ornek = new List<KordajOrnek>(); float alfaTop = 0; int alfaN = 0;
                var rt = new RenderTexture(f.w, f.h, 24) { antiAliasing = f.aa, name = "kordaj_" + f.ad }; rt.Create();
                var cam = root.cam; var eskiHedef = cam.targetTexture; cam.targetTexture = rt;
                float t0 = Time.realtimeSinceStartup, swOnce = 0, takipSon = -1; int kareN = 0, salinimN = 0, salinimOrnek = 0, macN = 1, nHalka = 0, nKure = 0, nHalkaYok = 0;
                int azami = f.takip ? 90 : 60;
                while (ornek.Count < azami && Time.realtimeSinceStartup - t0 < f.sure)   // takip: r400 420 sn'de 9 salınım, 14 örnek
                {
                    yield return new WaitForEndOfFrame(); kareN++;
                    if (f.takip && root.ekran != Ekran.Oyun)
                    {   // kariyer maçı 5 sayı (r398: 4 salınımda maç bitti, 8 örnek): biten maç yeniden başlatılır
                        cam.targetTexture = eskiHedef; root.AnaMenu(); yield return Bekle(10);
                        root.StartMatch(false, false, false); botAcik = true; yield return Bekle(30);
                        cam = root.cam; eskiHedef = cam.targetTexture; cam.targetTexture = rt; macN++; swOnce = 0; takipSon = -1; continue;
                    }
                    var op = Rakip(); if (op == null) continue;
                    op.TestImza = f.halka ? halkaImza[salinimN % halkaImza.Length] : null;
                    var iz = op.Model != null ? op.Model.GetComponentInChildren<TrailRenderer>(true) : null;
                    if (iz != null && !f.iz) { iz.Clear(); iz.emitting = false; iz.enabled = false; }
                    bool izVar = iz != null && iz.enabled && iz.positionCount > 1;
                    var ath = root.match != null ? root.match.op : null;
                    if (f.takip)
                    {   // takip: vuruştan sonra sw 1'den 0'a iner; inişin tamamı ve ardından .15 sn (izin kalan noktaları)
                        float sw = ath != null ? ath.sw : 0;
                        if (sw > swOnce + .3f) { salinimN++; salinimOrnek = 0; }
                        swOnce = sw; if (sw > 0) takipSon = Time.time;
                        bool takipte = sw > 0 || (takipSon >= 0 && Time.time - takipSon < .15f);
                        if (!takipte || salinimOrnek >= 10) continue;   // her kare (r400: iki karede bir, salınım başına 1–2 örnek)
                    }
                    else if (kareN % (izVar ? 1 : 4) != 0) continue;
                    KordajOrnek o;
                    if (!KordajOlc(op, cam, rt, out o, iz)) continue;
                    o.iz = izVar; o.klip = op.TaniKlip; o.imza = op.ImzaGorunur; ornek.Add(o); salinimOrnek++;   // imza: küre/halka görünüyor (imzaT değil: söner .08 sn sürer)
                    if (op.ImzaGorunur) { if (op.ImzaGorunum == "halka") nHalka++; else if (op.ImzaGorunum == "halka_yok") nHalkaYok++; else nKure++; }
                    if (op.TaniTelAlfa >= 0) { alfaTop += op.TaniTelAlfa; alfaN++; }
                }
                cam.targetTexture = eskiHedef; rt.Release(); Destroy(rt); botAcik = false;
                { var opt = Rakip(); if (opt != null) opt.TestImza = null; }
                { var opd = Rakip(); sb.AppendLine("yol " + f.ad + " " + (opd != null ? opd.KordajYolu : "-") + " gölgelendirici " + Kordaj.Durum + " maske " + (opd != null ? opd.MaskeYolu : "-") + " iz " + Kordaj.IzDurum
                    + " kamera " + f.kamera + " ben_maske " + BenMaske()
                    + (f.takip ? " salinim " + salinimN + " mac " + macN + " rakip " + (root.match != null && root.match.stil != null ? root.match.stil.isim : "-") : "")
                    + " imza halka " + nHalka + " kure " + nKure + " halka_yok " + nHalkaYok); }
                int n = ornek.Count, nb = 0, ni = 0, nib = 0, nkb = 0, nd = 0, nsebep = 0, nc = 0; float ort = 0, maks = 0;
                foreach (var o in ornek)
                {
                    if (o.cift > .25f) nc++;
                    ort += o.ort; maks = Mathf.Max(maks, o.maks); bool b = o.beyaz > .25f; if (b) { nb++; if (o.izsizBeyaz <= .25f) nsebep++; } if (o.dolu > .5f) nd++;
                    if (o.iz) { ni++; if (b) nib++; } else if (b) nkb++;
                }
                sb.AppendLine("faz " + f.ad + " " + n + " " + (n > 0 ? nb / (float)n : 0).ToString("0.000") + " " + (n > 0 ? ort / n : 0).ToString("0.000") + " " + maks.ToString("0.000")
                    + " " + ni + " " + (ni > 0 ? nib / (float)ni : 0).ToString("0.000") + " " + (n - ni > 0 ? nkb / (float)(n - ni) : 0).ToString("0.000") + " " + (alfaN > 0 ? alfaTop / alfaN : -1).ToString("0.000")
                    + " " + (n > 0 ? nd / (float)n : 0).ToString("0.000") + " " + (nb > 0 ? nsebep / (float)nb : 0).ToString("0.000") + " " + (n > 0 ? nc / (float)n : 0).ToString("0.000"));
                ornek.Sort((a, b) => b.beyaz.CompareTo(a.beyaz));
                for (int i = 0; i < Mathf.Min(6, ornek.Count); i++) sb.AppendLine("  enkotu " + f.ad + " " + i + " beyaz " + ornek[i].beyaz.ToString("0.00") + " dolu " + ornek[i].dolu.ToString("0.00") + " izsiz " + ornek[i].izsizBeyaz.ToString("0.00")
                    + " ort " + ornek[i].ort.ToString("0.000") + " iz " + ornek[i].iz + " imza " + ornek[i].imza + " klip " + ornek[i].klip + " cift " + ornek[i].cift.ToString("0.00"));
                KordajMozaik(f.ad, ornek);
                ornek.Sort((a, b) => b.cift.CompareTo(a.cift));
                for (int i = 0; i < Mathf.Min(4, ornek.Count); i++) sb.AppendLine("  encift " + f.ad + " " + i + " cift " + ornek[i].cift.ToString("0.00") + " iz " + ornek[i].iz + " imza " + ornek[i].imza + " klip " + ornek[i].klip);
                KordajMozaik(f.ad + "_cift", ornek);
                File.WriteAllText(Path.Combine(dir, "kordaj.txt"), sb.ToString());
                root.AnaMenu(); yield return Bekle(10);
            }
            PlayerView.TestSade = false;
            Ayar.ilerleme = ilr0; Ayar.antrenman = an0; Ayar.kariyerModu = km0; Ayar.kariyerSecim = ks0;
            if (Ayar.kamera != kam0) { Ayar.kamera = kam0; root.KameraDegisti(); }
            rap.Append(sb);
        }

        PlayerView Rakip() { var t = root.transform.Find("rakip"); return t != null ? t.GetComponent<PlayerView>() : null; }
        string BenMaske() { var t = root.transform.Find("ben"); var p = t != null ? t.GetComponent<PlayerView>() : null; return p != null ? p.MaskeYolu : "-"; }

        // Aynı kareyi raketli ve raketsiz çizer; kafa içindeki örnek noktalarda dY'yi ölçer.
        bool KordajOlc(PlayerView op, Camera cam, RenderTexture rt, out KordajOrnek o, TrailRenderer iz)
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
            // r394: eksenlerin ekran boyu tek başına yetmiyor (kafa çapraz kenardan görülünce ikisi de uzun, elips yine çizgi):
            // ekrandaki yarı eksen vektörleri u, v; elipsin gerçek yarı eksenleri [u v] matrisinin tekil değerleri.
            Vector2 su = EkranVektor(cam, tel.transform, b.center, eL), sv = EkranVektor(cam, tel.transform, b.center, eS);
            float A = su.sqrMagnitude + sv.sqrMagnitude, D = Mathf.Abs(su.x * sv.y - su.y * sv.x), kok = Mathf.Sqrt(Mathf.Max(0, A * A / 4 - D * D));
            float s1 = Mathf.Sqrt(A / 2 + kok), s2 = Mathf.Sqrt(Mathf.Max(0, A / 2 - kok));
            if (s2 < .35f * s1) return false;
            int pad = Mathf.CeilToInt(boy * .35f) + 2;
            int rx = Mathf.Clamp(Mathf.FloorToInt(x0) - pad, 0, rt.width - 1), ry = Mathf.Clamp(Mathf.FloorToInt(y0) - pad, 0, rt.height - 1);
            int rw = Mathf.Clamp(Mathf.CeilToInt(x1) + pad - rx, 1, rt.width - rx), rh = Mathf.Clamp(Mathf.CeilToInt(y1) + pad - ry, 1, rt.height - ry);
            var ile = Oku(rt, rx, ry, rw, rh);
            // raketsiz: raket pivotunun altındaki her çizici (çerçeve, teller, sap, iz, imza küresi, hale)
            var gizli = new List<Renderer>(); var piv = tel.transform.parent;
            foreach (var r in piv.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; gizli.Add(r); }
            cam.Render(); var siz = Oku(rt, rx, ry, rw, rh);
            foreach (var r in gizli) r.enabled = true;
            float top = 0, mx = 0; int beyaz = 0, dolu = 0;
            foreach (var p in noktalar)
            {
                int px = Mathf.Clamp(Mathf.RoundToInt(p.x) - rx, 0, rw - 1), py = Mathf.Clamp(Mathf.RoundToInt(p.y) - ry, 0, rh - 1);
                float d = Y(ile[py * rw + px]) - Y(siz[py * rw + px]); top += Mathf.Max(0, d); mx = Mathf.Max(mx, d); if (d >= KORDAJ_BEYAZ_DY) beyaz++; if (d >= KORDAJ_DOLU_DY) dolu++;
            }
            o.ort = top / noktalar.Count; o.maks = mx; o.beyaz = beyaz / (float)noktalar.Count; o.dolu = dolu / (float)noktalar.Count; o.kirp = ile; o.kw = rw; o.kh = rh;
            o.izsizBeyaz = o.beyaz;
            {   // çift çizgi: kafanın çevresinde ışınlar (sınıf başındaki not)
                int gecerli = 0, ciftIsin = 0;
                for (int k = 0; k < KORDAJ_CIFT_ISIN; k++)
                {
                    float th = k * Mathf.PI * 2 / KORDAJ_CIFT_ISIN; Vector3 yon = eL * Mathf.Cos(th) + eS * Mathf.Sin(th);
                    var a0 = cam.WorldToScreenPoint(tel.transform.TransformPoint(b.center + yon * 1.0f)); var a1 = cam.WorldToScreenPoint(tel.transform.TransformPoint(b.center + yon * 1.6f));
                    int adim = Mathf.Clamp(Mathf.CeilToInt(new Vector2(a1.x - a0.x, a1.y - a0.y).magnitude), 12, 200); int kosu = 0, bos = 2; bool icinde = false, disarida = false;
                    for (int q = 0; q <= adim; q++)
                    {
                        float u = q / (float)adim; int px = Mathf.RoundToInt(Mathf.Lerp(a0.x, a1.x, u)) - rx, py = Mathf.RoundToInt(Mathf.Lerp(a0.y, a1.y, u)) - ry;
                        if (px < 0 || py < 0 || px >= rw || py >= rh) { disarida = true; break; }
                        float d = Y(ile[py * rw + px]) - Y(siz[py * rw + px]);
                        if (d >= KORDAJ_CIFT_DY) { if (!icinde && bos >= 2) kosu++; icinde = true; bos = 0; }
                        else if (d < KORDAJ_CIFT_BOS) { bos++; if (bos >= 2) icinde = false; }
                    }
                    if (disarida) continue; gecerli++; if (kosu >= 2) ciftIsin++;
                }
                o.cift = gecerli >= KORDAJ_CIFT_ISIN / 2 ? ciftIsin / (float)gecerli : 0;
            }
            if (o.beyaz > .25f && iz != null && iz.enabled)
            {   // yalnız iz gizlenince beyazlık kalkıyor mu (sebep izse kalkar)
                iz.enabled = false; cam.Render(); var izsiz = Oku(rt, rx, ry, rw, rh); iz.enabled = true; int bz = 0;
                foreach (var p in noktalar)
                {
                    int px = Mathf.Clamp(Mathf.RoundToInt(p.x) - rx, 0, rw - 1), py = Mathf.Clamp(Mathf.RoundToInt(p.y) - ry, 0, rh - 1);
                    if (Y(izsiz[py * rw + px]) - Y(siz[py * rw + px]) >= KORDAJ_BEYAZ_DY) bz++;
                }
                o.izsizBeyaz = bz / (float)noktalar.Count;
            }
            return true;
        }
        static Vector2 EkranVektor(Camera cam, Transform t, Vector3 m, Vector3 e)
        {
            Vector3 a = cam.WorldToScreenPoint(t.TransformPoint(m)), b = cam.WorldToScreenPoint(t.TransformPoint(m + e));
            return new Vector2(b.x - a.x, b.y - a.y);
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
