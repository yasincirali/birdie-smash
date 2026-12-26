// Ekran turu: Oyna kaydırılırken sahne tek parça mı (2026-12-25, yasin iPhone: "Oyna ekranında aşağı kaydırıldığında sahne de kayıyor orada
// sahne bütünlüğü devam etmeli"). `ekran/kisa-kaydirma-*` dalı → `-bskip kaydirma`. On üç boy (EkranTuruRekabet.RB_AD).
//   · En üstte aşağı çekme (212, 110, 40) ve yukarı kaydırma (60, 150): Şampiyon yolu (kar açık), kariyer ortası (solak), yeni oyuncu, hareketi azalt.
//   · Denetim: tribün, ışık, figürler ve kart aynı miktarda mı kaydı; çekince açılan yer dolu mu. "kaydırma özet · N kare · M sorun".
//   · Kariyer, Profil, Dolap ve Atölye'de aynı çekme.
//   · Video kareleri (kv_NNN.jpg, 30 kare/sn, 402×874 pt, iki kat piksel): çek, bırak, yukarı kaydır, geri dön.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Panel biriminde: x tribün, y ışık ve paneller, z figürler, w kart (ekrandaki üst kenarlar).
        public Vector4 KaydirmaYer()
        {
            var s = oynaSahne; int i = s != null && s.parent != null ? s.parent.IndexOf(s) + 1 : 0; float kart = i > 0 && i < s.parent.childCount ? s.parent[i].worldBound.yMin : float.NaN;
            return new Vector4(salonGorsel != null ? salonGorsel.worldBound.yMin : float.NaN, afisZemin.worldBound.yMin, afisImg.worldBound.yMin, kart);
        }
        public void TaniSayfaKaydir(Sekme s, float y) { var k = sekmeKok[(int)s]; var sv = k.Q<ScrollView>(null, "govde-kaydir") ?? k.Q<ScrollView>(); if (sv != null) sv.scrollOffset = new Vector2(0, y); }
    }

    public partial class EkranTuru
    {
        int kyKare, kySorun; float kyFark; Vector4 kyTaban;
        IEnumerator KaydirmaTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("kaydırma: menü ya da afiş yok"); yield break; }
            var af = root.afis; var p0 = Ayar.ilerleme; string d0 = Ayar.dil; bool r0 = Ayar.reduce, an0 = Ayar.antrenman, so0 = Ayar.solak; int yw = Screen.width, yh = Screen.height, w0 = Ayar.wins, xp0 = Ayar.gear.eko.xp;
            Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; Ayar.gear.eko.xp = 0; for (int s = 1; s < 28; s++) Ayar.gear.eko.xp += Gear.SvEsik(s);
            var usta = OhUsta(173);
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); string on = "ky_" + RB_AD[i] + "_"; bool tam = i == 0 || w == 402 || w == 440 || w == 1024;
                Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) { rap.AppendLine(on + " pencere istenen boyda açılmadı, atlandı"); continue; }
                Ayar.ilerleme = usta; yield return OhKur(ui, 12); ui.KarDene(true); yield return KyDizi(ui, af, on + "usta_kar_", tam ? new[] { 0f, -40, -110, -212, 60, 150 } : new[] { 0f, -110, -212, 90 }); ui.KarDene(false);
                Ayar.solak = true; RekabetBasamak(21); yield return OhKur(ui, 12); yield return KyDizi(ui, af, on + "orta_solak_", new[] { 0f, -150, 90 }); Ayar.solak = so0;
                Ayar.reduce = true; Ayar.ilerleme = usta; yield return OhKur(ui, 12); yield return KyDizi(ui, af, on + "azalt_", new[] { 0f, -150 }); Ayar.reduce = false;
                Ayar.antrenman = false; Ayar.wins = 0; Ayar.ilerleme = new Ilerleme(); yield return OhKur(ui, 12); yield return KyDizi(ui, af, on + "yeni_", new[] { 0f, -150, 60 }); Ayar.antrenman = true; Ayar.wins = w0;
                if (!tam) continue;
                // En açık ve en koyu ten: ışığın topa bakan yüzü patlatmadığı, koyu tende kenarın okunduğu burada görülür.
                string tn0 = Ayar.GORUNUM["ten"]; foreach (var tn in new[] { "t1", "t6" }) { Ayar.GORUNUM["ten"] = tn; root.GorunumDegisti(); Ayar.ilerleme = usta; yield return OhKur(ui, 12); yield return KyDizi(ui, af, on + "ten_" + tn + "_", new[] { 0f, -150 }); }
                Ayar.GORUNUM["ten"] = tn0; root.GorunumDegisti();
                Ayar.ilerleme = usta; yield return OhKur(ui, 8);
                foreach (var sk in new[] { Sekme.Kariyer, Sekme.Profil, Sekme.Soyunma, Sekme.Atolye })
                {
                    ui.SekmeAc(sk); yield return Bekle(20); ui.TaniSayfaKaydir(sk, -150); yield return Bekle(3); yield return Cek(on + "sayfa_" + sk.ToString().ToLowerInvariant() + "_c150"); ui.TaniSayfaKaydir(sk, 0);
                }
                ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
            }
            rap.AppendLine("kaydırma özet · " + kyKare + " kare · " + kySorun + " sorun");
            // video: parmağın yolu sabit, sahne ve kar sabit adımla
            yield return Boyut(804, 1748); if (Screen.width == 804)
            {
                Guvenli.ust = 124; Guvenli.alt = 68; Ayar.ilerleme = usta; yield return OhKur(ui, 20); ui.KarDene(true); yield return Bekle(5); ui.TaniKaydir(0); yield return Bekle(3); kyTaban = ui.KaydirmaYer(); kyFark = 0;
                for (int k = 0; k < 186; k++)
                {
                    float t = k / 30f; UiKok.TaniKar = t; ui.TaniKaydir(KyYol(t)); af.TaniDt = 0; af.TaniAdim(1 / 30f); yield return null; yield return new WaitForEndOfFrame(); var d = ui.KaydirmaYer() - kyTaban; for (int q = 0; q < 3; q++) if (!float.IsNaN(d[q])) kyFark = Mathf.Max(kyFark, Mathf.Abs(d[q] - d.w));
                    var tx = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; tx.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); File.WriteAllBytes(Path.Combine(dir, "kv_" + k.ToString("000") + ".jpg"), tx.EncodeToJPG(92)); Destroy(tx);
                }
                // süre: aynı oyuncu, kar açık; dururken ve iki yöne kaydırırken kare süresi, ana iş parçacığı ve ayrılan bellek (dört tur, sırayla)
                af.TaniDt = -1; UiKok.TaniKar = -1; var sr = new[] { new List<float>(), new List<float>() }; long[] gc = new long[2]; var gcK = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame");
                for (int tur = 0; tur < 8; tur++) { int w = tur % 2; ui.TaniKaydir(0); yield return Bekle(10); for (int k = 0; k < 90; k++) { if (w == 1) ui.TaniKaydir(KyYol(k / 90f * 5.8f)); yield return null; sr[w].Add(Time.unscaledDeltaTime * 1000); if (gcK.Valid) gc[w] += gcK.LastValue; } }
                gcK.Dispose(); for (int w = 0; w < 2; w++) { sr[w].Sort(); int n = sr[w].Count; rap.AppendLine("kaydırma süre · " + (w == 0 ? "dururken" : "kaydırırken") + " · ortanca " + sr[w][n / 2].ToString("F2") + " ms · %95 " + sr[w][n * 95 / 100].ToString("F2") + " ms · en uzun " + sr[w][n - 1].ToString("F2") + " ms · bellek " + (gc[w] / n) + " bayt/kare"); }
                ui.TaniKaydir(0);
                rap.AppendLine("kaydırma video · 186 kare · sahne katmanları ile kart arasında en büyük kayma farkı " + kyFark.ToString("F2")); UiKok.TaniKar = -1; ui.KarDene(false);
            }
            else rap.AppendLine("kaydırma video: pencere açılmadı");
            af.TaniDt = -1; Guvenli.test = false; Ayar.gear.eko.xp = xp0; Ayar.ilerleme = p0; Ayar.dil = d0; Ayar.reduce = r0; Ayar.antrenman = an0; Ayar.solak = so0; Ayar.wins = w0; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        // Kaydırma yeri (birim; eksi = aşağı çekilmiş): çek, tut, bırak (yayla dön), yukarı kaydır, geri dön, küçük çek.
        static float KyYol(float t)
        {
            float E(float a, float b, float x) { return Mathf.SmoothStep(0, 1, Mathf.Clamp01((x - a) / (b - a))); }
            return -200 * (E(.4f, 1.3f, t) - E(1.8f, 2.25f, t)) + 230 * (E(2.7f, 3.5f, t) - E(3.9f, 4.6f, t)) - 90 * (E(4.9f, 5.2f, t) - E(5.35f, 5.7f, t));
        }
        IEnumerator KyDizi(UiKok ui, Afis af, string on, float[] yer)
        {
            ui.TaniKaydir(0); af.TaniDt = 0; yield return Bekle(4); var t0 = ui.KaydirmaYer();
            foreach (float y in yer)
            {
                ui.TaniKaydir(y); yield return Bekle(3); yield return new WaitForEndOfFrame(); var d = ui.KaydirmaYer() - t0; bool sahne = Ayar.antrenman, kotu = Mathf.Abs(d.x - d.w) > .6f || sahne && (Mathf.Abs(d.y - d.w) > .6f || Mathf.Abs(d.z - d.w) > .6f);
                kyKare++; if (kotu) kySorun++; string ad = on + (y < 0 ? "c" + (-y).ToString("F0") : y > 0 ? "y" + y.ToString("F0") : "0"); rap.AppendLine(ad + " · tribün " + d.x.ToString("F1") + " ışık " + d.y.ToString("F1") + " figür " + d.z.ToString("F1") + " kart " + d.w.ToString("F1") + (kotu ? " SORUN" : "")); yield return Cek(ad);
            }
            ui.TaniKaydir(0); yield return Bekle(3); af.TaniDt = -1;
        }
    }
}
