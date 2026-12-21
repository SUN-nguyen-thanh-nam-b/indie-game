using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class MetricBoxMeshTests
    {
        static readonly Vector3 Size = new(4f, 3f, 0.2f);
        static readonly Vector3 Origin = new(-2f, 1.5f, 7.9f);
        const float Tile = 2f;

        [Test]
        public void Every_triangle_faces_outward()
        {
            var mesh = MetricBoxMesh.Build(Size, Origin, Tile);
            var v = mesh.vertices;
            var t = mesh.triangles;
            for (var i = 0; i < t.Length; i += 3)
            {
                var normal = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
                var centroid = (v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3f;
                Assert.That(Vector3.Dot(normal, centroid), Is.GreaterThan(0f), $"triangle {i / 3}");
            }
        }

        [Test]
        public void Normals_point_outward()
        {
            var mesh = MetricBoxMesh.Build(Size, Origin, Tile);
            for (var i = 0; i < mesh.vertexCount; i++)
            {
                Assert.That(Vector3.Dot(mesh.normals[i], mesh.vertices[i]), Is.GreaterThan(0f), $"vertex {i}");
            }
        }

        [Test]
        public void Side_faces_run_v_up_the_wall_in_metres_over_tile()
        {
            var mesh = MetricBoxMesh.Build(Size, Origin, Tile);
            for (var i = 0; i < mesh.vertexCount; i++)
            {
                if (Mathf.Abs(mesh.normals[i].y) > 0.5f)
                {
                    continue;
                }
                var world = mesh.vertices[i] + Origin;
                Assert.That(mesh.uv[i].y, Is.EqualTo(world.y / Tile).Within(1e-4f), $"vertex {i}");
            }
        }

        [Test]
        public void Front_and_back_faces_run_u_along_x()
        {
            var mesh = MetricBoxMesh.Build(Size, Origin, Tile);
            for (var i = 0; i < mesh.vertexCount; i++)
            {
                if (Mathf.Abs(mesh.normals[i].z) < 0.5f)
                {
                    continue;
                }
                var world = mesh.vertices[i] + Origin;
                Assert.That(mesh.uv[i].x, Is.EqualTo(world.x / Tile).Within(1e-4f), $"vertex {i}");
            }
        }
    }
}
