using System.Collections.Generic;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class HushHouseScenario
    {
        [SerializeField] GameObject boltPrefab;

        GameObject bolt;

        Vector3 Doorway
        {
            get
            {
                var cell = Cage.Value.Cell;
                var door = HouseGrid.DoorWorldPosition(cell, BoltSide.Value);
                return new Vector3(door.x, HouseGrid.ToWorld(cell).y, door.z);
            }
        }

        public IEnumerable<StatusLine> StatusFor(PlayerLife viewer)
        {
            var area = house.AreaKey(Cage.Value.Cell);
            if (Mended.Value < HushRules.MendSeconds)
            {
                yield return Line("bolt_at", area);
                yield return Line("mending", Mathf.FloorToInt(Mended.Value / HushRules.MendSeconds * 100f));
                yield break;
            }

            yield return Line("lure", area);
            if (Bolted.Value > 0f)
            {
                yield return Line("bolting", Mathf.FloorToInt(Mathf.Min(1f, Bolted.Value / HushRules.BoltSeconds) * 100f));
            }
        }

        void LateUpdate()
        {
            if (!IsActive || bolt != null)
            {
                return;
            }

            var outward = Doorway - HouseGrid.ToWorld(Cage.Value.Cell);
            bolt = Instantiate(boltPrefab, Doorway, Quaternion.LookRotation(outward), transform);
        }

        StatusLine Line(string line, params object[] args) => new(HauntText.ScenarioKey(Id, line), args);
    }
}
