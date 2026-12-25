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
    public sealed partial class LastWayOutScenario : NetworkBehaviour, IHauntScenario, IHauntStatus
    {
        const float TickSeconds = 0.1f;
        const float ShadeOffset = 3f;

        public readonly NetworkVariable<KeyData> Key = new();
        public readonly NetworkVariable<float> Door = new();

        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        Monster crane;
        MonsterBrain craneBrain;
        RespawnQueue returning;
        Vector3 home;
        int shades;
        int heroCount;
        bool opened;
        float nextTick;

        public string Id => HauntScenarios.LastWayOut;
        public bool IsActive => IsSpawned && haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;

        double Now => NetworkManager.ServerTime.Time;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context) => HauntStateData.NoTraitor;

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => LastWayOutRules.Evaluate(snapshot, opened);

        public void BeginServer()
        {
            var heroes = haunt.LivingPlayersServer();
            heroCount = heroes.Count;
            var cell = LastWayOutRules.KeyRoom(house.Cells(), HallCell(), heroes.Select(life => life.transform.position).ToList());
            home = HouseGrid.ToWorld(cell);
            Key.Value = new KeyData(KeyPlace.Home, 0, home);
            Door.Value = 0f;
            opened = false;

            crane = spawner.SpawnServer(MonsterKind.Boss, home, heroCount);
            crane.FallSeconds = LastWayOutRules.DownSeconds;
            crane.FellServer += _ => Announce("crane_down");
            craneBrain = crane.GetComponent<MonsterBrain>();

            returning = new RespawnQueue(LastWayOutRules.RespawnSeconds);
            shades = 0;
            for (var i = LastWayOutRules.ShadeCap(heroCount); i > 0; i--)
            {
                AddShade();
            }

            foreach (var hero in heroes)
            {
                hero.HitTakenServer += _ => OnHeroHit(hero);
            }
        }

        void Update()
        {
            if (!IsActive)
            {
                return;
            }

            ReadPutDown();
            if (!IsServer || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var heroes = haunt.LivingPlayersServer();
            var holder = CarryKey(heroes);
            AimCrane(heroes, holder);
            var atDoor = holder != null && Near.Within(holder.transform.position, FrontDoor.Position, LastWayOutRules.DoorRadius);
            Door.Value = LastWayOutRules.Advance(Door.Value, TickSeconds, atDoor);
            opened |= Door.Value >= 1f && heroes.Count > 0 && Missing(heroes) == 0;

            for (var i = returning.TakeDue(Now); i > 0; i--)
            {
                if (shades < LastWayOutRules.ShadeCap(heroes.Count))
                {
                    AddShade();
                }
            }
        }

        void AimCrane(IReadOnlyList<PlayerLife> heroes, PlayerLife holder)
        {
            if (!crane.IsAlive)
            {
                if (Now >= crane.RisesAt)
                {
                    crane.RiseServer(crane.MaxHealth);
                    Announce("crane_up");
                }

                return;
            }

            var guarding = Key.Value.Place == KeyPlace.Home;
            craneBrain.Preferred = guarding
                ? heroes.Where(hero => HouseGrid.ToCell(hero.transform.position).Equals(HouseGrid.ToCell(home)))
                    .OrderBy(hero => (hero.transform.position - crane.transform.position).sqrMagnitude).FirstOrDefault()
                : holder;
            craneBrain.Errand = guarding && craneBrain.Preferred == null ? home : null;
        }

        void OnHeroHit(PlayerLife hero)
        {
            if (Key.Value.HeldBy(hero.OwnerClientId) && Door.Value < 1f)
            {
                Door.Value = 0f;
            }
        }

        void AddShade()
        {
            shades++;
            var offset = Quaternion.Euler(0f, Random.value * 360f, 0f) * Vector3.forward * ShadeOffset;
            spawner.SpawnServer(MonsterKind.Shade, home + offset, heroCount).DiedServer += _ =>
            {
                shades--;
                returning.Fallen(Now);
            };
        }

        int Missing(IEnumerable<PlayerLife> living)
        {
            var hall = HallCell();
            return living.Count(life => !HouseGrid.ToCell(life.transform.position).Equals(hall));
        }

        GridCell HallCell() => house.Layout.Rooms.First(room => room.Id == LastWayOutRules.HallId).Cell;

        void Announce(string line, params string[] args) =>
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, line), args);
    }
}
