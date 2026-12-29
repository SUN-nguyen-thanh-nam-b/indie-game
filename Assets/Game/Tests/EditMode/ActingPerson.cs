using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Somebody dressed who acts frame by frame, as in the game.</summary>
    public abstract class ActingPerson
    {
        const float Frame = 1f / 60f;

        protected readonly CharacterProfile who;
        readonly WalkieArm arm = new();

        GameObject player;
        protected CharacterBody body;
        HeldItems held;
        LivingSpine spine;
        protected float pitch;

        protected ActingPerson(string id) => who = CharacterRoster.For(id);

        [SetUp]
        public void SetUp()
        {
            player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Player.prefab"));
            body = player.GetComponentInChildren<CharacterBody>();
            held = player.GetComponent<HeldItems>();
            spine = body.GetComponent<LivingSpine>();
            body.Dress(who, who.Outfit);
            body.transform.localScale = Vector3.one;
            body.Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            body.Animator.Rebind();
            body.Animator.SetFloat("StepRate", 1f);
            body.Animator.SetBool("TorchUp", true);
            pitch = 0f;
            Run(0.5f).Count();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(player);

        /// <summary>Goes on frame by frame, as in the game, and tells the time.</summary>
        protected IEnumerable<float> Run(float seconds)
        {
            for (var time = 0f; time < seconds; time += Frame)
            {
                spine.Straighten();
                body.Animator.SetFloat("LookPitch", pitch);
                body.Animator.Update(Frame);
                spine.Aim(pitch, 0f);
                spine.Bend();
                body.GetComponentInChildren<HangingHem>().Hang();
                arm.Follow(body.Animator);
                held.Carry(true, true, arm.Holds);
                held.Settle(Frame);
                yield return time;
            }
        }

        protected Vector3 At(string bone) => body.Bone(bone).position;

        protected SkinnedMeshRenderer Worn(string part) => body.Parts.OfType<SkinnedMeshRenderer>()
            .First(mesh => mesh.name == part || (!mesh.name.EndsWith("far", System.StringComparison.OrdinalIgnoreCase) && AssetDatabase.GetAssetPath(mesh.sharedMesh).Contains(part)));

        protected static List<Vector3> Points(SkinnedMeshRenderer part)
        {
            var baked = new Mesh();
            part.BakeMesh(baked, true);
            var points = baked.vertices.Select(part.transform.TransformPoint).ToList();
            Object.DestroyImmediate(baked);
            return points;
        }

        /// <summary>The top without its sleeves.</summary>
        protected (SkinnedMeshRenderer coat, int[] trunk) Trunk(string top = null)
        {
            var coat = Worn(top ?? who.Outfit.Item(OutfitSlot.Top));
            var sleeves = coat.bones.Select(bone => bone.IsChildOf(body.Bone("upperarm_r")) || bone.IsChildOf(body.Bone("upperarm_l"))).ToArray();
            var weights = coat.sharedMesh.boneWeights;
            return (coat, coat.sharedMesh.triangles.Select((index, corner) => (index, face: corner / 3)).GroupBy(corner => corner.face, corner => corner.index)
                .Where(face => face.All(index => !sleeves[weights[index].boneIndex0])).SelectMany(face => face).ToArray());
        }
    }
}
