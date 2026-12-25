namespace Game.Core
{
    public static class GhostSignalRules
    {
        public const double Cooldown = 8;
        public const float Duration = 2f;

        public static bool CanSignal(bool isGhost, bool awaitingReturn, double now, double lastAt) =>
            isGhost && !awaitingReturn && now - lastAt >= Cooldown;

        public static int SecondsLeft(double now, double lastAt) =>
            System.Math.Max(0, (int)System.Math.Ceiling(lastAt + Cooldown - now));
    }
}
