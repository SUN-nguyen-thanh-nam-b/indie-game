using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class LeverRulesTests
    {
        static readonly LeverState Up = new(0, 0, 0, false);

        [Test]
        public void Pulled_lever_stays_down_five_seconds()
        {
            var s = LeverRules.Pull(Up, 10);
            Assert.That((LeverRules.IsDown(s, 14.9), LeverRules.IsDown(s, 15)), Is.EqualTo((true, false)));
        }

        [Test]
        public void Down_lever_cannot_be_pulled_again_until_it_springs_up()
        {
            var s = LeverRules.Pull(Up, 10);
            Assert.That((LeverRules.CanPull(s, 12, true, false), LeverRules.CanPull(s, 15, true, false)), Is.EqualTo((false, true)));
        }

        [Test]
        public void Ghost_pulls_only_a_summoned_lever() =>
            Assert.That((LeverRules.CanPull(Up, 0, true, true), LeverRules.CanPull(LeverRules.Summon(Up), 0, true, true)), Is.EqualTo((false, true)));

        [Test]
        public void Traitor_ghost_cannot_pull() => Assert.That(LeverRules.CanPull(LeverRules.Summon(Up), 0, false, true), Is.False);

        [Test]
        public void Jam_lifts_a_down_lever_and_holds_fifteen_seconds()
        {
            var s = LeverRules.Jam(LeverRules.Pull(Up, 10), 11, true);
            Assert.That((LeverRules.IsDown(s, 11), LeverRules.CanPull(s, 25.9, true, false), LeverRules.CanPull(s, 26, true, false)), Is.EqualTo((false, false, true)));
        }

        [Test]
        public void Lever_can_be_jammed_again_only_after_thirty_seconds()
        {
            var s = LeverRules.Jam(Up, 0, true);
            Assert.That((LeverRules.IsJammed(LeverRules.Jam(s, 29, true), 29.5), LeverRules.IsJammed(LeverRules.Jam(s, 30, true), 30.5)), Is.EqualTo((false, true)));
        }

        [Test]
        public void Dead_traitor_cannot_jam() => Assert.That(LeverRules.IsJammed(LeverRules.Jam(Up, 0, false), 1), Is.False);

        [Test]
        public void Unjam_frees_the_lever_at_once() =>
            Assert.That(LeverRules.CanPull(LeverRules.Unjam(LeverRules.Jam(Up, 0, true)), 1, true, false), Is.True);
    }
}
