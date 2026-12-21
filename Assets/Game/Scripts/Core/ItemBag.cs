using System.Collections.Generic;

namespace Game.Core
{
    public static class ItemBag
    {
        public const int Capacity = 3;

        public static bool IsFull(IReadOnlyList<string> items) => items.Count >= Capacity;

        public static bool CanSwap(IReadOnlyList<string> items, int slot, string expectedInContainer, string actualInContainer) =>
            slot >= 0 && slot < items.Count && !string.IsNullOrEmpty(actualInContainer) && expectedInContainer == actualInContainer;
    }
}
