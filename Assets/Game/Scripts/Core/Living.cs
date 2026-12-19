using UnityEngine;

namespace Game.Core
{
    public static class Living
    {
        public static bool Is(Component actor) => !actor.TryGetComponent<IDamageable>(out var life) || life.IsAlive;
    }
}
