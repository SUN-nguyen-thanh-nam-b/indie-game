using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;

namespace Game.Haunt
{
    public sealed partial class FalseFrequencyScenario
    {
        const float ServerReachSlack = 0.5f;

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void PullRpc(int index, RpcParams rpcParams = default)
        {
            if (!TryReach(index, rpcParams, out var life, out var state, out var now) || life.AwaitingReturn.Value
                || !LeverRules.CanPull(state, now, life.Side == CombatSide.Hero, life.IsGhost.Value))
            {
                return;
            }

            Set(index, LeverRules.Pull(state, now));
            wasDown[index] = true;
            Announce("lever_down", index);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void JamRpc(int index, RpcParams rpcParams = default)
        {
            if (!TryReach(index, rpcParams, out var life, out var state, out var now) || !life.IsAlive
                || life.OwnerClientId != haunt.TraitorClientId || !LeverRules.CanJam(state, now, true))
            {
                return;
            }

            Set(index, LeverRules.Jam(state, now, true));
            wasDown[index] = false;
            Announce("lever_jammed", index);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void SummonRpc(int index, RpcParams rpcParams = default)
        {
            if (!TryReach(index, rpcParams, out var life, out var state, out _) || !life.IsAlive || life.Side != CombatSide.Hero || state.Summoned)
            {
                return;
            }

            Set(index, LeverRules.Summon(state));
        }

        public int NearestLever(Vector3 position, float reach)
        {
            var best = -1;
            var bestDistance = reach;
            for (var i = 0; i < levers.Count; i++)
            {
                var distance = Vector3.Distance(position, HouseGrid.ToWorld(levers[i].Cell));
                if (distance <= bestDistance)
                {
                    (best, bestDistance) = (i, distance);
                }
            }

            return best;
        }

        bool TryReach(int index, RpcParams rpcParams, out PlayerLife life, out LeverState state, out double now)
        {
            life = null;
            state = default;
            now = NetworkManager.ServerTime.Time;
            if (!IsActive || index < 0 || index >= levers.Count)
            {
                return false;
            }

            var player = NetworkManager.SpawnManager.GetPlayerNetworkObject(rpcParams.Receive.SenderClientId);
            if (player == null || !player.TryGetComponent(out life))
            {
                return false;
            }

            state = levers[index].State;
            return Vector3.Distance(life.transform.position, HouseGrid.ToWorld(levers[index].Cell)) <= LeverRules.Reach + ServerReachSlack;
        }

        void Set(int index, LeverState state) => levers[index] = new LeverData(levers[index].Cell, state);
    }
}
