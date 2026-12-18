using System.Linq;

namespace Game.Core
{
    public static class JoinCode
    {
        public static bool TryNormalize(string raw, out string code)
        {
            code = raw == null
                ? string.Empty
                : new string(raw.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();
            return code.Length > 0;
        }
    }
}
