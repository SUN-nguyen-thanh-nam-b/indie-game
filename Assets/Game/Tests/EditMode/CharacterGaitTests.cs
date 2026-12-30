using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class CharacterGaitTests : AnimatedFigure
    {
        public CharacterGaitTests(string id) : base(id)
        {
        }

        const float OnFloor = 0.03f;
        /// <summary>For every metre from the floor to the hip joints: longer legs take wider steps.</summary>
        const float SlipOfLeg = 0.06f;

        float MaxSlip => SlipOfLeg * hips;

        float hips;

        [SetUp]
        public void Measure() => hips = Bone("thigh_l").position.y;

        [TestCase(0f, 3f)]
        [TestCase(0f, 5f)]
        [TestCase(3f, 0f)]
        [TestCase(-3f, 0f)]
        [TestCase(0f, -3f)]
        public void Standing_foot_stays_on_its_spot(float right, float forward)
        {
            Rest();
            animator.SetFloat("MoveX", right);
            animator.SetFloat("MoveY", forward);
            Run(1f);
            var frames = new List<(Vector3 left, Vector3 right)>();
            var step = new Vector3(right, 0f, forward) * Frame;
            for (var i = 0; i < 150; i++)
            {
                animator.Update(Frame);
                frames.Add((Bone("ball_l").position + step * i, Bone("ball_r").position + step * i));
            }

            Assert.That(Slip(frames.Select(frame => frame.left).ToList()), Is.LessThanOrEqualTo(MaxSlip), "left");
            Assert.That(Slip(frames.Select(frame => frame.right).ToList()), Is.LessThanOrEqualTo(MaxSlip), "right");
        }

        [TestCase(1f)]
        [TestCase(-1f)]
        public void Feet_step_round_without_sliding(float side)
        {
            Rest();
            animator.SetFloat("Turn", side);
            Run(1f);
            var frames = new List<(Vector3 left, Vector3 right)>();
            for (var i = 0; i < 150; i++)
            {
                animator.Update(Frame);
                var turned = Quaternion.Euler(0f, side * SurvivorPose.TurnSpeed * Frame * i, 0f);
                frames.Add((turned * Bone("ball_l").position, turned * Bone("ball_r").position));
            }

            Assert.That(Slip(frames.Select(frame => frame.left).ToList()), Is.LessThanOrEqualTo(MaxSlip), "left");
            Assert.That(Slip(frames.Select(frame => frame.right).ToList()), Is.LessThanOrEqualTo(MaxSlip), "right");
            Assert.That(frames.Max(frame => frame.left.y) - frames.Min(frame => frame.left.y), Is.GreaterThan(0.03f), "the foot is lifted");
        }

        /// <summary>Runners glide: somebody whose hips go up and down by the length of a hand hops like on springs.</summary>
        [Test]
        public void Hips_stay_level_in_the_run()
        {
            Rest();
            animator.SetFloat("MoveY", SurvivorPose.RunSpeed);
            Run(1f);
            var heights = Watch(() => Bone("pelvis").position.y);

            Assert.That(heights.Max() - heights.Min(), Is.InRange(0.04f * hips, 0.13f * hips), "metres between the highest and the lowest");
        }

        /// <summary>Whoever goes sideways and looks ahead closes one foot up to the other; feet that pass each other tie the legs in a knot.</summary>
        [TestCase(1f)]
        [TestCase(-1f)]
        public void Feet_do_not_cross_in_a_side_step(float side)
        {
            Rest();
            animator.SetFloat("MoveX", side * SurvivorPose.WalkSpeed);
            Run(1f);
            var apart = Watch(() => Bone("foot_r").position.x - Bone("foot_l").position.x);

            Assert.That(apart.Min(), Is.GreaterThan(0.04f), "metres from the left ankle to the right one");
            Assert.That(apart.Max(), Is.GreaterThan(0.35f), "a step, not a shiver");
        }

        List<float> Watch(System.Func<float> measure) => Enumerable.Range(0, 120).Select(_ =>
        {
            animator.Update(Frame);
            return measure();
        }).ToList();

        /// <summary>The furthest a foot gets from where it came down, over every time it stands.</summary>
        static float Slip(List<Vector3> path)
        {
            var floor = path.Min(point => point.y) + OnFloor;
            var worst = 0f;
            var standing = 0;
            Vector3? down = null;
            foreach (var point in path.SkipWhile(point => point.y < floor))
            {
                if (point.y >= floor)
                {
                    down = null;
                    continue;
                }

                standing++;
                down ??= point;
                var off = point - down.Value;
                worst = Mathf.Max(worst, new Vector2(off.x, off.z).magnitude);
            }

            TestContext.WriteLine($"slip {worst * 100f:0.0} cm, standing {100f * standing / path.Count:0}%");
            Assert.That(standing, Is.GreaterThan(path.Count / 10), "the foot hardly ever stands");
            return worst;
        }
    }
}
