using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class TraitorFormsTests
    {
        static readonly OutfitSlot[] Slots = (OutfitSlot[])Enum.GetValues(typeof(OutfitSlot));

        static IEnumerable<string> Formless => HauntScenarios.All.Where(scenario => scenario.HasTraitor && scenario.Id != HauntScenarios.UnwittingHeir)
            .Select(scenario => scenario.Id);

        static IEnumerable<string> WithoutTraitor => HauntScenarios.All.Where(scenario => !scenario.HasTraitor).Select(scenario => scenario.Id);

        static IEnumerable<string> People => CharacterRoster.All.Select(character => character.Id);

        static TraitorForm Heir()
        {
            var form = TraitorForms.For(HauntScenarios.UnwittingHeir);
            Assert.That(form, Is.Not.Null, "the heir has no form");
            return form;
        }

        static string[] Items(Outfit outfit) => Slots.Select(outfit.Item).ToArray();

        [TestCase(HauntPhase.Exploring, true, true, false, false)]
        [TestCase(HauntPhase.Haunt, true, true, false, true)]
        [TestCase(HauntPhase.Haunt, false, true, false, false)]
        [TestCase(HauntPhase.Haunt, true, false, false, false)]
        [TestCase(HauntPhase.Haunt, true, true, true, false)]
        [TestCase(HauntPhase.Ended, true, true, false, true)]
        public void Form_is_worn_by_a_living_traitor(HauntPhase phase, bool traitor, bool here, bool falling, bool worn)
        {
            Assert.That(TraitorForms.IsWorn(phase, traitor, here, falling), Is.EqualTo(worn));
        }

        [Test]
        public void Seven_haunts_still_wait_for_a_form() => Assert.That(Formless.Count(), Is.EqualTo(7));

        [TestCaseSource(nameof(Formless))]
        [TestCaseSource(nameof(WithoutTraitor))]
        [TestCase("")]
        public void Scenarios_without_a_form_keep_the_dark_look(string scenario)
        {
            Assert.That(TraitorForms.For(scenario), Is.Null);
        }

        [Test]
        public void Heir_changes_with_every_order_done()
        {
            var form = Heir();

            Assert.That(form.Id, Is.EqualTo(HauntScenarios.UnwittingHeir));
            Assert.That(form.Stages, Is.EqualTo(HeirRules.Orders));
            var stages = Enumerable.Range(0, form.Stages).Select(stage => string.Join(" ", Items(form.Outfit(CharacterRoster.All[0], stage))));
            Assert.That(stages.Distinct().Count(), Is.EqualTo(form.Stages));
        }

        [TestCase(-1, 0)]
        [TestCase(3, 2)]
        [TestCase(99, 2)]
        public void Stage_out_of_range_is_the_nearest_one(int stage, int nearest)
        {
            var (form, who) = (Heir(), CharacterRoster.All[0]);

            Assert.That(Items(form.Outfit(who, stage)), Is.EqualTo(Items(form.Outfit(who, nearest))));
        }

        [TestCaseSource(nameof(People))]
        public void Everybody_can_be_drawn_in_every_stage_of_the_form(string id)
        {
            var (form, who) = (Heir(), CharacterRoster.For(id));
            for (var stage = 0; stage < form.Stages; stage++)
            {
                var outfit = form.Outfit(who, stage);
                Assert.That(Wardrobe.Catalog.Missing(who, outfit), Is.Empty);
                Assert.That(Items(Wardrobe.Catalog.Wearable(who, outfit)), Is.EqualTo(Items(outfit)), "nothing gives way to another piece");
            }
        }
    }
}
