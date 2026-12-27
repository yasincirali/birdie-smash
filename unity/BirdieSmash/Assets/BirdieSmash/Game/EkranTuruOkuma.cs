// Parmağın okunuşu (2026-12-27, Core/Okuma, Core/Nisan, Match.CizgiPay). Yapay parmak GameRoot.ReadInput'un kendisinden geçer.
//   ekran/kisa-okuma-video-* : aynı top ve aynı parmak hareketi, önce bugünkü okumayla sonra yenisiyle; iki kat piksel, adım 60 Hz.
//                              Parmağın yeri ok_<ad>.txt (kare, x, y, basılı), sonucu rapor.txt.
//   ekran/kisa-okuma-olc-*   : dört hareket, her biri 30 değişik parmakla (OkEl: başlangıç, hız, yön, an), iki okumada; istenen tür oranı.
//   ekran/kisa-okuma-boy-*   : nişan dersi (duran top, maç hızı) ve Ayarlar on üç boyda; 320 ve 402'de ×2 yazı, solak ve dokuz dil.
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
        class OkHal { public string ad, ist; public float bx, by, hx, hy, L, hiz, alt, bek; public bool toptan, duz; public string jest; public string once = "", sonra = "g"; public float enerji = .2f; }
        class OkEl { public float kay, u0 = .1f, hizK = 1, aci, bek; }   // bir oyuncunun tek hareketi: nerede, ne hızla, kaç derece yanlış, kaç sn sonra
        class OkSonuc { public string q = ""; public string tip = "vurulmadı"; public bool slice, disari; public float x, y, ms; }
        IEnumerator OkumaTuru()
        {
            var ui = root != null ? root.ui : null; if (ui == null) { rap.AppendLine("okuma: menü yok"); yield break; }
            for (int i = 0; i < 900 && root.HudKatman.PerdeVar; i++) yield return null;
            Ayar.model = "oyuncak"; Ayar.antrenman = true; Ayar.reduce = false; Ayar.dil = "tr"; Ayar.saha = "salon"; Ayar.kariyerModu = false; Ayar.solak = false; root.ModelDegisti(); root.SahaDegisti();
            if (kip == "okuma-boy") yield return OkBoy(ui);
            else
            {
                Guvenli.test = true; Guvenli.sol = Guvenli.sag = 0; Guvenli.ust = kip == "okuma-video" ? 94 : 47; Guvenli.alt = kip == "okuma-video" ? 68 : 34; if (kip == "okuma-video") yield return Boyut(780, 1690); else yield return Boyut(390, 845);
                SabitDt = HudDt = Time.captureDeltaTime = 1f / 60; yield return VsMac();
                if (kip == "okuma-video") yield return OkVideo(); else yield return OkOlc();
            }
            GameRoot.taniParmak = null; Ayar.denemeGec = Ayar.denemeNisan = Ayar.denemeCizgi = false; Ayar.DenemeUygula(); SabitDt = HudDt = 0; Time.captureDeltaTime = 0; Guvenli.test = false;
        }
        // Hız ve boy vuruş rehberinin öğrettiği (Core/Rehber.Yol: hizli 2,35/200, orta 1,15/170, yavas .5/100, yay)
        static readonly OkHal[] OK_HAL = {
            new OkHal { ad = "smac", ist = "sert", bx = .5f, by = 4.7f, hx = .3f, hy = 4.2f, L = 200, hiz = 2.35f, alt = 80, bek = .09f },
            new OkHal { ad = "clear", ist = "orta", bx = .3f, by = 4.9f, hx = -1.4f, hy = 5.6f, L = 170, hiz = 1.15f, alt = 70, bek = .09f },
            new OkHal { ad = "slice", ist = "slice", bx = 1.4f, by = 4.7f, jest = "yay", bek = .04f },
            new OkHal { ad = "drop", ist = "yumusak", bx = .5f, by = 4.7f, hx = .5f, hy = 1.4f, L = 100, hiz = .5f, alt = 45, bek = .05f },
            new OkHal { ad = "nisan", ist = "ic", bx = 1.2f, by = 4.6f, hx = -1.9f, hy = 4.6f, L = 200, hiz = 2.35f, alt = 90, bek = .07f, toptan = true, once = "g", sonra = "gn" },
            new OkHal { ad = "cizgi", ist = "ic", bx = 1.55f, by = 4.7f, L = 200, hiz = 2.35f, alt = 90, bek = .07f, duz = true, once = "g", sonra = "gc" } };
        // Yapay el: benzetimdeki sapmalar (yön 5°, hız %18). k = 0 temiz hareket.
        static OkEl OkElYap(OkHal h, int k)
        {
            if (k == 0) return new OkEl { bek = h.bek }; var z = new System.Random(100 + k); System.Func<float> n = () => Mathf.Sqrt(-2 * Mathf.Log(1 - (float)z.NextDouble())) * Mathf.Cos(2 * Mathf.PI * (float)z.NextDouble());
            return new OkEl { kay = Mathf.Clamp(n() * 14, -28, 28), u0 = .3f * (float)z.NextDouble(), hizK = Mathf.Exp(n() * .18f), aci = n() * 5 * Mathf.Deg2Rad, bek = .02f + .12f * (float)z.NextDouble() };
        }
        static bool OkTutar(OkHal h, OkSonuc s) { switch (h.ist) { case "sert": return s.tip == "smash" || s.tip == "jump"; case "orta": return s.tip == "clear" && !s.slice; case "slice": return s.slice; case "yumusak": return s.tip == "drop"; default: return s.tip != "vurulmadı" && !s.disari; } }
        void OkAnahtar(string k) { Ayar.denemeGec = k.Contains("g"); Ayar.denemeNisan = k.Contains("n"); Ayar.denemeCizgi = k.Contains("c"); Ayar.DenemeUygula(); if (Ayar.denemeNisan) Ayar.NisanYaz(new NisanOlcu { var = true, w = 1, b = 0 }); root.match.cizgiPay = Ayar.denemeCizgi; }

        IEnumerator OkVideo()
        {
            foreach (var h in OK_HAL)
            {   // örnek: bugün tutmayıp yeni okumada tutan ilk başlangıç yeri; oran değil örnektir (oranlar okuma-olc'de)
                int sec = -1; for (int k = 0; k < 14 && sec < 0; k++) { var e = OkElYap(h, k); var a = new OkSonuc(); var b = new OkSonuc(); yield return OkVur(h, h.once, e, null, a); yield return OkVur(h, h.sonra, e, null, b); rap.AppendLine("okuma " + h.ad + " el " + k + " · önce " + OkYaz(a) + " · sonra " + OkYaz(b)); if (!OkTutar(h, a) && OkTutar(h, b)) sec = k; }
                if (sec < 0) { rap.AppendLine("okuma " + h.ad + " örnek bulunamadı SORUN"); continue; }
                foreach (bool yeni in new[] { false, true }) { var s = new OkSonuc(); yield return OkVur(h, yeni ? h.sonra : h.once, OkElYap(h, sec), h.ad + (yeni ? "_yeni" : "_eski"), s); rap.AppendLine("okuma video " + h.ad + (yeni ? " yeni · " : " eski · ") + OkYaz(s)); }
                File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
        }
        static string OkYaz(OkSonuc s) { return s.tip + "/" + s.q + (s.slice ? "+slice" : "") + (s.disari ? " dışarı" : " içeri") + " x " + (s.x - Court.MID).ToString("F2") + " y " + s.y.ToString("F2") + " · basıştan " + s.ms.ToString("F0") + " ms"; }
        IEnumerator OkOlc()
        {
            float t0 = Time.realtimeSinceStartup; for (int k = 0; k < 4; k++)
            {
                var h = OK_HAL[k]; int a = 0, b = 0; var ca = new Dictionary<string, int>(); var cb = new Dictionary<string, int>(); const int N = 30;
                for (int i = 0; i < N; i++)
                {
                    var d = OkElYap(h, i + 1); var x = new OkSonuc(); var y = new OkSonuc(); yield return OkVur(h, "", d, null, x); yield return OkVur(h, "g", d, null, y); if (OkTutar(h, x)) a++; if (OkTutar(h, y)) b++;
                    int q; string kx = x.tip + (x.slice ? "+slice" : ""), ky = y.tip + (y.slice ? "+slice" : ""); ca.TryGetValue(kx, out q); ca[kx] = q + 1; cb.TryGetValue(ky, out q); cb[ky] = q + 1;
                }
                rap.AppendLine("okuma ölçüm " + h.ad + " · bugün " + a + "/" + N + " (" + OkSay(ca) + ") · geç okuma " + b + "/" + N + " (" + OkSay(cb) + ")"); File.WriteAllText(Path.Combine(dir, "rapor.txt"), rap.ToString());
            }
            rap.AppendLine("okuma ölçüm süresi " + (Time.realtimeSinceStartup - t0).ToString("F0") + " sn");
        }
        static string OkSay(Dictionary<string, int> d) { var l = new List<string>(); foreach (var kv in d) l.Add(kv.Key + " " + kv.Value); return string.Join(", ", l.ToArray()); }

        // Bir top, bir kaydırma. video null ise sahne çizilmez. Parmak en az sarsıntı eğrisiyle, sağ başparmağın hafif yayıyla hareket eder.
        IEnumerator OkVur(OkHal h, string anahtar, OkEl el, string video, OkSonuc R)
        {
            var M = root.match; float N = Court.NET, O = Court.MID; Random.InitState(7); OkAnahtar(anahtar); GameRoot.taniParmak = new GameRoot.TaniParmak { ms = okMs }; var P = GameRoot.taniParmak;
            M.s = null; M.icpt = null; M.between = false; M.matchDone = false; M.sc[0] = 3; M.sc[1] = 2; M.wait = 999; M.freeze = 0; root.fx.Temizle(); for (int i = 0; i < 24; i++) { if (video == null) HzKor(); okMs = P.ms += 1000f / 60; yield return null; }
            typeof(Match).GetField("rng", EF_OZEL).SetValue(M, new System.Random(7)); M.s = null; M.between = false; M.wait = 999; M.energy = h.enerji; M.me.nefes = M.op.nefes = 1; M.me.stun = M.op.stun = 0; M.flow = false; M.events.Clear(); M.rally = 2; M.bestRally = 999;
            M.me.x = O + h.bx - .35f; M.me.y = N + h.by + .2f; M.op.x = O; M.op.y = N - 3.4f; M.me.tx = float.NaN; M.me.vx = M.me.vy = 0; for (int i = 0; i < 12; i++) { if (video == null) HzKor(); okMs = P.ms += 1000f / 60; yield return null; }
            EfUcur(M, "op", "clear", O, N - 5.2f, 1.2f, O + h.bx, N + h.by + .7f, true, Match.LIFT_A); var top = M.s; if (M.icpt == null || M.icpt.who != "me") { rap.AppendLine("okuma " + h.ad + ": plan yok"); yield break; }
            var iz = new StringBuilder(); int n = 0, sonra = 0, vno = M.vurusNo; float acik = -1, basla = -1, T = (h.jest != null ? Rehber.Yol(h.jest).Sure : h.L / h.hiz) / el.hizK, aci = 0; Vector2 p0 = Vector2.zero; var yol = h.jest != null ? Rehber.Yol(h.jest) : null;
            for (int f = 0; f < 420; f++)
            {
                bool kor = video == null || M.s == top && top.t < M.icpt.t - .5f; if (kor) HzKor(); okMs = P.ms += 1000f / 60; P.basti = P.kalkti = false;
                if (acik < 0 && M.HitWindow()) acik = P.ms;
                if (acik >= 0 && basla < 0 && P.ms - acik >= el.bek * 1000)
                {   // parmak iner: topun altından, hedefe doğru
                    var b = root.cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, M.s.z)); var g = root.cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, 0)); var d = root.cam.WorldToScreenPoint(Kit.W(O + h.hx, N - h.hy, 0)); var k = h.toptan ? b : g; aci = h.duz || h.jest != null ? 0 : Mathf.Atan2(d.x - k.x, d.y - k.y);
                    float rp = 640f / Screen.height; var bq = new Vector2(b.x * rp, (Screen.height - b.y) * rp); p0 = h.jest != null ? bq + new Vector2(0, el.kay) : bq + new Vector2(-Mathf.Sin(aci), Mathf.Cos(aci)) * (h.alt + el.kay); aci += el.aci; basla = P.ms; P.basti = P.basili = true;
                }
                if (basla >= 0 && (P.basili || P.basti))
                {
                    float u = Mathf.Clamp01((P.ms - basla) / T); Vector2 r;
                    if (yol != null) { int i = 0; float w = Mathf.Lerp(u, OkMj(u), .5f) * yol.Sure; while (i < yol.n - 1 && yol.t[i + 1] <= w) i++; r = p0 + new Vector2(yol.x[i], yol.y[i]); }
                    else { float v = Mathf.Lerp(el.u0, 1, u), e = (OkMj(v) - OkMj(el.u0)) / (1 - OkMj(el.u0)), s = h.L * e, a = aci + .12f * (e - .5f); r = p0 + new Vector2(Mathf.Sin(a), -Mathf.Cos(a)) * s; }
                    P.yer = new Vector2(r.x, 640 - r.y) * (Screen.height / 640f); if (u >= 1 && !P.basti) { P.kalkti = true; P.basili = false; }
                }
                yield return null;
                if (R.tip == "vurulmadı" && M.vurusNo != vno) { R.tip = M.sonTip; R.slice = M.sonSlice; R.q = M.sonQ; R.ms = P.ms - basla; var u = M.s != null && M.s.from == "me" ? Shuttle.Simulate(M.s.x, M.s.y, M.s.z, M.s.vx, M.s.vy, M.s.vz, false, M.s.kd) : null; if (u != null) { R.x = u.x; R.y = u.y; R.disari = Court.OutSingles(u.x, u.y); } if (video == null) yield break; }
                if (video != null && !kor) { iz.AppendLine(n + " " + (P.yer.x / Screen.width).ToString("F4") + " " + (1 - P.yer.y / Screen.height).ToString("F4") + " " + (P.basili ? 1 : 0) + " " + (M.vurusNo != vno ? 1 : 0)); yield return OkKare(video, n++); }
                if (M.vurusNo != vno && (M.s == null || M.s.dead || M.between) && ++sonra > 34 || M.s != top && M.vurusNo == vno && ++sonra > 20) break;
            }
            if (video != null) File.WriteAllText(Path.Combine(dir, "ok_" + video + ".txt"), iz.ToString()); P.basili = false; M.s = null; M.between = false; M.wait = 999;
        }
        static float okMs = 100000;   // yapay parmağın saati hep ileri gider: geri dönerse önceki denemenin izi dev bir şerit olarak çiziliyordu
        static float OkMj(float u) { return 10 * u * u * u - 15 * u * u * u * u + 6 * u * u * u * u * u; }
        IEnumerator OkKare(string ad, int no)
        {
            yield return new WaitForEndOfFrame(); int W = Screen.width, H = Screen.height; var t = new Texture2D(W, H, TextureFormat.RGB24, false); RenderTexture.active = null; t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply();
            File.WriteAllBytes(Path.Combine(dir, "og_" + ad + "_" + no.ToString("000") + ".jpg"), t.EncodeToJPG(92)); Destroy(t);
        }

        // ---- nişan dersi ve Ayarlar, on üç boy ----
        IEnumerator OkBoy(UiKok ui)
        {
            SabitDt = HudDt = Time.captureDeltaTime = 1f / 30; Ayar.denemeGec = Ayar.denemeNisan = Ayar.denemeCizgi = true; Ayar.DenemeUygula(); Ayar.NisanYaz(new NisanOlcu());
            for (int i = 0; i < RB_AD.Length; i++)
            {
                bool ana = i == 0 || i == 5; string on = "nb_" + RB_AD[i] + "_"; yield return OgBoy(i); yield return OkEkran(ui, on, i % 2 == 0); if (!ana) continue;
                Ayar.yaziTest = 2; Ayar.yazi = "buyuk"; ui.Kirlet(); yield return Bekle(4); yield return OkEkran(ui, on + "x2_", true); Ayar.yaziTest = 0; Ayar.yazi = "normal"; ui.Kirlet();
                Ayar.solak = true; root.GorunumDegisti(); yield return OkEkran(ui, on + "solak_", true); Ayar.solak = false; root.GorunumDegisti();
                foreach (var d in L.DILLER) { if (d == "tr") continue; Ayar.dil = d; ui.Kirlet(); yield return Bekle(4); yield return OkEkran(ui, on + d + "_", d == "th" || d == "da"); } Ayar.dil = "tr"; ui.Kirlet();
            }
            rap.AppendLine("okuma ekran özet · " + ogKare + " kare · " + ogSorun + " sorun");
        }
        // Derste üç hedef (hepsi: üçü de; değilse sol), maç hızındaki basamak, sonuç; Ayarlar'da nişan satırı ölçülmemiş ve ölçülmüş.
        IEnumerator OkEkran(UiKok ui, string on, bool hepsi)
        {
            Ayar.NisanYaz(new NisanOlcu()); root.DersBaslat(new[] { Rehber.NISAN.id }, null); root.geriT = 0; var M = root.match; float t0 = Time.realtimeSinceStartup; Shuttle son = null; int cek = 0;
            while (M.DersV != null && Time.realtimeSinceStartup - t0 < 150)
            {
                HzKor(); if (M.ogr.dur && M.s != son)
                {
                    son = M.s; if (hepsi || cek == 0) { yield return Bekle(10); yield return OgCek(on + "nisan" + (cek + 1)); } cek++;
                    var h = M.NisanAlan(); if (h == null) { rap.AppendLine(on + "nişan hedefi yok SORUN"); ogSorun++; break; } M.SwipeShot(new SwipeInput { dx = (h[0] + h[1]) / 2 - M.s.x, dy = -150, speed = 1.1f * M.hizK, R = 40, kortVar = true, kortR = ((h[0] + h[1]) / 2 - M.s.x) / (M.s.y - 1.3f) }); OkOrnek(M);
                }
                else if (M.ogr.asama == 2 && M.s != son && M.HitWindow() && M.icpt != null && M.s.t >= M.icpt.t - .02f) { son = M.s; if (M.ogr.n == 3) { yield return null; yield return OgCek(on + "nisan_mac"); } M.SwipeShot(new SwipeInput { dy = -150, speed = 1.1f * M.hizK, R = 40 }); OkOrnek(M); }
                yield return null;
            }
            if (M.ogr.n != 0 || M.DersV != null) { rap.AppendLine(on + "nişan dersi bitmedi SORUN"); ogSorun++; } yield return Bekle(8); yield return OgCek(on + "nisan_son");
            root.AnaMenu(); yield return Bekle(3); ui.AyarlarAc(); yield return Bekle(6); if (!Ayar.NisanK.var) { rap.AppendLine(on + "ölçü kaydedilmedi SORUN"); ogSorun++; } ui.AyarNisanaKaydir(); yield return Bekle(4); yield return OgSayfa(ui, on + "ayar_olculmus"); ui.Geri(); yield return Bekle(3);
            Ayar.NisanYaz(new NisanOlcu()); ui.AyarlarAc(); yield return Bekle(6); ui.AyarNisanaKaydir(); yield return Bekle(4); yield return OgSayfa(ui, on + "ayar"); ui.SayfaSonaKaydir(); yield return Bekle(4); yield return OgSayfa(ui, on + "ayar_deneme"); ui.Geri(); yield return Bekle(3);
        }
        static void OkOrnek(Match M) { int k = M.ogr.nisan.Count; if (M.dersTuttu) M.ogr.nisan.Add(new NisanOrnek { yer = -17 + 12 * (k % 3), top = -24 + 17 * (k % 3), parmak = -24 + 17 * (k % 3) }); }
    }
    public partial class UiKok
    {
        public void AyarNisanaKaydir()
        {
            var sv = sayfa != null ? UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.ScrollView>(sayfa) : null; if (sv == null || ayarNisan == null) return; sv.ScrollTo(ayarNisan);
        }
    }
}
