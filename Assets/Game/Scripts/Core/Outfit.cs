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
        static readonly string[] WideCollars = { "top_puffer", "top_jacket_boxy" };

        /// <summary>Too long and slack to be worn over a skirt.</summary>
        static readonly string[] OverTrousersOnly = { "top_coat_long", "top_sweater_heavy" };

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

        bool WearsSkirt => Item(OutfitSlot.Bottom).StartsWith(Skirt);

        bool CoversSkirt => WearsSkirt && OverTrousersOnly.Contains(Item(OutfitSlot.Top));

        /// <summary>The same without what cannot be worn together: a long top over a skirt, a scarf round a wide collar.</summary>
        /// <param name="usual">What this person wears otherwise; its pieces take the place of those that go.</param>
        public Outfit Settled(Outfit usual)
        {
            var settled = CoversSkirt ? With(OutfitSlot.Top, usual.Item(OutfitSlot.Top)) : this;
            settled = settled.CoversSkirt ? settled.With(OutfitSlot.Bottom, usual.Item(OutfitSlot.Bottom)) : settled;
            return Array.IndexOf(WideCollars, settled.Item(OutfitSlot.Top)) >= 0 ? settled.With(OutfitSlot.Scarf, null) : settled;
        }

        /// <summary>The cut of an item that goes with the rest of the outfit, or null for its usual one.</summary>
        public string Variant(OutfitSlot slot) => slot switch
        {
            OutfitSlot.Hair when Item(OutfitSlot.Hair) != null && Item(OutfitSlot.Hat) != null => UnderHat,
            OutfitSlot.Bottom when Item(OutfitSlot.Shoes).StartsWith(HighShoes) && !WearsSkirt => Tucked,
            _ => null,
        };
    }
}
