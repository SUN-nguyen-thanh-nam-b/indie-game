using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class FeetTurnTests
    {
        const float Frame = 1f / 60f;

        static void Run(FeetTurn feet, float seconds, float yaw, bool moving, Action each = null)
        {
            for (var time = 0f; time < seconds; time += Frame)
            {
                feet.Step(Frame, yaw, moving);
                each?.Invoke();
            }
        }

        static FeetTurn Facing(float yaw)
        {
            var feet = new FeetTurn();
            feet.Step(Frame, yaw, false);
            return feet;
        }

        [Test]
        public void Starts_with_the_feet_under_the_body()
        {
            Assert.That(Facing(250f).Twist, Is.Zero);
        }

        [Test]
        public void A_small_look_aside_leaves_the_feet_where_they_are()
        {
            var feet = Facing(0f);

            Run(feet, 0.3f, 30f, false, () => Assert.That(feet.Speed, Is.Zero));
            Assert.That(feet.Twist, Is.EqualTo(30f).Within(0.01f));
        }

        [TestCase(80f, 1f)]
        [TestCase(-80f, -1f)]
        public void A_big_turn_brings_the_feet_along(float yaw, float side)
        {
            var feet = Facing(0f);
            feet.Step(Frame, yaw, false);

            Assert.That(Math.Sign(feet.Speed), Is.EqualTo(Math.Sign(side)));
            Run(feet, 1.5f, yaw, false);
            Assert.That(feet.Twist, Is.Zero);
            Assert.That(feet.Speed, Is.Zero);
        }

        [Test]
        public void Nobody_stands_twisted_for_long()
        {
            var feet = Facing(0f);

            Run(feet, 3f, 30f, false);
            Assert.That(feet.Twist, Is.Zero);
        }

        [Test]
        public void Walking_straightens_the_body_without_turning_steps()
        {
            var feet = Facing(0f);

            Run(feet, 0.5f, 40f, true, () => Assert.That(feet.Speed, Is.Zero));
            Assert.That(feet.Twist, Is.LessThan(1f));
        }

        [Test]
        public void A_spin_never_wrings_the_body()
        {
            var feet = Facing(0f);
            var yaw = 0f;
            for (var i = 0; i < 120; i++)
            {
                yaw = (yaw + 25f) % 360f;
                feet.Step(Frame, yaw, false);
                Assert.That(Math.Abs(feet.Twist), Is.LessThanOrEqualTo(FeetTurn.MostTwist));
            }
        }

        [Test]
        public void Turning_past_north_is_a_small_turn()
        {
            var feet = Facing(350f);
            feet.Step(Frame, 10f, false);

            Assert.That(feet.Twist, Is.EqualTo(20f).Within(0.01f));
        }

        [Test]
        public void After_coming_back_the_feet_are_under_the_body_again()
        {
            var feet = Facing(0f);
            feet.Step(Frame, 40f, false);
            feet.Reset();
            feet.Step(Frame, 200f, false);

            Assert.That(feet.Twist, Is.Zero);
        }
    }
}
