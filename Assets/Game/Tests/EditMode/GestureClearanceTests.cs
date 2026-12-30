using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>What the free hand, the chest and the face do while somebody acts.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class GestureClearanceTests : ActingPerson
    {
        public GestureClearanceTests(string id) : base(id)
        {
        }

        /// <summary>A chest that turns far over hips that stay bends the front of the coat like a belly pushed out.</summary>
        [Test]
        public void Chest_stays_over_the_hips_while_the_hand_is_held_out()
        {
            Vector3 Front() => Quaternion.Inverse(body.Bone("pelvis").rotation) * body.Bone("spine_03").rotation * Vector3.right;
            Vector3 Side() => Quaternion.Inverse(body.Bone("pelvis").rotation) * body.Bone("spine_03").rotation * Vector3.up;
            var (front, side) = (Front(), Side());
            body.Animator.SetTrigger("Cast");
            var turned = Run(0.9f).Where(time => time > 0.35f).Max(_ => Mathf.Max(Vector3.Angle(front, Front()), Vector3.Angle(side, Side())));
            Assert.That(turned, Is.LessThan(4f), "degrees between chest and hips, more than before the gesture");
        }

        /// <summary>A blow comes from shoulder and hips. A chest that winds further than that wrings the coat into an S.</summary>
        [Test]
        public void Chest_does_not_wring_the_coat_in_a_blow()
        {
            var (hipsAhead, chestAhead) = (Quaternion.Inverse(body.Bone("pelvis").rotation) * Vector3.forward, Quaternion.Inverse(body.Bone("spine_03").rotation) * Vector3.forward);
            float Turned() => Vector3.SignedAngle(body.Bone("pelvis").rotation * hipsAhead, body.Bone("spine_03").rotation * chestAhead, Vector3.up);
            body.Animator.SetTrigger("Swing");
            var turns = Run(1f).Select(_ => Mathf.Abs(Turned())).ToArray();
            Assert.That(turns.Max(), Is.InRange(12f, 24f), "degrees between chest and hips");
        }

        /// <summary>Straight ahead of the mouth the hand hides the face from whoever stands before the caster, or a little aside.</summary>
        [Test]
        public void Hand_held_out_leaves_the_face_free([Values(-40f, -20f, 0f, 20f, 40f)] float aside)
        {
            var hand = new[] { "hand_r", "middle_01_r", "index_03_r", "middle_03_r", "ring_03_r", "pinky_03_r", "thumb_03_r" };
            var view = Quaternion.Euler(0f, aside, 0f) * Vector3.forward;
            body.Animator.SetTrigger("Cast");
            var nearest = Run(0.9f).Where(time => time > 0.4f).Min(_ =>
            {
                var face = At("head") + new Vector3(0f, 0.05f, 0.09f);
                return hand.Min(bone => Vector3.ProjectOnPlane(At(bone) - face, view).magnitude);
            });

            Assert.That(nearest, Is.GreaterThan(0.15f), "metres from the hand to the middle of the face, as seen");
        }

        /// <summary>From 70 degrees on, the ball of the thumb comes through the edge of the sleeve; up to 62 the edge lies round the wrist.</summary>
        [Test]
        public void Wrist_of_the_hand_held_out_bends_no_further_than_the_sleeve_allows()
        {
            body.Animator.SetTrigger("Cast");
            var bends = Run(0.9f).Where(time => time > 0.35f).Select(_ => Vector3.Angle(At("middle_01_r") - At("hand_r"), At("hand_r") - At("lowerarm_r"))).ToArray();
            Assert.That(bends.Max(), Is.LessThan(62f), "degrees between forearm and hand");
        }

        /// <summary>A straight arm says stop. A bent one has something left to push with.</summary>
        [Test]
        public void Elbow_of_the_hand_held_out_stays_bent()
        {
            body.Animator.SetTrigger("Cast");
            var bends = Run(0.9f).Where(time => time > 0.4f).Select(_ => Vector3.Angle(At("hand_r") - At("lowerarm_r"), At("lowerarm_r") - At("upperarm_r"))).ToArray();
            Assert.That(bends.Min(), Is.GreaterThan(30f), "degrees between upper arm and forearm");
        }

        /// <summary>A mind at work: the hand strains and never stands still like a picture.</summary>
        [Test]
        public void Hand_held_out_is_never_still()
        {
            body.Animator.SetTrigger("Cast");
            var spots = Run(0.9f).Where(time => time > 0.4f).Select(_ => body.Bone("clavicle_r").InverseTransformPoint(At("middle_01_r"))).ToArray();
            var ways = Enumerable.Range(6, spots.Length - 6).Select(i => Enumerable.Range(i - 6, 6).Sum(k => Vector3.Distance(spots[k], spots[k + 1]))).ToArray();
            Assert.That(ways.Min(), Is.GreaterThan(0.004f), "metres the hand goes in any tenth of a second");
            Assert.That(Enumerable.Range(1, spots.Length - 1).Max(i => Vector3.Distance(spots[i], spots[i - 1])), Is.LessThan(0.012f), "metres in one frame: a tremor, not a wave");
        }

        [Test]
        public void Gathering_hand_does_not_hold_the_head()
        {
            var fingers = new[] { "index", "middle", "ring", "pinky", "thumb" }.Select(finger => finger + "_03_r").Append("hand_r").ToArray();
            var above = new[] { Worn("Skin"), Worn(who.Outfit.Item(OutfitSlot.Hat) ?? who.Outfit.Item(OutfitSlot.Hair)) };
            body.Animator.SetTrigger("Cast");
            var nearest = Run(0.6f).Min(_ =>
            {
                var neck = At("neck_01").y;
                var head = above.SelectMany(Points).Where(point => point.y > neck).ToArray();
                return fingers.Min(finger => head.Min(point => Vector3.Distance(point, At(finger))));
            });

            Assert.That(nearest, Is.GreaterThan(0.12f), "metres from the hand to the head");
        }

        /// <summary>Tucking the chin in after a blow must not push the mouth into the scarf, or into the collar of who wears none.</summary>
        [TestCase(0f)]
        [TestCase(30f)]
        public void Mouth_stays_above_scarf_and_collar(float down)
        {
            var upright = body.Bone("head").rotation;
            pitch = down;
            Run(0.5f).Count();
            var scarf = Worn(who.Outfit.Item(OutfitSlot.Scarf) == null ? who.Outfit.Item(OutfitSlot.Top) : "scarf");
            var skin = Worn("Skin");
            float Deepest()
            {
                using var face = new SolidHead(skin);
                var mouth = face.MouthCentre();
                var turned = body.Bone("head").rotation * Quaternion.Inverse(upright);
                return Points(scarf).Select(point => Quaternion.Inverse(turned) * (point - mouth)).Where(point => Mathf.Abs(point.x) < 0.03f && point.z > -0.03f).Select(point => point.y).DefaultIfEmpty(float.MinValue).Max();
            }

            var before = Deepest();
            body.Animator.SetTrigger("Hit");
            var worst = Run(0.8f).Select(time => (depth: Deepest(), time)).ToArray().Max();

            Assert.That(worst.depth, Is.LessThan(0.005f), $"metres of scarf above the mouth after {worst.time:0.00} s; {before:0.000} before the blow");
        }
    }
}
