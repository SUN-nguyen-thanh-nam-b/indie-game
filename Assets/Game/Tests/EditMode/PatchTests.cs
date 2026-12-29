using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>What is sewn onto a coat bends with it and does not crumple.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.Models))]
    public sealed class PatchTests : AnimatedFigure
    {
        const float Slack = 0.002f;
        /// <summary>So many points along a rim may touch the cloth: nobody sees it.</summary>
        const int Graze = 5;
        const float GrazeShare = 0.08f;
        const float Kept = 0.8f;
        const string Parka = "top_parka";
        const string Flaps = "chr_shell_navy";

        public PatchTests(string id) : base(id)
        {
        }

        static readonly string[] Moves = { "WalkForward", "WalkLeft", "WalkRight", "WalkBack", "Run", "Hit", "Fall" };

        [Test]
        public void Patches_stay_on_top_of_the_coat([Values("top_parka chr_rib_charcoal", "top_parka chr_shell_navy", "top_jacket_boxy chr_corduroy_sand", "top_coat_long chr_wool_wearer_dark")] string sewn, [ValueSource(nameof(Moves))] string move)
        {
            var (top, patch) = (sewn.Split(' ')[0], sewn.Split(' ')[1]);
            var (lowest, highest) = top == "top_jacket_boxy" ? (0.2f, 0.4f) : (-0.06f, 0.15f);
            var (coat, hip) = Coat(top);
            var (laid, facing) = Surface(coat);
            var part = PartOf(coat, patch);
            bool IsInFront(int index) => laid[index].y < hip + highest + 0.05f && Mathf.Abs(laid[index].x) < 0.2f && laid[index].z > 0f;
            var cloth = Enumerable.Range(0, coat.sharedMesh.subMeshCount).Where(other => other != part).SelectMany(other => Faces(coat, other).Where(face => face.All(IsInFront))).SelectMany(face => face).ToArray();
            using var hanging = new SolidTrunk(laid.ToList(), cloth);
            var spots = coat.sharedMesh.GetTriangles(part).Distinct()
                .Where(index => laid[index].y < hip + highest && laid[index].y > hip + lowest && Mathf.Abs(laid[index].x) < 0.2f && facing[index].z > 0.7f && !hanging.HasSwallowed(laid[index], facing[index], 0f)).ToArray();
            Assert.That(spots, Has.Length.GreaterThan(8));

            var sunk = Each(move, () =>
            {
                var (points, normals) = Surface(coat);
                using var now = new SolidTrunk(points.ToList(), cloth);
                return spots.Count(index => now.HasSwallowed(points[index], normals[index], Slack));
            });

            var bad = sunk.Where(moment => moment.found > Mathf.Max(Graze, GrazeShare * spots.Length)).Select(moment => $"{moment.found} of {spots.Length} at {moment.time:0.00} s").ToArray();
            Assert.That(bad, Has.Length.LessThan(move == "Fall" ? 3 : 2), string.Join(", ", bad));
        }

        /// <summary>A flap is two layers of stiff cloth: in a fold of the coat it keeps its height.</summary>
        [Test]
        public void Pocket_flaps_keep_their_shape([ValueSource(nameof(Moves))] string move, [Values(-1f, 1f)] float side)
        {
            var (coat, hip) = Coat(Parka);
            var laid = Surface(coat).points;
            var flap = coat.sharedMesh.GetTriangles(PartOf(coat, Flaps)).Distinct().Where(index => laid[index].y < hip + 0.15f && laid[index].z > 0f && laid[index].x * side > 0f).ToArray();
            var (top, bottom) = (flap.Max(index => laid[index].y) - 0.005f, flap.Min(index => laid[index].y) + 0.005f);
            var (upper, lower) = (flap.Where(index => laid[index].y > top).ToArray(), flap.Where(index => laid[index].y < bottom).ToArray());
            Vector3 Middle(Vector3[] points, int[] row) => row.Aggregate(Vector3.zero, (sum, index) => sum + points[index]) / row.Length;
            float Height(Vector3[] points) => Vector3.Distance(Middle(points, upper), Middle(points, lower));

            var tall = Height(laid);
            var least = Each(move, () => Height(Surface(coat).points)).OrderBy(moment => moment.found).First();

            Assert.That(least.found, Is.GreaterThan(Kept * tall), $"metres at {least.time:0.00} s, {tall:0.000} at rest");
        }

        /// <summary>Seen from the side, a pocket on the chest is a flap and not a box.</summary>
        [Test]
        public void Chest_pockets_lie_flat([Values("Idle", "WalkForward", "Run")] string move, [Values(-1f, 1f)] float side)
        {
            const float Thick = 0.02f;
            var (coat, hip) = Coat("top_jacket_boxy");
            var laid = Surface(coat).points;
            var cloth = Largest(laid, coat.sharedMesh.GetTriangles(0));
            var rim = coat.sharedMesh.GetTriangles(PartOf(coat, "chr_corduroy_sand")).Distinct().Where(index => laid[index].y > hip + 0.2f && laid[index].y < hip + 0.4f && laid[index].z > 0f && laid[index].x * side > 0.03f && laid[index].x * side < 0.2f).ToArray();
            Assert.That(rim, Has.Length.GreaterThan(8));

            var most = Each(move, () =>
            {
                var points = Surface(coat).points;
                using var under = new SolidTrunk(points.ToList(), cloth);
                return rim.Max(index => Enumerable.Range(1, 60).Select(step => step * 0.001f).First(reach => reach > 0.059f || under.Touches(points[index], reach)));
            }).OrderByDescending(moment => moment.found).First();

            Assert.That(most.found, Is.LessThan(Thick), $"metres off the chest at {most.time:0.00} s");
        }

        /// <summary>The coat itself, without what is laid on it.</summary>
        static int[] Largest(Vector3[] points, int[] corners)
        {
            var group = Enumerable.Range(0, points.Length).ToArray();
            int Root(int index)
            {
                while (group[index] != index) index = group[index] = group[group[index]];
                return index;
            }

            foreach (var same in corners.Distinct().GroupBy(index => Vector3Int.RoundToInt(points[index] * 10000f))) foreach (var index in same) group[Root(index)] = Root(same.First());
            for (var i = 0; i < corners.Length; i += 3) (group[Root(corners[i + 1])], group[Root(corners[i + 2])]) = (Root(corners[i]), Root(corners[i]));
            return Enumerable.Range(0, corners.Length / 3).GroupBy(face => Root(corners[face * 3])).OrderByDescending(piece => piece.Count()).First().SelectMany(face => corners.Skip(face * 3).Take(3)).ToArray();
        }

        (SkinnedMeshRenderer coat, float hip) Coat(string top)
        {
            var body = figure.GetComponent<CharacterBody>();
            body.Dress(Who, Who.Outfit.With(OutfitSlot.Top, top));
            figure.transform.localScale = Vector3.one;
            animator = body.Animator;
            return (Part(top), Bone("thigh_l").position.y);
        }

        static int PartOf(SkinnedMeshRenderer coat, string material) => System.Array.FindIndex(coat.sharedMaterials, each => each.name.StartsWith(material));

        static IEnumerable<int[]> Faces(SkinnedMeshRenderer coat, int part)
        {
            var corners = coat.sharedMesh.GetTriangles(part);
            return Enumerable.Range(0, corners.Length / 3).Select(face => corners.Skip(face * 3).Take(3).ToArray());
        }

        List<(float time, float found)> Each(string move, System.Func<float> measure)
        {
            var clip = CharacterModels.Clip(Who.Build, move);
            var moments = new List<(float, float)>();
            for (var time = 0f; time < clip.length; time += 2 * Frame)
            {
                clip.SampleAnimation(animator.gameObject, time);
                Hang(2 * Frame);
                moments.Add((time, measure()));
            }

            return moments;
        }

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
