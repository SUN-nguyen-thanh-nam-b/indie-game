using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Exploration;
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

        public ulong OmenHolderOrOpener(ExplorationNetwork exploration, string omenId)
        {
            ulong? holder = exploration.TryGetOmenHolder(omenId, out var id) && Players.ContainsKey(id) ? id : null;
            var picked = TraitorPicks.Holder(holder, OmenOpener);
            return Players.ContainsKey(picked) ? picked : Players.Keys.ElementAt(Random.Next(Players.Count));
        }
    }
}
