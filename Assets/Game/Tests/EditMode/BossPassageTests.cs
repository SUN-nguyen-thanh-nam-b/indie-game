using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Haunt;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Tests.EditMode
{
    public sealed class BossPassageTests
    {
        const string BossPath = "Assets/Game/Prefabs/Boss.prefab";
        static readonly DoorSide[] Sides = { DoorSide.North, DoorSide.East, DoorSide.South, DoorSide.West };

        static IEnumerable<string> RoomIds() => Catalog().AllRooms.Select(r => r.Id);

        [Test]
        public void Boss_hitbox_fits_a_door()
        {
            var boss = AssetDatabase.LoadAssetAtPath<GameObject>(BossPath);
            var capsule = boss.GetComponent<CapsuleCollider>();
            Assert.That(capsule.radius * 2f, Is.LessThanOrEqualTo(HouseGrid.DoorWidth - 0.3f + 1e-4f));
            Assert.That(capsule.height, Is.LessThanOrEqualTo(HouseGrid.DoorHeight - 0.2f + 1e-4f));
            Assert.That(boss.GetComponent<NavMeshAgent>().radius, Is.EqualTo(capsule.radius).Within(1e-4f));

            var body = boss.transform.Find("Body").GetComponentInChildren<Renderer>();
            Assert.That(body.bounds.size.x, Is.LessThanOrEqualTo(2f * capsule.radius + 0.1f), "body width");
            Assert.That(body.bounds.size.z, Is.LessThanOrEqualTo(2f * capsule.radius + 0.1f), "body depth");
        }

        [Test]
        public void Nav_mesh_fits_the_boss()
        {
            var radius = AssetDatabase.LoadAssetAtPath<GameObject>(BossPath).GetComponent<CapsuleCollider>().radius;
            Assert.That(HouseNavMesh.AgentRadius, Is.GreaterThanOrEqualTo(radius - 1e-4f));
            var settings = HouseNavMesh.BuildSettings();
            Assert.That(settings.overrideVoxelSize, Is.True);
            Assert.That(settings.voxelSize, Is.EqualTo(0.05f).Within(1e-4f));
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Props_and_containers_sit_on_the_props_layer(string roomId)
        {
            var props = LayerMask.NameToLayer(PropLayers.Props);
            Assert.That(props, Is.EqualTo(8));
            var room = Catalog().Find(roomId).Prefab;
            foreach (var collider in room.GetComponentsInChildren<Collider>(true))
            {
                var top = TopChild(room.transform, collider.transform).name;
                var furniture = top == "Props" || top.StartsWith("Container");
                Assert.That(collider.gameObject.layer == props, Is.EqualTo(furniture), $"{roomId}: {top}/{collider.name}");
            }
        }

        [TestCaseSource(nameof(RoomIds))]
        public void Nav_mesh_crosses_every_open_door(string roomId)
        {
            WithRoomNavMesh(roomId, (definition, plan) =>
            {
                var sides = Sides.Where(side => (definition.Doors & Doors.ToMask(side)) != 0).ToList();
                var targets = sides.Select(Outside).ToList();
                if (!roomId.StartsWith("stairs"))
                {
                    var center = RoomPlanWalls.Usable(plan, plan.Main.Id).center;
                    targets.Add(new Vector3(center.x, 0f, center.y));
                }

                var start = OnMesh(Inside(sides[0]), $"{roomId}: first door");
                foreach (var target in targets)
                {
                    var path = new NavMeshPath();
                    NavMesh.CalculatePath(start, OnMesh(target, $"{roomId}: {target}"), NavMesh.AllAreas, path);
                    Assert.That(path.status, Is.EqualTo(NavMeshPathStatus.PathComplete), $"{roomId}: to {target}");
                }
            }, true);
        }

        [Test]
        public void Nav_mesh_runs_under_props()
        {
            var checkedProps = 0;
            var stranded = new List<string>();
            foreach (var roomId in RoomIds())
            {
                WithRoomNavMesh(roomId, (_, plan) =>
                {
                    var inner = plan.Areas.Select(a => Inset(RoomPlanWalls.Usable(plan, a.Id), 0.6f)).ToList();
                    var middle = RoomDressing.For(roomId).Where(p => p.Solid && p.Elevation < 0.01f && inner.Any(r => r.Contains(p.Position))).ToList();
                    checkedProps += middle.Count;
                    stranded.AddRange(middle.Where(p =>
                        !NavMesh.SamplePosition(new Vector3(p.Position.x, 0f, p.Position.y), out var hit, 0.6f, NavMesh.AllAreas)
                        || new Vector2(hit.position.x - p.Position.x, hit.position.z - p.Position.y).magnitude > 0.05f).Select(p => $"{roomId}:{p.Prop}"));
                });
            }

            Assert.That(checkedProps, Is.GreaterThan(20));
            Assert.That(stranded, Is.Empty, "props cut out of the nav mesh");
        }

        static Rect Inset(Rect rect, float by) => Rect.MinMaxRect(rect.xMin + by, rect.yMin + by, rect.xMax - by, rect.yMax - by);

        static void WithRoomNavMesh(string roomId, System.Action<RoomDefinition, RoomPlan> check, bool openDoors = false)
        {
            var definition = Catalog().Find(roomId);
            var room = (GameObject)PrefabUtility.InstantiatePrefab(definition.Prefab);
            var instance = default(NavMeshDataInstance);
            try
            {
                if (openDoors)
                {
                    OpenDoors(room, definition);
                }

                Physics.SyncTransforms();
                var sources = new List<NavMeshBuildSource>();
                NavMeshBuilder.CollectSources(room.transform, HouseNavMesh.SourceMask, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), sources);
                var bounds = new Bounds(new Vector3(0f, HouseGrid.FloorHeight / 2f, 0f), new Vector3(HouseGrid.CellSize + 6f, HouseGrid.FloorHeight + 2f, HouseGrid.CellSize + 6f));
                var data = NavMeshBuilder.BuildNavMeshData(HouseNavMesh.BuildSettings(), sources, bounds, Vector3.zero, Quaternion.identity);
                instance = NavMesh.AddNavMeshData(data);
                check(definition, RoomPlans.For(roomId));
            }
            finally
            {
                if (instance.valid)
                {
                    instance.Remove();
                }

                Object.DestroyImmediate(room);
            }
        }

        static void OpenDoors(GameObject room, RoomDefinition definition)
        {
            foreach (var door in room.GetComponentsInChildren<DoorView>(true))
            {
                door.Apply(DoorState.Open);
            }

            foreach (var side in Sides.Where(side => (definition.Doors & Doors.ToMask(side)) != 0))
            {
                var porch = new GameObject("Porch").AddComponent<BoxCollider>();
                porch.transform.SetParent(room.transform, false);
                porch.size = new Vector3(3f, 0.2f, 3f);
                porch.transform.position = Outside(side) + Vector3.down * 0.1f;
            }
        }

        static Vector3 Outside(DoorSide side)
        {
            var door = HouseGrid.DoorWorldPosition(new GridCell(0, 0, 0), side);
            var flat = new Vector3(door.x, 0f, door.z);
            return flat + flat.normalized * 1.2f;
        }

        static Vector3 Inside(DoorSide side)
        {
            var door = HouseGrid.DoorWorldPosition(new GridCell(0, 0, 0), side);
            var flat = new Vector3(door.x, 0f, door.z);
            return flat - flat.normalized * 0.5f;
        }

        static Vector3 OnMesh(Vector3 point, string label)
        {
            Assert.That(NavMesh.SamplePosition(point, out var hit, 1.5f, NavMesh.AllAreas), Is.True, $"{label} off the nav mesh");
            return hit.position;
        }

        static Transform TopChild(Transform root, Transform node)
        {
            while (node.parent != root)
            {
                node = node.parent;
            }

            return node;
        }

        static RoomCatalog Catalog() => AssetDatabase.LoadAssetAtPath<RoomCatalog>("Assets/Game/House/RoomCatalog.asset");
    }
}
