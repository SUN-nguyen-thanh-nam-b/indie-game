using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public static class LandmarkLights
    {
        public const float Kelvin = 2000f;
        public const float Intensity = 1.5f;
        public const float Range = 5f;
        public const float MinFlicker = 0.6f;

        public static readonly IReadOnlyList<string> Rooms = new[] { "hall", "kitchen", "chapel", "library", "bedroom" };
        public static readonly IReadOnlyCollection<string> Sources = new HashSet<string> { "wooden_lantern_01", "candles", "candles_b", "candles_c", "stove", "floor_lamp" };

        public static float Flicker(float noise01) => Mathf.Lerp(MinFlicker, 1f, Mathf.Clamp01(noise01));

        public static PropPlacement? Anchor(string roomId)
        {
            var plan = RoomPlans.For(roomId);
            var main = RoomPlanWalls.Usable(plan, plan.Main.Id);
            var sources = RoomDressing.For(roomId).Where(p => Sources.Contains(p.Prop) && main.Contains(p.Position)).ToList();
            return sources.Count > 0 ? sources[0] : null;
        }
    }
}
