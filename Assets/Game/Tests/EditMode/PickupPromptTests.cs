using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class PickupPromptTests
    {
        [Test]
        public void Spare_walkie_cannot_be_taken_while_holding_one()
        {
            Assert.That(PickupPrompt.KeyFor("spare_walkie", hasWalkie: true), Is.EqualTo("hud.pickup_have_walkie"));
            Assert.That(PickupPrompt.CanPickUp("spare_walkie", hasWalkie: true), Is.False);
        }

        [Test]
        public void Spare_walkie_can_be_taken_after_losing_one()
        {
            Assert.That(PickupPrompt.KeyFor("spare_walkie", hasWalkie: false), Is.EqualTo("hud.pickup"));
            Assert.That(PickupPrompt.CanPickUp("spare_walkie", hasWalkie: false), Is.True);
        }

        [TestCase("tonic", true)]
        [TestCase("tonic", false)]
        [TestCase("cracked_doll", true)]
        [TestCase("bone_whistle", false)]
        public void Other_cards_always_ask_to_pick_up(string cardId, bool hasWalkie)
        {
            Assert.That(PickupPrompt.KeyFor(cardId, hasWalkie), Is.EqualTo("hud.pickup"));
            Assert.That(PickupPrompt.CanPickUp(cardId, hasWalkie), Is.True);
        }
    }
}
