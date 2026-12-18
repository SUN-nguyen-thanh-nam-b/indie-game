using Game.Core;
using Game.House;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class DoorPromptTests
    {
        [Test]
        public void Unexplored_door_asks_to_open()
        {
            Assert.That(DoorPrompt.KeyFor(DoorState.Unexplored), Is.EqualTo("hud.door_open"));
            Assert.That(DoorPrompt.CanRequestOpen(DoorState.Unexplored), Is.True);
        }

        [Test]
        public void Sealed_door_says_it_will_not_open()
        {
            Assert.That(DoorPrompt.KeyFor(DoorState.Sealed), Is.EqualTo("hud.door_sealed"));
            Assert.That(DoorPrompt.CanRequestOpen(DoorState.Sealed), Is.False);
        }

        [TestCase(DoorState.Open)]
        [TestCase(DoorState.NoDoor)]
        public void Other_states_show_no_prompt_and_send_nothing(DoorState state)
        {
            Assert.That(DoorPrompt.KeyFor(state), Is.Null);
            Assert.That(DoorPrompt.CanRequestOpen(state), Is.False);
        }
    }
}
