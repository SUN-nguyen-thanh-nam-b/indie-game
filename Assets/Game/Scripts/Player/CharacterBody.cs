using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// A character put together from a body and one model per outfit slot, all hanging on the body's skeleton.
    /// The look (side, ghost, own shadow) is remembered and holds for whatever is put on later.
    /// </summary>
    [RequireComponent(typeof(Animator), typeof(LODGroup))]
    public sealed class CharacterBody : MonoBehaviour
    {
        const string Hands = "Hands";
        const string FarMesh = "far";
        const string Hips = "pelvis";
        const float Reach = 1.25f;

        static readonly OutfitSlot[] Slots = (OutfitSlot[])Enum.GetValues(typeof(OutfitSlot));

        [SerializeField] CharacterCatalog catalog;

        readonly Dictionary<string, Transform> bones = new();
        readonly Dictionary<OutfitSlot, (string key, List<BodyPart> parts, HangingSkirt skirt)> worn = new();
        readonly List<BodyPart> skin = new();
        readonly List<BodyPart> held = new();
        readonly List<Renderer> parts = new();
        string character;
        BodyMode mode;
        BodyLook look;

        public event Action Dressed;

        public Animator Animator => GetComponent<Animator>();

        /// <summary>Everything drawn right now; the same list follows every change of clothes.</summary>
        public IReadOnlyList<Renderer> Parts => parts;

        IEnumerable<BodyPart> Shown => skin.Where(part => part.Renderer.gameObject.activeSelf)
            .Concat(worn.Values.SelectMany(item => item.parts)).Concat(held.Where(part => part.Renderer != null));

        /// <summary>Puts on what changed. Another character gets a new skeleton, which drops what was held.</summary>
        public void Dress(CharacterProfile profile, Outfit outfit)
        {
            if (profile.Id != character)
            {
                Embody(profile);
            }

            foreach (var slot in Slots)
            {
                Wear(slot, outfit.Item(slot), profile, outfit.Variant(slot));
            }

            foreach (var hand in skin.Where(part => part.Renderer.name.StartsWith(Hands)))
            {
                hand.Renderer.gameObject.SetActive(outfit.Item(OutfitSlot.Gloves) == null);
            }

            HipWidth = catalog.HipWidth(outfit.Item(OutfitSlot.Top), profile.Build);
            HipLean = catalog.HipLean(outfit.Item(OutfitSlot.Top), profile.Build);
            Refresh();
            Dressed?.Invoke();
        }

        /// <summary>Metres from the middle of the body to the outside of what it wears where the walkie hangs, for a body of height 1.</summary>
        public float HipWidth { get; private set; }

        /// <summary>Degrees by which the clothes lean in towards the waist there.</summary>
        public float HipLean { get; private set; }

        public Transform Bone(string name) => bones[name];

        /// <summary>Gives something that hangs on a bone the look of the body; twice is as good as once.</summary>
        public void AddHeld(params Renderer[] things)
        {
            held.AddRange(things.Where(thing => held.All(known => known.Renderer != thing)).Select(thing => new BodyPart(thing)).ToList());
            Refresh();
        }

        public void Show(BodyMode bodyMode, BodyLook bodyLook)
        {
            mode = bodyMode;
            look = bodyLook;
            foreach (var part in Shown)
            {
                part.Show(mode, look, catalog.Material(look));
            }
        }

        void Embody(CharacterProfile profile)
        {
            foreach (var child in transform.Cast<Transform>().ToList())
            {
                Drop(child.gameObject);
            }

            bones.Clear();
            worn.Clear();
            skin.Clear();
            held.Clear();
            character = profile.Id;
            transform.localScale = Vector3.one * profile.Height;

            var model = Instantiate(catalog.Body(profile.Id), transform, false);
            foreach (var child in model.transform.Cast<Transform>().ToList())
            {
                child.SetParent(transform, false);
            }

            Drop(model);
            foreach (var bone in GetComponentsInChildren<Transform>())
            {
                bones.TryAdd(bone.name, bone);
            }

            foreach (var part in GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                Enclose(part);
            }

            HangingHem.AddTo(bones[Hips], transform);
            skin.AddRange(GetComponentsInChildren<Renderer>().Select(part => new BodyPart(part)));
            Animator.runtimeAnimatorController = catalog.Controller(profile.Build);
            Animator.Rebind();
        }

        void Wear(OutfitSlot slot, string item, CharacterProfile profile, string variant)
        {
            var key = item == null ? null : variant == null ? item : $"{item}_{variant}";
            if (worn.TryGetValue(slot, out var old))
            {
                if (old.key == key)
                {
                    return;
                }

                old.parts.ForEach(part => Drop(part.Renderer.gameObject));
                worn.Remove(slot);
                if (old.skirt != null)
                {
                    Drop(old.skirt.gameObject);
                }
            }

            if (key == null)
            {
                return;
            }

            var meshes = catalog.Item(item, profile.Build, variant).GetComponentsInChildren<SkinnedMeshRenderer>();
            var skirt = HangingSkirt.AddTo(bones[Hips].GetComponent<HangingHem>(), transform, meshes.SelectMany(mesh => mesh.bones));
            foreach (var bone in skirt != null ? skirt.Bones : Array.Empty<Transform>())
            {
                bones[bone.name] = bone;
            }

            worn[slot] = (key, meshes
                .Select(source => new BodyPart(Hang(source, source.name == FarMesh ? key + BodyDistance.Far : key,
                    catalog.Materials(item, profile.Id, source.sharedMaterials)))).ToList(), skirt);
        }

        SkinnedMeshRenderer Hang(SkinnedMeshRenderer source, string partName, Material[] materials)
        {
            var part = new GameObject(partName).AddComponent<SkinnedMeshRenderer>();
            part.gameObject.layer = gameObject.layer;
            part.transform.SetParent(transform, false);
            part.sharedMesh = source.sharedMesh;
            part.sharedMaterials = materials;
            part.bones = source.bones.Select(bone => bones[bone.name]).ToArray();
            Enclose(part);
            return part;
        }

        /// <summary>The model's own box fits its rest pose only; a raised hand outside it would not be drawn.</summary>
        void Enclose(SkinnedMeshRenderer part)
        {
            part.rootBone = bones[Hips];
            part.localBounds = new Bounds(Vector3.zero, Vector3.one * (2f * Reach / part.rootBone.lossyScale.y * transform.lossyScale.y));
        }

        void Refresh()
        {
            Show(mode, look);
            parts.Clear();
            parts.AddRange(Shown.Select(part => part.Renderer));

            BodyDistance.Set(GetComponent<LODGroup>(), parts);
        }

        static void Drop(GameObject piece)
        {
            piece.transform.SetParent(null);
            piece.SetActive(false);
            if (Application.isPlaying)
            {
                Destroy(piece);
            }
            else
            {
                DestroyImmediate(piece);
            }
        }
    }
}
