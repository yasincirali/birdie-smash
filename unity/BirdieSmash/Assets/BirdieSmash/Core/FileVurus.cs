// Üç file vuruşu (2026-12-20, yasin: "net dropda swipe'ın hızına yönüne göre shuttle'ın spin yönü ve dönüş fiziğini
// çeşitlendirelim"; seçim: "spinsiz net drop da yapılabilmeli ... vücudun o an aldığı şekil, bacakların duruşu, raketin duruşu
// da ideal şekilde olmalı. O yüzden üç ayrı file vuruşu olsun, rakibin de vuruş çeşitliliği artar").
//
// File önündeki (topun fileye uzaklığı < FILE_BOLGE) baş altı drop üç vuruştan biridir. Karar kaydırmanın biçiminden ve
// uçuşun geometrisinden çıkar; vuruşun yönü yine parmağın yönüdür ("kaydırma nereye, top oraya", 2026-11-22):
//   · Düz file  : düz kaydırma, hedef vuruş noktasının önünde. Spinsiz: tüy mantar önde döner, takla yok, slice yok.
//                 Raket yüzü açık, top bandın üstünden itilir (klip net / bh_net, hamle duruşu vurus_biyomekanigi.md §7).
//   · Spin file : kavisli kaydırma (fırçalama). Raket topun altından yana süpürür, tüy kendi ekseninde döner ve takla atar.
//                 Yayın yönü fırçanın yönünü, kaydırmanın hızı dönüş miktarını (spin 0,35–1) verir. Klip yöne göre
//                 net_spin (sağdan sola) / net_spin_sag (soldan sağa), backhand'de bh_net_spin (soldan sağa) / bh_net_spin_sol.
//   · Çapraz file: düz kaydırma, hedef vuruş noktasından CAPRAZ_M'den fazla yana. Raket yüzü çapraza açılır, bilek döner,
//                 temas gövdenin biraz daha önünde; top bandı boydan boya geçer (klip net_capraz / bh_net_capraz).
//
// Takla (kaynak: Collet 2023, arXiv 2310.11155; Cohen vd. 2015): slice sonrası tüy ~120 tur/sn döner, takla sırasında eksen
// uçuş yönüne dik olduğu için kısa bir kaldırma (Magnus, gerçekte 20–70 cm) olur, sonra mantar öne döner. Oyunda:
//   · taklaSure = file geçiş anı + TAKLA_T0 + TAKLA_T1·spin: top fileyi takla atarak geçer, sonra spin kadar daha döner; bu
//     süre içinde topa vuran (insan ya da rakip) temiz alamaz.
//   · Rakip takla süresinde vurursa kötü vuruş olasılığı +SPIN_HATA·spin (taban %12 → en çok ~%35) ve kısa dönüş yerine
//     kaldırma olasılığı +SPIN_LOB·spin. Oyuncu rakibin spin file'ını taklada alırsa sapma ×(1 + SPIN_SAPMA·spin) ve tam orta
//     olmaz: topu taklası bitince almak savunmadır.
//   · Risk: dönüş fazlaysa top bandın üstüne kalkar (çıkışa SPIN_KALDIR·spin m/s dikey hız; tam ortada yalnız %35'i). Kalkan
//     top rakibe öldürme fırsatıdır; risk ölçümü tool/unity_test/BotMac.cs FileVuruslari().
// Mikro hareket (2026-12-20, yasin: "topun fiziği de o spini gösterecek şekilde değil mi? çünkü tahmin edilemez mikro hareket
// yapıyor"). Kaynak: Peng vd. 2026 (Physics of Fluids, doi 10.1063/5.0343288: dönüş arttıkça iz türbülansı ve yan kuvvet büyür)
// ve "Shuttlecock trajectory during spin serves" (Physics of Fluids, doi 10.1063/5.0275494: uçuş üç evre: dönme, salınım,
// durulma; doğal dönüşün tersine verilen spin salınım evresini uzatır, yol öngörülemez). Collet 2023: sağ elin slice'ı doğal
// yönde (saat yönü tersine), sol elinki ters döner; ters dönüşte uçuş %20 uzun, düşüş daha dik. Oyunda takla süresince
// SpinTitre topa yan ve dikey ivme ekler: iki frekanslı, her vuruşta rastgele fazlı (tohum), takla bittikçe sönen bir salınım.
// Tahmin (Shuttle.Simulate: nişan, iniş halkası, rakibin koşusu) bunu bilmez: düşüş noktası her spin file'da birkaç santim
// kayar, top bandın üstünde ve inişte titrer. Ters spin (spinYon −1: forehand'de soldan sağa, sağ el için doğal yönün tersi)
// salınımı TERS_UZAT kadar uzatır ve sürüklenmeyi TERS_KD kadar artırır (daha kısa, daha dik iner). Fileyi geçip geçmeme kararı
// yine vuruş anındaki tahminden (netPred); titreşim top fileyi geçince başlar (karşılayanın göreceği kısım), top bandın içinden
// geçmez.
// Kurallar: spin rallide serbesttir (BWF 2023 ara kararı yalnız servisteki spini yasakladı); tek temas, raket topu taşımaz.
// Görünüm (Game/ShuttleView) taklayı spinYon yönünde çizer; ışık/parlama yok (yasin 2026-12-19: ayak işi ve vuruş hep görünür).
using System;

