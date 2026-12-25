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
        public const string EchoHealthKey = "hud.echo_health";
        public const string PortraitHealthKey = "hud.portrait_health";
        public const string WexleyHealthKey = "hud.wexley_health";
        public const string CraneHealthKey = "hud.crane_health";
        public const string GreatKeyPromptKey = "prompt.great_key";
        public const string LeaveKey = "result.leave";
        public const string ReturnWaitKey = "hud.return_wait";
        public const string ReturnSoonKey = "hud.return_soon";
        public const string GhostSignalKey = "hud.ghost_signal";
        public const string GhostSignalWaitKey = "hud.ghost_signal_wait";
        public const string LeversKey = "hud.levers";
        public const string SummonKey = "hud.summon";
        public const string SummonProgressKey = "hud.summon_progress";
        public const string LeverGhostKey = "hud.lever_ghost";
        public const string LeverPromptKey = "prompt.lever";
        public const string LeverJamPromptKey = "prompt.lever_jam";

        static readonly string[] HudKeys =
        {
            StartedKey, YouAreTraitorKey, TraitorRevealedKey, RollKey,
            GhostKey, SealsKey, SealProgressKey, BossHealthKey, EchoHealthKey, PortraitHealthKey, WexleyHealthKey, CraneHealthKey, GreatKeyPromptKey, LeaveKey, ReturnWaitKey, ReturnSoonKey, GhostSignalKey, GhostSignalWaitKey,
            LeversKey, SummonKey, SummonProgressKey, LeverGhostKey, LeverPromptKey, LeverJamPromptKey,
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

        static readonly Dictionary<string, string[]> ScenarioLines = new()
        {
            [HauntScenarios.LastSeance] = new[] { "relit", "seal_broken" },
            [HauntScenarios.NannysLullaby] = new[] { "cradle_asleep", "cradle_woken", "lullaby_near" },
            [HauntScenarios.CountInTheDark] = new[] { "chime", "last_chime" },
            [HauntScenarios.EchoInTheWire] = new[] { "seal_broken" },
            [HauntScenarios.PortraitGaze] = new[] { "boss_free" },
            [HauntScenarios.ShepherdOfShades] = new[] { "flock_turns" },
            [HauntScenarios.CaughtInTheBeam] = new[] { "shades_left" },
            [HauntScenarios.WexleyTwins] = new[] { "health", "down", "twin_reunited", "twin_down_ada", "twin_down_edwin", "twin_up_ada", "twin_up_edwin" },
            [HauntScenarios.MastersKeeper] = new[] { "keeper_down" },
            [HauntScenarios.LastWayOut] = new[]
            {
                "key_taken", "key_dropped", "key_at", "key_yours", "key_held", "door_opening", "door_waiting", "crane_down", "crane_up", "crane_rises",
            },
            [HauntScenarios.Lamplighter] = new[] { "lamp_out", "lamp_lit", "bell_warning", "dark_count", "bell_in", "dousing", "relighting" },
            [HauntScenarios.UnwittingHeir] = new[] { "order_1", "order_2", "order_3", "rite", "step_done", "heir_down", "tally", "area_open", "area_done" },
            [HauntScenarios.Sleepwalker] = new[]
            {
                "take_hand", "goal_at", "touches", "arriving", "you_lead", "led", "ada_at", "ada_frozen", "ada_waits", "ada_arrived", "ada_touched",
            },
            [HauntScenarios.HushHouse] = new[] { "bolt_at", "mending", "lure", "bolting", "heard", "bolt_ready", "too_quiet" },
            [HauntScenarios.FalseFrequency] = new[] { "lever_down", "lever_up", "lever_jammed" },
        };

        public static string ReturnKey(string scenarioId) =>
            scenarioId == HauntScenarios.CountInTheDark ? ReturnWaitKey : ReturnSoonKey;

        public static string AreaKey(string roomId) => $"area.{roomId}";

        public static string EndingKey(string scenarioId, HauntWinner winner)
        {
            if (HauntScenarios.Find(scenarioId) is not { HasEndingLines: true })
            {
                return null;
            }

            var line = winner switch
            {
                HauntWinner.Heroes => "win_heroes",
                HauntWinner.Traitor => "win_traitor",
                HauntWinner.Monsters => "lose_heroes",
                _ => null,
            };
            return line == null ? null : ScenarioKey(scenarioId, line);
        }

        public static string ScenarioKey(string scenarioId, string line) => $"haunt.{scenarioId}.{line}";

        public static IEnumerable<string> ScenarioKeys(string scenarioId)
        {
            if (ScenarioLines.TryGetValue(scenarioId, out var lines))
            {
                foreach (var line in lines)
                {
                    yield return ScenarioKey(scenarioId, line);
                }
            }

            if (HauntScenarios.Find(scenarioId) is { HasEndingLines: true } scenario)
            {
                yield return EndingKey(scenarioId, HauntWinner.Heroes);
                yield return EndingKey(scenarioId, scenario.HasTraitor ? HauntWinner.Traitor : HauntWinner.Monsters);
            }
        }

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

                foreach (var key in ScenarioKeys(scenario.Id))
                {
                    yield return key;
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
