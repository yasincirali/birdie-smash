// Vuruş rehberi (2026-12-26, yasin: "How yo play kısmının da grafik ve öğreticiliği üst düzeye çıkmalı ... Her vuruşun nasıl
// yapılacağı eksiksiz şekilde öğrenilebilmeli, antrenman ve ilk oynanış kısımlarını iyileştirelim").
//
// TEK KAYNAK: "Nasıl oynanır" sayfası, Antrenman'daki dersler, ilk açılış ve maç içi koç ipuçları aynı listeyi okur; bir vuruşun adı,
// hareketi ve ne zaman işe yaradığı oyunun her yerinde aynıdır. Eskiden üç ayrı metin vardı (Ogr.OGR_ADIM, antrenman.json, AyarlarEkran
// NASIL) ve oyunun çıkarabildiği vuruşların yarısı hiçbir derste yoktu (atak clear, çapraz drop/smaç, üç file vuruşu, push, backhand,
// aldatmalar, split step).
//
// Gösterim dürüst: her vuruşun parmak yolu (Yol) gerçek kaydırma hızıyla çizilir ve aynı yol oyunun kendi okumasından geçirilir
// (Girdi = GameRoot.SwipeVec + Curved + Aldatma.JestOku). Eski derste hayalet parmak smaçta ~0,36 px/ms ile kayıyordu, smaç eşiği 1,7:
// gösterileni aynen taklit eden oyuncu drop alıyordu. BotMac "Rehberim" kapısı: listedeki HER vuruş, kendi gösterimiyle gerçekten o vuruşu
// çıkarır; ShotPlan'ın, servisin, file vuruşlarının ve aldatmaların her türü listede vardır. Yeni vuruş eklenip buraya yazılmazsa kapı düşer.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public class Vurus
    {
        public string id, grup, ad, nasil, zaman, jest, besle, gorev;   // jest: Rehber.Yol kodu; besle: antrenörün topu; gorev: antrenman.json görevi
        // Beklenen sonuç (null / false = koşul yok). ust: +1 baş üstü, −1 baş altı.
        public string servis, hile; public string[] tip; public int ust; public bool bh, rth, capraz, slice, spin, duz, atak, savunma, guc, dokun, split, yakin, nisan;
        public bool Kaydirma { get { return !dokun && !split; } }
        public int Hiz { get { return Rehber.HizSinif(jest); } }   // −1 yavaş, 0 orta, 1 hızlı, 2 = hız önemsiz (dokunuş, aşağı çekiş)
    }

    // Son vuruşun okunuşu: ne çıktı (ders geri bildirimi bunu istenenle karşılaştırır).
    public class DersSonuc { public string tip, servis, hile, fileTur; public bool over, bh, rth, slice, tap, split, capraz, bekleKisa; public float sp, dn; }

    public class RehberGrup { public string id, ad, alt; public string[] sira; }   // sira: dersin adımları (vuruş kimliği ya da bilgi adımı)

    public static class Rehber
    {
        public static readonly RehberGrup[] GRUP = {
            new RehberGrup{id="servis",ad="Servis",alt="Ralliyi sen başlatırsın",sira=new[]{"kisa","flick","yuksek"}},
            new RehberGrup{id="arka",ad="Arka saha",alt="Top başının üstünde",sira=new[]{"clear","atak_clear","drop","capraz_drop","slice","nefes","smac","capraz_smac","dik_smac","guc","sicra","cagri"}},
            new RehberGrup{id="file",ad="File önü",alt="Filenin dibinde kısa oyun",sira=new[]{"file_dibi","capraz_file","spin_file","lift","push","kill"}},
            new RehberGrup{id="savunma",ad="Savunma ve hız",alt="Smaç ve düz toplar",sira=new[]{"blok","smac_lift","drive","guvenli","split"}},
            new RehberGrup{id="backhand",ad="Backhand",alt="Raketin öbür yanına gelen top",sira=new[]{"bh_clear","bh_drop","bh_smac","bh_drive","bh_file","rth"}},
            new RehberGrup{id="aldatma",ad="Aldatma",alt="Rakibi ters yöne gönder",sira=new[]{"h_cevirme","h_tutflick","h_tersslice","h_sahtesmac","h_ciftaksiyon","h_arkadan"}}};
        public static readonly string[] ILK = { "kisa", "clear", "smac" }, TEMEL = { "kisa", "clear", "drop", "smac" };   // ilk açılış; menüdeki Temel ders (hız ölçümü yavaş + hızlı vuruş ister)

        public static readonly Vurus[] LISTE = {
            // servis
            new Vurus{id="kisa",grup="servis",ad="Kısa servis",jest="yavas",servis="kisa",gorev="servis",nasil="Yukarı doğru yavaş it.",zaman="Tekler maçlarında en çok atılan servis: top fileyi sıyırır, rakip saldıramaz."},
            new Vurus{id="flick",grup="servis",ad="Flick servis",jest="fiske",servis="flick",gorev="flick",nasil="Aynı duruştan kısa ve sert bir fiske yap.",zaman="Rakip kısa servisi beklerken öne çıkınca: top üstünden dibe gider."},
            new Vurus{id="yuksek",grup="servis",ad="Yüksek servis",jest="uzunhizli",servis="yuksek",nasil="Uzun ve hızlı yukarı kaydır.",zaman="Rakibi dip çizgisine göndermek için: top neredeyse dik iner."},
            // arka saha
            new Vurus{id="clear",grup="arka",ad="Savunma clear",jest="orta",besle="clear",tip=new[]{"clear"},ust=1,duz=true,savunma=true,gorev="derin",nasil="Uzun ve orta hızda yukarı kaydır.",zaman="Sıkışınca: top yükselir, dibe iner, sana yerine dönecek zaman kalır."},
            new Vurus{id="atak_clear",grup="arka",ad="Atak clear",jest="atak",besle="clear",tip=new[]{"clear"},ust=1,duz=true,atak=true,gorev="atak_clear",nasil="Hızlı kaydır ama smaç kadar değil.",zaman="Rakip öndeyken: top alçak ve hızlı gidip onu geri koşturur."},
            new Vurus{id="drop",grup="arka",ad="Drop",jest="yavas",besle="clear",tip=new[]{"drop"},ust=1,duz=true,gorev="drop",nasil="Topun üstünden yavaş ve kısa geç.",zaman="Rakip dipteyken: top filenin hemen arkasına düşer."},
            new Vurus{id="capraz_drop",grup="arka",ad="Çapraz drop",jest="yavas",besle="clear",tip=new[]{"drop"},ust=1,capraz=true,gorev="capraz_drop",nasil="Yavaş kaydır, parmağını karşı köşeye eğ.",zaman="Rakip bir kenardayken: kortu boydan boya koşar."},
            new Vurus{id="slice",grup="arka",ad="Slice",jest="yay",besle="clear",tip=new[]{"clear","drop"},ust=1,slice=true,gorev="aldat",nasil="Orta hızda kaydırırken bir yay çiz.",zaman="Rakip clear beklerken: top havada yavaşlar, rakip yanlış adım atar."},
            new Vurus{id="smac",grup="arka",ad="Smaç",jest="hizli",besle="clear",tip=new[]{"smash","jump"},ust=1,gorev="duz_smac",nasil="Hızlı ve sert yukarı kaydır.",zaman="Top başının önünde ve yüksekteyken: karşılaması en zor vuruş."},
            new Vurus{id="capraz_smac",grup="arka",ad="Çapraz smaç",jest="hizli",besle="clear",tip=new[]{"smash","jump"},ust=1,capraz=true,gorev="capraz_smac",nasil="Hızlı kaydır, parmağını karşı köşeye eğ.",zaman="Rakip düz smacı beklerken: boş kalan köşeye iner."},
            new Vurus{id="dik_smac",grup="arka",ad="Dik smaç",jest="hizli",besle="orta",tip=new[]{"smash","jump"},ust=1,yakin=true,gorev="dik_smac",nasil="Orta sahaya düşen yüksek topa hızlı kaydır.",zaman="Rakibin topu kısa kalınca: fileye yakın vurulan smaç dik iner."},
            new Vurus{id="sicra",grup="arka",ad="Sıçrayarak smaç",jest="hizli",besle="clear",tip=new[]{"jump"},ust=1,guc=true,nasil="Güç çubuğu doluyken hızlı ve sert kaydır.",zaman="Çubuk dolunca: en sert vuruşun. Topun tam ortasından geçen vuruşlar çubuğu doldurur."},
            // file önü
            new Vurus{id="file_dibi",grup="file",ad="File dibi",jest="yavas",besle="file",tip=new[]{"drop"},ust=-1,duz=true,yakin=true,gorev="file_dibi",nasil="Yavaş ve kısa, düz yukarı it.",zaman="Top file dibine düşünce: bandı az farkla geçir, rakip yukarı kaldırmak zorunda kalsın."},
            new Vurus{id="capraz_file",grup="file",ad="Çapraz file",jest="yavas",besle="file",tip=new[]{"drop"},ust=-1,capraz=true,yakin=true,gorev="capraz_file",nasil="Yavaş kaydır, parmağını karşı köşeye eğ.",zaman="Rakip senin önüne gelince: top fileye paralel öbür köşeye gider."},
            new Vurus{id="spin_file",grup="file",ad="Spin file",jest="yavasyay",besle="file",tip=new[]{"drop"},ust=-1,spin=true,yakin=true,gorev="spin_file",nasil="Yavaş kaydırırken parmağını yay gibi kıvır.",zaman="Topa erken yetişince: tüy takla atarak geçer, rakip temiz vuramaz."},
            new Vurus{id="lift",grup="file",ad="Lift",jest="orta",besle="file",tip=new[]{"lift","clear"},ust=-1,gorev="lift",nasil="Alçak topa orta hızda yukarı kaydır.",zaman="File önünde sıkışınca: top rakibin dibine kalkar, yerine dönersin."},
            new Vurus{id="push",grup="file",ad="Push",jest="orta",besle="yarim",tip=new[]{"push"},ust=-1,gorev="push",nasil="Göğüs hizasındaki topa orta hızda kaydır.",zaman="Top ön sahada, öldürecek kadar yüksek değilse: rakibin gövdesine it."},
            new Vurus{id="kill",grup="file",ad="File öldürme",jest="hizli",besle="gevsek",tip=new[]{"kill"},yakin=true,gorev="kill",nasil="File üstündeki topa hızlı ve sert kaydır.",zaman="Top bandın üstünde kaldıysa kaçırma: sayı neredeyse kesin."},
            // savunma ve hız
            new Vurus{id="blok",grup="savunma",ad="Blok",jest="asagi",besle="smash",tip=new[]{"block"},gorev="blok",nasil="Parmağını kısa aşağı çek.",zaman="Rakip smaç atınca: smacın hızı söner, top filenin dibine düşer."},
            new Vurus{id="smac_lift",grup="savunma",ad="Smacı dibe kaldır",jest="orta",besle="smash",tip=new[]{"lift","clear"},ust=-1,gorev="savunma",nasil="Gelen smaca orta hızda yukarı kaydır.",zaman="Rakip smaçtan sonra öne koşunca: top arkasına düşer."},
            new Vurus{id="drive",grup="savunma",ad="Drive",jest="hizli",besle="drive",tip=new[]{"drive"},ust=-1,gorev="drive",nasil="Göğüs hizasındaki topa hızlı ve düz kaydır.",zaman="Düz gelen topa: fileyi alçaktan geçer, rakibe hazırlanacak zaman kalmaz."},
            new Vurus{id="guvenli",grup="savunma",ad="Güvenli dokunuş",jest="dokun",besle="clear",dokun=true,nasil="Kaydıramadın mı? Topa yalnız dokun.",zaman="Hazırlıksız yakalanınca: oyuncun topu güvenle dibe atar."},
            new Vurus{id="split",grup="savunma",ad="Split step",jest="dokun",besle="karisik",split=true,gorev="split",nasil="Rakip vurduğu anda ekrana dokun, sonra topa vur.",zaman="Her rakip vuruşunda: ayakların yere yeni basmıştır, topa daha hızlı çıkarsın."},
            // backhand
            new Vurus{id="bh_clear",grup="backhand",ad="Backhand clear",jest="orta",besle="bh_ust",tip=new[]{"clear"},ust=1,bh=true,nasil="Orta hızda yukarı kaydır: oyuncun kendi döner.",zaman="Arka köşede geç kalınca: sırtın fileye dönük, topu dibe atarsın."},
            new Vurus{id="bh_drop",grup="backhand",ad="Backhand drop",jest="yavas",besle="bh_ust",tip=new[]{"drop"},ust=1,bh=true,nasil="Arka köşede yavaş ve kısa kaydır.",zaman="Clear için gücün yetmeyecekse: top file önüne yumuşak iner."},
            new Vurus{id="bh_smac",grup="backhand",ad="Backhand smaç",jest="hizli",besle="bh_ust",tip=new[]{"smash"},ust=1,bh=true,nasil="Arka köşede hızlı ve sert kaydır.",zaman="Şaşırtmak için ara sıra: forehand smaçtan yavaş ve kısa olur."},
            new Vurus{id="bh_drive",grup="backhand",ad="Backhand drive",jest="hizli",besle="bh_drive",tip=new[]{"drive"},ust=-1,bh=true,nasil="Yanına düz gelen topa hızlı kaydır.",zaman="Düz top raketin öbür yanına gelince: aynı hızla geri gönder."},
            new Vurus{id="bh_file",grup="backhand",ad="Backhand file",jest="yavas",besle="bh_file",tip=new[]{"drop"},ust=-1,bh=true,yakin=true,nasil="Ön köşede yavaş ve kısa it.",zaman="Top öbür ön köşeye düşünce: raketi önde tut, topu bandın üstünden bırak."},
            new Vurus{id="rth",grup="backhand",ad="Baş arkasından smaç",jest="hizli",besle="rth",tip=new[]{"smash","clear","drop"},ust=1,rth=true,nasil="Öbür omzunun üstündeki topa hızlı kaydır.",zaman="Topa vaktinde yetişince: backhand yerine raket başının arkasından dolanır."},
            // aldatma (veri/aldatma.json; derste seviye ve raket şartı aranmaz, maçta aranır)
            new Vurus{id="h_cevirme",grup="aldatma",hile="cevirme",jest="yavasyay",besle="file",ust=-1},
            new Vurus{id="h_tutflick",grup="aldatma",hile="tutflick",jest="bekle_hizli",besle="file",ust=-1},
            new Vurus{id="h_tersslice",grup="aldatma",hile="tersslice",jest="tersyay",besle="clear",ust=1},
            new Vurus{id="h_sahtesmac",grup="aldatma",hile="sahtesmac",jest="bekle_yavas",besle="clear",ust=1},
            new Vurus{id="h_ciftaksiyon",grup="aldatma",hile="ciftaksiyon",jest="v",besle="file",ust=-1},
            new Vurus{id="h_arkadan",grup="aldatma",hile="arkadan",jest="yatay",besle="bh_yan"}};

        // Nişan ölçümü (2026-12-27, Core/Nisan): vuruş değil, derste bir adım. Listede ve bölümlerde yok, "öğrenildi" sayılmaz.
        public static readonly Vurus NISAN = new Vurus { id = "nisan", grup = "arka", ad = "Nişan", jest = "orta", besle = "clear", ust = 1, nisan = true, nasil = "Topu parlayan alana gönder, elin nasıl gidiyorsa öyle kaydır.", zaman = "" };
        static Dictionary<string, Vurus> dizin;
        // Antrenman görevinin tek satırlık tarifi: aynı vuruşun rehberdeki "nasıl"ı (kart kısa kalsın). İki vuruşu birden isteyen görevlerde null.
        public static string GorevNasil(string gorev) { if (gorev != "savunma") foreach (var v in LISTE) if (v.gorev == gorev) return v.nasil; return null; }
        public static Vurus Bul(string id)
        {
            if (dizin == null)
            {
                var d = new Dictionary<string, Vurus>();
                foreach (var v in LISTE)
                {   // aldatmanın adı ve anlatımı kendi verisinden: tek yerde yazılır
                    if (v.hile != null) { var t = Aldatma.Bul(v.hile); if (t == null) throw new InvalidOperationException("Birdie Smash: rehber aldatması " + v.hile); v.ad = t.ad; v.nasil = t.jest; v.zaman = t.kisa; }
                    d[v.id] = v;
                }
                d[NISAN.id] = NISAN; dizin = d;
            }
            Vurus r; return id != null && dizin.TryGetValue(id, out r) ? r : null;
        }
        public static RehberGrup Grup(string id) { foreach (var g in GRUP) if (g.id == id) return g; return null; }
        public static List<Vurus> Gruptan(string grup) { Bul(null); var l = new List<Vurus>(); foreach (var v in LISTE) if (v.grup == grup) l.Add(v); return l; }
        // Bölümün oynanacak adımları: öğrenilenler atlanır; hepsi öğrenildiyse (tekrar) bütün bölüm. Bilgi adımları yalnız kendilerinden
        // sonra öğrenilecek vuruş kaldıysa gelir, sondaki "Antrenör ne derse" hep gelir.
        public static List<string> Adimlar(string grup, ICollection<string> bilinen)
        {
            var g = Grup(grup); var l = new List<string>(); if (g == null) return l;
            bool hepsi = true; foreach (var x in g.sira) if (Bul(x) != null && (bilinen == null || !bilinen.Contains(x))) hepsi = false;
            for (int i = 0; i < g.sira.Length; i++)
            {
                string x = g.sira[i]; if (Bul(x) != null) { if (hepsi || bilinen == null || !bilinen.Contains(x)) l.Add(x); continue; }
                if (x == "cagri" || hepsi) { l.Add(x); continue; }
                string sonra = null; for (int k = i + 1; k < g.sira.Length && sonra == null; k++) if (Bul(g.sira[k]) != null) sonra = g.sira[k];
                if (sonra != null && (bilinen == null || !bilinen.Contains(sonra))) l.Add(x);
            }
            return l;
        }

        // ---- Parmak yolu ----
        // Referans px (640 yükseklik), y aşağı; (0, 0) = topun yeri. t ms. Yol topu tam ortasında keser. Hızlar oyunun eşiklerinin
        // ortasına oturur (drop < 0,75 · clear 0,75–1,7 · atak clear 1,45–1,7 · smaç > 1,7 px/ms; servis 1,0 ve 95 px).
        // k: kişiye göre hız çarpanı (Match.hizK): ölçülmüş oyuncuya kendi eşiğine göre gösterilir.
        public class Iz { public float[] x, y, t; public int n; public float bekle; public float Sure { get { return n > 0 ? t[n - 1] : 0; } }
            // Tek dokunuş mu (yol yok): süreyle ayrılmaz, smaç kaydırması 80 ms sürer ve dokunuştan kısadır.
            public bool Dokunus { get { for (int i = 0; i < n; i++) if (Math.Abs(x[i]) > 2 || Math.Abs(y[i]) > 2) return false; return true; } } }
        public const float YAVAS = .38f, ORTA = 1.12f, ATAK = 1.52f, HIZLI = 2.5f, BEKLE_MS = 420;
        public static int HizSinif(string jest)
        {
            switch (jest)
            {
                case "yavas": case "yavasyay": case "bekle_yavas": case "tersyay": case "v": return -1;
                case "orta": case "yay": case "atak": case "bekle_hizli": return 0;
                case "hizli": case "fiske": case "uzunhizli": case "yatay": return 1;
                default: return 2;
            }
        }
        // ayna: solak oyuncuda yay, V ve yatay hareket aynalanır. Ters slice'ın yayı aynalanmaz: oyun orada "sola bükülen" yayı arar.
        public static Iz Yol(string jest, float k = 1, bool ayna = false)
        {
            var nokta = new List<float[]>(); float hiz = ORTA, boy = 170, bekle = 0; nokta.Add(new float[] { 0, 0 });
            Action<float, float, float> yay = (bas, son, uz) => { const int N = 24; float x = 0, y = 0; for (int i = 0; i < N; i++) { double a = (bas + (son - bas) * (i + .5) / N) * Math.PI / 180; x += (float)Math.Sin(a) * uz / N; y -= (float)Math.Cos(a) * uz / N; nokta.Add(new[] { x, y }); } };
            switch (jest)
            {
                case "yavas": hiz = YAVAS; boy = 100; yay(0, 0, boy); break;
                case "fiske": hiz = 1.7f; boy = 78; yay(0, 0, boy); break;
                case "uzunhizli": hiz = 2.0f; boy = 210; yay(0, 0, boy); break;
                case "atak": hiz = ATAK; boy = 190; yay(0, 0, boy); break;
                case "hizli": hiz = HIZLI; boy = 200; yay(0, 0, boy); break;
                case "asagi": hiz = .7f; boy = 90; yay(180, 180, boy); break;
                case "yay": hiz = 1.1f; boy = 210; yay(-75, 15, boy); break;
                case "yavasyay": hiz = .5f; boy = 120; yay(-80, 20, boy); break;
                case "tersyay": hiz = .55f; boy = 130; yay(80, -20, boy); break;
                case "bekle_hizli": hiz = 1.3f; boy = 150; bekle = BEKLE_MS; yay(0, 0, boy); break;
                case "bekle_yavas": hiz = YAVAS; boy = 100; bekle = BEKLE_MS; yay(0, 0, boy); break;
                case "v": hiz = .6f; boy = 60; { float a = 110 * (float)Math.PI / 180, b = -38 * (float)Math.PI / 180, ax = (float)Math.Sin(a) * boy, ay = -(float)Math.Cos(a) * boy; for (int i = 1; i <= 12; i++) nokta.Add(new[] { ax * i / 12, ay * i / 12 }); for (int i = 1; i <= 12; i++) nokta.Add(new[] { ax + (float)Math.Sin(b) * boy * 1.1f * i / 12, ay - (float)Math.Cos(b) * boy * 1.1f * i / 12 }); } break;
                case "yatay": hiz = 1.8f; boy = 190; yay(76, 76, boy); break;
                case "dokun": boy = 0; break;
                default: yay(0, 0, boy); break;
            }
            hiz *= k; float yan = ayna && jest != "tersyay" ? -1 : 1;
            // sabit hızla 8 ms'de bir örnek (120 Hz parmak); başta bekle kadar yerinde
            var px = new List<float>(); var py = new List<float>(); var pt = new List<float>(); float tt = 0;
            for (; tt < bekle; tt += 8) { px.Add(0); py.Add(0); pt.Add(tt); }
            if (jest == "dokun") { for (; tt < 90; tt += 8) { px.Add(0); py.Add(0); pt.Add(tt); } }
            else
            {
                float yol = 0, top = 0; for (int i = 1; i < nokta.Count; i++) top += Hyp(nokta[i][0] - nokta[i - 1][0], nokta[i][1] - nokta[i - 1][1]);
                int s = 1; float gec = 0;
                while (true)
                {
                    float son = Math.Min(yol, top); while (s < nokta.Count - 1) { float L = Hyp(nokta[s][0] - nokta[s - 1][0], nokta[s][1] - nokta[s - 1][1]); if (gec + L >= son) break; gec += L; s++; }
                    float l = Math.Max(1e-4f, Hyp(nokta[s][0] - nokta[s - 1][0], nokta[s][1] - nokta[s - 1][1])), u = Math.Min(1, (son - gec) / l);
                    px.Add(nokta[s - 1][0] + (nokta[s][0] - nokta[s - 1][0]) * u); py.Add(nokta[s - 1][1] + (nokta[s][1] - nokta[s - 1][1]) * u); pt.Add(bekle + son / hiz);
                    if (yol >= top) break; yol += hiz * 8;
                }
            }
            // topu kesen nokta (yolun ortası; V'de dönüş noktası, beklemede başlangıç değil ortası) sıfıra taşınır
            int m = 0; float yari = 0; { float top = 0; for (int i = 1; i < px.Count; i++) top += Hyp(px[i] - px[i - 1], py[i] - py[i - 1]); for (int i = 1; i < px.Count; i++) { yari += Hyp(px[i] - px[i - 1], py[i] - py[i - 1]); if (yari >= top * .5f) { m = i; break; } } }
            float ox = px.Count > 0 ? px[m] : 0, oy = py.Count > 0 ? py[m] : 0; var o = new Iz { n = px.Count, x = new float[px.Count], y = new float[px.Count], t = pt.ToArray(), bekle = bekle };
            for (int i = 0; i < o.n; i++) { o.x[i] = (px[i] - ox) * yan; o.y[i] = py[i] - oy; }
            return o;
        }
        // Çapraz vuruşun simgesi: yol derece kadar eğilir (artı = sağa).
        public static void Egik(Iz z, float derece) { double a = derece * Math.PI / 180; float cs = (float)Math.Cos(a), sn = (float)Math.Sin(a); for (int i = 0; i < z.n; i++) { float x = z.x[i], y = z.y[i]; z.x[i] = x * cs - y * sn; z.y[i] = x * sn + y * cs; } }
        static float Hyp(float a, float b) { return (float)Math.Sqrt(a * a + b * b); }
        // Hız göstergesinin hedefi (px/ms, kişiye göre çarpandan arınmış): parmak bu aralıkta kalırsa vuruş çıkar. null = hız önemsiz.
        public static float[] HizAralik(Vurus v)
        {
            if (v.nisan) return null; if (v.servis != null) return v.servis == "kisa" ? new[] { 0, 1f } : new[] { 1f, Match.OGR_MAX };
            if (v.atak) return new[] { Match.ATAK_CLEAR_SP, 1.7f }; if (v.id == "kill") return new[] { 1.5f, Match.OGR_MAX };
            switch (v.jest)
            {
                case "yavas": case "bekle_yavas": case "yavasyay": case "tersyay": return new[] { 0, .75f }; case "v": return new[] { 0, 1.2f };
                case "orta": return new[] { .75f, v.savunma ? Match.ATAK_CLEAR_SP : 1.7f }; case "yay": return new[] { .75f, 1.7f }; case "bekle_hizli": return new[] { .9f, Match.OGR_MAX };
                case "hizli": return new[] { 1.7f, Match.OGR_MAX }; case "yatay": return new[] { 1f, Match.OGR_MAX };
            }
            return null;
        }
        public static float[] HizSinir(Vurus v) { return v.servis != null ? new[] { 1f } : new[] { .75f, 1.7f }; }

        // Yolun oyundaki okunuşu: parmak kalkınca GameRoot'un yaptığı hesap (son 90 ms'in hızı ve yönü, 300 ms'lik iz, kavis, bekleme, V).
        // kortR: vuruşun kort yönü (çaprazda Match.DersYon); GameRoot.Yonlu'nun karşılığı.
        public static SwipeInput Girdi(Iz z, float R, float kortR = 0)
        {
            var sw = new SwipeInput { R = R, side = 1, dist = 0 }; int n = z.n, c = n - 1;
            if (Hyp(z.x[c] - z.x[0], z.y[c] - z.y[0]) < 18) { sw.dy = -1; sw.speed = 1; sw.tap = true; sw.dist = R * 1.5f; return sw; }
            int a = 0; for (int i = 0; i < n; i++) if (z.t[c] - z.t[i] <= 90) { a = i; break; }
            float dt = Math.Max(16, z.t[c] - z.t[a]); sw.dx = z.x[c] - z.x[a]; sw.dy = z.y[c] - z.y[a]; sw.speed = Hyp(sw.dx, sw.dy) / dt;
            int b0 = 0; while (n - b0 > 2 && z.t[c] - z.t[b0] > 300) b0++; int m = n - b0;
            var xs = new float[m]; var ys = new float[m]; var ts = new float[m]; Array.Copy(z.x, b0, xs, 0, m); Array.Copy(z.y, b0, ys, 0, m); Array.Copy(z.t, b0, ts, 0, m);
            if (m >= 4)
            {   // GameRoot.Curved
                int h = m / 2; double a1 = Math.Atan2(ys[h] - ys[0], xs[h] - xs[0]), a2 = Math.Atan2(ys[m - 1] - ys[h], xs[m - 1] - xs[h]), da = Math.Abs(a2 - a1); if (da > Math.PI) da = 2 * Math.PI - da;
                sw.curved = da > .8 && Hyp(xs[m - 1] - xs[h], ys[m - 1] - ys[h]) > 25 || Aldatma.Kavis(z.x, z.y, 0, n) != 0;
            }
            Aldatma.JestOku(xs, ys, ts, m, z.x[0], z.y[0], z.t[0], ref sw);
            if (GecOku.Acik) { int yon; GecOku.Kiris(xs, ys, ts, m, out sw.dx, out sw.dy, out sw.speed); sw.curved = GecOku.Kavisli(z.x, z.y, z.t, n, out yon); GecOku.Jest(z.x, z.y, z.t, n, ref sw); }   // geç okuma (Core/Okuma): GameRoot.OkuVec
            if (sw.dy < -1) { sw.kortVar = true; sw.kortR = kortR; }
            return sw;
        }

        // ---- Sonuç: istenen vuruş mu ----
        public static bool Uyar(Vurus v, DersSonuc r)
        {
            if (v == null || r == null) return false;
            if (v.nisan) return r.tip != null && !r.tap && r.tip != "block";
            if (v.servis != null) return r.servis == v.servis;
            if (v.hile != null) return r.hile == v.hile;
            if (v.split) return r.split && r.tip != null;
            if (r.tip == null) return false;
            if (v.dokun) return r.tap;
            if (r.tap || v.tip != null && Array.IndexOf(v.tip, r.tip) < 0) return false;
            if (v.ust > 0 && !r.over || v.ust < 0 && r.over) return false;
            if (v.bh && !r.bh || v.rth && !r.rth) return false;
            if (v.capraz && !r.capraz || v.slice && !r.slice || v.spin && r.fileTur != "spin") return false;
            if (v.duz && (r.slice || r.fileTur == "spin")) return false;
            if (v.id == "file_dibi" && r.fileTur == "capraz") return false;
            if (v.yakin && r.dn > (v.ust > 0 ? Match.DIK_SMAC + .3f : Match.FILE_BOLGE)) return false;
            if (v.atak && r.sp < Match.ATAK_CLEAR_SP || v.savunma && r.sp >= Match.ATAK_CLEAR_SP) return false;
            return true;
        }
        // Ne çıktı (oyuncunun gördüğü ad; hepsi oyunun var olan vuruş adları).
        public static string Cikan(DersSonuc r)
        {
            if (r.servis != null) return Match.OGR_AD[r.servis]; if (r.hile != null) { var t = Aldatma.Bul(r.hile); return t != null ? t.ad : r.hile; }
            if (r.tap) return "Güvenli dokunuş";
            switch (r.tip)
            {
                case "clear": case "lift": return !r.over ? "Lift" : r.slice ? "Slice" : r.bh ? "Backhand clear" : r.sp >= Match.ATAK_CLEAR_SP ? "Atak clear" : "Savunma clear";
                case "drop": return r.over ? (r.slice ? "Slice" : r.bh ? "Backhand drop" : r.capraz ? "Çapraz drop" : "Drop") : r.fileTur == "spin" ? "Spin file" : r.fileTur == "capraz" ? "Çapraz file" : r.bh ? "Backhand file" : "File dibi";
                case "smash": return r.rth ? "Baş arkasından smaç" : r.bh ? "Backhand smaç" : r.capraz ? "Çapraz smaç" : "Smaç";
                case "drive": return r.bh ? "Backhand drive" : "Drive";
                case "kill": return "File öldürme"; case "push": return "Push"; case "block": return "Blok"; case "jump": return "Sıçrayarak smaç";
            }
            return r.tip;
        }
        // Tek düzeltme: istenenle çıkan arasındaki ilk fark. Oyuncu bir sonraki topta tek şeyi değiştirsin.
        public static string Ipucu(Vurus v, DersSonuc r)
        {
            if (v.servis != null)
            {
                if (v.servis == "kisa") return "Hızlıydın: yavaşça it";
                if (r.servis == "kisa") return v.servis == "flick" ? "Yavaş kaldı: kısa ama sert fiske yap" : "Yavaş kaldı: uzun ve hızlı kaydır";
                return v.servis == "flick" ? "Hareket uzun oldu: kısa tut" : "Hareket kısa oldu: daha uzun kaydır";
            }
            if (v.split) return "Dokunuşun geç kaldı: rakip vurduğu anda dokun";
            if (v.dokun) return "Kaydırdın: parmağını oynatmadan dokun";
            if (r.tap) return "Yalnız dokundun: topun üstünden kaydır";
            bool asagi = v.jest == "asagi"; if (asagi && r.tip != "block") return "Parmağını aşağı çek"; if (!asagi && r.tip == "block") return "Aşağı çektin: yukarı kaydır";
            if (v.hile != null)
                switch (v.jest)
                {
                    case "bekle_hizli": case "bekle_yavas": return r.bekleKisa ? "Parmağını biraz daha uzun tut, sonra kaydır" : v.jest == "bekle_hizli" ? "Tuttuktan sonra daha hızlı kaydır" : "Tuttuktan sonra daha yavaş kaydır";
                    case "v": return "Dönüş keskin değil: bir yöne başla, geri dön";
                    case "yatay": return "Daha yatay ve hızlı kaydır";
                    case "tersyay": return "Yayı sola doğru ve yavaş çiz";
                    default: return "Kavis okunmadı: kaydırırken bir yay çiz";
                }
            if (v.nisan) return v.nasil;
            int ist = v.Hiz, cik = r.sp < .75f ? -1 : r.sp > (r.tip == "kill" ? 1.5f : 1.7f) ? 1 : 0;
            if (ist > cik) return "Yavaş kaldın: daha hızlı kaydır"; if (ist < cik) return "Hızlıydın: daha yavaş kaydır";
            if ((v.slice || v.spin) && !r.slice && r.fileTur != "spin") return "Kavis okunmadı: kaydırırken bir yay çiz";
            if (v.atak && r.sp < Match.ATAK_CLEAR_SP) return "Yavaş kaldın: daha hızlı kaydır"; if (v.savunma && r.sp >= Match.ATAK_CLEAR_SP) return "Hızlıydın: daha yavaş kaydır";
            if (v.duz && (r.slice || r.fileTur == "spin")) return "Yay çizdin: düz kaydır";
            if (v.capraz && !r.capraz) return "Düz gitti: parmağını çaprazına eğ"; if (v.id == "file_dibi" && r.fileTur == "capraz") return "Çapraz gitti: düz kaydır";
            return "Topu biraz erken karşıla";
        }
    }
}
