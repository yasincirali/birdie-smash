// Ekran turu: menü denetimi (2027-01-01, yasin: "Son geliştirmelerden sonra menulerin de tasarımlarının bozmadıpından emin ol").
// Yalnız deneme dalında durur. Aynı dosya iki sürüme konur (479bce80 ve c87fb9a2), kareler ada göre eşleştirilir. Sahnelerin adımı
// (EkranTuru.MenuDt), karın saati ve tohumlar sabit: iki sürümde aynı kod aynı kareyi verir, fark değişikliğindir.
//   denetim-sayfa1/2: alt sayfalar ve pencereler, on üç boy ikiye bölünür · denetim-mac1/2: maç üstü gösterge, duraklat, sonuç kartları
//   denetim-el: on bir beden, sağlak ve solak: Oyna, Dolap ve yakın planları, Profil · denetim-tr: MenuTuru'nun bütün sayfaları, 402×874
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static readonly Vector4[] DN_BOY = {
            new Vector4(320, 568, 20, 0), new Vector4(375, 667, 20, 0), new Vector4(375, 812, 50, 34), new Vector4(390, 844, 47, 34),
            new Vector4(390, 845, 0, 0), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34),
            new Vector4(440, 956, 62, 34), new Vector4(744, 1133, 24, 20), new Vector4(768, 1024, 20, 0), new Vector4(820, 1180, 24, 20),
            new Vector4(1024, 1366, 24, 20) };
        int dnKare, dnSorun;
        IEnumerator DnCihaz(Vector4 b) { Guvenli.test = true; Guvenli.ust = b.z; Guvenli.alt = b.w; Guvenli.sol = Guvenli.sag = 0; yield return Boyut((int)b.x, (int)b.y); if (Screen.width != (int)b.x || Screen.height != (int)b.y) rap.AppendLine("denetim " + b.x + "x" + b.y + ": pencere istenen boyda açılmadı"); }
        IEnumerator DnGercek(float sn) { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < sn) yield return null; }
        IEnumerator DnCek(string ad, int kare = 24)
        {
            Random.InitState(4242); yield return Bekle(kare); yield return DnGercek(.5f); yield return Cek(ad); int n; rap.AppendLine(root.ui.TasmaDenetimi(ad, out n)); dnKare++; dnSorun += n;
        }
        void DnIleri() { var g = Ayar.gear; Ayar.ilerleme = IleriOyuncu(); g.eko.xp = 300; for (int L = 1; L < 27; L++) g.eko.xp += Gear.SvEsik(L); g.eko.tuy = 40071; Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Ayar.wins = 6; }
        IEnumerator DenetimTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("denetim: menü yok"); yield break; }
            { float t0 = Time.realtimeSinceStartup; while (root.HudKatman != null && root.HudKatman.PerdeVar && Time.realtimeSinceStartup - t0 < 30) yield return null; }
            if (kip == "denetim-tr")
            {   // ilk açılış, sonra bütün sayfalar Türkçe; pencere iPhone 16 Pro
                yield return DnCihaz(DN_BOY[6]); yield return MenuTuru(); ui.OyuncuSecAc(); yield return DnCek("dn_oyuncu_sec_ilk"); ui.Geri(); yield return Bekle(5);
                DnIleri(); ui.Kirlet(); yield return MenuTuru("tr_", true);
            }
            else if (kip.StartsWith("denetim-sayfa")) { DnIleri(); ui.Kirlet(); bool ilk = kip.EndsWith("1"); for (int i = ilk ? 0 : 7; i < (ilk ? 7 : 13); i++) yield return DnSayfalar(ui, DN_BOY[i]); }
            else if (kip.StartsWith("denetim-mac")) { DnIleri(); ui.Kirlet(); bool ilk = kip.EndsWith("1"); for (int i = ilk ? 0 : 7; i < (ilk ? 7 : 13); i++) yield return DnMac(DN_BOY[i]); }
            else if (kip == "denetim-defter") { DnIleri(); ui.Kirlet(); yield return DnDefter(ui); }
            else if (kip == "denetim-el") { DnIleri(); ui.Kirlet(); yield return DnEl(ui); }
            rap.AppendLine("denetim özet " + kip + " · " + dnKare + " kare · " + dnSorun + " sorun"); Guvenli.test = false;
        }
        IEnumerator DnSayfalar(UiKok ui, Vector4 b)
        {
            yield return DnCihaz(b); string e = "dn_" + b.x + "x" + b.y + "_";
            ui.SekmeAc(Sekme.Oyna); ui.HizliMacAc(); yield return DnCek(e + "hizli"); ui.SayfaSonaKaydir(); yield return DnCek(e + "hizli_alt", 10); ui.Geri(); yield return Bekle(5);
            ui.DigerModlarAc(); yield return DnCek(e + "diger"); ui.Geri(); yield return Bekle(5);
            ui.DefterAc(); yield return DnCek(e + "defter"); ui.Geri(); yield return Bekle(5);
            ui.SonsuzAc(); yield return DnCek(e + "sonsuz"); ui.Geri(); yield return Bekle(5);
            ui.SeviyeYoluAc(); yield return DnCek(e + "seviye"); ui.Geri(); yield return Bekle(5);
            ui.GelisimAc(); yield return DnCek(e + "gelisim"); ui.Geri(); yield return Bekle(5);
            ui.AntrenmanAc(); yield return DnCek(e + "antrenman"); ui.DrilKartAc("kose"); yield return DnCek(e + "gorev"); ui.Geri(); ui.Geri(); yield return Bekle(5);
            ui.RehberAc("smash", null); yield return DnCek(e + "rehber"); ui.Geri(); yield return Bekle(5);
            ui.GunlukAc(); yield return DnCek(e + "gunun_maci"); ui.Geri(); yield return Bekle(5);
            ui.HareketSecAc(); yield return DnCek(e + "hareket"); ui.Geri(); yield return Bekle(5);
            ui.AyarlarAc(); yield return DnCek(e + "ayarlar"); ui.SayfaSonaKaydir(); yield return DnCek(e + "ayarlar_alt", 10); ui.Geri(); yield return Bekle(5);
            ui.LisansAc(); yield return DnCek(e + "lisans"); ui.Geri(); ui.Geri(); yield return Bekle(5);
            ui.DukkanAc(); yield return DnCek(e + "dukkan", 40); ui.Geri(); yield return Bekle(5);
            ui.SekmeAc(Sekme.Kariyer); ui.KariyerTurSec(1); yield return DnGercek(.9f); yield return DnCek(e + "kariyer_tur2"); ui.KariyerUstaSekme(true); yield return DnCek(e + "kariyer_usta"); ui.KariyerUstaSekme(false); yield return Bekle(5);
            ui.MacKartAc(KariyerVeri.Global(0, 4)); yield return DnCek(e + "mac_karti"); ui.Geri(); ui.KupaVitrinAc(); yield return DnCek(e + "kupa"); ui.Geri(); yield return Bekle(5);
            ui.SekmeAc(Sekme.Atolye); yield return Bekle(5); ui.YuvaAc("raket"); yield return DnCek(e + "yuva_raket"); ui.Geri(); yield return Bekle(5); ui.YuvaAc("tel"); yield return DnCek(e + "yuva_tel"); ui.Geri(); yield return Bekle(5);
            ui.SekmeAc(Sekme.Soyunma); foreach (var k in new[] { UiKok.KAR_SAC, UiKok.KAR_SAPKA, UiKok.KAR_SIRT, UiKok.KAR_AYK, UiKok.KAR_KIYAFET, UiKok.KAR_SEVINC }) { ui.KarakterAc(k); yield return DnCek(e + "dolap_" + k, 36); }
            ui.KarakterAc(UiKok.KAR_KIYAFET); ui.DolapIncele(true); yield return DnCek(e + "dolap_incele", 40); ui.DolapIncele(false); yield return Bekle(10); ui.RaketIncele(true); yield return DnCek(e + "dolap_raket", 50); ui.RaketIncele(false); ui.KarakterAc(UiKok.KAR_TIP); yield return Bekle(5);
            ui.OyuncuSecAc(); yield return DnCek(e + "oyuncu_sec"); ui.Geri(); yield return Bekle(5);
            ui.SekmeAc(Sekme.Profil); yield return DnCek(e + "profil"); ui.SayfaSonaKaydir(); yield return DnCek(e + "profil_alt", 10);
            ui.SeviyeAniTur(26, 27); yield return DnCek(e + "seviye_ani", 40); ui.SeviyeAniKapat(); ui.TurTorenTur(1, true, 1, 2); yield return DnCek(e + "tur_toren", 40); ui.SeviyeAniKapat(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }
        // Rakip Defteri: altı rakip açık. Üst ve dip, kapatıp yeniden açınca, sayfa açıkken bellek boşaltılınca, büyük yazı ve uzun diller.
        IEnumerator DnDefter(UiKok ui)
        {
            int beyaz = 0; System.Action<string> say = ad => { int n = 0, var = 0; ui.KokEleman.Query<UnityEngine.UIElements.Image>(className: "k3-defter-figur").ForEach(i => { if (i.image == null) n++; else var++; }); beyaz += n; rap.AppendLine(ad + " · resim " + var + " · boş " + n); };
            foreach (var b in DN_BOY)
            {
                yield return DnCihaz(b); string e = "dn_" + b.x + "x" + b.y + "_defter"; ui.SekmeAc(Sekme.Oyna); ui.DefterAc(); yield return Bekle(20); yield return DnGercek(5); yield return DnCek(e, 5); say(e);
                ui.SayfaSonaKaydir(); yield return DnCek(e + "_alt", 10); ui.Geri(); yield return Bekle(20); yield return DnGercek(.5f); if (b.x != 320 && b.x != 402 && b.x != 1024) continue;
                ui.DefterAc(); yield return Bekle(20); yield return DnGercek(5); yield return DnCek(e + "_yeniden", 5); say(e + "_yeniden"); Kahraman.Bosalt(); yield return Resources.UnloadUnusedAssets(); yield return DnCek(e + "_bellek", 10); say(e + "_bellek");
                foreach (var d in new[] { "en", "ms", "ja", "th", "da" }) { Ayar.dil = d; yield return Bekle(20); yield return DnGercek(4); yield return DnCek(e + "_" + d, 5); say(e + "_" + d); }
                Ayar.dil = "tr"; Ayar.yaziTest = 2; yield return Bekle(20); yield return DnGercek(4); yield return DnCek(e + "_x2", 5); say(e + "_x2"); Ayar.yaziTest = 0; ui.Geri(); yield return Bekle(10);
            }
            rap.AppendLine("defter özet · boş resim " + beyaz);
            // Oyna'daki Şampiyon yolu kartı kurulu dururken on iki rakibin maç kartı açılır (sekizlik yüz önbelleği döner), sonra Oyna'ya bakılır.
            int bosYuz = 0;
            foreach (var bi in new[] { 0, 6, 12 })
            {
                yield return DnCihaz(DN_BOY[bi]); string e = "dn_" + DN_BOY[bi].x + "x" + DN_BOY[bi].y + "_yuz"; ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); yield return DnGercek(4); yield return DnCek(e + "_1", 5);
                for (int g = 0; g < 12; g++) { ui.MacKartAc(KariyerVeri.Global(g / 6 + 1, g % 6)); yield return Bekle(10); yield return DnGercek(1.5f); if (g == 11) yield return DnCek(e + "_kart", 5); ui.Geri(); yield return Bekle(6); }
                yield return DnGercek(2); yield return DnCek(e + "_2", 5); int bos = 0, dolu = 0; ui.KokEleman.Query<UnityEngine.UIElements.Image>(className: "avatar-resim").ForEach(i => { if (i.image == null) bos++; else dolu++; }); bosYuz += bos; rap.AppendLine(e + " · yüz " + dolu + " · boş " + bos);
            }
            rap.AppendLine("yüz özet · boş yüz " + bosYuz);
        }
        IEnumerator DnMac(Vector4 b)
        {
            yield return DnCihaz(b); string e = "dm_" + b.x + "x" + b.y + "_"; bool uc = b.x == 320 || b.x == 402 || b.x == 1024;
            root.StartMatch(false, false, false); botAcik = false; root.GirisAtla(); yield return DnGercek(5); yield return Bekle(20); yield return Cek(e + "gosterge"); dnKare++;
            root.Duraklat(); yield return Bekle(20); yield return DnGercek(.6f); yield return Cek(e + "duraklat"); dnKare++;
            if (uc)
            {
                string y0 = Ayar.yazi; Ayar.yazi = "buyuk"; yield return Bekle(15); yield return Cek(e + "duraklat_buyuk"); Ayar.yazi = y0;
                foreach (var d in new[] { "en", "ms", "ja", "th" }) { Ayar.dil = d; yield return Bekle(15); yield return Cek(e + "duraklat_" + d); dnKare++; } Ayar.dil = "tr"; yield return Bekle(10);
            }
            root.Devam(); root.AnaMenu(); yield return Bekle(10);
            yield return SonucKare(e + "galibiyet", true, false, 0, "tr"); yield return SonucKare(e + "yenilgi", false, false, 0, "tr"); dnKare += 2;
            if (uc) { yield return SonucKare(e + "galibiyet_en_buyuk", true, false, 2, "en"); dnKare++; } DnIleri(); root.ui.Kirlet();
        }
        IEnumerator DnEl(UiKok ui)
        {
            string m0 = Ayar.model; bool s0 = Ayar.solak; string t0 = Ayar.KOZ[Kozmetik.TIP];
            var bd = new List<string[]> { new[] { "oyuncak", null }, new[] { "oyuncak", "kadin" }, new[] { "oyuncak", "uzun" }, new[] { "oyuncak", "guclu" } }; foreach (var m in MASKOT) if (Ayar.ModelVar(m)) bd.Add(new[] { m, null });
            foreach (var bo in new[] { 6, 0, 12 })
            {
                yield return DnCihaz(DN_BOY[bo]);
                foreach (var d in bd) foreach (var sol in new[] { false, true })
                {
                    Ayar.model = d[0]; Ayar.KOZ[Kozmetik.TIP] = d[1] ?? t0; Ayar.solak = sol; root.GorunumDegisti(); ui.Kirlet(); string e = "de_" + DN_BOY[bo].x + "_" + (d[1] ?? d[0]) + (sol ? "_sol" : "_sag") + "_";
                    ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return DnCek(e + "oyna", 30);
                    ui.SekmeAc(Sekme.Soyunma); ui.KarakterAc(bo == 6 && d[0] == "oyuncak" ? UiKok.KAR_TIP : UiKok.KAR_TEN); yield return DnCek(e + "dolap", 40); if (bo != 6) continue;
                    ui.KarakterAc(UiKok.KAR_SIRT); yield return DnCek(e + "dolap_sirt", 40); ui.KarakterAc(UiKok.KAR_KIYAFET);
                    ui.VitrinOdak(Vitrin.TUTUS, "drive"); yield return DnCek(e + "tutus_fh", 40); ui.VitrinOdak(Vitrin.TUTUS, "bh_drive"); yield return DnCek(e + "tutus_bh", 40);
                    var vt = root.vitrin; ui.KarakterAc(UiKok.KAR_SEVINC);
                    foreach (var sv in new[] { "kollar", "robot", "helikopter" }) { vt.Sevinc(sv); vt.TestSevincT = .8f; yield return DnCek(e + "sevinc_" + sv, 20); } vt.TestSevincT = -1;
                    foreach (var su in new[] { .3f, .75f }) { Vitrin.TestSmacT = .35f + su / Match.JUMP_HIZ; vt.Sevinc("smac:yay"); yield return DnCek(e + "smac_" + (su < .5f ? "once" : "sonra"), 12); } Vitrin.TestSmacT = -1; vt.Sevinc(null);
                    ui.KarakterAc(UiKok.KAR_TIP); ui.SekmeAc(Sekme.Profil); yield return DnCek(e + "profil", 40);
                }
            }
            Ayar.model = m0; Ayar.solak = s0; Ayar.KOZ[Kozmetik.TIP] = t0; root.GorunumDegisti(); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(10);
        }
    }
}
