using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed partial class PlayerLife
    {
        [SerializeField] FallenBody fallen;

        /// <summary>From the fall until the news of the death: everyone but the owner hears of the two one after the other.</summary>
        public bool IsFalling { get; private set; }

        // The dead see through their own eyes, so everyone but them watches the body fall.
        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void FallRpc() => Fall();

        void Fall()
        {
            if (body.Parts.Count == 0)
            {
                return;
            }

            IsFalling = IsAlive;
            var character = GetComponent<PlayerCharacter>();
            var look = BodyView.Look(false, Side, character.KeepsColours);
            character.Wear(null, 0);
            body.Show(BodyMode.Visible, look);
            Instantiate(fallen).Take(body);
            RefreshLook();
        }
    }
}
