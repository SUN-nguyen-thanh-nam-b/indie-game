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
                props.Add(RoomDressing.At(cover, placed.Position + new Vector2(turned.x, turned.z), placed.Yaw, placed.Elevation + offset.y, false));
            }

            return this;
        }
    }
}
