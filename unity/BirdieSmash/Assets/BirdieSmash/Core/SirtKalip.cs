// Sırt ürünlerinin kalıbı ve pelerin kumaşı (2026-12-22, yasin: "pelerin gibi kalitesiz olan itemlerin de kalitelerini artırmalısın").
// Eski pelerinler göğse tahta gibi bağlı 80 üçgenlik levhalardı: omuza oturmuyor, tek eksende menteşe gibi açılıyordu. Yeni ürün Sprint
// gövdesinde bir kez modellenir (tool/karakter/sirt), bu dosya onu takanın bedenine uydurur ve kumaşı hesaplar. Motor bağımsız: aynı
// hesap numpy'de de var (giydir.py, kumas.py), tool/unity_test/KumasOlc.cs ikisini kare kare karşılaştırır.
//   Çerçeve : köken iki üst kol ekleminin ortası, x figürün sağı, y yukarı, z ön, birim omuz genişliği; boşta klibinin ilk karesi.
//   Uydurma : köşe, merkezden baktığı yöndeki gövde yüzeyinin Sprint'ten farkı kadar içeri ya da dışarı alınır; belden aşağısı bacak boyuna oranlanır.
//   Kumaş   : 5 sütun × 4 serbest satır nokta (yumuşak kemik), mesafe kısıtı, gövde yüzeyi ve uzuv kapsülleriyle çarpışma. Karede ~20 nokta.
// BSA4: 'BSA4', tür u8 (1 gövdeye uyan: sırt ve bel, 2 düz ağ: kol eşyası, 3 etek: yumuşak kemik 9 ve 10 sol ve sağ uyluk, 4 ayakkabı, 5 şapka: kemik 0 baş, 1 saç, 2 halka payı, Game/SapkaAg.cs), köşe u16, üçgen u16, çapa u8, serbest satır u8 (0: kumaş yok), kanat u8 (1 kanat, 2 kuyruk, 3 kelebek), kutu 6×f32,
//   konum u16×3, normal i8×3, uv u16×2, çapa no u8 (255: köşe köşe uyar), 4 kemik u8 + 4 pay u8, dizin u16×3, çapalar 3×f32;
//   kumaşta düğümler (satır+1)×5×3 f32, 0. satırın iki kemiği (5×2 u8) ve payı (5×2 f32); kanatta menteşe 3×f32;
//   sonda uzak ağın üçgenleri (u16 sayı, u16×3 dizin; köşeler aynı, tool/karakter/sirt/sade.py).
// BSG1 (sirt_beden): beden u8, PO u8, AZ u8, PM f32, Sprint merkezi 3×f32, Sprint yüzeyi i16/8192; beden başına ad 20, merkez 3×f32, ky f32,
//   yüzey, 9 uzuv yarıçapı f32 (iki uyluk, iki baldır, iki üst kol, iki ön kol, raket).
using System;
using System.Collections.Generic;
using System.IO;

namespace BirdieSmash.Core
{
    public class SirtKalip
    {
        // Gövde kemikleri (palet 0-8); sonrası yumuşak kemik: pelerinde düğüm (satır × 5 + sütun), kanatta 9 sol 10 sağ.
        public static readonly string[] KEMIK = { "spine_03", "clavicle_l", "clavicle_r", "upperarm_l", "upperarm_r", "neck_01", "spine_02", "spine_01", "pelvis" };
        public const int SUTUN = 5;
        public int tur, n, satir, kanat, boyali, uzakBoyali; public float parlak = .22f; public float[] v, nr, uv, dugum, mentese, capa, agirlik, ustPay; public byte[] capaNo, kemik, ustKemik; public int[] ucgen, uzak;

