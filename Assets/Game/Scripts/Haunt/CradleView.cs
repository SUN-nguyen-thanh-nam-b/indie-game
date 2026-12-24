using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(NannysLullabyScenario))]
    public sealed class CradleView : MonoBehaviour
    {
        const string SleepGlowName = "SleepGlow";

        [SerializeField] GameObject cradlePrefab;

        readonly Dictionary<GridCell, GameObject> shown = new();
        NannysLullabyScenario lullaby;

        void Awake()
        {
            lullaby = GetComponent<NannysLullabyScenario>();
            lullaby.CradlesChanged += Rebuild;
        }

        void OnDestroy()
        {
            lullaby.CradlesChanged -= Rebuild;
            foreach (var view in shown.Values.Where(view => view != null))
            {
                Destroy(view);
            }
        }

        void Rebuild()
        {
            var cradles = lullaby.Cradles.ToDictionary(cradle => cradle.Cell, cradle => cradle.State);
            foreach (var (cell, state) in cradles)
            {
                if (!shown.TryGetValue(cell, out var view))
                {
                    view = Instantiate(cradlePrefab, HouseGrid.ToWorld(cell), Quaternion.identity);
                    shown[cell] = view;
                }

                view.transform.Find(SleepGlowName).gameObject.SetActive(state == CradleState.Asleep);
            }

            foreach (var cell in shown.Keys.Where(cell => !cradles.ContainsKey(cell)).ToList())
            {
                Destroy(shown[cell]);
                shown.Remove(cell);
            }
        }
    }
}
