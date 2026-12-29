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

        static readonly int MoveX = Animator.StringToHash("MoveX");
        static readonly int MoveY = Animator.StringToHash("MoveY");
        static readonly int StepRate = Animator.StringToHash("StepRate");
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
        Vector3 last;
        Vector2 move;
        bool dressed;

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
            held.Carry(alive, alive && walkie.HasWalkie.Value, talks);
            if (!alive)
            {
                StopForGhost();
                return;
            }

            var animator = body.Animator;
            animator.enabled = true;
            Step(animator);
            animator.SetFloat(LookPitch, look.Pitch.Value);
            animator.SetBool(TorchUp, SurvivorPose.TorchUp(torch.IsOn.Value, false));
            animator.SetBool(RadioUp, talks);
        }

        void Step(Animator animator)
        {
            var position = transform.position;
            var size = body.transform.lossyScale.y;
            var measured = StepDirection.Local(last, position, transform.eulerAngles.y, Time.deltaTime) / size;
            last = position;
            move = Vector2.Lerp(move, Vector2.ClampMagnitude(measured, MaxSpeed), 1f - Mathf.Exp(-Smoothing * Time.deltaTime));
            animator.SetFloat(MoveX, move.x);
            animator.SetFloat(MoveY, move.y);
            animator.SetFloat(StepRate, SurvivorPose.StepRate(move));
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

            animator.Rebind();
            animator.Update(0f);
            animator.enabled = false;
        }
    }
}
