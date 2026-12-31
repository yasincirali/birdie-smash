// Servis planı (2026-12-31, yasin'in servis yönergesi §9: "topun fiziksel çıkış hızını tek bir ortak servis planından üret"). Animasyon servis
// kutusunun ortasına ve türün sabit açısına bakıyordu; fizik ise kaydırmanın yönüne (hedef ±2 m) ve fileyi geçecek açıya (Shuttle.Aim) gidiyor:
// tel yüzü gerçek çıkıştan kısa serviste 18–52° sapıyordu. Artık çıkış hızı servis başlarken BİR kez hesaplanır; salınım, raketin yüzü, topun
// bırakılması ve uçuş aynı plandan okur. Hesabın girdileri ve sırası aynı (rastgelelik yok): uçuş eskisiyle bit bit aynı.
//
// Görünen temas yeri: kural bütün servisleri gövdenin .45 m önünden, z .82–1.02'den çıkarır (denge ve online bunu okur, değişmez). Oyuncak
// oranında (kol .5 m, el → raket kafası 1 m) o noktaya hiçbir tutuşla düz yüzle yetişilmiyor; ayaklar da kural gereği (BWF 9.1.4) her
// serviste aynı yerde. Bu yüzden top görüntüde raketin gerçekten yetiştiği yerden çıkar ve kayma SURE_* sn içinde söner (kısa ve flick'te file
// üstüne dek, uzun serviste yükselirken): Shuttle.Gor. Yalnız çizim; fizik, iniş, zamanlama ve paketler aynı.
using System;

namespace BirdieSmash.Core
{
    // Servisçinin kendi ölçüleri (m), figür dururken kemiklerinden ve gövde kesitinden okunur (PlayerView.ServisBedeni): omuzların yarı arası, omuz yüksekliği,
    // kol boyu, göğsün önü. Topun tutulduğu ve karşılandığı yer bunlardan çıkar; yalnız çizim, oyun okumaz.
    public class ServisBeden { public float omuz = .273f, omuzY = .99f, kol = .508f, on = .17f; }
    public class ServisPlan
    {
        public static readonly ServisBeden ORTA = new ServisBeden();
        public string tur; public bool ben; public int el = 1;
        public float hx, hy, hz, tx, ty, vx, vy, vz;   // fizik: çıkış yeri, hedef, çıkış hızı
        public float fark, gx, gy, gz, gT;             // gövdenin dönüklüğü (°); görünen temas yerinin fizikten kayması (m) ve sönme süresi (sn)

        // Ortak ayak yerinin kökü (m) ve temas yerleri: hedefe bakan çerçevede, bedenin ölçüleriyle. BH_YAN: yarı omuz genişliği (+ raket eli), BH_ON: göğsün
        // önünden kol boyu, BH_Z: omuzdan aşağı kol boyu. FH, KF: raket sapın ucundan tutulur, uzaklığın çoğu her bedende aynı boydaki raketin payı: omzun
        // dışından, göğsün önünden ve omuzdan aşağı yarım kol boyu (KOLP) + sabit (m). Kaynakta yer tarifi var, sayı yok (docs/servis.md): ayar değeri.
        public const float KOK_YAN = .2f, KOK_ON = 0, KOK_GOBEK = .25f;   // GOBEK: göğsün .17 m'den kalın kısmının ne kadarı temas yerini öne iter
        public const float BH_YAN = -.038f, BH_ON = .892f, BH_Z = .882f, FH_YAN = .39f, FH_ON = .34f, FH_Z = .139f, KF_YAN = .442f, KF_ON = .21f, KF_Z = .376f, KOLP = .5f, FH_GENIS = 1, BH_GENIS = .6f;   // GENIS: geniş omuzlu bedende kol göğsün önünden geçsin diye temas yeri öne
        public const float SURE_KISA = .3f, SURE_FLICK = .3f, SURE_YUKSEK = .7f;

