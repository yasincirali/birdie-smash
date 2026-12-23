// Antrenman sayfası, görev kartı, Günün maçı kartı ve Usta yolu kartı (komple-oyun tasarımı §3.5–3.6, §3.2; adım 7–9,
// 2026-10-26). Hepsi Oyna sekmesinden açılır; Usta kartı Kariyer haritasında Tur 4 sekmesinin altında da durur.
// Antrenman (tam sayfa): en üstte Temel ders (15 adımlı etkileşimli antrenman, eski "Tam antrenman" kartı: davranışı aynı,
// root.Antrenman), altında görev satırları (2026-10-30: 21 görev, üç saha grubunda; satırda son 5 oturumun çizgisi). Satırda görevin adı, ne öğrettiği, üç yıldızı (dolu/çerçeve) ve "2/3" yazısı:
// yıldız yalnız simgeyle okunmaz (HIG renk körlüğü). Satıra dokunmak görev kartını (alt sayfa) açar: nasıl yapılır, üç
// yıldızın eşiği sayıyla, ödül kuralı ("yalnız yeni yıldız") ve Başla.
// Günün maçı kartı: rakip (renk noktası + adı + tarzı), değiştirici (adı ve tek cümlelik kuralı), saha, uzunluk, ödülün
// durumu. Kural metni açık: "Seri yok, kaçırırsan bir şey kaybetmezsin." Geri sayım, saat, "son şans" yazısı yok.
// Usta yolu kartı: kilitliyken nedeni ("<son tur> finalini kazan"), açıkken sıradaki basamak (yer, rakip, uzunluk, final
// mi) ve geçilen basamak sayısı. Usta zorluk açıkça yazılır ("koşmak da sende").
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        string kartDril;

        // EkranTuru için (2026-10-26, r13): açık sayfayı en alta kaydır (antrenmanın altındaki aldatıcı vuruş listesi görünsün).
        public void SayfaSonaKaydir() { var sv = sayfa != null ? sayfa.Q<ScrollView>() : null; if (sv != null) sv.verticalScroller.value = sv.verticalScroller.highValue; }
        public void AntrenmanAc() { var once = gez.sekme; if (gez.sekme != Sekme.Oyna) gez.SekmeSec(Sekme.Oyna); gez.Ac(Gezinti.ANTRENMAN); Uygula(once, true); }
        public void DrilKartAc(string id) { var once = gez.sekme; kartDril = id; gez.Ac(Gezinti.DRIL); Uygula(once, true); }
        public void GunlukAc() { var once = gez.sekme; gez.Ac(Gezinti.GUNLUK); Uygula(once, true); }

        // 2026-11-06 13:40 turu (fikir 2, oyuncu gözü YAP; defter "Antrenman: önce oyna, sonra çalış"): üstte iki giriş yan yana
        // (Sonsuz ralli + rekor, Temel ders), altında "Görevler ★ n/63" ve üç saha sekmesi; yalnız seçili sahanın görevleri (21 → 7
        // satır). Son seçilen saha tuytop_antrenman_saha'da (cihaz tercihi). Görev öneren yerler (maç sonu, Dril.Oner) AntrenmanGrup
        // ile doğru sahayı açar. Eski 3 satırlık açıklama paragrafı kalktı: aynı kural görev kartında ("{0} top · skor yok", ödül satırı).
        const string SAHA_ANAHTAR = "tuytop_antrenman_saha";
        int antSaha = -1;
        public void AntrenmanGrup(string grup) { int g = System.Array.IndexOf(Dril.GRUP, grup); if (g >= 0) { antSaha = g; PlayerPrefs.SetInt(SAHA_ANAHTAR, g); } }
        void AntrenmanKur(VisualElement p)
        {
            SayfaBasi(p, "Antrenman");
            var sv = Kaydirma(p); sv.AddToClassList("govde-kaydir"); var c = sv.contentContainer; c.AddToClassList("sekme-icerik");
            var pr = Ayar.ilerleme;
            // 2026-12-22 Konsept 03 faz 1 (konsept 02 "Antrenman" / "Sonsuz ralli"): tepede görsel bant; ilk giriş Sonsuz ralli.
            { var bnt = GorselBant("k3_arena", L.T("Teknik"), L.T("Antrenman"), L.T("{0}/{1} yıldız", pr.AntrenmanYildiz, Dril.ToplamYildiz), Ikonlar.SekmeRaket, true); c.Add(bnt); }   // 2026-12-22 Konsept 03 bitiş: Sonsuz ralli kendi sayfasında; bu bant Antrenman'ın, bantta senin karakterin
            VurusSecim(c);   // 2026-12-22 Konsept 03 bitiş (plan "Antrenman: Smaç · Drop · Slice · Clear seçimi"): dört vuruşun dersi
            if (antSaha < 0) antSaha = Mathf.Clamp(PlayerPrefs.GetInt(SAHA_ANAHTAR, 0), 0, Dril.GRUP.Length - 1);
            // Üstte iki giriş: Sonsuz ralli (ödülsüz, yalnız rekor) ve Temel ders (durumu: bitti ya da 15 adım). Büyük yazıda alt alta.
            var ust = Satir("ant-cift"); c.Add(ust);
            // 2026-11-28: "Nasıl oynanır" yalnız Ayarlar'ın içindeydi; öğrenme yeri Antrenman, giriş burada da (ikincil, küçük).
            var nas = GitSatir(L.T("Nasıl oynanır"), null, () => SayfaAc(Gezinti.NASIL)); nas.style.marginBottom = 8; c.Insert(c.IndexOf(ust), nas);
            int rk = GameRoot.SonsuzRekor;
            var sk = Dugme(L.T("Sonsuz ralli"), () => root.SonsuzOyna(), "ikincil-kart", rk > 0 ? L.T("Rekorun {0} vuruş", rk) : L.T("Kaçırana kadar, her 5 vuruşta hızlanır")); ust.Add(sk);
            { var ska = sk.Q<Label>(className: "dugme-alt"); if (ska != null) ska.AddToClassList("sonsuz-alt"); }
            // 2026-11-29 (yasin: "burayı tek rallinin yanında sonsuz devam eden bir antrenman da yapabiliriz. Sayı sayılmaz sadece
            // vuruşlara odaklanılır. Bu sonsuz serbest antrenman halfcourt da full courtta olabilmeli"): Sonsuz rallinin yanında aynı
            // ağırlıkta ikinci kart (aynı Dugme + ikincil-kart; .ant-cift satırı büyük yazıda alt alta iner). Alt yazı sabit: rekor
            // yok. Aşağıdaki zorluk ve Yarım saha çipleri iki kart için ortak (Core/Sonsuz.SerbestTanim).
            ust.Add(Dugme(L.T("Serbest antrenman"), () => root.SerbestOyna(), "ikincil-kart", L.T("Sayı yok, top hiç bitmez")));
            // 2026-11-27 (yasin: "sonsuz antrenmanda rakip zorluğunu seçebilelim"): kartın hemen altında dört çip, Oyna'daki zorluk
            // satırının adlarıyla. Rekor zorluk başına (Core/Sonsuz.AnahtarZ); kart seçilen zorluğun rekorunu yazar. Maç zorluğu
            // (Ayar.zorluk) değişmez.
            // 2026-11-28 (yasin: "endlesta sadece halfcourt antrenman modu da olmalı precision ı artırır"): yarım saha (sol koridor,
            // iki tarafta), rekor ayrı tutulur.
            // 2026-11-28 inceleme (fikir 07:06 #3, #4): çip dokunuşu Degisti(true) ile bütün alt sayfayı (~40 öğe) kuruyor, Oyna ve
            // Kariyer'i de kirletiyordu; ikisi bu seçimi okumuyor ve çip yeniden doğunca basılma hâli görünmeden kayboluyordu. Artık
            // çiplerin seçili hâli (CipDurum), erişim adları ve kartın rekor satırı yerinde yazılır, .12 sn opaklıkla (azaltta yok).
            // "Tam saha" çipi kalktı: ikili seçim tek aç/kapa çipi (HIG toggle, §7.3 öğe bütçesi).
            // 2026-12-04 inceleme (fikir 17:09 #1; ui-ux-pro UX #54 görünür etiket): çipler başlıksızdı, yalnız Sonsuz ralliye ait
            // sanılıyordu ve VoiceOver "Sonsuz ralli, …" okuyordu; Serbest antrenmanı da etkilediği görünmüyordu. Kariyer'deki
            // Grup("Zorluk") kalıbıyla başlık; erişim adı iki kartı kapsar, rekor Sonsuz'a ait olduğu için adıyla okunur.
            c.Add(Grup(L.T("Rakip zorluğu")));
            var sz = Satir(); sz.AddToClassList("cip-sarar"); c.Add(sz);
            var zc = new VisualElement[4]; VisualElement yc = null;
            System.Action yaz = () =>
            {
                for (int i = 0; i < 4; i++)
                {
                    int r = GameRoot.SonsuzRekorZ(i); CipDurum(zc[i], Sonsuz.zorluk == i);
                    var eb = zc[i].userData as ErisimBilgi; if (eb != null) eb.etiket = L.T("Antrenman rakibi") + ", " + L.T(Ayar.ZORLUK_AD[i]) + (r > 0 ? ", " + L.T("Sonsuz ralli") + ", " + L.T("Rekorun {0} vuruş", r) : "");
                }
                CipDurum(yc, Sonsuz.yarim);
                var ey = yc.userData as ErisimBilgi; if (ey != null) ey.etiket = L.T("Sonsuz ralli") + ", " + L.T("Serbest antrenman") + ", " + L.T("Yarım saha") + ", " + L.T("Topu sol koridorda tut");
            };
            System.Action kartYaz = () =>
            {
                int r = GameRoot.SonsuzRekor; string alt = r > 0 ? L.T("Rekorun {0} vuruş", r) : L.T("Kaçırana kadar, her 5 vuruşta hızlanır");
                var al = sk.Q<Label>(className: "dugme-alt"); if (al != null) al.text = alt;
                var eb = sk.userData as ErisimBilgi; if (eb != null) eb.etiket = L.T("Sonsuz ralli") + ", " + alt;
                if (!Ayar.reduce && al != null) { al.AddToClassList("koz-solgun"); al.schedule.Execute(() => al.RemoveFromClassList("koz-solgun")).StartingIn(16); }
            };
            for (int i = 0; i < 4; i++)
            {
                int v = i;
                var cp = Cip(L.T(Ayar.ZORLUK_AD[i]), Sonsuz.zorluk == v, () => { if (Sonsuz.zorluk == v) return; GameRoot.SonsuzZorlukSec(v); yaz(); kartYaz(); });
                if (K <= 1.35f) { cp.style.flexGrow = 1f; cp.style.flexBasis = 0f; }
                sz.Add(cp); zc[i] = cp;
            }
            // Ekran turu r306: zorlukların yanında beşinci eşit çip "Yarım saha"yı 39 px'e kesti (TR/EN). Kendi satırında, doğal genişlikte.
            var sy = Satir(); sy.AddToClassList("cip-sarar"); c.Add(sy);
            VisualElement izc = null, snc = null;
            yc = AnahtarCip(Cip(L.T("Yarım saha"), Sonsuz.yarim, () => { GameRoot.SonsuzYarimSec(!Sonsuz.yarim); yaz(); kartYaz(); snc.style.display = Sonsuz.yarim ? DisplayStyle.Flex : DisplayStyle.None; }));
            sy.Add(yc); yaz();
            // 2026-11-30 (yasin: "antrenman kısmında istenirse topu takip eden çizgi kaldırılabilsin; halfcourtta sınır belirten çizgiler
            // kaldırılabilir olmalı"): aynı satırda iki aç/kapa çipi, varsayılan açık. Seçili = çiziliyor. Top izi bütün antrenmanlarda,
            // saha sınırı Sonsuz ralli ve Serbest antrenmanın yarım saha bandında geçerli (GameRoot.antIz / antSinir).
            // 2026-12-03 inceleme (fikir 02:05 #1–#2): üç çip de aç/kapa (AnahtarCip: sarı yok, beyaz ✓); sarı yalnız zorlukta kaldı.
            // Saha sınırı bandı yalnız yarım sahada çiziliyor (Dril.DrilAlan, Fx): tam sahada çip hiçbir şeyi değiştirmeden seçili
            // duruyordu. Yalnız Yarım saha açıkken görünür (§7 kademeli açma); tercih değeri korunur.
            izc = AnahtarCip(Cip(L.T("Top izi"), GameRoot.antIz, () => { GameRoot.AntIzSec(!GameRoot.antIz); CipDurum(izc, GameRoot.antIz); }));
            snc = AnahtarCip(Cip(L.T("Saha sınırı"), GameRoot.antSinir, () => { GameRoot.AntSinirSec(!GameRoot.antSinir); CipDurum(snc, GameRoot.antSinir); }));
            snc.style.display = Sonsuz.yarim ? DisplayStyle.Flex : DisplayStyle.None;
            sy.Add(izc); sy.Add(snc);
            // 2026-11-26 inceleme (fikir 17:06 #6, §7.2; Badminton League/Brawl Stars eğitimi bitince ana yüzeyde tutmaz): biten ders
            // Sonsuz ralli ile aynı ağırlıkta kart olarak duruyordu; artık görev listesinin dibinde tek satır, Sonsuz ralli tam genişlik.
            // 2026-11-29: Serbest antrenman kartı Sonsuz rallinin yanına geçince üç kart bir satıra sığmıyordu; Temel ders (yalnız
            // görülmediyse) kendi .ant-cift satırında, iki kartın üstünde (yeni oyuncunun ilk adımı önce; çipler kartlarının dibinde kalır).
            if (!Ayar.antrenman) { var td = Satir("ant-cift"); td.Add(Dugme(L.T("Temel ders"), () => root.Antrenman(), "ikincil-kart", L.T("15 adım, skor yok"))); c.Insert(c.IndexOf(ust), td); }
            // 2026-11-28 inceleme (fikir 17:06 #3, §10.3): sayfa 13/15/20 boylarıyla yedi basamaktaydı; Profil, Arkadaş ve dükkân gibi
            // 12/14/16/24: etiketler 12, ikincil açıklama 14, görev ipucu 16 (kartın asıl metni), yol adı 16 kalın, Günün maçı rakibi 24.
            var bas = Satir("arali"); c.Add(bas);
            bas.Add(Yazi(L.T("Görevler"), 12, "etiket")); bas.Add(YildizSayac(pr.AntrenmanYildiz, Dril.ToplamYildiz, 14));
            // 2026-11-20 (inceleme, fikir 17:06 #4; §7 ödül bilgisi kararın verildiği yerde): görev ödülü yalnız görev alt sayfasında
            // 12 pt yazıyordu; oyuncu Antrenman'ı Tüy kaynağı olarak görmüyordu (Günün maçı ödülü listede, görevlerinki değil).
            // Bir kez, başlığın altında tek satır; satır başına rozet yok. Değerler Gear'dan, ekonomi aynı.
            var odS = Satir("rakip-satir"); odS.pickingMode = PickingMode.Ignore; c.Add(odS); odS.Add(Ikon(Ikonlar.Tuy, 14, ALTIN));
            var odY = Yazi(L.T("+{0} Tüy, +{1} XP her yeni yıldız", Gear.DRIL_TUY, Gear.DRIL_XP), 12, "soluk"); odY.style.marginLeft = 4; odS.Add(odY);
            Erisim.Etiket(odS, odY.text, "metin");
            // 2026-11-22 inceleme (fikir 07:06 #1/#2): grup çipi bütün sayfayı baştan kuruyordu (~40 öğe) ve kaydırma başa dönüyordu;
            // dipteki Aldatıcı vuruşlara inip grup değiştiren oyuncu yukarı atılıyordu. Artık yalnız görev listesi kabı yenilenir,
            // çiplerin seçili hâli yerinde değişir (Ayarlar PR #129 kalıbı). Liste .12 sn opacity ile belirir (Dolap set süzgeci
            // PR #155 kalıbı); Hareketi azaltta sınıf hiç eklenmez (eklenirse liste bir kare boş kalırdı).
            var seg = Satir("segment"); c.Add(seg);
            var cipler = new VisualElement[Dril.GRUP.Length];
            var liste = new VisualElement();
            for (int g = 0; g < Dril.GRUP.Length; g++)
            {
                int gg = g; int y = 0, n = 0; foreach (var d in Dril.Liste) if (d.grup == Dril.GRUP[g]) { n++; y += pr.DrilYildiz(d.id); }
                var cp = Cip(L.T(Dril.GRUP_AD[g]), antSaha == g, () => { if (antSaha == gg) return; AntrenmanGrup(Dril.GRUP[gg]); AntGrupGoster(cipler, liste, true); }, y + "/" + n * Dril.YILDIZ);
                cp.AddToClassList("segment-cip"); var eb = cp.userData as ErisimBilgi; if (eb != null) eb.rol = "sekme"; seg.Add(cp); cipler[g] = cp;
            }
            c.Add(liste); AntGrupGoster(cipler, liste, false);
            if (Ayar.antrenman) { var td = Dugme(L.T("Temel dersi yeniden oyna") + "  ›", () => root.Antrenman(), "kucuk-dugme"); td.style.alignSelf = Align.FlexStart; td.style.marginTop = 8; c.Add(td); }
            AldatmaBolum(c);   // 2026-10-26 aldatıcı vuruşlar: kilitliler de görünür, ne açtığıyla (Game/UI/AldatmaListe)
            c.Add(Bosluk(24));
        }

        void AntGrupGoster(VisualElement[] cipler, VisualElement liste, bool gecis)
        {
            for (int g = 0; g < cipler.Length; g++)
            {
                bool on = g == antSaha; cipler[g].EnableInClassList("cip--secili", on);
                var eb = cipler[g].userData as ErisimBilgi; if (eb != null) eb.secili = on;
            }
            // İç kap her seferinde yeni: solgun sınıfı doğarken eklenir, kaldırılınca 0→1 belirir. Ekrandaki kaba eklense önce 1→0
            // sönerdi (inceleme ajanı bulgusu). Dış kap geçişsiz, yalnız yer tutar.
            liste.Clear(); var ic = new VisualElement(); ic.AddToClassList("ant-liste");
            if (gecis && !Ayar.reduce) { ic.AddToClassList("koz-solgun"); ic.schedule.Execute(() => ic.RemoveFromClassList("koz-solgun")).StartingIn(16); }
            // 2026-12-01 inceleme (fikir 12:06 #5): sayfada "buraya dokun" diyen öğe yoktu, sıradaki görev yıldızlardan çıkarılıyordu.
            // Seçili sahadaki ilk 3 yıldızsız görev Kariyer'in şimdi düğümüyle aynı işaret (dugum.simdiki) + "Sıradaki" yazısı alır.
            // Birincil sarı düğme eklenmez (iki kartın eşit ağırlığı, yasin 29 Kas).
            bool siraVar = false;
            foreach (var d in Dril.Liste) if (d.grup == Dril.GRUP[antSaha]) { bool sr = !siraVar && Ayar.ilerleme.DrilYildiz(d.id) < 3; siraVar |= sr; ic.Add(DrilSatir(d, sr)); }
            liste.Add(ic);
        }

        VisualElement DrilSatir(DrilTanim d, bool sira = false)
        {
            var pr = Ayar.ilerleme; int y = pr.DrilYildiz(d.id);
            var kart = Kart("dugum"); if (sira) kart.AddToClassList("simdiki"); string id = d.id; kart.AddToClassList("basilir"); kart.AddManipulator(new Clickable(() => { Tik(); DrilKartAc(id); }));
            var r = Satir("basamak-satir"); r.pickingMode = PickingMode.Ignore; kart.Add(r);
            var orta = new VisualElement(); orta.AddToClassList("basamak-orta"); orta.pickingMode = PickingMode.Ignore; r.Add(orta);
            // 2026-11-10 (fikir 02:05 #6, r147): EN büyük yazıda "Behind-the-back" heceden bölünüyordu; en uzun kelime sığmazsa küçülür.
            var dad = Yazi(L.T(d.ad), 16, "kalin"); KelimeSigdir(dad); orta.Add(dad);
            orta.Add(Yazi(L.T(d.ogretir), 14, "soluk"));
            var yr = Satir("rakip-satir"); yr.pickingMode = PickingMode.Ignore; orta.Add(yr); yr.Add(UcYildiz((1 << y) - 1, 16)); var yy = Yazi(y + "/3", 12, "soluk"); yy.style.marginLeft = 4; yr.Add(yy);
            if (sira) { var sy = Yazi(L.T("Sıradaki"), 12, "kalin"); sy.style.marginLeft = 8; yr.Add(sy); }
            // 2026-12-02 inceleme (fikir 12:06 #6): yıldız toplamanın en sık yolu tekrar deneme, o da satır → alt sayfa → "Yeniden
            // oyna" iki dokunuştu. En az bir kez oynanmış görevde satırın sağında 44 pt nötr ▶ (sarı birincil değil, yasin 29 Kas)
            // aynı yoldan doğrudan başlatır; hiç oynanmamış görevde yok (kural ve öğretilen hareket alt sayfada bir kez okunur).
            // Satır gövdesi alt sayfayı açmaya devam eder; iç Clickable basışı tüketir, satırınki tetiklenmez.
            if (y > 0)
            {
                var oy = new VisualElement(); oy.AddToClassList("dugme"); oy.AddToClassList("ikon-dugme"); IkincilYuzey(oy); oy.style.marginLeft = 8; oy.style.flexShrink = 0; oy.style.alignSelf = Align.Center;
                oy.Add(Ikon(Ikonlar.Oyna, 18, Color.white)); oy.AddManipulator(new Clickable(() => { Tik(); root.DrilOyna(id); }));
                Erisim.Etiket(oy, L.T("Yeniden oyna") + ": " + L.T(d.ad), "dugme"); r.Add(oy);
            }
            // 2026-11-27 inceleme (fikir 17:06 #5): "Son N oturum" satırı görev sayfasına indi (DrilKartKur); listede satır ad, öğretir,
            // yıldız (§6.4 alt satır ≤ 2). Asıl ilerleme yıldız, gidişat bir dokunuş ötede.
            // 2026-11-06 13:40: "Yeni/Devam/Tamam" yazısı kalktı (21 satırın hepsinde aynı kelime bilgi taşımıyordu); durum yıldız + "n/3".
            string durum = L.T(y >= 3 ? "Tamam" : y > 0 ? "Devam" : "Yeni");   // yalnız ekran okuyucu için
            Erisim.Etiket(kart, (sira ? L.T("Sıradaki") + ", " : "") + L.T("Görev") + ", " + L.T(d.ad) + ", " + L.T(d.ogretir) + ", " + L.T("{0}/3 yıldız", y) + ", " + durum, "dugme");
            return kart;
        }

        void DrilKartKur()
        {
            var d = Dril.Bul(kartDril); if (d == null) { AltKapat(); return; }
            var pr = Ayar.ilerleme; int y = pr.DrilYildiz(d.id);
            var c = AltSayfaKur(L.T(d.ad));
            // 2026-11-30 inceleme (fikir 17:06 #6): "skor yok" hemen altındaki "12 topta N isabet" eşikleriyle çelişiyordu; etiket kısaldı.
            c.Add(Yazi(L.T("Görev") + " · " + L.T("{0} top", d.top), 12, "etiket"));
            var ip = Yazi(L.T(d.ogretir), 16, "ipucu"); Erisim.Etiket(ip, ip.text, "metin"); c.Add(ip);
            var na = Yazi(L.T(d.nasil), 14); Erisim.Etiket(na, na.text, "metin"); c.Add(na);
            c.Add(Grup(L.T("Yıldızlar")));
            for (int i = 0; i < Dril.YILDIZ; i++) YildizSatir(c, y > i, L.T("12 topta {0} isabet", d.esik[i]));
            // İlerleme: son 5 oturumun isabet yüzdesi yalnız yazıyla (2026-11-06 unslop, öneri artifact'i YAP: her satırdaki 6 px'lik
            // mini çubuklar okunmuyor, her karta süs grafik ekliyordu). Yıldız gibi geri alınmaz bir şey değil, yalnız gidişatı gösterir.
            var gec = pr.DrilGecmis(d.id);
            if (gec.Count > 0)
            {
                string gecYazi = gec.Count > 1 ? L.T("Son {0} oturum: %{1} → %{2}", gec.Count, gec[0], gec[gec.Count - 1]) : L.T("Son oturum: %{0}", gec[0]);
                var gy = Yazi(gecYazi, 12, "soluk"); gy.style.marginTop = 4; Erisim.Etiket(gy, gecYazi, "metin"); c.Add(gy);
            }
            // 2026-11-30 inceleme (fikir 17:06 #6): ödül cümlesi liste başlığında zaten var ("+N Tüy, +N XP her yeni yıldız");
            // burada yalnız yıldızı olan oyuncuya kural kısa hatırlatılır, ilk açılışta tekrar yok.
            if (y >= 1) { var od = Yazi(L.T("Aynı yıldız ikinci kez ödül vermez."), 12, "soluk"); Erisim.Etiket(od, od.text, "metin"); c.Add(od); }
            string id = d.id;
            // 2026-11-30 inceleme (fikir 17:06 #4): üç yıldızlı görevde tek düğme ödülsüz "Yeniden oyna" idi; oyuncuyu aynı sahadaki ilk
            // eksik yıldızlı göreve götüren tek satır (GitSatir). Eksik yoksa satır yok; birincil düğme aynı kalır (pratik hakkı).
            if (y >= 3)
            {
                DrilTanim sira = null; foreach (var o in Dril.Liste) if (o.grup == d.grup && o.id != d.id && pr.DrilYildiz(o.id) < 3) { sira = o; break; }
                if (sira != null) { string sid = sira.id; var gs = GitSatir(L.T("Sıradaki"), L.T(sira.ad), () => { kartDril = sid; AltSayfaYenidenKur(Gezinti.DRIL); }); gs.style.marginTop = 12; c.Add(gs); }
            }
            AltEylem(Dugme(L.T(y > 0 ? "Yeniden oyna" : "Başla"),   // 2026-11-05 unslop: görev adı sayfa başlığında; düğmede tekrarı iki satıra kırıyordu
                 () => { gez.AltKapat(); Uygula(gez.sekme, false); root.DrilOyna(id); }, "dugme--birincil", null, 19));
        }

        // ---- Günün maçı ----
        GunlukMac Bugun() { return Gunluk.Bugun(System.DateTime.Now); }

        void GunlukKartKur()
        {
            var g = Bugun(); var st = Match.STIL[g.stil]; bool alindi = Ayar.ilerleme.GunlukAlindi(g.tarih);
            var c = AltSayfaKur(L.T("Günün maçı"));
            // 2026-12-22 Konsept 03 faz 1 (konsept 02 "Günün maçı"): tepede günün görseli, BUGÜN etiketi, kuralın adı ve saha.
            { var bnt = GorselBant(K3Tur(Mathf.Abs(g.gun) % 8), L.T("Bugün"), L.T(g.deg.ad), L.T(CourtView.SAHA[g.saha].ad), Ikonlar.Gunes, true); bnt.AddToClassList("k3-bant--sayfa"); c.Add(bnt); }
            c.Add(Yazi(L.T("Bugün herkes aynı maçı oynar."), 12, "etiket"));
            var rr = Satir("profil-ust"); c.Add(rr);
            var av = new VisualElement(); av.AddToClassList("avatar"); av.style.backgroundColor = PlayerView.RakipForma(st); RakipAvatarIc(av, st, 30, 22); rr.Add(av);   // 2026-11-22 (fikir 07:06 #3): açılış karesinde FBX çizimi yok
            var ra = new VisualElement(); ra.AddToClassList("esnek-yatay"); rr.Add(ra);
            // 2026-11-10 inceleme (fikir 02:05 #4): saha, uzunluk ve zorluk ayrı satırdı; rakibin tarzıyla aynı satırda (maçın
            // kimliği tek yerde), sayfa altı yazı bloğundan beşe iner, ödül satırı öne çıkar.
            bool usta = g.deg.id == "usta";
            string bilgi = L.T(st.ad) + " · " + L.T(CourtView.SAHA[g.saha].ad) + " · " + SayiSure(g.uzunluk) + " · " + L.T(usta ? "Usta" : Ayar.ZorlukAd);
            ra.Add(Yazi(st.isim, 24, "kalin")); var bl = Yazi(bilgi, 14, "soluk"); bl.style.whiteSpace = WhiteSpace.Normal; ra.Add(bl);
            Erisim.Etiket(rr, L.T("Rakip") + " " + st.isim + ", " + bilgi, "metin");
            var dk = Kart("imza-kart"); c.Add(dk);
            string acik = L.T(g.deg.aciklama);
            dk.Add(Yazi(L.T(g.deg.ad), 16, "kalin")); dk.Add(Yazi(acik, 14, "ipucu"));
            Erisim.Etiket(dk, L.T(g.deg.ad) + ". " + acik, "metin");
            // 2026-12-11 (yasin gece turu: "menülerde tasarıma uymayan öğeler"): ödül cümlesinin tamamı altın renkteydi, tüy simgesi yoktu.
            // Tasarım dili §8: altın yalnız ödül/Tüy için ve hep tüy simgesiyle; uzun paragraf vurgu renginde olmaz (sarı/altın kıtlığı).
            // Ödül kısmı simge + altın kısa satır, kayıp kuralı ipucu renginde ayrı satır.
            VisualElement od; string odM;
            if (alindi) { odM = L.T("Bugünün ödülü alındı. Yarın yenisi."); od = IkonYazi(true, odM, 14, "durum-gecti", SOLUK); }
            else
            {
                string odul = L.T("Kazanınca bir kez +{0} Tüy, +{1} XP", Gunluk.OdulTuy, Gunluk.OdulXp), kayip = L.T("Kaybedersen normal maç ödülünü alırsın, bu ödül bugün açık kalır.");
                odM = odul + ". " + kayip; od = new VisualElement();
                var ors = Satir(null); ors.Add(Ikon(Ikonlar.Tuy, 14, ALTIN)); var oy = Yazi(odul, 14, "altin"); oy.style.marginLeft = 4; oy.style.flexShrink = 1; oy.style.whiteSpace = WhiteSpace.Normal; ors.Add(oy); od.Add(ors);
                od.Add(Yazi(kayip, 14, "ipucu"));
            }
            Erisim.Etiket(od, odM, "metin"); c.Add(od);
            // 2026-11-13 (inceleme 12:05 #6): ayrı "Seri yok." satırı kalktı: olmayan kavramı anlatıyordu; kayıp ödülü ödül satırında.
            // 2026-11-22 inceleme (fikir 07:06 #5, §7.5): düğme sayfa başlığını tekrarlıyordu ("Oyna: Günün maçı"), büyük yazıda iki
            // satıra kırılıyordu (görev düğmesi 5 Kas emsali). Ekran okuyucu bağlamı kaybetmesin diye etiket maçın adını taşır.
            string eyl = L.T(alindi ? "Yeniden oyna" : "Oyna");
            var gd = Dugme(eyl, () => { gez.AltKapat(); Uygula(gez.sekme, false); HareketOnce(root.GunlukOyna); }, "dugme--birincil", null, 19);
            Erisim.Etiket(gd, eyl + ", " + L.T("Günün maçı"), "dugme"); AltEylem(gd);
        }

        // ---- Usta yolu ----
        VisualElement UstaKart()
        {
            var pr = Ayar.ilerleme; bool acik = UstaYolu.Acik(pr);
            var kart = Kart("tur-kart"); if (!acik) kart.AddToClassList("kilitli");
            var bas = Satir("arali"); kart.Add(bas);
            // Usta'da ad aynı; zorluk başlığın yanında küçük etiket (Kariyer'deki zorluk etiketi gibi, yazıyla: yalnız renk değil).
            // 2026-11-19 inceleme (fikir 07:06 #6, §7 öğe bütçesi): zorluk kartta üç kez yazıyordu (başlık, rakip satırı, açıklama).
            // Artık yalnız bu etikette ve her kademede (önceden yalnız Usta'da; rakip satırından kalkınca bilgi kaybolmasın).
            // 2026-11-29 (yasin iPhone ekranı, Oyna'daki Şampiyon yolu kartı): "Pro" etiketi başlığın altına sarıp "Sıradaki" satırının
            // üstüne biniyordu. .satir sarar, ama sarmayan .arali satırının içinde UI Toolkit sarılan satırın yüksekliğini saymıyordu.
            // Başlık + etiket artık sarmaz (ortalı tek satır); yer yetmezse sağdaki sayaç alt satıra iner (bas sarar, kart sütun).
            if (acik) { var bs = Satir(null); bs.style.marginLeft = 0; bs.style.flexWrap = Wrap.NoWrap; bs.style.alignItems = Align.Center; bs.style.marginRight = 8; bs.style.flexShrink = 1; var yt = Yazi(L.T(Ayar.YolAd), 16, "kalin"); yt.style.whiteSpace = WhiteSpace.Normal; yt.style.flexShrink = 1; bs.Add(yt); var ue = Yazi(L.T(Ayar.ZorlukAd), 12, "etiket"); ue.style.marginLeft = 8; ue.style.flexShrink = 0; bs.Add(ue); bas.Add(bs); bas.style.flexWrap = Wrap.Wrap; }   // r321 ×2: etiket daralıp "Medium" bölünüyordu; etiket daralmaz, başlık sarar   // 2026-12-22 (yasin ekranı, Şampiyon yolu): .satir'ın -4 px payı başlığı alttaki satırlardan sola kaydırıyordu
            else bas.Add(Yazi(L.T(Ayar.YolAd), 16, "kalin"));
            // 2026-11-06 (unslop denetimi, öneri artifact'i YAP): altın "0 basamak geçildi" sıfırı başarı gibi gösteriyordu. Sıfırken
            // yazı yok; sonrasında soluk sayaç (ödül anı kariyer kartında, burada yalnız bilgi).
            if (acik && pr.Usta > 0) bas.Add(Yazi(L.T("{0} basamak geçildi", pr.Usta), 12, "soluk"));
            if (!acik)
            {
                // 2026-11-19 inceleme (fikir 07:06 #1): kilit cümlesi "Dünya Finalleri'ni kazan" diyordu; 11 Kas'tan beri kariyer 8 tur
                // ve açılış son turun finali (Ilerleme.UstaAcik). Ad son turdan okunur ki yeni tur eklenince yine doğru kalsın.
                int sn = KariyerVeri.Turlar.Length - 1; string kosul = sn >= 0 ? L.T("{0} finalini kazan", L.T(KariyerVeri.Turlar[sn].ad)) : L.T("Kilitli");
                var kl = Satir("rakip-satir"); kart.Add(kl); kl.Add(Ikon(Ikonlar.Kilit, 18, SOLUK)); var ky = Yazi(kosul, 14, "soluk"); ky.style.marginLeft = 6; kl.Add(ky);
                { var ky2 = Yazi(L.T("Sonu olmayan merdiven. Kaybetmek geri düşürmez."), 14, "soluk"); ky2.style.whiteSpace = WhiteSpace.Normal; kart.Add(ky2); }
                Erisim.Etiket(kart, L.T(Ayar.YolAd) + ", " + L.T("Kilitli") + ", " + kosul, "metin");
                return kart;
            }
            var b = UstaYolu.Basamak(pr.Usta); var st = UstaYolu.Rakip(pr.Usta);
            // 2026-12-03 inceleme (fikir 07:06 #1): final olmayan basamakta finale uzaklık yoktu; 6'lık çevrim Core'da (b.final = n % 6 == 5).
            int finaleKalan = 5 - pr.Usta % 6;
            kart.Add(Yazi(L.T("Sıradaki") + ": " + L.T(b.yer) + (b.final ? " · " + L.T("Final") : " · " + L.T("Finale {0}", finaleKalan)), 16, "kalin"));
            var rk = Satir("rakip-satir"); kart.Add(rk);
            // 2026-11-22 inceleme (fikir 07:06 #4, OYUNCUYU GÖSTER): sıradaki rakip yalnız yazıydı; Kariyer şeridindeki iki yüz (sen +
            // rakip, aynı 30 px daireler) renk noktasının yerine. Rakip portresi durgun karede ısıtılır (RakipAvatarIc).
            var cift = new VisualElement(); cift.AddToClassList("av-cift"); cift.pickingMode = PickingMode.Ignore; rk.Add(cift);
            var ben = new VisualElement(); ben.AddToClassList("serit-av"); ben.style.backgroundColor = Kit.Hex(Ayar.FORMA); BenAvatar(ben, 16); cift.Add(ben);
            var rav = new VisualElement(); rav.AddToClassList("serit-av"); rav.AddToClassList("serit-av--rakip"); rav.style.backgroundColor = PlayerView.RakipForma(st); RakipAvatarIc(rav, st, 16, 13); cift.Add(rav);
            { var rkY = Yazi(L.T("Rakip") + " " + st.isim + " · " + L.T(st.ad) + " · " + L.T("{0} sayı", b.uzunluk), 14, "soluk"); rkY.style.whiteSpace = WhiteSpace.Normal; rkY.style.flexShrink = 1; rkY.style.flexGrow = 1; rk.Add(rkY); }   // 2026-12-24: kutu yazı kadar dardı, yuvarlamada son sözcük alttaki görev satırının üstüne düşüyordu (r950 "5 / sayı"); satırın kalanını kaplar
            // 2026-12-03 inceleme (fikir 07:06 #1): basamak görevi kartta yoktu; kayıpta da yıldız veren tek hedef, oyuncu ne yapacağını
            // bilmeden oynuyordu (geçilen basamağa dönülmez, kaçan yıldız geri gelmez). Kariyer kartının yıldız satırı kalıbı; "Kaybetmek
            // geri düşürmez" satırı göreve bağlandı ("kaybetsen de sayılır"), satır sayısı aynı.
            {
                var gv = Match.GorevBul(UstaYolu.GorevId(pr.Usta)); bool gb = pr.UstaGorevBitti(pr.Usta);
                var gr = Satir("rakip-satir"); kart.Add(gr); gr.Add(Ikon(gb ? Ikonlar.YildizDolu : Ikonlar.YildizBos, 18, gb ? ALTIN : SOLUK));
                string gYazi = L.T("Basamak görevi") + ": " + (gv != null ? L.Cumle(gv.ad) : "-") + (gb ? "" : " · " + L.T("kaybetsen de sayılır"));
                var gy = Yazi(gYazi, 14, "soluk"); gy.style.marginLeft = 6; gy.style.whiteSpace = WhiteSpace.Normal; gy.style.flexShrink = 1; gr.Add(gy);
                Erisim.Etiket(gr, L.T("Yıldız") + ": " + gYazi + ", " + L.T(gb ? "Alındı" : "Henüz değil"), "metin");
            }
            kart.Add(Dugme(L.T("Şampiyon yolunu oyna"), () => root.UstaOyna(), "dugme--birincil", L.T("{0}. basamak", pr.Usta + 1), 16));   // 2026-12-03: kart içi düğme 16 (21 Kas basamağı)
            Erisim.Etiket(kart, L.T(Ayar.YolAd) + ", " + L.T(Ayar.ZorlukAd) + ", " + L.T("{0} basamak geçildi", pr.Usta) + ", " + L.T("Sıradaki") + " " + L.T(b.yer), "metin");
            return kart;
        }

        // Vuruş seçimi (2026-12-22 Konsept 03 bitiş, plan "Antrenman"): Smaç · Drop · Slice · Clear alt çizgili şerit; altında o vuruşun
        // dersindeki tek cümle (görevin kendi "nasıl"ı) ve görev kartını açan düğme. Dril listesi aşağıda olduğu gibi kalır.
        static readonly string[] VURUS_AD = { "Smaç", "Drop", "Slice", "Clear" }, VURUS_DRIL = { "duz_smac", "drop", "aldat", "derin" };
        int vurusSec;
        void VurusSecim(VisualElement c)
        {
            var kap = new VisualElement(); kap.AddToClassList("k3-vurus"); c.Add(kap);
            var seg = Satir("segment"); kap.Add(seg); var cip = new VisualElement[4];
            var nas = Yazi("", 14, "k3-vurus-nasil"); nas.style.whiteSpace = WhiteSpace.Normal; VisualElement dg = null;
            System.Action yaz = null;
            yaz = () =>
            {
                for (int i = 0; i < 4; i++) CipDurum(cip[i], i == vurusSec);
                var dt = Dril.Bul(VURUS_DRIL[vurusSec]); nas.text = dt != null ? L.T(dt.nasil) : "";
                if (dg != null) dg.RemoveFromHierarchy();
                if (dt != null) { string id = dt.id; dg = Dugme(L.T(dt.ad) + "  ›", () => DrilKartAc(id), "kucuk-dugme"); dg.style.alignSelf = Align.FlexStart; dg.style.marginTop = 8; kap.Add(dg); }
            };
            for (int i = 0; i < 4; i++)
            {
                int v = i; cip[i] = Cip(L.T(VURUS_AD[i]), i == vurusSec, () => { if (vurusSec == v) return; vurusSec = v; yaz(); });
                cip[i].AddToClassList("segment-cip"); var eb = cip[i].userData as ErisimBilgi; if (eb != null) eb.rol = "sekme"; seg.Add(cip[i]);
            }
            kap.Add(nas); yaz();
        }
    }
}
