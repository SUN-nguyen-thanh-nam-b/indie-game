using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class SealProgressTests
    {
        [TestCase(4, 6f)]
        [TestCase(8, 4f)]
        [TestCase(1, 7.5f)]
        [TestCase(20, 2f)]
        public void Seconds_to_break_drop_with_knowledge(int knowledge, float seconds)
        {
            Assert.That(SealProgress.SecondsToBreak(knowledge), Is.EqualTo(seconds).Within(0.0001f));
        }

        [Test]
        public void Half_of_six_seconds_is_half_a_seal()
        {
            Assert.That(SealProgress.Advance(0f, 3f, 4), Is.EqualTo(0.5f).Within(0.0001f));
        }

        [Test]
        public void Nobody_inside_keeps_the_progress()
        {
            Assert.That(SealProgress.Advance(0.5f, 1f, 0), Is.EqualTo(0.5f).Within(0.0001f));
        }

        [Test]
        public void Progress_stops_at_one()
        {
            Assert.That(SealProgress.Advance(0.9f, 10f, 4), Is.EqualTo(1f));
        }
    }
}
