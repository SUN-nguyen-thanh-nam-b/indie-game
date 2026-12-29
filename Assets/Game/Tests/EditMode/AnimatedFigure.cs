using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Game.Editor;
using Game.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Somebody at scale 1 with the game's animator, moved by hand frame by frame.</summary>
    public abstract class AnimatedFigure
    {
        protected const float Frame = 1f / 60f;

        readonly string id;

        protected GameObject figure;
        protected Animator animator;

        protected AnimatedFigure(string id) => this.id = id;

        protected static CharacterCatalog Catalog => Wardrobe.Catalog;

        protected CharacterProfile Who => CharacterRoster.For(id);

        [SetUp]
        public void SetUp()
        {
            var body = new GameObject("Body").AddComponent<CharacterBody>();
            figure = body.gameObject;
            var serialized = new SerializedObject(body);
            serialized.FindProperty("catalog").objectReferenceValue = Catalog;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            body.Dress(Who, Who.Outfit);
            figure.transform.localScale = Vector3.one;
            animator = body.Animator;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(figure);

        protected void Rest()
        {
            animator.Rebind();
            animator.SetFloat("StepRate", 1f);
        }

        protected void Run(float seconds)
        {
            for (var time = 0f; time < seconds; time += Frame)
            {
                animator.Update(Frame);
            }

            Hang(Frame);
        }

        /// <summary>One round of a movement that repeats, so that loose cloth already swings along; nothing for a movement that happens once.</summary>
        protected void WarmUp(AnimationClip clip)
        {
            for (var time = 0f; clip.isLooping && time < clip.length; time += Frame)
            {
                clip.SampleAnimation(animator.gameObject, time);
                Hang(Frame);
            }
        }

        /// <summary>What the clothes do after every frame of the game.</summary>
        protected void Hang(float seconds)
        {
            figure.GetComponentInChildren<HangingHem>().Hang();
            figure.GetComponentInChildren<HangingSkirt>()?.Hang(seconds);
        }

        protected Transform Bone(string name) => figure.GetComponentsInChildren<Transform>().First(bone => bone.name == name);

        /// <summary>The near mesh of something worn.</summary>
        protected SkinnedMeshRenderer Part(string item) => figure.GetComponent<CharacterBody>().Parts.OfType<SkinnedMeshRenderer>()
            .First(part => part.sharedMaterials.Length > 0 && (part.name == item || AssetDatabase.GetAssetPath(part.sharedMesh).Contains(item)) && !part.name.EndsWith("Far") && !part.name.EndsWith("far"));

        protected static List<Vector3> Points(SkinnedMeshRenderer part)
        {
            var baked = new Mesh();
            part.BakeMesh(baked, true);
            var points = baked.vertices.Select(part.transform.TransformPoint).ToList();
            Object.DestroyImmediate(baked);
            return points;
        }
    }
}
