using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.House;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Haunt
{
    [RequireComponent(typeof(HauntNetwork), typeof(MonsterSpawner))]
    public sealed partial class SleepwalkerScenario : NetworkBehaviour, IHauntScenario, IHauntStatus
    {
        const float TickSeconds = 0.1f;
        const float ShadeOffset = 2.5f;
        const float SnapDistance = 4f;

        public readonly NetworkVariable<int> Touches = new();
        public readonly NetworkVariable<float> Arrived = new();
        public readonly NetworkVariable<SealData> Goal = new();

        [SerializeField] AdaNpc adaPrefab;

        readonly List<Monster> shades = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        RespawnQueue returning;
        AdaNpc ada;
        double guardedUntil;
        int heroCount;
        float nextTick;

        public string Id => HauntScenarios.Sleepwalker;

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

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => SleepwalkerRules.Evaluate(snapshot, Arrived.Value, Touches.Value);

        public void BeginServer()
        {
            heroCount = haunt.LivingPlayersServer().Count;
            var (start, goal) = SleepwalkerRules.PickWay(house.Layout.Rooms.Select(room => (room.Id, room.Cell)).ToList());
            Goal.Value = new SealData(goal, 0f);
            Touches.Value = 0;
            Arrived.Value = 0f;
            guardedUntil = 0;

            returning = new RespawnQueue(SleepwalkerRules.RespawnSeconds);
            shades.Clear();
            var bed = HouseGrid.ToWorld(start);
            for (var i = 0; i < heroCount; i++)
            {
                AddShade(bed);
            }

            if (NavMesh.SamplePosition(bed, out var hit, SnapDistance, NavMesh.AllAreas))
            {
                bed = hit.position;
            }

            ada = Instantiate(adaPrefab, bed, Quaternion.identity);
            ada.NetworkObject.Spawn(destroyWithScene: true);
        }

        void Update()
        {
            if (!IsServer || ada == null || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            if (!IsActive)
            {
                ada.WalkServer(false);
                return;
            }

            var heroes = haunt.LivingPlayersServer();
            Lead(heroes);
            SendShades();
            TouchAda();
            for (var i = returning.TakeDue(Now); i > 0; i--)
            {
                AddShade(ada.transform.position);
            }
        }

        void Lead(IReadOnlyList<PlayerLife> heroes)
        {
            if (ada.LeaderId.Value != AdaNpc.NoLeader && !heroes.Contains(ada.LeaderServer))
            {
                ada.LetGoServer();
                Announce("ada_waits");
            }

            var leader = ada.LeaderServer;
            var gap = leader != null ? Vector3.Distance(leader.transform.position, ada.transform.position) : float.MaxValue;
            ada.WalkServer(leader != null && SleepwalkerRules.Walks(gap, heroes.Any(ada.LitBy)));

            var home = HouseGrid.ToCell(ada.transform.position).Equals(Goal.Value.Cell);
            var arrived = SleepwalkerRules.Arrive(Arrived.Value, TickSeconds, home, gap <= SleepwalkerRules.LeaderRadius);
            if (Arrived.Value <= 0f && arrived > 0f)
            {
                Announce("ada_arrived");
            }

            Arrived.Value = arrived;
        }

        void SendShades()
        {
            foreach (var shade in shades)
            {
                var near = ada.WasLed.Value && Vector3.Distance(shade.transform.position, ada.transform.position) <= SleepwalkerRules.HuntRadius;
                shade.GetComponent<MonsterBrain>().Errand = near ? ada.transform.position : null;
            }
        }

        void TouchAda()
        {
            if (!SleepwalkerRules.CanTouch(ada.WasLed.Value, Now, guardedUntil))
            {
                return;
            }

            var toucher = shades.FirstOrDefault(shade => Near.Within(shade.transform.position, ada.transform.position, SleepwalkerRules.TouchRadius));
            if (toucher == null)
            {
                return;
            }

            guardedUntil = Now + SleepwalkerRules.GuardSeconds;
            Touches.Value++;
            Announce("ada_touched", Touches.Value.ToString());
            toucher.TakeHitServer(toucher.MaxHealth, AttackKind.Physical);
        }

        void AddShade(Vector3 awayFrom)
        {
            var room = HouseGrid.ToWorld(HauntRooms.Farthest(house.Cells(), new[] { awayFrom }));
            var offset = Quaternion.Euler(0f, Random.value * 360f, 0f) * Vector3.forward * ShadeOffset;
            var shade = spawner.SpawnServer(MonsterKind.Shade, room + offset, heroCount);
            shades.Add(shade);
            shade.DiedServer += dead =>
            {
                shades.Remove(dead);
                returning.Fallen(Now);
            };
        }

        void Announce(string line, params string[] args) =>
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, line), args);
    }
}
