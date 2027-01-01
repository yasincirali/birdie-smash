// Bulut kaydı (iCloud anahtar-değer deposu): açılışta Ayar.Yukle'den önce Esitle(), arka plana geçişte ve maç sonunda Yaz()
// (2026-11-10: Yaz önce bulutu okur, önde olan bulutu ezmez).
// Karar Core/BulutKayit.cs'te (XP büyük olan kazanır, yeni kurulum buluttan yüklenir). iOS dışında ve Editor'de sessiz geçer.
// 2026-12-14 lig (tuytop_lig) görüntüde; hangi kopyanın kalacağını XP değil BulutKayit.LigSec seçer (dereceli maç XP vermez).
using UnityEngine;
using BirdieSmash.Core;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace BirdieSmash.Game
{
    public static class Bulut
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int BirdieBulutAcik();
        [DllImport("__Internal")] static extern string BirdieBulutOku(string anahtar);
        [DllImport("__Internal")] static extern void BirdieBulutYaz(string anahtar, string deger);
        static bool Var { get { try { return BirdieBulutAcik() == 1; } catch { return false; } } }
        static string Oku() { try { return BirdieBulutOku(BulutKayit.BULUT_ANAHTAR); } catch { return null; } }
        static void Gonder(string s) { try { BirdieBulutYaz(BulutKayit.BULUT_ANAHTAR, s); } catch { } }
#else
        static bool Var { get { return false; } }
        static string Oku() { return null; }
        static void Gonder(string s) { }
#endif
        // Ayarlar'da "iCloud'a yedekleniyor" satırı için: yetki ve hesap var mı.
        public static bool Acik { get { return Var; } }
        public static BulutKayit.Karar SonKarar { get; private set; }
        static string sonYazilan;

        static string Metin(string k) { return PlayerPrefs.HasKey(k) ? PlayerPrefs.GetString(k, null) : null; }
        static int? Sayi(string k) { return PlayerPrefs.HasKey(k) ? PlayerPrefs.GetInt(k, 0) : (int?)null; }

        public static void Esitle()
        {
            if (!Var) return;
            string b = Oku(); SonKarar = BulutKayit.Karsilastir(Metin("tuytop_ekonomi"), b, Metin(TuyDukkan.ANAHTAR));
            string lig = BulutKayit.LigSec(Metin(Lig.ANAHTAR), b);   // Ac'tan önce: yerel lig daha yeniyse buluttaki eski kopya onu ezmesin
            if (SonKarar == BulutKayit.Karar.Yukle)
            {
                string eskiDefter = Metin(TuyDukkan.ANAHTAR);   // bu cihazın buluta yazılmamış satın almaları (BulutKayit.YukleSonrasiBirlestir)
                BulutKayit.Ac(b, (k, v) => PlayerPrefs.SetString(k, v), (k, v) => PlayerPrefs.SetInt(k, v)); sonYazilan = b;
                var r = BulutKayit.YukleSonrasiBirlestir(Metin("tuytop_ekonomi"), BulutKayit.BulutDefterMetni(b), eskiDefter);
                if (r != null) { PlayerPrefs.SetString("tuytop_ekonomi", r[0]); PlayerPrefs.SetString(TuyDukkan.ANAHTAR, r[1]); }
                bool ligYerel = LigYerlestir(lig);
                PlayerPrefs.Save(); if (r != null || ligYerel) Yaz();
            }
            else if (SonKarar == BulutKayit.Karar.Birlestir)
            {
                var r = BulutKayit.SatinBirlestir(Metin("tuytop_ekonomi"), Metin(TuyDukkan.ANAHTAR), b);
                PlayerPrefs.SetString("tuytop_ekonomi", r[0]); PlayerPrefs.SetString(TuyDukkan.ANAHTAR, r[1]); LigYerlestir(lig); PlayerPrefs.Save(); Yaz();
            }
            else if (SonKarar == BulutKayit.Karar.Yaz) { LigYerlestir(lig); PlayerPrefs.Save(); Yaz(); }
            Derece.Unut();   // lig buluttan gelmiş olabilir: önbellekteki LigDurum yeniden okunsun
            Reklam.Yenile();   // 2026-11-08: buluttan gelen defter Reklamsız taşıyabilir
        }

        // Seçilen lig metnini yerele koyar. Dönüş: yereldeki değişti. Yukle'de Ac buluttakini yazdıktan sonra çağrılır: orada true,
        // yerelin daha yeni ligi geri kondu ve bulut güncellenmeli demektir.
        static bool LigYerlestir(string lig)
        {
            if (string.IsNullOrEmpty(lig) || lig == Metin(Lig.ANAHTAR)) return false;
            PlayerPrefs.SetString(Lig.ANAHTAR, lig); return true;
        }

        public static void Yaz()
        {
            if (!Var) return;
            string b = Oku();
            // Bulut öndeyse ya da başka cihazın satın alması varsa ezme (BulutKayit.Yazilabilir); sonraki açılış düzeltir.
            if (!BulutKayit.Yazilabilir(Metin("tuytop_ekonomi"), b, Metin(TuyDukkan.ANAHTAR))) return;
            // 2026-12-14: oturum içinde başka cihaz daha çok dereceli maç yazdıysa onun ligi alınır, bu cihazın eski kopyası ezmez.
            string lig = BulutKayit.LigSec(Metin(Lig.ANAHTAR), b);
            if (!string.IsNullOrEmpty(lig) && lig != Metin(Lig.ANAHTAR)) { PlayerPrefs.SetString(Lig.ANAHTAR, lig); PlayerPrefs.Save(); Derece.Unut(); }
            string g = BulutKayit.Goruntu(Metin, Sayi); if (g == null || g == sonYazilan) return;
            Gonder(g); sonYazilan = g;
        }
    }
}
