using System;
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

        static readonly Dictionary<string, Vector3> Sizes = new()
        {
            ["bed"] = new Vector3(1.6f, 1f, 2.1f),
            ["armchair"] = new Vector3(0.8f, 0.95f, 0.8f),
            ["dining_table"] = new Vector3(2.4f, 0.76f, 1f),
            ["chair"] = new Vector3(0.45f, 0.95f, 0.45f),
            ["side_table"] = new Vector3(0.5f, 0.6f, 0.5f),
            ["floor_lamp"] = new Vector3(0.4f, 1.6f, 0.4f),
            ["table_lamp"] = new Vector3(0.25f, 0.45f, 0.25f),
            ["stove"] = new Vector3(0.8f, 0.9f, 0.65f),
            ["bathtub"] = new Vector3(1.7f, 0.6f, 0.8f),
            ["pew"] = new Vector3(2.4f, 0.95f, 0.6f),
            ["altar"] = new Vector3(1.6f, 1f, 0.7f),
            ["crib"] = new Vector3(1.3f, 1f, 0.7f),
            ["rocking_chair"] = new Vector3(0.6f, 1.05f, 0.9f),
            ["sewing_table"] = new Vector3(1f, 1.06f, 0.55f),
            ["painting_frame"] = new Vector3(1f, 0.8f, 0.05f),
            ["fireplace"] = new Vector3(1.6f, 1.3f, 0.5f),
            ["rug"] = new Vector3(3f, 0.01f, 2f),
            ["kitchen_counter"] = new Vector3(3.68f, 1.04f, 0.52f),
            ["bookshelf"] = new Vector3(5.48f, 2f, 0.5f),
        };

        public static IReadOnlyList<PropPlacement> For(string roomId) =>
            roomId != null && RoomDressingLayouts.ByRoom.TryGetValue(roomId, out var props) ? props : None;

        public static Vector3 Size(string prop) =>
            prop != null && Sizes.TryGetValue(prop, out var size) ? size : throw new ArgumentException($"Unknown prop '{prop}'", nameof(prop));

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
