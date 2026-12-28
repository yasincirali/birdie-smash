// Antrenman sahası (komple-oyun tasarımı §3.6, adım 7; 2026-10-26). Veri veri/antrenman.json (8 görev, 3'er yıldız).
// Temel ders (15 adımlı etkileşimli antrenman, Ogr.cs) olduğu gibi kalır; görevler onun yanında ayrı kısa sınavlardır.
// Neden Training (ogr) altyapısı üstünde, ayrı bir mod değil: skor yok, antrenör rakip, görev yok, imza yok, maç sonu ödülü
// yok kuralları antrenmanla birebir aynı ve Match'in her yerinde "ogr != null" ile zaten uygulanıyor. Görev o altyapıya tek
// bir adım olarak girer (OgrAdim.dril); adımın kendi akışı burada:
//   · Antrenör topu elle besler (DrilBesle; servis dizilişi yerine, top hemen gelir) ve geri oynamaz: her top tek vuruş.
//     Isınma vuruşu yok; 12 top ~60–90 sn (tasarımdaki süre). Kısa servis görevinde servisi oyuncu atar.
//   · Oyun durmaz (Temel dersteki "top gelince oyun durur" yalnız Temel derste); hız bandı ve hedef alanı görünür.
//   · Her top rallinin sonunda (Point) sayılır; başarı ölçüsü görevin olcu alanı (veri). İsabet ≥ esik[i] → i+1 yıldız.
//   · Yıldız en iyi sonuçtur, geri alınmaz; ödül yalnız ilk kez alınan yıldızda (Gear.DrilOdul: +25 Tüy, +30 XP).
//     Zaman baskısı, seri, rastgele ödül yok.
// Saf C#: Denge "dril" kipi botla her görevin ★★★ oranını ölçer (hedef %30–70), BotMac akışı ve kaydı doğrular.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    // Vuruş laboratuvarı ölçümü (sonuç kartı): ad (VurusAdi), hedefte mi, fileye takıldı / dışarı, fileyi kaç m aşarak geçti
    // (NaN = fileye varmadı), düştüğü yerin fileye (dip false) ya da dip çizgiye (dip true) uzaklığı (m), çıkış hızı (km/s).
    public class DrilOlcum { public string ad, neden; public bool hedef, file, disari, dip; public float gec = float.NaN, mesafe, hiz; }

    public class DrilTanim
    {
        public string id, ad, ogretir, nasil, besle, olcu; public bool spin; public string[] tip; public float[] alan; public bool kose; public int top = 12; public int[] esik = { 4, 7, 10 };
        // 2026-10-30 vuruş laboratuvarı (yasin: "net droplarımı, clearlerimi, file önü ya da back court smashlerimi detaylıca
        // geliştirebilmeliyim"): görevler sahadaki yere göre gruplanır (grup: arka / file / orta) ve aynı vuruşun çeşitleri ayrı
        // çalışılır. İsteğe bağlı koşullar (yoksa koşul yok): yon duz/capraz (vuruş noktasıyla düşüş arasındaki yan kayma),
        // vurus [a, b] (vuruş noktasının fileye uzaklığı, m: "orta sahadan"), tepe [a, b] (uçuşun tepe yüksekliği, m: savunma
        // clear yüksek, atak clear alçak), gec (fileyi en çok kaç m aşarak geçsin: file dibi, drive), servis kisa/flick.
        // olcu "cesit": antrenör rastgele besler, aynı vuruşu üst üste atmadan içeri düşürmek sayılır.
        public string grup = "arka", yon, servis; public float[] vurus, tepe; public float gec = float.NaN;
        public int Yildiz(int isabet) { int n = 0; foreach (var e in esik) if (isabet >= e) n++; return n; }
    }

    public static class Dril
    {
        public const int YILDIZ = 3;
        static DrilTanim[] liste;
        public static DrilTanim[] Liste { get { Yukle(); return liste; } }
        public static int ToplamYildiz { get { return Liste.Length * YILDIZ; } }
        public static void Sifirla() { liste = null; }
        public static DrilTanim Bul(string id) { if (id == Sonsuz.ID) return Sonsuz.Tanim; if (id == Sonsuz.SERBEST_ID) return Sonsuz.SerbestTanim; foreach (var d in Liste) if (d.id == id) return d; return null; }

        static void Yukle()
        {
            if (liste != null) return;
            var o = Json.Obj(Json.Parse(KariyerVeri.Metin("antrenman"))); if (o == null) throw new InvalidOperationException("Birdie Smash: veri/antrenman.json okunamadı");
            var l = new List<DrilTanim>();
            foreach (var x in (List<object>)o["gorevler"])
            {
                var d = Json.Obj(x);
                var t = new DrilTanim { id = Json.Str(d, "id", ""), ad = Json.Str(d, "ad", ""), ogretir = Json.Str(d, "ogretir", ""), nasil = Json.Str(d, "nasil", ""), besle = Json.Str(d, "besle", null), olcu = Json.Str(d, "olcu", "alan"), kose = Json.Bool(d, "kose", false), spin = Json.Bool(d, "spin", false), top = (int)Json.Num(d, "top", 12),
                    grup = Json.Str(d, "grup", "arka"), yon = Json.Str(d, "yon", null), servis = Json.Str(d, "servis", null), vurus = Cift(d, "vurus"), tepe = Cift(d, "tepe"), gec = d.ContainsKey("gec") ? (float)Json.Num(d, "gec", 0) : float.NaN };
                if (Array.IndexOf(GRUP, t.grup) < 0) throw new InvalidOperationException("Birdie Smash: antrenman.json " + t.id + " grubu: " + t.grup);
                var tl = d.ContainsKey("tip") ? d["tip"] as List<object> : null; if (tl != null) { t.tip = new string[tl.Count]; for (int i = 0; i < tl.Count; i++) t.tip[i] = (string)tl[i]; }
                var al = d.ContainsKey("alan") ? d["alan"] as List<object> : null; if (al != null) { t.alan = new float[4]; for (int i = 0; i < 4; i++) t.alan[i] = (float)(double)al[i]; }
                var el = d.ContainsKey("esik") ? d["esik"] as List<object> : null; if (el != null) { t.esik = new int[el.Count]; for (int i = 0; i < el.Count; i++) t.esik[i] = (int)(double)el[i]; }
                if (t.esik.Length != YILDIZ || t.esik[YILDIZ - 1] > t.top) throw new InvalidOperationException("Birdie Smash: antrenman.json " + t.id + " eşikleri");
                if (t.olcu == "alan" && (t.alan == null || t.tip == null)) throw new InvalidOperationException("Birdie Smash: antrenman.json " + t.id + " alan/tip yok");
                l.Add(t);
            }
            liste = l.ToArray();
        }
        static float[] Cift(Dictionary<string, object> d, string k) { var a = d.ContainsKey(k) ? d[k] as List<object> : null; return a == null || a.Count != 2 ? null : new[] { (float)(double)a[0], (float)(double)a[1] }; }
        // Gruplar ve görünen adları (Antrenman sayfası bu sırayla gösterir).
        public static readonly string[] GRUP = { "arka", "file", "orta" };
        public static readonly string[] GRUP_AD = { "Arka saha", "File önü", "Orta saha" };   // 2026-11-08: "Orta saha ve karışık" sekmede 87 pt'ye sığmıyordu (r142); İngilizcesi zaten "Mid-court"
        // Savunma ve atak clear'i ayıran tepe yüksekliği (m). Ölçüm (Denge "lab", 2026-10-30): oyuncunun clear'leri tepe 4,1–7,9 m;
        // orta-hızlı kaydırma (sp 1,0–1,4) 6 m'nin üstüne, hızlı ve uzun kaydırma (sp ≥ 1,6) altına çıkar.
        public const float TEPE_SAVUNMA = 6.0f;

        // Maç sonu ipucunun görevi (tasarım §3.6: "Dışarı giden 3 vuruş: Derin clear görevine bak"). Yalnız kayıpta ve
        // yalnız henüz üç yıldızı alınmamış göreve; ölçü maçın kendi sayılarından, sabit öncelik (Ozet ile aynı yaklaşım).
        // 2026-11-08 (inceleme, fikir 07:05 #1): sıra Ozet.Neden ile aynı, ipucu yazısı ve ders düğmesi aynı şeyi söyler. Rakip
        // smaçla sayı topladıysa savunma (üç yıldızlıysa blok), file önüne bıraktıysa file dibi (sonra lift). Yeni oyuncuya
        // (galibiyet < 3) ileri dersler (aldatma, file öldürme) önerilmez: Kolay'da 5 sayılık kayıpta ikisi de hep 0 çıkıyordu.
        public static string Oner(Match M, bool won, Ilerleme p, int wins = int.MaxValue)
        {
            if (won || M.ogr != null) return null;
            var aday = new List<string>();
            // 2026-11-16 inceleme (fikir 22:05 #3): imza ipucu çıkan patron kaybında ders imzanın cevabını çalıştırır
            // (stil.json imzalar.<id>.ders); karmada son denenen imzanınki. Üç yıldızlıysa aşağıdaki eski sıraya düşer.
            var im = Ozet.ImzaKaybi(M);
            if (im != null) { var d = im.sira != null ? KariyerVeri.Imza(M.SonImza()) : im; if (d != null && d.ders != null) aday.Add(d.ders); }
            int neden = Ozet.Neden(M);
            if (neden == Ozet.NEDEN_VURUS) { int kn; aday.Add(Ozet.KACAN_DERS[Ozet.EnCokKacan(M, out kn)]); }   // 2026-12-20: ipucunun vuruşu
            if (neden == Ozet.NEDEN_DISARI) aday.Add("derin");
            else if (neden == Ozet.NEDEN_RAKIP_SMAC) { aday.Add("savunma"); aday.Add("blok"); }
            else if (neden == Ozet.NEDEN_RAKIP_FILE) { aday.Add("file_dibi"); aday.Add("lift"); }
            else if (neden == Ozet.NEDEN_YER) aday.Add("split");
            // 2026-12-28 (yasin: "Kaybetme kısmı da tekrar oynatmaya isteklenfşrmeli."): yazıyla ilgisi olmayan yedekler (savunma, aldatma…) kalktı.
            // Kart "dışarı gidecek topu bırak" derken düğme "Savunma" diyordu. Nedeni çalıştıran ders yoksa düğme çıkmaz, göz Rövanş'ta kalır.
            foreach (var id in aday) if (Bul(id) != null && (p == null || p.DrilYildiz(id) < YILDIZ)) return id;
            return null;
        }
    }

    // 2026-11-06 Sonsuz ralli (ek tur fikri 6, oyuncu gözü YAP; yasin "arcade önce"): Antrenman'da 30 saniyelik "bir el daha"
    // modu. Antrenör hiç durmadan besler, her 5 isabetli vuruşta bir kademe: top yassılaşıp hızlanır, yana açılır, yeni besleme
    // türü girer (clear → drive → file → yarım → smaç). İlk kaçan ya da dışarı/fileye giden topta biter. Skor = isabetli vuruş.
    // Görev altyapısının (ogr + dril) üstünde: skor yok, antrenör geri oynamaz kuralları aynı. Yıldız listesine (Liste) girmez,
    // ToplamYildiz değişmez. Ödül YOK (ekonomi kıt kuralı, inceleme 6 Kas 13:30): yalnız kişisel rekor (tuytop_sonsuz, buluta da
    // gider) ve 10/20/30 eşiğinin ilk geçişi sonuçta bir kez söylenir. Game Center başarımı eklenmedi: App Store Connect'te
    // başarım puanı 1000 sınırında (Basarim.cs), yeni kimlik yer açmadan girmez. İlk sürüm tek zorluk (Kolay koşu yardımı).
    // 2026-11-27 (yasin: "sonsuz antrenmanda rakip zorluğunu seçebilelim"): Kolay/Orta/Zor/Usta. Zorluk antrenörün besleme
    // kademesini ileri alır (BAS): Usta ilk toptan beş türü ve 6. hızın bir altını görür. Kademe tavanı (TAVAN) aynı, böylece
    // besleme açıları (Dril.cs, k / TAVAN) bozulmaz. Rekor her zorlukta ayrı: Kolay eski tuytop_sonsuz'u sürdürür (oyuncunun
    // rekoru silinmez), diğerleri tuytop_sonsuz_1..3. Seçim tuytop_sonsuz_zorluk (cihaz tercihi), Game katmanı yükler.
    public static class Sonsuz
    {
        public const string ID = "sonsuz", ANAHTAR = "tuytop_sonsuz", ZORLUK_ANAHTAR = "tuytop_sonsuz_zorluk";
        public static readonly int[] BAS = { 0, 1, 3, 5 };
        public static int zorluk;
        public static string AnahtarZ(int z) { return z <= 0 ? ANAHTAR : ANAHTAR + "_" + z; }
        public static string Anahtar { get { return AnahtarZY(zorluk, yarim); } }
        // 2026-11-28 (yasin: "endless'ta sadece halfcourt antrenman modu da olmalı, precision'ı artırır"): yarım saha. Oyun alanı
        // iki tarafta da sol koridor (sol tekler çizgisi … orta çizgi, oyuncunun bakışıyla solu; yasin'in görseli). Antrenör de bu
        // alana oynar, oyuncunun bu alanın dışına düşen topu "dışarı"dır. Rekor ayrı (anahtarın sonuna "_y"). Seçim tuytop_sonsuz_yarim.
        // 2026-11-29 (yasin: "halfcourt trainingde çiftler çizgileri de oyun alanına dahil olur"): alan sol ÇİFTLER çizgisinden
        // (dış çizgi, x 0) orta çizgiye; yan koridor içeridir (Match.Sinir, DrilAlan). Rekor anahtarı aynı (_y): oyuncunun
        // yarım saha rekoru silinmez. Antrenörün beslemesi (YarimX) eski dar bantta kalır: yeni alanın içinde, dokunulmadı.
        public const string YARIM_ANAHTAR = "tuytop_sonsuz_yarim";
        public static bool yarim;
        public static string AnahtarZY(int z, bool y) { return AnahtarZ(z) + (y ? "_y" : ""); }
        public const int ADIM = 5, TAVAN = 6;   // her 5 isabette bir kademe; 6. kademeden (30 vuruş) sonra hız sabit
        public static readonly int[] ESIK = { 10, 20, 30 };
        public static readonly DrilTanim Tanim = new DrilTanim { id = ID, ad = "Sonsuz ralli", ogretir = "Kaçırana kadar her topu içeri düşür.",
            nasil = "Antrenör topu geri oynar ve sayı almaya çalışır; kaçırırsa elindeki toplardan hemen yenisini atar. Her 5 vuruşta besleme hızlanır. İlk kaçırdığın top oyunu bitirir.", besle = ID, olcu = ID, grup = "orta",
            top = 100000, esik = new[] { 0, 0, 0 } };
        // 2026-11-29 Serbest antrenman (yasin: "burayı tek rallinin yanında sonsuz devam eden bir antrenman da yapabiliriz. Sayı
        // sayılmaz sadece vuruşlara odaklanılır. Bu sonsuz serbest antrenman halfcourt da full courtta olabilmeli"): Sonsuz rallinin
        // aynı altyapısı (olcu = ID: karşılıklı ralli, besleme havuzu, yarım saha), ama kaçan/dışarı/file top bitirmez, yeni top hemen
        // gelir. Skor, rekor, yıldız, ödül, sonuç ekranı yok; isabet sayılmaz (ogr.isabet 0 kalır). Kademe sabit: seçili zorluğun
        // BAS'ı (Match.SonsuzK). Neden sabit: sayaç yokken hızlanma habersiz gelirdi (2026-11-11 kuralı: yeni tür söylenmeden
        // gelmez) ve Kolay'da oynayan 30 vuruş sonra Usta temposuna çıkardı; zorluk çipi tempoyu ve türleri belirler, deterministik.
        // Zorluk ve yarım saha seçimi Sonsuz ile ortak (aynı çipler). Çıkış: Bitir → sessizce Antrenman sayfası (GameRoot.SerbestCik).
        public const string SERBEST_ID = "serbest";
        public static readonly DrilTanim SerbestTanim = new DrilTanim { id = SERBEST_ID, ad = "Serbest antrenman", ogretir = "Sayı yok, top hiç bitmez.",
            nasil = "Antrenör topu geri oynar; kaçırsan da top bitmez, yenisi hemen gelir. Sayı ve rekor yok, yalnız vuruşlarına odaklan. Bitirmek için Bitir'e dokun.", besle = ID, olcu = ID, grup = "orta",
            top = int.MaxValue, esik = new[] { 0, 0, 0 } };
        public static int Kademe(int isabet) { return Math.Min(TAVAN, BAS[Math.Max(0, Math.Min(BAS.Length - 1, zorluk))] + isabet / ADIM); }
        // Kademenin besleme havuzu: yeni tür sırayla girer, oyuncu önce ritmi bulsun.
        static readonly string[] SIRA = { "clear", "drive", "file", "yarim", "smash" };
        public static int Havuz(int kademe) { return Math.Min(SIRA.Length, 1 + kademe); }
        public static string Tur(int i) { return SIRA[i]; }
        // Kademe atlarken havuza giren yeni tür söylenir (2026-11-11 inceleme, fikir 22:05 #2): ilk drive/file/smaç topu habersiz
        // geliyor, ıska haksız hissettiriyordu. Yazı mevcut "n · Hızlanıyor"un sonuna eklenir; yeni tür yoksa null (yalnız hız).
        static readonly string[] YENI_TUR = { null, "Düz top da geliyor", "File dibi de geliyor", "Orta saha da geliyor", "Smaç da geliyor" };
        public static string YeniTurYazi(int kademe) { return kademe > 0 && kademe < SIRA.Length && Havuz(kademe) > Havuz(kademe - 1) ? YENI_TUR[kademe] : null; }
        // Bu skorla ilk kez geçilen eşik (önceki rekor altındaydı); yoksa 0. En büyüğü söylenir.
        public static int YeniEsik(int skor, int eskiRekor) { int e = 0; foreach (var x in ESIK) if (skor >= x && eskiRekor < x) e = x; return e; }
    }

    public partial class Match
    {
        DrilTanim ogrDril;
        public DrilTanim Dril { get { return ogr != null ? ogr.dril : null; } }
        // Görevin top başı durumu: köşe (0 sol, 1 sağ), bu topta başarı, oyuncu vurdu mu, split/aldatma sayacının top başı değeri.
        int drKose, drSplit0, drAldat0; bool drBasari, drVurdu;
        string drBesleSu, drNeden, drOncekiVurus;   // bu topun beslemesi (çeşitle/karışık), kaçan topun nedeni, çeşitle: önceki vuruş
        // Vuruş laboratuvarı sonuç kartı (Hud): oyuncunun her topu yere ya da fileye düşünce bir ölçüm; No her ölçümde artar.
        public DrilOlcum drOlcum; public int drOlcumNo;
        public bool DrilBitti { get { var d = Dril; return d != null && (ogr.dene >= d.top || ogr.bitisT > 0 || ogr.bitti); } }

        // Görev tek adımlı bir antrenmandır (OgrKur çağırır).
        void DrilKur(DrilTanim d)
        {
            var a = new OgrAdim { bas = d.ad, met = d.nasil, neden = d.ogretir, dril = d, besle = d.besle, servis = d.olcu == "servis" ? d.servis ?? "kisa" : null, slice = d.olcu == "aldat" };
            a.tip = d.olcu == "kill" ? new[] { "kill" } : d.olcu == "karsila" ? new[] { "block", "lift" } : d.tip; a.iz = DrilIz(d);
            ogr.liste = new List<OgrAdim> { a }; ogr.dril = d;
        }

        // Bu topun hedef alanı [x0, x1, y0, y1] (rakip yarısı); köşe görevinde sırayla sol ve sağ köşe. null = alan yok.
        public float[] DrilAlan()
        {
            if (SonsuzYarim) return Alan4(0, Court.MID, 0, Court.NET);   // yarım saha: antrenörün sol koridoru, çiftler yan koridoru dahil (2026-11-29)
            var d = Dril; if (d == null || d.alan == null || d.olcu == "aldat" || d.olcu == "karsila" || d.olcu == "kill" || d.olcu == "split" || d.olcu == "cesit") return null;
            // Kısa servis: alanın genişliği servisin gittiği kutudan (çapraz; skor antrenmanda hep 0, kutu sabit), derinliği veriden.
            if (d.olcu == "servis" && serveBox != null) return Alan4(Math.Min(serveBox.x0, serveBox.x1), Math.Max(serveBox.x0, serveBox.x1), d.alan[2], d.alan[3]);
            if (!d.kose || drKose == 0) return d.alan;
            return Alan4(Court.CW - d.alan[1], Court.CW - d.alan[0], d.alan[2], d.alan[3]);
        }
        // 2026-11-11 (fikir 23:05 #8): görünüm (Fx.Tick, Hud) her karede soruyordu; yeni dizi yerine maç başına tek tampon.
        // Okuyan hemen kullanır (Icinde, bant çizimi), saklamaz.
        readonly float[] drAlanBuf = new float[4];
        float[] Alan4(float a, float b, float c, float e) { drAlanBuf[0] = a; drAlanBuf[1] = b; drAlanBuf[2] = c; drAlanBuf[3] = e; return drAlanBuf; }
        static bool Icinde(float[] a, float x, float y) { return a != null && x >= a[0] && x <= a[1] && y >= a[2] && y <= a[3]; }

        // Top başı (SetupServe): sayaçlar sıfırlanır, köşe değişir, antrenör beslemeye göre durur (smaç: orta sahada, gevşek
        // top: file önünde, diğerleri servis yerinde).
        void DrilTopBasi()
        {
            var d = Dril; if (d == null) return;
            drBasari = false; drVurdu = false; drNeden = null; drSplit0 = splits; drAldat0 = deceives; drKose = ogr.dene % 2;
            if (ogr.dene == 0) drOncekiVurus = null;
            // Çeşitle: antrenör rastgele besler, aynı beslemeyi üst üste vermez (oyuncu her topta yeniden okusun).
            string b = d.besle;
            if (b == "karisik") b = ogr.dene % 2 == 0 ? "clear" : "drive";
            else if (b == "cesit") { string yeni; do yeni = CESIT_BESLE[(int)(R01() * CESIT_BESLE.Length) % CESIT_BESLE.Length]; while (yeni == drBesleSu && ogr.dene > 0); b = yeni; }
            else if (b == Sonsuz.ID)
            {   // kademe havuzundan, iki tür varsa aynısını üst üste vermeden; ilk top hep clear (ritmi bul)
                int n = Sonsuz.Havuz(SonsuzK); string yeni = "clear";
                if (ogr.dene > 0 && n > 1) do yeni = Sonsuz.Tur((int)(R01() * n) % n); while (yeni == drBesleSu);
                b = yeni;
            }
            drBesleSu = b;
            if (b == "smash") { op.x = Court.MID; op.y = 3.0f; }
            else if (b == "gevsek") { op.x = Court.MID; op.y = Court.NET - 1.6f; }
            else if (b == "file") { op.x = Court.MID; op.y = Court.NET - 1.0f; }
            else if (b == "yarim") { op.x = Court.MID; op.y = Court.NET - 3.0f; }
            else if (b == "orta") { op.x = Court.MID; op.y = Court.NET - 2.0f; }
        }

        // Antrenörün elle beslemesi (OpServe yerine). Geri sayım ya da süre baskısı yok: top sayısı biter, görev biter.
        void DrilBesle()
        {
            var d = Dril; if (d == null || DrilBitti) return;
            float hx = op.x, hy = op.y, vx, vy, vz; string b = drBesleSu ?? d.besle;
            if (d.olcu == Sonsuz.ID) { SonsuzBesle(b, hx, hy); return; }
            switch (b)
            {
                case "file":
                    {   // file dibine düşen alçak top: oyuncu bandın altında alır (net shot, lift); öldürülecek top değil
                        float hz = .5f, tx = Court.MID + (R01() - .5f) * 1.6f; Shuttle.Aim(hx, hy, hz, tx, Court.NET + .75f, true, 1.2f, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, "good"); return;
                    }
                case "yarim":
                    {   // orta sahadan ön-orta sahaya düz top (göğüs hizası): push ve drive
                        float hz = 1.1f, tx = Court.MID + (R01() - .5f) * 1.8f, ty = Court.NET + 2.6f + R01() * .5f; Shuttle.Aim(hx, hy, hz, tx, ty, true, .12f, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drive", false, "good"); return;
                    }
                case "orta":
                    {   // orta sahaya yüksek top: oyuncu baş üstünde, fileye yakın alır (dik smaç)
                        float hz = .9f, tx = Court.MID + (R01() - .5f) * 1.6f, ty = Court.NET + 4.1f + R01() * .4f;   // oyuncu ~1 m önde alır (fileden 2,6–3,4 m)
                        Shuttle.Aim(hx, hy, hz, tx, ty, true, LIFT_A, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "clear", false, "good"); return;
                    }
                case "smash":
                    {   // gövdeye ya da yanına, maçtaki smaçtan biraz yumuşak (antrenman: %80)
                        float hz = 2.5f, tx = Court.MID + (R01() - .5f) * 2.4f, ty = Court.NET + 3.4f + R01() * 1.2f;
                        Shuttle.Aim(hx, hy, hz, tx, ty, false, 52 * .8f, out vx, out vy, out vz);
                        if (!FileGecer(hx, hy, hz, vx, vy, vz)) Shuttle.Aim(hx, hy, hz, tx, ty, true, .25f, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "smash", false, "good"); return;
                    }
                case "gevsek":
                    {
                        float hz = 1.0f; Shuttle.Aim(hx, hy, hz, Court.MID + (R01() - .5f) * 1.2f, Court.NET + 1.0f, true, 1.15f, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, "good"); return;
                    }
                case "drive":
                    {   // 2026-10-30: düz ve alçak (açı .1 rad; Aim fileyi geçmezse kendisi yükseltir). Eski 18 m/s hız hedefli besleme
                        // yay çiziyordu, oyuncu topu file önünde 2,9 m'de alıyordu: drive görevinde topların %92'si file öldürme oldu.
                        float hz = 1.25f, tx = Court.MID + (R01() - .5f) * 2.0f; Shuttle.Aim(hx, hy, hz, tx, Court.NET + 4.6f, true, .1f, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drive", false, "good"); return;
                    }
                default:
                    {   // yüksek top arka sahaya: oyuncu baş üstünde alır
                        float hz = 1.0f, tx = Court.MID + (R01() - .5f) * 2.0f, ty = Court.L - 1.3f - R01() * .7f;
                        Shuttle.Aim(hx, hy, hz, tx, ty, true, LIFT_A, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "clear", false, "good"); return;
                    }
            }
        }

        // Sonsuz rallinin beslemesi: görevdeki aynı türler, kademe k (0–6) ile yassılaşır (açı küçülür, top daha erken gelir),
        // yana açılır (yay) ve smaç sertleşir. Sayılar görev beslemesinden; kademe 0 görevle aynı.
        void SonsuzBesle(string b, float hx, float hy)
        {
            int k = SonsuzK; float yay = 1 + .12f * k, vx, vy, vz;
            switch (b)
            {
                case "drive":
                    {
                        float hz = 1.25f + .03f * k, tx = Court.MID + (R01() - .5f) * 2.0f * yay; Shuttle.Aim(hx, hy, hz, KortIci(tx), Court.NET + 4.6f + .1f * k, true, .1f, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drive", false, "good"); return;
                    }
                case "file":
                    {
                        float hz = .5f, tx = Court.MID + (R01() - .5f) * 1.6f * yay; Shuttle.Aim(hx, hy, hz, KortIci(tx), Court.NET + .75f, true, 1.2f - .04f * k, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, "good"); return;
                    }
                case "yarim":
                    {
                        float hz = 1.1f, tx = Court.MID + (R01() - .5f) * 1.8f * yay, ty = Court.NET + 2.6f + R01() * .5f; Shuttle.Aim(hx, hy, hz, KortIci(tx), ty, true, .12f, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drive", false, "good"); return;
                    }
                case "smash":
                    {
                        float hz = 2.5f, tx = Court.MID + (R01() - .5f) * 2.4f * yay, ty = Court.NET + 3.4f + R01() * 1.2f;
                        Shuttle.Aim(hx, hy, hz, KortIci(tx), ty, false, 52 * (.72f + .03f * k), out vx, out vy, out vz);
                        if (!FileGecer(hx, hy, hz, vx, vy, vz)) Shuttle.Aim(hx, hy, hz, KortIci(tx), ty, true, .25f, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "smash", false, "good"); return;
                    }
                default:
                    {   // clear: kademeyle savunma yayından atak clear'e iner (LIFT_A → CLEAR_A)
                        float hz = 1.0f, tx = Court.MID + (R01() - .5f) * 2.0f * yay, ty = Court.L - 1.3f - R01() * .7f, a = LIFT_A - (LIFT_A - CLEAR_A) * k / Sonsuz.TAVAN;
                        Shuttle.Aim(hx, hy, hz, KortIci(tx), ty, true, a, out vx, out vy, out vz);
                        StartFlight("op", vx, vy, vz, hx, hy, hz, false, "clear", false, "good"); return;
                    }
            }
        }
        // Yana açılan besleme tek kortun içinde kalsın (çizgiden 0,35 m içeri): antrenörün dışarı topu oyuncuyu haksız bitirir.
        float KortIci(float x) { return yarimAcik ? YarimX(x) : Math.Max(Court.SL + .35f, Math.Min(Court.SR - .35f, x)); }
        // 2026-11-28 (yasin: "endless rally'de karşımızdaki rakip topa vurabiliyorsa vurmalı, sayı almaya çalışmalı; alamazsa
        // hemen toparlanıp olduğu yerden elindeki toplardan yenisiyle servis atıp devam ettirmeli, gerçek antrenman böyle olur"):
        // Sonsuz rallide antrenör artık topu bırakmaz (icpt.leave yok), maç yapay zekâsıyla döner ve boşluğa oynar. Oyuncunun
        // antrenörün karşıladığı her topu bir isabet sayılır (SonsuzKarsilandi); antrenör yetişemezse sayı oyuncunun, antrenör
        // yerinden kalkıp yeni topu olduğu yerden besler (SetupServe konumları korur). Oyuncu kaçırınca oyun biter (eski kural).
        bool SonsuzKarsi { get { var d = Dril; return d != null && d.olcu == Sonsuz.ID; } }
        // Serbest antrenman (2026-11-29, Sonsuz.SerbestTanim): Sonsuz rallinin karşılıklı akışı, bitişsiz ve sayısız.
        bool Serbest { get { var d = Dril; return d != null && d.id == Sonsuz.SERBEST_ID; } }
        public bool SerbestAntrenman { get { return Serbest; } }
        // Beslemenin kademesi: Sonsuz'da isabetle artar, Serbest'te seçili zorlukta sabit (isabet sayılmaz, Sonsuz notu).
        int SonsuzK { get { return Sonsuz.Kademe(Serbest ? 0 : ogr.isabet); } }
        bool yarimAcik;   // bu maç yarım saha mı (maç başında Sonsuz.yarim'den; menüde değişse de maç ortasında kural değişmez)
        bool SonsuzYarim { get { return SonsuzKarsi && yarimAcik; } }
        public bool YarimSaha { get { return SonsuzYarim; } }
        static float YarimX(float x) { return Math.Max(Court.SL + .3f, Math.Min(Court.MID - .3f, Court.SL + (x - Court.SL) * .5f)); }
        void SonsuzKarsilandi()
        {
            if (Serbest) { drVurdu = false; return; }   // serbest: sayı yok, hızlanma yazısı yok
            ogr.isabet++; drVurdu = false;
            if (ogr.isabet % Sonsuz.ADIM == 0 && ogr.isabet <= Sonsuz.ADIM * Sonsuz.TAVAN) { string yeni = Sonsuz.YeniTurYazi(Sonsuz.Kademe(ogr.isabet)); Say(null, null, Court.MID, Court.NET - 2f, 0, "Hızlanıyor" + (yeni != null ? " · " + yeni : ""), 1); }
        }

        // Oyuncunun topu yere düştü (Land, sayıdan önce): bu top başarılı mı.
        void DrilDusus()
        {
            var d = Dril; if (d == null || s.from != "me") return;
            bool ic = !s.netHit && !IsOut(s.x, s.y, s.serve);
            switch (d.olcu)
            {
                case "alan":
                    drNeden = !ic ? null : s.serve || !TipUyar(d, s) ? "Vuruş türü başka" : KosulNeden(d, s) ?? (Icinde(DrilAlan(), s.x, s.y) ? null : "Alana düşmedi");
                    drBasari = ic && drNeden == null; break;
                case "servis":
                    {
                        string tur = d.servis ?? "kisa";
                        drNeden = !ic ? null : !s.serve ? "Top kaçtı" : s.servisTur != tur ? (tur == "kisa" ? "Kısa servis değil: yavaş it" : "Flick değil: kısa ve sert fiske")
                            : tur == "kisa" && !float.IsNaN(s.gecPay) && s.gecPay >= DRIL_BANT ? "Yüksek geçti: daha yavaş it" : Icinde(DrilAlan(), s.x, s.y) ? null : "Alana düşmedi";
                        drBasari = ic && drNeden == null; break;
                    }
                case "cesit":
                    drNeden = !ic ? null : drOncekiVurus != null && s.vurus == drOncekiVurus ? "Aynı vuruş: bu sefer başka bir şey dene" : null;
                    drBasari = ic && drNeden == null; break;
                case "aldat": drBasari = ic && deceives > drAldat0; break;
                // Savunma: geri dönen top ya kısa (servis çizgisinin önü: blok) ya derin (arka 2 m: lift) olmalı; ortaya düşen
                // karşılama maçta rakibe ikinci smacı verir. Kural ölçümle (Denge dril): "her dönüş sayılır" botta %100 ★★★ idi.
                case "karsila": drBasari = ic && drVurdu && (s.y >= Court.NET - Court.SSL || s.y <= 2.0f); break;
                case "kill": drBasari = ic && sonTip == "kill"; break;
                case "split": drBasari = drVurdu && splits > drSplit0; break;
                case Sonsuz.ID: drBasari = ic && !s.serve; break;   // her içeri düşen vuruş sayılır; tür serbest
            }
            if (!s.serve || d.olcu == "servis") drOncekiVurus = s.serve ? "servis" : s.vurus;
            drOlcum = Olc(s, drBasari); drOlcumNo++;
            if (!drBasari) drOlcum.neden = drOlcum.file ? "Fileye takıldı" : drOlcum.disari ? "Dışarı" : drNeden ?? DrilNeden(null);
        }
        static readonly string[] CESIT_BESLE = { "clear", "drive", "file", "smash", "yarim" };
        // Görevin vuruş türü: uçuş sınıfı (type) ya da vuruşun kendi adı (vurus: lift, blok, kill uçuşta başka sınıfla uçar).
        // 2026-12-20 spin: true (Spin file görevi) yalnız takla atan file vuruşunu sayar (Core/FileVurus fileTur "spin").
        static bool TipUyar(DrilTanim d, Shuttle t) { return d.tip != null && (Array.IndexOf(d.tip, t.type) >= 0 || Array.IndexOf(d.tip, t.vurus) >= 0) && (!d.spin || t.fileTur == "spin"); }
        // Görevin ek koşulları (yön, vuruş yeri, tepe, file payı); ilk tutmayanın oyuncuya söylenecek nedeni, hepsi tutarsa null.
        static string KosulNeden(DrilTanim d, Shuttle t)
        {
            float yan = Math.Abs(t.x - t.hx), dn = t.hy - Court.NET;
            if (d.vurus != null && (dn < d.vurus[0] || dn > d.vurus[1])) return dn < d.vurus[0] ? "Fileye çok yakın vurdun" : "Çok geriden vurdun: orta sahada al";
            if (d.yon == "duz" && yan > YAN_DUZ) return "Çapraz gitti: düz kaydır";
            if (d.yon == "capraz" && yan < YAN_CAPRAZ) return "Düz gitti: parmağını çaprazına eğ";
            if (d.tepe != null && t.zTepe < d.tepe[0]) return "Alçak kaldı: daha yavaş ve uzun kaydır";
            if (d.tepe != null && t.zTepe > d.tepe[1]) return "Yüksek gitti: daha hızlı kaydır";
            if (!float.IsNaN(d.gec) && !float.IsNaN(t.gecPay) && t.gecPay > d.gec) return "Fileyi yüksek geçti";
            return null;
        }
        // Düz / çapraz: vuruş noktasıyla düşüş arasındaki yan kayma (m). Tek kort eni 5,18 m; arası (1,0–1,6) "orta", adı yönsüz.
        public const float YAN_DUZ = 1.0f, YAN_CAPRAZ = 1.6f;
        // Orta sahadan smaç (dik iner): vuruş fileye bundan yakın. Ölçüm: arka saha beslemesinde oyuncu topu fileden 3,9–4,7 m'de alır (p10–p90).
        public const float DIK_SMAC = 3.6f;

        // Topun görünen adı (sonuç kartı): vuruş + çeşidi (düz/çapraz, savunma/atak, file önünde file dibi, ön sahadan push).
        public static string VurusAdi(Shuttle t)
        {
            if (t.serve) return t.servisTur == "flick" ? "Flick servis" : t.servisTur == "yuksek" ? "Yüksek servis" : "Kısa servis";
            float yan = Math.Abs(t.x - t.hx), dn = t.hy - Court.NET; int y = yan >= YAN_CAPRAZ ? 2 : yan <= YAN_DUZ ? 1 : 0;
            switch (t.vurus)
            {
                case "jump": return "Sıçrayarak smaç";
                case "smash": return dn < DIK_SMAC ? "Dik smaç" : y == 2 ? "Çapraz smaç" : y == 1 ? "Düz smaç" : "Smaç";
                case "kill": return "File öldürme";
                case "clear": return t.hz < 2.0f ? "Lift" : t.zTepe >= BirdieSmash.Core.Dril.TEPE_SAVUNMA ? "Savunma clear" : "Atak clear";   // alttan clear = lift
                case "lift": return "Lift";
                case "drop": return dn < 2.3f ? (t.fileTur == "spin" ? "Spin file" : y == 2 ? "Çapraz file" : "File dibi") : y == 2 ? "Çapraz drop" : y == 1 ? "Düz drop" : "Drop";
                case "block": return "Blok";
                case "push": return "Push";
                case "drive": return "Drive";
            }
            return t.vurus ?? t.type;
        }
        DrilOlcum Olc(Shuttle t, bool hedef)
        {
            var o = new DrilOlcum { ad = VurusAdi(t), hedef = hedef, file = t.netHit, gec = t.gecPay, hiz = t.v0 * 3.6f };
            if (!t.netHit)
            {
                o.disari = IsOut(t.x, t.y, t.serve);
                // ön yarıya düşen top fileye, arka yarıya düşen dip çizgiye uzaklıkla okunur (rakip yarısı: y 0 dip, 6,7 file)
                o.dip = t.y < Court.NET / 2; o.mesafe = o.dip ? t.y : Court.NET - t.y;
            }
            return o;
        }
        // Kısa servis "bandı sıyırır": file üstünden geçerken bant payı 30 cm'den az.
        public const float DRIL_BANT = .3f;

        // Top bitti (Point başı): say, söyle; son top sayıldıysa görev biter (1,4 sn sonra, Temel dersle aynı kapanış).
        string DrilTop(string winner, string why)
        {
            var d = Dril; ogr.dene++;
            if (d.olcu == Sonsuz.ID)
            {   // ilk kaçan top biter; kademe atlayınca söylenir (oyuncu hızlanmayı hissetmeden önce bilsin)
                // 2026-11-28 karşılıklı ralli: antrenörün kendi hatası (dışarı, file) oyunu bitirmez, sayılmaz; yeni top gelir.
                if (winner == "me" && s != null && s.from == "op") return "Antrenör kaçırdı";
                // 2026-11-29 Serbest antrenman: kaçan top bitirmez (bitisT yok), isabet sayılmaz; yazı yalnız topun ne olduğu:
                // kaçtıysa nedeni (Dışarı, Fileye takıldı, Top kaçtı), antrenör yetişemediyse vuruşun adı (Dik smaç, File dibi…).
                if (Serbest) return drBasari ? (drOlcum != null ? drOlcum.ad : "Rakip yetişemedi") : DrilNeden(why);
                if (!drBasari) { if (ogr.bitisT <= 0 && !ogr.bitti) ogr.bitisT = 1.4f; return L_Bitti(why); }
                ogr.isabet++;
                if (!(ogr.isabet % Sonsuz.ADIM == 0 && ogr.isabet <= Sonsuz.ADIM * Sonsuz.TAVAN)) return ogr.isabet.ToString();
                string yeni = Sonsuz.YeniTurYazi(Sonsuz.Kademe(ogr.isabet));
                return ogr.isabet + " · Hızlanıyor" + (yeni != null ? " · " + yeni : "");
            }
            if (drBasari) ogr.isabet++;
            string t = drBasari ? "Hedefte! ★ " + ogr.isabet + "/" + d.top : DrilNeden(why);
            if (ogr.dene >= d.top && ogr.bitisT <= 0 && !ogr.bitti) ogr.bitisT = 1.4f;
            return t;
        }
        string L_Bitti(string why) { string n = DrilNeden(why); return n == "Top kaçtı" || n == "Alana düşmedi" ? "Bitti" : n; }
        // Kaçan topun tek kelimelik nedeni (oyuncu neyi düzelteceğini görsün).
        string DrilNeden(string why)
        {
            var d = Dril; if (!drVurdu && d.olcu != "servis") return d.olcu == "split" && splits <= drSplit0 ? "Split step yok: antrenör vururken dokun" : "Top kaçtı";
            if (s != null && s.netHit) return "Fileye takıldı";
            if (s != null && s.from == "me" && IsOut(s.x, s.y, s.serve)) return "Dışarı";
            if (drNeden != null) return drNeden;
            switch (d.olcu)
            {
                case "alan": case "servis": case "cesit": return s != null && s.from != "me" ? "Top kaçtı" : "Alana düşmedi";
                case "aldat": return "Aldatmadı: kaydırırken yay çiz";
                case "karsila": return "Ortaya düştü: kısa blokla ya da derine kaldır";
                case "kill": return "File vuruşu değil: hızlı ve sert";
                case "split": return "Split step yok: antrenör vururken dokun";
            }
            return "Top kaçtı";
        }
        // "Görevi bitir": o ana kadarki isabetle biter (yıldız isabete göre; bırakmak hiçbir şey kaybettirmez).
        public void DrilBitir() { if (Dril != null && !ogr.bitti && ogr.bitisT <= 0) ogr.bitisT = .01f; }
        public int DrilSonucYildiz { get { var d = Dril; return d == null ? 0 : d.Yildiz(ogr.isabet); } }
    }
}
