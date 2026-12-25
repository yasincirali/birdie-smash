using UnityEngine;
namespace BirdieSmash.Game
{
    static class Saat
    {
        static float t; static int f = -1; static bool sabit;
        public static float T { get { if (EkranTuru.HudDt <= 0) { sabit = false; return Time.unscaledTime; } if (!sabit) { sabit = true; t = Time.unscaledTime; f = Time.frameCount; } if (f != Time.frameCount) { f = Time.frameCount; t += EkranTuru.HudDt; } return t; } }
        public static float D { get { return EkranTuru.HudDt > 0 ? EkranTuru.HudDt : Time.unscaledDeltaTime; } }
    }
}
