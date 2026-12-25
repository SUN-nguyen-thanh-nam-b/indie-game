namespace Game.Core
{
    public static class EchoInTheWireRules
    {
        public const int BellCount = 3;

        public static HauntWinner Evaluate(HauntSnapshot snapshot, int bellsBroken, bool bossAlive)
        {
            if (snapshot.LivingHeroes == 0)
                return HauntWinner.Monsters;
            return bellsBroken >= BellCount || !bossAlive ? HauntWinner.Heroes : HauntWinner.None;
        }
    }
}
