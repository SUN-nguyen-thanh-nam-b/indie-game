using System.Collections.Generic;
using Game.Core;

namespace Game.Player
{
    public readonly struct PlayerKeep
    {
        public PlayerKeep(TraitSheet sheet, IReadOnlyList<string> items, bool hasWalkie)
        {
            Sheet = sheet;
            Items = items;
            HasWalkie = hasWalkie;
        }

        public TraitSheet Sheet { get; }
        public IReadOnlyList<string> Items { get; }
        public bool HasWalkie { get; }
    }
}
