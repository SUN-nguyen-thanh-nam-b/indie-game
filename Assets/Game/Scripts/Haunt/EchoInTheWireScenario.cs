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
    public sealed partial class EchoInTheWireScenario : NetworkBehaviour, IHauntScenario, ISealSource
    {
        const float TickSeconds = 0.25f;

        readonly NetworkList<SealData> bells = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        Monster boss;
        EchoBossDriver driver;
        EchoState state;
        float nextTick;

        public event Action SealsChanged;

        public string Id => HauntScenarios.EchoInTheWire;
        public string CountKey => "hud.bells";
        public string ProgressKey => "hud.bell_progress";
        public bool IsActive => haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;

        public IEnumerable<SealData> Seals
        {
            get
            {
                for (var i = 0; i < bells.Count; i++)
                {
                    yield return bells[i];
                }
            }
        }

        public int SealsBroken => Seals.Count(bell => bell.Broken);

        bool BossAlive => boss != null && boss.IsAlive;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public override void OnNetworkSpawn() => bells.OnListChanged += OnBellsChanged;

        public override void OnNetworkDespawn() => bells.OnListChanged -= OnBellsChanged;

        public ulong PickTraitorServer(HauntStartContext context) => HauntStateData.NoTraitor;

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => EchoInTheWireRules.Evaluate(snapshot, SealsBroken, BossAlive);

        public void BeginServer()
        {
            var heroes = LivingHeroes();
            var rooms = house.Layout.Rooms.Select(room => room.Cell).ToList();
            var cell = HauntRooms.Farthest(rooms, heroes.Select(life => life.transform.position).ToList());
            boss = spawner.SpawnServer(MonsterKind.Boss, HouseGrid.ToWorld(cell), heroes.Count);
            driver = boss.gameObject.AddComponent<EchoBossDriver>();
            state = new EchoState(EchoMode.Waiting, 0, NetworkManager.ServerTime.Time, double.NegativeInfinity);
            ResetPresses(heroes);

            var start = house.Catalog.StartingRooms.Select(room => room.Cell);
            bells.Clear();
            foreach (var bell in HauntRooms.PickObjectives(rooms, start, EchoInTheWireRules.BellCount, null, new System.Random()))
            {
                bells.Add(new SealData(bell, 0f));
            }
        }

        void Update()
        {
            if (!IsServer || !IsActive || bells.Count == 0)
            {
                return;
            }

            var heroes = LivingHeroes();
            var now = NetworkManager.ServerTime.Time;
            ListenForPresses(heroes, now);
            if (Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            AdvanceBells(heroes);
            ThinkBoss(heroes, now);
        }

        void AdvanceBells(List<PlayerLife> heroes)
        {
            var brokenBefore = SealsBroken;
            for (var i = 0; i < bells.Count; i++)
            {
                var bell = bells[i];
                if (bell.Broken)
                {
                    continue;
                }

                var progress = SealProgress.Advance(bell.Progress, TickSeconds, BestKnowledgeInside(bell, heroes));
                if (!Mathf.Approximately(progress, bell.Progress))
                {
                    bells[i] = new SealData(bell.Cell, progress);
                }
            }

            var broken = SealsBroken;
            if (broken > brokenBefore && broken < EchoInTheWireRules.BellCount)
            {
                HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, "seal_broken"),
                    new[] { broken.ToString(), (EchoInTheWireRules.BellCount - broken).ToString() });
            }
        }

        void ThinkBoss(List<PlayerLife> heroes, double now)
        {
            if (!BossAlive)
            {
                return;
            }

            var living = heroes.Select(life => (life.OwnerClientId, life.transform.position)).ToList();
            var before = state;
            state = EchoBossRules.Think(before, boss.transform.position, living, TakePress(), now);
            var target = heroes.FirstOrDefault(life => life.OwnerClientId == state.Target);
            if (state.LastTeleportAt != before.LastTeleportAt && target != null)
            {
                driver.TeleportServer(EchoBossRules.TeleportPoint(boss.transform.position, target.transform.position));
            }

            driver.Follow(state.Mode, target, heroes);
        }

        List<PlayerLife> LivingHeroes() => haunt.LivingPlayersServer().Where(life => life.Side == CombatSide.Hero).ToList();

        static int BestKnowledgeInside(SealData bell, IEnumerable<PlayerLife> heroes) =>
            heroes.Where(hero => bell.Contains(hero.transform.position))
                .Select(hero => hero.GetComponent<PlayerTraits>().Level(Trait.Knowledge))
                .DefaultIfEmpty(0)
                .Max();

        void OnBellsChanged(NetworkListEvent<SealData> change) => SealsChanged?.Invoke();
    }
}
