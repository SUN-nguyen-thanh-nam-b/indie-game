namespace Game.Core
{
    public static class WallsHungerRules
    {
        public static HauntWinner Evaluate(HauntSnapshot snapshot, bool bossAlive) =>
            !bossAlive ? HauntWinner.Heroes
            : snapshot.LivingHeroes == 0 ? HauntWinner.Monsters
            : HauntWinner.None;
    }
}
