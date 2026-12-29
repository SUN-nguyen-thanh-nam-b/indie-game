using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
        const float KeepsLying = 1f;
        /// <summary>The share of the way of the hips, and of a turn on the spot, that the cloth goes along without being dragged.</summary>
        const float Along = 0.9f;
        const float Jump = 1f;
        /// <summary>
        /// Down a leg with wool on it: which joint it is measured from, the share of the way to the next one, the metres by which
        /// the flesh lies ahead of the bone, and how thick it is from there.
        /// </summary>
        static readonly (int joint, float share, float ahead, float thick)[] Shape =
        {
            (0, 0f, 0.005f, 0.118f), (0, 0.5f, 0.018f, 0.105f), (1, 0f, 0f, 0.086f), (1, 0.35f, -0.025f, 0.094f), (1, 1f, -0.01f, 0.065f),
        };

        /// <summary>Metres by which a lifted thigh pushes the wool out right under the hem of the top.</summary>
        const float Gives = 0.04f;
        /// <summary>Metres of the wool above the floor.</summary>
        const float Floor = 0.01f;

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
            skirt.joints = new[] { "_l", "_r" }.SelectMany(side => new[] { "thigh" + side, $"thigh{side}/calf{side}", $"thigh{side}/calf{side}/foot{side}" }).Select(hips.Find).ToArray();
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
            if (!hangs || way.magnitude > Jump)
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
                Reach(hips, size);
                GiveWay(Gives * size);
                cloth.Fall(seconds, hips.lossyScale.y, shape, Mathf.Lerp(KeepsLying, Keeps, hem.Upright), looks, limbs, ground.position.y + Floor * size);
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
                (shape, looks, limbs) = (new Vector3[rest.Length], new Vector3[rest.Length / rows], new ClothLimb[2 * (Shape.Length - 1)]);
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

        void Reach(Transform hips, float size)
        {
            var (down, ahead) = (-hips.TransformDirection(hem.Up), hips.TransformDirection(hem.Ahead).normalized);
            for (var i = 0; i < limbs.Length; i++)
            {
                var part = i % (Shape.Length - 1);
                var leg = i / (Shape.Length - 1) * 3;
                var (from, to) = (Shape[part], Shape[part + 1]);
                var outside = Quaternion.FromToRotation(down, joints[leg + from.joint + 1].position - joints[leg + from.joint].position);
                limbs[i] = new ClothLimb
                {
                    From = Middle(leg, from) + outside * ahead * (from.ahead * size), To = Middle(leg, to) + outside * ahead * (to.ahead * size),
                    FromRadius = from.thick * size, ToRadius = to.thick * size, Outside = outside,
                };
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

        Vector3 Middle(int leg, (int joint, float share, float ahead, float thick) ring) =>
            Vector3.Lerp(joints[leg + ring.joint].position, joints[leg + ring.joint + 1].position, ring.share);

        void LateUpdate() => Hang(Time.deltaTime);
    }
}
