using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class ContainerContentTests
    {
        [Test]
        public void Open_container_with_a_card_shows_it()
        {
            Assert.That(ContainerContent.ShownCard(true, "tonic"), Is.EqualTo("tonic"));
        }

        [Test]
        public void Closed_container_shows_nothing()
        {
            Assert.That(ContainerContent.ShownCard(false, "tonic"), Is.Null);
        }

        [TestCase(null)]
        [TestCase("")]
        public void Empty_container_shows_nothing(string cardId)
        {
            Assert.That(ContainerContent.ShownCard(true, cardId), Is.Null);
        }
    }
}
