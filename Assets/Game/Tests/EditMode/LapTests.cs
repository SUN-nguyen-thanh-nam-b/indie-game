using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Cloth over a leg that is lifted high folds at the groin and lies down on the thigh.</summary>
    [TestFixtureSource(nameof(Clothes))]
    public sealed class LapTests : AnimatedFigure
    {
        const float Slack = 0.01f;
        /// <summary>So many points may lie in a crease, on average over the movement; more on cloth that reaches further down than this (metres below the hip joints).</summary>
        const float Creased = 10f;
        const float JacketHem = 0.12f;
        const int Skirt = 0;

        readonly string item;

        public LapTests(string id, string item) : base(id) => this.item = item;

        static IEnumerable<object[]> Clothes => Wardrobe.Dressed.Append(new object[] { "linh", "bottom_skirt_wool" });

        static readonly string[] Moves = { "Fall", "Run", "WalkForward" };

        [Test]
        public void Front_of_the_cloth_does_not_sink_into_itself([ValueSource(nameof(Moves))] string move)
        {
            var cloth = Wear();
            var faces = Faces(cloth);
            var hip = Bone("thigh_l").position.y;
            var (laid, facing) = Surface(cloth);
            using var hanging = new SolidTrunk(laid.ToList(), faces);
            var spots = faces.Distinct().Where(index => laid[index].y < hip + 0.1f && facing[index].z > 0.5f && Mathf.Abs(laid[index].x) > 0.05f && !hanging.HasSwallowed(laid[index], facing[index], Slack)).ToArray();
            Assert.That(spots, Is.Not.Empty);

            var sunk = Each(move, () =>
            {
                var (points, normals) = Surface(cloth);
                using var now = new SolidTrunk(points.ToList(), faces);
                return spots.Count(index => now.HasSwallowed(points[index], normals[index], Slack));
            });

            var longer = item.StartsWith("top") ? Mathf.Max(1f, (hip - laid.Min(point => point.y)) / JacketHem) : 1f;
            Assert.That(sunk.Average(moment => moment.found), Is.LessThan(Creased * longer), $"points of {spots.Length} inside the cloth above, at worst {sunk.Max(moment => moment.found)}");
        }

        SkinnedMeshRenderer Wear()
        {
            var body = figure.GetComponent<CharacterBody>();
            body.Dress(Who, Who.Outfit.With(item.StartsWith("top") ? OutfitSlot.Top : OutfitSlot.Bottom, item));
            figure.transform.localScale = Vector3.one;
            animator = body.Animator;
            return Part(item);
        }

        static int[] Faces(SkinnedMeshRenderer cloth) => cloth.name.Contains("skirt") ? cloth.sharedMesh.GetTriangles(Skirt) : cloth.sharedMesh.triangles;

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
