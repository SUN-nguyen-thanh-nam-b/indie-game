using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HauntRollTests
    {
        [TestCase(1, 2)]
        [TestCase(3, 6)]
        public void Threshold_is_twice_the_omen_count(int omenCount, int expected)
        {
            Assert.That(HauntRoll.Threshold(omenCount), Is.EqualTo(expected));
        }

        [Test]
        public void Low_roll_starts_the_haunt()
        {
            Assert.That(HauntRoll.Starts(new[] { 0, 0, 1, 0 }, 1), Is.True);
        }

        [Test]
        public void Roll_at_threshold_does_not_start()
        {
            Assert.That(HauntRoll.Starts(new[] { 1, 1, 0, 0 }, 1), Is.False);
        }

        [Test]
        public void Fourth_omen_always_starts()
        {
            Assert.That(HauntRoll.Starts(new[] { 3, 3, 3, 3 }, 4), Is.True);
        }

        [Test]
        public void High_roll_with_three_omens_does_not_start()
        {
            Assert.That(HauntRoll.Starts(new[] { 3, 3, 0, 0 }, 3), Is.False);
        }

        [Test]
        public void No_roll_after_haunt_started()
        {
            Assert.That(HauntRoll.ShouldRoll(HauntPhase.Exploring), Is.True);
            Assert.That(HauntRoll.ShouldRoll(HauntPhase.Haunt), Is.False);
            Assert.That(HauntRoll.ShouldRoll(HauntPhase.Ended), Is.False);
        }
    }
}
