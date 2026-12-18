using System.IO;
using Game.Net;
using Game.UI;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class CreateMenuAndNetworkAssets
{
    const string UiDir = "Assets/Game/UI";
    const string SceneDir = "Assets/Game/Scenes";
    const string ResourcesDir = "Assets/Game/Resources";

    public static string Run()
    {
        Directory.CreateDirectory(SceneDir);
        Directory.CreateDirectory(ResourcesDir);
        AssetDatabase.Refresh();

        var panel = CreatePanelSettings();
        CreateNetworkRoot();
        var menu = CreateMenuScene(panel);
        var game = CreateGreyboxScene(panel);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(menu, true),
            new EditorBuildSettingsScene(game, true),
        };
        AssetDatabase.SaveAssets();
        return $"menu={menu} game={game}";
    }

    static PanelSettings CreatePanelSettings()
    {
        var path = $"{UiDir}/GamePanelSettings.asset";
        var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
        if (panel != null)
        {
            return panel;
        }

        panel = ScriptableObject.CreateInstance<PanelSettings>();
        panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>($"{UiDir}/GameTheme.tss");
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(1920, 1080);
        AssetDatabase.CreateAsset(panel, path);
        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
    }

    static void CreateNetworkRoot()
    {
        var path = $"{ResourcesDir}/{NetworkRootBootstrap.ResourcePath}.prefab";
        var go = new GameObject(NetworkRootBootstrap.ResourcePath);
        var manager = go.AddComponent<NetworkManager>();
        var transport = go.AddComponent<UnityTransport>();
        manager.NetworkConfig.NetworkTransport = transport;
        manager.NetworkConfig.EnableSceneManagement = true;
        go.AddComponent<SessionService>();
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    static string CreateMenuScene(PanelSettings panel)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera", typeof(Camera));
        camera.tag = "MainCamera";
        camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camera.GetComponent<Camera>().backgroundColor = Color.black;

        var ui = new GameObject("MainMenu", typeof(UIDocument));
        var document = ui.GetComponent<UIDocument>();
        document.panelSettings = panel;
        document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{UiDir}/MainMenu.uxml");
        ui.AddComponent<MainMenuController>();

        return Save(scene, SessionService.MenuScene);
    }

    static string CreateGreyboxScene(PanelSettings panel)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.localScale = new Vector3(3f, 1f, 1f);

        var hud = new GameObject("Hud", typeof(UIDocument));
        var document = hud.GetComponent<UIDocument>();
        document.panelSettings = panel;
        document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{UiDir}/Hud.uxml");
        hud.AddComponent<RoomCodeHud>();

        return Save(scene, SessionService.GameScene);
    }

    static string Save(Scene scene, string name)
    {
        var path = $"{SceneDir}/{name}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }
}
