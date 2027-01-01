// Oyna sekmesi ve Hızlı maç alt sayfası (tasarım §2.2–2.3, 2026-10-26).
// Ana yol bir dokunuş: "Sıradaki" kartı (kariyerin açık basamağı: yer, rakip, saha, basamak çubuğu) ve altında tek parlak
// düğme "Oyna" (başparmak bölgesi, alt üçte bir). Kartın kendisine dokunmak o maçın kartını açar (2026-10-26; eskiden Kariyer sekmesi).
// Mod eşlemesi (tuytop_mod aynı anahtar, aynı anlam: "son oynanan mod"): eskiden ana menüde Hızlı maç / Kariyer çipleri
// vardı ve Oyna seçili modu başlatıyordu. Şimdi mod hangi düğmeye basıldığından gelir: büyük Oyna kariyeri, Hızlı maç alt
// sayfasındaki düğme serbest maçı başlatır; ikisi de Ayar.kariyerModu'nu yazar (eşit şartlar ve maç sonu "Bir maç daha"
// bu moda bakmayı sürdürür). İlk açılışta (antrenman görülmedi) mod değiştirilmez: Oyna önce 3 adımlık antrenmanı, sonra
// 5 sayılık Kolay ilk maçı açar (bugünkü akış birebir).
// Bekleyen maç (HTML ekran()): birincil düğme "Maça devam et", ikincil "Yeni maç başlat" (mod değişmez).
// Logo ve slogan yalnız ilk açılışta (antrenman görülmeden) üstte; sonra kort ve oyuncu görünür kalır (§2.3).
// Zorluk ve uzunluk kariyer maçına da uygulandığı için Ayarlar › Oyun'da da durur; saha yalnız serbest maçta anlamlı
// (kariyerde basamaktan gelir), bu yüzden yalnız burada.
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        Texture2D logo, markaAd; bool logoYok, markaAdYok;

        // 2026-10-26 arayüz yönü A "Yayın Gecesi" (faz 1): Oyna bir yayın afişi. Üstte VS afişi (zemin; UiKok.ZeminKur, Afis),
        // altta yayın plakası (sıradaki maç: etiket şeridi, basamak adı büyük dar italik, rakip noktası + adı, yıldızlar,
        // basamak çizgisi), tek büyük eğik OYNA (ışık süpürmesi; hareketi azaltta yok) ve üç kutucuk: Günün maçı · Hızlı maç ·
        // Antrenman. Davranış eskisiyle aynı: plakaya dokunmak Kariyer'i, OYNA kariyerin sıradakini (ilk açılışta antrenmanı),
        // kutucuklar eskiden kartların açtığı sayfaları açar. Eski "Sıradaki: …" alt satırı kalktı (plaka zaten söylüyor);
        // yerine maçın şartı: "11 sayı · Turnuva sahası · Kolay". Büyük yazıda kutucuklar alt alta.
        bool yeniMacOnay;   // bekleyen maçta "Yeni maç başlat" onay adımında mı (oturum içi, kaydedilmez)
        void OynaKur(VisualElement k)
        {
            k.Clear(); var sv = Kaydirma(k, true); var c = sv.contentContainer; c.AddToClassList("oyna-icerik");
            if (!Ayar.antrenman)
            {
                if (logo == null && !logoYok) { logo = Resources.Load<Texture2D>("logo"); logoYok = logo == null; }
                var m = new VisualElement(); m.AddToClassList("marka"); m.pickingMode = PickingMode.Ignore; c.Add(m);
                if (logo != null) { var li = new Image { image = logo, scaleMode = ScaleMode.ScaleToFit }; li.AddToClassList("logo"); li.pickingMode = PickingMode.Ignore; m.Add(li); }
                // 2026-12-19 (yasin gelişim listesi #10, "kelime logosu"): ad, açılış perdesindeki iki tonlu konturlu adın kendisi
                // (tool/gorsel/marka_ad_uret.py); perde sönünce marka başka bir yazıya dönüşmesin. Görsel yoksa eski Baloo yazısı.
                if (markaAd == null && !markaAdYok) { markaAd = Resources.Load<Texture2D>("ui/marka_ad"); markaAdYok = markaAd == null; }
                if (markaAd != null)
                {
                    var ai = new Image { image = markaAd, scaleMode = ScaleMode.ScaleToFit }; ai.AddToClassList("marka-ad-gorsel"); ai.pickingMode = PickingMode.Ignore;
                    Erisim.Etiket(ai, "Birdie Smash", "baslik"); m.Add(ai);
                }
                else m.Add(Yazi("Birdie Smash", 34, "marka-ad"));
                m.Add(Yazi(L.T("Kaydır, kes, smaçla."), 15, "soluk"));
            }
            var esnek = new VisualElement(); esnek.AddToClassList("esnek"); esnek.AddToClassList("oyna-sahne"); esnek.pickingMode = PickingMode.Ignore; c.Add(esnek); if (!Ayar.antrenman) esnek.AddToClassList("oyna-sahne--bos");   // 2026-12-22: ilk açılışta afiş yok, kısa ekranda sahne payı ayrılmaz (USS)
            oynaSahne = esnek; esnek.RegisterCallback<GeometryChangedEvent>(e => AfisYerlestir()); sv.contentViewport.RegisterCallback<GeometryChangedEvent>(e => AfisYerlestir()); sv.verticalScroller.valueChanged += v => AfisKay();   // 2026-10-27: afiş bu boşluğa oturur (Duyarli.cs)
            // 2026-11-06 canlı afiş: afişin sol yarısına (senin oyuncun) dokununca Dolap'ta seçili sevinç oynar. 2026-12-22 (yasin:
            // "karakterlere dokunulduğunda ayrıca tepkiler verebilirler"): sağ yarı rakibin tepkisi; süs dokunuşu, ekran okuyucuda
            // tek eylem "Sevinci oynat".
            // 2026-12-23 (13 boylu tur: "Sevinci oynat" ile maç plakasının dokunma alanları her boyda çakışıyordu): plaka sahnenin
            // altına biner (.plaka--sahne eksi üst boşluk), sahnenin dokunma alanı o şeridi de kaplıyordu. Dokunuş artık sahnenin
            // plakanın üstünde kalan kısmında (.oyna-sahne-dokun, altta plaka kadar pay); plakanın üstünde tek dokunma alanı var.
            var dokun = new VisualElement(); dokun.AddToClassList("oyna-sahne-dokun"); esnek.Add(dokun);
            dokun.RegisterCallback<PointerUpEvent>(e => { if (root.afis != null && root.afis.Acik) { Yerel.Hap("tick"); root.afis.Dokun(e.localPosition.x < dokun.layout.width * .5f); } });
            Erisim.Etiket(dokun, L.T("Sevinci oynat"), "dugme");
            // 2026-12-24 (×2 yazı, r1048: "Sevinci oynat" 368×9): büyük yazıda sahne birkaç birime iner; 44 birimden alçak dokunma
            // alanı gizlenir (ekran okuyucu da onu duyurmaz), sahne büyüyünce geri gelir.
            // Görünürken kendi boyuna, gizliyken sahnenin boyundan plaka payını (USS: 36, kısa ekranda 24) düşerek bakar.
            System.Action dokunBak = () => { float h = dokun.resolvedStyle.display == DisplayStyle.Flex && dokun.layout.height > 0 ? dokun.layout.height : esnek.layout.height - (esnek.panel != null && esnek.panel.visualTree.Q(null, "kisa") != null ? 24 : 36); var dsp = h >= 44 ? DisplayStyle.Flex : DisplayStyle.None; if (dokun.style.display != dsp) dokun.style.display = dsp; };
            esnek.RegisterCallback<GeometryChangedEvent>(e => dokunBak()); dokun.RegisterCallback<GeometryChangedEvent>(e => dokunBak());
            // 2026-10-26 Usta yolu: sekiz tur bittiyse (ve Usta yolu açıksa) "Sıradaki" kartının yerini Usta kartı alır (kendi
            // Oyna düğmesiyle); finali yeniden oynamak Kariyer haritasından sürer.
            bool usta = Ayar.antrenman && UstaYolu.Acik(Ayar.ilerleme) && Ayar.ilerleme.HepsiBitti;
            // 2026-10-31 (yasin "yap", inceleme 31 Eki 12:10 madde 2): ilk açılışta plaka "Sıradaki maç · Mika" diyordu ama OYNA
            // önce antrenmanı açıyor; üç kutucuk da ilk yolu bölüyordu. Öğretici bitene kadar (hiç galibiyet yok ve antrenman
            // görülmedi) tek kart ilk maçın ne olduğunu söyler, kutucuklar yok. Galibiyeti olan (devirle gelen dahil) aynı ekranı görür.
            bool ilk = !Ayar.antrenman && Ayar.wins == 0 && !root.BekleyenVar;
            if (ilk) c.Add(IlkKart()); else if (usta && !root.BekleyenVar) c.Add(UstaKart()); else c.Add(SiradakiKart());
            // 2026-11-23 Oyna A detayı (detay.html): plaka sahnenin alt üçte birine biner (yayın alt yazısı gibi); sahne ile maç bilgisi
            // tek blok okunur, plakanın yediği boşluk sahneye döner. Yalnız negatif üst boşluk (USS .plaka--sahne), dokunuş aynı.
            if (c.childCount > 0) c[c.childCount - 1].AddToClassList("plaka--sahne");
            // 2026-11-09 (yasin: "kariyeri farklı zorluklarda oynayabilme gelmesi lazım"): seçim 5 Kas'tan beri Kariyer'deki maç
            // kartındaydı, Oyna'dan oynayan görmüyordu. Aynı dört çip (tek ayar tuytop_zorluk) Oyna düğmesinin hemen üstünde;
            // açıklama satırı yok (düğmenin alt satırı kademeyi zaten söylüyor, küçük ekranda bir satır kazanılır).
            // 2026-11-23 Oyna B (yasin seçti, menu-ux-ui-2026-11-23/secim.md): zorluk şeridi Oyna'dan kalktı; seçim Ayarlar › Oyun'da ve
            // Kariyer'in maç kartında sürer (aynı tuytop_zorluk), Oyna düğmesinin alt satırı kademeyi söylemeye devam eder. Kazanılan
            // satır sahneye (afiş) gider: ekranın yarısı mekân ve iki oyuncu, altında tek Oyna.
            // 2026-11-30 inceleme (fikir 07:06 #1, §7.7 "geri alınamayan işte onay"): "Yeni maç başlat" yarım maçı (ör. kariyer
            // finali 18–19) tek dokunuşla siliyordu ve "Maça devam et" hangi maçın beklediğini söylemiyordu. Devam düğmesinin alt
            // satırı skoru yazar; yeni maç iki adımlı ama diyalogsuz (Kombin "Vazgeç" kalıbı): ilk dokunuş düğmenin yerine uyarı
            // satırı + "Yeni maça başla" + "Vazgeç" koyar. Yalnız yıkıcı yol bir dokunuş uzar; sayfa dokunuşta yeniden kurulur, karede iş yok.
            if (!root.BekleyenVar) yeniMacOnay = false;
            if (root.BekleyenVar)
            {
                string skor = root.BekleyenSkor;   // 2026-12-14: bellekteki ya da diskten gelen yarım maç (GameRoot.BekleyenVar)
                c.Add(BuyukDugme(L.T("Maça devam et"), L.T("Skor {0}", skor), () => { yeniMacOnay = false; root.MacaDon(); }));
                if (!yeniMacOnay) c.Add(Dugme(L.T("Yeni maç başlat"), () => { yeniMacOnay = true; k.schedule.Execute(() => OynaKur(k)); }));
                else
                {
                    c.Add(Yazi(L.T("Yarım maç ({0}) silinir.", skor), 14, "soluk"));
                    c.Add(Dugme(L.T("Yeni maça başla"), () => { yeniMacOnay = false; root.Oyna(); }));
                    c.Add(Dugme(L.T("Vazgeç"), () => { yeniMacOnay = false; k.schedule.Execute(() => OynaKur(k)); }));
                }
            }
            else if (!usta)
            {
                // 2026-10-26 (yasin onayı, inceleme 2026-10-26 §2): "Sıradaki: {yer}" alt yazısı kalktı; yer hemen üstteki plakada
                // yazıyordu. A tasarımında alt satır maçın biçimini söyler (sayı · saha · zorluk), ilk açılış ve şampiyon satırı kalır.
                var p = Ayar.ilerleme; var kb = KariyerVeri.Al(p.Siradaki());
                // 2026-11-23 Oyna A detayı: düğmenin sağ parçası zorluğu söyler; dokununca düğmenin altında dört kademe açılır (Kariyer'in
                // maç kartı ve Ayarlar'la aynı tuytop_zorluk). Ayrı satır kalıcı değil: Oyna B'nin sadeliği korunur, seçim bir dokunuş uzakta.
                bool bolunmus = !ilk && Ayar.antrenman && !p.HepsiBitti;
                string alt = ilk ? null : !Ayar.antrenman ? L.T("İlk kez: 3 adımlık antrenman, sonra 5 sayılık maç") : p.HepsiBitti ? L.Cumle(Ayar.UstaZor ? Career.Line(p) : Career.Line(p).Replace("Usta yolu: ", "Şampiyon yolu: "))
                    : SayiSure(kb.uzunluk > 0 ? kb.uzunluk : Ayar.target) + (bolunmus ? "" : " · " + L.T(Ayar.ZorlukAd))   // 2026-11-09: saha adı ("Okul (ahşap)") plakadaki yer adıyla iki ayrı yer gibi okunuyordu (inceleme 10 Kas 02:15); saha maç kartında
                      + (kb.degistirici != null && Gunluk.Deg(kb.degistirici) != null ? " · " + L.T(Gunluk.Deg(kb.degistirici).ad) : "");   // kural maçı adı
                c.Add(BuyukDugme(L.T("Maça başla"), alt, () =>   // 2026-12-22 Konsept 03: "Oyna" → "Maça başla" (sekme adı zaten Oyna)
                
                {
                    if (Ayar.antrenman && !Ayar.kariyerModu) { Ayar.kariyerModu = true; Ayar.GearHesap(); Ayar.Kaydet(); }
                    Ayar.kariyerSecim = -1;   // büyük Oyna her zaman sıradakini oynatır (haritadan seçilen yeniden oynama değil)
                    HareketOnce(root.Oyna);   // 2026-11-21: ilk Oyna'dan önce bir kez "Nasıl oynamak istersin?" (ArkadasEkran.cs)
                }));
                if (bolunmus) ZorlukParca(c[c.childCount - 1], c);
            }
            // 2026-11-20 online arkadaş maçı; 2026-11-21 (yasin: "default olarak açık gelsin", "buton da ilgi çekici olsun") herkese
            // açık, düz düğme yerine kendi kartı (ArkadasEkran.OnlineKart): kutucuklardan önce, büyük Oyna'nın altında. İlk açılışta yok
            // (ilk yol tek düğme, §2.3).
            // 2026-11-23 Oyna B: kart yerine aşağıdaki mod çiplerinden biri (taslakta seçilen yerleşim); online bayrağı aynı.
            // 2026-10-26 adım 7–8: Günün maçı · Hızlı maç · Antrenman. "Tam antrenman" kartı Antrenman sayfasında (Temel ders);
            // ilk açılışta (antrenman görülmedi) Günün maçı yok: ilk yol tek düğme kalsın (§2.3).
            if (ilk) return;
            // 2026-11-23 Oyna B: üç kutucuk + arkadaş kartı tek sıra küçük mod çipine indi (simge + ad, ≥ 44 pt). Ayrıntı satırları
            // (Tüy ödülü, yıldız, sayı) çipte gizli (USS .cip-modu), ekran okuyucu etiketinde aynen kalır; sayfaları açınca görünür.
            // 2026-12-22 Konsept 03 faz 1 (yasin: menüler konsept görsellerinin havasında; konsept 01 "Oyna"): dört küçük mod çipi
            // yerine iki büyük görsel kart (Hızlı maç, Çevrimiçi) ve tek "Diğer modlar" satırı (Günün maçı, Sonsuz ralli, Antrenman
            // orada; K3.cs). Kartın alt satırı eski çipin tek veri satırı (rakip, sezon); ekran okuyucu etiketleri aynı bilgiyi taşır.
            // İade kartı büyük düğmenin hemen altında: listenin sonunda kıvrımın altında kalıyordu, kaydırmayan görmüyordu (r885).
            int iadeN, iadeT; bool iade = Ayar.IadeNotu(out iadeN, out iadeT) && !root.BekleyenVar; if (iade) c.Add(IadeKart(k, iadeN, iadeT));
            var row = Satir("k3-mod-satir"); c.Add(row);
            string hzAlt = GameRoot.HizliSecili() != null ? KariyerVeri.Stil[GameRoot.HizliSecili()].isim : L.T("Rastgele rakip");
            row.Add(GorselKart(K3Saha(Ayar.saha), null, L.T("Hızlı maç"), hzAlt, HizliMacAc, L.T("Hızlı maç") + ", " + HizliOzet(), "k3-kart--mod", null, false, 18));
            // 2026-12-14 sezon (Core/Sezon): dereceli oynamış oyuncuya alt satır sezon geri sayımı; sezon bittiyse ve sonucu görmediyse
            // "Sezon bitti" (Çevrimiçi'de sonuç ve Tüy). Hiç dereceli oynamamışa "Dereceli ve oda".
            if (Online.Bayrak && !root.BekleyenVar)
            {
                string snLig; int snTuy; string oa;
                if (Derece.Ben.mac > 0 && Derece.SezonNotu(out snLig, out snTuy, false)) oa = L.T("Sezon bitti");
                else if (Derece.Ben.mac > 0) oa = L.T("Sezon: {0}", Derece.SezonKalan());
                else oa = L.T("Dereceli ve oda");
                row.Add(GorselKart("k3_arena", null, L.T("Çevrimiçi"), oa, () => HareketOnce(ArkadasAc), L.T("Çevrimiçi") + ", " + oa, "k3-kart--mod", null, false, 18));
            }
            c.Add(DigerSatir());
            // 2026-11-10 (yasin: "catch yok", kıyas: savaş geçidi şeridi, Forza seviye ödülü): sıradaki seviyenin ödülü ana ekranda
            // tek satır; dokununca Seviye yolu (Sv 30'a kadar bütün ödüller). Sv 30'da satır yok.
            // 2026-12-14 günlük hediye (reklam paketi 2, ReklamYerleri.cs): bedava hediye, sonra bir kez reklamlı ikinci hediye; bekleyen maçta yok.
            if (!root.bekleyen) { var hd = HediyeSatir(k); if (hd != null) c.Add(hd); }
            // 2026-12-20 görev sandığı (Game/UI/SandikEkran.cs, Core/GorevSandik): biten görevler sandığı doldurur; bekleyen maçta yok.
            if (!root.BekleyenVar) { var sd = SandikSatir(k); if (sd != null) c.Add(sd); }
            var sh = SvHedefSatir(); if (sh != null) c.Add(sh);
            if (root.bildirimSor && !iade && !root.BekleyenVar) c.Add(BildirimKart(k));
            // Menü ilk kez tam açılıyor (2026-11-12 inceleme, fikir 07:05 #3): öğreticiden sonra plaka, çipler, OYNA, kutucuklar ve
            // seviye satırı tek karede düşüyordu; nereye bakılacağı belli değildi. Yalnız bir kez (tuytop_menu_acildi): öğeler
            // yukarıdan aşağı 60 ms arayla 0,25 sn'de belirir (≤ 0,6 sn), dokunuş engellenmez. Hareketi azaltta anında son hâl.
            // Ek açıklama satırı ve "YENİ" rozeti yok: plaka sıradaki maçı zaten söylüyor. Güncelleyen oyuncu bir kez görür (zararsız).
            if (!root.BekleyenVar && PlayerPrefs.GetInt("tuytop_menu_acildi", 0) == 0)
            {
                PlayerPrefs.SetInt("tuytop_menu_acildi", 1); Ayar.KaydetSonra();
                if (!Ayar.reduce) KademeliAc(c);
            }
        }

        void KademeliAc(VisualElement c) { Kademeli(c.Children(), 40, 60, .25f, 14, int.MaxValue); }

        // 2026-11-19 inceleme (fikir 22:06 #5): Profil "Tümünü göster" de aynı girişi kullanır (daha kısa: 30 ms ara, .18 sn, 8 pt).
        // Yalnız ilk `ust` öğe kayar, kalanlar anında; yalnız opacity/translate (yerleşim yok). Çağıran hareketi azalt'a bakar.
        void Kademeli(System.Collections.Generic.IEnumerable<VisualElement> ogeler, int ilk, int arali, float sure, float dy, int ust)
        {
            int i = 0;
            foreach (var ch in ogeler)
            {
                if (i >= ust) break;
                var v = ch; int bas = ilk + i * arali; i++;
                v.style.opacity = 0f; v.style.translate = new Translate(0, dy, 0);
                v.style.transitionProperty = new System.Collections.Generic.List<StylePropertyName> { new StylePropertyName("opacity"), new StylePropertyName("translate") };
                v.style.transitionDuration = new System.Collections.Generic.List<TimeValue> { new TimeValue(sure, TimeUnit.Second) };
                v.style.transitionTimingFunction = new System.Collections.Generic.List<EasingFunction> { new EasingFunction(EasingMode.EaseOut) };
                v.schedule.Execute(() => { v.style.opacity = 1f; v.style.translate = new Translate(0, 0, 0); Kalite.Hareket(); }).StartingIn(bas);
                v.schedule.Execute(() => { v.style.opacity = StyleKeyword.Null; v.style.translate = StyleKeyword.Null; v.style.transitionProperty = StyleKeyword.Null; v.style.transitionDuration = StyleKeyword.Null; v.style.transitionTimingFunction = StyleKeyword.Null; }).StartingIn(bas + (int)(sure * 1000) + 50);
            }
        }

        // Dolap'tan kaldırılan eşyaların iadesi (Kozmetik.EmekliIade): Tüy çoktan cüzdanda, kart yalnız haber verir; "Tamam"la kalkar.
        VisualElement IadeKart(VisualElement k, int adet, int tuy)
        {
            var kart = Kart("bildirim-kart"); kart.style.marginTop = 8;
            string bas = L.T("Tüy'ün geri verildi: +{0}", Sayi(tuy)), acik = L.T("Dolap'ı sadeleştirdik. Kaldırılan eşyalarından {0} tanesinin Tüy'ü cüzdanında.", adet);
            kart.Add(Yazi(bas, 16, "kalin")); var a = Yazi(acik, 14, "soluk"); a.style.whiteSpace = WhiteSpace.Normal; kart.Add(a);
            var sr = Satir("arali"); sr.style.marginTop = 8; kart.Add(sr);
            sr.Add(Dugme(L.T("Tamam"), () => { Ayar.IadeNotuSil(); k.schedule.Execute(() => OynaKur(k)); }, "dugme--birincil"));
            Erisim.Etiket(kart, bas + ", " + acik, "metin");
            return kart;
        }

        // "Günün maçı hazır" bildirimi sorusu (2026-12-14, Game/Bildirim notu): Günün maçı galibiyetinden sonra Oyna'nın altında tek
        // kart, iki düğme. İzin penceresini yalnız "Haber ver" açar (iOS penceresi oyuncunun seçimiyle gelir, sürpriz değil).
        // Kart oturum içinde bir kez; "Şimdi değil" sayılır, en çok iki kez sorulur. Rozet ya da kırmızı nokta yok (§8, §10).
        VisualElement BildirimKart(VisualElement k)
        {
            var kart = Kart("bildirim-kart"); kart.style.marginTop = 8;
            string bas = L.T("Yarın yeni Günün maçı var"), acik = L.T("Hazır olunca haber vereyim mi? Günde en çok bir bildirim; Ayarlar'dan kapatabilirsin.");
            kart.Add(Yazi(bas, 16, "kalin")); var a = Yazi(acik, 14, "soluk"); a.style.whiteSpace = WhiteSpace.Normal; kart.Add(a);
            var sr = Satir("arali"); sr.style.marginTop = 8; kart.Add(sr);
            sr.Add(Dugme(L.T("Haber ver"), () => { root.bildirimSor = false; Bildirim.Ac(); k.schedule.Execute(() => OynaKur(k)); }, "dugme--birincil"));
            sr.Add(Dugme(L.T("Şimdi değil"), () => { root.bildirimSor = false; Bildirim.Ertele(); k.schedule.Execute(() => OynaKur(k)); }));
            Erisim.Etiket(kart, bas + ", " + acik, "metin");
            return kart;
        }

        // İlk maç kartı (yalnız ilk açılış): plakanın yerinde, rakip ve basamak çizgisi yok (henüz kariyer başlamadı).
        VisualElement IlkKart()
        {
            var kart = Kart("ilk-kart"); kart.Add(Yazi(L.T("İlk maçın"), 24, "kalin"));   // 2026-12-02 (fikir 17:07 #3): boylar 12/14/16/24 basamağında
            kart.Add(Yazi(L.T("3 adım antrenman, sonra 5 sayı"), 14, "soluk"));
            Erisim.Etiket(kart, L.T("İlk maçın") + ", " + L.T("3 adım antrenman, sonra 5 sayı"), "metin"); return kart;
        }

        // 2026-12-03 (fikir 17:06 #2): rakip seçiliyse özetin başında adı; oyuncu seçimini CTA'da görür. Rastgele'de eski metin.
        string HizliOzet()
        {
            string o = L.T("{0} sayı · {1} · {2}", Ayar.target, L.T(Ayar.ZorlukAd), L.T(CourtView.SAHA[Ayar.saha].ad));
            string sec = GameRoot.HizliSecili(); return sec != null && KariyerVeri.Stil.ContainsKey(sec) ? KariyerVeri.Stil[sec].isim + " · " + o : o;
        }

        // Büyük eğik düğme (a-cta): limon gradyanlı eğik doku (9 dilim), solda dar italik başlık + alt satır, sağda koyu daire
        // içinde oynat simgesi. Işık süpürmesi: 3,2 sn'de bir soldan sağa, tek öğe (her düğmede değil); hareketi azaltta hiç
        // başlamaz (2026-10-27 yön C: döngü değil, girişte bir kez; Supur). Basınca .96 ölçek (USS :active) ve hafif titreşim. Dokunma alanı ≥ 80 pt.
        VisualElement BuyukDugme(string t, string alt, System.Action a)
        {
            var d = new VisualElement(); d.AddToClassList("cta"); Doku(d, Ikonlar.SariDudak ?? Ikonlar.JoleSariBuyuk);   // 2026-12-22 kalite turu: dudak dokuda (UiOge Dudakli)   // 2026-11-29 konsept birebir (seçim 1B)
            var sup = new Image { image = Ikonlar.Parilti, scaleMode = ScaleMode.StretchToFill }; sup.AddToClassList("cta-supurme"); sup.pickingMode = PickingMode.Ignore; d.Add(sup);
            // 2026-12-20 soketli düğme (öneri belgesi #10, 14 Aralık menü önerisi v3): oynat simgesi solda mürekkep yuvada, yanında ne
            // oynanacağı; zorluk sağda çerçeveli küçük hap (ZorlukParca). Göz soldan okur: "▶ OYNA · 5 sayı · Orta". Eskiden yuva sağdaydı.
            // 2026-12-22 Konsept 03 faz 1 ("Maça başla  //  →"): yuva simgesi kalktı; yazı solda cümle düzeninde (Nunito ExtraBold),
            // sağda iki çapraz çizgi ve mürekkep ok. Zorluk parçası eklenince (ZorlukParca) ok gizlenir, çizgiler parçanın solunda kalır.
            d.AddToClassList("cta--soket"); d.AddToClassList("cta--k3");
            var yz = new VisualElement(); yz.AddToClassList("cta-yazilar"); yz.pickingMode = PickingMode.Ignore; d.Add(yz);
            var tb = Yazi(t, Px(24, 22), "cta-baslik"); tb.pickingMode = PickingMode.Ignore; SatirSigdir(tb, .7f); yz.Add(tb);
            if (!string.IsNullOrEmpty(alt)) yz.Add(Yazi(alt, 14, "cta-alt"));
            var cz = new Image { image = Ikonlar.CtaCizgi, scaleMode = ScaleMode.StretchToFill, tintColor = new Color(.78f, .5f, .02f, .28f) }; cz.AddToClassList("cta-cizgi"); cz.pickingMode = PickingMode.Ignore; d.Add(cz);
            var okk = new VisualElement(); okk.AddToClassList("cta-k3ok"); okk.pickingMode = PickingMode.Ignore; okk.Add(Ikon(Ikonlar.Ok, 26, CTA_MUREKKEP)); d.Add(okk);
            d.AddManipulator(new Clickable(() => { Tik(); PerdeKaynakYaz(d); a(); }));   // 2026-10-27: perde v2'nin 3B topu buradan kalkar
            Erisim.Etiket(d, string.IsNullOrEmpty(alt) ? t : t + ", " + alt, "dugme");
            if (!Ayar.reduce && !supurOynadi) Supur(sup); else sup.style.display = DisplayStyle.None;
            return d;
        }
        // Işık süpürmesi: konum yüzde olarak (düğme genişliğinden bağımsız), 33 ms adımla; düğme panelden çıkınca durur.
        // 2026-10-26 gece: menü gizliyken (maçta kök display:none) ya da başka sekmedeyken de 30 Hz stil yazıyordu (yerleşim
        // kirlenir); görünmüyorsa adım atlanır. Ağaç yeniden kurulunca eski öğe panelden düşer ve iş durur (sızıntı yok).
        // 2026-12-02 inceleme (fikir 17:07 #2): "girişte bir kez" ziyaret başına; zorluk seçimi ya da yarım maç onayı Oyna'yı yeniden
        // kurunca süpürme yeniden geçiyordu. Bayrak süpürme gerçekten başlayınca konur, maçtan dönüşte (MenuyeDon) kalkar.
        static bool supurOynadi;
        void Supur(VisualElement sup)
        {
            // Saat menü GERÇEKTEN göründüğünde başlar (tur 2 inceleme): soğuk açılışta menü açılış perdesinin (en az ,95 sn) altında,
            // maçtan dönüşte geçiş perdesinin altında kuruluyor; kurulumdan sayınca süpürme (,6 + ,9 sn) çoğu kez perdenin
            // arkasında geçip hiç görülmüyordu.
            float t0 = -1, tb = -1;
            IVisualElementScheduledItem is_ = null;
            is_ = sup.schedule.Execute(() =>
            {
                if (sup.panel == null || Ayar.reduce) { sup.style.display = DisplayStyle.None; if (is_ != null) is_.Pause(); return; }
                // 2026-12-03 inceleme (fikir 07:06 #6): süpürme bitmeden maça ya da başka sekmeye geçilince zamanlayıcı maç boyunca 30 Hz
                // uyanıyordu (kökler display:none ile panelde kalır). Maçta ya da sekme Oyna değilken durur ve bu ziyaret için oynamış sayılır
                // (MenuyeDon sıfırlar). Bitti ekranı (dönüş geçişi) ve üst sayfa bekler, eskisi gibi.
                if (root.ekran == Ekran.Oyun || root.ekran == Ekran.Menu && gez.sekme != Sekme.Oyna) { sup.style.display = DisplayStyle.None; supurOynadi = true; is_.Pause(); return; }
                if (root.ekran != Ekran.Menu || gez.Ust != null && !Gezinti.AltSayfa(gez.Ust)) return;
                // 2026-10-27 yön C mikro hareket (araştırma §4.3: "girişte bir kez ışık süpürmesi, döngü yok"; ekranda tek döngü
                // afişin nefesi): süpürme menü kurulunca bir kez, 0,6 sn bekleyip 0,9 sn'de geçer, sonra durur. Eskiden 3,2 sn'de bir
                // döngüydü ve style.left yazıyordu (her adımda yerleşim); artık yalnız translate (USS left −40% sabit). Yüzde
                // translate öğenin kendi genişliğine göredir: düğmenin %170'i = süpürmenin (%30) 5,67 katı.
                // perde beklemesi en çok 3 sn (takılı kalan perde zamanlayıcıyı sonsuza dek uyanık tutmasın)
                if (t0 < 0) { if (tb < 0) tb = Time.realtimeSinceStartup; var hud = root.HudKatman; if (hud != null && (hud.PerdeVar || hud.PerdeOrtu > 0) && Time.realtimeSinceStartup - tb < 3f) return; t0 = Time.realtimeSinceStartup; supurOynadi = true; }
                float e = (Time.realtimeSinceStartup - t0 - .6f) / .9f; if (e < 0) return;
                float k = Mathf.SmoothStep(0, 1, Mathf.Clamp01(e));
                sup.style.translate = new Translate(Length.Percent(k * 566.7f), 0); Kalite.Hareket();
                if (e >= 1) { sup.style.display = DisplayStyle.None; is_.Pause(); }
            }).Every(0);   // 2026-12-04 inceleme (fikir 17:09 #2): Every(33) 30 Hz'de adım adım geçiyordu (adım ~%19 genişlik); değer süre bazlı, her kare + Kalite.Hareket ki ProMotion 60'ta kalmasın
        }

        // Kutucuk (a-tile): üstte simge + küçük etiket (r55: büyük harf kalktı, "MATCH OF THE DAY" Nunito ExtraBold 11 px'te 105 px'e
        // sığmıyor, yazı 11'in altına küçülmüyor; cümle düzeninde iki satıra sarılabilir), ortada dar italik değer, altta açıklama (isteğe bağlı simge).
        VisualElement Karo(Texture2D ikon, string etiket, string deger, string alt, Texture2D altIkon, System.Action a, string erisim, string cls = null)
        {
            var d = new VisualElement(); d.AddToClassList("dugme"); d.AddToClassList("karo"); if (cls != null) d.AddToClassList(cls); Doku(d, Ikonlar.JoleCam);   // 2026-11-29 seçim 2B: camsı parlak yüzey
            var ust_ = new VisualElement(); ust_.AddToClassList("karo-ust"); ust_.pickingMode = PickingMode.Ignore; d.Add(ust_);
            // 2026-12-05 inceleme (fikir 17:09 #6, §10.3): Oyna çiplerinde ad tek bilgi; önce 11 pt kurulup Oyna'da Query + lambda ile
            // 13/11 büyütülüyordu (13 basamak dışı, kurulumda ayırma). Karo yalnız Oyna çip sırasında: doğrudan 14 pt, simge 16.
            ust_.Add(Ikon(ikon, 16, cls == "karo--altin" ? ALTIN : SOLUK)); var et = Yazi(etiket, 14, "karo-etiket"); ust_.Add(et);
            // 2026-11-02 (Ar-Ge 19:40 #1, r118): "8/63" karoya sığmayınca "8/6" satırda kalıp "3" alt satıra, yıldız ikonunun
            // altına düşüyordu (oyuncu hedefi geçmiş sanıyordu). Değer tek satır; sığmazsa %75'e kadar küçülür (Sigdir hesabı).
            // Kap ikonsuz: SigdirOlc yatay satırdaki ikonu genişlikten düşer, karonun üst satırındaki ikon burada sayılmasın.
            var dk = new VisualElement(); dk.AddToClassList("karo-deger-kap"); dk.pickingMode = PickingMode.Ignore; d.Add(dk);
            var dl = Yazi(deger, 20, "karo-deger"); dl.style.whiteSpace = WhiteSpace.NoWrap; dl.style.flexShrink = 0f; dk.Add(dl);
            float dt0 = dl.style.fontSize.value.value; dk.RegisterCallback<GeometryChangedEvent>(e => SigdirOlc(dk, dl, dt0, .75f));
            if (!string.IsNullOrEmpty(alt))
            {
                var ar = new VisualElement(); ar.AddToClassList("karo-alt-satir"); ar.pickingMode = PickingMode.Ignore; d.Add(ar);
                if (altIkon != null) ar.Add(Ikon(altIkon, 12, ALTIN)); ar.Add(Yazi(alt, 12, "karo-alt"));
            }
            d.AddManipulator(new Clickable(() => { Tik(); a(); })); Erisim.Etiket(d, erisim, "dugme");
            return d;
        }
        // Çip veri satırı (2026-11-23 Oyna A): yalnız .cip-modu içinde görünür (USS), ekran okuyucu karonun etiketini okur.
        // 2026-11-26 inceleme (fikir 17:06 #2): zorluk Oyna B'de yalnız bu satırda okunuyor; 11 pt ekranın en küçük yazısıydı,
        // tasarım dilinin alt sınırı 12 pt (21 Kas Erişilebilirlik kararıyla aynı çizgi). Büyük yazıda satır zaten sarar (USS).
        void CipAlt(VisualElement karo, string t) { var l = Yazi(t, 12, "cip-alt"); l.pickingMode = PickingMode.Ignore; karo.Add(l); }
        // Bölünmüş Oyna'nın sağ parçası (2026-11-23 Oyna A): zorluk adı + aşağı ok; dokunuş üst düğmeye geçmez (Clickable
        // basışı yakalar). Dört kademe düğmenin hemen altındaki gizli satırda; seçim ekranı yeniden kurar, satır yine kapalı doğar.
        void ZorlukParca(VisualElement cta, VisualElement c)
        {
            var z = new VisualElement(); z.AddToClassList("cta-zorluk");
            z.Add(Yazi(L.T("Zorluk"), 12, "cta-zorluk-ust"));   // 2026-11-27: 12 pt alt sınır, soluklaştırma kalktı (fikir 12:06 #3)
            // 2026-12-01 inceleme (fikir 02:06 #2, r333): parça dokunulur görünmüyordu ("Medium" etiket gibi okunuyordu), yorumdaki
            // aşağı ok hiç eklenmemişti. Adın sağında ok; açıkken 180° döner (#3, USS .cta-zorluk-ok, hareketi azaltta anlık).
            var adSat = new VisualElement(); adSat.style.flexDirection = FlexDirection.Row; adSat.style.alignItems = Align.Center; adSat.pickingMode = PickingMode.Ignore;
            adSat.Add(Yazi(L.T(Ayar.ZorlukAd), 16, "cta-zorluk-ad"));   // 2026-11-28: bu satır bir birleştirmede üstteki yorumun içine kaymıştı, Oyna kartında zorluk adı görünmüyordu
            var ok = Ikon(Ikonlar.Asagi, 12, CTA_MUREKKEP); ok.AddToClassList("cta-zorluk-ok"); adSat.Add(ok); z.Add(adSat);
            { var ko = cta.Q(className: "cta-k3ok"); if (ko != null) ko.style.display = DisplayStyle.None; }   // 2026-12-22 Konsept 03: zorluk parçası okun yerinde
            cta.Add(z);   // 2026-12-20 soketli düğme: zorluk en sağda (yuva solda, BuyukDugme)
            var satir = Satir("zorluk-acilir"); satir.style.display = DisplayStyle.None; ZorlukSatir(satir, c, false); c.Add(satir);
            z.AddToClassList("basilir"); z.AddManipulator(new Clickable(() =>
            {
                Tik(); bool ac = satir.resolvedStyle.display == DisplayStyle.None;
                // 2026-12-01 inceleme (fikir 02:06 #3): satır tek karede beliriyordu, göz neyin açıldığını izlemiyordu. Açılışta bir kare
                // .zorluk-acilir--gir (opacity 0, 8 px yukarıda) ile girer, sınıf kalkınca .16 sn süzülür. Yükseklik animasyonu yok
                // (yerleşim turu pahalı); yalnız transform/opacity, ek ayırma yok.
                if (ac) { satir.AddToClassList("zorluk-acilir--gir"); satir.schedule.Execute(() => satir.RemoveFromClassList("zorluk-acilir--gir")).StartingIn(16); }
                satir.style.display = ac ? DisplayStyle.Flex : DisplayStyle.None; z.EnableInClassList("cta-zorluk--acik", ac);
                Erisim.Etiket(z, L.T("Zorluk") + ", " + L.T(Ayar.ZorlukAd), "dugme", ac);
            }));
            Erisim.Etiket(z, L.T("Zorluk") + ", " + L.T(Ayar.ZorlukAd), "dugme");
        }
        // Günün maçı kutucuğu (a-tile--gold): değiştiricinin adı, altında Tüy simgesi + "+40 Tüy" (alındıysa ✓ + "Bugün kazandın").
        // r16: ödül değerin sağında mutlak konumdaydı (a-tile), "Long rally" gibi uzun adın üstüne biniyordu; alt satıra indi.
        static int gunlukSonDurum = -1;   // oturumda son kurulan Günün maçı durumu: -1 bilinmiyor, 0 alınmadı, 1 alındı
        VisualElement GunlukKaro()
        {
            var g = Bugun(); var st = Match.STIL[g.stil]; bool alindi = Ayar.ilerleme.GunlukAlindi(g.tarih);
            // 2026-11-11 inceleme (fikir 19:05 #5): kazanınca kutucuk "Bugün kazandın"da bitiyordu; yarına somut, baskısız bir neden yok.
            // Kural tarihten belirlenimli (Gunluk.Bugun): yarının adı yazılır. Geri sayım, "kaçırma" dili, rozet yok.
            string altY = alindi ? L.T("Yarın: {0}", L.T(Gunluk.Bugun(System.DateTime.Now.AddDays(1)).deg.ad)) : L.T("+{0} Tüy", Gunluk.OdulTuy);
            var d = Karo(Ikonlar.Gunes, L.T("Günün maçı"), L.T(g.deg.ad), altY, alindi ? Ikonlar.Tik : Ikonlar.Tuy, GunlukAc,
                L.T("Günün maçı") + ", " + L.T(g.deg.ad) + ", " + L.T("Rakip") + " " + st.isim + ", " + (alindi ? L.T("Bugün kazandın") + ", " + altY : altY), "karo--altin");
            d.AddToClassList("karo--genis"); CipAlt(d, altY);   // 2026-11-29 seçim 2B: altın degrade yerine diğer kutucuklarla aynı parlak cam (Karo); altın yazı kalır
            // 2026-11-30 inceleme (fikir 07:06 #3): maçtan dönünce "+40 Tüy" satırı tek karede "Yarın: …"ya dönüyordu, oyuncu ödülün
            // yerini görmüyordu. Oturumda alınmamış görülüp sonra alınmış kurulursa satır bir kez .6→1 oturur (Dolap deneme etiketi
            // kalıbı, yalnız scale). Soğuk açılışta oynamaz (ilk kurulum yalnız durumu kaydeder); parıltı/ses yok (maç sonu çaldı), azaltta yok.
            if (gunlukSonDurum == 0 && alindi && !Ayar.reduce) { var ca = d.Q(className: "cip-alt"); if (ca != null) { ca.AddToClassList("cip-alt--pop"); ca.schedule.Execute(() => ca.RemoveFromClassList("cip-alt--pop")).StartingIn(16); } }
            gunlukSonDurum = alindi ? 1 : 0;
            // 2026-11-22 inceleme (fikir 07:06 #3): günün rakibinin portresi Oyna durgunken bir kez ısıtılır; Günün maçı sayfası
            // açıldığı karede FBX çizmez (Kariyer şeridi kalıbı, kare başına en çok bir ısıtma).
            if (Portre.RakipHazir(st) == null)
            {
                bool isitti = false;
                d.schedule.Execute(() => { if (isitti || !IsitmaSirasi()) return; isitti = true; Portre.Rakip(st); }).Every(300).Until(() => isitti || d.panel == null);
            }
            return d;
        }

        // Yayın plakası (a-plate): "Sıradaki" kartının yeni biçimi; içerik aynı, dokunuş maç kartını açar (2026-10-26). Rakip rengi yanında adıyla
        // (yalnız renkle değil), yıldızlar dolu/çerçeve biçimiyle ve ekran okuyucuya "1/3 yıldız"; basamak çizgisi biçimle
        // (geçilen dolu limon, şimdiki çizgili desen, gelecek soluk).
        VisualElement SiradakiKart()
        {
            var p = Ayar.ilerleme; int g = p.Siradaki(), tr = KariyerVeri.TurOf(g), i = KariyerVeri.BasOf(g); var kb = KariyerVeri.Al(g); var st = KariyerVeri.Rakip(g);
            bool tamam = p.HepsiBitti;
            var kart = new VisualElement(); kart.AddToClassList("plaka"); kart.AddToClassList("dokunulur"); kart.AddToClassList("plaka--k3");   // 2026-12-22 Konsept 03: plaka yüzeysiz, sahnenin alt gölgesinde (konsept 01)   // 2026-12-02 (fikir 17:07 #1): basınca ölü görünüyordu; Profil kartıyla aynı basma dili (§6.2) // 2026-10-26 (yasin onayı, ekran/inceleme ile aynı davranış): plakaya dokunmak o basamağın maç kartını açar; kariyer
            // bittiyse (sıradaki basamak yok) Kariyer sekmesi.
            // Birleşme (2026-10-26, A + Ar-Ge) titreşimi iki yola da koymuştu; SekmeAc sekme değişince zaten "tick" verir: Kariyer
            // yolunda iki titreşim olmasın diye yalnız maç kartı yolunda.
            kart.AddManipulator(new Clickable(() => { if (tamam) SekmeAc(Sekme.Kariyer); else { Tik(); MacKartAc(g); } }));
            var bas = new VisualElement(); bas.AddToClassList("plaka-ust"); bas.pickingMode = PickingMode.Ignore; kart.Add(bas);
            // 2026-11-16 inceleme (fikir 02:05 #2, docs/arayuz_tasarim_dili.md §8): altın = ödül, turuncu = bas. "Sıradaki maç" bir
            // ödül değil; şeritsiz soluk etiket. Altın hap yalnız "Kariyer tamam" (gerçek ödül anı) kalır.
            var serit = new VisualElement(); serit.AddToClassList("serit"); if (tamam) Doku(serit, Ikonlar.EgikLimonKucuk); else serit.AddToClassList("serit--duz"); serit.pickingMode = PickingMode.Ignore; bas.Add(serit);
            serit.Add(Yazi(Buyuk(L.T(tamam ? "Kariyer tamam" : "Sıradaki maç")), 12, "serit-yazi"));   // 2026-12-22 Konsept 03: küçük limon BÜYÜK etiket   // 2026-11-06 unslop: büyük harf + geniş aralık etiket yerine cümle düzeni
            bas.Add(Yazi(L.T(TurAd(tr)) + " · " + (i + 1) + "/" + KariyerVeri.BASAMAK, 12, "plaka-tur"));
            if (K <= 1.35f) { var pb = Yazi(Buyuk(L.T(kb.yer)), Px(32, 28), "baslik"); pb.AddToClassList("plaka-baslik"); SatirSigdir(pb); kart.Add(pb); }   // 2026-11-16: tek satır (UiOge.SatirSigdir)
            else kart.Add(Baslik(L.T(kb.yer), Px(32, 28), "plaka-baslik"));
            // 2026-12-02 inceleme (fikir 17:07 #6, §7 tek birincil): yer adı 38/32 iken Oyna başlığıyla (40/34) göz için yarışıyordu; 32/28.
            var rk = new VisualElement(); rk.AddToClassList("plaka-meta"); rk.pickingMode = PickingMode.Ignore; kart.Add(rk);
            var sol = new VisualElement(); sol.AddToClassList("plaka-rakip"); sol.pickingMode = PickingMode.Ignore; rk.Add(sol);
            var nok = new VisualElement(); nok.AddToClassList("renk-nokta"); nok.AddToClassList("plaka-nokta"); nok.style.backgroundColor = PlayerView.RakipForma(st); sol.Add(nok);
            sol.Add(Yazi(st.isim + " · " + L.T(st.ad), 14, "plaka-rakip-yazi"));
            rk.Add(UcYildiz(p.Maske(g), 18));
            var bc = Satir("basamak-cubugu"); bc.pickingMode = PickingMode.Ignore; kart.Add(bc);
            for (int j = 0; j < KariyerVeri.BASAMAK; j++)
            {
                var b = new VisualElement(); b.AddToClassList("basamak"); b.pickingMode = PickingMode.Ignore; int gj = KariyerVeri.Global(tr, j);
                bool simdi = gj == g && !tamam; b.AddToClassList(p.Kazanildi(gj) && !simdi ? "basamak--gecti" : simdi ? "basamak--simdi" : "basamak--kilit");
                bc.Add(b);   // 2026-11-16 (§8): şimdiki basamak çizgili turuncu doku yerine açık çerçeve (USS); geçilen limon = senin yolun
            }
            BasamakDolar(bc, tr, tamam);
            Erisim.Etiket(kart, L.T(tamam ? "Kariyer tamam" : "Sıradaki maç") + ", " + L.T(TurAd(tr)) + ", " + L.T(kb.yer) + ", " + L.T("Rakip") + " " + st.isim + " · " + L.T(st.ad) + ", " + L.T(CourtView.SAHA[kb.saha].ad) + ", " + (i + 1) + "/" + KariyerVeri.BASAMAK + ", " + L.T("{0}/3 yıldız", p.Yildiz(g)), "dugme");
            return kart;
        }

        // Basamak dolumu (2026-11-16 inceleme, fikir 02:05 #5): galibiyetten Oyna'ya dönen oyuncu yeni basamağı hazır görüyordu;
        // "ilerledim" anı yoktu (Tennis Clash tur haritası, Badminton League lig çubuğu dönüşte dolar). Oturum içi bellek (yeni
        // tuytop anahtarı yok): aynı turda geçilen sayısı arttıysa yalnız son geçilen basamak soldan sağa 0,35 sn dolar (scale,
        // yerleşim yeniden hesaplanmaz), bitince tek "tick". Soğuk açılışta, tur değişince, kariyer bitince ve hareketi azaltta
        // oynamaz. Maç sonu perdesi kalkmadan başlamaz (en çok 6 sn bekler). Takılma: ayırma yok, tek öğede stil geçişi.
        static int sonTur = -1, sonGecti = -1;
        void BasamakDolar(VisualElement bc, int tr, bool tamam)
        {
            VisualElement yeni = null; int say = 0;
            foreach (var ch in bc.Children()) if (ch.ClassListContains("basamak--gecti")) { say++; yeni = ch; }
            bool oynat = !tamam && !Ayar.reduce && yeni != null && sonTur == tr && sonGecti >= 0 && say > sonGecti;
            sonTur = tr; sonGecti = say;
            if (!oynat) return;
            var b = yeni; b.AddToClassList("basamak--dolar"); b.style.scale = new Scale(new Vector3(0f, 1f, 1f));
            float t0 = Time.realtimeSinceStartup; bool bitti = false;
            b.schedule.Execute(() =>
            {
                if (bitti) return;
                if (b.panel == null) { bitti = true; return; }   // yüzey yeniden kuruldu: yeni öğe son hâlde
                var hud = root.HudKatman; if (hud != null && hud.PerdeVar && Time.realtimeSinceStartup - t0 < 6f) return;
                bitti = true; Kalite.Hareket(); b.style.scale = new Scale(Vector3.one);
                b.schedule.Execute(() => { if (b.panel != null) Yerel.Hap("tick"); }).StartingIn(350);
            }).StartingIn(150).Every(100).Until(() => bitti);
        }

        // 2026-11-28 inceleme (fikir 22:06 #2): Oyna'daki "Sv n ödülü" çubuğu maç dönüşünde son hâliyle kuruluyordu; basamak
        // çubuğu dolarken seviye çubuğu "ilerledim" demiyordu (Brawl Stars kupa yolu, Tennis Clash seviye çubuğu dönüşte dolar).
        // BasamakDolar kalıbı: oturum içi bellek (yeni tuytop anahtarı yok); aynı seviyede (Efsane'de aynı kademede, anahtar
        // 1000 + n) oran arttıysa dolu kısım eski genişlikten yeniye .35 sn ölçeklenir (scale, yerleşim yok), bitince tek "tick".
        // Seviye/kademe değişince, soğuk açılışta ve hareketi azaltta oynamaz; maç sonu perdesi kalkmadan başlamaz (en çok 6 sn).
        // Takılma: ayırma yok, tek öğede stil geçişi.
        static int sonXpAnahtar = -1; static float sonXpOran = -1f;
        void XpDolar(VisualElement cubuk, int anahtar, float oran)
        {
            bool oynat = !Ayar.reduce && sonXpAnahtar == anahtar && sonXpOran >= 0f && oran > sonXpOran + .001f && cubuk.childCount > 0;
            float eski = sonXpOran; sonXpAnahtar = anahtar; sonXpOran = oran;
            if (!oynat) return;
            var d = cubuk[0]; d.AddToClassList("cubuk-dolu--dolar"); d.style.scale = new Scale(new Vector3(Mathf.Clamp01(eski / oran), 1f, 1f));
            float t0 = Time.realtimeSinceStartup; bool bitti = false;
            d.schedule.Execute(() =>
            {
                if (bitti) return;
                if (d.panel == null) { bitti = true; return; }   // yüzey yeniden kuruldu: yeni öğe son hâlde
                var hud = root.HudKatman; if (hud != null && hud.PerdeVar && Time.realtimeSinceStartup - t0 < 6f) return;
                bitti = true; Kalite.Hareket(); d.style.scale = new Scale(Vector3.one);
                d.schedule.Execute(() => { if (d.panel != null) Yerel.Hap("tick"); }).StartingIn(350);
            }).StartingIn(150).Every(100).Until(() => bitti);
        }

        // ---- Hızlı maç alt sayfası ----
        // ---- Seviye yolu (2026-11-10) ----
        // Seviye atlamak bugüne kadar yalnız kilit kaldırıyordu ve sıradaki ödül hiçbir yerde görünmüyordu (Profil'de tek cümle).
        // Kıyas: Fortnite/COD savaş geçidi şeridi (sıradaki ödül hep ekranda), Forza (her seviyede sabit ödül). Tablo sabit ve
        // rastgelesiz: Gear.SvOdul Tüy'ü + o seviyede açılanlar (Karakter.AcilanlarTurlu). 5'in katları "Büyük ödül" etiketiyle
        // (yalnız renk değil). Satır dokunma hedefi değil, okunur liste; tek eylem Kapat (2026-12-02: resimli kart istisna, SvYolResim).
        // 2026-12-05 inceleme (fikir 02:09 #2): yalnız ad yazılıyordu ("Açılır: Cotton, Buzz cut, Bald +2"); "Cotton" bir forma rengi
        // ama kordaj ya da grip gibi okunuyordu. Türü olan öğe "{tür}: {ad}" yazılır, ardışık aynı türde tür bir kez ("Saç modeli:
        // Kazıma, Kel · Forma rengi: Pamuk +2"). Türsüz model öğeleri bugünkü gibi yalnız ad (Profil'deki tür ekiyle aynı kaynak).
        static string SvAcilanOzet(int sv, int azami)
        {
            var tl = Karakter.AcilanlarTurlu(sv); if (tl.Count == 0) return null;
            var sb = new System.Text.StringBuilder(); string onceki = "\0";
            for (int i = 0; i < tl.Count && i < azami; i++)
            {
                string tur = tl[i][0];
                if (i > 0) sb.Append(tur != null && tur == onceki ? ", " : tur != null || onceki != null ? " · " : ", ");
                if (tur != null && tur != onceki) sb.Append(L.T(tur)).Append(": ");
                sb.Append(L.T(tl[i][1])); onceki = tur;
            }
            if (tl.Count > azami) sb.Append(" +").Append(tl.Count - azami);
            return sb.ToString();
        }
        // 2026-12-05 inceleme (fikir 02:09 #1): seviye yolu kozmetiği sayıyor, oyunu değiştiren tek ödülü (aldatıcı vuruş, Aldatma.Liste
        // seviye kapısı) hiç göstermiyordu; oyuncu onu ancak maç sonu "Seviye atladın" satırında öğreniyordu. Muadil: Brawl Stars
        // Kupa Yolu yeni yeteneği kozmetikten ayrı gösterir. O seviyede açılan ilk vuruşun adı (yoksa null); ekipman şartı Aldatma ekranında.
        static string SvYeniVurus(int sv)
        {
            foreach (var t in Aldatma.Liste) if (t.sv == sv) return L.T(t.ad);
            return null;
        }
        VisualElement SvHedefSatir()
        {
            // 2026-11-10: dağıtılmamış gelişim puanı varken satır onu söyler ve Gelişim sayfasını açar (tek "sıradaki iş" satırı;
            // iki satır küçük ekranda Oyna düğmesini iterdi).
            // 2026-11-15 (inceleme, fikir 22:05 #7): puanı bekleten oyuncu maç → XP → seviye ödülü döngüsünün tek göstergesini ana
            // ekranda hiç görmüyordu (Badminton League / Tennis Clash çubuğu hep tutar). Satır yine tek: XP çubuğu ve seviye hep
            // görünür; dağıtılmamış puan varken yalnız sağ blok "+Tüy" yerine "Dağıt (n) ›" olur ve dokunuş Gelişim'i açar.
            // Nokta/rozet yok, yazıyla (YAPMA listesindeki "seviye eşyasına nokta" ile çelişmez).
            int L_, kalan, gerek; Ayar.gear.OyuncuSv(out L_, out kalan, out gerek); if (gerek <= 0) return EfsaneSatir() ?? (Ayar.GelisimBos > 0 ? GelisimSatir() : null);
            int sv = L_ + 1; string vu = SvYeniVurus(sv), ac = vu != null ? L.T("Yeni vuruş: {0}", vu) : SvAcilanOzet(sv, 1);   // 2026-12-05 (#1): vuruş varsa satır onu söyler
            var d = new VisualElement(); d.AddToClassList("sv-hedef");
            var sol = new VisualElement(); sol.AddToClassList("sv-hedef-sol"); sol.pickingMode = PickingMode.Ignore; d.Add(sol);
            sol.Add(Yazi(L.T("Sv {0} ödülü · {1} XP kaldı", sv, gerek - kalan), 14, "kalin"));
            var c2 = Cubuk(kalan / (float)gerek, LIMON, 5); c2.AddToClassList("sv-hedef-cubuk"); sol.Add(c2); XpDolar(c2, sv, kalan / (float)gerek); // 2026-11-20 yasin karar kartı "A · Limon": seviye/XP = limon, turuncu yalnız eylem/seçim (§8)
            var sag = new VisualElement(); sag.AddToClassList("sv-hedef-sag"); sag.pickingMode = PickingMode.Ignore; d.Add(sag);
            string bas = L.T("Sv {0} ödülü · {1} XP kaldı", sv, gerek - kalan);
            if (SvSagGelisim(d, sag, bas)) return d;
            sag.Add(Ikon(Ikonlar.Tuy, 16, ALTIN)); sag.Add(Yazi("+" + Gear.SvOdul(sv), 16, "rakam"));
            // açılan eşya sol blokta, çubuğun altında: sağda dururken 375 pt'te başlığı iki satıra sarıyordu
            if (ac != null && K <= 1.35f) { var a = Yazi(ac, 12, "soluk"); a.AddToClassList("sv-hedef-ac"); sol.Add(a); }
            d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() => { Tik(); SeviyeYoluAc(); }));
            Erisim.Etiket(d, bas + ", " + L.T("+{0} Tüy", Gear.SvOdul(sv)) + (ac != null ? ", " + ac : "") + ", " + L.T("Seviye yolu"), "dugme");
            return d;
        }
        // Dağıtılmamış puan varken sağ blok (2026-11-15): "Dağıt (n) ›", dokunuş Gelişim; true = satır hazır.
        // 2026-11-29 inceleme (fikir 07:08 #6): seviye atlayıp menüye dönünce sağ blok "+Tüy"den "Dağıt (n) ›"e geçişsiz dönüyordu,
        // puan çoğu zaman fark edilmeden bekliyordu (Tennis Clash yükseltme oku bir kez zıplar). Oturum içi bellek (yeni tuytop anahtarı
        // yok): puan öncekinden arttıysa, maç sonu perdesi kalkınca kenar .6 sn limon ışır + tick. Tek sefer, nabız yok; soğuk açılışta
        // ve hareketi azaltta yok. Takılma: tek öğede sınıf geçişi, ayırma yalnız o tek seferde.
        static int sonGelBos = -1;
        bool SvSagGelisim(VisualElement d, VisualElement sag, string bas)
        {
            int bos = Ayar.GelisimBos; bool isik = !Ayar.reduce && sonGelBos >= 0 && bos > sonGelBos; sonGelBos = bos;
            if (bos <= 0) return false;
            d.AddToClassList("sv-hedef--gelisim"); if (isik) GelIsik(d);
            sag.Add(Yazi(L.T("Dağıt ({0})", bos) + " ›", 15, "kalin"));
            d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() => { Tik(); GelisimAc(); }));
            Erisim.Etiket(d, bas + ", " + L.T("Dağıtılacak puan: {0}", bos) + ", " + L.T("Gelişim: oyuncunu güçlendir"), "dugme");
            return true;
        }
        void GelIsik(VisualElement d)
        {
            float t0 = Time.realtimeSinceStartup; bool bitti = false;
            d.schedule.Execute(() =>
            {
                if (bitti) return;
                if (d.panel == null) { bitti = true; return; }
                var hud = root.HudKatman; if (hud != null && hud.PerdeVar && Time.realtimeSinceStartup - t0 < 6f) return;
                bitti = true; d.AddToClassList("sv-hedef--isik"); Yerel.Hap("tick");
                d.schedule.Execute(() => d.RemoveFromClassList("sv-hedef--isik")).StartingIn(600);
            }).StartingIn(150).Every(100).Until(() => bitti);
        }
        // Sv 30'dan sonra satır boş kalıyordu (2026-11-10 Efsane kademeleri, Gear.EFSANE_XP): aynı kalıp, sıradaki kademe ve +300 Tüy.
        VisualElement EfsaneSatir()
        {
            int n, kalan; if (!Ayar.gear.EfsaneIlerleme(out n, out kalan)) return null;
            string bas = L.T("Efsane {0} · {1} XP kaldı", n + 1, Sayi(Gear.EFSANE_XP - kalan));
            var d = new VisualElement(); d.AddToClassList("sv-hedef");
            var sol = new VisualElement(); sol.AddToClassList("sv-hedef-sol"); sol.pickingMode = PickingMode.Ignore; d.Add(sol);
            sol.Add(Yazi(bas, 14, "kalin"));
            var c2 = Cubuk(kalan / (float)Gear.EFSANE_XP, ALTIN, 5); c2.AddToClassList("sv-hedef-cubuk"); sol.Add(c2); XpDolar(c2, 1000 + n, kalan / (float)Gear.EFSANE_XP);
            var sag = new VisualElement(); sag.AddToClassList("sv-hedef-sag"); sag.pickingMode = PickingMode.Ignore; d.Add(sag);
            if (SvSagGelisim(d, sag, bas)) return d;
            sag.Add(Ikon(Ikonlar.Tuy, 16, ALTIN)); sag.Add(Yazi("+" + Gear.EFSANE_TUY, 16, "rakam"));
            d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() => { Tik(); SeviyeYoluAc(); }));
            Erisim.Etiket(d, bas + ", " + L.T("+{0} Tüy", Gear.EFSANE_TUY) + ", " + L.T("Seviye yolu"), "dugme");
            return d;
        }
        void SeviyeYoluKur()
        {
            var c = AltSayfaKur(L.T("Seviye yolu"));
            int L_, kalan, gerek; Ayar.gear.OyuncuSv(out L_, out kalan, out gerek);
            // 2026-12-24 seviye ödülünü katla (ReklamYerleri.cs, Core/ReklamKatla): seviye anında katlanmayan ödül burada alınana kadar bekler.
            { var skb = SeviyeKatlaDugme(L_, () => { if (gez.AcikAltSayfa == Gezinti.SEVIYE) SeviyeYoluKur(); }); if (skb != null) { skb.style.marginBottom = 8; c.Add(skb); } }
            int en, ek_; bool ef = Ayar.gear.EfsaneIlerleme(out en, out ek_);
            // 2026-12-05 (fikir 02:09 #3): Sv 30 altında başlık + çubuk kalktı, ilerleme sıradaki kartta (SvYolKart).
            if (gerek <= 0) c.Add(Yazi(en > 0 ? L.T("Sv 30 · Efsane {0}", en) : L.T("Sv 30 · en üst seviye"), 16, "kalin"));
            if (gerek <= 0 && ef)
            {
                // Sv 30: liste boş kalırdı; sayfa Efsane kademesini anlatır (tek kart, sabit ödül, rastgelelik yok).
                var cb = Cubuk(ek_ / (float)Gear.EFSANE_XP, ALTIN, 8); cb.style.marginTop = 8; cb.style.marginBottom = 4; c.Add(cb);
                var k = new VisualElement(); k.AddToClassList("sv-yol"); k.AddToClassList("sv-yol--buyuk"); k.AddToClassList("sv-yol--siradaki");
                var no = Yazi((en + 1).ToString(), 24, "kalin"); no.AddToClassList("sv-yol-no"); k.Add(no);
                var or2 = new VisualElement(); or2.AddToClassList("esnek-yatay"); k.Add(or2);
                or2.Add(Yazi(L.T("Efsane {0} · {1} XP kaldı", en + 1, Sayi(Gear.EFSANE_XP - ek_)), 14, "kalin"));
                var sg = Satir(); sg.Add(Ikon(Ikonlar.Tuy, 16, ALTIN)); sg.Add(Yazi("+" + Gear.EFSANE_TUY, 16, "rakam")); k.Add(sg);
                Erisim.Etiket(k, L.T("Efsane {0} · {1} XP kaldı", en + 1, Sayi(Gear.EFSANE_XP - ek_)) + ", " + L.T("+{0} Tüy", Gear.EFSANE_TUY), "metin");
                var ea = Yazi(L.T("Sv 30'dan sonra her {0} XP bir Efsane kademesi ve {1} Tüy verir. Kademe yalnız gösteriştir: güç ya da kapı açmaz.", Sayi(Gear.EFSANE_XP), Gear.EFSANE_TUY), 15, "soluk"); ea.style.whiteSpace = WhiteSpace.Normal; ea.style.marginBottom = 8;
                c.Add(ea); c.Add(k); return;
            }
            var acik = Yazi(L.T("Her seviye Tüy ve bir gelişim puanı verir, 5'in katları büyük ödül. Açılanlar Dolap ve Atölye'de seni bekler."), 15, "soluk"); acik.style.whiteSpace = WhiteSpace.Normal; acik.style.marginBottom = 8; c.Add(acik);
            // 2026-11-26 inceleme (fikir 22:06 #3, §7.4 kademeli açma): Sv 1'deki oyuncu 29 eşit kartı alt alta kaydırıyordu; asıl
            // soru "sıradaki ne, büyük ödül ne zaman". Sıradaki 5 seviye görünür, altında tek satır "Sv n–30'u
            // göster ›": dokununca satır kalkar, kalan kartlar sırayla aynı sayfaya eklenir (yeni sayfa yok). Kurulumda 29 yerine 5 kart.
            // Ardışık 5 seviyede her zaman bir 5'in katı olduğundan sonraki büyük ödül bu beşin içindedir; ayrı kart gerekmez.
            int son5 = System.Math.Min(30, L_ + 5);
            for (int sv = L_ + 1; sv <= son5; sv++) SvYolKart(c, sv, L_, true);
            if (son5 < 30)
            {
                VisualElement hepsi = null;
                hepsi = Dugme(L.T("Sv {0}–30'u göster", son5 + 1) + "  ›", () =>
                {
                    // 2026-11-28 inceleme (fikir 17:06 #4): 25 kart bir karede duvar gibi beliriyordu. Profil "Tümünü göster" ile aynı
                    // giriş (ilk 8 kart 30 ms arayla .18 sn, 8 pt; kalanı ekranın altında, anında). Yalnız opacity/translate; hareketi azaltta yok.
                    hepsi.RemoveFromHierarchy();
                    var yeni = new System.Collections.Generic.List<VisualElement>();
                    for (int sv = son5 + 1; sv <= 30; sv++) yeni.Add(SvYolKart(c, sv, L_, false));
                    if (!Ayar.reduce) Kademeli(yeni, 0, 30, .18f, 8, 8);
                }, "kucuk-dugme");
                hepsi.style.alignSelf = Align.FlexStart; hepsi.style.marginTop = 8; c.Add(hepsi);
            }
        }
        // 2026-11-26 inceleme (fikir 22:06 #2, OYUNCUYU GÖSTER): seviye yolu yalnız yazıydı, oyuncu açılacak eşyayı okuyup hayal
        // ediyordu (muadil: Brawl Stars / Clash Royale ödül yolu ödülün kendisini resimle gösterir). Yalnız sıradaki 5 kartta, o
        // seviyede açılan ilk resimli kozmetiğin (baş, sırt, kol, bel, ayak) küçük resmi sağda. Kaynak Dolap kartlarının önbelleği
        // (Portre.DeneHazir); yoksa aynı sıralı kuyruk (KucukSiraya: kare başına en çok bir figür, kaydırırken beklenir). Tip ve
        // hareketler resimsiz kalır (küçük resim kaynağı yok).
        static readonly string[] SV_RESIM_KAT = { Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.YUZ, Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK, Kozmetik.BIYIK };
        VisualElement SvYolKart(VisualElement c, int sv, int L_, bool resimli)
        {
            bool buyuk = sv % 5 == 0; string ac = SvAcilanOzet(sv, 3), vu = SvYeniVurus(sv);
            var k = new VisualElement(); k.AddToClassList("sv-yol"); if (buyuk) k.AddToClassList("sv-yol--buyuk"); if (sv == L_ + 1) k.AddToClassList("sv-yol--siradaki"); c.Add(k);
            // 2026-11-28 inceleme (fikir 22:06 #3, §10.3 basamaklar 12/14/16/24): numara 20 idi; büyük ödül kartında 24 (kartın
            // kahramanı), diğerlerinde 16. "Açılır" 13 → 14, açıklamalar 13 → 12, başlık 15 → 16, Efsane numarası 18 → 24.
            var no = Yazi(L.T("Sv {0}", sv), buyuk ? 24 : 16, "rakam"); no.AddToClassList("sv-yol-no"); k.Add(no);
            var orta = new VisualElement(); orta.AddToClassList("sv-yol-orta"); k.Add(orta);
            var tr = new VisualElement(); tr.AddToClassList("sv-yol-tuy"); orta.Add(tr);
            tr.Add(Ikon(Ikonlar.Tuy, 16, ALTIN)); tr.Add(Yazi(L.T("+{0} Tüy", Gear.SvOdul(sv)), 16, "kalin"));
            if (buyuk) { var be = Yazi(L.T("Büyük ödül"), 12, "sv-yol-etiket"); tr.Add(be); }
            // Yeni vuruş Tüy satırının altında ilk satır, kalın (3'lük kozmetik özet sınırına sayılmaz).
            if (vu != null) { var vy = Yazi(L.T("Yeni vuruş: {0}", vu), 14, "kalin"); vy.style.whiteSpace = WhiteSpace.Normal; orta.Add(vy); }
            // 2026-12-05 inceleme (ikinci göz, r344): tür etiketleri gelince "Açılır: Forma rengi: Pamuk" çift iki nokta ve 375 pt'te üç
            // satır oluyordu; kartta "Açılır:" öneki düştü (sayfa açıklaması "Açılanlar Dolap ve Atölye'de" diyor), erişim etiketinde kalır.
            if (ac != null) { var ay = Yazi(ac, 14, "soluk"); ay.style.whiteSpace = WhiteSpace.Normal; orta.Add(ay); }
            // 2026-12-05 inceleme (fikir 02:09 #3, §7 + renk körlüğü): "neredeyim" sayfanın üstünde (başlık + çubuk), "sıradaki ne" aşağıda
            // kartlardaydı; sıradaki kart yalnız kenar tonuyla belliydi ve büyük ödülün altın kenarıyla yarışıyordu. İlerleme artık
            // sıradaki kartın içinde: "{n} XP kaldı" + limon çubuk (yazı + çubuk, yalnız renk değil). Büyük ödül kenarı kalktı (24 pt
            // numara + "Büyük ödül" etiketi taşıyor); sayfada tek altın çerçeve.
            string xpYazi = null;
            if (sv == L_ + 1)
            {
                int l2, kalan, gerek; Ayar.gear.OyuncuSv(out l2, out kalan, out gerek);
                if (gerek > 0)
                {
                    xpYazi = L.T("{0} XP kaldı", Sayi(gerek - kalan));
                    var xy = Yazi(xpYazi, 12, "soluk"); xy.style.marginTop = 4; orta.Add(xy);
                    var cb = Cubuk(kalan / (float)gerek, LIMON, 5); cb.style.marginTop = 4; orta.Add(cb);
                }
            }
            Erisim.Etiket(k, L.T("Sv {0}", sv) + ", " + (buyuk ? L.T("Büyük ödül") + ", " : "") + L.T("+{0} Tüy", Gear.SvOdul(sv)) + (vu != null ? ", " + L.T("Yeni vuruş: {0}", vu) : "") + (ac != null ? ", " + L.T("Açılır: {0}", ac) : "") + (xpYazi != null ? ", " + xpYazi : ""), "metin");
            if (resimli) SvYolResim(k, sv);
            return k;
        }
        void SvYolResim(VisualElement k, int sv)
        {
            foreach (var kat in SV_RESIM_KAT)
                foreach (var o in Kozmetik.Acilan(kat, sv))
                {
                    var im = new Image { scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; im.AddToClassList("sv-yol-resim"); im.userData = o.id; k.Add(im);
                    var hazir = Portre.DeneHazir(kat, o.id); if (hazir != null) im.image = hazir; else KucukSiraya(im, kat, o.id);
                    // 2026-12-02 inceleme (fikir 12:06 #2): resim "bana dokun" diyordu ama kart okunur listeydi; Profil'deki aynı ödül
                    // satırı ve seviye anı eşyayı oyuncunun üstünde deniyor. Yalnız resimli kart dokunulur (aynı yol: SekmeAc alt
                    // sayfayı da kapatır, SeviyeDene doğru Dolap sayfasını açar). "Dene ›" yazısı yok: resim + erişim etiketi.
                    string dn = kat + "|" + o.id; k.AddToClassList("dokunulur");
                    k.AddManipulator(new Clickable(() => { Tik(); SekmeAc(Sekme.Soyunma); SeviyeDene(dn); }));
                    var eb = k.userData as ErisimBilgi; if (eb != null) { eb.rol = "dugme"; eb.etiket += ", " + L.T("Dolap'ta dene"); }
                    return;
                }
        }

        void HizliKur()
        {
            var c = AltSayfaKur(L.T("Hızlı maç"));
            // 2026-12-22 Konsept 03 faz 1 (konsept 01 "Hızlı maç"): tepede seçili sahanın görsel bandı; saha değişince sayfa yeniden kurulur.
            { int si = System.Array.IndexOf(CourtView.SIRA, Ayar.saha); string sad = si >= 0 ? L.T(SAHA_KISA[si]) : L.T("Hızlı maç");
              string rk = GameRoot.HizliSecili() != null ? L.T("Rakip") + " · " + KariyerVeri.Stil[GameRoot.HizliSecili()].isim : L.T("Rastgele rakip");
              var bnt = GorselBant(K3Saha(Ayar.saha), L.T("Saha"), sad, rk); bnt.AddToClassList("k3-bant--sayfa"); c.Add(bnt); }
            // 2026-11-30 inceleme (fikir 12:06 #1): zorluk/uzunluk seçimi sayfayı kurmadan yerinde değişir; düğmenin özet satırı da yerinde.
            // 2026-12-03 inceleme (fikir 17:06 #2): rakip çipi de aynı yoldan; tam alt sayfa kurulumu ve büyük yazıda kaydırma sıçraması kalktı.
            VisualElement oy = null;
            System.Action ozetYaz = () => { OyunSecimKirlet(); if (oy == null) return; var al = oy.Q<Label>(null, "dugme-alt"); if (al != null) al.text = HizliOzet(); Erisim.Etiket(oy, L.T("Hızlı maç oyna") + (al != null ? ", " + al.text : ""), "dugme"); };
            RakipSatir(c, ozetYaz);
            OyunSecenek(c, true, ozetYaz);
            AltEylem(oy = Dugme(L.T("Hızlı maç oyna"), () =>
            {
                gez.Kapat(Gezinti.HIZLI); Uygula(gez.sekme, false);   // 2026-11-21 (fikir 22:06 #1): ilk maça giden her yolda bir kez sorulur; sayfa kapatılırsa mod yazılmaz
                HareketOnce(() => { Ayar.kariyerModu = false; Ayar.GearHesap(); Ayar.KaydetSonra(); root.Oyna(); });
            }, "dugme--birincil", K > 1.35f ? null : HizliOzet(), 19));   // 2026-11-07 (UX2): büyük yazıda özet satırı CTA'yı 3 satıra büyütüp listeyi daraltıyordu; seçimler çiplerde zaten görünür
        }

        // Hızlı maç rakibi (2026-11-11 inceleme, fikir 22:05 #1): rakip yalnız rastgeleydi, oyuncu "file ustasına karşı nasıl
        // oynanır"ı çalışamıyordu. "Rastgele" (varsayılan, bugünkü davranış) + havuzdaki tarzlar: ilk üç ve kariyerde yendiklerin;
        // yenilmemiş tarz listede yok (kilitli kalabalık değil). Çipte rakibin adı, altında tarzı; seçili turuncu + ✓ (Cip).
        // Satır sarar (cip-sarar), büyük yazıda çipler alt alta iner. Altında tek soluk satır: kariyerin listeyi büyüttüğü.
        // 2026-12-03 (fikir 17:06 #2): seçim yerinde (SecimYerinde: çerçeve + ✓); erişim adı çipin kendi metni (rakip adı çevrilmez,
        // L.T'den geçmesin diye SecimYerinde'ye ad tablosu verilmez). Dokunuşta ayırma bir ✓ ikonu ve özet dizesi.
        void RakipSatir(VisualElement c, System.Action sonra)
        {
            c.Add(Grup(L.T("Rakip")));
            var r = Satir(); r.AddToClassList("cip-sarar"); r.AddToClassList("cip-iki"); c.Add(r);
            string sec = GameRoot.HizliSecili(); var ids = new System.Collections.Generic.List<string> { "" }; var et = new System.Collections.Generic.List<string>();
            foreach (var id in KariyerVeri.HizliHavuz(Ayar.ilerleme)) ids.Add(id);
            for (int i = 0; i < ids.Count; i++)
            {
                string sid = ids[i], ad, alt; int no = i;
                if (i == 0) { ad = L.T("Rastgele"); alt = L.T("her maç başka"); }
                else
                {
                    var st = KariyerVeri.Stil[sid]; ad = st.isim;
                    int kG, kY; alt = Ayar.Karne(sid, out kG, out kY) ? L.T(st.ad) + " · " + kG + "–" + kY : L.T(st.ad);   // karne (fikir 23:05 #2): sayıyla, renkle değil
                }
                et.Add(ad + ", " + alt);
                r.Add(Cip(ad, i == 0 ? sec == null : sec == sid, () =>
                {
                    Ayar.hizliRakip = sid; Ayar.KaydetSonra(); SecimYerinde(r, no, null, null, BOS_AD);
                    for (int j = 0, k = 0; j < r.childCount; j++) { var d = r[j]; if (d.ClassListContains("segment-thumb")) continue; if (k < et.Count) Erisim.Etiket(d, et[k], "dugme", k == no); k++; }
                    if (sonra != null) sonra();
                }, alt));
            }
            // 2026-11-14 inceleme (fikir 02:05 #4): not havuz tamken de yazıyordu; yalnız kariyerde yenilmemiş rakip kaldıysa.
            // 2026-12-03 (fikir 17:06 #2): 13 → 12 soluk (§10 basamağı).
            if (KariyerVeri.HizliHavuzEksik(Ayar.ilerleme)) { var n = Yazi(L.T("Kariyerde yendiğin rakipler buraya eklenir."), 15, "soluk"); n.style.whiteSpace = WhiteSpace.Normal; c.Add(n); }
        }
        static readonly string[] BOS_AD = new string[0];

        void AltSayfaYenidenKur(string altS) { if (altS == Gezinti.SEVIYE) SeviyeYoluKur(); else if (altS == Gezinti.GELISIM) GelisimKur(); else if (altS == Gezinti.KART) MacKartKur(); else if (altS == Gezinti.YUVA) YuvaSayfaKur(); else if (altS == Gezinti.DRIL) DrilKartKur(); else if (altS == Gezinti.GUNLUK) GunlukKartKur(); else if (altS == Gezinti.SEC) OyuncuSecKur(); else if (altS == Gezinti.HAREKET) HareketSecKur(); else if (altS == Gezinti.SONSUZ) SonsuzKur(); else HizliKur(); }

        // Alt sayfa iskeleti (Hızlı maç ve kariyer maç kartı ortak, 2026-10-26): tutamak (aşağı çekince kapanır, iOS kalıbı;
        // ayrıca Kapat, Geri ve zemine dokunma), başlık, kaydırmalı gövde. Dönüş: gövdenin içerik kabı.
        VisualElement AltSayfaKur(string baslik)
        {
            altAcildi = Time.realtimeSinceStartup;   // KucukTara giriş geçişi bitene kadar figür çizmez (2026-12-05)
            altKatman.Clear(); altSayfa = new VisualElement(); altSayfa.AddToClassList("alt-sayfa"); altSayfa.style.paddingBottom = altBosluk + 16; altKatman.Add(altSayfa);
            var tut = new VisualElement(); tut.AddToClassList("tutamak-alan"); var cz = new VisualElement(); cz.AddToClassList("tutamak"); cz.pickingMode = PickingMode.Ignore; tut.Add(cz); altSayfa.Add(tut);
            // 2026-11-11 inceleme (fikir 19:05 #1): tutamak sürüklemede sayfayı hiç kaydırmıyor, 60 px'te bir anda kapatıyordu ("bozuk"
            // sanılıyordu). Artık sayfa parmakla iner, zemin karartması aynı oranda solar; bırakınca yüksekliğin %25'i ya da hızlı fiske
            // (~900/sn) aşağı kayıp kapatır, değilse USS geçişiyle (.22 sn ease-out) yerine yaylanır (iOS sheet kalıbı, HIG Sheets).
            var sayfaV = altSayfa;
            float basY = 0, sonY = 0, sonT = 0, hiz = 0; bool cek = false;
            tut.RegisterCallback<PointerDownEvent>(e => { basY = sonY = e.position.y; sonT = Time.unscaledTime; hiz = 0; cek = true; tut.CapturePointer(e.pointerId); AltSurukle(sayfaV, 0, true); });
            tut.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (!cek) return; float y = e.position.y, tn = Time.unscaledTime, dt = tn - sonT;
                if (dt > 0.0001f) hiz = Mathf.Lerp(hiz, (y - sonY) / dt, 0.5f); sonY = y; sonT = tn;
                AltSurukle(sayfaV, Mathf.Max(0, y - basY), true);
            });
            System.Action<int> birak = pid =>
            {
                if (!cek) return; cek = false; if (tut.HasPointerCapture(pid)) tut.ReleasePointer(pid);
                float dy = Mathf.Max(0, sonY - basY), h = Mathf.Max(1, sayfaV.resolvedStyle.height);
                if (dy > h * 0.25f || (hiz > 900 && dy > 12)) AltKapatKay(); else AltSurukle(sayfaV, 0, false);
            };
            tut.RegisterCallback<PointerUpEvent>(e => birak(e.pointerId));
            tut.RegisterCallback<PointerCancelEvent>(e => birak(e.pointerId));
            var bas = Satir("arali"); altSayfa.Add(bas);
            // 2026-11-05 unslop: başlık içerik genişliğinde kalıp Kapat'ın yanında iki satıra kırılıyordu ("Köşe / smacı"); kalan
            // genişliği alır, Kapat daralmaz.
            var t = Yazi(Buyuk(baslik), 22, "sayfa-baslik"); Erisim.Etiket(t, baslik, "baslik"); t.style.flexGrow = 1f; t.style.flexShrink = 1f; t.style.minWidth = 0f; t.style.marginRight = 12f; bas.Add(t);   // 2026-12-22 Konsept 03: dar italik BÜYÜK
            // 2026-11-30 (yasin, ana ekran görseli: "close butonları güzel bir tasarımla çarpı işareti olabilir"): "Kapat" yazılı küçük
            // düğme yerine üst çubuktaki haplarla aynı açık parlak yuvarlak yüzeyde mürekkep çarpı (44 pt). Ekran okuyucu adı "Kapat".
            var kp = new VisualElement(); kp.AddToClassList("dugme"); kp.AddToClassList("ikon-dugme"); kp.AddToClassList("kapat-dugme"); Doku(kp, Ikonlar.JoleAcik); kp.Add(Ikon(Ikonlar.Carpi, 18, KOYU));
            kp.AddManipulator(new Clickable(() => { Tik(kp); AltKapatKay(); })); Erisim.Etiket(kp, L.T("Kapat"), "dugme"); kp.style.flexShrink = 0f; bas.Add(kp);
            var sv = Kaydirma(altSayfa, false, false); sv.AddToClassList("alt-kaydir");   // kendi solması aşağıda (alt sayfa rengi)
            // 2026-11-07 (UX2): içerik görünen alandan uzunsa altta solma; sona kaydırınca kalkar (kaydırılabilir olduğu belli olsun).
            var sol = new Image { image = Ikonlar.Solma, scaleMode = ScaleMode.StretchToFill }; sol.AddToClassList("kaydir-solma"); sol.pickingMode = PickingMode.Ignore; sv.hierarchy.Add(sol);
            System.Action solGuncelle = () => { var vs = sv.verticalScroller; bool kalan = vs.highValue > 2 && vs.value < vs.highValue - 2; var ds = kalan ? DisplayStyle.Flex : DisplayStyle.None; if (sol.resolvedStyle.display != ds) sol.style.display = ds; };
            sv.verticalScroller.valueChanged += v => solGuncelle(); sv.RegisterCallback<GeometryChangedEvent>(e => solGuncelle()); sv.contentContainer.RegisterCallback<GeometryChangedEvent>(e => solGuncelle());
            return sv.contentContainer;
        }

        // Zorluk, maç uzunluğu (ve istenirse saha): Ayarlar ile Hızlı maç aynı işleyiciyi paylaşır (aynı anahtarlar).
        void OyunSecenek(VisualElement c, bool saha, System.Action sonra = null)
        {
            // 2026-11-07 inceleme (fikir 00:03 #3): zorluk Ayarlar'dan kalktı; "bu maç nasıl olsun" kararı, oynamadan hemen önce
            // görülen iki yerde kalır (Hızlı maç sayfası, kariyer kartı). Ayarlar'da değişip kariyeri sessizce değiştirmiyor.
            if (saha) { c.Add(Grup(L.T("Zorluk")));
            var z = Satir(); z.AddToClassList("sigdir-grup"); c.Add(z);
            // 2026-11-05 unslop incelemesi (yasin "yap"): açıklama çipin içindeydi, çipler üç satıra kırılıyordu; "Kolay · topa kendin
            // gidersin" de ters okunuyordu (Kolay'da koşu otomatik). Çipte kısa ad, seçilenin açıklaması altında tek soluk satır.
            ZorlukSatir(z, c, true, sonra); }
            c.Add(Grup(L.T("Maç uzunluğu")));
            var u = Satir(); c.Add(u); UzunlukSatir(u, c, sonra);
            if (!saha) return;
            if (sahaAcik) c.Add(Grup(L.T("Saha")));   // kapalıyken satırın kendisi "Saha: …" der
            // 2026-11-07 inceleme (fikir 02:06 #5, defter): saha 2×2 yazı çipiydi ("Okul (ahşap)" parantezli) ve sahanın neye
            // benzediğini söylemiyordu. Şimdi tek sıra çip (2026-11-26 Neon salon ile beş); her birinde sahanın kendi renkleriyle çizilmiş küçük kort (çevre,
            // mat, file çizgisi; okulda tahta çizgileri, gecede yıldız) ve kısa ad. Seçili çip turuncu + ✓ (yalnız renk değil).
            // Doku yok: renkler CourtView.SAHA'dan, saha rengi değişince önizleme de değişir. Dar ekranda/büyük yazıda Sigdir küçültür.
            // 2026-11-28 (yasin: "ux olarak sıkıntılı kısımları çıkar"): Hızlı maçta dört seçim grubu vardı; saha en az değiştirilen.
            // Kapalı gelir: "Saha · Neon ›" değer satırı son seçimi söyler, dokununca çipler açılır (kademeli açma, §7). Seçim zaten kalıcı.
            int si = System.Array.IndexOf(CourtView.SIRA, Ayar.saha); string sAd = si >= 0 ? L.T(SAHA_KISA[si]) : "";
            var s1 = Satir(); s1.AddToClassList("sigdir-grup"); s1.AddToClassList("saha-izgara");   // adlar tek ölçüde (SigdirOlc grup); 2026-12-18 yedi saha: 4 + 3 ızgara
            if (!sahaAcik) { var ac = GitSatir(L.T("Saha"), sAd, () => { sahaAcik = true; Degisti(true); }); ac.style.marginTop = 12; c.Add(ac); return; }
            c.Add(s1);
            for (int i = 0; i < CourtView.SIRA.Length; i++)
            {
                string id = CourtView.SIRA[i]; var sh = CourtView.SAHA[id];
                var d = Cip(L.T(SAHA_KISA[i]), Ayar.saha == id, () => { Ayar.saha = id; Ayar.KaydetSonra(); root.SahaSecildi(); Degisti(true); });
                d.style.paddingLeft = d.style.paddingRight = 4f; d.style.minHeight = 44f;
                Erisim.Etiket(d, L.T(sh.ad), "dugme", Ayar.saha == id, false);
                var ic = d.Q(null, "cip-ic"); var alt = new VisualElement(); alt.style.flexDirection = FlexDirection.Row; alt.style.alignItems = Align.Center; alt.pickingMode = PickingMode.Ignore;
                while (ic.childCount > 0) { var ch = ic[0]; ic.RemoveAt(0); alt.Add(ch); }
                ic.style.flexDirection = FlexDirection.Column; ic.Add(MiniSaha(sh)); ic.Add(alt);
                Sigdir(d); s1.Add(d);
            }
        }
        static bool sahaAcik;   // oturum içinde açık kalır (çip seçimi sayfayı yeniden kurar)
        public void HizliSahaAc() { sahaAcik = true; HizliMacAc(); }   // ekran turu: saha çipleri açık (saha_secim karesi)
        static readonly string[] SAHA_KISA = { "Neon", "Salon", "Turnuva", "Okul", "Gece", "Kulüp", "Sokak" };   // CourtView.SIRA sırası; uzun ad erişim etiketinde
        // Küçük kort (2026-12-18, yasin: "sahalar dikine çizgi şeklinde olmamalı kural standartı ne şekilde ise öyle olmalı"): önizleme
        // bir çerçeve ve ortada tek dikey çizgiydi. Şimdi oyundaki kortla aynı kaynaktan (Court.Cizgiler) ölçekli BWF çizgileri: dip ve
        // yan sınırlar, tekler yan çizgisi, kısa servis, çiftler uzun servis, orta çizgi; file ortada direkten direğe. Yatay duruş:
        // kortun boyu sağa uzanır. Çizgi gerçekte 4 cm, burada en az 0,6 nokta (okunur kalsın).
        static VisualElement MiniSaha(Saha sh)
        {
            const float KW = 36f, KH = KW * Court.CW / Court.L;   // 36 × 16,4: gerçek en-boy (13,40 × 6,10)
            var cev = new VisualElement(); cev.pickingMode = PickingMode.Ignore; cev.style.width = 44f; cev.style.height = 26f; cev.style.marginBottom = 4f;
            cev.style.backgroundColor = Kit.Hex(sh.cevre); cev.style.borderTopLeftRadius = cev.style.borderTopRightRadius = cev.style.borderBottomLeftRadius = cev.style.borderBottomRightRadius = 5f;
            cev.style.alignItems = Align.Center; cev.style.justifyContent = Justify.Center; cev.style.overflow = Overflow.Hidden;
            var kort = new VisualElement(); kort.pickingMode = PickingMode.Ignore; kort.style.width = KW; kort.style.height = KH; kort.style.backgroundColor = Kit.Hex(sh.kort);
            var cizgi = sh.neon ? new Color(.6f, 1, 1, .95f) : new Color(1, 1, 1, .85f);
            System.Action<VisualElement, float, float, float, float, Color> kutu = (p, l, t, wd, ht, c) =>
            {
                var e = new VisualElement(); e.pickingMode = PickingMode.Ignore; e.style.position = Position.Absolute;
                e.style.left = l; e.style.top = t; e.style.width = wd; e.style.height = ht; e.style.backgroundColor = c; p.Add(e);
            };
            if (sh.tahta) for (int i = 1; i < 6; i++) kutu(kort, 0, i * KH / 6, KW, .5f, new Color(0, 0, 0, .1f));   // lameller kortun boyunca, sönük
            const float IN = .6f;
            foreach (var r in Court.Cizgiler())
            {   // dikdörtgen (x eni, y boyu, m) → önizleme (sol = boy, üst = en)
                float l = r[1] / Court.L * KW, t = r[0] / Court.CW * KH, wd = (r[3] - r[1]) / Court.L * KW, ht = (r[2] - r[0]) / Court.CW * KH;
                if (wd < IN) { l = Mathf.Min(l, KW - IN); wd = IN; }
                if (ht < IN) { t = Mathf.Min(t, KH - IN); ht = IN; }
                kutu(kort, l, t, wd, ht, cizgi);
            }
            kutu(kort, KW / 2 - .4f, -1f, .8f, KH + 2f, new Color(cizgi.r, cizgi.g, cizgi.b, .6f));   // file, direkler yan çizgide
            cev.Add(kort);
            if (sh.komsu) foreach (float yy in new[] { 1.2f, 26f - 1.2f - .6f }) kutu(cev, 4f, yy, KW, .6f, new Color(1, 1, 1, .35f));   // komşu kortların yan çizgisi
            if (sh.neon) { cev.style.borderBottomWidth = 2f; cev.style.borderBottomColor = new Color(1, .31f, .78f, .9f); }   // neon: camgöbeği çizgi, pembe kenar ışığı
            if (sh.ad == "Gece") for (int k = 0; k < 2; k++) { var y = new VisualElement(); y.pickingMode = PickingMode.Ignore; y.style.position = Position.Absolute; y.style.width = y.style.height = 2f; y.style.top = 2f; y.style.left = 5f + k * 30f; y.style.backgroundColor = new Color(1, .95f, .7f, .9f); cev.Add(y); }
            return cev;
        }

        // Zorluk çipleri (2026-11-05, Ayar.zorluk notu): Hızlı maç ve kariyer kartı aynı satırı kullanır (Ayarlar 2026-11-07'de çıktı). Dört kısa ad tek
        // satırda; seçilenin açıklaması altında tek soluk satır (unslop: açıklama çipe girmez). Koşu yardımı ayrı açma/kapama
        // değil, Zor ile Usta'yı ayıran şey (eski "Koşu yardımı açık/Kapalı" satırı buraya katıldı).
        // 2026-11-14 (yasin: "zorluk seviyesi rakibin zorluğunu ifade etsin"): açıklamalar yalnız rakibi anlatır; koşu Ayarlar ›
        // Oyuncu hareketi (Ayar.hareket, HAREKET_ACIK).
        static readonly string[] ZORLUK_ACIK = {
            "Rakip yavaş, sık hata yapar; geride kalınca gevşer",
            "Rakip dengeli; geride kalınca biraz gevşer",
            "Rakip hızlı, az hata yapar",
            "Rakip en güçlü hâlinde; hiç gevşemez" };
        internal static readonly string[] HAREKET_ACIK = {
            "Oyuncun topa kendisi koşar, sen yalnız vurursun",
            "Koşu senin, geç kalırsan oyuncun yetişir.",   // 2026-12-05 (fikir 02:09 #7): üç yan cümle; dokunarak yeniden yönlendirme maç içi ipucunda (Hud)
            "Her adım senin dokunuşunla" };
        // Maç uzunluğu çipleri (tuytop_target). 2026-11-08 (inceleme turu): Hızlı maç sayfası ve kariyer maç ayrıntısı aynı satırı
        // kullanır; Ayarlar › Oyun grubu kalktı. Kariyer kartı "senin seçimin" yazıp seçimi başka sayfada değiştiriyordu, Hızlı
        // maçta 21 seçen oyuncunun kariyeri sessizce 21 sayı oluyordu. Seçim oynamadan hemen önce görülen yerde; anahtar aynı.
        // 2026-11-30 inceleme (fikir 12:06 #1, #3): sonra verilirse (Hızlı maç alt sayfası) dokunuş sayfayı kurmaz: çip, ✓, erişim ve
        // açıklama yerinde değişir (SecimYerinde), kapsül thumb'ı kayar, bağlı yazıyı çağıran günceller. sonra yoksa (kariyer kartı:
        // "Farkla kazan" satırı sayıya bağlı) eskisi gibi Degisti(true). Normal yazıda zorlukla aynı kapsül; büyük yazıda sarma kalır.
        void UzunlukSatir(VisualElement satir, VisualElement c, System.Action sonra = null)
        {
            satir.AddToClassList("cip-sarar");
            // 2026-11-08 inceleme (fikir 07:05 #3): 5 sayının açıklaması "Hızlı maç" sayfasında mod adını tekrar ediyordu; süre kaldı.
            int si = System.Array.IndexOf(UZ_SAYI, Ayar.target); bool kapsul = K <= 1.35f && si >= 0;
            Label acik = si >= 0 ? Yazi(L.T(UZ_ACIK[si]), 12, "soluk") : null;
            for (int i = 0; i < 3; i++)
            {
                int v = UZ_SAYI[i], ii = i;
                var cp = Cip(L.T(UZ_AD[i]), Ayar.target == v, () =>
                {
                    Ayar.target = v; Ayar.KaydetSonra();
                    if (sonra == null) { Degisti(true); return; }
                    SecimYerinde(satir, ii, acik, UZ_ACIK, UZ_AD); ThumbKay(satir, ii); sonra();
                });
                Erisim.Etiket(cp, L.T(UZ_AD[i]) + ". " + L.T(UZ_ACIK[i]), "dugme", Ayar.target == v);
                if (kapsul) { cp.style.flexGrow = 1f; cp.style.flexBasis = 0f; }
                satir.Add(cp);
            }
            if (kapsul) { satir.AddToClassList("segment--kapsul"); KapsulThumb(satir, si, si); }
            if (acik != null) c.Add(acik);
        }
        static readonly int[] UZ_SAYI = { 5, 11, 21 };
        static readonly string[] UZ_AD = { "5 sayı", "11 sayı", "21 sayı" }, UZ_ACIK = { "Yaklaşık 2 dakika", "Kısa maç", "Resmî maç uzunluğu" };
        // Zorluk açıklaması + (Zor/Usta) ödül çarpanı (2026-11-30 inceleme, fikir 12:06 #2): ×1,25 hiçbir yerde yazmıyordu, oyuncu
        // tırmanmanın karşılığını görmüyordu. Sayı Gear.ZOR_CARPAN'dan (elle ikinci kez yazılmaz). Uzunluk çarpanı yazılmaz: maç
        // boyuyla orantılı (sayı başına adil), seçime bilgi katmıyor, "21 daha kârlı" diye yanlış okunurdu.
        static string[] ZorlukAcikT()
        {
            var a = new string[4];
            for (int i = 0; i < 4; i++) a[i] = L.T(ZORLUK_ACIK[i]) + (i >= 2 ? " · " + L.T("Ödül ×{0}", Gear.ZOR_CARPAN.ToString("0.##", L.Kultur)) : "");
            return a;
        }
        void ZorlukSatir(VisualElement satir, VisualElement c, bool aciklama = true, System.Action sonra = null)
        {
            satir.AddToClassList("cip-sarar");   // dört çip: büyük yazıda sözcük kırılmaz, satır sarar
            var za = ZorlukAcikT(); Label acik = aciklama ? Yazi(za[Mathf.Clamp(Ayar.zorluk, 0, 3)], 12, "soluk") : null;
            for (int i = 0; i < 4; i++)
            {   // VoiceOver: çip adı + kademenin açıklaması (açıklama satırı yalnız seçili için görünür; UX incelemesi 2026-11-05)
                int v = i; var cp = Cip(L.T(Ayar.ZORLUK_AD[i]), Ayar.zorluk == v, () =>
                {   // 2026-11-30 inceleme (fikir 12:06 #1): sonra varsa (alt sayfalar) yerinde; Oyna'daki açılır satır kurulup kapanır (bilerek)
                    Ayar.zorluk = v; Ayar.KaydetSonra();
                    if (sonra == null) { Degisti(true); return; }
                    kapsulEski = v; SecimYerinde(satir, v, acik, za, Ayar.ZORLUK_AD); ThumbKay(satir, v); sonra();
                });
                Erisim.Etiket(cp, L.T(Ayar.ZORLUK_AD[i]) + ". " + za[i], "dugme", Ayar.zorluk == v);
                // 2026-11-14 inceleme (ikinci göz, r168): dört kademe yazı genişliğinde ve seçilenin ✓'ü onu büyütüyordu; satır
                // eğri duruyor, seçim değişince çipler yer değiştiriyordu (Maç uzunluğu satırı eşit). Normal yazıda dört eşit pay;
                // büyük yazıda (K > 1,35) bugünkü sarma kalır.
                if (K <= 1.35f) { cp.style.flexGrow = 1f; cp.style.flexBasis = 0f; }
                satir.Add(cp);
            }
            // 2026-11-16 inceleme (fikir 02:05 #3, HIG segmented control): dört ayrı cam çip göze dört kart sayılıyordu (Oyna'da
            // §7.3 bütçesi aşılıyordu). Normal yazıda tek cam kapsül içinde dört segment (USS .segment); büyük yazıda sarma kalır.
            // 2026-11-16 12:05 inceleme (#1): sınıf genel ".segment" idi; Dolap/Karakter/Antrenman sekme şeritleri de "segment"
            // taşıdığı için cam kapsül + turuncu çerçeve onlara bulaşıyor, AD1'in "sekme = çizgi" dili bozuluyordu. Ayrı ad.
            // (#4, HIG UISegmentedControl): seçili zemin dört çipte değil tek "thumb" öğede; dokununca eski kademeden yenisine kayar.
            if (K <= 1.35f) { int h = Mathf.Clamp(Ayar.zorluk, 0, 3); satir.AddToClassList("segment--kapsul"); KapsulThumb(satir, h, kapsulEski < 0 ? h : kapsulEski); kapsulEski = h; }
            if (acik != null) c.Add(acik);
        }
        // Kapsül thumb'ı (2026-11-16 12:05 inceleme #4): zorluk dokunuşu yüzeyi baştan kuruyor (#124 kapsamı); thumb eski kademenin
        // yerinde, geçişsiz doğar, bir sonraki karede yeni kademeye translate ile kayar (.2 sn, USS). Yalnız transform: düzen yeniden
        // hesaplanmaz, sınıf yalnız kurulumda yazılır. Hareketi azaltta (.az-hareket) süre 0. Konum ölçülen çipten (yüzde değil):
        // kapsül iç boşluğu ve ✓ genişliği yüzdeyle kayardı. Eski kademe tek int; Oyna ve Kariyer aynı değeri paylaşır.
        // 2026-11-30 (fikir 12:06 #1, #3): seçili kademe thumb'ın userData'sında (yerinde seçimde ThumbKay yazar; geometri geri
        // çağrısı kurulumdaki hedefe geri sıçramasın). Segment sayısı satırdan (zorluk 4, uzunluk 3); eski kademe çağırandan.
        static int kapsulEski = -1;
        void KapsulThumb(VisualElement satir, int hedef, int eski)
        {
            int n = Mathf.Max(1, satir.childCount);
            var th = new VisualElement(); th.AddToClassList("segment-thumb"); th.AddToClassList("anisiz"); th.pickingMode = PickingMode.Ignore; th.userData = hedef;
            th.style.width = Length.Percent(100f / n); th.style.translate = new Translate(Length.Percent(eski * 100f), 0);
            satir.Insert(0, th); bool ilk = true;
            satir.RegisterCallback<GeometryChangedEvent>(e =>
            {
                int ci = ilk && eski != hedef ? eski : (int)th.userData; var cp = ci + 1 < satir.childCount ? satir[ci + 1] : null; if (cp == null) return;
                th.style.width = cp.layout.width; th.style.translate = new Translate(cp.layout.x, 0);
                if (!ilk) return; ilk = false;
                if (eski == hedef) { th.RemoveFromClassList("anisiz"); return; }
                th.schedule.Execute(() =>
                {
                    int g = (int)th.userData; var hc = g + 1 < satir.childCount ? satir[g + 1] : null; if (hc == null) return;
                    th.RemoveFromClassList("anisiz"); th.style.width = hc.layout.width; th.style.translate = new Translate(hc.layout.x, 0);
                });
            });
        }
        // Yerinde seçim: thumb yeni segmente kayar (USS .2 sn translate; eşit paylı segmentlerde genişlik değişmez).
        static void ThumbKay(VisualElement satir, int hedef)
        {
            var th = satir.Q(null, "segment-thumb"); if (th == null) return; th.userData = hedef;
            var hc = hedef + 1 < satir.childCount ? satir[hedef + 1] : null; if (hc == null || hc.layout.width <= 0) return;
            th.style.width = hc.layout.width; th.style.translate = new Translate(hc.layout.x, 0);
        }
        // Oyun seçimi (zorluk, uzunluk, saha, rakip) değişti: onları gösteren Oyna ve Kariyer sonraki açılışta kurulur.
        void OyunSecimKirlet() { kirli[(int)Sekme.Oyna] = true; kirli[(int)Sekme.Kariyer] = true; }

        // Ayar değişti: görünen yüzey (alt sayfa / sayfa / sekme) yeniden kurulur; kaydırma yeri ScrollView'de kalır.
        // yalnizZorluk (2026-11-16 inceleme, fikir 02:05 #4): zorluk çipi dört sekmeyi ve üst şeridi kirletiyordu; Dolap ve Profil
        // bir sonraki açılışta boşuna yeniden kuruluyordu. Zorluğu yalnız Oyna (çipler, OYNA alt satırı) ve Kariyer (maç kartı)
        // gösterir; yalnız onlar kirlenir, üst şerit kurulmaz. Görünen yüzey bugünkü gibi yeniden kurulur (✓ ölçüsü Sigdir'de).
        // 2026-11-30 inceleme (fikir 12:06 #1): uzunluk, saha ve rakip de yalnız Oyna ve Kariyer'i ilgilendirir (üst şerit, Dolap,
        // Profil onları okumuyor); üçü de true ile çağırır. Ad geniş anlamıyla "oyunSecimi".
        // Ayrı aşırı yükleme (isteğe bağlı parametre değil): Degisti yöntem grubu olarak Action'a veriliyor (KarakterOdasi, SoyunmaOdasi,
        // DegistiSonra); isteğe bağlı parametre o dönüşümü kırıyordu (r195 CS1503).
        void Degisti() { Degisti(false); }
        void Degisti(bool oyunSecimi)
        {
            if (oyunSecimi) OyunSecimKirlet();
            else { for (int i = 0; i < 4; i++) kirli[i] = true; ustKirli = true; }
            string altS = gez.AcikAltSayfa;
            if (altS != null) { var eski = altSayfa != null ? altSayfa.Q<ScrollView>() : null; Vector2 of = eski != null ? eski.scrollOffset : Vector2.zero; AltSayfaYenidenKur(altS); KaydirmaGeri(altSayfa, of); }
            string u = gez.Ust; if (u != null && !Gezinti.AltSayfa(u)) { var eski = sayfa.Q<ScrollView>(); Vector2 of = eski != null ? eski.scrollOffset : Vector2.zero; SayfaKur(u); KaydirmaGeri(sayfa, of); }
            else if (u == null) SekmeYerindeKur(gez.sekme);
            if (ustKirli) UstKur();
        }
        // Sekme gövdesini kaydırma yerini koruyarak yeniden kurar (Degisti ve Profil'in unvan/ad seçimi, 2026-11-19).
        void SekmeYerindeKur(Sekme s)
        {
            var k = sekmeKok[(int)s]; var eski = k.Q<ScrollView>(null, "govde-kaydir") ?? k.Q<ScrollView>(); Vector2 of = eski != null ? eski.scrollOffset : Vector2.zero; SekmeKur(s); KaydirmaGeri(k, of);
        }
        // Yeniden kurulan gövdede kaydırma yeri korunur (yerleşimden sonra; ilk karede içerik yüksekliği henüz yok).
        static void KaydirmaGeri(VisualElement v, Vector2 of)
        {
            if (v == null || of.y <= 0) return; var sv = v.Q<ScrollView>(null, "govde-kaydir") ?? v.Q<ScrollView>(); if (sv == null) return;
            sv.scrollOffset = of; sv.schedule.Execute(() => sv.scrollOffset = of).StartingIn(33);
            // 2027-01-01: 33 ms beklerken içerik bir an baştan görünüyordu; yer artık ilk yerleşimde, çizimden önce konur.
            var ic = sv.contentContainer; EventCallback<GeometryChangedEvent> yer = null; yer = e => { ic.UnregisterCallback(yer); sv.scrollOffset = of; }; ic.RegisterCallback(yer);
        }
    }
}
