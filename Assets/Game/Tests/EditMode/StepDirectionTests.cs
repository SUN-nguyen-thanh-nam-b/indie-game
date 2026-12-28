using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class StepDirectionTests
    {
        const float Tolerance = 0.01f;

        [TestCase(0f, 0f, 0.3f, 0f, 3f, TestName = "Forward")]
        [TestCase(0f, 0f, -0.3f, 0f, -3f, TestName = "Backward")]
        [TestCase(0f, 0.3f, 0f, 3f, 0f, TestName = "Right")]
        [TestCase(90f, 0.3f, 0f, 0f, 3f, TestName = "Forward_when_facing_east")]
        [TestCase(180f, 0.3f, 0f, -3f, 0f, TestName = "Left_when_facing_south")]
        public void Speed_is_seen_from_the_way_the_body_faces(float yaw, float x, float z, float right, float forward)
        {
            var local = StepDirection.Local(new Vector3(5f, 0f, 5f), new Vector3(5f + x, 0.4f, 5f + z), yaw, 0.1f);

            Assert.That(local.x, Is.EqualTo(right).Within(Tolerance));
            Assert.That(local.y, Is.EqualTo(forward).Within(Tolerance));
        }

        [Test]
        public void Being_moved_somewhere_else_is_not_walking()
        {
            Assert.That(StepDirection.Local(Vector3.zero, new Vector3(20f, 0f, 0f), 0f, 0.1f), Is.EqualTo(Vector2.zero));
            Assert.That(StepDirection.Local(Vector3.zero, new Vector3(1.19f, 0f, 0f), 0f, 0.1f).x, Is.EqualTo(11.9f).Within(Tolerance));
            Assert.That(StepDirection.Local(Vector3.zero, Vector3.one, 0f, 0f), Is.EqualTo(Vector2.zero));
        }
    }
}