        public static SirtKalip Oku(byte[] b)
        {
            using (var r = new BinaryReader(new MemoryStream(b)))
            {
                var imza = new string(r.ReadChars(4)); bool dar = imza == "BSA5"; if (!dar && imza != "BSA4") throw new Exception("biçim");   // BSA5: aynı ağ, kayıpsız sıkışık (tool/karakter/sirt/paket.py)
                var k = new SirtKalip { tur = r.ReadByte(), n = r.ReadUInt16() }; int tn = r.ReadUInt16(), cn = r.ReadByte(); k.satir = r.ReadByte(); k.kanat = r.ReadByte(); var a = F(r, 6); int n = k.n;
                k.v = new float[n * 3]; for (int i = 0; i < n * 3; i++) { int e = i % 3; k.v[i] = a[e] + (a[e + 3] - a[e]) * r.ReadUInt16() / 65535f; }
                k.nr = new float[n * 3]; for (int i = 0; i < n * 3; i++) k.nr[i] = r.ReadSByte() / 127f;
                k.uv = new float[n * 2]; for (int i = 0; i < n * 2; i++) k.uv[i] = r.ReadUInt16() / 65535f;
                k.capaNo = dar ? new byte[n] : r.ReadBytes(n); k.kemik = new byte[n * 4]; k.agirlik = new float[n * 4];
                if (dar) { bool ard = r.ReadByte() == 1; int m = ard ? r.ReadUInt16() : n; for (int q = 0, i = 0; q < m; q++) { int l = ard ? r.ReadUInt16() : 1; var h = r.ReadBytes(9); for (; l > 0; l--, i++) { k.capaNo[i] = h[0]; for (int j = 0; j < 4; j++) { k.kemik[i * 4 + j] = h[1 + j]; k.agirlik[i * 4 + j] = h[5 + j] / 255f; } } } }
                else for (int i = 0; i < n; i++) { for (int j = 0; j < 4; j++) k.kemik[i * 4 + j] = r.ReadByte(); for (int j = 0; j < 4; j++) k.agirlik[i * 4 + j] = r.ReadByte() / 255f; }
                k.ucgen = Dizin(r, tn * 3, dar);
                k.capa = F(r, cn * 3);
                if (k.satir > 0) { k.dugum = F(r, (k.satir + 1) * SUTUN * 3); k.ustKemik = r.ReadBytes(SUTUN * 2); k.ustPay = F(r, SUTUN * 2); }
                if (k.kanat > 0) k.mentese = F(r, 3);
                if (r.BaseStream.Position < r.BaseStream.Length) { k.uzak = Dizin(r, r.ReadUInt16() * 3, dar); }
                if (k.tur >= 4) { k.boyali = r.ReadUInt16(); k.uzakBoyali = r.ReadUInt16(); k.parlak = r.ReadByte() / 255f; }   // ayakkabı ve şapka: oyuncunun rengiyle boyanan üçgen sayısı (baştan), yüzey parlaklığı
                return k;
            }
        }
        static int[] Dizin(BinaryReader r, int n, bool dar)
        {
            var o = new int[n]; int e = 0; for (int i = 0; i < n; i++) { if (!dar) { o[i] = r.ReadUInt16(); continue; } int z = 0, k = 0, b; do { b = r.ReadByte(); z |= (b & 127) << k; k += 7; } while (b > 127); o[i] = e += (z >> 1) ^ -(z & 1); } return o;
        }
        // Bel eşyası: her köşenin baş kemiği leğen ya da ondan sonraki yumuşak kemik (uyluk, kuyruk).
        public bool Bel { get { bool var_ = false; for (int i = 0; i < n; i++) { int b = kemik[i * 4]; if (b < 8) return false; var_ |= b == 8; } return var_; } }
        // Hamamböceğinin kanat kılıfı omuzdan taşar: katı sırt eşyasının askısı kılıfın ve boynun içinden geçiyor, uçları arkada havada bıçak gibi duruyordu
        // (2026-12-23, r770). O iki bedende askı (çapasız köşeler) çizilmez, eşya kılıfın üstünde durur. Pelerin ve kemer aynen kalır.
        public int[] Ucgen(SirtBeden b)
        {
            if (!b.Kilifli || tur != 1 || satir > 0 || capa.Length == 0 || Bel) return ucgen;
            var o = new List<int>(ucgen.Length); for (int i = 0; i < ucgen.Length; i += 3) if (capaNo[ucgen[i]] != 255) { o.Add(ucgen[i]); o.Add(ucgen[i + 1]); o.Add(ucgen[i + 2]); } return o.ToArray();
        }
        // Tavşan ve pandanın gövde tablosunda kuyruk topu da var; kemer, etek ve simit arkada onun üstünden dolaşıp V gibi sarkıyordu (2026-12-23).
        // Üç maskotun gövdesi aynı ağ, kedinin tablosunda kuyruk yok: bel eşyası onu kullanır, top çeperin arasından çıkar.
        public string Tablo(string beden) { return Bel && (beden == "tavsan" || beden == "panda") ? "kedi" : beden; }
        internal static float[] F(BinaryReader r, int n) { var a = new float[n]; for (int i = 0; i < n; i++) a[i] = r.ReadSingle(); return a; }

