using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    /// <summary>The same body as a friend, as the traitor, as a ghost and as one's own shadow.</summary>
    public sealed class CharacterBodyLookTests : BodyInEditor
    {
        [Test]
        public void Look_set_before_dressing_still_holds()
        {
            body.Show(BodyMode.Hidden, BodyLook.Ghost);
            body.Dress(Linh, Linh.Outfit);

            Assert.That(body.Parts, Is.Not.Empty);
            Assert.That(body.Parts.Any(part => part.enabled), Is.False);
        }

        [Test]
        public void Traitor_is_black_all_over_and_gets_the_own_materials_back()
        {
            body.Dress(Linh, Linh.Outfit);
            var own = body.Parts.ToDictionary(part => part, part => part.sharedMaterials);
            Assert.That(own, Is.Not.Empty);

            body.Show(BodyMode.Visible, BodyLook.Traitor);
            foreach (var part in body.Parts)
            {
                Assert.That(part.sharedMaterials.Where((_, i) => !IsPicture(own[part][i])), Is.All.EqualTo(catalog.Material(BodyLook.Traitor)), part.name);
                Assert.That(part.sharedMaterials, Has.Length.EqualTo(own[part].Length), part.name);
            }

            body.Show(BodyMode.Visible, BodyLook.Normal);
            foreach (var part in body.Parts)
            {
                Assert.That(part.sharedMaterials, Is.EqualTo(own[part]), part.name);
            }
        }

        [Test]
        public void Own_body_only_casts_shadows_on_a_layer_of_its_own()
        {
            body.Dress(Linh, Linh.Outfit);
            body.Show(BodyMode.ShadowsOnly, BodyLook.Normal);

            Assert.That(body.Parts, Is.Not.Empty);
            foreach (var part in body.Parts)
            {
                Assert.That(part.enabled, Is.True, part.name);
                Assert.That(part.shadowCastingMode, Is.EqualTo(ShadowCastingMode.ShadowsOnly), part.name);
                Assert.That(part.renderingLayerMask, Is.EqualTo(OwnBodyLight.Layer), part.name);
            }

            body.Show(BodyMode.Visible, BodyLook.Normal);
            Assert.That(body.Parts.Select(part => part.renderingLayerMask), Is.All.EqualTo((uint)RenderingLayerMask.defaultRenderingLayerMask));
        }

        [Test]
        public void Ghosts_cast_no_shadow_and_are_pale_all_over()
        {
            body.Dress(Linh, Linh.Outfit);
            body.Show(BodyMode.Visible, BodyLook.Ghost);

            Assert.That(body.Parts.Select(part => part.shadowCastingMode), Is.All.EqualTo(ShadowCastingMode.Off));
            var ghost = catalog.Material(BodyLook.Ghost);
            Assert.That(body.Parts.SelectMany(part => part.sharedMaterials).Select(material => material.shader), Is.All.EqualTo(ghost.shader));
            Assert.That(Worn("top_parka").sharedMaterials, Is.All.EqualTo(ghost));
            Assert.That(ghost.shader.name, Is.EqualTo("Game/Ghost"));
            Assert.That(ghost.renderQueue, Is.EqualTo((int)RenderQueue.Transparent));
        }

        static bool IsPicture(Material own) => own.IsKeywordEnabled("_ALPHATEST_ON") || own.name.StartsWith("chr_eye");

        [TestCase(BodyLook.Traitor)]
        [TestCase(BodyLook.Ghost)]
        public void Hair_lashes_and_brows_keep_their_outline_in_every_look(BodyLook look)
        {
            body.Dress(Linh, Linh.Outfit);
            var own = body.Parts.ToDictionary(part => part, part => part.sharedMaterials);
            var colour = catalog.Material(look).GetColor("_BaseColor");
            body.Show(BodyMode.Visible, look);
            var checkedParts = 0;
            foreach (var part in body.Parts)
            {
                for (var i = 0; i < own[part].Length; i++)
                {
                    if (!own[part][i].IsKeywordEnabled("_ALPHATEST_ON") || own[part][i].name.StartsWith("chr_eye"))
                    {
                        continue;
                    }

                    var shown = part.sharedMaterials[i];
                    checkedParts++;
                    Assert.That(shown.IsKeywordEnabled("_ALPHATEST_ON"), Is.True, part.name);
                    Assert.That(shown.GetTexture("_BaseMap"), Is.SameAs(own[part][i].GetTexture("_BaseMap")), part.name);
                    Assert.That(shown.GetFloat("_Cull"), Is.EqualTo((float)CullMode.Off), part.name);
                    Assert.That(shown.GetColor("_BaseColor"), Is.EqualTo(colour), part.name);
                    Assert.That(shown.GetFloat("_Cutoff"), Is.EqualTo(own[part][i].GetFloat("_Cutoff") * colour.a).Within(1e-4f), part.name);
                }
            }

            Assert.That(checkedParts, Is.GreaterThanOrEqualTo(3), "hair, lashes, brows");
        }

        [TestCase(BodyLook.Traitor)]
        [TestCase(BodyLook.Ghost)]
        public void Eyes_still_look_at_you_in_every_look(BodyLook look)
        {
            body.Dress(Linh, Linh.Outfit);
            var iris = Worn("Eyes").sharedMaterial.GetTexture("_BaseMap");
            Assert.That(iris, Is.Not.Null);

            body.Show(BodyMode.Visible, look);

            Assert.That(Worn("Eyes").sharedMaterial.GetTexture("_BaseMap"), Is.SameAs(iris));
        }

        [TestCase("Game/Ghost")]
        [TestCase("Game/Melting")]
        public void Our_own_shaders_compile(string shader) =>
            Assert.That(ShaderUtil.GetShaderMessages(Shader.Find(shader)).Where(message => message.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error)
                .Select(message => message.message), Is.Empty);

        [Test]
        public void A_look_is_made_once_and_then_shared()
        {
            body.Dress(Linh, Linh.Outfit);
            body.Show(BodyMode.Visible, BodyLook.Ghost);
            var first = body.Parts.Select(part => part.sharedMaterial).ToArray();
            body.Show(BodyMode.Visible, BodyLook.Normal);
            body.Show(BodyMode.Visible, BodyLook.Ghost);

            Assert.That(body.Parts.Select(part => part.sharedMaterial), Is.EqualTo(first));
        }

        [Test]
        public void Things_in_the_hand_follow_the_look_too()
        {
            body.Dress(Linh, Linh.Outfit);
            body.Show(BodyMode.ShadowsOnly, BodyLook.Traitor);
            var held = GameObject.CreatePrimitive(PrimitiveType.Cube).GetComponent<Renderer>();
            held.transform.SetParent(body.transform, false);

            body.AddHeld(held);

            Assert.That(body.Parts, Does.Contain(held));
            Assert.That(held.shadowCastingMode, Is.EqualTo(ShadowCastingMode.ShadowsOnly));
            Assert.That(held.sharedMaterial, Is.EqualTo(catalog.Material(BodyLook.Traitor)));
        }
    }
}
