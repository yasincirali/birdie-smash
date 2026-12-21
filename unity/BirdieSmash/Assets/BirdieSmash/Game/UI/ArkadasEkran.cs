// Arkadaş maçı girişi ve oyuncu hareketi seçimi (2026-11-21, yasin TestFlight'ta online arkadaş maçını denedikten sonra:
// "burası default olarak açık gelsin, ve oyuncu hareketleri en baştan assisted semi-assisted ve pro olacak şekilde seçilebilsin,
// arkadaşını ekleyebilsin, oyunda mı görebilsin, oyundaysa ona oynama isteği gönderebilsin. oyna sayfasındaki buton da ilgi
// çekici olsun").
//   · Oyna kartı (OnlineKart): kutucuklardan ayrı, tam genişlikte cam kart. Solda senin portren (limon halka) ile rakip yuvası
//     (orkide halka) yan yana: "sen ve biri" okunur, renk palet rolüyle aynı (limon = sen, orkide = rakip; §8). Turuncu yok: tek
//     birincil eylem büyük Oyna kalır (§7.2). Basınca .97 ölçek, büyük Oyna ile aynı dil.
//   · Arkadaş sayfası (ArkadasKur): Game Center arkadaş listesi, her satırda "Davet et" (alıcısı seçili Apple eşleştirme sayfası;
//     davetin gittiği, kabul ya da reddedildiği orada görünür), üstte "Arkadaş ekle" (Apple'ın arkadaşlık isteği sayfası) ve
//     "Rastgele rakip bul". Game Center arkadaşın o an oyunda olup olmadığını vermez (API'de çevrimiçi durumu yok); sayfa bunu
//     tek cümleyle söyler, uydurma "çevrimiçi" işareti yok. Gerçek çevrimiçi durumu sunuculu aşamada (UGS Lobby) gelir.
//   · Hareket seçimi (HareketSecKur): bir kez, ilk Oyna'dan (ya da ilk arkadaş maçından) önce. Üç kart: Yardımlı · Yarı yardımlı ·
//     Pro (Ayar.hareket 0/1/2, anahtar tuytop_hareket aynı). Seçili olan bugünkü ayar (yeni oyuncuda Yardımlı); "Bununla başla"
//     seçimi kaydedip bekleyen eylemi sürdürür. Sonradan Ayarlar › Oyuncu hareketi. Kayıt tuytop_hareket_secildi.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        const string HAREKET_SECILDI = "tuytop_hareket_secildi";
        System.Action hareketSonra; int hareketSecim = -1;
        readonly List<VisualElement> hareketKart = new List<VisualElement>(), hareketTik = new List<VisualElement>();

        // Eylemden önce bir kez hareket sorulur; sorulduysa eylem hemen çalışır.
        // 2026-12-14 (yasin: "Bu ekidklerim hepsini düzeltelim"; profil değerlendirmesi B2): soru ilk vuruştan önce geliyordu,
        // oyuncu "Yardımlı / Yarı yardımlı / Pro"nun ne demek olduğunu bilmeden seçiyordu. İlk açılışta (ders görülmedi) sorulmaz:
        // ders ve 5 sayılık ilk maç varsayılan Yardımlı'yla (Ayar.hareket 0) oynanır. Soru ilk maçtan sonraki ilk Oyna'da gelir ve
        // giriş cümlesi oyuncunun az önce ne oynadığını söyler (HareketSecKur). Bayrak (tuytop_hareket_secildi) aynı.
        void HareketOnce(System.Action devam)
        {
            if (PlayerPrefs.GetInt(HAREKET_SECILDI, 0) == 1 || !Ayar.antrenman) { devam(); return; }
            hareketSonra = devam; hareketSecim = Mathf.Clamp(Ayar.hareket, 0, 2);
            var once = gez.sekme; gez.Ac(Gezinti.HAREKET); Uygula(once, true);
        }

        // EkranTuru için: sayfayı eylemsiz açar (bayrağa dokunmaz).
        public void HareketSecAc() { hareketSonra = null; hareketSecim = Mathf.Clamp(Ayar.hareket, 0, 2); var once = gez.sekme; gez.Ac(Gezinti.HAREKET); Uygula(once, true); }

        // 2026-11-21 inceleme (fikir 22:06 #5): adın yanındaki "Yeni başlayan için" alt yazısı kalktı. ×2'de sarılıp kart başına üç
        // katman, ilk açılışta dokuz parça okutuyordu; ad + tek cümle Ayarlar'daki çip + cümleyle aynı dil. Fikirdeki "Önerilen"
        // rozeti alınmadı (rozet yok kuralı): öneri, Yardımlı'nın varsayılan seçili gelmesiyle zaten görünür.
        // 2026-12-05 inceleme (fikir 02:09 #7): giriş ve Yarı yardımlı açıklaması üçer satırdı; ×2'de "Bununla başla" aşağı itiliyordu.
        void HareketSecKur()
        {
            var c = AltSayfaKur(L.T("Nasıl oynamak istersin?"));
            bool oynadi = Ayar.antrenman && (Ayar.wins > 0 || (Ayar.ilerleme != null && Ayar.ilerleme.Mac > 0));   // 2026-12-14 (B2): ilk maçtan sonra soruluyor
            var g = Yazi(oynadi ? L.T("İlk maçında koşu otomatikti (Yardımlı). İstersen koşuyu sen yönet; Ayarlar'dan değişir.") : L.T("Vuruşlar hep senin. Koşuyu kime bırakacağını seç; Ayarlar'dan değişir."), 13, "etiket");
            g.style.whiteSpace = WhiteSpace.Normal; c.Add(g);
            hareketKart.Clear(); hareketTik.Clear();
            for (int i = 0; i < 3; i++)
            {
                int ii = i; bool on = hareketSecim == i;
                var k = Kart("hareket-kart"); k.AddToClassList("dugme"); if (on) k.AddToClassList("secili");
                var ust = Satir("rakip-satir"); ust.pickingMode = PickingMode.Ignore; k.Add(ust);
                { var ik = Ikon(Ikonlar.Tik, 14, TURUNCU); ik.AddToClassList("hareket-tik"); ik.style.marginRight = 4; ust.Add(ik); hareketTik.Add(ik); }
                ust.Add(Yazi(L.T(Ayar.HAREKET_AD[i]), 17, "kalin"));
                var ac = Yazi(L.T(HAREKET_ACIK[i]), 13, "ipucu"); ac.style.whiteSpace = WhiteSpace.Normal; ac.pickingMode = PickingMode.Ignore; k.Add(ac);
                k.AddManipulator(new Clickable(() => { HareketSecGoster(ii); Tik(); }));
                Erisim.Etiket(k, L.T(Ayar.HAREKET_AD[i]) + ". " + L.T(HAREKET_ACIK[i]), "dugme", on);
                c.Add(k); hareketKart.Add(k);
            }
            AltEylem(Dugme(L.T("Bununla başla"), HareketOnayla, "dugme--birincil", null, 19));
        }
        // 2026-12-05 inceleme (fikir 12:09 #1, #5): ✓ koyu lacivertti, mavi kartta ~2,1:1 okunmuyordu; seçili kenarla aynı sarı (~4,9:1).
        // ✓ artık hep yerinde, görünürlüğü .secili sınıfından opaklık + ölçekle geçer (uss .hareket-tik); üç başlık aynı hizada durur
        // ve dokunuşta satır içi stil yazılmaz.
        // Kart dokunuşu sayfayı baştan kurmaz (OyuncuSec ile aynı): yalnız seçili sınıf ve ✓ yer değiştirir.
        void HareketSecGoster(int i)
        {
            for (int j = 0; j < hareketKart.Count; j++)
            {
                bool on = j == i; var k = hareketKart[j]; if (on) k.AddToClassList("secili"); else k.RemoveFromClassList("secili");
                var b = k.userData as ErisimBilgi; if (b != null) b.secili = on;
            }
            hareketSecim = i;
        }
        // Tutamakla kapatmak eylemi iptal eder ve hiçbir şeyi kaydetmez: sayfa sonraki Oyna'da yine gelir.
        public void HareketOnayla()
        {
            if (hareketSecim >= 0) Ayar.hareket = hareketSecim;
            PlayerPrefs.SetInt(HAREKET_SECILDI, 1); Ayar.KaydetSonra();
            var devam = hareketSonra; hareketSonra = null;
            var once = gez.sekme; gez.AltKapat(); Uygula(once, true);
            if (devam != null) devam();
        }

        // ---- Oyna sayfasındaki arkadaş maçı kartı ----
        VisualElement OnlineKart()
        {
            var d = new VisualElement(); d.AddToClassList("online-kart"); d.AddToClassList("dugme");
            var ik = new VisualElement(); ik.AddToClassList("online-yuzler"); ik.pickingMode = PickingMode.Ignore; d.Add(ik);
            var ben = new VisualElement(); ben.AddToClassList("avatar"); ben.AddToClassList("online-ben"); ben.pickingMode = PickingMode.Ignore; BenAvatar(ben, 22); ik.Add(ben);
            var o = new VisualElement(); o.AddToClassList("online-o"); o.pickingMode = PickingMode.Ignore; o.Add(Ikon(Ikonlar.Arkadas, 22, RAKIP)); ik.Add(o);
            var yz = new VisualElement(); yz.AddToClassList("online-yazilar"); yz.pickingMode = PickingMode.Ignore; d.Add(yz);
            yz.Add(Baslik(L.T("Çevrimiçi"), Px(22, 20), "online-baslik"));
            var alt = Yazi(L.T("Dereceli maç, oda kodu, arkadaşlar"), 13, "online-alt"); alt.style.whiteSpace = WhiteSpace.Normal; yz.Add(alt);
            var ok = new VisualElement(); ok.AddToClassList("online-ok"); ok.pickingMode = PickingMode.Ignore; ok.Add(Ikon(Ikonlar.Ileri, 16, RAKIP)); d.Add(ok);
            d.AddManipulator(new Clickable(() => { Tik(); HareketOnce(ArkadasAc); }));
            OnlineNabiz(o);
            Erisim.Etiket(d, L.T("Çevrimiçi") + ", " + L.T("Dereceli maç, oda kodu, arkadaşlar"), "dugme");
            return d;
        }

        // 2026-11-21 inceleme (fikir 22:06 #6): kart tamamen durağandı, büyük Oyna'nın altında gözden kaçabiliyordu (yasin "buton
        // da ilgi çekici olsun"). Oturumda bir kez, giriş hareketi bittikten sonra rakip yuvası iki yumuşak nabız atar ("burada
        // biri bekliyor"); döngü yok, birincil Oyna'yla yarışmaz. Yalnız sınıf değişir (USS geçişi), karede stil yazımı yok.
        // Hareketi azaltta hiç başlamaz.
        static bool onlineNabizOldu;
        void OnlineNabiz(VisualElement o)
        {
            if (onlineNabizOldu || Ayar.reduce) return; int n = 0;
            o.schedule.Execute(() => { onlineNabizOldu = true; o.ToggleInClassList("online-o--nabiz"); n++; }).StartingIn(600).Every(320).Until(() => n >= 4 || o.panel == null);
        }

        // ---- Arkadaş sayfası ----
        public void ArkadasAc()
        {
            if (Online.ArkadasDurum != Online.ARK_YUKLENIYOR) Online.ArkadasYukle();   // her açılışta yenile (yeni eklenen arkadaş, verilen izin)
            if (!ugsListeYukleniyor) { ugsListe = null; ugsListeYok = false; }   // sıralama her açılışta tazelenir
            var once = gez.sekme; gez.Ac(Gezinti.ARKADAS); Uygula(once, true);
        }
        int arkGorulen = -1; VisualElement arkListe;
        // 2026-11-28 (yasin: "arkadaşla oyna kısmını daha generic bir isimle değiştirelim ve buranın tasarımını düzeltelim; arkadaş
        // ekleme, lobby kurma, ranka göre oynama kısımları anlaşılır olmalı"): sayfa "Çevrimiçi" oldu ve üç işi tek kaydırmada üst
        // üste diziyordu (Game Center listesi, dereceli, kodlu oda, altta dördüncü bir "rastgele"). Şimdi üstte üç segment, her biri
        // tek iş ve tek birincil alt eylem (§7.1–7.2): Dereceli (lig kartı + sıralama, "Rakip bul"), Oda (kod gir, "Oda kur"),
        // Arkadaşlar (Game Center listesi + davet, "Arkadaş ekle"). Segment değişince sayfa yeniden kurulur (küçük sayfa, kaydırma
        // başa döner; her sekme kendi işi). UGS yoksa (bayrak kapalı) segment çizilmez, yalnız Arkadaşlar.
        static int onlineSekme; VisualElement onlineAlt;
        public void OnlineSekmeAc(int i) { onlineSekme = Mathf.Clamp(i, 0, 2); if (gez.Ust == Gezinti.ARKADAS) ArkadasKur(); }   // EkranTuru
        static readonly string[] ONLINE_SEKME = { "Dereceli", "Oda", "Arkadaşlar" };
        void ArkadasKur()
        {
            var c = AltSayfaKur(L.T("Çevrimiçi"));
            if (!Ugs.Bayrak) onlineSekme = 2;
            else
            {
                // 2026-12-03 (yasin: "online kısım kritik, güzel gözükmeli"; öneri sayfası 4QAdSsZvzRWJy8AcNncUaC, "geliştirmelerini
                // tamamla"): üç sekme ince alt çizgiyle koyu sayfada kayboluyordu. Normal yazıda zorluk seçicisiyle aynı cam kapsül
                // (dolu seçili segment + ✓; AnaEkran.KapsulThumb). Büyük yazıda eski alt çizgili sarma kalır (kapsül üç adı sığdırmaz).
                // AD1 (sekme = alt çizgi) tam sayfa sekmeleri için sürer; bu, alt sayfanın içindeki üç yollu seçici.
                // 2026-12-22 Konsept 03 faz 4: sekmeler konseptteki gibi alt çizgili şerit (seçili beyaz kalın + limon çizgi, faz 0 USS);
                // kapsül kalktı. Şeridin altında sekmenin görsel bandı (K3Defter.OnlineBant).
                bool kapsul = false;
                var seg = Satir(kapsul ? null : "segment"); c.Add(seg);
                for (int i = 0; i < ONLINE_SEKME.Length; i++)
                {
                    int ii = i;
                    var cp = Cip(L.T(ONLINE_SEKME[i]), onlineSekme == i, () => { if (onlineSekme == ii) return; onlineSekme = ii; Tik(); ArkadasKur(); });
                    if (kapsul) { cp.style.flexGrow = 1f; cp.style.flexBasis = 0f; } else cp.AddToClassList("segment-cip");
                    var eb = cp.userData as ErisimBilgi; if (eb != null) eb.rol = "sekme"; seg.Add(cp);
                }
                if (kapsul) { seg.AddToClassList("segment--kapsul"); seg.style.marginBottom = 8; KapsulThumb(seg, onlineSekme, onlineSekme); }
            }
            c.Add(OnlineBant(onlineSekme));
            arkListe = null; ugsKab = null; onlineAlt = null;
            if (onlineSekme == 2) { ArkadasGcKur(c); return; }
            UgsBolumKur(c);
            onlineAlt = onlineSekme == 0
                ? Dugme(L.T("Rakip bul"), () => { if (UgsEsles.Araniyor) return; Online.DereceliAra(); UgsKur(); }, "dugme--birincil", L.T("Puanına yakın biri · 11 sayı"), 19)
                : Dugme(L.T("Oda kur"), UgsOdaKur, "dugme--birincil", L.T("Kodu arkadaşına gönder"), 19);
            AltEylem(onlineAlt); UgsAltGoster();
        }

        // Arkadaşlar sekmesi: Game Center listesi ve davet (Apple eşleştirme sayfası); birincil eylem "Arkadaş ekle".
        void ArkadasGcKur(VisualElement c)
        {
            c.Add(Bilgi(L.T("Game Center arkadaşına davet bildirim olarak gider; kabul edince maç başlar. Kupa değişmez.")));
            c.Add(Grup(L.T("Arkadaşların")));
            arkListe = new VisualElement(); c.Add(arkListe); ArkListeKur();
            var gr = Dugme(L.T("Game Center'da rastgele eşleş"), () => { gez.AltKapat(); Uygula(gez.sekme, true); root.OnlineAra(); }, "kucuk-dugme", null, 14);
            gr.style.alignSelf = Align.FlexStart; gr.style.marginTop = 12; c.Add(gr);
            AltEylem(Dugme(L.T("Arkadaş ekle"), () => { Online.ArkadasEkle(); }, "dugme--birincil", L.T("Game Center arkadaşlık isteği"), 19));
            // Liste köprüde yüklenir (izin penceresi dahil); durum değişince yalnız liste kabı yeniden kurulur. Sayfa kapanınca durur.
            // 2026-11-21 (fikir 22:06 #8): liste geldi ya da izin yoksa yoklama durur; dönüş yenilemesi yeniden başlatır.
            var lv = arkListe; IVisualElementScheduledItem iz = null;
            iz = lv.schedule.Execute(() =>
            {
                if (lv.panel == null) { iz.Pause(); return; }
                if (Online.ArkadasDurum != arkGorulen) ArkListeKur();
                if (arkGorulen == Online.ARK_HAZIR || arkGorulen == Online.ARK_IZIN_YOK) iz.Pause();   // giriş yok (ARK_YOK) eşzamansız girişle değişebilir: yoklama sürer
            }).Every(300);
            arkIz = iz;
        }
        IVisualElementScheduledItem arkIz;
        // Uygulamaya dönüşte (GameRoot.OnApplicationFocus) Arkadaş sayfası açıksa liste yeniden yüklenir.
        public void ArkadasDonus()
        {
            if (arkListe == null || arkListe.panel == null) return;
            if (Online.ArkadasDurum != Online.ARK_YUKLENIYOR) Online.ArkadasYukle();
            if (arkIz != null) arkIz.Resume();
        }
        void ArkListeKur()
        {
            if (arkListe == null) return; arkListe.Clear(); int d = Online.ArkadasDurum; arkGorulen = d;
            if (d == Online.ARK_HAZIR)
            {
                var l = Online.Arkadaslar();
                // 2026-12-01 inceleme (fikir 22:06 #4): cümle hemen alttaki "Arkadaş ekle" düğmesini tekrar ediyordu; kısa hâli yeter.
                if (l.Count == 0) { arkListe.Add(Bilgi(L.T("Game Center'da henüz arkadaşın yok."))); return; }
                ArkSezonKur(l);   // 2026-12-20 sezonluk arkadaş karnesi (öneri belgesi #12)
                foreach (var a in l)
                {
                    string id = a.id, ad = a.ad;
                    var r = Kart("arkadas-satir"); var sol = new VisualElement(); sol.AddToClassList("esnek-yatay"); sol.pickingMode = PickingMode.Ignore; r.Add(sol);
                    var av = new VisualElement(); av.AddToClassList("avatar"); av.AddToClassList("arkadas-avatar"); av.pickingMode = PickingMode.Ignore; sol.Add(av);
                    // 2026-11-21 (fikir 22:06 #4): her satırda aynı kişi ikonu vardı, liste yalnız adla ayrışıyordu. Adın baş harfi
                    // (Kariyer şeridi kalıbı, sabit boy: daire yazı ölçeğiyle büyümez); harfle başlamayan adda ikon kalır.
                    if (!string.IsNullOrEmpty(ad) && char.IsLetterOrDigit(ad[0])) { var bh = Yazi(ad.Substring(0, 1).ToUpper(), 16, "kalin"); bh.style.fontSize = 16; bh.style.color = RAKIP; av.Add(bh); }   // 2026-12-20: harf daireyle sabit (×2'de 36'lık daireden taşıyordu)
                    else av.Add(Ikon(Ikonlar.Kisi, 18, RAKIP));
                    // 2026-12-20 arkadaş karnesi: adın altında bu sezonun karnesi (yoksa toplam); hiç oynanmadıysa satır yok.
                    var kr = Ayar.ArkKarne(id); string ks = kr == null ? null : kr.SezonMac > 0 ? L.T("Bu sezon {0}–{1}", kr.sg, kr.sy) : kr.tg + kr.ty > 0 ? Buyuk1(L.T("toplam {0}–{1}", kr.tg, kr.ty)) : null;
                    var adk = new VisualElement(); adk.pickingMode = PickingMode.Ignore; adk.style.flexShrink = 1f; adk.style.minWidth = 0f; sol.Add(adk);
                    var at = Yazi(ad, 16, "kalin"); at.style.flexShrink = 1f; at.style.minWidth = 0f; adk.Add(at);
                    if (ks != null) { var kl = Yazi(ks, 12, "etiket"); kl.style.whiteSpace = WhiteSpace.Normal; adk.Add(kl); }
                    var dv = Dugme(L.T("Davet et"), () => { gez.AltKapat(); Uygula(gez.sekme, true); Online.Davet(id, L.T("Birdie Smash'te bir maça ne dersin?")); }, null, null, 14);
                    dv.AddToClassList("kucuk-dugme"); dv.style.flexShrink = 0f; r.Add(dv);
                    Erisim.Etiket(dv, L.T("Davet et") + ", " + ad + (ks != null ? ", " + ks : ""), "dugme");
                    arkListe.Add(r);
                }
                // 2026-11-21 (fikir 22:06 #7): iki cümlelik dipnot her durumda görünüyordu; yalnız liste doluyken tek cümleye inmişti.
                // 2026-12-02 inceleme (fikir 22:11 #3): o cümle de üst bilginin "kabul edince maç başlar"ını tekrarlıyordu (§7 öğe
                // bütçesi); "bildirim" sözü üst bilgiye girdi, dipnot kalktı.
                return;
            }
            // 2026-12-01 inceleme (fikir 07:06 #5): izin yokken iki yönlü uzun cümle (yol + "rastgele rakip de bulabilirsin"); rastgele
            // rakip hemen altındaki düğme, kendini anlatıyor. Tek sonraki adım, büyük yazıda üç satırdan bire.
            string m = d == Online.ARK_IZIN_YOK ? L.T("Arkadaş listesi kapalı: Ayarlar › Game Center'dan açabilirsin.")
                : d == Online.ARK_YOK ? L.T("Arkadaş listesi için Game Center'a giriş gerekiyor (iPhone Ayarlar › Game Center).")
                : L.T("Arkadaşların yükleniyor…");
            arkListe.Add(d == Online.ARK_IZIN_YOK || d == Online.ARK_YOK ? (VisualElement)Bilgi(m) : BeklemeSatir(m));   // 2026-12-20 yüklenirken dönen tüy (Bekleme.cs)
        }
        Label Bilgi(string m) { var y = Yazi(m, 12, "etiket"); y.style.whiteSpace = WhiteSpace.Normal; return y; }
        static string Buyuk1(string t) { return string.IsNullOrEmpty(t) ? t : char.ToUpper(t[0]) + t.Substring(1); }

        // Sezonluk arkadaş karnesi (2026-12-20, yasin "Hepsine başla"; öneri belgesi #12, Core/RakipKarne): bu sezon Game Center'da
        // oynadığın arkadaşlar, galibiyet farkına göre sıralı; sezon (Core/Sezon, 28 gün) dönünce liste kendiliğinden boşalır, toplam
        // karne ad altında kalır. Yalnız şu anki Game Center arkadaşların (rastgele eşleşilen yabancılar listeye girmez). Ödül ve
        // küresel sıralama yok: kupa istemciye güveniyor. Sıra numarası ve karne yazıyla; renk anlam taşımaz (HIG).
        void ArkSezonKur(List<Online.Arkadas> arkadaslar)
        {
            var ids = new HashSet<string>(); foreach (var a in arkadaslar) ids.Add(a.id);
            var l = Ayar.ArkSezon().FindAll(k => ids.Contains(k.id)); if (l.Count == 0) return;
            var adlar = new Dictionary<string, string>(); foreach (var a in arkadaslar) adlar[a.id] = a.ad;
            arkListe.Add(Grup(L.T("Sezon {0}", Sezon.Gorunen(System.DateTime.UtcNow))));
            int sira = 0; VisualElement son = null;
            foreach (var k in l)
            {
                if (++sira > 10) break;
                string ad; if (!adlar.TryGetValue(k.id, out ad) || string.IsNullOrEmpty(ad)) ad = k.ad;
                var r = Kart("arkadas-satir"); r.pickingMode = PickingMode.Ignore; var sol = new VisualElement(); sol.AddToClassList("esnek-yatay"); sol.pickingMode = PickingMode.Ignore; r.Add(sol);
                var no = Yazi(sira.ToString(), 15, "kalin"); no.style.minWidth = 22; no.style.unityTextAlign = TextAnchor.MiddleCenter; no.style.marginRight = 8; sol.Add(no);
                var at = Yazi(ad, 16, "kalin"); at.style.flexShrink = 1f; at.style.minWidth = 0f; sol.Add(at);
                var kr = Yazi(k.sg + "–" + k.sy, 16, "kalin"); kr.style.flexShrink = 0f; r.Add(kr);
                Erisim.Etiket(r, sira + ". " + ad + ", " + L.T("Bu sezon {0}–{1}", k.sg, k.sy), "metin");
                arkListe.Add(r); son = r;
            }
            if (son != null) son.style.marginBottom = 16;   // sezon listesi ile davet satırları arasında ayrım (aynı başlık altında)
        }
    }
}
