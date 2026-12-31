// Yarım maç kaydı (2026-12-14, profil değerlendirmesi C3; yasin: "bu eksiklerin hepsini düzeltelim"). Duraklatılıp menüde
// bekleyen ya da oynanırken arka plana atılan maç yalnız bellekteydi: iOS uygulamayı arka planda kapatınca (D5) "Maça devam
// et" kayboluyor, kariyer finalinde 9–8 önde olan oyuncu maçı baştan oynuyordu. Kısa oturumlu oyuncu (kuyrukta, otobüste)
// için en sık kayıp bu. Artık arka plana geçişte maç diske yazılır (GameRoot.YarimYaz, anahtar tuytop_yarim_mac), soğuk
// açılışta Oyna "Maça devam et · Skor 9–8" der ve maç aynı skorla, aynı servisle, yeni bir sayıdan sürer.
//
// Ne saklanır: maçı yeniden kuracak kimlik (mod, kariyer basamağı / hızlı maç rakibi / Günün maçı tarihi, tohum, uzunluk)
// ve maçın puan durumu (skor, servis, sayı sırası, enerji, iki nefes, maç sonu ve görev sayaçları, imza sayısı). Ralli
// ortasındaki top, oyuncu yerleri ve yavaşlatma saklanmaz: maç bir sonraki sayının servisinden başlar (tenis/badminton
// oyunlarında yaygın uygulama; kesilen ralli kimseye yazılmaz). Online, antrenman, driller ve üretilen rakipler saklanmaz.
// Kayıt 24 saatten eskiyse ya da Günün maçı başka bir güne aitse atılır.
// Bu dosya saf mantıktır (UnityEngine yok): biçim düz "anahtar=değer;" metni, BotMac'te gidiş-dönüş sınanabilir.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BirdieSmash.Core
{
    public class YarimMac
    {
        public const string ANAHTAR = "tuytop_yarim_mac";
        public const double OMUR_SAAT = 24;
        public const int SURUM = 1;
        // mod: "kariyer" (g = basamak), "hizli" (stil = KariyerVeri.Stil kimliği), "gunluk" (tarih), "usta" (g = Usta basamağı)
        public string mod, stil, tarih; public int g = -1, tohum, target; public long zaman;   // zaman: kayıt anı (UTC tick)
        public string durum;   // Match.DurumYaz

        public int Sc0 { get { return Int(Oku(durum), "sc0"); } }
        public int Sc1 { get { return Int(Oku(durum), "sc1"); } }

        public string Yaz()
        {
            var d = new Dictionary<string, string> { { "v", SURUM.ToString() }, { "mod", mod }, { "stil", stil ?? "" }, { "tarih", tarih ?? "" }, { "g", g.ToString() }, { "tohum", tohum.ToString() }, { "target", target.ToString() }, { "zaman", zaman.ToString() } };
            return Birlestir(d) + "|" + (durum ?? "");
        }
        public static YarimMac Oku(string s, DateTime simdiUtc, string bugun)
        {
            if (string.IsNullOrEmpty(s)) return null;
            int b = s.IndexOf('|'); if (b < 0) return null;
            var d = Oku(s.Substring(0, b));
            if (Int(d, "v") != SURUM) return null;
            var y = new YarimMac { mod = Str(d, "mod"), stil = Str(d, "stil"), tarih = Str(d, "tarih"), g = Int(d, "g", -1), tohum = Int(d, "tohum"), target = Int(d, "target"), durum = s.Substring(b + 1) };
            long z; long.TryParse(Str(d, "zaman"), out z); y.zaman = z;
            if (y.mod != "kariyer" && y.mod != "hizli" && y.mod != "gunluk" && y.mod != "usta") return null;
            if (y.target <= 0 || string.IsNullOrEmpty(y.durum)) return null;
            if (y.zaman <= 0 || (simdiUtc - new DateTime(y.zaman, DateTimeKind.Utc)).TotalHours > OMUR_SAAT || y.zaman > simdiUtc.Ticks + TimeSpan.TicksPerHour) return null;
            if (y.mod == "gunluk") { int f = Gunluk.Fark(y.tarih, bugun); if (y.tarih != bugun && (f <= 0 || f >= Gunluk.BIRIK)) return null; }   // Günün maçı beklediği sürece sürer (2026-12-31: üç gün)
            if (y.mod == "hizli" && string.IsNullOrEmpty(y.stil)) return null;
            return y;
        }

        internal static string Birlestir(Dictionary<string, string> d)
        {
            var sb = new StringBuilder();
            foreach (var kv in d) { if (sb.Length > 0) sb.Append(';'); sb.Append(kv.Key).Append('=').Append((kv.Value ?? "").Replace(";", "").Replace("=", "").Replace("|", "")); }
            return sb.ToString();
        }
        internal static Dictionary<string, string> Oku(string s)
        {
            var d = new Dictionary<string, string>(); if (string.IsNullOrEmpty(s)) return d;
            foreach (var p in s.Split(';')) { int i = p.IndexOf('='); if (i > 0) d[p.Substring(0, i)] = p.Substring(i + 1); }
            return d;
        }
        internal static string Str(Dictionary<string, string> d, string k) { string v; return d.TryGetValue(k, out v) ? v : null; }
        internal static int Int(Dictionary<string, string> d, string k, int vars = 0) { string v; int n; return d.TryGetValue(k, out v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out n) ? n : vars; }
        internal static float Flt(Dictionary<string, string> d, string k, float vars) { string v; float n; return d.TryGetValue(k, out v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out n) ? n : vars; }
    }

    public partial class Match
    {
        // Sayaçlar tek listede: yazan da okuyan da bu sırayı kullanır (alan eklenince buraya da eklenir).
        static readonly string[] YARIM_SAYAC = { "smashes", "kills", "perfects", "deceives", "splits", "tepeden", "saves", "outsLeft", "slices", "smacSayi", "outsBen", "smacKarsila", "dropSayi", "rakipSmacSayi", "rakipFileSayi", "rakipYerSayi", "maxRally", "okudun", "hileler", "hileOkunan", "imzaSay", "enBuyukGeri", "geriBen", "geriRakip", "sayiNo", "molaOldu", "taktik", "uzunRalli" };
        int YarimAl(string k)
        {
            switch (k)
            {
                case "smashes": return smashes; case "kills": return kills; case "perfects": return perfects; case "deceives": return deceives; case "splits": return splits;
                case "tepeden": return tepeden; case "saves": return saves; case "outsLeft": return outsLeft; case "slices": return slices; case "smacSayi": return smacSayi;
                case "outsBen": return outsBen; case "smacKarsila": return smacKarsila; case "dropSayi": return dropSayi; case "rakipSmacSayi": return rakipSmacSayi; case "rakipFileSayi": return rakipFileSayi; case "rakipYerSayi": return rakipYerSayi;
                case "maxRally": return maxRally; case "okudun": return okudun; case "hileler": return hileler; case "hileOkunan": return hileOkunan; case "imzaSay": return imzaSay;
                case "enBuyukGeri": return enBuyukGeri; case "geriBen": return geriBen; case "geriRakip": return geriRakip; case "sayiNo": return sayiNo;
                case "molaOldu": return molaOldu ? 1 : 0; case "taktik": return taktik; case "uzunRalli": return uzunRalli;   // 2026-12-17 Core/Mola
            }
            return 0;
        }
        void YarimKoy(string k, int v)
        {
            switch (k)
            {
                case "smashes": smashes = v; break; case "kills": kills = v; break; case "perfects": perfects = v; break; case "deceives": deceives = v; break; case "splits": splits = v; break;
                case "tepeden": tepeden = v; break; case "saves": saves = v; break; case "outsLeft": outsLeft = v; break; case "slices": slices = v; break; case "smacSayi": smacSayi = v; break;
                case "outsBen": outsBen = v; break; case "smacKarsila": smacKarsila = v; break; case "dropSayi": dropSayi = v; break; case "rakipSmacSayi": rakipSmacSayi = v; break; case "rakipFileSayi": rakipFileSayi = v; break; case "rakipYerSayi": rakipYerSayi = v; break;
                case "maxRally": maxRally = v; break; case "okudun": okudun = v; break; case "hileler": hileler = v; break; case "hileOkunan": hileOkunan = v; break; case "imzaSay": imzaSay = v; break;
                case "enBuyukGeri": enBuyukGeri = v; break; case "geriBen": geriBen = v; break; case "geriRakip": geriRakip = v; break; case "sayiNo": sayiNo = v; break;
                case "molaOldu": molaOldu = v > 0; break; case "taktik": taktik = v >= TAKTIK_FILE && v <= TAKTIK_DERIN ? v : TAKTIK_YOK; break; case "uzunRalli": uzunRalli = Math.Min(UZUN_AZAMI, v); break;
            }
        }
        /// Saklanabilir mi: biten maç, antrenman/dril, online ve hiç sayı oynanmamış maç saklanmaz.
        public bool YarimSaklanir { get { return !matchDone && ogr == null && uzak == null && !IlkSayi; } }

        public string DurumYaz()
        {
            var c = CultureInfo.InvariantCulture;
            var d = new Dictionary<string, string> { { "target", target.ToString() }, { "sc0", sc[0].ToString() }, { "sc1", sc[1].ToString() }, { "server", server }, { "energy", energy.ToString("R", c) }, { "meNefes", me.nefes.ToString("R", c) }, { "opNefes", op.nefes.ToString("R", c) }, { "enHizliSmac", enHizliSmac.ToString("R", c) } };
            foreach (var k in YARIM_SAYAC) d[k] = YarimAl(k).ToString();
            var gid = new StringBuilder(); var gbit = new StringBuilder();
            foreach (var g in gorevler) { if (gid.Length > 0) gid.Append(','); gid.Append(g.id); gbit.Append(g.bitti ? '1' : '0'); }
            d["gorev"] = gid.ToString(); d["gbit"] = gbit.ToString();
            return YarimMac.Birlestir(d);
        }

        /// Yeni kurulmuş maça (aynı tohum ve seçeneklerle) kayıtlı puan durumunu uygular; sonraki sayının servisi kurulur.
        /// Uzunluk tutmuyorsa (veri değişti) hiçbir şey yapmaz ve false döner: maç baştan başlar.
        public bool DurumUygula(string s)
        {
            var d = YarimMac.Oku(s);
            if (YarimMac.Int(d, "target") != target || ogr != null || uzak != null) return false;
            int a = YarimMac.Int(d, "sc0"), b = YarimMac.Int(d, "sc1"), cap = Tavan();
            if (a < 0 || b < 0 || a > cap || b > cap || (Math.Max(a, b) >= target && Math.Abs(a - b) >= 2) || Math.Max(a, b) >= cap) return false;   // bitmiş skor
            sc[0] = a; sc[1] = b; server = YarimMac.Str(d, "server") == "op" ? "op" : "me";
            energy = Clamp(YarimMac.Flt(d, "energy", energy), 0, 1); me.nefes = Clamp(YarimMac.Flt(d, "meNefes", 1), 0, 1); op.nefes = Clamp(YarimMac.Flt(d, "opNefes", 1), 0, 1);
            enHizliSmac = YarimMac.Flt(d, "enHizliSmac", 0);
            foreach (var k in YARIM_SAYAC) YarimKoy(k, Math.Max(0, YarimMac.Int(d, k)));
            if (taktik != TAKTIK_YOK) TaktikUygula(taktik);   // 2026-12-17: rakibin moladaki/geride kalınca seçtiği plan sürer (Core/Mola)
            if (sayiNo == 0) sayiNo = 1;   // ilk sayı oynandı: "Rakip: …" servis yazısı ve ilk sayı kuralları tekrar çıkmaz
            // Görevler aynı tohumdan aynı sırayla seçilir; kimlikler tutarsa bitenler işaretlenir (kutlama tekrar çıkmaz).
            var ids = (YarimMac.Str(d, "gorev") ?? "").Split(','); string bit = YarimMac.Str(d, "gbit") ?? "";
            if (ids.Length == gorevler.Count) { bool ayni = true; for (int i = 0; i < ids.Length; i++) if (ids[i] != gorevler[i].id) ayni = false; if (ayni) { gorevBitti = 0; for (int i = 0; i < gorevler.Count && i < bit.Length; i++) if (bit[i] == '1') { gorevler[i].bitti = true; gorevBitti++; } } }
            events.Clear(); SetupServe();
            return true;
        }
    }
}
