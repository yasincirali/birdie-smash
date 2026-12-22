// TestFlight hattının Unity yolu (2026-10-24, yasin: "Unity ile değiştirelim menüleri ve tüm oyunu"):
// game-ci/unity-builder bu yöntemi `buildMethod` ile çağırır, çıktı Xcode projesidir; imzalama, build numarası
// ve yükleme macOS'ta fastlane `beta_unity` lane'indedir (Unity tarafı App Store Connect'i görmez).
// Neden ayarlar burada, ProjectSettings.asset'te değil: depoda ProjectSettings.asset yok (Unity ilk açılışta
// varsayılanla üretir); elle yazılmış bir asset Unity sürümüyle uyuşmazsa sessizce bozulur. Build anında
// PlayerSettings koddan yazılır ki CI'daki taze kopya ile yasin'ın Editor'ü aynı sonucu versin.
// Info.plist'e ITSAppUsesNonExemptEncryption=false burada da yazılır (fastlane ayrıca yazar): anahtar yoksa
// build App Store Connect'te "Missing Compliance"ta bekler, test edilemez.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BirdieSmash.EditorTools
{
    public static class CiBuild
    {
        const string Bundle = "com.birdiesmash.app";
        // Renk uzayı (2026-12-19, son işlem için açık seçim; DemoKurulum.RenkUzayi uygular). Ölçüm (ekran turu r414, Kalite.Tani):
        // ProjectSettings.asset depoda olmadığı için oyun bugüne dek Unity varsayılanı Gamma ile çıkıyordu; bütün renkler (saha
        // hex'leri, forma, menü 3B sahnesi, ışık şiddetleri) Gamma'da gözle ayarlandı. Linear'a geçiş hepsini aydınlatıp
        // soldururdu (orta tonlar ~%20 açılır) ve her ekranın yeniden ayarı demekti: en az riskli yol Gamma'yı açıkça yazmak.
        // Son işlem gölgelendiricisi iki uzayda da doğru çalışır (UNITY_COLORSPACE_GAMMA); Linear geçişi ayrı bir karardır.
        public const ColorSpace RENK_UZAYI = ColorSpace.Gamma;
        const string Icon = "Assets/BirdieSmash/Icon/AppIcon.png";   // Flutter ikonunun kopyası (ios/Runner/.../Icon-App-1024x1024@1x.png)

        // unity-builder: -customBuildPath <workspace>/build/iOS/iOS (klasör = Xcode projesi)
        // IL2CPP çökme izi (2026-10-29, Ar-Ge 3): `il2cpp --convert-to-cpp` runner'da ara sıra SIGSEGV ile düşüyor (25 Eki
        // run 45, 29 Eki PR #7 ilk derleme; ikisi de aynı commit'te yeniden denemede geçti). Unity hatayı tek günlük iletisinde
        // komut satırı + "Segmentation fault (core dumped)" olarak basar. İkisi aynı iletideyse build klasörünün yanına
        // il2cpp_cokme.txt yazılır; ios-testflight.yml yalnız bu dosya varsa bir kez yeniden dener. Derleme (C#) hatası bu
        // izi taşımaz, yeniden denenmez: gerçek hata gizlenmesin.
        static bool il2cppCokme;
        static void GunlukDinle(string msg, string iz, LogType tip)
        {
            if (tip == LogType.Log || tip == LogType.Warning || msg == null) return;
            if (msg.IndexOf("il2cpp", StringComparison.OrdinalIgnoreCase) >= 0 && msg.IndexOf("Segmentation fault", StringComparison.Ordinal) >= 0) il2cppCokme = true;
        }

        public static void iOS()
        {
            string path = Arg("-customBuildPath") ?? "build/iOS/iOS";
            Application.logMessageReceivedThreaded += GunlukDinle;
            try
            {
                DemoKurulum.Kur();   // sahne Assets/Scenes/Demo.unity + build listesi + shader/girdi ayarları (CI kopyası taze)
                DokuAyar.Denetle();  // 2026-10-27: her doku ASTC/boy/mip hedefinde mi (değilse yeniden içe aktarır, günlüğe satır basar)
                Ayarla(Arg("-buildVersion"));
                ReklamAyar();
                GameAnalyticsAyar(BuildTargetGroup.iOS, RuntimePlatform.IPhonePlayer);
                var opt = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = path, target = BuildTarget.iOS, targetGroup = BuildTargetGroup.iOS, options = BuildOptions.None
                };
                if (opt.scenes.Length == 0) throw new Exception("Build listesinde sahne yok (DemoKurulum.Kur)");
                var rep = BuildPipeline.BuildPlayer(opt);
                if (rep.summary.result != BuildResult.Succeeded) throw new Exception("BuildPlayer: " + rep.summary.result + ", hata " + rep.summary.totalErrors);
                PlistSifreleme(Path.Combine(path, "Info.plist")); PlistProMotion(Path.Combine(path, "Info.plist")); PlistOyunModu(Path.Combine(path, "Info.plist")); PlistReklam(Path.Combine(path, "Info.plist")); PlistArkadas(Path.Combine(path, "Info.plist"));
                IosYerellestirme(path);
                Debug.Log("Birdie Smash iOS Xcode projesi: " + path);
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("Birdie Smash CI build kırıldı: " + e);
                if (il2cppCokme)
                    try { File.WriteAllText(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)), "il2cpp_cokme.txt"), "il2cpp Segmentation fault\n"); Debug.Log("Birdie Smash: IL2CPP çökmesi işaretlendi (il2cpp_cokme.txt)"); }
                    catch (Exception e2) { Debug.LogWarning("il2cpp_cokme.txt yazılamadı: " + e2.Message); }
                EditorApplication.Exit(1);
            }
        }

        // Ekran görüntüsü hattı (unity-ekran.yml, 2026-10-25): aynı sahne Linux oyuncusu olarak (Mono, hızlı derleme);
        // CI xvfb altında `-bsekran` ile koşar (Game/EkranTuru). Mağazaya gitmez.
        public static void Linux()
        {
            try
            {
                string path = Arg("-customBuildPath") ?? "build/StandaloneLinux64/BirdieSmash";
                UgsBagla();
                DemoKurulum.Kur();
                DokuAyar.Denetle();  // ekran turu da aynı boy/mip/süzmeyle çizsin (ASTC yalnız iOS/Android'de; Linux'ta DXT)
                PlayerSettings.productName = "Birdie Smash"; PlayerSettings.companyName = "Birdie Smash";
#pragma warning disable 618
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
#pragma warning restore 618
                PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.resizableWindow = true;
                PlayerSettings.runInBackground = true;   // xvfb'de pencere yöneticisi yok, odak gelmez: yoksa oyuncu ilk karede durur (gdb: PlayerMain usleep)
                PlayerSettings.defaultScreenWidth = 590; PlayerSettings.defaultScreenHeight = 1278;
                var opt = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = path, target = BuildTarget.StandaloneLinux64, targetGroup = BuildTargetGroup.Standalone, options = BuildOptions.Development
                };
                var rep = BuildPipeline.BuildPlayer(opt);
                if (rep.summary.result != BuildResult.Succeeded) throw new Exception("BuildPlayer: " + rep.summary.result + ", hata " + rep.summary.totalErrors);
                Debug.Log("Birdie Smash Linux oyuncusu: " + path);
                EditorApplication.Exit(0);
            }
            catch (Exception e) { Debug.LogError("Birdie Smash Linux build kırıldı: " + e); EditorApplication.Exit(1); }
        }

        // Emülatör denemesi (unity-android.yml, 2026-11-20, yasin: "unity halini emulatorde ayağa kaldır"): PC'de Unity Editor yok,
        // Flutter kabuğu HTML oyununu açıyor. Aynı sahne debug imzalı APK olarak derlenir; mağazaya gitmez (Android hattı yok).
        // IL2CPP şart: ARM64/x86_64 Mono'da yok, emülatör imajı armeabi-v7a çalıştırmıyor. x86_64 emülatörde çevirisiz koşsun diye.
        public static void Android()
        {
            try
            {
                string path = Arg("-customBuildPath") ?? "build/Android/BirdieSmash.apk";
                DemoKurulum.Kur();
                DokuAyar.Denetle();
                Ayarla(Arg("-buildVersion"));
                ReklamAyar();
#pragma warning disable 618
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, Bundle);
                PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
#pragma warning restore 618
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
                EditorUserBuildSettings.buildAppBundle = false;
                var opt = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    locationPathName = path, target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android, options = BuildOptions.None
                };
                if (opt.scenes.Length == 0) throw new Exception("Build listesinde sahne yok (DemoKurulum.Kur)");
                var rep = BuildPipeline.BuildPlayer(opt);
                if (rep.summary.result != BuildResult.Succeeded) throw new Exception("BuildPlayer: " + rep.summary.result + ", hata " + rep.summary.totalErrors);
                Debug.Log("Birdie Smash Android APK: " + path);
                EditorApplication.Exit(0);
            }
            catch (Exception e) { Debug.LogError("Birdie Smash Android build kırıldı: " + e); EditorApplication.Exit(1); }
        }

        // UGS proje kimliği (2026-11-26, yasin: dashboard'da "birdie-smash"). Editor'da bağlama ProjectSettings.asset'te durur ve o dosya
        // repoda yok; CI'da Application.cloudProjectId boş kalır, UnityServices.InitializeAsync atar. Burada dosyaya serileştirme
        // üzerinden yazılır. Kimlik gizli değildir (istemci kodunda zaten bulunur).
        const string UgsProjeId = "d3c0e9f1-7c91-449d-9ea5-64a4827cf7aa";
        static void UgsBagla()
        {
            try
            {
                var o = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (o == null || o.Length == 0) { Debug.LogWarning("[CiBuild] UGS: ProjectSettings.asset bulunamadı"); return; }
                var so = new SerializedObject(o[0]); var p = so.FindProperty("cloudProjectId");
                if (p == null) { Debug.LogWarning("[CiBuild] UGS: cloudProjectId alanı yok"); return; }
                p.stringValue = UgsProjeId; so.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssets();
                Debug.Log("[CiBuild] UGS proje kimliği yazıldı");
            }
            catch (Exception e) { Debug.LogWarning("[CiBuild] UGS bağlanamadı: " + e.Message); }
        }

