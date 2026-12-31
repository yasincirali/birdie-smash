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
        // SD_DON: bekleyişte hedefin raket yanına dönüklük (°),
        // SD_VUR: uzun serviste temasta, SD_TAKIP: takip sonunda; SD_ACI: ayak çizgisinin hedeften açısı; SD_ADIM: ayak arasının yarısı (m).
        const float SD_DON = -2.954f, SD_VUR = -29.684f, SD_KFVUR = -24.034f, SD_TAKIP = -37.643f, SD_GERI = 8.966f, SD_SURE = .3f, SD_ACI = 43f, SD_ADIM = .204f;
        const float SD_AGIR0 = -.06f, SD_AGIR1 = .024f, SD_KISA = 14.888f, SD_AGIRK = .008f, SD_KISA_SN = .2f, SD_KALCA = 29.064f, SD_YANU = -.052f, SD_YANK = .011f, SD_ILERK = .21f, SD_TOPUK = 28f, SD_BURUN = .13f, SD_KALK = .07f, SD_BIRAK = .55f, SD_ADIM_SN = .16f, SD_CUK = .12f;
        const float SD_EGK = -6, SD_EYK = -2.881f, SD_EGU = -4.512f, SD_EYU = -7.175f, SD_KFSURE = .18f, SD_EGKF = -7.852f, SD_EYKF = -10.893f;   // kısa ve uzun serviste gövdenin öne ve raket yanına eğilmesi (°)
        const float SD_BURUN_ON = 8f, SD_BURUN_ARKA = 52f;   // ayak uçlarının hedeften raket yanına açısı (°)
        float sdDt, sdW, sdSimdi, sdYon, sdHedef, sdIlerle, sdKisa, sdX, sdY; Vector3 sdKok;   // sdIlerle, sdKisa: uzun ve kısa serviste savurmanın payı, 0 → temasta 1
        readonly float[] sdAyak = new float[2]; bool sdVar; readonly Vector3[] sdYer = new Vector3[2]; readonly Quaternion[] sdBas = new Quaternion[2]; readonly float[] sdBasYon = { float.NaN, float.NaN };

        bool ServisSirasi(Athlete o, Match M) { return o.svAnim != null || M.s == null && !M.between && M.server == Kim && o.svClip != null; }

        // Figürün dönüklüğü (°): serviste duruşunki, takip bitince Core'unkine döner.
        float kfPay;   // uzun kısa: gövdenin uzun servisten ayrılması, yalnız son hızlanmada
        float sdFark, sdFarkSimdi;   // kaydırılan yönün payı (ServisPlan.fark) ve gövdenin o ana kadar döndüğü kısmı
        float ServisDonus(Athlete o, Match M, float dt)
        {
            sdDt = dt;
            bool sira = ServisSirasi(o, M), takip = !sira && sdVar && o.sw > SD_BIRAK && ServisKlibi(cur);
            if (hakem || kafa == null || M.reduce && !sira && !takip && sdW <= 0) { sdVar = false; sdW = 0; return o.donus; }
            if (sira) sdHedef = o.servisHedef;
            sdVar = sira || takip; sdW = Mathf.MoveTowards(sdW, sdVar ? 1 : 0, dt / (sdVar ? .15f : .3f));
            if (sdVar)
            {
                bool uzun = !ElSirti(o.svClip); float a = SD_DON; sdIlerle = sdKisa = 0;
                if (uzun && o.svAnim != null)
                {
                    float kl = o.svAnim.d - o.svAnim.t, g = Mathf.SmoothStep(0, 1, o.svAnim.t / Mathf.Max(.05f, o.svAnim.d - SD_SURE)); sdIlerle = Mathf.SmoothStep(0, 1, 1 - kl / SD_SURE);
                    a = SD_DON + SD_GERI * g; kfPay = skKisa ? Mathf.SmoothStep(0, 1, 1 - kl / SD_KFSURE) : 0; a += (Mathf.Lerp(SD_VUR, SdVur, kfPay) - a) * sdIlerle;
                }
                else if (!uzun && (takip || o.svAnim != null)) { sdKisa = takip ? 1 : Mathf.SmoothStep(0, 1, 1 - (o.svAnim.d - o.svAnim.t) / SD_KISA_SN); a = Mathf.Lerp(SD_DON, SD_KISA, sdKisa); }
                else if (uzun && takip) { sdIlerle = 1; kfPay = skKisa ? 1 : 0; a = Mathf.Lerp(SdVur, SD_TAKIP, Mathf.Sin(Mathf.Clamp01((1 - o.sw) / (1 - SD_BIRAK)) * Mathf.PI / 2)); }
                // gövde kaydırılan hedefe de döner (ayaklar yerinde): eli dirsek ve bilek değil bütün zincir taşır
                if (o.svAnim != null) { float g = Mathf.SmoothStep(0, 1, o.svAnim.t / Mathf.Min(SK_DON, o.svAnim.d * .5f)); sdFark = o.svAnim.plan != null ? o.svAnim.plan.fark : 0; a += sdFarkSimdi = sdFark * g; } else if (takip) a += sdFarkSimdi = sdFark; else sdFarkSimdi = sdFark = 0;
                sdYon = sdHedef + a;
            }
            return sdSimdi = Mathf.Lerp(o.donus, sdYon, Mathf.SmoothStep(0, 1, sdW));
        }
        // Ortak ayak yerinin kökü (Core/ServisPlan.KOK): Core konumundan kayması (m; geriye, raket yanına).
        void ServisYeri(Athlete o, out float geri, out float yan)
        {
            float dx, dy; ServisPlan.Kort(isMe, o.el, o.servisHedef, ServisPlan.KOK_YAN, ServisPlan.KOK_ON, out dx, out dy); yan = dx * (isMe ? o.el : -o.el); geri = dy * (isMe ? 1 : -1);
            sdX = o.x + dx; sdY = o.y + dy; sdKok = KW(sdX, sdY, 0);   // ayaklar kökün varacağı yere basar: servis erken atılsa da eski yerde kalmaz
        }
        Quaternion SdYon(float aci) { return Quaternion.Euler(0, (isMe ? 0 : 180) + sdHedef + aci, 0); }
        // Ağırlık: leğen ayak çizgisi boyunca arkadan öne kayar.
        // Omuz temasta her bedende duruştaki yerine göre aynı yerde olur (SD_OM*: öne, dışa kayma, m; K kısa, U uzun): leğen yana kayar, uzun bedende dizler
        // biraz daha kırılır. Temas yeri de bedenden ölçüldüğü için (ServisPlan.Beden) on bir beden yakın kol açısıyla vurur.
        const float SD_OMKX = -.064f, SD_OMKZ = -.104f, SD_OMUX = -.12f, SD_OMUZ = -.18f, SD_OMY = -.03f, SD_KAYEN = .26f;
        void ServisOmuz(Athlete o)
        {
            float k = Mathf.Max(sdKisa, sdIlerle) * sdW; if (k <= 0 || kKol == null || kKol[3] == null || svOlcu == null) return; bool uzun = sdIlerle > 0; var y = SdYon(sdFark);
            Vector3 v = Quaternion.Inverse(y) * (sdKok - kKol[3].position) + new Vector3(svOlcu.omuz + (uzun ? SD_OMUX : SD_OMKX), svOlcu.omuzY + SD_OMY, uzun ? SD_OMUZ : SD_OMKZ); v = Vector3.ClampMagnitude(v, SD_KAYEN); v.y = Mathf.Min(v.y, 0);
            v = y * v * k; kHip.position += v; kalcaKay += v;
        }
        // Figürün servis ölçüleri: duruştaki omuz, kol ve göğüs. Bir kez okunur (BasKur boşta duruşunun ilk karesinde çağrılır).
        ServisBeden svOlcu;
        void ServisBedeni()
        {
            if (kKol == null || kKol[0] == null || kKol[3] == null || kKol[4] == null || kKol[5] == null) return; Vector3 a = kKol[0].position, b = kKol[3].position; float yer = transform.position.y;
            svOlcu = new ServisBeden { omuz = (b - a).magnitude * .5f, omuzY = (a.y + b.y) * .5f - yer, kol = (kKol[4].position - b).magnitude + (kKol[5].position - kKol[4].position).magnitude };
            if (govdeN > 0) { GovdeDunya(); float m = 0; for (int i = 1; i < govdeN; i++) m = Mathf.Max(m, gRd[i].y); svOlcu.on = m; }
        }
        void ServisAgirlik(Athlete o)
        {
            if (sdW <= 0 || kHip == null) return; Vector3 k = SdYon(-SD_ACI) * Vector3.forward * ((SD_AGIR0 + (SD_AGIR1 - SD_AGIR0) * sdIlerle + (SD_AGIRK - SD_AGIR0) * sdKisa) * Mathf.SmoothStep(0, 1, sdW)) + SdYon(0) * new Vector3((SD_YANU * sdIlerle + SD_YANK * sdKisa) * sdW, 0, SD_ILERK * sdKisa * sdW); kHip.position += k; kalcaKay += k;
            float eo = (SD_EGK * sdKisa + Mathf.Lerp(SD_EGU, SD_EGKF, kfPay) * sdIlerle) * sdW, ey = (SD_EYK * sdKisa + Mathf.Lerp(SD_EYU, SD_EYKF, kfPay) * sdIlerle) * sdW;
            if ((eo != 0 || ey != 0) && kOmurga.Count > 1) for (int i = 0; i < 2; i++) kOmurga[i].rotation = Quaternion.AngleAxis(eo / 2, SdYon(0) * Vector3.right) * Quaternion.AngleAxis(-ey / 2, SdYon(0) * Vector3.forward) * kOmurga[i].rotation;
            if (sdIlerle > 0 && kOmurga.Count > 1 && kOmurga[0].IsChildOf(kHip))
            {   // klipte leğen göğsün önünde dönüyor (20°): ayaklar yerdeyken leğen göğüsle birlikte hedefe baksın
                float d = SD_KALCA * sdIlerle * sdW; kHip.rotation = Quaternion.AngleAxis(d, Vector3.up) * kHip.rotation; for (int i = 0; i < 2; i++) kOmurga[i].rotation = Quaternion.AngleAxis(-d / 2, Vector3.up) * kOmurga[i].rotation;
            }
            ServisOmuz(o);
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
                bool bas = dur || sdVar && sdAyak[i] >= 1 || sdAyak[i] >= 1 && i == 0 && sdAyak[1] > .4f; bool birak = sdAyak[i] > 0; sdAyak[i] = Mathf.MoveTowards(sdAyak[i], bas ? 1 : 0, dt / SD_ADIM_SN); if (sdAyak[i] <= 0) { sdBasYon[i] = float.NaN; if (birak) SdBirak(i); continue; }
                Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) continue;
                if (dur && (sdIlerle <= 0 && sdKisa <= 0 || sdAyak[i] * SD_ADIM_SN <= dt * 1.01f)) sdYer[i] = new Vector3(sdKok.x, 0, sdKok.z) + SdYon(-SD_ACI) * Vector3.forward * (i == 0 ? SD_ADIM : -SD_ADIM);
                float w = Mathf.SmoothStep(0, 1, sdAyak[i]), top; Vector3 b, A = SdBilek(i, w, out b, out top);
                Vector3 k0 = ft.position - kalcaKay; if (w < 1) A = Vector3.Lerp(k0, A, w) + Vector3.up * (Mathf.Sin(w * Mathf.PI) * SD_KALK);
                Quaternion q = ft.rotation; Vector3 bn = q * ayakBurun[i], dz = Vector3.ProjectOnPlane(bn, Vector3.up); if (dz.sqrMagnitude > 1e-6f) q = Quaternion.AngleAxis(Vector3.SignedAngle(dz, b, Vector3.up) * w, Vector3.up) * Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(bn, dz), w) * q;
                if (sdBasYon[i] == sdHedef) q = Quaternion.Slerp(q, sdBas[i], w); else if (w >= 1 && dur) { sdBas[i] = q; sdBasYon[i] = sdHedef; }   // basan ayak klip değişse de kıpırdamaz
                if (top > 0) q = Quaternion.AngleAxis(top, Vector3.Cross(Vector3.up, b)) * q;
                IK(th, kn, ft, A, b); ft.rotation = q;
                kilitli[i] = false; kilitO[i] = Vector3.zero; sdSonA[i] = A;
            }
        }
        // Adım bitince klip o karede değişmişse ayak zıplamasın: aradaki fark ayak kilidine geçer ve orada söner.
        readonly Vector3[] sdSonA = new Vector3[2];
        void SdBirak(int i)
        {
            Transform th = kBacak[i * 3], kn = kBacak[i * 3 + 1], ft = kBacak[i * 3 + 2]; if (th == null || kn == null || ft == null) return; Vector3 O = sdSonA[i] - ft.position; O.y = 0; if (O.magnitude > .25f) return;
            kilitli[i] = false; kilitO[i] = kilitB[i] = O; kilitU[i] = 0; var q = ft.rotation; Vector3 k = kn.position - (th.position + ft.position) * .5f; IK(th, kn, ft, ft.position + O, k.sqrMagnitude > 1e-6f ? k : yaw.forward); ft.rotation = q;
        }

        // Servis topu bırakılana kadar boştaki elin parmak ucunda (etek ağzından tutulur, mantar aşağıda), sonra yerçekimiyle düşerek tam temas
        // anında temas yerine varır. 2026-12-29 (yasin: "topta bi sıkıntı var gibi"): elde ayrı, küçük ve düz beyaz bir koni duruyordu, vuruşta
        // 2,4 kat büyüyüp başka bir topa dönüyordu; bırakılınca da dönmeden süzülüyordu. Şimdi uçan topun kendisi. Yalnız görünüm: çıkış Core'da.
        const float ST_DUS = .34f, ST_DUSK = .16f, ST_KOL = .16f, ST_ACIK = .843f, ST_BILEK = 40f, ST_G = 4.9f;   // düşme süresi (uzun; kısa ve alçak hızlı), kolun uzanma süresi (sn); boştaki kolun en çok açıklığı, bileğin en çok dönüşü (°); g/2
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
        // Boştaki kol: beklerken ve salınımda topu düşeceği yerin üstünde tutar; bırakınca raketin yolundan yana ve öne çekilir, denge kolu olur.
        const float ST_AYRIL = .13f, ST_AYX = -.35f, ST_AYY = -.6f, ST_AYZ = .55f, ST_AYYF = .22f; float stAyril;
        void ServisKolu(Athlete o, Match M)
        {
            bool uzun = !ElSirti(o.svClip), sira = ServisSirasi(o, M); float kl = o.svAnim != null ? o.svAnim.d - o.svAnim.t : -1, dus = uzun ? ST_DUS : ST_DUSK; bool tutar = sira && stVar && (o.svAnim == null || kl > dus);
            stAyril = tutar ? Mathf.MoveTowards(stAyril, 0, sdDt / ST_KOL) : Mathf.Min(1, stAyril + sdDt / ST_AYRIL); stKol = Mathf.MoveTowards(stKol, sira && stVar || skAn >= 0 && skAn < .12f ? 1 : 0, sdDt / (sira ? ST_KOL : .25f)); if (stKol <= 0 || kKol == null || kKol[2] == null || kParmak == null) return;
            Transform S = kKol[0], E = kKol[1], H = kKol[2]; float w = Mathf.SmoothStep(0, 1, stKol), ay = Mathf.SmoothStep(0, 1, stAyril); var q = H.rotation; float L = ((E.position - S.position).magnitude + (H.position - E.position).magnitude) * ST_ACIK;
            Vector3 hd = TopTutma(o, uzun); if (o.svAnim != null && o.svClip == "serve_gec") { float g = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(ST_GEC0, ST_GEC1, o.svAnim.t / Mathf.Max(.05f, o.svAnim.d - dus))); if (g < 1) hd = Vector3.Lerp(TopTutma(o, false), hd, g); } Vector3 A = hd - TopEli() - S.position; if (A.magnitude > L) A = A.normalized * L; { Vector3 at = Atis(o, M, S.position + A + TopEli(), uzun, kl - dus); A += at; hd += at; } if (o.svAnim == null && !sira) A = Vector3.zero;
            Vector3 b = (yaw.right * ST_AYX + yaw.up * (uzun ? ST_AYYF : ST_AYY) + yaw.forward * ST_AYZ) * L; A = A == Vector3.zero ? b : Vector3.Lerp(A, b, ay);
            Vector3 kut = -yaw.right * .6f - yaw.up * .7f - yaw.forward * .2f, he = Vector3.Lerp(H.position, S.position + A, w); IK(S, E, H, he, kut);
            // göbekli bedende (Tüycük) top önden karşı yana geçerken el gövdenin dışından dolaşır; top elle gelir
            if (o.svAnim != null && govdeN > 0) { GovdeDunya(); float olc = kHead.lossyScale.x, pay = govdeKol * olc; for (int tur = 0; tur < 7; tur++) { Vector3 n, n2, c, m = (E.position + H.position) * .5f; float d = GovdeGir(H.position, pay, out n, out c), d2 = GovdeGir(m, pay, out n2, out c) - gTaban[0] * olc; if (d2 > d) { d = d2; n = n2; } if (d <= .004f) break; he = S.position + Vector3.ClampMagnitude(he + (n + yaw.forward).normalized * (d * 1.4f) - S.position, L * ((uzun ? 1 : .9f) / ST_ACIK)); IK(S, E, H, he, kut); } }
            H.rotation = Quaternion.Slerp(q, H.rotation, ay * w); q = H.rotation; H.rotation = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(TopEli(), hd - H.position), ST_BILEK * w * (1 - ay)) * q;   // parmaklar topun gideceği yeri gösterir
        }
        // Topun tutulduğu yer: gövdenin önünde, bedenin ölçüleriyle (YAN: yarı omuz genişliği, ON: göğsün önünden kol boyu); yüksekliği düşme süresinden, temas
        // yerinin üstünde. Kol gergin değildir (ST_ACIK). Bırakılan top düşerken temas yerine kayar.
        // Temas yeri gövdeyle birlikte döner: kaydırılan yön seçilince el, raket ve top yeni yere tek karede atlamaz.
        Vector3 TemasSimdi(Athlete o) { Vector3 T = ServisTemasi(o), k = new Vector3(sdKok.x, 0, sdKok.z); return sdFarkSimdi == sdFark ? T : k + Quaternion.AngleAxis(sdFarkSimdi - sdFark, Vector3.up) * (T - k); }
        const float ST_BX = -.286f, ST_BO = .83f, ST_FX = 1.592f, ST_FO = .622f;
        const float ST_GEC0 = .134f, ST_GEC1 = .667f;   // kısa duruştan uzun servise: top raket önünden çekildikten sonra raket yanına geçer (bırakmaya kadarki sürenin payı)
        // Bekleyişte iri başlı bedende (panda, robot, kedi, tavşan, hamam böcekleri) top oyun kamerasında başın arkasında kalıyordu: el topu beklerken boştaki yana
        // SB_DIS (m) kadar açık tutar, kaydırınca SB_SN sn'de vuruşun yerine getirir. Top bırakılmadan biter:
        // bırakış ve vuruş aynı. Yalnız çaprazı boştaki yanda olan kutuda (sağlakta sağ); öbür kutuda top başın önünde kalır, yana açmak göstermez.
        const float SB_BAS = .24f, SB_DIS = .12f, SB_SN = .12f;
        Vector3 TopTutma(Athlete o, bool uzun)
        {
            Vector3 T = TemasSimdi(o) + Vector3.up * (uzun ? ST_G * ST_DUS * ST_DUS : ShuttleView.L * 1.05f); if (svOlcu == null) return T; float x, on, z, x2, on2, z2; ServisPlan.Beden(o.svAnim != null && o.svAnim.plan != null ? o.svAnim.plan.tur : uzun ? "yuksek" : "kisa", svOlcu, out x, out on, out z); ServisPlan.Beden(uzun ? "yuksek" : "kisa", svOlcu, out x2, out on2, out z2); T.y += z2 - z;   // uzun kısa: top uzun servisteki yerinde tutulur
            if (!uzun && isMe && sdHedef < 0 && basKuruldu && kHead != null && basR * kHead.lossyScale.x > SB_BAS) T -= SdYon(0) * Vector3.right * (SB_DIS * (o.svAnim != null ? 1 - Mathf.SmoothStep(0, 1, o.svAnim.t / SB_SN) : 1));
            return T + SdYon(sdFarkSimdi) * new Vector3(svOlcu.omuz * (uzun ? ST_FX : ST_BX) - x, 0, ServisPlan.On(svOlcu) + svOlcu.kol * (uzun ? ST_FO : ST_BO) - on);
        }
        // Bırakış: bırakılan topa yalnız yerçekimi etki eder. Raket kola göre uzun olduğundan temas yeri elin yetiştiği yerin ötesinde kalır; aradaki yatay yolu topa
        // el verir: son ST_ATIS sn'de hızlanarak o yöne gider ve topu o hızla bırakır (küçük bir atış), top durduğu yerden kendiliğinden yana kaymaz. Kısa ve flick'te top zaten temas yerinin üstünde tutulur, atış yok. e: elin bırakma
        // anındaki yeri (parmak ucu), kl: bırakmaya kalan süre. Döner: elin o yere göre kayması.
        const float ST_ATIS = .12f;
        Vector3 Atis(Athlete o, Match M, Vector3 e, bool uzun, float kl)
        {
            float T = ST_ATIS, s = o.svAnim == null ? T : Mathf.Clamp(kl, 0, T); if (!uzun || s <= 0) return Vector3.zero;
            Vector3 c = TopYonu(Vector3.ProjectOnPlane(ServisCikis(o, M), Vector3.up).normalized, .3f) * Vector3.forward, r = Vector3.ProjectOnPlane(-TopEli(), c).normalized, v = ServisTemasi(o) - (e + c * ShuttleView.L - r * ShuttleView.Rt); v.y = 0;
            return v * ((s * s / (2 * T) - s) / ST_DUS);
        }
        void ServisTop(Athlete o, Match M)
        {
            if (!stVar) { stBirak = false; return; } var l = ServisTopu(); if (o.svAnim == null && (o.sw > 0 || M.s != null)) { ServisTopuGizle(); stBirak = false; return; }
            float dus = ElSirti(o.svClip) ? ST_DUSK : ST_DUS, x = o.svAnim != null ? Mathf.Clamp01(1 - (o.svAnim.d - o.svAnim.t) / dus) : 0; Vector3 T = ServisTemasi(o), f = Vector3.ProjectOnPlane(ServisCikis(o, M), Vector3.up).normalized;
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
