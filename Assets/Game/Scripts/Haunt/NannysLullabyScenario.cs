using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Exploration;
using Game.House;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(HauntNetwork), typeof(MonsterSpawner))]
    public sealed partial class NannysLullabyScenario : NetworkBehaviour, IHauntScenario
    {
        const float TickSeconds = 0.25f;
        const float ShadeOffset = 2f;
        const string NurseryId = "nursery";

        readonly NetworkList<CradleData> cradles = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        ExplorationNetwork exploration;
        PlayerLife traitor;
        float nextTick;

        public event Action CradlesChanged;

        public string Id => HauntScenarios.NannysLullaby;
        public bool IsActive => haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;

        public IEnumerable<CradleData> Cradles
        {
            get
            {
                for (var i = 0; i < cradles.Count; i++)
                {
                    yield return cradles[i];
                }
            }
        }

        public int Asleep => Cradles.Count(cradle => cradle.State == CradleState.Asleep);

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
            exploration = GetComponent<ExplorationNetwork>();
        }

        public override void OnNetworkSpawn() => cradles.OnListChanged += OnCradlesChanged;

        public override void OnNetworkDespawn()
        {
            cradles.OnListChanged -= OnCradlesChanged;
            if (traitor != null)
            {
                traitor.HitTakenServer -= OnTraitorHit;
            }
        }

        public ulong PickTraitorServer(HauntStartContext context)
        {
            ulong? holder = exploration.TryGetOmenHolder(LullabyRules.DollId, out var id) && context.Players.ContainsKey(id) ? id : null;
            var picked = TraitorPicks.Holder(holder, context.OmenOpener);
            if (context.Players.ContainsKey(picked))
            {
                return picked;
            }

            var clients = context.Players.Keys.ToList();
            return clients[context.Random.Next(clients.Count)];
        }

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => LullabyRules.Evaluate(snapshot, Asleep);

        public void BeginServer()
        {
            var living = haunt.LivingPlayersServer();
            var heroes = living.Where(life => life.Side == CombatSide.Hero).ToList();
            traitor = living.First(life => life.OwnerClientId == haunt.TraitorClientId);
            traitor.GetComponent<PlayerTraits>().ApplyServer(Trait.Might, TraitorReveal.MightBonus);
            traitor.GetComponent<PsychicCaster>().Granted.Value = true;
            traitor.HitTakenServer += OnTraitorHit;

            var rooms = house.Layout.Rooms.ToList();
            var cells = rooms.Select(room => room.Cell).ToList();
            GridCell? nursery = rooms.Any(room => room.Id == NurseryId) ? rooms.First(room => room.Id == NurseryId).Cell : null;
            var start = house.Catalog.StartingRooms.Select(room => room.Cell);
            cradles.Clear();
            foreach (var cell in HauntRooms.PickObjectives(cells, start, LullabyRules.CradleCount, nursery, new System.Random()))
            {
                cradles.Add(new CradleData(cell, CradleState.Awake, 0f));
            }

            var free = HauntRooms.Free(cells, Cradles.Select(cradle => cradle.Cell));
            var far = HauntRooms.Farthest(free, heroes.Select(life => life.transform.position).ToList());
            traitor.GetComponent<PlayerRelocator>().MoveServer(HouseGrid.ToWorld(far) + Vector3.up * 0.1f);
            SpawnGuards(heroes.Count);
        }

        void SpawnGuards(int heroes)
        {
            var shades = LullabyRules.ShadeCount(heroes);
            for (var i = 0; i < shades && cradles.Count > 0; i++)
            {
                var cradle = cradles[i % cradles.Count];
                var angle = (i / cradles.Count + 0.5f) * Mathf.PI * 0.75f;
                var offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * ShadeOffset;
                spawner.SpawnServer(MonsterKind.Shade, HouseGrid.ToWorld(cradle.Cell) + offset, heroes);
            }
        }

        void Update()
        {
            if (!IsServer || !IsActive || cradles.Count == 0 || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var heroes = haunt.LivingPlayersServer().Where(life => life.Side == CombatSide.Hero).ToList();
            var traitorAlive = traitor != null && traitor.IsAlive;
            for (var i = 0; i < cradles.Count; i++)
            {
                var cradle = cradles[i];
                var traitorNear = traitorAlive && cradle.Contains(traitor.transform.position);
                var heroNear = heroes.Any(hero => cradle.Contains(hero.transform.position));
                var (state, progress) = CradleStep.Advance(cradle.State, cradle.Progress, TickSeconds, traitorNear, heroNear);
                if (state != cradle.State || progress != cradle.Progress)
                {
                    cradles[i] = new CradleData(cradle.Cell, state, progress);
                    AnnounceChange(cradle.State, state, cradle.Cell, heroes);
                }
            }
        }

        void OnTraitorHit(int damage)
        {
            for (var i = 0; i < cradles.Count; i++)
            {
                var cradle = cradles[i];
                var (state, progress) = CradleStep.Interrupt(cradle.State, cradle.Progress);
                cradles[i] = new CradleData(cradle.Cell, state, progress);
            }
        }

        void OnCradlesChanged(NetworkListEvent<CradleData> change) => CradlesChanged?.Invoke();
    }
}
