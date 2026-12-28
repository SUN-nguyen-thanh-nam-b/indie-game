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
        }

        [SerializeField] BodyEntry[] bodies = Array.Empty<BodyEntry>();
        [SerializeField] ItemEntry[] items = Array.Empty<ItemEntry>();
        [SerializeField] RuntimeAnimatorController female;
        [SerializeField] RuntimeAnimatorController male;
        [SerializeField] Material traitor;
        [SerializeField] Material ghost;

        public GameObject Body(string character) => bodies.FirstOrDefault(entry => entry.character == character).model;

        public GameObject Item(string item, BodyBuild build, string variant) =>
            items.FirstOrDefault(entry => entry.item == item && entry.build == build && entry.variant == (variant ?? "")).model;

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

        /// <summary>This character, or the first one that can be drawn while the models of this one are not there yet.</summary>
        public CharacterProfile Drawable(CharacterProfile profile) =>
            CharacterRoster.All.Prepend(profile).First(character => !Missing(character, character.Outfit).Any());
    }
}
