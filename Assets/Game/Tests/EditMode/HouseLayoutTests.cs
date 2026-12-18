using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HouseLayoutTests
    {
        internal const DoorMask AllDoors = DoorMask.North | DoorMask.East | DoorMask.South | DoorMask.West;
        static readonly GridCell Origin = new(0, 0, 0);

        internal static RoomSpec Spec(string id, DoorMask doors, FloorMask floors = FloorMask.Ground | FloorMask.Upper)
        {
            return new RoomSpec(id, floors, doors);
        }

        [Test]
        public void Door_into_empty_cell_is_unexplored()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", AllDoors), Origin, 0);
            Assert.That(layout.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.Unexplored));
        }

        [Test]
        public void Side_without_doorway_is_NoDoor()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", DoorMask.North), Origin, 0);
            Assert.That(layout.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.NoDoor));
            Assert.That(layout.GetDoorState(new GridCell(2, 2, 0), DoorSide.North), Is.EqualTo(DoorState.NoDoor));
        }

        [Test]
        public void Door_facing_grid_edge_is_sealed()
        {
            var layout = new HouseLayout();
            var edge = new GridCell(3, 0, 0);
            layout.Place(Spec("a", AllDoors), edge, 0);
            Assert.That(layout.GetDoorState(edge, DoorSide.East), Is.EqualTo(DoorState.Sealed));
            Assert.That(layout.GetDoorState(edge, DoorSide.West), Is.EqualTo(DoorState.Unexplored));
        }

        [Test]
        public void Rooms_with_facing_doors_are_open_both_ways()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", DoorMask.East), Origin, 0);
            layout.Place(Spec("b", DoorMask.West), new GridCell(1, 0, 0), 0);
            Assert.That(layout.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.Open));
            Assert.That(layout.GetDoorState(new GridCell(1, 0, 0), DoorSide.West), Is.EqualTo(DoorState.Open));
        }

        [Test]
        public void Door_facing_a_wall_is_sealed()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", DoorMask.East), Origin, 0);
            layout.Place(Spec("b", DoorMask.North), new GridCell(1, 0, 0), 0);
            Assert.That(layout.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.Sealed));
            Assert.That(layout.GetDoorState(new GridCell(1, 0, 0), DoorSide.West), Is.EqualTo(DoorState.NoDoor));
        }

        [Test]
        public void Rotated_room_uses_rotated_doors()
        {
            var layout = new HouseLayout();
            var placed = layout.Place(Spec("a", DoorMask.North), Origin, 1);
            Assert.That(placed.Doors, Is.EqualTo(DoorMask.East));
            Assert.That(placed.Rotation, Is.EqualTo(1));
            Assert.That(layout.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.Unexplored));
            Assert.That(layout.GetDoorState(Origin, DoorSide.North), Is.EqualTo(DoorState.NoDoor));
        }

        [Test]
        public void Placing_on_occupied_or_out_of_bounds_cell_throws()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", AllDoors), Origin, 0);
            Assert.Throws<InvalidOperationException>(() => layout.Place(Spec("b", AllDoors), Origin, 0));
            Assert.Throws<InvalidOperationException>(() => layout.Place(Spec("c", AllDoors), new GridCell(4, 0, 0), 0));
            Assert.That(layout.Rooms.Count, Is.EqualTo(1));
        }

        [Test]
        public void Placed_room_can_be_looked_up_by_cell()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", AllDoors), Origin, 2);
            Assert.That(layout.TryGet(Origin, out var room), Is.True);
            Assert.That(room.Id, Is.EqualTo("a"));
            Assert.That(room.Cell, Is.EqualTo(Origin));
            Assert.That(layout.TryGet(new GridCell(1, 0, 0), out _), Is.False);
        }

        [Test]
        public void Sealed_door_opens_when_a_matching_room_arrives_from_elsewhere()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", AllDoors), Origin, 0);
            layout.Seal(Origin, DoorSide.East);
            Assert.That(layout.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.Sealed));
            layout.Place(Spec("b", DoorMask.West), new GridCell(1, 0, 0), 0);
            Assert.That(layout.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.Open));
        }
    }
}
