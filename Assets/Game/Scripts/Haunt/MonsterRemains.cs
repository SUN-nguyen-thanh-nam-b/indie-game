using Game.Core;
using Game.Player;
using UnityEngine;

namespace Game.Haunt
{
    /// <summary>What is left of a monster for a moment after it died: it stands still and goes away like the players do. Nobody can touch it.</summary>
    public sealed class MonsterRemains : MonoBehaviour
    {
        const float MistHeight = 1f;

        [SerializeField] Material melting;
        [SerializeField] GameObject mist;

        MeltingParts parts;
        float age;

        /// <summary>Takes the figure itself, in the pose it has right now.</summary>
        public void Take(MonsterFigure figure)
        {
            if (figure.TryGetComponent<SteadyTorso>(out var torso))
            {
                torso.Hold();
            }

            var from = figure.transform;
            transform.SetPositionAndRotation(from.position, from.rotation);
            from.SetParent(transform, true);
            foreach (var animator in GetComponentsInChildren<Animator>())
            {
                animator.enabled = false;
            }

            foreach (var part in figure.GetComponentsInChildren<MonoBehaviour>())
            {
                part.enabled = false;
            }
        }

        public void Melt(float seconds)
        {
            var remains = MonsterLook.Remains(seconds);
            if (remains >= 1f)
            {
                return;
            }

            if (remains <= 0f)
            {
                parts?.Dispose();
                MeltingParts.Remove(gameObject);
                return;
            }

            parts ??= StartMelting();
            parts.Melt(remains);
        }

        void Update()
        {
            age += Time.deltaTime;
            Melt(age);
        }

        void OnDestroy() => parts?.Dispose();

        /// <summary>The bank of mist that lies along the fallen stands on its end around whoever stands.</summary>
        MeltingParts StartMelting()
        {
            Instantiate(mist, transform.position + Vector3.up * MistHeight, Quaternion.LookRotation(Vector3.up, transform.forward));
            return new MeltingParts(GetComponentsInChildren<Renderer>(), melting);
        }
    }
}
