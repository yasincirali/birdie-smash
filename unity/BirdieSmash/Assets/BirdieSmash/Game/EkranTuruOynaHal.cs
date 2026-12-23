// Ekran turu: Oyna'nın bütün hâlleri (2026-12-23, yasin iPhone 16 Pro, derleme 298: "Karşılaşma ve alt menu navbar garip duruyor").
// `ekran/kisa-oynahal-*` dalı → `-bskip oynahal`. On üç boy (EkranTuruRekabet.RB_AD), gerçek çentik paylarıyla.
//   · Hâller: soğuk açılış (paylar ilk yerleşimden sonra gelir), yeni oyuncu, kariyer ortası (bütün satırlar), tur finali, Şampiyon yolu (kısa
//     ve iki satır görev, 159 basamak geçilmiş), online sezon, yarım maç, reklam şeridi açılırken, en uzun dil, ×2 yazı; maskotlar, en yüksek
//     şapkalar, sırt eşyaları.
//   · Kaydırma: yukarı, en dibe, ters esneme; kaydırılmışken yeniden kurulan sayfa.
//   · Denetim (SahneDenetim, her karede): figür/raket/top üst şeridin arkasında kalmıyor, yan kenarda kesilmiyor, platform karta oturuyor.
//     Tek satır özet: "oyna hâl özet · N kare · M sorun".
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Ekranda görünen yerlerden (worldBound) ölçer: yerleşimin kendi hesabına güvenmez.
        public string SahneDenetim(out int sorun)
        {
            sorun = 0; var s = oynaSahne; var af = root.afis; if (s == null || s.panel == null || afisImg == null || af == null) { sorun = 1; return "sahne yok"; }
            if (!af.Acik || afisImg.resolvedStyle.display == DisplayStyle.None) return "sahne kapalı"; if (afisImg.resolvedStyle.visibility == Visibility.Hidden) return "sahne gizli (yer yok)";
            Rect k = afisImg.worldBound; float bas = ust.worldBound.yMax, kart = s.worldBound.yMax; int i = s.parent.IndexOf(s) + 1; if (i < s.parent.childCount) kart = Mathf.Min(kart, s.parent[i].worldBound.yMin);
            float platform = k.y + rzUst + (Afis.AYAK_CIZGI + .05f) * rzOlcek, bosluk = kart - platform; var sv = s.GetFirstAncestorOfType<ScrollView>(); float kay = sv != null ? sv.scrollOffset.y : 0;
            var rt = af.rt; var once = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); RenderTexture.active = once;
            var px = t.GetPixels32(); int W = rt.width, H = rt.height, en = -1, ustN = 0, yanN = 0; Object.Destroy(t);
            for (int y = 0; y < H; y++) { float py = k.yMax - (y + .5f) / H * k.height; for (int x = 0; x < W; x++) if (px[y * W + x].a > 60) { en = y; if (py < bas) ustN++; if (x == 0 || x == W - 1) yanN++; } }
            float tepe = en < 0 ? float.NaN : k.yMax - (en + 1f) / H * k.height - bas; var sb = "sahne " + s.layout.height.ToString("F0") + " · üstte boş " + tepe.ToString("F1") + " · karta boşluk " + bosluk.ToString("F1") + " · kaydırma " + kay.ToString("F0");
            if (en < 0) { sorun++; sb += " · BOŞ SAHNE"; } if (kay <= .5f && ustN > 2) { sorun++; sb += " · KESİK ÜST " + ustN + " piksel"; } if (yanN > 6) { sorun++; sb += " · KESİK YAN " + yanN; } if (Mathf.Abs(bosluk) > 7) { sorun++; sb += " · KARTTAN KOPUK"; }
            return sb;
        }
        public void TaniKaydir(float y) { var sv = oynaSahne != null ? oynaSahne.GetFirstAncestorOfType<ScrollView>() : null; if (sv != null) sv.scrollOffset = new Vector2(0, y); }
        public void TaniYerinde() { SekmeYerindeKur(Sekme.Oyna); }
        public void TaniSerit(bool ac) { if (reklamEl != null) reklamEl.style.height = ac ? Bant : 0f; }
        public float TaniKartBoy { get { var s = oynaSahne; int i = s != null && s.parent != null ? s.parent.IndexOf(s) + 1 : 0; return i > 0 && i < s.parent.childCount ? s.parent[i].layout.height : 0; } }
    }

    public partial class EkranTuru
    {
        int ohKare, ohSorun; readonly List<string> ohSorunlu = new List<string>();
        IEnumerator OynaHal()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("oyna hâl: menü ya da afiş yok"); yield break; }
            var af = root.afis; var p0 = Ayar.ilerleme; string d0 = Ayar.dil, m0 = Ayar.model; bool r0 = Ayar.reduce; int yw = Screen.width, yh = Screen.height; var g = Ayar.gear; int xp0 = g.eko.xp, tuy0 = g.eko.tuy, mac0 = Derece.Ben.mac;
            var koz0 = new Dictionary<string, string>(Ayar.KOZ); Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            g.eko.xp = 0; for (int L_ = 1; L_ < 27; L_++) g.eko.xp += Gear.SvEsik(L_); g.eko.tuy = 40071;
            // Şampiyon yolu: görevi en uzun ve en kısa yazılan basamaklar (150 civarı; final dışı ve final)
            int uzunN = 159, kisaN = 155, uz = 0, kz = 999; for (int n = 144; n < 168; n++) { var gv = Match.GorevBul(UstaYolu.GorevId(n)); int b = gv != null ? L.Cumle(gv.ad).Length : 0; if (b > uz) { uz = b; uzunN = n; } if (b > 0 && b < kz) { kz = b; kisaN = n; } }
            Ilerleme ustaU = OhUsta(uzunN), ustaK = OhUsta(kisaN), ustaY = OhUsta(159); rap.AppendLine("oyna hâl · en uzun görev basamak " + (uzunN + 1) + " (" + uz + " harf), en kısa " + (kisaN + 1) + " (" + kz + ") · Sv " + g.Seviye());
            // en uzun dil: Şampiyon yolu kartının boyu (402 pt)
            Guvenli.ust = 62; Guvenli.alt = 34; yield return Boyut(402, 874); string uzDil = "tr"; float uzBoy = 0; Ayar.ilerleme = ustaU;
            foreach (var d in L.DILLER) { Ayar.dil = d; ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(8); float b = ui.TaniKartBoy; rap.AppendLine("oyna hâl dil " + d + " kart boyu " + b.ToString("F0")); if (b > uzBoy + .5f) { uzBoy = b; uzDil = d; } }
            if (uzDil == "tr") uzDil = "ms"; Ayar.dil = "tr";
            string[] maskot = { "kedi", "hamambocegi", "tavsan", "tuycuk", "panda", "robot", "oyuncak_uzun", "oyuncak_guclu" }, sapka = { "cam_agaci", "buyucu", "sombrero", "balkabagi", "tek_boynuz", "dondurma" }, sirt = { "balon", "yelpaze", "melek_kanat", "havai_fisek", "kelebek_kanat", "seker_baston" }, jest = { "t_zipla", "t_kap", "t_dokun" };
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); string on = "oh_" + RB_AD[i] + "_"; float us = RB_UST[i], al = RB_ALT[i];
                // soğuk açılış: sayfa çentik payı bilinmeden yerleşir, pay sonra gelir, sayfa yeniden kurulmaz (yasin'in telefonundaki hâl)
                Guvenli.ust = 0; Guvenli.alt = 0; yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) { rap.AppendLine(on + " pencere istenen boyda açılmadı, atlandı"); continue; }
                Ayar.ilerleme = ustaY; yield return OhKur(ui, 10); Guvenli.ust = us; Guvenli.alt = al; yield return Bekle(10); yield return OhCek(ui, af, on + "soguk", "bekle", .5f);
                // reklam şeridi açılır (sayfa yeniden kurulmaz)
                ui.TaniSerit(true); yield return Bekle(20); yield return OhCek(ui, af, on + "serit", null, .2f); ui.TaniSerit(false); yield return Bekle(20); yield return OhCek(ui, af, on + "seritsiz", null, .1f, false);
                // yeni oyuncu
                Ayar.antrenman = false; int w0 = Ayar.wins; Ayar.wins = 0; yield return OhKur(ui, 12); yield return Cek(on + "yeni"); int tn; rap.AppendLine(ui.TasmaDenetimi(on + "yeni", out tn)); Ayar.antrenman = true; Ayar.wins = w0;
                // kariyer ortası: sezon, hediye, sandık, seviye, bildirim satırları; yüksek şapka, sırt eşyası, sıçrama
                Ayar.KOZ[Kozmetik.SAPKA] = sapka[i % sapka.Length]; Ayar.KOZ[Kozmetik.SIRT] = sirt[i % sirt.Length]; Derece.Ben.mac = 3; root.bildirimSor = true; RekabetBasamak(20 + i % 4);
                yield return OhKur(ui, 12); yield return OhCek(ui, af, on + "orta", jest[i % 3], 1.35f);
                ui.TaniKaydir(70); yield return Bekle(4); yield return OhCek(ui, af, on + "kay70", null, .1f, i % 4 == 1); ui.TaniYerinde(); yield return Bekle(6); yield return OhCek(ui, af, on + "kay70_yeniden", null, .1f, false);
                ui.TaniKaydir(9999); yield return Bekle(4); yield return Cek(on + "dip"); ui.TaniKaydir(-60); yield return OhCek(ui, af, on + "esneme", null, .02f); ui.TaniKaydir(0); yield return Bekle(6); root.bildirimSor = false;
                // tur finali
                Ayar.KOZ[Kozmetik.SAPKA] = sapka[(i + 3) % sapka.Length]; Ayar.KOZ[Kozmetik.SIRT] = sirt[(i + 3) % sirt.Length]; RekabetBasamak(5); yield return OhKur(ui, 12); yield return OhCek(ui, af, on + "final", "capraz", 2.4f);
                Ayar.KOZ.Clear(); foreach (var kv in koz0) Ayar.KOZ[kv.Key] = kv.Value;
                // Şampiyon yolu: iki satır ve kısa görev, maskotla
                if (Ayar.ModelVar(maskot[i % maskot.Length])) Ayar.model = maskot[i % maskot.Length]; Ayar.ilerleme = ustaU; yield return OhKur(ui, 12); yield return OhCek(ui, af, on + "usta_uzun", "gozum", 1.4f); Ayar.model = m0;
                Ayar.ilerleme = ustaK; yield return OhKur(ui, 12); yield return OhCek(ui, af, on + "usta_kisa", jest[(i + 1) % 3], 1.35f);
                // en uzun dil
                Ayar.dil = uzDil; Ayar.ilerleme = ustaU; yield return OhKur(ui, 12); yield return OhCek(ui, af, on + "dil_" + uzDil, "t_dokun", 1.3f); Ayar.dil = "tr";
                // yarım maç (yeni maç onayıyla en uzun hâli Oyna'nın kendi düğmesinden açılır; burada kısa hâli)
                root.yarim = new YarimMac { mod = "kariyer", g = 5, durum = "sc0=7;sc1=5" }; RekabetBasamak(5); yield return OhKur(ui, 12); yield return OhCek(ui, af, on + "yarim", "bekle", .5f); root.yarim = null;
                // çok büyük yazı
                if (i == 0 || i == 5 || i == 7 || i == 11) { Ayar.yaziTest = 2; Ayar.ilerleme = ustaU; yield return OhKur(ui, 20); yield return OhCek(ui, af, on + "x2", "bekle", .5f); Ayar.yaziTest = 0; }
            }
            rap.AppendLine("oyna hâl özet · " + ohKare + " kare · " + ohSorun + " sorun" + (ohSorunlu.Count > 0 ? " · " + string.Join(" ", ohSorunlu) : ""));
            Guvenli.test = false; Derece.Ben.mac = mac0; g.eko.xp = xp0; g.eko.tuy = tuy0; Ayar.ilerleme = p0; Ayar.dil = d0; Ayar.model = m0; Ayar.reduce = r0; af.TaniDt = -1; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        static Ilerleme OhUsta(int n) { var u = new Ilerleme { Ad = "Yasin" }; for (int t = 0; t < KariyerVeri.Turlar.Length; t++) for (int b = 0; b < 6; b++) u.tur[t][b] = 3; for (int i = 0; i < n; i++) u.UstaIsle(i, true, false); return u; }
        IEnumerator OhKur(UiKok ui, int kare) { ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(kare); }
        // Jest boyunca on adımda bir denetler (kare atlanmaz), sonunda kareyi çeker.
        IEnumerator OhCek(UiKok ui, Afis af, string ad, string jest, float sn, bool cek = true)
        {
            if (jest != null && jest != "bekle") af.Rek.Oynat(jest, true); int s = 0, kotu = 0, n = Mathf.Max(1, Mathf.RoundToInt(sn * 60)); string son = "", ilk = null; af.TaniDt = 0;
            for (int k = 0; k < n; k += 15)
            {
                for (int q = 0; q < Mathf.Min(15, n - k); q++) af.TaniAdim(1 / 60f); yield return null; yield return new WaitForEndOfFrame(); son = ui.SahneDenetim(out s); if (s > 0) { kotu++; if (ilk == null) ilk = son; }
            }
            ohKare++; if (kotu > 0) { ohSorun++; ohSorunlu.Add(ad); } rap.AppendLine(ad + " · " + (ilk ?? son) + (kotu > 0 ? " SORUN" : "") + " · " + ui.SahneTani);
            if (!cek) yield break; yield return Cek(ad); int tn; rap.AppendLine(ui.TasmaDenetimi(ad, out tn));
        }
    }
}
