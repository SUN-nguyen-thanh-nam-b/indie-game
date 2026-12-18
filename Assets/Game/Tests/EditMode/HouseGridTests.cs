using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class HouseGridTests
    {
        [TestCase(3, -3, 1, true)]
        [TestCase(0, 0, 0, true)]
        [TestCase(4, 0, 0, false)]
        [TestCase(0, -4, 0, false)]
        [TestCase(0, 0, 2, false)]
        [TestCase(0, 0, -1, false)]
        public void InBounds_covers_seven_by_seven_cells_on_two_floors(int x, int z, int floor, bool expected)
        {
            Assert.That(HouseGrid.InBounds(new GridCell(x, z, floor)), Is.EqualTo(expected));
        }

        [Test]
        public void Cell_maps_to_the_center_of_its_floor()
        {
            Assert.That(HouseGrid.ToWorld(new GridCell(1, -2, 1)), Is.EqualTo(new Vector3(16f, 4f, -32f)));
        }

        [Test]
        public void Door_sits_mid_height_on_the_cell_edge()
        {
            Assert.That(HouseGrid.DoorWorldPosition(new GridCell(0, 0, 0), DoorSide.East), Is.EqualTo(new Vector3(8f, 1.1f, 0f)));
            Assert.That(HouseGrid.DoorWorldPosition(new GridCell(1, 0, 1), DoorSide.South), Is.EqualTo(new Vector3(16f, 5.1f, -8f)));
        }

        [Test]
        public void Rooms_are_sixteen_metres_square()
        {
            Assert.That(HouseGrid.CellSize, Is.EqualTo(16f));
        }

        [Test]
        public void Ceiling_and_upper_floor_fill_the_space_between_floors()
        {
            Assert.That(HouseGrid.SlabThickness, Is.GreaterThan(0f));
            Assert.That(HouseGrid.RoomHeight + 2f * HouseGrid.SlabThickness, Is.EqualTo(HouseGrid.FloorHeight).Within(1e-5f));
        }

        [TestCase(0, FloorMask.Ground)]
        [TestCase(1, FloorMask.Upper)]
        [TestCase(2, FloorMask.None)]
        public void Floor_maps_to_its_mask(int floor, FloorMask expected)
        {
            Assert.That(HouseGrid.ToFloorMask(floor), Is.EqualTo(expected));
        }
    }
}
