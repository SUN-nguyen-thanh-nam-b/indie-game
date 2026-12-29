using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The coat on a moving body, measured on the mesh the way it is drawn.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class CoatTests : AnimatedFigure
    {
        public CoatTests(string id) : base(id)
        {
        }

        const float HemHeight = 0.02f;
        /// <summary>Metres below the hip joints where the hem of a jacket ends; a longer coat swings wider in proportion.</summary>
        const float JacketHem = 0.12f;
        /// <summary>Sewn on where a rucksack and a workbench wear the wool through.</summary>
        static readonly string[] Patches = { "chr_canvas_brown", "chr_rib_brown" };

        string Parka => Who.Build == BodyBuild.Female ? "top_parka_f" : "top_parka_m";

        [TestCase("Fall", 0f, 0f, 1.1f)]
        [TestCase("Steps", 0f, 3f, 0.7f)]
        [TestCase("Steps", 3f, 0f, 0.7f)]
        [TestCase("Steps", 0f, 5f, 0.8f)]
        public void Hem_stays_round_the_legs(string state, float right, float forward, float seconds)
        {
            Rest();
            Run(Frame);
            var coat = Part(Who.Outfit.Item(OutfitSlot.Top));
            var legs = Part(Who.Outfit.Item(OutfitSlot.Bottom));
            var standing = Points(coat);
            var lowest = standing.Min(point => point.y);
            var longer = Longer(lowest);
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

            Assert.That(worst.gap, Is.LessThan(0.14f * longer), $"metres from the hem to the trousers, after {worst.time:0.00} s");
        }

        static bool IsAtTheFrontCorner(float aside, float ahead) => aside > 0f && Mathf.Atan2(aside, ahead) * Mathf.Rad2Deg is > 35f and < 55f;

        float Longer(float hem) => Mathf.Max(1f, (Bone("thigh_l").position.y - hem) / JacketHem);

        [TestCaseSource(typeof(Wardrobe), nameof(Wardrobe.Tops))]
        public void Cloth_above_the_hem_has_an_inside(string item)
        {
            var (mesh, points) = Rested(item);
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

            Assert.That(inwards, Is.GreaterThan(outwards * 0.5f), "square metres of cloth seen from below");
        }

        [TestCase("l")]
        [TestCase("r")]
        public void Elbow_has_one_colour(string side)
        {
            Rest();
            var coat = Part(Who.Outfit.Item(OutfitSlot.Top));
            var elbow = Bone($"lowerarm_{side}").position;
            var points = Points(coat);
            var mesh = coat.sharedMesh;
            var colours = Enumerable.Range(0, mesh.subMeshCount)
                .Where(part => mesh.GetTriangles(part).Any(i => Vector3.Distance(points[i], elbow) < 0.11f))
                .Select(part => coat.sharedMaterials[part].name).Where(name => !Patches.Contains(name));

            Assert.That(colours.Count(), Is.EqualTo(1), string.Join(", ", colours));
        }

        /// <summary>The leg that trails takes the back of the coat along, not the front over it. A knee pulled up draws all of the front.</summary>
        [TestCase("_l", 3f)]
        [TestCase("_r", 3f)]
        [TestCase("_r", 4f)]
        public void Front_of_the_hem_hangs_still_over_a_trailing_leg(string side, float forward)
        {
            Rest();
            Run(Frame);
            var coat = Part(Who.Outfit.Item(OutfitSlot.Top));
            var (hips, thigh, knee) = (Bone("pelvis"), Bone("thigh" + side), Bone("calf" + side));
            var other = side == "_l" ? "_r" : "_l";
            var (otherThigh, otherKnee, upAtRest) = (Bone("thigh" + other), Bone("calf" + other), hips.InverseTransformDirection(Vector3.up));
            var outward = side == "_l" ? -1f : 1f;
            var standing = Points(coat);
            var lowest = standing.Min(point => point.y);
            var corner = Enumerable.Range(0, standing.Count).Where(i => IsAtTheFrontCorner((standing[i].x - hips.position.x) * outward, standing[i].z - thigh.position.z)).ToArray();
            var edge = corner.Min(i => standing[i].y) + HemHeight;
            var front = corner.Where(i => standing[i].y < edge).ToArray();
            var limit = 0.03f * Longer(lowest);
            var before = front.Select(i => hips.InverseTransformPoint(standing[i])).ToArray();
            animator.SetFloat("MoveY", forward);
            animator.Play("Steps", 0, 0f);
            var (moved, trailed) = (0f, 0f);
            for (var time = 0f; time < 0.8f; time += 2 * Frame)
            {
                Run(2 * Frame);
                var behind = Vector3.Dot(thigh.position - knee.position, figure.transform.forward);
                var pulledUp = Vector3.Angle(otherKnee.position - otherThigh.position, -hips.TransformDirection(upAtRest)) > 55f;
                if (behind < 0.08f || pulledUp)
                {
                    continue;
                }

                trailed = Mathf.Max(trailed, behind);
                var cloth = Points(coat);
                moved = Mathf.Max(moved, front.Select((i, k) => Vector3.Distance(hips.TransformPoint(before[k]), cloth[i])).Max());
            }

            Assert.That(front, Is.Not.Empty);
            Assert.That(trailed, Is.GreaterThan(0f), "the leg trails somewhere in the stride");
            Assert.That(moved, Is.LessThan(limit), "metres the cloth is dragged along");
        }

        [Test]
        public void Coat_falls_nearly_straight_from_the_chest()
        {
            var (_, points) = Rested(Parka);
            var hem = points.Min(point => point.y);
            float Width(float above) => points.Where(point => Mathf.Abs(point.y - hem - above) < 0.02f && Mathf.Abs(point.x) < 0.3f).Max(point => Mathf.Abs(point.x));
            var narrowest = Enumerable.Range(4, 26).Min(step => Width(step * 0.01f));

            Assert.That(narrowest / Width(0.06f), Is.GreaterThan(0.89f), "waist against hem");
        }

        [Test]
        public void Second_colour_ends_at_the_armpits()
        {
            var (mesh, points) = Rested(Parka);
            var yoke = mesh.GetTriangles(Array.FindIndex(Near(Parka).sharedMaterials, material => material.name.StartsWith("chr_shell_navy")));
            var lowest = yoke.Where(i => Mathf.Abs(points[i].x) < 0.1f && points[i].z < 0f && points[i].y > points.Min(point => point.y) + 0.25f).Min(i => points[i].y);
            var shoulder = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(Game.Editor.CharacterModels.BodyPath(Who.Id))
                .GetComponentsInChildren<Transform>().First(bone => bone.name == "upperarm_l").position.y;

            Assert.That(shoulder - lowest, Is.InRange(0.02f, 0.10f), "metres below the shoulder joint, on the back");
        }

        [Test]
        public void Front_band_is_straight()
        {
            var (mesh, points) = Rested(Parka);
            var hem = points.Min(point => point.y);
            var trim = mesh.GetTriangles(Array.FindIndex(Near(Parka).sharedMaterials, material => material.name.StartsWith("chr_rib_charcoal")));
            var band = trim.Select(i => points[i]).Where(point => point.z > 0f && Mathf.Abs(point.x) < 0.05f && point.y > hem + 0.32f && point.y < hem + 0.5f).ToArray();
            var edges = band.GroupBy(point => Mathf.RoundToInt(point.y / 0.02f)).Select(row => row.Max(point => point.x)).ToArray();

            Assert.That(edges.Max() - edges.Min(), Is.LessThan(0.003f), "metres its edge steps sideways");
        }

        /// <summary>The mesh of an item as it was laid on the resting body, in metres: up is y, ahead is z.</summary>
        static (Mesh mesh, Vector3[] points) Rested(string item)
        {
            var near = Near(item);
            return (near.sharedMesh, near.sharedMesh.vertices.Select(near.transform.TransformPoint).ToArray());
        }

        static SkinnedMeshRenderer Near(string item) => Wardrobe.Model(Wardrobe.PathOf(item)).GetComponentsInChildren<SkinnedMeshRenderer>().First(part => part.name == "near");
    }
}
