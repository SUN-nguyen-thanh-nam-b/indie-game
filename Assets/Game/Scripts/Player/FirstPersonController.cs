using Game.Core;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonController : NetworkBehaviour
    {
        const float Gravity = -9.81f;
        const float GroundedPush = -2f;

        [SerializeField] InputActionAsset controls;
        [SerializeField] Camera eyes;
        [SerializeField] float lookSensitivity = 0.1f;

        CharacterController body;
        PlayerTraits traits;
        PlayerLife life;
        PlayerStamina stamina;
        InputActionMap playerMap;
        InputAction move;
        InputAction look;
        InputAction sprint;
        float pitch;
        float verticalSpeed;

        public override void OnNetworkSpawn()
        {
            body = GetComponent<CharacterController>();
            traits = GetComponent<PlayerTraits>();
            life = GetComponent<PlayerLife>();
            stamina = GetComponent<PlayerStamina>();
            eyes.enabled = IsOwner;
            eyes.GetComponent<AudioListener>().enabled = IsOwner;
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            Physics.SyncTransforms();
            playerMap = controls.FindActionMap("Player", true);
            move = playerMap.FindAction("Move", true);
            look = playerMap.FindAction("Look", true);
            sprint = playerMap.FindAction("Sprint", true);
            playerMap.Enable();
            LockCursor(true);
        }

        public override void OnNetworkDespawn()
        {
            if (!IsOwner)
            {
                return;
            }

            playerMap.Disable();
            LockCursor(false);
        }

        void Update()
        {
            UpdateCursorLock();
            if (life.AwaitingReturn.Value)
            {
                return;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Look(look.ReadValue<Vector2>() * lookSensitivity);
            }

            if (life.IsGhost.Value)
            {
                Fly(Time.deltaTime);
            }
            else
            {
                Move(Time.deltaTime);
            }
        }

        void Fly(float deltaTime)
        {
            var view = eyes.transform;
            transform.position += PlayerMotion.GhostVelocity(move.ReadValue<Vector2>(), view.forward, view.right) * deltaTime;
            verticalSpeed = 0f;
        }

        void Look(Vector2 delta)
        {
            transform.Rotate(0f, delta.x, 0f);
            pitch = PlayerMotion.ClampPitch(pitch - delta.y);
            eyes.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        void Move(float deltaTime)
        {
            var input = move.ReadValue<Vector2>();
            var sprinting = stamina.TrySprint(sprint.IsPressed(), input.sqrMagnitude > 0.01f);
            var speed = PlayerMotion.MoveSpeed(sprinting, traits.Level(Trait.Speed)) * life.Pace.Value;
            var velocity = PlayerMotion.PlanarVelocity(input, speed, transform.eulerAngles.y);
            verticalSpeed = body.isGrounded && verticalSpeed < 0f ? GroundedPush : verticalSpeed + Gravity * deltaTime;
            velocity.y = verticalSpeed;
            body.Move(velocity * deltaTime);
        }

        static void UpdateCursorLock()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                LockCursor(false);
            }
            else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                LockCursor(true);
            }
        }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
