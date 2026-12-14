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
    }
}
