namespace Game.Core
{
    public static class LullabyRules
    {
        public const int CradleCount = 3;
        public const string DollId = "cracked_doll";

        public static int ShadeCount(int heroes) => (heroes + 1) / 2;

        public static HauntWinner Evaluate(HauntSnapshot snapshot, int asleep)
        {
            if (!snapshot.TraitorAlive || !snapshot.TraitorPresent)
            {
                return HauntWinner.Heroes;
            }

            return asleep >= CradleCount || snapshot.LivingHeroes == 0 ? HauntWinner.Traitor : HauntWinner.None;
        }
    }
}
