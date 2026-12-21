using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class ContainerSwapTests
    {
        static readonly string[] FullBag = { "tonic", "old_map", "chamomile_tea" };

        [Test]
        public void Swap_is_allowed_for_an_item_in_an_open_container_with_a_full_bag()
        {
            Assert.That(ContainerOpening.CanSwap(true, "tonic", "tonic", FullBag, 2, true), Is.True);
        }

        [Test]
        public void Swap_is_rejected_when_someone_took_the_item_first()
        {
            Assert.That(ContainerOpening.CanSwap(true, "tonic", "", FullBag, 0, true), Is.False);
            Assert.That(ContainerOpening.CanSwap(true, "tonic", "old_map", FullBag, 0, true), Is.False);
        }

        [Test]
        public void Swap_is_rejected_for_a_closed_container()
        {
            Assert.That(ContainerOpening.CanSwap(false, "tonic", "tonic", FullBag, 0, true), Is.False);
        }

        [Test]
        public void Swap_is_rejected_when_the_bag_has_room()
        {
            Assert.That(ContainerOpening.CanSwap(true, "tonic", "tonic", new[] { "old_map" }, 0, true), Is.False);
        }

        [TestCase("spare_walkie", false)]
        [TestCase("spare_walkie", true)]
        [TestCase("cracked_doll", true)]
        public void Only_bag_items_can_be_swapped(string cardId, bool hasWalkie)
        {
            Assert.That(ContainerOpening.CanSwap(true, cardId, cardId, FullBag, 0, hasWalkie), Is.False);
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void Swap_is_rejected_for_a_bad_slot(int slot)
        {
            Assert.That(ContainerOpening.CanSwap(true, "tonic", "tonic", FullBag, slot, true), Is.False);
        }
    }
}
