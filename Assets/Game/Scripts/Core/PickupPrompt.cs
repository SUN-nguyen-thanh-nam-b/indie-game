namespace Game.Core
{
    public static class PickupPrompt
    {
        public const string SpareWalkieId = "spare_walkie";

        public static string KeyFor(string cardId, bool hasWalkie, bool bagFull)
        {
            if (cardId == SpareWalkieId)
            {
                return hasWalkie ? "hud.pickup_have_walkie" : "hud.pickup";
            }

            return bagFull && IsBagItem(cardId) ? "hud.bag_full" : "hud.pickup";
        }

        public static bool CanPickUp(string cardId, bool hasWalkie, bool bagFull) => KeyFor(cardId, hasWalkie, bagFull) == "hud.pickup";

        public static bool IsBagItem(string cardId) => cardId != SpareWalkieId && CardLibrary.Find(cardId)?.Kind == CardKind.Item;
    }
}
