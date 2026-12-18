using Game.Core;
using Game.Player;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class TraitSheetDataTests
    {
        [Test]
        public void Every_trait_keeps_its_level_and_debt()
        {
            var sheet = new TraitSheet(new TraitValue(1, 3), new TraitValue(6, 0), new TraitValue(2, 1), new TraitValue(8, 0));

            Assert.That(new TraitSheetData(sheet).ToSheet(), Is.EqualTo(sheet));
        }

        [Test]
        public void Default_data_is_the_starting_sheet()
        {
            Assert.That(new TraitSheetData(TraitSheet.Default).ToSheet(), Is.EqualTo(TraitSheet.Default));
        }

        [Test]
        public void Data_from_equal_sheets_is_equal()
        {
            var sheet = TraitSheet.Default.Apply(Trait.Sanity, -5);

            Assert.That(new TraitSheetData(sheet), Is.EqualTo(new TraitSheetData(sheet)));
            Assert.That(new TraitSheetData(sheet), Is.Not.EqualTo(new TraitSheetData(TraitSheet.Default)));
        }
    }
}
