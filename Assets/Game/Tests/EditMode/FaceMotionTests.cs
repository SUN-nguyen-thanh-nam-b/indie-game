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

        static float Widest(FaceMotion face) => Math.Max(face.Open, Math.Max(face.Wide, face.Round));

        [Test]
        public void Mouth_moves_only_while_talking()
        {
            var face = new FaceMotion(1);
            Run(face, 5f, false, () => Assert.That(Widest(face), Is.Zero));

            float least = 1f, most = 0f;
            Run(face, 3f, true, () =>
            {
                least = Math.Min(least, Widest(face));
                most = Math.Max(most, Widest(face));
                Assert.That(face.Open + face.Wide + face.Round, Is.InRange(0f, 1f));
            });
            Assert.That(most, Is.InRange(0.6f, 1f));
            Assert.That(least, Is.LessThan(0.2f));

            Run(face, 0.4f, false, () => { });
            Assert.That(Widest(face), Is.LessThan(0.02f));
        }

        [Test]
        public void Talking_changes_the_shape_of_the_mouth()
        {
            var face = new FaceMotion(1);
            int open = 0, wide = 0, round = 0, changes = 0, last = 0;
            Run(face, 6f, true, () =>
            {
                var most = Widest(face);
                if (most < 0.3f)
                {
                    return;
                }

                var now = most == face.Open ? 1 : most == face.Wide ? 2 : 3;
                open += now == 1 ? 1 : 0;
                wide += now == 2 ? 1 : 0;
                round += now == 3 ? 1 : 0;
                changes += now != last ? 1 : 0;
                last = now;
            });

            Assert.That(new[] { open, wide, round }, Has.All.GreaterThan(15));
            Assert.That(changes, Is.GreaterThan(10));
        }

        [Test]
        public void Head_and_brows_go_along_with_the_words()
        {
            var face = new FaceMotion(1);
            Run(face, 5f, false, () => Assert.That((face.Nod, face.Tilt, face.Brows), Is.EqualTo((0f, 0f, 0f))));

            float down = 0f, up = 0f, tilt = 0f, brows = 0f, jump = 0f, before = 0f;
            Run(face, 8f, true, () =>
            {
                Assert.That(Math.Abs(face.Nod), Is.LessThanOrEqualTo(1f));
                Assert.That(Math.Abs(face.Tilt), Is.LessThanOrEqualTo(1f));
                Assert.That(face.Brows, Is.InRange(0f, 1f));
                (down, up) = (Math.Max(down, face.Nod), Math.Min(up, face.Nod));
                tilt = Math.Max(tilt, Math.Abs(face.Tilt));
                brows = Math.Max(brows, face.Brows);
                jump = Math.Max(jump, Math.Abs(face.Nod - before));
                before = face.Nod;
            });
            Assert.That(down - up, Is.GreaterThan(0.8f));
            Assert.That(tilt, Is.GreaterThan(0.3f));
            Assert.That(brows, Is.GreaterThan(0.5f));
            Assert.That(jump, Is.LessThan(0.2f), "in one frame");

            Run(face, 2f, false, () => { });
            Assert.That((face.Nod, face.Tilt, face.Brows), Is.EqualTo((0f, 0f, 0f)));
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
