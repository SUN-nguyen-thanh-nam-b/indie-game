using Game.Core;
using Game.Player;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class PlayerFlashlightBuilder
    {
        static readonly Vector3 HandOffset = new(0.18f, -0.12f, 0.1f);

        public static void Build(GameObject player, Transform eyes, Object controls)
        {
            var beam = Light("Flashlight", eyes, LightType.Spot, FlashlightRules.Range, FlashlightRules.Intensity);
            beam.transform.localPosition = HandOffset;
            beam.spotAngle = FlashlightRules.OuterAngle;
            beam.innerSpotAngle = FlashlightRules.InnerAngle;
            var aura = Light("Aura", eyes, LightType.Point, FlashlightRules.AuraRange, FlashlightRules.AuraIntensity);
            aura.enabled = false;

            var torch = new SerializedObject(player.AddComponent<PlayerFlashlight>());
            torch.FindProperty("controls").objectReferenceValue = controls;
            torch.FindProperty("beam").objectReferenceValue = beam;
            torch.FindProperty("aura").objectReferenceValue = aura;
            torch.ApplyModifiedPropertiesWithoutUndo();
            var look = new SerializedObject(player.AddComponent<PlayerLookSync>());
            look.FindProperty("eyes").objectReferenceValue = eyes;
            look.ApplyModifiedPropertiesWithoutUndo();
        }

        static Light Light(string name, Transform eyes, LightType type, float range, float intensity)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(eyes, false);
            light.type = type;
            light.range = range;
            light.intensity = intensity;
            light.useColorTemperature = true;
            light.colorTemperature = FlashlightRules.Kelvin;
            light.shadows = LightShadows.None;
            return light;
        }
    }
}
