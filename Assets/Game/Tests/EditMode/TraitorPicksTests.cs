using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class TraitorPicksTests
    {
        [Test]
        public void Doll_holder_is_the_traitor_else_the_omen_opener() =>
            Assert.That((TraitorPicks.Holder(7, 3), TraitorPicks.Holder(null, 3)), Is.EqualTo((7UL, 3UL)));
    }
}
