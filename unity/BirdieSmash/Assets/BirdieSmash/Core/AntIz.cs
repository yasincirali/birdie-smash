// Antrenmanda topun izi (yasin 2026-11-30: "istenirse topu takip eden çizgi kaldırılabilsin"; 2026-12-24: "topun yeşil izi
// silinebilir olmalı. Açığ kapatılabilmeli"). Tek seçenek topa ait bütün izleri kapsar: topun arkasındaki kısa iz (ShuttleView),
// Temel dersteki limon kuyruk (Hud.Kuyruk) ve son iki topun kortta kalan yolu (Hud.TopIzi, limon ve beyaz). 30 Kasım'daki seçenek
// yalnız ilkini kapatıyordu; ekranda kalan yeşil çizgi sonuncusuydu. Parmak izi, raket izi, topun gölgesi, yükseklik çizgisi ve
// iniş halkası iz değildir, etkilenmez. Maçta (ogr yok) iz her zaman çizilir. Varsayılan açık.
namespace BirdieSmash.Core
{
    public static class AntIz
    {
        public const string ANAHTAR = "tuytop_ant_iz";   // int 1/0; anahtar ve biçim 30 Kasım'dan beri aynı (seçim korunur)
        public const int VARSAYILAN = 1;
        public static bool acik = true;
        public static int Kayit { get { return acik ? 1 : 0; } }
        public static void Oku(int kayit) { acik = kayit == 1; }
        public static bool Cizilir(Match M) { return acik || M.ogr == null; }
    }
}
