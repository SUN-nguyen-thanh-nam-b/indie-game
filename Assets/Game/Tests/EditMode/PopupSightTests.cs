using Game.UI;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class PopupSightTests
    {
        static readonly Vector3 Eye = new(500f, 1.6f, 500f);
        static readonly Vector3 Point = new(500f, 2.1f, 506f);

        GameObject block;

        [TearDown]
        public void TearDown()
        {
            if (block != null)
            {
                Object.DestroyImmediate(block);
            }
        }

        void Place(Vector3 position, Vector3 size)
        {
            block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.transform.position = position;
            block.transform.localScale = size;
            Physics.SyncTransforms();
        }

        [Test]
        public void Open_line_is_clear()
        {
            Assert.That(PopupSight.Clear(Eye, Point), Is.True);
        }

        [Test]
        public void Wall_between_hides_the_popup()
        {
            Place(new Vector3(500f, 2f, 503f), new Vector3(4f, 4f, 0.2f));
            Assert.That(PopupSight.Clear(Eye, Point), Is.False);
        }

        [Test]
        public void The_struck_body_under_the_popup_does_not_hide_it()
        {
            Place(new Vector3(500f, 1.7f, 506f), new Vector3(0.6f, 0.6f, 0.6f));
            Assert.That(PopupSight.Clear(Eye, Point), Is.True);
        }
    }
}
