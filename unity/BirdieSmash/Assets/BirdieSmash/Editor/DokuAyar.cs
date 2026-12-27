// Doku içe aktarma ayarları (2026-10-27 performans turu 2, yasin: "Texturelar ve animasyonlar her yerde smooth ve performanslı
// akıcı olmalı"). Depoda hiç .meta yok (Unity her taze kopyada üretir, CI'da da): bir dokunun biçimi, boyu, mip'i ancak bir
// AssetPostprocessor'la sabitlenir; elle Inspector'da verilen ayar CI'ın taze kopyasına taşınmaz. KarakterImport'tan SONRA
// koşar (GetPostprocessOrder): o tür/sRGB kararını verir (normal haritası, doğrusal maske), burada yalnız platform biçimi,
// boy, süzme ve mip yazılır. CiBuild.iOS build'den önce Denetle() ile her dokuyu yeniden okur; ayar tutmayan varsa yeniden
// içe aktarır ve rapor satırı basar (Unity'nin postprocessor sürümünü bağımlılık sayıp saymadığına güvenmeden).
//
// Sınıflar (iOS; Android aynı ASTC, hat yok ama Editor'de platform değişince sürpriz olmasın):
//   karakter rengi (Resources/karakter/*: gövde/baş/forma atlası, saç): ASTC 6×6, ≤1024, mip açık, üç çizgili (trilinear).
//     Neden 6×6: Apple GPU'larının (A9+, iOS 15 alt sınırı) hepsi ASTC LDR çözer; 6×6 = 3,56 bit/piksel, RGBA32'nin ~1/9'u.
//     Figür kortta ~100 px boyunda, vitrinde (720 px RT) ~600 px: 1024 atlas vitrinde gerekli, kortta mip'ler devralır.
//     Trilinear: figür öne-arkaya koşarken mip sınırı karede bir atlıyordu (bilinear'da "pırpır"), maliyeti bir örnek daha.
//   normal haritası (*_n): ASTC 5×5 (normal bloklaşması 6×6'da yüzde görünür), ≤512. 1024 → 512: normal ayrıntısı en yakın
//     planda (vitrin Yüz, ~400 px baş) bile 512'nin altında; bellek ¼.
//   maske (*_mg, doğrusal, alfa = pürüzsüzlük): ASTC 6×6, ≤512 (KarakterImport da 512 der; burada platforma da yazılır).
//   arayüz (Resources/ dışında karakter olmayan görüntü: logo): ASTC 4×4, mip KAPALI (arayüz hep 1:1'e yakın çizilir, mip
//     yalnız bellek ve bulanıklık), NPOT ölçekleme YOK (logo 192 px: varsayılan "en yakın 2'nin kuvveti" 256'ya büyütüyor,
//     hem bulanık hem %78 fazla bellek), kenar sıkıştırma (clamp).
//   uygulama ikonu (BirdieSmash/Icon): sıkıştırmasız, mip yok: PlayerSettings ikon boylarını bundan üretir; sıkıştırılmış
//     kaynak ikonu bloklu yapardı.
// Hepsinde Read/Write kapalı (CPU kopyası yok; kod GetPixel ile okumuyor) ve sıkıştırma kalitesi Normal.
// FBX'e gömülü atlas (oyuncak*.fbx içindeki 512'lik govde.png) modelin alt varlığıdır, bu sınıflara girmez: PlayerView
// Resources/karakter/<model>_govde dokusunu bağlıyor; gömülü kopya yalnız modelle birlikte yüklenir (açık soru, raporda).
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BirdieSmash.EditorTools
{
    public class DokuAyar : AssetPostprocessor
    {
        public override int GetPostprocessOrder() { return 100; }   // KarakterImport (0) tür/sRGB'yi yazdıktan sonra
        public override uint GetVersion() { return 13; }            // değişince Unity dokuları yeniden içe aktarır (7 yüz ürünlerinde kullanıldı)

        public struct Hedef { public string sinif; public TextureImporterFormat bicim; public int boy; public bool mip; public FilterMode suzme; public int aniso; public bool npotYok; public bool sikistirmasiz; }

        // 2026-12-23 (boyut): 120 dokulu eşya uygulamada 36 MB tutuyordu. Ürün rengi ASTC 8×8, normali 6×6 (yakın karede fark görünmüyor);
        // blokta dağılan ince desenler (astcenc ölçümü: renk < 36 dB, normal < 32 dB) eski blokta kalır. Yeni ürün ince desenliyse buraya eklenir.
        static readonly HashSet<string> INCE_RENK = new HashSet<string> { "ayi", "ayk_karbon", "cam_agaci", "celenk", "davul", "demir", "kaktus", "kedi", "kilim", "kilt", "obi", "pullu_kusak", "seker_baston", "simit", "sombrero", "tavsan", "yayli" };
        static readonly HashSet<string> INCE_NORMAL = new HashSet<string> { "ayi", "ayk_hafif", "ayk_karbon", "ayk_yastik", "bere", "bulut_taban", "cam_agaci", "cam_sirt", "celenk", "demir", "dinozor", "dondurma", "ejderha_kuyruk", "hasir", "havlu", "kabak_pabuc", "kaktus", "kanvas", "kilim", "kulaklik", "ordek_terlik", "orumcek", "roket", "simit", "sombrero", "tavsan", "tencere", "yaprak_etek", "yayli", "yuksek_bilek" };

        // Yol → hedef ayar; Assets dışı ya da bilinmeyen (null) dokuya dokunulmaz.
        public static Hedef? Sinif(string yol)
        {
            var p = yol.Replace('\\', '/'); string ad = Path.GetFileNameWithoutExtension(p);
            if (!p.StartsWith("Assets/")) return null;
            if (p.Contains("/BirdieSmash/Icon/")) return new Hedef { sinif = "ikon", bicim = TextureImporterFormat.RGBA32, boy = 1024, mip = false, suzme = FilterMode.Bilinear, npotYok = true, sikistirmasiz = true };
            if (p.Contains("Resources/karakter/"))
            {
                // 2026-12-22 Court Pop: 256², 16 piksellik düz renk hücreleri (aks/cp_*.bytes UV'leri hücre içine bakar). Mip ve ASTC komşu
                // hücrelerin rengini karıştırır; sıkıştırmasız 256 KB, tek doku.
                if (ad == "cp_renk") return new Hedef { sinif = "palet", bicim = TextureImporterFormat.RGBA32, boy = 256, mip = false, suzme = FilterMode.Bilinear, npotYok = true, sikistirmasiz = true };
                if (ad.StartsWith("sirt_"))
                {
                    bool nr = ad.EndsWith("_n"); string id = nr ? ad.Substring(5, ad.Length - 7) : ad.Substring(5);
                    if (nr) return new Hedef { sinif = "eşya normali", bicim = INCE_NORMAL.Contains(id) ? TextureImporterFormat.ASTC_5x5 : TextureImporterFormat.ASTC_6x6, boy = 512, mip = true, suzme = FilterMode.Trilinear, aniso = 1 };
                    return new Hedef { sinif = "eşya", bicim = INCE_RENK.Contains(id) ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_8x8, boy = 1024, mip = true, suzme = FilterMode.Trilinear, aniso = 1 };
                }
                if (ad.EndsWith("_n")) return new Hedef { sinif = "normal", bicim = TextureImporterFormat.ASTC_5x5, boy = 512, mip = true, suzme = FilterMode.Trilinear, aniso = 1 };
                if (ad.EndsWith("_mg")) return new Hedef { sinif = "maske", bicim = TextureImporterFormat.ASTC_6x6, boy = 512, mip = true, suzme = FilterMode.Trilinear, aniso = 1 };
                // 2026-12-22 (yasin TF 289: "genel kalite iyileştirmesi"): Sprint'in atlası, boyası, saç telleri ve forma baskısı ince çizgi taşır;
                // 6×6 blok telleri ve dikişleri eritiyordu. 5×5 = doku başına +~270 KB (1024, mip'li); diğer modeller düz hücreli, 6×6'da kalır.
                if (ad == "oyuncak_govde" || ad == "oyuncak_guclu_govde" || ad == "oyuncak_uzun_govde" || ad == "oyuncak_boya" || ad == "oyuncak_kadin_govde" || ad == "oyuncak_kadin_boya" || ad == "oyuncak_sac" || ad == "oyuncak_baski" || ad.StartsWith("oyuncak_sprint_") || ad == "oyuncak_dolap_sac" || ad == "yuz_urun")
                    return new Hedef { sinif = "karakter", bicim = TextureImporterFormat.ASTC_5x5, boy = 1024, mip = true, suzme = FilterMode.Trilinear, aniso = 2 };
                // 2026-12-22 forma deseni maskeleri (1024 × 512): astcenc ile ölçüldü, 6×6 35–47 dB, dikiş ve file 5×5'ten ayırt edilmiyor; doku başına
                // ~313 KB, yalnız giyilen desen yüklenir.
                if (ad.StartsWith("forma_")) return new Hedef { sinif = "karakter", bicim = TextureImporterFormat.ASTC_6x6, boy = 1024, mip = true, suzme = FilterMode.Trilinear, aniso = 2 };
                return new Hedef { sinif = "karakter", bicim = TextureImporterFormat.ASTC_6x6, boy = 1024, mip = true, suzme = FilterMode.Trilinear, aniso = 1 };
            }
            // 2026-12-24 efekt atlası (tüy, konfeti, toz kareleri + fırça çizimleri; R ton, G aşınma eşiği): tek 1024 doku, ~0,9 MB. Figürler gibi
            // uzakta küçüldüğü için mip açık; ince çizgi 6×6 blokta kırıldığı için 5×5.
            if (p.Contains("Resources/efekt/")) return new Hedef { sinif = "efekt", bicim = TextureImporterFormat.ASTC_5x5, boy = 1024, mip = true, suzme = FilterMode.Trilinear, aniso = 1 };
            // açılış tüy topu (4×4 kare): perde topu küçük de çizildiği için mip açık (küçültmede pırıltı yok).
            // 2026-11-21 (boyut): şerit 1200×1196 idi; iOS build raporunda 7,3 MB = sıkıştırılmamış RGBA32 + mip (Denetle "ASTC_4x4
            // ~1,8 MB" diyordu, build'e ASTC girmedi; en olası neden 2'nin kuvveti olmayan, blok boyuna bölünmeyen boy, sonraki build raporu doğrular). Şerit 1024² (256² kare),
            // boy 1024: ASTC 4×4 + mip ~1,4 MB. Kare perdede ~%30 ekran (~350 px) çizilir, 256 kare oradan hafif büyür; kenar ince
            // ayrıntısı olmayan yumuşak bir top, fark görünmez. StreamingAssets kopyası (açılışın yerel katmanı) ayrı, değişmedi.
            if (ad == "tuy_don") return new Hedef { sinif = "tuy", bicim = TextureImporterFormat.ASTC_4x4, boy = 1024, mip = true, suzme = FilterMode.Trilinear, aniso = 1, npotYok = true };
            // 2026-11-29 inceleme (fikir 12:06 #2): tur mekânları ve Oyna salonu (1536×1024 illüstrasyon) ASTC 4×4'te görsel başına
            // ~680 KB idi. Yumuşak resim, ince çizgi/yazı yok (yazı kodda): 6×6 farkı görünmez, ~300 KB. Boy, mip ve Clamp aynı.
            // 2026-12-01 (yasin TF'de: "arka plandaki görsellerin yüksek çözünürlüklü olmaları gerek, bulanık gibi görünüyor"): boy 1024
            // 1536 genişliğindeki resmi üçte bir küçültüyordu. Boy 2048 = dosyanın kendi boyu. Tur mekânları aynı gün kortsuz dilime
            // kırpıldı (1536×366; ikisi de 6'ya bölünür, ASTC blokları tam): görsel başına ~250 KB, eskisi ~311 KB. Oyna salonu
            // 1536×1024'te ~700 KB (+390 KB); sekiz mekânın kazancı (~490 KB) bunu karşılar, uygulama boyutu büyümez.
            // 2026-12-22 Konsept 03: görsel bantları (k3_arena, k3_sonsuz, k3_tur_N; 1152×768, 6'ya bölünür) aynı sınıf.
            // 2026-12-27 Çevrimiçi "Salon": lig armaları sıralama satırında 22 pt'ye kadar iner, mip ister; salon dokuları k3_ sınıfında.
            if (ad.StartsWith("k3_lig_")) return new Hedef { sinif = "illustrasyon", bicim = TextureImporterFormat.ASTC_5x5, boy = 256, mip = true, suzme = FilterMode.Trilinear, aniso = 1, npotYok = true };
            if (p.Contains("Resources/ui/mekan_") || p.Contains("Resources/ui/k3_") || ad == "oyna_gunduz_salon") return new Hedef { sinif = "illustrasyon", bicim = TextureImporterFormat.ASTC_6x6, boy = 2048, mip = false, suzme = FilterMode.Bilinear, npotYok = true };
            return new Hedef { sinif = "arayuz", bicim = TextureImporterFormat.ASTC_4x4, boy = 1024, mip = false, suzme = FilterMode.Bilinear, npotYok = true };
        }

        void OnPreprocessTexture()
        {
            var h = Sinif(assetPath); if (h == null) return;
            Uygula((TextureImporter)assetImporter, h.Value);
        }

        // true: bir şey değişti (Denetle yeniden içe aktarır).
        public static bool Uygula(TextureImporter ti, Hedef h)
        {
            bool d = false;
            if (ti.isReadable) { ti.isReadable = false; d = true; }
            if (ti.mipmapEnabled != h.mip) { ti.mipmapEnabled = h.mip; d = true; }
            if (ti.filterMode != h.suzme) { ti.filterMode = h.suzme; d = true; }
            if (ti.anisoLevel != h.aniso && h.aniso > 0) { ti.anisoLevel = h.aniso; d = true; }
            if (ti.maxTextureSize > h.boy) { ti.maxTextureSize = h.boy; d = true; }
            if (h.npotYok && ti.npotScale != TextureImporterNPOTScale.None) { ti.npotScale = TextureImporterNPOTScale.None; d = true; }
            if ((h.sinif == "arayuz" || h.sinif == "illustrasyon" || h.sinif == "efekt") && ti.wrapMode != TextureWrapMode.Clamp) { ti.wrapMode = TextureWrapMode.Clamp; d = true; }
            if (h.sikistirmasiz && ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; d = true; }
            foreach (var plat in new[] { "iPhone", "Android" })
            {
                var s = ti.GetPlatformTextureSettings(plat);
                if (s.overridden && s.format == h.bicim && s.maxTextureSize == h.boy && s.compressionQuality == 50) continue;
                s.overridden = true; s.format = h.bicim; s.maxTextureSize = h.boy; s.compressionQuality = 50;
                s.textureCompression = h.sikistirmasiz ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
                ti.SetPlatformTextureSettings(s); d = true;
            }
            return d;
        }

        // CiBuild.iOS'tan, build'den önce: her doku hedefinde mi; değilse yeniden içe aktarılır. Satırlar build günlüğüne
        // (Actions loguna) düşer: "doku <yol> <sınıf> <en>x<boy> → iOS <biçim> ≤<boy> mip <..> · tahmini <KB>".
        [MenuItem("Birdie Smash/Doku ayarlarını denetle")]
        public static void Denetle()
        {
            try { DenetleIc(); } catch (System.Exception e) { Debug.LogWarning("Birdie Smash doku denetimi atlandı: " + e.Message); }   // build'i kırmaz
        }
        static void DenetleIc()
        {
            long once = 0, sonra = 0; int duzelen = 0; var satir = new List<string>();
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" }))
            {
                string yol = AssetDatabase.GUIDToAssetPath(guid); var ti = AssetImporter.GetAtPath(yol) as TextureImporter; if (ti == null) continue;
                var h = Sinif(yol); if (h == null) continue;
                int w, hh; KaynakBoy(ti, yol, out w, out hh);
                if (Uygula(ti, h.Value)) { ti.SaveAndReimport(); duzelen++; }
                long a = Bayt(w, hh, 32, 1, 1, true, false), b = Tahmin(w, hh, h.Value);   // önce: RGBA32 + mip (Unity'nin otomatik biçimi bilinmiyorsa en kötü durum)
                once += a; sonra += b;
                satir.Add("doku " + yol + " " + h.Value.sinif + " " + w + "x" + hh + " → iOS " + h.Value.bicim + " ≤" + h.Value.boy + " mip " + (h.Value.mip ? "açık" : "kapalı") + " · tahmini " + (b / 1024) + " KB");
            }
            foreach (var s in satir) Debug.Log("Birdie Smash " + s);
            Debug.Log("Birdie Smash doku denetimi: " + satir.Count + " doku, " + duzelen + " yeniden içe aktarıldı · GPU belleği (hepsi yüklü olsa) RGBA32 " + (once / 1024) + " KB → " + (sonra / 1024) + " KB");
        }
        // Kaynak boy: TextureImporter.GetSourceTextureWidthAndHeight (2021.2+; bulut derleme denetimi 2021.1 Editor DLL'iyle
        // koştuğu için yansımayla), yoksa içe aktarılmış dokunun boyu.
        static void KaynakBoy(TextureImporter ti, string yol, out int w, out int h)
        {
            w = h = 0;
            try
            {
                var m = typeof(TextureImporter).GetMethod("GetSourceTextureWidthAndHeight", new[] { typeof(int).MakeByRefType(), typeof(int).MakeByRefType() });
                if (m != null) { var a = new object[] { 0, 0 }; m.Invoke(ti, a); w = (int)a[0]; h = (int)a[1]; }
            }
            catch (System.Exception) { w = h = 0; }   // denetim build'i asla kırmaz
            if (w <= 0) { var t = AssetDatabase.LoadAssetAtPath<Texture2D>(yol); if (t != null) { w = t.width; h = t.height; } }
        }
        static long Tahmin(int w, int h, Hedef t)
        {
            float k = Mathf.Min(1f, (float)t.boy / Mathf.Max(w, h)); w = Mathf.Max(1, Mathf.RoundToInt(w * k)); h = Mathf.Max(1, Mathf.RoundToInt(h * k));
            switch (t.bicim)
            {
                case TextureImporterFormat.ASTC_4x4: return Bayt(w, h, 0, 4, 4, t.mip, true);
                case TextureImporterFormat.ASTC_5x5: return Bayt(w, h, 0, 5, 5, t.mip, true);
                case TextureImporterFormat.ASTC_6x6: return Bayt(w, h, 0, 6, 6, t.mip, true);
                default: return Bayt(w, h, 32, 1, 1, t.mip, false);
            }
        }
        // ASTC: her blok 16 bayt; mip zinciri 1×1'e kadar.
        static long Bayt(int w, int h, int bit, int bx, int by, bool mip, bool astc)
        {
            long top = 0;
            while (true)
            {
                top += astc ? (long)((w + bx - 1) / bx) * ((h + by - 1) / by) * 16 : (long)w * h * bit / 8;
                if (!mip || (w == 1 && h == 1)) break; w = Mathf.Max(1, w / 2); h = Mathf.Max(1, h / 2);
            }
            return top;
        }
    }
}
