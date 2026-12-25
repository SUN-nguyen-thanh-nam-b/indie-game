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
    public sealed partial class FalseFrequencyScenario : NetworkBehaviour, IHauntScenario
    {
        const float TickSeconds = 0.25f;
        const float ShadeOffset = 2f;
        const int LeverCount = 3;

        public readonly NetworkVariable<int> Need = new();

        readonly NetworkList<LeverData> levers = new();
        readonly List<bool> wasDown = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        bool unjammed;
        float nextTick;

        public event Action LeversChanged;

        public string Id => HauntScenarios.FalseFrequency;
        public bool IsActive => haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;
        public int Count => levers.Count;

        public LeverData Lever(int index) => levers[index];

        public int LeversDown(double now)
        {
            var down = 0;
            for (var i = 0; i < levers.Count; i++)
            {
                down += LeverRules.IsDown(levers[i].State, now) ? 1 : 0;
            }

            return down;
        }

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public override void OnNetworkSpawn() => levers.OnListChanged += OnLeversChanged;

        public override void OnNetworkDespawn() => levers.OnListChanged -= OnLeversChanged;

        public ulong PickTraitorServer(HauntStartContext context)
        {
            var players = context.Players.Select(pair => (pair.Key, pair.Value.GetComponent<PlayerTraits>().Level(Trait.Knowledge))).ToList();
            return TraitorPicks.Smartest(players, context.OmenOpener, context.Random);
        }

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) =>
            FalseFrequencyRules.Evaluate(snapshot, LeversDown(NetworkManager.ServerTime.Time), Need.Value);

        public void BeginServer()
        {
            var living = haunt.LivingPlayersServer();
            var heroes = living.Count(life => life.Side == CombatSide.Hero);
            Need.Value = FalseFrequencyRules.Need(heroes);
            var rooms = house.Layout.Rooms.Select(room => room.Cell).ToList();
            var origin = HouseGrid.ToWorld(HauntRooms.Farthest(rooms, living.Select(life => life.transform.position).ToList()));
            var shades = living.Count - 1;
            for (var i = 0; i < shades; i++)
            {
                var angle = i * Mathf.PI * 2f / shades;
                spawner.SpawnServer(MonsterKind.Shade, origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * ShadeOffset, heroes);
            }

            var start = house.Catalog.StartingRooms.Select(room => room.Cell);
            levers.Clear();
            wasDown.Clear();
            foreach (var cell in HauntRooms.PickObjectives(rooms, start, LeverCount, null, new System.Random()))
            {
                levers.Add(new LeverData(cell, default));
                wasDown.Add(false);
            }

            unjammed = false;
        }

        void Update()
        {
            if (!IsServer || !IsActive || levers.Count == 0 || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var now = NetworkManager.ServerTime.Time;
            for (var i = 0; i < levers.Count; i++)
            {
                var down = LeverRules.IsDown(levers[i].State, now);
                if (wasDown[i] && !down)
                {
                    Announce("lever_up", i);
                }

                wasDown[i] = down;
            }

            if (!unjammed && !TraitorAlive())
            {
                unjammed = true;
                for (var i = 0; i < levers.Count; i++)
                {
                    levers[i] = new LeverData(levers[i].Cell, LeverRules.Unjam(levers[i].State));
                }
            }
        }

        bool TraitorAlive() => haunt.LivingPlayersServer().Any(life => life.OwnerClientId == haunt.TraitorClientId);

        void Announce(string line, int index)
        {
            var room = house.Layout.Rooms.FirstOrDefault(placed => placed.Cell.Equals(levers[index].Cell));
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, line), new[] { HauntText.AreaKey(room.Id) });
        }

        void OnLeversChanged(NetworkListEvent<LeverData> change) => LeversChanged?.Invoke();
    }
}
