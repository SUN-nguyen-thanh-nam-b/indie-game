using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public enum OpenDoorResult
    {
        Rejected,
        AlreadyOpen,
        Placed,
        Sealed,
    }

    public sealed class HouseExplorer
    {
        const int RotationCount = 4;

        readonly HouseLayout layout;
        readonly List<RoomSpec> deck;
        readonly Random random;

        public HouseExplorer(HouseLayout layout, IEnumerable<RoomSpec> deck, int seed)
        {
            this.layout = layout;
            this.deck = deck.ToList();
            random = new Random(seed);
        }

        public OpenDoorResult OpenDoor(GridCell cell, DoorSide side, out PlacedRoom placed)
        {
            placed = default;
            switch (layout.GetDoorState(cell, side))
            {
                case DoorState.NoDoor:
                    return OpenDoorResult.Rejected;
                case DoorState.Open:
                    return OpenDoorResult.AlreadyOpen;
                case DoorState.Sealed:
                    return OpenDoorResult.Sealed;
            }

            var target = cell.Neighbor(side);
            var entry = Doors.Opposite(side);
            var floor = HouseGrid.ToFloorMask(target.Floor);
            var candidates = Enumerable.Range(0, deck.Count)
                .Where(i => (deck[i].Floors & floor) != 0 && ValidRotations(deck[i], entry).Count > 0)
                .ToList();
            if (candidates.Count == 0)
            {
                layout.Seal(cell, side);
                return OpenDoorResult.Sealed;
            }

            var index = candidates[random.Next(candidates.Count)];
            var spec = deck[index];
            var rotations = ValidRotations(spec, entry);
            var rotation = rotations[random.Next(rotations.Count)];
            deck.RemoveAt(index);
            placed = layout.Place(spec, target, rotation);
            return OpenDoorResult.Placed;
        }

        static List<int> ValidRotations(RoomSpec spec, DoorSide entry)
        {
            var entryMask = Doors.ToMask(entry);
            return Enumerable.Range(0, RotationCount)
                .Where(rotation => (Doors.Rotate(spec.Doors, rotation) & entryMask) != 0)
                .ToList();
        }
    }
}
