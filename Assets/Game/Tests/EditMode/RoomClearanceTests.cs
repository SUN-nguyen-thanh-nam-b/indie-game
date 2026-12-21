using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class RoomClearanceTests
    {
        const DoorMask AllDoors = DoorMask.North | DoorMask.East | DoorMask.South | DoorMask.West;
        static readonly Vector2 OneByOne = new(1f, 1f);

        [Test]
        public void Blocks_detects_center()
        {
            Assert.That(RoomClearance.Blocks(new Vector2(1f, 0f), OneByOne, DoorMask.None), Is.True);
        }

        [Test]
        public void Blocks_detects_door_lane()
        {
            Assert.That(RoomClearance.Blocks(new Vector2(0f, 7f), OneByOne, DoorMask.North), Is.True);
            Assert.That(RoomClearance.Blocks(new Vector2(0f, 7f), OneByOne, DoorMask.South), Is.False);
        }

        [Test]
        public void Blocks_detects_door_lanes_on_every_side()
        {
            Assert.That(RoomClearance.Blocks(new Vector2(7f, 0.5f), OneByOne, DoorMask.East), Is.True);
            Assert.That(RoomClearance.Blocks(new Vector2(0.5f, -7f), OneByOne, DoorMask.South), Is.True);
            Assert.That(RoomClearance.Blocks(new Vector2(-7f, -0.5f), OneByOne, DoorMask.West), Is.True);
        }

        [Test]
        public void Blocks_detects_outside_walls()
        {
            Assert.That(RoomClearance.Blocks(new Vector2(7.9f, 0f), OneByOne, DoorMask.None), Is.True);
        }

        [Test]
        public void Touching_the_inner_wall_is_fine()
        {
            Assert.That(RoomClearance.Blocks(new Vector2(0f, -7.55f), new Vector2(0.6f, 0.5f), DoorMask.North), Is.False);
        }

        [Test]
        public void Corner_is_fine()
        {
            Assert.That(RoomClearance.Blocks(new Vector2(6f, 6f), OneByOne, AllDoors), Is.False);
        }
    }
}
