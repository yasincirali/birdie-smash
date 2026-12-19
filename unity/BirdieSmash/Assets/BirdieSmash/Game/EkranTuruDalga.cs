// Ekran turu: vuruş dalgası gövdeyle örtüşüyor mu (2026-12-19, yasin: "Halkayı da düzelt"; kural: oyuncunun adımlama ve vuruş
// animasyonu her an net görünsün, efekt onu örtmesin). `ekran/kisa-dalga-*` dalı → `-bskip dalga`.
// Üç oyun kamerasında (yayın, alçak, üst) üç durum: rakibin tam smacı (lila dalga, 90), benim tam smacım (limon, 90) ve rakibin
// ayak altındaki sevinç dalgası (altın, 110). Vuruşu yapan oyuncu salınımın ortasındayken oyun duraklatılır, dalga vuruş
// noktasında (top oyuncunun yakınındaysa topun yeri, değilse raket yüksekliği) kurulur ve dört yaşta (.1 .2 .35 .5) ölçülür.
// Ölçüm aynı karede oyun kamerasının dört çizimiyle yapılır (görüntüye göz kararı değil):
//   A dalgalı · B dalgasız → dalga pikselleri |A−B|;  C dalgasız, vurucunun gölgesi kapalı · D vurucu gizli → gövde pikselleri |C−D|.
//   örtüşme = dalga ∩ gövde; oran gövde pikseline bölünür. Gövde: vurucunun mesh'leri (raket dahil), gölge diski ve halkalar hariç.
// Kareler: <ad>.png (A, vurucunun çevresi kırpılmış) ve <ad>_ortusme.png (örtüşen pikseller kırmızı). rapor.txt satır başına sayılar.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        const int DALGA_OLCEK = 3;   // çizim pencerenin 3 katı (390×845 → 1170×2535): kırpılan karede gövde okunur
        static readonly float[] DALGA_YAS = { .1f, .2f, .35f, .5f };

        IEnumerator DalgaTuru()
        {
            string kam0 = Ayar.kamera; Ayar.kariyerModu = false; Ayar.reduce = false; bool geri0 = GameRoot.geriKapali; GameRoot.geriKapali = true;
            int topW = 0, topO = 0; float enOran = 0; string enAd = "-";
            foreach (var km in GameRoot.KAMERA_SIRA)
            {
                foreach (var durum in new[] { "smac_rakip", "smac_ben", "sevinc_rakip" })
                {
                    Ayar.kamera = km; root.KameraDegisti(); root.StartMatch(false, false, false); botAcik = true;
                    yield return Bekle(90);
                    bool ben = durum == "smac_ben", ayak = durum == "sevinc_rakip"; Athlete a = null; bool sert = false;
                    // salınım ortası: önce sert vuruş (smaç/zıplama/kill) 25 sn, yoksa herhangi bir vuruş 15 sn daha
                    float t0 = Time.realtimeSinceStartup;
                    while (Time.realtimeSinceStartup - t0 < 40)
                    {
                        yield return null; var M = root.match; if (M == null || root.ekran != Ekran.Oyun) break;
                        var o = ben ? M.me : M.op; if (o == null || o.sw < .35f || o.sw > .75f) continue;
                        sert = IzSinif(o.clip) == 2; if (ayak || sert || Time.realtimeSinceStartup - t0 > 25) { a = o; break; }
                    }
                    string ad0 = "dalga_" + km + "_" + durum;
                    if (a == null) { rap.AppendLine(ad0 + " · vuruş yakalanamadı"); botAcik = false; root.AnaMenu(); yield return Bekle(10); continue; }
                    root.Duraklat(); botAcik = false; yield return null;
                    var Mm = root.match; Vector3 at;
                    if (ayak) at = Kit.W(a.x, a.y, .02f);
                    else
                    {
                        var s = Mm != null ? Mm.s : null; var top = s != null ? Kit.W(s.x, s.y, s.z) : Vector3.zero; var gov = Kit.W(a.x, a.y, 1.6f);
                        at = s != null && (top - gov).magnitude < 2.2f ? top : Kit.W(a.x, a.y, 2.3f);
                    }
                    var renk = ayak ? Kit.Hex("#F9D272") : ben ? Kit.Hex("#d8ff5a") : Kit.Hex(Hud.RAKIP_HUD);
                    root.fx.Dalga(at, renk, ayak ? 110 : 90);
                    PlayerView vurucu = null; foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem && pv.isMe == ben) vurucu = pv;
                    foreach (float yas in DALGA_YAS)
                    {
                        root.fx.DalgaYas(yas); yield return null; yield return null;   // duraklatmada Fx.Tick dt 0 ile noktaları yeniden kurar
                        string ad = ad0 + "_" + Mathf.RoundToInt(yas * 100).ToString("D2");
                        int w, o, g; DalgaOlc(ad, vurucu, out w, out o, out g);
                        float oran = g > 0 ? o / (float)g : 0; topW += w; topO += o; if (oran > enOran) { enOran = oran; enAd = ad; }
                        rap.AppendLine(ad + " · klip " + a.clip + (sert ? " (sert)" : "") + " · dalga " + w + " px · gövde " + g + " px · örtüşme " + o + " px · oran %" + (oran * 100).ToString("F2"));
                    }
                    root.Devam(); root.AnaMenu(); yield return Bekle(10);
                }
            }
            rap.AppendLine("toplam · dalga " + topW + " px · örtüşme " + topO + " px · en yüksek oran %" + (enOran * 100).ToString("F2") + " (" + enAd + ")");
            Ayar.kamera = kam0; root.KameraDegisti(); GameRoot.geriKapali = geri0;
        }

        void DalgaOlc(string ad, PlayerView vurucu, out int dalgaPx, out int ortusPx, out int govdePx)
        {
            dalgaPx = ortusPx = govdePx = 0; var c = root.cam; if (c == null || vurucu == null) return;
            int W = Screen.width * DALGA_OLCEK, H = Screen.height * DALGA_OLCEK;
            var gov = new List<Renderer>();
            foreach (var r in vurucu.GetComponentsInChildren<Renderer>(false))
            {
                if (!(r is MeshRenderer || r is SkinnedMeshRenderer) || !r.enabled) continue;
                string n = r.gameObject.name; if (n == "golge" || n == "takim_disk") continue; gov.Add(r);
            }
            var golge0 = new UnityEngine.Rendering.ShadowCastingMode[gov.Count]; for (int i = 0; i < gov.Count; i++) golge0[i] = gov[i].shadowCastingMode;
            // Son işlem (SonIslem, #294) kapalı ölçülür: bloom halesi oyuncunun ekran elipsinden çıkarılıyor, vurucu gizlenince elips
            // de kalkar ve pano halesi o bölgeye yayılır; bu fark gövde sanılıyordu (r436). Kare dosyası son işlemli çizimdir.
            var Ag = Ciz(c, W, H); var si = SonIslem.Ornek; bool si0 = si != null && si.enabled; if (si0) si.enabled = false;
            var A = si0 ? Ciz(c, W, H) : Ag;
            root.fx.DalgaGorunur(false); var B = Ciz(c, W, H);
            foreach (var r in gov) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var C = Ciz(c, W, H);
            foreach (var r in gov) r.enabled = false; var D = Ciz(c, W, H);
            for (int i = 0; i < gov.Count; i++) { gov[i].enabled = true; gov[i].shadowCastingMode = golge0[i]; }
            root.fx.DalgaGorunur(true); if (si0) si.enabled = true;
            // maskeler ve gövdenin çevresi (kırpma kutusu)
            int x0 = W, y0 = H, x1 = -1, y1 = -1; var ort = new bool[A.Length];
            for (int i = 0; i < A.Length; i++)
            {
                bool d = Fark(A[i], B[i]), g = Fark(C[i], D[i]);
                if (d) dalgaPx++; if (g) { govdePx++; int x = i % W, y = i / W; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
                if (d && g) { ortusPx++; ort[i] = true; }
            }
            if (x1 < 0) { x0 = W / 3; x1 = W * 2 / 3; y0 = H / 3; y1 = H * 2 / 3; }
            int bw = x1 - x0, bh = y1 - y0, pay = Mathf.Max(bw, bh);   // gövdenin çevresinde dalganın büyük kısmı da görünsün
            int kx0 = Mathf.Clamp(x0 - pay, 0, W - 1), kx1 = Mathf.Clamp(x1 + pay, 0, W - 1), ky0 = Mathf.Clamp(y0 - pay / 2, 0, H - 1), ky1 = Mathf.Clamp(y1 + pay, 0, H - 1);
            int kw = kx1 - kx0 + 1, kh = ky1 - ky0 + 1;
            var k1 = new Color32[kw * kh]; var k2 = new Color32[kw * kh];
            for (int y = 0; y < kh; y++) for (int x = 0; x < kw; x++)
                {
                    int i = (ky0 + y) * W + kx0 + x; k1[y * kw + x] = Ag[i];
                    k2[y * kw + x] = ort[i] ? new Color32(255, 0, 0, 255) : new Color32((byte)(A[i].r / 2), (byte)(A[i].g / 2), (byte)(A[i].b / 2), 255);
                }
            Yaz(ad, k1, kw, kh); Yaz(ad + "_ortusme", k2, kw, kh);
        }
        static bool Fark(Color32 a, Color32 b) { return Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) > 24; }
        static Color32[] Ciz(Camera c, int w, int h)
        {
            var rt = new RenderTexture(w, h, 24); var tt0 = c.targetTexture; c.targetTexture = rt; c.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            RenderTexture.active = prev; c.targetTexture = tt0; var px = tex.GetPixels32();
            Destroy(tex); rt.Release(); Destroy(rt); return px;
        }
        void Yaz(string ad, Color32[] px, int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.SetPixels32(px); t.Apply();
            File.WriteAllBytes(Path.Combine(dir, ad + ".png"), t.EncodeToPNG()); Destroy(t);
        }
    }
}
