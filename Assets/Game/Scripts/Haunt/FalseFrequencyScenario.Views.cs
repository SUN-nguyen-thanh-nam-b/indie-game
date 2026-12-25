using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class FalseFrequencyScenario
    {
        [SerializeField] LeverView leverPrefab;

        readonly List<LeverView> shown = new();

        void OnEnable() => LeversChanged += RebuildViews;

        void OnDisable()
        {
            LeversChanged -= RebuildViews;
            foreach (var view in shown)
            {
                if (view != null)
                {
                    Destroy(view.gameObject);
                }
            }

            shown.Clear();
        }

        void RebuildViews()
        {
            while (shown.Count > levers.Count)
            {
                Destroy(shown[^1].gameObject);
                shown.RemoveAt(shown.Count - 1);
            }

            for (var i = 0; i < levers.Count; i++)
            {
                var place = HouseGrid.ToWorld(levers[i].Cell);
                if (i == shown.Count)
                {
                    shown.Add(Instantiate(leverPrefab, place, Quaternion.identity));
                }

                shown[i].transform.position = place;
                shown[i].Bind(this, i);
            }
        }
    }
}
