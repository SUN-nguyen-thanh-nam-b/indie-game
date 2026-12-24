using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class SightProjectionTests
    {
        [Test]
        public void Near_marker_stays_where_it_is()
        {
            var (position, scale) = SightProjection.Clamp(Vector3.zero, new Vector3(0f, 0f, 10f), 18f);
            Assert.That((position, scale), Is.EqualTo((new Vector3(0f, 0f, 10f), 1f)));
        }

        [Test]
        public void Far_marker_moves_in_along_the_same_line_and_shrinks_alike()
        {
            var (position, scale) = SightProjection.Clamp(new Vector3(1f, 0f, 0f), new Vector3(1f, 0f, 37f), 18f);
            Assert.That(position.z, Is.EqualTo(18f).Within(1e-4f));
            Assert.That(position.x, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(scale, Is.EqualTo(18f / 37f).Within(1e-4f));
        }
    }
}