#pragma warning disable 618   // BuildTargetGroup imzaları Unity 6'da eski sayılır (uyarı); DemoKurulum ile aynı aile, 2021+ derler
        static void Ayarla(string surum)
        {
            UgsBagla();
            PlayerSettings.productName = "Birdie Smash"; PlayerSettings.companyName = "Birdie Smash";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, Bundle);
            // Sürüm adı ve build numarası fastlane'de Info.plist'e yeniden yazılır (TestFlight'taki son numara + 1);
            // buradaki değer yalnız yerel Editor build'i için anlamlı.
            if (!string.IsNullOrEmpty(surum) && surum != "none") PlayerSettings.bundleVersion = surum;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);   // iOS'ta zorunlu
            // 2026-11-11 (inceleme, fikir 20:05 #5a): IL2CPP C++ yapılandırması Master (Unity varsayılanı Release). Bağlantı anı
            // optimizasyonu Core simülasyonunu (Shuttle.Aim, PlanIntercept) ve OnGUI yolunu kod değişmeden hızlandırır, ikiliyi
            // küçültür; bedeli yalnız Xcode derleme süresi. Kod küçültme (ManagedStrippingLevel) bilerek varsayılanda: yansımayla
            // çağrılan IAP/AdMob kodu silinirse açılışta çöker; link.xml + TestFlight satın alma denemesiyle ayrı adım.
            PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.iOS, Il2CppCompilerConfiguration.Master);
            // 2026-11-29 (yasin: "boyutu küçültebiliyor muyuz telefonda kapladığı alanı"): yukarıdaki "ayrı adım" bu. Kod küçültme Low
            // (Unity'nin en temkinli budaması: yalnız hiç erişilmeyen derlemeleri ve türleri atar) + motor kodu budama. Yansımayla
            // çağrılan IAP, AdMob ve UGS derlemeleri Assets/link.xml ile tümüyle korunur. TestFlight'ta satın alma ve ödüllü reklam
            // denenir; açılışta çökme olursa önce link.xml'e eksik derleme eklenir, budama geri alınmaz.
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.iOS, ManagedStrippingLevel.Low);
            // 2026-12-12 (yasin: "App Store'da 140 MB… kaliteden ödün vermek istemiyoruz", "başla"): TF boyut dökümünde (Fastfile
            // boyut_raporu) telefona inen ~117 MB'ın 65,5 MB'ı UnityFramework (IL2CPP kodu + SDK'lar). Dokular zaten ASTC (DokuAyar),
            // animasyonlar Optimal (KarakterImport); kalan kaldıraç kod. OptimizeSize jenerik türler için ayrı C++ kopyası yerine
            // tam paylaşılan kodu üretir: ikili küçülür, içerik ve görüntü kalitesi değişmez. Bedeli jenerik ağırlıklı sıcak yolda
            // hafif yavaşlama; maç döngüsü ve Core ayırmasız düz dizilerle çalışır (5 Ara perf günü), ekran turu perf satırıyla izlenir.
            PlayerSettings.SetIl2CppCodeGeneration(UnityEditor.Build.NamedBuildTarget.iOS, UnityEditor.Build.Il2CppCodeGeneration.OptimizeSize);
            PlayerSettings.stripEngineCode = true;
            // Yalnız dikey (HTML kabuğuyla aynı): otomatik döndürme kapalı.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false; PlayerSettings.allowedAutorotateToLandscapeRight = false;
            // iPad'de dikey kilit için tam ekran şart (Apple: çoklu pencere destekleyen uygulama tüm yönleri ister).
            // 2026-10-26 (build 40, App Store Connect ITMS-90068): Unity varsayılanı iOS 13.0; Nisan 2027'den itibaren 15.0 altı
            // yüklenemez. Flutter hattı (ios/Runner.xcodeproj) zaten 15.0, iki hat aynı alt sınırı taşır.
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.requiresFullScreen = true;
            // İvmeölçer kapalı (2026-11-11 inceleme, fikir 21:05 #3): oyun eğim/sallama okumuyor; Unity iOS varsayılanı 60 Hz örnekleme
            // boşuna sensör ve pil harcıyordu. Eğimli bir özellik gelirse burası açılır.
            PlayerSettings.accelerometerFrequency = 0;
            // Artımlı çöp toplama açıkça (2026-11-12 inceleme, fikir 12:05 #5): ProjectSettings depoda olmadığı için mod oluşturulan
            // varsayılana kalıyordu. Kalite.Hareket menüyü 120 Hz'e (8,3 ms bütçe) çıkarabiliyor; artımlı değilse tek toplama birkaç kareyi
            // yutar, maç ortasında kaçan vuruş olur. Mod ekran turu perf satırında (Kalite.Tani "GC artımlı evet/hayır").
            PlayerSettings.gcIncremental = true;
            // Çökme raporu API'si (2026-11-11, TF'de maç içi çökme, kayıt yoktu): iOS yerel çökmesi bir sonraki açılışta
            // CrashReport.reports'tan okunur (Game/Cokme.cs); ek maliyeti yalnız çökme anında.
            PlayerSettings.enableCrashReportAPI = true;
            // Yalnız iPhone (2026-11-06 Ar-Ge 22:03 #1): Unity varsayılanı evrensel ikiliydi; iPad'de Kadraj tasarlanmış düzen değil,
            // son çare kaydırmayla çiziyor ve mağaza 13" iPad karesi istiyordu. Apple yayınlanmış uygulamadan cihaz ailesi kaldırmaya
            // izin vermez, eklemeye izin verir: 1.0 iPhone ile çıkar, iPad sahibi uyumluluk modunda aynı kadrajı oynar. iPad düzeni
            // ayrı karar (o zaman bu satır + iPad kareleri). Flutter yolu da aynı: ios/Runner TARGETED_DEVICE_FAMILY = 1.
            // 2026-11-19 (yasin: "Tablette tam ekran olmuyor"): uyumluluk modu iPad'de iPhone kadrajını küçük pencerede, siyah
            // kenarlarla açıyordu. Menüler (Duyarli .genis sütunu) ve Kadraj iPad oranını zaten çözüyor (ekran turu 768×1024),
            // evrensel ikiliye geçildi. Bedeli: mağaza 13" iPad karesi ister (OWNER adımı); aile sonradan kaldırılamaz.
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;   // imza fastlane match'ten; Xcode otomatik imzaya kalkışmasın
            PlayerSettings.statusBarHidden = true;
            // Oyuncunun kendi müziği susmasın (2026-10-30 menü müziği): Ambient oturum; menü müziği başka ses varken çalmaz (Yerel).
            PlayerSettings.muteOtherAudioSources = false;
            // Açılış (2026-10-26, yasin Ar-Ge önerisi "ekle"): Unity açılış ekranı kapalı (Unity 6 Personal'da serbest);
            // arka plan açılış perdesinin dış halkasıyla aynı renk (Hud PERDE_C[0,0] #a3234b), oyunun ilk karesine siyah
            // kare girmeden geçilsin. iOS açılış görüntüsü de aynı düz renk.
            // 2026-10-27'de yön C ile #1A1221'e çekilmişti; 2026-10-29 (yasin: "html zamanlarındaki gibi olmalı") perde yeniden
            // HTML'deki halkalı diskle açıldığı için açılış rengi yine dış halka #a3234b (Apple HIG: ilk kareyle aynı renk).
            // 2026-11-23 açılış A: perde Stadyum Pop mavisine geçti, açılış rengi yine dış halka (#2659BE = menü zemini).
            var perde = new Color(0x26 / 255f, 0x59 / 255f, 0xBE / 255f);
            PlayerSettings.SplashScreen.show = false; PlayerSettings.SplashScreen.showUnityLogo = false; PlayerSettings.SplashScreen.backgroundColor = perde;
            IosAcilisRengi(perde); IosAcilisTopu();
            var ikon = AssetDatabase.LoadAssetAtPath<Texture2D>(Icon);
            // Unknown grubu = "Default Icon": Unity tüm iOS boylarını bundan üretir. fastlane ayrıca Flutter'ın
            // AppIcon.appiconset'ini Xcode projesine kopyalar (1024'lük ikon alfa kanalsız kalsın diye).
            if (ikon != null) PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { ikon });
            else Debug.LogWarning("Birdie Smash: ikon yok (" + Icon + ")");
        }
