using System;
using System.Collections.Generic;
using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class LamplighterScenario
    {
        const string FlameName = "Flame";

        [SerializeField] GameObject lampPrefab;

        readonly List<GameObject> shown = new();

        public IEnumerable<StatusLine> StatusFor(PlayerLife viewer)
        {
            yield return Line("dark_count", CountDark(), lamps.Count, LampRules.LostDark(lamps.Count));
            yield return Line("bell_in", TimeSpan.FromSeconds(Math.Max(0, Math.Ceiling(BellIn))).ToString(@"m\:ss"));
            for (var i = 0; i < lamps.Count; i++)
            {
                var lamp = lamps[i];
                if (lamp.Progress > 0f && viewer.IsAlive && lamp.Contains(viewer.transform.position))
                {
                    var seconds = lamp.Dark ? LampRules.RelightSeconds : LampRules.DouseSeconds;
                    yield return Line(lamp.Dark ? "relighting" : "dousing", Mathf.FloorToInt(lamp.Progress / seconds * 100f));
                }
            }
        }

        void LateUpdate()
        {
            if (!IsActive)
            {
                return;
            }

            for (var i = 0; i < lamps.Count; i++)
            {
                if (i == shown.Count)
                {
                    shown.Add(Instantiate(lampPrefab, HouseGrid.ToWorld(lamps[i].Cell), Quaternion.identity, transform));
                }

                var flame = shown[i].transform.Find(FlameName).gameObject;
                if (flame.activeSelf == lamps[i].Dark)
                {
                    flame.SetActive(!lamps[i].Dark);
                }
            }
        }

        StatusLine Line(string line, params object[] args) => new(HauntText.ScenarioKey(Id, line), args);
    }
}
