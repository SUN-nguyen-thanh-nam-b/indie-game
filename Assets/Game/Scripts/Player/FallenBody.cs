using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Player
{
    /// <summary>A picture of someone who just died: falls, melts into cold mist and is gone. Nobody can touch it.</summary>
    [DefaultExecutionOrder(-10)]
    public sealed class FallenBody : MonoBehaviour
    {
        const float MistHeight = 0.15f;
        const float LetsGo = 0.3f;

        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int Cutoff = Shader.PropertyToID("_Cutoff");
        static readonly int Left = Shader.PropertyToID("_Left");

        [SerializeField] Material melting;
        [SerializeField] GameObject mist;

        readonly Dictionary<Material, Material> melted = new();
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
            Remove(face);
            Remove(copy.GetComponent<LivingSpine>());
            Remove(copy.GetComponent<CharacterBody>());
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
                Remove(gameObject);
                return;
            }

            if (melted.Count == 0)
            {
                StartMelting();
            }

            foreach (var material in melted.Values)
            {
                material.SetFloat(Left, remains);
            }
        }

        void Update()
        {
            age += Time.deltaTime;
            Melt(age);
        }

        void LateUpdate() => Follow(age);

        void OnDestroy()
        {
            foreach (var material in melted.Values)
            {
                Destroy(material);
            }
        }

        void StartMelting()
        {
            var parts = GetComponentsInChildren<Renderer>();
            foreach (var part in parts)
            {
                part.shadowCastingMode = ShadowCastingMode.Off;
                part.sharedMaterials = part.sharedMaterials.Select(Melted).ToArray();
            }

            var bones = GetComponentsInChildren<Transform>();
            Vector3 OnFloor(string name)
            {
                var spot = bones.First(bone => bone.name == name).position;
                return new Vector3(spot.x, transform.position.y, spot.z);
            }

            var (head, feet) = (OnFloor("head"), (OnFloor("foot_l") + OnFloor("foot_r")) / 2f);
            Instantiate(mist, (head + feet) / 2f + Vector3.up * MistHeight, Quaternion.LookRotation(head - feet));
        }

        Material Melted(Material own)
        {
            if (!melted.TryGetValue(own, out var copy))
            {
                copy = new Material(melting);
                copy.SetTexture(BaseMap, own.GetTexture(BaseMap));
                copy.SetTextureScale(BaseMap, own.GetTextureScale(BaseMap));
                copy.SetColor(BaseColor, own.GetColor(BaseColor));
                copy.SetFloat(Cutoff, own.IsKeywordEnabled("_ALPHATEST_ON") ? own.GetFloat(Cutoff) : 0f);
                melted[own] = copy;
            }

            return copy;
        }

        static void Remove(Object thing)
        {
            if (Application.isPlaying)
            {
                Destroy(thing);
            }
            else
            {
                DestroyImmediate(thing);
            }
        }
    }
}
