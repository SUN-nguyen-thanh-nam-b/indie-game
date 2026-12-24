namespace Game.Core
{
    public readonly struct ClockState
    {
        public ClockState(int struck, double nextChimeAt)
        {
            Struck = struck;
            NextChimeAt = nextChimeAt;
        }

        public int Struck { get; }
        public double NextChimeAt { get; }
    }

    public static class HallClock
    {
        public const int Chimes = 6;
        public const double ChimeSeconds = 60;
        public const double RevealSeconds = 5;

        public static ClockState Start(double now) => new(0, now + ChimeSeconds);

        public static ClockState Advance(ClockState state, double now, out bool chimed)
        {
            chimed = !IsOver(state) && now >= state.NextChimeAt;
            return chimed ? Strike(state, now) : state;
        }

        public static ClockState Strike(ClockState state, double now) => new(state.Struck + 1, now + ChimeSeconds);

        public static bool IsOver(ClockState state) => state.Struck >= Chimes;
    }
}
