// Üç file vuruşunun maç içi görüntüsü (2026-12-20, `ekran/kisa-spin-*` dalı, `-bskip spin`). yasin: "bana shuttle ın hareketini ve
// sahada nasıl gözüktüğünü iletir misin" ve şerit kamerasının düzeltilmesine "Evet".
//  - Önce oyuncunun sekiz file klibinin poz şeridi (KlipSeritleri; menüde ana kamera sahneyi çizmediği için şeritler r450'de
//    düz lacivert çıkıyordu, düzeltme KlipSeritleri'nde).
//  - Sonra maçta dört vuruş: düz, spin (kavis +1), ters spin (kavis −1), çapraz. Rakibin file önüne düşen drop'u oyuncunun önüne
//    kurulur, oyuncu gerçek SwipeShot ile vurur (uçuş, klip ve tüy görünümü oyundakinin aynısı; oyun durdurulmaz).
//  - Her vuruş için üç kare tablosu, 0,05 sn arayla (oyun zamanı): yan (file hizasından), yakın (tüyü izleyen) ve oyun kamerası
//    (ana kameranın kopyası). Ayrıca vuruştan sonra 0,1 sn arayla en çok 13 tam ekran kare (HUD dahil).
//  - spin.txt: vuruş türü, spin, yön, tohum, tahmini ve gerçek iniş, en çok yana kayma.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        static readonly string[] FILE_SERIT = { "net", "net_spin", "net_spin_sag", "net_capraz", "bh_net", "bh_net_spin", "bh_net_spin_sol", "bh_net_capraz" };
        const float KARE_ARA = .05f; const int SUTUN = 6, SATIR = 5;

        struct SpinDeneme { public string ad; public SwipeInput sw; }

        IEnumerator SpinTuru()
        {
            yield return Cek("00_ilk_kare");
            yield return KlipSeritleri("oyuncak", FILE_SERIT, 8);
            Ayar.model = "oyuncak"; Ayar.saha = "salon"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
            yield return Bekle(40);
            var sb = new StringBuilder("=== spin file (ekran/kisa-spin)\n");
            var liste = new[] {
                new SpinDeneme { ad = "duz", sw = new SwipeInput { dx = 0, dy = -90, speed = .4f, R = 40, dist = 5 } },
                new SpinDeneme { ad = "spin", sw = new SwipeInput { dx = 0, dy = -90, speed = .55f, R = 40, dist = 5, curved = true, kavis = 1 } },
                new SpinDeneme { ad = "ters", sw = new SwipeInput { dx = 0, dy = -90, speed = .55f, R = 40, dist = 5, curved = true, kavis = -1 } },
                new SpinDeneme { ad = "capraz", sw = new SwipeInput { dx = -170, dy = -90, speed = .4f, R = 40, dist = 5 } } };
            foreach (var d in liste) { for (int dene = 0; dene < 3; dene++) { int n0 = sb.Length; yield return SpinVurus(d, sb); File.WriteAllText(Path.Combine(dir, "spin.txt"), sb.ToString()); if (!sb.ToString(n0, sb.Length - n0).Contains("ulaşmadan")) break; yield return Bekle(30); } }
            root.AnaMenu(); yield return Bekle(5);
            rap.Append(sb);
        }

        IEnumerator SpinVurus(SpinDeneme d, StringBuilder sb)
        {
            var M = root.match; if (M == null) { sb.AppendLine(d.ad + ": maç yok"); yield break; }
            // Rakibin file önü drop'u oyuncunun önüne (oyuncu fileden 1 m geride, ortanın 0,4 m sağında).
            float mx = Court.MID + .4f, my = Court.NET + 1.0f;
            yield return Bekle(2); M.between = false; M.wait = 999; M.me.x = mx; M.me.y = my; M.me.tx = mx; M.me.ty = my; M.me.vx = M.me.vy = 0; M.op.x = Court.MID; M.op.y = Court.NET - 3.2f; M.op.tx = M.op.x; M.op.ty = M.op.y;
            float hx = Court.MID + .2f, hy = Court.NET - 1.3f, hz = .95f, vx, vy, vz;
            Shuttle.Aim(hx, hy, hz, mx + .05f, Court.NET + .75f, true, 1.15f, out vx, out vy, out vz);
            var s = new Shuttle { x = hx, y = hy, z = hz, vx = vx, vy = vy, vz = vz, from = "op", type = "drop", kd = Shuttle.KD, hx = hx, hy = hy, hz = hz, zTepe = hz, vurus = "drop" };
            s.landPred = Shuttle.Simulate(s.x, s.y, s.z, s.vx, s.vy, s.vz, true, s.kd); s.netPred = null; M.s = s;
            int w = 480, h = 360, cw = 240, ch = 240, gw = 300, gh = Mathf.RoundToInt(300f * Screen.height / Mathf.Max(1, Screen.width));
            var yan = new Texture2D(w * SUTUN, h * SATIR, TextureFormat.RGB24, false); var yak = new Texture2D(cw * SUTUN, ch * SATIR, TextureFormat.RGB24, false); var oyn = new Texture2D(gw * SUTUN, gh * SATIR, TextureFormat.RGB24, false);
            Doldur(yan); Doldur(yak); Doldur(oyn);
            var rtY = new RenderTexture(w, h, 24); var rtK = new RenderTexture(cw, ch, 24); var rtO = new RenderTexture(gw, gh, 24);
            var gY = new GameObject("spin_yan"); var cY = gY.AddComponent<Camera>(); var gK = new GameObject("spin_yakin"); var cK = gK.AddComponent<Camera>(); var gO = new GameObject("spin_oyun"); var cO = gO.AddComponent<Camera>();
            cY.enabled = cK.enabled = cO.enabled = false;
            Vector3 fileOrta = Kit.W(Court.MID + .3f, Court.NET, 1.25f);
            bool vurdu = false; Shuttle benim = null; float t0 = -1, sonKare = -9, tVur = -1; int hucre = 0, tam = 0; float yanMax = 0; string tur = "?";
            float yanBas = float.NaN; List<Vector2> iz = new List<Vector2>();
            float tBas = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - tBas < 120)
            {
                yield return null;
                if (!vurdu && (M.s == null || M.s != s)) { sb.AppendLine(d.ad + ": rakip topu oyuncuya ulaşmadan bitti"); break; }
                var top = M.s; if (top == null) break;
                if (!vurdu)
                {
                    Reach R; bool er = M.ReachInfo(out R);
                    if (er && top.y > Court.NET + .35f && (top.vz < 0 && top.z < 1.25f || top.z < .55f))
                    {
                        vurdu = M.SwipeShot(d.sw);
                        if (!vurdu) { sb.AppendLine(d.ad + ": SwipeShot kabul etmedi (z " + top.z.ToString("F2") + ")"); break; }
                        benim = M.s; tVur = M.realClock; tur = benim.fileTur ?? "file değil (" + benim.type + ")";
                        yield return Cek("spin_" + d.ad + "_k00"); tam = 1;
                    }
                }
                if (top.y > Court.NET + .1f && t0 < 0) t0 = M.realClock;
                // kare tablosu: rakibin topu file önüne gelince başlar (oyuncunun hazırlığı görünsün), oyun zamanıyla 0,05 sn arayla
                if (t0 >= 0 && hucre < SUTUN * SATIR && M.realClock - sonKare >= KARE_ARA - 1e-4f && root.shuttle != null)
                {
                    sonKare = M.realClock;
                    Vector3 bp = root.shuttle.BodyPos;
                    cY.CopyFrom(root.cam); cY.ResetProjectionMatrix(); cY.fieldOfView = 38; if (cY.cullingMask == 0) cY.cullingMask = ~(1 << 5);
                    cY.transform.position = fileOrta + new Vector3(3.9f, 1.1f, .4f); cY.transform.LookAt(fileOrta); cY.targetTexture = rtY; cY.aspect = (float)w / h;
                    cK.CopyFrom(cY); cK.fieldOfView = 26; cK.transform.position = bp + new Vector3(1.25f, .12f, .15f); cK.transform.LookAt(bp); cK.targetTexture = rtK; cK.aspect = 1;
                    cO.CopyFrom(root.cam); if (cO.cullingMask == 0) cO.cullingMask = ~(1 << 5); cO.targetTexture = rtO;
                    int sx = hucre % SUTUN, sy = SATIR - 1 - hucre / SUTUN;
                    Ciz(cY, rtY, yan, sx * w, sy * h); Ciz(cK, rtK, yak, sx * cw, sy * ch); Ciz(cO, rtO, oyn, sx * gw, sy * gh);
                    hucre++;
                }
                if (vurdu && benim != null)
                {
                    if (M.s != benim || benim.dead) break;
                    if (float.IsNaN(yanBas)) yanBas = benim.x;
                    iz.Add(new Vector2(benim.x, benim.y));
                    if (M.realClock - tVur >= .1f * tam && tam <= 12) { yield return Cek("spin_" + d.ad + "_k" + tam.ToString("00")); tam++; }
                }
            }
            // tahmine göre yana kayma: canlı uçuşun inişi ile vuruş anındaki Simulate inişi
            if (benim != null)
            {
                var lp = benim.landPred; float kay = lp != null ? Mathf.Sqrt((benim.x - lp.x) * (benim.x - lp.x) + (benim.y - lp.y) * (benim.y - lp.y)) : float.NaN;
                sb.AppendLine(d.ad + ": tür " + tur + " · spin " + benim.spin.ToString("F2") + " · yön " + benim.spinYon + " · tohum " + benim.titre + " · takla " + benim.taklaSure.ToString("F2") + " sn"
                    + " · iniş tahmin " + (lp != null ? lp.x.ToString("F2") + "," + lp.y.ToString("F2") : "-") + " gerçek " + benim.x.ToString("F2") + "," + benim.y.ToString("F2") + " · kayma " + (kay * 100).ToString("F0") + " cm"
                    + " · kare " + hucre + " · tam kare " + tam + " · uçuş " + (M.realClock - tVur).ToString("F2") + " sn");
            }
            yan.Apply(); yak.Apply(); oyn.Apply();
            File.WriteAllBytes(Path.Combine(dir, "spin_" + d.ad + "_yan.png"), yan.EncodeToPNG());
            File.WriteAllBytes(Path.Combine(dir, "spin_" + d.ad + "_yakin.png"), yak.EncodeToPNG());
            File.WriteAllBytes(Path.Combine(dir, "spin_" + d.ad + "_oyun.png"), oyn.EncodeToPNG());
            Destroy(yan); Destroy(yak); Destroy(oyn); Destroy(gY); Destroy(gK); Destroy(gO);
            rtY.Release(); rtK.Release(); rtO.Release(); Destroy(rtY); Destroy(rtK); Destroy(rtO);
            // sayı arası bitsin, sonraki deneme temiz başlasın
            M.wait = 999; yield return Bekle(20);
        }

        static void Doldur(Texture2D t) { var px = new Color32[t.width * t.height]; for (int i = 0; i < px.Length; i++) px[i] = new Color32(24, 24, 32, 255); t.SetPixels32(px); }
        static void Ciz(Camera c, RenderTexture rt, Texture2D hedef, int x, int y)
        {
            c.Render(); var prev = RenderTexture.active; RenderTexture.active = rt;
            hedef.ReadPixels(new Rect(0, 0, rt.width, rt.height), x, y); RenderTexture.active = prev; c.targetTexture = null;
        }
    }
}
