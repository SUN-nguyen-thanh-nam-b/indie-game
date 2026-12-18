using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] NetworkObject playerPrefab;
        [SerializeField] Transform[] spawnPoints;

        NetworkManager manager;
        int spawnedCount;

        void Start()
        {
            manager = NetworkManager.Singleton;
            if (manager == null || !manager.IsServer)
            {
                return;
            }

            manager.SceneManager.OnSceneEvent += OnSceneEvent;
            SpawnFor(manager.LocalClientId);
        }

        void OnDestroy()
        {
            if (manager != null && manager.SceneManager != null)
            {
                manager.SceneManager.OnSceneEvent -= OnSceneEvent;
            }
        }

        void OnSceneEvent(SceneEvent sceneEvent)
        {
            var clientReady = sceneEvent.SceneEventType == SceneEventType.SynchronizeComplete
                || (sceneEvent.SceneEventType == SceneEventType.LoadComplete && sceneEvent.SceneName == gameObject.scene.name);
            if (clientReady)
            {
                SpawnFor(sceneEvent.ClientId);
            }
        }

        void SpawnFor(ulong clientId)
        {
            if (!manager.ConnectedClients.TryGetValue(clientId, out var client) || client.PlayerObject != null)
            {
                return;
            }

            var point = spawnPoints[spawnedCount++ % spawnPoints.Length];
            manager.SpawnManager.InstantiateAndSpawn(playerPrefab, clientId, destroyWithScene: true, isPlayerObject: true,
                position: point.position, rotation: point.rotation);
        }
    }
}
