// Cihaza göre kalite (2026-10-26, yasin: "performansta her telefonda akıcı çalışacak şekilde olmalı"). Üç basamak:
//   2 yüksek: 4× MSAA, yumuşak gölge, gölge mesafesi 40 m, yerel çözünürlük; maçta son işlem (SonIslem: ışık/pano parlaması,
//             renk ayarı, hafif vinyet; 2026-12-19). 1 ve 0'da son işlem yok.
//   1 orta  : 2× MSAA, sert gölge, 25 m, çözünürlük ×0,85
//   0 düşük : MSAA yok, gerçek zamanlı gölge yok (oyuncuların disk gölgesi kalır), 2 kemik ağırlık, çözünürlük ×0,7
//             (2026-10-27: açılışta 0 ise mip'li dokular yarı çözünürlük; gölge haritası 2'de yüksek, 1'de orta, kararlı sığdırma)
// Başlangıç basamağı donanımdan (bellek, çekirdek, GPU belleği) tahmin edilir; maç sırasında son 3 sn'nin ortalama kare
// süresi 1/50 sn'yi aşarsa bir basamak iner (en çok 5 sn'de bir), 20 sn boyunca 1/58'in altında kalırsa bir basamak çıkar
// (başlangıç basamağının üstüne çıkmaz). Çözünürlük yalnız inişte değişir: her geçişte yeniden boyutlama takılma yapar.
// Ekran turunda (-bsekran, yazılım GL) uyum kapalı ve basamak 2: kareler yavaş ama görüntü tam kalitede ölçülsün.
// Kare hızı (2026-10-26, yasin Ar-Ge önerisi "ekle": ProMotion'da maç 120 Hz, şartlı): yalnız maç/antrenman oynanırken,
// en üst basamakta (ve cihazın tavanı da en üstse), düşük güç modu kapalıyken, ekran ≥ 90 Hz ise ekranın hızı (en çok 120);
// menü, duraklat ve maç sonu 60. 120'de son 3 sn ortalaması 1/100 sn'yi aşarsa oturum boyunca 60'a döner (kalite inmeden);
// ısınıp basamak inerse de 60. Ayar seçeneği yok. Benzetim kare hızından bağımsız: tool/unity_test/KareHizi.cs aynı
// tohumlarla 60/120 Hz'i karşılaştırır (400 maç: galibiyet %87,5 / %90,3, ralli 17,97 / 18,04; fark gürültü içinde).
// 2026-12-22: bu 3 sn'lik ortalamalar KESİK (en uzun 3 kare sayılmaz, Core/KareTempo; perde kapalıyken hiç sayılmaz) ve menünün
// 120'yi tutamaması yalnız menüyü bir dakika 60'a indirir; maç kararı eskisi gibi oturumluk.
using UnityEngine;

