// Öğretici turu (2026-12-26, yasin: "How yo play kısmının da grafik ve öğreticiliği üst düzeye çıkmalı ... antrenman ve ilk oynanış").
//   ekran/kisa-ogretici-video-* : 390×845 iki kat piksel: Nasıl oynanır sayfası, ilk oynanış (bir yanlış vuruşla), menüden bir ders; 30 kare/sn.
//   ekran/kisa-ogretici-boy1-*, boy2 : on üç boy ikiye bölünür; sayfa (üst, liste, dip), Antrenman, dersin dört anı, maç içi koç; 320 ve 402'de ×2 yazı.
//   ekran/kisa-ogretici-dil-*   : dokuz dil, 320×568 ve 402×874.
//   ekran/kisa-ogretici-hep-*   : 35 vuruşun her biri sayfada, parmak topun üstündeyken; sonra solak oyuncuyla altısı.
//   ekran/kisa-ogretici-gorev1-*, gorev2 : antrenman görevinin kartı ve duraklat (ders, görev), on üç boy ikiye bölünür; 320 ve 402'de ×2 yazı ve solak.
//   ekran/kisa-ogretici-gorevdil-* : aynısı dokuz dilde, 320×568 ve 402×874.
//   ekran/kisa-ogretici-dugme-* : gösterim donukken düğmeler: görevde Bitir, derste duraklat, Göster, Geç ve Bitir (402×874; birkaç kare).
// Menü karelerinde TasmaDenetimi satırı rapora yazılır; sonda "ogretici özet · N kare · M sorun".
using System.Collections;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        int ogKare, ogSorun, ogNo;
        IEnumerator OgreticiTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("ogretici: menü yok"); yield break; }
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            Ayar.model = "oyuncak"; Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Ayar.saha = "salon"; Ayar.kariyerModu = false; root.ModelDegisti(); root.SahaDegisti(); PlayerPrefs.SetString("tuytop_ogrenilen", "kisa,clear,smac,drop"); GameRoot.OgrenilenYenile();
            Guvenli.sol = Guvenli.sag = 0; SabitDt = HudDt = Time.captureDeltaTime = 1f / 30;
            if (kip == "ogretici-video") yield return OgVideo(ui);
            else if (kip == "ogretici-hep") yield return OgHep(ui);
            else if (kip == "ogretici-dugme") yield return OgDugme();
            else if (kip == "ogretici-gorevdil") { foreach (int i in new[] { 0, 5 }) { yield return OgBoy(i); foreach (var d in L.DILLER) { Ayar.dil = d; ui.Kirlet(); yield return Bekle(4); yield return OgGorev("ogd_" + RB_AD[i] + "_" + d + "_", false); } } Ayar.dil = "tr"; }
            else if (kip == "ogretici-gorev1" || kip == "ogretici-gorev2") for (int i = 0; i < RB_AD.Length; i++)
                {
                    if (i % 2 == (kip == "ogretici-gorev2" ? 0 : 1)) continue; string on = "og_" + RB_AD[i] + "_"; yield return OgBoy(i); yield return OgGorev(on, true); if (i != 0 && i != 5) continue;
                    Ayar.yaziTest = 2; Ayar.yazi = "buyuk"; ui.Kirlet(); yield return Bekle(4); yield return OgGorev(on + "x2_", true); Ayar.yaziTest = 0; Ayar.yazi = "normal"; ui.Kirlet();
                    Ayar.solak = true; root.GorunumDegisti(); yield return OgGorev(on + "solak_", false); Ayar.solak = false; root.GorunumDegisti();
                }
            else if (kip == "ogretici-dil") { foreach (int i in new[] { 0, 5 }) { yield return OgBoy(i); foreach (var d in L.DILLER) { Ayar.dil = d; ui.Kirlet(); yield return Bekle(4); yield return OgSet(ui, "od_" + RB_AD[i] + "_" + d + "_", false, false); } } Ayar.dil = "tr"; }
            else for (int i = 0; i < RB_AD.Length; i++)
                {
                    if (i % 2 == (kip == "ogretici-boy2" ? 0 : 1)) continue; bool ana = i == 0 || i == 5; yield return OgBoy(i); string on = "ob_" + RB_AD[i] + "_"; yield return OgSet(ui, on, true, false);
                    if (ana) { Ayar.yaziTest = 2; Ayar.yazi = "buyuk"; ui.Kirlet(); yield return Bekle(4); yield return OgSet(ui, on + "x2_", false, false); Ayar.yaziTest = 0; Ayar.yazi = "normal"; ui.Kirlet(); }
                    if (i == 0 || i == 1) { Ayar.solak = true; root.GorunumDegisti(); yield return OgSet(ui, on + "solak_", false, true); Ayar.solak = false; root.GorunumDegisti(); }
                }
            rap.AppendLine("ogretici özet · " + ogKare + " kare · " + ogSorun + " sorun"); SabitDt = HudDt = 0; Time.captureDeltaTime = 0; Guvenli.test = false;
        }
        IEnumerator OgBoy(int i)
        {
            var wh = RB_AD[i].Split('x'); Guvenli.test = true; Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(int.Parse(wh[0]), int.Parse(wh[1]));
        }
        IEnumerator OgSayfa(UiKok ui, string ad) { yield return Cek(ad); ogKare++; int n; string s = ui.TasmaDenetimi(ad, out n); if (n > 0) ogSorun += n; rap.AppendLine(s); }
        // Sahnedeki parmak yolun ortasına gelene dek; aradaki karelerde sahne kamerası çizmez.
        IEnumerator OgParmak()
        {
            float t0 = Time.realtimeSinceStartup; yield return Bekle(3);
            while (Time.realtimeSinceStartup - t0 < 90) { var S = root.Sahne; if (S != null) { var G = S.M.gosteri; bool an = G.Acik && !(S.M.DersV.split && G.jest != "dokun") && (G.T - G.once) * 1000 > G.iz.bekle + (G.iz.Sure - G.iz.bekle) * .55f && !G.vurdu; S.kam.enabled = an; if (an) break; } yield return null; }
            if (root.Sahne != null) root.Sahne.kam.enabled = true; yield return null;
        }
        IEnumerator OgSet(UiKok ui, string on, bool koc, bool kisa)
        {
            root.AnaMenu(); ui.RehberAc("capraz_smac", null); yield return OgParmak(); yield return OgSayfa(ui, on + "nasil");
            if (!kisa)
            {
                ui.SayfaKaydirTur(.35f); yield return Bekle(4); yield return OgSayfa(ui, on + "nasil_liste"); ui.SayfaSonaKaydir(); yield return Bekle(4); yield return OgSayfa(ui, on + "nasil_son"); ui.Geri(); yield return Bekle(3);
                ui.RehberAc("smac", "arka"); yield return Bekle(6); yield return OgSayfa(ui, on + "nasil_bitti"); ui.Geri(); yield return Bekle(3);
                ui.AntrenmanAc(); yield return Bekle(8); yield return OgSayfa(ui, on + "antrenman"); ui.Geri(); yield return Bekle(3);
            }
            root.DersBaslat(new[] { "smac", "drop", "clear" }, "arka"); root.geriT = 0; var M = root.match; float t0 = Time.realtimeSinceStartup;
            while (!(M.gosteri.Acik && (M.gosteri.T - M.gosteri.once) * 1000 > M.gosteri.iz.Sure * .5f) && Time.realtimeSinceStartup - t0 < 60) { HzKor(); yield return null; } yield return Cek(on + "ders_izle"); ogKare++;
            M.DersDokun(); while (!(M.ogr.asama == 1 && M.ogr.dur) && Time.realtimeSinceStartup - t0 < 90) { HzKor(); yield return null; } yield return Bekle(15); yield return Cek(on + "ders_dene"); ogKare++;
            M.SwipeShot(Rehber.Girdi(Rehber.Yol("yavas", M.hizK, M.me.el < 0), 40, 0)); yield return null; M.dersParmak = Rehber.Yol("yavas", 1, M.me.el < 0); yield return Bekle(5); yield return Cek(on + "ders_yanlis"); ogKare++;
            bool bas = false; while (!(M.dersTuttu && M.ogr.asama > 0) && Time.realtimeSinceStartup - t0 < 160) { HzKor(); if (M.ogr.dur && M.ogr.asama == 1) { M.SwipeShot(Rehber.Girdi(Rehber.Yol("hizli", M.hizK, M.me.el < 0), 40, 0)); bas = true; } yield return null; }
            yield return Bekle(4); yield return Cek(on + "ders_dogru"); ogKare++; if (!bas) { rap.AppendLine(on + "ders: doğru vuruş yapılamadı SORUN"); ogSorun++; }
            if (koc)
            {
                root.AnaMenu(); yield return Bekle(3); root.StartMatch(false, false, false); root.geriT = 0; root.GirisAtla(); botAcik = true; yield return AiVurus(12); for (int i = 0; i < 400 && (root.match.s == null || root.match.s.serve); i++) yield return null; root.Koc = Rehber.Bul("capraz_drop"); root.KocT = 3; yield return Bekle(3); yield return Cek(on + "koc"); ogKare++; botAcik = false; root.Koc = null;
            }
            root.AnaMenu(); yield return Bekle(3);
        }
        IEnumerator OgHep(UiKok ui)
        {
            yield return OgBoy(5); foreach (var v in Rehber.LISTE) { root.ui.RehberAc(v.id, null); yield return OgParmak(); yield return OgSayfa(ui, "oh_" + v.grup + "_" + v.id); if (v.id == "h_arkadan" || v.id == "rth" || v.id == "bh_smac") for (int f = 0; f < 10; f++) { yield return Bekle(2); yield return Cek("oh_ag_" + v.id + "_" + f); } }
            Ayar.solak = true; root.GorunumDegisti(); root.AnaMenu(); foreach (var id in new[] { "slice", "capraz_drop", "smac", "bh_clear", "h_cevirme", "h_arkadan" }) { ui.RehberAc(id, null); root.SahneKapat(); yield return OgParmak(); yield return OgSayfa(ui, "oh_solak_" + id); } Ayar.solak = false; root.GorunumDegisti();
        }
        IEnumerator OgCek(string ad) { yield return Cek(ad); ogKare++; }
        // Görev kartının hâlleri: gösterim donuk, "?" açık, yanlış vuruşun okuması, sonuç kartı, duraklat; ders duraklatılmış; istenirse kapalı kart, Sonsuz ve Serbest.
        IEnumerator OgGorev(string on, bool hepsi)
        {
            root.AnaMenu(); yield return Bekle(3); root.DrilBaslat("capraz_file"); root.geriT = 0; var M = root.match; var hud = root.HudKatman; hud.OgrKartTur(false, false); yield return OgBekle(600, () => M.ogr.dur); yield return Bekle(12); if (!M.ogr.dur) { rap.AppendLine(on + "gorev: gösterim gelmedi SORUN"); ogSorun++; }
            yield return OgCek(on + "donuk"); hud.OgrKartTur(true, false); yield return Bekle(3); yield return OgCek(on + "acik"); hud.OgrKartTur(false, false);
            int no = M.drOlcumNo; M.SwipeShot(Rehber.Girdi(Rehber.Yol("hizli", M.hizK, M.me.el < 0), 40, 0)); yield return Bekle(8); yield return OgCek(on + "vurus"); yield return OgBekle(300, () => M.drOlcumNo != no); yield return Bekle(12); yield return OgCek(on + "sonuc");
            root.Duraklat(); yield return Bekle(12); yield return OgCek(on + "durak"); root.Devam(); root.AnaMenu(); yield return Bekle(3);
            root.DersBaslat(new[] { "capraz_smac", "drop", "clear" }, "arka"); root.geriT = 0; yield return Bekle(20); root.Duraklat(); yield return Bekle(12); yield return OgCek(on + "ders_durak"); root.Devam(); root.AnaMenu(); yield return Bekle(3);
            if (!hepsi) yield break;
            root.DrilBaslat("capraz_file"); root.geriT = 0; hud.OgrKartTur(false, true); yield return Bekle(25); yield return OgCek(on + "kapali"); hud.OgrKartTur(false, false); root.AnaMenu(); yield return Bekle(3);
            root.DrilBaslat(Sonsuz.ID); root.geriT = 0; yield return Bekle(40); yield return OgCek(on + "sonsuz"); root.AnaMenu(); yield return Bekle(3); root.DrilBaslat(Sonsuz.SERBEST_ID); root.geriT = 0; yield return Bekle(40); yield return OgCek(on + "serbest"); root.AnaMenu(); yield return Bekle(3);
        }
        void OgBak(string ad, bool iyi) { rap.AppendLine("düğme " + ad + (iyi ? " · çalıştı" : " · çalışmadı SORUN")); if (!iyi) ogSorun++; }
        IEnumerator OgBekle(int kare, System.Func<bool> oldu) { for (int i = 0; i < kare && !oldu(); i++) yield return null; }
        // Düğmelerin çağırdığı yolun kendisi (Hud: root.OgrGec, M.DersGec, M.DersIzle, root.Duraklat); süreler oyun karesiyle (30 kare/sn).
        IEnumerator OgDugme()
        {
            yield return OgBoy(5); foreach (var id in new[] { "drop", "duz_smac", "file_dibi" })
            {
                root.DrilBaslat(id); root.geriT = 0; var G = root.match; yield return OgBekle(600, () => G.ogr.dur); yield return Bekle(20); yield return Cek("ob_donuk_" + id); ogKare++; OgBak(id + ": gösterim dondu", G.ogr.dur);
                root.OgrGec(); yield return OgBekle(120, () => root.ekran == Ekran.Bitti); OgBak(id + ": donukken Bitir", root.ekran == Ekran.Bitti); yield return Bekle(20); yield return Cek("ob_bitti_" + id); ogKare++; root.AnaMenu(); yield return Bekle(3);
                root.DrilBaslat(id); root.geriT = 0; yield return Bekle(20); root.OgrGec(); yield return OgBekle(120, () => root.ekran == Ekran.Bitti); OgBak(id + ": ilk toptan önce Bitir", root.ekran == Ekran.Bitti); root.AnaMenu(); yield return Bekle(3);
            }
            root.DersBaslat(new[] { "smac", "drop" }, "arka"); root.geriT = 0; var M = root.match; M.DersDokun(); yield return OgBekle(600, () => M.ogr.dur); OgBak("ders: top durdu", M.ogr.dur && M.ogr.asama == 1);
            root.Duraklat(); yield return Bekle(5); yield return Cek("ob_ders_duraklat"); ogKare++; bool durdu = root.paused; root.Devam(); yield return Bekle(5); OgBak("ders: donukken duraklat ve devam", durdu && !root.paused && M.ogr.dur);
            M.DersIzle(); yield return Bekle(3); OgBak("ders: donukken Göster", M.ogr.i == 0 && M.ogr.asama == 0 && !M.ogr.dur);
            M.DersDokun(); yield return OgBekle(600, () => M.ogr.dur); M.DersGec(); yield return Bekle(3); OgBak("ders: donukken Geç", M.ogr.i == 1 && !M.ogr.dur);
            M.DersDokun(); yield return OgBekle(600, () => M.ogr.dur); OgBak("ders: son vuruşta top durdu", M.ogr.dur); root.OgrGec(); yield return OgBekle(120, () => root.ekran == Ekran.Menu); OgBak("ders: donukken Bitir", root.ekran == Ekran.Menu); yield return Bekle(20); yield return Cek("ob_ders_bitti"); ogKare++;
        }
        IEnumerator OgKare(string ad)
        {
            yield return new WaitForEndOfFrame(); int W = Screen.width, H = Screen.height; var t = new Texture2D(W, H, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply();
            File.WriteAllBytes(Path.Combine(dir, "og_" + ad + "_" + ogNo++.ToString("000") + ".jpg"), t.EncodeToJPG(92)); Destroy(t);
        }
        // Dersi gösterileni taklit eden oyuncu: duran topta düşünüp, akan topta tam anında kaydırır. yanlis: bu vuruşun ilk denemesi yavaş kaydırılır.
        float ogBek; bool ogYanlis;
        void OgOyuncu(Match M, string yanlis)
        {
            var a = M.OgrA(); if (a != null && a.bilgi != null) { ogBek += SabitDt; if (ogBek > 2) { ogBek = 0; M.OgrBilgiGec(); } return; } var v = M.DersV; if (v == null || M.ogr.asama == 0) return;
            bool y = v.id == yanlis && !ogYanlis; var z = Rehber.Yol(y ? "yavas" : v.split ? "orta" : v.jest, M.hizK, M.me.el < 0); var g = Rehber.Girdi(z, 40, M.DersYon());
            if (v.servis != null) { if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null) { ogBek += SabitDt; if (ogBek > (M.ogr.asama == 1 ? 1.6f : .6f)) { ogBek = 0; M.SwipeServe(z.x[z.n - 1] - z.x[0], z.y[z.n - 1] - z.y[0], g.speed); } } return; }
            if (M.ogr.dur) { ogBek += SabitDt; if (ogBek < 1.7f) return; ogBek = 0; } else { ogBek = 0; if (M.ogr.asama == 1 || !(M.s != null && M.s.from == "op" && M.HitWindow() && M.icpt != null && M.s.t >= M.icpt.t - .02f)) return; }
            if (M.SwipeShot(g) && y) { ogYanlis = true; ogParmak = z; }
        }
        Rehber.Iz ogParmak;
        IEnumerator OgVideo(UiKok ui)
        {
            Guvenli.test = true; Guvenli.ust = 94; Guvenli.alt = 68; yield return Boyut(780, 1690);
            // 1) Nasıl oynanır: smaç, sonra listeden slice ve blok
            ogNo = 0; ui.RehberAc("smac", null); yield return Bekle(4); for (int i = 0; i < 210; i++) { yield return OgKare("nasil"); yield return null; } foreach (var id in new[] { "slice", "blok" }) { ui.RehberSecTur(id); for (int i = 0; i < 150; i++) { yield return OgKare("nasil"); yield return null; } }
            for (int i = 0; i < 60; i++) { ui.SayfaKaydirTur(i / 60f * .5f); yield return OgKare("nasil"); yield return null; }
            ui.Geri(); yield return Bekle(3);
            // 2) ilk oynanış: gerçek yol; clear'ın ilk denemesi yavaş (düzeltme görünsün)
            Ayar.antrenman = false; ogNo = 0; ogYanlis = false; ogBek = 0; root.StartMatch(true, true, false); root.geriT = 0; var M = root.match;
            for (int i = 0; i < 1500 && root.match == M && !M.ogr.macaGec; i++) { OgOyuncu(M, "clear"); yield return OgKare("ilk"); yield return null; if (ogParmak != null) { M.dersParmak = ogParmak; ogParmak = null; } }
            root.AnaMenu(); Ayar.antrenman = true; yield return Bekle(5); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            // 3) menüden bölüm: çapraz file + spin file
            ogNo = 0; ogBek = 0; root.DersBaslat(new[] { "capraz_file", "spin_file" }, "file"); root.geriT = 0; M = root.match; for (int i = 0; i < 900 && root.match == M && !M.ogr.macaGec; i++) { OgOyuncu(M, null); yield return OgKare("ders"); yield return null; }
            rap.AppendLine("ogretici video bitti"); root.AnaMenu();
        }
    }
}
