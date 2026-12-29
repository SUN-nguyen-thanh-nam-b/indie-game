using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    public sealed class CharacterBodyTests
    {
        static readonly CharacterProfile Linh = CharacterRoster.For("linh");

        CharacterCatalog catalog;
        CharacterBody body;

        [SetUp]
        public void SetUp()
        {
            catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(CharacterAssets.CatalogPath);
            Assert.That(catalog, Is.Not.Null, CharacterAssets.CatalogPath);
            body = new GameObject("Body").AddComponent<CharacterBody>();
            var serialized = new SerializedObject(body);
            serialized.FindProperty("catalog").objectReferenceValue = catalog;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            if (body != null)
            {
                Object.DestroyImmediate(body.gameObject);
            }
        }

        IEnumerable<SkinnedMeshRenderer> Skinned => body.Parts.Cast<SkinnedMeshRenderer>();

        SkinnedMeshRenderer Worn(string item) => Skinned.FirstOrDefault(part => part.name == item);

        [Test]
        public void Every_part_hangs_on_one_skeleton()
        {
            body.Dress(Linh, Linh.Outfit);

            Assert.That(body.Parts, Is.Not.Empty);
            var pelvis = body.GetComponentsInChildren<Transform>().Where(bone => bone.name == "pelvis").ToList();
            Assert.That(pelvis, Has.Count.EqualTo(1));
            foreach (var part in Skinned)
            {
                Assert.That(part.bones, Is.Not.Empty.And.None.Null, part.name);
                Assert.That(part.bones.All(bone => bone.IsChildOf(body.transform)), Is.True, part.name);
                Assert.That(part.rootBone, Is.Not.Null, part.name);
            }
        }

        [Test]
        public void Whole_outfit_is_worn_and_nothing_else_is_drawn()
        {
            body.Dress(Linh, Linh.Outfit);

            foreach (var item in new[] { "top_parka", "bottom_jeans", "shoes_low_boots", "hat_pom_beanie", "scarf_red", "hair_ponytail_underhat" })
            {
                Assert.That(Worn(item), Is.Not.Null, item);
            }

            Assert.That(body.GetComponentsInChildren<Renderer>(), Is.EquivalentTo(body.Parts));
        }

        [Test]
        public void Figure_is_scaled_to_the_height_of_the_character()
        {
            body.Dress(Linh, Linh.Outfit);

            Assert.That(body.transform.localScale.y, Is.EqualTo(0.98f).Within(1e-4f));
        }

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
        public void Taking_the_hat_off_swaps_the_hair_and_leaves_the_rest_alone()
        {
            body.Dress(Linh, Linh.Outfit.With(OutfitSlot.Hat, null));
            var top = Worn("top_parka");
            Assert.That(Worn("hair_ponytail"), Is.Not.Null);

            body.Dress(Linh, Linh.Outfit);

            Assert.That(Worn("top_parka"), Is.SameAs(top));
            Assert.That(Worn("hair_ponytail_underhat"), Is.Not.Null);
            Assert.That(Worn("hair_ponytail"), Is.Null);
            Assert.That(body.GetComponentsInChildren<Renderer>(true).Any(part => part.name.StartsWith("hair_ponytail") && !body.Parts.Contains(part)), Is.False);
        }

        [Test]
        public void Linh_is_mustard_in_every_top()
        {
            foreach (var top in new[] { "top_parka", "top_sweater_cable" })
            {
                body.Dress(Linh, Linh.Outfit.With(OutfitSlot.Top, top));

                Assert.That(Worn(top).sharedMaterials.Select(material => (Color32)material.GetColor("_BaseColor")), Does.Contain((Color32)Linh.Signature), top);
            }
        }

        [Test]
        public void Changing_the_colour_of_a_scarf_changes_what_is_drawn()
        {
            body.Dress(Linh, Linh.Outfit);
            var red = Worn("scarf_red").sharedMaterials;

            body.Dress(Linh, Linh.Outfit.With(OutfitSlot.Scarf, "scarf_navy"));

            Assert.That(Worn("scarf_red"), Is.Null);
            Assert.That(Worn("scarf_navy").sharedMaterials, Is.Not.EqualTo(red));
        }

        [Test]
        public void Gloves_replace_the_hands_until_they_come_off()
        {
            body.Dress(Linh, Linh.Outfit.With(OutfitSlot.Gloves, "gloves_wool"));
            Assert.That(Worn("gloves_wool"), Is.Not.Null);
            Assert.That(Worn("Hands"), Is.Null);
            Assert.That(body.GetComponentsInChildren<Renderer>(), Is.EquivalentTo(body.Parts));

            body.Dress(Linh, Linh.Outfit);
            Assert.That(Worn("gloves_wool"), Is.Null);
            Assert.That(Worn("Hands"), Is.Not.Null);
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

        [Test]
        public void Dressing_is_announced_once_the_clothes_are_on()
        {
            var worn = 0;
            body.Dressed += () => worn = body.Parts.Count;

            body.Dress(Linh, Linh.Outfit);

            Assert.That(worn, Is.EqualTo(body.Parts.Count).And.GreaterThan(0));
        }

        [Test]
        public void Lighter_meshes_take_over_at_a_distance_and_nothing_ever_disappears()
        {
            body.Dress(Linh, Linh.Outfit);

            var levels = body.GetComponent<LODGroup>().GetLODs();
            Assert.That(levels, Has.Length.EqualTo(2));
            Assert.That(levels[0].renderers.Any(part => part.name.EndsWith("Far")), Is.False);
            Assert.That(levels[1].renderers.Select(part => part.name), Does.Contain("top_parkaFar").And.Not.Contain("top_parka").And.Contain("hat_pom_beanie"));
            Assert.That(levels[0].renderers.Union(levels[1].renderers), Is.EquivalentTo(body.Parts));
            Assert.That(levels[1].screenRelativeTransitionHeight, Is.Zero);
        }

        [Test]
        public void Walking_moves_the_clothes()
        {
            body.Dress(Linh, Linh.Outfit);
            var hand = body.GetComponentsInChildren<Transform>().Single(bone => bone.name == "hand_l");
            var rest = hand.position;

            body.Animator.Rebind();
            body.Animator.SetFloat("Speed", 3f);
            body.Animator.Update(0.5f);
            body.Animator.Update(0.3f);

            Assert.That(Vector3.Distance(hand.position, rest), Is.GreaterThan(0.1f));
            Assert.That(Worn("top_parka").bones.Contains(hand.parent), Is.True, "the sleeve hangs on the same arm");
        }
    }
}
