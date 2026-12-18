using System;
using System.Linq;
using System.Threading.Tasks;
using Game.Core;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Multiplayer;
using UnityEngine;

namespace Game.Net
{
    public sealed partial class SessionService
    {
        readonly SessionMembers members = new();

        void WatchMembers(NetworkManager manager)
        {
            manager.NetworkConfig.ConnectionApproval = true;
            manager.ConnectionApprovalCallback = Approve;
            manager.OnClientDisconnectCallback += OnClientDisconnected;
        }

        void StopWatchingMembers(NetworkManager manager)
        {
            manager.ConnectionApprovalCallback = null;
            manager.OnClientDisconnectCallback -= OnClientDisconnected;
        }

        void PrepareMembers()
        {
            members.Clear();
            var playerId = AuthenticationService.Instance.PlayerId;
            NetworkManager.Singleton.NetworkConfig.ConnectionData = SessionMembers.EncodePlayerId(playerId);
        }

        void Approve(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
        {
            response.Approved = true;
            response.CreatePlayerObject = false;
            members.TryRegister(request.ClientNetworkId, request.Payload);
        }

        void OnClientDisconnected(ulong clientId)
        {
            var manager = NetworkManager.Singleton;
            var session = Current;
            if (!manager.IsServer || manager.ShutdownInProgress || session == null || !session.IsHost)
            {
                return;
            }

            if (members.TryRemove(clientId, out var playerId) && session.Players.Any(player => player.Id == playerId))
            {
                _ = RemoveFromSessionAsync(session, playerId);
            }
        }

        static async Task RemoveFromSessionAsync(ISession session, string playerId)
        {
            try
            {
                await session.AsHost().RemovePlayerAsync(playerId);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Could not remove player {playerId} from the session: {e.Message}");
            }
        }
    }
}
