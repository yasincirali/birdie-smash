// Soyunma odası › Karakter (2026-10-26, yasin: "tip seçebilme, garip saçlar ... Karakterin tasarımına ekstra önem
// istiyoruz, kullanıcı tipini değiştirecek, parayla ya da tüyle saç modeli alacak. Ayakkabı seçebilecek, özelliklerine ve
// fiyatına göre"; "yakın açıda görüp"). Alt segment Tip · Saç · Ayakkabı · Ten; vitrin alt sayfaya göre yakın plana geçer
// (Saç → Yüz, Ayakkabı → Ayak), oyuncu vitrin düğmeleriyle istediği an değiştirir.
// Akış: her öğeye dokunmak onu vitrinde DENER (alınmamış ve kilitli olanlar dahil: önce gör, sonra karar ver). Sahip
// olunan öğe dokununca seçilir (geçiş ücretsiz). Alınmamış öğe denenirken sayfanın içinde bir deneme kartı açılır: ad, durum
// ve birincil düğme "<ad> · <fiyat> Tüy ile al" (kilitliyse pasif, nedeni yazar; Tüy yetmiyorsa kaç Tüy eksik). Ayrı onay
// penceresi yok (tasarım: diyalog yok): deneme + açık fiyatlı düğme iki bilinçli dokunuştur, "Denemeyi bırak" geri alır.
// Alımda Yukselt sesi + hafif titreşim (tick), üst şeritteki ve seviye satırındaki Tüy hemen güncellenir.
// Para: yalnız Tüy (Core/Kozmetik). Ayakkabı modeli Core/Gear'in 7. model yuvasıdır (güç taşır, 5 kendi çubuğu, artı ve
// eksi; IAP'ye hiçbir zaman girmez), ayakkabı rengi ücretsiz görünüm.
// Durum hiçbir yerde yalnız renkle verilmez: seçili ✓ + "Seçili", kilitli kilit + "Sv n", fiyat yazıyla; ekran okuyucu
// etiketi ad + durum + fiyat/koşul taşır. Büyük yazıda ızgaralar alt alta (USS .buyuk-yazi .izgara).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        int karAlt;
        // 2026-10-30 Görünüm segmenti (eski Karakter): Beden · Yüz · Saç · Şapka · Ayakkabı · Renk. Yüz = ten + yüz aksesuarı
        // (gözlük, bıyık, korsan bandı, yüz boyası); Şapka her modelde; Renk = forma, şort ve raket görünüşü (eski Kıyafet ve
        // eski Görünüm segmenti). Ayakkabı sayfası yalnız görünüşü seçer, taban Oyun'da. Sabitlerin değeri korunur (EkranTuru).
        // 2026-10-30 Dolap (öneri artifact seçenek A): kategori şeridi vitrinin hemen altında, sabit (gövde kayar); Raket kendi
        // kategorisi (KAR_RAKET): seçilince vitrin raket tezgâhına geçer, parça şeridi (Kafa şekli · Çerçeve · Şaft · Grip ·
        // Kordaj) kamerayı o bölgeye götürür. Renk sayfası artık yalnız forma, şort ve takılı kıyafet.
        // 2026-11-01 Sevinç (KAR_SEVINC = 7, sona eklendi: var olan değerler EkranTuru'nda kullanılıyor), şeritte Raket'ten önce.
        // 2026-11-01 Sırt (KAR_SIRT = 8, sona eklendi; şeritte Şapka'nın arkasında): pelerin ve omuzluk, vitrin arkasını döner.
        // Aynı gün şerit tek satır yatay kaydırmaya geçti (dokuz kategori iki-üç satır çip olmuştu; öneri artifact HCYCZYXoHAsLFeY3UDMvia).
        static readonly string[] KAR_AD = { "Beden", "Saç", "Ayakkabı", "Yüz", "Forma", "Şapka", "Raket", "Hareketler", "Sırt" };   // 2026-11-10: "Sevinç" sayfası smaç hareketini de taşıyor
        public const int KAR_TIP = 0, KAR_SAC = 1, KAR_AYK = 2, KAR_TEN = 3, KAR_KIYAFET = 4, KAR_SAPKA = 5, KAR_RAKET = 6, KAR_SEVINC = 7, KAR_SIRT = 8;
        // Alt sayfalar modele göre (2026-10-27, yasin: "Gerçekçi de vücut özellikleri değil de sadece aksesuarlar değişmeli
        // kafa bandı forma bileklik ayakkabı şort tişört raket"): Gerçekçi'de beden/yüz/saç tek, Tip/Saç/Ten sayfası yok;
        // Ayakkabı (beş model görünür) ve Kıyafet (forma rengi + kumaşı, şort rengi, kafa bandı, bileklik, raket). Sade'de beden
        // ve saç biçimi tek; Ayakkabı (renk görünür, model görünmez: kart söyler), Kıyafet ve Ten (ten + saç rengi düz renk
        // parçalarda görünür). Oyuncak 3B'nin dört sayfası aynen. Tüycük (2026-10-29): beden, yüz ve perçem tek; ten ve saç yok
        // (gövdenin rengi forma rengi) → Ayakkabı (beş model görünür) ve Kıyafet (forma = tüy rengi, bant, bileklik, raket; şort yok).
        public static int[] KarSayfalar() { return Ayar.VaryantGorunur ? new[] { KAR_TIP, KAR_TEN, KAR_SAC, KAR_SAPKA, KAR_SIRT, KAR_AYK, KAR_KIYAFET, KAR_SEVINC, KAR_RAKET } : new[] { KAR_TEN, KAR_SAPKA, KAR_SIRT, KAR_AYK, KAR_KIYAFET, KAR_SEVINC, KAR_RAKET }; }
        static int KarGecerli(int a) { var l = KarSayfalar(); return System.Array.IndexOf(l, a) >= 0 ? a : l[0]; }

        // EkranTuru için: Karakter segmentinde alt sayfa aç (bu modelde olmayan sayfa istenirse modelin ilk sayfası).
        public void KarakterAc(int alt) { SegmentBirak(); karAlt = KarGecerli(Mathf.Clamp(alt, 0, KAR_SIRT)); SoyunmaSegment(SEG_KARAKTER); KarakterOdakAyarla(); KategoriKur(); SoyunmaGovdeKur(false); }
        public void VitrinOdak(int o, string klip = null) { root.vitrin.Odak(o, klip); SoyunmaGovdeKur(true); }
        // EkranTuru için: bir öğeyi vitrinde dene (kat: Kozmetik.TIP, Kozmetik.SAC ya da "ayakkabi").
        public void KarakterDene(string kat, string id) { Dene(kat, id); }
        // EkranTuru için: denemeleri silmeden kategori değiştir (K2: deneme kategoriler arasında kalır).
        public void KategoriGec(int i) { KategoriSec(KarGecerli(i)); }

        // Segmentten çıkınca deneme silinir, kamera tüm boya döner (deneme kayda yazılmadığı için başka sayfada kafa karıştırmasın).
        void SegmentBirak()
        {
            var vt = root.vitrin; if (vt == null) return; bool d = DenemeVar();
            DenemeSil(); vt.Sevinc(null); vt.Odak(Vitrin.TAM); if (d) vt.Yenile();
        }
        bool DenemeVar() { var vt = root.vitrin; return vt.deneModel != null || vt.deneTip != null || vt.deneSac != null || vt.deneAyk != null || vt.deneSapka != null || vt.deneYuz != null || vt.deneSevinc != null || vt.deneMacSonu != null || vt.deneSirt != null || vt.deneKol != null || vt.deneBel != null || vt.deneAyak != null || vt.deneBiyik != null; }
        void DenemeSil() { var vt = root.vitrin; modelAday = null; vt.deneModel = null; vt.deneTip = vt.deneSac = vt.deneAyk = vt.deneSapka = vt.deneYuz = vt.deneSevinc = vt.deneMacSonu = vt.deneSirt = vt.deneSmac = vt.deneKol = vt.deneBel = vt.deneAyak = vt.deneBiyik = null; }
        // Kategori kamerayı çağırır (araştırma: her kategorinin bir kadrajı); Raket vitrini tezgâha geçirir, diğerleri figüre döndürür.
        void KarakterOdakAyarla()
        {
            var vt = root.vitrin; if (vt == null) return;
            vt.Sevinc(karAlt == KAR_SEVINC ? (vt.deneSmac != null ? SevOn(Kozmetik.SMAC, vt.deneSmac) : vt.deneSevinc ?? vt.deneMacSonu ?? Ayar.KOZ[Kozmetik.SEVINC]) : null);   // Sevinç: figür seçili hareketi döngüde yapar
            if (karAlt == KAR_RAKET) { bool giris = vt.hedefGec < 1; vt.Odak(Vitrin.TAM); vt.hedefGec = 1; vt.RaketParca(raketParca); if (giris && raketParca == null) vt.RaketKahraman(); return; }
            // Sırt: pelerin arkada; figür arkasını üç çeyrek döner (kendi kendine dönme ve ok düğmeleri yine çalışır)
            if (karAlt == KAR_SIRT) vt.AciKoy(155);
            vt.hedefGec = 0; vt.Odak(karAlt == KAR_SAC || karAlt == KAR_SAPKA || karAlt == KAR_TEN ? Vitrin.YUZ : karAlt == KAR_AYK ? Vitrin.AYAK : Vitrin.TAM);
        }

        // Kategori şeridi (vitrinin altında, sabit): seçili ✓ + zemin, ekran okuyucuda "sekme, seçili". 7 kategori 4 + 3 satır.
        void KategoriKur()
        {
            if (soyunmaSegment == null) return; soyunmaSegment.Clear(); katSira.Clear(); karAlt = KarGecerli(karAlt);
            // 2026-11-19 (Dolap A): şerit rakette de görünür (çekmecenin sekmeleri; oradan başka kategoriye tek dokunuşla dönülür).
            // 2026-11-23 (yuvalar): şeridin görünürlüğü artık USS'te (yuvalar sığmadığında şerit; satır içi display onu ezerdi).
            YuvalarKur();
            foreach (int i in KarSayfalar())
            {
                // 2026-11-07 "tek Raket bölümü" korunur: Raket şeridin son çipi (eskiden üstteki Görünüm/Raket ayrımındaydı, 2026-11-19 Dolap A).
                // sayım adla aynı satırda ("Şapka 3/9"): alt satır yedi çipi birden iki satıra çıkarıp kısa ekranda vitrini daraltırdı
                int ii = i, ks, kt; bool sayim = KarSayim(i, out ks, out kt); bool dn = KategoriDeneniyor(i);
                var d = Cip(L.T(KAR_AD[i]) + (sayim ? " " + ks + "/" + kt : ""), karAlt == i, () => KategoriSec(ii), dn ? L.T("deneniyor") : null);
                if (sayim) { var eb = d.userData as ErisimBilgi; if (eb != null) eb.etiket = L.T(KAR_AD[i]) + ", " + L.T("{0} eşyadan {1} tanesi senin", kt, ks) + (dn ? ", " + L.T("deneniyor") : ""); }
                d.AddToClassList("segment-cip"); var b = d.userData as ErisimBilgi; if (b != null) b.rol = "sekme"; soyunmaSegment.Add(d); katSira.Add(i);
                if (karAlt == i && kategoriKaydir != null) OrtayaKaydir(kategoriKaydir, d);   // seçili kategori görünür kalsın
            }
        }
        // 2026-11-13 inceleme (fikir 02:05 #1, r161 karesi): seçili kategori 1 ms zamanlayıcıyla ScrollTo ediliyordu; o anda yerleşim
        // bitmemiş (genişlik 0) olduğundan kaydırma boşa gidiyor, Sırt seçiliyken şerit "Beden · Yüz · Saç · Şapka · B…" gösterip
        // seçili sekmeyi sağ kenarda kesiyordu. Parça şeridiyle aynı kalıp: genişlik gelince bir kez kaydırılır. ScrollTo çipi yalnız
        // kenara getirirdi; seçili çip görünür alanın ortasına alınır ki iki yanındaki komşular da okunsun (nereden geldim, nereye gidebilirim).
        // 2026-11-23 inceleme (fikir 02:06 #5, r249 Dolap karesi): kaydırma çipin İLK yerleşiminde bir kez yapılıyordu; Stadyum Pop
        // sonrası çipler ilk yerleşimden sonra da genişliyor (yazı tipi/sembol ataması sonraki karede), seçili çip yeniden sağ kenarın
        // dışına itiliyordu. Artık şerit içeriğinin yerleşimi değiştikçe 1 sn boyunca yeniden ortalanır (kaydırma yerleşimi değiştirmez,
        // oyuncunun parmağıyla çekişmez); aynı şerit için yeni ortalama istenirse eski bekçi bırakılır. Yerleşim hazırsa hemen.
        static readonly Dictionary<ScrollView, EventCallback<GeometryChangedEvent>> ortaBekci = new Dictionary<ScrollView, EventCallback<GeometryChangedEvent>>();
        static void OrtayaKaydir(ScrollView sv, VisualElement el)
        {
            var kopuk = new List<ScrollView>(); foreach (var kv in ortaBekci) if (kv.Key.panel == null) kopuk.Add(kv.Key); foreach (var k in kopuk) ortaBekci.Remove(k);   // yeniden kurulmuş şeritler
            EventCallback<GeometryChangedEvent> eski; if (ortaBekci.TryGetValue(sv, out eski)) { sv.contentContainer.UnregisterCallback(eski); ortaBekci.Remove(sv); }
            float bitis = Time.unscaledTime + 1f;
            System.Func<bool> uygula = () =>
            {
                float g = sv.contentViewport.layout.width; if (el.layout.width <= 0 || g <= 0) return false;
                float x = el.layout.x + el.layout.width * .5f - g * .5f, enCok = Mathf.Max(0, sv.contentContainer.layout.width - g);
                sv.scrollOffset = new Vector2(Mathf.Clamp(x, 0, enCok), sv.scrollOffset.y); return true;
            };
            EventCallback<GeometryChangedEvent> gc = null;
            gc = e => { if (Time.unscaledTime > bitis || el.parent == null) { sv.contentContainer.UnregisterCallback(gc); ortaBekci.Remove(sv); return; } uygula(); };
            ortaBekci[sv] = gc; sv.contentContainer.RegisterCallback(gc);
            sv.schedule.Execute(() => { EventCallback<GeometryChangedEvent> b; if (ortaBekci.TryGetValue(sv, out b) && b == gc) { sv.contentContainer.UnregisterCallback(gc); ortaBekci.Remove(sv); } }).StartingIn(1000);
            uygula();
        }
        // ---- Koleksiyon (2026-11-10, yasin: "dolap kısmı göz alıcı ve orada zaman geçirtici değil") ----
        // Dolap'ta "ne kadarı benim, sırada ne var" hiç yazmıyordu: kategori çipi yalnız addı, sahip olunan ile olunmayan ancak
        // kart kart gezince anlaşılıyordu. Çip artık "3/9" der (deneme varken yine "deneniyor"), sayfanın başındaki satır toplamı
        // ve sıradaki eşyayı gösterir; dokununca eşya kendi kategorisinde denenir. Sayım Core/Kozmetik'te (kayıttan, yeni
        // anahtar yok). Ayakkabı ve Forma ekipman/renk tabanlı, sayıları burada yok. Rozet, parıltı, "YENİ" yok: yalnız sayı.
        static string[] KarKat(int i)
        {
            return i == KAR_TIP ? new[] { Kozmetik.TIP } : i == KAR_SAC ? new[] { Kozmetik.SAC } : i == KAR_SAPKA ? new[] { Kozmetik.SAPKA } : i == KAR_TEN ? new[] { Kozmetik.YUZ, Kozmetik.BIYIK }
                : i == KAR_SEVINC ? new[] { Kozmetik.SEVINC, Kozmetik.MAC_SONU, Kozmetik.SMAC } : i == KAR_SIRT ? new[] { Kozmetik.SIRT, Kozmetik.KOL, Kozmetik.BEL } : i == KAR_AYK ? new[] { Kozmetik.AYAK } : null;
        }
        static bool KarSayim(int i, out int sahip, out int toplam)
        {
            sahip = 0; toplam = 0; var k = KarKat(i); if (k == null) return false;
            foreach (var kat in k) { int s, t; Kozmetik.Sayim(Ayar.gear, kat, out s, out t); sahip += s; toplam += t; }
            return toplam > 0;
        }
        // Görünen kategorilerin katları (Gerçekçi/Sade'de Beden ve Saç sayfası yok: sayıma ve "Sıradaki"ne girmez).
        static string[] DolapKatlar()
        {
            var l = new System.Collections.Generic.List<string>();
            foreach (int i in KarSayfalar()) { var k = KarKat(i); if (k != null) l.AddRange(k); }
            return l.ToArray();
        }
        void KoleksiyonSatir(VisualElement c)
        {
            var gr = Ayar.gear; int sahip = 0, toplam = 0;
            foreach (int i in KarSayfalar()) { int s, t; if (KarSayim(i, out s, out t)) { sahip += s; toplam += t; } }
            if (toplam == 0) return;
            // 2026-11-13 inceleme (fikir 02:05 #2): satır bütün dolaptan seçiyordu; Sırt'ta "Sıradaki: Güneş gözlüğü" yazıp dokununca
            // oyuncuyu Yüz sayfasına atıyordu. Önce açık sayfanın sıradakisi, sayım "Sırt 3/40 · Dolap 14/147";
            // sayfada alınmamış eşya kalmadıysa bütün dolabın sıradakisine düşer (eski davranış). Dokunuş sayfada kalır, eşyayı dener.
            string kat = null; var sk0 = KarKat(karAlt); KozmetikOge o = sk0 != null ? Kozmetik.Siradaki(gr, sk0, out kat) : null; bool sayfa = o != null;
            if (!sayfa) o = Kozmetik.Siradaki(gr, DolapKatlar(), out kat);
            int ss, st; string kol = sayfa && KarSayim(karAlt, out ss, out st) ? L.T(KAR_AD[karAlt]) + " " + ss + "/" + st + " · " + L.T("Dolap {0}/{1}", sahip, toplam) : L.T("Koleksiyon {0}/{1}", sahip, toplam);
            var d = new VisualElement(); d.AddToClassList("sv-hedef"); d.AddToClassList("dolap-siradaki"); c.Add(d);
            var sol = new VisualElement(); sol.AddToClassList("sv-hedef-sol"); sol.pickingMode = PickingMode.Ignore; d.Add(sol);
            if (o == null)
            {
                sol.Add(Yazi(kol, 14, "kalin")); sol.Add(Yazi(L.T("Dolabın tamam: hepsi senin."), 12, "soluk"));
                d.pickingMode = PickingMode.Ignore; Erisim.Etiket(d, kol + ". " + L.T("Dolabın tamam: hepsi senin."), "metin"); return;
            }
            bool kilit = gr.Seviye() < o.sv; int eksik = o.fiyat - gr.eko.tuy;
            string bas = L.T("Sıradaki: {0}", L.T(o.ad));   // sayfa bağlamı alt satırdaki "Sırt 3/40" sayımında (küçük harfe çevirme dile göre bozulurdu)
            // 2026-11-15 inceleme #5 (r180: "Unlocks at Lv" / "3" ikiye bölündü, seviye sağ rozette de yazıyordu): kilitliyken alt
            // satır yalnız sayım; seviye rozette bir kez. Erişim etiketi kilit cümlesini okumaya devam eder.
            string alt = kilit ? kol : kol + " · " + (eksik > 0 ? L.T("{0} Tüy kaldı", eksik) : L.T("Alabilirsin"));
            { var bsl = Yazi(bas, 14, "kalin"); SozcukSigdir(bsl); sol.Add(bsl); }   // 2026-12-24 ×2 iPad: "Sıradaki:" 116>102
            if (!kilit) { var cb = Cubuk(o.fiyat > 0 ? Mathf.Clamp01(gr.eko.tuy / (float)o.fiyat) : 1, ALTIN, 5); cb.AddToClassList("sv-hedef-cubuk"); sol.Add(cb); }
            { var asl = Yazi(alt, 12, "soluk"); SozcukSigdir(asl); sol.Add(asl); }
            var sag = new VisualElement(); sag.AddToClassList("sv-hedef-sag"); sag.pickingMode = PickingMode.Ignore; d.Add(sag);
            sag.Add(Ikon(kilit ? Ikonlar.Kilit : Ikonlar.Tuy, 16, kilit ? SOLUK : ALTIN)); sag.Add(Yazi(kilit ? L.T("Sv {0}", o.sv) : Sayi(o.fiyat), 16, "rakam"));
            string sk = kat, sid = o.id;
            d.AddToClassList("basilir"); d.AddManipulator(new Clickable(() => SiradakiDene(sk, sid)));
            Erisim.Etiket(d, bas + ", " + (kilit ? L.T("Sv {0} ile açılır", o.sv) : o.fiyat + " " + L.T("Tüy")) + ", " + alt + ", " + L.T("dene"), "dugme");
        }
        // Sıradaki eşyaya git: kendi kategorisi açılır, figür onu dener (alma yine alttaki çubuktan, oyuncunun dokunuşuyla).
        void SiradakiDene(string kat, string id)
        {
            int hedef = karAlt;
            foreach (int i in KarSayfalar()) { var k = KarKat(i); if (k != null && System.Array.IndexOf(k, kat) >= 0) hedef = i; }
            // Kategori değişimi KategoriSec'ten: kaydırmayı sıfırlar (uzun sayfadan kısa sayfaya geçişte boş sayfa, 8 Kas hatası).
            if (hedef != karAlt) KategoriSec(hedef); else Tik();
            Dene(kat, id);
        }

        // Kategoride bir deneme var mı (K2): denemeler kategoriler arasında kaldığı için şerit hangisinde olduğunu yazıyla söyler.
        bool KategoriDeneniyor(int i)
        {
            var vt = root.vitrin; if (vt == null) return false;
            return i == KAR_TIP ? vt.deneTip != null : i == KAR_SAC ? vt.deneSac != null : i == KAR_SAPKA ? vt.deneSapka != null : i == KAR_TEN ? vt.deneYuz != null || vt.deneBiyik != null : i == KAR_SEVINC ? vt.deneSevinc != null || vt.deneMacSonu != null || vt.deneSmac != null : i == KAR_SIRT ? vt.deneSirt != null || vt.deneKol != null || vt.deneBel != null : i == KAR_AYK && (vt.deneAyk != null || vt.deneAyak != null);
        }
        void KategoriSec(int i)
        {
            if (karAlt == i) { if (i == KAR_RAKET && raketParca != null) { raketParca = null; root.vitrin.RaketParca(null); SoyunmaGovdeKur(true); } return; }
            // 2026-10-31 (K2): denemeler kategori değişince silinmez; birkaç kategoride denenen parçalar alttaki çubukta birlikte
            // alınır ("Hepsini al"). Segmentten çıkınca (SegmentBirak) yine silinir.
            karAlt = i; Tik();
            KarakterOdakAyarla();
            // 2026-11-22 inceleme (fikir 17:06 #4, takılma): şerit Clear + 9 çip baştan kuruluyordu; dokunulan çipin basılma tepkisi
            // yarıda kesiliyor, şerit bir kare boş kalabiliyordu. Kategori değişince sayım ve "deneniyor" değişmez: yalnız eski ve
            // yeni çipin seçimi yerinde (CipDurum), seçili ortaya. Şerit sayısı tutmazsa (alım/deneme sonrası) eski yol.
            if (soyunmaSegment != null && soyunmaSegment.childCount == katSira.Count)
            {
                for (int j = 0; j < katSira.Count; j++) { var d = soyunmaSegment[j]; CipDurum(d, katSira[j] == i); if (katSira[j] == i && kategoriKaydir != null) OrtayaKaydir(kategoriKaydir, d); }
                foreach (var kv in yuvaEl) YuvaDurum(kv.Value, kv.Key == i, true);
            }
            else KategoriKur();
            SoyunmaGovdeKur(false, true);
        }
        readonly List<int> katSira = new List<int>();   // şeritteki çiplerin kategori sırası (KategoriKur doldurur)

        // ---- Yuvalar (2026-11-23, yasin seçimi "Dolap A", artifact Q3WbQ4HGx1Pv6VhfwXpBpV) ----
        // Sorun (yasin, cihaz karesi): kategoriler yazılı, yatay kayan bir şeritteydi ("Ayakkabı 1/15 · Forma · Hareketler 4/31…"),
        // yarısı ekran dışında kalıyor, neyin değiştirilebileceği bir bakışta görülmüyordu. Şimdi her kategori oyuncunun iki yanında
        // bir yuva: dokunulan yuva alttaki çekmecenin (tepsinin) içeriğini belirler, seçili yuva sarı çerçeve + ✓ (yalnız renkle değil).
        // Yerleşim: kategori listesi (Hareketler hariç) ikiye bölünür, ilk yarı solda, kalan sağda (7 kategoride Yüz · Şapka · Forma |
        // Sırt · Ayakkabı · Raket); sıra KarSayfalar'dan gelir, yeni kategori kendiliğinden yerini alır. Hareketler giyilen bir parça
        // değil, oyuncunun ne yaptığı: ayrı yuva, vitrinin sağ üstünde (sol üstteki İncele ile simetrik).
        // Sayım (3/9) yuvada görünmez, erişim etiketinde söylenir: yuvada yalnız ad, 64 × 48 pt kutuda ikinci satır yazıyı küçültürdü.
        // Yuvalar sığmadığında eski yazılı şerit döner (USS): tam durak (vitrin %32), büyük yazı (×1.35+), kısa ekranda 8 yuva.
        // Bilinçli: ikisini birden göstermiyoruz, aynı seçimi iki yerde yapmak "hangisi?" sorusunu doğururdu.
        VisualElement yuvaSol, yuvaSag, yuvaHareket; readonly Dictionary<int, VisualElement> yuvaEl = new Dictionary<int, VisualElement>();
        void YuvalarKur()
        {
            if (yuvaSol == null) return; yuvaSol.Clear(); yuvaSag.Clear(); yuvaHareket.Clear(); yuvaEl.Clear();
            var l = new List<int>(); foreach (int i in KarSayfalar()) if (i != KAR_SEVINC) l.Add(i);
            int yari = (l.Count + 1) / 2;
            for (int j = 0; j < l.Count; j++) (j < yari ? yuvaSol : yuvaSag).Add(Yuva(l[j]));
            if (System.Array.IndexOf(KarSayfalar(), KAR_SEVINC) >= 0) { var h = Yuva(KAR_SEVINC); h.AddToClassList("dolap-yuva--hareket"); yuvaHareket.Add(h); }
            if (dolapKok != null) dolapKok.EnableInClassList("dolap--yuva8", l.Count > 6);
        }
        VisualElement Yuva(int i)
        {
            int ii = i, ks, kt; bool sayim = KarSayim(i, out ks, out kt), dn = KategoriDeneniyor(i);
            var d = new VisualElement(); d.AddToClassList("dugme"); d.AddToClassList("dolap-yuva"); if (dn) d.AddToClassList("dolap-yuva--deneniyor");
            // 2026-11-26 inceleme (fikir 12:06 #1): yuvada yalnız kategori adı vardı; "hangi şapkam takılı" figüre bakarak çözülüyordu,
            // yuva sekme düğmesi gibi okunuyordu, dolap gözü gibi değil (muadil: Fortnite Locker / Clash Royale yuvası eşyanın resmini
            // gösterir). Baş portresi olan kategorilerde (Saç, Şapka, Yüz, Sırt) yuvanın üstünde takılı ya da denenen eşyanın küçük
            // resmi, ad altında kalır. Kaynak kart ızgarasının önbelleği (Portre.DeneHazir); yoksa aynı sıralı kuyruk (kare başına bir figür).
            // Forma, Ayakkabı, Raket, Beden, Hareketler şimdilik yalnız ad: ayrı resim kaynakları (Desen/RaketSekil) yuva ölçeğinde denenmedi.
            if (YuvaPortreKat(i) != null) { var im = new Image { scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; im.AddToClassList("dolap-yuva-resim"); d.Add(im); }
            var y = Yazi(L.T(KAR_AD[i]), 12, "dolap-yuva-yazi"); y.pickingMode = PickingMode.Ignore; d.Add(y); SozcukSigdir(y);   // 2026-12-23 (r661 430×932: "Ayakkab / ı"): sözcük sığmazsa 11 pt'ye kadar küçülür, bölünmez
            // 2026-11-26 inceleme (fikir 12:06 #5): denenen kategori 7 px sarı noktaydı, seçili ✓ ile aynı renk; yalnız renkle okunuyordu.
            // Artık sol üst köşede "Deneme" yazılı küçük etiket (✓ sağ üstte: şekil ve yazı ayrı).
            // 2026-12-24 (mağaza 6.9" tr "Denem", th kırpık): etiket 64 birimlik yuvaya sığdırılıyor, sağ üstteki ✓ son harfin üstüne
            // biniyordu. Etiket artık yuvadan geniş bir kabın ortasında (yanlara 10'ar birim taşabilir); denenen yuvada ✓ sağ alta iner.
            var nk = new VisualElement(); nk.AddToClassList("dolap-yuva-deneme-kap"); nk.pickingMode = PickingMode.Ignore; d.Add(nk);
            var n = Yazi(L.T("Deneme"), 12, "dolap-yuva-deneme"); n.pickingMode = PickingMode.Ignore; nk.Add(n);
            d.AddManipulator(new Clickable(() => KategoriSec(ii)));   // Tik KategoriSec'te
            Erisim.Etiket(d, L.T(KAR_AD[i]) + (sayim ? ", " + L.T("{0} eşyadan {1} tanesi senin", kt, ks) : "") + (dn ? ", " + L.T("deneniyor") : ""), "sekme", karAlt == i);
            yuvaEl[i] = d; YuvaDurum(d, karAlt == i); YuvaResim(i, d); return d;
        }
        static string YuvaPortreKat(int i) { return i == KAR_SAC ? Kozmetik.SAC : i == KAR_SAPKA ? Kozmetik.SAPKA : i == KAR_TEN ? Kozmetik.YUZ : i == KAR_SIRT ? Kozmetik.SIRT : null; }
        string YuvaDeneId(int i) { var vt = root.vitrin; return vt == null ? null : i == KAR_SAC ? vt.deneSac : i == KAR_SAPKA ? vt.deneSapka : i == KAR_TEN ? vt.deneYuz : i == KAR_SIRT ? vt.deneSirt : null; }
        // Yuvanın resmi: denenen varsa o, yoksa takılı. Aynı eşya için yeniden bakılmaz (userData = gösterilen id).
        void YuvaResim(int i, VisualElement d)
        {
            var im = d.Q<Image>(className: "dolap-yuva-resim"); string kat = YuvaPortreKat(i); if (im == null || kat == null) return;
            var vt = root.vitrin; string id = YuvaDeneId(i);
            // Sırt yuvası kol ve bel denemesini de taşır ("Deneme" etiketi üçünde açılıyor): resim denenen parçayı gösterir.
            if (id == null && i == KAR_SIRT && vt != null) { if (vt.deneKol != null) { kat = Kozmetik.KOL; id = vt.deneKol; } else if (vt.deneBel != null) { kat = Kozmetik.BEL; id = vt.deneBel; } }
            if (id == null && i == KAR_TEN && vt != null && vt.deneBiyik != null) { kat = Kozmetik.BIYIK; id = vt.deneBiyik; }
            if (id == null) Ayar.KOZ.TryGetValue(kat, out id);
            if (i == KAR_TEN && kat == Kozmetik.YUZ && (string.IsNullOrEmpty(id) || id == "yok") && Ayar.KOZ[Kozmetik.BIYIK] != "yok") { kat = Kozmetik.BIYIK; id = Ayar.KOZ[kat]; }   // yüz boş, bıyık takılı: yuva bıyığı gösterir
            // Boş yuva ("yok") yalnız ad: şapkasız baş resmi "takılı eşya" gibi okunurdu.
            bool bos = string.IsNullOrEmpty(id) || id == "yok"; im.style.display = bos ? DisplayStyle.None : DisplayStyle.Flex; if (bos) return;
            // Önbellek anahtarı ten/forma/saç rengini de içerir: aynı id'de görünüm değişirse resim yenilenir; her çağrıda bakılır (sözlük okuması).
            im.userData = id;
            var hazir = Portre.DeneHazir(kat, id); if (hazir != null) { im.image = hazir; im.RemoveFromClassList("koz-resim--bekle"); return; }
            if (im.image == null) im.AddToClassList("koz-resim--bekle");
            for (int q = 0; q < kucukKuyruk.Count; q++) if (kucukKuyruk[q].im == im && kucukKuyruk[q].id == id && kucukKuyruk[q].kat == kat) return;   // zaten sırada
            KucukSiraya(im, kat, id);
        }
        // Deneme/seçim/alım sonrası (SoyunmaGovdeKur): yuvaların "Deneme" etiketi ve resmi yerinde güncellenir. Önceden nokta yalnız
        // kategori şeridi baştan kurulunca güncelleniyordu; bir eşya deneyince yuvası bir sonraki kategori değişimine kadar eski kalıyordu.
        void YuvalarTazele()
        {
            foreach (var kv in yuvaEl)
            {
                if (kv.Value.panel == null) continue;   // Atölye/Profil yeniden kurulumu: eski yuvalar
                bool dn = KategoriDeneniyor(kv.Key), once = kv.Value.ClassListContains("dolap-yuva--deneniyor"); kv.Value.EnableInClassList("dolap-yuva--deneniyor", dn);
                // 2026-11-30 inceleme (fikir 02:06 #6): etiket yalnız yeni açılınca bir kez oturur; göz alt sayfadan yuvaya gider.
                if (dn && !once && !Ayar.reduce) { var et = kv.Value.Q(className: "dolap-yuva-deneme"); if (et != null) { et.AddToClassList("dolap-yuva-deneme--pop"); et.schedule.Execute(() => et.RemoveFromClassList("dolap-yuva-deneme--pop")).StartingIn(16); } }
                var eb = kv.Value.userData as ErisimBilgi; int ks, kt;
                if (eb != null) eb.etiket = L.T(KAR_AD[kv.Key]) + (KarSayim(kv.Key, out ks, out kt) ? ", " + L.T("{0} eşyadan {1} tanesi senin", kt, ks) : "") + (dn ? ", " + L.T("deneniyor") : "");
                YuvaResim(kv.Key, kv.Value);
            }
        }
        // 2026-11-26 inceleme (fikir 12:06 #6): yeni seçilen yuvanın ✓ rozeti bir karede beliriyordu; artık .6→1 yaylanır (.18 sn,
        // ease-out-back, yalnız scale). Yalnız dokunuşla seçimde (canli); yuvalar kurulurken ve hareketi azaltta yok.
        void YuvaDurum(VisualElement d, bool secili, bool canli = false)
        {
            d.EnableInClassList("dolap-yuva--secili", secili); var tk = d.Q(className: "dolap-yuva-tik");
            if (secili && tk == null)
            {
                tk = new VisualElement(); tk.AddToClassList("dolap-yuva-tik"); tk.pickingMode = PickingMode.Ignore; tk.Add(Ikon(Ikonlar.Tik, 12, KOYU)); d.Add(tk);   // sarı rozet içinde mürekkep ✓ (10:1)
                if (canli && !Ayar.reduce) { var t = tk; t.AddToClassList("dolap-yuva-tik--gir"); t.schedule.Execute(() => t.RemoveFromClassList("dolap-yuva-tik--gir")).StartingIn(16); }
            }
            else if (!secili && tk != null) tk.RemoveFromHierarchy();
            var eb = d.userData as ErisimBilgi; if (eb != null) eb.secili = secili;
        }

        // ---- Raket tezgâhı (2026-10-30) ----
        // Parça şeridi: Tüm raket · Kafa şekli · Çerçeve · Şaft · Grip · Kordaj. Seçilen parça vitrinde kadraja gelir ve bir kez
        // parlar (Vitrin.RaketParca); rakette bir parçaya dokunmak da onu seçer (kısayol, tek yol değil). Seçenekler yalnız
        // görünüş (Dolap kuralı): kafa şekli, çerçeve kaplaması, şaft rengi, grip rengi, kordaj rengi ve deseni.
        string raketParca;
        static readonly string[] PARCA = { null, "kafa", "cerceve", "saft", "grip", "kordaj" };
        static readonly string[] PARCA_AD = { "Tüm raket", "Kafa şekli", "Çerçeve", "Şaft", "Grip", "Kordaj" };
        public void RaketParcaSec(string p) { raketParca = p; root.vitrin.RaketParca(p); Tik(); SoyunmaGovdeKur(true); }   // EkranTuru + vitrin dokunuşu
        void RaketSayfa(VisualElement c)
        {
            // 2026-11-07 stüdyo incelemesi (UX4): altı parça 2×3 büyük düğmeydi, ×2'de ~190 pt yiyip seçenekleri alt kenara itiyordu.
            // Kategori şeridi gibi tek satır, yatay kayar; seçili parça görünür alana getirilir. Yazı küçülmez (sığdırma yok).
            var hk = new ScrollView(ScrollViewMode.Horizontal); hk.AddToClassList("kategori-kaydir"); hk.AddToClassList("parca-kaydir");
            hk.horizontalScrollerVisibility = ScrollerVisibility.Hidden; hk.verticalScrollerVisibility = ScrollerVisibility.Hidden; c.Add(hk);
            var s = Satir("segment"); s.AddToClassList("kategori-ray"); s.AddToClassList("parca-ray"); hk.Add(s); VisualElement secEl = null;
            for (int i = 0; i < PARCA.Length; i++)
            {
                string p = PARCA[i]; bool sec = raketParca == p;
                var d = Cip(L.T(PARCA_AD[i]), sec, () => { if (raketParca != p) RaketParcaSec(p); });
                d.AddToClassList("segment-cip"); var b = d.userData as ErisimBilgi; if (b != null) b.rol = "sekme"; s.Add(d); if (sec) secEl = d;
            }
            if (secEl != null) OrtayaKaydir(hk, secEl);
            var gr = Ayar.gear; int sv = gr.Seviye(); string ps = raketParca;
            // 2026-11-07 (yasin: "tek Raket bölümü"; ölçüler profesyonel düzeyde): raketle ilgili her şey burada. Tüm raket görünümünde
            // önce işlev (kimlik, sap, gerginlik), sonra görünüş, en altta teknik sayfa. Parça seçilince o parçanın işlevi ve görünüşü:
            // Kordaj → gerginlik + renk, Grip → sap ölçüsü + renk. Model alımı yuva kademeleriyle birlikte Atölye'de kalır.
            // 2026-11-28 (yasin finalize turu, seçim 1A "işaretli şekilde devam et"; 7 Kas "tek Raket bölümü" kararının yerine):
            // raket iki yerde öğretiliyordu. Dolap yalnız görünüş; sap, gerginlik, model ve teknik sayfa Atölye'de. Tek satır yönlendirir.
            c.Add(Grup(L.T("Görünüş"))); GorunumRozet(c);
            if (ps == null || ps == "kafa") KafaSekliSira(c);
            if (ps == null || ps == "cerceve")
            {
                var kl = new List<Ornek>(); foreach (var o in Karakter.Gorunum("kaplama")) kl.Add(new Ornek { id = o.id, ad = o.ad, renk = o.renk, parla = o.parla, acik = sv >= o.sv, neden = L.T("Sv {0} gerekli", o.sv), kisa = L.T("Sv {0}", o.sv) });
                OrnekSira(c, L.T("Çerçeve kaplaması"), kl, Ayar.GORUNUM["kaplama"], id => { Ayar.GORUNUM["kaplama"] = id; Ayar.KaydetSonra(); });
            }
            if (ps == null || ps == "saft") SaftSira(c);
            if (ps == null || ps == "grip") RenkSira(c, "Grip", "grip");
            if (ps == null || ps == "kordaj")
            {
                RenkSira(c, "Kordaj", "tel");
                c.Add(Grup(L.T("Desen"))); var ds = Satir(); c.Add(ds);
                ds.Add(Cip(L.T("Tek renk"), Ayar.RGOR["desen"] == "tek", () => { Ayar.RGOR["desen"] = "tek"; Ayar.KaydetSonra(); root.vitrin.Yenile(); SoyunmaGovdeKur(true); }, null, true));
                ds.Add(Cip(L.T("Ana ve çapraz ayrı"), Ayar.RGOR["desen"] == "iki", () => { Ayar.RGOR["desen"] = "iki"; Ayar.KaydetSonra(); root.vitrin.Yenile(); SoyunmaGovdeKur(true); }, null, true));
                if (Ayar.RGOR["desen"] == "iki") RenkSira(c, "Çapraz teller", "tel2");
            }
            // Yönlendirme sayfanın sonunda: görünüş sayfasının ilk satırı teknik olmasın (ilk tur karesi, 28 Kas).
            var tk = GitSatir(L.T("Raket ayarı"), L.T("Atölye"), () => SekmeAc(Sekme.Atolye)); tk.style.marginTop = 16; c.Add(tk);
        }
        // Kafa şekli: üç biçim, örnek kare içinde biçimin kendisi çizili (yalnız adla değil); seçili ✓ + kalın çerçeve.
        void KafaSekliSira(VisualElement c)
        {
            string cur = Ayar.RGOR["kafa"]; c.Add(Grup(L.T("Kafa şekli") + " · " + L.T(RaketSekil.Ad(cur)))); var s = Satir("renkler"); c.Add(s);
            foreach (var id in RaketSekil.SIRA)
            {
                bool on = cur == id; string k = id;
                var d = new VisualElement(); d.AddToClassList("renk"); d.AddToClassList("sekil-ornek"); if (on) d.AddToClassList("renk--secili"); d.style.backgroundColor = Kit.Hex("#1E4DB3");   /* 2026-11-22 Stadyum Pop düğme rengi */
                d.Add(Ikon(RaketSekil.Ikon(id), 30, on ? TURUNCU : Color.white));
                // 2026-11-21 inceleme (fikir 12:06 #4): ad 10 pt ham beyazdı, seçili yalnız ikon rengiyle ayrılıyordu. 12 pt, renk USS'ten
                // (.sekil-ornek .renk-kilit-yazi), seçiliye ortak Cip'teki ✓ (renk körü oyuncu için yalnız renk değil).
                var y = Yazi(L.T(RaketSekil.Ad(id)), 12, "renk-kilit-yazi"); SozcukSigdir(y); d.Add(y);   // 2026-11-28: ×2'de "İzometrik" hece ortasından bölünüyordu
                if (on) { var tk = Ikon(Ikonlar.Tik, 16, TURUNCU); tk.AddToClassList("renk-isin-isaret"); d.Add(tk); }
                if (!on) d.AddToClassList("basilir");
                if (!on) d.AddManipulator(new Clickable(() => { Ayar.RGOR["kafa"] = k; Ayar.KaydetSonra(); Tik(); root.vitrin.Yenile(); root.vitrin.RaketParca("kafa", true); SoyunmaGovdeKur(true); }));
                Erisim.Etiket(d, L.T("Kafa şekli") + ", " + L.T(RaketSekil.Ad(id)), "dugme", on); s.Add(d);
            }
        }
        // Şaft rengi: "Modelin rengi" (FBX'teki koyu gri) + raket renkleri.
        void SaftSira(VisualElement c)
        {
            var l = new List<Ornek> { new Ornek { id = "model", ad = "Modelin rengi", renk = null, acik = true } };
            foreach (var id in Vitrin.RAK_SIRA) l.Add(new Ornek { id = id, ad = Vitrin.RAK_AD[id], renk = Vitrin.RAK_RENK[id], acik = true });
            OrnekSira(c, L.T("Şaft"), l, Ayar.RGOR["saft"], id => { Ayar.RGOR["saft"] = id; Ayar.KaydetSonra(); });
        }

        // Vitrinin sol altı: Yüz · Ayak · Tutuş. 2026-11-07 (stüdyo AD2/UX3): 44×44 simge düğme; yazılı hâli altındaki kategori
        // satırıyla iki "Face" gösteriyordu. Seçili = turuncu çerçeve (çip dili); ad ekran okuyucuda. Aynısına dokunmak Tüm boy'a döner.
        void OdakDugmeleriKur()
        {
            if (vitrinOdak == null) return; vitrinOdak.Clear(); var vt = root.vitrin;
            // raket tezgâhında figür görünmez: Yüz/Ayak/Tutuş anlamsız, parça rayı aşağıda (2026-10-30)
            if (vt.hedefGec >= 1) return;
            // 2026-12-04 (yasin, menü son taraması: "Dolapta yüz ayakkabıyı tekilleştirelim, alttaki simgeyi kaldırabiliriz"): Yüz ve
            // Ayak yakın planı yan yuvalardaki Yüz/Ayakkabı düğmeleriyle aynı işi yapıyordu (KarakterOdakAyarla kamerayı oraya götürür).
            // Alt satırda yalnız Tutuş kalır: yan yuvalarda karşılığı yok (Raket › Grip yakın planına tek dokunuşla gider).
            var ad = new[] { "Tutuş" }; var od = new[] { Vitrin.TUTUS }; var sim = new[] { Ikonlar.Tutus };
            for (int i = 0; i < ad.Length; i++)
            {
                int o = od[i]; bool sec = vt.odak == o && vt.hedefGec < 1;
                var d = new VisualElement(); d.AddToClassList("dugme"); d.AddToClassList("odak-dugme"); if (sec) d.AddToClassList("odak-dugme--secili");
                var ic = new VisualElement(); ic.AddToClassList("cip-ic"); ic.pickingMode = PickingMode.Ignore; d.Add(ic);
                ic.Add(Ikon(sim[i], 24, sec ? TURUNCU : YAZI));
                // 2026-11-19 (yasin: "Görünümden yüz seçiliyorsa yüz skinlerine gitmeli, ayak seçerse ayaklara; Gripte de raket
                // özelliklerine"): yakın plan düğmesi artık altındaki sayfayı da açar. Yüz → Yüz (Saç/Şapka açıksa orada kalır: onlar
                // da yüz kadrajında), Ayak → Ayakkabı, Tutuş → Raket › Grip (sap ölçüsü, grip rengi ve raketin teknik sayfası).
                // Kadraj ile liste hep aynı şeyi gösterir; eskiden kamera yüze gelirken liste Forma'da kalabiliyordu.
                d.AddManipulator(new Clickable(() => OdakSec(o, sec)));
                Erisim.Etiket(d, L.T("Yakın plan: {0}", L.T(ad[i])) + (sec ? ", " + L.T("tüm boya dönmek için yeniden dokun") : ""), "dugme", sec);
                vitrinOdak.Add(d);
            }
        }

        void OdakSec(int o, bool sec)
        {
            var vt = root.vitrin;
            if (sec) { Tik(); vt.Odak(Vitrin.TAM); VitrinYaziKur(); return; }   // aynısına ikinci dokunuş: tüm boy, sayfa yerinde
            if (o == Vitrin.TUTUS) { raketParca = "grip"; RaketGorunum(true); return; }   // KarakterOdakAyarla kamerayı gripe götürür
            int hedef = o == Vitrin.AYAK ? KAR_AYK : karAlt == KAR_SAC || karAlt == KAR_SAPKA || karAlt == KAR_TEN ? karAlt : KAR_TEN;
            hedef = KarGecerli(hedef);
            if (hedef != karAlt) { KategoriSec(hedef); if (vt.odak != o) { vt.Odak(o); VitrinYaziKur(); } return; }
            Tik(); vt.Odak(o); VitrinYaziKur();
        }

        // ---- Karakter gövdesi ----
        void KarakterGovde(VisualElement c)
        {
            // raket görünümünde (vitrin rakette) yalnız raketin görünüşü: forma ve şapka figür görünmezken seçilmez
            karAlt = KarGecerli(karAlt);
            if (karAlt == KAR_RAKET) { RaketSayfa(c); return; }
            // 2026-11-19 (Dolap A, §7 öğe bütçesi): çekmecenin yarım durağında ilk görünen şey eşyalar olmalı. "Oyunu etkilemez"
            // rozeti ve koleksiyon satırı (Sıradaki) ızgaranın altına indi; kategori çipindeki "3/9" sayımı yerinde kalır.
            if (karAlt == KarSayfalar()[0]) ElSecim(c);
            if (!Ayar.VaryantGorunur) TekBedenKart(c);
            if (!Ayar.AykModelGorunur && karAlt == KAR_AYK) ModelUyari(c);
            if (karAlt == KAR_TIP) TipSayfa(c); else if (karAlt == KAR_SAC) SacSayfa(c); else if (karAlt == KAR_AYK) AyakkabiSayfa(c); else if (karAlt == KAR_KIYAFET) KiyafetSayfa(c);
            else if (karAlt == KAR_SAPKA) SapkaSayfa(c); else if (karAlt == KAR_SEVINC) SevincSayfa(c); else if (karAlt == KAR_SIRT) SirtSayfa(c); else TenSayfa(c);
            KoleksiyonSatir(c); GorunumRozet(c);
            // 2026-11-15 inceleme #6 (r180, 390×845: ayakkabı ızgarasının ilk sırası ekranın altında kesikti): kombin (kaydet/rastgele)
            // ikincil iş; seçilecek eşyanın önüne değil sayfa sonuna, her kategoride aynı yere.
            KombinSatir(c);
        }
        // "Oyunu etkilemez" rozeti: Görünüm'deki hiçbir seçim maçta bir sayıyı değiştirmez (yazıyla; renk yalnız süs).
        void GorunumRozet(VisualElement c)
        {
            var r = Satir("rakip-satir"); r.pickingMode = PickingMode.Ignore; r.style.marginBottom = 8; c.Add(r);
            var i = Ikon(Ikonlar.Tik, 13, CAMGOBEGI); i.style.marginRight = 8; r.Add(i);
            var y = Yazi(L.T("Oyunu etkilemez · yalnız görünüş"), 14, "etiket"); r.Add(y); Erisim.Etiket(r, y.text, "metin");   // 2026-12-02 inceleme (fikir 12:06 #4, §10.3): Dolap ailesi 13/15/17 → 14/16 basamağı (Kariyer, Atölye, Dükkân ile aynı)
        }

        // Gerçekçi/Sade: ne sabit, ne değişir (2026-10-27). Ürün yalan söylemez: beden tipi ve saç biçimi bu modelde yok, o yüzden
        // sayfaları da yok; kart nedenini ve nerede olduğunu söyler, Oyuncak 3B'ye tek dokunuşla geçilir (ikincil düğme: bu
        // sayfanın işi kıyafet seçmek, model değiştirmek değil).
        void TekBedenKart(VisualElement c)
        {
            bool rb = Ayar.model == "rocketbox", tc = Ayar.model == "tuycuk", hb = !tc && Ayar.Maskot(Ayar.model); string bas = rb ? L.T("Gerçekçi: tek beden") : tc ? L.T("Tüycük: tek beden") : hb ? L.T("Bu model tek beden") : L.T("Sade: tek beden");
            string metin = hb ? L.T("Beden ve yüz bu modelde sabit. Forma rengi göğüste görünür; ayakkabı, kafa bandı, bileklik ve raket değişir. Beden tipi ve saç biçimi Oyuncak 3B'de.") : rb ? L.T("Beden, yüz ve saç bu modelde sabit. Ayakkabı, forma, şort, kafa bandı, bileklik ve raket değişir. Beden tipi ve saç biçimi Oyuncak 3B'de.")
                : tc ? L.T("Beden, yüz ve tüy perçemi bu modelde sabit. Tüy rengi forma renginden gelir; ayakkabı, kafa bandı, bileklik ve raket değişir. Beden tipi ve saç biçimi Oyuncak 3B'de.")
                : L.T("Beden ve saç biçimi bu modelde sabit. Forma, şort, ayakkabı rengi, ten, saç rengi, kafa bandı, bileklik ve raket değişir. Beden tipi ve saç biçimi Oyuncak 3B'de.");
            var kart = Kart("bilgi-kart"); c.Add(kart);
            kart.Add(Yazi(bas, 16, "kalin")); kart.Add(Yazi(metin, 14, "ipucu"));
            ModelCipleri(kart);   // 2026-11-10: "Oyuncak 3B'ye geç" düğmesi yerine modelin kendisi burada seçilir
            Erisim.Etiket(kart, bas + ". " + metin, "metin");
        }

        // 2026-10-27 (yasin build 41: "3B model kaybolmuş, seçmeme rağmen görmedim"): Gerçekçi ya da Sade seçiliyken tip, saç
        // biçimi ve ayakkabı modeli için ne vitrinde ne maçta parça yoktu; dokunuş "deneniyor" yazıp figürü değiştirmiyordu. Kart:
        // neden görünmediği, hangi modelde göründüğü ve tek dokunuşla geçiş. Aynı gün ikinci tur: Gerçekçi'ye beş ayakkabı modeli
        // geldi (rocketbox_aksesuar.py), tip ve saç sayfaları o modelde hiç gösterilmiyor (TekBedenKart). Kart artık yalnız
        // Sade'nin Ayakkabı sayfasında: model orada görünmez, renk görünür; seçim kaydedilir ve alınabilir.
        // Oyuncu modeli (2026-11-10; önce Ayarlar › Oyuncu görünümü): Dolap › Beden'in başında ve tek bedenli modelin bilgi
        // kartında. Seçenek kuralı aynı (Ayar.ModelSecenek: Oyuncak 3B ve Tüycük; eski seçim kendi çipiyle kalır). Dokununca vitrin
        // ve arkadaki maç figürü değişir, kategori şeridi modele göre yeniden kurulur; denemeler modele özgü olduğundan bırakılır.
        // Raket eli (2026-12-24, yasin: "kullandığı raket elini seçebilmeli sağlak mı solak mı ... uygun yere ekle"): Dolap'ın ilk
        // sayfasının en üstünde (insanda Beden, maskotlarda Yüz), tek yer. Figür hemen yanda: dokununca raket öbür ele geçer. Sayfa
        // kurulmaz, figür bir kare sonra kurulur (dokunuş karesinde ağır iş yok). Maskotta sayfa yüz kadrajıyla açılır; el orada
        // görünmediği için kamera tüm boya döner. Core tarafı: Athlete.el (Core/Match), görünüş: PlayerViewAyna.
        static readonly string[] EL_AD = { "Sağlak", "Solak" };
        void ElSecim(VisualElement c)
        {
            c.Add(Grup(L.T("Raket eli"))); var r = Satir(); r.AddToClassList("secim"); r.name = "raket-eli"; c.Add(r);
            for (int i = 0; i < 2; i++)
            {
                int ii = i; var ci = Cip(L.T(EL_AD[i]), Ayar.solak == (i == 1), () => ElSec(r, ii == 1));
                Erisim.Etiket(ci, L.T("Raket eli") + ", " + L.T(EL_AD[i]), "dugme", Ayar.solak == (i == 1)); r.Add(ci);
            }
            c.Add(Yazi(L.T("Vuruşların ve adımların bu ele göre olur. İki elin gücü eşit."), 13, "soluk"));
        }
        void ElSec(VisualElement satir, bool sol)
        {
            if (Ayar.solak == sol) return; Ayar.solak = sol; Ayar.KaydetSonra(); Tik(); kirli[(int)Sekme.Profil] = true;
            for (int i = 0; i < satir.childCount; i++) CipDurum(satir[i], (i == 1) == sol);
            var vt = root.vitrin; if (vt == null) return;
            satir.schedule.Execute(() => { if (vt.odak != Vitrin.TAM) { vt.Odak(Vitrin.TAM); VitrinYaziKur(); } vt.Yenile(); }).StartingIn(1);
        }
        public void ElSecTur(bool sol) { var r = soyunmaGovde == null ? null : soyunmaGovde.Q("raket-eli"); if (r != null) ElSec(r, sol); }   // EkranTuru: gerçek dokunuşun yolu
        string modelAday;   // vitrinde denenen, alınmamış model (Tüy yetiyorsa ikinci dokunuş alır)
        readonly Label[] modelAltL = new Label[Ayar.MODELLER.Length]; readonly VisualElement[] modelCi = new VisualElement[Ayar.MODELLER.Length];
        // Alt satır: sahip olunan modelde yok; kilitliyse seviye + fiyat, Tüy yetmiyorsa eksik, denenirken "yeniden dokun".
        string ModelAlt(int i)
        {
            string id = Ayar.MODELLER[i]; var gr = Ayar.gear; var mo = Kozmetik.Bul(Kozmetik.MODEL, id); var du = mo == null ? ModelDurum.Acik : Kozmetik.Durum(gr, Kozmetik.MODEL, id, Ayar.model);
            if (du == ModelDurum.Secili || du == ModelDurum.Acik) return null;
            if (du == ModelDurum.Kilitli) return L.T("Sv {0}", mo.sv) + " · " + mo.fiyat + " " + L.T("Tüy");
            if (gr.eko.tuy < mo.fiyat) return L.T("{0} Tüy gerekli", mo.fiyat);
            return modelAday == id ? L.T("Almak için yeniden dokun") : mo.fiyat + " " + L.T("Tüy");
        }
        void ModelCipleri(VisualElement c)
        {
            if (root.vitrin == null || root.vitrin.deneModel == null) modelAday = null;   // deneme bırakıldıysa (sekme/kategori) görmeden alma yok
            // 2026-11-30 (kesik öğe denetiminin ilk koşusu, r331): ×2 yazıda model çipleri sarmayıp ekranın sağından taşıyordu (Kedi 378..528,
            // Panda 536..686 / 375). Büyük yazıda öteki seçim satırları gibi alt alta (.secim), normal boyda değişmez.
            c.Add(Grup(L.T("Oyuncu modeli"))); var m = Satir(); m.AddToClassList("secim"); c.Add(m);
            for (int i = 0; i < Ayar.MODELLER.Length; i++)
            {
                modelAltL[i] = null;
                string id = Ayar.MODELLER[i]; if (!Ayar.ModelVar(id)) continue; if (!Ayar.ModelSecenek(id) && Ayar.model != id) continue;
                // 2026-11-20 ücretli modeller: sahip olunan çipe dokununca seçilir. Sahip olunmayan ilk dokunuşta aday olur, ikinci
                // dokunuşta alınır ve seçilir: tek dokunuşla Tüy harcanmaz. Seviye ya da Tüy yetmiyorsa alt satır nedenini söyler.
                // İnceleme 2026-11-20 22:10 (fikir 22:06 #2, #3): ilk dokunuş artık modeli vitrinde DENER (dosya başı kuralı "önce gör,
                // sonra karar ver"; kilitli ve Tüy'ü yetmeyen de denenir, alınamaz). Dolap gövdesi yeniden kurulmaz: yalnız çiplerin alt
                // satırı yazılır, figür bir kare sonra kurulur (dokunuş karesinde ağır iş yok, TAKILMA YOK).
                var gr = Ayar.gear; var mo = Kozmetik.Bul(Kozmetik.MODEL, id); var du = mo == null ? ModelDurum.Acik : Kozmetik.Durum(gr, Kozmetik.MODEL, id, Ayar.model);
                bool sahip = du == ModelDurum.Secili || du == ModelDurum.Acik, alinir = du == ModelDurum.Alinir && gr.eko.tuy >= mo.fiyat;
                string ad = L.T(Ayar.MODEL_AD[i]), alt = ModelAlt(i);
                var ci = Cip(ad, Ayar.model == id, () =>
                {
                    if (Ayar.model == id) return;
                    if (!sahip)
                    {
                        if (modelAday != id || !alinir) { ModelDene(id, m); return; }
                        if (!Kozmetik.Al(gr, Kozmetik.MODEL, id, Ayar.model)) return;
                        root.sfx.Yukselt(); Yerel.Hap("tick"); ustKirli = true; UstKur();
                    }
                    modelAday = null; Ayar.model = id; Ayar.KaydetSonra(); DenemeSil(); root.ModelDegisti(); karAlt = KarGecerli(id == "oyuncak" ? KAR_TIP : karAlt); KarakterOdakAyarla(); Tik(); SoyunmaGovdeKur(true);
                }, alt, true);
                if (alt != null) { modelAltL[i] = ci.Q<Label>(className: "dugme-alt"); modelCi[i] = ci; ModelSes(i); }
                ci.style.flexBasis = new StyleLength(new Length(40, LengthUnit.Percent)); m.Add(ci);
            }
        }
        // İkinci dokunuşta alınacak aday satın alma sesini basışta çalar (tek ses).
        void ModelSes(int i)
        {
            string id = Ayar.MODELLER[i]; var mo = Kozmetik.Bul(Kozmetik.MODEL, id); if (modelCi[i] == null) return;
            modelCi[i].EnableInClassList(SES_AL, mo != null && modelAday == id && Kozmetik.Durum(Ayar.gear, Kozmetik.MODEL, id, Ayar.model) == ModelDurum.Alinir && Ayar.gear.eko.tuy >= mo.fiyat);
        }
        void ModelDene(string id, VisualElement satir)
        {
            if (modelAday == id) return;
            modelAday = id;
            for (int i = 0; i < modelAltL.Length; i++)
                if (modelAltL[i] != null) { ModelSes(i); string a = ModelAlt(i); modelAltL[i].text = a; Erisim.Etiket(modelCi[i], L.T(Ayar.MODEL_AD[i]) + ", " + a, "dugme", false, false); }
            var vt = root.vitrin; if (vt == null) return;
            vt.deneModel = id;
            satir.schedule.Execute(() => { if (vt.deneModel == id) vt.Yenile(); });
        }
        void ModelUyari(VisualElement c)
        {
            int i = System.Array.IndexOf(Ayar.MODELLER, Ayar.model); string ad = L.T(i >= 0 ? Ayar.MODEL_AD[i] : Ayar.model);
            string metin = L.T("Şu an {0} modeli seçili. Ayakkabı modeli Oyuncak 3B ve Gerçekçi'de görünür, rengi burada da; seçimin kaydedilir.", ad);
            var kart = Kart("deneme-kart"); c.Add(kart); if (gez.sekme == Sekme.Soyunma) kart.AddToClassList("deneme-kart--dolap");
            kart.Add(Yazi(L.T("Ayakkabı modeli bu modelde görünmez"), 16, "kalin"));
            kart.Add(Yazi(metin, 14, "ipucu"));
            if (Ayar.ModelVar("rocketbox")) kart.Add(Dugme(L.T("Gerçekçi'ye geç"), () => { Ayar.model = "rocketbox"; Ayar.KaydetSonra(); root.ModelDegisti(); Tik(); SoyunmaGovdeKur(true); }, "dugme--birincil", null, 16));
            Erisim.Etiket(kart, L.T("Ayakkabı modeli bu modelde görünmez") + ". " + metin, "metin");
        }

        // Kozmetik öğenin durumu: yazı + simge (✓ seçili, kilit kilitli). Fiyatı 0 olan sahip öğe "Ücretsiz", alınmış "Senin".
        string KozDurum(string kat, KozmetikOge o, ModelDurum du, out Texture2D ik)
        {
            ik = null;
            if (du == ModelDurum.Secili) { ik = Ikonlar.Tik; return L.T("Seçili"); }
            if (du == ModelDurum.Acik) return o.fiyat == 0 ? L.T("Ücretsiz") : L.T("Senin");
            if (du == ModelDurum.Kilitli) { ik = Ikonlar.Kilit; return o.fiyat == 0 ? L.T("Sv {0}", o.sv) : L.T("Sv {0}", o.sv) + " · " + o.fiyat + " " + L.T("Tüy"); }
            return o.fiyat + " " + L.T("Tüy");
        }

        // Dokunuş: sahipse seç (kaydet), değilse vitrinde dene.
        void KozDokun(string kat, string id)
        {
            var gr = Ayar.gear;
            bool sahip = kat == "ayakkabi" ? gr.Sahip("ayakkabi", id) : Kozmetik.Sahip(gr, kat, id) || Ayar.KOZ[kat] == id;
            if (sahip) { KozSec(kat, id); Tik(); }
            else { Dene(kat, id); Tik(); }
        }
        void Dene(string kat, string id)
        {
            var vt = root.vitrin;
            vt.DeneYaz(kat, id); if (SevincKat(kat)) vt.Sevinc(SevOn(kat, id));
            vt.Yenile(); vt.Belir(kat); SoyunmaGovdeKur(true);
        }
        void DenemeBirak(string kat)
        {
            var vt = root.vitrin; vt.DeneYaz(kat, null); if (SevincKat(kat)) vt.Sevinc(SevOn(kat, Ayar.KOZ[kat]));
            vt.Yenile(); Tik(); SoyunmaGovdeKur(true);
        }
        void KozSec(string kat, string id) { KozSec(kat, id, true); }
        void KozSec(string kat, string id, bool govde)
        {
            var gr = Ayar.gear; var vt = root.vitrin;
            if (kat == "ayakkabi") { if (!gr.Sec("ayakkabi", id)) return; vt.deneAyk = null; Ayar.GearHesap(); }
            else { Ayar.DenemeIptal(kat); Ayar.KOZ[kat] = id; vt.DeneYaz(kat, null); if (SevincKat(kat)) vt.Sevinc(SevOn(kat, id)); }   // 2026-12-14: yeni seçim reklamlı denemeyi bitirir
            Ayar.KaydetSonra(); vt.Yenile(); vt.Belir(kat); kirli[(int)Sekme.Profil] = true; if (govde) SoyunmaGovdeKur(true);
        }
        // 2026-11-27 inceleme (fikir 17:06 #1, TAKILMA YOK): alım karesinde gövde (KozSec + Degisti) ve üst çubuk (UstKur + Degisti)
        // ikişer kez kuruluyordu, üstüne sevinç başlıyordu. Kombin "Hepsini al" (19 Kas) kalıbı: Degisti açık sekmeyi ve üst çubuğu
        // birer kez kurar; alt sayfa açıksa sekmeyi kurmaz, o zaman gövde ayrıca.
        void KozAl(string kat, string id)
        {
            var gr = Ayar.gear; bool ok = kat == "ayakkabi" ? gr.Al("ayakkabi", id) : Kozmetik.Al(gr, kat, id, Ayar.KOZ[kat]);
            if (!ok) return;
            root.sfx.Yukselt(); Yerel.Hap("tick"); KozSec(kat, id, false); Degisti(); if (gez.Ust != null) SoyunmaGovdeKur(true); AlimAni();
        }
        // Satın alma anı (2026-11-10, yasin: Dolap "göz alıcı değil"): eşya alınınca yalnız ses ve ✓ vardı, figür kıpırdamıyordu.
        // Artık figür kendi seçili sevincini bir kez yapar (yaklaşık 1,6 sn) ve boşta duruşa döner. Konfeti, parıltı, sayaç yok.
        // Hareketi azalt açıkken ve Sevinç sayfasında (figür zaten o hareketi döngüde yapıyor) çalışmaz.
        void AlimAni()
        {
            var vt = root.vitrin; if (vt == null || Ayar.reduce || karAlt == KAR_SEVINC || karAlt == KAR_RAKET) return;
            // Süre hareketin kendi döngüsü (PlayerView.ShowSevinc: dört harekette 2,4 sn, diğerlerinde 1,6): erken kesilirse figür
            // tepe pozdan boşta duruşa atlar. Yüz/ayak yakın planında kollar kadraj dışında kalır; an boyunca tüm boy, sonra geri.
            // Arka arkaya iki alımda ilk zamanlayıcı ikinciyi kesmesin diye sayaç.
            string sid = Ayar.KOZ[Kozmetik.SEVINC]; int ms = Mathf.RoundToInt(PlayerView.SevincSure(sid) * 1000);   // tek kaynak: dans da 2,4 sn
            int tok = ++alimTok, kat0 = karAlt;
            vt.Sevinc(null); vt.Sevinc(sid); if (vt.odak != Vitrin.TAM) vt.Odak(Vitrin.TAM);
            kok.schedule.Execute(() =>
            {
                if (tok != alimTok || root.vitrin == null || root.vitrin.sevinc != sid) return;
                if (gez.sekme == Sekme.Soyunma && karAlt == kat0) KarakterOdakAyarla(); else root.vitrin.Sevinc(null);
            }).StartingIn(ms);
        }
        int alimTok;

        // Deneme kartı: denenen öğe alınmamışsa (seçili ya da sahipse kart yok; dokunuş onu zaten seçmiştir).
        void DenemeKart(VisualElement c, string kat, string id, string ad, int fiyat, int sv, ModelDurum du, bool alOlur)
        {
            if (id == null || du == ModelDurum.Secili || du == ModelDurum.Acik) return;
            var kart = Kart("deneme-kart"); c.Add(kart);
            var bas = Satir("arali"); bas.pickingMode = PickingMode.Ignore; kart.Add(bas);
            // 2026-12-25 (r1093/r1106 iPad kilitli: "Sv 8 gerekli" dar yan panelde karttan taşıyordu): ad sarar ve küçülür, durum sağda bütün kalır.
            { var ba = Yazi(L.T("Deneniyor: {0}", L.T(ad)), 16, "kalin"); ba.style.whiteSpace = WhiteSpace.Normal; ba.style.flexShrink = 1f; ba.style.minWidth = 0; SozcukSigdir(ba); bas.Add(ba); }
            var dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; dr.style.flexShrink = 0f; dr.style.marginLeft = 8; bas.Add(dr);
            if (du == ModelDurum.Kilitli) { dr.Add(Ikon(Ikonlar.Kilit, 14, SOLUK)); }
            var dy = Yazi(du == ModelDurum.Kilitli ? L.T("Sv {0} gerekli", sv) : fiyat + " " + L.T("Tüy"), 12, "durum-kilit"); dy.style.marginLeft = 4; dr.Add(dy);
            Erisim.Etiket(kart, L.T("Deneniyor: {0}", L.T(ad)) + ", " + (du == ModelDurum.Kilitli ? L.T("Sv {0} gerekli", sv) : fiyat + " " + L.T("Tüy")), "metin");
            // 2026-10-31 (K4): Dolap'ta satın alma düğmesi alttaki sabit çubukta (Kombin.cs DenemeCubukKur); kart bilgi ve geri
            // alma için. Atölye'nin taban bölümünde alt çubuk yok, düğme kartta kalır.
            string cta = L.T("{0} · {1} Tüy ile al", L.T(ad), fiyat);
            if (gez.sekme == Sekme.Soyunma)
            {
                if (du == ModelDurum.Kilitli) kart.Add(Yazi(L.T("Sv {0}'da açılır · seviye atladıkça", sv), 12, "ipucu"));
                else if (!alOlur) kart.Add(Yazi(L.T("{0} Tüy daha gerekli", fiyat - Ayar.gear.eko.tuy), 12, "ipucu"));
            }
            else if (du == ModelDurum.Kilitli) kart.Add(Pasif(cta, L.T("Sv {0}'da açılır · seviye atladıkça", sv)));
            else if (alOlur) kart.Add(Sesli(Dugme(cta, () => KozAl(kat, id), "dugme--birincil", L.T("Bir kez alınır, hep senin"), 16), SES_AL));
            else kart.Add(HedefDugme(kat, id, fiyat - Ayar.gear.eko.tuy, L.T("{0} Tüy daha gerekli", fiyat - Ayar.gear.eko.tuy), Degisti));
            ReklamDenemeDugme(kart, kat, id, du);   // 2026-12-14 reklam paketi 3: "Bir maç giy · reklam izle" (ReklamYerleri.cs)
            kart.Add(Dugme(L.T("Denemeyi bırak"), () => DenemeBirak(kat), "deneme-birak"));
        }

        // ---- Tip: 2×2 kart ----
        void TipSayfa(VisualElement c)
        {
            var gr = Ayar.gear; string sec = Ayar.KOZ[Kozmetik.TIP], dn = root.vitrin.deneTip;
            ModelCipleri(c);
            c.Add(Grup(L.T("Beden tipi · {0}", L.T(Kozmetik.Oge(Kozmetik.TIP, sec).ad))));
            c.Add(Yazi(L.T("Yalnız görünüş: maçta boy ve kol uzunluğu fark etmez. Sahip olduğun tipler arasında geçiş ücretsiz."), 12, "soluk"));
            var iz = Satir("izgara"); iz.AddToClassList("koz-izgara"); c.Add(iz);
            foreach (var o in Kozmetik.Gosterim(Kozmetik.TIP))
            {
                var du = Kozmetik.Durum(gr, Kozmetik.TIP, o.id, sec); string id = o.id; Texture2D ik; string durum = KozDurum(Kozmetik.TIP, o, du, out ik);
                var k = Kart("koz-kart"); k.AddToClassList("dugme"); if (du == ModelDurum.Secili) k.AddToClassList("secili"); if (du == ModelDurum.Kilitli) k.AddToClassList("kilitli"); if (dn == o.id) k.AddToClassList("denenen");
                k.Add(Yazi(L.T(o.ad), 16, "kalin")); if (!string.IsNullOrEmpty(o.n)) k.Add(Yazi(L.T(o.n), 12, "ipucu"));
                var dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; dr.style.flexWrap = Wrap.Wrap; k.Add(dr); if (ik != null) { var i = Ikon(ik, 13, du == ModelDurum.Secili ? TURUNCU : SOLUK); i.style.marginRight = 4; dr.Add(i); }   // r55: " · deneniyor" dar kartta alta sarar
                { var dyz = Yazi(durum, 12, du == ModelDurum.Secili ? "durum-gecti" : "durum-kilit"); dyz.style.minWidth = 28; dyz.style.whiteSpace = WhiteSpace.Normal; dyz.style.flexShrink = 1f; dyz.style.maxWidth = Length.Percent(100); SozcukSigdir(dyz); dr.Add(dyz); }   // 2026-12-25 (r1089 iPad kilitli: "Sv 8 gerekli" karttan taşıyordu) sözcük arasından sarar; 2026-12-24: dar kartta Tayca "ฟรี" 15 birime inip harf harf diziliyordu
                if (dn == o.id && du != ModelDurum.Secili) dr.Add(Yazi(" · " + L.T("deneniyor"), 12, "durum-simdi"));
                k.AddManipulator(new Clickable(() => KozDokun(Kozmetik.TIP, id)));
                Erisim.Etiket(k, L.T("Beden tipi") + ", " + L.T(o.ad) + ", " + durum + (dn == o.id ? ", " + L.T("deneniyor") : ""), "dugme", du == ModelDurum.Secili);
                iz.Add(k);
            }
            var hvo = Kozmetik.Bul(Kozmetik.TIP, dn ?? sec); if (hvo != null && hvo.aks != null) c.Add(Yazi(L.T("Bu tipte saç ve ten rengi görünmez. Kulak ya da anten şapkanın, kuyruk bel eşyasının altında kalır."), 12, "soluk"));   // 2026-11-15 hayvan tipi: neyin neden görünmediği yazılır
            if (dn != null) { var o = Kozmetik.Oge(Kozmetik.TIP, dn); DenemeKart(c, Kozmetik.TIP, dn, o.ad, o.fiyat, o.sv, Kozmetik.Durum(gr, Kozmetik.TIP, dn, sec), Kozmetik.AlOlur(gr, Kozmetik.TIP, dn, sec)); }
        }

        // ---- Saç: 5 sütunlu biçim ızgarası + renk sırası ----
        void SacSayfa(VisualElement c)
        {
            var gr = Ayar.gear; string sec = Ayar.KOZ[Kozmetik.SAC], dn = root.vitrin.deneSac; int sv = gr.Seviye();
            c.Add(Grup(L.T("Saç modeli · {0}", L.T(Kozmetik.Oge(Kozmetik.SAC, dn ?? sec).ad))));
            // 2026-11-15 inceleme #1: hayvan/robot tipindeyken saç kafanın altında kalır; uyarı yalnız Beden sayfasındaydı, oyuncu Saç'a
            // geçip 1.800+ Tüy'lük tipin ardından görünmeyecek saç alabiliyordu ("bozuk"). Sayfanın başında neden + Beden'e dönüş, kartlar
            // soluk ama denenebilir; Al engellenmez (insan tipine dönünce görünür). Vitrinde geçici insan tipi denemesi YAPMA (şimdilik):
            // tip değişimi vitrinde tam yeniden kurulum.
            var tipO = Kozmetik.Bul(Kozmetik.TIP, root.vitrin.deneTip ?? Ayar.KOZ[Kozmetik.TIP]); bool sacGizli = tipO != null && tipO.aks != null;
            if (sacGizli) c.Add(Dugme(L.T("{0} tipinde saç görünmez", L.T(tipO.ad)) + "  ›", () => KategoriSec(KAR_TIP), null, L.T("Beden tipini değiştir"), 14));
            var iz = Satir("izgara"); iz.AddToClassList("koz-izgara"); c.Add(iz); int ks = 0;
            foreach (var o in Kozmetik.Gosterim(Kozmetik.SAC))
            {
                var du = Kozmetik.Durum(gr, Kozmetik.SAC, o.id, sec); string id = o.id; Texture2D ik; string durum = KozDurum(Kozmetik.SAC, o, du, out ik);
                var k = Kart("sac-kare"); k.AddToClassList("dugme"); if (du == ModelDurum.Secili) k.AddToClassList("secili"); if (du == ModelDurum.Kilitli) k.AddToClassList("kilitli"); if (dn == o.id) k.AddToClassList("denenen");
                if (sacGizli) k.style.opacity = .6f;
                { var ay = Yazi(L.T(o.ad), 12, "kalin"); SozcukSigdir(ay); k.Add(ay); } KucukResim(k, Kozmetik.SAC, id, ks++, 72);   // 2026-12-22 (r506): üçlü ızgara, uzun ad küçülür, harf ortasından bölünmez
                var dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; dr.style.flexWrap = Wrap.Wrap; k.Add(dr); if (ik != null) { var i = Ikon(ik, 11, du == ModelDurum.Secili ? TURUNCU : SOLUK); i.style.marginRight = 4; dr.Add(i); }   // r55: " · deneniyor" dar kartta alta sarar
                { var sy = Yazi(du == ModelDurum.Kilitli ? L.T("Sv {0}", o.sv) : durum, 12, du == ModelDurum.Secili ? "durum-gecti" : "durum-kilit"); if (du == ModelDurum.Kilitli) sy.style.whiteSpace = WhiteSpace.NoWrap; dr.Add(sy); }   // 2026-12-27: "Lv 12" iki satıra bölünüyordu
                k.AddManipulator(new Clickable(() => KozDokun(Kozmetik.SAC, id)));
                Erisim.Etiket(k, L.T("Saç modeli") + ", " + L.T(o.ad) + ", " + durum + (dn == o.id ? ", " + L.T("deneniyor") : ""), "dugme", du == ModelDurum.Secili);
                iz.Add(k);
            }
            var go = Kozmetik.Oge(Kozmetik.SAC, dn ?? sec);
            if (go != null && !go.bant && Ayar.gear.bant != "yok") c.Add(Yazi(L.T("{0} saçta kafa bandı görünmez (saçın içinde kalır); bandın etkisi sürer.", L.T(go.ad)), 12, "soluk"));
            if (dn != null) { var o = Kozmetik.Oge(Kozmetik.SAC, dn); DenemeKart(c, Kozmetik.SAC, dn, o.ad, o.fiyat, o.sv, Kozmetik.Durum(gr, Kozmetik.SAC, dn, sec), Kozmetik.AlOlur(gr, Kozmetik.SAC, dn, sec)); }
            var l = new List<Ornek>(); foreach (var o in Karakter.Gorunum("sac")) l.Add(new Ornek { id = o.id, ad = o.ad, renk = o.renk, parla = o.parla, acik = sv >= o.sv, neden = L.T("Sv {0} gerekli", o.sv), kisa = L.T("Sv {0}", o.sv) });
            if (go != null && go.aks != null && go.aks.StartsWith("cp_")) c.Add(Yazi(L.T("{0} kendi renkleriyle gelir, saç rengi bu saçı değiştirmez.", L.T(go.ad)), 12, "soluk"));
            OrnekSira(c, L.T("Saç rengi"), l, Ayar.GORUNUM["sac"], id => { Ayar.GORUNUM["sac"] = id; Ayar.KaydetSonra(); }, true, false);
        }

        // ---- Ayakkabı tabanı (Oyun segmenti, 2026-10-30): seçili/denenen ayakkabı kartı (5 çubuk) + model satırları ----
        // Güç taşıyan yuva burada; figürde görünen model ve rengi Görünüm › Ayakkabı'da (yalnız görünüş).
        void TabanBolum(VisualElement c)
        {
            var gr = Ayar.gear; string dn = root.vitrin.deneAyk, gos = dn ?? gr.ayakkabi; int sv = gr.Seviye();
            var m = Gear.GEAR["ayakkabi"][gos];
            // 2026-11-13 inceleme #7: denemede ▲/▼ giydiğine göre ("şu an giydiğimden iyi mi"); nötre göre ▲ gören oyuncu
            // giydiğinden kötü ayakkabıyı iyileştirme sanabiliyordu. Deneme yokken eski kural (nötre göre); denenen = giyili ise ok yok.
            int[] notr = dn == null ? Gear.AyakkabiCubuklar(Gear.GEAR["ayakkabi"][Gear.Varsayilan("ayakkabi")])
                : dn == gr.ayakkabi ? null : Gear.AyakkabiCubuklar(Gear.GEAR["ayakkabi"][gr.ayakkabi]);
            var du0 = gr.Durum("ayakkabi", gos);
            var kart = Kart("model-kart"); kart.AddToClassList(dn != null && du0 != ModelDurum.Secili ? "denenen" : "secili"); c.Add(kart);
            var bas = Satir("arali"); bas.pickingMode = PickingMode.Ignore; kart.Add(bas); bas.Add(Yazi(L.T(m.ad), 16, "kalin"));
            var dr0 = Satir("rakip-satir"); dr0.pickingMode = PickingMode.Ignore; bas.Add(dr0);
            if (du0 == ModelDurum.Secili) dr0.Add(Ikon(Ikonlar.Tik, 14, TURUNCU));
            dr0.Add(Yazi(du0 == ModelDurum.Secili ? L.T("Seçili") : L.T("deneniyor"), 12, du0 == ModelDurum.Secili ? "durum-gecti" : "durum-simdi"));
            kart.Add(Yazi(L.T(m.n), 14, "ipucu"));
            CubukKart(kart, Gear.AyakkabiCubuklar(m), notr, false, Gear.AYK_CUBUK_AD);
            Erisim.Etiket(kart, L.T("Ayakkabı") + ", " + L.T(m.ad) + ", " + L.T(m.n) + ", " + (du0 == ModelDurum.Secili ? L.T("Seçili") : L.T("deneniyor")), "metin", du0 == ModelDurum.Secili);
            if (dn != null) DenemeKart(c, "ayakkabi", dn, m.ad, m.fiyat, m.sv, du0, gr.AlOlur("ayakkabi", dn));
            c.Add(Yazi(L.T("Çubuklar ayakkabıyı anlatır, 50 nötr. En iyi ayakkabı yok: her birinin artısı ve eksisi var. Takımın Çabukluk ve Dayanıklılık çubuğuna da girer."), 15, "soluk"));
            c.Add(Grup(L.T("Modeller")));
            foreach (var a in Gear.GEAR["ayakkabi"].Values)
            {
                var du = gr.Durum("ayakkabi", a.id); string id = a.id;
                var r = Kart("ayk-satir"); r.AddToClassList("dugme"); if (du == ModelDurum.Secili) r.AddToClassList("secili"); if (du == ModelDurum.Kilitli) r.AddToClassList("kilitli"); if (dn == a.id) r.AddToClassList("denenen"); c.Add(r);
                var b = Satir("arali"); b.pickingMode = PickingMode.Ignore; r.Add(b); b.Add(Yazi(L.T(a.ad), 16, "kalin"));
                var dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; b.Add(dr); string durum;
                if (du == ModelDurum.Secili) { dr.Add(Ikon(Ikonlar.Tik, 14, TURUNCU)); durum = L.T("Seçili"); }
                else if (du == ModelDurum.Kilitli) { dr.Add(Ikon(Ikonlar.Kilit, 14, SOLUK)); durum = L.T("Sv {0}", a.sv) + " · " + a.fiyat + " " + L.T("Tüy"); }
                else if (du == ModelDurum.Alinir) durum = a.fiyat + " " + L.T("Tüy"); else durum = a.fiyat == 0 ? L.T("Ücretsiz") : L.T("Senin");
                var dy = Yazi(durum, 12, du == ModelDurum.Secili ? "durum-gecti" : "durum-kilit"); dy.style.marginLeft = 4; dr.Add(dy);
                r.Add(Yazi(L.T(a.n), 12, "ipucu"));
                r.AddManipulator(new Clickable(() => KozDokun("ayakkabi", id)));
                Erisim.Etiket(r, L.T("Ayakkabı") + ", " + L.T(a.ad) + ", " + L.T(a.n) + ", " + durum + (dn == a.id ? ", " + L.T("deneniyor") : ""), "dugme", du == ModelDurum.Secili);
            }
        }

        // ---- Ayakkabı görünüşü (Görünüm): figürde hangi model görünsün (sahip olunanlar), rengi ----
        // "Tabanla aynı" varsayılan: eski kayıtta görünüş değişmez. Alınmamış model burada alınmaz (fiyatı ve gücü tabanda,
        // Oyun'da); satırı nedenini yazar ve Oyun'a götürür.
        void AyakkabiSayfa(VisualElement c)
        {
            var gr = Ayar.gear; int sv = gr.Seviye(); string gor = Ayar.AykGorunum;
            // 2026-11-14 Ayakkabı görünümü (Tüy ile; güç ekipmanda kalır): sayfanın başında, çünkü ayakkabı sayfasına gelen önce
            // görünüş arıyor. Ekipman modeli ve renk aşağıda aynı kaldı; görünüm seçiliyken onlar figürde görünmez (yazı söyler).
            KozIzgara(c, Kozmetik.AYAK, "Ayakkabı görünümü", root.vitrin.deneAyak);
            // 2026-11-15 inceleme #4 (kısmi): görünüm takılıyken (ya da deneniyorken) model ve renk figürde görünmüyor ama iki satır
            // ve iki uzun açıklama açık kalıyordu; üç "görünüş" kavramı aynı sayfada. Şimdi tek satır + Oyun düğmesi; "Görünüm yok"
            // seçilince model ve renk satırları gelir. Kayıt anahtarları (AYK_GOR, KOZ["ayak"]) aynı; tek ızgara birleşimi şimdilik yok.
            string takili = root.vitrin.deneAyak ?? Ayar.KOZ[Kozmetik.AYAK];
            if (Aksesuar.Var(takili))
            {
                c.Add(Yazi(L.T("Yalnız görünüş: hız ve uzanma tabandaki ayakkabıdan. Model ve renk \"Görünüm yok\" seçilince görünür."), 12, "soluk"));
                c.Add(TekSatir(Dugme(L.T("Ayakkabı tabanı · Oyun"), () => { Tik(); SoyunmaSegment(0); }, null, L.T("Güç, fiyat ve çubuklar orada"), 14)));
                return;
            }
            // 2026-11-20 inceleme (fikir 07:06 #6, §7 sadelik): "güç değişmez" üç kez söyleniyordu (iki paragraf + düğme); tek soluk
            // satır kaldı (görünüm takılıyken kullanılan cümle), yol düğmede.
            c.Add(Yazi(L.T("Yalnız görünüş: hız ve uzanma tabandaki ayakkabıdan. Model ve renk \"Görünüm yok\" seçilince görünür."), 12, "soluk"));
            c.Add(Grup(L.T("Ayakkabı modeli · {0}", L.T(Gear.GEAR["ayakkabi"][gor].ad))));
            var cp = Satir("secim"); c.Add(cp);   // sarma USS'te: .satir sarar, büyük yazıda .secim tek sütun (satır içi sarma ikinci sütunu ekranın dışına atıyordu)
            // 2026-12-27: sekiz çip tek satıra sıkışıyordu ("Klasik kort" 54>35, "Atölye'de" ortadan bölünüyordu; esas genişlik 0 olunca sarma hiç devreye
            // girmiyor). Üçlü, dar sütunda ikili ızgara; ad sözcük arasından iki satıra iner.
            System.Action<VisualElement> koy = d => { d.AddToClassList("cip--model"); cp.Add(d); };
            koy(Cip(L.T("Tabanla aynı"), Ayar.AYK_GOR == "taban", () => { Ayar.AYK_GOR = "taban"; Ayar.KaydetSonra(); root.vitrin.Yenile(); SoyunmaGovdeKur(true); }, null, true));
            foreach (var a in Gear.GEAR["ayakkabi"].Values)
            {
                string id = a.id; bool sahip = gr.Sahip("ayakkabi", id), sec = Ayar.AYK_GOR != "taban" && gor == id;
                if (sahip) koy(Cip(L.T(a.ad), sec, () => { Ayar.AYK_GOR = id; Ayar.KaydetSonra(); root.vitrin.Yenile(); SoyunmaGovdeKur(true); }, null, true));
                // 2026-11-21 inceleme (fikir 12:06 #1): alınmamış model hiç görünmüyordu; sayfanın "önce gör" kuralının tek istisnasıydı.
                // Şimdi çip "Atölye'de" alt yazısıyla durur; dokunuş Atölye'deki tabanda figürde dener (güç ve fiyat orada, satın alma
                // da orada: 15 Kas kararı, güç taşıyan yuva Dolap'ta alınmaz). Dolap'ta deneAyk kurulmaz, alt çubuk satın alma önermez.
                else koy(Cip(L.T(a.ad), false, () => { SoyunmaSegment(0); Dene("ayakkabi", id); }, L.T("Atölye'de"), true));
            }
            c.Add(TekSatir(Dugme(L.T("Ayakkabı tabanı · Oyun"), () => { Tik(); SoyunmaSegment(0); }, null, L.T("Güç, fiyat ve çubuklar orada"), 14)));
            var l = new List<Ornek>(); foreach (var o in Karakter.Gorunum("ayakkabi")) l.Add(new Ornek { id = o.id, ad = o.ad, renk = o.renk, acik = sv >= o.sv, neden = L.T("Sv {0} gerekli", o.sv), kisa = L.T("Sv {0}", o.sv) });
            OrnekSira(c, L.T("Ayakkabı rengi"), l, Ayar.GORUNUM["ayakkabi"], id => { Ayar.GORUNUM["ayakkabi"] = id; Ayar.KaydetSonra(); }, true, false);
        }

        // Kartın üstüne öğe takılı baş portresi (Portre.Dene). Önbellekteyse hemen; değilse kart sırasına göre 1 karede bir çizilir
        // (17 saçı aynı karede kurmak sayfa açılışını takıltırdı). Hareketi azalt açıksa da aynı: belirme geçişsiz.
        void KucukResim(VisualElement k, string kat, string id, int sira, float px)
        {
            var im = new Image { scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; im.AddToClassList("koz-resim");
            im.style.height = px; k.Insert(0, im);
            var hazir = Portre.DeneHazir(kat, id); if (hazir != null) { im.image = hazir; return; }
            im.AddToClassList("koz-resim--bekle");
            // 2026-10-31 (Unity incelemesi, Orta): her küçük resim ana iş parçacığında bir FBX figürü kurup çiziyor. Önceden
            // sıraya göre 34 ms arayla hepsi (17 saç) çiziliyordu; kaydırırken kare kaçabiliyordu. Artık yalnız görünen kart
            // çizilir ve bütün ızgara için en çok ~45 ms'de bir resim (kare başına en çok bir figür); görünmeyen bekler.
            // 2026-11-19 inceleme (fikir 22:06 #4): eskiden bekleyen her resim kendi 20 Hz zamanlayıcısını çalıştırıyordu; uzun bir
            // ızgarada aşağıda bekleyen onlarca kart sayfa açık kaldıkça yoklanıyor, menü boştayken de uyanık kalıyordu. Artık tek
            // kuyruk + tek zamanlayıcı (kok üstünde): sırayla tarar, görünen ilkini çizer, kuyruk boşalınca durur. "Kare başına en çok
            // bir figür" kuralı aynı. `sira` artık kuyruğa giriş sırası (çağıranlar zaten kart sırasıyla çağırıyor).
            KucukSiraya(im, kat, id);
        }
        void KucukSiraya(Image im, string kat, string id)
        {
            kucukKuyruk.Add(new KucukIs { im = im, kat = kat, id = id });
            if (kucukZaman == null) kucukZaman = kok.schedule.Execute(() => { float t = Time.realtimeSinceStartup; KucukTara(); Tani("kucuk", t); }).Every(50); else kucukZaman.Resume();
        }
        struct KucukIs { public Image im; public string kat, id; }
        readonly List<KucukIs> kucukKuyruk = new List<KucukIs>();
        IVisualElementScheduledItem kucukZaman; int kucukBos;
        void KucukUyandir() { if (kucukZaman != null && kucukKuyruk.Count > 0) kucukZaman.Resume(); }
        void KucukTara()
        {
            float simdi = Time.realtimeSinceStartup;
            // 2026-11-26 inceleme (fikir 12:06 #2, takılma): parmak ızgarayı kaydırırken her yeni görünen kart ana iş parçacığında bir
            // FBX figürü kuruyordu; kare kaçışı tam akıcılığın en çok görüldüğü anda. Sayfa son 120 ms içinde kaydıysa çizim beklenir,
            // durunca sıradaki görünen çizilir (iOS koleksiyon görünümü kalıbı). Tek ofset karşılaştırması, ayırma yok.
            // 2026-12-01 inceleme (fikir 22:06 #3, pil): kuyrukta yalnız ekran dışı ya da gizli kart kalınca (ızgaranın altı, başka sekme)
            // zamanlayıcı Dolap'tan çıkınca da 20 Hz uyanık kalıyordu. Sayfa durgunken 1 sn (20 adım) görünen iş çıkmazsa durur (yeni
            // kurulan sayfanın yerleşimi bu sürede oturur); kaydırma ya da kaydırma alanının yerleşimi değişince (sekmeye dönüş)
            // SoyunmaOdasi'ndaki iki kanca, yeni kart gelince KucukSiraya yeniden başlatır.
            // 2026-12-05 inceleme (fikir 02:09 #4): seviye yolu gibi alt sayfalar .22 sn translate ile girerken kuyruktaki 4-5 figür
            // çizimi tam o kayışa düşüyordu. Alt sayfa son .3 sn içinde açıldıysa çizim bekler (tek float karşılaştırması).
            bool bekle = simdi - sonKucuk < .045f || gecisVar || simdi - altAcildi < .3f || Kayiyor(simdi), cizdi = false;
            if (!bekle)
                for (int i = 0; i < kucukKuyruk.Count; i++)
                {
                    var j = kucukKuyruk[i];
                    if (j.im.panel == null) { kucukKuyruk.RemoveAt(i); i--; continue; }   // sayfa kapandı ya da yeniden kuruldu
                    var gid = j.im.userData as string; if (gid != null && (gid != j.id || Gizli(j.im))) { kucukKuyruk.RemoveAt(i); i--; continue; }   // yuva başka eşyaya geçti ya da yuvalar gizli (sonraki tazelemede yeniden girer; gizli iş zamanlayıcıyı uyanık tutmasın)
                    if (!Gorunur(j.im)) continue;
                    kucukKuyruk.RemoveAt(i); sonKucuk = simdi; j.im.image = Portre.Dene(j.kat, j.id); j.im.RemoveFromClassList("koz-resim--bekle"); if (j.im.ClassListContains("sv-yol-resim")) ResimBelir(j.im); cizdi = true; break;
                }
            kucukBos = bekle || cizdi ? 0 : kucukBos + 1;
            if (kucukKuyruk.Count == 0 || kucukBos >= 20) { kucukBos = 0; kucukZaman.Pause(); }
        }
        static float sonKucuk = -1, altAcildi = -10;
        // 2026-12-05 inceleme (fikir 02:09 #5): seviye yolu resmi boş kutudan tek karede çıkıyordu; kuyruktan gelen resim Kariyer'deki
        // YuzBelir gibi .15 sn opaklıkla belirir (önbellekten hazır gelen anında). Yalnız opacity, bir kez; hareketi azaltta anında.
        static void ResimBelir(VisualElement im)
        {
            if (Ayar.reduce) return;
            im.style.opacity = 0f; im.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("opacity") };
            im.style.transitionDuration = new List<TimeValue> { new TimeValue(.15f, TimeUnit.Second) };
            im.schedule.Execute(() => im.style.opacity = 1f).StartingIn(16);
        }
        static bool Gizli(VisualElement e) { for (; e != null; e = e.parent) if (e.resolvedStyle.display == DisplayStyle.None) return true; return false; }
        ScrollView kaySv; Vector2 kayOf; float kayZaman = -1;
        bool Kayiyor(float simdi)
        {
            var sv = soyunmaKaydir; if (sv == null) return false; var of = sv.scrollOffset;
            if (sv != kaySv) { kaySv = sv; kayOf = of; return false; }   // yeni kurulan sayfa: ilk bakış hareket sayılmaz
            if ((of - kayOf).sqrMagnitude > .25f) { kayOf = of; kayZaman = simdi; }
            return simdi - kayZaman < .12f;
        }
        // Kaydırma alanının görünen kısmıyla kesişiyor mu (alan yoksa panel). Biraz pay: hemen altındaki satır da hazırlansın.
        static bool Gorunur(VisualElement e)
        {
            var wb = e.worldBound; if (float.IsNaN(wb.width) || wb.width <= 0) return false;
            VisualElement p = e.parent; while (p != null && !(p is ScrollView)) p = p.parent;
            var alan = p is ScrollView sv ? sv.contentViewport.worldBound : e.panel.visualTree.worldBound;
            alan.yMin -= 40; alan.yMax += 120;
            return wb.Overlaps(alan);
        }

        // ---- Şapka ve yüz aksesuarı: 2 sütunlu kart ızgarası (Tip sayfasıyla aynı akış: dokun = dene, sahipse seç) ----
        static bool SevincKat(string kat) { return kat == Kozmetik.SEVINC || kat == Kozmetik.MAC_SONU || kat == Kozmetik.SMAC; }
        // Vitrin önizleme kimliği: smaç hareketi sevinçlerle aynı kanaldan oynar, "smac:" önekiyle ayrılır (Vitrin.sevinc).
        static string SevOn(string kat, string id) { return kat == Kozmetik.SMAC && id != null ? "smac:" + id : id; }
        // ---- Sevinç (2026-11-01): sayı sevinci + maç sonu; karta dokunmak vitrinde hareketi oynatır (dene), sahipse seçer ----
        void SevincSayfa(VisualElement c)
        {
            KozIzgara(c, Kozmetik.SEVINC, "Sayı sevinci", root.vitrin.deneSevinc, false);
            c.Add(Yazi(L.T("Sayıyı kazanınca, sayılar arasında bir an."), 15, "soluk"));
            KozIzgara(c, Kozmetik.MAC_SONU, "Maç sonu", root.vitrin.deneMacSonu, false);
            c.Add(Yazi(L.T("Maçı kazanınca. Kaybedince oyuncun raketini rakibe kaldırıp \"iyi oyundu\" der."), 15, "soluk"));
            // 2026-11-20 inceleme (fikir 02:06 #7): "yalnız görünüştür, oyunu etkilemez" kategori rozeti (KozIzgara) zaten söylüyor; tekrar kalktı.
            c.Add(Yazi(L.T("Rakip de sayı alınca kendi sevincini yapar."), 15, "soluk"));
            // 2026-11-10 smaç hareketi (Kozmetik.SMAC): Tüy ile satılmaz, seviyeyle açılır; kartta fiyat yerine yalnız seviye yazar (KozDurum).
            KozIzgara(c, Kozmetik.SMAC, "Smaç hareketi", root.vitrin.deneSmac, false);
            c.Add(Yazi(L.T("Sıçrayarak smaçta havadaki duruşun. Seviyeyle açılır, Tüy ile alınmaz; vuruşun gücünü değiştirmez."), 12, "soluk"));
        }
        // Nadirlik yazıyla (renk yalnız destek, HIG renk körlüğü): Sıradan · Nadir · Destansı · ◆ Mistik (✦ fontta yok; ◆ SEMBOL listesinde).
        static string NadirAd(string n)
        {
            switch (n) { case "siradan": return L.T("Sıradan"); case "nadir": return L.T("Nadir"); case "destansi": return L.T("Destansı"); case "mistik": return "◆ " + L.T("Mistik"); default: return null; }
        }
        // 2026-12-19: set listesi tek yerde (Core/Koleksiyon; albüm ve set ödülü de oradan okur).
        static readonly string[] SET_ID = Koleksiyon.SET_ID, SET_AD = Koleksiyon.SET_AD;   // 2026-11-13 beşinci set: Tatlıcı (yiyecek); 2026-11-21 altıncı: Kort (tüy top, raket çantası, havlu)
        readonly Dictionary<string, string> kozSet = new Dictionary<string, string>(); const string SENIN = "_senin";
        readonly HashSet<string> yilbasiAcildi = new HashSet<string>();   // yılbaşı döneminde set şeridi her bölümde bir kez Yılbaşı ile açılır
        void KozIzgaraIc(VisualElement c, string kat, string baslik, string dn, bool resim)
        {
            var gr = Ayar.gear; string sec = Ayar.KOZ[kat];
            string su; kozSet.TryGetValue(kat, out su); var tum = Kozmetik.Gosterim(kat); bool setVar = false;
            // 2026-11-22 inceleme (fikir 02:06 #3, r240 Ayakkabı görünümü): her seti tek eşya olan küçük bölümde süzgeç iki satır çip
            // olup ızgarayı katın altına itiyordu; tek eşyalı seti süzmek hiçbir kartı ayırmaz. Süzgeç yalnız bölüm üç ızgara satırını (9)
            // aşıyor ve en az bir set iki ya da daha çok eşya taşıyorsa çizilir; çizilmezse (eski) süzgeç seçimi de yok sayılır.
            if (tum.Length > 9) { var say = new Dictionary<string, int>(); foreach (var o in tum) if (o.koleksiyon != null) { int n; say.TryGetValue(o.koleksiyon, out n); say[o.koleksiyon] = ++n; if (n >= 2) { setVar = true; break; } } }
            // 2026-11-30 inceleme (fikir 22:07 #2): 40+ kartlık bölümde sahip olunan 3-5 eşya katalog sırasında dağınıktı; Dolap'ın en sık
            // işi "sahip olduğumu giy". Şeridin başında "Senin n" çipi (Hepsi'nin yanında) yalnız sahip olunanları + seçiliyi gösterir.
            // Şerit büyük bölümde (9+) en az bir sahip eşya varken de çizilir; set çipleri yine yalnız setVar iken. Seçim kaydedilmez.
            int senN = 0; if (tum.Length > 9) foreach (var o in tum) if (Kozmetik.Sahip(gr, kat, o.id)) senN++;
            bool seritVar = setVar || (senN >= 1 && senN < tum.Length);
            if (!seritVar || (su == SENIN && senN == 0)) su = null;
            // 2026-12-17 yılbaşı dönemi: bölüm bu oturumda ilk kez açılıyorsa ve en az iki Yılbaşı eşyası taşıyorsa şerit Yılbaşı
            // çipiyle gelir. Bir kez yapılır: oyuncu Hepsi'ye dönerse öyle kalır. Satışı ya da fiyatı değiştirmez (Core/Etkinlik).
            if (setVar && su == null && yilbasiAcildi.Add(kat) && !EkranTuru.Acik && Etkinlik.Yilbasi(System.DateTime.Now))   // ekran turu (mağaza görseli) tarihe bağlı değişmesin
            { int yn = 0; foreach (var o in tum) if (o.koleksiyon == Etkinlik.YILBASI) yn++; if (yn >= 2) { su = Etkinlik.YILBASI; kozSet[kat] = su; } }
            if (seritVar)
            {
                // 2026-11-30 inceleme (fikir 02:06 #1, r330 Şapka): beş set çipi iki satıra sarıp yarım açık sayfada ızgarayı tamamen
                // aşağı itiyordu (eşya seçmeye gelen oyuncu tek kart görmüyordu). Şerit tek satır, yatay kayar (Raket parça şeridiyle
                // aynı kalıp); sağda yarım görünen çip devamı olduğunu söyler, seçili çip görünür alana getirilir. Büyük yazıda da sarma yok.
                var csk = new ScrollView(ScrollViewMode.Horizontal); csk.AddToClassList("koz-set-kaydir");
                csk.horizontalScrollerVisibility = ScrollerVisibility.Hidden; csk.verticalScrollerVisibility = ScrollerVisibility.Hidden; c.Add(csk);
                var cs = Satir("koz-set"); csk.Add(cs); VisualElement csSec = null; System.Action yenile = () =>
                {
                    c.Clear(); KozIzgaraIc(c, kat, baslik, dn, resim);
                    // 2026-11-22 inceleme (fikir 02:06 #7): yeni ızgara bir karede değişiyordu, süzgecin neyi ayırdığı hissedilmiyordu.
                    // Yalnız ızgara .12 sn opacity ile belirir (yerleşim yok, kademe yok); Hareketi azaltta solgun sınıfı hiç eklenmez (eklenirse ızgara bir kare boş kalırdı).
                    var yeni = c.Q(className: "koz-izgara"); if (yeni != null && !Ayar.reduce) { yeni.AddToClassList("koz-solgun"); yeni.schedule.Execute(() => yeni.RemoveFromClassList("koz-solgun")).StartingIn(16); }
                };
                var hc = Cip(L.T("Hepsi"), su == null, () => { if (su == null) return; kozSet.Remove(kat); yenile(); }); hc.AddToClassList("cip--serbest"); cs.Add(hc); if (su == null) csSec = hc;
                if (senN >= 1 && senN < tum.Length)
                {
                    var sn = Cip(L.T("Senin") + " " + senN, su == SENIN, () => { if (su == SENIN) return; kozSet[kat] = SENIN; yenile(); }); sn.AddToClassList("cip--serbest"); cs.Add(sn); if (su == SENIN) csSec = sn;
                    var eb = sn.userData as ErisimBilgi; if (eb != null) eb.etiket = L.T("Senin") + ", " + L.T("{0} eşya", senN);
                }
                for (int si = 0; si < SET_ID.Length && setVar; si++)
                {
                    // 2026-11-13 (fikir 02:05 #5): çip setin bu bölümdeki ilerlemesini söyler ("Yılbaşı 2/7"); süzgeç de yalnız bu bölümün
                    // kartlarını gösterdiği için sayı gördüğün kartlarla aynıdır. Tamamlanınca ödül, rozet, süre yok (ekonomi geliştirme thread'inin).
                    string sid = SET_ID[si]; int sh = 0, ts = 0; foreach (var o in tum) if (o.koleksiyon == sid) { ts++; if (Kozmetik.Sahip(gr, kat, o.id)) sh++; }
                    if (ts == 0) continue; string ad = L.T(SET_AD[si]);
                    var sc = Cip(ad + " " + sh + "/" + ts, su == sid, () => { if (su == sid) return; kozSet[kat] = sid; yenile(); }); sc.AddToClassList("cip--serbest"); cs.Add(sc); if (su == sid) csSec = sc;
                    var eb = sc.userData as ErisimBilgi; if (eb != null) eb.etiket = ad + ", " + L.T("{0} eşyadan {1} tanesi senin", ts, sh);
                }
                if (csSec != null && su != null) OrtayaKaydir(csk, csSec);
            }
            var iz = Satir("izgara"); iz.AddToClassList("koz-izgara"); c.Add(iz); int ks = 0; bool ilk = true;
            foreach (var o in tum)
            {
                bool goster = su == null || ilk || (su == SENIN ? Kozmetik.Sahip(gr, kat, o.id) : o.koleksiyon == su) || o.id == sec || o.id == dn; ilk = false; if (!goster) continue;
                var du = Kozmetik.Durum(gr, kat, o.id, sec); string id = o.id; Texture2D ik; string durum = KozDurum(kat, o, du, out ik);
                var k = Kart("koz-kart"); k.AddToClassList("dugme"); k.AddToClassList("koz-kart--kisa"); if (du == ModelDurum.Secili) k.AddToClassList("secili"); if (du == ModelDurum.Kilitli) k.AddToClassList("kilitli"); if (dn == o.id) k.AddToClassList("denenen");
                if (o.nadir == "mistik") k.AddToClassList("koz-kart--mistik");
                { var ay = Yazi(L.T(o.ad), 14, "kalin"); SozcukSigdir(ay); k.Add(ay); } if (resim) KucukResim(k, kat, id, ks++, 72);   // 2026-12-22 (r506 th "ไม่ใส่เครื่องประดับ")
                string nd = NadirAd(o.nadir); if (nd != null) k.Add(Yazi(nd, 12, "koz-nadir koz-nadir--" + o.nadir));
                var dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; dr.style.flexWrap = Wrap.Wrap; k.Add(dr); if (ik != null) { var i = Ikon(ik, 13, du == ModelDurum.Secili ? TURUNCU : SOLUK); i.style.marginRight = 4; dr.Add(i); }
                // 2026-12-27 (Malayca "Lv 5 · 250 Bulu" iki satıra kırılıp ikincisi kesiliyordu, 36>18): kilitli ve fiyatlı üründe seviye kilidin yanında,
                // fiyat kendi satırında. Kilit zaten tek başına bir satır tutuyordu, kart uzamaz. Erişim etiketi tam cümle kalır. Fiyat satırı bütün genişliği
                // alır ve tek satırda kalır (TekSatirYaDaSar).
                bool ikili = du == ModelDurum.Kilitli && o.fiyat > 0;
                if (ikili) { var sy = Yazi(L.T("Sv {0}", o.sv), 12, "durum-kilit"); sy.style.whiteSpace = WhiteSpace.NoWrap; dr.Add(sy); if (dn == o.id) dr.Add(Yazi(" · " + L.T("deneniyor"), 12, "durum-simdi")); dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; dr.style.alignSelf = Align.Stretch; dr.style.marginTop = 0; k.Add(dr); }
                { var dyz = Yazi(ikili ? o.fiyat + " " + L.T("Tüy") : durum, 12, du == ModelDurum.Secili ? "durum-gecti" : "durum-kilit"); dyz.style.minWidth = 28; dyz.style.whiteSpace = WhiteSpace.Normal; dyz.style.flexShrink = 1f; dyz.style.maxWidth = Length.Percent(100); if (ikili) TekSatirYaDaSar(dyz); else SozcukSigdir(dyz); dr.Add(dyz); }   // 2026-12-25 (r1089 iPad kilitli: "Sv 8 gerekli" karttan taşıyordu) sözcük arasından sarar; 2026-12-24: dar kartta Tayca "ฟรี" 15 birime inip harf harf diziliyordu
                if (dn == o.id && du != ModelDurum.Secili && !ikili) dr.Add(Yazi(" · " + L.T("deneniyor"), 12, "durum-simdi"));   // fiyatlı kilitlide seviyenin yanında
                k.AddManipulator(new Clickable(() => KozDokun(kat, id)));
                Erisim.Etiket(k, L.T(baslik) + ", " + L.T(o.ad) + (nd != null ? ", " + nd : "") + ", " + durum + (dn == o.id ? ", " + L.T("deneniyor") : ""), "dugme", du == ModelDurum.Secili);
                iz.Add(k);
            }
        }
        void KozIzgara(VisualElement c, string kat, string baslik, string dn, bool resim = true)
        {
            var gr = Ayar.gear; string sec = Ayar.KOZ[kat];
            { var gb = Grup(L.T(baslik) + " · " + L.T(Kozmetik.Oge(kat, dn ?? sec).ad)); gb.AddToClassList("koz-baslik"); c.Add(gb); }   // 2026-12-25: kısa ekranda deneme şeridi açıkken gizlenir (USS), ad şeritte ve vitrinde
            // 2026-11-12 Koleksiyon süzgeci (yasin: "konsept konsept ilerle"): Yılbaşı, Cadılar Bayramı, Masallar, Geleneksel setleriyle ızgara
            // uzadı (şapka 40+); çipler yalnız o bölümde parçası olan koleksiyonları gösterir. Süzgeç yalnız listeyi daraltır: "boş" kartı,
            // takılı olan ve denenen eşya hep görünür ki seçim kaybolmuş okunmasın. Seçim kaydedilmez (Dolap her açılışta "Hepsi").
            // 2026-11-13 inceleme (fikir 02:05 #4): süzgeç çipi SoyunmaGovdeKur(true) ile bütün gövdeyi (Koleksiyon satırı, Kombinler,
            // 44 kartlık ızgara) baştan kuruyordu; kaydırma yeri ve odak kayboluyor, dar telefonda takılıyordu. Çipler ve ızgara kendi
            // kutusunda; süzgeç yalnız o kutuyu yeniden kurar (küçük resimler önbellekte).
            var kutu = new VisualElement(); kutu.AddToClassList("koz-set-kutu"); c.Add(kutu); KozIzgaraIc(kutu, kat, baslik, dn, resim);
            if (dn != null) { var o = Kozmetik.Oge(kat, dn); DenemeKart(c, kat, dn, o.ad, o.fiyat, o.sv, Kozmetik.Durum(gr, kat, dn, sec), Kozmetik.AlOlur(gr, kat, dn, sec)); }
        }
        void SapkaSayfa(VisualElement c)
        {
            KozIzgara(c, Kozmetik.SAPKA, "Şapka", root.vitrin.deneSapka);
            string sm = Ayar.KOZ[Kozmetik.SAC];
            var so = Kozmetik.Oge(Kozmetik.SAPKA, root.vitrin.deneSapka ?? Ayar.KOZ[Kozmetik.SAPKA]);
            if (so != null && so.sacli) c.Add(Yazi(L.T("{0} saçını değiştirmez, üstüne oturur.", L.T(so.ad)), 12, "soluk"));
            else if (Ayar.VaryantGorunur && SacAg.Kisalir(sm, root.vitrin.deneSapka ?? Ayar.KOZ[Kozmetik.SAPKA])) c.Add(Yazi(L.T("{0} saç şapkanın altında kısa kesime döner; şapkayı çıkarınca geri gelir.", L.T(Kozmetik.Oge(Kozmetik.SAC, sm).ad)), 12, "soluk"));
            { var sn = Yazi(L.T("Şapkalar her oyuncu görünümünde takılır, Tüy ile bir kez alınır."), 12, "soluk"); sn.style.flexShrink = 0f; c.Add(sn); }   // r1093 iPad ×2: 164>131 kırpılıyordu
        }

        // ---- Sırt (2026-11-01): pelerin ve omuzluk; küçük resim arkadan (Portre arka), vitrin arkasını döner ----
        void SirtSayfa(VisualElement c)
        {
            KozIzgara(c, Kozmetik.SIRT, "Sırt", root.vitrin.deneSirt);
            c.Add(Yazi(L.T("Pelerinler koşarken savrulur, durunca yerine iner. Her oyuncu görünümünde takılır, Tüy ile bir kez alınır."), 12, "soluk"));
            // 2026-11-12 Kol: kalkanlar raketsiz kola takılır (aynı sayfa: şerit dokuz sekmeyle zaten dolu, onuncu sekme taşardı)
            KozIzgara(c, Kozmetik.KOL, "Kol", root.vitrin.deneKol);
            c.Add(Yazi(L.T("Kalkanlar raketsiz kola takılır. Yalnız görünüş: vuruşu, hızı ya da savunmayı değiştirmez."), 12, "soluk"));
            // 2026-11-12 Bel: etek, kemer, kuyruk, simit (aynı sayfa; şerit sekmeyle dolu)
            KozIzgara(c, Kozmetik.BEL, "Bel", root.vitrin.deneBel);
            c.Add(Yazi(L.T("Bel eşyaları oyuncuyla birlikte hareket eder. Yalnız görünüş."), 12, "soluk"));
        }

        // ---- Ten: baştan hepsi açık (kimlik satılmaz) ----
        void TenSayfa(VisualElement c)
        {
            int sv = Ayar.gear.Seviye();
            KozIzgara(c, Kozmetik.YUZ, "Yüz aksesuarı", root.vitrin.deneYuz);
            // 2026-12-22 Bıyık (Court Pop): aynı sayfada ikinci ızgara, gözlükle birlikte takılır (kol ve belin Sırt sayfasındaki düzeni)
            KozIzgara(c, Kozmetik.BIYIK, "Bıyık", root.vitrin.deneBiyik);
            c.Add(Yazi(L.T("Bıyık, gözlük ve diğer yüz aksesuarlarıyla birlikte takılır."), 12, "soluk"));
            if (!Ayar.VaryantGorunur && Ayar.model != "sade") return;   // Gerçekçi ve Tüycük'te ten sabit
            // 2026-11-15 inceleme #1: hayvan/robot tipinde ten görünmez; sıra seçilebilir ama vitrinde hiçbir şey değiştirmiyordu.
            var tipO = Kozmetik.Bul(Kozmetik.TIP, root.vitrin.deneTip ?? Ayar.KOZ[Kozmetik.TIP]);
            if (tipO != null && tipO.aks != null) { c.Add(Yazi(L.T("{0} tipinde ten rengi görünmez.", L.T(tipO.ad)), 12, "soluk")); return; }
            var l = new List<Ornek>(); foreach (var o in Karakter.Gorunum("ten")) l.Add(new Ornek { id = o.id, ad = o.ad, renk = o.renk, acik = sv >= o.sv, neden = L.T("Sv {0} gerekli", o.sv), kisa = L.T("Sv {0}", o.sv) });
            OrnekSira(c, L.T("Ten tonu"), l, Ayar.GORUNUM["ten"], id => { Ayar.GORUNUM["ten"] = id; Ayar.KaydetSonra(); }, true, false);
            c.Add(Yazi(L.T("Ten tonlarının hepsi baştan açık ve ücretsiz."), 12, "soluk"));
            // Sade (2026-10-27): saç biçimi tek, saç kabuğu düz renkli parça: saç rengi burada (Saç sayfası Sade'de yok).
            if (Ayar.model == "sade")
            {
                var sl = new List<Ornek>(); foreach (var o in Karakter.Gorunum("sac")) sl.Add(new Ornek { id = o.id, ad = o.ad, renk = o.renk, parla = o.parla, acik = sv >= o.sv, neden = L.T("Sv {0} gerekli", o.sv), kisa = L.T("Sv {0}", o.sv) });
                OrnekSira(c, L.T("Saç rengi"), sl, Ayar.GORUNUM["sac"], id => { Ayar.GORUNUM["sac"] = id; Ayar.KaydetSonra(); }, true, false);
            }
        }

        // ---- Kıyafet (Gerçekçi, Sade; 2026-10-27): görünüş kişiden değil kıyafetten gelir ----
        // Forma rengi (Görünüm'deki seçimin aynısı, tek kayıt), şort rengi (ücretsiz görünüş), forma kumaşı / kafa bandı /
        // bileklik (Ekipman yuvaları: güç taşırlar, burada yalnız ne takılı olduğu ve görünüşü yazar; seçimi yuva sayfası yapar,
        // fiyat ve çubuklar orada) ve raket (Görünüm). Hepsi vitrinde ve maçta figürde görünür.
        void KiyafetSayfa(VisualElement c)
        {
            var gr = Ayar.gear; int sv = gr.Seviye();
            var fr = new List<Ornek>(); foreach (var m in Gear.RENK.Values) fr.Add(new Ornek { id = m.id, ad = m.ad, renk = m.renk, acik = gr.RenkAcik(m.id, Ayar.sampiyon), neden = m.kilit ? L.T("Kariyeri bitirince açılır") : L.T("Sv {0} gerekli", m.sv), kisa = m.kilit ? L.T("Final") : L.T("Sv {0}", m.sv) });
            // 2026-11-23 inceleme (fikir 02:06 #3): kariyer sonu rengi karoda yalnız kilitti, koşul yalnız erişim etiketindeydi; "Final".
            // Tüycük (2026-10-29): forma rengi gövdenin tüy rengidir (karın onun açığı); şort ağı yok, şort satırı gösterilmez (yalnız
            // görünen seçim sunulur). Gerçekçi ve Sade'de satırlar aynen.
            bool tc = Ayar.model == "tuycuk";
            OrnekSira(c, L.T(tc ? "Tüy rengi (forma)" : "Forma rengi"), fr, gr.renk, id => { gr.renk = id; Ayar.GearHesap(); Ayar.KaydetSonra(); }, false, false);
            if (Ayar.SortGorunur)
            {
                var sl = new List<Ornek>(); foreach (var o in Karakter.Gorunum("sort")) sl.Add(new Ornek { id = o.id, ad = o.ad, renk = o.renk, acik = sv >= o.sv, neden = L.T("Sv {0} gerekli", o.sv), kisa = L.T("Sv {0}", o.sv) });
                OrnekSira(c, L.T("Şort rengi"), sl, Ayar.GORUNUM["sort"], id => { Ayar.GORUNUM["sort"] = id; Ayar.KaydetSonra(); });
            }
            // Forma deseni (2026-11-21, yasin karar kartı "önce C, sonra A"): kumaşın görünüşü işlevinden ayrı seçilir; desenler seviyeyle
            // açılır. Kare formanın o desendeki önden küçük resmi (2026-12-22); "Kumaşına göre" giyilen kumaşın görünüşü.
            if (Ayar.DesenGorunur)
            {
                var dl = new List<Ornek>(); Color fc = Kit.Hex(Ayar.GS.forma);
                foreach (var o in Karakter.Gorunum("desen"))
                {
                    bool ac = Ayar.DesenAcik(o); string cz = Desen.Coz(o.id, gr.kumas);
                    dl.Add(new Ornek { id = o.id, ad = o.ad, renk = Ayar.GS.forma, doku = Desen.Onizleme(cz, fc), acik = ac, neden = o.kumas != null ? L.T("Kumaşı Atölye'de alınca açılır") : L.T("Sv {0} gerekli", o.sv), kisa = o.kumas != null ? L.T("Atölye") : L.T("Sv {0}", o.sv) });
                }
                OrnekSira(c, L.T("Forma deseni"), dl, Ayar.GORUNUM["desen"], id => { Ayar.GORUNUM["desen"] = id; Ayar.KaydetSonra(); });
            }
            c.Add(Yazi(L.T("Renkler ücretsiz."), 12, "soluk"));   // 2026-11-21 (fikir 12:06 #6): "yalnız görünüş" segment rozetinde zaten yazıyor
            c.Add(Grup(L.T("Takılı olanlar")));
            KiyafetSatir(c, "forma", L.T(Ayar.model == "rocketbox" ? "Formanın deseni ve parlaklığı kumaşa göre değişir." : tc ? "Kumaşın işlevi maçta; Tüycük'ün tüyü forma renginde, karnı onun açığı." : "Kumaşın işlevi maçta."));
            KiyafetSatir(c, "bant", L.T(tc ? "Perçemin altında görünür." : "Alında görünür."));
            KiyafetSatir(c, "bileklik", L.T("Raket kolunun bileğinde görünür."));
            c.Add(Yazi(L.T("Raketin görünüşü Raket kategorisinde."), 12, "soluk"));
        }
        // 2026-12-27 (Japonca "ヘッドバンド · 工房" 44>22, İngilizce "Shoe sole · Game" 35>18): ortalı düğmede yazı kendi ölçülen genişliğinde yarım
        // birimle ikinci satıra düşüp kesiliyordu. Kısa düğme yazısı tek satır; büyük yazıda sarma kalır.
        VisualElement TekSatir(VisualElement d) { if (K <= 1.35f) { var y = d.Q<Label>(className: "dugme-yazi"); if (y != null) y.style.whiteSpace = WhiteSpace.NoWrap; } return d; }
        // Ekipman yuvasının takılı modeli: ad + görünüş notu + yuva sayfasına geçiş (44 pt düğme; durum yazıyla, renkle değil).
        void KiyafetSatir(VisualElement c, string yk, string not)
        {
            var Y = Gear.YuvaOf(yk); if (Y == null) return; string id = Ayar.gear.Secili(Y.m); GearModel m; Gear.GEAR[Y.m].TryGetValue(id, out m);
            string ad = m != null ? L.T(m.ad) : id; bool yok = id == "yok";
            var k = Kart("ayk-satir"); c.Add(k);
            var b = Satir("arali"); b.pickingMode = PickingMode.Ignore; k.Add(b); b.Add(Yazi(L.T(Y.ad), 16, "kalin")); b.Add(Yazi(yok ? L.T("Takılı değil") : ad, 12, yok ? "durum-kilit" : "durum-gecti"));
            k.Add(Yazi(yok ? L.T("Atölye'den takınca figürde görünür.") : not, 12, "ipucu"));
            k.Add(TekSatir(Dugme(L.T("{0} · Atölye", L.T(Y.ad)), () => { Tik(); YuvaAc(Y.k); }, null, null, 14)));
            Erisim.Etiket(k, L.T(Y.ad) + ", " + (yok ? L.T("Takılı değil") : ad) + ", " + (yok ? L.T("Atölye'den takınca figürde görünür.") : not), "metin");
        }
    }
}
