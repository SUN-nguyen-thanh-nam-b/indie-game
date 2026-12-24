using System;

namespace Game.Core
{
    public enum VoiceTarget
    {
        Proximity,
        ProximityAndRadio,
        Ghost,
        Silent,
    }

    public readonly struct VoiceRoute : IEquatable<VoiceRoute>
    {
        public VoiceRoute(bool inRadio, bool inGhost, VoiceTarget transmit)
        {
            InRadio = inRadio;
            InGhost = inGhost;
            Transmit = transmit;
        }

        public bool InRadio { get; }
        public bool InGhost { get; }
        public VoiceTarget Transmit { get; }

        public bool Equals(VoiceRoute other)
        {
            return InRadio == other.InRadio && InGhost == other.InGhost && Transmit == other.Transmit;
        }

        public override bool Equals(object obj)
        {
            return obj is VoiceRoute other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(InRadio, InGhost, Transmit);
        }

        public override string ToString()
        {
            return $"radio={InRadio} ghost={InGhost} transmit={Transmit}";
        }
    }

    public static class VoiceRouting
    {
        public static VoiceRoute Resolve(bool hasWalkie, bool pushToTalkHeld, bool isGhost, bool isSilenced = false)
        {
            if (isSilenced)
            {
                return new VoiceRoute(false, false, VoiceTarget.Silent);
            }

            if (isGhost)
            {
                return new VoiceRoute(false, true, VoiceTarget.Ghost);
            }

            var talking = hasWalkie && pushToTalkHeld;
            return new VoiceRoute(hasWalkie, false, talking ? VoiceTarget.ProximityAndRadio : VoiceTarget.Proximity);
        }
    }
}
