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
    public sealed class ShepherdOfShadesScenario : MonoBehaviour, IHauntScenario
    {
        const float TickSeconds = 0.1f;
        const float FlockOffset = 2.5f;

        readonly List<Monster> flock = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        PlayerLife shepherd;
        RespawnQueue returning;
        FlockCall call;
        int heroCount;
        float nextTick;

        public string Id => HauntScenarios.ShepherdOfShades;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context)
        {
            var players = context.Players.Select(pair => (pair.Key, pair.Value.GetComponent<PlayerTraits>().Level(Trait.Sanity))).ToList();
            return TraitorPicks.Shakiest(players, context.OmenOpener, context.Random);
        }

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => ShepherdRules.Evaluate(snapshot);

        public void BeginServer()
        {
            var living = haunt.LivingPlayersServer();
            shepherd = living.First(life => life.OwnerClientId == haunt.TraitorClientId);
            var heroes = living.Where(life => life.Side == CombatSide.Hero).ToList();
            heroCount = heroes.Count;
            var far = HauntRooms.Farthest(house.Layout.Rooms.Select(room => room.Cell), heroes.Select(life => life.transform.position).ToList());
            var origin = HouseGrid.ToWorld(far);
            shepherd.GetComponent<PlayerRelocator>().MoveServer(origin);

            returning = new RespawnQueue(ShepherdRules.RespawnSeconds, oneAtATime: true);
            call = default;
            flock.Clear();
            var size = ShepherdRules.FlockSize(living.Count);
            for (var i = 0; i < size; i++)
            {
                AddShade(origin, i * 360f / size);
            }
        }

        void Update()
        {
            if (!haunt.IsServer || haunt.Phase != HauntPhase.Haunt || haunt.ScenarioId != Id || shepherd == null || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var now = NetworkManager.Singleton.ServerTime.Time;
            for (var i = returning.TakeDue(now); i > 0; i--)
            {
                AddShade(shepherd.transform.position, Random.value * 360f);
            }

            var before = call.Target;
            call = ShepherdRules.Think(call, LitHero(), now);
            if (call.Target is { } target && target != before)
            {
                HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, "flock_turns"), null, new[] { target });
            }

            SendFlock();
        }

        ulong? LitHero()
        {
            var lamp = shepherd.GetComponent<PlayerFlashlight>();
            return Heroes().Where(hero => lamp.Lights(PsychicCaster.Chest(hero), hero.transform))
                .OrderBy(hero => (hero.transform.position - shepherd.transform.position).sqrMagnitude)
                .Select(hero => (ulong?)hero.OwnerClientId).FirstOrDefault();
        }

        void SendFlock()
        {
            var target = call.Target is { } id ? Heroes().FirstOrDefault(hero => hero.OwnerClientId == id) : null;
            foreach (var shade in flock)
            {
                var brain = shade.GetComponent<MonsterBrain>();
                var hears = Vector3.Distance(shade.transform.position, shepherd.transform.position) <= ShepherdRules.CallRadius;
                brain.Preferred = target != null && (hears || brain.Preferred == target) ? target : null;
            }
        }

        void AddShade(Vector3 around, float angle)
        {
            var shade = spawner.SpawnServer(MonsterKind.Shade, around + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * FlockOffset, heroCount);
            shade.DiedServer += OnShadeDied;
            flock.Add(shade);
        }

        void OnShadeDied(Monster shade)
        {
            flock.Remove(shade);
            returning.Fallen(NetworkManager.Singleton.ServerTime.Time);
        }

        IEnumerable<PlayerLife> Heroes() => haunt.LivingPlayersServer().Where(life => life.Side == CombatSide.Hero);
    }
}
