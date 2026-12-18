using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using UnityEditor;

namespace Game.Tests.EditMode
{
    public sealed class RoomCatalogTests
    {
        const string CatalogPath = "Assets/Game/House/RoomCatalog.asset";

        static RoomCatalog LoadCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<RoomCatalog>(CatalogPath);
            Assert.That(catalog, Is.Not.Null, $"No room catalog at {CatalogPath}");
            return catalog;
        }

        [Test]
        public void Room_ids_are_unique()
        {
            var ids = LoadCatalog().AllRooms.Select(room => room.Id).ToList();
            Assert.That(ids, Is.Unique);
        }

        [Test]
        public void Every_room_has_a_prefab_and_a_door()
        {
            foreach (var room in LoadCatalog().AllRooms)
            {
                Assert.That(room.Prefab, Is.Not.Null, room.Id);
                Assert.That(room.Doors, Is.Not.EqualTo(DoorMask.None), room.Id);
            }
        }

        [Test]
        public void House_has_15_rooms()
        {
            var catalog = LoadCatalog();
            Assert.That(catalog.StartingRooms.Count, Is.EqualTo(3));
            Assert.That(catalog.AllRooms.Count(), Is.EqualTo(15));
        }

        [Test]
        public void Starting_rooms_fit_and_connect()
        {
            var layout = new HouseLayout();
            foreach (var start in LoadCatalog().StartingRooms)
            {
                layout.Place(start.Room.ToSpec(), start.Cell, start.Rotation);
            }

            Assert.That(layout.GetDoorState(new GridCell(0, 0, 0), DoorSide.North), Is.EqualTo(DoorState.Open));
            Assert.That(layout.TryGet(new GridCell(0, 1, 1), out _), Is.True);
        }

        [Test]
        public void Both_floors_have_at_least_four_rooms_to_draw()
        {
            var deck = LoadCatalog().Deck;
            Assert.That(deck.Count(room => (room.Floors & FloorMask.Ground) != 0), Is.GreaterThanOrEqualTo(4));
            Assert.That(deck.Count(room => (room.Floors & FloorMask.Upper) != 0), Is.GreaterThanOrEqualTo(4));
        }

        [Test]
        public void Every_prefab_door_matches_its_definition()
        {
            foreach (var room in LoadCatalog().AllRooms)
            {
                var sides = room.Prefab.GetComponentsInChildren<DoorView>(true).Select(door => door.LocalSide).ToList();
                var mask = sides.Aggregate(DoorMask.None, (current, side) => current | Doors.ToMask(side));
                Assert.That(sides, Is.Unique, room.Id);
                Assert.That(mask, Is.EqualTo(room.Doors), room.Id);
            }
        }

        [Test]
        public void Rooms_are_found_by_id()
        {
            var catalog = LoadCatalog();
            Assert.That(catalog.Find("hall"), Is.Not.Null);
            Assert.That(catalog.Find("no_such_room"), Is.Null);
        }

        [TestCase(RoomFeature.Event, new[] { "parlor", "dining_room", "pantry", "sewing_room" })]
        [TestCase(RoomFeature.Item, new[] { "kitchen", "study", "bedroom", "bathroom" })]
        [TestCase(RoomFeature.Omen, new[] { "chapel", "nursery", "library", "gallery" })]
        public void Deck_has_four_rooms_of_each_feature(RoomFeature feature, string[] ids)
        {
            var rooms = LoadCatalog().Deck.Where(room => room.Feature == feature).Select(room => room.Id);
            Assert.That(rooms, Is.EquivalentTo(ids));
        }

        [Test]
        public void Starting_rooms_have_no_feature()
        {
            foreach (var start in LoadCatalog().StartingRooms)
            {
                Assert.That(start.Room.Feature, Is.EqualTo(RoomFeature.None), start.Room.Id);
            }
        }
    }
}
