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

    public static string Run()
    {
        var profile = Profile();
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.035f, 0.04f, 0.055f);
        RenderSettings.reflectionIntensity = 0.15f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 6f;
        RenderSettings.fogEndDistance = 28f;
        RenderSettings.fogColor = new Color(0.015f, 0.017f, 0.022f);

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
        return $"profile={ProfilePath} scene={ScenePath}";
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
