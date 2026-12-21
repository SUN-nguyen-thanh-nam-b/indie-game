using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class ContainerModelTests
    {
        const string Folder = "Assets/Game/Art/Models/Containers";

        [TestCase(ContainerKind.Drawer)]
        [TestCase(ContainerKind.Cupboard)]
        [TestCase(ContainerKind.Wardrobe)]
        [TestCase(ContainerKind.Chest)]
        [TestCase(ContainerKind.Crate)]
        public void Body_matches_the_container_size(ContainerKind kind)
        {
            var bounds = ModelBounds.Of($"{Folder}/{Name(kind)}_body.fbx");
            var size = RoomContainers.Size(kind);

            Assert.That(Vector3.Distance(bounds.size, size), Is.LessThan(0.03f), $"size {bounds.size} vs {size}");
            Assert.That(bounds.min.y, Is.EqualTo(0f).Within(0.005f), "rests on its origin");
            Assert.That(bounds.center.x, Is.EqualTo(0f).Within(0.01f), "centred on x");
            Assert.That(bounds.center.z, Is.EqualTo(0f).Within(0.01f), "centred on z");
        }

        [TestCase(ContainerKind.Drawer, 0f, 0f, 0f)]
        [TestCase(ContainerKind.Cupboard, 1f, 0f, 0f)]
        [TestCase(ContainerKind.Wardrobe, 1f, 0f, 0f)]
        [TestCase(ContainerKind.Chest, 0f, 0f, 1f)]
        [TestCase(ContainerKind.Crate, 0f, 0f, 1f)]
        public void Lid_grows_away_from_its_hinge(ContainerKind kind, float x, float y, float z)
        {
            var bounds = ModelBounds.Of($"{Folder}/{Name(kind)}_lid.fbx");
            var away = new Vector3(x, y, z);
            var size = RoomContainers.Size(kind);

            if (away == Vector3.zero)
            {
                Assert.That(bounds.center.z, Is.LessThan(0f), "drawer box sits behind its front");
                Assert.That(bounds.max.z, Is.GreaterThan(0.02f), "front stands proud of the body");
                return;
            }

            Assert.That(Vector3.Dot(bounds.center, away), Is.GreaterThan(0.3f * Vector3.Dot(size, away)), $"centre {bounds.center}");
        }

        static readonly Dictionary<string, (Vector3 min, Vector3 max)> Measured = new()
        {
            ["drawer_body"] = (new Vector3(-0.3f, 0f, -0.25f), new Vector3(0.3f, 0.2f, 0.25f)),
            ["drawer_lid"] = (new Vector3(-0.282f, -0.1f, -0.345f), new Vector3(0.282f, 0.08f, 0.07f)),
            ["cupboard_body"] = (new Vector3(-0.4f, 0f, -0.2f), new Vector3(0.4f, 0.7f, 0.2f)),
            ["cupboard_lid"] = (new Vector3(0.016f, -0.329f, 0f), new Vector3(0.784f, 0.329f, 0.078f)),
            ["wardrobe_body"] = (new Vector3(-0.6f, 0f, -0.3f), new Vector3(0.6f, 2f, 0.3f)),
            ["wardrobe_lid"] = (new Vector3(0.024f, -0.94f, 0f), new Vector3(1.176f, 0.94f, 0.078f)),
            ["chest_body"] = (new Vector3(-0.45f, 0f, -0.256f), new Vector3(0.45f, 0.5f, 0.26f)),
            ["chest_lid"] = (new Vector3(-0.45f, 0f, -0.004f), new Vector3(0.45f, 0.204f, 0.504f)),
            ["crate_body"] = (new Vector3(-0.303f, 0f, -0.303f), new Vector3(0.303f, 0.6f, 0.303f)),
            ["crate_lid"] = (new Vector3(-0.3f, 0f, 0.005f), new Vector3(0.3f, 0.053f, 0.595f)),
        };

        static readonly Dictionary<ContainerKind, int> OldTriangles = new()
        {
            [ContainerKind.Drawer] = 1124, [ContainerKind.Cupboard] = 908, [ContainerKind.Wardrobe] = 952,
            [ContainerKind.Chest] = 1056, [ContainerKind.Crate] = 1284,
        };

        [Test]
        public void Rebuilt_containers_keep_size_and_hinge()
        {
            foreach (var (part, expected) in Measured)
            {
                var bounds = ModelBounds.Of($"{Folder}/{part}.fbx");
                Assert.That(Vector3.Distance(bounds.min, expected.min), Is.LessThan(0.01f), $"{part} min {bounds.min}");
                Assert.That(Vector3.Distance(bounds.max, expected.max), Is.LessThan(0.01f), $"{part} max {bounds.max}");
            }
        }

        [TestCase(ContainerKind.Drawer)]
        [TestCase(ContainerKind.Cupboard)]
        [TestCase(ContainerKind.Wardrobe)]
        [TestCase(ContainerKind.Chest)]
        [TestCase(ContainerKind.Crate)]
        public void Containers_have_more_detail(ContainerKind kind)
        {
            var triangles = Triangles($"{Folder}/{Name(kind)}_body.fbx") + Triangles($"{Folder}/{Name(kind)}_lid.fbx");
            Assert.That(triangles, Is.GreaterThanOrEqualTo(3 * OldTriangles[kind]));
            Assert.That(triangles, Is.LessThanOrEqualTo(15000));
        }

        [TestCase(ContainerKind.Drawer)]
        [TestCase(ContainerKind.Cupboard)]
        [TestCase(ContainerKind.Wardrobe)]
        [TestCase(ContainerKind.Chest)]
        [TestCase(ContainerKind.Crate)]
        public void Backs_stand_clear_of_the_wall_facing(ContainerKind kind)
        {
            const float Facing = 0.02f;
            var body = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"{Folder}/{Name(kind)}_body.fbx"));
            try
            {
                var filter = body.GetComponentInChildren<MeshFilter>();
                var mesh = filter.sharedMesh;
                var size = RoomContainers.Size(kind);
                var from = new Vector3(0f, size.y * 0.45f, 0f);
                var nearest = float.MaxValue;
                var vertices = mesh.vertices.Select(filter.transform.TransformPoint).ToArray();
                var triangles = mesh.triangles;
                for (var i = 0; i < triangles.Length; i += 3)
                {
                    if (RayHitsTriangle(from, Vector3.back, vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]], out var distance))
                    {
                        nearest = Mathf.Min(nearest, distance);
                    }
                }
                Assert.That(-size.z / 2f + Facing + 0.004f, Is.LessThan(from.z - nearest), "back inner face clears the plaster facing");
            }
            finally
            {
                Object.DestroyImmediate(body);
            }
        }

        static bool RayHitsTriangle(Vector3 origin, Vector3 direction, Vector3 a, Vector3 b, Vector3 c, out float distance)
        {
            distance = 0f;
            var ab = b - a;
            var ac = c - a;
            var p = Vector3.Cross(direction, ac);
            var det = Vector3.Dot(ab, p);
            if (Mathf.Abs(det) < 1e-9f)
            {
                return false;
            }
            var t = origin - a;
            var u = Vector3.Dot(t, p) / det;
            var q = Vector3.Cross(t, ab);
            var v = Vector3.Dot(direction, q) / det;
            distance = Vector3.Dot(ac, q) / det;
            return u >= 0f && v >= 0f && u + v <= 1f && distance > 0f;
        }

        internal static int Triangles(string path) =>
            AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<MeshFilter>(true)
                .Sum(f => Enumerable.Range(0, f.sharedMesh.subMeshCount).Sum(i => (int)f.sharedMesh.GetIndexCount(i) / 3));

        static string Name(ContainerKind kind) => kind.ToString().ToLowerInvariant();
    }
}
