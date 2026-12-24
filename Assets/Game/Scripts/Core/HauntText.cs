using System.Collections.Generic;

namespace Game.Core
{
    public static class HauntText
    {
        public const string StartedKey = "haunt.started";
        public const string YouAreTraitorKey = "haunt.you_are_traitor";
        public const string TraitorRevealedKey = "haunt.traitor_revealed";
        public const string RollKey = "haunt.roll";
        public const string GhostKey = "hud.ghost";
        public const string SealsKey = "hud.seals";
        public const string SealProgressKey = "hud.seal_progress";
        public const string BossHealthKey = "hud.boss_health";
        public const string LeaveKey = "result.leave";
        public const string ReturnWaitKey = "hud.return_wait";

        static readonly string[] HudKeys =
        {
            StartedKey, YouAreTraitorKey, TraitorRevealedKey, RollKey,
            GhostKey, SealsKey, SealProgressKey, BossHealthKey, LeaveKey, ReturnWaitKey,
        };

        public static string TitleKey(string scenarioId) => $"haunt.{scenarioId}.title";

        public static string HeroGoalKey(string scenarioId) => $"haunt.{scenarioId}.hero_goal";

        public static string TraitorGoalKey(string scenarioId) => $"haunt.{scenarioId}.traitor_goal";

        public static string WinnerKey(HauntWinner winner) => winner switch
        {
            HauntWinner.Heroes => "result.heroes",
            HauntWinner.Traitor => "result.traitor",
            _ => "result.monsters",
        };

        public static IEnumerable<string> AllKeys()
        {
            foreach (var scenario in HauntScenarios.All)
            {
                yield return TitleKey(scenario.Id);
                yield return HeroGoalKey(scenario.Id);
                if (scenario.HasTraitor)
                {
                    yield return TraitorGoalKey(scenario.Id);
                }
            }

            foreach (var winner in new[] { HauntWinner.Heroes, HauntWinner.Traitor, HauntWinner.Monsters })
            {
                yield return WinnerKey(winner);
            }

            foreach (var key in HudKeys)
            {
                yield return key;
            }
        }
    }
}
