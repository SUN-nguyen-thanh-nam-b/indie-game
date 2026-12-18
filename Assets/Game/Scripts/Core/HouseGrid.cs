using System;
using UnityEngine;

namespace Game.Core
{
    [Flags]
    public enum FloorMask
    {
        None = 0,
        Ground = 1,
        Upper = 2,
    }

    public static class HouseGrid
    {
        public const float CellSize = 16f;
        public const float FloorHeight = 4f;
        public const float SlabThickness = 0.1f;
        public const float RoomHeight = FloorHeight - 2f * SlabThickness;
        public const float DoorWidth = 1.2f;
        public const float DoorHeight = 2.2f;
        public const int MinCoord = -3;
        public const int MaxCoord = 3;
        public const int FloorCount = 2;

        public static bool InBounds(GridCell cell)
        {
            return cell.X >= MinCoord && cell.X <= MaxCoord
                && cell.Z >= MinCoord && cell.Z <= MaxCoord
                && cell.Floor >= 0 && cell.Floor < FloorCount;
        }

        public static FloorMask ToFloorMask(int floor)
        {
            return floor >= 0 && floor < FloorCount ? (FloorMask)(1 << floor) : FloorMask.None;
        }

        public static Vector3 ToWorld(GridCell cell)
        {
            return new Vector3(cell.X * CellSize, cell.Floor * FloorHeight, cell.Z * CellSize);
        }

        public static GridCell ToCell(Vector3 world)
        {
            var floor = Mathf.Clamp(Mathf.FloorToInt((world.y + 1f) / FloorHeight), 0, FloorCount - 1);
            return new GridCell(Mathf.RoundToInt(world.x / CellSize), Mathf.RoundToInt(world.z / CellSize), floor);
        }

        public static Vector3 DoorWorldPosition(GridCell cell, DoorSide side)
        {
            var neighbor = ToWorld(cell.Neighbor(side));
            var center = ToWorld(cell);
            return (center + neighbor) / 2f + Vector3.up * (DoorHeight / 2f);
        }
    }
}
