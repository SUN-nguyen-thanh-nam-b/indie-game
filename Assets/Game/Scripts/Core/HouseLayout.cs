using System;
using System.Collections.Generic;

namespace Game.Core
{
    public sealed class HouseLayout
    {
        const int RotationCount = 4;

        readonly List<PlacedRoom> rooms = new();
        readonly Dictionary<GridCell, PlacedRoom> roomsByCell = new();
        readonly HashSet<(GridCell cell, DoorSide side)> sealedDoors = new();

        public IReadOnlyCollection<PlacedRoom> Rooms => rooms;

        public bool TryGet(GridCell cell, out PlacedRoom room)
        {
            return roomsByCell.TryGetValue(cell, out room);
        }

        public PlacedRoom Place(RoomSpec spec, GridCell cell, int rotation)
        {
            if (!HouseGrid.InBounds(cell))
            {
                throw new InvalidOperationException($"Cell {cell} is outside the house grid.");
            }

            if (roomsByCell.ContainsKey(cell))
            {
                throw new InvalidOperationException($"Cell {cell} already holds a room.");
            }

            var turns = ((rotation % RotationCount) + RotationCount) % RotationCount;
            var placed = new PlacedRoom(spec.Id, cell, turns, Doors.Rotate(spec.Doors, turns));
            rooms.Add(placed);
            roomsByCell.Add(cell, placed);
            return placed;
        }

        public void Seal(GridCell cell, DoorSide side)
        {
            sealedDoors.Add((cell, side));
        }

        public DoorState GetDoorState(GridCell cell, DoorSide side)
        {
            if (!roomsByCell.TryGetValue(cell, out var room) || !HasDoor(room, side))
            {
                return DoorState.NoDoor;
            }

            var beyond = cell.Neighbor(side);
            if (!HouseGrid.InBounds(beyond))
            {
                return DoorState.Sealed;
            }

            if (roomsByCell.TryGetValue(beyond, out var neighbor))
            {
                return HasDoor(neighbor, Doors.Opposite(side)) ? DoorState.Open : DoorState.Sealed;
            }

            return sealedDoors.Contains((cell, side)) ? DoorState.Sealed : DoorState.Unexplored;
        }

        static bool HasDoor(PlacedRoom room, DoorSide side)
        {
            return (room.Doors & Doors.ToMask(side)) != 0;
        }
    }
}
