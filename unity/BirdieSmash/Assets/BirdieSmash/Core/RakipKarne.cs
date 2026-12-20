// Rakip karnesi, baş rakip, son skor ve arkadaş karnesi (2026-12-20, yasin "Hepsine başla"; öneri belgesi #2 "Rakip karnesi ve
// rövanş", #12 "Arkadaş karnesi ve sıralaması"). Saf C# (UnityEngine yok): kayıt metinlerini okur ve yazar; PlayerPrefs'e yazan
// Game/Ayar. BotMac RakipKarneleri() kilitler.
//
// Rakip karnesi (tuytop_karne, 2026-11-11, biçim "anahtar:galibiyet:yenilgi;…") değişmedi: eski sürüm aynı metni okumaya devam eder.
//  · Baş rakip: seni en çok yenen rakip. En az BAS_ESIK (3) yenilgi ve yenilgi > galibiyet; eşitlikte metinde önce gelen (KarneYaz
//    son oynananı başa yazar: en yeni). Kazanınca da baş rakip kalabilir, ta ki galibiyet yenilgiye yetişene kadar. Yalnız etiket:
//    ödül, güç ya da zorluk değişmez.
//  · Son skor (tuytop_karne_son, yeni anahtar, "anahtar:ben-rakip;…", en yeni başta, en çok SON_SINIR): maç başı rakip kartında
//    "Son maç 19–21". Karneye ek alan olarak yazılsaydı eski sürüm (f.Length != 3) o girişi okuyamazdı; ayrı anahtar bu yüzden.
//
// Arkadaş karnesi (tuytop_ark_karne, yalnız cihazda): Game Center arkadaş maçı (GameRoot OnlineYol.GameCenter) rakibin
// gamePlayerID'siyle (köprü BirdieOnlineRakipId) yazılır. Satır "id\tad\tsezon\tsg\tsy\ttg\tty", satırlar '\n'; gamePlayerID ':'
// taşıdığı için ayırıcı sekme. Sezon Core/Sezon.No (28 gün, herkes için aynı takvim): okurken kaydın sezonu bugünkü değilse sezon
// sayaçları 0 sayılır (sıfırlama okurken; ayrı iş yok), toplam sürer. Ad Game Center takma adı, ≤ 16 karakter, sekme/satır sonu yok.
// En çok ARK_SINIR arkadaş (en eski oynanan düşer). Ödül YOK: kupa hâlâ istemciye güveniyor; arkadaş listesi yalnız kıyas.
// iCloud'a gitmez (başkalarının Game Center kimliği bulut kopyasına taşınmasın); cihaz değişince sıfırdan başlar.
using System;
using System.Collections.Generic;
using System.Text;

namespace BirdieSmash.Core
{
    public static class RakipKarne
    {
        public const int BAS_ESIK = 3, SON_SINIR = 40, ARK_SINIR = 50;

        public struct Giris { public string anahtar; public int g, y; }
        public static List<Giris> Oku(string karne)
        {
            var l = new List<Giris>(); if (string.IsNullOrEmpty(karne)) return l;
            foreach (var p in karne.Split(';'))
            {
                var f = p.Split(':'); int g, y;
                if (f.Length != 3 || f[0].Length == 0 || !int.TryParse(f[1], out g) || !int.TryParse(f[2], out y)) continue;
                l.Add(new Giris { anahtar = f[0], g = g, y = y });
            }
            return l;
        }
        // Baş rakibin anahtarı; yoksa null.
        public static string BasRakip(string karne)
        {
            string en = null; int ey = 0;
            foreach (var e in Oku(karne)) if (e.y >= BAS_ESIK && e.y > e.g && e.y > ey) { en = e.anahtar; ey = e.y; }
            return en;
        }

        public static bool SonSkor(string son, string anahtar, out int ben, out int rakip)
        {
            ben = rakip = 0; if (string.IsNullOrEmpty(son) || string.IsNullOrEmpty(anahtar)) return false;
            foreach (var p in son.Split(';'))
            {
                int c = p.LastIndexOf(':'); if (c <= 0 || p.Substring(0, c) != anahtar) continue;
                var s = p.Substring(c + 1).Split('-');
                return s.Length == 2 && int.TryParse(s[0], out ben) && int.TryParse(s[1], out rakip);
            }
            return false;
        }
        public static string SonSkorYaz(string son, string anahtar, int ben, int rakip)
        {
            if (string.IsNullOrEmpty(anahtar) || anahtar.IndexOf(':') >= 0 || anahtar.IndexOf(';') >= 0) return son ?? "";
            var sb = new StringBuilder(); sb.Append(anahtar).Append(':').Append(Math.Max(0, ben)).Append('-').Append(Math.Max(0, rakip)); int n = 1;
            if (!string.IsNullOrEmpty(son))
                foreach (var p in son.Split(';'))
                {
                    if (p.Length == 0 || n >= SON_SINIR) continue; int c = p.LastIndexOf(':'); if (c <= 0 || p.Substring(0, c) == anahtar) continue;
                    sb.Append(';').Append(p); n++;
                }
            return sb.ToString();
        }

