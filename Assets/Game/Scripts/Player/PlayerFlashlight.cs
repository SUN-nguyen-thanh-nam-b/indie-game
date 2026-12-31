using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    public sealed class PlayerFlashlight : NetworkBehaviour
    {
        [SerializeField] InputActionAsset controls;
        [SerializeField] Light beam;
        [SerializeField] Light aura;

        public readonly NetworkVariable<bool> IsOn = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        InputAction toggle;
        PlayerLife life;
        Vector3? atEyes;
        float? dipped;

        /// <summary>Hits are counted from beside the eyes, wherever the light is drawn from.</summary>
        public Vector3 Origin => beam.transform.parent.TransformPoint(atEyes ?? beam.transform.localPosition);

        public void ShineFrom(Vector3 lens)
        {
            atEyes ??= beam.transform.localPosition;
            beam.transform.position = lens;
        }

        public override void OnNetworkSpawn()
        {
            life = GetComponent<PlayerLife>();
            beam.shadows = FlashlightRules.Shadows(IsOwner);
            IsOn.OnValueChanged += OnIsOnChanged;
            life.Changed += Apply;
            if (IsOwner)
            {
                OwnBodyLight.Ignore(beam);
                toggle = controls.FindAction("Player/Flashlight", true);
                toggle.performed += OnToggle;
                toggle.Enable();
            }

            Apply();
        }

        public override void OnNetworkDespawn()
        {
            IsOn.OnValueChanged -= OnIsOnChanged;
            life.Changed -= Apply;
            if (toggle != null)
            {
                toggle.performed -= OnToggle;
            }
        }

        public bool Lights(Vector3 point, Transform target)
        {
            var lamp = beam.transform;
            return FlashlightRules.CanShine(IsOn.Value, life.IsHere)
                && LightBeam.Contains(Origin, lamp.forward, point, FlashlightRules.Range, FlashlightRules.OuterAngle)
                && SightLine.Clear(Origin, point, transform, target);
        }

        /// <summary>Goes dark for a moment and comes back. A look only: to every rule the light shines on.</summary>
        public void Dip() => dipped = 0f;

        /// <param name="seconds">Since the dip began.</param>
        public void Dim(float seconds)
        {
            dipped = seconds < FlashlightRules.DipSeconds ? seconds : null;
            beam.intensity = FlashlightRules.Intensity * FlashlightRules.Dip(seconds);
        }

        void Update()
        {
            if (dipped is { } seconds)
            {
                Dim(seconds + Time.deltaTime);
            }
        }

        void OnToggle(InputAction.CallbackContext context)
        {
            if (life.IsGhost.Value)
            {
                return;
            }

            IsOn.Value = !IsOn.Value;
        }

        void OnIsOnChanged(bool previous, bool current)
        {
            Apply();
        }

        void Apply()
        {
            beam.enabled = FlashlightRules.CanShine(IsOn.Value, life.IsHere);
            aura.enabled = FlashlightRules.ShowsAura(IsOwner, life.IsGhost.Value);
        }
    }
}
