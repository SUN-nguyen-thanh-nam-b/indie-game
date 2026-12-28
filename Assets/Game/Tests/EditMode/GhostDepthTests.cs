using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Tests.EditMode
{
    public sealed class GhostDepthTests
    {
        [TestCase("Assets/Settings/PC_Renderer.asset")]
        [TestCase("Assets/Settings/Mobile_Renderer.asset")]
        public void Depth_of_every_ghost_goes_in_before_any_of_their_colour(string path)
        {
            var feature = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path).rendererFeatures.OfType<RenderObjects>().SingleOrDefault();

            Assert.That(feature, Is.Not.Null);
            Assert.That(feature.isActive, Is.True);
            Assert.That(feature.settings.Event, Is.EqualTo(RenderPassEvent.BeforeRenderingTransparents));
            Assert.That(feature.settings.filterSettings.RenderQueueType, Is.EqualTo(RenderQueueType.Transparent));
            Assert.That(feature.settings.filterSettings.LayerMask.value, Is.EqualTo(~0));
            Assert.That(feature.settings.filterSettings.PassNames, Is.EqualTo(new[] { "GhostDepth" }));
            Assert.That(feature.settings.overrideMode, Is.EqualTo(RenderObjects.RenderObjectsSettings.OverrideMaterialMode.None));
        }

        [Test]
        public void Ghost_shader_has_the_depth_pass_the_renderer_asks_for()
        {
            var material = new Material(Shader.Find("Game/Ghost"));
            var tags = Enumerable.Range(0, material.passCount)
                .Select(pass => material.shader.FindPassTagValue(pass, new UnityEngine.Rendering.ShaderTagId("LightMode")).name).ToList();

            Assert.That(tags, Is.EqualTo(new[] { "GhostDepth", "UniversalForward" }));
        }
    }
}
