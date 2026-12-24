using System;
using System.Collections.Generic;
using Game.Core;
using Unity.Collections;
using Unity.Netcode;

namespace Game.Player
{
    public sealed class PlayerBag : NetworkBehaviour
    {
        readonly NetworkList<FixedString32Bytes> items = new();
        readonly List<string> snapshot = new();

        public IReadOnlyList<string> Items => snapshot;

        public bool IsFull => ItemBag.IsFull(snapshot);

        public event Action Changed;

        public override void OnNetworkSpawn()
        {
            items.OnListChanged += OnItemsChanged;
            Refresh();
        }

        public override void OnNetworkDespawn()
        {
            items.OnListChanged -= OnItemsChanged;
        }

        public bool TryAddServer(string cardId)
        {
            RequireServer();
            if (IsFull)
            {
                return false;
            }

            items.Add(new FixedString32Bytes(cardId));
            return true;
        }

        public string SwapServer(int slot, string cardId)
        {
            RequireServer();
            var removed = items[slot].ToString();
            items[slot] = new FixedString32Bytes(cardId);
            return removed;
        }

        public void ClearServer()
        {
            RequireServer();
            items.Clear();
        }

        public void RestoreServer(IEnumerable<string> cardIds)
        {
            RequireServer();
            items.Clear();
            foreach (var cardId in cardIds)
            {
                items.Add(new FixedString32Bytes(cardId));
            }
        }

        void RequireServer()
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server changes the bag.");
            }
        }

        void OnItemsChanged(NetworkListEvent<FixedString32Bytes> change) => Refresh();

        void Refresh()
        {
            snapshot.Clear();
            foreach (var item in items)
            {
                snapshot.Add(item.ToString());
            }

            Changed?.Invoke();
        }
    }
}
