using System.Linq;
using Game.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Player
{
    /// <summary>One drawn piece of a character and the materials it goes back to.</summary>
    sealed class BodyPart
    {
        readonly Material[] own;
        readonly uint ownLayers;

        public BodyPart(Renderer renderer)
        {
            Renderer = renderer;
            own = renderer.sharedMaterials;
            ownLayers = renderer.renderingLayerMask;
        }

        public Renderer Renderer { get; }

        /// <param name="material">Worn instead of every own material, or null to keep them.</param>
        public void Show(BodyMode mode, BodyLook look, Material material)
        {
            if (Renderer == null)
            {
                return;
            }

            Renderer.enabled = mode != BodyMode.Hidden;
            Renderer.shadowCastingMode = mode == BodyMode.ShadowsOnly ? ShadowCastingMode.ShadowsOnly
                : look == BodyLook.Ghost ? ShadowCastingMode.Off : ShadowCastingMode.On;
            Renderer.renderingLayerMask = mode == BodyMode.ShadowsOnly ? OwnBodyLight.Layer : ownLayers;
            Renderer.sharedMaterials = material == null ? own : Enumerable.Repeat(material, own.Length).ToArray();
        }
    }
}
