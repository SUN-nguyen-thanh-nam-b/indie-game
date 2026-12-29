using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public sealed class FaceMotionTests
    {
        const float Frame = 1f / 60f;

        static void Run(FaceMotion face, float seconds, bool talking, Action each)
        {
            for (var time = 0f; time < seconds; time += Frame)
            {
                face.Step(Frame, talking);
                each();
            }
        }

        [Test]
        public void Eyes_shut_for_a_moment_every_few_seconds()
        {
            var face = new FaceMotion(1);
            int blinks = 0, shut = 0, frames = 0;
            var before = 0f;
            Run(face, 60f, false, () =>
            {
                blinks += face.Blink > 0.95f && before <= 0.95f ? 1 : 0;
                shut += face.Blink > 0.5f ? 1 : 0;
                frames++;
                before = face.Blink;
                Assert.That(face.Blink, Is.InRange(0f, 1f));
            });

            Assert.That(blinks, Is.InRange(10, 30));
            Assert.That(shut / (float)frames, Is.LessThan(0.06f));
        }

        [Test]
        public void Eyes_wander_but_never_far()
        {
            var face = new FaceMotion(1);
            float left = 0f, right = 0f;
            Run(face, 30f, false, () =>
            {
                left = Math.Min(left, face.LookX);
                right = Math.Max(right, face.LookX);
                Assert.That(face.LookX, Is.InRange(-1f, 1f));
                Assert.That(face.LookY, Is.InRange(-1f, 1f));
            });

            Assert.That(left, Is.LessThan(-0.2f));
            Assert.That(right, Is.GreaterThan(0.2f));
        }

        [Test]
        public void Mouth_moves_only_while_talking()
        {
            var face = new FaceMotion(1);
            Run(face, 5f, false, () => Assert.That(face.Mouth, Is.Zero));

            float least = 1f, most = 0f;
            Run(face, 3f, true, () =>
            {
                least = Math.Min(least, face.Mouth);
                most = Math.Max(most, face.Mouth);
            });
            Assert.That(most, Is.InRange(0.6f, 1f));
            Assert.That(least, Is.LessThan(0.2f));

            Run(face, 0.4f, false, () => { });
            Assert.That(face.Mouth, Is.LessThan(0.02f));
        }

        [Test]
        public void Two_people_do_not_blink_together()
        {
            var one = new FaceMotion(1);
            var other = new FaceMotion(2);
            var apart = false;
            Run(one, 20f, false, () =>
            {
                other.Step(Frame, false);
                apart |= Math.Abs(one.Blink - other.Blink) > 0.9f;
            });

            Assert.That(apart, Is.True);
        }
    }
}
