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
