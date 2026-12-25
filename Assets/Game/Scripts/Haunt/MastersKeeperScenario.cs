using System.Linq;
using Game.Core;
using Game.Exploration;
using Game.House;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(HauntNetwork), typeof(MonsterSpawner))]
    public sealed class MastersKeeperScenario : MonoBehaviour, IHauntScenario
    {
        const float BesideMaster = 1.5f;

        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        ExplorationNetwork exploration;
        Monster boss;
        PlayerLife keeper;
        PlayerReturn keeperReturn;

        public string Id => HauntScenarios.MastersKeeper;

        bool Shielded => keeper != null && KeeperRules.Shields(keeper.IsAlive, keeper.transform.position, boss.transform.position);

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
            exploration = GetComponent<ExplorationNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context) => context.OmenHolderOrOpener(exploration, KeeperRules.KeyId);

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => KeeperRules.Evaluate(snapshot, boss != null && boss.IsAlive);

        public bool TryHandleDeathServer(PlayerLife life)
        {
            if (life != keeper)
            {
                return false;
            }

            keeperReturn.HoldServer(KeeperRules.ReturnSeconds);
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, "keeper_down"), null);
            return true;
        }

        public void BeginServer()
        {
            var living = haunt.LivingPlayersServer();
            keeper = living.First(life => life.OwnerClientId == haunt.TraitorClientId);
            keeperReturn = new PlayerReturn(keeper);
            var heroes = living.Where(life => life != keeper).ToList();
            var far = HauntRooms.Farthest(house.Layout.Rooms.Select(room => room.Cell), heroes.Select(life => life.transform.position).ToList());
            boss = spawner.SpawnServer(MonsterKind.Boss, HouseGrid.ToWorld(far), heroes.Count);
            boss.HitRule = _ => Shielded ? HitRuling.Block : HitRuling.Normal;
        }

        void Update()
        {
            if (haunt.IsServer && haunt.Phase == HauntPhase.Haunt && haunt.ScenarioId == Id && boss != null && keeperReturn.IsDue)
            {
                keeperReturn.ReturnServer(boss.transform.position + boss.transform.right * BesideMaster);
            }
        }
    }
}
