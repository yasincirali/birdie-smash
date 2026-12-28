using UnityEngine; using BirdieSmash.Core;
namespace BirdieSmash.Game
{
    // Servis duruşu (2026-12-28, yasin: "Uzun serviste karakter yanına adım alıyor gibi aslına uygun nizami servis atılmalı").
    // Kural (BWF 9.1.4): vuruşa kadar iki ayağın da bir kısmı yerde ve sabit. Uzun ve kısa servis topu gövdenin ayrı yanlarında istiyordu, ben kısa
    // servis duruşunda beklediğimden uzun serviste figür 1,2 m yana kayıyordu. Şimdi bütün servisler tek ayak yerinden: boştaki yan önde, raket
    // ayağı arkada, omuz genişliğinde. Uzun serviste gövde yan duruştan hedefe döner, ağırlık arka ayaktan öne geçer, arka topuk kalkar.
    // Ayaklar takip bitince sırayla adım alır. Yalnız görünüm: Core'daki konum, topun çıkışı ve zamanlama aynı.
    public partial class PlayerView
    {
        // SD_ON, SD_YAN: topun köke göre yeri (m, öne ve boştaki yana, bekleyiş dönüklüğünde); SD_DON: bekleyişte hedefin raket yanına dönüklük (°),
        // SD_VUR: uzun serviste temasta, SD_TAKIP: takip sonunda; SD_ACI: ayak çizgisinin hedeften açısı; SD_ADIM: ayak arasının yarısı (m).
        const float SD_ON = .46f, SD_YAN = .83f, SD_DON = 30f, SD_VUR = -34f, SD_TAKIP = -50f, SD_GERI = 6f, SD_SURE = .3f, SD_ACI = 43f, SD_ADIM = .2f;
        const float SD_AGIR0 = -.06f, SD_AGIR1 = .04f, SD_KISA = 9f, SD_AGIRK = 0f, SD_KISA_SN = .2f, SD_KALCA = 19f, SD_YANU = .026f, SD_YANK = .11f, SD_ILERK = .12f, SD_YUZK = .034f, SD_YUZU = .021f, SD_TOPUK = 28f, SD_BURUN = .13f, SD_KALK = .07f, SD_BIRAK = .55f, SD_ADIM_SN = .16f, SD_CUK = .12f;
        const float SD_BURUN_ON = 8f, SD_BURUN_ARKA = 52f;   // ayak uçlarının hedeften raket yanına açısı (°)
        float kavisAn = -1; bool kavisSur; Vector3 kavisEl, kavisF, kavisKut, kavisSap;   // temastan beri geçen süre (sn); temas çözümü (gövdeye göre)
        float sdDt, sdW, sdSimdi, sdYon, sdHedef, sdIlerle, sdKisa;   // sdIlerle, sdKisa: uzun ve kısa serviste savurmanın payı, 0 → temasta 1
        readonly float[] sdAyak = new float[2]; bool sdVar; readonly Vector3[] sdYer = new Vector3[2]; readonly Quaternion[] sdBas = new Quaternion[2]; readonly float[] sdBasYon = { float.NaN, float.NaN };

        // Uzun servisin savurması boyunca çözülen hedefin omza göre yeri (kol+raket boyunun oranı: raket yanına, yukarı, öne); bedene göre. Son .1 sn'de gerçek topa geçer (KavisHedef).
        static readonly Vector3 SD_KAVIS = new Vector3(-.06f, -.09f, .77f), SD_KAVIS_GUCLU = new Vector3(-.13f, -.05f, .76f), SD_KAVIS_UZUN = new Vector3(-.03f, -.21f, .73f);
        Vector3 SdKavis { get { return modelAdi == "oyuncak_guclu" ? SD_KAVIS_GUCLU : modelAdi == "oyuncak_uzun" ? SD_KAVIS_UZUN : SD_KAVIS; } }

        // Forehand tutuş: serviste raket elde kıpırdamaz; klip onu savurma boyunca elin içinde döndürüyor, çözüm kareler arasında sıçrıyordu.
        static readonly Quaternion SD_TUTUS = new Quaternion(-.2f, -.7927f, -.1811f, -.5467f);
        void KavisTutus(Quaternion klip, float w) { Transform p = kafa.parent; if (p.parent == kKol[5]) p.localRotation = Quaternion.Slerp(klip, SD_TUTUS, w); }

        bool ServisSirasi(Athlete o, Match M) { return o.svAnim != null || M.s == null && !M.between && M.server == Kim && o.svClip != null; }

