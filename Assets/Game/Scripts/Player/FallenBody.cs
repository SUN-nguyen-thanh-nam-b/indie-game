using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>A picture of someone who just died: falls, melts into cold mist and is gone. Nobody can touch it.</summary>
    [DefaultExecutionOrder(-10)]
    public sealed class FallenBody : MonoBehaviour
    {
        const float MistHeight = 0.15f;
        const float LetsGo = 0.3f;

        [SerializeField] Material melting;
        [SerializeField] GameObject mist;

        MeltingParts parts;
        LeftPose left;
        float age;

        /// <summary>Takes over the pose and the looks the body has right now.</summary>
        public void Take(CharacterBody body)
        {
            body.GetComponent<LivingSpine>().Bend();
            var from = body.transform;
            transform.SetPositionAndRotation(from.position, from.rotation);
            var copy = Instantiate(body.gameObject, from.position, from.rotation, transform);
            left = new LeftPose(copy.transform);
            var face = copy.GetComponent<LivingFace>();
            face.Shut();
            MeltingParts.Remove(face);
            MeltingParts.Remove(copy.GetComponent<LivingSpine>());
            MeltingParts.Remove(copy.GetComponent<CharacterBody>());
            var animator = copy.GetComponent<Animator>();
            animator.enabled = true;
            animator.Play("Fall", 0, 0f);
        }

        /// <summary>The held torch and the bent back give way to the fall little by little.</summary>
        public void Follow(float seconds)
        {
            if (seconds < LetsGo)
            {
                left.Keep(1f - Mathf.SmoothStep(0f, 1f, seconds / LetsGo));
            }
        }

        public void Melt(float seconds)
        {
            var remains = FallRules.Alpha(seconds);
            if (remains >= 1f)
            {
                return;
            }

            if (remains <= 0f)
            {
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

        void LateUpdate() => Follow(age);

        void OnDestroy() => parts?.Dispose();

        MeltingParts StartMelting()
        {
            var bones = GetComponentsInChildren<Transform>();
            Vector3 OnFloor(string name)
            {
                var spot = bones.First(bone => bone.name == name).position;
                return new Vector3(spot.x, transform.position.y, spot.z);
            }

            var (head, feet) = (OnFloor("head"), (OnFloor("foot_l") + OnFloor("foot_r")) / 2f);
            Instantiate(mist, (head + feet) / 2f + Vector3.up * MistHeight, Quaternion.LookRotation(head - feet));
            return new MeltingParts(GetComponentsInChildren<Renderer>(), melting);
        }
    }
}
