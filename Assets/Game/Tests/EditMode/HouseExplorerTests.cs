using System.Linq;
using Game.Core;
using NUnit.Framework;
using static Game.Tests.EditMode.HouseLayoutTests;

namespace Game.Tests.EditMode
{
    public sealed class HouseExplorerTests
    {
        const int Seed = 42;
        static readonly GridCell Origin = new(0, 0, 0);

        static HouseLayout LayoutWithHall()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("hall", AllDoors), Origin, 0);
            return layout;
        }

        [Test]
        public void Opening_an_unexplored_door_places_a_room_that_connects_back()
        {
            var layout = LayoutWithHall();
            var explorer = new HouseExplorer(layout, new[] { Spec("x", AllDoors) }, Seed);
            Assert.That(explorer.OpenDoor(Origin, DoorSide.East, out var placed), Is.EqualTo(OpenDoorResult.Placed));
            Assert.That(placed.Cell, Is.EqualTo(new GridCell(1, 0, 0)));
            Assert.That(layout.TryGet(placed.Cell, out _), Is.True);
            Assert.That(layout.GetDoorState(Origin, DoorSide.East), Is.EqualTo(DoorState.Open));
        }

        [Test]
        public void Room_is_rotated_to_face_the_opened_door()
        {
            var layout = LayoutWithHall();
            var explorer = new HouseExplorer(layout, new[] { Spec("dead_end", DoorMask.North) }, Seed);
            Assert.That(explorer.OpenDoor(Origin, DoorSide.East, out var placed), Is.EqualTo(OpenDoorResult.Placed));
            Assert.That(placed.Doors, Is.EqualTo(DoorMask.West));
            Assert.That(placed.Rotation, Is.EqualTo(3));
        }

        [Test]
        public void Each_room_is_drawn_once()
        {
            var layout = LayoutWithHall();
            var explorer = new HouseExplorer(layout, new[] { Spec("x", AllDoors), Spec("y", AllDoors) }, Seed);
            explorer.OpenDoor(Origin, DoorSide.East, out var first);
            explorer.OpenDoor(Origin, DoorSide.West, out var second);
            Assert.That(new[] { first.Id, second.Id }, Is.EquivalentTo(new[] { "x", "y" }));
        }

        [Test]
        public void Door_is_sealed_when_deck_is_empty()
        {
            var layout = LayoutWithHall();
            var explorer = new HouseExplorer(layout, new[] { Spec("x", AllDoors) }, Seed);
            Assert.That(explorer.OpenDoor(Origin, DoorSide.East, out _), Is.EqualTo(OpenDoorResult.Placed));
            Assert.That(explorer.OpenDoor(Origin, DoorSide.West, out _), Is.EqualTo(OpenDoorResult.Sealed));
            Assert.That(layout.GetDoorState(Origin, DoorSide.West), Is.EqualTo(DoorState.Sealed));
            Assert.That(explorer.OpenDoor(Origin, DoorSide.West, out _), Is.EqualTo(OpenDoorResult.Sealed));
            Assert.That(layout.Rooms.Count, Is.EqualTo(2));
        }

        [Test]
        public void Room_is_only_placed_on_an_allowed_floor()
        {
            var layout = LayoutWithHall();
            var explorer = new HouseExplorer(layout, new[] { Spec("upstairs", AllDoors, FloorMask.Upper) }, Seed);
            Assert.That(explorer.OpenDoor(Origin, DoorSide.East, out _), Is.EqualTo(OpenDoorResult.Sealed));
            Assert.That(layout.Rooms.Count, Is.EqualTo(1));
        }

        [Test]
        public void Second_door_into_filled_cell_seals_when_room_has_no_door_there()
        {
            var layout = TwoDoorsIntoOneCell();
            var explorer = new HouseExplorer(layout, new[] { Spec("dead_end", DoorMask.West) }, Seed);
            Assert.That(explorer.OpenDoor(Origin, DoorSide.East, out _), Is.EqualTo(OpenDoorResult.Placed));
            Assert.That(explorer.OpenDoor(new GridCell(1, 1, 0), DoorSide.South, out _), Is.EqualTo(OpenDoorResult.Sealed));
            Assert.That(layout.GetDoorState(new GridCell(1, 1, 0), DoorSide.South), Is.EqualTo(DoorState.Sealed));
            Assert.That(layout.Rooms.Count, Is.EqualTo(3));
        }

        [Test]
        public void Second_door_into_filled_cell_opens_when_room_has_a_door_there()
        {
            var layout = TwoDoorsIntoOneCell();
            var explorer = new HouseExplorer(layout, new[] { Spec("cross", AllDoors), Spec("spare", AllDoors) }, Seed);
            explorer.OpenDoor(Origin, DoorSide.East, out _);
            Assert.That(explorer.OpenDoor(new GridCell(1, 1, 0), DoorSide.South, out _), Is.EqualTo(OpenDoorResult.AlreadyOpen));
            Assert.That(layout.GetDoorState(new GridCell(1, 1, 0), DoorSide.South), Is.EqualTo(DoorState.Open));
            Assert.That(layout.Rooms.Count, Is.EqualTo(3));
        }

        [Test]
        public void Opening_an_open_door_again_changes_nothing()
        {
            var layout = LayoutWithHall();
            var explorer = new HouseExplorer(layout, new[] { Spec("x", AllDoors), Spec("y", AllDoors) }, Seed);
            explorer.OpenDoor(Origin, DoorSide.East, out _);
            Assert.That(explorer.OpenDoor(Origin, DoorSide.East, out _), Is.EqualTo(OpenDoorResult.AlreadyOpen));
            Assert.That(layout.Rooms.Count, Is.EqualTo(2));
        }

        [Test]
        public void Same_seed_builds_the_same_house()
        {
            Assert.That(Explore(Seed), Is.EqualTo(Explore(Seed)));
        }

        [Test]
        public void Rejects_a_door_that_does_not_exist()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", DoorMask.North), Origin, 0);
            var explorer = new HouseExplorer(layout, new[] { Spec("x", AllDoors) }, Seed);
            Assert.That(explorer.OpenDoor(new GridCell(2, 2, 0), DoorSide.North, out _), Is.EqualTo(OpenDoorResult.Rejected));
            Assert.That(explorer.OpenDoor(Origin, DoorSide.East, out _), Is.EqualTo(OpenDoorResult.Rejected));
            Assert.That(layout.Rooms.Count, Is.EqualTo(1));
        }

        static HouseLayout TwoDoorsIntoOneCell()
        {
            var layout = new HouseLayout();
            layout.Place(Spec("a", DoorMask.East), Origin, 0);
            layout.Place(Spec("b", DoorMask.South), new GridCell(1, 1, 0), 0);
            return layout;
        }

        static string Explore(int seed)
        {
            var layout = LayoutWithHall();
            var deck = new[]
            {
                Spec("p", DoorMask.North | DoorMask.South), Spec("q", DoorMask.North | DoorMask.East),
                Spec("r", AllDoors), Spec("s", DoorMask.South), Spec("t", DoorMask.North | DoorMask.East | DoorMask.South),
            };
            var explorer = new HouseExplorer(layout, deck, seed);
            foreach (var side in new[] { DoorSide.East, DoorSide.West, DoorSide.North, DoorSide.South })
            {
                explorer.OpenDoor(Origin, side, out _);
            }

            return string.Join(";", layout.Rooms.Select(r => $"{r.Id}@{r.Cell}r{r.Rotation}"));
        }
    }
}
