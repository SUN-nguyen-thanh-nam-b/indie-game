using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public readonly struct HitRuling
    {
        public HitRuling(bool ignored, int diceChange)
        {
            Ignored = ignored;
            DiceChange = diceChange;
        }

        public static HitRuling Normal => default;
        public static HitRuling Ignore => new(true, 0);

        public bool Ignored { get; }
        public int DiceChange { get; }
    }

    public static class BeamHuntRules
    {
        public const double RespawnSeconds = 10;
        public const float LitSpeedFactor = 0.5f;

        public static int Total(int players) => players * 2;

        public static HitRuling RuleHit(ulong attacker, IReadOnlyCollection<ulong> litBy, int livingHeroes)
        {
            if (litBy.Any(hero => hero != attacker))
            {
                return HitRuling.Normal;
            }

            return livingHeroes == 1 && litBy.Count > 0 ? new HitRuling(false, -1) : HitRuling.Ignore;
        }

        public static HauntWinner Evaluate(HauntSnapshot snapshot, int killed, int total) =>
            killed >= total ? HauntWinner.Heroes
            : snapshot.LivingHeroes == 0 ? HauntWinner.Monsters
            : HauntWinner.None;
    }
}
