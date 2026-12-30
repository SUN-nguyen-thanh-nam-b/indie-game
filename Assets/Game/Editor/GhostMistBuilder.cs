using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    /// <summary>The two mists: a glowing cloud at the height of a face that a ghost sends, and a low bank that a body goes away in.</summary>
    public static class GhostMistBuilder
    {
        public const string PrefabPath = "Assets/Game/Prefabs/GhostMist.prefab";
        const string DeathPath = "Assets/Game/Prefabs/DeathMist.prefab";
        const float Spin = 0.35f;

        public static GameObject Build()
        {
            var mist = Cloud("GhostMist", 2f, 45f, new Vector2(1f, 1.5f), new Vector2(0.6f, 1.1f), new Color(0.82f, 0.9f, 1f, 0.2f));
            var shape = mist.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.45f;

            var glow = new GameObject("Glow").AddComponent<Light>();
            glow.transform.SetParent(mist.transform, false);
            glow.type = LightType.Point;
            glow.color = new Color(0.7f, 0.85f, 1f);
            glow.range = 3f;
            glow.intensity = 1.5f;
            glow.shadows = LightShadows.None;

            var view = new SerializedObject(mist.gameObject.AddComponent<GhostMist>());
            view.FindProperty("glow").objectReferenceValue = glow;
            view.ApplyModifiedPropertiesWithoutUndo();
            return Save(mist, PrefabPath);
        }

        /// <summary>Lies along its own forward and is gone by itself. Darker than a signal and without a light, or it would pass for one.</summary>
        public static GameObject BuildDeath()
        {
            var mist = Cloud("DeathMist", 1.1f, 55f, new Vector2(1.2f, 2.2f), new Vector2(0.45f, 0.9f), new Color(0.5f, 0.57f, 0.66f, 0.13f));
            var main = mist.main;
            main.stopAction = ParticleSystemStopAction.Destroy;
            var emission = mist.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 45) });
            Fade(mist, 0.12f);
            var shape = mist.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(0.5f, 0.12f, 1.6f);
            var rises = mist.velocityOverLifetime;
            rises.enabled = true;
            rises.space = ParticleSystemSimulationSpace.World;
            rises.x = rises.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);
            rises.y = new ParticleSystem.MinMaxCurve(0.02f, 0.2f);
            return Save(mist, DeathPath);
        }

        static ParticleSystem Cloud(string name, float seconds, float perSecond, Vector2 lives, Vector2 size, Color color)
        {
            var mist = new GameObject(name).AddComponent<ParticleSystem>();
            mist.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = mist.main;
            main.duration = seconds;
            main.loop = false;
            main.playOnAwake = true;
            main.maxParticles = 120;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lives.x, lives.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 0.12f);
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = mist.emission;
            emission.rateOverTime = perSecond;

            var turns = mist.rotationOverLifetime;
            turns.enabled = true;
            turns.z = new ParticleSystem.MinMaxCurve(-Spin, Spin);

            var grow = mist.sizeOverLifetime;
            grow.enabled = true;
            grow.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.4f));

            Fade(mist, 0.3f);

            var renderer = mist.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sharedMaterial = MistMaterial.Get();
            return mist;
        }

        /// <param name="thickest">The share of its life after which a wisp is thickest.</param>
        static void Fade(ParticleSystem mist, float thickest)
        {
            var fade = mist.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, thickest), new GradientAlphaKey(0f, 1f) });
            fade.color = new ParticleSystem.MinMaxGradient(gradient);
        }

        static GameObject Save(ParticleSystem mist, string path)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(mist.gameObject, path);
            Object.DestroyImmediate(mist.gameObject);
            return prefab;
        }
    }
}
