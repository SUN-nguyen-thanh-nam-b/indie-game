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

        [SerializeField] Animator animator;

        PlayerLife life;
        Vector3 last;
        float speed;

        void Awake()
        {
            life = GetComponent<PlayerLife>();
        }

        void OnEnable()
        {
            last = transform.position;
            speed = 0f;
        }

        void Update()
        {
            if (!life.IsAlive)
            {
                StopForGhost();
                return;
            }

            var position = transform.position;
            var measured = Mathf.Min(SurvivorGait.Speed(last, position, Time.deltaTime), MaxSpeed);
            last = position;
            speed = Mathf.Lerp(speed, measured, 1f - Mathf.Exp(-Smoothing * Time.deltaTime));
            animator.SetFloat(SpeedId, speed);
            animator.SetFloat(WalkRateId, SurvivorGait.Rate(speed));
        }

        void StopForGhost()
        {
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
