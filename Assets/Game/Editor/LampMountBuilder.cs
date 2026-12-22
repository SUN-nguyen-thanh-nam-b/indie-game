using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Editor
{
    public static class LampMountBuilder
    {
        public const float MinLitArea = 4f;
        const float LampDrop = 0.75f;
        const float RampLampDrop = 0.4f;

        public static void Build(Transform root, RoomPlan plan, bool ramp)
        {
            var height = HouseGrid.RoomHeight - (ramp ? RampLampDrop : LampDrop);
            foreach (var area in plan.Areas.OrderBy(a => a.Id == plan.Main.Id ? 0 : 1))
            {
                var usable = RoomPlanWalls.Usable(plan, area.Id);
                if (usable.width * usable.height < MinLitArea)
                {
                    continue;
                }

                var mount = new GameObject($"LampMount_{area.Id}").transform;
                mount.SetParent(root, false);
                mount.localPosition = new Vector3(usable.center.x, height, usable.center.y);
            }
        }
    }
}
