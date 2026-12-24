namespace Game.Core
{
    public static class MidnightRiteRules
    {
        public const int SealsToWin = 3;

        public static HauntWinner Evaluate(HauntSnapshot snapshot, int sealsBroken) =>
            !snapshot.TraitorAlive || !snapshot.TraitorPresent || sealsBroken >= SealsToWin ? HauntWinner.Heroes
            : snapshot.LivingHeroes == 0 ? HauntWinner.Traitor
            : HauntWinner.None;
    }
}
