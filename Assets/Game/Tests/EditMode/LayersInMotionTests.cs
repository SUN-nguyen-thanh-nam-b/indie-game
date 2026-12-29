using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>What is worn below stays below: no knee through the skirt and no trousers through the coat.</summary>
    public sealed class LayersInMotionTests : AnimatedFigure
    {
        const float Slack = 0.004f;
        const float Edge = 0.02f;
        /// <summary>So many points of a mesh may touch for a moment: nobody sees it.</summary>
        const int Graze = 10;
        /// <summary>Loose wool lies closer: a knee that swings through presses on more of it.</summary>
        const int GrazeWool = 8;
        /// <summary>Metres below the hip joints down to which every top hides the waistband.</summary>
        const float UnderTheTop = 0.06f;
        const int Skirt = 0;
        const int Tights = 1;

        (Vector3 left, Vector3 right, Quaternion rotation) hips;

        public LayersInMotionTests() : base("linh")
        {
        }

        static readonly string[] Moves =
            { "Idle", "WalkForward", "WalkLeft", "WalkRight", "WalkBack", "WalkBackLeft", "WalkBackRight", "Run", "TurnLeft", "TurnRight", "Hit" };

        static IEnumerable<TestCaseData> TopsInMotion => Wardrobe.Tops.SelectMany(top => Moves.Append("Fall").Select(move => new TestCaseData(top, move)));

        /// <summary>A knee pulled up in the middle of the fall comes through for one moment at most.</summary>
        [Test]
        public void Legs_come_back_under_the_skirt_at_once_in_the_fall()
        {
            Wear(OutfitSlot.Bottom, "bottom_skirt_wool");
            var skirt = Part("bottom_skirt_wool");
            var bare = Bare(skirt, Tights, skirt, Skirt, "Fall", 10f);
            Assert.That(bare.Select(moment => moment.Split(" at ")[1].Split(' ')[0]).Distinct().Count(), Is.LessThan(2), string.Join("\n", bare));
        }

        [TestCaseSource(nameof(Moves))]
        public void Legs_stay_inside_the_skirt(string move)
        {
            Wear(OutfitSlot.Bottom, "bottom_skirt_wool");
            var skirt = Part("bottom_skirt_wool");
            Assert.That(Bare(skirt, Tights, skirt, Skirt, move, 10f, GrazeWool), Is.Empty);
        }

        [TestCaseSource(nameof(TopsInMotion))]
        public void Trousers_stay_inside_the_top(string file, string move)
        {
            Wear(OutfitSlot.Top, Wardrobe.ItemOf(file));
            var top = Part(Wardrobe.ItemOf(file));
            Assert.That(Bare(Part(Who.Outfit.Item(OutfitSlot.Bottom)), 0, top, null, move, 0.4f), Is.Empty);
        }

        void Wear(OutfitSlot slot, string item)
        {
            figure.GetComponent<CharacterBody>().Dress(Who, Who.Outfit.With(slot, item));
            figure.transform.localScale = Vector3.one;
            animator = figure.GetComponent<CharacterBody>().Animator;
        }

        /// <summary>The moments at which something below, well above the edge of the cloth, lies outside it.</summary>
        List<string> Bare(SkinnedMeshRenderer below, int belowPart, SkinnedMeshRenderer over, int? overPart, string move, float seconds, int graze = Graze)
        {
            var faces = overPart is { } part ? over.sharedMesh.GetTriangles(part) : over.sharedMesh.triangles;
            var laid = Points(over);
            var edge = faces.Min(index => laid[index].y) + Edge;
            var (atRest, facing) = Surface(below);
            hips = (Bone("thigh_l").position, Bone("thigh_r").position, Bone("pelvis").rotation);
            using var hanging = new SolidTrunk(laid, faces);
            var spots = below.sharedMesh.GetTriangles(belowPart).Distinct()
                .Where(index => atRest[index].y > edge && !hanging.IsPiercedAt(atRest[index], facing[index], 0f)).ToArray();
            Assert.That(spots, Is.Not.Empty);
            var legs = below.sharedMesh.GetTriangles(belowPart);
            var (laidOver, overFacing) = Surface(over);
            using var standing = new SolidTrunk(atRest.ToList(), legs);
            var middle = (hips.left + hips.right) / 2f;
            bool IsOutside(int index) => Vector3.Dot(overFacing[index], Vector3.ProjectOnPlane(laidOver[index] - middle, Vector3.up).normalized) > 0.3f;
            var highest = overPart == null ? atRest.Max(spot => spot.y) : middle.y - UnderTheTop;
            var rim = faces.Distinct().Where(index => IsOutside(index) && laidOver[index].y < highest && !standing.HasSwallowed(laidOver[index], overFacing[index], 0f)).ToArray();
            var clip = CharacterModels.Clip(BodyBuild.Female, move);
            var bare = new List<string>();
            WarmUp(clip);
            for (var time = 0f; time < Mathf.Min(seconds, clip.length); time += 2 * Frame)
            {
                clip.SampleAnimation(animator.gameObject, time);
                Hang(2 * Frame);
                using var cloth = new SolidTrunk(Points(over), faces);
                var (points, normals) = Surface(below);
                var seen = spots.Where(index => cloth.IsPiercedAt(points[index], normals[index], Slack)).ToArray();
                var (outside, outwards) = Surface(over);
                using var leg = new SolidTrunk(points.ToList(), legs);
                var sunk = rim.Where(index => leg.HasSwallowed(outside[index], outwards[index], Slack)).ToArray();
                if (sunk.Length > graze)
                {
                    bare.Add($"{sunk.Length} of {rim.Length} at {time:0.00} s: cloth inside, {string.Join(", ", sunk.GroupBy(index => Side(laidOver[index])).Select(side => $"{side.Count()} {side.Key}"))}, {sunk.Min(index => laidOver[index].y) - edge:0.00} to {sunk.Max(index => laidOver[index].y) - edge:0.00} m up; {Legs()}");
                }

                if (seen.Length > graze)
                {
                    var where = seen.GroupBy(index => Side(atRest[index])).OrderByDescending(side => side.Count()).Select(side => $"{side.Count()} {side.Key}");
                    bare.Add($"{seen.Length} of {spots.Length} at {time:0.00} s: {string.Join(", ", where)}; {Legs()}");
                }
            }

            return bare;
        }

        /// <summary>Which part of which leg a point lies on while somebody stands.</summary>
        string Side(Vector3 spot)
        {
            var (leg, away) = spot.x < 0f ? ("left", -1f) : ("right", 1f);
            var hip = spot.x < 0f ? hips.left : hips.right;
            var (aside, ahead) = ((spot.x - hip.x) * away, spot.z - hip.z);
            return leg + (Mathf.Abs(ahead) > Mathf.Abs(aside) ? ahead > 0f ? " front" : " back" : aside > 0f ? " outside" : " inside");
        }

        /// <summary>How far each thigh swings ahead and out, seen from the hips.</summary>
        string Legs() => string.Join(", ", new[] { ("left", "_l", -1f), ("right", "_r", 1f) }.Select(leg =>
        {
            var way = Quaternion.Inverse(Bone("pelvis").rotation * Quaternion.Inverse(hips.rotation)) * (Bone("calf" + leg.Item2).position - Bone("thigh" + leg.Item2).position).normalized;
            return $"{leg.Item1} {Mathf.Atan2(way.z, -way.y) * Mathf.Rad2Deg:0} ahead {Mathf.Asin(way.x * leg.Item3) * Mathf.Rad2Deg:0} out";
        }));

        static (Vector3[] points, Vector3[] normals) Surface(SkinnedMeshRenderer part)
        {
            var baked = new Mesh();
            part.BakeMesh(baked, true);
            var surface = (baked.vertices.Select(part.transform.TransformPoint).ToArray(), baked.normals.Select(normal => part.transform.TransformDirection(normal).normalized).ToArray());
            Object.DestroyImmediate(baked);
            return surface;
        }
    }
}
