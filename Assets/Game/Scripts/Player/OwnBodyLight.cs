using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Player
{
    /// <summary>
    /// The player's own body sits on a rendering layer of its own, so that their flashlight, held right in front
    /// of the eyes, is not blocked by their arms.
    /// </summary>
    public static class OwnBodyLight
    {
        public const uint Layer = 1u << 1;

        public static void Ignore(Light beam)
        {
            var data = beam.GetUniversalAdditionalLightData();
            data.customShadowLayers = true;
            data.shadowRenderingLayers = ~Layer;
        }
    }
}
