using System.Collections.Generic;
using System.Text;

namespace Game.Core
{
    public sealed class SessionMembers
    {
        public const int MaxPlayerIdBytes = 128;

        readonly Dictionary<ulong, string> playerIds = new();

        public static byte[] EncodePlayerId(string playerId)
        {
            return Encoding.UTF8.GetBytes(playerId);
        }

        public bool TryRegister(ulong clientId, byte[] payload)
        {
            if (payload == null || payload.Length == 0 || payload.Length > MaxPlayerIdBytes)
            {
                return false;
            }

            var playerId = Encoding.UTF8.GetString(payload).Trim();
            if (playerId.Length == 0)
            {
                return false;
            }

            playerIds[clientId] = playerId;
            return true;
        }

        public bool TryRemove(ulong clientId, out string playerId)
        {
            return playerIds.Remove(clientId, out playerId);
        }

        public void Clear()
        {
            playerIds.Clear();
        }
    }
}
