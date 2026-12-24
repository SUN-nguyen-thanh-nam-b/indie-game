using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed partial class PlayerLife
    {
        public readonly NetworkVariable<bool> AwaitingReturn = new();
        public readonly NetworkVariable<double> ReturnAt = new();

        public event Action<int> HitTakenServer;

        public PlayerKeep CaptureKeepServer()
        {
            RequireServer();
            return new PlayerKeep(traits.Sheet, new List<string>(GetComponent<PlayerBag>().Items), GetComponent<PlayerWalkie>().HasWalkie.Value);
        }

        public void HoldForReturnServer(double returnAt)
        {
            RequireServer();
            ReturnAt.Value = returnAt;
            AwaitingReturn.Value = true;
            BecomeGhostServer();
        }

        public void ReviveServer(Vector3 position, PlayerKeep keep)
        {
            RequireServer();
            GetComponent<PlayerRelocator>().MoveServer(position);
            IsGhost.Value = false;
            AwaitingReturn.Value = false;
            traits.SetServer(keep.Sheet);
            GetComponent<PlayerBag>().RestoreServer(keep.Items);
            GetComponent<PlayerWalkie>().SetHasWalkieServer(keep.HasWalkie);
        }

        public void EndWaitServer()
        {
            RequireServer();
            AwaitingReturn.Value = false;
        }

        void OnReturnChanged(bool previous, bool current) => Changed?.Invoke();
    }
}
