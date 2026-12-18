using Game.Core;
using Game.Player;
using Unity.Netcode;

namespace Game.Exploration
{
    public sealed class PickupView : Interactable
    {
        public ushort PickupId { get; private set; }
        public string CardId { get; private set; }

        public override string PromptKey => PickupPrompt.KeyFor(CardId, LocalPlayerHasWalkie());

        public void Bind(ushort pickupId, string cardId)
        {
            PickupId = pickupId;
            CardId = cardId;
            name = $"Pickup {pickupId} {cardId}";
        }

        public override void Interact()
        {
            if (PickupPrompt.CanPickUp(CardId, LocalPlayerHasWalkie()) && ExplorationNetwork.Instance != null)
            {
                ExplorationNetwork.Instance.RequestPickupRpc(PickupId);
            }
        }

        static bool LocalPlayerHasWalkie()
        {
            var manager = NetworkManager.Singleton;
            var player = manager != null && manager.LocalClient != null ? manager.LocalClient.PlayerObject : null;
            return player == null || player.GetComponent<PlayerWalkie>().HasWalkie.Value;
        }
    }
}
