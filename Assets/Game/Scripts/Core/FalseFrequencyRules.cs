using System;

namespace Game.Core
{
    public static class FalseFrequencyRules
    {
        public const int MaxNeed = 3;

        public static int Need(int heroesAtStart) => Math.Min(MaxNeed, heroesAtStart);

        public static HauntWinner Evaluate(HauntSnapshot snapshot, int leversDown, int need)
        {
            if (!snapshot.TraitorPresent || leversDown >= need)
                return HauntWinner.Heroes;
            return snapshot.LivingHeroes == 0 ? HauntWinner.Traitor : HauntWinner.None;
        }
    }
}
