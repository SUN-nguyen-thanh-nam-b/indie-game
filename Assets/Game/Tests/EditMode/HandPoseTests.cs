using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Hands that look alive: straight wrists, fingers round what they hold, and no fists at rest.</summary>
    public sealed class HandPoseTests : PosedHands
    {
        public HandPoseTests(string id) : base(id)
        {
        }

        [TestCase(false, 0f)]
        [TestCase(true, 0f)]
        [TestCase(true, -40f)]
        [TestCase(true, 40f)]
        public void Torch_is_held_with_a_straight_wrist(bool shining, float pitch)
        {
            Pose(shining, pitch, false);

            Assert.That(WristBend("_l"), Is.LessThan(32f));
        }

        [TestCase(0f, 0f)]
        [TestCase(-40f, 40f)]
        [TestCase(40f, -40f)]
        [TestCase(-60f, 60f)]
        [TestCase(60f, -60f)]
        public void Torch_points_where_the_eyes_look(float pitch, float elevation)
        {
            Pose(true, pitch, false);

            var beam = Item("Flashlight").forward;
            Assert.That(Mathf.Asin(beam.y) * Mathf.Rad2Deg, Is.EqualTo(elevation).Within(12f));
            Assert.That(Vector3.Angle(new Vector3(beam.x, 0f, beam.z), Vector3.forward), Is.LessThan(15f));
        }

        [TestCase(-40f)]
        [TestCase(0f)]
        [TestCase(40f)]
        public void Torch_shines_from_beside_the_eyes(float pitch)
        {
            Pose(true, pitch, false);

            var torch = At("middle_01_l");
            var head = At("head");
            Assert.That(torch.y - head.y, Is.InRange(-0.08f, 0.22f), "as high as the face");
            Assert.That(head.x - torch.x, Is.InRange(0.12f, 0.32f), "beside the cheek, not in it");
            Assert.That(torch.z, Is.GreaterThan(At("upperarm_l").z - 0.02f), "not behind the shoulder");
        }

        [TestCase(true, -60f, false, 0f)]
        [TestCase(true, 60f, true, 0f)]
        [TestCase(false, 0f, false, 5f)]
        public void No_part_reaches_outside_the_box_it_is_culled_by(bool shining, float pitch, bool talking, float forward)
        {
            Pose(shining, pitch, talking, forward);

            foreach (var part in body.Parts.OfType<SkinnedMeshRenderer>())
            {
                var baked = new Mesh();
                part.BakeMesh(baked, true);
                var outside = baked.vertices.Select(part.transform.TransformPoint).Count(point => part.bounds.SqrDistance(point) > 0.0001f);
                Object.DestroyImmediate(baked);
                Assert.That(outside, Is.Zero, part.name);
            }
        }

        [Test]
        public void Torch_hangs_down_when_it_is_off()
        {
            Pose(false, 0f, false);

            Assert.That(At("hand_l").y, Is.LessThan(At("spine_01").y));
        }

        [TestCase(false, 0f, 0f)]
        [TestCase(true, 0f, 0f)]
        [TestCase(true, -40f, 0f)]
        [TestCase(true, 0f, 3f)]
        public void Fingers_and_thumb_lie_on_the_torch(bool shining, float pitch, float forward)
        {
            Pose(shining, pitch, false, forward);

            var torch = Item("Flashlight");
            foreach (var finger in Fingers.Append("thumb"))
            {
                Assert.That(FromAxis(torch, Tip(finger, "_l")), Is.InRange(0.016f, 0.036f), finger);
            }
        }

        [Test]
        public void Thumb_closes_the_grip_from_the_other_side()
        {
            Pose(true, 0f, false);

            var torch = Item("Flashlight");
            Vector3 Out(string finger) => Vector3.ProjectOnPlane(Tip(finger, "_l") - torch.position, torch.forward);
            Assert.That(Vector3.Angle(Out("thumb"), At("middle_02_l") - torch.position), Is.GreaterThan(90f));
        }

        [TestCase(0f)]
        [TestCase(3f)]
        public void Empty_hand_hangs_loose(float forward)
        {
            Pose(false, 0f, false, forward);

            foreach (var finger in Fingers)
            {
                Assert.That(Curl(finger, "_r"), Is.InRange(25f, 115f), finger);
            }
        }
    }
}
