using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class SmokeTests
    {
        [Test]
        public void Core_assembly_is_reachable()
        {
            Assert.AreEqual("Game.Core", typeof(CoreAssemblyMarker).Assembly.GetName().Name);
        }
    }
}
