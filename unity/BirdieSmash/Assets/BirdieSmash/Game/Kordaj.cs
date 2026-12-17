// Uzak rakip raketinin kordaj malzemesi (2026-12-14): tek yer. Birdie/Kordaj gölgelendiricisi Resources/shader'dan yüklenir
// (Resources altındaki gölgelendirici build'e kendiliğinden girer; Shader.Find'a ve Always Included listesine bağlı değil).
// Bulunamaz ya da cihazda desteklenmezse null döner ve günlüğe bir kez yazar: PlayerView eski seyrek tel yoluna düşer
// (beyaz değil, alfa tahmini). tool/kordaj_kapi.py bu dosyanın, gölgelendiricinin ve çağrının yerinde olduğunu denetler.
using UnityEngine;

namespace BirdieSmash.Game
{
    public static class Kordaj
    {
        public const string SHADER_YOL = "shader/BirdieKordaj", SHADER_AD = "Birdie/Kordaj";
        // Alfa .22 (r392 ölçümü): tam fiziksel örtüde (.9) 22 + 21 telin pusu koyu arka planda (rakibin saçı, skor tabelası)
        // dY ≈ .17 açıklık veriyordu, yani yine "içi beyaz". Gerçek yayında uzak kordaj neredeyse görünmez; .22 ile pus en çok
        // dY ≈ .05, yakında tel yine seçilir. Alfa çözünürlükten bağımsız: şerit örtüsü gölgelendiricide sabit.
        public static readonly Color RENK = new Color(.80f, .84f, .88f, .22f);
        public const float MIN_PX = .75f;
        static Material mat; static bool denendi;
        public static string Durum = "yok";   // tanı (ekran turu raporu): "serit", "desteksiz", "bulunamadi"
        public static Material Malzeme()
        {
            if (mat != null || denendi) return mat;
            denendi = true;
            var sh = Resources.Load<Shader>(SHADER_YOL); if (sh == null) sh = Shader.Find(SHADER_AD);
            if (sh == null) { Durum = "bulunamadi"; Debug.LogError("Kordaj: " + SHADER_AD + " gölgelendiricisi bulunamadı, eski tel yolu"); return null; }
            if (!sh.isSupported) { Durum = "desteksiz"; Debug.LogError("Kordaj: " + SHADER_AD + " bu cihazda desteklenmiyor, eski tel yolu"); return null; }
            mat = new Material(sh) { name = "kordaj_serit", renderQueue = 3000 }; mat.SetColor("_Color", RENK); mat.SetFloat("_MinPx", MIN_PX);
            Kit.Paylas(mat); Durum = "serit"; return mat;
        }

        // Salınım izi ve kafa maskesi (2026-12-15, yasin: "hala raket kafası tamamen beyaz oluyor bazen, sadece takipte oluyor").
        // İz Birdie/Iz ile çizilir (Legacy Particles/Additive'in aynısı + stencil); rakip raketinin kafası Birdie/KafaMaske ile
        // stencil'e işaret koyar, iz o pikselde çizilmez. Gerekçe gölgelendirici dosyalarının başında. Gölgelendirici yoksa iz eski
        // eklemeli malzemeyle (Kit.Additive) çizilir ve maske kurulmaz; Durum ekran turu raporunda görünür.
        public const string IZ_YOL = "shader/BirdieIz", IZ_AD = "Birdie/Iz", MASKE_YOL = "shader/BirdieKafaMaske", MASKE_AD = "Birdie/KafaMaske";
        public static string IzDurum = "yok", MaskeDurum = "yok";
        static Shader izSh, maskeSh; static bool izDenendi, maskeDenendi; static Material maskeMat;
        static Shader Yukle(string yol, string ad, ref bool denendi, ref Shader sh, ref string durum)
        {
            if (sh != null || denendi) return sh;
            denendi = true; var s = Resources.Load<Shader>(yol); if (s == null) s = Shader.Find(ad);
            if (s == null) { durum = "bulunamadi"; Debug.LogError("Kordaj: " + ad + " gölgelendiricisi bulunamadı"); return null; }
            if (!s.isSupported) { durum = "desteksiz"; Debug.LogError("Kordaj: " + ad + " bu cihazda desteklenmiyor"); return null; }
            durum = "tamam"; sh = s; return sh;
        }
        // Rengi Kit.AdditiveRenk ile yazılır (_TintColor = renk · .5), Legacy eklemeli malzemeyle aynı sözleşme.
        public static Material IzMalzeme(Color c)
        {
            var sh = Yukle(IZ_YOL, IZ_AD, ref izDenendi, ref izSh, ref IzDurum); if (sh == null) return Kit.Additive(c);
            var m = new Material(sh) { name = "salinim_izi" }; m.SetColor("_TintColor", c * .5f); if (Kit.Topla != null) Kit.Topla.Add(m); return m;
        }
        // Işın raketinin halesi (Birdie/Hale, kabuk): kalin nesne biriminde. Gölgelendirici yoksa null (hale kurulmaz).
        public const string HALE_YOL = "shader/BirdieHale", HALE_AD = "Birdie/Hale";
        public static string HaleDurum = "yok"; static Shader haleSh; static bool haleDenendi;
        public static Material HaleMalzeme(Color c, float kalin)
        {
            var sh = Yukle(HALE_YOL, HALE_AD, ref haleDenendi, ref haleSh, ref HaleDurum); if (sh == null) return null;
            var m = new Material(sh) { name = "isin_hale" }; m.SetColor("_TintColor", c * .5f); m.SetFloat("_Kalin", kalin); if (Kit.Topla != null) Kit.Topla.Add(m); return m;
        }
        public static Material MaskeMalzeme()
        {
            if (maskeMat != null) return maskeMat;
            var sh = Yukle(MASKE_YOL, MASKE_AD, ref maskeDenendi, ref maskeSh, ref MaskeDurum); if (sh == null) return null;
            maskeMat = new Material(sh) { name = "kafa_maske", renderQueue = 2950 }; Kit.Paylas(maskeMat); return maskeMat;
        }
    }
}
