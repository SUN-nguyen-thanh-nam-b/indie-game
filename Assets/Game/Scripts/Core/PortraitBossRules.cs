using System;

namespace Game.Core
{
    public readonly struct GazeState
    {
        public GazeState(bool held, float stared, double immuneUntil, double rushUntil)
        {
            Held = held;
            Stared = stared;
            ImmuneUntil = immuneUntil;
            RushUntil = rushUntil;
        }

        public bool Held { get; }
        public float Stared { get; }
        public double ImmuneUntil { get; }
        public double RushUntil { get; }

        public override string ToString() => $"held={Held} stared={Stared:F2} immuneUntil={ImmuneUntil:F1} rushUntil={RushUntil:F1}";
    }

    public static class PortraitBossRules
    {
        public const float StareSeconds = 5f;
        public const float FadePerSecond = 0.5f;
        public const double ImmuneSeconds = 6;
        public const double RushSeconds = 3;
        public const float RushSpeed = 4.5f;

        public static GazeState Start => new(false, 0f, double.NegativeInfinity, double.NegativeInfinity);

        public static int ShadeCount(int heroes) => (heroes + 1) / 2;

        public static GazeState Think(GazeState s, bool lit, double now, float deltaSeconds)
        {
            if (!lit || now < s.ImmuneUntil)
            {
                var rushUntil = s.Held ? now + RushSeconds : s.RushUntil;
                return new GazeState(false, Math.Max(0f, s.Stared - FadePerSecond * deltaSeconds), s.ImmuneUntil, rushUntil);
            }

            var stared = s.Stared + deltaSeconds;
            return stared >= StareSeconds
                ? new GazeState(false, 0f, now + ImmuneSeconds, now + RushSeconds)
                : new GazeState(true, stared, s.ImmuneUntil, s.RushUntil);
        }

        public static bool BrokeFree(GazeState before, GazeState after) => after.ImmuneUntil > before.ImmuneUntil;

        public static float Speed(GazeState s, double now, float normal) => s.Held ? 0f : now < s.RushUntil ? RushSpeed : normal;
    }
}
