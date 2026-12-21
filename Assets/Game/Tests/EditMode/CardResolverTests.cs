using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CardResolverTests
    {
        static CardResult Resolve(string id, int[] faces, TraitSheet traits, bool hasWalkie = true)
        {
            return CardResolver.Resolve(CardLibrary.Find(id), faces, traits, hasWalkie);
        }

        [Test]
        public void Low_roll_takes_the_first_outcome()
        {
            var result = Resolve("static_burst", new[] { 0, 1, 0, 1 }, TraitSheet.Default);

            Assert.That(result.OutcomeIndex, Is.EqualTo(0));
            Assert.That(result.HasWalkie, Is.False);
            Assert.That(result.Traits, Is.EqualTo(TraitSheet.Default));
        }

        [Test]
        public void Passing_roll_keeps_the_walkie()
        {
            var result = Resolve("static_burst", new[] { 3, 0, 0, 0 }, TraitSheet.Default);

            Assert.That(result.OutcomeIndex, Is.EqualTo(1));
            Assert.That(result.HasWalkie, Is.True);
        }

        [Test]
        public void High_roll_takes_the_best_outcome()
        {
            var result = Resolve("faded_diary", new[] { 2, 3, 0, 0 }, TraitSheet.Default);

            Assert.That(result.OutcomeIndex, Is.EqualTo(2));
            Assert.That(result.Traits.Get(Trait.Knowledge), Is.EqualTo(new TraitValue(6, 0)));
        }

        [Test]
        public void Middle_outcome_can_change_nothing()
        {
            var result = Resolve("sagging_floor", new[] { 1, 2, 0, 0 }, TraitSheet.Default);

            Assert.That(result.OutcomeIndex, Is.EqualTo(1));
            Assert.That(result.Traits, Is.EqualTo(TraitSheet.Default));
        }

        [Test]
        public void Trait_loss_past_minimum_becomes_debt()
        {
            var lowSanity = TraitSheet.Default.Apply(Trait.Sanity, -3);

            var result = Resolve("whispering_walls", new[] { 0 }, lowSanity);

            Assert.That(result.Traits.Get(Trait.Sanity), Is.EqualTo(new TraitValue(1, 2)));
        }

        [Test]
        public void Losing_a_walkie_twice_changes_nothing()
        {
            var result = Resolve("static_burst", new[] { 0, 0, 0, 0 }, TraitSheet.Default, hasWalkie: false);

            Assert.That(result.HasWalkie, Is.False);
            Assert.That(result.Traits, Is.EqualTo(TraitSheet.Default));
        }

        [Test]
        public void Card_without_dice_applies_its_only_outcome()
        {
            var result = Resolve("still_air", new int[0], TraitSheet.Default);

            Assert.That(result.OutcomeIndex, Is.EqualTo(0));
            Assert.That(result.Traits.Get(Trait.Sanity), Is.EqualTo(new TraitValue(5, 0)));
        }

        [Test]
        public void Spare_walkie_gives_the_walkie_back()
        {
            Assert.That(Resolve("spare_walkie", new int[0], TraitSheet.Default, hasWalkie: false).HasWalkie, Is.True);
        }

        [Test]
        public void Omen_applies_its_effect()
        {
            var result = Resolve("bone_whistle", new int[0], TraitSheet.Default);

            Assert.That(result.Traits.Get(Trait.Speed), Is.EqualTo(new TraitValue(5, 0)));
        }

        [Test]
        public void Item_card_does_not_change_traits_on_its_own()
        {
            var result = Resolve("tonic", new int[0], TraitSheet.Default);

            Assert.That(result.Traits, Is.EqualTo(TraitSheet.Default));
        }

        [Test]
        public void Omen_card_still_changes_traits()
        {
            var result = Resolve("rusted_key", new int[0], TraitSheet.Default);

            Assert.That(result.Traits.Get(Trait.Might), Is.EqualTo(new TraitValue(5, 0)));
        }
    }
}
