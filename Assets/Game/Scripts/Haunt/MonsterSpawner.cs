using System;
using System.Collections.Generic;
using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Haunt
{
    [RequireComponent(typeof(HouseNavMesh), typeof(HauntNetwork))]
    public sealed class MonsterSpawner : NetworkBehaviour
    {
        const float SnapDistance = 4f;

        [SerializeField] Monster shadePrefab;
        [SerializeField] Monster bossPrefab;

        readonly List<Monster> monsters = new();
        HouseNavMesh navMesh;
        HauntNetwork haunt;

        public IReadOnlyList<Monster> Monsters => monsters;

        public override void OnNetworkSpawn()
        {
            navMesh = GetComponent<HouseNavMesh>();
            haunt = GetComponent<HauntNetwork>();
            if (IsServer)
            {
                haunt.HauntStartedServer += navMesh.RebuildServer;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (haunt != null)
            {
                haunt.HauntStartedServer -= navMesh.RebuildServer;
            }
        }

        public Monster SpawnServer(MonsterKind kind, Vector3 position, int heroCount, MonsterSkin skin = MonsterSkin.None) =>
            SpawnServer(kind, position, MonsterKinds.StatsFor(kind, heroCount), skin);

        public Monster SpawnServer(MonsterKind kind, Vector3 position, MonsterStats stats, MonsterSkin skin = MonsterSkin.None)
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server spawns monsters.");
            }

            if (!navMesh.IsBuilt)
            {
                navMesh.RebuildServer();
            }

            if (NavMesh.SamplePosition(position, out var hit, SnapDistance, NavMesh.AllAreas))
            {
                position = hit.position;
            }

            var monster = Instantiate(kind == MonsterKind.Boss ? bossPrefab : shadePrefab, position, Quaternion.identity);
            monster.Prepare(stats, skin);
            monster.NetworkObject.Spawn(destroyWithScene: true);
            monster.DiedServer += OnDied;
            monsters.Add(monster);
            return monster;
        }

        public void FreezeAllServer()
        {
            foreach (var monster in monsters)
            {
                monster.GetComponent<MonsterBrain>().FreezeServer();
            }
        }

        void OnDied(Monster monster)
        {
            monster.DiedServer -= OnDied;
            monsters.Remove(monster);
        }
    }
}
