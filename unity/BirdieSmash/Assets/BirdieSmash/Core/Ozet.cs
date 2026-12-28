// Maç sonu özeti ve mağaza puanı kararı (HTML ozetKart / ozetIpucu / puanBak ile aynı kural). Saf C#: bot testi sırayı ve
// koşulu doğrular.
//   Özet (Ar-Ge 23 Eki #2): 12 sayılık paragraf yerine sabit öncelik listesinden sıfır olmayan ilk iki kart + tek ipucu.
//   Ortalamaya göre seçmek geçmiş kaydı isterdi; sabit liste yeter. Ralli 8'in altındaysa öne çıkmaz; hiçbir kart yoksa
//   en uzun ralli tek kart kalır. İpucu: yenilgide tek ölçü (dışarı giden vuruşlar, bırakılmayan dışarı top, mükemmel),
//   galibiyette ipucu yok (2026-10-30 Ar-Ge #3: "Bu maçta kalan görev" yıldız satırının tekrarıydı). Tam liste "Ayrıntılar" ardında (Hud).
//   Puan (Ar-Ge 23 Eki #1, App Store 5.6.1): kariyer basamağı açan galibiyet ya da 3. toplam galibiyet, ömür boyu en
//   fazla 3 kez; sonuç ekranından 1,5 sn sonra yalnız sistem penceresi (GameRoot). Kendi ön sorumuz yok.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    public static class Ozet
    {
        public struct Kart { public int deger; public string ad; }
        static readonly string[] SIRA = { "En uzun ralli", "Mükemmel", "Smaç", "Rakip yetişemedi", "Aldatma", "File vuruşu", "Uzanma", "Tepeden", "Split step" };
        // 2026-11-13 inceleme (fikir 07:05 #1): eşik yalnız rallide (8) vardı, diğerleri 1'den öne çıkıyordu; sıradan maçta kart
        // "1 Mükemmel · 1 Smaç" diye övüyordu. Artık her istatistiğin kendi eşiği var; geçen yoksa en uzun ralli tek kart kalır
        // (çoğu maçta tek kart). Kişisel rekor önceliği yapılmadı: rekor Match’te değil Ayar’da, Core’a taşımak ayrı iş.
        static readonly int[] ESIK = { 8, 3, 3, 3, 2, 2, 2, 2, 6 };
        // "Rakip yetişemedi" (2026-11-14 inceleme, fikir 22:05 #5): yerleştirme oyunu (derine at, önden çek) smaç dışı bir kazanma
        // yolu; Match.gecKalma yalnız ölçüm araçlarındaydı (kart içeri düşeni sayar: yetisSayi). Smaç ve mükemmelden sonra, eşik 3; yeni görev ya da ödül yok.
        static int Deger(Match M, int i)
        {
            switch (i) { case 0: return M.maxRally; case 1: return M.perfects; case 2: return M.smashes; case 3: return M.yetisSayi; case 4: return M.deceives; case 5: return M.kills; case 6: return M.saves; case 7: return M.tepeden; default: return M.splits; }
        }
        public static List<Kart> Kartlar(Match M)
        {
            var o = new List<Kart>();
            for (int i = 0; i < SIRA.Length && o.Count < 2; i++) { int v = Deger(M, i); if (v >= ESIK[i]) o.Add(new Kart { deger = v, ad = SIRA[i] }); }
            if (o.Count == 0) o.Add(new Kart { deger = M.maxRally, ad = SIRA[0] });
            return o;
        }
        // Kaybın tek nedeni (2026-11-08 inceleme, fikir 07:05 #1): ipucu yazısı ile önerilen ders düğmesi ayrı kurallarla seçiliyordu
        // (rakip 4 kez file önüne bıraktı → yazı "öne erken çık", düğme "Savunma"). İkisi bu sırayı okur: kendi dışarılarım >
        // rakibin sayı kaynağı (≥3) > genel. Böylece kayıp kartı tek bir "neden + ne yap" söyler.
        public const int NEDEN_GENEL = 0, NEDEN_DISARI = 1, NEDEN_RAKIP_SMAC = 2, NEDEN_RAKIP_FILE = 3, NEDEN_VURUS = 4, NEDEN_YER = 5;
        // 2026-12-20 en çok kaçan vuruş (yasin "Hepsine başla", öneri belgesi #5 "Yakın kayıp ve koç notu"): kendi topumun fileye
        // takıldığı ya da dışarı gittiği vuruşlar türüne göre sayılır (Match.kacan, servis hariç). Bir tür en az 2 kez kaçtıysa ve
        // en çok kaçan oysa kaybın tek nedeni o: ipucu o vuruşun adıyla tek çare söyler, ders düğmesi o vuruşun dersini açar
        // (KACAN_DERS). Kendi dışarılarımdan (NEDEN_DISARI) önce gelir: aynı bilgi, ama hangi vuruş olduğunu da söyler.
        // Eşitlikte KACAN_SIRA'daki önce gelen. Dil suçlayıcı değil: ne oldu + ne yapılır (çeviriler Game/Lang + dil/*.json).
        public static readonly string[] KACAN_SIRA = { "smash", "clear", "drop", "kill", "drive", "lift", "push", "block" };
        public static readonly string[] KACAN_DERS = { "duz_smac", "derin", "drop", "kill", "drive", "lift", "push", "blok" };
        public static readonly string[] KACAN_IPUCU = {
            "Smaç {0} kez fileye ya da dışarı gitti: topu önünde ve yüksekte karşıla, çizginin biraz içine vur.",
            "Clear {0} kez fileye ya da dışarı gitti: yüksek vur, dip çizginin biraz önüne düşür.",
            "Drop {0} kez fileye ya da dışarı gitti: yavaş vur, file bandını rahat aşsın.",
            "File öldürme {0} kez fileye ya da dışarı gitti: topu bandın üstündeyken kısa ve aşağı vur.",
            "Drive {0} kez fileye ya da dışarı gitti: omuz hizasında düz vur, kenar çizginin içine yönel.",
            "Lift {0} kez fileye ya da dışarı gitti: alttan yüksek kaldır, dip çizginin önüne düşür.",
            "Push {0} kez fileye ya da dışarı gitti: yumuşak it, orta sahaya düşür.",
            "Blok {0} kez fileye ya da dışarı gitti: raketi sabit tut, topu file önüne bırak." };
        public const int KACAN_ESIK = 2;
        // Topun türü (sayaç anahtarı): sıçrayarak smaç smaç sayılır; alttan clear (hz < 2 m, Dril.VurusAdi ile aynı) lift.
        public static string KacanTur(Shuttle t)
        {
            if (t == null) return null; string v = t.vurus ?? t.type;
            if (v == "jump") v = "smash"; else if (v == "clear" && t.hz < 2.0f) v = "lift";
            return Array.IndexOf(KACAN_SIRA, v) >= 0 ? v : null;
        }
        // En çok kaçan türün KACAN_SIRA sırası; yoksa (eşik altı) -1.
        public static int EnCokKacan(Match M, out int sayi)
        {
            sayi = 0; int en = -1;
            for (int i = 0; i < KACAN_SIRA.Length; i++) { int v; if (M.kacan.TryGetValue(KACAN_SIRA[i], out v) && v >= KACAN_ESIK && v > sayi) { sayi = v; en = i; } }
            return en;
        }
        public static int Neden(Match M)
        {
            int ks; if (EnCokKacan(M, out ks) >= 0) return NEDEN_VURUS;
            if (M.outsBen >= 2) return NEDEN_DISARI;
            int rs = M.rakipSmacSayi, rf = M.rakipFileSayi;
            if (System.Math.Max(rs, rf) >= 3) return rs >= rf ? NEDEN_RAKIP_SMAC : NEDEN_RAKIP_FILE;
            if (M.rakipYerSayi >= 3) return NEDEN_YER;   // 2026-12-28: tek bir vuruş öne çıkmıyor ama toplar kortuma düştü (eskiden genel cümle)
            return NEDEN_GENEL;
        }
        // Dönüş: Türkçe kalıp + yer tutucu değeri (çeviri görünümde L.T ile; Core dil bilmez).
        public const string YER_IPUCU = "Rakibin {0} topu kortuna düştü: vurduktan sonra ortaya dön, topu erken karşıla.";
        public const string IMZA_IPUCU = "İmza vuruşu {0}: {1}.";
        // Kayıpta imza ipucu koşulu (Ipucu ve Dril.Oner aynı yerden sorar: yazı ve ders düğmesi aynı vuruştan bahseder).
        public static ImzaBilgi ImzaKaybi(Match M)
        {
            if (M.imzaSay < 1 || M.okudun >= M.imzaSay || M.stil == null || !M.stil.patron) return null;
            var im = KariyerVeri.Imza(M.stil.imza); return im != null && im.cevap.Length > 0 ? im : null;
        }
        public static string Ipucu(Match M, bool won, out object arg)
        {
            arg = null;
            if (won) return null;
            // İmza önce (2026-11-16 07:11 inceleme, fikir 07:05 #1): patron finalinde imza en az bir kez geldi ve okunmadıysa kaybın
            // öğrenilecek tek şeyi o; genel cümle yerine imzanın adı ve cevabı (kart verisi, metin zaten çevrili). arg = ImzaBilgi:
            // görünüm iki parçayı ayrı çevirir. Okuduysa ya da imza hiç gelmediyse eski sıra (sıfır sayaç kuralı).
            var im = ImzaKaybi(M); if (im != null) { arg = im; return IMZA_IPUCU; }
            int kn, ki = EnCokKacan(M, out kn); if (ki >= 0) { arg = kn; return KACAN_IPUCU[ki]; }
            if (M.outsBen >= 2) { arg = M.outsBen; return "{0} vuruşun dışarı gitti: çizgiden biraz içeriye nişan al."; }
            // Rakibe özel ipucu (2026-11-07 inceleme, fikir 00:03 #2): genel cümle üçüncü kayıptan sonra okunmuyor; rakibin sayı
            // kaynağı ≥3 ise adıyla tek çare. Kendi dışarılarım önce gelir (kendi hatam daha kolay düzelir). Oyuncuyu suçlamaz.
            int rs = M.rakipSmacSayi, rf = M.rakipFileSayi;
            int nd = Neden(M); if (nd == NEDEN_YER) { arg = M.rakipYerSayi; return YER_IPUCU; }
            if (nd >= NEDEN_RAKIP_SMAC) { arg = M.RakipAd(false); return rs >= rf ? "{0} smaçla sayı topladı: biraz geride bekle, smaçı karşılamaya hazır ol." : "{0} file önüne bıraktı: vurduktan sonra ortaya dön, öne erken çık."; }
            if (M.outsLeft == 0) return "Dışarı gidecek topu bırak: sayı senin olur.";
            if (M.perfects == 0) return "Top parlayınca topun tam üstünden geç: mükemmel vuruş gelir.";
            return "Uzun rallide nefesini clear ile topla.";
        }
        // 2026-12-20 yakın kayıp (öneri belgesi #5): en çok 2 sayı farkla yenilgi. Maç sonu başlığı "Çok yakındı", alt not farkı söyler
        // ve ana düğme aynı rakibe Rövanş olur (GameRoot.EndMatch). Antrenman/görev sayılmaz.
        public const int YAKIN_FARK = 2;
        public static int YakinKayip(Match M, bool won)
        {
            if (won || M.ogr != null || M.Dril != null) return 0;
            int f = M.sc[1] - M.sc[0]; return f >= 1 && f <= YAKIN_FARK ? f : 0;
        }
        public const int PUAN_AZAMI = 3;
        public static bool PuanIste(bool won, bool basamakAcildi, int winsSonra, int sayac)
        {
            return won && sayac < PUAN_AZAMI && (basamakAcildi || winsSonra == 3);
        }
    }
}
