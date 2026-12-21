using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Tests.EditMode
{
    public sealed class RoomDustTests
    {
        const int MaxDust = 60;
        const float CloudWidth = 5f;
        const float CloudHeight = 3f;

        static RoomCatalog Catalog() => AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset");

        [Test]
        public void Dust_floats_only_in_the_main_area()
        {
            foreach (var room in Catalog().AllRooms)
            {
                var dust = room.Prefab.GetComponentsInChildren<ParticleSystem>(true).Where(p => p.name == "Dust").ToList();
                Assert.That(dust, Has.Count.EqualTo(1), room.Id);

                var plan = RoomPlans.For(room.Id);
                var usable = RoomPlanWalls.Usable(plan, plan.Main.Id);
                var system = dust[0];
                var spot = system.transform.localPosition;
                var box = system.shape.scale;
                Assert.That(system.transform.parent, Is.EqualTo(room.Prefab.transform), room.Id);
                Assert.That(system.shape.shapeType, Is.EqualTo(ParticleSystemShapeType.Box), room.Id);
                Assert.That(spot.x - box.x / 2f, Is.GreaterThanOrEqualTo(usable.xMin - 1e-3f), room.Id);
                Assert.That(spot.x + box.x / 2f, Is.LessThanOrEqualTo(usable.xMax + 1e-3f), room.Id);
                Assert.That(spot.z - box.z / 2f, Is.GreaterThanOrEqualTo(usable.yMin - 1e-3f), room.Id);
                Assert.That(spot.z + box.z / 2f, Is.LessThanOrEqualTo(usable.yMax + 1e-3f), room.Id);
                Assert.That(Mathf.Max(box.x, box.z), Is.LessThanOrEqualTo(CloudWidth + 1e-3f), room.Id);
                Assert.That(box.y, Is.EqualTo(CloudHeight).Within(1e-3f), room.Id);
                Assert.That(spot.y - box.y / 2f, Is.GreaterThanOrEqualTo(0f), room.Id);
            }
        }

        [Test]
        public void Dust_is_cheap()
        {
            foreach (var room in Catalog().AllRooms)
            {
                var system = room.Prefab.GetComponentsInChildren<ParticleSystem>(true).Single(p => p.name == "Dust");
                var renderer = system.GetComponent<ParticleSystemRenderer>();

                Assert.That(system.main.maxParticles, Is.InRange(1, MaxDust), room.Id);
                Assert.That(system.collision.enabled, Is.False, room.Id);
                Assert.That(system.lights.enabled, Is.False, room.Id);
                Assert.That(renderer.shadowCastingMode, Is.EqualTo(ShadowCastingMode.Off), room.Id);
                Assert.That(renderer.receiveShadows, Is.False, room.Id);
                Assert.That(renderer.sharedMaterial, Is.Not.Null, room.Id);
                Assert.That(renderer.sharedMaterial.renderQueue, Is.GreaterThanOrEqualTo((int)RenderQueue.Transparent), room.Id);
            }
        }

        [Test]
        public void Dust_uses_the_self_painted_mote()
        {
            var mote = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Game/Art/Textures/dust/dust_mote.png");
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Materials/Dust.mat");

            Assert.That(mote, Is.Not.Null);
            Assert.That(material.GetTexture("_BaseMap"), Is.EqualTo(mote));
            var pixels = new Texture2D(2, 2);
            pixels.LoadImage(System.IO.File.ReadAllBytes("Assets/Game/Art/Textures/dust/dust_mote.png"));
            Assert.That(pixels.GetPixel(pixels.width / 2, pixels.height / 2).a, Is.GreaterThan(0.9f), "solid centre");
            Assert.That(pixels.GetPixel(0, 0).a, Is.EqualTo(0f), "clear corner");
            Object.DestroyImmediate(pixels);
        }

        [Test]
        public void Side_lights_stay_dim()
        {
            foreach (var room in Catalog().AllRooms)
            {
                var side = room.Prefab.GetComponentsInChildren<Light>(true).Where(l => l.shadows == LightShadows.None);
                Assert.That(side.Select(l => l.intensity), Has.All.InRange(1.5f, 3f), room.Id);
            }
        }
    }
}