namespace BirdieSmash.Core
{
    public partial class Match
    {
        public const float FILE_BOLGE = 2.3f, CAPRAZ_M = 1.5f;
        public const float TAKLA_T0 = .1f, TAKLA_T1 = .9f, SPIN_MIN = .35f;
        public const float SPIN_HATA = .23f, SPIN_LOB = .45f, SPIN_SAPMA = .8f, SPIN_KALDIR = 1.2f;
        // Rakibin file önü drop'unda spin file seçme olasılığı (File tarzı Mika ×SPIN_FILE_STIL, Kolay'da ×.6).
        public const float OP_SPIN_P = .22f, SPIN_FILE_STIL = 1.8f;
        // Mikro hareket: yan ve dikey ivme genliği (m/s², spin 1'de), salınım frekansı (Hz, spin 0 → 1), ters spinin uzatması.
        public const float TITRE_YAN = 9f, TITRE_DIK = 3f, TITRE_F0 = 2.6f, TITRE_F1 = 1.6f, TERS_UZAT = 1.3f, TERS_KD = 1.1f;

        // Sonraki StartFlight'ın file vuruşu (vurusAdi gibi bir kez kullanılır).
        string sonrakiFile; float sonrakiSpin; int sonrakiSpinYon, sonrakiTitre = -1;   // sonrakiTitre: online karşı vuruşun tohumu
        public int fileDuz, fileSpin, fileCapraz, spinTaklada, opTakla, opTaklaKotu, opTaklaLob;   // istatistik (BotMac): opTakla* rakibin taklada aldığı toplar
        int taklaIpucu;   // "Tüy dönerken vurdun" öğretici yazısı: maçta ilk 2 kez

        // File önü baş altı drop mu (iki taraf için: y fileye uzaklıktan okunur).
        public static bool FileOnu(string type, bool over, float hy) { return type == "drop" && !over && Math.Abs(hy - Court.NET) < FILE_BOLGE; }

        // Tür kararı: spin (kavis) önce, sonra geometriye göre çapraz ya da düz.
        public static string FileTur(bool spinli, float hx, float tx) { return spinli ? "spin" : Math.Abs(tx - hx) > CAPRAZ_M ? "capraz" : "duz"; }

        // Kaydırma hızından dönüş miktarı: drop hız bandı 0–0,75; yavaş fırça az, hızlı fırça çok döndürür.
        public static float SpinMiktar(float sp) { return Math.Max(SPIN_MIN, Math.Min(1, SPIN_MIN + (1 - SPIN_MIN) * sp / .75f)); }

        // Ekrandaki yay yönünden fırça yönü: sola bükülen yay (kavis −1) raketi sağdan sola süpürür (spinYon +1).
        public static int SpinYon(int kavis) { return kavis > 0 ? -1 : 1; }

        // Canlı uçuşun her adımında (Update): takla süresince yan ve dikey mikro ivme. Saf fonksiyon (tohum + saat): online iki
        // taraf aynı tohumla aynı titreşimi görür; yan eksen hızdan çıktığı için aynada da doğru yöne döner.
        public static void SpinTitre(Shuttle t, float h)
        {
            if (!Taklada(t) || !t.netDone) return;   // fileyi geçene kadar yol tahminle aynı: top bandın içinden geçmez
            float vh = (float)Math.Sqrt(t.vx * t.vx + t.vy * t.vy); if (vh < .3f) return;
            float u = t.t / t.taklaSure, zarf = (1 - u) * (float)Math.Sqrt(1 - u), w = 6.2832f * (TITRE_F0 + TITRE_F1 * t.spin);
            float f1 = t.titre * .0246f, f2 = (t.titre * 37 % 256) * .0246f, f3 = (t.titre * 91 % 256) * .0246f;   // 0–2π fazlar
            float yan = TITRE_YAN * t.spin * zarf * ((float)Math.Sin(w * t.t + f1) + .5f * (float)Math.Sin(1.7f * w * t.t + f2));
            float dik = TITRE_DIK * t.spin * zarf * (float)Math.Sin(1.3f * w * t.t + f3);
            t.vx += -t.vy / vh * yan * h; t.vy += t.vx / vh * yan * h; t.vz += dik * h;
        }

