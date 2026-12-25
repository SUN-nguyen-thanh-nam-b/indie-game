using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class LightBeamTests
    {
        static bool Lit(Vector3 point) => LightBeam.Contains(Vector3.zero, Vector3.forward, point, 15f, 55f);

        static Vector3 At(float degrees, float distance) => Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * distance;

        [Test]
        public void Point_straight_ahead_is_lit() => Assert.That(Lit(At(0f, 10f)), Is.True);

        [TestCase(27f, true)]
        [TestCase(-27f, true)]
        [TestCase(28f, false)]
        [TestCase(180f, false)]
        public void Cone_is_half_the_outer_angle_each_way(float degrees, bool lit) => Assert.That(Lit(At(degrees, 10f)), Is.EqualTo(lit));

        [TestCase(14.9f, true)]
        [TestCase(15.1f, false)]
        public void Beam_ends_at_its_range(float distance, bool lit) => Assert.That(Lit(At(0f, distance)), Is.EqualTo(lit));

        [Test]
        public void Looking_up_past_the_point_leaves_it_dark() =>
            Assert.That(LightBeam.Contains(Vector3.zero, Quaternion.Euler(-40f, 0f, 0f) * Vector3.forward, At(0f, 5f), 15f, 55f), Is.False);

        [Test]
        public void Point_on_the_lamp_itself_is_lit() => Assert.That(Lit(Vector3.zero), Is.True);
    }
}
