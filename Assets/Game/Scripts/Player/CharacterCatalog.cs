using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>The models behind the ids of <see cref="CharacterRoster"/>. Filled by tools/unity/CreateCharacterCatalog.cs.</summary>
    public sealed class CharacterCatalog : ScriptableObject
    {
        [Serializable]
        struct BodyEntry
        {
            public string character;
            public GameObject model;
        }

        [Serializable]
        struct ItemEntry
        {
            public string item;
            public BodyBuild build;
            public string variant;
            public GameObject model;
            public float hipWidth;
            public float hipLean;
        }

        [Serializable]
        struct Swap
        {
            public Material from;
            public Material to;
        }

        /// <summary>Other materials on the model of another item.</summary>
        [Serializable]
        struct RecolourEntry
        {
            public string item;
            public string shape;
            public Swap[] swaps;
        }

        /// <summary>The cloth that takes the colour of whoever wears it.</summary>
        [Serializable]
        struct WearerEntry
        {
            public string character;
            public Swap[] swaps;
        }

        [SerializeField] BodyEntry[] bodies = Array.Empty<BodyEntry>();
        [SerializeField] ItemEntry[] items = Array.Empty<ItemEntry>();
        [SerializeField] RecolourEntry[] recolours = Array.Empty<RecolourEntry>();
        [SerializeField] WearerEntry[] wearers = Array.Empty<WearerEntry>();
        [SerializeField] RuntimeAnimatorController female;
        [SerializeField] RuntimeAnimatorController male;
        [SerializeField] Material traitor;
        [SerializeField] Material ghost;

        public GameObject Body(string character) => bodies.FirstOrDefault(entry => entry.character == character).model;

        public GameObject Item(string item, BodyBuild build, string variant) => Entry(item, build, variant).model;

        /// <summary>Metres from the middle of the body to the outside of this top where things hang at the hip.</summary>
        public float HipWidth(string top, BodyBuild build) => Entry(top, build, null).hipWidth;

        /// <summary>Degrees by which the cloth leans in towards the waist there.</summary>
        public float HipLean(string top, BodyBuild build) => Entry(top, build, null).hipLean;

        ItemEntry Entry(string item, BodyBuild build, string variant)
        {
            var shape = recolours.FirstOrDefault(entry => entry.item == item).shape ?? item;
            return items.FirstOrDefault(entry => entry.item == shape && entry.build == build && entry.variant == (variant ?? ""));
        }

        /// <summary>What the materials of an item's model become when this character puts it on.</summary>
        public Material[] Materials(string item, string character, IEnumerable<Material> own)
        {
            var colour = recolours.FirstOrDefault(entry => entry.item == item).swaps;
            var wearer = wearers.FirstOrDefault(entry => entry.character == character).swaps;
            return own.Select(material => Swapped(wearer, Swapped(colour, material))).ToArray();
        }

        static Material Swapped(Swap[] swaps, Material material)
        {
            var to = swaps?.FirstOrDefault(swap => swap.from == material).to;
            return to == null ? material : to;
        }

        public RuntimeAnimatorController Controller(BodyBuild build) => build == BodyBuild.Female ? female : male;

        /// <summary>The one material of a look, or null when every part keeps its own.</summary>
        public Material Material(BodyLook look) => look switch
        {
            BodyLook.Traitor => traitor,
            BodyLook.Ghost => ghost,
            _ => null,
        };

        public IEnumerable<string> Missing(CharacterProfile profile, Outfit outfit)
        {
            if (Body(profile.Id) == null)
            {
                yield return $"body {profile.Id}";
            }

            if (Controller(profile.Build) == null)
            {
                yield return $"controller {profile.Build}";
            }

            foreach (OutfitSlot slot in Enum.GetValues(typeof(OutfitSlot)))
            {
                var item = outfit.Item(slot);
                var variant = outfit.Variant(slot);
                if (item != null && Item(item, profile.Build, variant) == null)
                {
                    yield return $"{item} {profile.Build}{(variant == null ? "" : " " + variant)}";
                }
            }
        }

        /// <summary>The outfit as it can be drawn: what has no model for this build gives way to the usual piece.</summary>
        public Outfit Wearable(CharacterProfile profile, Outfit outfit)
        {
            foreach (OutfitSlot slot in Enum.GetValues(typeof(OutfitSlot)))
            {
                if (outfit.Item(slot) != null && Item(outfit.Item(slot), profile.Build, outfit.Variant(slot)) == null)
                {
                    outfit = outfit.With(slot, profile.Outfit.Item(slot));
                }
            }

            return outfit.Settled(profile.Outfit);
        }

        /// <summary>This character, or the first one that can be drawn while the models of this one are not there yet.</summary>
        public CharacterProfile Drawable(CharacterProfile profile) =>
            CharacterRoster.All.Prepend(profile).First(character => !Missing(character, character.Outfit).Any());
    }
}
