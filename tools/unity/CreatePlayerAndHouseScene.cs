using System.IO;
using Game.Editor;
using Game.Exploration;
using Game.Haunt;
using Game.House;
using Game.Player;
using Game.UI;
using Game.Voice;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public static class CreatePlayerAndHouseScene
{
    const string PrefabPath = "Assets/Game/Prefabs/Player.prefab";
    const string MaterialDir = "Assets/Game/Materials";
    const string ScenePath = "Assets/Game/Scenes/GreyboxHouse.unity";
    const string CatalogPath = "Assets/Game/House/RoomCatalog.asset";
    const string ShadePath = "Assets/Game/Prefabs/Shade.prefab";
    const string BossPath = "Assets/Game/Prefabs/Boss.prefab";
    const string LeverPath = "Assets/Game/Prefabs/Lever.prefab";
    const string SealPath = "Assets/Game/Prefabs/Seal.prefab";
    const string SeanceCandlesPath = "Assets/Game/Prefabs/SeanceCandles.prefab";
    const string CradlePath = "Assets/Game/Prefabs/Cradle.prefab";
    const int SpawnCount = 5;

    public static string Run()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
        Directory.CreateDirectory(MaterialDir);
        AssetDatabase.Refresh();

        var prefab = CreatePlayerPrefab();
        NetworkPrefabRegistry.Register(prefab);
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

        SurvivorAssets.ImportModel();
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(SurvivorAssets.ModelPath));
        model.name = "Body";
        model.transform.SetParent(root.transform, false);
        if (!model.TryGetComponent(out Animator animator))
        {
            animator = model.AddComponent<Animator>();
        }

        animator.runtimeAnimatorController = SurvivorAssets.Controller();
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var skin = model.GetComponentInChildren<SkinnedMeshRenderer>();
        var normal = Material("PlayerBody");
        var traitor = Material("TraitorBody");
        var ghost = Material("GhostBody");
        SurvivorAssets.Dress(normal, traitor, ghost);
        skin.sharedMaterial = normal;

        var eyes = new GameObject("Eyes", typeof(Camera), typeof(AudioListener));
        eyes.transform.SetParent(root.transform, false);
        eyes.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        var camera = eyes.GetComponent<Camera>();
        camera.nearClipPlane = 0.05f;
        camera.enabled = false;
        camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        eyes.GetComponent<AudioListener>().enabled = false;

        root.AddComponent<PlayerBag>();
        root.AddComponent<PlayerRelocator>();
        root.AddComponent<PlayerStamina>();
        root.AddComponent<PlayerTraits>();
        var life = new SerializedObject(root.AddComponent<PlayerLife>());
        life.FindProperty("body").objectReferenceValue = skin;
        life.FindProperty("traitorMaterial").objectReferenceValue = traitor;
        life.FindProperty("ghostMaterial").objectReferenceValue = ghost;
        life.ApplyModifiedPropertiesWithoutUndo();
        var animation = new SerializedObject(root.AddComponent<PlayerAnimation>());
        animation.FindProperty("animator").objectReferenceValue = animator;
        animation.ApplyModifiedPropertiesWithoutUndo();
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

        var combat = new SerializedObject(root.AddComponent<PlayerCombat>());
        combat.FindProperty("controls").objectReferenceValue = serialized.FindProperty("controls").objectReferenceValue;
        combat.ApplyModifiedPropertiesWithoutUndo();
        var flash = new SerializedObject(root.AddComponent<HitFlash>());
        flash.FindProperty("body").objectReferenceValue = skin;
        flash.ApplyModifiedPropertiesWithoutUndo();
        root.AddComponent<HitPopup>();
        PsychicBoltBuilder.AddCaster(root);
        var psychic = new SerializedObject(root.AddComponent<PlayerPsychic>());
        psychic.FindProperty("controls").objectReferenceValue = serialized.FindProperty("controls").objectReferenceValue;
        psychic.FindProperty("eyes").objectReferenceValue = eyes.transform;
        psychic.ApplyModifiedPropertiesWithoutUndo();

        var doors = new SerializedObject(root.AddComponent<PlayerInteractor>());
        doors.FindProperty("controls").objectReferenceValue = serialized.FindProperty("controls").objectReferenceValue;
        doors.FindProperty("eyes").objectReferenceValue = eyes.transform;
        doors.ApplyModifiedPropertiesWithoutUndo();

        PlayerFlashlightBuilder.Build(root, eyes.transform, serialized.FindProperty("controls").objectReferenceValue);
        var signal = new SerializedObject(root.AddComponent<GhostSignal>());
        signal.FindProperty("controls").objectReferenceValue = serialized.FindProperty("controls").objectReferenceValue;
        signal.FindProperty("mistPrefab").objectReferenceValue = GhostMistBuilder.Build();
        signal.ApplyModifiedPropertiesWithoutUndo();

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static void BuildScene(GameObject prefab)
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (var name in new[] { "Floor", "Main Camera", "Greybox", "House", "PlayerSpawner" })
        {
            var existing = GameObject.Find(name);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }

        var house = new GameObject("House", typeof(NetworkObject), typeof(HouseNetwork), typeof(ExplorationNetwork), typeof(HauntNetwork), typeof(HouseView), typeof(HouseNavMesh));
        var network = new SerializedObject(house.GetComponent<HouseNetwork>());
        network.FindProperty("catalog").objectReferenceValue = AssetDatabase.LoadAssetAtPath<RoomCatalog>(CatalogPath);
        network.ApplyModifiedPropertiesWithoutUndo();
        var monsters = new SerializedObject(house.AddComponent<MonsterSpawner>());
        monsters.FindProperty("shadePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Monster>(ShadePath);
        monsters.FindProperty("bossPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Monster>(BossPath);
        monsters.ApplyModifiedPropertiesWithoutUndo();
        house.AddComponent<WallsHungerScenario>();
        var rite = house.AddComponent<MidnightRiteScenario>();
        var seals = new SerializedObject(house.AddComponent<SealView>());
        seals.FindProperty("source").objectReferenceValue = rite;
        seals.FindProperty("sealPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(SealPath);
        seals.ApplyModifiedPropertiesWithoutUndo();
        var seance = house.AddComponent<LastSeanceScenario>();
        var candles = new SerializedObject(house.AddComponent<SealView>());
        candles.FindProperty("source").objectReferenceValue = seance;
        candles.FindProperty("sealPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(SeanceCandlesPath);
        candles.ApplyModifiedPropertiesWithoutUndo();
        house.AddComponent<HauntAnnouncer>();
        house.AddComponent<NannysLullabyScenario>();
        var cradles = new SerializedObject(house.AddComponent<CradleView>());
        cradles.FindProperty("cradlePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(CradlePath);
        cradles.ApplyModifiedPropertiesWithoutUndo();
        var count = house.AddComponent<CountInTheDarkScenario>();
        var gears = new SerializedObject(house.AddComponent<SealView>());
        gears.FindProperty("source").objectReferenceValue = count;
        gears.FindProperty("sealPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(SealPath);
        gears.ApplyModifiedPropertiesWithoutUndo();
        var echo = house.AddComponent<EchoInTheWireScenario>();
        var bells = new SerializedObject(house.AddComponent<SealView>());
        bells.FindProperty("source").objectReferenceValue = echo;
        bells.FindProperty("sealPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(SealPath);
        bells.ApplyModifiedPropertiesWithoutUndo();
        var frequency = new SerializedObject(house.AddComponent<FalseFrequencyScenario>());
        frequency.FindProperty("leverPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<LeverView>(LeverPath);
        frequency.ApplyModifiedPropertiesWithoutUndo();
        house.AddComponent<PortraitGazeScenario>();
        house.AddComponent<ShepherdOfShadesScenario>();
        house.AddComponent<CaughtInTheBeamScenario>();
        var sight = new SerializedObject(house.AddComponent<TraitorSightView>());
        sight.FindProperty("sightMaterial").objectReferenceValue = TraitorSightBuilder.SightMaterial();
        sight.ApplyModifiedPropertiesWithoutUndo();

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

    static Material Material(string name)
    {
        var path = $"{MaterialDir}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }

        return material;
    }
}
