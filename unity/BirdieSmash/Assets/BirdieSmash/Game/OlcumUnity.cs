// Ölçümün Unity tarafı (2026-12-14, yasin: "Analitik ekle" → servis "GameAnalytics"). Kural ve olay adları Core/Olcum'da
// (saf C#, BotMac sınar); burası saati, kalıcı bayrakları, rızayı, ekran adını ve olayı servise taşıyan hedefi bağlar.
//  - Servis: GameAnalytics (Packages/manifest.json, OpenUPM com.gameanalytics.sdk). Anahtarlar repoda YOK: CI'da GitHub
//    sırları GA_GAME_KEY ve GA_SECRET_KEY'den Editor/CiBuild.GameAnalyticsAyar yazar ve BIRDIE_GA derleme simgesini açar.
//    Sırlar yoksa simge kapalı kalır: oyun aynen derlenir, olaylar yalnız Editor/geliştirici günlüğüne gider (GunlukHedef).
//  - Rıza (store_listing/app_privacy.md): AB/BK/İsviçre'de (Google UMP "rıza gerekli") olaylar oyuncu rıza formunu yanıtlayana
//    kadar YALNIZ BELLEKTE bekler; rıza veri saklama (TCF amaç 1) ve ölçüme (amaç 8) izin vermezse silinir. Diğer bölgelerde
//    açılışta başlar. Ayarlar › "Oyun istatistiklerini paylaş" kapalıysa hiç tutulmaz (anahtar tuytop_olcum).
//  - Kişisel veri yok: ad, e-posta, oyuncu kartı adı, Game Center kimliği gönderilmez. GameAnalytics cihazı kendi rastgele
//    kimliğiyle (iOS'ta IDFV) sayar; IDFA'yı yalnız oyuncu iOS izin penceresinde izin verdiyse ekler.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using BirdieSmash.Core;
#if BIRDIE_GA && !UNITY_EDITOR
using GameAnalyticsSDK;
#endif

namespace BirdieSmash.Game
{
    public static class OlcumUnity
    {
        public const string ANAHTAR_AYAR = "tuytop_olcum";   // 1 açık (varsayılan), 0 oyuncu kapattı
        // GameAnalytics kaynak (Tüy) kaydı: CiBuild.GaAyarYaz Settings'e aynı değerleri yazar (orada da değiştir).
        public const string TUY_PARA = "Tuy";
        public static readonly string[] TUY_TURLERI = { "mac", "dukkan", "menu", "diger" };
        static bool kuruldu, servisHazir; static string surum = "";
        static int bolge = -2;   // -2 sorulmadı, 0 bilinmiyor/rıza bekleniyor, 1 rıza gerekmez ya da verildi, -1 reddedildi

        public static bool AyarAcik { get { return PlayerPrefs.GetInt(ANAHTAR_AYAR, 1) == 1; } }

        // GameRoot.Awake (Ayar.Yukle'den sonra): bir kez.
        public static void Kur(GameRoot root)
        {
            if (kuruldu) return; kuruldu = true; surum = Application.version;
            Olcum.Saat = () => Time.realtimeSinceStartupAsDouble;
            Olcum.AnahtarOku = k => PlayerPrefs.GetInt(k, 0);
            Olcum.AnahtarYaz = (k, v) => PlayerPrefs.SetInt(k, v);   // diske Ayar.Kaydet / arka plan PlayerPrefs.Save yazar
            Olcum.Ortak = o =>
            {
                o.alan["galibiyet"] = Ayar.wins;
                if (Ayar.gear != null && Ayar.gear.eko != null) o.alan["tuy_bakiye"] = Ayar.gear.eko.tuy;
                o.alan["dil"] = Ayar.dil ?? "tr";
                o.alan["surum"] = surum;
            };
            Olcum.hedef = Application.isEditor || !Application.isMobilePlatform ? (IOlcumHedef)new GunlukHedef() : null;
            if (root != null) root.gameObject.AddComponent<OlcumIzle>().root = root;
            Olcum.Acilis();
            IzinYenile();
        }

