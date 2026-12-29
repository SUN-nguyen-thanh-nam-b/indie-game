using System.Linq;
using Game.Core;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The picture of the skin lies evenly on the hands; a triangle that spans two places of it shows as stripes on the palm.</summary>
    public sealed class HandSkinTests
    {
        static readonly string[] People = CharacterRoster.All.Select(person => person.Id).ToArray();

        [Test]
        public void Skin_is_not_torn([ValueSource(nameof(People))] string person, [Values("Hands", "HandsFar")] string part)
        {
            var hands = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterModels.BodyPath(person)).GetComponentsInChildren<SkinnedMeshRenderer>().First(renderer => renderer.name == part);
            var mesh = hands.sharedMesh;
            var (corners, picture, triangles) = (mesh.vertices, mesh.uv, mesh.triangles);
            var size = hands.transform.lossyScale.x;
            var torn = Enumerable.Range(0, triangles.Length / 3).Count(i =>
            {
                var (a, b, c) = (triangles[3 * i], triangles[3 * i + 1], triangles[3 * i + 2]);
                return new[] { (a, b), (b, c), (c, a) }.Any(edge =>
                    Vector2.Distance(picture[edge.Item1], picture[edge.Item2]) > 0.03f + 2f * size * Vector3.Distance(corners[edge.Item1], corners[edge.Item2]));
            });
            Assert.That(torn, Is.Zero, "triangles that span two places of the skin");
        }
    }
}
