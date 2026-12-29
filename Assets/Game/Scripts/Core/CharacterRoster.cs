using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    /// <summary>The six friends a player can be. Looks only: everyone starts with the same traits.</summary>
    public static class CharacterRoster
    {
        public static readonly IReadOnlyList<CharacterProfile> All = new[]
        {
            Character("linh", "Linh", BodyBuild.Female, 0.98f, "#D8931F", "hair_ponytail", "top_parka", "bottom_jeans", "shoes_low_boots", "hat_pom_beanie", "scarf_red"),
            Character("marta", "Marta", BodyBuild.Female, 1.01f, "#8F5A9C", "hair_short_marta", "top_sweater_cable", "bottom_skirt_wool", "shoes_high_boots"),
            Character("amara", "Amara", BodyBuild.Female, 1.03f, "#33ADA8", "hair_braids", "top_coat_long", "bottom_trousers_dark", "shoes_low_black", null, "scarf_teal"),
            Character("tomas", "Tomás", BodyBuild.Male, 0.97f, "#A8452C", "hair_parted", "top_jacket_boxy", "bottom_trousers_olive", "shoes_low_boots"),
            Character("kofi", "Kofi", BodyBuild.Male, 1.03f, "#E3D8BE", "hair_cropped", "top_puffer", "bottom_trousers_grey", "shoes_low_black", null, null, "gloves_wool"),
            Character("henrik", "Henrik", BodyBuild.Male, 1f, "#7C8C62", "hair_silver", "top_sweater_heavy", "bottom_corduroy", "shoes_high_black", "hat_plain_beanie"),
        };

        /// <summary>The character with this id; the first one when the id is unknown (another version, a broken save).</summary>
        public static CharacterProfile For(string id) => All.FirstOrDefault(character => character.Id == id) ?? All[0];

        static CharacterProfile Character(string id, string name, BodyBuild build, float height, string signature,
            string hair, string top, string bottom, string shoes, string hat = null, string scarf = null, string gloves = null)
        {
            ColorUtility.TryParseHtmlString(signature, out var color);
            return new CharacterProfile(id, name, build, height, color, new Outfit(new Dictionary<OutfitSlot, string>
            {
                [OutfitSlot.Hair] = hair,
                [OutfitSlot.Hat] = hat,
                [OutfitSlot.Scarf] = scarf,
                [OutfitSlot.Top] = top,
                [OutfitSlot.Bottom] = bottom,
                [OutfitSlot.Shoes] = shoes,
                [OutfitSlot.Gloves] = gloves,
            }));
        }
    }
}