namespace BirdieSmash.Game
{
    public class Kalite : MonoBehaviour
    {
        public static int Basamak { get; private set; } = 2;
        // 2026-11-12 (inceleme 00:05 #3, ikinci inceleme): gölge mesafesi 40/25 m sabitti, kort 13,4 m. Tek kademe StableFit gölge
        // haritasını o mesafeyi saran küreye yaydığı için figür gölgesi gereksiz bulanıktı. Kadraj çözülünce (FitCamera) kameradan en
        // uzak kort köşesine uzaklık + pay buraya yazılır; basamak tavanı (40/25) üst sınır kalır. 0 = henüz kadraj yok, tavan.
        // İlk incelemenin "kamera eğilince uzak dipte kesilir" kaygısı: takip/giriş/zafer kamerası konumu uzaklaştırmaz (eğim yalnız
        // döndürür, zafer yaklaşır); pay 2,5 m figür boyunu da kapsar.
        static float kadrajGolge;
        static float GolgeMesafe(int b) { float tavan = b == 2 ? 40 : 25; return kadrajGolge > 0 ? Mathf.Min(tavan, kadrajGolge) : tavan; }
        public static void KadrajGolge(float d) { kadrajGolge = d; QualitySettings.shadowDistance = GolgeMesafe(Basamak); }
        int tavan; float inisBekle, iyiSure; readonly BirdieSmash.Core.KareTempo tempo = new BirdieSmash.Core.KareTempo(), tempoY = new BirdieSmash.Core.KareTempo(); bool sonYuksek; int natW, natH; Camera cam; public static bool Kilitli;
        GameRoot root; bool yuksekKapali; float menuKapaliT = -99; const float MENU_KAPALI = 60; float gucBak; bool dusukGuc;
        // Isıl tavan (2026-11-11 inceleme, fikir 21:05 #3; 6 Kas'ta "ısınma geri bildirimi gelirse" diye bekletilmişti, yasin 11 Kas
        // "performans ilerletmeleri de içerilmeli"): sıcakta (2) 120 Hz kapanır ve basamak tavanı bir iner, kritikte (3) basamak 0
        // (gölge yok, çözünürlük ×.7). Isı 30 sn normal/ılık kalınca tavan kalkar, basamak eski "20 sn iyi kare" yoluyla kendisi
        // çıkar. İniş de Iste() üzerinden: ralli sürerken bekler (O5 kuralı).
        public static int TestHedef;
        public static int Isil { get; private set; } int isilTavan = 2; float isilIyi;
        static int EkranHz()
        {
#if UNITY_2022_2_OR_NEWER
            return (int)System.Math.Round(Screen.currentResolution.refreshRateRatio.value);
#else
            return Screen.currentResolution.refreshRate;
#endif
        }
        void KareHedefi()
        {
            gucBak -= Time.unscaledDeltaTime; if (gucBak <= 0) { gucBak = 5; dusukGuc = Yerel.DusukGuc(); IsilBak(); }
            bool oyunda = root != null && root.ekran == Ekran.Oyun && !root.paused;
            // Menü yalnız hareket sürerken yüksek hızda (2026-10-28, yasin "her yerde smooth"): kaydırma, sürükleme, USS geçişi
            // ya da perde HAREKET_SURE içinde olduysa ProMotion'da 120, durunca 60 (pil). Durağan menü eskisi gibi 60.
            // 2026-11-29 (yasin: "titrer kasar gibi kayıyor"): parmak ekranda durunca (yavaş kaydırmada duraklama) 0,5 sn sonra 60'a
            // iniyor, parmak yeniden kıpırdayınca 120'ye çıkıyordu; iOS her geçişte kare temposunu yeniden kurar, kaydırma sarsılır.
            // Parmak ekrandayken (Basili) hız düşmez; bırakınca HAREKET_SURE 1,5 sn: fiskeler arası 60'a inip geri çıkmaz.
            if (Basili && (oyunda || Time.unscaledTime - hareketSon > 5f)) Basili = false;   // bırakış olayı kaçarsa (sahne değişimi) takılı kalmasın
            bool menuHareket = !oyunda && (Basili || Time.unscaledTime - hareketSon < HAREKET_SURE || Time.unscaledTime - canliSon < HAREKET_SURE);
            int hz = EkranHz(), hedef = 60;
            if ((oyunda || menuHareket && Time.unscaledTime - menuKapaliT > MENU_KAPALI) && !Kilitli && !yuksekKapali && !dusukGuc && Isil < 2 && Basamak == 2 && tavan == 2 && hz >= 90) hedef = Mathf.Min(120, hz);
            if (root != null && root.Sinema && Application.targetFrameRate >= 60) hedef = Application.targetFrameRate;   // 2026-12-25: tekrar ve sevinçte hız değişmez (iOS kare temposunu yeniden kurar, çekim takılır)
            if (TestHedef > 0) hedef = TestHedef;   // ekran turu titreme ölçümü (EkranTuruTitreme)
            if (Application.targetFrameRate != hedef) { Cokme.Olay("hedef kare " + Application.targetFrameRate + " → " + hedef); Application.targetFrameRate = hedef; }
            // Duraklatmada çizim yarı hızda (2026-11-07 inceleme, fikir 00:03 #4 küçültülmüş): sahne donuk ama kort, tribün ve gölge
            // her kare yeniden çiziliyordu. renderFrameInterval 2 = 30 fps çizim, Update/dokunuş 60 Hz kalır; duraklat menüsüne
            // dokunulunca (Hareket) hemen tam hıza döner. Menüde "8 sn dokunulmazsa" yapılmadı: canlı afiş 30'da kesik görünebilir.
            // 2026-11-14 inceleme (fikir 12:05 #3): menüde de, 3B hareketli öğe görünmüyorken (VS afişi Oyna'da, Dolap vitrini
            // Soyunma'da kapalı) MENU_DURGUN boyunca hiçbir dokunuş/kaydırma/USS geçişi olmadıysa çizim yarı hızda (Kariyer, Profil,
            // Atölye, sayfalar). Eşik 0,5 sn değil 3 sn: ScrollView ataletle dokunuşsuz kayar, 3 sn'de durmuş olur; afişin kesik
            // görünme kaygısı (7 Kas) afiş açıkken bu kural uygulanmadığı için geçerli. Dokunuş anında tam hıza döndürür.
            // 2026-11-23 inceleme (fikir 12:06 #2): ödül anları (seviye, tur töreni, tüy uçuşu) Canli() çağırır; dokunuşsuz 3 sn
            // sonra açılan seviye anı yarı hızda çizilmesin diye Canli de durgunluğu bozar.
            // 2026-11-27 KAPANDI (yasin'in kaydı: Sonsuz rallide smaç kaydırması sistem hareketine takılıp oyun duraklayınca ekran
            // donup saniyede 30 kez siyah yanıp söndü, duraklat menüsü hiç çizilmedi, uygulamadan çıkıp dönmek düzeltmedi). iPhone'da
            // (Metal, ProMotion) renderFrameInterval 2 atlanan karelerde boş drawable sunuyor; Linux CI turu bunu göstermiyordu.
            // Yarı hızlı çizim tümüyle kalktı: tasarruf küçüktü (duran sahne), bedeli oyunun donmuş görünmesi. Hedef kare hızı
            // (60/120, yukarısı) pil tasarrufunu taşımaya devam eder. Yukarıdaki 7 ve 14 Kas notları karar geçmişidir.
            const int aralik = 1;
            if (UnityEngine.Rendering.OnDemandRendering.renderFrameInterval != aralik) UnityEngine.Rendering.OnDemandRendering.renderFrameInterval = aralik;
        }

