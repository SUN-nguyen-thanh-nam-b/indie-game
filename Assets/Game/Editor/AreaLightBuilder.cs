using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Editor
{
    public static class AreaLightBuilder
    {
        public const float MinLitArea = 4f;
        const float LampDrop = 0.75f;
        const float RampLampDrop = 0.4f;
        const float WarmKelvin = 2700f;
        const float MainIntensity = 6f;
        const float MainRange = 10f;
        const float SideIntensity = 2.5f;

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

                var main = area.Id == plan.Main.Id;
                var light = new GameObject($"Light_{area.Id}").AddComponent<Light>();
                light.transform.SetParent(root, false);
                light.transform.localPosition = new Vector3(usable.center.x, height, usable.center.y);
                light.type = LightType.Point;
                light.intensity = main ? MainIntensity : SideIntensity;
                light.range = main ? MainRange : Mathf.Max(usable.width, usable.height) + 1f;
                light.shadows = main ? LightShadows.Soft : LightShadows.None;
                light.useColorTemperature = true;
                light.colorTemperature = WarmKelvin;
            }
        }
    }
}
