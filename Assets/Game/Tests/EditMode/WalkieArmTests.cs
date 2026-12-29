using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The way of the walkie-talkie from the hip to the mouth and back.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class WalkieArmTests
    {
        const float Frame = 1f / 30f;

        readonly CharacterProfile who;
        readonly WalkieArm arm = new();

        GameObject player;
        CharacterBody body;
        HeldItems held;

        public WalkieArmTests(string id) => who = CharacterRoster.For(id);

        [SetUp]
        public void SetUp()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            body = player.GetComponentInChildren<CharacterBody>();
            held = player.GetComponent<HeldItems>();
            body.Dress(who, who.Outfit);
            body.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            body.Animator.SetFloat("StepRate", 1f);
            Step();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(player);

        Transform Walkie => body.Parts.First(part => part.name == "Walkie").transform;

        void Step()
        {
            body.Animator.Update(Frame);
            arm.Follow(body.Animator);
            held.Carry(true, true, arm.Holds);
            held.Settle(Frame);
        }

        /// <summary>Metres the walkie moves in the fastest frame until the hand has it, or has it no more.</summary>
        float Fastest(bool holds, float seconds)
        {
            var (last, fastest) = (Walkie.position, 0f);
            for (var time = 0f; time < seconds; time += Frame)
            {
                Step();
                fastest = Mathf.Max(fastest, Vector3.Distance(Walkie.position, last));
                last = Walkie.position;
            }

            Assert.That(arm.Holds, Is.EqualTo(holds));
            return fastest;
        }

        [Test]
        public void Hand_fetches_the_walkie_at_the_hip_and_brings_it_back()
        {
            var spot = body.Bone("pelvis").InverseTransformPoint(Walkie.position);
            foreach (var talks in new[] { true, false })
            {
                body.Animator.SetBool("RadioUp", talks);
                var (before, apart, way) = (1f, 1f, Vector3.zero);
                for (var time = 0f; time < 1f && arm.Holds != talks; time += Frame)
                {
                    before = apart;
                    Step();
                    way = body.transform.InverseTransformVector(body.Bone("pelvis").TransformPoint(spot) - body.Bone("middle_01_r").position);
                    apart = way.magnitude;
                }

                apart = talks ? before : apart;

                Assert.That(arm.Holds, Is.EqualTo(talks));
                Assert.That(apart, Is.LessThan(0.07f), $"metres from the hand to the hip when it {(talks ? "takes" : "leaves")} the walkie, {way} to go");
                Assert.That(Fastest(talks, 0.6f), Is.LessThan(0.2f), "metres in one frame");
            }
        }

        [Test]
        public void One_short_word_still_ends_with_the_walkie_at_the_hip()
        {
            body.Animator.SetBool("RadioUp", true);
            Step();
            Step();
            body.Animator.SetBool("RadioUp", false);

            Fastest(false, 1.2f);
            Assert.That(Walkie.parent.name, Is.EqualTo("pelvis"));
        }

        [Test]
        public void A_blow_while_talking_does_not_drop_the_walkie()
        {
            body.Animator.SetBool("RadioUp", true);
            Fastest(true, 0.8f);
            body.Animator.SetTrigger("Swing");
            for (var time = 0f; time < 1.6f; time += Frame)
            {
                Step();
                Assert.That(arm.Holds, Is.True, $"after {time:0.00} s");
            }
        }

        [Test]
        public void Words_that_begin_during_a_blow_wait_for_the_hand_to_fetch_the_walkie()
        {
            body.Animator.SetTrigger("Swing");
            Step();
            Step();
            body.Animator.SetBool("RadioUp", true);

            Assert.That(Fastest(true, 2f), Is.LessThan(0.2f), "metres in one frame");
        }
    }
}
