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
