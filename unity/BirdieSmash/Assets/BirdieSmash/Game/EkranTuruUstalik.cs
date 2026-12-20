// Ekran turu: Profil › Vuruş ustalığı ve Son maçlar formu (2026-12-20, öneri belgesi #1 ve #6; UI/UstalikEkran.cs).
// `ekran/kisa-ustalik-*` dalı → `-bskip ustalik`. Örnek ilerlemeyle (altın drop, gümüş smaç, bronzlar, boş çizgiler; 10 maçlık
// G/M dizisi; oran ve en çok vuruş eşiğin üstünde): TR, EN, yedi yeni dil, EN ×2 yazı, 320×568 ve 430×932; kapalı liste, açık
// liste ve form kartı. Her karede YaziTara + Cakisma (yazi_tasma.txt / yazi_cakisma.txt "toplam" satırı). Boş durum: ilk maçtan
// önce ustalık kartı yok (EN). Örnek durum kaydedilmez: ilerleme ve son maçlar turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator UstalikTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("ustalık: menü yok"); yield break; }
            var p0 = Ayar.ilerleme; string d0 = Ayar.dil, sm0 = PlayerPrefs.GetString(Ayar.SON_MACLAR, "");
            // açılış perdesi kalksın (r457: boş durum karesi açılış ekranını çekmişti; MenuTuru ile aynı bekleme)
            { float t0 = Time.realtimeSinceStartup; while (root.HudKatman != null && root.HudKatman.PerdeVar && Time.realtimeSinceStartup - t0 < 12) yield return null; }
            Ayar.antrenman = true; ui.Kirlet(); yield return Bekle(30);
            // boş durum: yeni oyuncu (maç yok) → kart yok
            Ayar.ilerleme = new Ilerleme(); PlayerPrefs.SetString(Ayar.SON_MACLAR, ""); Ayar.dil = "en"; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Profil); yield return Bekle(20);
            rap.AppendLine("ustalık boş: kart " + (ui.ProfilKaydir("ustalik-kart") ? "VAR (olmamalı)" : "yok")); yield return Cek("ust_bos_en");
            // örnek ilerleme
            var p = new Ilerleme(); p.Ad = "Yasin"; for (int i = 0; i < 24; i++) p.MacSay(3, 0, 0, i % 3 != 0); Ayar.ilerleme = p;
            var tam = new int[Ustalik.N]; tam[0] = 420; tam[4] = 120; tam[6] = 30; tam[5] = 40; tam[8] = 12; tam[1] = 9; tam[3] = 2;
            var kul = new int[Ustalik.KUL_N]; kul[9] = 900; kul[0] = 700; kul[4] = 380; kul[6] = 300; kul[1] = 60; kul[11] = 90; kul[10] = 50; kul[7] = 40; kul[8] = 45; p.UstalikIsle(tam, kul);
            PlayerPrefs.SetString(Ayar.SON_MACLAR, "1:11:7:1;1:11:9:1;0:8:11:2;1:11:4:1;0:10:12:2;1:11:6:1;1:12:10:2;0:5:11:2;1:11:8:1;1:11:3:0");
            { var k = new System.Text.StringBuilder("ustalık örnek:"); for (int i = 0; i < Ustalik.N; i++) k.Append(' ').Append(Ustalik.ID[i]).Append('=').Append(Ustalik.Kademe(i, p.UstalikSay(i))); rap.AppendLine(k.ToString()); }
            var diller = new List<string> { "tr", "en" }; diller.AddRange(YeniDiller());
            foreach (var dl in diller) { Ayar.dil = dl; yield return UstKare("ust_" + dl, ui); }
            Ayar.dil = "en"; Ayar.yaziTest = 2; yield return UstKare("ust_x2_en", ui); Ayar.dil = "tr"; yield return UstKare("ust_x2_tr", ui); Ayar.yaziTest = 0;
            { int yw = Screen.width, yh = Screen.height; Ayar.dil = "en"; yield return Boyut(320, 568); yield return UstKare("ust_kucuk_en", ui); yield return Boyut(430, 932); yield return UstKare("ust_buyuk_en", ui); yield return Boyut(yw, yh); }
            Ayar.ilerleme = p0; Ayar.dil = d0; PlayerPrefs.SetString(Ayar.SON_MACLAR, sm0); ui.UstalikTumTest = false; ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        IEnumerator UstKare(string ad, UiKok ui)
        {
            ui.UstalikTumTest = false; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Profil); yield return Bekle(20);
            bool f = ui.ProfilKaydir("profil-son"); yield return Bekle(12); yield return Cek(ad + "_form");
            bool u = ui.ProfilKaydir("ustalik-kart"); yield return Bekle(12); yield return Cek(ad + "_kapali");
            ui.UstalikTumTest = true; ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); ui.SekmeAc(Sekme.Profil); yield return Bekle(20);
            ui.ProfilKaydir("ustalik-kart"); yield return Bekle(12); yield return Cek(ad + "_acik");
            rap.AppendLine(ad + " · form " + (f ? "bulundu" : "YOK") + " · ustalık " + (u ? "bulundu" : "YOK"));
        }
    }
}
