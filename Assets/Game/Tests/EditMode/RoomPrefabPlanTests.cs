using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class RoomPrefabPlanTests
    {
        const float MinLitArea = 4f;
        const float Touch = 0.01f;

        static IEnumerable<RoomDefinition> Rooms() =>
            AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset").AllRooms;

        static IEnumerable<Transform> Named(GameObject prefab, System.Func<string, bool> match) =>
            prefab.GetComponentsInChildren<Transform>(true).Where(t => match(t.name));

        static IEnumerable<string> RoomIds() => Rooms().Select(r => r.Id);

        [TestCaseSource(nameof(RoomIds))]
        public void Prefabs_use_the_room_aging(string id)
        {
            var heavy = RoomAging.For(id) == Aging.Heavy;
            var room = Rooms().Single(r => r.Id == id);
            var materials = room.Prefab.GetComponentsInChildren<Renderer>(true)
                .SelectMany(r => r.sharedMaterials).Where(m => m != null && m.shader.name == Game.Editor.ArtMaterials.HauntedShader).ToList();
            Assert.That(materials, Is.Not.Empty, id);
            var wrong = materials.Where(m => m.name.EndsWith("_heavy") != heavy).Select(m => m.name).Distinct().ToList();
            Assert.That(wrong, Is.Empty, $"{id}: {string.Join(", ", wrong)}");
        }

        [Test]
        public void Prefabs_have_one_collider_per_interior_wall_run()
        {
            foreach (var room in Rooms())
            {
                var walls = Named(room.Prefab, n => n.StartsWith("InteriorWall") && !n.EndsWith("Visual")).ToList();
                var runs = RoomPlanWalls.Interior(RoomPlans.For(room.Id));
                Assert.That(walls.Count, Is.EqualTo(runs.Count), room.Id);
                Assert.That(walls.All(w => w.GetComponent<BoxCollider>() != null && w.gameObject.isStatic), Is.True, room.Id);
                foreach (var run in runs)
                {
                    var middle = (run.From + run.To) / 2f;
                    Assert.That(walls.Any(w => WorldBox(w.GetComponent<BoxCollider>()).Contains(new Vector3(middle.x, 1f, middle.y))),
                        Is.True, $"{room.Id}: no wall at {middle}");
                }
            }
        }

        [Test]
        public void Interior_walls_leave_doorways_open()
        {
            foreach (var room in Rooms())
            {
                var colliders = room.Prefab.GetComponentsInChildren<BoxCollider>(true);
                foreach (var doorway in RoomPlanWalls.Doorways(RoomPlans.For(room.Id)))
                {
                    var across = RoomPlanWalls.Thickness;
                    var size = doorway.AlongX
                        ? new Vector3(HouseGrid.DoorWidth, HouseGrid.DoorHeight, across)
                        : new Vector3(across, HouseGrid.DoorHeight, HouseGrid.DoorWidth);
                    var opening = new Bounds(new Vector3(doorway.Center.x, HouseGrid.DoorHeight / 2f, doorway.Center.y), size - Vector3.one * Touch);
                    var blocking = colliders.Where(c => WorldBox(c).Intersects(opening)).Select(c => c.name).ToList();
                    Assert.That(blocking, Is.Empty, $"{room.Id}: doorway at {doorway.Center}");
                }
            }
        }

        [Test]
        public void Prefabs_light_every_lit_area()
        {
            foreach (var room in Rooms())
            {
                var plan = RoomPlans.For(room.Id);
                var lit = plan.Areas.Where(a => Area(RoomPlanWalls.Usable(plan, a.Id)) >= MinLitArea).ToList();
                var lights = room.Prefab.GetComponentsInChildren<Light>(true).Where(l => l.name.StartsWith("Light_")).ToList();
                Assert.That(lights.Select(l => l.name), Is.EquivalentTo(lit.Select(a => $"Light_{a.Id}")), room.Id);
                foreach (var area in lit)
                {
                    var light = lights.Single(l => l.name == $"Light_{area.Id}");
                    var spot = light.transform.position;
                    Assert.That(RoomPlanWalls.Usable(plan, area.Id).Contains(new Vector2(spot.x, spot.z)), Is.True, $"{room.Id}:{area.Id}");
                    Assert.That(light.colorTemperature, Is.EqualTo(2700f), $"{room.Id}:{area.Id}");
                }

                var lamps = Named(room.Prefab, n => n.StartsWith("pendant_lantern")).Count()
                    + room.Prefab.transform.Cast<Transform>().Count(t => t.name == "chandelier_02");
                Assert.That(lamps, Is.EqualTo(room.Id == "stairs_lower" ? 0 : lit.Count), room.Id);
            }
        }

        [Test]
        public void Only_the_main_light_casts_shadows()
        {
            foreach (var room in Rooms())
            {
                var shadowed = room.Prefab.GetComponentsInChildren<Light>(true).Where(l => l.shadows != LightShadows.None).ToList();
                Assert.That(shadowed.Select(l => l.name), Is.EqualTo(new[] { $"Light_{RoomPlans.For(room.Id).Main.Id}" }), room.Id);
            }
        }

        [Test]
        public void Every_face_gets_a_wall_surface()
        {
            foreach (var room in Rooms())
            {
                var faces = RoomPlanWalls.Faces(RoomPlans.For(room.Id), room.Doors);
                var surfaces = Named(room.Prefab, n => n.StartsWith("Face") && n.EndsWith("Visual")).ToList();
                Assert.That(surfaces.Count, Is.EqualTo(faces.Count), room.Id);
                Assert.That(surfaces.All(s => s.GetComponent<MeshRenderer>()?.sharedMaterial != null), Is.True, room.Id);
            }
        }

        static float Area(Rect rect) => rect.width * rect.height;

        static Bounds WorldBox(BoxCollider collider)
        {
            var box = new Bounds(collider.transform.TransformPoint(collider.center), Vector3.zero);
            var half = collider.size / 2f;
            for (var i = 0; i < 8; i++)
            {
                var corner = new Vector3((i & 1) == 0 ? -half.x : half.x, (i & 2) == 0 ? -half.y : half.y, (i & 4) == 0 ? -half.z : half.z);
                box.Encapsulate(collider.transform.TransformPoint(collider.center + corner));
            }

            return box;
        }
    }
}
