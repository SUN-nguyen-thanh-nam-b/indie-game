using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Wool that hangs from the hips by its own weight: it lies on the legs of who lies down and does not stand off like a bell.</summary>
    public sealed class SkirtTests : AnimatedFigure
    {
        const string Item = "bottom_skirt_wool";
        const int Wool = 0;
        const int Tights = 1;
        /// <summary>From here on she lies still.</summary>
        const float Lies = 0.9f;
        const int Few = 6;
        const float Close = 0.12f;
        /// <summary>Moments, a tenth of a second in all, that wool takes to follow knees that come together.</summary>
        const int FallsBack = 4;

        public SkirtTests() : base("linh")
        {
        }

        /// <summary>Stiff wool stands off like an umbrella: its front hem has to come down on the legs.</summary>
        [Test]
        public void Front_hem_lies_on_the_legs_of_who_fell()
        {
            var skirt = Wear();
            var laid = Points(skirt);
            var wool = skirt.sharedMesh.GetTriangles(Wool).Distinct().ToArray();
            var lowest = wool.Min(index => laid[index].y);
            var ahead = Bone("thigh_l").position.z + 0.08f;
            var hem = wool.Where(index => laid[index].y < lowest + 0.03f && laid[index].z > ahead).ToArray();
            var legs = skirt.sharedMesh.GetTriangles(Tights).Distinct().ToArray();

            var off = Each("Fall", () =>
            {
                var points = Points(skirt);
                return hem.Average(index => legs.Min(leg => Vector3.Distance(points[leg], points[index])));
            }).Where(moment => moment.time > Lies).ToArray();

            Assert.That(off.Max(moment => moment.found), Is.LessThan(0.07f), "metres from the hem to the legs, " + string.Join(" ", off.Select(moment => $"{moment.found:0.000}")));
        }

        /// <summary>Whoever looks down on somebody who fell sees wool, not legs, from the lap to a hand above the knee.</summary>
        [Test]
        public void Skirt_covers_the_thighs_of_who_fell()
        {
            var skirt = Wear();
            var laid = Points(skirt);
            var (hip, knee) = (Bone("thigh_l").position.y, Bone("calf_l").position.y);
            var legs = skirt.sharedMesh.GetTriangles(Tights).Distinct()
                .Where(index => laid[index].y < hip - 0.08f && laid[index].y > knee + 0.1f).ToArray();
            var wool = skirt.sharedMesh.GetTriangles(Wool);

            var bare = Each("Fall", () =>
            {
                var points = Points(skirt);
                using var cloth = new SolidTrunk(points, wool);
                var upper = legs.Where(index => points[index].y > Axis(points[index])).ToArray();
                return upper.Count(index => cloth.Gap(points[index], Vector3.up) > Close) / (float)upper.Length;
            }).Where(moment => moment.time > Lies).ToArray();

            Assert.That(bare.Max(moment => moment.found), Is.LessThan(0.1f), "share of the thighs with no wool close above, " + string.Join(" ", bare.Select(moment => $"{moment.found:0.00}")));
        }

        [TestCase("WalkRight")]
        [TestCase("WalkLeft")]
        [TestCase("Run")]
        public void Hem_does_not_spread_like_a_bell(string move)
        {
            var skirt = Wear();
            var laid = Points(skirt);
            var wool = skirt.sharedMesh.GetTriangles(Wool).Distinct().ToArray();
            var lowest = wool.Min(index => laid[index].y);
            var hem = wool.Where(index => laid[index].y < lowest + 0.03f).ToArray();
            var (left, right) = (Bone("calf_l"), Bone("calf_r"));
            float Knees() => Mathf.Abs(left.position.x - right.position.x);
            var apart = Knees();
            var lately = new Queue<float>();
            float Loose()
            {
                var points = Points(skirt);
                lately.Enqueue(Mathf.Max(Knees(), apart));
                if (lately.Count > FallsBack)
                {
                    lately.Dequeue();
                }

                var knees = lately.Max();
                return hem.Max(index => points[index].x) - hem.Min(index => points[index].x) - knees;
            }

            var standing = Loose();
            lately.Clear();
            var widest = Each(move, Loose).OrderByDescending(moment => moment.found).First();
            Assert.That(widest.found, Is.LessThan(standing + 0.05f), $"metres the hem is wider than the knees at {widest.time:0.00} s, {standing:0.00} when standing");
        }

        /// <summary>Legs far apart need more width than the hem has; it must not climb to the hips to find it.</summary>
        [TestCase("WalkForward")]
        [TestCase("WalkLeft")]
        [TestCase("WalkRight")]
        [TestCase("WalkBackLeft")]
        [TestCase("WalkBackRight")]
        public void Skirt_does_not_ride_up_in_a_long_step(string move)
        {
            Wear();
            var strands = figure.GetComponentInChildren<HangingSkirt>().Bones.GroupBy(bone => bone.name[..^1]).Select(strand => strand.OrderBy(bone => bone.name).ToArray()).ToArray();
            float Shortest() => strands.Min(strand => strand[0].position.y - strand[^1].position.y);
            var standing = Shortest();
            var least = Each(move, Shortest).OrderBy(moment => moment.found).First();
            Assert.That(least.found, Is.GreaterThan(0.6f * standing), $"metres a strand hangs down at {least.time:0.00} s, {standing:0.00} when standing");
        }

        /// <summary>Too long and slack to be worn over a skirt: nobody is dressed so yet.</summary>
        static readonly string[] OverTrousersOnly = { "top_coat_long", "top_sweater_heavy" };

        static IEnumerable<TestCaseData> TopsInMotion => Wardrobe.TopIds.Except(OverTrousersOnly)
            .SelectMany(top => new[] { "Idle", "WalkForward", "WalkLeft", "WalkRight", "WalkBack", "WalkBackRight", "Run", "Fall" }.Select(move => new TestCaseData(top, move)));

        /// <summary>Points of wool that lie on the outside of the coat or sweater over it: a few, or more for one moment, nobody sees.</summary>
        [TestCaseSource(nameof(TopsInMotion))]
        public void Wool_stays_under_the_hem_of_the_top(string top, string move)
        {
            var skirt = Wear(top);
            var over = Part(top);
            var faces = over.sharedMesh.triangles;
            var (laid, outwards) = Surface(skirt);
            var middle = Bone("pelvis").position;
            var outer = skirt.sharedMesh.GetTriangles(Wool).Distinct().Where(index => Vector3.Dot(outwards[index], Vector3.ProjectOnPlane(laid[index] - middle, Vector3.up)) > 0f).ToArray();
            var found = Each(move, () =>
            {
                var (points, facing) = Surface(skirt);
                using var cloth = new SolidTrunk(Points(over), faces);
                return outer.Count(index => cloth.Gap(points[index], -facing[index]) is > 0.004f and < 0.03f);
            });

            Assert.That(found.Count(moment => moment.found > Few), Is.LessThan(2), "moments with wool outside: " + string.Join(" ", found.Select(moment => moment.found)));
        }

        float Axis(Vector3 point) => new[] { "_l", "_r" }.Select(side => (hip: Bone("thigh" + side).position, knee: Bone("calf" + side).position))
            .Select(leg => leg.hip + Vector3.Project(point - leg.hip, leg.knee - leg.hip)).OrderBy(spot => Vector3.Distance(spot, point)).First().y;

        SkinnedMeshRenderer Wear(string top = "top_sweater_cable")
        {
            var body = figure.GetComponent<CharacterBody>();
            body.Dress(Who, Who.Outfit.With(OutfitSlot.Bottom, Item).With(OutfitSlot.Top, top));
            figure.transform.localScale = Vector3.one;
            animator = body.Animator;
            return Part(Item);
        }

        static (Vector3[] points, Vector3[] normals) Surface(SkinnedMeshRenderer part)
        {
            var baked = new Mesh();
            part.BakeMesh(baked, true);
            var surface = (baked.vertices.Select(part.transform.TransformPoint).ToArray(), baked.normals.Select(normal => part.transform.TransformDirection(normal).normalized).ToArray());
            Object.DestroyImmediate(baked);
            return surface;
        }

        List<(float time, float found)> Each(string move, System.Func<float> measure)
        {
            var clip = CharacterModels.Clip(BodyBuild.Female, move);
            var moments = new List<(float, float)>();
            WarmUp(clip);
            for (var time = 0f; time < clip.length; time += 2 * Frame)
            {
                clip.SampleAnimation(animator.gameObject, time);
                Hang(2 * Frame);
                moments.Add((time, measure()));
            }

            return moments;
        }
    }
}