        // Bedene uydurulmuş köşeler (3n). dugumler ve mentese de aynı bedene taşınır.
        public float[] Uydur(SirtBeden b, out float[] dugumler, out float[] menteseler)
        {
            var o = new float[n * 3]; float olcek = (float)Math.Sqrt(b.ky); var cp = new float[capa.Length]; for (int i = 0; i < cp.Length; i += 3) b.Tasi(capa, i, cp, i, true);
            if (b.Yumurta && tur == 1 && capa.Length > 0 && !Bel) for (int c = 0; c < capa.Length / 3; c++)
                {   // 2026-12-23: Tüycük'ün sırtı aşağı doğru içe kıvrılır, katı eşya arkada boşlukta duruyordu. Çapa, eşya gövdeye Sprint'teki kadar yakın olana dek yatayda yaklaşır (giydir.py yanas).
                    float h = SirtBeden.Aciklik(null, v, capaNo, c, capa, capa, 1), x = cp[c * 3] - b.cx, z = cp[c * 3 + 2] - b.cz, u = 1 / Math.Max((float)Math.Sqrt(x * x + z * z), 1e-9f); if (h > 1e8f) continue;
                    for (int t = 0; t < 3; t++) { float d = SirtBeden.Aciklik(b, v, capaNo, c, capa, cp, olcek) - h; cp[c * 3] -= x * u * d; cp[c * 3 + 2] -= z * u * d; }
                }
            for (int i = 0; i < n; i++)
            {
                int c = capaNo[i], j = i * 3; if (c == 255) { b.Tasi(v, j, o, j, false); continue; }
                for (int e = 0; e < 3; e++) o[j + e] = cp[c * 3 + e] + (v[j + e] - capa[c * 3 + e]) * olcek;   // katı parça: biçimi bozulmaz
            }
            dugumler = null; menteseler = null;
            if (dugum != null) { dugumler = new float[dugum.Length]; for (int i = 0; i < dugum.Length; i += 3) b.Tasi(dugum, i, dugumler, i, false); }
            if (mentese != null) { menteseler = new float[3]; for (int e = 0; e < 3; e++) menteseler[e] = cp.Length > 0 ? cp[e] + (mentese[e] - capa[e]) * olcek : mentese[e]; }
            return o;
        }
    }