        public static bool Taklada(Shuttle t) { return t != null && t.spin > 0 && !t.dead && t.t < t.taklaSure; }

        void FileHazirla(string tur, float spin, int yon) { sonrakiFile = tur; sonrakiSpin = tur == "spin" ? spin : 0; sonrakiSpinYon = yon; }

        // StartFlight'tan: yeni uçuşa file türünü ve taklayı yazar. Türü önceden seçilmemiş file önü drop (rakibin gevşek topu, imza,
        // aldatma, antrenör beslemesi, online karşı vuruş) uçuşundan okunur: slice spin file'dır, gerisi düşüş noktasına göre.
        void FileUygula(Shuttle t, bool isServe, bool slice)
        {
            bool fo = !isServe && t.vurus != "block" && FileOnu(t.type, t.hz > 2.0f, t.hy);
            SimResult r = fo ? Shuttle.Simulate(t.x, t.y, t.z, t.vx, t.vy, t.vz, false, t.kd) : null;
            if (sonrakiFile == null && fo)
            {
                sonrakiFile = FileTur(slice, t.hx, r.x); sonrakiSpin = slice ? .85f : 0; if (sonrakiSpinYon == 0) sonrakiSpinYon = R01() < .5f ? 1 : -1;
            }
            if (!fo) { sonrakiFile = null; sonrakiSpin = 0; sonrakiSpinYon = 0; sonrakiTitre = -1; return; }
            t.fileTur = sonrakiFile; t.spin = sonrakiSpin; t.spinYon = sonrakiSpinYon == 0 ? 1 : sonrakiSpinYon;
            // Takla fileyi geçerken sürer ve geçtikten sonra spin kadar uzar: karşılayan topu ya taklada alır ya da bekleyip daha alçakta.
            t.taklaSure = t.spin > 0 ? (r.net != null ? r.net.t : r.t * .5f) + TAKLA_T0 + TAKLA_T1 * t.spin * (t.spinYon < 0 ? TERS_UZAT : 1) : 0;
            // Görünüş (2026-12-20, r451 yakın kareleri): kapaklanma file geçişinden TAKLA_T0 sonra biter, takla süresinin kalanı salınımdır
            // (Peng 2026: kapaklanma, salınım, durulma). Eskiden tam turlar bütün takla süresine yayılıyordu; son tur yavaşlarken tüy inişin
            // ilk yarısını etek önde uçuyordu.
            t.taklaDon = t.spin > 0 ? (r.net != null ? r.net.t : r.t * .5f) + TAKLA_T0 : 0;
            if (t.spin > 0) { t.titre = sonrakiTitre >= 0 ? sonrakiTitre : (int)((uint)(t.hx * 7919 + t.hy * 104729 + t.hz * 1299709 + rally * 31) % 256u); if (t.spinYon < 0) t.kd *= TERS_KD; }   // tohum vuruş noktasından (rng akışına dokunmaz)
            if (t.fileTur == "duz") fileDuz++; else if (t.fileTur == "spin") fileSpin++; else if (t.fileTur == "capraz") fileCapraz++;
            sonrakiFile = null; sonrakiSpin = 0; sonrakiSpinYon = 0; sonrakiTitre = -1;
        }

        // Dönüşün kaldırma riski: çıkış dikey hızına eklenir (nişan alındıktan sonra; tahmin ve canlı uçuş aynı hızla başlar).
        public static float SpinKaldir(float spin, string q) { return spin <= 0 ? 0 : SPIN_KALDIR * spin * (q == "perfect" ? .35f : 1); }

        // File klibi: el klibi (net / bh_net) file türüne göre ayrılır; modelde klip yoksa var olana düşer.
        public static string FileKlip(string c, string tur, int yon)
        {
            bool bh = c == "bh_net"; if (!bh && c != "net") return c;
            string k = tur == "spin" ? (bh ? (yon > 0 ? "bh_net_spin_sol" : "bh_net_spin") : (yon > 0 ? "net_spin" : "net_spin_sag"))
                     : tur == "capraz" ? (bh ? "bh_net_capraz" : "net_capraz") : c;
            if (HasClip(k)) return k;
            if (tur == "spin") { string y = bh ? "bh_net_spin" : "net_spin"; if (HasClip(y)) return y; }
            return c;
        }

        // Rakibin file önü drop'unun türü: kavis yok, spin olasılıkla; çapraz geometriden.
        void OpFileSec(float hx, float tx, bool slice)
        {
            float p = OP_SPIN_P * (stil.id == "file" ? SPIN_FILE_STIL : 1) * (easy ? .6f : 1);
            bool spinli = slice || R01() < p;
            string tur = FileTur(spinli, hx, tx);
            FileHazirla(tur, spinli ? (slice ? .85f : .4f + R01() * .5f) : 0, R01() < .5f ? 1 : -1);
        }
    }
}
