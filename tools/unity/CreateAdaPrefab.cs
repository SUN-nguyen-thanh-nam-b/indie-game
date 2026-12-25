using Game.Editor;
using Game.Haunt;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

// Ada wears the Boss body, like the twin in wexley_twins; run after CreateMonsterPrefabs.
public static class CreateAdaPrefab
{
    const string BossPath = "Assets/Game/Prefabs/Boss.prefab";
    const string AdaPath = "Assets/Game/Prefabs/Ada.prefab";
    const float Height = 2f;
    const float Radius = 0.45f;

    public static string Run()
    {
        var root = new GameObject("Ada");
        root.AddComponent<NetworkObject>();
        var sync = root.AddComponent<NetworkTransform>();
        sync.SyncRotAngleX = false;
        sync.SyncRotAngleZ = false;
        sync.SyncScaleX = sync.SyncScaleY = sync.SyncScaleZ = false;

        var collider = root.AddComponent<CapsuleCollider>();
        collider.height = Height;
        collider.radius = Radius;
        collider.center = Vector3.up * (Height / 2f);

        var agent = root.AddComponent<NavMeshAgent>();
        agent.radius = Radius;
        agent.height = Height;
        agent.acceleration = 20f;
        agent.angularSpeed = 360f;

        var boss = AssetDatabase.LoadAssetAtPath<GameObject>(BossPath).transform.Find("Body");
        var body = Object.Instantiate(boss.gameObject, root.transform, false);
        body.name = "Body";

        root.AddComponent<AdaNpc>();
        root.AddComponent<AdaHand>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, AdaPath);
        Object.DestroyImmediate(root);
        NetworkPrefabRegistry.Register(prefab);
        AssetDatabase.SaveAssets();
        return AdaPath;
    }
}