        void IsilBak()
        {
            if (Kilitli) return;
            Isil = Yerel.Isil();
            int t = Isil >= 3 ? 0 : Isil == 2 ? Mathf.Max(0, tavan - 1) : tavan;
            if (t < isilTavan) { isilTavan = t; isilIyi = 0; if (Basamak > t) Iste(t, true); }
            else if (t > isilTavan) { isilIyi += 5; if (isilIyi >= 30) { isilTavan = t; isilIyi = 0; } }
            else isilIyi = 0;
        }

        // 2026-11-30 (yasin, 1.0 öncesi, ikinci şikâyet): HAREKET_SURE 1,5 sn iken menüde gezinirken (okuma, düşünme) hız sık sık
        // 60'a inip ilk dokunuşta 120'ye çıkıyordu; iOS her geçişte kare temposunu yeniden kurar ve kaydırmanın ilk kareleri
        // sarsılır. Ayrıca ScrollView fiske hızını olay başına kaymadan ölçer: hız değişince aynı fiske farklı uzaklığa gider.
        // 8 sn: menüde gezinme boyunca 120'de sabit, uzun duruşta (pil) 60. Ağır iş eşiği AGIR_BEKLE ayrı, değişmedi.
        const float HAREKET_SURE = 8f, MENU_DURGUN = 3f; static float hareketSon = -99; public static bool Basili;
        // Menü bir şey kıpırdattığında çağırır (UiKok: dokunma/sürükleme/tekerlek/USS geçişi; Hud: perde).
        public static void Hareket() { hareketSon = Time.unscaledTime; }
        // 2026-11-19 (yasin: "sevinç hareketlerinin fps'lerini yükseltelim"): sevinç maç sonunda (Bitti) ve Dolap önizlemesinde
        // menü sayılıyordu, dokunulmadıkça 60 Hz'de kalıyordu; ProMotion'da kollar ve dans kesik görünüyordu. Sevinç oynarken
        // her kare çağrılır, hız yüksek basamağın koşullarıyla (ısı, düşük güç, basamak 2, ≥ 90 Hz) 120'ye çıkar. Hareket()'ten
        // ayrı: MenuDurgun'u bozmaz (Sfx ses sentezi sırası menü kıpırdamasını bekler, sevinci değil).
        public static void Canli() { canliSon = Time.unscaledTime; }
        static float canliSon = -99;
        // Menü son HAREKET_SURE içinde kıpırdamadı mı (Sfx ek ses sırası bunu bekler: kaydırma sırasında sentez yok, 2026-11-12).
        // 2026-11-29 (yasin: "sayfalarda kaydırırken kasıyor gibi"): eşik HAREKET_SURE (0,5 sn) idi. Kaydırırken iki fiske arası çoğu
        // zaman 0,5 sn'yi geçer; ağır işler (portre çizimi, Atölye arka plan kurulumu, vitrin RT'si, ses sentezi) tam o aralığa
        // düşüp bir sonraki dokunuşun ilk karelerini geciktiriyordu. Ağır iş artık 1,5 sn hiç kıpırtı olmayınca; 120 Hz eşiği aynı.
        const float AGIR_BEKLE = 1.5f;
        public static bool MenuDurgun { get { return !Basili && Time.unscaledTime - hareketSon >= AGIR_BEKLE; } }

