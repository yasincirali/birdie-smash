// Ekran turu: Çevrimiçi "Salon" (2026-12-27, UI/SalonEkran.cs). `ekran/kisa-salonboy-*` → `-bskip salonboy`, `salondil`, `salonkar` ve `salonvideo` aynı kalıpta.
//   · salonboy: sayfanın on altı hâli × on üç boy (tr) · salondil: Malayca dört boyda, öteki yedi dil iki boyda, ×2 yazı · salonkar: on karakter (sen ve rakip
//     olarak), solak, hareketi azalt, telefonun kendi pikselinde netlik (tek tur 45 dakikayı aşıyordu, üçe bölündü). Her karede UiKok.TasmaDenetimi; sonda "salon özet · N kare · M sorun".
//   · salonvideo: 402×874'ün iki katında dereceli → arama → rakip bulundu; figür ve ışıklar sabit adımla (yazılım çiziminin yavaşlığı görüntüye girmez).
// Ağ yok: hâller elle kurulur (UgsEsles/UgsAg alanları, örnek sıralama, örnek rakip kartı). Gerçek eşleşme burada ölçülmez.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        public static bool TaniSalon;   // rakip bulundu anı kendiliğinden ilerlemez, sıralama ağdan istenmez
        public void TaniSalonListe(List<UgsSira.Satir> l) { ugsListe = l; ugsListeYok = l == null; ugsListeYukleniyor = false; }
        public void TaniSalonGirdi(string g) { ugsGirdi = g; }
        public void TaniSalonHal(int sekme, bool sira, bool sezon) { onlineSekme = sekme; slSiraAcik = sira; slSezonAcik = sezon; if (slSeg != null) { slSeg[0].style.translate = new Translate(Length.Percent(sekme * 100), 0); SalonSekmeBoya(); } SalonYenile(); }
        public void TaniSalonBitir() { SalonBulunduBitir(); }
        // Video: geçişler kapalı, ışıklar ve bedenler verilen değerde. acik: rakip köşesinin ışığı, golge: karanlık beden, rakip: canlı figür, donme: arama ışıkları (sn), geri: kalan süre çubuğu
        public void TaniSalonAn(float acik, float golge, float donme, float geri)
        {
            var sifir = new List<TimeValue> { new TimeValue(0) }; foreach (var v in new VisualElement[] { slAcik, slGolge }) v.style.transitionDuration = sifir; slAcik.style.opacity = acik; slGolge.style.opacity = golge; slVs.style.transitionDuration = sifir;
            for (int i = 0; i < slIsik.childCount; i++) { slIsik[i].style.transitionDuration = sifir; slIsik[i].style.rotate = new Rotate(new Angle(24 * Mathf.Sin(donme * 1.5f + i * 1.6f), AngleUnit.Degree)); }
            var d = slEylem.Q(null, "salon-cubuk-dolu"); if (d != null) { d.style.transitionDuration = sifir; d.style.width = Length.Percent(geri * 100); }
        }
        public string TaniSalonOlcu() { return "sahne " + slSahne.layout.width.ToString("F0") + "x" + slSahne.layout.height.ToString("F0") + " · alt " + slSahne.parent[2].layout.height.ToString("F0") + " · ölçek " + (slOlcek / Mathf.Max(1, slSahne.layout.width)).ToString("F2") + " · pano " + slPano.resolvedStyle.visibility; }
    }

    public partial class EkranTuru
    {
        int saKare, saSorun; readonly System.Text.StringBuilder saSorunlu = new System.Text.StringBuilder();
        IEnumerator SaCek(UiKok ui, string ad, bool olc = false)
        {
            for (int q = 0; q < 90 && ui.TaniSalonGecis; q++) yield return null; yield return Bekle(2);   // giden sayfa kalksın (2027-01-01 çapraz geçiş)
            yield return Cek(ad); int n; rap.AppendLine(ui.TasmaDenetimi(ad, out n) + (olc ? " · " + ui.TaniSalonOlcu() : "")); saKare++; if (n > 0) { saSorun++; saSorunlu.Append(" " + ad + ":" + n); }
        }
        static void SaLig(int kupa, int mac) { Derece.Ben.kupa = kupa; Derece.Ben.mac = mac; Derece.Ben.enYuksekLig = mac >= Lig.YERLESTIRME ? Lig.LigNo(kupa) : -1; }
        static void SaTemiz(UiKok ui) { ui.TaniSalonBitir(); UgsEsles.hal = UgsEsles.Hal.Yok; UgsEsles.saniye = 0; UgsEsles.surum++; UgsAg.hal = UgsAg.Hal.Yok; UgsAg.kod = null; UgsAg.kodYanlis = false; UgsAg.surum++; UiKok.TaniAgYok = false; Online.dereceli = false; ui.TaniSalonGirdi(""); }
        static List<UgsSira.Satir> SaListe(int benim)
        {
            var l = new List<UgsSira.Satir>(); string[] ad = { "Deniz", "Mehmet Can", "ShuttleKing_2026", "Selin", "桜", "Robi" }; for (int i = 0; i < ad.Length; i++) l.Add(new UgsSira.Satir { sira = i + 1, ad = ad[i], kupa = 1720 - i * 160 }); l.Add(new UgsSira.Satir { sira = 42, ad = "Yasin", kupa = benim, ben = true }); return l;
        }
        static Oturum SaRakip(string model, string ad, int kupa, int sv, string sapka = null, bool solak = false)
        {
            var k = new OyuncuKarti { ad = ad, model = model, kupa = kupa, seviye = sv, solak = solak }; k.gorunus["forma"] = "f3"; if (sapka != null) k.gorunus[Kozmetik.SAPKA] = sapka;
            return new Oturum(7, new OyuncuKarti { ad = "Yasin" }) { rakip = OyuncuKarti.Oku(k.Yaz()) ?? k, durum = Oturum.Durum.Hazir };
        }
        static readonly string[] SA_HAL = { "dereceli", "yerlesme", "sampiyon", "sira", "sezon", "ara", "ara_bot", "bulunamadi", "oda", "oda_yaziyor", "oda_kod", "oda_hata", "arkadas", "bulundu", "bulundu_oda", "agyok" };
        void SaKur(UiKok ui, string hal, string rakipModel = "robot")
        {
            SaTemiz(ui); SaLig(912, 23); ui.TaniSalonListe(SaListe(912)); int sekme = hal.StartsWith("oda") ? 1 : hal == "arkadas" ? 2 : 0;
            if (hal == "yerlesme") { SaLig(0, 3); ui.TaniSalonListe(null); } else if (hal == "sampiyon") { SaLig(2150, 214); ui.TaniSalonListe(SaListe(2150)); }
            else if (hal == "ara" || hal == "ara_bot") { UgsEsles.hal = UgsEsles.Hal.Araniyor; UgsEsles.saniye = hal == "ara" ? 7 : 28; } else if (hal == "bulunamadi") UgsEsles.hal = UgsEsles.Hal.Bulunamadi;
            else if (hal == "oda_yaziyor") ui.TaniSalonGirdi("K7M"); else if (hal == "oda_kod") { UgsAg.hal = UgsAg.Hal.Bekliyor; UgsAg.kod = "K7M4QX"; } else if (hal == "oda_hata") { ui.TaniSalonGirdi("K7M4QX"); UgsAg.hal = UgsAg.Hal.Hata; UgsAg.kodYanlis = true; }
            else if (hal == "agyok") UiKok.TaniAgYok = true;
            Online.TurArkadas = hal == "arkadas" ? new List<Online.Arkadas> { new Online.Arkadas { id = "G:1", ad = "Deniz" }, new Online.Arkadas { id = "G:2", ad = "Mehmet Can" }, new Online.Arkadas { id = "G:3", ad = "Selin" } } : null;
            UgsEsles.surum++; UgsAg.surum++;
            if (hal == "bulundu" || hal == "bulundu_oda") { Online.dereceli = hal == "bulundu"; ui.TaniSalonHal(hal == "bulundu" ? 0 : 1, false, false); ui.SalonBulundu(SaRakip(rakipModel, rakipModel == "robot" ? "Robi" : "Deniz", 946, 14), null); }
            else ui.TaniSalonHal(sekme, hal == "sira", hal == "sezon");
        }
        IEnumerator SalonTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("salon: menü ya da afiş yok"); yield break; }
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            var af = root.afis; string d0 = Ayar.dil, m0 = Ayar.model; bool r0 = Ayar.reduce, an0 = Ayar.antrenman, so0 = Ayar.solak, der0 = Online.dereceli; int yw = Screen.width, yh = Screen.height, k0 = Derece.Ben.kupa, mc0 = Derece.Ben.mac, en0 = Derece.Ben.enYuksekLig, xp0 = Ayar.gear.eko.xp;
            Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Ayar.model = "oyuncak"; root.ModelDegisti(); Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; UiKok.TaniSalon = true; Ayar.gear.eko.xp = 0; for (int s = 1; s < 12; s++) Ayar.gear.eko.xp += Gear.SvEsik(s);
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); yield return Cek("sa_00_oyna"); ui.ArkadasAc(); yield return Bekle(20);
            if (kip == "salonvideo") yield return SaVideo(ui, af);
            else
            {
                if (kip != "salonkar") foreach (var dl in new[] { kip == "salonboy" ? "tr" : "ms" }) for (int i = 0; i < RB_AD.Length; i++)
                    {
                        if (dl == "ms" && i != 0 && i != 1 && i != 4 && i != 12) continue; yield return SaBoy(i); if (!saBoyOldu) continue; Ayar.dil = dl; yield return SaAc(ui);
                        foreach (var h in SA_HAL) { SaKur(ui, h); yield return Bekle(h.StartsWith("bulundu") ? 34 : 14); yield return SaCek(ui, "sa_" + RB_AD[i] + "_" + h + (dl == "tr" ? "" : "_" + dl), h == "dereceli" || h == "bulundu"); }
                    }
                // öteki diller: en küçük ve sıradan iPhone
                if (kip == "salondil") foreach (int i in new[] { 0, 3 })
                {
                    yield return SaBoy(i); foreach (var dl in new[] { "en", "da", "id", "ja", "ko", "th", "zh" }) { Ayar.dil = dl; yield return SaAc(ui); foreach (var h in new[] { "dereceli", "yerlesme", "sezon", "ara_bot", "oda", "oda_kod", "bulundu", "agyok" }) { SaKur(ui, h); yield return Bekle(14); yield return SaCek(ui, "sa_" + RB_AD[i] + "_" + h + "_" + dl); } }
                }
                // en büyük yazı
                if (kip == "salondil") foreach (int i in new[] { 0, 3 }) foreach (var dl in new[] { "tr", "en" }) { yield return SaBoy(i); Ayar.dil = dl; Ayar.yaziTest = 2; yield return SaAc(ui); foreach (var h in new[] { "dereceli", "ara_bot", "oda", "oda_kod", "arkadas", "bulundu", "agyok" }) { SaKur(ui, h); yield return Bekle(14); yield return SaCek(ui, "sa_" + RB_AD[i] + "_" + h + "_x2_" + dl); } Ayar.yaziTest = 0; }
                if (kip == "salonkar")
                {
                // her karakter: solda sen, sağda rakip olarak; en küçük, sıradan, en büyük iPhone
                Ayar.dil = "tr"; foreach (int i in new[] { 0, 6, 8 })
                {
                    yield return SaBoy(i); foreach (var m in OyuncuKarti.MODELLER) { Ayar.model = m; root.ModelDegisti(); yield return SaAc(ui); SaKur(ui, "dereceli"); yield return Bekle(24); yield return SaCek(ui, "sa_" + RB_AD[i] + "_ben_" + m); SaKur(ui, "bulundu", m); yield return Bekle(40); yield return SaCek(ui, "sa_" + RB_AD[i] + "_bulundu_" + m); }
                    Ayar.model = "oyuncak"; root.ModelDegisti();
                }
                yield return SaBoy(6); Ayar.solak = true; root.GorunumDegisti(); yield return SaAc(ui); foreach (var h in new[] { "dereceli", "bulundu" }) { SaKur(ui, h); yield return Bekle(30); yield return SaCek(ui, "sa_solak_" + h); } Ayar.solak = so0; root.GorunumDegisti();
                Ayar.reduce = true; yield return SaAc(ui); foreach (var h in new[] { "dereceli", "ara", "bulundu" }) { SaKur(ui, h); yield return Bekle(20); yield return SaCek(ui, "sa_azalt_" + h); } Ayar.reduce = r0;
                // telefonun kendi pikselinde: netlik
                Guvenli.ust = 186; Guvenli.alt = 102; yield return Boyut(1206, 2622); if (Screen.width == 1206) { yield return SaAc(ui); foreach (var h in new[] { "dereceli", "ara", "bulundu", "oda", "sezon" }) { SaKur(ui, h); yield return Bekle(24); yield return SaCek(ui, "sa_3x_" + h); } }
                }
            }
            rap.AppendLine("salon özet · " + saKare + " kare · " + saSorun + " sorun" + (saSorun > 0 ? " ·" + saSorunlu : ""));
            SaTemiz(ui); Online.TurArkadas = null; UiKok.TaniSalon = false; Online.dereceli = der0; SaLig(k0, mc0); Derece.Ben.enYuksekLig = en0; Ayar.gear.eko.xp = xp0; Ayar.dil = d0; Ayar.model = m0; Ayar.reduce = r0; Ayar.antrenman = an0; Ayar.solak = so0; af.TaniDt = -1; Guvenli.test = false; root.ModelDegisti(); yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
        bool saBoyOldu;
        IEnumerator SaBoy(int i) { var wh = RB_AD[i].Split('x'); int w = int.Parse(wh[0]), h = int.Parse(wh[1]); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(w, h); saBoyOldu = Screen.width == w && Screen.height == h; if (!saBoyOldu) rap.AppendLine("sa_" + RB_AD[i] + " pencere istenen boyda açılmadı, atlandı"); }
        IEnumerator SaAc(UiKok ui) { SaTemiz(ui); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(6); ui.OnlineSekmeAc(0); ui.ArkadasAc(); yield return Bekle(24); }
        // Video: 0–2,6 sn dereceli · 2,6–5,8 arama · 5,8–9,6 rakip bulundu (30 kare/sn). Sayaç gerçek akıştaki gibi saniyede bir artar.
        IEnumerator SaVideo(UiKok ui, Afis af)
        {
            Guvenli.ust = 124; Guvenli.alt = 68; yield return Boyut(804, 1748); if (Screen.width != 804) { rap.AppendLine("salon video: pencere açılmadı"); yield break; }
            foreach (var c in new[] { new[] { "oyuncak", "oyuncak_kadin" }, new[] { "hamambocegi", "robot" } })
            {
                Ayar.model = c[0]; root.ModelDegisti(); yield return SaAc(ui); SaKur(ui, "dereceli"); yield return Bekle(30); int asama = 0;
                for (int k = 0; k < 288; k++)
                {
                    float t = k / 30f; if (asama == 0 && t >= 2.6f) { asama = 1; SaKur(ui, "ara"); UgsEsles.saniye = 0; UgsEsles.surum++; yield return Bekle(2); }
                    if (asama == 1) { int sn = (int)(t - 2.6f); if (sn != UgsEsles.saniye) { UgsEsles.saniye = sn; UgsEsles.surum++; float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < .25f) yield return null; } }
                    if (asama == 1 && t >= 5.8f) { asama = 2; SaTemiz(ui); SaLig(912, 23); Online.dereceli = true; ui.SalonBulundu(SaRakip(c[1] == "oyuncak_kadin" ? "oyuncak" : c[1], c[1] == "robot" ? "Robi" : "Deniz", 946, 14), null); yield return Bekle(3); }
                    float b = asama == 2 ? Mathf.Clamp01((t - 5.8f) / .28f) : 0, a = asama == 0 ? .3f : asama == 1 ? .3f * (1 - Mathf.Clamp01((t - 2.6f) / .28f)) : b; ui.TaniSalonAn(a, asama == 2 ? 1 - b : 1, t, asama == 2 ? 1 - Mathf.Clamp01((t - 5.8f) / 2.6f) : 1);
                    af.TaniDt = 0; af.TaniAdim(1 / 30f); yield return null; yield return new WaitForEndOfFrame(); var tx = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; tx.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); File.WriteAllBytes(Path.Combine(dir, "sv_" + c[0] + "_" + k.ToString("000") + ".jpg"), tx.EncodeToJPG(92)); Destroy(tx); saKare++;
                }
                af.TaniDt = -1;
            }
        }
    }
}
