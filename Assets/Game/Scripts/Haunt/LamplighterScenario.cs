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
    public sealed partial class LamplighterScenario : NetworkBehaviour, IHauntScenario, IHauntStatus
    {
        const float TickSeconds = 0.25f;
        const float ShadeOffset = 2.5f;

        public readonly NetworkVariable<double> BellAt = new();

        readonly NetworkList<LampData> lamps = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        ExplorationNetwork exploration;
        int shadeCap;
        int shades;
        int heroCount;
        double leftBefore;
        float nextTick;

        public string Id => HauntScenarios.Lamplighter;

        bool IsActive => IsSpawned && haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;
        double BellIn => BellAt.Value - NetworkManager.ServerTime.Time;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
            exploration = GetComponent<ExplorationNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context) => context.OmenHolderOrOpener(exploration, LampRules.CandleId);

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => LampRules.Evaluate(snapshot, CountDark(), lamps.Count, BellIn <= 0);

        public void BeginServer()
        {
            var living = haunt.LivingPlayersServer();
            var traitor = living.First(life => life.OwnerClientId == haunt.TraitorClientId);
            var heroes = living.Where(life => life != traitor).Select(life => life.transform.position).ToList();
            traitor.GetComponent<PlayerTraits>().ApplyServer(Trait.Might, TraitorReveal.MightBonus);
            var cells = house.Cells();
            var origin = HouseGrid.ToWorld(HauntRooms.Farthest(cells, heroes));
            traitor.GetComponent<PlayerRelocator>().MoveServer(origin);

            heroCount = heroes.Count;
            shadeCap = LampRules.ShadeCap(living.Count);
            shades = 0;
            for (var i = LampRules.StartShades(living.Count); i > 0; i--)
            {
                AddShade(origin);
            }

            BellAt.Value = NetworkManager.ServerTime.Time + LampRules.BellSeconds;
            leftBefore = LampRules.BellSeconds;
            lamps.Clear();
            foreach (var cell in cells)
            {
                lamps.Add(new LampData(cell, default));
            }
        }

        void Update()
        {
            if (!IsServer || !IsActive || lamps.Count == 0 || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            Tend(haunt.LivingPlayersServer());
            var left = BellIn;
            if (LampRules.Warning(leftBefore, left) is { } mark)
            {
                Announce("bell_warning", mark.ToString());
            }

            leftBefore = left;
        }

        void Tend(IReadOnlyList<PlayerLife> living)
        {
            for (var i = 0; i < lamps.Count; i++)
            {
                var lamp = lamps[i];
                var near = living.Where(life => lamp.Contains(life.transform.position)).ToList();
                var state = LampRules.Advance(lamp.State, TickSeconds,
                    near.Any(life => life.Side == CombatSide.Traitor), near.Any(life => life.Side == CombatSide.Hero));
                var next = new LampData(lamp.Cell, state);
                if (next.Equals(lamp))
                {
                    continue;
                }

                lamps[i] = next;
                if (state.Dark == lamp.Dark)
                {
                    continue;
                }

                if (!state.Dark)
                {
                    Announce("lamp_lit", house.AreaKey(lamp.Cell));
                    continue;
                }

                Announce("lamp_out", (lamps.Count - CountDark()).ToString());
                if (shades < shadeCap)
                {
                    AddShade(HouseGrid.ToWorld(lamp.Cell));
                }
            }
        }

        void AddShade(Vector3 around)
        {
            shades++;
            var offset = Quaternion.Euler(0f, Random.value * 360f, 0f) * Vector3.forward * ShadeOffset;
            spawner.SpawnServer(MonsterKind.Shade, around + offset, heroCount).DiedServer += _ => shades--;
        }

        int CountDark()
        {
            var dark = 0;
            for (var i = 0; i < lamps.Count; i++)
            {
                dark += lamps[i].Dark ? 1 : 0;
            }

            return dark;
        }

        void Announce(string line, params string[] args) =>
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, line), args);
    }
}
