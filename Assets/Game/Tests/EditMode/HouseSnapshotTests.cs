using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using NUnit.Framework;
using static Game.Tests.EditMode.HouseLayoutTests;

namespace Game.Tests.EditMode
{
    public sealed class HouseSnapshotTests
    {
        static readonly RoomSpec[] Specs =
        {
            Spec("start", AllDoors),
            Spec("corridor", DoorMask.North | DoorMask.South),
            Spec("corner", DoorMask.North | DoorMask.East),
            Spec("dead_end", DoorMask.South),
        };

        static RoomSpec? Lookup(string id)
        {
            return Specs.Any(spec => spec.Id == id) ? Specs.First(spec => spec.Id == id) : null;
        }

        static readonly GridCell Origin = new(0, 0, 0);

        [Test]
        public void Placed_room_data_keeps_id_cell_and_rotation()
        {
            var room = new PlacedRoom("corner", new GridCell(-2, 3, 1), 3, DoorMask.West | DoorMask.North);

            var data = new PlacedRoomData(room);

            Assert.That(data.Id.ToString(), Is.EqualTo("corner"));
            Assert.That(data.Cell, Is.EqualTo(new GridCell(-2, 3, 1)));
            Assert.That(data.Rotation, Is.EqualTo(3));
        }

        [Test]
        public void Sealed_door_data_keeps_cell_and_side()
        {
            var data = new SealedDoorData(new GridCell(1, -3, 0), DoorSide.West);

            Assert.That(data.Cell, Is.EqualTo(new GridCell(1, -3, 0)));
            Assert.That(data.DoorSide, Is.EqualTo(DoorSide.West));
        }

        [Test]
        public void Rebuilt_house_has_the_same_rooms_and_door_states()
        {
            var original = new HouseLayout();
            var sealedDoors = new List<SealedDoorData>();
            original.Place(Specs[0], Origin, 0);
            var explorer = new HouseExplorer(original, Specs.Skip(1), seed: 7);
            foreach (var side in new[] { DoorSide.North, DoorSide.East, DoorSide.South, DoorSide.West })
            {
                if (explorer.OpenDoor(Origin, side, out _) == OpenDoorResult.Sealed)
                {
                    sealedDoors.Add(new SealedDoorData(Origin, side));
                }
            }

            var rebuilt = HouseSnapshot.Rebuild(original.Rooms.Select(room => new PlacedRoomData(room)), sealedDoors, Lookup);

            Assert.That(rebuilt.Rooms.Select(Describe), Is.EqualTo(original.Rooms.Select(Describe)));
            foreach (var room in original.Rooms)
            {
                for (var side = 0; side < 4; side++)
                {
                    var doorSide = (DoorSide)side;
                    Assert.That(rebuilt.GetDoorState(room.Cell, doorSide), Is.EqualTo(original.GetDoorState(room.Cell, doorSide)),
                        $"{room.Id} {doorSide}");
                }
            }
        }

        [Test]
        public void Sealed_doors_stay_sealed_after_rebuild()
        {
            var rooms = new[] { new PlacedRoomData(new PlacedRoom("start", Origin, 0, AllDoors)) };
            var sealedDoors = new[] { new SealedDoorData(Origin, DoorSide.East) };

            var rebuilt = HouseSnapshot.Rebuild(rooms, sealedDoors, Lookup);

            Assert.That(rebuilt.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.Sealed));
            Assert.That(rebuilt.GetDoorState(Origin, DoorSide.West), Is.EqualTo(DoorState.Unexplored));
        }

        [Test]
        public void Rotation_is_applied_from_the_room_spec()
        {
            var rooms = new[] { new PlacedRoomData(new PlacedRoom("dead_end", Origin, 1, DoorMask.West)) };

            var rebuilt = HouseSnapshot.Rebuild(rooms, new SealedDoorData[0], Lookup);

            Assert.That(rebuilt.GetDoorState(Origin, DoorSide.West), Is.EqualTo(DoorState.Unexplored));
            Assert.That(rebuilt.GetDoorState(Origin, DoorSide.South), Is.EqualTo(DoorState.NoDoor));
        }

        [Test]
        public void Rooms_with_unknown_ids_are_skipped()
        {
            var rooms = new[]
            {
                new PlacedRoomData(new PlacedRoom("start", Origin, 0, AllDoors)),
                new PlacedRoomData(new PlacedRoom("from_a_newer_build", new GridCell(0, 1, 0), 0, DoorMask.South)),
            };

            var rebuilt = HouseSnapshot.Rebuild(rooms, new SealedDoorData[0], Lookup);

            Assert.That(rebuilt.Rooms.Select(room => room.Id), Is.EqualTo(new[] { "start" }));
        }

        static string Describe(PlacedRoom room)
        {
            return $"{room.Id}@{room.Cell},{room.Rotation},{room.Doors}";
        }
    }
}
