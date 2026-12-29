using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Hands that look alive: straight wrists, fingers round what they hold, and no fists at rest.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class HandPoseTests
    {
        readonly CharacterProfile who;

        public HandPoseTests(string id) => who = CharacterRoster.For(id);

        const float Frame = 1f / 60f;
        const float FingerReach = 0.8f;

        static readonly string[] Fingers = { "index", "middle", "ring", "pinky" };

        readonly Dictionary<string, Vector3> tips = new();

        GameObject player;
        CharacterBody body;
        LivingSpine spine;
        HeldItems held;

        [SetUp]
        public void SetUp()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            body = player.GetComponentInChildren<CharacterBody>();
            held = player.GetComponent<HeldItems>();
            spine = body.GetComponent<LivingSpine>();
            Assert.That(spine, Is.Not.Null, "the player prefab has a stiff back");
            body.Dress(who, who.Outfit);
            body.transform.localScale = Vector3.one;
            body.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            body.Animator.Rebind();
            RememberTips();
            body.Animator.SetFloat("StepRate", 1f);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(player);

        void Pose(bool torchUp, float pitch, bool radioUp, float forward = 0f)
        {
            held.Carry(true, true, radioUp);
            body.Animator.SetBool("TorchUp", torchUp);
            body.Animator.SetBool("RadioUp", radioUp);
            body.Animator.SetFloat("LookPitch", pitch);
            body.Animator.SetFloat("MoveY", forward);
            spine.Straighten();
            for (var time = 0f; time < 1f; time += Frame)
            {
                body.Animator.Update(Frame);
            }

            spine.Aim(pitch, 0f);
            spine.Bend();
        }

        Vector3 At(string bone) => body.Bone(bone).position;

        float WristBend(string side) =>
            Vector3.Angle(At("hand" + side) - At("lowerarm" + side), At("middle_01" + side) - At("hand" + side));

        /// <summary>The skeleton ends at the last joint; the tip goes on from there as straight as it did at rest.</summary>
        void RememberTips()
        {
            foreach (var finger in Fingers.Append("thumb"))
            {
                foreach (var side in new[] { "_l", "_r" })
                {
                    var last = body.Bone($"{finger}_03{side}");
                    tips[finger + side] = last.InverseTransformPoint(last.position + (last.position - At($"{finger}_02{side}")) * FingerReach);
                }
            }
        }

        Vector3 Tip(string finger, string side) => body.Bone($"{finger}_03{side}").TransformPoint(tips[finger + side]);

        float Curl(string finger, string side) =>
            Vector3.Angle(At("middle_01" + side) - At("hand" + side), Tip(finger, side) - At($"{finger}_03{side}"));

        Transform Item(string name) => body.Parts.First(part => part.name == name).transform;

        static float FromAxis(Transform item, Vector3 point) => Vector3.Cross(item.forward, point - item.position).magnitude;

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

        [Test]
        public void Walkie_is_held_with_a_straight_wrist()
        {
            Pose(true, 0f, true);

            Assert.That(WristBend("_r"), Is.LessThan(35f));
        }

        const float Case = 0.076f;

        /// <summary>Nodding over the walkie must not push the aerial through the nose.</summary>
        [TestCase(-60f)]
        [TestCase(-30f)]
        [TestCase(0f)]
        [TestCase(30f)]
        [TestCase(60f)]
        public void Walkie_never_touches_the_face(float pitch)
        {
            Pose(true, pitch, true);

            var walkie = Item("Walkie");
            var parts = walkie.GetComponent<MeshFilter>().sharedMesh.vertices.ToLookup(point => point.z > Case);
            var boxes = parts.Select(points => GeometryUtility.CalculateBounds(points.ToArray(), Matrix4x4.identity)).ToArray();
            var skin = body.Parts.OfType<SkinnedMeshRenderer>().First(part => part.name == "Skin");
            var baked = new Mesh();
            skin.BakeMesh(baked, true);
            var nearest = baked.vertices.Select(skin.transform.TransformPoint).Where(point => point.y > At("neck_01").y).Select(walkie.InverseTransformPoint)
                .Min(point => boxes.Min(box => Mathf.Sqrt(box.SqrDistance(point))));
            Object.DestroyImmediate(baked);

            Assert.That(nearest, Is.GreaterThan(0.008f), "metres from the skin to the walkie");
        }

        [Test]
        public void Aerial_leans_out_past_the_cheek()
        {
            Pose(true, 0f, true);

            var walkie = Item("Walkie");
            var tip = walkie.TransformPoint(walkie.GetComponent<MeshFilter>().sharedMesh.vertices.OrderByDescending(point => point.z).First());
            Assert.That(tip.x - At("head").x, Is.GreaterThan(0.065f), "metres beside the middle of the face");
            Assert.That(walkie.position.y, Is.InRange(At("head").y - 0.13f, At("head").y), "close enough to talk into");
            Assert.That(Mathf.Abs(walkie.position.x - At("head").x), Is.LessThan(0.1f), "before the mouth");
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
