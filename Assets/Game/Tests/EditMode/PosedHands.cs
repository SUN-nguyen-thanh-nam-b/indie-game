using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>A dressed player who holds a torch and a walkie, for looking at the hands.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public abstract class PosedHands
    {
        readonly string id;

        protected PosedHands(string id) => this.id = id;

        const float Frame = 1f / 60f;
        const float FingerReach = 0.8f;

        protected static readonly string[] Fingers = { "index", "middle", "ring", "pinky" };

        readonly Dictionary<string, Vector3> tips = new();

        GameObject player;
        protected CharacterBody body;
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
            body.Dress(CharacterRoster.For(id), CharacterRoster.For(id).Outfit);
            body.transform.localScale = Vector3.one;
            body.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            body.Animator.Rebind();
            RememberTips();
            body.Animator.SetFloat("StepRate", 1f);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(player);

        protected void Pose(bool torchUp, float pitch, bool radioUp, float forward = 0f)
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

        protected Vector3 At(string bone) => body.Bone(bone).position;

        protected float WristBend(string side) =>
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

        protected Vector3 Tip(string finger, string side) => body.Bone($"{finger}_03{side}").TransformPoint(tips[finger + side]);

        protected float Curl(string finger, string side) =>
            Vector3.Angle(At("middle_01" + side) - At("hand" + side), Tip(finger, side) - At($"{finger}_03{side}"));

        protected Transform Item(string name) => body.Parts.First(part => part.name == name).transform;

        protected static float FromAxis(Transform item, Vector3 point) => Vector3.Cross(item.forward, point - item.position).magnitude;
    }
}
