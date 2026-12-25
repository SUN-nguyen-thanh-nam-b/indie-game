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
    public sealed partial class CaughtInTheBeamScenario : NetworkBehaviour, IHauntScenario, IHauntStatus
    {
        const float TickSeconds = 0.1f;
        const double LitLinger = 0.25;
        const float ShadeOffset = 2f;

        public readonly NetworkVariable<int> Left = new();

        readonly Dictionary<Monster, Dictionary<ulong, double>> shades = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        RespawnQueue returning;
        Vector3 origin;
        int players;
        int total;
        int killed;
        int unspawned;
        float nextTick;

        public string Id => HauntScenarios.CaughtInTheBeam;

        bool IsActive => IsSpawned && haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context) => HauntStateData.NoTraitor;

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => BeamHuntRules.Evaluate(snapshot, killed, total);

        public IEnumerable<StatusLine> StatusFor(PlayerLife viewer)
        {
            yield return new StatusLine(HauntText.ScenarioKey(Id, "shades_left"), Left.Value);
        }

        public void BeginServer()
        {
            var heroes = haunt.LivingPlayersServer();
            origin = HouseGrid.ToWorld(HauntRooms.Farthest(house.Layout.Rooms.Select(room => room.Cell), heroes.Select(life => life.transform.position).ToList()));
            players = heroes.Count;
            total = BeamHuntRules.Total(players);
            unspawned = total;
            killed = 0;
            Left.Value = total;
            returning = new RespawnQueue(BeamHuntRules.RespawnSeconds);
            shades.Clear();
            for (var i = 0; i < players; i++)
            {
                AddShade(i * 360f / players);
            }
        }

        void Update()
        {
            if (!IsServer || !IsActive || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            var now = NetworkManager.ServerTime.Time;
            for (var i = returning.TakeDue(now); i > 0; i--)
            {
                AddShade(Random.value * 360f);
            }

            var heroes = haunt.LivingPlayersServer();
            foreach (var (shade, lit) in shades)
            {
                foreach (var hero in heroes.Where(hero => hero.GetComponent<PlayerFlashlight>().Lights(PsychicCaster.Chest(shade), shade.transform)))
                {
                    lit[hero.OwnerClientId] = now;
                }

                var factor = LitBy(shade).Count > 0 ? BeamHuntRules.LitSpeedFactor : 1f;
                shade.GetComponent<MonsterBrain>().SetSpeedServer(shade.Stats.Speed * factor);
            }
        }

        List<ulong> LitBy(Monster shade)
        {
            var since = NetworkManager.ServerTime.Time - LitLinger;
            return !shades.TryGetValue(shade, out var lit) ? new List<ulong>() : lit.Where(pair => pair.Value >= since).Select(pair => pair.Key).ToList();
        }

        void AddShade(float angle)
        {
            unspawned--;
            var shade = spawner.SpawnServer(MonsterKind.Shade, origin + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * ShadeOffset, players);
            shade.DiedServer += OnShadeDied;
            shade.HitRule = attacker => BeamHuntRules.RuleHit(attacker.OwnerClientId, LitBy(shade), haunt.LivingPlayersServer().Count);
            shades[shade] = new Dictionary<ulong, double>();
        }

        void OnShadeDied(Monster shade)
        {
            shades.Remove(shade);
            killed++;
            Left.Value = total - killed;
            if (unspawned > returning.Count)
            {
                returning.Fallen(NetworkManager.ServerTime.Time);
            }
        }
    }
}
