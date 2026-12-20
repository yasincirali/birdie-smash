// Ekran turu: görev sandığı (2026-12-20, öneri #7; Game/UI/SandikEkran.cs). `ekran/kisa-sandik-*` dalı → `-bskip sandik`.
// Kareler: Oyna satırı 7/12 (TR, EN, yedi yeni dil, EN ×2 yazı, 320×568, 430×932); dolu satır (TR, EN); bilgi anı (TR, EN, JA);
// açılış anı ortası ve son hâli (TR, EN, JA, TH); Tüy çıkan sandık (TR); hareketi azalt (EN). Her karede YaziTara + Cakisma
// (yazi_tasma.txt / yazi_cakisma.txt "toplam" satırı). Örnek durum kaydedilmez: ekonomi, görev sayısı ve dil turun sonunda eski hâline döner.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        IEnumerator SandikTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("sandık: menü yok"); yield break; }
            var g = Ayar.gear; var acik0 = new HashSet<string>(g.eko.acik); int tuy0 = g.eko.tuy, xp0 = g.eko.xp, gorev0 = Ayar.gorev, wins0 = Ayar.wins; string d0 = Ayar.dil; bool r0 = Ayar.reduce;
            Ayar.antrenman = true; if (Ayar.wins < 3) Ayar.wins = 3;   // düzenli menü (ilk açılış değil)
            { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 6) yield return null; }   // açılış logosu ve menünün ilk girişi bitsin (r458'de ilk iki kare logoydu)
            g.eko.xp = 0; for (int L = 1; L < 8; L++) g.eko.xp += Gear.SvEsik(L);   // Sv 8: ucuz eşyalar açık
            System.Action durum = () => { g.eko.acik.RemoveWhere(x => x.StartsWith(GorevSandik.BAS_ONEK) || x.StartsWith(GorevSandik.ACILAN_ONEK)); g.eko.acik.Add(GorevSandik.BAS_ONEK + "0"); };
            durum(); Ayar.gorev = 7;
            var diller = new List<string> { "tr", "en" }; diller.AddRange(YeniDiller());
            foreach (var dl in diller) { Ayar.dil = dl; yield return SandikOyna("sandik_satir_" + dl, ui); }
            Ayar.dil = "en"; Ayar.yaziTest = 2; yield return SandikOyna("sandik_satir_x2_en", ui); Ayar.yaziTest = 0;
            { int yw = Screen.width, yh = Screen.height; yield return Boyut(320, 568); yield return SandikOyna("sandik_satir_kucuk_en", ui); yield return Boyut(430, 932); yield return SandikOyna("sandik_satir_buyuk_en", ui); yield return Boyut(yw, yh); }
            foreach (var dl in new[] { "tr", "en", "ja" }) { Ayar.dil = dl; yield return SandikOyna(null, ui); ui.SandikAniAc(); yield return Bekle(30); yield return Cek("sandik_bilgi_" + dl); ui.SandikAniKapat(); }
            // dolu sandık: satır, an, açılış (ortası + son)
            Ayar.gorev = GorevSandik.KAPASITE + 3;
            foreach (var dl in new[] { "tr", "en", "ja", "th" })
            {
                durum(); Ayar.dil = dl; yield return SandikOyna(dl == "tr" || dl == "en" ? "sandik_dolu_satir_" + dl : null, ui);
                ui.SandikAniAc(); yield return Bekle(30); if (dl == "tr" || dl == "en") yield return Cek("sandik_dolu_" + dl);
                var on = GorevSandik.Icerik(g, GorevSandik.Siradaki(g)); bool b = ui.SandikAcBas();
                { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < .45f) yield return null; } if (dl == "tr") yield return Cek("sandik_acilis_orta_tr");
                { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 1.2f) yield return null; } yield return Cek("sandik_acildi_" + dl);
                rap.AppendLine("sandık " + dl + ": bas " + b + " · önizleme " + (on.Esya ? on.kat + ":" + on.oge.id : "tuy " + on.tuy) + " · açılan " + GorevSandik.Acilan(g) + " · sahip " + (on.Esya && Kozmetik.Sahip(g, on.kat, on.oge.id)));
                ui.SandikAniKapat();
            }
            // eşya kalmayınca Tüy
            durum(); Ayar.dil = "tr"; foreach (var kat in GorevSandik.KATLAR) foreach (var o in Kozmetik.Liste(kat)) if (o.fiyat > 0) g.eko.acik.Add(kat + ":" + o.id);
            yield return SandikOyna("sandik_tuy_satir_tr", ui); ui.SandikAniAc(); yield return Bekle(20); ui.SandikAcBas(); { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < 1.2f) yield return null; } yield return Cek("sandik_tuy_tr"); ui.SandikAniKapat();
            // hareketi azalt
            g.eko.acik.Clear(); foreach (var x in acik0) g.eko.acik.Add(x); durum(); Ayar.reduce = true; Ayar.dil = "en";
            yield return SandikOyna(null, ui); ui.SandikAniAc(); yield return Bekle(20); ui.SandikAcBas(); yield return Bekle(30); yield return Cek("sandik_acildi_azalt_en"); ui.SandikAniKapat();
            g.eko.acik.Clear(); foreach (var x in acik0) g.eko.acik.Add(x); g.eko.tuy = tuy0; g.eko.xp = xp0; Ayar.gorev = gorev0; Ayar.wins = wins0; Ayar.dil = d0; Ayar.reduce = r0; ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        IEnumerator SandikOyna(string ad, UiKok ui)
        {
            ui.SandikAniKapat(); ui.Kirlet(); ui.SekmeAc(Sekme.Profil); ui.SekmeAc(Sekme.Oyna); yield return Bekle(25);
            if (ad != null) yield return Cek(ad);
        }
    }
}
