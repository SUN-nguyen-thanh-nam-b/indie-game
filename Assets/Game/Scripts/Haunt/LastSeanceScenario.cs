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
    public sealed class LastSeanceScenario : NetworkBehaviour, IHauntScenario, ISealSource
    {
        const float TickSeconds = 0.25f;
        const float ShadeOffset = 2f;

        public readonly NetworkVariable<double> RelightAt = new();

        readonly NetworkList<SealData> candles = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        ExplorationNetwork exploration;
        float nextTick;

        public event Action SealsChanged;

        public string Id => HauntScenarios.LastSeance;
        public string CountKey => "hud.candles";
        public string ProgressKey => "hud.candle_progress";
        public bool IsActive => haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;

        public IEnumerable<SealData> Seals
        {
            get
            {
                for (var i = 0; i < candles.Count; i++)
                {
                    yield return candles[i];
                }
            }
        }

        public int SealsBroken => Seals.Count(candle => candle.Broken);

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
            exploration = GetComponent<ExplorationNetwork>();
        }

        public override void OnNetworkSpawn() => candles.OnListChanged += OnCandlesChanged;

        public override void OnNetworkDespawn() => candles.OnListChanged -= OnCandlesChanged;

        public ulong PickTraitorServer(HauntStartContext context) => HauntStateData.NoTraitor;

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => LastSeanceRules.Evaluate(snapshot, SealsBroken);

        public void BeginServer()
        {
            var living = haunt.LivingPlayersServer();
            var rooms = house.Layout.Rooms.Select(room => room.Cell).ToList();
            var origin = HouseGrid.ToWorld(HauntRooms.Farthest(rooms, living.Select(life => life.transform.position).ToList()));
            spawner.SpawnServer(MonsterKind.Boss, origin, living.Count).UsePsychicServer();
            var shades = LastSeanceRules.ShadeCount(living.Count);
            for (var i = 0; i < shades; i++)
            {
                var angle = i * Mathf.PI * 2f / shades;
                spawner.SpawnServer(MonsterKind.Shade, origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * ShadeOffset, living.Count);
            }

            var start = house.Catalog.StartingRooms.Select(room => room.Cell);
            candles.Clear();
            foreach (var cell in HauntRooms.PickObjectives(rooms, start, LastSeanceRules.CandleCount, null, new System.Random()))
            {
                candles.Add(new SealData(cell, 0f));
            }

            RelightAt.Value = 0;
        }

        void Update()
        {
            if (!IsServer || !IsActive || candles.Count == 0 || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var readBefore = SealsBroken;
            var heroes = haunt.LivingPlayersServer().Where(life => life.Side == CombatSide.Hero).ToList();
            for (var i = 0; i < candles.Count; i++)
            {
                var candle = candles[i];
                var progress = CandleProgress.Advance(candle.Progress, TickSeconds, BestReadingInside(candle, heroes));
                if (progress != candle.Progress)
                {
                    candles[i] = new SealData(candle.Cell, progress);
                }
            }

            var read = SealsBroken;
            var now = NetworkManager.ServerTime.Time;
            if (read > readBefore)
            {
                OnCandleRead(read, now);
            }
            else if (RelightAt.Value > 0 && now >= RelightAt.Value)
            {
                RelightServer();
            }
        }

        void OnCandleRead(int read, double now)
        {
            if (read >= LastSeanceRules.CandleCount)
            {
                RelightAt.Value = 0;
                return;
            }

            if (RelightAt.Value <= 0)
            {
                RelightAt.Value = now + LastSeanceRules.RelightSeconds;
            }

            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, "seal_broken"),
                new[] { read.ToString(), (LastSeanceRules.CandleCount - read).ToString() });
        }

        void RelightServer()
        {
            for (var i = 0; i < candles.Count; i++)
            {
                candles[i] = new SealData(candles[i].Cell, 0f);
            }

            RelightAt.Value = 0;
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, "relit"), Array.Empty<string>());
        }

        int BestReadingInside(SealData candle, IEnumerable<PlayerLife> heroes)
        {
            var holder = exploration.TryGetOmenHolder(LastSeanceRules.BlackCandleId, out var id) ? id : (ulong?)null;
            return heroes.Where(hero => candle.Contains(hero.transform.position))
                .Select(hero => LastSeanceRules.ReadingKnowledge(hero.GetComponent<PlayerTraits>().Level(Trait.Knowledge), hero.OwnerClientId == holder))
                .DefaultIfEmpty(0)
                .Max();
        }

        void OnCandlesChanged(NetworkListEvent<SealData> change) => SealsChanged?.Invoke();
    }
}
