// Oyun içi çizim saati (2026-12-18, bulut video kaydı). Normal oyunda Time.unscaledDeltaTime / Time.unscaledTime'ın kendisidir:
// Dt aynı değer, T aynı değer (kayma 0). Yalnız Time.captureFramerate açıkken (EkranTuru "video" kipi, Game/VideoTuru.cs) kare
// saatini izler: yazılım GL'de bir kare ~1 sn sürse de oyun, yazılar ve sevinçler kayıtta gerçek hızında görünür. Kayıt bitince
// T sürekliliği bozulmadan gerçek saate döner (kayma eksi kalır; geri sıçrama olmaz).
using UnityEngine;

namespace BirdieSmash.Game
{
    public static class Saat
    {
        static int kare = -1; static float t, dt, kayma; static bool kayitta;
        static void Yenile()
        {
            int f = Time.frameCount; if (f == kare) return; kare = f;
            if (Time.captureFramerate > 0)
            {
                if (!kayitta) { kayitta = true; t = Time.unscaledTime + kayma; }
                dt = Time.deltaTime; t += dt;
            }
            else
            {
                if (kayitta) { kayitta = false; kayma = t - Time.unscaledTime; }
                dt = Time.unscaledDeltaTime; t = Time.unscaledTime + kayma;
            }
        }
        public static float Dt { get { Yenile(); return dt; } }
        public static float T { get { Yenile(); return t; } }
    }
}
