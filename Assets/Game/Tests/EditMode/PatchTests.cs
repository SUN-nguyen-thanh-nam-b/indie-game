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
    public sealed class PatchTests : AnimatedFigure
    {
        const float Slack = 0.002f;
        /// <summary>So many points along a rim may touch the cloth: nobody sees it.</summary>
        const int Graze = 5;
        const float Kept = 0.8f;
        const string Band = "chr_rib_charcoal";
        const string Flaps = "chr_shell_navy";

        public PatchTests() : base("linh")
        {
        }

        static readonly string[] Moves = { "WalkForward", "WalkLeft", "WalkRight", "WalkBack", "Run", "Hit", "Fall" };

        [Test]
        public void Patches_stay_on_top_of_the_coat([Values(Band, Flaps)] string patch, [ValueSource(nameof(Moves))] string move)
        {
            var (coat, hip) = Coat();
            var (laid, facing) = Surface(coat);
            var part = PartOf(coat, patch);
            bool IsInFront(int index) => laid[index].y < hip + 0.2f && Mathf.Abs(laid[index].x) < 0.2f && laid[index].z > 0f;
            var cloth = Enumerable.Range(0, coat.sharedMesh.subMeshCount).Where(other => other != part).SelectMany(other => Faces(coat, other).Where(face => face.All(IsInFront))).SelectMany(face => face).ToArray();
            using var hanging = new SolidTrunk(laid.ToList(), cloth);
            var spots = coat.sharedMesh.GetTriangles(part).Distinct()
                .Where(index => laid[index].y < hip + 0.15f && laid[index].y > hip - 0.06f && facing[index].z > 0.7f && !hanging.HasSwallowed(laid[index], facing[index], 0f)).ToArray();
            Assert.That(spots, Has.Length.GreaterThan(10));

            var sunk = Each(move, () =>
            {
                var (points, normals) = Surface(coat);
                using var now = new SolidTrunk(points.ToList(), cloth);
                return spots.Count(index => now.HasSwallowed(points[index], normals[index], Slack));
            });

            Assert.That(sunk.Where(moment => moment.found > Graze).Select(moment => $"{moment.found} of {spots.Length} at {moment.time:0.00} s").ToArray(), Has.Length.LessThan(2));
        }

        /// <summary>A flap is two layers of stiff cloth: in a fold of the coat it keeps its height.</summary>
        [Test]
        public void Pocket_flaps_keep_their_shape([ValueSource(nameof(Moves))] string move, [Values(-1f, 1f)] float side)
        {
            var (coat, hip) = Coat();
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

        (SkinnedMeshRenderer coat, float hip) Coat()
        {
            var body = figure.GetComponent<CharacterBody>();
            body.Dress(Who, Who.Outfit.With(OutfitSlot.Top, "top_parka"));
            figure.transform.localScale = Vector3.one;
            animator = body.Animator;
            return (Part("top_parka"), Bone("thigh_l").position.y);
        }

        static int PartOf(SkinnedMeshRenderer coat, string material) => System.Array.FindIndex(coat.sharedMaterials, each => each.name == material);

        static IEnumerable<int[]> Faces(SkinnedMeshRenderer coat, int part)
        {
            var corners = coat.sharedMesh.GetTriangles(part);
            return Enumerable.Range(0, corners.Length / 3).Select(face => corners.Skip(face * 3).Take(3).ToArray());
        }

        List<(float time, float found)> Each(string move, System.Func<float> measure)
        {
            var clip = CharacterModels.Clip(BodyBuild.Female, move);
            var moments = new List<(float, float)>();
            for (var time = 0f; time < clip.length; time += 2 * Frame)
            {
                clip.SampleAnimation(animator.gameObject, time);
                figure.GetComponentInChildren<HangingHem>().Hang();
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
