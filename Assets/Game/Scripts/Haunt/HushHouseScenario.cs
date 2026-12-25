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
    public sealed partial class HushHouseScenario : NetworkBehaviour, IHauntScenario, IHauntStatus
    {
        const float TickSeconds = 0.1f;

        static readonly DoorSide[] Sides = { DoorSide.North, DoorSide.East, DoorSide.South, DoorSide.West };

        public readonly NetworkVariable<SealData> Cage = new();
        public readonly NetworkVariable<DoorSide> BoltSide = new();
        public readonly NetworkVariable<float> Mended = new();
        public readonly NetworkVariable<float> Bolted = new();

        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        Monster listener;
        MonsterBrain ears;
        double heardAt;
        float nextTick;

        public string Id => HauntScenarios.HushHouse;

        bool IsActive => IsSpawned && haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;
        double Now => NetworkManager.ServerTime.Time;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context) => HauntStateData.NoTraitor;

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => HushRules.Evaluate(snapshot, Bolted.Value);

        public void BeginServer()
        {
            var heroes = haunt.LivingPlayersServer();
            var hall = house.Layout.Rooms.First(room => room.Id == LastWayOutRules.HallId).Cell;
            var positions = heroes.Select(life => life.transform.position).ToList();
            var cage = LastWayOutRules.KeyRoom(house.Cells().Where(cell => OpenSides(cell).Any()).ToList(), hall, positions);
            Cage.Value = new SealData(cage, 0f);
            BoltSide.Value = OpenSides(cage).OrderBy(side => HauntRooms.Steps(cage.Neighbor(side), hall)).First();
            Mended.Value = 0f;
            Bolted.Value = 0f;

            var crowded = positions.Any(position => HouseGrid.ToCell(position).Equals(hall));
            var origin = HouseGrid.ToWorld(crowded ? cage : hall);
            listener = spawner.SpawnServer(MonsterKind.Boss, origin, heroes.Count);
            listener.HitRule = attacker =>
            {
                blows.Add(new Noise(NoiseKind.Blow, attacker.transform.position, attacker.OwnerClientId));
                return HitRuling.Harmless;
            };
            ears = listener.GetComponent<MonsterBrain>();
            ears.Errand = origin;
            heardAt = Now;
            StartListening(heroes);
        }

        void Update()
        {
            if (!IsServer || !IsActive || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var heroes = haunt.LivingPlayersServer();
            var hands = heroes.Where(AtBolt).ToList();
            Work(hands);
            Listen(heroes, hands);
        }

        void Work(IReadOnlyCollection<PlayerLife> hands)
        {
            var before = Mended.Value;
            var inside = HouseGrid.ToCell(listener.transform.position).Equals(Cage.Value.Cell);
            Bolted.Value = HushRules.Bolt(Bolted.Value, TickSeconds, before, hands.Count > 0, inside);
            Mended.Value = HushRules.Mend(before, TickSeconds, hands.Count > 0);
            if (before < HushRules.MendSeconds && Mended.Value >= HushRules.MendSeconds)
            {
                Announce("bolt_ready", null, house.AreaKey(Cage.Value.Cell));
            }
        }

        bool AtBolt(PlayerLife hero) =>
            Near.Within(hero.transform.position, Doorway, HushRules.BoltRadius) && !HouseGrid.ToCell(hero.transform.position).Equals(Cage.Value.Cell);

        IEnumerable<DoorSide> OpenSides(GridCell cell) => Sides.Where(side => house.Layout.GetDoorState(cell, side) == DoorState.Open);

        void Announce(string line, IReadOnlyList<ulong> to, params string[] args) =>
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, line), args, to);
    }
}
