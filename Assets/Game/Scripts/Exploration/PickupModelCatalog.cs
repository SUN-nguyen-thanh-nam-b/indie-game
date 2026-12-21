using System;
using UnityEngine;

namespace Game.Exploration
{
    public sealed class PickupModelCatalog : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string CardId;
            public GameObject Prefab;
        }

        [SerializeField] Entry[] entries = Array.Empty<Entry>();

        public GameObject PrefabFor(string cardId)
        {
            foreach (var entry in entries)
            {
                if (entry.CardId == cardId && entry.Prefab != null)
                {
                    return entry.Prefab;
                }
            }
            throw new ArgumentException($"No pickup model for card '{cardId}'", nameof(cardId));
        }
    }
}
