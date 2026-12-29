using System;

namespace Game.Core
{
    /// <summary>How back, neck and head share a look up or down, in degrees; down is positive.</summary>
    public readonly struct LookBend
    {
        /// <summary>The torch clips of tools/blender/characters/clip_table.py leave these shares to the back.</summary>
        const float Stoop = 0.35f;
        const float Arch = 0.2f;
        const float NeckShare = 0.4f;
        const float NeckAndHead = 55f;

        public readonly float Back;
        public readonly float Neck;
        public readonly float Head;

        LookBend(float back, float above)
        {
            Back = back;
            Neck = above * NeckShare;
            Head = above - Neck;
        }

        public static LookBend For(float pitch)
        {
            var back = pitch * (pitch > 0f ? Stoop : Arch);
            return new LookBend(back, Math.Clamp(pitch - back, -NeckAndHead, NeckAndHead));
        }
    }
}