        // Rıza değişince (açılış, UMP formu yanıtlandı, gizlilik seçenekleri, Ayarlar düğmesi) yeniden hesaplanır.
        public static void IzinYenile()
        {
            if (!AyarAcik) { Olcum.IzinVer(-1); return; }
            if (Application.isEditor || !Application.isMobilePlatform) { Olcum.IzinVer(1); return; }   // Editor/ekran turu: yalnız günlük
            if (bolge == -2) { bolge = 0; ReklamSdk.RizaBolgesi(UmpDurumu); }
            if (bolge == 0) { Olcum.IzinVer(0); return; }
            if (bolge < 0) { Olcum.IzinVer(-1); return; }
            if (!ServisBaslat()) { Olcum.IzinVer(0); return; }   // servis yok (anahtar gelmemiş): bellekte bekler, oturum bitince gider
            Olcum.IzinVer(1);
        }
        // UMP sonucu (ReklamSdk: açılıştaki bölge sorusu, rıza formu, gizlilik seçenekleri). Geri çağrı ana iş parçacığında
        // olmayabilir: ham durum burada bekler, OlcumIzle.Update uygular (PlayerPrefs yalnız ana iş parçacığında okunur).
        // d: 1 rıza gerekmez (AB/BK dışı), 2 rıza alındı (TCF amaçlarına bakılır), 0 henüz yok / ağ hatası (bellekte bekle).
        static volatile int gelen = -9;
        public static void UmpDurumu(int d) { gelen = d; }
        internal static void AnaIs()
        {
            int d = gelen; if (d == -9) return; gelen = -9;
            int b = d == 1 ? 1 : d == 2 ? TcfOlcum() : 0;
            if (b == bolge) return; bolge = b;
            Olcum.Kaydet(Olcum.RIZA, b > 0 ? "olcum_izni_var" : b < 0 ? "olcum_izni_yok" : "olcum_izni_bekliyor");
            IzinYenile();
        }
        // Google UMP formu TCF dizgisini cihaza yazar: amaç 1 (cihazda bilgi saklama) ve amaç 8 (içerik performansını ölçme).
        static int TcfOlcum() { string p = PlayerPrefs.GetString("IABTCF_PurposeConsents", ""); if (p.Length < 8) return -1; return p[0] == '1' && p[7] == '1' ? 1 : -1; }

        // Ayarlar › Oyun istatistiklerini paylaş.
        public static void AyarDegistir(bool acik)
        {
            if (!acik) Olcum.Kaydet(Olcum.RIZA, "istatistik_kapatildi");   // izin açıksa son olay olarak gider
            PlayerPrefs.SetInt(ANAHTAR_AYAR, acik ? 1 : 0); PlayerPrefs.Save();
#if BIRDIE_GA && !UNITY_EDITOR
            if (servisHazir) try { GameAnalytics.SetEnabledEventSubmission(acik); } catch (Exception e) { Debug.LogWarning("[Olcum] " + e.Message); }
#endif
            IzinYenile();
            if (acik) Olcum.Kaydet(Olcum.RIZA, "istatistik_acildi");
        }

        static bool ServisBaslat()
        {
            if (servisHazir) return true;
#if BIRDIE_GA && !UNITY_EDITOR
            try
            {
                if (UnityEngine.Object.FindFirstObjectByType<GameAnalytics>() == null) { var g = new GameObject("GameAnalytics"); UnityEngine.Object.DontDestroyOnLoad(g); g.AddComponent<GameAnalytics>(); }
                GameAnalytics.Initialize();
                Olcum.hedef = new GaHedef(); servisHazir = true;
            }
            catch (Exception e) { Debug.LogWarning("[Olcum] GameAnalytics başlatılamadı: " + e.Message); }
#endif
            return servisHazir;
        }

