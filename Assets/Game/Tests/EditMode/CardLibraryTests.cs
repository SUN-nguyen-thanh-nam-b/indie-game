using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CardLibraryTests
    {
        [Test]
        public void Card_ids_are_unique()
        {
            Assert.That(CardLibrary.All.Select(card => card.Id), Is.Unique);
        }

        [Test]
        public void Every_card_has_an_outcome_starting_at_zero()
        {
            foreach (var card in CardLibrary.All)
            {
                Assert.That(card.Outcomes.Count, Is.GreaterThan(0), card.Id);
                Assert.That(card.Outcomes[0].MinTotal, Is.EqualTo(0), card.Id);
            }
        }

        [Test]
        public void Outcome_thresholds_increase()
        {
            foreach (var card in CardLibrary.All)
            {
                var thresholds = card.Outcomes.Select(outcome => outcome.MinTotal).ToList();
                Assert.That(thresholds, Is.Ordered.Ascending.And.Unique, card.Id);
            }
        }

        [Test]
        public void Decks_have_six_events_five_items_four_omens()
        {
            Assert.That(CardLibrary.DeckFor(CardKind.Event).Count, Is.EqualTo(6));
            Assert.That(CardLibrary.DeckFor(CardKind.Item).Count, Is.EqualTo(5));
            Assert.That(CardLibrary.DeckFor(CardKind.Omen).Count, Is.EqualTo(4));
            Assert.That(CardLibrary.DeckFor(CardKind.Item).Count(id => id == "spare_walkie"), Is.EqualTo(2));
        }

        [Test]
        public void Every_deck_card_exists_with_its_kind()
        {
            foreach (var kind in new[] { CardKind.Event, CardKind.Item, CardKind.Omen })
            {
                foreach (var id in CardLibrary.DeckFor(kind))
                {
                    Assert.That(CardLibrary.Find(id)?.Kind, Is.EqualTo(kind), id);
                }
            }
        }

        [Test]
        public void Only_events_roll_dice()
        {
            foreach (var card in CardLibrary.All.Where(card => card.Kind != CardKind.Event))
            {
                Assert.That(card.RollTrait, Is.Null, card.Id);
                Assert.That(card.Outcomes.Count, Is.EqualTo(1), card.Id);
            }
        }

        [TestCase("static_burst", Trait.Knowledge, new[] { 0, 3 })]
        [TestCase("sagging_floor", Trait.Speed, new[] { 0, 3, 5 })]
        [TestCase("whispering_walls", Trait.Sanity, new[] { 0, 2, 4 })]
        [TestCase("jammed_cabinet", Trait.Might, new[] { 0, 3 })]
        [TestCase("faded_diary", Trait.Knowledge, new[] { 0, 3, 5 })]
        public void Event_rolls_the_planned_trait_and_thresholds(string id, Trait trait, int[] thresholds)
        {
            var card = CardLibrary.Find(id);

            Assert.That(card.RollTrait, Is.EqualTo(trait));
            Assert.That(card.Outcomes.Select(outcome => outcome.MinTotal), Is.EqualTo(thresholds));
        }

        [Test]
        public void Still_air_needs_no_dice()
        {
            Assert.That(CardLibrary.Find("still_air").RollTrait, Is.Null);
        }

        [Test]
        public void A_walkie_can_be_lost_and_regained()
        {
            var effects = CardLibrary.All.SelectMany(card => card.Outcomes).SelectMany(outcome => outcome.Effects).ToList();

            Assert.That(effects.Any(effect => effect.Kind == EffectKind.LoseWalkie), Is.True);
            Assert.That(effects.Any(effect => effect.Kind == EffectKind.GainWalkie), Is.True);
        }

        [Test]
        public void Unknown_id_is_not_found()
        {
            Assert.That(CardLibrary.Find("no_such_card"), Is.Null);
        }

        [TestCase(0, 0)]
        [TestCase(2, 0)]
        [TestCase(3, 1)]
        [TestCase(4, 1)]
        [TestCase(5, 2)]
        [TestCase(24, 2)]
        public void Outcome_is_the_highest_threshold_reached(int total, int expected)
        {
            Assert.That(CardLibrary.Find("sagging_floor").OutcomeIndexFor(total), Is.EqualTo(expected));
        }
    }
}
