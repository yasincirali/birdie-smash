// Kayıp kartının sözleri (2026-12-28, yasin: "Kaybetme kısmı da tekrar oynatmaya isteklenfşrmeli."; öneri belgesi "Kazanma, kaybetme
// ve bir maç daha", 2–5). Kart en çok üç kısa satır söyler, sırayla: neden kaybettin, tek çare, en yakın gerçek hedef.
//   Neden ve çare  Ozet.Ipucu'nun cümlesi iki noktadan ikiye ayrılır (çeviriler de aynı kalıpta); iki nokta yoksa tek satır kalır.
//   İlerleme       aynı rakiple son maça göre: yalnız iki maç da kayıpsa, aynı uzunluktaysa ve bu sefer daha çok sayı aldıysan. Kötüyse hiç
//                  söylenmez; iki skor da olduğu gibi yazılır.
//   Hedef          görev sandığı, sıradaki vuruş ustalığı ve turun kupası arasından en az yarısı bitmiş olup bitmesine oranla en az kalan.
//                  Sayılar kayıttan gelir, yuvarlanmaz; hiçbiri yarıyı geçmediyse satır yok ("az kaldı" uydurulmaz).
// Saf: UnityEngine yok, BotMac sınar (KayipKartlari()).
using System;

namespace BirdieSmash.Core
{
    public static class KayipKart
    {
        // Cümleyi ilk iki noktadan ayırır (Asya dillerinde ：). care boşsa cümle tek parça.
        public static void Ayir(string ipucu, bool tr, out string neden, out string care)
        {
            neden = ipucu; care = null; if (string.IsNullOrEmpty(ipucu)) return;
            int i = ipucu.IndexOfAny(new[] { ':', '：' }); if (i < 3 || i > ipucu.Length - 4) return;
            neden = ipucu.Substring(0, i).TrimEnd(); care = Basla(ipucu.Substring(i + 1).Trim(), tr);
        }
        // Çare satıra sığmazsa ilk yarısı yeter ("Topu önünde ve yüksekte karşıla."). Asya dillerinde virgülden bölünmez: ilk yarı yarım cümle kalıyor.
        public static string Kisa(string care)
        {
            if (string.IsNullOrEmpty(care)) return care; int i = care.IndexOf(", ", StringComparison.Ordinal);
            return i < 8 ? care : care.Substring(0, i) + ".";
        }
        static string Basla(string s, bool tr) { if (s.Length == 0) return s; char c = s[0]; return (c == 'i' && tr ? 'İ' : char.ToUpperInvariant(c)) + s.Substring(1); }

        static readonly int[] UZUNLUK = { 21, 15, 11, 7, 5 };
        // Skordan maç uzunluğu (uzatmada hedefi aşar: 13–11 → 11).
        public static int Uzunluk(int a, int b) { int en = Math.Max(a, b); foreach (var u in UZUNLUK) if (en >= u) return u; return 0; }
        public static bool Ilerledi(int eskiBen, int eskiRakip, int ben, int rakip)
        {
            int u = Uzunluk(ben, rakip);
            return u > 0 && eskiBen < eskiRakip && ben < rakip && Uzunluk(eskiBen, eskiRakip) == u && ben > eskiBen && rakip - ben < eskiRakip - eskiBen;
        }

        public enum Tur { Yok, SandikHazir, Sandik, Ustalik, Kupa }
        public struct Yakin { public Tur tur; public int var_, hedef, cizgi, kademe; public int Kalan { get { return hedef - var_; } } }
        public const float YARI = .5f;
        // sandikVar/sandikHedef: görev sandığının çentiği; ustalik: çizginin tam orta sayısı; basamak: kaybedilen kariyer basamağının turdaki
        // sırası (0..5; ilk kez geçilecek basamak değilse -1).
        public static Yakin Sec(int sandikVar, int sandikHedef, bool sandikHazir, Func<int, int> ustalik, int basamak)
        {
            var en = new Yakin(); if (sandikHazir) { en.tur = Tur.SandikHazir; return en; }
            float eo = 2;
            if (basamak >= 0) Dene(ref en, ref eo, new Yakin { tur = Tur.Kupa, var_ = basamak, hedef = KariyerVeri.BASAMAK });
            Dene(ref en, ref eo, new Yakin { tur = Tur.Sandik, var_ = sandikVar, hedef = sandikHedef });
            for (int i = 0; ustalik != null && i < Ustalik.N; i++)
            {
                int n = ustalik(i), e = Ustalik.SonrakiEsik(i, n); if (e <= 0) continue;
                Dene(ref en, ref eo, new Yakin { tur = Tur.Ustalik, var_ = n, hedef = e, cizgi = i, kademe = Ustalik.Kademe(i, n) });
            }
            return en;
        }
        static void Dene(ref Yakin en, ref float eo, Yakin y)
        {
            if (y.hedef <= 0 || y.var_ >= y.hedef) return; float k = y.Kalan / (float)y.hedef; if (k > 1 - YARI || k >= eo) return; eo = k; en = y;
        }
    }
}
