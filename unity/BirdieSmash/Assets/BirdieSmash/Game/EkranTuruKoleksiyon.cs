// Ekran turu: koleksiyon albümü ve dereceli maç sonu (2026-12-19, gelişim belgesi madde 7 ve 8). `ekran/kisa-koleksiyon-*` dalı →
// `-bskip koleksiyon`. Tam tur 90 dk sınırına yakın; bu iş yalnız yeni iki yüzü çeker:
//   · Profil albümü örnek ilerlemeyle (bir set tamam ve ödülü bekliyor, bir set alınmış ve çerçevesi takılı, iki sezon rozeti):
//     TR, EN, yedi yeni dil, EN ×2 yazı, 320×568 ve 430×932. Her karede YaziTara + Cakisma (yazi_tasma.txt "toplam" satırı).
//   · Rozetsiz boş durum (EN).
//   · Dereceli maç sonu kartı (GameRoot.EkranDereceli, online oturum CI'da kurulamaz): terfi (akarken ve son hâl), kademe inişi,
//     yerleşme 3/5, yerleşme bitti; TR, EN, JA ve EN Büyük yazı. Kart IMGUI: YaziTara ölçmez, Hud.SonucTani "TAŞIYOR" yazarsa rapora.
// Örnek durum kaydedilmez: ekonomi ve ilerleme turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator KoleksiyonTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("koleksiyon: menü yok"); yield break; }
            var g = Ayar.gear; var acik0 = new HashSet<string>(g.eko.acik); int tuy0 = g.eko.tuy, xp0 = g.eko.xp; var p0 = Ayar.ilerleme; string d0 = Ayar.dil;
            Ayar.antrenman = true; ui.Kirlet();   // ilk açılış değil, düzenli menü (yazı turundaki gibi; sekmeler açık)
            // boş durum (rozetsiz, ödülsüz)
            Ayar.dil = "en"; ui.Kirlet(); ui.SekmeAc(Sekme.Profil); yield return Bekle(20);
            rap.AppendLine("koleksiyon boş: kaydır " + ui.ProfilKaydir("koleksiyon-kart")); yield return Bekle(10); yield return Cek("kol_bos_en");
            // örnek: kort tamam (ödül bekliyor), tatlıcı tamam ve alınmış (çerçeve), yılbaşının yarısı, iki rozet
            var p = new Ilerleme(); p.Ad = "Yasin"; for (int i = 0; i < 12; i++) p.MacSay(3); Ayar.ilerleme = p;
            foreach (var kat in Koleksiyon.SAYILAN) foreach (var o in Kozmetik.Liste(kat))
                {
                    if (o.koleksiyon == "kort" || o.koleksiyon == "tatli") g.eko.acik.Add(kat + ":" + o.id);
                    if (o.koleksiyon == "yilbasi" && (o.id.Length & 1) == 0) g.eko.acik.Add(kat + ":" + o.id);
                }
            Koleksiyon.OdulAl(g, "tatli"); p.Cerceve = "tatli"; Koleksiyon.RozetEkle(g, 0, 2); Koleksiyon.RozetEkle(g, 1, 4);
            rap.AppendLine("koleksiyon örnek: %" + Koleksiyon.Yuzde(g) + ", bekleyen " + Koleksiyon.Bekleyen(g) + ", rozet " + Koleksiyon.Rozetler(g).Count + ", çerçeve " + Koleksiyon.Cerceve(g, p));
            var diller = new List<string> { "tr", "en" }; diller.AddRange(YeniDiller());
            foreach (var dl in diller) { Ayar.dil = dl; yield return KolKare("kol_" + dl, ui); }
            Ayar.dil = "en"; Ayar.yaziTest = 2; yield return KolKare("kol_x2_en", ui); Ayar.yaziTest = 0;
            { int yw = Screen.width, yh = Screen.height; yield return Boyut(320, 568); yield return KolKare("kol_kucuk_en", ui); yield return Boyut(430, 932); yield return KolKare("kol_buyuk_en", ui); yield return Boyut(yw, yh); }
            // kartın üstü (çerçeve + son rozet)
            Ayar.dil = "tr"; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Profil); yield return Bekle(20); yield return Cek("kol_kart_tr");

            // dereceli maç sonu
            var sahneler = new[] {
                new { ad = "terfi", won = true, a = LigAni.Kur(true, 1182, new LigDurum { kupa = 1206, taban = 1200, mac = 20 }, 24) },
                new { ad = "kademe_alt", won = false, a = LigAni.Kur(true, 875, new LigDurum { kupa = 861, taban = 700, mac = 20 }, -14) },
                new { ad = "kupa", won = true, a = LigAni.Kur(true, 1910, new LigDurum { kupa = 1932, taban = 1800, mac = 31 }, 22) },
                new { ad = "yerlesme", won = true, a = LigAni.Kur(false, 0, new LigDurum { mac = 3 }, 0) },
                new { ad = "yerlesme_bitti", won = false, a = LigAni.Kur(false, 0, new LigDurum { kupa = 742, taban = 700, mac = 5 }, 0) } };
            foreach (var dl in new[] { "tr", "en", "ja" })
                foreach (var sh in sahneler)
                {
                    if (dl == "ja" && sh.ad != "terfi" && sh.ad != "kademe_alt") continue;
                    Ayar.dil = dl; yield return DereceKare("der_" + sh.ad + "_" + dl, sh.won, sh.a, sh.ad == "terfi" && dl != "ja");
                }
            { string y0 = Ayar.yazi; Ayar.yazi = "buyuk"; Ayar.dil = "en"; yield return DereceKare("der_terfi_buyuk_en", true, sahneler[0].a, false); Ayar.yazi = y0; }
            { bool r0 = Ayar.reduce; Ayar.reduce = true; Ayar.dil = "en"; yield return DereceKare("der_terfi_azalt_en", true, sahneler[0].a, false); Ayar.reduce = r0; }

            g.eko.acik.Clear(); foreach (var x in acik0) g.eko.acik.Add(x); g.eko.tuy = tuy0; g.eko.xp = xp0; Ayar.ilerleme = p0; Ayar.dil = d0; ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        IEnumerator KolKare(string ad, UiKok ui)
        {
            ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Profil); yield return Bekle(20);
            bool b = ui.ProfilKaydir("koleksiyon-kart"); yield return Bekle(12); yield return Cek(ad);
            ui.ProfilKaydir("rozet-kart"); yield return Bekle(12); yield return Cek(ad + "_rozet");
            rap.AppendLine(ad + " · albüm " + (b ? "bulundu" : "YOK"));
        }
        IEnumerator DereceKare(string ad, bool won, LigAni a, bool akarken)
        {
            Ayar.kariyerModu = false; root.AnaMenu(); yield return Bekle(5);
            root.StartMatch(false, false, false); botAcik = false;
            { float t1 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t1 < 4) yield return null; }   // maç başı rakip kartı kalksın
            root.match.sc[0] = won ? 11 : 7; root.match.sc[1] = won ? 7 : 11;
            root.EkranDereceli(won, a, "Nova"); float t0 = Time.realtimeSinceStartup;
            if (akarken) { while (Time.realtimeSinceStartup - t0 < 1.05f) yield return null; yield return Cek(ad + "_akarken"); }
            while (Time.realtimeSinceStartup - t0 < 4.2f) yield return null;
            yield return Cek(ad); rap.AppendLine(ad + " · " + a.tur + " · " + (root.HudKatman != null ? root.HudKatman.SonucTani : "hud yok"));
            root.AnaMenu(); yield return Bekle(5);
        }
    }
}
