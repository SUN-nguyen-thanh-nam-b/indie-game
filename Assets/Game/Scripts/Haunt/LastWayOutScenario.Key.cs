using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Haunt
{
    public sealed partial class LastWayOutScenario
    {
        public const float Reach = 2.5f;
        const float ServerReachSlack = 0.5f;

        [SerializeField] InputActionAsset controls;

        PlayerLife carrier;
        Vector3 lastCarried;

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void TakeKeyRpc(RpcParams rpcParams = default)
        {
            var sender = rpcParams.Receive.SenderClientId;
            var life = IsActive ? haunt.LivingPlayersServer().FirstOrDefault(hero => hero.OwnerClientId == sender) : null;
            if (life == null || Key.Value.Place == KeyPlace.Held || Vector3.Distance(life.transform.position, Key.Value.Position) > Reach + ServerReachSlack)
            {
                return;
            }

            carrier = life;
            life.Pace.Value = LastWayOutRules.CarryPace;
            Key.Value = new KeyData(KeyPlace.Held, sender, life.transform.position);
            Announce("key_taken");
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void PutKeyDownRpc(RpcParams rpcParams = default)
        {
            if (IsActive && Key.Value.HeldBy(rpcParams.Receive.SenderClientId))
            {
                DropKey();
            }
        }

        PlayerLife CarryKey(IReadOnlyList<PlayerLife> living)
        {
            if (Key.Value.Place != KeyPlace.Held)
            {
                return null;
            }

            var holder = living.FirstOrDefault(life => Key.Value.HeldBy(life.OwnerClientId));
            if (holder == null)
            {
                Door.Value = 0f;
                DropKey();
                return null;
            }

            lastCarried = holder.transform.position;
            return holder;
        }

        void DropKey()
        {
            if (carrier != null)
            {
                lastCarried = carrier.transform.position;
                carrier.Pace.Value = 1f;
                carrier = null;
            }

            var floor = HouseGrid.ToWorld(HouseGrid.ToCell(lastCarried)).y;
            Key.Value = new KeyData(KeyPlace.Dropped, 0, new Vector3(lastCarried.x, floor, lastCarried.z));
            Announce("key_dropped", house.AreaKey(lastCarried));
        }

        void ReadPutDown()
        {
            if (Key.Value.HeldBy(NetworkManager.LocalClientId) && controls.FindAction("Player/PutDown", true).WasPressedThisFrame())
            {
                PutKeyDownRpc();
            }
        }
    }
}
