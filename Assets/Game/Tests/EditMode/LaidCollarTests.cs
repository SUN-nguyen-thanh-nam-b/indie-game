using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>A collar laid down over the shoulders lies on them; the wall does not show below its edge.</summary>
    public sealed class LaidCollarTests
    {
        const int Turns = 24;
        const float Resting = 0.02f;
        const float Reach = 0.20f;
        const float Low = -0.10f;

        [TestCase("top_jacket_boxy_f", 2)]
        [TestCase("top_jacket_boxy_m", 2)]
        [TestCase("top_coat_long_f", 1)]
        [TestCase("top_coat_long_m", 1)]
        public void Edge_of_the_collar_lies_on_the_cloth(string top, int collar)
        {
            var worn = Wardrobe.Mesh(top, "near");
            var points = worn.sharedMesh.vertices.Select(worn.transform.TransformPoint).ToList();
            var neck = worn.bones.First(bone => bone.name == "neck_01").position;
            using var cloth = new SolidTrunk(points, worn.sharedMesh.GetTriangles(0));
            var spots = worn.sharedMesh.GetTriangles(collar).Distinct().Select(index => points[index])
                .Select(point => (point, aside: Vector3.ProjectOnPlane(point - neck, Vector3.up)))
                .Where(spot => spot.aside.magnitude < Reach && spot.point.y > neck.y + Low).ToArray();

            var edge = spots.GroupBy(spot => Mathf.FloorToInt((Mathf.Atan2(spot.aside.x, spot.aside.z) / (2f * Mathf.PI) + 0.5f) * Turns))
                .Select(sector => sector.OrderByDescending(spot => spot.aside.magnitude - spot.point.y).First()).ToArray();
            Assert.That(edge.Length, Is.GreaterThan(Turns / 2), "no collar all round");
            var loose = edge.Where(spot => !cloth.Touches(spot.point, Resting)).Select(spot => $"{(spot.point - neck) * 100f:F1} cm from the neck");

            Assert.That(loose, Is.Empty);
        }
    }
}
