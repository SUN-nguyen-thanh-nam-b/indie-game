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
    public sealed class LapTests : AnimatedFigure
    {
        const float Slack = 0.01f;
        /// <summary>So many points may lie in a crease, on average over the movement.</summary>
        const int Creased = 10;
        const int Skirt = 0;

        public LapTests() : base("linh")
        {
        }

        static readonly string[] Items = { "top_parka", "top_sweater_cable", "bottom_skirt_wool" };
        static readonly string[] Moves = { "Fall", "Run", "WalkForward" };

        [Test]
        public void Front_of_the_cloth_does_not_sink_into_itself([ValueSource(nameof(Items))] string item, [ValueSource(nameof(Moves))] string move)
        {
            var cloth = Wear(item);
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

            Assert.That(sunk.Average(moment => moment.found), Is.LessThan(Creased), $"points of {spots.Length} inside the cloth above, at worst {sunk.Max(moment => moment.found)}");
        }

        SkinnedMeshRenderer Wear(string item)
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
            var clip = CharacterModels.Clip(BodyBuild.Female, move);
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
