using System.IO;
using Game.Player;
using Game.Voice;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public static class CreatePlayerAndGreyboxRooms
{
    const string PrefabPath = "Assets/Game/Prefabs/Player.prefab";
    const string MaterialDir = "Assets/Game/Materials";
    const string ScenePath = "Assets/Game/Scenes/GreyboxHouse.unity";
    const float RoomSize = 8f;
    const float RoomHeight = 3f;
    const float Wall = 0.2f;
    const float DoorWidth = 1.2f;
    const float DoorHeight = 2.2f;
    const int SpawnCount = 5;

    public static string Run()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
        Directory.CreateDirectory(MaterialDir);
        AssetDatabase.Refresh();

        var prefab = CreatePlayerPrefab();
        RegisterNetworkPrefab(prefab);
        BuildScene(prefab);
        AssetDatabase.SaveAssets();
        return $"prefab={PrefabPath} scene={ScenePath}";
    }

    static GameObject CreatePlayerPrefab()
    {
        var root = new GameObject("Player");
        var body = root.AddComponent<CharacterController>();
        body.height = 1.8f;
        body.radius = 0.35f;
        body.center = new Vector3(0f, 0.9f, 0f);
        root.AddComponent<NetworkObject>();
        var sync = root.AddComponent<NetworkTransform>();
        sync.AuthorityMode = NetworkTransform.AuthorityModes.Owner;
        sync.SyncRotAngleX = false;
        sync.SyncRotAngleZ = false;
        sync.SyncScaleX = sync.SyncScaleY = sync.SyncScaleZ = false;

        var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "Body";
        Object.DestroyImmediate(visual.GetComponent<Collider>());
        visual.transform.SetParent(root.transform, false);
        visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        visual.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
        visual.GetComponent<Renderer>().sharedMaterial = Material("PlayerBody", new Color(0.75f, 0.25f, 0.2f));

        var eyes = new GameObject("Eyes", typeof(Camera), typeof(AudioListener));
        eyes.transform.SetParent(root.transform, false);
        eyes.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        var camera = eyes.GetComponent<Camera>();
        camera.nearClipPlane = 0.05f;
        camera.enabled = false;
        eyes.GetComponent<AudioListener>().enabled = false;

        var controller = root.AddComponent<FirstPersonController>();
        var serialized = new SerializedObject(controller);
        serialized.FindProperty("controls").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Game/Input/GameControls.inputactions");
        serialized.FindProperty("eyes").objectReferenceValue = camera;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        var voice = new SerializedObject(root.AddComponent<VoicePositionUpdater>());
        voice.FindProperty("ears").objectReferenceValue = eyes.transform;
        voice.ApplyModifiedPropertiesWithoutUndo();

        var walkie = new SerializedObject(root.AddComponent<PlayerWalkie>());
        walkie.FindProperty("controls").objectReferenceValue = serialized.FindProperty("controls").objectReferenceValue;
        walkie.ApplyModifiedPropertiesWithoutUndo();

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static void RegisterNetworkPrefab(GameObject prefab)
    {
        var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>("Assets/DefaultNetworkPrefabs.asset");
        if (!list.Contains(prefab))
        {
            list.Add(new NetworkPrefab { Prefab = prefab });
            EditorUtility.SetDirty(list);
        }
    }

    static void BuildScene(GameObject prefab)
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (var name in new[] { "Floor", "Main Camera", "Greybox", "PlayerSpawner" })
        {
            var existing = GameObject.Find(name);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }

        var greybox = new GameObject("Greybox").transform;
        var floor = Material("GreyboxFloor", new Color(0.35f, 0.33f, 0.3f));
        var wall = Material("GreyboxWall", new Color(0.7f, 0.68f, 0.62f));
        for (var i = -1; i <= 1; i++)
        {
            var x = i * RoomSize;
            Block(greybox, "Floor", new Vector3(x, -Wall / 2f, 0f), new Vector3(RoomSize, Wall, RoomSize), floor);
            Block(greybox, "WallNorth", new Vector3(x, RoomHeight / 2f, RoomSize / 2f), new Vector3(RoomSize, RoomHeight, Wall), wall);
            Block(greybox, "WallSouth", new Vector3(x, RoomHeight / 2f, -RoomSize / 2f), new Vector3(RoomSize, RoomHeight, Wall), wall);
        }

        var end = RoomSize * 1.5f;
        Block(greybox, "WallWest", new Vector3(-end, RoomHeight / 2f, 0f), new Vector3(Wall, RoomHeight, RoomSize), wall);
        Block(greybox, "WallEast", new Vector3(end, RoomHeight / 2f, 0f), new Vector3(Wall, RoomHeight, RoomSize), wall);
        DoorWall(greybox, -RoomSize / 2f, wall);
        DoorWall(greybox, RoomSize / 2f, wall);

        var spawner = new GameObject("PlayerSpawner").AddComponent<PlayerSpawner>();
        var points = new Transform[SpawnCount];
        for (var i = 0; i < SpawnCount; i++)
        {
            var angle = i * Mathf.PI * 2f / SpawnCount;
            var position = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * 2f;
            points[i] = new GameObject($"Spawn{i + 1}").transform;
            points[i].SetParent(spawner.transform, false);
            points[i].SetPositionAndRotation(position, Quaternion.LookRotation(-position));
        }

        var serialized = new SerializedObject(spawner);
        serialized.FindProperty("playerPrefab").objectReferenceValue = prefab.GetComponent<NetworkObject>();
        var array = serialized.FindProperty("spawnPoints");
        array.arraySize = SpawnCount;
        for (var i = 0; i < SpawnCount; i++)
        {
            array.GetArrayElementAtIndex(i).objectReferenceValue = points[i];
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void DoorWall(Transform parent, float x, Material material)
    {
        var side = (RoomSize - DoorWidth) / 2f;
        var offset = DoorWidth / 2f + side / 2f;
        Block(parent, "DoorWallLeft", new Vector3(x, RoomHeight / 2f, offset), new Vector3(Wall, RoomHeight, side), material);
        Block(parent, "DoorWallRight", new Vector3(x, RoomHeight / 2f, -offset), new Vector3(Wall, RoomHeight, side), material);
        var lintel = RoomHeight - DoorHeight;
        Block(parent, "DoorLintel", new Vector3(x, DoorHeight + lintel / 2f, 0f), new Vector3(Wall, lintel, DoorWidth), material);
    }

    static void Block(Transform parent, string name, Vector3 position, Vector3 size, Material material)
    {
        var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = name;
        block.transform.SetParent(parent, false);
        block.transform.localPosition = position;
        block.transform.localScale = size;
        block.GetComponent<Renderer>().sharedMaterial = material;
        block.isStatic = true;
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
        EditorUtility.SetDirty(material);
        return material;
    }
}
