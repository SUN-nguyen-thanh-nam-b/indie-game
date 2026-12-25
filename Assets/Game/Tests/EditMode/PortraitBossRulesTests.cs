using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class PortraitBossRulesTests
    {
        const float Step = 0.1f;

        static GazeState Run(GazeState s, bool lit, double from, double seconds)
        {
            for (var i = 1; i <= (int)System.Math.Round(seconds / Step); i++)
            {
                s = PortraitBossRules.Think(s, lit, from + i * Step, Step);
            }

            return s;
        }

        static float SpeedAt(GazeState s, double now) => PortraitBossRules.Speed(s, now, 3f);

        [Test]
        public void Light_holds_the_boss_still()
        {
            var s = Run(PortraitBossRules.Start, true, 0, 4.5);
            Assert.That((s.Held, SpeedAt(s, 4.5)), Is.EqualTo((true, 0f)));
        }

        [Test]
        public void Unlit_boss_walks_at_its_normal_speed()
        {
            var s = Run(PortraitBossRules.Start, false, 0, 1);
            Assert.That((s.Held, SpeedAt(s, 1)), Is.EqualTo((false, 3f)));
        }

        [Test]
        public void Five_seconds_of_light_break_the_hold()
        {
            var before = Run(PortraitBossRules.Start, true, 0, 4.9);
            var after = Run(before, true, 4.9, 0.2);
            Assert.That((before.Held, after.Held, PortraitBossRules.BrokeFree(before, after)), Is.EqualTo((true, false, true)));
        }

        [Test]
        public void After_breaking_free_light_does_nothing_for_six_seconds()
        {
            var free = Run(PortraitBossRules.Start, true, 0, 5.1);
            Assert.That(free.ImmuneUntil, Is.EqualTo(11).Within(0.15));
            Assert.That(Run(free, true, 5.1, 5.5).Held, Is.False);
            Assert.That(Run(free, true, 5.1, 6.5).Held, Is.True);
        }

        [Test]
        public void Breaking_free_rushes_for_three_seconds()
        {
            var free = Run(PortraitBossRules.Start, true, 0, 5.1);
            Assert.That((SpeedAt(free, 5.2), SpeedAt(free, 7.8), SpeedAt(free, 8.2)), Is.EqualTo((4.5f, 4.5f, 3f)));
        }

        [Test]
        public void Beam_slipping_off_early_rushes_but_light_still_holds_it()
        {
            var held = Run(PortraitBossRules.Start, true, 0, 1);
            var loose = Run(held, false, 1, 0.1);
            Assert.That((loose.Held, SpeedAt(loose, 1.2), SpeedAt(loose, 4.2)), Is.EqualTo((false, 4.5f, 3f)));
            Assert.That(PortraitBossRules.BrokeFree(held, loose), Is.False);
            Assert.That(Run(loose, true, 1.1, 0.1).Held, Is.True);
        }

        [Test]
        public void Rush_does_not_restart_while_it_stays_dark()
        {
            var loose = Run(Run(PortraitBossRules.Start, true, 0, 1), false, 1, 3.5);
            Assert.That(SpeedAt(loose, 4.5), Is.EqualTo(3f));
        }

        [Test]
        public void Stare_fades_in_the_dark_and_never_goes_below_zero()
        {
            var held = Run(PortraitBossRules.Start, true, 0, 4);
            Assert.That(Run(held, false, 4, 2).Stared, Is.EqualTo(3f).Within(0.15f));
            Assert.That(Run(held, false, 4, 20).Stared, Is.EqualTo(0f));
        }

        [Test]
        public void Flicking_the_light_cannot_hold_it_forever()
        {
            var s = PortraitBossRules.Start;
            var broke = false;
            for (var second = 0; second < 30 && !broke; second++)
            {
                var next = Run(s, second % 2 == 0, second, 1);
                broke = next.ImmuneUntil > s.ImmuneUntil;
                s = next;
            }

            Assert.That(broke, Is.True);
        }

        [TestCase(1, 1)]
        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(5, 3)]
        public void One_shade_for_every_two_heroes(int heroes, int shades) => Assert.That(PortraitBossRules.ShadeCount(heroes), Is.EqualTo(shades));
    }
}
