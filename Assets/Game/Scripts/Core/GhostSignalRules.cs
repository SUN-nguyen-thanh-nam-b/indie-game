namespace Game.Core
{
    public static class GhostSignalRules
    {
        public const double Cooldown = 8;
        public const float Duration = 2f;

        const float LightsUp = 0.4f;

        /// <summary>The share of its light that the signal gives this many seconds after it came.</summary>
        /// <param name="fades">Seconds it takes to go out at the end.</param>
        public static float Glow(float age, float fades) =>
            System.Math.Clamp(System.Math.Min(age / LightsUp, (Duration + fades - age) / fades), 0f, 1f);

        public static bool CanSignal(bool isGhost, bool awaitingReturn, double now, double lastAt) =>
            isGhost && !awaitingReturn && now - lastAt >= Cooldown;

        public static int SecondsLeft(double now, double lastAt) =>
            System.Math.Max(0, (int)System.Math.Ceiling(lastAt + Cooldown - now));
    }
}
