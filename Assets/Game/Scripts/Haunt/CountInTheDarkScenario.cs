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
    [RequireComponent(typeof(HauntNetwork))]
    public sealed partial class CountInTheDarkScenario : NetworkBehaviour, IHauntScenario, ISealSource
    {
        const float TickSeconds = 0.25f;
        const int GearCount = 3;
        const string HallId = "hall";

        public readonly NetworkVariable<int> Struck = new();
        public readonly NetworkVariable<double> NextChimeAt = new();
        public readonly NetworkVariable<double> RevealUntil = new();

        readonly NetworkList<SealData> gears = new();
        HauntNetwork haunt;
        HouseNetwork house;
        PlayerLife traitor;
        TraitSheet revealSheet;
        PlayerKeep keep;
        float nextTick;

        public event Action SealsChanged;

        public string Id => HauntScenarios.CountInTheDark;
        public string CountKey => "hud.gears";
        public string ProgressKey => "hud.gear_progress";
        public bool IsActive => haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;

        public IEnumerable<SealData> Seals
        {
            get
            {
                for (var i = 0; i < gears.Count; i++)
                {
                    yield return gears[i];
                }
            }
        }

        public int SealsBroken => Seals.Count(gear => gear.Broken);

        ClockState Clock => new(Struck.Value, NextChimeAt.Value);

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            house = GetComponent<HouseNetwork>();
        }

        public override void OnNetworkSpawn() => gears.OnListChanged += OnGearsChanged;

        public override void OnNetworkDespawn() => gears.OnListChanged -= OnGearsChanged;

        public ulong PickTraitorServer(HauntStartContext context)
        {
            var players = context.Players
                .Select(pair => (pair.Key, pair.Value.transform.position, pair.Value.GetComponent<PlayerTraits>().Level(Trait.Knowledge)))
                .ToList();
            return TraitorPicks.Loneliest(players, context.OmenOpener, context.Random);
        }

        public bool TryHandleDeathServer(PlayerLife life)
        {
            if (life != traitor || HallClock.IsOver(Clock))
            {
                return false;
            }

            keep = life.CaptureKeepServer();
            life.HoldForReturnServer(NextChimeAt.Value);
            return true;
        }

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => CountInTheDarkRules.Evaluate(snapshot, Struck.Value);

        public void BeginServer()
        {
            traitor = haunt.LivingPlayersServer().First(life => life.OwnerClientId == haunt.TraitorClientId);
            var traits = traitor.GetComponent<PlayerTraits>();
            traits.ApplyServer(Trait.Might, TraitorReveal.MightBonus);
            revealSheet = traits.Sheet;

            var cells = house.Layout.Rooms.Select(room => room.Cell);
            var start = house.Catalog.StartingRooms.Select(room => room.Cell);
            gears.Clear();
            foreach (var cell in HauntRooms.PickObjectives(cells, start, GearCount, null, new System.Random()))
            {
                gears.Add(new SealData(cell, 0f));
            }

            SetClock(HallClock.Start(NetworkManager.ServerTime.Time));
            RevealUntil.Value = 0;
        }

        void Update()
        {
            if (!IsServer || !IsActive || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var now = NetworkManager.ServerTime.Time;
            var brokenBefore = SealsBroken;
            AdvanceGears();
            if (SealsBroken > brokenBefore && !HallClock.IsOver(Clock))
            {
                Chime(HallClock.Strike(Clock, now), now);
            }

            var advanced = HallClock.Advance(Clock, now, out var chimed);
            if (chimed)
            {
                Chime(advanced, now);
            }
        }

        void AdvanceGears()
        {
            var heroes = haunt.LivingPlayersServer().Where(life => life.Side == CombatSide.Hero).ToList();
            for (var i = 0; i < gears.Count; i++)
            {
                var gear = gears[i];
                if (gear.Broken)
                {
                    continue;
                }

                var best = heroes.Where(hero => gear.Contains(hero.transform.position))
                    .Select(hero => hero.GetComponent<PlayerTraits>().Level(Trait.Knowledge))
                    .DefaultIfEmpty(0)
                    .Max();
                var progress = SealProgress.Advance(gear.Progress, TickSeconds, best);
                if (progress != gear.Progress)
                {
                    gears[i] = new SealData(gear.Cell, progress);
                }
            }
        }

        void OnGearsChanged(NetworkListEvent<SealData> change) => SealsChanged?.Invoke();
    }
}
