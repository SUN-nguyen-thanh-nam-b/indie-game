using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>A hat is wide enough for every head: no scalp comes out of it.</summary>
    [TestFixtureSource(typeof(Wardrobe), nameof(Wardrobe.People))]
    public sealed class HatOnHeadTests : LayeredFigure
    {
        const int Turns = 36;
        const float Away = 0.3f;
        const float MiddleOfTheHead = 0.09f;

        public HatOnHeadTests(string id) : base(id)
        {
        }

        static IEnumerable<string> Hats => Wardrobe.Items.Where(item => item.StartsWith("hat_")).Select(Wardrobe.ItemOf).Distinct();

        [TestCaseSource(nameof(Hats))]
        public void Head_stays_inside_the_hat(string hat)
        {
            Wear(OutfitSlot.Hat, hat);
            Rest();
            var (worn, body) = (Part(hat), Part("Skin"));
            using var wool = new SolidTrunk(Points(worn), worn.sharedMesh.triangles);
            using var skin = new SolidTrunk(Points(body), body.sharedMesh.triangles);
            var middle = Bone("head").position + Vector3.up * MiddleOfTheHead;
            var looks = (from turn in Enumerable.Range(0, Turns) from high in new[] { 10f, 20f, 30f, 40f, 50f, 60f, 70f, 80f }
                select Quaternion.Euler(-high, 360f * turn / Turns, 0f) * Vector3.forward).ToArray();
            var covered = looks.Select(way => (way, room: skin.Gap(middle + way * Away, -way) - wool.Gap(middle + way * Away, -way))).Where(look => Mathf.Abs(look.room) < Away).ToArray();

            Assert.That(covered.Length, Is.GreaterThan(looks.Length / 2), "looks that meet both the hat and the head");
            Assert.That(covered.Min(look => look.room), Is.GreaterThan(0.002f), "metres from the head to the outside of the hat");
        }
    }
}
