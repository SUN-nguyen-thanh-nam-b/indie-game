using System;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Cloth as strands of points round somebody: every strand hangs from its first point, keeps its length, stays together with
    /// its neighbours and lies on legs and floor. Rest lengths are in the units of the rest points, all else in metres of the world. Survives being copied together with its owner.
    /// </summary>
    [Serializable]
    public sealed class StrandCloth
    {
        const float Step = 1f / 60f;
        const int MostSteps = 4;
        const int Rounds = 5;
        const float Drag = 3f;
        const float Fastest = 6f;
        /// <summary>Neighbours may come together down to this share of the cloth between them.</summary>
        const float Gathers = 0.35f;
        /// <summary>Along a strand the cloth bends only so far that this share of its length is left.</summary>
        const float Bends = 0.92f;

        [SerializeField] int rows;
        [SerializeField] Vector3[] spots;
        [SerializeField] Vector3[] speeds;
        [SerializeField] float[] down;
        [SerializeField] float[] across;

        /// <summary>A stretch of a leg. Outside turns the way a point looks at rest to the way it looks round this leg.</summary>
        public struct Limb
        {
            public Vector3 From;
            public Vector3 To;
            public float FromRadius;
            public float ToRadius;
            public Quaternion Outside;
        }

        public StrandCloth(int rows, Vector3[] rest)
        {
            this.rows = rows;
            (spots, speeds) = ((Vector3[])rest.Clone(), new Vector3[rest.Length]);
            (down, across) = (new float[rest.Length], new float[rest.Length]);
            for (var i = 0; i < rest.Length; i++)
            {
                down[i] = i % rows == 0 ? 0f : Vector3.Distance(rest[i], rest[i - 1]);
                across[i] = Vector3.Distance(rest[i], rest[Beside(i)]);
            }
        }

        public Vector3 this[int index] => spots[index];

        public Vector3[] Spots => spots;

        public int Beside(int index, int way = 1) => (index + way * rows + spots.Length) % spots.Length;

        public void Reset(Vector3[] shape)
        {
            shape.CopyTo(spots, 0);
            Array.Clear(speeds, 0, speeds.Length);
        }

        public void Shift(Vector3 way)
        {
            for (var i = 0; i < spots.Length; i++)
            {
                spots[i] += way;
            }
        }

        /// <param name="size">Metres to one unit of the rest points.</param>
        /// <param name="shape">Where a stiff cloth would be; the first point of each strand is always there.</param>
        /// <param name="hold">How strongly the cloth goes back to that shape, per second.</param>
        /// <param name="looks">The way each strand looks at rest, seen from the body.</param>
        public void Fall(float seconds, float size, Vector3[] shape, float hold, Vector3[] looks, Limb[] limbs, float floor)
        {
            var steps = Mathf.Clamp(Mathf.CeilToInt(seconds / Step - 0.01f), 1, MostSteps);
            var step = Mathf.Min(seconds / steps, Step);
            for (var i = 0; i < steps; i++)
            {
                Once(step, size, shape, 1f - Mathf.Exp(-hold * step), looks, limbs, floor);
            }
        }

        void Once(float step, float size, Vector3[] shape, float hold, Vector3[] looks, Limb[] limbs, float floor)
        {
            Span<Vector3> before = stackalloc Vector3[spots.Length];
            for (var i = 0; i < spots.Length; i++)
            {
                before[i] = spots[i];
                speeds[i] = Vector3.ClampMagnitude((speeds[i] + Physics.gravity * step) * Mathf.Exp(-Drag * step), Fastest);
                spots[i] = i % rows == 0 ? shape[i] : Vector3.Lerp(spots[i] + speeds[i] * step, shape[i], hold);
            }

            for (var round = 0; round < Rounds; round++)
            {
                for (var i = 0; i < spots.Length; i++)
                {
                    KeepApart(i, Beside(i), across[i] * size * Gathers, across[i] * size);
                }

                for (var i = 0; i < spots.Length; i++)
                {
                    if (i % rows > 0)
                    {
                        KeepApart(i - 1, i, down[i] * size, down[i] * size);
                    }

                    if (i % rows > 1)
                    {
                        KeepApart(i - 2, i, (down[i - 1] + down[i]) * size * Bends, float.MaxValue);
                    }
                }

                for (var i = 0; i < spots.Length; i++)
                {
                    LieOn(i, i, looks, limbs);
                    LieOn(i, Beside(i), looks, limbs);
                    if (i % rows > 0)
                    {
                        LieOn(i - 1, i, looks, limbs);
                        spots[i].y = Mathf.Max(spots[i].y, floor);
                    }
                }

                for (var i = 1; i < spots.Length; i += rows)
                {
                    StayUnder(i, shape);
                }
            }

            for (var i = 0; i < spots.Length; i++)
            {
                speeds[i] = i % rows == 0 ? Vector3.zero : (spots[i] - before[i]) / step;
            }
        }

        void KeepApart(int a, int b, float least, float most)
        {
            var way = spots[b] - spots[a];
            var length = way.magnitude;
            if (length < 1e-5f || length >= least && length <= most)
            {
                return;
            }

            Move(a, b, way * (Mathf.Clamp(length, least, most) / length - 1f), -1f);
        }

        /// <summary>What is worn over the cloth ends at the first points: right below them it does not swell out beyond its shape.</summary>
        void StayUnder(int index, Vector3[] shape)
        {
            var outwards = Vector3.Cross(shape[Beside(index)] - shape[Beside(index, -1)], shape[index] - shape[index - 1]).normalized;
            spots[index] -= outwards * Mathf.Max(0f, Vector3.Dot(spots[index] - shape[index], outwards));
        }

        /// <summary>Halfway between two points, or on one point given twice.</summary>
        void LieOn(int a, int b, Vector3[] looks, Limb[] limbs)
        {
            foreach (var limb in limbs)
            {
                var spot = (spots[a] + spots[b]) / 2f;
                var along = limb.To - limb.From;
                var share = Mathf.Clamp01(Vector3.Dot(spot - limb.From, along) / along.sqrMagnitude);
                var away = spot - limb.From - along * share;
                var radius = Mathf.Lerp(limb.FromRadius, limb.ToRadius, share);
                if (away.sqrMagnitude >= radius * radius)
                {
                    continue;
                }

                var outside = Vector3.ProjectOnPlane(limb.Outside * (looks[a / rows] + looks[b / rows]), along).normalized;
                var side = away - outside * Mathf.Min(0f, Vector3.Dot(away, outside));
                side = side.sqrMagnitude < 1e-6f ? outside : side.normalized;
                Move(a, b, (side * radius - away) * 2f, 1f);
            }
        }

        /// <summary>Hands a correction out to two points; the first one of a strand never gives way.</summary>
        void Move(int a, int b, Vector3 way, float firstWay)
        {
            var (holdsA, holdsB) = (a % rows == 0, b % rows == 0);
            if (a == b)
            {
                spots[a] += holdsA ? Vector3.zero : way / 2f;
                return;
            }

            spots[a] += holdsA ? Vector3.zero : way * (firstWay * (holdsB ? 1f : 0.5f));
            spots[b] += holdsB ? Vector3.zero : way * (holdsA ? 1f : 0.5f);
        }
    }
}
