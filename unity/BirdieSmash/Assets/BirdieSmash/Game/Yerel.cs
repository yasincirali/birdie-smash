// Yerel (iOS) hizmetler: Assets/Plugins/iOS/BirdieYerel.mm. Editor'de ve iOS dışında sessiz geçer (Android hattı yok;
// Android'de uzun desen tek Handheld.Vibrate'e düşer).
// Titreşim (HTML HAP + hap() + hapHit, 2026-10-25 eşitlik turu): desenler HTML'deki sayıların birebir kopyası; kabuk
// her darbeyi süresine göre heavy/medium/light/selection'a çeviriyordu, .mm aynısını yapar. Hareketi azalt açıkken
// yalnız sayı sonucu (win/lose) titrer, vuruş titremez (HTML ile aynı). Rakibin vuruşu titremez (o raket senin elinde
// değil); yalnız rakibin smacında kısa bir tık.
using System.Collections.Generic;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace BirdieSmash.Game
{
    public static class Yerel
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void BirdieTitresim(int[] desen, int n);
        [DllImport("__Internal")] static extern float BirdieYaziOlcek();
        [DllImport("__Internal")] static extern int BirdieHareketAzalt();
        [DllImport("__Internal")] static extern int BirdieDusukGuc();
        [DllImport("__Internal")] static extern int BirdieIsil();
        [DllImport("__Internal")] static extern int BirdieDigerSesCaliyor();
        [DllImport("__Internal")] static extern void BirdiePaylas(string metin);
        [DllImport("__Internal")] static extern void BirdiePaylasGorsel(string yol, string metin);
        [DllImport("__Internal")] static extern string BirdieTercihDil();
        [DllImport("__Internal")] static extern float BirdieAcilisSure();
        [DllImport("__Internal")] static extern void BirdieAcilisBitir();
        [DllImport("__Internal")] static extern void BirdieAcilisGoster(float aci, float topGecikme, string yazi, float yaziOlcek);
#endif
        static readonly Dictionary<string, int[]> HAP = new Dictionary<string, int[]> {
            {"tick",new[]{8}},{"hit",new[]{14}},{"perfect",new[]{16,10,28}},{"smash",new[]{35,15,55}},{"jump",new[]{45,20,30,20,80}},
            {"kill",new[]{30,10,50}},{"net",new[]{20,30,20}},{"win",new[]{20,40,20,40,90}},{"lose",new[]{60}},
            {"flow",new[]{10,30,10,30,10,30,70}},{"ralli",new[]{12,30,12}},{"kalp",new[]{28,110,42}},{"hawk",new[]{6,40,6,40,6}},{"poor",new[]{8,20,8}}};

        // "ralli" (2026-11-07): ralli SÜRERKEN olan olaylar (akış, okudun, görev tamam) kısa iki tık (~55 ms). Uzun "flow" (~190 ms)
        // rakibin geri vuruşundan sonra gelen kendi vuruş tıkımızı örtüyordu; flow yalnız ralli dışındaki büyük anlarda kalır
        // (seviye, tur finali, rekor). Bir anlam = bir desen.
        // Titreşimin tek kapısı Ayar.titresim (İnceleme turu 2026-11-10 17:08 #2): HTML hap(k) hareketi azaltta yalnız win/lose
        // çalıyordu; sistemde Hareketi Azalt açık herkes Titreşim anahtarı açıkken bile hiçbir vuruşu hissetmiyordu. HIG:
        // Reduce Motion görsel hareket içindir (sarsıntı, yakınlaşma, paralaks), titreşimin kendi anahtarı var (2026-11-07).
        public static void Hap(string k)
        {
            int[] p; if (!HAP.TryGetValue(k, out p)) return; Cal(p);
        }
        // HTML hapHit(o): benim vuruşum; süre türe, doku tel gerginliğine göre (Sfx.Desen)
        public static void Vurus(string type, string q, bool slice)
        {
            if (Ayar.gear == null) return; Cal(Sfx.Desen(type, q, slice, Ayar.gear.tel));
        }
        // Titreşim anahtarı (2026-11-07, HIG Playing haptics + muadillerde ses/müzik/titreşim üç ayrı anahtar): titreşimi
        // kapatmanın tek yolu "Hareketi azalt"tı, o da sarsıntı/yakınlaşmayı, yani arcade hissini götürüyordu. Tek kapı burada;
        // 10 Kas'tan beri Hareketi azalt titreşimi kesmez (yukarıda). Ses + görüntü her olayı taşıdığı için anlam kaybolmaz.
        static void Cal(int[] p)
        {
            if (p == null || p.Length == 0 || !Ayar.titresim) return;
#if UNITY_IOS && !UNITY_EDITOR
            try { BirdieTitresim(p, p.Length); } catch { }
#elif UNITY_ANDROID && !UNITY_EDITOR
            int top = 0; for (int i = 0; i < p.Length; i += 2) top += p[i]; if (top >= 22) Handheld.Vibrate();
#endif
        }
        // Dynamic Type oranı (gövde metni / 17 pt); Editor'de 1.
        public static float YaziOlcek()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { float k = BirdieYaziOlcek(); return k > 0 ? k : 1; } catch { return 1; }
#else
            return 1;
#endif
        }
        // Motor açılmadan gösterilen yerel açılış perdesi (Plugins/iOS/BirdieAcilis.mm): açıldığından beri geçen süre (sn),
        // kapalıysa −1. Hud perde açısını ve Yukleyici top fazını bundan yazar ki devirde görüntü kaymasın. Editor'de hep −1.
        static bool acilisBitti;
        public static float AcilisSure()
        {
            if (acilisBitti) return -1;
#if UNITY_IOS && !UNITY_EDITOR
            try { float t = BirdieAcilisSure(); if (t < 0) acilisBitti = true; return t; } catch { acilisBitti = true; return -1; }
#else
            acilisBitti = true; return -1;
#endif
        }
        public static void AcilisBitir()
        {
            if (acilisBitti) return; acilisBitti = true;
#if UNITY_IOS && !UNITY_EDITOR
            try { BirdieAcilisBitir(); } catch { }
#endif
        }
        // Maça geçiş (2026-10-31 akşam, yasin "maça geçiş anı ... takılma olmamalı"): Hud perdesi kapandığı karede aynı perde
        // yerel katmanda aynı açıyla açılır; maç kurulurken ana iş parçacığı dursa da halkalar render sunucusunda döner. Top ve
        // "Hazırlanıyor…" topGecikme sn sonra (Hud perdeBek ile aynı .6 sn). Unity perdeyi açarken AcilisBitir kaldırır.
        // iOS dışında (Editor, CI ekran turu) bir şey yapmaz: Unity perdesi eskisi gibi tek başına çizer.
        public static void PerdeGoster(float aci, float topGecikme, string yazi, float yaziOlcek)
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { BirdieAcilisGoster(aci, topGecikme, yazi, yaziOlcek); acilisBitti = false; } catch { }
#endif
        }
        // Başka uygulama ses çalıyor mu (menü müziği başlamasın; Sfx.MuzikIsle). Editor'de ve iOS dışında hayır.
        public static bool DigerSesCaliyor()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { return BirdieDigerSesCaliyor() == 1; } catch { return false; }
