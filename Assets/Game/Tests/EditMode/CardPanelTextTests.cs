using System.Linq;
using Game.Core;
using Game.UI;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class CardPanelTextTests
    {
        static string Key(string key) => $"<{key}>";

        static CardDefinition Card(string id) => CardLibrary.Find(id);

        [Test]
        public void Dice_line_shows_trait_faces_and_total()
        {
            var line = CardPanelText.DiceLine(Card("faded_diary"), new[] { 2, 3, 0, 0 }, Key);

            Assert.That(line, Is.EqualTo("<trait.knowledge>: 2 3 0 0 = 5"));
        }

        [Test]
        public void Card_without_dice_has_no_dice_line()
        {
            Assert.That(CardPanelText.DiceLine(Card("still_air"), new int[0], Key), Is.Empty);
        }

        [Test]
        public void Trait_loss_shows_a_minus_sign()
        {
            var line = CardPanelText.EffectsLine(Card("whispering_walls").Outcomes[0], Key);

            Assert.That(line, Is.EqualTo("<trait.sanity> −2"));
        }

        [Test]
        public void Trait_gain_shows_a_plus_sign()
        {
            Assert.That(CardPanelText.EffectsLine(Card("faded_diary").Outcomes[2], Key), Is.EqualTo("<trait.knowledge> +2"));
        }

        [Test]
        public void Walkie_loss_shows_its_text()
        {
            Assert.That(CardPanelText.EffectsLine(Card("static_burst").Outcomes[0], Key), Is.EqualTo("<effect.lose_walkie>"));
        }

        [Test]
        public void Outcome_without_effects_shows_nothing()
        {
            Assert.That(CardPanelText.EffectsLine(Card("sagging_floor").Outcomes[1], Key), Is.Empty);
        }

        [Test]
        public void Event_keys_include_roll_trait_result_and_effects()
        {
            var keys = CardPanelText.KeysFor(Card("static_burst"), 0).ToList();

            Assert.That(keys, Is.EquivalentTo(new[]
            {
                "card.static_burst.title", "card.static_burst.body", "trait.knowledge",
                "card.static_burst.result0", "effect.lose_walkie",
            }));
        }

        [Test]
        public void Item_keys_have_no_result_line()
        {
            var keys = CardPanelText.KeysFor(Card("tonic"), 0).ToList();

            Assert.That(keys, Is.EquivalentTo(new[] { "card.tonic.title", "card.tonic.body", "trait.might" }));
        }

        [Test]
        public void Planchette_keys_name_the_psychic_attack()
        {
            var keys = CardPanelText.KeysFor(Card("planchette"), 0).ToList();

            Assert.That(keys, Is.EquivalentTo(new[] { "card.planchette.title", "card.planchette.body", "effect.psychic_attack" }));
        }
    }
}
