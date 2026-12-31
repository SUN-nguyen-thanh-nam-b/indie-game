using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Haunt;
using Game.Player;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public static class CreateMonsterPrefabs
{
    public const string ShadePath = "Assets/Game/Prefabs/Shade.prefab";
    public const string BossPath = "Assets/Game/Prefabs/Boss.prefab";
    const string MaterialDir = "Assets/Game/Materials";
    const string ModelDir = "Assets/Game/Art/Models/Monsters";

    public static string Run()
    {
        var shade = Material("ShadeBody", new Color(0.04f, 0.04f, 0.05f, 0.85f));
        TransparentMaterial.Apply(shade);
        var eyes = Material("MonsterEyes", new Color(1f, 0.85f, 0.5f));
        eyes.EnableKeyword("_EMISSION");
        eyes.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.5f) * 4f);
        eyes.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
        var swaps = new Dictionary<string, Material>
        {
            ["shade"] = shade,
            ["flesh"] = Material("BossBody", new Color(0.4f, 0.05f, 0.06f)),
            ["monster_eyes"] = eyes,
        };
        var remains = FallenBodyBuilder.BuildRemains();
        Save(ShadePath, MonsterKind.Shade, 1.9f, 0.35f, swaps, remains);
        Save(BossPath, MonsterKind.Boss, 2f, 0.45f, swaps, remains);
        AssetDatabase.SaveAssets();
        return $"shade={ShadePath} boss={BossPath}";
    }

    static void Save(string path, MonsterKind kind, float height, float radius, Dictionary<string, Material> swaps, MonsterRemains remains)
    {
        var root = new GameObject(kind.ToString());
        root.AddComponent<NetworkObject>();
        var sync = root.AddComponent<NetworkTransform>();
        sync.SyncRotAngleX = false;
        sync.SyncRotAngleZ = false;
        sync.SyncScaleX = sync.SyncScaleY = sync.SyncScaleZ = false;

        var collider = root.AddComponent<CapsuleCollider>();
        collider.height = height;
        collider.radius = radius;
        collider.center = Vector3.up * (height / 2f);

        var agent = root.AddComponent<NavMeshAgent>();
        agent.radius = radius;
        agent.height = height;
        agent.acceleration = 20f;
        agent.angularSpeed = 540f;

        var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelDir}/{kind.ToString().ToLowerInvariant()}.fbx");
        var body = (GameObject)PrefabUtility.InstantiatePrefab(model);
        body.name = "Body";
        body.transform.SetParent(root.transform, false);
        var renderer = body.GetComponentInChildren<MeshRenderer>();
        var girth = Mathf.Max(renderer.bounds.size.x, renderer.bounds.size.z);
        if (girth > 2f * radius)
        {
            var squeeze = 2f * radius / girth;
            body.transform.localScale = new Vector3(squeeze, 1f, squeeze);
        }

        ArtMaterials.Remap(body);
        renderer.sharedMaterials = renderer.sharedMaterials.Select(m => m != null && swaps.TryGetValue(m.name, out var swap) ? swap : m).ToArray();

        var monster = new SerializedObject(root.AddComponent<Monster>());
        monster.FindProperty("kind").enumValueIndex = (int)kind;
        monster.ApplyModifiedPropertiesWithoutUndo();
        root.AddComponent<MonsterBrain>();
        var sway = new SerializedObject(root.AddComponent<MonsterSway>());
        sway.FindProperty("body").objectReferenceValue = body.transform;
        sway.ApplyModifiedPropertiesWithoutUndo();
        var flash = new SerializedObject(root.AddComponent<HitFlash>());
        flash.FindProperty("parts").arraySize = 1;
        flash.FindProperty("parts").GetArrayElementAtIndex(0).objectReferenceValue = renderer;
        flash.ApplyModifiedPropertiesWithoutUndo();
        var worn = new SerializedObject(root.AddComponent<MonsterBody>());
        worn.FindProperty("catalog").objectReferenceValue = MonsterFigureAssets.LoadCatalog();
        worn.FindProperty("block").objectReferenceValue = body;
        worn.FindProperty("remains").objectReferenceValue = remains;
        worn.ApplyModifiedPropertiesWithoutUndo();
        root.AddComponent<HitPopup>();
        if (kind == MonsterKind.Boss)
        {
            PsychicBoltBuilder.AddCaster(root);
            root.AddComponent<PlayerGestures>();
        }

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        NetworkPrefabRegistry.Register(prefab);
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
