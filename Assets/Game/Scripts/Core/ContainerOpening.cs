using System.Collections.Generic;

namespace Game.Core
{
    public enum OpenOutcome
    {
        Nothing,
        Empty,
        TakeItem,
        BagFull,
        LeaveWalkie,
        TakeWalkie,
        Omen,
    }

    public static class ContainerOpening
    {
        public const string SpareWalkieId = "spare_walkie";

        public static OpenOutcome Resolve(bool alreadyOpen, string cardId, int bagCount, bool hasWalkie)
        {
            var card = string.IsNullOrEmpty(cardId) ? null : CardLibrary.Find(cardId);
            if (card == null)
            {
                return alreadyOpen ? OpenOutcome.Nothing : OpenOutcome.Empty;
            }

            if (card.Id == SpareWalkieId)
            {
                return hasWalkie ? OpenOutcome.LeaveWalkie : OpenOutcome.TakeWalkie;
            }

            if (card.Kind == CardKind.Omen)
            {
                return alreadyOpen ? OpenOutcome.Nothing : OpenOutcome.Omen;
            }

            return bagCount >= ItemBag.Capacity ? OpenOutcome.BagFull : OpenOutcome.TakeItem;
        }

        public static bool CanSwap(bool open, string expectedCardId, string actualCardId, IReadOnlyList<string> items, int slot, bool hasWalkie) =>
            open && Resolve(true, actualCardId, items.Count, hasWalkie) == OpenOutcome.BagFull
            && ItemBag.CanSwap(items, slot, expectedCardId, actualCardId);
    }
}
