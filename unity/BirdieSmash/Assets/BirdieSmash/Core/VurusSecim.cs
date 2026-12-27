// Vuruş seçimi (2026-12-26, yasin: "vuruş yapılan anlarda backhand, overhead ve forehand vuruşlarından hangisi anatomik uygunsa o
// şekilde vurmalı"). Gösterilen vuruş ailesi topun gövdeye göre yerinden seçilir. Yalnız GÖRÜNÜŞ: topun hızı, derinliği ve
// etiketi (Match.TemasEl, ShotPlan) aynı kalır; kaydırma eşlemesi, denge ve online sonuç değişmez.
// Kaynak: sol omuz üstündeki yüksek top, vakit varsa baş arkasından dolanarak vurulur, backhand topun arkasına geçilemediğinde
// (badminton-insight; UGA "forehand / backhand clear"); gövdeye gelen sert top raket omzuna kadar backhand yüzüyle göğüs önünde
// kısa karşılanır, forehand ancak top açıktaysa (badminton-coach.co.uk savunma başlığı). Metre eşikleri tahmin: kliplerin kendi
// temas yerlerinin arası (raket kafası yanda: drive +.66, block −.19, bh_drive −1.24; clear −.02, rth −.84).
using System;

namespace BirdieSmash.Core
{
    public static class VurusSecim
    {
        public const float GOVDE = .2f, GOVDE_SERT = .3f, GOVDE_ALT = .45f;   // m: |yan| bunun içindeyse göğüs önünde kısa vuruş (sert gelen topta daha geniş); GOVDE_ALT altında eğilerek
        public const float KILL_YAN = -.1f, ALCAK_YAN = -.2f;                 // file önü yüksek top ve alçak top: bundan solda backhand
        public const float RTH_YAN = -.25f, RTH_YAN_SICRA = -.5f, RTH_GERIDE = .25f, RTH_ALT = 2.1f;   // baş üstü: bundan solda baş arkasından; sıçrayan smaç başın üstünden de vurur
        public const float HIS = .07f;                                        // gösterilen aile sınırda kalıcı (hazırlık titremesin, temasta sıçramasın)

        // yan: gövde ekseninden raket tarafına (m; solakta da + = raket eli). geride: top gövdenin ne kadar gerisinde (+).
        // sinif: Match.ShotClass. kural: bugünkü kuralın baş üstü kararı ("fore" / "back" / "rth"); baş üstünde backhand oradan gelir ki
        // "BACKHAND SMAÇ" yazısı ile resim aynı şeyi söylesin. once: şu an gösterilen aile (yoksa null). Dönen: "fore" / "back" / "rth" / "govde".
        public static string Sec(string sinif, float yan, float geride, float z, bool sert, bool sicra, string kural, string once)
        {
            if (sinif == "over")
            {
                if (kural != "fore") return kural;
                float e = (sicra ? RTH_YAN_SICRA : RTH_YAN) + (once == "rth" ? HIS : 0);
                return yan < e && geride <= RTH_GERIDE && z > RTH_ALT ? "rth" : "fore";
            }
            float h = once == "back" ? HIS : once == "fore" ? -HIS : 0;
            if (sinif == "kill") return yan < KILL_YAN + h ? "back" : "fore";
            if (sinif == "drive" || sert && z > GOVDE_ALT)
            {
                float g = sert ? GOVDE_SERT : GOVDE;   // öbür aileye geçiş gövde vuruşundan: forehand hazırlığından tam backhand'e tek karede atlanmaz
                return yan < -g + (once == "back" ? HIS : once != null ? -HIS : 0) ? "back" : yan > g + (once == "fore" ? -HIS : once != null ? HIS : 0) ? "fore" : "govde";
            }
            return yan < ALCAK_YAN + h ? "back" : "fore";
        }

        // Servis klipleri gövdeyi zaten bir yana çevirir (temasta göğüs ile kalçanın ortası, °, + = raket tarafı; ölçü): backhand servis
        // boştaki omuza 14,5°, forehand servis dik. Dönüş bunun üstüne binince sağ kutuda göğüs 19° yerine 43° çaprazdaydı (2026-12-27, yasin:
        // "Çift sayılarda sağdan kullanılan serviste çok çapraz duruyor"). Figür, klip dahil toplamı hedefe bakacak kadar döner.
        public const float SERVIS_BH = -14.5f, SERVIS_FH = 2f, SERVIS_DON_MAX = 25f;   // MAX: sonsuz rallide oyuncular yerinde kalır, açı yana kaçabilir
        public static float ServisDon(float hedef, string klip)
        {
            if (hedef == 0) return 0; float d = hedef - (klip == null ? 0 : klip == "serve_bh" || klip == "serve_flick" ? SERVIS_BH : SERVIS_FH);
            return Math.Max(-SERVIS_DON_MAX, Math.Min(SERVIS_DON_MAX, d));
        }

