using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Core
{
    readonly struct PlanEdge
    {
        public PlanEdge(bool vertical, float line, float lo, float hi)
        {
            Vertical = vertical;
            Line = line;
            Lo = lo;
            Hi = hi;
        }

        public bool Vertical { get; }
        public float Line { get; }
        public float Lo { get; }
        public float Hi { get; }

        public Vector2 At(float along) => Vertical ? new Vector2(Line, along) : new Vector2(along, Line);
    }

    static class RoomPlanEdges
    {
        public const float Epsilon = 1e-3f;

        public static bool Near(float a, float b) => Mathf.Abs(a - b) < Epsilon;

        public static bool Shared(Rect a, Rect b, out PlanEdge edge)
        {
            if ((Near(a.xMax, b.xMin) || Near(a.xMin, b.xMax)) && Span(a.yMin, a.yMax, b.yMin, b.yMax, out var lo, out var hi))
            {
                edge = new PlanEdge(true, Near(a.xMax, b.xMin) ? a.xMax : a.xMin, lo, hi);
                return true;
            }

            if ((Near(a.yMax, b.yMin) || Near(a.yMin, b.yMax)) && Span(a.xMin, a.xMax, b.xMin, b.xMax, out lo, out hi))
            {
                edge = new PlanEdge(false, Near(a.yMax, b.yMin) ? a.yMax : a.yMin, lo, hi);
                return true;
            }

            edge = default;
            return false;
        }

        public static bool OpenBetween(RoomPlan plan, string a, string b) => plan.Links.Any(link => link.Open && link.Joins(a, b));

        public static IEnumerable<float> DoorsBetween(RoomPlan plan, string a, string b) =>
            plan.Links.Where(link => !link.Open && link.Joins(a, b)).Select(link => link.Along);

        public static List<(float lo, float hi)> Cut(float lo, float hi, IEnumerable<float> centers)
        {
            var half = HouseGrid.DoorWidth / 2f;
            var pieces = new List<(float lo, float hi)> { (lo, hi) };
            foreach (var center in centers)
            {
                pieces = pieces.SelectMany(piece => new[] { (piece.lo, Mathf.Min(piece.hi, center - half)), (Mathf.Max(piece.lo, center + half), piece.hi) })
                    .Where(piece => piece.Item2 - piece.Item1 > Epsilon).ToList();
            }

            return pieces;
        }

        public static bool Contains(Rect outer, Rect inner) =>
            inner.xMin >= outer.xMin - Epsilon && inner.xMax <= outer.xMax + Epsilon
            && inner.yMin >= outer.yMin - Epsilon && inner.yMax <= outer.yMax + Epsilon;

        static bool Span(float aMin, float aMax, float bMin, float bMax, out float lo, out float hi)
        {
            lo = Mathf.Max(aMin, bMin);
            hi = Mathf.Min(aMax, bMax);
            return hi - lo > Epsilon;
        }
    }
}