        // ---- ekran adı: her kare (OlcumIzle); menüde UiKok sayfası, maçta mod ----
        static readonly string[] MAC_EKRAN = { "mac_hizli", "mac_dril", "mac_gunluk", "mac_usta", "mac_online", "mac_bot" };
        public static string EkranAdi(GameRoot R)
        {
            if (R.ekran == Ekran.Bitti) return "mac_sonu";
            if (R.ekran == Ekran.Oyun)
            {
                if (R.paused) return "duraklat";
                if (R.mod == Mod.Dril) return "mac_dril";
                if (R.match != null && R.match.ogr != null) return "ders";
                if (R.mod == Mod.Normal && Ayar.kariyerModu) return "mac_kariyer";
                int i = (int)R.mod; return i >= 0 && i < MAC_EKRAN.Length ? MAC_EKRAN[i] : "mac";
            }
            return R.ui != null ? R.ui.OlcumEkran : "menu";
        }

        public static string ModAdi(GameRoot R)
        {
            if (R.mod == Mod.Dril) return "dril";   // dril de Ogr nesnesiyle oynar; ders (ilk antrenman) yalnız Normal modda
            if (R.match != null && R.match.ogr != null) return "ders";
            switch (R.mod)
            {
                case Mod.Dril: return "dril"; case Mod.Gunluk: return "gunluk"; case Mod.Usta: return "usta"; case Mod.Online: return "online"; case Mod.Bot: return "bot";
                default: return Ayar.kariyerModu ? "kariyer" : "hizli";
            }
        }

        // ---- maç olayları (GameRoot) ----
        static double macBasT = -1; static string macMod;
        public static void MacBasladi(GameRoot R)
        {
            macBasT = Time.realtimeSinceStartupAsDouble; macMod = ModAdi(R);
            Olcum.Kaydet(Olcum.MAC, "mac_basladi", "mod", macMod, "zorluk", Ayar.zorluk);
            if (macMod == "ders") Olcum.Huni("ders_basladi");
            else if (PlayerPrefs.GetInt(MAC_SAYI, 0) == 0) Olcum.Huni("ilk_mac_basladi", "mod", macMod);
            if (macMod == "kariyer") Olcum.Huni("ilk_kariyer_maci");
            else if (macMod == "gunluk") Olcum.Huni("ilk_gunun_maci");
            else if (macMod == "online") Olcum.Huni("ilk_online");
        }
        const string MAC_SAYI = "tuytop_olcum_mac";
        public static void MacBitti(GameRoot R, bool won)
        {
            if (macBasT < 0) return;
            double sure = Time.realtimeSinceStartupAsDouble - macBasT; macBasT = -1;
            var M = R.match; int s0 = M != null && M.sc != null ? M.sc[0] : 0, s1 = M != null && M.sc != null ? M.sc[1] : 0;
            Olcum.Kaydet(Olcum.MAC, "mac_bitti", "mod", macMod, "sonuc", won ? "galibiyet" : "yenilgi", "skor_biz", s0, "skor_rakip", s1, "sure_sn", Olcum.Yuvarla(sure), "zorluk", Ayar.zorluk);
            if (macMod == "ders") { Olcum.Huni("ders_bitti"); return; }
            if (macMod == "kariyer" && M != null && M.stil != null && M.stil.kariyer >= 0)
                Olcum.Kaydet(Olcum.KARIYER, won ? "basamak_kazanildi" : "basamak_kaybedildi", "basamak", M.stil.kariyer);
            int n = PlayerPrefs.GetInt(MAC_SAYI, 0) + 1; PlayerPrefs.SetInt(MAC_SAYI, n);
            if (n == 1) { Olcum.Huni("ilk_mac_bitti", "mod", macMod); if (won) Olcum.Huni("ilk_mac_kazanildi"); }
            if (n == 2) Olcum.Huni("ikinci_mac_bitti");
            if (n == 5) Olcum.Huni("bes_mac");
            if (n == 10) Olcum.Huni("on_mac");
            if (Ayar.wins >= 3) Olcum.Huni("ucuncu_galibiyet");
        }
        public static void MacBirakildi(GameRoot R)
        {
            if (macBasT < 0) return;
            double sure = Time.realtimeSinceStartupAsDouble - macBasT; macBasT = -1;
            Olcum.Kaydet(Olcum.MAC, "mac_birakildi", "mod", macMod, "sure_sn", Olcum.Yuvarla(sure));
        }

