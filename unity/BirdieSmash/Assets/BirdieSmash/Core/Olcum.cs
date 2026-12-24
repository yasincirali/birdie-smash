// Oyun içi ölçüm (analitik) katmanı (2026-12-14, yasin: "Analitik ekle", "Reklam izleme istatistiği de olmalı", "Diğer tüm
// adımları da göstermelisin, oynaya tıklama, hangi sayfada ne kadar zaman geçirdiği, tüy alım sayfası istatistikleri de önemli").
// Plan ve olay listesi: /mnt/project-files/birdie/analitik_plani.md.
//
// Bu dosya saf C#'tır (UnityEngine yok): olay adları, ekran süresi saati, bir kez sayılan huni adımları ve rıza kuyruğu burada,
// BotMac'te sınanır. Olayı bir servise (GameAnalytics, Unity Analytics…) taşıyan Game/OlcumUnity.cs'teki IOlcumHedef'tir;
// servis değişirse yalnız o dosya değişir, çağrı yerleri değişmez.
//  - Rıza: Izin 0 iken (bölge ve rıza henüz bilinmiyor) olaylar YALNIZ BELLEKTE bekler (en çok KUYRUK_AZAMI), diske yazılmaz.
//    Izin 1 olunca kuyruk gönderilir; -1 olunca kuyruk silinir ve sonrakiler hiç tutulmaz. Oyuncu Ayarlar'dan kapatabilir.
//  - Ekran süresi: Ekran(ad) her çağrıda yalnız ad değişince bir "ekran_kapandi" (geçen sn) ve bir "ekran_acildi" yazar; çağıran
//    her kare çağırabilir. Arka plana geçişte açık ekran kapanır (cepteki telefon süreyi şişirmez), dönünce aynı ekran yeniden açılır.
//  - Huni: Huni(adim) kurulum başına bir kez (bayrak AnahtarOku/Yaz ile kalıcı); ilk açılıştan ilk satın almaya bırakma noktası.
//  - Olay ve alan adları yalnız İngilizce harf, rakam ve alt çizgi (her serviste geçerli); değerler oyuncuya gösterilmez.
//    Kişisel veri yok: ad, e-posta, oyuncu kartındaki ad, Game Center kimliği GÖNDERİLMEZ.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public class OlcumOlay
    {
        public string tur, ad;                       // tur: olay ailesi (ekran, dugme, huni, mac, kariyer, online, reklam, dukkan, tuy, bildirim, riza, oturum)
        public readonly Dictionary<string, object> alan = new Dictionary<string, object>();
        public double sn;                            // olayın yazıldığı an (Olcum.Saat)
        public object Al(string k) { object v; return alan.TryGetValue(k, out v) ? v : null; }
        public string Yazi(string k) { var v = Al(k); return v == null ? null : Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture); }
        public double Sayi(string k) { var v = Al(k); if (v == null) return 0; try { return Convert.ToDouble(v, System.Globalization.CultureInfo.InvariantCulture); } catch { return 0; } }
    }

    public interface IOlcumHedef { void Gonder(OlcumOlay o); }

    public static class Olcum
    {
        // ---- olay aileleri ----
        public const string EKRAN = "ekran", DUGME = "dugme", HUNI = "huni", MAC = "mac", KARIYER = "kariyer", ONLINE = "online",
            REKLAM = "reklam", DUKKAN = "dukkan", TUY = "tuy", BILDIRIM = "bildirim", RIZA = "riza", OTURUM = "oturum", OYUN = "oyun";

        // ---- reklam yerleri ve aşamaları (Core/OdulluReklam.Yer + şerit) ----
        public const string Y_MAC_SONU = "mac_sonu", Y_ONLINE = "online", Y_FINAL = "final", Y_HEDIYE = "hediye", Y_DENEME = "deneme", Y_SEZON = "sezon", Y_SERIT = "serit",
            Y_DUKKAN = "dukkan", Y_EKSIK = "eksik", Y_SEVIYE = "seviye_katla", Y_SET = "set_katla";   // 2026-12-24
        public const string R_TEKLIF_YOK = "teklif_yok", R_TEKLIF = "teklif_gosterildi", R_DOKUNULDU = "dokunuldu", R_ACILDI = "acildi",
            R_TAMAMLANDI = "tamamlandi", R_YARIDA = "yarida_kapandi", R_ACILAMADI = "acilamadi", R_GECILDI = "gecildi", R_SUSTU = "ret_susmasi",
            R_YUKLENDI = "yuklendi", R_YUKLENEMEDI = "yuklenemedi", R_GELIR = "gelir", R_TAVAN = "gunluk_tavan";

        // ---- Tüy dükkânı / satın alma aşamaları ----
        public const string D_ACILDI = "acildi", D_PAKET_GORUNDU = "paket_gorundu", D_SECILDI = "paket_secildi", D_BASLADI = "satin_alma_basladi",
            D_TAMAMLANDI = "satin_alma_tamamlandi", D_IPTAL = "iptal", D_HATA = "hata", D_BEKLIYOR = "bekliyor",
            D_GERI_BASLADI = "geri_yukle_basladi", D_GERI_BITTI = "geri_yukle_bitti", D_MAGAZA_HATA = "magaza_acilamadi";

        // ---- huni adımları (kurulum başına bir kez, sıra = numara) ----
        public static readonly string[] HUNI_SIRA = {
            "ilk_acilis", "ders_basladi", "ders_bitti", "ders_atlandi", "mod_secildi", "ilk_mac_basladi", "ilk_mac_bitti", "ilk_mac_kazanildi",
            "oyuncu_secildi", "ikinci_mac_bitti", "riza_formu", "ucuncu_galibiyet", "ilk_kariyer_maci", "ilk_gunun_maci", "ilk_reklam_izlendi",
            "ilk_dukkan", "ilk_online", "ilk_satin_alma", "bes_mac", "on_mac", "kariyer_tur_1_bitti" };
        public static int HuniNo(string adim) { return Array.IndexOf(HUNI_SIRA, adim) + 1; }

        public const int KUYRUK_AZAMI = 300;
        public const string ANAHTAR_HUNI = "tuytop_olcum_huni_", ANAHTAR_OTURUM = "tuytop_olcum_oturum";

        // ---- bağlantılar (Game/OlcumUnity kurar; BotMac kendi saatini verir) ----
        public static Func<double> Saat = () => 0;
        public static Func<string, int> AnahtarOku = k => 0;
        public static Action<string, int> AnahtarYaz = (k, v) => { };
        public static Action<OlcumOlay> Ortak;      // her olaya ortak alanları ekler (seviye, galibiyet, Tüy, dil, sürüm)
        public static IOlcumHedef hedef;

        static int izin;                            // 0 bilinmiyor (bellekte kuyruk), 1 açık, -1 kapalı
        static readonly List<OlcumOlay> kuyruk = new List<OlcumOlay>();
        public static int Izin { get { return izin; } }
        public static int KuyrukN { get { return kuyruk.Count; } }
        public static int Gonderilen { get; private set; }

        public static void IzinVer(int i)
        {
            izin = i < 0 ? -1 : i > 0 ? 1 : 0;
            if (izin < 0) { kuyruk.Clear(); return; }
            if (izin > 0 && hedef != null && kuyruk.Count > 0) { var k = kuyruk.ToArray(); kuyruk.Clear(); foreach (var o in k) Ilet(o); }
        }

        static void Ilet(OlcumOlay o) { try { hedef.Gonder(o); Gonderilen++; } catch { } }

        // Genel olay. kv: ad, değer, ad, değer…  (null değerli alan yazılmaz)
        public static OlcumOlay Kaydet(string tur, string ad, params object[] kv)
        {
            if (izin < 0) return null;
            var o = new OlcumOlay { tur = tur, ad = Temiz(ad), sn = Saat() };
            if (kv != null) for (int i = 0; i + 1 < kv.Length; i += 2) { var k = kv[i] as string; if (k != null && kv[i + 1] != null) o.alan[k] = kv[i + 1]; }
            if (Ortak != null) { try { Ortak(o); } catch { } }
            if (izin > 0 && hedef != null) Ilet(o);
            else { if (kuyruk.Count >= KUYRUK_AZAMI) kuyruk.RemoveAt(0); kuyruk.Add(o); }
            return o;
        }

        // Ad: küçük harf, yalnız a-z 0-9 _ (Türkçe harf Latin karşılığına iner, diğerleri _); servislerin ortak kuralı. En çok 48.
        public static string Temiz(string s)
        {
            if (string.IsNullOrEmpty(s)) return "yok";
            var sb = new System.Text.StringBuilder(Math.Min(s.Length, 48)); bool alt = false;
            foreach (char c0 in s)
            {
                char c = char.ToLowerInvariant(c0);
                switch (c) { case 'ç': c = 'c'; break; case 'ğ': c = 'g'; break; case 'ı': c = 'i'; break; case 'ö': c = 'o'; break; case 'ş': c = 's'; break; case 'ü': c = 'u'; break; case 'â': c = 'a'; break; case 'î': c = 'i'; break; case 'û': c = 'u'; break; }
                bool ok = c >= 'a' && c <= 'z' || c >= '0' && c <= '9';
                if (ok) { sb.Append(c); alt = false; } else if (!alt && sb.Length > 0) { sb.Append('_'); alt = true; }
                if (sb.Length >= 48) break;
            }
            while (sb.Length > 0 && sb[sb.Length - 1] == '_') sb.Length--;
            if (sb.Length == 0) return "yok";
            if (sb[0] >= '0' && sb[0] <= '9') sb.Insert(0, 'n');
            return sb.ToString();
        }

        // ---- ekran ve süre ----
        static string ekran; static double ekranT; static string arkadaEkran;
        public static string AcikEkran { get { return ekran; } }
        public static void Ekran(string ad)
        {
            if (string.IsNullOrEmpty(ad) || ad == ekran || arkadaEkran != null) return;
            string once = ekran; double t = Saat();
            if (once != null) Kaydet(EKRAN, "ekran_kapandi", "ekran", once, "sure_sn", Yuvarla(t - ekranT), "sonraki", ad);
            ekran = ad; ekranT = t;
            Kaydet(EKRAN, "ekran_acildi", "ekran", ad, "onceki", once ?? "acilis");
        }

        // ---- oturum (servis kendisi de sayar; bizimki oturum no ve süre için) ----
        static double oturumT = -1; static double arkaT = -1;
        public const double YENI_OTURUM_SN = 30;   // arka planda bundan uzun kalınca dönüş yeni oturum sayılır (servislerin varsayılanı)
        public static int OturumNo { get; private set; }
        public static void Acilis()
        {
            OturumNo = AnahtarOku(ANAHTAR_OTURUM) + 1; AnahtarYaz(ANAHTAR_OTURUM, OturumNo); oturumT = Saat();
            Kaydet(OTURUM, "oturum_basladi", "oturum_no", OturumNo, "neden", "acilis");
            Huni("ilk_acilis");
        }
        public static void ArkaPlan(bool arka)
        {
            double t = Saat();
            if (arka)
            {
                if (arkaT >= 0) return; arkaT = t;
                if (ekran != null) { Kaydet(EKRAN, "ekran_kapandi", "ekran", ekran, "sure_sn", Yuvarla(t - ekranT), "sonraki", "arka_plan"); arkadaEkran = ekran; ekran = null; }
                if (oturumT >= 0) Kaydet(OTURUM, "oturum_ara", "oturum_no", OturumNo, "sure_sn", Yuvarla(t - oturumT));
                return;
            }
            if (arkaT < 0) return; double arkada = t - arkaT; arkaT = -1;
            if (arkada >= YENI_OTURUM_SN)
            {
                OturumNo = AnahtarOku(ANAHTAR_OTURUM) + 1; AnahtarYaz(ANAHTAR_OTURUM, OturumNo); oturumT = t;
                Kaydet(OTURUM, "oturum_basladi", "oturum_no", OturumNo, "neden", "donus", "arkada_sn", Yuvarla(arkada));
            }
            var e = arkadaEkran; arkadaEkran = null;
            if (e != null) { ekran = e; ekranT = t; Kaydet(EKRAN, "ekran_acildi", "ekran", e, "onceki", "arka_plan"); }
        }

        // ---- huni ----
        public static bool Huni(string adim, params object[] kv)
        {
            if (string.IsNullOrEmpty(adim) || AnahtarOku(ANAHTAR_HUNI + adim) == 1) return false;
            AnahtarYaz(ANAHTAR_HUNI + adim, 1);
            var a = new object[(kv != null ? kv.Length : 0) + 4]; a[0] = "adim_no"; a[1] = HuniNo(adim); a[2] = "oturum_no"; a[3] = OturumNo;
            if (kv != null) Array.Copy(kv, 0, a, 4, kv.Length);
            Kaydet(HUNI, adim, a);
            return true;
        }

        // ---- kısa yollar ----
        public static void Dugme(string ad, string nerede) { Kaydet(DUGME, "dugme", "dugme", Temiz(ad), "ekran", nerede ?? ekran ?? "yok"); }
        public static void Reklam(string yer, string asama, params object[] kv)
        {
            var a = new object[(kv != null ? kv.Length : 0) + 4]; a[0] = "yer"; a[1] = yer; a[2] = "asama"; a[3] = asama;
            if (kv != null) Array.Copy(kv, 0, a, 4, kv.Length);
            Kaydet(REKLAM, "reklam_" + asama, a);
        }
        public static void Dukkan(string asama, params object[] kv) { Kaydet(DUKKAN, "dukkan_" + asama, kv); }
        // Tüy hareketi: miktar > 0 kazanç, < 0 harcama. nereden: mac, reklam, hediye, gorev, sezon, satin_alma, kozmetik, ekipman, yukseltme, gelisim…
        public static void Tuy(int miktar, string nereden, string esya = null)
        {
            if (miktar == 0) return;
            Kaydet(TUY, miktar > 0 ? "tuy_kazanildi" : "tuy_harcandi", "miktar", Math.Abs(miktar), "nereden", Temiz(nereden), "esya", esya != null ? Temiz(esya) : null);
        }

        // Reklamın teklif edilmediği maç kartı için neden (Core/OdulluReklam.Uygun ile aynı sıra). Teklif çıktıysa null.
        public static string TeklifYokNeden(OdulluReklam.Yer yer, OdulluReklam.Durum d, string gun, int galibiyet, int odulTuy, bool baskaIkincil, bool reklamHazir)
        {
            if (!reklamHazir) return "reklam_yuklu_degil";
            if (galibiyet < OdulluReklam.ILK_GALIBIYET) return "ilk_galibiyetler";
            if (d.Toplam(gun) >= OdulluReklam.TOPLAM_GUNLUK) return "gunluk_tavan";
            switch (yer)
            {
                case OdulluReklam.Yer.Normal:
                    if (baskaIkincil) return "baska_dugme";
                    if (odulTuy <= 0) return "odul_yok";   // 2026-12-24: 40 altı artık teselli teklifi
                    if (d.sus > 0) return "ret_susmasi";
                    if (d.Bugun(gun) >= OdulluReklam.GUNLUK) return "gunluk_tavan";
                    break;
                case OdulluReklam.Yer.Online:
                    if (baskaIkincil) return "baska_dugme";
                    if (d.sus > 0) return "ret_susmasi";
                    if (d.Online(gun) >= OdulluReklam.ONLINE_GUNLUK) return "gunluk_tavan";
                    break;
                case OdulluReklam.Yer.Final:
                    if (odulTuy <= 0) return "odul_yok";
                    break;
            }
            return null;
        }

        public static string YerAdi(OdulluReklam.Yer y)
        {
            switch (y)
            {
                case OdulluReklam.Yer.Online: return Y_ONLINE;
                case OdulluReklam.Yer.Final: return Y_FINAL;
                case OdulluReklam.Yer.Hediye: return Y_HEDIYE;
                case OdulluReklam.Yer.Deneme: return Y_DENEME;
                case OdulluReklam.Yer.Sezon: return Y_SEZON;
                case OdulluReklam.Yer.Dukkan: return Y_DUKKAN;
                case OdulluReklam.Yer.Eksik: return Y_EKSIK;
                case OdulluReklam.Yer.Seviye: return Y_SEVIYE;
                case OdulluReklam.Yer.Set: return Y_SET;
            }
            return Y_MAC_SONU;
        }

        public static double Yuvarla(double sn) { return Math.Round(Math.Max(0, sn) * 10) / 10; }

        // Yalnız BotMac: durum sıfırla.
        public static void Sifirla() { izin = 0; kuyruk.Clear(); ekran = null; arkadaEkran = null; ekranT = 0; oturumT = -1; arkaT = -1; Gonderilen = 0; OturumNo = 0; }
    }
}
