using System;

namespace Game.Core
{
    public readonly struct LampState
    {
        public LampState(bool dark, float progress)
        {
            Dark = dark;
            Progress = progress;
        }

        public bool Dark { get; }
        public float Progress { get; }
    }

    public static class LampRules
    {
        public const string CandleId = "black_candle";
        public const double BellSeconds = 600;
        public const float Radius = 2f;
        public const float DouseSeconds = 3f;
        public const float RelightSeconds = 4f;

        const int FirstShades = 2;

        static readonly int[] Marks = { 180, 60, 10 };

        public static int SafeDark(int lamps) => lamps / 2;

        public static int LostDark(int lamps) => (lamps * 4 + 4) / 5;

        public static int ShadeCap(int players) => Math.Max(1, players - 1);

        public static int StartShades(int players) => Math.Min(FirstShades, ShadeCap(players));

        public static LampState Advance(LampState lamp, float deltaSeconds, bool traitorNear, bool heroNear)
        {
            if (!(lamp.Dark ? heroNear : traitorNear))
            {
                return new LampState(lamp.Dark, 0f);
            }

            var progress = lamp.Progress + deltaSeconds;
            return progress >= (lamp.Dark ? RelightSeconds : DouseSeconds) ? new LampState(!lamp.Dark, 0f) : new LampState(lamp.Dark, progress);
        }

        public static int? Warning(double leftBefore, double leftNow)
        {
            foreach (var mark in Marks)
            {
                if (leftBefore > mark && leftNow <= mark)
                {
                    return mark;
                }
            }

            return null;
        }

        public static HauntWinner Evaluate(HauntSnapshot snapshot, int dark, int lamps, bool bellRung)
        {
            if (!snapshot.TraitorAlive)
            {
                return HauntWinner.Heroes;
            }

            if (snapshot.LivingHeroes == 0 || dark >= LostDark(lamps))
            {
                return HauntWinner.Traitor;
            }

            return !bellRung ? HauntWinner.None : dark <= SafeDark(lamps) ? HauntWinner.Heroes : HauntWinner.Traitor;
        }
    }
}
