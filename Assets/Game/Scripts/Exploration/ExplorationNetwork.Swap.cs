using System;
using Game.Core;
using Game.Player;
using Unity.Collections;
using Unity.Netcode;

namespace Game.Exploration
{
    public sealed partial class ExplorationNetwork
    {
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void RequestSwapRpc(ushort containerId, byte slot, FixedString32Bytes expectedCardId, RpcParams rpcParams = default)
        {
            var sender = rpcParams.Receive.SenderClientId;
            if (!TryReach(sender, containerId, out var index, out var player))
            {
                return;
            }

            var container = containers[index];
            var bag = player.GetComponent<PlayerBag>();
            var cardId = container.Card;
            var hasWalkie = player.GetComponent<PlayerWalkie>().HasWalkie.Value;
            if (!ContainerOpening.CanSwap(container.Open, expectedCardId.ToString(), cardId, bag.Items, slot, hasWalkie))
            {
                return;
            }

            container.CardId = new FixedString32Bytes(bag.SwapServer(slot, cardId));
            containers[index] = container;
            PlayCardServer(sender, cardId, Array.Empty<int>());
        }
    }
}
