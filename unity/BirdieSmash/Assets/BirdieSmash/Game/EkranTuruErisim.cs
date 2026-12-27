// Ekran okuyucu denetimi (2026-12-26): `ekran/kisa-erisim-*` → `-bskip erisim`. Her sayfada okuyucunun okuyacağı liste (ErisimKopru.cs) kurulur ve
// yazılır; adsız düğme, ağaca girmeyen basılabilir öğe ve gerçek AccessibilityHierarchy düğüm sayısı sayılır. Sonra düğümden basma denenir:
// sekme değişir, alt sayfa açılır, geri döner, kaydırıcı artar. Çıktı erisim_<dil>.txt ve rapor.txt ("erisim_sonuc GEÇTİ/GEÇMEDİ"). Yalnız -bsekran ile çalışır.
// Telefonda VoiceOver'ın kendisi burada denenmez: sesli okuma, hareketler ve odak çerçevesi gerçek cihaz ister.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator ErisimTuru()
        {
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            var u = root.ui; UiKok.ErisimZorla = true; Ayar.antrenman = true; Ayar.wins = 5; root.AnaMenu(); u.Kirlet(); yield return Bekle(60);
            var sayfalar = new (string ad, Action ac)[] {
                ("Oyna", () => u.SekmeAc(Sekme.Oyna)), ("Kariyer", () => u.SekmeAc(Sekme.Kariyer)), ("Dolap", () => u.SekmeAc(Sekme.Soyunma)), ("Atolye", () => u.SekmeAc(Sekme.Atolye)), ("Profil", () => u.SekmeAc(Sekme.Profil)),
                ("Ayarlar", u.AyarlarAc), ("Dukkan", u.DukkanAc), ("Hizli", u.HizliMacAc), ("MacKart", () => { u.SekmeAc(Sekme.Kariyer); u.MacKartAc(0); }), ("Gunluk", u.GunlukAc), ("Antrenman", u.AntrenmanAc), ("Nasil", () => u.RehberAc("smac", null)), ("Gelisim", u.GelisimAc),
                ("Seviye", u.SeviyeYoluAc), ("Arkadas", u.ArkadasAc), ("Hareket", u.HareketSecAc), ("Kupa", u.KupaVitrinAc), ("DigerModlar", u.DigerModlarAc), ("Defter", u.DefterAc), ("Raket", () => { u.SekmeAc(Sekme.Atolye); u.YuvaAc("raket"); }) };
            int adsiz = 0, eksik = 0, bos = 0, basHata = 0;
            foreach (var dil in new[] { "tr", "en" })
            {
                Ayar.dil = dil; u.Kirlet(); yield return Bekle(20); var o = new StringBuilder();
                foreach (var sf in sayfalar)
                {
                    TtSifirla(); u.SekmeAc(Sekme.Oyna); sf.ac(); yield return Bekle(6); yield return new WaitForSecondsRealtime(.9f);
                    var l = u.ErisimListe(); int a = 0; var var_ = new HashSet<VisualElement>(); o.AppendLine("== " + sf.ad);
                    foreach (var d in l) { var_.Add(d.oge); if (d.etiket.Length == 0) a++; o.AppendLine(d.rol + (d.secili ? " · seçili" : "") + (d.pasif ? " · pasif" : "") + " | " + (d.etiket.Length == 0 ? "ADSIZ [" + string.Join(".", d.oge.GetClasses()) + "]" : d.etiket.Replace('\n', ' ')) + (d.deger != null ? " | " + d.deger : "")); }
                    // Görünür katmandaki basılabilir öğe ağaçta kendisiyle ya da üst düğmesiyle bulunmalı.
                    int e_ = 0; foreach (var e in u.TekTikOge()) { if (!ErUstte(e, l)) continue; bool bulundu = false; for (var p = e; p != null && !bulundu; p = p.parent) bulundu = var_.Contains(p); if (!bulundu) { e_++; o.AppendLine("  AĞAÇTA YOK: " + TtAd(e)); } }
                    int dugum = u.ErisimDugumSay; if (dugum != l.Count) bos++; adsiz += a; eksik += e_;
                    rap.AppendLine("erisim " + dil + " " + sf.ad + " · öğe " + l.Count + " · düğüm " + dugum + " · adsız " + a + " · ağaçta yok " + e_);
                }
                File.WriteAllText(Path.Combine(dir, "erisim_" + dil + ".txt"), o.ToString());
            }
            Ayar.dil = "tr"; u.Kirlet(); TtSifirla(); yield return Bekle(30);
            // Düğümden basma: listedeki ada göre bulunur, okuyucunun çift dokunuşuyla aynı yoldan basılır.
            foreach (var ad in new[] { "Kariyer", "Dolap", "Atölye", "Profil", "Oyna" })
            {
                var d = u.ErisimListe().FindLast(x => x.rol == "sekme" && x.etiket.StartsWith(ad)); bool oldu = d.oge != null && u.ErisimBas(d.oge); yield return Bekle(10);
                var s = u.ErisimListe().FindLast(x => x.rol == "sekme" && x.secili); bool dogru = oldu && s.oge != null && s.etiket.StartsWith(ad); if (!dogru) basHata++;
                rap.AppendLine("erisim_bas sekme " + ad + " · " + (dogru ? "geçti" : "OLMADI, seçili " + s.etiket));
            }
            u.SekmeAc(Sekme.Atolye); yield return Bekle(20);
            { var d = u.ErisimListe().Find(x => x.etiket.StartsWith("Raketi değiştir")); bool oldu = d.oge != null && u.ErisimBas(d.oge); yield return Bekle(20); int n = u.ErisimListe().Count; bool dogru = oldu && !u.ErisimListe().Exists(x => x.rol == "sekme"); if (!dogru) basHata++; rap.AppendLine("erisim_bas alt sayfa · " + (dogru ? "geçti" : "OLMADI") + " · öğe " + n); u.Geri(); yield return Bekle(20); if (!u.ErisimListe().Exists(x => x.rol == "sekme")) { basHata++; rap.AppendLine("erisim_bas geri · OLMADI"); } }
            { var d = u.ErisimListe().Find(x => x.rol == "kaydirici"); float once = Ayar.gear.tel; if (d.oge != null) { u.ErisimKaydirici(d.oge, 1); yield return Bekle(5); bool dogru = (d.oge as Slider).value > once; if (!dogru) basHata++; rap.AppendLine("erisim_bas kaydırıcı · " + once + " → " + (d.oge as Slider).value + (dogru ? " · geçti" : " · OLMADI")); } else rap.AppendLine("erisim_bas kaydırıcı · bu sayfada yok"); }
            root.StartMatch(false, false, false); float t0 = Time.realtimeSinceStartup; while (u.ErisimDugumSay != 1 && Time.realtimeSinceStartup - t0 < 25) yield return null; int mac = u.ErisimDugumSay; string ekr = root.ekran.ToString();
            // Sonuç kartı: okunacak liste, sonra düğümün yolundan (Hud.OkuBas) Ayrıntılar ve Ana menü.
            foreach (var kaz in new[] { true, false })
            {
                if (!kaz) { root.StartMatch(false, false, false); yield return Bekle(60); } var h = root.HudKatman; root.match.sc[0] = kaz ? 11 : 6; root.match.sc[1] = kaz ? 6 : 11; root.EkranBitir(kaz); yield return new WaitForSecondsRealtime(4);
                int bosAd = 0; var bl = new StringBuilder(); foreach (var o in h.SonucOku) { if (string.IsNullOrEmpty(o.ad)) bosAd++; bl.AppendLine((o.dugme ? "dugme" : "metin") + " | " + o.ad + " | " + o.yer); } File.WriteAllText(Path.Combine(dir, "erisim_sonuc_" + (kaz ? "galibiyet" : "kayip") + ".txt"), bl.ToString());
                int og = h.SonucOku.Count, du = u.ErisimDugumSay; bool dugme = h.SonucOku.Exists(o => o.dugme), ayrVar = h.SonucOku.Exists(o => o.anahtar == L.T("Ayrıntılar")); h.OkuBas(L.T("Ayrıntılar")); yield return new WaitForSecondsRealtime(1); bool ayr = h.ayrinti; h.OkuBas(L.T("Ana menü")); yield return new WaitForSecondsRealtime(1); bool cik = root.ekran == Ekran.Menu;
                if (bosAd > 0 || og < 5 || du != og || !dugme || ayr != ayrVar || !cik) basHata++; rap.AppendLine("erisim sonuç " + (kaz ? "galibiyet" : "kayıp") + " · öğe " + og + " · düğüm " + du + " · adsız " + bosAd + " · Ayrıntılar " + (!ayrVar ? "bu kartta yok" : ayr ? "açıldı" : "AÇILMADI") + " · Ana menü " + (cik ? "geçti" : "OLMADI"));
            }
            root.AnaMenu(); t0 = Time.realtimeSinceStartup; while (u.ErisimDugumSay < 5 && Time.realtimeSinceStartup - t0 < 25) yield return null; int don = u.ErisimDugumSay;
            if (mac != 1 || don < 5) basHata++; rap.AppendLine("erisim maç · " + ekr + " · düğüm " + mac + " · menüye dönüşte " + don + (UiKok.ErisimHata != null ? " · HATA " + UiKok.ErisimHata : ""));
            UiKok.ErisimZorla = false; yield return new WaitForSecondsRealtime(.8f); if (u.ErisimDugumSay != 0) basHata++; rap.AppendLine("erisim okuyucu kapalı · düğüm " + u.ErisimDugumSay);
            rap.AppendLine("erisim_sonuc " + (adsiz + eksik + bos + basHata == 0 ? "GEÇTİ" : "GEÇMEDİ") + " · adsız " + adsiz + " · ağaçta yok " + eksik + " · düğümü eksik sayfa " + bos + " · basma hatası " + basHata);
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        // Alt sayfa ya da tam sayfa açıkken altta kalan öğe sayılmaz: öğenin ortası gerçekten ona basıyor mu (kaydırma dışındakiler sayılmaz).
        static bool ErUstte(VisualElement e, List<Erisim.Dugum> l) { Vector2 y; return e.panel != null && TtNokta(e, out y); }
    }
}
