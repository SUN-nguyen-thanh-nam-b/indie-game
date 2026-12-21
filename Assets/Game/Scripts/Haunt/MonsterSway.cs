using Game.Core;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(Monster))]
    public sealed class MonsterSway : MonoBehaviour
    {
        const float Smoothing = 8f;

        [SerializeField] Transform body;

        Monster monster;
        Vector3 last;
        Vector3 velocity;
        float phase;

        void Awake()
        {
            monster = GetComponent<Monster>();
            phase = Random.value * 2f;
        }

        void OnEnable()
        {
            last = transform.position;
            velocity = Vector3.zero;
        }

        void Update()
        {
            var position = transform.position;
            var measured = Time.deltaTime > 0f ? (position - last) / Time.deltaTime : Vector3.zero;
            last = position;
            velocity = Vector3.Lerp(velocity, measured, 1f - Mathf.Exp(-Smoothing * Time.deltaTime));
            var forward = Vector3.Dot(velocity, transform.forward) >= 0f ? 1f : -1f;
            body.localPosition = Vector3.up * MonsterLook.Bob(Time.time + phase, monster.Kind);
            body.localRotation = Quaternion.Euler(forward * MonsterLook.Lean(velocity), 0f, 0f);
        }
    }
}
