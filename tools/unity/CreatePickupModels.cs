using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Exploration;
using UnityEditor;
using UnityEngine;

public static class CreatePickupModels
{
    const string ModelDir = "Assets/Game/Art/Models/Pickups";
    const string PrefabDir = "Assets/Game/Prefabs/Pickups";
    const string CatalogPath = PrefabDir + "/PickupModelCatalog.asset";
    const float GlowRange = 0.8f;
    const float GlowHeight = 0.25f;

    static readonly Color ItemGlow = new(1f, 0.78f, 0.45f);
    static readonly Color OmenGlow = new(0.62f, 0.3f, 1f);

    public static string Run()
    {
        Directory.CreateDirectory(PrefabDir);
        AssetDatabase.Refresh();
        var cards = CardLibrary.All.Where(card => card.Kind != CardKind.Event).GroupBy(card => card.Id).Select(g => g.First());
        var entries = new List<(string id, GameObject prefab)>();
        foreach (var card in cards)
        {
            entries.Add((card.Id, SavePrefab(card.Id, card.Kind == CardKind.Omen)));
        }
        SaveCatalog(entries);
        AssetDatabase.SaveAssets();
        return $"models={entries.Count} catalog={CatalogPath}";
    }

    static GameObject SavePrefab(string cardId, bool omen)
    {
        var modelPath = $"{ModelDir}/{cardId}.fbx";
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (model == null)
        {
            throw new FileNotFoundException($"{modelPath} missing; run tools/blender/build_pickups.py");
        }

        var root = new GameObject(cardId);
        var visual = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
        ArtMaterials.Remap(visual);
        foreach (var collider in root.GetComponentsInChildren<Collider>())
        {
            Object.DestroyImmediate(collider);
        }
        foreach (var renderer in root.GetComponentsInChildren<Renderer>())
        {
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        var light = new GameObject("Glow").AddComponent<Light>();
        light.transform.SetParent(root.transform, false);
        light.transform.localPosition = new Vector3(0f, GlowHeight, 0f);
        light.type = LightType.Point;
        light.color = omen ? OmenGlow : ItemGlow;
        light.range = GlowRange;
        light.intensity = omen ? 0.35f : 0.2f;
        light.shadows = LightShadows.None;

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabDir}/{cardId}.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    static void SaveCatalog(List<(string id, GameObject prefab)> entries)
    {
        var catalog = AssetDatabase.LoadAssetAtPath<PickupModelCatalog>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<PickupModelCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }
        var serialized = new SerializedObject(catalog);
        var list = serialized.FindProperty("entries");
        list.arraySize = entries.Count;
        for (var i = 0; i < entries.Count; i++)
        {
            var element = list.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("CardId").stringValue = entries[i].id;
            element.FindPropertyRelative("Prefab").objectReferenceValue = entries[i].prefab;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(catalog);
    }
}