        // ---- günlükte olay (Editor, ekran turu, anahtarsız derleme) ----
        class GunlukHedef : IOlcumHedef
        {
            public void Gonder(OlcumOlay o)
            {
                if (!Debug.isDebugBuild && !Application.isEditor) return;
                var sb = new System.Text.StringBuilder("[Olcum] ").Append(o.tur).Append(':').Append(o.ad);
                foreach (var kv in o.alan) sb.Append(' ').Append(kv.Key).Append('=').Append(Convert.ToString(kv.Value, CultureInfo.InvariantCulture));
                Debug.Log(sb.ToString());
            }
        }

#if BIRDIE_GA && !UNITY_EDITOR
        // GameAnalytics eşlemesi (panel karşılıkları analitik_plani.md "Hangi sayı nerede"):
        //  - her olay bir tasarım olayı (Design): "aile:ad[:ayrıntı]", değer varsa süre/miktar; Explore ve Funnels bunları okur.
        //  - reklam aşamaları ayrıca reklam olayı (Ads: gösterim, tıklama, ödül, açılamadı) yer adıyla;
        //  - satın alma tamamlandı ayrıca gelir olayı (Business), Tüy kazanç/harcama kaynak olayı (Resource, para birimi "Tuy"),
        //    kariyer basamağı ilerleme olayı (Progression).
        class GaHedef : IOlcumHedef
        {
            public void Gonder(OlcumOlay o)
            {
                switch (o.tur)
                {
                    case Olcum.EKRAN:
                        if (o.ad == "ekran_kapandi") Tasarim("ekran:" + o.Yazi("ekran") + ":sure", o.Sayi("sure_sn"));
                        else Tasarim("ekran:" + o.Yazi("ekran") + ":acildi", null);
                        return;
                    case Olcum.DUGME: Tasarim("dugme:" + o.Yazi("ekran") + ":" + o.Yazi("dugme"), null); return;
                    case Olcum.HUNI: Tasarim("huni:" + ((int)o.Sayi("adim_no")).ToString("00") + "_" + o.ad, null); return;
                    case Olcum.MAC:
                        Tasarim("mac:" + o.ad + ":" + o.Yazi("mod") + (o.Al("sonuc") != null ? ":" + o.Yazi("sonuc") : ""), o.Al("sure_sn") != null ? (double?)o.Sayi("sure_sn") : null);
                        return;
                    case Olcum.KARIYER:
                        GameAnalytics.NewProgressionEvent(o.ad == "basamak_kazanildi" ? ILERLEME_TAMAM : ILERLEME_KAYIP, "kariyer", "basamak_" + ((int)o.Sayi("basamak")).ToString("00"));
                        return;
                    case Olcum.REKLAM: Reklam(o); return;
                    case Olcum.DUKKAN: Dukkan(o); return;
                    case Olcum.TUY:
                        // Kaynak olayı: para birimi ve öğe türü Settings'te kayıtlı olmalı (CiBuild.GaAyarYaz: TUY_PARA, TUY_TURLERI); değer > 0.
                        GameAnalytics.NewResourceEvent(o.ad == "tuy_kazanildi" ? KAYNAK_GIRIS : KAYNAK_CIKIS, TUY_PARA, Math.Abs((float)o.Sayi("miktar")), TuyTuru(o.Yazi("nereden")), Temiz(o.Yazi("esya") ?? o.Yazi("nereden"), 32));
                        Tasarim("tuy:" + o.ad + ":" + (o.Yazi("nereden") ?? "yok"), o.Sayi("miktar"));
                        return;
                    default: Tasarim(o.tur + ":" + o.ad, o.Al("sure_sn") != null ? (double?)o.Sayi("sure_sn") : null); return;
                }
            }
            static void Reklam(OlcumOlay o)
            {
                string yer = o.Yazi("yer") ?? "yok", a = o.Yazi("asama") ?? o.ad;
                Tasarim("reklam:" + yer + ":" + a + (a == Olcum.R_TEKLIF_YOK && o.Al("neden") != null ? ":" + o.Yazi("neden") : ""), o.Al("deger") != null ? (double?)o.Sayi("deger") : null);
                var tip = yer == Olcum.Y_SERIT ? GAAdType.Banner : GAAdType.RewardedVideo;
                yer = Temiz(yer, 64);
                if (a == Olcum.R_ACILDI) GameAnalytics.NewAdEvent(GAAdAction.Show, tip, "admob", yer);
                else if (a == Olcum.R_DOKUNULDU) GameAnalytics.NewAdEvent(GAAdAction.Clicked, tip, "admob", yer);
                else if (a == Olcum.R_TAMAMLANDI) GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, tip, "admob", yer);
                else if (a == Olcum.R_ACILAMADI || a == Olcum.R_YUKLENEMEDI) GameAnalytics.NewAdEvent(GAAdAction.FailedShow, tip, "admob", yer);
            }
            static void Dukkan(OlcumOlay o)
            {
                string a = o.ad.StartsWith("dukkan_") ? o.ad.Substring(7) : o.ad, paket = o.Yazi("paket");
                Tasarim("dukkan:" + a + (paket != null ? ":" + paket : ""), null);
                if (a == Olcum.D_TAMAMLANDI && o.Al("kurus") != null)
                    GameAnalytics.NewBusinessEvent(o.Yazi("para") ?? "USD", (int)o.Sayi("kurus"), "tuy_paketi", Temiz(paket, 64), "tuy_dukkani");
            }
            static void Tasarim(string id, double? deger)
            {
                var p = id.Split(':'); int n = Math.Min(5, p.Length);
                for (int i = 0; i < n; i++) p[i] = Temiz(p[i], 64);
                string s = string.Join(":", p, 0, n);
                if (deger.HasValue) GameAnalytics.NewDesignEvent(s, (float)deger.Value); else GameAnalytics.NewDesignEvent(s);
            }
            // GameAnalytics olay adı kuralı: parça başına 1-64 karakter, yalnız a-z A-Z 0-9 ve -_.,()!? (": " ayırıcı). Düğme adları
            // Türkçe metinden gelir (L.Kaynak: "Rakip bul", "Günün maçı"): Türkçe harf sadeleşir, boşluk _ olur, gerisi düşer.
            // Kurala uymayan olayı SDK sessizce atar; bu yüzden her parça buradan geçer.
            internal static string Temiz(string s, int en)
            {
                if (string.IsNullOrEmpty(s)) return "yok";
                var b = new System.Text.StringBuilder(s.Length);
                foreach (char c0 in s)
                {
                    char c = c0;
                    switch (c) { case 'ç': c = 'c'; break; case 'Ç': c = 'C'; break; case 'ğ': c = 'g'; break; case 'Ğ': c = 'G'; break;
                        case 'ı': c = 'i'; break; case 'İ': c = 'I'; break; case 'ö': c = 'o'; break; case 'Ö': c = 'O'; break;
                        case 'ş': c = 's'; break; case 'Ş': c = 'S'; break; case 'ü': c = 'u'; break; case 'Ü': c = 'U'; break;
                        case 'â': case 'à': case 'á': c = 'a'; break; case 'é': case 'è': case 'ê': c = 'e'; break; case 'î': c = 'i'; break; case 'û': c = 'u'; break;
                        case ' ': case '/': case '›': c = '_'; break; }
                    if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || "-_.,()!?".IndexOf(c) >= 0) b.Append(c);
                    if (b.Length >= en) break;
                }
                return b.Length == 0 ? "yok" : b.ToString();
            }
            // Tüy akışının öğe türü: GameAnalytics yalnız Settings'te kayıtlı türleri kabul eder (en çok 20, yalnız harf/rakam),
            // bu yüzden ekran adı birkaç sabit türe indirgenir; ekranın kendisi öğe kimliğinde ve tasarım olayında kalır.
            internal static string TuyTuru(string ekran)
            {
                if (string.IsNullOrEmpty(ekran)) return "diger";
                if (ekran.StartsWith("mac") || ekran.StartsWith("duraklat") || ekran.StartsWith("ders")) return "mac";
                if (ekran.Contains("dukkan") || ekran.Contains("magaza")) return "dukkan";
                return "menu";
            }
            // Enum adları SDK sürümüne göre iki biçimde: belgelerde iç içe ve uzun adlı (GA_Resource.GAResourceFlowType.
            // GAResourceFlowTypeSource), SDK'nın önceki sürümlerinde düz (GAResourceFlowType.Source). CiBuild.GaUyum paketteki
            // biçimi yansımayla bulur ve gerekirse BIRDIE_GA_UZUN_ENUM simgesini açar; ikisi de yoksa BIRDIE_GA hiç açılmaz.
#if BIRDIE_GA_UZUN_ENUM
            static readonly GA_Progression.GAProgressionStatus ILERLEME_TAMAM = GA_Progression.GAProgressionStatus.Complete, ILERLEME_KAYIP = GA_Progression.GAProgressionStatus.Fail;
            static readonly GA_Resource.GAResourceFlowType KAYNAK_GIRIS = GA_Resource.GAResourceFlowType.GAResourceFlowTypeSource, KAYNAK_CIKIS = GA_Resource.GAResourceFlowType.GAResourceFlowTypeSink;
#else
            static readonly GAProgressionStatus ILERLEME_TAMAM = GAProgressionStatus.Complete, ILERLEME_KAYIP = GAProgressionStatus.Fail;
            static readonly GAResourceFlowType KAYNAK_GIRIS = GAResourceFlowType.Source, KAYNAK_CIKIS = GAResourceFlowType.Sink;
#endif
        }
