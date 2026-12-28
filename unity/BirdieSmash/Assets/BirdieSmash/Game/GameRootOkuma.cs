// Kaydırmanın okunuşu (2026-12-27, Core/Okuma notu): geç okuma açıkken yön, hız ve yay son hamlenin bütününden çıkar; kapalıyken
// GameRoot'un eski hesabı aynen koşar. Kararların hepsi Core'da (BotMac sınar), burada yalnız parmak izi diziye çevrilir.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class GameRoot
    {
        // Ekran turunun yapay parmağı: gerçek girdi yolunun kendisi sınanır (EkranTuruOkuma). Oyunda hep null.
        public class TaniParmak { public bool basili, basti, kalkti; public Vector2 yer; public float ms; }
        public static TaniParmak taniParmak;
        public float DokunMs { get { return taniParmak != null ? taniParmak.ms : Time.unscaledTime * 1000; } }
        float[] ox = new float[96], oy = new float[96], ot = new float[96]; float hamleBitti;   // tampon bir kez ayrılır, iz uzunsa büyür
        int IzDizi(List<Vector3> iz)
        {
            int n = iz.Count; if (ox.Length < n) { int m = Mathf.NextPowerOfTwo(n); ox = new float[m]; oy = new float[m]; ot = new float[m]; }
            for (int i = 0; i < n; i++) { ox[i] = iz[i].x; oy[i] = iz[i].y; ot[i] = iz[i].z; } return n;
        }
        void OkuVec(out float dx, out float dy, out float speed)
        {
            SwipeVec(out dx, out dy, out speed); if (!GecOku.Acik) return;   // SwipeVec tanı sayacını da yazar
            int n = IzDizi(input.tr); hamleBitti = GecOku.Kiris(ox, oy, ot, n, out dx, out dy, out speed); speed = GecOku.Tahmin(speed, hamleBitti, input.on);
        }
        // Bekleyen vuruşun her karesi (held). true: bu karede vuruldu ya da bekliyor.
        void GecTik(float now, float d, float R, float yan, float far, bool belirgin)
        {
            var M = match; var g = input.gec; if (!g.bekliyor && (d <= R || belirgin)) g.Basla(now, d <= R ? d : R * 1.5f, R, yan);
            if (!g.bekliyor) return; float dx, dy, sp; OkuVec(out dx, out dy, out sp);
            // bir sonraki kareye kadar geçecek oyun süresi, yarım kare payla (kare atlaması); online'da ağır çekim yok, pencereK 1'dir
            if (g.Vur(now, far, hamleBitti, GecOku.Donuyor(ox, oy, IzDizi(input.tam)), false, M.BeklemeBiter(Mathf.Min(.05f, taniParmak != null && EkranTuru.SabitDt > 0 ? EkranTuru.SabitDt : Time.unscaledDeltaTime) * 1.5f * M.pencereK, far >= GecOku.KIPIRTI))) GecVur(far);
        }
        void GecVur(float far)
        {
            var M = match; var g = input.gec; float dx, dy, sp; OkuVec(out dx, out dy, out sp); g.Sifirla();
            var j = far < GecOku.KIPIRTI ? new SwipeInput { dx = 0, dy = -1, speed = 1, dist = g.R * 1.5f, R = g.R, tap = true } : Jest(new SwipeInput { dx = dx, dy = dy, speed = sp, dist = g.d, R = g.R, side = g.yan, curved = Curved() });
            if (M.SwipeShot(j)) { input.hit = true; KaydirmaOlc.Bitti(true); Yerel.Vurus(M.sonTip, M.sonQ, M.sonSlice); }
        }

        // ---- kişiye göre nişan (Core/Nisan) ----
        // Ölçüm adımında eski okuma: oyuncunun kendi nişanı görülür, önceki ölçü karışmaz.
        NisanOlcu NisanBu { get { var v = match != null ? match.DersV : null; return v != null && v.nisan ? new NisanOlcu() : Ayar.NisanK; } }
        static void NisanDondur(ref float dx, ref float dy, float der) { float a = der * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), x = dx; dx = x * c - dy * s; dy = x * s + dy * c; }
        // Topu gördüğü yerden nişan alan oyuncu: topun görüntüsünden parmak yönünde çizilen çizgi, bu vuruşun düşeceği derinlikteki kort
        // satırını nerede keserse hedef orasıdır. Payı kadar (w) yerdeki izden okunan yönle karışır.
        void NisanToptan(ref SwipeInput si, float dx, float dy, float w)
        {
            var M = match; Reach I; if (dy > -1 || !M.ReachInfo(out I)) return; var pl = M.ShotPlan(si, I, true); if (pl.type == "block") return;
            var b = cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, M.s.z)); float ty = Court.NET - pl.d; var satir = cam.WorldToScreenPoint(Kit.W(Court.MID, ty, 0)); if (b.z <= 0 || satir.z <= 0) return;
            float t = (satir.y - b.y) / -dy; Vector2 c; if (t <= 0 || !CourtPoint(new Vector2(b.x + dx * t, satir.y), out c)) return;
            si.kortR = Mathf.Lerp(si.kortR, (c.x - pl.hx) / Mathf.Max(.6f, pl.hy - ty), w);
        }
        // Ölçüm adımındaki kaydırma: hedefin iki tarzdaki yönü ve parmağın yönü. Vuruş tutarsa DersTik ölçüye ekler.
        bool nisanVar; NisanOrnek nisanSon;
        void NisanOrnekle(SwipeInput si)
        {
            var M = match; var h = M.NisanAlan(); nisanVar = false; if (h == null || M.s == null || si.dy > -1) return;
            var t = cam.WorldToScreenPoint(Kit.W((h[0] + h[1]) / 2, (h[2] + h[3]) / 2, 0)); var y = cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, 0)); var b = cam.WorldToScreenPoint(Kit.W(M.s.x, M.s.y, M.s.z)); if (t.z <= 0 || y.z <= 0 || b.z <= 0 || t.y - b.y < 20) return;
            nisanSon = new NisanOrnek { yer = Mathf.Atan2(t.x - y.x, t.y - y.y) * Mathf.Rad2Deg, top = Mathf.Atan2(t.x - b.x, t.y - b.y) * Mathf.Rad2Deg, parmak = Mathf.Atan2(si.dx, -si.dy) * Mathf.Rad2Deg }; nisanVar = true;
        }
        // Kort yönünün (yan/ileri) ekrandaki parmak açısı, Yonlu'nun tersi: derste çizilen yol oyuncunun kendi nişanıyla o köşeye gider.
        public float NisanEgim(float kortR, float derece)
        {
            var no = NisanBu; var M = match; if (!no.var || M == null || M.s == null) return derece; float a = -70, b = 70;
            for (int i = 0; i < 14; i++) { float m = (a + b) / 2, r = m * Mathf.Deg2Rad; var si = Yonlu(new SwipeInput { dx = Mathf.Sin(r) * 150, dy = -Mathf.Cos(r) * 150, speed = 1.1f * M.hizK, R = 40 }); if (!si.kortVar) return derece; if (si.kortR < kortR) a = m; else b = m; }
            return (a + b) / 2;
        }
    }
}
