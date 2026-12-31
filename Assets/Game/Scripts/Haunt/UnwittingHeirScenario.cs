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
    public sealed partial class UnwittingHeirScenario : NetworkBehaviour, IHauntScenario, IHauntStatus, IFormStage
    {
        const float TickSeconds = 0.25f;
        const float ShadeOffset = 2.5f;

        public readonly NetworkVariable<int> Done = new();
        public readonly NetworkVariable<int> Falls = new();
        public readonly NetworkVariable<float> Rite = new();

        readonly NetworkList<SealData> areas = new();
        readonly List<GridCell> orders = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        PlayerLife heir;
        PlayerReturn heirReturn;
        bool struck;
        float nextTick;

        public string Id => HauntScenarios.UnwittingHeir;

        public int FormStage => Done.Value;

        bool IsActive => IsSpawned && haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context)
        {
            var players = context.Players.Select(pair => (pair.Key, pair.Value.GetComponent<PlayerTraits>().Level(Trait.Knowledge))).ToList();
            return TraitorPicks.Opener(players, context.OmenOpener, context.Random);
        }

        public bool TryHandleDeathServer(PlayerLife life)
        {
            if (life != heir)
            {
                return false;
            }

            Rite.Value = 0f;
            var returns = HeirRules.Returns(Falls.Value);
            Falls.Value++;
            if (returns)
            {
                Announce("heir_down", Falls.Value.ToString());
                heirReturn.HoldServer(HeirRules.ReturnSeconds);
            }

            return returns;
        }

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => HeirRules.Evaluate(snapshot, Falls.Value, Done.Value);

        public void BeginServer()
        {
            var living = haunt.LivingPlayersServer();
            heir = living.First(life => life.OwnerClientId == haunt.TraitorClientId);
            heir.GetComponent<PlayerTraits>().ApplyServer(Trait.Might, TraitorReveal.MightBonus);
            heir.HitTakenServer += _ => struck = true;
            heirReturn = new PlayerReturn(heir);

            var origin = FarFromHeroes();
            heir.GetComponent<PlayerRelocator>().MoveServer(origin + Vector3.up * 0.1f);
            var heroes = living.Count - 1;
            for (var i = HeirRules.Shades(heroes); i > 0; i--)
            {
                var offset = Quaternion.Euler(0f, Random.value * 360f, 0f) * Vector3.forward * ShadeOffset;
                spawner.SpawnServer(MonsterKind.Shade, origin + offset, heroes);
            }

            Done.Value = 0;
            Falls.Value = 0;
            Rite.Value = 0f;
            areas.Clear();
            var start = house.Catalog.StartingRooms.Select(room => room.Cell);
            var picked = HauntRooms.PickSeals(house.Cells(), start, HeirRules.Areas, new System.Random());
            foreach (var cell in picked.OrderBy(_ => Random.value))
            {
                areas.Add(new SealData(cell, 0f));
            }

            orders.Clear();
            orders.AddRange(picked.OrderBy(_ => Random.value).Take(HeirRules.Orders));
            GiveOrder();
        }

        void Update()
        {
            if (!IsServer || !IsActive || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            if (heirReturn.IsDue)
            {
                heirReturn.ReturnServer(FarFromHeroes());
            }

            if (heir == null || !heir.IsAlive || Done.Value >= orders.Count)
            {
                return;
            }

            var inside = new SealData(orders[Done.Value], 0f).Contains(heir.transform.position);
            var rite = HeirRules.Advance(Rite.Value, TickSeconds, inside, struck);
            struck = false;
            if (HeirRules.IsDone(rite))
            {
                FinishOrder();
                rite = 0f;
            }

            Rite.Value = rite;
        }

        void FinishOrder()
        {
            var cell = orders[Done.Value];
            for (var i = 0; i < areas.Count; i++)
            {
                if (areas[i].Cell.Equals(cell))
                {
                    areas[i] = new SealData(cell, 1f);
                }
            }

            Done.Value++;
            Announce("step_done", Done.Value.ToString(), house.AreaKey(cell));
            if (Done.Value < orders.Count)
            {
                GiveOrder();
            }
        }

        Vector3 FarFromHeroes()
        {
            var heroes = haunt.LivingPlayersServer().Where(life => life != heir).Select(life => life.transform.position).ToList();
            return HouseGrid.ToWorld(HauntRooms.Farthest(house.Cells(), heroes));
        }

        void GiveOrder() => OrderRpc(new SealData(orders[Done.Value], 0f), RpcTarget.Single(heir.OwnerClientId, RpcTargetUse.Temp));

        void Announce(string line, params string[] args) =>
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, line), args);
    }
}
