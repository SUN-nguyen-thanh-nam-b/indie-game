using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    public static class SealTexturePainter
    {
        public const string TexturePath = "Assets/Game/Art/Textures/seal/seal_circle.png";
        const int Size = 1024;
        const float Half = Size / 2f;
        const float Outer = 0.47f * Size;
        const float Inner = 0.40f * Size;
        const int Points = 7;
        const int Marks = 21;

        readonly struct Stroke
        {
            public Stroke(Vector2 a, Vector2 b, float width, float ring = -1f)
            {
                A = a;
                B = b;
                Width = width;
                Ring = ring;
            }

            public Vector2 A { get; }
            public Vector2 B { get; }
            public float Width { get; }
            public float Ring { get; }

            public float Distance(Vector2 p)
            {
                if (Ring >= 0f)
                {
                    return Mathf.Abs((p - A).magnitude - Ring);
                }

                var ab = B - A;
                var t = Mathf.Clamp01(Vector2.Dot(p - A, ab) / ab.sqrMagnitude);
                return (p - (A + ab * t)).magnitude;
            }
        }

        public static Texture2D Paint()
        {
            var strokes = Strokes();
            var pixels = new Color32[Size * Size];
            var reach = Outer + 12f;
            for (var y = 0; y < Size; y++)
            {
                for (var x = 0; x < Size; x++)
                {
                    var p = new Vector2(x + 0.5f - Half, y + 0.5f - Half);
                    if (p.magnitude > reach)
                    {
                        continue;
                    }

                    var alpha = 0f;
                    foreach (var stroke in strokes)
                    {
                        alpha = Mathf.Max(alpha, Mathf.Clamp01(stroke.Width / 2f + 0.5f - stroke.Distance(p)));
                    }

                    pixels[y * Size + x] = new Color32(255, 240, 230, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }

            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            Directory.CreateDirectory(Path.GetDirectoryName(TexturePath));
            File.WriteAllBytes(TexturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(TexturePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
        }

        static List<Stroke> Strokes()
        {
            var strokes = new List<Stroke>
            {
                new(Vector2.zero, Vector2.zero, 14f, Outer),
                new(Vector2.zero, Vector2.zero, 9f, Inner),
                new(Vector2.zero, Vector2.zero, 6f, 0.16f * Size),
            };
            for (var i = 0; i < Points; i++)
            {
                var tip = Polar(Inner, i * 360f / Points);
                strokes.Add(new Stroke(tip, Polar(Inner, (i + 3) * 360f / Points), 10f));
                strokes.Add(new Stroke(tip, tip, 6f, 0.025f * Size));
            }

            var middle = (Outer + Inner) / 2f;
            var span = (Outer - Inner) * 0.3f;
            for (var i = 0; i < Marks; i++)
            {
                var angle = (i + 0.5f) * 360f / Marks;
                var centre = Polar(middle, angle);
                switch (i % 3)
                {
                    case 0:
                        strokes.Add(new Stroke(Polar(middle - span, angle), Polar(middle + span, angle), 6f));
                        break;
                    case 1:
                        strokes.Add(new Stroke(centre, centre, 5f, span * 0.7f));
                        break;
                    default:
                        var a = Polar(middle + span, angle);
                        var b = Polar(middle - span, angle - 2.2f);
                        var c = Polar(middle - span, angle + 2.2f);
                        strokes.Add(new Stroke(a, b, 5f));
                        strokes.Add(new Stroke(b, c, 5f));
                        strokes.Add(new Stroke(c, a, 5f));
                        break;
                }
            }

            return strokes;
        }

        static Vector2 Polar(float radius, float degrees)
        {
            var radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * radius;
        }
    }
}
