namespace Game.Core
{
    public static class TraitorSight
    {
        public static bool ShowsCradles(bool localIsTraitor, bool localAlive, string scenarioId) =>
            localIsTraitor && localAlive && scenarioId == HauntScenarios.NannysLullaby;

        public static bool ShowsHeroes(bool localIsTraitor, bool localAlive, string scenarioId, double now, double revealUntil) =>
            ShowsBeams(localIsTraitor, localAlive, scenarioId) && now <= revealUntil;

        public static bool ShowsBeams(bool localIsTraitor, bool localAlive, string scenarioId) =>
            localIsTraitor && localAlive && scenarioId == HauntScenarios.CountInTheDark;
    }
}
