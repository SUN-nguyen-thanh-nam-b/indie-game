using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Tests.EditMode
{
    public sealed class OwnBodyLightTests
    {
        [Test]
        public void My_flashlight_skips_my_own_body_and_nothing_else()
        {
            var beam = new GameObject("Beam").AddComponent<Light>();
            try
            {
                OwnBodyLight.Ignore(beam);

                var data = beam.GetUniversalAdditionalLightData();
                Assert.That(data.customShadowLayers, Is.True);
                Assert.That((uint)data.shadowRenderingLayers & OwnBodyLight.Layer, Is.Zero);
                Assert.That((uint)data.shadowRenderingLayers | OwnBodyLight.Layer, Is.EqualTo(uint.MaxValue));
                Assert.That((uint)data.renderingLayers & RenderingLayerMask.defaultRenderingLayerMask, Is.Not.Zero, "still lights the house");
            }
            finally
            {
                Object.DestroyImmediate(beam.gameObject);
            }
        }
    }
}
