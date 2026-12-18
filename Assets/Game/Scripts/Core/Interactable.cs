using UnityEngine;

namespace Game.Core
{
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string PromptKey { get; }

        public abstract void Interact();
    }
}
