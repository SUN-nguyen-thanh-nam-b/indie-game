using Game.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class CreateSealPrefab
{
    public const string SealPath = "Assets/Game/Prefabs/Seal.prefab";
    const string MaterialPath = "Assets/Game/Materials/SealMark.mat";
    const float Diameter = 4f;
    const float Lift = 0.01f;

    public static string Run()
    {
        var root = new GameObject("Seal");
        var disc = GameObject.CreatePrimitive(PrimitiveType.Quad);
        disc.name = "Disc";
        Object.DestroyImmediate(disc.GetComponent<Collider>());
        disc.transform.SetParent(root.transform, false);
        disc.transform.localScale = new Vector3(Diameter, Diameter, 1f);
        disc.transform.localPosition = Vector3.up * Lift;
        disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        var renderer = disc.GetComponent<Renderer>();
        renderer.sharedMaterial = Material(SealTexturePainter.Paint());
        renderer.shadowCastingMode = ShadowCastingMode.Off;

        var glow = new GameObject("Glow").AddComponent<Light>();
        glow.transform.SetParent(root.transform, false);
        glow.transform.localPosition = Vector3.up * 1.2f;
        glow.type = LightType.Point;
        glow.color = new Color(0.9f, 0.12f, 0.1f);
        glow.range = 6f;
        glow.intensity = 3f;

        PrefabUtility.SaveAsPrefabAsset(root, SealPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        return SealPath;
    }

    static Material Material(Texture2D circle)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, MaterialPath);
        }

        material.SetTexture("_BaseMap", circle);
        material.SetColor("_BaseColor", new Color(0.35f, 0.02f, 0.03f));
        material.SetFloat("_AlphaClip", 1f);
        material.SetFloat("_Cutoff", 0.4f);
        material.EnableKeyword("_ALPHATEST_ON");
        material.renderQueue = (int)RenderQueue.AlphaTest;
        material.SetTexture("_EmissionMap", circle);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", new Color(1.6f, 0.08f, 0.06f));
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
        EditorUtility.SetDirty(material);
        return material;
    }
}
