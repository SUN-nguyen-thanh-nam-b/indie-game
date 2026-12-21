using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    static class ModelBounds
    {
        public static Bounds Of(string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.That(asset, Is.Not.Null, $"{path} missing");
            var model = Object.Instantiate(asset);
            try
            {
                var renderers = model.GetComponentsInChildren<Renderer>();
                Assert.That(renderers, Is.Not.Empty, $"{path} has no renderer");
                var bounds = renderers[0].bounds;
                foreach (var renderer in renderers)
                {
                    bounds.Encapsulate(renderer.bounds);
                }

                return bounds;
            }
            finally
            {
                Object.DestroyImmediate(model);
            }
        }
    }
}
