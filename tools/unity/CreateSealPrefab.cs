using UnityEditor;
using UnityEngine;

public static class CreateSealPrefab
{
    public const string SealPath = "Assets/Game/Prefabs/Seal.prefab";
    const string MaterialPath = "Assets/Game/Materials/SealMark.mat";
    const float Diameter = 4f;
    const float Thickness = 0.02f;

    public static string Run()
    {
        var root = new GameObject("Seal");
        var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = "Disc";
        Object.DestroyImmediate(disc.GetComponent<Collider>());
        disc.transform.SetParent(root.transform, false);
        disc.transform.localScale = new Vector3(Diameter, Thickness / 2f, Diameter);
        disc.transform.localPosition = Vector3.up * (Thickness / 2f);
        disc.GetComponent<Renderer>().sharedMaterial = Material();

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

    static Material Material()
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, MaterialPath);
        }

        var color = new Color(0.35f, 0.02f, 0.03f);
        material.SetColor("_BaseColor", color);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * 0.6f);
        EditorUtility.SetDirty(material);
        return material;
    }
}
