// Akış turu (2026-12-25, yasin: "maç sonu sevinci ve maç içi güzel hareketlerdeki playback sahneleri kasmadan akıcı ve profesyonel gözükmeli
// arcade hız hissini de öldürmemeli"). `ekran/kisa-akis-*` dalı → `-bskip akis`. Maçı bitiren sayı ve tekrar gösterilen sayılar gerçek yoldan
// oynanır (perde → maç → smaç → sevinç → kart; smaç → silme → tekrar → servis) ve her kare yazılır:
//  - akis.txt: kare başına toplam ms, kod ms, çöp toplama sayısı, ekran, çekim, kameranın yeri/yönü/merceği, gövdenin kameraya açısı. "kor": sahne
//    çizilmez, süre yalnız koddur; "gor": sahne çizilir, ilk geçiş − ikinci geçiş ilk çizimin bedelidir. Geçiş 0 oturumun ilk oynayışıdır.
//  - ak_<ad>_NNN.jpg: saniyede 60 adım; iş akışı gerçek hızda videoya çevirir. Saat sabittir (SabitDt, HudDt): yazılım GL'in yavaşlığı görüntüye girmez.
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using Unity.Profiling;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    [DefaultExecutionOrder(-1000)] class AkisBas : MonoBehaviour { public static double t; void Update() { t = Time.realtimeSinceStartupAsDouble; } }
    [DefaultExecutionOrder(1000)] class AkisSon : MonoBehaviour { public static double ms; void LateUpdate() { ms = (Time.realtimeSinceStartupAsDouble - AkisBas.t) * 1000; } }
    public partial class EkranTuru
    {
        readonly StringBuilder ak = new StringBuilder(); bool akKor; int akNo; double akT; static readonly FieldInfo AK_YAW = typeof(PlayerView).GetField("yaw", EF_OZEL);
        class AkOlay { public string ad, besle; public SwipeInput sw; public bool sicra, son, samp, kayip; }
        static readonly AkOlay AK_SEVINC = new AkOlay { ad = "sevinc", besle = "ust", sw = EfSw(-200, 2.3f, 24), son = true }, AK_SAMP = new AkOlay { ad = "sampiyon", besle = "ust", sw = EfSw(-200, 2.3f, 24), son = true, samp = true },
            AK_KAYIP = new AkOlay { ad = "kayip", son = true, kayip = true },   // maçı rakip bitirir: kayıp kartı
            AK_SMAC = new AkOlay { ad = "tekrar_smac", besle = "ust", sw = EfSw(-200, 2.3f, 24) }, AK_SICRA = new AkOlay { ad = "tekrar_sicrama", besle = "ust", sw = EfSw(-200, 2.3f, 3), sicra = true },
            AK_FILE = new AkOlay { ad = "tekrar_file", besle = "yuksek_file", sw = EfSw(-150, 2.2f, 24) }, AK_RALLI = new AkOlay { ad = "tekrar_ralli", besle = "ust", sw = EfSw(-90, .5f, 24) }, AK_SAVUN = new AkOlay { ad = "tekrar_savunma", besle = "smac", sw = EfSw(60, .8f, 24) };

        IEnumerator AkisTuru()
        {
            yield return Cek("00_ilk_kare"); gameObject.AddComponent<AkisBas>(); gameObject.AddComponent<AkisSon>();
            Ayar.model = "oyuncak"; Ayar.antrenman = true; Ayar.reduce = false; Ayar.kariyerModu = false; GameRoot.TurTohum = 4242; Ayar.target = 11; Ayar.saha = "salon"; Ayar.dil = "tr"; int rt0 = Rakipler.Tohum; Rakipler.Tohum = 4242; Olcum = true; QualitySettings.antiAliasing = 0; root.cam.allowMSAA = false;
            ak.AppendLine("ad gecis kip no ms kod gc ekran cekim tekrar silme kx ky kz yaw pitch tv kay govde ust alt sevT");
            if (kip == "sahne" || kip == "sahneek") { Olcum = false; yield return Boyut(780, 1690); var kos = SahneTuru(kip == "sahneek"); while (kos.MoveNext()) yield return kos.Current; GameRoot.TurTohum = 0; Rakipler.Tohum = rt0; yield break; }
            if (kip == "akisek") { Olcum = false; yield return Boyut(780, 1690); var kos = AkisEk(); while (kos.MoveNext()) yield return kos.Current; GameRoot.TurTohum = 0; Rakipler.Tohum = rt0; yield break; }
            // Oyuncu ilk maçtan önce menüde birkaç saniye durur: ek ses (ve varsa harf) sıraları orada boşalır. Beklenmezse ilk maçın sesi son sayıda üretiliyor görünür (r1074).
            { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < 120 && (Time.realtimeSinceStartup - t < 3 || AkSira("sfx", "artSira") + AkSira("hud", "harfSira") > 0)) { HzKor(); yield return null; } rap.AppendLine("menüde bekleme " + (Time.realtimeSinceStartup - t).ToString("F1") + " sn · kalan ses " + AkSira("sfx", "artSira") + " · kalan harf " + AkSira("hud", "harfSira")); }
            foreach (var kor in new[] { true, false }) for (int g = 0; g < 2; g++)
                {
                    akKor = kor; string kip = kor ? "kor" : "gor"; foreach (var o in new[] { AK_SEVINC, AK_SMAC }) { adim = "akis " + kip + g + " " + o.ad; yield return AkisOlay(o, o.ad + " " + g + " " + kip, false); }
                }
            akKor = false; Olcum = false; yield return Boyut(780, 1690);
            foreach (var o in new[] { AK_SEVINC, AK_SMAC, AK_RALLI, AK_FILE, AK_SAMP, AK_SICRA }) { adim = "akis video " + o.ad; yield return AkisOlay(o, o.ad + " 9 video", true); }
            GameRoot.TurTohum = 0; Rakipler.Tohum = rt0;
        }
        // Sinematik tekrar sahneleri (2026-12-25, Core/TekrarSahne): `ekran/kisa-sahne-*` aynı sayıyı eski kurguyla ve yeni sahneyle çeker (yan yana video);
        // `ekran/kisa-sahneek-*` solak, maskot, on üç boy ve sokak/kulüp sahası. Rakip baştan yerinde durur: kayıtta sıçramaz.
        bool akYerli;
        IEnumerator SahneTuru(bool ek)
        {
            var hep = new[] { AK_SMAC, AK_SICRA, AK_FILE, AK_SAVUN, AK_RALLI }; akYerli = true;
            pfK = new ProfilerRecorder[PF_AD.Length]; for (int i = 0; i < pfK.Length; i++) try { pfK[i] = ProfilerRecorder.StartNew(ProfilerCategory.Render, PF_AD[i]); } catch (System.Exception) { }
            yield return Boyut(390, 845); akYuk = true; foreach (var o in new[] { AK_SICRA }) { ykG.Clear(); yield return AkisOlay(Es(o, "yuk_"), "yuk_" + o.ad + " 9 yuk", false); } akYuk = false; akYerli = false; yield break;
            if (!ek) foreach (bool yeni in new[] { true, false }) { Core.TekrarKurgu.Yeni = yeni; string on = yeni ? "yeni_" : "eski_"; foreach (var o in hep) { adim = "sahne " + on + o.ad; yield return AkisOlay(Es(o, on), on + o.ad + " 9 video", true); } }
            else
            {
                bool solak0 = Ayar.solak; string m0 = Ayar.model, s0 = Ayar.saha; Ayar.solak = true; root.GorunumDegisti(); foreach (var o in hep) yield return AkisOlay(Es(o, "solak_"), "solak_" + o.ad + " 9 video", true); Ayar.solak = solak0;
                foreach (var m in new[] { "kedi", "hamambocegi" }) if (Ayar.ModelVar(m)) { Ayar.model = m; root.ModelDegisti(); foreach (var o in new[] { AK_SICRA, AK_SMAC }) yield return AkisOlay(Es(o, m + "_"), m + "_" + o.ad + " 9 video", true); }
                Ayar.model = m0; root.ModelDegisti(); root.GorunumDegisti();
                foreach (var sh in new[] { "sokak", "kulup" }) { Ayar.saha = sh; root.SahaDegisti(); foreach (var o in new[] { AK_SICRA, AK_SMAC }) yield return AkisOlay(Es(o, sh + "_"), sh + "_" + o.ad + " 9 video", true); } Ayar.saha = s0; root.SahaDegisti();
                foreach (var b in EF_BOY) { yield return Boyut(b[0], b[1]); akBoy = "boy_" + b[0] + "x" + b[1] + "_"; foreach (var o in hep) { adim = akBoy + o.ad; akAn.Clear(); yield return AkisOlay(o, akBoy + o.ad + " 9 boy", false); } } akBoy = null;
            }
            akYerli = false; Core.TekrarKurgu.Yeni = true;
        }
        bool akYuk; readonly HashSet<string> ykG = new HashSet<string>();
        IEnumerator YukOlc(string ad) { for (int i = 0; i < 4; i++) yield return null; rap.AppendLine("yuk " + ad + " · üçgen " + pfK[0].LastValue / 1000 + "k · çizim " + pfK[2].LastValue + " · setpass " + pfK[3].LastValue); }
        IEnumerator YukDene(string ad)
        {
            float s0 = SabitDt, h0 = HudDt, c0 = Time.captureDeltaTime; SabitDt = HudDt = Time.captureDeltaTime = 1e-5f; rap.AppendLine("== " + ad + " kamera " + root.cam.transform.position.ToString("F1")); yield return YukOlc("olduğu gibi");
            var L = new List<Light>(); foreach (var l in Object.FindObjectsOfType<Light>()) if (l.enabled) L.Add(l); foreach (var l in L) rap.AppendLine("   ışık " + l.name + " " + l.type + " z " + l.transform.position.z.ToString("F1") + " güç " + l.intensity + " kip " + l.renderMode + " maske " + System.Convert.ToString(l.cullingMask, 16));
            foreach (var l in L) if (l.name == "lamba") { l.enabled = false; yield return YukOlc("lamba z " + l.transform.position.z.ToString("F1") + " kapalı"); l.enabled = true; }
            foreach (var l in L) if (l.name == "lamba") l.enabled = false; yield return YukOlc("üç lamba kapalı"); foreach (var l in L) l.enabled = true;
            foreach (var l in L) if (l.name != "lamba") { l.enabled = false; yield return YukOlc(l.name + " kapalı"); l.enabled = true; }
            { var m0 = new List<int>(); foreach (var l in L) { m0.Add(l.cullingMask); if (l.name == "lamba") l.cullingMask = ~(1 << 29); } yield return YukOlc("katmansız (eski maske)"); for (int i = 0; i < L.Count; i++) L[i].cullingMask = m0[i]; }
            { var g0 = QualitySettings.shadows; QualitySettings.shadows = ShadowQuality.Disable; yield return YukOlc("gölge kapalı"); QualitySettings.shadows = g0; }
            { int g0 = QualitySettings.shadowCascades; QualitySettings.shadowCascades = 1; yield return YukOlc("kaskat " + g0 + " → 1"); QualitySettings.shadowCascades = 2; yield return YukOlc("kaskat 2"); QualitySettings.shadowCascades = g0; }
            { float d0 = QualitySettings.shadowDistance; QualitySettings.shadowDistance = 14; yield return YukOlc("gölge menzili " + d0.ToString("F1") + " → 14"); QualitySettings.shadowDistance = d0; }
            var gr = new Dictionary<string, List<Renderer>>(); foreach (var r in Object.FindObjectsOfType<Renderer>()) { if (!r.enabled || r.forceRenderingOff) continue; var pv = r.GetComponentInParent<PlayerView>(); string k = pv != null ? "kişi" + pv.transform.GetSiblingIndex() : Ust(r.transform); List<Renderer> l; if (!gr.TryGetValue(k, out l)) gr[k] = l = new List<Renderer>(); l.Add(r); }
            foreach (var k in gr) { foreach (var r in k.Value) r.forceRenderingOff = true; yield return YukOlc(k.Key + " gizli (" + k.Value.Count + "p)"); foreach (var r in k.Value) r.forceRenderingOff = false; }
            if (ad.Contains("tekrar3") || ad.Contains("tekrar4"))
            {
                yield return YukOlc("parça taban"); long u0 = pfK[0].LastValue, c1 = pfK[2].LastValue; var P = new List<Renderer>(); foreach (var r in Object.FindObjectsOfType<Renderer>()) if (r.enabled && r.isVisible && !r.forceRenderingOff) P.Add(r);
                foreach (var r in P) { if (r == null) continue; r.forceRenderingOff = true; for (int i = 0; i < 3; i++) yield return null; long u = u0 - pfK[0].LastValue, c = c1 - pfK[2].LastValue; r.forceRenderingOff = false; var pv = r.GetComponentInParent<PlayerView>(); rap.AppendLine("parca " + (pv != null ? "kişi" + pv.transform.GetSiblingIndex() : Ust(r.transform)) + "/" + r.name + " · çizim " + c + " · üçgen " + u + " · boy " + r.bounds.size.magnitude.ToString("F2") + " · yer " + r.bounds.center.ToString("F1") + " · katman " + r.gameObject.layer + " · alt " + r.sharedMaterials.Length + " · golge " + r.shadowCastingMode); }
            }
            SabitDt = s0; HudDt = h0; Time.captureDeltaTime = c0; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        static AkOlay Es(AkOlay o, string on) { return new AkOlay { ad = on + o.ad, besle = o.besle, sw = o.sw, sicra = o.sicra, son = o.son, samp = o.samp, kayip = o.kayip }; }
        // Solak, maskot ve çok boy: ayrı dallar (kisa-akisek-*).
        IEnumerator AkisEk()
        {
            bool solak0 = Ayar.solak; string m0 = Ayar.model;
            yield return AkisOlay(AK_KAYIP, "kayip 9 video", true); Ayar.solak = true; root.GorunumDegisti(); foreach (var o in new[] { AK_SEVINC, AK_SMAC }) yield return AkisOlay(new AkOlay { ad = "solak_" + o.ad, besle = o.besle, sw = o.sw, son = o.son }, "solak_" + o.ad + " 9 video", true); Ayar.solak = solak0;
            foreach (var m in new[] { "kedi", "hamambocegi" }) if (Ayar.ModelVar(m)) { Ayar.model = m; root.ModelDegisti(); foreach (var o in new[] { AK_SEVINC, AK_SMAC }) yield return AkisOlay(new AkOlay { ad = m + "_" + o.ad, besle = o.besle, sw = o.sw, son = o.son }, m + "_" + o.ad + " 9 video", true); }
            Ayar.model = m0; root.ModelDegisti(); Ayar.solak = solak0; root.GorunumDegisti();
            // Her ekran boyunda sevincin ve tekrarın anahtar kareleri (aradaki karelerde sahne çizilmez): boy_<en>x<boy>_<ad>_<an>.png
            foreach (var b in EF_BOY)
            {
                yield return Boyut(b[0], b[1]); akBoy = "boy_" + b[0] + "x" + b[1] + "_"; foreach (var o in new[] { AK_SEVINC, AK_SMAC, AK_RALLI, AK_KAYIP }) { adim = akBoy + o.ad; akAn.Clear(); yield return AkisOlay(o, akBoy + o.ad + " 9 boy", false); }
            }
            akBoy = null; Ayar.reduce = true; yield return Boyut(390, 845); akBoy = "azalt_"; akAn.Clear(); yield return AkisOlay(AK_SEVINC, "azalt_sevinc 9 boy", false); akBoy = null; Ayar.reduce = false;
        }
        int AkSira(string alan, string sira)
        {
            const BindingFlags B = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; var f = typeof(GameRoot).GetField(alan, B); var o = f != null ? f.GetValue(root) : null; if (o == null) return 0;
            var g = o.GetType().GetField(sira, B); var c = g != null ? g.GetValue(o) as System.Collections.ICollection : null; return c != null ? c.Count : 0;
        }
        string akBoy; readonly System.Collections.Generic.HashSet<string> akAn = new System.Collections.Generic.HashSet<string>(); int akC, akCn;
        // Bu karede çekilecek anın adı (her an bir kez); null: çekme.
        string AkisAn()
        {
            int c = root.TekrarAktif ? 10 : root.ekran == Ekran.Bitti ? 3 : root.ZaferCekimNo; if (c != akC) { akC = c; akCn = 0; } else akCn++; string a = null;
            if (c == 10 && akYerli) { int i = (int)(root.TekrarIlerleme * 7); a = i >= 1 ? "s" + i : null; }
            else if (c == 10) { float u = root.TekrarIlerleme; a = u > .92f ? "t4" : u > .72f ? "t3" : u > .5f ? "t2" : u > .3f ? "t1" : null; } else if (c == 1) a = akCn == 12 ? "c1" : null; else if (c == 3) a = akCn == 4 ? "k1" : akCn == 9 ? "k2" : akCn == 30 ? "k3" : akCn == 180 ? "k4" : null;
            return a != null && akAn.Add(a) ? a : null;
        }

        IEnumerator AkisOlay(AkOlay o, string on, bool video)
        {
            var eski = Ayar.ilerleme; if (o.samp) { var q = new Ilerleme(); for (int b = 0; b < 5; b++) q.tur[0][b] = 1; Ayar.ilerleme = q; Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(0, 5); } else { Ayar.kariyerModu = false; Ayar.kariyerSecim = -1; }
            SabitDt = HudDt = 0; Time.captureDeltaTime = 0; botAcik = false; GameRoot.TekrarZorla = !o.son; root.Oyna(); yield return null;   // gerçek perde: arkasındaki ısıtmalar da çalışır
            { float t = Time.realtimeSinceStartup; while (root.HudKatman.PerdeVar && Time.realtimeSinceStartup - t < 60) yield return null; rap.AppendLine(on + " · perde " + (Time.realtimeSinceStartup - t).ToString("F1") + " sn"); }
            root.GirisAtla(); yield return Bekle(20); var M = root.match; if (M == null) { rap.AppendLine(on + ": maç yok"); yield break; }
            float N = Court.NET, O = Court.MID; Random.InitState(7); SabitDt = HudDt = Time.captureDeltaTime = 1f / 60;
            M.s = null; M.icpt = null; M.between = false; M.matchDone = false; if (o.kayip) { M.sc[0] = M.target - 5; M.sc[1] = M.target - 1; } else if (o.son) { M.sc[0] = M.target - 1; M.sc[1] = M.target - 4; } else { M.sc[0] = 3; M.sc[1] = 2; } M.wait = 999; M.freeze = 0; yield return Bekle(20);
            M.energy = o.sicra ? 1 : .2f; M.me.nefes = M.op.nefes = 1; M.me.stun = M.op.stun = 0; M.flow = false; M.me.x = O; M.me.y = N + 3.4f; M.op.x = O; M.op.y = N - 3.4f; M.me.tx = float.NaN; M.me.vx = M.me.vy = 0; M.events.Clear(); yield return Bekle(12);
            if (o.kayip) { M.me.x = O - 2.2f; M.me.y = N + 5.6f; EfUcur(M, "op", "smash", O, N - 4f, 2.6f, O + .9f, N + 3.4f, false, 46); }
            else if (o.besle == "smac") EfUcur(M, "op", "smash", O, N - 4.4f, 2.6f, O + .9f, N + 4.6f, false, 40);
            else if (o.besle == "ust") EfUcur(M, "op", "clear", O + .3f, N - 5.2f, 2.3f, O + .35f, N + 5.2f, true, .95f); else EfUcur(M, "op", "drop", O, N - 1.8f, .9f, O + .3f, N + 1.6f, true, 1.25f);
            if (akYerli) { M.op.x = O - 1.7f; M.op.y = N - 3.8f; M.op.tx = float.NaN; M.op.vx = M.op.vy = 0; }
            var I = M.icpt; if (!o.kayip) { if (I == null || I.who != "me") { rap.AppendLine(on + ": oyuncunun planı yok"); yield break; } M.me.x = I.x + .45f * M.me.el; M.me.y = I.y + (I.overhead ? .15f : .35f); }
            var top = M.s; bool vurdu = false, basladi = false; int kart = 0, sonra = 0, n = 0; akNo = 0; akT = Time.realtimeSinceStartupAsDouble; float t0 = Time.realtimeSinceStartup; string vad = "?";
            while (n++ < 900 && Time.realtimeSinceStartup - t0 < 900)
            {
                if (o.kayip && !M.between) { M.me.x = O - 2.2f; M.me.y = N + 5.6f; M.me.tx = float.NaN; }
                if (!o.kayip && !vurdu && M.s == top && M.icpt != null && top.t >= M.icpt.t - .004f) { vurdu = M.SwipeShot(o.sw); if (!vurdu) { rap.AppendLine(on + ": vuruş kabul edilmedi"); break; } vad = M.sonTip; }
                if (vurdu && !M.between && !M.matchDone) { if (akYerli) { M.op.x = O - 1.7f; M.op.y = N - 3.8f; } else M.op.x = O + (M.s != null && M.s.landPred != null && M.s.landPred.x > O ? -2.2f : 2.2f); if (!akYerli) M.op.y = N - 5.4f; M.op.stun = 1; if (M.icpt != null && M.icpt.who == "op") M.icpt.leave = true; }
                yield return null; if (akYuk) { string yk = root.TekrarAktif ? "tekrar" + (int)(root.TekrarIlerleme * 8) : vurdu ? null : "canli"; if (yk != null && ykG.Add(yk)) yield return YukDene(o.ad + " " + yk + " " + root.TekrarTani); } if (akKor) HzKor(); if (akBoy != null) { string an = vurdu || o.kayip ? AkisAn() : null; if (an == null) HzKor(); else yield return Cek(akBoy + o.ad + "_" + an); } if (!o.kayip && !vurdu && top.t < I.t - .6f) { akT = Time.realtimeSinceStartupAsDouble; continue; }
                if (video) yield return AkisKare(o.ad); AkisSatir(on, M);
                if (o.son) { if (root.ekran == Ekran.Bitti && ++kart > 200) break; }
                else { if (root.TekrarAktif) basladi = true; else if (basladi && ++sonra > 50) break; if (!basladi && M.s != null && M.s != top && n > 500) break; }
            }
            rap.AppendLine(on + " · " + akNo + " kare · vuruş " + vad + " · tekrar " + basladi + " · skor " + M.sc[0] + "–" + M.sc[1] + " · " + (Time.realtimeSinceStartup - t0).ToString("F0") + " sn");
            GameRoot.TekrarZorla = false; SabitDt = HudDt = 0; Time.captureDeltaTime = 0; root.AnaMenu(); Ayar.ilerleme = eski; Ayar.kariyerModu = false; Ayar.kariyerSecim = -1; yield return Bekle(12);
            File.WriteAllText(Path.Combine(dir, "akis.txt"), ak.ToString()); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
        }
        void AkisSatir(string on, Match M)
        {
            double s = Time.realtimeSinceStartupAsDouble; var K = CultureInfo.InvariantCulture; var c = root.cam; var p = c.transform.position; var e = c.transform.eulerAngles; var m = c.projectionMatrix; float govde = 0;
            var me = AK_ME.GetValue(root) as PlayerView; var y = me != null && AK_YAW != null ? AK_YAW.GetValue(me) as Transform : null; if (y != null) { var d = p - y.position; d.y = 0; var f = y.forward; f.y = 0; if (d.sqrMagnitude > .01f && f.sqrMagnitude > .01f) govde = Vector3.SignedAngle(f, d, Vector3.up); }
            var h = root.HudKatman; ak.Append(on).Append(' ').Append(akNo++).Append(' ').Append(((s - akT) * 1000).ToString("F1", K)).Append(' ').Append(AkisSon.ms.ToString("F1", K)).Append(' ').Append(System.GC.CollectionCount(0)).Append(' ').Append(root.ekran).Append(' ').Append(root.ZaferCekimNo).Append(' ')
                .Append(root.TekrarAktif ? root.TekrarTani.Replace(" ", "") : "-").Append(' ').Append(root.Silme.ToString("F2", K));
            foreach (var v in new[] { p.x, p.y, p.z, e.y, e.x, 1 / m[1, 1], m[1, 2], govde, h != null ? h.zaferUst : 0, h != null ? h.zaferAlt : 0, me != null ? me.MacSonuAn : 0 }) ak.Append(' ').Append(v.ToString("F4", K));
            ak.Append('\n'); akT = s;
        }
        static readonly FieldInfo AK_ME = typeof(GameRoot).GetField("me", EF_OZEL);
        IEnumerator AkisKare(string ad)
        {
            yield return new WaitForEndOfFrame(); int W = Screen.width, H = Screen.height; var t = new Texture2D(W, H, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply();
            File.WriteAllBytes(Path.Combine(dir, "ak_" + ad + "_" + akNo.ToString("000") + ".jpg"), t.EncodeToJPG(92)); Destroy(t);
        }
    }
}
