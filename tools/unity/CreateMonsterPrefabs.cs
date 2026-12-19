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

    public static string Run()
    {
        Save(ShadePath, MonsterKind.Shade, 1.9f, 0.35f, Material("ShadeBody", new Color(0.12f, 0.12f, 0.14f)));
        Save(BossPath, MonsterKind.Boss, 2f, 0.7f, Material("BossBody", new Color(0.4f, 0.05f, 0.06f)));
        AssetDatabase.SaveAssets();
        return $"shade={ShadePath} boss={BossPath}";
    }

    static void Save(string path, MonsterKind kind, float height, float radius, Material material)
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

        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        Object.DestroyImmediate(body.GetComponent<Collider>());
        body.transform.SetParent(root.transform, false);
        body.transform.localPosition = Vector3.up * (height / 2f);
        body.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
        body.GetComponent<Renderer>().sharedMaterial = material;

        var monster = new SerializedObject(root.AddComponent<Monster>());
        monster.FindProperty("kind").enumValueIndex = (int)kind;
        monster.ApplyModifiedPropertiesWithoutUndo();
        root.AddComponent<MonsterBrain>();
        var flash = new SerializedObject(root.AddComponent<HitFlash>());
        flash.FindProperty("body").objectReferenceValue = body.GetComponent<Renderer>();
        flash.ApplyModifiedPropertiesWithoutUndo();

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
