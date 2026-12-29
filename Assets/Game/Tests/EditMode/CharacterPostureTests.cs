using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>What a teammate a few metres away can read from the body.</summary>
    public sealed class CharacterPostureTests : AnimatedFigure
    {
        static readonly string[] Feet = { "ball_l", "ball_r" };

        [TestCase(0f, 3f)]
        [TestCase(3f, 0f)]
        [TestCase(-3f, 0f)]
        [TestCase(0f, -3f)]
        public void Walking_people_stay_as_upright_as_standing_ones(float right, float forward)
        {
            Rest();
            Run(0.5f);
            var standing = (hips: Bone("pelvis").position.y, lean: Lean());
            var soles = new[] { Sole("l"), Sole("r") };
            Rest();
            animator.SetFloat("MoveX", right);
            animator.SetFloat("MoveY", forward);
            Run(1f);
            var walking = Each(1.5f, () => (hips: Bone("pelvis").position.y, lean: Lean(), knees: Mathf.Max(Knee("l"), Knee("r")),
                flying: soles.All(height => height() > 0.03f)));

            TestContext.WriteLine($"hips {standing.hips:0.000} -> {walking.Average(w => w.hips):0.000}, lean {standing.lean:0} -> {walking.Average(w => w.lean):0}, " +
                $"straightest knee {walking.Average(w => w.knees):0}, flying {walking.Average(w => w.flying ? 1f : 0f):P0}");
            Assert.That(walking.Average(w => w.hips), Is.GreaterThan(standing.hips - 0.04f), "hips");
            Assert.That(walking.Average(w => w.lean), Is.LessThan(standing.lean + 5f), "lean");
            Assert.That(walking.Average(w => w.knees), Is.GreaterThan(140f), "the straighter knee");
            Assert.That(walking.Average(w => w.flying ? 1f : 0f), Is.LessThan(0.3f), "both feet off the floor");
        }

        [Test]
        public void A_hit_throws_the_chest_and_the_free_arm()
        {
            var (chest, hand, feet) = Shaken("Hit", 0.4f);

            Assert.That(chest, Is.GreaterThan(15f), "degrees the chest turns");
            Assert.That(hand, Is.GreaterThan(0.12f), "metres the free hand moves");
            Assert.That(feet, Is.LessThan(0.01f), "metres a foot moves");
        }

        [TestCase("Swing", 20f)]
        [TestCase("Cast", 12f)]
        [TestCase("Reach", 12f)]
        public void The_shoulders_go_along_with_the_arm(string gesture, float degrees)
        {
            var (chest, hand, feet) = Shaken(gesture, 1f);

            Assert.That(chest, Is.GreaterThan(degrees), "degrees the chest turns");
            Assert.That(hand, Is.GreaterThan(0.4f), "metres the hand moves");
            Assert.That(feet, Is.LessThan(0.01f), "metres a foot moves");
        }

        [Test]
        public void Who_falls_goes_down_at_once_and_to_one_side()
        {
            Rest();
            animator.Play("Fall", 0, 0f);
            var falling = Each(1.4f, () => (hips: Bone("pelvis").position.y, tilt: Vector3.Angle(Vector3.up, Bone("upperarm_r").position - Bone("upperarm_l").position) - 90f));

            var down = falling.FindIndex(f => f.hips < 0.3f) * Frame;
            TestContext.WriteLine($"on the floor after {down:0.00} s, shoulders tilt by {falling.Max(f => Mathf.Abs(f.tilt)):0}");
            Assert.That(down, Is.InRange(0.3f, 0.65f));
            Assert.That(falling.Take((int)(down / Frame)).Max(f => Mathf.Abs(f.tilt)), Is.GreaterThan(12f), "one shoulder goes first");
        }

        (float chest, float hand, float feet) Shaken(string trigger, float seconds)
        {
            Rest();
            Run(Frame);
            var chest = Bone("spine_03").rotation;
            var spots = Feet.Append("hand_r").ToDictionary(bone => bone, bone => Bone(bone).position);
            animator.SetTrigger(trigger);
            var moved = Each(seconds, () => (chest: Quaternion.Angle(Bone("spine_03").rotation, chest), hand: Moved("hand_r"), feet: Feet.Max(Moved)));
            TestContext.WriteLine($"{trigger}: chest {moved.Max(m => m.chest):0}, hand {moved.Max(m => m.hand):0.00} m, feet {moved.Max(m => m.feet) * 100f:0.0} cm");
            return (moved.Max(m => m.chest), moved.Max(m => m.hand), moved.Max(m => m.feet));

            float Moved(string bone) => Vector3.Distance(Bone(bone).position, spots[bone]);
        }

        List<T> Each<T>(float seconds, Func<T> look)
        {
            var seen = new List<T>();
            for (var time = 0f; time < seconds; time += Frame)
            {
                animator.Update(Frame);
                seen.Add(look());
            }

            return seen;
        }

        float Lean()
        {
            var back = Bone("neck_01").position - Bone("pelvis").position;
            return Mathf.Atan2(back.z, back.y) * Mathf.Rad2Deg;
        }

        /// <summary>How high the lower end of a shoe is, heel or toes; to be asked for while standing.</summary>
        Func<float> Sole(string side)
        {
            var foot = Bone($"foot_{side}");
            var ends = new[] { -0.05f, 0.18f }.Select(ahead => foot.InverseTransformPoint(new Vector3(foot.position.x, 0f, foot.position.z + ahead))).ToArray();
            return () => ends.Min(end => foot.TransformPoint(end).y);
        }

        float Knee(string side) =>
            Vector3.Angle(Bone($"thigh_{side}").position - Bone($"calf_{side}").position, Bone($"foot_{side}").position - Bone($"calf_{side}").position);
    }
}
