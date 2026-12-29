using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class LookBendTests
    {
        [TestCase(-60f)]
        [TestCase(-20f)]
        [TestCase(0f)]
        [TestCase(20f)]
        [TestCase(60f)]
        public void Back_neck_and_head_together_look_where_the_eyes_do(float pitch)
        {
            var bend = LookBend.For(pitch);

            Assert.That(bend.Back + bend.Neck + bend.Head, Is.EqualTo(pitch).Within(0.01f));
        }

        [Test]
        public void Back_stoops_more_easily_than_it_arches()
        {
            Assert.That(LookBend.For(40f).Back, Is.EqualTo(14f).Within(0.01f));
            Assert.That(LookBend.For(-40f).Back, Is.EqualTo(-8f).Within(0.01f));
        }

        [TestCase(-89f)]
        [TestCase(89f)]
        public void Nobody_breaks_their_neck(float pitch)
        {
            var bend = LookBend.For(pitch);

            Assert.That(System.Math.Abs(bend.Neck + bend.Head), Is.LessThanOrEqualTo(55f));
        }
    }
}
