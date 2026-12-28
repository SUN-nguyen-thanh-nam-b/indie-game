using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    public sealed partial class PlayerLife
    {
        [SerializeField] FallenBody fallen;

        // The dead see through their own eyes, so everyone but them watches the body fall.
        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void FallRpc()
        {
            if (body.Parts.Count == 0)
            {
                return;
            }

            body.Show(BodyMode.Visible, BodyView.Look(false, Side));
            Instantiate(fallen).Take(body);
            ApplyLook();
        }
    }
}
