using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HauntScenariosTests
    {
        [Test]
        public void Two_scenarios_one_with_a_traitor()
        {
            Assert.That(HauntScenarios.All.Select(s => s.Id), Is.EquivalentTo(new[] { "walls_hunger", "midnight_rite" }));
            Assert.That(HauntScenarios.Find("walls_hunger")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("midnight_rite")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("no_such_haunt"), Is.Null);
        }

        [Test]
        public void Solo_player_always_gets_the_boss()
        {
            var picked = Enumerable.Range(1, 50).Select(seed => HauntScenarios.Pick(1, new System.Random(seed)).Id);

            Assert.That(picked, Is.All.EqualTo("walls_hunger"));
        }

        [Test]
        public void Both_scenarios_come_up_with_a_group()
        {
            var picked = Enumerable.Range(1, 50).Select(seed => HauntScenarios.Pick(3, new System.Random(seed)).Id).Distinct();

            Assert.That(picked, Is.EquivalentTo(new[] { "walls_hunger", "midnight_rite" }));
        }
    }
}
