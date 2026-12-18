namespace Game.Core
{
    public static class PickupPrompt
    {
        public const string SpareWalkieId = "spare_walkie";

        public static string KeyFor(string cardId, bool hasWalkie) =>
            CanPickUp(cardId, hasWalkie) ? "hud.pickup" : "hud.pickup_have_walkie";

        public static bool CanPickUp(string cardId, bool hasWalkie) => cardId != SpareWalkieId || !hasWalkie;
    }
}