        // ---- arkadaş karnesi ----
        public class Arkadas { public string id, ad; public int sezon, sg, sy, tg, ty; public int SezonMac { get { return sg + sy; } } }
        public static List<Arkadas> ArkOku(string kayit, int sezon)
        {
            var l = ArkHam(kayit);
            foreach (var a in l) if (a.sezon != sezon) { a.sg = a.sy = 0; a.sezon = sezon; }   // yeni sezon: sezon sayaçları sıfır, toplam kalır
            return l;
        }
        // Kayıttaki hâli (sezon dokunulmadan): yazarken yalnız güncellenen satır yeni sezona taşınır, diğerleri olduğu gibi kalır.
        static List<Arkadas> ArkHam(string kayit)
        {
            var l = new List<Arkadas>(); if (string.IsNullOrEmpty(kayit)) return l;
            foreach (var satir in kayit.Split('\n'))
            {
                var f = satir.Split('\t'); if (f.Length != 7 || f[0].Length == 0) continue;
                var a = new Arkadas { id = f[0], ad = AdTemiz(f[1]) }; int v;
                if (int.TryParse(f[2], out v)) a.sezon = v; else continue;
                int.TryParse(f[3], out a.sg); int.TryParse(f[4], out a.sy); int.TryParse(f[5], out a.tg); int.TryParse(f[6], out a.ty);
                l.Add(a);
            }
            return l;
        }
        public static Arkadas ArkBul(string kayit, string id, int sezon)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var a in ArkOku(kayit, sezon)) if (a.id == id) return a;
            return null;
        }
        // Maç sonucunu yazar; oynanan arkadaş başa geçer (en eski sondan düşer).
        public static string ArkYaz(string kayit, string id, string ad, bool won, int sezon)
        {
            id = IdTemiz(id); if (id.Length == 0) return kayit ?? "";
            var l = ArkHam(kayit); var a = l.Find(x => x.id == id);
            if (a == null) a = new Arkadas { id = id, sezon = sezon }; else l.Remove(a);
            if (a.sezon != sezon) { a.sg = a.sy = 0; a.sezon = sezon; }
            string t = AdTemiz(ad); if (t.Length > 0) a.ad = t;
            if (won) { a.sg++; a.tg++; } else { a.sy++; a.ty++; }
            l.Insert(0, a); if (l.Count > ARK_SINIR) l.RemoveRange(ARK_SINIR, l.Count - ARK_SINIR);
            var sb = new StringBuilder();
            foreach (var e in l)
            {
                if (sb.Length > 0) sb.Append('\n');
                sb.Append(e.id).Append('\t').Append(e.ad ?? "").Append('\t').Append(e.sezon).Append('\t').Append(e.sg).Append('\t').Append(e.sy).Append('\t').Append(e.tg).Append('\t').Append(e.ty);
            }
            return sb.ToString();
        }
        // Bu sezonun arkadaş listesi: bu sezon en az bir maç; sıra galibiyet farkı, sonra galibiyet, sonra maç sayısı (çok oynanan önde).
        public static List<Arkadas> SezonListesi(string kayit, int sezon)
        {
            var l = ArkOku(kayit, sezon).FindAll(a => a.SezonMac > 0);
            l.Sort((a, b) => { int c = (b.sg - b.sy).CompareTo(a.sg - a.sy); if (c != 0) return c; c = b.sg.CompareTo(a.sg); return c != 0 ? c : b.SezonMac.CompareTo(a.SezonMac); });
            return l;
        }
        static string IdTemiz(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(); foreach (char c in s) { if (sb.Length >= 64) break; if (c > ' ' && c != '\t' && c != '\n' && c != '\r' && c < 127) sb.Append(c); }
            return sb.ToString();
        }
        public static string AdTemiz(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(); foreach (char c in s.Trim()) { if (sb.Length >= 16) break; if (char.IsLetterOrDigit(c) || c == ' ' || c == '.' || c == '_' || c == '-') sb.Append(c); }
            return sb.ToString().Trim();
        }
    }
}
