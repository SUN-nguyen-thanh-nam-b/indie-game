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
    public sealed class PortraitGazeScenario : MonoBehaviour, IHauntScenario
    {
        const float TickSeconds = 0.1f;
        const float ShadeOffset = 1.5f;

        readonly List<Monster> shades = new();
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        Monster boss;
        MonsterBrain brain;
        GazeState gaze;
        double lastTick;

        public string Id => HauntScenarios.PortraitGaze;

        bool BossAlive => boss != null && boss.IsAlive;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context) => HauntStateData.NoTraitor;

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => WallsHungerRules.Evaluate(snapshot, BossAlive);

        public void BeginServer()
        {
            var heroes = LivingHeroes();
            var positions = heroes.Select(life => life.transform.position).ToList();
            var rooms = house.Layout.Rooms.Select(room => room.Cell).ToList();
            var far = HauntRooms.Farthest(rooms, positions);
            boss = spawner.SpawnServer(MonsterKind.Boss, HouseGrid.ToWorld(far), heroes.Count, MonsterSkin.Portrait);
            brain = boss.GetComponent<MonsterBrain>();
            gaze = PortraitBossRules.Start;
            lastTick = NetworkManager.Singleton.ServerTime.Time;

            shades.Clear();
            var way = HauntRooms.Between(rooms, far, positions, PortraitBossRules.ShadeCount(heroes.Count));
            for (var i = 0; i < way.Count; i++)
            {
                var offset = Quaternion.Euler(0f, i * 360f / way.Count, 0f) * Vector3.forward * ShadeOffset;
                shades.Add(spawner.SpawnServer(MonsterKind.Shade, HouseGrid.ToWorld(way[i]) + offset, heroes.Count));
            }
        }

        void Update()
        {
            if (!haunt.IsServer || haunt.Phase != HauntPhase.Haunt || haunt.ScenarioId != Id || !BossAlive)
            {
                return;
            }

            var now = NetworkManager.Singleton.ServerTime.Time;
            var elapsed = (float)(now - lastTick);
            if (elapsed < TickSeconds)
            {
                return;
            }

            lastTick = now;
            var lighting = LivingHeroes().Where(LightsBoss).ToList();
            var before = gaze;
            gaze = PortraitBossRules.Think(before, lighting.Count > 0, now, elapsed);
            brain.HoldServer(gaze.Held);
            brain.SetSpeedServer(PortraitBossRules.Speed(gaze, now, boss.Stats.Speed));
            if (PortraitBossRules.BrokeFree(before, gaze))
            {
                HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, "boss_free"), null);
            }

            SendShadesAfter(lighting);
        }

        bool LightsBoss(PlayerLife hero) => hero.GetComponent<PlayerFlashlight>().Lights(PsychicCaster.Chest(boss), boss.transform);

        void SendShadesAfter(List<PlayerLife> lighting)
        {
            foreach (var shade in shades.Where(shade => shade != null && shade.IsAlive))
            {
                shade.GetComponent<MonsterBrain>().Preferred =
                    lighting.OrderBy(hero => (hero.transform.position - shade.transform.position).sqrMagnitude).FirstOrDefault();
            }
        }

        List<PlayerLife> LivingHeroes() => haunt.LivingPlayersServer().Where(life => life.Side == CombatSide.Hero).ToList();
    }
}
