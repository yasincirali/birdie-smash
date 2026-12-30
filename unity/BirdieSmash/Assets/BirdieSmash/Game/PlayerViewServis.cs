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
        const float SD_ON = 1.017f, SD_YAN = .732f, SD_DON = 30f, SD_VUR = -32f, SD_TAKIP = -50f, SD_GERI = 6f, SD_SURE = .3f, SD_ACI = 43f, SD_ADIM = .204f;
        const float SD_AGIR0 = -.06f, SD_AGIR1 = .027f, SD_KISA = -10f, SD_AGIRK = .008f, SD_KISA_SN = .2f, SD_KALCA = 24f, SD_YANU = .035f, SD_YANK = .25f, SD_ILERK = .206f, SD_YUZK = .046f, SD_YUZU = .018f, SD_TOPUK = 28f, SD_BURUN = .13f, SD_KALK = .07f, SD_BIRAK = .55f, SD_ADIM_SN = .16f, SD_CUK = .12f;
        const float SD_EGK = 16f, SD_EYK = 15f, SD_EGU = -10f, SD_EYU = -10f;   // kısa ve uzun serviste gövdenin öne ve raket yanına eğilmesi (°)
        const float SD_BURUN_ON = 8f, SD_BURUN_ARKA = 52f;   // ayak uçlarının hedeften raket yanına açısı (°)
        float kavisAn = -1; bool kavisSur; Vector3 kavisEl, kavisF, kavisKut, kavisSap;   // temastan beri geçen süre (sn); temas çözümü (gövdeye göre)
        float sdDt, sdW, sdSimdi, sdYon, sdHedef, sdIlerle, sdKisa; Vector3 sdKok;   // sdIlerle, sdKisa: uzun ve kısa serviste savurmanın payı, 0 → temasta 1
        readonly float[] sdAyak = new float[2]; bool sdVar; readonly Vector3[] sdYer = new Vector3[2]; readonly Quaternion[] sdBas = new Quaternion[2]; readonly float[] sdBasYon = { float.NaN, float.NaN };

        // Uzun servisin savurması boyunca çözülen hedefin omza göre yeri (kol+raket boyunun oranı: raket yanına, yukarı, öne); bedene göre. Son .1 sn'de gerçek topa geçer (KavisHedef).
        static readonly Vector3 SD_KAVIS = new Vector3(.20f, -.16f, .83f), SD_KAVIS_GUCLU = new Vector3(.14f, -.15f, .84f), SD_KAVIS_UZUN = new Vector3(.23f, -.24f, .81f);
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
            sdKok = KW(o.x + yan * (isMe ? o.el : -o.el), o.y + geri * (isMe ? 1 : -1), 0);   // ayaklar kökün varacağı yere basar: servis erken atılsa da eski yerde kalmaz
        }
        Quaternion SdYon(float aci) { return Quaternion.Euler(0, (isMe ? 0 : 180) + sdHedef + aci, 0); }
        // Ağırlık: leğen ayak çizgisi boyunca arkadan öne kayar.
        void ServisAgirlik()
        {
            if (sdW <= 0 || kHip == null) return; Vector3 k = SdYon(-SD_ACI) * Vector3.forward * ((SD_AGIR0 + (SD_AGIR1 - SD_AGIR0) * sdIlerle + (SD_AGIRK - SD_AGIR0) * sdKisa) * Mathf.SmoothStep(0, 1, sdW)) + SdYon(0) * new Vector3((SD_YANU * sdIlerle + SD_YANK * sdKisa) * sdW, 0, SD_ILERK * sdKisa * sdW); kHip.position += k; kalcaKay += k;
            float eo = (SD_EGK * sdKisa + SD_EGU * sdIlerle) * sdW, ey = (SD_EYK * sdKisa + SD_EYU * sdIlerle) * sdW;
            if ((eo != 0 || ey != 0) && kOmurga.Count > 1) for (int i = 0; i < 2; i++) kOmurga[i].rotation = Quaternion.AngleAxis(eo / 2, SdYon(0) * Vector3.right) * Quaternion.AngleAxis(-ey / 2, SdYon(0) * Vector3.forward) * kOmurga[i].rotation;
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
            for (int n = 0; n < 4; n++)
            {   // kısa bacaklı bedende çömelmek yetmezse leğen ayağa doğru geri gelir
                int i = n & 1; if (sdAyak[i] <= 0) continue; Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) continue;
                float w = Mathf.SmoothStep(0, 1, sdAyak[i]), L = ((kn.position - th.position).magnitude + (ft.position - kn.position).magnitude) * .985f; Vector3 d = SdBilek(i, w, out _, out _) - th.position; float m = d.magnitude; if (m <= L) continue;
                Vector3 k = d * (Mathf.Min(m - L, .1f) / m * w); kHip.position += k; kalcaKay += k;
            }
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
                if (dur && (sdIlerle <= 0 && sdKisa <= 0 || sdAyak[i] * SD_ADIM_SN <= dt * 1.01f)) sdYer[i] = new Vector3(sdKok.x, 0, sdKok.z) + SdYon(-SD_ACI) * Vector3.forward * (i == 0 ? SD_ADIM : -SD_ADIM);
                float w = Mathf.SmoothStep(0, 1, sdAyak[i]), top; Vector3 b, A = SdBilek(i, w, out b, out top);
                Vector3 k0 = ft.position - kalcaKay; if (w < 1) A = Vector3.Lerp(k0, A, w) + Vector3.up * (Mathf.Sin(w * Mathf.PI) * SD_KALK);
                Quaternion q = ft.rotation; Vector3 bn = q * ayakBurun[i], dz = Vector3.ProjectOnPlane(bn, Vector3.up); if (dz.sqrMagnitude > 1e-6f) q = Quaternion.AngleAxis(Vector3.SignedAngle(dz, b, Vector3.up) * w, Vector3.up) * Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(bn, dz), w) * q;
                if (sdBasYon[i] == sdHedef) q = Quaternion.Slerp(q, sdBas[i], w); else if (w >= 1 && dur) { sdBas[i] = q; sdBasYon[i] = sdHedef; }   // basan ayak klip değişse de kıpırdamaz
                if (top > 0) q = Quaternion.AngleAxis(top, Vector3.Cross(Vector3.up, b)) * q;
                IK(th, kn, ft, A, b); ft.rotation = q;
                kilitli[i] = false; kilitO[i] = Vector3.zero;
            }
        }

        // Servis topu bırakılana kadar boştaki elin parmak ucunda (etek ağzından tutulur, mantar aşağıda), sonra yerçekimiyle düşerek tam temas
        // anında temas yerine varır. 2026-12-29 (yasin: "topta bi sıkıntı var gibi"): elde ayrı, küçük ve düz beyaz bir koni duruyordu, vuruşta
        // 2,4 kat büyüyüp başka bir topa dönüyordu; bırakılınca da dönmeden süzülüyordu. Şimdi uçan topun kendisi. Yalnız görünüm: çıkış Core'da.
        const float ST_DUS = .34f, ST_DUSK = .16f, ST_KOL = .16f, ST_ACIK = .94f, ST_BILEK = 40f, ST_G = 4.9f;   // düşme süresi (uzun; kısa ve alçak hızlı), kolun uzanma süresi (sn); boştaki kolun en çok açıklığı, bileğin en çok dönüşü (°); g/2
        Pose stKlip, stTop; bool stVar, stBirak; float stKol; Vector3 stYon;
        void ServisTopAl()
        {
            stVar = !hakem && ServisKlibi(cur) && kHip != null; if (!stVar) return; if (kKol == null) ZincirKur(); if (!parmakKuruldu) ParmakKur();
            var l = ServisTopu(); stVar = kKol[0] != null && kKol[2] != null && kParmak[3] != null && l.Count == 2; if (!stVar) return;
            stKlip = new Pose(kKol[2].position, kKol[2].rotation); stYon = Quaternion.Inverse(stKlip.rotation) * (l[0].position - stKlip.position).normalized;
        }
        // Tüyün elde durduğu yer (parmak ucu; bilekten, dünya yönünde): klipteki yönde, elin boyu kadar uzakta.
        Vector3 TopEli() { Transform h = kKol[2]; return h.rotation * stYon * (kParmak[3].position - h.position).magnitude; }
        // Topun yönü (mantar): elde ve düşerken aşağı; m = yatay pay (+ hedefe doğru, − rakete doğru).
        static Quaternion TopYonu(Vector3 ileri, float m) { return Quaternion.LookRotation(Vector3.down + ileri * m, ileri); }
        // Boştaki kol topu temas yerine (uzun serviste düşeceği yerin üstüne) uzatır.
        void ServisKolu(Athlete o)
        {
            bool uzun = !ElSirti(cur); float kl = o.svAnim != null ? o.svAnim.d - o.svAnim.t : -1; stKol = !stVar ? 0 : Mathf.MoveTowards(stKol, kl > (uzun ? ST_DUS : ST_DUSK) ? 1 : 0, sdDt / ST_KOL); if (stKol <= 0) return;
            Transform S = kKol[0], E = kKol[1], H = kKol[2]; Vector3 hd = ServisTemasi(o) + Vector3.up * (uzun ? ST_G * ST_DUS * ST_DUS : ShuttleView.L), A = hd - TopEli() - S.position; float L = ((E.position - S.position).magnitude + (H.position - E.position).magnitude) * ST_ACIK;
            Vector3 kut = E.position - (S.position + H.position) * .5f; var q = H.rotation; if (A.magnitude > L) A = A.normalized * L;
            IK(S, E, H, Vector3.Lerp(H.position, S.position + A, Mathf.SmoothStep(0, 1, stKol)), kut.sqrMagnitude > 1e-6f ? kut : Vector3.down);
            H.rotation = q; H.rotation = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(TopEli(), hd - H.position), ST_BILEK * Mathf.SmoothStep(0, 1, stKol)) * q;   // parmaklar topun gideceği yeri gösterir
        }
        void ServisTop(Athlete o, Match M)
        {
            if (!stVar) { stBirak = false; return; } var l = ServisTopu(); if (o.svAnim == null && (o.sw > 0 || M.s != null)) { ServisTopuGizle(); stBirak = false; return; }
            float dus = ElSirti(cur) ? ST_DUSK : ST_DUS, x = o.svAnim != null ? Mathf.Clamp01(1 - (o.svAnim.d - o.svAnim.t) / dus) : 0; Vector3 T = ServisTemasi(o), f = Vector3.ProjectOnPlane(ServisYonu(o, M), Vector3.up).normalized;
            if (x <= 0 || !stBirak)
            {
                var q = TopYonu(f, .3f); Vector3 u = TopEli(), c = q * Vector3.forward, r = Vector3.ProjectOnPlane(-u, c).normalized;   // r: eksenden ele doğru
                stTop = new Pose(kKol[2].position + u + c * ShuttleView.L - r * ShuttleView.Rt, q); stBirak = true;
            }
            Vector3 p = Vector3.Lerp(stTop.position, T, x) + Vector3.up * (ST_G * dus * dus * x * (1 - x)); var d = Quaternion.Slerp(stTop.rotation, TopYonu(f, -.45f), Mathf.SmoothStep(0, 1, x));
            for (int i = 0; i < 2; i++) { var t = l[i]; t.localScale = Vector3.one / t.parent.lossyScale.x; t.position = p; t.rotation = d; if (vekilVar) vekilSon[t] = new Pose(t.localPosition, t.localRotation); }
            ServisTopuGoster(true);
        }
    }
}
