using System;
using Game.Core;
using Game.Voice;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    public sealed class PlayerWalkie : NetworkBehaviour
    {
        [SerializeField] InputActionAsset controls;

        public readonly NetworkVariable<bool> HasWalkie = new(true);
        public readonly NetworkVariable<bool> IsTransmitting = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        public event Action StatusChanged;

        InputAction pushToTalk;
        PlayerLife life;
        bool pushToTalkHeld;
        VoiceRoute appliedRoute;
        bool routeApplied;
        bool applying;

        public WalkieStatus Status => !HasWalkie.Value ? WalkieStatus.Lost
            : CurrentRoute.Transmit == VoiceTarget.ProximityAndRadio ? WalkieStatus.Talking
            : WalkieStatus.Ready;

        VoiceRoute CurrentRoute => VoiceRouting.Resolve(HasWalkie.Value, pushToTalkHeld, life != null && life.IsGhost.Value, life != null && life.AwaitingReturn.Value);

        public override void OnNetworkSpawn()
        {
            HasWalkie.OnValueChanged += OnHasWalkieChanged;
            life = GetComponent<PlayerLife>();
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            pushToTalk = controls.FindAction("Player/Walkie", true);
            life.Changed += Refresh;
            if (VoiceService.Instance != null)
            {
                VoiceService.Instance.StateChanged += OnVoiceStateChanged;
            }

            Refresh();
        }

        public override void OnNetworkDespawn()
        {
            HasWalkie.OnValueChanged -= OnHasWalkieChanged;
            if (IsOwner)
            {
                life.Changed -= Refresh;
            }

            if (IsOwner && VoiceService.Instance != null)
            {
                VoiceService.Instance.StateChanged -= OnVoiceStateChanged;
            }
        }

        public void SetHasWalkieServer(bool value)
        {
            if (!IsServer)
            {
                throw new InvalidOperationException("Only the server changes who has a walkie.");
            }

            HasWalkie.Value = value;
        }

        void Update()
        {
            var held = pushToTalk.IsPressed();
            if (held != pushToTalkHeld)
            {
                pushToTalkHeld = held;
                Refresh();
            }

            if (Debug.isDebugBuild && Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame)
            {
                ToggleWalkieRpc();
            }
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void ToggleWalkieRpc()
        {
            if (Debug.isDebugBuild)
            {
                HasWalkie.Value = !HasWalkie.Value;
            }
        }

        void OnHasWalkieChanged(bool previous, bool current)
        {
            Refresh();
        }

        void OnVoiceStateChanged(VoiceState state)
        {
            routeApplied = false;
            Refresh();
        }

        async void Refresh()
        {
            StatusChanged?.Invoke();
            if (!IsOwner)
            {
                return;
            }

            IsTransmitting.Value = CurrentRoute.Transmit == VoiceTarget.ProximityAndRadio;
            if (applying)
            {
                return;
            }

            applying = true;
            try
            {
                var voice = VoiceService.Instance;
                while (voice != null && voice.IsAvailable && !(routeApplied && appliedRoute.Equals(CurrentRoute)))
                {
                    var route = CurrentRoute;
                    routeApplied = false;
                    await voice.SetRadioJoinedAsync(route.InRadio);
                    if (!route.Equals(CurrentRoute))
                    {
                        continue;
                    }

                    await voice.SetGhostJoinedAsync(route.InGhost);
                    if (!route.Equals(CurrentRoute))
                    {
                        continue;
                    }

                    await voice.SetTransmitAsync(route.Transmit);
                    appliedRoute = route;
                    routeApplied = true;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                applying = false;
            }
        }
    }
}
