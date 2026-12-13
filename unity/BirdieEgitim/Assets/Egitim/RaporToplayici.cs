// Rapor: ajanın (ya da sezgisel botun) oynadığı maçlardan denge, zorluk eğrisi ve oynanış bulguları (2026-12-13).
// Yöntem: tek, sabit becerili oyuncu bütün basamaklara karşı oynar; basamaklar arasındaki galibiyet farkı rakibin zorluğunu
// ölçer (BotMac/Denge'nin betikli botla yaptığının öğrenen oyuncuyla hâli). Öğrenen ajanın ek değeri: betikli botun
// denemediği baskın stratejiyi (tek vuruşla kazanma, servis istismarı) bulur. Bayraklar yalnız yeterli örnekte (n ≥ 8) çıkar,
// eşikler kaynaksız tasarım tahminidir ve raporda yazılı. Saf C#: mono ile de derlenir.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BirdieSmash.Core;

namespace BirdieSmash.Egitim
{
    public sealed class RaporToplayici
    {
        sealed class Hucre
        {
            public int mac, galibiyet, kesilen, sayiBiz, sayiOn, ralliTop, ralliN, vurus, servis;
            public readonly Dictionary<string, int> vurusTur = new Dictionary<string, int>(), kazandiran = new Dictionary<string, int>(),
                kaybettiren = new Dictionary<string, int>(), hatam = new Dictionary<string, int>(), nedenBiz = new Dictionary<string, int>(), nedenOn = new Dictionary<string, int>();
            public float Oran { get { return mac > 0 ? galibiyet / (float)mac : 0; } }
        }

        readonly Dictionary<long, Hucre> h = new Dictionary<long, Hucre>();
        public string politika = "?", model = "-"; public int adim; public bool insan = true;
        static long K(OrtamAyar a) { return a.zorluk * 1000L + a.g + (a.kolay ? 0 : 100000L); }
        Hucre H(OrtamAyar a) { Hucre c; if (!h.TryGetValue(K(a), out c)) h[K(a)] = c = new Hucre(); return c; }
        static void Say(Dictionary<string, int> d, string k) { if (k == null) k = "?"; int n; d.TryGetValue(k, out n); d[k] = n + 1; }

        public void Vurus(OrtamAyar a, string tur, bool servis) { var c = H(a); if (servis) c.servis++; else { c.vurus++; Say(c.vurusTur, tur); } }
        // Son vuran kim: sayıyı kazananın son vuruşu "kazandıran" (winner), kaybedenin son vuruşu hata. Ben kaybettiğimde son vuran
        // bensem bu benim hatam (hatam), rakipse rakibin kazandıran vuruşu (kaybettiren).
        public void Sayi(OrtamAyar a, bool ben, int ralli, string neden, bool sonVuranBen, string vurus)
        {
            var c = H(a); c.ralliTop += ralli; c.ralliN++;
            if (ben) { c.sayiBiz++; Say(c.nedenBiz, neden); if (sonVuranBen) Say(c.kazandiran, vurus); }
            else { c.sayiOn++; Say(c.nedenOn, neden); if (sonVuranBen) Say(c.hatam, vurus); else Say(c.kaybettiren, vurus); }
        }
        public void Mac(OrtamAyar a, int biz, int on, bool kesildi) { var c = H(a); c.mac++; if (biz > on) c.galibiyet++; if (kesildi) c.kesilen++; }

        static string P(float v) { return (v * 100).ToString("0", CultureInfo.InvariantCulture) + "%"; }
        static string F(float v) { return v.ToString("0.0", CultureInfo.InvariantCulture); }
        static string Ust(Dictionary<string, int> d, int n)
        {
            int t = d.Values.Sum(); if (t == 0) return "-";
            return string.Join(", ", d.OrderByDescending(k => k.Value).Take(n).Select(k => k.Key + " " + P(k.Value / (float)t)));
        }
        static string BasAd(int g) { var k = KariyerVeri.Al(g); var t = KariyerVeri.Turlar[KariyerVeri.TurOf(g)]; return (t.ad ?? t.id) + " " + (KariyerVeri.BasOf(g) + 1) + (KariyerVeri.Final(g) ? " (final)" : "") + (k != null && k.yer != null ? " · " + k.yer : ""); }

