using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class PsychicRulesTests
    {
        [Test]
        public void Granted_psychic_needs_no_item() =>
            Assert.That((PsychicRules.HasAttack(true, new string[0]), PsychicRules.HasAttack(false, new string[0])), Is.EqualTo((true, false)));

        [Test]
        public void Planchette_still_gives_the_attack() =>
            Assert.That(PsychicRules.HasAttack(false, new[] { "planchette" }), Is.True);

        [Test]
        public void Pick_ignores_allies_ghosts_hidden_far_and_off_aim()
        {
            var list = new[]
            {
                new PsychicCandidate(new Vector3(0, 0, 5), hostile: false, alive: true, visible: true),
                new PsychicCandidate(new Vector3(0, 0, 6), true, false, true),
                new PsychicCandidate(new Vector3(0, 0, 7), true, true, false),
                new PsychicCandidate(new Vector3(0, 0, 12.5f), true, true, true),
                new PsychicCandidate(new Vector3(5, 0, 5), true, true, true),
            };

            Assert.That(PsychicRules.PickTarget(Vector3.zero, Vector3.forward, list), Is.EqualTo(-1));
        }

        [Test]
        public void Pick_prefers_the_one_closest_to_the_aim()
        {
            var list = new[]
            {
                new PsychicCandidate(new Vector3(1.5f, 0, 8), true, true, true),
                new PsychicCandidate(new Vector3(0.2f, 0, 10), true, true, true),
            };

            Assert.That(PsychicRules.PickTarget(Vector3.zero, Vector3.forward, list), Is.EqualTo(1));
        }

        [Test]
        public void Pick_accepts_the_edge_of_range_and_aim()
        {
            var edge = Quaternion.Euler(0, PsychicRules.AimHalfAngle - 0.5f, 0) * Vector3.forward * (PsychicRules.Range - 0.1f);
            var list = new[] { new PsychicCandidate(edge, true, true, true) };

            Assert.That(PsychicRules.PickTarget(Vector3.zero, Vector3.forward, list), Is.EqualTo(0));
        }

        [Test]
        public void Nearest_pick_takes_the_closest_visible_hostile_in_any_direction()
        {
            var list = new[]
            {
                new PsychicCandidate(new Vector3(0, 0, 5), true, true, false),
                new PsychicCandidate(new Vector3(-9, 0, 0), true, true, true),
                new PsychicCandidate(new Vector3(0, 0, -7), true, true, true),
                new PsychicCandidate(new Vector3(3, 0, 0), false, true, true),
                new PsychicCandidate(new Vector3(0, 0, 4), true, false, true),
            };

            Assert.That(PsychicRules.PickNearest(Vector3.zero, list), Is.EqualTo(2));
        }

        [Test]
        public void Nearest_pick_ignores_anyone_past_range()
        {
            var list = new[] { new PsychicCandidate(new Vector3(0, 0, PsychicRules.Range + 0.5f), true, true, true) };

            Assert.That(PsychicRules.PickNearest(Vector3.zero, list), Is.EqualTo(-1));
        }

        [Test]
        public void Cannot_cast_without_fight_life_item_or_cooldown()
        {
            Assert.That(PsychicRules.CanCast(true, true, true, 10, 10), Is.True);
            Assert.That(PsychicRules.CanCast(false, true, true, 10, 0), Is.False);
            Assert.That(PsychicRules.CanCast(true, false, true, 10, 0), Is.False);
            Assert.That(PsychicRules.CanCast(true, true, false, 10, 0), Is.False);
            Assert.That(PsychicRules.CanCast(true, true, true, 9.9, 10), Is.False);
        }

        [Test]
        public void Miss_veers_between_ten_and_twenty_degrees()
        {
            var random = new System.Random(5);
            for (var i = 0; i < 50; i++)
            {
                var direction = PsychicRules.MissDirection(Vector3.forward * 6, random);
                Assert.That(Vector3.Angle(Vector3.forward, direction), Is.InRange(10f, 20f));
                Assert.That(direction.magnitude, Is.EqualTo(1f).Within(1e-4f));
            }
        }
    }
}