        public static string Aile(string klip)
        {
            if (klip == null || !Match.CLIP_HIT.ContainsKey(klip) || klip.StartsWith("serve")) return null;
            return klip == "rth" ? "rth" : klip == "block" || klip == "block_govde" ? "govde" : klip.StartsWith("bh_") ? "back" : "fore";
        }
    }

    public partial class Match
    {
        // k: vuruşun forehand klibi; kural: eski kuralın seçtiği klip (baş üstü kararı buradan). Dönen: gösterilecek klip.
        static string GosterKlip(string k, string kural, string sinif, Athlete o, float yan, float geride, float z, Shuttle gelen, string once)
        {
            bool sert = SertGelen(gelen); string a = VurusSecim.Sec(sinif, yan, geride, z, sert, k == "jump", BhUst(kural) ? "back" : kural == "rth" ? "rth" : "fore", VurusSecim.Aile(once));
            if (sinif == "over") return a == "fore" ? k : a == "rth" && HasClip("rth") ? "rth" : kural;
            if (a == "govde") return z > GOVDE_BLOK_Z + (once == "block" ? -.25f : once == "block_govde" ? .25f : 0) ? "block" : HasClip("block_govde") ? "block_govde" : "block";
            if (k == "block" && z < ALCAK_BLOK_Z) k = "low";   // ayak bileğine düşen top göğüs hizasındaki blok klibiyle karşılanmaz
            string c = ClipHand(k, a, o, once);
            return c == "bh_arka_drive" && SmacaKarsi(gelen) ? "bh_drive" : c;   // savunmada sırt fileye dönülmez: smaç karşılayan yüzü fileye kalır
        }
        const float HAZIR_ONCE = .1f;   // sn
        const float ALCAK_BLOK_Z = .75f, GOVDE_BLOK_Z = 1.05f;   // m: göğüs (block, temas 1,60) ile karın (block_govde, .80) klibinin arası
        static bool SertGelen(Shuttle g) { return SmacaKarsi(g) || g != null && g.vurus == "drive"; }

        // Temasta oyuncunun nerede olacağı: planlı koşuda hedefe kalan yol kalan sürede ne kadar kapanırsa (hazırlık eli buradan;
        // eskiden plan "forehand" dediğinde yetişemeyen oyuncu temasta backhand'e sıçrıyordu).
        void TemasYeri(Athlete o, string who, Intercept I, out float x, out float y)
        {
            float hx = Clamp(I.x - I.side, -.4f, Court.CW + .4f), hy = HedefY(I, who), dx = hx - o.x, dy = hy - o.y, d = Hyp(dx, dy);
            float yol = (who == "me" ? 5.2f * GS.kosu : OpSpd()) * Math.Max(0, I.t - s.t), k = d <= yol || d < 1e-3f ? 1 : yol / d;
            x = o.x + dx * k; y = o.y + dy * k;
        }

        // Servis duruşu (yasin: "hangi sahaya atması gerekiyorsa ona uygun bir duruşta durmalı"): servis çaprazdaki kutuya atılır; servisçi
        // ayakları, kalçası ve omuzlarıyla o kutunun ortasına, karşılayan da servisçiye döner. Eskiden iki kutuda da dümdüz fileye
        // bakıyorlardı. Açı düz geometriden (~19°); yalnız görünüm, servis yeri ve topun çıkışı aynı.
        void ServisDonusu(string sv, float[] rb, float[] sb)
        {
            var a = sv == "me" ? me : op; var k = sv == "me" ? op : me; float ry = sv == "me" ? Court.NET - 4.3f : Court.NET + 4.3f;   // kutunun ortası (servis çizgisi ile dip arası)
            a.servisHedef = Aci(a, sv, (rb[0] + rb[1]) / 2, ry); k.servisHedef = Aci(k, sv == "me" ? "op" : "me", a.x, a.y); a.servisKarsila = false; k.servisKarsila = true;
        }
        static float Aci(Athlete o, string who, float x, float y) { return (float)(Math.Atan2((x - o.x) * YanK(o, who), Math.Abs(y - o.y)) * 180 / Math.PI); }
    }
}
