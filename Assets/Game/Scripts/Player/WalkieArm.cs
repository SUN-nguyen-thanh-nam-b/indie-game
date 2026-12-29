using UnityEngine;

namespace Game.Player
{
    /// <summary>Whether the right hand has the walkie-talkie: it takes it from the hip, and lets go of it there again.</summary>
    public sealed class WalkieArm
    {
        const string Layer = "Right arm";

        static readonly int AtMouth = Animator.StringToHash("RadioUp");
        static readonly int Aside = Animator.StringToHash("RadioAside");
        static readonly int AtHip = Animator.StringToHash("RadioHip");
        static readonly int Free = Animator.StringToHash("Free");
        static readonly int WalkieInHand = Animator.StringToHash("WalkieInHand");

        public bool Holds { get; private set; }

        /// <summary>A gesture in between changes nothing: the hand keeps what it has.</summary>
        public void Follow(Animator animator)
        {
            var layer = animator.GetLayerIndex(Layer);
            var now = animator.GetCurrentAnimatorStateInfo(layer).shortNameHash;
            var next = animator.IsInTransition(layer) ? animator.GetNextAnimatorStateInfo(layer).shortNameHash : 0;
            if (now == AtMouth || now == Aside || next == AtMouth || next == Aside)
            {
                Holds = true;
            }
            else if (now == AtHip || now == Free)
            {
                Holds = false;
            }

            animator.SetBool(WalkieInHand, Holds);
        }
    }
}
