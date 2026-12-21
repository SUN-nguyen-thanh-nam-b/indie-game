using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class ItemBagTests
    {
        [Test]
        public void Bag_is_full_only_at_capacity()
        {
            Assert.That(ItemBag.Capacity, Is.EqualTo(3));
            Assert.That(ItemBag.IsFull(new string[0]), Is.False);
            Assert.That(ItemBag.IsFull(new[] { "tonic", "old_map" }), Is.False);
            Assert.That(ItemBag.IsFull(new[] { "tonic", "old_map", "chamomile_tea" }), Is.True);
        }

        [Test]
        public void Swap_accepts_a_matching_card_and_valid_slot()
        {
            var items = new[] { "tonic", "old_map", "chamomile_tea" };

            Assert.That(ItemBag.CanSwap(items, 1, "tonic", "tonic"), Is.True);
        }

        [Test]
        public void Swap_rejects_stale_card()
        {
            var items = new[] { "tonic", "old_map", "chamomile_tea" };

            Assert.That(ItemBag.CanSwap(items, 0, "tonic", "old_map"), Is.False);
            Assert.That(ItemBag.CanSwap(items, 0, "tonic", ""), Is.False);
        }

        [Test]
        public void Swap_rejects_bad_slot()
        {
            var items = new[] { "tonic", "old_map", "chamomile_tea" };

            Assert.That(ItemBag.CanSwap(items, -1, "tonic", "tonic"), Is.False);
            Assert.That(ItemBag.CanSwap(items, 3, "tonic", "tonic"), Is.False);
            Assert.That(ItemBag.CanSwap(new[] { "tonic" }, 1, "old_map", "old_map"), Is.False);
        }
    }
}
