using Game.Core;
using UnityEngine;

namespace Game.Haunt
{
    [RequireComponent(typeof(Monster))]
    public sealed class MonsterSway : MonoBehaviour
    {
        const float Smoothing = 8f;
        const float FallSpeed = 2.5f;

        static readonly Quaternion Lying = Quaternion.Euler(-86f, 0f, 0f);

        [SerializeField] Transform body;

        Monster monster;
        MonsterBody worn;
        Vector3 last;
        Vector3 velocity;
        float phase;
        float fallen;

        void Awake()
        {
            monster = GetComponent<Monster>();
            worn = GetComponent<MonsterBody>();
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
            fallen = Mathf.MoveTowards(fallen, monster.RisesAt > 0 ? 1f : 0f, FallSpeed * Time.deltaTime);
            var figure = worn.Figure;
            if (figure != null && !figure.Glides)
            {
                return;
            }

            var swaying = figure != null ? figure.transform : body;
            swaying.localPosition = Vector3.up * Mathf.Lerp(MonsterLook.Bob(Time.time + phase, monster.Kind), 0.2f, fallen);
            swaying.localRotation = Quaternion.Slerp(Quaternion.Euler(forward * MonsterLook.Lean(velocity), 0f, 0f), Lying, fallen);
        }
    }
}
