using System;
using System.Collections.Generic;
using Game.Core;
using Game.Player;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Game.Exploration
{
    public sealed partial class ExplorationNetwork
    {
        const float MaxOpenReach = 3f;

        readonly NetworkList<ContainerData> containers = new();
        readonly NetworkList<HeldOmenData> heldOmens = new();
        readonly Dictionary<(GridCell, int), int> containerIndex = new();
        readonly HashSet<GridCell> furnishedRooms = new();
        ushort nextContainerId;

        public int OmenCount => heldOmens.Count;

        public bool TryGetOmenHolder(string cardId, out ulong clientId)
        {
            foreach (var omen in heldOmens)
            {
                if (omen.CardId.ToString() == cardId)
                {
                    clientId = omen.OwnerClientId;
                    return true;
                }
            }

            clientId = 0;
            return false;
        }

        public event Action ContainersChanged;
        public event Action OmensChanged;
        public event Action<ulong> OmenPickedServer;

        public bool TryFind(GridCell cell, int spot, out ContainerData data)
        {
            if (containerIndex.TryGetValue((cell, spot), out var index) && index < containers.Count)
            {
                data = containers[index];
                return true;
            }

            data = default;
            return false;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void RequestOpenRpc(ushort containerId, RpcParams rpcParams = default)
        {
            var sender = rpcParams.Receive.SenderClientId;
            if (!TryReach(sender, containerId, out var index, out var player))
            {
                return;
            }

            var container = containers[index];
            var bag = player.GetComponent<PlayerBag>();
            var cardId = container.Card;
            var outcome = ContainerOpening.Resolve(container.Open, cardId, bag.Items.Count, player.GetComponent<PlayerWalkie>().HasWalkie.Value);
            container.Open = true;
            var taken = outcome is OpenOutcome.TakeItem or OpenOutcome.TakeWalkie or OpenOutcome.Omen;
            if (outcome == OpenOutcome.TakeItem && !bag.TryAddServer(cardId))
            {
                taken = false;
            }

            if (taken)
            {
                container.CardId = default;
            }

            containers[index] = container;
            if (!taken)
            {
                return;
            }

            PlayCardServer(sender, cardId, Array.Empty<int>());
            if (outcome == OpenOutcome.Omen)
            {
                heldOmens.Add(new HeldOmenData(cardId, sender));
                OmenPickedServer?.Invoke(sender);
            }
        }

        void PlaceMissingContainers()
        {
            foreach (var room in house.Layout.Rooms)
            {
                if (furnishedRooms.Add(room.Cell))
                {
                    PlaceContainers(room, house.Catalog.Find(room.Id)?.Feature ?? RoomFeature.None);
                }
            }
        }

        void PlaceContainers(PlacedRoom room, RoomFeature feature)
        {
            var first = containers.Count;
            var spots = RoomContainers.For(room.Id);
            for (var spot = 0; spot < spots.Count; spot++)
            {
                containers.Add(new ContainerData(nextContainerId++, room.Cell, spot));
            }

            var kind = feature == RoomFeature.Item ? CardKind.Item : CardKind.Omen;
            if (spots.Count == 0 || feature is not (RoomFeature.Item or RoomFeature.Omen) || !decks[kind].TryDraw(out var cardId))
            {
                return;
            }

            var index = first + random.Next(spots.Count);
            var holder = containers[index];
            holder.CardId = new FixedString32Bytes(cardId);
            containers[index] = holder;
        }

        bool TryReach(ulong clientId, ushort containerId, out int index, out NetworkObject player)
        {
            index = IndexOfContainer(containerId);
            player = NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId);
            if (index < 0 || player == null || !Living.Is(player) || !house.Layout.TryGet(containers[index].Cell, out var room))
            {
                return false;
            }

            var spot = RoomContainers.For(room.Id)[containers[index].Spot];
            return Vector3.Distance(player.transform.position, RoomContainers.WorldPosition(room.Cell, room.Rotation, spot)) <= MaxOpenReach;
        }

        int IndexOfContainer(ushort containerId)
        {
            for (var i = 0; i < containers.Count; i++)
            {
                if (containers[i].Id == containerId)
                {
                    return i;
                }
            }

            return -1;
        }

        void SubscribeContainers()
        {
            containers.OnListChanged += OnContainersChanged;
            heldOmens.OnListChanged += OnHeldOmensChanged;
            RebuildContainerIndex();
        }

        void UnsubscribeContainers()
        {
            containers.OnListChanged -= OnContainersChanged;
            heldOmens.OnListChanged -= OnHeldOmensChanged;
        }

        void OnContainersChanged(NetworkListEvent<ContainerData> change)
        {
            RebuildContainerIndex();
            ContainersChanged?.Invoke();
        }

        void RebuildContainerIndex()
        {
            containerIndex.Clear();
            for (var i = 0; i < containers.Count; i++)
            {
                containerIndex[(containers[i].Cell, containers[i].Spot)] = i;
            }
        }

        void OnHeldOmensChanged(NetworkListEvent<HeldOmenData> change) => OmensChanged?.Invoke();
    }
}
