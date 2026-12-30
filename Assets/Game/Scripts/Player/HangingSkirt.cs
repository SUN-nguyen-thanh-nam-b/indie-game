using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Player
{
    /// <summary>
    /// Lets a skirt fall by its own weight over legs and floor. Its bones come with the garment, made in
    /// tools/blender/characters/wardrobe_skirt.py; the first of each strand goes along with the hem of the top.
    /// </summary>
    [DefaultExecutionOrder(10)]
    public sealed class HangingSkirt : MonoBehaviour
    {
        const string Prefix = "skirt_";
        /// <summary>How strongly wool goes back to its cut, per second, on somebody upright and on somebody who lies.</summary>
        const float Keeps = 3f;
        const float KeepsLying = 0.3f;
        /// <summary>The share of the way of the hips, and of a turn on the spot, that the cloth goes along without being dragged.</summary>
        const float Along = 0.9f;
        const float Jump = 1f;
        /// <summary>How much a sewn hem goes on in the direction of the wool above it; without that it flips over when a knee folds it.</summary>
        const float HemStiff = 0.7f;
        /// <summary>Metres by which a lifted thigh pushes the wool out right under the hem of the top.</summary>
        const float Gives = 0.04f;
        /// <summary>Metres of the wool above the floor.</summary>
        const float Floor = 0.01f;
        /// <summary>Seconds that wool out of sight goes on, and those it is given to come down from its cut when it hangs again.</summary>
        const float Lingers = 0.25f;
        const float ComesDown = 0.25f;

        [SerializeField, HideInInspector] HangingHem hem;
        [SerializeField, HideInInspector] Transform ground;
        [SerializeField, HideInInspector] Transform[] joints;
        [SerializeField, HideInInspector] Transform[] bones;
        [SerializeField, HideInInspector] Vector3[] rest;
        [SerializeField, HideInInspector] Quaternion[] turned;
        [SerializeField, HideInInspector] StrandCloth cloth;
        [SerializeField, HideInInspector] int rows;
        [SerializeField, HideInInspector] Vector3 stood;
        [SerializeField, HideInInspector] float faced;
        [SerializeField, HideInInspector] bool hangs;
        [SerializeField, HideInInspector] float unseen;
        [SerializeField, HideInInspector] Renderer[] wool = { };

        Vector3[] shape;
        Vector3[] looks;
        ClothLimb[] limbs;

        /// <summary>Gives the body the bones that a skirt brings along; other garments bring none. Dropping this object takes them away again.</summary>
        public static HangingSkirt AddTo(HangingHem hem, Transform figure, IEnumerable<Transform> garment)
        {
            var own = garment.Where(bone => bone.name.StartsWith(Prefix)).Distinct().OrderBy(bone => bone.name).ToArray();
            if (own.Length == 0)
            {
                return null;
            }

            var hips = hem.transform;
            var skirt = new GameObject("Skirt").AddComponent<HangingSkirt>();
            skirt.transform.SetParent(hips, false);
            (skirt.hem, skirt.ground) = (hem, figure);
            skirt.joints = ClothLegs.Joints(hips);
            skirt.rows = own.Count(bone => bone.name.StartsWith(own[0].name[..^1]));
            skirt.rest = own.Select(bone => bone.localPosition).ToArray();
            skirt.bones = own.Select(bone =>
            {
                var copy = new GameObject(bone.name).transform;
                copy.SetParent(skirt.transform, false);
                copy.SetLocalPositionAndRotation(bone.localPosition, bone.localRotation);
                return copy;
            }).ToArray();
            skirt.cloth = new StrandCloth(skirt.rows, skirt.rest);
            skirt.turned = Enumerable.Range(0, own.Length).Select(i => Quaternion.Inverse(skirt.Lie(skirt.rest, i, skirt.rest[i] + hem.Up)) * own[i].localRotation).ToArray();
            return skirt;
        }

        public Transform[] Bones => bones;

        public void Watch(Renderer[] parts) => wool = parts;

        /// <summary>In the picture of a camera, and not as somebody's own shadow only.</summary>
        public bool IsSeen => System.Array.Exists(wool, part => part.enabled && part.isVisible && part.shadowCastingMode != ShadowCastingMode.ShadowsOnly);

        /// <summary>Leaves the wool as it is until the next time it hangs, which starts from the hips.</summary>
        public void Rest() => hangs = false;

        public void Hang(float seconds)
        {
            Prepare();
            var hips = transform.parent;
            for (var i = 0; i < rest.Length; i++)
            {
                shape[i] = hem.Carry(rest[i]);
            }

            var (way, around) = (hips.position - stood, stood);
            var turn = Mathf.DeltaAngle(faced, ground.eulerAngles.y);
            (stood, faced) = (hips.position, ground.eulerAngles.y);
            var wakes = !hangs || way.magnitude > Jump;
            if (wakes)
            {
                cloth.Reset(shape);
                hangs = true;
            }
            else
            {
                cloth.Shift(way * Along, Quaternion.AngleAxis(turn * Along, Vector3.up), around);
            }

            if (seconds > 0f)
            {
                var size = ground.lossyScale.y;
                Look(hips);
                ClothLegs.Reach(limbs, joints, -hips.TransformDirection(hem.Up), hips.TransformDirection(hem.Ahead).normalized, size);
                GiveWay(Gives * size);
                cloth.Fall(wakes ? ComesDown : seconds, hips.lossyScale.y, shape, Mathf.Lerp(KeepsLying, Keeps, hem.Upright), looks, limbs, ground.position.y + Floor * size, wakes);
            }

            for (var i = 0; i < bones.Length; i++)
            {
                bones[i].SetPositionAndRotation(cloth.Shown[i], Lie(cloth.Shown, i, i % rows == 0 ? hem.Carry(rest[i] + hem.Up) : Vector3.zero) * turned[i]);
            }
        }

        /// <summary>Room to work in; a copy of the body starts without it.</summary>
        void Prepare()
        {
            if (shape == null)
            {
                (shape, looks, limbs) = (new Vector3[rest.Length], new Vector3[rest.Length / rows], new ClothLimb[ClothLegs.Limbs]);
            }
        }

        /// <summary>How the cloth lies round a point: from its neighbours aside, and those above and below.</summary>
        Quaternion Lie(Vector3[] spots, int index, Vector3 aboveFirst)
        {
            var row = index % rows;
            var up = spots[index] - (row == 0 ? aboveFirst : spots[index - 1]);
            if (row < rows - 1)
            {
                up = up.normalized + (spots[index + 1] - spots[index]).normalized;
            }
            else
            {
                up = up.normalized + (spots[index - 1] - spots[index - 2]).normalized * HemStiff;
            }

            return Quaternion.LookRotation(Vector3.Cross(spots[cloth.Beside(index)] - spots[cloth.Beside(index, -1)], up), -up);
        }

        void Look(Transform hips)
        {
            var middle = Vector3.zero;
            foreach (var spot in rest)
            {
                middle += spot / rest.Length;
            }

            for (var strand = 0; strand < looks.Length; strand++)
            {
                looks[strand] = hips.TransformDirection(Vector3.ProjectOnPlane(rest[strand * rows] - middle, hem.Up)).normalized;
            }
        }

        void GiveWay(float most)
        {
            for (var i = 0; i < shape.Length; i += rows)
            {
                var way = Vector3.zero;
                foreach (var limb in limbs)
                {
                    way += limb.PushOut(shape[i] + way, looks[i / rows]);
                }

                shape[i] += Vector3.ClampMagnitude(way, most);
            }
        }

        /// <summary>Works the wool out while somebody sees it, and a little longer: a new body has not been drawn yet in its first frame.</summary>
        public void Follow(bool isSeen, float seconds)
        {
            unseen = isSeen ? 0f : unseen + seconds;
            if (unseen < Lingers)
            {
                Hang(seconds);
            }
            else
            {
                Rest();
            }
        }

        void LateUpdate() => Follow(IsSeen, Time.deltaTime);
    }
}
