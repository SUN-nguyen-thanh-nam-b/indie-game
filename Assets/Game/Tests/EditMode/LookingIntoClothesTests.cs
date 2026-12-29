using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Whoever looks over the near edge of a collar or a cuff sees cloth on the far side, not the wall behind the person.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.Dressed))]
    public sealed class LookingIntoClothesTests : LayeredFigure
    {
        const int Turns = 24;
        /// <summary>Degrees by which one looks past the neck or the hand in the middle.</summary>
        static readonly float[] Past = { -65f, -45f, -25f, 0f, 25f, 45f, 65f };
        const int Steps = 6;
        const float Wide = 0.12f;
        const float Away = 1f;
        /// <summary>Of all looks; one that slips through between two points of an edge is no hole.</summary>
        const float Slips = 0.02f;

        readonly string top;

        public LookingIntoClothesTests(string id, string top) : base(id) => this.top = top;

        [SetUp]
        public void Dress()
        {
            Wear(OutfitSlot.Top, top);
            Rest();
        }

        [Test]
        public void Nobody_sees_through_the_collar() =>
            Assert.That(Open(Bone("neck_01").position, Vector3.up, "Skin", new[] { 5f, 15f, 30f }), Is.LessThan(Slips), "share of the looks that go through");

        [Test]
        public void Nobody_sees_through_a_cuff([Values("_l", "_r")] string side)
        {
            var (hand, elbow) = (Bone("hand" + side).position, Bone("lowerarm" + side).position);
            Assert.That(Open(hand, (hand - elbow).normalized, Who.Outfit.Item(OutfitSlot.Gloves) ?? "Hands", new[] { 15f, 30f, 50f, 65f }), Is.LessThan(Slips), "share of the looks that go through");
        }

        /// <param name="outwards">The way out of the opening.</param>
        /// <param name="angles">Degrees by which one looks down into it.</param>
        float Open(Vector3 centre, Vector3 outwards, string inside, float[] angles)
        {
            var (worn, body) = (Part(top), Part(inside));
            var points = Points(worn);
            using var cloth = new SolidTrunk(points, worn.sharedMesh.triangles);
            using var skin = new SolidTrunk(Points(body), body.sharedMesh.triangles);
            var triangles = worn.sharedMesh.triangles;
            var near = Enumerable.Range(0, triangles.Length).SelectMany(i => Enumerable.Range(0, Steps).Select(step =>
                    Vector3.Lerp(points[triangles[i]], points[triangles[i % 3 == 2 ? i - 2 : i + 1]], (float)step / Steps))).Select(point => (point, high: Vector3.Dot(point - centre, outwards), aside: Vector3.ProjectOnPlane(point - centre, outwards)))
                .Where(spot => spot.aside.magnitude < Wide && spot.high > -Wide / 2f && spot.high < Wide).ToArray();
            var ahead = Vector3.Cross(outwards, Mathf.Abs(outwards.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var looks = new List<bool>();
            for (var turn = 0; turn < Turns; turn++)
            {
                var way = Quaternion.AngleAxis(360f * turn / Turns, outwards) * ahead;
                var edge = near.Where(spot => Vector3.Angle(spot.aside, way) < 180f / Turns).OrderByDescending(spot => spot.high).First();
                foreach (var (angle, past) in angles.SelectMany(angle => Past.Select(past => (angle, past))))
                {
                    var look = Quaternion.AngleAxis(past, outwards) * way * Mathf.Cos(angle * Mathf.Deg2Rad) - outwards * Mathf.Sin(angle * Mathf.Deg2Rad);
                    foreach (var below in new[] { 0.008f, 0.016f, 0.024f, 0.05f, 0.08f })
                    {
                        var goal = centre + way * edge.aside.magnitude + outwards * (edge.high - below);
                        looks.Add(!(cloth.IsSeen(goal, look, Away) || skin.IsSeen(goal, look, Away)));
                    }
                }
            }

            return looks.Count(open => open) / (float)looks.Count;
        }
    }
}
