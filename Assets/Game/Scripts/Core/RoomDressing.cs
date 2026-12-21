using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public static class RoomDressing
    {
        const float Epsilon = 1e-3f;
        static readonly PropPlacement[] None = new PropPlacement[0];
        public static readonly Rect StairZone = Rect.MinMaxRect(-1.5f, -4.5f, 1.5f, 4.5f);

        public static IReadOnlyList<PropPlacement> For(string roomId) =>
            roomId != null && RoomDressingLayouts.ByRoom.TryGetValue(roomId, out var room) ? room.Props : None;

        public static IReadOnlyList<string> Unplaced(string roomId) =>
            roomId != null && RoomDressingLayouts.ByRoom.TryGetValue(roomId, out var room) ? room.Unplaced : new string[0];

        public static int RealItemCount(string roomId) => For(roomId).Count(prop => !PropSizes.IsDressing(prop.Prop));

        public static Vector3 Size(string prop) => PropSizes.Of(prop);

        public static PropPlacement At(string prop, Vector2 position, float yaw, float elevation = 0f, bool solid = true)
        {
            var size = Size(prop);
            var radians = yaw * Mathf.Deg2Rad;
            var cos = Mathf.Abs(Mathf.Cos(radians));
            var sin = Mathf.Abs(Mathf.Sin(radians));
            var footprint = new Vector2(cos * size.x + sin * size.z, sin * size.x + cos * size.z);
            return new PropPlacement(prop, position, yaw, footprint, solid, elevation, size.y);
        }

        public static PropPlacement OnWall(string prop, Rect usable, DoorSide wall, float along, float elevation = 0f, bool solid = true)
        {
            var inset = Size(prop).z / 2f;
            var center = usable.center;
            return wall switch
            {
                DoorSide.South => At(prop, new Vector2(center.x + along, usable.yMin + inset), 0f, elevation, solid),
                DoorSide.North => At(prop, new Vector2(center.x + along, usable.yMax - inset), 180f, elevation, solid),
                DoorSide.West => At(prop, new Vector2(usable.xMin + inset, center.y + along), 90f, elevation, solid),
                _ => At(prop, new Vector2(usable.xMax - inset, center.y + along), 270f, elevation, solid),
            };
        }

        public static bool Blocks(PropPlacement prop, DoorMask doors, bool stairwell, bool ramp) =>
            RoomClearance.Blocks(prop.Position, prop.Footprint, doors) || ((stairwell || ramp) && Overlaps(prop, StairZone));

        public static bool CoversContainer(PropPlacement prop, string roomId) => RoomContainers.For(roomId).Any(spot => Covers(prop, spot));

        public static bool Covers(PropPlacement prop, ContainerSpot spot)
        {
            var top = spot.Height + RoomContainers.Size(spot.Kind).y;
            var half = RoomContainers.Footprint(spot) / 2f;
            return Stacked(prop.Elevation, prop.Elevation + prop.Height, spot.Height, top)
                && Overlaps(prop, Rect.MinMaxRect(spot.Position.x - half.x, spot.Position.y - half.y, spot.Position.x + half.x, spot.Position.y + half.y));
        }

        public static bool Overlap(PropPlacement a, PropPlacement b) =>
            Stacked(a.Elevation, a.Elevation + a.Height, b.Elevation, b.Elevation + b.Height) && Overlaps(a, Bounds(b));

        static bool Stacked(float bottomA, float topA, float bottomB, float topB) => bottomA < topB - Epsilon && bottomB < topA - Epsilon;

        static bool Overlaps(PropPlacement prop, Rect rect) =>
            RoomClearance.Overlaps(prop.Position - prop.Footprint / 2f, prop.Position + prop.Footprint / 2f, rect);

        static Rect Bounds(PropPlacement prop) =>
            new(prop.Position - prop.Footprint / 2f, prop.Footprint);
    }
}
