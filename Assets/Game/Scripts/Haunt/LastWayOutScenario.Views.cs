using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class LastWayOutScenario
    {
        [SerializeField] GreatKeyView keyPrefab;
        [SerializeField] GameObject doorPrefab;

        GreatKeyView keyView;
        GameObject doorView;

        public (Vector3 Position, Quaternion Rotation) FrontDoor
        {
            get
            {
                var hall = house.Layout.Rooms.First(room => room.Id == LastWayOutRules.HallId);
                var rotation = Quaternion.Euler(0f, 90f * hall.Rotation, 0f);
                return (HouseGrid.ToWorld(hall.Cell) + rotation * LastWayOutRules.DoorInHall, rotation);
            }
        }

        public IEnumerable<StatusLine> StatusFor(PlayerLife viewer)
        {
            var key = Key.Value;
            yield return key.HeldBy(viewer.OwnerClientId) ? Line("key_yours")
                : key.Place == KeyPlace.Held ? Line("key_held")
                : Line("key_at", house.AreaKey(key.Position));

            if (Door.Value >= 1f)
            {
                yield return Line("door_waiting", Missing(FindObjectsByType<PlayerLife>().Where(life => life.IsAlive)));
            }
            else if (Door.Value > 0f)
            {
                yield return Line("door_opening", Mathf.FloorToInt(Door.Value * 100f));
            }

            var boss = Monster.Active.FirstOrDefault(monster => monster.RisesAt > 0);
            if (boss != null)
            {
                yield return Line("crane_rises", ReturnWait.SecondsLeft(Now, boss.RisesAt));
            }
        }

        void LateUpdate()
        {
            if (!IsActive)
            {
                return;
            }

            if (doorView == null)
            {
                doorView = Instantiate(doorPrefab, FrontDoor.Position, FrontDoor.Rotation);
                keyView = Instantiate(keyPrefab);
                keyView.Bind(this);
            }

            var loose = Key.Value.Place != KeyPlace.Held;
            keyView.gameObject.SetActive(loose);
            keyView.transform.position = Key.Value.Position;
        }

        StatusLine Line(string line, params object[] args) => new(HauntText.ScenarioKey(Id, line), args);
    }
}
