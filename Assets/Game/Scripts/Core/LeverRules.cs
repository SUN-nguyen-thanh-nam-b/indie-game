namespace Game.Core
{
    public readonly struct LeverState
    {
        public LeverState(double downUntil, double jammedUntil, double jamReadyAt, bool summoned)
        {
            DownUntil = downUntil;
            JammedUntil = jammedUntil;
            JamReadyAt = jamReadyAt;
            Summoned = summoned;
        }

        public double DownUntil { get; }
        public double JammedUntil { get; }
        public double JamReadyAt { get; }
        public bool Summoned { get; }
    }

    public static class LeverRules
    {
        public const double DownSeconds = 5;
        public const double JamSeconds = 15;
        public const double JamCooldown = 30;
        public const float SummonSeconds = 3f;
        public const float Reach = 1.5f;

        public static bool IsDown(LeverState s, double now) => now < s.DownUntil;

        public static bool IsJammed(LeverState s, double now) => now < s.JammedUntil;

        public static bool CanPull(LeverState s, double now, bool isHero, bool isGhost) =>
            isHero && !IsDown(s, now) && !IsJammed(s, now) && (!isGhost || s.Summoned);

        public static LeverState Pull(LeverState s, double now) => new(now + DownSeconds, s.JammedUntil, s.JamReadyAt, s.Summoned);

        public static bool CanJam(LeverState s, double now, bool traitorAlive) => traitorAlive && now >= s.JamReadyAt;

        public static LeverState Jam(LeverState s, double now, bool traitorAlive) =>
            !CanJam(s, now, traitorAlive) ? s : new LeverState(0, now + JamSeconds, now + JamCooldown, s.Summoned);

        public static LeverState Summon(LeverState s) => new(s.DownUntil, s.JammedUntil, s.JamReadyAt, true);

        public static LeverState Unjam(LeverState s) => new(s.DownUntil, 0, s.JamReadyAt, s.Summoned);
    }
}
