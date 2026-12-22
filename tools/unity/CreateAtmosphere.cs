using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class CreateAtmosphere
{
    const string ScenePath = "Assets/Game/Scenes/GreyboxHouse.unity";
    const string ProfilePath = "Assets/Game/Art/HouseVolume.asset";
    const string VolumeName = "Atmosphere";
    const string PlayerPath = "Assets/Game/Prefabs/Player.prefab";
    const float FogEnd = 18f;
    const float ViewDistance = 20f;
    static readonly Color FogColour = new(0.015f, 0.017f, 0.022f);

    public static string Run()
    {
        var profile = Profile();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.006f, 0.007f, 0.01f);
        RenderSettings.reflectionIntensity = 0.15f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 3f;
        RenderSettings.fogEndDistance = FogEnd;
        RenderSettings.fogColor = FogColour;

        var sun = GameObject.Find("Directional Light");
        if (sun != null)
        {
            sun.SetActive(false);
        }

        var existing = GameObject.Find(VolumeName);
        var volume = existing != null ? existing.GetComponent<Volume>() : new GameObject(VolumeName).AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        PlayerView();
        return $"profile={ProfilePath} scene={ScenePath} view={ViewDistance}";
    }

    static void PlayerView()
    {
        var root = PrefabUtility.LoadPrefabContents(PlayerPath);
        var camera = root.GetComponentInChildren<Camera>(true);
        camera.farClipPlane = ViewDistance;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = FogColour;
        PrefabUtility.SaveAsPrefabAsset(root, PlayerPath);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static VolumeProfile Profile()
    {
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, ProfilePath);
        }

        var vignette = Component<Vignette>(profile);
        vignette.intensity.Override(0.35f);
        vignette.smoothness.Override(0.45f);
        var grain = Component<FilmGrain>(profile);
        grain.intensity.Override(0.25f);
        var colour = Component<ColorAdjustments>(profile);
        colour.saturation.Override(-20f);
        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        return profile;
    }

    static T Component<T>(VolumeProfile profile) where T : VolumeComponent
    {
        if (profile.TryGet(out T found))
        {
            return found;
        }

        var added = profile.Add<T>();
        added.name = typeof(T).Name;
        AssetDatabase.AddObjectToAsset(added, profile);
        return added;
    }
}
