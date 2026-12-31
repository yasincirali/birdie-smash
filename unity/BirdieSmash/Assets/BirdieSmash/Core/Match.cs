// Maç: kurallar, rakip yapay zekâsı, vuruşlar, servis, sayı, nefes, antrenman. HTML sürümünün (index.html: newMatch …
// land, ayakIsi, player) C# karşılığı. 2026-10-24: main fb1b245'e kadar taşındı (rakip kimliği, iki oyuncunun nefesi,
// üç servis, 0,7 sn sayı arası, ilk açılış antrenmanı, kariyer, vuruş akışı zamanlaması). 2026-10-24 ikinci tur:
// main 46943a8 (raket düşüşü, drop/file klibi, overhead 160 ms ileri salınım), ekipman çarpanları (GS, Gear.cs),
// maç görevleri (Gorev.cs), antrenmanın bilgi adımları ve antrenör çağrısı (Ogr.cs). Görünüm katmanı yalnız Events kuyruğunu okur ve Athlete
// alanlarından poz seçer; burada UnityEngine yok ki bot maçıyla Unity'siz test edilebilsin.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public class SvAnim { public string clip; public float t, d; public ServisPlan plan; }

    public class Athlete
    {
        public float x, y, vx, vy, px = float.NaN, py;
        public float tx = float.NaN, ty;
        public float sw, swHiz = 4, dive, jump, hop, stun, prepA, splitT, manualT, prepT = float.NaN, nefes = 1;
        public bool yat;
        // Figürün kendi adım boyu (2026-10-27, oyuncak oranı: tiplerin bacak boyu %35'e dek farklı; ADIM_BOY statik ve son
        // yüklenen figürünkiydi, öbür oyuncunun ayağı kayıyordu). PlayerView yazar; null ise ADIM_BOY (Core testleri, HTML).
        public Dictionary<string, float> adimBoy;
        // Adım tavanı (tur/sn) aynı nedenle figürün: kısa bacak aynı hızda daha sık adım atar (oyuncak atlet chassé adımı 0,57 m,
        // eski 0,99 m; 3,6 tavanla 2 m/s üstünde ayak kayardı). NaN = AYAK_TUR_MAX.
        public float ayakTurMax = float.NaN;
        public string clip = "idle", prepClip, shot = "low", hand = "fore", prepShot, prepHand, svClip, svTur;
        public SvAnim svAnim;
        // ayak işi (HTML ayakIsi): yumuşatılmış hız, adım fazı, seçili ayak klibi ve aday klibin süresi
        public float qx = float.NaN, qy, svx, svy, vAn, runPh, adayT, idlePh, splitCik, ayakSure, yuruAltT, prepAdayT; public bool yuru, hamleGor, hamleKilit; public string ayakKlip, adayAd, prepAdayAd;   // hamle*: görünüm (PickClip)
        // Gövde dönüşü (2026-10-27, ekran/kosu; yalnız görünüm): figürün fileye göre yaw'ı (derece, + = sağa döner, sağ omuz
        // geriye). Match.AyakIsi yazar, PlayerView uygular; kural okumaz. donSektor: 0 öne, 1 sağ/geri-sağ, −1 sol/geri-sol.
        // donusAyak: leğen ve bacakların yaw'ı (ayak işi klibi bu çerçevede seçilir); hazırlıkta gövde fileye dönerken bacaklar
        // gidişte kalır, fark (en çok DON_KALCA) PlayerView'da leğene verilip omurgada geri alınır.
        public ServisBeden svBeden;   // figürün ölçüleri (yalnız servisin görüntüsü için; PlayerView yazar)
        public float donus, donusAyak, servisHedef; public bool servisKarsila; public int donSektor; public bool ustGeri;   // ustGeri: baş üstü forehand/baş arkası topa gidiyor (AyakIsi: raket omzu geriye). servisHedef: serviste bakılacak yer (servisçide çapraz kutu, karşılayanda servisçi; °, + = raket tarafı; Match.ServisDonusu)
        public float servisDon { get { return VurusSecim.ServisDon(servisHedef, servisKarsila ? null : svClip); } }   // figürün döneceği açı: klibin kendi dönüklüğü düşülür
        // Raket eli (2026-12-24, yasin: "raket elini seçebilmeli sağlak mı solak mı"): 1 sağlak, −1 solak. Yan hesaplar (forehand/
        // backhand tarafı, round-the-head, gövde dönüşü, yan adım) raket tarafına göredir: Match.YanK. Klip adları raket tarafından
        // okunur (chasse_r = raket tarafına), PlayerView solakta pozu aynalar. Erişim, hız, süre ve isabet iki elde aynıdır.
        public int el = 1;
        public float fakeUntil = -9, fakeX;   // aldatılan rakip: bu ana dek ters yöne çıkar
        public float mvx, mvy;   // rakibin koşu hızı (MoveAcc); ben vx/vy kullanırım (RunMe)
        // İmza vuruşu hazırlığı (Core/Imza, 2026-10-26): imzaT > 0 iken görünüm pozu tutar ve ışığı yakar; imzaId hangisi.
        public float imzaT; public string imzaId;
        public float fakeY;   // aldatılan oyuncu (Vex, gölge flick): Kolay'da kendiliğinden koşu bu ana dek yanlış yöne
        // Temas noktası (yalnız görünüm, 2026-10-27 gece; PlayerView uzanma katmanı): son vuruşun kort koordinatı ve sayacı.
        // StartFlight yazar, kural okumaz. Raket kafası temas karesinde buraya oturtulur.
        public float tmX, tmY, tmZ; public int tmN;
        public bool HasTarget { get { return !float.IsNaN(tx); } }
        // Maç sonu dansının sporcusu (yalnız görünüm, 2026-12-28): aynı yerde duran, soluklanmış, fileden en az pay (m) uzakta bir kopya.
        public Athlete Dansci(float pay)
        {
            var o = (Athlete)MemberwiseClone(); float d = y - Court.NET; o.y = Court.NET + (d < 0 ? -1 : 1) * Math.Max(Math.Abs(d), pay);
            o.vx = o.vy = o.svx = o.svy = o.mvx = o.mvy = o.sw = o.dive = o.jump = o.hop = o.stun = o.prepA = o.donus = o.donusAyak = o.servisHedef = o.imzaT = o.vAn = 0; o.nefes = 1; o.tx = o.prepT = float.NaN;
            o.clip = "idle"; o.prepClip = o.svClip = o.ayakKlip = null; o.svAnim = null; o.yuru = o.yat = o.hamleGor = false; return o;
        }
    }

    public class Intercept
    {
        public float t, x, y, z, side = float.NaN;
        public string who, opType, el;   // el: aynı topa yeniden plan yapılınca önceki planın eli ("back"/"fore"; HitSide korur)
        public bool overhead, kill, lunge, leave, zor, gec;   // zor: rakip topa son anda yetişti (Baski), dönüşü gevşek; gec: baş üstü topa forehand'le yetişemez, sırt fileye backhand (HitSide)
        public string imza; public float imzaBas; public bool imzaBasladi;   // rakibin imza vuruşu: hazırlığın başlayacağı uçuş anı
    }

    public struct Reach { public bool lunge, over, kill, uzan; public float d; }   // uzan: Usta'da baş üstü topa iç halkanın dışından kurtarış (USTA_UZAN)

    // Kaydırma: piksel değerleri 640 px yükseklikli referans ekrana ölçeklenmiş (HTML ile aynı eşikler).
    // 2026-10-26 aldatıcı vuruş jesti (Core/Aldatma.JestOku): bekle = dokunuştan kaydırmaya geçen sn, kavis = yayın yönü
    // (-1 sola, 0 yok, +1 sağa), kirik = V çizgisi. Verilmezse 0/false: eski kaydırma birebir.
    public struct SwipeInput { public float dx, dy, speed, dist, R, side, bekle; public bool tap, curved, kirik; public int kavis;
        // Kort yönü (2026-11-22, yasin: "nereye yapıldıysa vuruş o directiona aksiyon almalı"): kaydırmanın kort zeminine izdüşümü,
        // yan/ileri oranı. Görünüm (GameRoot) kameradan hesaplar; kortVar yoksa (bot, test) eski ekran oranı geçerli.
        public float kortR; public bool kortVar; }

    public struct ShotPlanR { public string type; public float tx, d, val, hx, hy, hz, sp; public bool byAngle, bh, over, rth, arka; }

    // Imza: rakip imza vuruşunun hazırlığına başladı (type = imza kimliği, k = hazırlık süresi); Okudun: oyuncu imzayı cevapladı.
    public enum Ev { Hit, Net, Tape, Cord, Floor, Point, Text, Split, MatchEnd, Serve, Hawk, Flow, Gorev, Aldat, Perfect, Kurtaris, Imza, Okudun, Karsila }

    public class GameEvent
    {
        public Ev kind; public string who, type, quality, text; public float x, y, z, k; public bool big, slice, serve, arka; public int onem = 1;   // arka: gövdenin gerisinden smaç (ARKA_SMAC), GameRoot hissini düşürür
    }

    // Rakip kimliği (HTML STIL): global kısa ad, tarz, forma rengi; forma oyuncununkine yakınsa yedek renk.
    // 2026-10-26 (tasarım Ek A.2): değerler veri/stil.json'dan (KariyerVeri). aldatP: rakibin aldatıcı vuruş olasılığı (Vex),
    // uyum: oyuncunun son 8 vuruşuna göre yer alma (Aria, en çok .3), imza: patron olduğunda imza vuruşu (Core/Imza).
    // kariyer: genel basamak indeksi (tur·6 + basamak; Tur 1'de eski indeks), -1 serbest maç.
    public class Style
    {
        public string id, isim, renk, yedek, ad, ipucu, imza; public string[] ustK, altK; public float[] ustP, altP;
        public float hiz, hata, ev, yorK = 1, geriK = 1, aldatP, uyum; public int kariyer = -1;
        // 2026-10-26: imza yalnız patron bayrağıyla ateşlenir. stil.json'daki taban tarz imzayı taşır (harita/maç kartı adını
        // gösterir), serbest maç o taban nesneyi kullandığı için imza kimliğine bakmak yetmez; bayrağı yalnız KariyerVeri.Rakip koyar.
        public bool patron;
        // 2026-11-07 (inceleme, fikir 4): rakibin kendi sevinci (stil.json sevinc/macSonu). Önceden rakip her sayıda sabit "yumruk",
        // maç sonunda sabit "zafer" yapıyordu; Dolap metni "kendi sevincini yapar" diyordu. Seçim Kozmetik.RakipSecim'de doğrulanır.
        public string sevinc, macSonu;
        // 2026-12-14 (yasin: kalan geliştirmeler, "sayıyı kaybedenin tepkisi"): rakibin sayı kaybındaki kişiliği (stil.json kayip.uzun /
        // kayip.orta). uzun = SEV_UZUN ve üstü ralli (eskiden herkes "of"), orta = SEV_TER ve üstü (eskiden herkes "ter"). Boş ya da
        // listede olmayan kimlik varsayılana düşer. Yalnız görünüm (PlayerView.Sevinc); kural, zamanlama ve online paket aynı.
        public string kayipUzun, kayipOrta;
        public static readonly string[] KAYIP_TEPKI = { "of", "ter", "tel", "raket_vur", "bas_salla", "nefes" };
        public static string KayipGecerli(string id) { return id != null && Array.IndexOf(KAYIP_TEPKI, id) >= 0 ? id : null; }
        // 2026-10-26 Tur 3–4 ve Usta yolu (adım 9, §3.2): tepki = rakibin topa çıkış gecikmesi (sn; eskiden sabit .18), hucum =
        // smaç ve drive seçiminin ağırlık çarpanı (1 = veri olduğu gibi). imzaAra/imzaP = imza sıklığı kuralı (Core/Imza; Günün
        // maçı "Patron provası" sıklaştırır, maç başı en çok IMZA_AZAMI değişmez). usta = Usta yolu basamağı (-1 değil).
        public float tepki = .18f, hucum = 1, imzaP = Match.IMZA_P; public int imzaAra = Match.IMZA_ARA, usta = -1;
        // 2026-11-20 her rakip ayrı biri (Core/Rakipler): uretilen = adı ve görünüşü oyuncunun tohumundan üretilmiş kariyer/Usta
        // rakibi (karnesi tutulmaz, rövanş lafı yok); model = rakibin kendi modeli (null = oyuncunun modeli, eski davranış);
        // gor = üretilmiş görünüş (null = stil.json gorunum + tur döngüsü); ozellik = tek artı/eksili kişilik (stil.json ozellikler).
        public bool uretilen; public string model, ozellik, ozellikAd, ozellikN; public RakipGorunum gor;
        // 2026-11-30 (yasin: "skinlerime para verdim ama rakip dereceli ve lobide benim tipimi olduğu gibi görmüyor"): online
        // rakibin oyuncu kartı. Doluysa figür ve portre gor/stil.json yerine karttaki model ve kozmetiklerle kurulur (PlayerView.Rakip).
        public OyuncuKarti kart;
        public Style Clone() { return (Style)MemberwiseClone(); }
    }

    // Kariyer basamağı (veri/kariyer.json): uzunluk 0 = oyuncunun seçtiği maç uzunluğu; gorev = 2. yıldızın sabit görevi.
    public class Kariyer { public string stil, yer, saha, gorev, degistirici; public float g, tepki = 1; public int tur, basamak, uzunluk; public bool patron, imza; }

    public class ServeBox { public string who; public float x0, x1, y0, y1; }

    public class MatchOptions
    {
        public bool easy = true, reduce, ilk; public int target = 21; public Style stil; public string saha = "salon";
        public int bestRally; public bool ogr, ogrKisa, kosuYardim; public float rakipK = 1; public string formaRenk = "#4fb8ff";
        // Sert rakip (2026-11-14, yasin: "zorluk seviyesi rakibin zorluğunu ifade etsin. Manuel hareket ayrı bir özellik"): rakibin
        // hız/hata/hücum profili ve Usta gücü eskiden `easy`'ye (otomatik koşu) bağlıydı; elle koşan oyuncu kendiliğinden güçlü rakip
        // alıyordu. Artık ayrı: oyun Zor/Usta zorlukta true verir. null = eski davranış (!easy; bot testleri ve eski imzalar).
        public bool? sert;
        public bool solak;   // 2026-12-24: oyuncunun raket eli (Ayar.solak); rakibinki karttan (online) gelir
        public GearStats gs;   // ekipman çarpanları (Gear.Hesap); null = nötr (bot testleri, eski imza)
        // 2026-10-26: Günün maçı değiştiricisi (Core/Gunluk; null = yok) ve antrenman görevi (Core/Dril; ogr ile birlikte).
        public string degistirici; public DrilTanim dril;
        // 2026-12-26 ders (Core/Rehber, Core/Ders): oynanacak adımlar (null = ilk açılış), bölüm kimliği, dongu = Nasıl oynanır sahnesi (hep gösterir).
        public string[] ders; public string dersBolum; public bool dersDongu;
        public bool kontrol;   // 2026-12-28 geç okumanın dengesi (Match.KontrolRakip); false = eski rakip (bot testleri, ilk maç, online)
        public float kontrolPay = 1;   // 2026-12-28 o gücün payı (Ilerleme.KontrolPay): kayıptan sonra 0
        public bool nisanDers;   // 2026-12-27 ilk açılış dersinin sonunda nişan ölçülür (Core/Nisan)
        // 2026-11-07 online (Core/Uzak.cs): uzak = rakip karşı telefondan gelir; uzakServis = ilk servis kimde ("me"/"op").
        public bool uzak; public string uzakServis;
        public int yardim;   // 2026-10-29: Ilerleme.Yardim kademesi (0 = yok); Usta yolu ve antrenmanda uygulanmaz
        // 2026-11-11 (inceleme, fikir 20:05 #1): lastik bant kademeye bağlı. Geride kalan oyuncuya rakibin yavaşlaması ve
        // sapması Kolay'da oyuncuyu masada tutar; Zor/Usta oyuncusu ise geri dönüşünü "rakip bıraktı" diye okuyordu.
        // Çarpan Game/Ayar.ZORLUK_LASTIK'ten gelir (Kolay 1, Orta .7, Zor .3, Usta ve Usta yolu 0; Usta daveti koşu yardımlı olduğu için Zor); 1 = eski davranış.
        public float lastik = 1;
        // 2026-12-13 kişiye göre kaydırma hızı (Core/HizOlcek): oyuncunun ham kaydırma hızı bu çarpana bölünür. 1 = ölçülmemiş (eski).
        public float hizK = 1;
    }

    public partial class Match
    {
        public readonly Athlete me = new Athlete(), op = new Athlete();
        public readonly int[] sc = new int[2];
        public readonly NetWave net = new NetWave();
        public readonly List<GameEvent> events = new List<GameEvent>();
        public GearStats GS = GearStats.Notr;
        public Shuttle s; public Intercept icpt; public ServeBox serveBox; public Style stil;
        public string server = "me", serveMsg = "", saha = "salon";
        public int rally, maxRally, pstreak, target = 21, bestRally;
        public float energy, clock, opHitAt = -9, wait, betweenT, freeze, slow = 1, slowT;
        // 2026-11-10 inceleme (fikir 07:06 #6): servis ipucu bayrağı "hint" kalktı; okuyan yoktu. İpucu kararı tek yerde: Hud.ServisSeridi
        // (Öğretici dönemi). Online paket ve kayıt bu alanı hiç taşımadı.
        // Son sayı sıçrayarak smaçla mı alındı (yalnız görüntü ve sayı arası süresi; Point yazar, bir sonraki Point'e kadar geçerli).
        public bool sovSayi;
        public bool sert;   // MatchOptions.sert notu: rakip profili (Usta gücü, hız, hücum, hata); easy yalnız oyuncunun koşusu
        public bool easy = true, reduce, ilk, between, split, splitPending, over, matchDone, deceive, kisaBekle, flow;
        public Action svPending;
        // maç sonu istatistiği (HTML oInfo)
        public float enHizliSmac; public int smashes, kills, perfects, deceives, splits, tepeden, saves, outsLeft, slices, smacSayi, outsBen, smacKarsila, dropSayi, rakipSmacSayi, rakipFileSayi, rakipYerSayi;   // smacKarsila: karşılanan rakip smacı; dropSayi: drop ile alınan sayı (kariyer görevleri)   // outsBen: dışarı giden kendi vuruşum (servis hariç), maç sonu ipucu   // rakipSmac/FileSayi: rakibin kendi vuruşuyla aldığı sayı (Ozet.Ipucu, 2026-11-07)
        // 2026-12-20 en çok kaçan vuruş (Ozet.EnCokKacan, yasin "Hepsine başla"; öneri belgesi #5): kendi topumun fileye takıldığı ya da
        // dışarı gittiği vuruş türüne göre (servis hariç). Yenilgi ipucu ve ders kısayolu bu sayaçtan seçer. Anahtar Ozet.KacanTur.
        public readonly Dictionary<string, int> kacan = new Dictionary<string, int>();
        // Vuruş ustalığı (2026-12-20, Core/Ustalik): bu maçta çizgi başına temas (ustKul) ve tam orta (ustTam); yalnız oyuncu (me).
        public readonly int[] ustKul = new int[Ustalik.KUL_N], ustTam = new int[Ustalik.N];
        bool nefesUyari, nefesIlk, opUyari, rekorBuMac;
        // hakemler (görünüm okur): baş hakemin el hareketi süresi, kime, servis el değişti mi; servis hakeminin yönü
        public float hakemT, hakemT0 = 1.4f, sjT; public string hakemYon, sjYon; public bool hakemSO;
        readonly Random rng;

        // Klip içinde temas anı (karakter.py anahtar zamanları); HTML CLIP_HIT ile aynı.
        public static readonly Dictionary<string, float> CLIP_HIT = new Dictionary<string, float> {
            // 46943a8 (raket düşüşü, drop/file klibi): CLIP_HIT = (hit+0.05)/n, overhead 14 kare.
            {"smash",.6464f},{"clear",.6464f},{"drive",.4654f},{"kill",.4654f},{"low",.5062f},{"lunge",.5062f},{"serve",.5025f},{"serve_gec",.5525f},{"serve_bh",.505f},{"serve_flick",.505f},{"block",.4654f},
            {"bh_over",.505f},{"bh_drive",.4654f},{"bh_kill",.4654f},{"bh_low",.5062f},{"bh_lunge",.5062f},{"jump",.6464f},{"drop",.6464f},{"rth",.6464f},{"net",.5062f},
            // 2026-11-20 teknik vuruşlar (karakter.py): türedikleri klibin anahtar zamanları ve kare sayısı (temas kesri aynı).
            {"bh_drop",.505f},{"bh_net",.5062f},{"net_spin",.5062f},{"block_govde",.5083f},
            // 2026-12-18 arka saha nizami backhand (karakter.py bh_arka_*): baş üstü 13 kare, temas 8; drive 9 kare, temas 4.
            {"bh_arka_clear",.6192f},{"bh_arka_smash",.6192f},{"bh_arka_drop",.6192f},{"bh_arka_drive",.45f},
            // 2026-12-20 üç file vuruşu (Core/FileVurus, karakter.py): net/bh_net ızgarası (8 kare, temas 2, hazırlık 1).
            {"net_spin_sag",.5062f},{"bh_net_spin",.5062f},{"bh_net_spin_sol",.5062f},{"net_capraz",.5062f},{"bh_net_capraz",.5062f}};
        // 2026-12-19 hızlı vuruşlar 13 poz (karakter.py hizli(): kill, bh_kill, drive, bh_drive, block): temas karesi 6, hazırlık 4,
        // CLIP_HIT = (6 + .05) / 13. block_govde eski 6 karelik ızgarada kalır.
        // Klip başına poz (kare) sayısı: hazırlıkta "geri salınımın tepesinde bekle" kuralı kare indeksleriyle yazıldı.
        // Görünüm FBX'in <model>_clips.json'undan günceller; varsayılanlar karakter.py CLIPS ile aynı.
        public static readonly Dictionary<string, int> CLIP_N = new Dictionary<string, int> {
            {"idle",8},{"run",8},{"smash",14},{"clear",14},{"drop",14},{"net",8},{"drive",13},{"kill",13},{"low",8},{"lunge",8},{"serve",20},{"serve_gec",20},{"serve_bh",10},{"serve_flick",10},{"block",13},
            {"bh_over",10},{"bh_drive",13},{"bh_kill",13},{"bh_low",8},{"bh_lunge",8},{"split",7},{"chasse_r",8},{"chasse_l",8},{"fwd",8},{"back_r",8},{"back_l",8},{"jump",14},{"yorgun",10},{"kros_r",8},{"kros_l",8},{"geri_r",8},{"geri_l",8},{"rth",14},{"bh_drop",10},{"bh_net",8},{"net_spin",8},{"block_govde",6},{"karsila",8},{"bh_arka_clear",13},{"bh_arka_smash",13},{"bh_arka_drop",13},{"bh_arka_drive",9},
            {"net_spin_sag",8},{"bh_net_spin",8},{"bh_net_spin_sol",8},{"net_capraz",8},{"bh_net_capraz",8}};
        // Raket bir maç boyunca hep aynı elde (yasin 2026-10-19): backhand el değiştirme değil, kendi klibi. Solakta (Athlete.el, 2026-12-24)
        // aynı klipler PlayerView'da bütün pozuyla aynalanır.
        public static readonly Dictionary<string, string> BH = new Dictionary<string, string> {
            {"smash","bh_arka_smash"},{"clear","bh_arka_clear"},{"drop","bh_arka_drop"},{"net","bh_net"},{"drive","bh_drive"},{"kill","bh_kill"},{"low","bh_low"},{"lunge","bh_lunge"},{"block","bh_drive"},{"jump","bh_arka_smash"}};
        // Arka saha nizami backhand (2026-12-18, yasin: "backcourt backend clear smash drive ve drop vuruşlarında animasyonun olması
        // gereken şekilde nizami backhand vuruş olmasını istiyorum"). Eskiden baş üstü backhand clear ve smaç aynı bh_over klibiydi
        // (el omuz üstünde, kol düz), arka sahadaki backhand drive file önü drive'ıydı (öne adım). Yeni kliplerde sol ayakla dönüş,
        // sırt fileye, son adım sağ ayakla köşeye; dirsek kaburga hizasından yükselir, ön kol çevrilip bilek kırılır. Smaç daha önde
        // ve yüksekte, drop daha alçak ve yavaş temas eder. Klibi olmayan eski model eski klibe düşer (BH_ESKI).
        // ARKA_DRIVE: oyuncu fileden bu kadar uzaktaysa (m; kısa servis çizgisi 1,98, arka çizgi 6,7) backhand drive arka saha klibi.
        public const float ARKA_DRIVE = 4f, ARKA_DRIVE_HIS = .3f;
        static readonly Dictionary<string, string> BH_ESKI = new Dictionary<string, string> { {"bh_arka_smash","bh_over"},{"bh_arka_clear","bh_over"},{"bh_arka_drop","bh_drop"},{"bh_arka_drive","bh_drive"} };
        // Baş üstü backhand mı (RTH kararı ve salınım bunları birlikte ele alır).
        public static bool BhUst(string c) { return c == "bh_over" || c == "bh_drop" || c == "bh_arka_clear" || c == "bh_arka_smash" || c == "bh_arka_drop"; }
        // Hazırlık temasa kalan süreyle oynar (HTML ce47f5c, animasyon denetimi 24 Eki): figür geri salınımın tepesinde
        // (PREP_KARE: karakter.py'deki *_PREP anahtarına en yakın kare) bekler, ileri salınım son SALINIM saniyesinde
        // oynar, temas karesi ancak raket topa değdiğinde gelir. Sıçrayarak smaçta salınım kalkıştan başlar.
        public static readonly Dictionary<string, int> PREP_KARE = new Dictionary<string, int> {
            // 46943a8: tüm kliplerde kupa/geri salınım tepesi 2. kare (raket düşüşü sonrası).
            {"smash",2},{"clear",2},{"jump",2},{"rth",2},{"bh_over",2},{"drop",2},{"net",2},{"drive",4},{"bh_drive",4},{"kill",4},{"bh_kill",4},{"low",2},{"bh_low",2},{"lunge",2},{"bh_lunge",2},{"block",4},{"bh_drop",2},{"bh_net",2},{"net_spin",2},{"block_govde",2},{"bh_arka_clear",2},{"bh_arka_smash",2},{"bh_arka_drop",2},{"bh_arka_drive",2},
            {"net_spin_sag",2},{"bh_net_spin",2},{"bh_net_spin_sol",2},{"net_capraz",2},{"bh_net_capraz",2}};
        // render turu 24 Eki: overhead'de kupa pozu ile temas arası 7 kare (raket düşüşü); 100 ms'de kareler atlanıyordu,
        // ileri salınım 160 ms (Rambely vd.: kupa→temas ~150–200 ms). Backhand overhead 130 ms.
        public static readonly Dictionary<string, float> SALINIM = new Dictionary<string, float> {
            {"jump",.28f},{"smash",.16f},{"rth",.16f},{"clear",.16f},{"drop",.16f},{"bh_over",.13f},{"bh_drop",.13f},{"bh_arka_clear",.15f},{"bh_arka_smash",.14f},{"bh_arka_drop",.16f}};
        public const float SALINIM_JUMP = .28f, SALINIM_V = .1f;
        public static bool HasClip(string c) { return CLIP_N.ContainsKey(c); }
        public const float JUMP_HIZ = 1f / .53f;   // sıçrama 0,53 sn: kalkıştan 0,28 sn sonra tepe
        // Ayak işi adım boyu (fb1b245): m / döngü; chassé ~0,7 m taşır, eskiden hepsi 1,5 m'de bir dönüp ayak kayıyordu.
        // 2026-10-26 (tüm beden turu, karakter.py dongu()): döngüler yeniden yazıldı; varsayılanlar sade modelin FBX ölçümü
        // (unity_fbx.py adim × 1,75, uçuş evresi düzeltmeli). Görünüm modelin kendi _clips.json'u ile ezer; listede olmayan klip
        // ezilmez, o yüzden yeni döngüler (run, kros_*) burada olmalı.
        public static readonly Dictionary<string, float> ADIM_BOY = new Dictionary<string, float> { {"chasse_r",.99f},{"chasse_l",.99f},{"fwd",1.43f},{"back_r",1.58f},{"back_l",1.58f},{"run",2.31f},{"kros_r",1.63f},{"kros_l",1.63f},{"geri_r",2.03f},{"geri_l",2.03f} };   // geri_*: chassé × 0,90/0,44 (2026-11-05; model kendi ölçüsüyle ezer)
        // Döngü/sn tavanı (2026-10-26): 2,6'da chassé (eski 0,7 m) 1,8 m/s'yi, öne adım 2,3 m/s'yi aşınca ayak kayıyordu (bot:
        // oyuncu öne ort. 3,3, arkaya 3,5 m/s). Yeni bantlarla en hızlı durum ~3,4 döngü/sn (geri 5,2 m/s); tavan yalnız
        // ışınlanma/çarpışma sıçramalarına karşı.
        public const float AYAK_TUR_MAX = 3.6f;
        // Yürüme eşikleri (m/s, anlık hız, histerezisli). 0,9/0,45 idi (yumuşatılmış hız titrediği için yüksek); faz yolla
        // ilerlediği için yavaş adım kaymaz, kısalır. 0,9'un altında boşta/hazırlık pozu yerinde kayıyordu (AnimOlc).
        public const float YURU_GIR = .6f, YURU_CIK = .3f, YURU_BEKLE = .12f;
        // Hız bantları (histerezisli, m/s): öne adım → koşu, chassé → çapraz koşu. Kaynak: hızlı yan harekette (≥ ~3 m/s)
        // oyuncular chassé'yi bırakıp çapraz adımla koşar; öne uzun mesafede koşu adımı. Eşikler döngüyü 2,0–3,0 döngü/sn bandında tutar.
        public const float KOSU_GIR = 3.2f, KOSU_CIK = 2.7f, KROS_GIR = 2.9f, KROS_CIK = 2.4f;
        // Geri çekilme payı (2026-11-05): fileye doğru hız bileşeni −GERI_GIR × hızdan küçükse (gidiş ≳ 115°) geri_* girer, −GERI_CIK'te (≳ 105°) çıkar.
        public const float GERI_GIR = .42f, GERI_CIK = .26f;

        // Tarzlar ve kariyer veriden (2026-10-26, KariyerVeri; değerler eski koddakiyle birebir). Hızlı maçın rastgele rakibi
        // bugünkü üç tarzdan kalır (Hızlı maç metni öyle söylüyor); yeni tarzlar kariyerde tanıtılır.
        public static Dictionary<string, Style> STIL { get { return KariyerVeri.Stil; } }
        public static readonly string[] STIL_SIRA = { "smasci", "duvar", "file" };
        // Tur 1 basamakları (mahalle/okul = ahşap, il ve bölge = salon, ulusal ve kupa = turnuva): eski KARIYER dizisi.
        // tuytop_v2.kariyer, başarımlar ve HTML devri bu altı basamağı sayar.
        public static Kariyer[] KARIYER { get { return KariyerVeri.Turlar[0].b; } }
        public static Style KariyerRakip(int g) { return KariyerVeri.Rakip(g); }

        public Match(int seed, MatchOptions o)
        {
            rng = new Random(seed); lastik = o.lastik; easy = o.easy; sert = o.sert ?? !o.easy; kosuYardim = o.kosuYardim; net.sakin = o.reduce; target = o.ilk ? 5 : o.target; reduce = o.reduce; ilk = o.ilk; saha = o.saha; bestRally = o.bestRally;
            stil = o.stil ?? STIL[STIL_SIRA[rng.Next(3)]]; me.el = o.solak ? -1 : 1; op.el = stil.kart != null && stil.kart.solak ? -1 : 1; GS = o.gs ?? GearStats.Notr;
            if (o.ogr && o.dril != null) { ogrDril = o.dril; o.ogr = true; }
            yarimAcik = o.ogr && o.dril != null && o.dril.olcu == Sonsuz.ID && Sonsuz.yarim;   // Sonsuz ralli yarım saha (maç başında sabitlenir)
            if (!o.ogr) gorevler = GorevSec();
            me.x = Court.MID; me.y = Court.L - 2.2f; op.x = Court.MID; op.y = 2.2f;
            dersListe = o.ders; dersBolum = o.dersBolum; dersDongu = o.dersDongu; if (o.ogr) { if (o.ogrKisa && o.nisanDers && dersListe == null) { dersListe = new string[Rehber.ILK.Length + 1]; Rehber.ILK.CopyTo(dersListe, 0); dersListe[Rehber.ILK.Length] = Rehber.NISAN.id; } OgrKur(o.ogrKisa); }
            if (!o.ogr) DegistiriciKur(o.degistirici);
            UstaGucu(); YardimUygula(o.yardim); ZorlukRakip(o.rakipK); kontrolPay = o.kontrolPay; if (o.kontrol && !o.uzak) KontrolRakip((easy ? 1 : KENDI_KOSAN) * (stil.usta >= 0 ? 1 : o.kontrolPay));
            // Online'da eşit güç (yasin kararı 2026-11-07, karar kartı "Dereceli online maçta ekipman gücü sayılsın mı?" →
            // "Eşit güç, ekipman yalnız görünüş"): ekipman ve tarz çarpanları nötr; raket/ayakkabı oyuncu kartında görünüşle gider.
            // Neden online'ın tamamı (yalnız dereceli değil): arkadaş maçı da iki insanın kıyası; güç farkı orada da "parayla
            // kazandı" hissi verir. Ekipman gücü kariyer, Günün maçı ve Hızlı maçta (yapay zekâya karşı) sürer.
            hizK = o.hizK > 0 ? o.hizK : 1;
            if (o.uzak && !o.ogr) { uzak = new UzakBag(); server = o.uzakServis == "op" ? "op" : "me"; GS = GearStats.Notr; }
            SetupServe();
        }
        // Usta zorluğu (2026-10-27, oyun incelemesi): Usta'da oyuncu koşar, erişim 1,15 m, ağır çekim az; rakibin gücü (g) Kolay
        // için ayarlandığından Usta'da Hızlı maç, kariyer ve Günün maçı "Usta" günü Usta botuna %0–7 kazandırıyordu (Denge
        // notu: "Usta botuyla g 1,0 %3–7"); yalnız Usta yolu kendi g'siyle (0,6) dengelenmişti. Usta yolu dışındaki Usta maçında
        // rakibin hızı ×ustaCarpan, hatası ÷ustaCarpan (kariyer.json usta.carpan; Usta yolu g'siyle aynı ölçek). Kolay maç ve
        // Usta yolu birebir eski. Antrenmanda rakip antrenördür, dokunulmaz.
        void UstaGucu()
        {
            if (!sert || ogr != null || stil.usta >= 0) return; float k = KariyerVeri.Usta.carpan; if (k == 1) return;
            stil = stil.Clone(); stil.hiz *= k; stil.hata /= k;
        }
        // Zorluk kademesi (Ayar.zorluk notu): Kolay'da rakip yumuşar, Usta'da güçlenir; Usta yolu kendi g'siyle, antrenör dokunulmaz.
        void ZorlukRakip(float k)
        {
            if (k == 1 || ogr != null || stil.usta >= 0) return;
            stil = stil.Clone(); stil.hiz *= k; stil.hata /= k;
        }
        // Geç okumanın dengesi (2026-12-28, yasin: "Rakibi de buna göre güçlendireyim mi?" → "Evet"): kaydırma daha isabetli okununca
        // maçlar kolaylaşıyordu. Rakip %25 hızlı koşar (tavan KOSU_TAVAN, oyuncunun hızı), topa %25 erken çıkar (en az TEPKI_TABAN sn) ve
        // %20 daha çok hücum eder. Hatası değişmez: ölçümde etkisi yok, yalnız daha donuk oynuyordu. Hedef her zorlukta eski kazanma
        // oranı. Benzetim (gerçek girdi yolu, orta beceride başparmak, 11 sayı, oyuncunun sayı payı; önce → yalnız geç okuma → bu ayar):
        // Kolay %43 → 53 → 42, Orta %39 → 47 → 38, Zor %39 → 50 → 39, Usta %35 → 45 → 34. Eli çok isabetli oyuncu 7-10 puan önde kalır.
        // Usta yolunda da geçerli (orada da aynı parmak); antrenör, ilk maç ve online rakip değişmez.
        // Kolay ve Orta'da payı kayıptan sonra kalkar (Ilerleme.KontrolPay): yukarıdaki ölçüm orta becerideydi, yeni
        // başlayan geç okumadan daha az kazanıp aynı güçlü rakibi alıyordu.
        public const float RAKIP_HIZ = 1.25f, RAKIP_TEPKI = .75f, RAKIP_HUCUM = 1.2f, TEPKI_TABAN = .12f;
        // Kendi koşan oyuncuda (Yarı yardımlı, Pro) sayıyı koşu belirliyor, geç okumanın payı küçük: rakip de o kadar az güçlenir (.45).
        public const float KENDI_KOSAN = .45f;
        void KontrolRakip(float g)
        {
            if (ogr != null || g <= 0) return;
            stil = stil.Clone(); stil.hiz *= 1 + (RAKIP_HIZ - 1) * g; stil.hucum *= 1 + (RAKIP_HUCUM - 1) * g; stil.tepki = Math.Min(stil.tepki, Math.Max(TEPKI_TABAN, stil.tepki * (1 - (1 - RAKIP_TEPKI) * g)));
        }
        // Yardım kademesi (Ilerleme.Yardim notu): Usta çarpanıyla aynı ölçek, onun üstüne. Kaynak tarz değişmez (Clone).
        public int yardim; public float kontrolPay = 1;   // uygulanan yardım kademesi ve geç okuma payı (ekran turu okur)
        void YardimUygula(int y)
        {
            if (y <= 0 || ogr != null || stil.usta >= 0) return; yardim = Math.Min(y, Ilerleme.YARDIM_AZAMI); float k = Ilerleme.YardimK(y);
            stil = stil.Clone(); stil.hiz *= k; stil.hata /= k;
        }
        // Eski imza (bot testleri): rastgele rakip, serbest maç.
        public Match(int seed, bool easyMode, int targetPoints) : this(seed, new MatchOptions { easy = easyMode, target = targetPoints }) { }

        float R01() { return (float)rng.NextDouble(); }
        static float Clamp(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
        static float Hyp(float a, float b) { return (float)Math.Sqrt(a * a + b * b); }
        // Clear/lift kalkış açıları (2026-10-20, HTML ile aynı): ölçülen elit clear çıkışı 42–51 m/s (arastirma/vurus_biyomekanigi.md §2).
        public const float CLEAR_A = .63f, LIFT_A = .80f;
        // Atak clear (2026-10-30, vuruş laboratuvarı; yasin: "vuruşlar arasındaki farkı maç içinde de varyasyonları kullanmak
        // adına"): baş üstünde hızlı ama smaç eşiğinin altında (sp 1,45–1,7) kaydırma alçak ve hızlı clear olur; rakibin raketinin
        // üstünden geçer, rakibe dönme zamanı az kalır. Yavaş/orta kaydırma eskisi gibi yüksek (savunma) clear.
        public const float ATAK_CLEAR_A = .40f, ATAK_CLEAR_SP = 1.45f;
        // Baş üstü drop açısı .12 → .20 rad (2026-10-26, FizikOlc): 7° ile arka sahadan fileden 1,2 m'ye düşen yörünge yoktu,
        // çözüm bandın 1 cm altına yapışıyordu (rakip drop'larının %35'i bandı sıyırdı, %10'u fileye). 11,5° ile ~14 m/s,
        // bant üstü ~15 cm, uçuş ~1,1 s, top fileden sonra dik düşer (gerçek drop: smaç gibi başlar, fileyi az farkla geçer).
        public const float DROP_A = .20f;
        public static string ClipHand(string c, string hand) { string b, e; if (hand != "back" || !BH.TryGetValue(c, out b)) return c; return !HasClip(b) && BH_ESKI.TryGetValue(b, out e) ? e : b; }
        // Oyuncunun yerine göre: arka sahadaki backhand drive kendi klibi (önceki klip arka drive ise eşikte titremesin diye pay).
        public static string ClipHand(string c, string hand, Athlete o, string onceki = null)
        {
            string k = ClipHand(c, hand);
            if (k != "bh_drive" || o == null || !HasClip("bh_arka_drive")) return k;
            return Math.Abs(o.y - Court.NET) > ARKA_DRIVE - (onceki == "bh_arka_drive" ? ARKA_DRIVE_HIS : 0) ? "bh_arka_drive" : k;
        }
        // Yazı bütçesi (yasin 2026-10-20): önem 3 her zaman; 2 en az 0,8 s arayla; 1 son yazıdan 1,8 s sonra.
        // Süre gerçek zamanla (realClock) ölçülür, yavaşlatmadan etkilenmez.
        public float realClock; float txtSon = -9, txtBuyukSon = -9;
        public static bool TanitimSade, TanitimHile; public void Say(string who, string type, float x, float y, float z, string text, int onem = 1)
        {
            if (TanitimSade && (type == "taktik" || type == "gorev" || type == "aldatma" && !TanitimHile)) return;
            if (onem < 3) { if (onem == 2 && realClock - txtBuyukSon < .8f) return; if (onem == 1 && realClock - txtSon < 1.8f) return; }
            txtSon = realClock; if (onem >= 2) txtBuyukSon = realClock;
            events.Add(new GameEvent { kind = Ev.Text, who = who, type = type, x = x, y = y, z = z, k = onem, text = text, onem = onem });
        }
        void Emit(Ev k, string who = null, string type = null, float x = 0, float y = 0, float z = 0, float kk = 0, string text = null, string q = null, bool big = false)
        { events.Add(new GameEvent { kind = k, who = who, type = type, x = x, y = y, z = z, k = kk, text = text, quality = q, big = big }); }

        // Forma rengi oyuncununkine yakınsa (RGB uzaklığı < 110) yedek renk: kortta iki oyuncu hiç karışmaz.
        public static string OpRenk(Style st, string forma)
        {
            if (st == null || st.renk == null) return "#ff7a6b";
            int[] a = Rgb(st.renk), b = Rgb(forma); double d = Math.Sqrt(Math.Pow(a[0] - b[0], 2) + Math.Pow(a[1] - b[1], 2) + Math.Pow(a[2] - b[2], 2));
            return d < 110 ? st.yedek : st.renk;
        }
        static int[] Rgb(string h) { h = h.TrimStart('#'); return new[] { Convert.ToInt32(h.Substring(0, 2), 16), Convert.ToInt32(h.Substring(2, 2), 16), Convert.ToInt32(h.Substring(4, 2), 16) }; }
        public string RakipAd(bool uzun) { return stil.isim != null ? (uzun ? stil.isim + " (" + stil.ad + ")" : stil.isim) : stil.ad; }

        // ---- servis yeri: sunucunun skoru çiftse sağ, tekse sol kare ----
        string ServeSide(string who) { return sc[who == "me" ? 0 : 1] % 2 == 0 ? "R" : "L"; }
        static float[] BoxX(string who, string side)
        {
            float[] right = who == "me" ? new[] { Court.MID, Court.SR } : new[] { Court.SL, Court.MID };
            float[] left = who == "me" ? new[] { Court.SL, Court.MID } : new[] { Court.MID, Court.SR };
            return side == "R" ? right : left;
        }
        void SetupServe()
        {
            if (ogr != null) { var a = OgrA(); if (a != null && a.bilgi == null) server = a.servis != null ? "me" : "op"; if (a != null && a.drill) OgrCagriSec(true); }   // antrenman: servis adımında sen, vuruş adımında antrenör yüksek servisle başlatır
            bool koru = SonsuzKarsi && ogr.dene > 0; float kmx = me.x, kmy = me.y, kox = op.x, koy = op.y;   // Sonsuz ralli: yeni top olduğu yerden
            s = null; me.vx = me.vy = 0; op.mvx = op.mvy = 0; me.tx = float.NaN; me.stun = 0; rally = 0; driveSeri = 0; blokSeri = 0; between = false; mola = false; icpt = null; serveMsg = ""; ImzaSifirla(); me.fakeUntil = -9; aldatHile = false;
            string sv = server, side = ServeSide(sv), rv = sv == "me" ? "op" : "me";
            float[] sb = BoxX(sv, side), rb = BoxX(rv, side);
            if (sv == "me") { me.x = (sb[0] + sb[1]) / 2; me.y = Court.NET + Court.SSL + 1.4f; op.x = (rb[0] + rb[1]) / 2; op.y = Court.NET - Court.SSL - 1.6f; }
            else { op.x = (sb[0] + sb[1]) / 2; op.y = Court.NET - Court.SSL - 1.4f; me.x = (rb[0] + rb[1]) / 2; me.y = Court.NET + Court.SSL + 1.6f; }
            serveBox = new ServeBox { who = rv, x0 = rb[0], x1 = rb[1], y0 = rv == "me" ? Court.NET + Court.SSL : 0, y1 = rv == "me" ? Court.L : Court.NET - Court.SSL };
            wait = sv == "op" ? (kisaBekle ? .7f : 1.0f) : 0; svPending = null; me.svAnim = op.svAnim = null;
            // Rakip servis türünü önceden seçer, duruşu ona göre görünür; flick kısa servisle aynı duruştan.
            float r = R01(); op.svTur = r < .58f ? "kisa" : r < .8f ? "flick" : "yuksek";
            if (ogr != null) op.svTur = "yuksek";
            op.svClip = SERVIS[op.svTur].klip; me.svClip = "serve_bh";
            if (IlkSayi && ogr == null) serveMsg = "Rakip: " + RakipAd(true);
            if (DersV != null) DersTopBasi();
            if (Dril != null) { DrilTopBasi(); if (sv == "op") wait = Dril.olcu == Sonsuz.ID ? .25f : .9f; }
            // Karşılıklı Sonsuz ralli: oyuncu ve antrenör ışınlanmaz; antrenör balıklamadan kalkar (.6 sn, dive .67 sn'de söner,
            // sayı arası .2 ile toplam ~.8) ve elindeki toplardan yenisini bulunduğu yerden besler.
            if (koru) { me.x = kmx; me.y = kmy; op.x = kox; op.y = Math.Min(koy, Court.NET - .9f); if (sv == "op") wait = .6f; }   // sonsuz ralli: antrenör durmadan besler (13:40 inceleme: .45 → .25)   // görev: antrenör yerini alır, top elle gelir
            ServisDonusu(sv, rb, sb);
            Emit(Ev.Serve, sv);
        }

        // Çizgi kuralı (BWF Law 1.1 + 13): çizgiler 40 mm ve sınırladıkları alana dahil; mantar (Ø ~26 mm) çizgiye değdiyse İÇERİ.
        public const float LW = .04f, RC = .013f;
        void Sinir(bool serve, out float x0, out float x1, out float y0, out float y1)
        {
            if (serve) { var b = serveBox; x0 = b.x0 == Court.MID ? Court.MID - LW / 2 : b.x0; x1 = b.x1 == Court.MID ? Court.MID + LW / 2 : b.x1; y0 = b.y0; y1 = b.y1; }
            // 2026-11-29 (yasin: "halfcourt trainingde çiftler çizgileri de oyun alanına dahil olur"): yarım saha sol çiftler
            // çizgisinden (x 0, dış kenar; çizgi alana dahil) orta çizgiye (dahil); yan koridor içeri. Tam saha tekler (eski kural).
            else { x0 = SonsuzYarim ? 0 : Court.SL; x1 = SonsuzYarim ? Court.MID + LW / 2 : Court.SR; y0 = 0; y1 = Court.L; }
        }
        // işaretli pay: >0 içeride, <0 dışarıda; mantarın kenarı ile alanın dış kenarı arasındaki en kısa mesafe (m)
        public float SinirPayi(float x, float y, bool serve)
        {
            float x0, x1, y0, y1; Sinir(serve, out x0, out x1, out y0, out y1);
            return Math.Min(Math.Min(x - (x0 - RC), (x1 + RC) - x), Math.Min(y - (y0 - RC), (y1 + RC) - y));
        }
        public bool IsOut(float x, float y, bool serve) { return SinirPayi(x, y, serve) < 0; }
        float LineMargin(float x, float y, bool serve) { float x0, x1, y0, y1; Sinir(serve, out x0, out x1, out y0, out y1); return Math.Min(Math.Min(Math.Abs(x - x0), Math.Abs(x - x1)), Math.Min(Math.Abs(y - y0), Math.Abs(y - y1))); }

        int Behind() { return Math.Max(0, sc[1] - sc[0]); }
        public float lastik = 1;   // MatchOptions.lastik notu
        float Lastik() { return Behind() * lastik; }
        // Nefes (kondisyon): smaç, sıçrama ve uzanma nefes yakar; nefes .4 altında koşu yavaşlar, smaç zayıflar.
        public float NefesF() { return me.nefes < .4f ? .8f + .5f * me.nefes : 1; }
        void Yor(float v)
        {
            me.nefes = Math.Max(0, me.nefes - v * GS.yorK);
            if (me.nefes < (ilk && !nefesIlk ? .6f : .25f) && !nefesUyari) { nefesUyari = true; nefesIlk = true; Say("me", null, me.x, me.y, 0, "Nefes al: clear at", 2); }
            if (me.nefes > .5f) nefesUyari = false;
        }
        public float MeSpd() { return 5.2f * GS.kosu * NefesF() * (split ? 1.3f : 1); }
        // Koşu yönü (2026-11-14, yasin: "geri geri koşmak öne gitmekle aynı hızda olmamalı, hem bizim user hem rakip için";
        // "önde kalıp arkaya atılan topa ben bazen yetişemiyorum, bot her şekilde yetişiyor"). Badmintonda öne gidiş itiş + uzun
        // hamle adımıdır, en hızlısı; yana chassé biraz yavaş; arka çizgiye dönüp chassé/makasla gitmek en yavaşı (gövde dönmek,
        // overhead hazırlığına girmek zorunda). Eskiden üç yön aynı hızdı (ölçüm GeriOlc: en yüksek hız öne/yan/geri 6,8/6,8/6,8).
        // Çarpan gidiş açısıyla sürekli: öne 1, saf yana YON_YAN, düz geriye YON_GERI (arada doğrusal, sıçrama yok). İki
        // oyuncu aynı kuralı okur: koşu (RunMe, MoveAcc) ve yetişme planı (PlanIntercept need) aynı çarpanla.
        public const float YON_YAN = .94f, YON_GERI = .82f;
        public static float YonK(float dx, float dy, bool benim)
        {
            float L = Hyp(dx, dy); if (L < .05f) return 1;
            float c = (benim ? -dy : dy) / L;   // +1 fileye doğru, −1 arka çizgiye
            return c >= 0 ? 1 - (1 - YON_YAN) * (1 - c) : YON_YAN - (YON_YAN - YON_GERI) * -c;
        }
        // Duruştan koşuya geçerek D metreyi alma süresi: en çok A ile hızlanır, v'de kalır (varışta frenleme sayılmaz: erişim
        // dairesine koşarak girilir). Oyuncunun planı (Kolay/Yardımlı kendiliğinden koşu) eskiden D / v idi: kalkış ivmesi
        // (Usta 14 m/s², 6,8 m/s'ye ~0,24 sn) yok sayılıyor, yetişemeyeceği erken ve yüksek noktaya koşup topu kaçırıyordu.
        // Ölçüm GeriOlc 60 maç: önde kalıp derine gelen topa yetişme Kolay %84 → %92, Usta %81 → %90. Rakibin planı D / v kalır:
        // 0,18 sn tepki payı kalkışını zaten karşılıyor (2026-10-26 MoveAcc ölçümü), ivmeyi eklemek onu iki kez cezalandırıyordu.
        static float KosuSure(float D, float v, float A, bool ivmeli) { if (D <= 0) return 0; if (!ivmeli) return D / v; float dHiz = v * v / (2 * A); return D >= dHiz ? D / v + v / (2 * A) : (float)Math.Sqrt(2 * D / A); }
        float MeIvme() { return (split ? 20 : (KE ? 18 : 14)) * GS.kosu; }
        // Rakibin nefesi (HTML bdf1ed5): aynı eğri; yorgun rakip yavaş koşar, isabeti bozulur, smaç yerine clear seçer.
        // Tarzlar farklı yorulur: Smaşçı ×1,3, Duvar ×0,7, File oyuncusu arkaya koşunca ×1,8.
        public float OpNefesF() { return op.nefes < .4f ? .8f + .5f * op.nefes : 1; }
        void OpYor(float v)
        {
            if (ogr != null) return; op.nefes = Math.Max(0, op.nefes - v * stil.yorK);
            if (op.nefes < .3f && !opUyari) { opUyari = true; Say("op", null, op.x, op.y, 0, "Rakip yoruldu!", 2); }
        }
        // HTML'de koşu maliyeti (metre başına .045) yazılmış ama ölçüm noktası (px) aynı karede iki kez güncellendiği için
        // hiç uygulanmıyor: rakip yalnız smaçla yoruluyor. Demo HTML'in bugünkü davranışını taşır; düzeltme kararı yasin'de.
        public static bool OP_KOSU_YORAR = false;
        float opRunX = float.NaN, opRunY;
        // KOSU_TAVAN: rakip oyuncunun kendi koşusundan (5,2 m/s) hızlı koşmaz; koşu klipleri de bu hıza kadar ölçüldü.
        public const float KOSU_TAVAN = 5.2f;
        public float OpSpd() { return Math.Min(KOSU_TAVAN, (GS.rakip * stil.hiz * (sert ? 3.6f : 3.2f) + Math.Min(.55f, (sc[0] + sc[1]) * .02f)) * OpNefesF()) - Math.Min(.8f, Lastik() * .12f); }

        // Round-the-head (stüdyo incelemesi 2026-11-05, oyun tasarımı 2): baş üstü top sol omuzun üstündeyse (backhand tarafı ama
        // gövdeden en çok RTH_ERIS uzakta, ve top RTH_Z'den yüksekte: daha alçak baş üstü topa raket başın arkasından dolanamaz) gerçek oyuncu backhand'e dönmez, raketi başın arkasından dolar: smaç mümkün, bedeli
        // daha çok nefes, biraz daha yavaş top ve kısa toparlanma (RTH_*). Daha uzaktaki top yine gerçek backhand (bh_over).
        // Klip "rth" yoksa (eski model) eski davranış birebir.
        public const float RTH_Z = 2.3f, RTH_ERIS = 1.0f, RTH_HIZ = .93f, RTH_YOR = 1.35f, RTH_TOPARLA = .12f;
        // Gövdenin gerisindeki baş üstü top (2026-11-14, yasin: "adımlama anatomik olarak hangi açılarda hangi vuruşlar
        // yapılabilir"). Smaçta raket topun üstüne ve önüne iner: temas başın önünde olmalı. Geri koşuya geç kalan oyuncunun
        // topu omzunun gerisinde kalır; oradan raket yüzü topu aşağı değil ileri-yukarı iter. Gerçekte yapılan: clear ya da
        // kesme drop; smaç denense de düz ve yavaş çıkar. Ölçüm (GeriOlc 40 maç, eski kural): rakibin smaçlarının %17'si
        // (Kolay) ve %3'ü (Usta) top gövdesinin > 0,3 m gerisindeyken vuruluyordu; bende %0–4 (kendiliğinden koşu topun
        // arkasına geçer). Kural: top gövdenin ARKA_SMAC'tan çok gerisindeyse rakip smaç yerine clear ya da drop seçer, ARKA_GEC
        // gerisindeyse dönüşü kısa ve sapmalı (savunma); oyuncunun smacı/sıçrayışı ARKA_HIZ hızında ve ARKA_UZUN daha uzun
        // (düz) gider. Oyuncunun vuruş türü değişmez: kaydırdığı vuruş çıkar, klip ile uçuş aynı şeyi anlatır.
        public const float ARKA_SMAC = .3f, ARKA_GEC = .6f, ARKA_HIZ = .85f, ARKA_UZUN = .4f;
        // Geç kalınan baş üstü top (2026-12-14, yasin: "yetişemediği toplarda backhand clear, backhand drop ve smash vuruşları da
        // yapabilmeli ... animasyon olarak görmüyorum nerdeyse hiç"; araştırma /mnt/project-files/birdie/geri_vuruslar_arastirma.md).
        // Eskiden koşu planı forehand'e yetişemeyince topu gövdenin 0,3 m soluna koyuyordu, baş üstü backhand ise 0,6 m ister
        // (HandOf): hazırlık backhand başlayıp temasta forehand clear/smaç klibine dönüyordu, bh_over/bh_drop neredeyse hiç
        // oynamıyordu. Gerçek oyuncu sol arka köşeye geç kalınca sol ayakla döner, sırtı fileye, son adımı sağ ayakla köşeye
        // atar; top gövdenin solunda (~0,7–0,9 m) ve gövde hizasında ya da biraz gerisinde, kol hafif bükük vurulur.
        //  - BH_UST: baş üstü backhand planında topun yanal uzaklığı (m). HandOf eşiği .6 ile RTH_ERIS 1,0 arası.
        //  - BH_GERI: geç kalınca topun gövdenin gerisinde kalacağı payı (m; RunMe/rakip hedefi). Topun arkasına geçecek vakit
        //    (RTH_GERI kadar daha koşu) varsa round-the-head, yoksa gerçek backhand.
        //  - Backhand smaç: forehand'den belirgin yavaş (BH_SMAC_HIZ; koçluk kaynakları "nadiren sayı kazandırır"), kısa; top
        //    gövdenin ARKA_GEC'ten çok gerisindeyse arka smaç gibi düz ve yavaş. Rakip backhand'den BH_SMAC_P olasılıkla smaçlar.
        public const float BH_UST = .8f, BH_GERI = .1f, RTH_GERI = .35f, BH_SMAC_HIZ = .72f, BH_SMAC_D = 3.6f, BH_SMAC_P = .4f;
        // Topun gövdenin ne kadar gerisinde olduğu (m; + = kendi arka çizgisi tarafında).
        static float Arkada(Athlete o, string who, float sy) { return (sy - o.y) * (who == "me" ? 1 : -1); }
        // RTH topun arkasına geçmeyi ister: top gövdenin gerisindeyse (geç kalınmış) round-the-head değil gerçek backhand.
        // Dünya x farkını oyuncunun raket tarafına çevirir (+ = forehand tarafı): sahanın öbür ucu ve solak el ayrı ayrı aynalar.
        static float YanK(Athlete o, string who) { return who == "me" ? o.el : -o.el; }
        static bool RthMu(Athlete o, string who, float sx, float sy, float sz) { if (sz <= RTH_Z || !HasClip("rth")) return false; float side = (sx - o.x) * YanK(o, who); return side < -.6f && side >= -RTH_ERIS && Arkada(o, who, sy) <= 0; }
        static string RthKlip(string clip, Athlete o, string who, float sx, float sy, float sz) { return BhUst(clip) && RthMu(o, who, sx, sy, sz) ? "rth" : clip; }
        // Hazırlıkta koşu planı varken figür henüz yerine varmadı: RTH/backhand kararı planın kendisinden (I.gec) gelir, temasta
        // yine gerçek geometri (RthKlip) karar verir.
        static string PlanRthKlip(string clip, Athlete o, string who, Intercept I, bool plan)
        {
            if (!plan || I == null || !I.overhead) return RthKlip(clip, o, who, I != null ? I.x : o.x, I != null ? I.y : o.y, I != null ? I.z : 0);
            return BhUst(clip) && !I.gec && I.z > RTH_Z && HasClip("rth") ? "rth" : clip;
        }
        bool PlanVar(Athlete o, string who, Intercept I) { return I != null && I.who == who && !float.IsNaN(I.side) && (who == "op" ? o.fakeUntil <= clock : easy && o.manualT <= 0 && o.fakeUntil <= clock); }
        // Koşu hedefinin fileye dik payı: normalde gövde topun gerisinde (top önde), geç backhand'de top gövdenin BH_GERI gerisinde.
        static float HedefY(Intercept I, string who) { float m = who == "me" ? 1 : -1; return I.gec ? I.y - BH_GERI * m : who == "me" ? I.y + (I.lunge ? .6f : .25f) : I.y - .3f; }   // rakipte balıklama payı yok (eskisi gibi)
        static string HandOf(Athlete o, string who, float sx, float sz) { float side = (sx - o.x) * YanK(o, who); return side < -(sz > 1.95f ? .6f : .25f) ? "back" : "fore"; }
        // HUD (hale etiketi, servis şeridi, Hawk-Eye kırpması) iç kuralları kopyalamasın diye salt-okur sarmalayıcılar.
        public static string HandOfPublic(Athlete o, string who, float sx, float sz) { return HandOf(o, who, sx, sz); }
        public void SinirPublic(bool serve, out float x0, out float x1, out float y0, out float y1) { Sinir(serve, out x0, out x1, out y0, out y1); }
        public string ServeSideOf(string who) { return ServeSide(who); }
        // Göğüs hizasındaki top düz salınımla vurulur (HTML ce47f5c): alçak vuruş klibi raketi yere indirip temasta fırlatıyordu.
        static string ShotClass(string type, float z, float y)
        {
            if (type == "smash" || z > 1.95f) return "over"; if (type == "drive" && z > .8f) return "drive";
            if (Math.Abs(y - Court.NET) < 2.3f && z > Court.NETH) return "kill"; if (z > .8f && type != "block" && type != "lift") return "drive"; return "low";
        }
        // Hazırlığın eli (2026-10-27, ekran/kosu; yasin "adımlamalar backhand ve forehand ..."): HandOf topun o anki yerine
        // göre oyuncunun kendi konumundan bakıyordu; oyuncu kesişme noktasına koşarken göreli yan değişip hazırlık pozu
        // forehand↔backhand atlıyordu (VurusOlc 12 maç: hazırlıkta el değişimi bende 265, rakipte 286 / ~1100 temas; sonra 42 / 6, temasta el
        // değişimi 2 → 30 / 6 → 8: atlama hazırlığın ortasından temasın kendisine kayar, vuruş hareketi onu örter). Koşu
        // planlıysa (rakip; Kolay'da kendiliğinden koşan ben) el, planın seçtiği vuruş tarafından (HitSide: karar bir kez
        // verilir) gelir; temasta yine HandOf (gerçek temas noktası) karar verir. Plan yoksa (elle koşu) eski kural.
        string PrepEl(Athlete o, string who, float sx, float sz, Intercept I)
        {
            bool plan = PlanVar(o, who, I);
            if (!plan) return HandOf(o, who, sx, sz);
            string e = I.side * YanK(o, who) < 0 ? "back" : "fore";
            // Son anda forehand noktasına varamayan oyuncu (top hâlâ sol yanında) backhand'e erken döner: temasta HandOf backhand
            // diyecek, el değişimi hazırlıkta (yumuşak) olsun, temas karesinde sıçramasın (2026-12-14, BotMac temasEl).
            if (e == "fore" && s != null && I.t - s.t < GEC_DONUS && HandOf(o, who, sx, sz) == "back") e = "back";
            return e;
        }
        // Elle koşuda gösterilen hazırlığın eli: topun o anki yanından değil, oyuncunun temasta olacağı yerden (2026-12-28). Sol arka köşeye koşan
        // oyuncu top daha uzaktayken backhand'e, sonra yine baş arkasına dönüyordu. Yalnız görünüm: prepHand (vuruşun kuralı) eskisi gibi.
        string VarisEli(Athlete o, Intercept I, out float vx, out float vy)
        {
            float kal = Math.Max(0, I.t - s.t); vx = o.x; vy = o.y; if (!o.HasTarget && kal > .3f) { vx = I.x - .1f * YanK(o, "me"); vy = I.y; return "fore"; }   // daha koşmadı: vakit varken forehand kurulur
            if (o.HasTarget) { float dx = o.tx - o.x, dy = o.ty - o.y, d = Hyp(dx, dy), yol = MeSpd() * YonK(dx, dy, true) * kal, k = d <= yol || d < 1e-3f ? 1 : yol / d; vx += dx * k; vy += dy * k; }
            float yan = (I.x - vx) * YanK(o, "me");
            return yan < -RTH_ERIS || yan < -.6f && I.y - vy > BH_GERI ? "back" : "fore";
        }
        public const float GEC_DONUS = .2f;   // sn: temasa bu kadar kala hazırlık eli gerçek yana döner
        // Temas eli: hazırlıkta backhand gösterildiyse ve top iki elin de doğru sayıldığı aradaysa (gövdenin en çok .1 m sağı)
        // backhand kalır; HandOf'un tek eşiği temas karesinde pozu forehand'e sıçratıyordu. Görüntü ve vuruş (ShotPlan) aynı eli kullanır.
        static string TemasEl(Athlete h, string who, float hx, float hz)
        {
            string e = HandOf(h, who, hx, hz);
            if (e == "fore" && h.prepA > .5f && h.prepHand == "back" && (hx - h.x) * YanK(h, who) <= .1f) e = "back";
            return e;
        }
        // Pozisyon: forehand tarafı önde; forehand noktasına yetişemiyorsa backhand noktası. Karar bir kez verilir.
        // Backhand bölgeleri (2026-12-14, yasin: "sağlak biri için sol öne yetişemeyeceğimiz topa ya da önde kaldığımızda arkaya
        // aşırılan topa backend çok sık kullanılır"): sağlak oyuncu sol ön köşede (file önü, hamle, lift) topun etrafından
        // dönüp forehand'e geçmez, sağ ayak önde backhand oynar; önde yakalanıp sol arkaya aşırılan topta da geri dönüp
        // forehand'e geçecek vakti yoktur: vakit varsa round-the-head, yoksa sırt fileye backhand (I.gec). Bu bölgelerde
        // backhand noktası forehand'den belirgin uzak değilse (BH_PAY) backhand seçilir.
        //  - BH_ON_Y: file önü bölgesi (fileden m; kısa servis çizgisi 1,98). BH_SOL_X: top sahanın sol yarısında (orta çizgiden m).
        //  - BH_ONDE: oyuncu bu kadar öndeyken (fileden m) arkaya aşırılan top; BH_ASIRI: top oyuncunun en az bu kadar gerisinde.
        //  - BH_ALT: alçak backhand'de topun yanal payı (HandOf eşiği .25; eskiden .3, temasta forehand'e kayma payı dardı).
        public const float BH_ON_Y = 2.3f, BH_SOL_X = .25f, BH_ONDE = 3.2f, BH_ASIRI = 2.0f, BH_PAY = .2f, BH_ALT = .4f;
        float HitSide(Athlete o, string who, Intercept I)
        {
            if (!float.IsNaN(I.side)) return I.side;
            float m = who == "me" ? 1 : -1, my = YanK(o, who), fh = (I.kill || I.lunge ? .3f : .45f) * my, bh = -(I.overhead || I.z > 1.95f ? BH_UST : BH_ALT) * my;   // göğüs üstü (file vuruşu): HandOf .6 ister
            float spd = who == "me" ? 5.2f * GS.kosu : OpSpd(), tt = Math.Max(0, I.t - s.t) * .9f;
            float dF = Hyp(I.x - fh - o.x, I.y - o.y), dB = Hyp(I.x - bh - o.x, I.y - o.y);
            float topOn = (I.y - Court.NET) * m, oyOn = (o.y - Court.NET) * m;   // fileden uzaklık (m): top ve oyuncu
            bool sol = (I.x - Court.MID) * my < -BH_SOL_X || (I.x - o.x) * my < -.6f;   // backhand yarısı (solakta sağ)
            bool solOn = !I.overhead && topOn < BH_ON_Y && sol, asiri = I.overhead && oyOn < BH_ONDE && topOn - oyOn > BH_ASIRI && sol;
            I.side = I.el != null ? (I.el == "back" ? bh : fh) : ((solOn || asiri) && dB <= dF + BH_PAY && dB <= spd * tt) || (dF > spd * tt && dB < dF - .3f) ? bh : fh;
            // Baş üstünde backhand tarafı: topun arkasına geçecek vakit yoksa (RTH_GERI daha koşu) geç kalınmıştır, sırt fileye backhand.
            I.gec = I.overhead && I.side == bh && dersEl != null && who == "me" ? DersV != null && DersV.bh : I.overhead && I.side == bh && !(I.z > RTH_Z && HasClip("rth") && dB + RTH_GERI <= spd * tt);
            return I.side;
        }

        void ServisGorunum(Shuttle s, string from, float hz)
        {
            var p = servisPlani; servisPlani = null; if (p != null) { s.gx = p.gx; s.gy = p.gy; s.gz = p.gz; s.gT = p.gT; return; }
            var o = from == "me" ? me : op; ServisPlan.Kayma(s.servisTur, from == "me", o.el, o.servisHedef, s.vx, s.vy, hz, o.svBeden, out s.gx, out s.gy, out s.gz, out s.gT);
        }
        float SliceKd(string from, bool slice) { return slice ? Shuttle.KD * (1 + .35f * (from == "me" ? GS.slice : 1)) : Shuttle.KD; }
        void StartFlight(string from, float vx, float vy, float vz, float hx, float hy, float hz, bool isServe, string type, bool isSuper, string q, bool slice = false)
        {
            string oncekiVurus = s != null ? s.vurus : null; var onceki = s;
            s = new Shuttle { x = hx, y = hy, z = hz, vx = vx, vy = vy, vz = vz, from = from, serve = isServe, type = type, super = isSuper, kd = SliceKd(from, slice), slice = slice, vurus = vurusAdi ?? type,
                hx = hx, hy = hy, hz = hz, zTepe = hz, v0 = (float)Math.Sqrt(vx * vx + vy * vy + vz * vz), servisTur = isServe ? servisTurSon : null }; vurusAdi = null; if (isServe) ServisGorunum(s, from, hz); FileUygula(s, isServe, slice);   // 2026-10-26: Kesici raket / Aldatıcı tarzı slice sapmasını büyütür (GS.slice, nötr 1)
            rally++; maxRally = Math.Max(maxRally, rally);
            if (uzak != null && from == "me") UzakVurusGonder(q);   // online: vuruşum karşıya (Core/Uzak)
            driveSeri = s.vurus == "drive" && oncekiVurus == "drive" ? driveSeri + 1 : 0;
            if (driveSeri == 2) Say(null, null, Court.MID, Court.NET, 2.2f, "Drive düellosu!", 2);   // üçüncü drive
            if (from == "me") pencereVurus = true;   // vuruşla kapanan pencere hızlı çıkar (PencereAdim)
            vurusY = hy;   // Günün maçı "file" değiştiricisi: son vuruşun derinliği
            if (from == "op") { opHitAt = clock; split = false; tarzHile = false; aldatHile = false; if (splitPending) { splitPending = false; DoSplit(); } } else { split = false; splitPending = false; }
            // Usta merkeze dönüş (2026-11-01, Ar-Ge P2): vuruştan sonra oyuncu orta tabana kendiliğinden süzülür (Kolay'ın RunMe
            // hedefiyle aynı nokta); yeni bir dokunuş hedefi değiştirir. Eskiden vuruş sonrası toparlanma da tamamen elle idi ve
            // oyuncu her rallide iki kez konum seçiyordu; zorluk topa gitmekte kalsın, geri dönüş angarya olmasın.
            if (from == "me" && !isServe && !easy && ogr == null) { me.tx = Court.MID; me.ty = Court.L - 3.3f; me.manualT = 0; }
            var h = from == "me" ? me : op;
            h.tmX = hx; h.tmY = hy; h.tmZ = hz; h.tmN++;
            h.sw = 1; h.shot = isServe ? "low" : (h.prepShot == "lunge" ? "lunge" : ShotClass(type, hz, hy));
            {   // sınır bölgesinde gösterilen hazırlık kazanır: poz temasta sıçramasın (file önünde smaç = kısa öldürme salınımı)
                string ps = h.prepShot, c0 = h.shot;
                if (!isServe && h.prepA > .5f && (ps == "low" && c0 == "drive" && hz < 1.3f || ps == "drive" && c0 == "low" && hz > .6f || ps == "kill" && (c0 == "over" && hz <= 1.95f || c0 == "drive" && hz > 1))) h.shot = ps;
            }
            h.hand = isServe ? "fore" : TemasEl(h, from, hx, hz);
            // 2026-11-21 (yasin: "eksik bazı vuruşların eklenmesi"): blok klibi hiç oynamıyordu. Oyuncunun bloğu uçuşa "drop" diye
            // gider (ft), klip kararı uçuş türüne baktığı için blok net/alçak vuruş gibi görünüyordu; vuruşun kendi adı s.vurus'ta.
            // Rakibin Plan'ında blok yok: smaca baskı altında verdiği file önü dönüşü (Baski: opType drop) gerçekte bloktur.
            string vk = s.vurus == "block" || from == "op" && type == "drop" && SmacaKarsi(onceki) ? "block" : type;
            string c = isServe ? (h.svClip ?? "serve") : h.shot == "lunge" ? "lunge" : h.shot == "over" ? (type == "jump" || h.jump > 0 ? "jump" : type == "smash" ? "smash" : type == "drop" && HasClip("drop") ? "drop" : "clear") : h.shot == "drive" ? "drive" : h.shot == "kill" ? "kill" : vk == "block" ? "block" : type == "drop" && HasClip("net") ? "net" : "low";
            h.clip = RthKlip(ClipHand(c, h.hand, h, h.prepClip), h, from, hx, hy, hz);
            // 2026-12-26: gösterilen vuruş topun gövdeye göre yerinden (Core/VurusSecim); hız ve etiket h.hand'de, değişmez.
            if (!isServe) h.clip = GosterKlip(c, h.clip, h.shot, h, (hx - h.x) * YanK(h, from), Arkada(h, from, hy), hz, onceki, h.prepA > .5f ? h.prepClip : null);
            // 2026-12-20 (Core/FileVurus): file vuruşunun klibi artık vuruşun kendisinden (düz / spin / çapraz). Eskiden fileye 1 m'den
            // yakın her forehand net vuruşu spin klibiyle oynuyordu, spinsiz düz file hiç görünmüyordu.
            if (s.fileTur != null) h.clip = FileKlip(h.clip, s.fileTur, s.spinYon * h.el);   // spinYon dünyada; klip raket tarafına göre
            // Takip vuruşa göre (fb1b245, denetim #5/#16): smaç/clear 300 ms, drop 200, drive 180, file öldürme 150,
            // net vuruşu 120, blok 100, lift 250; hamle toparlanması 300 ms. Eskiden hepsi 250 ms'ydi.
            h.swHiz = 1 / (isServe ? .25f : h.shot == "lunge" ? .3f : vk == "block" ? .1f : h.shot == "over" ? (type == "drop" ? .2f : .3f) : h.shot == "drive" ? .18f : h.shot == "kill" ? .15f : type == "drop" ? .12f : .25f);
            var oth = from == "me" ? op : me; if (oth.sw <= 0) { oth.splitT = .3f; if (oth.yuru && oth.vAn > SPLIT_KOSU) oth.splitCik = oth.splitT; }   // rakip vururken split step
            // Koşarken split yok (2026-11-05, AnimOlc: run↔split maç başına ~5): split yerinde, ayaklar birlikte bir hop; tam
            // koşudayken (SPLIT_KOSU üstü) araya giren hop koşuyu 0,13 sn kesip figürü sıçratıyordu. Gerçekte koşan oyuncu
            // rakip vururken adımını sürdürür, split'i ancak tabana yavaşlarken atar. Yalnız görünüm.
            if (type == "smash" && !reduce) freeze = Math.Max(freeze, isSuper ? .16f : .08f);
            // Mikro donma (stüdyo incelemesi 2026-11-05, teknik sanat 2): oyuncunun sert vuruşları da 20–35 ms "tok" temas alır.
            // Yalnız kendi vuruşun (rakibinkinde yok), 40 ms altı; ralli vuruş başına en çok 35 ms uzar, hız değişmez.
            // (file önü kill uçuşta "smash" sayılır ve yukarıdaki 80 ms donmayı alır.)
            else if (from == "me" && !reduce && !isServe && freeze <= 0) { float md = type == "drive" ? .025f : type == "clear" ? .02f : 0; if (md > 0) freeze = md; }
            // text = vuruşun adı (2026-10-29): GameRoot file önü kill'e kendi hissini verir (uçuş türü yine "smash")
            Emit(Ev.Hit, from, type, hx, hy, hz, rally, s.vurus, q ?? "good", isSuper); events[events.Count - 1].slice = slice; events[events.Count - 1].serve = isServe; events[events.Count - 1].arka = from == "me" && sonArka; sonArka = false;
            if (rally > 2 && rally % 10 == 0) Say(null, null, Court.MID, Court.NET, 2.5f, "Ralli " + rally, 2);
            PlanIntercept();
            if (from == "op" && !isServe) ImzaDuvar(type);
        }

        // Baskı (2026-10-29, yasin: "file önü smaç, drive ve fake trickshot'larda oyun dinamiği değişmeli"). Önceden rakip
        // her topa aynı 0,18 sn tepki testiyle bakıyor, yetiştiği smaçı da yavaş clear'ı da aynı kalitede (%12 kötü) dönüyordu:
        // sert vuruş ya sayıydı ya hiçbir şey. Şimdi topa son anda yetişen rakip (pay = vuruş anı − gereken an) savunmaya
        // geçer: tarzının seçimi yerine kısa blok ya da kısa lift, %50 kötü, sapma ×1,6. Kötü dönüş file önüne ya da orta
        // sahaya düşer, oyuncunun bir sonraki vuruşu öldürme fırsatıdır (HUD çift halka). Eşikler (sn): smaç/sıçrama/file
        // önü .22, drive .16 (hızlı ama düz; gövdeye gelir), başarılı aldatma .30 (rakip geç ve ters çıkmıştır).
        // Ölçüm BotMac Baskilar(): baskı oranı, baskıdan sonraki sayı oranı.
        public const float BASKI_SMAC = .22f, BASKI_DRIVE = .16f, BASKI_HILE = .30f;
        public int baskiSayisi;   // maç boyunca rakibin baskıyla döndüğü top (Profil/ölçüm)
        void Baski(Intercept I, float enRahat, bool hile)
        {
            if (I.leave || s == null || Dril != null || ogr != null) return;
            if (s.from == "op")
            {   // oyuncu: tarz seçimi yok, yalnız işaret (SwipeShot sapması); eşikler aynı, aldatma Core/Aldatma'nın kendi yolunda
                string vo = s.vurus ?? s.type; float po = enRahat;
                if ((vo == "smash" || vo == "jump") && po < BASKI_SMAC || vo == "drive" && po < BASKI_DRIVE) I.zor = true;
                return;
            }
            string v = s.vurus ?? s.type; float pay = enRahat;
            float esik = hile ? BASKI_HILE : v == "smash" || v == "jump" || v == "kill" ? BASKI_SMAC : v == "drive" ? BASKI_DRIVE : -1;
            if (pay >= esik) return;
            I.zor = true; baskiSayisi++;
            // Rakibin Plan'ında "block" yok (oyuncunun ShotPlan'ında var): blok = file önüne düşen drop; "block" yazınca
            // default dala düşüp derin lift oluyordu (bot ölçümü: baskılı dönüş fileden 5,2 m, baskısız 3,4 m).
            I.opType = I.overhead ? "clear" : v == "drive" || I.z < .9f ? "drop" : (R01() < .5f ? "drop" : "lift");
        }
        // Drive düellosu: drive'a drive dönen rakip tempoyu tutar; ardışık her drive %5 hızlanır (en çok +%20). Önceden drive
        // sıradan bir top gibiydi; şimdi iki oyuncu file boyunda hızlanan bir alışverişe girer ve önce yavaşlayan kaybeder.
        // driveSeri = bu vuruştan önce arka arkaya kaç drive gitti (StartFlight sayar, ralli başında 0).
        public int driveSeri;
        public int blokSeri; public const float BLOK_SERI_SAPMA = .5f, BLOK_SERI_TAVAN = 2f;   // art arda blok (SwipeShot)
        public const float DRIVE_ARTIS = .05f, DRIVE_TAVAN = .2f;
        float DriveHiz() { return 1 + Math.Min(DRIVE_TAVAN, DRIVE_ARTIS * (s != null && s.vurus == "drive" ? driveSeri + 1 : 0)); }

        // Karşılayan için yolu önceden hesapla: baş üstünde alabiliyorsa yüksekte, değilse yere düşmeden en alçak noktada.
        void PlanIntercept()
        {
            var r = Shuttle.Simulate(s.x, s.y, s.z, s.vx, s.vy, s.vz, true, s.kd);
            string recv = s.from == "me" ? "op" : "me"; var P0 = recv == "me" ? me : op;
            float t0 = s.t; foreach (var p in r.path) p.t += t0; r.t += t0;
            // File kararı uçuşun başında bir kez verilir (2026-12-14). Eskiden split step (DoSplit) uçuşun ortasında yeniden tahmin
            // ediyor, netPred'i o anki konumdan yeniden yazıyordu. Online'da karşılayanın canlı uçuşu gecikme kadar ileri sarıldığı
            // için adım ızgarası göndereninkinden kayık; ortadan yapılan tahmin bandı sıyıran topta ters karar verebiliyordu
            // (BotMac IkizMaclar: gönderende top fileye takıldı, pay -1,0 cm; karşılayanda geçti, +0,5 cm; rakip "fileye takılan"
            // topu 0,78 m ötede geri vurdu). Fırlatıştaki değerler iki telefonda bit bit aynı: karar ikisinde de aynı çıkar.
            s.landPred = r; if (r.net != null && s.netPred == null) s.netPred = r.net;
            if (uzak != null && recv == "op") { icpt = null; deceive = false; return; }   // online: rakibi yapay zekâ değil karşı telefon oynar
            float react = recv == "me" ? 0 : stil.tepki, spd = recv == "me" ? MeSpd() : OpSpd(); bool blokla = false;
            if (recv == "op") react = ImzaTepki(react, out blokla);   // duvar blok: tepkisiz çıkış; okunan duvar: geç ve ters
            float react0 = react;
            if (recv == "op") react = HileTepki(react, r);   // aldatıcı vuruş (Core/Aldatma): geç ve ters/donuk çıkış
            bool hileGeldi = react > react0 + 1e-4f;
            // Aldatma: kesilen/son anda bırakılan vuruşta rakip geç ve ters yöne çıkar (hold & flick).
            if (recv == "op" && deceive)
            {
                react += .3f * GS.slice * GS.aldat; op.fakeUntil = clock + .32f * GS.slice * GS.aldat; op.fakeX = Clamp(2 * Court.MID - r.x, Court.SL, Court.SR); deceive = false; deceives++; hileGeldi = true; tarzHile = GS.slice > 1; aldatHile = true;
                Say("op", null, op.x, op.y, 0, "Aldattın!", 2); Emit(Ev.Aldat, "op", null, op.x, op.y);
            }
            float ivme = recv == "me" ? MeIvme() : RAKIP_IVME;
            Func<PathPt, float, float> need = (p, reach) => KosuSure(Hyp(p.x - P0.x, p.y - P0.y) - reach, spd * YonK(p.x - P0.x, p.y - P0.y, recv == "me"), ivme, recv == "me") + react + t0;
            var cands = new List<PathPt>();
            foreach (var p in r.path) if ((recv == "me" ? p.y > Court.NET : p.y < Court.NET) && p.z > .25f && p.z < 3.0f) cands.Add(p);
            PathPt pick = null; bool overhead = false, kill = false, lunge = false;
            if (recv == "me") foreach (var p in cands) if (Math.Abs(p.y - Court.NET) < 2.3f && p.z > Court.NETH + .2f && p.z < 2.6f && need(p, 1.15f) <= p.t) { pick = p; kill = true; break; }
            if (pick == null) foreach (var p in cands) if (p.z > 2.1f && p.z < 2.8f && need(p, 1.15f) <= p.t) { pick = p; overhead = true; break; }
            // Drive göğüs boyunda karşılanır (2026-10-29, drive düellosu): önceden aşağıdaki kural drive'ı da diz altına (z ~0,2)
            // düşürüp kaldırtıyordu, drive'a drive hiç dönmüyordu (ölçüm: 367 drive'ın hiçbiri). Yetişilebilen ilk 0,9–1,8 m nokta.
            if (pick == null && s.vurus == "drive") foreach (var p in cands) if (p.z >= .9f && p.z <= 1.8f && need(p, 1.15f) <= p.t) { pick = p; break; }
            if (pick == null) for (int i = cands.Count - 1; i >= 0; i--) { var p = cands[i]; if (p.z > .75f) continue; if (need(p, 1.15f) <= p.t) { pick = p; break; } }
            if (pick == null) foreach (var p in cands) if (need(p, 1.15f) <= p.t) { pick = p; break; }
            if (pick == null && recv == "me") for (int i = cands.Count - 1; i >= 0; i--) { var p = cands[i]; if (p.z > 1.3f) continue; if (need(p, 2.1f * GS.uzanma * GS.erisim) <= p.t) { pick = p; lunge = true; break; } }
            // Aynı topa yeniden plan (split step): el kararı korunur. Bölge kuralı oyuncunun yerine bakar; split'ten sonra yeniden
            // karar verince hazırlık backhand'de başlayıp temasta forehand'e (ya da tersi) sıçrıyordu (2026-12-14, BotMac temasEl).
            string oncekiEl = icpt != null && icpt.who == recv && !float.IsNaN(icpt.side) ? (icpt.side * YanK(recv == "me" ? me : op, recv) < 0 ? "back" : "fore") : null;
            icpt = pick == null ? null : new Intercept { t = pick.t, x = pick.x, y = pick.y, z = pick.z, who = recv, overhead = overhead, kill = kill, lunge = lunge, el = oncekiEl ?? (recv == "me" ? dersEl : null) };   // dersEl: backhand dersinde antrenör topu öbür yana atar (Core/Ders)
            // Baskı payı = topun yolundaki EN rahat noktanın payı (vuruş anı − gereken an). Seçilen nokta çoğu kez "yetişilen ilk
            // nokta"dır, payı tanımı gereği ~0; rahatlığı o değil yolun en iyi noktası söyler.
            float enRahat = -9; foreach (var p in cands) enRahat = Math.Max(enRahat, p.t - need(p, lunge ? 2.1f * GS.uzanma * GS.erisim : 1.15f));
            if (recv == "me" && icpt != null) Baski(icpt, enRahat, false);
            if (recv == "op" && icpt != null)
            {
                bool outp = IsOut(r.x, r.y, s.serve); float margin = Math.Abs(SinirPayi(r.x, r.y, s.serve));
                if ((outp && !(margin < .25f && R01() < .5f)) || (r.net != null && !r.net.ok)) icpt.leave = true;
                var K = overhead ? stil.ustK : stil.altK; var Pp = overhead ? stil.ustP : stil.altP; string pk = K[K.Length - 1];
                // hucum (Tur 3–4, Usta): smaç ve drive ağırlığı ×hucum, sonra yeniden ölçeklenir; 1'de eski seçim birebir (aynı R01 çekimi).
                float top = 0; for (int i = 0; i < K.Length; i++) top += Pp[i] * (K[i] == "smash" || K[i] == "drive" ? stil.hucum : 1);
                float q = R01(), acc = 0; if (stil.hucum != 1) q *= top;
                for (int i = 0; i < K.Length; i++) { acc += Pp[i] * (K[i] == "smash" || K[i] == "drive" ? stil.hucum : 1); if (q < acc) { pk = K[i]; break; } }
                icpt.opType = pk;
                Baski(icpt, enRahat, hileGeldi);
                if (blokla && !icpt.leave) { icpt.imza = "duvarblok"; icpt.imzaBasladi = true; icpt.opType = "drop"; }
                else ImzaPlanla(t0, cands, need);
                if (!blokla) RakipHilePlanla(t0);   // Tur 3+ rakibin aldatıcı vuruşu (Core/Aldatma; imzalı topta denemez)
                if ((Dril != null || DersV != null) && !SonsuzKarsi) icpt.leave = true;   // görev: antrenör geri oynamaz, her top tek vuruş (Sonsuz ralli hariç: karşılıklı, Core/Dril)
            }
        }

        // Split step: rakip vururken küçük bir hop (fb1b245): 200 ms, sıçramanın ~%20'si; eskiden tek karede tam sıçrama.
        // 2026-10-26: oyuncunun kendi split'i de split klibini oynatır (splitT, yalnız görünüm). Eskiden yalnız gövde 10 cm
        // sıçrıyor (hop), bacaklar hazır duruşta kalıyordu.
        void DoSplit() { split = true; splits++; if (splits <= 2) Say("me", "split", me.x, me.y, .4f, "Split step"); me.hop = 1; if (me.sw <= 0) me.splitT = .3f; Emit(Ev.Split, "me", null, me.x, me.y); if (s != null && s.from == "op") PlanIntercept(); }

        // Dokunma anı: rakip vurduktan hemen sonra (0,3 s) dokunmak split step = daha hızlı çıkış.
        public void OnTouchDown()
        {
            if (s == null || s.dead || split) return;
            if (s.from == "op" && clock - opHitAt < .3f) DoSplit();
            else if (s.from == "me" && icpt != null && icpt.who == "op" && icpt.t - s.t < .3f) splitPending = true;
        }

        // Erişim: raket kolu ~1,15 m (Kolay 1,45); uzanmayla daha geniş ama yalnız alçak topta.
        public bool ReachInfo(out Reach R)
        {
            R = new Reach();
            // 2026-12-14 (yasin: "vuruşlarda akıcılık ... online da da sağlamamız lazım"): fileye takılan top (ağa gömülü ya da
            // banttan dönen) vurulamaz. Ağ topu karşılayana doğru şişirince (agMax 5-30 cm) top file düzleminin bu tarafına geçiyor,
            // Erisim'e "benim tarafımda" görünüyordu: oyuncu ağın içindeki topa vurabiliyordu. Online'da iki ağın dalgası farklı
            // olduğu için yalnız bir telefonda olur; BotMac IkizMaclar'daki 0,11 m "temas sapması" buydu (rakibin ekranında top
            // fileye takılıyor, sonra karşı taraf onu geri vuruyordu). PencereYakin bu iki durumu zaten dışarıda tutuyordu.
            if (s == null || s.dead || s.from != "op" || s.agda || s.netHit) return false;
            return Erisim(s.x, s.y, s.z, me.x, me.y, out R);
        }
        // Erişim kuralı topun ve oyuncunun herhangi bir konumu için (2026-10-27): ReachInfo canlı topa, PencereYakin birkaç
        // adım sonraki konumlarına sorar; iki yer aynı kuralı okusun.
        bool Erisim(float x, float y, float z, float mx, float my, out Reach R)
        {
            R = new Reach();
            if (y <= Court.NET || z < .12f || z > 3.1f) return false;
            float d = Hyp(x - mx, y - my); bool ks = sert && uzak == null, kill = y - Court.NET < (ks ? KILL_D_SERT : KILL_D) && z > Court.NETH + (ks ? KILL_Z_SERT : KILL_Z);
            float R1 = KE ? 1.45f : 1.15f, R2 = (KE ? 2.2f : 1.75f) * GS.uzanma * GS.erisim;   // uzanma: Duvar tarzı +%6 (2026-10-26)
            if (d <= R1) { R = new Reach { lunge = false, over = z > 2.0f, kill = kill, d = d }; return true; }
            if (d <= R2 && z < 1.5f) { R = new Reach { lunge = true, d = d }; return true; }
            // Usta uzanma halkası (2026-10-31, Ar-Ge "Usta modu ve Dolap" U1, yasin "ilerle ve devam et"; araştırma: TopSpin 2K25
            // konumu kademeli okur, Tennis Clash'te en sık şikâyet "karakter kıpırdamadı, yetişemedim"). Alçak topa uzanma (R2) zaten
            // vardı; baş/omuz hizasındaki topta 1,15 m'nin dışı doğrudan sayı kaybıydı. Artık R1 + USTA_UZAN içinde kurtarış:
            // vuruş olur ama en iyi "good", sapma +UZAN_SAPMA, nefes yanar. Kolay birebir aynı (1,45 m zaten geniş).
            if (!easy && d <= R1 + USTA_UZAN && z >= 1.5f && z <= 2.6f) { R = new Reach { uzan = true, over = z > 2.0f, d = d }; return true; }
            return false;
        }
        // Kill bölgesi (2026-12-13, ML-Agents raporu r7; yasin "rapordaki önerilen düzeltmeleri ekleyelim"): eğitilen ajan 3.840 maçın
        // hepsini file önünde durup kill/block ile kazandı (sayı 42.240'a 528). Kolay ve Orta'da bölge eski hâliyle kalır (oyuncunun
        // tanıdığı his); Zor ve Usta'da (sert) fileye daha yakın ve daha yüksek top ister. Hazırlık klibi (ShotClass) eski sınırla
        // seçilir: yalnız görünüm, kenardaki topta kill duruşu gösterip sert vuruşa dönebilir. Online (uzak) maçta iki insan oynar: eski
        // bölge (sert orada yalnız !easy'dir, rakip zorluğu değil). Sayılar tahmin; ölçü ML raporu + BotMac.
        public const float KILL_D = 2.3f, KILL_Z = .2f, KILL_D_SERT = 1.9f, KILL_Z_SERT = .32f;
        public const float USTA_UZAN = .4f, UZAN_SAPMA = .3f;   // bot ölçümü (Tur 1/2 Usta, 200 maç): uzanmasız %49, .3 %58, .4 %57, .5 %67
        public float ErisimIc { get { return KE ? 1.45f : 1.15f; } }   // görünüm: Usta erişim halkaları (ShuttleView)
        public int uzanSay;
        // Rakibin kurtarış ağır çekimi maçta yalnız bir kez (2026-11-13 inceleme, fikir #3): her balıklama 0,3 sn yavaşlatıyordu;
        // oyuncunun kazanan sandığı vuruş rakibin anı olarak tekrar tekrar izletiliyor, ralli ritmi bölünüyordu (maç sonunda
        // aynı ilke: kaybı ağır çekimde izletmek cezalandırır). İlki "rakip böyle de yapar" diye öğretir; sonrakilerde ses +
        // "Kurtardı!" kalır. Online'da ağır çekim zaten kapalı (Adim başı), IkizMaclar etkilenmez.
        public int opKurtaris;
        public int yetisSayi;   // rakibin yetişemediği, içeri düşen top (Ozet kartı; gecKalma dışarı gideni de sayar)
        public int arkaSmacBen; bool sonArka;   // arkaSmacBen: oyuncunun gövdenin gerisinden attığı smaç (BotMac, öğretici yazı sayacı)
        // Tarz farkı (2026-11-07, yasin "tarz farkı oyunda hissedilsin"): tarzın sonucu değiştirdiği an sayılır (tarzsız olsa başka
        // olurdu: Duvar'ın uzanışı tabanın dışında, File/Smaşçı'nın tam ortası taban penceresinin dışında, Aldatıcı'nın aldatıp
        // aldığı sayı). İlk 3'ü kortta tarz adıyla yazılır (etiket var olan yazının yerine geçer, yeni yazı katmanı yok), hepsi
        // maç sonu Ayrıntılar'da "Tarzın N kez fark yarattı". Dengeli'de hep 0.
        public int tarzFark, tarzEtiket; bool tarzHile, smasciAn; float enerjiTaban;   // enerjiTaban: enerji tarzsız dolsaydı (Smaşçı sıçrayışı)
        int karsilaEtiket;   // "Karşıladın" etiketi sayacı (maçta ilk 3 her zaman)
        bool TarzAn() { tarzFark++; return ++tarzEtiket <= 3; }
        public bool HitWindow() { Reach r; return ReachInfo(out r); }

        // Vuruş planı: kaydırmadan tür + hedef. Gerçek vuruş ve canlı önizleme (dry) aynı fonksiyonu kullanır.
        public ShotPlanR ShotPlan(SwipeInput sw, Reach I, bool dry)
        {
            float sp = sw.speed / hizK, up = -sw.dy, r = Clamp(sw.dx / Math.Max(50, Math.Abs(sw.dy)), -1.3f, 1.3f);   // hizK: kişiye göre hız (HizOlcek); eşikler aynı
            var P = new ShotPlanR { hx = s.x, hy = s.y, hz = Math.Max(.2f, s.z), over = s.z > 2.0f, sp = sp };
            P.bh = TemasEl(me, "me", s.x, s.z) == "back"; P.rth = P.bh && P.over && RthMu(me, "me", s.x, s.y, s.z); if (P.rth) P.bh = false;   // RTH forehand gibi vurur
            P.arka = P.over && s.y - me.y > (P.bh ? ARKA_GEC : ARKA_SMAC);   // top gövdenin gerisinde: düz ve yavaş smaç (ARKA_SMAC; backhand'de top zaten biraz geride vurulur: ARKA_GEC)
            string type;
            if (sw.tap) type = I.lunge ? "lift" : I.kill ? "kill" : "clear";
            // 2026-10-30 (vuruş laboratuvarı): aşağı çekiş uzanırken de bloktur; eskiden uzanmada her kaydırma lift oluyordu, smacı
            // file önüne bırakmanın yolu yoktu ("Blok" görevi ölçümü: 178 topun 138'i lift).
            else if (up < 0) type = "block"; else if (I.lunge) type = "lift";
            else if (sp > 1.5f && I.kill) type = "kill";
            else if (sp > 1.7f) type = P.over ? (energy >= 1 && !P.rth && !P.bh ? "jump" : "smash") : P.hz < .8f ? "lift" : "drive";   // 2026-12-14: backhand tarafta da smaç (eskiden clear'a dönüyordu); sıçrayış yok
            // Diz altından drive yok (2026-10-26): bant 1,52 m; 0,8 m altından 22 m/s düz vuruş ya fileye gider ya da fileyi geçmek
            // için dikleşip uzun kaçar (ölçüm: alçak drive'ların %17'si fileye). Gerçekte o yükseklikte sert vuruş hücum lift'idir.
            // Sınır ShotClass'ın drive eşiğiyle aynı (z > 0,8): klip ile uçuş aynı şeyi anlatır.
            else if (sp < .75f) type = "drop";
            // Push (2026-10-30, vuruş laboratuvarı): file önünde (≤ 2,6 m) göğüs-baş hizasındaki topa orta hızlı kaydırma düz ve
            // yumuşak iter, rakibin orta sahasına. Eskiden bu kaydırma alttan clear'di; aynı yerden 22 m/s drive ise fileyi geçmek
            // için dikleşip dışarı uçuyordu (ölçüm: push görevinde topların %34'ü dışarı).
            // Bandın dibinde (< 0,35 m) aynı kaydırma eskisi gibi alttan clear (lift): orada itilen top fileye takılır.
            else if (!P.over && P.hz >= .8f && Math.Abs(P.hy - Court.NET) >= .35f && Math.Abs(P.hy - Court.NET) < 2.6f) type = "push";
            else type = "clear";
            float tx = Court.MID + r * 2.4f, d, val; bool byAngle = true;
            switch (type)
            {
                case "kill": d = 2.6f; byAngle = false; val = 30 * GS.hiz; if (!dry) Yor(.06f); break;
                // 2026-10-26 oyun tarzı (Core/Tarz): smacHiz (Duvar −%4) ve smacYor (Smaşçı +%15 nefes) yalnız smaçta; nötr 1.
                case "jump": d = 3.2f + (P.arka ? ARKA_UZUN : 0); byAngle = false; val = 78 * GS.guc * GS.smacHiz * NefesF() * (P.arka ? ARKA_HIZ : 1); if (!dry) { if (enerjiTaban < 1 && GS.enerji > 1) smasciAn = true; energy = 0; enerjiTaban = 0; Yor(.3f * GS.smacYor); } break;
                case "smash": d = (P.bh ? BH_SMAC_D : 4.2f) + (P.arka ? ARKA_UZUN : 0); byAngle = false; val = 52 * GS.guc * GS.smacHiz * NefesF() * (P.rth ? RTH_HIZ : 1) * (P.bh ? BH_SMAC_HIZ : 1) * (P.arka ? ARKA_HIZ : 1); if (!dry) { Yor(.18f * GS.smacYor * (P.rth ? RTH_YOR : 1)); if (P.rth) me.stun = Math.Max(me.stun, RTH_TOPARLA); } break;
                case "drive": d = 4.6f; byAngle = false; val = (P.bh ? 18 : 22) * GS.hiz * DriveHiz(); break;   // drive düellosu (DriveHiz)
                case "drop": d = P.over ? 1.2f : 1.0f; val = P.over ? DROP_A : (Math.Abs(P.hy - Court.NET) < 2.5f ? .75f : .95f); break;
                case "block": d = .9f; val = .6f; tx = P.hx + r * 1.2f; break;
                case "lift": tx = Court.MID + r * 1.2f; d = 5.4f; val = LIFT_A + .08f; break;
                case "push": d = 3.3f; byAngle = false; val = 11 * GS.hiz; break;
                default: d = Math.Min(P.bh ? 5.6f : 6.9f, (P.bh ? 4.6f : 5.5f) + (sp - .75f) * 1.4f + (GS.guc - 1) * 3); val = P.over ? (sp >= ATAK_CLEAR_SP && !P.bh ? ATAK_CLEAR_A : CLEAR_A) : LIFT_A; break;   // kafa ağır raket clear'i uzatır
            }
            // Yön tutarlılığı (2026-11-22): eskiden hedef kort ortasına göre yazılıyordu (tx = MID + r·2,4); kenardan dümdüz kaydırma
            // topu çapraz ortaya yolluyordu. Kort yönü varsa top vuruş noktasından parmağın yönünde gider; uç sapma eskiyle aynı
            // (MID ± 1,3·2,4) kalır ki en sert açı ve dışarı riski değişmesin. Blok aşağı çekiştir, yönü eskisi gibi (hx + r·1,2).
            if (sw.kortVar && type != "block") tx = Clamp(P.hx + sw.kortR * (P.hy - (Court.NET - d)), Court.MID - 3.12f, Court.MID + 3.12f);
            P.type = type; P.tx = tx; P.d = d; P.val = val; P.byAngle = byAngle; return P;
        }

        // Kesişten vuruş: yön = parmağın yönü, hız = güç ve tür, topun merkezine uzaklık = isabet.
        string vurusAdi;   // StartFlight'a giden vuruş adı (Shuttle.vurus); bir kez kullanılır
        public float hizK = 1;   // kişiye göre kaydırma hızı çarpanı (Core/HizOlcek): ShotPlan ham hızı buna böler; 1 = ölçülmemiş
        public System.Collections.Generic.List<float> hamHiz;   // null = toplama yok; GameRoot ölçülmemiş oyuncuda açar (HizOlcek.Pasif)
        public float sonHiz; public int vurusNo;   // güç yayı (Hud.GucYayi): son vuruşun kaydırma hızı ve sayaç (yeni vuruşu tanır)
        public string sonTip, sonQ; public bool sonSlice;   // son SwipeShot: tür (jump/kill/lift/block dahil), isabet, slice
        public bool SwipeShot(SwipeInput sw)
        {
            Reach I; if (between || s == null || !ReachInfo(out I)) return false;
            var PL = ShotPlan(sw, I, false); var swN = sw; swN.speed = sw.speed / hizK; var HD = HileSec(swN, I, ref PL); string type = PL.type; float d = PL.d, val = PL.val, hx = PL.hx, hy = PL.hy, hz = PL.hz; bool bh = PL.bh;   // HD: aldatıcı vuruş (Core/Aldatma; null = normal vuruş)
            float cq = sw.dist / sw.R;
            // Tam orta penceresi: ekipmanın tatli'si × tarzın durum çarpanı (2026-10-26: Smaşçı sıçrayarak smaçta +%5, File ustası
            // file vuruşunda ve file önündeki drop/blokta +%10; nötr 1).
            float tk = type == "jump" ? GS.jumpTatli : type == "kill" || ((type == "drop" || type == "block") && Math.Abs(hy - Court.NET) < 2.3f) ? GS.fileTatli : 1;
            string q = cq < .4f * GS.tatli * tk ? "perfect" : cq <= 1 ? "good" : KE ? "good" : "poor"; if ((I.lunge || I.uzan) && q == "perfect") q = "good"; if (sw.tap) q = "good";
            // Smaşçı: sıçrayış tarzsız enerjiyle henüz gelmezdi (smasciAn, ShotPlan "jump"); File/Smaşçı: tam orta tarzsız "good" olurdu.
            bool tarzAni = smasciAn || (q == "perfect" && tk > 1 && cq >= .4f * GS.tatli); smasciAn = false;
            string tarzEk = tarzAni && TarzAn() && q == "perfect" ? (type == "jump" ? " · Smaşçı" : " · File ustası") : "";
            // Slice: kavisli kaydırma = raket topu keserek alır; top takla atar, kısa düşer, rakip aldanır.
            bool slice = sw.curved && q != "poor" && (type == "drop" || type == "clear" || type == "drive" || type == "block"); if (slice) { deceive = true; slices++; }
            // Baskı oyuncuya da (2026-10-29): rakibin smaç/drive'ına son anda yetişince sapma +.35 (bot ölçümü: yalnız rakibe
            // baskı Tur 1 Kolay kazanmayı %87 → %100 yaptı; iki yönlü baskıyla denge kapısına döner).
            // Rakibin spin file'ı taklada alınırsa (Core/FileVurus): tüyün ekseni dönerken raket temiz değmez, tam orta olmaz.
            bool gelenTakla = s.from == "op" && Taklada(s); if (gelenTakla) { spinTaklada++; if (q == "perfect") q = "good"; if (++taklaIpucu <= 2) Say("me", "takla", hx, hy, hz, "Tüy hâlâ dönüyordu: durulunca vur"); }
            float sig = ((q == "perfect" ? .1f : q == "good" ? .35f : .9f) + (I.lunge ? .4f : 0) + (I.uzan ? UZAN_SAPMA : 0) + (icpt != null && icpt.who == "me" && icpt.zor ? .35f : 0)) / GS.kontrol;
            // Art arda blok (2026-12-13, ML-Agents raporu r7): otomatik koşuda ajanın sayılarının çoğu bloktu. Aynı rallide ikinci
            // bloktan itibaren her blok sapmayı +BLOK_SERI_SAPMA büyütür (en çok 3 kat); başka vuruş seriyi sıfırlar. Online maçta yok
            // (iki insan; ikiz maç ölçümünde uzak temas sapması .08 → .11 m oluyordu).
            if (type == "block" && uzak == null) { blokSeri++; sig *= 1 + Math.Min(BLOK_SERI_TAVAN, BLOK_SERI_SAPMA * (blokSeri - 1)); } else blokSeri = 0;
            if (me.nefes < .4f) sig *= GS.yorgunSapma;   // Havlu grip (2026-10-26): nefes azken sapma yarıya iner; nötr 1
            if (HD != null) HileUygula(HD, ref q, ref slice, ref sig);   // marjinal konum: kötü vuruş olasılığı ve sapma
            if (gelenTakla) sig *= 1 + SPIN_SAPMA * s.spin;
            // Üç file vuruşu (Core/FileVurus): kavisli kaydırma spin file, yana hedef çapraz file, gerisi düz (spinsiz) file.
            bool fileV = FileOnu(type, PL.over, hy), spinli = fileV && slice; float spinM = spinli ? SpinMiktar(swN.speed) : 0;
            Func<float> g = () => (R01() + R01() + R01() - 1.5f) * sig * 1.4f;
            float edge = q == "poor" ? sw.side * .8f * GS.kenar : 0;
            // Tepeden alma: smaç 2,4 m üstünde alınırsa dikleşir ve hızlanır.
            bool tepedenV = (type == "smash" || type == "jump") && s.z > 2.4f; if (tepedenV) { val *= 1.08f; d -= .5f; tepeden++; }
            float vx, vy, vz; Shuttle.Aim(hx, hy, hz, PL.tx + g() + edge, Court.NET - d + g() * .8f, PL.byAngle, val, out vx, out vy, out vz, SliceKd("me", slice));
            if (q == "poor") { float k = 1 + (R01() - .5f) * .16f; vx *= k; vy *= k; vz *= k; }
            vz += SpinKaldir(spinM, q);
            if (fileV) FileHazirla(FileTur(spinli, hx, PL.tx), spinM, SpinYon(sw.kavis));
            if (q == "perfect")
            {
                perfects++; pstreak++; Emit(Ev.Perfect, "me", type, hx, hy, hz, pstreak); energy = Math.Min(1, energy + .34f * GS.enerji * GS.sicrama); enerjiTaban = Math.Min(1, enerjiTaban + .34f); if (!reduce) freeze = Math.Max(freeze, .06f);
                if (pstreak == GS.akis && !flow && DersV == null) { flow = true; Say(null, "flow", Court.MID, Court.NET, 2, "AKIŞ", 3); Emit(Ev.Flow, "me"); }
                // Smaç hızı (2026-11-07 inceleme, fikir 02:06 #3): mükemmel smaç etiketi çıkış hızını da söyler ("SMAÇ! · 187 km/s").
                // Yeni yazı yok, var olan etikete ek; birim Dril ile aynı (v0 m/s × 3,6). Raket gücü, sıçrama ve tepeden vuruş sayıya yansır.
                // 2026-12-19: hız eki kalktı; her smacın hızını artık HUD'un smaç hızı kartı gösterir (Hud.SmacHizi, gelişim belgesi #9),
                // aynı sayı iki yerde yazmasın. Etiket ("SMAÇ!") ve önemi aynı.
                const string smHiz = "";
                // 2026-12-14 (yasin: "vuruş etrafındaki efektler ... karmaşıklık yaratıyorlar mı"): düz "Tam orta" yazısı her tam orta
                // vuruşta çıkıyordu (maçta onlarca kez, topun önünde). Maçın ilk 3 tam ortasında öğretir, sonra kıvılcım ve ses söyler;
                // seri (×2…), backhand, smaç, file vuruşu ve tarz eki her zaman yazılır. Öğreticide hep yazılır.
                bool duzYazi = !(type == "jump" || type == "smash" || type == "kill") && pstreak == 1 && !bh && tarzEk == "";
                if (!duzYazi || perfects <= 3 || ogr != null)
                Say("me", type, hx, hy, hz, (type == "jump" ? "SIÇRAYARAK SMAÇ" + smHiz : type == "smash" ? (bh ? "BACKHAND SMAÇ" : "SMAÇ!") + smHiz : type == "kill" ? "FİLE VURUŞU" : pstreak > 1 ? "Tam orta ×" + pstreak : (bh && (type == "clear" || type == "drive" || type == "drop") ? "Backhand, tam orta" : "Tam orta")) + tarzEk, (type == "jump" || type == "smash" || type == "kill" || pstreak >= 3 || tarzEk != "") ? 2 : 1);
            }
            else { pstreak = 0; if (flow) { flow = false; Say(null, "flow", Court.MID, Court.NET, 2, "Akış bitti"); } if (q == "poor") Say("me", type, hx, hy, hz, "Sıyırdın"); }
            // 2026-11-13 inceleme (fikir #5): zayıf erişim (I.uzan) ile balıklama (I.lunge) aynı "Uzandın!" yazısını iki ayrı
            // sayaçla veriyordu (maçta 6 kez, tek kelime iki anlam). Öğretici yazı yalnız balıklamada kalır; zayıf erişim
            // "Sıyırdın" ile zaten söyleniyor. uzanSay sayılmaya devam eder (istatistik/ileride kullanım).
            if (I.uzan) { Yor(.08f); uzanSay++; }
            if (I.lunge)
            {
                me.dive = 1; me.yat = false; me.stun = .35f * GS.toparla; saves++; Yor(.15f);
                bool duvar = GS.uzanma > 1 && I.d > (KE ? 2.2f : 1.75f);   // taban erişimin dışı: tarzsız yetişemezdin
                if (duvar && TarzAn()) Say("me", "lunge", hx, hy, hz, "Duvar uzanışı!", 2); else if (saves <= 3) Say("me", "lunge", hx, hy, hz, "Uzandın!");   // öğretici: maçta ilk 3 kez
            }   // öğretici: maçta ilk 3 kez
            // Kaydırma anı temas anıdır, kalkış önceden bilinmez: figür temasta tepede (jump=.53 → sin(.53π) ≈ 1), sonra iner.
            // 2026-10-26 gece (AnimOlc): bu yolda gövde temas karesinde yerden 0,5 m tepeye ışınlanıyordu (12 maçta 68 kez).
            // Hazırlık sıçrama gösteriyorsa (enerji dolu, tepeden) kalkış Prep'te tahmini temas zamanından başlar; temas yine tepede
            // (kaydırma tahminden erken/geç geldiyse yay tepeye alınır), aradaki fark PlayerView'ın yükseliş tavanıyla (GORSEL_YUKSELIS)
            // birkaç karede kapanır, ışınlanma olmaz.
            if (type == "jump") me.jump = .53f;
            if (type == "kill") kills++;
            if (type == "smash" || type == "jump") smashes++;
            if (s.from == "op" && s.type == "smash")
            {
                smacKarsila++;
                // Savunma anı (2026-11-07 inceleme, fikir 20:09 #1): rakip zor topu kurtarınca "Kıl payı!" + oyuncuya enerji vardı,
                // oyuncu rakibin smaçını döndürünce kortta hiçbir şey yoktu ("3 smaçı karşıla" görevi görünmüyordu). Yalnız "good"
                // dönüşte (mükemmelin kendi etiketi var, "poor" Sıyırdın der); hız rakip smaçının çıkış hızı (s.v0, SMAÇ etiketiyle
                // aynı birim). Yazı yorgunluğu: maçta ilk 3, sonra yalnız ralli 6+. Yeni yazı katmanı yok, Say bütçesi aynı.
                if (q == "good" && (++karsilaEtiket <= 3 || rally >= 6))
                { Emit(Ev.Karsila, "me", type, hx, hy, hz); Say("me", "karsila", hx, hy, hz, "Karşıladın · " + (int)Math.Round(s.v0 * 3.6) + " km/s", 2); }
            }
            ImzaCevap(type); VurusKaydet(type);
            // Vuruş ustalığı (Core/Ustalik): her temas kullanım sayar, tam orta ustalık. Antrenmanda da sayılır, maç sonu yalnız maçı yazar.
            { string ft_ = fileV ? FileTur(spinli, hx, PL.tx) : null; Ustalik.Isaretle(ustKul, type, bh, slice, ft_); if (q == "perfect") Ustalik.Isaretle(ustTam, type, bh, slice, ft_); }
            me.sw = 1; GorevKontrol();
            string ft = type == "jump" || type == "kill" ? "smash" : type == "lift" ? "clear" : type == "block" ? "drop" : type == "push" ? "drive" : type;
            sonTip = type; sonQ = q; sonSlice = slice; sonHiz = sw.tap ? 1 : swN.speed; vurusNo++;   // titreşim deseni (HTML hapHit) uçuş türünü değil vuruşun kendisini ister
            // Gövdenin gerisinden smaç (2026-11-14 inceleme, fikir 22:05 #1): 983fa47'den beri bu smaç %15 yavaş ve düz, ama kortta
            // tam smaç gibi sarsıntı/flaş alıyordu; oyuncu "smaç bozuldu" sanıyordu. Kural görünür olur: GameRoot hissi yarıya indirir
            // (e.arka), maçta ilk 2 kez öğretici yazı. Sıçrayışta enerjinin sıfırlanması bir denge kararı, geliştirme thread'inde.
            bool arkaSm = PL.arka && (type == "smash" || type == "jump");
            if (arkaSm) { arkaSmacBen++; if (arkaSmacBen <= 2) Say("me", "arka", hx, hy, hz, "Geç kaldın: topun altına gir"); }
            sonArka = arkaSm;
            vurusAdi = type; StartFlight("me", vx, vy, vz, hx, hy, hz, false, ft, type == "jump", q, slice);
            if (HD != null) HileSonra(HD);
            if (!sw.tap && OgrA() != null && OgrA().servis == null) OgrHiz(OgrIstenen(OgrA()), sw.speed);   // ham hız: kişiye göre eşik ölçümü (HizOlcek)
            if (!sw.tap && ogr == null && hamHiz != null && hamHiz.Count < HizOlcek.PASIF_TAVAN) hamHiz.Add(sw.speed);   // 2026-12-14 (B4): ders atlandıysa ya da ölçüm sonuç vermediyse maç içi ham hız (HizOlcek.Pasif)
            if (DersV != null) DersOlay(type, null, slice, PL.over, swN.speed, bh, PL.rth, sw.tap, sw.bekle);
            OgrOlay(type, null, slice, PL.over, swN.speed);
            return true;
        }

        // Servis (yasin 2026-10-21; araştırma: arastirma/reports/Badminton alçak vuruş ve servis.md). Üç servis, üç klip:
        // kısa (serve_bh, backhand, bandı sıyırır), flick (aynı hazırlık, geç bilek kırılması, dibe), yüksek (serve, yan
        // duruş, uzun salınım). Kural (BWF Law 9): temas 1,15 m altında. Servis klibi temas anına kadar oynar, top temas
        // karesinde çıkar. Hareket: yavaş = kısa, kısa ve sert fiske = flick, uzun ve hızlı = yüksek.
        public class Servis { public string klip; public float sure, z, aci; }
        ServisPlan servisPlani;   // StartFlight'a giden servisin planı (bir kez kullanılır; online rakibin servisinde yok)
        string servisTurSon;   // StartFlight'a giden servis türü (Shuttle.servisTur)
        int flickSeri, flickBekledim, flickOkudum;   // ardışık flick servisim; "Bekliyordum!" ve rakip flick'ini okuma yazısı sayıları (maç başına)
        // "Flick servis!" maç başına ilk 2 (inceleme 2026-11-11 17:05): oyuncu duruşu okumayı öğrenince yazı tekrarı değer kaybeder,
        // servis anı zaten kalabalık; sonrası yalnız ses + hazırlık pozu. BotMac metne bakmaz, rng çekimi değişmez.
        int flickYazi;
        public static readonly Dictionary<string, Servis> SERVIS = new Dictionary<string, Servis> {
            {"kisa", new Servis{klip="serve_bh",sure=.32f,z=1.0f,aci=.36f}}, {"flick", new Servis{klip="serve_flick",sure=.32f,z=1.02f,aci=.52f}}, {"yuksek", new Servis{klip="serve",sure=.56f,z=.82f,aci=1.0f}}};
        void ServisAt(string who, string tur, float tx, float ty)
        {
            var o = who == "me" ? me : op; var S = SERVIS[tur];
            // Ben kısa servis duruşunda beklerim; uzun serviste duruştan forehand'e geçiş klibi oynar (+0,1 sn).
            bool kf = ServisPlan.KISA_FH && who == "me" && tur == "kisa", gec = kf || who == "me" && S.klip == "serve"; string klip = gec ? "serve_gec" : S.klip; float sure = (kf ? SERVIS["yuksek"] : S).sure + (gec ? .1f : 0);   // kapalı forehand kısa uzun servis gibi başlar (aldatma): aynı süre
            o.svClip = klip; var plan = ServisPlan.Kur(o, who == "me", kf ? ServisPlan.FH_KISA : tur, S.z, S.aci, tx, ty);   // çıkış tek yerden: salınım ve uçuş aynı planı okur
            o.svAnim = new SvAnim { clip = klip, t = 0, d = reduce ? sure * .6f : sure, plan = plan };
            svPending = () =>
            {
                servisTurSon = tur; servisPlani = plan;
                // Ardışık flick (İnceleme turu 2026-11-10 17:08 #1): flick'in işe yaraması kısa servisle karışmasından gelir; eskiden
                // her flick %75 aldatıyordu, öğrenen oyuncu her servisi flick atıp rakibi "kukla" yapıyordu. Rakip ardışık flick'e
                // alışır: 1. %75, 2. %50, 3. ve sonrası %25 (easy'de düşüş yarım: %75/%62,5/%50). Kısa/yüksek servis sayacı
                // sıfırlar. R01 çağrısı eskisi gibi yalnız benim flick'imde (IkizMaclar: online'da rakip insan, Match:455 siler).
                if (tur == "flick" && who == "me")
                {
                    float sans = .75f - (KE ? .125f : .25f) * Math.Min(2, flickSeri); flickSeri++;
                    deceive = R01() < sans;
                    if (uzak == null && !deceive && flickSeri >= 3 && flickBekledim < 2) { flickBekledim++; Say("op", null, op.x, op.y, 1.2f, "Bekliyordum!", 2); }
                }
                else if (tur == "flick") deceive = false;
                else if (who == "me") flickSeri = 0;
                StartFlight(who, plan.vx, plan.vy, plan.vz, plan.hx, plan.hy, plan.hz, true, tur == "kisa" ? "drop" : "clear", false, "good");
                if (tur == "flick" && who == "op" && flickYazi < 2) { flickYazi++; Say("me", null, me.x, me.y, 0, "Flick servis!", 2); }
            };
        }
        public static string ServisTuru(float dx, float dy, float speed) { return speed > 1.0f ? (Hyp(dx, dy) < 95 ? "flick" : "yuksek") : "kisa"; }
        public bool SwipeServe(float dx, float dy, float speed)
        {
            if (s != null || between || server != "me" || wait > 0 || over || svPending != null || DrilBitti) return false;
            float cx = (serveBox.x0 + serveBox.x1) / 2, r = Clamp(dx / Math.Max(50, Math.Abs(dy)), -1.3f, 1.3f);
            float sn = speed / hizK; string tur = ServisTuru(dx, dy, sn); float d = tur == "kisa" ? Court.SSL + .45f : tur == "flick" ? 6.0f : 6.2f;
            OgrHiz(OgrA() != null ? OgrA().servis : null, speed);
            ServisAt("me", tur, cx + r * 1.5f, Court.NET - d); if (DersV != null) DersOlay(null, tur, false, false, sn, false, false, false, 0); OgrOlay(null, tur, false, false, sn); otoServis = 0; return true;
        }

        // Usta modu: dokunulan kort noktasına koş.
        public void RunTo(float x, float y, float manualFor)
        {
            sonDokun = clock; me.tx = Clamp(x, -.4f, Court.CW + .4f); me.ty = Clamp(y, Court.NET + .3f, Court.L + .8f); me.manualT = manualFor;
        }
        // Usta konumlanma (2026-11-01, yasin "pozisyonlamak aşırı zor"; Ar-Ge P1 "Akıllı adım"). Ham dokunuş noktasına koşmak
        // oyuncuya iki tahmin yükler: topun nereye ineceği ve vuruş için onun YANINDA nerede durulacağı (forehand payı HitSide).
        // File önü dik kamerada ekranda küçük olduğu için ikinci tahmin piksel avına dönüyordu. Artık topun duruş noktasının
        // ADIM_MIKNATIS içine dokunuş oraya çekilir (Brawl Stars'ın dokunarak nişanı gibi): ne zaman ve hangi yöne gidileceği
        // oyuncunun kararı kalır; Usta'nın dar erişimi (1,15 m) ve sıkı zamanlaması değişmez. Sürükleme (GameRoot) mıknatıssız:
        // ince ayar. Duruş noktası Kolay'ın kendiliğinden koşusunun hedefiyle aynı formül (RunMe), iki kip aynı yeri "doğru" sayar.
        public const float ADIM_MIKNATIS = 1.6f, YERINDE = .35f;
        // Usta koşu yardımı (yasin 2026-11-05 "usta modunda hareketin zor olması"): rakip vurduktan sonra KOSU_YARDIM_GEC
        // saniye içinde hiç dokunmadıysan oyuncun Kolay'daki gibi duruş noktasına kendisi koşar. Dokunan oyuncunun kontrolü
        // tamamen kendinde (dokunuş yardımı o top için kapatır); Usta'nın dar erişimi, ivmesi ve vuruş penceresi aynı kalır,
        // yalnız "donup kalma" cezası kalkar. Ayarlar'dan kapatılır; Usta yolu (bilerek seçilen zor merdiven) yardımsızdır.
        public const float KOSU_YARDIM_GEC = .35f;
        public bool kosuYardim; float sonDokun = -9;
        public bool YardimKosuyor { get { return KosuYardimi() && me.manualT <= 0; } }   // Zor: yardım şu an koşturuyor (GameRoot ilk 2 kez "Koşu yardımı" der)
        bool KosuYardimi() { return kosuYardim && !easy && ogr == null && s != null && s.from == "op" && sonDokun < opHitAt && clock - opHitAt > KOSU_YARDIM_GEC; }
        // Online yardım (2026-11-21, yasin: "oyuncu hareketleri en baştan assisted, semi-assisted ve pro olacak şekilde seçilebilsin"):
        // online maçta her oyuncu kendi hareket yardımını seçer, ama yardım yalnız KOŞUYU üstlenir. Kolay modun geniş erişimi, hızlı
        // ivmesi, "kötü yok" vuruş notu ve geniş pencere uzak maçta yoktur: Yardımlı oyuncu Pro'ya karşı güç kazanmaz (eşit güç, 7 Kas).
        // Uzanma (USTA_UZAN, Erisim) yine yalnız elle koşana: otomatik koşu + uzanma ikiz maçta temas noktasını 2,5 m ayırıyordu
        // (BotMac IkizMaclar); Yardımlı oyuncunun erişimi Pro'nun taban erişimi, uzanması yok.
        bool KE { get { return easy && uzak == null; } }
        public bool DurusNoktasi(out float x, out float y)
        {
            x = y = 0; if (s == null || s.dead || s.from != "op") return false;
            var I = icpt;
            if (I != null && I.who == "me") { x = Clamp(I.x - HitSide(me, "me", I), -.4f, Court.CW + .4f); y = HedefY(I, "me"); return true; }
            if (s.landPred != null && s.landPred.y > Court.NET && !(s.landPred.net != null && !s.landPred.net.ok)) { x = s.landPred.x; y = s.landPred.y + .3f; return true; }
            return false;
        }
        public bool AkilliAdim(float x, float y, float manualFor)
        {
            sonDokun = clock;
            float dx, dy; bool cek = DurusNoktasi(out dx, out dy) && Hyp(x - dx, y - dy) <= ADIM_MIKNATIS;
            if (cek) { x = dx; y = dy; }
            RunTo(x, y, manualFor); return cek;
        }
        // Duruş noktasında mı (ShuttleView ayak izi işareti, GameRoot "Yerindesin")
        public bool Yerinde()
        {
            float x, y; return DurusNoktasi(out x, out y) && Hyp(me.x - x, me.y - y) <= YERINDE;
        }

        // Rakip yer seçer (stüdyo incelemesi 2026-11-05, oyun tasarımı 1): eskiden hedef x tamamen rastgeleydi; karşıda insan
        // olmadığı için rakip "düşünmüyor" görünüyordu. Şimdi bir olasılıkla oyuncunun durduğu tarafın ZITTINA oynar (boşluğa).
        // Olasılık: Kolay .25, Usta .45, hücumcu tarz ve ileri turlar (hucum) artırır, en çok .75; yorgun rakip daha az düşünür.
        // Drop/file topunda da geçerli (file önünde boş köşe). Yalnız x seçimi: tür, hız, hata payı aynı kurallar.
        public const float BASKI_ENERJI = .06f;
        float OpYerSec(string type)
        {
            float rast = (R01() * 2 - 1) * .8f;
            if ((ogr != null || Dril != null) && !SonsuzKarsi || type == "drive") return rast;   // drive düellosu düz değiş tokuştur: boşluğa değil vücuda
            float w = (sert ? .45f : .25f) * stil.hucum * OpNefesF(); if (w > .75f) w = .75f;
            if (R01() >= w) return rast;
            float taraf = me.x > Court.MID ? -1 : 1, uzak = Math.Min(1, Math.Abs(me.x - Court.MID) / ((Court.SR - Court.SL) * .3f));
            return taraf * (.35f + .3f * uzak + R01() * .1f);   // en çok .75: Plan ×.62 ile tekler çizgisinin içinde (eski rastgele ±.8)
        }

        void Plan(string type, float dxAim, bool overhead, out float tx, out float ty, out bool byAngle, out float val)
        {
            Func<float, float> yN = d => Court.NET + d; tx = Court.MID + dxAim * (Court.SR - Court.SL) * .62f; byAngle = true;
            switch (type)
            {
                case "smash": ty = yN(3.6f + R01() * 1.2f); byAngle = false; val = 52; break;
                case "drive": ty = yN(4.6f); byAngle = false; val = 22; break;
                case "drop": ty = yN(overhead ? 1.2f : 0.9f); val = overhead ? DROP_A : .75f; break;
                default: ty = yN(Court.L / 2 - .55f); val = overhead ? CLEAR_A : LIFT_A; break;
            }
        }

        public const float FILE_ONU_M = 2.0f, FILE_ONU_LOB = .45f, FILE_ONU_LOB_SERT = .75f, FILE_ONU_GEVSEK = .3f;
        public int fileOnuLob;   // rakibin file önündeki oyuncuya kaldırdığı top (BotMac, ML raporu)
        void OpHit()
        {
            var I = icpt;
            if (ogr == null && I.imza != null && I.imzaBasladi && ImzaVurus(I)) return;   // patronun imza vuruşu (Core/Imza)
            if (ogr == null && RakipHileVurus(I)) return;   // Tur 3+ rakibin aldatıcı vuruşu (Core/Aldatma)
            if (ogr == null && MermiIkinci(I)) return;
            if (SonsuzKarsi && s.from == "me") SonsuzKarsilandi();   // Sonsuz ralli: antrenörün karşıladığı top isabettir
            float hx = s.x, hy = s.y, hz = Math.Max(.2f, s.z); float r0 = R01();
            string q = R01() < .12f ? "poor" : R01() < .3f ? "perfect" : "good";
            // Oyuncunun spin file'ı taklada alındı (Core/FileVurus): rakip temiz vuramaz, daha çok kaldırır.
            bool gelenTakla = s.from == "me" && Taklada(s); if (gelenTakla) { spinTaklada++; opTakla++; if (R01() < SPIN_HATA * s.spin) q = "poor"; else if (q == "perfect") q = "good"; if (q == "poor") opTaklaKotu++; }
            if (I.zor) { q = R01() < .5f ? "poor" : "good"; Say("op", null, hx, hy, 0, "Zor kurtardı", 1); if (ogr == null) { energy = Math.Min(1, energy + BASKI_ENERJI * GS.enerji * GS.sicrama); enerjiTaban = Math.Min(1, enerjiTaban + BASKI_ENERJI); } }   // Baski: son anda yetişti; rakibi yerinden eden vuruş oyuncuya küçük enerji (stüdyo 2026-11-05)
            // Drive düellosu: gelen drive'a, top drive yüksekliğindeyse rakip %55 drive ile döner (tarz seçiminin yerine).
            bool gelenDrive = s.from == "me" && s.vurus == "drive";
            if (!I.zor && gelenDrive && !I.overhead && hz > .8f && hz < 2f && R01() < .55f) I.opType = "drive";
            bool orth = I.overhead && RthMu(op, "op", hx, hy, hz), obh = TemasEl(op, "op", hx, hz) == "back" && !orth;   // RTH: rakip de başın arkasından smaçlar
            string type = I.opType ?? (I.overhead ? "clear" : "drop");
            float arka = op.y - hy;   // + = top rakibin gövdesinin gerisinde (kendi arka çizgisi tarafında)
            // Backhand smaç (2026-12-14): eskiden backhand'de smaç hep clear'a dönüyordu. Top gövdenin ARKA_GEC'ten gerisinde değilse
            // rakip BH_SMAC_P olasılıkla backhand'den smaçlar (yavaş ve kısa, Plan sonrası), yoksa clear ya da drop.
            bool bhSmac = false;
            if (obh && type == "smash") { if (I.overhead && arka <= ARKA_GEC && R01() < BH_SMAC_P) bhSmac = true; else type = R01() < .65f ? "clear" : "drop"; }
            if (I.overhead && arka > (obh ? ARKA_GEC : ARKA_SMAC) && type == "smash") { type = R01() < .6f ? "clear" : "drop"; arkaSmac++; bhSmac = false; }   // ARKA_SMAC: gövdenin gerisinden smaç olmaz
            if (type == "drive" && hz <= .8f) type = "clear";   // diz altından drive yok (ShotPlan ile aynı kural): alçak top kaldırılır
            if (gelenTakla && type == "drop" && !I.overhead && R01() < SPIN_LOB * s.spin) { type = "lift"; opTaklaLob++; }   // takla atan topu fileye geri bırakmak zor
            { float n = op.nefes; if (type == "smash" && n < .4f && R01() < (.4f - n) / .4f * .8f) type = "clear"; if (type == "smash") OpYor(.12f * (orth ? RTH_YOR : 1)); }   // yorgun rakip smaç yerine clear seçer
            float vx, vy, vz;
            if (ogr != null && !SonsuzKarsi)
            {   // antrenör o adımın istediği topu besler
                var a = OgrA(); string b = a != null && a.drill ? (OgrCagriSec(false) == "drive" ? "drive" : "clear") : (a != null && a.besle != null) ? a.besle : "clear";
                if (b == "gevsek") { Shuttle.Aim(hx, hy, hz, Court.MID + (R01() - .5f) * 1.2f, Court.NET + 1.0f, true, 1.15f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, q); return; }
                type = b;
            }
            // File önü cezası (2026-12-13, ML-Agents raporu r7): oyuncu fileye yapışınca rakip kısa top (drop/drive) yerine arkaya kaldırır;
            // eskiden ajan file önünde bekleyip her dönüşü kill/block ile bitiriyordu. Olasılık rakibin zorluğuyla artar (sert = Zor/Usta),
            // baskıdaki (I.zor) rakip seçemez. Aynı durumda gevşek top hediyesi de seyrekleşir.
            bool kamp = uzak == null && ogr == null && Dril == null && !I.zor && me.y - Court.NET < FILE_ONU_M;
            if (kamp && (type == "drop" || type == "drive") && R01() < (sert ? FILE_ONU_LOB_SERT : FILE_ONU_LOB)) { type = I.overhead ? "clear" : "lift"; fileOnuLob++; }
            // Rakip file önünde arada gevşek top bırakır: sana öldürme şansı.
            if (type == "drop" && !I.overhead && hy > Court.NET - 2.6f && r0 < .35f / stil.hucum * (kamp ? FILE_ONU_GEVSEK : 1))   // hücumcu rakip gevşek top az bırakır
            {
                Shuttle.Aim(hx, hy, hz, SonsuzYarim ? YarimX(Court.MID + (R01() - .5f) * 2.4f) : Court.MID + (R01() - .5f) * 2.4f, Court.NET + 1.0f, true, 1.15f, out vx, out vy, out vz);
                StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, q); return;
            }
            float tx, ty, val; bool byAngle; Plan(type, OpYerSec(type), I.overhead, out tx, out ty, out byAngle, out val);
            if (SonsuzYarim) tx = YarimX(tx);   // yarım saha: antrenör de sol koridora oynar
            if (type == "drive") val *= DriveHiz();
            if (obh && type == "clear") ty = Math.Max(ty, Court.NET + 1.2f);   // backhand clear'ı kısa kalır
            if (bhSmac && type == "smash") { val *= BH_SMAC_HIZ; ty = Math.Min(ty, Court.NET + BH_SMAC_D + R01() * .8f); }   // backhand smaç: yavaş ve kısa (forehand 3,6–4,8 m)
            // geride kalınca rakip daha çok hata yapar (lastik bant); yorgunken sapma büyür
            float hata = stil.hata * (.5f + (sert ? 0 : .3f) + (obh ? .35f : 0) + Math.Min(.9f, Lastik() * .15f)) * (1 + (1 - OpNefesF()) * 3);
            if (I.zor) { hata *= 1.6f; if (type == "lift" || type == "clear") ty = Math.Max(Court.NET + 2.2f, ty - 1.4f); }   // baskıda dönüş kısa kalır
            else if (I.overhead && arka > ARKA_GEC) { hata *= 1.3f; if (type == "clear") ty = Math.Max(Court.NET + 2.2f, ty - .8f); }   // geç kalınan baş üstü: savunma clear'ı
            Func<float> g = () => (R01() - .5f) * hata;
            Shuttle.Aim(hx, hy, hz, tx + g(), ty + g(), byAngle, val, out vx, out vy, out vz);
            var chk = Shuttle.Simulate(hx, hy, hz, vx, vy, vz, false, Shuttle.KD);
            if (chk.net != null && !chk.net.ok && R01() < .9f) Shuttle.Aim(hx, hy, hz, tx, ty, true, Math.Max(.75f, byAngle ? val : .75f), out vx, out vy, out vz);
            // Kötü vuruş (2026-10-26): Aim artık fileyi hep geçtiği için rakibin file hataları nişan geometrisinden geliyordu
            // ve kayboldu (bot ölçümü: rakip file hatası 29 → 4 sayı). Oyuncuyla aynı kural: "poor" vuruşun hızı ±%8 sapar,
            // file ve dışarı hatası kötü vuruştan doğar.
            if (q == "poor") { float k = 1 + (R01() - .5f) * .16f; vx *= k; vy *= k; vz *= k; }
            if (FileOnu(type, I.overhead, hy)) { OpFileSec(hx, tx, false); vz += SpinKaldir(sonrakiSpin, q); }   // üç file vuruşu (Core/FileVurus)
            // Aldatıcı (Vex, aldatP): son anda yön değiştirir. Kolay'da kendiliğinden koşu bir an ters yöne çıkar (drop'ta
            // arkaya, alçak clear'da öne); Usta'da koşu oyuncunun, aldatma yalnız vuruşun kendisinde (drop/flick karışımı).
            if (stil.aldatP > 0 && easy && (type == "drop" || type == "clear" && hz < 1.6f) && R01() < stil.aldatP)
            { me.fakeUntil = clock + .22f; me.fakeX = me.x; me.fakeY = type == "drop" ? Math.Min(Court.L - .8f, me.y + 1.2f) : Math.Max(Court.NET + 1.2f, me.y - 1.2f); }
            StartFlight("op", vx, vy, vz, hx, hy, hz, false, type, false, q);
        }

        void OpServe()
        {
            if (DersV != null) { DersBesle(); return; }
            if (Dril != null) { DrilBesle(); return; }   // görev: antrenör topu elle besler (Core/Dril)
            var b = serveBox; string tur = op.svTur ?? "kisa";
            float tx = b.x0 + .3f + R01() * (b.x1 - b.x0 - .6f), ty = tur == "kisa" ? b.y0 + .5f : b.y1 - .6f; ServisAt("op", tur, tx, ty);
        }

        // Ralli sistemi: sayıyı alan servisi alır. 21'de 2 fark, 30'da biter (15 → 21, 11 → 15, 7 → 10, 5 → 7; Match.TavanOf).
        void Point(string winner, string why, float x, float y)
        {
            if (between) return; between = true;
            int mpOnce = MacSayisiDurum();   // kritik sayı: sayıdan önce kimin maç sayısıydı (Core/Mola)
            if (winner == "me" && tarzHile && ogr == null) TarzAn(); tarzHile = false;   // Aldatıcı: aldatılan rakip topu döndüremedi
            if (uzak != null) UzakSayiGonder(winner, why);   // online: hakemi bensem karşıya bildir (uygulanan karar geri gönderilmez)
            if (DersV != null) why = DersTopBitti(winner, why);   // ders: basamak ilerler (Core/Ders)
            if (Dril != null) why = DrilTop(winner, why);   // görev: top sayılır, yazı topun sonucu
            if (ogr != null && ogr.cagri != null && winner == "op" && s != null && s.from == "op" && OgrA() != null && OgrA().drill) { ogr.cagri = null; ogr.dene++; OgrCagriBitti(); }   // son adım: çağrılan topu kaçırmak da bir deneme
            hakemT = hakemT0 = 1.4f; hakemYon = winner; hakemSO = ogr == null && winner != server;   // servis el değişti mi: baş hakem o zaman yeni servisçinin tarafını gösterir
            if (ogr == null)                                                                          // antrenmanda skor yok
            {
                // 2026-10-26 Günün maçı değiştiricisi: sayı 1 ya da 2 (SayiDegeri); serbest/kariyer maçında hep 1. Tavanı (cap) aşmaz.
                int deger = degistirici != null ? SayiDegeri(winner) : 1, wi = winner == "me" ? 0 : 1, tavan = Tavan();
                sc[wi] = Math.Min(tavan, sc[wi] + deger); server = winner; sayiNo++;
                if (sc[1] - sc[0] > enBuyukGeri) { enBuyukGeri = sc[1] - sc[0]; geriBen = sc[0]; geriRakip = sc[1]; }   // maç sonu başlığı (MacHikaye)
                if (deger == 2) Say(null, "cift", Court.MID, Court.NET, 2, "Çift sayı!", 2);
            }
            aldatHile = false;
            if (winner == "me" && s != null && s.from == "me" && s.type == "smash") smacSayi++;
            if (winner == "me" && s != null && s.from == "me" && s.type == "drop") dropSayi++;
            // En hızlı sayı smacı (km/s, maç sonu Ayrıntılar + kişisel rekor tuytop_smac_rekor; 2026-11-07).
            if (winner == "me" && s != null && s.from == "me" && (s.type == "smash" || s.type == "jump")) enHizliSmac = Math.Max(enHizliSmac, (float)Math.Round(s.v0 * 3.6f));
            // Yenilgi ipucu için rakibin sayıyı nasıl aldığı (2026-11-07 inceleme, fikir 00:03 #2 küçültülmüş: iki kova, imza ayrı sayılmaz;
            // imza vuruşları da smaç/drop türüyle düşer). s.from == "op" = rakibin topu kortuma düştü (dışarı ya da benim hatam sayılmaz).
            if (winner == "op" && s != null && s.from == "op" && !s.serve)
            { if (s.type == "smash" || s.type == "jump" || s.type == "kill") rakipSmacSayi++; else if (s.type == "drop" || s.type == "block" || s.type == "push") rakipFileSayi++; rakipYerSayi++; }   // rakipYerSayi: hangi vuruş olursa olsun kortuma düşen rakip topu (Ozet.NEDEN_YER)
            ImzaSifirla();
            GorevKontrol();
            Emit(Ev.Point, winner, s != null ? s.type : null, x, y, 0, rally, why, null, s != null && s.super);
            // Serbest antrenman (2026-11-29, "Sayı sayılmaz"): ralli rekoru ne yazılır ne söylenir (GameRoot bestRally'yi kaydeder).
            bool rekor = rally > bestRally && rally >= 6 && !Serbest;
            if (rally > bestRally && !Serbest) { bestRally = rally; if (rally >= 6) { rekorBuMac = true; Say(null, "rekor", Court.MID, Court.NET, 2, "Yeni ralli rekoru: " + rally, 3); } }
            int a = sc[0], b = sc[1], cap = Tavan();
            matchDone = ogr == null && ((Math.Max(a, b) >= target && Math.Abs(a - b) >= 2) || Math.Max(a, b) >= cap);
            UzunRalliSay(winner, rally);   // 2026-12-17 uzun ralli +2 Tüy (Core/Mola)
            if (matchDone) { sovSayi = false; if (winner == "me" && !reduce) { slow = .3f; slowT = .9f; } betweenT = 1.4f; }   // kaybı ağır çekimde izletmek cezalandırır
            // 2026-11-07 inceleme (fikir 06:03 #2a): online'da da. Maç bitince hakem kararı gitmiştir, karşıya paket gerekmez;
            // ağır çekim yalnız kazananın telefonunda yerel görüntüdür (betweenT gerçek dt ile akar, maç sonu zamanı değişmez).
            else
            {
                int mp = MacSayisiDurum();   // tek kural (Gunluk.cs): LED ve nabız da bunu okur
                if (mp == 2) serveMsg = "Son sayı kazanır";
                else if (mp >= 0) serveMsg = mp == 0 ? "Maç sayısı" : "Rakibin maç sayısı";
                else if (a == b && a >= target - 1) serveMsg = "Uzatma: 2 fark gerekiyor";
                else if (degistirici == "altin" && sayiNo % 3 == 2) serveMsg = ALTIN_YAZI;   // bir sonraki ralli altın: servisten önce yazılır
                // Sayılar arası bekleme 1,3 → 0,7 sn (HTML 959beb1): ritim düşmesin; antrenman ve rekor sayısı eski süreyi korur.
                // 2026-11-12 (yasin: "uzun animasyon sadece sıçrayarak smaç veya set sayısında"): sıçrayarak smaçla alınan sayı gösteri
                // sayısıdır; rekor rallisi gibi uzun beklemeyi (1,3 sn) alır, kazanan sevincini/dansını tam yapar (PlayerView.SEVINC_UZUN).
                sovSayi = ogr == null && Dril == null && s != null && s.from == winner && s.type == "jump";
                bool kisa = ogr == null && !rekor && !sovSayi; kisaBekle = kisa; if (kisa) hakemT = hakemT0 = 1.0f;
                betweenT = kisa ? .7f : Dril != null ? (Dril.olcu == Sonsuz.ID ? .2f : .9f) : DersV != null ? (dersVurdu && !dersOk ? 1.3f : .8f) : 1.3f;   // derste tutmayan vuruşun düzeltmesi okunsun
                CesitliSayi(winner, mpOnce);   // 2026-12-17 mola, taktik, kritik sayı (Core/Mola)
            }
        }
        public bool YeniRekor { get { return rekorBuMac; } }

        // Sayı yazısı vuruşun adını söyler (2026-11-14 inceleme, fikir 22:05 #6): smaç dışındaki her kazanan top "SAYI!" idi.
        // Öncelik tek yazı: smaç türleri > rakip yetişemedi > drop > SAYI!. "Çizgi üstü" eklenmedi: kıl payı topta çizgi kamerası
        // kararı zaten yazıyor, iki yazı olurdu.
        string SayiYazisi()
        {
            if (s.super) return "SIÇRAYARAK SMAÇ SAYISI";
            if (s.vurus == "kill") return "FİLE ÖNÜ SAYISI";
            if (s.type == "smash") return "SMAÇ SAYISI";
            if (s.yetisemedi) return "YETİŞEMEDİ";
            return s.type == "drop" ? "DROP SAYISI" : "SAYI!";
        }
        void Land()
        {
            if (uzak != null && UzakDusus()) return;   // online: kendi topumun hakemi rakip (Core/Uzak)
            s.dead = true; string hitter = s.from, other = hitter == "me" ? "op" : "me";
            DrilDusus();
            if (!s.netHit)
            {
                Emit(Ev.Floor, hitter, s.type, s.x, s.y, 0, 0, null, null, s.type == "smash");
                // Çizgi kamerası: kıl payı topta karar santimle yazılır.
                if (LineMargin(s.x, s.y, s.serve) < .15f) { float pay = SinirPayi(s.x, s.y, s.serve); Emit(Ev.Hawk, hitter, pay >= 0 ? "in" : "out", s.x, s.y, 0, Math.Max(1, (float)Gear.JsRound(Math.Abs(pay) * 100))); }
            }
            if (s.netHit) { if (hitter == "me" && !s.serve) KacanSay(s); Point(other, hitter == "me" ? "Fileye takıldı" : "Rakip fileye taktı", s.x, s.y); return; }
            bool outp = IsOut(s.x, s.y, s.serve);
            if (outp && hitter == "me" && !s.serve) KacanSay(s);
            if (ogr != null && s.ogrHedef != null && hitter == "me" && !outp && s.y >= s.ogrHedef[0] && s.y <= s.ogrHedef[1]) { ogr.yildiz++; Say("me", null, s.x, s.y, 0, "Hedefte! ★", 2); }
            if (outp) { if (other == "me") outsLeft++; else if (!s.serve) outsBen++; Point(other, s.serve ? (hitter == "me" ? "Servis hatası" : "Rakip servis hatası") : (hitter == "me" ? "Dışarı" : "Dışarı! Bıraktın, sayı senin"), s.x, s.y); }
            else { if (s.type == "smash" && hitter == "me" && Dril == null && DersV == null) { op.dive = 1; op.yat = true; } if (hitter == "me" && s.yetisemedi) yetisSayi++; Point(hitter, hitter == "me" ? SayiYazisi() : "Kaçtı", s.x, s.y); }
        }

        void KacanSay(Shuttle t) { string k = Ozet.KacanTur(t); if (k == null) return; int v; kacan.TryGetValue(k, out v); kacan[k] = v + 1; }

        // Oyuncu hareketi: hedefe ivmeyle koşar, yaklaşınca frenler. Kolay modda kesişme noktasına kendi koşar.
        void RunMe(float d)
        {
            var o = me; if (s == null) { o.vx = o.vy = 0; return; }   // servis atılana kadar yerinde (kural)
            if (o.stun > 0) { o.stun -= d; float sk = (float)Math.Pow(.8, d * 60); o.vx *= sk; o.vy *= sk; return; }   // 60 Hz'de kare başına ×.8; 120 Hz'de aynı sönüm (2026-10-26)
            o.manualT = Math.Max(0, o.manualT - d);
            if (easy && o.manualT <= 0 && o.fakeUntil > clock) { o.tx = o.fakeX; o.ty = o.fakeY; }   // aldatıldı (Vex, gölge flick)
            else if ((easy || KosuYardimi()) && o.manualT <= 0)
            {
                var I = icpt;
                if (s.from == "op" && I != null && I.who == "me") { o.tx = Clamp(I.x - HitSide(o, "me", I), -.4f, Court.CW + .4f); o.ty = HedefY(I, "me"); }
                else if (s.from == "op" && s.landPred != null && s.landPred.y > Court.NET) { o.tx = s.landPred.x; o.ty = s.landPred.y + .3f; }
                else if (s.from == "me") { o.tx = Court.MID; o.ty = Court.L - 3.3f; }
            }
            float max = MeSpd(), A = MeIvme(), dvx = 0, dvy = 0;
            if (o.HasTarget) max *= YonK(o.tx - o.x, o.ty - o.y, true);   // geri koşu yavaş (YonK)
            // File ustası tarzı (2026-10-26): arka sahaya (kendi yarının arka yarısı) giden koşu −%5; öne ve yana koşu aynı.
            if (GS.arkaKosu != 1 && o.HasTarget && o.ty > Court.NET + Court.L / 4 && o.ty > o.y + .2f) max *= GS.arkaKosu;
            // Varış (2026-10-26 gece, AnimOlc): hedefe 2 cm kala hız hâlâ ~1,2 m/s (ivme sınırı frenlemeyi kare kare geciktirir);
            // hedef silinip gövde 4 cm taşıyor, Kolay'ın otomatik hedefi her kare yeniden konduğu için geri dönüyordu: tabanda
            // ~5 Hz, ±4 cm sallanma ve boşta ↔ öne adım klip titremesi (maç başına ~200). Varışta yavaş gövde durur (rakibin
            // MoveAcc'ı gibi); hızlı geçişte (≥ 1,5 m/s, hedef koşu sırasında yer değiştirdi) eski sönüm sürer.
            if (o.HasTarget) { float dx = o.tx - o.x, dy = o.ty - o.y, dist = Hyp(dx, dy); if (dist > .02f) { float v = Math.Min(max, (float)Math.Sqrt(2 * A * dist)); dvx = dx / dist * v; dvy = dy / dist * v; } else { o.tx = float.NaN; if (Hyp(o.vx, o.vy) < 1.5f) o.vx = o.vy = 0; } }
            float ex = dvx - o.vx, ey = dvy - o.vy, el = Hyp(ex, ey), st = A * d;
            if (el > st) { o.vx += ex / el * st; o.vy += ey / el * st; } else { o.vx = dvx; o.vy = dvy; }
            o.x = Clamp(o.x + o.vx * d, -.6f, Court.CW + .6f); o.y = Clamp(o.y + o.vy * d, Court.NET + .25f, Court.L + 1);
            Engel(o, true);
        }

        // Ağ teması adımı (2026-10-26): top ağı s.agSure boyunca yarım sinüsle iter (görünen sapma s.agMax'a kadar), ağ topu
        // tutar (yan hız 10/s söner, düşüş ağ sürtünmesiyle ~0,6 m/s'de kalır), yavaş top s.agAsili kadar asılı kalır; sonra
        // ağ topu vuranın tarafına hafifçe geri bırakır. Konum ağın şişkinliğinden okunur: top ağın içinden görünmez.
        void AgAdim(float h)
        {
            s.agT += h; float T = s.agSure, u = s.agT / T;
            float dsp = u < 1 ? s.agMax * (float)Math.Sin(Math.PI * u) : 0;
            s.vx *= (float)Math.Exp(-10 * h); s.vz += (-Shuttle.GR * .5f - 8 * s.vz) * h;
            s.x += s.vx * h; s.z = Math.Max(Court.NetLimit(s.x) - Court.AG_DERIN + .02f, s.z + s.vz * h);
            // 2026-10-27 (yasin "file hareketli olacak"): top ağı yalnız tepeye kadar zorlar (u < 0,5); sonra ağ kendi yayıyla
            // geri döner, top üstünde taşınır. Eskiden ağ topla birlikte düze geri yazılıyordu, serbest dalga kalmıyordu
            // (1,1 m ötede tepenin %5'i); şimdi geri dönüş ağdan dalga olarak yayılır. Zamanlama (agSure, agAsili) aynı.
            // Top merkezi ağ yüzeyinin vuranın tarafında TOP_PAY kadar gerisinde (mantar ağa yaslı): eskiden yüzeyin tam üstündeydi,
            // bırakışta 5 cm vuranın tarafına sıçrıyordu.
            if (u < .5f) net.Zorla(s.x, s.z, -s.agYan * dsp, h);
            s.y = Court.NET + net.Gorunen(s.x, s.z) + s.agYan * Court.TOP_PAY;   // 2026-10-27: görünen ağ (bant + Hareketi azalt dahil)
            if (s.agT >= T + s.agAsili) { s.agda = false; s.y = Court.NET + net.Gorunen(s.x, s.z) + s.agYan * Court.TOP_PAY; s.vy = s.agYan * (.1f + .6f * s.netK); s.vx *= .5f; }
        }

        // Katı engeller (2026-10-26, iç içe geçme yok): oyuncu gövdesi filenin kendi tarafında (merkez fileden ≥ 0,25 m; rakip
        // için de, eskiden yalnız ben sınırlıydım), direklerden ve hakem sandalyelerinden r + OYUNCU_R uzakta. Engele doğru hız
        // bileşeni silinir (itilip geri gelme titremesi olmaz).
        static void Engel(Athlete o, bool isMe)
        {
            if (isMe) o.y = Math.Max(o.y, Court.NET + .25f); else o.y = Math.Min(o.y, Court.NET - .25f);
            Itin(o, isMe, 0, Court.NET, Court.DIREK_R); Itin(o, isMe, Court.CW, Court.NET, Court.DIREK_R);
            Itin(o, isMe, Court.BH_X, Court.NET, Court.BH_R); Itin(o, isMe, Court.SH_X, Court.NET + Court.SH_DY, Court.SH_R);
        }
        static void Itin(Athlete o, bool isMe, float cx, float cy, float r)
        {
            float dx = o.x - cx, dy = o.y - cy, dd = Hyp(dx, dy), m = r + Court.OYUNCU_R; if (dd >= m) return;
            if (dd < 1e-4f) { dx = 0; dy = isMe ? 1 : -1; dd = 1; }
            float nx = dx / dd, ny = dy / dd; o.x = cx + nx * m; o.y = cy + ny * m;
            if (isMe) { float vn = o.vx * nx + o.vy * ny; if (vn < 0) { o.vx -= vn * nx; o.vy -= vn * ny; } }
            else { float vn = o.mvx * nx + o.mvy * ny; if (vn < 0) { o.mvx -= vn * nx; o.mvy -= vn * ny; } }
        }

        static void Move(Athlete o, float x, float y, float step) { float dx = x - o.x, dy = y - o.y, d = Hyp(dx, dy); if (d < 1e-3f) return; float k = Math.Min(1, step / d); o.x += dx * k; o.y += dy * k; }
        // Rakip ivmeyle koşar (2026-10-26, "hareketler badmintona uygun olmalı"): eski Move hızı tek karede 0'dan 3,5 m/s'ye
        // çıkarıp hedefte tek karede sıfırlıyordu (bot ölçümü: karelerin %3,2'sinde ivme > 40 m/s², p99 133 m/s²). Gövde ilk
        // karede tam hızla kayarken ayak işi hızı 120 ms'de yakaladığı için çıkışta ve duruşta ayak kayıyordu; yön değişimi de
        // anlıktı. Şimdi oyuncunun RunMe kuralı: en çok RAKIP_IVME ile hızlanır/yavaşlar, hedefe √(2·A·mesafe) ile frenler.
        // 18 m/s² Kolay moddaki oyuncuyla aynı. Ek süre ~v/A ≈ 0,19 s; PlanIntercept'in 0,18 s tepki payı bunu karşılar
        // (ölçüm: rakibin vuruşta topa uzaklığı değişmedi, bkz. rapor).
        public const float RAKIP_IVME = 18;
        // Rakibin vuruş anındaki en uzak erişimi: planın kol boyu 1,15 + omuz/uzanma payı (oyuncunun Kolay erişimi 1,45 ile aynı).
        public const float RAKIP_ERIS = 1.45f;
        public int gecKalma, arkaSmac;   // arkaSmac: gövdenin gerisindeki top yüzünden smaçtan vazgeçen rakip   // rakibin topa yetişemeyip bıraktığı top (ölçüm: BotMac/GeriOlc)
        static void MoveAcc(Athlete o, float x, float y, float vmax, float d)
        {
            float dx = x - o.x, dy = y - o.y, dist = Hyp(dx, dy), dvx = 0, dvy = 0, A = RAKIP_IVME;
            vmax *= YonK(dx, dy, false);   // rakip de geriye yavaş koşar (YonK)
            if (dist > .01f) { float v = Math.Min(vmax, (float)Math.Sqrt(2 * A * dist)); dvx = dx / dist * v; dvy = dy / dist * v; }
            float ex = dvx - o.mvx, ey = dvy - o.mvy, el = Hyp(ex, ey), st = A * d;
            if (el > st) { o.mvx += ex / el * st; o.mvy += ey / el * st; } else { o.mvx = dvx; o.mvy = dvy; }
            float sx = o.mvx * d, sy = o.mvy * d;
            if (dist <= .01f || Hyp(sx, sy) >= dist && sx * dx + sy * dy > 0) { o.x = x; o.y = y; if (dist <= .01f) { o.mvx = o.mvy = 0; } } else { o.x += sx; o.y += sy; }
            Engel(o, false);
        }

        // Ayak işi (yasin 2026-10-20 "pırpır yapmak yerine anatomiye uygun"): hız 120 ms yumuşatılır; faz mesafeyle,
        // adım boyu klibe göre; yürüme YURU_GIR'de başlar YURU_CIK'ta biter (0,9/0,45 idi); yön klibi 180 ms aynı kalırsa değişir.
        // 2026-10-26 (tüm beden turu): yumuşatma üstel (1 − e^(−dt/0,12)): min(1, dt/0,12) 60 ve 120 Hz'de farklı eğri
        // veriyordu. Hız bantları: öne hızlı = run, yana hızlı = kros_*; tüm döngülerde faz 0 = sağ (ya da gidiş yönündeki)
        // ayağın basışı, bant değişince faz sürer (ayak sıçramaz). Tavan AYAK_TUR_MAX.
        // 2026-10-27 (ekran/kosu; yasin build 41: "oyuncu arka arkaya koşarken garip koşuyor"). Ölçüm (bot, KosuOlc; faz hızı
        // × adım boyu × klibin GİDİŞ YÖNÜ ile gövdenin gerçek hız VEKTÖRÜ): eski BotMac denetimi yalnız büyüklüğe bakıyordu
        // (%1,8 kayma), oysa yön farkı yüzünden bende ayak işi karelerinin %89'unda yerdeki ayak > 0,3 m/s kayıyordu (ort.
        // 2,0 m/s). Üç neden:
        //  1) Figür hep fileye bakıyor, dört klip dört eksen taşıyor: arka köşeye çapraz (gidiş 120–150°) 5,2 m/s'de back_r
        //     düz geri adımlıyor, gövde çapraz gidiyor (ort. 3,1 m/s kayma); geri çekilmenin %86'sı fileye bakarak geri geri
        //     koşu (3,2 döngü/sn ≈ 6,4 adım/sn). Badmintonda arka sahaya dönülerek gidilir (forehand köşe: sağ omuz geriye,
        //     yan adım/çapraz adım, sonda makas).
        //  2) Faz İŞARETSİZ yolla ilerliyordu: yön ters dönünce (fileden hamleden hemen geri çekilme) eski klip 120 ms
        //     süzgeç + 180 ms bekleme boyunca İLERİ adımlıyor, gövde geri gidiyordu (ters adım: maç başına ~300 kare).
        //  3) Öne çapraz koşu (ön köşeler, 30–60°) run klibiyle düz öne: ort. 2,9 m/s kayma.
        // Çözüm (yalnız görünüm): gövde gidiş yönüne döner (donus), klip gövde çerçevesindeki gidişten seçilir, faz o klibin
        // eksenine düşen işaretli yolla ilerler. Sektörler (gidiş açısı θ: 0 = file, +90 = sağ, ±180 = arka çizgi):
        //  - öne |θ| ≤ DON_ON: gövde gidişe bakar (donus = θ), fwd/run: ön köşeye koşan oyuncu köşeye döner;
        //  - yan ve geri: chassé/kros ekseni gidişe hizalanır (sağda donus = θ − 90, solda θ + 90; en çok ±90°): saf yanda
        //    fileye bakan chassé (bugünkü gibi), geri-sağda sağ omuz geride yan adım, düz geride tam yan dönük çapraz koşu.
        //    Düz geri (±DON_ARKA içinde) son seçilen taraf kalır, ilk seçim forehand (sağ); ±180°'de sağ↔sol sıçraması yok.
        // Dönüş anlık hızla açılır (DON_V0 → DON_V1 smoothstep: yerinde küçük geri adım fileye bakan back_* olarak kalır).
        // Gövde (donus) vuruş/servis boyunca ve temastan DON_TEMAS0 önce 0'a döner (vuruş klipleri fileye bakarak çizildi;
        // temas pozu değişmez); bacaklar (donusAyak) gidişte kalır, en çok DON_KALCA ayrılır. Dönüş üstel DON_HIZ ile, en çok
        // DON_AZAMI °/sn (tek karede dönme yok; 90° ~0,12 sn, itiş adımıyla birlikte). Yön ters dönünce faz geri sarar; TERS_V
        // üstünde klip de beklemeden değişir. Oyun kuralı değil: kök, menzil, hız Core'da aynı.
        // Ölçülen (BotMac KosuYonleri, 6 maç; KosuOlc 12 maç, ben/rakip, 60 Hz): vektör kayma ort 1,92/1,02 → 0,27/0,17 m/s,
        // > 0,3 m/s %87/%75 → %22/%18, ters adım 6786/7505 → 0, geri çekilmede yan dönük %0 → %86/%88, fileye bakıp geri geri
        // %82/%85 → %3/%1, temasta gövde dönüşü p90 ≤ 1°. 120 Hz aynı.
        public const float DON_ON = 60, DON_PAY = 8, DON_ARKA = 35, DON_V0 = .9f, DON_V1 = 1.8f, DON_HIZ = 18, DON_AZAMI = 900, DON_TEMAS0 = .2f, DON_TEMAS1 = .45f, DON_KALCA = 60, TERS_V = 1.5f, DON_UST = 125, DON_AYAK_MAX = 130;
        static float Smooth(float u) { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); }
        // Klibin gövde çerçevesindeki gidiş ekseni (yan, ileri); ayak işi klibi değilse (0, 0).
        public static void KlipEkseni(string c, out float yan, out float ileri)
        {
            yan = ileri = 0;
            if (c == null) return;
            if (c == "chasse_r" || c == "kros_r" || c == "geri_r") yan = 1; else if (c == "chasse_l" || c == "kros_l" || c == "geri_l") yan = -1;
            else if (c == "fwd" || c == "run") ileri = 1; else if (c == "back_r" || c == "back_l") ileri = -1;
        }
        // Kendi çerçevedeki (yan, ileri) vektörün gövde çerçevesine dönüşü (gövde donus derece sağa dönük).
        static void GovdeCerceve(float yan, float ileri, float donus, out float gy, out float gi)
        {
            double r = donus * Math.PI / 180; float c = (float)Math.Cos(r), sn = (float)Math.Sin(r);
            gy = yan * c - ileri * sn; gi = yan * sn + ileri * c;
        }
        static string YonKlibi(float gy, float gi) { return Math.Abs(gy) > Math.Abs(gi) * 1.15f ? (gy > 0 ? "chasse_r" : "chasse_l") : gi > 0 ? "fwd" : (gy >= 0 ? "back_r" : "back_l"); }
        // Sektöre göre hedef dönüş (derece), θ: kendi çerçevede gidiş açısı. Sektör hafızası histerezis içindir.
        static float DonusHedef(Athlete q, float th)
        {
            float a = Math.Abs(th); int s = q.donSektor, yon = th > 0 ? 1 : -1;
            if (s == 0) { if (a > DON_ON + DON_PAY) s = yon; }
            else if (a < DON_ON - DON_PAY) s = 0;
            else if (a < 180 - DON_ARKA) s = yon;   // yan/geri: taraf yalnız düz arka bandın dışında değişir
            // Baş üstü topa geri giderken raket omzu geriye (2026-12-28, yasin: "backcourt ve normal smaçlarda garip bir adımlama mı yapıyor"): gidiş sola
            // çaprazsa gövde sola, yani backhand'e dönüyor, temastan .2 sn önce ters yöne savruluyordu (ölçüm: rakibin baş üstü forehand'e geri gidişinin
            // %53–65'i). Gerçekte sol arka köşeye de raket bacağı geri atılıp yan dönülerek gidilir; backhand dönüşü yalnız gerçek backhand'de.
            if (q.ustGeri && a > DON_UST - (q.donSektor > 0 ? DON_PAY : 0) || q.donSektor == 0 && s != 0 && a > 180 - DON_ARKA) s = 1;
            q.donSektor = s;
            if (s == 0) return th;
            float h = s > 0 ? th - 90 : th + 90; if (h > 180) h -= 360; else if (h < -180) h += 360;
            return s > 0 && th < 0 && h < 0 ? DON_AYAK_MAX : Math.Max(-90, Math.Min(q.ustGeri ? DON_AYAK_MAX : 90, h));
        }
        // Plan baş üstü forehand ya da baş arkası mı (backhand planı ve backhand dersi hariç); yalnız görünüm.
        bool UstGeri(Athlete o, string who)
        {
            var I = icpt; if (I == null || I.who != who || !I.overhead || s == null || s.dead || s.from == who || o.fakeUntil > clock) return false;
            if (who == "me" && dersEl == "back" && DersV != null && DersV.bh) return false;
            return float.IsNaN(I.side) || I.side * YanK(o, who) >= 0 || !I.gec && I.z > RTH_Z && HasClip("rth");
        }
        public static void AyakIsi(Athlete q, float dt, bool isMe)
        {
            if (dt <= 0) return;
            if (float.IsNaN(q.qx)) { q.qx = q.x; q.qy = q.y; q.svx = 0; q.svy = 0; }
            float rx = (q.x - q.qx) / dt, ry = (q.y - q.qy) / dt, a = 1 - (float)Math.Exp(-dt / .12f); q.qx = q.x; q.qy = q.y;
            if (Hyp(rx, ry) > 12) { rx = ry = 0; q.svx = q.svy = 0; q.vAn = 0; q.donus = q.donusAyak = 0; q.donSektor = 0; q.yuruAltT = YURU_BEKLE; }   // servis dizilişi oyuncuyu ışınlar: adım sayılmaz
            q.svx += (rx - q.svx) * a; q.svy += (ry - q.svy) * a; float sp = Hyp(q.svx, q.svy);
            // Faz GERÇEK yolla (2026-10-26 gece, build 40 incelemesi; tool/unity_test/AnimOlc): faz yumuşatılmış hızla
            // ilerliyordu. Gövde 14–18 m/s² ile hızlandığı için 120 ms'lik yumuşatma 1,5–2 m/s geride kalıyor: duruşta gövde
            // dururken ayaklar ~0,3 sn 2 m/s koşmaya devam ediyor (yerinde koşu), kalkışta gövde 3–5 m/s giderken bacaklar
            // 1–2 m/s adımlıyor ya da hâlâ boşta/servis pozunda (kayma). Ölçüm: bende ayak işi karelerinin %85–95'i > 0,3 m/s
            // kaymalı. Şimdi faz = bu karede kat edilen yol / adım boyu (vAn: anlık hız; süzgeç yok, 30 ms'lik süzgeç bile
            // ivmede 0,5 m/s kaydırıyordu; RunMe/MoveAcc ivme sınırlı olduğu için hız zaten pürüzsüz, sıçramaya karşı
            // ışınlanma eşiği ve AYAK_TUR_MAX). Yürüme kararı da vAn'dan (kalkışta adım hemen başlar, duruşta ayak hemen
            // durur). Yön klibi ve gövde eğimi yine yumuşatılmış hızdan (svx/svy): yön titremesini kesen o.
            // 2026-10-27: yol klibin eksenine düşen İŞARETLİ bileşendir (yukarıdaki not 2): ters gidişte faz geri sarar.
            q.vAn = Hyp(rx, ry);
            // Duruş beklemesi (2026-11-05, yasin: "geçişler robotik ve kaotik olmamalı"): yön değiştirirken hız sıfırdan geçer;
            // eşik anlık hızla okununca ayak işi 1–3 karelik boşta pozuna düşüp geri geliyordu (AnimOlc: fwd↔idle maç başına ~5).
            // Gerçek oyuncu yön değiştirirken durmaz, ağırlığını aktarır: yürüme hız YURU_CIK altında YURU_BEKLE sn kalınca biter.
            if (q.yuru && q.vAn <= YURU_CIK) q.yuruAltT += dt; else q.yuruAltT = 0;
            q.yuru = q.yuru ? q.yuruAltT < YURU_BEKLE : q.vAn > YURU_GIR;
            float ayan = (isMe ? rx : -rx) * q.el, aileri = isMe ? -ry : ry;   // anlık hız, kendi çerçevede (ileri = fileye)
            bool donuyor;
            // Gövde ve bacak dönüşü (yukarıdaki not): hedef sektörden ve hızdan; dururken 0.
            {
                float fwdv = isMe ? -q.svy : q.svy, side = (isMe ? q.svx : -q.svx) * q.el;
                // Hazırlıkta koşu sürüyorsa üst beden fileye döner (vuruş klipleri fileye bakarak çizildi; hazırlık pozu kendi yan
                // duruşunu taşır: S_PREP göğüs 62°), bacaklar gidişte kalır: alt beden katmanı bacakları ayak işinden sürer ve
                // gövdeyle birlikte sıfırlanınca hazırlık karelerinde ayak yeniden kayıyordu (ölçüm: dönmemiş geri çekilme
                // karelerinin %55'i hazırlıktaydı). Gövdenin dönüşü temasa kalan süreyle söner (DON_TEMAS1'de tam, DON_TEMAS0'da 0;
                // süre bilinmiyorsa (yakın top) hazırlıkta 0); bacaklar gövdeden en çok DON_KALCA ayrılır (kalça–omuz ayrışması).
                float k = q.sw > 0 || q.svAnim != null ? 0 : q.prepA > .08f && q.prepClip != null ? (float.IsNaN(q.prepT) ? 0 : Smooth((q.prepT - DON_TEMAS0) / (DON_TEMAS1 - DON_TEMAS0))) : 1;
                float hedef = 0;
                if (q.yuru && sp > .05f)
                {
                    float th = (float)(Math.Atan2(side, fwdv) * 180 / Math.PI);
                    hedef = DonusHedef(q, th) * Smooth((q.vAn - DON_V0) / (DON_V1 - DON_V0));   // anlık hızla: kalkışta süzgeç 1–1,5 m/s geride, ilk adım dönmeden atılıyordu
                }
                else if (!q.yuru) q.donSektor = 0;
                float e = 1 - (float)Math.Exp(-dt * DON_HIZ), dm = DON_AZAMI * dt;
                q.donus += Math.Max(-dm, Math.Min(dm, (Math.Min(90, hedef) * k + q.servisDon - q.donus) * e));
                q.donusAyak += Math.Max(-dm, Math.Min(dm, (hedef + (q.yuru ? 0 : q.servisDon) - q.donusAyak) * e));
                q.donusAyak = Math.Max(q.donus - DON_KALCA, Math.Min(q.donus + DON_KALCA, q.donusAyak));
                donuyor = Math.Abs(hedef - q.donusAyak) > 10;
            }
            if (q.yuru)
            {
                // 2026-10-27 birleşik: adım boyu oyuncunun kendi modelinden (ekran/model, q.adimBoy), faz işaretli eksen hızıyla (ekran/kosu)
                float boy; if (q.ayakKlip == null || !((q.adimBoy != null && q.adimBoy.TryGetValue(q.ayakKlip, out boy)) || ADIM_BOY.TryGetValue(q.ayakKlip, out boy))) boy = 1.5f;
                float gy, gi; GovdeCerceve(ayan, aileri, q.donusAyak, out gy, out gi);
                float ey, ei; KlipEkseni(q.ayakKlip, out ey, out ei);
                float yol = q.ayakKlip == null ? q.vAn : gy * ey + gi * ei;   // klip eksenine düşen işaretli hız
                float turMax = float.IsNaN(q.ayakTurMax) ? AYAK_TUR_MAX : q.ayakTurMax;
                float tur = Math.Max(-turMax, Math.Min(turMax, yol / boy));
                q.runPh = q.runPh + tur * dt; q.runPh -= (float)Math.Floor(q.runPh);
                float fwdv = isMe ? -q.svy : q.svy, side = (isMe ? q.svx : -q.svx) * q.el;   // oyuncunun kendi bakışında: ileri = fileye
                float sy, si; GovdeCerceve(side, fwdv, q.donusAyak, out sy, out si);   // bacakların baktığı yöne göre
                string aday = YonKlibi(sy, si);
                // Ters dönüş: anlık hız şimdiki klibin eksenine karşıysa (ve TERS_V'den hızlıysa) yön klibi anlık hızdan ve
                // beklemesiz. Daha yavaşta faz geri sarar, klip kalır: tabanda yerinde ileri-geri kıpırdanmada (YURU_GIR'de)
                // back_r↔fwd titremesi maç başına ~7 artıyordu (AnimOlc).
                bool ters = q.ayakKlip != null && yol < -.3f * q.vAn && q.vAn > TERS_V;
                if (ters) aday = YonKlibi(gy, gi);
                if (q.ustGeri && q.donSektor > 0 && (aday == "back_l" || aday == "back_r")) aday = sy > .45f * Math.Abs(si) ? "chasse_r" : "back_r";   // baş üstüne geri gidişte ilk ve son adım da raket tarafında
                bool kosu = q.ayakKlip == "run", kros = q.ayakKlip == "kros_r" || q.ayakKlip == "kros_l", geri = q.ayakKlip == "geri_r" || q.ayakKlip == "geri_l";
                // Geri çekilme (2026-11-05, yasin: "geri geri koşarken sporun doğasına uygun değil"): gövde yan çizgiye dönmüş ve
                // gidiş arka çizgiye doğruysa (kendi çerçevede gidiş açısı ≳ 115°, histerezisle ≳ 105°'de kalır) yan klip
                // chassé/kros yerine geri_* olur: ayaklar çaprazlanmadan uzun chassé sıçraması, raket overhead hazırlığında. Eskiden
                // hızlı geri çekilme kros'tu: kros'un kendi leğen dönüşü (50°) gövdenin 90°'sine binip leğeni fileden ~140°
                // çeviriyordu (sırtı dönük çapraz koşu). Saf yan (fileye bakan chassé) ve öne çapraz değişmez.
                bool geriYon = q.donSektor != 0 && fwdv < -(geri ? GERI_CIK : GERI_GIR) * sp && q.vAn > DON_V0;
                // Hız bandı anlık hızla (2026-10-27): süzgeçli hız kalkışta 1–1,5 m/s geride kalıyor, 4 m/s'de chassé (0,99 m)
                // döngü tavanına (3,6/sn) dayanıp kayıyordu. Anlık hız ivme sınırlı ve pürüzsüz; histerezis yine bantta.
                if ((aday == "chasse_r" || aday == "chasse_l") && geriYon && HasClip("geri_r")) aday = aday == "chasse_r" ? "geri_r" : "geri_l";
                else if (aday == "fwd" && q.vAn > (kosu ? KOSU_CIK : KOSU_GIR) && HasClip("run")) aday = "run";
                // Servis takibinde kros yok (2026-12-28, yasin: "benim oyuncumun kısa servis animasyonunda bir sorun var, rakibinkinde görmedim"):
                // servisten sonra tabana dönen oyuncu rakipten hızlı kalkar (3+ m/s'ye 0,15 sn), takip bitmeden kros'a geçiyordu; kros leğeni 50°
                // çevirir, üst beden servis klibinde olduğundan gövde ve raket sola savruluyordu. Takip chassé ile biter, kros sonra gelir.
                else if ((aday == "chasse_r" || aday == "chasse_l") && q.vAn > (kros ? KROS_CIK : KROS_GIR) && !(q.sw > 0 && q.clip != null && q.clip.StartsWith("serve", StringComparison.Ordinal)) && HasClip("kros_r")) aday = aday == "chasse_r" ? "kros_r" : "kros_l";
                if (q.ayakKlip == null) q.ayakKlip = aday;
                // Aynı yönün hız bandı değişimi (fwd↔run, chassé↔kros) beklemesiz: faz sürer, histerezis titremeyi zaten keser;
                // 180 ms bekleme yavaşlarken kros'u 1,5 m/s'ye kadar (0,9 döngü/sn) uzatıyordu.
                // Dönüş sürerken (hedefe > 10°) de beklemesiz: gövde dönerken eski eksende kalan klip ayağı yana sürüklüyordu
                // (180 ms × 5 m/s ≈ 0,9 m). Tam dönüşte gidiş klip eksenine hizalı olduğundan yön titremesi zaten yok.
                // Ters ve dönüş geçişi en az AYAK_KALIS sn sonra (2026-10-28): eşikler kare başı hızla okunduğundan 120 Hz'de
                // fwd↔back_r/back_l 0,08 sn içinde gidip geliyordu (Titre ölçümü: geri dönüş 60 Hz'de 63, 120 Hz'de 142; adım
                // "kekelemesi"). Bekleme saniyeyle, kare hızından bağımsız; aynı ailenin hız bandı değişimi histerezisle zaten kesilir.
                // 0,05 sn: geri dönüş 60/120 Hz 42/40; kayma ve yan dönük geri çekilme değişmedi. 0,1 sn kaymayı 0,23 → 0,27 m/s
                // ve fileye bakarak geri geri yürümeyi %2 → %6 artırıyordu (dönüş gecikiyor).
                q.ayakSure += dt;
                if (aday != q.ayakKlip && (Aile(aday) == Aile(q.ayakKlip) || (ters || donuyor) && q.ayakSure >= AYAK_KALIS)) { q.ayakKlip = aday; q.adayT = 0; q.ayakSure = 0; }
                if (aday != q.ayakKlip) { q.adayT = (q.adayAd == aday ? q.adayT : 0) + dt; q.adayAd = aday; if (q.adayT > .18f) { q.ayakKlip = aday; q.adayT = 0; q.ayakSure = 0; } } else q.adayT = 0;
            }
            else { q.ayakKlip = null; q.runPh = 0; q.ayakSure = 0; }
        }

        public const float AYAK_KALIS = .05f;   // sn: ters/dönüş geçişinden önce şimdiki ayak klibinde en az kalış
        static string Aile(string c) { return c == "run" ? "fwd" : c == "kros_r" || c == "geri_r" ? "chasse_r" : c == "kros_l" || c == "geri_l" ? "chasse_l" : c; }

        // Hazırlık pozu: top yaklaşırken kol geri alınır; poz, vuruş anındaki sınıflamanın aynısıyla seçilir (temasta poz sıçramaz).
        // Drive ve blok kendi hazırlığıyla (ce47f5c): eskiden alçak vuruş klibinden gelip raket yere iniyordu.
        // Alçak vuruşun klibi vuruş türünden (Hit ile aynı kural): rakipte türü önceden bildiğimizden hazırlık temasla aynı klipte
        // (2026-11-05, AnimOlc: rakipte low→net temas uyumsuzluğu maç başına ~3, poz temasta sıçrıyordu).
        static bool SmacaKarsi(Shuttle g) { return g != null && (g.vurus == "smash" || g.vurus == "jump" || g.vurus == "kill"); }   // rakibin smaca file önü dönüşü blok (StartFlight vk)
        static string AlcakKlip(string type) { return type == "block" ? "block" : type == "drop" && HasClip("net") ? "net" : "low"; }
        void Prep(Athlete o, string who, float dt)
        {
            float tg = 0; var I = icpt; o.prepT = float.NaN; string eskiKlip = o.prepA > .08f ? o.prepClip : null;
            if (s != null && !s.dead && s.from != who && I != null && I.who == who && I.t - s.t < .7f)
            {
                tg = 1; o.prepT = I.t - s.t; o.prepShot = I.lunge ? "lunge" : ShotClass(who == "op" ? (I.opType ?? "") : "", I.z, I.y);
                o.prepHand = PrepEl(o, who, I.x, I.z, I);
                string pk = o.prepShot == "over" ? (who == "op" && I.opType == "smash" && o.prepHand != "back" ? "jump" : who == "op" && I.opType == "drop" && HasClip("drop") ? "drop" : "clear") : o.prepShot == "low" && who == "op" ? AlcakKlip(I.opType == "drop" && SmacaKarsi(s) ? "block" : I.opType) : o.prepShot;
                bool plan = PlanVar(o, who, I); float vx = o.x, vy = o.y; if (plan) TemasYeri(o, who, I, out vx, out vy);
                string gosEl = !plan && who == "me" && o.prepShot == "over" ? VarisEli(o, I, out vx, out vy) : o.prepHand;
                o.prepClip = GosterKlip(pk, PlanRthKlip(ClipHand(pk, gosEl, o, eskiKlip), o, who, I, plan), o.prepShot, o, (I.x - vx) * YanK(o, who), (I.y - vy) * (who == "me" ? 1 : -1), I.z, s, eskiKlip);
            }
            else if (s == null && server == who && !matchDone) { tg = .6f; o.prepShot = "low"; o.prepClip = "serve"; }   // servisçi topu elinde tutar (maç bittiyse servis yok: sevinç servis duruşunun üstünde oynuyordu, r559)
            if (who == "me" && s != null && !s.dead && s.from == "op")
            {
                Reach ri; bool has = ReachInfo(out ri), yakin = s.y > Court.NET && Hyp(s.x - o.x, s.y - o.y) < 2.6f;
                if (has || yakin)
                {
                    tg = 1; o.prepShot = has && ri.lunge ? "lunge" : ShotClass(s.type == "smash" && s.z <= .8f ? "block" : "", s.z, s.y);
                    if (o.prepShot == "low" && s.type == "smash") o.prepShot = "block";
                    o.prepHand = PrepEl(o, "me", s.x, s.z, I);
                    {   // 2026-12-14: RTH hazırlığı da (eskiden temasta rth'ye sıçrıyordu). 2026-12-26: top erişimdeyse gerçek yeri, değilse HAZIR_ONCE sn sonrası.
                        string pk = o.prepShot == "over" ? (energy >= 1 && o.prepHand != "back" ? "jump" : "clear") : o.prepShot, pc = ClipHand(pk, !has && o.prepShot == "over" && I != null && I.who == "me" && I.overhead && !PlanVar(o, "me", I) ? VarisEli(o, I, out _, out _) : o.prepHand, o, eskiKlip);
                        bool plan = PlanVar(o, "me", I); pc = plan ? PlanRthKlip(pc, o, "me", I, true) : RthKlip(pc, o, "me", s.x, s.y, s.z);
                        float once = has ? 0 : HAZIR_ONCE, vx = o.x + o.svx * once, vy = o.y + o.svy * once, tx = s.x + s.vx * once, ty = s.y + s.vy * once;   // top yakında: birazdan vurulacağı yer
                        if (plan && !has && o.prepShot == "over") { TemasYeri(o, "me", I, out vx, out vy); tx = I.x; ty = I.y; }   // baş üstü topta koşu daha sürüyor: planın varacağı yer (baş arkası ↔ clear gidip gelmesin)
                        o.prepClip = GosterKlip(pk, pc, o.prepShot, o, (tx - vx) * YanK(o, "me"), ty - vy, s.z, s, eskiKlip);
                    }
                }
            }
            // Online rakibin hazırlığı (2026-12-10, yasin: "online oynarken animasyonlar offline oynandığından farklı akışkanlıkta"):
            // online'da rakibin kesişme planı yok (icpt = null, karşı telefon oynar), figür hazırlıksız koşuyor ve vuruş paketi
            // gelince salınım doğrudan temas karesinden başlıyordu (geri salınım yok). Top rakibin yarısında ve ona yakınken (bendeki
            // "yakin" kuralıyla aynı 2,6 m) topun o anki yüksekliğinden hazırlık pozu kurulur; temas klibi paketten gelir. Yalnız görünüm.
            if (uzak != null && who == "op" && s != null && !s.dead && s.from == "me" && s.y < Court.NET && Hyp(s.x - o.x, s.y - o.y) < 2.6f)
            {
                tg = 1; o.prepShot = ShotClass("", s.z, s.y); o.prepHand = HandOf(o, "op", s.x, s.z);
                string pk = o.prepShot == "over" ? "clear" : o.prepShot == "low" ? AlcakKlip(null) : o.prepShot;
                o.prepClip = GosterKlip(pk, RthKlip(ClipHand(pk, o.prepHand, o, eskiKlip), o, who, s.x, s.y, s.z), o.prepShot, o, (s.x - o.x) * YanK(o, who), Arkada(o, who, s.y), s.z, s, eskiKlip);
            }
            // İmza hazırlığı (Core/Imza): rakip imza pozunu tutar (yıldırımda sıçrama, tülde file bileği, mermide eğik drive,
            // gölge flick'te drop duruşu: aldatma budur); duvar blokta top karşıdayken blok duruşu.
            if (who == "op" && I != null && I.who == "op" && I.imza != null && s != null && !s.dead && s.from != who && I.t - s.t < .7f)
            { o.prepClip = ClipHand(ImzaKlip(I.imza), o.prepHand ?? "fore"); if (I.imza == "yildirim" && o.prepHand == "back") o.prepClip = ClipHand("smash", "back"); }
            if (who == "op" && o.imzaT > 0 && o.imzaId == "duvarblok") { tg = 1; o.prepShot = "drive"; o.prepClip = "block"; o.prepHand = "fore"; o.prepT = float.NaN; }
            // Hazırlık pozu kalışı (2026-11-05, yasin: "aksiyonlar arası geçişler robotik ve kaotik olmamalı"): sınıf topun o anki
            // yüksekliğinden her karede yeniden okunuyor; top sınırdan geçerken poz drive↔hamle↔kill, clear↔jump arasında gidip
            // geliyordu (AnimOlc: bende temas başına 0,76 hazırlık değişimi). Gerçek oyuncu raketini bir kez hazırlar, son anda
            // bileğiyle ayarlar. Yeni poz PREP_KALIS sn aynı kalırsa geçer; yalnız görünüm (prepShot/prepHand, yani vuruş türü ve
            // "gösterilen hazırlık kazanır" kuralı değişmez). Temastan PREP_SON sn öncesinde bekleme yok: temas pozu hazırlıkla
            // aynı klipten gelsin (ileri salınım klibin içinden akar).
            if (eskiKlip != null && tg > 0 && o.prepClip != null && o.prepClip != eskiKlip && !(o.prepT < PREP_SON))
            {
                o.prepAdayT = o.prepAdayAd == o.prepClip ? o.prepAdayT + dt : dt; o.prepAdayAd = o.prepClip;
                if (o.prepAdayT < PREP_KALIS) o.prepClip = eskiKlip; else o.prepAdayT = 0;
            }
            else { o.prepAdayT = 0; o.prepAdayAd = null; }
            // Sıçrayarak smaç hazırlığında kalkış (2026-10-26 gece): rakipteki gibi tahmini temastan SALINIM_JUMP önce; tepe temasta.
            // Yalnız görünüm (me.jump'ı oyun kuralı okumaz). Oyuncu sonra yavaş kaydırırsa (clear/drop) temas havada olur ve klip
            // sıçrama klibidir (StartFlight: h.jump > 0); kaydırmazsa figür sıçrayıp iner.
            if (who == "me" && o.prepClip == "jump" && tg > 0 && !float.IsNaN(o.prepT) && o.prepT > 0 && o.prepT < SALINIM_JUMP && !(o.jump > 0) && o.sw <= 0)
                o.jump = 1 - (SALINIM_JUMP - o.prepT) * JUMP_HIZ;
            // rakipte geri salınım sakin akar (~0,4 sn); bizde vuruş penceresi kısa, eski hız kalır. Bırakış hızlı.
            o.prepA += (tg - o.prepA) * Math.Min(1, dt * (tg > 0 && who == "op" ? 4.5f : 9));
        }


        // Vuruş anı ağır çekimi (2026-10-26, yasin onayı; inceleme 2026-10-25): hız tek karede düşüp kalkınca her dönüş
        // "ağır, yapışkan" hissettiriyor ve smacın hızını öldürüyordu. Hız pencere açılınca PENCERE_IN sn'de iner, kapanınca
        // PENCERE_OUT sn'de çıkar (gerçek zamanla, doğrusal). Taban hafifledi: Kolay .3 → .45, Usta .45 → .6; Odak bandı
        // (GS.yavas) aynı oranla çarpar. Ağır çekim tamamen kalkmaz: telefonda kaydırmaya yetişmek için gerekli.
        // Hareketi azalt artık burada yok (eskiden .7 sabitti): erişilebilirlik ayarı zorluğu değiştirmez, oyuncuyu daha
        // hızlı oyuna sokuyordu; azaltma yalnız sarsıntı/yakınlaşma/parçacıkta. Maç sayısı ve "Kıl payı" ağır çekimi (slow)
        // bundan ayrıdır, değişmedi.
        // 2026-10-27 (fizik turu; ölçüm BotMac Pencereler/FizikOlcumleri): yumuşak giriş/çıkışın iki yan etkisi vardı.
        //  1) Giriş rampası pencerenin İÇİNDE oynuyordu: top erişime girdiğinde hız hâlâ 1'di ve rampa boyunca ~0,09 sn oyun
        //     zamanı tabanın üstünde aktı. Erişimde 0,2 sn (oyun zamanı) kalan bir top Kolay'da .45 tabanla gerçek zamanda
        //     0,44 sn kalmalıyken 0,37 sn kalıyordu (eski .3 anlık: 0,67 sn); kaydırmaya ayrılan süre %16 kısaydı. Şimdi rampa
        //     top erişime girmeden başlar (PencereYakin): top rampanın tükettiği oyun zamanı (PencereOn) içinde erişime
        //     girecekse hız inmeye başlar, pencere açıldığında taban tamdır. Parlama/su altı sesi yine HitWindow'da.
        //  2) Çıkış rampası benim vuruşumdan sonra da 0,15 sn sürüyordu, yani topun en hızlı anında: tüy topun hızı mesafeyle
        //     üstel düşer, her ~3,2 m'de yarılanır (Cohen, Darbois Texier, Quéré, Clanet 2015 "The physics of badminton",
        //     New J. Phys. 17 063001; arastirma/vurus_biyomekanigi.md §12). 52 m/s smaç ilk 0,1 sn'de ekranda 3,5 m yerine
        //     2,5 m gidiyordu (%29 yavaş görünüyordu). Vuruşla kapanan pencere PENCERE_VURUS_OUT'ta çıkar (3 kare; tek karelik
        //     sıçrama değil), vuruşsuz kapanan pencere (top geçti, yere düştü) eskisi gibi PENCERE_OUT.
        public const float PENCERE_KOLAY = .45f, PENCERE_USTA = .6f, PENCERE_IN = .12f, PENCERE_OUT = .15f, PENCERE_VURUS_OUT = .05f;
        public float pencereK = 1;   // şu anki vuruş penceresi zaman çarpanı (1 = gerçek hız)
        bool pencereVurus;           // pencere benim vuruşumla kapandı: hızlı çıkış
        // Ustalık tavanı (stüdyo incelemesi 2026-11-05, oyun tasarımı 5; yasin "hepsini ekle"): Usta yolunda her basamak pencereyi
        // biraz daha gerçek hıza yaklaştırır (taban .6 → en çok .85, basamak başı .02). Kolay, kariyer ve antrenman değişmez.
        public const float PENCERE_USTA_ADIM = .02f, PENCERE_USTA_TAVAN = .85f;
        public float PencereTaban() { float b = KE ? PENCERE_KOLAY : PENCERE_USTA; if (!KE && stil.usta > 0) b = Math.Min(PENCERE_USTA_TAVAN, b + stil.usta * PENCERE_USTA_ADIM); return b * GS.yavas; }
        // Giriş rampasının tükettiği oyun zamanı: hız 1'den tabana doğrusal iner, ortalama (1 + taban) / 2.
        public float PencereOn() { return PENCERE_IN * (1 + Math.Min(1, PencereTaban())) / 2; }
        public float PencereAdim(float dt, bool pencere)
        {
            float taban = Math.Min(1, PencereTaban()), hedef = pencere ? taban : 1, aralik = Math.Max(1e-4f, 1 - taban);
            if (pencere) pencereVurus = false;
            if (pencereK > hedef) pencereK = Math.Max(hedef, pencereK - aralik * dt / PENCERE_IN);
            else if (pencereK < hedef) pencereK = Math.Min(hedef, pencereK + aralik * dt / (pencereVurus ? PENCERE_VURUS_OUT : PENCERE_OUT));
            if (pencereK >= 1) pencereVurus = false;
            return pencereK;
        }
        // Pencere açık ya da top PencereOn içinde erişime girecek: top canlı uçuşun adımıyla (kd dahil), oyuncu o anki hızıyla
        // ilerletilir (Kolay'da oyuncu topa koşar; yalnız top ilerletilince açılışların ~%30'unda rampa yarımdı).
        public bool PencereYakin()
        {
            Reach R; if (ReachInfo(out R)) return true;
            if (s == null || s.dead || s.from != "op" || s.agda || s.netHit || between) return false;
            float on = PencereOn(), sp = s.Speed + Hyp(me.vx, me.vy), uzak = Hyp(s.x - me.x, s.y - me.y) - (KE ? 2.2f : 1.75f) * GS.uzanma;
            if (uzak > sp * on + .05f) return false;   // bu sürede erişime varamaz: tahmine gerek yok
            float x = s.x, y = s.y, z = s.z, vx = s.vx, vy = s.vy, vz = s.vz;
            for (float t = 0; t < on + .02f; t += Shuttle.DT)   // +20 ms: rampa kare adımıyla iner, bir kare geç biter
            {
                Shuttle.Step(ref x, ref y, ref z, ref vx, ref vy, ref vz, s.kd, Shuttle.DT);
                if (z <= 0) return false;
                if (Erisim(x, y, z, me.x + me.vx * (t + Shuttle.DT), me.y + me.vy * (t + Shuttle.DT), out R)) return true;
            }
            return false;
        }

        // Ayak işi karenin SONUNDA, gövde bu karede yürüdükten sonra (2026-10-26 gece, AnimOlc): eskiden başta ölçülüyordu;
        // faz bir kare geriden geliyor, 14–18 m/s² ivmede ayak ~0,3 m/s kayıyordu. Vuruş donması (freeze, smaç/mükemmel
        // 60–160 ms) boyunca ayak işi ve split sayacı da durur: gövde kıpırdamadığı için anlık hız 0 çıkıp figür donmanın
        // ortasında boşta pozuna geçerdi, split donmada bitip ayak işine atlıyordu; poz donmayla birlikte donar. Yalnız
        // görünüm: AyakIsi'nin ve splitT'nin yazdığı alanları oyun kuralı okumaz.
        public void Update(float dt)
        {
            bool donuk = freeze > 0;
            Adim(dt);
            // 2026-10-27 performans turu 2: foreach (new[] { me, op }) her karede iki dizi ayırıyordu (karede 96 B, 120 Hz'de ~11 KB/sn;
            // mono ölçümü scratchpad AyirmaOlc). Sıra aynı (önce ben, sonra rakip): davranış birebir.
            if (!donuk) for (int i = 0; i < 2; i++) { var q = i == 0 ? me : op; q.ustGeri = UstGeri(q, i == 0 ? "me" : "op"); AyakIsi(q, dt, q == me); q.splitT = Math.Max(0, q.splitT - dt); if (q.splitT <= 0) q.splitCik = 0; }
        }
        void Adim(float dt)
        {
            realClock += dt;
            if (dt > 0) { if (!float.IsNaN(op.px)) { op.vx = (op.x - op.px) / dt; op.vy = (op.y - op.py) / dt; } op.px = op.x; op.py = op.y; }
            // Pencere çarpanı donmadan önce ilerler (2026-10-27): smaç/tam orta donması (hit-stop) sırasında vuruşla kapanan
            // pencerenin çıkışı biter, top donmadan gerçek hızında çıkar; eskiden çıkış donmadan sonra başlıyordu.
            float pk = PencereAdim(dt, PencereYakin());
            if (uzak != null) { pk = 1; freeze = 0; if (!matchDone) { slow = 1; slowT = 0; } }   // online: yerel saat bükülmez (Core/Uzak başı); maç bittiyse kazananın ağır çekimi kalır
            if (freeze > 0) { freeze -= dt; return; }
            if (ogr != null && OgrDurdur(dt)) return;   // antrenman: top vuruş yerine gelince oyun durur, parmak hareketi gösterilir
            if (slowT > 0) { slowT -= dt; if (slowT <= 0) slow = 1; }
            float d = dt * slow * pk;
            if (hakemT > 0) hakemT -= dt;
            if (sjYon == null) sjYon = server;
            if (sjYon != server && !(hakemT > hakemT0 * 1.1f / 1.4f)) { sjT += dt; if (sjT >= .5f || reduce) { sjYon = server; sjT = 0; } }   // servis hakemi yeni servisçiye ~0,3 sn sonra döner
            if (!over)
            {
                bool dinlen = s == null || between;
                me.nefes = Math.Min(1, me.nefes + dt * (dinlen ? .14f : .03f)); op.nefes = Math.Min(1, op.nefes + dt * (dinlen ? .14f : .015f));   // ralli içi dolum yarı
                if (OP_KOSU_YORAR && !dinlen && !float.IsNaN(opRunX)) { float m = Hyp(op.x - opRunX, op.y - opRunY), geri = Math.Max(0, opRunY - op.y); OpYor(.045f * m + .045f * geri * (stil.geriK - 1)); }
                opRunX = op.x; opRunY = op.y;
            }
            net.Advance(d);
            if (over) return;
            if (between) { betweenT -= dt; if (betweenT <= 0) { if (matchDone) { over = true; Emit(Ev.MatchEnd, sc[0] > sc[1] ? "me" : "op"); return; } string msg = serveMsg; SetupServe(); serveMsg = msg; } }
            OgrTick(dt);
            clock += d; me.dive = Math.Max(0, me.dive - d * 1.5f); me.jump = Math.Max(0, me.jump - d * JUMP_HIZ); op.jump = Math.Max(0, op.jump - d * JUMP_HIZ);
            IdleIlerle(me, d); IdleIlerle(op, d);
            me.sw = Math.Max(0, me.sw - d * me.swHiz); op.sw = Math.Max(0, op.sw - d * op.swHiz); me.hop = Math.Max(0, me.hop - d * 5); op.dive = Math.Max(0, op.dive - d * 1.5f);
            for (int oi = 0; oi < 2; oi++) { var o = oi == 0 ? me : op; if (o.svAnim != null) { o.svAnim.t += d; if (o.svAnim.t >= o.svAnim.d) { o.svAnim = null; var f = svPending; svPending = null; if (f != null) f(); } } }   // ayırmasız (yukarıdaki not)
            if (wait > 0) { wait -= d; if (wait <= 0 && server == "op" && s == null && !between && svPending == null) { wait = 0; if (uzak == null) OpServe(); } }
            if (uzak != null) { UzakTick(d); if (UzakServisSaati(dt)) return; }
            if (s != null) { if (me.sw <= 0) me.servisHedef = 0; if (op.sw <= 0) op.servisHedef = 0; }   // servis çıktı: gövde fileye döner
            RunMe(d); Prep(me, "me", dt); Prep(op, "op", dt);
            if (s == null) return;
            if (s.dead) { s.yerT += d; return; }   // yerdeki top: sekme + devrilme süresi (Shuttle.YerPoz)
            float rem = d + (uzak != null ? UzakIleriAl() : 0);
            while (rem > 1e-6f)
            {
                float h = Math.Min(Shuttle.DT, rem); float py = s.y; rem -= h; s.t += h;
                if (s.agda) { AgAdim(h); if (s.agda) continue; }   // ağa gömülü: konumu ağ belirler
                if (s.netHit) { s.vy *= (float)Math.Exp(-4 * h); s.vx *= (float)Math.Exp(-4 * h); }
                s.Step(h); SpinTitre(s, h); if (s.z > s.zTepe) s.zTepe = s.z;   // SpinTitre: spin file'ın mikro hareketi (Core/FileVurus)
                // Fileden dönen top filenin düzlemini yeniden geçemez (2026-10-26, iç içe geçme yok): vuranın tarafında, ağa yaslı
                // iner; ağın alt kenarının altına inince serbest.
                // 2026-10-27: düzlem değil ağın görünen yüzeyi (ağ topu bıraktığında henüz geri dönmemiş olabilir; geri dönerken
                // topu vuranın tarafına iter).
                if (s.netHit && !s.altindan && s.z > Court.NetLimit(s.x) - Court.AG_DERIN - .05f)
                { float yuz = Court.NET + net.Gorunen(s.x, s.z); if ((s.y - yuz) * s.agYan < Court.TOP_PAY) { s.y = yuz + s.agYan * Court.TOP_PAY; if (s.vy * s.agYan < 0) s.vy = -s.vy * .2f; } }
                if (!s.netDone && (py > Court.NET) != (s.y > Court.NET))
                {
                    s.netDone = true; float lim = Court.NetLimit(s.x); s.gecPay = s.z - lim;
                    if (s.netPred != null ? !s.netPred.ok : s.z <= lim)
                    {
                        // File teması (2026-10-26, yasin "file kritik, bant daha sert kısım, file ise oynak; fileye düştüğünde oyun
                        // animasyonla ilerlemeli"). Geçiş adımında top düzlemi bir adımlık yol kadar (smaçta ~20 cm) aşmış olur;
                        // eskiden orada kalıp ağın içinden görünüyordu. Şimdi çarpılan parçaya göre:
                        //  - bandın üst 3 cm'i + hızlı top: kordondan karşıya yuvarlanır (oyunda kalır, BWF servis dahil), bant titrer;
                        //  - bant (üst 75 mm, gergin kordon): sert ve kısa seker, hızın çoğu ölür, top vuranın tarafına düşer;
                        //  - ağ: top ağa gömülür, ağ şişer (görünen sapma topun ittiği kadar, smaçta ~30 cm, dropta ~6 cm), top
                        //    yavaşlar ve ağ boyunca biraz kayar, yavaş top kısa bir an asılı kalır, sonra ağ onu vuranın tarafına
                        //    bırakır; ağ dalgası serbestçe sürer, top fileye yaslı yere iner ve yerde sekip yan yatar. Sayı top
                        //    yere değince verilir: düşüş oynar, oyun aniden kesilmez;
                        //  - ağın alt kenarının altı: top altından geçer (hata), ağa dokunmaz.
                        float sp = s.Speed, k = Math.Min(1, sp / 55f), yan = py > Court.NET ? 1 : -1, pen = lim - s.z; s.agYan = yan;
                        if (pen > Court.AG_DERIN) { s.netHit = true; s.altindan = true; s.netK = k; Emit(Ev.Net, s.from, s.type, s.x, Court.NET, s.z, k * .3f); }
                        else if (pen < .03f && Math.Abs(s.vy) > 6)
                        {
                            s.y = Court.NET - yan * Court.TOP_PAY; s.z = lim + .02f; s.vy = -yan * 1.3f; s.vx *= .3f; s.vz = .7f; s.netCord = true; net.Impulse(s.x, lim, sp, true, -yan);
                            Emit(Ev.Cord, s.from, s.type, s.x, Court.NET, s.z, .3f); Say(null, null, s.x, Court.NET, s.z, "File bandı!", 2);   // 2026-11-12 inceleme (#6): görüntü yuvarlanmayı zaten gösteriyor; ralli ortasında iki kelime
                        }
                        else if (pen < Court.BANT)
                        {
                            net.Impulse(s.x, lim, sp, true, -yan); net.Impulse(s.x, lim - Court.BANT, sp * .3f, false, -yan);
                            s.y = Court.NET + yan * Court.TOP_PAY; s.vx *= .35f; s.vy = yan * (.25f + .35f * k); s.vz = Math.Max(0, s.vz * .1f) + .25f * (1 - pen / Court.BANT);
                            s.netHit = true; s.netK = k; Emit(Ev.Net, s.from, s.type, s.x, Court.NET, s.z, k, null, null, true);
                        }
                        else
                        {
                            s.agda = true; s.agT = 0; s.agSure = .07f + .08f * k; s.agAsili = (1 - k) * .12f; s.agMax = .05f + .25f * k;
                            s.y = Court.NET + yan * Court.TOP_PAY; s.vx *= .3f; s.vz = Math.Min(0, s.vz * .2f); s.netHit = true; s.netK = k; net.glow = Math.Max(net.glow, k);
                            Emit(Ev.Net, s.from, s.type, s.x, Court.NET, s.z, k, null, null, false);
                        }
                    }
                    else if (lim - s.z > -.045f && s.z > lim) { net.Impulse(s.x, s.z, s.Speed, true, s.vy > 0 ? 1 : -1); Emit(Ev.Tape, s.from, s.type, s.x, Court.NET, s.z); Say(null, null, s.x, Court.NET, s.z, "Bandı sıyırdı!"); }
                }
                if (s.z <= 0) { s.z = 0; s.inVx = s.vx; s.inVy = s.vy; s.inVz = s.vz; Land(); return; }
            }
            if (uzak != null) return;   // aşağısı rakibin yapay zekâ koşusu; online'da konum paketten (UzakTick)
            var I = icpt;
            ImzaTick(I, d); HileTick(I, d);
            if (s.from == "me")
            {
                if (I != null && I.who == "op" && !I.leave)
                {
                    if (op.fakeUntil > clock) MoveAcc(op, op.fakeX, op.y, 1.6f, d);
                    // Hedef = I.x − taraf (2026-10-27, ekran/kosu): HitSide forehand/backhand noktasını I.x − taraf diye ölçer (dF/dB),
                    // ben de öyle koşarım (RunMe). Burada (HTML'den beri) I.x + taraf yazılıydı: rakibin "forehand" noktası topu
                    // onun soluna koyuyordu (rakibin sağı −x). Ölçüm (VurusOlc 12 maç): rakibin alçak vuruşları bh_low 345 / low 41,
                    // hazırlıkta el değişimi 286; düzeltmeyle low 226 / bh_low 24, el değişimi 92 (PrepEl ile 6). Denge kapısı: Tur 1 Kolay
                    // %83 → %87, Usta %37 → %41 (BotMac; kapı ≥ %70 / ≥ %20).
                    else { float hxo = Clamp(I.x - HitSide(op, "op", I), -.4f, Court.CW + .4f); MoveAcc(op, hxo, HedefY(I, "op"), OpSpd(), d); }   // HedefY: I.y − .3 (eski), geç backhand'de top gövdenin BH_GERI gerisinde
                    // tek sıçrama, tepe temasta (ce47f5c): eskiden temastan önce ve sonra iki zıplama
                    if (I.opType == "smash" && op.prepClip == "jump" && I.t - s.t < SALINIM["jump"] && I.t - s.t > 0 && !(op.jump > 0)) op.jump = 1 - (SALINIM["jump"] - (I.t - s.t)) * JUMP_HIZ;
                    // Varış denetimi (2026-11-14): rakip vuruş anında topa gerçekten yetişmiş olmalı. Eskiden OpHit nerede olursa olsun
                    // I.t'de çalışıyordu: plan yanılırsa (aldatılıp ters çıkış, geri koşu) rakip kolunun boyunu aşan uzaklıktan vururdu.
                    // Oyuncu ise topa fiziksel olarak yetişmek zorunda (Erisim). Yetişemeyen rakip son anda uzanır, top düşer.
                    if (s.t >= I.t)
                    {
                        if (Hyp(op.x - s.x, op.y - s.y) > RAKIP_ERIS) { I.leave = true; gecKalma++; s.yetisemedi = true; return; }
                        OpHit(); return;
                    }
                }
                else if (Dril != null || DersV != null) { if (op.fakeUntil > clock) MoveAcc(op, op.fakeX, op.y, 1.6f, d); }   // görev: antrenör topu oynamaz, aldatılınca ters adım
                else
                {
                    MoveAcc(op, s.landPred.x, s.landPred.y - .4f, 2.2f, d);
                    // File önü kill (2026-10-29): rakip yetişemediği için atlayıp "Kıl payı!" ağır çekimi oynuyordu; kill'de
                    // kıl payı yok, top anında yere çakılır (ağır çekim ve yazı atlanır, sayı yazısı "FİLE ÖNÜ SAYISI").
                    // Yazı "Kıl payı!" idi; maç sonu başlığı ve ıska nedeniyle aynı söz üç anlam taşıyordu (2026-11-11 inceleme #6).
                    // Bu dalda rakip topa vurmaz (plan yok ya da I.leave): balıklama her zaman başarısız uzanıştır, top düşer, sayı oyuncunun.
                    // Yazı eskiden "Kurtardı!" idi ve hemen ardından oyuncunun "SAYI!" yazısı geliyordu: iki çelişen yazı (2026-11-14
                    // inceleme, fikir 22:05 #2; 983fa47 erişim kuralıyla daha sık). Artık rakibin üstünde yazı yok; sayı yazısı "YETİŞEMEDİ"
                    // olur (Land, s.yetisemedi). Balıklama, ses ve ilk seferdeki ağır çekim kalır: oyuncunun yerleştirdiği topun anı.
                    if (op.dive <= 0 && s.vurus != "kill" && !IsOut(s.landPred.x, s.landPred.y, s.serve) && !(s.landPred.net != null && !s.landPred.net.ok) && s.t > s.landPred.t - .25f)
                    { op.dive = 1; op.yat = true; s.yetisemedi = true; Emit(Ev.Kurtaris, "op", null, op.x, op.y); if (!reduce && ++opKurtaris == 1) { slow = .35f; slowT = .3f; } }
                }
            }
            // Ana nokta fileden stil.ev metre (2026-10-26): eskiden y = ev yazılıyordu, yani rakibin dip çizgisinden. "Fileye yakın
            // durur" denen File oyuncusu (ev 2,2) fileden 4,5 m'de en derinde, Duvar (3,6) en önde bekliyordu; üç değer ancak
            // fileden okununca tarifle uyuşur (Mika 2,2 önde, Blaze 3,2, Rocco 3,6 geride; tekler tabanı fileden ~3–3,5 m).
            else MoveAcc(op, Court.MID, Court.NET - OpEv(), 2.0f, d);   // OpEv: Aria'nın uyumu (Core/Imza), diğerlerinde stil.ev
        }

        // Poz seçimi (HTML player()): servis hazırlığı → vuruş takibi → servis duruşu → yorgun → hazırlık (temasa kalan
        // süreyle) → split → badminton ayak işi → bekleyiş. ph: klip içi faz 0..1; karenin ortası (k+.5)/n o kareyi gösterir.
        public void PickClip(Athlete o, bool isMe, out string clip, out float ph)
        {
            float spd = Hyp(o.svx, o.svy), hit; string who = isMe ? "me" : "op";
            if (o.svAnim != null) { clip = o.svAnim.clip; hit = CLIP_HIT.TryGetValue(clip, out hit) ? hit : .5f; ph = hit * Math.Min(.999f, o.svAnim.t / o.svAnim.d); }   // servis: klip başından temasa
            else if (o.sw > 0)
            {
                clip = o.clip ?? "low";
                // Hamleyle gelen alçak vuruş (2026-10-26, tüm beden turu): fileye koşarak gelen oyuncu durup ayakta vurmaz,
                // son adımı hamledir. Karar temasın ilk karesinde bir kez verilir (takipte hız düşer, klip değişmesin);
                // hazırlıkta hamle gösterildiyse sürer. Yalnız görünüm: vuruş türü, süresi ve menzili değişmez.
                if (!o.hamleKilit) { o.hamleKilit = true; o.hamleGor = HAMLE.ContainsKey(clip) && (o.hamleGor || IleriHiz(o, isMe) > HAMLE_GIR); }
                string hm; if (o.hamleGor && HAMLE.TryGetValue(clip, out hm) && HasClip(hm)) clip = hm;
                hit = CLIP_HIT.TryGetValue(clip, out hit) ? hit : .55f; ph = hit + (1 - o.sw) * (1 - hit);
            }
            else if (s == null && !between && server == who && o.svClip != null) { clip = o.svClip; ph = 0; }   // servis duruşu
            // Yorgun pozu (eller dizde) yalnız sayı arasında (2026-11-14 gece, yasin iki ekranla: "Servis anında rakibin duruşunda
            // anormallik var, anatomiye uygun olmalı"): koşul s == null idi, yani servis kurulduktan sonra da sürüyordu; ben servis
            // atarken yorgun rakip çömelmiş, dizleri açık, eller dizde bekliyordu. Gerçekte karşılayan servisçi hazır olunca
            // karşılama duruşuna geçer (sol ayak önde, raket yukarıda, ağırlık ön ayakta). Servis kurulunca (between biter) boşta/
            // karşılama duruşu; nefes sayı arası pozunda ve koşu/isabette görünmeye devam eder.
            else if (!isMe && between && o.nefes < .4f && spd < .4f) { clip = "yorgun"; ph = (clock * .55f) % 1f; }   // nefesi bitmiş rakip sayı arasında eller dizde
            else if (o.prepA > .08f && o.prepClip != null)
            {
                clip = o.prepClip; o.hamleKilit = false;
                // Hamleden çıkış temasa HAMLE_TUT'tan az kala yok (2026-10-27, ekran/kosu): kesişme noktasına varan oyuncu
                // yavaşlayınca hamle hazırlığı son anda ayakta alçak vuruşa dönüyordu (VurusOlc 12 maç: rakipte lunge→low 163,
                // temasların %15'i); temas yine hamleyle (o.sw dalı hamleGor'u sürdürür).
                if (HAMLE.ContainsKey(clip)) { float v = IleriHiz(o, isMe); bool tut = !float.IsNaN(o.prepT) && o.prepT < HAMLE_TUT; o.hamleGor = o.hamleGor ? v > HAMLE_CIK || tut : v > HAMLE_GIR; string hm; if (o.hamleGor && HAMLE.TryGetValue(clip, out hm) && HasClip(hm)) clip = hm; }
                else o.hamleGor = false;
                hit = CLIP_HIT.TryGetValue(clip, out hit) ? hit : .55f; int hold, n;
                if (!PREP_KARE.TryGetValue(clip, out hold) || !CLIP_N.TryGetValue(clip, out n)) ph = hit * .9f * Math.Min(1, o.prepA);
                else
                {
                    int hitF = (int)Math.Floor(hit * n); float sal; if (!SALINIM.TryGetValue(clip, out sal)) sal = SALINIM_V; float f = Math.Min(1, o.prepA) * hold;
                    // Hızlı vuruşta sürekli ileri salınım (2026-12-14, yasin "hızlı vuruş kliplerini sıklaştır"; ölçüm
                    // /mnt/project-files/birdie/hizli_vurus_olcum.md): tam kare kuralı kill/bh_kill/blokta (hitF − 1 = hold) ileri
                    // salınımı hiç göstermiyordu; raket kupa pozunda 0,1 sn durup temas karesinde tek karede ~0,55 m sıçrıyordu
                    // (drive'da tek ara poz). FBX her kareyi pişmiş taşıdığı için poz arası örnekleme Blender'ın kendi hareketi:
                    // üstten olmayan kliplerde faz tutuştan temas fazına (hit, o.sw dalının ilk değeri) sürekli ilerler, temasta
                    // sıçrama kalmaz. Üstten vuruşlar (SALINIM listesi: raket düşüşü) eskisi gibi tam karede. Klip ve boyut aynı.
                    // Hedef temas karesinin hemen önü (hitF − 0,01): temas karesi yine ancak gerçek temasta gelir (BotMac prepEarly), kalan adım < 1 kare.
                    // 2026-12-28 (yasin: "akıcılık, animasyonlarda sıkıcılık, performans konusunda sorun olmaması gerekiyor"): hazırlık ve üstten vuruşun
                    // ileri salınımı tam karelerde duruyordu (46943a8, HTML'in kare kare çizimi); 60 Hz'de kol iki poz arasını tek karede 30–90° atlıyordu
                    // (dakikada ~100 atlama, iki oyuncuda). FBX pozların arasını da pişmiş taşır (poz başına 3 kare): faz artık her yerde sürekli.
                    float p0 = (Math.Min(hold, f) + .5f) / n; ph = p0;
                    if (!float.IsNaN(o.prepT) && o.prepT < sal) ph = p0 + (Math.Max(p0, (hitF - .01f) / n) - p0) * Math.Max(0, Math.Min(1, 1 - o.prepT / sal));
                }
            }
            // Split yalnız yerindeyken (2026-10-26): eşik 1,5 m/s'ydi; split pozu ayakları yerinde tutar, gövde 1,5 m/s'ye kadar
            // kayıyordu (bot ölçümü: split karelerinin rakipte %70'i, bende %44'ü ayak kaymalı). Hareket başlayınca ayak işi klibi.
            // 2026-10-26 (tüm beden turu): havadaki bölüm (klibin ilk %45'i: kalkış, tepe, iniş) hızdan bağımsız oynar; yarıda
            // kesilen hop ayakları havada bırakıp ayak işine sıçratıyordu. İnişten sonra hareket varsa ayak işi.
            // Split'ten çıkış kalıcı (2026-10-26 gece, AnimOlc): hız 0,6 m/s çevresinde gidip gelince split ile ayak işi arasında
            // 0,15 sn içinde geri dönen geçişler (rakipte maç başına ~60) pozu titretiyordu. Çıkılan anın splitT'si tutulur;
            // yeni split (splitT = 0,3) ondan büyük olduğundan yeniden girer.
            else if (o.splitT > 0 && o.splitT > o.splitCik && (o.vAn < .6f || o.splitT > .3f * (1 - SPLIT_HAVA))) { clip = "split"; ph = 1 - o.splitT / .3f; }
            else if (o.yuru && o.ayakKlip != null) { if (o.splitT > 0) o.splitCik = o.splitT; clip = o.ayakKlip; ph = o.runPh; }
            else
            {
                if (o.splitT > 0 && o.splitT <= .3f * (1 - SPLIT_HAVA)) o.splitCik = o.splitT;
                // Servis karşılama duruşu (2026-12-10, yasin: "servis karşılarken sporun doğasına uygun pozisyon almalı bacaklar,
                // bacaklar garip duruyor"): karşılayan eskiden boşta duruşundaydı (ayaklar yan yana, iki diz eşit bükük). Servis
                // kurulup karşı taraf topu atana kadar karsila klibi: sol ayak önde, sağ ayak arkada dışa dönük, raket yukarıda.
                // Klibi olmayan eski FBX'te boşta kalır. Yalnız görünüm; konum ve kural değişmez.
                bool karsilar = s == null && !between && server != who && HasClip("karsila");
                clip = karsilar ? "karsila" : "idle"; ph = (o.idlePh + (isMe ? 0 : .5f)) % 1f;
            }
            if (o.sw <= 0 && !(o.prepA > .08f && o.prepClip != null)) { o.hamleKilit = false; o.hamleGor = false; }
        }
        public const float SPLIT_HAVA = .45f;
        public const float SPLIT_KOSU = 1.5f, PREP_KALIS = .12f, PREP_SON = .1f;
        // Katman ağırlığının yaklaşma hızı (1/sn, üstel). 12 idi (%95'e 250 ms): koşuya kalkışta ağırlık yükselene dek
        // bacaklar vuruş duruşunda kayıyordu (AnimOlc: ayak işi dışı kaymanın yarısı). 25/sn: %95'e 120 ms, tek karede sıçrama yok.
        public const float ALT_HIZ = 25;
        // Alt beden katmanının hedef ağırlığı (PlayerView.AltKatmanKur; 2026-10-26 gece Core'a taşındı ki ölçüm aracı
        // tool/unity_test/AnimOlc ve görünüm aynı kuralı okusun). Vuruş/hazırlık klibinde koşarken leğen ve bacaklar ayak işi
        // klibinden. Bacakları vuruşun kendisi olan kliplerde kapalı, şu istisnalarla:
        //  - hamle (lunge): yaklaşırken (o.sw = 0) açık; son adım ve takip hamle klibinin (2026-10-26);
        //  - servis: temastan sonra (o.sw > 0) açık: servisçi topa bakıp tabana döner, servis duruşu 3–5 m/s kayıyordu;
        //  - sıçrama: yerdeyken (kalkıştan önce, inişten sonra) açık; havada kapalı (bacaklar sıçramanın).
        // Ağırlık anlık hızla (vAn) 0,3 → 0,9 m/s smoothstep: eskiden yumuşatılmış hızla 0,5 → 1,4 idi, kalkışın ilk ~0,2
        // sn'si (gövde 3 m/s'ye çıkarken) bacaklar vuruş duruşunda kayıyordu. Ayak işi fazı yolla ilerlediği için düşük hızda
        // da adım kaymaz (yalnız kısalır).
        public static readonly HashSet<string> BACAK_VURUS = new HashSet<string> { "lunge", "bh_lunge", "jump", "serve", "serve_gec", "serve_bh", "serve_flick", "split", "yorgun" };
        // Klip geçiş süresi (sn; PlayerView.Show ve ölçüm araçları tool/unity_test/GecisOlc, AnimOlc aynı kuralı okur). 2026-11-05,
        // yasin: "animasyonlar akışkan smooth olmalı, geçişler robotik ve kaotik olmamalı, insan ve sporcu anatomisine uygun".
        // Eskiden vuruştan dönüş 0,2, geri kalan her şey 0,08 sn idi (5 kare: ayak işinden boşta duruşa, split'ten adıma bile).
        // İnsan bedeni pozdan poza kütlesiyle geçer; süre geçişin doğasına göre:
        //  - temas (o.sw > 0, hazırlıktan farklı vuruş klibi): 0,06; salınım hızlı, gecikme vuruşu yumuşatır;
        //  - vuruştan hazır duruşa/ayak işine (takip): 0,22; toparlanma adımı, raket önde iner;
        //  - hazırlık pozu değişimi (vuruş klibinden vuruş klibine, temas yok): 0,12; raket yeniden kurulur;
        //  - ayak işi ↔ ayak işi, boşta/split ↔ ayak işi, hazırlığa giriş: 0,1; faz ortak (runPh). Daha uzun olamaz: yön
        //    dönüşünde ayak klibi 0,1 sn içinde art arda değişir (chassé → back → boşta) ve dördüncü poz gelince en eskisi
        //    düşer (GecisOlc: 0,12'de tek karede >%25 düşüş 84 → 350).
        public static float GecisSure(Athlete o, string eski, string yeni)
        {
            if (eski == null) return .08f;
            bool eh = CLIP_HIT.ContainsKey(eski), yh = CLIP_HIT.ContainsKey(yeni);
            if (eh && yh) return o.sw > 0 ? .06f : .12f;
            if (eh) return .22f;
            if (ADIM_BOY.ContainsKey(eski) && ADIM_BOY.ContainsKey(yeni)) return .1f;
            return .1f;
        }
        // Ayak işinden vuruş/hazırlık klibine geçerken alt beden katmanı sıfırdan yükselmez (2026-11-05, AnimOlc): ayak işi
        // klibinde bacaklar zaten tamamen ayak işindeydi; katman 0'dan ALT_HIZ'la yükselirken bacaklar ~0,1 sn hazırlık duruşunda
        // kayıyordu (ayak işi dışı kaymanın ~%85'i "ağırlık yükseliyor"). Ağırlık hedeften başlar, bacaklar adımını sürdürür.
        public static float AltGecis(Athlete o, string eski, string yeni, float altW)
        {
            if (eski == null || !ADIM_BOY.ContainsKey(eski) || !CLIP_HIT.ContainsKey(yeni)) return altW;
            return Math.Max(altW, AltHedef(o, yeni));
        }
        public static float AltHedef(Athlete o, string clip)
        {
            if (!o.yuru || o.ayakKlip == null || !CLIP_HIT.ContainsKey(clip)) return 0;
            if (BACAK_VURUS.Contains(clip))
            {
                bool hamle = clip == "lunge" || clip == "bh_lunge", servis = clip.StartsWith("serve"), sicrama = clip == "jump";
                if (!(hamle && o.sw <= 0 || servis && o.sw > 0 && o.svAnim == null || sicrama && o.jump <= 0)) return 0;
            }
            float u = Math.Max(0, Math.Min(1, (o.vAn - .2f) / .4f)); return u * u * (3 - 2 * u);
        }
        // Hamle görünümü: alçak/file vuruşunun hamleli karşılığı ve fileye doğru hız eşiği (m/s, histerezisli). Bot ölçümü
        // (tool/unity_test, 2026-10-26): fileye koşarak gelen oyuncu temasta 1,5–3 m/s, yerinde vuran < 0,5 m/s.
        public static readonly Dictionary<string, string> HAMLE = new Dictionary<string, string> { {"low","lunge"},{"net","lunge"},{"bh_low","bh_lunge"} };
        public const float HAMLE_GIR = 1.4f, HAMLE_CIK = .8f, HAMLE_TUT = .4f;
        static float IleriHiz(Athlete o, bool isMe) { return isMe ? -o.svy : o.svy; }   // oyuncunun kendi bakışında fileye doğru
        // Boşta duruş nefese bağlı (Ar-Ge 23 Eki animasyon B4): dolu nefeste eski hız (0,8 döngü/sn), nefes azaldıkça
        // %90'a kadar hızlanır; uzun ralliden sonra beden de soluklanır. Faz birikir (saatle çarpılsa nefes değişince
        // poz sıçrardı). Genlik görünümde: PlayerView boşta pozuna yorgun klibini nefesle karıştırır.
        static void IdleIlerle(Athlete o, float d) { o.idlePh = (o.idlePh + d * .8f * (1 + .9f * (1 - o.nefes))) % 1f; }
        // Görünüm için sıçrama yüksekliği oranı (0..1.2): tam sıçrama sin(jump·π), split step hop'u bunun %20'si.
        public static float JumpH(Athlete o) { return JumpH(o, false); }
        // hopsuz: split klibi oynarken gövde kaldırması klipten gelir (karakter.py split: ayaklar ~5 cm); dönüşümün hop'u üstüne
        // eklenince ayaklar 15 cm'ye çıkıyordu (kaynak 3–8 cm). 2026-10-26.
        // Görünen gövde yüksekliğinin yükselme tavanı (m/sn, PlayerView; 2026-10-26 gece). Kaydırma tahmini kalkıştan önce gelirse
        // (ya da tahmin geç kayarsa) sıçrama yayı ortasından başlıyor, gövde tek karede 0,3–0,5 m yukarı ışınlanıyordu (AnimOlc:
        // 12 maçta ~67). Görünüm yükselişi 6 m/sn ile sınırlar: 0,5 m ~85 ms'de, smaç donmasının (80–160 ms) içinde biter. İniş
        // sınırsız (yer çekimi gibi kural eğrisini izler). Kalkış hızı yayın kendisinde ~3 m/sn: normal sıçrama etkilenmez.
        public const float GORSEL_YUKSELIS = 6f;
        public static float JumpH(Athlete o, bool hopsuz) { return (float)(Math.Sin(Math.Min(1, o.jump) * Math.PI) + (hopsuz ? 0 : Math.Sin(o.hop * Math.PI) * .2)); }
    }
}
