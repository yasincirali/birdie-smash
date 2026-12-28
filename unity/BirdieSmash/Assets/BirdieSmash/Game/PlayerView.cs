// Oyuncu: Blender figürünün FBX'i (tool/karakter/unity_fbx.py → Resources/karakter/<model>.fbx). Ayarlar › Oyuncu görünümü:
// "oyuncak" (Oyuncak 3B, varsayılan; 2026-10-26'dan beri MakeHuman CC0 tabanlı figür, 2026-10-27'den beri ~3,4 baş boylu tıknaz
// oyuncak oranı ve dört silüeti ayrı tip; eskiden KayKit Rogue CC0),
// "rocketbox" (Gerçekçi, Microsoft Rocketbox Sports_Male_04, MIT), 2026-10-27'den beri "sade" (Sade, Mesh2Motion CC0) ve
// 2026-10-29'dan beri "tuycuk" (Tüycük: Oyuncak atlet iskeleti ve klipleri, kendi yumurta gövdeli ağı; tool/karakter/tuycuk.py;
// gövde __forma takım rengi, __karin onun açığı, ayakkabılar Oyuncak'ın ayk_* parçaları). Hepsi iskeletli; 26 klip Legacy Animation olarak normalize zamanla
// örneklenir: klip ve faz Match.PickClip'ten gelir (HTML player() ile aynı karar), vuruş anı topla kare kare eşleşir.
// Faz → klip zamanı: sprite kare k'yı (k+.5)/n fazında gösterir; FBX'te pozlar eşit aralıklı olduğu için aynı faz aynı
// pozu verir (döngülü kliplerde kapanış pozu ek). Harmanlama süresi geçişin türüne göre (Match.GecisSure, 2026-11-05: temas
// 0,06, hazırlık 0,12, ayak işi 0,15, vuruştan dönüş 0,22 s; eskiden 0,08 ve dönüşte 0,2 s) (Ar-Ge 23 Eki animasyon B1: takip pozundan hazır duruşa "ışınlanma" yok; sprite'ta harmanlama
// hayalet yapıyordu, iskelette yapmaz, bu yüzden Blender'da yeniden render gerekmedi). FBX yoksa basit kapsül figür.
// Renk: parça adının "__" sonrası etiketi (HTML sprRenk/tint maskesi karşılığı): forma = takım rengi, cerceve = raket
// modelinin rengi, bant/bilek = seçili kafa bandı/bileklik (ekipman "Yok" ise gizli), grip/tel/tel2 = raket görünümü
// (tuytop_raket_gor; tel2 yalnız "ana ve çapraz ayrı" desende farklı). Rakipte raket #e9eef0, bant/bilek yok.
// Diğer parçalar FBX'in kendi malzemesini korur (Rocketbox dokusu, KayKit renkleri).
// 2026-10-26 karakter görünümü (adım 6): ten (__ten), saç (__sac) ve ayakkabı (__taban) yalnız oyuncu seçtiyse boyanır; null
// = modelin kendi rengi (var olan oyuncu ve rakipler değişmez). Dokulu parça (Gerçekçi model teni: DokuMalzeme) boyanmaz:
// dokunun üstüne düz renk yüzü siler; ten tonu orada bilinçli olarak yok (Soyunma odası bunu yazar). Etiketi olmayan modelde
// (yeni karakter hattında etiket değişirse) hiçbir şey boyanmaz, çökme yok. Grip "cizgi" dokusu (Havlu) koddan çizilir.
// 2026-10-26 karakter tasarımı (tip, saç biçimi, ayakkabı modeli; Core/Kozmetik, varlık sözleşmesi
// /mnt/project-files/birdie-smash/komple-oyun/karakter_varlik_sozlesmesi.md): yalnız "Karakter varyantları" bölümündeki
// yöntemler (ModelYolu, Varyant, AyakkabiBoya, ShowPoz) ve Gorunum alanları; hareket/ayak kodu bu bölüme girmez.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView : MonoBehaviour
    {
        public bool isMe; Transform model, yaw; Animation anim; string cur, prev, prev2; float blend = 1, blendS = .08f, prevPh, lastPh, prev2Ph, prev2Pay;
        Transform fbRacket, shadow; LineRenderer ringBg, ringFg; float ringA;
        const float SCALE = 1.75f;   // sprite sürümündeki 1,75 kat okunurluk büyütmesi
        static readonly Dictionary<string, bool> LOOPS = new Dictionary<string, bool>();
        public bool hakem;

        // adim (2026-10-26): ayak işi klibinin bir döngüde taşıdığı yol, modelin kendi ölçeğinde metre (basan ayaktan ölçülür).
        // Varsa Match.ADIM_BOY'u ezer (oyun ölçeği = adim × SCALE); yoksa 0 gelir ve tahmin değerler kalır.
        [System.Serializable] class ClipMeta { public string name; public int poses; public bool loop; public float adim; }
        // 2026-10-26 karakter varlık sözleşmesi §5: tip (varsayılan saç/ayakkabı, saç rengi) ve saç başına bant uyumu.
        [System.Serializable] class TipMeta { public string id, sac, ayakkabi, sacRenk; public float boy; }
        [System.Serializable] class SacMeta { public string id; public bool bant = true; }
        // bant: kafa bandı halkası, bas__isaret'e göre model biriminde (dz yukarı, df ileri, r yarıçap; unity_fbx.py Blender'da ölçer).
        // yan/ust/on/arka: baş elipsoidi, r'ye oran (bant yüksekliğinde yan, ön, arka; bant merkezinden tepe). 0 = küre (1).
        // Oyuncak başı yumurta: küre çerçevede (r66) gözlük/boya/bıyık başın içinde kalıyordu. Yalnız kafatası (ön 1,25r, arka
        // 1,03r, yan ,83r, tepe ,74r; r67) şapkayı saçın içine gömdü: şapka saçın üstüne oturur, oranlar baş + kısa saçtan
        // (yan ,92r, tepe 1,11r, arka 1,13r) küçük payla; ön yüzden (saçsız). Gerçekçi/Sade/Tüycük küreyle oturuyor, alan yok.
        [System.Serializable] public class BantMeta { public float dz, df, r, yan, ust, on, arka; }
        [System.Serializable] class Meta { public ClipMeta[] clips; public TipMeta tip; public SacMeta[] sac; public BantMeta bant; public string klipKaynak; }

        // Görünüm: null alan = FBX'in kendi rengi (cerceve/grip/tel) ya da gizli (bant/bilek).
        public class Gorunum
        {
            public Color forma; public Color? cerceve, bant, bilek, grip, tel, tel2, ten, sac, ayakkabi, sort; public bool gripCizgi;
            // 2026-10-27 Gerçekçi aksesuarları: sort = şort rengi (null = modelin varsayılanı), kumas = forma kumaşı (Gear "kumas";
            // dokulu modelde formanın deseni ve parlaklığı, null = klasik).
            public string kumas;
            // 2026-11-21 forma deseni (Desen.cs): çözülmüş desen kimliği (null/"duz" = düz renk). Kumaşın işlevi kumas'ta kalır.
            public string desen;
            // 2026-11-20 (Core/Rakipler): figürün modeli; null = oyuncunun modeli (Ayar.model). Üretilmiş rakip kendi modelini
            // (kedi, robot ...) taşır, oyuncu hangi modeli seçmiş olursa olsun.
            public string model;
            // 2026-10-26: tip (Kozmetik.TIP), saç biçimi (Kozmetik.SAC) ve ayakkabı modeli (Gear "ayakkabi") kimlikleri; null =
            // varsayılan (listenin ilki: hakemler ve eski çağrılar bugünkü görünüşle kalır).
            public string tip, sacModel, aykModel;
            // 2026-10-30 Soyunma › Görünüm: şapka ve yüz aksesuarı kimlikleri (Kozmetik.SAPKA / YUZ; null ya da "yok" = takılı değil).
            public string sapka, yuz;
            // 2026-12-22 Bıyık (Kozmetik.BIYIK): yüz aksesuarıyla birlikte takılır.
            public string biyik;
            // 2026-11-01 Dolap › Sırt: pelerin/omuzluk (Kozmetik.SIRT; hazır KayKit ağı, Aksesuar.Sirt).
            public string sirt;
            // 2026-11-12 Dolap › Kol: raketsiz ön kola kalkan (Kozmetik.KOL; Aksesuar.Kol).
            public string kol;
            // 2026-11-12 Dolap › Bel: leğene bağlı etek, kemer, kuyruk (Kozmetik.BEL; Aksesuar.Bel).
            public string bel;
            // 2026-11-14 Dolap › Ayakkabı görünümü: ekipman ayakkabısının yerine giyilen görünüş (Kozmetik.AYAK; Aksesuar.Ayak).
            public string ayak;
            public bool sacParla;   // 2026-11-01 mistik saç boyası: saç malzemesi hafifçe kendinden ışır
            public bool solak;      // 2026-12-24 raket sol elde (Ayar.solak; online rakipte karttan). Figür anahtarında: değişince yeniden kurulur
            public bool isin;       // 2026-11-01 ışın kaplaması: çerçeve ve kordaj kendinden ışır, hale + renkli salınım izi (IsinKur)
            // 2026-10-30 Dolap › Raket: kafa şekli (RaketSekil; null/"oval" = FBX'in kendi kafası) ve şaft rengi (null = FBX rengi).
            public string kafa; public Color? saft;
            // Sahnedeki figürü yeniden kurmak gerekip gerekmediğinin özeti (GameRoot, Vitrin).
            public Gorunum Kopya() { return (Gorunum)MemberwiseClone(); }
            public string Anahtar() { return (solak ? "sol|" : "") + desen + "|" + forma + cerceve + bant + bilek + grip + tel + tel2 + ten + sac + ayakkabi + sort + gripCizgi + "|" + tip + "|" + sacModel + "|" + aykModel + "|" + kumas + "|" + sapka + "|" + yuz + "|" + biyik + "|" + sirt + "|" + kol + "|" + bel + "|" + ayak + "|" + kafa + saft + (sacParla ? "|p" : "") + (isin ? "|i" : "") + (model != null ? "|m" + model : ""); }
        }
        static Color? Renk(string h) { return h != null ? Kit.Hex(h) : (Color?)null; }
        public static Gorunum Benim()
        {
            var gs = Ayar.GS; var r = Ayar.RGOR; string kp = Ayar.GorunumRenk("kaplama");
            return new Gorunum { forma = Kit.Hex(gs.forma), cerceve = Kit.Hex(kp ?? gs.raketRenk), bant = gs.bant != null ? Kit.Hex(gs.bant) : (Color?)null, bilek = gs.bileklik != null ? Kit.Hex(gs.bileklik) : (Color?)null,
                grip = Kit.Hex(Vitrin.RAK_RENK[r["grip"]]), tel = Kit.Hex(Vitrin.RAK_RENK[r["tel"]]), tel2 = Kit.Hex(Vitrin.RAK_RENK[r["desen"] == "iki" ? r["tel2"] : r["tel"]]),
                ten = Renk(Ayar.GorunumRenk("ten")), sac = Renk(Ayar.GorunumRenk("sac")), ayakkabi = Renk(Ayar.GorunumRenk("ayakkabi")), gripCizgi = gs.gripDoku == "cizgi",
                tip = Ayar.KOZ[Kozmetik.TIP], sacModel = Ayar.KOZ[Kozmetik.SAC], aykModel = Ayar.AykGorunum, sapka = Ayar.KOZ[Kozmetik.SAPKA], yuz = Ayar.KOZ[Kozmetik.YUZ], biyik = Ayar.KOZ[Kozmetik.BIYIK], sirt = Ayar.KOZ[Kozmetik.SIRT], kol = Ayar.KOZ[Kozmetik.KOL], bel = Ayar.KOZ[Kozmetik.BEL], ayak = Ayar.KOZ[Kozmetik.AYAK], sacParla = Ayar.SacParla, isin = Ayar.KaplamaIsin, solak = Ayar.solak,
                sort = Renk(Ayar.GorunumRenk("sort")), kumas = Ayar.gear != null ? Ayar.gear.kumas : null, desen = Desen.Coz(Ayar.GORUNUM["desen"], Ayar.gear != null ? Ayar.gear.kumas : null),
                kafa = r["kafa"], saft = r["saft"] != "model" && Vitrin.RAK_RENK.ContainsKey(r["saft"]) ? Kit.Hex(Vitrin.RAK_RENK[r["saft"]]) : (Color?)null };
        }
        // Rakip (2026-10-26): tip, saç biçimi/rengi, ten ve ayakkabı stil.json'daki gorunum'dan (rakip kimliği: Blaze hep dikenli
        // kızıl saçlı). Forma ve raket bugünkü gibi; veri yoksa bugünkü görünüş.
        // Tur rakip başına sayılır (2026-11-15 akşam, yasin "ana menüde takılma"): ilk sürümde tur = toplam maç sayısıydı, her maçtan
        // sonra BÜTÜN rakiplerin portre anahtarı değişiyor, Kariyer açılınca yedi portre ana iş parçacığında art arda yeniden
        // çiziliyordu (her biri bir FBX figürü). Şimdi yalnız oynadığın rakip bir sonraki görünüşüne geçer: maç başına en çok bir
        // yeni portre. Kayıt PlayerPrefs'te (ayrı Save yok; arka plana geçişteki toplu kayıtla yazılır), kaybolursa tur 0'dan başlar.
        public static int RakipTur(string stilId) { return PlayerPrefs.GetInt("rk_tur_" + stilId, 0); }
        public static void RakipTurIlerle(string stilId) { if (stilId != null) PlayerPrefs.SetInt("rk_tur_" + stilId, RakipTur(stilId) + 1); }
        // Figürü kurulacak model: görünüşün kendi modeli (dosyası build'deyse), yoksa oyuncunun modeli.
        public static string ModelAd(Gorunum g) { return g != null && g.model != null && Ayar.ModelVar(g.model) ? g.model : Ayar.model; }
        public static Gorunum Rakip(Style st, Color forma)
        {
            var g = new Gorunum { forma = forma, cerceve = Kit.Hex("#e9eef0") };
            if (st != null && st.kart != null) return Karttan(st.kart, g);   // 2026-11-30 online rakip: Dolap görünüşü kartından
            if (st != null && st.model != null && Ayar.ModelVar(st.model)) g.model = st.model;   // 2026-11-20 üretilmiş rakibin modeli
            var r = st != null && st.gor != null ? st.gor : Kozmetik.RakipTur(st != null ? st.id : null, st != null ? RakipTur(st.id) : 0); if (r == null) return g;   // 2026-11-15: tip ve şapka maçtan maça değişir (Kozmetik.RakipTur)
            g.tip = r.tip; g.sacModel = r.sac; g.aykModel = r.ayakkabi; g.sapka = r.sapka;
            var o = r.sacRenk != null ? Karakter.Oge("sac", r.sacRenk) : null; if (o != null) g.sac = Renk(o.renk);
            o = r.ten != null ? Karakter.Oge("ten", r.ten) : null; if (o != null) g.ten = Renk(o.renk);
            o = r.aykRenk != null ? Karakter.Oge("ayakkabi", r.aykRenk) : null; if (o != null) g.ayakkabi = Renk(o.renk);
            return g;
        }
        // Menüdeki rakip (2026-12-24, r935): kart resmi rakibin kendi rengini ve şapkasını, Oyna sahnesi seninkiyle karışmayan formayı ve şapkasız
        // maskotu gösteriyordu; yan yana iki ayrı oyuncu gibi duruyorlardı. Portre, Afiş ve defterdeki figür görünüşü yalnız buradan alır.
        public static Color RakipForma(Style st) { return Kit.Hex(Match.OpRenk(st, Ayar.FORMA)); }
        public static Gorunum RakipMenu(Style st) { return RakipMenu(st, RakipForma(st)); }
        public static Gorunum RakipMenu(Style st, Color forma)
        {
            var g = Rakip(st, forma);
            // Yüzü örten şapka çıkar. Maskotun şapkası da çıkıyordu (r672, havada kalıyordu); #343'ten beri şapkalar maskot başına oturuyor, kalır.
            if (System.Array.IndexOf(YUZ_ORTEN, g.sapka) >= 0) g.sapka = null; return g;
        }
        // Bütün yüzü örten şapkalar: rakipte menüde takılmaz, atışmada göz ve ağız okunmalı (maçta takar). Senin şapkana dokunulmaz.
        static readonly string[] YUZ_ORTEN = { "balkabagi", "hayalet", "sovalye", "simit", "ufo", "isik_tac" };   // son üçü başın çok üstünde süzülür: burada havada unutulmuş gibi duruyordu (r672)
        // İki taraf aynı maskot: rakibin gövdesi koyulur (MaskotAyir), sahnede de portrede de.
        public static string GorOzet(Gorunum g, bool ikiz) { return (ikiz ? "ikiz " : "") + ModelAd(g) + " " + ColorUtility.ToHtmlStringRGB(g.forma) + " şapka " + (g.sapka ?? "yok") + " " + g.Anahtar(); }   // ekran turu: portre = sahne sayımı
        public static bool RakipIkiz(Gorunum g) { return g != null && ModelAd(g) == Ayar.model && Ayar.model != "oyuncak"; }
        // Online rakibin kartındaki görünüş (2026-11-30). Kart OyuncuKarti.Oku'da doğrulanmış gelir: bilinmeyen kategori/öğe yoktur,
        // eksik olan varsayılan kalır. Renkler Karakter öğesinden (Benim() ile aynı alanlar); "yok" kimliği takılı değil demektir (Aksesuar).
        static Gorunum Karttan(OyuncuKarti k, Gorunum g)
        {
            if (k.model != null && Ayar.ModelVar(k.model)) g.model = k.model;
            g.solak = k.solak;
            var d = k.gorunus; string v;
            if (d.TryGetValue(Kozmetik.TIP, out v)) g.tip = v; if (d.TryGetValue(Kozmetik.SAC, out v)) g.sacModel = v;
            if (d.TryGetValue(Kozmetik.SAPKA, out v)) g.sapka = v; if (d.TryGetValue(Kozmetik.YUZ, out v)) g.yuz = v; if (d.TryGetValue(Kozmetik.BIYIK, out v)) g.biyik = v;
            if (d.TryGetValue(Kozmetik.SIRT, out v)) g.sirt = v; if (d.TryGetValue(Kozmetik.KOL, out v)) g.kol = v;
            if (d.TryGetValue(Kozmetik.BEL, out v)) g.bel = v; if (d.TryGetValue(Kozmetik.AYAK, out v)) g.ayak = v;
            if (d.TryGetValue("ayakkabi_model", out v)) g.aykModel = v;
            GorunumOge o;
            if (d.TryGetValue("ten", out v) && (o = Karakter.Oge("ten", v)) != null) g.ten = Renk(o.renk);
            if (d.TryGetValue("sac", out v) && (o = Karakter.Oge("sac", v)) != null) { g.sac = Renk(o.renk); g.sacParla = o.parla && o.renk != null; }
            if (d.TryGetValue("ayakkabi", out v) && (o = Karakter.Oge("ayakkabi", v)) != null) g.ayakkabi = Renk(o.renk);
            if (d.TryGetValue("sort", out v) && (o = Karakter.Oge("sort", v)) != null) g.sort = Renk(o.renk);
            if (d.TryGetValue("kaplama", out v) && (o = Karakter.Oge("kaplama", v)) != null && o.renk != null) { g.cerceve = Renk(o.renk); g.isin = o.parla; }
            return g;
        }
        // Uzak raketin kordajı (2026-10-30, yasin: "rakibin bazen raketi içi beyaz dolgu şeklinde gözüküyor"): maç kamerasından
        // rakip ~10 m ötede; 22 + 21 tel arası (~6 mm) ekranda bir pikselden dar, çoklu örnekleme telleri tek bir beyaz yüzeye
        // ortalıyor, raket dolu disk gibi görünüyordu (gölgesi de dolu). Gerçek yayında uzak kordaj ince bir pus: teller saydam
        // (alfa .3, ışıksız) ve gölge düşürmez. Yalnız maçtaki rakipte; yakın plan (vitrin, afiş) ve senin raketin aynı kalır.
        // 2026-11-14 (yasin: "maç içinde rakip raketinin içi beyaz olabiliyor, bunu çözmüştük ama arada karşılaştım"): sabit .3
        // alfa yetmiyordu. Kalite basamağı ralli içinde çözünürlüğü (Screen.SetResolution) ve MSAA'yı düşürüyor (Kalite.cs); düşük
        // basamakta tel aralığı ekranda bir pikselin altına iniyor, 43 tel üst üste binip .3 alfa birikerek yine dolu açık bir
        // disk veriyordu. "Arada" olması bu yüzden: yalnız kalite düştüğünde, rakip fileden uzakken. Şimdi alfa her karede tel
        // aralığının ekrandaki piksel boyuna göre: aralık ≤ 1,5 px'te .08 (ince pus), ≥ 4 px'te .45; renk de beyaz değil, gri-mavi.
        readonly List<Material> seyrekM = new List<Material>(); Renderer seyrekKafa; float seyrekA = -1;
        const int TEL_SAYI = 22; const float SEYREK_MIN = .08f, SEYREK_MAX = .45f;
        static readonly Color SEYREK_RENK = new Color(.80f, .84f, .88f);
        // Tek paylaşılan malzeme (2026-11-14 inceleme, fikir 22:05 #7): her tel parçası Kit.Clear ile kendi malzemesini alıyordu;
        // Kit.Topla dışında kaldıkları için figür yok edilince sahipsiz kalıyor, her maç yeni set birikiyordu. Seyrek kordaj yalnız
        // maçtaki tek rakipte, alfa da tek değer: tüm teller aynı malzemeyi paylaşır (tek yazım, aynı çizim grubu). Paylasilan'da,
        // figür yıkımı onu silmez.
        static Material seyrekPay;
        // 2026-12-14 kalıcı yol: kordaj ince tel şeritleriyle (Birdie/Kordaj, Game/Kordaj.cs, RaketSekil.KordajAgi). Örtü
        // gölgelendiricide telin ekrandaki gerçek kalınlığından hesaplanır; kare başına alfa tahmini (aşağıdaki seyrek yol)
        // yalnız gölgelendirici bulunamazsa kalır. FBX teller ve çapraz teller kapatılır, şerit ağı tel parçasının altına eklenir.
        public string KordajYolu = "yok", MaskeYolu = "yok"; Mesh kordajAg, maskeAg;
        // 2026-12-17 (yasin: "Kendi raketimde bu sorun hiç yok", "Neden benim raketimle birebir olamıyor", "Aynısı yap"):
        // rakip raketi oyuncunun raketiyle birebir aynı kurulur: FBX teller kendi malzemeleriyle, kafa maskesi yok, aynı iz.
        // Şerit kordaj (KordajSerit) ve kafa maskesi (KafaMaskeKur) yalnız rakibe eklenmiş yamalardı; her biri kendi yan etkisini
        // getirdi (maske izin ortasını kesip kafanın iki yanında şerit bırakıyordu: çift çizgi). Kod yedek olarak duruyor,
        // maçta çağrılmaz (tool/kordaj_kapi.py). Rakibe özgü kalan tek şey imza halkası (yasin 16 Ara: "Renkli halka yap").
        // Uzak tel solması (aynı gün, yasin: "Beyaz kaplama efekti yaratır mı" → "Şimdi ekle"): maç kamerasından rakip ~10 m
        // ötede, 22 + 21 tel arası ekranda bir pikselin altına inince çoklu örnekleme opak telleri dolu beyaz bir diske ortalıyor
        // (30 Eki'deki ilk şikayet). Teller ekranda UZAK_ARALIK pikselden seyrekken oyuncunun raketiyle birebir aynı (kendi
        // malzemesi, gölgesi); daha sıkken tek paylaşılan saydam malzemeye geçer, alfa üst üste binmeyi hesaba katar (SEYREK_ORTU,
        // aynı formül) ve gölge düşmez. UZAK_PAY eşiğin iki yanında gidip gelmeyi önler.
        public const float UZAK_ARALIK = 6f, UZAK_PAY = .5f, UZAK_MAX = .85f;
        readonly List<Renderer> uzakTel = new List<Renderer>(); readonly List<Material> uzakAsil = new List<Material>();
        readonly List<UnityEngine.Rendering.ShadowCastingMode> uzakGolge = new List<UnityEngine.Rendering.ShadowCastingMode>();
        static Material uzakPay; Color uzakRenk; bool uzakta; float uzakA = -1;
        public string UzakDurum = "yok";   // ekran turu: "yakin" (oyuncunun raketiyle aynı) ya da "uzak" (solmuş)
        public void RakipKur()
        {
            HalkaKur(); KordajYolu = "fbx"; MaskeYolu = "yok";
            uzakTel.Clear(); uzakAsil.Clear(); uzakGolge.Clear(); uzakta = false; uzakA = -1; seyrekKafa = null; seyrekEksen = false; UzakDurum = "yakin";
            if (model == null) return;
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                string tag = Etiket(r.gameObject.name); if (tag != "tel" && tag != "tel2") continue;
                uzakTel.Add(r); uzakAsil.Add(r.sharedMaterial); uzakGolge.Add(r.shadowCastingMode);
                if (tag == "tel" && seyrekKafa == null) seyrekKafa = r;
            }
            var tm = uzakAsil.Count > 0 ? uzakAsil[0] : null; Color tc = tm != null && tm.HasProperty("_Color") ? tm.color : SEYREK_RENK;
            uzakRenk = Color.Lerp(tc, SEYREK_RENK, .5f);
            if (uzakPay == null) { var t = Kit.Topla; Kit.Topla = null; uzakPay = Kit.Clear(new Color(uzakRenk.r, uzakRenk.g, uzakRenk.b, UZAK_MAX)); Kit.Topla = t; Kit.Paylas(uzakPay); }
        }
        void UzakTelGuncelle()
        {
            if (uzakTel.Count == 0 || seyrekKafa == null || uzakPay == null) return; var cam = Camera.main; if (cam == null) return;
            if (!seyrekEksen) { SeyrekEksen(); if (!seyrekEksen) return; }
            var t = seyrekKafa.transform; float s = EkranBoy(cam, t, seyrekMerkez, seyrekS), l = EkranBoy(cam, t, seyrekMerkez, seyrekL);
            if (s < 0 || l < 0) return;
            float aralik = Mathf.Min(s / TEL_SAYI, l / (TEL_SAYI - 1)); TaniTelAralik = aralik;
            bool uzak = uzakta ? aralik < UZAK_ARALIK + UZAK_PAY : aralik < UZAK_ARALIK - UZAK_PAY;
            if (uzak != uzakta)
            {
                uzakta = uzak; UzakDurum = uzak ? "uzak" : "yakin";
                for (int i = 0; i < uzakTel.Count; i++)
                {
                    if (uzakTel[i] == null) continue;
                    uzakTel[i].sharedMaterial = uzak ? uzakPay : uzakAsil[i];
                    uzakTel[i].shadowCastingMode = uzak ? UnityEngine.Rendering.ShadowCastingMode.Off : uzakGolge[i];
                }
            }
            if (!uzak) { TaniTelAlfa = 1; return; }
            float a = Mathf.Clamp(1 - Mathf.Pow(1 - SEYREK_ORTU, aralik), SEYREK_ALT, UZAK_MAX); TaniTelAlfa = a;
            if (Mathf.Abs(a - uzakA) < .01f) return; uzakA = a; uzakPay.color = new Color(uzakRenk.r, uzakRenk.g, uzakRenk.b, a);
        }
        public void KordajSeyrek()
        {
            KafaMaskeKur();
            if (KordajSerit()) return;
            KordajYolu = "seyrek";
            seyrekM.Clear(); seyrekKafa = null; seyrekA = -1; seyrekEksen = false;
            if (seyrekPay == null) { var t = Kit.Topla; Kit.Topla = null; seyrekPay = Kit.Clear(new Color(SEYREK_RENK.r, SEYREK_RENK.g, SEYREK_RENK.b, SEYREK_MIN)); Kit.Topla = t; Kit.Paylas(seyrekPay); }
            seyrekM.Add(seyrekPay);
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                string tag = Etiket(r.gameObject.name); if (tag != "tel" && tag != "tel2") continue;
                var m = seyrekPay;
                r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (tag == "tel" && seyrekKafa == null) seyrekKafa = r;
            }
        }
        bool KordajSerit()
        {
            var mat = Kordaj.Malzeme(); if (mat == null || model == null) return false;
            if (kordajAg == null) kordajAg = RaketSekil.KordajAgi(model, kafaId); if (kordajAg == null) return false;
            Transform telT = null; var teller = new List<Renderer>();
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                string tag = Etiket(r.gameObject.name); if (tag != "tel" && tag != "tel2") continue;
                teller.Add(r); if (tag == "tel" && telT == null) telT = r.transform;
            }
            if (telT == null) return false;
            var g = new GameObject("raket_kordaj"); g.transform.SetParent(telT, false);
            g.AddComponent<MeshFilter>().sharedMesh = kordajAg;
            var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; mr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            // telin kendi rengi (Dolap › Raket › Tel; ışın raketinde kaplama rengi), alfası Kordaj.RENK'ten
            var tm = teller[0].sharedMaterial; Color tr = tm != null && tm.HasProperty("_Color") ? tm.color : (Color)Kordaj.RENK;
            if (isinRenk.HasValue) tr = Color.Lerp(isinRenk.Value, Color.white, .3f);
            tr.a = Kordaj.RENK.a; var mpb = new MaterialPropertyBlock(); mpb.SetColor("_Color", tr); mr.SetPropertyBlock(mpb);
            foreach (var r in teller) r.enabled = false;
            KordajYolu = "serit"; return true;
        }
        // Kafa maskesi (2026-12-15, yasin: "hala raket kafası tamamen beyaz oluyor bazen, sadece takipte oluyor"): rakip raketinin
        // tel ağı elipsi stencil'e yazılır (Birdie/KafaMaske), salınım izi (Birdie/Iz) o alana çizilmez. Takipte raket yavaşlayıp
        // dönünce iz kısalıyor ve son .12 sn'nin noktaları kafanın üstüne biniyordu; maske izi hareketten bağımsız olarak kafanın
        // dışında tutar. Gerekçe ve ölçüm shader/BirdieIz.shader ve Game/EkranTuruKordaj.cs başında.
        void KafaMaskeKur()
        {
            HalkaKur();   // imza halkası maçın başında kurulur (ilk imzada ralli ortasında ağ kurulmasın)
            var mat = Kordaj.MaskeMalzeme(); if (mat == null || model == null) { MaskeYolu = "malzeme_yok"; return; }
            if (maskeAg == null) maskeAg = RaketSekil.KafaMaskesi(model, kafaId); if (maskeAg == null) { MaskeYolu = "ag_yok"; return; }
            Transform telT = null;
            foreach (var r in model.GetComponentsInChildren<Renderer>(true)) if (Etiket(r.gameObject.name) == "tel") { telT = r.transform; break; }
            if (telT == null) { MaskeYolu = "tel_yok"; return; }
            var g = new GameObject("raket_kafa_maske"); g.transform.SetParent(telT, false);
            g.AddComponent<MeshFilter>().sharedMesh = maskeAg;
            var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; mr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            MaskeYolu = "stencil";
        }
        void OnDestroy() { if (kordajAg != null) Destroy(kordajAg); if (maskeAg != null) Destroy(maskeAg); if (ezAg != null) Destroy(ezAg); if (halkaAg != null) Destroy(halkaAg); if (halkaMat != null) Destroy(halkaMat); }
        // Karede bir: tel aralığının ekrandaki boyu (px) → alfa. Değişim küçükse malzemeye yazılmaz.
        // 2026-11-14 gece (yasin: "hala arasıra rakibin raketi içerisi beyaz oluyor", iki maç ekranı): aralık dünya AABB'sinin
        // kamera sağına izdüşümünden ölçülüyordu; raket yandan ya da eğik görününce (servis karşılama duruşu, raket dik) AABB
        // geniş kalıyor, aralık 4 px sanılıp alfa .45'e çıkıyordu, oysa 22 tel ekranda birkaç piksele üst üste biniyor ve .45
        // alfa birikerek dolu açık bir şerit/disk veriyordu. Şimdi aralık telin kendi ağından: yerel sınır kutusunun orta ekseni
        // (teller bu eksen boyunca dizili) ve uzun ekseni (enine teller) ayrı ayrı ekrana izdüşürülür, küçüğü alınır; yan bakışta
        // aralık sıfıra iner. Alfa da üst üste binmeyi hesaba katar: k = 1/aralık tel aynı piksele düşerse birikmiş örtü
        // 1-(1-a)^k; a = 1 - (1-SEYREK_ORTU)^aralık bunu SEYREK_ORTU'da tutar (aralık 1 px → .25, .3 px → .08), en çok .45.
        Vector3 seyrekMerkez, seyrekS, seyrekL; bool seyrekEksen;
        const float SEYREK_ORTU = .25f, SEYREK_ALT = .02f;
        void SeyrekEksen()
        {
            seyrekEksen = false; var mf = seyrekKafa != null ? seyrekKafa.GetComponent<MeshFilter>() : null; if (mf == null || mf.sharedMesh == null) return;
            var b = mf.sharedMesh.bounds; Vector3 sz = b.size; int[] ax = { 0, 1, 2 }; System.Array.Sort(ax, (p, q) => sz[q].CompareTo(sz[p]));
            seyrekMerkez = b.center; seyrekL = Vector3.zero; seyrekS = Vector3.zero;
            seyrekL[ax[0]] = b.extents[ax[0]]; seyrekS[ax[1]] = b.extents[ax[1]]; seyrekEksen = true;
        }
        static float EkranBoy(Camera cam, Transform t, Vector3 m, Vector3 e)
        {
            Vector3 p0 = cam.WorldToScreenPoint(t.TransformPoint(m - e)), p1 = cam.WorldToScreenPoint(t.TransformPoint(m + e));
            if (p0.z <= 0 || p1.z <= 0) return -1; return new Vector2(p1.x - p0.x, p1.y - p0.y).magnitude;
        }
        void KordajGuncelle()
        {
            if (seyrekKafa == null || seyrekM.Count == 0) return; var cam = Camera.main; if (cam == null) return;
            if (!seyrekEksen) { SeyrekEksen(); if (!seyrekEksen) return; }
            var t = seyrekKafa.transform; float s = EkranBoy(cam, t, seyrekMerkez, seyrekS), l = EkranBoy(cam, t, seyrekMerkez, seyrekL);
            if (s < 0 || l < 0) return;
            float aralik = Mathf.Min(s / TEL_SAYI, l / (TEL_SAYI - 1));
            float a = Mathf.Clamp(1 - Mathf.Pow(1 - SEYREK_ORTU, aralik), SEYREK_ALT, SEYREK_MAX);
            TaniTelAralik = aralik; TaniTelAlfa = a;
            if (Mathf.Abs(a - seyrekA) < .01f) return; seyrekA = a;
            foreach (var m in seyrekM) if (m != null) m.color = new Color(SEYREK_RENK.r, SEYREK_RENK.g, SEYREK_RENK.b, a);
        }
        public float TaniTelAralik = -1, TaniTelAlfa = -1;
        public static PlayerView Build(Transform root, string model, bool isMe, Color forma, bool hakem = false, Gorunum gor = null)
        {
            var g = new GameObject(hakem ? "hakem" : isMe ? "ben" : "rakip"); g.transform.SetParent(root, false);
            var pv = g.AddComponent<PlayerView>(); pv.isMe = isMe; pv.hakem = hakem;
            var onceki = Kit.Topla; pv.kendiM = new List<Material>(); Kit.Topla = pv.kendiM;
            try { pv.Init(model, gor ?? new Gorunum { forma = forma, cerceve = Kit.Hex("#e9eef0") }); }
            finally { Kit.Topla = onceki; }
            return pv;
        }
        // Kurulumda yaratılan malzemeler (Kit.Topla). Önbellekli olanlar (dokuM, sacM) başka figürlerle paylaşıldığı için silinmez.
        List<Material> kendiM;
        // Sık yeniden kurulan yüzeyler (Dolap vitrini, portreler, afiş) Destroy(gameObject) yerine bunu çağırır.
        public void Sil()
        {
            if (kendiM != null)
            {
                foreach (var m in kendiM) if (m != null && !Kit.Paylasilan.Contains(m)) Destroy(m);
                kendiM = null;
            }
            Destroy(gameObject);
        }

        // 2026-10-31 (Unity incelemesi D9): UnityEngine.Object'te `??` Unity'nin null karşılaştırmasını atlar; Resources.Load
        // bugün gerçek null döndürdüğü için çalışıyordu, ama yok edilmiş nesnede sessizce yanlış dala gider. Açık kontrol.
        static T IlkBulunan<T>(params string[] yollar) where T : Object
        {
            foreach (var y in yollar) { var o = Resources.Load<T>(y); if (o != null) return o; }
            return null;
        }
        // Paylaşılan klipler (2026-11-21, yasin: "oyun boyutunun makul düzeyde tutulması, küçültülmesi"): maskot modelleri
        // (kedi, tavşan, panda, robot, iki hamamböceği) Tüycük'ün iskeletine ve pişmiş kliplerine giydirilir (maskot.py); altı FBX
        // aynı 37 klibi ayrı ayrı taşıyordu. iOS build raporu (TF 21 Kas): Animations 36,6 MB, oyuncu varlıklarının %57'si.
        // Ölçüm (bpy, her klipte 3 karede bir, 53 kemik + raket/top nesneleri): altısı Tüycük'le dönüşte < 1°, konumda 1e-5 aynı.
        // Bu modellerin _clips.json'ı klipKaynak: "tuycuk" taşır; KarakterImport onların animasyonunu içe aktarmaz, burada kaynak
        // FBX'in klipleri modelin Animation'ına eklenir. Legacy eğri yolları kök altındaki kemik yoludur, kök adı girmez: aynı
        // iskelette yol birebir aynı. Oyuncak beden tipleri (uzun, kadın, güçlü) farklı kemik boylarıyla kendi IK'sını taşır,
        // paylaşılmaz. Kaynak klipler bir kez yüklenir (statik); kaynak FBX'in ağı belleğe gelir ama sahneye kurulmaz.
        static readonly Dictionary<string, AnimationClip[]> paylasilanKlip = new Dictionary<string, AnimationClip[]>();
        static Animation KlipleriBagla(Transform model, Animation anim, string kaynak)
        {
            if (anim != null && anim.GetClipCount() > 0) return anim;   // eski FBX kendi kliplerini taşıyorsa onları kullan
            AnimationClip[] kl;
            if (!paylasilanKlip.TryGetValue(kaynak, out kl))
            {
                var hepsi = Resources.LoadAll<AnimationClip>("karakter/" + kaynak); var l = new List<AnimationClip>();
                foreach (var c in hepsi) if (c != null && c.legacy && !c.name.StartsWith("__preview__")) l.Add(c);
                kl = l.ToArray(); paylasilanKlip[kaynak] = kl;
                if (kl.Length == 0) Debug.LogWarning("Birdie Smash: paylaşılan klip kaynağı boş: karakter/" + kaynak); else Debug.Log("Birdie Smash: paylaşılan klip " + kaynak + " · " + kl.Length + " klip");
            }
            if (kl.Length == 0) return anim;
            // 2026-11-29: 21 Kas'taki donmanın kök nedeni. FBX'in kök boş nesnesi modelin adını taşır (kedi/oy_isk/root/...); kaynak
            // kliplerin eğri yolu tuycuk/oy_isk/root/... ile başlıyor, yol tutmayınca klip hiçbir kemiği sürmüyordu (ekran turu r227:
            // altı karede aynı poz). İskeleti taşıyan kök çocuğu kaynağın adına çevrilir; adla aranan başka nesne yok (kemikler,
            // __isaret'ler ve parçalar kendi adlarıyla bulunur).
            for (int i = 0; i < model.childCount; i++) { var c = model.GetChild(i); if (c.Find("oy_isk") != null) { if (c.name != kaynak) c.name = kaynak; break; } }
            if (anim == null) { anim = model.gameObject.AddComponent<Animation>(); anim.playAutomatically = false; }
            foreach (var c in kl) if (anim[c.name] == null) anim.AddClip(c, c.name);
            return anim;
        }
        void Init(string modelAd, Gorunum gor)
        {
            yaw = new GameObject("yon").transform; yaw.SetParent(transform, false);
            string yol = ModelYolu(modelAd, gor.tip);
            var prefab = IlkBulunan<GameObject>("karakter/" + yol, "karakter/" + modelAd, "karakter/oyuncak");
            var js = IlkBulunan<TextAsset>("karakter/" + yol + "_clips", "karakter/" + modelAd + "_clips"); string klipKaynak = null;
            if (js != null)
            {
                var meta = JsonUtility.FromJson<Meta>(js.text); if (meta != null) klipKaynak = meta.klipKaynak; tipMeta = meta != null && meta.tip != null && !string.IsNullOrEmpty(meta.tip.id) ? meta.tip : null; sacMeta = meta != null ? meta.sac : null; bantMeta = meta != null && meta.bant != null && meta.bant.r > 0 ? meta.bant : null;
                if (meta != null && meta.clips != null) foreach (var c in meta.clips) { if (c.poses > 0) Match.CLIP_N[c.name] = c.poses; LOOPS[c.name] = c.loop; if (c.adim > 0 && Match.ADIM_BOY.ContainsKey(c.name)) { Match.ADIM_BOY[c.name] = c.adim * SCALE; adimBoy[c.name] = c.adim * SCALE; } }
            }
            if (prefab != null)
            {
                PrefabAdi = prefab.name; modelAdi = DokuAdi(prefab.name, modelAd); model = Instantiate(prefab, yaw).transform; model.localPosition = Vector3.zero; model.localScale = Vector3.one * SCALE;
                anim = model.GetComponentInChildren<Animation>();
                if (!string.IsNullOrEmpty(klipKaynak) && klipKaynak != prefab.name) anim = KlipleriBagla(model, anim, klipKaynak);
                // Hayvan tipi (2026-11-15): yeni FBX değil; tipin bedeni + kürk rengi (ten hücresi) + saçsız baş + hayvan kafası/kulak/kuyruk
                // (Aksesuar.Kur hayvan, Aksesuar.Bel). Çağıranın Gorunum'u değişmez: kopya üstünde ten ve saç ezilir.
                var hv = !hakem && modelAd == "oyuncak" && gor != null && gor.tip != null ? Kozmetik.Bul(Kozmetik.TIP, gor.tip) : null; if (hv != null && hv.aks == null) hv = null;
                tenDuz = hv != null; if (hv != null) { gor = gor.Kopya(); gor.ten = Renk(hv.renk); gor.sacModel = "kel"; }
                tenAtlas = TenAtlasi(gor); Varyant(gor); Paint(gor); kafaId = gor.kafa; if (!hakem) RaketSekil.Uygula(model, gor.kafa);   // ten önce: Varyant gövde atlasını Paint'ten önce bağlıyor
                // 2026-11-01 (r115): ışın halesi çerçeve ağının kopyası; Paint içinde kurulunca kafa biçimi (kalp, elmas…) henüz uygulanmamıştı,
                // hale oval kaldı ve kalp çerçevenin dışında ikinci bir halka gibi göründü. Hale biçimden sonra kurulur.
                if (isinRenk.HasValue && kafa != null) IsinKur(isinRenk.Value);
                if (anim != null && anim["idle"] != null) Sample("idle", 0, null, 0, 1);
                var yon0 = model.localRotation; Calibrate(); AltKatmanKur(); if (!hakem) BasKur();
                if (!hakem) BakisKur(modelAd);   // bakış ekseni hesap pozunda (solakta aynadan önce)
                AynaKur(gor); if (solak) { AynaAc(); AynaKapat(true); }   // eşyalar figürün göründüğü duruşa takılır
                // 2026-11-14: hazır ağlı saç (karakter.json sac_model[].aks) şapkasızken kafaya takılır; şapkayla Varyant kısa kesimi açar
                // 2026-12-22: tel dokulu saçlar (s_*) SacAg ile; şapkanın altında kısalır ya da başa yatar. İnsan başına göre modellendi: maskotta takılmaz.
                var sc = hakem || modelAd != "oyuncak" ? new SacAg.Secim() : SacAg.Sec(gor.sacModel, gor.sapka); System.Action<Transform> yeniSac = null;
                SacHazir = SacAg.Yeni(sc.aks) ? null : sc.aks; Color? kil = gor.sac; if (SacAg.Yeni(sc.aks))
                {
                    var sr = gor.sac ?? (gor.sacModel == "sprint" ? Kit.Hex(PrefabAdi == "oyuncak_kadin" ? KADIN_SAC : SPRINT_LACIVERT) : tipMeta != null && !string.IsNullOrEmpty(tipMeta.sacRenk) ? Kit.Hex(tipMeta.sacRenk) : Kit.Hex("#2b1d14")); if (gor.yuz == "kalin_kas") kil = sr;   // gür kaş, saç rengi seçilmemişse modelin kendi saç rengini alır (2026-12-23)
                    string bd = SacAg.Beden(PrefabAdi, bantMeta != null ? bantMeta.r : 0); bool bv = gor.bant.HasValue && !sacBantGizle, sp = gor.sacParla; yeniSac = k => { var sg = SacAg.Kur(k, sc.aks, bd, bv, sc.sapka, sr, sp); if (sg != null) SacOturt(sg.transform, k, bd); };
                }
                bool sprintKadin = PrefabAdi == "oyuncak_kadin" && bantMeta != null && bantMeta.r > .12f;   // Sprint kadın (bant r .134): yüz 6–7 mm geride, Sprint saçı alçak
                if (!hakem) aksesuar = Aksesuar.Kur(model, kHead, Vector3.up, bantMeta, gor.sapka, gor.yuz, gor.forma, kil, SacAg.Yeni(sc.aks) ? null : sc.aks, hv != null ? hv.aks : null, yeniSac, gor.biyik, modelAd == "oyuncak" ? AcikSacId(gor) : null, sprintKadin ? .045f : 0, sprintKadin ? "kadin" : PrefabAdi == "oyuncak_uzun" ? "uzun" : modelAd == "kedi" || modelAd == "tavsan" || modelAd == "panda" || modelAd == "robot" ? "maskot" : null, modelAd == "oyuncak" ? (p, k) => SacOturt(p, k, SacAg.Beden(PrefabAdi, bantMeta != null ? bantMeta.r : 0)) : (System.Action<Transform, Transform>)null,
                    y => SapkaOturus.Uygula(y, gor.sapka, sc, gor.sacModel == "sprint" && !sc.parcaGizle, SacAg.Beden(PrefabAdi, bantMeta != null ? bantMeta.r : 0)), PrefabAdi,
                    y => SapkaAg.Kur(y, gor.sapka, gor.forma, SacAg.Beden(PrefabAdi, bantMeta != null ? bantMeta.r : 0), sc, gor.sacModel == "sprint" && !sc.parcaGizle));
                if (!hakem) mimik = Aksesuar.MimikKur(model, kHead, Vector3.up, bantMeta, modelAd, PrefabAdi);
                // Göz kapağı Oyuncak'ta oyuncunun tenini alır; hayvan kafası (hv) yüzü örttüğü için kapak/ağız kurulmaz.
                if (mimik != null && mimik.yuz != null) { if (hv != null) { Destroy(mimik.yuz.kok.gameObject); mimik.yuz = null; } else if (modelAd == "oyuncak") Aksesuar.YuzTen(mimik.yuz, YuzTeni(PrefabAdi)); }
                yuzRnd = new System.Random(GetInstanceID());
                // 2026-12-23: sırt ve bel ürünleri FBX'in kendi dikliğinde modellendi (tool/karakter/sirt). Calibrate modeli ayak-baş doğrusuna göre ~10°
                // geri yatırır; çerçeve dünya dikliğinden alınınca ürün gövdeye göre öne eğik kalıyor, askılar ve etekler önde formaya gömülüyordu.
                var govdeDik = yaw.rotation * (model.localRotation * Quaternion.Inverse(yon0)) * Vector3.up; if (solak) govdeDik = Ters(govdeDik);
                if (!hakem && Aksesuar.Var(gor.sirt)) { sirtKok = Aksesuar.Sirt(model, SirtAg.Var(gor.sirt) ? govdeDik : Vector3.up, gor.sirt, PrefabAdi); sirtHar = sirtKok != null ? sirtKok.GetComponent<SirtHareket>() : null; }
                if (!hakem && Aksesuar.Var(gor.kol)) kolKok = Aksesuar.Kol(model, Vector3.up, gor.kol, solak);   // kalkan ve kol eşyası raketsiz kolda
                if (!hakem && Aksesuar.Var(gor.bel)) Aksesuar.Bel(model, SirtAg.Var(gor.bel) ? govdeDik : Vector3.up, gor.bel, PrefabAdi);
                else if (hv != null) { var ky = Aksesuar.Bel(model, Vector3.up, hv.aks + "_kuyruk"); if (ky != null) ky.gameObject.AddComponent<PelerinSalinim>().Kuyruk(); }   // kuyruk bel eşyasıyla aynı yerde: bel eşyası takılıyken yok; yay 2026-11-15
                if (!hakem && Aksesuar.Var(gor.ayak)) ayakKok = Aksesuar.Ayak(model, Vector3.up, gor.ayak, modelAdi);
                else if (!hakem && AcikAyk != null && SirtAg.Var("ayk_" + AcikAyk)) ayakKok = Aksesuar.Ayak(model, Vector3.up, "ayk_" + AcikAyk, modelAdi, gor.ayakkabi);   // 2026-12-23: dört ekipman ayakkabısı da dokulu ağdan (klasik FBX'te)
                AynaAc();
                if (!hakem && kThigh.Count > 0)
                {   // ayak kilidi: boşta pozunda (taban y=0'da) bilek yüksekliği
                    ZincirKur(); bilek0 = new float[2];
                    for (int i = 0; i < 2; i++) bilek0[i] = kBacak[i * 3 + 2] != null ? Mathf.Max(.02f, yaw.InverseTransformPoint(kBacak[i * 3 + 2].position).y) : -1;
                    for (int i = 0; i < 2; i++) if (kBacak[i * 3 + 2] != null) ayakBurun[i] = Quaternion.Inverse(kBacak[i * 3 + 2].rotation) * (yaw.rotation * (Quaternion.Inverse(calib) * Vector3.forward));   // ayak kemiğinin yerelinde burun yönü (AyakBurun)
                    SmacKur();
                }
            }
            else Fallback(gor.forma);
            shadow = Kit.Prim(PrimitiveType.Quad, "golge", transform, new Vector3(0, .003f, 0), new Vector3(.9f, .9f, 1), Kit.Clear(new Color(0, 0, 0, .35f), Kit.RadialTex())).transform;
            shadow.localRotation = Quaternion.Euler(90, 0, 0);
            if (!hakem) { ringBg = Ring("nefes_zemin", .11f); ringFg = Ring("nefes", .08f); }
            yaw.localRotation = Quaternion.Euler(0, isMe ? 0 : 180, 0) * calib; if (solak) AynaKapat();
        }

        LineRenderer Ring(string n, float w)
        {
            var g = new GameObject(n); g.transform.SetParent(transform, false); var lr = g.AddComponent<LineRenderer>();
            lr.useWorldSpace = false; lr.widthMultiplier = w; lr.material = Kit.Clear(Color.white); lr.numCapVertices = 4; lr.positionCount = 0;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; lr.receiveShadows = false; return lr;
        }
        // Nefes halkası (HTML nefesHalka): doluyken görünmez; azaldıkça iki uçtan öne (kameraya) doğru kısalır,
        // %40 altında turuncu, %20 altında nabız atar. Anlam yalnız renkle verilmez: halkanın boyu miktarı söyler; kalıcı "Nefes"/"Yorgun"
        // etiketi 2026-11-14'te kalktı (yazı yerleşiminin dışındaydı), tek seferlik "Nefes al"/"Rakip yoruldu!" yazısı kalır.
        Transform takimDisk;
        // 2026-12-17 (yasin: halka iniş halkasıyla çakışıyordu, seçim "Alta taşı"): oyuncunun kendi nefesi Hud'daki alttaki nefes
        // çubuğunda; kendi ayağının altında halka çizilmez. Rakibin halkası kalır (onun altında iniş halkası olmaz).
        void ShowRing(float n, float dt, bool reduce)
        {
            if (ringBg == null) return;
            if (isMe) { ringA = 0; ringBg.enabled = ringFg.enabled = false; return; }
            ringA = Mathf.Clamp01(ringA + (n < .985f ? 1 : -1) * dt * 3.6f);
            bool on = ringA > 0; ringBg.enabled = ringFg.enabled = on; if (!on) return;
            const float R = .55f; const int N = 48;
            ringBg.positionCount = N + 1; for (int i = 0; i <= N; i++) { float a = i * Mathf.PI * 2 / N; ringBg.SetPosition(i, new Vector3(Mathf.Cos(a) * R, .01f, Mathf.Sin(a) * R)); }
            ringBg.startColor = ringBg.endColor = new Color(.03f, .06f, .07f, .55f * ringA);
            int m = Mathf.Max(2, Mathf.RoundToInt(N * n)); float c0 = -Mathf.PI / 2, half = n * Mathf.PI;   // kameraya bakan nokta: dünya -z
            ringFg.positionCount = n > .01f ? m + 1 : 0;
            for (int i = 0; i <= m && n > .01f; i++) { float a = c0 - half + 2 * half * i / m; ringFg.SetPosition(i, new Vector3(Mathf.Cos(a) * R, .012f, Mathf.Sin(a) * R)); }
            float nab = n < .2f && !reduce ? .55f + .45f * Mathf.Sin(Time.unscaledTime * 1000 / 110f) : 1;
            var col = n < .4f ? Kit.Hex("#ff9f7a") : Kit.Hex("#7ad7ff"); col.a = ringA * (n < .4f ? nab : 1);
            ringFg.startColor = ringFg.endColor = col;
        }
        public float RingAlpha { get { return ringA; } }

        Quaternion calib = Quaternion.identity;
        // Yön ve dikey hizalama İSKELETTEN (2026-10-26, yasin build 38: "3B olanlar ters görünüyor", "gerçekçi karakterler
        // render edilmiyor"). Unity ekran turu ölçtü: FBX kökünün doğrudan çocukları (bas__/goz__ işaretleri, servis topu
        // vekilleri) derili ağa göre X ekseninde 180° dönük geliyor; işaretten çıkarılan "ileri" bu yüzden tersti (Oyuncak'ta
        // yüz kameraya, rakipte sırt fileye bakıyordu) ve Rocketbox kökü yan yatmış, ağ zeminin 1 m altına gömülüydü.
        // Şimdi: boşta pozunda baş, iki üst kol ve iki ayak kemiğinden karakterin yukarı/sağ/ileri ekseni ölçülür, model
        // yaw'a göre dik ve +Z'ye bakar hâle döndürülür, tabanı y=0'a, ayak ortası eksene oturtulur. Kemik adları üç
        // iskeletin hepsinde bulunur: KayKit (head, upperarm.l, foot.l), Rocketbox (Bip01 Head, Bip01 L UpperArm,
        // Bip01 L Foot), sade/Mesh2Motion (head, upperarm_l, foot_l). İşaretler yalnız kemik bulunamazsa yedek.
        Transform kHead, kHip; readonly List<Transform> kThigh = new List<Transform>(), kCalf = new List<Transform>();
        static bool Sol(string n) { return n.EndsWith(".l") || n.EndsWith("_l") || n.Contains(" l ") || n.Contains("left"); }
        static bool Sag(string n) { return n.EndsWith(".r") || n.EndsWith("_r") || n.Contains(" r ") || n.Contains("right"); }
        void Calibrate()
        {
            Transform la = null, ra = null; var feet = new List<Transform>();
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant(); if (n.Contains("__")) continue;   // ağ/parça nesneleri kemik değil
                if (kHead == null && (n == "head" || n.EndsWith(" head"))) kHead = t;
                if (kHip == null && (n == "hips" || n == "pelvis" || n.EndsWith(" pelvis"))) kHip = t;
                if (n.Contains("upperarm")) { if (Sol(n)) la = t; else if (Sag(n)) ra = t; }
                if (n.Contains("foot") && !n.Contains("step") && !n.Contains("ik")) feet.Add(t);
                if (n.Contains("thigh") || n.Contains("upperleg")) kThigh.Add(t);
                if (n.Contains("calf") || n.Contains("lowerleg")) kCalf.Add(t);
            }
            // Sınır gerçek pozdan (kırpılma yok); koşan/sıçrayan oyuncu için. 2026-11-16 inceleme (fikir 22:05 #5a): hakem
            // oturur ve rallide kıpırdamaz; her kare kemikten sınır hesabı boşa gidiyordu. Hakemde içe aktarma sınırı (ayakta
            // bağlama pozu) %40 büyütülüp sabit kalır: oturuşta öne çıkan diz ve işaret eden kol bu kutunun içinde.
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                r.updateWhenOffscreen = !hakem;
                if (hakem) { var lb = r.localBounds; lb.Expand(lb.size * .4f); r.localBounds = lb; }
            }
            if (kHead == null || la == null || ra == null || feet.Count == 0) { CalibrateIsaret(); return; }
            Vector3 fm = Vector3.zero; foreach (var f in feet) fm += yaw.InverseTransformPoint(f.position); fm /= feet.Count;
            Vector3 up = yaw.InverseTransformPoint(kHead.position) - fm, right = yaw.InverseTransformPoint(ra.position) - yaw.InverseTransformPoint(la.position);
            Vector3 fwd = Vector3.Cross(right, up); if (fwd.sqrMagnitude < 1e-8f || up.sqrMagnitude < 1e-8f) { CalibrateIsaret(); return; }
            var R0 = Quaternion.LookRotation(fwd, up);
            model.localRotation = Quaternion.Inverse(R0) * model.localRotation;
            model.localPosition = Vector3.zero; Zemin(); calib = Quaternion.identity;
            VekilDuzelt(true);
        }
        // Tabanı y=0'a, ayak ortasını yaw eksenine oturt (dönüşten sonra). Derili ağın sınırı (bounds) bir sonraki çizime
        // dek eski pozda kalır; bu yüzden kemik konumlarından: ayak/parmak kemiklerinin en alçağı − taban payı (3,5 cm).
        void Zemin()
        {
            float minY = float.MaxValue; Vector3 fm = Vector3.zero; int k = 0;
            foreach (var t in model.GetComponentsInChildren<Transform>())
            {
                string n = t.name.ToLowerInvariant(); if (n.Contains("__") || n.Contains("step") || n.Contains("ik")) continue;
                bool ayak = n.Contains("foot"), uc = n.Contains("toe") || n.Contains("ball");
                if (!ayak && !uc) continue;
                var p = yaw.InverseTransformPoint(t.position); minY = Mathf.Min(minY, p.y); if (ayak) { fm += p; k++; }
            }
            if (minY == float.MaxValue) return; if (k > 0) fm /= k;
            model.localPosition -= new Vector3(fm.x, minY - .035f, fm.z);
        }
        // Kökün doğrudan çocukları (işaret, servis topu vekili) ağa göre dönük gelir: bas__isaret'i baş kemiğine en iyi
        // oturtan eksen dönüşü (24 aday) seçilir ve her örneklemeden sonra bu parçalara uygulanır (animasyon her karede
        // yerel değeri yeniden yazar; yazmadığı karede ikinci kez uygulanmasın diye son yazılan değer tutulur).
        Quaternion vekilF = Quaternion.identity; bool vekilVar; readonly List<Transform> vekil = new List<Transform>();
        readonly Dictionary<Transform, Pose> vekilSon = new Dictionary<Transform, Pose>();
        void VekilDuzelt(bool kur)
        {
            if (kur)
            {
                Transform bas = null;
                foreach (Transform c in model) { if (c.GetComponent<MeshRenderer>() == null) continue; if (c.name.StartsWith("bas__")) bas = c; vekil.Add(c); }
                if (bas == null || kHead == null) return;
                Vector3 hedef = model.InverseTransformPoint(kHead.position), m = bas.localPosition; float best = float.MaxValue;
                foreach (var e in new[] { Vector3.zero, new Vector3(180, 0, 0), new Vector3(0, 180, 0), new Vector3(0, 0, 180), new Vector3(90, 0, 0), new Vector3(-90, 0, 0), new Vector3(0, 0, 90), new Vector3(0, 0, -90), new Vector3(90, 180, 0), new Vector3(-90, 180, 0), new Vector3(0, 90, 0), new Vector3(0, -90, 0) })
                { var q = Quaternion.Euler(e); float d = (q * m - hedef).sqrMagnitude; if (d < best) { best = d; vekilF = q; } }
                vekilVar = vekilF != Quaternion.identity;
            }
            if (!vekilVar) return;
            foreach (var t in vekil)
            {
                Pose son; if (vekilSon.TryGetValue(t, out son) && son.position == t.localPosition && son.rotation == t.localRotation) continue;
                t.localPosition = vekilF * t.localPosition; t.localRotation = vekilF * t.localRotation; vekilSon[t] = new Pose(t.localPosition, t.localRotation);
            }
        }
        // Yedek (eski yol): işaretlerden "ileri".
        void CalibrateIsaret()
        {
            Transform head = null; var eyes = new List<Transform>();
            foreach (var t in model.GetComponentsInChildren<Transform>())
            {
                if (t.name.StartsWith("bas__")) head = t;
                if (t.name.StartsWith("goz") && t.name.Contains("__")) eyes.Add(t);
            }
            if (head == null || eyes.Count == 0) return;
            Vector3 e = Vector3.zero; foreach (var t in eyes) e += t.position; e /= eyes.Count;
            Vector3 f = yaw.InverseTransformDirection(e - head.position); f.y = 0;
            if (f.sqrMagnitude < 1e-8f) return;
            calib = Quaternion.FromToRotation(f.normalized, Vector3.forward);
        }

        public static string Etiket(string n)
        {
            int i = n.IndexOf("__"); string tag = i >= 0 ? n.Substring(i + 2) : "";
            int dot = tag.IndexOfAny(new[] { '.', ' ' }); if (dot >= 0) tag = tag.Substring(0, dot); return tag;
        }
        // Parça kanalları (HTML turParlat): 0 forma, 1 raket (cerceve/grip/tel/tel2), 2 bant, 3 bileklik.
        public readonly List<Renderer>[] kanal = { new List<Renderer>(), new List<Renderer>(), new List<Renderer>(), new List<Renderer>() };
        public Transform Model { get { return model; } }
        public Transform BasKemik { get { return kHead; } }   // 2026-12-22 menü kahramanı (Kahraman.BasSinirla): baş geriye yatışı yalnız orada sınırlanır
        string modelAdi;
        // Gömülü doku Unity'de malzemeye bağlanmıyor (ekran turu rapor.txt: Rocketbox ten malzemesi siyah, doku yok): gövde ve
        // baş renk dokusu FBX'ten çıkarılıp Resources'a kondu (<model>_govde / <model>_bas.jpg), malzeme adına göre bağlanır.
        Material DokuMalzeme(Material asil)
        {
            if (asil == null) return null; string n = asil.name.ToLowerInvariant(); string ek = n.Contains("body") || n.StartsWith("sp_boya") || n.StartsWith("ayk_ust_sp") ? "_govde" : n.Contains("head") ? "_bas" : null;
            return DokuMalzemeEk(ek);
        }
        Material DokuMalzemeEk(string ek)
        {
            if (ek == null) return null; var tx = Resources.Load<Texture2D>("karakter/" + modelAdi + ek); if (tx == null) return null;
            string anahtar = modelAdi + ek; bool tenli = ek == "_govde" && tenAtlas.HasValue && modelAdi.StartsWith("oyuncak");
            if (tenli) anahtar += "#" + ColorUtility.ToHtmlStringRGB(tenAtlas.Value) + (tenDuz ? "k" : "");
            Material m;
            if (tenli) { tenSira.Remove(anahtar); tenSira.Add(anahtar); }
            if (!dokuM.TryGetValue(anahtar, out m) || m == null)
            {
                if (tenli)
                {
                    tx = TenliAtlas(tx, tenAtlas.Value, tenDuz, boyaTx != null);
                    // 2026-10-31 (Unity incelemesi O3): her model × ton bir atlas kopyası (~1,3 MB) üretir ve statik sözlük
                    // onu sonsuza dek tutuyordu. En eski tonlar sözlükten düşer; yok etmek yerine bırakılır, çünkü sahnedeki bir
                    // figür hâlâ kullanıyor olabilir. Menüye dönüşteki UnloadUnusedAssets kullanılmayanı boşaltır.
                    while (tenSira.Count > TEN_LRU) { dokuM.Remove(tenSira[0]); tenSira.RemoveAt(0); }
                }
                dokuM[anahtar] = m = Kit.LitTex(Color.white, tx, .18f); Kit.Paylas(m);
                // 2026-10-26: Gerçekçi model düz/çamurlu görünüyordu (yalnız renk dokusu): kıvrım/kas/yüz normalden,
                // ten/kumaş/ayakkabı farkı parlaklık haritasından. Dosya yoksa (oyuncak, sade) eski malzeme birebir.
                Kit.Bump(m, Resources.Load<Texture2D>("karakter/" + modelAdi + ek + "_n"));
                Kit.Gloss(m, Resources.Load<Texture2D>("karakter/" + modelAdi + ek + "_mg"));
            }
            return m;
        }
        static readonly Dictionary<string, Material> dokuM = new Dictionary<string, Material>();
        static readonly List<string> tenSira = new List<string>(); const int TEN_LRU = 6;
        // 2026-10-31 (yasin: "Ten renkleri değiştirilemiyor"): Oyuncak ailesinde ten ayrı parça değil, gövde ağının renk
        // atlasında bir hücre. "__ten" etiketi olmadığı için ten tonu hiçbir şeye bağlanmıyordu. Atlas GPU'da bir RT'ye
        // kopyalanıp okunur (doku Read/Write kapalı ve ASTC: DokuAyar), ten hücreleri seçilen tona boyanır, sonuç model+ton
        // başına bir kez üretilir. Ton yoksa ("Modelin rengi") atlas aynen.
        // r93 düzeltmesi: ilk yazım her modelde teni 221,179,151 sandı; Blender'da ağın UV'leri ölçülünce (yüzey alanı payı)
        // modeller üç ten hücresini farklı rollerde kullanıyor: oyuncak 129,97,63 (%55), güçlü 209,160,142 (%67), kadın ve
        // uzun 221,179,151 (%36 / %61). Diğer ikisi o modelde küçük ayrıntı (dudak, kulak içi). Bu yüzden atlas başına asıl
        // ten hücresi tabloda; üç hücre de seçilen tona asıl tene oranlarıyla boyanır (ayrıntı tenden açık/koyu kalır).
        // Atlas yeniden üretilip roller değişirse tabloyu tool/karakter ölçümüyle güncelle.
        // 2026-12-22 yüz lekesi: güçlü ve uzun FBX ile atlası farklı üretimlerdendi, hücreler bir kaymıştı (dudak lacivert şort rengini,
        // iris teni okuyordu; kadında iris ile bebek yer değiştirmişti). PNG ağın sırasına göre düzeltildi: üç tipte de asıl ten 221,179,151,
        // dudak 209,160,142, iris 129,97,63. İris ten seçimiyle boyanmaz.
        Color? tenAtlas; bool tenDuz; public static string TenTani = "yok";   // ekran turu tanısı
        static readonly Color32[] TEN_HUCRE = { new Color32(221, 179, 151, 255), new Color32(209, 160, 142, 255), new Color32(129, 97, 63, 255), new Color32(201, 151, 126, 255) };   // 3: Güçlü/Uzun dudak halkası (agiz_insan.py, tip atlasının (2,4) hücresi)
        static Color32 AsilTen(string atlas)
        {
            if (atlas == "oyuncak_govde") return TEN_HUCRE[2];
            return TEN_HUCRE[0];
        }
        // 2026-12-22 gri ten: ortam ışığı mavi-yeşil (GameRoot ambientSkyColor #6f8590 = 1 : 1,2 : 1,3). Doygun ten bunu kaldırır; açık tonda
        // (#f6d7c3) kırmızı fazlası ışığın mavi fazlasıyla birebir sıfırlanıyor, yüz kül grisi çıkıyordu (Dolap r532: doygunluk .21 → .02;
        // Güçlü ve Uzun'un kendi teni 221,179,151 de aynı). Seçilen ton bir "ekranda görünecek renk": boyaya ışığın tersiyle yazılır,
        // parlaklığı korunur. Sprint'in kendi rengi doygun, ona dokunulmaz; kürk (tenDuz) ton değil, aynen.
        // Güç tonun solukluğuna göre: soluk tonda (doygunluk .25 altı) tam, doygun tonda yarıya yakın; ton açısı kaymasın (r573'te tam
        // güçle bronz ve esmer 4° kızarmıştı), yeşil kanala dokunulmaz.
        static readonly Color TEN_ISIK = new Color(.879f, 1, 1.11f);
        public static Color TenIsik(Color c)
        {
            float mx = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), doy = mx > 0 ? (mx - Mathf.Min(c.r, Mathf.Min(c.g, c.b))) / mx : 0, g = Mathf.Lerp(1, .45f, Mathf.Clamp01((doy - .25f) / .25f));
            var o = new Color(c.r / Mathf.Lerp(1, TEN_ISIK.r, g), c.g, c.b / Mathf.Lerp(1, TEN_ISIK.b, g));
            float k = Mathf.Min((.299f * c.r + .587f * c.g + .114f * c.b) / Mathf.Max(.01f, .299f * o.r + .587f * o.g + .114f * o.b), .99f / Mathf.Max(o.r, .01f)); return new Color(o.r * k, o.g * k, o.b * k, 1);
        }
        Color? TenAtlasi(Gorunum g)
        {
            if (tenDuz || g == null) return g != null ? g.ten : null; if (g.ten.HasValue) return TenIsik(g.ten.Value);
            return modelAdi == "oyuncak_guclu" || modelAdi == "oyuncak_uzun" ? TenIsik(TEN_HUCRE[0]) : (Color?)null;
        }
        // Göz kapağının rengi: yüzün atlas hücresi (Blender'da baş bandı UV'lerinden sayıldı: üç tipte de 0),
        // oyuncu ten seçtiyse TenliAtlas'ın aynı oranıyla boyanmış hâli. r416: kapak AsilTen'i (kahverengi hücre) alıyordu.
        Color YuzTeni(string prefab)
        {
            if (boyaTx != null) return tenAtlas.HasValue ? (Color)tenAtlas.Value : (Color)SprintAsilTen(prefab);
            var h = TEN_HUCRE[0];
            if (!tenAtlas.HasValue) return h;
            Color32 tn = tenAtlas.Value, asil = AsilTen(prefab + "_govde");
            return tenDuz ? (Color)tn : (Color)new Color32(Oran(tn.r, h.r, asil.r), Oran(tn.g, h.g, asil.g), Oran(tn.b, h.b, asil.b), 255);
        }
        static bool Yakin(Color32 a, Color32 b) { return Mathf.Abs(a.r - b.r) <= 8 && Mathf.Abs(a.g - b.g) <= 8 && Mathf.Abs(a.b - b.b) <= 8; }
        static byte Oran(byte ton, byte hucre, byte asil) { return (byte)Mathf.Clamp(Mathf.RoundToInt(ton * (float)hucre / Mathf.Max(1, asil)), 0, 255); }
        // duz (2026-11-15 hayvan kürkü, r186): oranlı boyama insan teni için; kürkte ayrıntı hücresi asıl tenden açıksa oran 255'e
        // kırpılıp rengi kaydırıyordu (turuncu kedi kolu sarı-yeşil çıktı). Kürk üç hücreye de aynı renkle, oransız yazılır.
        // Sprint (2026-12-21, yasin: Sprint III taban model, "Seçimle değişsin"): ten düz hücre değil, gölgeli boyama (yüz, kol, bacak
        // atlasın sol alt çeyreğinde; el, kulak, burun, göz kapağı sağ alt 6×6 hücre ızgarasında). Ten yeri piksel konumundan bilinir
        // (tool/karakter/sprint_kur.py ile aynı yerleşim): bu piksellerde renk = piksel × ton / SPRINT_TEN (gölge ve yanak oranı korunur).
        // Sol üst çeyrek eski 512'lik atlas (eski ayakkabı çeşitlerinin tabanı); ona ve forma yarısına dokunulmaz.
        public static readonly Color32 SPRINT_TEN = new Color32(215, 138, 91, 255);
        // 2026-12-22: Güçlü ve Uzun'un gövdesi Sprint ağlarından geliyor (tool/karakter/sprint/tip_beden.py): atlas düzeni ve boya dokusu Sprint'le
        // ortak, ten kendi yüzlerinin teni.
        static bool SprintGovdeli(string ad) { return ad != null && (ad.StartsWith("oyuncak_guclu") || ad.StartsWith("oyuncak_uzun")); }
        static Color32 SprintAsilTen(string ad) { return SprintGovdeli(ad) ? TEN_HUCRE[0] : SPRINT_TEN; }
        static readonly int[] SPRINT_TEN_HUCRE = { 5 * 6 + 5, 0 * 6 + 5, 2 * 6 + 5, 2 * 6 + 4 };   // satır × 6 + sütun (satır yukarıdan)
        static bool SprintTen(int x, int y, int w, int h)
        {
            if (y >= h / 2) return false;            // üst yarı: forma ve eski atlas
            if (x < w / 2) return true;              // sol alt çeyrek: ten boyaması
            int c = Mathf.Min(5, (x - w / 2) * 12 / w), r = Mathf.Min(5, (h / 2 - 1 - y) * 12 / h), k = r * 6 + c;
            foreach (var t in SPRINT_TEN_HUCRE) if (t == k) return true;
            return false;
        }
        static Texture2D TenliAtlas(Texture2D kaynak, Color ten, bool duz = false, bool sprint = false)
        {
            int w = kaynak.width, h = kaynak.height;
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(kaynak, rt); var once = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = kaynak.name + "_ten", filterMode = kaynak.filterMode, anisoLevel = kaynak.anisoLevel, wrapMode = kaynak.wrapMode };
            t.ReadPixels(new Rect(0, 0, w, h), 0, 0, false); RenderTexture.active = once; RenderTexture.ReleaseTemporary(rt);
            if (sprint)
            {
                Color32 tt = ten, sa = SprintAsilTen(kaynak.name); var sp = t.GetPixels32(); int sy = 0;
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    if (!SprintTen(x, y, w, h)) continue; int i = y * w + x; var q = sp[i];
                    sp[i] = new Color32(Oran(tt.r, q.r, sa.r), Oran(tt.g, q.g, sa.g), Oran(tt.b, q.b, sa.b), q.a); sy++;
                }
                TenTani = kaynak.name + " " + w + "x" + h + " Sprint ten → " + tt.r + "," + tt.g + "," + tt.b + " piksel " + sy;
                t.SetPixels32(sp); t.Apply(true, true); return t;
            }
            Color32 tn = ten, asil = AsilTen(kaynak.name); var yeni = new Color32[TEN_HUCRE.Length];
            for (int k = 0; k < TEN_HUCRE.Length; k++) { var c = TEN_HUCRE[k]; yeni[k] = duz ? new Color32(tn.r, tn.g, tn.b, 255) : new Color32(Oran(tn.r, c.r, asil.r), Oran(tn.g, c.g, asil.g), Oran(tn.b, c.b, asil.b), 255); }
            var px = t.GetPixels32(); int say = 0;
            int hs = duz || kaynak.name == "oyuncak_govde" ? 3 : 2;   // 2: iris hücresi dışarıda (tip atlasları); 3. dizin yalnız tip atlasının dudağı
            for (int i = 0; i < px.Length; i++)
            {
                for (int k = 0; k < hs; k++) if (Yakin(px[i], TEN_HUCRE[k])) { px[i] = yeni[k]; if (Yakin(TEN_HUCRE[k], asil)) say++; goto sonraki; }
                if (hs == 2 && Yakin(px[i], TEN_HUCRE[3])) px[i] = yeni[3];   // tip atlasında dudak halkası tenle birlikte koyulaşır
                sonraki:;
            }
            TenTani = kaynak.name + " " + w + "x" + h + " asıl ten " + asil.r + "," + asil.g + "," + asil.b + " → " + tn.r + "," + tn.g + "," + tn.b + " eşleşen " + say;
            if (say == 0) { Object.Destroy(t); return kaynak; }   // atlasta ten hücresi yok: dokuya dokunma
            t.SetPixels32(px); t.Apply(true, true); return t;
        }
        // Sprint boyanabilir parçalar (2026-12-21): forma, kolluk, şort, saç, bant, bileklik, ayakkabı üstü <model>_boya gri dokusu × seçilen
        // renk; seçim yoksa (şort, saç, ayakkabı "Modelin rengi") gövde atlasının kendi rengi (DokuMalzeme sp_boya → _govde). Forma hep
        // takım rengi alır: oyuncu ve rakip ayırt edilir. Doku yoksa (diğer modeller) bu yol kapalı, görünüş birebir eski.
        Texture2D boyaTx; static readonly Dictionary<string, Material> boyaM = new Dictionary<string, Material>();
        Material BoyaMalzeme(Color c, float parlak)
        {
            // anahtarda doku adı da var: Sprint kadın kendi _boya dokusunu kullanır, aynı renkte erkeğin malzemesi gelmesin (2026-12-22)
            string k = (boyaTx != null ? boyaTx.name : "") + "#" + ColorUtility.ToHtmlStringRGBA(c) + parlak.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture); Material m;
            if (!boyaM.TryGetValue(k, out m) || m == null) { boyaM[k] = m = Kit.LitTex(c, boyaTx, parlak); Kit.Paylas(m); }
            return m;
        }
        // Forma baskısı (2026-12-22): amblem, göğüs çizgisi ve sırttaki çift çizgi gri × takım rengiyle takım renginin açığına dönüp
        // okunmuyordu. Aynı ağın üstüne ikinci malzeme (Standard cutout, tool/karakter/sprint/baski.py) çizilir: takım rengi değişir, baskı
        // beyaz kalır; açık renk formada laciverte döner. Doku atlasın üst yarısını taşır (UV v .5–1), malzeme ölçeği onu bütüne yayar.
        static readonly Material[] baskiM = new Material[2];
        static Material BaskiMalzeme(Color forma)
        {
            int k = .299f * forma.r + .587f * forma.g + .114f * forma.b > .78f ? 1 : 0; if (baskiM[k] != null) return baskiM[k];
            var tx = Resources.Load<Texture2D>("karakter/oyuncak_baski"); if (tx == null) return null; tx.wrapMode = TextureWrapMode.Clamp;
            var m = Kit.LitTex(Kit.Hex(k == 1 ? "#1b2a55" : "#fbf6e6"), tx, .25f); m.name = "sprint_baski"; m.mainTextureScale = new Vector2(1, 2); m.mainTextureOffset = new Vector2(0, -1);
            m.SetFloat("_Mode", 1); m.SetOverrideTag("RenderType", "TransparentCutout"); m.SetFloat("_Cutoff", .5f); m.EnableKeyword("_ALPHATEST_ON");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest; Kit.Paylas(m); return baskiM[k] = m;
        }
        // Forma deseni (2026-12-22): forma ağları desen yerleşimini UV2'de taşır (KarakterImport), Birdie/Forma onu okur; ağ kopyası yok. Eski
        // yol çalışırken uv2'yi uv'ye kopyalıyordu, oyuncuda ağlar okunamadığı için Sprint'te desen atlas UV'siyle yanlış yere düşüyordu.

        // Uzak model aç/kapa (UzakAg). Takılı ağın sade eşi varsa değişir; sade eş desen UV2'sini ve biye alt ağını da taşır. Kapanınca saklanan
        // tam ağ geri gelir. Yalnız durum değişince iş yapar.
        int sadeTur; readonly List<KeyValuePair<SkinnedMeshRenderer, Mesh>> uzakTam = new List<KeyValuePair<SkinnedMeshRenderer, Mesh>>(); readonly List<KeyValuePair<MeshFilter, Mesh>> uzakSac = new List<KeyValuePair<MeshFilter, Mesh>>();
        public bool Uzakta { get { return sadeTur == 2; } }
        // 0 tam, 1 gövde sade ama saç, yüz, kol ve bacak tam, 2 hepsi sade. 1: canlı rallide senin oyuncun, tekrarda arkadaki hakemler. 2026-12-23 (r782, telefon
        // boyunda yan yana): sade saçın tutamları arkadan bakınca kırık görünüyordu, gövdede fark yoktu.
        public void Uzak(bool ac) { Sade(ac ? 2 : 0); }
        public void Sade(int tur)
        {
            if (sadeTur == tur) return; bool sac = sadeTur == 2 || tur == 2;
            if (sac) SacEzBirak(); UzakTak(false); sadeTur = tur; if (tur > 0) UzakTak(true, tur == 1); if (sac) SacEzAg();   // ezilen saç (SacEz) geçici ağ takar: önce asıl ağ, sonra yeni ağ üstünden sürer
        }
        // Takılı ürünlerin (şapka, sırt, kol, bel, ayakkabı) sade eşi (SirtAg.Uzak). 2026-12-23 hız denetimi: listeler dosyalarda vardı ama hiç
        // takılmıyordu; iki oyuncu da en ağır takımı giyince ralli ana sürümden %35 ağır çiziliyordu (r751).
        void UrunSade()
        {
            foreach (var f in GetComponentsInChildren<MeshFilter>(true)) { var u = SirtAg.Uzak(f.sharedMesh); if (u == null) continue; uzakSac.Add(new KeyValuePair<MeshFilter, Mesh>(f, f.sharedMesh)); f.sharedMesh = u; }
            foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true)) { var u = SirtAg.Uzak(r.sharedMesh); if (u == null) continue; uzakTam.Add(new KeyValuePair<SkinnedMeshRenderer, Mesh>(r, r.sharedMesh)); r.sharedMesh = u; }
        }
        // 1'de tam kalanlar: saç; çorabı taşıyan bacak, kol ve kolluk (iki katman ayrı seyrelince ten çorabın ve kolun üstünden benek benek çıkıyordu, r793);
        // varsayılan dışındaki eski ayakkabılar (burun boyasının kenarı seyrelince kırılıyor, r665).
        static bool SadeKalmaz(string ad) { return Etiket(ad) == "sac" || ad.StartsWith("sp_bacak") || ad.StartsWith("sp_kol") || Etiket(ad) == "ayakkabi" && !ad.StartsWith("ayk_klasik"); }
        void UzakTak(bool ac, bool sacTam = false)
        {
            if (!ac) { foreach (var k in uzakTam) if (k.Key != null) k.Key.sharedMesh = k.Value; uzakTam.Clear(); foreach (var k in uzakSac) if (k.Key != null) k.Key.sharedMesh = k.Value; uzakSac.Clear(); return; }
            UrunSade();
            if (!sacTam) foreach (var f in GetComponentsInChildren<MeshFilter>(true)) { var su = SacAg.Uzak(f.sharedMesh); if (su == null) continue; uzakSac.Add(new KeyValuePair<MeshFilter, Mesh>(f, f.sharedMesh)); f.sharedMesh = su; }   // dolap saçı
            var ag = GetComponentInChildren<UzakAg>(true); if (ag == null) return;
            foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (sacTam && SadeKalmaz(r.gameObject.name)) continue;
                var m = r.sharedMesh; var u = ag.Bul(m); if (u == null) continue;
                uzakTam.Add(new KeyValuePair<SkinnedMeshRenderer, Mesh>(r, m)); r.sharedMesh = u;
            }
        }
        void Paint(Gorunum g)
        {
            tenAtlas = TenAtlasi(g); boyaTx = modelAdi != null ? Resources.Load<Texture2D>("karakter/" + (SprintGovdeli(modelAdi) ? "oyuncak" : modelAdi) + "_boya") : null;
            // Dokulu modelde (Gerçekçi) forma = gövde dokusu × takım rengi + normal: forma dokusu açık gri gövde, koyu gri
            // yaka/raglan/kol ağzı; takım rengi gölgesi ve iki tonlu kesimiyle görünür. Doku yoksa eski düz renk birebir.
            // 2026-10-26 (oyun tasarımı incelemesi, r22 oyuncak_12/15: iki oyuncu da lacivert): oyuncak ailesinin _govde
            // dokusu renk ATLASI (oyuncak.py, 8×8 düz hücre); forma ağı atlasa girmez ama UV'si bir hücreye (lacivert şort)
            // düşüyordu → takım rengi × lacivert = iki takım da koyu lacivert. Doku × renk yalnız tinte hazır (açık gri
            // forma dokusu) modelde: ölçüt normal haritası (_govde_n) — bugün yalnız Gerçekçi. Atlas modeli düz takım rengi.
            var govdeTx = modelAdi != null && Resources.Load<Texture2D>("karakter/" + modelAdi + "_govde_n") != null
                ? Resources.Load<Texture2D>("karakter/" + modelAdi + "_govde") : null;
            // 2026-10-27 forma kumaşı görünür (yasin: "forma tişört"): dokulu modelde kumaşın kendi forma dokusu
            // (<model>_forma_<kumas>: rocketbox_kit.py _kumas; hafif yan panel + delik, nefes çift şerit, esnek çapraz kuşak) ve
            // parlaklığı. Dosya yoksa (klasik, ya da doku üretilmemiş model) gövde dokusu: bugünkü görünüş birebir.
            var formaTx = govdeTx != null && g.kumas != null ? Resources.Load<Texture2D>("karakter/" + modelAdi + "_forma_" + g.kumas) : null;
            // Desen (2026-11-21; 2026-12-22 maske dokusu + Birdie/Forma): Tüycük'ün forması tüy gövdesidir, desen almaz. Düz desen = varsayılan forma.
            var desenM = govdeTx == null && modelAdi != "tuycuk" ? Desen.Malzeme(g.desen, g.forma) : null; bool desenli = desenM != null;
            var formaM = govdeTx != null ? Kit.LitTex(g.forma, formaTx ?? govdeTx, .25f) : desenli ? desenM : Kit.Lit(g.forma, .25f);
            if (govdeTx != null)
            {
                Kit.Bump(formaM, Resources.Load<Texture2D>("karakter/" + modelAdi + "_govde_n"));
                Kit.Gloss(formaM, Resources.Load<Texture2D>("karakter/" + modelAdi + "_govde_mg"), KumasParlak(g.kumas));
            }
            if (boyaTx != null && !desenli) formaM = BoyaMalzeme(g.forma, .25f);
            var M = new Dictionary<string, Material> { { "forma", formaM } };
            // Şort (2026-10-27): Gerçekçi'de ayrı derili ağ (rb_sort__sort, doku açık gri) → doku × şort rengi, seçim yoksa eski
            // lacivert (SORT_VARSAYILAN; doku 2026-10-27'ye dek bu rengi basılı taşıyordu). Düz renkli modelde (Sade) yalnız
            // oyuncu seçtiyse boyanır; seçim yoksa FBX'in kendi rengi. Hakem şortu aşağıda ayrıca lacivert (#0a1530).
            if (govdeTx != null)
            {
                var sm = Kit.LitTex(g.sort ?? Kit.Hex(SORT_VARSAYILAN), govdeTx, .2f); Kit.Bump(sm, Resources.Load<Texture2D>("karakter/" + modelAdi + "_govde_n"));
                Kit.Gloss(sm, Resources.Load<Texture2D>("karakter/" + modelAdi + "_govde_mg")); M["sort"] = sm;
            }
            else if (g.sort.HasValue) M["sort"] = Kit.Lit(g.sort.Value, .2f);
            // Karın (2026-10-29, Tüycük: tc_karin__karin): gövde forma rengiyle boyandığı için karın aynı rengin açığı (beyaza %60);
            // rakip ve hakem de kendi renklerinin açığını alır. Etiket yalnız Tüycük'te var: diğer modeller birebir aynı.
            M["karin"] = Kit.Lit(Color.Lerp(g.forma, Color.white, .6f), .3f);
            aykDoku = govdeTx;
            if (g.cerceve.HasValue) M["cerceve"] = Kit.Lit(g.cerceve.Value, .6f);
            isinRenk = g.isin && g.cerceve.HasValue && !hakem ? g.cerceve : null;
            if (g.saft.HasValue) M["koyu"] = Kit.Lit(g.saft.Value, .45f);   // şaft, boğaz ve dip kapağı (raket_koyu__koyu)
            if (g.bant.HasValue) M["bant"] = Kit.Lit(g.bant.Value, .2f); if (g.bilek.HasValue) M["bilek"] = Kit.Lit(g.bilek.Value, .2f);
            if (g.grip.HasValue) M["grip"] = g.gripCizgi ? Kit.LitTex(g.grip.Value, CizgiDoku(), .1f) : Kit.Lit(g.grip.Value, .15f); if (g.tel.HasValue) M["tel"] = Kit.Lit(g.tel.Value, .5f); if (g.tel2.HasValue) M["tel2"] = Kit.Lit(g.tel2.Value, .5f);
            if (isinRenk.HasValue) IsinMalzeme(M, isinRenk.Value);
            if (boyaTx != null)
            {   // Sprint: düz renk yerine boya dokusu (çizgi, biye ve gölge kalır); şort seçimi bu modelde artık görünür
                if (g.sort.HasValue) M["sort"] = BoyaMalzeme(g.sort.Value, .2f); else M.Remove("sort");
                if (g.bant.HasValue) M["bant"] = BoyaMalzeme(g.bant.Value, .2f);
                if (g.bilek.HasValue) M["bilek"] = BoyaMalzeme(g.bilek.Value, .2f);
            }
            if (g.ten.HasValue) M["ten"] = Kit.Lit(tenAtlas.Value, .3f); if (g.sac.HasValue) { M["sac"] = Kit.Lit(g.sac.Value, .2f); if (g.sacParla) Parlat(M["sac"]); } if (g.ayakkabi.HasValue) M["taban"] = Kit.Lit(g.ayakkabi.Value, .25f);
            bool bantGizle = sacBantGizle;
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                string tag = Etiket(r.gameObject.name);
                // hakemde raket ve top (pozla kurulan rijit parçalar = deri ağı olmayan MeshRenderer'lar) gizli
                if (tag == "ayakkabi") { AyakkabiBoya(r, g.ayakkabi); continue; }
                if (tag == "kulak" && Aksesuar.Var(g.sapka)) { r.enabled = false; continue; }   // maskot kulağı/anteni şapkayı delmesin (maskot.py)
                if (tag == "sac" && r.gameObject.name.StartsWith("sac_")) { SacBoya(r, g.sac, g.sacParla); continue; }
                if (tag == "isaret" || (tag == "bant" && (!g.bant.HasValue || bantGizle)) || (tag == "bilek" && !g.bilek.HasValue) || (hakem && !(r is SkinnedMeshRenderer))) { r.enabled = false; continue; }
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                if (tag == "forma" && modelAdi == "tuycuk") { var sk = r as SkinnedMeshRenderer; if (sk != null) sk.sharedMesh = SapkaAg.Tuysuz(sk.sharedMesh, g.sapka); }   // tepe tüyü kapalı şapkadan çıkmasın
                int kn = tag == "forma" ? 0 : tag == "cerceve" || tag == "grip" || tag == "tel" || tag == "tel2" ? 1 : tag == "bant" ? 2 : tag == "bilek" ? 3 : -1; if (kn >= 0) kanal[kn].Add(r);
                Material m; M.TryGetValue(tag, out m);
                if (m != null && (tag == "ten" || tag == "sac" || tag == "taban") && DokuluMu(r)) m = null;   // dokulu parça kendi dokusunu korur
                if (m == null)
                {
                    var asl = r.sharedMaterials; bool degisti = false;
                    for (int k = 0; k < asl.Length; k++) { var dm = DokuMalzeme(asl[k]); if (dm != null) { asl[k] = dm; degisti = true; } }
                    if (degisti)
                    {
                        var ds = r as SkinnedMeshRenderer; if (desenli && ds != null && ds.sharedMesh != null && r.gameObject.name.StartsWith("oy_govde") && ds.sharedMesh.subMeshCount > asl.Length) { System.Array.Resize(ref asl, asl.Length + 1); asl[asl.Length - 1] = formaM; }   // sırt biyesi (KarakterImport.BiyeUv)
                        r.sharedMaterials = asl; continue;
                    }
                    if (r.sharedMaterial == null || r.sharedMaterial.shader == null || r.sharedMaterial.shader.name.Contains("Error")) m = Kit.Lit(Color.gray); else continue;
                }
                var arr = r.sharedMaterials; for (int k = 0; k < arr.Length; k++) arr[k] = m; if (arr.Length == 0) arr = new[] { m };
                if (tag == "forma" && boyaTx != null && r.gameObject.name.StartsWith("sp_tisort")) { var bm = desenli || hakem ? null : BaskiMalzeme(g.forma); arr = bm != null ? new[] { m, bm } : new[] { m }; }
                r.sharedMaterials = arr;
            }
            if (hakem) { var hg = Kit.Lit(Kit.Hex("#0a1530"), .2f); foreach (var r in model.GetComponentsInChildren<Renderer>()) if (r.gameObject.name.Contains("__sort")) r.sharedMaterial = hg; }
            // Salınım yayı (HTML player(): sw > .3 iken omuz çevresinde 3 beyaz yay, alfa sw·.5): 3B'de raket kafasının izi.
            // Hareketi azalt açıkken çizilmez (HTML ile aynı).
            if (!hakem) foreach (var t in model.GetComponentsInChildren<Transform>()) if (t.name.StartsWith("raket_kafa")) { kafa = t; break; }
            if (kafa != null)
            {
                yay = kafa.gameObject.AddComponent<TrailRenderer>(); yay.time = .12f; yay.minVertexDistance = .03f; yay.emitting = false;
                yay.widthCurve = YayGenislik(YAY_GENIS_MAX); yay.material = Kordaj.IzMalzeme(Color.white);
                yay.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; yay.receiveShadows = false;
            }
        }
        Transform kafa; TrailRenderer yay; Color? isinRenk; string kafaId;
        // Salınım izi raketin ARKASINDA kalır (2026-12-14, yasin: "rakibin raketinin içi beyaz gözüküyor, bunu çözmüştük ama
        // yeniden başımıza geldi; best-practice çözüm, kalıcı olsun"). İz raket_kafa'nın merkezinden çıkıyor ve en yeni ucu tam
        // genişlikte (0,14 m, kafanın kısa ekseninin ~%80'i) eklemeli beyazdı: iz açıkken en yeni parçası HER karede kordajın
        // üstüne çiziliyordu. Uzaktaki rakip kameraya doğru vurunca (smaç, drive, servis karşılama) noktalar kafanın üstüne yığılıyor,
        // eklemeli alfa birikip raketin içi beyaz bir disk oluyordu; #266'da hızlı vuruşun ileri salınımı birkaç kareye yayıldı, iz
        // daha uzun açık kaldı. 30 Eki ve 14 Kas düzeltmeleri yalnız tel alfasını ayarlamıştı, iz hiç ele alınmamıştı.
        // Silah izlerinde olağan yol: iz bıçağın gerisinden başlar. (1) Genişlik ve alfa en yeni uçta 0, ömrün ~%30'unda tam
        // (YAY_KOPUK): iz kafadan kopuk, arkasından akar. (2) Ekranda yana kaymayan salınım iz bırakmaz: kafanın hızının bakış
        // doğrultusuna dik bileşeni (ekrandaki kayma) toplam hıza oranla alfa ölçeklenir, YAY_YANAL_MIN m/sn altında yayım kapanır.
        // Kural tool/kordaj_kapi.py'de (PR CI) ve ekran turunda (kordaj.txt, Game/EkranTuruKordaj.cs) ölçülür.
        public const float YAY_KOPUK = .3f, YAY_YANAL_MIN = 2.5f, YAY_SONUS = .04f, YAY_GENIS_MAX = .14f;
        float yaySonus = 1;
        static AnimationCurve YayGenislik(float w) { w = Mathf.Min(w, YAY_GENIS_MAX); return new AnimationCurve(new Keyframe(0, 0), new Keyframe(YAY_KOPUK, w), new Keyframe(1, 0)); }
        Vector3 yayOnceki; bool yayOncekiVar; float yayYanal = 1;
        // Kafanın ekranda yana kayma oranı (0 = tam kameraya doğru/kameradan uzağa, 1 = tam yana); yayım için en az hız da döner.
        float YayYanal(float dt, out float yanalHiz)
        {
            yanalHiz = 0; var p = kafa.position; var cam = Camera.main;
            if (!yayOncekiVar || dt <= 1e-4f || cam == null) { yayOnceki = p; yayOncekiVar = true; return 0; }
            var v = (p - yayOnceki) / dt; yayOnceki = p; float h = v.magnitude; if (h < 1e-3f) return 0;
            var bak = (p - (solak ? Ters(cam.transform.position) : cam.transform.position)).normalized; var yan = v - Vector3.Dot(v, bak) * bak; yanalHiz = yan.magnitude;
            return yanalHiz / h;
        }
        // Işın raketi (2026-11-01, yasin: "ışın kılıcıyla oynama falan da olabilecek, yaratıcılıkta sınır tanıma"). Yalnız görünüş.
        // Sahnede bloom yok (yerleşik hat, mobil bütçe): parlama üç katmanla kurulur. (1) Çerçeve beyaza yakın çekirdek + güçlü
        // emisyon, kordaj aynı rengin emisyonu (ışık açısından bağımsız hep parlak). (2) Hale: çerçeve ağlarının eklemeli kopyası,
        // kafa merkezinden %9 büyük, gölge düşürmez; kordaj boşluğunu doldurmaz çünkü yalnız boru kopyalanır. (3) Salınım izi
        // beyaz yerine kaplama renginde, iki kat geniş. Hareketi azalt kuralı izde aynen geçerli (iz çizilmez, hale durur).
        static void IsinMalzeme(Dictionary<string, Material> M, Color c)
        {
            var cek = Kit.Lit(Color.Lerp(c, Color.white, .55f), .8f); cek.EnableKeyword("_EMISSION"); cek.SetColor("_EmissionColor", c * 1.3f);
            cek.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; M["cerceve"] = cek;
            var tel = Kit.Lit(Color.Lerp(c, Color.white, .3f), .5f); tel.EnableKeyword("_EMISSION"); tel.SetColor("_EmissionColor", c * .9f);
            tel.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; M["tel"] = tel; M["tel2"] = tel;
        }
        // 2026-12-17: hale kafa merkezinden %9 büyütülmüş kopyaydı, borunun dışına kayan ikinci bir halka (çift çerçeve) çiziyordu.
        // Şimdi aynı ağ yerinde, Birdie/Hale ile normali boyunca HALE_KALIN · boru yarıçapı şişirilir (shader/BirdieHale.shader).
        public const float HALE_KALIN = 1.2f;
        void IsinKur(Color c)
        {
            RaketSekil.Cerceve cr; float boruW = RaketSekil.CerceveBul(model, out cr) && cr.tel != null ? cr.r * cr.tel.transform.lossyScale.x : .0048f * SCALE;
            foreach (var r in model.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (Etiket(r.gameObject.name) != "cerceve" || r.name.EndsWith("_hale")) continue; var mf = r.GetComponent<MeshFilter>(); if (mf == null || mf.sharedMesh == null) continue;
                var hm = Kordaj.HaleMalzeme(new Color(c.r, c.g, c.b, .55f), HALE_KALIN * boruW / Mathf.Max(1e-5f, r.transform.lossyScale.x)); if (hm == null) break;
                Kit.MeshObj(r.name + "_hale", r.transform, mf.sharedMesh, hm);   // yerinde: konum ve ölçek ağın kendisi
            }
            // 2026-12-17: ışın izi eskiden iki kat genişti (.28 m, kafanın kısa ekseninin ~1,6 katı): kafa maskesinden taşıp kafanın
            // iki yanında şerit bırakıyordu (çift çizgi). Genişlik her izde YAY_GENIS_MAX (kafanın kısa ekseninin ~%80'i); renk ve
            // uzunluk ışının.
            yay.widthCurve = YayGenislik(YAY_GENIS_MAX); yay.time = .16f; yay.material = Kordaj.IzMalzeme(c);
            yayRenk = new[] { new GradientColorKey(c, 0), new GradientColorKey(Color.Lerp(c, Color.white, .5f), 1) };
        }
        GradientColorKey[] yayRenk;
        // Vuruş türüne göre raket izi (2026-12-19, gelişim belgesi #9; önce hep beyazdı). Renk dili parmak iziyle aynı (§8.1 "maç içi
        // parmak izi", 14 Ara B5): sert vuruş (smaç, sıçrayarak, kafa arkası, kill) limon; yumuşak (drop, file, blok, uzanma) derin gök
        // #7DBEFF ve %70 genişlik; orta (clear, drive, alçak, servis) beyaz %85. İki oyuncuda aynı: rakibin smaç hazırlığı da okunur.
        // yasin 19 Ara: "adımlama ve vuruş animasyonlarını çok net görmek istiyorum, ışık patlama vs ile görünmez kılmayalım": iz
        // uzamaz ve kalınlaşmaz (süre .12 sn, en geniş YAY_GENIS_MAX, kafadan kopuk), parlama/ışın yok; renk beyazdan daha az
        // örter (eklemeli karışımda limon ve gök beyazın ~%60–80 parlaklığı). Işın raketi (kozmetik) kendi rengini korur.
        public static readonly Color YAY_SERT = new Color(0xC9 / 255f, 0xEE / 255f, 0x4B / 255f), YAY_YUMUSAK = new Color(0x7D / 255f, 0xBE / 255f, 1f);
        public static int YaySinif(string klip)
        {
            switch (klip)
            {
                case "smash": case "jump": case "rth": case "bh_arka_smash": case "kill": case "bh_kill": return 2;
                case "drop": case "bh_drop": case "bh_arka_drop": case "net": case "bh_net": case "net_spin": case "net_spin_sag": case "bh_net_spin": case "bh_net_spin_sol": case "net_capraz": case "bh_net_capraz": case "block": case "block_govde": case "lunge": case "bh_lunge": return 0;
                default: return 1;
            }
        }
        int yaySinif = -1; public int TaniYaySinif { get { return yaySinif; } }
        void YaySinifKur(string klip)
        {
            int k = YaySinif(klip); if (k == yaySinif) return; yaySinif = k;
            var c = k == 2 ? YAY_SERT : k == 0 ? YAY_YUMUSAK : Color.white;
            yayRenk = new[] { new GradientColorKey(c, 0), new GradientColorKey(Color.Lerp(c, Color.white, .25f), 1) };
            yay.widthCurve = YayGenislik(YAY_GENIS_MAX * (k == 2 ? 1 : k == 0 ? .7f : .85f)); yayA = -1;
        }
        BantMeta bantMeta; Transform aksesuar, sirtKok, kolKok; Transform[] ayakKok; public Transform[] AyakKok { get { return ayakKok; } } public Transform KolKok { get { return kolKok; } } public Transform AksesuarKok { get { return aksesuar; } } public Transform SirtKok { get { return sirtKok; } } SirtHareket sirtHar; public bool SirtCanli { get { return sirtHar != null && sirtHar.Canli; } }
        readonly Gradient yayGrad = new Gradient(); readonly GradientAlphaKey[] yayS = new GradientAlphaKey[3]; float yayA = -1;
        static readonly GradientColorKey[] YAY_RENK = { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) };
        // Varsayılan şort: SORT_RENK (rocketbox_kit, düz lacivert .075/.095/.15) ÷ doku grisi .86 (gamma uzayında çarpım).
        public const string SORT_VARSAYILAN = "#161c2c";
        // Kumaşın parlaklık çarpanı (_GlossMapScale): esnek (likralı) parlak, hafif (delikli örgü) mat. Bilinmeyen = 1.
        public static float KumasParlak(string k) { return k == "esnek" ? 1.35f : k == "hafif" ? .8f : k == "nefes" ? .9f : 1f; }
        Texture2D aykDoku;
        bool DokuluMu(Renderer r) { foreach (var a in r.sharedMaterials) if (DokuMalzeme(a) != null) return true; return false; }
        // Havlu grip: sapı saran açık-koyu şerit (16×64, tekrar eden; bir kez üretilir, tüm figürler paylaşır).
        static Texture2D cizgi;
        static Texture2D CizgiDoku()
        {
            if (cizgi != null) return cizgi; cizgi = new Texture2D(16, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, name = "grip_cizgi" };
            var px = new Color32[16 * 64]; for (int y = 0; y < 64; y++) for (int x = 0; x < 16; x++) { byte v = (byte)(((y + x / 2) / 6) % 2 == 0 ? 255 : 170); px[y * 16 + x] = new Color32(v, v, v, 255); }
            cizgi.SetPixels32(px); cizgi.Apply(); return cizgi;
        }
        // Yükseltme parlaması (HTML turParlat): o kanalın parçaları limona yanıp söner; k 0..1.
        public void Parlat(int kn, float k)
        {
            foreach (var r in kanal[kn]) foreach (var m in r.materials)
            {
                if (k > 0) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", new Color(.85f, 1, .35f) * k * 1.2f); }
                else m.SetColor("_EmissionColor", Color.black);   // anahtar açık kalır (2026-11-07): kapatıp açmak her parlamada varyant değiştiriyordu; siyah emisyon görüntüde aynıdır
            }
        }

        // ---- Karakter varyantları (2026-10-26; Core/Kozmetik, varlık sözleşmesi karakter_varlik_sozlesmesi.md) ----
        // Tip: Oyuncak modelin beden tipi ayrı FBX (oyuncak_<varlik>.fbx, aynı iskelet ailesi ve klip adları). Gerçekçi ve sade
        // modelde tip yok (tek beden; Soyunma odası bunu yazar). Dosya yoksa (karakter hattı henüz üretmediyse) taban model, hata
        // yok: Init önce bu yolu, sonra taban modeli dener. Beden yalnız görünüş: vuruş menzili ve fizik Core'da, boydan bağımsız.
        public static string ModelYolu(string modelAd, string tip)
        {
            if (modelAd != "oyuncak") return modelAd;
            var o = Kozmetik.Oge(Kozmetik.TIP, tip); return o != null && o.varlik != null ? modelAd + "_" + o.varlik : modelAd;
        }
        // Doku adı: tip FBX'inin kendi gövde dokusu yoksa taban modelinki (oyuncak_govde). Varsayım: tipler aynı UV yerleşimini
        // paylaşır (aynı taban ağdan şekil anahtarıyla türer); sözleşme başka derse tipin kendi dokusu konur, kod değişmez.
        static string DokuAdi(string prefabAd, string modelAd)
        {
            if (prefabAd == modelAd || Resources.Load<Texture2D>("karakter/" + prefabAd + "_govde") != null) return prefabAd;
            return Resources.Load<Texture2D>("karakter/" + modelAd + "_govde") != null ? modelAd : prefabAd;
        }
        // Saç ve ayakkabı parçaları: sac_<varlik>__sac, ayk_<varlik>__ayakkabi. Tam olarak biri açık, diğerleri SetActive(false)
        // (çizim çağrısı sıfır, deri hesabı da yok). Seçilen parça bu FBX'te yoksa varsayılanın (listenin ilki) parçası, o da
        // yoksa ilk bulunan: figür hiçbir zaman saçsız/ayakkabısız kalmaz. Kazıtılmış (varlik null) bilerek hiçbirini açmaz.
        // 2026-10-27: Karakter v3'ten (51f396a) beri dört oyuncak FBX'inin her birinde 11 saç + 5 ayakkabı parçası var (eski not
        // "bugünkü oyuncak.fbx'te yok" geçersiz). Sade modelde parça yok: sözlükler boş, hiçbir şey değişmez. 2026-10-27'den beri
        // Gerçekçi'de beş ayakkabı parçası var (rocketbox_aksesuar.py; saç yok: saç dokuda, beden tek).
        bool sacBantGizle; TipMeta tipMeta; SacMeta[] sacMeta;
        readonly Dictionary<string, float> adimBoy = new Dictionary<string, float>();
        // Açılan parçalar (tanı ve vitrin kadrajı): istenen bulunamayıp varsayılana düşüldüyse istenenden farklıdır.
        public string AcikSac { get; private set; }
        // SacAg'nin saçı takılı ve görünür mü (ekran turu: ağ yüklenemezse figür kel kalır, rapora yazılsın).
        // Saç çerçevesi ile başın gerçek yeri ve eğimi arasındaki fark (birim baş): kafa bandı ağı yalnız baş kemiğine bağlı, bağlama matrisi
        // pozdan bağımsız yerini verir. Ağ okunmaz, yalnız kutusu kullanılır. Eğim: ağın eksenleri 90°'nin katlarına yuvarlanınca kalan dönüş.
        Vector3 sacKay; float sacEgim;
        static Vector3 EnYakinEksen(Vector3 v) { float x = Mathf.Abs(v.x), y = Mathf.Abs(v.y), z = Mathf.Abs(v.z); return x >= y && x >= z ? new Vector3(Mathf.Sign(v.x), 0, 0) : y >= z ? new Vector3(0, Mathf.Sign(v.y), 0) : new Vector3(0, 0, Mathf.Sign(v.z)); }
        void SacOturt(Transform sac, Transform kok, string beden)
        {
            foreach (var sk in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (Etiket(sk.gameObject.name) != "bant" || sk.sharedMesh == null) continue;
                var bp = sk.sharedMesh.bindposes; var bn = sk.bones;
                for (int i = 0; i < bn.Length && i < bp.Length; i++)
                {
                    if (bn[i] != kHead) continue;
                    var w = kHead.localToWorldMatrix * bp[i]; var ters = Quaternion.Inverse(kok.rotation);
                    Vector3 on = (ters * w.MultiplyVector(Vector3.forward)).normalized, ust = (ters * w.MultiplyVector(Vector3.up)).normalized, on0 = EnYakinEksen(on), ust0 = EnYakinEksen(ust);
                    var q = Mathf.Abs(Vector3.Dot(on0, ust0)) < .5f ? Quaternion.LookRotation(on, ust) * Quaternion.Inverse(Quaternion.LookRotation(on0, ust0)) : Quaternion.identity;
                    float egim = Quaternion.Angle(Quaternion.identity, q); var d = kok.InverseTransformPoint(w.MultiplyPoint3x4(sk.sharedMesh.bounds.center)) - q * SacAg.Merkez(beden);
                    if (d.magnitude > .4f || egim > 15f) { Debug.LogWarning("saç yeri: beklenmeyen fark " + d + " " + egim + "° " + PrefabAdi); return; }
                    sac.localPosition = sacKay = d; sac.localRotation = q; sacEgim = egim; return;
                }
            }
        }
        public bool HazirSac { get { if (model != null) foreach (var r in model.GetComponentsInChildren<MeshRenderer>()) if (r.enabled && r.name == "sac") return true; return false; } }
        public string AcikAyk { get; private set; }
        public string PrefabAdi { get; private set; }
        // Başta gerçekten görünen saçın kimliği (saçın üstüne oturan şapkanın yüksekliği için): modelde saç parçası yoksa null.
        string AcikSacId(Gorunum g)
        {
            var o = g.sacModel != null ? Kozmetik.Bul(Kozmetik.SAC, g.sacModel) : null; if (o != null && (o.aks != null || o.varlik == AcikSac)) return o.id;
            if (AcikSac != null) foreach (var x in Kozmetik.Liste(Kozmetik.SAC)) if (x.aks == null && x.varlik == AcikSac) return x.id;
            return null;
        }
        void Varyant(Gorunum g)
        {
            var sac = new Dictionary<string, GameObject>(); var ayk = new Dictionary<string, GameObject>();
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                int i = t.name.IndexOf("__"); if (i <= 4) continue; string bas = t.name.Substring(0, i), tag = Etiket(t.name);
                if (tag == "sac" && bas.StartsWith("sac_")) sac[bas.Substring(4)] = t.gameObject;
                else if (tag == "ayakkabi" && bas.StartsWith("ayk_")) ayk[bas.Substring(4)] = t.gameObject;
            }
            // Seçim yoksa (hakem, eski çağrı) ya da seçilen parça bu FBX'te yoksa tipin varsayılanı (sözleşme §6.2: _clips.json tip).
            string sm = g.sacModel; if (SacAg.Sec(sm, g.sapka).parcaGizle) sm = "kel";   // şapkanın altında saç parçası yerine SacAg'nin şapka altı kesimi
            var so = sm != null ? Kozmetik.Bul(Kozmetik.SAC, sm) : null; var sv = Kozmetik.Oge(Kozmetik.SAC, null);
            string sacVars = tipMeta != null && !string.IsNullOrEmpty(tipMeta.sac) ? tipMeta.sac : sv != null ? sv.varlik : null;
            string acik = VaryantAc(sac, so != null ? so.varlik : sacVars, so != null && so.varlik == null, sacVars); AcikSac = acik;
            bool bant = so == null || so.bant; if (acik != null && sacMeta != null) foreach (var m in sacMeta) if (m != null && m.id == acik) bant = m.bant;   // FBX'in ölçtüğü kazanır
            sacBantGizle = !bant && (acik != null || (so != null && so.aks != null));   // bant yalnız o saç gerçekten takılıysa gizlenir (hazır ağlı saçta taban kel olabilir: Court Pop)
            GearModel am = null; if (g.aykModel != null) Gear.GEAR["ayakkabi"].TryGetValue(g.aykModel, out am);
            GearModel av; Gear.GEAR["ayakkabi"].TryGetValue(Gear.Varsayilan("ayakkabi"), out av);
            string aykVars = tipMeta != null && !string.IsNullOrEmpty(tipMeta.ayakkabi) ? tipMeta.ayakkabi : av != null ? av.varlik ?? av.id : null;
            AcikAyk = VaryantAc(ayk, am != null ? am.varlik ?? am.id : aykVars, false, aykVars);
        }
        // Tanı satırı (2026-10-27, yasin build 41: "3B model kaybolmuş, seçmeme rağmen görmedim"): hangi FBX yüklendi, hangi
        // saç/ayakkabı parçası açık, kaç renderer gerçekten çiziliyor (açık + etkin, iz hariç), baş yüksekliği ve omuz genişliği
        // (kemikten: AABB figür döndükçe değişir, kemik aralığı değişmez), açık saç ve ayakkabı parçasının sınırı. Ekran turu
        // her tip/saç/ayakkabı için vitrinde ve maçta yazar; bir seçimin görünüşe gerçekten yansıyıp yansımadığı sayıyla okunur.
        public string VaryantOzet() { float b, o; Vector3 sb; int n; return VaryantOzet(out b, out o, out sb, out n); }
        public string VaryantOzet(out float basY, out float omuzG, out Vector3 sacBoyut, out int aktif)
        {
            basY = omuzG = -1; sacBoyut = Vector3.zero; aktif = 0;
            if (model == null) return "MODEL YOK";
            int n = 0; Bounds sacB = new Bounds(), aykB = new Bounds(); bool sv = false, av = false; Transform bas = null, ol = null, or_ = null;
            foreach (var r in model.GetComponentsInChildren<Renderer>())
            {
                if (r is TrailRenderer || !r.enabled) continue; n++; string tag = Etiket(r.gameObject.name);
                if (tag == "sac" || r.name == "sac") { if (!sv) { sacB = r.bounds; sv = true; } else sacB.Encapsulate(r.bounds); }
                if (tag == "ayakkabi" || tag == "taban") { if (!av) { aykB = r.bounds; av = true; } else aykB.Encapsulate(r.bounds); }
            }
            foreach (var t in model.GetComponentsInChildren<Transform>())
            {
                string k = t.name.ToLowerInvariant(); if (k.Contains("__")) continue;
                if (bas == null && (k == "head" || k.EndsWith(" head"))) bas = t;
                if (ol == null && (k == "upperarm_l" || k == "upperarm.l" || k.EndsWith(" l upperarm"))) ol = t;
                if (or_ == null && (k == "upperarm_r" || k == "upperarm.r" || k.EndsWith(" r upperarm"))) or_ = t;
            }
            aktif = n; if (bas != null) basY = bas.position.y - transform.position.y; if (ol != null && or_ != null) omuzG = Vector3.Distance(ol.position, or_.position); if (sv) sacBoyut = sacB.size;
            var ci = System.Globalization.CultureInfo.InvariantCulture; System.Func<Vector3, string> V = v => v.x.ToString("0.00", ci) + "×" + v.y.ToString("0.00", ci) + "×" + v.z.ToString("0.00", ci);
            return "prefab " + PrefabAdi + " · tip " + (tipMeta != null ? tipMeta.id : "-") + " · saç " + (AcikSac ?? "yok") + " · ayk " + (AcikAyk ?? "yok") + " · aktif renderer " + n
                + " · baş " + (bas != null ? (bas.position.y - transform.position.y).ToString("0.000", ci) : "-") + " · omuz " + (ol != null && or_ != null ? Vector3.Distance(ol.position, or_.position).ToString("0.000", ci) : "-")
                + " · saç yeri " + sacKay.ToString("0.000", ci) + " eğim " + sacEgim.ToString("0.0", ci) + "°" + " · saç sınır " + (sv ? V(sacB.size) : "-") + " · ayk sınır " + (av ? V(aykB.size) : "-");
        }
        // Vitrinin Yüz planı: açık saç parçası (afro, topuz kadrajdan taşmasın diye kadraj saçın sınırına göre kurulur).
        public Renderer SacRenderer()
        {
            if (model == null) return null;
            foreach (var r in model.GetComponentsInChildren<Renderer>()) if (r.enabled && !(r is TrailRenderer) && Etiket(r.gameObject.name) == "sac") return r;
            return null;
        }
        static string VaryantAc(Dictionary<string, GameObject> d, string istenen, bool hicbiri, string varsayilan)
        {
            if (d.Count == 0) return null;
            string ac = hicbiri ? null : istenen != null && d.ContainsKey(istenen) ? istenen : varsayilan != null && d.ContainsKey(varsayilan) ? varsayilan : null;
            if (ac == null && !hicbiri) foreach (var k in d.Keys) { ac = k; break; }
            foreach (var kv in d) kv.Value.SetActive(kv.Key == ac);
            return ac;
        }
        // Ayakkabı (sözleşme §3): iki malzeme yuvası. "ayk_ust" (saya) seçili ayakkabı rengiyle boyanır (null = FBX'in açık
        // rengi), "oy_body" (taban, bağcık, topuk) gövde atlasına bağlanır (DokuMalzeme), boyanmaz: kontrast kaybolmasın.
        // Eski (__taban) etiketli modellerde boyama aynen M["taban"] ile sürer.
        // 2026-10-27 Gerçekçi (rocketbox_aksesuar.py): beş ayakkabı modeli aynı yuva adlarıyla; saya dokulu: gövde dokusu (beyaz
        // saya, gri parçalar) × renk + normal (seçim yoksa beyaz = dokunun kendisi), taban "m301_body" (klasik: kauçuk, doku) ya
        // da "ayk_alt_*" (FBX'in düz rengi: beyaz ince/kalın taban, kömür karbon) boyanmaz.
        void AyakkabiBoya(Renderer r, Color? c)
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            var arr = r.sharedMaterials; bool degisti = false;
            for (int k = 0; k < arr.Length; k++)
            {
                if (arr[k] == null) continue;
                if (arr[k].name.StartsWith("ayk_ust_sp") && boyaTx != null)   // Sprint ayakkabısının üstü: seçim × boya dokusu, yoksa atlas rengi
                {
                    var sm = c.HasValue ? BoyaMalzeme(c.Value, .3f) : DokuMalzemeEk("_govde"); if (sm != null) { arr[k] = sm; degisti = true; }
                }
                else if (arr[k].name.StartsWith("ayk_ust") && aykDoku != null)
                {
                    var um = Kit.LitTex(c ?? Color.white, aykDoku, .3f); Kit.Bump(um, Resources.Load<Texture2D>("karakter/" + modelAdi + "_govde_n"));
                    Kit.Gloss(um, Resources.Load<Texture2D>("karakter/" + modelAdi + "_govde_mg")); arr[k] = um; degisti = true;
                }
                else if (arr[k].name.StartsWith("ayk_ust")) { if (c.HasValue) { arr[k] = Kit.Lit(c.Value, .3f); degisti = true; } }
                else { var dm = DokuMalzeme(arr[k]); if (dm != null) { arr[k] = dm; degisti = true; } }
            }
            if (degisti) r.sharedMaterials = arr;
        }
        // Saç (sözleşme §3): tel/AO dokusu (oyuncak_sac, gri tonlu) × saç rengi; seçim yoksa tipin varsayılan rengi (_clips.json
        // tip.sacRenk), o da yoksa FBX malzemesi. Doku yoksa düz renk (AO kaybolur, görünüş yine düzgün).
        static readonly Dictionary<string, Material> sacM = new Dictionary<string, Material>();
        static void Parlat(Material m) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", m.color * .5f); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
        // Sprint saçı kendi dokusuyla (2026-12-22, yasin TF 289: "saç kaplamasında sorun var, kalite çok düşük"): eski yol saçı gövde
        // atlasının bir hücresinden okuyordu, tutam başına ~20×30 px düşüyordu. Şimdi ağ (tool/karakter/sprint/sac_kur.py) tutam boyunca UV
        // taşır, tel dokusu tool/karakter/sprint/sac_doku.py'den gelir: seçili renk × gri doku; "Modelin rengi" = lacivert + camgöbeği tutamlı doku.
        // Tel normali parlamayı tellere böler (bloom ya da ek ışık yok). Dört beden tipinde aynı malzeme: modelin _boya dokusuna bağlı değil.
        static readonly Dictionary<string, Material> sprintSacM = new Dictionary<string, Material>(); const float SPRINT_SAC_PARLAK = .4f; const string KADIN_SAC = "#7a4a2c", SPRINT_LACIVERT = "#2f4270";   // kadın halinde "Modelin rengi": dosyadaki kestane (Ponytail_Chestnut), saçın tamamında
        static Material SprintSacMalzeme(Color? c, bool parla)
        {
            string k = (c.HasValue ? ColorUtility.ToHtmlStringRGBA(c.Value) : "model") + (parla && c.HasValue ? "p" : ""); Material m;
            if (sprintSacM.TryGetValue(k, out m) && m != null) return m;
            var tx = Resources.Load<Texture2D>("karakter/oyuncak_sprint_sac" + (c.HasValue ? "" : "_renk")); if (tx == null) return null;
            m = Kit.LitTex(c ?? Color.white, tx, SPRINT_SAC_PARLAK); m.name = "sprint_sac"; Kit.Bump(m, Resources.Load<Texture2D>("karakter/oyuncak_sprint_sac_n"));
            if (parla && c.HasValue) Parlat(m);
            Kit.Paylas(m); sprintSacM[k] = m; return m;
        }
        void SacBoya(Renderer r, Color? c, bool parla = false)
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            if (r.sharedMaterial != null && (r.sharedMaterial.name.StartsWith("sp_sac") || r.sharedMaterial.name.StartsWith("sprint_sac")))
            {
                var tm = SprintSacMalzeme(c ?? (PrefabAdi == "oyuncak_kadin" ? Kit.Hex(KADIN_SAC) : (Color?)null), parla && c.HasValue); if (tm != null) { var ta = r.sharedMaterials; for (int k = 0; k < ta.Length; k++) ta[k] = tm; r.sharedMaterials = ta; }
                return;
            }
            if (boyaTx != null && r.sharedMaterial != null && r.sharedMaterial.name.StartsWith("sp_boya"))
            {   // Sprint saçı: seçili renk × boya dokusu (açık tutamlar açık kalır); "Modelin rengi" = atlasın kendi laciverti
                var sm = c.HasValue ? BoyaMalzeme(c.Value, .2f) : DokuMalzemeEk("_govde");
                if (sm != null) { if (parla && c.HasValue) { sm = new Material(sm); Parlat(sm); } var sa = r.sharedMaterials; for (int k = 0; k < sa.Length; k++) sa[k] = sm; r.sharedMaterials = sa; }
                return;
            }
            Color? renk = c ?? (tipMeta != null && !string.IsNullOrEmpty(tipMeta.sacRenk) ? Kit.Hex(tipMeta.sacRenk) : (Color?)null);
            var tx = Resources.Load<Texture2D>("karakter/oyuncak_sac"); if (!renk.HasValue && tx == null) return;
            if (tx != null) tx.wrapMode = TextureWrapMode.Repeat;   // tel dokusu UV'de 1'i aşar; .meta içe aktarma ayarına bağlı kalmasın
            Color rk = renk ?? (r.sharedMaterial != null ? r.sharedMaterial.color : Color.gray);
            // 2026-10-31 (Unity incelemesi Y1): 16 saç parçasının her biri ayrı Material açıyordu (figür başına 16, her
            // saç/renk değişikliğinde yeniden). Renk + doku başına tek malzeme paylaşılır; saç malzemesine sonradan
            // yazan kod yok (parlatma yalnız raket, kanal boyası forma/raket), bu yüzden paylaşmak görünüşü değiştirmez.
            string sk = ColorUtility.ToHtmlStringRGBA(rk) + (tx != null ? "t" : "d") + (parla ? "p" : ""); Material m;
            if (!sacM.TryGetValue(sk, out m) || m == null) { sacM[sk] = m = tx != null ? Kit.LitTex(rk, tx, .2f) : Kit.Lit(rk, .2f); Kit.Paylas(m); if (parla) Parlat(m); }
            var arr = r.sharedMaterials; for (int k = 0; k < arr.Length; k++) arr[k] = m; if (arr.Length == 0) arr = new[] { m }; r.sharedMaterials = arr;
        }
        // Vitrin tutuş görünümü (Soyunma odası › Raket: Forehand · Backhand · File · Servis): klibin temas pozunda durur; yalnız
        // poz değişince örneklenir (karede ayırma ve örnekleme yok).
        string pozK; float pozP = -1;
        public void ShowPoz(Vector3 pos, float yawDeg, string clip, float ph) { AynaGir(ref pos, ref yawDeg); AynaAc(); ShowPozIc(pos, yawDeg, clip, ph); AynaKapat(); }
        void ShowPozIc(Vector3 pos, float yawDeg, string clip, float ph)
        {
            transform.position = pos; yaw.localRotation = Quaternion.Euler(0, yawDeg, 0) * calib;
            if (shadow != null) shadow.position = new Vector3(pos.x, .003f, pos.z);
            if (anim == null) return; if (D(clip) == null) clip = "idle";
            if (cur == clip && pozK == clip && Mathf.Abs(pozP - ph) < 1e-4f) return;
            cur = clip; pozK = clip; pozP = ph; Sample(clip, ph, null, 0, 1); UstKol(clip, ph, 1); VurusYolu(clip, ph, 1); BoyunSinir(); GirmeKoru(); BilekAnatomi(); SacEz(0);
        }

        // Yedek figür (FBX yok): raket kafası eskiden düz beyaz bir diskti; kordaj gibi soluk saydam (2026-12-14, tool/kordaj_kapi.py).
        void Fallback(Color forma)
        {
            model = new GameObject("yedek").transform; model.SetParent(yaw, false);
            Kit.Prim(PrimitiveType.Capsule, "govde", model, new Vector3(0, .8f, 0), new Vector3(.45f, .55f, .35f), Kit.Lit(forma));
            Kit.Prim(PrimitiveType.Sphere, "bas", model, new Vector3(0, 1.55f, 0), Vector3.one * .38f, Kit.Lit(Kit.Hex("#eeb890")));
            if (hakem) return;
            fbRacket = new GameObject("raket").transform; fbRacket.SetParent(model, false); fbRacket.localPosition = new Vector3(.3f, 1.2f, 0);
            Kit.Prim(PrimitiveType.Cylinder, "sap", fbRacket, new Vector3(0, .3f, 0), new Vector3(.03f, .3f, .03f), Kit.Lit(Kit.Hex("#2b2f3a")));
            Kit.Prim(PrimitiveType.Cylinder, "kafa", fbRacket, new Vector3(0, .75f, 0), new Vector3(.4f, .005f, .5f), Kit.Clear(new Color(.80f, .84f, .88f, .12f))).transform.localRotation = Quaternion.Euler(90, 0, 0);
        }

        static float ClipTime(string clip, float ph)
        {
            bool loop; int n;
            if (LOOPS.TryGetValue(clip, out loop) && loop) return Mathf.Repeat(ph, 1);
            if (!Match.CLIP_N.TryGetValue(clip, out n) || n < 2) return Mathf.Clamp01(ph);
            return Mathf.Clamp01((ph * n - .5f) / (n - 1));
        }

        // Alt beden katmanı (2026-10-26, yasin "model karakterlerin tüm hareketleri badmintona uygun olmalı"): hazırlık ve vuruş
        // klipleri bütün bedeni sürüyordu; oyuncu topa koşarken de bacaklar vuruş duruşunda donup zeminde kayıyordu (bot
        // ölçümü, tool/unity_test: hazırlık/vuruş karelerinin ~%45'inde gövde 0,3 m/s'den hızlı, ortalama 0,9–1,4 m/s). Spor
        // oyunlarının olağan çözümü: üst beden vuruştan, leğen ve bacaklar ayak işi klibinden. Ayak işi klibinin kopyası
        // (<ad>_alt) yalnız leğeni (özyinelemesiz) ve uyluk zincirlerini sürer, katman 1'dedir; Legacy Animation katman 1'in
        // ağırlığını yalnız onun sürdüğü kemiklerden düşer, omurga/kollar/raket vuruş klibinde kalır. Ağırlık gövde hızıyla
        // açılır (Match.ALT_HIZ üstel yumuşatma: pop yok; eşik ve istisnalar Match.AltHedef'te). Bacakları vuruşun kendisi olan kliplerde
        // (hamle, sıçrama, servis, split, yorgun) kapalı, istisnalar orada. Kemikler bulunamazsa kurulmaz: eski davranış birebir. HTML'de karşılığı yok (sprite tek
        // parça); bu yalnız görünüm, oyun kuralı değil.
        static readonly string[] AYAK_KLIP = { "chasse_r", "chasse_l", "fwd", "back_r", "back_l", "run", "kros_r", "kros_l", "geri_r", "geri_l" };   // run/kros_*: 2026-10-26 hız bantları
        bool altVar; float altW, altPh, altG = 1; string altKlip, altOnce; const float ALT_GECIS = .1f;
        void AltKatmanKur()
        {
            if (anim == null || kHip == null || kThigh.Count < 2) return;
            var kok = new List<Transform>();   // iç içe uyluk kemikleri (twist) bir kez: üstteki özyinelemeli eklenince altı da gelir
            foreach (var t in kThigh) { bool alt = false; for (var p = t.parent; p != null; p = p.parent) if (kThigh.Contains(p)) { alt = true; break; } if (!alt) kok.Add(t); }
            foreach (var c in AYAK_KLIP)
            {
                var st = anim[c]; if (st == null || st.clip == null) continue;
                anim.AddClip(st.clip, c + "_alt"); var a = anim[c + "_alt"]; if (a == null) continue;
                a.AddMixingTransform(kHip, false); foreach (var t in kok) a.AddMixingTransform(t, true);
                a.layer = 1; altVar = true;
            }
            durum.Clear(); durumlar = null;   // yeni _alt durumları eklendi
        }

        // Durum önbelleği (2026-10-27 performans turu 2): anim["ad"] her çağrıda yerelden yeni bir AnimationState sarmalayıcısı
        // döndürür, foreach (AnimationState in anim) bir sayaç nesnesi, alt + "_alt" yeni bir dizgi: figür başına karede ~12
        // ayırma, dört figür (iki oyuncu + iki hakem) ve afiş/vitrinle karede ~60. Durumlar ad başına bir kez sorulur (yoksa null
        // da saklanır: klip listesi yalnız AltKatmanKur'da değişir, orada önbellek sıfırlanır), tüm durumlar dizide tutulur.
        readonly Dictionary<string, AnimationState> durum = new Dictionary<string, AnimationState>(); AnimationState[] durumlar;
        static readonly Dictionary<string, string> ALT_AD = new Dictionary<string, string>();
        static string AltAd(string klip) { string a; if (!ALT_AD.TryGetValue(klip, out a)) ALT_AD[klip] = a = klip + "_alt"; return a; }
        AnimationState D(string ad)
        {
            if (anim == null || ad == null) return null; AnimationState st;
            if (!durum.TryGetValue(ad, out st)) { st = anim[ad]; durum[ad] = st; }
            return st;
        }
        AnimationState[] Durumlar()
        {
            if (durumlar != null) return durumlar;
            var l = new List<AnimationState>(); foreach (AnimationState st in anim) l.Add(st); durumlar = l.ToArray(); return durumlar;
        }
        int ornekNo;   // her Sample'da artar: ShowSit "pozum hâlâ benim" diye bakar
        // c (prev2): harmanlama sürerken gelen değişimde sönen üçüncü poz; eski karışımın (1 − w) payının cPay kadarı (Show notu).
        void Sample(string a, float pa, string b, float pb, float w, string alt = null, float aPh = 0, float aW = 0, string c = null, float pc = 0, float cPay = 0, string altB = null, float altPay = 1)
        {
            if (anim == null) return;
            ornekNo++; var tum = Durumlar(); for (int i = 0; i < tum.Length; i++) tum[i].enabled = false;
            var A = D(a); if (A == null) return;
            A.enabled = true; A.weight = w; A.normalizedTime = ClipTime(a, pa);
            if (b != null && w < 1)
            {
                var B = D(b);
                if (B != null)
                {
                    float wb = 1 - w; var C2 = c != null && cPay > .001f && c != a && c != b ? D(c) : null;
                    if (C2 != null) { C2.enabled = true; C2.weight = wb * cPay; C2.normalizedTime = ClipTime(c, pc); wb *= 1 - cPay; }
                    B.enabled = true; B.weight = wb; B.normalizedTime = ClipTime(b, pb);
                }
            }
            if (alt != null && aW > .01f)
            {
                var C = D(AltAd(alt)); var CB = altB != null && altB != alt && altPay < 1 ? D(AltAd(altB)) : null;
                if (C != null) { C.enabled = true; C.weight = CB != null ? aW * altPay : aW; C.normalizedTime = ClipTime(alt, aPh); }
                if (CB != null) { CB.enabled = true; CB.weight = aW * (1 - altPay); CB.normalizedTime = ClipTime(altB, aPh); }
            }
            anim.Sample();
            for (int i = 0; i < tum.Length; i++) tum[i].enabled = false;
            if (!ServisKlibi(a) && (w >= 1 || !ServisKlibi(b) && (cPay <= .001f || !ServisKlibi(c)))) ServisTopuGizle();   // b geçiş bitince de dolu kalır (w = 1): yalnız ağırlığı olan klip sayılır
            VekilDuzelt(false);
        }
        // Servis topu (FBX vekili) yalnız servis kliplerinde görünür. Görünürlüğü klipte ölçek anahtarıdır; Unity boyunca değişmeyen ölçek
        // eğrisini atıyor, boşta klibi topu küçültemiyordu. Servis atılmadan duruştan çıkınca (rakip ayrıldı, maç servis beklerken bitti)
        // top yanağın yanında havada kalıyordu (r521/r534 sevinç kareleri). Servis klibi başlayınca ölçeği yine klip yazar.
        static bool ServisKlibi(string k) { return k != null && k.StartsWith("serve", System.StringComparison.Ordinal); }
        List<Transform> ServisTopu() { if (!tuyTopuBulundu && model != null) { tuyTopuBulundu = true; foreach (var c in model.GetComponentsInChildren<Transform>(true)) if (c.name.StartsWith("Cone__", System.StringComparison.Ordinal) || c.name.StartsWith("Sphere__mantar", System.StringComparison.Ordinal)) tuyTopu.Add(c); } return tuyTopu; }
        void ServisTopuGizle() { var l = ServisTopu(); for (int i = 0; i < l.Count; i++) if (l[i].localScale.x > .001f) l[i].localScale = Vector3.one * .0001f; }

        // Hakem: oturur (BWF: baş hakem file hizasında yüksek sandalyede, servis hakemi karşıda normal sandalyede; yasin build
        // 38 "hakemler yok": eskiden ayaklığın üstünde ayakta, sırtı korta dönüktü).
        // 2026-10-26 (yasin: "hakemler fizik kurallarına uygun şekilde sandalyelerinde oturmalı"): eski sürüm boşta pozuna
        // sabit ±88° ekliyordu; boşta pozu badminton hazır duruşu (dizler kırık, gövde öne eğik) olduğundan dizler havada,
        // ayaklar ayaklığın üstünde boşlukta kalıyordu. Şimdi oturuş eklem hedeflerinden kurulur, her iskelette aynı:
        //  1) gövde dikleştirilir (kalça→baş ekseni düşey, 6° geriye: sırtlığa yaslanır),
        //  2) kalça eklemleri oturak yüzünün uyluk kalınlığı kadar üstüne, sırtlığın önüne (oturak merkezinin 0,1 m gerisi),
        //  3) iki kemik IK ile ayak bileği destek yüzüne (ayaklık ya da zemin + bilek yüksekliği), diz öne-yukarı,
        //  4) eller uylukların üstüne (dizden 1/3 geride), dirsek dışa-geriye.
        // ayakY: ayakların bastığı yüzeyin dünya yüksekliği; ayakIleri: ayakların oturak merkezinden ilerideki mesafesi.
        Transform[] kBacak, kKol;   // [sol uyluk, sol baldır, sol ayak, sağ uyluk, sağ baldır, sağ ayak]; kol: üst, ön, el
        public Transform Ayak(bool sol) { return kBacak == null ? null : kBacak[sol ? 2 : 5]; }   // 2026-12-22: tekrar kurgusu ayakkabının yerini kayıttan bu kemiklerle okur
        readonly Vector3[] ayakBurun = { Vector3.forward, Vector3.forward }; public Vector3 AyakBurun(bool sol) { return solak ? Ters(ayakBurun[sol ? 1 : 0]) : ayakBurun[sol ? 0 : 1]; }   // hazır pozda gövde önü, ayak kemiğinin yerelinde
        static Transform Cocuk(Transform t, System.Func<string, bool> ok)
        {
            foreach (Transform c in t) { var n = c.name.ToLowerInvariant(); if (!n.Contains("__") && ok(n)) return c; }
            foreach (Transform c in t) { var r = Cocuk(c, ok); if (r != null) return r; }
            return null;
        }
        void ZincirKur()
        {
            kBacak = new Transform[6]; kKol = new Transform[6];
            foreach (var t in kThigh) { var n = t.name.ToLowerInvariant(); int i = Sol(n) ? 0 : Sag(n) ? 3 : -1; if (i < 0 || kBacak[i] != null) continue;
                kBacak[i] = t; kBacak[i + 1] = Cocuk(t, m => m.Contains("calf") || m.Contains("lowerleg"));
                if (kBacak[i + 1] != null) kBacak[i + 2] = Cocuk(kBacak[i + 1], m => m.Contains("foot") && !m.Contains("ik") && !m.Contains("roll")); }
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                var n = t.name.ToLowerInvariant(); if (n.Contains("__") || !n.Contains("upperarm")) continue; int i = Sol(n) ? 0 : Sag(n) ? 3 : -1; if (i < 0 || kKol[i] != null) continue;
                kKol[i] = t; kKol[i + 1] = Cocuk(t, m => m.Contains("forearm") || m.Contains("lowerarm"));
                if (kKol[i + 1] != null) kKol[i + 2] = Cocuk(kKol[i + 1], m => (m.Contains("hand") || m.Contains("wrist")) && !m.Contains("ik") && !m.Contains("slot"));
            }
            // Uzanma eğimi için sağ omzun atalarından omurga kemikleri, alttan üste (spine_01.. / Bip01 Spine..).
            kOmurga.Clear();
            for (var t = kKol[3] != null ? kKol[3].parent : null; t != null && t != model; t = t.parent)
                if (t.name.ToLowerInvariant().Contains("spine")) kOmurga.Insert(0, t);
        }
        readonly List<Transform> kOmurga = new List<Transform>();
        // ---- Bilek anatomisi (2026-12-21, yasin: "fiziklere eklemlere özellikle dikkat et el bileği de aynı şekilde insan
        // anatomisi dışına çıkılmamalı") ----
        // Klipler Blender'da onarıldı (tool/karakter/sprint/bilek_onar.py: dirsek dönüşü + el bilekten sınıra, raket biraz yatar); oyunda
        // uzanma ve üstten vuruş katmanları eli dünyada sabit tutup kolu oynatınca bilek yine sınırı aşabilir. Poz bittikten
        // sonra (GirmeKoru'dan sonra, sevinç raket korumasından önce) her el, ön kol yönü elin çerçevesinde anatomik koninin
        // içinde kalacak en küçük açıyla bilekten döner. Çerçeve parmaklardan: dh = bilek → orta parmak kökü, k = serçe → işaret
        // kökü (başparmak yanı), n = avuç yönü (parmak bükümünden). Sınırlar (AAOS): bükme 80°, geri bükme 70°, başparmak
        // yanına 20°, serçe yanına 30°. Parmak kemikleri olmayan modelde (Rocketbox/Sade) çalışmaz.
        public const float BILEK_BUK = 80f, BILEK_GERI = 70f, BILEK_RAD = 20f, BILEK_ULN = 30f;
        Transform[] kParmak; bool parmakKuruldu;
        public float TaniBilekAsim;   // son karede düzeltilen en büyük bilek aşımı (°), ekran turu için
        void ParmakKur()
        {
            parmakKuruldu = true; if (kKol == null) ZincirKur(); kParmak = new Transform[8];
            for (int s = 0; s < 2; s++)
            {
                var h = kKol[s * 3 + 2]; if (h == null) continue;
                kParmak[s * 4] = Cocuk(h, m => m.StartsWith("index_01"));
                kParmak[s * 4 + 1] = Cocuk(h, m => m.StartsWith("pinky_01"));
                kParmak[s * 4 + 2] = Cocuk(h, m => m.StartsWith("middle_01"));
                kParmak[s * 4 + 3] = kParmak[s * 4 + 2] != null ? Cocuk(kParmak[s * 4 + 2], m => m.StartsWith("middle_03")) : null;
            }
        }
        // Elin insan sınırını ne kadar aştığı (°), pozu değiştirmeden (kural BilekAnatomi'deki).
        float BilekAsim(int s)
        {
            if (!parmakKuruldu) ParmakKur(); if (kKol == null || kParmak == null) return 0;
            Transform fa = kKol[s * 3 + 1], h = kKol[s * 3 + 2], ix = kParmak[s * 4], pk = kParmak[s * 4 + 1], md = kParmak[s * 4 + 2], m3 = kParmak[s * 4 + 3]; if (fa == null || h == null || ix == null || pk == null || md == null || m3 == null) return 0;
            Vector3 W = h.position, dh = md.position - W; if (dh.sqrMagnitude < 1e-10f) return 0; dh.Normalize(); Vector3 k = Vector3.ProjectOnPlane(ix.position - pk.position, dh); if (k.sqrMagnitude < 1e-10f) return 0; k.Normalize();
            Vector3 n = Vector3.Cross(dh, k), c = Vector3.ProjectOnPlane(m3.position - md.position, dh); if (Vector3.Dot(c, n) < 0) n = -n; Vector3 df = W - fa.position; if (df.sqrMagnitude < 1e-10f) return 0; df.Normalize();
            float z = Vector3.Dot(df, dh), fl = Mathf.Atan2(-Vector3.Dot(df, n), z) * Mathf.Rad2Deg, rd = Mathf.Atan2(-Vector3.Dot(df, k), z) * Mathf.Rad2Deg;
            return Mathf.Abs(fl - Mathf.Clamp(fl, -BILEK_GERI, BILEK_BUK)) + Mathf.Abs(rd - Mathf.Clamp(rd, -BILEK_ULN, BILEK_RAD));
        }
        void BilekAnatomi()
        {
            if (!parmakKuruldu) ParmakKur(); if (kKol == null || kParmak == null) return; TaniBilekAsim = 0;
            for (int s = 0; s < 2; s++)
            {
                Transform fa = kKol[s * 3 + 1], h = kKol[s * 3 + 2], ix = kParmak[s * 4], pk = kParmak[s * 4 + 1], md = kParmak[s * 4 + 2], m3 = kParmak[s * 4 + 3];
                if (fa == null || h == null || ix == null || pk == null || md == null || m3 == null) continue;
                Vector3 W = h.position, dh = md.position - W; if (dh.sqrMagnitude < 1e-10f) continue; dh.Normalize();
                Vector3 k = Vector3.ProjectOnPlane(ix.position - pk.position, dh); if (k.sqrMagnitude < 1e-10f) continue; k.Normalize();
                Vector3 n = Vector3.Cross(dh, k), c = Vector3.ProjectOnPlane(m3.position - md.position, dh); if (Vector3.Dot(c, n) < 0) n = -n;
                Vector3 df = W - fa.position; if (df.sqrMagnitude < 1e-10f) continue; df.Normalize();
                float x = Vector3.Dot(df, k), y = Vector3.Dot(df, n), z = Vector3.Dot(df, dh);
                float fl = Mathf.Atan2(-y, z) * Mathf.Rad2Deg, rd = Mathf.Atan2(-x, z) * Mathf.Rad2Deg;   // + avuca bükme, + başparmak yanı
                float flc = Mathf.Clamp(fl, -BILEK_GERI, BILEK_BUK), rdc = Mathf.Clamp(rd, -BILEK_ULN, BILEK_RAD);
                float asim = Mathf.Abs(fl - flc) + Mathf.Abs(rd - rdc); if (asim < .5f) continue;
                TaniBilekAsim = Mathf.Max(TaniBilekAsim, asim);
                Vector3 vh = new Vector3(-Mathf.Tan(rdc * Mathf.Deg2Rad), -Mathf.Tan(flc * Mathf.Deg2Rad), 1).normalized;
                Vector3 dc = (k * vh.x + n * vh.y + dh * vh.z).normalized;   // sınırdaki ön kol yönü, elin çerçevesinde
                h.rotation = Quaternion.FromToRotation(dc, df) * h.rotation;   // el bilekten döner: ön kol koninin kenarına oturur
            }
        }
        // ---- Baş içine girme koruması (2026-11-21, yasin: "animasyonlarda karakterin skinlerinin içinden geçmesi") ----
        // Maskotlar Tüycük'ün kliplerini taşır ama başları çok daha büyük: bpy ölçümünde backhand drop/over'da raket eli başın
        // arkasına 20–25 cm, backhand geri adımda 14 cm giriyordu; oyuncak tiplerinde servis, clear ve round-the-head'de 8–10 cm.
        // Klipleri model başına yeniden pişirmek boyutu geri büyütürdü (maskotların klip paylaşımı); bunun yerine poz bittikten
        // sonra kol başın dışına itilir. Baş küresi tool/karakter/carpisma_olc.py'den (Resources/karakter/carpisma.json, boyun
        // boyu L biriminde, eklem çerçevesinde). İlk çağrıda kemik çerçevesinden kurulur ve baş kemiğine yerel olarak saklanır,
        // sonra baş dönse de küre onunla gider. Her karede iki kol × üç nokta (ön kol ortası, bilek, el ucu) en çok 4 tur:
        // en derin nokta el ise ön kol dirsekten, ön kol ise üst kol omuzdan döner (tur başına en çok 35°, sıçrama yok).
        // Ayırma yok, idempotent: aynı poza ikinci kez uygulanırsa nokta zaten dışarıda olduğundan bir şey yapmaz.
        static Dictionary<string, Vector4> carpisma;
        bool basKuruldu; Vector3 basYerel; float basR, kolKalin;
        public float GirmeTani { get; private set; }   // son çağrıda düzeltmeden önceki en derin giriş (m, sahne ölçeğinde); ekran turu raporu
        static Vector4? CarpismaBul(string ad)
        {
            if (carpisma == null)
            {
                carpisma = new Dictionary<string, Vector4>();
                var ta = Resources.Load<TextAsset>("karakter/carpisma"); var t = ta != null ? ta.text : "";
                // {"ad": {"bas": [x, y, z, r]}, ...}: JsonUtility sözlük okumaz; biçim sabit, elle ayrıştırılır.
                int i = 0;
                while ((i = t.IndexOf("\"bas\"", i)) >= 0)
                {
                    int q1 = t.LastIndexOf('"', t.LastIndexOf('{', i) - 1), q0 = q1 > 0 ? t.LastIndexOf('"', q1 - 1) : -1;
                    int a = t.IndexOf('[', i), b = t.IndexOf(']', a); i = b;
                    if (q0 < 0 || a < 0 || b < 0) break;
                    var p = t.Substring(a + 1, b - a - 1).Split(','); if (p.Length < 4) continue;
                    var v = new float[4]; bool ok = true;
                    for (int k = 0; k < 4; k++) ok &= float.TryParse(p[k].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v[k]);
                    if (ok) carpisma[t.Substring(q0 + 1, q1 - q0 - 1)] = new Vector4(v[0], v[1], v[2], v[3]);
                }
            }
            Vector4 r; return ad != null && carpisma.TryGetValue(ad, out r) ? r : (Vector4?)null;
        }
        // Init'te boşta pozunun ilk karesi örneklendikten hemen sonra (ölçüm de idle'ın ilk karesinden): baş-boyun açısı ve omuz
        // yüksekliği vuruş pozlarında değiştiği için çerçeve başka pozda kurulursa küre kayardı.
        void BasKur()
        {
            basKuruldu = true; basR = 0; if (kHead == null) return; if (kKol == null) ZincirKur();
            GovdeKur(); KatiKur();   // Tüycük'ün baş küresi yok (baş gövdeyle tek parça) ama gövde kesitleri var
            var c = CarpismaBul(PrefabAdi); Transform boyun = kHead.parent, kl = kKol[0] != null ? kKol[0].parent : null, kr = kKol[3] != null ? kKol[3].parent : null;
            if (c == null || boyun == null || kl == null || kr == null || kKol[1] == null || kKol[2] == null) return;
            Vector3 u = kHead.position - boyun.position; float L = u.magnitude; if (L < 1e-4f) return; u /= L;
            Vector3 sv = Vector3.ProjectOnPlane(kr.position - kl.position, u).normalized, f = Vector3.Cross(sv, u);   // Blender u × s'nin karşılığı (sol el koordinatı)
            var cv = c.Value; Vector3 mer = kHead.position + (sv * cv.x + u * cv.y + f * cv.z) * L; float olc = Mathf.Max(1e-4f, kHead.lossyScale.x);
            basYerel = kHead.InverseTransformPoint(mer); basR = cv.w * L / olc;
            kolKalin = .12f * (kKol[2].position - kKol[1].position).magnitude / olc;
        }
        void GirmeKoru()
        {
            if (!basKuruldu || basR <= 0 || kHead == null || kKol == null) return;
            float olc = kHead.lossyScale.x; Vector3 mc = kHead.TransformPoint(basYerel); float R = (basR + kolKalin) * olc; GirmeTani = 0;
            for (int s = 0; s < 2; s++)
            {
                Transform ua = kKol[s * 3], fa = kKol[s * 3 + 1], h = kKol[s * 3 + 2]; if (ua == null || fa == null || h == null) continue;
                for (int tur = 0; tur < 4; tur++)
                {
                    Vector3 e = fa.position, w = h.position, uc = w + (w - e) * .5f;
                    Vector3 p0 = (e + w) * .5f; float d0 = R - (p0 - mc).magnitude, d1 = R - (w - mc).magnitude, d2 = R - (uc - mc).magnitude;
                    float d = Mathf.Max(d0, Mathf.Max(d1, d2)); if (tur == 0) GirmeTani = Mathf.Max(GirmeTani, d); if (d <= .002f * olc) break;
                    Vector3 p = d == d0 ? p0 : d == d1 ? w : uc; Vector3 n = p - mc; n = n.sqrMagnitude > 1e-8f ? n.normalized : Vector3.up;
                    Transform don = d == d0 ? ua : fa; Vector3 piv = don.position;
                    var q = Quaternion.FromToRotation(p - piv, p + n * (d + .002f * olc) - piv);
                    don.rotation = Quaternion.RotateTowards(Quaternion.identity, q, 35) * don.rotation;
                }
            }
        }
        // Sevinçte raket başın ve gövdenin içinden geçmesin (2026-12-17, yasin: "hareketlerde fizik olarak içten geçmeler var").
        // GirmeKoru ve GovdeKoru yalnız kolu iter; raket ele bağlı geldiği için maskotların büyük başında helikopter, yumruk,
        // eğil, kıvır, iyi oyun gibi hareketlerde sap ve kafa yüzün içinden çıkıyordu (ölçüm: kedi/robot/hamam böceği 10–34 cm),
        // eğil'de raket göğse giriyordu. Kol yerinde kalır, yalnız el bilekten döner: raket doğrultusu engelin merkezinden
        // uzaklaşan en küçük açıyla (ikili arama, en çok 100°) sap ve kafa engele değmeyene kadar açılır. Baş küresinde raket
        // kafası sap boyunun ~%25'i yarıçaplı top sayılır; gövdede yalnız sap ve kafa merkezi (alkışta sol el telin önünde vurur).
        // Yalnız sevinç ve afiş pozlarında, sevinç ağırlığıyla (w) çağrılır: vuruşlarda raketin yolu değişmez. Idempotent.
        void RaketKoru(string id, float w)
        {
            if (kKol == null || kafa == null || w <= 0) return; w = w * w * (3 - 2 * w);   // SevincPoz'un yumuşatılmış ağırlığı
            Transform h = kKol[5]; if (h == null) return;
            Vector3 e = h.position, d = kafa.position - e; float Lr = d.magnitude; if (Lr < 1e-4f) return; d /= Lr;
            float olc = kHead != null ? kHead.lossyScale.x : 1, esik = .002f * olc; GovdeDunya();
            Vector3 mer; if (RaketGir(e, d, Lr, out mer) <= esik) return;
            Vector3 v = mer - e, ax = Vector3.Cross(v, d);
            if (ax.sqrMagnitude < 1e-8f) ax = Vector3.Cross(v, yaw != null ? yaw.right : Vector3.right);
            if (ax.sqrMagnitude < 1e-8f) return; ax.Normalize();
            float lo = 0, hi = 100;
            if (RaketGir(e, Quaternion.AngleAxis(hi, ax) * d, Lr, out mer) > esik) return;   // 100° de yetmiyorsa savurma: dokunma
            for (int i = 0; i < 12; i++) { float m = (lo + hi) * .5f; if (RaketGir(e, Quaternion.AngleAxis(m, ax) * d, Lr, out mer) > esik) lo = m; else hi = m; }
            var q = Quaternion.AngleAxis(hi * w, ax); h.rotation = q * h.rotation;
            // Sol eli rakete değen hareketler (alkış, gitar, tel, raket vur): sol el raketle birlikte bilek çevresinde döner, temas kalır.
            if (id != null && System.Array.IndexOf(SOL_RAKETTE, id) >= 0 && kKol[0] != null && kKol[1] != null && kKol[2] != null)
            {
                Transform LU = kKol[0], LE = kKol[1], LH = kKol[2]; Quaternion rl = q * LH.rotation;
                IK(LU, LE, LH, e + q * (LH.position - e), LE.position - (LU.position + LH.position) * .5f); LH.rotation = rl;
            }
        }
        static readonly string[] SOL_RAKETTE = { "alkis", "gitar", "tel", "raket_vur" };
        // Baş küresi köşe uzaklıklarının ortancası (kol için yüzeye oturur); raket sapı yüzün kenarından, kulağın ve bandın içinden
        // geçmesin diye raket için %15 büyük (kedi kıvır/iyi oyun bpy görüntüsünde sap ortanca kürenin dışında ama yanağın içindeydi).
        const float RAKET_BAS = 1.15f;
        // Raketin en derin girişi ve engelin merkezi (dönüş ekseni ondan uzaklaşır): baş küresi (sap Rs, kafa Rk) ve gövde kesitleri
        // (sap üzerinde 4 nokta ve kafa merkezi, kafa yarıçapı sap boyunun %10'u). Ayırma yok (her karede çağrılır).
        float RaketGir(Vector3 e, Vector3 yn, float Lr, out Vector3 mer)
        {
            float en = -1; mer = e + yn;
            if (basKuruldu && basR > 0 && kHead != null)
            {
                float olc = kHead.lossyScale.x, rb = basR * olc * RAKET_BAS; Vector3 mc = kHead.TransformPoint(basYerel); float Rs = rb + .03f * Lr, Rk = rb + .25f * Lr;
                float s = Mathf.Clamp(Vector3.Dot(mc - e, yn), .15f * Lr, Lr);   // sapın el içindeki ucu sayılmaz (GirmeKoru eli iter)
                en = Mathf.Max(Rs - (e + yn * s - mc).magnitude, Rk - (e + yn * Lr - mc).magnitude); mer = mc;
            }
            if (govdeN > 0)
                for (int k = 1; k <= 5; k++)
                {
                    Vector3 n, c; float g = GovdeGir(e + yn * (Lr * k / 5), (k == 5 ? .1f : .03f) * Lr, out n, out c);
                    if (g > en) { en = g; mer = c; }
                }
            return en;
        }
        // ---- Gövde içine girme koruması (2026-12-17, yasin: "hareketlerde fizik olarak içten geçmeler var, mesela uçak hareketinde") ----
        // Sevinçte eller göğüs önünde buluşurken (alkış, kavuş, kıvır, toz, eğil, gitar, disko) maskotların ve Tüycük'ün geniş
        // gövdesine giriyordu; Tüycük'te kollar yumurtanın içinde kayboluyordu. carpisma.json "govde": leğen, spine_01–03 ve
        // boyun eklemlerinde birer yatay kesit elipsi (tool/karakter/carpisma_olc.py, L biriminde). BasKur'da kemiklere yerel
        // saklanır, gövde bükülünce kesitler kemikleriyle gider. Kesitler arası doğrusal ara değer; nokta, kesit düzleminde elipsin
        // ışın boyunca yüzeyine (kol kalınlığı payıyla) itilir. Kol noktaları ve dönüş kuralı GirmeKoru'nunkiyle aynı.
        static Dictionary<string, float[]> govdeVeri;
        static float[] GovdeBul(string ad)
        {
            if (govdeVeri == null)
            {
                govdeVeri = new Dictionary<string, float[]>();
                var ta = Resources.Load<TextAsset>("karakter/carpisma"); var t = ta != null ? ta.text : ""; int i = 0;
                while ((i = t.IndexOf("\"govde\"", i)) >= 0)
                {
                    int q1 = t.LastIndexOf('"', t.LastIndexOf('{', i) - 1), q0 = q1 > 0 ? t.LastIndexOf('"', q1 - 1) : -1;
                    int a = t.IndexOf('[', i), b = a >= 0 ? t.IndexOf(']', a) : -1; if (q0 < 0 || a < 0 || b < 0) break; i = b;
                    var p = t.Substring(a + 1, b - a - 1).Split(','); if (p.Length != GOVDE_KES * 5) continue;
                    var v = new float[p.Length]; bool ok = true;
                    for (int k = 0; k < p.Length; k++) ok &= float.TryParse(p[k].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v[k]);
                    if (ok) govdeVeri[t.Substring(q0 + 1, q1 - q0 - 1)] = v;
                }
            }
            float[] r; return ad != null && govdeVeri.TryGetValue(ad, out r) ? r : null;
        }
        const int GOVDE_KES = 5;
        static readonly string[] GOVDE_KEMIK = { "pelvis", "spine_01", "spine_02", "spine_03", "neck_01" };
        int govdeN; float govdeKol;
        readonly Transform[] gKem = new Transform[GOVDE_KES];
        readonly Vector3[] gYer = new Vector3[GOVDE_KES], gS = new Vector3[GOVDE_KES], gF = new Vector3[GOVDE_KES], gC = new Vector3[GOVDE_KES], gSd = new Vector3[GOVDE_KES], gFd = new Vector3[GOVDE_KES];
        readonly Vector2[] gR = new Vector2[GOVDE_KES], gRd = new Vector2[GOVDE_KES];
        void GovdeKur()
        {
            govdeN = 0; if (kHead == null || kKol == null || model == null) return;
            var c = GovdeBul(PrefabAdi); Transform boyun = kHead.parent, kl = kKol[0] != null ? kKol[0].parent : null, kr = kKol[3] != null ? kKol[3].parent : null;
            if (c == null || boyun == null || kl == null || kr == null || kKol[1] == null || kKol[2] == null) return;
            foreach (var t in model.GetComponentsInChildren<Transform>())
                for (int k = 0; k < GOVDE_KES; k++) if (gKem[k] == null && t.name == GOVDE_KEMIK[k]) gKem[k] = t;
            for (int k = 0; k < GOVDE_KES; k++) if (gKem[k] == null) return;
            Vector3 u = kHead.position - boyun.position; float L = u.magnitude; if (L < 1e-4f) return; u /= L;
            Vector3 sv = Vector3.ProjectOnPlane(kr.position - kl.position, u).normalized, f = Vector3.Cross(sv, u);   // BasKur'daki çerçeve
            float olc = Mathf.Max(1e-4f, kHead.lossyScale.x);
            for (int k = 0; k < GOVDE_KES; k++)
            {
                Transform b = gKem[k]; int j = k * 5;
                gYer[k] = b.InverseTransformPoint(b.position + (sv * c[j] + u * c[j + 1] + f * c[j + 2]) * L);
                gS[k] = b.InverseTransformDirection(sv); gF[k] = b.InverseTransformDirection(f); gR[k] = new Vector2(c[j + 3], c[j + 4]) * (L / olc);
            }
            govdeKol = .12f * (kKol[2].position - kKol[1].position).magnitude / olc; govdeN = GOVDE_KES;
            // Boşta duruşunda kolu gövdeye zaten yaslı modellerde (Tüycük'ün kolu yumurtaya yaslı) sevinç sırasında yalnız bu taban
            // aşılırsa itilir: hareketin sürmediği kol yerinden oynamaz (BasKur idle'ın ilk karesinde çağrılır).
            GovdeDunya(); for (int k = 0; k < 2; k++) gTaban[k] = Mathf.Max(0, KolGovdeGir(k)) / Mathf.Max(1e-4f, kHead.lossyScale.x);
        }
        readonly float[] gTaban = new float[2];
        // s. kolun (0 sol, 1 sağ) üç noktasının en derin gövde girişi.
        float KolGovdeGir(int k)
        {
            Transform fa = kKol[k * 3 + 1], h = kKol[k * 3 + 2]; if (fa == null || h == null) return 0;
            Vector3 n, c, e = fa.position, wr = h.position; float pay = govdeKol * kHead.lossyScale.x;
            return Mathf.Max(GovdeGir((e + wr) * .5f, pay, out n, out c), Mathf.Max(GovdeGir(wr, pay, out n, out c), GovdeGir(wr + (wr - e) * .5f, pay, out n, out c)));
        }
        // Kesitleri bu karenin kemik yerlerine taşır (RaketKoru ve GovdeKoru başında bir kez).
        void GovdeDunya()
        {
            if (govdeN == 0) return; float olc = kHead.lossyScale.x;
            for (int k = 0; k < govdeN; k++)
            { var b = gKem[k]; gC[k] = b.TransformPoint(gYer[k]); gSd[k] = b.TransformDirection(gS[k]); gFd[k] = b.TransformDirection(gF[k]); gRd[k] = gR[k] * olc; }
        }
        // p noktasının (pay kalınlığıyla) gövdeye girişi; n dışa doğru yön, c kesitin merkezi. Girmiyorsa ≤ 0. Leğenin altı ve boynun
        // üstü sayılmaz (bacaklar ve baş ayrı).
        float GovdeGir(Vector3 p, float pay, out Vector3 n, out Vector3 c)
        {
            float en = -1; n = Vector3.zero; c = p;
            for (int k = 0; k + 1 < govdeN; k++)
            {
                Vector3 a = gC[k + 1] - gC[k]; float aa = a.sqrMagnitude; if (aa < 1e-8f) continue;
                float t = Vector3.Dot(p - gC[k], a) / aa; if (t < 0 || t > 1) continue;
                Vector3 cc = Vector3.Lerp(gC[k], gC[k + 1], t), sv = Vector3.Lerp(gSd[k], gSd[k + 1], t).normalized, fv = Vector3.Lerp(gFd[k], gFd[k + 1], t);
                fv = Vector3.ProjectOnPlane(fv, sv).normalized; Vector2 r = Vector2.Lerp(gRd[k], gRd[k + 1], t);
                Vector3 q = p - cc; float x = Vector3.Dot(q, sv), z = Vector3.Dot(q, fv), dd = Mathf.Sqrt(x * x + z * z);
                float qq = Mathf.Sqrt((x / r.x) * (x / r.x) + (z / r.y) * (z / r.y));
                float rr = qq > 1e-4f ? dd / qq : Mathf.Min(r.x, r.y), g = rr + pay - dd;
                if (g > en) { en = g; c = cc; var nn = sv * (x / (r.x * r.x)) + fv * (z / (r.y * r.y)); n = nn.sqrMagnitude > 1e-10f ? nn.normalized : fv; }
            }
            return en;
        }
        // Sevinç pozu kurulduktan hemen sonra, GirmeKoru'dan önce: iki kol × üç nokta (ön kol ortası, bilek, el ucu), en çok 4 tur;
        // en derin nokta el ise ön kol dirsekten, ön kol ise üst kol omuzdan döner (tur başına en çok 35°). Dönüş sevinç ağırlığıyla
        // (w, SevincPoz gibi yumuşatılmış) ölçeklenir; boşta duruşundaki giriş (gTaban) taban sayılır.
        void GovdeKoru(float w)
        {
            if (govdeN == 0 || w <= 0) return; w = w * w * (3 - 2 * w); GovdeDunya(); float olc = kHead.lossyScale.x, pay = govdeKol * olc;
            for (int s = 0; s < 2; s++)
            {
                Transform ua = kKol[s * 3], fa = kKol[s * 3 + 1], h = kKol[s * 3 + 2]; if (ua == null || fa == null || h == null) continue;
                for (int tur = 0; tur < 4; tur++)
                {
                    Vector3 e = fa.position, wr = h.position, uc = wr + (wr - e) * .5f, p0 = (e + wr) * .5f, n0, n1, n2, c;
                    float d0 = GovdeGir(p0, pay, out n0, out c), d1 = GovdeGir(wr, pay, out n1, out c), d2 = GovdeGir(uc, pay, out n2, out c);
                    float d = Mathf.Max(d0, Mathf.Max(d1, d2)), dt = d - gTaban[s] * olc; if (dt <= .002f * olc) break;
                    Vector3 p = d == d0 ? p0 : d == d1 ? wr : uc, n = d == d0 ? n0 : d == d1 ? n1 : n2;
                    Transform don = d == d0 ? ua : fa; Vector3 piv = don.position; d = dt;
                    var q = Quaternion.FromToRotation(p - piv, p + n * (d + .002f * olc) - piv);
                    don.rotation = Quaternion.RotateTowards(Quaternion.identity, q, 35 * Mathf.Clamp01(w)) * don.rotation;
                }
            }
        }
        // İki kemikli IK: a (omuz/kalça) → b (dirsek/diz) → c (el/bilek) zinciri c hedefe, b kutup yönüne bükülür.
        static void IK(Transform a, Transform b, Transform c, Vector3 hedef, Vector3 kutup)
        {
            if (a == null || b == null || c == null) return;
            float la = (b.position - a.position).magnitude, lb = (c.position - b.position).magnitude; Vector3 d = hedef - a.position;
            float L = Mathf.Clamp(d.magnitude, Mathf.Abs(la - lb) + 1e-3f, la + lb - 1e-3f); Vector3 u = d.normalized;
            float ca = Mathf.Clamp((la * la + L * L - lb * lb) / (2 * la * L), -1, 1);
            Vector3 p = Vector3.ProjectOnPlane(kutup, u).normalized; if (p.sqrMagnitude < 1e-6f) p = Vector3.ProjectOnPlane(Vector3.up, u).normalized;
            Vector3 diz = a.position + u * (la * ca) + p * (la * Mathf.Sqrt(1 - ca * ca));
            a.rotation = Quaternion.FromToRotation(b.position - a.position, diz - a.position) * a.rotation;
            b.rotation = Quaternion.FromToRotation(c.position - b.position, a.position + u * L - b.position) * b.rotation;
        }
        // Oturuş bir kez (2026-10-27 performans turu 2): hakemler rallide kıpırdamaz ama her karede idle örneklenip dört IK
        // çözülüyordu (iki figür × iki Sample + kalça/baş/4 zincir). Girdiler (oturak, açılar, ayak yeri) aynı, araya başka
        // örnekleme girmemiş (ornekNo) ve kök yerinden oynamamışsa poz zaten kemiklerde: dönülür. Skor girişi ve servis
        // dönüşü açıyı değiştirdiği karelerde aynen yeniden kurulur.
        Vector3 sitO, sitKonum; Vector4 sitK; Quaternion sitYaw; int sitNo = -1;
        public void ShowSit(Vector3 oturak, float yawDeg, float tiltDeg, float ayakY = 0, float ayakIleri = .4f)
        {
            var sk = new Vector4(yawDeg, tiltDeg, ayakY, ayakIleri);
            if (sitNo == ornekNo && sitO == oturak && sitK == sk && transform.position == sitKonum && yaw.localRotation == sitYaw) return;
            ShowSitKur(oturak, yawDeg, tiltDeg, ayakY, ayakIleri);
            sitO = oturak; sitK = sk; sitNo = ornekNo; sitKonum = transform.position; sitYaw = yaw.localRotation;
        }
        void ShowSitKur(Vector3 oturak, float yawDeg, float tiltDeg, float ayakY, float ayakIleri)
        {
            yaw.localRotation = Quaternion.Euler(0, yawDeg, 0) * calib;
            transform.position = Vector3.zero;
            if (anim != null) Sample("idle", .25f, null, 0, 1); cur = "idle";
            if (kHip == null || kThigh.Count == 0) { transform.position = oturak; shadow.position = new Vector3(oturak.x, .003f, oturak.z); return; }
            if (kBacak == null) ZincirKur();
            Vector3 ileri = yaw.forward, sag = yaw.right;
            // Bilek yüksekliği ve boy, ayakta boşta pozundan (taban y=0'da).
            float bilek = kBacak[2] != null ? Mathf.Max(.04f, kBacak[2].position.y) : .08f, boy = kHead != null ? kHead.position.y : 1.6f, olc = boy / 1.6f;
            // 1) gövde dik, hafif geri
            if (kHead != null)
            {
                Vector3 dik = Quaternion.AngleAxis(-6, sag) * Vector3.up;
                kHip.rotation = Quaternion.FromToRotation(kHead.position - kHip.position, dik) * kHip.rotation;
            }
            if (kHead != null && tiltDeg != 0) kHead.rotation = Quaternion.AngleAxis(tiltDeg, sag) * kHead.rotation;
            // 2) kalça eklemlerinin ortası oturağa (uyluk kalınlığı ~0,08 m × ölçek)
            Vector3 kalca = kBacak[0] != null && kBacak[3] != null ? (kBacak[0].position + kBacak[3].position) / 2 : kHip.position;
            Vector3 hedef = oturak + Vector3.up * (.085f * olc) - ileri * .1f;
            transform.position = hedef - kalca;
            // 3) bacaklar: bilek destek yüzüne, dizler öne-yukarı; ayaklar kalça genişliğinde, hafif açık
            for (int s = 0; s < 2; s++)
            {
                var th = kBacak[s * 3]; if (th == null) continue; float yon = s == 0 ? -1 : 1;
                Vector3 bas = oturak + ileri * ayakIleri + sag * (yon * .13f * olc); bas.y = ayakY + bilek;
                IK(th, kBacak[s * 3 + 1], kBacak[s * 3 + 2], bas, ileri + Vector3.up * .6f);
            }
            // 4) eller uylukların üstünde
            for (int s = 0; s < 2; s++)
            {
                var ua = kKol[s * 3]; var th = kBacak[s * 3]; var kn = kBacak[s * 3 + 1]; if (ua == null || th == null || kn == null) continue; float yon = s == 0 ? -1 : 1;
                Vector3 el = Vector3.Lerp(th.position, kn.position, .62f) + Vector3.up * (.09f * olc) + sag * (yon * .02f);
                IK(ua, kKol[s * 3 + 1], kKol[s * 3 + 2], el, sag * yon * .5f - ileri);
            }
            shadow.position = new Vector3(transform.position.x, .003f, transform.position.z);
            if (hakem && !sitKutu) SitKutu();
        }
        // Oturan hakemin çizim kutusu (2026-12-23, yasin "hiçbir geliştirme performansı etkilememeli"). Init'teki kutu ayakta, kollar açık pozun 1,4 katı:
        // sayı tekrarında kamera servis hakeminin 1,4 m önünde, sırtı ona dönükken kutu kamerayı içine alıyor, hakem ne kendisi ne gölgesi görünürken 23 bin
        // üçgenle çiziliyordu (r841, r889). Oturan ağın gerçek köşeleri bir kez ölçülür (maç perdenin arkasında kurulurken); hakem sonra yalnız bütün gövdesiyle
        // döner ve başını eğer, .12 m pay bunu karşılar. Kutu kök kemiğin uzayında: gövdeyle birlikte döner. Kadraj ve gölge kararı yine motorun.
        bool sitKutu;
        void SitKutu()
        {
            sitKutu = true; var t = new Mesh();
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r.sharedMesh == null) continue; var kok = r.rootBone != null ? r.rootBone : r.transform; r.BakeMesh(t, true); var vs = t.vertices; if (vs.Length == 0) continue;
                var m = kok.worldToLocalMatrix * r.transform.localToWorldMatrix; var kb = new Bounds(m.MultiplyPoint3x4(vs[0]), Vector3.zero); foreach (var v in vs) kb.Encapsulate(m.MultiplyPoint3x4(v));
                kb.Expand(.24f / Mathf.Max(1e-4f, Mathf.Abs(kok.lossyScale.y))); r.localBounds = kb;
            }
            Destroy(t);
        }
        public void ShowStatic(Vector3 pos, float yawDeg, float tiltDeg) { AynaGir(ref pos, ref yawDeg); AynaAc(); ShowStaticIc(pos, yawDeg, tiltDeg); AynaKapat(); }
        void ShowStaticIc(Vector3 pos, float yawDeg, float tiltDeg)
        {
            transform.position = pos; yaw.localRotation = Quaternion.Euler(tiltDeg, yawDeg, 0) * calib;
            shadow.position = new Vector3(pos.x, .003f, pos.z);
            if (anim != null && cur != "idle") { cur = "idle"; Sample("idle", .25f, null, 0, 1); }
        }
        // 2026-12-23 Dolap duruşu: boşta pozu maç duruşudur (raket başın üstünde, sap yüzün önünden geçer). Dolap'ta figür dik,
        // kollar yanda, raket sağ elde aşağıda; sevinç katmanıyla aynı yol (IK, gövde/girme koruması, bilek sınırı, raket gövdeye
        // girmez). Kare başına yalnız açı ya da yer değişince yeniden kurulur: dönmeyen vitrinde maliyet sıfır.
        float vitA = float.NaN; Vector3 vitP;
        public void ShowVitrin(Vector3 pos, float yawDeg) { AynaGir(ref pos, ref yawDeg); if (cur == "_vitrin" && vitA == yawDeg && vitP == pos) return; AynaAc(); ShowVitrinIc(pos, yawDeg); AynaKapat(); }
        void ShowVitrinIc(Vector3 pos, float yawDeg)
        {
            if (anim == null) { ShowStaticIc(pos, yawDeg, 0); return; }
            if (cur == "_vitrin" && vitA == yawDeg && vitP == pos) return;
            transform.position = pos; yaw.localRotation = Quaternion.Euler(0, yawDeg, 0) * calib;
            shadow.position = new Vector3(pos.x, .003f, pos.z);
            Sample("idle", .25f, null, 0, 1); cur = "_vitrin"; vitA = yawDeg; vitP = pos;
            SevincPoz("vitrin", 0, 1, true); GovdeKoru(1); GirmeKoru(); BilekAnatomi(); RaketKoru("vitrin", 1);
        }

        float jGor;
        const float KAY_SURE = .30f; float kaySonX = float.NaN, kaySonY, kayX, kayY, kayT = KAY_SURE;
        float KayK() { float u = 1 - kayT / KAY_SURE; return u * u * u; }   // kalan ofset payı: 1 → 0, kübik ease-out
        public void Show(Athlete o, Match M, float dt) { AynaAc(); ShowIc(o, M, dt); AynaKapat(); }
        void ShowIc(Athlete o, Match M, float dt)
        {
            if (!isMe && !hakem && M != null && (M.Dril == Sonsuz.Tanim || M.Dril == Sonsuz.SerbestTanim)) yiginKare = Time.frameCount;   // antrenör top yığını (TopYigini); serbest antrenmanda da (2026-11-29)
            KordajGuncelle();   // yalnız maçtaki rakipte dolu (KordajSeyrek); diğer figürlerde hemen döner
            UzakTelGuncelle();   // yalnız maçtaki rakipte dolu (RakipKur); diğer figürlerde hemen döner
            // kendi bacağının adımı ve adım tavanı (Match.Athlete.adimBoy/ayakTurMax notu): tavan chassé adımı 0,99 m'den
            // kısaysa o oranda yükselir (en çok 6 tur/sn); gerçek oranlı modellerde adım ≥ 0,99, tavan aynen 3,6.
            // Tur 2: her karede yazılır (adım boyu yoksa null/NaN): menü arkasındaki maç model değişiminden sonra da sürüyor,
            // eski figürün sözlüğü sporcuda kalıyordu.
            { float ch; o.adimBoy = adimBoy.Count > 0 ? adimBoy : null; o.ayakTurMax = adimBoy.TryGetValue("chasse_r", out ch) && ch > .05f ? Mathf.Clamp(Match.AYAK_TUR_MAX * .99f / ch, Match.AYAK_TUR_MAX, 6f) : float.NaN; }
            // Sıçrama: sin(jump·π) (tepe temasta), split step küçük hop (%20). 0,5 m ≈ HTML'deki 16 px/28 px-m ölçeği.
            if (dansO != null) { if (M.matchDone && sevDongu) { dansO.idlePh = Mathf.Repeat(dansO.idlePh + dt * .8f, 1); o = dansO; } else dansO = null; }   // yakın çekimde oyuncu kesmedeki yerinde dans eder
            sevAth = o; string clip; float ph; M.PickClip(o, isMe, out clip, out ph);   // önce: split klibi kendi hop'unu taşır (Match.JumpH hopsuz)
            float j = Match.JumpH(o, clip == "split" && anim != null && D("split") != null) * .5f;
            jGor = j > jGor ? Mathf.MoveTowards(jGor, j, Match.GORSEL_YUKSELIS * dt) : j; j = jGor;   // yükseliş tavanı: ışınlanma yok
            // Sayı arası dönüş (2026-11-11 inceleme, fikir 21:05 #1): SetupServe iki oyuncuyu servis karesine tek karede yazıyor;
            // dip köşeden 3–5 m ışınlanma her sayıda "oyun sıfırlandı" gibi okunuyordu. Yalnız görünümde: bir karede 0,5 m'den uzun
            // sıçrama (koşu en çok ~0,3 m/kare) eski görsel konumdan 0,30 sn ease-out kayarak kapanır. Core konumu aynı (BotMac,
            // ikiz maçlar etkilenmez). Servis girişi bekletilmedi: servis klibi ≥ 0,32 sn, top fırlarken kayma zaten bitmiş olur.
            // Hareketi azaltta eski anında geçiş.
            float cx = o.x, cy = o.y;
            if (!float.IsNaN(kaySonX) && !Ayar.reduce && dt > 0 && dt < .2f)
            {
                float ddx = kaySonX + kayX * KayK() - cx, ddy = kaySonY + kayY * KayK() - cy;
                if (Mathf.Abs(cx - kaySonX) + Mathf.Abs(cy - kaySonY) > .5f) { kayX = ddx; kayY = ddy; kayT = 0; }
            }
            else kayT = KAY_SURE;
            kaySonX = cx; kaySonY = cy; kayT = Mathf.Min(KAY_SURE, kayT + dt);
            j = Dusus(o, j + UstYukselt(o, M, clip, j, dt), dt);   // üstten vuruşta sıçrayış topun yüksekliğine uyar; düşüş yer çekimi hızını aşmaz
            if (!katiEsya) KatiEsya();   // perde kapalıyken, ilk sevinçte değil
            float geri = FiledenGeri(o, dt, ref j);
            float kk = KayK(); YerAc(o, M, dt); transform.position = KW(cx + kayX * kk + yerYan * (isMe ? o.el : -o.el), cy + kayY * kk + yerAc * (isMe ? 1 : -1) + geri, 0) + Vector3.up * j;
            // Gövde dik (ce47f5c): hamlede yatma yok; yalnız kıl payı kurtarışta (yat) en çok 15°. Koşu eğimi ±0,08 rad (~4,6°;
            // Ar-Ge 23 Eki B3: render edilmiş figürü düz resim gibi yatırmak sahte görünür, ayaklar yerden kalkar).
            // 2026-10-27 (ekran/kosu): gövde gidişe döner (Match.AyakIsi, Athlete.donus; arka sahaya yan dönük, ön köşeye
            // köşeye bakarak). Eğim gövdenin kendi yanına göre: dönükken dünya x'inden eğilmek öne/arkaya yatırırdı.
            float donR = o.donus * Mathf.Deg2Rad, yanK = (isMe ? o.svx : -o.svx) * Yan, ileriK = isMe ? -o.svy : o.svy;
            float lean = Mathf.Clamp((yanK * Mathf.Cos(donR) - ileriK * Mathf.Sin(donR)) * .02f, -.08f, .08f);
            float dive = (o.yat ? o.dive : 0) * (o.x < Court.MID ? -1 : 1) * .26f * (isMe ? 1 : -1) * Yan;
            yaw.localRotation = Quaternion.Euler(0, (isMe ? 0 : 180) + ServisDonus(o, M, dt), 0) * Quaternion.Euler(0, 0, -(dive + lean) * Mathf.Rad2Deg) * calib;
            float gx = o.x + yerYan * (isMe ? o.el : -o.el), gy = o.y + yerAc * (isMe ? 1 : -1) + geri;   // gölge ve disk ayakların altında: figür topa yer açarken (YerAc) geride kalmasın
            shadow.position = KW(gx, gy, .003f); shadow.localScale = Vector3.one * (.9f - j * .8f);
            // Takım diski (stüdyo incelemesi 2026-11-05, sanat 1): yüksek kameradan oyuncak figürün büyük başı gövdeyi örtüyor,
            // kim nerede ilk bakışta okunmuyordu. Ayak altında yumuşak kenarlı disk: sen limon, rakip orkide (palet C, HUD ile aynı).
            // Gölgenin altında, düşük alfa: kortu boyamaz, yalnız konumu işaretler. Hakemde yok.
            if (!hakem) { if (takimDisk == null) takimDisk = Kit.Prim(PrimitiveType.Quad, "takim_disk", transform, Vector3.zero, Vector3.one, Kit.Clear(isMe ? new Color(.77f, .93f, .25f, .2f) : new Color(.91f, .61f, 1f, .2f), Kit.RadialTex())).transform;
                takimDisk.rotation = shadow.rotation; takimDisk.position = KW(gx, gy, .002f); takimDisk.localScale = Vector3.one * (1.1f - j * .5f); }
            ShowRing(o.nefes, dt, M.reduce); ImzaIsik(o, M.reduce, dt);
            if (yay != null)
            {
                // Stüdyo incelemesi (2026-11-05, teknik sanat 7): iz hazırlığın son kısmında (ileri salınım) da açık; eskiden yalnız
                // temastan sonra başlıyor, basamaklı hazırlık pozu kopuk görünüyordu. Duran raket iz bırakmaz (minVertexDistance).
                bool on = o.sw <= 0 && o.prepA > .9f && o.prepT < .2f;   // yalnız temasa 0,2 sn kala (koşarken kalkık raket iz bırakmasın)
                float yh; float yf = YayYanal(dt, out yh); yayYanal = Mathf.Lerp(yayYanal, Mathf.SmoothStep(0, 1, (yf - .35f) / .4f), Mathf.Clamp01(dt * 30));
                bool yayim = (o.sw > .3f || on) && !M.reduce && yh >= YAY_YANAL_MIN; yay.emitting = yayim;
                // 2026-12-17 (yasin: "raket headinde beyaz hala çiziyor bazı koşullarda ve double çizgi oluyor"): yayım kapanınca
                // son .12 sn'nin noktaları alfa sw · .5 ile çizilmeye devam ediyordu; takipte kafa yavaşlayıp geri dönerken bu artık
                // iz kafanın üstünden geçiyor, kafa maskesi ortasını kesince kafanın iki yanında iki şerit kalıyordu (çift çizgi),
                // maskenin dışındaki çerçeve kenarına da beyaz biniyordu. Silah izlerinin olağanı: yayım bitince iz YAY_SONUS saniyede
                // tümüyle söner ve noktaları silinir; geri dönen kafanın altında iz kalmaz.
                yaySonus = yayim ? 1 : Mathf.MoveTowards(yaySonus, 0, dt / YAY_SONUS);
                if (!yayim && yaySonus <= 0 && yay.positionCount > 0) yay.Clear();
                if (!isinRenk.HasValue) YaySinifKur(o.sw > 0 || o.prepClip == null ? o.clip : o.prepClip);
                float a = Mathf.Max(Mathf.Clamp01(o.sw), on ? .7f : 0) * .5f * yayYanal * yaySonus;
                // 2026-10-27: renk eğrisi her karede yeni Gradient + iki dizi idi; yalnız alfa değişince ve aynı nesneyle
                if (Mathf.Abs(a - yayA) > .002f) { yayA = a; yayS[0] = new GradientAlphaKey(0, 0); yayS[1] = new GradientAlphaKey(a, YAY_KOPUK); yayS[2] = new GradientAlphaKey(0, 1); yayGrad.SetKeys(yayRenk ?? YAY_RENK, yayS); yay.colorGradient = yayGrad; }
            }
            if (anim == null) { if (fbRacket != null) fbRacket.localRotation = Quaternion.Euler(0, 0, o.sw > 0 ? -140 * (1 - o.sw) + 40 : 20 - 40 * o.prepA); return; }
            if (D(clip) == null) clip = "idle";
            if (clip != cur)
            {
                // Harmanlama sürerken gelen değişim (2026-10-27 performans turu 2; ölçüm tool/unity_test/GecisOlc, Core bot maçı; kural orada kopya): klip
                // değişimlerinin %22'si (120 Hz'de %25) önceki 0,08/0,2 sn'lik geçiş bitmeden geliyordu (split → chassé → kros,
                // fwd → back → chassé); eski kodda o anki karışımın "prev" payı (ortalama %46–52) tek karede düşüyordu: pop.
                // Şimdi (1) aynı klibe geri dönüşte geçiş ters çevrilir (blend → 1 − blend, ağırlıklar sürekli), (2) başka klipte
                // ekranın o anki iki pozu (cur ve prev) birlikte söner: prev2 = prev, payı karışım içindeki oranı. Dördüncü poz
                // gelirse en eskisi (prev2) düşer. Ölçüm: %25'ten büyük tek kare düşüşü 1198 → 80 (60 Hz), 1459 → 137 (120 Hz),
                // toplam düşen ağırlık −%94 / −%92.
                TaniDegisim++; if (prev != null && blend < 1) TaniAra++;
                if (prev != null && blend < 1 && clip == prev) { prev = cur; prevPh = lastPh; cur = clip; blend = 1 - blend; prev2 = null; }
                else
                {
                    if (prev != null && blend < 1)
                    {
                        float wc = Mathf.SmoothStep(0, 1, blend), wp = (1 - wc) * (1 - (prev2 != null ? prev2Pay : 0));
                        float dus = (1 - wc) * (prev2 != null ? prev2Pay : 0); TaniDusen += dus; if (dus > .25f) TaniPop++;
                        prev2 = prev; prev2Ph = prevPh; prev2Pay = wc + wp > 1e-4f ? wp / (wc + wp) : 0;
                    }
                    else prev2 = null;
                    prev = cur; prevPh = lastPh; cur = clip; blend = 0;
                }
                // Süre geçişin türüne göre (Match.GecisSure; eskiden takip .2, kalan her şey .08). Ayak işinden vuruş klibine
                // geçişte alt beden katmanı hedef ağırlıktan başlar (Match.AltGecis): bacaklar adımını kesmez.
                blendS = Match.GecisSure(o, prev, cur);
                if (altVar && prev != null) altW = Match.AltGecis(o, prev, cur, altW);
            }
            blend = Mathf.Min(1, blend + dt / blendS); lastPh = ph; if (blend >= 1) prev2 = null;
            // Boşta duruşun genliği nefese bağlı (B4; hız Match.IdleIlerle'de): nefes %70'in altına inince yorgun klibi
            // (eller dizde) %35'e kadar karışır, beden soluklanır. Harmanlama bitmeden karıştırılmaz.
            if (cur == "idle" && blend >= 1 && o.nefes < .7f && D("yorgun") != null)
            { Sample("idle", ph, "yorgun", ph, 1 - .35f * Mathf.Clamp01((.7f - o.nefes) / .7f)); AkisTaban(o, dt); uzanVar = false; kalcaKay = Vector3.zero; FileItin(); AyakKilit(dt); Bakis(o, M, dt); Sevinc(M, dt); SevincKoruEsya(M); AkisSon(o, dt); SacEz(dt); TopuElle(); Yuz(o, M, dt, cur); return; }
            {   // alt beden katmanı: vuruş/hazırlık klibinde koşarken bacaklar ayak işinden. Hangi klipte ve ne ağırlıkla:
                // Match.AltHedef (hamle yaklaşırken, servis temastan sonra, sıçrama yerdeyken; anlık hızla). 2026-10-26 gece Core'a
                // taşındı: ölçüm aracı (tool/unity_test/AnimOlc) aynı kuralı okur.
                if (o.yuru && o.ayakKlip != null && !SmacKlipDonuk(o))
                {   // servisten dönüşte katmanın kendi klip geçişi (2026-12-28): bacaklar chassé → kros'a tek karede geçiyor, leğen 50° atlıyordu; ALT_GECIS sn'de
                    // karışır (faz ortak). Yalnız servis takibinde: rallide ters yönlü adımlar karışınca basan ayak kayıyor (yerde ayak hızı 0,60 → 0,69 m/s).
                    if (altKlip != null && altKlip != o.ayakKlip) { altOnce = altKlip; altG = altW > .01f && (ServisKlibi(cur) || blend < 1 && ServisKlibi(prev)) ? 0 : 1; }
                    altKlip = o.ayakKlip; altPh = o.runPh;
                }
                altG = Mathf.Min(1, altG + dt / ALT_GECIS);
                float hedef = altVar && altKlip != null ? SmacTabanHazir && o.yuru ? 1 : Match.AltHedef(o, cur) : 0;   // inişe yakın leğen koşuyu devralır (PlayerViewSmac)
                altW += (hedef - altW) * (1 - Mathf.Exp(-dt * Match.ALT_HIZ)); if (altW < .01f && hedef == 0) altW = 0;   // üstel: 60/120 Hz aynı eğri
            }
            hazirKafa = UzanHazir(o, M) ? KafaVurusta(cur) : null;   // ana örneklemeden önce: önbellekte yoksa vuruş karesi örneklenir
            Sample(cur, ph, prev, prevPh, prev == null ? 1 : Mathf.SmoothStep(0, 1, blend), altKlip, altPh, altW, prev2, prev2Ph, prev2Pay, altOnce, Mathf.SmoothStep(0, 1, altG));   // smoothstep (2026-10-26): doğrusal ağırlık geçişin başında ve sonunda hız kırığı veriyordu
            ServisTopAl();
            AkisTaban(o, dt);   // atlayan eklem burada yakalanır (PlayerViewAkis)
            UstKol(cur, ph, prev == null ? 1 : Mathf.SmoothStep(0, 1, blend));   // üstten vuruşta kol başın üstünde (uzanmadan önce: uzanma bu pozdan ölçer)
            VurusYolu(cur, ph, prev == null ? 1 : Mathf.SmoothStep(0, 1, blend));   // raket ve el başın dışından dolanır (temas karesinde sıfır)
            KalcaDonus(o);   // ana örneklemeden hemen sonra: uzanma kalçayı kaydırmadan, ayak kilidi IK'dan önce
            Uzan(o, M, j);   // kayma ve kalça: ayak kilidinden önce (kilit kalça kaymasını ayakta geri alır)
            string smId = isMe ? Secim(Kozmetik.SMAC) : RakipSmac(M);
            ServisAgirlik(); SmacYuklen(o, M, dt); FileItin(); AyakKilit(dt); ServisAyak(dt); SmacAyak(o, M, dt, smId != null && smId != "duz" && o.jump > 0 && !M.reduce); HazirNefes(o, M); UzanKol(); TakipYolu(o); ServisEller(); ServisKolu(o); Quaternion basKlip = kHead != null ? kHead.rotation : Quaternion.identity; Bakis(o, M, dt); BoyunSinir(); BasCekil(o, ph, basKlip); HizliGovde(o);
            // 2026-11-30: online rakip de kartındaki smaç hareketini yapar (çevrimdışı rakipte kart yok, eskisi gibi düz smaç).
            if (smId != null && !hakem && o.jump > 0 && (cur == "jump" || o.prepClip == "jump")) SmacHareket(smId, 1 - o.jump, M.reduce);
            Sevinc(M, dt); if (!SevincKoruEsya(M)) { GirmeKoru(); BilekAnatomi(); }   // en son: sevinç ve uzanma katmanları da kolu başa sokabilir
            AkisSon(o, dt);   // düzeltme katmanı açılıp kapanınca eklem atlamaz
            SacEz(dt); TopuElle(); ServisTop(o, M); Yuz(o, M, dt, clip);
        }

        // ---- Sevinç (2026-11-01, Ar-Ge K3; yasin "maç sonunda da sevinç kategorisi kısmını gönder") ----
        // Sayıyı kazanan oyuncu sayılar arası beklemede kısa bir hareket yapar; maç bitince kazanan zafer hareketini, kaybeden
        // "iyi oyundu"yu (raketi rakibe kaldırıp başını eğer) döngüde yapar. Klip değil: örneklenen pozun üstüne kemik işlemi
        // (iki kemik IK kollar, omurga eğimi, sıçrama ve dönüş), bu yüzden dört modelde de yeni FBX'siz çalışır. Ağırlık 0→1→0
        // yumuşak; ralli başlayınca (between bitti) .15 sn'de söner, servis pozuna karışmaz. Hareketi azaltta sıçrama, dönüş ve
        // salınım yok, kollar yalnız kalkar. Oyuncunun seçimi Ayar.KOZ (Dolap › Sevinç); rakip tarzının sevincini yapar (2026-11-07, stil.json; eskiden hep varsayılan).
        // Hesapta raket her zaman sağ elde (kural): sağ kol raketi taşır, el sallama ve alkış sol elle; solakta poz sonda aynalanır (PlayerViewAyna).
        string sevId; float sevT = -1, sevW, sevSure = SEVINC_SURE; bool sevDongu; int sevTop = -1;
        public const float SEVINC_SURE = 1.0f;
        // 2026-11-12 Danslar (yasin: "sevinçlere danslar eklenebilir; sayı arasında uzun animasyon yapılmamalı ya da sadece sıçrayarak
        // smaç veya set sayısında"): robot, tavuk, twist, dalga, helikopter, gitar. Hepsi döngülü (t'nin periyodik işlevi), yani
        // süreyi sayının türü belirler, dans değil: rakip hatasında kısa (SevincKisa), kazanılmış sayıda sayı arası kadar (~.7 sn),
        // sıçrayarak smaçla alınan sayıda (Match.sovSayi; sayı arası 1,3 sn'ye uzar) SEVINC_UZUN, maç sonunda döngü.
        // Raket hep sağ elde; hareketi azaltta salınım yok, dansın duruşu sabit kalır.
        public const float SEVINC_UZUN = 1.25f;
        // Sevinç klibinin döngü süresi, tek kaynak (2026-11-12, inceleme 17:05): Dolap'taki alım anı (KarakterOdasi.AlimAni) kendi
        // listesini tutuyordu ve dansları bilmiyordu; dans 1,6 sn'de kesilip boşta duruşa atlıyor, dans sesi yarıda kalıyordu.
        public static float SevincSure(string id) { return id == "iyi_oyun" || id == "zafer" || id == "selam" || id == "egil" || Dans(id) ? 2.4f : 1.6f; }
        // 2026-11-20 (yasin: "yeni danslar; kudurtucu sevinçler, kışkırtıcı mimikler eklenebilir; hareketler akışkan ve akıcı olmalı"):
        // iki dans (kivir, disko) ve dört kışkırtma (nanik, gelgel, opucuk, cikcik). Hepsi bütün bedenle: kalça yana kayar (KalcaKay),
        // omuzlar ve baş kalçayı geriden izler (faz farkı), kollar yay çizer (yön Slerp), yüz parçaları katılır (MimikPoz).
        // Liste tek kaynak: Afis, Sfx ön ısıtma ve ekran turu buradan okur (eskiden dört ayrı kopyaydı).
        public static readonly string[] DANSLAR = { "robot", "tavuk", "twist", "dalga", "helikopter", "gitar", "fiskiye", "ucak", "yildiz", "aglak", "kulak", "toz", "esne", "kivir", "disko", "nanik", "gelgel", "opucuk", "cikcik", "can_salla", "kar_topu", "fisek" };
        public static bool Dans(string id) { return System.Array.IndexOf(DANSLAR, id) >= 0; }
        const float KIVIR_W = 8f, DISKO_P = 1.2f, OPUCUK_P = 1.5f;
        // 2026-12-17 Yılbaşı (yasin: "yılbaşı skin ve hareketleri eklenebilir"): çan salla, kar topu, havai fişek. Kar topu ve fişek
        // 1,2 sn'lik turlar: Dolap'ın 2,4 sn'lik döngüsüne iki tam tur sığar (dikiş yok), kar topu zirvede (.48 ≈ SevincZirve .5) bırakılır.
        const float KTOP_P = 1.2f, KT_BIRAK = .48f, KT_TUT = .4f, FISEK_P = 1.2f;
        // Kar topu evreleri (tur içi c): eğilip kar alır, doğrulup topu sol omzun arkasına kurar, fileye atar.
        static void KarEvre(float c, out float egil, out float kur, out float at) { egil = Zarf(c, 0, .18f, .26f, .44f); kur = Zarf(c, .26f, .4f, .44f, .5f); at = Zarf(c, .44f, .5f, .62f, .95f); }
        // Havai fişek: raket fırlatır gibi yukarı itilir (pompa), roket .08–.4 arası yükselir, .4'te patlar.
        static float FisekPompa(float c) { return Zarf(c, 0, .08f, .16f, .38f); }
        // Disko: 0 = el sağ altta (gövdenin önünden çapraz), 1 = sol üstte; iki uçta kısa kalış (kırpılmış sinüs + yumuşatma).
        static float DiskoA(float t) { return Mathf.SmoothStep(0, 1, Mathf.Clamp01(.5f + .8f * Mathf.Sin(t / DISKO_P * 2 * Mathf.PI))); }
        // Gel gel: ön kol saniyede 1,7 kez kendine çağırır (hızlı gelir, yavaş açılır).
        static float GelC(float t) { float p = Mathf.Repeat(t * 1.7f, 1); return p < .4f ? Evre(p, 0, .4f) : 1 - Evre(p, .4f, 1); }
        // Öpücük: el dudakta bekler, .33–.75 sn arasında rakibe açılır, turun sonunda dudağa döner.
        static float OpA(float t) { float p = Mathf.Repeat(t, OPUCUK_P) / OPUCUK_P; return Evre(p, .22f, .5f) * (1 - Evre(p, .84f, 1)); }
        // Kalçanın yana kayması (m, + sağ): leğen kayar, ayaklar yerinde kalır (SevincBacak). Yalnız id ve t'nin işlevi.
        static float KalcaKay(string id, float t, bool rm)
        {
            switch (id)
            {
                case "kivir": return rm ? 0 : .06f * Mathf.Sin(t * KIVIR_W);
                case "disko": return .055f * (2 * (rm ? 1 : DiskoA(t)) - 1);
                case "nanik": return rm ? 0 : -.045f * Mathf.Sin(t * 8);
                case "gelgel": case "cikcik": return .03f;
            }
            return 0;
        }
        // Kademeli saat: her tam sayıda bekler, vuruşun ilk %30'unda bir sonrakine geçer (robotun kesik hareketi; sıçrama yok).
        static float Kademe(float x) { float f = Mathf.Floor(x); return f + Mathf.SmoothStep(0, 1, Mathf.Clamp01((x - f) / .3f)); }
        static float RobotK(float t) { float x = t * 3.2f, f = Mathf.Floor(x); return f + Mathf.SmoothStep(0, 1, Mathf.Clamp01((x - f) / .5f)); }
        // Kademeli sevinç (2026-11-07 inceleme, fikir 10:06 #1): her sayıda tam sevinç, rakibin dışarı attığı topla 15 vuruşluk
        // rallinin smacını aynı ödülle karşılıyordu; tekrar eden ödül değer kaybeder, sayı arası da dolardı. Tam sevinç yalnız
        // kazanılmış sayıda: son vuruş sayıyı alanınsa (rakip dönderemedi) ya da ralli >= SEV_UZUN. Rakip hatasında (dışarı,
        // file) seçili sevincin kısası: zirvesine kadar oynar, söner (zıpla dönüşünü, zafer inişini yarıda kesmesin diye zirve +.15).
        // Uzun ralliyi kaybeden kısa başını eğer ("of"), kollar maç duruşunda: rakibin sevinci karşısında okunur. Maç sonu aynı.
        // Yalnız Game katmanı; online'da da her telefonun yerel görüntüsü (Core'a, pakete dokunmaz).
        public const int SEV_UZUN = 8; const float SEV_OF = .6f; const int SEV_TER = 5; const float SEV_BEKLE = 1.05f;
        static float SevincKisa(string id) { return Mathf.Max(.55f, SevincZirve(id) + .15f); }
        // "zafer" maç sonu sevincinin evreleri (sn): hazırlık, iniş, pompa döngüsünün başı; pompa sıklığı (yarım dalga/sn).
        const float Z_HAZIR = .2f, Z_INIS = .62f, Z_DONGU = .8f, Z_POMPA = 2f;
        void Sevinc(Match M, float dt)
        {
            if (hakem || anim == null) return;
            int top = M.sc[0] + M.sc[1];
            if (M.ogr != null) { sevT = -1; sevTop = top; return; }
            if (sevTop < 0 || top < sevTop) sevTop = top;   // ilk kare ya da yeni maç
            if (top > sevTop)
            {
                sevTop = top; bool benimki = isMe == (M.server == "me");
                if (M.matchDone) { bool kazandim = isMe ? M.sc[0] > M.sc[1] : M.sc[1] > M.sc[0]; sevId = kazandim ? (isMe ? Secim(Kozmetik.MAC_SONU) : Kozmetik.RakipSecim(Kozmetik.MAC_SONU, M.stil != null ? M.stil.macSonu : null)) : "iyi_oyun"; sevDongu = true; sevT = 0; }
                else if (benimki)
                {
                    sevId = isMe ? Secim(Kozmetik.SEVINC) : Kozmetik.RakipSecim(Kozmetik.SEVINC, M.stil != null ? M.stil.sevinc : null); sevDongu = false; sevT = 0;
                    bool kazanilmis = M.rally >= SEV_UZUN || (M.s != null && M.s.from == M.server);   // server = sayıyı alan (Point yazdı)
                    sevSure = M.sovSayi ? SEVINC_UZUN : kazanilmis ? SEVINC_SURE : SevincKisa(sevId);
                }
                // 2026-12-14 (yasin: "diğer geliştirmeler", sayıyı kaybedenin tepkisi): rakip kaybedince kendi kişiliğiyle tepki verir
                // (stil.json kayip; Blaze rakete vurur, Rocco tellerini düzeltir, Mika başını sallar, Nova dizlerine eğilip soluklanır).
                // Oyuncunun kendisi, online rakip ve Hareketi azalt eskisi gibi: of / ter / tel. Süre ve kesilme ter/tel kuralıyla aynı
                // (sayı arası uzamaz, servis atılınca .15 sn'de söner), yani bir sonraki servisi geciktirmez.
                else if (M.rally >= SEV_UZUN) { sevId = KayipTepki(M, true) ?? "of"; sevDongu = false; sevT = 0; sevSure = sevId == "of" ? SEV_OF : SEV_BEKLE; }
                // Sayı arası kısa bekleme hareketleri (2026-11-17, yasin: "yeni hareketler ekleyelim"): sayıyı kaybeden orta uzunlukta
                // ralliden sonra alnını siler, kısa rallide üç sayıda bir raketinin tellerini düzeltir. Kısa (0,75 sn; sayı arasını
                // uzatmaz: "sayı arasında uzun animasyon yok" kuralı), kemik katmanı (yeni FBX yok), sayıya bağlı belirlenimli.
                else if (M.rally >= SEV_TER) { sevId = KayipTepki(M, false) ?? "ter"; sevDongu = false; sevT = 0; sevSure = sevId == "of" ? SEV_OF : SEV_BEKLE; }
                // 2026-12-19 (gelişim belgesi #6 "sayı arası 2-3 bekleme hareketi"): üç sayıda bir gelen bekleme sırayla değişir: tel düzeltme,
                // parmak ucunda yaylanma, raketi parmaklarda çevirme. Sayıya bağlı belirlenimli, uzunlukları aynı (sayı arası uzamaz).
                else if (top % 3 == (isMe ? 1 : 2)) { sevId = BEKLEME_SIRA[(top / 3) % BEKLEME_SIRA.Length]; sevDongu = false; sevT = 0; sevSure = SEV_BEKLE; }
            }
            // Tüy düzeltme (2026-12-19, gelişim belgesi #6): servis duruşunda bekleyen servisçi TUY_BEKLE saniye sonra tüy topu bir kez
            // göğüs önüne kaldırıp çevirerek tüylerine bakar; servise başlayınca (svAnim) .15 sn'de söner. Sayı başına bir kez.
            if (sevT < 0 && sevAth != null && M.ogr == null)
            {
                bool dur = M.s == null && !M.between && !M.matchDone && M.server == (isMe ? "me" : "op") && sevAth.svAnim == null && sevAth.svClip != null;
                if (!dur) tuyBek = 0; else if ((tuyBek += dt) > TUY_BEKLE && tuyTop != top) { tuyTop = top; sevId = "tuy"; sevT = 0; sevDongu = false; sevSure = TUY_SURE; }
            }
            if (sevT < 0) { sevW = 0; return; }
            sevT += dt;
            // 2026-11-19 (yasin: "hareket çok kalas gibi, gerçekçi akıcı bir hareket görülmeli anatomik olarak"): ter/tel 0,75 sn'ye
            // sıkışmıştı ve sayı arası (0,7 sn) bitince kesiliyordu. Bu ikisi kaybedenin, yani servisi karşılayanın hareketi:
            // servis atılana kadar (top yok, ralli 0) karşılama duruşunun üstünde tamamlanır; servis çıkınca kesilir. Sayı arası uzamaz.
            bool bekleme = Bekleme(sevId);
            bool surer = sevDongu ? M.matchDone : sevT < sevSure && (M.between || (bekleme && M.s == null && M.rally == 0 && !M.matchDone));
            if (sevId == "tuy" && sevAth != null && sevAth.svAnim != null) surer = false;
            float hedef = surer && !FiledeBekle() ? 1 : 0; sevW = Mathf.MoveTowards(sevW, hedef, dt / (surer ? .15f : .15f));
            if (!surer && sevW <= 0) { sevT = -1; return; }
            // 2026-11-04 (yasin: "galibiyet sevinci kısmı çok dandik duruyor"): zafer kamerası yan-önden (70°) geliyor, oyuncu ise
            // fileye bakmaya devam ediyordu; sevinç profilden, yüz görünmeden okunuyordu. Maç sonu sevincinde gövde kameraya
            // dönüyor (%85: tam karşıdan değil, raketli kol kadrajda kalsın diye hafif üç çeyrek). Hareketi azaltta dönüş kesme.
            if (sevDongu && zaferBak.HasValue)   // 2026-12-01: online'da kaybedenin kamerası rakibe gider, rakip de kameraya döner (GameRoot.RakipZafer)
            {
                Vector3 kb = (solak ? Ters(zaferBak.Value) : zaferBak.Value) - yaw.position; kb.y = 0; Vector3 fw0 = yaw.forward; fw0.y = 0;
                if (kb.sqrMagnitude > .01f && fw0.sqrMagnitude > .01f)
                {
                    float k = (M.reduce ? 1 : Mathf.SmoothStep(0, 1, Mathf.Clamp01(sevT / .45f))) * sevW;
                    yaw.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(fw0, kb, Vector3.up) * .85f * k, Vector3.up) * yaw.rotation;
                }
            }
            tuyEl = sevId == "tuy" && kKol != null && kKol[2] != null; if (tuyEl) tuyLh0 = new Pose(kKol[2].position, kKol[2].rotation);
            SevincPoz(sevId, sevT, sevW, M.reduce); if (!sevDongu || sevT < 6) Kalite.Canli();   // 2026-11-19: sevinç sürerken ekran hızı yüksek; maç sonu döngüsünde ilk 6 sn (pil: kart açık kalabilir)
        }
        // Rakibin kaybedince tepkisi (Style.kayipUzun/kayipOrta, Core'da doğrulanmış); yoksa null = varsayılan.
        string KayipTepki(Match M, bool uzun)
        {
            if (isMe || M.reduce || M.stil == null) return null;
            return Style.KayipGecerli(uzun ? M.stil.kayipUzun : M.stil.kayipOrta);
        }
        // Servisi karşılayanın bekleme hareketleri: servis atılana kadar sürer, sayı arasını uzatmaz.
        static bool Bekleme(string id) { return id == "ter" || id == "tel" || id == "raket_vur" || id == "bas_salla" || id == "nefes" || id == "parmak_ucu" || id == "cevir" || id == "tuy"; }
        static readonly string[] BEKLEME_SIRA = { "tel", "parmak_ucu", "cevir" };
        const float TUY_BEKLE = 2.2f, TUY_SURE = 1.45f;
        Athlete sevAth; float tuyBek; int tuyTop = -1; bool tuyEl; Pose tuyLh0; readonly List<Transform> tuyTopu = new List<Transform>(); bool tuyTopuBulundu;
        // Tüy düzeltmede servis topu (FBX vekili: Cone__tuy, Sphere__mantar; servis klibinin anahtarlarıyla durur, ele bağlı değil) sol
        // elin bu karedeki yer değiştirmesiyle taşınır. Vekil düzeltmesi aynı değeri ikinci kez çevirmesin diye son yazılan değer kaydedilir.
        void TopuElle()
        {
            if (!tuyEl || kKol == null || kKol[2] == null || model == null) return; tuyEl = false;
            ServisTopu(); var H = kKol[2]; Quaternion dq = H.rotation * Quaternion.Inverse(tuyLh0.rotation);
            foreach (var t in tuyTopu)
            {
                t.position = H.position + dq * (t.position - tuyLh0.position); t.rotation = dq * t.rotation;
                if (vekilVar) vekilSon[t] = new Pose(t.localPosition, t.localRotation);
            }
        }
        // Zafer kamerasının varacağı yer (GameRoot.ZaferKamera her kare yazar; zafer yoksa null).
        [System.NonSerialized] public Vector3? zaferBak;
        // Maç sonu sevincinin saati (yoksa -1): GameRoot iniş anında halka ve kıvılcım patlatır.
        public float MacSonuAn { get { return sevDongu && sevT >= 0 ? sevT : -1; } }
        public string MacSonuId { get { return sevDongu ? sevId : null; } }
        // Sevincin "zirve" anı (iniş/patlama): zafer sıçrayıp .62'de iner, zıpla .6'da, diğerleri kollar kalkınca.
        public static float SevincZirve(string id) { return id == "zafer" ? .62f : id == "zipla" ? .6f : Dans(id) ? .5f : .3f; }
        public static string SevincSecimi() { return Secim(Kozmetik.SEVINC); }
        static string Secim(string kat) { string v; return Ayar.KOZ.TryGetValue(kat, out v) && v != null ? v : Kozmetik.Varsayilan(kat); }
        // Vitrin önizlemesi (Dolap › Sevinç): boşta pozunun üstüne, döngüde.
        public void ShowSevinc(Vector3 pos, float yawDeg, string id, float t) { AynaGir(ref pos, ref yawDeg); AynaAc(); ShowSevincIc(pos, yawDeg, id, t); AynaKapat(); }
        void ShowSevincIc(Vector3 pos, float yawDeg, string id, float t)
        {
            transform.position = pos; yaw.localRotation = Quaternion.Euler(0, yawDeg, 0) * calib;
            shadow.position = new Vector3(pos.x, .003f, pos.z);
            if (anim == null) return; Sample("idle", .25f, null, 0, 1); cur = "_sevinc";   // ShowStatic çıkışta boşta pozunu yeniden örneklesin
            float d = SevincSure(id), tt = t % d;
            float w = Mathf.Clamp01(Mathf.Min(tt / .15f, (d - tt) / .25f));
            SevincPoz(id, tt, w, Ayar.reduce); SevincKoru(id, w); SacEz(0); SevincEsya(id, tt, w, Ayar.reduce); Kalite.Canli();   // Dolap › Hareketler önizlemesi de yüksek hızda
        }
        // ---- Smaç hareketi (2026-11-10, Kozmetik.SMAC; yasin: "xp ve levele özgü animasyonlar, cool smash tricks") ----
        // Sıçrayarak smaç klibinin (jump) üstüne kemik katmanı: sevinç katmanıyla aynı yöntem, yeni FBX yok, dört modelde aynı.
        // u = sıçramanın ilerlemesi (0 kalkış, SMAC_TEMAS'ta temas, 1 iniş; Match: jump 1 → 0, temasta .53). Poz yalnız u'nun
        // işlevi (saklı durum yok): Dolap önizlemesi ve maç aynı kareyi verir. Raket kolu ve temas anı klipte kalır: katman
        // yalnız omurga, bacak ve (temastan SONRA) kök dönüşüne dokunur, top raketten aynı yerde çıkar. Hareketi azalt: hiçbiri.
        //   yay     : temasa kadar sırt geriye yay, dizler arkaya kıvrık; temasta gövde öne kapanır
        //   makas   : havada bacaklar ön-arka açılır, temasta yer değiştirir
        //   donerek : vuruştan sonra inerken kendi ekseninde bir tam tur, yere önü dönük iner
        const float SMAC_TEMAS = .47f;
        static string RakipSmac(Match M) { string id; return M.stil != null && M.stil.kart != null && M.stil.kart.gorunus.TryGetValue(Kozmetik.SMAC, out id) ? id : null; }
        static float Pencere(float u, float a, float b, float yum) { return Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - a) / yum)) * Mathf.SmoothStep(0, 1, Mathf.Clamp01((b - u) / yum)); }
        readonly float[] smUy = new float[2], smBa = new float[2];
        void SmacHareket(string id, float u, bool rm)
        {
            if (rm || id == null || id == "duz" || u <= 0 || u >= 1) return;
            if (kBacak == null) ZincirKur(); if (kBacak == null) return;
            Vector3 up = yaw.up, ri = yaw.right;
            float w = Pencere(u, 0, 1, .14f), egil = 0, uylukSol = 0, uylukSag = 0, baldirSol = 0, baldirSag = 0, don = 0;
            float gec = Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - SMAC_TEMAS + .06f) / .16f));   // temasın hemen öncesinden sonrasına 0 → 1
            switch (id)
            {
                case "yay": egil = Mathf.Lerp(-20, 15, gec); baldirSol = baldirSag = Mathf.Lerp(58, 12, gec); uylukSol = uylukSag = Mathf.Lerp(10, -14, gec); break;
                case "makas": uylukSol = Mathf.Lerp(-40, 30, gec); uylukSag = Mathf.Lerp(32, -36, gec); baldirSol = Mathf.Lerp(8, 46, gec); baldirSag = Mathf.Lerp(46, 8, gec); egil = Mathf.Lerp(-6, 8, gec); break;
                case "donerek": don = 360 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - SMAC_TEMAS - .04f) / (1 - SMAC_TEMAS - .08f))); baldirSol = baldirSag = 30 * Pencere(u, SMAC_TEMAS, 1, .2f); break;
                default: return;
            }
            if (don != 0) { yaw.localRotation = Quaternion.AngleAxis(don, Vector3.up) * yaw.localRotation; up = yaw.up; ri = yaw.right; }   // tam turda başa döner: iniş karesi klibinkiyle aynı
            if (egil != 0 && kOmurga.Count > 0) kOmurga[0].rotation = Quaternion.AngleAxis(egil * w, ri) * kOmurga[0].rotation;
            // +açı: bacak arkaya (aşağı bakan kemik için sağ eksende artı dönüş ucu geriye taşır). Sıra: önce uyluk, sonra baldır.
            float[] uy = smUy, ba = smBa; uy[0] = uylukSol; uy[1] = uylukSag; ba[0] = baldirSol; ba[1] = baldirSag;   // alan dizileri: karede ayırma yok (2026-11-11)
            for (int i = 0; i < 2; i++)
            {
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1]; if (th == null || kn == null) continue;
                if (uy[i] != 0) th.rotation = Quaternion.AngleAxis(uy[i] * w, ri) * th.rotation;
                if (ba[i] != 0) kn.rotation = Quaternion.AngleAxis(ba[i] * w, ri) * kn.rotation;
            }
        }
        // Vitrin önizlemesi (Dolap › Hareketler › Smaç hareketi): 1,7 sn'lik döngüde hazırlan, sıçra (maçtaki 0,53 sn), in, bekle.
        public void ShowSmac(Vector3 pos, float yawDeg, string id, float t) { AynaGir(ref pos, ref yawDeg); AynaAc(); ShowSmacIc(pos, yawDeg, id, t); AynaKapat(); }
        void ShowSmacIc(Vector3 pos, float yawDeg, string id, float t)
        {
            const float BAS = .35f, SURE = 1f / Match.JUMP_HIZ, DONGU = 1.7f;
            float tt = t % DONGU, u = Ayar.reduce ? -1 : (tt - BAS) / SURE; bool hava = u > 0 && u < 1;
            transform.position = pos + Vector3.up * (hava ? Mathf.Sin(u * Mathf.PI) * .5f : 0); yaw.localRotation = Quaternion.Euler(0, yawDeg, 0) * calib;
            shadow.position = new Vector3(pos.x, .003f, pos.z);
            if (anim == null) return; cur = "_sevinc";
            float hit; if (!Match.CLIP_HIT.TryGetValue("jump", out hit)) hit = .6f;
            if (D("jump") == null || u <= -.6f || u >= 1.5f) { Sample("idle", .25f, null, 0, 1); return; }
            // klip fazı: kalkıştan temasa 0 → hit, temastan sonra takip (maçta sw ile aynı yön); döngü başı/sonu boşta pozuyla harmanlanır
            float ph = u < SMAC_TEMAS ? hit * Mathf.Clamp01((u + .6f) / (SMAC_TEMAS + .6f)) : hit + (1 - hit) * Mathf.Clamp01((u - SMAC_TEMAS) / .75f);
            float gir = Mathf.Clamp01(Mathf.Min((u + .6f) / .25f, (1.5f - u) / .3f));
            Sample("jump", ph, "idle", .25f, Mathf.SmoothStep(0, 1, gir));
            if (hava) SmacHareket(id, u, false);
            GirmeKoru(); BilekAnatomi(); SacEz(0);
        }
        // Sevinçte bacakların dikliği (0 = boşta pozunun maç duruşu, 1 = dik). Zafer: hazırlıkta çömelir, sıçrayışta açılır,
        // inişte dizden yaylanır (.18 sn), pompada dik. Zıpla: havada dik, inişte yaylanma. Diğerleri dik durur.
        // Yumuşak evre ve zarf (2026-11-19 ter/tel): 5. derece yumuşatma (hız ve ivme uçlarda sıfır), giriş × çıkış.
        static float Evre(float t, float a, float b) { float x = Mathf.Clamp01((t - a) / (b - a)); return x * x * x * (x * (6 * x - 15) + 10); }
        static float Zarf(float t, float g0, float g1, float c0, float c1) { return Evre(t, g0, g1) * (1 - Evre(t, c0, c1)); }
        static float SevincDik(string id, float t, bool rm)
        {
            // ter/tel: dizler kilitlenmez (varsayılan 1 bacağı %97 düzleştiriyordu: "kalas"); hareketle birlikte hafif doğrulur, geri çöker.
            if (id == "ter") return .5f * Zarf(t, .04f, .34f, .72f, 1.05f);
            if (id == "tel") return .35f * Zarf(t, 0, .3f, .74f, 1.05f);
            if (id == "parmak_ucu") return .2f * Zarf(t, 0, .2f, .85f, 1.05f);   // dizler bükük kalır: hazır duruşun yaylanması
            if (id == "cevir") return .35f * Zarf(t, 0, .22f, .8f, 1.05f);
            if (id == "tuy") return .4f * Zarf(t, 0, .25f, 1.15f, 1.45f);
            if (id == "raket_vur") return .3f * Zarf(t, 0, .2f, .8f, 1.05f);
            if (id == "bas_salla") return .45f * Zarf(t, 0, .25f, .8f, 1.05f);
            if (id == "nefes") return 0;   // eller dizde: maç duruşunun bükük dizleri kalır
            if (id == "vitrin") return .75f;   // Dolap duruşu: dik ama dizler kilitli değil
            if (rm) return 1;
            if (id == "zafer")
            {
                if (t < Z_HAZIR) return .55f * (1 - Mathf.SmoothStep(0, 1, t / Z_HAZIR));
                if (t < Z_INIS) return Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - Z_HAZIR) / .1f));
                if (t < Z_DONGU) return 1 - .7f * Mathf.Sin((t - Z_INIS) / (Z_DONGU - Z_INIS) * Mathf.PI);
                return 1;
            }
            if (id == "zipla") { float u = (t - .6f) / .18f; return u > 0 && u < 1 ? 1 - .6f * Mathf.Sin(u * Mathf.PI) : 1; }
            if (id == "iyi_oyun") return .7f;   // rakibe selam: tam dik değil, rahat
            if (id == "dinlen") return 1 - .45f * Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .5f));   // soluklanma: dizler bükük
            // danslar: dizler ritimle yaylanır (leğen iner kalkar), ayaklar yerde
            if (id == "twist") return 1 - .3f * Mathf.Abs(Mathf.Sin(t * 9));
            if (id == "tavuk") return .72f - .14f * Mathf.Sin(t * 12);
            if (id == "robot") return .9f;
            if (id == "dalga") return 1 - .15f * Mathf.Abs(Mathf.Sin(t * 6));
            if (id == "gitar") return .68f - .1f * Mathf.Max(0, Mathf.Sin(t * 10));
            if (id == "fiskiye") return .84f - .08f * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 6));
            if (id == "ucak") return .8f;
            if (id == "aglak") return .85f - .05f * Mathf.Abs(Mathf.Sin(t * 10));   // hıçkırıkta dizler titrer
            if (id == "kulak") return .8f;
            if (id == "yildiz") return 1 - .42f * (1 - Mathf.Sin((t % YILDIZ_P) / YILDIZ_P * Mathf.PI));   // her inişte dizler yaylanır
            if (id == "kivir") return .82f - (rm ? 0 : .08f * Mathf.Abs(Mathf.Sin(t * KIVIR_W)));
            if (id == "disko") return .86f - (rm ? 0 : .07f * Mathf.Abs(Mathf.Sin(t / DISKO_P * 2 * Mathf.PI)));
            if (id == "nanik") return .74f - (rm ? 0 : .06f * Mathf.Abs(Mathf.Sin(t * 8)));   // rakibe doğru çömelik
            if (id == "gelgel" || id == "opucuk") return .9f;
            if (id == "cikcik") return .95f;
            if (id == "can_salla") return .9f - (rm ? 0 : .06f * Mathf.Abs(Mathf.Sin(t * 6)));   // çanın ritmiyle dizler yaylanır
            if (id == "kar_topu") { if (rm) return .9f; float e, k, a; KarEvre(t % KTOP_P, out e, out k, out a); return .9f - .55f * e; }   // eğilirken dizler bükülür
            if (id == "fisek") return .92f - (rm ? 0 : .12f * FisekPompa(t % FISEK_P));
            return 1;
        }
        [System.NonSerialized] public int TaniBacakKod; [System.NonSerialized] public float TaniBacakR;
        public bool TaniKalcaAta { get { return kHip != null && kBacak != null && kBacak[0] != null && kBacak[0].IsChildOf(kHip); } }
        readonly Vector3[] sevAyak = new Vector3[2]; readonly Quaternion[] sevAyakR = new Quaternion[2];
        void SevincBacak(float k, Vector3 fw, float kay = 0)
        {
            // Tanı (ekran turu raporu, 2026-11-12): 0 çalıştı, 1 girdi yok, 2 bacak kemiği eksik, 3 erişim yok (disk < 0), 4 aralık dışı.
            TaniBacakKod = 1; TaniBacakR = 0;
            if ((k <= .001f && kay == 0) || kHip == null || kBacak == null) return;
            Vector3 up = yaw.up; float r = float.MaxValue;
            // 2026-11-20 kalça kayması: ayak yerleri leğen kaymadan ÖNCE kaydedilir, sonra leğen yana alınır; erişim (r) kaymış
            // leğenden ölçülür (uzak bacak daha çok uzar, leğen o kadar az kalkar), ayaklar IK ile yerine döner.
            for (int i = 0; i < 2; i++)
            {
                Transform ft0 = kBacak[i * 3 + 2]; if (kBacak[i * 3] == null || kBacak[i * 3 + 1] == null || ft0 == null) { TaniBacakKod = 2; return; }
                sevAyak[i] = ft0.position; sevAyakR[i] = ft0.rotation;
            }
            if (kay != 0) kHip.position += yaw.right * kay;
            for (int i = 0; i < 2; i++)
            {
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2];
                float T = ((kn.position - th.position).magnitude + (ft.position - kn.position).magnitude) * .97f;
                Vector3 v = th.position - sevAyak[i]; float b = Vector3.Dot(v, up), disk = b * b - v.sqrMagnitude + T * T;
                if (disk < 0) { TaniBacakKod = 3; return; } r = Mathf.Min(r, -b + Mathf.Sqrt(disk));
            }
            TaniBacakR = r;
            if (r > .5f || (r <= 0 && kay == 0)) { TaniBacakKod = 4; return; }   // zaten dik ya da ölçek tuhaf: dokunma
            if (r < 0) r = 0;   // kalça kaydıysa leğen kalkmasa da ayaklar yerine çekilir
            TaniBacakKod = 0;
            kHip.position += up * r * k;
            for (int i = 0; i < 2; i++)
            {
                IK(kBacak[i * 3], kBacak[i * 3 + 1], kBacak[i * 3 + 2], sevAyak[i], fw + up * .2f);
                kBacak[i * 3 + 2].rotation = sevAyakR[i];
            }
        }
        // Uçak dairesinde koşan ayaklar (2026-12-28): figür dönüp ilerlerken ayaklar yerde 1,4 m/sn kayıyordu. Her ayak bastığı yerde durur, sonra havadan bir sonraki
        // basışına gider. Saklı durum yok: basış yerleri dairenin o anki yerinden hesaplanır.
        void UcakAdim(float t, float w, Vector3 ri, Vector3 fw, Vector3 up)
        {
            if (kBacak == null) return; Quaternion geri = Quaternion.AngleAxis(t * UCAK_W * Mathf.Rad2Deg, up); Vector3 r0 = geri * ri, f0 = geri * fw, kok = transform.position; Vector3 D(float a) { return (r0 * (Mathf.Cos(a * UCAK_W) - 1) + f0 * Mathf.Sin(a * UCAK_W)) * UCAK_R * w; }
            for (int i = 0; i < 2; i++)
            {
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) continue;
                float f = t / UCAK_P + i * .5f, n = Mathf.Floor(f), u = f - n, v = Mathf.Clamp01((u - .58f) / .42f), s = Mathf.SmoothStep(0, 1, v), a0 = Mathf.Max(0, (n + .29f - i * .5f) * UCAK_P), a1 = (n + 1.29f - i * .5f) * UCAK_P;
                Vector3 o = ft.position - kok; Quaternion q = ft.rotation, d0 = Quaternion.AngleAxis((t - a0) * UCAK_W * Mathf.Rad2Deg, up), d1 = Quaternion.AngleAxis((t - a1) * UCAK_W * Mathf.Rad2Deg, up);
                Vector3 yer = Vector3.Lerp(d0 * o + D(a0), d1 * o + D(a1), s) - D(t) + kok + up * (.1f * Mathf.Sin(v * Mathf.PI));
                IK(th, kn, ft, Vector3.Lerp(ft.position, yer, w), fw + up * .2f); ft.rotation = Quaternion.Slerp(q, Quaternion.Slerp(d0, d1, s) * q, w);
            }
        }
        // Raket dimdik: el, raket kafası verilen yöne bakacak şekilde döner (kollar havadayken raket başın arkasında yatıyordu).
        void RaketDik(Transform el, Vector3 yon)
        {
            if (el == null || kafa == null) return; Vector3 d = kafa.position - el.position; if (d.sqrMagnitude < 1e-4f) return;
            el.rotation = Quaternion.FromToRotation(d, yon.normalized) * el.rotation;
        }
        // Canlı VS afişi (2026-11-06 ek tur fikir 1): afiş boşta pozunu (maç duruşu) örnekledikten hemen sonra çağrılır;
        // her zaman ayakta (bacak katmanı tam), id varsa kısa hareket (raket çevir, raket omuzda, kollar kavuşuk ya da Dolap'taki
        // sevinç). Yalnız yeni örneklenmiş poza uygulanır (Afis bunu sağlar): bacak katmanı leğeni yükseltir, iki kez üst üste binmez.
        public void AfisPoz(string id, float t, float w) { AynaAc(); AfisPozIc(id, t, w); AynaKapat(); }
        void AfisPozIc(string id, float t, float w)
        {
            if (anim == null) return;
            SevincPoz("dur", 0, 1, Ayar.reduce);
            if (id != null && w > .001f) { SevincPoz(id, t, w, Ayar.reduce); GovdeKoru(w); }
            GirmeKoru(); BilekAnatomi(); if (id != null && w > .001f) { RaketKoru(id, w); SevincEsya(id, t, w, Ayar.reduce); }
        }
        // Kök eğrisi (sıçrama m, dönüş °, öne eğilme °, burulma °, yana yatma °, uçak dairesi rad): yalnız id ve t'nin işlevi.
        // 2026-11-19: SevincPoz'dan ayrıldı ki baş için geriden (t − BAS_GECIKME) yeniden hesaplanabilsin.
        const float BAS_GECIKME = .08f, UCAK_R = .22f, UCAK_P = .46f, UCAK_W = 2.6f;
        static void KokEgri(string id, float t, bool rm, float salla, out float hop, out float don, out float egil, out float bur, out float yat, out float orbit)
        {
            hop = 0; don = 0; egil = 0; bur = 0; yat = 0; orbit = 0;
            switch (id)
            {
                case "kollar": hop = .06f * Mathf.Abs(Mathf.Sin(t * 7)); break;
                case "zafer":   // hazırlık (öne eğil) → sıçra (sırt geriye) → in → yumruk pompası (bkz. kollar bölümü)
                    if (t < Z_HAZIR) egil = 14 * Mathf.SmoothStep(0, 1, t / Z_HAZIR);
                    else if (t < Z_INIS) { float u = (t - Z_HAZIR) / (Z_INIS - Z_HAZIR); hop = .32f * Mathf.Sin(u * Mathf.PI); egil = Mathf.Lerp(14, -12, Mathf.SmoothStep(0, 1, u * 2.2f)); }
                    else if (t < Z_DONGU) { float u = (t - Z_INIS) / (Z_DONGU - Z_INIS); egil = Mathf.Lerp(-12, -5, u) + 6 * Mathf.Sin(u * Mathf.PI); }   // iniş: göğüs bir an öne yaylanır
                    else { float tl = t - Z_DONGU; hop = .07f * Mathf.Abs(Mathf.Sin(tl * Mathf.PI * Z_POMPA)); egil = -5 + 3 * Mathf.Sin(tl * Mathf.PI * Z_POMPA * 2); bur = 9 * Mathf.Sin(tl * Mathf.PI * Z_POMPA); }
                    if (rm) { egil = -5; bur = 0; }
                    break;
                case "zipla": hop = .22f * Mathf.Sin(Mathf.Clamp01(t / .6f) * Mathf.PI); don = 360 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .6f)); break;
                case "egil": egil = 32 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t % 2.4f) / .5f)); break;
                case "iyi_oyun": egil = 10 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .35f) / .4f)); break;
                case "of": egil = 12 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .25f)); break;   // uzun ralli kaybı: baş öne, kollar yerinde
                // Dinlenme (2026-11-13, Oyna afişi "yorulunca durabilirler"): giriş .5 sn, nefes 0,7 Hz (göğüs inip kalkar).
                // dinlen: eller dizlerin üstünde, gövde öne eğik soluklanma; bel: dik duruş, eller belde, omuzlar nefesle kalkar.
                case "ter": { float k = Zarf(t, .04f, .34f, .72f, 1.05f), a = rm ? .5f : Evre(t, .3f, .7f); egil = 6 * k; bur = Mathf.Lerp(6, -3, a) * k; yat = 3 * k; } break;   // sol omuz öne gelir, silerken açılır
                case "tel": { float k = Zarf(t, 0, .3f, .74f, 1.05f); egil = 8 * k; bur = -5 * k; } break;   // gövde rakete doğru hafif eğilir ve döner
                case "parmak_ucu": { float k = Zarf(t, 0, .2f, .85f, 1.05f); hop = .018f * Mathf.Abs(Mathf.Sin(t * 9.4f)) * k * salla; egil = 5 * k; } break;   // hazır duruşta parmak ucunda yaylanma
                case "cevir": { float k = Zarf(t, 0, .22f, .8f, 1.05f); egil = 4 * k; bur = -3 * k; } break;     // raketi parmaklarda çevirirken gövde hafif rakete
                case "tuy": { float k = Zarf(t, 0, .25f, 1.15f, 1.45f); egil = 5 * k; bur = 8 * k; } break;       // sol eldeki tüy topa dönük
                // 2026-12-14 kaybedince tepkiler (rakip kişiliği). Üçü de ter/tel gibi 1,05 sn'lik zarfla girer ve çıkar.
                case "raket_vur": { float k = Zarf(t, 0, .2f, .8f, 1.05f); egil = 9 * k; bur = -7 * k; } break;   // sinirli: gövde sol avuca döner
                case "bas_salla": { float k = Zarf(t, 0, .25f, .8f, 1.05f); egil = 4 * k; yat = 2 * k; } break;      // inanamaz: dik, eller belde
                case "nefes": { float k = Zarf(t, 0, .3f, .78f, 1.05f); egil = (24 + 2.5f * Mathf.Sin(t * 4.4f) * salla) * k; } break;   // eller dizde soluklanır
                case "dinlen": egil = 30 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .5f)) + 3 * Mathf.Sin(t * 4.4f) * salla; break;
                case "bel": egil = -3 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .5f)) - 2.5f * Mathf.Max(0, Mathf.Sin(t * 4.4f)) * salla; break;
                // danslar (omurga): salla = 0 (hareketi azalt) iken duruş sabit
                case "robot": egil = 4; bur = 16 * Mathf.Cos(RobotK(t) * Mathf.PI) * salla; break;
                case "tavuk": egil = 8 + 8 * Mathf.Max(0, Mathf.Sin(t * 12)) * salla; hop = .03f * Mathf.Abs(Mathf.Sin(t * 12)); break;   // gagalama
                case "twist": egil = 6; bur = 24 * Mathf.Sin(t * 9) * salla; break;
                case "dalga": yat = 8 * Mathf.Sin(t * 6) * salla; break;
                case "helikopter": egil = -4; hop = .05f * Mathf.Abs(Mathf.Sin(t * 8)); break;
                case "gitar": egil = 10 + 8 * Mathf.Max(0, Mathf.Sin(t * 10)) * salla; bur = -10; break;
                // 2026-11-19 (yasin: "kudurtucu animasyonlar da ekleyelim, eğlence dozu yüksek olmalı"): üç coşkulu dans.
                // fiskiye: bel altı kademede sağdan sola süpürür (her kademede küçük zıplama), 0,2 sn'de hızla geri döner.
                case "fiskiye":
                    { float c = t % 1.2f, a = c < 1 ? Kademe(c * 6) / 6 : 1 - Mathf.SmoothStep(0, 1, (c - 1) / .2f);
                      egil = 3; bur = (35 - 70 * a) * salla; hop = .025f * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 6)) * salla; } break;
                // ucak: kollar kanat, küçük bir daire çizerek koşar; gövde dönüşe yatar, adımlarda hafif seker.
                case "ucak": orbit = t * UCAK_W * salla; don = -orbit * Mathf.Rad2Deg; egil = 12; yat = -16 * salla; hop = .02f * Mathf.Abs(Mathf.Sin(t / UCAK_P * 2 * Mathf.PI)) * salla; break;
                // yildiz: art arda yıldız zıplaması (0,5 sn), tepede kollar V, inişte kapanır ve dizler yaylanır.
                case "yildiz": { float u = Mathf.Sin((t % YILDIZ_P) / YILDIZ_P * Mathf.PI); hop = .2f * u * salla; egil = -4 * u; } break;
                // 2026-11-20 (yasin: "daha zorbalayıcı ve karşı tarafı rahatsız edici dansları eklemeliyiz"): dört alay. Hepsi rakibe
                // dönük ve yerinde (kök dönmez): sayı arası kısa kesilse de poz okunur. Müstehcen işaret yok (mağaza yaş sınırı).
                case "aglak": egil = 6; yat = 7 * Mathf.Sin(t * 5) * salla; hop = .015f * Mathf.Abs(Mathf.Sin(t * 10)) * salla; break;   // yalancı ağlama: iki yana sallanır, hıçkırır
                case "kulak": egil = 14 + 4 * Mathf.Sin(t * 5) * salla; bur = 14; yat = -6; break;   // "duyamadım": sol kulak rakibe, gövde öne uzanır
                case "toz": egil = -5; bur = -8; break;                                               // omuzdan toz silker: çene yukarıda
                case "esne": egil = -8 - 3 * Mathf.Sin(t * 2.6f) * salla; yat = 4 * Mathf.Sin(t * 1.3f) * salla; break;   // esner: sırt geriye, ağır ağır
                // 2026-11-20: omuzlar kalçadan yarım, bir radyan geriden gelir (faz farkı): gövde tek parça sallanmaz, dalga gibi akar
                case "kivir": { float f = t * KIVIR_W; egil = 4; yat = 7 * Mathf.Sin(f - .5f) * salla; bur = 8 * Mathf.Sin(f - 1f) * salla; hop = .02f * Mathf.Abs(Mathf.Sin(f)); } break;
                case "disko": { float a = rm ? 1 : DiskoA(t - .05f); egil = Mathf.Lerp(6, -4, a); bur = Mathf.Lerp(12, -10, a); yat = 6 * (2 * a - 1); hop = .02f * Mathf.Abs(Mathf.Sin(t / DISKO_P * 2 * Mathf.PI)); } break;
                case "nanik": egil = 16 + 3 * Mathf.Sin(t * 8) * salla; yat = 7 * Mathf.Sin(t * 8) * salla; hop = .03f * Mathf.Abs(Mathf.Sin(t * 8)); break;   // rakibe eğilir, iki yana sallanır
                case "gelgel": { float c = rm ? .3f : GelC(t); egil = -5 - 2 * c; bur = 8; yat = 3; } break;              // geriye yaslanmış, sol omuz önde
                case "opucuk": { float a = rm ? 1 : OpA(t); egil = Mathf.Lerp(8, -6, a); bur = Mathf.Lerp(6, -10, a); } break;   // öperken eğilir, yollarken açılır
                case "cikcik": egil = -4; bur = 5; yat = 2 * Mathf.Sin(t * 9 - .9f) * salla; break;
                // 2026-12-17 Yılbaşı. Çan salla: gövde çanın ritmiyle iki yana hafifçe sallanır, sol omuz biraz önde (çan izleyiciye dönük).
                case "can_salla": egil = 3; bur = 5; yat = 5 * Mathf.Sin(t * 3) * salla; hop = .02f * Mathf.Abs(Mathf.Sin(t * 6)) * salla; break;
                // Kar topu: kar almak için belden ve dizden eğilir; kurarken sol omuz geri gider, atışta öne döner ve gövde atışın arkasına yatar.
                case "kar_topu":
                    { float e, k, a; KarEvre(rm ? KT_TUT : t % KTOP_P, out e, out k, out a);
                      egil = 30 * e - 5 * k + 10 * a; bur = -18 * k + 16 * a; } break;
                // Havai fişek: roketi fırlatırken hafif sıçrar, sonra göğe bakmak için sırt geriye yaslanır.
                case "fisek": { float c = rm ? .6f : t % FISEK_P, p = FisekPompa(c); hop = .05f * p * salla; egil = -5 - 4 * Evre(c, .2f, .45f) * salla; } break;
            }
        }
        const float YILDIZ_P = .5f;
        readonly Quaternion[] sevKayit = new Quaternion[8]; readonly Transform[] sevKem = new Transform[8];
        // Tek zincirin kendi ağırlığı: çözülen kemik, SevincPoz'un başında kaydedilen boşta dönüşüyle karışır (kayıt sırası: sevKem).
        void Kat(int i, Transform b, float k) { if (b != null && k < .999f) b.localRotation = Quaternion.Slerp(sevKayit[i], b.localRotation, k); }
        void SevincPoz(string id, float t, float w, bool rm)
        {
            if (kKol == null) ZincirKur(); if (kKol == null || w <= 0.001f) return;
            Transform SU = kKol[3], SE = kKol[4], SH = kKol[5], LU = kKol[0], LE = kKol[1], LH = kKol[2];
            Vector3 up = yaw.up, ri = yaw.right, fw = yaw.forward;
            float salla = rm ? 0 : 1;
            // 2026-11-19 (yasin: "sevinçlerde animasyon kalitesini artıralım, odun gibi hareket etmesin"): yumuşak giriş ve canlılık
            // katmanı. (1) Ağırlık smoothstep'le girer (doğrusal girişte kollar bir anda kalkıyordu). (2) Omurga eğilmesi tek göğüs
            // kemiği yerine bel ve göğüs arasında paylaşılır (%40 / %60): gövde kırık değil kavisli eğilir. (3) Baş geriden gelir
            // (follow-through): kök eğrisi 0,08 sn geriden de hesaplanır, fark başa ters yönde verilir; sıçrayışta baş hafif
            // gecikir, dönüşte bakış arkada kalır. (4) Sıçrayıştan inişte dizler kısa bir an yaylanır (iniş sönümü). Hepsi poz
            // fonksiyonu: saklı durum yok, Dolap önizlemesi ve maç aynı kareyi verir. Hareketi azaltta (salla = 0) hiçbiri.
            float we = w * w * (3 - 2 * w); w = we;
            float hop, don, egil, bur, yat, orbit; KokEgri(id, t, rm, salla, out hop, out don, out egil, out bur, out yat, out orbit);
            float hopG, donG, egilG, burG, yatG, orbitG; KokEgri(id, Mathf.Max(0, t - BAS_GECIKME), rm, salla, out hopG, out donG, out egilG, out burG, out yatG, out orbitG);
            if (orbit != 0 && salla > 0) transform.position += (ri * (Mathf.Cos(orbit) - 1) + fw * Mathf.Sin(orbit)) * UCAK_R * w;   // uçak: küçük daire
            transform.position += up * hop * w * salla;
            if (don != 0 && salla > 0)
            {
                yaw.localRotation = Quaternion.AngleAxis(don, Vector3.up) * yaw.localRotation;
                // 2026-12-17 (yasin: "hareketlerde içten geçmeler var, mesela uçak hareketinde"): eksenler dönüşten ÖNCE okunuyordu.
                // Gövde dönerken kol hedefleri, omurga eğimi ve diz yönü dünyada sabit kalıyordu: uçakta 180°'de sağ kol göğsün
                // içinden sol yana uzanıyor, dizler arkaya bükülüyor, yana yatma öne-arkaya dönüyordu; zıplada V kolları başın
                // içinden geçiyordu. Dönüşten sonra eksenler yeniden okunur (SmacHareket'teki gibi). Daire (orbit) dönüşten önceki
                // eksende kalır: koşu yolu dünyada çizilir.
                up = yaw.up; ri = yaw.right; fw = yaw.forward;
            }
            // Bacak katmanı (2026-11-06, öneri artifact'i "sevinç" YAP; yasin: "maç sonundaki sevinç kısmı sorunlu"): kollar
            // boşta pozunun (maç duruşu, dizler bükük) üstüne kalkıyordu, her sevinç "çömelmiş teslim" gibi okunuyordu.
            // Leğen, iki bacağın da %97 boyuna erişeceği kadar dikey kalkar; ayaklar yerinde kalır (iki kemik IK, diz öne).
            // Zaferde hazırlık çömelmesi ve inişte dizden yaylanma bu katmanın ağırlığıyla verilir.
            float inis = hop < .04f ? Mathf.Clamp01((hopG - hop) * 10) * salla : 0;   // sıçrayıştan inerken dizler bir an yaylanır
            SevincBacak(SevincDik(id, t, rm) * (1 - .22f * inis) * w, fw, KalcaKay(id, t, rm) * w);
            if (orbit != 0 && salla > 0) UcakAdim(t, w, ri, fw, up);
            // kayıt (yerel dönüşler): IK tam ağırlıkla çözülür, sonra kayıtla harmanlanır
            var kem = sevKem; kem[0] = SU; kem[1] = SE; kem[2] = LU; kem[3] = LE; kem[4] = kOmurga.Count > 0 ? kOmurga[0] : null; kem[5] = SH; kem[6] = kOmurga.Count > 1 ? kOmurga[1] : null; kem[7] = kHead;   // kare başı ayırma yok; el: RaketDik ağırlıkla karışsın
            for (int i = 0; i < kem.Length; i++) if (kem[i] != null) sevKayit[i] = kem[i].localRotation;
            if ((egil != 0 || bur != 0 || yat != 0) && kOmurga.Count > 0)
            {   // bel %40, göğüs %60 (tek kemik varsa hepsi göğüste): kavisli eğilme
                float pay = kOmurga.Count > 1 ? .4f : 0;
                if (pay > 0) { var bl = kOmurga[1]; bl.rotation = Quaternion.AngleAxis(bur * pay, up) * Quaternion.AngleAxis(egil * pay, ri) * Quaternion.AngleAxis(yat * pay, fw) * bl.rotation; }
                var sp = kOmurga[0]; float q = 1 - pay; sp.rotation = Quaternion.AngleAxis(bur * q, up) * Quaternion.AngleAxis(egil * q, ri) * Quaternion.AngleAxis(yat * q, fw) * sp.rotation;
            }
            float L = SU != null && SE != null && SH != null ? (SE.position - SU.position).magnitude + (SH.position - SE.position).magnitude : .5f;
            Vector3 sR = SU != null ? SU.position : Vector3.zero, sL = LU != null ? LU.position : Vector3.zero;
            float s = Mathf.Sin(t * 14) * salla;
            switch (id)
            {
                case "yumruk":   // raketli el yukarı itilir (iki kez), sol yumruk göğüste
                    IK(SU, SE, SH, sR + up * L * (.78f + .1f * Mathf.Max(0, s)) + ri * L * .12f + fw * L * .18f, ri - fw * .4f);
                    IK(LU, LE, LH, sL + fw * L * .4f - up * L * .25f + ri * L * .3f, -up - ri * .3f); RaketDik(SH, up + ri * .3f + fw * .1f); break;
                case "zafer":
                    {   // hazırlıkta kollar aşağı-geri (raket kalça yanında), sıçrayışta ikisi birden yukarı fırlar (raket dimdik),
                        // sonra raket havada kalırken sol yumruk ve raket karşılıklı pompalanır (iki vuruş/sn).
                        Vector3 rAlt = sR - up * L * .55f + ri * L * .42f - fw * L * .08f, lAlt = sL - up * L * .55f - ri * L * .42f - fw * L * .08f;
                        Vector3 rUst = sR + up * L * .93f + ri * L * .3f + fw * L * .04f, lUst = sL + up * L * .93f - ri * L * .3f + fw * L * .06f;
                        Vector3 rH, lH;
                        if (rm) { rH = rUst; lH = lUst; }
                        else if (t < Z_HAZIR) { float a = Mathf.SmoothStep(0, 1, t / Z_HAZIR); rH = Vector3.Lerp(sR + up * L * .1f + ri * L * .3f + fw * L * .2f, rAlt, a); lH = Vector3.Lerp(sL + up * L * .1f - ri * L * .3f + fw * L * .2f, lAlt, a); }
                        else if (t < Z_DONGU)
                        {   // eller yukarı önden yay çizerek çıkar: düz yol omzun dibinden geçiyordu, dirsek tek karede ters dönüyordu
                            float a = Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - Z_HAZIR) / .2f)); Vector3 yay = (fw * .5f) * L * Mathf.Sin(a * Mathf.PI);
                            rH = Vector3.Lerp(rAlt, rUst, a) + yay + ri * L * .15f * Mathf.Sin(a * Mathf.PI); lH = Vector3.Lerp(lAlt, lUst, a) + yay - ri * L * .15f * Mathf.Sin(a * Mathf.PI);
                        }
                        else
                        {
                            float p = Mathf.Sin((t - Z_DONGU) * Mathf.PI * 2 * Z_POMPA * .5f);
                            rH = sR + up * L * (.78f + .17f * Mathf.Max(0, p)) + ri * L * .26f + fw * L * .06f;
                            lH = sL + up * L * (.5f + .38f * Mathf.Max(0, -p)) - ri * L * .3f + fw * L * (.22f - .14f * Mathf.Max(0, -p));
                            float gir = Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - Z_DONGU) / .22f)); rH = Vector3.Lerp(rUst, rH, gir); lH = Vector3.Lerp(lUst, lH, gir);   // kollar yukarıdan pompaya akar (sol el tek karede iniyordu)
                        }
                        IK(SU, SE, SH, rH, ri - fw * .3f); IK(LU, LE, LH, lH, -ri - fw * .3f);
                        // 2026-12-28 (yasin: "Akıcılık animasyonlarda …"): raket t = Z_HAZIR karesinde klipteki yönünden dikine tek karede dönüyordu (kafa 1,4 m atlıyordu).
                        float rk = rm ? 1 : Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - Z_HAZIR * .6f) / .2f)); if (rk > 0 && kafa != null && SH != null) RaketDik(SH, Vector3.Slerp((kafa.position - SH.position).normalized, (up + ri * .12f).normalized, rk));
                    } break;
                case "kollar": case "zipla":   // iki kol tam açık V (2026-11-06: eller başın yanında kalıyordu; hedef kol boyunun %96'sı yukarı)
                    IK(SU, SE, SH, sR + up * L * .9f + ri * L * .34f + fw * L * .06f, ri - fw * .3f);
                    IK(LU, LE, LH, sL + up * L * .9f - ri * L * .34f + fw * L * .06f, -ri - fw * .3f);
                    RaketDik(SH, up + ri * .15f); break;
                case "el_salla": case "selam":   // sol el yukarıda sallanır, raket yanda; selam: raket de hafif kalkar
                    IK(LU, LE, LH, sL + up * L * .8f - ri * L * (.3f + .16f * Mathf.Sin(t * 10) * salla) + fw * L * .12f, -ri - fw * .3f);
                    if (id == "selam") { IK(SU, SE, SH, sR + up * L * .55f + ri * L * .45f + fw * L * .15f, ri - fw * .3f); RaketDik(SH, up * .8f + ri * .6f + fw * .1f); } break;
                case "alkis":   // sol el raketin teline vurur (göğüs önünde)
                    { Vector3 orta = (sR + sL) * .5f + fw * L * .62f - up * L * .22f; float ac = L * (.2f + .1f * (1 + s) * .5f);   // 2026-12-28: eller birbirinin içine giriyordu
                      IK(SU, SE, SH, orta + ri * ac, -up + ri); IK(LU, LE, LH, orta - ri * ac, -up - ri); RaketDik(SH, up * .75f + fw * .5f + ri * .3f); } break;
                case "egil":     // reverans: raketli kol göğse, sol kol yanda
                    IK(SU, SE, SH, (sR + sL) * .5f + fw * L * .36f - up * L * .15f, -up + ri);
                    RaketDik(SH, -ri * .8f + up * .12f + fw * .5f); break;   // 2026-12-28: raket göğsün önünde yatık, yüzü kesmez
                case "raket_cevir":   // afiş: raket göğüs önünde, bilek etrafında bir tur döner (0,9 sn), sonra dik
                    IK(SU, SE, SH, sR + fw * L * .55f + ri * L * .22f - up * L * .05f, ri - up * .5f);
                    RaketDik(SH, Quaternion.AngleAxis(rm ? 0 : 360 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .9f)), fw) * (up + ri * .2f)); break;
                case "omuz":          // afiş (Smaşçı): raket omuzda, kafası geride
                    IK(SU, SE, SH, sR + up * L * .12f + fw * L * .18f + ri * L * .04f, ri - fw * .2f - up * .4f);
                    RaketDik(SH, up * .6f - fw + ri * .15f); break;
                case "kavus":         // afiş (Duvar): kollar göğüste kavuşuk, raket aşağı
                    { Vector3 g = (sR + sL) * .5f + fw * L * .32f - up * L * .3f;
                      IK(SU, SE, SH, g - ri * L * .1f, -up + fw * .2f); IK(LU, LE, LH, g + ri * L * .1f + up * L * .04f, -up + fw * .2f); } break;
                case "robot":   // dirsekler dik açıda: bir el yukarı, öbürü aşağı; her vuruşta kesik kesik yer değişir
                    // 2026-12-28 (yasin: "Sadece tavuk değil tümü incelenmeli"): el dirseğin içinden düz geçiyor, ön kol tek karede 79° dönüyordu. Artık üst kol yana
                    // sabit, ön kol dirsekten 150°'lik yay çizer (kukla kolu): .16 sn'de geçer, .16 sn bekler. Kesik kalır, atlamaz.
                    { float k = rm ? 1 : 1 - 2 * Mathf.PingPong(RobotK(t), 1), la = SU != null && SE != null ? (SE.position - SU.position).magnitude : L * .5f, lb = L - la;
                      for (int y = 0; y < 2; y++)
                      {
                          float a = (y == 0 ? k : -k) * 75 * Mathf.Deg2Rad; Vector3 om = y == 0 ? sR : sL, di = om + (y == 0 ? ri : -ri) * la * .98f + fw * la * .15f, el = di + (up * Mathf.Sin(a) + fw * Mathf.Cos(a)) * lb;
                          IK(y == 0 ? SU : LU, y == 0 ? SE : LE, y == 0 ? SH : LH, el, di - (om + el) * .5f);
                      }
                      RaketDik(SH, Vector3.Slerp((fw + ri * .35f + up * .1f).normalized, up, (k + 1) * .5f)); } break;
                case "tavuk":   // eller koltuk altında, dirsekler kanat gibi çırpar
                    { float f = Mathf.Sin(t * 12) * salla;
                      IK(SU, SE, SH, sR + fw * L * .22f - up * L * .2f + ri * L * .1f, ri + up * (.1f + .7f * f) - fw * .2f);
                      IK(LU, LE, LH, sL + fw * L * .34f - up * L * .22f - ri * L * .2f, -ri + up * (.1f + .7f * f) - fw * .2f);
                      RaketDik(SH, fw - up * .25f); } break;   // 2026-12-28: raket önde. Eski yön (yana) ön kolun tam tersiydi, bilek sınırı her çırpışta raketi 180° atlatıyordu
                case "twist":   // bel sağa sola burulurken bükük kollar ters yöne gider
                    { float q = Mathf.Sin(t * 9) * salla;
                      IK(SU, SE, SH, sR + fw * L * (.35f + .25f * q) - up * L * .45f + ri * L * .25f, ri - fw * .5f);
                      IK(LU, LE, LH, sL + fw * L * (.35f - .25f * q) - up * L * .45f - ri * L * .25f, -ri - fw * .5f);
                      RaketDik(SH, up + fw * .4f); } break;
                case "dalga":   // kollar yana açık; dalga raketli elden sol ele geçer (faz farkı)
                    { float hr = Mathf.Sin(t * 6) * salla, hl = Mathf.Sin(t * 6 - 1.6f) * salla;
                      IK(SU, SE, SH, sR + ri * L * .85f + up * L * .35f * hr + fw * L * .1f, ri * .3f - up * hr - fw * .3f);
                      IK(LU, LE, LH, sL - ri * L * .85f + up * L * .35f * hl + fw * L * .1f, -ri * .3f - up * hl - fw * .3f);
                      RaketDik(SH, ri + up * hr * .6f); } break;
                case "helikopter":   // raket başın üstünde yatay döner (saniyede iki tur), sol el belde
                    // 2026-12-28: raket yatay dönerken bilek insan sınırını aşıyor, saniyede dört kez 180° atlıyordu; sap başa giriyordu. Kement gibi: el başın
                    // üstünde küçük daire çizer, raket onunla birlikte açık bir koni döner.
                    { Vector3 da = rm ? Vector3.zero : Quaternion.AngleAxis(t * 720, up) * ri;
                      IK(SU, SE, SH, sR + up * L * .86f + ri * L * .22f + fw * L * .06f + da * L * .2f, ri - fw * .3f);
                      IK(LU, LE, LH, sL - up * L * .66f - ri * L * .38f + fw * L * .06f, -ri - fw * .6f);
                      RaketDik(SH, up); RaketDik(SH, up * 1.5f + da + ri * .15f); } break;
                case "gitar":   // raket gitar: sap sağ kalçada, kafası sol omza doğru; sol el "perdede" gidip gelir, baş ritimle öne
                    { Vector3 nd = (-ri * .9f + up * .5f + fw * .2f).normalized;
                      IK(SU, SE, SH, sR - up * L * .56f + fw * L * .36f + ri * L * .1f, ri - fw * .5f);   // el uyluğun üstünde (2026-12-28: içindeydi)
                      RaketDik(SH, nd);
                      if (SH != null) IK(LU, LE, LH, SH.position + nd * L * (.5f + .12f * Mathf.Sin(t * 5) * salla) + fw * L * .05f, -ri - up * .5f); } break;
                case "dinlen":   // avuçlar dizin hemen üstünde (uyluk), raket sağ elde ucu yere dönük
                    { float a = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .5f)); if (rm) a = 1;
                      var kR = sR + fw * L * .45f - up * L * .86f + ri * L * .02f; var kL = sL + fw * L * .45f - up * L * .86f - ri * L * .02f;   // omuz ve kol boyuna göre: her tipte (tombul/uzun) aynı yere
                      IK(SU, SE, SH, Vector3.Lerp(SH != null ? SH.position : kR, kR, a), ri * .6f + up * .2f - fw * .4f);
                      IK(LU, LE, LH, Vector3.Lerp(LH != null ? LH.position : kL, kL, a), -ri * .6f + up * .2f - fw * .4f);
                      RaketDik(SH, Vector3.Slerp(up, -up * .7f + fw * .5f + ri * .2f, a)); } break;
                case "bel":      // eller kalçada, dirsekler dışa; raket sapı elde, kafası aşağı-arkaya
                    { float a = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .5f)); if (rm) a = 1;
                      var hR = sR - up * L * .62f + ri * L * .14f - fw * L * .04f; var hL = sL - up * L * .62f - ri * L * .14f - fw * L * .04f;
                      IK(SU, SE, SH, Vector3.Lerp(SH != null ? SH.position : hR, hR, a), ri - fw * .5f);
                      IK(LU, LE, LH, Vector3.Lerp(LH != null ? LH.position : hL, hL, a), -ri - fw * .5f);
                      RaketDik(SH, Vector3.Slerp(up, -up - fw * .4f + ri * .3f, a)); } break;
                case "ter":      // sol ön kol alından geçer (sağdan sola siler); raket yana iner
                    // 2026-11-19 (yasin: "kalas gibi... anatomik olarak akıcı"): yalnız kol oynuyor, poz 0,15 sn'de doğrusal giriyordu.
                    // Şimdi evreli: raketli kol önce gevşer (kR), sol kol dirsekten kalkar (kL), baş öne eğilip ön kola doğru döner
                    // (el sola giderken baş sağa: alın kolun altından kayar), bilek geriden gelir, kol inerken gövde geri açılır.
                    // Kollar tam çözülüp boşta pozuyla DÖNÜŞ uzayında karışır (Kat): el düz çizgide değil yay çizerek kalkar.
                    // r198/r200 notları geçerli: hedef baş kemiğine göre alın; raket −up·0,2'den fazla inmez (zemin).
                    { float kL = Zarf(t, 0, .2f, .84f, 1.05f), kR = Zarf(t, 0, .28f, .66f, 1f), a = rm ? .5f : Evre(t, .3f, .7f);
                      // r203: çıkışta kol dönüş karışımıyla yana açılarak iniyordu (el sallar gibi). El artık hedefle taşınır: göğüs
                      // önünden kalkar, sildikten sonra yüzün önünden göğse iner; karışım yalnız en başta ve en sonda.
                      float in_ = (1 - Evre(t, .04f, .32f)) + Evre(t, .68f, .98f);
                      Vector3 alin = (sR + sL) * .5f + up * L * .4f + fw * L * .3f;
                      if (kHead != null)
                      { Quaternion hq = Quaternion.AngleAxis(Mathf.Lerp(-8, 12, a) * kL * w, up) * Quaternion.AngleAxis(10 * kL * w, ri) * Quaternion.AngleAxis(4 * kL * w, fw);
                        kHead.rotation = hq * kHead.rotation; alin = kHead.position + hq * (up * L * .75f + fw * L * .55f); }
                      IK(SU, SE, SH, sR + ri * L * .25f - up * L * .6f + fw * L * (.2f + .04f * Mathf.Sin(t * 5) * salla), ri - fw * .3f); RaketDik(SH, fw * .85f - up * .2f + ri * .25f);
                      IK(LU, LE, LH, alin + ri * L * (.28f - .56f * a) + up * L * .04f * Mathf.Sin(a * Mathf.PI) - (up * L * .95f + fw * L * .1f) * in_, -ri * .7f + fw * .5f + up * .25f * (1 - in_));
                      if (LH != null) LH.rotation = Quaternion.AngleAxis(-20 * Mathf.Sin(a * Mathf.PI) * kL * w * salla, fw) * LH.rotation;   // bilek geriden gelir
                      Kat(0, SU, kR); Kat(1, SE, kR); Kat(5, SH, kR); Kat(2, LU, kL); Kat(3, LE, kL); } break;
                case "tel":      // raket gövdenin önünde çapraz, kafası sol omzun önünde; sol elin parmakları telleri iki kez tarar
                    // 2026-11-19: 13 rad/sn titreme yerine iki yumuşak tarama; raket kendi ekseninde hafif döner (bakıyor), baş
                    // tellere eğilir. r198 notu geçerli: sol elin hedefi gerçek kafa konumundan (model oranı değişse de el telde).
                    { float k = Zarf(t, 0, .3f, .74f, 1.05f), p = rm ? .25f : Mathf.Clamp01((t - .3f) / .44f);
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-14 * k * w, up) * Quaternion.AngleAxis(18 * k * w, ri) * kHead.rotation;
                      IK(SU, SE, SH, sR + fw * L * .45f - up * L * .55f + ri * L * .15f, ri - up * .5f);
                      if (SH != null && kafa != null)
                      { // r204: kafa yüz hizasındaydı, önden bakınca el yüze dokunuyor gibi okunuyordu. Kafa sol omzun önüne ve dışına indi
                        // (raket boyu ≈ 1,6 kol; kafa merkezi elden ≈ 1,3 kol), el çemberin altına değil tellerin üstüne gider.
                        Vector3 nd = (sL + up * L * .2f + fw * L * .5f - ri * L * .25f - SH.position).normalized; RaketDik(SH, nd);
                        SH.rotation = Quaternion.AngleAxis(9 * Mathf.Sin(p * Mathf.PI * 2) * salla, nd) * SH.rotation;
                        Vector3 yan = Vector3.Cross(nd, fw).normalized;
                        IK(LU, LE, LH, Vector3.Lerp(SH.position, kafa.position, .88f + .12f * (.5f - .5f * Mathf.Cos(p * Mathf.PI * 4))) + yan * L * .05f * Mathf.Sin(p * Mathf.PI * 2) * salla - fw * L * .04f, -ri - up * .5f); }
                      Kat(0, SU, k); Kat(1, SE, k); Kat(5, SH, k); Kat(2, LU, k); Kat(3, LE, k); } break;
                case "parmak_ucu":   // karşılayan hazır: raket önde göğüs hizasında yukarı, sol el dengede önde; baş rakipte (Bakis)
                    { float k = Zarf(t, 0, .2f, .85f, 1.05f);
                      IK(SU, SE, SH, sR + fw * L * .55f + ri * L * .14f - up * L * .12f, ri - up * .5f); RaketDik(SH, up * .75f + fw * .55f + ri * .05f);
                      IK(LU, LE, LH, sL + fw * L * .5f - up * L * .3f - ri * L * .08f, -ri - up * .5f);
                      Kat(0, SU, k); Kat(1, SE, k); Kat(5, SH, k); Kat(2, LU, k); Kat(3, LE, k); } break;
                case "cevir":   // raket bel önünde, sap parmaklarda iki tur döner (sayı arası tik); baş rakete bakar
                    { float k = Zarf(t, 0, .22f, .8f, 1.05f), a = rm ? 0 : 720 * Evre(t, .2f, .78f);
                      IK(SU, SE, SH, sR + fw * L * .64f + ri * L * .08f - up * L * .42f, ri - up * .5f);   // el karnın önünde (Tüycük'ün yumurta gövdesinde .5 yüzeye değiyordu)
                      Vector3 sd = (fw * .9f + up * .45f - ri * .2f).normalized; RaketDik(SH, sd);
                      if (SH != null) SH.rotation = Quaternion.AngleAxis(a, sd) * SH.rotation;
                      IK(LU, LE, LH, sL + fw * L * .35f - up * L * .55f - ri * L * .14f, -ri - fw * .2f);   // uyluğun dışında (güçlü tipte .25 önde uyluğa giriyordu)
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(16 * k * w, ri) * kHead.rotation;
                      Kat(0, SU, k); Kat(1, SE, k); Kat(5, SH, k); Kat(2, LU, k); Kat(3, LE, k); } break;
                case "tuy":   // servis öncesi: sol el tüy topu göğüs önüne kaldırır, iki kez çevirip tüylere bakar; raketli kol gevşek yanda
                    { float k = Zarf(t, 0, .25f, 1.15f, 1.45f), c = rm ? 0 : Mathf.Sin(Evre(t, .3f, 1.1f) * Mathf.PI * 2);
                      // top göğsün altında ve önde: iri başlı maskotlarda göğüs hizası çenenin içinde kalıyordu (ölçüm 5-7 cm); baş eğilip bakar
                      float hb = BasR(); Vector3 el = sL + fw * L * .7f - up * L * .12f + ri * L * .25f; if (hb > 0 && kHead != null) { Vector3 dd = el - kHead.position; float dm = dd.magnitude; if (dm < hb * 1.25f) el = kHead.position + dd / Mathf.Max(1e-4f, dm) * hb * 1.25f; }
                      IK(LU, LE, LH, el, -ri - up * .6f);
                      if (LH != null) LH.rotation = Quaternion.AngleAxis(38 * c * k * w, fw) * LH.rotation;
                      IK(SU, SE, SH, sR + ri * L * .26f - up * L * .6f + fw * L * .14f, ri - fw * .2f); RaketDik(SH, fw * .6f - up * .35f + ri * .55f);   // raket uyluğun dışına
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-12 * k * w, up) * Quaternion.AngleAxis(18 * k * w, ri) * kHead.rotation;
                      Kat(0, SU, k); Kat(1, SE, k); Kat(5, SH, k); Kat(2, LU, k); Kat(3, LE, k); } break;
                case "fiskiye":   // sol el başın arkasında, raketli kol öne uzanır, raket ufka paralel (fıskiyenin borusu)
                    IK(SU, SE, SH, sR + fw * L * .85f + ri * L * .2f + up * L * .12f, ri - up * .4f);
                    if (kHead != null) IK(LU, LE, LH, BasYuz(-ri * .8f - fw * .4f + up * .25f, kHead.position + up * L * .15f - fw * L * .22f - ri * L * .05f), -ri + up * .6f);   // 2026-12-28: iri başta el yüzün içindeydi
                    RaketDik(SH, fw + ri * .15f); break;
                case "ucak":   // kollar kanat gibi yana açık, dönüşe göre biri hafif yukarı biri aşağı
                    { float k = .12f * Mathf.Sin(t * 5) * salla;
                      IK(SU, SE, SH, sR + ri * L * .95f + up * L * (.08f + k) - fw * L * .05f, -up - fw * .3f);
                      IK(LU, LE, LH, sL - ri * L * .95f + up * L * (.08f - k) - fw * L * .05f, -up - fw * .3f);
                      RaketDik(SH, ri + up * .05f); } break;
                case "yildiz":   // tepede kollar V (raket dimdik), inişte yanlara kapanır
                    { float u = rm ? 1 : Mathf.Sin((t % YILDIZ_P) / YILDIZ_P * Mathf.PI);
                      float yk = Mathf.Lerp(-56, 68, u) * Mathf.Deg2Rad, yy = Mathf.Cos(yk) * .94f, yd = Mathf.Sin(yk) * .94f;   // kollar açık, omuzdan yay çizer: düz yolda dirsek iki kat bükülüp savruluyordu
                      IK(SU, SE, SH, sR + (up * yd + ri * yy + fw * .08f) * L, ri - fw * .3f - up * .2f);
                      IK(LU, LE, LH, sL + (up * yd - ri * yy + fw * .08f) * L, -ri - fw * .3f - up * .2f);
                      RaketDik(SH, Vector3.Slerp((ri * .8f - up * .25f + fw * .35f).normalized, (up + ri * .15f).normalized, u)); } break;   // 2026-12-28: inişte raket dimdik aşağı bakıp zemine giriyordu
                case "aglak":   // iki yumruk gözlerin önünde küçük daireler çizer (gözyaşı siler); raket yukarı-dışa, yüzü kesmez
                    { Vector3 g = kHead != null ? kHead.position + up * L * .38f + fw * L * .5f : (sR + sL) * .5f + up * L * .45f + fw * L * .3f;
                      float c = Mathf.Sin(t * 12) * salla, d = Mathf.Cos(t * 12) * salla;
                      IK(SU, SE, SH, g + ri * L * (.15f + .04f * c) + up * L * .03f * d, ri - up * .3f);
                      IK(LU, LE, LH, g - ri * L * (.15f + .04f * c) - up * L * .03f * d, -ri - up * .3f);
                      RaketDik(SH, up + ri * .6f); } break;
                case "kulak":   // sol el kulağın arkasında kepçe, baş sağa döner (sol kulak rakibe); raket kalçada, kafası aşağı-arkaya
                    if (kHead != null)
                    { kHead.rotation = Quaternion.AngleAxis(28 * w, up) * kHead.rotation;
                      IK(LU, LE, LH, kHead.position + up * L * .35f - ri * L * .42f + fw * L * .05f, -ri + up * .3f - fw * .3f); }
                    IK(SU, SE, SH, sR + ri * L * .3f - up * L * .52f + fw * L * .18f, ri - fw * .3f);
                    RaketDik(SH, fw * .7f + ri * .6f - up * .08f); break;   // 2026-12-28: raket 43 cm zemine giriyordu, şimdi yanda ufka paralel
                case "vitrin":   // Dolap duruşu: iki kol gevşek yanda, raket sağ elde kafası dışa ve hafif öne açık; yüzü, formayı ve beli örtmez
                    // r875: raket dimdik aşağı bakınca kafası yere değiyordu. Ön kol öne-dışa iner (dirsek hafif bükük, arkada), raket ön
                    // kolun doğrultusunda biraz yukarı kalkık: bilek yalnız doğal tutuş açısında (BilekAnatomi yine sınırlar).
                    IK(SU, SE, SH, sR - up * L * .55f + ri * L * .3f + fw * L * .28f, ri * .6f - fw * .5f);
                    IK(LU, LE, LH, sL - up * L * .68f - ri * L * .14f + fw * L * .06f, -ri - fw * .5f);
                    RaketDik(SH, fw * .55f + ri * .55f - up * .25f); break;
                case "toz":     // sol el sağ omzun üstünü dışa doğru süpürür (hızlı gidiş, yavaş dönüş); raket yanda, yere değmez
                    { float p = rm ? .5f : (t * 2.2f) % 1, a = p < .35f ? Mathf.SmoothStep(0, 1, p / .35f) : 1 - Mathf.SmoothStep(0, 1, (p - .35f) / .65f);
                      IK(LU, LE, LH, sR + up * L * .18f + fw * L * .32f + ri * L * (-.12f + .26f * a), -ri - up * .5f + fw * .3f);
                      IK(SU, SE, SH, sR + ri * L * .25f - up * L * .6f + fw * L * .2f, ri - fw * .3f);
                      RaketDik(SH, fw * .85f - up * .2f + ri * .25f); } break;
                case "esne":    // sol el açık ağzı pat pat kapatır, raketli kol yukarı gerinir; baş geriye
                    { Vector3 agiz = kHead != null ? kHead.position + up * L * .2f + fw * L * .5f : (sR + sL) * .5f + up * L * .3f + fw * L * .3f;
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-14 * w, ri) * kHead.rotation;
                      IK(LU, LE, LH, agiz + fw * L * (.04f + .05f * Mathf.Max(0, Mathf.Sin(t * 9)) * salla), -ri - up * .4f);
                      IK(SU, SE, SH, sR + up * L * .85f + ri * L * .4f - fw * L * .1f, ri - fw * .3f);
                      RaketDik(SH, up + ri * .5f - fw * .2f); } break;
                case "kivir":   // yumruklar göğüs önünde birbirinin çevresinde döner (çark), çark kalçayı geriden izler; baş en son gelir
                    { float f = t * KIVIR_W, c = Mathf.Cos(t * 10) * salla, d = Mathf.Sin(t * 10) * salla;
                      float iri = BasR() > 0 ? Mathf.Clamp01((BasR() / L - .45f) * 4) : 1; Vector3 g = (sR + sL) * .5f + fw * L * (.66f + .1f * iri) - up * L * (.2f + .2f * iri) + ri * L * .1f * Mathf.Sin(f - .8f) * salla, cark = (up * c + fw * d) * L * .1f;
                      IK(SU, SE, SH, g + ri * L * .24f + cark, ri * .4f - up);   // 2026-12-28: yumruklar ve sap başın dışında döner
                      IK(LU, LE, LH, g - ri * L * .2f - cark, -ri - up * .6f);
                      RaketDik(SH, up * (.95f + .1f * c) + ri * (.8f - .2f * iri) + fw * (.4f + .8f * iri));
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(6 * Mathf.Sin(f - 1.4f) * salla * w, fw) * kHead.rotation; } break;
                case "disko":   // sol el sağ alttan sol üste yay çizerek işaret eder, kalça ters yana çıkar, baş eli geriden izler; raketli el belde
                    { float a = rm ? 1 : DiskoA(t), ag = rm ? 1 : DiskoA(t - BAS_GECIKME);
                      Vector3 yon = Vector3.Slerp((-up * .45f + ri * .55f + fw * .5f).normalized, (up * .85f - ri * .5f + fw * .12f).normalized, a);
                      IK(LU, LE, LH, sL + yon * L * .95f, -ri - up * .3f - fw * .3f);
                      IK(SU, SE, SH, sR - up * L * .5f + ri * L * .34f + fw * L * .14f, ri - fw * .6f);
                      RaketDik(SH, ri * .75f - up * .05f + fw * .6f);   // 2026-12-28: raket arkada zemine giriyordu
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(Mathf.Lerp(16, -20, ag) * w, up) * Quaternion.AngleAxis(Mathf.Lerp(10, -12, ag) * w, ri) * kHead.rotation; } break;
                case "nanik":   // iki el kulak hizasında açık, sırayla çırpar; baş iki yana yatar, çene rakibe kalkık; dil dışarıda (MimikPoz)
                    if (kHead != null)
                    { float f = t * 8, c = Mathf.Sin(t * 16) * salla;
                      kHead.rotation = Quaternion.AngleAxis(10 * Mathf.Sin(f - .6f) * salla * w, fw) * Quaternion.AngleAxis(-8 * w, ri) * kHead.rotation;
                      // r215: el baş kemiğine göre konunca maskotların iri kafasına giriyor, parmaklar yüzden çıkıyordu. Eller baş
                      // küresinin (mimik çerçevesi: merkez ve yarıçap) dışında, kulak hizasında durur.
                      float hr = BasR(); Vector3 g = hr > 0 ? mimik.kok.position - up * hr * .2f + fw * hr * .25f : kHead.position + up * L * .24f + fw * L * .12f;
                      float ac = hr > 0 ? Mathf.Max(L * .44f, hr * 1.32f) : L * .46f;
                      IK(SU, SE, SH, g + ri * ac + up * L * .05f * c, ri - fw * .25f + up * .1f);
                      IK(LU, LE, LH, g - ri * ac - up * L * .05f * c, -ri - fw * .25f + up * .1f);
                      RaketDik(SH, up * (1.1f + .2f * c) + ri * .1f + fw * .6f); } break;   // 2026-12-28: raket yana yatınca el bilekte 149° burkuluyordu
                case "gelgel":  // sol kol rakibe uzanır, ön kol kendine çağırır (yay); çene her çağrıda kalkar; raket omuzda
                    { float c = rm ? .3f : GelC(t), cg = rm ? .3f : GelC(t - BAS_GECIKME);
                      Vector3 yon = Vector3.Slerp((fw + up * .05f - ri * .08f).normalized, (fw * .55f + up * .8f - ri * .05f).normalized, c);
                      IK(LU, LE, LH, sL + yon * L * Mathf.Lerp(.92f, .62f, c), -up - ri * .25f);
                      IK(SU, SE, SH, sR + up * L * .06f + fw * L * .26f + ri * L * .3f, ri - fw * .2f - up * .4f);
                      RaketDik(SH, up - fw * .35f + ri * .55f);   // 2026-12-28: omuzdaki raket iri başın içinden geçiyordu, şimdi omzun dışında dik
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(5 * w, fw) * Quaternion.AngleAxis((-5 - 9 * cg) * w, ri) * kHead.rotation; } break;
                case "opucuk":  // sol el dudağa gider, sonra kol açılarak öpücüğü rakibe yollar; baş eli geriden izler; raket yanda
                    { float a = rm ? 1 : OpA(t), ag = rm ? 1 : OpA(t - BAS_GECIKME);
                      // r215: el dudak yerine göz hizasına gidiyordu; ağız yeri mimik çerçevesinden (modelin gerçek ağzı), elin payıyla önünde
                      float hr = BasR(); Vector3 agiz = hr > 0 ? mimik.kok.TransformPoint(mimik.agiz) + fw * hr * .45f - up * hr * .8f   /* r216: hedef bilek; parmaklar gözü kapatıyordu, bilek çene altına */ : kHead != null ? kHead.position + up * L * .08f + fw * L * .5f : (sR + sL) * .5f + up * L * .3f + fw * L * .3f;
                      Vector3 dis = sL + fw * L * .82f + up * L * .38f - ri * L * .38f;
                      IK(LU, LE, LH, sL + Vector3.Slerp(agiz - sL, dis - sL, a), -ri - up * .5f);
                      IK(SU, SE, SH, sR - up * L * .55f + ri * L * .3f + fw * L * .1f, ri - fw * .5f);
                      RaketDik(SH, ri * .7f - up * .08f + fw * .6f);   // 2026-12-28: raket zemine giriyordu
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-12 * ag * w, up) * Quaternion.AngleAxis(Mathf.Lerp(6, -8, ag) * w, ri) * kHead.rotation; } break;
                case "cikcik":  // sol ön kol dik, el iki yana "cık cık" sallar; baş geriden ters yöne hayır der; raketli el belde
                    { float f = t * 9;
                      IK(LU, LE, LH, sL + fw * L * .5f + up * L * .2f + ri * L * (-.1f + .13f * Mathf.Sin(f) * salla), -up - ri * .2f);   // r215: el yüzün önünü kapatıyordu, omuz hizasına ve yana alındı
                      IK(SU, SE, SH, sR - up * L * .5f + ri * L * .34f + fw * L * .14f, ri - fw * .6f);
                      RaketDik(SH, ri * .75f - up * .05f + fw * .6f);
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-10 * Mathf.Sin(f - .5f) * salla * w, up) * Quaternion.AngleAxis(-5 * w, ri) * kHead.rotation; } break;
                case "raket_vur":   // sinirli (Blaze): sol avuç göbek önünde açık, raket iki kez sertçe avuca iner; baş avuca bakar, kaş çatık
                    { float k = Zarf(t, 0, .2f, .8f, 1.05f), p = Mathf.Clamp01((t - .2f) / .6f);
                      // kaldır (1) → vur (0): kosinüsün kuvveti <1, raket havada bekler, avuca hızlı iner (iki vuruş, .35 ve .85 evresinde)
                      float kalk = rm ? 1 : Mathf.Pow(.5f + .5f * Mathf.Cos(p * Mathf.PI * 4 - Mathf.PI * .4f), .55f);
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-10 * k * w, up) * Quaternion.AngleAxis(16 * k * w, ri) * kHead.rotation;
                      IK(SU, SE, SH, sR + fw * L * .42f - up * L * .38f + ri * L * .08f, ri - up * .4f);
                      if (SH != null && kafa != null)
                      { Vector3 nd = (sL + fw * L * .62f - up * L * .5f - ri * L * .05f - SH.position).normalized; RaketDik(SH, nd);
                        Vector3 avuc = kafa.position - up * L * .05f;   // telin altı: avuç vuruş anında raket kafasının hemen altında
                        RaketDik(SH, Vector3.Slerp(nd, (up * .85f + fw * .35f + ri * .15f).normalized, kalk * .8f));
                        IK(LU, LE, LH, avuc, -ri - up * .5f); }
                      Kat(0, SU, k); Kat(1, SE, k); Kat(5, SH, k); Kat(2, LU, k); Kat(3, LE, k); } break;
                case "bas_salla":   // inanamaz (Mika, Blaze'in orta rallisi): eller belde, baş iki kez "olamaz" der gibi iki yana döner
                    { float k = Zarf(t, 0, .25f, .8f, 1.05f), p = Mathf.Clamp01((t - .2f) / .65f);
                      var hR = sR - up * L * .62f + ri * L * .14f - fw * L * .04f; var hL = sL - up * L * .62f - ri * L * .14f - fw * L * .04f;
                      IK(SU, SE, SH, Vector3.Lerp(SH != null ? SH.position : hR, hR, k), ri - fw * .5f);
                      IK(LU, LE, LH, Vector3.Lerp(LH != null ? LH.position : hL, hL, k), -ri - fw * .5f);
                      RaketDik(SH, Vector3.Slerp(up, -up - fw * .4f + ri * .3f, k));
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(16 * Mathf.Sin(p * Mathf.PI * 4) * Mathf.Sin(p * Mathf.PI) * salla * k * w, up) * Quaternion.AngleAxis(8 * k * w, ri) * kHead.rotation; } break;
                case "nefes":   // yorgun (Nova): avuçlar dizin üstünde (dinlen'in hedefleri), göğüs nefesle inip kalkar, baş rakibe kalkık
                    { float k = Zarf(t, 0, .3f, .78f, 1.05f);
                      var kR = sR + fw * L * .45f - up * L * .86f + ri * L * .02f; var kL = sL + fw * L * .45f - up * L * .86f - ri * L * .02f;
                      IK(SU, SE, SH, Vector3.Lerp(SH != null ? SH.position : kR, kR, k), ri * .6f + up * .2f - fw * .4f);
                      IK(LU, LE, LH, Vector3.Lerp(LH != null ? LH.position : kL, kL, k), -ri * .6f + up * .2f - fw * .4f);
                      RaketDik(SH, Vector3.Slerp(up, -up * .7f + fw * .5f + ri * .2f, k));
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-14 * k * w, ri) * kHead.rotation; } break;
                // ---- Yılbaşı (2026-12-17). Raket hep sağ elde; çan ve kar topu sol elde, gövdenin önünde ve dışında. ----
                case "can_salla":   // sol el omuz hizasının üstünde, önde ve solda çanı sallar (bilek çevrilir); raket sağ yanda dik, baş çana döner
                    { float c = Mathf.Sin(t * 12) * salla;
                      IK(LU, LE, LH, sL + up * L * (.5f + .05f * c) - ri * L * .38f + fw * L * .42f, -ri - up * .2f - fw * .3f);
                      if (LH != null) LH.rotation = Quaternion.AngleAxis(22 * c * w, fw) * LH.rotation;
                      IK(SU, SE, SH, sR - up * L * .45f + ri * L * .42f + fw * L * .22f, ri - fw * .4f);   // ölçüm 17 Ara: Tüycük'ün gövdesinden dışarı
                      RaketDik(SH, up + ri * .3f + fw * .15f);
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-10 * w, up) * Quaternion.AngleAxis(-4 * w, ri) * kHead.rotation; } break;
                case "kar_topu":    // yan → kar al (önde, aşağıda) → sol omzun dışına kur (iri kafalı maskotlarda da başın dışında; ölçüm 17 Ara) → fileye at → eğik bitiş → yan
                    { float c = rm ? KT_TUT : t % KTOP_P, e, k, a; KarEvre(c, out e, out k, out a);
                      Vector3 yan = sL - up * L * .5f - ri * L * .34f + fw * L * .14f, al = sL + fw * L * .75f - up * L * .75f - ri * L * .12f;
                      Vector3 kurH = sL + up * L * .42f - fw * L * .12f - ri * L * .55f, bir = sL + fw * L * .8f + up * L * .45f - ri * L * .05f, bit = sL + fw * L * .72f - up * L * .2f - ri * L * .3f;
                      Vector3 h = Vector3.Lerp(yan, al, Evre(c, 0, .18f));
                      h = Vector3.Lerp(h, kurH, Evre(c, .26f, .42f)); h = Vector3.Lerp(h, bir, Evre(c, .45f, .5f));
                      h = Vector3.Lerp(h, bit, Evre(c, .5f, .62f)); h = Vector3.Lerp(h, yan, Evre(c, .72f, 1.15f));
                      IK(LU, LE, LH, h, -ri - up * .3f - fw * .2f * k);
                      IK(SU, SE, SH, sR - up * L * .4f + ri * L * .42f + fw * L * .2f, ri - fw * .4f);
                      RaketDik(SH, up * .55f + fw * .6f + ri * .35f);
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis((14 * e - 6 * a) * w, ri) * kHead.rotation; } break;   // kar alırken aşağı, atışta fileye bakar
                case "fisek":       // raket dimdik yukarı itilir (roketi o fırlatıyor), sol el göğe uzanır; baş patlamaya bakar
                    { float c = rm ? .6f : t % FISEK_P, p = FisekPompa(c) * salla;
                      IK(SU, SE, SH, sR + up * L * (.82f + .1f * p) + ri * L * .3f + fw * L * .05f, ri - fw * .3f);
                      RaketDik(SH, up + ri * .1f);
                      IK(LU, LE, LH, sL + up * L * .7f - ri * L * .45f + fw * L * .3f, -ri - fw * .3f);
                      if (kHead != null) kHead.rotation = Quaternion.AngleAxis(-16 * w, ri) * kHead.rotation; } break;
                case "iyi_oyun": // raket rakibe doğru kalkar (fileden selam)
                    IK(SU, SE, SH, sR + fw * L * .7f + up * L * .45f + ri * L * .1f, ri - up * .3f); RaketDik(SH, up * .85f + fw * .55f + ri * .15f); break;
            }
            // Baş geriden gelir (follow-through): kök eğrisinin 0,08 sn önceki hâliyle farkı başa ters verilir, ±18° ile sınırlı.
            if (kHead != null && salla > 0)
            {
                float bp = Mathf.Clamp((egilG - egil) * .8f + (hop - hopG) * 120, -18, 18), by = Mathf.Clamp((burG - bur) * .6f + (donG - don) * .25f, -18, 18), br = Mathf.Clamp((yatG - yat) * .8f, -12, 12);
                kHead.rotation = Quaternion.AngleAxis(by, up) * Quaternion.AngleAxis(bp, ri) * Quaternion.AngleAxis(br, fw) * kHead.rotation;
            }
            if (w < .999f) for (int i = 0; i < kem.Length; i++) if (kem[i] != null) kem[i].localRotation = Quaternion.Slerp(sevKayit[i], kem[i].localRotation, w);
            MimikPoz(id, t, w, rm);
        }
        // ---- Mimik (2026-11-20, yasin: "kışkırtıcı mimikler eklenebilir") ----
        // Modellerin yüzü sabit ağ (kemik ya da biçim anahtarı yok; eklemek on modeli yeniden dışa aktarmak ve boyutu büyütmek
        // demekti). Mimik, baş çerçevesine takılan üç küçük parçayla verilir: dil (dışarı uzar, iki yana oynar) ve iki kaş
        // (kalkar, çatılır, biri kalkık kalır). Parçalar model kurulurken bir kez yaratılır (Aksesuar.MimikKur), sevinç dışında
        // kapalıdır: maçta ek çizim yok, kare başına ayırma yok. Sevinç bitince LateUpdate kapatır (poz fonksiyonu çağrılmayan kare).
        Aksesuar.MimikSet mimik; int mimKare = -1;
        // dil 0–1, dilYan °, kalk/tek baş yarıçapı oranı (tek = yalnız sol kaş), kiz ° (+ çatık V, − üzgün ∧)
        static bool MimikEgri(string id, float t, bool rm, out float dil, out float dilYan, out float kalk, out float tek, out float kiz)
        {
            dil = 0; dilYan = 0; kalk = 0; tek = 0; kiz = 0; float salla = rm ? 0 : 1;
            switch (id)
            {
                case "nanik": dil = 1; dilYan = 16 * Mathf.Sin(t * 16) * salla; kalk = .12f; return true;
                case "gelgel": case "kulak": tek = .16f; kiz = 8; return true;             // alaycı: tek kaş kalkık
                case "cikcik": case "toz": kiz = 18; kalk = -.04f; return true;            // çatık, kendinden emin
                case "aglak": kiz = -20; kalk = .05f; return true;                         // yalancı üzüntü
                case "raket_vur": kiz = 22 * Zarf(t, 0, .2f, .8f, 1.05f); return true;    // kaybedince sinir: kaşlar çatık
                case "bas_salla": kiz = -12 * Zarf(t, 0, .25f, .8f, 1.05f); kalk = .05f * Zarf(t, 0, .25f, .8f, 1.05f); return true;   // inanamaz
                case "kivir": case "disko": kalk = .06f + .05f * Mathf.Sin(t * KIVIR_W) * salla; return true;
                case "opucuk": kalk = .1f * (rm ? 1 : OpA(t)); return true;
                case "can_salla": kalk = .07f; return true;                                    // neşeli
                case "fisek": kalk = .12f * (rm ? 1 : Evre(t % FISEK_P, .36f, .46f)); return true;   // patlamada kaşlar kalkar
            }
            return false;
        }
        // Baş küresinin dünya yarıçapı (mimik çerçevesi yoksa 0): el hedefleri iri kafalı modellerde başın dışında kalsın diye.
        float BasR() { return mimik != null && mimik.kok != null ? mimik.kok.lossyScale.x : 0; }
        public string MimikTani { get { if (mimik == null || mimik.kok == null) return "mimik yok"; var k = mimik.kas[0]; return "kok " + mimik.kok.gameObject.activeSelf + " r " + BasR().ToString("F3") + " dil " + (mimik.dil != null && mimik.dil.gameObject.activeSelf) + " kas " + (k == null ? "yok" : k.gameObject.activeInHierarchy + " yer " + k.localPosition.ToString("F2") + " olcek " + k.lossyScale.ToString("F3")); } }
        void MimikPoz(string id, float t, float w, bool rm)
        {
            if (mimik == null || mimik.kok == null) return;
            float dil, dilYan, kalk, tek, kiz; if (!MimikEgri(id, t, rm, out dil, out dilYan, out kalk, out tek, out kiz)) return;
            mimKare = Time.frameCount; if (!mimik.kok.gameObject.activeSelf) mimik.kok.gameObject.SetActive(true);
            Aksesuar.MimikAyar(mimik, dil * w, dilYan, w, kalk, tek, kiz);
        }
        // Hızlı backhand'de gövde koruması (2026-12-19, 13 pozlu klipler): bh_kill/bh_drive'da raketli ön kol göğsün önünden çapraz
        // geçer; Blender ölçümünde (FBX kareleri, /mnt/project-files/birdie/yuz/girme2.py) güçlü tipte ara karelerde 8 cm'ye dek göğse
        // giriyordu (eski 7 pozlu klipte temasta 6 cm). Temas anının ±.03 sn'si dışında sevinç koruması (GovdeKoru) burada da çalışır:
        // kol dışa döner, raket elle gider. Temas karesi klipte kalır (raket topa değsin). Ölçüm: TaniHizliGirme (ekran turu).
        static readonly HashSet<string> HIZLI_BH = new HashSet<string> { "bh_kill", "bh_drive" };
        static readonly HashSet<string> HIZLI = new HashSet<string> { "kill", "bh_kill", "drive", "bh_drive", "block" };
        public string TaniHizliYer = "-";   // en derin girişin klibi, kolu ve evresi
        public float TaniHizliGirme;   // hızlı vuruş klibinde korumadan sonra kolun gövdeye en derin girişi (m, idle tabanı düşülmüş)
        void HizliGovde(Athlete o)
        {
            if (hakem || govdeN == 0 || cur == null || !HIZLI.Contains(cur)) return;
            if (HIZLI_BH.Contains(cur))
            {
                float wk = o.sw > 0 ? Mathf.Clamp01((1 - o.sw) / .15f) : !float.IsNaN(o.prepT) && o.prepA > .08f ? Mathf.Clamp01((o.prepT - .03f) / .06f) : 1;
                if (wk > 0) GovdeKoru(wk);
            }
            GovdeDunya(); float olc = Mathf.Max(1e-4f, kHead.lossyScale.x);
            for (int k = 0; k < 2; k++) { float g = KolGovdeGir(k) - gTaban[k] * olc; if (g > TaniHizliGirme) { TaniHizliGirme = g; TaniHizliYer = cur + (k == 0 ? " sol" : " sağ") + " kol · sw " + o.sw.ToString("F2") + " prepT " + o.prepT.ToString("F2") + " prepA " + o.prepA.ToString("F2"); } }
        }

        // ---- Bakış (2026-12-19, yasin: gelişim belgesi #3 "oyuncunun başı ve gözü tüyü izlesin") ----
        // Baş ve boyun ralli boyunca tüy topa döner (gözler gövde ağında, bakış başla verilir). Klibin kendi bakışı (look kanalı,
        // temas noktasına) üstüne düzeltme: istenen yön gövdeye göre sınırlanır (yana ±70°, yukarı 50°, aşağı 35°), boyun %35 baş %65
        // paylaşır, yön 10/sn üstel yumuşar (göz takibi gibi: hızlı ama sıçramaz). Vuruşta (takip ve hazırlığın son anı) ağırlık
        // düşer: klibin temas bakışı ve vuruş pozu bozulmaz. Sayı arasında file ortasına yarım ağırlıkla. Sevinç bunun üstüne biner.
        // Tüycük'te yüz gövde ağında (baş kemiği dönünce yüz yerinde kalır): kurulmaz.
        Transform bakEksen; Vector3 bakYon; bool bakIlk = true; float bakW;
        const float BAK_HIZ = 10f, BAK_YAN = 70f, BAK_UST = 50f, BAK_ALT = -35f, BAK_BOYUN = .35f;
        public float TaniBakis { get; private set; }   // ekran turu: son karede başa verilen düzeltme (°)
        void BakisKur(string modelAd)
        {
            if (kHead == null || model == null || modelAd == "tuycuk") return;
            // Yüzün önü = gövdenin önü (Calibrate modeli yaw'ın +Z'sine çevirir; boşta pozunda baş düz bakar). r424 duran figür
            // testi: işaretlerden (goz__ − bas__, kökün doğrudan çocukları) çıkan eksen gövdeye 173° ters çıktı, baş tüyden kaçıyordu.
            Vector3 f = Vector3.ProjectOnPlane(yaw.forward, Vector3.up); if (f.sqrMagnitude < 1e-8f) return;
            bakEksen = new GameObject("bakis").transform; bakEksen.SetParent(kHead, false); bakEksen.rotation = Quaternion.LookRotation(f.normalized, Vector3.up);
        }
        void Bakis(Athlete o, Match M, float dt)
        {
            TaniBakis = 0; if (hakem || bakEksen == null || kHead == null) return;
            Vector3 hedef; float istek;
            if (M.s != null) { hedef = KW(M.s.x, M.s.y, Mathf.Max(.1f, M.s.z)); istek = 1; }
            else { hedef = KW(Court.MID, Court.NET, 1.35f); istek = .5f; }
            if (o.sw > 0) istek *= .45f; else if (o.prepA > .5f) istek *= .75f;
            bakW = Mathf.MoveTowards(bakW, istek, dt * 2.5f);
            BakisUygula(hedef, dt, M.reduce);
        }
        // Ekran turu: duran figürde (boşta pozu) başı verilen noktaya çevirir; düzeltme öncesi ve sonrası sapma rapora.
        public float TaniBakisOnce { get; private set; }   // düzeltmeden önce baş yönü ile hedef arası (°)
        public float TaniBakisYuz { get; private set; }    // düzeltmeden önce yüzün gövde önüne göre yana dönüşü (°, + sağa)
        public float TaniBakisHedef { get; private set; }  // istenen yana dönüş (°, sınırlı)
        public bool BakisDene(Vector3 hedef) { AynaAc(); bool k = BakisDeneIc(solak ? Ters(hedef) : hedef); AynaKapat(); return k; }
        bool BakisDeneIc(Vector3 hedef)
        {
            if (bakEksen == null || kHead == null || anim == null) return false;
            cur = "idle"; Sample("idle", .25f, null, 0, 1); bakIlk = true; bakW = 1;
            BakisUygula(hedef, 1 / 30f, false); return true;
        }
        void BakisUygula(Vector3 hedef, float dt, bool reduce)
        {
            Vector3 d = hedef - kHead.position; if (d.sqrMagnitude < .01f || bakW < .01f) return; d.Normalize();
            if (bakIlk || dt <= 0 || dt > .2f) { bakYon = d; bakIlk = false; } else bakYon = Vector3.Slerp(bakYon, d, 1 - Mathf.Exp(-dt * (reduce ? BAK_HIZ * .6f : BAK_HIZ)));
            Vector3 up = yaw.up, fw = yaw.forward, f = bakEksen.forward, fy = Vector3.ProjectOnPlane(f, up);
            if (fy.sqrMagnitude < 1e-6f) return;
            float hy = Mathf.Clamp(Vector3.SignedAngle(fw, Vector3.ProjectOnPlane(bakYon, up), up), -BAK_YAN, BAK_YAN), hp = Mathf.Clamp(90 - Vector3.Angle(up, bakYon), BAK_ALT, BAK_UST);
            float cy = Vector3.SignedAngle(fw, fy, up), cp = 90 - Vector3.Angle(up, f);
            TaniBakisOnce = Vector3.Angle(f, d); TaniBakisYuz = cy; TaniBakisHedef = hy;
            float dy = Mathf.Clamp(Mathf.DeltaAngle(cy, hy), -60, 60) * bakW, dp = Mathf.Clamp(hp - cp, -40, 40) * bakW;
            var q = Quaternion.AngleAxis(dy, up) * Quaternion.AngleAxis(-dp, Vector3.Cross(up, fy.normalized));
            Transform boyun = kHead.parent; bool bv = boyun != null && boyun != model && boyun != yaw;
            if (bv) boyun.rotation = Quaternion.Slerp(Quaternion.identity, q, BAK_BOYUN) * boyun.rotation;
            kHead.rotation = Quaternion.Slerp(Quaternion.identity, q, bv ? 1 - BAK_BOYUN : 1) * kHead.rotation;
            TaniBakis = Mathf.Sqrt(dy * dy + dp * dp); TaniBakisHata = Vector3.Angle(bakEksen.forward, d);
        }
        public float TaniBakisHata { get; private set; }   // ekran turu: düzeltmeden sonra baş yönü ile tüye yön arası (°)

        // ---- Yüz: göz kırpma, efor, buruşma, sevinç (2026-12-19, gelişim belgesi #3; parçalar Aksesuar.YuzKur) ----
        // Göz 2,2–5,6 sn'de bir kırpar (%15 çift), kapanış .05, kalış .03, açılış .08 sn. Efor: smaç/sıçrayış/round-the-head/arka
        // backhand smaç ve file öldürmede temas anında gözler kısılır, ağız "Haa" açılır (.45 sn); sıçrayışta havada dişler sıkılı.
        // Buruşma: sayıyı kaybedince gözler sıkıca kapanır, ağız yassı gerilir, sonra yarı açılır (1,1 sn). Sevinç: gözler mutlu kısık,
        // ağız açık gülüş (kendi yüz mimiği olan sevinçte, örn. dil, ağız açılmaz). Hepsi en büyük değerle birleşir; kırpma en üstte.
        System.Random yuzRnd; float kirpSay = 1.2f, kirpT = -1, eforT = -1, burT = -1, oncekiSw; bool kirpIki; int yuzTop = -1;
        // 2026-12-22 (yasin: kapakların "hareketleri de garip durmamalı"): insan kırpması kapanışta hızlı, açılışta yavaş: kapanış .075,
        // kalış .04, açılış .14 sn, ikisi de yumuşak (hızlanarak kapanır, yavaşlayarak açılır). Vuruş sürerken kırpma başlamaz (ertelenir).
        const float KIRP_KAPA = .075f, KIRP_TUT = .04f, KIRP_AC = .14f, EFOR_SURE = .45f, BUR_SURE = 1.1f;
        static readonly HashSet<string> EFOR = new HashSet<string> { "smash", "jump", "rth", "bh_arka_smash", "kill", "bh_kill" };
        public float TaniKapak { get; private set; }
        public static float KirpEgri(float t)
        {
            if (t < KIRP_KAPA) { float a = t / KIRP_KAPA; return a * a * (3 - 2 * a) * .35f + a * a * .65f; }   // hızlanarak iner
            if (t < KIRP_KAPA + KIRP_TUT) return 1;
            float b = Mathf.Clamp01((t - KIRP_KAPA - KIRP_TUT) / KIRP_AC); return 1 - b * b * (3 - 2 * b);           // yumuşak açılış
        }
        public static float KirpSure { get { return KIRP_KAPA + KIRP_TUT + KIRP_AC; } }
        void Yuz(Athlete o, Match M, float dt, string clip)
        {
            var y = mimik != null ? mimik.yuz : null; if (y == null || dt <= 0) return;
            if (yuzRnd == null) yuzRnd = new System.Random(GetInstanceID());
            float kirp = 0; kirpSay -= dt;
            if (kirpT < 0 && kirpSay <= 0 && o.sw > 0) kirpSay = .12f;   // vuruşta topa bakar: kırpma vuruştan sonra
            if (kirpT < 0 && kirpSay <= 0) { kirpT = 0; kirpSay = 2.2f + (float)yuzRnd.NextDouble() * 3.4f; kirpIki = yuzRnd.NextDouble() < .15; }
            if (kirpT >= 0) { kirpT += dt; kirp = KirpEgri(kirpT); if (kirpT >= KIRP_KAPA + KIRP_TUT + KIRP_AC) { if (kirpIki) { kirpIki = false; kirpT = 0; } else kirpT = -1; } }
            float k = 0, ac = 0, yay = 0, kis = 0, sik = 0, gul = 0, cat = 0;   // kis/sik/gul/cat: şekil anahtarlı yüzde ayrı (kısık göz, sıkıca kapama)
            if (o.sw > 0 && oncekiSw <= 0 && clip != null && EFOR.Contains(clip)) eforT = 0; oncekiSw = o.sw;
            if (o.jump > 0 && o.sw <= 0) { k = .35f; yay = .35f; kis = .55f; cat = .3f; }
            if (eforT >= 0) { eforT += dt; float e = 1 - Evre(eforT, .1f, EFOR_SURE); k = Mathf.Max(k, .55f * e); ac = Mathf.Max(ac, .9f * e); kis = Mathf.Max(kis, .9f * e); cat = Mathf.Max(cat, .6f * e); if (eforT > EFOR_SURE) eforT = -1; }
            int top = M.sc[0] + M.sc[1]; if (yuzTop < 0 || top < yuzTop) yuzTop = top;
            if (top > yuzTop) { yuzTop = top; if (isMe != (M.server == "me") && M.ogr == null) burT = 0; }
            if (burT >= 0)
            {
                burT += dt; float s1 = Zarf(burT, 0, .08f, .3f, .55f), s2 = Zarf(burT, .2f, .35f, .8f, BUR_SURE);
                k = Mathf.Max(k, Mathf.Max(.95f * s1, .45f * s2)); yay = Mathf.Max(yay, Mathf.Max(.85f * s1, .5f * s2)); if (burT > BUR_SURE) burT = -1;
                sik = Mathf.Max(sik, .95f * s1); kis = Mathf.Max(kis, .7f * s2); cat = Mathf.Max(cat, Mathf.Max(s1, .6f * s2));
            }
            if (sevT >= 0 && sevW > 0 && burT < 0 && !Bekleme(sevId) && sevId != "of" && sevId != "iyi_oyun")
            {
                float a1, a2, a3, a4, a5; k = Mathf.Max(k, .38f * sevW); kis = Mathf.Max(kis, .5f * sevW); gul = Mathf.Max(gul, .85f * sevW);
                if (!MimikEgri(sevId, sevT, M.reduce, out a1, out a2, out a3, out a4, out a5)) ac = Mathf.Max(ac, .55f * sevW);
            }
            if (Aksesuar.SekilVar(y)) { TaniKapak = Mathf.Max(kirp, sik); Aksesuar.YuzSekil(y, TaniKapak, kis, gul, ac * .8f, yay, cat, 0); return; }
            TaniKapak = Mathf.Max(k, kirp); Aksesuar.YuzAyar(y, TaniKapak, ac, yay);
        }
        // Ekran turu: yüzü zorla bir hâle getirir (kapak, açık ağız, yassı ağız); maçta çağrılmaz.
        // Ekran turu: yüz çerçevesinde gözle ağız arası (dünya) ve çerçevenin dünya ölçeği (kamera uzaklığı buna göre).
        public bool YuzNokta(out Vector3 p, out float r) { var y = mimik != null ? mimik.yuz : null; p = Vector3.zero; r = 0; if (y == null || y.kok == null) return false; p = y.kok.TransformPoint(0, -.65f, 0); r = y.kok.lossyScale.y; return true; }
        public Transform YuzKok { get { var y = mimik != null ? mimik.yuz : null; return y != null ? y.kok : null; } }   // ekran turu: kamera başın baktığı yöne göre döner
        public bool YuzZorla(float k, float ac, float yay) { var y = mimik != null ? mimik.yuz : null; if (y == null) return false; Aksesuar.YuzYenile(y); Aksesuar.YuzAyar(y, k, ac, yay); return true; }

        void LateUpdate() { if (mimik != null && mimik.kok != null && Time.frameCount > mimKare + 1 && mimik.kok.gameObject.activeSelf) { mimik.kok.gameObject.SetActive(false); Aksesuar.MimikSifirla(mimik); } TopYigini(); EsyaKapat(); }
        // Şekil anahtarlı yüz (Sprint): sahne ve turlar için ifade. ad Aksesuar.KANAL'dan, w 0–1; yüz yoksa false.
        public bool Ifade(string ad, float w) { return Aksesuar.Ifade(mimik != null ? mimik.yuz : null, ad, w); }
        public void IfadeTemizle() { Aksesuar.IfadeTemizle(mimik != null ? mimik.yuz : null); }
        public bool SekilYuzVar { get { return Aksesuar.SekilVar(mimik != null ? mimik.yuz : null); } }
        // Yüz eşyası bağlama (Aksesuar.YuzaBagla): nokta ust_dudak, alt_dudak, cene, yanak_sol, yanak_sag, kas_sol, kas_sag.
        public bool YuzaBagla(Transform parca, string nokta) { return Aksesuar.YuzaBagla(mimik != null ? mimik.yuz : null, parca, nokta); }
        public Transform YuzNoktasi(string nokta) { return Aksesuar.YuzNoktasi(mimik != null ? mimik.yuz : null, nokta); }
        public bool KapakSekilVar { get { return Aksesuar.KapakSekil(mimik != null ? mimik.yuz : null); } }
        public bool YuzAnahtarVar(string ad) { return Aksesuar.AnahtarVar(mimik != null ? mimik.yuz : null, ad); }

        // ---- Antrenörün top yığını (2026-11-28, yasin: "sayı yerse … olduğu yerden elindeki toplardan yenisi ile servis atıp
        // devam ettirmeli", referans görsel: antrenör sol elinde üst üste dizili tüy toplar, sağında raket) ----
        // Sonsuz rallide rakip besleyici antrenördür: sol elinde dikey bir top yığını taşır, kaçırınca yenisini oradan atar.
        // Yalnız görünüm: yığın Show bu karede ya da bir önceki karede Sonsuz dril için çağrıldıysa açık (menü figürleri, hakem,
        // oyuncu hiç görmez). Bir kez kurulur (5 ilkel, gölgesiz, çarpıştırıcısız); karede yalnız konum/dönüş yazılır, ayırma
        // yok (birdie-takilma-kurali). Kemiğe bağlanmaz: kemik ölçeği SCALE ve model başına değişiyor, dünya ölçüsü sabit kalsın.
        Transform yigin; int yiginKare = -10;
        void TopYigini()
        {
            bool ac = Time.frameCount <= yiginKare + 1 && kKol != null && kKol[2] != null;
            if (!ac) { if (yigin != null && yigin.gameObject.activeSelf) yigin.gameObject.SetActive(false); return; }
            if (yigin == null)
            {
                yigin = new GameObject("top_yigini").transform; yigin.SetParent(transform, false);
                var tuy = Kit.Lit(new Color(.96f, .96f, .93f), .2f); var bant = Kit.Lit(new Color(.72f, .74f, .78f), .2f); var mantar = Kit.Lit(new Color(.80f, .62f, .40f), .3f);
                // iç içe geçmiş eteklerden oluşan beyaz sütun, eteklerin kenarı ince gri halkalar, en üstte mantar başlık
                Kit.Prim(PrimitiveType.Cylinder, "etek", yigin, new Vector3(0, .13f, 0), new Vector3(.10f, .13f, .10f), tuy);
                for (int i = 0; i < 3; i++) Kit.Prim(PrimitiveType.Cylinder, "halka", yigin, new Vector3(0, .05f + i * .08f, 0), new Vector3(.106f, .006f, .106f), bant);
                Kit.Prim(PrimitiveType.Sphere, "mantar", yigin, new Vector3(0, .27f, 0), new Vector3(.075f, .06f, .075f), mantar);
                foreach (var r in yigin.GetComponentsInChildren<Renderer>()) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
            }
            if (!yigin.gameObject.activeSelf) yigin.gameObject.SetActive(true);
            // el kemiğinin biraz altından dikey; gövdenin baktığı yöne hafif öne eğik (görseldeki tutuş)
            Vector3 fw = yaw != null ? yaw.forward : transform.forward;
            yigin.SetPositionAndRotation(kKol[2].position - Vector3.up * .12f + fw * .02f, Quaternion.LookRotation(fw, Vector3.up) * Quaternion.Euler(12f, 0, 0));
        }

        // ---- Yılbaşı sevinç eşyaları (2026-12-17): çan, kar topu, havai fişek ----
        // Kemik pozu bittikten (SevincPoz, GovdeKoru, GirmeKoru, RaketKoru) sonra çağrılır: eşya kolun son yerine konur, korumaların
        // ittiği el ile çan ayrışmaz. Top yığını gibi bir kez kurulur (ilkel, gölgesiz, çarpıştırıcısız), karede yalnız konum ve ölçek
        // yazılır; ayırma yok. Boyutlar kol boyuna (L) göre: her modelde aynı oran. Bu kare ya da bir önceki kare çağrılmadıysa
        // LateUpdate kapatır (EsyaKapat). Fişek kendi kıvılcımlarını çizer (Fx ana kamerada; Dolap vitrini kendi kamerasıyla çizer).
        // Hareketi azaltta: çan durur, kar topu kurulmuş elde bekler, fişek atılmaz.
        Transform esyaKok, canK, canDil, karTop, roket; Transform[] kivilcim, roketIz; Renderer[] kivR; Material[] kivM; int esyaKare = -10;
        int ktCyc = -1; float ktT = -1; Vector3 ktP0;
        const int KIVILCIM = 14;
        static readonly Color[] FISEK_RENK = { new Color(1, .82f, .32f), new Color(1, .3f, .26f), new Color(.4f, 1, .55f), new Color(.75f, .9f, 1) };
        void EsyaKur()
        {
            esyaKok = new GameObject("yilbasi_esya").transform; esyaKok.SetParent(transform, false);
            var altin = Kit.Lit(new Color(.95f, .76f, .26f), .75f); var kirmizi = Kit.Lit(new Color(.78f, .1f, .12f), .3f); var koyu = Kit.Lit(new Color(.55f, .4f, .12f), .5f);
            canK = new GameObject("can").transform; canK.SetParent(esyaKok, false);
            Kit.Prim(PrimitiveType.Cylinder, "sap", canK, new Vector3(0, -.06f, 0), new Vector3(.07f, .06f, .07f), kirmizi);
            Kit.Prim(PrimitiveType.Sphere, "govde", canK, new Vector3(0, -.24f, 0), new Vector3(.26f, .24f, .26f), altin);
            Kit.Prim(PrimitiveType.Cylinder, "etek", canK, new Vector3(0, -.33f, 0), new Vector3(.34f, .02f, .34f), altin);
            canDil = Kit.Prim(PrimitiveType.Sphere, "dil", canK, new Vector3(0, -.37f, 0), Vector3.one * .07f, koyu).transform;
            karTop = Kit.Prim(PrimitiveType.Sphere, "kar_topu", esyaKok, Vector3.zero, Vector3.one, Kit.Lit(new Color(.97f, .98f, 1), .1f)).transform;
            kivM = new Material[FISEK_RENK.Length + 1]; for (int i = 0; i < FISEK_RENK.Length; i++) kivM[i] = Kit.Unlit(FISEK_RENK[i]); kivM[FISEK_RENK.Length] = Kit.Unlit(new Color(1, .95f, .8f));
            roket = Kit.Prim(PrimitiveType.Sphere, "roket", esyaKok, Vector3.zero, Vector3.one, kivM[FISEK_RENK.Length]).transform;
            roketIz = new Transform[2]; for (int i = 0; i < 2; i++) roketIz[i] = Kit.Prim(PrimitiveType.Sphere, "roket_iz", esyaKok, Vector3.zero, Vector3.one, kivM[0]).transform;
            kivilcim = new Transform[KIVILCIM]; kivR = new Renderer[KIVILCIM];
            for (int i = 0; i < KIVILCIM; i++) { kivilcim[i] = Kit.Prim(PrimitiveType.Sphere, "kivilcim", esyaKok, Vector3.zero, Vector3.one, kivM[0]).transform; kivR[i] = kivilcim[i].GetComponent<Renderer>(); }
            foreach (var r in esyaKok.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
        }
        static bool EsyaVar(string id) { return id == "can_salla" || id == "kar_topu" || id == "fisek"; }
        static void Ac(Transform x, bool ac) { if (x != null && x.gameObject.activeSelf != ac) x.gameObject.SetActive(ac); }
        void EsyaKapat() { if (esyaKok != null && Time.frameCount > esyaKare + 1 && esyaKok.gameObject.activeSelf) esyaKok.gameObject.SetActive(false); }
        void SevincEsya(string id, float t, float w, bool rm)
        {
            if (!EsyaVar(id) || w < .05f || kKol == null || kKol[2] == null || kKol[1] == null || yaw == null) return;
            if (esyaKok == null) EsyaKur();
            esyaKare = Time.frameCount; Ac(esyaKok, true);
            Transform LE = kKol[1], LH = kKol[2], SU = kKol[3], SE = kKol[4], SH = kKol[5];
            float L = SU != null && SE != null && SH != null ? (SE.position - SU.position).magnitude + (SH.position - SE.position).magnitude : .5f;
            Vector3 up = yaw.up, fw = yaw.forward, ri = yaw.right, parmak = (LH.position - LE.position).normalized, avuc = LH.position + parmak * L * .1f;
            float olc = Mathf.SmoothStep(0, 1, Mathf.Clamp01((w - .05f) / .4f));   // giriş/çıkışta büyüyüp küçülür, belirip kaybolmaz
            bool can = id == "can_salla", kar = id == "kar_topu", fis = id == "fisek" && !rm;
            Ac(canK, can); Ac(karTop, false); Ac(roket, false); for (int i = 0; i < 2; i++) Ac(roketIz[i], false); for (int i = 0; i < KIVILCIM; i++) Ac(kivilcim[i], false);
            if (can)
            {   // çan elin altında asılı; sallanış elin çevrilişinden biraz geriden gelir, dil ters yöne
                float sal = rm ? 0 : Mathf.Sin(t * 12 - .5f);
                canK.SetPositionAndRotation(avuc, Quaternion.AngleAxis(24 * sal, fw) * Quaternion.LookRotation(fw, up));
                canK.localScale = Vector3.one * L * olc;
                canDil.localPosition = new Vector3(.05f * sal, -.37f, 0);
            }
            else if (kar)
            {
                float c = rm ? KT_TUT : t % KTOP_P, r = L * .18f * olc;
                if (rm || c < KT_BIRAK)
                {   // eğilip karı aldıktan sonra elde belirir (avuçta toplanır)
                    float g = rm ? 1 : Evre(c, .1f, .2f);
                    if (g > .01f) { Ac(karTop, true); karTop.position = avuc; karTop.localScale = Vector3.one * r * g; }
                }
                else
                {   // bırakıldı: bırakılış noktası turda bir kez yazılır, top fileye doğru yay çizer (dünya ölçüsü, oyuncu ölçeğiyle)
                    float tb = t - (c - KT_BIRAK), u = c - KT_BIRAK;
                    if (ktT < 0 || t < ktT || Mathf.Floor(tb / KTOP_P) != ktCyc) { ktCyc = (int)Mathf.Floor(tb / KTOP_P); ktT = t; ktP0 = avuc; }
                    if (u < .45f)
                    {
                        float s = L / .55f; Ac(karTop, true);
                        karTop.position = ktP0 + (fw * 3.2f * u + up * (1.6f * u - 4.9f * u * u)) * s;
                        karTop.localScale = Vector3.one * r * (1 - Evre(u, .35f, .45f));
                    }
                }
            }
            else if (fis && kafa != null && kHead != null)
            {
                float c = t % FISEK_P; Vector3 mer = kHead.position + up * L * 1.05f + fw * L * .25f;
                if (c >= .08f && c < .4f)
                {   // roket raketin başından patlama noktasına yükselir, arkasında iki kıvılcım
                    for (int i = 0; i < 3; i++)
                    {
                        float a = Mathf.Clamp01((c - .08f - i * .025f) / .32f); a = 1 - (1 - a) * (1 - a);
                        var x = i == 0 ? roket : roketIz[i - 1]; Ac(x, true);
                        x.position = Vector3.Lerp(kafa.position, mer, a); x.localScale = Vector3.one * L * (.07f - .018f * i) * olc;
                    }
                }
                else if (c >= .4f)
                {   // patlama: kıvılcımlar küre üstünde eşit dağılır (altın oran sarmalı), açılırken yavaşlar, sarkar ve küçülür
                    float u = Mathf.Clamp01((c - .4f) / .75f), rad = L * .95f * (1 - (1 - u) * (1 - u)), boy = L * .075f * Mathf.Pow(1 - u, .7f) * olc;
                    int tur = (int)Mathf.Floor(t / FISEK_P) % FISEK_RENK.Length;
                    for (int i = 0; i < KIVILCIM; i++)
                    {
                        float yy = 1 - 2 * (i + .5f) / KIVILCIM, rr = Mathf.Sqrt(1 - yy * yy), fi = i * 2.39996f;
                        Vector3 d = ri * (rr * Mathf.Cos(fi)) + up * yy + fw * (rr * Mathf.Sin(fi) * .6f);
                        var x = kivilcim[i]; Ac(x, boy > .002f);
                        x.position = mer + d * rad - up * L * .5f * u * u; x.localScale = Vector3.one * boy;
                        var m = kivM[(tur + (i & 1)) % FISEK_RENK.Length]; if (kivR[i].sharedMaterial != m) kivR[i].sharedMaterial = m;
                    }
                }
            }
        }

        // Kalça–omuz ayrışması (2026-10-27, ekran/kosu): hazırlıkta koşarken gövde fileye döner (Athlete.donus), bacaklar
        // gidişte kalır (Athlete.donusAyak, ayak işi klibi o çerçevede seçildi). Fark leğene verilir, omurganın ilk iki
        // kemiğinde geri alınır: göğüs, kollar ve raket vuruş klibinin pozunda, bacaklar gidiş yönünde. Ağırlık bacakların
        // ayak işinden gelen payı (ayak işi klibi gösteriliyorsa 1, vuruş klibinde alt katman ağırlığı). Omurga ya da leğen
        // bulunamazsa (ya da omurga leğenin çocuğu değilse) hiçbir şey yapılmaz (bütün beden dönerdi).
        public float TaniKalca;
        void KalcaDonus(Athlete o)
        {
            TaniKalca = 0;
            if (hakem || kHip == null || kOmurga.Count == 0 || !kOmurga[0].IsChildOf(kHip)) return;   // omurga leğenin altında değilse geri alınamaz
            float w = cur != null && Match.ADIM_BOY.ContainsKey(cur) ? 1 : altKlip != null ? altW : 0;
            float d = (o.donusAyak - o.donus) * w; if (Mathf.Abs(d) < .05f) return;
            Vector3 up = yaw.up; kHip.rotation = Quaternion.AngleAxis(d, up) * kHip.rotation;
            int n = Mathf.Min(2, kOmurga.Count); for (int i = 0; i < n; i++) kOmurga[i].rotation = Quaternion.AngleAxis(-d / n, up) * kOmurga[i].rotation;
            TaniKalca = d;
        }

        // Uzanma katmanı (2026-10-27 gece; koordinatör kararı, ekran turu ölçümü: temas karesinde raket kafası topa 0,6–1,5 m
        // uzak, "kırık" okunuyordu). Vuruş menzili Core'da (ReachInfo 1,15–1,45 m, hamle 1,75–2,2 m) klibin raket yayından geniş;
        // kural değişmez, kol yetişir. Sağ kol iki kemik IK (omuz → dirsek → bilek) + omurgada küçük eğim; el dünya dönüşünü
        // korur, böylece raket kafası elin ötelemesi kadar kayar ve temas noktasına KAFA oturur (el değil).
        //  - Temastan önce: hedef Core'un uçuş tahmini (icpt), kalan süre τ = prepT. Kayma = hedef − (vuruş karesindeki kafa,
        //    gövdenin τ sonraki tahmini konumunda); ağırlık son UZAN_GIR sn'de 0→1 (smoothstep). Geri salınım pozu bozulmaz,
        //    yalnız bütün kol hedefe doğru ötelenir. Tahmin geçerse (vuruş olmadı) UZAN_CIK içinde söner.
        //  - Temasta: hedef gerçek temas noktası (Athlete.tm*, StartFlight); ilk görünen karede kayma = hedef − kafa, sonra
        //    sabit kayma UZAN_CIK sn'de söner (takip klibin kendi yayıyla sürer). Servis: kayma yok (top elden, poz servis klibi).
        //  - Yetişmezse: kayma, kol boyunu en çok UZAN_PAY0 aşacak kadar kısalır (kol topa doğru gergin; UZAN_CIK sn'de söner).
        // Durum yok sayılır: ağırlık τ'nun ve temastan geçen sürenin fonksiyonu; tek bellek temas karesinde ölçülen kayma.
        const float UZAN_GIR = .15f, UZAN_CIK = .1f, UZAN_ARK = .04f, UZAN_EGIM = 20f, UZAN_EGIM_PAY = .6f, UZAN_PAY0 = .45f,
            UZAN_KALCA = .45f, UZAN_KALCA_MAX = .2f, UZAN_BILEK = 40f, GERI_AL = .25f, GERI_HIZ = 7f, BILEK_SINIR = 32f;
        public float TaniBilek;
        Vector3? hazirKafa; int uzanN = -1; float uzanS0; Vector3 uzanD;
        readonly Dictionary<string, Vector3> vurusKafa = new Dictionary<string, Vector3>();
        public float TaniUzanW, TaniUzanOnce = -1, TaniUzanSonra = -1, TaniDirsek, TaniUzanPay;
        string Kim { get { return isMe ? "me" : "op"; } }
        bool UzanHazir(Athlete o, Match M)
        {
            return !hakem && kafa != null && o.sw <= 0 && !float.IsNaN(o.prepT) && o.prepT < (UstVurus(cur) ? UST_GIR : UZAN_GIR) && o.prepT > -(UstVurus(cur) ? UST_GEC : UZAN_CIK)
                && M.icpt != null && M.icpt.who == Kim && M.s != null && !M.s.dead && M.s.from != Kim && cur != null && Match.CLIP_HIT.ContainsKey(cur);
        }
        // Klibin vuruş karesinde raket kafasının yaw-yerel konumu (klip başına bir kez örneklenir; ardından ana örnekleme ezer).
        Vector3? KafaVurusta(string clip)
        {
            Vector3 v; if (vurusKafa.TryGetValue(clip, out v)) return v; if (kKol == null) ZincirKur();
            float hit; if (anim == null || D(clip) == null || !Match.CLIP_HIT.TryGetValue(clip, out hit)) return null;
            Sample(clip, hit, null, 0, 1); UstKol(clip, hit, 1); v = yaw.InverseTransformPoint(kafa.position); vurusKafa[clip] = v;
            if (kKol != null && kKol[3] != null && kKol[4] != null && kKol[5] != null) { Vector3 om = yaw.InverseTransformPoint(kKol[3].position); vurusOmuz[clip] = new Vector4(om.x, om.y, om.z, (kKol[4].position - kKol[3].position).magnitude + (kKol[5].position - kKol[4].position).magnitude + (kafa.position - kKol[5].position).magnitude); }
            return v;
        }
        // Hazırlık tutuşu canlı (2026-10-27 gece, ölçüm: hazırlık pozu tek karede ~0,5 sn donuk, "takıldı" okunuyordu): tutuş
        // karesinde omurgada küçük nefes/yaylanma (öne-arkaya 1,5°, kupa burgusu 1°, 1,6 Hz). Genlik hazırlık ağırlığıyla gelir,
        // ileri salınım penceresinin (SALINIM) 0,1 sn öncesinden söner: salınım ve temas pozuna dokunmaz. Saat Core'dan
        // (M.clock): durum yok, 60/120 Hz aynı. Hareketi azaltta kapalı.
        void HazirNefes(Athlete o, Match M)
        {
            if (hakem || M.reduce || kOmurga.Count == 0 || o.sw > 0 || !(o.prepA > .08f) || o.prepClip == null || cur == null || !Match.CLIP_HIT.ContainsKey(cur)) return;
            float sal; if (!Match.SALINIM.TryGetValue(cur, out sal)) sal = Match.SALINIM_V;
            float g = float.IsNaN(o.prepT) ? 1 : Mathf.SmoothStep(0, 1, (o.prepT - sal - .05f) / .1f), A = Mathf.Min(1, o.prepA) * g; if (A < 1e-3f) return;
            float f = M.clock * 1.6f * 2 * Mathf.PI + (isMe ? 0 : 1.7f);
            var t = kOmurga[0]; t.rotation = Quaternion.AngleAxis(1.5f * A * Mathf.Sin(f), yaw.right) * Quaternion.AngleAxis(1f * A * Mathf.Sin(f * .5f), yaw.up) * t.rotation;
        }
        // 1. adım (ana örneklemenin hemen ardından, ayak kilidinden önce): kayma D ve ağırlık w; kalça kaymanın yatay payının
        // UZAN_KALCA'sı kadar (en çok UZAN_KALCA_MAX) hedefe, hedef alçaksa aşağı. Ayaklar AyakKilit'te kalça kaymasını geri
        // alan IK ile yerinde kalır (kalça önden gider, ayak basılı). Kol, omurga ve bilek 2. adımda (UzanKol).
        bool uzanVar; float uzanW, temasIt; Vector3 uzanHedef, uzanKafaHedef, kalcaKay;
        void Uzan(Athlete o, Match M, float j)
        {
            uzanVar = uzanUst = uzanKavis = false; kalcaKay = Vector3.zero;
            TaniUzanW = 0; TaniUzanOnce = TaniUzanSonra = -1; TaniDirsek = 0; TaniUzanPay = 0;
            if (hakem || kafa == null || model == null) return;
            if (kKol == null) ZincirKur();
            if (kKol[3] == null || kKol[4] == null || kKol[5] == null) return;
            Vector3 hedef, D; float w; temasIt = 0; if (M.s != null && !M.s.dead && M.s.from != Kim) topHiz = HizW(M.s); if (yuzD == Vector3.zero) yuzD = yaw.forward;
            bool servis = M.s != null && M.s.serve && M.s.from == Kim;
            if (o.sw > 0 && o.tmN > 0)
            {
                float sig = (1 - o.sw) / Mathf.Max(.01f, o.swHiz); hedef = servis ? ServisTemasi(o) : KW(o.tmX, o.tmY, o.tmZ);
                if (o.tmN != uzanN) { uzanN = o.tmN; uzanS0 = sig; uzanD = hedef - kafa.position; TaniUzanOnce = uzanD.magnitude; if (M.s != null && M.s.from == Kim) yuzD = (HizW(M.s) - topHiz).normalized; }
                else if (sig - uzanS0 < 1e-4f) uzanD = hedef - kafa.position;   // vuruş donması: klip geçişi sürerken poz değişir, kayma her karede yeniden ölçülür (raket donmada toptan ~0,9 m kayıyordu)
                if (UstVurus(cur)) { float x = Mathf.Clamp01((sig - uzanS0) / UST_CIK); x = (1 - x) * Mathf.Sqrt(1 - x); uzanGeri = 0; UstHedef(hedef, x, x); return; }
                if (servis && !ElSirti(o.clip)) { ServisKavis(hedef, -(sig - uzanS0), 1 - Mathf.SmoothStep(0, 1, (sig - uzanS0) / SV_CIK)); kavisAn = sig - uzanS0; return; }
                if (servis) { float iv, ig; Itis(o.clip, out iv, out ig); temasIt = Mathf.Min(ig, iv * (sig - uzanS0)); } else temasIt = Mathf.Min(GERI_AL, GERI_HIZ * (sig - uzanS0));
                w = 1 - Mathf.SmoothStep(0, 1, (sig - uzanS0) / UZAN_CIK); D = uzanD;
                float ark = Vector3.Dot(D, yaw.forward); if (ark < 0) D -= yaw.forward * ark * Mathf.SmoothStep(0, 1, (sig - uzanS0) / UZAN_ARK);   // geriye çeken pay erken söner: el takipte yüze gelmesin
            }
            else if (o.svAnim != null)
            {
                yuzD = ServisYonu(o, M); topHiz = Vector3.zero; float iv, ig, kl = o.svAnim.d - o.svAnim.t; if (!ElSirti(o.svClip)) { ServisKavis(ServisTemasi(o), kl, Mathf.Sin(Mathf.Clamp01((SV_GIR - kl) / (SV_GIR - SV_TAM)) * Mathf.PI / 2)); return; }
                Itis(o.svClip, out iv, out ig); temasIt = -Mathf.Min(ig, iv * kl);
                hedef = ServisTemasi(o); w = Mathf.SmoothStep(0, 1, 1 - kl / SERVIS_GIR); D = hedef - kafa.position;
            }
            else if (KavisSurer(o)) return;
            else if (hazirKafa.HasValue && UzanHazir(o, M))
            {
                float tau = o.prepT; var I = M.icpt; hedef = KW(I.x, I.y, I.z); if (M.s != null && M.s.from != Kim) topHiz = HizW(M.s); yuzD = (BeklenenHiz(cur) - topHiz).normalized;
                if (UstVurus(cur))
                {   // Savruluş: raket temastan önce başın arkasında (UST_KUR° geride). Rakibin temas anı bellidir, son UST_SAVUR sn'de hızlanarak gelir;
                    // oyuncunun kaydırma anı bilinmez, raket kaydırana dek geride bekler ve temasta savrulur (ağır çekim iki kaydın arasını tamamlar).
                    w = UstOnAgirlik(o, M); float x = isMe ? 1 : Mathf.Clamp01(tau / UST_SAVUR); uzanGeri = UST_KUR * (1 - (1 - x) * (1 - x)); UstHedef(UstBekle(o, M), w * Mathf.Lerp(1, UST_EL, x), w); return;
                }
                w = tau >= 0 ? Mathf.SmoothStep(0, 1, (1 - tau / UZAN_GIR) * 1.5f) : 1 - Mathf.SmoothStep(0, 1, -tau / UZAN_CIK);
                temasIt = isMe ? -GERI_AL : -Mathf.Min(GERI_AL, GERI_HIZ * Mathf.Max(0, tau));   // raket topun gideceği yönün gerisinden gelir; oyuncunun kaydırma anı bilinmez, geride bekler
                float t = Mathf.Max(0, tau);   // gövdenin temastaki tahmini yeri: yumuşatılmış hızla τ ileri
                Vector3 kayma = KW(o.x + o.svx * t, o.y + o.svy * t, 0) + Vector3.up * j - transform.position;
                D = hedef - (yaw.TransformPoint(hazirKafa.Value) + kayma);
            }
            else return;
            if (w <= 1e-3f || D.sqrMagnitude < 1e-6f) return;
            uzanVar = true; uzanW = w; uzanHedef = hedef + yuzD * (temasIt - MANTAR); uzanKafaHedef = kafa.position + D * w;
            if (kHip != null)
            {
                kalcaKay = AltKalca(hedef, w);
                kHip.position += kalcaKay;
            }
        }
        // 2. adım: omurga eğimi (gereken açının UZAN_EGIM_PAY'ı, en çok UZAN_EGIM°), kol IK (el dünya dönüşünü korur), kalan
        // aralık için bilek: raket kafası el çevresinde hedefe döner (en çok UZAN_BILEK°; vuruşta bilek kırılması budur).
        void UzanKol()
        {
            if (!uzanVar || !uzanUst) ustVar = false; if (!uzanVar || uzanUst) altVar2 = false; if (!uzanVar) return; if (uzanUst) UstTemas(); else AltTemas();
        }

        // Üstten vuruşta temas (2026-12-23, koordinatör: sıçrayarak smaçta top tellere değmiyor, el kulağa iniyor). Core oyuncuyu topun
        // hep aynı yanına koyar (bot maçı: top 0,45 m sağda, 0,28 m önde), klipte ise raket temasta sola yatık: kafa 0,7–0,9 m solda.
        // Yalnız eli ötelemek yetmiyor, el başa giriyor. Burada el ile raket yönü birlikte çözülür: kafa merkezi topa oturur, kol
        // olabildiğince açık, el başın dışında ve önünde, ön kolla raket arası küçük. Top alçaksa (geç kaydırma) sıçrayış alçalır,
        // yüksekse yerdeki oyuncu küçük makas sıçrayışıyla uzanır. Kurallar ve topun yolu Core'da, değişmez.
        const float UST_GIR = .2f, UST_GEC = .3f, UST_CIK = .12f, UST_HOP = .68f, UST_TAVAN = .7f, UST_EN_AZ = 1.95f, UST_ARKA = .16f, UST_SAVUR = .04f, UST_KUR = 75f, UST_EL = .4f, UST_DON = 700f, UST_DONV = 3000f;
        readonly Dictionary<string, Vector4> vurusOmuz = new Dictionary<string, Vector4>(); float ustDj; bool uzanUst, ustVar; float uzanR, uzanGeri, ustGeri, ustDt, ustJ; Vector3 ustEl, ustF; public float TaniUstDj;
        bool UstGec(Match M) { return M.s != null && M.s.z > UST_EN_AZ; }
        // Temastan önceki hedef: tahmin; oyuncu geç kaydırıyorsa düşen top izlenir, raket hemen arkasında bekler.
        Vector3 UstBekle(Athlete o, Match M)
        {
            var I = M.icpt; if (o.prepT >= 0) return KW(I.x, I.y, I.z);
            return KW(M.s.x, M.s.y, Mathf.Max(UST_EN_AZ, M.s.z)) - yaw.forward * (UST_ARKA * Mathf.Clamp01(-o.prepT / .06f));
        }
        float UstOnAgirlik(Athlete o, Match M)
        {
            if (o.prepT >= 0) return Mathf.SmoothStep(0, 1, 1 - o.prepT / UST_GIR);
            return M.s == null ? 0 : Mathf.SmoothStep(0, 1, (M.s.z - (UST_EN_AZ - .25f)) / .25f) * (1 - Mathf.SmoothStep(0, 1, (-o.prepT - UST_GEC + .08f) / .08f));
        }
        void UstHedef(Vector3 hedef, float w, float wr)
        {
            if (w <= 1e-3f) return; uzanR = wr; uzanVar = uzanUst = true; uzanW = w; hedef -= yuzD * MANTAR; uzanHedef = uzanKafaHedef = hedef;
            Transform S = kKol[3], E = kKol[4], H = kKol[5]; float A = (E.position - S.position).magnitude + (H.position - E.position).magnitude, L = (kafa.position - H.position).magnitude;
            Vector3 d = hedef - S.position; float n = d.magnitude, tam = (A + L) * .985f; if (n < 1e-3f) return;
            Vector3 k = d * ((n - tam) / n) * w; float az = 0;   // yetişmiyorsa kalça topa kayar, top alçaksa dizler kırılır
            if (n < tam) { k = Vector3.zero; az = Mathf.Min(UZAN_KALCA_MAX, tam - n) * w; if (transform.position.y > .1f) az = 0; }
            Vector3 y = new Vector3(k.x, 0, k.z); if (y.magnitude > UZAN_KALCA_MAX) y = y.normalized * UZAN_KALCA_MAX;
            kalcaKay = y - Vector3.up * az; if (kHip != null) kHip.position += kalcaKay;
        }
        float UstYukselt(Athlete o, Match M, string clip, float j, float dt)
        {
            float istek = 0; Vector4 v; ustDt = dt;
            if (!hakem && kafa != null && (UstVurus(clip) || Match.BhUst(clip)) && (vurusOmuz.ContainsKey(clip) || KafaVurusta(clip).HasValue) && vurusOmuz.TryGetValue(clip, out v))
            {
                float w = 0, t = 0; Vector3 T = Vector3.zero; bool servis = M.s != null && M.s.serve && M.s.from == Kim;
                if (o.sw > 0 && o.tmN > 0 && !servis) { T = KW(o.tmX, o.tmY, o.tmZ); t = (1 - o.sw) / Mathf.Max(.01f, o.swHiz); w = 1; }
                else if (o.sw <= 0 && !float.IsNaN(o.prepT) && o.prepT < UST_GIR && o.prepT > -UST_GEC && M.icpt != null && M.icpt.who == Kim && M.s != null && !M.s.dead && M.s.from != Kim) { T = UstBekle(o, M); w = UstOnAgirlik(o, M); }
                if (w > 0)
                {
                    Vector3 om = yaw.TransformPoint(new Vector3(v.x, v.y, v.z)) - transform.position, kok = KW(o.x, o.y + yerAc * (isMe ? 1 : -1), 0); float yx = T.x - kok.x - om.x, yz = T.z - kok.z - om.z, r = v.w * .88f, h = T.y - om.y - Mathf.Sqrt(Mathf.Max(.2f, r * r - yx * yx - yz * yz));
                    h = Mathf.Clamp(h, 0, o.jump > 0 ? UST_TAVAN : UST_HOP) - 4.9f * t * t; istek = (Mathf.Max(0, h) - j) * w;
                }
            }
            ustDj = Mathf.Abs(j - ustJ) > .2f ? istek : Mathf.MoveTowards(ustDj, istek, dt * Match.GORSEL_YUKSELIS); ustJ = j;   // Core kaydırma anında gövdeyi bir karede tepeye koyar: geç topta fazlası hiç görünmesin
            if (j + ustDj < 0) ustDj = -j; TaniUstDj = ustDj; return ustDj;
        }
        void UstTemas()
        {
            Transform S = kKol[3], E = kKol[4], H = kKol[5]; Vector3 T = uzanHedef, s0 = S.position, up = yaw.up, ri = yaw.right, fw = yaw.forward; float w = uzanW;
            if (kOmurga.Count > 0)
            {   // omurga: kol tam açıkken yetişmiyorsa topa doğru eğilir
                Vector3 g = kOmurga[0].position, a = s0 - g; float tam0 = ((E.position - s0).magnitude + (H.position - E.position).magnitude + (kafa.position - H.position).magnitude) * .985f, eks = (T - s0).magnitude - tam0;
                if (eks > .005f)
                {
                    Vector3 b = a + (T - s0).normalized * eks, ek = Vector3.Cross(a, b); float th = Mathf.Min(Vector3.Angle(a, b), UZAN_EGIM) * w;
                    if (ek.sqrMagnitude > 1e-8f && th > .01f) { int n = Mathf.Min(2, kOmurga.Count); for (int i = 0; i < n; i++) kOmurga[i].rotation = Quaternion.AngleAxis(th / n, ek.normalized) * kOmurga[i].rotation; }
                }
            }
            s0 = S.position; float la = (E.position - s0).magnitude, lb = (H.position - E.position).magnitude, A = la + lb; Vector3 r0 = kafa.position - H.position; float L = r0.magnitude; if (L < 1e-4f) return; r0 /= L;
            Vector3 d = T - s0; float n0 = d.magnitude; if (n0 < 1e-3f) return; Vector3 u = d / n0;
            if (!basKuruldu) BasKur(); float olc = kHead != null ? kHead.lossyScale.x : 1, R = basR * olc; Vector3 mc = kHead != null ? kHead.TransformPoint(basYerel) : s0;
            bool savrul = ustGeri > 1 && uzanGeri < .1f;   // temas karesi: raket başın arkasından tek karede gelir, bekleyişin çözümüne bağlı kalmaz
            Vector3 e1 = Vector3.ProjectOnPlane(ri + fw * .6f, u).normalized, e2 = Vector3.Cross(u, e1), kutup = ri + fw * .25f - up * .2f, eniyi = s0 + u * Mathf.Min(n0, A * .985f); float enk = float.MaxValue; ElKur();
            if (n0 < (A + L) * .985f)
                for (int i = 0; i < 9; i++)
                {
                    float a = A * (.985f - .06f * i), x = (n0 * n0 + a * a - L * L) / (2 * n0), y2 = a * a - x * x; if (y2 < 0) continue; float y = Mathf.Sqrt(y2);
                    for (int k = 0; k < 16; k++)
                    {
                        float fi = k * Mathf.PI / 8; Vector3 h = s0 + u * x + (e1 * Mathf.Cos(fi) + e2 * Mathf.Sin(fi)) * y, hr = (T - h) / L, dir = DirsekYeri(s0, h, la, lb, kutup), on = (h - dir).normalized;
                        float g1 = R + TAKIP_BOSLUK - (h - mc).magnitude, g2 = R + kolKalin * olc - ((h + dir) * .5f - mc).magnitude, g3 = R + .05f - (h + hr * (L * .2f) - mc).magnitude;
                        float c = i * .12f + 12 * (Mathf.Max(0, g1) + Mathf.Max(0, g2) + Mathf.Max(0, g3)) + .25f * (1 - Vector3.Dot((h - s0).normalized, (up + fw * .35f + ri * .15f).normalized));
                        if (ustVar && !savrul) c += (h - s0 - (ri * ustEl.x + up * ustEl.y + fw * ustEl.z)).magnitude * .8f;   // önceki karenin çözümüne yakın kal
                        if (c >= enk) continue; Vector3 f; c += ElCoz(on, (s0 - dir).normalized, hr, Vector3.up, 0, enk - c, out f);
                        if (c < enk) { enk = c; eniyi = h; }
                    }
                }
            Vector3 rf = (T - eniyi).normalized; if (uzanGeri > .1f) rf = Quaternion.AngleAxis(-uzanGeri, ri) * rf; Vector3 hd = Vector3.Lerp(H.position, eniyi, w), rd = Vector3.Slerp(r0, rf, uzanR).normalized; var rot = H.rotation;
            Vector3 eo = hd + rd * (L * .12f), bd = eo - mc; float bu = bd.magnitude, gr = Mathf.Clamp01(uzanGeri / UST_KUR * 2), eb = R + TAKIP_BOSLUK + .06f; if (bu < eb && bu > 1e-3f) hd += bd * ((eb / bu - 1) * Mathf.Min(1, w * 9) * gr);   // kliple çözüm arasındaki yolda da el ve sap yüzün dışında (beklerken el ağzın önündeydi)
            Vector3 kut0 = E.position - (s0 + H.position) * .5f; if (kut0.sqrMagnitude > 1e-6f) kut0.Normalize(); else kut0 = kutup.normalized;
            IK(S, E, H, hd, Vector3.Slerp(kut0, kutup.normalized, w)); H.rotation = Quaternion.FromToRotation(r0, rd) * rot;
            {   // yüz: raket kendi ekseninde topun yönüne döner (ElCoz); önceki kareden en çok UST_DON (savruluşta UST_DONV) °/sn uzaklaşır, yoksa iki
                // eşit çözüm arasında gidip geliyor, ağır çekimde bilek ve raket yüzü titriyordu
                Vector3 f, on = (H.position - E.position).normalized, su = (S.position - E.position).normalized, f0 = ustVar ? Vector3.ProjectOnPlane(yaw.rotation * ustF, rd).normalized : Vector3.zero;
                ElCoz(on, su, rd, f0, ustVar && !savrul ? .3f : 0, float.MaxValue, out f);
                if (ustVar && !savrul) { float fa = Vector3.Angle(f0, f), fs = Mathf.Max(1, (uzanGeri > UST_KUR * .98f ? UST_DON : UST_DONV) * ustDt); if (fa > fs) f = Vector3.Slerp(f0, f, fs / fa).normalized; }
                H.rotation = ElDon(rd, f); H.rotation = Quaternion.Slerp(Quaternion.FromToRotation(r0, rd) * rot, H.rotation, Mathf.Clamp01(w * 4)); OnKolPay(rot); ustF = YawYerel(f);
                Vector3 es = eniyi - s0; ustEl = new Vector3(Vector3.Dot(es, ri), Vector3.Dot(es, up), Vector3.Dot(es, fw)); ustVar = true; ustGeri = uzanGeri;
            }
            TaniUzanW = w; TaniBilek = Vector3.Angle(H.position - E.position, rd); TaniUzanSonra = (uzanHedef - kafa.position).magnitude;
        }
        static Vector3 DirsekYeri(Vector3 a, Vector3 c, float la, float lb, Vector3 kutup)
        {
            Vector3 d = c - a; float L = Mathf.Clamp(d.magnitude, Mathf.Abs(la - lb) + 1e-3f, la + lb - 1e-3f); Vector3 u = d.normalized; float ca = Mathf.Clamp((la * la + L * L - lb * lb) / (2 * la * L), -1, 1);
            return a + u * (la * ca) + Vector3.ProjectOnPlane(kutup, u).normalized * (la * Mathf.Sqrt(1 - ca * ca));
        }

        // Takip yolu (2026-12-23, yasin: "bilek de insan anatomisinin dışına çıkmasın", "fizik ve eklemlere dikkat"): üstten vuruşta temastan sonra
        // el ve sap yüzün önünden, yer yer içinden geçiyordu (ölçüm tool/karakter/vurus_yolu/takip.py: sap 10 cm içeride). El artık başın çevresinde
        // en az TAKIP_BOSLUK aralıkla, önden dolanıp öbür kalçaya iner: el ortası, sapın ucu ve sapın önü baş küresinin dışında kalacak kadar
        // el ötelenir (dirsek yönü ve elin dünya dönüşü korunur). Temas anında sıfır, TAKIP_GIR sn'de açılır. Durum yok, ayırma yok.
        const float TAKIP_BOSLUK = .09f, TAKIP_GIR = .025f, TAKIP_BILEK = 60f; public float TaniTakip; Quaternion elYerel = Quaternion.identity;
        void TakipYolu(Athlete o)
        {
            TaniTakip = 0; if (hakem || o.sw <= 0 || o.sw >= 1 || cur == null || !UstVurus(cur) || kafa == null || kKol == null || kHead == null) return;
            if (!basKuruldu) BasKur(); if (basR <= 0) return;
            Transform S = kKol[3], E = kKol[4], H = kKol[5]; if (S == null || E == null || H == null) return;
            float olc = kHead.lossyScale.x, w = Mathf.SmoothStep(0, 1, (1 - o.sw) / Mathf.Max(.01f, o.swHiz) / TAKIP_GIR), R = basR * olc + TAKIP_BOSLUK; if (w < .01f) return;
            float sap = Quaternion.Angle(elYerel, H.localRotation), sin = Mathf.Lerp(180, TAKIP_BILEK, w); if (sap > sin) H.localRotation = Quaternion.Slerp(elYerel, H.localRotation, sin / sap);   // el dünya dönüşünü koruyunca bilek ters dönüyordu (maskot, baş arkası: tek karede 150°)
            Vector3 mc = kHead.TransformPoint(basYerel), r = kafa.position - H.position, h0 = H.position, kay = Vector3.zero; float boy = r.magnitude; if (boy < 1e-4f) return; r /= boy;
            for (int tur = 0; tur < 6; tur++)
            {
                float en = 0; Vector3 n = Vector3.zero;
                for (int i = 0; i < 4; i++)
                {
                    Vector3 v = h0 + kay + r * (boy * (i == 0 ? 0 : i == 1 ? -.1f : i == 2 ? .12f : .28f)) - mc; float d = R - v.magnitude; if (d <= en) continue;
                    en = d; v += yaw.forward * (.35f * R); n = v.sqrMagnitude > 1e-8f ? v.normalized : yaw.forward;   // itme öne yatık: el yüzün yanına değil önüne açılır
                }
                if (en < .002f) break; kay += n * en;
            }
            if (kay.sqrMagnitude < 1e-7f) return; TaniTakip = kay.magnitude * w;
            Vector3 orta = (S.position + h0) * .5f, kutup = E.position - orta; var rot = H.rotation;
            IK(S, E, H, h0 + kay * w, kutup.sqrMagnitude > 1e-6f ? kutup : yaw.right - yaw.up); H.rotation = rot;
        }

        // Robot: üstten vuruşta kol dümdüz uzanınca ön kol, yuvarlak başın yanındaki kulak vidasından 3–6 cm içeri giriyordu; dirseği
        // döndürmek düz kolda işe yaramaz. Baş temasta vuran kola doğru KULAK_DON derece döner (bakış yönü de o taraf), kulak geriye çekilir.
        const float KULAK_DON = 22f;
        static readonly HashSet<string> IRI_BAS = new HashSet<string> { "robot", "kedi", "panda", "tavsan", "hamambocegi", "hamambocegi_erkek" };   // iri başlı maskotlar: aynı köşe, kulak ya da yanak
        void BasCekil(Athlete o, float ph, Quaternion basKlip)
        {
            if (hakem || kHead == null || !IRI_BAS.Contains(PrefabAdi ?? "") || cur == null || !UstVurus(cur)) return;
            float hit; if (!Match.CLIP_HIT.TryGetValue(cur, out hit)) return;
            float w = o.sw > 0 ? 1 - Mathf.SmoothStep(0, 1, ((1 - o.sw) / Mathf.Max(.01f, o.swHiz) - .07f) / .13f) : Mathf.SmoothStep(0, 1, (ph - (hit - .16f)) / .14f); if (w < .01f) return;
            kHead.rotation = Quaternion.Slerp(kHead.rotation, Quaternion.AngleAxis(KULAK_DON, yaw.up) * basKlip, w);
        }

        // Üstten vuruş kolu (yasin 13 Kas: "raket sallama gerçekçi durmuyor, anatomik olarak"). Klip şeridinde (r163
        // oyuncak_klip_clear) clear/smaç boyunca sağ el göğüs hizasında kalıyor, raket bilek çevresinde pervane gibi dönüyordu:
        // ortak iskelette pişen kol açıları tıknaz gövdede (kısa kol, büyük baş) eli omuzun üstüne çıkaramıyor. Gerçek üstten
        // vuruşta (clear, smaç, drop, sıçrayarak smaç, kafa arkası) dirsek omuz hizasına kalkar, el başın yanına/arkasına gider
        // (yay), temasta kol başın üstünde uzanır; serbest sol kol hazırlıkta topu gösterir, temasta aşağı çekilir (gövde döner).
        // Katman: el, sağ omuzdan kol boyuna oranlı hedefe iki kemik IK ile taşınır, dirsek dışa; el DÜNYA dönüşü korunur (raket
        // klibin yönünde kalır, temasta dik). Yalnız el hedefin altındaysa çalışır (kolu zaten yukarıda olan model etkilenmez).
        // Ağırlık temas kesrine göre: hazırlıkta açılır, temastan kısa süre sonra söner (takip klibin kendisi). Uzanma katmanı
        // bu pozdan ölçer (KafaVurusta da katmanı uygular), temas kuralı Core'da değişmez. Hareketi azalt: aynı (poz, hareket değil).
        static bool UstVurus(string c) { return c == "clear" || c == "smash" || c == "drop" || c == "jump" || c == "rth"; }
        public float TaniUstKol;
        void UstKol(string clip, float ph, float agirlik)
        {
            TaniUstKol = 0;
            if (hakem || clip == null || !UstVurus(clip) || anim == null) return;
            if (kKol == null) ZincirKur(); if (kKol == null) return;
            if (kKol[5] != null) elYerel = kKol[5].localRotation;   // klibin bileği (TakipYolu sapmayı buna göre sınırlar)
            float hit; if (!Match.CLIP_HIT.TryGetValue(clip, out hit)) return;
            float w = Mathf.SmoothStep(0, 1, (ph - (hit - .4f)) / .25f) * (1 - Mathf.SmoothStep(0, 1, (ph - (hit + .06f)) / .22f)) * agirlik;
            if (w < .01f) return;
            Vector3 up = yaw.up, ri = yaw.right, fw = yaw.forward;
            Transform S = kKol[3], E = kKol[4], H = kKol[5];
            if (S != null && E != null && H != null)
            {
                float L = (E.position - S.position).magnitude + (H.position - E.position).magnitude;
                float s = Mathf.SmoothStep(0, 1, (ph - (hit - .2f)) / .2f);   // 0 = geri yay (el başın arkasında), 1 = temas (yukarıda uzanık)
                float s2 = Mathf.SmoothStep(0, 1, (ph - hit) / .13f);   // temastan sonra: el önde uzanıp iner (2026-12-23; hedef temas yüksekliğinde kalıyor, el yüzün önünde asılı duruyordu)
                Vector3 geri = S.position + up * L * .5f + ri * L * .12f - fw * L * .12f, temas = S.position + up * L * (.86f - .46f * s2) + ri * L * (.1f - .12f * s2) + fw * L * (.22f + .6f * s2);
                Vector3 hedef = Vector3.Lerp(geri, temas, s), d = hedef - H.position;
                float alt = Vector3.Dot(d, up); float k = Mathf.Lerp(Mathf.Clamp01(alt / (.15f * L)), 1, (ph - hit) / .06f) * w;   // temasa dek: el zaten hedef yüksekliğindeyse dokunma; sonra yayı izle
                if (k > .01f)
                {
                    var rot = H.rotation;
                    IK(S, E, H, H.position + d * k, ri - fw * .2f);   // dirsek dışa (yana), hafif geride
                    H.rotation = rot; TaniUstKol = k;
                }
            }
            Transform LU = kKol[0], LE = kKol[1], LH = kKol[2];
            if (LU != null && LE != null && LH != null)
            {   // serbest kol: hazırlıkta topa doğru yukarı-öne, temasa yaklaşırken aşağı (gövdeye) çekilir
                float L = (LE.position - LU.position).magnitude + (LH.position - LE.position).magnitude;
                float g = w * (1 - Mathf.SmoothStep(0, 1, (ph - (hit - .12f)) / .14f));
                if (g > .01f) IK(LU, LE, LH, Vector3.Lerp(LH.position, LU.position + up * L * .62f + fw * L * .5f - ri * L * .08f, g), -ri - fw * .2f);
            }
        }

        // Kısa/flick servis duruşunda eller çeneden aşağıda (2026-10-28, ekran turu r44 model_mac_*): klipler ortak iskelette
        // göğüs hizasında tutuşla pişirilir; tıknaz oyuncakta (kısa gövde, büyük baş) aynı açılar sağ eli çeneye, raket sapını
        // yüzün önüne getiriyordu. El, sağ omuzdan SERVIS_EL_PAY (dünya m) aşağıya inene kadar iki el birlikte (tüy sol elde,
        // raket–top ilişkisi korunur) iki kemik IK ile indirilir; el dünya dönüşleri korunur. Gerçekçi ve Sade'de el zaten
        // aşağıda (inme 0). Yalnız görünüm: servis temas noktası ve süresi Core'da.
        const float SERVIS_EL_PAY = .12f; public float TaniServisIn;
        void ServisEller()
        {
            TaniServisIn = 0;
            if (hakem || kKol == null || (cur != "serve_bh" && cur != "serve_flick")) return;
            Transform rS = kKol[3], rE = kKol[4], rH = kKol[5]; if (rS == null || rE == null || rH == null) return;
            float d = rH.position.y - (rS.position.y - SERVIS_EL_PAY); if (d <= 1e-3f) return;
            Vector3 asagi = -yaw.up * (d * (1 - (uzanVar ? uzanW : 0)));   // temasta raket topa gider (AltTemas)
            for (int s = 1; s >= 0; s--)
            {
                Transform S = kKol[s * 3], E = kKol[s * 3 + 1], H = kKol[s * 3 + 2]; if (S == null || E == null || H == null) continue;
                Vector3 orta = (S.position + H.position) * .5f, kutup = E.position - orta; var rot = H.rotation;
                IK(S, E, H, H.position + asagi, kutup.sqrMagnitude > 1e-6f ? kutup : -yaw.up); H.rotation = rot;
            }
            TaniServisIn = d;
        }

        // İmza vuruşu hazırlığı (2026-10-26, Core/Imza; tasarım §3.3 kural 1): raket kafasında imzanın renginde ışık küresi +
        // nokta ışık (poz Match.Prep'te tutulur, ses Sfx.Imza'da: anlam yalnız renkle verilmez). Hareketi azaltta ışık sabit
        // kalır; parlama (ilk an büyüyüp küçülme) ve nabız kalkar. Mermi drive'da gövde 12 cm eğilir (yere eğilir).
        Transform imzaKure; Light imzaIsik; Material imzaMat; float imzaA, imzaYas; string imzaRenkId;
        // Aldatma halkası (2026-12-16, yasin "Renkli halka yap"; RaketSekil.KafaHalkasi): aldatmanın rengi yoktu, beyaz küre
        // kafayı kaplıyordu. Aldatma hazırlığında küre yerine çerçevenin dışında Aldatma.RENK halka yanar, nokta ışık o renkte.
        Transform halka; Material halkaMat; Mesh halkaAg; Renderer imzaR; static Texture2D halkaDoku;
        public bool ImzaGorunur { get { return imzaA > 0.001f; } }
        public string ImzaGorunum = "yok";   // ekran turu: "halka" ya da "yok" (halka kurulamadıysa "halka_yok": yalnız ışık yanar)
        // 2026-11-16 inceleme (fikir 22:05 #1): küre + toplamalı malzeme + nokta ışık ilk imza hazırlığında, ralli ortasında
        // kuruluyordu; Metal ışık geçişini ve malzemeyi o karede derleyip telgrafın ilk karelerini takıltıyordu. Patron rakipte
        // (GameRoot.Kur, perde kapalıyken) önceden kurulur ve birkaç kare neredeyse saydam çizilir (Fx.Isit deseni).
        int imzaIsitKare = -10;
        public void ImzaIsit()
        {
            if (hakem || imzaKure != null) return;
            ImzaKur(); imzaIsitKare = Time.frameCount; imzaKure.gameObject.SetActive(true);
            var c = Color.white; c.a = .004f; Kit.AdditiveRenk(imzaMat, c); imzaIsik.color = Color.white; imzaIsik.intensity = .01f; imzaA = 0;
        }
        void ImzaKur()
        {
            imzaMat = Kit.Additive(Color.white);
            var g = Kit.Prim(PrimitiveType.Sphere, "imza_isik", kafa != null ? kafa : (model != null ? model : transform), kafa != null ? Vector3.zero : new Vector3(.35f, 1.5f, 0), Vector3.one * .32f, imzaMat);
            var col = g.GetComponent<Collider>(); if (col != null) Destroy(col);
            var r = g.GetComponent<Renderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            imzaKure = g.transform; if (kafa != null) imzaKure.localScale = Vector3.one * (.32f / Mathf.Max(.01f, kafa.lossyScale.x));
            imzaIsik = g.AddComponent<Light>(); imzaIsik.type = LightType.Point; imzaIsik.range = 2.2f; imzaIsik.shadows = LightShadows.None;
        }
        public string TestImza;   // ekran turu (EkranTuruKordaj, halka fazı): imza hazırlığı sürekli açık, bu kimlikle
        void ImzaIsik(Athlete o, bool reduce, float dt)
        {
            string imzaId = TestImza ?? o.imzaId;
            bool on = !hakem && (TestImza != null || (o.imzaT > 0 && o.imzaId != null));
            if (!on && imzaKure == null) return;
            if (imzaKure == null) ImzaKur();
            if (!on && Time.frameCount - imzaIsitKare <= 2) return;   // ısıtma çizimi birkaç kare sürsün
            if (on && imzaRenkId != imzaId)
            {
                // 2026-12-17 (yasin: "raket headinde beyaz hala çiziyor bazı koşullarda"): patron imzaları da halkayla. Küre (.32 m,
                // eklemeli, alfa .9) kafanın tamamını örtüyordu; açık imza renklerinde (duvarblok #7ad7ff, golgeflick #5cf0c8) eklemeli
                // doygunlukla kafa beyaz bir disk oluyordu. Aldatmada olduğu gibi renk çerçevenin dışında, kafa içi hep açık.
                imzaRenkId = imzaId; bool hile = imzaId == "aldatma";
                var b = KariyerVeri.Imza(imzaId); var c = ImzaRenk(hile ? Aldatma.RENK : (b != null ? b.renk : null));
                Kit.AdditiveRenk(imzaMat, c); imzaIsik.color = c; imzaYas = 0;
                if (HalkaKur()) { Kit.AdditiveRenk(halkaMat, c); ImzaGorunum = "halka"; } else ImzaGorunum = "halka_yok";
            }
            imzaA = Mathf.MoveTowards(imzaA, on ? 1 : 0, dt / .08f); imzaYas += dt;
            bool gor = imzaA > 0.001f, halkada = ImzaGorunum == "halka";
            if (imzaR == null) imzaR = imzaKure.GetComponent<Renderer>(); imzaR.enabled = false;   // küre maçta hiç çizilmez (kafanın üstünü örter); nokta ışık (aynı nesnede) yanar
            imzaKure.gameObject.SetActive(gor); if (halka != null) halka.gameObject.SetActive(gor && halkada);
            if (!gor) { imzaRenkId = null; ImzaGorunum = "yok"; return; }
            float puls = reduce ? 1 : 1 + .18f * Mathf.Sin(imzaYas * 18) + Mathf.Max(0, .6f * (1 - imzaYas / .15f));   // nabız + ilk parlama
            if (halkada)
            {   // halka boy değiştirmez (kafanın etrafında sabit), yalnız parlaklığı nabız atar
                var hc = Kit.AdditiveRenk(halkaMat); hc.a = Mathf.Min(1, .85f * imzaA * puls); Kit.AdditiveRenk(halkaMat, hc);
                imzaIsik.intensity = 1.4f * imzaA * (reduce ? 1 : puls);
            }
            else
            {
                var cc = Kit.AdditiveRenk(imzaMat); cc.a = .9f * imzaA; Kit.AdditiveRenk(imzaMat, cc);
                float s0 = kafa != null ? .32f / Mathf.Max(.01f, kafa.lossyScale.x) : .32f; imzaKure.localScale = Vector3.one * s0 * puls * imzaA;
                imzaIsik.intensity = 2.2f * imzaA * (reduce ? 1 : puls);
            }
            if (imzaId == "mermi" && on) transform.position += Vector3.down * .12f * imzaA;
        }

        // İmza rengi: beyaza yakın ya da tanımsız renk halkayı da beyaz bir çizgi yapardı; doygunluğu düşükse aldatmanın altını.
        public static Color ImzaRenk(string hex)
        {
            var c = hex != null ? Kit.Hex(hex) : Color.white; float h, sa, v; Color.RGBToHSV(c, out h, out sa, out v);
            return sa < .35f ? Kit.Hex(Aldatma.RENK) : c;
        }
        bool HalkaKur()
        {
            if (halka != null) return true; if (model == null) return false;
            if (halkaAg == null) halkaAg = RaketSekil.KafaHalkasi(model, kafaId); if (halkaAg == null) return false;
            Transform telT = null;
            foreach (var r in model.GetComponentsInChildren<Renderer>(true)) if (Etiket(r.gameObject.name) == "tel") { telT = r.transform; break; }
            if (telT == null) return false;
            if (halkaDoku == null)
            {   // enine bant (uv.y 0 iç kenar = çerçeve borusunun ekseni, 1 dış kenar): içte dolu, dışa doğru söner (RaketSekil.HalkaProfil)
                halkaDoku = new Texture2D(1, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "aldatma_halka" };
                var px = new Color32[32]; for (int i = 0; i < 32; i++) { byte g = (byte)(255 * RaketSekil.HalkaProfil((i + .5f) / 32f)); px[i] = new Color32(g, g, g, g); }
                halkaDoku.SetPixels32(px); halkaDoku.Apply(false, true);
            }
            halkaMat = Kit.Additive(Color.white, halkaDoku);
            var g2 = new GameObject("aldatma_halka"); g2.transform.SetParent(telT, false);
            g2.AddComponent<MeshFilter>().sharedMesh = halkaAg;
            var mr = g2.AddComponent<MeshRenderer>(); mr.sharedMaterial = halkaMat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; mr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            halka = g2.transform; g2.SetActive(false); return true;
        }

        // Ayak kilidi (2026-10-26 gece, build 40 incelemesi; 3d-animator "pin the feet"). Faz yolla ilerlese de yerdeki ayak
        // kayıyordu: (1) kliplerde basan ayağın geriye gidişi döngü boyunca sabit değil ve adım ölçüsünden ~%10 kısa (Blender'da
        // FBX'ten ölçüm: fwd sol 0,81 / sağ 0,69 birim/döngü, json 0,82), (2) boşta, hazırlık ve vuruş pozları yerinde durur,
        // gövde ise 0,3–1 m/sn kayabilir, (3) klip geçişlerinde harmanlama ayağı sürükler. Unity izinde (ekran turu r31) ayak
        // işindeki yerdeki ayak gövde hızının %20–50'siyle kayıyordu. Çözüm, spor oyunlarının olağanı: ayak yere değdiği karede
        // dünya konumu kilitlenir, yerde kaldıkça iki kemik IK (uyluk–baldır) bileği orada tutar; ayak kalkınca ya da kilit
        // KILIT_MAX'tan fazla gerilirse (bacak gerilip diz kilitlenmesin) bırakılır ve fark KILIT_BIRAK hızıyla söner (pop yok).
        // Bileğin dünya dönüşü animasyondaki gibi kalır (taban açısı klipten). Yerde sayılma: bilek, boşta pozundaki
        // yüksekliğinin KILIT_Y kadar üstüne kadar. Havadayken (sıçrama, split hop) bilek yükseldiği için kendiliğinden kapalı.
        // Oyun kuralı değil; vuruş menzili Core'da. Kemikler bulunamazsa hiçbir şey yapılmaz.
        // Bırakılış (2026-12-28, yasin: "akıcılık"): fark üstel sönüyordu, yani en hızlı ilk karede; gerilmiş bacakta diz bir karede ~40° kırılıp ayak 10 cm
        // atlıyordu (iki oyuncuda dakikada ~35). Fark artık KILIT_SURE içinde yumuşak başlar, yumuşak biter; bacak boyunu aşan kilit de beklemeden
        // bırakılır, tam gerilmeye yaklaşan bacak son %6'yı yavaşlayarak açar (BacakBoy): diz kilitlenip geri fırlamaz.
        const float KILIT_Y = .025f, KILIT_MAX = .28f, KILIT_SURE = .12f, BACAK_YUM = .94f;
        readonly Vector3[] kilitB = new Vector3[2]; readonly float[] kilitU = { 1, 1 };
        static Vector3 BacakBoy(Vector3 kalca, Vector3 hedef, float boy) { Vector3 d = hedef - kalca; float n = d.magnitude, q = n / Mathf.Max(1e-3f, boy); if (q <= BACAK_YUM) return hedef; const float k = .995f - BACAK_YUM; return kalca + d * ((BACAK_YUM + k * (1 - Mathf.Exp(-(q - BACAK_YUM) / k))) * boy / n); }
        float[] bilek0; readonly Vector3[] kilitP = new Vector3[2], kilitO = new Vector3[2]; readonly bool[] kilitli = new bool[2];
        void AyakKilit(float dt)
        {
            if (hakem || model == null || kThigh.Count == 0) return;
            if (kBacak == null) ZincirKur();
            if (bilek0 == null) return;
            for (int i = 0; i < 2; i++)
            {
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) continue;
                float boy = (kn.position - th.position).magnitude + (ft.position - kn.position).magnitude; Vector3 A = ft.position - kalcaKay; bool yerde = A.y < bilek0[i] + KILIT_Y;   // A: kalça kaymasından önceki (klibin) ayak yeri
                if (yerde && !kilitli[i] && kilitO[i].sqrMagnitude < 1e-6f) { kilitli[i] = true; kilitP[i] = A; }
                else if (yerde && !kilitli[i]) { kilitli[i] = true; kilitP[i] = A + kilitO[i]; }   // bırakılış sönmeden yeniden bastı: kaldığı yerden
                Vector3 O = Vector3.zero;
                if (kilitli[i])
                {
                    O = new Vector3(kilitP[i].x - A.x, 0, kilitP[i].z - A.z);
                    // Gerilince bırakılır, fark söner; yarım metreden büyükse gövde ışınlandı (servis dizilişi): ayak hemen yerine.
                    if (!yerde || O.magnitude > KILIT_MAX || (A + O - th.position).magnitude > boy * 1.03f && O.magnitude > .02f) { kilitli[i] = false; kilitO[i] = O.magnitude > .5f ? Vector3.zero : O; kilitB[i] = O = kilitO[i]; kilitU[i] = 0; }
                    else kilitO[i] = O;
                }
                else { float u = kilitU[i] = Mathf.Min(1, kilitU[i] + dt / KILIT_SURE); O = kilitO[i] = kilitB[i] * (1 - u * u * (3 - 2 * u)); }
                Vector3 B = BacakBoy(th.position, A + O, boy);
                if (O.sqrMagnitude < 1e-8f && kalcaKay.sqrMagnitude < 1e-8f && (B - A).sqrMagnitude < 1e-8f) continue;
                var rot = ft.rotation; Vector3 kutup = kn.position - (th.position + A) * .5f;
                IK(th, kn, ft, B, kutup.sqrMagnitude > 1e-6f ? kutup : yaw.forward);
                ft.rotation = rot;
            }
        }
        public float TaniKilit { get { return (kilitli[0] ? 1 : 0) + (kilitli[1] ? 2 : 0); } }

        // Tanı (yalnız ekran turu, EkranTuru animasyon izi; 2026-10-26 gece): gösterilen klip, alt katman ağırlığı, iki ayak
        // bileğinin ve sağ elin dünya konumu, raket sapının ele uzaklığı. Ayak kayması = yerdeki ayağın kareler arası yatay
        // hızı; raket kayması = sapın el kemiğinden uzaklığı (rijit parça elle birlikte gitmeli). Oyunda çağıran yok.
        public string TaniKlip { get { return cur; } }
        // Klip geçişi tanısı (2026-10-27 performans turu 2; ekran turu "perf_gecis"): değişim, geçiş sürerken değişim, tek karede
        // düşen poz ağırlığının toplamı ve %25'i aşan düşüş (pop) sayısı. Oyunda okuyan yok.
        public int TaniDegisim, TaniAra, TaniPop; public float TaniDusen;
        public float TaniAlt { get { return altW; } }
        public float TaniFaz { get { return lastPh; } }
        public Vector3 TaniKafa { get { return kafa != null ? kafa.position : Vector3.zero; } }   // raket kafası (tel yüzeyinin merkezi)
        Transform raketSap;
        public bool TaniAyak(out Vector3 sol, out Vector3 sag, out Vector3 el, out float sapEl)
        {
            sol = sag = el = Vector3.zero; sapEl = -1;
            if (model == null || kThigh.Count == 0) return false;
            if (kBacak == null) ZincirKur();
            if (raketSap == null) foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (t.name.StartsWith("raket_sap")) { raketSap = t; break; }
            if (kBacak[2] == null || kBacak[5] == null) return false;
            sol = kBacak[2].position; sag = kBacak[5].position;
            var h = kKol[solak ? 2 : 5]; if (h != null) { el = h.position; if (raketSap != null) { var r = raketSap.GetComponent<Renderer>(); var c = r != null ? r.bounds.ClosestPoint(h.position) : raketSap.position; sapEl = (c - h.position).magnitude; } }
            return true;
        }

        // File düzlemi (2026-10-26, yasin: "objelerde iç içe geçme olmasın"): Core gövde kökünü fileden .25 m uzak tutar
        // (Match.Engel), ama hamle/file pozlarında ön ayak kökten ~1,5 m öne uzanıyor (oyun ölçeğinde 1,75×) ve fileye
        // ~1,5 m'den yakın vuruşta ayak/diz file düzlemini geçiyordu. Gerçekte file düzlemini gövdeyle geçmek faul; burada
        // örneklenen pozun deri kemiklerinden (raket rijit parça, sayılmaz: takip vuruşunda raketin fileyi aşması serbest)
        // fileye en yakını bulunur ve figür PAY kadar geride kalacak biçimde tümden geri itilir. Kök Core'da kalır (vuruş
        // menzili değişmez); yalnız görüntü kayar ve kayma pozun en ileri anında ~0–20 cm'dir.
        const float FILE_PAY_G = .05f; Transform[] deriKemik;
        void FileItin()
        {
            if (hakem || model == null) return;
            if (deriKemik == null)
            {
                var hs = new HashSet<Transform>();
                foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) foreach (var b in r.bones) if (b != null) hs.Add(b);
                deriKemik = new Transform[hs.Count]; hs.CopyTo(deriKemik);
            }
            if (deriKemik.Length == 0) return;
            // dünya z = NET − y: ben z < 0 tarafındayım, rakip z > 0
            float uc = isMe ? -1e9f : 1e9f; foreach (var b in deriKemik) { float z = b.position.z; uc = isMe ? Mathf.Max(uc, z) : Mathf.Min(uc, z); }
            float asim = isMe ? uc + FILE_PAY_G : FILE_PAY_G - uc;   // > 0: düzlemi PAY içinde geçen kısım
            if (asim > 0) transform.position += new Vector3(0, 0, isMe ? -asim : asim);
        }
    }
}
