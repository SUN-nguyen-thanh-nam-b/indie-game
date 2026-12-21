using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class PickupPromptTests
    {
        [Test]
        public void Spare_walkie_cannot_be_taken_while_holding_one()
        {
            Assert.That(PickupPrompt.KeyFor("spare_walkie", hasWalkie: true, bagFull: false), Is.EqualTo("hud.pickup_have_walkie"));
            Assert.That(PickupPrompt.CanPickUp("spare_walkie", hasWalkie: true, bagFull: false), Is.False);
        }

        [Test]
        public void Spare_walkie_can_be_taken_after_losing_one()
        {
            Assert.That(PickupPrompt.KeyFor("spare_walkie", hasWalkie: false, bagFull: false), Is.EqualTo("hud.pickup"));
            Assert.That(PickupPrompt.CanPickUp("spare_walkie", hasWalkie: false, bagFull: false), Is.True);
        }

        [TestCase("tonic", true)]
        [TestCase("tonic", false)]
        [TestCase("cracked_doll", true)]
        [TestCase("bone_whistle", false)]
        public void Other_cards_always_ask_to_pick_up(string cardId, bool hasWalkie)
        {
            Assert.That(PickupPrompt.KeyFor(cardId, hasWalkie, bagFull: false), Is.EqualTo("hud.pickup"));
            Assert.That(PickupPrompt.CanPickUp(cardId, hasWalkie, bagFull: false), Is.True);
        }

        [Test]
        public void Item_cannot_be_taken_with_a_full_bag()
        {
            Assert.That(PickupPrompt.KeyFor("tonic", hasWalkie: true, bagFull: true), Is.EqualTo("hud.bag_full"));
            Assert.That(PickupPrompt.CanPickUp("tonic", hasWalkie: true, bagFull: true), Is.False);
        }

        [Test]
        public void Omen_and_spare_walkie_ignore_a_full_bag()
        {
            Assert.That(PickupPrompt.KeyFor("cracked_doll", hasWalkie: true, bagFull: true), Is.EqualTo("hud.pickup"));
            Assert.That(PickupPrompt.CanPickUp("cracked_doll", hasWalkie: true, bagFull: true), Is.True);
            Assert.That(PickupPrompt.KeyFor("spare_walkie", hasWalkie: false, bagFull: true), Is.EqualTo("hud.pickup"));
            Assert.That(PickupPrompt.CanPickUp("spare_walkie", hasWalkie: false, bagFull: true), Is.True);
        }
    }
}
