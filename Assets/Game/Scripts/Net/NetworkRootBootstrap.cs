using Unity.Netcode;
using UnityEngine;

namespace Game.Net
{
    public static class NetworkRootBootstrap
    {
        public const string ResourcePath = "NetworkRoot";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void EnsureNetworkRoot()
        {
            if (NetworkManager.Singleton != null)
            {
                return;
            }

            var prefab = Resources.Load<GameObject>(ResourcePath);
            if (prefab == null)
            {
                Debug.LogError($"Missing Resources/{ResourcePath} prefab.");
                return;
            }

            Object.Instantiate(prefab).name = ResourcePath;
        }
    }
}
