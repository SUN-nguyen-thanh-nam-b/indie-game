using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class FallRulesTests
    {
        [TestCase(0f, 1f)]
        [TestCase(0.9f, 1f)]
        [TestCase(1.5f, 0.5f)]
        [TestCase(2f, 0f)]
        [TestCase(5f, 0f)]
        public void A_fallen_body_lies_for_a_moment_and_then_melts_away(float age, float left)
        {
            Assert.That(FallRules.Alpha(age), Is.EqualTo(left).Within(0.01f));
        }
    }
}
