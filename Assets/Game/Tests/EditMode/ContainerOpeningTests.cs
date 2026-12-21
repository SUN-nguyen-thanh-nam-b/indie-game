using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class ContainerOpeningTests
    {
        [Test]
        public void Closed_empty_container_shows_empty()
        {
            Assert.That(ContainerOpening.Resolve(false, "", 0, true), Is.EqualTo(OpenOutcome.Empty));
        }

        [Test]
        public void Open_empty_container_does_nothing()
        {
            Assert.That(ContainerOpening.Resolve(true, "", 0, true), Is.EqualTo(OpenOutcome.Nothing));
        }

        [Test]
        public void Item_goes_into_a_bag_with_room()
        {
            Assert.That(ContainerOpening.Resolve(false, "tonic", 2, true), Is.EqualTo(OpenOutcome.TakeItem));
        }

        [Test]
        public void Item_with_a_full_bag_waits_in_the_container()
        {
            Assert.That(ContainerOpening.Resolve(false, "tonic", 3, true), Is.EqualTo(OpenOutcome.BagFull));
            Assert.That(ContainerOpening.Resolve(true, "tonic", 3, true), Is.EqualTo(OpenOutcome.BagFull));
        }

        [Test]
        public void Open_container_with_item_can_still_be_taken()
        {
            Assert.That(ContainerOpening.Resolve(true, "old_map", 1, true), Is.EqualTo(OpenOutcome.TakeItem));
        }

        [Test]
        public void Spare_walkie_depends_on_holding_one()
        {
            Assert.That(ContainerOpening.Resolve(false, "spare_walkie", 3, false), Is.EqualTo(OpenOutcome.TakeWalkie));
            Assert.That(ContainerOpening.Resolve(false, "spare_walkie", 0, true), Is.EqualTo(OpenOutcome.LeaveWalkie));
            Assert.That(ContainerOpening.Resolve(true, "spare_walkie", 0, false), Is.EqualTo(OpenOutcome.TakeWalkie));
        }

        [Test]
        public void Omen_is_taken_on_first_open_even_with_a_full_bag()
        {
            Assert.That(ContainerOpening.Resolve(false, "cracked_doll", 3, true), Is.EqualTo(OpenOutcome.Omen));
        }

        [Test]
        public void Open_container_never_repeats_omen()
        {
            Assert.That(ContainerOpening.Resolve(true, "cracked_doll", 0, true), Is.EqualTo(OpenOutcome.Nothing));
        }

        [Test]
        public void Unknown_card_counts_as_empty()
        {
            Assert.That(ContainerOpening.Resolve(false, "nope", 0, true), Is.EqualTo(OpenOutcome.Empty));
        }
    }
}
