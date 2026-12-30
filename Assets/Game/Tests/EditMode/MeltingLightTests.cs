using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Tests.EditMode
{
    /// <summary>The edges and the inside of a melting body are mist, which is as bright as the light that falls on it.</summary>
    public sealed class MeltingLightTests
    {
        const int Size = 32;

        static readonly Vector3 Away = new(0f, -500f, 0f);

        readonly List<Object> made = new();
        Scene scene;

        [SetUp]
        public void SetUp() => scene = EditorSceneManager.NewPreviewScene();

        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.ClosePreviewScene(scene);
            made.ForEach(Object.DestroyImmediate);
            made.Clear();
        }

        [Test]
        public void Nothing_glows_where_no_lamp_shines([Values(0f, 180f)] float turned)
        {
            var (dark, lit) = (Brightest(turned, 0f), Brightest(turned, 12f));

            Assert.That(dark, Is.LessThan(0.05f), $"in the dark; {lit:0.00} in the light of a lamp");
            Assert.That(lit, Is.GreaterThan(0.12f), $"in the light of a lamp; {dark:0.00} in the dark");
        }

        /// <param name="turned">180 shows the inside.</param>
        float Brightest(float turned, float lamp)
        {
            var sheet = new GameObject("sheet", typeof(MeshFilter), typeof(MeshRenderer));
            sheet.GetComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            var cloth = new Material(Shader.Find("Game/Melting"));
            cloth.SetFloat("_Left", 0.5f);
            cloth.SetColor("_BaseColor", Color.black);
            sheet.GetComponent<MeshRenderer>().sharedMaterial = cloth;
            sheet.transform.SetPositionAndRotation(Away, Quaternion.Euler(0f, turned, 0f));
            var light = new GameObject("lamp").AddComponent<Light>();
            (light.type, light.range, light.intensity) = (LightType.Point, 10f, lamp);
            light.transform.position = Away + new Vector3(0.5f, 0.5f, -2f);
            var eye = new GameObject("eye").AddComponent<Camera>();
            var target = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            (eye.scene, eye.targetTexture, eye.orthographic, eye.orthographicSize, eye.clearFlags, eye.backgroundColor) = (scene, target, true, 0.5f, CameraClearFlags.SolidColor, Color.black);
            eye.transform.position = Away + Vector3.back * 2f;
            foreach (var thing in new[] { sheet, light.gameObject, eye.gameObject })
            {
                SceneManager.MoveGameObjectToScene(thing, scene);
            }

            eye.Render();
            RenderTexture.active = target;
            var picture = new Texture2D(Size, Size, TextureFormat.RGBA32, false, true);
            picture.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
            RenderTexture.active = null;
            eye.targetTexture = null;
            made.AddRange(new Object[] { sheet, light.gameObject, eye.gameObject, cloth, target, picture });
            sheet.SetActive(false);
            light.enabled = false;
            return picture.GetPixels().Max(colour => colour.maxColorComponent);
        }
    }
}
