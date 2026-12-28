using System;
using System.IO;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>The wardrobe's fabrics and colours, shared with the Blender scripts that build the clothes.</summary>
    [Serializable]
    public sealed class CharacterPalette
    {
        const string Path = "tools/blender/characters/outfit_palette.json";

        public Fabric[] fabrics;
        public Entry[] materials;

        [Serializable]
        public sealed class Fabric
        {
            public string name;
            public string map;
            public float bump;
            public float smoothness;
            public bool cutout;
        }

        [Serializable]
        public sealed class Entry
        {
            public string name;
            public string fabric;
            public string color;
        }

        public static CharacterPalette Load() => JsonUtility.FromJson<CharacterPalette>(File.ReadAllText(Path));
    }
}