    // Bir bedenin gövde yüzeyi: merkezden her yöndeki uzaklık (kutup × yön tablosu).
    public class SirtBeden
    {
        public string ad; public float cx, cy, cz, ky; public float[] R, yaricap; bool yumurta;
        static int PO, AZ; static float PM; static float[] R0, C0; static Dictionary<string, SirtBeden> hepsi;
        internal bool Yumurta { get { return yumurta; } }
        internal bool Kilifli { get { return ad.StartsWith("hamambocegi", StringComparison.Ordinal); } }
        // c çapasına bağlı katı parçanın gövde yüzeyine en küçük uzaklığı (b null: Sprint kalıbı).
        internal static float Aciklik(SirtBeden b, float[] v, byte[] no, int c, float[] capa, float[] cp, float olcek)
        {
            float en = 1e9f, cx = b == null ? C0[0] : b.cx, cy = b == null ? C0[1] : b.cy, cz = b == null ? C0[2] : b.cz, ky = b == null ? 1 : b.ky; var g = b == null ? R0 : b.R;
            for (int i = 0; i < no.Length; i++)
            {
                if (no[i] != c) continue; int j = i * 3, k = c * 3; float x = cp[k] + (v[j] - capa[k]) * olcek - cx, y = cp[k + 1] + (v[j + 1] - capa[k + 1]) * olcek, z = cp[k + 2] + (v[j + 2] - capa[k + 2]) * olcek - cz; y = (y < 0 ? y / ky : y) - cy;
                float r = (float)Math.Sqrt(x * x + y * y + z * z), q = 1 / Math.Max(r, 1e-9f), d = r - Ornek(g, x * q, y * q, z * q); if (d < en) en = d;
            }
            return en;
        }
        public static bool Yuklu { get { return hepsi != null; } }
        public static void Yukle(byte[] b)
        {
            var h = new Dictionary<string, SirtBeden>();
            using (var r = new BinaryReader(new MemoryStream(b)))
            {
                if (new string(r.ReadChars(4)) != "BSG1") throw new Exception("sirt_beden biçimi");
                int n = r.ReadByte(); PO = r.ReadByte(); AZ = r.ReadByte(); PM = r.ReadSingle(); C0 = SirtKalip.F(r, 3); R0 = Yuzey(r);
                for (int i = 0; i < n; i++)
                {
                    var g = new SirtBeden { ad = System.Text.Encoding.ASCII.GetString(r.ReadBytes(20)).TrimEnd('\0'), cx = r.ReadSingle(), cy = r.ReadSingle(), cz = r.ReadSingle(), ky = r.ReadSingle() };
                    g.R = Yuzey(r); g.yaricap = SirtKalip.F(r, 9); g.yumurta = g.ad == "tuycuk"; h[g.ad] = g;
                }
            }
            hepsi = h;
        }
        public static SirtBeden Bul(string ad) { SirtBeden b; return hepsi != null && ad != null && (hepsi.TryGetValue(ad, out b) || hepsi.TryGetValue("oyuncak", out b)) ? b : null; }
        static float[] Yuzey(BinaryReader r) { var a = new float[PO * AZ]; for (int i = 0; i < a.Length; i++) a[i] = r.ReadInt16() / 8192f; return a; }
        public static float Ornek(float[] g, float x, float y, float z)
        {
            double az = Math.Atan2(x, z) / (2 * Math.PI); if (az < 0) az += 1; float a = (float)az * AZ, p = (float)Math.Acos(y < -1 ? -1 : y > 1 ? 1 : y) / PM * (PO - 1); if (p > PO - 1.001f) p = PO - 1.001f;
            int i = (int)a, j = (int)p; float f = a - i, h = p - j; i %= AZ; int k = i + 1 == AZ ? 0 : i + 1, s = j * AZ, t = s + AZ;
            float u = g[s + i] + (g[s + k] - g[s + i]) * f, w = g[t + i] + (g[t + k] - g[t + i]) * f; return u + (w - u) * h;
        }
        internal void Tasi(float[] a, int i, float[] o, int j, bool kati)
        {
            float x = a[i] - C0[0], y = a[i + 1] - C0[1], z = a[i + 2] - C0[2], r = (float)Math.Sqrt(x * x + y * y + z * z), q = 1 / Math.Max(r, 1e-9f); x *= q; y *= q; z *= q;
            float r0 = Ornek(R0, x, y, z), k = kati ? 1 : 1 - Math.Min(1, Math.Max(0, (r - r0 - .35f) / 1.2f));   // yüzeyden uzak uç (kanat, etek) gövdenin farkını daha az izler
            if (yumurta)
            {   // yumurta gövde (Tüycük): boyun yok, yaka kolların hizasına iner
                double p = Math.Acos(Math.Max(-1, Math.Min(1, y))), az = Math.Atan2(x, z), p0 = (66 - 14 * (.5 - .5 * Math.Cos(az))) * Math.PI / 180, p2 = p0 + p * (PM - p0) / PM;
                x = (float)(Math.Sin(p2) * Math.Sin(az)); y = (float)Math.Cos(p2); z = (float)(Math.Sin(p2) * Math.Cos(az));
            }
            float m = r + (Ornek(R, x, y, z) - r0) * k; o[j] = cx + x * m; float yy = cy + y * m; o[j + 1] = yy < 0 ? yy * ky : yy; o[j + 2] = cz + z * m;
        }
    }

    // 3×4 dönüşüm: sütunlar x, y, z (ölçekli) ve yer.
    public struct SirtM
    {
        public float xx, xy, xz, yx, yy, yz, zx, zy, zz, px, py, pz;
        public void Nokta(float a, float b, float c, out float x, out float y, out float z) { x = xx * a + yx * b + zx * c + px; y = xy * a + yy * b + zy * c + py; z = xz * a + yz * b + zz * c + pz; }
        // tek ölçekli (dönme × s) dönüşümün tersi
        public void Ters(float s2, float a, float b, float c, out float x, out float y, out float z) { a -= px; b -= py; c -= pz; x = (xx * a + xy * b + xz * c) * s2; y = (yx * a + yy * b + yz * c) * s2; z = (zx * a + zy * b + zz * c) * s2; }
        public static SirtM Ara(SirtM a, SirtM b, float t)
        {
            float u = 1 - t; return new SirtM { xx = a.xx * u + b.xx * t, xy = a.xy * u + b.xy * t, xz = a.xz * u + b.xz * t, yx = a.yx * u + b.yx * t, yy = a.yy * u + b.yy * t, yz = a.yz * u + b.yz * t,
                zx = a.zx * u + b.zx * t, zy = a.zy * u + b.zy * t, zz = a.zz * u + b.zz * t, px = a.px * u + b.px * t, py = a.py * u + b.py * t, pz = a.pz * u + b.pz * t };
        }
    }

