using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class EchoBossRulesTests
    {
        static readonly (ulong, Vector3)[] One = { (1UL, new Vector3(5, 0, 0)) };

        [Test]
        public void Waiting_boss_wakes_for_someone_within_eight_metres() =>
            Assert.That(EchoBossRules.Think(new EchoState(EchoMode.Waiting, 0, 0, -99), Vector3.zero, One, null, 1).Mode, Is.EqualTo(EchoMode.Chasing));

        [Test]
        public void Waiting_boss_stays_put_while_everyone_is_far() =>
            Assert.That(EchoBossRules.Think(new EchoState(EchoMode.Waiting, 0, 0, -99), Vector3.zero, new[] { (1UL, new Vector3(9, 0, 0)) }, null, 29).Mode, Is.EqualTo(EchoMode.Waiting));

        [Test]
        public void Waiting_boss_hunts_the_nearest_after_thirty_seconds()
        {
            var far = new[] { (1UL, new Vector3(40, 0, 0)), (2UL, new Vector3(30, 0, 0)) };
            var s = EchoBossRules.Think(new EchoState(EchoMode.Waiting, 0, 0, -99), Vector3.zero, far, null, 30);
            Assert.That((s.Mode, s.Target), Is.EqualTo((EchoMode.Hunting, 2UL)));
        }

        [Test]
        public void Hunt_does_not_give_up_until_it_closes_in()
        {
            var hunt = new EchoState(EchoMode.Hunting, 1, 0, -99);
            Assert.That(EchoBossRules.Think(hunt, Vector3.zero, new[] { (1UL, new Vector3(40, 0, 0)) }, null, 5).Mode, Is.EqualTo(EchoMode.Hunting));
            Assert.That(EchoBossRules.Think(hunt, Vector3.zero, new[] { (1UL, new Vector3(20, 0, 0)) }, null, 5).Mode, Is.EqualTo(EchoMode.Chasing));
        }

        [Test]
        public void Chase_gives_up_past_twenty_five_metres() =>
            Assert.That(EchoBossRules.Think(new EchoState(EchoMode.Chasing, 1, 0, -99), Vector3.zero, new[] { (1UL, new Vector3(25.1f, 0, 0)) }, null, 5),
                Is.EqualTo(new EchoState(EchoMode.Waiting, 0, 5, -99)));

        [Test]
        public void Chase_target_gone_returns_to_waiting() =>
            Assert.That(EchoBossRules.Think(new EchoState(EchoMode.Chasing, 9, 0, -99), Vector3.zero, One, null, 5).Mode, Is.EqualTo(EchoMode.Waiting));

        [Test]
        public void Radio_press_teleports_and_winds_up()
        {
            var s = EchoBossRules.Think(new EchoState(EchoMode.Waiting, 0, 0, -99), Vector3.zero, new[] { (1UL, new Vector3(50, 0, 0)) }, (1UL, 10), 10);
            Assert.That((s.Mode, s.Target, s.LastTeleportAt), Is.EqualTo((EchoMode.WindingUp, 1UL, 10d)));
        }

        [Test]
        public void Second_press_within_ten_seconds_only_redirects() =>
            Assert.That(EchoBossRules.Think(new EchoState(EchoMode.Chasing, 1, 0, 5), Vector3.zero, new[] { (1UL, Vector3.one), (2UL, new Vector3(60, 0, 0)) }, (2UL, 14), 14),
                Is.EqualTo(new EchoState(EchoMode.Hunting, 2, 14, 5)));

        [Test]
        public void Wind_up_ends_after_one_second() =>
            Assert.That(EchoBossRules.Think(new EchoState(EchoMode.WindingUp, 1, 10, 10), Vector3.zero, One, null, 11).Mode, Is.EqualTo(EchoMode.Chasing));

        [Test]
        public void Lost_target_while_winding_up_returns_to_waiting() =>
            Assert.That(EchoBossRules.Think(new EchoState(EchoMode.WindingUp, 9, 10, 10), Vector3.zero, One, null, 10.5).Mode, Is.EqualTo(EchoMode.Waiting));

        [Test]
        public void Teleport_lands_two_metres_from_the_presser_towards_the_boss() =>
            Assert.That(EchoBossRules.TeleportPoint(new Vector3(0, 5, 0), new Vector3(10, 0, 0)), Is.EqualTo(new Vector3(8, 0, 0)));

        [Test]
        public void Teleport_onto_the_presser_steps_back() =>
            Assert.That(EchoBossRules.TeleportPoint(new Vector3(3, 4, 3), new Vector3(3, 0, 3)), Is.EqualTo(new Vector3(3, 0, 1)));
    }
}
