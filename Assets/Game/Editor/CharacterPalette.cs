using System;
using System.IO;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>The wardrobe's fabrics and colours, shared with the Blender scripts that build the clothes.</summary>
    [Serializable]
    public sealed class CharacterPalette
    {
        public const string Wearer = "wearer";
        const string Path = "tools/blender/characters/outfit_palette.json";

        public Fabric[] fabrics;
        public Entry[] materials;
        public Recolour[] recolours;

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
            /// <summary>#RRGGBB, or <see cref="Wearer"/> for the signature colour of whoever wears it.</summary>
            public string color;

            /// <summary>Darkens the wearer's colour; 0 leaves it as it is.</summary>
            public float shade;

            public Color Of(Color signature)
            {
                if (color != Wearer)
                {
                    ColorUtility.TryParseHtmlString(color, out var fixedColor);
                    return fixedColor;
                }

                var light = shade == 0f ? 1f : shade;
                return new Color(signature.r * light, signature.g * light, signature.b * light);
            }
        }

        /// <summary>An item that is another one in other materials.</summary>
        [Serializable]
        public sealed class Recolour
        {
            public string name;
            public string shape;
            public Swap[] swaps;
        }

        [Serializable]
        public sealed class Swap
        {
            public string from;
            public string to;
        }

        public static CharacterPalette Load() => JsonUtility.FromJson<CharacterPalette>(File.ReadAllText(Path));
    }
}
