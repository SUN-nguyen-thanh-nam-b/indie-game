using System;

namespace Game.Core
{
    public enum DoorSide
    {
        North,
        East,
        South,
        West,
    }

    [Flags]
    public enum DoorMask
    {
        None = 0,
        North = 1,
        East = 2,
        South = 4,
        West = 8,
    }

    public static class Doors
    {
        const int SideCount = 4;

        public static DoorSide Opposite(DoorSide side)
        {
            return Rotate(side, 2);
        }

        public static DoorMask ToMask(DoorSide side)
        {
            return (DoorMask)(1 << (int)side);
        }

        public static DoorSide Rotate(DoorSide side, int quarterTurns)
        {
            var turns = ((quarterTurns % SideCount) + SideCount) % SideCount;
            return (DoorSide)(((int)side + turns) % SideCount);
        }

        public static DoorMask Rotate(DoorMask mask, int quarterTurns)
        {
            var rotated = DoorMask.None;
            for (var side = DoorSide.North; side <= DoorSide.West; side++)
            {
                if ((mask & ToMask(side)) != 0)
                {
                    rotated |= ToMask(Rotate(side, quarterTurns));
                }
            }

            return rotated;
        }
    }
}
