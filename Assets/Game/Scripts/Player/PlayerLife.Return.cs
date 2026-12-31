using System;
using System.Collections.Generic;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed partial class PlayerLife
    {
        public readonly NetworkVariable<bool> AwaitingReturn = new();
        public readonly NetworkVariable<double> ReturnAt = new();
        public readonly NetworkVariable<Vector3> ReturnTo = new();

        /// <summary>When this player came back to life; null once they stand where that happens.</summary>
        float? livesSince;

        /// <summary>Alive and seen where they stand; whoever comes back to life is not, until they have left the place of their death.</summary>
        public bool IsHere => IsAlive && (IsOwner || livesSince == null);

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
            ReturnTo.Value = position;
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

        void Update()
        {
            if (livesSince is { } since && ReturnArrival.IsHere(transform.position, ReturnTo.Value, Time.time - since))
            {
                livesSince = null;
                RefreshLook();
                Changed?.Invoke();
            }
        }

        void OnReturnChanged(bool previous, bool current) => Changed?.Invoke();
    }
}
