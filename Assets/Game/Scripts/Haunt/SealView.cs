using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Haunt
{
    public sealed class SealView : MonoBehaviour
    {
        const float Lift = 0.02f;

        [SerializeField] MonoBehaviour source;
        [SerializeField] GameObject sealPrefab;

        readonly Dictionary<GridCell, GameObject> shown = new();
        ISealSource seals;

        void Awake()
        {
            seals = (ISealSource)source;
            seals.SealsChanged += Rebuild;
        }

        void OnDestroy()
        {
            seals.SealsChanged -= Rebuild;
            foreach (var view in shown.Values.Where(view => view != null))
            {
                Destroy(view);
            }
        }

        void Rebuild()
        {
            var unbroken = new HashSet<GridCell>(seals.Seals.Where(seal => !seal.Broken).Select(seal => seal.Cell));
            foreach (var cell in unbroken.Where(cell => !shown.ContainsKey(cell)))
            {
                shown[cell] = Instantiate(sealPrefab, HouseGrid.ToWorld(cell) + Vector3.up * Lift, Quaternion.identity);
            }

            foreach (var cell in shown.Keys.Where(cell => !unbroken.Contains(cell)).ToList())
            {
                Destroy(shown[cell]);
                shown.Remove(cell);
            }
        }
    }
}
