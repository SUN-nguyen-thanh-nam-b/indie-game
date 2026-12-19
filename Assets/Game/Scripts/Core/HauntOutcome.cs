namespace Game.Core
{
    public enum HauntPhase
    {
        Exploring,
        Haunt,
        Ended,
    }

    public enum HauntWinner
    {
        None,
        Heroes,
        Traitor,
        Monsters,
    }

    public static class HauntOutcome
    {
        public const int SealsToWin = 3;

        public static HauntWinner Evaluate(string scenarioId, int livingHeroes, bool traitorAlive, bool bossAlive, int sealsBroken)
        {
            if (scenarioId == HauntScenarios.WallsHunger)
            {
                return !bossAlive ? HauntWinner.Heroes
                    : livingHeroes == 0 ? HauntWinner.Monsters
                    : HauntWinner.None;
            }

            if (scenarioId == HauntScenarios.MidnightRite)
            {
                return !traitorAlive || sealsBroken >= SealsToWin ? HauntWinner.Heroes
                    : livingHeroes == 0 ? HauntWinner.Traitor
                    : HauntWinner.None;
            }

            return HauntWinner.None;
        }
    }
}
