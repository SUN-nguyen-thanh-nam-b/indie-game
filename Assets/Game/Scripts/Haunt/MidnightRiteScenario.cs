using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(HauntNetwork), typeof(MonsterSpawner))]
    public sealed class MidnightRiteScenario : NetworkBehaviour, IHauntScenario, ISealSource
    {
        const float TickSeconds = 0.25f;
        const float ShadeOffset = 2f;

        readonly NetworkList<SealData> seals = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        float nextTick;

        public event Action SealsChanged;

        public string Id => HauntScenarios.MidnightRite;
        public string CountKey => HauntText.SealsKey;
        public string ProgressKey => HauntText.SealProgressKey;
        public bool IsActive => haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;

        public IEnumerable<SealData> Seals
        {
            get
            {
                for (var i = 0; i < seals.Count; i++)
                {
                    yield return seals[i];
                }
            }
        }

        public int SealsBroken => Seals.Count(seal => seal.Broken);

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public override void OnNetworkSpawn()
        {
            seals.OnListChanged += OnSealsChanged;
        }

        public override void OnNetworkDespawn()
        {
            seals.OnListChanged -= OnSealsChanged;
        }

        public ulong PickTraitorServer(HauntStartContext context)
        {
            var clients = context.Players.Keys.ToList();
            return clients[context.Random.Next(clients.Count)];
        }

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => MidnightRiteRules.Evaluate(snapshot, SealsBroken);

        public void BeginServer()
        {
            var living = haunt.LivingPlayersServer();
            var heroes = living.Where(life => life.Side == CombatSide.Hero).ToList();
            var traitor = living.FirstOrDefault(life => life.OwnerClientId == haunt.TraitorClientId);
            var origin = traitor != null ? traitor.transform.position : Vector3.zero;
            for (var i = 0; i < heroes.Count; i++)
            {
                var angle = i * Mathf.PI * 2f / heroes.Count;
                var offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * ShadeOffset;
                spawner.SpawnServer(MonsterKind.Shade, origin + offset, heroes.Count);
            }

            var rooms = house.Layout.Rooms.Select(room => room.Cell);
            var start = house.Catalog.StartingRooms.Select(room => room.Cell);
            seals.Clear();
            foreach (var cell in HauntRooms.PickSeals(rooms, start, SealProgress.SealCount, new System.Random()))
            {
                seals.Add(new SealData(cell, 0f));
            }
        }

        void Update()
        {
            if (!IsServer || haunt.Phase != HauntPhase.Haunt || seals.Count == 0 || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var heroes = haunt.LivingPlayersServer().Where(life => life.Side == CombatSide.Hero).ToList();
            for (var i = 0; i < seals.Count; i++)
            {
                var seal = seals[i];
                if (seal.Broken)
                {
                    continue;
                }

                var progress = SealProgress.Advance(seal.Progress, TickSeconds, BestKnowledgeInside(seal, heroes));
                if (!Mathf.Approximately(progress, seal.Progress))
                {
                    seals[i] = new SealData(seal.Cell, progress);
                }
            }
        }

        static int BestKnowledgeInside(SealData seal, IEnumerable<PlayerLife> heroes) =>
            heroes.Where(hero => seal.Contains(hero.transform.position))
                .Select(hero => hero.GetComponent<PlayerTraits>().Level(Trait.Knowledge))
                .DefaultIfEmpty(0)
                .Max();

        void OnSealsChanged(NetworkListEvent<SealData> change) => SealsChanged?.Invoke();
    }
}
