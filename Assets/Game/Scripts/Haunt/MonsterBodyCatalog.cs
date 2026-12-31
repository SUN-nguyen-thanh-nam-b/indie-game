using System;
using System.Linq;
using Game.Core;
using UnityEngine;

namespace Game.Haunt
{
    /// <summary>The figure behind each <see cref="MonsterSkin"/>. Filled by tools/unity/CreateMonsterFigures.cs.</summary>
    public sealed class MonsterBodyCatalog : ScriptableObject
    {
        [Serializable]
        struct Entry
        {
            public MonsterSkin skin;
            public MonsterFigure figure;
        }

        [SerializeField] Entry[] figures = Array.Empty<Entry>();

        /// <summary>Null while nobody has made one: the monster keeps its block.</summary>
        public MonsterFigure Figure(MonsterSkin skin) => figures.FirstOrDefault(entry => entry.skin == skin).figure;
    }
}
