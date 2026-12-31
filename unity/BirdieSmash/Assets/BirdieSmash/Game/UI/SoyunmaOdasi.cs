// Soyunma odası (eski Ekipman paneli, 2026-10-26). Adım 1'de bugünkü IMGUI paneliyle birebir taşındı; adım 4 (ekipman v2) ve
// adım 6 (karakter) ile tasarım §2.3 yerleşimine geçti:
//   Üst: 360° vitrin (Vitrin.rt): sürükle = döndür (bırakınca yavaşlar), ‹ › 15° (raket görünümünde 20°), "Raketi incele" /
//   "Oyuncuya dön"; rakete dokunmak (sürüklemeden: < 8 pt, < 400 ms, kutunun %14'ü yarıçap) raket görünümünü açar.
//   Altında segment [Ekipman | Tarz | Görünüm] (vitrinle birlikte sabit, gövde kayar):
//   · Ekipman: seviye + Tüy + XP; takımın 5 çubuğu (Güç, Kontrol, Tatlı nokta, Çabukluk, Dayanıklılık; Core/Gear.Cubuklar);
//     altı yuva kartı (3×2, büyük yazıda alt alta): yuva, model, Sv n/10, yükseltme ya da alınacak model varsa ▲ "Hazır".
//     Yuvaya dokunmak yuva sayfasını alt sayfa olarak açar; Eşit şartlar.
//   · Yuva sayfası (alt sayfa): seviye bölmesi + Yükselt (kapı varsa nedeni yazar, düğme pasif ama okunur) + önizleme
//     (gri = şimdi, yeşil uç = yükseltince); Kordaj'da tel gerginliği kaydırıcısı (+ − düğmeleri; kaydırıcı takımın çubuklarını
//     canlı oynatır); modeller: ad, "özel" satırı, o model takılınca 5 çubuk ve nötr modele göre ▲/▼ (artısı ve eksisi her
//     zaman görünür), durum (Seçili ✓ / Seç / Al · fiyat / Sv n gerekli). Toplam "güç puanı" bilerek yok (§4.1).
//     Neden yatay kaydırmalı kart değil (tasarım "yatay kartlar" diyordu): Dynamic Type ×2'de kart yüksekliği ikiye katlanır
//     ve ekran dışındaki kart VoiceOver sırasında da görünmez kalır; dikey liste her ölçekte okunur.
//   · Tarz: Dengeli + 4 tarz (Core/Karakter); artı ve eksi satırı ▲/▼ ile, seçili ✓ + "Seçili", kilitli kilit + "Sv n
//     gerekli". Ücretsiz, maç dışında her an değişir, güç değil kimlik.
//   · Görünüm: forma rengi, ten tonu (baştan hepsi açık), saç, ayakkabı, raket kaplaması; raketin grip/kordaj/desen renkleri
//     (yalnız süs). Raket görünümüne geçince Görünüm açılır (raket renkleri orada). Seçili örnek ✓ ve kalın çerçeve, grup
//     başlığında seçilenin adı (yalnız renkle değil); kilitli örnek kilit + "Sv n".
// Seçimde titreşim; raket/telde deneme smacı (sesi ve titreşimi) aynı.
// 2026-10-26 karakter tasarımı (yasin: tip, garip saçlar, Tüy ile saç, özelliğine ve fiyatına göre ayakkabı; "yakın açıda
// görüp"): segment dörde çıktı [Ekipman | Karakter | Tarz | Görünüm] (sıra: oyuncu önce kendini, sonra oyun biçimini
// seçer). Karakter gövdesi KarakterOdasi.cs'de. Vitrinin sol altında yakın plan düğmeleri Yüz · Ayak · Tutuş (44 pt;
// seçili ✓ + "seçili" etiketi; aynısına ikinci dokunuş Tüm boy). Ten ve saç rengi Görünüm'den Karakter'e taşındı (kişiye
// ait olanlar bir yerde); Görünüm'de forma rengi ve raket kalır, raket bölümüne tutuş görünümü (Forehand · Backhand · File
// · Servis: kamera ele yaklaşır, figür o vuruşun temas pozunda durur) eklendi. Dizin sabit (EkranTuru ve RaketGorunum 2 =
// Görünüm kullanır), görünen sıra SEG_SIRA.
// 2026-10-30 (yasin onayı, öneri artifact 2dg4HEiYCrqaPdwzHKP12S: "oyunu etkileyen ve etkilemeyen ayrı dursun"): iki segment
// [Oyun | Görünüm]. Oyun: tarz en üstte (kimlik, ücretsiz), sonra takımın çubukları, yuvalar ve ayakkabı tabanı (Gear'in
// ayakkabı yuvası: güç taşır). Görünüm: Karakter gövdesi (KarakterOdasi.cs) alt sayfalarla; başta "Oyunu etkilemez" rozeti,
// hiçbir çubuk yok. Ayakkabının modeli (figürde görünen) Görünüm'de, tabanı Oyun'da (Ayar.AYK_GOR; "taban" = aynı model).
// Dizinler korunur (EkranTuru ve eski çağrılar): 0 Oyun, 1 Tarz → Oyun, 2 eski Görünüm (raket) → Görünüm › Renk ve raket,
// 3 Görünüm.
// 2026-10-30 (yasin "Önerilerini yap"; öneri artifact PN6wKhLj3ymqgEqLGzgWvZ, seçenek A + bölge kamerası): Oyun ve Görünüm iki ayrı
// sekme oldu. Araştırma: NBA 2K, CSR Racing 2, Golf Clash, Forza görünüşü ve gücü ayrı yerde tutar; HIG: segment yakın
// seçenekler içindir, farklı işler ayrı hedeftir. Sekme.Soyunma = Dolap: üstte vitrin, altında sabit kategori şeridi (eski
// segmentin yeri), gövde kayar. Sekme.Atolye: vitrinsiz; seviye, tarz, takımın çubukları, yuvalar, taban. Yuva sayfası
// (alt sayfa) Atölye'nin üstünde açılır. Eski dizinli çağrılar (SoyunmaSegment 0–3) doğru sekmeye yönlenir.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        Image vitrinIm; Label vitrinYazi, telYazi, telNot; VisualElement soyunmaGovde, soyunmaSegment; ScrollView soyunmaKaydir, kategoriKaydir;
        Dictionary<string, float> yukOnce; string yukK; bool telDegisti;
        Vector2 vBas; float vBasT, vSonX, vSonT; bool vBasili;
        // 2026-12-04 kıstırma (yasin: "zoom in zoom out yapabilelim"): ilk parmak döndürür; ikinci parmak gelince döndürme durur,
        // iki parmak arası uzaklık Vitrin.yakin çarpanını değiştirir. Parmaklardan biri kalkınca kıstırma biter, kalan parmak
        // döndürmez (iOS Fotoğraflar kalıbı: kıstırmadan sonra yanlışlıkla çevirmek yok). Ayırma yok, iki alan.
        int vId = -1, kId = -1; Vector2 vPos, kPos; float kisD0, kisY0; bool kisma;
        // 2026-12-04 inceleme (fikir 22:09 #1, #3, #6): sınırın ötesinde lastik direnç, 1,0'da tutunma (bir tık), boşlukta çift
        // dokunuş tüm boya döndürür; altyazı yakınken dönüş yolunu, hiç kıstırmamış oyuncuya da jesti söyler.
        float sonDokT = -1; Vector2 sonDokP; bool yaziYakin; const string KISTI_ANAHTAR = "tuytop_dolap_kisti";
        static float Lastik(float y)
        {
            if (y < Vitrin.YAKIN_MIN) { float f = Vitrin.YAKIN_MIN - y; return Vitrin.YAKIN_MIN - f * .55f / (1 + f); }
            if (y > Vitrin.YAKIN_MAX) { float f = y - Vitrin.YAKIN_MAX; return Vitrin.YAKIN_MAX + f * .55f / (1 + f); }
            return y;
        }
        void YakinYaziTazele() { bool y = Mathf.Abs(root.vitrin.yakin - 1) > .001f; if (y != yaziYakin) VitrinYaziKur(); }
        void KisBitir()
        {
            var vt = root.vitrin; vt.kisiyor = false; vt.yakin = Mathf.Clamp(vt.yakin, Vitrin.YAKIN_MIN, Vitrin.YAKIN_MAX); vt.sonumT = .8f;
            if (PlayerPrefs.GetInt(KISTI_ANAHTAR, 0) == 0) { PlayerPrefs.SetInt(KISTI_ANAHTAR, 1); Ayar.KaydetSonra(); VitrinYaziKur(); } else YakinYaziTazele();
        }
        int soyunmaSeg; string yuvaAcik = "raket", deneRaket;
        // Canlı çubuklar (tel kaydırıcısı sürüklenirken yeniden kurmadan güncellenir): dolgu + değer yazısı.
        readonly List<VisualElement> canliDolgu = new List<VisualElement>(); readonly List<Label> canliDeger = new List<Label>();
        readonly List<VisualElement> canliGel = new List<VisualElement>(); readonly List<Label> canliArti = new List<Label>();
        public const int SEG_KARAKTER = 3;
        VisualElement vitrinOdak, vitrinUst, buyutDugme;
        // 2026-11-19 (yasin: "Dolap'ta karakteri daha detaylı inceleyebilmeli, daha geniş olmalı; ama skinleri ve tipleri de güzel
        // göstermeliyiz"): ikisi aynı anda sığmaz, oyuncu seçer. Vitrinin sol üstündeki İncele düğmesi vitrini Dolap'ın bütün
        // alanına açar (kategori şeridi, liste ve deneme çubuğu gizlenir; döndürme ve Yüz · Ayak · Tutuş yakın planları çalışır),
        // ikinci dokunuş listeye döner. Liste görünümünde vitrin %50 → %54 ve kenar payı 16 → 8 pt (figür daha geniş).
        // Geçişte yalnız RT bir kez yeniden boyutlanır (Vitrin.Cozunurluk, GeometryChanged); karede ayırma yok.
        bool dolapIncele; Image buyutIkon;

        // EkranTuru ve maç sonu "Ekipmanı yükselt" için açık yöntemler.
        public void SoyunmaSegment(int i)
        {
            int y = Mathf.Clamp(i, 0, 3);
            if (y <= 1) { if (gez.sekme != Sekme.Atolye) SekmeAc(Sekme.Atolye); return; }
            if (y == 2) karAlt = KAR_RAKET;
            if (gez.sekme != Sekme.Soyunma) SekmeAc(Sekme.Soyunma);
            KarakterOdakAyarla(); KategoriKur(); SoyunmaGovdeKur(false);
        }
        // Yuva sayfası Atölye'nin işi: Dolap'tan (takılı kıyafet satırı) çağrılınca önce Atölye'ye geçilir.
        public void YuvaAc(string k)
        {
            if (Gear.YuvaOf(k) == null) return; yuvaAcik = Gear.YuvaOf(k).k; deneRaket = null;
            if (gez.sekme != Sekme.Atolye) SekmeAc(Sekme.Atolye);
            var once = gez.sekme; gez.Ac(Gezinti.YUVA); Uygula(once, true);
        }

        void SoyunmaKur(VisualElement k)
        {
            k.Clear(); var vt = root.vitrin;
            // 2026-11-19 (yasin seçimi "Dolap A", artifact AhLNpXh8XkiHWsZk1kkz3H): üstteki Görünüm · Raket seçicisi kalktı, Raket
            // kategori şeridinin son çipi. Liste vitrinin altında bir çekmecede (HIG sheet kalıbı, üç durak): İncele (çekmece kapalı,
            // figür bütün alan) · yarım (varsayılan: figür alanın ~%60'ı, şerit + ilk sıra) · tam (vitrin küçülür, ızgara açılır).
            // Tutamak dokunuşu ya da yukarı/aşağı sürükleme durak değiştirir. iPad'de (.genis) çekmece sağ panel, figür solda tam boy.
            dolapTam = false; k.AddToClassList("dolap"); k.EnableInClassList("dolap--tam", false); dolapKok = k;
            var ust = new VisualElement(); ust.AddToClassList("vitrin-alan"); k.Add(ust);
            { var zt = K3Gorsel("k3_soyunma"); if (zt != null) { var zm = new Image { image = zt, scaleMode = ScaleMode.ScaleAndCrop }; zm.AddToClassList("vitrin-zemin"); zm.pickingMode = PickingMode.Ignore; ust.Add(zm); } }   // 2026-12-22 Konsept 03 bitiş: figürün arkasında soyunma odası (yasin'in görseli)
            vitrinIm = new Image { image = vt.rt, scaleMode = ScaleMode.ScaleAndCrop }; vitrinIm.AddToClassList("vitrin"); ust.Add(vitrinIm);
            Erisim.Etiket(vitrinIm, L.T("Oyuncun, 360 derece görünüm"), "resim");
            vitrinIm.RegisterCallback<PointerDownEvent>(VitrinBas); vitrinIm.RegisterCallback<PointerMoveEvent>(VitrinSurukle); vitrinIm.RegisterCallback<PointerUpEvent>(VitrinBirak);
            // 2026-10-31 (Unity incelemesi O4): sürükleme iptal edilirse (sistem hareketi, ikinci parmak, yakalama kaybı) PointerUp
            // gelmiyordu; suruk açık kalıp vitrin kendiliğinden dönmeyi bırakıyordu. İptal ve yakalama kaybı da bırakma sayılır.
            vitrinIm.RegisterCallback<PointerCancelEvent>(e => VitrinIptal()); vitrinIm.RegisterCallback<PointerCaptureOutEvent>(e => VitrinIptal());
            vitrinIm.RegisterCallback<WheelEvent>(e => { var v = root.vitrin; v.yakin = Mathf.Clamp(v.yakin * (1 + e.delta.y * .05f), Vitrin.YAKIN_MIN, Vitrin.YAKIN_MAX); YakinYaziTazele(); e.StopPropagation(); });   // iPad izleme dörtgeni / fare
            vitrinYazi = Yazi("", VitrinPx(12), "vitrin-yazi"); ust.Add(vitrinYazi);
            vitrinUst = ust; dolapIncele = false;
            buyutDugme = new VisualElement(); buyutDugme.AddToClassList("dugme"); buyutDugme.AddToClassList("ikon-dugme"); IkincilYuzey(buyutDugme); buyutDugme.AddToClassList("vitrin-buyut");
            buyutDugme.AddManipulator(new Clickable(() => DolapIncele(!dolapIncele))); ust.Add(buyutDugme); BuyutYaz();
            // 2026-10-26 (r13 incelemesi): yakın plan düğmeleri ve oklar tek bir alt sütunda (Yüz·Ayak·Tutuş üstte, oklar altta).
            // Eskiden ikisi ayrı ayrı mutlak konumdaydı (odak satırı alttan 60 pt); büyük yazıda "Raketi incele" iki satıra
            // çıkınca oklar satırı uzuyor, düğmeler üst üste biniyordu. Sütunda yükseklikler ne olursa olsun çakışmazlar.
            // Kap ve satırlar dokunuşu geçirir (vitrini sürükleyerek döndürmek boşluklarda da çalışsın).
            var alt = new VisualElement(); alt.AddToClassList("vitrin-alt"); alt.pickingMode = PickingMode.Ignore; ust.Add(alt);
            // 2026-11-13 (yasin, cihaz ekran görüntüsü: "buton yerleşimleri, konumları, simetrileri göze hitap etmeli"): odak düğmeleri
            // sol okun üstünde ikinci bir satırdı; sol alt köşe iki kat dolu, sağ alt tek ok, düğmeler figürün ellerinin önündeydi.
            // Şimdi tek satır: ‹ ok · ortada üç odak düğmesi · ok ›. Vitrinin alt şeridi simetrik ve figürün önünde yalnız 44 pt kalır.
            vitrinOdak = Satir("vitrin-odak"); vitrinOdak.pickingMode = PickingMode.Ignore;
            var ok = Satir("vitrin-oklar"); ok.pickingMode = PickingMode.Ignore; alt.Add(ok);
            var sol = new VisualElement(); sol.AddToClassList("dugme"); sol.AddToClassList("ikon-dugme"); IkincilYuzey(sol); sol.Add(Ikon(Ikonlar.Geri, 20, Color.white)); sol.AddManipulator(new Clickable(() => VitrinCevir(-1))); Erisim.Etiket(sol, L.T("Sola çevir"), "dugme"); ok.Add(sol);
            // 2026-11-08 (inceleme #3): ortadaki "Raketi incele / Oyuncuya dön" hapı kalktı; aynı geçiş üstteki oda seçicide
            // (Görünüm · Raket) ve rakete dokunmakta zaten var, iki yol aynı işi yapıyordu. Yerinde boşluk: oklar kenarda kalır.
            vitrinOdak.AddToClassList("vitrin-odak--orta"); ok.Add(vitrinOdak);
            var sag = new VisualElement(); sag.AddToClassList("dugme"); sag.AddToClassList("ikon-dugme"); IkincilYuzey(sag); sag.Add(Ikon(Ikonlar.Ileri, 20, Color.white)); sag.AddManipulator(new Clickable(() => VitrinCevir(1))); Erisim.Etiket(sag, L.T("Sağa çevir"), "dugme"); ok.Add(sag);
            OdakDugmeleriKur();
            // 2026-11-23 Dolap yuvaları (KarakterOdasi.YuvalarKur): kaplar dokunuşu geçirir, boşlukta sürükleme vitrini döndürür.
            yuvaSol = new VisualElement(); yuvaSol.AddToClassList("dolap-yuvalar"); yuvaSol.AddToClassList("dolap-yuvalar--sol"); yuvaSol.pickingMode = PickingMode.Ignore; ust.Add(yuvaSol);
            yuvaSag = new VisualElement(); yuvaSag.AddToClassList("dolap-yuvalar"); yuvaSag.AddToClassList("dolap-yuvalar--sag"); yuvaSag.pickingMode = PickingMode.Ignore; ust.Add(yuvaSag);
            yuvaHareket = new VisualElement(); yuvaHareket.AddToClassList("dolap-yuvalar"); yuvaHareket.AddToClassList("dolap-yuvalar--hareket"); yuvaHareket.pickingMode = PickingMode.Ignore; ust.Add(yuvaHareket);
            // Yakın plan kadrajı kutunun en-boyuna ve alttaki düğmelerin payına göre (Vitrin.Uzaklik).
            ust.RegisterCallback<GeometryChangedEvent>(e => VitrinKutuYaz(ust, alt)); alt.RegisterCallback<GeometryChangedEvent>(e => VitrinKutuYaz(ust, alt));
            // 2026-11-01: kategori şeridi tek satır, yatay kayar (dokuz kategori iki-üç satır çip olup vitrini küçültüyordu).
            cekmece = new VisualElement(); cekmece.AddToClassList("dolap-cekmece"); k.Add(cekmece);
            cekmeceTutamak = new VisualElement(); cekmeceTutamak.AddToClassList("cekmece-tutamak"); cekmece.Add(cekmeceTutamak);
            var cizgi = new VisualElement(); cizgi.AddToClassList("cekmece-tutamak-cizgi"); cizgi.pickingMode = PickingMode.Ignore; cekmeceTutamak.Add(cizgi);
            cekmeceTutamak.RegisterCallback<PointerDownEvent>(TutamakBas); cekmeceTutamak.RegisterCallback<PointerUpEvent>(TutamakBirak);
            cekmeceTutamak.RegisterCallback<PointerCancelEvent>(e => tBasili = false); cekmeceTutamak.RegisterCallback<PointerCaptureOutEvent>(e => tBasili = false);
            TutamakEtiket();
            // 2026-11-26 (yasin: "Dolap sekmesinde alt kısım kapatılıyor ama slide edip kapatıp açabileyim"): aşağı kaydırınca
            // çekmece bütünüyle gizleniyordu (display none), tutamak da gidiyordu; geri açmanın tek yolu vitrinin köşesindeki büyüt
            // düğmesiydi. Artık içerik ayrı kapta: kapalıyken yalnız iç kap gizlenir, çekmece dipte tutamak şeridi olarak kalır;
            // yukarı kaydırmak ya da dokunmak açar. iPad'de (.genis) panel eskisi gibi tümüyle gizlenir (orada tutamak yok).
            cekmeceIc = new VisualElement(); cekmeceIc.AddToClassList("cekmece-ic"); cekmece.Add(cekmeceIc);
            kategoriKaydir = new ScrollView(ScrollViewMode.Horizontal); kategoriKaydir.AddToClassList("kategori-kaydir");
            kategoriKaydir.horizontalScrollerVisibility = ScrollerVisibility.Hidden; kategoriKaydir.verticalScrollerVisibility = ScrollerVisibility.Hidden; cekmeceIc.Add(kategoriKaydir);
            soyunmaSeg = SEG_KARAKTER; soyunmaSegment = Satir("segment"); soyunmaSegment.AddToClassList("kategori-ray"); kategoriKaydir.Add(soyunmaSegment); KategoriKur();
            soyunmaKaydir = Kaydirma(cekmeceIc); soyunmaKaydir.AddToClassList("govde-kaydir"); soyunmaKaydir.AddToClassList("soyunma-kaydir");
            soyunmaKaydir.verticalScroller.valueChanged += v => KucukUyandir(); soyunmaKaydir.RegisterCallback<GeometryChangedEvent>(e => KucukUyandir());   // durmuş küçük resim kuyruğu (KucukTara)
            soyunmaGovde = soyunmaKaydir.contentContainer; soyunmaGovde.AddToClassList("sekme-icerik");
            // K4 (2026-10-31): satın alma alt çubuğu kaydırma alanının dışında, çekmecenin altında sabit (Kombin.cs).
            denemeCubuk = new VisualElement(); denemeCubuk.AddToClassList("deneme-cubuk"); denemeCubuk.style.display = DisplayStyle.None; cekmeceIc.Add(denemeCubuk);
            // 2026-12-23 (model turu r759: iPad'in dört boyunda Dolap yan paneli ~200 pt; "Uzun ve ince · 350 Tüy ile al" Bırak'ın yanında
            // harf harf alt alta diziliyor, şerit ekrandan taşıyordu): dar çekmecede (< 330 birim) satın alma düğmesi tam genişlik,
            // Bırak altında (USS .deneme-cubuk--dar). Sınıf yalnız genişlik eşiği geçilince değişir; yükseklik değişimi döngü kurmaz.
            denemeCubuk.RegisterCallback<GeometryChangedEvent>(e => { float w = e.newRect.width; if (float.IsNaN(w) || w <= 1) return; bool dar = w < 330f; if (denemeCubuk.ClassListContains("deneme-cubuk--dar") != dar) denemeCubuk.EnableInClassList("deneme-cubuk--dar", dar); });
            if (root.vitrin.odak == Vitrin.TAM) KarakterOdakAyarla();   // sekmeye dönüşte (Kapat odağı ve raket görünümünü sıfırladı)
            SoyunmaGovdeKur(false);
        }

        public void DolapIncele(bool ac)   // EkranTuru da çağırır
        {
            if (vitrinUst == null) return; dolapIncele = ac; Tik();
            vitrinUst.EnableInClassList("vitrin-alan--genis", ac);
            if (cekmece != null)
            {
                bool genis = kok != null && kok.ClassListContains("genis");
                cekmece.style.display = ac && genis ? DisplayStyle.None : DisplayStyle.Flex;
                cekmece.EnableInClassList("dolap-cekmece--kapali", ac && !genis); TutamakEtiket();
            }
            if (ac) DolapTam(false, false);
            // 2026-11-20 (inceleme, fikir 17:06 #3; TAKILMA YOK): her açma/kapamada kategori şeridi (çipler + Kozmetik.Sayim) ve
            // deneme çubuğu baştan kuruluyor, vitrin RT'si aynı karede yeniden boyutlanırken string ayrılıyordu; şerit de kapanışta
            // ortaya sıçrıyordu. İncele'de içerik değişmez, yalnız çekmecenin görünürlüğü (deneme çubuğu çekmecenin içinde, onunla
            // gizlenir) ve büyüt düğmesinin durumu değişir. Şerit/çubuk kurulumu içerik değişince çağıranlarda kalır.
            BuyutYaz();
        }

        // ---- Çekmece durakları (2026-11-19, Dolap A) ----
        // Neden yükseklik geçişi yok: vitrin kutusu her karede boy değiştirirse RT her karede yeniden ayrılırdı (takılma kuralı).
        // Durak anında değişir, RT bir kez yeniden boyutlanır (GeometryChanged → Vitrin.Cozunurluk); his tutamak titreşimi ve
        // Tik sesiyle verilir. Kare hızı: durak değişimi Kalite.Hareket() ile menüyü kısa süre 120 Hz'e alır.
        VisualElement cekmece, cekmeceIc, cekmeceTutamak, dolapKok; bool dolapTam, tBasili; Vector2 tBas; float tBasT;
        const float TUTAMAK_ESIK = 24, TUTAMAK_DOKUNUS = 8;
        void TutamakBas(PointerDownEvent e) { tBasili = true; tBas = e.position; tBasT = Time.unscaledTime; cekmeceTutamak.CapturePointer(e.pointerId); e.StopPropagation(); }
        void TutamakBirak(PointerUpEvent e)
        {
            if (!tBasili) return; tBasili = false; cekmeceTutamak.ReleasePointer(e.pointerId);
            float dy = e.position.y - tBas.y;
            if (dolapIncele) { if (dy < -TUTAMAK_ESIK || Mathf.Abs(dy) < TUTAMAK_DOKUNUS) DolapIncele(false); return; }   // kapalı: yukarı ya da dokunuş açar
            if (Mathf.Abs(dy) < TUTAMAK_DOKUNUS && Time.unscaledTime - tBasT < .4f) { DolapTam(!dolapTam, true); return; }   // dokunuş: yarım ↔ tam
            if (dy < -TUTAMAK_ESIK) DolapTam(true, true);
            else if (dy > TUTAMAK_ESIK) { if (dolapTam) DolapTam(false, true); else DolapIncele(true); }   // yarımdan aşağı: çekmece kapanır, figür bütün alan
        }
        public void DolapTam(bool tam, bool ses)   // EkranTuru da çağırır
        {
            if (dolapKok == null) return; bool d = dolapTam != tam; dolapTam = tam;
            dolapKok.EnableInClassList("dolap--tam", tam); TutamakEtiket();
            if (d) { Kalite.Hareket(); if (ses) Tik(); }
        }
        void TutamakEtiket()
        {
            if (cekmeceTutamak == null) return;
            Erisim.Etiket(cekmeceTutamak, L.T(dolapIncele ? "Listeyi aç" : dolapTam ? "Listeyi küçült" : "Listeyi büyüt"), "dugme");
        }
        void BuyutYaz()
        {
            if (buyutDugme == null) return;
            buyutDugme.EnableInClassList("odak-dugme--secili", dolapIncele);
            // İkon bir kez kurulur, durum değişince yalnız rengi yazılır (Clear + yeni Image yok).
            if (buyutIkon == null || buyutIkon.parent != buyutDugme) { buyutDugme.Clear(); buyutIkon = Ikon(Ikonlar.Buyut, 20, Color.white); buyutIkon.pickingMode = PickingMode.Ignore; buyutDugme.Add(buyutIkon); }
            buyutIkon.tintColor = dolapIncele ? TURUNCU : Color.white;
            Erisim.Etiket(buyutDugme, L.T(dolapIncele ? "Listeye dön" : "Oyuncuyu büyüt ve incele"), "dugme", dolapIncele);
        }

        // Atölye: oyunu etkileyen her şey (eski Oyun segmenti). Vitrin yok: Golf Clash'teki gibi kart + çubuk + "yükseltince".
        VisualElement atolyeGovde; ScrollView atolyeKaydir;
        void AtolyeKur(VisualElement k)
        {
            k.Clear(); atolyeKaydir = Kaydirma(k); atolyeKaydir.AddToClassList("govde-kaydir");
            atolyeGovde = atolyeKaydir.contentContainer; atolyeGovde.AddToClassList("sekme-icerik"); AtolyeGovdeKur(false);
        }
        void AtolyeGovdeKur(bool yerKoru)
        {
            if (atolyeGovde == null) return; Vector2 of = yerKoru && atolyeKaydir != null ? atolyeKaydir.scrollOffset : Vector2.zero;
            var c = atolyeGovde; c.Clear(); canliDolgu.Clear(); canliDeger.Clear();
            // 2026-11-07 (AD7): Kariyer ve Profil'de sekme başlığı vardı, Atölye'de yoktu (sekmeler arası tutarsız). Dolap'ta yok: vitrin kimlik.
            // 2026-11-22 inceleme (fikir 12:06 #2, OYUNCUYU GÖSTER): sayfanın konusu oyuncunun gücü ama oyuncu yoktu. Gelişim'deki
            // 36 pt portre başlığın solunda (vitrin değil; "Vitrin yok" kararı sürer), sağda takılı raketin adı. Portre yalnız
            // önbellekten (Portre.BenimHazir); yoksa insan simgesi ve menü durgunken tek ısıtma (Kariyer RakipAvatarIc kalıbı).
            var bas = Satir("arali"); bas.pickingMode = PickingMode.Ignore; bas.AddToClassList("atl-bas"); c.Add(bas);
            var bsol = Satir("rakip-satir"); bsol.pickingMode = PickingMode.Ignore; bsol.style.marginTop = 0f; bsol.style.flexShrink = 0f; bas.Add(bsol);
            var av = new VisualElement(); av.AddToClassList("avatar"); av.pickingMode = PickingMode.Ignore; av.style.width = 36; av.style.height = 36;
            av.style.borderTopLeftRadius = av.style.borderTopRightRadius = av.style.borderBottomLeftRadius = av.style.borderBottomRightRadius = 18;
            av.style.backgroundColor = Kit.Hex(Ayar.FORMA);
            // 2026-12-02 inceleme (fikir 17:07 #5): Profil'deki aynı yüz Dolap'ı açıyor, burada ölüydü. 44 pt dokunma kabı (eksi kenarla
            // yerleşim aynı), portre içinde 36 pt; başlık yazısı dokunulmaz kalır. "Vitrin yok" kararı sürer: yalnız Dolap'a kapı.
            var avK = new VisualElement(); avK.AddToClassList("dokunulur"); avK.style.width = 44; avK.style.height = 44; avK.style.marginLeft = -4; avK.style.marginRight = 4; avK.style.marginTop = avK.style.marginBottom = -4;
            avK.style.alignItems = Align.Center; avK.style.justifyContent = Justify.Center; avK.style.flexShrink = 0f; avK.Add(av); bsol.Add(avK);
            avK.AddManipulator(new Clickable(() => SekmeAc(Sekme.Soyunma))); Erisim.Etiket(avK, L.T("Görünümünü değiştir"), "dugme");
            var bp = Portre.BenimHazir(); AvatarIc(av, bp, 20);
            if (bp == null) { bool isitti = false; av.schedule.Execute(() => { if (isitti || !IsitmaSirasi()) return; isitti = true; var t = Portre.Benim(); if (t != null) { av.Clear(); AvatarIc(av, t, 20); } }).Every(300).Until(() => isitti || av.panel == null); }
            var bt = Yazi(Buyuk(L.T("Atölye")), 30, "sekme-baslik"); Erisim.Etiket(bt, L.T("Atölye"), "baslik"); bsol.Add(bt);   // 2026-12-22 Konsept 03: dar italik BÜYÜK başlık
            // 2026-11-23 (Atölye A): başlığın sağındaki raket adı kalktı; ad hemen altta raket vitrininde büyük yazıyor (iki kez söylenmez).
            EkipmanGovde(c); c.Add(Bosluk(24));
            if (of.y > 0) { atolyeKaydir.scrollOffset = of; var sk = atolyeKaydir; sk.schedule.Execute(() => sk.scrollOffset = of).StartingIn(33); }
        }

        // Vitrinin üstündeki yazılar (köşe yazısı, Raketi incele, Yüz·Ayak·Tutuş) yazı çarpanını en çok 1,35'e kadar izler.
        // Neden (2026-10-26, r13–r14): ×2'de bu yazılar 3D önizlemenin yarısını kapatıyordu; kutu büyük yazıda zaten %30 boy.
        // r14'te 1,6 ile de düğmeler yüzün üstünü örttü. 1,35 büyük yazı eşiği (UiKok .buyuk-yazi); asıl içerik (gövde) tam
        // çarpanla büyür, düğmelerin dokunma alanı 44 pt. Bilinçli HIG sapması (sistemdeki görüntü üstü denetimler gibi).
        float VitrinPx(float px) { return K > 1.35f ? px * 1.35f / K : px; }
        void VitrinKutuYaz(VisualElement ust, VisualElement alt)
        {
            var vt = root.vitrin; float w = ust.layout.width, h = ust.layout.height; if (vt == null || float.IsNaN(w) || float.IsNaN(h) || h < 1) return;
            vt.kutuOran = w / h; vt.kutuAlt = float.IsNaN(alt.layout.height) ? .35f : Mathf.Clamp01((alt.layout.height + 8) / h);
            // RT kutunun ekran pikseli boyunda (panel birimi × ekran/panel oranı): büyütme bulanıklığı ve kırpma yok
            var kok = ust.panel != null ? ust.panel.visualTree : null; float pp = kok != null && kok.layout.width > 1 ? Screen.width / kok.layout.width : 1;
            vt.Cozunurluk(w * pp, h * pp); if (vitrinIm != null && vitrinIm.image != vt.rt) vitrinIm.image = vt.rt;
        }

        public void RaketIncele(bool ac) { RaketGorunum(ac); }   // EkranTuru
        // "Raketi incele" / "Oyuncuya dön": Raket kategorisine geçer (tezgâh) ya da az önceki kategoriye döner.
        int raketOnce = KAR_KIYAFET;
        void RaketGorunum(bool ac)
        {
            if (ac == (karAlt == KAR_RAKET)) return;
            if (ac) { raketOnce = karAlt; KategoriSec(KAR_RAKET); } else KategoriSec(raketOnce == KAR_RAKET ? KAR_KIYAFET : KarGecerli(raketOnce));
        }

        void VitrinCevir(int yon)
        {
            var vt = root.vitrin;
            if (vt.hedefGec >= 1) { vt.rv = 0; vt.bosT = 0; vt.ra = Mathf.Round(vt.ra / 10) * 10 + 20 * yon; } else vt.AciKoy(Mathf.Round(vt.a / 15) * 15 + 15 * yon);
            Tik();
        }
        void VitrinBas(PointerDownEvent e)
        {
            if (vBasili && e.pointerId != vId)
            {
                if (kisma) return;   // üçüncü parmak yok sayılır
                kisma = true; kId = e.pointerId; kPos = e.position; kisD0 = Mathf.Max(1, (kPos - vPos).magnitude); kisY0 = root.vitrin.yakin;
                if (kisY0 >= 1) root.vitrin.KisOdak(VitrinVp(vitrinIm.WorldToLocal((vPos + kPos) * .5f)));   // yakınken odak yerinde kalır
                root.vitrin.kisiyor = true; root.vitrin.suruk = true; root.vitrin.v = 0; root.vitrin.rv = 0; vitrinIm.CapturePointer(e.pointerId); e.StopPropagation(); return;
            }
            vId = e.pointerId; vPos = e.position;
            var vt = root.vitrin; vt.suruk = true; vBasili = true; vSonX = e.position.x; vSonT = Time.unscaledTime; vBas = e.position; vBasT = vSonT;
            vitrinIm.CapturePointer(e.pointerId); e.StopPropagation();
        }
        void VitrinSurukle(PointerMoveEvent e)
        {
            if (kisma)
            {
                if (e.pointerId == vId) vPos = e.position; else if (e.pointerId == kId) kPos = e.position; else return;
                float y = Lastik(kisY0 * kisD0 / Mathf.Max(1, (kPos - vPos).magnitude)), once = root.vitrin.yakin;
                if (Mathf.Abs(y - 1) < .04f) { y = 1; if (once != 1) Yerel.Hap("tick"); }   // iOS Fotoğraflar tutunması
                root.vitrin.yakin = y; return;
            }
            if (e.pointerId != vId) return; vPos = e.position;
            var vt = root.vitrin; if (!vBasili) return; float w = Mathf.Max(1, vitrinIm.layout.width);
            float dx = e.position.x - vSonX, dt = Mathf.Max(.008f, Time.unscaledTime - vSonT); float deg = dx / w * 360; vSonX = e.position.x; vSonT = Time.unscaledTime;
            if (vt.hedefGec >= 1) { vt.ra += deg; vt.rv = deg / dt; } else { vt.a += deg; vt.v = deg / dt; }
        }
        void VitrinIptal() { if (kisma) KisBitir(); kisma = false; kId = -1; if (!vBasili) return; vBasili = false; root.vitrin.suruk = false; }
        void VitrinBirak(PointerUpEvent e)
        {
            // yakalama bırakılmadan önce durum kapanır: PointerCaptureOut → VitrinIptal aynı anda gelirse dokunuş algısı kaybolmasın
            if (kisma) { KisBitir(); kisma = false; kId = -1; vBasili = false; root.vitrin.suruk = false; if (vitrinIm.HasPointerCapture(e.pointerId)) vitrinIm.ReleasePointer(e.pointerId); return; }   // kıstırma bitti: dokunuş sayılmaz
            if (e.pointerId != vId) { if (vitrinIm.HasPointerCapture(e.pointerId)) vitrinIm.ReleasePointer(e.pointerId); return; }
            var vt = root.vitrin; if (!vBasili) { vitrinIm.ReleasePointer(e.pointerId); return; } vBasili = false; vt.suruk = false; vitrinIm.ReleasePointer(e.pointerId);
            Vector2 vp; var lp = vitrinIm.WorldToLocal(e.position); var lb = vitrinIm.WorldToLocal(vBas);
            bool dokunus = (lp - lb).magnitude < 8 && Time.unscaledTime - vBasT < .4f;
            float W = vitrinIm.layout.width, H = vitrinIm.layout.height; float s = Mathf.Max(W / vt.rt.width, H / vt.rt.height), dw = vt.rt.width * s, dh = vt.rt.height * s;
            var dv = VitrinVp(lp); bool raketV = false;
            if (dokunus && vt.hedefGec < 1 && vt.RaketYeri(out vp))
            {
                var gp = new Vector2((W - dw) / 2 + vp.x * dw, (H - dh) / 2 + (1 - vp.y) * dh);
                if ((lp - gp).magnitude < W * .14f) { RaketGorunum(true); raketV = true; }
            }
            else if (dokunus && vt.hedefGec >= 1) { string p = vt.ParcaYeri(dv, W * .12f / dw); if (p != null && p != raketParca) RaketParcaSec(p); }   // tezgâhta parçaya dokunmak onu seçer
            // Çift dokunuş yalnız raket dokunuşunun dışında ve yakınken iş görür; tek dokunuşa gecikme eklenmez.
            if (dokunus && !raketV && vt.hedefGec < 1)
            {
                float t = Time.unscaledTime;
                if (sonDokT >= 0 && t - sonDokT < .3f && (lp - sonDokP).magnitude <= 12 && vt.yakin != 1) { vt.yakin = 1; vt.sonumT = .8f; sonDokT = -1; Tik(); YakinYaziTazele(); }
                else { sonDokT = t; sonDokP = lp; }
            }
        }
        // ScaleAndCrop: vitrin içindeki yerel noktanın RT içindeki yeri (viewport 0..1)
        Vector2 VitrinVp(Vector2 lp)
        {
            var rt = root.vitrin.rt; float W = vitrinIm.layout.width, H = vitrinIm.layout.height, s = Mathf.Max(W / rt.width, H / rt.height), dw = rt.width * s, dh = rt.height * s;
            return new Vector2((lp.x - (W - dw) / 2) / dw, 1 - (lp.y - (H - dh) / 2) / dh);
        }

        // sol (2026-11-22 inceleme, fikir 17:06 #4): kategori değişince yeni gövde bir karede beliriyordu; içerik yeni doğan iç kaba
        // kurulur ve .12 sn opacity ile belirir (Antrenman/Tarz kalıbı, yerleşim yok). Hareketi azaltta ve öbür yollarda iç kap yok.
        void SoyunmaGovdeKur(bool yerKoru, bool sol = false)
        {
            // Atölye ve Dolap aynı seçim akışlarını paylaşır (ModelSec, TelBitti, yükselt): görünen yenilenir, öteki kirli kalır.
            if (gez.sekme == Sekme.Atolye) { AtolyeGovdeKur(yerKoru); kirli[(int)Sekme.Soyunma] = true; return; }
            kirli[(int)Sekme.Atolye] = true;
            if (soyunmaGovde == null) return;
            Vector2 of = yerKoru && soyunmaKaydir != null ? soyunmaKaydir.scrollOffset : Vector2.zero;
            VitrinYaziKur(); YuvalarTazele();
            var c = soyunmaGovde; c.Clear();
            if (sol && !Ayar.reduce) { var ic = new VisualElement(); ic.AddToClassList("ant-liste"); ic.AddToClassList("koz-solgun"); ic.schedule.Execute(() => ic.RemoveFromClassList("koz-solgun")).StartingIn(16); c.Add(ic); c = ic; }
            KarakterGovde(c); IlkBaslik(c); c.Add(Bosluk(24));
            DenemeCubukKur();
            if (of.y > 0) { soyunmaKaydir.scrollOffset = of; var sk = soyunmaKaydir; sk.schedule.Execute(() => sk.scrollOffset = of).StartingIn(33); }
            // 2026-11-08 (yasin TF: Sırt, Ayakkabı, Forma, Sevinç çipine dokununca boş sayfa): yer korunmayan yenilemede (kategori,
            // segment) kayma sıfırlanmıyordu. Uzun sayfanın (Şapka, Yüz ızgarası) dibindeyken kısa sayfaya geçince eski kayma kalıyor,
            // içerik görünen alanın üstünde kalıp sayfa boş görünüyordu. Yeni sayfa hep baştan açılır.
            else if (!yerKoru && KategoriUsteKaydir && soyunmaKaydir != null) { soyunmaKaydir.scrollOffset = Vector2.zero; var sk = soyunmaKaydir; sk.schedule.Execute(() => sk.scrollOffset = Vector2.zero).StartingIn(1); }
        }
        // Sayfanın ilk bölüm başlığı üstüne bölüm boşluğu almaz (2026-12-26): çekmecenin tutamağı ile ilk içerik arasında ~75 pt boş bant
        // vardı, ilk açılışta eşyaların ilk sırası alt çubuğun altında kesiliyordu.
        static void IlkBaslik(VisualElement c) { if (c.childCount > 0 && (c[0].ClassListContains("grup") || c[0].ClassListContains("grup-satir"))) c[0].AddToClassList("grup--ilk"); }
        // 2026-11-22 inceleme (fikir 02:06 #2): yakın plan düğmesi yalnız kadrajı ve bu iki öğeyi değiştirir; sayfa gövdesi odağı okumaz.
        // Eskiden her odak dokunuşu SoyunmaGovdeKur ile bütün ızgarayı baştan kuruyordu (basılma geri bildirimi yeniden kurulumla kesiliyordu).
        void VitrinYaziKur()
        {
            var vt = root.vitrin; bool raketG = vt.hedefGec >= 1; int od = vt.odak;
            string rp = vt.Parca; string rpAd = rp == "kafa" ? "Kafa şekli" : rp == "cerceve" ? "Çerçeve" : rp == "saft" ? "Şaft" : rp == "grip" ? "Grip" : rp == "kordaj" ? "Kordaj" : null;
            yaziYakin = Mathf.Abs(vt.yakin - 1) > .001f;
            string tam = yaziYakin ? "İki kez dokun: tüm boy" : PlayerPrefs.GetInt(KISTI_ANAHTAR, 0) == 0 ? "Kaydır: döndür · iki parmak: yaklaş" : "Oyuncun, 360 derece görünüm";
            vitrinYazi.text = raketG && rpAd != null ? L.T("Yakın plan: {0}", L.T(rpAd)) : L.T(raketG ? "Raketin, 360 derece görünüm" : od == Vitrin.TUTUS ? "Yakın plan: tutuş" : od == Vitrin.YUZ ? "Yakın plan: yüz ve saç" : od == Vitrin.AYAK ? "Yakın plan: ayakkabılar" : tam);
            OdakDugmeleriKur();
        }
        public static bool KategoriUsteKaydir = true;   // EkranTuru eski davranışı karşılaştırmak için bir an kapatır
        public void DolapSonaKaydir() { if (soyunmaKaydir != null) soyunmaKaydir.verticalScroller.value = soyunmaKaydir.verticalScroller.highValue; }
        public string DolapTani
        {
            get
            {
                if (soyunmaKaydir == null || soyunmaGovde == null) return "dolap yok";
                return "çocuk " + soyunmaGovde.childCount + " · içerik " + Mathf.Round(soyunmaGovde.layout.height) + " · görünen " + Mathf.Round(soyunmaKaydir.contentViewport.layout.height)
                    + " · kayma " + Mathf.Round(soyunmaKaydir.scrollOffset.y) + " · alan " + Mathf.Round(soyunmaKaydir.layout.height) + " · üst " + Mathf.Round(soyunmaKaydir.worldBound.y);
            }
        }

        // ---- Atölye A: raket vitrini, Sahada, tarz satırı; altta yuvalar, eşit şartlar, ayakkabı tabanı ----
        // 2026-11-23 (yasin, menü UX+UI turu, seçim "Atölye A"; taslak menu-ux-ui-2026-11-23): sorun, tarz sekmeleri + tarz kartı +
        // beş eşit çubuk + raket aynı uzun listedeydi; çubukların çoğu 50'de durduğu için bir şey anlatmıyordu, raketin kendisi
        // (ağırlık, denge, şaft, gerginlik) sayfanın dibindeydi. Şimdi sıra oyuncunun sorusuna göre: (1) elimde ne var → büyük raket
        // + dört ölçü çipi (dokununca tek cümle anlam), (2) sahada ne değişiyor → yalnız 50'den ayrılan çubuklar, işaret + sayıyla,
        // (3) tarz tek satır, dokununca eski tarz seçicisi yerinde açılır (§7 kademeli açma). Beş çubuğun tamamı yuva sayfalarında
        // ("Takımın şimdi") durur; burada kalkan bilgi yok, yalnız ilk ekrandan indi.
        string atlBilgi;          // açık ölçü çipi (null = kapalı); sayfa yeniden kurulunca da açık kalır
        bool atlTarzAcik;         // tarz seçicisi açık mı; "Bu tarzı seç" sonrası yeniden kurulumda açık kalsın
        VisualElement atlSahada, atlSahadaIc;
        // Kayıp rengi yalnız Atölye'nin Sahada kutusunda: yasin'in seçtiği taslak "verdiğin kırmızı" diyor, §8.2.2 mavi zeminde saf
        // kırmızıyı yasaklıyor. Açık mercan-pembe #FFB4AB kartta ~4,8:1 (gövde 4,5 sınırının üstü); anlam yine ▼ ve "−" ile de verilir.
        static readonly Color KAYIP = Kit.Hex("#FFB4AB");
        void EkipmanGovde(VisualElement c)
        {
            var gr = Ayar.gear;   // Seviye satırı kalktı (2026-11-05, Ar-Ge 11:40 #3): üst çubukta Sv + XP ve Tüy zaten var, Profil'de ayrıntı
            RaketVitrin(c);
            // 2026-11-22 inceleme (fikir 12:06 #6): çip bütün Atölye'yi kuruyordu. 2026-11-23 (Atölye A): eşit şartlar yalnız takım
            // çubuklarını değiştirir (Gear.KSv, GelisimCubuk), onları da artık yalnız Sahada kutusu gösterir: kutu yerinde kurulur.
            // 2026-11-26 inceleme (fikir 12:06 #3): çip Yuvalar ızgarasının altında, etkilediği kutudan bir ekran aşağıdaydı;
            // dokununca değişen şey görüş alanı dışında kalıyordu (§7.3 yakınlık). Artık Sahada kutusunun içinde, başlığın altında.
            // 2026-12-03 inceleme (fikir 02:05 #3): parlak çip + iki satır alt yazı sayfanın en ağır öğesiydi, bir ayar birincil eylem
            // gibi okunuyordu ve ×2'de başlığın altına sarıyordu. Aç/kapa her yerde aynı görünsün diye Ayarlar'daki AnahtarSatir
            // (solda ad + not, sağda anahtar; top yerinde kayar). Satır kutunun içi yeniden kurulurken kalır (geçiş kesilmez).
            // 2026-12-03 inceleme (fikir 02:05 #4, Atölye A: ilk hafta göz raket + Tarz'a): hiçbir çubuk 50'den ayrılmıyorsa ve eşit
            // şartlar kapalıysa kutu hiç kurulmaz (eşitlenecek bir şey yok, ~120 pt boş kutu Tarz'ı alt banda itiyordu). İlk fark
            // doğunca (raket/gelişim) kutu gelir; eşit şartlar açıksa kapatabilsin diye her zaman görünür.
            if (gr.eko.esit || SahadaFarkVar())
            {
                atlSahada = Kart("atl-sahada"); c.Add(atlSahada);
                atlSahada.Add(Yazi(L.T("Sahada"), 16, "kalin"));
                atlSahada.Add(AnahtarSatir(L.T("Eşit şartlar"), gr.eko.esit, () =>
                {
                    gr.eko.esit = !gr.eko.esit; Ayar.GearHesap(); Ayar.KaydetSonra();
                    if (atlSahadaIc == null || atlSahadaIc.panel == null) { SoyunmaGovdeKur(true); return; }
                    atlSahadaIc.Clear(); SahadaIc(atlSahadaIc); RenkSonrasiKirli(); kirli[(int)Sekme.Profil] = true;
                }, L.T("Serbest maçta yükseltmeler sayılmaz")));
                atlSahadaIc = new VisualElement(); atlSahada.Add(atlSahadaIc); SahadaIc(atlSahadaIc);
            }
            else { atlSahada = null; atlSahadaIc = null; }
            TarzSatir(c);
            // 2026-11-28 (finalize 1A): sap ölçüsü ve tel gerginliği Dolap'tan buraya geldi; raketin işlevi tek yerde.
            c.Add(Grup(L.T("Raket ayarı"))); var ra = Kart("raket-kimlik"); c.Add(ra); SapSecici(ra); TelKur(c);
            c.Add(Grup(L.T("Yuvalar"))); var iz = Satir("izgara"); iz.AddToClassList("yuva-izgara"); c.Add(iz);
            foreach (var Y in Gear.YUVA) iz.Add(YuvaKare(Y));
            c.Add(Grup(L.T("Ayakkabı tabanı"))); TabanBolum(c);
        }

        // Raket vitrini: 3B vitrin değil ("Vitrin yok" kararı sürer, RT maliyeti Dolap'ta), çizilmiş raket büyük. 2026-11-26'dan
        // beri oyuncunun raketi kendi renkleriyle (VitrinRaket); ton beyaz = dokunun rengi değişmez, sarı yalnız eylem/seçili.
        // 2026-11-28 inceleme (fikir 12:06 #3): yeni raket vitrinde bir karede beliriyordu; seçimden sonra 1,08 → 1 oturur (yalnız
        // scale, yerleşim yok; bolme--yeni kalıbı). Seçim yuva alt sayfasında olur ve sayfa açık kalır: pop sayfa kapanınca oynar
        // (Goster çağırır), yoksa örtünün arkasında boşa giderdi. Az-harekette sınıf eklenmez; ses ve titreşim seçimde zaten var.
        VisualElement vitrinRaketIk;
        void RaketPopOynat()
        {
            if (!raketPop || gez.AcikAltSayfa != null || vitrinRaketIk == null || vitrinRaketIk.panel == null) return;
            raketPop = false; if (Ayar.reduce) return;
            var ik = vitrinRaketIk; ik.AddToClassList("raket-pop"); ik.schedule.Execute(() => ik.RemoveFromClassList("raket-pop")).StartingIn(33);
        }
        void RaketVitrin(VisualElement c)
        {
            var gr = Ayar.gear; GearModel r; if (!Gear.GEAR["raket"].TryGetValue(gr.raket, out r)) return;
            // 2026-12-22 Konsept 03 bitiş (plan "Atölye": bantta senin raketin): raket ve adı kartın tepesinden görsel banda çıktı.
            // Arena görseli + alta koyulaşan gölge, solda küçük limon etiket ve dar italik raket adı, sağda takılı raketin kendi
            // renkleriyle çizimi (VitrinRaket). Ölçü çipleri ve "Raketi değiştir" kartta kalır.
            var bnt = new VisualElement(); bnt.AddToClassList("k3-bant"); bnt.AddToClassList("k3-bant--sayfa"); bnt.AddToClassList("k3-bant--raket"); bnt.pickingMode = PickingMode.Ignore; c.Add(bnt);
            K3Resim(bnt, "k3_arena");
            var ik = new Image { image = VitrinRaket(), scaleMode = ScaleMode.ScaleToFit }; ik.AddToClassList("atl-raket"); ik.AddToClassList("k3-raket"); ik.pickingMode = PickingMode.Ignore; bnt.Add(ik);
            vitrinRaketIk = ik; RaketPopOynat();
            K3Yazilar(bnt, L.T("Takılı raket"), L.T(r.ad), L.T("Çevrimiçi maçlarda ekipmanlar eşit"), Ikonlar.SekmeRaket, Px(34, 30));
            var k = Kart("atl-vitrin"); c.Add(k);
            // 2026-11-29 inceleme (fikir 17:06 #3): raket adının altındaki 13 pt "Takılı raket" kalktı (sayfa ve vitrin aynı şeyi söylüyor);
            // erişim etiketi aşağıda aynen. Atölye yazı basamakları 12/14/16/24 (§10.3; Kariyer, Antrenman, Gelişim #194–#198 ile aynı).
            Erisim.Etiket(bnt, L.T("Takılı raket") + ": " + L.T(r.ad) + ", " + L.T("Çevrimiçi maçlarda ekipmanlar eşit"), "baslik");

            int tmin, tmax; Gear.TelAralik(gr.raket, out tmin, out tmax); int tel = Mathf.RoundToInt(gr.tel);
            int dm = r.dengeMm ?? 290; string da = Gear.DengeAd(dm), saft = r.saft ?? "orta";
            // Aralık dışı gerginlik yalnız renkle verilmez (fikir 22:10 #5a kuralı): değerde ok, cümlede söz.
            string telOk = tel > tmax ? " ↑" : tel < tmin ? " ↓" : "";
            string[] ADLAR = { "Ağırlık", "Denge noktası", "Şaft", "Gerginlik" };   // "Denge" sözlükte "Balanced" (tarz adı), çipte ölçünün adı gerekir
            string[] DEGER = { (r.u != null ? r.u + " · " : "") + (r.gram ?? 0) + " g", BuyukIlk(L.T(da)), BuyukIlk(L.T(saft)), tel + " lbs" + telOk };
            string[] ANLAM = {
                L.T("Hafif raket elde hızlı döner; ağır raket topu daha sert iter, kolu daha çok yorar."),
                da == "kafa ağır" ? L.T("Kafa ağır: smaç ve clear güçlü, drive ve file geç kalır.")
                    : da == "kafa hafif" ? L.T("Kafa hafif: savunma ve file hızlı, smaç yumuşak.") : L.T("Dengeli: hücumda da savunmada da orta yol."),
                saft == "esnek" ? L.T("Esnek şaft zamanlama kaçsa da affeder, ama smaçı yavaşlatır.")
                    : saft == "orta" ? L.T("Orta şaft: esneklik ile güç arasında.") : L.T("Sert şaft hızlı kolda gücü doğrudan aktarır; zamanlama ister."),
                L.T("Gevşek tel geniş tatlı nokta, sıkı tel his ve kontrol verir.") + " " + L.T("Bu raket için {0}–{1} lbs.", tmin, tmax)
                    + (tel > tmax ? " " + L.T("Seninki önerinin üstünde.") : tel < tmin ? " " + L.T("Seninki önerinin altında.") : "") };
            var cipler = new VisualElement[4];
            var bilgi = Yazi("", 14, "atl-bilgi"); bilgi.pickingMode = PickingMode.Ignore; bool kurulu = false;   // ilk yazımda solma yok
            System.Action yaz = () =>
            {
                int a = System.Array.IndexOf(ADLAR, atlBilgi);
                for (int i = 0; i < 4; i++) if (cipler[i] != null) CipDurum(cipler[i], i == a);
                // 2026-11-26 inceleme (fikir 12:06 #4): satır None↔Flex açılıp kapanıyor, "Raketi değiştir" düğmesi her dokunuşta
                // aşağı-yukarı sıçrıyordu; çiplerin dokunulabilir olduğunu da hiçbir şey söylemiyordu. Seçim yokken aynı yerde soluk
                // ipucu cümlesi yer tutar; seçimde yeni metin .15 sn solarak belirir (yalnız opacity; hareketi azaltta anında).
                bilgi.text = a >= 0 ? ANLAM[a] : L.T("Bir ölçüye dokun, ne demek olduğunu söyleyelim.");
                bilgi.EnableInClassList("atl-bilgi--ipucu", a < 0);
                if (kurulu && !Ayar.reduce) { bilgi.AddToClassList("atl-bilgi--gir"); bilgi.schedule.Execute(() => bilgi.RemoveFromClassList("atl-bilgi--gir")).StartingIn(16); }
            };
            // 2×2 ızgara: §2.4 eşit öğe dizisi (çip flex-basis 0, iki satır aynı genişlik). Değer üstte (asıl bilgi), ad altında.
            for (int sat = 0; sat < 2; sat++)
            {
                var s = Satir("secim"); s.AddToClassList("atl-olcu"); k.Add(s); if (sat == 0) s.style.marginTop = -4;   // 2026-12-26: raket adı 22 Ara'da banda çıkınca üstte ~30 boşluk kalmıştı; çipin kendi 4'ü düşülür, kart içi eşit
                for (int j = 0; j < 2; j++)
                {
                    int i = sat * 2 + j; string adi = ADLAR[i];
                    cipler[i] = Cip(DEGER[i], atlBilgi == adi, () => { atlBilgi = atlBilgi == adi ? null : adi; yaz(); }, L.T(adi));
                    s.Add(cipler[i]);
                }
            }
            k.Add(bilgi); yaz(); kurulu = true;
            // Model ve gerginlik değişikliği raket yuvasının işi (teknik sayfa da orada); tek ikincil eylem.
            var d = Dugme(L.T("Raketi değiştir") + "  ›", () => YuvaAc("raket"), "dugme--hayalet"); d.style.marginTop = 8; k.Add(d);
        }
        // Vitrin raketi (2026-11-23, r265 karesi): kafa şekli simgesi (RaketSekil.Ikon, 96 px, ince kontur + çubuk) 88 pt'de büyüteç
        // gibi okunuyordu; yerine 256 px'lik beyaz siluet geldi. 2026-11-26 (yasin: "raket görseli daha gerçekçi olmalı", karar
        // kartında B önerisi): siluetin kafası da boyunun yarısıydı. Şimdi gerçek oranlı ve oyuncunun kendi raketi: Dolap'taki kafa
        // şekli, çerçeve, ana/çapraz tel, şaft ve grip rengi (maçtaki 3B raketle aynı kaynak, PlayerView.Benim). Çizim RaketCizim.Vitrin.
        // §8.2.7'den bilerek sapma: kozmetik renk burada arayüz rolü değil, nesnenin kendi rengi. Doku raket görünüşü değişince
        // yeniden üretilir (mono'da ~25 ms): UiKok menü durgunken ısıtır (vitrinRaketEski), Hud tuzağı için C# alanında tutulur.
        static Texture2D vitrinRaket; static string vitrinRaketAnahtar; internal static bool vitrinRaketEski = true;
        static Texture2D VitrinRaket()
        {
            var g = PlayerView.Benim(); var bos = new Color(.95f, .95f, .93f);
            Color cer = g.cerceve ?? new Color(.91f, .93f, .94f), tel = g.tel ?? bos, tel2 = g.tel2 ?? tel, saft = g.saft ?? RaketCizim.SAFT_VARSAYILAN, grip = g.grip ?? new Color(.15f, .15f, .17f);
            string kafa = g.kafa ?? "oval", an = kafa + cer + tel + tel2 + saft + grip; vitrinRaketEski = false;
            if (vitrinRaket != null && an == vitrinRaketAnahtar) return vitrinRaket;
            const int n = 256;
            if (vitrinRaket == null) vitrinRaket = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            vitrinRaket.SetPixels32(RaketCizim.Vitrin(n, kafa, cer, tel, tel2, saft, grip)); vitrinRaket.Apply(); vitrinRaketAnahtar = an;
            return vitrinRaket;
        }
        static string BuyukIlk(string s) { return string.IsNullOrEmpty(s) ? s : s.Substring(0, 1).ToUpper(L.Kultur) + s.Substring(1); }

        // Sahada: yalnız 50'den ayrılan takım çubukları. Satır: ad solda, ▲/▼ + işaretli sayı sağda; çubuk altında kendi satırında
        // (§1.3), ortada 50 çizgisi, fark ortadan dışa doğru boyanır (kazanç limon, kayıp KAYIP). Gelişim payı sayıya dahil.
        void SahadaIc(VisualElement k)
        {
            var v = Gear.Cubuklar(Ayar.GSE); var gel = Ayar.GelisimCubuk(); int n = 0;
            int[] once = sahadaOnce, onceGel = sahadaGel; sahadaOnce = (int[])v.Clone(); sahadaGel = gel != null ? (int[])gel.Clone() : null;
            for (int i = 0; i < 5; i++)
            {
                int g = gel != null ? Mathf.Min(gel[i], 100 - v[i]) : 0, t = v[i] + g, f = t - 50; if (f == 0) continue; n++;
                bool arti = f > 0; string adi = L.T(Gear.CUBUK_AD[i]);
                var r = new VisualElement(); r.AddToClassList("atl-delta"); r.pickingMode = PickingMode.Ignore; k.Add(r);
                var ust = Satir("arali"); ust.pickingMode = PickingMode.Ignore; r.Add(ust);
                ust.Add(Yazi(adi, 12, "atl-delta-ad"));
                var sag = Satir("rakip-satir"); sag.pickingMode = PickingMode.Ignore; sag.style.marginTop = 0; ust.Add(sag);
                sag.Add(Ikon(arti ? Ikonlar.Yukari : Ikonlar.Asagi, 12, arti ? LIMON : KAYIP));
                var sy = Yazi((arti ? "+" : "−") + Mathf.Abs(f), 12, arti ? "atl-arti" : "atl-eksi"); sag.Add(sy);
                var iz = new VisualElement(); iz.AddToClassList("atl-delta-iz"); iz.pickingMode = PickingMode.Ignore; r.Add(iz);
                var dl = new VisualElement(); dl.AddToClassList("atl-delta-dolu"); dl.AddToClassList(arti ? "atl-delta-dolu--arti" : "atl-delta-dolu--eksi"); dl.pickingMode = PickingMode.Ignore;
                dl.style.width = Length.Percent(Mathf.Min(50, Mathf.Abs(f))); iz.Add(dl);
                // 2026-11-26 inceleme (fikir 02:06 #7): raket/gelişim değişince kutu yeniden kurulup çubuk bir karede yer değiştiriyordu,
                // oyuncu neyin değiştiğini görmüyordu. Değeri öncekinden farklı çubuk 50 çizgisinden dışa büyür (.22 sn ease-out, yalnız
                // scale: yerleşim yeniden hesaplanmaz). İlk kurulumda ve hareketi azaltta yok. Stil kurulumda bir kez yazılır.
                if (once != null && !Ayar.reduce && SahadaToplam(once, onceGel, i) != t) DeltaBuyu(dl, arti);
                var orta = new VisualElement(); orta.AddToClassList("atl-delta-orta"); orta.pickingMode = PickingMode.Ignore; iz.Add(orta);
                Erisim.Etiket(r, adi + " " + t + ", " + L.T(arti ? "ortalamadan {0} fazla" : "ortalamadan {0} eksik", Mathf.Abs(f)), "metin");
            }
            // Boş durum tasarlanır (§10.3): tek cümle; 50 çizgisinin ne olduğu her durumda alt satırda.
            // 2026-11-26 inceleme (fikir 02:06 #5b): boş kutu iki açıklama cümlesiyle doluydu; boşken tek cümle (ne yapınca dolacağı),
            // "50 ortalama" dipnotu yalnız çubuk varken (çizginin ne olduğunu çubuk görünce sorar).
            if (n == 0) { k.Add(Yazi(L.T("Raket ya da gelişim değişince fark burada görünür."), 15, "soluk")); return; }
            var dn = Yazi(L.T("50 ortalama. Ekipman ve gelişimden gelir; tarz ve görünüm değiştirmez."), 12, "soluk"); dn.style.marginTop = 8; k.Add(dn);
        }

        // Sahada kutusunda gösterilecek en az bir fark var mı (SahadaIc ile aynı hesap, öğe kurmadan).
        static bool SahadaFarkVar()
        {
            var v = Gear.Cubuklar(Ayar.GSE); var gel = Ayar.GelisimCubuk();
            for (int i = 0; i < 5; i++) if (SahadaToplam(v, gel, i) != 50) return true;
            return false;
        }
        static int[] sahadaOnce, sahadaGel;   // önceki Sahada çubukları (ekipman + gelişim payı); yalnız değişeni oynatmak için
        static int SahadaToplam(int[] v, int[] gel, int i) { return v[i] + (gel != null ? Mathf.Min(gel[i], 100 - v[i]) : 0); }
        static void DeltaBuyu(VisualElement dl, bool arti)
        {
            dl.style.transformOrigin = new TransformOrigin(arti ? Length.Percent(0) : Length.Percent(100), Length.Percent(50));
            dl.style.scale = new Scale(new Vector3(0, 1, 1)); dl.AddToClassList("atl-delta-dolu--buyu");
            dl.schedule.Execute(() => dl.style.scale = new Scale(Vector3.one)).ExecuteLater(16);
        }

        // Tarz tek satır: dokununca eski seçici (sekmeler + kart + "Bu tarzı seç") altında açılır; yerinde, sayfa kurulmaz (§7.8).
        void TarzSatir(VisualElement c)
        {
            string cur = Ayar.Tarz, ad = cur; foreach (var t in Karakter.Tarzlar) if (t.id == cur) ad = L.T(t.ad);
            tarzKap = new VisualElement(); tarzKap.AddToClassList("atl-tarz-kap");
            // 2026-11-26 inceleme (fikir 02:06 #5, §7.2 tek birincil eylem): Tarz, "Raketi değiştir" ile aynı boy ve dolguda tam genişlik
            // düğmeydi; göz nereye gideceğini bilmiyordu. Artık iOS Ayarlar değer satırı (DegerSatir kalıbı): solda "Tarz", sağda seçili
            // tarz + ›; bütün satır dokunma alanı (≥ 56 pt), açılınca sağdaki yazı "Kapat" olur. Yerinde açılan seçici aynı.
            var d = new VisualElement(); d.AddToClassList("liste-satir"); d.AddToClassList("anahtar-satir"); d.AddToClassList("atl-tarz");
            var yz = new VisualElement(); yz.AddToClassList("anahtar-yazilar"); yz.pickingMode = PickingMode.Ignore; d.Add(yz);
            var ta = Yazi(L.T("Tarz"), 16, "dugme-yazi"); ta.style.whiteSpace = WhiteSpace.NoWrap; yz.Add(ta);
            var dg = Yazi((atlTarzAcik ? L.T("Kapat") : ad) + "  ›", 16, "dugme-alt"); dg.AddToClassList("deger-yazi"); dg.pickingMode = PickingMode.Ignore; d.Add(dg);
            d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() =>
            {
                Tik(); atlTarzAcik = !atlTarzAcik;
                if (atlTarzAcik && tarzKap.childCount == 0) TarzGovde(tarzKap);
                tarzKap.style.display = atlTarzAcik ? DisplayStyle.Flex : DisplayStyle.None;
                dg.text = (atlTarzAcik ? L.T("Kapat") : ad) + "  ›";
                Erisim.Etiket(d, L.T("Tarz: {0}", ad) + ", " + (atlTarzAcik ? L.T("açık") : L.T("kapalı")), "dugme");
            }));
            Erisim.Etiket(d, L.T("Tarz: {0}", ad) + ", " + (atlTarzAcik ? L.T("açık") : L.T("kapalı")), "dugme");
            c.Add(d); c.Add(tarzKap);
            if (atlTarzAcik) TarzGovde(tarzKap); else tarzKap.style.display = DisplayStyle.None;
        }

        // 2026-11-28 (finalize 1A): RaketKimlikKart (Dolap'taki kimlik + sap kartı) kalktı; sap ve gerginlik Atölye'nin "Raket ayarı" bölümünde.
        // Sap ölçüsü (dev thread kararı 2026-11-07): G4 kalın · G5 · G6 ince, ücretsiz, toplamı nötr; sargı (grip yuvası) üstüne biner.
        void SapSecici(VisualElement k)
        {
            var gr = Ayar.gear;
            var bas = Satir("arali"); bas.style.marginTop = 8; k.Add(bas); bas.Add(Yazi(L.T("Sap ölçüsü"), 14, "kalin")); bas.Add(Yazi(Gear.SapMm(gr.sap, L.T("inç")), 12, "soluk"));
            // 2026-11-08 (yasin: "butonlarda taşan"): etki çip alt yazısıydı ("Bilek ve drive +3 · kontrol −3", 154 pt > 77 pt çip).
            // Çipte yalnız ölçü ve kısa ad; seçilenin etkisi altında tek satır, tarz haplarıyla aynı dil (▲ limon, ▼ soluk).
            var r = Satir("secim"); k.Add(r);
            foreach (var sp in new[] { "G4", "G5", "G6" })
            {
                string s_ = sp;
                r.Add(Cip(sp, gr.sap == sp, () => { if (gr.sap == s_) return; gr.sap = s_; Ayar.GearHesap(); Ayar.KaydetSonra(); Degisti(); if (gez.Ust != null) SoyunmaGovdeKur(true); },
                    sp == "G4" ? L.T("Kalın") : sp == "G6" ? L.T("İnce") : L.T("Orta")));
            }
            var etki = Satir("tarz-haplar"); etki.pickingMode = PickingMode.Ignore; k.Add(etki);
            if (gr.sap == "G4") { TarzHap(etki, Ikonlar.Yukari, LIMON, L.T("Kontrol +3"), false); TarzHap(etki, Ikonlar.Asagi, SOLUK, L.T("Drive −3"), true); }
            else if (gr.sap == "G6") { TarzHap(etki, Ikonlar.Yukari, LIMON, L.T("Bilek ve drive +3"), false); TarzHap(etki, Ikonlar.Asagi, SOLUK, L.T("Kontrol −3"), true); }
            else etki.Add(Yazi(L.T("Nötr: artı ve eksi yok"), 12.5f, "soluk"));
            k.Add(Yazi(L.T("Seviye istemez. Kalın sargı sapı yarım ölçü kalınlaştırır."), 12, "soluk"));
        }
        static string KalinlikYaz(float mm) { return mm.ToString("0.00", L.Kultur) + " mm"; }

        // Teknik sayfa: raket yuvasının alt sayfasında. Her ölçü değer + ne demek + maçta ne yapar.
        // Kalın sargı sapı yarım ölçü kalınlaştırır; gerçek oyuncu bunu "G5 + sargı" diye söyler (fikir 22:10 #5b).
        static string SapYazi(Gear gr) { return gr.grip == "kalin" ? gr.sap + " + " + L.T("sargı") : gr.sap; }
        void TeknikKur(VisualElement c, string dene = null)
        {
            var gr = Ayar.gear; GearModel r; if (!Gear.GEAR["raket"].TryGetValue(dene ?? gr.raket, out r) || r.u == null) return;
            teknikAcik = null; teknikOk = null;
            c.Add(Grup(L.T("Teknik sayfa") + " · " + L.T(r.ad) + (dene != null ? " " + L.T("(deneniyor)") : "")));
            var k = Kart("teknik-kart"); c.Add(k);
            string kim = Gear.Kimlik(r, SapYazi(gr), r.saft != null ? L.T(r.saft) : null); if (kim != null) k.Add(Yazi(kim, 14, "kimlik-satir"));
            int dm = r.dengeMm ?? 290; string da = Gear.DengeAd(dm);
            // İnceleme 2026-11-15 12:05 #2: denerken sayfa yalnız denenenin sayısını yazıyordu; oyuncu iki sayfa arasında ezber
            // yapıyordu. Şimdi her satırda seçili rakete fark: işaretli sayı ya da "seninki …". Yalnız yazı (renk yok), aynıysa boş.
            GearModel s0 = null; if (dene != null && dene != gr.raket) Gear.GEAR["raket"].TryGetValue(gr.raket, out s0);
            int sdm = s0 != null ? s0.dengeMm ?? 290 : dm;
            string sTel = s0 != null ? (s0.telMin ?? 20) + "–" + (s0.telMax ?? 28) + " lbs" : null, tel = (r.telMin ?? 20) + "–" + (r.telMax ?? 28) + " lbs";
            TeknikSatir(k, "Ağırlık", r.u + " · " + (r.gram ?? 0) + " g " + L.T("(telsiz)"), "U sınıfı: 5U 75–79 g, 4U 80–84 g, 3U 85–89 g. Hafif raket elde hızlı döner; ağır raket topu daha sert iter, kolu daha çok yorar.", s0 != null ? Fark((r.gram ?? 0) - (s0.gram ?? 0), " g") : null);
            TeknikSatir(k, "Denge noktası", dm + " mm · " + L.T(da), "Sapın ucundan ağırlık merkezine uzaklık. Kafa ağır: smaç ve clear güçlü, drive ve file geç. Kafa hafif: savunma ve file hızlı, smaç yumuşak.", s0 != null ? Fark(dm - sdm, " mm") : null);
            TeknikSatir(k, "Şaft", L.T(r.saft ?? "orta"), "Esnek şaft affeder: zamanlama kaçsa da top yerine gider (tatlı nokta geniş, sapma az), ama topu bir an tutar, smaç yavaşlar. Sert şaft hızlı kolda gücü doğrudan aktarır; zamanlama ister, tatlı nokta daralır.", s0 != null && (s0.saft ?? "orta") != (r.saft ?? "orta") ? L.T("seninki {0}", L.T(s0.saft ?? "orta")) : null);
            TeknikSatir(k, "Önerilen gerginlik", tel, "Üreticinin gövdeye yazdığı aralık. Gevşek tel tramplen ve geniş tatlı nokta, sıkı tel his ve kontrol verir.", sTel != null && sTel != tel ? L.T("seninki {0}", sTel) : null);
            TeknikSatir(k, "Sap ölçüsü", gr.sap + " · " + Gear.SapMm(gr.sap, L.T("inç")), "Sap çevresi; sayı büyüdükçe incelir. Kalın sap (G4) sağlam tutuş ve kontrol, ince sap (G6) parmak ve bilek oyunu, hızlı drive.");
            k.Add(Yazi(L.T("Maçta") + ": " + L.T(r.n), 12, "ipucu"));
        }
        // İşaretli fark ("seninkinden −5 g"); eksi için tipografik eksi (U+2212), tire değil.
        static string Fark(int d, string birim) { return d == 0 ? null : L.T("seninkinden {0}", (d > 0 ? "+" : "\u2212") + System.Math.Abs(d) + birim); }
        // fark (denerken, seçili rakete göre) değerin altında kendi satırında, sağa yaslı: değer sütunu daralmadığı için aynı
        // satıra eklenince büyük yazıda kart dışına taşardı.
        // 2026-12-01 inceleme (fikir 12:06 #3, §7.5 kademeli açma): beş satırın her birinde her zaman açık 2–3 cümlelik paragraf
        // vardı; büyük yazıda kart ekranı birkaç kez aşıyor, değerler paragrafların arasında kayboluyordu. Satır varsayılan
        // "ad · değer (fark)"; satıra dokununca anlamı açılır, bir anda tek satır açık. Geçiş yok (hareketi azaltla aynı), yalnız
        // display değişir, sayfa yeniden kurulmaz. Satır ≥ 44 pt. Ekran okuyucu anlamı kapalıyken de okur. "Maçta" satırı açık kalır.
        // 2026-12-02 inceleme (fikir 02:05 #3, §6.2 tek davranış): Nasıl oynanır'daki açılır satırla aynı his: ok sınıfla .15 sn döner,
        // anlam .12 sn belirir (ant-liste + koz-solgun; hareketi azaltta anlık), etiket açık/kapalı durumunu söyler.
        VisualElement teknikAcik, teknikOk, teknikS; string teknikEt;
        void TeknikSatir(VisualElement k, string ad, string deger, string anlam, string fark = null)
        {
            var s = Satir("arali"); s.style.marginTop = 4; s.style.minHeight = 44; k.Add(s); s.Add(Yazi(L.T(ad), 14, "kalin"));
            var sag = Satir("rakip-satir"); sag.style.marginTop = 0; sag.style.flexShrink = 0f; sag.pickingMode = PickingMode.Ignore; s.Add(sag);
            var v = Yazi(deger, 14, "rakam"); sag.Add(v);
            var ok = Ikon(Ikonlar.Asagi, 12, SOLUK); ok.style.marginLeft = 8; ok.AddToClassList("teknik-ok"); sag.Add(ok);
            if (fark != null) { var f = Yazi(fark, 12, "rakam"); f.AddToClassList("soluk"); f.style.alignSelf = Align.FlexEnd; f.style.whiteSpace = WhiteSpace.Normal; f.style.unityTextAlign = TextAnchor.MiddleRight; k.Add(f); }
            var a = Yazi(L.T(anlam), 12, "soluk"); a.style.whiteSpace = WhiteSpace.Normal; a.style.display = DisplayStyle.None; a.AddToClassList("ant-liste"); if (!Ayar.reduce) a.AddToClassList("koz-solgun"); k.Add(a);
            string et = L.T(ad) + ", " + deger + (fark != null ? ", " + fark : "") + ", " + L.T(anlam);
            s.AddToClassList("basilir"); s.AddManipulator(new Clickable(() =>
            {
                bool ac = teknikAcik != a;
                if (teknikAcik != null)
                {
                    teknikAcik.style.display = DisplayStyle.None; if (!Ayar.reduce) teknikAcik.AddToClassList("koz-solgun"); teknikOk.RemoveFromClassList("teknik-ok--acik");
                    Erisim.Etiket(teknikS, teknikEt, "dugme", false, false, L.T("kapalı"));
                }
                teknikAcik = ac ? a : null; teknikOk = ac ? ok : null; teknikS = ac ? s : null; teknikEt = ac ? et : null;
                if (ac)
                {
                    a.style.display = DisplayStyle.Flex; ok.AddToClassList("teknik-ok--acik");
                    if (!Ayar.reduce) a.schedule.Execute(() => { if (teknikAcik == a) a.RemoveFromClassList("koz-solgun"); }).StartingIn(16);
                    Erisim.Etiket(s, et, "dugme", false, false, L.T("açık"));
                }
                Tik();
            }));
            Erisim.Etiket(s, et, "dugme", false, false, L.T("kapalı"));
        }

        // Yuva kartı: dokununca yuva sayfası. "Hazır" = yükseltme alınabilir ya da seviyesi gelmiş, Tüy'ü yeten model var.
        VisualElement YuvaKare(Yuva Y)
        {
            var gr = Ayar.gear; int sv = gr.eko.sv[Y.k], f, kp; bool hazir = gr.YukseltOlur(Y.k, out f, out kp) || gr.AlinabilirVar(Y.m);
            var m = Gear.GEAR[Y.m][gr.Secili(Y.m)];
            var kart = Kart("yuva-kare"); kart.AddToClassList("dugme");
            kart.Add(Yazi(L.T(Y.ad), 12, "soluk")); var mAd = Yazi(L.T(m.ad), 16, "kalin"); kart.Add(mAd); SozcukSigdir(mAd);   // 2026-12-23 (r741, 320 pt: "Dayanıklı" harf ortasından bölünüyordu)
            var bol = Satir("seviye-bolme"); bol.pickingMode = PickingMode.Ignore; kart.Add(bol);
            for (int i = 0; i < 10; i++) { var b = new VisualElement(); b.AddToClassList("bolme"); b.AddToClassList("bolme--kucuk"); if (i < sv) b.AddToClassList("bolme--dolu"); b.pickingMode = PickingMode.Ignore; bol.Add(b); }
            var alt = Satir("rakip-satir"); alt.pickingMode = PickingMode.Ignore; kart.Add(alt); alt.Add(Yazi(L.T("Kademe {0}/10", sv), 12, "soluk"));
            // 2026-12-23 (13 boylu tur, Atölye: "Hazır" kartın sağından 10 pt taşıyordu): kademe ve "↑ Hazır" sığmazsa alt satıra iner.
            if (hazir) { alt.style.flexWrap = Wrap.Wrap; var hg = Satir(); hg.pickingMode = PickingMode.Ignore; hg.style.flexShrink = 0; hg.style.alignItems = Align.Center; hg.style.marginLeft = 0; hg.style.marginRight = 0;
                var h = Ikon(Ikonlar.Yukari, 12, TURUNCU); h.style.marginLeft = 8; hg.Add(h); var hy = Yazi(L.T("Hazır"), 12, "durum-gecti"); hy.style.marginLeft = 4; hg.Add(hy); alt.Add(hg); }
            kart.AddManipulator(new Clickable(() => { Tik(); YuvaAc(Y.k); }));
            Erisim.Etiket(kart, L.T(Y.ad) + ", " + L.T(m.ad) + ", " + L.T("Kademe {0}/10", sv) + (hazir ? ", " + L.T("yükseltme ya da yeni model hazır") : ""), "dugme");
            return kart;
        }

        // 5 çubuk: ad, iz (50'de nötr çizgisi), değer; karsi verildiyse ▲/▼ (nötr modele göre). canli: tel kaydırıcısı günceller.
        // gel: gelişimin çubuk başına payı (yalnız "Takımın şimdi"); ekipman dolgusunun ucunda limon (= sen) tonla durur ve
        // değerin yanında "+n" yazar: renk tek başına taşımaz, erişilebilirlik etiketi de söyler.
        void CubukKart(VisualElement c, int[] v, int[] karsi, bool canli, string[] adlar = null, int[] gel = null)
        {
            var AD = adlar ?? Gear.CUBUK_AD; if (canli) { canliGel.Clear(); canliArti.Clear(); }
            for (int i = 0; i < 5; i++)
            {
                var r = Satir("stat-satir"); r.pickingMode = PickingMode.Ignore; c.Add(r);
                r.Add(Yazi(L.T(AD[i]), 12, "stat-ad"));
                var iz = new VisualElement(); iz.AddToClassList("stat-iz"); iz.pickingMode = PickingMode.Ignore; r.Add(iz);
                var dl = new VisualElement(); dl.AddToClassList("stat-dolu"); dl.style.width = Length.Percent(v[i]); dl.pickingMode = PickingMode.Ignore; iz.Add(dl);
                int g = gel != null ? Mathf.Min(gel[i], 100 - v[i]) : 0;
                var gd = new VisualElement(); gd.AddToClassList("stat-gelisim"); gd.pickingMode = PickingMode.Ignore; gd.style.left = Length.Percent(v[i]); gd.style.width = Length.Percent(g); gd.style.display = g > 0 ? DisplayStyle.Flex : DisplayStyle.None; iz.Add(gd);
                var orta = new VisualElement(); orta.AddToClassList("stat-orta"); orta.pickingMode = PickingMode.Ignore; iz.Add(orta);
                var dg = Yazi((v[i] + g).ToString(), 12, "stat-deger"); r.Add(dg);
                Label ar = null; if (gel != null) { ar = Yazi(g > 0 ? "+" + g : "", 12, "stat-arti"); ar.style.display = g > 0 ? DisplayStyle.Flex : DisplayStyle.None; r.Add(ar); }
                string yonGel = g > 0 ? ", " + L.T("gelişimden artı {0}", g) : "";
                int fark = karsi != null ? v[i] - karsi[i] : 0; string yon = "";
                var isk = new VisualElement(); isk.AddToClassList("stat-isaret"); isk.pickingMode = PickingMode.Ignore; r.Add(isk);
                if (fark != 0) { isk.Add(Ikon(fark > 0 ? Ikonlar.Yukari : Ikonlar.Asagi, 12, fark > 0 ? LIMON : SOLUK));   /* 2026-11-07 (AD7): ▲ limon, ▼ soluk; orkide yalnız rakip */ yon = ", " + L.T(fark > 0 ? "artı {0}" : "eksi {0}", Mathf.Abs(fark)); }
                Erisim.Etiket(r, L.T(AD[i]) + " " + (v[i] + g) + yonGel + yon, "metin");
                if (canli) { canliDolgu.Add(dl); canliDeger.Add(dg); canliGel.Add(gd); canliArti.Add(ar); }
            }
        }
        void CanliCubukYaz()
        {
            if (canliDolgu.Count != 5) return; var v = Gear.Cubuklar(Ayar.GSE); var gel = Ayar.GelisimCubuk(); bool gv = canliGel.Count == 5;
            for (int i = 0; i < 5; i++)
            {
                int g = gv ? Mathf.Min(gel[i], 100 - v[i]) : 0;
                canliDolgu[i].style.width = Length.Percent(v[i]); canliDeger[i].text = (v[i] + g).ToString();
                if (gv) { canliGel[i].style.left = Length.Percent(v[i]); canliGel[i].style.width = Length.Percent(g); canliGel[i].style.display = g > 0 ? DisplayStyle.Flex : DisplayStyle.None; var a = canliArti[i]; if (a != null) { a.text = g > 0 ? "+" + g : ""; a.style.display = g > 0 ? DisplayStyle.Flex : DisplayStyle.None; } }
                var b = canliDeger[i].parent.userData as ErisimBilgi; if (b != null) b.etiket = L.T(Gear.CUBUK_AD[i]) + " " + (v[i] + g) + (g > 0 ? ", " + L.T("gelişimden artı {0}", g) : "");
            }
        }

        // ---- yuva sayfası (alt sayfa) ----
        void YuvaSayfaKur()
        {
            var Y = Gear.YuvaOf(yuvaAcik) ?? Gear.YUVA[0]; var gr = Ayar.gear; int L_ = gr.Seviye();
            var c = AltSayfaKur(L.T(Y.ad)); canliDolgu.Clear(); canliDeger.Clear();
            YuvaKur(c, Y, L_);
            if (Y.k == "tel") TelKur(c);
            // 2026-11-13 inceleme #1: raket almadan önce "takımım nasıl değişir" görülmüyordu (kartta çubuk yok, 7 Kas kararı;
            // "Takımın şimdi" ve Teknik sayfa yalnız seçili raket). Model kartının gövdesine dokunmak = dene: üstteki kart o
            // raketle yeniden hesaplanır (Gear.Hesap, kayda yazılmaz), her çubukta ▲/▼ seçili rakete göre (ok + erişim etiketi
            // "artı n"; renk tek başına değil), Teknik sayfa o raketi anlatır. Sayfadan çıkınca deneme silinir (ayakkabı kipi gibi).
            // 2026-11-28 inceleme (fikir 12:06 #2): dene dokunuşu bütün alt sayfayı (yuva kartı, model listesi) baştan kuruyordu;
            // artık yalnız bu kap (Teknik + Takımın kartı) ve model kartlarının "denenen" sınıfı değişir (RaketDene).
            // 2026-12-04 inceleme (fikir 12:06 #4): raket yuvasında model seçmek için Yükselt, Kordaj ve Teknik + Takımın kabı
            // kaydırılıyordu; asıl karar (hangi model) en alttaydı. Modeller artık deneme kabının üstünde; kap "ayrıntı" olarak
            // altta kalır, denemenin anlık sonucu kartın kendi fark satırında (#1, DenemeFarkYaz).
            denemeKap = new VisualElement(); denemeKart.Clear(); denemeEtiket.Clear(); denemeFark.Clear();
            c.Add(Grup(L.T("Modeller")));
            foreach (var m in Gear.GEAR[Y.m].Values) ModelKart(c, Y, m);
            c.Add(denemeKap); DenemeBolumKur(denemeKap, Y);
            if (gr.eko.esit) c.Add(Yazi(L.T("Eşit şartlar açık: serbest maçta sayılmaz, kariyerde sayılır"), 15, "soluk"));
        }

        VisualElement denemeKap; readonly Dictionary<string, VisualElement> denemeKart = new Dictionary<string, VisualElement>(); readonly Dictionary<string, string> denemeEtiket = new Dictionary<string, string>(); readonly Dictionary<string, Label> denemeFark = new Dictionary<string, Label>();
        void DenemeBolumKur(VisualElement c, Yuva Y)
        {
            var gr0 = Ayar.gear; string dr_ = Y.k == "raket" && deneRaket != null && deneRaket != gr0.raket && Gear.GEAR["raket"].ContainsKey(deneRaket) ? deneRaket : null;
            if (Y.k == "raket") TeknikKur(c, dr_);
            if (dr_ == null) { c.Add(Grup(L.T("Takımın şimdi"))); var kc = Kart("cubuk-kart"); c.Add(kc); CubukKart(kc, Gear.Cubuklar(Ayar.GSE), null, true, null, Ayar.GelisimCubuk()); }
            else
            {
                string eski = gr0.raket; gr0.raket = dr_; GearStats dgs; try { dgs = gr0.Hesap(); } finally { gr0.raket = eski; }
                c.Add(Grup(L.T("Takımın") + " · " + L.T(Gear.GEAR["raket"][dr_].ad) + " " + L.T("(deneniyor)")));
                var kc = Kart("cubuk-kart"); kc.AddToClassList("denenen"); c.Add(kc); CubukKart(kc, Gear.Cubuklar(dgs), Gear.Cubuklar(Ayar.GSE), false, null, Ayar.GelisimCubuk());
                kc.Add(Yazi(L.T("Oklar seçili raketine göre. Karta yeniden dokununca deneme kapanır."), 15, "soluk"));
            }
        }

        void ModelKart(VisualElement c, Yuva Y, GearModel m)
        {
            var gr = Ayar.gear; var du = gr.Durum(Y.m, m.id); string id = m.id;
            var kart = Kart("model-kart"); if (du == ModelDurum.Secili) kart.AddToClassList("secili"); if (du == ModelDurum.Kilitli) kart.AddToClassList("kilitli"); c.Add(kart);
            bool denenir = Y.m == "raket" && du != ModelDurum.Secili; if (denenir && deneRaket == id) kart.AddToClassList("denenen");
            if (denenir) kart.AddToClassList("basilir");
            if (denenir) kart.RegisterCallback<ClickEvent>(e => { for (var t = e.target as VisualElement; t != null && t != kart; t = t.parent) if (t.ClassListContains("dugme")) return; RaketDene(id); });
            var bas = Satir("arali"); kart.Add(bas); bas.Add(Yazi(L.T(m.ad), 16, "kalin"));
            var dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; bas.Add(dr); string durum;
            if (du == ModelDurum.Secili) { dr.Add(Ikon(Ikonlar.Tik, 14, TURUNCU)); durum = L.T("Seçili"); }
            else if (du == ModelDurum.Kilitli) { dr.Add(Ikon(Ikonlar.Kilit, 14, SOLUK)); durum = KilitKalan(m.sv, gr.Seviye()); }
            else if (du == ModelDurum.Alinir) durum = m.fiyat + " " + L.T("Tüy"); else durum = L.T("Senin");
            // 2026-11-28 inceleme (fikir 12:06 #4): alınır kartta fiyat hem başlıkta hem düğmede yazıyordu, Tüy yetmezken başlıktaki tam
            // fiyat ile düğmedeki eksik yan yana karışıyordu. Fiyat yalnız düğmede (dükkân kalıbı); erişim etiketi durum'la söylemeye devam eder.
            if (du != ModelDurum.Alinir) { var dy = Yazi(durum, 12, du == ModelDurum.Secili ? "durum-gecti" : "durum-kilit"); dy.style.marginLeft = 4; dr.Add(dy); }
            var ns = Yazi(L.T(m.n), 12, "ipucu"); kart.Add(ns);
            if (Y.m == "raket") { string kim = Gear.Kimlik(m, Ayar.gear.sap); if (kim != null) kart.Add(Yazi(kim, 12, "kimlik-satir")); }   // gerçek raketin gövde satırı
            else if (Y.m == "kordaj" && m.kalinlik.HasValue) kart.Add(Yazi(L.T("Tel kalınlığı") + " " + KalinlikYaz(m.kalinlik.Value), 12, "soluk"));
            if (m.renk != null) { var rr = Satir("rakip-satir"); rr.pickingMode = PickingMode.Ignore; kart.Add(rr); var n = new VisualElement(); n.AddToClassList("renk-nokta"); n.style.backgroundColor = Kit.Hex(m.renk); rr.Add(n); rr.Add(Yazi(L.T("Görünüm rengi"), 12, "soluk")); }
            // 2026-11-07 inceleme (fikir 06:03 #5): model kartında 5 çubuk yok. Kategori sayfasında 4–6 model × 5 çubuk 20–30 çubuk
            // ediyordu; arcade oyuncu farkı çubuktan değil m.n cümlesinden ("Güç +6 · drive +4 · tatlı nokta dar") okur, kart yarıya
            // iner, büyük yazıda kaydırma azalır. Sayısal 5 çubuk sayfanın üstündeki "Takımın şimdi" kartında; seçince o kart yenilenir.
            Erisim.Etiket(kart, L.T(m.ad) + ", " + L.T(m.n) + ", " + durum + (denenir ? ", " + L.T(deneRaket == id ? "deneniyor" : "dokun, takımında dene") : ""), "metin", du == ModelDurum.Secili);
            if (denenir)
            {
                denemeKart[id] = kart; denemeEtiket[id] = L.T(m.ad) + ", " + L.T(m.n) + ", " + durum;
                // 2026-12-04 inceleme (fikir 12:06 #1): denemenin sonucu (Takımın kartı ▲/▼) listenin altında, görünmeyen yerde
                // değişiyordu; dokunulan kartta "ne değişti" yoktu. Denenen kartta tek satır: en büyük artı ve en büyük eksi (işaret +
                // yazı, renk tek başına değil). Satır kurulumda gizli durur, dokunuşta yalnız metin ve görünürlük yazılır.
                var fark = Yazi("", 12, "kalin"); fark.pickingMode = PickingMode.Ignore; fark.style.marginTop = 8; kart.Add(fark); denemeFark[id] = fark;
                DenemeFarkYaz(id);
            }
            if (du == ModelDurum.Acik) kart.Add(Y.m == "raket" || Y.m == "kordaj" ? Sesli(Dugme(L.T("Seç"), () => ModelSec(Y, id), "model-dugme"), SES_KENDI) : Dugme(L.T("Seç"), () => ModelSec(Y, id), "model-dugme"));   // raket/kordaj kendi vuruş sesini çalar
            else if (du == ModelDurum.Alinir)
            {
                if (gr.AlOlur(Y.m, id)) kart.Add(Sesli(Dugme(L.T("Al · {0}", m.fiyat + " " + L.T("Tüy")), () => { if (gr.Al(Y.m, id)) { root.sfx.Yukselt(); Yerel.Hap("flow"); ModelSec(Y, id, true); } }, "dugme--birincil", L.T("Bir kez alınır, hep senin"), 16), SES_AL));
                else kart.Add(HedefDugme(Y.m, id, m.fiyat - gr.eko.GucTuy, gr.eko.satin > 0 ? GucEksik(m.fiyat - gr.eko.GucTuy) : L.T("{0} Tüy · {1} eksik", m.fiyat, m.fiyat - gr.eko.GucTuy), Degisti));   // 2026-11-02 hedef eşya
            }
            // 2026-11-30 inceleme (fikir 12:06 #4, §7.3): kilitli kartın dibindeki "Sv N gerekli" pasif kutusu kalktı; başlıktaki kilit +
            // "Sv N · K seviye kaldı" aynı bilgiyi veriyor (erişim etiketi durum'la söyler), kategori sayfası 3–4 ölü kutu kısaldı.
        }

        void DenemeFarkYaz(string id)
        {
            if (!denemeFark.TryGetValue(id, out var f)) return;
            bool d = id == deneRaket; f.style.display = d ? DisplayStyle.Flex : DisplayStyle.None; if (!d) return;
            int[] yeni = Ayar.gear.CubuklarIle("raket", id), simdi = Gear.Cubuklar(Ayar.GSE); int ai = -1, ei = -1;
            for (int i = 0; i < yeni.Length; i++)
            {
                int df = yeni[i] - simdi[i];
                if (df > 0 && (ai < 0 || df > yeni[ai] - simdi[ai])) ai = i;
                if (df < 0 && (ei < 0 || df < yeni[ei] - simdi[ei])) ei = i;
            }
            string a = ai >= 0 ? L.T(Gear.CUBUK_AD[ai]) + " +" + (yeni[ai] - simdi[ai]) : null, e = ei >= 0 ? L.T(Gear.CUBUK_AD[ei]) + " -" + (simdi[ei] - yeni[ei]) : null;
            f.text = a != null && e != null ? a + " · " + e : a ?? e ?? L.T("Takımın değişmez");
        }

        void RaketDene(string id)
        {
            deneRaket = deneRaket == id ? null : id; Tik();
            if (gez.AcikAltSayfa != Gezinti.YUVA) return;
            if (denemeKap != null && denemeKap.panel != null)
            {
                foreach (var kv in denemeKart)
                {
                    bool d = kv.Key == deneRaket; kv.Value.EnableInClassList("denenen", d);
                    Erisim.Etiket(kv.Value, denemeEtiket[kv.Key] + ", " + L.T(d ? "deneniyor" : "dokun, takımında dene") + (d ? ", " + denemeFark[kv.Key].text : ""), "metin");
                }
                foreach (var k in denemeFark.Keys) DenemeFarkYaz(k);
                var Y = Gear.YuvaOf(yuvaAcik) ?? Gear.YUVA[0];
                denemeKap.Clear(); DenemeBolumKur(denemeKap, Y);
                if (!Ayar.reduce) { var k = denemeKap; k.AddToClassList("ant-liste"); k.AddToClassList("koz-solgun"); k.schedule.Execute(() => k.RemoveFromClassList("koz-solgun")).StartingIn(16); }
                return;
            }
            var eski = altSayfa != null ? altSayfa.Q<ScrollView>() : null; Vector2 of = eski != null ? eski.scrollOffset : Vector2.zero; YuvaSayfaKur(); KaydirmaGeri(altSayfa, of);
        }
        // 2026-11-28 inceleme (fikir 12:06 #1): alımdan gelince (sessiz) ödül paketi Al düğmesinde çaldı (Yukselt + flow); burada
        // ikinci ses ve titreşim aynı karede üst üste biniyordu. Ayrı UstKur da kalktı: Degisti ustKirli'yi koyup üst çubuğu bir kez kurar.
        void ModelSec(Yuva Y, string id, bool sessiz = false)
        {
            var gr = Ayar.gear; if (!gr.Sec(Y.m, id)) return; if (Y.m == "raket") { deneRaket = null; raketPop = gez.sekme == Sekme.Atolye; }
            Ayar.GearHesap(); Ayar.KaydetSonra(); root.vitrin.Yenile();
            if (!sessiz) { if (Y.m == "raket" || Y.m == "kordaj") { root.sfx.Deneme(); Yerel.Vurus("smash", "perfect", false); } else root.sfx.UiSes("kaydir"); }   // 2026-11-22: giyilen parça yerine oturur (kaydir)
            // 2026-11-30 inceleme (fikir 17:06 #1): sap çipi ve model seçimi de Yükselt kalıbına geçti; sekme açıkken Degisti gövdeyi
            // zaten kuruyor (SekmeYerindeKur), ardından SoyunmaGovdeKur ikinci kez kuruyordu: Atölye'nin en sık iki dokunuşu ×2 öğe.
            Degisti(); if (gez.Ust != null) SoyunmaGovdeKur(true);
        }

        void YuvaKur(VisualElement c, Yuva Y, int L_)
        {
            var gr = Ayar.gear; int sv = gr.eko.sv[Y.k]; bool tam = sv >= 10; int f = tam ? 0 : Gear.YUK_FIYAT[sv - 1], gk = tam ? 0 : Gear.YUK_SV[sv - 1];
            bool kilit = !tam && L_ < gk, az = !tam && gr.eko.GucTuy < f;
            var kart = Kart("yuva"); c.Add(kart);
            var r = Satir("yuva-satir"); kart.Add(r);
            var sol = new VisualElement(); sol.AddToClassList("yuva-sol"); sol.pickingMode = PickingMode.Ignore; r.Add(sol);
            // 2026-11-21 inceleme (fikir 07:06 #4): başlık her yuvada aynı "Yuva kademesi", asıl bilgi altta 12 pt soluk "4/10 · Tel"
            // idi; sayfa başlığı yuvayı zaten söylüyor. Büyük yazı kademenin kendisi (Tennis Clash "Seviye 4"), alt satır kalktı.
            sol.Add(Yazi(L.T("Kademe {0}/10", sv), 16, "kalin"));
            var bol = Satir("seviye-bolme"); bol.pickingMode = PickingMode.Ignore; sol.Add(bol);
            for (int i = 0; i < 10; i++) { var b = new VisualElement(); b.AddToClassList("bolme"); if (i < sv) b.AddToClassList("bolme--dolu"); b.pickingMode = PickingMode.Ignore; bol.Add(b);
                // 2026-11-21 inceleme (fikir 07:06 #3): yükseltme anında yeni dolan bölme sessizce dolu çiziliyordu (görüntü kanalı yalnız
                // çubuk kayması). Bölme 1,25'ten 1'e iner (0,18 sn, yalnız scale: yerleşim yok); az-harekette sınıf hiç eklenmez.
                if (i == sv - 1 && yukK == Y.k && !Ayar.reduce) { b.AddToClassList("bolme--yeni"); b.schedule.Execute(() => b.RemoveFromClassList("bolme--yeni")).StartingIn(33); }
            }
            string ne = tam ? L.T("Tam") : kilit ? L.T("Sv {0} gerekli", gk) : az ? GucEksik(f - gr.eko.GucTuy) : L.T("Yükselt · {0}", f + " " + L.T("Tüy"));
            VisualElement dg;
            if (tam || kilit || az) dg = Pasif(ne);   // kapı varsa nedeni yazar, düğme pasif ama okunur (§2.3)
            else dg = Dugme(ne, () =>
            {
                var once = gr.YukDegerler(Y.k, 0);
                // 2026-11-20 inceleme (fikir 07:06 #2, TAKILMA YOK): ödül karesinde gövde iki kez (Degisti açık sekmeyi zaten kuruyor),
                // üst çubuk iki kez kuruluyor ve PlayerPrefs.Save eşzamanlı yazılıyordu. Kombin alımıyla aynı kalıp: gövde ve üst çubuk
                // birer kez (sayfa açıksa Degisti sekmeyi kurmaz, o zaman gövde ayrıca); diske yazma bir sonraki karede (yükseltme
                // bellekte kesin, kayıp penceresi tek kare). Parlama, ses ve titreşim ilk karede kalır.
                if (gr.Yukselt(Y.k))
                {
                    Ayar.GearHesap(); root.sfx.Yukselt(); Yerel.Hap("flow"); if (root.vitrin.gameObject.activeSelf) root.vitrin.Parlat(Y.k); yukOnce = once; yukK = Y.k;
                    // 2026-11-21 inceleme (fikir 07:06 #3): Atölye vitrinsiz; Parlat kapalı vitrinde yalnız sayaç sıfırlıyor, ışıltı oyuncu
                    // Dolap'a geçince bağlamsız oynuyordu. Vitrin görünmüyorsa parlama yok (görüntü kanalı burada bölme "pop"u).
                    Degisti(); if (gez.Ust != null) SoyunmaGovdeKur(true);
                    var sk = sekmeKok[(int)gez.sekme]; if (sk != null && sk.panel != null) sk.schedule.Execute(() => Ayar.Kaydet()).StartingIn(0); else Ayar.Kaydet();
                }
            }, "dugme--birincil", null, 15); if (!(tam || kilit || az)) dg.AddToClassList(SES_AL);
            dg.AddToClassList("yuva-dugme"); r.Add(dg); { var dy = dg.Q<Label>(null, "dugme-yazi"); if (dy != null) SozcukSigdir(dy); }   // 2026-12-22 (r506 büyük: "Upgrad/e · 50 Feathe/rs")
            Erisim.Etiket(kart, L.T(Y.ad) + ", " + sv + "/10", "metin");
            if (gr.eko.satin > 0 && !tam) { var pn = Yazi(L.T("Paketten gelen {0} Tüy'ün ekipmanda geçmez.", Sayi(gr.eko.satin)), 12, "soluk"); pn.style.whiteSpace = WhiteSpace.Normal; pn.style.marginTop = 8; kart.Add(pn); }
            if (!tam) Onizle(kart, Y.k);
        }
        // 2026-12-31: cüzdanında paketten gelen Tüy olan oyuncu üstte 4.000 görüp "300 Tüy daha gerekli" okuyunca hata sanır; hangi
        // Tüy'ün gerektiği yazılır. Paket almamış oyuncu eski cümleyi görür.
        string GucEksik(int eksik) { return Ayar.gear.eko.satin > 0 ? L.T("{0} kazanılmış Tüy gerekli", eksik) : L.T("{0} Tüy daha gerekli", eksik); }

        // Yükseltme önizlemesi (HTML yukOnizle): çubuk 1. seviyeden 10. seviyeye; gri = şimdi, yeşil uç = yükseltince.
        void Onizle(VisualElement kart, string k)
        {
            var gr = Ayar.gear; int sv = gr.eko.sv[k]; var su = gr.YukDegerler(k, 0); var son = gr.YukDegerler(k, 1); var ta = gr.YukDegerler(k, 1 - sv); var tav = gr.YukDegerler(k, 10 - sv);
            bool var_ = false; bool kay = yukK == k && yukOnce != null && !Ayar.reduce;
            foreach (var a in Gear.YUK_ETKI[k])
            {
                float d = son[a] / su[a] - 1; if (d < .002f) continue; var_ = true; string aa = a;
                System.Func<float, float> W_ = v => Mathf.Clamp(4 + (v - ta[aa]) / (Mathf.Abs(tav[aa] - ta[aa]) > 1e-6f ? tav[aa] - ta[aa] : 1) * 96, 4, 100);
                var r = Satir("onizle"); r.pickingMode = PickingMode.Ignore; kart.Add(r);
                r.Add(Yazi(L.T(Gear.ETKI_AD[a]), 12, "onizle-ad"));
                var iz = new VisualElement(); iz.AddToClassList("onizle-iz"); iz.pickingMode = PickingMode.Ignore; r.Add(iz);
                var yes = new VisualElement(); yes.AddToClassList("onizle-yesil"); yes.style.width = Length.Percent(W_(son[a])); iz.Add(yes);
                var gri = new VisualElement(); gri.AddToClassList("onizle-gri"); iz.Add(gri);
                float hedef = W_(su[a]);
                // 2026-10-27 performans turu 2: kayma genişlik geçişiydi (0,5 sn boyunca her karede Yoga yerleşimi); şimdi genişlik
                // baştan hedefte, eski değerden yatay ölçekle (sol kenardan) 1'e geçer: yalnız dönüşüm, yerleşim değişmez.
                gri.style.width = Length.Percent(hedef);
                if (kay && yukOnce.ContainsKey(a) && hedef > 0) { float s0 = Mathf.Clamp(W_(yukOnce[a]) / hedef, 0, 4); gri.style.scale = new Scale(new Vector3(s0, 1, 1)); gri.AddToClassList("onizle-kayar"); gri.schedule.Execute(() => gri.style.scale = new Scale(Vector3.one)).StartingIn(33); }
                r.Add(Yazi("+" + Mathf.Max(1, Mathf.RoundToInt(d * 100)) + "%", 12, "onizle-yuzde"));
                Erisim.Etiket(r, L.T(Gear.ETKI_AD[a]) + " +" + Mathf.Max(1, Mathf.RoundToInt(d * 100)) + "%", "metin");
            }
            if (yukK == k) { yukK = null; yukOnce = null; }
            if (var_ && gr.eko.esit) kart.Add(Yazi(L.T("Eşit şartlar açık: serbest maçta sayılmaz, kariyerde sayılır"), 15, "soluk"));
        }

        void TelKur(VisualElement c)
        {
            var gr = Ayar.gear;
            telYazi = Grup(TelBaslik()); c.Add(telYazi);   // 2026-11-07 tek tip bölüm başlığı
            var r = Satir("tel-satir"); c.Add(r);
            var eksi = Dugme("−", () => TelAdim(-1), "ikon-dugme"); Erisim.Etiket(eksi, L.T("Tel gerginliği") + " −1", "dugme"); r.Add(eksi); if (Ayar.gear.tel > 18) eksi.AddToClassList(SES_KENDI);   // her adım deneme smacını çalar; sınırda düz tıklama
            var sl = new Slider(18, 32) { value = gr.tel }; sl.AddToClassList("tel-kaydirici"); r.Add(sl);
            Erisim.Etiket(sl, L.T("Tel gerginliği"), "kaydirici", false, false, Mathf.RoundToInt(gr.tel) + " lbs");
            sl.RegisterValueChangedCallback(e =>
            {
                float yeni = Mathf.Round(e.newValue); if (yeni == gr.tel) return; TelTik(gr.tel, yeni); gr.tel = yeni; Ayar.GearHesap(); telDegisti = true; TelYaz();
            });
            // bırakınca kaydet + deneme smacı (HTML: deneme smacı titreşimiyle); tutamak işaretçiyi yakaladığı için TrickleDown
            sl.RegisterCallback<PointerUpEvent>(e => TelBitti(), TrickleDown.TrickleDown);
            sl.RegisterCallback<PointerCaptureOutEvent>(e => TelBitti(), TrickleDown.TrickleDown);
            var arti = Dugme("+", () => TelAdim(1), "ikon-dugme"); Erisim.Etiket(arti, L.T("Tel gerginliği") + " +1", "dugme"); r.Add(arti); if (Ayar.gear.tel < 32) arti.AddToClassList(SES_KENDI);
            telNot = Yazi(TelNot(), 12, "soluk"); telNot.style.whiteSpace = WhiteSpace.Normal; c.Add(telNot);
        }
        // Raketin önerdiği aralık her zaman yazılır; dışına çıkınca oyun engellemez, ne olacağını söyler (gerçekte de üretici garantisi dışı).
        static string TelNot()
        {
            int tmin, tmax; Gear.TelAralik(Ayar.gear.raket, out tmin, out tmax); int t = Mathf.RoundToInt(Ayar.gear.tel);
            string ar = L.T("Raketin önerisi {0}–{1} lbs", tmin, tmax);
            if (t > tmax) ar += " · " + L.T("üstündesin: kontrol artar, tatlı nokta çok daralır");
            else if (t < tmin) ar += " · " + L.T("altındasın: top tramplenden çıkar, kontrol azalır");
            // 2026-11-08: üç ayrı bilgi " · " ile tek paragrafa yapışıktı; his bir satır, öneri aralığı bir satır.
            string his = Gear.TelStats(Ayar.gear.tel).n; if (his == "Orta") his = "Orta: güç ve kontrol dengede";   // tek sözcük "Orta" bir şey anlatmıyordu
            return L.T(his) + "\n" + ar + ". " + L.T("Seviye istemez.");
        }
        static string TelBaslik() { return L.T("Tel gerginliği") + " · " + Mathf.RoundToInt(Ayar.gear.tel) + " lbs"; }
        void TelYaz()
        {
            if (telYazi != null) telYazi.text = TelBaslik(); if (telNot != null) telNot.text = TelNot();
            CanliCubukYaz();
        }
        Slider TelKaydirici() { var sl = altSayfa != null ? altSayfa.Q<Slider>() : null; return sl ?? (soyunmaGovde != null ? soyunmaGovde.Q<Slider>(null, "tel-kaydirici") : null); }
        void TelAdim(int d)
        {
            var gr = Ayar.gear; float yeni = Mathf.Clamp(gr.tel + d, 18, 32); if (yeni == gr.tel) return;
            TelTik(gr.tel, yeni, false); gr.tel = yeni; Ayar.GearHesap(); telDegisti = true; var sl = TelKaydirici(); if (sl != null) sl.SetValueWithoutNotify(yeni); TelYaz(); TelBitti();
        }
        // 2026-11-13 inceleme #2: kaydırıcı sürüklenirken dilsizdi (14 basamak elde hissedilmiyordu; ses ve titreşim yalnız
        // bırakınca). Her tam lbs: iOS seçici gibi tek tık + kısa tel çınlaması (en çok 25 ms'de bir, hızlı sürüklemede ≤40/sn).
        // Raketin önerdiği aralığın kenarını geçerken bir kez "poor" deseni: sınır elde hissedilir. Titreşim Yerel.Cal kapısından
        // (Ayar.titresim). −/+ düğmesi bırakınca deneme smacını zaten çaldığı için orada yalnız sınır titreşimi.
        float telTikT = -1;
        void TelTik(float eski, float yeni, bool tik = true)
        {
            int tmin, tmax; Gear.TelAralik(Ayar.gear.raket, out tmin, out tmax);
            bool sinir = (eski <= tmax) != (yeni <= tmax) || (eski >= tmin) != (yeni >= tmin);
            if (sinir) { Yerel.Hap("poor"); if (tik) root.sfx.TelTik(yeni); telTikT = Time.unscaledTime; return; }
            if (!tik || Time.unscaledTime - telTikT < .025f) return; telTikT = Time.unscaledTime;
            Yerel.Hap("tick"); root.sfx.TelTik(yeni);
        }
        void TelBitti()
        {
            if (!telDegisti) return; telDegisti = false; Ayar.KaydetSonra(); root.sfx.Deneme(); Yerel.Vurus("smash", "perfect", false);
            // 2026-11-29 inceleme (fikir 22:06 #5, her olay üç kanal): tel ayarı ses + haptik veriyordu, raket tepkisizdi. Bırakınca
            // vitrin raketi seçimdeki gibi 1,08 → 1 oturur (aşağıdaki yeniden kurulum RaketPopOynat'ı çağırır; alt sayfa açıksa kapanınca).
            raketPop = gez.sekme == Sekme.Atolye;
            var sl = TelKaydirici(); if (sl != null) { var b = sl.userData as ErisimBilgi; if (b != null) b.deger = Mathf.RoundToInt(Ayar.gear.tel) + " lbs"; }
            // modellerin çubukları gerginliğe bağlı: bırakınca yuva sayfası ve Soyunma gövdesi yeniden kurulur (sürüklerken değil).
            sayfa.schedule.Execute(() => { if (gez.AcikAltSayfa == Gezinti.YUVA) { var eski = altSayfa != null ? altSayfa.Q<ScrollView>() : null; Vector2 of = eski != null ? eski.scrollOffset : Vector2.zero; YuvaSayfaKur(); KaydirmaGeri(altSayfa, of); } SoyunmaGovdeKur(true); }).StartingIn(16);
        }

        // ---- Tarz segmenti (karakter, adım 6) ----
        // 2026-11-19 (yasin seçimi "Atölye A", artifact AhLNpXh8XkiHWsZk1kkz3H): beş uzun kart (her biri ad, cümle, 2–4 hap) yerine
        // tek seçici: üstte tarz çipleri (yatay şerit, seçili ✓ + çerçeve, kilitli "Sv n"), altında önizlenen tarzın kartı. Kartta
        // etkiler hap değil çubuk: orta çizgi = Dengeli, artı sağa limon, eksi sola soluk; ▲/▼ simgesi ve "+%6" yazısı yanında
        // (renk körlüğü: yön biçimden ve yazıdan okunur). Tek birincil eylem "Bu tarzı seç"; kilitliyse pasif düğme kaç seviye kaldığını
        // söyler (kilitli tarz da önizlenir: önce gör, sonra hedefle). Çubuk boyu = etiketteki yüzde / ÇUBUK_TAVAN (etiket etki
        // çarpanıyla aynı ölçüde, karakter.json tarzlar_not); ayrı veri yok. Çubuk 0'dan büyür (.22 sn; hareketi azaltta anında).
        string tarzOnizle; const float CUBUK_TAVAN = 40f;
        // 2026-11-19 (Ar-Ge 12:06 #2, takılma yok): önizleme çipi yalnız bu bölümü yeniler; eskiden bütün Atölye (başlık, takım
        // kartı, raket, 6 yuva, taban; ~60 öğe) baştan kuruluyor, kaydırma yeri iki kez yazılıyordu. Gerçek seçim ("Bu tarzı seç")
        // takım gücünü değiştirdiği için sayfayı baştan kurmaya devam eder.
        VisualElement tarzKap;
        void TarzYerinde()
        {
            if (tarzKap == null || tarzKap.panel == null) { SoyunmaGovdeKur(true); return; }
            // 2026-11-22 inceleme (fikir 12:06 #8): kart bir karede değişiyordu. Antrenman listesindeki kalıp: iç kap her seferinde
            // yeni doğar, .12 sn opacity ile belirir (ekrandaki kaba eklense önce sönerdi); hareketi azaltta sınıf yok.
            tarzKap.Clear(); var ic = new VisualElement(); ic.AddToClassList("ant-liste");
            if (!Ayar.reduce) { ic.AddToClassList("koz-solgun"); ic.schedule.Execute(() => ic.RemoveFromClassList("koz-solgun")).StartingIn(16); }
            TarzGovde(ic); tarzKap.Add(ic);
        }
        bool tarzPop, raketPop;   // "Bu tarzı seç"ten sonraki ilk kurulumda kartın ✓'si bir kez büyüyüp oturur
        void TarzGovde(VisualElement c)
        {
            int sv = Ayar.gear.Seviye(); string cur = Ayar.Tarz; if (tarzOnizle == null) tarzOnizle = cur;
            TarzBilgi on = null; foreach (var t in Karakter.Tarzlar) if (t.id == tarzOnizle) on = t;
            if (on == null) { tarzOnizle = cur; foreach (var t in Karakter.Tarzlar) if (t.id == cur) on = t; }
            c.Add(Yazi(L.T("Ücretsiz. Maç dışında istediğin an değiştir."), 12, "soluk"));   // 2026-11-05 (Ar-Ge 11:40 #3): 3 satır → tek cümle
            var hk = new ScrollView(ScrollViewMode.Horizontal); hk.AddToClassList("kategori-kaydir"); hk.AddToClassList("tarz-kaydir");
            hk.horizontalScrollerVisibility = ScrollerVisibility.Hidden; hk.verticalScrollerVisibility = ScrollerVisibility.Hidden; c.Add(hk);
            var ray = Satir("segment"); ray.AddToClassList("kategori-ray"); hk.Add(ray); VisualElement secEl = null;
            foreach (var t in Karakter.Tarzlar)
            {
                string id = t.id; bool acik = sv >= t.sv;
                var d = Cip(L.T(t.ad), id == tarzOnizle, () => { if (tarzOnizle == id) return; tarzOnizle = id; TarzYerinde(); }, acik ? null : L.T("Sv {0}", t.sv));   // 2026-11-21 inceleme (fikir 07:06 #5): "Seçili" alt yazısı altındaki kartta "✓ Seçili" olarak tekrar ediyordu; seçim çerçeve + erişim etiketiyle
                d.AddToClassList("segment-cip"); var eb = d.userData as ErisimBilgi; if (eb != null) eb.rol = "sekme"; ray.Add(d); if (id == tarzOnizle) secEl = d;
            }
            if (secEl != null) OrtayaKaydir(hk, secEl);
            if (on == null) return;
            bool oAcik = sv >= on.sv, oSecili = cur == on.id;
            var kart = Kart("tarz-kart"); if (oSecili) kart.AddToClassList("secili"); if (!oAcik) kart.AddToClassList("kilitli"); c.Add(kart);
            var bas = Satir("arali"); bas.pickingMode = PickingMode.Ignore; kart.Add(bas); bas.Add(Yazi(L.T(on.ad), 16, "kalin"));
            var dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; bas.Add(dr); string durum;
            if (oSecili)
            {
                var tk = Ikon(Ikonlar.Tik, 14, TURUNCU); dr.Add(tk); durum = L.T("Seçili");
                if (tarzPop && !Ayar.reduce) { tk.AddToClassList("tarz-tik"); tk.AddToClassList("bolme--yeni"); tk.schedule.Execute(() => tk.RemoveFromClassList("bolme--yeni")).StartingIn(33); }
                tarzPop = false;
            }
            else if (!oAcik) { dr.Add(Ikon(Ikonlar.Kilit, 14, SOLUK)); durum = KilitKalan(on.sv, sv); }
            else durum = L.T("Seçilebilir");
            var dy = Yazi(durum, 12, oSecili ? "durum-gecti" : oAcik ? "durum-simdi" : "durum-kilit"); dy.style.marginLeft = 4; dr.Add(dy);
            if (!string.IsNullOrEmpty(on.oz)) { var oz = Yazi(L.T(on.oz), 14, "tarz-oz"); oz.pickingMode = PickingMode.Ignore; kart.Add(oz); }
            int n = 0;
            foreach (var a in Parcalar(on.arti)) { TarzCubuk(kart, L.T(a), a, false); n++; }
            foreach (var e in Parcalar(on.eksi)) { TarzCubuk(kart, L.T(e), e, true); n++; }
            if (n == 0) kart.Add(Yazi(L.T("Hiçbir çubuk değişmez."), 12, "soluk"));
            Erisim.Etiket(bas, L.T(on.ad) + (!string.IsNullOrEmpty(on.oz) ? ", " + L.T(on.oz) : "") + ", " + durum, "metin", oSecili, !oAcik);
            if (oSecili) return;
            string ad = L.T(on.ad);
            // 2026-11-22 inceleme (fikir 12:06 #3): oyunun gücünü değiştiren seçim yalnız ortak Tik'le sessiz geçiyordu. Raket seçimi
            // gibi üç kanal: deneme vuruşu sesi + başarı titreşimi + kartın ✓'si .18 sn 1,25→1 (yalnız scale; hareketi azaltta yok,
            // ses ve titreşim kalır). Takım çubukları değiştiği için sayfa yine kurulur (yer korunur).
            if (oAcik) { var sd = Dugme(L.T("Bu tarzı seç"), () => { Ayar.ilerleme.Tarz = on.id; Ayar.GearHesap(); Ayar.KaydetSonra(); kirli[(int)Sekme.Profil] = true; root.sfx.Deneme(); Yerel.Hap("flow"); tarzPop = true; SoyunmaGovdeKur(true); }, "dugme--birincil"); sd.style.marginTop = 12; sd.AddToClassList(SES_KENDI); Erisim.Etiket(sd, L.T("Bu tarzı seç") + ": " + ad, "dugme"); kart.Add(sd); }
            else { var pd = Pasif(KilitKalan(on.sv, sv)); pd.style.marginTop = 12; kart.Add(pd); }
        }
        // Etki çubuğu: ad (etiketin yüzdesiz kısmı değil, tam etiket: "Smaç hızı +%6") + iz. Yüzde etiketten okunur; okunamazsa
        // çubuk tavanın %25'i (yön yine doğru, sayı yazıda).
        void TarzCubuk(VisualElement k, string yazi, string ham, bool eksi)
        {
            var r = new VisualElement(); r.AddToClassList("tarz-cubuk"); r.pickingMode = PickingMode.Ignore; k.Add(r);
            var ust = Satir("rakip-satir"); ust.pickingMode = PickingMode.Ignore; r.Add(ust);
            ust.Add(Ikon(eksi ? Ikonlar.Asagi : Ikonlar.Yukari, 12, eksi ? SOLUK : LIMON));
            var y = Yazi(yazi, 14, eksi ? "soluk" : null); y.style.marginLeft = 4; y.style.whiteSpace = WhiteSpace.Normal; y.style.flexShrink = 1; ust.Add(y);
            var iz = new VisualElement(); iz.AddToClassList("tarz-cubuk-iz"); iz.pickingMode = PickingMode.Ignore; r.Add(iz);
            var orta = new VisualElement(); orta.AddToClassList("tarz-cubuk-orta"); orta.pickingMode = PickingMode.Ignore; iz.Add(orta);
            var dl = new VisualElement(); dl.AddToClassList("tarz-cubuk-dolu"); dl.AddToClassList(eksi ? "tarz-cubuk-dolu--eksi" : "tarz-cubuk-dolu--arti"); dl.pickingMode = PickingMode.Ignore; iz.Add(dl);
            float yuz = Yuzde(ham), hedef = Mathf.Clamp(yuz / CUBUK_TAVAN, .08f, 1f) * 50f;
            // 2026-11-22 inceleme (fikir 12:06 #5): genişlik geçişi .22 sn boyunca her karede yerleşim hesaplatıyordu. Yükseltme
            // önizlemesindeki kalıp (27 Eki performans turu 2): genişlik baştan hedefte, yatay ölçek 0→1 (orta çizgiden: artı sol
            // kenardan, eksi sağ kenardan; USS transform-origin). Yalnız dönüşüm, yerleşim değişmez.
            dl.style.width = Length.Percent(hedef);
            if (!Ayar.reduce) { dl.style.scale = new Scale(new Vector3(0, 1, 1)); dl.schedule.Execute(() => { dl.style.scale = new Scale(Vector3.one); Kalite.Hareket(); }).StartingIn(16); }
            Erisim.Etiket(r, (eksi ? L.T("Eksi") : L.T("Artı")) + ": " + yazi, "metin");
        }
        static float Yuzde(string s)
        {
            int i = s.IndexOf('%'); if (i < 0) return CUBUK_TAVAN * .25f; int j = i + 1, v = 0; bool var_ = false;
            while (j < s.Length && char.IsDigit(s[j])) { v = v * 10 + (s[j] - '0'); j++; var_ = true; }
            return var_ ? v : CUBUK_TAVAN * .25f;
        }
        // Kilit satırı (2026-11-07 stüdyo UX4): "Sv 8 gerekli" hedef vermiyordu; kaç seviye kaldığı da yazar. Kilit Tüy ile aşılmaz (karar sabit).
        static string KilitKalan(int gerek, int simdi) { int k = gerek - simdi; return k > 0 ? L.T("Sv {0} · {1} seviye kaldı", gerek, k) : L.T("Sv {0} gerekli", gerek); }
        static IEnumerable<string> Parcalar(string s) { if (string.IsNullOrEmpty(s)) yield break; foreach (var p in s.Split(new[] { " · " }, System.StringSplitOptions.RemoveEmptyEntries)) yield return p.Trim(); }
        void TarzHap(VisualElement s, Texture2D ik, Color renk, string yazi, bool eksi)
        {
            var h = new VisualElement(); h.AddToClassList("tarz-hap"); if (eksi) h.AddToClassList("tarz-hap--eksi"); h.pickingMode = PickingMode.Ignore; s.Add(h);
            var i = Ikon(ik, 12, renk); i.style.marginRight = 4; h.Add(i); var y = Yazi(yazi, 12.5f, "tarz-hap-yazi"); y.style.whiteSpace = WhiteSpace.Normal; h.Add(y);
        }

        // ---- Görünüm segmenti (karakter, adım 6) ----
        class Ornek { public string id, ad, renk, neden, kisa; public bool acik, parla; public Texture2D doku; }   // doku: 2026-11-21 forma deseni önizlemesi   // parla: ışın/mistik öğe (köşede ◆, etikette "parlar")   // kisa: kilitli karede görünen kısa koşul ("Sv 14")

        // Renk örnekleri: kare (44 pt) + seçili ✓ ve kalın çerçeve; "modelin rengi" kişi simgesiyle; kilitli kilit + "Sv n".
        // Başlıkta seçilenin adı (renk körlüğü: hangisinin seçili olduğu yazıyla da okunur).
        // 2026-11-22 inceleme (fikir 12:06 #1, takılma yok): renk dokunuşu bütün Dolap gövdesini (kategori şeridi, kombinler, bütün
        // sıralar) baştan kuruyordu; Dolap'ta en sık yapılan iş renk denemek. Artık yalnız eski ve yeni karenin içi, başlıktaki ad
        // ve erişim durumu yerinde yazılır. İki durumda gövde yine kurulur: `yerinde: false` (forma rengi: desen önizlemeleri forma
        // renginde çizilir, GearHesap; saç, ten, ayakkabı rengi: aynı sayfadaki küçük resimler o renkle çizilir, Portre.DeneAnahtar)
        // ve kombin satırındaki "Giyili" yuvası değişince (KombinAyni bütün görünüşe bakar). Yerinde kalanlar: raket renkleri
        // (grip, kordaj, çapraz tel), kaplama, şaft, şort, desen.
        void OrnekSira(VisualElement c, string baslik, List<Ornek> l, string secili, System.Action<string> sec, bool yuvarlak = false, bool yerinde = true)
        {
            string sad = ""; foreach (var o in l) if (o.id == secili) sad = L.T(o.ad);
            var g = Grup(baslik + " · " + sad); c.Add(g); var s = Satir("renkler"); c.Add(s);
            foreach (var o in l)
            {
                var d = new VisualElement(); d.AddToClassList("renk"); d.AddToClassList(yuvarlak ? "renk--yuvarlak" : o.doku == null ? "renk--genis" : "renk--forma"); if (!o.acik) d.AddToClassList("renk--kilit");
                d.style.backgroundColor = o.renk != null ? Kit.Hex(o.renk) : Kit.Hex("#22343a");
                if (o.doku != null) { d.style.backgroundImage = new StyleBackground(o.doku); d.style.backgroundColor = Kit.Hex("#22343a"); d.AddToClassList("renk--forma"); }   // 2026-12-22: karo formanın önden resmi, koyu zeminde, oranı bozulmadan
                OrnekIc(d, o, o.id == secili, baslik);
                d.AddToClassList("basilir");
                if (o.acik) { var oo = o; var dd = d; d.AddManipulator(new Clickable(() => OrnekDokun(s, g, l, oo, dd, baslik, sec, yerinde))); }
                else { var oo = o; var dd = d; d.AddManipulator(new Clickable(() => KilitDokun(g, dd, oo, baslik))); }
                s.Add(d);
            }
            if (!yuvarlak) SonSiraDolgu(s, l.Count > 0 && l[l.Count - 1].doku != null ? "renk--forma" : "renk--genis");
        }
        // 2026-12-23: karolar satırı doldurmak için büyür; son satırda tek kalan karo ötekilerden geniş duruyordu. Görünmez, yüksekliği sıfır dolgu
        // öğeleri son satırı tamamlar (en çok beş sütun). Karolardan sonra eklenir: OrnekDokun sırayla (s[i] ↔ l[i]) eşler.
        // 2026-12-27: yalnız forma deseninde değil, renk satırlarının hepsinde (iPad'de "Sv 20" ve "Sv 30" yarım satır genişliğindeydi).
        void SonSiraDolgu(VisualElement s, string sinif)
        {
            for (int i = 0; i < 4; i++)
            {
                var b = new VisualElement(); b.AddToClassList("renk"); b.AddToClassList(sinif); b.pickingMode = PickingMode.Ignore; b.style.visibility = Visibility.Hidden;
                b.style.height = 0; b.style.minHeight = 0; b.style.marginTop = 0; b.style.marginBottom = 0; b.style.borderTopWidth = 0; b.style.borderBottomWidth = 0; s.Add(b);
            }
        }
        void OrnekIc(VisualElement d, Ornek o, bool on, string baslik)
        {
            d.Clear(); d.EnableInClassList("renk--secili", on);
            Color zemin = o.renk != null ? Kit.Hex(o.renk) : Kit.Hex("#22343a");
            bool acikZemin = o.renk != null && zemin.r * .3f + zemin.g * .59f + zemin.b * .11f > .55f; Color ik = acikZemin ? Color.black : Color.white;
            if (on) d.Add(Ikon(Ikonlar.Tik, 18, ik));
            // 2026-11-23 inceleme (fikir 02:06 #2): kilitli karo %55 soluktu; açılacak rengin gerçeği görünmüyor, desen üstündeki kilit
            // yazısı okunmuyordu. Karo tam renkte; kilit + koşul alt kenarda koyu hapta (her zeminde aynı beyaz yazı, açık kontur).
            // Kilitli/açık ayrımı soluklukla değil hapla (ui-ux-pro #31). Hap küçük: desenin üst yarısı görünür kalır.
            else if (!o.acik)
            {
                var hp = new VisualElement(); hp.AddToClassList("renk-kilit-hap"); hp.pickingMode = PickingMode.Ignore; d.Add(hp);
                // 2026-12-27: dairede uzun kısaltma (Danca "Niv. 16") kilitle birlikte sığmıyor; hap ve seviye kilidi zaten anlatır.
                bool dar = d.ClassListContains("renk--yuvarlak") && o.kisa != null && o.kisa.Length > 5; if (!dar) hp.Add(Ikon(Ikonlar.Kilit, 10, Color.white)); if (!string.IsNullOrEmpty(o.kisa)) { var sy = Yazi(o.kisa, 10, "renk-kilit-yazi"); sy.style.color = Color.white; if (dar) sy.style.marginLeft = 0; hp.Add(sy); }
            }
            else if (o.renk == null) d.Add(Ikon(Ikonlar.Kisi, 18, SOLUK));
            if (o.parla) { d.AddToClassList("renk--isin"); var pz = Yazi("◆", 11, "renk-isin-isaret"); pz.style.color = ik; d.Add(pz); }
            Erisim.Etiket(d, baslik + ", " + L.T(o.ad) + (o.parla ? ", " + L.T("parlar") : "") + (o.acik ? "" : ", " + o.neden), "dugme", on, !o.acik);
        }
        void OrnekDokun(VisualElement s, Label g, List<Ornek> l, Ornek o, VisualElement d, string baslik, System.Action<string> sec, bool yerinde)
        {
            if (d.ClassListContains("renk--secili")) return;   // seçili renge dokunuş hiçbir şey kurmaz (2026-11-20, fikir 07:06 #1b)
            int kg = KombinGiyiliNo(); sec(o.id); Tik(); root.vitrin.Yenile();
            if (!yerinde || KombinGiyiliNo() != kg) { SoyunmaGovdeKur(true); return; }
            for (int i = 0; i < s.childCount && i < l.Count; i++) if (s[i].ClassListContains("renk--secili")) OrnekIc(s[i], l[i], false, baslik);
            OrnekIc(d, o, true, baslik);
            kilitBaslik.Remove(g); g.text = baslik + " · " + L.T(o.ad); Erisim.Etiket(g, g.text, "baslik");
            RenkSonrasiKirli();
        }
        // 2026-11-23 inceleme (fikir 02:06 #7): kilitli karoya dokunuş ölüydü (ses, titreşim, yazı yok; §6.2 her dokunuş tek davranış).
        // Kilit sesi + kısa yatay sallanma (hareketi azaltta yok) + grup başlığı 1,5 sn koşulu yazar; seçim değişmez. Koşul erişim
        // etiketinde zaten okunuyor. Yalnız translate ve metin: yerleşim ve ayırma yok.
        readonly Dictionary<Label, string> kilitBaslik = new Dictionary<Label, string>();
        void KilitDokun(Label g, VisualElement d, Ornek o, string baslik)
        {
            Tik(d, "kilit");
            if (!Ayar.reduce)
            {
                int[] dx = { 4, -4, 3, 0 }; for (int i = 0; i < dx.Length; i++) { int x = dx[i]; d.schedule.Execute(() => d.style.translate = new Translate(x, 0, 0)).StartingIn(i * 50); }
                d.schedule.Execute(() => d.style.translate = StyleKeyword.Null).StartingIn(dx.Length * 50);
            }
            // asıl başlık bekletilir (userData erişim bilgisinin, kullanılmaz); açık karoya dokunulursa OrnekDokun siler, geri yazılmaz
            var kopuk = new List<Label>(); foreach (var kv in kilitBaslik) if (kv.Key.panel == null) kopuk.Add(kv.Key); foreach (var k in kopuk) kilitBaslik.Remove(k);   // sayfa yeniden kurulduysa zamanlayıcısı çalışmamış başlıklar
            if (!kilitBaslik.ContainsKey(g)) kilitBaslik[g] = g.text;
            g.text = baslik + " · " + o.neden; string yazilan = g.text;
            g.schedule.Execute(() => { string a; if (g.text == yazilan && kilitBaslik.TryGetValue(g, out a)) { g.text = a; kilitBaslik.Remove(g); } }).StartingIn(1500);
        }
        // SoyunmaGovdeKur'un kurmadığı öteki sekme yine kirli kalır (Atölye ve Dolap aynı Ayar'ı okur).
        void RenkSonrasiKirli() { kirli[(int)(gez.sekme == Sekme.Atolye ? Sekme.Soyunma : Sekme.Atolye)] = true; }

        void RenkSira(VisualElement c, string ad, string k)
        {
            var g = Grup(L.T(ad) + " · " + L.T(Vitrin.RAK_AD[Ayar.RGOR[k]])); c.Add(g); var s = Satir("renkler"); c.Add(s);
            foreach (var id in Vitrin.RAK_SIRA)
            {
                string rid = id;
                var d = new VisualElement(); d.AddToClassList("renk"); d.AddToClassList("renk--genis"); d.style.backgroundColor = Kit.Hex(Vitrin.RAK_RENK[id]);
                RenkIc(d, ad, id, Ayar.RGOR[k] == id);
                var dd = d; d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() => RenkDokun(s, g, ad, k, rid, dd)));
                s.Add(d);
            }
            SonSiraDolgu(s, "renk--genis");
        }
        void RenkIc(VisualElement d, string ad, string id, bool on)
        {
            d.Clear(); d.EnableInClassList("renk--secili", on);
            if (on) d.Add(Ikon(Ikonlar.Tik, 18, id == "beyaz" || id == "limon" ? Color.black : Color.white));
            Erisim.Etiket(d, L.T(ad) + ", " + L.T(Vitrin.RAK_AD[id]), "dugme", on);
        }
        void RenkDokun(VisualElement s, Label g, string ad, string k, string id, VisualElement d)
        {
            // Seçili renge dokunuş hiçbir şey kurmaz (2026-11-20 inceleme, fikir 07:06 #1b; OrnekSira ile aynı).
            if (d.ClassListContains("renk--secili")) return;
            int kg = KombinGiyiliNo(); Ayar.RGOR[k] = id; Ayar.KaydetSonra(); Tik(); root.vitrin.Yenile();
            if (KombinGiyiliNo() != kg) { SoyunmaGovdeKur(true); return; }
            for (int i = 0; i < s.childCount && i < Vitrin.RAK_SIRA.Length; i++) if (s[i].ClassListContains("renk--secili")) RenkIc(s[i], ad, Vitrin.RAK_SIRA[i], false);
            RenkIc(d, ad, id, true);
            g.text = L.T(ad) + " · " + L.T(Vitrin.RAK_AD[id]); Erisim.Etiket(g, g.text, "baslik");
            RenkSonrasiKirli();
        }
    }
}
