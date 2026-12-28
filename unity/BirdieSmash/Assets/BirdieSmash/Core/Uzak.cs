// Uzak rakip (2026-11-07, yasin: "online karşılıklı oynanacak hale getirmeliyiz"; rapor
// https://claude.ai/artifact/V2uZN5PBYvFSP3GC3RAynf). Online 1v1'in çekirdek tarafı: rakibin yapay zekâsı kapanır, vuruşu,
// servisi, sayısı ve koşusu karşı telefondan paket olarak gelir. Taşıma (Relay/Lobi) burada YOK; bu dosya yalnız ne
// gönderileceğini ve gelenin nasıl uygulanacağını bilir, böylece BotMac iki çekirdeği gecikmeli bir kuyrukla birbirine
// bağlayıp ağsız test eder (IkizMaclar).
//
// Neden kare kare durum değil vuruş olayı: badmintonda karar vuruşta verilir, top uçuşu (Shuttle fiziği) aynı
// parametrelerle iki telefonda aynı hesaplanır. Vuran taraf vuruşu kendi çekirdeğinde hemen oynatır (gecikmesiz his),
// ~40 baytlık paket karşıya gider; karşı taraf aynalayıp gecikme kadar ileri sarar (100 ms = 0,6–1,4 sn'lik uçuşun %10'u).
//
// Otorite: sayıya topu KARŞILAYAN taraf karar verir (alıcı otoritesi). Rakibin vurduğu topu ben değerlendiririm (içeri,
// dışarı, file, yetişemedim) ve Sayi paketi gönderirim; kendi vurduğum top düşünce çekirdeğim bekler: o arada rakibin vuruş
// paketi gelirse top dirilir (rakip yere değmeden yetişmiştir), Sayi gelirse onun kararı uygulanır. Neden "düştüğü taraf"
// değil: fileye yakın düşüşte iki çekirdeğin ağ durumu (NetWave) farklı olabilir ve iki taraf aynı topa birlikte karar
// verirdi; her uçuşun tek hakemi olunca çift sayı imkânsız.
//
// Online'da zaman yerel olarak bükülmez: vuruş penceresi ağır çekimi (PencereAdim), vuruş donması (freeze) ve sayı ağır
// çekimi kapalıdır. Bükülen yerel saat karşı tarafın topu yerde bekletmesine (görünür "düştü-dirildi") yol açardı.
// Rakibe ait yapay zekâ yolları (PlanIntercept'in rakip kolu, imza, aldatma, OpServe, MoveAcc) uzak kipte çalışmaz.
// Uzak kip kapalıyken (uzak == null) Match davranışı birebir eskisi; her kanca "uzak != null" ile korunur.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace BirdieSmash.Core
{
    public enum PaketTur : byte { Vurus = 1, Sayi = 2, Konum = 3, Ayrildi = 4 }   // Ayrildi: gönderen maçtan çekildi (hükmen yenilgi), gövde yok

    // Tek paket türü (alanların kullanılmayanı 0): Vurus = temas noktası + hız + tür; Sayi = kazanan + neden + skor;
    // Konum = oyuncunun kort noktası. Koordinatlar GÖNDERENİN çerçevesinde; alan Uygula sırasında aynalar.
    public class UzakPaket
    {
        public PaketTur tur; public int sira;
        public float hx, hy, hz, vx, vy, vz;
        public bool servis, super, slice; public string tip, vurus, q, servisTur;
        // 2026-12-20 üç file vuruşu (Core/FileVurus): paketin SONUNA eklenir; eski sürüm fazla baytı okumaz, yeni sürüm eski pakette
        // bulamazsa türü uçuştan kendisi çıkarır (Match.FileUygula). spin 0–255 = 0–1.
        public string fileTur; public float spin; public int spinYon, titre;
        public bool benKazandim; public string neden; public int sc0, sc1;
        public float x, y;

        public const byte SURUM = 1;
        public byte[] Yaz()
        {
            using (var ms = new MemoryStream(64)) using (var w = new BinaryWriter(ms, Encoding.UTF8))
            {
                w.Write(SURUM); w.Write((byte)tur); w.Write((ushort)Math.Max(0, Math.Min(65535, sira)));
                if (tur == PaketTur.Vurus)
                {
                    w.Write(hx); w.Write(hy); w.Write(hz); w.Write(vx); w.Write(vy); w.Write(vz);
                    w.Write((byte)((servis ? 1 : 0) | (super ? 2 : 0) | (slice ? 4 : 0)));
                    Yazi(w, tip); Yazi(w, vurus); Yazi(w, q); Yazi(w, servisTur);
                    Yazi(w, fileTur); w.Write((byte)Math.Max(0, Math.Min(255, (int)Math.Round(spin * 255)))); w.Write((sbyte)Math.Sign(spinYon)); w.Write((byte)(titre & 255));
                }
                else if (tur == PaketTur.Sayi) { w.Write(benKazandim); Yazi(w, neden); w.Write((byte)sc0); w.Write((byte)sc1); }
                else if (tur == PaketTur.Konum) { w.Write(x); w.Write(y); }
                return ms.ToArray();
            }
        }
        public static UzakPaket Oku(byte[] b)
        {
            try
            {
                using (var r = new BinaryReader(new MemoryStream(b), Encoding.UTF8))
                {
                    if (r.ReadByte() != SURUM) return null;   // başka sürümün paketi: uygulanmaz (eşleştirme sürümü ayırır)
                    var p = new UzakPaket { tur = (PaketTur)r.ReadByte(), sira = r.ReadUInt16() };
                    if (p.tur == PaketTur.Vurus)
                    {
                        p.hx = r.ReadSingle(); p.hy = r.ReadSingle(); p.hz = r.ReadSingle(); p.vx = r.ReadSingle(); p.vy = r.ReadSingle(); p.vz = r.ReadSingle();
                        byte f = r.ReadByte(); p.servis = (f & 1) != 0; p.super = (f & 2) != 0; p.slice = (f & 4) != 0;
                        p.tip = Oku(r); p.vurus = Oku(r); p.q = Oku(r); p.servisTur = Oku(r);
                        if (r.BaseStream.Position < r.BaseStream.Length) { p.fileTur = Oku(r); p.spin = r.ReadByte() / 255f; p.spinYon = r.ReadSByte(); if (r.BaseStream.Position < r.BaseStream.Length) p.titre = r.ReadByte(); else p.titre = -1; }
                    }
                    else if (p.tur == PaketTur.Sayi) { p.benKazandim = r.ReadBoolean(); p.neden = Oku(r); p.sc0 = r.ReadByte(); p.sc1 = r.ReadByte(); }
                    else if (p.tur == PaketTur.Konum) { p.x = r.ReadSingle(); p.y = r.ReadSingle(); }
                    else if (p.tur != PaketTur.Ayrildi) return null;
                    return p;
                }
            }
            catch (Exception) { return null; }   // bozuk paket: yok sayılır (taşıma güvenilir; bu yalnız savunma)
        }
        static void Yazi(BinaryWriter w, string s) { var b = s == null ? new byte[0] : Encoding.UTF8.GetBytes(s); w.Write((byte)Math.Min(255, b.Length)); w.Write(b, 0, Math.Min(255, b.Length)); }
        static string Oku(BinaryReader r) { int n = r.ReadByte(); return n == 0 ? null : Encoding.UTF8.GetString(r.ReadBytes(n)); }
    }

    // Çekirdeğin ağ ucu: giden kuyruğu taşıma boşaltır, gelen paketleri Al ile verir. gecikme = tek yön tahmini (sn);
    // taşıma RTT/2 ölçüp yazar, rakibin vuruşu bu kadar ileri sarılır.
    public class UzakBag
    {
        public readonly List<byte[]> giden = new List<byte[]>();
        public readonly List<UzakPaket> gelen = new List<UzakPaket>();
        public float gecikme;
        public const float KONUM_ARALIK = .1f;   // 10 Hz: görünüm ara değerle yumuşatır, ayak işi mesafeden seçilir
        public int gidenSayi, gidenBayt;
        public bool kopusBende;   // Oturum koptu ve kopuş bu telefondan (Oturum.cs 2026-12-14): yerel Ayrildi kendi yenilgimdir
        public void Al(byte[] b) { var p = UzakPaket.Oku(b); if (p != null) gelen.Add(p); }
        internal void Gonder(UzakPaket p) { var b = p.Yaz(); giden.Add(b); gidenSayi++; gidenBayt += b.Length; }
    }

    public partial class Match
    {
        public UzakBag uzak;
        float uzakIleri, uzakKonumT, uzakHx = float.NaN, uzakHy, uzakVx, uzakVy, uzakYas, uzakVurusT;
        bool uzakBekle, uzakSayiUyguluyor;
        public bool UzakBekliyor { get { return uzakBekle; } }   // top karşı kortta düştü, rakibin kararı bekleniyor

        // Ayna: herkes kendini kortun altında (y > NET) görür.
        static float AynaX(float x) { return Court.CW - x; }
        static float AynaY(float y) { return Court.L - y; }

        // StartFlight'tan (from == "me"): vuruşumu karşıya bildir. sira = bu uçuşun ralli numarası.
        void UzakVurusGonder(string q)
        {
            uzak.Gonder(new UzakPaket { tur = PaketTur.Vurus, sira = rally, hx = s.hx, hy = s.hy, hz = s.hz, vx = s.vx, vy = s.vy, vz = s.vz,
                servis = s.serve, super = s.super, slice = s.slice, tip = s.type, vurus = s.vurus, q = q, servisTur = s.servisTur,
                fileTur = s.fileTur, spin = s.spin, spinYon = s.spinYon, titre = s.titre });
            uzakBekle = false;
        }

        // Point'ten: kararı ben verdiysem (rakibin topunu ben karşıladım) karşıya bildir.
        void UzakSayiGonder(string winner, string why)
        {
            if (uzakSayiUyguluyor) return;
            int wi = winner == "me" ? 0 : 1;
            uzak.Gonder(new UzakPaket { tur = PaketTur.Sayi, sira = rally, benKazandim = winner == "me", neden = why, sc0 = sc[0] + (wi == 0 ? 1 : 0), sc1 = sc[1] + (wi == 1 ? 1 : 0) });
        }

        // Land'den: kendi vurduğum top düştüyse karar rakibin, sayı verilmez, bekle (true döner). Top yere değdiği an ölü
        // sayılmaz: rakip kendi çekirdeğinde yere değmeden yetişmiş olabilir ve paketi gecikme kadar sonra gelir. Bu payda top
        // zeminde durur (ses, sekme, çizgi kamerası yok), vuruş gelirse dirilir; pay bitince düşüş görünür, karar yine beklenir.
        float uzakYerAt = float.NaN;
        public const float UZAK_YER_PAY = .06f;
        // Rakip görünümü (UzakTick): öngörü en çok 0,12 sn (bir paket + titreşim); 1,5 m'den büyük paket sıçraması ve 8 m/s
        // üstü hız öngörülmez (diziliş ışınlaması, kopuk paket). Vuruşta temas noktasına kayış ~0,1 sn (salınımın ilk yarısı).
        // Figür en çok 10 m/s kovalar (oyuncunun en yüksek koşusu ~6,8 m/s; daha büyük fark yalnız gecikmeden gelir).
        public const float UZAK_ONGORU = .12f, UZAK_SICRAMA = 1.5f, UZAK_HIZ_TAVAN = 8f, UZAK_VURUS_SURE = .1f, UZAK_KOVALA = 10f;   // + gecikme × 1,5 (titreşim payı)
        public const float UZAK_YAY = .09f;   // yayın oturma süresi (sn): 0,06'da ivme p99 228, 0,12'de 184 ama hazırlık oranı düşüyor
        float uzakGx, uzakGy, uzakLx = float.NaN, uzakLy;   // figürün yaydaki hızı (m/s) ve yayın son yazdığı konum
        // Kritik sönümlü yay, bir eksen (Unity Mathf.SmoothDamp ile aynı formül; Core UnityEngine kullanmaz). v hız durumudur.
        static void YayIzle(ref float x, ref float v, float hedef, float sure, float dt)
        {
            float w = 2 / Math.Max(1e-4f, sure), a = w * dt, e = 1 / (1 + a + .48f * a * a + .235f * a * a * a);
            float fark = x - hedef, t = (v + w * fark) * dt; v = (v - w * t) * e; x = hedef + (fark + t) * e;
        }
        bool UzakDusus()
        {
            if (s.from != "me") return false;
            uzakBekle = true;
            if (float.IsNaN(uzakYerAt) || uzakYerTop != s) { uzakYerAt = clock; uzakYerTop = s; uzakInV[0] = s.inVx; uzakInV[1] = s.inVy; uzakInV[2] = s.inVz; }
            else { s.inVx = uzakInV[0]; s.inVy = uzakInV[1]; s.inVz = uzakInV[2]; }   // sonraki adımlar sıfır hızla gelir: iniş hızı ilk temasınki (yer sekmesi görünümü)
            s.z = 0; s.vx = s.vy = s.vz = 0;
            if (clock - uzakYerAt < UZAK_YER_PAY + uzak.gecikme * 1.5f) return true;
            s.dead = true; DrilDusus();
            if (!s.netHit) Emit(Ev.Floor, "me", s.type, s.x, s.y, 0, 0, null, null, s.type == "smash");
            return true;
        }
        Shuttle uzakYerTop; readonly float[] uzakInV = new float[3];

        // Her adımda (Adim, RunMe'den önce): gelen paketleri sırasıyla uygula, giden konumu yaz, rakibin konumunu yumuşat.
        void UzakTick(float dt)
        {
            for (int i = 0; i < uzak.gelen.Count; )
            {
                var p = uzak.gelen[i]; int r = UzakUygula(p);
                if (r == 0) break;                       // sırası gelmedi: sonrakiler de bekler (sıra korunur)
                uzak.gelen.RemoveAt(i);                  // uygulandı ya da bayat: düşer
            }
            uzakKonumT -= dt;
            if (uzakKonumT <= 0) { uzakKonumT = UzakBag.KONUM_ARALIK; uzak.Gonder(new UzakPaket { tur = PaketTur.Konum, sira = rally, x = me.x, y = me.y }); }
            // Rakibin akışı (2026-12-10, yasin: "online oynarken animasyonlar offline oynandığından farklı akışkanlıkta"). Eskiden
            // hedef her paketle (10 Hz) basamak atlıyor, figür ona üstel yaklaşıyordu: hız her 0,1 sn'de sıçrayıp sönüyordu, ayak
            // işi klibi ve adım fazı (hızdan) testere dişi gibi atıyordu; vuruş anında ise figür paketteki temas noktasına
            // ışınlanıyordu. Şimdi hedef son iki paketin hızıyla en çok UZAK_ONGORU kadar ileri kayar (dead reckoning), figür ona
            // aynı yumuşatmayla yaklaşır: hız sürekli. Vuruş paketi gelince hedef temas noktası olur, figür salınım sırasında
            // UZAK_VURUS_SURE içinde oraya kayar (ışınlanma yok). Yalnız görünüm: temas noktası, uçuş ve hakemlik paketten gelir.
            uzakYas += dt;
            if (!float.IsNaN(uzakHx))
            {
                if (uzakVurusT > 0) uzakVurusT -= dt;
                float on = uzakVurusT > 0 ? 0 : Math.Min(uzakYas, UZAK_ONGORU);
                float tx = uzakHx + uzakVx * on, ty = uzakHy + uzakVy * on;
                // Salınım sırasında da izler (eskiden op.sw > 0 iken donuyordu, salınım bitince birikmiş fark tek seferde
                // kapanıyordu). Hız UZAK_KOVALA m/s ile sınırlı: gecikmeli temas noktası uzaksa figür koşarak yetişir, ışınlanmaz.
                // 2026-12-14 (yasin: "vuruşlarda akıcılık ... online da da sağlamamız lazım"): birinci derece kovalama (k = 1 − e^(−20dt))
                // her paketle (10 Hz) basamak atan hedefte hızı da basamaklı yapıyordu; ayak işi klibi ve adım fazı hızdan seçildiği için
                // figür sarsılıyordu. Ölçüm (BotMac IkizMaclar, 24 maç): ivme p90/p99 73/365 m/s², çevrimdışı rakipte 18/49. Şimdi kritik
                // sönümlü yay (SmoothDamp, Game Programming Gems 4): konum ve hız sürekli, hedefin basamağı ivmeye yayılır: 45/159 m/s².
                // Süre normalde UZAK_YAY, vuruş paketinden sonra salınım içinde temas noktasına varacak kadar kısa (UZAK_VURUS_SURE × 0,67;
                // temastan 0,1 sn sonra gövde temas noktasına p90 1,19 → 1,07 m). Taranan: vuruşta ×0,33/0,5/0,67, yay 0,06/0,09/0,12 sn.
                if (Hyp(op.x - uzakLx, op.y - uzakLy) > UZAK_SICRAMA) uzakGx = uzakGy = 0;   // sayı dizilişi figürü yerleştirdi: eski hız taşınmaz
                float sure = uzakVurusT > 0 ? UZAK_VURUS_SURE * .67f : UZAK_YAY;
                float ox = op.x, oy = op.y; YayIzle(ref op.x, ref uzakGx, tx, sure, dt); YayIzle(ref op.y, ref uzakGy, ty, sure, dt);
                float mx = op.x - ox, my = op.y - oy, m = Hyp(mx, my), tavan = UZAK_KOVALA * dt;
                if (m > tavan) { op.x = ox + mx * tavan / m; op.y = oy + my * tavan / m; }
                float gh = Hyp(uzakGx, uzakGy); if (gh > UZAK_KOVALA) { uzakGx *= UZAK_KOVALA / gh; uzakGy *= UZAK_KOVALA / gh; }
                uzakLx = op.x; uzakLy = op.y;
            }
        }

        // 1 = uygulandı, -1 = bayat (atılır), 0 = henüz değil (bekler).
        int UzakUygula(UzakPaket p)
        {
            if (p.tur == PaketTur.Konum)
            {
                float nx = AynaX(p.x), ny = AynaY(p.y);
                if (float.IsNaN(uzakHx) || uzakVurusT > 0) { uzakVx = uzakVy = 0; }
                else
                {   // iki paket arası hız; servis dizilişi gibi sıçramada (> UZAK_SICRAMA) ya da hız tavanı üstünde öngörü yok
                    float a = Math.Max(UzakBag.KONUM_ARALIK * .5f, uzakYas), vx = (nx - uzakHx) / a, vy = (ny - uzakHy) / a;
                    bool sicra = Hyp(nx - uzakHx, ny - uzakHy) > UZAK_SICRAMA || Hyp(vx, vy) > UZAK_HIZ_TAVAN;
                    uzakVx = sicra ? 0 : vx; uzakVy = sicra ? 0 : vy;
                }
                uzakHx = nx; uzakHy = ny; uzakYas = 0; return 1;
            }
            if (p.tur == PaketTur.Ayrildi) { if (!over) HukmenBitir(uzak.kopusBende ? "op" : "me"); return 1; }   // rakip çekildi: sırayı beklemez, her an geçerli
            if (p.tur == PaketTur.Sayi)
            {
                if (over) return -1;
                if (between) return p.sira >= rally ? 0 : -1;   // önceki sayının arası sürüyor: yeni ralliye ait olabilir
                if (p.sira < rally) return -1;
                if (p.sira > rally) return 0;
                uzakBekle = false; uzakSayiUyguluyor = true;
                float x = s != null ? s.x : Court.MID, y = s != null ? s.y : Court.NET;
                // 2026-12-28 kendi topumun kararı rakipten gelir: kaybın nedeni (Ozet.Neden) online'da da benim sayaçlarımdan okunsun.
                if (p.benKazandim && s != null && s.from == "me" && !s.serve && p.neden != null)
                { bool dis = p.neden.StartsWith("Dışarı", StringComparison.Ordinal); if (dis) outsBen++; if (dis || p.neden == "Rakip fileye taktı") KacanSay(s); }
                Point(p.benKazandim ? "op" : "me", p.neden ?? "", x, y);
                uzakSayiUyguluyor = false;
                return 1;
            }
            // Vurus
            if (over) return -1;
            if (p.servis)
            {
                if (between || s != null || server != "op" || svPending != null) return p.sira > rally ? 0 : -1;
                if (p.sira != 1) return -1;
            }
            else
            {
                if (p.sira <= rally) return -1;
                if (p.sira > rally + 1 || s == null || between) return 0;
            }
            if (!p.servis && s != null && s.landPred != null) UzakSapmaOlc(AynaX(p.hx), AynaY(p.hy), p.hz);
            if (p.servis && p.servisTur != null && SERVIS.ContainsKey(p.servisTur)) { op.svClip = SERVIS[p.servisTur].klip; servisTurSon = p.servisTur; }
            vurusAdi = p.vurus;
            float hx = AynaX(p.hx), hy = AynaY(p.hy);
            // Vuran yerinde görünür (servis temas noktası gövdenin .45 önü). Serviste figür zaten servis yerinde durur: anında.
            // Rallide hedef temas noktası olur, figür salınım içinde oraya kayar (UzakTick; eskiden ışınlanıyordu).
            float gy = hy + (p.servis ? -.45f : 0);
            if (p.servis || float.IsNaN(uzakHx)) { op.x = hx; op.y = gy; uzakGx = uzakGy = 0; }
            uzakHx = hx; uzakHy = gy; uzakVx = uzakVy = 0; uzakYas = 0; uzakVurusT = p.servis ? 0 : UZAK_VURUS_SURE;
            uzakBekle = false;
            if (p.fileTur != null) { FileHazirla(p.fileTur, p.spin, -p.spinYon); sonrakiTitre = p.titre; }   // ayna: karşının sağdan sola fırçası bende soldan sağa
            StartFlight("op", -p.vx, -p.vy, p.vz, hx, hy, p.hz, p.servis, p.tip ?? "clear", p.super, p.q, p.slice);
            uzakIleri += Math.Max(0, uzak.gecikme);   // karşıda geçen yolu yakala (Adim'in uçuş döngüsü tüketir)
            return 1;
        }

        // Temas sapması: rakibin bildirdiği temas noktası benim çekirdeğimdeki topun yoluna ne kadar uzak (m). Hile denetiminin
        // (3. aşama, Bulut Kod) eşiği bu ölçümden çıkar; bugün yalnız sayılır, hiçbir vuruş reddedilmez. Diriliş: top bende
        // yere düşmüşken gelen vuruş (rakip kendi çekirdeğinde yere değmeden yetişti, gecikme kadar geç).
        public float uzakSapmaMax, uzakSapmaToplam; public int uzakSapmaN, uzakDirilis, uzakYerdenAlinan;   // yerdenAlinan: payda dirilen (düşüş görünmedi)
        void UzakSapmaOlc(float x, float y, float z)
        {
            // Yol 1/60 sn'de bir nokta (Shuttle.Simulate): smaçta noktalar ~0,5 m aralıklı, bu yüzden parçaya uzaklık ölçülür.
            // 2026-11-07 inceleme: topun gerçek son yolu da aday (şu anki yer + hızla geriye gecikme×1,5 + 0,1 sn). Fileye yakın drive'da
            // tahmin yolu fileyi sıyırmayı öngörüp 2 noktada bitiyor, top ise geçiyor; payda yerde bekleyen topta da yol eski kalıyor.
            // Rakip topu doğru yerde almışken ölçüm 0,3–1,4 m "sapma" yazıyordu: ölçüm hatası, çekirdekler ayrışmıyordu (BotMac
            // IkizMaclar titreşim tohumu 41 dışındaki 43/44/45 yakaladı; maç sonu ağır çekimi rastgele sırayı kaydırınca görüldü).
            // Payda yerde duran topun hızı sıfırlanmıştır: geriye iniş hızıyla (uzakInV), yerde geçen süre kadar fazla gidilir.
            bool yerde = s == uzakYerTop && !float.IsNaN(uzakYerAt);
            float gvx = yerde ? uzakInV[0] : s.vx, gvy = yerde ? uzakInV[1] : s.vy, gvz = yerde ? uzakInV[2] : s.vz;
            float en = float.MaxValue, geri = uzak.gecikme * 1.5f + .1f + (yerde ? Math.Max(0, clock - uzakYerAt) : 0); var P = s.landPred.path;
            for (int k = 0; k <= 12; k++)
            {
                float t = geri * k / 12f, ex = s.x - gvx * t - x, ey = s.y - gvy * t - y, ez = Math.Max(0, s.z - gvz * t) - z, e2 = ex * ex + ey * ey + ez * ez;
                if (e2 < en) en = e2;
            }
            for (int i = 0; i + 1 < P.Count; i++)
            {
                float ax = P[i].x, ay = P[i].y, az = P[i].z, bx = P[i + 1].x - ax, by = P[i + 1].y - ay, bz = P[i + 1].z - az;
                float bb = bx * bx + by * by + bz * bz, u = bb > 1e-9f ? Math.Max(0, Math.Min(1, ((x - ax) * bx + (y - ay) * by + (z - az) * bz) / bb)) : 0;
                float dx = ax + bx * u - x, dy = ay + by * u - y, dz = az + bz * u - z, d2 = dx * dx + dy * dy + dz * dz; if (d2 < en) en = d2;
            }
            // 2026-11-11: dirilişte (top bu tarafta görünür biçimde düşmüş, s.dead) top servis yerine alınmış olabilir; yola uzaklık
            // 6–7 m çıkar ve çekirdeklerin ayrıştığını değil ölçümün anlamsızlaştığını gösterir (BotMac sırası değişince tohum 41'de
            // de yakalandı; main'de IkizMaclar tek başına koşunca da çıkıyordu). Diriliş kendi sayacı ve %2 sınırıyla denetlenir;
            // sapma ölçüsüne yalnız canlı top girer. Sayı (uzakSapmaN) vuruş sayısı olarak aynı kalır.
            float d = (float)Math.Sqrt(en); uzakSapmaN++; if (!s.dead) { uzakSapmaMax = Math.Max(uzakSapmaMax, d); uzakSapmaToplam += d; }
            if (s.dead) uzakDirilis++; if (s == uzakYerTop) uzakYerdenAlinan++;
        }

        float UzakIleriAl() { float v = uzakIleri; uzakIleri = 0; return v; }

        // Servis saati ve çekilme (2026-11-07 inceleme, fikir 06:03 #1). Tek oyunculuda oyuncunun servisi süresiz bekler (acele yok);
        // online'da servisi atmayan oyuncu karşı telefonu sonsuza dek bekletirdi (rakip servisi yalnız paketle gelir). Bu yüzden yalnız
        // uzak kipte: servis sırası bende ve hazırsam SERVIS_SAATI sn sonra kısa servis kendiliğinden atılır (en güvenli servis, sayı
        // vermez). Üst üste OTO_SERVIS_HUKMEN. kez süre dolarsa servis atılmaz, maç hükmen biter: oyuncu ortada yok demektir.
        // Elle atılan her servis sayacı sıfırlar (SwipeServe). Kadran (halka + son saniye tık + titreşim) görünümün işi, ServisKalan'ı
        // okur; online ekranı faz 2/3 ile gelir. Uzun arka plan (Oturum.SESSIZ_KOPMA - 1 sn ve üstü) GameRoot.OnApplicationPause'ta Ayril()'ı
        // çağırır (2026-12-14: önceden yalnız yorumda vardı, arka plana alıp dönen oyuncu da rakibin sessizliğinden galibiyet alıyordu).
        public const float SERVIS_SAATI = 6f; public const int OTO_SERVIS_HUKMEN = 3;
        float servisSaati; public int otoServis;
        public bool hukmen; public string hukmenKazanan;   // maç çekilmeyle bitti (maç sonu ekranı "Rakip ayrıldı" der; lig kupası tam)
        public float ServisKalan { get { return ServisBekliyor() ? Math.Max(0, SERVIS_SAATI - servisSaati) : -1; } }   // -1 = saat işlemiyor
        bool ServisBekliyor() { return uzak != null && !over && !matchDone && server == "me" && s == null && !between && wait <= 0 && svPending == null; }

        // Adim'den (UzakTick'ten sonra), gerçek dt ile. true = maç bu adımda bitti.
        bool UzakServisSaati(float dt)
        {
            if (!ServisBekliyor()) { servisSaati = 0; return false; }
            servisSaati += dt;
            if (servisSaati < SERVIS_SAATI) return false;
            servisSaati = 0;
            if (++otoServis >= OTO_SERVIS_HUKMEN) { Ayril(); return true; }
            ServisAt("me", "kisa", (serveBox.x0 + serveBox.x1) / 2, Court.NET - (Court.SSL + .45f));   // SwipeServe'ün kısa servisiyle aynı hedef
            return false;
        }

        // Oyuncu maçtan çekilir (3 otomatik servis, "Maçtan çık", uzun arka plan): karşıya bildir, ben hükmen kaybederim.
        public void Ayril()
        {
            if (uzak == null || over) return;
            uzak.Gonder(new UzakPaket { tur = PaketTur.Ayrildi, sira = rally });
            HukmenBitir("op");
        }

        void HukmenBitir(string kazanan)
        {
            hukmen = true; hukmenKazanan = kazanan; uzakBekle = false; s = null; between = false; matchDone = true; over = true;
            Emit(Ev.MatchEnd, kazanan);
        }
    }
}