        // Forehand kısa servis (yönerge §3 D): oyunda KAPALI. Açıkken benim kısa servisim forehand görünümle atılır; kaydırma, hedef, çıkış hızı, paket ve ölçüm
        // adı yine "kısa" (yalnız duruştan forehand'e geçiş için uzun servisteki gibi +0,1 sn). Servis laboratuvarı ve ölçüm testi açar, ayarda yeri yok.
        public static bool KISA_FH = false; public const string FH_KISA = "kisa_fh";
        public static bool Forehand(string tur) { return tur == "yuksek" || tur == FH_KISA; }
        // Servisçinin çerçevesinden korta: aci = Athlete.servisHedef (°, + raket eline).
        public static void Kort(bool ben, int el, float aci, float yan, float on, out float dx, out float dy)
        {
            float a = aci * (float)Math.PI / 180, s = (float)Math.Sin(a), c = (float)Math.Cos(a), yk = (ben ? 1 : -1) * el;
            dx = (yan * c + on * s) * yk; dy = (on * c - yan * s) * (ben ? -1 : 1);
        }
        // Topun görünen çıkış yönünün, servisçinin baktığı yönden (kutunun ortası) farkı (°, + raket eline): gövde ve temas yeri ayaklar yerindeyken bu kadar döner.
        public const float FARK_EN = 45;
        public static float Fark(bool ben, int el, float aci, float vx, float vy)
        {
            float a = (float)(Math.Atan2(vx * (ben ? 1 : -1) * el, vy * (ben ? -1 : 1)) * 180 / Math.PI) - aci; while (a > 180) a -= 360; while (a < -180) a += 360; return Math.Max(-FARK_EN, Math.Min(FARK_EN, a));
        }
        // Görünen temas yeri: kayma çıkış yönünü, yön de dönüklüğü (kaymayı) değiştirir; birkaç turda oturur. Döner: fark.
        public static float Kayma(string tur, bool ben, int el, float aci, float vx, float vy, float hz, ServisBeden b, out float gx, out float gy, out float gz, out float gT)
        {
            float f = Fark(ben, el, aci, vx, vy), dk; for (int i = 0; i < 6; i++) { Yer(tur, ben, el, aci, f, hz, b, out gx, out gy, out gz, out gT); Pay(0, gT, out dk); f = Fark(ben, el, aci, vx + gx * dk, vy + gy * dk); }
            Yer(tur, ben, el, aci, f, hz, b, out gx, out gy, out gz, out gT); return f;
        }
        public static float On(ServisBeden b) { return .17f + (b.on - .17f) * KOK_GOBEK; }
        // Temas yeri bedenin çerçevesinde (m).
        public static void Beden(string tur, ServisBeden b, out float yan, out float on, out float z)
        {
            bool f = Forehand(tur), k = tur == FH_KISA; b = b ?? ORTA; 
            if (f) { yan = b.omuz + (k ? KF_YAN : FH_YAN); on = On(b) + b.kol * KOLP + (k ? KF_ON : FH_ON) + (b.omuz - .273f) * FH_GENIS; z = b.omuzY - b.kol * KOLP - (k ? KF_Z : FH_Z); }
            else { yan = b.omuz * BH_YAN; on = On(b) + b.kol * BH_ON + (b.omuz - .273f) * BH_GENIS; z = b.omuzY - b.kol * BH_Z; }
        }
        // Temas yerinin fizik çıkışından kayması (kort koordinatı).
        public static void Yer(string tur, bool ben, int el, float aci, float fark, float hz, ServisBeden b, out float gx, out float gy, out float gz, out float gT)
        {
            float x, y, z; Beden(tur, b, out x, out y, out z); Kort(ben, el, aci, KOK_YAN, KOK_ON, out gx, out gy); Kort(ben, el, aci + fark, x, y, out x, out y);
            gx += x; gy += y - .45f * (ben ? -1 : 1); gz = z - hz; gT = tur == "yuksek" ? SURE_YUKSEK : tur == "flick" ? SURE_FLICK : SURE_KISA;
        }
        public static ServisPlan Kur(Athlete o, bool ben, string tur, float hz, float aci, float tx, float ty)
        {
            var p = new ServisPlan { tur = tur, ben = ben, el = o.el, hx = o.x, hy = o.y + (ben ? -.45f : .45f), hz = hz, tx = tx, ty = ty };
            Shuttle.Aim(p.hx, p.hy, p.hz, tx, ty, true, aci, out p.vx, out p.vy, out p.vz);
            p.fark = Kayma(tur, ben, o.el, o.servisHedef, p.vx, p.vy, hz, o.svBeden, out p.gx, out p.gy, out p.gz, out p.gT); return p;
        }
        // Kaymanın payı ve değişim hızı (1/sn): düz söner, sonu yumuşak.
        public static float Pay(float t, float T, out float dk) { if (T <= 0 || t >= T) { dk = 0; return 0; } float u = Math.Max(0, t) / T; dk = (-1.5f + 1.5f * u * u) / T; return 1 - 1.5f * u + .5f * u * u * u; }
        // Topun görünen çıkış hızı (kort): raketin yüzü buna bakar.
        public void GorHiz(out float x, out float y, out float z) { float dk; Pay(0, gT, out dk); x = vx + gx * dk; y = vy + gy * dk; z = vz + gz * dk; }
    }
}