        public static Kalite Kur(GameObject g, Camera cam)
        {
            var k = g.AddComponent<Kalite>(); k.cam = cam; k.root = g.GetComponent<GameRoot>(); k.natW = Screen.width; k.natH = Screen.height;
            int b = 2; int mem = SystemInfo.systemMemorySize, cek = SystemInfo.processorCount, gpu = SystemInfo.graphicsMemorySize;
            if (mem > 0 && mem < 2500 || cek <= 4) b = 1;
            if (mem > 0 && mem < 1800 || cek <= 2 || gpu > 0 && gpu < 400) b = 0;
            Kilitli = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-bsekran") >= 0; if (Kilitli) b = 2;
            k.tavan = b; k.isilTavan = b; k.Uygula(b, true);
            SesArabellek(b);
            // Düşük basamakta (2 çekirdek ya da < 1,8 GB: iPhone 6s/SE 1. nesil) mip'li dokular yarı çözünürlükte yüklenir: 1024'lük
            // atlas 512 olur, doku belleği ~¼. Yalnız açılışta: oturum içinde değişirse bütün dokular yeniden yüklenir (takılma).
            if (b == 0) MipSiniri(1);
            SonIslem.Kur(cam, k.root);   // 2026-12-19: bloom + LUT + vinyet, yalnız basamak 2 ve maçta (SonIslem.Denetle)
            return k;
        }
        static void MipSiniri(int n)
        {
#if UNITY_2022_2_OR_NEWER
            QualitySettings.globalTextureMipmapLimit = n;
#else
            QualitySettings.masterTextureLimit = n;
#endif
        }
        // Ekran turu tanısı (2026-10-27): uygulanan kalite.
        // Ses arabelleği (2026-11-06 inceleme #2): vuruş sesi önceden sentezli ve PlayOneShot ile çalıyor, kalan gecikme DSP
        // arabelleğinde; titreşim yerel çağrıyla anında geldiği için ses bir arabellek kadar geride kalıyordu. AudioManager.asset
        // depoda yok (varsayılan). İlk ses çalmadan (Sfx.Build'den önce) 256 örneğe iner (48 kHz'de ~5 ms); zayıf cihazda (basamak 0)
        // çıtırtı riski yüzünden dokunulmaz. Değer tanı satırında, ekran turunda ve TestFlight'ta okunur.
        static void SesArabellek(int b)
        {
            if (b == 0 || Kilitli) return;
            var c = AudioSettings.GetConfiguration(); if (c.dspBufferSize > 0 && c.dspBufferSize <= 256) return;
            c.dspBufferSize = 256; AudioSettings.Reset(c);
        }

