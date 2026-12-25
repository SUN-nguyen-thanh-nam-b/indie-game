using System.Collections.Generic;

namespace Game.Core
{
    public readonly struct HauntScenario
    {
        public HauntScenario(string id, bool hasTraitor, AttackKind bossAttack = AttackKind.Physical, bool hasEndingLines = false,
            string bossHealthKey = null)
        {
            HasEndingLines = hasEndingLines;
            BossHealthKey = bossHealthKey;
            Id = id;
            HasTraitor = hasTraitor;
            BossAttack = bossAttack;
        }

        public string Id { get; }
        public bool HasTraitor { get; }
        public AttackKind BossAttack { get; }
        public bool HasEndingLines { get; }
        public string BossHealthKey { get; }
    }

    public static class HauntScenarios
    {
        public const string WallsHunger = "walls_hunger";
        public const string MidnightRite = "midnight_rite";
        public const string LastSeance = "the_last_seance";
        public const string NannysLullaby = "nannys_lullaby";
        public const string CountInTheDark = "count_in_the_dark";
        public const string EchoInTheWire = "echo_in_the_wire";
        public const string FalseFrequency = "false_frequency";
        public const string PortraitGaze = "portrait_gaze";
        public const string ShepherdOfShades = "shepherd_of_shades";
        public const string CaughtInTheBeam = "caught_in_the_beam";
        public const string WexleyTwins = "wexley_twins";
        public const string MastersKeeper = "the_masters_keeper";
        public const string LastWayOut = "last_way_out";
        public const string Lamplighter = "the_lamplighter";
        public const string UnwittingHeir = "the_unwitting_heir";
        public const string Sleepwalker = "the_sleepwalker";
        public const string HushHouse = "hush_house";

        public static IReadOnlyList<HauntScenario> All { get; } = new[]
        {
            new HauntScenario(WallsHunger, hasTraitor: false, bossHealthKey: HauntText.BossHealthKey),
            new HauntScenario(MidnightRite, hasTraitor: true),
            new HauntScenario(LastSeance, hasTraitor: false, AttackKind.Psychic, hasEndingLines: true),
            new HauntScenario(NannysLullaby, hasTraitor: true, hasEndingLines: true),
            new HauntScenario(CountInTheDark, hasTraitor: true, hasEndingLines: true),
            new HauntScenario(EchoInTheWire, hasTraitor: false, hasEndingLines: true, bossHealthKey: HauntText.EchoHealthKey),
            new HauntScenario(FalseFrequency, hasTraitor: true, hasEndingLines: true),
            new HauntScenario(PortraitGaze, hasTraitor: false, hasEndingLines: true, bossHealthKey: HauntText.PortraitHealthKey),
            new HauntScenario(ShepherdOfShades, hasTraitor: true, hasEndingLines: true),
            new HauntScenario(CaughtInTheBeam, hasTraitor: false, hasEndingLines: true),
            new HauntScenario(WexleyTwins, hasTraitor: false, hasEndingLines: true),
            new HauntScenario(MastersKeeper, hasTraitor: true, hasEndingLines: true, bossHealthKey: HauntText.WexleyHealthKey),
            new HauntScenario(LastWayOut, hasTraitor: false, hasEndingLines: true, bossHealthKey: HauntText.CraneHealthKey),
            new HauntScenario(Lamplighter, hasTraitor: true, hasEndingLines: true),
            new HauntScenario(UnwittingHeir, hasTraitor: true, hasEndingLines: true),
            new HauntScenario(Sleepwalker, hasTraitor: false, hasEndingLines: true),
            new HauntScenario(HushHouse, hasTraitor: false, hasEndingLines: true),
        };

        public static HauntScenario? Find(string id)
        {
            foreach (var scenario in All)
            {
                if (scenario.Id == id)
                {
                    return scenario;
                }
            }

            return null;
        }

        public static HauntScenario Pick(int playerCount, System.Random random)
        {
            var allowed = new List<HauntScenario>();
            foreach (var scenario in All)
            {
                if (!scenario.HasTraitor || playerCount >= 2)
                {
                    allowed.Add(scenario);
                }
            }

            return allowed[random.Next(allowed.Count)];
        }
    }
}
