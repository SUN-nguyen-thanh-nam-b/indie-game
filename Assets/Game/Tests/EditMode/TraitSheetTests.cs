using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class TraitSheetTests
    {
        static readonly Trait[] AllTraits = { Trait.Might, Trait.Speed, Trait.Sanity, Trait.Knowledge };

        [Test]
        public void Default_is_four_in_every_trait()
        {
            foreach (var trait in AllTraits)
            {
                Assert.That(TraitSheet.Default.Get(trait), Is.EqualTo(new TraitValue(4, 0)), trait.ToString());
            }
        }

        [TestCase(Trait.Might)]
        [TestCase(Trait.Speed)]
        [TestCase(Trait.Sanity)]
        [TestCase(Trait.Knowledge)]
        public void Apply_changes_only_that_trait(Trait changed)
        {
            var sheet = TraitSheet.Default.Apply(changed, -5);

            foreach (var trait in AllTraits)
            {
                var expected = trait == changed ? new TraitValue(1, 2) : new TraitValue(4, 0);
                Assert.That(sheet.Get(trait), Is.EqualTo(expected), trait.ToString());
            }
        }

        [Test]
        public void Sheets_with_the_same_values_are_equal()
        {
            Assert.That(TraitSheet.Default.Apply(Trait.Speed, 1), Is.EqualTo(TraitSheet.Default.Apply(Trait.Speed, 1)));
            Assert.That(TraitSheet.Default.Apply(Trait.Speed, 1), Is.Not.EqualTo(TraitSheet.Default));
        }
    }
}
