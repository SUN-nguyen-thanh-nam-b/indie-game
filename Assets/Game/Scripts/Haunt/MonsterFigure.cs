using System.Collections.Generic;
using System.Linq;
using Game.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Haunt
{
    /// <summary>The visible body a haunt gives to one of its monsters. Made by tools/unity/CreateMonsterFigures.cs.</summary>
    public sealed class MonsterFigure : MonoBehaviour
    {
        [SerializeField] bool glides;

        /// <summary>It has no steps: it sways as it floats along.</summary>
        public bool Glides => glides;

        /// <summary>A blow it deals or takes breaks the pose for a moment; whatever else a monster does leaves it as it stands.</summary>
        public void Act(Gesture gesture)
        {
            if (!glides && gesture is (Gesture.Swing or Gesture.Hit))
            {
                GetComponent<Animator>().SetTrigger(gesture.ToString());
            }
        }

        /// <summary>What lights up when it is hit: all but the glass.</summary>
        public IReadOnlyList<Renderer> Flashing =>
            GetComponentsInChildren<Renderer>(true).Where(part => part.sharedMaterials.All(material => material.renderQueue < (int)RenderQueue.Transparent)).ToList();
    }
}
