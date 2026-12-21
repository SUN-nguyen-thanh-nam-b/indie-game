namespace Game.Core
{
    public static class ContainerPrompt
    {
        public const string Open = "hud.container_open";
        public const string Take = "hud.container_take";
        public const string Swap = "hud.container_swap";
        public const string Empty = "hud.container_empty";
        public const string HaveWalkie = "hud.pickup_have_walkie";

        public static string KeyFor(bool open, string cardId, int bagCount, bool hasWalkie)
        {
            if (!open)
            {
                return Open;
            }

            return ContainerOpening.Resolve(true, cardId, bagCount, hasWalkie) switch
            {
                OpenOutcome.TakeItem or OpenOutcome.TakeWalkie => Take,
                OpenOutcome.BagFull => Swap,
                OpenOutcome.LeaveWalkie => HaveWalkie,
                _ => Empty,
            };
        }

        public static bool SendsOpenRequest(string key) => key == Open || key == Take;
    }
}
