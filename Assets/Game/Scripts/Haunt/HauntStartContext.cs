using System.Collections.Generic;
using Game.Player;

namespace Game.Haunt
{
    public sealed class HauntStartContext
    {
        public HauntStartContext(IReadOnlyDictionary<ulong, PlayerLife> players, ulong omenOpener, System.Random random)
        {
            Players = players;
            OmenOpener = omenOpener;
            Random = random;
        }

        public IReadOnlyDictionary<ulong, PlayerLife> Players { get; }
        public ulong OmenOpener { get; }
        public System.Random Random { get; }
    }
}
