// Ekran turu: Oyna'da yarım maç kartı (2027-01-01, UI/YarimMacKart.cs). `ekran/kisa-yarimmac-*` dalı → `-bskip yarimmac`.
//   · On üç boy: kart ve onay adımı; kartın boyu, altındaki kartın yeri ve sahne iki adımda aynı mı ("zıplama").
//   · 320, 402 ve 1024 genişlikte dokuz dil (en uzun etiket: Hızlı maç), dört boyda ×2 yazı (tr, ms).
//   · Gerçek yol: maç başlar, duraklar, menüye dönülür; Vazgeç, erken basılan "Maçı bırak" (silmez), sonra silme ve sayfanın "Maça başla"ya dönmesi.
//   · Telefon pikselinde iki kare çifti (750×1334, 1206×2622): önce/sonra resmi için.
// Eski düğmeleri de tanır (ad listesi), aynı dosya ana sürümde "önce" karelerini çeker. Özet: "yarım maç özet · N kare · M sorun".
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        int ymKare, ymSorun;
        void YmSorun(string ad, string ne) { ymSorun++; rap.AppendLine("yarım maç SORUN " + ad + " · " + ne); }
        // Görünen düğmeyi ekran okuyucu adının başından bulur ve parmakla basılmış gibi basar.
        static bool YmBas(UiKok ui, params string[] adlar)
        {
            foreach (var a in adlar) foreach (var d in ui.ErisimListe()) if (d.rol == "dugme" && d.etiket.StartsWith(YmAd(a)))
            {   // büyük yazıda düğme kıvrımın altında kalabilir
                var sv = d.oge.GetFirstAncestorOfType<ScrollView>(); if (sv != null) { var g = sv.contentViewport.worldBound; var b = d.oge.worldBound; if (b.yMax > g.yMax || b.yMin < g.yMin) sv.ScrollTo(d.oge); }
                return ui.ErisimBas(d.oge);
            }
            return false;
        }
        static string YmAd(string a) { return L.T(a).Replace("\u200B", ""); }   // Tayca sözcük araları okuyucu adında yok
        static bool YmVar(UiKok ui, string ad) { foreach (var d in ui.ErisimListe()) if (d.etiket.StartsWith(YmAd(ad))) return true; return false; }
        static VisualElement YmOge(UiKok ui, string sinif) { var doc = ui.GetComponent<UIDocument>(); return doc != null && doc.rootVisualElement != null ? doc.rootVisualElement.Q(className: sinif) : null; }
        static string YmOlcu(UiKok ui, out float kart, out float mod)
        {
            var k = YmOge(ui, "yarim-kart"); var m = YmOge(ui, "k3-mod-satir"); kart = k != null ? k.layout.height : 0; mod = m != null ? m.layout.y : 0;
            string s = "kart " + kart.ToString("F1") + " · alttaki kart y " + mod.ToString("F1"); if (k != null) { var t = k.Q(className: "yarim-tire"); if (t != null) s += " · tire sapması " + (t.worldBound.center.x - k.worldBound.center.x).ToString("F1"); } return s;
        }
        IEnumerator YmCift(UiKok ui, string ad, bool cek, bool buyuk = false)
        {
            yield return OhKur(ui, buyuk ? 24 : 14); float k0, m0, k1, m1; int s; string o0 = YmOlcu(ui, out k0, out m0);
            if (cek) yield return Cek(ad); var r = ui.TasmaDenetimi(ad, out s); rap.AppendLine(r); ymKare++; if (s > 0) ymSorun++;
            if (!YmBas(ui, "Maçı bırak", "Yeni maç başlat")) { YmSorun(ad, "bırak düğmesi yok"); yield break; }
            yield return Bekle(8); string o1 = YmOlcu(ui, out k1, out m1);
            if (cek) yield return Cek(ad + "_onay"); r = ui.TasmaDenetimi(ad + "_onay", out s); rap.AppendLine(r); ymKare++; if (s > 0) ymSorun++;
            rap.AppendLine(ad + " · " + o0 + " → " + o1 + " · " + ui.SahneTani);
            if (k0 > 0 && (Mathf.Abs(k1 - k0) > 1.2f || Mathf.Abs(m1 - m0) > 1.2f)) YmSorun(ad, "zıplama: " + o0 + " → " + o1);
        }
        IEnumerator YarimMacTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("yarım maç: menü yok"); yield break; }
            var p0 = Ayar.ilerleme; string d0 = Ayar.dil; bool km0 = Ayar.kariyerModu; int yw = Screen.width, yh = Screen.height; Ayar.antrenman = true; Ayar.dil = "tr"; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            string uzun = null; foreach (var kv in KariyerVeri.Stil) if (uzun == null || kv.Value.isim.Length > KariyerVeri.Stil[uzun].isim.Length) uzun = kv.Key;
            var kariyer = new YarimMac { mod = "kariyer", g = 5, durum = "sc0=7;sc1=5" }; var hizli = new YarimMac { mod = "hizli", stil = uzun, durum = "sc0=18;sc1=20" };
            RekabetBasamak(5); for (int i = 0; i < 900 && (i < 30 || root.HudKatman != null && root.HudKatman.PerdeVar); i++) yield return null;   // açılış perdesi kalksın
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(w, h);
                if (Screen.width != w || Screen.height != h) { YmSorun(RB_AD[i], "pencere istenen boyda açılmadı"); continue; }
                string on = "ym_" + RB_AD[i] + "_"; root.yarim = kariyer; yield return YmCift(ui, on + "tr", true);
                root.yarim = hizli; yield return YmCift(ui, on + "hizli", i == 0 || i == 5);
                if (i == 0 || i == 5 || i == 12) foreach (var dl in L.DILLER) { if (dl == "tr") continue; Ayar.dil = dl; yield return YmCift(ui, on + dl, i != 12); }
                if (i == 0 || i == 5 || i == 7 || i == 11) foreach (var dl in new[] { "tr", "ms" }) { Ayar.dil = dl; Ayar.yaziTest = 2; yield return YmCift(ui, on + "x2_" + dl, true, true); Ayar.yaziTest = 0; }
                Ayar.dil = "tr";
            }
            // telefon pikselinde: küçük iPhone (SE) ve iPhone 16 Pro
            RekabetBasamak(47); root.yarim = new YarimMac { mod = "kariyer", g = 47, durum = "sc0=1;sc1=4" };
            Guvenli.ust = 40; Guvenli.alt = 0; yield return Boyut(750, 1334); yield return YmCift(ui, "ym_px_kucuk", true);
            Guvenli.ust = 186; Guvenli.alt = 102; yield return Boyut(1206, 2622); yield return YmCift(ui, "ym_px_buyuk", true);
            // gerçek yol: bellekte bekleyen maç
            RekabetBasamak(5); root.yarim = null; Guvenli.ust = 62; Guvenli.alt = 34; yield return Boyut(402, 874); Ayar.kariyerModu = true; Ayar.kariyerSecim = -1;
            for (int tur = 0; tur < 2; tur++)
            {
                root.StartMatch(false, false, false); yield return Bekle(60); root.Duraklat(); yield return Bekle(5); root.AnaMenu(); yield return Bekle(30); string on = "ym_yol" + tur;
                if (!root.BekleyenVar) { YmSorun(on, "maç beklemiyor"); continue; } yield return Cek(on + "_1_bekliyor");
                if (tur == 0)
                {
                    if (!YmBas(ui, "Devam et", "Maça devam et")) YmSorun(on, "devam düğmesi yok"); yield return Bekle(60); if (root.ekran != Ekran.Oyun) YmSorun(on, "devam edince maç açılmadı"); else { yield return Cek(on + "_2_devam"); root.Duraklat(); yield return Bekle(5); } root.AnaMenu(); yield return Bekle(20); continue;
                }
                if (YmOge(ui, "yarim-kart") == null) break;   // ana sürümdeki eski düğmeler: yalnız kareler
                YmBas(ui, "Maçı bırak"); yield return null; yield return null; YmBas(ui, "Vazgeç"); yield return Bekle(4); if (!root.BekleyenVar || !YmVar(ui, "Maça devam et")) YmSorun(on, "Vazgeç kartı geri getirmedi");
                UiKok.yarimOnayBekle = 30; YmBas(ui, "Maçı bırak"); yield return Bekle(3); YmBas(ui, "Maçı bırak"); yield return Bekle(3); UiKok.yarimOnayBekle = .4f;
                rap.AppendLine(on + " · erken basış " + (root.BekleyenVar ? "silmedi" : "SİLDİ") ); if (!root.BekleyenVar) { YmSorun(on, "erken basış maçı sildi"); break; }
                float son = Time.realtimeSinceStartup + .6f; while (Time.realtimeSinceStartup < son) yield return null;
                YmBas(ui, "Maçı bırak"); yield return Bekle(20); yield return Cek(on + "_3_birakildi");
                if (root.BekleyenVar || YmOge(ui, "yarim-kart") != null) YmSorun(on, "maç silinmedi"); if (!YmVar(ui, "Maça başla")) YmSorun(on, "sayfa Maça başla'ya dönmedi"); var isaret = YmOge(ui, "sekme-devam"); if (isaret != null && isaret.resolvedStyle.display != DisplayStyle.None) YmSorun(on, "sekmede yarım maç işareti kaldı");
                rap.AppendLine(on + " · bırakıldı · bekleyen " + root.BekleyenVar + " · " + ui.SahneTani);
            }
            rap.AppendLine("yarım maç özet · " + ymKare + " kare · " + ymSorun + " sorun");
            Guvenli.test = false; Ayar.ilerleme = p0; Ayar.dil = d0; Ayar.kariyerModu = km0; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
