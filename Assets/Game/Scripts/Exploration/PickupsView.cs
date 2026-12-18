using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Exploration
{
    public sealed class PickupsView : MonoBehaviour
    {
        [SerializeField] PickupView itemPrefab;
        [SerializeField] PickupView omenPrefab;

        readonly Dictionary<ushort, PickupView> shown = new();
        ExplorationNetwork exploration;

        void Update()
        {
            if (exploration != null || ExplorationNetwork.Instance == null)
            {
                return;
            }

            exploration = ExplorationNetwork.Instance;
            exploration.PickupsChanged += Rebuild;
            Rebuild();
        }

        void OnDestroy()
        {
            if (exploration != null)
            {
                exploration.PickupsChanged -= Rebuild;
            }

            foreach (var view in shown.Values.Where(view => view != null))
            {
                Destroy(view.gameObject);
            }
        }

        void Rebuild()
        {
            var live = new HashSet<ushort>();
            foreach (var pickup in exploration.Pickups)
            {
                live.Add(pickup.Id);
                if (shown.ContainsKey(pickup.Id))
                {
                    continue;
                }

                var card = CardLibrary.Find(pickup.CardId.ToString());
                var prefab = card.Kind == CardKind.Omen ? omenPrefab : itemPrefab;
                var view = Instantiate(prefab, ExplorationNetwork.PickupPosition(pickup.Cell), Quaternion.identity);
                view.Bind(pickup.Id, card.Id);
                shown[pickup.Id] = view;
            }

            foreach (var id in shown.Keys.Where(id => !live.Contains(id)).ToList())
            {
                Destroy(shown[id].gameObject);
                shown.Remove(id);
            }
        }
    }
}
