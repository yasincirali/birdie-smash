// Tüy dükkânı sayfası (2026-11-01, yasin: "tüy aldırma ya da IAP altyapısı"; karar kartı: önce iCloud). Üst çubuktaki Tüy
// hapına dokununca açılır (tam sayfa, Geri ile kapanır). Dürüst dükkân kuralları (ekonomi tasarımı §4): rastgele sandık
// yok, geri sayım yok, "son şans" yok; her kartta ne kadar Tüy geldiği ve mağazanın gerçek fiyatı. Bonus yüzdesi yazıyla
// ("+%17 fazla"), yalnız renkle değil. Fiyat mağazadan gelmediyse kart "şu an satın alınamıyor" der, fiyat uydurmaz.
// Altta: iCloud durumu (yedekleniyor mu) ve App Store'un istediği "Satın alımları geri yükle".
// 2026-11-12 inceleme turu (fikir 02:05, dükkân): hedef satırı + "Hedefine yeter", eş hizalı kartlar ve paket demeti, arka planda
// erken başlatma + "Fiyat alınıyor…", tek hata kartı + "Yeniden dene", satın alınan karttan cüzdana tüy uçuşu.
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        const string GERI_YUKLE = "~geri";   // dukkanAlinan: sonuç notunun yeri (paket id, Reklamsız ya da geri yükleme)
        bool dukkanDinliyor, magazaIsitma; string dukkanNot, dukkanAlinan; bool dukkanHedefHazir, dukkanReklamsizYeni; int dukkanUcusOnce = -1; float dukkanY; ScrollView dukkanSv;

        // 2026-12-20 bekleme anı (Bekleme.cs): fiyat beklerken düğmede yazı yerine dönen tüy; ekran okuyucu "Fiyat alınıyor…" duyar.
        VisualElement FiyatBekle()
        {
            var d = Pasif(L.T("Fiyat alınıyor…")); var ic = d.Q<VisualElement>(null, "dugme-ic"); var y = d.Q<Label>(null, "dugme-yazi");
            if (ic != null && y != null) { y.style.display = DisplayStyle.None; ic.style.alignItems = Align.Center; ic.Add(TuyDon(Mathf.Round(22 * Mathf.Min(K, 1.35f)))); }
            return d;
        }
        public void DukkanAc() { Olcum.Dukkan(Olcum.D_ACILDI, "nereden", Olcum.AcikEkran ?? "yok", "durum", Magaza.O.durum.ToString()); Olcum.Huni("ilk_dukkan"); dukkanGorulen.Clear();
            var once = gez.sekme; dukkanY = 0; Magaza.O.Baslat(); gez.Ac(Gezinti.DUKKAN); Uygula(once, true); }
        // Ölçüm: bu açılışta kartı çizilen paketler (sayfa durum değişince yeniden kurulur; her paket açılış başına bir kez).
        readonly System.Collections.Generic.HashSet<string> dukkanGorulen = new System.Collections.Generic.HashSet<string>();

        // 2026-11-12 inceleme (fikir 02:05 #3a): mağaza yalnız dükkân ilk açılınca başlıyordu; oyuncu önce beş "Satın alınamıyor",
        // birkaç saniye sonra baştan kurulan sayfa görüyordu. Maçtan menüye dönüşte, menüde 8 sn kalınırsa arka planda başlar
        // (soğuk açılışta ve maçta değil; Baslat tekrar çağrılırsa bir şey yapmaz, Hata'da yeniden dener).
        void MagazaOnIsit()
        {
            if (magazaIsitma || Magaza.O.durum != Magaza.Durum.Kapali || kok == null) return; magazaIsitma = true;
            kok.schedule.Execute(() => { magazaIsitma = false; if (root.ekran == Ekran.Menu) Magaza.O.Baslat(); }).StartingIn(8000);
        }

        // 2026-11-12 inceleme (#3c): mağaza durumu her değiştiğinde sayfa baştan kuruluyordu, kaydırma başa dönüyordu. Sayfa yine
        // yeniden kurulur (tek yol, durum dalları basit kalır) ama kaydırma konumu korunur.
        void DukkanYenile()
        {
            if (gez.Ust != Gezinti.DUKKAN) return;
            dukkanY = dukkanSv != null ? dukkanSv.scrollOffset.y : 0; SayfaKur(Gezinti.DUKKAN);
        }

        void DukkanDinle()
        {
            if (dukkanDinliyor) return; dukkanDinliyor = true;
            Magaza.O.Degisti += DukkanYenile;
            Magaza.O.ReklamsizBitti += () => { dukkanNot = L.T("Reklamsız açık: menüdeki reklam şeridi kalktı."); root.sfx.UiSes("odul"); Yerel.Hap("win"); dukkanReklamsizYeni = true; DukkanYenile(); };
            Magaza.O.Bitti += n =>
            {
                dukkanNot = n > 0 ? L.T("{0} Tüy cüzdanında.", UiKok.Sayi(n)) : L.T("Satın alma tamamlanmadı, ücret alınmadı.");
                // 2026-11-23 inceleme (fikir 12:06 #4): alım hedef eşyayı karşılayınca hedef satırı kalkıyor, parayı verme nedeni hiç
                // anılmıyordu; oyuncu eşyayı Dolap/Atölye'de kendisi arıyordu. Bu alım eksiği kapattıysa not hedefi söyler ve tek
                // birincil düğme hedefin sayfasını açar (HedefeGit, maç sonu "Hedefin hazır" yolu). Eşyayı oyuncu orada görüp kendisi alır.
                var hd = Ayar.HedefBilgi(); int tuyS = Hedef.Cuzdan(Ayar.gear, hd.model);
                dukkanHedefHazir = n > 0 && hd.gecerli && !hd.model && Hedef.Kalan(hd.fiyat, tuyS) == 0 && Hedef.Kalan(hd.fiyat, tuyS - n) > 0;
                if (dukkanHedefHazir) dukkanNot = L.T("Hedefin {0} için Tüy'ün yetiyor.", L.T(hd.ad));
                if (n > 0)
                {
                    root.sfx.UiSes("odul"); Yerel.Hap("win");   // 2026-11-22: ödül anı üç notalı "odul" sesi (tek bip yerine)
                    ustKirli = true;   // 2026-11-23 inceleme (fikir 12:06 #1): 22 Kas'ta yorumun içine düşmüştü, üst şerit eski Tüy'ü gösteriyordu
                    // 2026-11-12 inceleme (#5): tüyler satın alınan karttan cüzdan rakamına uçar, rakam sayar. Üst şerit menüye
                    // dönünce aynı artışı ikinci kez uçurmasın diye gösterilen değer burada güncellenir.
                    if (gez.Ust == Gezinti.DUKKAN && !Ayar.reduce) dukkanUcusOnce = Mathf.Max(0, Ayar.gear.eko.tuy - n);
                    gosterilenTuy = Ayar.gear.eko.tuy;
                }
                DukkanYenile();
            };
        }

        // Paket büyüklüğü görselde (2026-11-12 inceleme, #2b): dört pakette aynı tek tüy vardı, 1.000 ile 20.000 yalnız rakamla
        // ayrılıyordu. Paketin sırası kadar tüy hafif yelpaze (aynı ikon, yeni varlık yok); büyüklük süs değil, anlam.
        // 2026-12-02 inceleme (fikir 02:05 #1, r331 ×2 dükkân): Ikon() tüyü yazı ölçeğiyle (en çok 1,6) büyütüyordu, kap ve kaydırma
        // sabitti; ×2'de 42 px tüy 26 px kaptan taşıp paket rakamının üstüne biniyordu. Kap ve kaydırma aynı ölçekle; normalde s = 1.
        // 2026-12-03: b = paket kartındaki büyük demet (sahne karosu); ikon, kap ve kaydırma aynı çarpanla.
        VisualElement Demet(int n, float b = 1f)
        {
            float s = Mathf.Min(K, 1.6f) * b;
            var d = new VisualElement(); d.AddToClassList("dukkan-demet"); d.pickingMode = PickingMode.Ignore;
            d.style.width = Mathf.Round((26 + (n - 1) * 8) * s); d.style.height = Mathf.Round(34 * s);
            for (int i = 0; i < n; i++)
            {
                var f = Ikon(b > 1.2f ? Ikonlar.TuyBuyuk : Ikonlar.Tuy, 26 * b, ALTIN); f.pickingMode = PickingMode.Ignore; f.style.position = Position.Absolute;
                f.style.left = i * 8 * s; f.style.top = (4 + Mathf.Abs(i - (n - 1) * .5f) * 2) * s;
                f.style.rotate = new Rotate(new Angle((i - (n - 1) * .5f) * 14f, AngleUnit.Degree)); d.Add(f);
            }
            return d;
        }

        void DukkanKur(VisualElement p)
        {
            DukkanDinle();
            SayfaBasi(p, "Tüy dükkânı");
            var sv = Kaydirma(p); sv.AddToClassList("govde-kaydir"); var c = sv.contentContainer; c.AddToClassList("sekme-icerik");
            dukkanSv = sv; float y0 = dukkanY; dukkanY = 0;
            if (y0 > 0) { EventCallback<GeometryChangedEvent> yer = null; yer = e => { c.UnregisterCallback(yer); sv.scrollOffset = new Vector2(0, y0); }; c.RegisterCallback(yer); }
            int tuy = Ayar.gear.eko.tuy, ucusOnce = dukkanUcusOnce; dukkanUcusOnce = -1;
            // 2026-12-22 Konsept 03 faz 3 (konsept 05 "Tüy dükkânı"): cüzdan kartı bant gibi: sağda büyük altın tüy (süs), küçük limon
            // BÜYÜK "Tüy bakiyen" etiketi, dar italik büyük sayı, altında oynayarak kazanma yolu. Uçuş animasyonu aynı sayı öğesine iner.
            var ust = Kart("dukkan-cuzdan"); ust.AddToClassList("dukkan-cuzdan--k3"); c.Add(ust);
            var k3Tuy = Ikon(Ikonlar.TuyBuyuk, 96, ALTIN); k3Tuy.AddToClassList("k3-cuzdan-tuy"); k3Tuy.pickingMode = PickingMode.Ignore; ust.Add(k3Tuy);
            { var et = Yazi(Buyuk(L.T("Tüy bakiyen")), 12, "k3-etiket"); et.pickingMode = PickingMode.Ignore; ust.Add(et); }
            var cz = new VisualElement(); cz.AddToClassList("satir"); cz.pickingMode = PickingMode.Ignore; ust.Add(cz);
            // 2026-11-28 inceleme (fikir 12:06 #5): yedi yazı boyu (12/13/14/15/16/22/26) Profil/Arkadaş basamaklarına indi: 12 açıklama,
            // 14 paket adı/not, 16 başlık ve paket Tüy sayısı, 24 tek büyük sayı cüzdan (§7.2 tek odak, §10.3).
            var czIkon = Ikon(Ikonlar.Tuy, 24, ALTIN); czIkon.style.display = DisplayStyle.None; cz.Add(czIkon); var czSayi = Yazi(UiKok.Sayi(ucusOnce >= 0 ? ucusOnce : tuy), 44, "rakam"); czSayi.AddToClassList("k3-bakiye"); cz.Add(czSayi);   // 2026-12-22 Konsept 03: küçük tüy simgesi bandın büyük tüyünde; sayı 44 dar italik
            ust.Add(Yazi(L.T("Maç oynayarak Tüy kazanabilirsin."), 14, "k3-satir"));
            Erisim.Etiket(ust, L.T("Cüzdanında {0} Tüy", tuy), "metin");
            // 2026-11-12 inceleme (#1): satın almanın nedeni (Dolap/Atölye'deki hedef eşya) dükkânda görünmüyordu, oyuncu kafasında
            // hesap yapıyordu. Hedef varsa tek satır; "≈ N maç" aynı satırda oynayarak kazanma yolunu da gösterir (baskı yok).
            var hd = Ayar.HedefBilgi(); int eksik = hd.gecerli ? Hedef.Kalan(hd.fiyat, Hedef.Cuzdan(Ayar.gear, hd.model)) : 0;
            if (eksik > 0)
            {
                int mt = Hedef.MacTahmini(eksik, PlayerPrefs.GetString(Hedef.SON_ANAHTAR, ""));
                // 2026-11-26 inceleme (fikir 17:06 #5, §8.1): altın yalnız Tüy'ü anlatır, hep simgesiyle; satır simgesizdi. Renk aynı,
                // başına 14 pt Tüy simgesi (Clash Royale'de eksik altın hep simgesiyle). "Hedefine yeter" satırında ✓ simgesi zaten var.
                // 2026-11-29 inceleme (fikir 22:06 #2): satır ölüydü; hedefe dükkândan ancak alım sonrası "Şimdi al" ile dönülüyordu.
                // Artık 44 pt dokunulur satır, sonda "›": hedefin sayfasını açar (almadan çıkış yolu, baskısız). Dolgu yok, › yeter.
                var hs = new VisualElement(); hs.AddToClassList("satir"); hs.AddToClassList("dukkan-hedef"); ust.Add(hs);
                hs.Add(Ikon(Ikonlar.Tuy, 14, ALTIN));
                string hy0 = L.T("Hedef: {0}", L.T(hd.ad)) + " · " + (hd.model && Ayar.gear.eko.satin > 0 ? GucEksik(eksik) : L.T("{0} Tüy eksik", UiKok.Sayi(eksik))) + (mt > 0 ? " · " + L.T("≈ {0} maç", mt) : "");
                // 2026-12-01 inceleme (fikir 17:06 #6): 44 pt dokunulur eylem açıklama boyunda (12) kalmıştı; not/eylem basamağı 14.
                var hy = Yazi(hy0 + "\u00A0\u00A0›", 14); hy.style.flexShrink = 1; hy.style.whiteSpace = WhiteSpace.Normal; hy.pickingMode = PickingMode.Ignore; hs.Add(hy);
                string hgk = hd.kat, hgi = hd.id;
                hs.AddToClassList("basilir"); hs.AddManipulator(new Clickable(() => { Tik(hs); dukkanNot = null; SekmeAc(gez.sekme); HedefeGit(hgk, hgi); }));
                Erisim.Etiket(hs, hy0 + ", " + L.T("hedefe git"), "dugme");
                // 2026-12-24 "Eksiği tamamla" (ReklamYerleri.cs): eksik EKSIK_ESIK'ten azsa hedef satırının altında.
                var eb = EksikDugme(eksik, DukkanYenile); if (eb != null) { eb.style.marginTop = 8; ust.Add(eb); }
            }
            // 2026-12-01 inceleme (fikir 17:06 #1): Tüy hedefe yettiğinde dükkân hedeften hiç söz etmiyordu (alım notu yalnız eşiği o
            // alım geçtiyse); maçla biriktirip gelen oyuncu eşyayı kendisi arıyordu. Aynı satır ✓ ile "hazır", dokununca hedefin sayfası.
            // Alım notu "Şimdi al" düğmesiyle aynı şeyi söylüyorsa (dukkanHedefHazir) satır çıkmaz, iki yön olmasın. Satış dili yok.
            else if (hd.gecerli && !dukkanHedefHazir)
            {
                var hs = new VisualElement(); hs.AddToClassList("satir"); hs.AddToClassList("dukkan-hedef"); ust.Add(hs);
                hs.Add(Ikon(Ikonlar.Tik, 14, ALTIN));
                string hy0 = L.T("Hedef: {0}", L.T(hd.ad)) + " · " + L.T("hazır");
                var hy = Yazi(hy0 + "\u00A0\u00A0›", 14); hy.style.flexShrink = 1; hy.style.whiteSpace = WhiteSpace.Normal; hy.pickingMode = PickingMode.Ignore; hs.Add(hy);
                string hgk = hd.kat, hgi = hd.id;
                hs.AddToClassList("basilir"); hs.AddManipulator(new Clickable(() => { Tik(hs); dukkanNot = null; SekmeAc(gez.sekme); HedefeGit(hgk, hgi); }));
                Erisim.Etiket(hs, hy0 + ", " + L.T("hedefe git"), "dugme");
            }
            // 2026-11-14 inceleme (fikir 12:05 #5): Tüy'ün ne işe yaradığı yalnız hedef satırı yokken; hedef satırı "ne için" ve
            // "maçla kazanılır"ı zaten söylüyor, iki satır aynı şeyi anlatıyordu. Fiyat ızgarası bir satır yukarı çıkar (SE).
            // 2026-12-02 inceleme (fikir 02:05 #4): hedefi olmayan oyuncu iki genel cümle okuyordu (×2'de dört satır, paketler aşağı
            // itiliyordu); hedef sistemi ("≈ N maç") ona hiç anlatılmıyordu. Tek dokunulur satır, olumlu kalıp, Tüy sayısı ve satış dili
            // yok; Dolap'ta eşyaya "Hedef yap" denince satır "≈ N maç" satırına döner. Hedef hazır + alım notu hâlinde eski cümle kalır.
            else if (!hd.gecerli)
            {
                // 2026-12-11 gece turu 3 (yasin: "tasarıma uymayan ögeler"): bu satır simgesiz altın yazıydı; §8'de altın yalnız ödül ve
                // hep tüy simgesiyle. Satır ödül değil Dolap'a bağlantı: beyaz bağlantı yazısı (.dukkan-hedef--bos), diğer iki dal aynı.
                var hs = new VisualElement(); hs.AddToClassList("satir"); hs.AddToClassList("dukkan-hedef"); hs.AddToClassList("dukkan-hedef--bos"); ust.Add(hs);
                string hy0 = L.T("Bir hedef seç: Dolap'ta bir eşya");
                var hy = Yazi(hy0 + "\u00A0\u00A0›", 14); hy.style.flexShrink = 1; hy.style.whiteSpace = WhiteSpace.Normal; hy.pickingMode = PickingMode.Ignore; hs.Add(hy);
                hs.AddToClassList("basilir"); hs.AddManipulator(new Clickable(() => { Tik(hs); dukkanNot = null; SekmeAc(Sekme.Soyunma); }));
                Erisim.Etiket(hs, hy0, "dugme");
            }
            else ust.Add(Yazi(L.T("Tüy'le Dolap'ta görünüm, Atölye'de ekipman alırsın. Maç oynayarak da kazanırsın."), 15, "soluk"));
            // 2026-11-29 inceleme (fikir 22:06 #1): sonuç notu hep sayfanın tepesindeydi; alttaki pakete ya da Reklamsız'a dokunan oyuncu
            // kaydırma geri geldiği için onu (ve "Şimdi al"ı) görmüyordu, hata hâlinde alım sessiz görünüyordu. Not artık işlemin
            // yapıldığı bloğun hemen altında: paket ızgarası, Reklamsız kartı ya da geri yükleme düğmesi. Kaynağı belli değilse
            // (açılışta tamamlanan bekleyen alım) eski yerinde. Metin aynı, tek kopya.
            string notYer = string.IsNullOrEmpty(dukkanNot) ? null : dukkanAlinan == null ? "ust" : dukkanAlinan == TuyDukkan.REKLAMSIZ ? "rk" : dukkanAlinan == GERI_YUKLE ? "geri" : "iz";
            bool simdiAl = dukkanHedefHazir && notYer != null && hd.gecerli && eksik == 0; string shk = hd.kat, shi = hd.id;
            System.Action notEkle = () =>
            {
                var n = Yazi(dukkanNot, 14, "kalin"); n.AddToClassList("dukkan-not"); c.Add(n);
                if (simdiAl) c.Add(Dugme(L.T("Şimdi al") + "  ›", () => { dukkanHedefHazir = false; dukkanNot = null; SekmeAc(gez.sekme); HedefeGit(shk, shi); }, "dugme--birincil"));
            };
            if (notYer == "ust") notEkle();
            DukkanReklamKart(c);   // 2026-12-24 "Bedava Tüy" (ReklamYerleri.cs): paketlerin üstünde, yalnız reklam yüklüyken

            var m = Magaza.O;
            bool yukleniyor = m.durum == Magaza.Durum.Yukleniyor || m.durum == Magaza.Durum.Kapali, hata = m.durum == Magaza.Durum.Hata;
            // 2026-11-12 inceleme (#4): mağaza açılamayınca beş kartta beş pasif "Satın alınamıyor" vardı, yeniden deneme yoktu
            // (oyuncu çıkıp girmeliydi). Şimdi tek durum kartı + "Yeniden dene"; paketler Tüy miktarını göstermeye devam eder.
            if (hata)
            {
                var hk = Kart("dukkan-durum"); c.Add(hk);
                hk.Add(Yazi(L.T("Mağazaya bağlanılamadı"), 16, "kalin"));
                hk.Add(Yazi(L.T("İnternet bağlantını kontrol edip yeniden dene."), 15, "soluk"));
                hk.Add(Dugme(L.T("Yeniden dene"), () => { Magaza.O.Baslat(); }, "dugme--hayalet"));
            }

            // Hedefi karşılayan en küçük paket (#1b); hedef yoksa ya da hiçbiri yetmiyorsa -1.
            int yeter = -1;
            if (eksik > 0 && !hd.model) for (int i = 0; i < TuyDukkan.PAKETLER.Length; i++) if (TuyDukkan.PAKETLER[i].tuy >= eksik) { yeter = i; break; }

            // 2026-12-31 (üç oyunun manifestosu: para güç almaz, ne aldığın parayı vermeden önce yazar): paketlerin hemen üstünde, her hâlde.
            { var pn = Yazi(L.T("Paketten gelen Tüy yalnız görünüm içindir. Ekipmanı oynayarak kazandığın Tüy'le alırsın."), 14, "soluk"); pn.style.whiteSpace = WhiteSpace.Normal; pn.style.marginBottom = 8; c.Add(pn); }

            var iz = new VisualElement(); iz.AddToClassList("dukkan-izgara"); c.Add(iz);
            VisualElement alinanKart = null;
            for (int i = 0; i < TuyDukkan.PAKETLER.Length; i++)
            {
                var pk = TuyDukkan.PAKETLER[i];
                string id = pk.id, fiyat = m.Fiyat(id);
                if (dukkanGorulen.Add(id)) Olcum.Dukkan(Olcum.D_PAKET_GORUNDU, "paket", id, "sira", i + 1, "satilir", fiyat != null ? 1 : 0, "onerilen", i == yeter ? 1 : 0);
                var k = Kart("dukkan-kart"); iz.Add(k);
                if (id == dukkanAlinan && ucusOnce >= 0) alinanKart = k;
                // 2026-11-12 inceleme (#2a): ilk kartın bonus satırı olmadığı için fiyat düğmesi komşusundan yukarıda kalıyor, ızgara
                // tırtıklı görünüyordu. Bilgi üst blokta büyür, düğme kartın dibine yaslanır (aynı sıradaki kartlar eş boy).
                var bilgi = new VisualElement(); bilgi.AddToClassList("dukkan-kart-bilgi"); bilgi.pickingMode = PickingMode.Ignore; k.Add(bilgi);
                // 2026-12-03 (yasin: "market kısmı kritik, güzel gözükmeli"; öneri sayfası 4QAdSsZvzRWJy8AcNncUaC, "geliştirmelerini
                // tamamla"): demet 26 pt ile kartın sol üstünde kayboluyor, kartın yarısı fiyat düğmesiydi; bonus telefonda alt satıra
                // sarıyor, bonusu olmayan ilk kartta adlar bir satır yukarıda kalıyordu. Şimdi kartın üstünde koyu bir sahne karosu:
                // demet 1,6 kat ve ortada, bonus yüzdesi karonun sağ üstünde küçük rozet (ilk kartta rozet yok, boş satır da yok);
                // altında miktar ve ad ortalı. Dört kart aynı hizada. Değerler, fiyatlar ve erişim etiketi ("fazla" sözüyle) aynı.
                var sahne = new VisualElement(); sahne.AddToClassList("dukkan-sahne"); sahne.pickingMode = PickingMode.Ignore; bilgi.Add(sahne);
                sahne.Add(Demet(i + 1, 1.6f));
                if (pk.ek > 0) { var e = Yazi(L.T("+%{0}", pk.ek), 12, "dukkan-ek"); e.AddToClassList("dukkan-rozet"); e.pickingMode = PickingMode.Ignore; sahne.Add(e); }
                { var sy = Yazi(UiKok.Sayi(pk.tuy), 16, "rakam"); sy.AddToClassList("dukkan-orta"); bilgi.Add(sy); }
                { var ad = Yazi(L.T(pk.ad), 12, "soluk"); ad.AddToClassList("dukkan-orta"); ad.style.whiteSpace = WhiteSpace.Normal; bilgi.Add(ad); }
                if (i == yeter)
                {
                    var ys = new VisualElement(); ys.AddToClassList("satir"); ys.AddToClassList("dukkan-yeter"); ys.pickingMode = PickingMode.Ignore; bilgi.Add(ys);
                    ys.Add(Ikon(Ikonlar.Tik, 14, ALTIN)); ys.Add(Yazi(L.T("Hedefine yeter"), 12, "kalin"));
                }
                // 2026-11-06 (unslop, öneri artifact'i YAP): dört paketin dördü de dolu turuncu düğmeydi; her şey vurgulu olunca hiçbiri öne
                // çıkmıyordu. Fiyat düğmeleri ikincil (sakin) biçimde; "önerilen/en popüler" vurgusu da yok (geliştirme kararı: dükkân baskısız,
                // veri olmadan "en popüler" uydurma olur; bonus yüzdesi her kartta yazıyla duruyor).
                // 2026-11-11 inceleme: satın alma sürerken o kart "İşleniyor…", öteki fiyatlar pasif (ikinci istek yanlış "tamamlanmadı" yazdırıyordu).
                // 2026-11-12 inceleme (#3b, #4): bağlanırken "Fiyat alınıyor…"; bağlantı hatasında düğme yok (yukarıdaki tek kart);
                // "Satın alınamıyor" yalnız mağaza açıkken ürün gelmediyse.
                if (!hata)
                    k.Add(yukleniyor ? FiyatBekle() : fiyat == null ? Pasif(L.T("Satın alınamıyor")) : m.SurenMi(id) ? Pasif(L.T("İşleniyor…")) : m.Suruyor || m.GeriYukleniyor ? Pasif(fiyat)
                        : Dugme(fiyat, () => { dukkanNot = null; dukkanAlinan = id; Olcum.Dukkan(Olcum.D_SECILDI, "paket", id); Magaza.O.Al(id); }));
                string durumYazi = hata ? L.T("Mağazaya bağlanılamadı") : yukleniyor ? L.T("Fiyat alınıyor…") : fiyat ?? L.T("Satın alınamıyor");
                Erisim.Etiket(k, L.T(pk.ad) + ", " + L.T("{0} Tüy", pk.tuy) + (pk.ek > 0 ? ", " + L.T("+%{0} fazla", pk.ek) : "") + (i == yeter ? ", " + L.T("Hedefine yeter") : "") + ", " + durumYazi, "dugme", false, fiyat == null || hata || yukleniyor);
            }
            if (ucusOnce >= 0)
            {
                var kk = alinanKart;
                if (kk != null) { kk.AddToClassList("dukkan-kart--alindi"); kk.schedule.Execute(() => kk.RemoveFromClassList("dukkan-kart--alindi")).StartingIn(600); }
                czSayi.schedule.Execute(() => TuyUcur(k3Tuy, czSayi, ucusOnce, tuy, kk)).StartingIn(250);   // yerleşim bitsin (kaynak ve hedefin yeri)
            }
            if (notYer == "iz") notEkle();

            // 2026-11-08 Reklamsız (geliştirme kararı 7 Kas): Tüy paketlerinin altında tek kart; öne çıkarma, süreli etiket, "en
            // popüler" yok (dükkân baskısız). Ne kaldırdığı ve ne kaldırmadığı kartta yazılı: ödüllü reklam isteğe bağlı kalır.
            c.Add(Bosluk(12));
            var rk = Kart("dukkan-kart"); c.Add(rk);
            string rf = m.Fiyat(TuyDukkan.REKLAMSIZ); bool rVar = m.ReklamsizVar; VisualElement rkSat = rk;
            // 2026-12-01 inceleme (fikir 07:06 #6, §7.3): alındıktan sonra da açıklama + tam genişlik pasif "Alındı" kutusu duruyordu;
            // alınacak bir şey yokken kart dükkânın en uzun öğesiydi. Alınmışsa tek satır: ad + sağda tik ve "Alındı". Alınmadan önceki
            // kart aynı (ne kaldırdığını söyleyen açıklama App Store IAP şeffaflığı için kalır).
            if (rVar)
            {
                var rs = new VisualElement(); rs.AddToClassList("satir"); rs.pickingMode = PickingMode.Ignore; rs.style.justifyContent = Justify.SpaceBetween; rs.style.alignItems = Align.Center; rs.style.flexWrap = Wrap.Wrap; rk.Add(rs);
                rs.Add(Yazi(L.T("Reklamsız"), 16, "kalin"));
                var ra = new VisualElement(); ra.AddToClassList("satir"); ra.pickingMode = PickingMode.Ignore; ra.style.alignItems = Align.Center; rs.Add(ra);
                ra.Add(Ikon(Ikonlar.Tik, 14, ALTIN)); ra.Add(Yazi(L.T("Alındı"), 14, "soluk"));
                // 2026-12-01 inceleme (fikir 07:06 #4): Tüy paketinde alınan kart 600 ms altın çerçeve alıyordu, Reklamsız kartı sessizce
                // dönüyordu. Aynı sınıf, yalnız satın alma anında (geri yüklemede değil); çerçeve hareket değil, hareketi azaltta da kalır.
                if (dukkanReklamsizYeni) { dukkanReklamsizYeni = false; rk.AddToClassList("dukkan-kart--alindi"); rk.schedule.Execute(() => rk.RemoveFromClassList("dukkan-kart--alindi")).StartingIn(600); }
            }
            else
            {
                // 2026-12-03 (öneri sayfası): tam genişlik fiyat düğmesi paketlerin dördünden de büyüktü. Açıklama solda, fiyat sağda
                // tek satır; dar ekranda ve büyük yazıda düğme alta sarar (kesilmez). Açıklama metni aynı (IAP şeffaflığı).
                rkSat = new VisualElement(); rkSat.AddToClassList("dukkan-rk"); rk.Add(rkSat);
                var ry = new VisualElement(); ry.AddToClassList("dukkan-rk-yazi"); ry.pickingMode = PickingMode.Ignore; rkSat.Add(ry);
                ry.Add(Yazi(L.T("Reklamsız"), 16, "kalin"));
                { var ra = Yazi(L.T("Menüdeki reklam şeridi kalkar; maç sonu ödüllü reklam isteğe bağlı kalır. Tüy vermez, bir kez alınır."), 12, "soluk"); ra.style.whiteSpace = WhiteSpace.Normal; ry.Add(ra); }
            }
            if (rVar) { }
            else if (hata) { }
            else if (yukleniyor) rkSat.Add(FiyatBekle());
            else rkSat.Add(rf == null ? Pasif(L.T("Satın alınamıyor")) : m.SurenMi(TuyDukkan.REKLAMSIZ) ? Pasif(L.T("İşleniyor…")) : m.Suruyor || m.GeriYukleniyor ? Pasif(rf)
                : Dugme(rf, () => { dukkanNot = null; dukkanAlinan = TuyDukkan.REKLAMSIZ; Olcum.Dukkan(Olcum.D_SECILDI, "paket", TuyDukkan.REKLAMSIZ); Magaza.O.Al(TuyDukkan.REKLAMSIZ); }));
            if (notYer == "rk") notEkle();
            Erisim.Etiket(rk, L.T("Reklamsız") + ", " + (rVar ? L.T("Alındı") : hata ? L.T("Mağazaya bağlanılamadı") : yukleniyor ? L.T("Fiyat alınıyor…") : rf ?? L.T("Satın alınamıyor")), "dugme", false, rVar || rf == null || hata || yukleniyor);

            c.Add(Bosluk(12));
            // 2026-11-12 inceleme (#4): geri yükleme paket düğmeleriyle aynı ağırlıktaydı; ikincil (hayalet) düğme, 48 pt yükseklik
            // ve görünürlük korunur (App Store gereği).
            if (m.GeriYukleniyor) c.Add(Pasif(L.T("Kontrol ediliyor…")));
            else if (m.Suruyor) c.Add(Pasif(L.T("Satın alımları geri yükle")));
            else c.Add(Dugme(L.T("Satın alımları geri yükle"), () => { dukkanNot = null; dukkanAlinan = GERI_YUKLE; bool rOnce = m.ReklamsizVar; Magaza.O.GeriYukle(ok => { Reklam.Yenile(); dukkanHedefHazir = false;
                // 2026-12-01 inceleme (fikir 17:06 #2): ok=false Apple'da bağlantı yok ya da giriş iptal demek, "bulunamadı" değil; ödemiş oyuncu
                // satın alımını kaybettiğini sanıyordu. Reklamsız bu geri yüklemede geldiyse ReklamsizBitti'nin notu korunur (ezilirdi).
                if (!ok) dukkanNot = L.T("Geri yükleme tamamlanmadı. Bağlantını kontrol edip tekrar dene.");
                else if (rOnce || !m.ReklamsizVar) dukkanNot = L.T("Geri yüklenecek satın alım yok.");
                ustKirli = true; DukkanYenile(); }); }, "dugme--hayalet"));
            // 2026-11-22 inceleme (fikir 07:06 #7): dipte üç ayrı boyda dağınık blok vardı (13 pt iCloud, düğme, 12 pt dipnot). iCloud
            // cümlesi geri yükleme düğmesinin altına, tüketilen ürün dipnotuyla aynı 12 pt bloğa indi; App Store'un istediği bilgi aynı.
            if (notYer == "geri") notEkle();
            c.Add(Yazi(Bulut.Acik ? L.T("İlerlemen ve aldığın Tüy iCloud'a yedekleniyor; uygulamayı silsen de geri gelir.")
                                  : L.T("iCloud kapalı: iPhone Ayarları › adın › iCloud'da Birdie Smash'i açarsan ilerlemen yedeklenir."), 12, "soluk"));   // 2026-12-05 (fikir 07:09 #2): "oyunun Ayarlar'ı" sanılıyordu
            c.Add(Yazi(L.T("Tüy tüketilen bir üründür: harcayınca biter, süresi dolmaz. Rastgele ödül satılmaz."), 15, "soluk"));
            c.Add(Bosluk(24));
        }
    }
}
