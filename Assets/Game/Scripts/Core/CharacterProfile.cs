using UnityEngine;

namespace Game.Core
{
    public sealed class CharacterProfile
    {
        public CharacterProfile(string id, string name, BodyBuild build, float height, Color signature, Outfit outfit)
        {
            Id = id;
            Name = name;
            Build = build;
            Height = height;
            Signature = signature;
            Outfit = outfit;
        }

        public string Id { get; }
        public string Name { get; }
        public BodyBuild Build { get; }

        /// <summary>Scale of the whole figure; looks only, everyone sees and collides at the same height.</summary>
        public float Height { get; }

        public Color Signature { get; }
        public Outfit Outfit { get; }
    }
}