        // 2026-11-12 (inceleme, fikir 2a): kortun üç tavan spotu piksel ışık mı köşe ışığı mı, cihazda önce ölçülür; pişirme kararı bu satıra bakar.
        public static string Tani
        {
            get
            {
                return "basamak " + Basamak + " · MSAA " + QualitySettings.antiAliasing + " · gölge " + QualitySettings.shadows + " " + QualitySettings.shadowResolution + " " + QualitySettings.shadowDistance.ToString("0.0") + " m · piksel ışık " + QualitySettings.pixelLightCount + " · aniso "
                    + QualitySettings.anisotropicFiltering + " · kemik " + QualitySettings.skinWeights + " · hedef " + Application.targetFrameRate + " fps · vSync " + QualitySettings.vSyncCount
                    + " · çözünürlük " + Screen.width + "x" + Screen.height + " · bellek " + SystemInfo.systemMemorySize + " MB · çekirdek " + SystemInfo.processorCount + " · ses " + AudioSettings.GetConfiguration().dspBufferSize + "/" + AudioSettings.outputSampleRate + " Hz · menü sesi " + Sfx.UiTani + " · ısı " + Isil
                    + " · GC artımlı " + (UnityEngine.Scripting.GarbageCollector.isIncremental ? "evet" : "hayır")
                    + " · renk uzayı " + QualitySettings.activeColorSpace + " · son işlem " + SonIslem.Durum;   // 2026-12-19   // 2026-11-12 (fikir 12:05 #5): CiBuild ayarını cihazda doğrular
            }
        }

        void Uygula(int b, bool cozunurluk)
        {
            Basamak = b;
            QualitySettings.antiAliasing = b == 2 ? 4 : b == 1 ? 2 : 0; if (cam != null) cam.allowMSAA = b > 0;
            QualitySettings.shadows = b == 2 ? ShadowQuality.All : b == 1 ? ShadowQuality.HardOnly : ShadowQuality.Disable;
            QualitySettings.shadowDistance = GolgeMesafe(b); QualitySettings.shadowCascades = 1;
            QualitySettings.skinWeights = b == 0 ? SkinWeights.TwoBones : SkinWeights.FourBones;
            // 2026-10-27 performans turu 2: gölge haritası boyu ve izdüşümü açıkça (depoda QualitySettings.asset yok; Unity'nin
            // iOS varsayılan düzeyi neyse oydu). Kamera artık topu izleyip eğiliyor: kararlı sığdırma (StableFit) gölge kenarının
            // kamera dönerken titremesini keser; 2'de yüksek (yumuşak kenar daha az bulanık), 1'de orta. Anizotropi doku başına
            // (ahşap zemin 4×, file 4×); 0'da kapalı.
            QualitySettings.shadowResolution = b == 2 ? ShadowResolution.High : ShadowResolution.Medium; QualitySettings.shadowProjection = ShadowProjection.StableFit;
            QualitySettings.anisotropicFiltering = b > 0 ? AnisotropicFiltering.Enable : AnisotropicFiltering.Disable;
            if (cozunurluk && !Application.isEditor && natW > 0)
            {
                float s = b == 2 ? 1 : b == 1 ? .85f : .7f;
                Screen.SetResolution(Mathf.RoundToInt(natW * s), Mathf.RoundToInt(natH * s), Screen.fullScreenMode);
            }
        }

