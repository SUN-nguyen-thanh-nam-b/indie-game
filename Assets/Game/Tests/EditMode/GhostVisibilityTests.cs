using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class GhostVisibilityTests
    {
        [TestCase(false, false, true)]
        [TestCase(false, true, false)]
        [TestCase(true, true, true)]
        [TestCase(true, false, true)]
        public void Only_ghosts_see_ghosts(bool viewerIsGhost, bool targetIsGhost, bool visible)
        {
            Assert.That(GhostVisibility.IsVisible(viewerIsGhost, targetIsGhost), Is.EqualTo(visible));
        }
    }
}
