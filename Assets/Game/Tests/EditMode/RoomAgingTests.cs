using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class RoomAgingTests
    {
        [Test]
        public void Heavy_rooms_are_the_four_service_rooms()
        {
            Assert.That(RoomAging.HeavyRooms, Is.EquivalentTo(new[] { "pantry", "kitchen", "bathroom", "nursery" }));
            Assert.That(RoomAging.For("nursery"), Is.EqualTo(Aging.Heavy));
            Assert.That(RoomAging.For("parlor"), Is.EqualTo(Aging.Light));
        }

        [Test]
        public void Stone_rooms_grow_moss()
        {
            Assert.That(RoomAging.MossyStone("chapel"), Is.True);
            Assert.That(RoomAging.MossyStone("stairs_lower"), Is.True);
            Assert.That(RoomAging.MossyStone("parlor"), Is.False);
        }
    }
}
