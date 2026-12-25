using UnityEngine;

namespace Game.Core
{
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string PromptKey { get; }

        public virtual bool AllowsGhost => false;

        public abstract void Interact();
    }
}
