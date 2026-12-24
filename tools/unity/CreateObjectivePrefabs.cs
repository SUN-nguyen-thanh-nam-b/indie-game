using UnityEditor;
using UnityEngine;

public static class CreateObjectivePrefabs
{
    const string CandlesModel = "Assets/Game/Art/Models/Props/candles.fbx";
    const string SeanceCandlesPath = "Assets/Game/Prefabs/SeanceCandles.prefab";

    public static string Run()
    {
        var root = new GameObject("SeanceCandles");
        AddModel(root, CandlesModel);
        AddGlow(root, new Color(1f, 0.62f, 0.3f), 4f, 1.5f, 0.6f);
        PrefabUtility.SaveAsPrefabAsset(root, SeanceCandlesPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        return SeanceCandlesPath;
    }

    static void AddModel(GameObject root, string path)
    {
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        model.transform.SetParent(root.transform, false);
        foreach (var collider in model.GetComponentsInChildren<Collider>())
        {
            Object.DestroyImmediate(collider);
        }
    }

    static void AddGlow(GameObject root, Color color, float range, float intensity, float height)
    {
        var glow = new GameObject("Glow").AddComponent<Light>();
        glow.transform.SetParent(root.transform, false);
        glow.transform.localPosition = Vector3.up * height;
        glow.type = LightType.Point;
        glow.color = color;
        glow.range = range;
        glow.intensity = intensity;
    }
}
