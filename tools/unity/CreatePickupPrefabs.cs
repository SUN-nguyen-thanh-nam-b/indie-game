using Game.Exploration;
using UnityEditor;
using UnityEngine;

public static class CreatePickupPrefabs
{
    public const string ItemPath = "Assets/Game/Prefabs/PickupItem.prefab";
    public const string OmenPath = "Assets/Game/Prefabs/PickupOmen.prefab";
    const string MaterialDir = "Assets/Game/Materials";

    static readonly Color ItemColor = new(0.95f, 0.78f, 0.2f);
    static readonly Color OmenColor = new(0.6f, 0.25f, 0.85f);

    public static string Run()
    {
        Save(ItemPath, PrimitiveType.Cube, 0.3f, 0.15f, Material("PickupItem", ItemColor), withLight: false);
        Save(OmenPath, PrimitiveType.Sphere, 0.35f, 0.6f, Material("PickupOmen", OmenColor), withLight: true);
        AssetDatabase.SaveAssets();
        return $"item={ItemPath} omen={OmenPath}";
    }

    static void Save(string path, PrimitiveType shape, float size, float height, Material material, bool withLight)
    {
        var root = new GameObject("Pickup");
        root.AddComponent<PickupView>();
        var body = GameObject.CreatePrimitive(shape);
        body.name = "Body";
        body.transform.SetParent(root.transform, false);
        body.transform.localPosition = Vector3.up * height;
        body.transform.localScale = Vector3.one * size;
        body.GetComponent<Renderer>().sharedMaterial = material;
        if (withLight)
        {
            var light = new GameObject("Glow").AddComponent<Light>();
            light.transform.SetParent(body.transform, false);
            light.type = LightType.Point;
            light.color = OmenColor;
            light.range = 4f;
            light.intensity = 2f;
        }

        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
    }

    static Material Material(string name, Color color)
    {
        var path = $"{MaterialDir}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_BaseColor", color);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * 0.4f);
        EditorUtility.SetDirty(material);
        return material;
    }
}
