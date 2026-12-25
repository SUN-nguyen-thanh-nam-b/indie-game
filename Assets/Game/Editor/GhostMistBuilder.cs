using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    public static class GhostMistBuilder
    {
        public const string PrefabPath = "Assets/Game/Prefabs/GhostMist.prefab";
        const string MaterialPath = "Assets/Game/Materials/Dust.mat";
        const float BurstSeconds = 2f;

        public static GameObject Build()
        {
            var root = new GameObject("GhostMist");
            var mist = root.AddComponent<ParticleSystem>();
            mist.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = mist.main;
            main.duration = BurstSeconds;
            main.loop = false;
            main.playOnAwake = true;
            main.maxParticles = 80;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 1.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.25f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
            main.startColor = new Color(0.82f, 0.9f, 1f, 0.35f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = mist.emission;
            emission.rateOverTime = 30f;

            var shape = mist.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.5f;

            var grow = mist.sizeOverLifetime;
            grow.enabled = true;
            grow.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.4f));

            var fade = mist.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
            fade.color = new ParticleSystem.MinMaxGradient(gradient);

            var renderer = mist.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);

            var glow = new GameObject("Glow").AddComponent<Light>();
            glow.transform.SetParent(root.transform, false);
            glow.type = LightType.Point;
            glow.color = new Color(0.7f, 0.85f, 1f);
            glow.range = 3f;
            glow.intensity = 1.5f;
            glow.shadows = LightShadows.None;

            var view = new SerializedObject(root.AddComponent<GhostMist>());
            view.FindProperty("glow").objectReferenceValue = glow;
            view.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }
    }
}
