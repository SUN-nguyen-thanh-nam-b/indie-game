using System.IO;
using System.Linq;
using Game.Core;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Skin and hair as they are painted, seen by the light of a torch.</summary>
    public sealed class FaceColourTests
    {
        /// <summary>The face lies on its side in the picture: up is towards smaller u, and v runs from ear to ear.</summary>
        static readonly Rect Face = Rect.MinMaxRect(0.22f, 0.38f, 0.48f, 0.62f);
        static readonly Vector2 Mouth = new(0.398f, 0.497f);
        const float HalfMouth = 0.03f;

        static Texture2D Painted(string id)
        {
            var picture = new Texture2D(2, 2);
            picture.LoadImage(File.ReadAllBytes($"Assets/Game/Art/Textures/characters/skin_{id}_Color.png"));
            return picture;
        }

        [TestCaseSource(typeof(Wardrobe), nameof(Wardrobe.People))]
        public void Skin_is_not_wet(string id)
        {
            var skin = AssetDatabase.LoadAssetAtPath<Material>(CharacterModels.MaterialPath($"chr_skin_{id}"));

            Assert.That(skin, Is.Not.Null);
            Assert.That(skin.GetFloat("_Smoothness"), Is.LessThanOrEqualTo(0.35f));
        }

        /// <summary>Dark skin holds more red than blue everywhere; where it does not it looks powdered with ash.</summary>
        [TestCase("amara")]
        [TestCase("kofi")]
        public void Dark_skin_is_not_ashen(string id)
        {
            var picture = Painted(id);
            var (width, height) = (picture.width, picture.height);
            var face = picture.GetPixels((int)(Face.x * width), (int)(Face.y * height), (int)(Face.width * width), (int)(Face.height * height));
            var ashen = face.Count(texel => texel.r < 1.75f * texel.b) / (float)face.Length;
            Object.DestroyImmediate(picture);

            Assert.That(ashen, Is.LessThan(0.02f), "share of the face");
        }

        /// <summary>The inside of a dark hand is paler than the face, not more orange.</summary>
        [Test]
        public void Palms_are_paler_than_the_face()
        {
            var picture = Painted("amara");
            var hands = Wardrobe.Model(CharacterModels.BodyPath("amara")).GetComponentsInChildren<SkinnedMeshRenderer>().First(part => part.name == "Hands");
            var tones = hands.sharedMesh.uv.Select(at => picture.GetPixelBilinear(at.x, at.y)).OrderByDescending(tone => tone.grayscale).ToArray();
            var palm = tones.Take(tones.Length / 5).Aggregate((a, b) => a + b) / (tones.Length / 5);
            var cheek = Enumerable.Range(0, 40).Select(step => picture.GetPixelBilinear(Mouth.x - 0.07f - 0.002f * step, Mouth.y + 0.11f)).OrderBy(tone => tone.grayscale).ElementAt(20);
            Object.DestroyImmediate(picture);

            Assert.That(palm.grayscale, Is.GreaterThan(1.2f * cheek.grayscale));
            Assert.That(palm.r / palm.b, Is.LessThan(0.85f * cheek.r / cheek.b), $"palm {palm}, cheek {cheek}");
        }

        [TestCaseSource(typeof(Wardrobe), nameof(Wardrobe.People))]
        public void Corners_of_the_mouth_lie_in_shade(string id)
        {
            var picture = Painted(id);
            float Light(float below, float aside) => picture.GetPixelBilinear(Mouth.x + below, Mouth.y + aside).grayscale;
            var corner = new[] { -1, 1 }.Max(side => Enumerable.Range(0, 5).Average(step => Light(0, side * (HalfMouth - 0.001f * step))));
            var cheek = Enumerable.Range(0, 40).Select(step => Light(-0.07f - 0.002f * step, 0.11f)).OrderBy(light => light).ElementAt(20);
            Object.DestroyImmediate(picture);

            Assert.That(corner / cheek, Is.LessThan(0.65f));
        }

        /// <summary>One grey lock at the ear is a dyed streak; at forty-six it comes everywhere.</summary>
        [Test]
        public void Grey_is_mixed_into_the_hair_of_marta()
        {
            var hair = Wardrobe.Mesh("hair_short_marta_f", "near").sharedMesh;
            float Area(int part)
            {
                var (points, faces) = (hair.vertices, hair.GetTriangles(part));
                return Enumerable.Range(0, faces.Length / 3).Sum(i => Vector3.Cross(points[faces[3 * i + 1]] - points[faces[3 * i]], points[faces[3 * i + 2]] - points[faces[3 * i]]).magnitude);
            }

            var areas = Enumerable.Range(0, hair.subMeshCount).Select(Area).ToArray();
            Assert.That(areas, Has.Length.GreaterThan(1));
            Assert.That(areas.Skip(1).Max() / areas.Sum(), Is.GreaterThan(0.15f), string.Join(" ", areas.Select(area => area.ToString("0.000"))));
        }
    }
}
