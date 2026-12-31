using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Game.Player
{
    /// <summary>Parts of a body that come apart into mist, on copies of their materials.</summary>
    public sealed class MeltingParts : IDisposable
    {
        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int Cutoff = Shader.PropertyToID("_Cutoff");
        static readonly int Left = Shader.PropertyToID("_Left");

        readonly Dictionary<Material, Material> melted = new();
        readonly Material melting;

        public MeltingParts(Renderer[] parts, Material melting)
        {
            this.melting = melting;
            foreach (var part in parts)
            {
                part.shadowCastingMode = ShadowCastingMode.Off;
                part.sharedMaterials = part.sharedMaterials.Select(Melted).ToArray();
            }
        }

        /// <param name="remains">The share that is left, 1 to 0.</param>
        public void Melt(float remains)
        {
            foreach (var material in melted.Values)
            {
                material.SetFloat(Left, remains);
            }
        }

        public void Dispose()
        {
            foreach (var material in melted.Values)
            {
                Remove(material);
            }

            melted.Clear();
        }

        /// <summary>At the end of the frame in the game, at once in the Editor.</summary>
        public static void Remove(Object thing)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(thing);
            }
            else
            {
                Object.DestroyImmediate(thing);
            }
        }

        Material Melted(Material own)
        {
            if (!melted.TryGetValue(own, out var copy))
            {
                copy = new Material(melting);
                copy.SetTexture(BaseMap, own.GetTexture(BaseMap));
                copy.SetTextureScale(BaseMap, own.GetTextureScale(BaseMap));
                copy.SetColor(BaseColor, own.GetColor(BaseColor));
                copy.SetFloat(Cutoff, own.IsKeywordEnabled("_ALPHATEST_ON") ? own.GetFloat(Cutoff) : 0f);
                melted[own] = copy;
            }

            return copy;
        }
    }
}
