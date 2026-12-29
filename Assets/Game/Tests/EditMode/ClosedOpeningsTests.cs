using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Nobody looks through somebody's clothes where neck and hands come out of them.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.Dressed))]
    public sealed class ClosedOpeningsTests : LayeredFigure
    {
        const float Collar = 0.06f;
        const float IntoTheSleeve = 0.045f;

        readonly string top;

        public ClosedOpeningsTests(string id, string top) : base(id) => this.top = top;

        [SetUp]
        public void Dress()
        {
            Wear(OutfitSlot.Top, top);
            Rest();
        }

        [Test]
        public void Collar_is_shut_round_the_neck()
        {
            var worn = Part(top);
            using var cloth = new SolidTrunk(Points(worn), worn.sharedMesh.triangles);
            var neck = Bone("neck_01").position + Vector3.up * 0.015f;
            var open = Enumerable.Range(0, 24).SelectMany(turn => new[] { 0.2f, 0.6f, 1f }.Select(share => Quaternion.Euler(0f, turn * 15f, 0f) * Vector3.forward * (Collar * share)))
                .Where(spot => cloth.Gap(neck + spot, Vector3.down) > 0.12f).ToArray();
            Assert.That(open, Is.Empty, "spots round the neck where one looks down into the clothes");
        }

        [Test]
        public void Hand_goes_on_into_the_sleeve([Values("_l", "_r")] string side)
        {
            var (hand, elbow) = (Bone("hand" + side).position, Bone("lowerarm" + side).position);
            var up = (elbow - hand).normalized;
            var ends = new List<string>();
            foreach (var item in new[] { Who.Outfit.Item(OutfitSlot.Gloves) ?? "Hands" })
            {
                var mesh = Part(item);
                var points = Points(mesh);
                var highest = Border(mesh.sharedMesh, points).Where(spot => Vector3.Distance(spot, hand) < 0.12f).Select(spot => Vector3.Dot(spot - hand, up)).ToArray();
                if (highest.Min() < IntoTheSleeve || highest.Max() - highest.Min() > 0.01f)
                {
                    ends.Add($"{item} ends {highest.Min():0.000} to {highest.Max():0.000} m above the wrist");
                }
            }

            Assert.That(ends, Is.Empty);
        }

        /// <summary>The points on the open edge of a mesh.</summary>
        static IEnumerable<Vector3> Border(Mesh mesh, List<Vector3> points)
        {
            var spots = mesh.vertices.Select(spot => Vector3Int.RoundToInt(spot * 1e5f)).ToArray();
            var triangles = mesh.triangles;
            return Enumerable.Range(0, triangles.Length).Select(i => (from: triangles[i], to: triangles[i % 3 == 2 ? i - 2 : i + 1]))
                .GroupBy(edge => spots[edge.from].GetHashCode() ^ spots[edge.to].GetHashCode()).Where(edge => edge.Count() == 1)
                .SelectMany(edge => new[] { points[edge.First().from], points[edge.First().to] });
        }
    }
}
