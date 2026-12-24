using System.Linq;
using Game.Core;
using Game.House;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(HauntNetwork), typeof(MonsterSpawner))]
    public sealed class WallsHungerScenario : MonoBehaviour
    {
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        Monster boss;

        public bool BossAlive => boss != null && boss.IsAlive;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
            haunt.HauntStartedServer += OnHauntStarted;
        }

        void OnDestroy()
        {
            haunt.HauntStartedServer -= OnHauntStarted;
        }

        void OnHauntStarted()
        {
            if (haunt.ScenarioId != HauntScenarios.WallsHunger)
            {
                return;
            }

            var heroes = haunt.LivingPlayersServer().Where(life => life.Side == CombatSide.Hero).ToList();
            var positions = heroes.Select(life => life.transform.position).ToList();
            var cell = HauntRooms.Farthest(house.Layout.Rooms.Select(room => room.Cell), positions);
            boss = spawner.SpawnServer(MonsterKind.Boss, HouseGrid.ToWorld(cell), heroes.Count);
            if (HauntScenarios.Find(haunt.ScenarioId)?.BossAttack == AttackKind.Psychic)
            {
                boss.UsePsychicServer();
            }
        }
    }
}
