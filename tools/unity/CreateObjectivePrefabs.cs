using UnityEditor;
using UnityEngine;

public static class CreateObjectivePrefabs
{
    const string CandlesModel = "Assets/Game/Art/Models/Props/candles.fbx";
    const string SeanceCandlesPath = "Assets/Game/Prefabs/SeanceCandles.prefab";
    const string CribModel = "Assets/Game/Art/Models/Props/crib.fbx";
    const string CradlePath = "Assets/Game/Prefabs/Cradle.prefab";

    public static string Run()
    {
        var root = new GameObject("SeanceCandles");
        AddModel(root, CandlesModel);
        AddGlow(root, new Color(1f, 0.62f, 0.3f), 4f, 1.5f, 0.6f);
        Save(root, SeanceCandlesPath);

        var cradle = new GameObject("Cradle");
        AddModel(cradle, CribModel);
        var glow = AddGlow(cradle, new Color(0.45f, 0.6f, 1f), 3f, 1.2f, 1f);
        glow.gameObject.name = "SleepGlow";
        glow.gameObject.SetActive(false);
        Save(cradle, CradlePath);
        AssetDatabase.SaveAssets();
        return SeanceCandlesPath + " " + CradlePath;
    }

    static void Save(GameObject root, string path)
    {
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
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

    static Light AddGlow(GameObject root, Color color, float range, float intensity, float height)
    {
        var glow = new GameObject("Glow").AddComponent<Light>();
        glow.transform.SetParent(root.transform, false);
        glow.transform.localPosition = Vector3.up * height;
        glow.type = LightType.Point;
        glow.color = color;
        glow.range = range;
        glow.intensity = intensity;
        return glow;
    }
}
