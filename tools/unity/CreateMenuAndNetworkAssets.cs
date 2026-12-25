using System.IO;
using Game.Net;
using Game.UI;
using Game.Voice;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class CreateMenuAndNetworkAssets
{
    const string UiDir = "Assets/Game/UI";
    const string SceneDir = "Assets/Game/Scenes";
    const string ResourcesDir = "Assets/Game/Resources";
    const string VoiceSettingsPath = "Assets/Game/Settings/VoiceSettings.asset";

    public static string Run()
    {
        Directory.CreateDirectory(SceneDir);
        Directory.CreateDirectory(ResourcesDir);
        Directory.CreateDirectory(Path.GetDirectoryName(VoiceSettingsPath));
        AssetDatabase.Refresh();

        CreatePanelSettings();
        CreateNetworkRoot();
        var menu = CreateMenuScene();
        var game = CreateGreyboxScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(menu, true),
            new EditorBuildSettingsScene(game, true),
        };
        AssetDatabase.SaveAssets();
        return $"menu={menu} game={game}";
    }

    static string PanelPath => $"{UiDir}/GamePanelSettings.asset";

    static PanelSettings LoadPanel() => AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);

    static void CreatePanelSettings()
    {
        var path = PanelPath;
        if (LoadPanel() != null)
        {
            return;
        }

        var panel = ScriptableObject.CreateInstance<PanelSettings>();
        panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>($"{UiDir}/GameTheme.tss");
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(1920, 1080);
        AssetDatabase.CreateAsset(panel, path);
        AssetDatabase.SaveAssets();
    }

    static void CreateNetworkRoot()
    {
        var path = $"{ResourcesDir}/{NetworkRootBootstrap.ResourcePath}.prefab";
        var go = new GameObject(NetworkRootBootstrap.ResourcePath);
        var manager = go.AddComponent<NetworkManager>();
        var transport = go.AddComponent<UnityTransport>();
        manager.NetworkConfig ??= new NetworkConfig();
        var prefabLists = manager.NetworkConfig.Prefabs.NetworkPrefabsLists;
        var defaultPrefabs = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>("Assets/DefaultNetworkPrefabs.asset");
        if (defaultPrefabs != null && !prefabLists.Contains(defaultPrefabs))
        {
            prefabLists.Add(defaultPrefabs);
        }

        manager.NetworkConfig.NetworkTransport = transport;
        manager.NetworkConfig.EnableSceneManagement = true;
        go.AddComponent<SessionService>();
        var voice = new SerializedObject(go.AddComponent<VoiceService>());
        voice.FindProperty("settings").objectReferenceValue = LoadOrCreateVoiceSettings();
        voice.ApplyModifiedPropertiesWithoutUndo();
        PlayerSettings.macOS.microphoneUsageDescription = "Voice chat with the other players.";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    static VoiceSettings LoadOrCreateVoiceSettings()
    {
        var settings = AssetDatabase.LoadAssetAtPath<VoiceSettings>(VoiceSettingsPath);
        if (settings != null)
        {
            return settings;
        }

        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<VoiceSettings>(), VoiceSettingsPath);
        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<VoiceSettings>(VoiceSettingsPath);
    }

    static string CreateMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera", typeof(Camera));
        camera.tag = "MainCamera";
        camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camera.GetComponent<Camera>().backgroundColor = Color.black;

        var ui = new GameObject("MainMenu", typeof(UIDocument));
        var document = ui.GetComponent<UIDocument>();
        document.panelSettings = LoadPanel();
        document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{UiDir}/MainMenu.uxml");
        ui.AddComponent<MainMenuController>();

        return Save(scene, SessionService.MenuScene);
    }

    static string CreateGreyboxScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var hud = new GameObject("Hud", typeof(UIDocument));
        var document = hud.GetComponent<UIDocument>();
        document.panelSettings = LoadPanel();
        document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{UiDir}/Hud.uxml");
        hud.AddComponent<RoomCodeHud>();
        hud.AddComponent<VoiceStatusHud>();
        hud.AddComponent<WalkieHud>();
        hud.AddComponent<FlashlightHud>();
        hud.AddComponent<InteractPromptHud>();
        hud.AddComponent<OmenCountHud>();
        hud.AddComponent<BagHud>();
        hud.AddComponent<SwapPanelHud>();
        hud.AddComponent<TraitsHud>();
        hud.AddComponent<HitPopupHud>();
        hud.AddComponent<PsychicHud>();
        hud.AddComponent<CardPanelHud>();
        hud.AddComponent<HauntHud>();
        hud.AddComponent<HitVignetteHud>();
        hud.AddComponent<BossHealthHud>();
        hud.AddComponent<HauntStatusHud>();
        hud.AddComponent<HauntResultHud>();
        hud.AddComponent<SealHud>();
        hud.AddComponent<ReturnWaitHud>();
        hud.AddComponent<HauntAnnouncementHud>();
        hud.AddComponent<CandleRelightHud>();
        hud.AddComponent<StaminaHud>();
        hud.AddComponent<GhostSignalHud>();
        var summon = new SerializedObject(hud.AddComponent<LeverSummonHud>());
        summon.FindProperty("controls").objectReferenceValue = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Game/Input/GameControls.inputactions");
        summon.ApplyModifiedPropertiesWithoutUndo();

        return Save(scene, SessionService.GameScene);
    }

    static string Save(Scene scene, string name)
    {
        var path = $"{SceneDir}/{name}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }
}
