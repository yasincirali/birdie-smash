// Tanıtım videosu kayıtları (2026-12-18, yasin: "videoları çekmek istiyorum ama zamanım yok; bulutta oyunu açtırıp videoyu
// kendisi alsın. İlk önceliğim güzel gözüken videolar"). Ekran turunun "video" kipi: `-bsekran <klasör> -bskip video`.
// Yalnız bu bayrakla açılır (EkranTuru.Boot); normal oyunda hiçbir şey değişmez.
//
// Neden kare kare: CI'da GPU yok (xvfb + Mesa yazılım GL), oyun saniyede birkaç kare çizer. Time.captureFramerate oyun saatini
// her kareye sabit 1/fps ilerletir; ne kadar yavaş çizilirse çizilsin kayıt akıcı (30 fps) ve gerçek hızda çıkar. Her kare
// arka tampondan okunup JPEG olarak yazılır, ses AudioRenderer ile aynı kare saatinde alınır (WAV). MP4'e unity-video.yml
// içindeki ffmpeg çevirir.
//
// Sahneler 18 Ara çekim planının K kodlarıdır (birdie/video/kurgu/plan.json). Maç sahnelerinde oyuncuyu bot oynar; oyun
// kuralları değişmez. Aranan an (patron imzası, Akış eşiği) gelene kadar maç çizilmeden ileri sarılır (MagazaTuru.IleriSar),
// sonra kayıt başlar. Sayı kazanma sahnelerinde (sevinç, maç sayısı) sayıyı rakip alırsa o deneme silinir ve yeniden denenir:
// görüntüdeki her an oyunun kendi akışıdır. olaylar.txt her klipte vuruş, Akış, Okudun ve sayı anlarının saniyesini yazar;
// kurguda başlangıç saniyesi oradan seçilir.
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
        int VW = 1080, VH = 1920;   // -bsvboy 886x1920 (App Store önizleme boyu) ya da 1080x1920 (sosyal; fragman bundan sığdırılır)
        int vFps = 30; string vDir, vDil = "tr"; Texture2D vTex; readonly StringBuilder vOlay = new StringBuilder();
        float vDuvar = 3000;   // klip başına gerçek zaman sınırı (sn): yazılım GL'de çok yavaşsa iş sınırını aşmasın
        float vSmacT = -1; bool vSmac, vSesVar; float vServisBekle, vErisim; int vTemasOnce = -1; List<float> vSes; int vKanal = 2;

        IEnumerator VideoTuru()
        {
            var a = System.Environment.GetCommandLineArgs();
            string sadece = null;
            for (int i = 0; i < a.Length - 1; i++)
            {
                if (a[i] == "-bsvdil") vDil = a[i + 1];
                if (a[i] == "-bsvfps") int.TryParse(a[i + 1], out vFps);
                if (a[i] == "-bsvsadece") sadece = "," + a[i + 1] + ",";
                if (a[i] == "-bsvboy") { var p = a[i + 1].Split('x'); if (p.Length == 2) { int.TryParse(p[0], out VW); int.TryParse(p[1], out VH); } }
            }
            vFps = Mathf.Clamp(vFps, 24, 60);
            vDir = Path.Combine(dir, "video_" + vDil + "_" + VW + "x" + VH); Directory.CreateDirectory(vDir);
            Ayar.dil = vDil; Ayar.wins = Mathf.Max(Ayar.wins, 5); Ayar.kosIpucu = true; Ayar.fps = false; Ayar.easy = true; Ayar.reduce = false;
            Ayar.antrenman = true; Ayar.model = "oyuncak"; Ayar.kamera = "yayin"; root.ModelDegisti(); root.KameraDegisti();
            Ayar.target = 21;   // r2: ekran turunun 5 sayısıyla 9-7 kurulan ralli ve 5-4 sevinç sayıları maçı bitiriyordu (zafer ekranı)
            // Telefon kaydına benzesin: güvenli alan taklidi (6,9" 62/34 pt'nin 1080 genişliğe ölçeği).
            Guvenli.test = true; Guvenli.ust = 152; Guvenli.alt = 83; Guvenli.sol = 0; Guvenli.sag = 0;
            yield return Boyut(VW, VH);
            rap.AppendLine("video: dil " + vDil + " · " + vFps + " fps · pencere " + Screen.width + "x" + Screen.height + " · ses " + AudioSettings.outputSampleRate + " Hz " + AudioSettings.speakerMode);
            vTex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            if (root.ui != null) root.ui.Kirlet();
            // Isınma: kortlar ve modeller bir kez yüklensin (r384 dersi: ilk kare yükleme ekranı olabiliyor).
            Ayar.saha = "turnuva"; root.SahaDegisti(); root.StartMatch(false, false, false); botAcik = false;
            yield return new WaitForSecondsRealtime(20); root.AnaMenu(); yield return Bekle(10);

            System.Func<string, bool> Sec = k => sadece == null || sadece.Contains("," + k + ",");
            if (Sec("K20")) yield return VSes("K20_ses", 8, 3, 21);
            if (Sec("K21")) yield return VSes("K21_ses", 5, 5, 34);
            if (Sec("K13")) yield return VLogo("K13_logo");
            if (Sec("K02")) yield return VRalli("K01_K02_turnuva_ralli", "turnuva", 16, true);
            if (Sec("K03")) yield return VAkis("K03_akis");
            if (Sec("K04")) yield return VImza("K04_imza");
            if (Sec("K05")) yield return VRalli("K05_kulup_ralli", "kulup", 7, false);
            if (Sec("K06")) yield return VRalli("K06_sokak_ralli", "sokak", 7, false);
            if (Sec("K07")) yield return VKariyer("K07_kariyer");
            if (Sec("K08")) yield return VOnline("K08_online");
            if (Sec("K09")) yield return VKazak("K09_kazak");
            // r3: maç içi sayıda sevinç oynamıyor, yalnız maçı bitiren sayıda (zafer kamerası seyircinin arkasından geçiyor).
            // K10–K12 artık Dolap › Sevinç vitrininde kazakla; maç sonu hâlleri K10M–K12M.
            if (Sec("K10")) yield return VVitrinSevinc("K10_can_salla", "can_salla");
            if (Sec("K11")) yield return VVitrinSevinc("K11_kar_topu", "kar_topu");
            if (Sec("K12")) yield return VVitrinSevinc("K12_havai_fisek", "fisek");
            if (Sec("K10M")) yield return VSayi("K10M_can_salla_mac", "can_salla", true);
            if (Sec("K11M")) yield return VSayi("K11M_kar_topu_mac", "kar_topu", true);
            if (Sec("K12M")) yield return VSayi("K12M_havai_fisek_mac", "fisek", true);
            if (Sec("K14")) yield return VSayi("K14_mac_sayisi", null, true);
            File.WriteAllText(Path.Combine(vDir, "olaylar.txt"), vOlay.ToString());
            Guvenli.test = false;
        }

        // ---- kayıt çekirdeği ----
        // Her kare sonunda: (önce) sahnenin kare işi, kare okunur. bitir(t) true dönünce ya da enCok sn'de durur.
        IEnumerator Kaydet(string ad, float enCok, System.Func<float, bool> bitir, System.Action<float> her)
        {
            string d = Path.Combine(vDir, ad); if (Directory.Exists(d)) Directory.Delete(d, true); Directory.CreateDirectory(d);
            adim = "video " + ad; Debug.Log("EkranTuru video → " + ad);
            Time.captureFramerate = vFps; SesBasla();
            int n = 0; float t = 0, w0 = Time.realtimeSinceStartup; vTemasOnce = -1;
            var M0 = root.match; int sc0 = M0 != null ? M0.sc[0] : 0, sc1 = M0 != null ? M0.sc[1] : 0, ok0 = M0 != null ? M0.okudun : 0; bool akis0 = M0 != null && M0.flow;
            yield return new WaitForEndOfFrame();
            while (t < enCok)
            {
                if (her != null) her(t);
                yield return new WaitForEndOfFrame();
                vTex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); vTex.Apply(false);
                File.WriteAllBytes(Path.Combine(d, n.ToString("00000") + ".jpg"), vTex.EncodeToJPG(88));
                SesKare(); n++; t = n / (float)vFps;
                if (n == 5 || n == 60) rap.AppendLine("video " + ad + " kare " + n + " · deltaTime " + Time.deltaTime.ToString("F4") + " · unscaled " + Time.unscaledDeltaTime.ToString("F4") + " (beklenen " + (1f / vFps).ToString("F4") + ")");
                var M = root.match;
                if (M != null && root.ekran == Ekran.Oyun)
                {
                    string ts = t.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
                    if (M.sonTip != null && M.rally != vTemasOnce) { vTemasOnce = M.rally; }
                    if (M.flow && !akis0) { akis0 = true; vOlay.AppendLine(ad + " " + ts + " AKIS"); }
                    if (M.okudun != ok0) { ok0 = M.okudun; vOlay.AppendLine(ad + " " + ts + " OKUDUN"); }
                    if (vSmac) { vSmac = false; vSmacT = t; vOlay.AppendLine(ad + " " + ts + " SMAC ralli " + M.rally); }
                    if (M.sc[0] != sc0) { sc0 = M.sc[0]; vOlay.AppendLine(ad + " " + ts + " SAYI_BEN " + M.sc[0] + "-" + M.sc[1]); }
                    if (M.sc[1] != sc1) { sc1 = M.sc[1]; vOlay.AppendLine(ad + " " + ts + " SAYI_RAKIP " + M.sc[0] + "-" + M.sc[1]); }
                }
                if (bitir != null && bitir(t)) break;
                if (Time.realtimeSinceStartup - w0 > vDuvar) { rap.AppendLine("video " + ad + " · GERÇEK ZAMAN SINIRI " + vDuvar + " sn"); break; }
            }
            Time.captureFramerate = 0; SesBitir(Path.Combine(d, "ses.wav"));
            float gz = Time.realtimeSinceStartup - w0;
            rap.AppendLine("video " + ad + " · " + n + " kare (" + t.ToString("F1") + " sn) · gerçek " + gz.ToString("F0") + " sn (" + (gz / Mathf.Max(1, n)).ToString("F2") + " sn/kare) · ses " + (vSesVar ? "var" : "yok"));
            File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            File.WriteAllText(Path.Combine(vDir, "olaylar.txt"), vOlay.ToString());
        }
        void KlipSil(string ad) { string d = Path.Combine(vDir, ad); if (Directory.Exists(d)) Directory.Delete(d, true); }

        // Ses: AudioRenderer kare saatine bağlı örnek sayısını verir. Linux oyuncusunda ses aygıtı yoksa (CI'da pulseaudio boş
        // çıkış açılır) Start false döner; o zaman klip sessizdir, rapor söyler.
        void SesBasla()
        {
            vSes = null; vSesVar = false;
            try { vKanal = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2; if (AudioRenderer.Start()) { vSes = new List<float>(48000 * 2 * 20); vSesVar = true; } }
            catch (System.Exception e) { rap.AppendLine("video ses başlamadı: " + e.Message); }
        }
        // Render NativeArray<float> ister; derleme kapısının taslağında NativeArray üyesiz olduğundan (Taslak.cs) yansıma ile
        // çağrılır. Linux oyuncusu Mono: yansıma serbest. Bir şey tutmazsa klip sessiz kalır (kurgu müziği zaten ayrı).
        System.Reflection.MethodInfo vRender, vToArr, vDisp; System.Type vNa;
        void SesKare()
        {
            if (!vSesVar) return;
            try
            {
                int n = AudioRenderer.GetSampleCountForCaptureFrame(); if (n <= 0) return;
                if (vNa == null)
                {
                    vNa = typeof(Vector3).Assembly.GetType("Unity.Collections.NativeArray`1").MakeGenericType(typeof(float));
                    vRender = typeof(AudioRenderer).GetMethod("Render"); vToArr = vNa.GetMethod("ToArray", System.Type.EmptyTypes); vDisp = vNa.GetMethod("Dispose", System.Type.EmptyTypes);
                }
                var alloc = System.Enum.ToObject(typeof(Vector3).Assembly.GetType("Unity.Collections.Allocator"), 2);   // Allocator.Temp
                var buf = System.Activator.CreateInstance(vNa, n * vKanal, alloc, System.Enum.ToObject(typeof(Vector3).Assembly.GetType("Unity.Collections.NativeArrayOptions"), 1));
                if ((bool)vRender.Invoke(null, new[] { buf })) vSes.AddRange((float[])vToArr.Invoke(buf, null));
                vDisp.Invoke(buf, null);
            }
            catch (System.Exception e) { vSesVar = false; rap.AppendLine("video ses kesildi: " + (e.InnerException ?? e)); }
        }
        void SesBitir(string yol)
        {
            if (!vSesVar) return;
            try { AudioRenderer.Stop(); } catch { }
            if (vSes == null || vSes.Count == 0) { vSesVar = false; return; }
            int sr = AudioSettings.outputSampleRate, ns = vSes.Count;
            using (var f = new BinaryWriter(File.Create(yol)))
            {
                f.Write(Encoding.ASCII.GetBytes("RIFF")); f.Write(36 + ns * 2); f.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                f.Write(16); f.Write((short)1); f.Write((short)vKanal); f.Write(sr); f.Write(sr * vKanal * 2); f.Write((short)(vKanal * 2)); f.Write((short)16);
                f.Write(Encoding.ASCII.GetBytes("data")); f.Write(ns * 2);
                for (int i = 0; i < ns; i++) f.Write((short)Mathf.Clamp(Mathf.RoundToInt(vSes[i] * 32767f), -32768, 32767));
            }
            vSes = null;
        }

        // ---- video botu ----
        // Oyuncunun yerine kaydırır: topa yetişince kısa bir gecikmeyle (gözle görülen hazırlık) vurur; vuruşlar clear, drop,
        // drive ve kavisli slice karışık. smacla: rakipten baş üstü top gelince enerji dolu sıçrayarak smaç. Patronun duvar blok
        // duruşu görünürken smaç yerine drop (imzanın cevabı; Core/Imza.cs). dist 4 / R 40 = tam orta isabet (Match cq < .4).
        void VBot(bool smacla, bool cesit = true)
        {
            var M = root.match; if (M == null || root.ekran != Ekran.Oyun || root.paused) return;
            float dt = 1f / vFps;
            if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null)
            {
                vServisBekle += dt; if (vServisBekle < .7f) return; vServisBekle = 0;
                double u = rng.NextDouble();
                if (u < .5) M.SwipeServe((float)(rng.NextDouble() * 40 - 20), -70, 1.6f); else M.SwipeServe((float)(rng.NextDouble() * 60 - 30), -60, .6f);
                return;
            }
            Reach R; if (M.s == null || M.s.from != "op" || !M.ReachInfo(out R)) { vErisim = 0; return; }
            vErisim += dt; if (vErisim < .1f + (float)rng.NextDouble() * .08f) return;
            bool duvar = M.op.imzaT > 0 && M.op.imzaId == "duvarblok";
            if (duvar) { M.SwipeShot(new SwipeInput { dx = 0, dy = -150, speed = .5f, R = 40, dist = 4, side = 1 }); vErisim = 0; return; }
            if (smacla && R.over && Mathf.Abs(M.me.y - Court.NET) > 3 && M.rally >= 5) { M.energy = 1; M.SwipeShot(new SwipeInput { dx = 20, dy = -230, speed = 2.4f, R = 40, dist = 4, side = 1 }); vErisim = 0; vSmac = true; return; }
            if (smacla) M.energy = Mathf.Min(M.energy, .9f);
            double k = rng.NextDouble(); var sw = new SwipeInput { R = 40, dist = 4, side = rng.NextDouble() < .5 ? -1 : 1 };
            if (!cesit || k < .45) { sw.dx = (float)(rng.NextDouble() * 120 - 60); sw.dy = -(float)(170 + rng.NextDouble() * 60); sw.speed = 1.2f; }        // clear
            else if (k < .7) { sw.dx = (float)(rng.NextDouble() * 80 - 40); sw.dy = -(float)(110 + rng.NextDouble() * 40); sw.speed = .5f; }        // drop
            else if (k < .85) { sw.dx = (float)(rng.NextDouble() * 160 - 80); sw.dy = -(float)(140 + rng.NextDouble() * 40); sw.speed = 1.8f; }     // drive
            else { sw.dx = (float)(rng.NextDouble() * 80 - 40); sw.dy = -(float)(120 + rng.NextDouble() * 40); sw.speed = .6f; sw.curved = true; sw.kavis = rng.NextDouble() < .5 ? -1 : 1; }   // slice
            M.SwipeShot(sw); vErisim = 0;
        }

        // Maçı bot oynatıp çizmeden ileri sarar (MagazaTuru.IleriSar'ın video botlu hâli; servis ve vuruşlar 1/60 adımla).
        IEnumerator VSar(System.Func<Match, bool> dur, float enCok, bool smacla = false)
        {
            var M = root.match; root.rakipKartT = 0; root.GirisAtla(); float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < enCok)
            {
                for (int i = 0; i < 30; i++) { if (M.over || dur(M)) yield break; BotAdim(M, smacla); M.Update(1f / 60f); M.events.Clear(); }
                yield return null;
            }
        }
        void MacKur(string saha)
        {
            Ayar.kariyerModu = false; Ayar.kariyerSecim = -1; Ayar.saha = saha; root.SahaDegisti();
            root.StartMatch(false, false, false); botAcik = false; root.rakipKartT = 0; root.GirisAtla();
        }

        // ---- sahneler ----
        // K13: soğuk açılış perdesi (Hud.PerdeKare açılış evresi), 1,4 sn akış + 1 sn bekleme.
        IEnumerator VLogo(string ad)
        {
            var hud = root.HudKatman; if (hud == null) yield break;
            yield return Kaydet(ad, 2.6f, null, t => { if (t < 1.4f) hud.PerdeKare(true, 2, t); else hud.PerdeKare(true, 2, 1.4f, true); });
            hud.PerdeBirak(); yield return Bekle(10);
        }

        // K01/K02, K05, K06: ralli. Servisten başlar, sayı bitince 1,5 sn sonra ya da süre dolunca durur.
        IEnumerator VRalli(string ad, string saha, float sure, bool smacla)
        {
            root.AnaMenu(); yield return Bekle(10); MacKur(saha); var M = root.match;
            if (smacla) { M.sc[0] = 9; M.sc[1] = 7; }
            yield return Bekle(30);
            float bitti = -1; int top0 = M.sc[0] + M.sc[1]; vSmacT = -1; vSmac = false;
            // r5: smaçlı ralli (K01/K02) smaç gelene kadar sürer (en çok 40 sn), smaçtan 2,5 sn sonra durur; smaçsız biterse yine süreye bakar.
            if (smacla) { yield return Kaydet(ad, 40, t => vSmacT > 0 && t > vSmacT + 2.5f && t > 6, t => VBot(true)); rap.AppendLine("video " + ad + " · smaç " + (vSmacT > 0 ? vSmacT.ToString("F2") + " sn" : "YOK")); yield break; }
            yield return Kaydet(ad, sure, t => { if (bitti < 0 && M.sc[0] + M.sc[1] != top0 && t > sure * .5f) bitti = t; return bitti > 0 && t > bitti + 1.5f; }, t => VBot(smacla));
        }

        // K20, K21 (2026-12-27): ses karşılaştırması. Aynı tohumla kurulan maç, sırayla bütün vuruş türleri (clear, drop, drive, smaç, kesik,
        // sıçrayarak smaç), arada iyi ve sıyırma isabet; sayılar, file, yer ve seyirci de duyulur. olaylar.txt'ye her vuruşun türü yazılır.
        int vSira, vNo;
        void VSesBot()
        {
            var M = root.match; if (M == null || root.ekran != Ekran.Oyun || root.paused) return; float dt = 1f / vFps;
            if (M.s == null && M.server == "me" && M.wait <= 0 && !M.between && M.svPending == null) { vServisBekle += dt; if (vServisBekle < .7f) return; vServisBekle = 0; M.SwipeServe(-15 + vSira % 3 * 15, -70, vSira % 2 == 0 ? 1.6f : .6f); return; }
            Reach R; if (M.s == null || M.s.from != "op" || !M.ReachInfo(out R)) { vErisim = 0; return; }
            vErisim += dt; root.sfx.Ugultu(true, vErisim > .05f ? 1.6f : 0); if (vErisim < .16f) return; vErisim = 0; root.sfx.Ugultu(false, 0);   // parmağın kaydırma sesi de duyulsun
            var sw = new SwipeInput { R = 40, dist = vSira % 7 == 5 ? 46 : vSira % 3 == 1 ? 24 : 4, side = vSira % 2 == 0 ? 1 : -1, dx = -60 + vSira * 47 % 120 };
            switch (vSira++ % 6)
            {
                case 0: sw.dy = -210; sw.speed = 1.2f; break;                                        // clear
                case 1: sw.dy = -130; sw.speed = .5f; break;                                         // drop
                case 2: sw.dy = -215; sw.speed = 1.3f; break;
                case 3: sw.dy = -160; sw.speed = 1.8f; M.energy = Mathf.Min(M.energy, .9f); break;   // üstten gelirse smaç, yoksa drive
                case 4: sw.dy = -220; sw.speed = 1.2f; break;
                default: sw.dy = -230; sw.speed = 2.4f; sw.dist = 4; M.energy = 1; break;            // üstten gelirse sıçrayarak smaç
            }
            M.SwipeShot(sw);
        }
        IEnumerator VSes(string ad, int ben, int rakip, int tohum)
        {
            root.AnaMenu(); yield return Bekle(10); GameRoot.TurTohum = tohum; MacKur("turnuva"); var M = root.match; M.sc[0] = ben; M.sc[1] = rakip; vSira = 0; yield return Bekle(20); vNo = M.vurusNo;
            foreach (var a in Sfx.KAYIT_ADLARI) for (int i = 0; i <= 8; i++) { var c = Resources.Load<AudioClip>("ses/" + a + (i == 0 ? "" : "_" + i)); if (c != null) rap.AppendLine("klip " + c.name + " " + (c.length * 1000).ToString("0") + " ms " + c.frequency + " Hz " + c.channels + "k " + c.loadType + " " + c.loadState); }
            yield return Kaydet(ad, 48, null, t =>
            {
                VSesBot(); if (M.vurusNo != vNo) { vNo = M.vurusNo; vOlay.AppendLine(ad + " " + t.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + " VURUS " + M.sonTip + " " + M.sonQ + (M.sonSlice ? " kesik" : "")); }
            });
        }

        // K03: Akış'a geçiş. Üç tam orta vuruş üst üste gelene kadar ileri sarılır, sonra dördüncüsü (AKIŞ) kayıtta; 4 sn devam.
        IEnumerator VAkis(string ad)
        {
            root.AnaMenu(); yield return Bekle(10); MacKur("turnuva"); var M = root.match; yield return Bekle(30);
            yield return VSar(m => m.pstreak >= GS_Akis() - 1 && m.s != null && m.s.from == "me" && !m.flow, 90);
            float ak = -1;
            yield return Kaydet(ad, 8, t => { if (ak < 0 && M.flow) ak = t; return ak > 0 && t > ak + 4; }, t => VBot(false));
            rap.AppendLine("video " + ad + " · akış " + (ak > 0 ? "VAR " + ak.ToString("F2") + " sn" : "YOK"));
        }
        int GS_Akis() { return Mathf.Max(2, Mathf.RoundToInt(Ayar.GS.akis)); }

        // K04: patron imzası ve "Okudun!". Tur 1 finali (Rocco, duvar blok); duruş görününce bot smaç yerine drop atar.
        // Her deneme bir sayının servisinden kaydedilir (duruşun öncesi de görünsün); sayı Okudun'suz biterse deneme silinir.
        IEnumerator VImza(string ad)
        {
            root.AnaMenu(); yield return Bekle(10);
            var eski = Ayar.ilerleme; var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = 1; Ayar.ilerleme = q;
            bool km = Ayar.kariyerModu; Ayar.kariyerModu = true; Ayar.kariyerSecim = KariyerVeri.Global(0, 5);
            root.StartMatch(false, false, false); botAcik = false; var M = root.match; M.sc[0] = 4; M.sc[1] = 3; root.rakipKartT = 0; root.GirisAtla(); yield return Bekle(30);
            rap.AppendLine("video " + ad + " · rakip " + (M.stil != null ? M.stil.id + " patron " + M.stil.patron + " imza " + M.stil.imza : "stil yok"));
            bool okundu = false;
            for (int dene = 1; dene <= 5 && !okundu && !M.over; dene++)
            {
                yield return VSar(m => m.s == null && !m.between && m.server == "me", 60);
                int ok0 = M.okudun, top0 = M.sc[0] + M.sc[1]; float okT = -1, bitT = -1;
                yield return Kaydet(ad, 16, t =>
                {
                    if (okT < 0 && M.okudun != ok0) okT = t;
                    if (bitT < 0 && M.sc[0] + M.sc[1] != top0) bitT = t;
                    return okT > 0 ? t > okT + 2.8f : bitT > 0 && t > bitT + .3f;
                }, t => VBot(false));
                okundu = okT > 0; rap.AppendLine("video " + ad + " deneme " + dene + " · okudun " + (okundu ? okT.ToString("F2") + " sn" : "yok"));
                if (!okundu) KlipSil(ad);
            }
            Ayar.ilerleme = eski; Ayar.kariyerModu = km; Ayar.kariyerSecim = -1;
        }

        // K07: Oyna'dan Kariyer sekmesine geçiş ve tur kartları (örnek ilerleme: Tur 1 bitmiş, Tur 2 yarıda).
        IEnumerator VKariyer(string ad)
        {
            root.AnaMenu(); yield return Bekle(10); var ui = root.ui; if (ui == null) yield break;
            var eski = Ayar.ilerleme; var q = new Ilerleme(); for (int b = 0; b < 6; b++) q.tur[0][b] = b % 2 == 0 ? 7 : 3; q.tur[1][0] = 7; q.tur[1][1] = 3; q.tur[1][2] = 1; Ayar.ilerleme = q;
            ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20);
            bool a1 = false, a2 = false;
            yield return Kaydet(ad, 5, null, t => { if (!a1 && t > .6f) { a1 = true; ui.SekmeAc(Sekme.Kariyer); } if (!a2 && t > 2.4f) { a2 = true; ui.KariyerTurSec(1); } });
            Ayar.ilerleme = eski; ui.Kirlet(); ui.KariyerTurSec(-1); ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }

        // K08: Çevrimiçi › Dereceli (lig kartı). Oyuncu adı örnek profildeki "Birdie" (gerçek hesap yok).
        IEnumerator VOnline(string ad)
        {
            root.AnaMenu(); yield return Bekle(10); var ui = root.ui; if (ui == null) yield break;
            // Örnek lig durumu (Altın II, yerleşmiş): kayıttan sonra geri konur, kaydedilmez.
            var L = Derece.Ben; int k0 = L.kupa, t0 = L.taban, m0 = L.mac, e0 = L.enYuksekLig; L.kupa = 880; L.taban = 700; L.mac = 23; L.enYuksekLig = 2;
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); bool a1 = false;
            yield return Kaydet(ad, 4, null, t => { if (!a1 && t > .5f) { a1 = true; ui.OnlineSekmeAc(0); ui.ArkadasAc(); } });
            ui.Geri(); L.kupa = k0; L.taban = t0; L.mac = m0; L.enYuksekLig = e0; yield return Bekle(10);
        }

        // K09: Dolap › Kıyafet, kırmızı forma + yılbaşı kazağı deseni, vitrin tam tur döner (4 sn'de 360°).
        IEnumerator VKazak(string ad)
        {
            root.AnaMenu(); yield return Bekle(10); var ui = root.ui; if (ui == null || root.vitrin == null) yield break;
            string d0 = Ayar.GORUNUM["desen"], r0 = Ayar.gear.renk;
            Ayar.gear.renk = "kirmizi"; Ayar.GearHesap(); Ayar.GORUNUM["desen"] = "kazak"; root.GorunumDegisti();
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_KIYAFET); yield return Bekle(30); root.vitrin.Yenile(); yield return Bekle(20);
            yield return Kaydet(ad, 5.5f, null, t => { float u = Mathf.Clamp01((t - .6f) / 4f); root.vitrin.AciKoy(20 + Mathf.SmoothStep(0, 1, u) * 360); });
            Ayar.GORUNUM["desen"] = d0; Ayar.gear.renk = r0; Ayar.GearHesap(); root.GorunumDegisti(); root.vitrin.Yenile();
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }

        // K10–K12: Dolap › Sevinç vitrini, kırmızı yılbaşı kazağıyla; hareket iki kez oynar (vitrin tüm boy), arada hafif dönüş.
        IEnumerator VVitrinSevinc(string ad, string id)
        {
            root.AnaMenu(); yield return Bekle(10); var ui = root.ui; var vt = root.vitrin; if (ui == null || vt == null) yield break;
            string d0 = Ayar.GORUNUM["desen"], r0 = Ayar.gear.renk, s0 = Ayar.KOZ[Kozmetik.SEVINC];
            Ayar.gear.renk = "kirmizi"; Ayar.GearHesap(); Ayar.GORUNUM["desen"] = "kazak"; Ayar.KOZ[Kozmetik.SEVINC] = id; root.GorunumDegisti();
            ui.SekmeAc(Sekme.Soyunma); yield return Bekle(20); ui.KarakterAc(UiKok.KAR_SEVINC); yield return Bekle(30); vt.Yenile(); yield return Bekle(20);
            float sure = Mathf.Max(1.6f, PlayerView.SevincSure(id)); float son = -1;
            yield return Kaydet(ad, sure * 2 + 1.4f, null, t =>
            {
                float bas = t < .4f ? -1 : t < .4f + sure + .3f ? .4f : .4f + sure + .3f;
                if (bas > 0 && bas != son) { son = bas; vt.Sevinc(null); vt.Sevinc(id); if (vt.odak != Vitrin.TAM) vt.Odak(Vitrin.TAM); }
                vt.AciKoy(20 + Mathf.Sin(t * .9f) * 12);
            });
            vt.Sevinc(null); Ayar.GORUNUM["desen"] = d0; Ayar.gear.renk = r0; Ayar.KOZ[Kozmetik.SEVINC] = s0; Ayar.GearHesap(); root.GorunumDegisti(); vt.Yenile();
            ui.SekmeAc(Sekme.Oyna); yield return Bekle(5);
        }

        // K10–K12: sayı kazanınca seçili sevinç; K14 (sevinc null, macSayisi): kazanılan maç sayısında yavaş çekim.
        // Ralli servisten kaydedilir; sayıyı rakip alırsa deneme silinir (en çok 6 deneme), oyuncu alırsa 3,5 sn daha sürer.
        IEnumerator VSayi(string ad, string sevinc, bool macSayisi)
        {
            string s0 = Ayar.KOZ[Kozmetik.SEVINC];
            if (sevinc != null) { Ayar.KOZ[Kozmetik.SEVINC] = sevinc; root.GorunumDegisti(); }
            bool oldu = false;
            for (int dene = 1; dene <= 6 && !oldu; dene++)
            {
                root.AnaMenu(); yield return Bekle(10); MacKur(sevinc == "fisek" ? "turnuva" : sevinc == "kar_topu" ? "park" : "salon"); var M = root.match;
                if (macSayisi) { M.sc[0] = M.target - 1; M.sc[1] = M.target - 4; } else { M.sc[0] = 5; M.sc[1] = 4; }
                yield return Bekle(30);
                int b0 = M.sc[0], r0 = M.sc[1]; float sonT = -1; bool ben = false;
                yield return Kaydet(ad, 18, t => { if (sonT < 0 && (M.sc[0] != b0 || M.sc[1] != r0 || M.matchDone)) { sonT = t; ben = M.sc[0] != b0; } return sonT > 0 && (!ben || t > sonT + 3.5f); }, t => VBot(true));
                oldu = ben; rap.AppendLine("video " + ad + " deneme " + dene + " · " + (ben ? "sayı oyuncunun" : sonT > 0 ? "sayı rakibin, silindi" : "sayı bitmedi"));
                if (!oldu) KlipSil(ad);
            }
            Ayar.KOZ[Kozmetik.SEVINC] = s0; root.GorunumDegisti(); root.AnaMenu(); yield return Bekle(10);
        }
    }
}