        public string Markdown()
        {
            var sb = new StringBuilder(); var bayrak = new List<string>();
            sb.AppendLine("# Birdie Smash ML-Agents raporu");
            sb.AppendLine();
            sb.AppendLine("- İnsan sınırları: " + (insan ? "açık (≈200 ms tepki, kaydırma ve isabet saçılımı)" : "kapalı (kusursuz tepki)"));
            sb.AppendLine("- Oyuncu: " + politika + (adim > 0 ? ", " + adim.ToString("N0", CultureInfo.InvariantCulture) + " eğitim adımı" : "") + ", model " + model);
            sb.AppendLine("- Maç: " + h.Values.Sum(c => c.mac) + ", sayı " + h.Values.Sum(c => c.ralliN) + "; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).");
            sb.AppendLine("- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.");
            foreach (var grup in h.GroupBy(k => new { z = (int)(k.Key % 100000L / 1000), kolay = k.Key < 100000L }).OrderBy(x => x.Key.kolay ? 0 : 1).ThenBy(x => x.Key.z))
            {
                string zad = BirdieOrtam.ZORLUK_AD[grup.Key.z] + (grup.Key.kolay ? ", otomatik koşu" : ", elle koşu");
                sb.AppendLine(); sb.AppendLine("## " + zad); sb.AppendLine();
                sb.AppendLine("| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |");
                sb.AppendLine("|---|---|---|---|---|---|---|---|");
                float onceki = -1; int oncekiTur = -1;
                // Oyuncu bu kademeye göre çok zayıf ya da çok güçlüyse basamak farkı ölçülemez (hepsi %0 ya da %100): hücre bayrağı
                // yerine tek not düşülür, yoksa liste gürültüye boğulur.
                float ort = (float)grup.Average(x => x.Value.Oran); bool olculur = ort >= .15f && ort <= .85f;
                if (!olculur) bayrak.Add(zad + ": oyuncunun ortalama galibiyeti " + P(ort) + ", zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).");
                foreach (var kv in grup.OrderBy(x => x.Key % 1000))
                {
                    int g = (int)(kv.Key % 1000); var c = kv.Value; float ralli = c.ralliN > 0 ? c.ralliTop / (float)c.ralliN : 0;
                    sb.AppendLine("| " + BasAd(g) + " | " + c.mac + (c.kesilen > 0 ? " (" + c.kesilen + " kesik)" : "") + " | " + P(c.Oran) + " | " + c.sayiBiz + "-" + c.sayiOn + " | " + F(ralli) + " | " + Ust(c.kazandiran, 2) + " | " + Ust(c.hatam, 2) + " | " + Ust(c.kaybettiren, 2) + " |");
                    if (c.mac < 8 || !olculur) { onceki = -1; continue; }
                    int tur = KariyerVeri.TurOf(g);
                    if (tur == oncekiTur && onceki >= 0 && c.Oran - onceki >= .15f) bayrak.Add(zad + ": " + BasAd(g) + " bir öncekinden kolay (" + P(onceki) + " → " + P(c.Oran) + "). Zorluk eğrisi kırık.");
                    if (KariyerVeri.Final(g) && (c.Oran < .1f || c.Oran > .9f)) bayrak.Add(zad + ": " + BasAd(g) + " finalinde galibiyet " + P(c.Oran) + ".");
                    int tk = c.kazandiran.Values.Sum();
                    if (tk >= 20) { var ust = c.kazandiran.OrderByDescending(x => x.Value).First(); if (ust.Value / (float)tk >= .45f) bayrak.Add(zad + ": " + BasAd(g) + " sayıların " + P(ust.Value / (float)tk) + "'i tek vuruşla (" + ust.Key + "). Baskın strateji adayı."); }
                    if (c.ralliN >= 20 && ralli < 3) bayrak.Add(zad + ": " + BasAd(g) + " ortalama ralli " + F(ralli) + ". Sayılar çok kısa.");
                    if (c.kesilen > 0) bayrak.Add(zad + ": " + BasAd(g) + " " + c.kesilen + " maç 30 dakikada bitmedi.");
                    onceki = c.Oran; oncekiTur = tur;
                }
                var tum = grup.Select(x => x.Value).ToList();
                var vt = new Dictionary<string, int>(); var nb = new Dictionary<string, int>(); var no = new Dictionary<string, int>();
                foreach (var c in tum) { foreach (var x in c.vurusTur) vt[x.Key] = (vt.ContainsKey(x.Key) ? vt[x.Key] : 0) + x.Value; foreach (var x in c.nedenBiz) nb[x.Key] = (nb.ContainsKey(x.Key) ? nb[x.Key] : 0) + x.Value; foreach (var x in c.nedenOn) no[x.Key] = (no.ContainsKey(x.Key) ? no[x.Key] : 0) + x.Value; }
                sb.AppendLine(); sb.AppendLine("Oyuncunun vuruş dağılımı: " + Ust(vt, 8) + ".");
                sb.AppendLine("Kazanılan sayının nedeni: " + Ust(nb, 5) + ". Kaybedilen: " + Ust(no, 5) + ".");
            }
            sb.AppendLine(); sb.AppendLine("## Bayraklar"); sb.AppendLine();
            if (bayrak.Count == 0) sb.AppendLine("Bayrak yok."); else foreach (var b in bayrak) sb.AppendLine("- " + b);
            return sb.ToString();
        }
    }
}
