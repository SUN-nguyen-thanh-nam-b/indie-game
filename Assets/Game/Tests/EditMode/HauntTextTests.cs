using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class HauntTextTests
    {
        [Test]
        public void Ending_keys_follow_the_winner()
        {
            Assert.That(HauntText.EndingKey("the_last_seance", HauntWinner.Monsters), Is.EqualTo("haunt.the_last_seance.lose_heroes"));
            Assert.That(HauntText.EndingKey("the_last_seance", HauntWinner.Heroes), Is.EqualTo("haunt.the_last_seance.win_heroes"));
        }

        [Test]
        public void Old_scenarios_have_no_ending_line() =>
            Assert.That(HauntText.EndingKey("walls_hunger", HauntWinner.Heroes), Is.Null);

        [Test]
        public void Only_the_hall_clock_brings_people_back_on_a_chime() =>
            Assert.That((HauntText.ReturnKey("count_in_the_dark"), HauntText.ReturnKey("the_masters_keeper")), Is.EqualTo(("hud.return_wait", "hud.return_soon")));

        [Test]
        public void Area_keys_use_the_room_id() => Assert.That(HauntText.AreaKey("nursery"), Is.EqualTo("area.nursery"));

        [Test]
        public void Portrait_gaze_says_when_the_boss_breaks_free() =>
            Assert.That(HauntText.AllKeys(), Is.SupersetOf(new[] { "haunt.portrait_gaze.boss_free", "haunt.portrait_gaze.win_heroes", "haunt.portrait_gaze.lose_heroes" }));

        [Test]
        public void Scenario_keys_include_endings_and_are_listed_in_all_keys()
        {
            var keys = HauntText.ScenarioKeys("the_last_seance").ToList();
            Assert.That(keys, Has.Member("haunt.the_last_seance.win_heroes").And.Member("haunt.the_last_seance.relit"));
            Assert.That(HauntText.AllKeys(), Is.SupersetOf(keys));
        }
    }
}
