// Seviye ve set ödülünü reklamla katlama (2026-12-24, yasin: "Hepsini hazırla"; reklam yerleri raporu
// https://claude.ai/artifact/SuP7YpdtdkZeqRhCQ5XnQH). Kural Core/OdulluReklam (Yer.Seviye, Yer.Set): isteğe bağlı, ilk 3 galibiyetten
// sonra, ortak günlük tavana girer. Bu dosya yalnız "hangi ödül katlanmayı bekliyor" kaydını tutar (saf C#, BotMac sınar).
//
// Kaçırılan ödül yok (Gunluk/TuyDukkan kuralı): katlama hakkı süresizdir. Seviye anında görülmezse Seviye yolu'nda, set ödülünde
// Profil › Koleksiyon'da, alınana kadar bekler. Süre, geri sayım, "son şans" yok.
//  - Seviye kaydı "taban|L,L,…": taban bu özelliğin ilk görüldüğü seviyedir (eski seviyeler bekleyen sayılmaz; seviye anında taban
//    anın önceki seviyesi olur ki o an atlanan seviye bekleyende kalsın). Bekleyen = taban'dan sonraki, Gear.SvOdul'ü olan ve
//    katlanmamış seviyeler; en eskisi önce. Bir izleme bir seviyenin ödülünü bir kez daha verir.
//  - Set kaydı "id,id": ödülü alınmış ve katlanmış setler. Bekleyen = ödülü alınmış, katlanmamış set (eskiden alınmış set de dahil:
//    oyuncu için bir kez ek, kayıp değil).
// Kayıt PlayerPrefs'te (tuytop_ öneki, cihaza özgü): uygulama silinirse taban yeniden kurulur, yalnız ek fırsat gider.
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public static class ReklamKatla
    {
        public const string SV_ANAHTAR = "tuytop_sv_katla", SET_ANAHTAR = "tuytop_set_katla";

        static int Taban(string k) { int t; if (string.IsNullOrEmpty(k)) return -1; int a = k.IndexOf('|'); return int.TryParse(a < 0 ? k : k.Substring(0, a), out t) ? t : -1; }
        static HashSet<int> Katlanan(string k)
        {
            var h = new HashSet<int>(); if (string.IsNullOrEmpty(k)) return h; int a = k.IndexOf('|'); if (a < 0) return h;
            foreach (var p in k.Substring(a + 1).Split(',')) { int n; if (int.TryParse(p, out n)) h.Add(n); }
            return h;
        }
        // Kayıt yoksa tabanı kurar (taban = verilen seviye); varsa olduğu gibi döner.
        public static string SeviyeBaslat(string k, int taban) { return Taban(k) >= 0 ? k : taban + "|"; }
        // En eski bekleyen seviye (0: yok).
        public static int SeviyeBekleyen(string k, int sv)
        {
            int t = Taban(k); if (t < 0) return 0; var h = Katlanan(k);
            for (int L = t + 1; L <= sv && L <= 30; L++) if (Gear.SvOdul(L) > 0 && !h.Contains(L)) return L;
            return 0;
        }
        public static int SeviyeSayi(string k, int sv)
        {
            int t = Taban(k); if (t < 0) return 0; var h = Katlanan(k); int n = 0;
            for (int L = t + 1; L <= sv && L <= 30; L++) if (Gear.SvOdul(L) > 0 && !h.Contains(L)) n++;
            return n;
        }
        public static string SeviyeKatlandi(string k, int L)
        {
            int t = Taban(k); if (t < 0) return k; var h = Katlanan(k); if (h.Contains(L)) return k;
            return k + (k.EndsWith("|") ? "" : ",") + L;
        }

        public static bool SetKatlandiMi(string k, string id)
        {
            if (string.IsNullOrEmpty(k) || string.IsNullOrEmpty(id)) return false;
            foreach (var p in k.Split(',')) if (p == id) return true;
            return false;
        }
        public static string SetKatlandi(string k, string id) { return SetKatlandiMi(k, id) ? k : string.IsNullOrEmpty(k) ? id : k + "," + id; }
    }
}
