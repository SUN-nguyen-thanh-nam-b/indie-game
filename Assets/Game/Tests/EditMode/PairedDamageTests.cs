using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class PairedDamageTests
    {
        static TraitSheet Sheet(int might, int speed, int sanity, int knowledge) =>
            new(new TraitValue(might, 0), new TraitValue(speed, 0), new TraitValue(sanity, 0), new TraitValue(knowledge, 0));

        [Test]
        public void Even_pair_loses_might_first()
        {
            Assert.That(PairedDamage.Apply(Sheet(4, 4, 4, 4), AttackKind.Physical, 1), Is.EqualTo(Sheet(3, 4, 4, 4)));
        }

        [Test]
        public void Higher_stat_takes_the_point()
        {
            Assert.That(PairedDamage.Apply(Sheet(3, 4, 4, 4), AttackKind.Physical, 1), Is.EqualTo(Sheet(3, 3, 4, 4)));
        }

        [Test]
        public void Two_points_split_one_by_one()
        {
            Assert.That(PairedDamage.Apply(Sheet(4, 4, 4, 4), AttackKind.Physical, 2), Is.EqualTo(Sheet(3, 3, 4, 4)));
        }

        [Test]
        public void Psychic_hits_sanity_then_knowledge()
        {
            Assert.That(PairedDamage.Apply(Sheet(4, 4, 4, 5), AttackKind.Psychic, 2), Is.EqualTo(Sheet(4, 4, 3, 4)));
            Assert.That(PairedDamage.Apply(Sheet(4, 4, 4, 4), AttackKind.Psychic, 1), Is.EqualTo(Sheet(4, 4, 3, 4)));
        }

        [Test]
        public void Zero_damage_leaves_the_sheet_unchanged()
        {
            Assert.That(PairedDamage.Apply(Sheet(4, 4, 4, 4), AttackKind.Physical, 0), Is.EqualTo(Sheet(4, 4, 4, 4)));
        }

        [Test]
        public void Even_four_four_dies_on_the_fifth_point()
        {
            var sheet = Sheet(4, 4, 4, 4);
            for (var point = 1; point <= 5; point++)
            {
                var next = PairedDamage.Apply(sheet, AttackKind.Physical, 1);
                Assert.That(HauntDeath.Kills(sheet, next), Is.EqualTo(point == 5), $"point {point}");
                sheet = next;
            }
        }
    }
}
