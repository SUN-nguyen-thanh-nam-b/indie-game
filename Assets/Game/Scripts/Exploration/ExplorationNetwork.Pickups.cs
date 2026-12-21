using System;
using System.Collections.Generic;
using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Exploration
{
    public sealed partial class ExplorationNetwork
    {
        const float MaxPickupReach = 3f;

        readonly NetworkList<PickupData> pickups = new();
        readonly NetworkList<HeldOmenData> heldOmens = new();
        ushort nextPickupId;

        public int OmenCount => heldOmens.Count;

        public IEnumerable<PickupData> Pickups
        {
            get
            {
                for (var i = 0; i < pickups.Count; i++)
                {
                    yield return pickups[i];
                }
            }
        }

        public event Action PickupsChanged;
        public event Action OmensChanged;
        public event Action<ulong> OmenPickedServer;

        public static Vector3 PickupPosition(GridCell cell) => HouseGrid.ToWorld(cell);

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void RequestPickupRpc(ushort pickupId, RpcParams rpcParams = default)
        {
            var sender = rpcParams.Receive.SenderClientId;
            var index = IndexOfPickup(pickupId);
            var player = NetworkManager.SpawnManager.GetPlayerNetworkObject(sender);
            if (index < 0 || player == null || !Living.Is(player))
            {
                return;
            }

            var pickup = pickups[index];
            var cardId = pickup.CardId.ToString();
            var bag = player.GetComponent<PlayerBag>();
            if (Vector3.Distance(player.transform.position, PickupPosition(pickup.Cell)) > MaxPickupReach
                || !PickupPrompt.CanPickUp(cardId, player.GetComponent<PlayerWalkie>().HasWalkie.Value, bag.IsFull)
                || (PickupPrompt.IsBagItem(cardId) && !bag.TryAddServer(cardId)))
            {
                return;
            }

            pickups.RemoveAt(index);
            PlayCardServer(sender, cardId, Array.Empty<int>());
            if (CardLibrary.Find(cardId).Kind == CardKind.Omen)
            {
                heldOmens.Add(new HeldOmenData(cardId, sender));
                OmenPickedServer?.Invoke(sender);
            }
        }

        void PlacePickup(GridCell cell, CardKind kind)
        {
            if (decks[kind].TryDraw(out var cardId))
            {
                pickups.Add(new PickupData(nextPickupId++, cardId, cell));
            }
        }

        int IndexOfPickup(ushort pickupId)
        {
            for (var i = 0; i < pickups.Count; i++)
            {
                if (pickups[i].Id == pickupId)
                {
                    return i;
                }
            }

            return -1;
        }

        void SubscribePickups()
        {
            pickups.OnListChanged += OnPickupsChanged;
            heldOmens.OnListChanged += OnHeldOmensChanged;
        }

        void UnsubscribePickups()
        {
            pickups.OnListChanged -= OnPickupsChanged;
            heldOmens.OnListChanged -= OnHeldOmensChanged;
        }

        void OnPickupsChanged(NetworkListEvent<PickupData> change) => PickupsChanged?.Invoke();

        void OnHeldOmensChanged(NetworkListEvent<HeldOmenData> change) => OmensChanged?.Invoke();
    }
}
