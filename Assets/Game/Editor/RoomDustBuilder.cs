using System.IO;
using Game.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Editor
{
    public static class RoomDustBuilder
    {
        const string MaterialPath = "Assets/Game/Materials/Dust.mat";
        const string MotePath = "Assets/Game/Art/Textures/dust/dust_mote.png";
        const int MoteSize = 64;
        const float CloudWidth = 5f;
        const float CloudHeight = 3f;
        const float CloudFloor = 0.2f;
        const int MaxParticles = 60;

        public static void Build(Transform root, RoomPlan plan)
        {
            var usable = RoomPlanWalls.Usable(plan, plan.Main.Id);
            var dust = new GameObject("Dust").AddComponent<ParticleSystem>();
            dust.transform.SetParent(root, false);
            dust.transform.localPosition = new Vector3(usable.center.x, CloudFloor + CloudHeight / 2f, usable.center.y);
            dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = dust.main;
            main.loop = true;
            main.prewarm = true;
            main.maxParticles = MaxParticles;
            main.startLifetime = new ParticleSystem.MinMaxCurve(8f, 14f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.01f, 0.04f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.06f);
            main.startColor = new Color(0.85f, 0.78f, 0.65f, 0.5f);
            main.gravityModifier = 0.002f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.playOnAwake = true;

            var emission = dust.emission;
            emission.rateOverTime = MaxParticles / 11f;

            var shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(Mathf.Min(CloudWidth, usable.width), CloudHeight, Mathf.Min(CloudWidth, usable.height));

            var noise = dust.noise;
            noise.enabled = true;
            noise.strength = 0.04f;
            noise.frequency = 0.3f;
            noise.scrollSpeed = 0.05f;

            var fade = dust.colorOverLifetime;
            fade.enabled = true;
            fade.color = new ParticleSystem.MinMaxGradient(Fade());

            var collision = dust.collision;
            collision.enabled = false;

            var renderer = dust.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.sharedMaterial = DustMaterial();
        }

        static Gradient Fade()
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
            return gradient;
        }

        static Material DustMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.SetTexture("_BaseMap", Mote());
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(material);
            return material;
        }

        static Texture2D Mote()
        {
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(MotePath);
            if (existing != null)
            {
                return existing;
            }

            var texture = new Texture2D(MoteSize, MoteSize, TextureFormat.RGBA32, false);
            var half = MoteSize / 2f;
            for (var y = 0; y < MoteSize; y++)
            {
                for (var x = 0; x < MoteSize; x++)
                {
                    var distance = new Vector2(x + 0.5f - half, y + 0.5f - half).magnitude / half;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0f, 1f, distance)));
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(MotePath));
            File.WriteAllBytes(MotePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(MotePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(MotePath);
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(MotePath);
        }
    }
}
