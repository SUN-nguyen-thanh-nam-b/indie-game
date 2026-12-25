using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class NearTests
    {
        [TestCase(6f, true)]
        [TestCase(6.1f, false)]
        public void Counts_the_edge(float distance, bool near) =>
            Assert.That(Near.Within(Vector3.zero, new Vector3(distance, 0f, 0f), 6f), Is.EqualTo(near));

        [Test]
        public void Ignores_small_steps_in_height() => Assert.That(Near.Within(Vector3.zero, new Vector3(6f, 1f, 0f), 6f), Is.True);

        [Test]
        public void Right_above_on_the_next_floor_is_not_near() =>
            Assert.That(Near.Within(Vector3.zero, new Vector3(0f, HouseGrid.FloorHeight, 0f), 6f), Is.False);
    }
}
