// Vuruş efektleri ağır çekim turu (2026-12-24, yasin: "Vuruş efektleri ışıkları vs bir inceler misin, kalitemize yakışır olmalılar").
// `ekran/kisa-efekt-*` dalı → `-bskip efekt`. Her vuruş türü sabit tohumla sahnelenir, oyunun kendi yolundan vurulur ve oyun kamerasından
// saniyede 60 adımla kare kare yazılır; iki sürüm aynı turu koşunca önce/sonra aynı pozdur.
//  - Adım sabit (SabitDt = captureDeltaTime = 1/60): maç, figür ve parçacıklar aynı saatle akar; yazılım GL'in yavaşlığı görüntüye girmez.
//  - ef_<ad>_NNN.jpg: ekranın kendisi (HUD dahil). p_ ve m_: aynı kare efektsiz ve oyuncu maskesi (yalnız `plaka` denemelerinde);
//    yeni görünüm bunların üstünde Unity açmadan denenir. efekt_meta.txt: kare başına kamera matrisi, topun yeri ve hızı, son temas.
// İş akışı kareleri videoya çevirip siler (unity-ekran.yml).
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class EkranTuru
    {
        public static float HudDt;   // > 0 ise Hud'un saati de sabit adımla akar (flaş ve sayı yazısı gerçek süresinde görünsün)
        const int EF_FX = 30, EF_FIGUR = 29; const BindingFlags EF_OZEL = BindingFlags.Instance | BindingFlags.NonPublic;
        class EfDeneme { public string ad, besle, op; public SwipeInput sw; public int kare = 46; public float yan; public bool sayi, plaka, imza, sicra, yer, file, servis, tekrar, online, geri; }
        static SwipeInput EfSw(float dy, float hiz, float dist, float dx = 0, bool kavis = false) { return new SwipeInput { dx = dx, dy = dy, speed = hiz, dist = dist, R = 40, side = 1, curved = kavis, kavis = kavis ? 1 : 0 }; }
        static readonly EfDeneme[] EF_SALON = {
            new EfDeneme { ad = "servis", servis = true, kare = 40 },
            new EfDeneme { ad = "clear", besle = "ust", sw = EfSw(-150, 1.2f, 24), plaka = true },
            new EfDeneme { ad = "tamorta", besle = "ust", sw = EfSw(-150, 1.2f, 3) },
            new EfDeneme { ad = "drop", besle = "ust", sw = EfSw(-90, .5f, 24) },
            new EfDeneme { ad = "drive", besle = "duz", sw = EfSw(-150, 2.2f, 24), plaka = true },
            new EfDeneme { ad = "file", besle = "file", sw = EfSw(-90, .5f, 24) },
            new EfDeneme { ad = "kill", besle = "yuksek_file", sw = EfSw(-150, 2.2f, 24), sayi = true, kare = 60 },
            new EfDeneme { ad = "blok", besle = "smac", sw = EfSw(60, .8f, 24) },
            new EfDeneme { ad = "uzan", besle = "smac", sw = EfSw(-120, 1.0f, 24), yan = 1.75f },   // kesik halka: top yan tarafta, uzanarak
            new EfDeneme { ad = "smac", besle = "ust", sw = EfSw(-200, 2.3f, 24), sayi = true, plaka = true, kare = 84 },
            new EfDeneme { ad = "sicrama", besle = "ust", sw = EfSw(-200, 2.3f, 3), sayi = true, sicra = true, kare = 84, tekrar = true },
            new EfDeneme { ad = "rakip_smac", op = "smash", plaka = true },
            new EfDeneme { ad = "rakip_clear", op = "clear" },
            new EfDeneme { ad = "rakip_imza", op = "smash", imza = true },
            new EfDeneme { ad = "rakip_sayi", yer = true, plaka = true, kare = 60 },
            new EfDeneme { ad = "fileye", file = true, kare = 40 },
            new EfDeneme { ad = "online_smac", besle = "ust", sw = EfSw(-200, 2.3f, 24), online = true }, new EfDeneme { ad = "online_rakip", op = "paket", online = true } };
        // Solak tur (kisa-efektsol-*): efekt topun temas noktasında, raketin olduğu yanda mı.
        static readonly EfDeneme[] EF_SOLAK = {
            new EfDeneme { ad = "smac", besle = "ust", sw = EfSw(-200, 2.3f, 24), sayi = true, kare = 84 },
            new EfDeneme { ad = "backhand", besle = "duz", sw = EfSw(-150, 2.2f, 24), geri = true },
            new EfDeneme { ad = "sicrama", besle = "ust", sw = EfSw(-200, 2.3f, 3), sayi = true, sicra = true, kare = 84, tekrar = true } };
        static readonly string[] EF_KISA = { "tamorta", "drive", "smac", "rakip_smac", "rakip_sayi" };
        readonly StringBuilder efMeta = new StringBuilder(); int efKare; EfDeneme efD; string efAd;

        IEnumerator EfektTuru(bool solakTur = false)
        {
            yield return Cek("00_ilk_kare"); yield return Boyut(780, 1690);
            Ayar.model = "oyuncak"; Ayar.antrenman = true; Ayar.reduce = false; Ayar.kariyerModu = false; GameRoot.TurTohum = 4242; Ayar.target = 21;
            string saha0 = Ayar.saha, kp0 = Ayar.GORUNUM["kaplama"]; int xp0 = Ayar.gear.eko.xp;
            bool solak0 = Ayar.solak; Ayar.solak = solakTur;
            foreach (var grup in solakTur ? new[] { "solak" } : new string[0])
            {
                bool isin = grup == "isin"; if (isin) { Ayar.gear.eko.xp = 1000000; Ayar.GORUNUM["kaplama"] = "isin_gok"; }
                Ayar.saha = isin || solakTur ? "salon" : grup; root.SahaDegisti(); root.GorunumDegisti(); root.StartMatch(false, false, false); root.GirisAtla(); botAcik = false;
                QualitySettings.antiAliasing = 0; root.cam.allowMSAA = false;   // yazılım GL'de MSAA çözmesi karenin ~%85'i; pencere iki kat boyda, küçültünce kenar yumuşar
                yield return Bekle(60);
                foreach (var d in solakTur ? EF_SOLAK : EF_SALON)
                {
                    if (solakTur) { } else if (isin ? d.ad != "smac" : grup != "salon" && System.Array.IndexOf(EF_KISA, d.ad) < 0) continue;
                    efD = d; efAd = grup + "_" + d.ad; adim = efAd; efKare = 0;
                    yield return EfektVurus(grup == "salon" || solakTur);
                    Time.captureDeltaTime = 0; SabitDt = 0; HudDt = 0; File.WriteAllText(Path.Combine(dir, "efekt_meta.txt"), efMeta.ToString()); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
                }
                root.AnaMenu(); yield return Bekle(10);
            }
            Ayar.saha = saha0; if (!solakTur) { yield return Boyut(390, 845); yield return Bekle(10); yield return DalgaTuru(); } Ayar.solak = solak0; root.GorunumDegisti();
            Ayar.saha = saha0; Ayar.GORUNUM["kaplama"] = kp0; Ayar.gear.eko.xp = xp0; GameRoot.TurTohum = 0;
        }

        // Bütün ekran boylarında üç an (benim smacım, rakibin smacı, topun yere düşüşü), sonra "Hareketi azalt" ve en düşük kalite basamağı.
        // Yalnız seçilen kareler yazılır (efSec; benim vuruşumda ilki vuruş penceresinin halkası): boy_<en>x<boy>_<ad>_kNN.jpg. Klip olmadığı için iş akışı bunları videoya çevirmez.
        static readonly int[][] EF_BOY = { new[] { 320, 568 }, new[] { 375, 667 }, new[] { 375, 812 }, new[] { 390, 844 }, new[] { 393, 852 }, new[] { 402, 874 }, new[] { 430, 932 }, new[] { 440, 956 }, new[] { 744, 1133 }, new[] { 768, 1024 }, new[] { 820, 1180 }, new[] { 1024, 1366 }, new[] { 390, 845 } };
        static readonly string[] EF_BOYAD = { "smac", "uzan", "rakip_smac", "rakip_sayi" };
        int[] efSec;
        IEnumerator EfektBoylari()
        {
            Ayar.kariyerModu = false; Ayar.antrenman = true; root.SahaDegisti(); root.StartMatch(false, false, false); root.GirisAtla(); botAcik = false; yield return Bekle(60);
            var bas = typeof(Kalite).GetProperty("Basamak").GetSetMethod(true); int b0 = Kalite.Basamak; bool r0 = Ayar.reduce;
            for (int i = 0; i < EF_BOY.Length + 2; i++)
            {
                bool azalt = i == EF_BOY.Length, dusuk = i == EF_BOY.Length + 1; if (i < EF_BOY.Length) yield return Boyut(EF_BOY[i][0], EF_BOY[i][1]); else yield return Boyut(780, 1690);
                Ayar.reduce = azalt; string on = azalt ? "azalt_" : dusuk ? "dusuk_" : "boy_" + EF_BOY[i][0] + "x" + EF_BOY[i][1] + "_";
                foreach (var d in EF_SALON)
                {
                    if (System.Array.IndexOf(EF_BOYAD, d.ad) < 0) continue; if (dusuk) bas.Invoke(null, new object[] { 0 });
                    bool yer = d.yer; efSec = yer ? new[] { 13, 30 } : d.op != null ? new[] { 11, 14 } : new[] { 4, 14, 18, 21 }; efD = new EfDeneme { yan = d.yan, ad = d.ad, besle = d.besle, op = d.op, sw = d.sw, yer = d.yer, kare = efSec[efSec.Length - 1] + 1 };
                    efAd = on + d.ad; adim = efAd; efKare = 0; yield return EfektVurus(false); rap.AppendLine(efAd + " · dörtgen " + root.fx.Dortgen + " · basamak " + Kalite.Basamak);
                }
                efSec = null; Time.captureDeltaTime = 0; SabitDt = 0; HudDt = 0; File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            bas.Invoke(null, new object[] { b0 }); Ayar.reduce = r0; root.AnaMenu(); yield return Boyut(390, 845); yield return Bekle(10);
        }

        static void EfUcur(Match M, string kim, string tur, float hx, float hy, float hz, float tx, float ty, bool aci, float v)
        {
            float vx, vy, vz; Shuttle.Aim(hx, hy, hz, tx, ty, aci, v, out vx, out vy, out vz);
            typeof(Match).GetMethod("StartFlight", EF_OZEL).Invoke(M, new object[] { kim, vx, vy, vz, hx, hy, hz, false, tur, false, "good", false });
        }
        static void EfKatman(Transform t, int k) { foreach (var c in t.GetComponentsInChildren<Transform>(true)) c.gameObject.layer = k; }

        IEnumerator EfektVurus(bool tam)
        {
            var M = root.match; var d = efD; if (M == null) { rap.AppendLine(efAd + ": maç yok"); yield break; }
            float N = Court.NET, O = Court.MID; Random.InitState(7); SabitDt = HudDt = Time.captureDeltaTime = 1f / 60;
            // önceki sayının yazıları, izleri ve sayı arası bitsin
            M.s = null; M.icpt = null; M.between = false; M.matchDone = false; M.sc[0] = 3; M.sc[1] = 2; M.wait = 999; M.freeze = 0; root.fx.Temizle(); yield return Bekle(75);
            M.s = null; M.between = false; M.wait = 999; M.energy = d.sicra ? 1 : .2f; M.me.nefes = M.op.nefes = 1; M.me.stun = M.op.stun = 0; M.flow = false;
            M.me.x = O; M.me.y = N + 3.4f; M.op.x = O; M.op.y = N - 3.4f; M.me.tx = float.NaN; M.me.vx = M.me.vy = 0; M.events.Clear(); yield return Bekle(12);
            M.uzak = d.online ? new UzakBag { gecikme = .08f } : null;   // online maç: rakibin vuruşu gerçek paketten (yaz, oku, aynala) gelir
            var rk = Rakip(); bool paketGitti = false; int ben0 = M.me.tmN, op0 = M.op.tmN; bool vurdu = false; float basla = 0; Shuttle top = null;
            if (d.servis) { M.server = "me"; M.wait = 0; typeof(Match).GetMethod("SetupServe", EF_OZEL).Invoke(M, null); yield return Bekle(20); vurdu = M.SwipeServe(0, -60, .6f); basla = 0; if (!vurdu) rap.AppendLine(efAd + ": servis olmadı"); }
            else if (d.besle != null)
            {
                switch (d.besle)
                {
                    case "ust": EfUcur(M, "op", "clear", O + .3f, N - 5.2f, 2.3f, O + .35f, N + 5.2f, true, .95f); break;
                    case "duz": EfUcur(M, "op", "drive", O, N - 3.8f, 1.75f, O + .4f, N + 5.6f, false, 38); break;   // 21 m/sn top havalanıp tepeden geliyordu (r1011: drive yerine smaç vuruldu)
                    case "file": EfUcur(M, "op", "drop", O + .2f, N - 1.3f, .95f, O + .45f, N + .85f, true, 1.15f); break;
                    case "yuksek_file": EfUcur(M, "op", "drop", O, N - 1.8f, .9f, O + .3f, N + 1.6f, true, 1.25f); break;
                    default: EfUcur(M, "op", "smash", O, N - 4.4f, 2.6f, O + .3f, N + 4.4f, false, 50); break;
                }
                ben0 = M.me.tmN; var I = M.icpt; if (I == null || I.who != "me") { rap.AppendLine(efAd + ": oyuncunun planı yok"); yield break; }
                M.me.x = I.x - (d.geri ? -.62f : .45f) * M.me.el; M.me.y = I.y + (I.overhead ? .15f : .35f); basla = I.t - .1f; if (d.yan > 0) { M.me.x = I.x - d.yan * M.me.el; M.me.y = I.y; }
            }
            else if (d.op == "paket")
            {
                EfUcur(M, "me", "clear", O, N + 4.6f, 1.2f, O - .3f, N - 5.0f, true, .95f); op0 = M.op.tmN; M.op.x = O + .1f; M.op.y = N - 4.6f; basla = M.s.landPred != null ? M.s.landPred.t - .55f : .7f;
            }
            else if (d.op != null)
            {
                EfUcur(M, "me", "clear", O, N + 4.6f, 1.2f, O - .3f, N - 5.0f, true, .95f); op0 = M.op.tmN; var I = M.icpt;
                if (I == null || I.who != "op") { rap.AppendLine(efAd + ": rakibin planı yok"); yield break; }
                I.opType = d.op; I.imza = null; I.kill = false; I.leave = false; M.op.x = I.x + .45f; M.op.y = I.y - .15f; basla = I.t - (d.imza ? .5f : .1f); if (d.imza && rk != null) rk.TestImza = "yildirim";
            }
            else if (d.yer) { M.me.x = O - 2.2f; M.me.y = N + 5.6f; EfUcur(M, "op", "smash", O, N - 4f, 2.6f, O + .9f, N + 3.4f, false, 46); basla = M.s.landPred != null ? M.s.landPred.t - .12f : .3f; }
            else if (d.file) { M.me.x = O - .3f; M.me.y = N + 3.2f; typeof(Match).GetMethod("StartFlight", EF_OZEL).Invoke(M, new object[] { "me", 0f, -20f, .6f, O, N + 2.9f, 1.15f, false, "drive", false, "good", false }); basla = 0; vurdu = true; }
            top = M.s; int n = 0, bekle = 0; float t0 = Time.realtimeSinceStartup; bool plaka = d.plaka && tam; GameRoot.TekrarZorla = d.tekrar && tam;
            if (plaka) foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem) EfKatman(pv.transform, EF_FIGUR);
            while (n < d.kare && ++bekle < 400 && Time.realtimeSinceStartup - t0 < 420)
            {
                if (!vurdu && d.besle != null && M.s == top && M.icpt != null && top.t >= M.icpt.t - .004f)
                {
                    vurdu = M.SwipeShot(d.sw); if (!vurdu) { Reach R; rap.AppendLine(efAd + ": vuruş kabul edilmedi · erişim " + M.ReachInfo(out R) + " z " + top.z.ToString("F2")); break; }
                    rap.AppendLine(efAd + ": " + M.sonTip + " · " + M.sonQ + " · z " + M.me.tmZ.ToString("F2") + " · klip " + M.me.clip + " · el " + M.me.el);
                }
                if (d.op == "paket" && !paketGitti && M.s == top && top.y < N - 3.8f && top.z < 2.8f)
                {
                    float pvx, pvy, pvz; Shuttle.Aim(top.x, top.y, top.z, O + .3f, N + 4.4f, false, 50, out pvx, out pvy, out pvz); paketGitti = true;
                    M.uzak.Al(new UzakPaket { tur = PaketTur.Vurus, sira = M.rally + 1, hx = Court.CW - top.x, hy = Court.L - top.y, hz = top.z, vx = -pvx, vy = -pvy, vz = pvz, tip = "smash", vurus = "smash", q = "good" }.Yaz());
                }
                if (d.op != null && M.op.tmN != op0 && !vurdu) { vurdu = true; if (rk != null) rk.TestImza = null; rap.AppendLine(efAd + ": " + (M.s != null ? M.s.type : "-") + " · z " + M.op.tmZ.ToString("F2") + " · klip " + M.op.clip); }
                if (d.sayi && vurdu) { M.op.x = O + (M.s != null && M.s.landPred != null && M.s.landPred.x > O ? -2.2f : 2.2f); M.op.y = N - 5.4f; M.op.stun = 1; if (M.icpt != null && M.icpt.who == "op") M.icpt.leave = true; }
                if (d.yer && !M.between) { M.me.x = O - 2.2f; M.me.y = N + 5.6f; M.me.tx = float.NaN; }
                if (d.yan > 0 && !vurdu && M.icpt != null) { M.me.x = M.icpt.x - d.yan * M.me.el; M.me.y = M.icpt.y; M.me.tx = float.NaN; }
                yield return null;
                if (M.s != null && M.s == top && top.t < basla) continue;
                n++; yield return EfektKare(M, plaka);
            }
            M.uzak = null; if (d.op == "paket") rap.AppendLine(efAd + ": paket " + (paketGitti ? "gitti" : "GİTMEDİ") + " · vuruş " + (vurdu ? "uygulandı" : "UYGULANMADI"));
            if (rk != null) rk.TestImza = null; if (plaka) foreach (var pv in FindObjectsByType<PlayerView>(FindObjectsSortMode.None)) if (!pv.hakem) EfKatman(pv.transform, 0);
            rap.AppendLine(efAd + " · " + n + " kare · " + (Time.realtimeSinceStartup - t0).ToString("F0") + " sn");
            if (d.tekrar && tam)
            {   // aynı vuruşun anlık tekrarı
                string ad0 = efAd; efAd = ad0 + "_tekrar"; efKare = 0; SabitDt = HudDt = Time.captureDeltaTime = 1f / 30; int b = 0; while (!root.TekrarAktif && b++ < 240) yield return null;
                while (root.TekrarAktif && efKare < 110) { yield return null; yield return EfektKare(M, false); }
                rap.AppendLine(efAd + " · " + efKare + " kare · neden " + root.TekrarNeden); GameRoot.TekrarZorla = false; efAd = ad0;
            }
        }

        IEnumerator EfektKare(Match M, bool plaka)
        {
            yield return new WaitForEndOfFrame(); if (efSec != null && System.Array.IndexOf(efSec, efKare) < 0) { efKare++; yield break; }   // bekleme atlanınca adım iki kareye çıkıyordu (r1029)
            string no = efSec != null ? "_k" + efKare.ToString("00") + ".jpg" : "_" + efKare.ToString("000") + ".jpg"; var c = root.cam; int W = Screen.width, H = Screen.height;
            var t = new Texture2D(W, H, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); File.WriteAllBytes(Path.Combine(dir, "ef_" + efAd + no), t.EncodeToJPG(93));
            var m = c.projectionMatrix * c.worldToCameraMatrix; var K = CultureInfo.InvariantCulture; var sb = efMeta; sb.Append(efAd).Append(' ').Append(efKare);
            for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) sb.Append(' ').Append(m[i, j].ToString("G7", K));
            var s = M.s; var tp = root.shuttle.BodyPos; var hz = s != null ? new Vector3(s.vx, s.vz, -s.vy) : Vector3.zero;
            foreach (var v in new[] { tp, hz, Kit.W(M.me.tmX, M.me.tmY, M.me.tmZ), Kit.W(M.op.tmX, M.op.tmY, M.op.tmZ), Kit.W(M.me.x, M.me.y, 0), Kit.W(M.op.x, M.op.y, 0) }) sb.Append(' ').Append(v.x.ToString("F4", K)).Append(' ').Append(v.y.ToString("F4", K)).Append(' ').Append(v.z.ToString("F4", K));
            sb.Append(' ').Append(M.me.tmN).Append(' ').Append(M.op.tmN).Append(' ').Append(s != null && s.dead ? 1 : 0).Append(' ').Append(M.freeze.ToString("F3", K)).Append('\n');
            if (plaka)
            {
                EfKatman(root.fx.transform, EF_FX); int mask0 = c.cullingMask; c.cullingMask = mask0 & ~(1 << EF_FX); var A = Ciz(c, W, H); c.cullingMask = mask0 & ~(1 << EF_FX) & ~(1 << EF_FIGUR); var B = Ciz(c, W, H); c.cullingMask = mask0;
                t.SetPixels32(A); t.Apply(); File.WriteAllBytes(Path.Combine(dir, "p_" + efAd + no), t.EncodeToJPG(93));
                for (int i = 0; i < A.Length; i++) { byte v = (byte)(Mathf.Abs(A[i].r - B[i].r) + Mathf.Abs(A[i].g - B[i].g) + Mathf.Abs(A[i].b - B[i].b) > 30 ? 255 : 0); A[i] = new Color32(v, v, v, 255); }
                t.SetPixels32(A); t.Apply(); File.WriteAllBytes(Path.Combine(dir, "m_" + efAd + no), t.EncodeToJPG(93));
            }
            Destroy(t); efKare++;
        }
    }
}
