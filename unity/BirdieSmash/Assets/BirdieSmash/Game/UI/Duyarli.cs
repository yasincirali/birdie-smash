// Duyarlı yerleşim (2026-10-27, yasin build 41: "menüler ve sayfalar responsive, her telefonda açıkça gözükmeli").
// Ölçüm (r42, 390×845, güvenli alansız): panel her telefonda 375 birim genişlik (ScaleWithScreenSize, genişliğe eşleme), bu
// yüzden yatayda telefonlar arası fark yok; fark DİKEYDE: kullanılabilir yükseklik iPhone SE'de 667, iPhone 13'te çentik
// (47 pt) ve ev çizgisi (34 pt) düşünce ~734, Pro Max'te ~732 birim; CI karesi (812, güvenli alan yok) gerçek telefonların
// hepsinden uzundu, sorunlar karede görünmüyordu. Sayfa başına yama yerine dört kural:
//  1) Boyut sınıfı: güvenli alan düşüldükten sonra panel yüksekliği < 700 birim → kökte .kisa (SE, 8 Plus, zoom'lu
//     ekranlar). Kısa ekranda yalnız süs ve boşluk küçülür (afiş alanı, logo, OYNA ve plaka başlığı, kutucuk, vitrin,
//     şerit yükseklikleri); dokunma alanı 44 altına, yazı 11 pt altına inmez. Panel genişliği ≥ 500 → .genis (iPad):
//     içerik 560 birimlik ortalanmış sütun, alt sayfa aynı genişlikte; sekme çubuğu tam genişlik (iPadOS kalıbı).
//  2) Ölçek eşlemesi ekran boyu değişince yeniden seçilir (eskiden yalnız kurulumda: tur Boyut()'la ya da iPad'de bölünmüş
//     ekran gelseydi eşleme eski kalırdı). Telefon (en/boy ≤ 0,6) genişliğe, iPad yüksekliğe eşlenir; sınıf kararı panel
//     boyunun formülünden (yerleşimi beklemeden) verilir, ilk kurulum doğru sınıfla yapılır.
//  3) Oyna'nın VS afişi sabit yüzde (üst %8, boy %54, ScaleAndCrop) yerine üst şerit ile plaka arasındaki gerçek boşluğa
//     yerleşir; kutu afiş dokusunun en-boyunu korur (SE'de eskiden kutu 375×360 iken doku 640×748: başlar ve raketler
//     kırpılıyor, figürlerin yarısı plakanın altında kalıyordu). Alt %26'sı tasarımdaki gibi plakanın arkasında.
//  4) Alt sayfaların birincil düğmesi kaydırmanın dışında, sayfanın dibinde sabit (iOS sayfa kalıbı): SE'de Hızlı maç,
//     maç kartı, görev ve Günün maçı düğmesi kaydırma sonuna düşüp ilk bakışta görünmüyordu.
// Ayrıca TasmaDenetimi: ekran turunun her karesinde görünür öğeleri tarar (güvenli alan, sekme çubuğu çakışması, kesik
// yazı, 11 pt altı yazı, 44 pt altı dokunma alanı, çakışan dokunma alanı, etiketsiz düğme) ve rapor.txt'ye yazar.
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace BirdieSmash.Game
{
    // Güvenli alan tek kaynak (menü ve HUD). Ekran turu çentik ve ev çizgisini taklit etmek için piksel payı yazar (xvfb'de
    // Screen.safeArea tam ekran); mağaza build'inde test hiç açılmaz.
    public static class Guvenli
    {
        public static bool test; public static float ust, alt, sol, sag;   // piksel
        // 2026-11-06 reklam şeridi (Game/Reklam.cs): maçta üstte ayrılan pay (piksel). HUD ve kamera kadrajı Alan'ı okuduğu için
        // ikisi de şeridin altına kendiliğinden yerleşir; şeridin kendisi HamAlan'ın üst kenarına çizilir.
        public static float reklamUst;
        public static Rect HamAlan
        {
            get
            {
                if (!test) return Screen.safeArea;
                float W = Screen.width, H = Screen.height; return new Rect(sol, alt, Mathf.Max(1, W - sol - sag), Mathf.Max(1, H - ust - alt));
            }
        }
        public static Rect Alan { get { var r = HamAlan; if (reklamUst > 0) r.height = Mathf.Max(1, r.height - reklamUst); return r; } }
    }

    public partial class UiKok
    {
        public const float KISA_ESIK = 700, GENIS_ESIK = 500, SUTUN_EN = 560, AFIS_ALT_PAY = .26f, AFIS_AYAK_KALDIR = .11f;
        public bool Kisa { get; private set; }
        public bool Dar { get; private set; }
        public bool Genis { get; private set; }
        int dSonW = -1, dSonH = -1; Rect dSonSafe;
        // Kısa ekranda küçülen taban boyut (yazı ve süs): normal / kısa.
        float Px(float normal, float kisa) { return Kisa ? kisa : normal; }

        // Panel boyu formülden (ScaleWithScreenSize, MatchWidthOrHeight 0 ya da 1; referans 375 × 812).
        static void PanelBoyu(out float pw, out float ph)
        {
            float W = Mathf.Max(1, Screen.width), H = Mathf.Max(1, Screen.height);
            if (W / H > .6f) { ph = 812; pw = 812 * W / H; } else { pw = TelefonEni(); ph = pw * H / W; }
        }
        // 2026-12-23 (13 boylu tur, 320×568'de 329 uyarı; yasin: "tüm boyutlardaki telefonlarda düzgün gözükmeli"): panel 375 birim
        // genişliğe ölçekleniyordu, 320 pt'lik iPhone SE (1. nesil) ekranında her şey %85'e küçülüyordu (11 pt yazı 9,4 pt, 44 pt
        // dokunma alanı 38 pt). 375 pt'den dar telefonda panel ekranın kendi nokta genişliğinde kurulur: 1 birim = 1 pt, yerleşim
        // dar sütuna akar. Nokta eni ekran pikseli / ölçek; ölçek dpi/163'ün yuvarlağı (iOS 2× = 326 dpi, 3× = 458–460). Turda
        // (Guvenli.test) ve dpi bilinmiyorsa pencere pikseli nokta sayılır.
        static float TelefonEni()
        {
            float W = Mathf.Max(1, Screen.width), olcek = Guvenli.test || Screen.dpi <= 0 ? 1 : Mathf.Max(1, Mathf.Round(Screen.dpi / 163f));
            float pt = W / olcek; return pt < 370 ? Mathf.Max(300, pt) : 375;
        }

        // 2026-12-28 (r1428, 320 pt + Büyük yazı ×1,3: "Oyunc/u", "Neighbourho/od"): Profil kartının yan yana düzeni yalnız yazı ölçeğine
        // (K ≥ 1,35) bakıyordu; dar telefonda ad sütunu ×1,3'te 34 birime düşüp sözcükleri harften bölüyordu. Yazıya kalan yer (panel eni / K)
        // 287 birimin altındaysa kart alt alta dizilir: 320'de iOS'un ilk büyük basamağından (×1,12; r1439 Danca "Nybegynde/r"), 360'ta
        // ×1,26'dan sonra. 375 ve üstünde eşik aynı (1,35): Büyük (×1,3) 288,5 ile yan yana kalır.
        const float PROFIL_YAN_EN = 287;
        bool ProfilKartDikey { get { float pw, ph; PanelBoyu(out pw, out ph); return K >= 1.35f || pw / K < PROFIL_YAN_EN; } }

        // Ekran ya da güvenli alan değiştiyse eşleme ve boyut sınıfı. Dönüş: sınıf değişti (menü yeniden kurulmalı).
        bool DuyarliGuncelle()
        {
            var sa = Guvenli.Alan; if (Screen.width == dSonW && Screen.height == dSonH && sa == dSonSafe) return false;
            dSonW = Screen.width; dSonH = Screen.height; dSonSafe = sa;
            var p = doc != null ? doc.panelSettings : null;
            if (p != null && Screen.height > 0)
            {
                float m = (float)Screen.width / Screen.height > .6f ? 1 : 0; if (p.match != m) p.match = m;
                int rx = m > .5f ? 375 : Mathf.RoundToInt(TelefonEni()); if (p.referenceResolution.x != rx) p.referenceResolution = new Vector2Int(rx, 812);   // dar telefonda 1 birim = 1 pt (TelefonEni)
            }
            float pw, ph; PanelBoyu(out pw, out ph); float s = pw / Mathf.Max(1, Screen.width);
            float kullan = ph - Mathf.Max(0, Screen.height - sa.yMax) * s - Mathf.Max(0, sa.yMin) * s;
            bool k = kullan < KISA_ESIK, g = pw >= GENIS_ESIK, d = k != Kisa || g != Genis; Kisa = k; Genis = g;
            // 2026-12-24 dar: 350 birimden dar telefon (SE 1. nesil, 320); alt çubuk tuşlarının yan payı daralır ki ad 11 pt'de sığsın.
            bool dar = pw < 350; d |= dar != Dar; Dar = dar;
            if (kok != null) { kok.EnableInClassList("kisa", k); kok.EnableInClassList("genis", g); kok.EnableInClassList("dar", dar); }
            return d;
        }

        // iPad: içerik sütunu ortada; telefonda 0.
        void SutunYaz(float pw)
        {
            // Dış pay (margin), dolgu değil: tam sayfa (.sayfa.tam) alan'ın mutlak çocuğu, dolguyu görmez (GuvenliAlan'daki not).
            if (alan == null) return; float yan = Genis ? Mathf.Max(0, (pw - guvPay.y - guvPay.z - SUTUN_EN) / 2) : 0;
            if (float.IsNaN(yan)) yan = 0; alan.style.marginLeft = yan; alan.style.marginRight = yan;
        }

        // ---- 3) afiş: üst şerit ile plaka arasındaki boşluğa, dokunun en-boyuyla ----
        VisualElement oynaSahne;
        // 2026-12-23 (yasin, iPhone ekranı: "Karşılaşma kısmı çok mu yukarıda bir de tüm boyutlardaki telefonlarda düzgün gözükmeli"):
        // sahnenin boyu USS'te sabit 290 birimdi; altında kalan yer kadar "Diğer modlar" satırı yarım görünüyor, figürler üst şeride
        // yapışıyordu. Artık ekrandan hesaplanır: sahne, iki mod kartı sekme çubuğunun hemen üstünde bitecek kadar uzar. Yer dar ise
        // (küçük telefon) en az boyunda durur, o da ana düğmeyi ilk bakıştan düşürüyorsa düğme görünecek kadar kısalır. USS değerleri
        // ilk yerleşim ve büyük yazı içindir.
        const float SAHNE_ENAZ = 210, SAHNE_ENAZ_KISA = 180, SAHNE_DIP = 140, SAHNE_ENCOK = 400, SAHNE_RAHAT = 290, SAHNE_YOK = 44;
        // Hesabın girdileri (görüş alanı, sahnenin üstü, alttaki üç satırın sahneye uzaklığı) ekran pikseline yuvarlanmış gelir ve sahnenin
        // kendi boyuna göre 1 piksel oynar. Boy her yerleşimde yeniden hesaplanınca iki değer arasında gidip geliyor, Oyna dururken her
        // karede yeniden yerleşiyordu (r714, r729: "Layout update is struggling"). Boy artık yalnız bir girdi yuvarlama payından (2 piksel)
        // fazla değişince hesaplanır: ekran, güvenli alan, dil ya da alttaki yazı.
        VisualElement sbSahne; readonly float[] sbOlcu = new float[5];
        void SahneBoyu(VisualElement sahne)
        {
            var c = sahne.parent; var sv = sahne.GetFirstAncestorOfType<ScrollView>();
            if (!Ayar.antrenman || c == null || sv == null) { sahne.style.minHeight = StyleKeyword.Null; sbSahne = null; return; }
            float V = sv.contentViewport.layout.height, y0 = sahne.layout.y, y1 = sahne.layout.yMax; if (float.IsNaN(V) || V < 100 || float.IsNaN(y1)) return;
            int si = c.IndexOf(sahne); VisualElement son = null, ana = null;
            for (int i = si + 1; i < c.childCount; i++) { var e = c[i]; if (ana == null && (e.ClassListContains("cta") || e.Q(null, "cta") != null || e.Q(null, "dugme--birincil") != null)) ana = e; if (e.ClassListContains("k3-mod-satir")) { son = e; break; } }
            if (son == null || float.IsNaN(son.layout.yMax)) return;
            int di = c.IndexOf(son) + 1; bool diger = di < c.childCount && !float.IsNaN(c[di].layout.yMax); if (ana != null && float.IsNaN(ana.layout.yMax)) return;
            float aSon = son.layout.yMax - y1, aDi = diger ? c[di].layout.yMax - y1 : -1, aAna = ana != null ? ana.layout.yMax - y1 : -1, tam = doc.rootVisualElement.layout.width, pay = 2.05f * (tam > 1 && Screen.width > 0 ? tam / Screen.width : 1);
            if (sbSahne == sahne && Mathf.Abs(sbOlcu[0] - V) <= pay && Mathf.Abs(sbOlcu[1] - y0) <= pay && Mathf.Abs(sbOlcu[2] - aSon) <= pay && Mathf.Abs(sbOlcu[3] - aDi) <= pay && Mathf.Abs(sbOlcu[4] - aAna) <= pay) return;
            sbSahne = sahne; sbOlcu[0] = V; sbOlcu[1] = y0; sbOlcu[2] = aSon; sbOlcu[3] = aDi; sbOlcu[4] = aAna;
            float enaz = Kisa ? SAHNE_ENAZ_KISA : SAHNE_ENAZ, boy = V - y0 - aSon;   // sahnenin altındakilerin boyu sahneye bağlı değil: tek adımda oturur
            if (diger) { float b2 = V - y0 - aDi - 8; if (b2 >= SAHNE_RAHAT) boy = b2; }   // yer bolsa (iPad) sonraki satır da bütün görünür
            if (boy < enaz) { boy = enaz; if (ana != null) boy = Mathf.Min(boy, V - y0 - aAna - 8); }
            // Çok büyük yazıda sahneye yer kalmıyorsa hiç çizilmez: yazının arkasında kesik ve soluk figür durmaz (AfisYerlestir).
            boy = K >= 1.35f && boy < SAHNE_DIP ? SAHNE_YOK : Mathf.Round(Mathf.Clamp(boy, SAHNE_DIP, SAHNE_ENCOK)); if (sahne.style.minHeight.keyword != StyleKeyword.Undefined || Mathf.Abs(sahne.style.minHeight.value.value - boy) > .5f) sahne.style.minHeight = boy;
        }
        // Ekran turu: sahnenin boyu, ana düğme ve mod kartlarının altı ile sekme çubuğu arasındaki boşluk (birim; eksi = ilk bakışta görünmüyor).
        public string SahneTani
        {
            get
            {
                var s = oynaSahne; var sv = s != null ? s.GetFirstAncestorOfType<ScrollView>() : null; if (sv == null || s.parent == null) return "sahne yok"; float V = sv.contentViewport.worldBound.yMax, mod = float.NaN; VisualElement dug = s.parent.Q(null, "cta") ?? s.parent.Q(null, "dugme--birincil");
                var m = s.parent.Q(null, "k3-mod-satir"); if (m != null) mod = V - m.worldBound.yMax; float ds = dug != null ? V - dug.worldBound.yMax : float.NaN;
                return "sahne " + s.layout.height.ToString("F0") + " · düğme payı " + ds.ToString("F0") + " · mod kartı payı " + mod.ToString("F0") + (ds < 0 ? " DÜĞME GÖRÜNMÜYOR" : "");
            }
        }
        // 2026-12-23 (yasin, iPhone 16 Pro, derleme 298: tüy top ve raketler başlığın altında kesik, platformla kart arası boş). Neden: soğuk
        // açılışta ilk yerleşim güvenli alan payları yazılmadan yapılıyor, sahne o ölçüyle yerleşiyordu; paylar bir kare sonra gelince her şey
        // aşağı kayıyor ama sahnenin kendi yerel dikdörtgeni değişmediği için olay gelmiyor, sahne 58 birim yukarıda kalıyordu. Reklam şeridi
        // açılınca da aynısı oluyordu. Artık:
        //  - Ölçüler yerleşimden toplanır (YerlesimY): kaydırma, geçiş ve giriş kaymaları hesaba karışmaz.
        //  - Görüş alanı değişince yeniden yerleşir; ayrıca her karede girdilere bakılır (AfisIzle: birkaç toplama, ayırma yok).
        //  - Sahne sabit katmanda durur ama sayfayla birlikte kayar (AfisKay): esneyince kartla arası açılmaz, kart figürün üstüne binmez.
        static float YerlesimY(VisualElement v) { float y = 0; for (; v != null; v = v.hierarchy.parent) { float ly = v.layout.y; if (!float.IsNaN(ly)) y += ly; } return y; }
        float ayUst = float.NaN, ayAlt, ayV, ayEn, ayKay; VisualElement aySahne; bool afisYok;
        // Başlığın alt kenarı ve sahnenin oturduğu çizgi (kartın üst kenarı); zeminin üstünden, kaydırma yokken.
        bool AfisSinir(VisualElement sahne, out float ustAlt, out float alt)
        {
            float z = YerlesimY(zemin); ustAlt = ust.resolvedStyle.display == DisplayStyle.None ? 0 : YerlesimY(ust) + ust.layout.height - z; alt = YerlesimY(sahne) + sahne.layout.height - z;
            // Plaka sahnenin altına biner (USS .plaka--sahne eksi üst boşluk): sınır onun gerçek üst kenarı.
            var c = sahne.parent; int i = c != null ? c.IndexOf(sahne) + 1 : 0; if (i > 0 && i < c.childCount && c[i].layout.height > 1) alt = Mathf.Min(alt, YerlesimY(c[i]) - z);
            return !float.IsNaN(ustAlt) && !float.IsNaN(alt);
        }
        void AfisIzle()
        {
            AfisKay();   // yeni oyuncuda afiş yok ama tribün yine sayfayla kayar
            var s = oynaSahne; if (s == null || s.panel == null || afisImg == null || zemin == null || root.afis == null || !root.afis.Acik) return;
            float a, b; if (!AfisSinir(s, out a, out b)) return; var sv = s.GetFirstAncestorOfType<ScrollView>(); float V = sv != null ? sv.contentViewport.layout.height : 0, en = zemin.layout.width;
            if (s != aySahne || !(Mathf.Abs(a - ayUst) < .6f) || Mathf.Abs(b - ayAlt) >= .6f || Mathf.Abs(V - ayV) >= .6f || Mathf.Abs(en - ayEn) >= .6f) AfisYerlestir();
            AfisKay(); if (afisImg.image != root.afis.rt) afisImg.image = root.afis.rt;   // doku boyu sonradan yenilenmiş olabilir (Afis.Cozunurluk)
        }
        // 2026-12-25 (yasin): yalnız figürler ve ışık kayıyordu, tribün ve kar yerinde kalıyordu; aşağı çekince araya dikiş ve boş alan giriyordu.
        // Tribün, kar, ışık ve figürler aynı kaymayı alır; yalnız dönüşüm yazılır (yerleşim ve çizim yok).
        void AfisKay()
        {
            var sv = oynaSahne != null ? oynaSahne.GetFirstAncestorOfType<ScrollView>() : null; if (sv == null || sv.panel == null || afisImg == null) return;
            float y = sv.contentContainer.transform.position.y; var vt = sv.contentViewport.style.translate; if (vt.keyword == StyleKeyword.Undefined) y += vt.value.y.value;
            if (Mathf.Abs(y - ayKay) < .001f) return; ayKay = y; var tr = new Translate(0, y, 0); afisImg.style.translate = tr; if (afisZemin != null) { afisZemin.style.translate = tr; UfoGoster(y); } if (salonGorsel != null) salonGorsel.style.translate = tr;
            if (kar != null && kar.style.display.value == DisplayStyle.Flex) KarKay();
        }
        // Sayfa sahne görünmeyecek kadar kaydıysa figürler durur (çizim ve poz yükü yok).
        bool AfisDisarida { get { return afisYok || afisImg != null && !float.IsNaN(ayUst) && ayAlt + ayKay < ayUst; } }
        void AfisYerlestir()
        {
            if (SalonAcik) return;   // kamera ve doku o sırada Çevrimiçi'nin: altta sönen Oyna onu kendi kadrajına çekmesin (dönüşte AfisIzle yerleştirir)
            var sahne = oynaSahne; if (afisImg == null || sahne == null || sahne.panel == null || zemin == null) return; SahneBoyu(sahne);
            float en = zemin.layout.width, ustAlt, plaka; if (float.IsNaN(en) || en <= 1 || !AfisSinir(sahne, out ustAlt, out plaka)) return;
            var sv = sahne.GetFirstAncestorOfType<ScrollView>(); aySahne = sahne; ayUst = ustAlt; ayAlt = plaka; ayV = sv != null ? sv.contentViewport.layout.height : 0; ayEn = en; AfisKay();
            plaka -= .04f * (plaka - ustAlt); float A = plaka - ustAlt;   // platformun ön yayı kartın üst kenarında biter (r587: halka "Sıradaki maç" satırının üstündeydi)
            afisYok = A < 60; var gor = afisYok ? Visibility.Hidden : Visibility.Visible; afisImg.style.visibility = gor; if (afisZemin != null) afisZemin.style.visibility = gor; if (afisYok) return;
            float asp = 640f / 748f;   // ölçek kutusu: figür boyu bu kutunun yüksekliğinden
            // 2026-12-23: üst şeridin altında nefes payı; figürler ve tüy top şeride yapışmaz.
            float nefes = Mathf.Clamp(.08f * A, 8, 24), h = (A - nefes) / (1 - AFIS_ALT_PAY); if (h * asp > en) h = en / asp;
            // Ayak çizgisi plakanın hemen üstünde (AFIS_AYAK_KALDIR, 2026-12-01). Kutu tam genişlik ve ekranın tepesine kadar; ölçek aynı
            // (Afis.UstPay frustumu yukarı açar), yalnız eskiden kesilen pay görünür (2026-11-29). Üst şerit figürün önünde kalır.
            float ek = Mathf.Max(0, plaka - (1 - AFIS_ALT_PAY + AFIS_AYAK_KALDIR) * h), H = h + ek, ust_ = plaka - (1 - AFIS_ALT_PAY + AFIS_AYAK_KALDIR) * h - ek;
            afisImg.style.left = 0f; afisImg.style.right = StyleKeyword.Auto; afisImg.style.top = ust_; afisImg.style.width = en; afisImg.style.height = H;
            if (root.afis != null)
            {   // RT kutunun ekran pikseli boyunda (panel birimi × ekran/panel oranı)
                float pp = doc.rootVisualElement.layout.width > 1 ? Screen.width / doc.rootVisualElement.layout.width : 1;
                root.afis.UstPay(ek / h); root.afis.UstSinir = 1 - Mathf.Clamp01((ustAlt + 6 - ust_) / H); root.afis.Cozunurluk(H * pp, en / H); if (afisImg.image != root.afis.rt) afisImg.image = root.afis.rt;
            }
            // Zemin kutuyla aynı dikdörtgeni paylaşır; ölçüler ölçek kutusundan (h).
            if (afisZemin != null)
            {
                afisZemin.style.left = 0f; afisZemin.style.top = ust_; afisZemin.style.width = en; afisZemin.style.height = H;
                if (Mathf.Abs(rzUst - ek) > .5f || Mathf.Abs(rzOlcek - h) > .5f || Mathf.Abs(rzTepe - (ustAlt - ust_)) > .5f) { rzUst = ek; rzOlcek = h; rzTepe = ustAlt - ust_; afisZemin.MarkDirtyRepaint(); }
                UfoYerlestir(en, h);
            }
        }

        // ---- 4) alt sayfanın birincil eylemi: kaydırmanın dışında, dipte sabit ----
        void AltEylem(VisualElement d) { if (altSayfa == null || d == null) return; d.AddToClassList("alt-eylem"); altSayfa.Add(d); }

        // ---- ekran turu denetimi ----
        // Görünür öğeleri tarar; panel birimi → pt: turda pencere pt cinsinden açılır (1 piksel = 1 pt), birim = W / panel eni.
        public string TasmaDenetimi(string ad, out int sorun)
        {
            sorun = 0; if (kok == null || doc == null || doc.rootVisualElement == null) return "taşma " + ad + " · menü yok";
            var r0 = doc.rootVisualElement; float pw = r0.layout.width, ph = r0.layout.height;
            if (float.IsNaN(pw) || pw <= 0) return "taşma " + ad + " · yerleşim yok";
            float pt = Screen.width / pw, s = pw / Screen.width; var sa = Guvenli.Alan;
            var guv = new Rect(sa.xMin * s, (Screen.height - sa.yMax) * s, sa.width * s, sa.height * s);
            // 2026-12-23 (#371): sekme çubuğunun tuşları alt güvenli alana bilerek iner; ev çizgisinin üstünde CubukAltIc kadar pay kalır.
            // Çubuktaki öğeler için alt sınır ekranın dibinden CubukAltIc yukarısı.
            float gAlt = Mathf.Max(0, sa.yMin) * s; var guvCubuk = new Rect(guv.x, guv.y, guv.width, guv.height + Mathf.Max(0, gAlt - CubukAltIc(gAlt)));
            bool altAcik = altKatman.resolvedStyle.display != DisplayStyle.None;
            Rect sekme = sekmeCubugu.resolvedStyle.display == DisplayStyle.None ? new Rect(0, 0, 0, 0) : sekmeCubugu.worldBound;
            var sb = new StringBuilder(); var oge = new List<VisualElement>(); var svl = new List<ScrollView>();
            Topla_(altAcik ? altKatman : kok, oge, svl, altAcik);
            if (altAcik) Topla_(sekmeCubugu, oge, svl, true);   // sayfa sekme çubuğunu da örter: çubuk yine denetlenir (çakışma hariç)
            var dokun = new List<KeyValuePair<VisualElement, Rect>>(); int n = 0;
            var yazilar = new List<KeyValuePair<VisualElement, Rect>>();   // 2026-11-07 yazı üst üste (yasin: "yazılar üst üste biniyor, bu hiç olmamalı")
            foreach (var sv in svl)
            {
                var v = sv.contentViewport.worldBound;
                // 2026-12-23 (r874, Dolap > Yüz "koz-set-kaydir"): başka bir kaydırma alanının içindeki şerit o alanla kırpılır; çekmecenin
                // aşağısında, henüz kaydırılmamış şerit ekran dışında sayılmaz.
                { bool ic; var kp = Kirp(sv, out ic); if (ic) { v = Kes(v, kp); if (v.width < 1 || v.height < 1) continue; } }
                if (Disinda(v, guv)) Sorun(sb, ref sorun, "kaydırma alanı güvenli alan dışında", Ad(sv), v);
                if (!altAcik && !Altinda(sv, sekmeCubugu) && Kesisim(v, sekme)) Sorun(sb, ref sorun, "kaydırma alanı sekme çubuğunun altında", Ad(sv), v);
            }
            foreach (var v in oge)
            {
                n++; var r = v.worldBound; bool kaydir; var kirp = Kirp(v, out kaydir); var gor = kaydir ? Kes(r, kirp) : r;
                bool cubukta = Altinda(v, sekmeCubugu);
                if (!kaydir && Disinda(r, cubukta ? guvCubuk : guv)) Sorun(sb, ref sorun, "güvenli alan / ekran dışında", Ad(v), r);
                if (kaydir && !YatayKayar(v) && (r.xMin < kirp.xMin - 1 || r.xMax > kirp.xMax + 1)) Sorun(sb, ref sorun, "yatay taşma (kaydırılamaz)", Ad(v), r);
                if (!cubukta && !altAcik && gor.height > 1 && Kesisim(gor, sekme)) Sorun(sb, ref sorun, "sekme çubuğuyla çakışıyor", Ad(v), r);
                var l = v as Label;
                if (l != null)
                {
                    float fs = l.resolvedStyle.fontSize * pt; if (fs < 10.99f) Sorun(sb, ref sorun, "küçük yazı " + fs.ToString("F1") + " pt", Ad(v), r);
                    float cw = l.contentRect.width, chh = l.contentRect.height;
                    if (cw > 1 && !float.IsNaN(cw))
                    {
                        if (l.resolvedStyle.whiteSpace == WhiteSpace.NoWrap)
                        { var m = l.MeasureTextSize(l.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined); if (m.x > cw + 2) Sorun(sb, ref sorun, "yazı sığmıyor " + m.x.ToString("F0") + ">" + cw.ToString("F0"), Ad(v), r); }
                        else { var m = l.MeasureTextSize(l.text, cw, VisualElement.MeasureMode.AtMost, 0, VisualElement.MeasureMode.Undefined); if (m.y > chh + 2) Sorun(sb, ref sorun, "yazı kesik " + m.y.ToString("F0") + ">" + chh.ToString("F0"), Ad(v), r); }
                        // 2026-10-31 (yasin IMG_1517, Profil unvanları "Mahal/le/oyunc/usu"): en uzun sözcük kaba sığmıyorsa sarma onu
                        // harf harf böler; yükseklik sığdığı için "kesik" yakalamıyordu.
                        // 2026-12-24: Japonca, Çince (ve Korece hecesiz yazım) boşluksuz yazılır; satır karakter arasında kırılır, bu
                        // bölünme değildir (r1048 ja/zh 320'de cümleler "sözcük bölünüyor" diye sayılıyordu). Harf harf dizilme yine sayılır.
                        bool cjk = CjkMi(l.text);
                        if (l.resolvedStyle.whiteSpace != WhiteSpace.NoWrap && !cjk)
                        {
                            string uzun = ""; foreach (var sz in SozcukParca(l.text)) if (sz.Length > uzun.Length) uzun = sz;   // 2026-12-23: Tayca U+200B ve tire de sözcük sınırı (SozcukSigdir ile aynı)
                            // 2026-12-23 (r777, iPad Dolap deneme şeridi): kap bir iki harf enine inince yazı harf harf alt alta dizilir; ayrı
                            // adla raporlanır ki özette gözden kaçmasın (bir sözcük bölünmesinden çok daha ağır).
                            if (uzun.Length > 2) { var mh = l.MeasureTextSize("M", 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined); if (cw < mh.x * 1.6f) { Sorun(sb, ref sorun, "harf harf dizilmiş (en " + cw.ToString("F0") + ")", Ad(v), r); uzun = ""; } }
                            if (uzun.Length > 1) { var mw = l.MeasureTextSize(uzun, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined); if (mw.x > cw + 2) Sorun(sb, ref sorun, "sözcük bölünüyor \"" + uzun + "\" " + mw.x.ToString("F0") + ">" + cw.ToString("F0"), Ad(v), r); }
                        }
                    }
                    var e = v.hierarchy.parent; if (e != null && (r.xMax > e.worldBound.xMax + 6 || r.xMin < e.worldBound.xMin - 6)) Sorun(sb, ref sorun, "yazı kabından taşıyor", Ad(v), r);
                    // Yazı üst üste (2026-11-07, yasin: "bazı yerlerde yazılar üst üste biniyor, bu hiç olmamalı"): öğe kutuları
                    // dolgu yüzünden değebilir, o yüzden yazının kendi mürekkep kutusu (ölçülen boy, hizalamaya göre) karşılaştırılır.
                    // Biri ötekinin atası değilse ve kesişim iki yönde de 2 birimden büyükse sorun. Kaydırma kırpması da uygulanır.
                    var yk = YaziKutusu(l); if (kaydir) yk = Kes(yk, kirp);
                    if (yk.width > 2 && yk.height > 2)
                    {
                        foreach (var o in yazilar)
                        { var k = Kes(yk, o.Value); if (k.width > 2 && k.height > 2 && !Altinda(v, o.Key) && !Altinda(o.Key, v)) Sorun(sb, ref sorun, "yazı üst üste: " + Ad(o.Key), Ad(v), yk); }
                        yazilar.Add(new KeyValuePair<VisualElement, Rect>(v, yk));
                    }
                    continue;
                }
                var b = v.userData as ErisimBilgi;
                if (b == null) { Sorun(sb, ref sorun, "etiketsiz düğme (VoiceOver)", Ad(v), r); continue; }
                if (b.rol != "dugme" && b.rol != "sekme") continue;
                if (!b.pasif && (r.width * pt < 43.5f || r.height * pt < 43.5f)) Sorun(sb, ref sorun, "dokunma alanı " + (r.width * pt).ToString("F0") + "×" + (r.height * pt).ToString("F0") + " pt", Ad(v), r);
                if (gor.width > 2 && gor.height > 2)
                {
                    foreach (var o in dokun)
                        if (!Altinda(v, o.Key) && !Altinda(o.Key, v) && Kes(gor, o.Value).width > 2 && Kes(gor, o.Value).height > 2) Sorun(sb, ref sorun, "dokunma alanı çakışıyor: " + Ad(o.Key), Ad(v), r);
                    dokun.Add(new KeyValuePair<VisualElement, Rect>(v, gor));
                }
            }
            var bas = "taşma " + ad + " · ekran " + Screen.width + "x" + Screen.height + " · panel " + pw.ToString("F0") + "x" + ph.ToString("F0") + " · 1 birim " + pt.ToString("F2") + " pt · güvenli üst "
                + ((Screen.height - sa.yMax) * s).ToString("F0") + " alt " + (sa.yMin * s).ToString("F0") + (Kisa ? " · kısa" : "") + (Genis ? " · geniş" : "") + " · yazı ×" + K.ToString("F2") + " · " + n + " öğe · " + sorun + " sorun";
            return bas + sb.ToString();
        }
        static int sorunSinir = 40;
        static void Sorun(StringBuilder sb, ref int n, string tur, string ad, Rect r)
        {
            n++; if (n > sorunSinir) return;
            sb.Append("\n   ! " + tur + " · " + ad + " · [" + r.x.ToString("F0") + "," + r.y.ToString("F0") + " " + r.width.ToString("F0") + "x" + r.height.ToString("F0") + "]");
        }
        // Görünür yazılar ve dokunulabilir öğeler (zemin süsü ve perde kalkanı hariç).
        void Topla_(VisualElement v, List<VisualElement> oge, List<ScrollView> svl, bool altAcik)
        {
            if (v == null) return; var rs = v.resolvedStyle;
            if (rs.display == DisplayStyle.None || rs.visibility == Visibility.Hidden || rs.opacity <= .01f || v is Katman && ((Katman)v).Kapali) return;
            if (v == zemin || v == kalkan || (!altAcik && v == altKatman)) return;
            var sv = v as ScrollView; if (sv != null) svl.Add(sv);
            var l = v as Label; var b = v.userData as ErisimBilgi;
            if (l != null) { if (!string.IsNullOrEmpty(l.text) && !(v.parent is TextField) && !Altinda(v, "unity-base-field")) oge.Add(v); }
            else if (b != null ? (b.rol == "dugme" || b.rol == "sekme") : v.ClassListContains("dugme")) oge.Add(v);
            for (int i = 0; i < v.hierarchy.childCount; i++) Topla_(v.hierarchy[i], oge, svl, altAcik);
        }
        // En yakın kaydırma görünümü yatay kayıyorsa (Dolap kategori şeridi) taşma tasarımdır, sorun değil (2026-11-07: r127'de
        // her telefonda 8 yanlış "yatay taşma" satırı gerçek sorunları gölgeliyordu).
        static bool YatayKayar(VisualElement v)
        {
            for (var p = v.hierarchy.parent; p != null; p = p.hierarchy.parent) { var sv = p as ScrollView; if (sv != null) return sv.mode != ScrollViewMode.Vertical; }
            return false;
        }
        static bool Altinda(VisualElement v, VisualElement ata) { for (var p = v; p != null; p = p.hierarchy.parent) if (p == ata) return true; return false; }
        static bool Altinda(VisualElement v, string cls) { for (var p = v.hierarchy.parent; p != null; p = p.hierarchy.parent) if (p.ClassListContains(cls)) return true; return false; }
        // En yakın kaydırma görünümlerinin kesişimi (öğe kaydırılabilir alanda mı).
        static Rect Kirp(VisualElement v, out bool kaydir)
        {
            kaydir = false; var k = new Rect(-1e5f, -1e5f, 2e5f, 2e5f);
            for (var p = v.hierarchy.parent; p != null; p = p.hierarchy.parent) { var sv = p as ScrollView; if (sv != null) { kaydir = true; k = Kes(k, sv.contentViewport.worldBound); } }
            return k;
        }
        // Yazının ekranda kapladığı kutu: içerik alanı içinde ölçülen boy, unityTextAlign'a göre yerleştirilmiş.
        static Rect YaziKutusu(Label l)
        {
            var w = l.worldBound; var rs = l.resolvedStyle;
            float x0 = w.xMin + rs.paddingLeft + rs.borderLeftWidth, y0 = w.yMin + rs.paddingTop + rs.borderTopWidth;
            float cw = Mathf.Max(0, w.width - rs.paddingLeft - rs.paddingRight - rs.borderLeftWidth - rs.borderRightWidth);
            float ch = Mathf.Max(0, w.height - rs.paddingTop - rs.paddingBottom - rs.borderTopWidth - rs.borderBottomWidth);
            var m = rs.whiteSpace == WhiteSpace.NoWrap ? l.MeasureTextSize(l.text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined)
                                                       : l.MeasureTextSize(l.text, cw, VisualElement.MeasureMode.AtMost, 0, VisualElement.MeasureMode.Undefined);
            float tw = Mathf.Min(m.x, Mathf.Max(cw, m.x)), th = m.y; var a = rs.unityTextAlign; int ax = (int)a % 3, ay = (int)a / 3;   // TextAnchor: UpperLeft=0 … LowerRight=8
            float x = ax == 0 ? x0 : ax == 1 ? x0 + (cw - tw) / 2 : x0 + cw - tw, y = ay == 0 ? y0 : ay == 1 ? y0 + (ch - th) / 2 : y0 + ch - th;
            return new Rect(x, y, tw, th);
        }
        static Rect Kes(Rect a, Rect b) { float x0 = Mathf.Max(a.xMin, b.xMin), y0 = Mathf.Max(a.yMin, b.yMin), x1 = Mathf.Min(a.xMax, b.xMax), y1 = Mathf.Min(a.yMax, b.yMax); return x1 > x0 && y1 > y0 ? Rect.MinMaxRect(x0, y0, x1, y1) : new Rect(x0, y0, 0, 0); }
        static bool Kesisim(Rect a, Rect b) { var k = Kes(a, b); return k.width > 1 && k.height > 1; }
        static bool Disinda(Rect r, Rect g) { return r.xMin < g.xMin - 1 || r.yMin < g.yMin - 1 || r.xMax > g.xMax + 1 || r.yMax > g.yMax + 1; }
        static string Ad(VisualElement v)
        {
            var b = v.userData as ErisimBilgi; if (b != null && !string.IsNullOrEmpty(b.etiket)) return Kisalt(b.etiket);
            var l = v as Label; if (l != null) return "\"" + Kisalt(l.text) + "\"";
            var sb = new StringBuilder(v.GetType().Name); foreach (var c in v.GetClasses()) sb.Append("." + c); return sb.ToString();
        }
        static string Kisalt(string t) { t = t.Replace("\n", " "); return t.Length > 40 ? t.Substring(0, 40) + "…" : t; }
        // Metin Japonca kana/kanji ya da Çince karakter taşıyor mu (U+3040–30FF kana, U+3400–9FFF ve U+F900–FAFF CJK ideogram).
        static bool CjkMi(string t)
        {
            if (string.IsNullOrEmpty(t)) return false;
            foreach (char c in t) if ((c >= '\u3040' && c <= '\u30FF') || (c >= '\u3400' && c <= '\u9FFF') || (c >= '\uF900' && c <= '\uFAFF')) return true;
            return false;
        }
    }
}
