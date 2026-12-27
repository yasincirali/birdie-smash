// Ayarlar (⚙), Nasıl oynanır, Lisanslar (2026-10-26). İçerik bugünkü IMGUI AyarGovde ile aynı, gruplu liste olarak:
//   Oyun: maç uzunluğu (kariyere de uygulanır; zorluk 2026-11-07'de çıktı, Hızlı maç + kariyer kartında; saha yalnız serbest maçta anlamlı olduğu için Hızlı maç'a taşındı).
//   Görünüm: oyuncu görünümü (Ayar.model: Oyuncak 3B, Gerçekçi, Sade; root.ModelDegisti), kamera (Ayar.kamera, GameRoot.KAMERA_SIRA/KAMERA_AD,
//   root.KameraDegisti), yazı boyutu, hareketi azalt (sistem açıksa her zaman açık, kapalıysa buradan zorlanır).
//   Ses. Dil. Game Center · Başarımlar (girişliyse). Yardım: Nasıl oynanır ›, Lisanslar ›. (2026-11-06: "Antrenmanı yeniden oyna" satırı kalktı; aynı eylem
//   Antrenman sekmesinde "Temel ders" kartı ve Nasıl oynanır'da "Temel dersi oyna" düğmesi, tek ad.)
// Anahtarlar aynı (tuytop_*), işleyiciler aynı. Gizli kare hızı göstergesi: başlığa 3 sn içinde 5 dokunuş (HTML ile aynı).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        int ayarDokun; float ayarDokunT; string lisans;
        // 0 = Sistem, sonra L.DILLER sırası (2026-12-13 çok dil). Ad tablosu erişim etiketi içindir; diller kendi adıyla yazılır.
        static readonly string[] DIL_AD = DilAdlari();
        static string[] DilAdlari() { var a = new string[L.DILLER.Length + 1]; a[0] = "Sistem"; for (int i = 0; i < L.DIL_AD.Length; i++) a[i + 1] = L.DIL_AD[i]; return a; }

        // Tek seçimli çip grubunda seçimi yerinde değiştirir: çerçeve sınıfı, ✓, erişim "seçili" ve altındaki tek soluk cümle.
        // Sayfa kurulmaz (2026-11-19, takılma kuralı): dokunuşta ayırma bir ✓ ikonu ve bir string.
        void SecimYerinde(VisualElement satir, int secili, Label acik, string[] acikTablo, string[] adTablo)
        {
            // 2026-11-30: kapsül satırında ilk çocuk thumb (AnaEkran.KapsulThumb); dizin yalnız çipleri sayar.
            for (int i = 0, j = 0; i < satir.childCount; i++)
            {
                var d = satir[i]; if (d.ClassListContains("segment-thumb")) continue; bool s = j == secili; d.EnableInClassList("cip--secili", s);
                var ic = d.Q(null, "cip-ic"); var tk = d.Q(null, "cip-tik");
                if (s && tk == null && ic != null) { tk = Ikon(Ikonlar.Tik, 16, KOYU); tk.AddToClassList("cip-tik"); ic.Insert(0, tk); }
                else if (!s && tk != null) tk.RemoveFromHierarchy();
                // Açıklaması olmayan grup (Dil) yalnız adı okutur.
                if (j < adTablo.Length && acikTablo == null) Erisim.Etiket(d, L.T(adTablo[j]), "dugme", s);
                else if (j < adTablo.Length && j < acikTablo.Length) Erisim.Etiket(d, L.T(adTablo[j]) + ". " + L.T(acikTablo[j]), "dugme", s);
                j++;
            }
            if (acik != null && acikTablo != null && secili >= 0 && secili < acikTablo.Length) { acik.text = L.T(acikTablo[secili]); acik.style.display = DisplayStyle.Flex; }
        }

        void AyarlarKur(VisualElement p)
        {
            var t = SayfaBasi(p, "Ayarlar");
            t.RegisterCallback<PointerDownEvent>(e =>
            {
                if (ayarDokun == 0 || Time.unscaledTime - ayarDokunT > 3) { ayarDokun = 0; ayarDokunT = Time.unscaledTime; }
                if (++ayarDokun >= 5) { ayarDokun = 0; if (root.HudKatman != null) root.HudKatman.FpsAc(!Ayar.fps); }
            });
            var sv = Kaydirma(p); sv.AddToClassList("govde-kaydir"); var c = sv.contentContainer; c.AddToClassList("sekme-icerik");
            // 2026-11-07 tek tip bölüm başlığı (yasin "yap", arayüz cilası): Ayarlar'daki 17 pt "bolum" başlıkları diğer ekranlardaki
            // Grup başlığıyla aynı (tek stil, VoiceOver'da başlık rolü). Hiyerarşi boşlukla okunur.
            // 2026-11-08 (inceleme turu): "Oyun" grubu kalktı. Tek içeriği maç uzunluğuydu; artık Hızlı maç sayfasında ve kariyer
            // maç ayrıntısında, oynamadan hemen önce (zorlukla aynı karar, 2026-11-07). Ayar ve anahtar aynı.
            // 2026-11-07 (inceleme 16:05 #5): içeriksiz "Görünüm" başlığı kalktı; hemen altındaki "Oyuncu görünümü" ile iki başlık
            // art arda duruyordu (VoiceOver'da iki boş başlık).
            // 2026-11-10 (fikir 7 Kas 18:05 #4, yasin "üçünü de al"): "Oyuncu görünümü" model çipleri Dolap'a taşındı (UiKok.ModelCipleri,
            // Dolap › Beden ve tek bedenli modellerde bilgi kartı). Kimlik kararı giydirmenin ilk adımı; Ayarlar'la Dolap arasında mekik bitti.
            // Kayıt anahtarı ve değerleri aynı (tuytop_model): kimsenin seçimi değişmez.
            // Oyuncu hareketi (2026-11-14, yasin: "manuel hareket ayrı bir özellik olarak beklesin"): zorluk yalnız rakibi seçer,
            // koşu burada. Üç eşit çip + seçilinin tek soluk cümlesi (kamera/kaydırma kalıbı). Maç sırasında değişmez.
            // Hareket, kaydırma ve kamera (2026-11-19 inceleme, fikir 02:05 Ayarlar #3): hiçbir sekmede görünmezler (salon kamerayı
            // kendisi izler), dokunuşta menü kurulmaz; seçim ve soluk cümle yerinde değişir (SecimYerinde). Degisti() yalnız yazı boyutunda.
            c.Add(GrupK3(L.T("Oyuncu hareketi"))); var hr = Satir(); hr.AddToClassList("sigdir-grup"); c.Add(hr);   // 2026-12-02 inceleme (fikir 02:05 #2): "secim" yoktu, ×2'de 1+2 kırılıyordu; Kaydırma/Kamera/Zorluk gibi alt alta
            Label hrA = null;
            for (int i = 0; i < Ayar.HAREKET_AD.Length; i++)
            {
                int id = i; var hc = Cip(L.T(Ayar.HAREKET_AD[i]), Ayar.hareket == id, () => { Ayar.hareket = id; Ayar.KaydetSonra(); SecimYerinde(hr, id, hrA, HAREKET_ACIK, Ayar.HAREKET_AD); });
                Erisim.Etiket(hc, L.T(Ayar.HAREKET_AD[i]) + ". " + L.T(HAREKET_ACIK[i]), "dugme", Ayar.hareket == id); hr.Add(hc);
            }
            hrA = Yazi(L.T(HAREKET_ACIK[Mathf.Clamp(Ayar.hareket, 0, 2)]), 12, "soluk"); c.Add(hrA);
            // 2026-11-10 inceleme (fikir 02:05 #2): "Hareket" (tek çip) ve "Ses" (üç çip) tek "Ses ve his" grubunda, dört anahtar
            // satırı; ad sabit, durum anahtarda. Tek seçimli gruplar (görünüm, kamera, yazı boyutu, dil) çip kalır. Davranış ve
            // tuytop_* anahtarları aynı: Müzik ayrı (2026-10-30, ses kapalıyken müzik de susar, seçim korunur); Titreşim
            // Hareketi azalt'tan bağımsız, açılınca örnek tık (2026-11-07; Duraklat'a eklenmez); sistem hareketi azalttıysa satır
            // pasif, altında "Sistem ayarından".
            // Kaydırma (2026-11-12 inceleme, fikir 07:05 #5): vuruş eşiği üç kademe; seçili kademenin tek soluk cümlesi (kamera kalıbı).
            c.Add(GrupK3(L.T("Kaydırma"))); var kd = Satir(); kd.AddToClassList("cip-sarar"); c.Add(kd);
            // 2026-11-19 inceleme (fikir 02:05 Ayarlar #5): Normal'in cümlesi "Varsayılan eşik" idi; geliştirici sözcüğü, en çok seçilen
            // kademe oyuncuya bir şey söylemiyordu. Öbür ikisi gibi elden konuşur.
            string[] Ka = { "Kısa", "Normal", "Uzun" }, KaAcik = { "Kısa ve yavaş kaydırma da vuruş sayılır", "Orta hızda bir kaydırma vuruş sayılır", "Yalnız uzun, hızlı kaydırma vuruş sayılır" };
            Label kdA = null;
            for (int i = 0; i < 3; i++) { int id = i; var kc0 = Cip(L.T(Ka[i]), Ayar.kaydirma == id, () => { Ayar.kaydirma = id; Ayar.KaydetSonra(); SecimYerinde(kd, id, kdA, KaAcik, Ka); }); Erisim.Etiket(kc0, L.T(Ka[i]) + ". " + L.T(KaAcik[i]), "dugme", Ayar.kaydirma == id); kd.Add(kc0); }
            kdA = Yazi(L.T(KaAcik[Mathf.Clamp(Ayar.kaydirma, 0, 2)]), 12, "soluk"); c.Add(kdA);
            // Kişiye göre vuruş hızı (2026-12-13, Core/HizOlcek): Temel derste ölçülen çarpanın durumu, yeniden ölç (Temel ders açılır)
            // ve sıfırla (çarpan 1, eski eşikler). Sıfırla yerinde: menü kurulmaz, cümle değişir ve düğme gizlenir.
            // 2026-12-14 (B4): durum cümlesi Ayar.hizDurum'a göre (0 ölçülmedi, 1 ders, 2 maçlardan, 3 ölçülemedi: varsayılan eşikler).
            var hzA = Yazi(L.T(HIZ_ACIK[Mathf.Clamp(Ayar.hizOlcek > 0 ? Mathf.Max(1, Ayar.hizDurum) : Ayar.hizDurum == 3 ? 3 : 0, 0, 3)]), 12, "soluk"); c.Add(hzA);
            c.Add(Dugme(L.T(Ayar.hizOlcek > 0 ? "Hızımı yeniden ölç" : "Hızımı ölç"), Antrenmana, "dugme--hayalet"));
            if (Ayar.hizOlcek > 0)
            {
                VisualElement sf = null;
                sf = Dugme(L.T("Hız ayarını sıfırla"), () => { Ayar.hizOlcek = 0; Ayar.hizDurum = 0; Ayar.hizPasif.Clear(); Ayar.KaydetSonra(); hzA.text = L.T(HIZ_ACIK[0]); sf.style.display = DisplayStyle.None; }, "dugme--hayalet");
                c.Add(sf);
            }
            // Kişiye göre nişan (2026-12-27, Core/Nisan): hız ölçüsünün eşi. Deneme anahtarı kapalıyken görünmez.
            if (Ayar.denemeNisan)
            {
                bool nv = Ayar.NisanK.var; var nsA = Yazi(L.T(nv ? "Kaydırmanın yönü senin nişanına göre okunuyor" : "Altı topla nişanını ölç: top, elinle gösterdiğin yere daha iyi gitsin"), 12, "soluk"); nsA.style.marginTop = 10; c.Add(nsA); ayarNisan = nsA;
                c.Add(Dugme(L.T(nv ? "Nişanımı yeniden ölç" : "Nişanımı ölç"), () => { gez.Kok(); Uygula(gez.sekme, false); root.NisanOlc(); }, "dugme--hayalet"));
                if (nv) { VisualElement ns = null; ns = Dugme(L.T("Nişan ayarını sıfırla"), () => { Ayar.NisanYaz(new NisanOlcu()); nsA.text = L.T("Altı topla nişanını ölç: top, elinle gösterdiğin yere daha iyi gitsin"); ns.style.display = DisplayStyle.None; }, "dugme--hayalet"); c.Add(ns); }
            }
            c.Add(GrupK3(L.T("Kamera"))); var km = Satir(); c.Add(km);
            Label kmA = null;
            for (int i = 0; i < GameRoot.KAMERA_SIRA.Length; i++)
            {
                string id = GameRoot.KAMERA_SIRA[i]; int ki = i;
                var kc = Cip(L.T(GameRoot.KAMERA_AD[i]), Ayar.kamera == id, () => { Ayar.kamera = id; Ayar.KaydetSonra(); root.KameraDegisti(); SecimYerinde(km, ki, kmA, KAMERA_ACIK, GameRoot.KAMERA_AD); });
                Erisim.Etiket(kc, L.T(GameRoot.KAMERA_AD[i]) + ". " + L.T(KAMERA_ACIK[i]), "dugme", Ayar.kamera == id); km.Add(kc);
            }
            // 2026-11-10 inceleme (fikir 07:06 #3): çipler yalnız ad söylüyordu, farkı görmek için maça girip çıkmak gerekiyordu.
            // Zorluk satırının kalıbı: seçili açının tek soluk cümlesi (cümleler GameRoot kamera kadraj yorumundan).
            int ks = System.Array.IndexOf(GameRoot.KAMERA_SIRA, Ayar.kamera);
            kmA = Yazi(ks >= 0 ? L.T(KAMERA_ACIK[ks]) : "", 12, "soluk"); kmA.style.display = ks >= 0 ? DisplayStyle.Flex : DisplayStyle.None; c.Add(kmA);
            c.Add(GrupK3(L.T("Ses ve his")));
            // İnceleme 2026-11-15 12:05 #4: dört ayrı cam düğme yerine tek liste grubu (§6.4); yenileme geçiş bitince (DegistiSonra).
            // Hareketi azalt kendi değerini değiştirdiği için DegistiSonra açılırken bekler, kapanırken hemen yeniler: ikisi de doğru.
            // 2026-11-22 inceleme (fikir 17:06 #1, takılma): Ses, Müzik ve Titreşim de DegistiSonra çağırıyordu; 200 ms sonra dört
            // sekme kirleniyor, üst şerit ve Ayarlar baştan kuruluyordu (art arda üç anahtar = üç tam kurulum). Hiçbir menü yüzeyi
            // bu üç ayarı okumuyor (müzik Sfx.MuzikIsle her karede bakıyor), anahtar kendini yerinde çiziyor: yalnız kayıt.
            // 2026-11-23 inceleme (fikir 17:06 #6, HIG bağlı denetim): Ses kapalıyken müzik, seyirci örneği ve düğme sesi duyulmuyor ama
            // satırlar tam opaktı; oyuncu Seyirci'yi değiştirip hiçbir şey duymuyordu. Üç satır soluk (anahtar-satir--pasif), seçimleri
            // korunur ve dokunulabilir kalır; sınıf Ses dokunuşunda yerinde değişir (sayfa kurulmaz, 22 Kas kararı).
            var sesBagli = new VisualElement[3];
            c.Add(ListeGrup(
                AnahtarSatir(L.T("Ses"), Ayar.ses, () => { Ayar.ses = !Ayar.ses; AudioListener.volume = Ayar.ses ? 1 : 0; Ayar.KaydetSonra(); foreach (var sb in sesBagli) sb.EnableInClassList("anahtar-satir--pasif", !Ayar.ses); }),
                // 2026-12-03 inceleme (fikir 07:06 #5): menü müziğini rahatsız bulanın tek yolu kapatmaktı; Seyirci ile aynı değerli satır
                // Kapalı → Az → Normal. tuytop_muzik (aç/kapa) aynen kalır, Az ayrı anahtar (tuytop_muzik_az): eski sürüme dönen kayıt bozulmaz.
                sesBagli[0] = DegerSatir(L.T("Müzik"), new[] { L.T("Kapalı"), L.T("Az"), L.T("Normal") }, !Ayar.muzik ? 0 : Ayar.muzikAz ? 1 : 2, v => { Ayar.muzik = v > 0; if (v > 0) Ayar.muzikAz = v == 1; Ayar.KaydetSonra(); }),
                AnahtarSatir(L.T("Titreşim"), Ayar.titresim, () => { Ayar.titresim = !Ayar.titresim; Ayar.KaydetSonra(); if (Ayar.titresim) Yerel.Hap("tick"); }),
                // 2026-12-14 Günün maçı bildirimi (Game/Bildirim): yalnız iOS'ta; iOS izni reddedildiyse not bunu söyler (açmak iOS
                // Ayarlar'ında). Satır kendini yerinde çizer, sayfa kurulmaz.
                Bildirim.Destek ? AnahtarSatir(L.T("Günün maçı bildirimi"), Bildirim.Acik, () => { if (Bildirim.Acik) Bildirim.Kapat(); else Bildirim.Ac(); },
                    Bildirim.Reddedildi ? L.T("iOS Ayarlar'ında kapalı") : L.T("Günde en çok bir kez")) : null,
                AnahtarSatir(L.T("Hareketi azalt"), Ayar.reduce, Ayar.reduceSistem ? (System.Action)null : () => { Ayar.reduceSecim = !Ayar.reduceSecim; Ayar.SistemOku(); Ayar.KaydetSonra(); DegistiSonra(); },
                    Ayar.reduceSistem ? L.T("Sistem ayarından") : null),
                // Seyirci listenin beşinci satırı (2026-11-16 inceleme, fikir 17:05 #6): ayrı "Seyirci" başlığı + üç çip bir ses ayarı
                // için sayfaya bir başlık ve bir satır ekliyordu; değerli satır Kapalı → Az → Normal döner. tuytop_seyirci ve
                // değerleri aynı. Sayfa yenilenmez (değer satırın kendisinde yazılı).
                // 2026-11-22 inceleme (fikir 17:06 #3): ses ayarı sesle doğrulanır; seçilen düzeyde tek kısa alkış (Kapalı'da ve Ses
                // kapalıyken sessiz). Klip menü durgunken ısıtılmış olandır, ısınmadıysa çalmaz (dokunuşta sentez yok).
                sesBagli[1] = DegerSatir(L.T("Seyirci"), new[] { L.T("Kapalı"), L.T("Az"), L.T("Normal") }, Ayar.seyirci, v => { Ayar.seyirci = v; Ayar.KaydetSonra(); root.sfx.SeyirciOrnek(); }),
                // 2026-11-22 (yasin "o sesi de özel seçmek istiyorum"): düğme sesi paketi; her dokunuş sıradakine geçer ve onu çalar.
                sesBagli[2] = Sesli(DegerSatir(L.T("Düğme sesi"), System.Array.ConvertAll(Sfx.PAKETLER, x => L.T(x)), Ayar.dugmeSes, v => { Ayar.dugmeSes = v; Ayar.KaydetSonra(); root.sfx.UiSes("bas"); }), SES_KENDI)));
            foreach (var sb in sesBagli) sb.EnableInClassList("anahtar-satir--pasif", !Ayar.ses);
            // Sıra anlamla (2026-11-14 inceleme, fikir 22:05 #3): oyun hissi (hareket, kaydırma, kamera) → ses → görünüm (yazı boyutu,
            // dil). Yazı boyutu eskiden kamera ile kaydırmanın arasındaydı; "vuruş tutmuyor" diyen oyuncu hareket ve kaydırmayı yan
            // yana bulur. Yazı boyutu da diğer çipli gruplar gibi seçilinin tek soluk cümlesini alır. Anahtarlar aynı.
            // 2026-11-28 (yasin: "ulaşılması zor menüleri çıkar"): "Nasıl oynanır" sekizinci bölümdeydi, çoğu oyuncu oraya inmiyordu.
            // Oyun ayarlarının hemen ardına çıktı (Antrenman sayfasının başında da var); lisans/gizlilik/destek dipte "Hakkında" altında.
            c.Add(GrupK3(L.T("Yardım")));
            c.Add(Dugme(L.T("Nasıl oynanır") + "  ›", () => SayfaAc(Gezinti.NASIL), null, L.T("Vuruş, servis, nefes")));
            c.Add(GrupK3(L.T("Yazı boyutu"))); var yz = Satir(); c.Add(yz);
            string[] Yk = { "sistem", "normal", "buyuk" }, Ya = { "Sistem", "Normal", "Büyük" };
            // 2026-11-20 inceleme (fikir 12:06 #2, takılma kuralı): dokunuş Degisti() çağırıyordu; ölçek değişince bir sonraki karede
            // HepsiniKur zaten her şeyi kuruyor, yani Ayarlar ve üst çubuk iki kez kuruluyordu. Artık seçim yerinde değişir; ölçek
            // değiştiyse tek kurulum UiKok'taki MenuYaziK denetiminden gelir, değişmediyse (sistem 1,0 iken Normal) hiç kurulum yok.
            var yzA = Yazi("", 12, "soluk"); int ys = System.Array.IndexOf(Yk, Ayar.yazi); ys = ys < 0 ? 0 : ys;
            for (int i = 0; i < 3; i++) { string id = Yk[i]; int ii = i; var yc = Cip(L.T(Ya[i]), Ayar.yazi == id, () => { Ayar.yazi = id; Ayar.KaydetSonra(); SecimYerinde(yz, ii, yzA, YAZI_ACIK, Ya); }); Erisim.Etiket(yc, L.T(Ya[i]) + ". " + L.T(YAZI_ACIK[i]), "dugme", Ayar.yazi == id); yz.Add(yc); }
            yzA.text = L.T(YAZI_ACIK[ys]); c.Add(yzA);
            // 2026-12-14 (yasin, ekran görüntüsü: "Dil seçim ekranında tasarım hatası var"): on çip "secim" satırında basis 0 ile 6 + 4
            // sarıyordu; Yoga sarılan satırda yüksekliği yanlış hesapladı (çipler 100 pt boyunda, ikinci sıra "Hakkında" başlığının
            // ve Lisanslar düğmesinin altına girdi), dar paylarda adlar kesildi ("Sist…", iki "Bah…" ayırt edilemiyordu). Artık
            // iki sütunlu ızgara (.dil-izgara, Hızlı maç rakiplerindeki yüzde tabanı): 10 çip 5 eşit sıra (§2.4), en uzun ad
            // "Bahasa Indonesia" 375 pt'de tam sığar; ×1,35 ve üstü yazıda tek sütun, her ad tam genişlikte. Ekran turu sayfanın altını da çeker.
            c.Add(GrupK3(L.T("Dil"))); var dl = Satir("dil-izgara"); c.Add(dl);
            // "Sistem" (2026-11-12): iOS'un uygulama başına dil ayarını izler; Yazı satırındaki Sistem çipiyle aynı kalıp.
            // 2026-11-20 inceleme (fikir 12:06 #1): sayfa yalnız dil DEĞİŞİNCE yeniden kuruluyor (UiKok sonDil). Telefon Türkçe iken
            // Türkçe → Sistem dokunuşu dili değiştirmiyor, ✓ eski çipte kalıyordu ama Sistem kaydediliyordu. Artık ✓ yerinde taşınır;
            // dil değiştiyse bugünkü tek HepsiniKur yolu her şeyi o dilde kurar.
            dl.Add(Cip(L.T("Sistem"), Ayar.dilSistem, () => { Ayar.dilSistem = true; Ayar.dil = Ayar.SistemDil(); Ayar.KaydetSonra(); SecimYerinde(dl, 0, null, null, DIL_AD); }));
            // 2026-12-13: dokuz dil, her biri kendi adıyla (oyuncu kendi dilini o dilin yazısıyla arar). Satır sarar (.satir wrap);
            // Japonca/Korece/Çince/Tayca adların harfleri gövde yazı tipinde yok, panelin yedek yazı tiplerinden çizilir (L.YedekKur).
            for (int i = 0; i < L.DILLER.Length; i++)
            {
                string kod = L.DILLER[i]; int ii = i + 1;
                dl.Add(Cip(L.DIL_AD[i], !Ayar.dilSistem && Ayar.dil == kod, () => { Ayar.dilSistem = false; Ayar.dil = kod; Ayar.KaydetSonra(); SecimYerinde(dl, ii, null, null, DIL_AD); }));
            }
            // Game Center düğmesi buradan kalktı (2026-11-07 inceleme, fikir 20:09 #3): başlıksız, "Dil" grubunun parçası gibi
            // okunuyordu ve Profil › Başarımlar'da aynısı vardı. Başarımı gören oyuncu oradan geçer; Ayarlar bir öğe kısa.
            c.Add(GrupK3(L.T("Hakkında")));
            c.Add(Dugme(L.T("Lisanslar ve üçüncü taraf içerik") + "  ›", () => SayfaAc(Gezinti.LISANS)));
            // Gizlilik bağlantısı + sürüm (2026-11-07 inceleme, fikir 00:03 #1): Guideline 5.1.1(i) gizlilik politikasını uygulama
            // içinde de kolay erişilebilir ister; IAP'li oyunda inceleme arar. Sayfa store_listing/*/privacy_url.txt ile aynı adres.
            // 2026-11-07 (murphysoft.app HTTPS ile açıldı): gizlilik ve destek stüdyo sitesinde; Destek sayfası support@murphysoft.app'i
            // ve SSS'yi taşır (e-posta bağlantısı uygulamada değil sayfada: mailto her cihazda posta uygulaması açmaz).
            bool en = !L.Tr;   // Türkçe dışı her dil İngilizce sayfaya (site TR + EN)
            // "  ↗" ekini Dugme ayırır ve etikete "Tarayıcıda açılır" ekler (2026-11-22, fikir 17:06 #2); elle etiket gerekmez.
            c.Add(Dugme(L.T("Gizlilik politikası") + "  ↗", () => { Application.OpenURL(en
                ? "https://murphysoft.app/birdie-smash/privacy/" : "https://murphysoft.app/birdie-smash/gizlilik/"); }));
            c.Add(Dugme(L.T("Destek") + "  ↗", () => { Application.OpenURL(en
                ? "https://murphysoft.app/birdie-smash/support/" : "https://murphysoft.app/birdie-smash/destek/"); }));
            // 2026-12-24 (Apple 2.5.18: "Apps that contain ads must also include the ability for users to report any inappropriate or
            // age-inappropriate ads"; yasin "Hepsini hazırla", reklam yerleri raporu): uygunsuz reklamı bildirme yolu. Destek sayfası
            // reklamdan söz etmiyordu. Dokununca destek adresine hazır doldurulmuş e-posta açılır (konu, ne/ne zaman/hangi ekran
            // soruları, sürüm) ve adres panoya kopyalanır: posta uygulaması kurulu değilse oyuncu adresi yapıştırır, satırın alt yazısı
            // "Adres kopyalandı" der. Google reklamlarının köşesindeki AdChoices simgesi de reklamı Google'a bildirir; bu satır onun yerine
            // değil, ek yol (oyun içi, her dilde).
            VisualElement rb = null; rb = Dugme(L.T("Uygunsuz reklamı bildir"), () =>
            {
                ReklamBildir();
                var al = rb != null ? rb.Q<Label>(className: "dugme-alt") : null;
                if (al != null) al.text = L.T("Adres kopyalandı: {0}", DESTEK_POSTA_YAZI);
            }, null, DESTEK_POSTA_YAZI);
            c.Add(rb);
            // 2026-12-14 oyun içi ölçüm (Game/OlcumUnity): oyuncu istatistik paylaşımını kapatabilir; kapalıyken hiçbir olay tutulmaz.
            // 2026-12-24: kart üstteki düğme satırına neredeyse bitişikti (düğme alt payı 4, kartın üst payı 0); düğmeler arası 8 ile aynı.
            { var lg = ListeGrup(AnahtarSatir(L.T("Oyun istatistiklerini paylaş"), OlcumUnity.AyarAcik, () => OlcumUnity.AyarDegistir(!OlcumUnity.AyarAcik), L.T("Anonim oyun verisi, oyunu iyileştirmeye yardım eder"))); lg.style.marginTop = 4; c.Add(lg); }
            // 2026-12-14 reklam paketi 5: AB/BK'de rıza veren oyuncu reklam kararını buradan değiştirir (UMP şartı); yalnız gerekliyse görünür.
            if (ReklamSdk.GizlilikGerekli) c.Add(Dugme(L.T("Reklam gizlilik seçenekleri") + "  ›", ReklamSdk.GizlilikAc, null, L.T("Reklam iznini değiştir")));
            // 2026-12-05 inceleme (fikir 07:09 #2): Dükkân "Ayarlar'da iCloud'u açarsan" diyordu, burada satır yoktu; iCloud zaten
            // iPhone Ayarları'ndan açılır (uygulamanın iCloud ayarına derin bağlantı yok, app-settings: başka sayfa açar). Tek bilgi
            // satırı, düğme değil: durum yazıyla (✓ yalnız süs, anlam cümlede), kapalıysa doğru yol.
            c.Add(Bosluk(8)); c.Add(Yazi(Bulut.Acik ? "✓ " + L.T("İlerlemen iCloud'a yedekleniyor.")
                                                : L.T("iCloud kapalı: iPhone Ayarları › adın › iCloud'da Birdie Smash'i açarsan ilerlemen yedeklenir."), 12, "soluk"));
            c.Add(Bosluk(4)); c.Add(Yazi(L.T("Sürüm {0}", Application.version), 12, "soluk"));
            // Tanı (2026-11-11, Cokme.cs): yalnız gizli FPS katmanı açıkken. 2026-11-15: önceki oturumun izi her zaman, yeni çökme
            // varsa en üstte; eski çökme kaydı altta. Kayıt cihazda
            // kalır; paylaş düğmesi sistem sayfasıyla metni testçinin seçtiği yere gönderir, "Sil" kaydı kaldırır.
            // 2026-12-02 (fikir 07:06 #5): FPS katmanı açıkken grup her zaman; ilk satır açılıştaki simge çiziminin süresi.
            if (Ayar.fps)
            {
                c.Add(GrupK3(L.T("Tanı")));
                if (Ikonlar.HazirlaMs >= 0f) c.Add(Yazi(L.T("Simgeler: {0} ms", Mathf.RoundToInt(Ikonlar.HazirlaMs)), 12, "soluk"));
                { var ky = KurEnYavas(); if (ky != null) c.Add(Yazi(L.T("En yavaş kurulum: {0}", ky), 12, "soluk")); }   // 2026-12-02 (fikir 12:06 #5)
            }
            // Kontrol denemesi (2026-12-27, Ayar.denemeGec notu): yalnız deneyen görür, çeviriye girmez. Bir okuma açıksa kare sayacı
            // kapatılsa da görünür ki açık kaldığı unutulmasın. Değişince sıradaki kaydırmadan itibaren geçerli.
            if (Ayar.fps || Ayar.denemeGec || Ayar.denemeNisan || Ayar.denemeCizgi)
            {
                c.Add(GrupK3("Kontrol denemesi"));
                c.Add(ListeGrup(AnahtarSatir("Geç okuma", Ayar.denemeGec, () => { Ayar.denemeGec = !Ayar.denemeGec; Ayar.DenemeYaz(); }, "Vuruş, parmağın hareketi biraz daha görülünce olur"),
                    AnahtarSatir("Kişisel nişan", Ayar.denemeNisan, () => { Ayar.denemeNisan = !Ayar.denemeNisan; Ayar.DenemeYaz(); DegistiSonra(); }, "Yön, altı topla ölçülen kendi nişanına göre okunur"),
                    AnahtarSatir("Yan çizgi payı", Ayar.denemeCizgi, () => { Ayar.denemeCizgi = !Ayar.denemeCizgi; Ayar.DenemeYaz(); }, "Çizgiye çok yakın hedef biraz içeri alınır; sonraki maçtan başlar, online'da yok")));
            }
            if (Ayar.fps && Cokme.Son != null)
            {
                string ilk = Cokme.Son.Length > 160 ? Cokme.Son.Substring(0, 160) + "…" : Cokme.Son;
                c.Add(Yazi(ilk, 12, "soluk"));
                c.Add(Dugme(L.T("Çökme kaydını paylaş"), () => { Yerel.Paylas(Cokme.Son); }));
                c.Add(Dugme(L.T("Çökme kaydını sil"), () => { Cokme.Temizle(); Degisti(); }));
            }
            c.Add(Bosluk(24));
        }
        // Dil değişince Update tüm menüyü yeniden kurar (sonDil); Ayarlar sayfası açık kalır.

        VisualElement ayarNisan;   // ekran turu (UiKok.AyarNisanaKaydir)
        void Antrenmana() { var once = gez.sekme; gez.Kok(); Uygula(once, false); root.Antrenman(); }

        static readonly string[] HIZ_ACIK = { "Kaydırma hızın Temel derste ya da ilk maçlarında ölçülür, drop ve smaç eşikleri sana göre ayarlanır", "Drop ve smaç eşikleri senin kaydırma hızına göre ayarlı",
            "Drop ve smaç eşikleri maçlarındaki kaydırma hızına göre ayarlı", "Kaydırma hızın ölçülemedi, varsayılan eşikler kullanılıyor. Temel dersle yeniden ölçebilirsin" };
        static readonly string[] YAZI_ACIK = { "iPhone'un yazı boyutunu izler", "Hep aynı boyut", "En az %130, iPhone daha büyükse onu izler" };   // sistem, normal, buyuk (Ayar.MenuYaziK)
        static readonly string[] KAMERA_ACIK = {   // GameRoot.KAMERA_SIRA sırasıyla
            "TV yayın açısı: yüksekten, kortun tamamı görünür",
            "Omzunun gerisinden: rakip ve file büyük, derinlik hissi güçlü",
            "Kuşbakışına yakın: topun ineceği yer ve çizgiler en net" };

        public const string DESTEK_POSTA = "support@murphysoft.app";   // destek sayfasındaki adres (murphysoft.app/birdie-smash/destek)
        // Ekranda gösterilen hâli: @'tan sonra görünmez kırılma yeri (U+200B); 320 pt ve ×2 yazıda adres sözcük ortasından bölünmesin (tur r1019).
        public const string DESTEK_POSTA_YAZI = "support@\u200Bmurphysoft.app";
        public static string ReklamBildirMetni()
        {
            return L.T("Uygunsuz bir reklam gördüm.") + "\n\n" + L.T("Reklam ne gösteriyordu:") + "\n\n" + L.T("Ne zaman gördüm (yaklaşık saat):") + "\n\n"
                + L.T("Hangi ekrandaydı:") + "\n\n" + "Birdie Smash " + Application.version + " · " + SystemInfo.deviceModel + " · " + Ayar.dil;
        }
        static void ReklamBildir()
        {
            GUIUtility.systemCopyBuffer = DESTEK_POSTA;
            Application.OpenURL("mailto:" + DESTEK_POSTA + "?subject=" + System.Uri.EscapeDataString(L.T("Uygunsuz reklam bildirimi"))
                + "&body=" + System.Uri.EscapeDataString(ReklamBildirMetni()));
        }
        static readonly string[,] NASIL = {
            {"Koş","Kolay ve Orta'da oyuncu topa kendisi koşar, senin işin yalnız vuruş; kısa bir dokunuşla yerini değiştirebilirsin. Zor ve Usta'da koşmak sende: dokun = oraya koş, yavaş sürükle = parmağı izle. Zor'da geç kalırsan oyuncun topa kendisi koşar, dokunursan yine sen yönlendirirsin"},
            {"Forehand / backhand","Top raket tarafında gelirse forehand, öbür tarafta backhand. Backhand clear kısa kalır, drive yavaşlar, smaç yavaş ve kısa olur; topu forehand tarafına alacak şekilde dur"},
            // 2026-12-14 (B4/B5): parmak izinin üç sınıfı hiçbir yerde anlatılmıyordu (Hud.Iz, renk + kalınlık + desen).
            {"Parmak izi","İzin rengi ve şekli vuruşun gücünü söyler: ince kesik mavi çizgi yumuşak vuruş (drop, blok, slice), düz beyaz orta (clear, lift), kalın konturlu limon sert (smaç, drive). Vuruşun adı izin ucunda kısa süre görünür"},
            {"Akış","Üst üste 4 tam orta: çizgiler altın olur, hedef büyür, şarkıya armoni girer"},
            {"Derinlik","Topun yerdeki gölgesi ve ona bağlı ince çizgi yüksekliği gösterir. Top sana inerken son saniyede yer çizgisi ve büzülen iniş halkası belirir; kalın ve ortası noktalıysa yetişiyorsun, inceyse yetişmiyorsun"},
            {"Nefes","Smaç, sıçrama ve uzanma nefes yakar; nefesin düşünce yavaşlarsın ve smaç zayıflar. Clear atıp sayı arasında dinlen. Topu tepeden alırsan smaç dikleşir"},
            {"Ekipman","Raket, tel gerginliği, bileklik, bant ve forma oyunun dinamiklerini, raket sesini ve titreşimi değiştirir"},
            // 2026-10-26 ekipman v2 ve karakter: 5 çubuk ve tarz bir satırla anlatılır (yalnız Unity; HTML donduruldu)
            {"Çubuklar ve tarz","Atölye'de takımının 5 çubuğu var (50 nötr); her modelin kartı artısını ve eksisini tek cümleyle yazar, en iyi parça yok. Gelişim puanların çubuğun ucuna ayrı renkle ve +n yazısıyla eklenir. Tarzın bir artısı ve bir eksisi var, en iyi tarz yok; fark yarattığı an kortta adıyla yazılır. Ücretsiz, istediğin an değiştir"}};
        // NASIL satırlarının karşılık görevi (veri/antrenman.json id'leri; null = görev yok). Sıra NASIL ile aynı.
        static readonly string[] NASIL_GOREV = { "split", "drive", "drop", null, "derin", null, null, null };
        // 2026-12-26: Nasıl oynanır sayfası RehberEkran.cs'te (canlı sahne + 35 vuruş); bu liste sayfanın dibindeki "Bilmen iyi olur" bölümü.
        void BilgiListe(VisualElement c)
        {
            var k = Kart(); c.Add(k);
            // 2026-11-12 (inceleme 00:05 #5, sadeleştirme): yedi başlık açık metin olarak diziliyordu, okuyan oyuncu uzun metni
            // geçiyordu. Başlıklar tek satır (≥44 pt, › ile, açıkken döner; yalnız renkle değil), dokununca açılır, aynı anda bir tane açık.
            // Karşılığı olan görev varsa açık maddenin altında "Görevde dene ›" görev kartını açar (kilit/ödül kuralı kartın kendi
            // kuralı). Karşılığı olmayan madde (Akış, Nefes, Ekipman, Çubuklar) yalnız metin.
            var govde = new List<VisualElement>(); var oklar = new List<Label>(); var satirlar = new List<VisualElement>();
            for (int i = 0; i < NASIL.GetLength(0); i++)
            {
                int ii = i; string bas = L.T(NASIL[i, 0]);
                var sr = new VisualElement(); sr.AddToClassList("nasil-satir"); k.Add(sr); satirlar.Add(sr);
                var b = Yazi(bas, 16, "kalin"); b.AddToClassList("nasil-baslik"); b.pickingMode = PickingMode.Ignore; sr.Add(b);
                var ok = Yazi("›", 18, "nasil-ok"); ok.pickingMode = PickingMode.Ignore; sr.Add(ok); oklar.Add(ok);
                Erisim.Etiket(sr, bas, "dugme", false, false, L.T("kapalı"));
                // 2026-11-22 inceleme (fikir 17:06 #5): gövde bir karede açılıyordu. Kapalı gövde hep solgun durur (sönmesi
                // görünmezken biter), açılınca .12 sn belirir; hareketi azaltta sınıf hiç eklenmez.
                var g = new VisualElement(); g.style.display = DisplayStyle.None; g.AddToClassList("ant-liste"); if (!Ayar.reduce) g.AddToClassList("koz-solgun"); k.Add(g); govde.Add(g);
                g.Add(Yazi(L.T(NASIL[i, 1]), 14));
                string gid = NASIL_GOREV[i];
                if (gid != null && Dril.Bul(gid) != null)
                {
                    // 2026-12-03 inceleme (fikir 17:06 #3/#4): 15 → 14 (§10 basamağı, akordeon başlığı 16 ile yarışmasın); limon "senin ilerlemen"
                    // demek (§8), eylem metni metin renginde + chevron (Profil "Görünümünü değiştir ›" kalıbı). dokunulur = %95 basma dili.
                    var dene = Yazi(L.T("Görevde dene ›"), 14, "kalin"); dene.AddToClassList("nasil-dene"); dene.AddToClassList("dokunulur"); Erisim.Etiket(dene, L.T("Görevde dene"), "dugme");
                    dene.AddManipulator(new Clickable(() => { Tik(); DrilKartAc(gid); })); g.Add(dene);
                }
                sr.AddToClassList("basilir"); sr.AddManipulator(new Clickable(() =>
                {
                    // 2026-11-22 inceleme (fikir 17:06 #5): yalnız titreşim veriyordu, öbür düğmeler Tik() (ses + titreşim, §6.2).
                    // Ok metni "›" ↔ "⌄" değişiyordu (⌄ yazı tipinde doğrulanmadı); artık hep "›", açıkken 90° döner (.15 sn).
                    Tik(); bool ac = govde[ii].style.display == DisplayStyle.None;
                    for (int j = 0; j < govde.Count; j++)
                    {
                        bool a = ac && j == ii, once = govde[j].style.display == DisplayStyle.Flex; govde[j].style.display = a ? DisplayStyle.Flex : DisplayStyle.None; oklar[j].EnableInClassList("nasil-ok--acik", a);
                        if (!Ayar.reduce && a != once) { var gj = govde[j]; if (a) gj.schedule.Execute(() => gj.RemoveFromClassList("koz-solgun")).StartingIn(16); else gj.AddToClassList("koz-solgun"); }
                        Erisim.Etiket(satirlar[j], L.T(NASIL[j, 0]), "dugme", false, false, L.T(a ? "açık" : "kapalı"));
                    }
                }));
            }
        }

        void LisansKur(VisualElement p)
        {
            if (lisans == null) { var t = Resources.Load<TextAsset>("lisanslar"); lisans = t != null ? t.text : "Lisans metni bulunamadı (Resources/lisanslar.txt)."; }
            SayfaBasi(p, "Lisanslar");
            var sv = Kaydirma(p); sv.AddToClassList("govde-kaydir"); var c = sv.contentContainer; c.AddToClassList("sekme-icerik");
            var k = Kart(); c.Add(k); var l = Yazi(lisans, 12);   // 2026-12-03 (fikir 17:06 #3): 13 → 12, §10 basamağı; yoğun hukuki metin, soluk değil
            l.enableRichText = false; k.Add(l); c.Add(Bosluk(24));
        }
    }
}
