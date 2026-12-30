using Game.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests.EditMode
{
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class LivingSpineTests : AnimatedFigure
    {
        public LivingSpineTests(string id) : base(id)
        {
        }

        LivingSpine spine;

        [SetUp]
        public void Stand()
        {
            spine = figure.AddComponent<LivingSpine>();
            Rest();
            Run(0.2f);
        }

        void Aim(float pitch, float twist)
        {
            spine.Aim(pitch, twist);
            spine.Bend();
        }

        [TestCase(-50f)]
        [TestCase(30f)]
        [TestCase(60f)]
        public void Head_looks_as_far_up_or_down_as_the_eyes(float pitch)
        {
            var before = Bone("head").rotation;
            Aim(pitch, 0f);

            var turned = Bone("head").rotation * Quaternion.Inverse(before);
            Assert.That(Quaternion.Angle(turned, Quaternion.Euler(pitch, 0f, 0f)), Is.LessThan(1f));
        }

        [Test]
        public void Bending_leaves_no_garbage()
        {
            Aim(40f, 20f);

            Assert.That(() => spine.Bend(), Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void Back_stoops_a_little_and_the_hips_stay()
        {
            var chest = Bone("spine_03").rotation;
            var hips = Bone("pelvis").rotation;
            Aim(40f, 0f);

            Assert.That(Quaternion.Angle(Bone("spine_03").rotation, chest), Is.EqualTo(14f).Within(0.5f));
            Assert.That(Bone("pelvis").rotation, Is.EqualTo(hips));
        }

        [Test]
        public void Chest_faces_ahead_while_the_feet_wait()
        {
            var chest = Bone("spine_03").rotation;
            var foot = Bone("foot_l").rotation;
            Aim(0f, 40f);

            Assert.That(Quaternion.Angle(Bone("spine_03").rotation, Quaternion.Euler(0f, 40f, 0f) * chest), Is.LessThan(0.5f));
            Assert.That(Quaternion.Angle(Bone("foot_l").rotation, foot), Is.LessThan(0.1f));
        }

        [Test]
        public void Twisted_people_still_nod_along_their_own_look()
        {
            var before = Bone("head").rotation;
            Aim(30f, 40f);

            var turned = Bone("head").rotation * Quaternion.Inverse(before);
            Assert.That(Quaternion.Angle(turned, Quaternion.Euler(30f, 40f, 0f)), Is.LessThan(1f));
        }

        [Test]
        public void Talking_moves_the_head_and_not_the_chest()
        {
            var head = Bone("head").rotation;
            var chest = Bone("spine_03").rotation;
            spine.Gesture = new Vector2(6f, 3f);
            Aim(0f, 0f);

            Assert.That(Quaternion.Angle(Bone("head").rotation, head), Is.EqualTo(6.7f).Within(0.3f));
            Assert.That(Quaternion.Angle(Bone("spine_03").rotation, chest), Is.LessThan(0.1f));
        }

        [Test]
        public void A_bend_is_not_added_twice_when_the_animator_rests()
        {
            Aim(40f, 20f);
            var once = Bone("head").rotation;
            for (var i = 0; i < 10; i++)
            {
                spine.Straighten();
                spine.Bend();
            }

            Assert.That(Quaternion.Angle(Bone("head").rotation, once), Is.LessThan(0.1f));
        }

        [Test]
        public void Another_skeleton_starts_straight()
        {
            Aim(40f, 0f);
            foreach (var name in new[] { "spine_01", "spine_02", "spine_03", "neck_01", "head" })
            {
                Assert.That(Bone(name), Is.Not.Null);
            }

            Object.DestroyImmediate(Bone("head").gameObject);
            Assert.DoesNotThrow(() => spine.Straighten());
        }

        /// <summary>Players who come over the network are turned after the animator has been told about their feet.</summary>
        [Test]
        public void Feet_stay_when_the_player_above_them_turns_later_in_the_frame()
        {
            var player = new GameObject("Player").transform;
            figure.transform.SetParent(player, false);
            var (foot, chest) = (Bone("foot_l").rotation, Bone("spine_03").rotation);
            spine.Stand(0f);
            player.rotation = Quaternion.Euler(0f, 20f, 0f);
            spine.Plant();
            spine.Bend();

            Assert.That(Quaternion.Angle(Bone("foot_l").rotation, foot), Is.LessThan(0.1f));
            Assert.That(Quaternion.Angle(Bone("spine_03").rotation, Quaternion.Euler(0f, 20f, 0f) * chest), Is.LessThan(0.5f));
            figure.transform.SetParent(null);
            Object.DestroyImmediate(player.gameObject);
        }
    }
}
