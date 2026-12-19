using System;
using Game.Core;
using Unity.Netcode;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerTraits))]
    public sealed class PlayerLife : NetworkBehaviour, IDamageable
    {
        [SerializeField] Renderer body;
        [SerializeField] Material traitorMaterial;

        public readonly NetworkVariable<CombatSide> SideVar = new(CombatSide.Hero);
        public readonly NetworkVariable<bool> IsGhost = new();
        public readonly NetworkVariable<bool> CanFight = new();

        PlayerTraits traits;
        Material normalMaterial;

        public CombatSide Side => SideVar.Value;

        public bool IsAlive => !IsGhost.Value;

        public event Action Changed;

        void Awake()
        {
            traits = GetComponent<PlayerTraits>();
            normalMaterial = body.sharedMaterial;
        }

        public override void OnNetworkSpawn()
        {
            SideVar.OnValueChanged += OnSideChanged;
            IsGhost.OnValueChanged += OnFlagChanged;
            CanFight.OnValueChanged += OnFlagChanged;
            ApplyLook();
            Changed?.Invoke();
        }

        public override void OnNetworkDespawn()
        {
            SideVar.OnValueChanged -= OnSideChanged;
            IsGhost.OnValueChanged -= OnFlagChanged;
            CanFight.OnValueChanged -= OnFlagChanged;
        }

        public void SetSideServer(CombatSide side)
        {
            RequireServer();
            SideVar.Value = side;
        }

        public void BecomeGhostServer()
        {
            RequireServer();
            IsGhost.Value = true;
            CanFight.Value = false;
        }

        public void SetCanFightServer(bool value)
        {
            RequireServer();
            CanFight.Value = value && !IsGhost.Value;
        }

        public void TakeHitServer(int damage)
        {
            RequireServer();
            if (IsAlive)
            {
                traits.ApplyServer(Trait.Might, -damage);
            }
        }

        void RequireServer()
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server changes a player's life.");
            }
        }

        void OnSideChanged(CombatSide previous, CombatSide current)
        {
            ApplyLook();
            Changed?.Invoke();
        }

        void OnFlagChanged(bool previous, bool current)
        {
            Changed?.Invoke();
        }

        void ApplyLook()
        {
            body.sharedMaterial = Side == CombatSide.Traitor ? traitorMaterial : normalMaterial;
        }
    }
}
