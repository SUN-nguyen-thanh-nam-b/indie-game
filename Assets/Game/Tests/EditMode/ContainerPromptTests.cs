using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class ContainerPromptTests
    {
        [TestCase("")]
        [TestCase("tonic")]
        [TestCase("cracked_doll")]
        [TestCase("spare_walkie")]
        public void Closed_container_always_offers_to_open(string cardId)
        {
            Assert.That(ContainerPrompt.KeyFor(false, cardId, 3, true), Is.EqualTo("hud.container_open"));
        }

        [Test]
        public void Open_empty_container_says_empty()
        {
            Assert.That(ContainerPrompt.KeyFor(true, "", 0, true), Is.EqualTo("hud.container_empty"));
        }

        [Test]
        public void Open_container_with_item_offers_take_or_swap()
        {
            Assert.That(ContainerPrompt.KeyFor(true, "tonic", 2, true), Is.EqualTo("hud.container_take"));
            Assert.That(ContainerPrompt.KeyFor(true, "tonic", 3, true), Is.EqualTo("hud.container_swap"));
        }

        [Test]
        public void Open_container_with_spare_walkie_checks_the_walkie()
        {
            Assert.That(ContainerPrompt.KeyFor(true, "spare_walkie", 3, false), Is.EqualTo("hud.container_take"));
            Assert.That(ContainerPrompt.KeyFor(true, "spare_walkie", 0, true), Is.EqualTo("hud.pickup_have_walkie"));
        }

        [TestCase("hud.container_open", true)]
        [TestCase("hud.container_take", true)]
        [TestCase("hud.container_empty", false)]
        [TestCase("hud.container_swap", false)]
        [TestCase("hud.pickup_have_walkie", false)]
        public void Only_open_and_take_ask_the_server(string key, bool sends)
        {
            Assert.That(ContainerPrompt.SendsOpenRequest(key), Is.EqualTo(sends));
        }
    }
}
