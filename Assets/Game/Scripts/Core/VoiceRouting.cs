using System;

namespace Game.Core
{
    public enum VoiceTarget
    {
        Proximity,
        ProximityAndRadio,
    }

    public readonly struct VoiceRoute : IEquatable<VoiceRoute>
    {
        public VoiceRoute(bool inRadio, VoiceTarget transmit)
        {
            InRadio = inRadio;
            Transmit = transmit;
        }

        public bool InRadio { get; }
        public VoiceTarget Transmit { get; }

        public bool Equals(VoiceRoute other)
        {
            return InRadio == other.InRadio && Transmit == other.Transmit;
        }

        public override bool Equals(object obj)
        {
            return obj is VoiceRoute other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(InRadio, Transmit);
        }

        public override string ToString()
        {
            return $"radio={InRadio} transmit={Transmit}";
        }
    }

    public static class VoiceRouting
    {
        public static VoiceRoute Resolve(bool hasWalkie, bool pushToTalkHeld)
        {
            var talking = hasWalkie && pushToTalkHeld;
            return new VoiceRoute(hasWalkie, talking ? VoiceTarget.ProximityAndRadio : VoiceTarget.Proximity);
        }
    }
}