#pragma warning restore 618

        // Plist'i metin olarak düzenler: UnityEditor.iOS.Xcode yalnız iOS modülü kuruluyken derlenir, bu dosya
        // modülsüz Editor'de (ve tool/unity_test derlemesinde) de kırılmasın.
        static void PlistSifreleme(string plist)
        {
            if (!File.Exists(plist)) { Debug.LogWarning("Info.plist yok: " + plist); return; }
            var t = File.ReadAllText(plist);
            if (t.Contains("ITSAppUsesNonExemptEncryption")) return;
            int i = t.LastIndexOf("</dict>", StringComparison.Ordinal);
            if (i < 0) return;
            File.WriteAllText(plist, t.Substring(0, i) + "\t<key>ITSAppUsesNonExemptEncryption</key>\n\t<false/>\n" + t.Substring(i));
        }

        // iOS varsayılan açılış görüntüsünün arka planı ProjectSettings'te (iOSLaunchScreenBackgroundColor); public API yok,
        // SerializedObject ile yazılır. Alan adı bulunamazsa uyarı verir, build sürer (renk Unity varsayılanı kalır).
        static void IosAcilisRengi(Color c)
        {
            var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (ps == null || ps.Length == 0) { Debug.LogWarning("ProjectSettings.asset okunamadı"); return; }
            var so = new SerializedObject(ps[0]); bool ok = false;
            var t = so.FindProperty("iOSLaunchScreenType"); if (t != null) { t.intValue = 0; ok = true; }   // 0 = Default (düz renk)
            var b = so.FindProperty("iOSLaunchScreenBackgroundColor"); if (b != null) { b.colorValue = c; ok = true; }
            var bp = so.FindProperty("iOSLaunchScreeniPadBackgroundColor"); if (bp != null) bp.colorValue = c;
            if (!ok) Debug.LogWarning("iOS açılış rengi alanı yok"); so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Açılış ekranında dönen topun 0. karesi (2026-10-30, yasin "splash gifi ilk açıldığı andan itibaren başlamalı"): düz renk
        // üstünde ortada, yerel perdenin (Plugins/iOS/BirdieAcilis.mm) ilk karesiyle aynı yer ve boy; dokunuştan sonraki ilk
        // görüntüde top zaten durur, motor açılmadan dönmeye başlar. Görsel kare: ekranın kısa kenarının %50'si, top Hud
        // geometrisiyle (merkezden .026·m yukarı, boy .3·m) içine çizilmiş (Editor/acilis_top.png, scratchpad üreteci).
        // 2026-11-14: görsel artık açılış spininin ilk karesi (top .55 boyda; BirdieAcilis.mm spini buradan başlatır, sıçrama
        // yok). Üreteç depoda: tool/acilis_top_uret.py.
        // "Görsel ve arka plan (göreli)" tipi; alan adları public API'de olmadığı için SerializedObject. Bulunamazsa düz renk kalır.
        const string AcilisTop = "Assets/BirdieSmash/Editor/acilis_top.png";
        static void IosAcilisTopu()
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AcilisTop);
            if (tex == null) { Debug.LogWarning("Birdie Smash: açılış topu yok (" + AcilisTop + ")"); return; }
            var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (ps == null || ps.Length == 0) return;
            var so = new SerializedObject(ps[0]);
            foreach (var ad in new[] { "iOSLaunchScreenType", "iOSLaunchScreeniPadType" }) { var t = so.FindProperty(ad); if (t != null) t.intValue = 1; else Debug.LogWarning("alan yok: " + ad); }   // 1 = ImageAndBackgroundRelative
            foreach (var ad in new[] { "iOSLaunchScreenFillPct", "iOSLaunchScreeniPadFillPct" }) { var f = so.FindProperty(ad); if (f != null) f.floatValue = 50; else Debug.LogWarning("alan yok: " + ad); }
            so.ApplyModifiedPropertiesWithoutUndo();
            PlayerSettings.iOS.SetLaunchScreenImage(tex, iOSLaunchScreenImageType.iPhonePortraitImage);
            PlayerSettings.iOS.SetLaunchScreenImage(tex, iOSLaunchScreenImageType.iPadImage);
        }

        // ProMotion: iPhone'da 60 Hz üstü için Info.plist'te CADisableMinimumFrameDurationOnPhone = true şart (Apple);
        // Unity'nin Xcode çıktısı yazmıyorsa eklenir.
        static void PlistProMotion(string plist)
        {
            if (!File.Exists(plist)) return; var t = File.ReadAllText(plist);
            if (t.Contains("CADisableMinimumFrameDurationOnPhone")) { Debug.Log("ProMotion anahtarı Unity çıktısında var"); return; }
            int i = t.LastIndexOf("</dict>", StringComparison.Ordinal); if (i < 0) return;
            File.WriteAllText(plist, t.Substring(0, i) + "\t<key>CADisableMinimumFrameDurationOnPhone</key>\n\t<true/>\n" + t.Substring(i));
        }

        // iOS Oyun Modu (2026-11-12 22:05 fikir 5, inceleme YAP): iOS 18+ oyun kategorisindeki uygulamada arka plan işini kısar ve
        // Bluetooth kulaklık gecikmesini düşürür (raket sesi vuruşla eş kalır). Kategori ASC'de Sports olsa da plist'te yoktu; Unity
        // yazmıyorsa iki anahtar eklenir, yazıyorsa dokunulmaz (anahtar başına ayrı kontrol).
        static void PlistOyunModu(string plist)
        {
            if (!File.Exists(plist)) return; var t = File.ReadAllText(plist); string ek = "";
            if (!t.Contains("LSApplicationCategoryType")) ek += "\t<key>LSApplicationCategoryType</key>\n\t<string>public.app-category.sports-games</string>\n";
            if (!t.Contains("GCSupportsGameMode")) ek += "\t<key>GCSupportsGameMode</key>\n\t<true/>\n";
            int i = t.LastIndexOf("</dict>", StringComparison.Ordinal); if (ek == "" || i < 0) return;
            File.WriteAllText(plist, t.Substring(0, i) + ek + t.Substring(i)); Debug.Log("Oyun Modu anahtarları eklendi");
        }

        // ---- AdMob (2026-11-07, yasin: "şerit en başta bağlı olarak çıksın"; Game/ReklamSdk.cs) ----
        // iOS uygulama kimliği 2026-11-11'den beri yasin'in AdMob hesabı (mağaza 1.0); Android hattı olmadığı için Android'de
        // Google'ın TEST kimliği kalır (ReklamSdk.TEST_KIMLIK ile aynı ayrım). Kimlik gizli değildir (her IPA'nın Info.plist'inde düz yazılır).
        // Eklentinin ayar varlığı (Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset) depoda yok: ProjectSettings
        // gibi koddan yazılır. Yansıma ile, çünkü bu dosya eklentisiz Editor'de ve tool/unity_test derlemesinde de derlenmeli.
        // Eklentinin iOS derleme sonrası adımı kimlik boşsa build'i kırar; kimlik yine de yazılmadıysa PlistReklam yazar,
        // fastlane de GADApplicationIdentifier'sız IPA'yı yüklemez (SDK açılışta uygulamayı kapatır).
        public const string ADMOB_IOS_UYG = "ca-app-pub-6645967875947629~7956374345";
        public const string ADMOB_ANDROID_UYG = "ca-app-pub-3940256099942544~3347511713";
        // ATT metni: UMP rıza akışı AdMob panelinde IDFA açıklaması tanımlanırsa sistem izin penceresini açar; anahtar yoksa iOS
        // uygulamayı kapatır. Ton oyunun dili: kısa, suçlamasız, ne olduğunu söyler. İngilizce taban (mağaza dili global);
        // Türkçesi tr.lproj/InfoPlist.strings'te (IosYerellestirme, 2026-11-07).
        const string ATT_METNI = "Used to show you more relevant ads. If you do not allow it, the game works exactly the same.";
        const string ATT_METNI_TR = "Sana daha ilgili reklamlar göstermek için. İzin vermezsen oyun tamamen aynı çalışır.";
        static void ReklamAyar()
        {
            Type t = null;
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { t = a.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings", false); if (t != null) break; }
            if (t == null) { Debug.LogWarning("Birdie Smash: AdMob eklentisi yok (GoogleMobileAdsSettings), reklam ayarı atlandı"); return; }
            var yukle = t.GetMethod("LoadInstance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            var o = yukle != null ? yukle.Invoke(null, null) as UnityEngine.Object : null;
            if (o == null) { Debug.LogWarning("Birdie Smash: GoogleMobileAdsSettings.LoadInstance yok ya da boş döndü"); return; }
            int n = AyarYaz(o, "iosappid", ADMOB_IOS_UYG) + AyarYaz(o, "androidappid", ADMOB_ANDROID_UYG) + AyarYaz(o, "usertrackingusagedescription", ATT_METNI);
            EditorUtility.SetDirty(o); AssetDatabase.SaveAssets();
            Debug.Log("Birdie Smash: AdMob ayarı yazıldı (" + n + "/3 alan, iOS " + ADMOB_IOS_UYG + ")");
        }
        // Özellik ya da alan adı sürümden sürüme değişti (adMobIOSAppId → GoogleMobileAdsIOSAppId): adı içeren ilk yazılabilir üye.
        static int AyarYaz(object o, string parca, string deger)
        {
            const System.Reflection.BindingFlags B = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            foreach (var p in o.GetType().GetProperties(B))
                if (p.PropertyType == typeof(string) && p.CanWrite && p.Name.ToLowerInvariant().Contains(parca)) { p.SetValue(o, deger, null); return 1; }
            foreach (var f in o.GetType().GetFields(B))
                if (f.FieldType == typeof(string) && f.Name.ToLowerInvariant().Contains(parca)) { f.SetValue(o, deger); return 1; }
            Debug.LogWarning("Birdie Smash: AdMob ayarında '" + parca + "' alanı bulunamadı");
            return 0;
        }
        // Eklenti yazmadıysa son çare: uygulama kimliği, ATT metni ve Google'ın SKAdNetwork kimliği (AdMob şartı).
        static void PlistReklam(string plist)
        {
            if (!File.Exists(plist)) return; var t = File.ReadAllText(plist); string ek = "";
            Type gma = null; foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { gma = a.GetType("GoogleMobileAds.Api.MobileAds", false); if (gma != null) break; }
            if (gma == null) return;   // eklentisiz build: reklam anahtarı yazılmaz
            if (!t.Contains("GADApplicationIdentifier")) ek += "\t<key>GADApplicationIdentifier</key>\n\t<string>" + ADMOB_IOS_UYG + "</string>\n";
            if (!t.Contains("NSUserTrackingUsageDescription")) ek += "\t<key>NSUserTrackingUsageDescription</key>\n\t<string>" + ATT_METNI + "</string>\n";
            if (!t.Contains("SKAdNetworkItems")) ek += "\t<key>SKAdNetworkItems</key>\n\t<array>\n\t\t<dict>\n\t\t\t<key>SKAdNetworkIdentifier</key>\n\t\t\t<string>cstr6suwn9.skadnetwork</string>\n\t\t</dict>\n\t</array>\n";
            if (ek == "") { Debug.Log("Birdie Smash: reklam plist anahtarları eklentiden geldi"); return; }
            int i = t.LastIndexOf("</dict>", StringComparison.Ordinal); if (i < 0) return;
            File.WriteAllText(plist, t.Substring(0, i) + ek + t.Substring(i));
            Debug.Log("Birdie Smash: reklam plist anahtarları CiBuild'den eklendi");
        }

        // Arkadaş listesi (2026-11-21, yasin: "arkadaşını ekleyebilsin, oyunda mı görebilsin, oynama isteği gönderebilsin"):
        // GKLocalPlayer.loadFriends iOS 14.5+ amaç metni ister; yoksa liste izni sorulmadan reddedilir. Metin en/tr .lproj'de de.
        const string ARKADAS_METNI = "Lets you see your Game Center friends in Birdie Smash and invite them to a match.";
        const string ARKADAS_METNI_TR = "Game Center arkadaşlarını Birdie Smash'te görüp maça çağırabilmen için.";
        static void PlistArkadas(string plist)
        {
            if (!File.Exists(plist)) return; var t = File.ReadAllText(plist);
            if (t.Contains("NSGKFriendListUsageDescription")) return;
            int i = t.LastIndexOf("</dict>", StringComparison.Ordinal); if (i < 0) return;
            File.WriteAllText(plist, t.Substring(0, i) + "\t<key>NSGKFriendListUsageDescription</key>\n\t<string>" + ARKADAS_METNI + "</string>\n" + t.Substring(i));
        }

        // ---- iOS yerelleştirme (2026-11-07 inceleme turu) ----
        // Unity'nin Xcode çıktısı yalnız İngilizce taşır: App Store ürün sayfası "Diller: English" der (oyun içi tam Türkçe olsa da;
        // dil listesi paketteki .lproj klasörlerinden okunur) ve ATT penceresi Türkçe cihazda İngilizce çıkar (5.1.1: amaç metni
        // oyuncunun anlayacağı dilde olmalı). Çözüm: Info.plist'e CFBundleLocalizations [en, tr] + en.lproj/tr.lproj
        // InfoPlist.strings (ad + ATT), klasörler Xcode projesine "folder reference" olarak (paketin köküne aynen kopyalanır).
        // PBXProject yalnız iOS modülüyle derlenir: #if UNITY_IOS (iOS hedefinde Editor tanımlı; Linux ekran build'i ve
        // tool/unity_test derlemesi bu bloğu görmez). Hata build'i kırmaz, yalnız uyarı: dil satırı eksik kalır, oyun aynı çalışır.
        // Yeni dil = DILLER'e bir satır.
        static readonly string[][] DILLER = {
            new[] { "en", "Birdie Smash", ATT_METNI, ARKADAS_METNI },
            new[] { "tr", "Birdie Smash", ATT_METNI_TR, ARKADAS_METNI_TR },
            // 2026-12-13: badminton ülkeleri (pazarlama planı). Klasör adı Apple'ın dil kodu: Geleneksel Çince zh-Hant
            // (oyun içi kod "zh"; Yerel.TercihDil "zh-Hant"ı zh'ye çevirir). Metinler oyun sözlüğüyle aynı çeviri turundan.
            new[] { "id", "Birdie Smash", "Untuk menampilkan iklan yang lebih relevan. Jika tidak kamu izinkan, game tetap berjalan sama persis.", "Agar kamu bisa melihat teman Game Center di Birdie Smash dan mengajak mereka bertanding." },
            new[] { "ms", "Birdie Smash", "Untuk menunjukkan iklan yang lebih relevan. Jika kamu tidak benarkan, permainan tetap berjalan sama.", "Supaya kamu boleh lihat kawan Game Center dalam Birdie Smash dan jemput mereka bertanding." },
            new[] { "da", "Birdie Smash", "Bruges til at vise dig mere relevante reklamer. Hvis du ikke tillader det, fungerer spillet præcis som før.", "Så du kan se dine Game Center-venner i Birdie Smash og invitere dem til en kamp." },
            new[] { "ja", "Birdie Smash", "より関連性の高い広告を表示するために使用します。許可しなくても、ゲームはまったく同じように遊べます。", "Birdie Smash で Game Center の友達を表示し、試合に招待するために使用します。" },
            new[] { "ko", "Birdie Smash", "더 관련성 높은 광고를 보여 주는 데 사용돼요. 허용하지 않아도 게임은 똑같이 작동해요.", "Birdie Smash에서 Game Center 친구를 보고 경기에 초대할 수 있도록 사용돼요." },
            new[] { "zh-Hant", "Birdie Smash", "用於向你顯示更相關的廣告。若不允許，遊戲運作完全相同。", "讓你在 Birdie Smash 中看到 Game Center 好友並邀請他們比賽。" },
            new[] { "th", "Birdie Smash", "ใช้เพื่อแสดงโฆษณาที่ตรงกับคุณมากขึ้น หากไม่อนุญาต เกมก็ยังทำงานเหมือนเดิมทุกอย่าง", "เพื่อให้คุณเห็นเพื่อนใน Game Center ใน Birdie Smash และชวนมาแข่งได้" },
        };
        static void IosYerellestirme(string xcode)
        {
            try
            {
                var plist = Path.Combine(xcode, "Info.plist");
                if (!File.Exists(plist)) { Debug.LogWarning("Birdie Smash: yerelleştirme atlandı, Info.plist yok"); return; }
                var t = File.ReadAllText(plist);
                bool att = t.Contains("NSUserTrackingUsageDescription");
                if (!t.Contains("CFBundleLocalizations"))
                {
                    string dizi = "\t<key>CFBundleLocalizations</key>\n\t<array>\n";
                    foreach (var d in DILLER) dizi += "\t\t<string>" + d[0] + "</string>\n";
                    dizi += "\t</array>\n";
                    int i = t.LastIndexOf("</dict>", StringComparison.Ordinal);
                    if (i >= 0) { t = t.Substring(0, i) + dizi + t.Substring(i); File.WriteAllText(plist, t); }
                }
                var yazilan = new System.Collections.Generic.List<string>();
                foreach (var d in DILLER)
                {
                    var kl = Path.Combine(xcode, d[0] + ".lproj"); Directory.CreateDirectory(kl);
                    string s = "\"CFBundleDisplayName\" = \"" + d[1] + "\";\n";
                    if (att) s += "\"NSUserTrackingUsageDescription\" = \"" + d[2] + "\";\n";
                    s += "\"NSGKFriendListUsageDescription\" = \"" + d[3] + "\";\n";
                    File.WriteAllText(Path.Combine(kl, "InfoPlist.strings"), s, new System.Text.UTF8Encoding(false));
                    yazilan.Add(d[0] + ".lproj");
                }
#if UNITY_IOS
                var pp = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(xcode);
                var proj = new UnityEditor.iOS.Xcode.PBXProject(); proj.ReadFromFile(pp);
                var hedef = proj.GetUnityMainTargetGuid();
                foreach (var ad in yazilan)
                {
                    if (proj.ContainsFileByProjectPath(ad)) continue;
                    // Göreli yol (TF 99 kırıldı): Unity Xcode projesini Linux konteynerinde /github/workspace/... altında yazıyor,
                    // macOS koşucusu projeyi başka yere açıyor; mutlak yol "en.lproj couldn't be opened" ile arşivi düşürdü.
                    // Kaynak ağacı Source = proje klasörüne göreli.
                    var g = proj.AddFolderReference(ad, ad, UnityEditor.iOS.Xcode.PBXSourceTree.Source);
                    proj.AddFileToBuild(hedef, g);
                }
                // 2026-12-14 Günün maçı bildirimi (Plugins/iOS/BirdieBildirim.mm): UNUserNotificationCenter UnityFramework hedefinde
                // derlenir; modül otomatik bağlamasına güvenmeden çerçeve açıkça eklenir (GameKit gibi #import'la gelenler bugün de bağlı).
                proj.AddFrameworkToProject(proj.GetUnityFrameworkTargetGuid(), "UserNotifications.framework", false);
                // 2026-12-19: açılış perdesinin "Hazırlanıyor…" yazısı Nunito'yu CTFontManager ile kaydeder (BirdieAcilis.mm bsYazi).
                proj.AddFrameworkToProject(proj.GetUnityFrameworkTargetGuid(), "CoreText.framework", false);
                proj.WriteToFile(pp);
                Debug.Log("Birdie Smash: iOS dilleri yazıldı (" + string.Join(", ", yazilan.ToArray()) + ", ATT " + (att ? "var" : "yok") + ")");
#else
                Debug.LogWarning("Birdie Smash: UNITY_IOS tanımsız, .lproj klasörleri Xcode projesine eklenmedi");
#endif
            }
            catch (Exception e) { Debug.LogWarning("Birdie Smash: iOS yerelleştirme atlandı: " + e.Message); }
        }

        // GameAnalytics (2026-12-14, yasin: "Analitik ekle" → GameAnalytics; Game/OlcumUnity). Anahtarlar repoda yok: ios-testflight.yml
        // GitHub sırlarını (GA_GAME_KEY, GA_SECRET_KEY) -gaGameKey/-gaSecretKey ile geçirir ve yalnız o zaman paketi manifest'e ekler
        // (tool/ga_paket.py). Burada paketin Settings varlığı (Resources/GameAnalytics/Settings.asset, .gitignore'da) yazılır ve
        // BIRDIE_GA simgesi açılır. Anahtar ya da paket yoksa simge kapanır: oyun bugünkü gibi derlenir, olaylar yalnız günlükte.
        // Paket türüne derleme bağımlılığı yok (yansıma): paketsiz Editor'de de bu dosya derlenir.
        const string GA_SIMGE = "BIRDIE_GA", GA_SIMGE_UZUN = "BIRDIE_GA_UZUN_ENUM", GA_AYAR = "Assets/Resources/GameAnalytics/Settings.asset";
        static void GameAnalyticsAyar(BuildTargetGroup grup, RuntimePlatform plat)
        {
            string oyun = Anahtar("-gaGameKey", "GA_GAME_KEY"), gizli = Anahtar("-gaSecretKey", "GA_SECRET_KEY");
            bool ayar = oyun != null && gizli != null && GaAyarYaz(plat, oyun, gizli);
            // Uyum denetimi (2026-12-14): Game/OlcumUnity'nin çağırdığı her tür ve yöntem pakette var mı? Yoksa simge açılmaz ve
            // derleme ölçümsüz biter (paket adı değişen bir SDK sürümü TestFlight'ı düşürmesin).
            bool uzun = false; string eksik = ayar ? GaUyum(out uzun) : null;
            bool acik = ayar && eksik == null;
            var hedef = UnityEditor.Build.NamedBuildTarget.FromBuildTargetGroup(grup);
            var simge = PlayerSettings.GetScriptingDefineSymbols(hedef).Split(';').Where(x => x.Length > 0 && x != GA_SIMGE && x != GA_SIMGE_UZUN).ToList();
            if (acik) { simge.Add(GA_SIMGE); if (uzun) simge.Add(GA_SIMGE_UZUN); }
            PlayerSettings.SetScriptingDefineSymbols(hedef, string.Join(";", simge));
            Debug.Log("[CiBuild] GameAnalytics " + (acik ? "açık (BIRDIE_GA" + (uzun ? ", uzun enum" : "") + ")" : oyun == null || gizli == null ? "kapalı: GA_GAME_KEY / GA_SECRET_KEY yok" : !ayar ? "kapalı: ayar yazılamadı" : "kapalı: SDK uyumsuz: " + eksik));
        }
        static string Anahtar(string arg, string ortam)
        {
            string v = Arg(arg); if (string.IsNullOrEmpty(v) || v.StartsWith("-")) v = Environment.GetEnvironmentVariable(ortam);
            v = v != null ? v.Trim().Trim('"', '\'') : null; return string.IsNullOrEmpty(v) || v.StartsWith("-") ? null : v;
        }
        static bool GaAyarYaz(RuntimePlatform plat, string oyun, string gizli)
        {
            try
            {
                Type t = null;
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { t = a.GetType("GameAnalyticsSDK.Setup.Settings"); if (t != null) break; }
                if (t == null) { Debug.LogWarning("[CiBuild] GameAnalytics paketi yok (GameAnalyticsSDK.Setup.Settings)"); return false; }
                var ayar = AssetDatabase.LoadAssetAtPath(GA_AYAR, t) as ScriptableObject;
                if (ayar == null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(GA_AYAR));
                    ayar = ScriptableObject.CreateInstance(t); AssetDatabase.CreateAsset(ayar, GA_AYAR);
                }
                // Platform satırı: paketin kendi AddPlatform'u (oyun/gizli anahtar listelerini de büyütür); dizin Platforms'tan.
                var pf = t.GetField("Platforms"); var liste = pf != null ? pf.GetValue(ayar) as System.Collections.Generic.List<RuntimePlatform> : null;
                if (liste == null) { Debug.LogWarning("[CiBuild] GameAnalytics: Settings.Platforms bulunamadı"); return false; }
                int i = liste.IndexOf(plat);
                if (i < 0)
                {
                    var ekle = t.GetMethod("AddPlatform", new[] { typeof(RuntimePlatform) });
                    if (ekle == null) { Debug.LogWarning("[CiBuild] GameAnalytics: Settings.AddPlatform bulunamadı"); return false; }
                    ekle.Invoke(ayar, new object[] { plat }); i = liste.IndexOf(plat);
                }
                var ok = t.GetMethod("UpdateGameKey", new[] { typeof(int), typeof(string) }); var sk = t.GetMethod("UpdateSecretKey", new[] { typeof(int), typeof(string) });
                if (i < 0 || ok == null || sk == null) { Debug.LogWarning("[CiBuild] GameAnalytics: anahtar yazma yöntemleri bulunamadı"); return false; }
                ok.Invoke(ayar, new object[] { i, oyun }); sk.Invoke(ayar, new object[] { i, gizli });
                // Kaynak olayları yalnız kayıtlı para birimi ve öğe türleriyle kabul edilir (Game/OlcumUnity.TUY_PARA, TUY_TURLERI).
                ListeYaz(t, ayar, "ResourceCurrencies", new[] { "Tuy" });
                ListeYaz(t, ayar, "ResourceItemTypes", new[] { "mac", "dukkan", "menu", "diger" });
                EditorUtility.SetDirty(ayar); AssetDatabase.SaveAssets();
                var gk = t.GetMethod("GetGameKey", new[] { typeof(int) });   // geri oku (yazıldı mı); anahtar günlüğe basılmaz
                if (gk != null && (gk.Invoke(ayar, new object[] { i }) as string) != oyun) { Debug.LogWarning("[CiBuild] GameAnalytics: oyun anahtarı geri okunamadı"); return false; }
                return true;
            }
            catch (Exception e) { Debug.LogWarning("[CiBuild] GameAnalytics ayarı yazılamadı: " + (e.InnerException ?? e).Message); return false; }
        }

        static void ListeYaz(Type t, object ayar, string alan, string[] degerler)
        {
            var f = t.GetField(alan); var l = f != null ? f.GetValue(ayar) as System.Collections.Generic.List<string> : null;
            if (l == null) { Debug.LogWarning("[CiBuild] GameAnalytics: Settings." + alan + " bulunamadı; Tüy kaynak olayları reddedilebilir"); return; }
            foreach (var d in degerler) if (!l.Contains(d)) l.Add(d);
        }
        // Game/OlcumUnity.GaHedef'in kullandığı API. Eksik bir şey varsa adını döner (null = tam uyum). uzun: enumlar belgelerdeki
        // iç içe ve uzun adlı biçimde (GA_Resource.GAResourceFlowType.GAResourceFlowTypeSource).
        static string GaUyum(out bool uzun)
        {
            uzun = false;
            Type ga = null;
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { ga = a.GetType("GameAnalyticsSDK.GameAnalytics"); if (ga != null) break; }
            if (ga == null) return "GameAnalyticsSDK.GameAnalytics";
            if (!typeof(MonoBehaviour).IsAssignableFrom(ga)) return "GameAnalytics MonoBehaviour değil";
            var asm = ga.Assembly; var eksik = new System.Collections.Generic.List<string>();
            Func<string, Type[], System.Reflection.MethodInfo> yontem = (ad, p) => ga.GetMethod(ad, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static, null, p, null);
            Func<string, string[], Type> enm = (ad, uyeler) =>
            {
                Type e = asm.GetType(ad);
                if (e == null) foreach (var x in AppDomain.CurrentDomain.GetAssemblies()) { e = x.GetType(ad); if (e != null) break; }
                if (e == null || !e.IsEnum) return null;
                var adlar = Enum.GetNames(e); return uyeler.All(u => adlar.Contains(u)) ? e : null;
            };
            var aksiyon = enm("GameAnalyticsSDK.GAAdAction", new[] { "Show", "Clicked", "RewardReceived", "FailedShow" });
            var tur = enm("GameAnalyticsSDK.GAAdType", new[] { "Banner", "RewardedVideo" });
            var ilerD = enm("GameAnalyticsSDK.GAProgressionStatus", new[] { "Complete", "Fail" });
            var kayD = enm("GameAnalyticsSDK.GAResourceFlowType", new[] { "Source", "Sink" });
            var ilerU = enm("GameAnalyticsSDK.GA_Progression+GAProgressionStatus", new[] { "Complete", "Fail" });
            var kayU = enm("GameAnalyticsSDK.GA_Resource+GAResourceFlowType", new[] { "GAResourceFlowTypeSource", "GAResourceFlowTypeSink" });
            Type iler, kay;
            if (ilerD != null && kayD != null) { iler = ilerD; kay = kayD; }
            else if (ilerU != null && kayU != null) { iler = ilerU; kay = kayU; uzun = true; }
            else { iler = null; kay = null; eksik.Add("GAProgressionStatus/GAResourceFlowType"); }
            if (aksiyon == null) eksik.Add("GAAdAction"); if (tur == null) eksik.Add("GAAdType");
            var s = typeof(string);
            if (yontem("Initialize", Type.EmptyTypes) == null) eksik.Add("Initialize()");
            if (yontem("NewDesignEvent", new[] { s }) == null) eksik.Add("NewDesignEvent(string)");
            if (yontem("NewDesignEvent", new[] { s, typeof(float) }) == null) eksik.Add("NewDesignEvent(string,float)");
            if (yontem("NewBusinessEvent", new[] { s, typeof(int), s, s, s }) == null) eksik.Add("NewBusinessEvent");
            if (yontem("SetEnabledEventSubmission", new[] { typeof(bool) }) == null) eksik.Add("SetEnabledEventSubmission");
            if (aksiyon != null && tur != null && yontem("NewAdEvent", new[] { aksiyon, tur, s, s }) == null) eksik.Add("NewAdEvent");
            if (iler != null && yontem("NewProgressionEvent", new[] { iler, s, s }) == null) eksik.Add("NewProgressionEvent");
            if (kay != null && yontem("NewResourceEvent", new[] { kay, s, typeof(float), s, s }) == null) eksik.Add("NewResourceEvent");
            return eksik.Count == 0 ? null : string.Join(", ", eksik);
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return null;
        }
    }
}
