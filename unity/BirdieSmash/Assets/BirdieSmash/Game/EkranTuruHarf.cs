// Ekran turu: yazı tipinde olmayan harfler (2026-12-28). `ekran/kisa-harf-*` → `-bskip harf`.
//   · Çince: Kariyer sekmeleri, Ayarlar (oyun istatistikleri), Dolap › Saç ("Geriye taralı"); Tayca: Kariyer ve Dolap. Dört boy.
//   · Maç içi yazı (IMGUI): dereceli maç sonunda ▲ ▼ (tr, en, zh, th) ve antrenmandaki "Hedefte! ★" (zh, th).
//   Harfin yazı tipinde olduğunu tool/dil/harf_kapi.py denetler; bu tur ekranda kutu çıkmadığını gösterir.
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Açık sayfada metni böyle başlayan ilk görünür etiketi kaydırma alanının ortasına getirir. false: etiket yok.
        public bool TaniYaziKaydir(string metin)
        {
            Label l = null; kok.Query<Label>().ForEach(x => { if (l == null && x.text != null && x.text.StartsWith(metin, System.StringComparison.Ordinal) && x.panel != null && x.worldBound.width > 1) l = x; }); if (l == null) return false;
            VisualElement p = l.parent; while (p != null && !(p is ScrollView)) p = p.parent; var sv = p as ScrollView; if (sv == null) return true;
            sv.scrollOffset = new Vector2(sv.scrollOffset.x, Mathf.Max(0, sv.scrollOffset.y + l.worldBound.center.y - sv.contentViewport.worldBound.center.y)); return true;
        }
    }

    public partial class EkranTuru
    {
        IEnumerator HarfKare(UiKok ui, string ad, string metin)
        {
            bool b = ui.TaniYaziKaydir(L.T(metin)); yield return Bekle(12); yield return Cek(ad); int n; string s = ui.TasmaDenetimi(ad, out n);
            rap.AppendLine(ad + " · \"" + L.T(metin) + "\" " + (b ? "bulundu" : "YOK") + " · " + n + " sorun"); if (n > 0) rap.AppendLine(s);
        }
        IEnumerator HarfTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("harf: menü yok"); yield break; }
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            string d0 = Ayar.dil; int yw = Screen.width, yh = Screen.height; Ayar.antrenman = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            foreach (int i in new[] { 0, 3, 7, 10 })
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(w, h); if (Screen.width != w || Screen.height != h) rap.AppendLine(RB_AD[i] + " BOY TUTMADI");
                foreach (var dl in new[] { "zh", "th" })
                {
                    string on = "hf_" + RB_AD[i] + "_" + dl; Ayar.dil = dl; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Kariyer); yield return Bekle(20); yield return HarfKare(ui, on + "_kariyer", "Turlar");
                    ui.SekmeAc(Sekme.Soyunma); yield return Bekle(10); ui.KarakterAc(UiKok.KAR_SAC); yield return Bekle(16); yield return HarfKare(ui, on + "_sac", "Geriye taralı");
                    ui.SekmeAc(Sekme.Oyna); yield return Bekle(10); ui.AyarlarAc(); yield return Bekle(16); yield return HarfKare(ui, on + "_ayar", "Oyun istatistiklerini paylaş"); root.AnaMenu(); yield return Bekle(8);
                }
                if (i != 0 && i != 3 && i != 10) continue;
                foreach (var dl in new[] { "tr", "en", "zh", "th" })
                {
                    if (i != 3 && dl != "th" && dl != "tr") continue; string on = "hf_" + RB_AD[i] + "_" + dl; Ayar.dil = dl;
                    yield return DereceKare(on + "_terfi", true, LigAni.Kur(true, 1182, new LigDurum { kupa = 1206, taban = 1200, mac = 20 }, 24), false);
                    yield return DereceKare(on + "_kademe_alt", false, LigAni.Kur(true, 875, new LigDurum { kupa = 861, taban = 700, mac = 20 }, -14), false);
                    if (dl != "zh" && dl != "th") continue;
                    root.StartMatch(false, false, false); botAcik = false; { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 4) yield return null; }
                    root.HudKatman.Say(L.Cumle("Hedefte! ★ 5/8"), new Vector3(0, 1.6f, -3), Kit.Hex("#C9EE4B"), 1.2f, true); yield return Bekle(14); yield return Cek(on + "_hedefte"); root.AnaMenu(); yield return Bekle(5);
                }
            }
            Ayar.dil = d0; Guvenli.test = false; yield return Boyut(yw, yh);
        }
    }
}