    // Pelerin kumaşı. Dünya birimi serbest; w omuz genişliğinin dünya karşılığı. Kare başına ayırma yok.
    public class SirtKumas
    {
        // yerçekimi (w/sn²), sönüm (1/sn), gövdeyle taşınma payı, duruşa çekme (1/sn), yüzey payı (w), kısıt turu, dalga: tool/karakter/sirt/kumas.py ile aynı
        const float YER = 9f, SON = 2.6f, ESIN = .55f, CEK = 5f, PAY = .085f, DALGA = .55f; const int TUR = 4, C = SirtKalip.SUTUN; public const int UZUV = 9;
        readonly int R, N; readonly float w; readonly SirtBeden b; readonly float[] D, dik, yat, v, g;
        public readonly float[] p;                                                        // düğümlerin dünya yeri (satır × sütun × 3)
        public readonly float[] capa = new float[C * 3], uzuv = new float[UZUV * 6];       // çağıran her kare doldurur: 0. satır ve uzuv uçları (a, b)
        readonly float[] c0 = new float[C * 3], L0 = new float[UZUV * 6], L = new float[UZUV * 6]; SirtM A0, P0, Ga, Gp; float yonX, yonZ, hiz, zaman, s2;
        public bool Basladi { get; private set; }
        public float Hareket { get; private set; }                                        // en hızlı düğüm (w/sn): vitrin duran figürü yeniden çizmesin diye bakar
        public SirtKumas(float[] dugum, SirtBeden beden, float w)
        {
            D = dugum; b = beden; this.w = w; s2 = 1 / (w * w); N = D.Length / 3; R = N / C - 1; p = new float[N * 3]; v = new float[N * 3]; g = new float[N * 3]; dik = new float[N]; yat = new float[N];
            for (int i = 0; i < N; i++) { if (i >= C) dik[i] = Uz(D, i, i - C) * w; if (i % C < C - 1) yat[i] = Uz(D, i + 1, i) * w; }
        }
        static float Uz(float[] a, int i, int j) { float x = a[i * 3] - a[j * 3], y = a[i * 3 + 1] - a[j * 3 + 1], z = a[i * 3 + 2] - a[j * 3 + 2]; return (float)Math.Sqrt(x * x + y * y + z * z); }
        // Dinlenme duruşu: göğsün çerçevesinde, hızsız.
        public void Basla(SirtM gogus, SirtM legen)
        {
            for (int i = 0; i < N; i++) { int j = i * 3; if (i < C) { p[j] = capa[j]; p[j + 1] = capa[j + 1]; p[j + 2] = capa[j + 2]; } else gogus.Nokta(D[j], D[j + 1], D[j + 2], out p[j], out p[j + 1], out p[j + 2]); }
            Array.Clear(v, 0, v.Length); Sakla(gogus, legen); hiz = 0; Basladi = true; Hareket = 0;
        }
        void Sakla(SirtM a, SirtM q) { Array.Copy(capa, c0, c0.Length); Array.Copy(uzuv, L0, L0.Length); A0 = a; P0 = q; Yon(a, out yonX, out yonZ); }
        static void Yon(SirtM a, out float x, out float z) { x = a.xx; z = a.xz; float u = (float)Math.Sqrt(x * x + z * z); if (u < 1e-9f) u = 1; x /= u; z /= u; }
        // false: ışınlandı (sayı arası, servis dizilişi), çağıran yeni poza oturtmalı
        public bool Adim(SirtM gogus, SirtM legen, float dt, bool azalt)
        {
            float mx = capa[6] - c0[6], my = capa[7] - c0[7], mz = capa[8] - c0[8];
            if (!Basladi || mx * mx + my * my + mz * mz > 6.25f * w * w) { Basla(gogus, legen); return false; }
            if (dt <= 0) return true;
            int n = Math.Max(1, Math.Min(4, (int)Math.Ceiling(dt * 60 - .01f))); float h = dt / n, es = azalt ? 1 : ESIN, x1, z1; Yon(gogus, out x1, out z1);
            float a = (float)Math.Atan2(x1 * yonZ - z1 * yonX, x1 * yonX + z1 * yonZ) * es / n, ca = (float)Math.Cos(a), sa = (float)Math.Sin(a), dx = 0, dy = 0, dz = 0;
            for (int i = 0; i < C * 3; i += 3) { dx += capa[i] - c0[i]; dy += capa[i + 1] - c0[i + 1]; dz += capa[i + 2] - c0[i + 2]; }
            dx /= C; dy /= C; dz /= C; hiz += (Math.Min((float)Math.Sqrt(dx * dx + dy * dy + dz * dz) / Math.Max(dt, 1e-4f) / w, 8) - hiz) * Math.Min(1, dt * 6); zaman += dt; if (zaman > 6283.1853f) zaman -= 6283.1853f;
            dx *= es / n; dy *= es / n; dz *= es / n; float gx = -gogus.zx / w, gy = -gogus.zy / w, gz = -gogus.zz / w, ruz = azalt ? 0 : DALGA * hiz * w * h * 4, so = (float)Math.Exp(-SON * (azalt ? 3 : 1) * h), ck = 1 - (float)Math.Exp(-CEK * h), enH = 0;
            for (int s = 1; s <= n; s++)
            {
                float t = (float)s / n, ox = 0, oy = 0, oz = 0; Ga = SirtM.Ara(A0, gogus, t); Gp = SirtM.Ara(P0, legen, t); for (int i = 0; i < L.Length; i++) L[i] = L0[i] + (uzuv[i] - L0[i]) * t;
                for (int i = 0; i < C * 3; i += 3) for (int e = 0; e < 3; e++) p[i + e] = c0[i + e] + (capa[i + e] - c0[i + e]) * t;
                for (int i = 0; i < C * 3; i += 3) { ox += p[i]; oy += p[i + 1]; oz += p[i + 2]; } ox /= C; oy /= C; oz /= C;
                float ux = Ga.xx, uy = Ga.xy, uz = Ga.xz, ul = 1 / Math.Max((float)Math.Sqrt(ux * ux + uy * uy + uz * uz), 1e-9f); ux *= ul; uy *= ul; uz *= ul;
                for (int i = C; i < N; i++)
                {
                    int j = i * 3, r = i / C; float X = p[j] + dx - ox, Y = p[j + 1] + dy, Z = p[j + 2] + dz - oz, q = ox + X * ca + Z * sa; Z = oz + Z * ca - X * sa; X = q; g[j] = X; g[j + 1] = Y; g[j + 2] = Z;
                    float f = ruz == 0 ? 0 : ruz * (float)Math.Sin(zaman * 11 - r * 1.25f + (i % C) * .75f) * r / R;
                    X += (v[j] * so + gx * f) * h; Y += (v[j + 1] * so - YER * w * h + gy * f) * h; Z += (v[j + 2] * so + gz * f) * h;
                    float hx, hy, hz; Ga.Nokta(D[j], D[j + 1], D[j + 2], out hx, out hy, out hz); float k = ((hx - X) * ux + (hy - Y) * uy + (hz - Z) * uz) * ck, c2 = ck * .25f;
                    X += ux * k; Y += uy * k; Z += uz * k; p[j] = X + (hx - X) * c2; p[j + 1] = Y + (hy - Y) * c2; p[j + 2] = Z + (hz - Z) * c2;
                }
                for (int u = 0; u < TUR; u++) { Kisit(); for (int i = C; i < N; i++) Carp(i * 3); }
                float en = 0, sinir = 9 * w;
                for (int j = C * 3; j < N * 3; j += 3)
                {
                    float X = (p[j] - g[j]) / h, Y = (p[j + 1] - g[j + 1]) / h, Z = (p[j + 2] - g[j + 2]) / h, u = (float)Math.Sqrt(X * X + Y * Y + Z * Z); if (u > en) en = u; u = u > sinir ? sinir / u : 1; v[j] = X * u; v[j + 1] = Y * u; v[j + 2] = Z * u;
                }
                enH = en;
            }
            Hareket = enH / w; Sakla(gogus, legen); return true;
        }
        void Kisit()
        {
            for (int i = C; i < N; i++)
            {   // satırlar yukarıdan aşağı: üstteki nokta sabit
                int j = i * 3, k = j - C * 3; float x = p[j] - p[k], y = p[j + 1] - p[k + 1], z = p[j + 2] - p[k + 2], f = dik[i] / Math.Max((float)Math.Sqrt(x * x + y * y + z * z), 1e-6f); f = f > 1.12f ? f / 1.12f : f < 1 ? f : 1;
                p[j] = p[k] + x * f; p[j + 1] = p[k + 1] + y * f; p[j + 2] = p[k + 2] + z * f;
            }
            for (int c = 0; c < C - 1; c++) for (int r = 1; r <= R; r++)
                {
                    int i = r * C + c, j = i * 3, k = j + 3; float x = p[k] - p[j], y = p[k + 1] - p[j + 1], z = p[k + 2] - p[j + 2], u = Math.Max((float)Math.Sqrt(x * x + y * y + z * z), 1e-6f), f = (u - yat[i]) / u * .5f * (u > yat[i] ? .9f : .35f);
                    x *= f; y *= f; z *= f; p[j] += x; p[j + 1] += y; p[j + 2] += z; p[k] -= x; p[k + 1] -= y; p[k + 2] -= z;
                }
        }
        void Carp(int j)
        {
            float X = p[j], Y = p[j + 1], Z = p[j + 2], x, y, z; Ga.Ters(s2, X, Y, Z, out x, out y, out z); float k = Math.Min(1, Math.Max(0, (-.25f - y / b.ky) / .40f)), m = 1 - k;
            if (k > 0) { float x2, y2, z2; Gp.Ters(s2, X, Y, Z, out x2, out y2, out z2); x = x * m + x2 * k; y = y * m + y2 * k; z = z * m + z2 * k; }   // göğüs ↔ leğen
            float ky = y < 0 ? b.ky : 1; x -= b.cx; y = y / ky - b.cy; z -= b.cz; float r = (float)Math.Sqrt(x * x + y * y + z * z), q = 1 / Math.Max(r, 1e-6f); x *= q; y *= q; z *= q;
            if (y > -.93f)
            {
                float d = SirtBeden.Ornek(b.R, x, y, z) + PAY - r;
                if (d > 0)
                {
                    x *= d; y *= d * ky; z *= d;
                    X += (Ga.xx * x + Ga.yx * y + Ga.zx * z) * m + (Gp.xx * x + Gp.yx * y + Gp.zx * z) * k; Y += (Ga.xy * x + Ga.yy * y + Ga.zy * z) * m + (Gp.xy * x + Gp.yy * y + Gp.zy * z) * k; Z += (Ga.xz * x + Ga.yz * y + Ga.zz * z) * m + (Gp.xz * x + Gp.yz * y + Gp.zz * z) * k;
                }
            }
            float gx = -Ga.zx, gy = -Ga.zy, gz = -Ga.zz, gl = 1 / Math.Max((float)Math.Sqrt(gx * gx + gy * gy + gz * gz), 1e-9f); gx *= gl; gy *= gl; gz *= gl;
            for (int i = 0; i < UZUV; i++)
            {
                int o = i * 6; float ex = L[o + 3] - L[o], ey = L[o + 4] - L[o + 1], ez = L[o + 5] - L[o + 2], ax = X - L[o], ay = Y - L[o + 1], az = Z - L[o + 2], t = (ax * ex + ay * ey + az * ez) / Math.Max(ex * ex + ey * ey + ez * ez, 1e-9f); t = t < 0 ? 0 : t > 1 ? 1 : t;
                ax -= ex * t; ay -= ey * t; az -= ez * t; float u2 = ax * ax + ay * ay + az * az, rr = (b.yaricap[i] + PAY) * w; if (u2 >= rr * rr) continue;
                float u = (float)Math.Sqrt(u2), v1 = 1 / Math.Max(u, 1e-6f); ax *= v1; ay *= v1; az *= v1; float g1 = ax * gx + ay * gy + az * gz;
                if (g1 < .35f) { float e = .35f - g1; ax += gx * e; ay += gy * e; az += gz * e; e = 1 / Math.Max((float)Math.Sqrt(ax * ax + ay * ay + az * az), 1e-9f); ax *= e; ay *= e; az *= e; }   // uzvun önünde kalan nokta arkaya döner
                u = rr - u; X += ax * u; Y += ay * u; Z += az * u;
            }
            p[j] = X; p[j + 1] = Y; p[j + 2] = Z;
        }
    }
}