#else
            return false;
#endif
        }
        // Sistem paylaş sayfası (2026-11-05): yalnız iOS cihazında; düğme PaylasVar değilse hiç çizilmez.
        public static bool PaylasVar
        {
#if UNITY_IOS && !UNITY_EDITOR
            get { return true; }
#else
            get { return EkranTuru.Acik; }   // 2026-12-20: ekran turu karede Paylaş simgesini görsün (dokunuş paylaşmaz)
#endif
        }
        public static void Paylas(string metin)
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { BirdiePaylas(metin); } catch { }
#endif
        }
        // Görsel sonuç kartı (2026-12-20, Game/SonucKarti): PNG dosyası + tek satır yazı aynı paylaş sayfasına. Resim okunamazsa
        // .mm yalnız yazıyı verir. iOS dışında hiçbir şey yapmaz (ekran turu kartı dosyaya yazar, paylaşmaz).
        public static void PaylasGorsel(string yol, string metin)
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { BirdiePaylasGorsel(yol, metin); } catch { }
#endif
        }
        // iOS'un bu uygulama için seçtiği dil (Ayarlar › Birdie Smash › Dil ya da sistem dili sırası), ör. "ms-MY", "zh-Hant-TW".
        // CFBundleLocalizations'taki dillerden biri döner; başka platformda boş (Ayar.SistemDil SystemLanguage'a düşer).
        public static string TercihDil()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { return BirdieTercihDil(); } catch { return ""; }
#else
            return "";
#endif
        }
        public static bool HareketAzalt()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { return BirdieHareketAzalt() == 1; } catch { return false; }
#else
            return false;
#endif
        }
        // iOS düşük güç modu; iOS dışında hep kapalı.
        public static bool DusukGuc()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { return BirdieDusukGuc() == 1; } catch { return false; }
#else
            return false;
#endif
        }
        // iOS ısıl durumu (NSProcessInfoThermalState 0–3); iOS dışında hep 0.
        public static int Isil()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { return BirdieIsil(); } catch { return 0; }
#else
            return 0;
#endif
        }
    }
}
