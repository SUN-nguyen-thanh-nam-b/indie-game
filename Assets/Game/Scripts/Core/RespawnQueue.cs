using System;
using System.Collections.Generic;

namespace Game.Core
{
    public sealed class RespawnQueue
    {
        readonly double delay;
        readonly bool oneAtATime;
        readonly List<double> due = new();
        double last = double.NegativeInfinity;

        public RespawnQueue(double delay, bool oneAtATime = false)
        {
            this.delay = delay;
            this.oneAtATime = oneAtATime;
        }

        public int Count => due.Count;

        public void Fallen(double now)
        {
            last = (oneAtATime ? Math.Max(now, last) : now) + delay;
            due.Add(last);
        }

        public int TakeDue(double now) => due.RemoveAll(at => at <= now);
    }
}
