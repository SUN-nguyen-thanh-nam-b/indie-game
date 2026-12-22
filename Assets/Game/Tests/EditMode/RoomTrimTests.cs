using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class RoomTrimTests
    {
        const float Tolerance = 0.01f;
        const string Parts = "Assets/Game/Art/Models/RoomParts";
        const string Props = "Assets/Game/Art/Models/Props";

        static IEnumerable<RoomDefinition> Rooms() =>
            AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset").AllRooms;

        static Transform Trim(RoomDefinition room)
        {
            var trim = room.Prefab.transform.Find("Trim");
            Assert.That(trim, Is.Not.Null, $"{room.Id}: no Trim holder");
            return trim;
        }

        [Test]
        public void Panelled_faces_are_fully_wainscoted()
        {
            foreach (var room in Rooms())
            {
                var plan = RoomPlans.For(room.Id);
                var faces = RoomPlanWalls.Faces(plan, room.Doors);
                var trim = Trim(room);
                for (var i = 0; i < faces.Count; i++)
                {
                    var width = trim.Cast<Transform>().Where(t => t.name.StartsWith($"Wainscot{i}_")).Sum(t => t.localScale.x);
                    var expected = plan.Area(faces[i].AreaId).Theme.Panelled ? (faces[i].To - faces[i].From).magnitude : 0f;
                    Assert.That(width, Is.EqualTo(expected).Within(Tolerance), $"{room.Id}: face {i} of {faces[i].AreaId}");
                }
            }
        }

        [Test]
        public void Every_doorway_gets_an_arch_frame()
        {
            foreach (var room in Rooms())
            {
                var doorways = RoomPlanWalls.Doorways(RoomPlans.For(room.Id));
                var frames = Trim(room).Cast<Transform>().Where(t => t.name.StartsWith("ArchFrame")).ToList();
                Assert.That(frames.Count, Is.EqualTo(doorways.Count), room.Id);
                foreach (var doorway in doorways)
                {
                    Assert.That(frames.Any(f => Vector2.Distance(new Vector2(f.position.x, f.position.z), doorway.Center) < Tolerance),
                        Is.True, $"{room.Id}: no frame at {doorway.Center}");
                }
            }
        }

        [Test]
        public void Trim_has_no_colliders()
        {
            foreach (var room in Rooms())
            {
                Assert.That(Trim(room).GetComponentsInChildren<Collider>(true), Is.Empty, room.Id);
            }
        }

        [Test]
        public void Arch_frame_leaves_the_opening_clear()
        {
            foreach (var room in Rooms())
            {
                foreach (var frame in Trim(room).Cast<Transform>().Where(t => t.name.StartsWith("ArchFrame")))
                {
                    var alongX = Mathf.Abs(frame.right.x) > 0.5f;
                    var half = new Vector3(HouseGrid.DoorWidth / 2f - Tolerance, 0f, 0.5f);
                    var size = alongX ? new Vector3(half.x, 0f, half.z) : new Vector3(half.z, 0f, half.x);
                    var opening = new Bounds(new Vector3(frame.position.x, HouseGrid.DoorHeight / 2f, frame.position.z),
                        new Vector3(size.x * 2f, HouseGrid.DoorHeight - 2f * Tolerance, size.z * 2f));
                    foreach (var filter in frame.GetComponentsInChildren<MeshFilter>())
                    {
                        var inside = filter.sharedMesh.vertices.Select(filter.transform.TransformPoint).Where(opening.Contains).ToList();
                        Assert.That(inside, Is.Empty, $"{room.Id}:{frame.name}");
                    }
                }
            }
        }

        [Test]
        public void Coffered_ceilings_cover_their_area()
        {
            foreach (var room in Rooms())
            {
                var plan = RoomPlans.For(room.Id);
                foreach (var area in plan.Areas)
                {
                    var tiles = Trim(room).Cast<Transform>().Where(t => t.name.StartsWith($"Coffer_{area.Id}_")).ToList();
                    var usable = RoomPlanWalls.Usable(plan, area.Id);
                    var covered = tiles.Sum(t => t.localScale.x * t.localScale.z * 4f);
                    var expected = area.Theme.Coffered ? usable.width * usable.height : 0f;
                    Assert.That(covered, Is.EqualTo(expected).Within(0.05f), $"{room.Id}:{area.Id}");
                }
            }
        }

        [Test]
        public void Window_glow_keeps_its_emission()
        {
            var glow = ArtMaterials.Load("window_glow");
            Assert.That(glow.globalIlluminationFlags & MaterialGlobalIlluminationFlags.RealtimeDirectEmission,
                Is.Not.EqualTo(MaterialGlobalIlluminationFlags.None));
            Assert.That(glow.IsKeywordEnabled("_EMISSION"), Is.True);
            foreach (var window in new[] { "fake_window", "fake_window_torn", "boarded_window" })
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{Props}/{window}.fbx");
                Assert.That(model, Is.Not.Null, window);
                var slots = model.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Select(m => m.name);
                Assert.That(slots, Has.Member("window_glow"), window);
                var bounds = model.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh.bounds).First();
                Assert.That(bounds.size.z, Is.LessThanOrEqualTo(0.25f), $"{window} hugs the wall");
            }
        }
    }
}
