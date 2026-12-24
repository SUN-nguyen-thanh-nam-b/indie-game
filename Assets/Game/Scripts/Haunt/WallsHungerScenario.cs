using System.Linq;
using Game.Core;
using Game.House;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(HauntNetwork), typeof(MonsterSpawner))]
    public sealed class WallsHungerScenario : MonoBehaviour, IHauntScenario
    {
        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        Monster boss;

        public string Id => HauntScenarios.WallsHunger;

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
