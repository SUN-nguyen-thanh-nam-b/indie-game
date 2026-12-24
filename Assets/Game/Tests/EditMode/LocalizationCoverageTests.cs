using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace Game.Tests.EditMode
{
    public sealed class LocalizationCoverageTests
    {
        static readonly string[] HudKeys =
        {
            "hud.container_open", "hud.container_take", "hud.container_swap", "hud.container_empty", "hud.pickup_have_walkie", "hud.omen_count", "effect.lose_walkie", "effect.gain_walkie",
            "hud.bag_slot_empty", "swap.title", "swap.keep", "hud.flashlight",
        };

        static StringTableCollection Collection => LocalizationEditorSettings.GetStringTableCollection("UI");

        static StringTable Table(string code) => (StringTable)Collection.GetTable(new LocaleIdentifier(code));

        static List<string> MissingIn(string code, IEnumerable<string> keys)
        {
            var table = Table(code);
            return keys.Where(key => string.IsNullOrWhiteSpace(table.GetEntry(key)?.LocalizedValue)).ToList();
        }

        [Test]
        public void Every_card_and_trait_key_has_vietnamese_and_english()
        {
            var keys = CardText.AllKeys().ToList();

            Assert.That(keys, Is.Not.Empty);
            Assert.That(MissingIn("vi", keys), Is.Empty);
            Assert.That(MissingIn("en", keys), Is.Empty);
        }

        [Test]
        public void Every_area_has_a_name()
        {
            var areas = new[] { "library", "study", "bathroom", "chapel", "stairs_upper", "gallery", "bedroom", "nursery", "sewing_room", "hall", "stairs_lower", "parlor", "kitchen", "dining_room", "pantry" }
                .Select(HauntText.AreaKey).ToList();
            Assert.That(MissingIn("vi", areas), Is.Empty);
            Assert.That(MissingIn("en", areas), Is.Empty);
        }

        [Test]
        public void Hud_keys_exist()
        {
            Assert.That(MissingIn("vi", HudKeys), Is.Empty);
            Assert.That(MissingIn("en", HudKeys), Is.Empty);
        }

        [Test]
        public void Keys_are_not_duplicated()
        {
            Assert.That(Collection.SharedData.Entries.Select(entry => entry.Key), Is.Unique);
            Assert.That(CardText.AllKeys(), Is.Unique);
            Assert.That(HauntText.AllKeys(), Is.Unique);
        }

        [Test]
        public void Every_haunt_key_has_vietnamese_and_english()
        {
            var keys = HauntText.AllKeys().ToList();

            Assert.That(keys, Is.Not.Empty);
            Assert.That(MissingIn("vi", keys), Is.Empty);
            Assert.That(MissingIn("en", keys), Is.Empty);
        }

        [Test]
        public void Haunt_keys_follow_the_naming_scheme()
        {
            var keys = HauntText.AllKeys().ToList();

            Assert.That(HauntText.TitleKey("walls_hunger"), Is.EqualTo("haunt.walls_hunger.title"));
            Assert.That(HauntText.HeroGoalKey("walls_hunger"), Is.EqualTo("haunt.walls_hunger.hero_goal"));
            Assert.That(HauntText.TraitorGoalKey("midnight_rite"), Is.EqualTo("haunt.midnight_rite.traitor_goal"));
            Assert.That(HauntText.WinnerKey(HauntWinner.Heroes), Is.EqualTo("result.heroes"));
            Assert.That(HauntText.WinnerKey(HauntWinner.Traitor), Is.EqualTo("result.traitor"));
            Assert.That(HauntText.WinnerKey(HauntWinner.Monsters), Is.EqualTo("result.monsters"));
            Assert.That(keys, Has.Member("haunt.midnight_rite.traitor_goal"));
            Assert.That(keys, Has.No.Member("haunt.walls_hunger.traitor_goal"));
            Assert.That(keys, Has.Member("hud.boss_health"));
            Assert.That(keys, Has.Member("result.leave"));
        }

        [Test]
        public void Card_keys_follow_the_naming_scheme()
        {
            Assert.That(CardText.TitleKey("tonic"), Is.EqualTo("card.tonic.title"));
            Assert.That(CardText.BodyKey("tonic"), Is.EqualTo("card.tonic.body"));
            Assert.That(CardText.ResultKey("faded_diary", 2), Is.EqualTo("card.faded_diary.result2"));
            Assert.That(CardText.TraitKey(Trait.Knowledge), Is.EqualTo("trait.knowledge"));
        }

        [Test]
        public void Only_events_have_result_keys()
        {
            var keys = CardText.AllKeys().ToList();

            Assert.That(keys, Has.Member("card.faded_diary.result2"));
            Assert.That(keys, Has.Member("card.still_air.result0"));
            Assert.That(keys, Has.No.Member("card.tonic.result0"));
            Assert.That(keys, Has.Member("trait.might"));
        }
    }
}
