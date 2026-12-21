using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public static class RoomContainers
    {
        static readonly ContainerSpot[] None = new ContainerSpot[0];

        public static IReadOnlyList<ContainerSpot> For(string roomId) =>
            roomId != null && RoomContainerLayouts.ByRoom.TryGetValue(roomId, out var spots) ? spots : None;

        public static Vector3 Size(ContainerKind kind) => kind switch
        {
            ContainerKind.Drawer => new Vector3(0.6f, 0.2f, 0.5f),
            ContainerKind.Cupboard => new Vector3(0.8f, 0.7f, 0.4f),
            ContainerKind.Wardrobe => new Vector3(1.2f, 2f, 0.6f),
            ContainerKind.Chest => new Vector3(0.9f, 0.5f, 0.5f),
            _ => new Vector3(0.6f, 0.6f, 0.6f),
        };

        public static Vector2 Footprint(ContainerSpot spot)
        {
            var size = Size(spot.Kind);
            var radians = spot.Yaw * Mathf.Deg2Rad;
            var cos = Mathf.Abs(Mathf.Cos(radians));
            var sin = Mathf.Abs(Mathf.Sin(radians));
            return new Vector2(cos * size.x + sin * size.z, sin * size.x + cos * size.z);
        }

        public static bool Overlap(ContainerSpot a, ContainerSpot b)
        {
            const float epsilon = 1e-3f;
            var aTop = a.Height + Size(a.Kind).y;
            var bTop = b.Height + Size(b.Kind).y;
            if (aTop <= b.Height + epsilon || bTop <= a.Height + epsilon)
            {
                return false;
            }

            var bHalf = Footprint(b) / 2f;
            var bRect = Rect.MinMaxRect(b.Position.x - bHalf.x, b.Position.y - bHalf.y, b.Position.x + bHalf.x, b.Position.y + bHalf.y);
            var aHalf = Footprint(a) / 2f;
            return RoomClearance.Overlaps(a.Position - aHalf, a.Position + aHalf, bRect);
        }

        public static Vector3 WorldPosition(GridCell cell, int rotation, ContainerSpot spot) =>
            HouseGrid.ToWorld(cell) + Quaternion.Euler(0f, 90f * rotation, 0f) * new Vector3(spot.Position.x, spot.Height, spot.Position.y);

        public static ContainerSpot OnWall(ContainerKind kind, Rect usable, DoorSide wall, float along, float height)
        {
            var inset = Size(kind).z / 2f;
            var center = usable.center;
            return wall switch
            {
                DoorSide.South => new ContainerSpot(kind, new Vector2(center.x + along, usable.yMin + inset), 0f, height),
                DoorSide.North => new ContainerSpot(kind, new Vector2(center.x + along, usable.yMax - inset), 180f, height),
                DoorSide.West => new ContainerSpot(kind, new Vector2(usable.xMin + inset, center.y + along), 90f, height),
                _ => new ContainerSpot(kind, new Vector2(usable.xMax - inset, center.y + along), 270f, height),
            };
        }
    }
}
