using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Makes both renderers draw the "GhostDepth" pass of the Game/Ghost shader before anything see-through, so that a
// ghost shows only its outside and not the clothes underneath. Safe to run again.
public static class AddGhostDepthFeature
{
    const string Name = "GhostDepth";

    public static string Run()
    {
        var paths = new[] { "Assets/Settings/PC_Renderer.asset", "Assets/Settings/Mobile_Renderer.asset" };
        var added = paths.Count(Add);
        AssetDatabase.SaveAssets();
        return $"{added} added";
    }

    static bool Add(string path)
    {
        var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
        if (data.rendererFeatures.Any(existing => existing != null && existing.name == Name))
        {
            return false;
        }

        var feature = ScriptableObject.CreateInstance<RenderObjects>();
        feature.name = Name;
        feature.settings.passTag = Name;
        feature.settings.Event = RenderPassEvent.BeforeRenderingTransparents;
        feature.settings.overrideMode = RenderObjects.RenderObjectsSettings.OverrideMaterialMode.None;
        feature.settings.filterSettings.RenderQueueType = RenderQueueType.Transparent;
        feature.settings.filterSettings.LayerMask = ~0;
        feature.settings.filterSettings.PassNames = new[] { Name };
        AssetDatabase.AddObjectToAsset(feature, data);
        AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long id);

        var serialized = new SerializedObject(data);
        Append(serialized.FindProperty("m_RendererFeatures")).objectReferenceValue = feature;
        Append(serialized.FindProperty("m_RendererFeatureMap")).longValue = id;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(data);
        return true;
    }

    static SerializedProperty Append(SerializedProperty list)
    {
        list.arraySize++;
        return list.GetArrayElementAtIndex(list.arraySize - 1);
    }
}
