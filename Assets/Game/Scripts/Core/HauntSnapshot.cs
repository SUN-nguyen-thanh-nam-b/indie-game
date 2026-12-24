using System.Collections.Generic;

namespace Game.Core
{
    public readonly struct HauntSnapshot
    {
        public HauntSnapshot(int livingHeroes, bool traitorAlive, bool traitorPresent)
        {
            LivingHeroes = livingHeroes;
            TraitorAlive = traitorAlive;
            TraitorPresent = traitorPresent;
        }

        public int LivingHeroes { get; }
        public bool TraitorAlive { get; }
        public bool TraitorPresent { get; }

        public static HauntSnapshot From(IEnumerable<(bool alive, CombatSide side, bool isTraitor)> players, bool traitorConnected)
        {
            var living = 0;
            var traitorAlive = false;
            foreach (var (alive, side, isTraitor) in players)
            {
                if (!alive)
                {
                    continue;
                }

                if (isTraitor)
                {
                    traitorAlive = true;
                }
                else if (side == CombatSide.Hero)
                {
                    living++;
                }
            }

            return new HauntSnapshot(living, traitorConnected && traitorAlive, traitorConnected);
        }
    }
}
