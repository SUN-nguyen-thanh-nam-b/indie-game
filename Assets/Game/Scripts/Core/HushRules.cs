using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public enum NoiseKind
    {
        Speech,
        Walkie,
        Sprint,
        Blow,
        Flashlight,
        Hammer,
    }

    public readonly struct Noise
    {
        public Noise(NoiseKind kind, Vector3 position, ulong maker)
        {
            Kind = kind;
            Position = position;
            Maker = maker;
        }

        public NoiseKind Kind { get; }
        public Vector3 Position { get; }
        public ulong Maker { get; }
    }

    public static class HushRules
    {
        public const float SpeechSeconds = 0.5f;
        public const float MendSeconds = 20f;
        public const float BoltSeconds = 2f;
        public const float BoltRadius = 2f;
        public const double QuietSeconds = 40;

        public static float Radius(NoiseKind kind) => kind switch
        {
            NoiseKind.Sprint or NoiseKind.Blow => 10f,
            NoiseKind.Flashlight => 6f,
            NoiseKind.Hammer => 15f,
            _ => 8f,
        };

        public static Noise? Heard(Vector3 listener, IReadOnlyList<Noise> noises)
        {
            Noise? heard = null;
            var clearest = 0f;
            foreach (var noise in noises)
            {
                var margin = Radius(noise.Kind) - Vector3.Distance(listener, noise.Position);
                if (margin >= 0f && (heard == null || margin > clearest))
                {
                    heard = noise;
                    clearest = margin;
                }
            }

            return heard;
        }

        public static float Speak(float seconds, float deltaSeconds, bool speaking) => speaking ? seconds + deltaSeconds : 0f;

        public static bool IsSpeech(float seconds) => seconds >= SpeechSeconds;

        public static float Mend(float seconds, float deltaSeconds, bool hammering) =>
            hammering ? Mathf.Min(MendSeconds, seconds + deltaSeconds) : seconds;

        public static float Bolt(float seconds, float deltaSeconds, float mended, bool held, bool listenerInside) =>
            mended >= MendSeconds && held && listenerInside ? seconds + deltaSeconds : 0f;

        public static bool TooQuiet(double quiet) => quiet >= QuietSeconds;

        public static HauntWinner Evaluate(HauntSnapshot snapshot, float bolted)
        {
            if (bolted >= BoltSeconds)
            {
                return HauntWinner.Heroes;
            }

            return snapshot.LivingHeroes == 0 ? HauntWinner.Monsters : HauntWinner.None;
        }
    }
}
