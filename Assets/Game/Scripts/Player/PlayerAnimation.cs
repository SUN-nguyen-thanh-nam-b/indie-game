using Game.Core;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerLife))]
    public sealed class PlayerAnimation : MonoBehaviour
    {
        const float Smoothing = 10f;
        const float MaxSpeed = 6f;

        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int WalkRateId = Animator.StringToHash("WalkRate");

        [SerializeField] CharacterBody body;

        PlayerLife life;
        Vector3 last;
        float speed;
        bool dressed;

        void Awake()
        {
            life = GetComponent<PlayerLife>();
            body.Dressed += OnDressed;
        }

        void OnDestroy()
        {
            body.Dressed -= OnDressed;
        }

        void OnEnable()
        {
            last = transform.position;
            speed = 0f;
        }

        void Update()
        {
            if (!dressed)
            {
                return;
            }

            if (!life.IsAlive)
            {
                StopForGhost();
                return;
            }

            var animator = body.Animator;
            animator.enabled = true;
            var position = transform.position;
            var measured = Mathf.Min(SurvivorGait.Speed(last, position, Time.deltaTime), MaxSpeed);
            last = position;
            speed = Mathf.Lerp(speed, measured, 1f - Mathf.Exp(-Smoothing * Time.deltaTime));
            animator.SetFloat(SpeedId, speed);
            animator.SetFloat(WalkRateId, SurvivorGait.Rate(speed));
        }

        void OnDressed()
        {
            dressed = true;
            body.Animator.enabled = true;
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
