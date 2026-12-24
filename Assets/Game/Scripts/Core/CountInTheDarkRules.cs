namespace Game.Core
{
    public static class CountInTheDarkRules
    {
        public static HauntWinner Evaluate(HauntSnapshot snapshot, int struck)
        {
            if (!snapshot.TraitorPresent || struck >= HallClock.Chimes)
            {
                return HauntWinner.Heroes;
            }

            return snapshot.LivingHeroes == 0 ? HauntWinner.Traitor : HauntWinner.None;
        }
    }
}
