namespace Game.Core
{
    public readonly struct StaminaState
    {
        public StaminaState(float fraction, bool exhausted, float restAt)
        {
            Fraction = fraction;
            Exhausted = exhausted;
            RestAt = restAt;
        }

        public float Fraction { get; }
        public bool Exhausted { get; }
        public float RestAt { get; }
    }

    public static class Stamina
    {
        public const float RefillSeconds = 5f;
        public const float RestDelay = 1f;
        public const float ResumeFraction = 0.3f;
        const float Empty = 0.0001f;

        public static StaminaState Full => new(1f, false, 0f);

        public static float SecondsFull(int speedLevel) => System.Math.Max(1, 4 + speedLevel);

        public static bool CanSprint(StaminaState s) => !s.Exhausted && s.Fraction > 0f;

        public static StaminaState Tick(StaminaState s, bool sprinting, bool moving, int speedLevel, float now, float dt)
        {
            if (sprinting && moving && CanSprint(s))
            {
                var left = s.Fraction - dt / SecondsFull(speedLevel);
                return left <= Empty ? new StaminaState(0f, true, now + RestDelay) : new StaminaState(left, false, now + RestDelay);
            }

            if (now < s.RestAt || s.Fraction >= 1f)
            {
                return s;
            }

            var filled = System.Math.Min(1f, s.Fraction + dt / RefillSeconds);
            return new StaminaState(filled, s.Exhausted && filled < ResumeFraction, s.RestAt);
        }
    }
}
