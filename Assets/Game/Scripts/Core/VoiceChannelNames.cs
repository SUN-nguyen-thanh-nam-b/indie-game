using System;
using System.Linq;

namespace Game.Core
{
    public static class VoiceChannelNames
    {
        public const int MaxLength = 200;

        const string AllowedSymbols = "=+-_.!~()%";

        public static string Proximity(string sessionId)
        {
            return Build("prox_", sessionId);
        }

        public static string Radio(string sessionId)
        {
            return Build("radio_", sessionId);
        }

        public static string Ghost(string sessionId)
        {
            return Build("ghost_", sessionId);
        }

        static string Build(string prefix, string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId))
            {
                throw new ArgumentException("Session id is required.", nameof(sessionId));
            }

            var safe = new string(sessionId.Select(c => IsAllowed(c) ? c : '_').ToArray());
            var name = prefix + safe;
            return name.Length > MaxLength ? name.Substring(0, MaxLength) : name;
        }

        static bool IsAllowed(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || AllowedSymbols.IndexOf(c) >= 0;
        }
    }
}
