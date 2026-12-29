using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class SurvivorPoseTests
    {
        [TestCase(true, false, true)]
        [TestCase(false, false, false)]
        [TestCase(true, true, false)]
        public void Torch_is_up_while_it_shines_for_the_living(bool isOn, bool isGhost, bool up)
        {
            Assert.That(SurvivorPose.TorchUp(isOn, isGhost), Is.EqualTo(up));
        }

        [TestCase(true, true, false, true)]
        [TestCase(true, false, false, false)]
        [TestCase(false, true, false, false)]
        [TestCase(true, true, true, false)]
        public void Walkie_is_at_the_mouth_while_talking_into_one(bool hasWalkie, bool transmitting, bool isGhost, bool up)
        {
            Assert.That(SurvivorPose.RadioUp(hasWalkie, transmitting, isGhost), Is.EqualTo(up));
        }

        [TestCase(true, 0f, true)]
        [TestCase(false, 0.1f, true)]
        [TestCase(false, 0.3f, false)]
        public void Walkie_stays_in_the_hand_until_the_arm_is_down(bool talks, float since, bool inHand)
        {
            Assert.That(SurvivorPose.WalkieInHand(talks, since), Is.EqualTo(inHand));
        }

        [TestCase(0f, 0f, 1f)]
        [TestCase(0f, 3f, 1f)]
        [TestCase(0f, 5f, 1f)]
        [TestCase(0f, 6f, 1.2f)]
        [TestCase(3f, 0f, 1f)]
        [TestCase(-6f, 0f, 2f)]
        [TestCase(0f, -4.5f, 1.5f)]
        public void Steps_only_get_quicker_beyond_the_fastest_clip(float right, float forward, float rate)
        {
            Assert.That(SurvivorPose.StepRate(new Vector2(right, forward)), Is.EqualTo(rate).Within(0.001f));
        }
    }
}
