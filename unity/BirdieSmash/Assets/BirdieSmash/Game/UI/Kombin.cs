// Dolap › Kombinler, Rastgele ve alt satın alma çubuğu (2026-10-31, Ar-Ge "Usta modu ve Dolap" K2 + K4; yasin "ilerle ve
// devam et"). Araştırma (Fortnite dolap ön ayarları, Brawl Stars/Tennis Clash görünüm ekranları): oyuncu görünüşünü bir kez
// kurar, sonra parça parça değil bütün olarak değiştirir; "hepsini al" ve rastgele, deneme-alma döngüsünü kısaltır.
//   · Kombin: üç yuva. Boş yuvaya dokunmak şu anki görünüşü oraya yazar; dolu yuvaya dokunmak onu giyer. Giyilen yuvadan sonra
//     bir şey değiştirilirse "Kaydet" çıkar (yuvayı günceller). Yalnız görünüş: tip, saç, şapka, yüz, renkler, raketin
//     görünüşü, ayakkabının görünüşü. Ayakkabı modeli, kumaş, bant ve bileklik güç taşır (Atölye), kombine girmez.
//     Giyerken sahip olunmayan ya da seviyesi gelmemiş değer atlanır (kayıt bozulsa da kimse almadığı şeyi giymez).
//   · Rastgele: yalnız sahip olunan/açık değerlerden. Beden tipi ve ten bilerek dışarıda (kimlik; araştırma: oyuncu ten ve
//     bedenini rastgeleye bırakmak istemiyor).
//   · Denemeler kategoriler arasında kalır (eskiden kategori değişince siliniyordu); denenen her şey alttaki sabit çubukta
//     toplanır: tekse "<ad> · n Tüy ile al", birden çoksa "Hepsini al · toplam". Kilitli olan toplamın dışında, nedeni yazar.
//     Sayfanın içindeki deneme kartı bilgi ve "Denemeyi bırak" için kalır; satın alma düğmesi tek yerde (alt çubuk).
// Kayıt: tuytop_kombin (JSON dizi, 3 eleman; boş yuva null) + tuytop_kombin_aktif. Yeni anahtar; eski kayda dokunulmaz.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        const string KOMBIN_ANAHTAR = "tuytop_kombin", KOMBIN_AKTIF = "tuytop_kombin_aktif"; const int KOMBIN_SAY = 3;
        static readonly string[] KOMBIN_GOR = { "ten", "sac", "ayakkabi", "kaplama", "sort", "desen" };   // desen 2026-11-21
        static readonly string[] KOMBIN_RGOR = { "grip", "tel", "tel2", "desen", "kafa", "saft" };
        List<Dictionary<string, object>> kombinler; int kombinAktif = -1;
        VisualElement denemeCubuk;

        void KombinYukle()
        {
            if (kombinler != null) return; kombinler = new List<Dictionary<string, object>>();
            var l = Json.Parse(PlayerPrefs.GetString(KOMBIN_ANAHTAR, "")) as List<object>;
            for (int i = 0; i < KOMBIN_SAY; i++) kombinler.Add(l != null && i < l.Count ? Json.Obj(l[i]) : null);
            // Dolap'tan kaldırılan eşya kombinde varsayılana döner; yoksa giyince o yuva değişmez, kombin hiç "giyili" görünmezdi.
            foreach (var d in kombinler) if (d != null) foreach (var k in Kozmetik.KAT) if (Kozmetik.EmekliMi(k, Json.Str(d, "koz_" + k, null))) d["koz_" + k] = Kozmetik.Varsayilan(k);
            int a; kombinAktif = int.TryParse(PlayerPrefs.GetString(KOMBIN_AKTIF, "-1"), out a) && a >= 0 && a < KOMBIN_SAY && kombinler[a] != null ? a : -1;
        }
        void KombinYaz() { PlayerPrefs.SetString(KOMBIN_ANAHTAR, Json.Write(kombinler)); PlayerPrefs.SetString(KOMBIN_AKTIF, kombinAktif.ToString()); Ayar.KaydetSonra(); }
        // 2026-11-21 inceleme (fikir 12:06 #3): PlayerPrefs.Save her kombin dokunuşunda, gövde kurulumuyla aynı karede eşzamanlı
        // yazıyordu (TAKILMA YOK). Diğer ayarlar gibi gecikmeli; arka plana geçişte GameRoot zaten Save çağırıyor. Anahtarlar aynı.

        // Şu anki görünüşün anlık görüntüsü (yalnız görünüş alanları).
        static Dictionary<string, object> KombinSimdi()
        {
            var d = new Dictionary<string, object>();
            foreach (var k in Kozmetik.KAT) d["koz_" + k] = Ayar.KOZ[k];
            foreach (var k in KOMBIN_GOR) d["gor_" + k] = Ayar.GORUNUM[k];
            foreach (var k in KOMBIN_RGOR) d["rg_" + k] = Ayar.RGOR[k];
            d["ayk_gor"] = Ayar.AYK_GOR; d["renk"] = Ayar.gear.renk; return d;
        }
        // Şu an giyili kombin yuvası (yoksa -1); renk yerinde güncellenirken kombin satırı bayatlamasın diye önce/sonra karşılaştırılır.
        int KombinGiyiliNo() { KombinYukle(); var simdi = KombinSimdi(); for (int i = 0; i < KOMBIN_SAY; i++) if (KombinAyni(kombinler[i], simdi)) return i; return -1; }
        static bool KombinAyni(Dictionary<string, object> a, Dictionary<string, object> b)
        {
            if (a == null || b == null) return false;
            foreach (var kv in b) { object v; if (!a.TryGetValue(kv.Key, out v) || !(v is string) || (string)v != (string)kv.Value) return false; }
            return true;
        }
        // Giy: her alan yalnız sahipse / açıksa uygulanır (Kozmetik.Sahip, seviye, Gear.RenkAcik, ayakkabı sahipliği).
        void KombinGiy(Dictionary<string, object> d)
        {
            var gr = Ayar.gear; int sv = gr.Seviye(); string v;
            // 2026-12-22: bıyık ayrı kategori olmadan kaydedilmiş kombin; bıyık yeni alanına geçer, eskide olmayan alan "yok" sayılır
            if (!d.ContainsKey("koz_" + Kozmetik.BIYIK)) { string y0 = Json.Str(d, "koz_" + Kozmetik.YUZ, null), b0 = Kozmetik.Varsayilan(Kozmetik.BIYIK); if (Kozmetik.Tasi(ref y0, ref b0)) d["koz_" + Kozmetik.YUZ] = y0; d["koz_" + Kozmetik.BIYIK] = b0; }
            foreach (var k in Kozmetik.KAT) { v = Json.Str(d, "koz_" + k, null); if (v != null && (Kozmetik.Sahip(gr, k, v) || Ayar.KOZ[k] == v)) Ayar.KOZ[k] = v; }
            foreach (var k in KOMBIN_GOR) { v = Json.Str(d, "gor_" + k, null); var o = v != null ? Karakter.Oge(k, v) : null; if (o != null && o.id == v && o.sv <= sv) Ayar.GORUNUM[k] = v; }
            foreach (var k in KOMBIN_RGOR)
            {
                v = Json.Str(d, "rg_" + k, null); if (v == null) continue;
                bool gecerli = k == "desen" ? v == "tek" || v == "iki" : k == "kafa" ? System.Array.IndexOf(RaketSekil.SIRA, v) >= 0 : k == "saft" ? v == "model" || Vitrin.RAK_RENK.ContainsKey(v) : Vitrin.RAK_RENK.ContainsKey(v);
                if (gecerli) Ayar.RGOR[k] = v;
            }
            v = Json.Str(d, "ayk_gor", null); if (v != null && (v == "taban" || gr.Sahip("ayakkabi", v))) Ayar.AYK_GOR = v;
            v = Json.Str(d, "renk", null); if (v != null && gr.RenkAcik(v, Ayar.sampiyon)) gr.renk = v;
            KombinUygula();
        }
        void KombinUygula()
        {
            DenemeSil(); Ayar.GearHesap(); Ayar.KaydetSonra(); root.vitrin.Yenile(); kirli[(int)Sekme.Profil] = true; Degisti();
            SoyunmaGovdeKur(true);
        }

        // Rastgele: sahip olunan/açık değerlerden; beden tipi ve ten dışarıda.
        // 2026-11-30 inceleme (fikir 22:07 #3): Rastgele kaydedilmemiş görünüşü geri dönüşsüz eziyordu. Zarın ilk atışından önceki hâl
        // tutulur; görünüş son zarın sonucundayken satırda "Geri al" çipi durur (ardışık zarlarda taban değişmez, başka bir değişiklikte
        // çip kendiliğinden kalkar). Onay penceresi yok: sık ve geri alınabilir işlem (HIG).
        Dictionary<string, object> rastgeleOnce, rastgeleSonra; int rastgeleOnceAktif = -1;
        void KombinRastgele()
        {
            var gr = Ayar.gear; int sv = gr.Seviye();
            var once = KombinSimdi(); if (rastgeleOnce == null || !KombinAyni(rastgeleSonra, once)) { rastgeleOnce = once; rastgeleOnceAktif = kombinAktif; }
            foreach (var k in Kozmetik.KAT)
            {
                if (k == Kozmetik.TIP || (k == Kozmetik.SAC && !Ayar.VaryantGorunur)) continue;
                var l = new List<string>(); foreach (var o in Kozmetik.Liste(k)) if (Kozmetik.Sahip(gr, k, o.id) || Ayar.KOZ[k] == o.id) l.Add(o.id);
                if (l.Count > 0) Ayar.KOZ[k] = l[Random.Range(0, l.Count)];
            }
            foreach (var k in new[] { "sac", "sort", "kaplama" })
            {
                var l = new List<string>(); foreach (var o in Karakter.Gorunum(k)) if (o.sv <= sv) l.Add(o.id);
                if (l.Count > 0) Ayar.GORUNUM[k] = l[Random.Range(0, l.Count)];
            }
            var rl = new List<string>(); foreach (var m in Gear.RENK.Values) if (gr.RenkAcik(m.id, Ayar.sampiyon)) rl.Add(m.id);
            if (rl.Count > 0) gr.renk = rl[Random.Range(0, rl.Count)];
            foreach (var k in new[] { "grip", "tel" }) Ayar.RGOR[k] = Vitrin.RAK_SIRA[Random.Range(0, Vitrin.RAK_SIRA.Length)];
            kombinAktif = -1; KombinYaz(); Tik(); rastgeleSonra = KombinSimdi(); KombinUygula();
            // 2026-11-23 inceleme (fikir 07:06 #5): Rastgele bir zar gibi kullanılır, sonuç tek karede beliriyordu. Kayıtlı kombini
            // giyişle aynı an: vitrin parlar + giyilen parça sesi ("kaydir", Dolap 22 Kas kalıbı). Hareketi azaltta yalnız ses.
            root.sfx.UiSes("kaydir");
            if (!Ayar.reduce && root.vitrin != null && root.vitrin.gameObject.activeSelf) root.vitrin.Parlat("forma");
        }

        // 2026-11-21 inceleme (fikir 12:06 #2): kaydet/giy anında yalnız ses vardı, hangi yuvaya yazıldığı alt yazıdan okunuyordu.
        // Yeniden kurulan çip bir kez 1,15 → 1 (0,18 sn, yalnız scale; Atölye bölmesiyle aynı kalıp), giyişte vitrin parlar.
        // Hareketi azaltta ikisi de yok. Yerleşim değişmez, ayırma yalnız tek zamanlayıcı.
        int kombinPop = -1;
        void KombinPopAni(VisualElement d)
        {
            if (Ayar.reduce) return;
            d.AddToClassList("kombin-cip--pop"); d.AddToClassList("kombin-cip--yeni");
            d.schedule.Execute(() => d.RemoveFromClassList("kombin-cip--yeni")).StartingIn(33);
            d.schedule.Execute(() => d.RemoveFromClassList("kombin-cip--pop")).StartingIn(260);
        }
        // Kombin satırı: gövdenin başında (Raket kategorisi hariç; orada parça rayı başta). Yuvalar 44 pt çip, seçili ✓ + "Giyili".
        // 2026-11-23 inceleme (fikir 07:06 #4): kaydet/güncelle görünüşü değiştirmez ama bütün Dolap gövdesini (KarakterGovde + tüm
        // ızgaralar) yeniden kuruyordu; pop + Yukselt sesiyle aynı karede takılma ve kaydırma zıplaması. Satır artık kendi kabında,
        // kaydet/güncelle yalnız onu kurar (Kariyer TurAltKur kalıbı). Giy/Rastgele tam kurulum kalır: her ızgaranın seçimi değişir.
        VisualElement kombinKab; bool kombinYerine;
        void KombinSatir(VisualElement c)
        {
            kombinKab = new VisualElement(); kombinKab.pickingMode = PickingMode.Ignore; c.Add(kombinKab); KombinSatirKur();
        }
        void KombinSatirKur()
        {
            var c = kombinKab; c.Clear();
            KombinYukle(); var simdi = KombinSimdi();
            int giyili = -1; for (int i = 0; i < KOMBIN_SAY; i++) if (KombinAyni(kombinler[i], simdi)) { giyili = i; break; }
            // 2026-12-05 inceleme (fikir 22:10 #2): "Yerine kaydet" modunda dokunuş bir kombinin üstüne yazar (geri alma yok);
            // durum 12 pt çip alt satırında kalıyordu. Başlık soruya döner; koşul aşağıdaki mod düğmesininkiyle aynı.
            bool yerineMod = kombinYerine && giyili < 0 && kombinler[0] != null && kombinler[1] != null && kombinler[2] != null;
            c.Add(Grup(yerineMod ? L.T("Hangi kombinin yerine?") : L.T("Kombinler")));
            var s = Satir("secim"); s.AddToClassList("kombin-satir"); c.Add(s);
            // 2026-11-13 inceleme (fikir 02:05 #6, r161): yeni oyuncuda üç "Boş · kaydet" yuvası eşya ızgarasını ekranın son %15'ine
            // itiyordu. Hiç kayıt yokken tek çip "Bu görünüşü kaydet" (1. yuvaya yazar) + Rastgele; ilk kayıttan sonra üç yuva (K2 korunur).
            bool hicYok = true; for (int i = 0; i < KOMBIN_SAY; i++) if (kombinler[i] != null) { hicYok = false; break; }
            if (hicYok)
            {
                var kd = Cip(L.T("Bu görünüşü kaydet"), false, () => { kombinler[0] = KombinSimdi(); kombinAktif = 0; kombinPop = 0; KombinYaz(); root.sfx.Yukselt(); KombinSatirKur(); }, null, true);
                kd.AddToClassList("kombin-cip"); kd.AddToClassList(SES_AL); s.Add(kd);
                Erisim.Etiket(kd, L.T("Bu görünüşü kaydet") + ", " + L.T("Kombin {0}", 1), "dugme");
            }
            for (int i = 0; i < KOMBIN_SAY && !hicYok; i++)
            {
                int ii = i; bool dolu = kombinler[i] != null, on = giyili == i;
                string ad = L.T("Kombin {0}", i + 1), alt = !dolu ? L.T("Boş · kaydet") : on ? L.T("Giyili") : L.T("Giy");
                if (yerineMod && dolu) alt = L.T("Yerine kaydet");
                var d = Cip(ad, on, () =>
                {
                    if (yerineMod) { kombinYerine = false; kombinler[ii] = KombinSimdi(); kombinAktif = ii; kombinPop = ii; KombinYaz(); root.sfx.Yukselt(); KombinSatirKur(); return; }
                    if (kombinler[ii] == null) { kombinler[ii] = KombinSimdi(); kombinAktif = ii; kombinPop = ii; KombinYaz(); root.sfx.Yukselt(); KombinSatirKur(); }
                    else { kombinAktif = ii; kombinPop = ii; KombinYaz(); KombinGiy(kombinler[ii]); if (!Ayar.reduce && root.vitrin != null && root.vitrin.gameObject.activeSelf) root.vitrin.Parlat("forma"); }   // Tik Cip'in içinde (çift titreşimdi)
                }, alt); if (yerineMod || !dolu) d.AddToClassList(SES_AL);
                d.AddToClassList("dar-cip"); d.AddToClassList("kombin-cip"); Sigdir(d); s.Add(d);
                if (ii == kombinPop) KombinPopAni(d);
            }
            kombinPop = -1;
            var r = Cip(L.T("Rastgele"), false, KombinRastgele); r.AddToClassList("dar-cip"); r.AddToClassList("kombin-cip"); Sigdir(r); s.Add(r);
            // 2026-11-06: alt satır "sahip olduklarından" dar çipte dört satıra bölünüp hece ortasından kırılıyordu (r124); bilgi
            // ekran okuyucu etiketinde kalır, görsel çip tek kelime (komşu Kombin çipleriyle aynı yükseklik)
            Erisim.Etiket(r, L.T("Rastgele") + ", " + L.T("sahip olduklarından"), "dugme");
            if (rastgeleOnce != null && KombinAyni(rastgeleSonra, simdi))
            {
                var ga = Cip(L.T("Geri al"), false, () => { var o = rastgeleOnce; rastgeleOnce = null; kombinAktif = rastgeleOnceAktif; KombinYaz(); KombinGiy(o); });
                ga.AddToClassList("dar-cip"); ga.AddToClassList("kombin-cip"); Sigdir(ga); s.Add(ga);
                // 2026-12-01 inceleme (fikir 17:06 #4): beşinci çip ikinci satıra inip ızgarayı ~52 pt itiyordu, art arda Rastgele'de
                // parmak altındaki içerik zıplıyordu. Beş çip tek satırda (USS %17); büyük yazıda %40 sarma kuralı kazanır.
                s.EnableInClassList("kombin-satir--bes", !hicYok);
                Erisim.Etiket(ga, L.T("Geri al") + ", " + L.T("Rastgeleden önceki görünüş"), "dugme");
            }
            else rastgeleOnce = null;
            // Giyilen yuvadan sonra bir şey değişti: o yuvayı güncellemek tek dokunuş (yazıyla söylenir, sessizce yazılmaz).
            if (giyili < 0 && kombinAktif >= 0 && kombinler[kombinAktif] != null)
            {
                int a = kombinAktif;
                c.Add(Sesli(Dugme(L.T("Kombin {0}'i bu görünüşle güncelle", a + 1), () => { kombinler[a] = KombinSimdi(); KombinYaz(); root.sfx.Yukselt(); KombinSatirKur(); }, "kombin-kaydet", null, 14), SES_AL));
            }
            // 2026-11-27 inceleme (fikir 07:06 #6): üç yuva doluyken Rastgele ya da elle kurulan görünüş kaydedilemiyordu (yuvalar yalnız
            // "Giy", giymek yeni görünüşü siliyordu). Tek satır yuvaları "Yerine kaydet" moduna alır; ikinci dokunuş yazar, satır
            // "Vazgeç" olur. Diyalog yok (§6), sonuç yuvanın pop'u ve sesiyle görünür.
            else if (giyili < 0 && !hicYok && kombinler[0] != null && kombinler[1] != null && kombinler[2] != null)
                c.Add(Dugme(kombinYerine ? L.T("Vazgeç") : L.T("Bu görünüşü kaydet") + " ›", () => { kombinYerine = !kombinYerine; KombinSatirKur(); }, "kombin-kaydet", null, 14));
            else kombinYerine = false;
        }

        // ---- Denemeler ve alt çubuk ----
        struct Denenen { public string kat, id, ad; public int fiyat, sv; public ModelDurum du; }
        List<Denenen> Denenenler()
        {
            var vt = root.vitrin; var gr = Ayar.gear; var l = new List<Denenen>();
            foreach (var k in Kozmetik.KAT) DenenenKoz(l, k, vt.DeneAl(k));
            GearModel m; if (vt.deneAyk != null && Gear.GEAR["ayakkabi"].TryGetValue(vt.deneAyk, out m))
            {
                var du = gr.Durum("ayakkabi", vt.deneAyk);
                if (du != ModelDurum.Secili && du != ModelDurum.Acik) l.Add(new Denenen { kat = "ayakkabi", id = vt.deneAyk, ad = m.ad, fiyat = m.fiyat, sv = m.sv, du = du });
            }
            return l;
        }
        // 2026-11-02: yerel fonksiyondu; Unity'siz mono (mcs) derlemesi yerel fonksiyonu ayrıştıramadığı için metot oldu, davranış aynı.
        static void DenenenKoz(List<Denenen> l, string kat, string id)
        {
            if (id == null) return; var o = Kozmetik.Oge(kat, id); var du = Kozmetik.Durum(Ayar.gear, kat, id, Ayar.KOZ[kat]);
            if (du == ModelDurum.Secili || du == ModelDurum.Acik) return; l.Add(new Denenen { kat = kat, id = id, ad = o.ad, fiyat = o.fiyat, sv = o.sv, du = du });
        }
        static bool UstSinif(VisualElement e, string c) { for (var p = e; p != null; p = p.parent) if (p.ClassListContains(c)) return true; return false; }
        // Sabit alt çubuk (K4): kaydırma alanının altında, gövde kayarken yerinde durur. Deneme yoksa gizli.
        void DenemeCubukKur()
        {
            if (denemeCubuk == null) return; denemeCubuk.Clear();
            var l = Denenenler(); denemeCubuk.style.display = l.Count == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            // 2026-12-24 (r1072, 320×568): şerit açılınca çekmecenin içeriği sıfıra iniyor, şerit alt çubuğun altına giriyor, "Bırak"
            // görünmüyordu. Şerit varken Dolap kökü dolap--deneme taşır: kısa ekranda vitrin küçülür, şerit tek satırlık sıkı düzene geçer.
            if (dolapKok != null) dolapKok.EnableInClassList("dolap--deneme", l.Count > 0);
            if (l.Count == 0) return;   // İncele'de çekmeceyle birlikte gizlenir (2026-11-20)
            int top = 0, alinir = 0, enAzSv = 99; var adlar = new List<string>(); var kilitli = new List<string>();
            foreach (var d in l) { adlar.Add(L.T(d.ad)); if (d.du == ModelDurum.Kilitli) { kilitli.Add(L.T("{0}: Sv {1} gerekli", L.T(d.ad), d.sv)); enAzSv = Mathf.Min(enAzSv, d.sv); } else { top += d.fiyat; alinir++; } }
            // 2026-11-13 inceleme (fikir 02:05 #7, r161 yazi_tasma): "Wizard hat: Lv 10 needed" düğmenin alt satırında iki satıra sarıp
            // yarıya kırpılıyordu; ad zaten kartta, vitrinde ve "Deneniyor" satırında. Tek eşyada yalnız seviye, birden çokta sayı + en küçük seviye.
            string kilitNot = kilitli.Count == 0 ? null : kilitli.Count == 1 ? L.T("Sv {0} ile açılır", enAzSv) : L.T("{0} eşya · Sv {1} ile açılır", kilitli.Count, enAzSv);
            // r101: çubuk 3 satırdı (başlık, kilit notu, düğmeler), gövdeye ~60 pt kalıyordu; tek satır: ne denendiği ve durumu
            // birincil düğmenin alt satırında (ekran okuyucu etiketi ikisini birlikte okur).
            var s = Satir("arali"); s.AddToClassList("deneme-cubuk-dugmeler"); denemeCubuk.Add(s);
            string ne = L.T("Deneniyor: {0}", string.Join(", ", adlar));
            // 2026-12-25 (r1089): kısa ekranda ve büyük yazıda "Büyücü şapkası · 550 Tüy ile al" üç satıra sarıp şeridi alt çubuğun
            // altına itiyordu. Orada ad düğmeden düşer (ad listenin başlığında ve vitrinde; ekran okuyucu alt satırla okur).
            bool sikis = UstSinif(denemeCubuk, "kisa") || UstSinif(denemeCubuk, "buyuk-yazi");
            string cta = alinir == 1 && l.Count == 1 ? (sikis ? L.T("Al · {0} Tüy", top) : L.T("{0} · {1} Tüy ile al", L.T(l[0].ad), top)) : L.T("Hepsini al · {0} Tüy", top);
            int eksik = top - Ayar.gear.eko.tuy, gucTop = 0; foreach (var d in l) if (d.du != ModelDurum.Kilitli && Hedef.ModelYuva(d.kat)) gucTop += d.fiyat;
            bool gucAz = gucTop > 0 && gucTop - Ayar.gear.eko.GucTuy > eksik; if (gucAz) eksik = gucTop - Ayar.gear.eko.GucTuy;   // 2026-12-31: ayakkabı ekipmandır, paketten gelen Tüy geçmez
            string eksikYazi = gucAz ? GucEksik(eksik) : L.T("{0} Tüy daha gerekli", eksik); Denenen tek = default(Denenen); foreach (var d in l) if (d.du != ModelDurum.Kilitli) tek = d;
            // r100: hepsi kilitliyken "Hepsini al · 0 Tüy" yazıyordu; artık ne zaman açılacağını söyler.
            // 2026-11-02 hedef eşya: Tüy yetmeyen tek eşya denenirken pasif düğme yerine "Hedef yap" (birden çok eşyada pasif kalır:
            // hedef tektir, hangisi olduğu belirsiz olurdu).
            // 2026-11-30 inceleme (fikir 02:06 #4, r330): hepsi kilitliyken çubuğun üçte ikisi dokunulamayan "Henüz alınamaz" kutusuydu
            // (çıkmaz sokak). Artık düğme taklidi yok: ne zaman açılacağını söyleyen düz satır, yanında tek eylem Bırak.
            VisualElement al = alinir == 0 ? Yazi(kilitNot ?? L.T("Sv {0}'da açılır · seviye atladıkça", enAzSv), 14, "deneme-kilit-not")
                : eksik > 0 && alinir == 1 ? HedefDugme(tek.kat, tek.id, eksik, ne + " · " + eksikYazi, DenemeCubukKur)
                : eksik > 0 ? Pasif(cta, ne + " · " + eksikYazi)
                : Sesli(Dugme(cta, () => DenemeHepsiniAl(), "dugme--birincil", kilitNot != null ? ne + " · " + kilitNot : ne, 16), SES_AL);   // 2026-11-29 (fikir 22:06 #4, §10.3): 15 basamak dışıydı; tek birincil eylem 16
            al.AddToClassList("deneme-cubuk-al"); s.Add(al);
            var b = Dugme(L.T("Bırak"), () => { DenemeSil(); root.vitrin.Yenile(); Tik(); SoyunmaGovdeKur(true); }, "deneme-birak", null, 14); s.Add(b);
        }
        // Hedef eşya (2026-11-02, Core/Hedef): Tüy yetmeyince "n Tüy daha gerekli" pasif düğmesi oyuncuya yapacak bir şey
        // bırakmıyordu; şimdi eşyayı hedef yapar, maç sonu kartı ilerlemeyi gösterir. Zaten hedefse düğme durum söyler (pasif).
        // Seviye kilitli eşyada çağrılmaz (çağıranlar Kilitli dalını önce ayırır; Ayar.HedefBilgi yine de geçersiz sayar).
        VisualElement HedefDugme(string kat, string id, int eksik, string alt, System.Action yenile)
        {
            // 2026-11-07 (GD6): "≈ N maç" son 5 maçın Tüy ortalamasıyla; 3 maçtan az veri varsa yazılmaz
            int mt = Hedef.MacTahmini(eksik, PlayerPrefs.GetString(Hedef.SON_ANAHTAR, "")); string ms = mt > 0 ? " · " + L.T("≈ {0} maç", mt) : "";
            if (Ayar.HedefMi(kat, id))
            {
                // 2026-12-24 "Eksiği tamamla" (ReklamYerleri.cs): eksik EKSIK_ESIK'ten azsa pasif hedef kartının kendisi reklam düğmesi olur
                // ("Hedefin · N Tüy kaldı" / "Reklam izle, +40 Tüy"). Ayrı satır deneme çubuğunu uzatıp sekme çubuğunun altına itiyordu (tur r1027).
                var eb = EksikDugme(eksik, yenile, L.T("Hedefin · {0} Tüy kaldı", eksik) + ms); if (eb != null) return eb;
                return Pasif(L.T("Hedefin · {0} Tüy kaldı", eksik) + ms, L.T("Maç sonunda ne kadar yaklaştığını görürsün"));
            }
            return Dugme(L.T("Hedef yap") + ms, () => { Ayar.HedefYaz(kat, id); if (yenile != null) yenile(); }, "dugme--hedef", alt, 15);
        }
        // Maç sonu "Hedefin hazır" (Hud): ekipman modeli kendi yuva sayfasında, kozmetik ve ayakkabı Dolap'ta deneniyor olarak
        // açılır; alt çubuk "… Tüy ile al" der. Satın alma yine oyuncunun dokunuşuyla.
        public void HedefeGit(string kat, string id)
        {
            if (kat != "ayakkabi" && Gear.YuvaOf(kat) != null) { YuvaAc(kat); return; }
            if (gez.sekme != Sekme.Soyunma) SekmeAc(Sekme.Soyunma);
            root.vitrin.DeneYaz(kat, id); root.vitrin.Yenile(); SoyunmaGovdeKur(false);
        }
        void DenemeHepsiniAl()
        {
            var gr = Ayar.gear; bool biri = false;
            foreach (var d in Denenenler())
            {
                if (d.du == ModelDurum.Kilitli) continue;
                bool ok = d.kat == "ayakkabi" ? gr.Al("ayakkabi", d.id) : Kozmetik.Al(gr, d.kat, d.id, Ayar.KOZ[d.kat]);
                if (!ok) continue; biri = true;
                if (d.kat == "ayakkabi") { gr.Sec("ayakkabi", d.id); root.vitrin.deneAyk = null; Ayar.GearHesap(); }
                else { Ayar.KOZ[d.kat] = d.id; root.vitrin.DeneYaz(d.kat, null); }
            }
            if (!biri) return;
            // 2026-11-19 inceleme (fikir 17:07 #4, TAKILMA YOK): kutlama karesinde Dolap gövdesi iki kez (Degisti açık sekmeyi zaten
            // kuruyor), üst çubuk iki kez kuruluyor ve PlayerPrefs.Save eşzamanlı yazılıyordu. Şimdi gövde ve üst çubuk birer kez (alt
            // sayfa açıksa Degisti sekmeyi kurmaz, o zaman gövde ayrıca); tam kayıt bir sonraki karede. 2026-12-05 düzeltme (fikir 07:09
            // #1/#6): bu yorum "diske bir sonraki karede" diyordu ama her alım EkoYaz'dan ayrıca senkron Save ödüyordu; artık alımlar
            // bu karenin sonunda tek Save ile iner (PrefsKayit.Set + GameRoot.LateUpdate). Dokunuş titreşimi "Hepsini al" düğmesinden (Tik), burada yalnız alım sesi.
            root.sfx.Yukselt(); root.vitrin.Yenile(); kirli[(int)Sekme.Profil] = true; Degisti(); if (gez.Ust != null) SoyunmaGovdeKur(true); AlimAni();
            var sk = sekmeKok[(int)gez.sekme]; if (sk != null && sk.panel != null) sk.schedule.Execute(() => Ayar.Kaydet()).StartingIn(0); else Ayar.Kaydet();
        }
    }
}
