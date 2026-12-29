using UnityEngine;

namespace Game.Core
{
    /// <summary>What the arms of a living player are busy with, and how quick their steps are.</summary>
    public static class SurvivorPose
    {
        /// <summary>Metres per second the clips are made for: walking any way, and running ahead.</summary>
        public const float WalkSpeed = 3f;
        public const float RunSpeed = 5f;

        /// <summary>Degrees per second of the clips that step around on the spot.</summary>
        public const float TurnSpeed = 150f;

        /// <summary>Seconds an arm takes from one pose to another.</summary>
        public const float ArmBlend = 0.2f;

        public static bool TorchUp(bool isOn, bool isGhost) => isOn && !isGhost;

        public static bool RadioUp(bool hasWalkie, bool transmitting, bool isGhost) => hasWalkie && transmitting && !isGhost;

        /// <param name="since">Seconds since the last word; the arm needs <see cref="ArmBlend"/> to come down.</param>
        public static bool WalkieInHand(bool talks, float since) => talks || since < ArmBlend;

        /// <summary>Up to the fastest clip the strides get longer; beyond it the same strides come quicker.</summary>
        public static float StepRate(Vector2 move)
        {
            var speed = move.magnitude;
            var ahead = speed > 0f ? Mathf.Max(0f, move.y / speed) : 0f;
            return Mathf.Max(1f, speed / Mathf.Lerp(WalkSpeed, RunSpeed, ahead));
        }
    }
}
