using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The skin as it looks right now, for rays: like the screen, they only meet faces turned towards them.</summary>
    sealed class SolidHead : IDisposable
    {
        static readonly Vector2 MouthPaint = new(0.65f, 0.45f);

        readonly GameObject holder = new("solid head");
        readonly Mesh mesh = new();
        readonly MeshCollider solid;
        readonly Vector3[] mouth;
        readonly Transform wearer;

        public SolidHead(SkinnedMeshRenderer skin)
        {
            wearer = skin.transform.root;
            holder.transform.SetPositionAndRotation(skin.transform.position, skin.transform.rotation);
            skin.BakeMesh(mesh, true);
            holder.transform.localScale = skin.transform.lossyScale;
            solid = holder.AddComponent<MeshCollider>();
            solid.sharedMesh = mesh;
            mouth = Curtain(mesh).Select(holder.transform.TransformPoint).ToArray();
            Physics.SyncTransforms();
        }

        /// <summary>What hangs behind the lips. The inner edge of the lips has the same paint, but it is sewn to the skin.</summary>
        static IEnumerable<Vector3> Curtain(Mesh mesh)
        {
            var paint = mesh.uv;
            var spots = mesh.vertices;
            bool IsPainted(int index) => (paint[index] - MouthPaint).magnitude < 0.01f;
            var skin = spots.Where((_, index) => !IsPainted(index)).ToHashSet();
            var faces = mesh.triangles.Select((index, corner) => (index, face: corner / 3)).GroupBy(corner => corner.face, corner => corner.index);
            var sewn = faces.Where(face => face.Any(index => skin.Contains(spots[index]))).SelectMany(face => face).Select(index => spots[index]).ToHashSet();
            return spots.Where((spot, index) => IsPainted(index) && !sewn.Contains(spot));
        }

        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(holder);
            UnityEngine.Object.DestroyImmediate(mesh);
        }

        /// <summary>Looks at the mouth from the front and both sides.</summary>
        public List<string> HolesRoundTheMouth()
        {
            var holes = new List<string>();
            var centre = MouthCentre();
            foreach (var yaw in new[] { -45f, -30f, 0f, 30f, 45f })
            {
                var towards = Quaternion.AngleAxis(yaw, Vector3.up) * -wearer.forward;
                for (var side = -0.03f; side <= 0.0301f; side += 0.0025f)
                {
                    for (var up = -0.02f; up <= 0.0101f; up += 0.0025f)
                    {
                        var target = centre + wearer.right * side + Vector3.up * up;
                        var passes = !solid.Raycast(new Ray(target - towards * 0.3f, towards), out _, 0.6f);
                        var throughTheHead = solid.Raycast(new Ray(target + towards * 0.3f, -towards), out _, 0.6f);
                        if (passes && throughTheHead)
                        {
                            holes.Add($"yaw {yaw}, {side * 100f:0.0} cm aside, {up * 100f:0.0} cm up");
                        }
                    }
                }
            }

            return holes;
        }

        /// <summary>Paint of the mouth that someone beside, below or before the head would meet first.</summary>
        public List<string> MouthOutsideTheSkin()
        {
            var seen = new List<string>();
            var centre = MouthCentre();
            foreach (var spot in mouth.Where(spot => Vector3.ProjectOnPlane(spot - centre, wearer.forward).magnitude > 0.02f))
            {
                var outwards = Vector3.ProjectOnPlane(spot - centre, wearer.forward).normalized;
                foreach (var way in new[] { outwards, (outwards + wearer.forward).normalized })
                {
                    if (!solid.Raycast(new Ray(spot + way * 0.2f, -way), out _, 0.1995f))
                    {
                        seen.Add($"{(spot - centre) * 100f} cm from the mouth");
                    }
                }
            }

            return seen;
        }

        /// <summary>The front of the mouth, between the lips.</summary>
        public Vector3 MouthCentre()
        {
            var bounds = new Bounds(mouth[0], Vector3.zero);
            foreach (var spot in mouth)
            {
                bounds.Encapsulate(spot);
            }

            var front = mouth.Max(spot => Vector3.Dot(spot - bounds.center, wearer.forward));
            return bounds.center + wearer.forward * front;
        }
    }
}
