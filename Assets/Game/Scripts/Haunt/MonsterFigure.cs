using System.Collections.Generic;
using System.Linq;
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

        /// <summary>What lights up when it is hit: all but the glass.</summary>
        public IReadOnlyList<Renderer> Flashing =>
            GetComponentsInChildren<Renderer>(true).Where(part => part.sharedMaterials.All(material => material.renderQueue < (int)RenderQueue.Transparent)).ToList();
    }
}
