// Ekran turu: yeni isteğe bağlı reklam yerleri (2026-12-24, yasin: "Hepsini hazırla", "Maks reklam gösterimi ama oyuncuyu da
// rahatsız etmeyecek şekilde"; rapor https://claude.ai/artifact/SuP7YpdtdkZeqRhCQ5XnQH). `ekran/kisa-reklamyer-*` dalı → `-bskip reklamyer`.
//   · On üç boy (EkranTuruMenu ile aynı tablo, güvenli alanlarıyla), iki oyuncu (yeni: Sv 4; ileri: Sv 27, Şampiyon yolu), reklam yüklü ve
//     yüklü değil. CI'da AdMob yok: "yüklü" hâli ReklamHazirTest ile taklit edilir (ReklamSdk.OdulluHazir yalnız editör/CI'da buna bakar); teklif kuralları gerçek.
//   · Kareler: Dükkân (Bedava Tüy + hedef satırında Eksiği tamamla), Dolap'ta hedef düğmesi (Eksiği tamamla), seviye anı (Sv ödülünü
//     katla), Seviye yolu (bekleyen katlama), Profil › Koleksiyon (Ödülü katla). Yüklü değilken aynı sayfalar düğmesiz olmalı.
//   · Ayarlar sayfasının dibi (Uygunsuz reklamı bildir satırı, kendi PR'ında; deneme dalında birlikte çekilir).
//   · Beş boyda maç sonu kartı: kazanılan maç ve küçük ödüllü kayıp (teklif kendi satırında mı, teselli +20 mi).
//   · 390×845'te en uzun dil Malayca ve ×2 yazı. Her karede UiKok.TasmaDenetimi; sonda "reklam yerleri özet · N kare · M sorun".
// Örnek durum kaydedilmez: ekonomi, hedef, reklam ve katlama kayıtları turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        int ryKare, rySorun; readonly System.Text.StringBuilder rySorunlu = new System.Text.StringBuilder();
        IEnumerator RyCek(UiKok ui, string ad)
        {
            yield return Cek(ad); int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n)); ryKare++; if (n > 0) { rySorun++; rySorunlu.Append(" " + ad + ":" + n); }
        }

        static void RyDibe(UiKok ui)
        {
            var k = ui.KokEleman; if (k == null) return; ScrollView son = null;
            k.Query<ScrollView>().ForEach(sv => { if (sv.resolvedStyle.display != DisplayStyle.None && sv.worldBound.height > 100) son = sv; });
            if (son != null) son.scrollOffset = new Vector2(0, Mathf.Max(0, son.contentContainer.layout.height - son.contentViewport.layout.height));
        }
        IEnumerator ReklamYerTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("reklam yerleri: menü yok"); yield break; }
            var g = Ayar.gear; var acik0 = new HashSet<string>(g.eko.acik); int tuy0 = g.eko.tuy, xp0 = g.eko.xp, w0 = Ayar.wins; var p0 = Ayar.ilerleme; string d0 = Ayar.dil;
            string rek0 = PlayerPrefs.GetString(OdulluReklam.ANAHTAR, ""), sv0 = PlayerPrefs.GetString(ReklamKatla.SV_ANAHTAR, ""), set0 = PlayerPrefs.GetString(ReklamKatla.SET_ANAHTAR, ""), hd0 = PlayerPrefs.GetString(Hedef.ANAHTAR, "");
            int yw = Screen.width, yh = Screen.height; Ayar.antrenman = true; Ayar.dil = "tr"; Ayar.wins = 10; PlayerPrefs.DeleteKey(OdulluReklam.ANAHTAR);
            // hedef: Sv 4'te açık, sahip olunmayan, fiyatı 300'den büyük ilk şapka; Tüy fiyattan 100 eksik (Eksiği tamamla görünür)
            string hk = Kozmetik.SAPKA, hi = null; int hf = 0;
            foreach (var kt in new[] { Kozmetik.SAPKA, Kozmetik.SAC, Kozmetik.YUZ, Kozmetik.SIRT, Kozmetik.SEVINC }) { foreach (var o in Kozmetik.Liste(kt)) if (o.sv <= 4 && o.fiyat >= 120 && !Kozmetik.Sahip(g, kt, o.id)) { hk = kt; hi = o.id; hf = o.fiyat; break; } if (hi != null) break; }
            rap.AppendLine("reklam yerleri · hedef " + hk + ":" + (hi ?? "yok") + " fiyat " + hf);
            // Koleksiyon: "kort" seti tamam ve ödülü alınmış (Ödülü katla görünür)
            foreach (var kat in Koleksiyon.SAYILAN) foreach (var o in Kozmetik.Liste(kat)) if (o.koleksiyon == "kort") g.eko.acik.Add(kat + ":" + o.id);
            int setTuy = Koleksiyon.OdulAl(g, "kort"); rap.AppendLine("reklam yerleri · kort set ödülü " + setTuy + " · alındı " + Koleksiyon.OdulAlindi(g, "kort"));
            var boylar = new[] {
                new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
                new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
                new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
                new Vector4(1024, 1366, 24, 20) };
            var pYeni = new Ilerleme(); pYeni.Ad = "Yasin"; for (int i = 0; i < 12; i++) pYeni.MacSay(3); var pIleri = IleriOyuncu();
            foreach (var durum in new[] { "yeni", "ileri" })
            {
                Ayar.ilerleme = durum == "yeni" ? pYeni : pIleri; int svH = durum == "yeni" ? 4 : 27;
                g.eko.xp = 300; for (int L_ = 1; L_ < svH; L_++) g.eko.xp += Gear.SvEsik(L_);
                foreach (var b in boylar)
                {
                    int bw = (int)b.x, bh = (int)b.y; Guvenli.test = true; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.sol = 0; Guvenli.sag = 0;
                    yield return Boyut(bw, bh); if (Screen.width != bw || Screen.height != bh) { rap.AppendLine("ry_" + durum + "_" + bw + "x" + bh + " pencere istenen boyda açılmadı, atlandı"); continue; }
                    foreach (bool yuklu in new[] { true, false })
                    {
                        string on = "ry_" + durum + "_" + bw + "x" + bh + (yuklu ? "_" : "_yok_");
                        ReklamHazirTest = yuklu; PlayerPrefs.DeleteKey(OdulluReklam.ANAHTAR); PlayerPrefs.DeleteKey(ReklamKatla.SV_ANAHTAR); PlayerPrefs.DeleteKey(ReklamKatla.SET_ANAHTAR);
                        if (hi != null) { Ayar.HedefYaz(hk, hi); g.eko.tuy = Mathf.Max(0, hf - 100); }
                        ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
                        ui.DukkanAc(); yield return Bekle(25); yield return RyCek(ui, on + "dukkan"); ui.Geri(); yield return Bekle(10);
                        if (hi != null) { ui.HedefeGit(hk, hi); yield return Bekle(30); yield return RyCek(ui, on + "dolap_hedef"); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10); }
                        ui.SeviyeAniTur(svH - 1, svH); yield return Bekle(25); yield return RyCek(ui, on + "seviye_ani"); ui.SeviyeAniKapat(); yield return Bekle(5);
                        // seviye anında izlenmedi: Seviye yolu'nda bekler (kayıt seviye anının tabanıyla kuruldu)
                        ui.SeviyeYoluAc(); yield return Bekle(30); yield return RyCek(ui, on + "seviye_yolu"); ui.Geri(); yield return Bekle(10);
                        ui.SekmeAc(Sekme.Profil); yield return Bekle(10); ui.ProfilKaydir("koleksiyon-kart"); yield return Bekle(14); yield return RyCek(ui, on + "koleksiyon");
                        ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
                        // Ayarlar'ın dibi: "Uygunsuz reklamı bildir" satırı (Apple 2.5.18; ayrı PR, deneme dalında birlikte)
                        if (yuklu) { ui.AyarlarAc(); yield return Bekle(20); RyDibe(ui); yield return Bekle(6); yield return RyCek(ui, on + "ayarlar_dip"); ui.Geri(); yield return Bekle(10); }
                    }
                }
            }
            // en uzun dil ve ×2 yazı, 390×845, ileri oyuncu, reklam yüklü
            Guvenli.ust = 0; Guvenli.alt = 0; yield return Boyut(390, 845); ReklamHazirTest = true;
            foreach (var hal in new[] { "ms", "x2" })
            {
                Ayar.dil = hal == "ms" ? "ms" : "en"; Ayar.yaziTest = hal == "x2" ? 2 : 0; string on = "ry_" + hal + "_";
                PlayerPrefs.DeleteKey(OdulluReklam.ANAHTAR); PlayerPrefs.DeleteKey(ReklamKatla.SV_ANAHTAR); PlayerPrefs.DeleteKey(ReklamKatla.SET_ANAHTAR); if (hi != null) { Ayar.HedefYaz(hk, hi); g.eko.tuy = Mathf.Max(0, hf - 100); }
                ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
                ui.DukkanAc(); yield return Bekle(25); yield return RyCek(ui, on + "dukkan"); ui.Geri(); yield return Bekle(10);
                if (hi != null) { ui.HedefeGit(hk, hi); yield return Bekle(30); yield return RyCek(ui, on + "dolap_hedef"); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10); }
                ui.SeviyeAniTur(26, 27); yield return Bekle(25); yield return RyCek(ui, on + "seviye_ani"); ui.SeviyeAniKapat(); yield return Bekle(5);
                ui.SeviyeYoluAc(); yield return Bekle(30); yield return RyCek(ui, on + "seviye_yolu"); ui.Geri(); yield return Bekle(10);
                ui.SekmeAc(Sekme.Profil); yield return Bekle(10); ui.ProfilKaydir("koleksiyon-kart"); yield return Bekle(14); yield return RyCek(ui, on + "koleksiyon");
                ui.SekmeAc(Sekme.Oyna); yield return Bekle(5); Ayar.yaziTest = 0;
            }
            Ayar.dil = "tr"; ui.Kirlet();
            // maç sonu kartı: beş boy, reklam yüklü taklidi, teklif kuralı gerçek (OdulluReklam.Uygun)
            Ayar.kariyerModu = false; Guvenli.test = true; ReklamHazirTest = true;
            foreach (var b in new[] { new Vector4(320, 568, 20, 0), new Vector4(390, 844, 47, 34), new Vector4(402, 874, 62, 34), new Vector4(440, 956, 62, 34), new Vector4(1024, 1366, 24, 20) })
            {
                int bw = (int)b.x, bh = (int)b.y; Guvenli.ust = b.z; Guvenli.alt = b.w; yield return Boyut(bw, bh); if (Screen.width != bw || Screen.height != bh) continue;
                // üç hâl: kazanılan maç tek teklif, küçük ödüllü kayıp (teselli), Tüy'ü yükseltmeye yeten oyuncu (yükselt + teklif kendi satırında)
                foreach (var hl in new[] { "kazandi", "kaybetti", "iki" })
                {
                    bool kaz = hl != "kaybetti"; g.eko.tuy = 300; Ayar.HedefYaz(null, null);
                    // "iki": hedef eşyaya 10 Tüy kala maç; maç ödülü hedefi hazır eder → "Hedefin hazır" düğmesi + teklif (kendi satırı)
                    if (hl == "iki" && hi != null) { Ayar.HedefYaz(hk, hi); g.eko.tuy = Mathf.Max(0, hf - 10); } PlayerPrefs.DeleteKey(OdulluReklam.ANAHTAR); root.StartMatch(false, false, false); botAcik = false;
                    { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 4) yield return null; }
                    var mt = root.match; mt.sc[0] = kaz ? 5 : 2; mt.sc[1] = kaz ? 2 : 5; mt.matchDone = true; mt.between = true; mt.betweenT = 1.4f; float tz = Time.realtimeSinceStartup;
                    while (root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - tz < 8) yield return null;
                    yield return Bekle(40); string ad = "ry_macsonu_" + hl + "_" + bw + "x" + bh; yield return Cek(ad); ryKare++;
                    rap.AppendLine(ad + " · ekran " + root.ekran + " · teklif uygun " + root.ReklamUygun(false) + " · yükselt " + root.yukseltHazir + " · hedef hazır " + root.hedefHazir + " · " + root.ReklamEtiket());
                    root.AnaMenu(); yield return Bekle(10);
                }
            }
            rap.AppendLine("reklam yerleri özet · " + ryKare + " kare · " + rySorun + " sorun" + (rySorun > 0 ? " ·" + rySorunlu : ""));
            ReklamHazirTest = false; Guvenli.test = false; g.eko.acik.Clear(); foreach (var a in acik0) g.eko.acik.Add(a); g.eko.tuy = tuy0; g.eko.xp = xp0; Ayar.wins = w0; Ayar.ilerleme = p0; Ayar.dil = d0;
            PlayerPrefs.SetString(OdulluReklam.ANAHTAR, rek0); PlayerPrefs.SetString(ReklamKatla.SV_ANAHTAR, sv0); PlayerPrefs.SetString(ReklamKatla.SET_ANAHTAR, set0); PlayerPrefs.SetString(Hedef.ANAHTAR, hd0);
            yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }

        // Kısa tur (2026-12-24, yasin "Uygula, girsin"): yalnız maç sonu kartı. `ekran/kisa-reklamsonuc-*` → `-bskip reklamsonuc`.
        // 13 boy × üç hâl (kazanılan maç, kayıp + antrenman önerisi, hedefi hazır eden maç: teklif kendi satırında, kayıpta resim yok);
        // 390×845 ve 402×874'te Malayca ve İngilizce ×2, 320×568'de Türkçe ×2. Rapor satırında kartın tanısı (TAŞIYOR varsa).
        IEnumerator ReklamSonucTuru()
        {
            var g = Ayar.gear; int tuy0 = g.eko.tuy, w0 = Ayar.wins; string d0 = Ayar.dil, hd0 = PlayerPrefs.GetString(Hedef.ANAHTAR, ""), rek0 = PlayerPrefs.GetString(OdulluReklam.ANAHTAR, "");
            int yw = Screen.width, yh = Screen.height; Ayar.wins = 10; Ayar.kariyerModu = false; ReklamHazirTest = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            string hk = null, hi = null; int hf = 0;
            foreach (var kt in new[] { Kozmetik.SAPKA, Kozmetik.SAC, Kozmetik.YUZ, Kozmetik.SIRT, Kozmetik.SEVINC }) { foreach (var o in Kozmetik.Liste(kt)) if (o.fiyat >= 120 && !Kozmetik.Sahip(g, kt, o.id)) { hk = kt; hi = o.id; hf = o.fiyat; break; } if (hi != null) break; }
            var boylar = new[] {
                new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
                new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
                new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
                new Vector4(1024, 1366, 24, 20) };
            var isler = new List<string[]>();
            foreach (var b in boylar) foreach (var hl in new[] { "kazandi", "kaybetti", "iki" }) isler.Add(new[] { b.x + "", b.y + "", b.z + "", b.w + "", hl, "tr", "0" });
            foreach (var hl in new[] { "kaybetti", "iki" }) { isler.Add(new[] { "390", "845", "0", "0", hl, "ms", "0" }); isler.Add(new[] { "402", "874", "62", "34", hl, "ms", "0" }); isler.Add(new[] { "390", "845", "0", "0", hl, "en", "2" }); isler.Add(new[] { "320", "568", "20", "0", hl, "tr", "2" }); }
            int tasan = 0, kare = 0, resimsiz = 0; var tasanlar = new System.Text.StringBuilder();
            foreach (var j in isler)
            {
                int bw = int.Parse(j[0]), bh = int.Parse(j[1]); Guvenli.ust = float.Parse(j[2]); Guvenli.alt = float.Parse(j[3]);
                if (Screen.width != bw || Screen.height != bh) { yield return Boyut(bw, bh); if (Screen.width != bw || Screen.height != bh) { rap.AppendLine("rs " + bw + "x" + bh + " pencere istenen boyda açılmadı"); continue; } }
                string hl = j[4]; Ayar.dil = j[5]; Ayar.yaziTest = j[6] == "2" ? 2 : 0; bool kaz = hl != "kaybetti";
                g.eko.tuy = 300; Ayar.HedefYaz(null, null); if (hl == "iki" && hi != null) { Ayar.HedefYaz(hk, hi); g.eko.tuy = Mathf.Max(0, hf - 10); }
                PlayerPrefs.DeleteKey(OdulluReklam.ANAHTAR); root.StartMatch(false, false, false); botAcik = false;
                { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 3) yield return null; }
                var mt = root.match; mt.sc[0] = kaz ? 5 : 2; mt.sc[1] = kaz ? 2 : 5; mt.matchDone = true; mt.between = true; mt.betweenT = 1.4f; float tz = Time.realtimeSinceStartup;
                while (root.ekran != Ekran.Bitti && Time.realtimeSinceStartup - tz < 8) yield return null;
                yield return Bekle(40); string ad = "rs_" + hl + "_" + bw + "x" + bh + (j[5] == "tr" ? "" : "_" + j[5]) + (j[6] == "2" ? "_x2" : ""); yield return Cek(ad); kare++;
                string tn = root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"; if (tn != null && tn.Contains("TAŞIYOR")) { tasan++; tasanlar.Append(" " + ad); }
                rap.AppendLine(ad + " · teklif uygun " + root.ReklamUygun(false) + " · hedef hazır " + root.hedefHazir + " · " + root.ReklamEtiket() + " · " + tn);
                root.AnaMenu(); yield return Bekle(8); Ayar.yaziTest = 0;
            }
            rap.AppendLine("reklam sonuç özet · " + kare + " kare · taşan " + tasan + (tasan > 0 ? " ·" + tasanlar : ""));
            ReklamHazirTest = false; Guvenli.test = false; g.eko.tuy = tuy0; Ayar.wins = w0; Ayar.dil = d0; PlayerPrefs.SetString(Hedef.ANAHTAR, hd0); PlayerPrefs.SetString(OdulluReklam.ANAHTAR, rek0);
            yield return Boyut(yw, yh); if (root.ui != null) root.ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
