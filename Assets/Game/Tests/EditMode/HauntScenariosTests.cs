using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HauntScenariosTests
    {
        [Test]
        public void Scenarios_and_who_has_a_traitor()
        {
            Assert.That(HauntScenarios.All.Select(s => s.Id), Is.EquivalentTo(new[] { "walls_hunger", "midnight_rite", "the_last_seance", "nannys_lullaby", "count_in_the_dark", "echo_in_the_wire", "false_frequency", "portrait_gaze", "shepherd_of_shades", "caught_in_the_beam", "wexley_twins", "the_masters_keeper", "last_way_out", "the_lamplighter", "the_unwitting_heir", "the_sleepwalker", "hush_house" }));
            Assert.That(HauntScenarios.Find("last_way_out")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("the_lamplighter")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("the_unwitting_heir")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("the_sleepwalker")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("hush_house")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("wexley_twins")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("the_masters_keeper")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("shepherd_of_shades")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("caught_in_the_beam")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("portrait_gaze")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("false_frequency")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("echo_in_the_wire")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("count_in_the_dark")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("nannys_lullaby")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("the_last_seance")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("walls_hunger")?.HasTraitor, Is.False);
            Assert.That(HauntScenarios.Find("midnight_rite")?.HasTraitor, Is.True);
            Assert.That(HauntScenarios.Find("no_such_haunt"), Is.Null);
        }

        [Test]
        public void Existing_scenarios_keep_physical_bosses()
        {
            Assert.That(HauntScenarios.Find("walls_hunger")?.BossAttack, Is.EqualTo(AttackKind.Physical));
            Assert.That(HauntScenarios.Find("midnight_rite")?.BossAttack, Is.EqualTo(AttackKind.Physical));
            Assert.That(new HauntScenario("psychic_test", false, AttackKind.Psychic).BossAttack, Is.EqualTo(AttackKind.Psychic));
        }

        [Test]
        public void Last_seance_boss_is_psychic_with_ending_lines()
        {
            Assert.That(HauntScenarios.Find("the_last_seance")?.BossAttack, Is.EqualTo(AttackKind.Psychic));
            Assert.That(HauntScenarios.Find("the_last_seance")?.HasEndingLines, Is.True);
            Assert.That(HauntScenarios.Find("walls_hunger")?.HasEndingLines, Is.False);
        }

        [Test]
        public void Boss_health_shows_under_the_name_each_scenario_gives_it()
        {
            var shown = HauntScenarios.All.Where(s => s.BossHealthKey != null).ToDictionary(s => s.Id, s => s.BossHealthKey);

            Assert.That(shown, Is.EquivalentTo(new Dictionary<string, string>
            {
                ["walls_hunger"] = "hud.boss_health",
                ["echo_in_the_wire"] = "hud.echo_health",
                ["portrait_gaze"] = "hud.portrait_health",
                ["the_masters_keeper"] = "hud.wexley_health",
                ["last_way_out"] = "hud.crane_health",
            }));
            Assert.That(HauntText.AllKeys(), Is.SupersetOf(shown.Values));
        }

        [Test]
        public void Solo_player_never_gets_a_traitor_scenario()
        {
            var picked = Enumerable.Range(1, 80).Select(seed => HauntScenarios.Pick(1, new System.Random(seed)));

            Assert.That(picked.Select(s => s.HasTraitor), Is.All.False);
        }

        [Test]
        public void Every_scenario_comes_up_with_a_group()
        {
            var picked = Enumerable.Range(1, 200).Select(seed => HauntScenarios.Pick(3, new System.Random(seed)).Id).Distinct();

            Assert.That(picked, Is.EquivalentTo(HauntScenarios.All.Select(s => s.Id)));
        }
    }
}
