// Kaydırmanın okunuşu (2026-12-27, Core/Okuma notu): geç okuma açıkken yön, hız ve yay son hamlenin bütününden çıkar; kapalıyken
// GameRoot'un eski hesabı aynen koşar. Kararların hepsi Core'da (BotMac sınar), burada yalnız parmak izi diziye çevrilir.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class GameRoot
    {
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
            if (g.Vur(now, far, hamleBitti, GecOku.Donuyor(ox, oy, IzDizi(input.tam)), false, M.BeklemeBiter(Mathf.Min(.05f, Time.unscaledDeltaTime) * 1.5f * M.pencereK, far >= GecOku.KIPIRTI))) GecVur(far);
        }
        void GecVur(float far)
        {
            var M = match; var g = input.gec; float dx, dy, sp; OkuVec(out dx, out dy, out sp); g.Sifirla();
            var j = far < GecOku.KIPIRTI ? new SwipeInput { dx = 0, dy = -1, speed = 1, dist = g.R * 1.5f, R = g.R, tap = true } : Jest(new SwipeInput { dx = dx, dy = dy, speed = sp, dist = g.d, R = g.R, side = g.yan, curved = Curved() });
            if (M.SwipeShot(j)) { input.hit = true; KaydirmaOlc.Bitti(true); Yerel.Vurus(M.sonTip, M.sonQ, M.sonSlice); }
        }
    }
}
