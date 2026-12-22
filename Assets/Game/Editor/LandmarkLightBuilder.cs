using System;
using System.Linq;
using Game.Core;
using Game.House;
using UnityEngine;

namespace Game.Editor
{
    public static class LandmarkLightBuilder
    {
        const float FlameHeight = 0.75f;

        public static void Build(Transform root, string roomId)
        {
            if (!LandmarkLights.Rooms.Contains(roomId))
            {
                return;
            }

            var anchor = LandmarkLights.Anchor(roomId) ?? throw new InvalidOperationException($"{roomId}: no lantern or candle in the main area");
            var light = new GameObject("LandmarkLight").AddComponent<Light>();
            light.transform.SetParent(root, false);
            var top = RoomDressing.Size(anchor.Prop).y;
            light.transform.localPosition = new Vector3(anchor.Position.x, anchor.Elevation + top * FlameHeight, anchor.Position.y);
            light.type = LightType.Point;
            light.useColorTemperature = true;
            light.colorTemperature = LandmarkLights.Kelvin;
            light.intensity = LandmarkLights.Intensity;
            light.range = LandmarkLights.Range;
            light.shadows = LightShadows.None;
            light.gameObject.AddComponent<LightFlicker>();
        }
    }
}
