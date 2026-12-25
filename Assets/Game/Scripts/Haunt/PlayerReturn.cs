using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Haunt
{
    public sealed class PlayerReturn
    {
        const float SnapDistance = 4f;

        readonly PlayerLife life;
        readonly TraitSheet sheet;
        PlayerKeep keep;

        public PlayerReturn(PlayerLife life)
        {
            this.life = life;
            sheet = life.GetComponent<PlayerTraits>().Sheet;
        }

        public bool IsDue => life != null && life.AwaitingReturn.Value && NetworkManager.Singleton.ServerTime.Time >= life.ReturnAt.Value;

        public void HoldServer(double seconds)
        {
            keep = life.CaptureKeepServer();
            life.HoldForReturnServer(NetworkManager.Singleton.ServerTime.Time + seconds);
        }

        public void ReturnServer(Vector3 position)
        {
            if (NavMesh.SamplePosition(position, out var hit, SnapDistance, NavMesh.AllAreas))
            {
                position = hit.position;
            }

            life.ReviveServer(position + Vector3.up * 0.1f, new PlayerKeep(sheet, keep.Items, keep.HasWalkie));
            life.SetCanFightServer(true);
        }
    }
}
