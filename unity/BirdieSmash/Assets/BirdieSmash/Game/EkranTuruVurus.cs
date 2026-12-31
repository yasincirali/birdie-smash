// Vuruş seçimi ve servis duruşu turu (2026-12-26, yasin: "servis vuruşlarında hangi sahaya atması gerekiyorsa ona uygun bir duruşta durmalı
// oyuncu ve vuruş yapılan anlarda ... hangisi anatomik uygunsa o şekilde vurmalı"). `ekran/kisa-vurus-*` → `-bskip vurus`, `ekran/kisa-vurussol-*`
// → solak iki oyuncu. Aynı toplar oyunun kendi yolundan beslenir ve vurulur; iki sürüm aynı turu koşunca önce/sonra aynı andır.
//  - ak_<ad>_NNN.jpg: oyun kamerası, ak_<ad>_yakin_NNN.jpg: aynı kare yandan yakın; saniyede 60 adım, iş akışı gerçek hızda videoya çevirir.
//  - boy_<boy>_<ad>.jpg: on üç ekran boyunda servis duruşu (iki kutu) ve üç vuruş anı.
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        // kim: vuran. besle: topu gönderen vuruş; bx, by: vuranın durduğu yer (orta çizgiden raket yanına ve fileden m); tx, ty: topun hedefi (aynı çerçevede). gec: plandan bu kadar sn sonra vur. kal: kendiliğinden koşu kapalı (top bedene gelir).
        class VsDeneme { public string ad, kim = "me", besle, servis; public bool kal; public float bx, by = 3.4f, tx, ty, v = 1, gec; public int cift, kare = 64; public float once = .45f, enerji = .2f, aci = 55; public SwipeInput sw; }
        static readonly VsDeneme[] VS = {
            new VsDeneme { ad = "govdeye_drive", besle = "drive", tx = 0, ty = 5.2f, v = 30, gec = .05f, kal = true, sw = EfSw(-150, 2.2f, 24) },
            new VsDeneme { ad = "sola_drive", besle = "drive", tx = -.7f, ty = 5.2f, v = 30, gec = .05f, kal = true, sw = EfSw(-150, 2.2f, 24) },
            new VsDeneme { ad = "saga_drive", besle = "drive", tx = .8f, ty = 5.2f, v = 30, gec = .05f, kal = true, sw = EfSw(-150, 2.2f, 24) },
            new VsDeneme { ad = "govdeye_smac", besle = "smash", by = 3.6f, tx = 0, ty = 4.9f, v = 46, gec = -.12f, kal = true, sw = EfSw(60, .8f, 24) },
            new VsDeneme { ad = "sola_smac", besle = "smash", by = 3.6f, tx = -.7f, ty = 4.9f, v = 46, gec = -.12f, kal = true, sw = EfSw(60, .8f, 24) },
            new VsDeneme { ad = "bas_ustu", besle = "clear", tx = .3f, ty = 5.2f, v = .95f, sw = EfSw(-150, 1.2f, 24) },
            new VsDeneme { ad = "sol_arka", besle = "clear", by = 2.6f, tx = -1.9f, ty = 6.1f, v = .8f, sw = EfSw(-150, 1.2f, 24) },
            new VsDeneme { ad = "rakip_govdeye", kim = "op", besle = "drive", tx = 0, ty = 5.4f, v = 32 },
            new VsDeneme { ad = "rakip_file_sol", kim = "op", besle = "drop", tx = -1.3f, ty = 1.0f, v = 1.1f },
            new VsDeneme { ad = "rakip_alcak", kim = "op", besle = "drop", tx = 1.2f, ty = 1.4f, v = 1.1f },
            new VsDeneme { ad = "rakip_sol_arka", kim = "op", besle = "clear", by = 2.6f, tx = -1.9f, ty = 6.1f, v = .8f },
            new VsDeneme { ad = "servis_sag_kisa", servis = "kisa", cift = 0, kare = 76 }, new VsDeneme { ad = "servis_sol_kisa", servis = "kisa", cift = 1, kare = 76 },
            new VsDeneme { ad = "servis_sag_yuksek", servis = "yuksek", cift = 0, kare = 84 }, new VsDeneme { ad = "servis_sol_yuksek", servis = "yuksek", cift = 1, kare = 84 }, new VsDeneme { ad = "servis_sag_flick", servis = "flick", cift = 0, kare = 80 },
            new VsDeneme { ad = "rakip_servis_sag", kim = "op", servis = "kisa", cift = 0, kare = 96 }, new VsDeneme { ad = "rakip_servis_sol", kim = "op", servis = "yuksek", cift = 1, kare = 110 } };
        static readonly string[] VS_SOL = { "govdeye_drive", "sola_drive", "sol_arka", "servis_sag_kisa", "servis_sol_yuksek", "rakip_govdeye" }, VS_BOY = { "govdeye_drive", "servis_sag_kisa", "servis_sol_kisa", "rakip_servis_sag" };
        // Smaç adımları (2026-12-29, yasin: "backcourt ve normal smaçlarda garip bir adımlama mı yapıyor"): yaklaşma, kalkış, vuruş ve iniş tam yandan.
        static readonly VsDeneme[] VSM = {
            new VsDeneme { ad = "smac_normal", besle = "clear", by = 3.6f, tx = .3f, ty = 4.9f, v = .95f, once = .8f, aci = 88, kare = 110, sw = EfSw(-150, 2.2f, 24) },
            new VsDeneme { ad = "smac_sicra", besle = "clear", by = 3.6f, tx = .3f, ty = 5.2f, v = .95f, once = .8f, enerji = 1, aci = 88, kare = 116, sw = EfSw(-200, 2.3f, 3) },
            new VsDeneme { ad = "smac_arka_sag", besle = "clear", by = 2f, tx = 1.7f, ty = 6.1f, v = .8f, once = 9, aci = 88, kare = 200, sw = EfSw(-150, 2.2f, 24) },
            new VsDeneme { ad = "smac_arka_sicra", besle = "clear", by = 2f, tx = .9f, ty = 6.1f, v = .8f, once = 9, enerji = 1, aci = 88, kare = 206, sw = EfSw(-200, 2.3f, 3) },
            new VsDeneme { ad = "smac_arka_sol", besle = "clear", by = 2f, tx = -1.7f, ty = 6.1f, v = .8f, once = 9, aci = 88, kare = 200, sw = EfSw(-150, 2.2f, 24) },
            new VsDeneme { ad = "smac_rakip", kim = "op", besle = "clear", by = 2f, tx = .9f, ty = 6.0f, v = .8f, once = 9, aci = 88, kare = 200 } };
        IEnumerator SmacTuru()
        {
            yield return Cek("00_ilk_kare"); Ayar.solak = false; Ayar.model = "oyuncak"; Ayar.antrenman = true; Ayar.reduce = false; Ayar.kariyerModu = false; Ayar.target = 21; GameRoot.TurTohum = 4242; Rakipler.Tohum = 77; Ayar.saha = "salon"; root.SahaDegisti(); root.GorunumDegisti();
            yield return Boyut(780, 1690); yield return VsMac(); foreach (var d in VSM) { yield return VsVurus(d); VsYaz(); }
            root.AnaMenu(); yield return Bekle(5); vsBoy = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;   // on üç boyda arka köşe smacının vuruş anı
            for (int i = 0; i < RB_AD.Length; i++)
            {
                var wh = RB_AD[i].Split('x'); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(int.Parse(wh[0]), int.Parse(wh[1])); vsOn = "boy_" + RB_AD[i] + "_"; yield return VsMac();
                foreach (var d in VSM) if (d.ad == "smac_arka_sag" || d.ad == "smac_arka_sicra") yield return VsVurus(d);
                root.AnaMenu(); VsYaz(); yield return Bekle(5);
            }
            Guvenli.test = false; vsBoy = false; vsOn = ""; GameRoot.TurTohum = 0; yield return Boyut(390, 845);
        }
        bool vsBoy; string vsOn = "";

        IEnumerator VurusTuru(bool sol, bool yalnizServis)   // yalnizServis (2026-12-27): altı servis sahnesi, sonra solakta dördü
        {
            yield return Cek("00_ilk_kare"); bool s0 = Ayar.solak; Ayar.solak = sol; Ayar.model = "oyuncak"; Ayar.antrenman = true; Ayar.reduce = false; Ayar.kariyerModu = false; Ayar.target = 21; GameRoot.TurTohum = 4242; Rakipler.Tohum = 77; Ayar.saha = "salon"; root.SahaDegisti(); root.GorunumDegisti();
            yield return Boyut(780, 1690); yield return VsMac();
            foreach (var d in VS) { if (sol && System.Array.IndexOf(VS_SOL, d.ad) < 0 || yalnizServis && d.servis == null) continue; yield return VsVurus(d); VsYaz(); }
            if (yalnizServis)
            {
                Ayar.solak = true; root.AnaMenu(); yield return Bekle(5); root.GorunumDegisti(); yield return VsMac(); vsOn = "solak_";
                foreach (var d in VS) if (d.servis != null && d.kim != "op") { yield return VsVurus(d); VsYaz(); }
                vsOn = ""; Ayar.solak = sol; root.AnaMenu(); yield return Bekle(5); root.GorunumDegisti();
            }
            else { yield return VsRalli(sol ? 420 : 1080); VsYaz(); }
            root.AnaMenu(); yield return Bekle(5); vsBoy = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            for (int i = 0; i < RB_AD.Length && !sol; i++)
            {
                var wh = RB_AD[i].Split('x'); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; yield return Boyut(int.Parse(wh[0]), int.Parse(wh[1])); vsOn = "boy_" + RB_AD[i] + "_"; yield return VsMac();
                foreach (var d in VS) if (System.Array.IndexOf(VS_BOY, d.ad) >= 0) yield return VsVurus(d);
                root.AnaMenu(); VsYaz(); yield return Bekle(5);
            }
            Guvenli.test = false; vsBoy = false; Ayar.solak = s0; GameRoot.TurTohum = 0; yield return Boyut(390, 845);
        }
        // Deneme (31 Aralık): servisler öbür bedenlerde, iki açıdan video; sonra dört boyda bekleyiş, yol ve vuruş anı.
        bool vsAn, vsOnden;
        static readonly string[] VS_BEDEN = { "oyuncak", "tuycuk", "panda", "hamambocegi", "robot" }, VS_BEDEN_AD = { "servis_sag_kisa", "servis_sag_flick", "servis_sag_yuksek", "servis_sol_yuksek" }, VS_4BOY = { "320x568", "393x852", "440x956", "1024x1366" };
        IEnumerator VsBedenler()
        {
            yield return Cek("00_ilk_kare"); bool s0 = Ayar.solak; Ayar.solak = false; string m0 = Ayar.model; Ayar.antrenman = true; Ayar.reduce = false; Ayar.kariyerModu = false; Ayar.target = 21; GameRoot.TurTohum = 4242; Rakipler.Tohum = 77; Ayar.saha = "salon"; root.SahaDegisti(); yield return Boyut(780, 1690); vsOnden = true;
            foreach (var m in VS_BEDEN)
            {
                if (!Ayar.ModelVar(m)) { rap.AppendLine("beden yok " + m); continue; }
                root.AnaMenu(); yield return Bekle(5); Ayar.model = m; root.GorunumDegisti(); yield return VsMac(); vsOn = "b_" + m + "_";
                foreach (var d in VS) if (System.Array.IndexOf(VS_BEDEN_AD, d.ad) >= 0) { yield return VsVurus(d); VsYaz(); }
            }
            vsOnden = false; vsBoy = vsAn = true; Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0;
            for (int i = 0; i < RB_AD.Length; i++)
            {
                bool dort = System.Array.IndexOf(VS_4BOY, RB_AD[i]) >= 0; var wh = RB_AD[i].Split('x'); Guvenli.ust = RB_UST[i]; Guvenli.alt = RB_ALT[i]; root.AnaMenu(); yield return Bekle(5); yield return Boyut(int.Parse(wh[0]), int.Parse(wh[1]));
                foreach (var m in VS_BEDEN)
                {
                    if (!Ayar.ModelVar(m) || !dort && m != "oyuncak") continue;
                    root.AnaMenu(); yield return Bekle(5); Ayar.model = m; root.GorunumDegisti(); yield return VsMac(); vsOn = "an_" + RB_AD[i] + "_" + m + "_";
                    foreach (var d in VS) if (System.Array.IndexOf(VS_BEDEN_AD, d.ad) >= 0) yield return VsVurus(d);
                    VsYaz();
                }
            }
            vsBoy = vsAn = false; Guvenli.test = false; vsOn = ""; root.AnaMenu(); yield return Bekle(5); Ayar.model = m0; Ayar.solak = s0; GameRoot.TurTohum = 0; root.GorunumDegisti(); yield return Boyut(390, 845);
        }
        void VsYaz() { Time.captureDeltaTime = 0; SabitDt = HudDt = 0; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString()); }
        IEnumerator VsMac() { root.StartMatch(false, false, false); root.GirisAtla(); botAcik = false; QualitySettings.antiAliasing = 0; root.cam.allowMSAA = false; yield return Bekle(40); }

        // Gerçek ralli: bot sabit tohumla oynar, iki sürümde top ve vuruşlar aynıdır; ben ve rakip birlikte yandan da çekilir.
        IEnumerator VsRalli(int kareN)
        {
            adim = "ralli"; root.AnaMenu(); yield return Bekle(5); Random.InitState(7); rng = new System.Random(11); SabitDt = HudDt = Time.captureDeltaTime = 1f / 60; yield return VsMac(); botAcik = true; var M = root.match; int a = M.me.tmN, b = M.op.tmN, n = 0, bekle = 0;
            while (n < kareN && ++bekle < kareN * 4)
            {
                yield return null; yield return new WaitForEndOfFrame(); if (M.s == null && M.between) continue;
                foreach (var o in new[] { M.me, M.op }) { int e = o == M.me ? a : b; if (o.tmN == e) continue; float y = (o == M.me ? 1 : -1) * o.el; rap.AppendLine("ralli " + n + " " + (o == M.me ? "ben" : "rakip") + " · klip " + o.clip + " · yan " + ((o.tmX - o.x) * y).ToString("F2") + " · z " + o.tmZ.ToString("F2")); }
                a = M.me.tmN; b = M.op.tmN; string no = "_" + n.ToString("0000") + ".jpg"; VsKare("ak_ralli" + no, null); VsKare("ak_ralli_ben" + no, M.me); VsKare("ak_ralli_rakip" + no, M.op); n++;
            }
            botAcik = false; rap.AppendLine("ralli · " + n + " kare");
        }

        IEnumerator VsVurus(VsDeneme d)
        {
            var M = root.match; if (M == null) { rap.AppendLine(d.ad + ": maç yok"); yield break; }
            float N = Court.NET, O = Court.MID; bool ben = d.kim == "me"; adim = vsOn + d.ad; Random.InitState(7); SabitDt = HudDt = Time.captureDeltaTime = 1f / 60;
            M.s = null; M.icpt = null; M.between = false; M.matchDone = false; M.sc[0] = M.sc[1] = 2 + d.cift; M.wait = 999; M.freeze = 0; root.fx.Temizle(); yield return Bekle(60);
            M.s = null; M.between = false; M.wait = 999; M.energy = d.enerji; M.me.nefes = M.op.nefes = 1; M.me.stun = M.op.stun = 0; M.flow = false; M.events.Clear();
            var o = ben ? M.me : M.op; var k = ben ? M.op : M.me; int tm0 = o.tmN, n = 0, bekle = 0, sonra = 0; bool vurdu = false; Shuttle top = null; float yon = ben ? 1 : -1, yan = yon * o.el, basla = 0;
            if (d.servis != null)
            {
                M.server = d.kim; M.wait = 0; typeof(Match).GetMethod("SetupServe", EF_OZEL).Invoke(M, null); if (!ben) { M.op.svTur = d.servis; M.op.svClip = Match.SERVIS[d.servis].klip; M.wait = .75f; }
                yield return Bekle(ben ? 24 : 6);
            }
            else
            {
                o.x = O + d.bx * yan; o.y = N + d.by * yon; k.x = O; k.y = N - 3.4f * yon; M.me.tx = float.NaN; M.me.vx = M.me.vy = 0; yield return Bekle(20);
                float hz = d.besle == "smash" ? 2.5f : d.besle == "clear" ? 2.3f : d.besle == "drop" ? .95f : 1.5f, hy = N - (d.besle == "drop" ? 1.3f : d.besle == "clear" ? 5.2f : d.besle == "smash" ? 3.8f : 3f) * yon;
                EfUcur(M, ben ? "op" : "me", d.besle, O, hy, hz, O + d.tx * yan, N + d.ty * yon, d.besle == "drop" || d.besle == "clear", d.v); top = M.s; tm0 = o.tmN;
                var I = M.icpt; if (I == null || I.who != d.kim) { rap.AppendLine(vsOn + d.ad + ": plan yok"); yield break; }
                if (!ben) { I.leave = false; I.imza = null; } basla = I.t - d.once;
            }
            float t0 = Time.realtimeSinceStartup;
            while (n < d.kare && ++bekle < 500 && Time.realtimeSinceStartup - t0 < 300)
            {
                if (d.kal && !vurdu) M.me.manualT = 1;
                if (ben && !vurdu)
                {
                    if (d.servis != null) { if (n >= 24) vurdu = M.SwipeServe(0, d.servis == "yuksek" ? -200 : -60, d.servis == "kisa" ? .6f : 1.8f); }
                    else if (M.s == top && M.icpt != null && top.t >= M.icpt.t + d.gec - .004f) { vurdu = M.SwipeShot(d.sw); if (!vurdu && top.t > M.icpt.t + d.gec + .3f) { rap.AppendLine(vsOn + d.ad + ": vuruş kabul edilmedi · z " + top.z.ToString("F2")); break; } }
                }
                if (o.tmN != tm0 && sonra++ == 0) rap.AppendLine(vsOn + d.ad + ": " + (M.s != null ? M.s.vurus : "-") + " · klip " + o.clip + " · el " + o.hand + " · yan " + ((o.tmX - o.x) * yan).ToString("F2") + " · ön " + ((o.y - o.tmY) * yon).ToString("F2") + " · z " + o.tmZ.ToString("F2") + " · gövde " + o.donus.ToString("F0"));
                yield return null; if (top != null && M.s == top && top.t < basla) continue;
                yield return new WaitForEndOfFrame();
                if (vsAn) { bool son = sonra >= 1; if (n == 20 || n == 34 || son) VsKare(vsOn + d.ad + (son ? "_3vurus" : n == 20 ? "_1bekle" : "_2yol") + ".jpg", null); if (son) break; n++; continue; }
                if (vsBoy) { if (d.servis != null ? n == 20 : sonra == 1) { VsKare(vsOn + d.ad + ".jpg", null); break; } n++; continue; }
                string no = "_" + n.ToString("000") + ".jpg"; VsKare("ak_" + vsOn + d.ad + no, null); VsKare("ak_" + vsOn + d.ad + "_yakin" + no, o, d.aci); if (vsOnden) VsKare("ak_" + vsOn + d.ad + "_onden" + no, o, 150); n++;
            }
            rap.AppendLine(vsOn + d.ad + " · " + n + " kare · " + (Time.realtimeSinceStartup - t0).ToString("F0") + " sn");
            if (vsBoy) Time.captureDeltaTime = 0;
        }
        // o == null: ekranın kendisi; değilse aynı an o oyuncunun raket yanından ve hafif arkasından.
        void VsKare(string ad, Athlete o, float aci = 55)
        {
            if (o == null)
            {
                var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); File.WriteAllBytes(Path.Combine(dir, ad), t.EncodeToJPG(92)); Destroy(t); return;
            }
            var c = root.cam; var p0 = c.transform.position; var r0 = c.transform.rotation; var m0 = c.projectionMatrix; bool ben = o == root.match.me;
            Vector3 m = Kit.W(o.x, o.y, 1.15f), d = Quaternion.Euler(0, (ben ? 180 : 0) - aci * o.el, 0) * Vector3.forward; c.transform.position = m + d * 4.2f + Vector3.up * .7f; c.transform.rotation = Quaternion.LookRotation(m - c.transform.position);
            c.projectionMatrix = Matrix4x4.Perspective(40, 1, .1f, 80); var px = Ciz(c, 640, 640); c.transform.position = p0; c.transform.rotation = r0; c.projectionMatrix = m0;
            var g = new Texture2D(640, 640, TextureFormat.RGB24, false); g.SetPixels32(px); g.Apply(); File.WriteAllBytes(Path.Combine(dir, ad), g.EncodeToJPG(92)); Destroy(g);
        }
    }
}
