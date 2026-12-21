using Game.Core;
using NUnit.Framework;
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

        static string Name(ContainerKind kind) => kind.ToString().ToLowerInvariant();
    }
}
