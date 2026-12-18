using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class PlayerMotionTests
    {
        const float Tolerance = 0.0001f;

        static void AssertVector(Vector3 expected, Vector3 actual)
        {
            Assert.That(Vector3.Distance(expected, actual), Is.LessThan(Tolerance), $"expected {expected} but was {actual}");
        }

        [Test]
        public void Forward_input_walks_at_walk_speed()
        {
            AssertVector(new Vector3(0f, 0f, 3f), PlayerMotion.PlanarVelocity(new Vector2(0f, 1f), PlayerMotion.WalkSpeed, 0f));
        }

        [Test]
        public void Forward_input_moves_at_the_given_speed()
        {
            AssertVector(new Vector3(0f, 0f, 6f), PlayerMotion.PlanarVelocity(new Vector2(0f, 1f), 6f, 0f));
        }

        [TestCase(false, 1, 3f)]
        [TestCase(false, 8, 3f)]
        [TestCase(true, 4, 5f)]
        [TestCase(true, 8, 6f)]
        public void Only_sprint_follows_speed_trait(bool sprint, int speedLevel, float expected)
        {
            Assert.That(PlayerMotion.MoveSpeed(sprint, speedLevel), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void Diagonal_input_is_not_faster_than_straight()
        {
            Assert.That(PlayerMotion.PlanarVelocity(new Vector2(1f, 1f), PlayerMotion.WalkSpeed, 0f).magnitude, Is.EqualTo(3f).Within(Tolerance));
        }

        [Test]
        public void Partial_input_moves_slower()
        {
            AssertVector(new Vector3(0f, 0f, 1.5f), PlayerMotion.PlanarVelocity(new Vector2(0f, 0.5f), PlayerMotion.WalkSpeed, 0f));
        }

        [Test]
        public void Yaw_turns_forward_input_toward_facing()
        {
            AssertVector(new Vector3(3f, 0f, 0f), PlayerMotion.PlanarVelocity(new Vector2(0f, 1f), PlayerMotion.WalkSpeed, 90f));
        }

        [Test]
        public void No_input_stands_still()
        {
            AssertVector(Vector3.zero, PlayerMotion.PlanarVelocity(Vector2.zero, PlayerMotion.WalkSpeed, 45f));
        }

        [TestCase(1, 4.25f)]
        [TestCase(4, 5f)]
        [TestCase(8, 6f)]
        public void Sprint_speed_follows_speed_trait(int speedLevel, float expected)
        {
            Assert.That(PlayerMotion.SprintSpeedFor(speedLevel), Is.EqualTo(expected).Within(Tolerance));
        }

        [TestCase(120f, 85f)]
        [TestCase(-120f, -85f)]
        [TestCase(30f, 30f)]
        public void Pitch_is_clamped_to_look_limits(float pitch, float expected)
        {
            Assert.That(PlayerMotion.ClampPitch(pitch), Is.EqualTo(expected));
        }
    }
}
