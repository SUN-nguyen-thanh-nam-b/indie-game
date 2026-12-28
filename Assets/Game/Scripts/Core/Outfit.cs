using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>What a character wears: one item id per slot. Never without a top, a bottom and shoes.</summary>
    public sealed class Outfit
    {
        public const string UnderHat = "underhat";
        public const string Tucked = "tucked";

        const string HighShoes = "shoes_high_";
        const string Skirt = "bottom_skirt_";

        static readonly OutfitSlot[] Required = { OutfitSlot.Top, OutfitSlot.Bottom, OutfitSlot.Shoes };

        readonly Dictionary<OutfitSlot, string> items;

        public Outfit(IReadOnlyDictionary<OutfitSlot, string> items)
        {
            this.items = items.Where(entry => !string.IsNullOrEmpty(entry.Value)).ToDictionary(entry => entry.Key, entry => entry.Value);
            foreach (var slot in Required)
            {
                if (!this.items.ContainsKey(slot))
                {
                    throw new ArgumentException($"An outfit needs something in {slot}", nameof(items));
                }
            }
        }

        public string Item(OutfitSlot slot) => items.TryGetValue(slot, out var item) ? item : null;

        public Outfit With(OutfitSlot slot, string itemId) => new(new Dictionary<OutfitSlot, string>(items) { [slot] = itemId });

        /// <summary>The cut of an item that goes with the rest of the outfit, or null for its usual one.</summary>
        public string Variant(OutfitSlot slot) => slot switch
        {
            OutfitSlot.Hair when Item(OutfitSlot.Hair) != null && Item(OutfitSlot.Hat) != null => UnderHat,
            OutfitSlot.Bottom when Item(OutfitSlot.Shoes).StartsWith(HighShoes) && !Item(OutfitSlot.Bottom).StartsWith(Skirt) => Tucked,
            _ => null,
        };
    }
}
