using System;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Cloth as strands of points round somebody: every strand hangs from its first point, keeps its length, stays together with
    /// its neighbours and lies on legs and floor. It always moves in steps of the same length, a little ahead of the game, and is
    /// shown on its way between the last two, so that it falls alike on every machine. Rest lengths are in the units of the rest
    /// points, all else in metres of the world. Survives being copied together with its owner.
    /// </summary>
    [Serializable]
    public sealed class StrandCloth
    {
        const float Step = 1f / 60f;
        const float Moment = 1e-4f;
        const int MostSteps = 4;
        const int Rounds = 5;
        /// <summary>How fast air stops cloth, per second: what falls, and what a leg throws up or aside, which must not fly on.</summary>
        const float Drag = 3f;
        const float Flung = 60f;
        /// <summary>Metres per second. Cloth that a leg pushes further takes more than one step to get there.</summary>
        const float Fastest = 8f;
        /// <summary>Neighbours may come together down to this share of the cloth between them.</summary>
        const float Gathers = 0.35f;
        /// <summary>The hem opens to this many times its width at rest when legs far apart push it: cloth that lies in folds until then.</summary>
        const float Opens = 1.1f;
        /// <summary>Along a strand the cloth bends only so far that this share of its length is left.</summary>
        const float Bends = 0.92f;

        [SerializeField] int rows;
        [SerializeField] Vector3[] spots;
        [SerializeField] Vector3[] earlier;
        [SerializeField] Vector3[] shown;
        [SerializeField] Vector3[] speeds;
        [SerializeField] float[] down;
        [SerializeField] float[] across;
        [SerializeField] float early;

        public StrandCloth(int rows, Vector3[] rest)
        {
            this.rows = rows;
            (spots, earlier, shown) = ((Vector3[])rest.Clone(), (Vector3[])rest.Clone(), (Vector3[])rest.Clone());
            speeds = new Vector3[rest.Length];
            (down, across) = (new float[rest.Length], new float[rest.Length]);
            for (var i = 0; i < rest.Length; i++)
            {
                down[i] = i % rows == 0 ? 0f : Vector3.Distance(rest[i], rest[i - 1]);
                across[i] = Vector3.Distance(rest[i], rest[Beside(i)]);
            }
        }

        /// <summary>Where the cloth is right now.</summary>
        public Vector3[] Shown => shown;

        public int Beside(int index, int way = 1) => (index + way * rows + spots.Length) % spots.Length;

        public void Reset(Vector3[] shape)
        {
            shape.CopyTo(spots, 0);
            shape.CopyTo(earlier, 0);
            shape.CopyTo(shown, 0);
            early = 0f;
            Array.Clear(speeds, 0, speeds.Length);
        }

        /// <summary>Takes the cloth along without dragging it.</summary>
        public void Shift(Vector3 way, Quaternion turn, Vector3 around)
        {
            Vector3 Moved(Vector3 spot) => around + turn * (spot - around) + way;
            for (var i = 0; i < spots.Length; i++)
            {
                (spots[i], earlier[i], shown[i], speeds[i]) = (Moved(spots[i]), Moved(earlier[i]), Moved(shown[i]), turn * speeds[i]);
            }
        }

        /// <param name="size">Metres to one unit of the rest points.</param>
        /// <param name="shape">Where a stiff cloth would be; the first point of each strand is always there.</param>
        /// <param name="hold">How strongly the cloth goes back to that shape, per second.</param>
        /// <param name="looks">The way each strand looks at rest, seen from the body.</param>
        /// <param name="wholly">Takes as many steps as the time needs; otherwise a slow machine drops some of them.</param>
        public void Fall(float seconds, float size, Vector3[] shape, float hold, Vector3[] looks, ClothLimb[] limbs, float floor, bool wholly = false)
        {
            early -= seconds;
            for (var i = 0; (wholly || i < MostSteps) && early < -Moment; i++)
            {
                spots.CopyTo(earlier, 0);
                Once(size, shape, 1f - Mathf.Exp(-hold * Step), looks, limbs, floor);
                early += Step;
            }

            early = Mathf.Max(early, 0f);
            for (var i = 0; i < spots.Length; i++)
            {
                shown[i] = i % rows == 0 ? shape[i] : Vector3.Lerp(spots[i], earlier[i], early / Step);
            }
        }

        void Once(float size, Vector3[] shape, float hold, Vector3[] looks, ClothLimb[] limbs, float floor)
        {
            for (var i = 0; i < spots.Length; i++)
            {
                speeds[i] = Vector3.ClampMagnitude(Slower(speeds[i]) + Physics.gravity * Step, Fastest);
                spots[i] = i % rows == 0 ? shape[i] : Vector3.Lerp(spots[i] + speeds[i] * Step, shape[i], hold);
            }

            for (var round = 0; round < Rounds; round++)
            {
                for (var i = 0; i < spots.Length; i++)
                {
                    KeepApart(i, Beside(i), across[i] * size * Gathers, across[i] * size * Mathf.Lerp(1f, Opens, i % rows / (rows - 1f)));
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
                speeds[i] = i % rows == 0 ? Vector3.zero : Vector3.ClampMagnitude((spots[i] - earlier[i]) / Step, Fastest);
                spots[i] = i % rows == 0 ? spots[i] : earlier[i] + speeds[i] * Step;
            }
        }

        static Vector3 Slower(Vector3 speed)
        {
            var falls = Mathf.Min(speed.y, 0f);
            return (speed - Vector3.up * falls) * Mathf.Exp(-Flung * Step) + Vector3.up * (falls * Mathf.Exp(-Drag * Step));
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
        void LieOn(int a, int b, Vector3[] looks, ClothLimb[] limbs)
        {
            foreach (var limb in limbs)
            {
                Move(a, b, limb.PushOut((spots[a] + spots[b]) / 2f, looks[a / rows] + looks[b / rows]) * 2f, 1f);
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
