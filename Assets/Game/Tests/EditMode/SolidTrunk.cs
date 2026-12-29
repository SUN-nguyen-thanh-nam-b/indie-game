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

        const float Below = 0.08f;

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

        /// <summary>A surface that faces this way has come out of the cloth here: the outside of the cloth lies below it.</summary>
        /// <param name="slack">How far it may stick out.</param>
        public bool IsPiercedAt(Vector3 spot, Vector3 facing, float slack) => solid.Raycast(new Ray(spot - facing * slack, -facing), out _, Below);

        /// <summary>Cloth that faces this way has sunk below this surface here.</summary>
        public bool HasSwallowed(Vector3 cloth, Vector3 facing, float slack) => solid.Raycast(new Ray(cloth + facing * Below, -facing), out _, Below - slack);

        /// <summary>Somebody inside who looks this way sees cloth.</summary>
        public bool HasWallAt(Vector3 inside, Vector3 way) => solid.Raycast(new Ray(inside, way), out _, 1f);

        /// <summary>Somebody this far off who looks at the spot sees this, there or on the way.</summary>
        public bool IsSeen(Vector3 spot, Vector3 look, float away) => solid.Raycast(new Ray(spot - look * away, look), out _, away + 0.03f);

        /// <summary>Metres from a spot to the cloth in this direction.</summary>
        public float Gap(Vector3 spot, Vector3 way) => solid.Raycast(new Ray(spot - way * Below, way), out var hit, 1f) ? hit.distance - Below : float.MaxValue;

        /// <summary>The surface comes this close to the spot.</summary>
        public bool Touches(Vector3 spot, float within) => Physics.OverlapSphere(spot, within).Contains(solid);

        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(holder);
            UnityEngine.Object.DestroyImmediate(mesh);
        }
    }
}
