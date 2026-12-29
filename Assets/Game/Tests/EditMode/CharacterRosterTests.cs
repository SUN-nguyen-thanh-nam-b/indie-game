using System;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class CharacterRosterTests
    {
        [Test]
        public void Six_friends_in_order_three_of_each_build()
        {
            Assert.That(CharacterRoster.All.Select(c => c.Id), Is.EqualTo(new[] { "linh", "marta", "amara", "tomas", "kofi", "henrik" }));
            Assert.That(CharacterRoster.All.Count(c => c.Build == BodyBuild.Female), Is.EqualTo(3));
            Assert.That(CharacterRoster.All.Select(c => c.Name), Has.None.Null.And.Unique);
        }

        [Test]
        public void Heights_differ_a_little_and_every_top_is_its_own()
        {
            Assert.That(CharacterRoster.All, Is.Not.Empty);
            Assert.That(CharacterRoster.All.Select(c => c.Height), Is.All.InRange(0.97f, 1.03f));
            Assert.That(CharacterRoster.All.Select(c => c.Outfit.Item(OutfitSlot.Top)), Is.Unique);
        }

        [Test]
        public void Signature_colours_are_easy_to_tell_apart()
        {
            var all = CharacterRoster.All;
            Assert.That(all, Is.Not.Empty);
            foreach (var a in all)
            {
                foreach (var b in all.Where(c => c != a))
                {
                    var gap = new Vector3(a.Signature.r - b.Signature.r, a.Signature.g - b.Signature.g, a.Signature.b - b.Signature.b).magnitude;
                    Assert.That(gap, Is.GreaterThanOrEqualTo(0.25f), $"{a.Id} and {b.Id}");
                }
            }
        }

        /// <summary>The table approved on 2026-12-29.</summary>
        [TestCase("linh", BodyBuild.Female, 0.98f, "D8931F", "hair_ponytail hat_pom_beanie scarf_red top_parka bottom_jeans shoes_low_boots -")]
        [TestCase("marta", BodyBuild.Female, 1.01f, "8F5A9C", "hair_short_marta - - top_sweater_cable bottom_skirt_wool shoes_high_boots -")]
        [TestCase("amara", BodyBuild.Female, 1.03f, "33ADA8", "hair_braids - scarf_teal top_coat_long bottom_trousers_dark shoes_low_black -")]
        [TestCase("tomas", BodyBuild.Male, 0.97f, "A8452C", "hair_parted - - top_jacket_boxy bottom_trousers_olive shoes_low_boots -")]
        [TestCase("kofi", BodyBuild.Male, 1.03f, "E3D8BE", "hair_cropped - - top_puffer bottom_trousers_grey shoes_low_black gloves_wool")]
        [TestCase("henrik", BodyBuild.Male, 1f, "7C8C62", "hair_silver hat_plain_beanie - top_sweater_heavy bottom_corduroy shoes_high_black -")]
        public void Everybody_looks_as_agreed(string id, BodyBuild build, float height, string signature, string worn)
        {
            var character = CharacterRoster.For(id);
            var slots = new[] { OutfitSlot.Hair, OutfitSlot.Hat, OutfitSlot.Scarf, OutfitSlot.Top, OutfitSlot.Bottom, OutfitSlot.Shoes, OutfitSlot.Gloves };

            Assert.That((character.Build, character.Height, ColorUtility.ToHtmlStringRGB(character.Signature)), Is.EqualTo((build, height, signature)));
            Assert.That(string.Join(" ", slots.Select(slot => character.Outfit.Item(slot) ?? "-")), Is.EqualTo(worn));
        }

        [Test]
        public void Item_ids_start_with_their_slot()
        {
            Assert.That(CharacterRoster.All, Is.Not.Empty);
            foreach (var character in CharacterRoster.All)
            {
                foreach (OutfitSlot slot in Enum.GetValues(typeof(OutfitSlot)))
                {
                    var item = character.Outfit.Item(slot);
                    Assert.That(item == null || item.StartsWith(slot.ToString().ToLowerInvariant() + "_"), Is.True, $"{character.Id} {slot} {item}");
                }
            }
        }

        [TestCase("henrik", "henrik")]
        [TestCase("nobody", "linh")]
        [TestCase("", "linh")]
        [TestCase(null, "linh")]
        public void Unknown_ids_fall_back_to_the_first(string id, string expected)
        {
            Assert.That(CharacterRoster.For(id)?.Id, Is.EqualTo(expected));
        }
    }
}
