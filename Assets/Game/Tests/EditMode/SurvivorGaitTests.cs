using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class SurvivorGaitTests
    {
        [TestCase(0f, false)]
        [TestCase(0.2f, false)]
        [TestCase(0.21f, true)]
        [TestCase(3f, true)]
        public void Walks_above_a_fifth_of_a_metre_per_second(float speed, bool walks)
        {
            Assert.That(SurvivorGait.Walks(speed), Is.EqualTo(walks));
        }

        [TestCase(1.6f, 1f)]
        [TestCase(3f, 1.875f)]
        [TestCase(0f, 0f)]
        public void Walk_rate_follows_speed(float speed, float rate)
        {
            Assert.That(SurvivorGait.Rate(speed), Is.EqualTo(rate).Within(1e-4f));
        }

        [Test]
        public void Speed_is_horizontal_distance_over_time()
        {
            var speed = SurvivorGait.Speed(new UnityEngine.Vector3(0f, 0f, 0f), new UnityEngine.Vector3(0.3f, 5f, 0.4f), 0.5f);

            Assert.That(speed, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(SurvivorGait.Speed(UnityEngine.Vector3.zero, UnityEngine.Vector3.one, 0f), Is.EqualTo(0f));
        }
    }
}
