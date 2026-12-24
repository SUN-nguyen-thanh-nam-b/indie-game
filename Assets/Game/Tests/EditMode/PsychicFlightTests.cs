using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class PsychicFlightTests
    {
        [Test]
        public void Flight_moves_at_bolt_speed()
        {
            var position = Vector3.zero;
            var state = PsychicFlight.Advance(ref position, new Vector3(0, 0, 10), true, 0.1f);

            Assert.That(state, Is.EqualTo(FlightState.Flying));
            Assert.That(position.z, Is.EqualTo(0.9f).Within(1e-4f));
            Assert.That(position.x, Is.EqualTo(0f).Within(1e-4f));
        }

        [Test]
        public void Flight_arrives_within_half_a_metre()
        {
            var near = new Vector3(0, 0, 9.6f);
            Assert.That(PsychicFlight.Advance(ref near, new Vector3(0, 0, 10), true, 0.01f), Is.EqualTo(FlightState.Arrived));

            var stepIn = new Vector3(0, 0, 9.3f);
            Assert.That(PsychicFlight.Advance(ref stepIn, new Vector3(0, 0, 10), true, 0.1f), Is.EqualTo(FlightState.Arrived));
        }

        [Test]
        public void Flight_fizzles_when_the_target_is_gone()
        {
            var position = new Vector3(1, 2, 3);
            Assert.That(PsychicFlight.Advance(ref position, new Vector3(0, 0, 10), false, 0.1f), Is.EqualTo(FlightState.Fizzled));
            Assert.That(position, Is.EqualTo(new Vector3(1, 2, 3)));
        }

        [Test]
        public void Flight_follows_a_moving_target()
        {
            var position = Vector3.zero;
            PsychicFlight.Advance(ref position, new Vector3(0, 0, 10), true, 0.1f);
            var before = position;
            PsychicFlight.Advance(ref position, new Vector3(10, 0, 0.9f), true, 0.1f);

            Assert.That((position - before).normalized.x, Is.GreaterThan(0.99f));
        }
    }
}
