// Ekran turu: menü hazır noktaları, yüzen sekme çubuğu, soketli Oyna ve bekleme anları (2026-12-20, öneri belgesi #3, #8, #10).
// `ekran/kisa-menu-*` dalı → `-bskip menu`. Aynı tur main'de de koşar (önce kareleri): yalnız herkese açık API kullanır.
//   · Örnek durum: bir set tamam ve ödülü bekliyor, görülmemiş bir sezon rozeti, dağıtılmamış gelişim puanı, Tüy'ü yeten
//     yükseltme, Dolap'ta yeni açılmış eşya. Günlük hediye CI'da hep ilk aşamada (kayıt boş).
//   · Üç iPhone boyu (375×667, 390×845, 430×932) × beş sekme TR; 390'da EN, JA, TH, DA ve EN ×2 yazı; 320×568'de TR ve JA.
//   · Bekleme: dereceli arama (üç kare, kartın karışması), hareketi azaltta tek kare, oda kuruluyor.
// Her karede YaziTara + Cakisma (Cek). Örnek durum kaydedilmez: ekonomi, ilerleme ve kayıtlar turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        // 2026-12-25 (r1086 70 dk iş sınırında kesildi): menü turu ikiye bölündü. kip "menu": tr ve ms on üç boy, ×2, 3× kare, sarı tuş,
        // eski kareler, Raket eli, bekleme anları, maç yazısı. kip "menudil" (ekran/kisa-menudil-*): öteki yedi dil on üç boyda denetim
        // ve Dolap deneme hâlleri. dilP bu ikinci parçadır.
        bool dilP;
        IEnumerator MenuNoktaTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("menu: menü yok"); yield break; }
            var g = Ayar.gear; var acik0 = new HashSet<string>(g.eko.acik); int tuy0 = g.eko.tuy, xp0 = g.eko.xp; var p0 = Ayar.ilerleme; string d0 = Ayar.dil;
            var gel0 = Ayar.gelisim != null ? (int[])Ayar.gelisim.Clone() : null;
            int rozGor0 = PlayerPrefs.GetInt("tuytop_rozet_gorulen", -1), dolGor0 = PlayerPrefs.GetInt("tuytop_dolap_gorulen_sv", -1);
            Ayar.antrenman = true;
            // örnek durum
            var p = new Ilerleme(); p.Ad = "Yasin"; for (int i = 0; i < 12; i++) p.MacSay(3); Ayar.ilerleme = p;
            foreach (var kat in Koleksiyon.SAYILAN) foreach (var o in Kozmetik.Liste(kat)) if (o.koleksiyon == "kort") g.eko.acik.Add(kat + ":" + o.id);
            Koleksiyon.RozetEkle(g, 0, 2);
            g.eko.xp = 2600; g.eko.tuy = 4000; if (Ayar.gelisim != null) for (int i = 0; i < Ayar.gelisim.Length; i++) Ayar.gelisim[i] = 0;
            PlayerPrefs.SetInt("tuytop_rozet_gorulen", 0); PlayerPrefs.SetInt("tuytop_dolap_gorulen_sv", 1);
            rap.AppendLine("menu örnek: sv " + g.Seviye() + ", gelişim boş " + Ayar.GelisimBos + ", set bekleyen " + Koleksiyon.Bekleyen(g) + ", rozet " + Koleksiyon.Rozetler(g).Count + ", yükseltme " + root.YukseltAlinir(g.Seviye()));
            ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20);

            int yw = Screen.width, yh = Screen.height;
            // 2026-12-23 (yasin: "tüm boyutlardaki telefonlarda düzgün gözükmeli her değişikliği o açıdan da değerlendirip çıkmalıyız"):
            // en küçük iPhone'dan Pro Max'e ve iPad'e kadar, her boy kendi güvenli alanıyla (üst/alt pt; Guvenli.test). Her karede
            // UiKok.TasmaDenetimi (taşma, kesik, sözcük bölünmesi, üst üste yazı, sekme çubuğu çakışması, dokunma alanı) rapora
            // yazılır; sonda "menü boyları özet". Eski üç boy (375x667, 390x845, 430x932) aynı adla kalır, karşılaştırma için.
            var boylar = new[] {
                new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
                new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
                new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
                new Vector4(1024, 1366, 24, 20) };
            var sekmeler = new[] { Sekme.Oyna, Sekme.Kariyer, Sekme.Soyunma, Sekme.Atolye, Sekme.Profil };
            // 2026-12-23 (yasin IMG_1972, iPhone 16 Pro, Sv 27, Şampiyon yolu): ilerlemiş oyuncunun sayfaları yeni oyuncununkinden uzun
            // (Şampiyon yolu kartı, 40 bin Tüy, dolu Profil). Her boy iki oyuncu hâliyle ve iki dilde: Türkçe ve en uzun dil Malayca
            // (dil dosyalarında toplam yazı en uzun). Kare adı: yeni oyuncu + tr eski adla (karşılaştırma), öteki hâller _ileri / _ms eki.
            int mbKare = 0, mbSorun = 0, mbBoy = 0; var mbSorunlu = new System.Text.StringBuilder(); var ozet = new System.Text.StringBuilder();
            var pYeni = p; var pIleri = IleriOyuncu();
            if (!dilP) foreach (var durum in new[] { "", "_ileri" })
            {
                if (durum == "") { Ayar.ilerleme = pYeni; g.eko.xp = 2600; g.eko.tuy = 4000; }
                else { Ayar.ilerleme = pIleri; g.eko.xp = 300; for (int L = 1; L < 27; L++) g.eko.xp += Gear.SvEsik(L); g.eko.tuy = 40071; }
                rap.AppendLine("menu oyuncu" + (durum == "" ? " yeni" : " ileri") + ": sv " + g.Seviye() + ", " + Ayar.YolAd + " " + Ayar.ilerleme.Usta + ", Tüy " + g.eko.tuy);
                foreach (var dl in new[] { "tr", "ms" })
                {
                    Ayar.dil = dl; ui.Kirlet(); string ek = durum + (dl == "tr" ? "" : "_" + dl); bool ana = ek == "";
                    int hKare = 0, hSorun = 0; var hSorunlu = new System.Text.StringBuilder();
                    foreach (var b in boylar)
                    {
                        int bw = (int)b.x, bh = (int)b.y; Guvenli.test = true; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.sol = 0; Guvenli.sag = 0;
                        yield return Boyut(bw, bh); string bk = bw + "x" + bh;
                        if (Screen.width != bw || Screen.height != bh) { rap.AppendLine("menü boyu " + bk + ": pencere istenen boyda açılmadı, atlandı"); continue; }
                        if (ana) mbBoy++; int bs = 0;
                        rap.AppendLine("sekme çubuğu " + bk + ek + " · boy " + UiKok.CubukBoy.ToString("F1") + " · alt iç pay " + UiKok.CubukAltIc(b.w).ToString("F0"));
                        foreach (var s in sekmeler)
                        {
                            string ad = "mn_" + s.ToString().ToLowerInvariant() + "_" + bk + ek; yield return SekmeKare(ad, ui, s);
                            int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n)); bs += n; hKare++;
                        }
                        if (ana)
                        {
                            // 2026-12-23 Dolap > Yüz (1024'te "Aksesuar yok" kartı uyarısı, yüz ürünleri turu): kategori her boyda denetlenir
                            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(10); ui.KategoriGec(UiKok.KAR_TEN); yield return Bekle(20); yield return Cek("mn_dolap_yuz_" + bk);
                            { int n; rap.AppendLine(ui.TasmaDenetimi("mn_dolap_yuz_" + bk, out n)); bs += n; hKare++; }
                            ui.KategoriGec(UiKok.KAR_TIP); yield return Bekle(5);
                            ui.SekmeAc(Sekme.Profil); yield return Bekle(10); ui.ProfilKaydir("koleksiyon-kart"); yield return Bekle(12); yield return Cek("mn_profil_kol_" + bk);
                            { int n; rap.AppendLine(ui.TasmaDenetimi("mn_profil_kol_" + bk, out n)); bs += n; hKare++; }
                        }
                        if (bs > 0) hSorunlu.Append(" " + bk + ":" + bs); hSorun += bs;
                        ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
                    }
                    if (ana) { mbKare += hKare; mbSorun += hSorun; mbSorunlu.Append(hSorunlu); }
                    else ozet.AppendLine("menü boyları özet" + ek + " · " + hKare + " kare · " + hSorun + " sorun" + (hSorun > 0 ? " ·" + hSorunlu : ""));
                }
            }
            Ayar.ilerleme = pYeni; g.eko.xp = 2600; g.eko.tuy = 4000; Ayar.dil = "tr"; ui.Kirlet();
            // 2026-12-23 (r909 oh_402x874_x2): ×2 yazıda üst şeritte "Sv 27" ile Tüy sayısı üst üste biniyordu. İlerlemiş oyuncu, 16 Pro ve
            // en küçük telefon, beş sayfa, denetimli.
            if (!dilP) {
                Ayar.ilerleme = pIleri; g.eko.xp = 300; for (int L = 1; L < 27; L++) g.eko.xp += Gear.SvEsik(L); g.eko.tuy = 40071; Ayar.yaziTest = 2; ui.Kirlet();
                int xs = 0;
                int x2k = 0; var x2s = new System.Text.StringBuilder();
                foreach (var b2 in boylar)   // 2026-12-24: on üç boy (önce 402 ve 320)
                {
                    int xs0 = xs;
                    Guvenli.test = true; Guvenli.ust = b2.z; Guvenli.alt = b2.w; Guvenli.sol = 0; Guvenli.sag = 0; yield return Boyut((int)b2.x, (int)b2.y);
                    foreach (var s2 in sekmeler) { string ad = "mn_" + s2.ToString().ToLowerInvariant() + "_" + (int)b2.x + "x" + (int)b2.y + "_x2_ileri"; yield return SekmeKare(ad, ui, s2); int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n)); xs += n; }
                    x2k += 5; if (xs > xs0) x2s.Append(" " + (int)b2.x + "x" + (int)b2.y + ":" + (xs - xs0));
                }
                ozet.AppendLine("menü boyları özet_x2_ileri · " + x2k + " kare · " + xs + " sorun" + (xs > 0 ? " ·" + x2s : ""));
                Ayar.yaziTest = 0; Ayar.ilerleme = pYeni; g.eko.xp = 2600; g.eko.tuy = 4000; ui.Kirlet();
            }
            // 2026-12-24 dokuz dil: tr ve ms yukarıda karelerle; öteki yedi dil ilerlemiş oyuncuyla on üç boyda, beş sayfa, yalnız denetim
            // (kare çekilmez, tur kısa kalsın). Özet "menü dilleri özet".
            if (dilP) {
                Ayar.ilerleme = pIleri; g.eko.xp = 300; for (int L = 1; L < 27; L++) g.eko.xp += Gear.SvEsik(L); g.eko.tuy = 40071;
                var dlOzet = new System.Text.StringBuilder(); int dlToplam = 0, dlSayfa = 0;
                foreach (var dl in new[] { "en", "da", "id", "ja", "ko", "th", "zh" })
                {
                    Ayar.dil = dl; ui.Kirlet(); int dlS = 0; var dlB = new System.Text.StringBuilder();
                    foreach (var b in boylar)
                    {
                        int bw = (int)b.x, bh = (int)b.y; Guvenli.test = true; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.sol = 0; Guvenli.sag = 0;
                        yield return Boyut(bw, bh); if (Screen.width != bw || Screen.height != bh) continue; int bs = 0;
                        foreach (var s4 in sekmeler)
                        {
                            if (s4 != Sekme.Oyna) ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(s4); yield return Bekle(24);
                            { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < .45f) yield return null; }
                            string ad = "dl_" + s4.ToString().ToLowerInvariant() + "_" + bw + "x" + bh + "_" + dl; int n; string r4 = ui.TasmaDenetimi(ad, out n); dlSayfa++;
                            if (n > 0) { rap.AppendLine(r4); if (bw == 320 || bw == 440 || bw == 1024) yield return Cek(ad); }   // sorunlu karenin resmi
                            bs += n;
                        }
                        if (bs > 0) dlB.Append(" " + bw + "x" + bh + ":" + bs); dlS += bs;
                    }
                    dlToplam += dlS; dlOzet.AppendLine("menü dilleri özet_" + dl + " · " + (boylar.Length * 5) + " sayfa · " + dlS + " sorun" + (dlS > 0 ? " ·" + dlB : ""));
                }
                ozet.Append(dlOzet.ToString()); ozet.AppendLine("menü dilleri özet · 7 dil · " + dlSayfa + " sayfa · " + dlToplam + " sorun");
                // Dolap deneme hâli (Deneme etiketi + satın alma şeridi; r1072 320'de çekmece sıfırlanıyordu): dört hâl. açık = sahip olunan,
                // yeten = alınabilir ve Tüy yeter, yetmeyen = Tüy yetmez, kilitli = seviyesi yetmeyen (yeni oyuncu). Kareler: tr on üç boy dört
                // hâl, dokuz dil 320 ve 440 yetmeyen hâl, ×2 on üç boy yeten hâl; denetim ayrıca dokuz dil on üç boy yetmeyen hâlde.
                string kilitliId = null; foreach (var o in Kozmetik.Liste(Kozmetik.SAPKA)) if (o.sv > 7 && o.fiyat > 0) { kilitliId = o.id; break; }
                int denS = 0; var denB = new System.Text.StringBuilder();
                foreach (var b5 in boylar)
                {
                    Guvenli.test = true; Guvenli.ust = b5.z; Guvenli.alt = b5.w; Guvenli.sol = 0; Guvenli.sag = 0; yield return Boyut((int)b5.x, (int)b5.y);
                    string bk5 = (int)b5.x + "x" + (int)b5.y; bool kareBoy = b5.x == 320 || b5.x == 440;
                    foreach (var dl in new[] { "tr", "en", "da", "id", "ja", "ko", "ms", "th", "zh" })
                    {
                        foreach (var hal in dl == "tr" ? new[] { "acik", "yeten", "yetmeyen", "kilitli" } : new[] { "yetmeyen" })
                        {
                            DenemeHalKur(g, hal, pIleri, pYeni); Ayar.dil = dl; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(10);
                            ui.KarakterAc(UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, hal == "kilitli" && kilitliId != null ? kilitliId : "buyucu"); yield return Bekle(24);
                            string ad = "mn_dolap_deneme_" + hal + "_" + bk5 + "_" + dl; if (dl == "tr" || kareBoy) yield return Cek(ad);
                            int n; string r5 = ui.TasmaDenetimi(ad, out n); rap.AppendLine(r5); if (n > 0) denB.Append(" " + bk5 + "_" + dl + "_" + hal + ":" + n); denS += n;
                            var vt = root.vitrin; if (vt != null) { vt.deneTip = vt.deneSac = vt.deneAyk = vt.deneSapka = vt.deneYuz = vt.deneSevinc = vt.deneMacSonu = vt.deneSirt = null; }
                            ui.KategoriGec(UiKok.KAR_TIP); yield return Bekle(4);
                        }
                    }
                    // ×2 yazı, yeten hâl
                    DenemeHalKur(g, "yeten", pIleri, pYeni); Ayar.dil = "tr"; Ayar.yaziTest = 2; ui.Kirlet(); ui.SekmeAc(Sekme.Soyunma); yield return Bekle(10);
                    ui.KarakterAc(UiKok.KAR_SAPKA); ui.KarakterDene(Kozmetik.SAPKA, "buyucu"); yield return Bekle(24);
                    { string ad = "mn_dolap_deneme_x2_" + bk5; yield return Cek(ad); int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n)); if (n > 0) denB.Append(" " + bk5 + "_x2:" + n); denS += n; }
                    { var vt = root.vitrin; if (vt != null) { vt.deneTip = vt.deneSac = vt.deneAyk = vt.deneSapka = vt.deneYuz = vt.deneSevinc = vt.deneMacSonu = vt.deneSirt = null; } }
                    Ayar.yaziTest = 0; ui.KategoriGec(UiKok.KAR_TIP); ui.Kirlet(); yield return Bekle(4);
                }
                g.eko.acik.Remove(Kozmetik.SAPKA + ":buyucu");
                ozet.AppendLine("dolap deneme özet · 13 boy · 4 hâl tr + 8 dil + ×2 · " + denS + " sorun" + (denS > 0 ? " ·" + denB : ""));
                Ayar.dil = "tr"; Ayar.ilerleme = pYeni; g.eko.xp = 2600; g.eko.tuy = 4000; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
            }
            // 2026-12-23 3× kare: iPhone 16 Pro'nun gerçek pikseli (1206 × 2622, güvenli alan 62/34 pt = 186/102 piksel). Turun öteki
            // kareleri 1 piksel/pt; ince kenarlar (tuş ışığı, çubuk dokusu) telefondaki gibi yalnız bu karede görünür. Denetim yok.
            if (!dilP) {
            Guvenli.test = true; Guvenli.ust = 186; Guvenli.alt = 102; Guvenli.sol = 0; Guvenli.sag = 0; yield return Boyut(1206, 2622);
            if (Screen.width == 1206 && Screen.height == 2622) foreach (var s3 in new[] { Sekme.Oyna, Sekme.Kariyer }) yield return SekmeKare("mn_" + s3.ToString().ToLowerInvariant() + "_402x874_3x", ui, s3);
            if (Screen.width == 1206 && Screen.height == 2622)
            {   // telefondaki kareyle (IMG_1972) aynı hâl: ilerlemiş oyuncu, 3×
                Ayar.ilerleme = pIleri; g.eko.xp = 300; for (int L = 1; L < 27; L++) g.eko.xp += Gear.SvEsik(L); g.eko.tuy = 40071; ui.Kirlet();
                foreach (var s3 in sekmeler) yield return SekmeKare("mn_" + s3.ToString().ToLowerInvariant() + "_402x874_3x_ileri", ui, s3);
                Ayar.ilerleme = pYeni; g.eko.xp = 2600; g.eko.tuy = 4000; ui.Kirlet();
            }
            else rap.AppendLine("3× kare: pencere 1206x2622 açılmadı");
            // 2026-12-23 sarı tuş denetimi (müzik turu r813): Ayarlar açıkken dil değişince menü yeniden kurulur; Ayarlar'da sarı tuş olmamalı,
            // Kariyer'e geçince tek sarı tuş (Kariyer). Sonra dil geri, Oyna.
            Guvenli.test = true; Guvenli.ust = 62; Guvenli.alt = 34; yield return Boyut(402, 874);
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(10); ui.AyarlarAc(); yield return Bekle(10); Ayar.dil = "en"; yield return Bekle(20);
            yield return Cek("mn_saritus_ayar_en"); rap.AppendLine("sarı tuş · Ayarlar, dil en: " + ui.SariTusSay + " (beklenen 0)");
            ui.SekmeAc(Sekme.Kariyer); yield return Bekle(15); yield return Cek("mn_saritus_kariyer_en"); rap.AppendLine("sarı tuş · Kariyer'e geçince: " + ui.SariTusSay + " (beklenen 1)");
            Ayar.yaziTest = 2; yield return Bekle(20); rap.AppendLine("sarı tuş · yazı ×2 yeniden kurulunca: " + ui.SariTusSay + " (beklenen 1)"); Ayar.yaziTest = 0; yield return Bekle(15);
            Ayar.dil = "tr"; ui.SekmeAc(Sekme.Oyna); yield return Bekle(15); rap.AppendLine("sarı tuş · tr, Oyna: " + ui.SariTusSay + " (beklenen 1)");
            Guvenli.test = false;
            rap.AppendLine("menü boyları özet · " + mbBoy + " boy · " + mbKare + " kare · " + mbSorun + " sorun" + (mbSorun > 0 ? " ·" + mbSorunlu : ""));
            rap.Append(ozet.ToString());
            yield return Boyut(390, 845);
            foreach (var dl in new[] { "en", "ja", "th", "da" })
            {
                Ayar.dil = dl; ui.Kirlet();
                yield return SekmeKare("mn_oyna_" + dl, ui, Sekme.Oyna); yield return SekmeKare("mn_atolye_" + dl, ui, Sekme.Atolye); yield return SekmeKare("mn_soyunma_" + dl, ui, Sekme.Soyunma);
            }
            Ayar.dil = "en"; Ayar.yaziTest = 2; ui.Kirlet(); yield return SekmeKare("mn_oyna_x2_en", ui, Sekme.Oyna); yield return SekmeKare("mn_profil_x2_en", ui, Sekme.Profil); Ayar.yaziTest = 0;
            yield return Boyut(320, 568);
            Ayar.dil = "tr"; ui.Kirlet(); yield return SekmeKare("mn_oyna_320", ui, Sekme.Oyna); yield return SekmeKare("mn_atolye_320", ui, Sekme.Atolye);
            Ayar.dil = "ja"; ui.Kirlet(); yield return SekmeKare("mn_atolye_320_ja", ui, Sekme.Atolye);
            // 2026-12-24 Raket eli (#392): Dolap'ın ilk sayfasındaki "Raket eli" satırı ve açıklaması dokuz dilde en küçük iPhone'da.
            int elSorun = 0;
            foreach (var dl in new[] { "tr", "en", "da", "id", "ja", "ko", "ms", "th", "zh" }) { Ayar.dil = dl; ui.Kirlet(); yield return SekmeKare("mn_soyunma_320_el_" + dl, ui, Sekme.Soyunma); int n; rap.AppendLine(ui.TasmaDenetimi("mn_soyunma_320_el_" + dl, out n)); elSorun += n; }
            rap.AppendLine("raket eli 320 özet · 9 dil · " + elSorun + " sorun");
            yield return Boyut(390, 845);

            // bekleme anları
            Ayar.dil = "tr"; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
            UgsEsles.hal = UgsEsles.Hal.Araniyor; UgsEsles.saniye = 7; UgsEsles.surum++;
            ui.OnlineSekmeAc(0); ui.ArkadasAc(); yield return Bekle(30);
            for (int i = 0; i < 3; i++) { yield return Cek("mn_eslesme_" + i); float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < .23f) yield return null; }
            { bool r0 = Ayar.reduce; Ayar.reduce = true; ui.Kirlet(); ui.OnlineSekmeAc(0); yield return Bekle(20); yield return Cek("mn_eslesme_azalt"); Ayar.reduce = r0; }
            Ayar.dil = "en"; ui.Kirlet(); ui.OnlineSekmeAc(0); yield return Bekle(20); yield return Cek("mn_eslesme_en");
            Ayar.dil = "tr"; UgsEsles.hal = UgsEsles.Hal.Yok; UgsEsles.surum++;
            UgsAg.hal = UgsAg.Hal.Kuruyor; UgsAg.surum++; ui.OnlineSekmeAc(1); yield return Bekle(20); yield return Cek("mn_oda_kuruluyor");
            UgsAg.hal = UgsAg.Hal.Yok; UgsAg.surum++;
            ui.Geri(); yield return Bekle(10);

            // Maç içi yazı çevirisi (2026-12-24, İngilizce oyunda "New ralli rekoru: 17"): Core'dan gelen bitmiş cümleler (Match.Say)
            // L.Cumle ile her dilde; çıktı girdiyle aynıysa ya da Türkçe parça kaldıysa satır "TÜRKÇE KALDI" der.
            string[] mcOrnek = { "Yeni ralli rekoru: 17", "Ralli 12", "Duvar uzanışı!", "Tamam: Smaç", "Doğru: Drop", "Yeni vuruş: Drop", "Görev bitti: 4/6", "Dünya sıralaman: 17" };
            int mcKalan = 0;
            foreach (var dl in new[] { "en", "da", "id", "ja", "ko", "ms", "th", "zh" })
            {
                Ayar.dil = dl;
                foreach (var t in mcOrnek)
                {
                    string c = L.Cumle(t); bool kaldi = c == t || c.Contains("rekoru") || c.Contains("uzanış") || c.Contains("Tamam") || c.Contains("Doğru") || c.Contains("sıralaman");
                    if (kaldi) mcKalan++; rap.AppendLine("maç yazısı " + dl + " · " + t + " → " + c + (kaldi ? " · TÜRKÇE KALDI" : ""));
                }
            }
            rap.AppendLine("maç yazısı özet · " + mcKalan + " Türkçe kalan");
            Ayar.dil = "tr";
            }
            if (dilP) { Guvenli.test = false; rap.Append(ozet.ToString()); }

            // geri yükle
            g.eko.acik.Clear(); foreach (var x in acik0) g.eko.acik.Add(x); g.eko.tuy = tuy0; g.eko.xp = xp0; Ayar.ilerleme = p0; Ayar.dil = d0;
            if (gel0 != null && Ayar.gelisim != null) for (int i = 0; i < gel0.Length && i < Ayar.gelisim.Length; i++) Ayar.gelisim[i] = gel0[i];
            if (rozGor0 < 0) PlayerPrefs.DeleteKey("tuytop_rozet_gorulen"); else PlayerPrefs.SetInt("tuytop_rozet_gorulen", rozGor0);
            if (dolGor0 < 0) PlayerPrefs.DeleteKey("tuytop_dolap_gorulen_sv"); else PlayerPrefs.SetInt("tuytop_dolap_gorulen_sv", dolGor0);
            yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        // İlerlemiş oyuncu (yasin'in telefonundaki hâl, IMG_1972): bütün turlar bitmiş, Şampiyon yolunda 159 basamak, 60 maç.
        static Ilerleme IleriOyuncu()
        {
            var pi = new Ilerleme(); pi.Ad = "Yasin"; for (int i = 0; i < 60; i++) pi.MacSay(3);
            for (int t = 0; t < KariyerVeri.Turlar.Length && t < pi.tur.Length; t++) if (KariyerVeri.Turlar[t].Var) for (int b = 0; b < KariyerVeri.BASAMAK; b++) pi.tur[t][b] = Ilerleme.KAZAN | Ilerleme.GOREV | Ilerleme.FARK;
            for (int i = 0; i < 159; i++) pi.UstaIlerle(); return pi;
        }
        // Dolap deneme turu: oyuncu ve Tüy'ü hâle göre kurar (sahiplik geçici, turun sonunda geri alınır).
        void DenemeHalKur(Gear g, string hal, Ilerleme pIleri, Ilerleme pYeni)
        {
            string anah = Kozmetik.SAPKA + ":buyucu"; g.eko.acik.Remove(anah);
            if (hal == "kilitli") { Ayar.ilerleme = pYeni; g.eko.xp = 2600; g.eko.tuy = 4000; return; }
            Ayar.ilerleme = pIleri; g.eko.xp = 300; for (int L = 1; L < 27; L++) g.eko.xp += Gear.SvEsik(L);
            g.eko.tuy = hal == "yetmeyen" ? 100 : 40071; if (hal == "acik") g.eko.acik.Add(anah);
        }
        IEnumerator SekmeKare(string ad, UiKok ui, Sekme s)
        {
            Random.InitState(4242); if (s != Sekme.Oyna) ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(s); yield return Bekle(24);   // sekme genişliği geçişi (,24 sn) otursun
            { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < .45f) yield return null; }
            yield return Cek(ad); rap.AppendLine(ad + " · gösterge " + ui.GostergeTani);
        }
    }
}
