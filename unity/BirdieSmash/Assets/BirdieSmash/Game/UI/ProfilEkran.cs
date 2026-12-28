// Profil sekmesi (2026-10-26, adım 1): oyuncu kartı (seviye, XP, Tüy, raket), istatistikler (eskiden ana menünün alt
// satırı: rekor ralli, galibiyet, görev; + kariyer basamağı) ve başarımlar (yerel liste, tuytop_basarim; Game Center
// bağlıysa "Game Center · Başarımlar"). Hepsi cihazda hesaplanır, hiçbir yere gönderilmez. Kazanılmamış başarım soluk +
// kilit ikonu (yalnız renkle değil; 2026-11-23'ten beri "Henüz değil" yazısı yerine sayılabilirse "14/20").
// 2026-10-26 adım 6 (karakter, tasarım §2.3, §5.5): oyuncu kartında ad (yalnız cihazda; Game Center takma adı okunmaz,
// izin ekranı ve ağ yok), unvan ve tarz; unvan seçimi (kazanılanlar çip, kazanılmayanlar kilit + nasıl alınır); maç ve
// smaç sayısı; "sıradaki açılış" (bir sonraki seviyede ne açılıyor: ara hedef görünür olsun, tasarım §5.7). Ad alanı
// isDelayed: yazarken değil, bitince kaydedilir (her tuşta kayıt ve yeniden kurulum yok).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Başarım kimlikleri App Store Connect'teki ile aynı (Basarim); adlar yalnız bu liste için.
        bool basarimTum;   // Profil başarım listesi açık (oturum boyunca; 2026-11-11)
        bool unvanTum;     // Profil kilitli unvan listesi açık (oturum boyunca; 2026-11-19)
        static readonly string[,] BASARIM = {
            { Basarim.ANTRENMAN, "Antrenmanı bitir" }, { Basarim.AKIS, "Akışa gir" }, { Basarim.RALLI20, "20 vuruşluk ralli" },
            { Basarim.SICRAMA, "Sıçrayarak smaç" }, { Basarim.GOREV3, "Bir maçta 3 görev" } };
        // 2026-12-04 inceleme (fikir 07:06 #5): "Akışa gir" ve "Sıçrayarak smaç" oyunda öğretilmeyen mekanikler; hedef görünüyor, yol
        // görünmüyordu. Kilitli satıra dokununca altında tek cümle koşul açılır (metinler geliştirme thread'inden, Match.cs:705–712 ve :751).
        static readonly string[,] BASARIM_IPUCU = {
            { Basarim.AKIS, "Maçta üst üste dört vuruşu tam ortadan vur." },
            { Basarim.SICRAMA, "Smaç gücün dolunca sıçrayarak smaç at ve sayıyı o vuruşla al." } };

        // Başarımın oyuncuya görünen adı (Profil listesi ve maç sonu kartı aynı adı kullanır; 2026-11-11).
        public static string BasarimAdi(string id)
        {
            for (int i = 0; i < BASARIM.GetLength(0); i++) if (BASARIM[i, 0] == id) return L.T(BASARIM[i, 1]);
            if (id.StartsWith("bs_kariyer_")) { int n; if (int.TryParse(id.Substring(11), out n) && n >= 1 && n <= Match.KARIYER.Length) return L.T("Kariyer") + ": " + L.T(Match.KARIYER[n - 1].yer); }
            if (id.StartsWith("bs_tur_")) { int n; if (int.TryParse(id.Substring(7), out n) && n >= 2) return L.T("{0} finalini kazan", L.T(TurAd(n - 1))); }
            if (id == Basarim.EFSANE) return L.T("Seviye 30'a ulaş");
            if (id == Basarim.ANTRENOR) return L.T("Antrenmanın 24 yıldızını topla");
            if (id == Basarim.GUNUN_MACI) return L.T("Bir Günün maçını kazan");
            if (id == Basarim.USTA6) return L.T("Usta zorlukta, Şampiyon yolunda 6 basamak geç");
            if (id == Basarim.IMZA_OKUR) return L.T("Toplam {0} imza vuruşu oku", Basarim.IMZA_OKUR_HEDEF);
            return id;
        }

        void ProfilKur(VisualElement k)
        {
            k.Clear(); var sv = Kaydirma(k); sv.AddToClassList("govde-kaydir"); var c = sv.contentContainer; c.AddToClassList("sekme-icerik");
            var t = Yazi(Buyuk(L.T("Profil")), 30, "sekme-baslik"); Erisim.Etiket(t, L.T("Profil"), "baslik"); c.Add(t);   // 2026-12-22 Konsept 03: dar italik BÜYÜK başlık
            var gr = Ayar.gear; var p = Ayar.ilerleme; int L_, kalan, gerek; gr.OyuncuSv(out L_, out kalan, out gerek);
            var un = Karakter.Gosterilen(p, L_, p.AntrenmanYildiz); var tz = Karakter.Tarz(Ayar.Tarz);
            // 2026-11-23 Profil A (yasin seçimi "Profil A", taslak https://claude.ai/artifact/Q3WbQ4HGx1Pv6VhfwXpBpV; tarif
            // menu-ux-ui-2026-11-23/secim.md): sayfanın başı dört blok, her biri tek iş: (1) oyuncu kartı (yüz, ad, unvan, tarz ·
            // raket, dünya sırası, seviye çubuğu), (2) üç sayı, (3) kupalar 8 yuva, (4) son maçlar G/M tek satır. Eski düzende
            // (6 Kas fikir 5'ten beri) seviye küçük bir halkada saklıydı, üç sayı kartın içinde sıkışıktı, kupa rafı "+n" ile boş
            // görünüyor, son maçlar on tane aynı "✓ 11-7" hapıydı. Aşağıdaki listeler (gelişim, ad, unvan, mühür, istatistik,
            // başarım) yerinde kalır: seçim yalnız başı tarif ediyor, kaldırma yasin'e sorulmadan yapılmaz.
            // Kart altın dolgu + mürekkep kontur (§8 istisnası, dokümanda): oyuncu kartı bir ödül/koleksiyon kartı gibi okunsun;
            // sarı (--sun) değil altın (--gold), çünkü sarı "bas/seçili" demek. Kartın tamamı Dolap'ı açar (19 Kas: portreden
            // görünüm değiştirme), bu yüzden basılabilir kontur kuralı (§8.2.3) karta uyar. Seviye çubuğu altın üstünde limon
            // okunmaz (1,3:1); mürekkep (10:1).
            // Taslaktaki "Güç 87" yerine dünya sırası: oyuncunun tek sayılık gücü yok (Hikaye.Guc yalnız rakip merdiveni);
            // uydurma sayı yazılmaz. Dünya sırası Kariyer hikâyesindeki gerçek sayı (kazanılan basamaktan).
            var kart = Kart("profil-kart"); kart.AddToClassList("dokunulur"); if (ProfilKartDikey) kart.AddToClassList("profil-kart--dikey"); c.Add(kart);
            bool[] kartAdDuzen = { false };   // ad düzenlenirken kart Dolap'a gitmez (aşağıda adKip yazar)
            kart.AddManipulator(new Clickable(() => { if (kartAdDuzen[0]) return; Tik(); SekmeAc(Sekme.Soyunma); }));
            var r = Satir("profil-ust"); r.pickingMode = PickingMode.Ignore; kart.Add(r);
            var av = new VisualElement(); av.AddToClassList("avatar"); av.AddToClassList("profil-yuz"); av.pickingMode = PickingMode.Ignore; av.style.backgroundColor = Kit.Hex(Ayar.FORMA); BenAvatar(av, 48); r.Add(av);
            var ad = new VisualElement(); ad.AddToClassList("esnek-yatay"); ad.pickingMode = PickingMode.Ignore; r.Add(ad);
            // 2026-12-05 (yasin "tüm yap fikirlerini yap"; fikir 29 Kas 17:06 #1, Brawl Stars/Clash Royale kalıbı): ad kartın
            // üstünde yerinde değişir. Önce sayfanın ortasında ayrı "Adın" grubu (başlık + alan + gizlilik cümlesi) vardı, ad iki yerde
            // yazıyordu. Kalem 44 pt ayrı hedef (kartın Dolap dokunuşuna geçmez); alan aynı yerde açılır, gizlilik cümlesi yalnız düzenlerken.
            var adSatir = new VisualElement(); adSatir.AddToClassList("profil-ad-satir"); adSatir.pickingMode = PickingMode.Ignore; ad.Add(adSatir);
            var adY = Yazi(p.Ad ?? L.T("Oyuncu"), 24, "kalin"); adY.style.flexShrink = 1; adSatir.Add(adY); SozcukSigdir(adY);   // 2026-12-23 (r741, 320 pt Profil kartı: "Yas/in" bölünüyordu)
            var tf = new TextField { value = p.Ad ?? "", maxLength = Ilerleme.AD_AZAMI, isDelayed = true }; tf.AddToClassList("ad-alan"); tf.AddToClassList("profil-ad-alan"); tf.style.fontSize = Mathf.Round(16 * K); tf.style.display = DisplayStyle.None; adSatir.Add(tf);
            var kalem = new VisualElement(); kalem.AddToClassList("profil-kalem"); kalem.Add(Ikon(Ikonlar.Kalem, 18, CTA_MUREKKEP)); adSatir.Add(kalem);
            var adGiz = Yazi(L.T("Adın cihazında ve kendi iCloud hesabında tutulur; bize ya da başkasına gönderilmez."), 12); adGiz.pickingMode = PickingMode.Ignore; adGiz.style.display = DisplayStyle.None; ad.Add(adGiz);
            bool[] adDuzen = { false };
            System.Action<bool> adKip = d =>
            {
                adDuzen[0] = kartAdDuzen[0] = d; adY.style.display = d ? DisplayStyle.None : DisplayStyle.Flex; tf.style.display = adGiz.style.display = d ? DisplayStyle.Flex : DisplayStyle.None;
                kalem.style.display = d ? DisplayStyle.None : DisplayStyle.Flex;
                if (d) { tf.SetValueWithoutNotify(p.Ad ?? ""); tf.schedule.Execute(() => tf.Focus()).StartingIn(0); }
            };
            kalem.AddManipulator(new Clickable(() => { Tik(); adKip(true); }));
            Erisim.Etiket(kalem, L.T("Adını değiştir"), "dugme");
            // Alan kartın içinde: dokunuş karta çıkarsa Dolap açılırdı.
            tf.RegisterCallback<PointerDownEvent>(e => e.StopPropagation()); tf.RegisterCallback<PointerUpEvent>(e => e.StopPropagation()); tf.RegisterCallback<ClickEvent>(e => e.StopPropagation());
            tf.RegisterCallback<FocusOutEvent>(e => adKip(false));
            var unY = Yazi(L.T(un.ad) + Karakter.KademeEki(un, p), 14, "kalin"); ad.Add(unY); SozcukSigdir(unY);   // 2026-11-07: ×2'de "Neighbourhoo/d" bölünüyordu
            // 2026-11-22 inceleme (fikir 02:06 #5): "Dengeli · Denge" kekeme okunuyordu, hangisinin tarz hangisinin raket olduğu söylenmiyordu.
            var tzY = Yazi(L.T("{0} tarz · {1} raketi", L.T(tz.ad), L.T(Gear.GEAR["raket"][gr.raket].ad)), 12); ad.Add(tzY); SozcukSigdir(tzY);   // 2026-12-28 (r1432, 320 pt ×1,12 Danca): "Nybegynder-ketsjer" harften bölünüyordu
            // 2026-11-28 inceleme (fikir 02:06 #3, §10.3): Profil'de dokuz yazı boyu vardı (12–26); ad 22 ile dünya sırası 26 yan yana
            // farklı boydaydı. Dört basamak: 24 başlık/ad/rakam, 16 satır adı, 14 ikincil, 12 sayaç ve dipnot.
            int ds = Hikaye.OyuncuSira(Hikaye.Galibiyet(p));
            var dk = new VisualElement(); dk.AddToClassList("profil-sira"); dk.pickingMode = PickingMode.Ignore; r.Add(dk);
            dk.Add(Yazi(SiraYaz(ds), 24, "rakam")); dk.Add(Yazi(L.T("Dünya"), 12)); ProfilSonRozet(dk);   // 2026-12-19 en yeni sezon rozeti (KoleksiyonEkran.cs)
            int efN, efK; Ayar.gear.EfsaneIlerleme(out efN, out efK);
            // Seviye çubuğu tek yerde (22 Kas fikir 02:06 #4 üç yeri bire indirmişti; halka kalktı, çubuk karta geldi). En yüksek
            // seviyede aynı çubuk Efsane ilerlemesini gösterir.
            var cb = Cubuk(gerek > 0 ? kalan / (float)gerek : efK / (float)Gear.EFSANE_XP, CTA_MUREKKEP, 6); cb.AddToClassList("profil-cubuk"); kart.Add(cb);
            string svY = L.T("Seviye {0}", L_) + " · " + (gerek > 0 ? L.T("Sonraki seviyeye {0} XP", gerek - kalan) : efN > 0 ? L.T("Efsane {0}", efN) : L.T("En yüksek seviye"));
            // 2026-12-04 inceleme (fikir 17:09 #4, §10.4): kartta beş kalın yazı yarışıyordu; kalın yalnız ad ve unvan.
            kart.Add(Yazi(svY, 12));
            // 2026-11-26 inceleme (fikir 17:06 #1; Brawl Stars/Clash Royale profil kartında "Değiştir"): kartın Dolap'a götürdüğü yalnız
            // erişim etiketindeydi, gözle keşfedilmiyordu. Dipte tek satır + › (§7.4), yeni renk yok; erişim etiketi aynı.
            // 2026-12-04 inceleme (fikir 17:09 #4, §10.3): ok metne iki boşlukla ekliydi, EN ve ×2'de kayıyordu; ayrı öğe, metin daralır.
            var dgS = new VisualElement(); dgS.pickingMode = PickingMode.Ignore; dgS.style.flexDirection = FlexDirection.Row; dgS.style.alignItems = Align.Center; kart.Add(dgS);
            var dg = Yazi(L.T("Görünümünü değiştir"), 14); dg.pickingMode = PickingMode.Ignore; dg.style.flexShrink = 1; dgS.Add(dg);
            var dgOk = Yazi("›", 14, "nasil-ok"); dgOk.pickingMode = PickingMode.Ignore; dgOk.style.flexShrink = 0; dgS.Add(dgOk); SigarsaTekSatir(dg, dgS, dgOk); dgS.AddToClassList("profil-degistir");
            System.Action<UnvanBilgi> kartEtiket = u0 => Erisim.Etiket(kart, (p.Ad ?? L.T("Oyuncu")) + ", " + L.T(u0.ad) + Karakter.KademeEki(u0, p) + ", " + svY + ", " + L.T("Dünya sıralaman: {0}", SiraYaz(ds)) + ", " + L.T("Tarz") + " " + L.T(tz.ad) + ", " + L.T("{0} raketi", L.T(Gear.GEAR["raket"][gr.raket].ad)) + ". " + L.T("Görünümünü Dolap'ta değiştir"), "dugme");
            kartEtiket(un);
            ProfilCerceve(kart);   // 2026-12-19 set ödülü kart çerçevesi (KoleksiyonEkran.cs; seçili değilse yok)
            // üç büyük sayı: kartın dışında, üç ayrı panel (taslak A). Büyük yazıda (K ≥ 1,35) alt alta.
            int smacRekor = PlayerPrefs.GetInt("tuytop_smac_rekor", 0);
            // 2026-11-26 inceleme (fikir 02:06 #2, FTUE): yeni oyuncuda ekranın en büyük rakamları üç sıfırdı ("henüz bir şey değilsin").
            // Hiç kayıt yokken üç kutu yerine boş durum satırı (§10.3; Brawl Stars boş istatistikte ilk hedefi gösterir): dokununca Oyna.
            // İlk maçtan sonra bugünkü üç sayı (Profil A).
            if (Ayar.bestRally == 0 && smacRekor == 0 && p.Smac == 0 && Ayar.wins == 0 && Ayar.SonMaclar().Count == 0)
            {
                var bosS = new VisualElement(); bosS.AddToClassList("liste-satir"); bosS.AddToClassList("profil-bos"); c.Add(bosS);
                var by = Yazi(L.T("İlk maçında rekorların burada birikir"), 14, "soluk"); by.style.flexGrow = 1; by.style.flexShrink = 1; by.style.whiteSpace = WhiteSpace.Normal; bosS.Add(by);
                var bo = Yazi(L.T("Oyna") + " ›", 16, "kalin"); bo.style.flexShrink = 0; bosS.Add(bo);   // 2026-11-28: 16 pt ×2 yazıda "Oyna ›" iki satıra bölünüyordu (r304); sol metin sarar, düğme yazısı daralmaz
                bosS.AddToClassList("basilir"); bosS.AddManipulator(new Clickable(() => { Tik(); SekmeAc(Sekme.Oyna); }));
                Erisim.Etiket(bosS, L.T("İlk maçında rekorların burada birikir") + ", " + L.T("Oyna"), "dugme");
            }
            else {
            var uc = Satir("uc-sayi"); uc.AddToClassList("profil-uc"); if (K >= 1.35f) uc.AddToClassList("uc-sayi--dikey"); c.Add(uc);
            System.Action<string, string, bool> Buyuk_ = (deger, et, yeni) => { var b = new VisualElement(); b.AddToClassList("uc-sayi-oge"); b.Add(Yazi(deger, 24, "rakam")); b.Add(Yazi(et, 12, "soluk")); Erisim.Etiket(b, et + " " + deger, "metin"); uc.Add(b); if (yeni) ProfilYeniCizgi(b); };
            // 2026-11-29 inceleme (fikir 17:06 #2): maçtan dönen oyuncu farkı aramasın; oturumda son görülen değerden artan sayının altında
            // bir kez limon çizgi dolar ve söner. İlk açılışta (değer yokken) ve hareketi azaltta yok; ses/titreşim yok (an maç sonunda kutlandı).
            bool ilkBakis = pGorRalli < 0, yR = !ilkBakis && Ayar.bestRally > pGorRalli, yS = !ilkBakis && smacRekor > pGorSmac, yW = !ilkBakis && Ayar.wins > pGorWins;
            pGorRalli = Ayar.bestRally; pGorSmac = smacRekor; pGorWins = Ayar.wins;
            // 2026-11-13 inceleme #5: ortadaki sayı en hızlı smaç rekoru (tuytop_smac_rekor; maç sonunda yazılıyordu ama yalnız o maçın
            // kartında anılıyordu). Badmintonun herkesin bildiği tek rakamı smaç hızı; raket/gelişim seçiminin somut sonucu burada
            // görünür. Rekor yoksa eski toplam smaç sayısı; toplam ızgaraya iner. Üç sayı kalır.
            Buyuk_(Ayar.bestRally.ToString(), L.T("Rekor ralli"), yR);
            if (smacRekor > 0) Buyuk_(L.T("{0} km/s", smacRekor), L.T("En hızlı smaç"), yS); else Buyuk_(p.Smac.ToString(), L.T("Smaç"), false);
            Buyuk_(Ayar.wins.ToString(), L.T("Galibiyet"), yW);
            }
            // sıradaki açılış (Sv 30'da yok): tek cümle; 23 Kas'tan beri kartın dışında, üç sayının altında (altın kart üstünde soluk yazı okunmaz)
            for (int s2 = L_ + 1; s2 <= 30; s2++)
            {
                // 2026-11-21 inceleme (fikir 07:06 #7): önce Acilanlar + AcilanlarTurlu her seviyede iki tam tarama yapıyordu; boşluk
                // kontrolü artık gösterilen listenin kendisi (yalnız Acilanlar'da olup listede görünmeyen seviye boş cümle basıyordu).
                var tl = Karakter.AcilanlarTurlu(s2); if (tl.Count == 0) continue;
                var parca = new List<string>(); var say = new Dictionary<string, int>();
                foreach (var a in tl) { int n; say.TryGetValue(a[1], out n); say[a[1]] = n + 1; }
                // 2026-11-06: aynı ad iki yuvada açılınca ("Kırmızı, Kırmızı") hangi eşya olduğu yazılır: "Kırmızı (Forma rengi)"
                foreach (var a in tl) parca.Add(say[a[1]] > 1 && a[0] != null ? L.T(a[1]) + " (" + L.T(a[0]) + ")" : L.T(a[1]));
                // 2026-11-23 inceleme (fikir 02:06 #6, §7.3): beş eşyalık liste "(Forma rengi)" ekleriyle iki satıra çıkıyordu; satırın işi
                // hedef işareti, envanter değil. İkiden fazlaysa sayı yazılır, tam liste erişim etiketinde kalır.
                string tam = L.T("{0}. seviyede açılır: {1}", s2, string.Join(", ", parca.ToArray()));
                // 2026-11-26 inceleme (fikir 02:06 #3, §7.3): ilk gelişim puanı da bu seviyede geliyorsa aynı satırda söylenir; puanı 0
                // iken ayrı "Gelişim" başlığı + kartı (GelisimKart) kurulmuyor (dokununca boş sayfa açan sahte düğmeydi).
                bool ilkPuan = Gelisim.Toplam(L_) == 0 && Gelisim.Toplam(s2) > 0;
                // 2026-11-21 inceleme (fikir 07:06 #1): satır düz yazıydı; seviye atlama sayfasındaki "Dolap'ta dene" kalıbı burada da
                // (Brawl Stars / Clash Royale yolunda sıradaki ödüle dokunmak önizletir): Dolap eşyası varsa onu oyuncunun üstünde
                // dener, yalnız Atölye eşyası varsa o yuvayı açar, ikisi de yoksa düz yazı kalır. Tarama yalnız bulunan seviyede.
                string dn = null, yv = null; bool atl = false;
                foreach (var g in Karakter.AcilanAralikGruplu(s2 - 1, s2))
                {
                    if (dn == null && g[0] == "Dolap" && g.Length > 3 && g[3] != null) dn = g[3];
                    if (!atl && g[0] == "Atolye") { atl = true; yv = g[2]; }
                }
                // 2026-12-02 inceleme (fikir 07:06 #1, HIG 44 pt): dokunulur satır 12 pt yazı + ~16 pt alandı, parmakla kaçıyordu.
                // Dokunulurken 14 pt ve .profil-acilis (en az 44 pt, Dükkân hedef satırıyla aynı); düz yazı hâli değişmez.
                bool dok = dn != null || atl;
                var sa = Yazi(ilkPuan ? L.T("{0}. seviyede {1} yeni eşya ve ilk gelişim puanın açılır", s2, parca.Count) : parca.Count > 2 ? L.T("{0}. seviyede {1} yeni eşya açılır", s2, parca.Count) : tam, dok ? 14 : 12, "soluk"); sa.style.marginTop = 8; sa.style.whiteSpace = WhiteSpace.Normal;
                if (dok)
                {
                    sa.text += " ›"; sa.AddToClassList("dokunulur"); sa.AddToClassList("profil-acilis"); sa.pickingMode = PickingMode.Position; string dn_ = dn, yv_ = yv;   // 2026-12-28: Yazi() yazıyı dokunuşa kapatır, bağlantı hiç basılmıyordu
                    sa.AddManipulator(new Clickable(() => { Tik(); if (dn_ != null) { SekmeAc(Sekme.Soyunma); SeviyeDene(dn_); } else if (yv_ != null) YuvaAc(yv_); else SekmeAc(Sekme.Atolye); }));
                    Erisim.Etiket(sa, tam + " · " + L.T(dn != null ? "Dolap'ta dene" : "Atölye'de gör"), "dugme");
                }
                else Erisim.Etiket(sa, tam, "metin");
                c.Add(sa); break;
            }
            // Kupalar: her turun finali bir yuva, hepsi görünür (Profil A "kupalar 8 yuva"; 13 Kas fikir 07:05 #6'daki "kazanılanlar +
            // sıradaki + '+n'" sıkıştırmasının yerine: yasin hedefin bütününü görmek istedi). Kazanılan altın zeminli kupa, sıradaki
            // ince çerçeveli soluk kupa, kalanlar soluk (yalnız renk değil: zemin + çerçeve + erişim etiketi). Dokununca Kariyer o tur.
            // Yuva telefonda 4 × 2 (8 yan yana 39 pt'ye düşer, HIG 44); 8 × 48 pt sığan genişlikte (tablet) tek satır.
            // #4 (13 Kas): ilk kez görülen kupa yuvaya bir kez yukarıdan iner (.5 sn, tick + kısa ton); görülenler tuytop_kupa_gor
            // (global basamak biti; cihaz başına). Anahtar yokken (güncelleme sonrası ilk açılış) bugünkü kupalar sessizce görülmüş
            // sayılır: eski kupa "yeni" diye oynamaz. Hareketi azaltta iniş yok, yalnız ses + titreşim.
            var kupaK = Kart("profil-kupa"); c.Add(kupaK);
            int kz_ = 0, top_ = 0, sira_ = -1; var raf = Satir("profil-kupa-raf");
            raf.RegisterCallback<GeometryChangedEvent>(e => raf.EnableInClassList("profil-kupa-raf--tek", e.newRect.width >= 8 * 48));
            bool gorVar = PlayerPrefs.HasKey(KUPA_GOR); int gorMaske = PlayerPrefs.GetInt(KUPA_GOR, 0), gorYeni = gorMaske; bool yeniOldu = false;
            for (int tu = 0; tu < KariyerVeri.Turlar.Length; tu++)
            {
                if (!KariyerVeri.Turlar[tu].Var) continue; top_++; int g = KariyerVeri.Global(tu, KariyerVeri.BASAMAK - 1); bool var_ = p.Kazanildi(g); if (var_) kz_++;
                bool sira = !var_ && sira_ < 0; if (sira) sira_ = tu;
                var hk = new VisualElement(); hk.AddToClassList("profil-kupa-yuva"); hk.AddToClassList("dokunulur"); hk.AddToClassList(var_ ? "profil-kupa-yuva--var" : sira ? "profil-kupa-yuva--sira" : "profil-kupa-yuva--yok");
                var ik = Ikon(Ikonlar.Kupa, 24, var_ ? ALTIN : SOLUK); ik.pickingMode = PickingMode.Ignore; hk.Add(ik); int tt = tu;
                hk.AddManipulator(new Clickable(() => { Tik(); KariyerTurSec(tt); SekmeAc(Sekme.Kariyer); }));
                Erisim.Etiket(hk, L.T(TurAd(tu)) + ", " + L.T(var_ ? "Kazanıldı" : "Kazanılmadı"), "dugme"); raf.Add(hk);
                int bit = 1 << (tu & 31);
                if (var_ && (gorMaske & bit) == 0) { gorYeni |= bit; if (gorVar) { yeniOldu = true; if (!Ayar.reduce) KupaIndir(hk); } }
            }
            if (gorYeni != gorMaske || !gorVar) PlayerPrefs.SetInt(KUPA_GOR, gorYeni);   // Save yok: bir sonraki Ayar.Kaydet yazar
            if (yeniOldu) { root.sfx.MenuTik(1320); Yerel.Hap("tick"); }
            var rb = Satir("arali"); kupaK.Add(rb); rb.Add(Yazi(L.T("Kupalar"), 14, "kalin")); var ksy = Yazi(kz_ + " / " + top_ + "  ›", 12, "soluk"); rb.Add(ksy);
            // 2026-12-22 Konsept 03 faz 2: başlık satırı Kupa vitrinini açar (yuvalar kendi turunu açmaya devam eder).
            rb.AddToClassList("dokunulur"); rb.style.minHeight = 44; rb.AddManipulator(new Clickable(() => { Tik(); KupaVitrinAc(); })); Erisim.Etiket(rb, L.T("Kupa vitrini") + ", " + L.T("{0}/{1} kazanıldı", kz_, top_), "dugme");
            Erisim.Etiket(ksy, L.T("{0}/{1} kazanıldı", kz_, top_), "metin");
            kupaK.Add(raf);
            c.Add(ProfilKariyerim());   // 2026-12-22 Konsept 03 faz 5: "Kariyerim" yol listesi (K3Profil.cs)

            // Son maçlar (Profil A): tek satır G/M, en yeni solda, en çok 6 (2026-12-20: 10 maçlık şerit, ProfilForm). Skorlu haplar (14 Kas fikir 07:05 #1) bir bakışta "nasıl
            // gidiyorum"u değil on skoru okutuyordu; skor ve zorluk erişim etiketinde kalır. Harf + dolgu birlikte (yalnız renk değil:
            // G limon dolgu, M çerçeve). 19 Kas'tan beri oyuncu kartının hemen altında. Hiç maç yoksa satır yok.
            var sm = Ayar.SonMaclar();
            // 2026-11-29 (fikir 17:06 #2): liste metni oturumda son görülenden farklıysa en yeni harf .6→1 ölçekle bir kez yerine oturur.
            string smIz = PlayerPrefs.GetString(Ayar.SON_MACLAR, ""); bool smYeni = pGorSonMac != null && smIz != pGorSonMac; pGorSonMac = smIz;
            // 2026-12-20 (öneri #6): son 10 maç şeridi + galibiyet oranı + en çok vuruş (UstalikEkran.ProfilForm).
            if (sm.Count > 0) ProfilForm(c, sm, smYeni);

            GelisimKart(c);   // 2026-11-10 oyuncu gelişimi: oyuncu kartının hemen altında (kartın anlattığı oyuncunun değerleri)
            UstalikKur(c);   // 2026-12-20 vuruş ustalığı (UstalikEkran.cs; öneri #1)
            KoleksiyonKur(c);   // 2026-12-19 koleksiyon albümü ve sezon rozetleri (KoleksiyonEkran.cs; Profil A'nın dört baş bloğundan sonra)

            // ad (yalnız cihazda): 2026-12-05'ten beri kartın üstünde (yukarıda); burada yalnız değer değişimi ve yer tutucu.
            // 2026-11-28 inceleme (fikir 02:06 #5, TAKILMA YOK): ad onaylanınca bütün Profil (portre, kupa rafı, listeler) yeniden
            // kuruluyor, kurulum klavyenin kapanış hareketine denk geliyordu. Unvan çipi kalıbı (20 Kas): değişen yalnız kartın ad
            // yazısı ve erişim etiketi; yerinde güncellenir, ad .15 sn opaklıkla gelir. Sayfa kurulmaz, kaydırma yerinde kalır.
            UnvanBilgi[] unSec = { un };
            tf.RegisterValueChangedCallback(e =>
            {
                p.Ad = e.newValue; Ayar.KaydetSonra(); adY.text = p.Ad ?? L.T("Oyuncu"); kartEtiket(unSec[0]); adKip(false);
                if (!Ayar.reduce)
                {
                    ProfilGecis(adY, P_OPAK, P_T15);
                    adY.style.opacity = 0f; adY.schedule.Execute(() => adY.style.opacity = 1f).StartingIn(16);
                }
            });
            Erisim.Etiket(tf, L.T("Adın") + ", " + L.T("cihazında ve kendi iCloud hesabında tutulur"), "metin_alani", false, false, p.Ad ?? "");
            // Yer tutucu (2026-11-07, yasin "yap", arayüz cilası): boş alan ne yazılacağını söylesin. Unity 6 textEdition.placeholder
            // yerine kendi soluk etiketimiz (mono ile Unity'siz derleme 2021 başvurularıyla yapılıyor); alan boşken ve odak yokken görünür.
            var ph = Yazi(L.T("Adını yaz"), 16, "soluk"); ph.AddToClassList("ad-yer-tutucu"); ph.pickingMode = PickingMode.Ignore; tf.Add(ph);
            System.Action phG = () => ph.style.display = string.IsNullOrEmpty(tf.value) && tf.focusController?.focusedElement != tf ? DisplayStyle.Flex : DisplayStyle.None;
            tf.RegisterCallback<FocusInEvent>(e => ph.style.display = DisplayStyle.None); tf.RegisterCallback<FocusOutEvent>(e => phG()); tf.RegisterValueChangedCallback(e => phG()); phG();
            // 2026-11-07 (inceleme 16:05 #4): ad tuytop_ilerleme içinde BulutKayit ile oyuncunun kendi iCloud'una da gider;
            // "hiçbir yere gönderilmez" yanlıştı. Bize ya da başkasına gitmediği doğru, cümle bunu söyler (cümle artık kartta, adGiz).

            // unvanlar
            c.Add(Grup(L.T("Unvan")));
            var kz = Karakter.Kazanilan(p, L_, p.AntrenmanYildiz); var us = Satir("cip-sarar"); us.AddToClassList("cip-iki"); c.Add(us);   // 2026-11-30 (yasin görseli: unvan çipleri 2-3-2-2 dağınık diziliyordu): iki eşit sütun, tek kalan ortada   // 2026-10-31 (yasin IMG_1517): 5 unvan eşit dar çipe sıkışıp harf harf bölünüyordu; çip yazısı kadar geniş, sığmayan alt satıra
            // 2026-11-20 inceleme (fikir 02:06 #4): çipe dokunmak bütün Profil'i (portre, kupa rafı, son maçlar, listeler) silip
            // kuruyor, kaydırma 33 ms sonra yerine oturuyordu. Değişen yalnız kartın unvan yazısı, çiplerin seçili hâli ve kademe
            // satırı: bunlar yerinde güncellenir (Atölye TarzYerinde kalıbı), sayfa kurulmaz. Unvan yazısı .15 sn opaklıkla gelir.
            var ks = Yazi("", 12, "soluk"); ks.style.whiteSpace = WhiteSpace.Normal;
            System.Action unvanKur = null;
            unvanKur = () =>
            {
                var su = unSec[0]; us.Clear();
                // 2026-11-28 inceleme (fikir 02:06 #4, §7.2/§7.4): tek kazanılmış unvanda seçilemeyen, tam genişlik sarı çip birincil
                // düğme gibi duruyordu ve kartta yazan unvanı tekrar ediyordu. İkinci unvana kadar çip satırı yok; kademe ve kilitliler kalır.
                us.style.display = kz.Count > 1 ? DisplayStyle.Flex : DisplayStyle.None;
                if (kz.Count > 1) foreach (var u in kz)
                {
                    var uu = u;
                    us.Add(Cip(L.T(uu.ad) + Karakter.KademeEki(uu, p), uu.id == su.id, () =>
                    {
                        if (uu.id == unSec[0].id) return;
                        p.Unvan = uu.id; unSec[0] = uu; Ayar.KaydetSonra();
                        unY.text = L.T(uu.ad) + Karakter.KademeEki(uu, p); kartEtiket(uu);
                        if (!Ayar.reduce)
                        {
                            ProfilGecis(unY, P_OPAK, P_T15);
                            unY.style.opacity = 0f; unY.schedule.Execute(() => unY.style.opacity = 1f).StartingIn(16);
                        }
                        unvanKur(); Kalite.Hareket();
                    }));
                }
                // Kademe (2026-11-07): yalnız seçili beceri unvanının sıradaki eşiği, tek satır; yeni satır listesi yok.
                int se_ = Karakter.SonrakiEsik(su, p);
                if (se_ > 0) { ks.text = L.T("{0}: sonraki kademe {1}/{2}", L.T(su.ad) + Karakter.KademeEki(su, p), p.Sayac(su.sayac), se_); Erisim.Etiket(ks, ks.text, "metin"); ks.style.display = DisplayStyle.Flex; }
                else ks.style.display = DisplayStyle.None;
            };
            unvanKur(); c.Add(ks);
            // 2026-11-19 inceleme (fikir 17:07 #5): yeni oyuncuda 9–10 kilit satırı alt alta bir duvardı (Başarımlar 11 Kas'ta aynı
            // sorundan katlandı). Kapalıyken en yakın 2 kilitli unvan (sayaçlılar ilerleme oranına göre önce) + "Tümünü göster (n)";
            // açınca tam liste yerinde (sayfa kurulmaz, kaydırma yeri korunur). Liste oturum boyunca açık kalır.
            var kilitli = new System.Collections.Generic.List<UnvanBilgi>();
            foreach (var u in Karakter.Unvanlar) if (!kz.Contains(u) && u.set == null && !Ustalik.UnvanMi(u)) kilitli.Add(u);   // 2026-12-19: set unvanları albümde (ödül satırı) söylenir, burada kilit duvarını uzatmaz; 2026-12-20 ustalık unvanları da (Vuruş ustalığı kartı)
            System.Func<UnvanBilgi, float> oran = u => u.sayac != null && u.esik > 0 ? Mathf.Min(p.Sayac(u.sayac), u.esik) / (float)u.esik : -1f;
            var sirali = new System.Collections.Generic.List<UnvanBilgi>(kilitli);
            for (int a = 1; a < sirali.Count; a++) { var x = sirali[a]; int b = a - 1; while (b >= 0 && oran(sirali[b]) < oran(x)) { sirali[b + 1] = sirali[b]; b--; } sirali[b + 1] = x; }   // kararlı sıralama: eşitlerde veri sırası
            var ul = new VisualElement(); c.Add(ul);
            System.Action<UnvanBilgi> kilitSatir = u =>
            {
                var ur = Satir("basarim"); ur.AddToClassList("kilitli"); ul.Add(ur);
                ur.Add(Ikon(Ikonlar.Kilit, 18, SOLUK));
                // 2026-10-31 (SE ×2 turu: ad ve koşul yan yana sığmayıp "champion" harf harf bölünüyordu): ad üstte, koşul altında
                var us2 = new VisualElement(); us2.AddToClassList("esnek-yatay"); us2.pickingMode = PickingMode.Ignore; ur.Add(us2);
                // Beceri unvanı (2026-11-07): koşulun yanında ilerleme ("212/300"); oyuncu ne kadar kaldığını görür, yeni satır yok.
                string nasil = L.T(u.nasil) + (u.sayac != null ? " · " + Mathf.Min(p.Sayac(u.sayac), u.esik) + "/" + u.esik : "");
                us2.Add(Yazi(L.T(u.ad), 16)); us2.Add(Yazi(nasil, 12, "soluk"));
                Erisim.Etiket(ur, L.T("Unvan") + " " + L.T(u.ad) + ", " + L.T("Kilitli") + ", " + nasil, "metin");
            };
            if (unvanTum || kilitli.Count <= 3) foreach (var u in kilitli) kilitSatir(u);
            else
            {
                for (int a = 0; a < 2; a++) kilitSatir(sirali[a]);
                VisualElement ut = null;
                ut = Dugme(L.T("Tümünü göster ({0})", kz.Count + kilitli.Count) + "  ›", () => { unvanTum = true; ul.Clear(); var yeni = new System.Collections.Generic.List<VisualElement>(); foreach (var u in kilitli) { kilitSatir(u); if (u != sirali[0] && u != sirali[1]) yeni.Add(ul[ul.childCount - 1]); } ut.RemoveFromHierarchy(); if (!Ayar.reduce) Kademeli(yeni, 0, 30, .18f, 8, 8); }, "kucuk-dugme");
                c.Add(ut);
            }

            // Tur mühürleri (2026-11-07, yasin karar kartı "Ekle"; GD5): her tur için mühür ya da sıradaki eşik. Fiyatsız prestij, satılmaz.
            // 2026-11-21 inceleme (fikir 17:06 #6, KPI hiyerarşisi): toplam kariyer yıldızı İstatistikler ızgarasından buraya,
            // başlığın sağına; tur yıldızları zaten bu kartta, ızgara başka yerde görünmeyen sayılara kalır.
            { var kys = YildizSayac(Ayar.ilerleme.ToplamYildiz, TurSayisiVeri() * 18, 13);
              Erisim.Etiket(kys, L.T("Kariyer yıldızı") + ": " + Ayar.ilerleme.ToplamYildiz + "/" + TurSayisiVeri() * 18, "metin");
              c.Add(GrupSatir(L.T("Tur mühürleri"), kys)); }
            var mk = Kart("muhur-kart"); c.Add(mk);
            // 2026-11-29 inceleme (fikir 12:06 #5, §7.3): yeni oyuncuda 8 satırın 7'si "Kilitli" idi ve Profil kaydırılmadan
            // gelişim/mühür görünmüyordu. Kilitli turlar tek soluk satıra iner; adları erişim etiketinde, kupa rafı da 8 turu gösteriyor.
            int kilitliN = 0; string kilitliAd = "";
            for (int mt = 0; mt < KariyerVeri.Turlar.Length; mt++)
            {
                // 2026-11-08 inceleme (fikir 07:05 #2): kilitli tur "0/18" değil "Kilitli" der; tur yıldızları artık yalnız burada.
                if (!KariyerVeri.Turlar[mt].Var) continue; bool mac = p.TurAcik(mt); int mh = mac ? p.Muhur(mt) : 0, ys = p.TurYildiz(mt);
                if (!mac) { kilitliN++; kilitliAd += (kilitliAd.Length > 0 ? ", " : "") + L.T(TurAd(mt)); continue; }
                // 2026-11-20 inceleme (fikir 07:06 #4): açık turun satırı Kariyer'de o turu açar (eksik yıldızı gören oyuncu ‹ › ile
                // aramaz; Profil'in kariyer kartıyla aynı yol). 44 pt, sonda "›"; kilitli tur dokunulmaz.
                var mr = Satir("arali"); mr.AddToClassList("muhur-satir"); mk.Add(mr);
                // 2026-11-30 inceleme (fikir 22:07 #1): yıldızı eksik maç varsa satır doğrudan ilk eksik maçın kartını açar (törenin
                // "Eksik yıldız" kısayoluyla aynı yol; Profil → Kariyer → durak → kart yerine iki dokunuş). Eksik yoksa turu açar.
                int eN = 0, eG = mac ? IlkEksik(mt, out eN) : -1;
                if (mac) { int tt = mt, gg = eG; mr.AddToClassList("muhur-satir--acik"); mr.AddToClassList("dokunulur"); mr.AddManipulator(new Clickable(() => { Tik(); if (gg >= 0) { KariyerTurSec(tt); SekmeAc(Sekme.Kariyer); MacKartAc(gg); } else { KariyerTurSec(tt); SekmeAc(Sekme.Kariyer); } })); }
                else mr.pickingMode = PickingMode.Ignore;
                var sol = Satir("rakip-satir"); sol.pickingMode = PickingMode.Ignore; mr.Add(sol);
                sol.Add(Ikon(mh >= 2 ? Ikonlar.YildizDolu : Ikonlar.YildizBos, 18, mh >= 2 ? ALTIN : mh == 1 ? BRONZ : SOLUK));
                var ay = Yazi(L.T(TurAd(mt)), 16); ay.style.marginLeft = 8; sol.Add(ay);
                string dr = !mac ? L.T("Kilitli") : mh >= 2 ? L.T("Altın") : mh == 1 ? L.T("Bronz") + " · " + ys + "/18" : ys + "/18";
                var sag = Satir(null); sag.pickingMode = PickingMode.Ignore; sag.style.alignItems = Align.Center; mr.Add(sag);
                var dy = Yazi(dr, 14, mh > 0 ? "durum-gecti" : "soluk"); dy.pickingMode = PickingMode.Ignore; sag.Add(dy);
                if (mac) { var ok = Yazi("›", 16, "soluk"); ok.pickingMode = PickingMode.Ignore; ok.style.marginLeft = 8; sag.Add(ok); }
                Erisim.Etiket(mr, L.T(TurAd(mt)) + ", " + (!mac ? L.T("Kilitli") : (mh >= 2 ? L.T("Altın tur mührü") : mh == 1 ? L.T("Bronz tur mührü") : L.T("{0}/{1} yıldız", ys, 18)) + ", " + (eG >= 0 ? L.T("Eksik yıldız: {0} maç", eN) : L.T("Kariyer'de aç"))), mac ? "dugme" : "metin");
            }
            if (kilitliN > 0)
            {
                var kr = Satir("arali"); kr.AddToClassList("muhur-satir"); kr.pickingMode = PickingMode.Ignore; mk.Add(kr);
                var kls = Satir("rakip-satir"); kls.pickingMode = PickingMode.Ignore; kr.Add(kls);   // 2026-11-29: "ks" üstteki unvan sayacıyla çakışıyordu (CS0136, TestFlight derlemesi kırıldı)
                kls.Add(Ikon(Ikonlar.Kilit, 18, SOLUK));
                var ky = Yazi(L.T("{0} tur kilitli", kilitliN), 16, "soluk"); ky.style.marginLeft = 8; kls.Add(ky);
                Erisim.Etiket(kr, L.T("{0} tur kilitli", kilitliN) + ": " + kilitliAd, "metin");
            }
            // 2026-11-21 inceleme (fikir 02:06 #5): dipnot tek satır eşik; "Satılmaz…" cümlesi her açılışta tekrardı (mühür dükkânda yok).
            mk.Add(Yazi(L.T("Bronz {0} yıldız · Altın {1} yıldız", Ilerleme.MUHUR_BRONZ, Ilerleme.MUHUR_ALTIN), 12, "soluk"));

            c.Add(Grup(L.T("İstatistikler")));
            var iz = Satir("izgara"); c.Add(iz);
            // 2026-11-07 inceleme: Rekor ralli, Galibiyet, Smaç üstteki üç büyük sayıda (smaç rekoru varsa Smaç ızgarada, 2026-11-13); ızgarada tekrar edilmez (büyük yazıda üç satır kısa).
            // 2026-12-01 inceleme (fikir 12:06 #4): oyuncunun en çok merak ettiği "ne kadar iyiyim" sayısı elle bölme istiyordu.
            // Oran kendi sayacından (Ilerleme.OranMac/OranGal) ve en az 10 maçtan sonra; az maçta %100/%0 gürültü olurdu.
            // 2026-12-20: oran Son maçlar kartına taşındı (UstalikEkran.ProfilForm); aynı sayı iki yerde yazılmaz.
            string macY = p.Mac.ToString();
            Deger(iz, L.T("Maç"), macY);
            if (smacRekor > 0) Deger(iz, L.T("Smaç"), p.Smac.ToString());   // 2026-11-13: üstte smaç hızı varken toplam buraya iner
            Deger(iz, L.T("Görev"), Ayar.gorev.ToString());
            // Tur başına yıldızlar ızgaradan kalktı (2026-11-08 inceleme, fikir 07:05 #2): "Tur mühürleri" kartı aynı bilgiyi
            // veriyordu ve kilitli turda iki yer farklı söylüyordu (0/18 ile Kilitli); büyük yazıda ızgara dört satır kısaldı.
            // 2026-10-26 adım 7–9
            Deger(iz, L.T("Antrenman yıldızı"), p.AntrenmanYildiz + "/" + Dril.ToplamYildiz);
            Deger(iz, L.T("Günün maçı"), p.GunlukSay.ToString());
            if (p.UstaAcik) Deger(iz, L.T(Ayar.YolAd), p.Usta.ToString());
            if (p.Mac == 0 && Ayar.wins > 0) c.Add(Yazi(L.T("Maç ve smaç sayısı bu sürümden sonra oynanan maçları sayar."), 15, "soluk"));

            c.Add(Grup(L.T("Başarımlar")));
            // Game Center listenin sonundan başlığın altına (2026-11-07 inceleme, fikir 20:09 #3): Ayarlar'daki kopya kalktı, tek yer
            // burası; uzun listenin dibinde aranmasın. Metin aynı anahtar ("Game Center'da aç" yeni çeviri isterdi).
            if (Basarim.acik) { c.Add(Dugme(L.T("Game Center · Başarımlar") + "  ›", () => { Basarim.Goster(); })); c.Add(Bosluk(8)); }
            // 2026-11-11 inceleme (fikir 19:05 #7): 23–25 satır alt alta, çoğu kilit + "Henüz değil"; sayfanın yarısı kilit duvarıydı.
            // Kapalıyken: sıradaki 3 kilitli hedef + kazanılanlar (gurur) + "Tümünü göster (n)" (sıra 2026-12-05). Açınca eski tam liste.
            var ids = new System.Collections.Generic.List<string>();
            for (int i = 0; i < BASARIM.GetLength(0); i++) ids.Add(BASARIM[i, 0]);
            for (int i = 1; i <= Match.KARIYER.Length; i++) ids.Add("bs_kariyer_" + i);
            for (int tu = 1; tu < KariyerVeri.Turlar.Length; tu++) if (KariyerVeri.Turlar[tu].Var) ids.Add("bs_tur_" + (tu + 1));
            ids.Add(Basarim.EFSANE); ids.Add(Basarim.ANTRENOR); ids.Add(Basarim.GUNUN_MACI); ids.Add(Basarim.USTA6); ids.Add(Basarim.IMZA_OKUR);
            int bKaz = 0; foreach (var id in ids) if (Basarim.Var(id)) bKaz++;
            var bs = Yazi(L.T("{0}/{1} kazanıldı", bKaz, ids.Count), 12, "soluk"); c.Add(bs);
            // 2026-11-23 inceleme (fikir 07:06 #3): kapalı listedeki "sıradaki 3 kilitli" veri sırasıyla değil, en yakın olan önce
            // (unvan kalıbı, kararlı sıralama: oranı olmayanlar veri sırasıyla sonra). Görünür üç hedef "en kolay sonraki adım" olur.
            // "Tümünü göster" açılınca tam liste eski sırada kalır (oyuncu yerini bilir).
            var yakin = new System.Collections.Generic.List<string>();
            foreach (var id in ids) if (!Basarim.Var(id)) yakin.Add(id);
            // 2026-11-30 inceleme (fikir 17:06 #8): oran her karşılaştırmada yeniden hesaplanıyordu (bs_tur_* için Substring + tur
            // döngüsü, O(n²) çağrı); şimdi kimlik başına bir kez, sıralama oran dizisiyle birlikte (kararlı, sıra aynı).
            var bOranD = new float[yakin.Count];
            for (int i = 0; i < bOranD.Length; i++) { int n, e; bOranD[i] = BasarimIlerleme(yakin[i], out n, out e) ? n / (float)e : -1f; }
            for (int a = 1; a < yakin.Count; a++) { var x = yakin[a]; float ox = bOranD[a]; int b = a - 1; while (b >= 0 && bOranD[b] < ox) { yakin[b + 1] = yakin[b]; bOranD[b + 1] = bOranD[b]; b--; } yakin[b + 1] = x; bOranD[b + 1] = ox; }
            if (yakin.Count > 3) yakin.RemoveRange(3, yakin.Count - 3);
            // 2026-12-05 inceleme (fikir 17:09 #3): oturumda son görülenden beri kazanılan başarımın ✓'i bir kez .9→1 büyür ve altında
            // istatistiklerin limon çizgisi (ProfilYeniCizgi) dolar. pGorRalli kalıbı: ilk bakışta (oturum başı) ve hareketi azaltta yok,
            // ses yok (an bildirimde çaldı); kayıt anahtarı yok, küme oturum boyu tek.
            bool bIlk = pGorBasarim == null; if (bIlk) pGorBasarim = new HashSet<string>();
            var liste = new VisualElement(); c.Add(liste); int gizli = 0;
            // 2026-12-05 inceleme (fikir 17:09 #2): kapalı görünümde sıradaki 3 hedef (en yakın önce) sayacın hemen altında, ardından
            // kazanılanlar; önce veri sırasıyla kazanılanların arasına dağılıyordu, çubuklu hedef altın ✓ duvarında kayboluyordu.
            // "Tümünü göster" ve açık görünüm eski tam sırada (oyuncu yerini bilir).
            if (!basarimTum) foreach (var id in yakin) BasarimSatir(liste, id, BasarimAdi(id));
            foreach (var id in ids)
            {
                bool kaz = Basarim.Var(id);
                if (kaz && !pGorBasarim.Contains(id)) { pGorBasarim.Add(id); if (!bIlk && !Ayar.reduce) { int once = liste.childCount; BasarimSatir(liste, id, BasarimAdi(id)); if (liste.childCount > once) BasarimYeni(liste[once]); continue; } }
                if (basarimTum || kaz) BasarimSatir(liste, id, BasarimAdi(id));
                else if (!yakin.Contains(id)) gizli++;
            }
            // 2026-11-19 inceleme (fikir 22:06 #5): "Tümünü göster" eskiden 15–25 satırı tek karede döküyordu; artık yalnız yeni
            // açılan satırlardan ilk 8'i kısa kademeli girer (eskiden görünenler yerinde durur), hareketi azaltta anında.
            if (gizli > 0)
            {   // yerinde açılır (sayfa yeniden kurulmaz, kaydırma yeri korunur)
                VisualElement td = null;
                td = Dugme(L.T("Tümünü göster ({0})", ids.Count) + "  ›", () => { Tik(); basarimTum = true; liste.Clear(); var yeni = new System.Collections.Generic.List<VisualElement>(); foreach (var id in ids) { bool gorunurdu = Basarim.Var(id) || yakin.Contains(id); int once = liste.childCount; BasarimSatir(liste, id, BasarimAdi(id)); if (!gorunurdu) for (int j = once; j < liste.childCount; j++) yeni.Add(liste[j]); } td.RemoveFromHierarchy(); if (!Ayar.reduce) Kademeli(yeni, 0, 30, .18f, 8, 8); }, "kucuk-dugme");
                c.Add(td);
            }
            // 2026-11-28 (yasin: "ulaşılması zor menüleri çıkar"): Tüy dükkânı (reklamsız, geri yükleme dahil) yalnız üstteki küçük
            // "+" ile açılıyordu; satın almayı geri yüklemek isteyen oyuncu onu bulamıyordu. Profil'in dibinde sakin bir satır;
            // eşya sayfaları dükkâna yönlendirmez (ısrar yok kuralı).
            c.Add(Grup(L.T("Mağaza")));
            // 2026-11-30 inceleme (fikir 12:06 #7): satır + ayrı soluk açıklama yerine Ayarlar'ın "Nasıl oynanır" kalıbı: tek düğme,
            // açıklama alt satırda ve dokunma alanının içinde.
            c.Add(Dugme(L.T("Tüy dükkânı · Reklamsız") + "  ›", DukkanAc, null, L.T("Tüy paketleri, reklamsız sürüm, satın alımları geri yükle")));
            c.Add(Bosluk(24));
        }

        // 2026-11-29 (fikir 17:06 #2, #7): Profil geçiş listeleri bir kez kurulur (GelisimEkran G_* kalıbı; dokunuşta liste ayrılmaz).
        static int pGorRalli = -1, pGorSmac = -1, pGorWins = -1; static string pGorSonMac;
        static HashSet<string> pGorBasarim;
        static void BasarimYeni(VisualElement r)
        {
            var ik = r.childCount > 0 ? r[0] : null; if (ik == null) return;
            ik.style.scale = new Scale(new Vector2(.9f, .9f));
            ik.schedule.Execute(() => { ProfilGecis(ik, P_SCALE, P_T20); ik.style.scale = new Scale(Vector2.one); }).StartingIn(16);
            ProfilYeniCizgi(r);
        }
        static readonly List<StylePropertyName> P_OPAK = new List<StylePropertyName> { new StylePropertyName("opacity") },
            P_SCALE = new List<StylePropertyName> { new StylePropertyName("scale") },
            P_CIZGI = new List<StylePropertyName> { new StylePropertyName("width"), new StylePropertyName("opacity") };
        static readonly List<TimeValue> P_T15 = new List<TimeValue> { new TimeValue(.15f, TimeUnit.Second) },
            P_T20 = new List<TimeValue> { new TimeValue(.2f, TimeUnit.Second) }, P_T35 = new List<TimeValue> { new TimeValue(.35f, TimeUnit.Second) };
        static readonly List<EasingFunction> P_CIK = new List<EasingFunction> { new EasingFunction(EasingMode.EaseOut) };
        static void ProfilGecis(VisualElement v, List<StylePropertyName> ozellik, List<TimeValue> sure) { v.style.transitionProperty = ozellik; v.style.transitionDuration = sure; v.style.transitionTimingFunction = P_CIK; }
        static void ProfilYeniCizgi(VisualElement b)
        {
            if (Ayar.reduce) return;
            var c = new VisualElement(); c.AddToClassList("profil-yeni-cizgi"); c.pickingMode = PickingMode.Ignore; c.style.width = Length.Percent(0); b.Add(c);
            c.schedule.Execute(() => { ProfilGecis(c, P_CIZGI, P_T35); c.style.width = Length.Percent(100); }).StartingIn(16);
            c.schedule.Execute(() => c.style.opacity = 0f).StartingIn(1100);
            c.schedule.Execute(() => c.RemoveFromHierarchy()).StartingIn(1600);
        }
        void Deger(VisualElement iz, string ad, string deger)
        {
            var k = Kart("deger-kart"); k.Add(Yazi(deger, 24, "deger")); k.Add(Yazi(ad, 12, "soluk")); Erisim.Etiket(k, ad + ", " + deger, "metin"); iz.Add(k);
        }

        void BasarimSatir(VisualElement c, string id, string ad)
        {
            bool var_ = Basarim.Var(id); var r = Satir("basarim"); if (!var_) r.AddToClassList("kilitli"); c.Add(r);
            // 2026-11-21 inceleme (#2): kazanılan altın (§8.1 ödül rengi, kupa rafı ve mühürle aynı); turuncu birincil eylemin.
            r.Add(Ikon(var_ ? Ikonlar.Tik : Ikonlar.Kilit, 20, var_ ? ALTIN : SOLUK));
            // 2026-11-23 inceleme (fikir 07:06 #1, #2): satır sonundaki 12 pt "Kazanıldı/Henüz değil" kalktı (Kariyer yıldızları 21 Kas
            // kalıbı; durum ikon şekliyle + kilitli soluklaşmayla okunuyor). Yerine kilitli ve sayılabilir başarımda "14/20": "ne kadar
            // kaldı" bir maç daha oynatır. Sayılamayanda sağ sütun boş. Erişim etiketi durumu söylemeye devam eder.
            { var adl = Yazi(ad, 16, "esnek-yatay"); SozcukSigdir(adl); r.Add(adl); } string d = L.T(var_ ? "Kazanıldı" : "Henüz değil");   // 2026-12-24 ×2 320: "Antrenmanın" 191>187
            int n, e;
            // 2026-11-28 inceleme (fikir 22:06 #1): sayının altında 3 pt limon çubuk (Clash Royale/Brawl Stars görev satırı kalıbı;
            // limon = ilerleme rengi, §8). Sayı yazısı kalır: renk tek başına anlam taşımaz. Satır yüksekliği değişmez.
            if (!var_ && BasarimIlerleme(id, out n, out e))
            {
                string ie = n + "/" + e; var ik = new VisualElement(); ik.pickingMode = PickingMode.Ignore; ik.style.alignItems = Align.FlexEnd; ik.style.flexShrink = 0;   // 2026-12-24 ×2: "27/30" sütun daralıp "27/ 30" bölünüyordu
                { var iey = Yazi(ie, 12, "soluk"); iey.style.whiteSpace = WhiteSpace.NoWrap; ik.Add(iey); } var cb = Cubuk(n / (float)e, LIMON, 3); cb.style.width = 36; cb.style.marginTop = 4; ik.Add(cb);
                r.Add(ik); d = L.T("Kilitli") + ", " + ie;
            }
            string ip = null; for (int i = 0; i < BASARIM_IPUCU.GetLength(0); i++) if (BASARIM_IPUCU[i, 0] == id) ip = L.T(BASARIM_IPUCU[i, 1]);
            if (var_ || ip == null) { Erisim.Etiket(r, ad + ", " + d, "metin"); return; }
            // Tek Label, kapalı gelir; dokunuş yalnız görünürlüğü çevirir (sayfa yeniden kurulmaz).
            var iy = Yazi(ip, 12, "ipucu"); iy.pickingMode = PickingMode.Ignore; iy.style.marginTop = 0; iy.style.marginBottom = 8; iy.style.display = DisplayStyle.None; c.Add(iy);
            r.AddToClassList("basilir"); r.AddManipulator(new Clickable(() => { Tik(); bool ac = iy.style.display == DisplayStyle.None; iy.style.display = ac ? DisplayStyle.Flex : DisplayStyle.None; Erisim.Etiket(r, ad + ", " + d + (ac ? ", " + ip : ", " + L.T("dokun, nasıl alınır")), "dugme"); }));
            Erisim.Etiket(r, ad + ", " + d + ", " + L.T("dokun, nasıl alınır"), "dugme");
        }

        // Kilitli başarımın sayılabilir ilerlemesi (2026-11-23, fikir 07:06 #1). Yalnız verisi başarımın koşuluyla birebir olanlar:
        // USTA6 sayılmaz (p.Usta zorluk ayırmaz; "6/6 Kilitli" yanıltırdı). Eşiğe ulaşmış ama verilmemiş (eski kayıt) satırda sayı
        // yazmak çelişki olurdu: o zaman false.
        static bool BasarimIlerleme(string id, out int n, out int e)
        {
            n = 0; e = 0;
            if (id == Basarim.RALLI20) { n = Ayar.bestRally; e = 20; }
            else if (id == Basarim.EFSANE) { int sv, k, g; Ayar.gear.OyuncuSv(out sv, out k, out g); n = sv; e = 30; }
            else if (id == Basarim.ANTRENOR) { n = Ayar.ilerleme.AntrenmanYildiz; e = Basarim.ANTRENOR_YILDIZ; }
            // 2026-11-28 inceleme (fikir 22:06 #1): ilerlemesi olmayan başarımlar "en yakın 3"te −1 alıp veri sırasına düşüyordu.
            // İkisi koşulla birebir: imza sayacı (GameRoot ImzaOkuSay ile aynı eşik) ve tur finali = o turun BASAMAK (6) basamağı sırayla
            // kazanılır, final son basamak (fikir "/8" diyordu; veri 6). Kilitli turda sayı yok (0/6 "başladın" gibi okunurdu).
            else if (id == Basarim.IMZA_OKUR) { n = Ayar.ilerleme.ImzaOkunan; e = Basarim.IMZA_OKUR_HEDEF; }
            else if (id.StartsWith("bs_tur_"))
            {
                int no; if (!int.TryParse(id.Substring(7), out no) || no < 2) return false;
                int t = no - 1; var p = Ayar.ilerleme; if (t >= KariyerVeri.Turlar.Length || !p.TurAcik(t)) return false;
                e = KariyerVeri.BASAMAK; for (int b = 0; b < e; b++) if (p.Kazanildi(KariyerVeri.Global(t, b))) n++;
            }
            else return false;
            if (n < 0) n = 0;
            return n < e;
        }
        const string KUPA_GOR = "tuytop_kupa_gor";
        // Yeni kupa inişi (2026-11-13 #4): yukarıdan 22 px, saydamdan; .5 sn geri yaylanan eğri. Satır içi stil sonra temizlenir
        // ki :active küçülmesi ve soluk sınıfı bozulmasın (AnaEkran.KademeliAc kalıbı).
        void KupaIndir(VisualElement v)
        {
            v.style.opacity = 0f; v.style.translate = new Translate(0, -22, 0);
            v.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("opacity"), new StylePropertyName("translate") };
            v.style.transitionDuration = new List<TimeValue> { new TimeValue(.3f, TimeUnit.Second), new TimeValue(.5f, TimeUnit.Second) };
            v.style.transitionTimingFunction = new List<EasingFunction> { new EasingFunction(EasingMode.EaseOut), new EasingFunction(EasingMode.EaseOutBack) };
            v.schedule.Execute(() => { v.style.opacity = 1f; v.style.translate = new Translate(0, 0, 0); Kalite.Hareket(); }).StartingIn(180);
            v.schedule.Execute(() => { v.style.opacity = StyleKeyword.Null; v.style.translate = StyleKeyword.Null; v.style.transitionProperty = StyleKeyword.Null; v.style.transitionDuration = StyleKeyword.Null; v.style.transitionTimingFunction = StyleKeyword.Null; }).StartingIn(760);
        }
    }
}
