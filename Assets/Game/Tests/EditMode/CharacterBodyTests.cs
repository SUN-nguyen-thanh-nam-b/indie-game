using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class CharacterBodyTests : BodyInEditor
    {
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
            foreach (var top in Wardrobe.TopIds)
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

        /// <summary>The light meshes were approved at 11 to 12 m, on the PC quality level and with the view of the players.</summary>
        [TestCaseSource(typeof(Wardrobe), nameof(Wardrobe.People))]
        public void Nobody_loses_detail_nearer_than_eleven_metres(string id)
        {
            const float lodBias = 2f;
            const float view = 60f;
            var who = CharacterRoster.For(id);
            body.Dress(who, who.Outfit);

            var group = body.GetComponent<LODGroup>();
            var height = group.size * body.transform.lossyScale.y;
            var metres = height * lodBias / (2f * Mathf.Tan(view / 2f * Mathf.Deg2Rad) * group.GetLODs()[0].screenRelativeTransitionHeight);

            Assert.That(group.size, Is.EqualTo(1.8f).Within(0.001f));
            Assert.That(metres, Is.GreaterThanOrEqualTo(11f));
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

        /// <summary>Another version, a broken save: whoever would stand there in underwear or without feet wears their usual piece instead.</summary>
        [Test]
        public void What_cannot_be_drawn_gives_way_to_the_usual_piece()
        {
            body.Dress(Linh, Linh.Outfit.With(OutfitSlot.Top, "top_from_tomorrow").With(OutfitSlot.Shoes, "shoes_from_tomorrow").With(OutfitSlot.Gloves, "gloves_from_tomorrow"));

            Assert.That(Worn("top_parka"), Is.Not.Null);
            Assert.That(Worn("shoes_low_boots"), Is.Not.Null);
            Assert.That(Worn("Hands"), Is.Not.Null, "bare hands under gloves that are not there");
        }

        [Test]
        public void Clothes_that_run_through_each_other_are_not_worn_together()
        {
            body.Dress(Linh, Linh.Outfit.With(OutfitSlot.Top, "top_puffer"));

            Assert.That(Worn("top_puffer"), Is.Not.Null);
            Assert.That(Worn("scarf_red"), Is.Null);
        }
    }
}
