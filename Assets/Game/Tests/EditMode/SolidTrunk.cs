using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>A piece of cloth as it hangs right now, to ask whether something is inside it.</summary>
    sealed class SolidTrunk : IDisposable
    {
        static readonly Vector3[] Ways = (from x in new[] { -1, 0, 1 } from y in new[] { 0, 1 } from z in new[] { -1, 0, 1 }
            where x != 0 || z != 0 select new Vector3(x, y, z).normalized).ToArray();

        readonly GameObject holder = new("solid trunk");
        readonly Mesh mesh = new() { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        readonly MeshCollider solid;

        public SolidTrunk(List<Vector3> points, int[] triangles)
        {
            mesh.SetVertices(points);
            mesh.SetTriangles(triangles, 0);
            solid = holder.AddComponent<MeshCollider>();
            solid.sharedMesh = mesh;
            Physics.SyncTransforms();
        }

        /// <summary>Nobody sees the spot, from whichever side they look.</summary>
        public bool Hides(Vector3 spot) => Ways.All(way => solid.Raycast(new Ray(spot + way, -way), out _, 1f));

        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(holder);
            UnityEngine.Object.DestroyImmediate(mesh);
        }
    }
}
