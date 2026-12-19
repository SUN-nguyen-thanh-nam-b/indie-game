using Unity.Netcode;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class NetworkPrefabRegistry
    {
        const string ListPath = "Assets/DefaultNetworkPrefabs.asset";

        public static void Register(GameObject prefab)
        {
            var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(ListPath);
            if (!list.Contains(prefab))
            {
                list.Add(new NetworkPrefab { Prefab = prefab });
                EditorUtility.SetDirty(list);
            }
        }
    }
}
