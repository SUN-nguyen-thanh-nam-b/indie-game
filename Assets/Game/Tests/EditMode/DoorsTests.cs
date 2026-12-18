using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class DoorsTests
    {
        const DoorMask AllDoors = DoorMask.North | DoorMask.East | DoorMask.South | DoorMask.West;

        [TestCase(DoorSide.North, DoorSide.South)]
        [TestCase(DoorSide.South, DoorSide.North)]
        [TestCase(DoorSide.East, DoorSide.West)]
        [TestCase(DoorSide.West, DoorSide.East)]
        public void Opposite_faces_back(DoorSide side, DoorSide expected)
        {
            Assert.That(Doors.Opposite(side), Is.EqualTo(expected));
        }

        [TestCase(DoorSide.North, DoorMask.North)]
        [TestCase(DoorSide.West, DoorMask.West)]
        public void Side_maps_to_its_mask(DoorSide side, DoorMask expected)
        {
            Assert.That(Doors.ToMask(side), Is.EqualTo(expected));
        }

        [TestCase(DoorSide.North, 1, DoorSide.East)]
        [TestCase(DoorSide.West, 1, DoorSide.North)]
        [TestCase(DoorSide.North, -1, DoorSide.West)]
        [TestCase(DoorSide.South, 4, DoorSide.South)]
        [TestCase(DoorSide.East, 6, DoorSide.West)]
        public void Side_rotates_clockwise_by_quarter_turns(DoorSide side, int quarterTurns, DoorSide expected)
        {
            Assert.That(Doors.Rotate(side, quarterTurns), Is.EqualTo(expected));
        }

        [Test]
        public void Mask_rotates_every_door()
        {
            Assert.That(Doors.Rotate(DoorMask.North | DoorMask.East, 1), Is.EqualTo(DoorMask.East | DoorMask.South));
            Assert.That(Doors.Rotate(DoorMask.West, -1), Is.EqualTo(DoorMask.South));
            Assert.That(Doors.Rotate(DoorMask.None, 2), Is.EqualTo(DoorMask.None));
            Assert.That(Doors.Rotate(AllDoors, 3), Is.EqualTo(AllDoors));
        }

        [Test]
        public void Neighbor_moves_one_cell_on_the_same_floor()
        {
            var cell = new GridCell(0, 0, 1);
            Assert.That(cell.Neighbor(DoorSide.North), Is.EqualTo(new GridCell(0, 1, 1)));
            Assert.That(cell.Neighbor(DoorSide.East), Is.EqualTo(new GridCell(1, 0, 1)));
            Assert.That(cell.Neighbor(DoorSide.South), Is.EqualTo(new GridCell(0, -1, 1)));
            Assert.That(cell.Neighbor(DoorSide.West), Is.EqualTo(new GridCell(-1, 0, 1)));
        }
    }
}
