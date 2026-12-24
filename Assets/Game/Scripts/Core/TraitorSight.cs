namespace Game.Core
{
    public static class TraitorSight
    {
        public static bool ShowsCradles(bool localIsTraitor, bool localAlive, string scenarioId) =>
            localIsTraitor && localAlive && scenarioId == HauntScenarios.NannysLullaby;
    }
}
