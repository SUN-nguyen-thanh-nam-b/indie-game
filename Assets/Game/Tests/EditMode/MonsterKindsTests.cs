using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class MonsterKindsTests
    {
        [Test]
        public void Shade_is_weak_and_fast()
        {
            var shade = MonsterKinds.StatsFor(MonsterKind.Shade, 4);
            Assert.That(shade.Health, Is.EqualTo(3));
            Assert.That(shade.Damage, Is.EqualTo(1));
            Assert.That(shade.Speed, Is.EqualTo(3.5f));
            Assert.That(shade.Reach, Is.EqualTo(1.8f));
            Assert.That(shade.Cooldown, Is.EqualTo(1.2f));
        }

        [Test]
        public void Boss_health_grows_with_heroes()
        {
            var boss = MonsterKinds.StatsFor(MonsterKind.Boss, 3);
            Assert.That(boss.Health, Is.EqualTo(18));
            Assert.That(boss.Damage, Is.EqualTo(2));
            Assert.That(boss.Speed, Is.EqualTo(3f));
            Assert.That(boss.Reach, Is.EqualTo(1.8f));
            Assert.That(boss.Cooldown, Is.EqualTo(1.2f));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Boss_without_heroes_still_has_health(int heroCount)
        {
            Assert.That(MonsterKinds.StatsFor(MonsterKind.Boss, heroCount).Health, Is.EqualTo(6));
        }
    }
}
