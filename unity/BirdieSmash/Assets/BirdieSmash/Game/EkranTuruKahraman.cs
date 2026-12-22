// Ekran turu: menü kahramanı (2026-12-22, Konsept 03; Game/Kahraman.cs). `ekran/kisa-kahraman-*` dalı → `-bskip kahraman`.
// Kareler (#123576 zemin üstüne bindirilmiş, menü bandının rengi): her model (Oyuncak 3B'nin dört beden tipi + yedi maskot) × üç poz
// (smaç tepesi, maç sonu sevinci, kayıp) tek tek `kahraman_<model>_<poz>.png`, model başına yan yana şerit, hepsi bir arada küçük
// ızgara; ek olarak smaç hareketleri (yay, makas, dönerek), sevinç çeşitleri ve zafer anları, rakipler. Rapor satırı: kadraj, çizim
// süresi, kenar kesiği (karenin üst/alt/yan kenarında opak piksel varsa "KESİK"). Oyuncu kaydı değişmez: model ve seçimler geri konur.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static readonly Color KH_ZEMIN = new Color(0x12 / 255f, 0x35 / 255f, 0x76 / 255f);
        IEnumerator KahramanTuru()
        {
            { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 6) yield return null; }   // açılış logosu ve ilk menü bitsin
            string m0 = Ayar.model; var koz0 = new Dictionary<string, string>(Ayar.KOZ);
            var modeller = new List<KeyValuePair<string, string>>();   // (dosya adı, model|tip)
            foreach (var o in Kozmetik.Liste(Kozmetik.TIP)) modeller.Add(new KeyValuePair<string, string>("oyuncak_" + o.id, "oyuncak|" + o.id));
            foreach (var m in Ayar.MODELLER) if (m != "oyuncak" && Ayar.ModelVar(m)) modeller.Add(new KeyValuePair<string, string>(m, m + "|"));
            rap.AppendLine("kahraman: " + modeller.Count + " model · " + Kahraman.EN + "×" + Kahraman.BOY);
            const int K = 180, KB = 240; var izgara = new Texture2D(K * modeller.Count, KB * 3, TextureFormat.RGB24, false);
            int sutun = 0;
            foreach (var kv in modeller)
            {
                var par = kv.Value.Split('|'); var serit = new Texture2D(Kahraman.EN * 3, Kahraman.BOY, TextureFormat.RGB24, false);
                foreach (Kahraman.Poz p in new[] { Kahraman.Poz.Smac, Kahraman.Poz.Sevinc, Kahraman.Poz.Kayip })
                {
                    var g = KhGor(par[0], par[1]); string ad = "kahraman_" + kv.Key + "_" + p.ToString().ToLowerInvariant();
                    var tex = KhCiz(ad, () => Kahraman.Deneme(g, p));
                    if (tex != null)
                    {
                        serit.SetPixels((int)p * Kahraman.EN, 0, Kahraman.EN, Kahraman.BOY, tex.GetPixels());
                        var kk = KhKucult(tex, K, KB); izgara.SetPixels(sutun * K, (2 - (int)p) * KB, K, KB, kk); Destroy(tex);
                    }
                    yield return null;
                }
                serit.Apply(); File.WriteAllBytes(Path.Combine(dir, "kahraman_serit_" + kv.Key + ".png"), serit.EncodeToPNG()); Destroy(serit);
                sutun++; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            izgara.Apply(); File.WriteAllBytes(Path.Combine(dir, "kahraman_hepsi.png"), izgara.EncodeToPNG()); Destroy(izgara);
            // smaç hareketleri ve sevinç çeşitleri (Dolap seçimleri), iki modelde
            foreach (var mdl in new[] { "oyuncak|atlet", "kedi|", "robot|" })
            {
                var par = mdl.Split('|'); string on = "kahraman_ek_" + par[0];
                foreach (var sm in new[] { "yay", "makas", "donerek" }) { var g = KhGor(par[0], par[1]); var t = KhCiz(on + "_smac_" + sm, () => Kahraman.Deneme(g, Kahraman.Poz.Smac, sm)); if (t != null) Destroy(t); yield return null; }
                foreach (var sv in new[] { "selam", "zipla", "dalga", "kar_topu", "yildiz", "disko" }) { var g = KhGor(par[0], par[1]); var t = KhCiz(on + "_sevinc_" + sv, () => Kahraman.Deneme(g, Kahraman.Poz.Sevinc, sv)); if (t != null) Destroy(t); yield return null; }
            }
            // rakipler (Şampiyon Yolu): kariyer tarzları
            int n = 0;
            foreach (var st in KariyerVeri.Stil.Values)
            {
                if (n++ >= 8) break; var s = st;
                var t = KhCiz("kahraman_rakip_" + s.id, () => Kahraman.DenemeRakip(s)); if (t != null) Destroy(t); yield return null;
            }
            // önbellekli yol: Benim / Hazir / Isit (aynı anahtar ikinci kez çizilmez)
            Ayar.model = "oyuncak";
            float a0 = Time.realtimeSinceStartup; int isit = 0; while (Kahraman.Isit() && isit < 5) isit++;
            var b1 = Kahraman.BenimHazir(Kahraman.Poz.Smac); var b2 = Kahraman.Benim(Kahraman.Poz.Smac);
            rap.AppendLine("kahraman önbellek: Isit " + isit + " çizim " + ((Time.realtimeSinceStartup - a0) * 1000).ToString("F0") + " ms · hazır " + (b1 != null) + " · aynı RT " + (b1 == b2) + " · sonra Isit " + Kahraman.Isit());
            Kahraman.Bosalt();
            Ayar.model = m0; foreach (var kv in koz0) Ayar.KOZ[kv.Key] = kv.Value;
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            root.AnaMenu(); yield return Bekle(5);
        }
        // 2026-12-22 (yasin ekranı, Şampiyon yolu: smaç pozunda bilek fazla kırık, bacaklar oturur gibi): temas anı çevresinde u taraması,
        // dört smaç hareketi ve üç model; şerit başına bir PNG (kahu_<model>_<smaç>.png, soldan sağa u sırası). `ekran/kisa-kahu-*`.
        // 2026-12-22 (koordinatör: menü kahramanında iki Sprint'te gözbebeği görünmüyor, göz bembeyaz). Gözler gövde ağında (kemik yok),
        // iris gözün üst yarısında; üstten bakan kamera (SMAC_BAKIS −8) üst kapağın gölgesinde bırakıyor. Kamera bakışı × baş sınırı ızgarası,
        // iki Sprint, kedi, hamamböceği; önden (yön 0) ve bant açısı (40). Çıktı kahu_goz_<model>_yon<y>.png, satır bakış, sütun sınır.
        IEnumerator KahUTuru()
        {
            { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 6) yield return null; }
            string m0 = Ayar.model; var koz0 = new Dictionary<string, string>(Ayar.KOZ);
            float[] bakis = { -8, 0, 6 }, sinir = { 28, 20 };
            rap.AppendLine("kahu göz: bakış " + string.Join(" ", System.Array.ConvertAll(bakis, x => x.ToString("0"))) + " · baş sınırı " + string.Join(" ", System.Array.ConvertAll(sinir, x => x.ToString("0"))));
            const int K = 270, KB = 360;
            foreach (var mdl in new[] { "oyuncak|atlet", "oyuncak|kadin", "kedi|", "hamambocegi|" })
                foreach (var yon in new[] { 0f, 40f })
                {
                    var par = mdl.Split('|'); var izg = new Texture2D(K * sinir.Length, KB * bakis.Length, TextureFormat.RGB24, false);
                    for (int bi = 0; bi < bakis.Length; bi++)
                        for (int si = 0; si < sinir.Length; si++)
                        {
                            Kahraman.TestYon = yon; Kahraman.TestBakis = bakis[bi]; Kahraman.TestBasSinir = sinir[si]; var g = KhGor(par[0], par[1]);
                            var t = KhCiz("kahu_goz_tek_" + par[0] + par[1] + "_yon" + (int)yon + "_b" + bakis[bi] + "_s" + sinir[si], () => Kahraman.Deneme(g, Kahraman.Poz.Smac, "duz"));
                            if (t != null) { izg.SetPixels(si * K, (bakis.Length - 1 - bi) * KB, K, KB, KhKucult(t, K, KB)); Destroy(t); }
                            yield return null;
                        }
                    izg.Apply(); File.WriteAllBytes(Path.Combine(dir, "kahu_goz_" + par[0] + par[1] + "_yon" + (int)yon + ".png"), izg.EncodeToPNG()); Destroy(izg);
                    File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
                }
            Kahraman.TestYon = float.NaN; Kahraman.TestBakis = float.NaN; Kahraman.TestBasSinir = -1; Ayar.model = m0; foreach (var kv in koz0) Ayar.KOZ[kv.Key] = kv.Value;
        }
        static PlayerView.Gorunum KhGor(string model, string tip)
        {
            Ayar.model = model; if (!string.IsNullOrEmpty(tip)) Ayar.KOZ[Kozmetik.TIP] = tip;
            var g = PlayerView.Benim(); g.model = model; if (!string.IsNullOrEmpty(tip)) g.tip = tip; return g;
        }
        // Çizer, #123576 üstüne bindirir (doku düz alfa: c · a + zemin · (1 − a)), PNG yazar, rapor satırı ekler; bindirilmiş dokuyu döner.
        Texture2D KhCiz(string ad, System.Func<Texture2D> ciz)
        {
            float t0 = Time.realtimeSinceStartup; var ham = ciz(); float ms = (Time.realtimeSinceStartup - t0) * 1000;
            if (ham == null) { rap.AppendLine(ad + " · ÇİZİLEMEDİ"); return null; }
            var px = ham.GetPixels(); int w = ham.width, h = ham.height, ust = 0, alt = 0, yan = 0, dolu = 0; Destroy(ham);
            for (int i = 0; i < px.Length; i++)
            {
                var c = px[i]; float a = Mathf.Clamp01(c.a);
                if (a > .5f) { dolu++; int x = i % w, y = i / w; if (y == h - 1) ust++; if (y == 0) alt++; if (x == 0 || x == w - 1) yan++; }
                px[i] = new Color(c.r * a + (1 - a) * KH_ZEMIN.r, c.g * a + (1 - a) * KH_ZEMIN.g, c.b * a + (1 - a) * KH_ZEMIN.b, 1);
            }
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false); tex.SetPixels(px); tex.Apply();
            File.WriteAllBytes(Path.Combine(dir, ad + ".png"), tex.EncodeToPNG());
            rap.AppendLine(ad + " · " + Kahraman.SonKadraj + " · " + ms.ToString("F0") + " ms · doluluk %" + (100f * dolu / px.Length).ToString("F0") + (ust + alt + yan > 0 ? " · KESİK üst " + ust + " alt " + alt + " yan " + yan : " · kesik yok"));
            return tex;
        }
        static Color[] KhKucult(Texture2D t, int w, int h)
        {
            var o = new Color[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o[y * w + x] = t.GetPixelBilinear((x + .5f) / w, (y + .5f) / h);
            return o;
        }
    }
}
