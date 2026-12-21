using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class ItemBonusTests
    {
        [Test]
        public void Tonic_adds_might_only()
        {
            var items = new[] { "tonic" };

            Assert.That(ItemBonus.For(Trait.Might, items), Is.EqualTo(1));
            Assert.That(ItemBonus.For(Trait.Speed, items), Is.EqualTo(0));
        }

        [Test]
        public void Items_on_the_same_trait_stack()
        {
            Assert.That(ItemBonus.For(Trait.Might, new[] { "tonic", "tonic" }), Is.EqualTo(2));
        }

        [Test]
        public void Spare_walkie_and_empty_bag_add_nothing()
        {
            Assert.That(ItemBonus.For(Trait.Might, new[] { "spare_walkie" }), Is.EqualTo(0));
            Assert.That(ItemBonus.For(Trait.Knowledge, new string[0]), Is.EqualTo(0));
        }

        [Test]
        public void Level_is_capped_at_max()
        {
            Assert.That(ItemBonus.Level(new TraitValue(7, 0), 3), Is.EqualTo(8));
        }

        [Test]
        public void Level_adds_bonus_without_paying_debt()
        {
            Assert.That(ItemBonus.Level(new TraitValue(1, 2), 1), Is.EqualTo(2));
            Assert.That(ItemBonus.Level(new TraitValue(4, 0), 0), Is.EqualTo(4));
        }
    }
}
