using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomContainersTests
    {
        const string CatalogPath = "Assets/Game/House/RoomCatalog.asset";

        static IEnumerable<RoomDefinition> Rooms()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>(CatalogPath);
            Assert.That(catalog, Is.Not.Null);
            return catalog.AllRooms;
        }

        [TestCase("kitchen", 12)]
        [TestCase("library", 12)]
        [TestCase("pantry", 12)]
        [TestCase("study", 10)]
        [TestCase("sewing_room", 10)]
        [TestCase("bedroom", 10)]
        [TestCase("dining_room", 8)]
        [TestCase("nursery", 8)]
        [TestCase("parlor", 8)]
        [TestCase("bathroom", 6)]
        [TestCase("hall", 6)]
        [TestCase("gallery", 6)]
        [TestCase("chapel", 5)]
        [TestCase("stairs_lower", 3)]
        [TestCase("stairs_upper", 3)]
        public void Counts_match_design(string roomId, int count)
        {
            Assert.That(RoomContainers.For(roomId).Count, Is.EqualTo(count));
        }

        [Test]
        public void Unknown_room_has_no_containers()
        {
            Assert.That(RoomContainers.For("attic"), Is.Empty);
        }

        [Test]
        public void Every_catalog_room_has_a_layout_entry()
        {
            var total = Rooms().Sum(room => RoomContainers.For(room.Id).Count);
            Assert.That(total, Is.EqualTo(119));
        }

        [Test]
        public void No_container_blocks()
        {
            var blocked = new List<string>();
            foreach (var room in Rooms())
            {
                var spots = RoomContainers.For(room.Id);
                for (var i = 0; i < spots.Count; i++)
                {
                    if (RoomClearance.Blocks(spots[i].Position, RoomContainers.Footprint(spots[i]), room.Doors))
                    {
                        blocked.Add($"{room.Id}#{i}");
                    }
                }
            }

            Assert.That(blocked, Is.Empty);
        }

        [Test]
        public void Containers_do_not_overlap()
        {
            var overlaps = new List<string>();
            foreach (var room in Rooms())
            {
                var spots = RoomContainers.For(room.Id);
                for (var i = 0; i < spots.Count; i++)
                {
                    for (var j = i + 1; j < spots.Count; j++)
                    {
                        if (RoomContainers.Overlap(spots[i], spots[j]))
                        {
                            overlaps.Add($"{room.Id}#{i}/{j}");
                        }
                    }
                }
            }

            Assert.That(overlaps, Is.Empty);
        }

        [Test]
        public void Overlap_ignores_containers_at_different_heights()
        {
            var drawer = new ContainerSpot(ContainerKind.Drawer, new Vector2(0f, -7.55f), 0f, 0.8f);
            var cupboard = new ContainerSpot(ContainerKind.Cupboard, new Vector2(0f, -7.6f), 0f, 1.6f);
            var otherDrawer = new ContainerSpot(ContainerKind.Drawer, new Vector2(0.3f, -7.55f), 0f, 0.8f);

            Assert.That(RoomContainers.Overlap(drawer, cupboard), Is.False);
            Assert.That(RoomContainers.Overlap(drawer, otherDrawer), Is.True);
        }

        [Test]
        public void Footprint_turns_with_yaw()
        {
            var wardrobe = new ContainerSpot(ContainerKind.Wardrobe, Vector2.zero, 90f, 0f);

            Assert.That(RoomContainers.Footprint(wardrobe).x, Is.EqualTo(0.6f).Within(1e-4f));
            Assert.That(RoomContainers.Footprint(wardrobe).y, Is.EqualTo(1.2f).Within(1e-4f));
        }

        [Test]
        public void World_position_matches_rotation()
        {
            var cell = new GridCell(1, 2, 1);
            var spot = new ContainerSpot(ContainerKind.Drawer, new Vector2(1f, 0f), 0f, 0.8f);
            var expected = HouseGrid.ToWorld(cell) + new Vector3(0f, 0.8f, -1f);

            var actual = RoomContainers.WorldPosition(cell, 1, spot);

            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(1e-4f));
        }
    }
}