#endif
    }

    // Her kare ekran adını ve Tüy bakiyesini izler (çağrı yerlerine dokunmadan ekran süresi ve Tüy akışı).
    public class OlcumIzle : MonoBehaviour
    {
        public GameRoot root;
        Ekonomi sonEko; int sonTuy;
        void Update()
        {
            OlcumUnity.AnaIs();
            if (root == null) return;
            string once = Olcum.AcikEkran;
            Olcum.Ekran(OlcumUnity.EkranAdi(root));
            if (once != Olcum.AcikEkran)   // ilk oturum seçim sayfaları kapandı = seçim yapıldı (huni)
            {
                if (once == Gezinti.HAREKET) Olcum.Huni("mod_secildi", "hareket", Ayar.hareket);
                else if (once == Gezinti.SEC) Olcum.Huni("oyuncu_secildi");
            }
            var g = Ayar.gear != null ? Ayar.gear.eko : null;
            if (g == null) return;
            if (!ReferenceEquals(g, sonEko)) { sonEko = g; sonTuy = g.tuy; return; }   // yükleme / bulut kaydı: akış değil
            int d = g.tuy - sonTuy; if (d == 0) return; sonTuy = g.tuy;
            Olcum.Tuy(d, Olcum.AcikEkran ?? "yok");
        }
        void OnApplicationPause(bool p) { Olcum.ArkaPlan(p); }
    }
}
