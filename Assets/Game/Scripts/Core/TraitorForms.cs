using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>What the house makes of a traitor in one haunt: a set of clothes for every stage of it.</summary>
    public sealed class TraitorForm
    {
        readonly Func<CharacterProfile, int, Outfit> clothes;

        /// <param name="clothes">What this person wears at a stage from 0 to the last one.</param>
        public TraitorForm(string id, int stages, bool isPale, Func<CharacterProfile, int, Outfit> clothes)
        {
            Id = id;
            Stages = stages;
            IsPale = isPale;
            this.clothes = clothes;
        }

        /// <summary>The haunt it belongs to.</summary>
        public string Id { get; }

        public int Stages { get; }
        public bool IsPale { get; }

        /// <summary>A stage out of range is the nearest one there is.</summary>
        public Outfit Outfit(CharacterProfile who, int stage) => clothes(who, Math.Clamp(stage, 0, Stages - 1));
    }

    public static class TraitorForms
    {
        /// <summary>Stands in until the clothes of the heir are sewn; the scarf tells the stages apart.</summary>
        static readonly string[] HeirScarves = { "scarf_red", "scarf_cream", "scarf_navy" };

        static readonly TraitorForm[] All =
        {
            new(HauntScenarios.UnwittingHeir, HeirScarves.Length, false, (_, stage) => new Outfit(new Dictionary<OutfitSlot, string>
            {
                [OutfitSlot.Scarf] = HeirScarves[stage],
                [OutfitSlot.Top] = "top_coat_long",
                [OutfitSlot.Bottom] = "bottom_trousers_grey",
                [OutfitSlot.Shoes] = "shoes_low_black",
            })),
        };

        /// <summary>Null for a haunt that has no form yet; its traitor is painted dark.</summary>
        public static TraitorForm For(string scenarioId) => All.FirstOrDefault(form => form.Id == scenarioId);

        /// <param name="isFalling">Friends go down in their own clothes.</param>
        public static bool IsWorn(HauntPhase phase, bool isTraitor, bool isHere, bool isFalling) =>
            phase != HauntPhase.Exploring && isTraitor && isHere && !isFalling;
    }
}
