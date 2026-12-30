using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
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
                .Select(pass => material.shader.FindPassTagValue(pass, new ShaderTagId("LightMode")).name).ToList();

            Assert.That(tags, Is.EqualTo(new[] { "GhostDepth", "UniversalForward" }));
        }

        /// <summary>
        /// Renderers with MSAA leave alpha to coverage switched on for whoever asks, and a pass without colour has no coverage to
        /// give: every strand of hair then hides what is behind its whole card.
        /// </summary>
        [TestCase(0f)]
        [TestCase(1f)]
        public void Gaps_between_strands_do_not_hide_what_is_behind(float alphaToMask)
        {
            var strands = new Texture2D(64, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            strands.SetPixels(Enumerable.Range(0, 64).Select(x => new Color(1f, 1f, 1f, (x + 0.5f) / 64f)).ToArray());
            strands.Apply();
            var ghost = new Material(Shader.Find("Game/Ghost"));
            ghost.EnableKeyword("_ALPHATEST_ON");
            ghost.SetTexture("_BaseMap", strands);
            ghost.SetColor("_BaseColor", Color.white);
            ghost.SetFloat("_Cutoff", 0.45f);
            ghost.SetFloat("_Cull", 0f);
            var behind = new Material(Shader.Find("Hidden/Internal-Colored"));
            behind.SetColor("_Color", Color.red);
            behind.SetFloat("_Cull", 0f);
            behind.SetFloat("_ZTest", (float)CompareFunction.LessEqual);
            var quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            var target = new RenderTexture(4, 4, 24, RenderTextureFormat.ARGB32);
            var before = Shader.GetGlobalFloat("_AlphaToMaskAvailable");
            using var commands = new CommandBuffer();
            commands.SetRenderTarget(target);
            commands.ClearRenderTarget(true, true, Color.black);
            commands.SetViewProjectionMatrices(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1f, 1f, -1f)), Matrix4x4.Ortho(-0.5f, 0.5f, -0.5f, 0.5f, 0.1f, 10f));
            commands.SetGlobalFloat("_AlphaToMaskAvailable", alphaToMask);
            commands.DrawMesh(quad, Matrix4x4.Translate(Vector3.forward), ghost, 0, ghost.FindPass("GhostDepth"));
            commands.DrawMesh(quad, Matrix4x4.Translate(Vector3.forward * 2f), behind);
            commands.SetGlobalFloat("_AlphaToMaskAvailable", before);
            Graphics.ExecuteCommandBuffer(commands);
            RenderTexture.active = target;
            var picture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            picture.ReadPixels(new Rect(0, 0, 4, 4), 0, 0);
            RenderTexture.active = null;

            Assert.That(picture.GetPixel(1, 2).r, Is.GreaterThan(0.5f), "seen through a gap that is almost a strand");
            Assert.That(picture.GetPixel(2, 2).r, Is.LessThan(0.1f), "hidden by a strand");
            foreach (var made in new Object[] { strands, ghost, behind, target, picture })
            {
                Object.DestroyImmediate(made);
            }
        }

        /// <summary>A value of a material outside its buffer costs every melting part a draw call of its own.</summary>
        [TestCase("Game/Ghost")]
        [TestCase("Game/Melting")]
        public void Batcher_takes_our_shaders(string name)
        {
            var ask = typeof(ShaderUtil).GetMethod("GetSRPBatcherCompatibilityCode", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            Assume.That(ask, Is.Not.Null);
            Assert.That(ask.Invoke(null, new object[] { Shader.Find(name), 0 }), Is.Zero);
        }
    }
}