        // 2026-10-31 (Unity incelemesi O5): basamak değişimi Screen.SetResolution ve MSAA'yı değiştirir; ralli sürerken bu bir
        // kare takılma ve görüntü sıçraması demek (tam da oyuncunun topa baktığı an). Ralli sürüyorsa istek bekletilir ve sayı
        // arasında, duraklatmada ya da menüde uygulanır. Bekleyen istek varken yenisi gelirse son istek geçerli.
        int bekleyenB = -1; bool bekleyenCoz;
        bool RalliSuruyor { get { var M = root != null ? root.match : null; return root != null && root.ekran == Ekran.Oyun && !root.paused && M != null && !M.between && M.s != null; } }
        // 2026-12-25 (yasin: sevinçte "ana plana geçerken" takılma): ralli boyunca bekletilen basamak tam maçı bitiren sayıda, yani sevinç başlarken
        // uygulanıyordu; yakın çekimin ağır kareleri de basamağı sevincin ortasında indirebiliyordu. Tekrar ve sevinç de ralli gibi bekletir.
        bool Mesgul { get { return RalliSuruyor || root != null && root.Sinema; } }
        void Iste(int b, bool cozunurluk)
        {
            if (!Mesgul) { Uygula(b, cozunurluk); bekleyenB = -1; return; }
            bekleyenCoz = bekleyenB >= 0 ? bekleyenCoz || cozunurluk : cozunurluk; bekleyenB = b;
        }

        void Update()
        {
            KareHedefi(); SonIslem.Denetle();
            if (Kilitli) return;
            if (bekleyenB >= 0 && !Mesgul) { Uygula(bekleyenB, bekleyenCoz); bekleyenB = -1; }
            float dt = Time.unscaledDeltaTime; if (dt <= 0 || dt > .5f) return;   // arka plandan dönüş gibi tek uzun kareleri sayma
            inisBekle -= dt;
            // Yüksek hız kareleri ayrı ortalanır: menü 120 ile 60 arasında gidip gelince karışık pencere (60'ın 16,7 ms'si)
            // 120'yi tutamıyor sanıp maçta da kapatırdı. Hedef değiştiği kare iki tarafa da sayılmaz (geçiş karesi).
            bool yuksek = Application.targetFrameRate > 60; if (yuksek != sonYuksek) { sonYuksek = yuksek; tempoY.Sifirla(); return; }
            // 2026-12-22 akıcılık denetimi: ikisi de kesik ortalama (Core/KareTempo): perde altı kurulum, sayfa kurulumu, portre çizimi gibi tek
            // uzun kareler "bu telefon tutamıyor" sayılmaz. Perde kapalıyken (maç kuruluyor) kareler hiç sayılmaz. Menünün 120'yi
            // tutamaması maçı da oturum boyu 60'a kilitliyordu: menü kararı yalnız menüyü, bir dakikalığına etkiler; maç kararı eskisi gibi oturumluk.
            float ort;
            if (root != null && (root.Sinema || root.HudKatman != null && root.HudKatman.PerdeKapali)) { tempo.Sifirla(); tempoY.Sifirla(); return; }
            if (yuksek)
            {
                if (!tempoY.Ekle(dt, out ort)) return;
                if (ort > 1 / 100f) { if (root != null && root.ekran == Ekran.Oyun && !root.paused) yuksekKapali = true; else menuKapaliT = Time.unscaledTime; }   // 120'yi tutamıyor: 60'a dön, kaliteye dokunma
                return;
            }
            if (!tempo.Ekle(dt, out ort)) return;
            if (ort > 1 / 50f && Basamak > 0 && inisBekle <= 0) { Iste(Basamak - 1, true); inisBekle = 5; iyiSure = 0; return; }
            if (ort < 1 / 58f) { iyiSure += 3; if (iyiSure >= 20 && Basamak < Mathf.Min(tavan, isilTavan)) { Iste(Basamak + 1, false); iyiSure = 0; } }
            else iyiSure = 0;
        }
    }
}
