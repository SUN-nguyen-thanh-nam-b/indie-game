using System.IO;
using Game.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public sealed class MessPropsTests
    {
        public static readonly string[] Clutter =
        {
            "dirt_pile", "sand_pile", "dirt_patch", "coal_spill", "sack_torn",
            "plaster_chunks", "broken_planks", "broken_crockery", "dead_leaves",
        };

        public static readonly string[] Solid =
        {
            "sack_full", "sack_slumped", "sack_stack", "rubble_pile", "fallen_beam", "chair_toppled", "stool_toppled",
        };

        static readonly string[] All = { "dirt_pile", "sand_pile", "dirt_patch", "coal_spill", "sack_torn", "plaster_chunks", "broken_planks",
            "broken_crockery", "dead_leaves", "sack_full", "sack_slumped", "sack_stack", "rubble_pile", "fallen_beam", "chair_toppled", "stool_toppled" };

        [TestCaseSource(nameof(All))]
        public void Mess_props_are_known(string prop)
        {
            Assert.That(PropSizes.Has(prop), Is.True, $"{prop} has no size");
            Assert.That(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Game/Art/Models/Props/{prop}.fbx"), Is.Not.Null, $"{prop} has no model");
        }

        [TestCaseSource(nameof(All))]
        public void Low_mess_is_clutter_and_tall_mess_is_solid(string prop)
        {
            var low = PropSizes.Of(prop).y < 0.3f;
            Assert.That(PropSizes.IsClutter(prop), Is.EqualTo(low), $"{prop}: {PropSizes.Of(prop).y:F2} m high");
            Assert.That(PropSizes.IsDressing(prop), Is.False);
            Assert.That(System.Array.IndexOf(Clutter, prop) >= 0, Is.EqualTo(low), $"{prop} is in the wrong list");
        }

        [Test]
        public void Mess_props_are_credited()
        {
            var credits = File.ReadAllText("docs/art-credits.md");
            foreach (var prop in All)
            {
                Assert.That(credits, Does.Contain($"`{prop}`"), prop);
            }
        }
    }
}
