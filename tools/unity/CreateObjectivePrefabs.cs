using Game.Haunt;
using UnityEditor;
using UnityEngine;

public static class CreateObjectivePrefabs
{
    const string CandlesModel = "Assets/Game/Art/Models/Props/candles.fbx";
    const string SeanceCandlesPath = "Assets/Game/Prefabs/SeanceCandles.prefab";
    const string CribModel = "Assets/Game/Art/Models/Props/crib.fbx";
    const string CradlePath = "Assets/Game/Prefabs/Cradle.prefab";
    const string LeverPath = "Assets/Game/Prefabs/Lever.prefab";
    const string BrassMaterial = "Assets/Game/Art/Materials/brass.mat";
    const string IronMaterial = "Assets/Game/Art/Materials/metal_old.mat";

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
        BuildLever();
        AssetDatabase.SaveAssets();
        return SeanceCandlesPath + " " + CradlePath + " " + LeverPath;
    }

    static void BuildLever()
    {
        var root = new GameObject("Lever");
        var brass = AssetDatabase.LoadAssetAtPath<Material>(BrassMaterial);
        var iron = AssetDatabase.LoadAssetAtPath<Material>(IronMaterial);
        AddBlock(root.transform, PrimitiveType.Cube, iron, new Vector3(0f, 0.45f, 0f), new Vector3(0.4f, 0.9f, 0.3f));
        AddBlock(root.transform, PrimitiveType.Cube, brass, new Vector3(0f, 0.92f, 0f), new Vector3(0.46f, 0.06f, 0.36f));
        var handle = new GameObject("Handle").transform;
        handle.SetParent(root.transform, false);
        handle.localPosition = new Vector3(0f, 0.95f, 0f);
        AddBlock(handle, PrimitiveType.Cylinder, brass, new Vector3(0f, 0.3f, 0f), new Vector3(0.05f, 0.3f, 0.05f));
        AddBlock(handle, PrimitiveType.Sphere, brass, new Vector3(0f, 0.62f, 0f), Vector3.one * 0.12f);
        var glow = AddGlow(root, new Color(0.55f, 0.75f, 1f), 3f, 1.2f, 1.2f);
        glow.gameObject.name = "GhostGlow";
        glow.gameObject.SetActive(false);
        var box = root.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.8f, 0f);
        box.size = new Vector3(0.5f, 1.6f, 0.5f);
        var view = new SerializedObject(root.AddComponent<LeverView>());
        view.FindProperty("handle").objectReferenceValue = handle;
        view.FindProperty("ghostGlow").objectReferenceValue = glow.gameObject;
        view.ApplyModifiedPropertiesWithoutUndo();
        Save(root, LeverPath);
    }

    static void AddBlock(Transform parent, PrimitiveType shape, Material material, Vector3 position, Vector3 scale)
    {
        var block = GameObject.CreatePrimitive(shape);
        Object.DestroyImmediate(block.GetComponent<Collider>());
        block.transform.SetParent(parent, false);
        block.transform.localPosition = position;
        block.transform.localScale = scale;
        block.GetComponent<MeshRenderer>().sharedMaterial = material;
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
