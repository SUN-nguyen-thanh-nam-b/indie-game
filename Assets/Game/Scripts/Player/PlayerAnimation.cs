using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Moves the body the way its player moves, looks, shines, talks and acts.</summary>
    [RequireComponent(typeof(PlayerLife), typeof(PlayerGestures), typeof(HeldItems))]
    [RequireComponent(typeof(PlayerNoise))]
    public sealed class PlayerAnimation : MonoBehaviour
    {
        const float Smoothing = 10f;
        const float MaxSpeed = 7f;
        const float Standing = 0.4f;

        static readonly int MoveX = Animator.StringToHash("MoveX");
        static readonly int MoveY = Animator.StringToHash("MoveY");
        static readonly int StepRate = Animator.StringToHash("StepRate");
        static readonly int Turn = Animator.StringToHash("Turn");
        static readonly int LookPitch = Animator.StringToHash("LookPitch");
        static readonly int TorchUp = Animator.StringToHash("TorchUp");
        static readonly int RadioUp = Animator.StringToHash("RadioUp");

        [SerializeField] CharacterBody body;

        PlayerLife life;
        PlayerGestures gestures;
        HeldItems held;
        PlayerFlashlight torch;
        PlayerWalkie walkie;
        PlayerLookSync look;
        PlayerNoise noise;
        LivingFace face;
        LivingSpine spine;
        readonly FeetTurn feet = new();
        Vector3 last;
        Vector2 move;
        bool dressed;
        readonly WalkieArm arm = new();

        void Awake()
        {
            life = GetComponent<PlayerLife>();
            gestures = GetComponent<PlayerGestures>();
            held = GetComponent<HeldItems>();
            torch = GetComponent<PlayerFlashlight>();
            walkie = GetComponent<PlayerWalkie>();
            look = GetComponent<PlayerLookSync>();
            noise = GetComponent<PlayerNoise>();
            face = body.GetComponent<LivingFace>();
            spine = body.GetComponent<LivingSpine>();
            body.Dressed += OnDressed;
            gestures.Played += OnGesture;
        }

        void OnDestroy()
        {
            body.Dressed -= OnDressed;
            gestures.Played -= OnGesture;
        }

        void OnEnable()
        {
            last = transform.position;
            move = Vector2.zero;
            feet.Reset();
        }

        void Update()
        {
            if (!dressed)
            {
                return;
            }

            var alive = life.IsAlive;
            face.Talking = noise.IsSpeaking.Value;
            var talks = SurvivorPose.RadioUp(walkie.HasWalkie.Value, walkie.IsTransmitting.Value, !alive);
            arm.Follow(body.Animator);
            held.Carry(alive, alive && walkie.HasWalkie.Value, arm.Holds);
            if (!alive)
            {
                StopForGhost();
                return;
            }

            var animator = body.Animator;
            animator.enabled = true;
            Step(animator);
            spine.Aim(look.ShownPitch, feet.Twist);
            spine.Gesture = face.HeadTurn;
            animator.SetFloat(LookPitch, look.ShownPitch);
            animator.SetBool(TorchUp, SurvivorPose.TorchUp(torch.IsOn.Value, false));
            animator.SetBool(RadioUp, talks);
        }

        /// <summary>Owners keep the light at their eyes; for the others it leaves the torch, ahead of a bent head.</summary>
        void LateUpdate()
        {
            if (dressed && life.IsAlive && !torch.IsOwner && held.Lens is { } lens)
            {
                torch.ShineFrom(lens);
            }
        }

        /// <summary>The figure stands the way its feet do; the back turns the chest to where the player looks.</summary>
        void Step(Animator animator)
        {
            var yaw = transform.eulerAngles.y;
            feet.Step(Time.deltaTime, yaw, move.magnitude > Standing);
            body.transform.localRotation = Quaternion.Euler(0f, -feet.Twist, 0f);
            spine.Stand(yaw - feet.Twist);

            var position = transform.position;
            var size = body.transform.lossyScale.y;
            var measured = StepDirection.Local(last, position, yaw - feet.Twist, Time.deltaTime) / size;
            last = position;
            move = Vector2.Lerp(move, Vector2.ClampMagnitude(measured, MaxSpeed), 1f - Mathf.Exp(-Smoothing * Time.deltaTime));
            animator.SetFloat(MoveX, move.x);
            animator.SetFloat(MoveY, move.y);
            animator.SetFloat(Turn, Mathf.Clamp(feet.Speed, -1f, 1f));
            animator.SetFloat(StepRate, feet.Speed == 0f ? SurvivorPose.StepRate(move) : Mathf.Abs(feet.Speed) / SurvivorPose.TurnSpeed);
        }

        void OnDressed()
        {
            dressed = true;
            body.Animator.enabled = true;
        }

        void OnGesture(Gesture gesture)
        {
            if (dressed && body.Animator.enabled)
            {
                body.Animator.SetTrigger(gesture.ToString());
            }
        }

        void StopForGhost()
        {
            var animator = body.Animator;
            if (!animator.enabled)
            {
                return;
            }

            feet.Reset();
            spine.Aim(0f, 0f);
            spine.Stand(null);
            spine.Gesture = Vector2.zero;
            spine.Straighten();
            body.transform.localRotation = Quaternion.identity;
            animator.Rebind();
            animator.Update(0f);
            animator.enabled = false;
        }
    }
}
