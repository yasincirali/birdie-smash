// Koleksiyon albümü ve kalıcı sezon rozetleri (2026-12-19, yasin: gelişim belgesinin ilk 10 maddesi, "Hepsini paralel bitir";
// madde 7 "Koleksiyon albümü: genel %, set tamamlama ödülü (unvan, kart çerçevesi), kalıcı sezon rozetleri").
// Neden: Dolap'ta sayılar vardı (kategori çipinde "7/19", set çipinde "Yılbaşı 2/7"), ama genel yüzde, set bitince bir an ve
// sezondan kalan bir iz yoktu. Uzun vadeli hedefin üç parçası burada; ekran Game/UI/ProfilEkran.cs (Koleksiyon kartı).
//
// Kurallar (yasin'in kuralları):
//   · Set ödülü süresizdir: set tamamlandığı an değil, oyuncu "Ödülü al"a bastığında verilir ve o düğme hiç kaybolmaz
//     (kaçırılan ödül yok). Alınan ödül geri alınmaz.
//   · Ödül yalnız görünüş ve kimliktir: unvan (karakter.json "set" alanlı unvanlar), Profil kartı çerçevesi ve bir kez Tüy.
//     Güç yok; online eşit güç ilkesine dokunmaz.
//   · SET_TUY varsayılandır, ONAYLANMADI: setin toplam fiyatının ~%7-8'i (kort 1.200 → 100, yılbaşı 10.650 → 800). Ekonomi
//     thread'i ya da yasin değiştirebilir; değişince BotMac Koleksiyonlar() tablosu da güncellenir.
//
// Kayıt biçimi (yeni anahtar YOK): alınan set ödülü ve sezon rozeti Gear'in ekonomi kaydındaki "acik" listesine satır olarak
// girer: "set_odul:<set>" ve "rozet:<sezonNo>:<ligNo>". Neden orada:
//   · Tüy ile aynı EkoYaz'da yazılır: "Tüy eklendi ama ödül alındı işareti yazılmadı" (iki kez alma) ya da tersi olmaz.
//   · tuytop_ekonomi zaten iCloud görüntüsünde (BulutKayit.METIN) ve XP kuralıyla seçilir; sezon sonu Tüy ödülü de bu kayda
//     yazıldığı için rozet ödülüyle aynı kopyada kalır.
//   · Eski sürüm acik listesini okur ve aynen geri yazar (Gear.Yukle/EkoYaz): uygulamayı eski sürüme düşüren ya da eski
//     sürümlü ikinci cihazdan yedek alan oyuncunun rozeti silinmez. Kozmetik.Sahip ve Gear.Sahip "kat:id" arar; "set_odul" ve
//     "rozet" bir kategori ya da ekipman yuvası adı değildir, çakışma olmaz (BotMac kilitler).
// Kart çerçevesi seçimi Ilerleme'nin bilinmeyen alanlar sözlüğünde ("cerceve"; eski sürüm aynen geri yazar). Seçilen çerçevenin seti
// alınmamışsa (başka cihazdan eski kopya yüklendi) çerçeve çizilmez, kayıt silinmez.
// Bu dosya saf mantıktır (Unity'siz, BotMac Koleksiyonlar()).
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public class SetDurum { public string id, ad; public int sahip, toplam, tuy; public bool Tamam { get { return toplam > 0 && sahip >= toplam; } } public bool alindi; }
    public class SezonRozeti { public int sezon, lig; }

    public static class Koleksiyon
    {
        // Set kimlikleri karakter.json "set" alanıyla aynı; sıra Dolap'taki set çiplerinin sırası (KarakterOdasi eskiden kendi kopyasını
        // tutuyordu, artık buradan okur).
        public static readonly string[] SET_ID = { "yilbasi", "cadilar", "masal", "gelenek", "tatli", "kort" };
        public static readonly string[] SET_AD = { "Yılbaşı", "Cadılar Bayramı", "Masallar", "Geleneksel", "Tatlıcı", "Kort" };
        public static readonly int[] SET_TUY = { 800, 500, 500, 600, 300, 100 };   // varsayılan, onaylanmadı (dosya başı)
        // Albüm ve set sayımına giren kategoriler: Dolap'ın bütün kozmetik bölümleri ve oyuncu modelleri. Renkler (ten, saç rengi,
        // forma) seviyeyle kendiliğinden açıldığı için koleksiyon sayılmaz.
        public static readonly string[] SAYILAN = { Kozmetik.TIP, Kozmetik.SAC, Kozmetik.SAPKA, Kozmetik.YUZ, Kozmetik.SEVINC, Kozmetik.MAC_SONU, Kozmetik.SIRT, Kozmetik.SMAC, Kozmetik.KOL, Kozmetik.BEL, Kozmetik.AYAK, Kozmetik.BIYIK, Kozmetik.MODEL };
        public const string ODUL_ONEK = "set_odul:", ROZET_ONEK = "rozet:";

        public static int SetNo(string id) { return Array.IndexOf(SET_ID, id); }

        // Genel yüzde: sahip olunan / toplam (Kozmetik.Sayim ile aynı sayma: Sevinç ile Maç sonu'nda ortak hareket bir kez).
        public static void Genel(Gear g, out int sahip, out int toplam)
        {
            sahip = 0; toplam = 0;
            foreach (var k in SAYILAN) { int s, t; Kozmetik.Sayim(g, k, out s, out t); sahip += s; toplam += t; }
        }
        public static int Yuzde(Gear g) { int s, t; Genel(g, out s, out t); return t <= 0 ? 0 : (int)Math.Floor(100.0 * s / t); }   // aşağı yuvarlanır: %100 yalnız gerçekten hepsi

        public static SetDurum Set(Gear g, string id)
        {
            int no = SetNo(id); var d = new SetDurum { id = id, ad = no >= 0 ? SET_AD[no] : id, tuy = no >= 0 ? SET_TUY[no] : 0, alindi = OdulAlindi(g, id) };
            foreach (var k in SAYILAN) foreach (var o in Kozmetik.Liste(k))
                {
                    if (o.koleksiyon != id) continue;
                    if (k == Kozmetik.MAC_SONU && Kozmetik.Bul(Kozmetik.SEVINC, o.id) != null) continue;
                    d.toplam++; if (Kozmetik.Sahip(g, k, o.id)) d.sahip++;
                }
            return d;
        }
        public static List<SetDurum> Setler(Gear g) { var l = new List<SetDurum>(); foreach (var id in SET_ID) { var d = Set(g, id); if (d.toplam > 0) l.Add(d); } return l; }
        public static bool OdulAlindi(Gear g, string id) { return g != null && g.eko.acik.Contains(ODUL_ONEK + id); }
        // Bekleyen ödül sayısı: Profil sekmesindeki nokta ve albüm başlığı için.
        public static int Bekleyen(Gear g) { int n = 0; foreach (var d in Setler(g)) if (d.Tamam && !d.alindi) n++; return n; }

        // Ödülü al: set tamamsa ve alınmadıysa Tüy eklenir ve işaret aynı yazımda kaydedilir. Dönüş: verilen Tüy (0: verilmedi).
        public static int OdulAl(Gear g, string id)
        {
            var d = Set(g, id); if (!d.Tamam || d.alindi) return 0;
            g.eko.acik.Add(ODUL_ONEK + id); g.eko.tuy += d.tuy; g.EkoYaz(); return d.tuy;
        }

        // Unvan koşulu (Karakter.Kazanildi, "set" alanlı unvan): set ödülü alındı mı. Core gear'i tutmaz; Game tarafı Ayar.gear'i
        // bağlar (Ayar). Bağlı değilse (BotMac, açılış öncesi) set unvanı kazanılmamış sayılır.
        public static Func<Gear> GearKaynak;
        public static bool SetUnvanVar(string set) { var g = GearKaynak != null ? GearKaynak() : null; return OdulAlindi(g, set); }

        // ---- kart çerçevesi (Ilerleme "cerceve") ----
        // Geçerli çerçeve: seçilmiş ve seti alınmışsa set kimliği, yoksa null (çerçevesiz kart).
        public static string Cerceve(Gear g, Ilerleme p) { string c = p != null ? p.Cerceve : null; return c != null && OdulAlindi(g, c) ? c : null; }
        public static List<string> Cerceveler(Gear g) { var l = new List<string>(); foreach (var id in SET_ID) if (OdulAlindi(g, id)) l.Add(id); return l; }

        // ---- kalıcı sezon rozetleri ----
        // Lig.SezonBitir rozeti (en yüksek lig) sıfırlıyordu ve yorumda sözü geçen "kalıcı rozet listesi" yoktu. Sezon sonu
        // (Game/Derece.SezonDenetle) rozeti buraya yazar. Aynı sezona ikinci rozet yazılmaz (iki cihaz, yeniden deneme).
        public static bool RozetEkle(Gear g, int sezon, int lig)
        {
            if (g == null || sezon < 0 || lig < 0 || lig >= Lig.LIGLER.Length) return false;
            foreach (var r in Rozetler(g)) if (r.sezon == sezon) return false;
            return g.eko.acik.Add(ROZET_ONEK + sezon + ":" + lig);
        }
        // En yeni sezon önce. Bozuk satır atlanır (silinmez: eski sürüm gibi aynen geri yazılır).
        public static List<SezonRozeti> Rozetler(Gear g)
        {
            var l = new List<SezonRozeti>(); if (g == null) return l; var gor = new HashSet<int>();
            foreach (var x in g.eko.acik)
            {
                if (!x.StartsWith(ROZET_ONEK, StringComparison.Ordinal)) continue;
                var p = x.Substring(ROZET_ONEK.Length).Split(':'); int s, li;
                if (p.Length != 2 || !int.TryParse(p[0], out s) || !int.TryParse(p[1], out li) || s < 0 || li < 0 || li >= Lig.LIGLER.Length || !gor.Add(s)) continue;
                l.Add(new SezonRozeti { sezon = s, lig = li });
            }
            l.Sort((a, b) => b.sezon.CompareTo(a.sezon)); return l;
        }
        public static SezonRozeti SonRozet(Gear g) { var l = Rozetler(g); return l.Count > 0 ? l[0] : null; }
        public static int EnIyiRozet(Gear g) { int e = -1; foreach (var r in Rozetler(g)) e = Math.Max(e, r.lig); return e; }
    }

    // ---- dereceli maç sonu anı (madde 8): maç öncesi ve sonrası lig durumundan ne gösterileceği ----
    // Game/Derece.Uygula doldurur, Game/HudDerece.cs çizer. Saf hesap (BotMac LigAnlari()).
    public enum LigAniTur { Yerlesme, YerlesmeBitti, Kupa, KademeUst, KademeAlt, Terfi, Dusme }
    public class LigAni
    {
        public LigAniTur tur; public int kupaOnce, kupaSonra, fark, ligOnce, ligSonra, kademeOnce, kademeSonra, mac;
        // Lig çubuğu: ligin tabanından bir sonraki ligin tabanına oran (0..1). Şampiyon'da 1 (sonraki lig yok).
        public static float Oran(int kupa)
        {
            int i = Lig.LigNo(kupa); if (i + 1 >= Lig.LIGLER.Length) return 1;
            int a = Lig.LIGLER[i].taban, b = Lig.LIGLER[i + 1].taban; return Math.Max(0, Math.Min(1, (kupa - a) / (float)(b - a)));
        }
        public static int SonrakiTaban(int kupa) { int i = Lig.LigNo(kupa); return i + 1 < Lig.LIGLER.Length ? Lig.LIGLER[i + 1].taban : -1; }

        public static LigAni Kur(bool yerlestiOnce, int kupaOnce, LigDurum sonra, int fark)
        {
            var a = new LigAni { kupaSonra = sonra.kupa, fark = fark, mac = sonra.mac, kupaOnce = yerlestiOnce ? kupaOnce : 0 };
            a.ligSonra = Lig.LigNo(sonra.kupa); a.kademeSonra = Lig.Kademe(sonra.kupa);
            if (!sonra.Yerlesti) { a.tur = LigAniTur.Yerlesme; a.ligOnce = a.ligSonra; a.kademeOnce = a.kademeSonra; return a; }
            if (!yerlestiOnce) { a.tur = LigAniTur.YerlesmeBitti; a.ligOnce = a.ligSonra; a.kademeOnce = a.kademeSonra; return a; }
            a.ligOnce = Lig.LigNo(kupaOnce); a.kademeOnce = Lig.Kademe(kupaOnce);
            if (a.ligSonra > a.ligOnce) a.tur = LigAniTur.Terfi;
            else if (a.ligSonra < a.ligOnce) a.tur = LigAniTur.Dusme;   // lig tabanı varken olmaz; sezon sonu kesintisi maç sonunda gösterilmez
            else if (a.kademeSonra < a.kademeOnce) a.tur = LigAniTur.KademeUst;   // III → II: sayı küçülür, kademe yükselir
            else if (a.kademeSonra > a.kademeOnce) a.tur = LigAniTur.KademeAlt;
            else a.tur = LigAniTur.Kupa;
            return a;
        }
    }
}
