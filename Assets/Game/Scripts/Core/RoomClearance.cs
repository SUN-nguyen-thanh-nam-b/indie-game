using UnityEngine;

namespace Game.Core
{
    public static class RoomClearance
    {
        public const float CenterClearRadius = 2.5f;
        public const float DoorLaneWidth = 2.4f;
        public const float DoorLaneDepth = 3f;
        public const float WallThickness = 0.2f;
        public const float InnerHalf = HouseGrid.CellSize / 2f - WallThickness;
        const float Epsilon = 1e-3f;

        public static bool Blocks(Vector2 position, Vector2 footprint, DoorMask doors)
        {
            var min = position - footprint / 2f;
            var max = position + footprint / 2f;
            if (min.x < -InnerHalf - Epsilon || min.y < -InnerHalf - Epsilon
                || max.x > InnerHalf + Epsilon || max.y > InnerHalf + Epsilon)
            {
                return true;
            }

            var nearest = new Vector2(Mathf.Clamp(0f, min.x, max.x), Mathf.Clamp(0f, min.y, max.y));
            if (nearest.sqrMagnitude < CenterClearRadius * CenterClearRadius)
            {
                return true;
            }

            for (var side = DoorSide.North; side <= DoorSide.West; side++)
            {
                if ((doors & Doors.ToMask(side)) != 0 && Overlaps(min, max, DoorLane(side)))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool Overlaps(Vector2 minA, Vector2 maxA, Rect b) =>
            minA.x < b.xMax - Epsilon && maxA.x > b.xMin + Epsilon && minA.y < b.yMax - Epsilon && maxA.y > b.yMin + Epsilon;

        public static Rect DoorLane(DoorSide side)
        {
            var halfWidth = DoorLaneWidth / 2f;
            var deep = InnerHalf - DoorLaneDepth;
            return side switch
            {
                DoorSide.North => Rect.MinMaxRect(-halfWidth, deep, halfWidth, InnerHalf),
                DoorSide.South => Rect.MinMaxRect(-halfWidth, -InnerHalf, halfWidth, -deep),
                DoorSide.East => Rect.MinMaxRect(deep, -halfWidth, InnerHalf, halfWidth),
                _ => Rect.MinMaxRect(-InnerHalf, -halfWidth, -deep, halfWidth),
            };
        }
    }
}