        // Figürün dönüklüğü (°): serviste duruşunki, takip bitince Core'unkine döner.
        float ServisDonus(Athlete o, Match M, float dt)
        {
            sdDt = dt; if (o.svAnim != null) kavisAn = -1;
            bool sira = ServisSirasi(o, M), takip = !sira && sdVar && o.sw > SD_BIRAK && ServisKlibi(cur);
            if (hakem || kafa == null || M.reduce && !sira && !takip) { sdVar = false; sdW = 0; return o.donus; }
            if (sira) sdHedef = o.servisHedef;
            sdVar = sira || takip; sdW = Mathf.MoveTowards(sdW, sdVar ? 1 : 0, dt / (sdVar ? .15f : .3f));
            if (sdVar)
            {
                bool uzun = !ElSirti(o.svClip); float a = SD_DON; sdIlerle = sdKisa = 0;
                if (uzun && o.svAnim != null)
                {
                    float kl = o.svAnim.d - o.svAnim.t, g = Mathf.SmoothStep(0, 1, o.svAnim.t / Mathf.Max(.05f, o.svAnim.d - SD_SURE)); sdIlerle = Mathf.SmoothStep(0, 1, 1 - kl / SD_SURE);
                    a = SD_DON + SD_GERI * g; a += (SD_VUR - a) * sdIlerle;
                }
                else if (!uzun && (takip || o.svAnim != null)) { sdKisa = takip ? 1 : Mathf.SmoothStep(0, 1, 1 - (o.svAnim.d - o.svAnim.t) / SD_KISA_SN); a = Mathf.Lerp(SD_DON, SD_KISA, sdKisa); }
                else if (uzun && takip) { sdIlerle = 1; a = Mathf.Lerp(SD_VUR, SD_TAKIP, Mathf.Sin(Mathf.Clamp01((1 - o.sw) / (1 - SD_BIRAK)) * Mathf.PI / 2)); }
                sdYon = sdHedef + a;
            }
            return sdSimdi = Mathf.Lerp(o.donus, sdYon, Mathf.SmoothStep(0, 1, sdW));
        }
        // Vuruş süresi dolunca takip yarıda kesilmesin: kol kalan SV_CIK boyunca klibin yeni pozuna karışır.
        bool KavisSurer(Athlete o)
        {
            if (kavisAn < 0 || o.sw > 0 || o.prepA > .08f || (kavisAn += sdDt) >= SV_CIK || kKol[3] == null) { kavisAn = -1; return false; }
            kavisSur = true; ServisKavis(kKol[3].position + yaw.rotation * kavisSon, -kavisAn, 1 - Mathf.SmoothStep(0, 1, kavisAn / SV_CIK)); kavisSur = false; return true;
        }
        // Topun yeri (0, .45 m önde) ve duruşun dönüklüğünden kökün Core konumundan kayması (m; geriye, raket yanına).
        void ServisYeri(Athlete o, out float geri, out float yan)
        {
            float a = (o.servisHedef + SD_DON) * Mathf.Deg2Rad; geri = SD_ON * Mathf.Cos(a) + SD_YAN * Mathf.Sin(a) - .45f; yan = -SD_ON * Mathf.Sin(a) + SD_YAN * Mathf.Cos(a);
        }
        Quaternion SdYon(float aci) { return Quaternion.Euler(0, (isMe ? 0 : 180) + sdHedef + aci, 0); }
        // Ağırlık: leğen ayak çizgisi boyunca arkadan öne kayar.
        void ServisAgirlik()
        {
            if (sdW <= 0 || kHip == null) return; Vector3 k = SdYon(-SD_ACI) * Vector3.forward * ((SD_AGIR0 + (SD_AGIR1 - SD_AGIR0) * sdIlerle + (SD_AGIRK - SD_AGIR0) * sdKisa) * Mathf.SmoothStep(0, 1, sdW)) + SdYon(0) * new Vector3((SD_YANU * sdIlerle + SD_YANK * sdKisa) * sdW, 0, SD_ILERK * sdKisa * sdW); kHip.position += k; kalcaKay += k;
            if (sdIlerle > 0 && kOmurga.Count > 1 && kOmurga[0].IsChildOf(kHip))
            {   // klipte leğen göğsün önünde dönüyor (20°): ayaklar yerdeyken leğen göğüsle birlikte hedefe baksın
                float d = SD_KALCA * sdIlerle * sdW; kHip.rotation = Quaternion.AngleAxis(d, Vector3.up) * kHip.rotation; for (int i = 0; i < 2; i++) kOmurga[i].rotation = Quaternion.AngleAxis(-d / 2, Vector3.up) * kOmurga[i].rotation;
            }
        }
        // Yerdeki ayağın bilek yeri; b: burnun yönü, top: arka topuğun kalkışı (°), burun yerinde kalır.
        Vector3 SdBilek(int i, float w, out Vector3 b, out float top)
        {
            top = i == 1 ? SD_TOPUK * sdIlerle * w : 0; b = SdYon(i == 0 ? SD_BURUN_ON : SD_BURUN_ARKA) * Vector3.forward; float y = transform.position.y, r = top * Mathf.Deg2Rad, h = bilek0[i];
            return top <= 0 ? sdYer[i] + Vector3.up * (y + h) : sdYer[i] + b * (SD_BURUN - SD_BURUN * Mathf.Cos(r) + h * Mathf.Sin(r)) + Vector3.up * (y + h * Mathf.Cos(r) + SD_BURUN * Mathf.Sin(r));
        }
        // Ağırlık öne geçerken yerdeki ayağa bacak yetişmezse diz kırılır, leğen iner; ayak yerinden kalkmaz.
        void ServisCok()
        {
            if (kHip == null) return; float cuk = 0;
            for (int i = 0; i < 2; i++)
            {
                if (sdAyak[i] <= 0) continue; Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) continue;
                float L = ((kn.position - th.position).magnitude + (ft.position - kn.position).magnitude) * .985f; Vector3 d = th.position - SdBilek(i, Mathf.SmoothStep(0, 1, sdAyak[i]), out _, out _); float r2 = d.x * d.x + d.z * d.z; if (r2 >= L * L) continue;
                cuk = Mathf.Max(cuk, (d.y - Mathf.Sqrt(L * L - r2)) * Mathf.SmoothStep(0, 1, sdAyak[i]));
            }
            if (cuk > 0) { Vector3 k = Vector3.down * Mathf.Min(cuk, SD_CUK); kHip.position += k; kalcaKay += k; }
        }
        // Ayaklar: duruş boyunca dünyada sabit; bırakınca önce arka, sonra ön ayak klibin yerine kısa bir adımla geçer.
        void ServisAyak(float dt)
        {
            if (hakem || kThigh.Count == 0 || bilek0 == null) return; if (kBacak == null) ZincirKur();
            bool dur = sdVar && kayT >= KAY_SURE; ServisCok();
            for (int i = 0; i < 2; i++)
            {   // 0 sol (önde), 1 sağ (arkada)
                bool bas = dur || sdVar && sdAyak[i] >= 1 || sdAyak[i] >= 1 && i == 0 && sdAyak[1] > .4f; sdAyak[i] = Mathf.MoveTowards(sdAyak[i], bas ? 1 : 0, dt / SD_ADIM_SN); if (sdAyak[i] <= 0) { sdBasYon[i] = float.NaN; continue; }
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) continue;
                if (dur && sdIlerle <= 0 && sdKisa <= 0) sdYer[i] = new Vector3(transform.position.x, 0, transform.position.z) + SdYon(-SD_ACI) * Vector3.forward * (i == 0 ? SD_ADIM : -SD_ADIM);
                float w = Mathf.SmoothStep(0, 1, sdAyak[i]), top; Vector3 b, A = SdBilek(i, w, out b, out top);
                Vector3 k0 = ft.position - kalcaKay; if (w < 1) A = Vector3.Lerp(k0, A, w) + Vector3.up * (Mathf.Sin(w * Mathf.PI) * SD_KALK);
                Quaternion q = ft.rotation; Vector3 bn = q * ayakBurun[i], dz = Vector3.ProjectOnPlane(bn, Vector3.up); if (dz.sqrMagnitude > 1e-6f) q = Quaternion.AngleAxis(Vector3.SignedAngle(dz, b, Vector3.up) * w, Vector3.up) * Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(bn, dz), w) * q;
                if (sdBasYon[i] == sdHedef) q = Quaternion.Slerp(q, sdBas[i], w); else if (w >= 1 && dur) { sdBas[i] = q; sdBasYon[i] = sdHedef; }   // basan ayak klip değişse de kıpırdamaz
                if (top > 0) q = Quaternion.AngleAxis(top, Vector3.Cross(Vector3.up, b)) * q;
                IK(th, kn, ft, A, b); ft.rotation = q;
                kilitli[i] = false; kilitO[i] = Vector3.zero;
            }
        }
    }
}
