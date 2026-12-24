using System;

namespace Game.Core
{
    public static class LastSeanceRules
    {
        public const int RelightSeconds = 90;
        public const int CandleCount = 3;
        public const int BlackCandleKnowledge = 2;
        public const string BlackCandleId = "black_candle";

        public static int ShadeCount(int players) => Math.Max(0, players - 1);

        public static int ReadingKnowledge(int level, bool holdsBlackCandle) => level + (holdsBlackCandle ? BlackCandleKnowledge : 0);

        public static HauntWinner Evaluate(HauntSnapshot snapshot, int candlesRead)
        {
            if (candlesRead >= CandleCount)
            {
                return HauntWinner.Heroes;
            }

            return snapshot.LivingHeroes == 0 ? HauntWinner.Monsters : HauntWinner.None;
        }
    }
}
