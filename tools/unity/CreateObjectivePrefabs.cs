using Game.Editor;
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
    const string GreatKeyPath = "Assets/Game/Prefabs/GreatKey.prefab";
    const string FrontDoorPath = "Assets/Game/Prefabs/FrontDoor.prefab";
    const string HouseLampPath = "Assets/Game/Prefabs/HouseLamp.prefab";
    const string HouseBoltPath = "Assets/Game/Prefabs/HouseBolt.prefab";
    const string KeyModel = "Assets/Game/Art/Models/Pickups/rusted_key.fbx";
    const string DoorModel = "Assets/Game/Art/Models/RoomParts/door.fbx";
    const string DoorFrameModel = "Assets/Game/Art/Models/RoomParts/door_frame.fbx";
    const string LanternModel = "Assets/Game/Art/Models/Props/wooden_lantern_01.fbx";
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
        BuildGreatKey();
        BuildFrontDoor();
        BuildHouseBolt();

        var lamp = new GameObject("HouseLamp");
        AddModel(lamp, LanternModel);
        AddGlow(lamp, new Color(1f, 0.7f, 0.35f), 6f, 1.8f, 0.5f).gameObject.name = "Flame";
        Save(lamp, HouseLampPath);
        AssetDatabase.SaveAssets();
        return string.Join(" ", SeanceCandlesPath, CradlePath, LeverPath, GreatKeyPath, FrontDoorPath, HouseLampPath, HouseBoltPath);
    }

    static void BuildGreatKey()
    {
        var root = new GameObject("GreatKey");
        AddModel(root, KeyModel);
        root.transform.GetChild(0).localScale *= 2.5f;
        AddGlow(root, new Color(1f, 0.8f, 0.45f), 3f, 1.2f, 0.5f);
        var box = root.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.15f, 0f);
        box.size = new Vector3(0.7f, 0.3f, 0.7f);
        root.AddComponent<GreatKeyView>();
        Save(root, GreatKeyPath);
    }

    static void BuildFrontDoor()
    {
        var root = new GameObject("FrontDoor");
        AddModel(root, DoorModel);
        AddModel(root, DoorFrameModel);
        foreach (Transform part in root.transform)
        {
            part.localScale *= 1.2f;
        }

        AddGlow(root, new Color(0.6f, 0.75f, 1f), 4f, 1.2f, 2.4f).transform.localPosition += Vector3.forward * 0.6f;
        Save(root, FrontDoorPath);
    }

    static void BuildHouseBolt()
    {
        var root = new GameObject("HouseBolt");
        var brass = AssetDatabase.LoadAssetAtPath<Material>(BrassMaterial);
        var iron = AssetDatabase.LoadAssetAtPath<Material>(IronMaterial);
        AddBlock(root.transform, PrimitiveType.Cube, iron, new Vector3(0.95f, 1.15f, 0.24f), new Vector3(0.3f, 0.42f, 0.06f));
        AddBlock(root.transform, PrimitiveType.Cube, brass, new Vector3(0.95f, 1.15f, 0.29f), new Vector3(0.52f, 0.09f, 0.07f));
        AddBlock(root.transform, PrimitiveType.Cube, iron, new Vector3(-0.95f, 1.15f, 0.26f), new Vector3(0.12f, 0.24f, 0.1f));
        AddGlow(root, new Color(1f, 0.72f, 0.4f), 3f, 1f, 1.5f).transform.localPosition += Vector3.forward * 0.8f;
        Save(root, HouseBoltPath);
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
        ArtMaterials.Remap(model);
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
