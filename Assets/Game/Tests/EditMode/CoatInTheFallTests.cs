using System.Linq;
using Game.Core;
using Game.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The front of a long coat comes down on the legs of who lies on the back; standing off it looks like a board.</summary>
    public sealed class CoatInTheFallTests : AnimatedFigure
    {
        const float Lies = 1f;

        public CoatInTheFallTests() : base("amara")
        {
        }

        [Test]
        public void Front_of_the_coat_lies_on_the_thighs_of_who_fell()
        {
            var (coat, trousers) = (Part("top_coat_long"), Part("bottom_trousers_dark"));
            var laid = Points(coat);
            var lowest = laid.Min(point => point.y);
            var ahead = Bone("thigh_l").position.z + 0.06f;
            var hem = Enumerable.Range(0, laid.Count).Where(index => laid[index].y < lowest + 0.03f && laid[index].z > ahead && Mathf.Abs(laid[index].x) < 0.14f).ToArray();
            var clip = CharacterModels.Clip(BodyBuild.Female, "Fall");
            var worst = 0f;
            for (var time = 0f; time < clip.length; time += 2f * Frame)
            {
                clip.SampleAnimation(animator.gameObject, time);
                Hang(2f * Frame);
                if (time > Lies)
                {
                    var (cloth, legs) = (Points(coat), Points(trousers));
                    worst = Mathf.Max(worst, hem.Average(index => legs.Min(leg => Vector3.Distance(leg, cloth[index]))));
                }
            }

            Assert.That(hem, Is.Not.Empty);
            Assert.That(worst, Is.LessThan(0.045f), "metres from the hem to the legs");
        }
    }
}
