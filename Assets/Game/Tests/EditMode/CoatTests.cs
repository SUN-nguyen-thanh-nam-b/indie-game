using System.Collections.Generic;
using System.Linq;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The coat on a moving body, measured on the mesh the way it is drawn.</summary>
    public sealed class CoatTests : AnimatedFigure
    {
        const float HemHeight = 0.02f;

        [TestCase("Fall", 0f, 0f, 1.1f)]
        [TestCase("Steps", 0f, 3f, 0.7f)]
        [TestCase("Steps", 3f, 0f, 0.7f)]
        [TestCase("Steps", 0f, 5f, 0.8f)]
        public void Hem_stays_round_the_legs(string state, float right, float forward, float seconds)
        {
            Rest();
            Run(Frame);
            var coat = Part("top_parka");
            var legs = Part("bottom_jeans");
            var standing = Points(coat);
            var lowest = standing.Min(point => point.y);
            var hem = Enumerable.Range(0, standing.Count).Where(i => standing[i].y < lowest + HemHeight).ToArray();
            animator.SetFloat("MoveX", right);
            animator.SetFloat("MoveY", forward);
            animator.Play(state, 0, 0f);
            var worst = (gap: 0f, time: 0f);
            for (var time = 0f; time < seconds; time += 4 * Frame)
            {
                Run(4 * Frame);
                var cloth = Points(coat);
                var trousers = Points(legs);
                var gap = hem.Max(i => trousers.Min(point => Vector3.Distance(point, cloth[i])));
                worst = gap > worst.gap ? (gap, time) : worst;
            }

            Assert.That(worst.gap, Is.LessThan(0.1f), $"metres from the hem to the trousers, after {worst.time:0.00} s");
        }

        [TestCase("top_parka_linh")]
        [TestCase("top_sweater_marta")]
        public void Cloth_above_the_hem_has_an_inside(string item)
        {
            var mesh = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(Game.Editor.CharacterModels.ItemPath(item, Game.Core.BodyBuild.Female))
                .GetComponentsInChildren<SkinnedMeshRenderer>().First(part => part.name == "near").sharedMesh;
            var points = mesh.vertices;
            var hem = points.Min(point => point.y);
            var (inwards, outwards) = (0f, 0f);
            var corners = mesh.triangles;
            for (var i = 0; i < corners.Length; i += 3)
            {
                var (a, b, c) = (points[corners[i]], points[corners[i + 1]], points[corners[i + 2]]);
                var centre = (a + b + c) / 3f;
                if (centre.y < hem + 0.06f || centre.y > hem + 0.18f || Mathf.Abs(centre.x) > 0.22f)
                {
                    continue;
                }

                var face = Vector3.Cross(b - a, c - a) / 2f;
                var isOut = face.x * centre.x + face.z * centre.z > 0f;
                (inwards, outwards) = isOut ? (inwards, outwards + face.magnitude) : (inwards + face.magnitude, outwards);
            }

            Assert.That(inwards, Is.GreaterThan(outwards * 0.7f), "square metres of cloth seen from below");
        }

        [TestCase("l")]
        [TestCase("r")]
        public void Elbow_has_one_colour(string side)
        {
            Rest();
            var coat = Part("top_parka");
            var elbow = Bone($"lowerarm_{side}").position;
            var points = Points(coat);
            var mesh = coat.sharedMesh;
            var colours = Enumerable.Range(0, mesh.subMeshCount)
                .Where(part => mesh.GetTriangles(part).Any(i => Vector3.Distance(points[i], elbow) < 0.11f))
                .Select(part => coat.sharedMaterials[part].name);

            Assert.That(colours.Count(), Is.EqualTo(1), string.Join(", ", colours));
        }

        SkinnedMeshRenderer Part(string item) => figure.GetComponent<CharacterBody>().Parts.OfType<SkinnedMeshRenderer>()
            .First(part => part.sharedMaterials.Length > 0 && UnityEditor.AssetDatabase.GetAssetPath(part.sharedMesh).Contains(item) && !part.name.EndsWith("Far") && !part.name.EndsWith("far"));

        static List<Vector3> Points(SkinnedMeshRenderer part)
        {
            var baked = new Mesh();
            part.BakeMesh(baked, true);
            var points = baked.vertices.Select(part.transform.TransformPoint).ToList();
            Object.DestroyImmediate(baked);
            return points;
        }
    }
}
