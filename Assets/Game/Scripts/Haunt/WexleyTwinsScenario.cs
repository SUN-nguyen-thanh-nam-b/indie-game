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
    public sealed class WexleyTwinsScenario : MonoBehaviour, IHauntScenario, IHauntStatus
    {
        const float TickSeconds = 0.1f;

        static readonly MonsterSkin[] Names = { MonsterSkin.Ada, MonsterSkin.Edwin };

        HauntNetwork haunt;
        MonsterSpawner spawner;
        HouseNetwork house;
        Monster ada;
        Monster edwin;
        bool together;
        int heroCount;
        float nextTick;

        public string Id => HauntScenarios.WexleyTwins;

        void Awake()
        {
            haunt = GetComponent<HauntNetwork>();
            spawner = GetComponent<MonsterSpawner>();
            house = GetComponent<HouseNetwork>();
        }

        public ulong PickTraitorServer(HauntStartContext context) => HauntStateData.NoTraitor;

        public bool TryHandleDeathServer(PlayerLife life) => false;

        public HauntWinner EvaluateServer(HauntSnapshot snapshot) => TwinRules.Evaluate(snapshot, ada.IsAlive, edwin.IsAlive);

        public IEnumerable<StatusLine> StatusFor(PlayerLife viewer)
        {
            var now = NetworkManager.Singleton.ServerTime.Time;
            foreach (var name in Names)
            {
                var twin = Monster.Active.FirstOrDefault(monster => monster.Skin == name);
                if (twin == null)
                {
                    continue;
                }

                yield return twin.RisesAt > 0
                    ? new StatusLine(HauntText.ScenarioKey(Id, "down"), name.ToString(), ReturnWait.SecondsLeft(now, twin.RisesAt))
                    : new StatusLine(HauntText.ScenarioKey(Id, "health"), name.ToString(), Mathf.CeilToInt(twin.HealthFraction * 100f));
            }
        }

        public void BeginServer()
        {
            var heroes = haunt.LivingPlayersServer();
            heroCount = heroes.Count;
            var positions = heroes.Select(life => life.transform.position).ToList();
            var rooms = house.Layout.Rooms.Select(room => room.Cell).ToList();
            var far = HauntRooms.Farthest(rooms, positions);
            together = false;
            ada = Wake(MonsterSkin.Ada, far);
            edwin = Wake(MonsterSkin.Edwin, HauntRooms.Apart(rooms, far, positions));
        }

        Monster Wake(MonsterSkin skin, GridCell cell)
        {
            var twin = spawner.SpawnServer(MonsterKind.Boss, HouseGrid.ToWorld(cell), TwinRules.Stats(heroCount, false));
            twin.SetSkinServer(skin);
            twin.FallSeconds = TwinRules.DownSeconds;
            twin.FellServer += _ => Say("down", skin);
            return twin;
        }

        void Update()
        {
            if (!haunt.IsServer || haunt.Phase != HauntPhase.Haunt || haunt.ScenarioId != Id || Time.time < nextTick)
            {
                return;
            }

            nextTick = Time.time + TickSeconds;
            Rise(ada, edwin);
            Rise(edwin, ada);
            Join();
            Send(ada, edwin);
            Send(edwin, ada);
        }

        void Rise(Monster twin, Monster other)
        {
            if (twin.IsAlive || !other.IsAlive || NetworkManager.Singleton.ServerTime.Time < twin.RisesAt)
            {
                return;
            }

            twin.RiseServer(TwinRules.RisenHealth(twin.MaxHealth));
            Say("up", twin.Skin);
        }

        void Join()
        {
            var was = together;
            together = TwinRules.Together(was, ada.IsAlive && edwin.IsAlive, ada.transform.position, edwin.transform.position);
            if (together == was)
            {
                return;
            }

            var dice = TwinRules.Stats(heroCount, together).Dice;
            ada.SetDiceServer(dice);
            edwin.SetDiceServer(dice);
            if (together)
            {
                HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, "twin_reunited"), null);
            }
        }

        void Send(Monster twin, Monster other)
        {
            var hunted = haunt.LivingPlayersServer().Any(hero => Near.Within(hero.transform.position, twin.transform.position, TwinRules.HuntRadius));
            twin.GetComponent<MonsterBrain>().Errand = hunted ? null : other.transform.position;
        }

        void Say(string line, MonsterSkin skin) =>
            HauntAnnouncer.Instance?.AnnounceServer(HauntText.ScenarioKey(Id, $"twin_{line}_{skin.ToString().ToLowerInvariant()}"), null);
    }
}
