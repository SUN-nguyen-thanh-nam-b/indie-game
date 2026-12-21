using Game.Core;
using UnityEngine;

namespace Game.Editor
{
    public static class InteriorWallBuilder
    {
        public static void Build(Transform root, RoomPlan plan, float height, Material wall)
        {
            const float thick = RoomPlanWalls.Thickness;
            var runs = RoomPlanWalls.Interior(plan);
            for (var i = 0; i < runs.Count; i++)
            {
                var middle = (runs[i].From + runs[i].To) / 2f;
                var length = (runs[i].To - runs[i].From).magnitude;
                var alongX = Mathf.Abs(runs[i].To.y - runs[i].From.y) < 1e-3f;
                var size = alongX ? new Vector3(length, height, thick) : new Vector3(thick, height, length);
                GreyboxRoomBuilder.Block(root, $"InteriorWall{i}", new Vector3(middle.x, height / 2f, middle.y), size, wall);
            }

            var lintel = height - HouseGrid.DoorHeight;
            var doorways = RoomPlanWalls.Doorways(plan);
            for (var i = 0; i < doorways.Count; i++)
            {
                var center = doorways[i].Center;
                var size = doorways[i].AlongX
                    ? new Vector3(HouseGrid.DoorWidth, lintel, thick)
                    : new Vector3(thick, lintel, HouseGrid.DoorWidth);
                GreyboxRoomBuilder.Block(root, $"InteriorLintel{i}", new Vector3(center.x, HouseGrid.DoorHeight + lintel / 2f, center.y), size, wall);
            }
        }
    }
}
