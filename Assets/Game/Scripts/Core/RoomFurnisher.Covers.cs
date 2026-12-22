using System.Linq;
using UnityEngine;

namespace Game.Core
{
    public sealed partial class RoomFurnisher
    {
        public RoomFurnisher Cover(string area, string cover)
        {
            var (host, offset) = PropCovers.Of(cover);
            var bounds = Bounds(area);
            var hosts = props.Where(p => p.Prop == host && bounds.Contains(p.Position)).ToList();
            if (hosts.Count == 0)
            {
                Miss($"{cover}@{area}", 1);
                return this;
            }

            foreach (var placed in hosts)
            {
                var turned = Quaternion.Euler(0f, placed.Yaw, 0f) * offset;
                var shift = new Vector2(turned.x, turned.z);
                var laid = RoomDressing.At(cover, placed.Position + shift, placed.Yaw, placed.Elevation + offset.y, false);
                props.Add(new PropPlacement(cover, laid.Position, laid.Yaw, OnHost(laid.Footprint, placed.Footprint, shift), false, laid.Elevation, laid.Height));
            }

            return this;
        }

        static Vector2 OnHost(Vector2 cover, Vector2 host, Vector2 shift) =>
            new(Mathf.Max(0f, Mathf.Min(cover.x, host.x - 2f * Mathf.Abs(shift.x))), Mathf.Max(0f, Mathf.Min(cover.y, host.y - 2f * Mathf.Abs(shift.y))));
    }
}
