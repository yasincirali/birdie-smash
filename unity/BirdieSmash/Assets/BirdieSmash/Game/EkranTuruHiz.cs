// Hız denetimi turu (2026-12-23, yasin: "Kasma, donma, crash. İstemiyoruz." ve "sonradan yaptığımız hiçbir geliştirme performansı
// etkilememeli"). `ekran/kisa-hiz-*` dalı → `-bskip hiz`. Aynı tur main'de ve değişiklikte koşar, iki rapor tool/hiz_karsilastir.py ile
// karşılaştırılır; sınırlar ve adımlar docs/performans.md'de. Perf turunun (EkranTuruPerf.cs, 50 dk) kısa kardeşi: tanı değil, kapı.
// Tekrarlanabilir olsun diye maç tohumu ve adımı sabittir (TurTohum, SabitDt): iki koşu aynı ralliyi çizer, üçgen farkı değişikliğindir.
// Satır biçimi: "hiz;<anahtar>;<sayı>;<birim>". Sayaçlar (üçgen, çizim, çöp, bellek, boy) cihazdan bağımsız; ms yazılım GL'dedir ve makineden
// makineye %50 oynar, bu yüzden "olcek" (değişmeyen küçük sahnenin çizim süresi) ile bölünerek karşılaştırılır.
// Yalnız -bsekran ile çalışır, oyuncuda hiç kurulmaz.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.UIElements;
using Unity.Profiling;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        int hzHata, hzDongu; readonly HashSet<string> hzHataAd = new HashSet<string>();
        void HzGunluk(string m, string iz, LogType t) { if (m.StartsWith("Layout update is struggling")) { hzDongu++; return; } if (t != LogType.Exception && t != LogType.Error && t != LogType.Assert) return; hzHata++; if (hzHataAd.Count < 20 && hzHataAd.Add(m)) rap.AppendLine("hiz_hata " + m.Replace('\n', ' ')); }
        void Hz(string ad, double v, string birim) { rap.AppendLine("hiz;" + ad + ";" + v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + ";" + birim); }
        void HzYaz() { File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); }
        // Linux: işlemin bellekteki yeri (yazılım GL dokuları da burada). Dosya yoksa 0.
        static double HzRss(string ad) { try { foreach (var l in File.ReadAllLines("/proc/self/status")) if (l.StartsWith(ad)) return double.Parse(System.Text.RegularExpressions.Regex.Match(l, "\\d+").Value) / 1024; } catch (System.Exception) { } return 0; }
        // Kare ölçümü: çizim sayaçları, kare süresi, kare başı çöp.
        IEnumerator HzOlc(string ad, int kareN)
        {
            var top = new double[PF_AD.Length]; var enCok = new long[PF_AD.Length]; var dt = new float[kareN]; var copL = new List<long>(kareN); int sy0 = root.match != null ? root.match.sc[0] + root.match.sc[1] : 0; long cop = 0; int copN = 0, t0 = System.GC.CollectionCount(0); yield return null; yield return null;
            long m0 = Profiler.GetMonoUsedSizeLong(); int c0 = System.GC.CollectionCount(0);
            for (int i = 0; i < kareN; i++)
            {
                yield return null; dt[i] = Time.unscaledDeltaTime * 1000; for (int k = 0; k < pfK.Length; k++) if (pfK[k].Valid) { long v = pfK[k].LastValue; top[k] += v; if (v > enCok[k]) enCok[k] = v; }
                long m = Profiler.GetMonoUsedSizeLong(); int c = System.GC.CollectionCount(0); if (c == c0) { long cf = System.Math.Max(0, m - m0); cop += cf; copN++; copL.Add(cf); } m0 = m; c0 = c;
            }
            System.Array.Sort(dt); Hz(ad + ".ucgen", top[0] / kareN, "adet"); Hz(ad + ".ucgen_en", enCok[0], "adet"); Hz(ad + ".cizim", top[2] / kareN, "adet"); Hz(ad + ".setpass", top[3] / kareN, "adet");
            Hz(ad + ".kare_p50", dt[kareN / 2], "ms"); Hz(ad + ".kare_p95", dt[Mathf.Min(kareN - 1, (int)(kareN * .95f))], "ms"); Hz(ad + ".kare_en", dt[kareN - 1], "ms"); Hz(ad + ".cop", copN > 0 ? cop / copN : 0, "B/kare"); Hz(ad + ".gc", System.GC.CollectionCount(0) - t0, "adet");
            // Ortalama çöpü tek bir olay (sayı bitişi, perde) belirleyebilir: sürekli ayırma ortancadan, olay en büyük kareden okunur.
            copL.Sort(); if (copL.Count > 0) rap.AppendLine("hiz_bilgi " + ad + " çöp ortanca " + copL[copL.Count / 2] + " · en büyük kare " + copL[copL.Count - 1] + " · o kare olmadan ort " + (copL.Count > 1 ? (cop - copL[copL.Count - 1]) / (copL.Count - 1) : 0) + " B · pencerede sayı " + ((root.match != null ? root.match.sc[0] + root.match.sc[1] : 0) - sy0)); HzYaz();
        }
        // Maçı oyundaki gibi perdeyle açar; perdenin ne kadar kapalı kaldığı ve yazı ısıtmasının payı rapora yazılır.
        IEnumerator HzPerde(string ad)
        {
            int kalan = root.HudKatman.HarfKalan, n = 0; float t = Time.realtimeSinceStartup; root.HudKatman.Perde(() => root.StartMatch(false, false, false)); for (; n < 600 && (n < 5 || root.HudKatman.PerdeVar); n++) yield return null;
            rap.AppendLine("hiz_bilgi perde " + ad + " (" + Ayar.dil + ") " + (Time.realtimeSinceStartup - t).ToString("F1") + " sn " + n + " kare · perdeden önce kalan yazı parçası " + kalan + " · ısıtma " + root.HudKatman.HarfTani); HzYaz();
        }
        // Maç sonu: son sayı, zafer sevinci ve kartın açılışı (yasin 2026-12-25'te sevincin ve tekrarın takılmamasını istedi). Sahne çizilmez, yazı ve sesler oyundaki gibi.
        IEnumerator HzKart(string dil)
        {
            string d0 = Ayar.dil; Ayar.dil = dil; SabitDt = 0; botAcik = false; root.AnaMenu(); root.ui.Kirlet(); yield return PfSure(6); SabitDt = .05f; yield return HzPerde("kart"); var M = root.match; M.sc[0] = M.target - 1; M.sc[1] = 3; botAcik = true;
            long mac = 0, son = 0, kart = 0; int nK = 0, nS = 0; HzCop(); int i = 0; for (; i < 5000 && !M.matchDone; i++) { HzKor(); yield return null; mac = System.Math.Max(mac, HzCop()); }
            for (int k = 0; k < 400 && root.ekran == Ekran.Oyun; k++) { HzKor(); yield return null; long v = HzCop(); if (v > son) { son = v; nS = k; } } for (int k = 0; k < 120; k++) { HzKor(); yield return null; long v = HzCop(); if (v > kart) { kart = v; nK = k; } }
            rap.AppendLine("hiz_bilgi maç sonu " + dil + " skor " + M.sc[0] + "-" + M.sc[1] + " · maçta en büyük kare " + mac + " · son sayı ve sevinç " + son + " (kare " + nS + ") · kart açılışı " + kart + " (kare " + nK + ") · ekran " + root.ekran); HzYaz(); botAcik = false; SabitDt = 0; root.AnaMenu(); Ayar.dil = d0; root.ui.Kirlet(); yield return Bekle(5);
        }
        long copM; int copC;   // son çağrıdan beri ayrılan bellek; arada çöp toplandıysa 0 (2026-12-25: sayı, sevinç ve tekrar girişi de ölçülsün)
        long HzCop() { long m = Profiler.GetMonoUsedSizeLong(); int c = System.GC.CollectionCount(0); long v = c == copC ? System.Math.Max(0, m - copM) : 0; copM = m; copC = c; return v; }
        // Tekrar karesinde görünen ağların dökümü (kim, kaç bin üçgen, kaç parça): hangi çekimi ne ağırlaştırıyor.
        void HzDokum(int n)
        {
            var g = new Dictionary<string, long[]>(); foreach (var r in Object.FindObjectsOfType<Renderer>())
            {
                if (!r.isVisible) continue; var sk = r as SkinnedMeshRenderer; var mf = sk == null ? r.GetComponent<MeshFilter>() : null; var m = sk != null ? sk.sharedMesh : mf != null ? mf.sharedMesh : null; if (m == null) continue;
                long u = 0; for (int i = 0; i < m.subMeshCount; i++) u += m.GetIndexCount(i) / 3; var pv = r.GetComponentInParent<PlayerView>(); string ad = pv != null ? "kişi" + pv.transform.GetSiblingIndex() + (pv.Uzakta ? "u" : "") : r.transform.root == r.transform ? r.name : Ust(r.transform);
                long[] v; if (!g.TryGetValue(ad, out v)) g[ad] = v = new long[3]; v[0] += u; v[1]++; if (r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) v[2] += u;
            }
            var l = new List<KeyValuePair<string, long[]>>(g); l.Sort((x, y) => y.Value[0].CompareTo(x.Value[0])); var sb = new System.Text.StringBuilder("hiz_dokum " + n); for (int i = 0; i < l.Count && i < 12; i++) sb.Append(" · ").Append(l[i].Key).Append(' ').Append(l[i].Value[0] / 1000f).Append("k/").Append(l[i].Value[1]).Append("p gölge ").Append(l[i].Value[2] / 1000); rap.AppendLine(sb.ToString());
        }
        static string Ust(Transform t) { string s = t.name; while (t.parent != null && t.parent.parent != null) { t = t.parent; s = t.name; } return s; }
        IEnumerator HzTekrar()
        {
            double uc = 0, ciz = 0, pas = 0; long en = 0; int n = 0; var dt = new List<float>(); var kam = new HashSet<string>(); var say = new System.Text.StringBuilder(); long copEn = 0; yield return null; yield return null; copEn = HzCop(); rap.AppendLine("hiz_bilgi tekrar skor " + root.match.sc[0] + "-" + root.match.sc[1]);
            while (root.TekrarAktif && n < 150)
            {
                yield return null; if (!root.TekrarAktif) break; copEn = System.Math.Max(copEn, HzCop()); dt.Add(Time.unscaledDeltaTime * 1000); if (pfK[0].Valid) { long v = pfK[0].LastValue; uc += v; if (v > en) en = v; } if (pfK[2].Valid) ciz += pfK[2].LastValue; if (pfK[3].Valid) pas += pfK[3].LastValue; n++;
                if (n % 5 == 1) kam.Add(root.cam.transform.position.ToString("F1")); HzDokum(n); if (pfK[0].Valid) say.Append(' ').Append(root.TekrarTani.Split('·')[1].Trim().Replace("çekim ", "")).Append(':').Append(pfK[0].LastValue / 1000).Append('/').Append(pfK[2].Valid ? pfK[2].LastValue : 0);
            }
            if (n == 0) yield break; dt.Sort(); Hz("tekrar.ucgen", uc / n, "adet"); Hz("tekrar.ucgen_en", en, "adet"); Hz("tekrar.cizim", ciz / n, "adet"); Hz("tekrar.setpass", pas / n, "adet"); Hz("tekrar.kare_p50", dt[n / 2], "ms"); Hz("tekrar.kare_p95", dt[Mathf.Min(n - 1, (int)(n * .95f))], "ms"); Hz("tekrar.kare_en", dt[n - 1], "ms");
            rap.AppendLine("hiz_bilgi tekrar çöp en büyük kare " + copEn); rap.AppendLine("hiz_bilgi tekrar kareleri (çekim yer:bin üçgen/çizim)" + say); rap.AppendLine("hiz_bilgi tekrar " + n + " kare, kameralar " + string.Join(" ", kam)); HzYaz();   // iki raporda aynı olmalı: aynı sayı, aynı kurgu
        }
        // Değişmeyen ölçü sahnesi: 64 küre, tek ışık, 512². Makinenin hızını verir; oyunun hiçbir parçası girmez.
        double HzOlcek()
        {
            var kok = new GameObject("hz_olcek"); kok.transform.position = new Vector3(0, -900, 0); var cg = new GameObject("k"); cg.transform.SetParent(kok.transform, false); cg.transform.localPosition = new Vector3(0, 0, -9); var c = cg.AddComponent<Camera>(); c.enabled = false; c.cullingMask = 1 << 30; c.clearFlags = CameraClearFlags.SolidColor;
            for (int i = 0; i < 64; i++) { var k = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(k.GetComponent<Collider>()); k.layer = 30; k.transform.SetParent(kok.transform, false); k.transform.localPosition = new Vector3(i % 8 - 3.5f, i / 8 - 3.5f, 0); }
            var rt = new RenderTexture(512, 512, 24); c.targetTexture = rt; var t = new Texture2D(4, 4, TextureFormat.RGB24, false); var l = new List<double>(); var sw = new System.Diagnostics.Stopwatch();
            for (int i = 0; i < 24; i++) { sw.Restart(); c.Render(); var o = RenderTexture.active; RenderTexture.active = rt; t.ReadPixels(new Rect(0, 0, 4, 4), 0, 0); RenderTexture.active = o; if (i > 3) l.Add(sw.Elapsed.TotalMilliseconds); }
            c.targetTexture = null; Destroy(rt); Destroy(t); Destroy(kok); l.Sort(); return l[l.Count / 2];
        }
        static long HzFigur(PlayerView pv)
        {
            long uc = 0; foreach (var r in pv.GetComponentsInChildren<Renderer>(false))
            {
                var sm = r as SkinnedMeshRenderer; var mf = sm == null ? r.GetComponent<MeshFilter>() : null; var m = sm != null ? sm.sharedMesh : mf != null ? mf.sharedMesh : null; if (!r.enabled || m == null) continue;
                int g = Mathf.Max(m.subMeshCount, r.sharedMaterials.Length); for (int i = 0; i < g; i++) uc += (long)m.GetIndexCount(Mathf.Min(i, m.subMeshCount - 1)) / 3;
            }
            return uc;
        }
        static void HzTak(PlayerView.Gorunum g, string kat, string id)
        {
            if (kat == Kozmetik.TIP) g.tip = id; else if (kat == Kozmetik.SAC) g.sacModel = id; else if (kat == Kozmetik.SAPKA) g.sapka = id; else if (kat == Kozmetik.YUZ) g.yuz = id; else if (kat == Kozmetik.BIYIK) g.biyik = id;
            else if (kat == Kozmetik.SIRT) g.sirt = id; else if (kat == Kozmetik.KOL) g.kol = id; else if (kat == Kozmetik.BEL) g.bel = id; else if (kat == Kozmetik.AYAK) g.ayak = id;
        }
        void HzKor() { if (root.cam != null) root.cam.cullingMask = 0; }   // bu karede sahne çizilmez (UiKok maskeyi her Update'te geri yazar)
        static readonly string[] HZ_KAT = { Kozmetik.TIP, Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.YUZ, Kozmetik.BIYIK, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK };
        // Her ürün tek başına takılı figürün üçgeni (yakın ve uzak ağ) ve kurulum süresi. Çizim yok, sayım. En ağır ürünler takım olur.
        IEnumerator HzUrunler(Dictionary<string, string> enAgir)
        {
            var kok = new GameObject("hz_urun"); kok.transform.position = new Vector3(0, -700, 0); long top = 0; double kurTop = 0, kurEn = 0, yukTop = 0; int n = 0; string kurAd = ""; var kur2 = new List<double>(); var kurL = new List<KeyValuePair<double, string>>(); var sw = new System.Diagnostics.Stopwatch();
            foreach (var kat in HZ_KAT)
            {
                long enk = -1; foreach (var o in Kozmetik.Liste(kat))
                {
                    adim = "urun " + kat + " " + o.id; var g = new PlayerView.Gorunum { forma = Kit.Hex("#3aa0ff"), cerceve = Kit.Hex("#e9eef0"), tip = Kozmetik.Varsayilan(Kozmetik.TIP) }; HzTak(g, kat, o.id);
                    var go = new GameObject("u"); go.transform.SetParent(kok.transform, false);
                    sw.Restart(); foreach (var da in new[] { "karakter/sirt_" + o.id, "karakter/sirt_" + o.id + "_n" }) Resources.Load<Texture2D>(da); Resources.Load<TextAsset>("karakter/aks/" + o.id); double yuk = sw.Elapsed.TotalMilliseconds; yukTop += yuk;   // dosya payı ayrı
                    sw.Restart(); var pv = PlayerView.Build(go.transform, "oyuncak", false, g.forma, false, g); double ms = sw.Elapsed.TotalMilliseconds + yuk; HzKor(); yield return null;
                    if (n % 6 == 0) { var g2 = new GameObject("u2"); g2.transform.SetParent(kok.transform, false); sw.Restart(); PlayerView.Build(g2.transform, "oyuncak", false, g.forma, false, g); kur2.Add(sw.Elapsed.TotalMilliseconds); Destroy(g2); }   // ikinci kurulum: dosya ve doku yüklenmişken kalan iş
                    long yakin = HzFigur(pv); pv.Uzak(true); long uzak = HzFigur(pv); Hz("urun." + kat + "." + o.id, yakin, "adet"); Hz("urunuzak." + kat + "." + o.id, uzak, "adet"); top += yakin; n++; kurTop += ms; kurL.Add(new KeyValuePair<double, string>(ms, kat + "." + o.id)); if (ms > kurEn) { kurEn = ms; kurAd = kat + "." + o.id; }
                    if (yakin > enk) { enk = yakin; enAgir[kat] = o.id; }
                    Destroy(go); HzKor(); yield return null; /* doku yüklemesi önceki karenin çiziminin bitmesini bekler: r727, r728, r746, r751'de ilk kurulum hep bir kare süresi çıktı; boş kareyle asıl iş kalır */ if (n % 25 == 0) { yield return Resources.UnloadUnusedAssets(); HzYaz(); }
                }
            }
            Destroy(kok); Hz("urun_sayisi", n, "adet"); Hz("urun_kurulum_ort", kurTop / System.Math.Max(1, n), "ms"); Hz("urun_kurulum_en", kurEn, "ms"); kur2.Sort(); Hz("urun_yukleme_ort", yukTop / System.Math.Max(1, n), "ms"); Hz("urun_kurulum_ikinci", kur2.Count > 0 ? kur2[kur2.Count / 2] : 0, "ms"); kurL.Sort((a, b) => b.Key.CompareTo(a.Key)); string yv = ""; for (int i = 0; i < 8 && i < kurL.Count; i++) yv += " " + kurL[i].Value + "=" + kurL[i].Key.ToString("0"); rap.AppendLine("hiz_bilgi en yavaş kurulan ürünler (ms, ilk kez)" + yv); yield return Resources.UnloadUnusedAssets();
        }
        IEnumerator HzSayfalar(string on)
        {
            var ui = root.ui; var l = new List<KeyValuePair<string, System.Action>> {
                new KeyValuePair<string, System.Action>("diger_modlar", ui.DigerModlarAc), new KeyValuePair<string, System.Action>("gunun_maci", ui.GunlukAc), new KeyValuePair<string, System.Action>("arkadas", ui.ArkadasAc),
                new KeyValuePair<string, System.Action>("kariyer", () => ui.SekmeAc(Sekme.Kariyer)), new KeyValuePair<string, System.Action>("kupa_vitrini", ui.KupaVitrinAc), new KeyValuePair<string, System.Action>("profil", () => ui.SekmeAc(Sekme.Profil)),
                new KeyValuePair<string, System.Action>("soyunma", () => ui.SekmeAc(Sekme.Soyunma)), new KeyValuePair<string, System.Action>("oyna", () => ui.SekmeAc(Sekme.Oyna)) };
            foreach (var s in l)
            {
                yield return Bekle(15); float son = Time.realtimeSinceStartup, bas = son, en = 0; s.Value(); float senk = (Time.realtimeSinceStartup - bas) * 1000;
                for (int i = 0; i < 25; i++) { yield return null; float a = Time.realtimeSinceStartup; en = Mathf.Max(en, (a - son) * 1000); son = a; }
                Hz(on + "." + s.Key + ".cagri", senk, "ms"); Hz(on + "." + s.Key + ".en", en, "ms"); if (s.Key == "diger_modlar" || s.Key == "gunun_maci" || s.Key == "arkadas" || s.Key == "kupa_vitrini") ui.Geri();
            }
            HzYaz();
        }
        // Yerleşim döngüsü: bir öğe kendi boyunu her yerleşimde yeniden değiştirirse Unity turu bırakır ("Layout update is struggling") ve sayfa durduğu
        // hâlde her karede yeniden yerleşir: kasma ve pil. Her boyda her sayfa açılır, uyarı sayılır; döngüdeki öğeler adıyla yazılır. Sınır 0.
        // (2026-12-23: akşam provasında Oyna'da karede iki kez, r729; ana sürümde yok, r728.)
        static readonly int[][] HZ_BOY = { new[] { 320, 568 }, new[] { 375, 667 }, new[] { 390, 845 }, new[] { 402, 874 }, new[] { 430, 932 }, new[] { 744, 1133 }, new[] { 820, 1180 }, new[] { 1024, 1366 } };
        static readonly int[][] HZ_BOY_MS = { new[] { 320, 568 }, new[] { 390, 845 }, new[] { 393, 852 }, new[] { 440, 956 } };
        IEnumerator HzYerlesim()
        {
            var ui = root.ui; int w0 = Screen.width, h0 = Screen.height; var say = new Dictionary<VisualElement, int>(); EventCallback<GeometryChangedEvent> cb = e => { var v = e.currentTarget as VisualElement; int c; say.TryGetValue(v, out c); say[v] = c + 1; };
            var l = new List<KeyValuePair<string, System.Action>> {
                new KeyValuePair<string, System.Action>("oyna", () => ui.SekmeAc(Sekme.Oyna)), new KeyValuePair<string, System.Action>("kariyer", () => ui.SekmeAc(Sekme.Kariyer)), new KeyValuePair<string, System.Action>("soyunma", () => ui.SekmeAc(Sekme.Soyunma)), new KeyValuePair<string, System.Action>("profil", () => ui.SekmeAc(Sekme.Profil)),
                new KeyValuePair<string, System.Action>("diger_modlar", ui.DigerModlarAc), new KeyValuePair<string, System.Action>("gunun_maci", ui.GunlukAc), new KeyValuePair<string, System.Action>("arkadas", ui.ArkadasAc), new KeyValuePair<string, System.Action>("kupa_vitrini", ui.KupaVitrinAc),
                new KeyValuePair<string, System.Action>("dolap_gorunum", () => { ui.SekmeAc(Sekme.Soyunma); ui.SoyunmaSegment(2); }), new KeyValuePair<string, System.Action>("dolap_sac", () => ui.KarakterAc(UiKok.KAR_SAC)), new KeyValuePair<string, System.Action>("dolap_ayk", () => ui.KarakterAc(UiKok.KAR_AYK)) };
            // Malayca da (2026-12-26): uzun adlar Türkçede dönmeyen döngüyü çıkardı (r1185 Profil 390 ve 393). Tayca da (r1278 Dolap: yüksek satırlar).
            int hep = hzDongu; string dil0 = Ayar.dil; foreach (var dl in new[] { dil0, "ms", "th" }) foreach (var b in dl == dil0 ? HZ_BOY : HZ_BOY_MS)
            {
                Ayar.dil = dl; string ek = dl == dil0 ? "" : "." + dl;
                yield return Boyut(b[0], b[1]); ui.Kirlet(); foreach (var s in l)
                {
                    adim = "yerleşim " + b[0] + " " + s.Key; s.Value(); yield return Bekle(12); var og = new List<VisualElement>(); var kok = ui.KokEleman; if (kok != null) kok.Query<VisualElement>().ForEach(v => og.Add(v)); say.Clear(); foreach (var v in og) v.RegisterCallback(cb);
                    int u0 = hzDongu; yield return Bekle(8); int d = hzDongu - u0; foreach (var v in og) v.UnregisterCallback(cb); Hz("yerlesim." + b[0] + "x" + b[1] + "." + s.Key + ek, d, "adet");
                    if (d > 0) { var sl = new List<KeyValuePair<VisualElement, int>>(say); sl.Sort((x, y) => { int f = y.Value.CompareTo(x.Value); return f != 0 ? f : (y.Key is TextElement ? 1 : 0) - (x.Key is TextElement ? 1 : 0); }); for (int i = 0; i < 12 && i < sl.Count; i++) { var v = sl[i].Key; rap.AppendLine("hiz_bilgi döngü " + b[0] + "x" + b[1] + " " + s.Key + " · " + sl[i].Value + " kez · " + v.GetType().Name + " " + v.name + " ." + string.Join(".", v.GetClasses()) + " · " + v.layout + (v is TextElement ? " \"" + ((TextElement)v).text + "\" " + v.resolvedStyle.fontSize : "")); } }
                    if (s.Key == "diger_modlar" || s.Key == "gunun_maci" || s.Key == "arkadas" || s.Key == "kupa_vitrini") ui.Geri();
                }
                HzYaz();
            }
            Ayar.dil = dil0; Hz("yerlesim_dongu", hzDongu - hep, "adet"); yield return Boyut(w0, h0); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(6);
        }
        // Süreç belleğinin adres haritası, en sonda bir kez: artış Mono yığınında mı, yazılım çizicisinde mi, dosyalarda mı (yalnız ölçüm dalı).
        void HzHarita()
        {
            try
            {
                var top = new Dictionary<string, double>(); string ad = "?"; double boy = 0;
                foreach (var l in File.ReadLines("/proc/self/smaps"))
                {
                    var p = l.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries); if (p.Length == 0) continue;
                    if (!p[0].EndsWith(":"))
                    {
                        var u = p[0].Split('-'); boy = (System.Convert.ToInt64(u[1], 16) - System.Convert.ToInt64(u[0], 16)) / 1048576.0;
                        ad = p.Length > 5 ? Path.GetFileName(p[5]) : "anonim " + p[1] + (boy < 1 ? " <1" : boy < 8 ? " 1-8" : boy < 64 ? " 8-64" : " 64+");
                    }
                    else if (p[0] == "Rss:") { double v; top.TryGetValue(ad, out v); top[ad] = v + double.Parse(p[1]) / 1024; }
                }
                var sira = new List<KeyValuePair<string, double>>(top); sira.Sort((x, y) => y.Value.CompareTo(x.Value)); string sat = "hiz_bilgi bellek haritası";
                for (int i = 0; i < sira.Count && i < 18; i++) sat += " · " + sira[i].Key + " " + sira[i].Value.ToString("F0"); rap.AppendLine(sat);
            }
            catch (System.Exception e) { rap.AppendLine("hiz_bilgi bellek haritası okunamadı " + e.Message); }
        }
        IEnumerator HzBellek(string ad)
        {
            yield return Resources.UnloadUnusedAssets(); System.GC.Collect(); yield return null; int doku = 0, agN = 0, mal = 0; foreach (var t in Resources.FindObjectsOfTypeAll<Texture>()) if (t != null) doku++; foreach (var t in Resources.FindObjectsOfTypeAll<Mesh>()) if (t != null) agN++; foreach (var t in Resources.FindObjectsOfTypeAll<Material>()) if (t != null) mal++;
            Hz("bellek." + ad + ".ayrilan", Profiler.GetTotalAllocatedMemoryLong() / 1048576.0, "MB"); Hz("bellek." + ad + ".islem", HzRss("VmRSS"), "MB"); Hz("bellek." + ad + ".mono", Profiler.GetMonoUsedSizeLong() / 1048576.0, "MB"); Hz("bellek." + ad + ".doku", doku, "adet"); Hz("bellek." + ad + ".ag", agN, "adet"); Hz("bellek." + ad + ".malzeme", mal, "adet");
            rap.AppendLine("hiz_bilgi bellek dökümü " + ad + " · mono yığın " + (Profiler.GetMonoHeapSizeLong() / 1048576.0).ToString("F0") + " · mono kullanılan " + (Profiler.GetMonoUsedSizeLong() / 1048576.0).ToString("F0") + " · ayrılmış " + (Profiler.GetTotalReservedMemoryLong() / 1048576.0).ToString("F0") + " · çizim sürücüsü " + (Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576.0).ToString("F0") + " · anonim " + HzRss("RssAnon").ToString("F0") + " · dosya " + HzRss("RssFile").ToString("F0") + " · paylaşılan " + HzRss("RssShmem").ToString("F0") + " · tepe " + HzRss("VmHWM").ToString("F0")); HzYaz();
        }
        IEnumerator HizTuru()
        {
            Application.logMessageReceived += HzGunluk; var ui = root.ui; float t0 = Time.realtimeSinceStartup; pfK = new ProfilerRecorder[PF_AD.Length]; for (int i = 0; i < pfK.Length; i++) try { pfK[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, PF_AD[i]); } catch (System.Exception) { }
            rap.AppendLine("=== hız denetimi · " + Screen.width + "x" + Screen.height + " · " + Kalite.Tani); for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null; Hz("acilis", Time.realtimeSinceStartup, "sn");
            Ayar.antrenman = true; iz = null; temas = null; botAcik = false; int tg0 = Ayar.target;
            // `ekran/kisa-hiz-solak-*` (2026-12-24): aynı tur solak oyuncuyla, iki kişilik en ağır anda rakip de solak (PlayerViewAyna'nın maliyeti).
            bool sol = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-bssolak") >= 0; if (sol) { Ayar.solak = true; root.GorunumDegisti(); rap.AppendLine("hiz_bilgi oyuncu solak"); }
            double boy = 0; try { foreach (var f in Directory.GetFiles(Application.dataPath, "*", SearchOption.AllDirectories)) { double b = new FileInfo(f).Length / 1048576.0; boy += b; if (b > 4) rap.AppendLine("hiz_bilgi dosya " + Path.GetFileName(f) + " " + b.ToString("0.0") + " MB"); } } catch (System.Exception) { } Hz("boyut", boy, "MB");
            Hz("olcek.bas", HzOlcek(), "ms");
            // Rakip tohumu cihazda rastgele üretilir: r728'de insan, r729'da maskot geldi, ralli ve Oyna üçgenleri karşılaştırılamadı. Sabit: ilk insan rakip.
            int rt0 = Rakipler.Tohum; for (int t = 1; t < 300; t++) { Rakipler.Tohum = t; var rk = PlayerView.Rakip(Match.KariyerRakip(Ayar.ilerleme.Siradaki()), Color.white); if (rk != null && rk.model == null) { rap.AppendLine("hiz_bilgi rakip tohumu " + t + " tip " + rk.tip + " saç " + rk.sacModel + " şapka " + rk.sapka + " sırt " + rk.sirt); break; } }
            root.AnaMenu(); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return PfSure(12); yield return HzBellek("menu");
            adim = "sayfalar"; yield return HzSayfalar("ilk"); yield return PfSure(4); yield return HzSayfalar("ikinci"); yield return PfSure(6); adim = "oyna";
            // Sahne dizisi rastgele ve saate bağlı: aynı kod koşudan koşuya 521 ile 534 bin arasında okunuyordu (r783, r792, r801). Tohum ve adım sabitlenir, 40 saniyelik sahne ortalanır.
            root.ui.SekmeAc(Sekme.Soyunma); yield return Bekle(5); root.ui.SekmeAc(Sekme.Oyna); yield return Bekle(5); { var af = root.afis; if (af != null) af.TaniDt = .2f; Random.InitState(4242); yield return HzOlc("oyna", 200); if (af != null) af.TaniDt = -1; } yield return HzYerlesim();
            adim = "ralli"; Ayar.kariyerModu = true; GameRoot.TurTohum = 4242; Random.InitState(4242); SabitDt = .05f; Ayar.target = 21;
            // 2026-12-25: ilk maç oyundaki gibi perdeyle açılır; yazı ve ses ısıtması (Hud.PerdeIsit) ölçülen karelerden önce olur. Eskiden perde atlanıyordu, ilk yazıların belleği maçta sayılıyordu.
            yield return HzPerde("ilk"); botAcik = true; yield return Bekle(60); yield return HzOlc("ralli", 90); Hz("olcek.ralli", HzOlcek(), "ms"); yield return Cek("hiz_ralli"); yield return HzBellek("ralli"); botAcik = false; root.AnaMenu(); SabitDt = 0; yield return Bekle(5);
            var agir = new Dictionary<string, string>(); yield return HzUrunler(agir);
            // En ağır takım: her bölümün en çok üçgenli ürünü birlikte, senin oyuncunda. Oyuncunun kurabileceği en kötü hâl.
            adim = "agir"; string m0 = Ayar.model; var koz0 = new Dictionary<string, string>(Ayar.KOZ); Ayar.model = "oyuncak"; string ad = ""; foreach (var k in agir) { Ayar.KOZ[k.Key] = k.Value; ad += " " + k.Key + "=" + k.Value; } rap.AppendLine("hiz_bilgi en ağır takım" + ad); root.ModelDegisti();
            SabitDt = .05f; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(60); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (pv.isMe && pv.transform.parent == root.transform) Hz("agir.figur", HzFigur(pv), "adet"); yield return HzOlc("agir", 60); yield return Cek("hiz_agir"); yield return HzBellek("agir");
            // Online'da rakip de aynı en ağır takımla gelebilir (kartından okunur): iki oyuncu birlikte.
            adim = "agir2"; { var st = root.match.stil; var kart = new OyuncuKarti { ad = "hz", model = "oyuncak", solak = sol }; if (sol) root.match.op.el = -1; foreach (var k in agir) kart.gorunus[k.Key] = k.Value; var kart0 = st.kart; st.kart = kart; root.ModelDegisti(); st.kart = kart0; yield return Bekle(30); foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.isMe && !pv.hakem && pv.transform.parent == root.transform) Hz("agir2.figur_rakip", HzFigur(pv), "adet"); yield return HzOlc("agir2", 60); yield return Cek("hiz_agir2"); }
            // Sayı tekrarı (en yakın kameralar, dolu yakın tribün)
            adim = "tekrar"; GameRoot.TekrarZorla = true; { float t1 = Time.realtimeSinceStartup; var gor = new HashSet<string>(); long cEn = 0; HzCop(); while (!root.TekrarAktif && Time.realtimeSinceStartup - t1 < 240) { TekrarAvi(gor); if (SabitDt == 0) SabitDt = 1f / 30; HzKor(); yield return null; cEn = System.Math.Max(cEn, HzCop()); } botVurus = .2f; rap.AppendLine("hiz_bilgi tekrardan önce (ralli, sayı, sevinç) çöp en büyük kare " + cEn); }   // sayıyı beklerken sahne çizilmez: kareler hızlı geçer
            // Beklerken adım saate bağlıydı ve yalnız ilk anın 20 karesi okunuyordu: iki sürüm ayrı sayının ayrı kamerasını ölçebiliyordu. Adım sabit, tekrarın tamamı ortalanır.
            if (root.TekrarAktif) { SabitDt = .1f; yield return HzTekrar(); } else rap.AppendLine("hiz_bilgi tekrar 240 sn'de açılmadı"); GameRoot.TekrarZorla = false; SabitDt = .05f;
            botAcik = false; Ayar.KOZ.Clear(); foreach (var k in koz0) Ayar.KOZ[k.Key] = k.Value; Ayar.model = m0; root.ModelDegisti(); root.AnaMenu(); yield return Bekle(5);
            // Sızıntı: maç aç, menüye dön. İkinci turdan son tura bellek ve nesne sayısı artmamalı (uzun oturumda çökmenin ilk nedeni bellek).
            for (int d = 1; d <= 6; d++) { adim = "sizinti " + d; root.StartMatch(false, false, false); botAcik = true; yield return Bekle(12); botAcik = false; root.AnaMenu(); yield return Bekle(6); if (d == 2 || d == 6) yield return HzBellek("tur" + d); }
            adim = "kart"; yield return HzKart(Ayar.dil); yield return HzKart("ja"); yield return HzKart("th");
            SabitDt = 0; GameRoot.TurTohum = 0; Rakipler.Tohum = rt0; Ayar.target = tg0; Hz("olcek.son", HzOlcek(), "ms"); Hz("bellek.tepe", HzRss("VmHWM"), "MB"); HzHarita(); Hz("hata", hzHata, "adet"); Hz("tur_suresi", Time.realtimeSinceStartup - t0, "sn"); Application.logMessageReceived -= HzGunluk; foreach (var k in pfK) if (k.Valid) k.Dispose(); rap.AppendLine("hiz_bitti"); HzYaz();
        }
    }
}
