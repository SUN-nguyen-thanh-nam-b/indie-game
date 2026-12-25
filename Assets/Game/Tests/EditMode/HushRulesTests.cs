using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class HushRulesTests
    {
        [TestCase(NoiseKind.Speech, 8f)]
        [TestCase(NoiseKind.Walkie, 8f)]
        [TestCase(NoiseKind.Sprint, 10f)]
        [TestCase(NoiseKind.Blow, 10f)]
        [TestCase(NoiseKind.Flashlight, 6f)]
        [TestCase(NoiseKind.Hammer, 15f)]
        public void Each_noise_carries_its_own_distance(NoiseKind kind, float radius) => Assert.That(HushRules.Radius(kind), Is.EqualTo(radius));

        [Test]
        public void Listener_hears_only_noises_that_reach_it()
        {
            var noises = new List<Noise> { new(NoiseKind.Speech, new Vector3(8.1f, 0f, 0f), 1), new(NoiseKind.Hammer, new Vector3(15.1f, 0f, 0f), 2) };
            Assert.That(HushRules.Heard(Vector3.zero, noises), Is.Null);
            noises.Add(new Noise(NoiseKind.Flashlight, new Vector3(0f, 0f, 5.9f), 3));
            Assert.That(HushRules.Heard(Vector3.zero, noises)?.Maker, Is.EqualTo(3));
        }

        [Test]
        public void The_noise_that_stands_out_most_wins()
        {
            var noises = new List<Noise> { new(NoiseKind.Speech, new Vector3(6f, 0f, 0f), 1), new(NoiseKind.Hammer, new Vector3(9f, 0f, 0f), 2) };
            Assert.That(HushRules.Heard(Vector3.zero, noises)?.Maker, Is.EqualTo(2));
        }

        [Test]
        public void Speech_counts_after_half_a_second_without_a_break()
        {
            var spoken = HushRules.Speak(0.3f, 0.1f, true);
            Assert.That(HushRules.IsSpeech(spoken), Is.False);
            Assert.That(HushRules.IsSpeech(HushRules.Speak(spoken, 0.11f, true)), Is.True);
            Assert.That(HushRules.Speak(spoken, 0.1f, false), Is.EqualTo(0f));
        }

        [Test]
        public void Mending_adds_up_over_several_visits()
        {
            Assert.That(HushRules.Mend(12f, 0.25f, false), Is.EqualTo(12f));
            Assert.That(HushRules.Mend(12f, 0.25f, true), Is.EqualTo(12.25f));
            Assert.That(HushRules.Mend(19.9f, 0.25f, true), Is.EqualTo(20f));
        }

        [TestCase(20f, true, true, 1.25f)]
        [TestCase(19.9f, true, true, 0f)]
        [TestCase(20f, false, true, 0f)]
        [TestCase(20f, true, false, 0f)]
        public void Bolt_slides_only_when_mended_held_and_the_listener_is_inside(float mended, bool held, bool inside, float expected) =>
            Assert.That(HushRules.Bolt(1f, 0.25f, mended, held, inside), Is.EqualTo(expected));

        [TestCase(2f, 0, HauntWinner.Heroes)]
        [TestCase(1.9f, 0, HauntWinner.Monsters)]
        [TestCase(1.9f, 1, HauntWinner.None)]
        public void Locking_it_in_wins_even_as_the_last_hero_falls(float bolted, int heroes, HauntWinner winner) =>
            Assert.That(HushRules.Evaluate(new HauntSnapshot(heroes, false, false), bolted), Is.EqualTo(winner));

        [TestCase(39.9, false)]
        [TestCase(40, true)]
        public void Forty_quiet_seconds_send_it_looking(double quiet, bool looks) => Assert.That(HushRules.TooQuiet(quiet), Is.EqualTo(looks));
    }
}
