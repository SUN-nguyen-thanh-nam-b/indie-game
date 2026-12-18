using System;

namespace Game.Core
{
    public readonly struct GridCell : IEquatable<GridCell>
    {
        public GridCell(int x, int z, int floor)
        {
            X = x;
            Z = z;
            Floor = floor;
        }

        public int X { get; }
        public int Z { get; }
        public int Floor { get; }

        public GridCell Neighbor(DoorSide side)
        {
            return side switch
            {
                DoorSide.North => new GridCell(X, Z + 1, Floor),
                DoorSide.East => new GridCell(X + 1, Z, Floor),
                DoorSide.South => new GridCell(X, Z - 1, Floor),
                _ => new GridCell(X - 1, Z, Floor),
            };
        }

        public bool Equals(GridCell other)
        {
            return X == other.X && Z == other.Z && Floor == other.Floor;
        }

        public override bool Equals(object obj)
        {
            return obj is GridCell other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Z, Floor);
        }

        public override string ToString()
        {
            return $"({X},{Z},{Floor})";
        }
    }
}
