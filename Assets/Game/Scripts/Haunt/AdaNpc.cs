using Game.Core;
using Game.Player;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Haunt
{
    [RequireComponent(typeof(NavMeshAgent), typeof(CapsuleCollider))]
    public sealed class AdaNpc : NetworkBehaviour
    {
        public const ulong NoLeader = ulong.MaxValue;
        public const float Reach = 2.5f;

        const float ServerReachSlack = 0.5f;
        const float ChestHeight = 0.9f;

        public readonly NetworkVariable<ulong> LeaderId = new(NoLeader);
        public readonly NetworkVariable<bool> WasLed = new();

        NavMeshAgent agent;

        public static AdaNpc Instance { get; private set; }

        public PlayerLife LeaderServer { get; private set; }
        public Vector3 Chest => transform.position + Vector3.up * ChestHeight;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.enabled = false;
        }

        public override void OnNetworkSpawn()
        {
            Instance = this;
            MonsterSkinView.Apply(this, MonsterSkin.Ada);
            foreach (var body in FindObjectsByType<CharacterController>())
            {
                Physics.IgnoreCollision(body, GetComponent<CapsuleCollider>());
            }

            if (IsServer)
            {
                agent.enabled = true;
                agent.Warp(transform.position);
                agent.speed = SleepwalkerRules.Speed;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public bool LitBy(PlayerLife hero) => hero.GetComponent<PlayerFlashlight>().Lights(Chest, transform);

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        public void TakeHandRpc(RpcParams rpcParams = default)
        {
            var player = NetworkManager.SpawnManager.GetPlayerNetworkObject(rpcParams.Receive.SenderClientId);
            if (HauntNetwork.Instance.Phase != HauntPhase.Haunt || player == null || !player.TryGetComponent<PlayerLife>(out var life) || !life.IsAlive
                || Vector3.Distance(life.transform.position, transform.position) > Reach + ServerReachSlack)
            {
                return;
            }

            LeaderServer = life;
            LeaderId.Value = life.OwnerClientId;
            WasLed.Value = true;
        }

        public void LetGoServer()
        {
            LeaderServer = null;
            LeaderId.Value = NoLeader;
        }

        public void WalkServer(bool walking)
        {
            if (!agent.isOnNavMesh)
            {
                return;
            }

            if (walking)
            {
                agent.SetDestination(LeaderServer.transform.position);
                return;
            }

            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }
    }
}
