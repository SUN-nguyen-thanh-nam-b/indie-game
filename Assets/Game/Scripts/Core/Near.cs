using UnityEngine;

namespace Game.Core
{
    public static class Near
    {
        public static bool SameFloor(Vector3 a, Vector3 b) => Mathf.Abs(a.y - b.y) < HouseGrid.FloorHeight / 2f;

        public static bool Within(Vector3 a, Vector3 b, float radius) =>
            SameFloor(a, b) && new Vector2(a.x - b.x, a.z - b.z).magnitude <= radius;
    }
}
