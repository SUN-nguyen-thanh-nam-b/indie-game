using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>A patch on an elbow belongs to the sleeve: it has no loose edge that stands off when the arm bends.</summary>
    public sealed class SewnPatchTests
    {
        const float NearTheElbow = 0.11f;

        [Test]
        public void Elbow_patches_have_no_loose_edge([Values("top_jacket_boxy_f", "top_jacket_boxy_m", "top_sweater_heavy_f", "top_sweater_heavy_m")] string top, [Values("_l", "_r")] string side)
        {
            var worn = Wardrobe.Mesh(top, "near");
            var points = worn.sharedMesh.vertices.Select(worn.transform.TransformPoint).ToArray();
            var elbow = worn.bones.First(bone => bone.name == "lowerarm" + side).position;
            Vector3Int Spot(int index) => Vector3Int.RoundToInt(points[index] * 10000f);
            var corners = Enumerable.Range(0, worn.sharedMesh.subMeshCount).SelectMany(part => worn.sharedMesh.GetTriangles(part)).ToArray();
            var edges = new Dictionary<(Vector3Int, Vector3Int), int>();
            for (var i = 0; i < corners.Length; i++)
            {
                var (from, to) = (Spot(corners[i]), Spot(corners[i % 3 == 2 ? i - 2 : i + 1]));
                var edge = (from.x, from.y, from.z).CompareTo((to.x, to.y, to.z)) < 0 ? (from, to) : (to, from);
                edges[edge] = edges.GetValueOrDefault(edge) + 1;
            }

            var loose = edges.Where(edge => edge.Value == 1).Count(edge => Vector3.Distance((Vector3)edge.Key.Item1 / 10000f, elbow) < NearTheElbow);
            Assert.That(loose, Is.Zero, "edges with cloth on one side only");
        }
    }
}
